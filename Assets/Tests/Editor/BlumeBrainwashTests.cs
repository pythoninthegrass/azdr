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
    // Blume's "Brainwash" collar command: 16 MP to brainwash an adjacent enemy that is not
    // already brainwashed, within the native height limit (height difference under 0x21).
    public class BlumeBrainwashTests
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private const int BrainwashMpRaw = 4096; // native spend_actor_mp(actor, 0x1000) = 16 MP
        private const int HeightLimit = 32;      // native height difference < 0x21 (33)

        private GameObject _root;
        private TowerGameController _controller;
        private TowerRunManager _towerRun;
        private GameObject _view;
        private CoreActor _blume;
        private CoreActor _target;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Blume brainwash test");
            _root.SetActive(false);
            _view = new GameObject("Blume familiar");
            _view.transform.SetParent(_root.transform);
            _controller = _root.AddComponent<TowerGameController>();
            var type = typeof(TowerGameController);
            Field("_area").SetValue(_controller, Enum.Parse(type.GetNestedType("Area", BindingFlags.NonPublic), "Tower"));
            Field("_useGeneratedTowerFloors").SetValue(_controller, false);
            Field("_floor").SetValue(_controller, 1);
            Field("_familiar").SetValue(_controller, _view);
            _blume = new CoreActor { Species = (byte)MonsterSpecies.BLUME, Hp = 20, MaxHp = 20,
                MaxMp = 20, MpRaw = 20 * 256, Level = 16, Luck = 32 };
            Field("_familiarActor").SetValue(_controller, _blume);
            Field("_familiarCell").SetValue(_controller, new Vector2Int(5, 5));
            Field("_playerCell").SetValue(_controller, new Vector2Int(1, 1));
            _target = new CoreActor { Hp = 20, MaxHp = 20, Level = 1, Luck = 32 };
            AddCreature(new Vector2Int(6, 5), _target, 6);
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
        public void BrainwashIsACommandWithItsNativeNameAndNeedsNoDirection()
        {
            Assert.That(Call("HasSpeciesCommand", _blume), Is.EqualTo(true), "Brainwash must be a collar command.");
            Assert.That((string)Call("SpeciesCommandLabel", _blume), Does.Contain("Brainwash"));
            Assert.That(Call("IsDirectionalSpecies", _blume), Is.EqualTo(false),
                "The native brainwash is aimed at an adjacent enemy, so it aims itself.");
            Assert.That(Call("ManualOrderNeedsDirection", _blume, ManualOrder("Species")), Is.EqualTo(false));
        }

        [Test]
        public void BrainwashTargetsAnAdjacentEnemyFor16Mp()
        {
            int before = _blume.MpRaw;
            Assert.That(Call("TryFamiliarSpeciesAbility", _blume, _view, new Vector2Int(5, 5), Vector2Int.right),
                Is.EqualTo(true), "The brainwash command was not dispatched.");
            Assert.That(_blume.MpRaw, Is.EqualTo(before - BrainwashMpRaw), "Brainwash must cost 16 MP.");
            Assert.That(_blume.MpRaw, Is.EqualTo(4 * 256), "16 MP spent from 20 MP leaves 4 MP.");
        }

        [Test]
        public void BrainwashNeverTargetsKohOrAnAllyNextToTheFamiliar()
        {
            ((IList)Field("_creatures").GetValue(_controller)).Clear();
            Field("_playerCell").SetValue(_controller, new Vector2Int(4, 5));
            Field("_playerActor").SetValue(_controller, new CoreActor { Hp = 20, MaxHp = 20, Level = 1, Luck = 32 });
            int before = _blume.MpRaw;
            Assert.That(Brainwash(), Is.True, "The command is still dispatched for the Blume species.");
            Assert.That(_blume.MpRaw, Is.EqualTo(before), "Brainwash must only target enemies; with none it spends no MP.");
        }

        [Test]
        public void BrainwashRefusesWithNoMpLeft()
        {
            _blume.MpRaw = 0;
            Assert.That(Brainwash(), Is.True, "The command is still dispatched for the Blume species.");
            Assert.That(_blume.MpRaw, Is.Zero, "SpendMonsterMp refuses an exhausted familiar, so nothing is spent.");
        }

        // Native roll: rand % attacker luck + attacker level / 4 >= 0x30, so the target's luck never matters.
        [Test]
        public void CommandedBlumeRollsOnItsOwnLuckAndLandsWithHighLuck()
        {
            _blume.Luck = 255;
            _blume.Level = 180;
            _target.Luck = 1;
            Assert.That(Brainwash(), Is.True);
            Call("ResolveSpeciesEffects");
            Assert.That(Combat.HasStatus(_target, StatusId.BRAINWASH), Is.True,
                "A high-luck Blume must land brainwash even on a 1-luck target.");
        }

        [Test]
        public void CommandedBlumeRollsOnItsOwnLuckAndResistsWithLowLuck()
        {
            _blume.Luck = 1;
            _target.Luck = 255;
            Assert.That(Brainwash(), Is.True);
            Call("ResolveSpeciesEffects");
            Assert.That(Combat.HasStatus(_target, StatusId.BRAINWASH), Is.False,
                "A 1-luck Blume rolls 0 + level / 4, below 0x30, whatever the target's luck.");
        }

        [Test]
        public void WildBlumeRollsOnItsOwnLuckAndLandsWithHighLuck()
        {
            var wild = new CoreActor { Species = (byte)MonsterSpecies.BLUME, Hp = 20, MaxHp = 20,
                MaxMp = 20, MpRaw = 20 * 256, Level = 180, Luck = 255 };
            _blume.Luck = 1;
            Assert.That(QueueBrainwash(wild, _blume), Is.True);
            Call("ResolveSpeciesEffects");
            Assert.That(Combat.HasStatus(_blume, StatusId.BRAINWASH), Is.True,
                "A high-luck wild Blume must land brainwash even on a 1-luck familiar.");
        }

        [Test]
        public void WildBlumeRollsOnItsOwnLuckAndResistsWithLowLuck()
        {
            var wild = new CoreActor { Species = (byte)MonsterSpecies.BLUME, Hp = 20, MaxHp = 20,
                MaxMp = 20, MpRaw = 20 * 256, Level = 16, Luck = 1 };
            _blume.Luck = 255;
            Assert.That(QueueBrainwash(wild, _blume), Is.True);
            Call("ResolveSpeciesEffects");
            Assert.That(Combat.HasStatus(_blume, StatusId.BRAINWASH), Is.False,
                "A 1-luck wild Blume rolls 0 + level / 4, below 0x30, whatever the familiar's luck.");
        }

        private bool QueueBrainwash(CoreActor caster, CoreActor target) => (bool)Call("QueueBrainwash", caster, _view,
            Vector2Int.right, target);

        private bool Brainwash() => (bool)Call("TryFamiliarSpeciesAbility", _blume, _view, new Vector2Int(5, 5),
            Vector2Int.right);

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