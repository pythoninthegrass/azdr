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
    // TASK-029: a familiar Tyrant's Berserk command enters the same timed state as a wild Tyrant (no MP, then
    // (rand & 7) + 8 turns). While berserk it strikes any occupant of the tile in front, Koh included, for 8 MP.
    public sealed class FamiliarBerserkTests
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Static;
        private static readonly Vector2Int From = new(5, 5);
        private static readonly Vector2Int Front = new(6, 5);
        private GameObject _root;
        private GameObject _view;
        private TowerGameController _controller;
        private CoreActor _tyrant;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Familiar berserk test");
            _root.SetActive(false);
            _view = new GameObject("Tyrant familiar");
            _view.transform.SetParent(_root.transform);
            _controller = _root.AddComponent<TowerGameController>();
            Field("_area").SetValue(_controller, Enum.Parse(typeof(TowerGameController).GetNestedType("Area", BindingFlags.NonPublic), "Tower"));
            Field("_useGeneratedTowerFloors").SetValue(_controller, false);
            Field("_floor").SetValue(_controller, 1);
            Field("_familiar").SetValue(_controller, _view);
            _tyrant = new CoreActor { Species = (byte)MonsterSpecies.TYRANT, Hp = 20, MaxHp = 20, MaxMp = 10,
                MpRaw = 10 * 256, Level = 1, Luck = 32, CurrentAttack = 6, BaseAttack = 6 };
            Field("_familiarActor").SetValue(_controller, _tyrant);
            Field("_familiarCell").SetValue(_controller, From);
            Field("_playerCell").SetValue(_controller, new Vector2Int(1, 1));
            Field("_playerActor").SetValue(_controller, new CoreActor { Hp = 20, MaxHp = 20, Level = 1 });
            Field("_health").SetValue(_controller, 100);
            var run = new TowerRunManager();
            run.BeginRun(4242, 1, null, 20, 0, 1, string.Empty, 0);
            Field("_towerRun").SetValue(_controller, run);
        }

        [TearDown]
        public void TearDown()
        {
            if (_root) UnityEngine.Object.DestroyImmediate(_root);
        }

        [Test]
        public void TheBerserkCommandStartsTheTimedStateAtNoMpCost()
        {
            Assert.That(Call("TryFamiliarSpeciesAbility", _tyrant, _view, From, Vector2Int.right), Is.EqualTo(true));

            Assert.That((bool)Call("IsBerserk", _tyrant), Is.True);
            Assert.That(_tyrant.MpRaw, Is.EqualTo(10 * 256), "entering berserk costs no MP");
            Assert.That(BerserkTurns(), Is.InRange(8, 15));
        }

        [Test]
        public void ABerserkFamiliarCannotStartBerserkAgain()
        {
            Call("StartBerserk", _tyrant);
            BerserkTurnsMap()[_tyrant] = 3;

            Call("TryFamiliarSpeciesAbility", _tyrant, _view, From, Vector2Int.right);

            Assert.That(BerserkTurns(), Is.EqualTo(3), "the timer is not redrawn while berserk");
        }

        [Test]
        public void ABerserkFamiliarStrikesKohInTheTileInFrontForEightMp()
        {
            Field("_playerCell").SetValue(_controller, Front);
            Call("StartBerserk", _tyrant);
            FaceRight();

            Plan(Front);

            Assert.That(_tyrant.MpRaw, Is.EqualTo(10 * 256 - 8 * 256));
            Assert.That((int)Field("_pendingPlayerDamage").GetValue(_controller), Is.GreaterThan(0), "Koh is hit by his own familiar");
        }

        [Test]
        public void ABerserkFamiliarStrikesAnEnemyInFrontForEightMp()
        {
            var enemy = new CoreActor { Hp = 20, MaxHp = 20, Level = 1, Luck = 32, CurrentAttack = 5, BaseAttack = 5 };
            AddCreature(Front, enemy, 20);
            Call("StartBerserk", _tyrant);
            FaceRight();

            Plan(new Vector2Int(1, 1));

            Assert.That(_tyrant.MpRaw, Is.EqualTo(10 * 256 - 8 * 256));
            var ledger = Field("_creatureDamage").GetValue(_controller);
            Assert.That((int)ledger.GetType().GetMethod("ForTarget").Invoke(ledger, new object[] { 0 }), Is.GreaterThan(0));
        }

        [Test]
        public void BerserkEndsForAFamiliarWithNoMpLeft()
        {
            Call("StartBerserk", _tyrant);
            Assert.That((bool)Call("IsBerserk", _tyrant), Is.True, "the fixture starts berserk");
            _tyrant.MpRaw = 0;

            Plan(new Vector2Int(1, 1));

            Assert.That((bool)Call("IsBerserk", _tyrant), Is.False);
        }

        private void Plan(Vector2Int kohDestination) =>
            Call("PlanFamiliarAfterKoh", _tyrant, _view, From, kohDestination, null, null, false);

        private void FaceRight()
        {
            var mind = Call("MindOf", _tyrant);
            for (int heading = 0; heading < 8; heading++)
                if ((Vector2Int)Call("HeadingStep", heading) == Vector2Int.right)
                    mind.GetType().GetField("Heading", Flags).SetValue(mind, heading);
        }

        private System.Collections.Generic.Dictionary<CoreActor, int> BerserkTurnsMap() =>
            (System.Collections.Generic.Dictionary<CoreActor, int>)Field("_berserkTurns").GetValue(_controller);

        private int BerserkTurns() => BerserkTurnsMap().TryGetValue(_tyrant, out int turns) ? turns : 0;

        private void AddCreature(Vector2Int cell, CoreActor actor, int health)
        {
            var state = Activator.CreateInstance(typeof(TowerGameController).GetNestedType("CreatureState",
                BindingFlags.NonPublic), nonPublic: true);
            var type = state.GetType();
            type.GetField("Actor").SetValue(state, actor);
            type.GetField("Cell").SetValue(state, cell);
            type.GetField("Health").SetValue(state, health);
            ((IList)Field("_creatures").GetValue(_controller)).Add(state);
        }

        private FieldInfo Field(string name) => typeof(TowerGameController).GetField(name, Flags);

        private object Call(string name, params object[] args)
        {
            var method = typeof(TowerGameController).GetMethod(name, Flags);
            Assert.That(method, Is.Not.Null, "Missing method: " + name);
            return method.Invoke(_controller, args);
        }
    }
}
