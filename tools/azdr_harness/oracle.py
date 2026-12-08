"""Walkthrough oracle: parse docs/walkthrough.md into queryable data and diff live game values against it. Everything here is provisional community data (see PROVISIONAL_NOTE)."""

from __future__ import annotations

import json
import re
from dataclasses import dataclass, field
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
WALKTHROUGH_PATH = ROOT / "docs" / "walkthrough.md"
CACHE_PATH = ROOT / "Logs" / "oracle" / "walkthrough.json"
UNIT_CATALOG_PATH = (
    ROOT
    / "Assets"
    / "AzureDreams"
    / "Resources"
    / "Town"
    / "Retail"
    / "unit_progression.json"
)
SOURCE = "docs/walkthrough.md"

PROVISIONAL_NOTE = (
    "Provisional: these are community walkthrough (BSauls v3.0) values. They rank below the native "
    "values in docs/Monsters-Familiars.md and the decomp, and the walkthrough has known errors. "
    "A mismatch means check the decomp (TASK-036), not that the game has a bug."
)
NATIVE_NOTE = (
    "Native values come from the unit catalog docs/Monsters-Familiars.md cites "
    "(Assets/AzureDreams/Resources/Town/Retail/unit_progression.json). Its level-1 stats were "
    "themselves seeded from community sources, so agreement is not independent proof."
)

STAT_FIELDS = ("hp", "mp", "atk", "def")
# The walkthrough's spelling where it differs from the game's species names.
NAME_ALIASES = {"balloon": "baloon", "ashrua": "ashra", "pickett": "picket"}

# Walkthrough trait text mapped to the native talent name in unit_progression.json; an unmapped trait is reported, never guessed.
TRAIT_ALIASES = {
    "Attack Doubled": "Strength Increased",
    "Growth Promoted": "Growth Promoted",
    "Hard": "Hard",
    "Magic Increased": "Magic Attack increased",
    "MP Consumption Reduced": "MP Consumption Decreased",
    "Sleep-Proof": "Sleep-proof",
    "Unbrainwashable": "Unbrainwashable",
    "Atrocious": "Atrocious",
    "Electric Shock Body": "Electric Shock",
    "Hit Points Doubled": "HP Increased",
    "Spell-Proof": "Spell-proof",
    "Poison-Proof": "Poison-proof",
    "Quick": "Quick",
    "Rust-Proof": "Rustproof",
    "Blind-Proof": "Blinder-proof",
    "Attack Lowering Attack": "Lowering ATK may not work",
    "Paralysis-Proof": "Paralysis-proof",
}
UNMAPPED_TRAIT = (
    "no native trait name is mapped for this walkthrough trait; add it to TRAIT_ALIASES"
)
# Mirrors SpeciesOnlyTraits in TowerGameController.Fusion.cs: talent bits a donor never passes on.
SPECIES_ONLY_TRAITS = 0x00020000 | 0x00040000 | 0x00080000 | 0x00400000 | 0x00800000

# Statements in docs/Monsters-Familiars.md that qualify or contradict the chart, by species.
NATIVE_TRAIT_NOTES = {
    "viper": [
        "docs/Monsters-Familiars.md: Lowering ATK (0x4000) is only the immunity to ATK loss, shared across the party; fusion does not inherit the attack effect, so the chart's 'chance of lowering attack power with each attack' does not describe the trait. The menu hint does not match the code; code wins."
    ],
    "noise": [
        "docs/Monsters-Familiars.md: Spell-proof (0x40000000) maps to magic bind only, not every enemy spell."
    ],
    "kewne": [
        "docs/Monsters-Familiars.md: a donor Kewne can pass Unbrainwashable but not Survives Fusion."
    ],
    "stealth": [
        "docs/Monsters-Familiars.md: Rust-proof also protects Koh's equipment while an active red or blue collar familiar has it, and Troll's inherited bit counts; the chart says it is good for trolls only."
    ],
}
TRAP_NATIVE_NOTE = (
    "docs/Monsters-Familiars.md has no trap values, so there is no native disagreement to state. "
    "The game side is the TowerTrapEffect list read live; the walkthrough's description text cannot be compared."
)
BUILDING_NATIVE_NOTE = (
    "docs/Monsters-Familiars.md has no building costs, so there is no native disagreement to state. "
    "The game side is the BuildingProjects price read live."
)

