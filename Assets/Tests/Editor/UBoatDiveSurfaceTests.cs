using System;
using System.Collections;
using System.Reflection;
using System.Text.RegularExpressions;
using AzureDreams.Core;
using AzureDreamsReimagined;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using CoreActor = AzureDreams.Core.ActorRecord;

namespace AzureDreamsReimagined.Tests
{
    // TASK-054.07: the wild U-Boat's dive and surface rules. Retail reference:
    // dungeon/monster/u_boat/update_actor_turn_and_action.c (MP 0 while submerged ->
    // begin_actor_exclusive_action mode 0, which spends the turn surfacing; a pending attack 8 ->
    // begin_u_boat_attack_action mode 1, which surfaces for free so the strike resolves the same turn)
    // and dungeon/actor/select_creature_action_and_target.c case MONSTER_U_BOAT (the wild dive gate).
    public sealed class UBoatDiveSurfaceTests
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private const int FullMpRaw = 10 * 256;
        private const int FullHealth = 100;
        private static readonly Vector2Int Origin = new(5, 5);
        private static readonly Vector2Int NextTo = Origin + Vector2Int.right; // Chebyshev distance 1
        private static readonly Vector2Int TwoAway = Origin + new Vector2Int(2, 0); // Chebyshev distance 2
        private GameObject _root;
        private TowerGameController _controller;
        private TowerRunManager _run;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("U-Boat dive and surface test");
            _root.SetActive(false);
            _controller = _root.AddComponent<TowerGameController>();
            SetField("_area", Enum.Parse(typeof(TowerGameController).GetNestedType("Area", BindingFlags.NonPublic), "Tower"));
            SetField("_floor", 10);
            SetField("_player", _root);
            SetField("_playerCell", NextTo);
            SetField("_playerActor", new CoreActor { Hp = 20, MaxHp = 20, Level = 1 });
            SetField("_health", FullHealth); // Koh must survive the strike under test, not die and end the run.
            _run = new TowerRunManager();
            _run.BeginRun(4242, 10, null, 20, 0, 1, string.Empty, 0);
            SetField("_towerRun", _run);
            var layout = new TowerFloorManager();
            layout.Generate(10, 7);
            foreach (var cell in new[] { Origin, NextTo, TwoAway })
                layout.Dungeon.Grid[cell.y, cell.x] = DungeonGenerator.TileType.Floor;
            SetField("_towerItemTraps", new TowerItemTrapManager(layout, 123));
        }

        [TearDown]
        public void TearDown() => UnityEngine.Object.DestroyImmediate(_root);

        [Test]
        public void WithNoMpLeftTheSurfaceTakesTheWholeTurnAndNoStrikeFollows()
        {
            var boat = SpawnBoat(submerged: true, mpRaw: 0);
            ExpectSurfaceVisualErrors();

            TakeTurn();

            Assert.That(Submerged(boat), Is.False, "MP 0 while submerged surfaces (retail mode 0).");
            Assert.That(DamageQueuedThisTurn(), Is.EqualTo(0), "Mode 0 clears the pending action, so the boat never strikes.");
            Assert.That(BoatCell(), Is.EqualTo(Origin), "Mode 0 spends the actor's turn on the surface itself.");
        }

        [Test]
        public void WithMpLeftAndKohInReachTheStrikeFollowsInTheSameTurn()
        {
            var boat = SpawnBoat(submerged: true);
            ExpectSurfaceVisualErrors();

            TakeTurn();

            Assert.That(Submerged(boat), Is.False, "A pending attack surfaces the boat (retail mode 1).");
            Assert.That(DamageQueuedThisTurn(), Is.GreaterThan(0),
                "Mode 1 costs no turn, so the normal attack resolves in the same turn it surfaces.");
        }

        [Test]
        public void WithoutATargetItCanStrikeTheBoatStaysUnderwater()
        {
            var boat = SpawnBoat(submerged: true);
            Call("CreateSacredTile", NextTo); // Koh is protected, so no attack is pending and the turn is not spent.

            TakeTurn();

            Assert.That(Submerged(boat), Is.True,
                "Retail only surfaces to attack or when out of MP; with no strike to make it stays under and walks.");
            Assert.That(DamageQueuedThisTurn(), Is.EqualTo(0));
        }

        [Test]
        public void TheDiveNeedsTwoTilesBetweenTheBoatAndKoh()
        {
            var boat = SpawnBoat(submerged: false);

            TakeTurnWithDiveRoll(passes: true);

            Assert.That(Submerged(boat), Is.False, "With Koh one tile away the boat never dives.");
        }

        [Test]
        public void TheBoatDivesAtTwoTilesWhenTheOneInEightRollPasses()
        {
            SetField("_playerCell", TwoAway);
            var boat = SpawnBoat(submerged: false);
            ExpectDiveVisualErrors(); // The dive happens inside the turn.

            TakeTurnWithDiveRoll(passes: true);

            Assert.That(Submerged(boat), Is.True, "Two tiles away and the roll passes: the boat dives.");
            Assert.That(DamageQueuedThisTurn(), Is.EqualTo(0), "The dive is the whole turn.");
        }

        [Test]
        public void TheBoatStaysAboveWaterWhenTheDiveRollFails()
        {
            SetField("_playerCell", TwoAway);
            var boat = SpawnBoat(submerged: false);

            TakeTurnWithDiveRoll(passes: false);

            Assert.That(Submerged(boat), Is.False, "A failed 1-in-8 roll leaves the boat above water.");
        }

        [Test]
        public void AnExhaustedBoatAboveWaterDoesNotDive()
        {
            SetField("_playerCell", TwoAway);
            var boat = SpawnBoat(submerged: false, mpRaw: 0);

            TakeTurnWithDiveRoll(passes: true);

            Assert.That(Submerged(boat), Is.False,
                "Retail returns before the action dispatch when MP is 0, so an out-of-MP boat idles instead of diving.");
        }

