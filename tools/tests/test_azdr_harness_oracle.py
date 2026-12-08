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


# --- table rows outside a fence ---------------------------------------------

HEADER_ONLY_FENCE = """\
## 4. Items

### 4.E Special/Quest Items

```text
Name        Found From  Usage
```

Blue Collar  Level 12   Allows 2 familiars at once and allows
                          fusion
Guru's Pot   Level 15   Allows restarting of windmills
```text
Meat         Weadog     It throws them to distract your familiars
                          and will restore mp
Octopus      Stand in
 Dumplings     Town     Restores hp and Fur loves them
Healing Herb Level 28   Heals Cherrl's illness
Blue Cape    Level 20   The cape of the bar owner's lost lover
```

Prose after the table that is not a row.
"""


def test_rows_after_a_header_only_fence_are_parsed():
    wt = oracle.parse_walkthrough(HEADER_ONLY_FENCE)

    (collar,) = item_records(wt, "Blue Collar")
    (pot,) = item_records(wt, "Guru's Pot")
    assert collar["usage"] == "Level 12 Allows 2 familiars at once and allows fusion"
    assert pot["usage"] == "Level 15 Allows restarting of windmills"
    assert pot["line"] == line_of(HEADER_ONLY_FENCE, "Guru's Pot")
    assert collar["section"] == "Special/Quest Items"


def test_a_fence_without_its_own_header_continues_the_previous_table():
    wt = oracle.parse_walkthrough(HEADER_ONLY_FENCE)

    (meat,) = item_records(wt, "Meat")
    assert meat["line"] == line_of(HEADER_ONLY_FENCE, "Meat")
    assert "restore mp" in meat["usage"]
    assert item_records(wt, "Blue Cape")


def test_prose_after_the_rows_is_not_a_row():
    wt = oracle.parse_walkthrough(HEADER_ONLY_FENCE)

    assert not any("Prose after" in e["text"] for e in wt.unparsed)
    assert not any(r["name"].startswith("Prose") for r in wt.items)


def test_found_from_row_whose_name_overruns_its_column_is_reported_not_guessed():
    wt = oracle.parse_walkthrough(HEADER_ONLY_FENCE)

    assert item_records(wt, "Healing Herb Level 28") == []
    bad = [e for e in wt.unparsed if e["text"].startswith("Healing Herb")]
    assert len(bad) == 1 and bad[0]["line"] == line_of(
        HEADER_ONLY_FENCE, "Healing Herb"
    )


def test_found_from_wrapped_name_is_reported_and_drops_the_half_row():
    wt = oracle.parse_walkthrough(HEADER_ONLY_FENCE)

    assert item_records(wt, "Octopus") == []
    lines = {e["line"] for e in wt.unparsed}
    assert line_of(HEADER_ONLY_FENCE, "Octopus") in lines
    assert line_of(HEADER_ONLY_FENCE, " Dumplings") in lines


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


# --- traps, fusion traits, building costs -----------------------------------

TRAPS = """\
## 3. The Tower

### 3.C Traps

Intro prose.

```text
Name          Description
```

Bomb          4-way damage that destroys any items it hits
Slam          Drops a large spiked ball on the target for medium
                to low damage
Go Up         Sends the target to the next level up
Monster Den   Drops a huge amount of monsters into a room when
                you walk in.
Oddball

### 3.D The Most Dangerous Monsters On Each Floor

Bomb          Not a trap row
"""

FUSION = """\
## 5. Familiars

### 5.C Fusing Monsters

Prose.

#### Fusion Trait Chart

```text
Monster Name        Trait
```

Arachne/Ashrua      Attack Doubled
Block/Metal         Hard
                      (Defense Doubled)
Dreamin             Sleep-Proof
Stealth             Rust-Proof
                      (Good for trolls only.  It keeps their
                       equiped weapons from rusting)
Lonely

Here is some prose after the chart.
"""

BUILDINGS = """\
## 2. The Town

### 2.B Building Buildings And Upgrading Your House

#### Temple

```text
Cost:          4000g
Suggested by:  Your Mom
Purpose:       Gain respect and get new building ideas from
               Jorda in the future.
```

#### Racing Circuit

```text
Cost:          30,000g
Suggested by:  Silver (guy who lives in the NW corner of town
               and has Nyuels in his house)
Purpose:       Race on Nyuels
```

#### Swimming Pool

Opened by:  Find the water medal.
Purpose:    To see your girlfriends in bathing suits.

#### Broken Cost

```text
Cost:          lots
Suggested by:  Nobody
Purpose:       Test
```

### 2.C Getting Girlfriends

#### Not A Building

```text
Cost:          1g
Suggested by:  X
Purpose:       Outside 2.B
```
"""