# Walkthrough building name (2.B heading without '(optional)') to the game's BuildingProject id.
BUILDING_IDS = {
    "Temple": "temple",
    "House Expand": "home_1",
    "House Expand 2": "home_2",
    "Hut Expand": "hut_1",
    "Hut Expand 2": "hut_2",
    "Hut Expand 3": "hut_3",
    "Hut Expand 4": "hut_4",
    "Racing Circuit": "circuit",
    "Fountain": "fountain",
    "Library": "library",
    "Bowling Alley": "alley",
    "Hospital": "hospital",
    "Theater": "theater",
    "Casino": "casino",
    "Amusement Center": "arcade",
    "Gym": "gym",
}

HEADING = re.compile(r"^(#{1,6}) (.*\S)\s*$")
MONSTER_HEADING = re.compile(r"^(\d+)\. (.+?)\s*$")
FLOOR_HEADING = re.compile(r"^Floor\(s\) (\d+)(?: - (\d+))?\s*$")
FLOOR_ENTRY = re.compile(r"^([A-Z][A-Za-z' .-]*?) - ")
PRICE = re.compile(r"^(\d[\d,]*)g$")
STATS_LINE = re.compile(
    r"Starting Stats:\s*HP\s+(\d+)\s+MP\s+(\d+)\s*\n\s*ATK\s+(\d+)\s+DEF\s+(\d+)"
)
STATS_REF = re.compile(r"Starting Stats:\s*\(see ([A-Za-z' ]+)\)")


@dataclass
class Walkthrough:
    items: list = field(default_factory=list)
    monsters: list = field(default_factory=list)
    floors: list = field(default_factory=list)
    traps: list = field(default_factory=list)
    fusion_traits: list = field(default_factory=list)
    buildings: list = field(default_factory=list)
    unparsed: list = field(default_factory=list)

    def to_dict(self) -> dict:
        return {
            "provisional": True,
            "note": PROVISIONAL_NOTE,
            "source": SOURCE,
            "items": self.items,
            "monsters": self.monsters,
            "floors": self.floors,
            "traps": self.traps,
            "fusion_traits": self.fusion_traits,
            "buildings": self.buildings,
            "unparsed": self.unparsed,
        }


def parse_walkthrough(text: str) -> Walkthrough:
    wt = Walkthrough()
    lines = text.splitlines()
    _parse_item_tables(lines, wt)
    _parse_monster_book(lines, wt)
    _parse_floors(lines, wt)
    _parse_traps_and_fusion(lines, wt)
    _parse_buildings(lines, wt)
    return wt


def load_walkthrough(path: Path | None = None) -> Walkthrough:
    return parse_walkthrough((path or WALKTHROUGH_PATH).read_text(encoding="utf-8"))


def write_cache(wt: Walkthrough, path: Path | None = None) -> Path:
    target = path or CACHE_PATH
    target.parent.mkdir(parents=True, exist_ok=True)
    target.write_text(json.dumps(wt.to_dict(), indent=2) + "\n", encoding="utf-8")
    return target


# --- tables ----------------------------------------------------------------

TABLE_HEADER = re.compile(r"^(Monster Name|Name)\b")


@dataclass
class Table:
    # Lines are (1-based number, text); the first non-blank line is the header.
    lines: list
    headings: dict  # heading level -> (title, line) in force where the table starts