#if AZDR_HARNESS
        // The live zero-MP scenario needs exhaustion staged without draining MP through real attacks;
        // set_monster_mp writes the raw MpRaw word that MonsterExhausted (MaxMp > 0, MpRaw 0) reads.
        [Test]
        public void SetMonsterMp_ChangesOnlyTheRawMpAndTakesNoTurn()
        {
            var boat = SpawnBoat(submerged: false, mpRaw: FullMpRaw / 8);
            var harness = (IHarnessGame)_controller;

            Assert.That(harness.SetMonsterMp(Origin.x, Origin.y, 0, out var before, out var after), Is.Null);
            Assert.That(before, Is.EqualTo(FullMpRaw / 8));
            Assert.That(after, Is.EqualTo(0));
            Assert.That(boat.MpRaw, Is.EqualTo(0));
            Assert.That(Field("_turnBusy").GetValue(_controller), Is.False, "the fixture takes no turn");
            Assert.That(DamageQueuedThisTurn(), Is.EqualTo(0));
        }

        [Test]
        public void SetMonsterMp_RefusesACellWithoutALivingMonster()
        {
            var boat = SpawnBoat(submerged: false, mpRaw: FullMpRaw / 8);
            var harness = (IHarnessGame)_controller;

            StringAssert.Contains("no living hostile monster",
                harness.SetMonsterMp(TwoAway.x, TwoAway.y, 0, out _, out _));
            Assert.That(boat.MpRaw, Is.EqualTo(FullMpRaw / 8), "a refused call leaves the words untouched");
        }
#endif

        private CoreActor SpawnBoat(bool submerged, int mpRaw = FullMpRaw)
        {
            Call("SpawnManagedCreature", Origin, MonsterSpecies.U_BOAT, false, 10, false, null);
            var state = Creatures[0];
            var view = StateField(state, "View").GetValue(state);
            Assert.That(view, Is.Not.Null, "Dive works on the spawned view, so it has to exist.");
            var actor = (CoreActor)StateField(state, "Actor").GetValue(state);
            actor.MaxHp = 20;
            actor.Hp = 20;
            actor.MaxMp = 10;
            actor.MpRaw = (ushort)mpRaw;
            if (submerged)
            {
                ExpectDiveVisualErrors();
                Call("Dive", actor, view, Origin);
            }
            Assert.That(Submerged(actor), Is.EqualTo(submerged));
            return actor;
        }

        // UBoatPuddleView builds its parts with CreatePrimitive and Object.Destroy, which is only legal in
        // play mode; each Destroy logs one edit-mode error. A dive destroys three part colliders, a surface
        // removes the puddle root.
        private static void ExpectDiveVisualErrors() => ExpectEditModeDestroyErrors(3);
        private static void ExpectSurfaceVisualErrors() => ExpectEditModeDestroyErrors(1);
        private static void ExpectEditModeDestroyErrors(int count)
        {
            for (int i = 0; i < count; i++)
                LogAssert.Expect(LogType.Error, new Regex("Destroy may not be called from edit mode"));
        }

        private void TakeTurn() => Assert.That(_controller.TryTowerAction(Vector2Int.zero), Is.True);

        // Pin the 1-in-8 dive roll (roll_actor_flag_once divisor 8) before the turn so a dive case
        // cannot pass or fail on an unlucky seed.
        private void TakeTurnWithDiveRoll(bool passes)
        {
            for (uint seed = 1; ; seed++)
            {
                _run.Rng.Seed = seed;
                if (((int)Call("RollSpawnRange", 8) == 0) != passes) continue;
                _run.Rng.Seed = seed;
                TakeTurn();
                return;
            }
        }

        private bool Submerged(CoreActor actor) => (bool)Call("IsSubmerged", actor);
        // ResolveTowerTurnEffects (which subtracts this from _health) is presentation-driven and never runs
        // in EditMode, so _pendingPlayerDamage holds exactly the damage the turn under test committed.
        private int DamageQueuedThisTurn() => (int)Field("_pendingPlayerDamage").GetValue(_controller);

        private Vector2Int BoatCell()
        {
            var state = Creatures[0];
            return (Vector2Int)StateField(state, "Cell").GetValue(state);
        }

        private IList Creatures => (IList)Field("_creatures").GetValue(_controller);
        private static FieldInfo Field(string name) => typeof(TowerGameController).GetField(name, Private);
        private static FieldInfo StateField(object state, string name) => state.GetType().GetField(name);
        private void SetField(string name, object value) => Field(name).SetValue(_controller, value);

        private object Call(string name, params object[] args)
        {
            var method = typeof(TowerGameController).GetMethod(name, Private);
            Assert.That(method, Is.Not.Null, "Missing method: " + name);
            return method.Invoke(_controller, args);
        }
    }
}
