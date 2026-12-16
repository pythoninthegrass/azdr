using System;
using System.Collections;
using System.Reflection;
using AzureDreams.Core;
using AzureDreamsReimagined;
using NUnit.Framework;
using UnityEngine;
using CoreActor = AzureDreams.Core.ActorRecord;

namespace AzureDreamsReimagined.Tests
{
    // TASK-029: native rules for the Golem punch, Killer psych-up, Tyrant berserk and Stealth reveal.
    // Retail references live in docs/Monsters-Familiars.md (TASK-006 section) and the TASK-029 notes.
    public sealed class MonsterSpecialsTests
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private const int FullMpRaw = 10 * 256;
        private static readonly Vector2Int Origin = new(5, 5);
        private static readonly Vector2Int TwoAway = Origin + new Vector2Int(2, 0);
        private GameObject _root;
        private TowerGameController _controller;
        private TowerRunManager _run;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Monster specials test");
            _root.SetActive(false);
            _controller = _root.AddComponent<TowerGameController>();
            SetField("_area", Enum.Parse(typeof(TowerGameController).GetNestedType("Area", BindingFlags.NonPublic), "Tower"));
            SetField("_floor", 10);
            SetField("_player", _root);
            SetField("_playerCell", TwoAway);
            SetField("_playerActor", new CoreActor { Hp = 20, MaxHp = 20, Level = 1 });
            SetField("_health", 100);
            _run = new TowerRunManager();
            _run.BeginRun(4242, 10, null, 20, 0, 1, string.Empty, 0);
            SetField("_towerRun", _run);
            var layout = new TowerFloorManager();
            layout.Generate(10, 7);
            for (int x = Origin.x - 1; x <= TwoAway.x + 1; x++)
                layout.Dungeon.Grid[Origin.y, x] = DungeonGenerator.TileType.Floor;
            SetField("_towerItemTraps", new TowerItemTrapManager(layout, 123));
        }

        [TearDown]
        public void TearDown() => UnityEngine.Object.DestroyImmediate(_root);

        // ----- Golem ---------------------------------------------------------------------------

        [Test]
        public void GolemPunchUsesTheSharedDamageFunctionWithTheGolemAttack()
        {
            var golem = SpawnSpecies(MonsterSpecies.GOLEM, Origin);
            golem.Level = 10;
            golem.CurrentAttack = 100;
            var player = (CoreActor)Field("_playerActor").GetValue(_controller);
            int iceBoulderDamage = ((7 + golem.Level) * 2 - player.CurrentDefense - player.DefenseEquipBase) / 2;

            int expected = PinSeedForDamage(() => (int)Call("WithItemCombatEffects", golem, (int)golem.CurrentAttack,
                player, Origin, TwoAway, 0, 0, false));
            Call("ResolveGolemPunch", golem, Vector2Int.right);

            Assert.That(expected, Is.GreaterThan(iceBoulderDamage), "the fixture must tell the two formulas apart");
            Assert.That(PendingPlayerDamage(), Is.EqualTo(expected),
                "the punch goes through the shared attack resolver with the Golem's attack, not the ice-boulder formula");
        }

        // ----- Killer --------------------------------------------------------------------------

        // Retail begin_killer_attack_action.c: a psyched-up strike (action_state_flags 0x8000) sets luck to 0xFF
        // for the lift attack; a plain strike clears the critical flag. A critical rolls when (luck >> 6) >=
        // (rand & 0x7F), or (luck >> 1) with ACTOR_ANGRY.
        [Test]
        public void APsychedUpKillerCritsFourTimesIn128()
        {
            var killer = SpawnSpecies(MonsterSpecies.KILLER, Origin);
            var (hits, crits) = StrikeAcrossSeeds(killer, psychedUp: true, seeds: 4096);

            Assert.That(hits, Is.GreaterThan(2000));
            Assert.That(crits * 128.0 / hits, Is.InRange(2.5, 5.5), $"crits {crits} of {hits} hits");
        }

        [Test]
        public void AnAngryPsychedUpKillerAlwaysCrits()
        {
            var killer = SpawnSpecies(MonsterSpecies.KILLER, Origin);
            killer.Flags1C |= ActorFlag.ANGRY;
            var (hits, crits) = StrikeAcrossSeeds(killer, psychedUp: true, seeds: 256);

            Assert.That(hits, Is.GreaterThan(100));
            Assert.That(crits, Is.EqualTo(hits), "luck 0xFF >> 1 is 127, so every hit that lands is a critical");
        }

        [Test]
        public void AKillerThatIsNotPsychedUpNeverCrits()
        {
            var killer = SpawnSpecies(MonsterSpecies.KILLER, Origin);
            killer.Luck = 0xFF;
            killer.Flags1C |= ActorFlag.ANGRY;
            var (hits, crits) = StrikeAcrossSeeds(killer, psychedUp: false, seeds: 1024);

            Assert.That(hits, Is.GreaterThan(500));
            Assert.That(crits, Is.EqualTo(0), "begin_killer_attack_action.c clears the critical flag on a plain strike");
        }

        [Test]
        public void ThePsychedUpStrikeLeavesTheKillersLuckAsItWas()
        {
            var killer = SpawnSpecies(MonsterSpecies.KILLER, Origin);
            killer.Luck = 12;
            StrikeAcrossSeeds(killer, psychedUp: true, seeds: 8);

            Assert.That(killer.Luck, Is.EqualTo(12), "advance_killer_jump_attack.c restores the stored luck");
        }

        [Test]
        public void TheOneInSixtyFourRollPsychesAWildKillerUp()
        {
            SpawnSpecies(MonsterSpecies.KILLER, Origin);
            PinRoll(64, passes: true);

            var strike = Call("PrepareWildStrike", Creatures[0], false, false);

            Assert.That(strike.GetType().GetField("Item3").GetValue(strike), Is.True, "the 1/64 roll psyches the Killer up");
            Assert.That(strike.GetType().GetField("Item1").GetValue(strike), Is.EqualTo(16 * 256), "a psyched-up strike costs 16 MP");
        }

        // Strikes the player with the same actor under seeds 1..N and counts landed hits and criticals.
        private (int Hits, int Crits) StrikeAcrossSeeds(CoreActor attacker, bool psychedUp, int seeds)
        {
            var player = (CoreActor)Field("_playerActor").GetValue(_controller);
            var criticals = (System.Collections.Generic.HashSet<(CoreActor, CoreActor)>)Field("_turnCriticals").GetValue(_controller);
            int hits = 0, crits = 0;
            for (uint seed = 1; seed <= seeds; seed++)
            {
                _run.Rng.Seed = seed;
                criticals.Clear();
                int damage = (int)Call("WithItemCombatEffects", attacker, 20, player, Origin, TwoAway, 0, 0, psychedUp);
                if (damage <= 0) continue;
                hits++;
                if (criticals.Contains((attacker, player))) crits++;
            }
            criticals.Clear();
            return (hits, crits);
        }

        private void PinRoll(int divisor, bool passes)
        {
            for (uint seed = 1; ; seed++)
            {
                _run.Rng.Seed = seed;
                if (((int)Call("RollSpawnRange", divisor) == 0) != passes) continue;
                _run.Rng.Seed = seed;
                return;
            }
        }

        // ----- Tyrant --------------------------------------------------------------------------

        // Retail: select_creature_action_and_target.c MONSTER_TYRANT (1/32, aware, not berserk) starts the hop
        // action 0x17; advance_tyrant_hop_sequence.c sets action_state_flags 0x8000 and status slot 0x1A for
        // (rand & 7) + 8 turns, costing no MP. try_begin_tyrant_attack.c: berserk hits any occupant of the one tile
        // in front; advance_tyrant_attack_animation.c: 10 ticks and 8 MP berserk, 4 ticks and 1 MP plain.
        // Berserk ends with the status timer, at MP 0 (update_dungeon_actor_behavior.c) and on level change.
        [Test]
        public void TheOneInThirtyTwoRollStartsBerserkForEightToFifteenTurnsAtNoMpCost()
        {
            var tyrant = SpawnSpecies(MonsterSpecies.TYRANT, Origin);
            SetField("_playerCell", Origin + Vector2Int.right);
            PinRoll(32, passes: true);

            TakeTurn();

            Assert.That(IsBerserk(tyrant), Is.True, "the roll passes, the Tyrant is aware: it goes berserk");
            Assert.That(tyrant.MpRaw, Is.EqualTo(FullMpRaw), "entering berserk costs no MP");
            Assert.That(PendingPlayerDamage(), Is.EqualTo(0), "the hop is the whole turn, no strike follows");
            Assert.That(Turns(tyrant), Is.InRange(8, 15));
        }

        [Test]
        public void TheBerserkTimerIsTheLowThreeBitsOfARandomDrawPlusEight()
        {
            var tyrant = SpawnSpecies(MonsterSpecies.TYRANT, Origin);
            _run.Rng.Seed = 77;
            int expected = (int)Call("RollSpawnRange", 8) + 8;
            _run.Rng.Seed = 77;

            Call("StartBerserk", tyrant);

            Assert.That(Turns(tyrant), Is.EqualTo(expected));
        }

        [Test]
        public void ABerserkStrikeCostsEightMpAndAPlainStrikeOne()
        {
            var plain = SpawnSpecies(MonsterSpecies.TYRANT, Origin);
            SetField("_playerCell", Origin + Vector2Int.right);
            TakeTurn();
            int plainCost = FullMpRaw - plain.MpRaw;
            Assert.That(PendingPlayerDamage(), Is.GreaterThan(0), "the fixture must make the plain strike land");

            Reset();
            var berserk = SpawnSpecies(MonsterSpecies.TYRANT, Origin);
            SetField("_playerCell", Origin + Vector2Int.right);
            Call("StartBerserk", berserk);
            TakeTurn();

            Assert.That(plainCost, Is.EqualTo(256));
            Assert.That(FullMpRaw - berserk.MpRaw, Is.EqualTo(8 * 256));
            Assert.That(PendingPlayerDamage(), Is.GreaterThan(0));
        }

        // The fixture floor has no rooms, so a far Koh never becomes a wild target in a full turn; the front-tile
        // rule is pinned directly.
        [Test]
        public void ABerserkStrikeTargetsWhoeverStandsInTheTileInFront()
        {
            var tyrant = SpawnSpecies(MonsterSpecies.TYRANT, Origin);
            SpawnSpecies(MonsterSpecies.ZU, Origin + Vector2Int.right);
            var farKoh = Origin + new Vector2Int(3, 0);

            var (found, front) = BerserkFront(tyrant, farKoh);

            Assert.That(found, Is.True, "berserk skips the ally check: the monster in front is struck");
            Assert.That(front, Is.EqualTo(Origin + Vector2Int.right));
        }

        [Test]
        public void ABerserkStrikeNeedsSomeoneInTheTileInFront()
        {
            var tyrant = SpawnSpecies(MonsterSpecies.TYRANT, Origin);
            var farKoh = Origin + new Vector2Int(3, 0);

            Assert.That(BerserkFront(tyrant, farKoh).Found, Is.False);
        }

        private (bool Found, Vector2Int Front) BerserkFront(CoreActor tyrant, Vector2Int kohCell)
        {
            var args = new object[] { Origin, kohCell, tyrant, kohCell, default(Vector2Int) };
            bool found = (bool)Call("TryBerserkFront", args);
            return (found, (Vector2Int)args[4]);
        }

        [Test]
        public void BerserkEndsWhenTheTimerRunsOut()
        {
            var tyrant = SpawnSpecies(MonsterSpecies.TYRANT, Origin);
            SetField("_playerCell", Origin + Vector2Int.right);
            Call("StartBerserk", tyrant);
            _berserkTurns()[tyrant] = 1;

            TakeTurn();
            Assert.That(FullMpRaw - tyrant.MpRaw, Is.EqualTo(8 * 256), "the last berserk turn still strikes hard");
            Assert.That(IsBerserk(tyrant), Is.False, "the status timer reached zero");
        }

        [Test]
        public void BerserkEndsAtZeroMp()
        {
            var tyrant = SpawnSpecies(MonsterSpecies.TYRANT, Origin);
            SetField("_playerCell", Origin + Vector2Int.right);
            Call("StartBerserk", tyrant);
            Assert.That(IsBerserk(tyrant), Is.True, "the fixture starts berserk");
            tyrant.MpRaw = 0;

            TakeTurn();

            Assert.That(IsBerserk(tyrant), Is.False);
        }

        [Test]
        public void BerserkEndsOnLevelChange()
        {
            var tyrant = SpawnSpecies(MonsterSpecies.TYRANT, Origin);
            Call("StartBerserk", tyrant);
            Assert.That(IsBerserk(tyrant), Is.True, "the fixture starts berserk");

            Call("ResetSpeciesActions");

            Assert.That(IsBerserk(tyrant), Is.False);
        }

        private bool IsBerserk(CoreActor actor) => (bool)Call("IsBerserk", actor);
        private System.Collections.Generic.Dictionary<CoreActor, int> _berserkTurns() =>
            (System.Collections.Generic.Dictionary<CoreActor, int>)Field("_berserkTurns").GetValue(_controller);
        private int Turns(CoreActor actor) => _berserkTurns().TryGetValue(actor, out int turns) ? turns : 0;
        private void TakeTurn() => Assert.That(_controller.TryTowerAction(Vector2Int.zero), Is.True);

        private void Reset()
        {
            TearDown();
            SetUp();
        }

        // ----- Stealth -------------------------------------------------------------------------

        // Retail: select_creature_action_and_target.c MONSTER_STEALTH needs the 1/4 roll, awareness, +0xA6 == 0 and
        // dungeon_floor_flags & 4 clear. update_entity_callbacks_and_floor.c: with flag 4 set an invisible Stealth
        // fades in. Nothing else writes +0xA6 for a Stealth, so attacks, damage and spells never reveal it.
        [Test]
        public void AStealthVanishesWhenTheOneInFourRollPasses()
        {
            var stealth = SpawnSpecies(MonsterSpecies.STEALTH, Origin);
            SetField("_playerCell", Origin + Vector2Int.right);
            PinRoll(4, passes: true);

            TakeTurn();

            Assert.That(Invisible(stealth), Is.True);
            Assert.That(stealth.MpRaw, Is.EqualTo(FullMpRaw - 8 * 256), "vanishing costs 8 MP");
        }

        [Test]
        public void AnInvisibleStealthStaysInvisibleAfterItAttacks()
        {
            var stealth = SpawnSpecies(MonsterSpecies.STEALTH, Origin);
            SetField("_playerCell", Origin + Vector2Int.right);
            Call("SetInvisible", stealth, true);
            PinRoll(4, passes: false);

            TakeTurn();

            Assert.That(PendingPlayerDamage(), Is.GreaterThan(0), "the fixture must make the invisible Stealth strike");
            Assert.That(Invisible(stealth), Is.True, "the plain attack never writes +0xA6");
        }

        [Test]
        public void AnInvisibleStealthStaysInvisibleWhenItTakesDamage()
        {
            var stealth = SpawnSpecies(MonsterSpecies.STEALTH, Origin);
            Call("SetInvisible", stealth, true);
            var player = (CoreActor)Field("_playerActor").GetValue(_controller);

            Call("RecordTowerHit", player, stealth, 5, false, null, false);

            Assert.That(Invisible(stealth), Is.True, "no code path clears +0xA6 on damage");
        }

        [Test]
        public void TheMonsterRevealFlagMakesAnInvisibleStealthVisible()
        {
            var stealth = SpawnSpecies(MonsterSpecies.STEALTH, Origin);
            Call("SetInvisible", stealth, true);
            Assert.That(Invisible(stealth), Is.True);

            Call("RevealMonsters");

            Assert.That(Invisible(stealth), Is.False, "floor flag 4 fades an invisible Stealth in");
            Assert.That(Field("_seeMonsters").GetValue(_controller), Is.True);
        }

        [Test]
        public void AStealthDoesNotVanishWhileTheRevealFlagIsSet()
        {
            var stealth = SpawnSpecies(MonsterSpecies.STEALTH, Origin);
            SetField("_playerCell", Origin + Vector2Int.right);
            SetField("_seeMonsters", true);
            PinRoll(4, passes: true);

            TakeTurn();

            Assert.That(Invisible(stealth), Is.False, "floor flag 4 set blocks the wild vanish selection");
            Assert.That(stealth.MpRaw, Is.GreaterThan(FullMpRaw - 8 * 256).And.LessThan(FullMpRaw + 1));
        }

        [Test]
        public void ANewStealthDoesNotSpawnInvisibleWhileTheRevealFlagIsSet()
        {
            var stealth = SpawnSpecies(MonsterSpecies.STEALTH, TwoAway + Vector2Int.right);
            SetField("_seeMonsters", true);
            PinRoll(4, passes: true);

            Call("MaybeSpawnInvisible", Creatures[Creatures.Count - 1]);

            Assert.That(Invisible(stealth), Is.False);
        }

        private bool Invisible(CoreActor actor) => (bool)Call("IsInvisible", actor);

        // Finds the first seed whose probe lands a hit, then rewinds the RNG so the code under test draws the same rolls.
        private int PinSeedForDamage(Func<int> probe)
        {
            for (uint seed = 1; ; seed++)
            {
                _run.Rng.Seed = seed;
                int damage = probe();
                if (damage <= 0) continue;
                _run.Rng.Seed = seed;
                return damage;
            }
        }

        // ----- helpers -------------------------------------------------------------------------

        private CoreActor SpawnSpecies(MonsterSpecies species, Vector2Int cell)
        {
            Call("SpawnManagedCreature", cell, species, false, 10, false, null);
            var actor = Creature(Creatures.Count - 1).Actor;
            actor.MaxHp = 20;
            actor.Hp = 20;
            actor.MaxMp = 10;
            actor.MpRaw = FullMpRaw;
            return actor;
        }

        private (CoreActor Actor, GameObject View) Creature(int index)
        {
            var state = Creatures[index];
            return ((CoreActor)state.GetType().GetField("Actor").GetValue(state),
                (GameObject)state.GetType().GetField("View").GetValue(state));
        }

        private int PendingPlayerDamage() => (int)Field("_pendingPlayerDamage").GetValue(_controller);
        private IList Creatures => (IList)Field("_creatures").GetValue(_controller);
        private static FieldInfo Field(string name) => typeof(TowerGameController).GetField(name, Private);
        private void SetField(string name, object value) => Field(name).SetValue(_controller, value);

        private object Call(string name, params object[] args)
        {
            var method = typeof(TowerGameController).GetMethod(name, Private);
            Assert.That(method, Is.Not.Null, "Missing method: " + name);
            return method.Invoke(_controller, args);
        }
    }
}
