using System;
using UnityEngine;
using UnityEngine.InputSystem;
using AzureDreams.Core;

namespace AzureDreamsReimagined
{
    public sealed partial class TowerGameController
    {
        internal const string CherrlHealingQuestCompleted = "quest.cherrl.healing_herb_delivered";
        internal const string WreathFruitAvailable = "home.wreath_pita_available";
        [Serializable] private sealed class MonsterBookPage { public int number; public string name, description, portrait; }
        [Serializable] private sealed class MonsterBook { public MonsterBookPage[] pages; }
        private const string WeedyPortrait = "Dialogue/Weedy_variant0_frame0";
        private const string WeedyBookOfferPortrait = "Dialogue/Weedy_variant1_frame0";
        private const string WeedyBookEyesClosed = "Dialogue/Weedy_variant1_frame1";
        private const string WeedyBookEyesClosedRetail = "Dialogue/Weedy_variant1_frame2";
        private const string WeedyBookEyesHalfClosed = "Dialogue/Weedy_variant1_frame3";
        private static readonly int[] WeedyBookBlinkDurations = { 96, 6, 16, 4 };
        private const int WreathFruitGivenFlag = 22; // sn_mam_pan_give
        private const int FirstHouseGoodsPurchaseFlag = 5321; // F_sb22_goods_first
        private const int PoolRequestAcceptedFlag = 1531; // F_sbs13_pad02
        private const int PoolInvitationFinishedFlag = 1533; // F_sbs13_pad04
        private const string WreathPortrait = "Dialogue/Wreath_variant0_frame0";
        private const string WreathPregnantPortrait = "Dialogue/Wreath_variant1_frame0";
        private const string WreathAmuletPortrait = "Dialogue/WreathBrokenAmulet";
        private const string WreathAmuletOriginalPortrait = "Dialogue/Wreath_variant2_frame0";
        private const string WreathBirthPortrait = "Dialogue/Wreath_variant3_frame0";
        private const string WreathHomecomingKey = StoryPrefix + "wreath.homecoming";
        private const int WreathBeldoVisionSeenFlag = 0x1389; // F_veldil_dungeon_deatta
        private enum WreathHomecoming { Unscheduled, Pending, Seen }
        private NPCController _wreathServiceSpeaker;
        private NPCController _weedyDialogueSpeaker;
        private MonsterBook _weedyBook;
        private bool _weedyReading;
        private bool _weedyBookIndexOpen;
        private int _weedyPage;
        private readonly int[] _weedyPageByNumber = new int[51];
        private Vector2 _weedyDescriptionScroll;
        private GUIStyle _weedyDescriptionStyle;
        private GUIStyle _weedyIndexHeadingStyle, _weedyIndexEntryStyle;

        // Reimagined addition: with the level 3 house (CurrentHomeRank 2) Weedy hands Koh one random
        // fruit the first time they talk after each tower run. EnterTower clears the key.
        internal const string WeedyFruitGivenKey = "home.weedy_fruit_given";
        private static readonly int[] WeedyFruitIds = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        private bool WeedyFruitGift(NPCController npc)
        {
            if (CurrentHomeRank < 2 || TownSaveVariables.GetBool(WeedyFruitGivenKey)) return false;
            if (_townInventory.TotalItems + FamiliarInventoryCount >= Inventory.SlotCapacity)
                return StoryTalk(npc, "Yup! I found a fruit for you, but your hands are full! Make some room, okay?", WeedyPortrait);
            int id = WeedyFruitIds[UnityEngine.Random.Range(0, WeedyFruitIds.Length)];
            var fruit = ItemSystem.CreateFloorItem((byte)id, ItemSystem.Kind.Fruit, (sbyte)(id <= 2 ? 40 : 0));
            _townInventory.AddDungeonItem(fruit);
            TownSaveVariables.SetBool(WeedyFruitGivenKey, true);
            PersistTownProgress();
            var entry = _townInventory.DungeonItems[_townInventory.DungeonItems.Count - 1];
            string name = InventoryItemName(entry);
            return StoryTalk(npc, "Yup! Yup! I picked this in the garden. It’s for you, {name}!", WeedyPortrait,
                () => StoryTalk(npc, $"(Received {name}!)", WeedyPortrait,
                    () => WeedyBookOffer(npc)));
        }

