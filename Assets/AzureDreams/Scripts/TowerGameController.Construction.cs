using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace AzureDreamsReimagined
{
    public sealed partial class TowerGameController
    {
        private const string CarpenterInterior = "Interior_13_carpenter";
        private const string SilverHouse = "Interior_2c_silver_house";
        private const string ConstructionResources = "Town/Retail/Construction/";
        private const string ConstructionKey = "town.construction.";
        private const string ConstructionLotSuffix = ".lot";
        // Availability halfwords from town_building_records at TOWN.BIN 0x54EE4.
        private const int CasinoPlanFlag = 4807; // F_casino_build
        private const int LibraryPlanFlag = 4800; // F_hal_build
        private const int GymPlanFlag = 4808; // F_gym_build
        private const int ArcadePlanFlag = 4809; // F_playland_build
        private const int CircuitPlanFlag = 2865; // F_sbs44_pad03
        private const int TheaterPlanFlag = 4802; // F_engei_build
        private const int BowlingPlanFlag = 4810; // F_bowling_build
        private const int TempleRenovationCost = 4000;
        private const int HushClinicTalkFlag = 4003; // F_shospital_first_hush
        private const string TempleRequestKey = ConstructionKey + "temple_requested";
        private const string TempleThankedKey = ConstructionKey + "temple_thanked";
        private const string GymRequestKey = ConstructionKey + "gym_requested";
        private const string ArcadeRequestStageKey = ConstructionKey + "arcade.request_stage";
        private const string CircuitRequestStageKey = ConstructionKey + "circuit.request_stage";
        private const string GymRequestStageKey = ConstructionKey + "gym.request_stage";
        // Fon has a redesigned portrait only; Classic intentionally has none.
        private const string FonPortrait = "Dialogue/Fon_variant0_frame0";
        private Texture2D FonDialoguePortrait(float started)
        {
            if (!AssetMode.IsReimagined) return null;
            int frame = (Time.unscaledTime - started) % 3.6f >= 3.45f ? 1 : 0;
            return StreamImage($"Reimagined/Portraits/Dialogue/Fon_variant0_frame{frame}.png")
                ?? StreamImage("Reimagined/Portraits/Dialogue/Fon_variant0_frame0.png");
        }
        private const string JordaPortrait = "Dialogue/Jorda_variant0_frame0";
        private const string JordaEyesClosed = "Dialogue/Jorda_variant0_frame1";
        private const string JordaEyesClosedRetail = "Dialogue/Jorda_variant0_frame2";
        private const string JordaEyesHalfClosed = "Dialogue/Jorda_variant0_frame3";
        private static readonly int[] JordaBlinkDurations = { 32, 6, 64, 4 };

        private sealed class BuildingProject
        {
            public readonly string Id, English, Interior, Lot;
            public readonly int Price;
            public readonly int HutRank;
            // Bounds includes visual roof/edge overhangs. ReplaceBounds is the
            // original retail-town lot whose base mesh may be removed before
            // drawing the constructed exterior.
            public readonly Rect Bounds, ReplaceBounds, Footprint;
            public readonly Vector2 Entrance;
            public readonly Vector2 LotOrigin, WorldOffset;

            public BuildingProject(string id, string english, int price,
                string interior = null, Rect bounds = default, Rect footprint = default, Vector2 entrance = default,
                string lot = null, int hutRank = 0, Vector2 lotOrigin = default, Rect replaceBounds = default)
            {
                Id = id; English = english; Price = price;
                Interior = interior; Bounds = bounds;
                ReplaceBounds = replaceBounds.width > 0f ? replaceBounds : bounds;
                Footprint = footprint; Entrance = entrance; Lot = lot ?? id;
                HutRank = hutRank;
                LotOrigin = lotOrigin == default ? bounds.position : lotOrigin;
                WorldOffset = Vector2.zero;
            }

            private BuildingProject(BuildingProject source, Vector2 offset)
            {
                Id = source.Id; English = source.English; Price = source.Price;
                Interior = source.Interior; Lot = source.Lot; HutRank = source.HutRank;
                Bounds = OffsetRect(source.Bounds, offset);
                ReplaceBounds = OffsetRect(source.ReplaceBounds, offset);
                Footprint = OffsetRect(source.Footprint, offset);
                Entrance = source.Entrance + offset;
                LotOrigin = source.LotOrigin;
                WorldOffset = source.WorldOffset + offset;
            }

            public BuildingProject AtLot(Vector2 origin) => new(this, origin - LotOrigin);

            private static Rect OffsetRect(Rect rect, Vector2 offset) =>
                new(rect.x + offset.x, rect.y + offset.y, rect.width, rect.height);

            public string Name => English;
        }

        private sealed class ConstructionLot
        {
            public readonly int Slot;
            public readonly Vector2 Origin;
            public readonly string English;

            public ConstructionLot(int slot, float x, float z, string english)
            {
                Slot = slot;
                Origin = new Vector2(x, z);
                English = english;
            }

            public string Name => English;
        }

        private static readonly BuildingProject[] BuildingProjects =
        {
            // Level 2 is rebuilt from the retail tiles (record 2 -> stamp 28, tools/build_koh_house_lots.py):
            // a smaller house whose door recess is centred on x 56 in the front wall at z 53.
            new("home_1", "Expand Koh's house I", 6000, "KohHome",
                Rect.MinMaxRect(48, 44, 63, 58), Rect.MinMaxRect(52, 48, 60, 53), new(56, 53),
                replaceBounds: Rect.MinMaxRect(50, 44, 62, 58)),
            new("home_2", "Expand Koh's house II", 60000, "KohHome",
                Rect.MinMaxRect(48, 44, 63, 58), Rect.MinMaxRect(50, 47, 61, 53), new(54, 53), "home",
                replaceBounds: Rect.MinMaxRect(50, 44, 62, 58)),
            new("hut_1", "Expand the monster hut to 3×3", 4000, hutRank: 1),
            new("hut_2", "Expand the monster hut to 4×4", 6000, hutRank: 2),
            new("hut_3", "Expand the monster hut to 6×6", 20000, hutRank: 3),
            new("hut_4", "Expand the monster hut to 8×8", 60000, hutRank: 4),
            new("hospital", "Renovate the hospital", 4000, "Interior_10_hospital_2",
                Rect.MinMaxRect(8, 62, 23, 72), Rect.MinMaxRect(11, 65, 21, 69), new(16, 69)),
            new("temple", "Renovate the temple", TempleRenovationCost, "Interior_12_temple_2",
                Rect.MinMaxRect(64, 27, 84, 44), Rect.MinMaxRect(66, 31, 82, 41), new(74, 41)),
            new("library", "Build the library", 8000, "Interior_07_library",
                Rect.MinMaxRect(104, 62, 119, 73), Rect.MinMaxRect(107, 65, 117, 69), new(112, 69)),
            new("fountain", "Build the fountain", 2000, null,
                Rect.MinMaxRect(55, 64, 73, 80), Rect.MinMaxRect(60, 69, 66, 74)),
            new("alley", "Build the bowling alley", 40000, "Interior_0c_alley",
                Rect.MinMaxRect(91, 88, 102, 98), Rect.MinMaxRect(92, 91.5f, 100, 95), new(96, 95), lotOrigin: new(88, 86)),
            new("gym", "Build the gym", 30000, "Interior_08_gym",
                Rect.MinMaxRect(90, 30, 102, 41), Rect.MinMaxRect(92, 35, 100, 38), new(96, 38), lotOrigin: new(88, 28)),
            new("circuit", "Build the racetrack", 30000, "Interior_0a_racetrack_entrance",
                Rect.MinMaxRect(7, 23, 25, 44), Rect.MinMaxRect(9, 25, 24, 40), new(16, 40)),
            new("theater", "Build the theater", 8000, "Interior_0b_theater",
                Rect.MinMaxRect(42, 29, 54, 41), Rect.MinMaxRect(43, 33, 53, 37), new(48, 37), lotOrigin: new(40, 28)),
            new("casino", "Build the casino", 100000, "Interior_2b_casino_1",
                Rect.MinMaxRect(26, 28, 38, 40), Rect.MinMaxRect(27, 32, 37, 36), new(32, 36), lotOrigin: new(24, 28)),
            new("arcade", "Build the amusement center", 3000, "Interior_09_arcade_1",
                Rect.MinMaxRect(25, 88, 38, 98), Rect.MinMaxRect(27, 91, 37, 95), new(32, 95), lotOrigin: new(24, 86))
        };

        // These are the five interchangeable 16x14 construction slots from
        // the retail town layout. Other projects have one compatible lot and
        // remain fixed, exactly as the original land-selection rules require.
        private static readonly ConstructionLot[] FlexibleConstructionLots =
        {
            new(4, 24, 28, "West lot"),
            new(5, 40, 28, "West-central lot"),
            new(7, 88, 28, "Northeast lot"),
            new(28, 24, 86, "Southwest lot"),
            new(31, 88, 86, "Southeast lot")
        };

        private const int ConstructionRows = 5;
        private readonly List<BuildingProject> _builtTownLots = new();
        private readonly List<BuildingProject> _availableConstructionProjects = new();
        private readonly List<ConstructionLot> _availableConstructionLots = new();
        private readonly Dictionary<int, float> _constructionGround = new();
        private readonly List<UnityEngine.Object> _constructionGeometry = new();
        private Transform _retailTownObjectRoot;
        private bool _constructionOpen, _constructionConfirm, _constructionChoosingLot;
        private int _constructionRow, _constructionLotRow;
        private ConstructionLot _selectedConstructionLot;
        private string _constructionMessage;
        private bool InCarpenterShop => _interior && _interior.interiorId == CarpenterInterior;

        private int ConstructionUpgradeScore
        {
            get
            {
                int score = CurrentHomeRank + CurrentHutRank;
                foreach (var project in BuildingProjects)
                {
                    if (project.Id is "home_1" or "home_2" || project.HutRank > 0) continue;
                    if (ProjectBuilt(project)) score++;
                }
                return score;
            }
        }

        private static bool ProjectBuilt(BuildingProject project) => ProjectBuilt(project, CurrentHomeRank, CurrentHutRank,
            TownSaveVariables.GetBool(ConstructionKey + project.Id));

        private static bool ProjectBuilt(BuildingProject project, int homeRank, int hutRank, bool completed) => project.Id switch
        {
            "home_1" => homeRank >= 1,
            "home_2" => homeRank >= 2,
            _ => project.HutRank > 0 ? hutRank >= project.HutRank : completed
        };

        private static bool UsesFlexibleConstructionLot(BuildingProject project) => project.Id is
            "arcade" or "alley" or "gym" or "theater" or "casino";

        private static string ConstructionLotKey(BuildingProject project) =>
            ConstructionKey + project.Id + ConstructionLotSuffix;

        // Retail: paying Tonka only stores a pending building record; into_dn_door_jobs
        // (apply_building_pending_updates) turns it into a built record on the next Tower trip.
        // The port applies it when the run ends, so the building is standing on the way back.
        private const string PendingConstructionKey = ConstructionKey + "pending";
        private const string PendingFountainKey = ConstructionKey + "fountain.pending";
        private static string PendingConstructionId => TownSaveVariables.GetString(PendingConstructionKey);
        private static bool ConstructionPending => !string.IsNullOrEmpty(PendingConstructionId);

        private static void ApplyPendingConstruction()
        {
            if (TownSaveVariables.GetBool(PendingFountainKey))
            {
                TownSaveVariables.SetBool(ConstructionKey + "fountain", true);
                TownSaveVariables.SetBool(PendingFountainKey, false);
            }
            string id = PendingConstructionId;
            if (string.IsNullOrEmpty(id)) return;
            var project = Array.Find(BuildingProjects, candidate => candidate.Id == id);
            if (project != null)
            {
                if (project.Id == "home_1" || project.Id == "home_2")
                    TownSaveVariables.SetInt(HomeRankKey, Mathf.Max(CurrentHomeRank, project.Id == "home_1" ? 1 : 2));
                else if (project.HutRank > 0)
                    TownSaveVariables.SetInt(HutRankKey, Mathf.Max(CurrentHutRank, project.HutRank));
                else
                {
                    TownSaveVariables.SetBool(ConstructionKey + project.Id, true);
                    if (project.Id == "theater") TownSaveVariables.SetBool(StoryPrefix + "fon.theaterBuilt", true);
                }
            }
            TownSaveVariables.SetString(PendingConstructionKey, string.Empty);
        }

        private static ConstructionLot DefaultConstructionLot(BuildingProject project)
        {
            int slot = project.Id switch
            {
                "casino" => 4,
                "theater" => 5,
                "gym" => 7,
                "arcade" => 28,
                "alley" => 31,
                _ => -1
            };
            return Array.Find(FlexibleConstructionLots, candidate => candidate.Slot == slot);
        }

        private static ConstructionLot SavedConstructionLot(BuildingProject project)
        {
            if (!UsesFlexibleConstructionLot(project)) return null;
            string key = ConstructionLotKey(project);
            int slot = TownSaveVariables.HasValue(key) ? TownSaveVariables.GetInt(key) : -1;
            return Array.Find(FlexibleConstructionLots, candidate => candidate.Slot == slot) ??
                DefaultConstructionLot(project);
        }

        private static BuildingProject PlaceProjectOnSavedLot(BuildingProject project)
        {
            var lot = SavedConstructionLot(project);
            return lot == null ? project : project.AtLot(lot.Origin);
        }

        private static void EnsureConstructionLotAssignments()
        {
            // Keep valid player choices, repair collisions from the old library/arcade
            // classification, and reserve pending work before offering another parcel.
            var occupied = new HashSet<int>();
            var unassigned = new List<BuildingProject>();
            bool changed = false;
            foreach (var project in BuildingProjects)
            {
                if (!UsesFlexibleConstructionLot(project) ||
                    (!ProjectBuilt(project) && project.Id != PendingConstructionId)) continue;
                string key = ConstructionLotKey(project);
                int saved = TownSaveVariables.GetInt(key, -1);
                if (TownSaveVariables.HasValue(key) &&
                    Array.Exists(FlexibleConstructionLots, lot => lot.Slot == saved) && occupied.Add(saved)) continue;
                unassigned.Add(project);
            }
            foreach (var project in unassigned)
            {
                var lot = DefaultConstructionLot(project);
                if (lot == null || occupied.Contains(lot.Slot))
                    lot = Array.Find(FlexibleConstructionLots, candidate => !occupied.Contains(candidate.Slot));
                if (lot == null) continue;
                occupied.Add(lot.Slot);
                TownSaveVariables.SetInt(ConstructionLotKey(project), lot.Slot);
                changed = true;
            }
            if (changed) TownSaveVariables.Save();
        }

        private static bool ConstructionLotAvailable(BuildingProject project, ConstructionLot lot)
        {
            foreach (var candidate in BuildingProjects)
                if (candidate.Id != project.Id && UsesFlexibleConstructionLot(candidate) &&
                    (ProjectBuilt(candidate) || candidate.Id == PendingConstructionId) &&
                    SavedConstructionLot(candidate)?.Slot == lot.Slot) return false;
            return true;
        }

        private void RefreshConstructionLots(BuildingProject project)
        {
            _availableConstructionLots.Clear();
            _selectedConstructionLot = null;
            _constructionLotRow = 0;
            if (!UsesFlexibleConstructionLot(project)) return;

            foreach (var lot in FlexibleConstructionLots)
            {
                if (ConstructionLotAvailable(project, lot)) _availableConstructionLots.Add(lot);
            }
        }

        private void SelectConstructionLot(int row)
        {
            if (row < 0 || row >= _availableConstructionLots.Count) return;
            _constructionLotRow = row;
            _selectedConstructionLot = _availableConstructionLots[row];
            _constructionChoosingLot = false;
            _constructionConfirm = true;
            _constructionMessage = null;
            PlayRetailSound(RetailSfx.Confirm);
        }

        private static int ConstructionPlanFlag(string id) => id switch
        {
            "hospital" => HushClinicTalkFlag,
            "library" => LibraryPlanFlag,
            "alley" => BowlingPlanFlag,
            "gym" => GymPlanFlag,
            "circuit" => CircuitPlanFlag,
            "theater" => TheaterPlanFlag,
            "casino" => CasinoPlanFlag,
            "arcade" => ArcadePlanFlag,
            _ => 0
        };

        private static string ProjectRequirement(BuildingProject project)
        {
            int flag = ConstructionPlanFlag(project.Id);
            if (flag != 0 && !TownRetailScriptFlags.CreatePersistent().IsFlagSet(flag))
                return "Talk to the resident who requested this project.";

            return project.Id switch
            {
                // Nico's donations complete the fountain directly.
                "fountain" => "Help Nico with her fundraiser.",
                "temple" when !TownSaveVariables.GetBool(TempleRequestKey) =>
                    "Talk to Jorda about the temple.",
                "home_2" or "temple" when CurrentHomeRank == 0 =>
                    "Expand Koh's house first.",
                _ when project.HutRank > CurrentHutRank + 1 =>
                    "Order the previous hut expansion first.",
                _ => null
            };
        }

        private void UnlockConstructionPlan(int flag)
        {
            TownRetailScriptFlags.CreatePersistent().SetBit(flag);
            PersistTownProgress();
        }

        private bool OfferConstructionPlan(NPCController npc, int flag, string english) =>
            StoryAsk(npc, english,
                ("Ask Tonka to build it", () => UnlockConstructionPlan(flag)),
                ("Later", null));

        private static int JordaBlinkFrame(float started)
        {
            int elapsed = Mathf.FloorToInt((Time.unscaledTime - started) * 60f);
            return StoryPortraitFrame(JordaBlinkDurations, elapsed);
        }

        private Texture2D JordaDialoguePortrait(float started)
        {
            int frame = JordaBlinkFrame(started);
            if (AssetMode.IsReimagined) return StreamPortraitFrame(JordaPortrait, frame == 3 ? 1 : frame);
            var open = StreamPortrait(JordaPortrait);
            var closed = StreamPortrait(JordaEyesClosed);
            // The existing HD closed-eye artwork matches retail frame 2.
            return frame == 2 ? closed ?? open ?? StreamPortrait(JordaEyesClosedRetail) : open;
        }

        private void DrawJordaBlink(Texture2D portrait, Rect box, float started)
        {
            if (AssetMode.IsReimagined || Event.current.type != EventType.Repaint) return;
            var halfClosed = StreamPortrait(JordaEyesHalfClosed);
            if (!portrait || !halfClosed || JordaBlinkFrame(started) is not (1 or 3)) return;
            // The original uses the same transitional pose in frames 1 and 3.
            DrawDialoguePortraitPatch(portrait, halfClosed, box, Rect.MinMaxRect(635f / 1024f, 465f / 1536f,
                878f / 1024f, 678f / 1536f));
        }

        // The Temple conversation is recorded in TOWN.BIN around 0x5B56C0.
        // Keep its small pages separate: the original message flow advanced one
        // retail window at a time and included choices between each lesson.
        private bool JordaTalk(NPCController npc, string english, System.Action next = null) =>
            StoryTalk(npc, english, JordaPortrait, next);

        private bool JordaAsk(NPCController npc, string english,
            params (string Label, System.Action Apply)[] choices) =>
            StoryAsk(npc, english, JordaPortrait, choices);

        private readonly struct JordaStoryLine
        {
            internal readonly string English;

            internal JordaStoryLine(string english)
            {
                English = english;
            }
        }

        private bool JordaTalkSequence(NPCController npc, System.Action next, params JordaStoryLine[] lines)
        {
            if (lines == null || lines.Length == 0)
            {
                next?.Invoke();
                return true;
            }
            return JordaTalkSequenceAt(npc, lines, 0, next);
        }

        private bool JordaTalkSequenceAt(NPCController npc, JordaStoryLine[] lines, int index, System.Action next)
        {
            JordaStoryLine line = lines[index];
            System.Action continueSequence = index + 1 < lines.Length
                ? () => JordaTalkSequenceAt(npc, lines, index + 1, next)
                : next;
            return JordaTalk(npc, line.English, continueSequence);
        }

        private static readonly JordaStoryLine[] JordaTowerBasics =
        {
            new("When entering the dungeon of the tower, you can find rare items and monster eggs."),
            new("If you bring these back with you, you can exchange them for money."),
            new("But the tower is a monster nest. Danger will always follow you."),
            new("You may be an adult now, but in the eyes of the veteran tamers, you're still a kid."),
            new("Whether you can survive the dungeon or not all depends on your ability to tame the monsters."),
            new("It's a quality your ancestors had, so you should have inherited the same skills."),
            new("You should get monster eggs to hatch, and train them to fight for you."),
            new("The key to your success depends on this!"),
            new("As you know, you can also sell familiars, but they're not as valuable as the unhatched monster eggs."),
            new("Also, the value of the eggs themselves can differ."),
            new("Give some thought to which eggs you want to use as your familiars and which you want to sell.")
        };

        private static readonly JordaStoryLine[] JordaTowerSecrets =
        {
            new("There are three secrets to the tower."),
            new("First, it is said that you will always get lost when first entering the tower. Why do you think this is?"),
            new("There is a spell cast on the inner structure so that the interior will change."),
            new("This is the first secret."),
            new("Next, even the warriors that repeatedly challenge return after only reaching the lower levels. Why do you think this is?"),
            new("Because there is a spell cast at the entrance to reduce the power of human beings."),
            new("That's why everyone starts at the first level each and every time."),
            new("This is the second secret."),
            new("The last secret has to do with what you have."),
            new("If you try to enter with too many items, the entrance of the tower will close, not allowing you to enter."),
            new("Probably because it's the monster tower, a place where demons with empty hearts rest.")
        };

        private bool JordaTowerLesson(NPCController npc)
        {
            return JordaAsk(npc, "Do you want me to give you information on the specifics of the tower?",
                ("Read the sacred book", OpenJordaManual),
                ("Yes.", () => JordaTalk(npc, "I'm going to instruct you thoroughly, so listen up.", () => JordaTeachBasics(npc))),
                ("I don't need you to tell me.", () => JordaTalk(npc,
                    "Ha, ha, ha...")));
        }

        private void JordaTeachBasics(NPCController npc)
        {
            JordaTalkSequence(npc, () => JordaAsk(npc, "Okay, do you understand to this point?",
                    ("Yes.", () => JordaOfferSecrets(npc)),
                    ("Not at all.", () => JordaRepeatBasics(npc))),
                JordaTowerBasics);
        }

        private void JordaRepeatBasics(NPCController npc)
        {
            JordaTalk(npc, "I'll tell you one more time, so make sure you listen well.", () =>
                JordaTalkSequence(npc, () => JordaAsk(npc, "All right, NOW do you understand?",
                        ("Yes.", () => JordaOfferSecrets(npc)),
                        ("Not at all.", () => JordaOfferSecrets(npc))),
                    JordaTowerBasics));
        }

        private bool JordaOfferSecrets(NPCController npc) =>
            JordaAsk(npc, "Moving along to the next point...",
                ("Go on, go on.", () => JordaTeachSecrets(npc)),
                ("I’ve heard enough.", () => JordaFinishTowerLesson(npc)));

        private void JordaTeachSecrets(NPCController npc)
        {
            JordaTalkSequence(npc, () => JordaAsk(npc, "Okay, do you understand to this point?",
                    ("Yes.", () => JordaFinishTowerLesson(npc)),
                    ("Not at all.", () => JordaRepeatSecrets(npc))),
                JordaTowerSecrets);
        }

        private void JordaRepeatSecrets(NPCController npc)
        {
            JordaTalk(npc, "You’ve got to be kidding! ...... Oh well.", () =>
                JordaTalk(npc, "I’ll tell you one more time, so make sure you listen well.", () =>
                        JordaTalkSequence(npc, () => JordaAsk(npc, "All right, NOW do you understand?",
                                ("Yes.", () => JordaFinishTowerLesson(npc)),
                                ("Not at all", () =>
                                    JordaTalkSequence(npc, () => JordaFinishTowerLesson(npc),
                                        new JordaStoryLine("You’ve got to be kidding! ...... Oh well."),
                                        new JordaStoryLine("I told you, I’m not going to repeat myself."),
                                        new JordaStoryLine("You really should be listening when someone is talking.")))),
                            JordaTowerSecrets)));
        }

        private void JordaFinishTowerLesson(NPCController npc)
        {
            JordaTalkSequence(npc, null,
                new JordaStoryLine("Listen, {name}. Everything I told you, I heard from Guy."),
                new JordaStoryLine("Think of it as your father telling you, and don't forget it."));
        }

        private bool JordaTempleRebuildStory(NPCController npc)
        {
            return JordaTalk(npc, "Oh, hi {name}. You have really come a long way.", () => JordaAsk(npc,
                    "So, why are you here today?",
                    ("Read the sacred book", OpenJordaManual),
                    ("To build a bigger temple.", () =>
                        JordaTalkSequence(npc, () => JordaAsk(npc,
                                "But to rebuild this would cost 4,000 G. Do you have that kind of money?",
                                ("I’ll give you 4,000 G.", () => JordaAcceptTempleOffer(npc)),
                                ("I haven’t got that much.", () => JordaTempleCannotPay(npc))),
                            new JordaStoryLine("What did you say!? You’re going to rebuild this temple!?"),
                            new JordaStoryLine("That’s wonderful! Bless your heart!"),
                            new JordaStoryLine("It’s a fact that this temple is becoming too small for its purposes."))),
                    ("Nothing in particular.", () => JordaTalk(npc,
                        "Ha, ha, Doesn’t matter. Even if you’re here for no reason, just the fact that you’ve come is a big step forward."))));
        }

        private void JordaTempleCannotPay(NPCController npc) =>
            JordaTalk(npc, "Don’t feel bad, it’s the feeling that counts.");

        private void JordaAcceptTempleOffer(NPCController npc)
        {
            if (_gold < TempleRenovationCost)
            {
                JordaTempleCannotPay(npc);
                return;
            }

            JordaTalk(npc, "Is that right? Well in that case, I shall gratefully accept.", () =>
                {
                    TownSaveVariables.SetBool(TempleRequestKey, true);
                    PersistTownProgress();
                    if (!StoryBuilding("alley") && !TownRetailScriptFlags.CreatePersistent().IsFlagSet(BowlingPlanFlag))
                        JordaBowlingProposal(npc);
                });
        }

        // TOWN.BIN 0x5CB806–0x5CBABA.
        private bool JordaTempleThanks(NPCController npc)
        {
            return JordaTalk(npc, "{name}. What do you think? Don’t you think the temple turned out great?", () => JordaAsk(npc,
                    "I owe this all to you. Your father up in heaven would be mighty proud of you.",
                    ("I’m doing this for the city.", () =>
                        JordaTalkSequence(npc, MarkJordaTempleThanked,
                            new JordaStoryLine("That’s great! That’s wonderful!! What happened to you!?"),
                            new JordaStoryLine("As a kid you were always up to no good."))),
                    ("I’m regretting it, though.", () =>
                        JordaTalkSequence(npc, MarkJordaTempleThanked,
                            new JordaStoryLine("Ha, ha... Well, at least you’re honest."),
                            new JordaStoryLine("But those feelings of regret should pass once you see the people’s delighted faces.")))));
        }

        private void MarkJordaTempleThanked()
        {
            TownSaveVariables.SetBool(TempleThankedKey, true);
            PersistTownProgress();
        }

        private bool JordaBowlingProposal(NPCController npc)
        {
            return JordaTalkSequence(npc, () => UnlockConstructionPlan(BowlingPlanFlag),
                new JordaStoryLine("{name}. If you want to help this town, I'm sure people would be delighted if you could build places where the people can go to enjoy themselves."),
                new JordaStoryLine("Let’s see, for example how about a [Bowling Center]?"),
                new JordaStoryLine("People can get together and have fun, that would be great to have."));
        }

        private bool JordaCasinoProposal(NPCController npc)
        {
            return JordaTalkSequence(npc, () => UnlockConstructionPlan(CasinoPlanFlag),
                new JordaStoryLine("{name}, oh {name}."),
                new JordaStoryLine("I’ve been thinking since the last time, on what the people of this town would enjoy,"),
                new JordaStoryLine("and came up with the idea of a [Casino]. What do you think? Gambling can be a lot of fun."),
                new JordaStoryLine("But don't tell anybody this was my idea."));
        }

        private bool FonTalk(NPCController npc, string english, System.Action next = null) =>
            StoryTalk(npc, english, FonPortrait, next);

        private bool FonAsk(NPCController npc, string english,
            params (string Label, System.Action Apply)[] choices) =>
            StoryAsk(npc, english, FonPortrait, choices);

        private readonly struct FonStoryLine
        {
            internal readonly string English;

            internal FonStoryLine(string english)
            {
                English = english;
            }
        }

        private bool FonTalkSequence(NPCController npc, System.Action next, params FonStoryLine[] lines)
        {
            if (lines == null || lines.Length == 0)
            {
                next?.Invoke();
                return true;
            }
            return FonTalkSequenceAt(npc, lines, 0, next);
        }

        private bool FonTalkSequenceAt(NPCController npc, FonStoryLine[] lines, int index, System.Action next)
        {
            FonStoryLine line = lines[index];
            System.Action continueSequence = index + 1 < lines.Length
                ? () => FonTalkSequenceAt(npc, lines, index + 1, next)
                : next;
            return FonTalk(npc, line.English, continueSequence);
        }

        // TOWN.BIN 0x2DA806–0x2DAF20.
        private bool FonConstructionStory(NPCController npc, bool theaterPlanned)
        {
            if (theaterPlanned)
                return FonTheaterPlanReminder(npc);

            return FonAsk(npc, "{name}!\nHow’s it going?",
                ("Not too bad.", () =>
                    FonTalk(npc, "That’s good!\nTell me if you have something juicy.", () => FonEntertainmentQuestion(npc))),
                ("Not good at all.", () =>
                    FonTalk(npc, "Wish you well.", () => FonEntertainmentQuestion(npc))));
        }

        private void FonEntertainmentQuestion(NPCController npc)
        {
            FonAsk(npc, "By the way, are you interested in entertainment, {name}?",
                ("I say no to fenderbender", () =>
                    FonTalk(npc, "Whhaat?\nShoo, shoo. I’m busy looking for sponsors. Go away.")),
                ("I am the entertainment!", () =>
                    FonTheaterProposal(npc)));
        }

        private void FonTheaterProposal(NPCController npc)
        {
            FonTalkSequence(npc, () => UnlockConstructionPlan(TheaterPlanFlag),
                new FonStoryLine("{name}, baby. Let’s get along."),
                new FonStoryLine("To commemorate our friendship, I’ll tell you something very juicy. Theater! {name}, listen."),
                new FonStoryLine("The future is an age of culture! This town Monsbaiya is going to be famous for its theater."),
                new FonStoryLine("You said you were going to make money in the tower."),
                new FonStoryLine("How about building a theater and hiring me, Fon, the entertainer?!"),
                new FonStoryLine("I promise you sold out shows every night.\nTheater it is, don’t forget it!"));
        }

        private bool FonTheaterPlanReminder(NPCController npc)
        {
            return FonTalkSequence(npc, () =>
                FonAsk(npc, "We’re such good friends! Oh please! Build a theater, c’mon!",
                    ("I’ll think about it.", () =>
                        FonTalk(npc, "I asked you, OK?")),
                    ("No.", () =>
                        FonTalk(npc, "Oh no! What a terrible things to say to a friend, {name}, you meanie!"))),
                new FonStoryLine("{name}! {name}!"),
                new FonStoryLine("How come you aren’t building a theater? You meanie! Oh please! Please build a theater!"));
        }

        // TOWN.BIN 0x2D6809–0x2D697F.
        // TOWN.BIN 0x2D6800: the door scene is a one-day event ("We will finish the preparation soon").
        // Fon used to stay on the cell in front of the door forever, so the theater could never be
        // entered. He now stands there until the day after he thanked Koh (or until he does), then the
        // theater is open and he is inside (theater_fon).
        private const string FonTheaterDoorDayKey = StoryPrefix + "fon.theaterDoorDay";
        private bool FonGuardsTheaterDoor => !TownSaveVariables.GetBool(StoryPrefix + "fon.theaterDoorThanked") ||
            StoryDay <= TownSaveVariables.GetInt(FonTheaterDoorDayKey, -1);

        private bool FonTheaterDoorStory(NPCController npc)
        {
            if (TownSaveVariables.GetBool(StoryPrefix + "fon.theaterDoorThanked"))
                return FonTalk(npc, "We will finish the preparation soon so look forward to it, won’t you?");
            return FonTalkSequence(npc, () =>
                {
                    TownSaveVariables.SetBool(StoryPrefix + "fon.theaterDoorThanked", true);
                    TownSaveVariables.SetInt(FonTheaterDoorDayKey, StoryDay);
                    PersistTownProgress();
                },
                new FonStoryLine("Hey, {name}! Hey, {name}!\nThank you ! I just love it!"),
                new FonStoryLine("You built such a magnificant theater for me!"),
                new FonStoryLine("What ?\nNot for me ?"),
                new FonStoryLine("Don’t be so uptight.\nI will make Monsbaiya the best place for entertainment."));
        }

        // Pen (speaker 0x0E, carpenter's apprentice), TOWN.BIN 0x5EB002–0x5EBCA0. Every page is its own script entry;
        // the native selector that picks one was not decoded, so the order follows the construction progress
        // (ConstructionUpgradeScore) and the request stage: an inference. In the original Pen takes the money himself
        // and asks where to build ("Where did you want to build it?", flag 0x12C9 F_playland_build); here the plan is
        // unlocked and Tonka's lot/payment screen opens, which plays the same choice.
        private bool PenConstructionStory(NPCController npc, bool arcadePlanned)
        {
            int score = ConstructionUpgradeScore;
            int stage = TownSaveVariables.GetInt(ArcadeRequestStageKey);
            if (arcadePlanned)
                return TownDialogueSequence(npc, null, null,
                    "Hi, {name}.\nDid you bring some work again?");
            if (score < 1)
                return TownDialogueSequence(npc, null, null,
                    "Hi {name}, fancy seeing you\nhere.",
                    "The Boss will still not\nrecognize me as being\ncompetent.",
                    "I just hope that he’ll give me\nsome work soon.",
                    "Just watch me, {name},\nI’m not going to remain a kid\nfor much longer.");
            if (score < 2)
                return TownDialogueSequence(npc, null, null,
                    "Hi, {name}.\nDid you bring some work again?");
            if (score < 3)
                return TownDialogueSequence(npc, null, null,
                    "{name}, listen to me.",
                    "The other day, I was finally\ngiven work that I’m in charge\nof.",
                    "Whattaya say,\nLuck is starting to roll in my\nway.");
            if (stage < 1)
                return TownDialogueSequence(npc, null, () =>
                    {
                        TownSaveVariables.SetInt(ArcadeRequestStageKey, 1);
                        PersistTownProgress();
                    },
                    "Hi, {name}.",
                    "You’ve been bringing us a lot\nof work lately.\nDoes the tower pay well?",
                    "I have a dream.\nI’m still a long long way from\nreaching the level of the Boss.",
                    "But when it comes to detail,\nI’m very confident in my\nskills.",
                    "I’d like to take advantage of\nthis by building an amusement\ncenter someday filled with\nitems that take advantage of\nthese skills.");
            int price = BuildingProjects.FirstOrDefault(project => project.Id == "arcade")?.Price ?? 3000;
            void TooGood() => StoryTalk(npc, "I thought so.  It was too good\nto be true.");
            return TownDialogueSequence(npc, null, () => StoryAsk(npc, "", null,
                    ("Do you want me to pay for it?", () => StoryAsk(npc, $"But it’ll cost {price}G.", null,
                        ("I’ll hand you that money.", () =>
                        {
                            if (_gold < price) { TooGood(); return; }
                            TownDialogueSequence(npc, null, () =>
                                {
                                    UnlockConstructionPlan(ArcadePlanFlag);
                                    StoryTalk(npc, "All right.\nWatch closely, Pen the\nCarpenter’s at work!", OpenCarpenter);
                                },
                                "...\nYou’re such a nice guy!",
                                "I knew all along that some day\nyou’d become an influential\nfigure.",
                                "Where did you want to build it?");
                        }),
                        ("I don’t have enough money.", TooGood))),
                    ("You’re right.", null)),
                "Hi, {name}.",
                "Before you know it, you’re\ndeveloping that warrior look\non your face.",
                "I talked to you about my dream,\ndidn’t I, {name}?",
                $"It’s going to cost {price}G,\nthough.",
                "If you happen to meet someone\nwith lots of money, could you\nmention to that person about\nthe amusement center?",
                "But I guess there’s no one in\nthis city that would seriously\nthink about an amusement\ncenter.");
        }

        // TOWN.BIN 0x66D823–0x66E546.
        private bool SilverConstructionStory(NPCController npc, bool circuitPlanned)
        {
            if (circuitPlanned)
                return TownDialogueSequence(npc, SilverPortrait, null,
                    "Har, har, har.\nMonster racing is a lot of fun.",
                    "I believe you about the Monster Race Course.\nAsk the carpenter about it!");
            if (TownSaveVariables.GetInt(CircuitRequestStageKey) != 0)
                return SilverRaceTrackOffer(npc);
            return TownDialogueSequence(npc, SilverPortrait, () =>
                {
                    TownSaveVariables.SetInt(CircuitRequestStageKey, 1);
                    PersistTownProgress();
                    SilverRaceTrackOffer(npc);
                },
                "What is it kid?\nYou interested in horses?",
                "I guess it’s true that monster tamers understand the heart of a monster.",
                "In the old days I would take a horse that I brought up here to the Monster Race Course in the city of Haruka, and win lots of money with my son.",
                "Now that’s not possible.\nWith my leg in this state, I cannot endure the long journey.",
                "I live on the money I make from selling my horses to the Treasure Hunters.",
                "If only I had the money, I would rebuild this into a Monster Race Course, and then I’d be in business again.",
                "When that happens, I’ll be happy to use you as a jockey from time to time.",
                "Is there something else you wanted?",
                "Har, har, har.\nMonster racing is a lot of fun.");
        }

        private bool SilverRaceTrackOffer(NPCController npc) =>
            SilverAsk(npc, "What is it?",
                ("Nothing.", null),
                ("I’m building a race track!", () =>
                    TownDialogueSequence(npc, SilverPortrait, () =>
                        SilverAsk(npc, "It’ll cost 30000G.",
                            ("I don’t have enough money.", () =>
                                SilverTalk(npc, "Didn’t think so.")),
                            ("Money is not a concern.", () => SilverAcceptsRaceTrack(npc))),
                        "Har, har, har, har.\nYeah, that’s the spirit.",
                        "......\n... you serious?")));

        private void SilverAcceptsRaceTrack(NPCController npc)
        {
            const string nameKnown = StoryPrefix + "silver.knowsName";
            int highestFloor = TownReputation.Read().HighestFloor;
            if (highestFloor >= 20 && !TownSaveVariables.GetBool(nameKnown))
            {
                TownDialogueSequence(npc, SilverPortrait, () =>
                    {
                        TownSaveVariables.SetBool(nameKnown, true);
                        SilverRaceTrackAgreement(npc);
                    },
                    "... I don’t believe it.\nWho are you, anyway?",
                    "... what, you’re {name}!?\nOf course, there isn’t a soul in the city that doesn’t know your name.",
                    $"In that tower where the veteran adults return after only making it to level one or two, I hear you’ve made it all the way to level {highestFloor}.",
                    "That’s amazing.\nJust incredible.",
                    "Well if it’s you thats offering, {name}, I guess it’s true.",
                    "Good.  Will you let me manage the place?");
                return;
            }

            SilverTalk(npc, "... I don’t believe it.\nYou are serious.\nThen will you let me manage the place?", () => SilverRaceTrackAgreement(npc));
        }

        private void SilverRaceTrackAgreement(NPCController npc)
        {
            TownDialogueSequence(npc, SilverPortrait, () => UnlockConstructionPlan(CircuitPlanFlag),
                "I’ll make sure you’re treated royally when you come.",
                "If you could call upon the carpenter now, it should be built by the time you come back from one adventure.",
                "Har, har, har, har, har.\nLife is wonderful.");
        }

        private bool SilverTalk(NPCController npc, string english, System.Action next = null) =>
            StoryTalk(npc, english, SilverPortrait, next);

        private bool SilverAsk(NPCController npc, string english,
            params (string Label, System.Action Apply)[] choices) =>
            StoryAsk(npc, english, SilverPortrait, choices);

        // TOWN.BIN 0x61B7F6–0x61C30B.
        private bool BarryShopConversation(NPCController npc)
        {
            int highestFloor = TownSaveVariables.GetInt(TownReputation.HighestFloorKey);
            int stage = TownSaveVariables.GetInt(GymRequestStageKey);
            bool gymBuilt = StoryBuilding("gym");
            var flags = TownRetailScriptFlags.CreatePersistent();
            if (gymBuilt)
                return TownDialogueSequence(npc, null, OpenBarryServices,
                    "What?. Well.\nBut you’re so much more powerful now, {name}.",
                    "I like to keep fit and lift weights myself.\nI go to the Gym often.",
                    "But my dad gets angry at me because there’s no one at this store.",
                    "Regardless, I am full of praise for you, {name}.");
            if (!flags.IsFlagSet(GymPlanFlag) && (highestFloor >= 30 || stage >= 4 || TownSaveVariables.GetBool(GymRequestKey)))
                return TownDialogueSequence(npc, null, () =>
                    {
                        UnlockConstructionPlan(GymPlanFlag);
                        OpenBarryServices();
                    },
                    "Welcome.\nI’m naturally expecting some business.",
                    "What?... Well.\nBut you’re so much more powerful now, {name}.",
                    "I like to keep fit and lift weights myself.  The other day I heard about a Gym.",
                    "It’s in some other city.\nIt would be nice to have one here too.");
            if (stage == 0)
                return TownDialogueSequence(npc, null, () =>
                    StoryAsk(npc, "You’re only here to bug me anyway.",
                        ("No I’m not!", () => BarryFirstConversation(npc)),
                        ("You’re absolutely right.", OpenBarryServices)),
                    "Welco...  Oh, it’s you {name}.\nDon’t get in the way of my business, {name}.");
            if (highestFloor >= 20 && stage < 3)
                return StoryAsk(npc, "Welcome {name}.\nWhat?... Well.  By the way, how is it at the tower?",
                    ("Nothing to it.", () => BarryTowerTraining(npc)),
                    ("It’s a bit scary.", () => BarryTowerTraining(npc)),
                    ("Great place to earn money.", () => BarryTowerTraining(npc)));
            if (highestFloor >= 10 && stage == 1)
                return TownDialogueSequence(npc, null, () => SaveBarryConversation(2),
                    "Hello {name}.",
                    "What?... Well.  You seem different from before, {name}.\nWhat could it be?");
            return StoryTalk(npc, "Oh, it’s you {name}.\nI really can’t expect business from you.", OpenBarryServices);
        }

        private void BarryFirstConversation(NPCController npc)
        {
            TownDialogueSequence(npc, null, () =>
                StoryAsk(npc, "You can’t be a brat forever, you know.",
                    ("I’m a hunter.", () =>
                        StoryTalk(npc, "The ruins of the tower.", () => SaveBarryConversation(1))),
                    ("I’m a kid forever.", () =>
                        StoryTalk(npc, "You might be a kid at heart, but your appearance will give away your age.", () => SaveBarryConversation(1)))),
                "As I recall...",
                "You’ve had your fifteenth birthday, to officially become an adult, right?",
                "I was fifteen when I started looking after this store.");
        }

        private void BarryTowerTraining(NPCController npc)
        {
            TownDialogueSequence(npc, null, () => SaveBarryConversation(3),
                "But you’re looking so much more powerful, {name}.",
                "It’s a good way to train your body.  I’d like to go to the tower myself.",
                "But I’ve got to look after the store.");
        }

        private void SaveBarryConversation(int stage)
        {
            TownSaveVariables.SetInt(GymRequestStageKey, stage);
            PersistTownProgress();
            OpenBarryServices();
        }

        private void OpenBarryServices() => SetBarryShopPage(BarryShopPage.Services);

        private bool TryConstructionStory(NPCController npc)
        {
            var flags = TownRetailScriptFlags.CreatePersistent();
            int highestFloor = TownSaveVariables.GetInt(TownReputation.HighestFloorKey);
            if (npc.npcId == "jorda" && InTempleRoom && TryPriestDecurse(npc)) return true;
            switch (npc.npcId)
            {
                case "tonka" when InCarpenterShop:
                    return TonkaConstructionStory(npc);
                case "hush" when StoryRoom == HushClinic && highestFloor > 0 && !StoryBuilding("hospital"):
                    return HushClinicStory(npc);
                case "jorda" when StoryRoom == "Interior_11_temple":
                    if (CurrentHomeRank > 0 && !StoryBuilding("temple") &&
                        !TownSaveVariables.GetBool(TempleRequestKey))
                        return JordaTempleRebuildStory(npc);
                    if (TownSaveVariables.GetBool(TempleRequestKey) && !StoryBuilding("alley") && !flags.IsFlagSet(BowlingPlanFlag))
                        return JordaBowlingProposal(npc);
                    return JordaTowerLesson(npc);
                case "jorda" when StoryRoom == "Interior_12_temple_2":
                    if (!TownSaveVariables.GetBool(TempleThankedKey))
                        return JordaTempleThanks(npc);
                    if (!StoryBuilding("casino") && !flags.IsFlagSet(CasinoPlanFlag))
                        return JordaCasinoProposal(npc);
                    if (!StoryBuilding("alley") && !flags.IsFlagSet(BowlingPlanFlag))
                        return JordaBowlingProposal(npc);
                    if (StoryBuilding("casino"))
                        return JordaTempleShop(npc, "Ha, ha, ha...");
                    return JordaTempleShop(npc, "Look at how beautiful this place is!");
                case "construction_fon" or "carpenter_fon" when !StoryBuilding("theater"):
                    return FonConstructionStory(npc, flags.IsFlagSet(TheaterPlanFlag));
                case "construction_fon" or "carpenter_fon" when StoryBuilding("theater"):
                    return FonOutsideComedyInvitation(npc);
                case "shin" when OctopusDumplingStallAvailable:
                    return ShinStall(npc);
                case "theater_door_fon" when StoryBuilding("theater"):
                    return FonTheaterDoorStory(npc);
                case "silver" when !StoryBuilding("circuit"):
                    return SilverConstructionStory(npc, flags.IsFlagSet(CircuitPlanFlag));
                case "silver":
                    return SilverTalk(npc, "How are the Nyuels doing out at the track?");
                // Pen stays in the carpentry after the amusement center is built (his script has no line for leaving);
                // once the plan is paid he keeps the original "Did you bring some work again?" line.
                case "construction_pen":
                    return PenConstructionStory(npc, flags.IsFlagSet(ArcadePlanFlag));
            }
            return false;
        }

        private void SpawnConstructionResidents()
        {
            if (StoryBuilding("theater") && FonGuardsTheaterDoor)
            {
                // Use the placed lot, rather than the theater's default coordinates:
                // a player may choose a different construction lot for the building.
                var theater = _builtTownLots.Find(project => project.Id == "theater") ??
                    PlaceProjectOnSavedLot(Array.Find(BuildingProjects, project => project.Id == "theater"));
                Vector2 entrance = theater.Entrance;
                SpawnStoryResident("dar", "theater_door_fon", "Fon",
                    new Vector2Int(Mathf.RoundToInt(entrance.x), Mathf.RoundToInt(entrance.y + 1f)));
            }
            else if (StoryStage("vivian") >= 4)
                SpawnStoryResident("dar", "construction_fon", "Fon", new Vector2Int(87, 70));
            SpawnSilverTownNyuels();
        }

        // TOWN.BIN 0x5EA806–0x5EAFC3.
        private bool TonkaConstructionStory(NPCController npc)
        {
            const string introduced = "dialogue.tonka.introduced";
            if (!TownSaveVariables.GetBool(introduced))
                return TownDialogueSequence(npc, null, () =>
                    {
                        TownSaveVariables.SetBool(introduced, true);
                        PersistTownProgress();
                        TonkaWorkChoice(npc, "He was a great warrior and tamer.\nWhat is it today?");
                    },
                    "Oh, it’s you {name}.",
                    "You’re looking much more like your father than the last time I saw you some time ago.");

            if (ConstructionPending)
                return StoryTalk(npc, "Oh, it’s you {name}.\nI’m still busy with the job you paid for.\nIt’ll be finished by the time you come back from the tower.");

            return CurrentHomeRank switch
            {
                2 => TownDialogueSequence(npc, null, () =>
                        TonkaWorkChoice(npc, "For some reason, when I see you, I can’t wait to get right to work."),
                    "Oh, it’s you {name}."),
                1 => TonkaWorkChoice(npc, "Oh, it’s you {name}.\nDid you bring something for me to do?"),
                _ => TonkaWorkChoice(npc, "Oh, it’s you {name}.\nWhat is it today?")
            };
        }

        private bool TonkaWorkChoice(NPCController npc, string english) =>
            StoryAsk(npc, english,
                ("Do you want some work?", () =>
                    StoryTalk(npc, "What!?  You want me to do work for you!?!?\nOh, sorry.", OpenCarpenter)),
                ("I have nothing else to say.", null));

        private void OpenCarpenter()
        {
            EnsureConstructionLotAssignments();
            _constructionOpen = true;
            _constructionConfirm = false;
            _constructionChoosingLot = false;
            _constructionRow = 0;
            _constructionLotRow = 0;
            _selectedConstructionLot = null;
            _constructionMessage = null;
            RefreshConstructionProjects();
        }

        private void RefreshConstructionProjects()
        {
            _availableConstructionProjects.Clear();
            if (ConstructionPending)
            {
                _constructionRow = 0;
                _constructionMessage = "I’m still working on your last order. Come back after your next trip to the tower.";
                return;
            }
            foreach (var project in BuildingProjects)
                if (!ProjectBuilt(project) && ProjectRequirement(project) == null)
                    _availableConstructionProjects.Add(project);

            _constructionRow = Mathf.Clamp(_constructionRow, 0, Mathf.Max(0, _availableConstructionProjects.Count - 1));
        }

        private void BackFromCarpenter()
        {
            PlayRetailSound(RetailSfx.Cancel);
            _constructionMessage = null;
            if (_constructionConfirm)
            {
                _constructionConfirm = false;
                _constructionMessage = "Well, think about it.";
                if (_selectedConstructionLot != null) _constructionChoosingLot = true;
            }
            else if (_constructionChoosingLot)
            {
                _constructionChoosingLot = false;
                _selectedConstructionLot = null;
            }
            else _constructionOpen = false;
        }

        private bool HandleCarpenterInput()
        {
            if (!_constructionOpen) return false;
            if (!InCarpenterShop) { _constructionOpen = false; return false; }
            if (_cancel?.WasPressedThisFrame() == true) BackFromCarpenter();
            else if (_interact?.WasPressedThisFrame() == true)
            {
                if (_constructionConfirm) ConfirmConstruction();
                else if (_constructionChoosingLot) SelectConstructionLot(_constructionLotRow);
                else ChooseConstruction(_constructionRow);
            }
            else if (_constructionChoosingLot && _availableConstructionLots.Count > 0 && Keyboard.current != null)
            {
                int step = MenuDirectionPressed(1) ? -1 : MenuDirectionPressed(2) ? 1 : 0;
                int next = Mathf.Clamp(_constructionLotRow + step, 0, _availableConstructionLots.Count - 1);
                if (next != _constructionLotRow) PlayRetailSound(RetailSfx.Cursor);
                _constructionLotRow = next;
            }
            else if (!_constructionConfirm && _availableConstructionProjects.Count > 0 && Keyboard.current is { } keys)
            {
                int step = MenuDirectionPressed(1) ? -1 : MenuDirectionPressed(2) ? 1 : 0;
                int next = Mathf.Clamp(_constructionRow + step, 0, _availableConstructionProjects.Count - 1);
                if (next != _constructionRow) PlayRetailSound(RetailSfx.Cursor);
                _constructionRow = next;
            }
            return true;
        }

        private void ChooseConstruction(int row)
        {
            if (row < 0 || row >= _availableConstructionProjects.Count) return;
            _constructionRow = row;
            var project = _availableConstructionProjects[row];
            _constructionMessage = ProjectBuilt(project) ? "Already built." : ProjectRequirement(project);
            if (_constructionMessage != null) return;

            RefreshConstructionLots(project);
            if (UsesFlexibleConstructionLot(project))
            {
                if (_availableConstructionLots.Count == 0)
                {
                    _constructionMessage = "There are no free lots large enough for this project.";
                    return;
                }
                _constructionChoosingLot = true;
                PlayRetailSound(RetailSfx.Confirm);
                return;
            }

            _constructionConfirm = true;
            PlayRetailSound(RetailSfx.Confirm);
        }

        private void ConfirmConstruction()
        {
            if (!_constructionConfirm || !InCarpenterShop) return;
            var project = _availableConstructionProjects[_constructionRow];
            if (ConstructionPending || ProjectBuilt(project) || ProjectRequirement(project) != null) return;
            if (UsesFlexibleConstructionLot(project) && _selectedConstructionLot == null) return;
            if (_selectedConstructionLot != null && !ConstructionLotAvailable(project, _selectedConstructionLot))
            {
                RefreshConstructionLots(project);
                _constructionConfirm = false;
                _constructionChoosingLot = true;
                _constructionMessage = "That lot is occupied. Choose another lot.";
                return;
            }
            if (_gold < project.Price)
            {
                _constructionMessage = "You don't have enough gold.";
                return;
            }
            string scene = project.HutRank > 0 ? HutScenes[project.HutRank] :
                project.Id == "home_1" ? HomeScenes[1] : project.Interior == "KohHome" ? HomeScenes[2] : project.Interior;
            if ((project.Bounds.width > 0 && !AssetMode.Load<TextAsset>(ConstructionResources + project.Lot)) ||
                (scene != null && !Application.CanStreamedLevelBeLoaded("Assets/AzureDreams/Scenes/Interiors/" + scene + ".unity")))
            {
                _constructionMessage = "This project is unavailable in this build.";
                return;
            }
            // Built on the next Tower trip (ApplyPendingConstruction), not on payment.
            TownSaveVariables.SetString(PendingConstructionKey, project.Id);
            if (_selectedConstructionLot != null)
                TownSaveVariables.SetInt(ConstructionLotKey(project), _selectedConstructionLot.Slot);
            _gold -= project.Price;
            PersistTownProgress();
            _constructionConfirm = false;
            _constructionChoosingLot = false;
            _selectedConstructionLot = null;
            RefreshConstructionProjects();
            var tonka = _townPeople.Find(npc => npc && npc.npcId == "tonka");
            if (tonka)
            {
                _constructionOpen = false;
                TownDialogueSequence(tonka, null, OpenCarpenter,
                    $"Yes, I have {project.Price}G here.\nGive me a little time to build.",
                    "I should have it built before you return from your adventures.",
                    "I assure you, you’d be pleased with my work.");
            }
            PlayRetailSound(RetailSfx.Confirm);
        }

        private void DrawCarpenter()
        {
            if (!_constructionOpen || !InCarpenterShop) return;
            DrawHudPanel(new Rect(85, 86, 470, 301));
            ShopTitle(new Rect(103, 101, 432, 24), "Carpenter · Tonka");
            if (_constructionConfirm)
            {
                var project = _availableConstructionProjects[_constructionRow];
                CrispLabel(new Rect(103, 140, 432, 50), _constructionMessage ??
                    $"For that, you’d be looking at about {project.Price}G.");
                if (CrispButton(new Rect(103, 212, 215, 26), "I’m buying.")) ConfirmConstruction();
                if (CrispButton(new Rect(320, 212, 215, 26), "Naw, forget it.")) BackFromCarpenter();
                return;
            }
            if (_constructionChoosingLot)
            {
                CrispLabel(new Rect(103, 139, 432, 38), _constructionMessage ??
                    "Where in the city do you want it built?");
                for (int i = 0; i < _availableConstructionLots.Count; i++)
                {
                    var lot = _availableConstructionLots[i];
                    if (CrispButton(new Rect(103, 195 + i * 28, 432, 25),
                        (i == _constructionLotRow ? "› " : "") + lot.Name))
                    { SelectConstructionLot(i); break; }
                }
                if (ShopBackButton(new Rect(416, 350, 119, 26))) BackFromCarpenter();
                return;
            }
            string prompt = _availableConstructionProjects.Count > 0 ? "So what do you want me to build?" :
                "No projects are available.";
            CrispLabel(new Rect(103, 139, 432, 38), _constructionMessage ?? prompt);
            int first = _constructionRow / ConstructionRows * ConstructionRows;
            for (int i = first; i < Mathf.Min(first + ConstructionRows, _availableConstructionProjects.Count); i++)
            {
                var project = _availableConstructionProjects[i];
                if (CrispButton(new Rect(103, 195 + (i - first) * 28, 432, 25),
                    (i == _constructionRow ? "› " : "") + project.Name + $"   {project.Price} G"))
                { ChooseConstruction(i); break; }
            }
            if (first > 0 && ShopArrowButton(new Rect(103, 350, 110, 26), true)) _constructionRow = first - ConstructionRows;
            if (first + ConstructionRows < _availableConstructionProjects.Count &&
                ShopArrowButton(new Rect(218, 350, 110, 26), false)) _constructionRow = first + ConstructionRows;
            if (ShopBackButton(new Rect(416, 350, 119, 26))) BackFromCarpenter();
        }

        private void ResetConstructionView()
        {
            _constructionOpen = false;
            _builtTownLots.Clear();
            _constructionGround.Clear();
            _retailTownObjectRoot = null;
            foreach (var asset in _constructionGeometry)
                if (asset) Destroy(asset);
            _constructionGeometry.Clear();
        }

        private void ApplyTownConstruction(GameObject town)
        {
            EnsureConstructionLotAssignments();
            _fountainCollisionRoot = null;
            _fountainFaces.Clear();
            var shader = Shader.Find("AzureDreams/TownCaptured");
            if (!shader) return;
            foreach (var project in BuildingProjects)
            {
                if (project.Bounds.width <= 0 || !ProjectBuilt(project)) continue;
                // The second upgrade replaces the intermediate exterior.
                if (project.Id == "home_1" && CurrentHomeRank >= 2) continue;
                var data = AssetMode.Load<TextAsset>(ConstructionResources + project.Lot);
                if (!data) continue;
                var placedProject = PlaceProjectOnSavedLot(project);
                _builtTownLots.Add(placedProject);
                if (placedProject.Footprint.width > 0 && placedProject.Id != "fountain") _townBuildings.Add(placedProject.Footprint);
                // The final house upgrade has a raised east wing. Its collision must
                // cover the complete captured exterior, not just the small centre
                // section, otherwise Koh can walk through the visible extension.
                if (placedProject.Id == "home_2") _townBuildings.Add(Rect.MinMaxRect(58f, 50f, 62f, 57f));
                // Level 2 yard: the well and the two flower planters beside the house are solid.
                if (placedProject.Id == "home_1")
                {
                    _townBuildings.Add(Rect.MinMaxRect(52f, 55f, 54f, 57f));
                    _townBuildings.Add(Rect.MinMaxRect(51f, 51f, 52f, 53f));
                    _townBuildings.Add(Rect.MinMaxRect(60f, 51f, 61f, 53f));
                }
                CreateConstructionMesh(RetailTownObjectRoot(town.transform.parent), shader, data, placedProject);
            }
            if (_builtTownLots.Count == 0) return;

            foreach (var filter in town.GetComponentsInChildren<MeshFilter>())
            {
                var source = filter.sharedMesh;
                if (!source || !source.isReadable) continue;
                var positions = source.vertices;
                var mesh = Instantiate(source);
                for (int sub = 0; sub < source.subMeshCount; sub++)
                {
                    int[] indices = source.GetTriangles(sub);
                    var kept = new List<int>(indices.Length);
                    for (int i = 0; i < indices.Length; i += 3)
                    {
                        var center = filter.transform.TransformPoint(
                            (positions[indices[i]] + positions[indices[i + 1]] + positions[indices[i + 2]]) / 3f);
                        if (IsBuiltLot(new Vector2(center.x, center.z))) continue;
                        kept.Add(indices[i]); kept.Add(indices[i + 1]); kept.Add(indices[i + 2]);
                    }
                    mesh.SetTriangles(kept, sub, false);
                }
                filter.sharedMesh = mesh;
                _constructionGeometry.Add(mesh);
            }
        }

        private bool IsBuiltLot(Vector2 position)
        {
            foreach (var project in _builtTownLots)
                if (project.ReplaceBounds.Contains(position)) return true;
            return false;
        }

        private Transform RetailTownObjectRoot(Transform parent)
        {
            if (_retailTownObjectRoot) return _retailTownObjectRoot;
            var root = new GameObject("Monsbaiya objects — original retail lots");
            root.transform.SetParent(parent, false);
            _generated.Add(root);
            _retailTownObjectRoot = root.transform;
            return _retailTownObjectRoot;
        }

        private void CreateConstructionMesh(Transform parent, Shader shader, TextAsset asset, BuildingProject project)
        {
            using var reader = new BinaryReader(new MemoryStream(asset.bytes));
            int sections = reader.ReadInt32();
            var materials = new Material[sections];
            var triangles = new int[sections][];
            var vertices = new List<Vector3>();
            var uv = new List<Vector2>();
            for (int sub = 0; sub < sections; sub++)
            {
                string textureName = reader.ReadString();
                int count = reader.ReadInt32();
                var texture = AssetMode.Load<Texture2D>(ConstructionResources + "Textures/" + textureName);
                var material = new Material(shader) { mainTexture = texture };
                ConfigureTownFlowerMaterial(material, textureName);
                if (AssetMode.IsReimagined && IsTownTerrainAtlas(textureName))
                    material.SetFloat(TownGroundDetailId, 1f);
                if ((project.Id == "fountain" || project.Id == "home_2") && textureName is "page_44_clut_32390" or "page_44_clut_32448")
                {
                    var water = Shader.Find("AzureDreams/TownWater");
                    if (water) material.shader = water;
                    // The fountain: crystal-clear, faster water with splashes (Reimagined; the pool and the
                    // house pond keep the normal style and assets).
                    if (water && project.Id == "fountain")
                    {
                        // page_44_clut_32390 = basin (y 1.25), 32448 = the jet column (y 1.25..3.38) centred
                        // on (63.5, 71.5) in the fountain mesh (world coordinates).
                        bool jet = textureName == "page_44_clut_32448";
                        material.SetFloat("_Crystal", jet ? 2f : 1f);
                        material.SetVector("_FountainCenter", new Vector4(63.5f, 71.5f, 1.25f, 3.38f));
                        if (jet) material.SetVector("_Flow", material.GetVector("_Flow") * 4f);
                    }
                }
                materials[sub] = material;
                _constructionGeometry.Add(material);
                triangles[sub] = new int[count];
                for (int i = 0; i < count; i++)
                {
                    triangles[sub][i] = vertices.Count;
                    vertices.Add(new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle()));
                    uv.Add(new Vector2(reader.ReadSingle(), reader.ReadSingle()));
                }
            }
            int sampleCount = reader.ReadInt32();
            for (int i = 0; i < sampleCount; i++)
            {
                int x = reader.ReadByte(), z = reader.ReadByte();
                int placedX = x + Mathf.RoundToInt(project.WorldOffset.x);
                int placedZ = z + Mathf.RoundToInt(project.WorldOffset.y);
                _constructionGround[placedZ * RetailTownSize + placedX] = reader.ReadInt16() / 256f;
            }
            var mesh = new Mesh { name = project.English, indexFormat = IndexFormat.UInt32 };
            mesh.SetVertices(vertices);
            mesh.SetUVs(0, uv);
            mesh.subMeshCount = sections;
            for (int i = 0; i < sections; i++) mesh.SetTriangles(triangles[i], i, false);
            mesh.RecalculateBounds();
            Bounds bounds = mesh.bounds;
            TownRetailOriginalObjectLayout.ValidateVisualBounds(project.Id,
                Rect.MinMaxRect(bounds.min.x, bounds.min.z, bounds.max.x, bounds.max.z));
            _constructionGeometry.Add(mesh);
            var root = new GameObject(TownRetailOriginalObjectLayout.ObjectName(project.English, project.Id));
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(project.WorldOffset.x, 0f, project.WorldOffset.y);
            root.AddComponent<MeshFilter>().sharedMesh = mesh;
            root.AddComponent<MeshRenderer>().sharedMaterials = materials;
            if (project.Id == "fountain") SetupFountainCollision(root, mesh);
            _generated.Add(root);
        }

        private BuildingProject BuiltKohHome() => _builtTownLots.Find(project => project.Interior == "KohHome");

        private Vector3 ConstructionReturnPosition(BuildingProject project)
        {
            var outside = new Vector3(project.Entrance.x, 0f, project.Entrance.y + 1f);
            outside.y = TownTerrainHeight(outside) + TownActorFootOffset;
            return outside;
        }

        private readonly System.Collections.Generic.Dictionary<string, TownHouseDoor> _constructionDoors = new();

        private void EnterConstruction(BuildingProject project)
        {
            // The door swings open as Koh goes in (open_door_to_target, then the map change).
            if (_constructionDoors.TryGetValue(project.Id, out var door) && door && !door.IsOpeningOrOpen) door.Toggle();
            StartCoroutine(LoadInterior(ConstructionInterior(project), ConstructionReturnPosition(project), spawnAboveExitMarker: true));
        }

        private string ConstructionInterior(BuildingProject project) =>
            project.Interior == "KohHome" ? CurrentHomeScene() : project.Interior;

        private bool TryConstructionEntrance()
        {
            if (_interior || !_player || _heldTownPot || _carriedItem != null) return false;
            var position = _player.transform.position;
            foreach (var project in _builtTownLots)
            {
                if (project.Interior == null || Mathf.Abs(position.x - project.Entrance.x) > 1.05f ||
                    position.z < project.Entrance.y - 0.2f || position.z > project.Entrance.y + 1.7f) continue;
                EnterConstruction(project);
                return true;
            }
            return false;
        }
    }
}
