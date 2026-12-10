using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using AzureDreams.Core;

namespace AzureDreamsReimagined
{
    public sealed partial class TowerGameController
    {
        private const string StoryPrefix = "town.story.";
        private const int StoryComplete = 100;
        private const string NicoHouse = "Interior_22_nico_house";
        private const string CherrlHouse = "Interior_18_cherrl_house";
        private const string HushClinic = "Interior_0f_hospital";
        private const string CherrlHospital = "Interior_10_hospital_2";
        private const string RhodesHouse = "Interior_21_rhodes_house";
        private const string DrHalHouse = "Interior_24_dr_hal_house";
        private const string LibraryRoom = "Interior_07_library";
        private const string RestaurantRoom = "Interior_0e_restaurant";
        private const string BarRoom = "Interior_20_bar";
        private const string FortuneHouseInterior = "Interior_17_fortune_house";
        private const string TheaterRoom = "Interior_0b_theater";
        private const string PoolClosedRoom = "Interior_0d_pool_quest_not_done";
        private const string PoolOpenRoom = "Interior_0d_pool_quest_done";
        private const string CasinoRoom = "Interior_2b_casino_1";
        private const string MiaGlassesObjectId = "mia_glasses";
        private const int MiaFirstBook = 0;
        private const int MiaBookInterest = 1;
        private const int MiaBookAmused = 2;
        private const int MiaGhoshCollision = 3;
        private const int MiaGlassesOnFloor = 4;
        private const int MiaGlassesReturned = 5;
        private const int MiaAfterGlasses = 6;
        private const int MiaOpenUp = 7;
        private const int MiaPoolInvitation = 8;
        private const int MiaPoolDate = 9;
        private const int MiaLibraryFollowUpOne = 10;
        private const int MiaLibraryFollowUpTwo = 11;
        private const int MiaFollowStarts = 12;
        private const int MiaFollowing = 13;
        private const int MiaFollowingReady = 14;
        // The progression and terminal flag are the retail Nico route: Ft_niko_love.
        private const int NicoLoveFlag = 5230;
        private const int NicoFirstDonation = 1;
        private const int NicoSecondDonation = 2;
        private const int NicoFountainTalk = 3;
        private const int NicoAfterSelfiEgg = 4;
        private const int NicoCultureTalkFirst = 5;
        private const int NicoCultureTalkLast = 9;
        private const int NicoCheroIntroduction = 10;
        private const int NicoGhoshConfrontation = 11;
        private const int NicoCheroOpinion = 12;
        private const int NicoConfessionWake = 13;
        private const int NicoHouseGuard = 14;
        private const int NicoHouseTalkFirst = 15;
        private const int NicoHouseTalkSecond = 16;
        private const int NicoFinalArrival = 17;
        private const int CherrlNurseFlag = 4605; // Fp_cheriru_kangofu
        private const int CherrlLoveFlag = 5240; // Ft_cheriru_love
        private const int CherrlFirstMeeting = 0;
        private const int CherrlFriendship = 1;
        private const int CherrlAlone = 2;
        private const int CherrlMotherRequest = 3;
        private const int CherrlWalkRequest = 4;
        private const int CherrlHerbAvailable = 5;
        private const int CherrlHerbDelivered = 6;
        private const int CherrlRecovery = 7;
        private const int CherrlHospitalFollowUp = 8;
        private const int CherrlNurseChoice = 9;
        private const int CherrlNurseDebut = 10;
        private const int CherrlHospitalAbsence = 11;
        private const int CherrlFinalTalk = 12;
        private const int CherrlHomeRecovery = 13;
        private const int CherrlHomeMascot = 14;
        private const int HushClinicIntroduction = 0;
        private const int HushClinicDonation = 1;
        private const int HushClinicPlanReady = 2;
        // Dr. Hal starts the Water Medal / library branch recorded in the
        // original town-event table (K3, K5, K7, K9 and K11).
        private const int HalTowerQuestion = 0;
        private const int HalPoolRequest = 1;
        private const int HalWaterMedalSearch = 2;
        private const int HalPoolRestored = 3;
        private const int HalResearchTalk = 4;
        private const int HalLibraryProposal = 5;
        private const int HalLibraryRequested = 6;
        // Ftt_fkoya_isaku_scene00_first / _ok in the retail town-event table.
        private const int IsaacQuestFloor = 5;
        private const int IsaacMetFlag = 0x145E;
        private const int IsaacAcceptedFlag = 0x145F;
        private const string CherrlRouteVersionKey = StoryPrefix + "cherrl.routeVersion";
        private const string CherrlPortraitPrefix = "Dialogue/CherrlRetail_variant";
        private const string CherrlFriendshipAskedKey = StoryPrefix + "cherrl.friendshipAsked";
        private const string CherrlWindowMeetingKey = StoryPrefix + "cherrl.windowMeeting";
        private const string CherrlInvitedInsideKey = StoryPrefix + "cherrl.invitedInside";
        private const string CherrlOutdoorWalkKey = StoryPrefix + "cherrl.outdoorWalk";
        private const string CherrlAnonymousHerbKey = StoryPrefix + "cherrl.anonymous";
        private const string CherrlHouseConversationKey = StoryPrefix + "cherrl.houseConversation";
        private const string CherrlMascotReceivedKey = StoryPrefix + "cherrl.mascotReceived";
        private const string HushClinicUpgradeFollowUpKey = StoryPrefix + "hush.clinicUpgradeFollowUp";
        private const string HushHerbFollowUpKey = StoryPrefix + "hush.herbFollowUp";
        private const string VivianCasinoVisitKey = StoryPrefix + "vivian.casinoVisit";
        private const string VivianCasinoGreetingKey = StoryPrefix + "vivian.casinoGreeting";
        private const string VivianCasinoLoanKey = StoryPrefix + "vivian.casinoLoan";
        private const string VivianTheaterDreamKey = StoryPrefix + "vivian.theaterDream";
        private const string VivianRoseSceneKey = StoryPrefix + "vivian.roses";
        private const string VivianPoolDateKey = StoryPrefix + "vivian.poolDate";
        private const string VivianBarEpilogueKey = StoryPrefix + "vivian.barEpilogue";
        private static readonly int[][] CherrlPortraitFrameDurations =
        {
            new[] { 96, 4, 8, 2 }, new[] { 96, 4, 8, 2 }, new[] { 96, 4, 8, 2 },
            new[] { 2 }, new[] { 2 }, new[] { 64, 64 }, new[] { 96, 4, 8, 2 },
            new[] { 96, 4, 8, 2 }, new[] { 96, 2, 4, 8, 2, 4 }
        };
        // Miya's final portrait is the only one in her extracted set with
        // multiple cels.  These timings match the normal town portrait blink.
        private static readonly int[] MiaPortraitBlinkFrames = { 96, 6, 12, 2 };
        private static readonly int[] RedesignedPortraitBlinkFrames = { 96, 4, 8, 2 };
        private static readonly int[] RedesignedShortPortraitBlinkFrames = { 96, 4, 8 };
        // Vivian's extracted expressions use the retail portrait blink cadence.
        // Variants 0 and 5 are still illustrations; the others contain blink cels.
        private static readonly int[][] VivianPortraitFrameDurations =
        {
            new[] { 2 }, new[] { 96, 4, 8, 2 }, new[] { 128, 16, 4, 4 },
            new[] { 96, 4, 8, 2 }, new[] { 96, 4, 64, 4 }, new[] { 2 }
        };
        private GameObject _miaGlassesObject;
        private bool _vivianFonScoutPlaying;
        private bool _vivianRoseScenePlaying;

        [SerializeField] private GameObject[] _storyResidents;
        private NPCController _storySpeaker;
        private (string Label, Action Apply)[] _storyChoices;
        private int _storyChoice;
        private Vector2 _storyScroll;
        private const int VisibleStoryChoices = 7;
        private bool _storyFocusChoice;
        private GUIStyle _storyChoiceStyle;
        private string _storyPortraitPath;
        private float _storyPortraitStarted;
        private int[] _storyPortraitFrameDurations;

        private static int StoryDay => TownSaveVariables.GetInt(StoryPrefix + "day");
        private static int StoryStage(string name) => TownSaveVariables.GetInt(StoryPrefix + name + ".stage");
        private static bool StoryNewDay(string name) => StoryDay > TownSaveVariables.GetInt(StoryPrefix + name + ".day", -1);
        private static bool StoryBuilding(string name) => TownSaveVariables.GetBool(ConstructionKey + name);
        private string StoryRoom => _interior ? _interior.interiorId : string.Empty;
        private static bool PoolRestored => TownRetailScriptFlags.CreatePersistent().IsFlagSet(PoolQuestCompleteFlag) ||
            TownRetailScriptFlags.CreatePersistent().IsFlagSet(PoolOpenFlag);

        private void AdvanceTownStory(string name, int stage)
        {
            TownSaveVariables.SetInt(StoryPrefix + name + ".stage", stage);
            TownSaveVariables.SetInt(StoryPrefix + name + ".day", StoryDay);
            PersistTownProgress();
        }

        private const string OkamiReimaginedPortrait = "Dialogue/Aunt_variant1_frame0";

        private bool StoryTalk(NPCController npc, string en, Action next = null)
        {
            return StoryTalk(npc, en, null, next);
        }

        private bool TownDialogueSequence(NPCController npc, string portrait, Action done,
            params string[] lines)
        {
            bool ShowPage(int page) => StoryTalk(npc, lines[page], portrait,
                page + 1 < lines.Length ? () => ShowPage(page + 1) : done);
            return ShowPage(0);
        }

        private void GhoshSequence(NPCController npc, Action done,
            params string[] lines)
        {
            void ShowLine(int index)
            {
                if (index >= lines.Length)
                {
                    done?.Invoke();
                    return;
                }
                GhoshTalk(npc, lines[index],
                    () => ShowLine(index + 1));
            }
            ShowLine(0);
        }

        private bool StoryTalk(NPCController npc, string en, string portraitPath, Action next = null)
        {
            return StoryAsk(npc, en, portraitPath, ("Continue", next));
        }

        private bool StoryAsk(NPCController npc, string en, params (string Label, Action Apply)[] choices)
        {
            return StoryAsk(npc, en, null, choices);
        }

        private bool StoryAsk(NPCController npc, string en, string portraitPath,
            params (string Label, Action Apply)[] choices)
        {
            if (npc && AssetMode.IsReimagined)
                portraitPath = npc.npcId switch
                {
                    "bet" or "arcade_bet" or "race_bet" or "casino_gambler" or "bowling_gambler" => "Dialogue/Bet_variant0_frame0",
                    "rhodes_butler" => "Dialogue/Butler_variant0_frame0",
                    "roost" => "Dialogue/Roost_variant0_frame0",
                    "hush" => "Dialogue/drhush_variant0_frame0",
                    "okami" when portraitPath == null => OkamiReimaginedPortrait,
                    _ => portraitPath
                };
            _storySpeaker = npc;
            _storyChoices = choices;
            _storyChoice = 0;
            _storyScroll = Vector2.zero;
            _storyFocusChoice = false;
            _storyPortraitPath = portraitPath;
            _storyPortraitStarted = Time.unscaledTime;
            _storyPortraitFrameDurations = StoryPortraitFrameDurationsFor(portraitPath);
            var stats = npc.GetComponent<CharacterStats>();
            ShowTownDialogue(stats ? stats.displayName : npc.npcId, en, stats ? stats.portraitTexture : null);
            _message = _dialogueLine;
            return true;
        }

        // Story portraits are polled every repaint so the first streaming request
        // may complete after a dialogue is already visible.
        private Texture2D StoryDialoguePortrait()
        {
            if (!_storySpeaker || string.IsNullOrEmpty(_storyPortraitPath)) return null;
            if (TryKewnePortraitVariant(_storyPortraitPath, out _))
                return KewneDialoguePortrait(_storyPortraitPath, _storyPortraitStarted);
            if (_storyPortraitPath == FonPortrait) return FonDialoguePortrait(_storyPortraitStarted);
            if (_storyPortraitPath == WeedyBookOfferPortrait) return WeedyBookDialoguePortrait();
            if (_storyPortraitPath == JordaPortrait) return JordaDialoguePortrait(_storyPortraitStarted);
            if (_storyPortraitPath is GhoshIrritatedPortrait or GhoshSwimsuitPortrait)
                return GhoshDialoguePortrait(_storyPortraitPath, _storyPortraitStarted);
            int elapsedFrames = Mathf.FloorToInt((Time.unscaledTime - _storyPortraitStarted) * 60f);
            return StreamPortraitFrame(_storyPortraitPath, StoryPortraitFrame(_storyPortraitFrameDurations, elapsedFrames));
        }

        private static int StoryPortraitFrame(int[] durations, int elapsedFrames)
        {
            if (durations == null || durations.Length == 0) return 0;
            int total = 0;
            for (int i = 0; i < durations.Length; i++) total += durations[i];
            if (total <= 0) return 0;
            int frameTime = Mathf.Max(0, elapsedFrames) % total;
            for (int i = 0; i < durations.Length; i++)
            {
                frameTime -= durations[i];
                if (frameTime < 0) return i;
            }
            return 0;
        }

        private static int[] StoryPortraitFrameDurationsFor(string portraitPath)
        {
            if (AssetMode.IsReimagined)
            {
                switch (portraitPath)
                {
                    case CherrlPortraitPrefix + "8_frame0":
                    case FurPortraitPrefix + "1_frame0":
                    case FurPortraitPrefix + "2_frame0":
                    case VivianPortraitPrefix + "0_frame0":
                    case VivianPortraitPrefix + "5_frame0":
                    case "Dialogue/Vivian_variant1_frame0":
                        return RedesignedPortraitBlinkFrames;
                    case PattyPortraitPrefix + "4_frame0":
                    case WreathPortrait:
                    case "Dialogue/Vivian_variant0_frame0":
                    case VivianPortraitPrefix + "2_frame0":
                    case VivianPortraitPrefix + "4_frame0":
                        return RedesignedShortPortraitBlinkFrames;
                }
            }
            return PattyPortraitFrameDurationsFor(portraitPath) ?? CherrlPortraitFrameDurationsFor(portraitPath) ??
                MiaPortraitFrameDurationsFor(portraitPath) ?? VivianPortraitFrameDurationsFor(portraitPath) ??
                FurPortraitFrameDurationsFor(portraitPath) ?? SelfiPortraitFrameDurationsFor(portraitPath) ??
                NicoPortraitFrameDurationsFor(portraitPath);
        }

        private const string MiaPortraitPrefix = "Dialogue/MiyaRetail_variant";

        private static string MiaPortrait(int expression) => $"{MiaPortraitPrefix}{expression}_frame0";

