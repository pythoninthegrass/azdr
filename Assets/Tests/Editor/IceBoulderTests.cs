using System;
using System.Collections.Generic;
using System.Reflection;
using AzureDreams.Core;
using AzureDreamsReimagined;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using CoreActor = AzureDreams.Core.ActorRecord;

namespace AzureDreamsReimagined.Tests
{
    // Glacier's ice boulder against the retail hit: apply_attack_power_and_element_effects
    // (effect/screen/change.c:740-830) called from glacier/update_pushing_effect.c:288 with
    // base power 7, the boulder owner's level and element mask 10 (Water plus the non-element bit).
    // Water affinity is +1 against a Fire target and -1 against a Wind target; damage is
    // (defense - power) / 2 truncated toward zero, forced to -1 when the result is not negative.
    public class IceBoulderTests
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;
        private const int GlacierLevel = 9;
        private const int Defense = 10;

        private GameObject _root;
        private TowerGameController _controller;
        private TowerRunManager _towerRun;
        private CoreActor _glacier;
        private CoreActor _victim;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Ice boulder test");
            _root.SetActive(false);
            _controller = _root.AddComponent<TowerGameController>();
            var type = typeof(TowerGameController);
            Field("_area").SetValue(_controller, Enum.Parse(type.GetNestedType("Area", BindingFlags.NonPublic), "Tower"));
            Field("_useGeneratedTowerFloors").SetValue(_controller, false);
            Field("_floor").SetValue(_controller, 1);
            _glacier = new CoreActor { Species = (byte)MonsterSpecies.GLACIER, Hp = 20, MaxHp = 20,
                Level = GlacierLevel, Luck = 32, MpRaw = 10 * 256 };
            AddCreature(_glacier, 20, cell: new Vector2Int(1, 1));
            _towerRun = new TowerRunManager();
            _towerRun.BeginRun(4242, 1, null, 20, 0, 1, string.Empty, 0);
            Field("_towerRun").SetValue(_controller, _towerRun);
        }

        [TearDown]
        public void TearDown()
        {
            if (_root) UnityEngine.Object.DestroyImmediate(_root);
        }

        // power = (7 + level) * 2 = 32, defense 10: damage (32 - 10) / 2 = 11.
        [Test]
        public void ABoulderOnANeutralTargetDealsTheRetailFormulaDamage()
        {
            _victim = AddVictim(genus: 0);
            Hit();
            Assert.That(Ledger().ForTarget(_victimIndex), Is.EqualTo(11));
        }

        // Retail mask 10: a positive affinity (+1 against Fire) doubles the power to 64.
        [Test]
        public void ABoulderOnAFireTargetDoublesThePower()
        {
            _victim = AddVictim(genus: Element.Fire);
            Hit();
            Assert.That(Ledger().ForTarget(_victimIndex), Is.EqualTo(27));
        }

        // A negative affinity reduces the power from 32 to 24.
        [Test]
        public void ABoulderOnAWindTargetLosesAQuarterOfThePower()
        {
            _victim = AddVictim(genus: Element.Wind);
            Hit();
            Assert.That(Ledger().ForTarget(_victimIndex), Is.EqualTo(7));
        }

        // Defense 200 exceeds power 64, so the retail calculation forces a one-HP hit.
        [Test]
        public void ABoulderOnATankStillChipsForOne()
        {
            _victim = AddVictim(genus: Element.Fire, defense: 200);
            Hit();
            Assert.That(Ledger().ForTarget(_victimIndex), Is.EqualTo(1));
        }

        // The Frog status halves the effective defense before the minimum (retail and the DLL):
        // floor(10 / 2) = 5, so (32 - 5) / 2 = 13.
        [Test]
        public void AFrogTargetTakesTheHalvedDefense()
        {
            _victim = AddVictim(genus: 0);
            _victim.SetStatus(0, StatusId.FROG, 30);
            Hit();
            Assert.That(Ledger().ForTarget(_victimIndex), Is.EqualTo(13));
        }

        // The Ice Shield adds 5 defense and Water affinity, which is neutral against Water.
        [Test]
        public void ShieldDefenseIsAddedBeforeTheFormula()
        {
            _victim = AddVictim(genus: 0);
            _victim.Shield = new DungeonItemEntry(9, ItemKind.Shield, 0, 0);
            Hit();
            Assert.That(Ledger().ForTarget(_victimIndex), Is.EqualTo(8));
        }

        [Test]
        public void WindProtectionQuartersWaterPowerInsteadOfApplyingAffinity()
        {
            _victim = AddVictim(genus: Element.Fire, defense: 2);
            _victim.SetStatus(0, StatusId.WIND_PROTECT, 30);
            Hit();
            Assert.That(Ledger().ForTarget(_victimIndex), Is.EqualTo(3));
        }

        [Test]
        public void TheBoulderPushesAndHitsTheFirstCreatureInItsPath()
        {
            var victim = new CoreActor { Hp = 99, MaxHp = 99, Level = 1, CurrentDefense = Defense };
            Field("_playerActor").SetValue(_controller, victim);
            Field("_playerCell").SetValue(_controller, new Vector2Int(4, 1));
            ((HashSet<Vector2Int>)Field("_walls").GetValue(_controller)).Add(new Vector2Int(7, 1));
            Assert.That(Call("QueueIceBoulder", _glacier, null, new Vector2Int(1, 1), Vector2Int.right), Is.True,
                "The Glacier could not queue the boulder.");
            Assert.That(PendingBoulderCount(), Is.EqualTo(1), "No boulder was queued.");
            LogAssert.Expect(LogType.Error,
                "Coroutine couldn't be started because the the game object 'Ice boulder test' is inactive!");
            Invoke("ResolveIceBoulders");
            Assert.That(Field("_pendingPlayerDamage").GetValue(_controller), Is.EqualTo(11));
            Assert.That(Field("_playerCell").GetValue(_controller), Is.EqualTo(new Vector2Int(6, 1)));
        }

        // The Golem rocket punch shares HitWithProjectile but keeps its own neutral, non-formula hit.
        [Test]
        public void TheGolemPunchKeepsItsOwnDamageFormula()
        {
            _victim = AddVictim(genus: Element.Wind, cell: new Vector2Int(3, 1));
            var golem = new CoreActor { Species = (byte)MonsterSpecies.GOLEM, Level = GlacierLevel };
            Invoke("HitWithProjectile", golem, _victim, Element.Wind);
            Assert.That(Ledger().ForTarget(_victimIndex), Is.EqualTo(11));
        }

        private void Hit() => Invoke("HitWithIceBoulder", _glacier, _victim);

        private void Invoke(string method, params object[] arguments) =>
            typeof(TowerGameController).GetMethod(method, Flags).Invoke(_controller, arguments);

        private object Call(string method, params object[] arguments) =>
            typeof(TowerGameController).GetMethod(method, Flags | BindingFlags.Public).Invoke(_controller, arguments);

        private TowerDamageLedger Ledger() => (TowerDamageLedger)Field("_creatureDamage").GetValue(_controller);

        private int PendingBoulderCount() =>
            (int)Field("_pendingIceBoulders").GetValue(_controller).GetType()
                .GetProperty("Count").GetValue(Field("_pendingIceBoulders").GetValue(_controller));

        private static FieldInfo Field(string name) => typeof(TowerGameController).GetField(name, Flags);

        private int _victimIndex = -1;

        private CoreActor AddVictim(int genus = 0, int defense = Defense, Vector2Int? cell = null) =>
            AddCreature(new CoreActor { Hp = 99, MaxHp = 99, Level = 1, CurrentDefense = (byte)defense,
                Flags14 = (ushort)genus }, 99, cell: cell ?? new Vector2Int(2, 1));

        // Registers a creature state and returns its actor; the victim is always the newest entry.
        private CoreActor AddCreature(CoreActor actor, int health, Vector2Int? cell = null)
        {
            var creatures = (System.Collections.IList)Field("_creatures").GetValue(_controller);
            var type = typeof(TowerGameController).GetNestedType("CreatureState", BindingFlags.NonPublic);
            var state = Activator.CreateInstance(type);
            type.GetField("Actor").SetValue(state, actor);
            type.GetField("Cell").SetValue(state, cell ?? new Vector2Int(2, 1));
            type.GetField("Health").SetValue(state, health);
            creatures.Add(state);
            _victimIndex = creatures.Count - 1;
            return actor;
        }
    }
}