        // TOWN.BIN 0x3E677C–0x3E6852.
        private bool WeedyStory(NPCController npc) => WeedyFruitGift(npc) || WeedyBookOffer(npc);

        private bool WeedyBookOffer(NPCController npc)
        {
            return StoryAsk(npc, "Do you want to read my Monster Book?",
                WeedyBookOfferPortrait,
                ("Sure. Give me that cute book.", OpenWeedyBook),
                ("I’m too busy for that. Sorry.", null));
        }

        private void WeedyHomeReply(string english, Action next = null)
        {
            var weedy = FindStoryActor("weedy");
            if (!weedy || !weedy.gameObject.activeInHierarchy)
            {
                // Replies also occur during other visitors' scenes. Never drop a line
                // (or its continuation) because the resident is absent from that room.
                if (!_weedyDialogueSpeaker)
                {
                    var root = new GameObject("Weedy dialogue speaker");
                    root.transform.SetParent(transform, false);
                    var stats = root.AddComponent<CharacterStats>();
                    stats.characterId = "weedy";
                    stats.displayName = "Weedy";
                    _weedyDialogueSpeaker = root.AddComponent<NPCController>();
                    _weedyDialogueSpeaker.npcId = "weedy";
                    _generated.Add(root);
                }
                weedy = _weedyDialogueSpeaker;
            }
            StoryTalk(weedy, english, WeedyPortrait, next);
        }

        // TOWN.BIN 0x41C47A–0x41C4E3: every word sits on its own line of the same window ("Get up!" / "Yup!" /
        // "Up!" / "Pp!" / "p!" / "!"), each one preceded by Weedy's motion 0x1D (the arms-up hop, bank action_04)
        // and a wait; then a new page with the name token: "{name}! Yup!".
        private const string NL = "\n";
        private void WeedyWakeUpStory(NPCController npc)
        {
            StartCoroutine(WeedyWakeUpHops(npc, 6));
            StoryTalk(npc, "Get up!\nYup!\nUp!\nPp!\np!\n!", WeedyPortrait,
                () => StoryTalk(npc, "{name}! Yup!", WeedyPortrait));
        }

        private System.Collections.IEnumerator WeedyWakeUpHops(NPCController npc, int hops)
        {
            if (!npc) yield break;
            var view = npc.GetComponent<RetailTownResidentSpriteView>();
            Vector3 ground = npc.transform.position;
            for (int hop = 0; hop < hops && npc; hop++)
            {
                if (view) view.PlayClip("action_04");
                const float air = 0.3f;
                for (float t = 0f; t < air && npc; t += Time.unscaledDeltaTime)
                {
                    npc.transform.position = ground + Vector3.up * (0.28f * Mathf.Sin(t / air * Mathf.PI));
                    yield return null;
                }
                if (npc) npc.transform.position = ground;
                yield return new WaitForSecondsRealtime(0.12f);
            }
            if (view) view.ResumeLocomotion();
        }

        private int WeedyBookBlinkFrame()
        {
            int elapsed = Mathf.FloorToInt((Time.unscaledTime - _storyPortraitStarted) * 60f);
            return StoryPortraitFrame(WeedyBookBlinkDurations, elapsed);
        }

        private Texture2D WeedyBookDialoguePortrait()
        {
            int frame = WeedyBookBlinkFrame();
            if (AssetMode.IsReimagined) return StreamPortraitFrame(WeedyBookOfferPortrait, frame == 3 ? 1 : frame);
            var open = StreamPortrait(WeedyBookOfferPortrait);
            var closed = StreamPortrait(WeedyBookEyesClosed);
            // The existing HD closed-eye artwork matches retail frame 2.
            return frame == 2
                ? closed ?? open ?? StreamPortrait(WeedyBookEyesClosedRetail)
                : open;
        }