def _scan_tables(lines: list[str]) -> list[Table]:
    """Find every table: a fence whose first line is a header, plus the general case of rows that follow a fence holding only that header (they are read until the first blank line, heading or fence). A fence with no header of its own continues the previous table of the same section."""
    tables: list[Table] = []
    headings: dict = {}
    fence: list[tuple[int, str]] | None = None
    last: Table | None = None
    collecting: Table | None = None
    gap = False
    for number, line in enumerate(lines, start=1):
        if line.startswith("```"):
            collecting = None
            if fence is None:
                fence = []
                continue
            body = [(n, t) for n, t in fence if t.strip()]
            fence_headings = dict(headings)
            fence = _close_fence(fence, body, fence_headings, last)
            if fence is not None:
                last = Table(fence, fence_headings)
                tables.append(last)
                if len([1 for _, t in fence if t.strip()]) == 1:
                    collecting, gap = last, True
            fence = None
            continue
        if fence is not None:
            fence.append((number, line))
            continue
        heading = HEADING.match(line)
        if heading:
            level = len(heading[1])
            headings = {k: v for k, v in headings.items() if k < level}
            headings[level] = (heading[2], number)
            collecting = None
            continue
        if collecting is not None:
            if not line.strip():
                if not gap:
                    collecting = None
                continue
            collecting.lines.append((number, line))
            gap = False
    return tables


def _close_fence(fence, body, headings, last):
    """The table a closed fence contributes, or None when it holds nothing."""
    if not body:
        return None
    if TABLE_HEADER.match(body[0][1]):
        return fence
    if last is not None and last.headings.get(2) == headings.get(2):
        header = next((n, t) for n, t in last.lines if t.strip())
        return [header, *fence]
    return fence


def _parse_item_tables(lines: list[str], wt: Walkthrough) -> None:
    for table in _scan_tables(lines):
        level2 = table.headings.get(2, ("", 0))[0]
        if not level2.startswith("4."):
            continue
        for level in (4, 3):
            if level in table.headings:
                title, number = table.headings[level]
                section = title if level == 4 else re.sub(r"^\d\.[A-Z] ", "", title)
                _parse_item_fence(table.lines, section, number, wt)
                break


def _parse_item_fence(fence, section, section_line, wt: Walkthrough) -> None:
    header = next((text for _, text in fence if text.strip()), "")
    has_power = "Power" in header
    text_field = "attributes" if "Attributes" in header else "usage"
    found_col = header.index("Found From") if "Found From" in header else None
    header_seen = False
    in_header = True
    previous = None
    for number, text in fence:
        if not text.strip():
            continue
        if not header_seen:
            header_seen = True
            continue
        if text[0] in " \t":
            if in_header:
                continue
            if previous is None:
                _report(
                    wt,
                    "item",
                    number,
                    text.strip(),
                    "continuation line without a parsed row",
                )
                continue
            indent = len(text) - len(text.lstrip())
            if found_col is not None and indent < found_col:
                wt.items.remove(previous)
                _report(
                    wt,
                    "item",
                    previous["line"],
                    previous["name"],
                    "name wraps onto the next line, so the row cannot be read",
                )
                _report(
                    wt,
                    "item",
                    number,
                    text.strip(),
                    "wrapped name column cannot be split reliably",
                )
                previous = None
                continue
            previous[text_field] = " ".join(
                filter(None, [previous[text_field], text.strip()])
            )
            continue
        in_header = False
        record = _parse_item_row(
            number, text, has_power, text_field, section, section_line
        )
        if not isinstance(record, str) and found_col is not None:
            if len(text) - len(text.lstrip()) == 0 and len(record["name"]) > found_col:
                record = (
                    "name overruns the Name column (a single space before Found From)"
                )
        if isinstance(record, str):
            _report(wt, "item", number, text.strip(), record)
            previous = None
            continue
        wt.items.append(record)
        previous = record


def _parse_item_row(number, text, has_power, text_field, section, section_line):
    parts = re.split(r"\s{2,}", text.strip())
    if len(parts) < 2:
        return "row has no column separated by two or more spaces"
    name, marks = parts[0], ""
    marked = re.match(r"^(.*?)([*+]+)$", name)
    if marked:
        name, marks = marked[1], marked[2]
    body = parts[1:]
    price = None
    if PRICE.match(body[-1]):
        price = int(PRICE.match(body.pop())[1].replace(",", ""))
    power = None
    if has_power:
        if not body or not body[0].isdigit():
            return "expected a power number after the name"
        power = int(body.pop(0))
    return {
        "name": name,
        "marks": marks,
        "rare": "*" in marks,
        "category": section,
        "section": section,
        "section_line": section_line,
        "line": number,
        "power": power,
        "attributes": " ".join(body) if text_field == "attributes" else None,
        "usage": " ".join(body) if text_field == "usage" else None,
        "sell_price": price,
    }