        private static int[] MiaPortraitFrameDurationsFor(string portraitPath) =>
            portraitPath == PoolMiaPortrait
                ? MiaPortraitBlinkFrames : null;

        private const string VivianPortraitPrefix = "Dialogue/VivianRetail_variant";

        private static int[] VivianPortraitFrameDurationsFor(string portraitPath)
        {
            const string prefix = VivianPortraitPrefix;
            if (string.IsNullOrEmpty(portraitPath) || !portraitPath.StartsWith(prefix, System.StringComparison.Ordinal) ||
                portraitPath.Length <= prefix.Length) return null;
            int variant = portraitPath[prefix.Length] - '0';
            return variant >= 0 && variant < VivianPortraitFrameDurations.Length
                ? VivianPortraitFrameDurations[variant] : null;
        }

        private bool MiaTalk(NPCController npc, int expression, string en, System.Action next = null) =>
            StoryTalk(npc, en, MiaPortrait(expression), next);

        private bool MiaAsk(NPCController npc, int expression, string en,
            params (string Label, System.Action Apply)[] choices) =>
            StoryAsk(npc, en, MiaPortrait(expression), choices);

        private static string VivianPortrait(int expression)
        {
            // Existing accepted HD art uses these filenames. Retail face3 shares
            // the hands-to-cheeks illustration with HD face2; Classic keeps face3.
            if (AssetMode.IsReimagined)
            {
                if (expression is 0 or 1) return $"Dialogue/Vivian_variant{expression}_frame0";
                if (expression == 3) expression = 2;
            }
            return $"{VivianPortraitPrefix}{expression}_frame0";
        }

        private bool VivianTalk(NPCController npc, int expression, string en, Action next = null) =>
            StoryTalk(npc, en, VivianPortrait(expression), next);

        private bool VivianAsk(NPCController npc, int expression, string en,
            params (string Label, Action Apply)[] choices) =>
            StoryAsk(npc, en, VivianPortrait(expression), choices);

        // Vivian's event data uses individual message pages between choices.
        // Do not combine these pages: the retail portraits and input cadence
        // change on each acknowledgement.
        private void VivianSequence(NPCController vivian, int expression, Action done,
            params string[] lines)
        {
            void ShowLine(int index)
            {
                if (index >= lines.Length)
                {
                    done?.Invoke();
                    return;
                }
                VivianTalk(vivian, expression, lines[index],
                    () => ShowLine(index + 1));
            }
            ShowLine(0);
        }

        private bool NicoTalk(NPCController npc, int expression, string en, Action next = null) =>
            StoryTalk(npc, en, NicoPortrait(expression), next);

        private bool NicoAsk(NPCController npc, int expression, string en,
            params (string Label, Action Apply)[] choices) =>
            StoryAsk(npc, en, NicoPortrait(expression), choices);

        private void CloseStoryPrompt(bool finishWakeUpVisit = true)
        {
            _shielaChargeOpen = false;
            bool closingChangingRoom = _storySpeaker && _storySpeaker == _poolChangingRoomSpeaker;
            _storySpeaker = null;
            _storyChoices = null;
            _storyPortraitPath = null;
            _storyPortraitFrameDurations = null;
            _message = string.Empty;
            if (closingChangingRoom) ReleasePoolChangingRoomInput();
            if (finishWakeUpVisit)
            {
                EndRestaurantGhoshMusic();
                FinishRestaurantMeal();
                _vivianFonScoutPlaying = false;
                _vivianRoseScenePlaying = false;
                _furGhoshScenePlaying = false;
                _furMusicBoxScenePlaying = false;
                ClearSelfiEggGuest();
                DismissNicoFountainGhosh();
                FinishWakeUpVisit();
            }
        }

        private void PickStoryChoice(int index)
        {
            if (_storyChoices == null || index < 0 || index >= _storyChoices.Length) return;
            var apply = _storyChoices[index].Apply;
            CloseStoryPrompt(finishWakeUpVisit: false);
            PlayRetailSound(RetailSfx.Confirm);
            apply?.Invoke();
            if (!_storySpeaker) FinishRestaurantMeal();
            if (!_storySpeaker) FinishWakeUpVisit();
        }

        private bool HandleTownStory()
        {
            if (!_storySpeaker || _storyChoices == null) return false;
            if (_cancel?.WasPressedThisFrame() == true) { CloseStoryPrompt(); return true; }
            if (Keyboard.current != null)
            {
                int step = (MenuDirectionPressed(2) ? 1 : 0) - (MenuDirectionPressed(1) ? 1 : 0);
                _storyChoice = (_storyChoice + step + _storyChoices.Length) % _storyChoices.Length;
                if (step != 0)
                {
                    _storyFocusChoice = true;
                    PlayRetailSound(RetailSfx.Cursor);
                }
            }
            if (_interact?.WasPressedThisFrame() == true) PickStoryChoice(_storyChoice);
            return true;
        }

        private float MeasureStoryChoices(float width)
        {
            float height = 0f;
            foreach (var choice in _storyChoices) height += StoryChoiceRowHeight(choice.Label, width);
            return height;
        }

        private float StoryChoiceRowHeight(string label, float width)
        {
            _storyChoiceStyle ??= new GUIStyle(_dialogueTextStyle) { alignment = TextAnchor.MiddleLeft };
            return Mathf.Max(DialogueChoiceRowHeight, CachedTextHeight(_storyChoiceStyle, label, width - 10f) + 6f);
        }

        private void DrawStoryChoices(Rect viewport)
        {
            float contentHeight = MeasureStoryChoices(viewport.width);
            bool scroll = contentHeight > viewport.height;
            float rowWidth = scroll ? viewport.width - (HudScrollbarWidth + 6f) : viewport.width;
            if (scroll) contentHeight = MeasureStoryChoices(rowWidth);
            if (_storyFocusChoice)
            {
                float top = 0f;
                for (int i = 0; i < _storyChoice; i++)
                    top += StoryChoiceRowHeight(_storyChoices[i].Label, rowWidth);
                float bottom = top + StoryChoiceRowHeight(_storyChoices[_storyChoice].Label, rowWidth);
                _storyScroll.y = Mathf.Clamp(_storyScroll.y, Mathf.Max(0f, bottom - viewport.height), top);
                _storyFocusChoice = false;
            }
            _storyScroll.y = Mathf.Clamp(_storyScroll.y, 0f, Mathf.Max(0f, contentHeight - viewport.height));
            // Rows are drawn in place (HudForm.cs) instead of inside a GUI scroll view / clip group,
            // which kept the choice labels on the stretched, blurry path. Rows that are not entirely
            // inside the viewport are skipped (the focused one is always scrolled into view above).
            BeginHudForm(viewport, _storyScroll.y, scroll ? contentHeight : 0f);
            int picked = -1;
            for (int i = 0; i < _storyChoices.Length; i++)
            {
                string label = _storyChoices[i].Label;
                if (!HudFormRow(StoryChoiceRowHeight(label, rowWidth), out var row, gap: 0f)) continue;
                row.height -= 2f;
                if (DrawInventoryButton(row, label, i == _storyChoice, _storyChoiceStyle)) picked = i;
            }
            _storyScroll.y = EndHudForm(out _);
            if (picked >= 0) PickStoryChoice(picked);
        }

        private bool TryTownStory(NPCController npc)
        {
            if (TryConstructionStory(npc) || PoolService(npc)) return true;
            return npc.npcId switch
            {
                "center_nada" or "center_hear" or "center_jacof" or "center_pop" or
                    "center_uncle" or "center_aunt" or "center_aunt_2" => FountainResidentTalk(npc),
                "nico" or "nico_dad" or "chero" or "nico_fountain" or "nico_ghosh" or "nico_door_ghosh" or
                    "nico_library" or "nico_theater" => NicoStory(npc),
                "wreath" when HouseIndex >= 0 => WreathStory(npc),
                "weedy" when HouseIndex >= 0 => WeedyStory(npc),
                "ghosh" when StoryRoom == RhodesHouse => GhoshHouseTalk(npc),
                "patty_ghosh" when StoryRoom == RestaurantRoom => RestaurantGhoshRepeat(npc),
                // TOWN.BIN 0x6A3320: he stays in the bar after Vivian's dance and repeats his reaction.
                "vivian_bar_ghosh" when StoryRoom == BarRoom =>
                    GhoshTalk(npc, "This is great..."),
                "isaac" => IsaacStory(npc),
                "cherrl" or "hush" => CherrlStory(npc),
                "nadia" when StoryRoom == CherrlHouse => NadiaStory(npc),
                "vivian" or "okami" => VivianStory(npc),
                "patty" => PattyStory(npc),
                "mia" => MiaStory(npc),
                "hal" => HalStory(npc),
                "selfi" => SelfiTownStory(npc),
                "fur" when InGeneralStore => FurStory(npc),
                "shiela" when StoryRoom == FortuneHouseInterior => ShielaConsultation(npc),
                _ => false
            };
        }

        private const string HalPortrait = "Dialogue/Grandpa_variant0_frame0";

        private bool HalTalk(NPCController npc, string en, System.Action next = null) =>
            StoryTalk(npc, en, HalPortrait, next);

        private bool HalAsk(NPCController npc, string en,
            params (string Label, System.Action Apply)[] choices) =>
            StoryAsk(npc, en, HalPortrait, choices);

        // This branch deliberately lives in Dr. Hal's house.  The temporary
        // outdoor construction giver used a generic resident and let players
        // bypass the original Water Medal sequence entirely.
        // Replaced by the original flow in TowerGameController.DrHal.cs (kept for reference, unused).
        private bool HalStoryLegacy(NPCController npc)
        {
            if (StoryRoom != DrHalHouse) return false;

            int stage = StoryStage("hal");
            bool libraryBuilt = StoryBuilding("library");
            bool libraryRequested = TownRetailScriptFlags.CreatePersistent().IsFlagSet(LibraryPlanFlag);

            if (libraryBuilt)
                return HalTalk(npc,
                    "A library at last. With these records, future tamers won't have to learn everything the hard way.",
                    () => { if (stage != StoryComplete) AdvanceTownStory("hal", StoryComplete); });

            if (libraryRequested || stage >= HalLibraryRequested)
                return HalTalk(npc,
                    "The plans are with Tonka. Eight thousand gold will give Monsbaiya the library it deserves.");

            if (stage == HalTowerQuestion)
            {
                // Older saves could already have completed the pool before Dr.
                // Hal was placed in his house.  Continue from the equivalent
                // retail point instead of making that save state impossible.
                if (PoolRestored)
                    return HalTalk(npc,
                        "You restored the pool without my help. Excellent! I have been collecting what little is known about the Tower.",
                        () => AdvanceTownStory("hal", HalPoolRestored));

                return HalAsk(npc,
                    "The Tower has swallowed too much history. Will you hear about the work I want to do?",
                    ("Ask about the Tower", () =>
                        HalTalk(npc,
                            "Start by helping Wookie at the pool. The Water Medal was stolen by a Picket said to hide on floor 25.",
                            () => AdvanceTownStory("hal", HalPoolRequest))),
                    ("Not now", null));
            }

            if (stage == HalPoolRequest)
                return HalTalk(npc,
                    "Talk to Wookie at the pool. Once he asks for the Water Medal, a blue Picket will be waiting on floor 25.");

            if (stage == HalWaterMedalSearch)
                return HalTalk(npc,
                    "The Water Medal belongs to Wookie. Recover it from the Picket on floor 25, then return it to the pool.");

            if (stage == HalPoolRestored)
                return HalTalk(npc,
                    "The pool is open again. That is proof that Monsbaiya can change when people work together.",
                    () => AdvanceTownStory("hal", HalResearchTalk));

            if (stage == HalResearchTalk)
            {
                if (!StoryNewDay("hal"))
                    return HalTalk(npc, "Come back tomorrow. I need time to put my notes in order.");
                return HalTalk(npc,
                    "Every visit to the Tower reveals another fragment, but I have nowhere safe to keep the records.",
                    () => AdvanceTownStory("hal", HalLibraryProposal));
            }

            if (stage == HalLibraryProposal)
            {
                if (!StoryNewDay("hal"))
                    return HalTalk(npc, "A library could make this knowledge useful to everyone. Please think about it.");
                return HalAsk(npc,
                    "Will you build a library for Monsbaiya? With it, we can preserve what the Tower teaches us.",
                    ("I'll build it for you.", () =>
                    {
                        UnlockConstructionPlan(LibraryPlanFlag);
                        AdvanceTownStory("hal", HalLibraryRequested);
                    }),
                    ("I need more time", null));
            }

            return HalTalk(npc, "The Tower still has many secrets. A library will help us understand them.");
        }

        private int FindStoryItem(byte kind, byte id)
        {
            var items = _townInventory.DungeonItems;
            for (int i = 0; i < items.Count; i++)
                if (items[i].Kind == kind && items[i].Subtype == id) return i;
            return -1;
        }

        private bool IsaacStory(NPCController npc)
        {
            var flags = TownRetailScriptFlags.CreatePersistent();
            if (flags.IsFlagSet(WindmillQuestCompleteFlag))
                return StoryTalk(npc,
                    "The windmills are working thanks to you. If it's not too much to ask, could you also help Roost? He helps provide food for all of Monsbaya.",
                    () => StoryTalk(npc,
                        "He is not a run-of-the-mill farmer, he is out standing in his field."));
            if (!flags.IsFlagSet(IsaacAcceptedFlag) &&
                TownSaveVariables.GetInt(TownReputation.HighestFloorKey) < IsaacQuestFloor)
                return StoryTalk(npc, "I look after the windmills here.");

            if (!flags.IsFlagSet(IsaacAcceptedFlag))
            {
                flags.SetBit(IsaacMetFlag);
                PersistTownProgress();
                return StoryTalk(npc, "The magic pot produces Guru's oil on its own.", () =>
                    StoryAsk(npc, "I heard there was another pot on the 15th floor of the Tower. Could you get it for me?",
                        ("I'll go and get it for you.", () =>
                        {
                            flags.SetBit(IsaacAcceptedFlag);
                            AdvanceTownStory("windmills", 1);
                            StoryTalk(npc, "Thanks. Look for it on the 15th floor.");
                        }),
                        ("Maybe later", null)));
            }

            if (FindStoryItem(QuestItemKind, GurusOilPotId) < 0)
                return StoryTalk(npc, "I heard there was another pot on the 15th floor of the Tower. Could you get it for me?");

            return StoryAsk(npc, "Is that Guru's oil pot? May I have it?",
                ("Give him the pot", () =>
                {
                    int pot = FindStoryItem(QuestItemKind, GurusOilPotId);
                    if (pot < 0 || !_townInventory.ConsumeDungeonItem(pot, QuestItemKind)) return;
                    flags.SetBit(WindmillQuestCompleteFlag);
                    AdvanceTownStory("windmills", StoryComplete);
                    StoryTalk(npc, "Thank you! Now I can get the windmills running again.");
                }),
                ("Keep it for now", null));
        }

