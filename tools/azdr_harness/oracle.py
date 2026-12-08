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
NAME_ALIASES = {"balloon": "baloon"}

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
    unparsed: list = field(default_factory=list)

    def to_dict(self) -> dict:
        return {
            "provisional": True,
            "note": PROVISIONAL_NOTE,
            "source": SOURCE,
            "items": self.items,
            "monsters": self.monsters,
            "floors": self.floors,
            "unparsed": self.unparsed,
        }


def parse_walkthrough(text: str) -> Walkthrough:
    wt = Walkthrough()
    lines = text.splitlines()
    _parse_item_tables(lines, wt)
    _parse_monster_book(lines, wt)
    _parse_floors(lines, wt)
    return wt


def load_walkthrough(path: Path | None = None) -> Walkthrough:
    return parse_walkthrough((path or WALKTHROUGH_PATH).read_text(encoding="utf-8"))


def write_cache(wt: Walkthrough, path: Path | None = None) -> Path:
    target = path or CACHE_PATH
    target.parent.mkdir(parents=True, exist_ok=True)
    target.write_text(json.dumps(wt.to_dict(), indent=2) + "\n", encoding="utf-8")
    return target


# --- item tables -----------------------------------------------------------


def _parse_item_tables(lines: list[str], wt: Walkthrough) -> None:
    in_items = False
    section = section_line = None
    fence: list[tuple[int, str]] | None = None
    for number, line in enumerate(lines, start=1):
        if line.startswith("```"):
            if fence is None:
                fence = []
            else:
                if in_items and section:
                    _parse_item_fence(fence, section, section_line, wt)
                fence = None
            continue
        if fence is not None:
            fence.append((number, line))
            continue
        heading = HEADING.match(line)
        if not heading:
            continue
        level, title = len(heading[1]), heading[2]
        if level == 2:
            in_items = title.startswith("4.")
            section = section_line = None
        elif level == 3:
            section, section_line = re.sub(r"^\d\.[A-Z] ", "", title), number
        elif level == 4:
            section, section_line = title, number


def _parse_item_fence(fence, section, section_line, wt: Walkthrough) -> None:
    header = next((text for _, text in fence if text.strip()), "")
    has_power = "Power" in header
    text_field = "attributes" if "Attributes" in header else "usage"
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
            previous[text_field] = " ".join(
                filter(None, [previous[text_field], text.strip()])
            )
            continue
        in_header = False
        record = _parse_item_row(
            number, text, has_power, text_field, section, section_line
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