# --- monster book ----------------------------------------------------------


def _parse_monster_book(lines: list[str], wt: Walkthrough) -> None:
    page = None
    blocks: list[tuple[int, int, str, str]] = []
    for number, line in enumerate(lines, start=1):
        heading = HEADING.match(line)
        if not heading:
            continue
        level, title = len(heading[1]), heading[2]
        if level <= 3:
            page = title if "Monster Book" in title else None
        elif level == 4 and page and MONSTER_HEADING.match(title):
            blocks.append((number, 0, title, page))
    for index, (number, _, title, page_title) in enumerate(blocks):
        end = _next_heading(lines, number)
        _parse_monster_block(
            number, title, page_title, "\n".join(lines[number:end]), wt
        )


def _next_heading(lines: list[str], after: int) -> int:
    for index in range(after, len(lines)):
        if HEADING.match(lines[index]):
            return index
    return len(lines)


def _parse_monster_block(number, title, page, body, wt: Walkthrough) -> None:
    heading = MONSTER_HEADING.match(title)
    stats = STATS_LINE.search(body)
    reference = STATS_REF.search(body)
    if not stats and not reference:
        _report(
            wt,
            "monster",
            number,
            title,
            "no Starting Stats it can read (HP/MP/ATK/DEF or a (see X) reference)",
        )
        return
    wt.monsters.append(
        {
            "number": int(heading[1]),
            "name": heading[2],
            "page": page,
            "line": number,
            "stats": dict(zip(STAT_FIELDS, map(int, stats.groups())))
            if stats
            else None,
            "stats_ref": reference[1].strip().upper()
            if reference and not stats
            else None,
            "spell": _field(body, r"Magic Spell:"),
            "habitat": _field(body, r"Habitat:"),
            "fusion_traits": _field(body, r"Fusion Traits:"),
            "ability": _field(body, r"Command\(s\)/Ability:"),
        }
    )


def _field(body: str, label: str) -> str | None:
    match = re.search(label + r"[ \t]*(.+)", body)
    return match[1].strip() if match else None


# --- tower floors ----------------------------------------------------------


def _parse_floors(lines: list[str], wt: Walkthrough) -> None:
    active = False
    current = None
    for number, line in enumerate(lines, start=1):
        heading = HEADING.match(line)
        if heading:
            level, title = len(heading[1]), heading[2]
            if level <= 3:
                active = "Most Dangerous Monsters" in title
                current = None
            elif active and level == 4:
                match = FLOOR_HEADING.match(title)
                current = None
                if match:
                    first = int(match[1])
                    current = {
                        "floors": [first, int(match[2] or first)],
                        "heading": title,
                        "line": number,
                        "monsters": [],
                    }
                    wt.floors.append(current)
            continue
        if active and current is not None:
            entry = FLOOR_ENTRY.match(line)
            if entry:
                current["monsters"].append(entry[1])


# --- traps, fusion trait chart, building costs -------------------------------


def _name_rows(table: Table) -> list[tuple[int, str, str | None, str | None]]:
    """Rows of a two-column table as (line, text, second column, indented continuation); the header is skipped."""
    rows: list[list] = []
    header_seen = False
    for number, text in table.lines:
        if not text.strip():
            continue
        if not header_seen:
            header_seen = True
            continue
        if text[0] in " \t" and rows:
            rows[-1][3].append(text.strip())
        elif text[0] not in " \t":
            parts = re.split(r"\s{2,}", text.strip(), maxsplit=1)
            rows.append(
                [number, text.strip(), parts[1] if len(parts) > 1 else None, []]
            )
    return [
        (n, t, second, _squash(" ".join(extra)) if extra else None)
        for n, t, second, extra in rows
    ]


def _squash(text: str) -> str:
    return " ".join(text.split())


