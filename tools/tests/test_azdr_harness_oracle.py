import json
import re
import sys
from pathlib import Path

import pytest

sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from azdr_harness import oracle  # noqa: E402

ROOT = Path(__file__).resolve().parents[2]

ITEMS = """\
# Walkthrough

## 1. Getting Started

```text
Name  Power
Ignored    9     Not in the items section              1g
```

## 4. Items

### 4.B Weapons

#### Swords

Intro text.

```text
Name      Power   Attributes                           Sell Price

Gold        1     Don't rust                                1000g
Copper      2                                                 50g
Fire        5     Fire genus                                 400g
Blizzard    5     Water genus                                400g
Holy*+++    7     Holy sword with divine protection        10000g
Seraphim    8     Guy's keepsake sword (Appears to          1000g
                    be a plain, normal sword)
```

### 4.D Magical

#### Balls

```text
Name        Usage                                     Sell Price
                                                     (0 charges)

Fire       Medium fire damage                            300g
Acid Rain  Rain hits all enemies in room for             800g
             heavy water damage
```

### 4.E Special/Quest Items

```text
Name        Found From  Usage

Blue Collar  Level 12   Allows 2 familiars at once
Seraphim
 Sword       Level 40   Your father's keepsake sword
```
"""

MONSTERS = """\
## 5. Familiars

### 5.D (Fire) Page 1 of Monster Book

#### 1. Kewne

Starting Stats:  HP 12   MP 100
                 ATK 6   DEF 6

Magic Spell: Brid (Natural)

Habitat: Monsbaiya

Fusion Traits: Unbrainwashable

Command(s)/Ability: None

  A KEWNE is a dragon.

#### 2. Dragon

Starting Stats: (see KID)

Magic Spell: Breath (Natural)

Habitat: Cave

Fusion Traits: None

Command(s)/Ability: Eats Metal

#### 3. Kid

Starting Stats:  HP 12  MP 60
                 ATK 7  DEF 5

Magic Spell: Breath (Natural)

Habitat: Cave

#### 4. Broken

Nothing useful in this block.
"""

FLOORS = """\
## 3. The Tower

### 3.D The Most Dangerous Monsters On Each Floor

Intro.

#### Floor(s) 1 - 2

Troll - These guys are pretty strong against a brand new
        monster tamer.
Ghosh - This guy is annoying.

#### Floor(s) 3

Balloon - These guys are hard at first.
"""


def line_of(text, needle):
    for number, line in enumerate(text.splitlines(), start=1):
        if line.startswith(needle):
            return number
    raise AssertionError(needle)


def item_records(wt, name, category=None):
    return [
        r
        for r in wt.items
        if r["name"] == name and (category is None or r["category"] == category)
    ]


# --- item tables -----------------------------------------------------------


def test_weapon_row_parses_power_attributes_and_price():
    wt = oracle.parse_walkthrough(ITEMS)

    (gold,) = item_records(wt, "Gold")
    assert gold["power"] == 1
    assert gold["attributes"] == "Don't rust"
    assert gold["sell_price"] == 1000
    assert gold["category"] == "Swords"
    assert gold["rare"] is False


def test_row_without_attributes_keeps_an_empty_description():
    wt = oracle.parse_walkthrough(ITEMS)

    (copper,) = item_records(wt, "Copper")
    assert copper["power"] == 2
    assert copper["attributes"] == ""
    assert copper["sell_price"] == 50


def test_rare_and_footnote_marks_are_split_off_the_name():
    wt = oracle.parse_walkthrough(ITEMS)

    (holy,) = item_records(wt, "Holy")
    assert holy["rare"] is True
    assert holy["marks"] == "*+++"
    assert holy["sell_price"] == 10000


def test_indented_continuation_lines_extend_the_description():
    wt = oracle.parse_walkthrough(ITEMS)

    (seraphim,) = item_records(wt, "Seraphim", "Swords")
    assert seraphim["attributes"] == (
        "Guy's keepsake sword (Appears to be a plain, normal sword)"
    )


def test_usage_tables_have_no_power_and_join_wrapped_usage():
    wt = oracle.parse_walkthrough(ITEMS)

    (acid,) = item_records(wt, "Acid Rain")
    assert acid["power"] is None
    assert acid["usage"] == "Rain hits all enemies in room for heavy water damage"
    assert acid["sell_price"] == 800


def test_records_carry_the_source_heading_and_line():
    wt = oracle.parse_walkthrough(ITEMS)

    (gold,) = item_records(wt, "Gold")
    assert gold["line"] == line_of(ITEMS, "Gold ")
    assert gold["section"] == "Swords"
    assert gold["section_line"] == line_of(ITEMS, "#### Swords")