        private void DrawWeedyBookBlink(Texture2D portrait, Rect box)
        {
            if (AssetMode.IsReimagined || _storyPortraitPath != WeedyBookOfferPortrait ||
                Event.current.type != EventType.Repaint) return;
            var halfClosed = StreamPortrait(WeedyBookEyesHalfClosed);
            if (!portrait || !halfClosed || WeedyBookBlinkFrame() is not (1 or 3)) return;

            // Frames 1 and 3 share the same half-blink. Draw only the eye area from
            // the supplemental frame to retain the existing portrait's silhouette and alpha.
            DrawDialoguePortraitPatch(portrait, halfClosed, box, Rect.MinMaxRect(520f / 1024f, 560f / 1536f,
                880f / 1024f, 699f / 1536f));
        }

        private bool WreathSequence(NPCController npc, Action done, params string[] pages)
        {
            bool ShowPage(int index)
            {
                var english = pages[index];
                Action next = index + 1 < pages.Length ? () => { ShowPage(index + 1); } : done;
                return StoryTalk(npc, english, WreathPortrait, next);
            }
            return ShowPage(0);
        }

        private bool WreathStory(NPCController npc)
        {
            var reputation = TownReputation.Read();
            int entry = TownSaveVariables.GetInt(TownReputation.WakeEntryKey);
            var context = new TownHomeDialogueSelector.Context
            {
                Gold = _gold,
                Progress = reputation.HighestFloor,
                HouseQuery = CurrentHomeRank,
                EventState = entry != 0 ? 2 : 0,
                SelectionMode = entry != 0 ? 2 : 0,
                DispatchState = entry != 0 ? 1 : 0,
                SelectedEntry = entry,
                EnabledRecords = TownRetailStoryEventSelector.CountHomeHelpers(reputation),
                FamiliarA = _familiarActor.Species,
                FamiliarB = _bagFamiliars.Count > 0 ? _bagFamiliars[0].Species : 0
            };
            bool HasFlag(int flag) => flag switch
            {
                WreathFruitGivenFlag => !TownSaveVariables.GetBool(WreathFruitAvailable),
                FirstHouseGoodsPurchaseFlag => reputation.IsFlagSet(flag) ||
                    Array.Exists(GeneralStock, item => GeneralStoreOwned(item.Id) > 0),
                PoolRequestAcceptedFlag => reputation.IsFlagSet(flag) || TownSaveVariables.GetBool(PoolRequestSeen),
                PoolInvitationFinishedFlag => reputation.IsFlagSet(flag) || PoolRestored,
                _ => reputation.IsFlagSet(flag)
            };
            uint address = TownHomeDialogueSelector.Select(context, HasFlag, reputation.ApplyOneTimeFlagOperation);
            TownSaveVariables.SetString("dialogue.wreath.retail_text_address", address.ToString("X8"));
            TownSaveVariables.Save();

            // TOWN.BIN 0x3E5000, loaded at 0x80016000. Each pair is a
            // message page, and the selected address owns its own ending.
            switch (address)
            {
                case 0x8001602A or 0x80016359 when PendingWreathHomecoming:
                    return WreathHomecomingConversation(npc);
                case 0x80016359: return WreathServices(npc, WreathServicePrompt.Depart);
                case 0x800164CC:
                    return StoryAsk(npc, "What? You're buying something for the house?", WreathPortrait,
                        ("Yes I am.", () => WreathSequence(npc, null,
                            "You've made my day.",
                            "Well, let's see.",
                            "Why don't you go out to the town and browse through the stores to see what you can get.",
                            "It would be great if you could get something that everyone could use, like a TV or refrigerator, but within a price range you're comfortable with.")),
                        ("I'm buying it for my own use.", () => WreathSequence(npc, null,
                            "Is that so.\nHmm...",
                            "You've become so cold hearted. Oh, Guy.",
                            "What did I do wrong in bringing up this child? Whew!")));
                case 0x8001688A:
                    return WreathSequence(npc, null,
                        "Good morning. {name}.",
                        "Until now, every time you went on an adventure, you have had to sell all items you could not take with you, right?",
                        "Well if you had a carpenter expand your house so that it had a larger storage space, you could store your items there.",
                        "Every storage room you add, the more items you would be able to store.",
                        "Also, think of all that extra space you would have for everyone to relax!",
                        "Well, what do you think?");
                case 0x80016BCF:
                case 0x80016C24:
                case 0x80016C77:
                case 0x80016CCE:
                case 0x80016D77:
                    var page = address switch
                    {
                        0x80016BCF => "Nico is a tremendous help to the house.",
                        0x80016C24 => "Fur is a tremendous help to the house.",
                        0x80016C77 => "Selfi is a tremendous help to the house.",
                        0x80016CCE => "Mia is a tremendous help to the house.",
                        _ => "Come on, {name}.\nAll these girlfriends, I've got to keep a closer eye on you."
                    };
                    return WreathSequence(npc, () =>
                    {
                        TownSaveVariables.SetInt(TownReputation.WakeEntryKey, 0);
                        TownSaveVariables.Save();
                        WreathDepartureChoice(npc, afterHelper: true);
                    }, page);
                case 0x80016E0C:
                    return WreathSequence(npc, null,
                        "{name}.",
                        "Thanks to you, {name}, the house has become a much more comfortable place to live in.",
                        "Once again, thank you very much.",
                        "It might be good to spend the money you've saved on the town.",
                        "Why not talk to the bishop about it?",
                        "As I recall, the bishop is a very kind person, always looking out for other people.",
                        "As a result, he hasn't done a thing about the temple...",
                        "It might be a good thing to make the temple look more impressive.");
                case 0x80017152:
                    return WreathSequence(npc, null,
                        "By the way, Mr. Issac, who lives in front of the pond, just dropped by.",
                        "He seemed to be somewhat troubled.",
                        "{name}, could you not talk to him and find out what's on his mind?");
                case 0x800172A3:
                    return WreathSequence(npc, null,
                        "Could you not talk to Mr. Issac to see what's on his mind?",
                        "Mr. Issac lives by the fields where there is a windmill, south of the city.",
                        "Do you know where it is?");
                case 0x800173E4:
                    return WreathSequence(npc, null,
                        "Oh, I've got something to tell you.",
                        "You know Wotta who manages the Woogie Woogie Pool?",
                        "Well, he was telling me that he needed to talk to you.");
                case 0x80017501:
                    return WreathSequence(npc, null,
                        "Have you been to the Woogie Woogie Pool?",
                        "Wotta was looking for you.");
                default: return WreathDepartureChoice(npc);
            }
        }