def _parse_traps_and_fusion(lines: list[str], wt: Walkthrough) -> None:
    for table in _scan_tables(lines):
        h3 = table.headings.get(3, ("", 0))[0]
        h4, h4_line = table.headings.get(4, ("", 0))
        if h3.startswith("3.C "):
            for number, text, second, extra in _name_rows(table):
                if second is None:
                    _report(wt, "trap", number, text, "row has no description column")
                    continue
                name = re.split(r"\s{2,}", text)[0]
                wt.traps.append(
                    {
                        "name": name,
                        "description": _squash(" ".join([second, extra or ""])),
                        "section": h3,
                        "section_line": table.headings[3][1],
                        "line": number,
                    }
                )
        elif h4 == "Fusion Trait Chart":
            for number, text, second, extra in _name_rows(table):
                if second is None:
                    _report(wt, "fusion_trait", number, text, "row has no trait column")
                    continue
                group = [n.strip() for n in re.split(r"\s{2,}", text)[0].split("/")]
                for species in group:
                    wt.fusion_traits.append(
                        {
                            "name": species,
                            "group": group,
                            "trait": second,
                            "description": extra,
                            "section": h4,
                            "section_line": h4_line,
                            "line": number,
                        }
                    )


COST = re.compile(r"^Cost:\s+(\d[\d,]*)g\s*$")


def _parse_buildings(lines: list[str], wt: Walkthrough) -> None:
    in_section = False
    section = None
    blocks: list[tuple[int, str, str]] = []
    for number, line in enumerate(lines, start=1):
        heading = HEADING.match(line)
        if not heading:
            continue
        level, title = len(heading[1]), heading[2]
        if level == 3:
            in_section = title.startswith("2.B ")
            section = title
        elif level == 4 and in_section:
            blocks.append((number, title, section))
    for number, title, section_title in blocks:
        end = _next_heading(lines, number)
        fence = _first_fence(lines, number, end)
        record = _building_record(title, number, section_title, fence)
        if isinstance(record, str):
            _report(wt, "building", number, title, record)
        else:
            wt.buildings.append(record)


def _first_fence(lines, after, end):
    start = next((i for i in range(after, end) if lines[i].startswith("```")), None)
    if start is None:
        return None
    stop = next((i for i in range(start + 1, end) if lines[i].startswith("```")), end)
    return lines[start + 1 : stop]


def _building_record(title, number, section, fence):
    """A building dict, or the reason its block cannot be read."""
    if fence is None:
        return "no Cost block (the walkthrough gives no price fence here)"
    fields: dict[str, list[str]] = {}
    current = None
    for text in fence:
        label = re.match(r"^(Cost|Suggested by|Purpose):\s*(.*)$", text)
        if label:
            current = label[1]
            fields[current] = [label[2].strip()]
        elif text.strip() and current:
            fields[current].append(text.strip())
    cost_line = next((t for t in fence if t.startswith("Cost:")), None)
    if cost_line is None or not COST.match(cost_line):
        return "Cost line is missing or not a number followed by g"
    return {
        "name": re.sub(r" \(optional\)$", "", title),
        "heading": title,
        "cost": int(COST.match(cost_line)[1].replace(",", "")),
        "suggested_by": _squash(" ".join(fields.get("Suggested by", []))) or None,
        "purpose": _squash(" ".join(fields.get("Purpose", []))) or None,
        "section": section,
        "line": number,
    }


def _report(wt: Walkthrough, kind: str, line: int, text: str, reason: str) -> None:
    wt.unparsed.append({"kind": kind, "line": line, "text": text, "reason": reason})


# --- lookups ---------------------------------------------------------------


def _labeled(result: dict) -> dict:
    return {"provisional": True, "note": PROVISIONAL_NOTE, **result}


def _match_records(records: list[dict], name: str):
    wanted = name.strip().casefold()
    exact = [r for r in records if r["name"].casefold() == wanted]
    if exact:
        return exact, []
    names = sorted(
        {r["name"] for r in records if r["name"].casefold().startswith(wanted)}
    )
    if len(names) == 1:
        return [r for r in records if r["name"] == names[0]], []
    return [], names


def oracle_item(wt: Walkthrough, name: str, category: str | None = None) -> dict:
    pool = [
        r
        for r in wt.items
        if category is None or r["category"].casefold() == category.casefold()
    ]
    records, candidates = _match_records(pool, name)
    if not records:
        return _labeled({"query": name, "found": False, "candidates": candidates})
    return _labeled({"query": name, "found": True, "records": records})