        private NPCController FindStoryActor(string id) =>
            _townPeople.Find(candidate => candidate && candidate.npcId == id);

        private IEnumerator PlayStoryWalk(NPCController actor, Vector3 target, float duration)
        {
            if (!actor) yield break;
            bool enabled = actor.enabled;
            actor.enabled = false;
            var view = actor.GetComponent<ActorLocomotionView>();
            Vector3 start = actor.transform.position;
            Vector3 direction = target - start;
            direction.y = 0f;
            float elapsed = 0f;
            while (actor && elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                actor.transform.position = Vector3.Lerp(start, target, Mathf.Clamp01(elapsed / duration));
                view?.Present(direction, elapsed * 4f, true);
                yield return null;
            }
            if (actor)
            {
                actor.transform.position = target;
                view?.Present(direction, 0f, false);
                actor.enabled = enabled;
            }
        }

        private void CompleteNicoStory()
        {
            TownRetailScriptFlags.CreatePersistent().SetBit(NicoLoveFlag);
            AdvanceTownStory("nico", StoryComplete);
        }

        private static int[] CherrlPortraitFrameDurationsFor(string portraitPath)
        {
            const string prefix = CherrlPortraitPrefix;
            if (string.IsNullOrEmpty(portraitPath) || !portraitPath.StartsWith(prefix, StringComparison.Ordinal) ||
                portraitPath.Length <= prefix.Length) return null;
            int variant = portraitPath[prefix.Length] - '0';
            return variant >= 0 && variant < CherrlPortraitFrameDurations.Length ? CherrlPortraitFrameDurations[variant] : null;
        }

        private static string CherrlPortrait(int expression) => $"{CherrlPortraitPrefix}{expression}_frame0";

        private bool CherrlTalk(NPCController npc, int expression, string en, Action next = null) =>
            StoryTalk(npc, en, CherrlPortrait(expression), next);

        private bool CherrlAsk(NPCController npc, int expression, string en,
            params (string Label, Action Apply)[] choices) =>
            StoryAsk(npc, en, CherrlPortrait(expression), choices);

        // The retail event script presents Cherrl's speeches as several short
        // pages. Keeping that cadence also retains each portrait change.
        private readonly struct CherrlStoryLine
        {
            internal readonly int Expression;
            internal readonly string English;

            internal CherrlStoryLine(int expression, string english)
            {
                Expression = expression;
                English = english;
            }
        }

        private readonly struct TownStoryLine
        {
            internal readonly string English;

            internal TownStoryLine(string english)
            {
                English = english;
            }
        }

        private bool CherrlTalkSequence(NPCController npc, Action next, params CherrlStoryLine[] lines)
        {
            if (lines == null || lines.Length == 0)
            {
                next?.Invoke();
                return true;
            }

            return CherrlTalkSequenceAt(npc, lines, 0, next);
        }

        private bool CherrlTalkSequenceAt(NPCController npc, CherrlStoryLine[] lines, int index, Action next)
        {
            CherrlStoryLine line = lines[index];
            Action continueSequence = index + 1 < lines.Length
                ? () => CherrlTalkSequenceAt(npc, lines, index + 1, next)
                : next;
            return CherrlTalk(npc, line.Expression, line.English, continueSequence);
        }

        private bool TownTalkSequence(NPCController npc, Action next, params TownStoryLine[] lines)
        {
            if (lines == null || lines.Length == 0)
            {
                next?.Invoke();
                return true;
            }

            return TownTalkSequenceAt(npc, lines, 0, next);
        }

        private bool TownTalkSequenceAt(NPCController npc, TownStoryLine[] lines, int index, Action next)
        {
            TownStoryLine line = lines[index];
            Action continueSequence = index + 1 < lines.Length
                ? () => TownTalkSequenceAt(npc, lines, index + 1, next)
                : next;
            return StoryTalk(npc, line.English, continueSequence);
        }

        // Hush opens the route from the original small clinic.  The plan flag is
        // consumed by the existing carpenter list, where the 4,000 G payment and
        // hospital construction are already authoritative.
        private bool HushClinicStory(NPCController hush)
        {
            if (StoryRoom != HushClinic || StoryBuilding("hospital")) return false;
            int stage = StoryStage("hush");
            if (stage == HushClinicIntroduction)
                return TownTalkSequence(hush, () => StoryAsk(hush,
                    "Look here. Don't you think this still remains a great looking clinic?",
                    ("What's so great about it?", () =>
                        HushClinicFirstAnswer(hush, false)),
                    ("Well... y-yes I guess...", () =>
                        HushClinicFirstAnswer(hush, true))),
                    new TownStoryLine("{name}, how are you doing? I haven't seen you in a while."),
                    new TownStoryLine("In your case, germs and illnesses would want to run away from you, so you probably have little concern for a clinic."));
            if (stage == HushClinicDonation && StoryNewDay("hush"))
                return TownTalkSequence(hush, () => StoryAsk(hush,
                    "{name}. Let me guess. Seeing that this clinic doesn't have sufficient equipment, you've come to make a donation towards building a hospital.",
                    ("Yes, let me make a donation.", () =>
                        ConfirmHushClinicDonation(hush)),
                    ("Not yet", null)),
                    new TownStoryLine("But there was a time when I could not save a patient because I didn't have the equipment."),
                    new TownStoryLine("I should have been able to help..."),
                    new TownStoryLine("By the way... Wreath tells me you're going to the tower."));
            if (stage == HushClinicPlanReady)
                return StoryTalk(hush, "I'm not that great a doctor, but a kind doctor who cares for the well being of the people of this city. He, he, he.");
            return false;
        }

        private void HushClinicFirstAnswer(NPCController hush, bool agrees)
        {
            StoryTalk(hush,
                agrees ? "He, he, he. Don't worry, you can tell me how you feel." : "He, he, he. I guess you're right.",
                () => AdvanceTownStory("hush", HushClinicDonation));
        }

        private void ConfirmHushClinicDonation(NPCController hush)
        {
            TownTalkSequence(hush, () => StoryAsk(hush, "But Daddy Tonka the carpenter says it takes 4,000 G to build.",
                ("Money is not a factor.", () => HushDonationLegalQuestion(hush)),
                ("I haven't enough money.", () => StoryTalk(hush,
                    "...that's what I thought. You surprised me for a moment there."))),
                new TownStoryLine("He, he, he. I'm just kidding. Well partly..."),
                new TownStoryLine("So that means... What!? You're making a donation?"));
        }

        private void HushDonationLegalQuestion(NPCController hush)
        {
            StoryAsk(hush, "Wow! Is the money legal!?",
                ("How could you say that!", () => ConfirmHushDonationOrigin(hush)),
                ("I'm a tamer, remember?", () => ConfirmHushDonationOrigin(hush)));
        }

        private void ConfirmHushDonationOrigin(NPCController hush)
        {
            TownTalkSequence(hush, () =>
            {
                UnlockConstructionPlan(HushClinicTalkFlag);
                AdvanceTownStory("hush", HushClinicPlanReady);
            },
                new TownStoryLine("I know, I know. You earned it at the tower, right?"),
                new TownStoryLine("You were a rowdy kid that loved to tease people, but I knew that someday you would become a great man."),
                new TownStoryLine("He, he, he."));
        }

        private bool CherrlStory(NPCController npc)
        {
            const string route = "cherrl";
            int stage = StoryStage(route);
            bool doctor = npc.npcId == "hush";
            bool cherrl = npc.npcId == "cherrl";
            if (doctor && !StoryBuilding("hospital")) return false;

            // The remodeled hospital has its own first-visit follow-up. Keep it
            // independent from Hush's herb advice so both conversations can play.
            if (doctor && StoryRoom == CherrlHospital &&
                !TownSaveVariables.GetBool(HushClinicUpgradeFollowUpKey))
                return StoryTalk(npc,
                    "Thanks to you, this clinic finally has the equipment it needs. Now I can properly care for the people of Monsbaya.",
                    () =>
                    {
                        TownSaveVariables.SetBool(HushClinicUpgradeFollowUpKey, true);
                        PersistTownProgress();
                    });

            // Preserve a save that was already partway through the earlier,
            // abbreviated route: the old stage 4 was reached on herb delivery.
            if (!TownSaveVariables.GetBool(CherrlRouteVersionKey))
            {
                if (TownSaveVariables.GetBool(CherrlHealingQuestCompleted) && stage <= CherrlWalkRequest)
                {
                    AdvanceTownStory(route, CherrlHerbDelivered);
                    stage = CherrlHerbDelivered;
                }
                TownSaveVariables.SetBool(CherrlRouteVersionKey, true);
                PersistTownProgress();
            }

            if (doctor && TownSaveVariables.GetBool("town.hush_bought_herb") &&
                !TownSaveVariables.GetBool(HushHerbFollowUpKey))
                return StoryTalk(npc, "Keep a medicinal herb with you in the Tower. Use it before your injuries get too serious.", () =>
                    {
                        TownSaveVariables.SetBool(HushHerbFollowUpKey, true);
                        PersistTownProgress();
                    });

            if (stage == CherrlHerbAvailable && !TownSaveVariables.GetBool(CherrlWalkCompletedKey) &&
                !TownSaveVariables.GetBool(CherrlHealingQuestCompleted))
            { AdvanceTownStory(route,CherrlWalkRequest); stage=CherrlWalkRequest; }

            if (doctor && stage == CherrlWalkRequest && StoryRoom == CherrlHospital && TownSaveVariables.GetBool(CherrlWalkCompletedKey))
                return CherrlWalkAssessment(npc);

            if (doctor && StoryRoom == CherrlHospital &&
                stage == CherrlHospitalAbsence && StoryNewDay(route))
                return CherrlHospitalAbsenceVisit(npc);

            if (stage == CherrlNurseDebut && StoryRoom == CherrlHospital)
            {
                var nurse = cherrl ? npc : FindStoryActor("cherrl");
                var hush = doctor ? npc : FindStoryActor("hush");
                if (nurse && hush) return CherrlNurseDebutConversation(nurse, hush);
            }

            if (doctor && stage == CherrlHerbAvailable && StoryRoom == CherrlHospital)
            {
                int herb = FindCherrlHealingHerb();
                if (herb >= 0)
                    return TownTalkSequence(npc, () => StoryAsk(npc,
                        "I'll make sure to tell Cherrl to thank you.",
                        ("Don't tell her anything.", () => DeliverCherrlHerbWithReply(npc, herb, true)),
                        ("Yes. Go ahead!", () => DeliverCherrlHerbWithReply(npc, herb, false))),
                        new TownStoryLine("As long as we've got this, Cherrl will be cured."),
                        new TownStoryLine("I'll keep her in the hospital for a little while for full recovery."),
                        new TownStoryLine("{name}, you're actually a pretty tough guy, aren't you?"),
                        new TownStoryLine("I'm sure Cherrl will be more than thankful. You put yourself in danger to get the Healing Herb and bring it here."),
                        new TownStoryLine("Any girl would fall for you if you showed such courage to save her."));
                return TownTalkSequence(npc, null,
                    new TownStoryLine("Oh, that girl... Her immune system has been weak since birth."),
                    new TownStoryLine("I've done everything I could, and as a result, her condition has stabilized."),
                    new TownStoryLine("However, she won't be able to leave her bed for the rest of her life."),
                    new TownStoryLine("If we only could get our hands on the Healing Herb, we could completely heal Cherrl."));
            }

            if (!cherrl) return false;
            if (stage == CherrlFirstMeeting && StoryRoom.Length == 0)
                return CherrlFirstMeetingAtWindow(npc);
            if (stage == CherrlFirstMeeting && StoryRoom == CherrlHouse)
            {
                CherrlFirstMeetingInside(npc);
                return true;
            }
            if (stage == CherrlFriendship && StoryRoom == CherrlHouse && StoryNewDay(route))
                return CherrlFriendshipQuestion(npc);
            if (stage == CherrlAlone && StoryRoom == CherrlHouse && StoryNewDay(route))
                return CherrlAloneConversation(npc);
            if (stage == CherrlMotherRequest && StoryRoom == CherrlHouse && StoryNewDay(route))
                return CherrlMotherVisit(npc);
            if (stage == CherrlWalkRequest && StoryRoom == CherrlHouse && StoryBuilding("hospital"))
                return CherrlWalkInvitation(npc);
            if (stage == CherrlHerbAvailable && StoryRoom == CherrlHouse &&
                TownSaveVariables.GetBool(CherrlWalkCompletedKey) && !TownSaveVariables.GetBool(CherrlWalkApologyKey))
                return CherrlWalkApology(npc);
            if (stage == CherrlHerbAvailable && StoryRoom == CherrlHouse)
                return CherrlTalkSequence(npc, () => CherrlRestConversation(npc, null),
                    new CherrlStoryLine(0, "Thank you."),
                    new CherrlStoryLine(0, "You're always here to see me.\nOf the whole day, I'm happiest when I see you, {name}."),
                    new CherrlStoryLine(0, "I also feel better when you're here."));
            if (stage == CherrlHerbDelivered && StoryRoom == CherrlHospital && StoryNewDay(route))
                return CherrlTalkSequence(npc, () => CherrlAsk(npc, 0,
                    "If you have time, come again.",
                    ("I'll come again.", () => CherrlTalk(npc, 0, "Good.", () => AdvanceTownStory(route, CherrlRecovery))),
                    ("I can't promise that.", () => CherrlTalk(npc, 0, "Oh...", () => AdvanceTownStory(route, CherrlRecovery)))),
                    new CherrlStoryLine(0, "{name}! Did you come to see me?"),
                    new CherrlStoryLine(0, "Listen, the doctor says my illness can be cured."),
                    new CherrlStoryLine(0, "If I stay here in the hospital for a while, and practice daily to move my body, I can soon run around again, just like you {name}."),
                    new CherrlStoryLine(0, "I'll do my best."));
            if (stage == CherrlRecovery && StoryRoom == CherrlHospital && StoryNewDay(route))
                return CherrlRecoveryConversation(npc);
            if (stage == CherrlHospitalFollowUp && StoryRoom == CherrlHospital && StoryNewDay(route))
                return CherrlTalkSequence(npc, () => AdvanceTownStory(route, CherrlNurseChoice),
                    new CherrlStoryLine(0, "{name}!\nDid you come to see me?\nI'm so glad!"),
                    new CherrlStoryLine(0, "I'll do my best.\nSo come again."));
            if (stage == CherrlNurseChoice && StoryRoom == CherrlHouse && StoryNewDay(route))
                return CherrlNurseChoiceConversation(npc);
            if (stage == CherrlFinalTalk && StoryRoom == CherrlHospital)
                return CherrlFinalConversation(npc);
            if (stage == CherrlHomeRecovery && StoryRoom == CherrlHouse && StoryNewDay(route))
                return CherrlHomeDreamConversation(npc);
            if (stage == CherrlHomeMascot && StoryRoom == CherrlHouse && StoryNewDay(route))
                return CherrlMascotConversation(npc);
            if (stage == StoryComplete && StoryRoom == CherrlHouse)
                return CherrlCompletedHomeConversation(npc);
            if (stage == StoryComplete && StoryRoom == CherrlHospital)
                return CherrlNurseSmallTalk(npc);
            if (stage == CherrlWalkRequest && StoryRoom.Length == 0 && _cherrlWalkActive)
                return CherrlOutdoorWalk(npc);
            if (StoryRoom == CherrlHouse && stage < CherrlHerbDelivered)
                return CherrlRestConversation(npc, null);
            if (StoryRoom == CherrlHouse)
                return CherrlTalk(npc, 0, "I also feel better when you're here.");
            // TOWN.BIN 0x5A1F17: also covers the rest of the visit after the follow-up moves on to the nurse choice.
            if (StoryRoom == CherrlHospital && stage is >= CherrlHerbDelivered and <= CherrlNurseChoice)
                return CherrlTalk(npc, 0, "I'll do my best.\nSo come again.");
            return false;
        }