        private static bool PendingWreathHomecoming =>
            TownSaveVariables.GetInt(WreathHomecomingKey) == (int)WreathHomecoming.Pending;

        private static void ScheduleWreathHomecoming()
        {
            if (TownSaveVariables.GetInt(WreathHomecomingKey) == (int)WreathHomecoming.Unscheduled)
                TownSaveVariables.SetInt(WreathHomecomingKey, (int)WreathHomecoming.Pending);
        }

        // TOWN.BIN 0x42884D–0x428E08. Koh can ask about selling items or simply greet Wreath.
        private bool WreathHomecomingConversation(NPCController npc)
        {
            void Finish()
            {
                TownSaveVariables.SetInt(WreathHomecomingKey, (int)WreathHomecoming.Seen);
                PersistTownProgress();
            }

            void ExplainSafe()
            {
                int capacity = HomeStorageCapacity;
                if (capacity > 10)
                {
                    string thanks = capacity == 60
                        ? "Thanks to you, {name}, the house is a lot bigger,"
                        : "Thanks to you, {name}, the house has a lot more space,";
                    WreathSequence(npc, Finish,
                        $"{thanks} and now you can leave up to {capacity} items in our home safe.",
                        "If there are items you want to keep aside, leave them with me, and I’ll keep them in the safe.");
                    return;
                }
                WreathSequence(npc, Finish,
                    "If you’re not taking items to the tower, you can always leave them with me.",
                    "I’ll keep them in the safe. You can leave up to 10 items in our home safe.");
            }

            return StoryAsk(npc, "Oh hi, {name}.", WreathPortrait,
                ("I’m home.", () => StoryTalk(npc, "You must be tired, get some sleep.", WreathPortrait, ExplainSafe)),
                ("I’m selling some items.", () => WreathSequence(npc, ExplainSafe,
                    "Of course, because you can only take up to five items and familiars with you when entering the tower.",
                    "Go to the general store and sell everything you don’t need.",
                    "You must be tired, get some sleep.")));
        }