def oracle_monster(wt: Walkthrough, name: str, native: dict | None = None) -> dict:
    records, candidates = _match_records(wt.monsters, name)
    if not records:
        return _labeled({"query": name, "found": False, "candidates": candidates})
    record = records[0]
    units = load_native_units() if native is None else native
    entry = next(
        (v for k, v in units.items() if _name_key(k) == _name_key(record["name"])), None
    )
    disagreements = None
    if entry is not None and record["stats"] is not None:
        disagreements = [
            {"field": f, "walkthrough": record["stats"][f], "native": entry[f]}
            for f in STAT_FIELDS
            if f in entry and record["stats"][f] != entry[f]
        ]
    return _labeled(
        {
            "query": name,
            "found": True,
            "record": record,
            "native": entry,
            "native_disagreements": disagreements,
            "native_note": NATIVE_NOTE,
        }
    )


def oracle_floor(wt: Walkthrough, floor: int) -> dict:
    record = next(
        (r for r in wt.floors if r["floors"][0] <= floor <= r["floors"][1]), None
    )
    if record is None:
        return _labeled({"query": floor, "found": False})
    return _labeled({"query": floor, "found": True, "record": record})


def load_native_units(path: Path | None = None) -> dict[str, dict]:
    data = json.loads((path or UNIT_CATALOG_PATH).read_text(encoding="utf-8"))
    return {
        unit["name"]: {
            "hp": unit["baseHp"],
            "mp": unit["baseMp"],
            "atk": unit["baseAtk"],
            "def": unit["baseDef"],
        }
        for unit in data["units"]
    }


def load_native_traits(path: Path | None = None) -> dict[str, dict]:
    data = json.loads((path or UNIT_CATALOG_PATH).read_text(encoding="utf-8"))
    talents = [(t["talentId"], t["name"]) for t in data["talents"]]

    def names(mask: int) -> list[str]:
        return [name for bit, name in talents if mask & bit]

    return {
        unit["name"]: {
            "mask": unit["talentIds"],
            "traits": names(unit["talentIds"]),
            "transferable": names(unit["talentIds"] & ~SPECIES_ONLY_TRAITS),
        }
        for unit in data["units"]
    }


def oracle_trap(wt: Walkthrough, name: str) -> dict:
    records, candidates = _match_records(wt.traps, name)
    if not records:
        return _labeled({"query": name, "found": False, "candidates": candidates})
    return _labeled({"query": name, "found": True, "record": records[0]})


def oracle_fusion_trait(wt: Walkthrough, name: str, native: dict | None = None) -> dict:
    records, candidates = _match_records(wt.fusion_traits, name)
    if not records:
        return _labeled({"query": name, "found": False, "candidates": candidates})
    record = records[0]
    traits = load_native_traits() if native is None else native
    key = _name_key(record["name"])
    entry = next((v for k, v in traits.items() if _name_key(k) == key), None)
    disagreements = None
    if entry is not None:
        mapped = TRAIT_ALIASES.get(record["trait"])
        if mapped is None:
            disagreements = [
                {
                    "walkthrough": record["trait"],
                    "native": entry["traits"],
                    "reason": UNMAPPED_TRAIT,
                }
            ]
        elif mapped not in entry["traits"]:
            disagreements = [
                {
                    "walkthrough": record["trait"],
                    "native": entry["traits"],
                    "reason": "the native catalog does not give this species that trait",
                }
            ]
        else:
            disagreements = []
    return _labeled(
        {
            "query": name,
            "found": True,
            "record": record,
            "native": entry,
            "native_disagreements": disagreements,
            "native_notes": NATIVE_TRAIT_NOTES.get(key, []),
            "native_note": NATIVE_NOTE,
        }
    )


def oracle_building(wt: Walkthrough, name: str) -> dict:
    records, candidates = _match_records(wt.buildings, name)
    if not records:
        return _labeled({"query": name, "found": False, "candidates": candidates})
    record = records[0]
    return _labeled(
        {
            "query": name,
            "found": True,
            "record": record,
            "game_id": BUILDING_IDS.get(record["name"]),
            "native_note": BUILDING_NATIVE_NOTE,
        }
    )