        private bool CherrlFirstMeetingAtWindow(NPCController cherrl)
        {
            if (BeginCherrlWindowMeeting(cherrl)) return true;
            // TOWN.BIN 0x2DB025–0x2DB45E.
            void InviteForTea() => CherrlAsk(cherrl, 0, "I would like you to have a tea in return for getting my Chappy back.",
                ("I guess I could come in.", () =>
                {
                    TownSaveVariables.SetBool(CherrlWindowMeetingKey, true);
                    TownSaveVariables.SetBool(CherrlInvitedInsideKey, true);
                    PersistTownProgress();
                    StartCoroutine(LoadInterior(CherrlHouse));
                }),
                ("I'm in hurry... Later.", () => CherrlTalk(cherrl, 0,
                    "Oh, is that right.\nCome again when it's a good time for you.", () =>
                    {
                        TownSaveVariables.SetBool(CherrlWindowMeetingKey, true);
                        PersistTownProgress();
                    })));
            if (TownSaveVariables.GetBool(CherrlWindowMeetingKey))
                return CherrlTalk(cherrl, 0, "Oh, it's you!", InviteForTea);
            return CherrlTalkSequence(cherrl, InviteForTea,
                new CherrlStoryLine(0, "Oh, Chappy!\nYou picked him up for me, didn't you?"),
                new CherrlStoryLine(0, "Someone was peeking through the window. I was so surprised that I... my Chappy... Oh, my stuffed toy.\nI threw him up."),
                new CherrlStoryLine(0, "I've been too scared to look outside since then.\nBut, I'm so glad.... he's back."),
                new CherrlStoryLine(0, "Hey, I'll get my mom to open the door for you, would you come in?"));
        }

        private void CherrlFirstMeetingInside(NPCController cherrl)
        {
            // TOWN.BIN 0x65EA09–0x65EDB0, all pages select 0.
            CherrlAsk(cherrl, 0, "Wow!\n... Um...\nUm, what's your name?",
                ($"I'm {HeroName}.", () => CherrlNameReply(cherrl)),
                ("I don't want to tell you.", () => CherrlTalk(cherrl, 0,
                    "Why?\nNo, no. I want to know!\nPlease...",
                    () => CherrlNameReply(cherrl))));
        }

        private void CherrlNameReply(NPCController cherrl)
        {
            void NadiaThanks() => NadiaAsk(cherrl, "Welcome.\nI don't know how to thank you.\nI hear you found the doll.", ("Continue", () =>
                    NadiaAsk(cherrl, "It's been years since she has been able to speak to someone around the same age as herself.\nShe has been weak ever since birth.",
                        ("Continue", () => AdvanceTownStory("cherrl", CherrlFriendship)))));
            void ThankKoh() => CherrlTalkSequence(cherrl, NadiaThanks,
                new CherrlStoryLine(0, "Oh, I haven't thanked you yet!\nThank you very much.\nI mean it, really."),
                new CherrlStoryLine(2, "Phew...\nI was so happy, I think I've exhausted myself."));

            CherrlTalkSequence(cherrl, () => CherrlAsk(cherrl, 0, "This doll is Chuppie, and I'm Cherrl.",
                    ("That's a cute name.", () => CherrlTalk(cherrl, 0,
                        "I like to be associated with the word cute.\nI like it more than beautiful, because cute has more warmth to it.", ThankKoh)),
                    ("That's a beautiful name.", () => CherrlTalk(cherrl, 0, "Really?", ThankKoh))),
                new CherrlStoryLine(0, "{name}.... It's {name}, right?\nThis is {name}, Chuppie."));
        }

        private bool CherrlFriendshipQuestion(NPCController cherrl)
        {
            // TOWN.BIN 0x65F643–0x65FB71.
            if (TownSaveVariables.GetBool(CherrlFriendshipAskedKey))
                return CherrlFriendshipReply(cherrl, "{name}, you've come to see me.\nDo you want to be my friend?");

            void AskAgain() => CherrlFriendshipReply(cherrl, "I'm sorry, I'll ask again.\nPlease be my friend.");
            void FriendshipIsFree() => CherrlTalk(cherrl, 0, "Oh!  You're right.\nFriendship is not something you buy with things.", AskAgain);
            return CherrlTalkSequence(cherrl, () => CherrlAsk(cherrl, 0,
                    "I'm probably quite boring to you, but I'll give you anything you want in this room.",
                    ("I'm already your friend.", FriendshipIsFree),
                    ("Did I give you anything?", FriendshipIsFree),
                    ("I want you.", () => CherrlTalk(cherrl, 0, "What?", AskAgain))),
                new CherrlStoryLine(0, "Oh good, {name}, you've come.\nI have a favor to ask.\nI want you to be my friend."));
        }

        private bool CherrlFriendshipReply(NPCController cherrl, string english) =>
            CherrlAsk(cherrl, 0, english,
                ("I want to be your friend too.", () => CherrlTalk(cherrl, 0,
                    "Oh great!  Shake hands?\nGiggle.\nShake, shake.",
                    () => AdvanceTownStory("cherrl", CherrlAlone))),
                ("I don't like you.", () => CherrlTalkSequence(cherrl, () =>
                    {
                        TownSaveVariables.SetBool(CherrlFriendshipAskedKey, true);
                        PersistTownProgress();
                    },
                    new CherrlStoryLine(0, "I guess you're right.\nWhat fun could it be to be friends with me, anyway?"),
                    new CherrlStoryLine(0, "It's okay... forget what I said."))));

        private bool CherrlAloneConversation(NPCController cherrl)
        {
            void Rest() => CherrlRestConversation(cherrl, () => AdvanceTownStory("cherrl", CherrlMotherRequest));
            return CherrlTalk(cherrl, 0, "{name}, you're always on the go.\nI envy you.  I'm always getting tired.", () =>
                    CherrlAsk(cherrl, 0, "I'll probably be like this for the rest of my life.",
                        ("Don't think in that way.", () => CherrlTalk(cherrl, 0,
                            "No, don't dislike me.\nI'll think about getting better.", Rest)),
                        ("You'll be fine Cherrl.", () => CherrlTalk(cherrl, 0,
                            "I hope so.", Rest))));
        }

        private bool CherrlRestConversation(NPCController cherrl, Action next)
        {
            void SayGoodbye() => CherrlTalk(cherrl, 0, "Okay.\nSee you again, {name}.", next);
            return CherrlAsk(cherrl, 2, "Phew...\nI think I'm getting tired.",
                ("Get some sleep.", SayGoodbye),
                ("All right, see you later.", SayGoodbye));
        }

        private bool NadiaAsk(NPCController cherrl, string english,
            params (string Label, Action Apply)[] choices)
        {
            StoryAsk(FindStoryActor("nadia") ?? cherrl, english, choices);
            _dialogueSpeaker = "Nadia";
            _dialoguePortrait = null;
            return true;
        }

        private bool NadiaStory(NPCController nadia)
        {
            var cherrl = FindStoryActor("cherrl");
            if (cherrl && StoryStage("cherrl") == CherrlMotherRequest && StoryNewDay("cherrl"))
                return CherrlMotherVisit(cherrl);
            // Native mother actor/speaker 0x1A (F_act_nerdia = 88).
            if (TownSaveVariables.GetBool(CherrlWalkCompletedKey) && StoryStage("cherrl") == CherrlHerbAvailable)
                return NadiaAsk(nadia, "It is not unusual for Cherrl to faint.\nDo not feel guilty about it.", ("Continue", null));
            return NadiaAsk(nadia, "If time permits,\nplease, make yourself at home.", ("Continue", null));
        }

        private bool CherrlMotherVisit(NPCController cherrl)
        {
            // TOWN.BIN 0x65FFFF–0x66048C. The mother is actor 0x1A, Nadia.
            void ContinueVisit() => NadiaAsk(cherrl, "Thank you very much.",
                ("Continue", () => CherrlMotherReflection(cherrl)));
            void AskKoh() => NadiaAsk(cherrl, "{name}, can I ask you to take care of her while I'm gone?",
                ("Sure, I don't mind.", ContinueVisit),
                ("No way. She's too selfish.", () => CherrlTalk(cherrl, 0,
                    "I won't act selfish!", () => NadiaAsk(cherrl,
                        "{name}, can I ask you to take care of her while I'm gone?",
                        ("Continue", ContinueVisit)))));
            void Explain() => NadiaAsk(cherrl,
                "Oh, {name}.  I'm sorry.\nWhenever I have to go out, she will sometimes act in this manner.\n{name} is here to see you.  I have to get going now.",
                ("Continue", AskKoh));
            void AskAboutClothes() => CherrlTalk(cherrl, 0, "Then,\nwhat if I want to get changed?", () =>
                NadiaAsk(cherrl, "You can get changed yourself.", ("Continue", Explain)));
            return CherrlTalk(cherrl, 0, "Then,  who's going to give me water to drink?", () =>
                NadiaAsk(cherrl, "It's right here when you need it.",
                    ("Continue", AskAboutClothes)));
        }

        private void CherrlMotherReflection(NPCController cherrl)
        {
            void Rest() => CherrlRestConversation(cherrl, () => AdvanceTownStory("cherrl", CherrlWalkRequest));
            CherrlTalkSequence(cherrl, () => CherrlAsk(cherrl, 0,
                "I'm all alone.\nUnless I take a selfish attitude toward my mother, sometimes I'm not even certain whether or not I'm alive.",
                ("I came through this window.", () => CherrlTalkSequence(cherrl, Rest,
                    new CherrlStoryLine(0, "Hey, that's right.\nBy throwing Chuppie out the window, I was able to meet you, {name}."),
                    new CherrlStoryLine(0, "By taking action myself to do something about the outside world, I accomplished something!"),
                    new CherrlStoryLine(0, "It's not that I could only look at the outside world, but rather I would only look at the outside world, that's what you mean, right {name}?"))),
                ("Still, no good to be selfish.", () => CherrlTalk(cherrl, 0,
                    "I know that!\nI know that, but... I can't help it.", Rest))),
                new CherrlStoryLine(0, "I know myself.\nBut I'm here sleeping in bed all day.\nAll I have is this rectangular window."),
                new CherrlStoryLine(0, "Outside this window I can see the big blue sky and all those people walking around."),
                new CherrlStoryLine(0, "All I can do is...\nwatch the scenery that appears on this window."));
        }

        private bool CherrlWalkInvitation(NPCController cherrl) =>
            CherrlTalk(cherrl, 0, "{name}, I have a favor to ask.\nI... I want to hold hands with you and walk outside.", () =>
                    CherrlAsk(cherrl, 0, "Just for a little bit out in the front.\nI'll be sure to tell you as soon as I get tired.",
                        ("Okay. Deal.", () => CherrlWalkToHospital(cherrl)),
                        ("No, I can't allow that.", () => CherrlTalk(cherrl, 0,
                            "Yeah, I guess you're right.\nJust a fragment of my imagination.\n... don't worry about it."))));

        private void DeliverCherrlHerbWithReply(NPCController hush, int herb, bool anonymous)
        {
            if (!DeliverCherrlHerb(herb, anonymous)) return;
            if (anonymous)
            {
                TownTalkSequence(hush, null,
                    new TownStoryLine("Why?... well, all right."),
                    new TownStoryLine("It might concern her to know someone went through much risk to help her."),
                    new TownStoryLine("Furthermore, if she feels her illness was healed with the help of others rather than from within, she may continue to feel like a patient."),
                    new TownStoryLine("Okay, leave it to me. I'll admit her to the hospital right away."));
            }
            else
            {
                TownTalkSequence(hush, null,
                    new TownStoryLine("Well, you saved her life. {name} has truly matured."),
                    new TownStoryLine("Okay, leave it to me. I'll admit her to the hospital right away."));
            }
        }

        private bool CherrlRecoveryConversation(NPCController cherrl)
        {
            return CherrlTalkSequence(cherrl, () => CherrlAsk(cherrl, 0,
                "Why,\nwhy did you go to get the Healing Herb, anyway?",
                ("Because I wanted to go.", () => CherrlRecoveryAfterReason(cherrl, false)),
                ("I did it all for you, Cherrl.", () => CherrlRecoveryAfterReason(cherrl, true))),
                new CherrlStoryLine(0, "{name}...  I'm so sorry.\nYou went through a lot of danger for me, didn't you?"),
                new CherrlStoryLine(0, "I've always been like that.\nAlways causing other people trouble."),
                new CherrlStoryLine(0, "I shouldn't be allowed to get better.\nImagine for a moment, {name}, if you had been killed at the tower."));
        }

        private void CherrlRecoveryAfterReason(NPCController cherrl, bool forCherrl)
        {
            if (!forCherrl)
            {
                CherrlTalkSequence(cherrl, () => CherrlAskForAnotherVisit(cherrl),
                    new CherrlStoryLine(0, "I guess you're right.\nYou are a monster trainer after all."),
                    new CherrlStoryLine(0, "Ha, ha.  And I'm here thinking you went through some kind of trouble for me."),
                    new CherrlStoryLine(0, "I don't know what got into me."));
                return;
            }
            CherrlTalk(cherrl, 1, "Never do anything dangerous for me!\nDon't ever bother me again.", () => CherrlAsk(cherrl, 0,
                    "I don't want you to suffer pain for me, {name}.",
                    ("I wanted to see you well.", () => FinishCherrlRecovery(cherrl)),
                    ("Scolded by you is more pain.", () => FinishCherrlRecovery(cherrl))));
        }