        private void WreathWakeUpStory(NPCController npc, bool survived)
        {
            if (!survived)
            {
                // TOWN.BIN 0x41C137–0x41C402.
                WreathSequence(npc, () => WeedyHomeReply("Get up!" + NL + "Yup!" + NL + "Up!" + NL + "Pp!" + NL + "p!" + NL + "!",
                        () => WeedyHomeReply("{name}! Yup!")),
                    "Oh, you’re up. You don’t need to feel you should get up yet.",
                    "It seems that you’re pushing yourself awfully lately. But you never tell me anything unless you really wanted to, isn’t that right?",
                    "That’s fine, you’re a grown man now.",
                    "But at the same time, don’t do anything to bring tears to those who care about you. You need to take better care of yourself.",
                    "Tell me if you plan to go somewhere.");
                return;
            }
            if (TownRetailScriptFlags.CreatePersistent().IsFlagSet(WreathBeldoVisionSeenFlag) &&
                !TownSaveVariables.GetBool(BeldoClearedKey))
            {
                // TOWN.BIN 0x41B085–0x41B14D.
                WreathSequence(npc, null,
                    "Well, you’re up!",
                    "Aren’t you working yourself too hard recently? You can take it easier, you know.",
                    "Tell me if you plan to go somewhere.");
                return;
            }
            if (TownSaveVariables.GetBool(BeldoClearedKey))
            {
                // TOWN.BIN 0x415871–0x415A44.
                WreathSequence(npc, () => WeedyHomeReply("It’s always the same."),
                    "You’re up! You don’t need to be up so early.",
                    "What? Are you going to the tower?",
                    "You can’t get your mind away from the tower, can you?",
                    "You seem like you’ve grown up...",
                    "Yet on the other hand you’re still like a kid.",
                    "Here you are.",
                    "Go do you’re best!");
                return;
            }

            // TOWN.BIN 0x3E658F–0x3E6732.
            WreathSequence(npc, null,
                "You’re up! You don’t need to be up so early.",
                "What? Are you going to the tower?",
                "You can’t get your mind away from the tower, can you?",
                "You seem like you’ve grown up, yet on the other hand you’re still like a kid.",
                "Here you are. Go do you’re best!");
        }

        private bool WreathDepartureChoice(NPCController npc, bool afterHelper = false) =>
            StoryAsk(npc, afterHelper ? "What is it?  Are you going to the Tower?" : "Are you heading out for the tower already?", WreathPortrait,
                ("I'm off to the tower.", () => WreathOfferFruit(npc)),
                ("I've got a favor to ask.", () => WreathServices(npc, WreathServicePrompt.Favor)),
                ("I'm not leaving yet.", () =>
                    StoryTalk(npc, "Tell me when you're ready to leave.", WreathPortrait)));