# --- diffs against live values --------------------------------------------


def diff_fields(expected: dict, live: dict) -> dict:
    diff = {"match": [], "mismatch": [], "not_comparable": []}
    for key, value in expected.items():
        if key not in live:
            diff["not_comparable"].append({"field": key, "reason": "no live value"})
        elif live[key] == value:
            diff["match"].append(key)
        else:
            diff["mismatch"].append(
                {"field": key, "expected": value, "live": live[key]}
            )
    diff["live_only"] = {k: v for k, v in live.items() if k not in expected}
    return diff


def check_monster(
    wt: Walkthrough, name: str, live: dict, native: dict | None = None
) -> dict:
    result = oracle_monster(wt, name, native=native)
    if not result["found"]:
        return {**result, "diff": None}
    record = result["record"]
    report = {
        "provisional": True,
        "note": PROVISIONAL_NOTE,
        "query": name,
        "found": True,
        "name": record["name"],
        "source": {"section": record["page"], "line": record["line"]},
        "native_disagreements": result["native_disagreements"],
        "native_note": result["native_note"],
    }
    if record["stats"] is None:
        report["diff"] = None
        report["reason"] = (
            f"the walkthrough only says see {record['stats_ref']}; check {record['stats_ref']} instead"
        )
        return report
    report["diff"] = diff_fields(record["stats"], live)
    return report


def check_item(
    wt: Walkthrough, name: str, live: dict, category: str | None = None
) -> dict:
    result = oracle_item(wt, name, category=category)
    if not result["found"]:
        return {**result, "diff": None}
    if len(result["records"]) > 1:
        return {
            **result,
            "diff": None,
            "reason": "several walkthrough items share this name; pass a category to choose one",
        }
    record = result["records"][0]
    expected = {
        key: record[key] for key in ("power", "sell_price") if record[key] is not None
    }
    live_values = {}
    if "power" in live:
        live_values["power"] = live["power"]
    if "resale" in live:
        live_values["sell_price"] = live["resale"]
    return {
        "provisional": True,
        "note": PROVISIONAL_NOTE,
        "query": name,
        "found": True,
        "name": record["name"],
        "source": {"section": record["section"], "line": record["line"]},
        "diff": diff_fields(expected, live_values),
    }


def _name_key(name: str) -> str:
    key = re.sub(r"[^a-z]", "", name.casefold())
    return NAME_ALIASES.get(key, key)


def check_floor(wt: Walkthrough, floor: int, live_species: list[str]) -> dict:
    result = oracle_floor(wt, floor)
    if not result["found"]:
        return {**result, "diff": None}
    record = result["record"]
    live_by_key = {_name_key(s): s.replace("_", " ").title() for s in live_species}
    walk_keys = {_name_key(m) for m in record["monsters"]}
    return {
        "provisional": True,
        "note": PROVISIONAL_NOTE,
        "query": floor,
        "found": True,
        "source": {"section": record["heading"], "line": record["line"]},
        "diff": {
            "missing_live": [
                m for m in record["monsters"] if _name_key(m) not in live_by_key
            ],
            "live_extra": [n for k, n in live_by_key.items() if k not in walk_keys],
            "note": "the walkthrough lists only the most dangerous monsters, so live_extra is informational",
        },
    }


def live_species_name(name: str) -> str:
    """The game's spelling of a walkthrough species (Ashrua is Ashra); other names pass through."""
    return NAME_ALIASES.get(_key(name), name)


def _key(name: str) -> str:
    return re.sub(r"[^a-z]", "", name.casefold())