        private void FinishCherrlRecovery(NPCController cherrl)
        {
            CherrlTalk(cherrl, 0, "I'm sorry.\nI just couldn't forgive myself knowing that I put you through so much danger, {name}...", () => CherrlAskForAnotherVisit(cherrl));
        }

        private void CherrlAskForAnotherVisit(NPCController cherrl)
        {
            void Finish() => AdvanceTownStory("cherrl", CherrlHospitalFollowUp);
            CherrlAsk(cherrl, 0, "I'll do my best.\nSo come again if you have time.",
                ("I'll come again.", () => CherrlTalk(cherrl, 0, "Good.", Finish)),
                ("I can't promise that.", () => CherrlTalk(cherrl, 0, "Oh...", Finish)));
        }

        private bool CherrlFinalConversation(NPCController cherrl)
        {
            // TOWN.BIN 0x5A2F12–0x5A3317. Hush, actor 0x19, explains the secret.
            if (!TownSaveVariables.GetBool(CherrlAnonymousHerbKey)) return CherrlThanksForHerb(cherrl);
            void ExplainWhy()
            {
                var hush = FindStoryActor("hush");
                if (!hush)
                {
                    CherrlThanksForHerb(cherrl);
                    return;
                }
                TownTalkSequence(hush, () => CherrlThanksForHerb(cherrl),
                    new TownStoryLine("He insisted on keeping it a secret, so that you would make an effort to fully recover on your own."),
                    new TownStoryLine("It wouldn't help you if your recovery was solely due to other people."));
            }
            return CherrlTalkSequence(cherrl, ExplainWhy,
                new CherrlStoryLine(7, "Yup...\njust as I thought."),
                new CherrlStoryLine(7, "I figured that the reason I was able to recover so quickly was because of Healing Herb."),
                new CherrlStoryLine(7, "And that you, {name}, were the one who brought them here..."),
                new CherrlStoryLine(7, "Why didn't you tell me?"));
        }

        private bool CherrlThanksForHerb(NPCController cherrl)
        {
            void ThankKoh() => CherrlThankKoh(cherrl);
            return CherrlTalkSequence(cherrl, () => CherrlAsk(cherrl, 7,
                    "There's no way I'm going to put that effort to waste.",
                    // The US script repeats Sorry and includes a Curry/????? gag.
                    // Keep the approved single apology and the original thank-you sequence.
                    ("Sorry.", ThankKoh)),
                new CherrlStoryLine(7, "Of course I'm going to make an effort myself.\nWhy shouldn't I."),
                new CherrlStoryLine(7, "{name}, a very important person to me, risked his life to get the Healing Herb for me."));
        }

        private void CherrlThankKoh(NPCController cherrl)
        {
            CherrlTalkSequence(cherrl, () => CherrlSkyDream(cherrl, 8,
                    () => CherrlNurseSmallTalk(cherrl, () => CompleteCherrlStory(true))),
                new CherrlStoryLine(7, "No, {name}.  There's no reason for you to apologize."),
                new CherrlStoryLine(7, "Give me a chance to express my appreciation.\nThank you."),
                new CherrlStoryLine(7, "Not only for bringing the Healing Herb for me, but for everything, ever since we first met."),
                new CherrlStoryLine(7, "I'm glad it was you, {name}, that brought Chuppy to me."),
                new CherrlStoryLine(7, "giggle... so there you have it."),
                new CherrlStoryLine(7, "Huh... That's a load off my chest.  I just wanted to tell you how I felt."),
                new CherrlStoryLine(7, "It's the first time ever that I've used up so much courage...\nthanks to you for that too, {name}.\nThank you."));
        }

        private bool CherrlNurseSmallTalk(NPCController cherrl, Action next = null)
        {
            void Answer() => CherrlTalkSequence(cherrl, next,
                new CherrlStoryLine(7, "Nothing.\nI just wanted to call out your name."),
                new CherrlStoryLine(7, "... giggle..."));
            return CherrlTalk(cherrl, 7, "Anytime I meet you, {name}, it lifts me up for the whole day.\nStrange, isn't it?", () =>
                    CherrlAsk(cherrl, 7, "{name}!",
                        ("What is it?", Answer), ("Yes?", Answer)));
        }

        private bool CherrlPoolConversation(NPCController cherrl) =>
            CherrlTalkSequence(cherrl, null, // TOWN.BIN 0x535DF3–0x53601D.
                new CherrlStoryLine(6, "Oh!  {name}.\nIt's like a dream come true to be able to swim in a pool."),
                new CherrlStoryLine(6, "I still can't quite believe it.\nLook, look at me!"),
                new CherrlStoryLine(6, "What do you think of this swimsuit?\nDoes it suit me?"),
                new CherrlStoryLine(6, "It's the first time in my life I've worn a swimsuit."),
                new CherrlStoryLine(6, "I've still a ways to go on my swimming though, right...?"),
                new CherrlStoryLine(6, "Actually...\nDon't look at me... I'm getting embarrassed..."));

        private bool CherrlOutdoorWalk(NPCController cherrl)
        {
            // TOWN.BIN 0x67B05A–0x67B496 explicitly selects 2, then 1.
            return CherrlAsk(cherrl, 2,
                "{name}.\nIf a stranger saw us, I wonder what they'd make of the two of us.",
                ("Maybe... lovers?", () => CherrlTalkSequence(cherrl, () => CherrlOutdoorGhosh(cherrl),
                    new CherrlStoryLine(2, "......\nI'm blushing, how embarrassing\n......"),
                    new CherrlStoryLine(2, "I'm so happy."))),
                ("Brother and sister?", () => CherrlTalk(cherrl, 2, "Yes, probably.", () => CherrlOutdoorGhosh(cherrl))));
        }

        private void CherrlWakeUpStory(NPCController cherrl)
        {
            // TOWN.BIN 0x417E98–0x418531. The first line selects the nurse portrait (7).
            void HospitalDuty() => CherrlTalkSequence(cherrl, null,
                new CherrlStoryLine(7, "I told Dr. Hush that I was coming here to see you, {name}.\nSo there's nothing to worry about."),
                new CherrlStoryLine(7, "When I said that, Dr. Hush smirked and said, 'take your time'."),
                new CherrlStoryLine(7, "I'm uneasy about the way he looked at me, so I'm going right back to the hospital."),
                new CherrlStoryLine(7, "See you later, {name}."));
            CherrlTalkSequence(cherrl, () => CherrlAsk(cherrl, 7,
                    "The doctor tells me it's a pleasure having me as a nurse.\nI feel great pride in my work.",
                    ("You're going to work today?", () => CherrlTalk(cherrl, 7,
                        "Yes, but...", HospitalDuty)),
                    ("Did you get a day off today?", HospitalDuty)),
                new CherrlStoryLine(7, "Hi there, {name}.\nMorning's here, time to get up."),
                new CherrlStoryLine(7, "There, open your eyes, and sit upright.\nThere, well done."),
                new CherrlStoryLine(7, "Good morning, {name}.\nWow, your hair's standing on end, well, as always I guess."),
                new CherrlStoryLine(7, "As you know, this city has many hunters.\nYou never know when someone's going to get injured and run to the hospital."),
                new CherrlStoryLine(7, "You've got to be alert 24 hours a day.\nSo there's really no time, day or night, that I can actually rest."));
        }

        private int FindCherrlHealingHerb()
        {
            for (int i = 0; i < _townInventory.DungeonItems.Count; i++)
                if (TowerItemTrapManager.IsCherrlHealingHerb(_townInventory.DungeonItems[i])) return i;
            return -1;
        }

        private bool DeliverCherrlHerb(int index, bool anonymous)
        {
            if (StoryStage("cherrl") != CherrlHerbAvailable || !TownSaveVariables.GetBool(CherrlWalkCompletedKey) ||
                (uint)index >= (uint)_townInventory.DungeonItems.Count ||
                !TowerItemTrapManager.IsCherrlHealingHerb(_townInventory.DungeonItems[index]) ||
                !_townInventory.ConsumeDungeonItem(index, ItemSystem.Kind.Herb)) return false;
            TownSaveVariables.SetBool(CherrlHealingQuestCompleted, true);
            TownSaveVariables.SetBool(CherrlAnonymousHerbKey, anonymous);
            AdvanceTownStory("cherrl", CherrlHerbDelivered);
            return true;
        }

        private void CompleteCherrlStory(bool isNurse)
        {
            var flags = TownRetailScriptFlags.CreatePersistent();
            if (isNurse) flags.SetBit(CherrlNurseFlag);
            else flags.ClearBit(CherrlNurseFlag);
            flags.SetBit(CherrlLoveFlag);
            AdvanceTownStory("cherrl", StoryComplete);
        }

        private bool CherrlNurseChoiceConversation(NPCController cherrl)
        {
            // TOWN.BIN 0x661940–0x661F0F.
            void Confirm() => CherrlTalk(cherrl, 0, "Then it's decided!  I'm going to become a nurse.", () =>
                {
                    TownRetailScriptFlags.CreatePersistent().SetBit(CherrlNurseFlag);
                    AdvanceTownStory("cherrl", CherrlNurseDebut);
                });
            void Decide() => CherrlAsk(cherrl, 0, "I want to study at the doctor's place to become a nurse.\nWhat do you think, {name}?",
                ("That's a great idea.", () => CherrlAsk(cherrl, 0,
                    "Really?\nDo you really think so?",
                    ("Yes.", Confirm), ("Ask yourself that question.", Confirm))),
                ("It doesn't suit you.", () => CherrlTalk(cherrl, 0,
                    "Yeah, I guess you're right.\nJust a fragment of my imagination.", () => AdvanceTownStory("cherrl", CherrlHomeRecovery))));
            return CherrlTalkSequence(cherrl, Decide,
                new CherrlStoryLine(0, "Hi {name}!\nLook at me!  Look at me!"),
                new CherrlStoryLine(0, "See, and I feel terrific.\nI can't believe it.\nIt's not a dream, is it?"),
                new CherrlStoryLine(0, "But if that was all they did, couldn't it have been done long ago?"),
                new CherrlStoryLine(0, "or... did you have anything to do with it, {name}?\nnaw... it couldn't be... no, I'm just talking to myself."),
                new CherrlStoryLine(0, "You know,\nI couldn't thank the doctor enough for healing me."),
                new CherrlStoryLine(0, "And I was so moved.\nI mean, towards the profession of a doctor...\nIf only I could help sick people the way a doctor can."));
        }

        private bool CherrlHomeDreamConversation(NPCController cherrl)
        {
            // TOWN.BIN 0x66212B–0x662705, recovery without the nursing route.
            void WishKohLuck() => CherrlTalk(cherrl, 0, "I hope your dream comes true.\nNow it's my turn to cheer you on, {name}.",
                () => AdvanceTownStory("cherrl", CherrlHomeMascot));
            return CherrlTalk(cherrl, 0, "Hi {name}!\nLook at me!  Look at me!\nSee, and I feel terrific.", () =>
                    CherrlAsk(cherrl, 0, "{name}, what is your dream?",
                        ("I wanna be stronger.", () => CherrlTalkSequence(cherrl, WishKohLuck,
                            new CherrlStoryLine(0, "That's right.\nYou are very strong, {name}.\nEven though you don't look so strong.\nIt's amazing."),
                            new CherrlStoryLine(0, "But, even though you don't look strong,\nI can feel your strength."),
                            new CherrlStoryLine(0, "Huh?  Am I making sense?\nWell, I'm saying what I feel...\nanyway, good luck."))),
                        ("Collect all monsters.", () => CherrlTalkSequence(cherrl, WishKohLuck,
                            new CherrlStoryLine(0, "Right.\nLet me see them when you get them all."),
                            new CherrlStoryLine(0, "To tell you the truth, {name}, before I met you, I always imagined monster tamers to be very scary people."),
                            new CherrlStoryLine(0, "But when I imagine you taming those monsters, {name}, it's kinda cute."))),
                        ("Super model.", () => CherrlTalk(cherrl, 0,
                            "Oh... really...\nI... don't really want you to try hard at that... but...", WishKohLuck))));
        }

        private bool CherrlMascotConversation(NPCController cherrl)
        {
            // TOWN.BIN 0x66285A–0x662D69.
            void TakeMascot() => CherrlTalk(cherrl, 0, "Come again.\nI'm so happy whenever I can see you, {name}.", () =>
                {
                    TownSaveVariables.SetBool(CherrlMascotReceivedKey, true);
                    TownSaveVariables.SetInt(CherrlHouseConversationKey, 0);
                    PersistTownProgress();
                    CherrlMascotMemories(cherrl, () => CompleteCherrlStory(false));
                });
            if (TownSaveVariables.GetBool(CherrlMascotReceivedKey))
            {
                CherrlMascotMemories(cherrl, () => CompleteCherrlStory(false));
                return true;
            }
            return CherrlTalkSequence(cherrl, () => CherrlAsk(cherrl, 0,
                    "I want you to have this one,\nthe {name} mascot No. 1!",
                    ("Thanks!", TakeMascot),
                    ("I don't want it.", () => CherrlTalk(cherrl, 0,
                        "No, that's not acceptable.\nIn order for it to sell, the person himself has got to keep it on him.", TakeMascot))),
                new CherrlStoryLine(0, "Hi!  Welcome!\nLook here."),
                new CherrlStoryLine(0, "You're now a top notch hunter and popular amongst the people of this town, right {name}?"),
                new CherrlStoryLine(0, "I'm sure a doll that looks exactly like you would sell."),
                new CherrlStoryLine(0, "This way, it would generate income for your mother, and besides, I enjoy making these."));
        }

        private void CherrlMascotMemories(NPCController cherrl, Action next) =>
            CherrlTalkSequence(cherrl, () => CherrlSkyDream(cherrl, 0, next),
                new CherrlStoryLine(0, "Hi!  Welcome!\nI was making your mascot doll again, {name}."),
                new CherrlStoryLine(0, "This window is my store.\nIt's selling pretty well.\n......\nIt's amazing."));