        private void WreathOfferFruit(NPCController npc)
        {
            if (!TownSaveVariables.GetBool(WreathFruitAvailable) ||
                _townInventory.TotalItems + FamiliarInventoryCount >= Inventory.SlotCapacity)
            {
                WreathFarewell(npc);
                return;
            }
            StoryTalk(npc, "Then take this with you.", WreathPortrait, () =>
            {
                _townInventory.AddDungeonItem(ItemSystem.CreateFloorItem(ItemSystem.Id.PitaFruit, ItemSystem.Kind.Fruit, 40));
                TownSaveVariables.SetBool(WreathFruitAvailable, false);
                PersistTownProgress();
                StoryTalk(npc, "(A Pita Fruit is received!)", WreathPortrait);
            });
        }

        private void WreathFarewell(NPCController npc) => StoryTalk(npc, "Take care.", WreathPortrait);

        private enum WreathServicePrompt { Favor, Depart, Repeat }

        private bool WreathServices(NPCController npc, WreathServicePrompt prompt)
        {
            bool repeat = prompt == WreathServicePrompt.Repeat;
            string cancel = prompt switch
            {
                WreathServicePrompt.Repeat => "No, there's nothing more.",
                WreathServicePrompt.Depart => "I'm off.",
                _ => "No, it's nothing."
            };
            return StoryAsk(npc, repeat ? "Is there anything else?" : "What is it?", WreathPortrait,
                ("Open the safe for me.", () =>
                    WreathSequence(npc, () =>
                    {
                        _wreathServiceSpeaker = npc;
                        OpenHomeStorage(fromWreath: true);
                    },
                    "Oh, you're going to transfer items in and out of it, right?")),
                ("Sell Items", () =>
                {
                    _wreathServiceSpeaker = npc;
                    _wreathItemSale = true;
                    SetBarryShopPage(BarryShopPage.Sell);
                }),
                ("SAVE DATA", () =>
                {
                    _wreathServiceSpeaker = npc;
                    OpenSaveSlots(false);
                }),
                (cancel, () =>
                {
                    if (prompt == WreathServicePrompt.Depart) WreathFarewell(npc);
                    else StoryTalk(npc, "Is that so.", WreathPortrait);
                }));
        }

        private void ReturnToWreathServices()
        {
            var speaker = _wreathServiceSpeaker;
            _wreathServiceSpeaker = null;
            if (speaker && HouseIndex >= 0) WreathServices(speaker, WreathServicePrompt.Repeat);
        }

        private void ResetWeedyBook()
        {
            _weedyReading = false;
        }

        private bool HandleWeedyBookInput()
        {
            if (!_weedyReading) return false;
            if (_cancel?.WasPressedThisFrame() == true)
            {
                PlayRetailSound(RetailSfx.Cancel);
                if (_weedyBookIndexOpen) ResetWeedyBook();
                else _weedyBookIndexOpen = true;
            }
            else if (_weedyBookIndexOpen)
            {
                if (_interact?.WasPressedThisFrame() == true) OpenWeedyBookEntry(_weedyPage);
                else if (MenuDirectionPressed(1)) MoveWeedyIndexCursor(0, -1);
                else if (MenuDirectionPressed(2)) MoveWeedyIndexCursor(0, 1);
                else if (MenuDirectionPressed(3)) MoveWeedyIndexCursor(-1, 0);
                else if (MenuDirectionPressed(4)) MoveWeedyIndexCursor(1, 0);
            }
            else if (MenuDirectionPressed(3)) TurnWeedyPage(-1);
            else if (MenuDirectionPressed(4)) TurnWeedyPage(1);
            return true;
        }

        private void OpenWeedyBook()
        {
            if (_weedyBook == null)
            {
                var asset = AssetMode.Load<TextAsset>("Town/WeedyBook/pages");
                if (asset) _weedyBook = JsonUtility.FromJson<MonsterBook>(asset.text);
            }
            if (_weedyBook?.pages == null || _weedyBook.pages.Length == 0)
            { _message = "Weedy's book is unavailable."; return; }
            Array.Fill(_weedyPageByNumber, -1);
            for (int index = 0; index < _weedyBook.pages.Length; index++)
            {
                int number = _weedyBook.pages[index].number;
                if (number > 0 && number < _weedyPageByNumber.Length)
                    _weedyPageByNumber[number] = index;
            }
            _weedyReading = true;
            _weedyBookIndexOpen = true;
            SelectWeedyPage(Array.FindIndex(_weedyBook.pages, page => page.number is >= 1 and <= 50));
        }

