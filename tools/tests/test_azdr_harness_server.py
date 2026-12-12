import sys
from pathlib import Path

import pytest

pytest.importorskip("mcp")
sys.path.insert(0, str(Path(__file__).resolve().parents[1]))
from azdr_harness import server  # noqa: E402

EXPECTED_TOOLS = {
    "open_build",
    "close_build",
    "ping",
    "state",
    "command",
    "screenshot",
    "log_tail",
    "log_wait",
    "audio_log",
    "audio_wait",
    "oracle_item",
    "oracle_monster",
    "oracle_floor",
    "oracle_trap",
    "oracle_fusion_trait",
    "oracle_building",
    "check_trap",
    "check_fusion_trait",
    "check_building",
    "check_item",
    "check_monster",
    "check_floor",
}


def test_server_registers_the_documented_tools():
    import anyio

    tools = anyio.run(server.mcp.list_tools)

    assert EXPECTED_TOOLS <= {tool.name for tool in tools}


WALKTHROUGH = """\
## 3. The Tower

### 3.D The Most Dangerous Monsters On Each Floor

#### Floor(s) 3

Balloon - Hard at first.

## 4. Items

### 4.B Weapons

#### Swords

```text
Name      Power   Attributes                           Sell Price

Gold        1     Don't rust                                1000g
```

### 3.C Traps

```text
Name          Description
```

Bomb          4-way damage that destroys any items it hits
Monster Den   Drops a huge amount of monsters into a room

## 2. The Town

### 2.B Building Buildings And Upgrading Your House

#### Temple

```text
Cost:          4000g
Suggested by:  Your Mom
Purpose:       Gain respect.
```

## 5. Familiars

### 5.C Fusing Monsters

#### Fusion Trait Chart

```text
Monster Name        Trait
```

Arachne/Ashrua      Attack Doubled

### 5.D (Fire) Page 1 of Monster Book

#### 1. Kewne

Starting Stats:  HP 12   MP 100
                 ATK 6   DEF 6
"""


class FakeSession:
    def __init__(self, replies):
        self.replies = replies
        self.calls = []

    def call(self, command, args=None):
        self.calls.append((command, args))
        return self.replies[command]


@pytest.fixture
def driven(monkeypatch):
    from azdr_harness import oracle

    session = FakeSession(
        {
            "monster_info": {
                "species": "Kewne",
                "level": 1,
                "hp": 12,
                "mp": 100,
                "atk": 7,
                "def": 6,
                "luck": 32,
            },
            "item_info": {
                "item": "Gold",
                "kind": 15,
                "id": 1,
                "power": 1,
                "resale": 900,
            },
            "floor_info": {"floor": 3, "species": ["BALOON", "TROLL"]},
            "trap_list": {
                "traps": [
                    {"trap": "Bomb", "effect": "Bomb", "index": 7},
                    {"trap": "Go down", "effect": "GoDown", "index": 17},
                ]
            },
            "fusion_trait_info": {
                "species": "Ashra",
                "mask": 8,
                "traits": ["Strength Increased"],
                "transferable": ["Strength Increased"],
            },
            "building_list": {
                "buildings": [
                    {"id": "temple", "name": "Renovate the temple", "price": 4500}
                ]
            },
        }
    )
    monkeypatch.setattr(server, "_get_session", lambda: session)
    monkeypatch.setattr(
        server, "_get_walkthrough", lambda: oracle.parse_walkthrough(WALKTHROUGH)
    )
    return session


def test_oracle_tools_answer_offline_with_the_provisional_label(driven):
    import anyio

    item = anyio.run(server.oracle_item, "Gold")
    monster = anyio.run(server.oracle_monster, "Kewne")
    floor = anyio.run(server.oracle_floor, 3)

    assert item["records"][0]["sell_price"] == 1000
    assert monster["record"]["stats"]["hp"] == 12
    assert floor["record"]["monsters"] == ["Balloon"]
    assert all(r["provisional"] for r in (item, monster, floor))
    assert driven.calls == []


def test_check_monster_reads_live_stats_and_diffs_them(driven):
    import anyio

    report = anyio.run(server.check_monster, "Kewne")

    assert driven.calls == [("monster_info", {"species": "Kewne"})]
    assert report["diff"]["mismatch"] == [{"field": "atk", "expected": 6, "live": 7}]
    assert report["diff"]["live_only"] == {"luck": 32}
    assert report["provisional"] is True


def test_check_monster_can_look_up_a_different_live_name(driven):
    import anyio

    anyio.run(server.check_monster, "Kewne", "Kewne Prime")

    assert driven.calls == [("monster_info", {"species": "Kewne Prime"})]


def test_check_item_reads_live_price_and_power(driven):
    import anyio

    report = anyio.run(server.check_item, "Gold", "Swords")

    assert driven.calls == [("item_info", {"item": "Gold"})]
    assert report["diff"]["match"] == ["power"]
    assert report["diff"]["mismatch"] == [
        {"field": "sell_price", "expected": 1000, "live": 900}
    ]


def test_check_floor_reads_the_live_species_list(driven):
    import anyio

    report = anyio.run(server.check_floor, 3)

    assert driven.calls == [("floor_info", {"floor": 3})]
    assert report["diff"]["missing_live"] == []
    assert report["diff"]["live_extra"] == ["Troll"]


def test_new_oracle_tools_answer_offline_with_the_provisional_label(driven):
    import anyio

    trap = anyio.run(server.oracle_trap, "Monster Den")
    trait = anyio.run(server.oracle_fusion_trait, "Ashrua")
    building = anyio.run(server.oracle_building, "Temple")

    assert trap["record"]["name"] == "Monster Den"
    assert trait["record"]["trait"] == "Attack Doubled"
    assert building["record"]["cost"] == 4000 and building["game_id"] == "temple"
    assert all(r["provisional"] for r in (trap, trait, building))
    assert driven.calls == []


def test_check_trap_reads_the_live_effect_list(driven):
    import anyio

    one = anyio.run(server.check_trap, "Bomb")
    sets = anyio.run(server.check_trap)

    assert driven.calls == [("trap_list", None), ("trap_list", None)]
    assert one["diff"]["match"] == ["name"]
    assert sets["walkthrough_only"] == ["Monster Den"]
    assert sets["live_only"] == ["Go down"]


def test_check_fusion_trait_asks_the_game_for_its_own_spelling(driven):
    import anyio

    report = anyio.run(server.check_fusion_trait, "Ashrua")

    assert driven.calls == [("fusion_trait_info", {"species": "ashra"})]
    assert report["diff"]["match"] == ["transferable"]
    assert report["provisional"] is True


def test_check_building_reads_the_live_price(driven):
    import anyio

    report = anyio.run(server.check_building, "Temple")

    assert driven.calls == [("building_list", None)]
    assert report["diff"]["mismatch"] == [
        {"field": "cost", "expected": 4000, "live": 4500}
    ]
