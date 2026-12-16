#if AZDR_HARNESS
using System;
using AzureDreams.Harness;
using AzureDreamsReimagined;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace AzureDreams.Harness.Tests
{
    public class TowerCommandsTests
    {
        private FakeHarnessGame _game;
        private Func<IHarnessGame> _originalProvider;

        [SetUp]
        public void SetUp()
        {
            _game = new FakeHarnessGame();
            _originalProvider = HarnessGameLocator.Provider;
            HarnessGameLocator.Provider = () => _game;
        }

        [TearDown]
        public void TearDown() => HarnessGameLocator.Provider = _originalProvider;

        private static JObject Run(string json) => JObject.Parse(DevHarness.Run(json));

        private static JObject Ok(JObject reply)
        {
            Assert.IsTrue(reply.Value<bool>("ok"), reply.ToString());
            return (JObject)reply["result"];
        }

        private static string Error(JObject reply)
        {
            Assert.IsFalse(reply.Value<bool>("ok"), reply.ToString());
            return reply.Value<string>("error");
        }

        [Test]
        public void SetManoevaFlags14Bit_ReportsTheRawWords()
        {
            var result = Ok(Run("{\"command\":\"set_manoeva_flags14_bit\",\"cell\":[31,54]}"));

            Assert.AreEqual((31, 54), _game.LastManoevaFlags14Cell);
            Assert.AreEqual(31, result["cell"][0].Value<int>());
            Assert.AreEqual(54, result["cell"][1].Value<int>());
            Assert.AreEqual(0x4001, result.Value<int>("flags14Before"));
            Assert.AreEqual(0x20004001, result.Value<int>("flags14After"));
        }

        [TestCase("{\"command\":\"set_manoeva_flags14_bit\"}")]
        [TestCase("{\"command\":\"set_manoeva_flags14_bit\",\"cell\":[31.5,54]}")]
        public void SetManoevaFlags14Bit_RequiresAnIntegerCell(string json)
        {
            StringAssert.Contains("cell", Error(Run(json)));
            Assert.IsNull(_game.LastManoevaFlags14Cell);
        }

        [Test]
        public void SetMonsterMp_ReportsTheRawWords()
        {
            var result = Ok(Run("{\"command\":\"set_monster_mp\",\"cell\":[31,54],\"mp\":0}"));

            Assert.AreEqual((31, 54, 0), _game.LastMonsterMp);
            Assert.AreEqual(31, result["cell"][0].Value<int>());
            Assert.AreEqual(54, result["cell"][1].Value<int>());
            Assert.AreEqual(32, result.Value<int>("mpBefore"));
            Assert.AreEqual(0, result.Value<int>("mpAfter"));
        }

        [TestCase("{\"command\":\"set_monster_mp\",\"cell\":[31,54]}", "mp")]
        [TestCase("{\"command\":\"set_monster_mp\",\"mp\":0}", "cell")]
        [TestCase("{\"command\":\"set_monster_mp\",\"cell\":[31.5,54],\"mp\":0}", "cell")]
        public void SetMonsterMp_RequiresAnIntegerCellAndMp(string json, string missing)
        {
            StringAssert.Contains(missing, Error(Run(json)));
            Assert.IsNull(_game.LastMonsterMp);
        }

        [Test]
        public void Floor_SetsTheFloorAndReportsBeforeAndAfter()
        {
            var result = Ok(Run("{\"command\":\"floor\",\"floor\":12}"));

            Assert.AreEqual(12, _game.LastFloor);
            Assert.AreEqual(7, result.Value<int>("before"));
            Assert.AreEqual(12, result.Value<int>("after"));
        }

        [Test]
        public void Floor_GameRejection_BecomesAnErrorAndChangesNothing()
        {
            _game.FloorError = "floor 99 is above the top floor 80";

            StringAssert.Contains("top floor", Error(Run("{\"command\":\"floor\",\"floor\":99}")));
            Assert.IsNull(_game.LastFloor);
        }

        [TestCase("{\"command\":\"floor\"}")]
        [TestCase("{\"command\":\"floor\",\"floor\":0}")]
        [TestCase("{\"command\":\"floor\",\"floor\":-3}")]
        [TestCase("{\"command\":\"floor\",\"floor\":2.5}")]
        [TestCase("{\"command\":\"floor\",\"floor\":\"7\"}")]
        public void Floor_BadArguments_AreRejectedWithoutTouchingTheGame(string json)
        {
            Assert.IsNotEmpty(Error(Run(json)));
            Assert.IsNull(_game.LastFloor);
        }

        [Test]
        public void Hp_SetsTheValueAndReportsBeforeAndAfter()
        {
            var result = Ok(Run("{\"command\":\"hp\",\"value\":30}"));

            Assert.AreEqual(30, _game.LastHp);
            Assert.AreEqual(21, result.Value<int>("before"));
            Assert.AreEqual(30, result.Value<int>("after"));
            Assert.AreEqual(30, result.Value<int>("max"));
        }

        [TestCase("{\"command\":\"hp\",\"value\":0}")]
        [TestCase("{\"command\":\"hp\",\"value\":31}")]
        [TestCase("{\"command\":\"hp\",\"value\":-1}")]
        [TestCase("{\"command\":\"hp\"}")]
        [TestCase("{\"command\":\"hp\",\"value\":1.5}")]
        public void Hp_OutsideOneToMax_IsRejectedAndChangesNothing(string json)
        {
            Assert.IsNotEmpty(Error(Run(json)));
            Assert.IsNull(_game.LastHp);
        }

        [Test]
        public void Hp_GameRejection_BecomesAnError()
        {
            _game.HpError = "hp can only be set inside the tower";

            StringAssert.Contains("tower", Error(Run("{\"command\":\"hp\",\"value\":5}")));
        }

        [Test]
        public void Mp_AcceptsZeroThroughMax()
        {
            var result = Ok(Run("{\"command\":\"mp\",\"value\":0}"));

            Assert.AreEqual(0, _game.LastMp);
            Assert.AreEqual(4, result.Value<int>("before"));
            Assert.AreEqual(0, result.Value<int>("after"));
            Assert.AreEqual(9, result.Value<int>("max"));
        }

        [TestCase("{\"command\":\"mp\",\"value\":10}")]
        [TestCase("{\"command\":\"mp\",\"value\":-1}")]
        [TestCase("{\"command\":\"mp\"}")]
        public void Mp_OutsideZeroToMax_IsRejectedAndChangesNothing(string json)
        {
            Assert.IsNotEmpty(Error(Run(json)));
            Assert.IsNull(_game.LastMp);
        }

        [Test]
        public void Give_DefaultsToOneAndReportsTheResolvedItem()
        {
            var result = Ok(Run("{\"command\":\"give\",\"item\":\"potion\"}"));

            Assert.AreEqual(("potion", 1), _game.LastGive);
            Assert.AreEqual("POTION", result.Value<string>("item"));
            Assert.AreEqual(1, result.Value<int>("amount"));
        }

        [Test]
        public void Give_PassesTheAmount()
        {
            Ok(Run("{\"command\":\"give\",\"item\":\"potion\",\"amount\":3}"));

            Assert.AreEqual(("potion", 3), _game.LastGive);
        }

        [Test]
        public void Give_GameRejection_BecomesAnError()
        {
            _game.GiveError = "unknown item \"nope\"";

            StringAssert.Contains("unknown item", Error(Run("{\"command\":\"give\",\"item\":\"nope\"}")));
        }

        [TestCase("{\"command\":\"give\"}")]
        [TestCase("{\"command\":\"give\",\"item\":\"\"}")]
        [TestCase("{\"command\":\"give\",\"item\":5}")]
        [TestCase("{\"command\":\"give\",\"item\":\"potion\",\"amount\":0}")]
        [TestCase("{\"command\":\"give\",\"item\":\"potion\",\"amount\":21}")]
        [TestCase("{\"command\":\"give\",\"item\":\"potion\",\"amount\":1.5}")]
        public void Give_BadArguments_AreRejectedWithoutTouchingTheGame(string json)
        {
            Assert.IsNotEmpty(Error(Run(json)));
            Assert.IsNull(_game.LastGive);
        }

        [Test]
        public void Take_RemovesByNameAndReportsTheResolvedItem()
        {
            var result = Ok(Run("{\"command\":\"take\",\"item\":\"potion\",\"amount\":2}"));

            Assert.AreEqual(("potion", 2), _game.LastTake);
            Assert.AreEqual("POTION", result.Value<string>("item"));
            Assert.AreEqual(2, result.Value<int>("amount"));
        }

        [Test]
        public void Take_GameRejection_BecomesAnError()
        {
            _game.TakeError = "the bag holds 0 of potion";

            StringAssert.Contains("holds 0", Error(Run("{\"command\":\"take\",\"item\":\"potion\"}")));
        }

        [TestCase("{\"command\":\"take\"}")]
        [TestCase("{\"command\":\"take\",\"item\":\"potion\",\"amount\":0}")]
        [TestCase("{\"command\":\"take\",\"item\":\"potion\",\"amount\":21}")]
        public void Take_BadArguments_AreRejectedWithoutTouchingTheGame(string json)
        {
            Assert.IsNotEmpty(Error(Run(json)));
            Assert.IsNull(_game.LastTake);
        }

        [Test]
        public void Spawn_DefaultsToLevelOneNearThePlayer()
        {
            var result = Ok(Run("{\"command\":\"spawn\",\"species\":\"kewne\"}"));

            Assert.AreEqual(("kewne", 1, ((int, int)?)null), _game.LastSpawn);
            Assert.AreEqual("KEWNE", result.Value<string>("species"));
            Assert.AreEqual(6, result["cell"][0].Value<int>());
        }

        [Test]
        public void Spawn_PassesLevelAndCell()
        {
            var result = Ok(Run("{\"command\":\"spawn\",\"species\":\"kewne\",\"level\":9,\"cell\":[4,8]}"));

            Assert.AreEqual(("kewne", 9, ((int, int)?)(4, 8)), _game.LastSpawn);
            Assert.AreEqual(4, result["cell"][0].Value<int>());
            Assert.AreEqual(8, result["cell"][1].Value<int>());
        }

        [Test]
        public void Spawn_GameRejection_BecomesAnError()
        {
            _game.SpawnError = "unknown species \"nope\"";

            StringAssert.Contains("unknown species", Error(Run("{\"command\":\"spawn\",\"species\":\"nope\"}")));
        }

        [Test]
        public void PlaceTrap_DefaultsToAnArmedTrapUnderTheGameChosenCell()
        {
            var result = Ok(Run("{\"command\":\"place_trap\",\"trap\":\"bomb\"}"));

            Assert.AreEqual(("bomb", ((int, int)?)null, true), _game.LastPlaceTrap);
            Assert.AreEqual("BOMB", result.Value<string>("trap"));
            Assert.AreEqual(true, result.Value<bool>("armed"));
            Assert.AreEqual(6, result["cell"][0].Value<int>());
        }

        [Test]
        public void PlaceTrap_PassesCellAndArmed()
        {
            var result = Ok(Run("{\"command\":\"place_trap\",\"trap\":\"go down\",\"cell\":[4,8],\"armed\":false}"));

            Assert.AreEqual(("go down", ((int, int)?)(4, 8), false), _game.LastPlaceTrap);
            Assert.AreEqual(false, result.Value<bool>("armed"));
            Assert.AreEqual(4, result["cell"][0].Value<int>());
            Assert.AreEqual(8, result["cell"][1].Value<int>());
        }

        [Test]
        public void PlaceTrap_GameRejection_BecomesAnError()
        {
            _game.PlaceTrapError = "cell (1, 1) is not open floor";

            StringAssert.Contains("not open floor", Error(Run("{\"command\":\"place_trap\",\"trap\":\"bomb\"}")));
        }

        [TestCase("{\"command\":\"place_trap\"}")]
        [TestCase("{\"command\":\"place_trap\",\"trap\":\"\"}")]
        [TestCase("{\"command\":\"place_trap\",\"trap\":\"bomb\",\"cell\":[1]}")]
        [TestCase("{\"command\":\"place_trap\",\"trap\":\"bomb\",\"cell\":[1,\"a\"]}")]
        [TestCase("{\"command\":\"place_trap\",\"trap\":\"bomb\",\"armed\":\"yes\"}")]
        public void PlaceTrap_BadArguments_AreRejectedWithoutTouchingTheGame(string json)
        {
            Assert.IsNotEmpty(Error(Run(json)));
            Assert.IsNull(_game.LastPlaceTrap);
        }

        [Test]
        public void Familiar_DefaultsToLevelOne()
        {
            var result = Ok(Run("{\"command\":\"familiar\",\"species\":\"blume\"}"));

            Assert.AreEqual(("blume", 1), _game.LastFamiliar);
            Assert.AreEqual("BLUME", result.Value<string>("species"));
            Assert.AreEqual(1, result.Value<int>("level"));
        }

        [Test]
        public void Familiar_PassesLevel()
        {
            Ok(Run("{\"command\":\"familiar\",\"species\":\"viper\",\"level\":7}"));

            Assert.AreEqual(("viper", 7), _game.LastFamiliar);
        }

        [Test]
        public void Familiar_GameRejection_BecomesAnError()
        {
            _game.FamiliarError = "no free tile beside Koh";

            StringAssert.Contains("no free tile", Error(Run("{\"command\":\"familiar\",\"species\":\"blume\"}")));
        }

        [TestCase("{\"command\":\"familiar\"}")]
        [TestCase("{\"command\":\"familiar\",\"species\":\"\"}")]
        [TestCase("{\"command\":\"familiar\",\"species\":\"blume\",\"level\":0}")]
        [TestCase("{\"command\":\"familiar\",\"species\":\"blume\",\"level\":100}")]
        public void Familiar_BadArguments_AreRejectedWithoutTouchingTheGame(string json)
        {
            Assert.IsNotEmpty(Error(Run(json)));
            Assert.IsNull(_game.LastFamiliar);
        }

        [TestCase("{\"command\":\"spawn\"}")]
        [TestCase("{\"command\":\"spawn\",\"species\":\"\"}")]
        [TestCase("{\"command\":\"spawn\",\"species\":\"kewne\",\"level\":0}")]
        [TestCase("{\"command\":\"spawn\",\"species\":\"kewne\",\"level\":100}")]
        [TestCase("{\"command\":\"spawn\",\"species\":\"kewne\",\"cell\":[1]}")]
        [TestCase("{\"command\":\"spawn\",\"species\":\"kewne\",\"cell\":[1,\"a\"]}")]
        public void Spawn_BadArguments_AreRejectedWithoutTouchingTheGame(string json)
        {
            Assert.IsNotEmpty(Error(Run(json)));
            Assert.IsNull(_game.LastSpawn);
        }

        [Test]
        public void Stairs_ReportsTheStairsCell()
        {
            var result = Ok(Run("{\"command\":\"stairs\"}"));

            Assert.AreEqual(14, result["cell"][0].Value<int>());
            Assert.AreEqual(22, result["cell"][1].Value<int>());
        }

        [Test]
        public void Stairs_GameRejection_BecomesAnError()
        {
            _game.StairsError = "no tower run is active";

            StringAssert.Contains("no tower run", Error(Run("{\"command\":\"stairs\"}")));
        }

        [Test]
        public void Kill_DefaultsToTheNearestEnemy()
        {
            var result = Ok(Run("{\"command\":\"kill\"}"));

            Assert.AreEqual(false, _game.LastKillAll);
            Assert.AreEqual(1, result.Value<int>("killed"));
        }

        [Test]
        public void Kill_AllKillsEveryEnemy()
        {
            _game.KilledCount = 4;

            var result = Ok(Run("{\"command\":\"kill\",\"all\":true}"));

            Assert.AreEqual(true, _game.LastKillAll);
            Assert.AreEqual(4, result.Value<int>("killed"));
        }

        [Test]
        public void Kill_GameRejection_BecomesAnError()
        {
            _game.KillError = "no enemies on this floor";

            StringAssert.Contains("no enemies", Error(Run("{\"command\":\"kill\"}")));
        }

        [Test]
        public void Kill_NonBooleanAll_IsRejectedWithoutTouchingTheGame()
        {
            Assert.IsNotEmpty(Error(Run("{\"command\":\"kill\",\"all\":\"yes\"}")));
            Assert.IsNull(_game.LastKillAll);
        }

        [Test]
        public void Step_DirectionInts_ReachTheGameAndEchoTheGate()
        {
            _game.StepResult = new HarnessStepResult { FromX = 3, FromY = 3, ToX = 4, ToY = 4, Diagonal = true, SideBlocked = true, CanStep = false, Moved = false };

            var result = Ok(Run("{\"command\":\"step\",\"dx\":1,\"dy\":1}"));

            Assert.AreEqual((1, 1), _game.LastStep);
            Assert.AreEqual(true, result.Value<bool>("diagonal"));
            Assert.AreEqual(true, result.Value<bool>("sideBlocked"));
            Assert.AreEqual(false, result.Value<bool>("canStep"));
            Assert.AreEqual(false, result.Value<bool>("moved"));
            Assert.AreEqual(3, (int)result["from"][0]);
            Assert.AreEqual(3, (int)result["from"][1]);
            Assert.AreEqual(4, (int)result["to"][0]);
            Assert.AreEqual(4, (int)result["to"][1]);
        }

        [Test]
        public void Step_DirAlias_MapsToADiagonalVector()
        {
            Ok(Run("{\"command\":\"step\",\"dir\":\"downright\"}"));

            Assert.AreEqual((1, -1), _game.LastStep);
        }

        [Test]
        public void Step_MissingDirection_IsRejectedWithoutTouchingTheGame()
        {
            Assert.IsNotEmpty(Error(Run("{\"command\":\"step\",\"dx\":1}")));
            Assert.IsNull(_game.LastStep);
        }

        [Test]
        public void Step_GameRejection_BecomesAnError()
        {
            _game.StepError = "not in a tower run";

            StringAssert.Contains("tower", Error(Run("{\"command\":\"step\",\"dir\":\"up\"}")));
        }

        [Test]
        public void Attack_DiagonalStrike_ReportsBlockedTargetAndConsumed()
        {
            _game.AttackResult = new HarnessAttackResult { TargetX = 4, TargetY = 4, Diagonal = true, SideBlocked = true, CreaturePresent = true, TargetFound = false, Consumed = true };

            var result = Ok(Run("{\"command\":\"attack\",\"dir\":\"ur\"}"));

            Assert.AreEqual((1, 1), _game.LastAttack);
            Assert.AreEqual(true, result.Value<bool>("sideBlocked"));
            Assert.AreEqual(true, result.Value<bool>("creaturePresent"));
            Assert.AreEqual(false, result.Value<bool>("targetFound"));
            Assert.AreEqual(true, result.Value<bool>("consumed"));
        }

        [Test]
        public void LevelUp_DefaultsToKohUpOneLevel_AndReportsThePopup()
        {
            var result = Ok(Run("{\"command\":\"levelup\"}"));

            Assert.AreEqual(("koh", 1), _game.LastLevelUp);
            Assert.AreEqual(1, result.Value<int>("oldLevel"));
            Assert.AreEqual(2, result.Value<int>("newLevel"));
            Assert.AreEqual(true, result.Value<bool>("popupShown"));
        }

        [Test]
        public void LevelUp_HonoursWhoAndDeltaArgs()
        {
            Ok(Run("{\"command\":\"levelup\",\"who\":\"familiar\",\"delta\":-1}"));

            Assert.AreEqual(("familiar", -1), _game.LastLevelUp);
        }

        [Test]
        public void LevelUp_GameRejection_BecomesAnError()
        {
            _game.LevelUpError = "a turn is resolving; try again";

            StringAssert.Contains("try again", Error(Run("{\"command\":\"levelup\"}")));
        }

        [Test]
        public void Seed_SetsTheSeedAndEchoesIt()
        {
            var result = Ok(Run("{\"command\":\"seed\",\"seed\":173}"));

            Assert.AreEqual(173, _game.LastSeed);
            Assert.AreEqual(173, result.Value<int>("seed"));
        }

        [Test]
        public void Seed_GameRejection_BecomesAnError()
        {
            _game.SeedError = "no tower run is active";

            StringAssert.Contains("no tower run", Error(Run("{\"command\":\"seed\",\"seed\":5}")));
            Assert.IsNull(_game.LastSeed);
        }

        [TestCase("{\"command\":\"seed\"}")]
        [TestCase("{\"command\":\"seed\",\"seed\":0}")]
        [TestCase("{\"command\":\"seed\",\"seed\":-4}")]
        [TestCase("{\"command\":\"seed\",\"seed\":1.5}")]
        [TestCase("{\"command\":\"seed\",\"seed\":\"x\"}")]
        public void Seed_BadArguments_AreRejectedWithoutTouchingTheGame(string json)
        {
            Assert.IsNotEmpty(Error(Run(json)));
            Assert.IsNull(_game.LastSeed);
        }

        [Test]
        public void Commands_WithoutAGame_AreRefused()
        {
            HarnessGameLocator.Provider = () => null;

            foreach (var json in new[]
            {
                "{\"command\":\"floor\",\"floor\":2}", "{\"command\":\"hp\",\"value\":5}", "{\"command\":\"mp\",\"value\":1}",
                "{\"command\":\"give\",\"item\":\"potion\"}", "{\"command\":\"take\",\"item\":\"potion\"}",
                "{\"command\":\"spawn\",\"species\":\"kewne\"}", "{\"command\":\"kill\"}", "{\"command\":\"seed\",\"seed\":5}",
            })
                StringAssert.Contains("no game controller", Error(Run(json)));
        }

        [Test]
        public void NewGameStartsTheGameFromTheTitle()
        {
            Ok(Run("{\"command\":\"new_game\"}"));
            Assert.AreEqual(1, _game.StartCalls);
        }

        [Test]
        public void NewGameRelaysTheGamesRefusal()
        {
            _game.StartError = "the game is not on the title screen";
            StringAssert.Contains("title screen", Error(Run("{\"command\":\"new_game\"}")));
            Assert.AreEqual(0, _game.StartCalls);
        }

        [Test]
        public void EnterTowerStartsARunFromTheTown()
        {
            Ok(Run("{\"command\":\"enter_tower\"}"));
            Assert.AreEqual(1, _game.EnterCalls);
            Assert.AreEqual(false, _game.LastEnterGenerated);
        }

        [Test]
        public void EnterTowerPassesTheGeneratedFlag()
        {
            Ok(Run("{\"command\":\"enter_tower\",\"generated\":true}"));
            Assert.AreEqual(true, _game.LastEnterGenerated);
        }

        [Test]
        public void EnterTowerRelaysTheGamesRefusal()
        {
            _game.EnterError = "this command needs the town";
            StringAssert.Contains("needs the town", Error(Run("{\"command\":\"enter_tower\"}")));
            Assert.AreEqual(0, _game.EnterCalls);
        }

        [Test]
        public void LeaveTowerRequestsAReturnAndTellsTheCallerToPollForTown()
        {
            var result = Ok(Run("{\"command\":\"leave_tower\"}"));

            Assert.AreEqual(1, _game.LeaveCalls);
            Assert.IsTrue(result.Value<bool>("requested"));
            Assert.AreEqual("game.area becomes Town", result.Value<string>("pollState"));
        }

        [Test]
        public void LeaveTowerRelaysTheGamesRefusal()
        {
            _game.LeaveError = "a turn is resolving; try again";

            Assert.AreEqual(_game.LeaveError, Error(Run("{\"command\":\"leave_tower\"}")));
            Assert.AreEqual(0, _game.LeaveCalls);
        }

        [Test]
        public void EnterInteriorLoadsTheNamedRoom()
        {
            var result = Ok(Run("{\"command\":\"enter_interior\",\"id\":\"Interior_14_monster_shop\"}"));
            Assert.AreEqual("Interior_14_monster_shop", _game.LastInterior);
            Assert.AreEqual("Interior_14_monster_shop", result.Value<string>("interior"));
            Assert.IsTrue(result.Value<bool>("requested"));
        }

        [Test]
        public void EnterInteriorReply_TellsTheCallerToPollStateForTheInterior()
        {
            var result = Ok(Run("{\"command\":\"enter_interior\",\"id\":\"Interior_14_monster_shop\"}"));

            StringAssert.Contains("game.interior", result.Value<string>("pollState"));
        }

        [Test]
        public void EnterInteriorRelaysTheGamesRefusal()
        {
            _game.InteriorError = "unknown interior \"nope\"";
            StringAssert.Contains("unknown interior", Error(Run("{\"command\":\"enter_interior\",\"id\":\"nope\"}")));
            Assert.IsNull(_game.LastInterior);
        }

        [TestCase("{\"command\":\"enter_interior\"}")]
        [TestCase("{\"command\":\"enter_interior\",\"id\":\"\"}")]
        [TestCase("{\"command\":\"enter_interior\",\"id\":5}")]
        public void EnterInteriorNeedsAnId(string json)
        {
            Error(Run(json));
            Assert.IsNull(_game.LastInterior);
        }

        [Test]
        public void HoldPutsTheItemInKohsHands()
        {
            var result = Ok(Run("{\"command\":\"hold\",\"item\":\"potion\"}"));
            Assert.AreEqual("potion", _game.LastHold);
            Assert.AreEqual("POTION", result.Value<string>("item"));
        }

        [Test]
        public void HoldRelaysTheGamesRefusal()
        {
            _game.HoldError = "this command needs the town";
            StringAssert.Contains("needs the town", Error(Run("{\"command\":\"hold\",\"item\":\"potion\"}")));
            Assert.IsNull(_game.LastHold);
        }

        [TestCase("{\"command\":\"hold\"}")]
        [TestCase("{\"command\":\"hold\",\"item\":\"\"}")]
        public void HoldNeedsAnItem(string json)
        {
            Error(Run(json));
            Assert.IsNull(_game.LastHold);
        }

        [Test]
        public void TownProgressSetsTheDayAndTheHighestFloor()
        {
            var result = Ok(Run("{\"command\":\"town_progress\",\"day\":3,\"highest_floor\":12}"));
            Assert.AreEqual(3, _game.LastProgress.Value.day);
            Assert.AreEqual(12, _game.LastProgress.Value.highestFloor);
            Assert.AreEqual(3, result.Value<int>("day"));
            Assert.AreEqual(12, result.Value<int>("highest_floor"));
        }

        [Test]
        public void TownProgressLeavesAnOmittedValueAlone()
        {
            Ok(Run("{\"command\":\"town_progress\",\"day\":1}"));
            Assert.AreEqual(1, _game.LastProgress.Value.day);
            Assert.IsNull(_game.LastProgress.Value.highestFloor);
        }

        [TestCase("{\"command\":\"town_progress\"}")]
        [TestCase("{\"command\":\"town_progress\",\"day\":-1}")]
        [TestCase("{\"command\":\"town_progress\",\"day\":100}")]
        [TestCase("{\"command\":\"town_progress\",\"highest_floor\":-1}")]
        [TestCase("{\"command\":\"town_progress\",\"highest_floor\":41}")]
        [TestCase("{\"command\":\"town_progress\",\"day\":1.5}")]
        public void TownProgressRefusesNothingOrOutOfRange(string json)
        {
            Error(Run(json));
            Assert.IsNull(_game.LastProgress);
        }

        [Test]
        public void TownProgressRelaysTheGamesRefusal()
        {
            _game.ProgressError = "this command needs the town";
            StringAssert.Contains("needs the town", Error(Run("{\"command\":\"town_progress\",\"day\":1}")));
            Assert.IsNull(_game.LastProgress);
        }

        [Test]
        public void OwnGoodsMarksTheItemBought()
        {
            var result = Ok(Run("{\"command\":\"own_goods\",\"goods\":\"Bed\"}"));
            Assert.AreEqual("Bed", _game.LastGoods);
            Assert.AreEqual("bed", result.Value<string>("goods"));
        }

        [Test]
        public void OwnGoodsRelaysTheGamesRefusal()
        {
            _game.GoodsError = "unknown goods \"nope\"";
            StringAssert.Contains("unknown goods", Error(Run("{\"command\":\"own_goods\",\"goods\":\"nope\"}")));
            Assert.IsNull(_game.LastGoods);
        }

        [TestCase("{\"command\":\"own_goods\"}")]
        [TestCase("{\"command\":\"own_goods\",\"goods\":\"\"}")]
        public void OwnGoodsNeedsAName(string json)
        {
            Error(Run(json));
            Assert.IsNull(_game.LastGoods);
        }

        [Test]
        public void PlayCuePassesTheKindAndCueToTheGame()
        {
            var result = Ok(Run("{\"command\":\"play_cue\",\"kind\":\"sfx\",\"cue\":\"Trap817\"}"));
            Assert.AreEqual(("sfx", "Trap817"), _game.LastPlayCue);
            Assert.AreEqual("sfx", result.Value<string>("kind"));
            Assert.AreEqual("Trap817", result.Value<string>("cue"));
        }

        [Test]
        public void PlayCueRelaysTheGamesRefusal()
        {
            _game.PlayCueError = "unknown cue \"nope\"";
            StringAssert.Contains("unknown cue", Error(Run("{\"command\":\"play_cue\",\"kind\":\"sfx\",\"cue\":\"nope\"}")));
            Assert.IsNull(_game.LastPlayCue);
        }

        [Test]
        public void StopAudioAsksTheGameToStopEverythingThatIsPlaying()
        {
            var result = Ok(Run("{\"command\":\"stop_audio\"}"));
            Assert.AreEqual(1, _game.StopAudioCalls);
            Assert.IsTrue(result.Value<bool>("stopped"));
        }

        [Test]
        public void StopAudioRelaysTheGamesRefusal()
        {
            _game.StopAudioError = "the game is not running";
            StringAssert.Contains("not running", Error(Run("{\"command\":\"stop_audio\"}")));
            Assert.AreEqual(0, _game.StopAudioCalls);
        }

        [TestCase("{\"command\":\"play_cue\",\"cue\":\"Fusion\"}")]
        [TestCase("{\"command\":\"play_cue\",\"kind\":\"sfx\"}")]
        [TestCase("{\"command\":\"play_cue\",\"kind\":\"\",\"cue\":\"Fusion\"}")]
        public void PlayCueNeedsAKindAndACue(string json)
        {
            Error(Run(json));
            Assert.IsNull(_game.LastPlayCue);
        }

        [TestCase("classic", ArtStyle.Classic)]
        [TestCase("Reimagined", ArtStyle.Reimagined)]
        [TestCase("redesigned", ArtStyle.Reimagined)]
        public void ArtSwitchesTheStyleWithoutSaving(string name, ArtStyle expected)
        {
            var saved = AssetMode.Current;
            try
            {
                Ok(Run("{\"command\":\"art\",\"style\":\"" + name + "\"}"));
                Assert.AreEqual(expected, AssetMode.Current);
            }
            finally { AssetMode.Select(saved, save: false); }
        }

        [Test]
        public void ArtRefusesAnUnknownStyle() =>
            StringAssert.Contains("unknown art style", Error(Run("{\"command\":\"art\",\"style\":\"neon\"}")));
    }

    public class HarnessInteriorRulesTests
    {
        private static readonly string[] Ids =
        {
            "Interior_13_carpenter", "Interior_14_monster_shop", "Interior_15_blacksmith", "Interior_19_generic_building", "Interior_1a_generic_building",
        };

        [Test]
        public void ExactIdResolves()
        {
            Assert.IsNull(HarnessInteriorRules.Resolve("interior_14_monster_shop", Ids, out var match));
            Assert.AreEqual("Interior_14_monster_shop", match);
        }

        [Test]
        public void UniquePrefixResolves()
        {
            Assert.IsNull(HarnessInteriorRules.Resolve("Interior_15", Ids, out var match));
            Assert.AreEqual("Interior_15_blacksmith", match);
        }

        [Test]
        public void UniqueNameWithoutThePrefixResolves()
        {
            Assert.IsNull(HarnessInteriorRules.Resolve("monster_shop", Ids, out var match));
            Assert.AreEqual("Interior_14_monster_shop", match);
        }

        [Test]
        public void AmbiguousNameListsTheCandidates()
        {
            var error = HarnessInteriorRules.Resolve("generic_building", Ids, out var match);
            Assert.IsNull(match);
            StringAssert.Contains("ambiguous interior", error);
            StringAssert.Contains("Interior_19_generic_building", error);
        }

        [Test]
        public void UnknownIdIsRefusedByName()
        {
            var error = HarnessInteriorRules.Resolve("castle", Ids, out var match);
            Assert.IsNull(match);
            StringAssert.Contains("unknown interior \"castle\"", error);
        }
    }

    public class HarnessRulesTests
    {
        private static readonly string[] Names = { "Potion", "Poison Herb", "Pita Fruit", "Wooden Sword" };

        [Test]
        public void ResolveName_ExactMatchIgnoresCase()
        {
            Assert.IsNull(HarnessRules.ResolveName("potion", Names, out var match));
            Assert.AreEqual("Potion", match);
        }

        [Test]
        public void ResolveName_UniquePrefixResolves()
        {
            Assert.IsNull(HarnessRules.ResolveName("wood", Names, out var match));
            Assert.AreEqual("Wooden Sword", match);
        }

        [Test]
        public void ResolveName_ExactBeatsALongerPrefixMatch()
        {
            Assert.IsNull(HarnessRules.ResolveName("potion", new[] { "Potion", "Potion Plus" }, out var match));
            Assert.AreEqual("Potion", match);
        }

        [Test]
        public void ResolveName_AmbiguousPrefixListsTheCandidates()
        {
            var error = HarnessRules.ResolveName("po", Names, out var match);

            StringAssert.Contains("ambiguous", error);
            StringAssert.Contains("Potion", error);
            StringAssert.Contains("Poison Herb", error);
            Assert.IsNull(match);
        }

        [Test]
        public void ResolveName_UnknownIsRefused()
        {
            var error = HarnessRules.ResolveName("zzz", Names, out var match);

            StringAssert.Contains("unknown", error);
            Assert.IsNull(match);
        }

        [Test]
        public void CheckRange_AcceptsTheBoundsAndRefusesOutside()
        {
            Assert.IsNull(HarnessRules.CheckRange("hp", 1, 1, 30));
            Assert.IsNull(HarnessRules.CheckRange("hp", 30, 1, 30));
            StringAssert.Contains("hp must be 1..30", HarnessRules.CheckRange("hp", 0, 1, 30));
            StringAssert.Contains("hp must be 1..30", HarnessRules.CheckRange("hp", 31, 1, 30));
        }
    }
}
#endif