def test_fences_outside_the_items_section_are_ignored():
    wt = oracle.parse_walkthrough(ITEMS)

    assert item_records(wt, "Ignored") == []


def test_header_continuation_lines_are_not_reported():
    wt = oracle.parse_walkthrough(ITEMS)

    assert not any("(0 charges)" in entry["text"] for entry in wt.unparsed)


def test_row_without_a_body_is_reported_with_its_line():
    wt = oracle.parse_walkthrough(ITEMS)

    bad = [e for e in wt.unparsed if e["kind"] == "item" and e["text"] == "Seraphim"]
    assert len(bad) == 1
    bare = [
        n for n, line in enumerate(ITEMS.splitlines(), start=1) if line == "Seraphim"
    ]
    assert bad[0]["line"] == bare[0]
    assert bad[0]["reason"]


def test_a_table_without_a_price_column_still_parses_rows():
    wt = oracle.parse_walkthrough(ITEMS)

    (collar,) = item_records(wt, "Blue Collar")
    assert collar["sell_price"] is None
    assert "Allows 2 familiars at once" in collar["usage"]


# --- monster book ----------------------------------------------------------


def test_monster_block_parses_stats_and_fields():
    wt = oracle.parse_walkthrough(MONSTERS)

    kewne = next(m for m in wt.monsters if m["name"] == "Kewne")
    assert kewne["number"] == 1
    assert kewne["stats"] == {"hp": 12, "mp": 100, "atk": 6, "def": 6}
    assert kewne["spell"] == "Brid (Natural)"
    assert kewne["habitat"] == "Monsbaiya"
    assert kewne["fusion_traits"] == "Unbrainwashable"
    assert kewne["ability"] == "None"
    assert kewne["page"] == "5.D (Fire) Page 1 of Monster Book"
    assert kewne["line"] == line_of(MONSTERS, "#### 1. Kewne")


def test_see_reference_is_recorded_instead_of_stats():
    wt = oracle.parse_walkthrough(MONSTERS)

    dragon = next(m for m in wt.monsters if m["name"] == "Dragon")
    assert dragon["stats"] is None
    assert dragon["stats_ref"] == "KID"
    assert not any(e["text"].endswith("Dragon") for e in wt.unparsed)


def test_monster_block_without_stats_is_reported():
    wt = oracle.parse_walkthrough(MONSTERS)

    assert not any(m["name"] == "Broken" for m in wt.monsters)
    (bad,) = [e for e in wt.unparsed if e["kind"] == "monster"]
    assert "Broken" in bad["text"]
    assert bad["line"] == line_of(MONSTERS, "#### 4. Broken")
    assert "Starting Stats" in bad["reason"]


def test_block_missing_optional_fields_still_parses():
    wt = oracle.parse_walkthrough(MONSTERS)

    kid = next(m for m in wt.monsters if m["name"] == "Kid")
    assert kid["fusion_traits"] is None
    assert kid["ability"] is None


# --- floors ----------------------------------------------------------------


def test_floor_ranges_list_the_named_monsters():
    wt = oracle.parse_walkthrough(FLOORS)

    first, second = wt.floors
    assert first["floors"] == [1, 2]
    assert first["monsters"] == ["Troll", "Ghosh"]
    assert first["line"] == line_of(FLOORS, "#### Floor(s) 1 - 2")
    assert second["floors"] == [3, 3]
    assert second["monsters"] == ["Balloon"]


def test_floor_lookup_finds_the_range_that_covers_the_floor():
    wt = oracle.parse_walkthrough(FLOORS)

    result = oracle.oracle_floor(wt, 2)
    assert result["found"] is True
    assert result["record"]["monsters"] == ["Troll", "Ghosh"]
    assert oracle.oracle_floor(wt, 9)["found"] is False


# --- lookups and the provisional label ------------------------------------


def test_item_lookup_returns_every_exact_match_across_categories():
    wt = oracle.parse_walkthrough(ITEMS)

    result = oracle.oracle_item(wt, "fire")
    assert result["found"] is True
    assert sorted(r["category"] for r in result["records"]) == ["Balls", "Swords"]


def test_item_lookup_can_filter_by_category():
    wt = oracle.parse_walkthrough(ITEMS)

    result = oracle.oracle_item(wt, "Fire", category="Balls")
    assert [r["category"] for r in result["records"]] == ["Balls"]