        private bool CherrlSkyDream(NPCController cherrl, int portrait, Action next)
        {
            // The two routes share this theme (TOWN.BIN 0x5A384F and 0x663147).
            bool atHome = StoryRoom == CherrlHouse;
            return CherrlTalkSequence(cherrl, next,
                new CherrlStoryLine(portrait, atHome
                        ? "Until not too long ago, I'd spend everyday just gazing at the blue sky that reflected on the window."
                        : "Hey, {name}.\nSometimes I think of the irony.\nUntil not too long ago, I would spend every day looking out the window and gazing at the blue sky."),
                new CherrlStoryLine(portrait, atHome
                        ? "Right now, I'm living in the world outside this window, and although I'm still on this side, my feelings are out there."
                        : "Right now, I'm in that dream world outside of that window."),
                new CherrlStoryLine(portrait, "Yes, life can be so unpredictable."),
                new CherrlStoryLine(portrait, atHome
                        ? "If I wasn't born so weak, I might have even become a nurse.\nbut then I might not have met you, {name}."
                        : "If I wasn't born so weak, I might have been able to have many other wonderful days in the past.\nBut on the other hand, I might have not met you, {name}."),
                new CherrlStoryLine(portrait, "Even when I was ill, if I hadn't thrown that stuffed doll out the window, I might never have met you."),
                new CherrlStoryLine(portrait, "Every time you meet someone, every time you make a choice, life itself changes, right?"),
                new CherrlStoryLine(portrait, "I had hated my life so much in the past, but now I've realized that my life is the same color as this sky."),
                new CherrlStoryLine(portrait, "The color of the sky has always been the color I adored the most."),
                new CherrlStoryLine(portrait, "It's the color that symbolizes the world outside the window, and also..."),
                new CherrlStoryLine(portrait, "My sky colored dream...\nis to be married to a certain somebody."),
                new CherrlStoryLine(portrait, "But if I do marry that person, he's likely going to make me worry, which might make me sick again."),
                new CherrlStoryLine(portrait, "Even so, I'd probably be the happiest woman around."));
        }

        private bool CherrlCompletedHomeConversation(NPCController cherrl)
        {
            // TOWN.BIN 0x6638FD–0x663E47.
            int visit = TownSaveVariables.GetInt(CherrlHouseConversationKey);
            void Next()
            {
                TownSaveVariables.SetInt(CherrlHouseConversationKey, (visit + 1) % 4);
                PersistTownProgress();
            }
            return CherrlTalk(cherrl, 0, "Hi!  Welcome!", () =>
            {
                switch (visit)
                {
                    case 0:
                        CherrlAsk(cherrl, 0, "How's the hunting work coming along?",
                            ("Swell.", () => CherrlTalk(cherrl, 0, "That's great.\nKeep up the good work.", Next)),
                            ("Not so good.", () => CherrlTalk(cherrl, 0,
                                "Out of all people, {name}, you who encouraged me should not be feeling down yourself!\nGive it your best shot!", Next)));
                        break;
                    case 1:
                        void Answer() => CherrlTalk(cherrl, 0, "Because I met you, {name}!", Next);
                        CherrlAsk(cherrl, 0, "Today looks to be a wonderful day.",
                            ("You think so?", Answer), ("Why?", Answer));
                        break;
                    case 2 when TownSaveVariables.GetBool(CherrlMascotReceivedKey):
                        void Laugh() => CherrlTalk(cherrl, 0, "giggle.", Next);
                        CherrlTalk(cherrl, 0, "{name}.  Your character doll is selling like hotcakes.\nMother's delighted too.", () =>
                                CherrlAsk(cherrl, 0, "This also is due to you {name}.\nTo me, you're almost God.",
                                    ("You're exaggerating!", Laugh),
                                    ("Almost? No, I'm the God!", Laugh)));
                        break;
                    default:
                        CherrlTalkSequence(cherrl, Next,
                            new CherrlStoryLine(0, "I truly believe I am lucky because you come to see me so often!"),
                            new CherrlStoryLine(0, "Whenever you have the time, come and see me.\nBecause, well... I worry."));
                        break;
                }
            });
        }

        private IEnumerator PlayCherrlHospitalScene()
        {
            // Interior residents are ready one frame after the additive scene load.
            yield return null;
            if (StoryRoom != CherrlHospital) yield break;
            int stage = StoryStage("cherrl");
            var hush = FindStoryActor("hush");
            if (stage == CherrlNurseDebut)
            {
                var cherrl = FindStoryActor("cherrl");
                if (!cherrl || !hush) yield break;
                yield return PlayStoryWalk(cherrl, cherrl.transform.position + Vector3.left * 0.65f, 0.4f);
                if (!cherrl || StoryRoom != CherrlHospital) yield break;
                CherrlNurseDebutConversation(cherrl, hush);
                yield break;
            }
            if (stage == CherrlHospitalAbsence && hush && StoryNewDay("cherrl"))
                CherrlHospitalAbsenceVisit(hush);
        }

        private bool CherrlNurseDebutConversation(NPCController cherrl, NPCController hush)
        {
            // TOWN.BIN 0x5A1FA5–0x5A218E.
            void OpenHospitalMenu() => StoryTalk(hush, "He, he, he.", () =>
                StoryAsk(hush, "And what have you come for today?",
                    ("I'm buying some medicine.", () =>
                    {
                        _hospitalHerbShop = true;
                        SetBarryShopPage(BarryShopPage.Buy);
                    }),
                    ("I'm injured.", () => TownTalkSequence(hush, () => CherrlTreatsScratch(cherrl),
                        new TownStoryLine("It's only a scratch."),
                        new TownStoryLine("Cherrl, would you look after {name} for me?"))),
                    ("I've come to see Cherrl.", () => CherrlTalkSequence(cherrl, () =>
                            AdvanceTownStory("cherrl", CherrlHospitalAbsence),
                        new CherrlStoryLine(7, "Ohh, {name}."),
                        new CherrlStoryLine(7, "Right now in my life, every single day is so much fun.")))));
            return CherrlTalk(cherrl, 7,
                "After repeatedly asking to help, the doctor has allowed me to assist him.", () =>
                    StoryAsk(hush, "She was very insistent.\nI couldn't help but have her become a nurse.",
                        ("So you're happy.", OpenHospitalMenu),
                        ("Thank you doctor.", OpenHospitalMenu)));
        }

        private void CherrlTreatsScratch(NPCController cherrl)
        {
            // TOWN.BIN 0x5A259C–0x5A28F5.
            void Bandage() => CherrlTalkSequence(cherrl, null,
                new CherrlStoryLine(7, "... giggle..."),
                new CherrlStoryLine(7, "There, I'm done!"),
                new CherrlStoryLine(7, "Even a scratch can lead to major infections or diseases.\nBe careful, {name}."));
            void AskKoh() => CherrlAsk(cherrl, 7, "The male patients like it when I say that.\nDo you not like the way I said that?",
                ("It doesn't really matter.", Bandage), ("I don't mind it", Bandage));
            CherrlAsk(cherrl, 7, "Right away.\nThis is going to hurt a little,\nstay still for a moment.",
                ("I don't feel good", AskKoh),
                ("Don't treat me like a baby.", AskKoh));
        }

        private void CherrlMedicineHandoff()
        {
            int stage = StoryStage("cherrl");
            if (StoryRoom != CherrlHospital ||
                (stage is not (CherrlNurseDebut or CherrlHospitalAbsence or CherrlFinalTalk) &&
                    !(stage == StoryComplete && TownRetailScriptFlags.CreatePersistent().IsFlagSet(CherrlNurseFlag)))) return;
            var cherrl = FindStoryActor("cherrl");
            if (!cherrl) return;
            SetBarryShopPage(BarryShopPage.Closed);
            CherrlTalk(cherrl, 7, "Here's your medicine.\nDon't over work yourself.");
        }

        private bool CherrlHospitalAbsenceVisit(NPCController hush)
        {
            // TOWN.BIN 0x5A2C47–0x5A2E66.
            void Explain()
            {
                int floor = TownSaveVariables.GetInt(TownReputation.HighestFloorKey);
                TownTalkSequence(hush, () =>
                    {
                        AdvanceTownStory("cherrl", CherrlFinalTalk);
                        if (StoryRoom == CherrlHospital && !FindStoryActor("cherrl"))
                            SpawnStoryResident("cherrl", "cherrl", "Cherrl", default);
                    },
                    new TownStoryLine("Cherrl has gone to do some shopping for me."),
                    new TownStoryLine($"By the way, I hear you're already gone to level {floor} of the tower."),
                    new TownStoryLine("You're amazing.\nYour father was also very strong.\nLike father, like son.\nIt must run in the family."),
                    new TownStoryLine("The day you brought the Healing Herb confirmed that fact in my mind."));
            }
            return StoryAsk(hush, "Hi {name}, what have you come for today?",
                ("Are you the only one here?", Explain),
                ("Where is Cherrl?", Explain));
        }

        private bool VivianStory(NPCController npc)
        {
            const string route = "vivian";
            int stage = StoryStage(route);
            if (npc.npcId == "okami")
            {
                int cape = FindStoryItem(QuestItemKind, BlueCapeId);
                if (stage < 2 && cape >= 0)
                    return StoryAsk(npc, "Huh!? Wh... what's this!? It's his cape! This cape belongs to him... I know for sure...",
                        ("Hand over the Blue Cape", () =>
                        {
                            if (!_townInventory.ConsumeDungeonItem(cape, QuestItemKind)) return;
                            TownRetailScriptFlags.CreatePersistent().SetBit(TavernQuestCompleteFlag);
                            TownSaveVariables.SetInt(OkamiBarPhaseKey,(int)OkamiBarPhase.Silent);
                            TownSaveVariables.SetBool(OkamiSadTalkKey,false);
                            TownSaveVariables.SetBool(OkamiReopenedThanksKey,false);
                            AdvanceTownStory(route, 2);
                            StoryTalk(npc, "...");
                        }), ("Later", null));
                if (stage < 2)
                {
                    // TOWN.BIN 0x6A5E06–0x6A6033.
                    return TownDialogueSequence(npc, null, stage == 0 ? () => AdvanceTownStory(route, 1) : null,
                        "Well hello, {name}.",
                        "I’ve been waiting at this store for ages for this person to return.",
                        "This [Hunter] has not returned since leaving for the tower.",
                        "Boy did he look smart in his blue cape.",
                        "They called him the blue warrior.",
                        "You’d think he’d walk right through that door any minute now...,",
                        "... and tell me he’s home.");
                }
                if (stage == 2)
                    return OkamiBarClosed ? VivianClosedBarConversation(npc) : StoryTalk(npc,"...");
                if (TownSaveVariables.HasValue(OkamiBarPhaseKey) &&
                    CurrentOkamiBarPhase == OkamiBarPhase.Reopened && !TownSaveVariables.GetBool(OkamiReopenedThanksKey))
                    return OkamiReopeningThanks(npc);
                return false;
            }
            if (stage == 3 && StoryRoom == BarRoom && StoryNewDay(route))
                return VivianFirstMeeting(npc);
            if (stage == 4 && (StoryRoom is CasinoRoom or CasinoSlotsRoom) && StoryBuilding("casino"))
                return TownSaveVariables.GetBool(VivianCasinoVisitKey)
                    ? VivianTalk(npc, 1, "I might go to the bar tomorrow.")
                    : VivianCasinoVisit(npc);
            if (stage == 4 && !TownSaveVariables.GetBool(VivianTheaterDreamKey) && StoryNewDay(route) &&
                StoryRoom == BarRoom && StoryBuilding("theater") &&
                (!StoryBuilding("casino") || TownSaveVariables.GetBool(VivianCasinoVisitKey)))
                return VivianTheaterDream(npc);
            if (stage == 4 && StoryRoom == BarRoom && StoryBuilding("theater") &&
                TownSaveVariables.GetBool(VivianTheaterDreamKey) && !TownSaveVariables.GetBool(StoryPrefix + "vivian.fonScout"))
            {
                StartCoroutine(PlayVivianFonScoutScene());
                return true;
            }
            if (stage == 4 && StoryRoom == BarRoom && !StoryBuilding("casino"))
                return VivianCasinoDream(npc);
            if (stage == 4 && StoryRoom == BarRoom)
                return VivianTalk(npc, 0, "It's a pity to have a dream but not the chance.\nMaybe I should start traveling again.");
            if (stage == 8 && StoryRoom == BarRoom)
                return VivianReturnToBar(npc);
            if (stage >= StoryComplete && StoryRoom == BarRoom)
                return VivianBarEpilogue(npc);
            if (StoryRoom == PoolOpenRoom)
                return VivianPoolStory(npc);
            if (stage == StoryComplete && StoryRoom == TheaterRoom && PoolRestored &&
                TownSaveVariables.GetInt(VivianPoolDateKey) == 0)
                return VivianPoolInvitation(npc);
            if ((stage is 5 or 6 or 9 or 10 or 11) && StoryNewDay(route) && StoryRoom == TheaterRoom)
            {
                WatchVivian(npc);
                return true;
            }
            if (stage == 7 && StoryNewDay(route) && StoryRoom == TheaterRoom)
                return VivianStageFrightConversation(npc);
            if (stage == 7 && StoryRoom == TheaterRoom)
                return VivianTalk(npc, 2, "They're doing better without me...");
            return false;
        }

        private bool VivianClosedBarConversation(NPCController okami)
        {
            if (TownSaveVariables.GetBool(OkamiSadTalkKey)) return OkamiClosedLastLine(okami);
            return StoryAsk(okami, "Zzzzz...... I'm closing the bar down, get out of here.",
                ("Give me some booze!", () => VivianDrinkConversation(okami)),
                ("Lift your head when talking.", () => OkamiSadConversation(okami)));
        }

        private void VivianDrinkConversation(NPCController okami)
        {
            StoryTalk(okami, "Zzzz... What! Did you say you wanted some booze? Well that's a first! What can I get you.", () =>
                StoryAsk(okami, "What will it be?",
                    ("Something strong.", () => VivianColaConversation(okami)),
                    ("I haven't got a clue.", () => VivianColaConversation(okami))));
        }

        private void VivianColaConversation(NPCController okami)
        {
            StoryTalk(okami, "Okay! Give him some.", () =>
                StoryAsk(okami, "Here you go.",
                    ("Here I go.", () => StoryTalk(okami,
                        "No, no, you mustn't drink it so quickly...!", () =>
                            StoryTalk(okami, "What did you serve him? I only served him a glass of cola.", () =>
                                    StoryTalk(okami, "He, he, what a fellow. You mean he's drunk on cola?",
                                        OpenVivianBar)))),
                    ("Wait a minute.", () => StoryTalk(okami, "Is there a problem?"))));
        }

        private void OpenVivianBar()
        {
            // Conversation completion does not reopen the building. The next
            // completed tower trip advances the cast and Vivian's introduction.
            TownSaveVariables.SetBool(OkamiSadTalkKey,true);
            PersistTownProgress();
            var okami=FindStoryActor("okami");
            if (okami) OkamiClosedLastLine(okami);
        }

        private bool VivianFirstMeeting(NPCController vivian)
        {
            // TOWN.BIN 0x6A1E0A–0x6A23A2.
            return VivianAsk(vivian, 0, "Well, what a cute looking hunter.\nYou must be {name}.",
                ("That's right.", () => VivianIntroduceHerself(vivian, "Nice to meet you, {name}.")),
                ($"No. I'm Mr. {HeroName}.",
                    () => VivianIntroduceHerself(vivian, "Nice to meet you, Mr. {name}.")));
        }