def by_name(records, name):
    return [r for r in records if r["name"] == name]


def test_trap_rows_follow_the_header_only_fence():
    wt = oracle.parse_walkthrough(TRAPS)

    assert [t["name"] for t in wt.traps] == ["Bomb", "Slam", "Go Up", "Monster Den"]
    (slam,) = by_name(wt.traps, "Slam")
    assert slam["description"] == (
        "Drops a large spiked ball on the target for medium to low damage"
    )
    assert slam["section"] == "3.C Traps"
    assert slam["line"] == line_of(TRAPS, "Slam")


def test_trap_row_without_a_description_is_reported():
    wt = oracle.parse_walkthrough(TRAPS)

    bad = [e for e in wt.unparsed if e["kind"] == "trap"]
    assert [(e["text"], e["line"]) for e in bad] == [
        ("Oddball", line_of(TRAPS, "Oddball"))
    ]
    assert bad[0]["reason"]


def test_trap_table_stops_at_the_next_heading():
    wt = oracle.parse_walkthrough(TRAPS)

    assert len(by_name(wt.traps, "Bomb")) == 1


def test_fusion_chart_splits_slash_names_into_one_record_per_species():
    wt = oracle.parse_walkthrough(FUSION)

    arachne, ashrua = (by_name(wt.fusion_traits, n)[0] for n in ("Arachne", "Ashrua"))
    assert arachne["trait"] == ashrua["trait"] == "Attack Doubled"
    assert arachne["group"] == ["Arachne", "Ashrua"]
    assert arachne["line"] == ashrua["line"] == line_of(FUSION, "Arachne/Ashrua")
    assert arachne["section"] == "Fusion Trait Chart"


def test_fusion_chart_joins_the_wrapped_description_lines():
    wt = oracle.parse_walkthrough(FUSION)

    (block,) = by_name(wt.fusion_traits, "Block")
    (stealth,) = by_name(wt.fusion_traits, "Stealth")
    assert block["trait"] == "Hard" and block["description"] == "(Defense Doubled)"
    assert stealth["description"] == (
        "(Good for trolls only. It keeps their equiped weapons from rusting)"
    )
    (dreamin,) = by_name(wt.fusion_traits, "Dreamin")
    assert dreamin["description"] is None


def test_fusion_chart_row_without_a_trait_is_reported():
    wt = oracle.parse_walkthrough(FUSION)

    bad = [e for e in wt.unparsed if e["kind"] == "fusion_trait"]
    assert [e["text"] for e in bad] == ["Lonely"]
    assert not any("prose after" in e["text"] for e in wt.unparsed)


def test_building_blocks_parse_cost_suggester_and_purpose():
    wt = oracle.parse_walkthrough(BUILDINGS)

    (temple,) = by_name(wt.buildings, "Temple")
    assert temple["cost"] == 4000
    assert temple["suggested_by"] == "Your Mom"
    assert temple["purpose"] == (
        "Gain respect and get new building ideas from Jorda in the future."
    )
    assert temple["section"] == "2.B Building Buildings And Upgrading Your House"
    assert temple["line"] == line_of(BUILDINGS, "#### Temple")
    (circuit,) = by_name(wt.buildings, "Racing Circuit")
    assert circuit["cost"] == 30000
    assert "Nyuels in his house" in circuit["suggested_by"]


def test_building_headings_without_a_readable_cost_are_reported():
    wt = oracle.parse_walkthrough(BUILDINGS)

    assert [b["name"] for b in wt.buildings] == ["Temple", "Racing Circuit"]
    bad = {e["text"]: e for e in wt.unparsed if e["kind"] == "building"}
    assert set(bad) == {"Swimming Pool", "Broken Cost"}
    assert bad["Swimming Pool"]["line"] == line_of(BUILDINGS, "#### Swimming Pool")
    assert "Cost" in bad["Broken Cost"]["reason"]