def test_item_lookup_accepts_a_unique_prefix_and_refuses_an_ambiguous_one():
    wt = oracle.parse_walkthrough(ITEMS)

    assert oracle.oracle_item(wt, "Acid")["records"][0]["name"] == "Acid Rain"
    ambiguous = oracle.oracle_item(wt, "Bl")
    assert ambiguous["found"] is False
    assert ambiguous["candidates"] == ["Blizzard", "Blue Collar"]
    assert oracle.oracle_item(wt, "nothing")["found"] is False


def test_monster_lookup_is_case_insensitive():
    wt = oracle.parse_walkthrough(MONSTERS)

    result = oracle.oracle_monster(wt, "kewne")
    assert result["found"] is True
    assert result["record"]["stats"]["hp"] == 12


@pytest.mark.parametrize(
    "result_factory",
    [
        lambda wt: oracle.oracle_item(wt, "Gold"),
        lambda wt: oracle.oracle_item(wt, "nothing"),
        lambda wt: oracle.oracle_monster(wt, "Kewne"),
        lambda wt: oracle.oracle_floor(wt, 1),
        lambda wt: oracle.oracle_floor(wt, 99),
    ],
)
def test_every_result_is_labeled_provisional(result_factory):
    wt = oracle.parse_walkthrough(ITEMS + MONSTERS + FLOORS)

    result = result_factory(wt)
    assert result["provisional"] is True
    assert "decomp" in result["note"]
    assert "TASK-036" in result["note"]


# --- native cross-check ----------------------------------------------------


def test_native_disagreement_is_stated_for_monsters():
    wt = oracle.parse_walkthrough(MONSTERS)
    native = {"Kewne": {"hp": 13, "mp": 100, "atk": 6, "def": 5}}

    result = oracle.oracle_monster(wt, "Kewne", native=native)

    assert result["native"] == native["Kewne"]
    assert result["native_disagreements"] == [
        {"field": "hp", "walkthrough": 12, "native": 13},
        {"field": "def", "walkthrough": 6, "native": 5},
    ]
    assert "Monsters-Familiars.md" in result["native_note"]


def test_agreeing_native_values_report_no_disagreement():
    wt = oracle.parse_walkthrough(MONSTERS)
    native = {"Kewne": {"hp": 12, "mp": 100, "atk": 6, "def": 6}}

    result = oracle.oracle_monster(wt, "Kewne", native=native)

    assert result["native_disagreements"] == []


def test_missing_native_entry_is_stated_rather_than_assumed():
    wt = oracle.parse_walkthrough(MONSTERS)

    result = oracle.oracle_monster(wt, "Kewne", native={})

    assert result["native"] is None
    assert result["native_disagreements"] is None


def test_native_units_load_from_the_shipped_catalog():
    units = oracle.load_native_units()

    assert set(units["Kewne"]) == {"hp", "mp", "atk", "def"}
    assert all(isinstance(v, int) for v in units["Kewne"].values())


# --- diff logic ------------------------------------------------------------


def test_diff_fields_splits_match_mismatch_and_unavailable():
    diff = oracle.diff_fields(
        {"hp": 12, "mp": 100, "luck": 5}, {"hp": 13, "mp": 100, "atk": 6}
    )

    assert diff["match"] == ["mp"]
    assert diff["mismatch"] == [{"field": "hp", "expected": 12, "live": 13}]
    assert diff["not_comparable"] == [{"field": "luck", "reason": "no live value"}]
    assert diff["live_only"] == {"atk": 6}


def test_check_monster_compares_walkthrough_stats_with_live_stats():
    wt = oracle.parse_walkthrough(MONSTERS)
    live = {"hp": 12, "mp": 100, "atk": 7, "def": 6, "luck": 32}

    report = oracle.check_monster(wt, "Kewne", live)

    assert report["provisional"] is True
    assert report["diff"]["match"] == ["hp", "mp", "def"]
    assert report["diff"]["mismatch"] == [{"field": "atk", "expected": 6, "live": 7}]
    assert report["diff"]["live_only"] == {"luck": 32}
    assert report["source"]["line"] == line_of(MONSTERS, "#### 1. Kewne")


def test_check_monster_refuses_a_monster_that_only_references_another():
    wt = oracle.parse_walkthrough(MONSTERS)

    report = oracle.check_monster(wt, "Dragon", {"hp": 1})

    assert report["found"] is True
    assert report["diff"] is None
    assert "KID" in report["reason"]