        private void VivianIntroduceHerself(NPCController vivian, string greeting)
        {
            void AskAboutDance() => VivianAsk(vivian, 0, "How's my dancing?",
                ("You were really lively.", () => VivianDanceMetaphor(vivian)),
                ("I don't understand dancing.",
                    () => VivianTalk(vivian, 0, "Oh...", () => VivianDanceMetaphor(vivian))));

            void StartFirstDance() => BeginTheaterAct(TheaterAct.Dance, vivian, vivian, () =>
                VivianTalk(vivian, 0, "Phew!  Great timing.\nI was just about to take a break.", AskAboutDance));

            VivianSequence(vivian, 0, StartFirstDance,
                "My name is Vivian Merca.",
                "I came to this city recently, and was hired as a dancer by Madame.",
                greeting);
        }

        private void VivianDanceMetaphor(NPCController vivian)
        {
            VivianSequence(vivian, 0, () => VivianAsk(vivian, 0,
                    "{name}, have you ever felt like a gorilla escaping from its cage?",
                    ("You calling me a gorilla?", () => VivianTalk(vivian, 0,
                        "Was it that obvious? Sorry.", () => VivianDreamQuestion(vivian))),
                    ("Yes I have.", () => VivianTalk(vivian, 0,
                        "Then you'd know how it feels like.", () => VivianDreamQuestion(vivian)))),
                "You've got great sense when it comes to dancing.",
                "You know, when I get up on that stage, my body feels lighter.",
                "I'm like a bird escaping from its cage.");
        }

        private void VivianDreamQuestion(NPCController vivian)
        {
            VivianAsk(vivian, 0, "{name}, do you have a dream?",
                ("Yes I do.", () => VivianTalk(vivian, 0,
                    "That's why your eyes reflect hope.\nYou know, I've got a dream too.", () => VivianDreamSpeech(vivian))),
                ("... no I don't.", () => VivianSequence(vivian, 0, () => VivianDreamSpeech(vivian),
                    "Really?\nBut you've got those eyes that reflect hope.",
                    "Well, I've got a dream.")));
        }

        private void VivianDreamSpeech(NPCController vivian)
        {
            VivianSequence(vivian, 0, () => AdvanceTownStory("vivian", 4),
                "My dream is to dance on an enormous stage.",
                "But although I've been to several cities, not one of them has a decent theater.",
                "Rumors had it that the city of Haruka had one, but it's gone.",
                "It's a pity to have a dream but not the chance.\nMaybe I should start traveling again.");
        }

        private bool VivianCasinoDream(NPCController vivian)
        {
            // TOWN.BIN 0x6A2B06–0x6A2DCA. Jorda handles the building request.
            VivianSequence(vivian, 0, () => VivianAsk(vivian, 0, "Have you heard of it?",
                    ("Yes I have.", () => VivianSequence(vivian, 0, null,
                        "They're real fun, aren't they.",
                        "There was one point where I forgot about work and stayed there day in and day out.")),
                    ("No I haven't", () => VivianSequence(vivian, 0, null,
                        "They're a lot of fun.\nI even took out a loan...",
                        "Woops, I'm telling you too much,\nthat's pretty embarrassing, isn't it."))),
                "I use to live in the city of Haruka.",
                "That city had what they called a Casino.");
            return true;
        }

        private bool VivianTheaterDream(NPCController vivian)
        {
            void TalkAboutTheater() => VivianSequence(vivian, 1, FinishVivianTheaterDream,
                "This city has a theater.",
                "My dream is...\nto dance on an enormous stage.",
                "Until now, I've been to several cities, but not one of them had a decent theater.",
                "Rumors had it that the city of Haruka had one, but it was gone...",
                "I'm glad I came to this city.\nMy dream is going to come true.");
            if (TownSaveVariables.GetBool(VivianCasinoVisitKey))
                VivianSequence(vivian, 0, TalkAboutTheater,
                    "I didn't realize this city had a theater.",
                    "I was so caught up in the Casino that I never noticed it.\nI'm such a fool.");
            else TalkAboutTheater();
            return true;
        }

        private void FinishVivianTheaterDream()
        {
            TownSaveVariables.SetBool(VivianTheaterDreamKey, true);
            PersistTownProgress();
        }

        private bool VivianCasinoVisit(NPCController vivian)
        {
            // TOWN.BIN 0x4648CA–0x464F71 (roulette), 0x466AB8–0x466FC2 (slots).
            if (TownSaveVariables.GetBool(VivianCasinoLoanKey))
                return VivianCasinoLoanQuestion(vivian, "Lend me some.\nPlease, I just need a little.");
            if (TownSaveVariables.GetBool(VivianCasinoGreetingKey))
                return VivianTalk(vivian, 0, "Yes, yes.\nCome on, come on, aaaah,\nawww, almost.\nOh, {name}.", () => VivianCasinoQuestions(vivian));
            VivianSequence(vivian, 0, () =>
                {
                    TownSaveVariables.SetBool(VivianCasinoGreetingKey, true);
                    PersistTownProgress();
                    VivianCasinoQuestions(vivian);
                },
                "Yes, yes.\nCome on, come on, aaaah,\nawww, almost.",
                "Oh, {name}.\nIt seems this city also has a casino.",
                "I couldn't quit at the casino in the city of Haruka...",
                "but it's even more fun here.\nIt's just great!");
            return true;
        }

        private void VivianCasinoQuestions(NPCController vivian) =>
            VivianAsk(vivian, 0,
                    "It's so fun here, working for a living just doesn't seem to make sense.",
                    ("Don't you have to work?", () => VivianCasinoWorkQuestion(vivian)),
                    ("Do you have money?", () => VivianCasinoMoneyQuestion(vivian)));

        private void VivianCasinoWorkQuestion(NPCController vivian)
        {
            VivianAsk(vivian, 0, "It's okay, really!",
                ("I'd love to see you dance.", () => VivianCasinoVisitComplete(vivian, true)),
                ("Enjoy yourself.", () => VivianTalk(vivian, 1,
                    "Okay, once more!")));
        }

        private void VivianCasinoMoneyQuestion(NPCController vivian)
        {
            VivianCasinoLoanQuestion(vivian, "Why, are you going to lend me some, {name}?");
        }

        private bool VivianCasinoLoanQuestion(NPCController vivian, string english)
        {
            var refusal = AtCasinoSlots
                ? "Sorry. But not for gamble."
                : "I don't have cash right now.";
            return VivianAsk(vivian, 0, english,
                ("No way.", () => VivianTalk(vivian, 2, "You're so stingy", () =>
                {
                    TownSaveVariables.SetBool(VivianCasinoLoanKey, true);
                    PersistTownProgress();
                })),
                (refusal, () => VivianCasinoVisitComplete(vivian, false)));
        }

        private void VivianCasinoVisitComplete(NPCController vivian, bool askedToDance)
        {
            VivianSequence(vivian, 1, () =>
                {
                    TownSaveVariables.SetBool(VivianCasinoVisitKey, true);
                    PersistTownProgress();
                },
                askedToDance ? "Really?\n......"
                    : "Aa... yes,\nI guess you're right.\n......",
                "I might go to the bar tomorrow.");
        }

        private bool VivianReturnToBar(NPCController vivian)
        {
            // TOWN.BIN 0x6A31D7–0x6A34F9, before Vivian finds her rhythm again.
            void TalkToGhosh()
            {
                if (!FindStoryActor("vivian_bar_ghosh")) SpawnStoryResident("ghosh", "vivian_bar_ghosh", "Ghosh", default);
                var ghosh = FindStoryActor("vivian_bar_ghosh");
                if (!ghosh)
                {
                    StartVivianBarDance(vivian);
                    return;
                }

                void Dance() => StartVivianBarDance(vivian);
                void Agree() => StoryAsk(ghosh, "Tsk.\nThat's the first time we've ever agreed on anything.", GhoshPortrait,
                    ("That's true, and not bad.", () => GhoshTalk(ghosh, "I guess you're right.", Dance)),
                    ("It's a nightmare.", () => GhoshTalk(ghosh, "Same goes for me.", Dance)));

                StoryAsk(ghosh, "This is great...", GhoshPortrait,
                    ("I agree.", Agree),
                    ("You're kidding.", () => GhoshTalk(ghosh,
                        "Man, you've got no understanding for beauty.", Dance)));
            }

            var madam = FindStoryActor("okami");
            if (madam)
                return StoryTalk(madam, "All of you together?  What's the occasion?", () => StoryTalk(madam,
                        "Did you want to use the stage?\nOf course it's okay.\nIf it's enjoyable, it's fine by me.", TalkToGhosh));
            TalkToGhosh();
            return true;
        }

        // TOWN.BIN 0x6A354E–0x6A3862 selects portrait 0 for these lines.
        private void StartVivianBarDance(NPCController vivian) =>
            BeginTheaterAct(TheaterAct.Dance, vivian, vivian, () =>
                VivianTalk(vivian, 0, "Yes!\nThis is it!\nThis is the feeling!", () =>
                    VivianSequence(vivian, 0, () => AdvanceTownStory("vivian", 9),
                        "I'm so stupid.\nI love dancing so much, yet I can't get myself into it...",
                        "If I'm not into it, how are the customers expected to enjoy it?",
                        "I...\nI froze, when my dream appeared before my eyes.",
                        "But I'm all right now.\nEven on that enormous stage!",
                        "Thank you Madam!")));

        private bool VivianBarEpilogue(NPCController vivian)
        {
            // TOWN.BIN 0x6A7C2E–0x6A7D84. 0x6A7DCE is Madam's greeting.
            bool hasHeard = TownSaveVariables.GetBool(VivianBarEpilogueKey);
            bool CommentOnCouple() => VivianTalk(vivian, 0, "I think they'd make a great couple.", hasHeard ? null : () =>
                {
                    TownSaveVariables.SetBool(VivianBarEpilogueKey, true);
                    PersistTownProgress();
                });
            if (hasHeard) return CommentOnCouple();
            return VivianTalk(vivian, 0, "That bartender's normally quite unfriendly, but he's really nice towards Madam.", () => CommentOnCouple());
        }

        private bool VivianStageFrightConversation(NPCController vivian)
        {
            // TOWN.BIN 0x4BB311 and 0x4BB607 select the lowered-head portrait.
            void AskVivian() => VivianAsk(vivian, 2, "{name}...",
                ("Why don't you dance?", () => VivianDancingWorry(vivian)),
                ("Are you ill?", () => VivianTalk(vivian, 2, "No.", () => VivianDancingWorry(vivian))));

            return VivianTalk(vivian, 2, "Oh, {name}.\nYou were here.", () =>
            {
                var fon = FindStoryActor("theater_fon");
                if (!fon)
                {
                    AskVivian();
                    return;
                }
                FonTalk(fon, "You came at the right time.\nLook at Vivian.\nShe's been like that for some time now.", () =>
                        FonTalk(fon, "She doesn't go out, and she's hardly eating.\nI've never been good at coping with such a gloomy atmosphere.", () =>
                                FonTalk(fon, "Hey, {name}, you'd be the perfect person to cheer her up by responding to her feelings, the way you responded to my lines.",
                                    AskVivian)));
            });
        }

        private void VivianDancingWorry(NPCController vivian)
        {
            void GoForWalk() => VivianTalk(vivian, 2, "Sure, I've got nothing else to do.\nLet's go.", () => StartCoroutine(PlayVivianWalkScene(vivian)));

            VivianTalk(vivian, 2, "They're doing better without me...", () =>
                VivianAsk(vivian, 2, "and I'm sure the audience would rather have it that way...\n......",
                    ("Let's go for a walk!", GoForWalk),
                    ("How about dating with me?", () => VivianTalk(vivian, 2,
                        "What!? You want to go out on a date with ME, {name}?", GoForWalk))));
        }

        private bool VivianTheaterPerformance(NPCController vivian, int stage)
        {
            // TOWN.BIN 0x4BA62F, 0x4BAE6B, 0x4BBCA8, 0x4BC3F5 and 0x4BCE70.
            int portrait = stage >= 11 ? 1 : 0;
            var greeting = stage switch
            {
                9 => "Oh, {name}, you came.",
                10 => "Oh, {name}, I'm so happy that you came.",
                >= 11 => "You made it!  I'm so glad.",
                _ => "Oh, {name}."
            };
            return VivianAsk(vivian, portrait, greeting + "\nDid you see me on stage?",
                ("You did great.", () => VivianTheaterAfterAct(vivian, stage, portrait, true)),
                ("I didn't see you.", () => VivianTheaterAfterAct(vivian, stage, portrait, false)));
        }

        private void VivianTheaterAfterAct(NPCController vivian, int stage, int portrait, bool sawPerformance)
        {
            if (!sawPerformance)
            {
                VivianSequence(vivian, portrait, () => CompleteVivianStory(stage),
                    "Didn't you? Awww, that's too bad. Well, next time, okay?");
                return;
            }

            if (stage is 5 or 6)
            {
                string nextShow = stage == 5
                    ? "But I'm sure I'll show you better dancing next time."
                    : "But I'll be sure to show you much better dancing the next time.";
                VivianTalk(vivian, portrait, "Thank you.", () =>
                    VivianAsk(vivian, portrait, "I'm not that good yet.\n" + nextShow,
                        ("Sure, I look forward to it.", () => VivianTalk(vivian, portrait,
                            "Thanks.", () => CompleteVivianStory(stage))),
                        ("You are a great dancer!", () => VivianFirstTheaterPraise(vivian, stage, portrait))));
                return;
            }

            if (stage >= 10)
            {
                VivianTalk(vivian, portrait, "If I knew you were coming ahead of time, {name}, I could have danced better.\nThat's too bad.", () => CompleteVivianStory(stage));
                return;
            }

            VivianTalk(vivian, portrait, "Thank you.\nAnd for the other...\nThank you.", () =>
                VivianAsk(vivian, portrait, "I'll be sure to show you a much better show next time.",
                    ("Sure, I look forward to it.", () => VivianTalk(vivian, portrait,
                        "Thanks.", () => CompleteVivianStory(stage))),
                    ("What was the 2nd thanks for?", () => VivianSecondTheaterThanks(vivian, stage, portrait))));
        }

        private void VivianFirstTheaterPraise(NPCController vivian, int stage, int portrait)
        {
            VivianSequence(vivian, portrait, () => CompleteVivianStory(stage),
                "What do you mean I'm a great dancer?",
                "{name}, you've got no idea what dancing is, do you?\nOr are you just making fun of me?");
        }

        private void VivianSecondTheaterThanks(NPCController vivian, int stage, int portrait)
        {
            VivianTalk(vivian, portrait, "Not for your words of praise, but for you yourself.", () => CompleteVivianStory(stage));
        }