def test_real_traps_include_monster_den_and_every_line_is_accounted_for(real):
    names = [t["name"] for t in real.traps]

    # The task text said about 19; the walkthrough lists 18, and the game's 18 effects differ by one name each way.
    assert len(names) == 18
    assert "Monster Den" in names and "Go Up" in names and "Blinder" in names
    assert not [e for e in real.unparsed if e["kind"] == "trap"]
    (rust,) = by_name(real.traps, "Rust")
    assert rust["description"].endswith("rust proof")


def test_real_fusion_chart_covers_every_species_row(real):
    species = {t["name"] for t in real.fusion_traits}

    assert {"Arachne", "Ashrua", "Zu", "Kewne", "Pickett", "Univern"} <= species
    assert not [e for e in real.unparsed if e["kind"] == "fusion_trait"]
    (viper,) = by_name(real.fusion_traits, "Viper")
    assert viper["trait"] == "Attack Lowering Attack"


def test_real_buildings_account_for_every_heading_under_2b(real):
    text = (ROOT / "docs" / "walkthrough.md").read_text(encoding="utf-8")
    lines = text.splitlines()
    start = next(i for i, l in enumerate(lines) if l.startswith("### 2.B "))
    end = next(i for i, l in enumerate(lines) if l.startswith("### 2.C "))
    headings = [l[5:] for l in lines[start:end] if l.startswith("#### ")]
    parsed = {b["heading"] for b in real.buildings}
    reported = {e["text"] for e in real.unparsed if e["kind"] == "building"}

    assert set(headings) == parsed | reported
    assert len(parsed) == 16
    assert reported == {"Swimming Pool", "Octopus Ball Stand", "T-shirt Stand"}
    (circuit,) = by_name(real.buildings, "Racing Circuit")
    assert circuit["cost"] == 30000
    assert lines[circuit["line"] - 1] == "#### Racing Circuit"


def test_real_4e_rows_outside_the_fence_are_parsed(real):
    special = {i["name"] for i in real.items if i["section"].startswith("Special")}

    assert {"Blue Collar", "Guru's Pot", "Meat", "Blue Cape"} <= special
    unparsed_text = " ".join(e["text"] for e in real.unparsed if e["kind"] == "item")
    assert "Octopus" in unparsed_text and "Seraphim" in unparsed_text


# --- trap, fusion trait and building lookups and diffs -----------------------

LIVE_TRAPS = [
    {"trap": "Bomb", "effect": "Bomb", "index": 7},
    {"trap": "Go up", "effect": "GoUp", "index": 10},
    {"trap": "Go down", "effect": "GoDown", "index": 17},
    {"trap": "Slam", "effect": "Slam", "index": 0},
]


def test_trap_lookup_returns_the_record_with_its_source():
    wt = oracle.parse_walkthrough(TRAPS)

    result = oracle.oracle_trap(wt, "monster den")

    assert result["found"] is True
    assert result["record"]["name"] == "Monster Den"
    assert result["record"]["line"] == line_of(TRAPS, "Monster Den")
    assert result["provisional"] is True and "TASK-036" in result["note"]


def test_trap_lookup_of_an_unknown_name_lists_candidates():
    wt = oracle.parse_walkthrough(TRAPS)

    result = oracle.oracle_trap(wt, "nope")

    assert result["found"] is False and result["candidates"] == []


def test_check_trap_matches_the_live_name_ignoring_case_and_marks_the_description_uncomparable():
    wt = oracle.parse_walkthrough(TRAPS)

    result = oracle.check_trap(wt, "Go Up", LIVE_TRAPS)

    assert result["diff"]["match"] == ["name"]
    assert result["diff"]["mismatch"] == []
    assert result["diff"]["not_comparable"][0]["field"] == "description"
    assert result["diff"]["live_only"]["effect"] == "GoUp"
    assert result["source"]["line"] == line_of(TRAPS, "Go Up")


def test_check_trap_states_when_the_game_has_no_such_effect():
    wt = oracle.parse_walkthrough(TRAPS)

    result = oracle.check_trap(wt, "Monster Den", LIVE_TRAPS)

    assert result["found"] is True and result["diff"] is None
    assert "no trap effect" in result["reason"]
    assert result["provisional"] is True


