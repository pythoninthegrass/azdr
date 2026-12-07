using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using AzureDreams.Core;
using AzureDreamsReimagined;
using NUnit.Framework;
using UnityEngine;
using CoreActor = AzureDreams.Core.ActorRecord;

namespace AzureDreamsReimagined.Tests
{
    // Viper's "Bite" collar command: the plain attack path (1 MP) plus the roll_actor_stack_split
    // hit that lowers the target ATK by 1 and is blocked by trait 0x4000.
    public class ViperBiteTests
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private const int AttackGuardTalent = 0x00004000;
        private const int BiteMpRaw = 256; // native spend_actor_mp(actor, 0x100)

        private GameObject _root;
        private TowerGameController _controller;
        private TowerRunManager _towerRun;
        private GameObject _view;
        private CoreActor _viper;
        private CoreActor _enemy;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Viper bite test");
            _root.SetActive(false);
            _view = new GameObject("Viper familiar");
            _view.transform.SetParent(_root.transform);
            _controller = _root.AddComponent<TowerGameController>();
            var type = typeof(TowerGameController);
            Field("_area").SetValue(_controller, Enum.Parse(type.GetNestedType("Area", BindingFlags.NonPublic), "Tower"));
            Field("_useGeneratedTowerFloors").SetValue(_controller, false);
            Field("_floor").SetValue(_controller, 1);
            Field("_familiar").SetValue(_controller, _view);
            _viper = new CoreActor { Species = (byte)MonsterSpecies.VIPER, Hp = 20, MaxHp = 20,
                MaxMp = 10, MpRaw = 10 * 256, Level = 1, Luck = 32 };
            Field("_familiarActor").SetValue(_controller, _viper);
            Field("_familiarCell").SetValue(_controller, new Vector2Int(5, 5));
            Field("_playerCell").SetValue(_controller, new Vector2Int(1, 1));
            _enemy = new CoreActor { Hp = 20, MaxHp = 20, Level = 1, Luck = 32,
                CurrentAttack = 5, BaseAttack = 5 };
            AddCreature(new Vector2Int(6, 5), _enemy, 6);
            _towerRun = new TowerRunManager();
            _towerRun.BeginRun(4242, 1, null, 20, 0, 1, string.Empty, 0);
            Field("_towerRun").SetValue(_controller, _towerRun);
        }

        [TearDown]
        public void TearDown()
        {
            if (_root) UnityEngine.Object.DestroyImmediate(_root);
        }

        [Test]
        public void BiteIsACommandWithItsNativeNameAndNeedsNoDirection()
        {
            Assert.That(Call("HasSpeciesCommand", _viper), Is.EqualTo(true), "Bite must be a collar command.");
            Assert.That((string)Call("SpeciesCommandLabel", _viper), Does.Contain("Bite"));
            Assert.That(Call("IsDirectionalSpecies", _viper), Is.EqualTo(false),
                "The native bite is the plain attack, so it aims itself.");
            Assert.That(Call("ManualOrderNeedsDirection", _viper, ManualOrder("Species")), Is.EqualTo(false));
            Assert.That(Call("CanAimSpecies", _viper, new Vector2Int(5, 5), Vector2Int.up), Is.EqualTo(true));
        }

        [Test]
        public void BiteStrikesTheNearestEnemyForThePlainAttackCost()
        {
            int before = _viper.MpRaw;
            Assert.That(Call("TryFamiliarSpeciesAbility", _viper, _view, new Vector2Int(5, 5), Vector2Int.right),
                Is.EqualTo(true), "The bite command was not dispatched.");
            Assert.That(_viper.MpRaw, Is.EqualTo(before - BiteMpRaw), "Bite must cost the plain attack 1 MP.");
            Assert.That(_viper.MpRaw, Is.EqualTo(9 * 256));
            Assert.That(PendingDowns(), Has.Count.EqualTo(1),
                "The bite must queue the attack-lowering hit exactly once.");
            Assert.That(PendingDowns()[0], Is.EqualTo((_viper, _enemy)),
                "The bite must reuse the existing attack-lowering hit.");
            Assert.That(_enemy.Hp, Is.EqualTo(20), "Damage resolves with the turn, not here.");
        }

        [Test]
        public void BiteWithNoMpLeftSpendsNothingAndCannotStrike()
        {
            _viper.MpRaw = 0;
            Assert.That(Bite(), Is.True, "The command is still dispatched for the Viper species.");
            Assert.That(_viper.MpRaw, Is.Zero, "SpendMonsterMp refuses an exhausted familiar, so nothing is spent.");
            Assert.That(DamageQueuedFor(_enemy), Is.EqualTo(0), "No strike resolves without MP.");
            Assert.That(PendingDowns(), Is.Empty, "The attack-lowering hit follows a landed strike, so none is queued.");
        }

        [Test]
        public void TraitGuardAndLuckRollDecideTheAttackDown()
        {
            _enemy.StatusFlags = AttackGuardTalent;
            Assert.That(Bite(), Is.True);
            ResolveDowns();
            Assert.That(_enemy.CurrentAttack, Is.EqualTo(5), "Trait 0x4000 blocks the bite attack down.");
            Assert.That(Messages() ?? string.Empty, Does.Not.Contain("attacking power"));

            _enemy.StatusFlags = 0;
            Assert.That(Bite(), Is.True);
            ResolveDowns();
            Assert.That(_enemy.CurrentAttack, Is.EqualTo(4), "A target that is not guarded loses one ATK.");
            Assert.That(Messages(), Does.Contain("attacking power"));

            _enemy.CurrentAttack = 1;
            Assert.That(Bite(), Is.True);
            ResolveDowns();
            Assert.That(_enemy.CurrentAttack, Is.EqualTo(1), "ATK never drops below 1.");
        }

        private bool Bite() => (bool)Call("TryFamiliarSpeciesAbility", _viper, _view, new Vector2Int(5, 5),
            Vector2Int.right);

        private int DamageQueuedFor(CoreActor actor)
        {
            var creatures = (IList)Field("_creatures").GetValue(_controller);
            int index = -1;
            for (int i = 0; i < creatures.Count; i++)
                if (ReferenceEquals(creatures[i].GetType().GetField("Actor").GetValue(creatures[i]), actor)) index = i;
            Assert.That(index, Is.GreaterThanOrEqualTo(0), "The test creature is missing from the floor.");
            var ledger = Field("_creatureDamage").GetValue(_controller);
            return (int)ledger.GetType().GetMethod("ForTarget").Invoke(ledger, new object[] { index });
        }

        private string Messages() => (string)Field("_speciesActionMessages").GetValue(_controller);

        private List<(CoreActor, CoreActor)> PendingDowns()
        {
            var pending = (System.Collections.IList)Field("_pendingAttackDowns").GetValue(_controller);
            var result = new List<(CoreActor, CoreActor)>();
            foreach (var entry in pending) result.Add(((CoreActor, CoreActor))entry);
            return result;
        }

        private void ResolveDowns() => Call("ResolveViperAttackDowns");

        private object ManualOrder(string name) => Enum.Parse(typeof(TowerGameController).GetNestedType("ManualOrder",
            BindingFlags.NonPublic), name);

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
            var method = typeof(TowerGameController).GetMethod(name,
                Flags | BindingFlags.Static);
            Assert.That(method, Is.Not.Null, "Missing method: " + name);
            return method.Invoke(_controller, args);
        }
    }
}