def test_check_item_maps_price_and_power_to_the_live_field_names():
    wt = oracle.parse_walkthrough(ITEMS)
    live = {"item": "Gold", "kind": 15, "id": 1, "power": 1, "resale": 900}

    report = oracle.check_item(wt, "Gold", live, category="Swords")

    assert report["diff"]["match"] == ["power"]
    assert report["diff"]["mismatch"] == [
        {"field": "sell_price", "expected": 1000, "live": 900}
    ]


def test_check_floor_reports_walkthrough_monsters_the_floor_lacks():
    wt = oracle.parse_walkthrough(FLOORS)

    report = oracle.check_floor(wt, 3, ["BALOON", "CYCLONE", "FLAME", "TROLL"])

    assert report["diff"]["missing_live"] == []
    assert report["diff"]["live_extra"] == ["Cyclone", "Flame", "Troll"]

    missing = oracle.check_floor(wt, 1, ["NOISE", "PULUNPA", "TROLL"])
    assert missing["diff"]["missing_live"] == ["Ghosh"]
    assert missing["diff"]["live_extra"] == ["Noise", "Pulunpa"]


# --- the real walkthrough --------------------------------------------------


@pytest.fixture(scope="module")
def real():
    return oracle.load_walkthrough()


def test_real_monster_book_accounts_for_every_heading(real):
    text = (ROOT / "docs" / "walkthrough.md").read_text(encoding="utf-8")
    headings = [line for line in text.splitlines() if re.match(r"#### \d+\. ", line)]
    failed = [e for e in real.unparsed if e["kind"] == "monster"]

    assert len(real.monsters) + len(failed) == len(headings) == 50
    assert len(real.monsters) >= 45


def test_real_monster_lines_point_at_their_headings(real):
    lines = (ROOT / "docs" / "walkthrough.md").read_text(encoding="utf-8").splitlines()
    kewne = next(m for m in real.monsters if m["name"] == "Kewne")

    assert lines[kewne["line"] - 1] == "#### 1. Kewne"
    assert kewne["stats"] == {"hp": 12, "mp": 100, "atk": 6, "def": 6}


def test_real_item_tables_parse_known_rows(real):
    (gold,) = item_records(real, "Gold", "Swords")

    assert gold["power"] == 1 and gold["sell_price"] == 1000
    lines = (ROOT / "docs" / "walkthrough.md").read_text(encoding="utf-8").splitlines()
    assert lines[gold["line"] - 1].startswith("Gold")


def test_real_floor_entries_cover_floor_one(real):
    result = oracle.oracle_floor(real, 1)

    assert result["found"] is True
    assert "Troll" in result["record"]["monsters"]


def test_every_unparsed_entry_names_its_line_and_reason(real):
    assert real.unparsed, "the walkthrough has known irregular blocks"
    for entry in real.unparsed:
        assert entry["line"] > 0 and entry["text"] and entry["reason"]


# --- cache -----------------------------------------------------------------


def test_cache_is_written_as_labeled_json(tmp_path):
    wt = oracle.parse_walkthrough(ITEMS + MONSTERS + FLOORS)
    target = tmp_path / "walkthrough.json"

    oracle.write_cache(wt, target)

    data = json.loads(target.read_text(encoding="utf-8"))
    assert data["provisional"] is True
    assert data["source"] == "docs/walkthrough.md"
    assert {"items", "monsters", "floors", "unparsed"} <= set(data)


def test_default_cache_lives_under_the_gitignored_logs_directory():
    assert oracle.CACHE_PATH == ROOT / "Logs" / "oracle" / "walkthrough.json"


def test_floor_entries_keep_hyphenated_names():
    text = (
        "### 3.D The Most Dangerous Monsters On Each Floor\n\n"
        "#### Floor(s) 8 - 9\n\n"
        "U-Boat - This guy will almost always get first attack.\n"
        "Clown - These guys are annoying.\n"
    )

    (entry,) = oracle.parse_walkthrough(text).floors
    assert entry["monsters"] == ["U-Boat", "Clown"]


def test_native_lookup_applies_the_walkthrough_spelling_aliases():
    text = (
        "### 5.D (Fire) Page 1 of Monster Book\n\n"
        "#### 8. Balloon\n\n"
        "Starting Stats:  HP 8  MP 70\n"
        "                 ATK 5  DEF 5\n"
    )
    wt = oracle.parse_walkthrough(text)
    native = {"Baloon": {"hp": 8, "mp": 70, "atk": 5, "def": 4}}

    result = oracle.oracle_monster(wt, "Balloon", native=native)

    assert result["native"] == native["Baloon"]
    assert result["native_disagreements"] == [
        {"field": "def", "walkthrough": 5, "native": 4}
    ]