def test_check_trap_without_a_name_reports_the_set_difference():
    wt = oracle.parse_walkthrough(TRAPS)

    result = oracle.check_trap(wt, None, LIVE_TRAPS)

    assert result["walkthrough_only"] == ["Monster Den"]
    assert result["live_only"] == ["Go down"]
    assert result["matched"] == ["Bomb", "Slam", "Go Up"]
    assert result["provisional"] is True


NATIVE_TRAITS = {
    "Arachne": {
        "mask": 8,
        "traits": ["Strength Increased"],
        "transferable": ["Strength Increased"],
    },
    "Ashra": {
        "mask": 8,
        "traits": ["Strength Increased"],
        "transferable": ["Strength Increased"],
    },
    "Block": {"mask": 16, "traits": ["Hard"], "transferable": ["Hard"]},
    "Dreamin": {
        "mask": 33554432,
        "traits": ["Sleep-proof"],
        "transferable": ["Sleep-proof"],
    },
    "Stealth": {"mask": 65536, "traits": ["Rustproof"], "transferable": ["Rustproof"]},
    "Viper": {
        "mask": 16384,
        "traits": ["Lowering ATK may not work"],
        "transferable": ["Lowering ATK may not work"],
    },
}


def test_fusion_lookup_returns_the_trait_with_source_and_native_traits():
    wt = oracle.parse_walkthrough(FUSION)

    result = oracle.oracle_fusion_trait(wt, "ashrua", native=NATIVE_TRAITS)

    assert result["found"] is True
    assert result["record"]["trait"] == "Attack Doubled"
    assert result["record"]["line"] == line_of(FUSION, "Arachne/Ashrua")
    assert result["native"]["traits"] == ["Strength Increased"]
    assert result["native_disagreements"] == []
    assert result["provisional"] is True


def test_fusion_lookup_reports_a_trait_the_native_catalog_does_not_have():
    wt = oracle.parse_walkthrough(FUSION)
    native = {**NATIVE_TRAITS, "Block": {"mask": 0, "traits": [], "transferable": []}}

    result = oracle.oracle_fusion_trait(wt, "Block", native=native)

    assert result["native_disagreements"] == [
        {
            "walkthrough": "Hard",
            "native": [],
            "reason": "the native catalog does not give this species that trait",
        }
    ]


def test_fusion_lookup_attaches_the_native_notes_that_disagree_with_the_chart():
    wt = oracle.parse_walkthrough(FUSION)

    result = oracle.oracle_fusion_trait(wt, "Block", native=NATIVE_TRAITS)

    assert result["native_notes"] == []
    stealth = oracle.oracle_fusion_trait(wt, "Stealth", native=NATIVE_TRAITS)
    assert "trolls only" in stealth["native_notes"][0]
    viper_wt = oracle.parse_walkthrough(FUSION.replace("Dreamin", "Viper   "))
    assert oracle.oracle_fusion_trait(viper_wt, "Viper", native=NATIVE_TRAITS)[
        "native_notes"
    ]


def test_a_chart_trait_with_no_native_mapping_is_stated_not_guessed():
    wt = oracle.parse_walkthrough(FUSION.replace("Rust-Proof", "Shiny-Proof"))

    result = oracle.oracle_fusion_trait(wt, "Stealth", native=NATIVE_TRAITS)

    assert result["native_disagreements"][0]["reason"].startswith(
        "no native trait name is mapped"
    )


def test_check_fusion_trait_diffs_transferable_traits_with_the_walkthrough_mapped_names():
    wt = oracle.parse_walkthrough(FUSION)
    live = {
        "species": "Block",
        "mask": 16,
        "traits": ["Hard"],
        "transferable": ["Hard"],
    }

    result = oracle.check_fusion_trait(wt, "Block", live, native=NATIVE_TRAITS)

    assert result["diff"]["match"] == ["transferable"]
    assert result["diff"]["live_only"]["mask"] == 16
    assert result["source"]["line"] == line_of(FUSION, "Block/Metal")


def test_check_fusion_trait_reports_a_mismatch_and_extra_live_traits():
    wt = oracle.parse_walkthrough(FUSION)
    live = {
        "species": "Block",
        "mask": 24,
        "traits": ["Hard", "Quick"],
        "transferable": ["Hard", "Quick"],
    }

    result = oracle.check_fusion_trait(wt, "Block", live, native=NATIVE_TRAITS)

    assert result["diff"]["mismatch"] == [
        {"field": "transferable", "expected": ["Hard"], "live": ["Hard", "Quick"]}
    ]