def check_trap(wt: Walkthrough, name: str | None, live_traps: list[dict]) -> dict:
    """Compare a walkthrough trap with the game's effects (trap_list); with no name, compare the two name sets."""
    live_by_key = {}
    for trap in live_traps:
        live_by_key[_key(trap["trap"])] = trap
        live_by_key.setdefault(_key(trap["effect"]), trap)
    base = {
        "provisional": True,
        "note": PROVISIONAL_NOTE,
        "native_note": TRAP_NATIVE_NOTE,
    }
    if name is None:
        walk_keys = {_key(t["name"]) for t in wt.traps}
        live_keys = {_key(t["trap"]) for t in live_traps}
        return {
            **base,
            "matched": [t["name"] for t in wt.traps if _key(t["name"]) in live_keys],
            "walkthrough_only": [
                t["name"] for t in wt.traps if _key(t["name"]) not in live_by_key
            ],
            "live_only": [
                t["trap"] for t in live_traps if _key(t["trap"]) not in walk_keys
            ],
            "live_count": len(live_traps),
            "walkthrough_count": len(wt.traps),
        }
    result = oracle_trap(wt, name)
    if not result["found"]:
        return {**result, "diff": None}
    record = result["record"]
    report = {
        **base,
        "query": name,
        "found": True,
        "name": record["name"],
        "source": {"section": record["section"], "line": record["line"]},
    }
    live = live_by_key.get(_key(record["name"]))
    if live is None:
        return {
            **report,
            "diff": None,
            "reason": f"the game has no trap effect named {record['name']}; its effects are {sorted(t['trap'] for t in live_traps)}",
        }
    live_name = (
        live["trap"] if _key(live["trap"]) != _key(record["name"]) else record["name"]
    )
    report["diff"] = diff_fields(
        {"name": record["name"], "description": record["description"]},
        {"name": live_name, "effect": live["effect"], "index": live["index"]},
    )
    return report


def check_fusion_trait(
    wt: Walkthrough, name: str, live: dict, native: dict | None = None
) -> dict:
    """Compare a chart species' trait, mapped to the native talent name, with the game's transferable traits (fusion_trait_info)."""
    result = oracle_fusion_trait(wt, name, native=native)
    if not result["found"]:
        return {**result, "diff": None}
    record = result["record"]
    report = {
        "provisional": True,
        "note": PROVISIONAL_NOTE,
        "query": name,
        "found": True,
        "name": record["name"],
        "trait": record["trait"],
        "source": {"section": record["section"], "line": record["line"]},
        "native_disagreements": result["native_disagreements"],
        "native_notes": result["native_notes"],
        "native_note": result["native_note"],
    }
    mapped = TRAIT_ALIASES.get(record["trait"])
    if mapped is None:
        return {**report, "diff": None, "reason": UNMAPPED_TRAIT}
    report["diff"] = diff_fields(
        {"transferable": [mapped]},
        {
            "transferable": sorted(live["transferable"]),
            "traits": live["traits"],
            "mask": live["mask"],
            "species": live["species"],
        },
    )
    return report


def check_building(
    wt: Walkthrough, name: str | None, live_buildings: list[dict]
) -> dict:
    """Compare a walkthrough building cost with the game's price (building_list); with no name, compare which buildings each side has."""
    live_by_id = {b["id"]: b for b in live_buildings}
    base = {
        "provisional": True,
        "note": PROVISIONAL_NOTE,
        "native_note": BUILDING_NATIVE_NOTE,
    }
    if name is None:
        mapped = {BUILDING_IDS.get(b["name"]) for b in wt.buildings}
        return {
            **base,
            "matched": [
                b["name"]
                for b in wt.buildings
                if BUILDING_IDS.get(b["name"]) in live_by_id
            ],
            "walkthrough_only": [
                b["name"]
                for b in wt.buildings
                if BUILDING_IDS.get(b["name"]) not in live_by_id
            ],
            "live_only": [b["id"] for b in live_buildings if b["id"] not in mapped],
        }
    result = oracle_building(wt, name)
    if not result["found"]:
        return {**result, "diff": None}
    record = result["record"]
    report = {
        **base,
        "query": name,
        "found": True,
        "name": record["name"],
        "game_id": result["game_id"],
        "source": {"section": record["section"], "line": record["line"]},
    }
    live = live_by_id.get(result["game_id"])
    if live is None:
        return {
            **report,
            "diff": None,
            "reason": f"the game has no building with id {result['game_id']}",
        }
    report["diff"] = diff_fields(
        {"cost": record["cost"]},
        {"cost": live["price"], "id": live["id"], "name": live["name"]},
    )
    return report