        private void SelectWeedyPage(int index)
        {
            _weedyPage = Mathf.Clamp(index, 0, _weedyBook.pages.Length - 1);
            _weedyDescriptionScroll = Vector2.zero;
        }

        private void TurnWeedyPage(int direction)
        {
            int previous = _weedyPage;
            SelectWeedyPage(_weedyPage + direction);
            if (_weedyPage != previous) PlayRetailSound(RetailSfx.Cursor);
        }

        private void OpenWeedyBookEntry(int pageIndex)
        {
            SelectWeedyPage(pageIndex);
            _weedyBookIndexOpen = false;
            PlayRetailSound(RetailSfx.Confirm);
        }

        private void MoveWeedyIndexCursor(int horizontal, int vertical)
        {
            int number = _weedyBook.pages[_weedyPage].number;
            int column = number < 49 ? (number - 1) / 8 : (number - 49) * 2;
            int row = number < 49 ? (number - 1) % 8 : 8;
            // The last row has two entries, each spanning its genus group's columns.
            column += row == 8 ? 2 * horizontal : horizontal;
            row += vertical;
            if (column is < 0 or >= 6 || row is < 0 or > 8 || (row == 8 && column >= 4)) return;
            int destination = row == 8 ? 49 + column / 2 : 1 + column * 8 + row;
            int index = _weedyPageByNumber[destination];
            if (index < 0 || index == _weedyPage) return;
            SelectWeedyPage(index);
            PlayRetailSound(RetailSfx.Cursor);
        }

        private string WeedyBookEntryName(MonsterBookPage page) => page.number switch
        {
            9 => "Balloon",
            49 => "HiKewne",
            50 => "LazyFrog",
            _ => page.name
        };

        private string WeedyIndexEntryLabel(MonsterBookPage page)
        {
            // Only the page number and the monster name (the evolution page number in
            // parentheses after Dragon, Ifrit, Grineut... was removed on request).
            return $"{page.number:00} {WeedyBookEntryName(page)}";
        }

        private void DrawWeedyBookIndex(Rect panel, string title, string back)
        {
            _weedyIndexHeadingStyle ??= new GUIStyle(_bodyStyle) { alignment = TextAnchor.MiddleCenter };
            _weedyIndexEntryStyle ??= new GUIStyle(_bodyStyle) { fontSize = 12, alignment = TextAnchor.MiddleLeft };
            DrawInventoryText(new Rect(panel.x + 12f, panel.y + 10f, panel.width - 24f, 26f),
                title, _weedyIndexHeadingStyle);
            const float groupWidth = 192f, groupStride = 200f, columnWidth = 94f;
            const float cellHeight = 23f, rowStride = 26f;
            float left = panel.x + 14f;
            float top = panel.y + 66f;
            for (int group = 0; group < 3; group++)
            {
                float x = left + group * groupStride;
                string heading = group switch
                {
                    0 => "Fire",
                    1 => "Water",
                    _ => "Wind"
                };
                DrawInventoryText(new Rect(x, top - 28f, groupWidth, 24f), heading, _weedyIndexHeadingStyle);
                for (int column = 0; column < 2; column++)
                    for (int row = 0; row < 8; row++)
                        DrawWeedyIndexEntry(new Rect(x + column * (columnWidth + 4f),
                            top + row * rowStride, columnWidth, cellHeight), 1 + group * 16 + column * 8 + row);
            }
            float specialY = top + 8 * rowStride;
            DrawInventoryText(new Rect(left, specialY, groupWidth, 24f),
                "All", _weedyIndexHeadingStyle);
            DrawInventoryText(new Rect(left + groupStride, specialY, groupWidth, 24f),
                "Water", _weedyIndexHeadingStyle);
            DrawWeedyIndexEntry(new Rect(left, specialY + 25f, groupWidth, cellHeight), 49);
            DrawWeedyIndexEntry(new Rect(left + groupStride, specialY + 25f, groupWidth, cellHeight), 50);
            if (DrawInventoryButton(new Rect(panel.center.x - 76f, panel.yMax - 37f, 152f, 27f),
                "Close" + $" [{back}]"))
            {
                PlayRetailSound(RetailSfx.Cancel);
                ResetWeedyBook();
            }
        }