def test_check_fusion_trait_of_an_unmapped_trait_is_not_comparable():
    wt = oracle.parse_walkthrough(FUSION.replace("Rust-Proof", "Shiny-Proof"))
    live = {"species": "Stealth", "mask": 0, "traits": [], "transferable": []}

    result = oracle.check_fusion_trait(wt, "Stealth", live, native=NATIVE_TRAITS)

    assert result["diff"] is None and "no native trait name" in result["reason"]


def test_every_trait_in_the_real_chart_is_mapped_to_a_native_name(real):
    unmapped = {t["trait"] for t in real.fusion_traits} - set(oracle.TRAIT_ALIASES)

    assert unmapped == set()


def test_real_chart_traits_agree_with_the_shipped_native_catalog_except_where_stated(
    real,
):
    native = oracle.load_native_traits()
    disagreements = {
        t["name"]: oracle.oracle_fusion_trait(real, t["name"], native=native)[
            "native_disagreements"
        ]
        for t in real.fusion_traits
    }

    assert {k for k, v in disagreements.items() if v} == set()


def test_native_traits_load_masks_and_transferable_names_from_the_catalog():
    native = oracle.load_native_traits()

    assert native["Kewne"]["traits"] == ["Unbrainwashable", "Survives fusion"]
    assert native["Kewne"]["transferable"] == ["Unbrainwashable"]
    assert native["Dragon"]["traits"] == ["Abduct-proof"]
    assert native["Dragon"]["transferable"] == []


LIVE_BUILDINGS = [
    {"id": "temple", "name": "Renovate the temple", "price": 4000},
    {"id": "circuit", "name": "Build the racetrack", "price": 30000},
    {"id": "arcade", "name": "Build the amusement center", "price": 3000},
]


def test_building_lookup_returns_cost_and_source():
    wt = oracle.parse_walkthrough(BUILDINGS)

    result = oracle.oracle_building(wt, "racing")

    assert result["found"] is True
    assert result["record"]["cost"] == 30000
    assert result["record"]["line"] == line_of(BUILDINGS, "#### Racing Circuit")
    assert result["game_id"] == "circuit"
    assert result["provisional"] is True


def test_check_building_diffs_cost_against_the_live_price():
    wt = oracle.parse_walkthrough(BUILDINGS)

    ok = oracle.check_building(wt, "Racing Circuit", LIVE_BUILDINGS)
    assert ok["diff"]["match"] == ["cost"]
    assert ok["diff"]["live_only"]["id"] == "circuit"

    wt_bad = oracle.parse_walkthrough(BUILDINGS.replace("30,000g", "40000g"))
    bad = oracle.check_building(wt_bad, "Racing Circuit", LIVE_BUILDINGS)
    assert bad["diff"]["mismatch"] == [
        {"field": "cost", "expected": 40000, "live": 30000}
    ]


def test_check_building_states_when_the_game_has_no_such_project():
    wt = oracle.parse_walkthrough(BUILDINGS)

    result = oracle.check_building(wt, "Temple", [LIVE_BUILDINGS[1]])

    assert result["diff"] is None and "no building" in result["reason"]


def test_check_building_without_a_name_lists_both_set_differences():
    wt = oracle.parse_walkthrough(BUILDINGS)

    result = oracle.check_building(wt, None, LIVE_BUILDINGS)

    assert result["matched"] == ["Temple", "Racing Circuit"]
    assert result["live_only"] == ["arcade"]
    assert result["walkthrough_only"] == []


def test_every_real_building_is_mapped_to_a_game_id(real):
    mapped = {b["name"] for b in real.buildings} - set(oracle.BUILDING_IDS)

    assert mapped == set()


def test_check_results_state_that_the_native_doc_has_no_trap_or_building_data():
    wt = oracle.parse_walkthrough(TRAPS + BUILDINGS)

    assert (
        "Monsters-Familiars.md"
        in oracle.check_trap(wt, "Bomb", LIVE_TRAPS)["native_note"]
    )
    assert (
        "Monsters-Familiars.md"
        in oracle.check_building(wt, "Temple", LIVE_BUILDINGS)["native_note"]
    )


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