        private void CompleteVivianStory(int stage)
        {
            if (stage >= StoryComplete) return;
            if (stage is 5 or 6)
            {
                AdvanceTownStory("vivian", stage + 1);
                return;
            }

            var vivian = FindStoryActor("vivian");
            if (stage == 9 && vivian && StoryRoom == TheaterRoom && !TownSaveVariables.GetBool(VivianRoseSceneKey))
            {
                StartCoroutine(PlayVivianRoseScene(vivian));
                return;
            }

            if (stage is 9 or 10)
            {
                AdvanceTownStory("vivian", stage + 1);
                return;
            }

            FinishVivianStory();
        }

        private void FinishVivianStory()
        {
            // Ft_bibian_love in the retail town event table.
            TownRetailScriptFlags.CreatePersistent().SetBit(5238);
            TownSaveVariables.SetBool("quest.vivian.complete", true);
            AdvanceTownStory("vivian", StoryComplete);
        }

        private void VivianBarOrTheaterChoice(NPCController vivian, NPCController ghosh)
        {
            VivianSequence(vivian, VivianWalkFace, () => GhoshTalk(ghosh, "Is that so.\nNo wonder I never see you at the bar.", () => StoryAsk(ghosh,
                        "I imagine you'd be very beautiful dancing on that large stage!",
                        ("Let's go to the Bar!", () => VivianReturnToBarWithGhosh(vivian, ghosh)),
                        ("Dance again at the Theater!", () => VivianRemainAtTheater(vivian)))),
                "The bar... It was a lot of fun there. To dance in that atmosphere.",
                "I had no doubts when it came to dancing.",
                "You know, I no longer go to the bar. I go to the Theater...");
        }

        private void VivianRemainAtTheater(NPCController vivian)
        {
            VivianSequence(vivian, VivianWalkFace, () => StartCoroutine(VivianWalkReturnToTheater(vivian)),
                "The Theater...\nMe...!?",
                "No I can't. I'll just get in the way of the others.",
                "I... I must... return...");
        }

        private void VivianReturnToBarWithGhosh(NPCController vivian, NPCController ghosh)
        {
            VivianSequence(vivian, VivianWalkFace, () => VivianAsk(vivian, VivianWalkFace,
                    "She was so kind to give me a job... then as soon as I was called on by the Theater, I immediately quit the Bar job.",
                    ("Of course she would.", () => ReturnVivianToBar()),
                    ("Hey Ghosh, join us.", () => GhoshTalk(ghosh,
                        "I'm not happy about going with you... but I want to see Vivian dance.", () => GhoshTalk(ghosh,
                            "Hey, guys! Wait for me!", ReturnVivianToBar)))),
                "To the Bar!?\nDance at the Bar!?\nI'd love to dance.",
                "But will Madam allow me to dance there?");
        }

        private void ReturnVivianToBar()
        {
            AdvanceTownStory("vivian", 8);
            StartCoroutine(LoadInterior(BarRoom));
        }

        private IEnumerator PlayVivianRoseScene(NPCController vivian)
        {
            if (_vivianRoseScenePlaying || !vivian || StoryRoom != TheaterRoom ||
                StoryStage("vivian") != 9 || TownSaveVariables.GetBool(VivianRoseSceneKey)) yield break;

            _vivianRoseScenePlaying = true;
            if (!FindStoryActor("vivian_roses_ghosh")) SpawnStoryResident("ghosh", "vivian_roses_ghosh", "Ghosh", default);
            var ghosh = FindStoryActor("vivian_roses_ghosh");
            if (!ghosh)
            {
                FinishVivianRoseScene();
                yield break;
            }

            ghosh.gameObject.SetActive(true);
            Vector3 stop = vivian.transform.position + Vector3.right * 0.8f;
            ghosh.transform.position = stop + Vector3.right * 1.25f;
            yield return PlayStoryWalk(ghosh, stop, 0.55f);
            if (!vivian || !ghosh || StoryRoom != TheaterRoom)
            {
                _vivianRoseScenePlaying = false;
                yield break;
            }

            GhoshTalk(ghosh, "Any beautiful thing in the world looks pale when compared to you.", () => GhoshTalk(ghosh,
                    "In search of something that would reflect your beauty, I brought this bouquet of flowers.", () => VivianTalk(vivian, 0,
                        "Thank you Ghosh.", () => GhoshTalk(ghosh,
                            "Unfortunately, I must be going, as I have other plans today.", () =>
                            {
                                if (ghosh) StartCoroutine(PlayGhoshDeparture(ghosh, Vector3.right));
                                VivianTalk(vivian, 0, "The flowers smell wonderful.",
                                    FinishVivianRoseScene);
                            }))));
        }

        private void FinishVivianRoseScene()
        {
            TownSaveVariables.SetBool(VivianRoseSceneKey, true);
            _vivianRoseScenePlaying = false;
            AdvanceTownStory("vivian", 10);
        }

        private IEnumerator PlayVivianFonScoutScene()
        {
            if (_vivianFonScoutPlaying || StoryRoom != BarRoom || StoryStage("vivian") != 4 ||
                !StoryBuilding("theater") || TownSaveVariables.GetBool(StoryPrefix + "vivian.fonScout")) yield break;
            _vivianFonScoutPlaying = true;
            yield return null;
            var vivian = FindStoryActor("vivian");
            if (!vivian || StoryRoom != BarRoom)
            {
                _vivianFonScoutPlaying = false;
                yield break;
            }

            if (!FindStoryActor("vivian_fon")) SpawnStoryResident("dar", "vivian_fon", "Fon", default);
            var fon = FindStoryActor("vivian_fon");
            if (!fon)
            {
                _vivianFonScoutPlaying = false;
                yield break;
            }
            fon.gameObject.SetActive(true);
            Vector3 stop = vivian.transform.position + Vector3.left * 0.9f;
            fon.transform.position = stop + Vector3.left * 1.3f;
            yield return PlayStoryWalk(fon, stop, 0.55f);
            if (!vivian || !fon || StoryRoom != BarRoom)
            {
                _vivianFonScoutPlaying = false;
                yield break;
            }

            // TOWN.BIN 0x6A3C34–0x6A3F29.
            void VivianAnnouncesOffer() => VivianTalk(vivian, 0,
                "{name}!  Listen!\nA person from the Theater asked me if I'd like to dance!", () => VivianAsk(vivian, 1,
                    "I can now dance on that enormous stage!",
                    ("That's great.", () => VivianTalk(vivian, 1, "Yes!", FinishVivianFonScout)),
                    ("Oh.", () => VivianTalk(vivian, 3, "Aww.\nI thought you'd be more excited when you heard the good news.", FinishVivianFonScout))));

            FonTalk(fon, "Good morning {name}!\nToday, I'm here as a scout, to see Vivian.\nWell, I've gotta get moving.", () =>
                {
                    // "I've gotta get moving": he leaves the bar (same walk-out used by the other visitors).
                    if (fon) StartCoroutine(PlayGhoshDeparture(fon, Vector3.left));
                    var madam = FindStoryActor("okami");
                    if (madam) StoryTalk(madam, "Yes, a scout was here from the Theater.", VivianAnnouncesOffer);
                    else VivianAnnouncesOffer();
                });
        }

        private void FinishVivianFonScout()
        {
            TownSaveVariables.SetBool(StoryPrefix + "vivian.fonScout", true);
            // The scouting scene is the hand-off from the bar route to the
            // first theater performance.  Without this transition, the
            // no-casino retail path can repeat the scout forever.
            if (StoryStage("vivian") == 4) AdvanceTownStory("vivian", 5);
            else PersistTownProgress();
            _vivianFonScoutPlaying = false;
        }

        private bool VivianPoolInvitation(NPCController vivian)
        {
            // TOWN.BIN 0x4B6807–0x4B69EE.
            return VivianAsk(vivian, 1, "Hey, Let's go to the pool.",
                ("Good idea.", () => VivianSequence(vivian, 1, () =>
                    {
                        TownSaveVariables.SetInt(VivianPoolDateKey, 1);
                        PersistTownProgress();
                        StartCoroutine(LoadInterior(PoolOpenRoom));
                    },
                    "Great!\nI'm just in the mood to go to the pool.",
                    "It would be great fun with you, {name}.",
                    "Well, what are we waiting for,\nlet's go!")),
                ("Sorry, I'm busy.", () => VivianTalk(vivian, 0,
                    "Oh, okay.  Maybe some other time.")));
        }

        private bool VivianPoolStory(NPCController vivian)
        {
            int visit = TownSaveVariables.GetInt(VivianPoolDateKey);
            // The date is ONE continuous scene in the original (event 0x533602 + talk script 0x533628,
            // TOWN.BIN 0x53363F-0x533CE0): after "watching you from here" Koh dives in (subroutine
            // 0x8001A640) and Vivian asks straight away whether he is finished; "swim more" dives again
            // and asks again. Visit 2 only remains for a date resumed after a reload.
            void AskFinished() => VivianAsk(vivian, 5, "Are you finished?\nShall we go now?",
                ("Let's go now.", () => VivianFinishPoolDate(vivian)),
                ("I want to swim a little more.", () => VivianTalk(vivian, 5,
                    "Okay.\nYou're just full of energy,\n{name}.",
                    () => PlayKohPoolDive(AskFinished))));
            if (visit == 1)
            {
                void WatchKohSwim() => VivianTalk(vivian, 5, "Wow, that's great!\nTo tell you the truth, I can't swim.", () => VivianTalk(vivian, 5,
                        "{name}, You just keep swimming until you get bored.  I'll just be watching you from here.", () =>
                        {
                            SetVivianPoolVisit(2);
                            PlayKohPoolDive(AskFinished);
                        }));

                void AtPoolside() => VivianSequence(vivian, 5, () => VivianAsk(vivian, 5, "Can you swim, {name}?",
                        // 0x533871: "Let me see!" -> Koh dives (0x533EA0) -> "Wow, that's great!".
                        ("Nothing's impossible for me.", () => VivianTalk(vivian, 5,
                            "Let me see!  Let me see you swim!", () => PlayKohPoolDive(WatchKohSwim))),
                        // 0x53383E: "What?" jumps straight to "Wow, that's great!" (0x5338A4).
                        ("I like the wading pool.", () => VivianTalk(vivian, 5,
                            "What?  What's that?", WatchKohSwim))),
                    "Sorry to keep you waiting!",
                    "A pool is really needed in the city of Monsbaiya.",
                    "Otherwise everyone would become mummies.");
                if (!WearingPoolSprite(vivian))
                {
                    // Arrival (0x533602): Wotta greets them, then Vivian goes to change and comes back.
                    void Arrival() => VivianTalk(vivian, 0, "Wait for me at the pool side.",
                        () => ChangePoolOutfit(vivian, AtPoolside));
                    var wotta = FindStoryActor("wookie");
                    if (wotta) StoryTalk(wotta, "Have lots of fun!", Arrival);
                    else Arrival();
                    return true;
                }
                AtPoolside();
                return true;
            }
            if (visit == 2)
            {
                AskFinished();
                return true;
            }

            // TOWN.BIN 0x53609E–0x536277, the ordinary pool encounter.
            VivianSequence(vivian, 5, () => VivianAsk(vivian, 5,
                    "The sight of you soaking up the sun suits you, yes, more than seeing you inside.",
                    ("You're looking cool.", () => VivianTalk(vivian, 5, "Thank you.")),
                    ("Thanks.", () => VivianTalk(vivian, 5, "giggle..."))),
                "Hi, {name}!",
                "You even look good in your swimsuit, {name}.",
                "You've got this glowing look about you {name}.");
            return true;
        }

        private void VivianFinishPoolDate(NPCController vivian)
        {
            // TOWN.BIN 0x533AF5–0x533CCC.
            void SayGoodbye() => VivianSequence(vivian, 5, () => FinishVivianPoolTrip(vivian),
                "I was satisfied just watching you swim, {name}.",
                "See you, {name}.  Thanks for being with me today.");

            VivianTalk(vivian, 5, "Let's go.", () =>
                VivianAsk(vivian, 5, "Today was so much fun.",
                    ("Even you didn't swim?", SayGoodbye),
                    ("You were sleeping.", () => VivianSequence(vivian, 5, SayGoodbye,
                        "I was awake!  {name}!",
                        "I was awake and watching you the whole time!\nDidn't you notice?"))));
        }

        private void SetVivianPoolVisit(int visit)
        {
            TownSaveVariables.SetInt(VivianPoolDateKey, visit);
            if (visit >= 3)
            {
                var flags = TownRetailScriptFlags.CreatePersistent();
                flags.ClearBit(VivianPoolEventFlag);
                flags.SetBit(VivianPoolPresentFlag);
            }
            PersistTownProgress();
        }

        private void VivianWakeUpStory(NPCController vivian)
        {
            // TOWN.BIN 0x417B9B–0x417E53.
            VivianTalk(vivian, 3, "Ha, ha.\nHe looks adorable when sleeping.", () =>
                VivianSequence(vivian, 0, () => VivianTalk(vivian, 1, "See you again, {name}!"),
                    "Good Morning.\nIt's a beautiful morning.",
                    "Gooood Mornin'!\nHa, ha.",
                    "We're getting big crowds everyday, thanks to you, {name}.",
                    "I'm headed for rehearsals again today.\nPlease come to the theater to see me.",
                    "If I knew you would be there to see me, {name}, I believe I could dance more graciously."));
        }

        private void VivianComedyReaction(NPCController vivian, NPCController fon, bool finishedShow)
        {
            // TOWN.BIN 0x4B6A3F–0x4B6E8F.
            void Goodbye() => VivianTalk(vivian, 1, "You looked just fabulous on stage, {name}.\nSee you later.");
            void AskFon() => FonTalk(fon, "That's right.\nWould you consider becoming my stand-up partner?  Seriously.", Goodbye);

            VivianAsk(vivian, 1, "Ha, ha, ha, ha, ha...\nThat was good.",
                ("Great success!", () =>
                {
                    if (finishedShow)
                        VivianTalk(vivian, 1, "Seriously, you've got the knack for comedy.\nRight, Fon?", AskFon);
                    else
                        VivianTalk(vivian, 0, "Saying that it was a great success would be pushing it,\nbut as an amateur, you didn't give up.", Goodbye);
                }),
                ("That sucked!", () =>
                {
                    if (finishedShow)
                        VivianTalk(vivian, 0, "You're kidding.\nYou were just like a pro.\nRight, Fon?", AskFon);
                    else
                        VivianTalk(vivian, 0, "Yeah, you may be right.\nBut that's to be expected.\nYou were suddenly on stage with no preparation.", Goodbye);
                }));
        }
    }
}