        private void DrawWeedyIndexEntry(Rect rect, int number)
        {
            int index = _weedyPageByNumber[number];
            if (index >= 0 && DrawInventoryButton(rect, WeedyIndexEntryLabel(_weedyBook.pages[index]),
                index == _weedyPage, _weedyIndexEntryStyle))
                OpenWeedyBookEntry(index);
        }

        private GUIStyle _weedyCounterStyle;

        private void DrawWeedyBook(float width, float height)
        {
            if (!_weedyReading) return;
            string title = "Weedy's Monster Book";
            string back = _cancel?.GetBindingDisplayString() ?? "Q";
            if (_weedyBookIndexOpen)
            {
                var panel = new Rect((width - 620f) * 0.5f, (height - 376f) * 0.5f, 620f, 376f);
                DrawHudPanel(panel);
                DrawWeedyBookIndex(panel, title, back);
                return;
            }
            var page = _weedyBook.pages[_weedyPage];
            var portrait = StreamPortrait("Book/" + page.portrait);
            var detail = new Rect((width - 508f) * 0.5f, (height - 324f) * 0.5f, 508f, 324f);
            DrawHudPanel(detail);
            // Title and page counter in separate boxes (one long string had to shrink to the edge).
            _weedyCounterStyle ??= new GUIStyle(_bodyStyle) { alignment = TextAnchor.MiddleRight };
            DrawInventoryText(new Rect(detail.x + 24f, detail.y + 17f, 360f, 26f), title, _bodyStyle);
            DrawInventoryText(new Rect(detail.x + 392f, detail.y + 17f, 92f, 26f),
                $"{page.number:00} / {_weedyBook.pages.Length}", _weedyCounterStyle);
            if (portrait) GUI.DrawTexture(new Rect(detail.x + 32f, detail.y + 63f, 156f, 156f), portrait, ScaleMode.ScaleToFit);
            DrawInventoryText(new Rect(detail.x + 209f, detail.y + 63f, 260f, 26f), WeedyBookEntryName(page), _bodyStyle);
            // Line by line without a GUI scroll view (its clip kept the description blurry). Same
            // font size as before (skin label), no padding between lines.
            _weedyDescriptionStyle ??= new GUIStyle(GUI.skin.label)
                { wordWrap = false, alignment = TextAnchor.UpperLeft, padding = new RectOffset(0, 0, 0, 0), clipping = TextClipping.Clip };
            var viewport = new Rect(detail.x + 209f, detail.y + 98f, 273f, 148f);
            _weedyDescriptionScroll.y = DrawScrollingParagraph("weedy", viewport, page.description,
                _weedyDescriptionStyle, _weedyDescriptionScroll.y);
            float buttonsY = detail.y + 261f;
            if (DrawInventoryButton(new Rect(detail.x + 34f, buttonsY, 125f, 32f), "Previous"))
                TurnWeedyPage(-1);
            if (DrawInventoryButton(new Rect(detail.x + 184f, buttonsY, 140f, 32f), "Index" + $" [{back}]"))
            {
                PlayRetailSound(RetailSfx.Cancel);
                _weedyBookIndexOpen = true;
            }
            if (DrawInventoryButton(new Rect(detail.x + 349f, buttonsY, 125f, 32f), "Next"))
                TurnWeedyPage(1);
        }
    }
}
