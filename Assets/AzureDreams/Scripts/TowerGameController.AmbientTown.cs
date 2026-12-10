using UnityEngine;

namespace AzureDreamsReimagined
{
    public sealed partial class TowerGameController
    {
        private const string FamilyHouse = "Interior_23_generic_house";
        private const string AuntPortrait = "Dialogue/Aunt_variant0_frame0";
        private const string GrandpaPortrait = "Dialogue/Grandpa_variant0_frame0";

        private static bool IsSeatedInteriorResident(string room, string id) =>
            (room == BarRoom && id is "bar_hunter_2" or "bar_hunter_3") ||
            (room == RestaurantRoom && id is "dar" or "bet" or "restaurant_hunter");

        private void SpawnAmbientInteriorResidents(string room)
        {
            switch (room)
            {
                case RhodesHouse:
                    if(!FindStoryActor("rhodes_butler"))
                    {
                        SpawnStoryResident("dar","rhodes_butler",T("Butler","Mordomo"),default);
                        var butler=FindStoryActor("rhodes_butler");
                        if(butler){butler.dialogueLines=System.Array.Empty<string>();butler.transform.rotation=Quaternion.LookRotation(Vector3.forward);}
                    }
                    break;
                case LibraryRoom:
                    foreach(var resident in new[]{("library_keeper",T("Librarian","Bibliotecário")),("library_reader_woman",T("Reader","Leitora")),("library_reader_man",T("Reader","Leitor"))})
                    {
                        if(FindStoryActor(resident.Item1)) continue;
                        SpawnStoryResident("dar",resident.Item1,resident.Item2,default);
                        var person=FindStoryActor(resident.Item1);
                        if(person)
                        {
                            person.dialogueLines=System.Array.Empty<string>();
                            person.transform.rotation=Quaternion.LookRotation(Vector3.back);
                            if(resident.Item1=="library_keeper")
                            {
                                // Chair behind the counter; (17.5, 11.5) is the planter.
                                person.transform.position = new Vector3(19.5f, 0f, 10.625f);
                                person.transform.rotation = Quaternion.LookRotation(Vector3.forward);
                                person.GetComponent<ActorLocomotionView>()?.Present(Vector3.forward, 0f, false);
                                if(person.TryGetComponent<RetailTownResidentSpriteView>(out var view)) view.SetSeated(true);
                                var depth=person.GetComponent<AzureDreamsReimagined.Rendering.ActorSpriteDepth>();
                                if(!depth) depth=person.gameObject.AddComponent<AzureDreamsReimagined.Rendering.ActorSpriteDepth>();
                                depth.SetSeated(true,new Vector3(0f,0f,.22f));
                            }
                        }
                    }
                    break;
                case BarRoom:
                    if (!OkamiBarClosed) SpawnRetailResident("bar_barten", "Barten", "Town/Residents/Barten");
                    break;
                case GymRoom:
                    SpawnGymResidents();
                    break;
                case FamilyHouse:
                    SpawnRetailResident("aunt", T("Aunt", "Tia"), "Title/AuntRain");
                    SpawnRetailResident("grandpa", T("Grandpa", "Vovô"), "Title/GrandpaRain");
                    break;
            }
        }

        private void SpawnRetailResident(string id, string name, string spritePath)
        {
            var sprite = AssetMode.Load<Sprite>(spritePath);
            if (!sprite) return;
            SpawnStoryResident(FindStoryResidentPrefab(id) ? id : "dar", id, name, default);
            var npc = FindStoryActor(id);
            if (npc && npc.TryGetComponent<RetailTownResidentSpriteView>(out _)) return;
            if (npc && npc.GetComponentInChildren<SpriteRenderer>(true) is { } renderer)
                renderer.sprite = sprite;
        }

        private bool TryAmbientInteriorDialogue(NPCController npc)
        {
            if(npc.npcId=="rhodes_butler" && StoryRoom==RhodesHouse)
            {
                const string met="dialogue.rhodes_butler.met";
                bool repeat=TownSaveVariables.GetBool(met);
                // Original speaker 0x50, TOWN.BIN 0x6D0009 / 0x6D0084.
                return StoryTalk(npc,
                    repeat ? "Hello Mr. {name}.\nMaster Ghosh and Miss Selfi are\nout again today." : "Hello Mr. {name}.\nMaster Ghosh and Miss Selfi are\npresently out.",
                    ()=>{TownSaveVariables.SetBool(met,true);PersistTownProgress();});
            }
            if (ArcadeResidentDialogue(npc)) return true;
            if (InRaceLobby && RacetrackResidentDialogue(npc)) return true;
            if (GymResidentDialogue(npc)) return true;
            if (CasinoResidentDialogue(npc)) return true;
            if(StoryRoom==LibraryRoom)
            {
                // Authored ambience until the retail library speaker scripts
                // are mapped; do not pass these off as extracted game dialogue.
                if(npc.npcId=="library_keeper") return StoryTalk(npc,
                    "Welcome to the library. You can learn about the tower and its monsters here. Please keep your voice down.");
                if(npc.npcId=="library_reader_woman") return StoryTalk(npc,
                    "I'm reading about the monsters in the tower. There is still so much to learn.");
                if(npc.npcId=="library_reader_man") return StoryTalk(npc,
                    "It's good to have a quiet place to read in Monsbaiya.");
            }
            int floor = TownReputation.Read().HighestFloor;
            return npc.npcId switch
            {
                "bar_barten" when StoryRoom == BarRoom => BartenDrinks(npc),
                "bar_hunter_1" when StoryRoom == BarRoom => BarHunterOne(npc, floor),
                "bar_hunter_2" when StoryRoom == BarRoom => BarHunterTwo(npc, floor),
                "bar_hunter_3" when StoryRoom == BarRoom => BarHunterThree(npc, floor),
                "okami" when StoryRoom == BarRoom => OkamiAmbientGreeting(npc),
                "nico_dad" when StoryRoom == NicoHouse => NicoFatherAmbient(npc),
                "aunt" when StoryRoom == FamilyHouse => AuntHouseDialogue(npc, floor),
                "grandpa" when StoryRoom == FamilyHouse => GrandpaHouseDialogue(npc),
                "coppe" or "dar" or "bet" or "restaurant_hunter" when StoryRoom == RestaurantRoom =>
                    RestaurantAmbientDialogue(npc),
                _ => false
            };
        }

        // TOWN.BIN 0x6A177D–0x6A1D8B.
        private bool BartenDrinks(NPCController npc) =>
            StoryAsk(npc, "Welcome Mr. {name}.\nWhat would you like today?",
                (T("I’ll have milk.", "Quero leite."), () => BartenServeDrink(npc, milk: true)),
                (T("I’ll have juice.", "Quero suco."), () => BartenServeDrink(npc, milk: false)),
                (T("I don’t want anything.", "Não quero nada."), () =>
                    StoryTalk(npc, "It couldn’t hurt to order something once in a while, could it?")));

        private void BartenServeDrink(NPCController npc, bool milk)
        {
            // The original price table at TOWN.BIN 0x6920D0 stores milk followed by juice.
            int price = milk ? 120 : 100;
            void Serve()
            {
                if (milk)
                    TownDialogueSequence(npc, null, null,
                        "(Gulp, gulp...)",
                        "The milk here is special. It goes down smooth because it’s not too thick, and the natural sweetness is just right.",
                        "(Gulp, gulp...)");
                else
                    TownDialogueSequence(npc, null, null,
                        "(Gulp, gulp...)",
                        "This should be popular because it’s squeezed in front of the customer.",
                        "As you see, it’s 100% freshly squeezed orange juice.",
                        "But I’m making no money on this, because you’re about the only one that orders orange juice in a bar.",
                        "(Gulp, gulp...)");
            }

            string english = milk ? $"(Glug, glug)\nHere you go.\nThat will be {price} G." : $"(Squirt, squirt)\nThat will be {price} G.";
            string portuguese = milk ? $"(Glug, glug)\nAqui está.\nSão {price} G." : $"(Espremer, espremer)\nSão {price} G.";
            StoryTalk(npc, english, () =>
                {
                    if (_gold < price)
                    {
                        StoryTalk(npc, "You say you have no money?\nThen it’s on me.\nDon’t tell the boss.", Serve);
                        return;
                    }
                    _gold -= price;
                    PersistTownProgress();
                    Serve();
                });
        }

        // TOWN.BIN 0x6A3FB2–0x6A49FC, actor 0x34.
        private bool BarHunterOne(NPCController npc, int floor)
        {
            if (floor >= 40)
                return TownDialogueSequence(npc, null, null,
                    "Yo!  So you’ve made it to the top level!",
                    "I knew all along that you could do it!",
                    "No wonder, you’re Guy’s kid... no, I’d say you’re a better monster tamer than Guy, why, you’re Beast Master {name}!",
                    "There, doesn’t that feel good?\nWell then, buy me a drink!");
            if (floor >= 20)
                return TownDialogueSequence(npc, null, null,
                    "Yo!  Rumors are you’ve made it all the way to level 20!",
                    "By the way, I remember something else Guy said.",
                    "Monsters that you release at the tower will not return to the hut.",
                    "In which case it would be a waste to release them for nothing.",
                    "It would be wise to fuse the monsters together at the hut.",
                    "Well?  Pretty useful information, yeah?",
                    "Why, fusion will also recover their magical powers.");
            if (floor >= 10)
                return TownDialogueSequence(npc, null, null,
                    "Yo!  How’re ya doin’!",
                    "I’ll tell ya something I heard from Guy, this incredible monster tamer.",
                    "There’s no need to bring out two familiars at the same time.",
                    "It might make fighting easier, but it will drain your magical powers twice as quickly.",
                    "What you must be careful about, though, is that monsters cannot increase their experience while in your pouch.");
            if (floor >= 5)
                return TownDialogueSequence(npc, null, null,
                    "Yo!  I hear you’ve finally made it up a few levels.",
                    "I gotta hand it to ya, still a kid and all, to make it that far.",
                    "I’ll give you this piece of advice as a gift.",
                    "Bomb traps will destroy all items in its vicinity, but rest assured that items cannot be destroyed by magic.");
            return TownDialogueSequence(npc, null, null,
                "Yo!  You’ve started going to the tower?",
                "Ha-ha-ha-ha-ha!  Y’all listen to that?",
                "He’s calling himself a hunter!\nYou could get yourself killed taking the tower too lightly.",
                "Well... we’ll educate you on what we’ve experienced.\nConsider yourself lucky!",
                "But we’re not going to repeat everything we say, so listen carefully.");
        }

        // TOWN.BIN 0x6A4BEA–0x6A536F, actor 0x35.
        private bool BarHunterTwo(NPCController npc, int floor)
        {
            if (floor >= 40)
                return StoryTalk(npc, "Hey!  You’re amazing!\nSo you got the Ultimate Egg! Let me see it next time you’re here.");
            if (floor >= 20)
                return TownDialogueSequence(npc, null, null,
                    "What is it, kid?\nIs it true that you’ve already made it past level 20!?",
                    "It’s no longer a dream, you just might get that Ultimate Egg on the top level!");
            if (floor >= 10)
                return TownDialogueSequence(npc, null, null,
                    "Have you heard about the monster den?",
                    "In the tower, it can suddenly start raining monsters, and before you know it, you have a monster den.",
                    "And they never said anything about it on the weather forecast!");
            if (floor >= 5)
                return TownDialogueSequence(npc, null, null,
                    "What is it, kid?\nI hear you’ve made it to the fifth level.",
                    "So you’ve got some abilities.\nBy the way...",
                    "Have you heard?  This is well known amongst us hunters, but apparently there is an [Ultimate Egg] on the top level!",
                    "I wonder what monster’s going to hatch out of that thing!?",
                    "Well it would be a dream of a dream for you to ever get that far.");
            return TownDialogueSequence(npc, null, null,
                "What is it, kid?",
                "You’re going to the tower!?\nHaw-haw-haw, the best joke I’ve heard all day.",
                "Well, here’s a piece of information.",
                "Medicinal herbs are cheaper at the weapons store than at the hospital. he-he-he.  (Not true)");
        }

        // TOWN.BIN 0x6A53CE–0x6A5DCC, actor 0x36.
        private bool BarHunterThree(NPCController npc, int floor)
        {
            if (floor >= 40)
                return StoryTalk(npc, "Howdy!\nI give up, you win.");
            if (floor >= 20)
                return TownDialogueSequence(npc, null, null,
                    "Howdy!\nWhy don’t I give you another piece of information today...",
                    "Be cautious of the meat that the monster Weadog has.",
                    "Your familiars consider it a delicacy.",
                    "Familiars with less magical abilities, in other words those that are hungry, will jump at the meat.",
                    "You’ve got to watch out for your familiars.");
            if (floor >= 10)
                return TownDialogueSequence(npc, null, null,
                    "Howdy!\nWhy don’t I give you another piece of information today...",
                    "When you find a trap using the Trap Lupe, the trap is still active. The device has to be terminated.",
                    "And to terminate it, you must keep swinging your weapon in front of the device.",
                    "Also, watch out for traps while you’re using the Trap Lupe.",
                    "Otherwise, all I can say is that terminating the activating device on the trap takes experience.");
            if (floor >= 5)
                return TownDialogueSequence(npc, null, null,
                    "Howdy!\nYou fighting more like a man now?",
                    "Well then, I’ll tell you something that you’d be wise to remember.",
                    "You can strengthen your sword by using items, but it will have no effect on any mixture magic.",
                    "On the other hand, although the cane cannot be strengthened, it can increase the power of mixture magic, as well as often having its own special powers.",
                    "... well, keep trying.");
            return TownDialogueSequence(npc, null, null,
                "Howdy!\nWhat, you’re a monster tamer!?",
                "Can’t you come up with a better joke?",
                "If you’re serious, you’d be better off talking to those guys at the Monster Shop for information on the monsters.",
                "Give it a try.");
        }

        // TOWN.BIN 0x6A7DCE–0x6A7F35. Quest conversations take priority.
        private bool OkamiAmbientGreeting(NPCController npc)
        {
            if (StoryStage("vivian") == 2) return VivianStory(npc);
            if (StoryStage("vivian") >= StoryComplete && !TownSaveVariables.GetBool(OkamiReopenedThanksKey))
                return StoryTalk(npc, "Welcome, {name}.");
            return StoryAsk(npc, "Welcome, {name}.\nLooking cute, as always.",
                (T("Would you cut that out.", "Dá pra parar com isso."), () =>
                    StoryAsk(npc, "Then what are you?",
                        (T("Tell me I’m awesome.", "Diga que eu sou incrível."), () =>
                            StoryTalk(npc, "he, he, now that’s cute.")),
                        (T("Tell me I’m handsome.", "Diga que eu sou bonito."), () =>
                            StoryTalk(npc, "he, he, now that’s cute.")))),
                (T("Thanks.", "Obrigado."), () => StoryTalk(npc, "he, he, now that’s cute.")));
        }

        // TOWN.BIN 0x66880C and 0x669C41–0x669E10.
        private bool NicoFatherAmbient(NPCController npc)
        {
            if (StoryStage("nico") is < NicoHouseGuard or > NicoHouseTalkSecond)
                return StoryTalk(npc, "Well hello!  {name}!");
            return StoryTalk(npc, "Nico has been acting a little strange lately.", () =>
                StoryAsk(npc, "Nico isn’t feeling well... did you guys have a fight or something?",
                    (T("Yes, we had a fight.", "Sim, brigamos."), () =>
                        StoryTalk(npc, "That’s what I suspected.\nHope you guys would make up soon.")),
                    (T("We did not have a fight.", "Nós não brigamos."), () =>
                        StoryTalk(npc, "Then I wonder what it could be...  It’s unusual for her to be under the weather like this."))));
        }

        // TOWN.BIN 0x66B80D–0x66BD76.
        private bool GrandpaHouseDialogue(NPCController npc)
        {
            const string met = "dialogue.grandpa.house_met";
            if (TownSaveVariables.GetBool(met))
                return StoryTalk(npc, "Ha ha!  Go get ’em!\nYoungsters now a days, they’re so pushy.", GrandpaPortrait);
            return TownDialogueSequence(npc, GrandpaPortrait, () =>
                {
                    TownSaveVariables.SetBool(met, true);
                    PersistTownProgress();
                },
                "Well!  If it isn’t {name}.",
                "I thought you was Guy comin’ in!\nYou look all fired up!");
        }

        private bool AuntHouseDialogue(NPCController npc, int floor)
        {
            const string met = "dialogue.aunt.house_met";
            if (TownSaveVariables.GetBool(met))
                return floor >= 5
                    ? TownDialogueSequence(npc, AuntPortrait, () => AuntMemories(npc),
                        $"Oh, wait a minute, {{name}}. I heard you’ve already made it to level {floor} at the tower.",
                        "You’re making adults look bad. I knew, though, that this kid was going to be something else.",
                        "Things at home also seem to be looking better;  things are looking positive, aren’t they {name}?",
                        "Keep out of trouble, and good luck.")
                    : StoryTalk(npc, "If there’s anything you need to know, ask the treasure hunters at the bar.\nI’m sure they’ll be helpful.", AuntPortrait, () => AuntMemories(npc));

            void Finish()
            {
                StoryTalk(npc, "Well, take care of yourself.", AuntPortrait, () =>
                {
                    TownSaveVariables.SetBool(met, true);
                    PersistTownProgress();
                    AuntMemories(npc);
                });
            }

            return TownDialogueSequence(npc, AuntPortrait, () =>
                    StoryAsk(npc, "By the way, do you know anything about the Dungeon?", AuntPortrait,
                        (T("Yes.", "Sim."), Finish),
                        (T("Not at all.", "Nada."), () => TownDialogueSequence(npc, AuntPortrait, Finish,
                            "You should talk to the treasure hunters for details on traps and things.",
                            "They hang out at the local bar, try them there.",
                            "You can be certain to always find them at either the bar or the market."))),
                "Oh my, you’re the son of Guy!\nWhat’s the matter!?",
                "To the tower?",
                "You’ve already reached that age?\nHey, you’ve grown big.",
                "I wish Guy could see you like this.");
        }

        private bool AuntMemories(NPCController npc) => StoryTalk(npc,
            "I lived in the west as a child, but these days I wouldn't live anywhere else. Monsbaya's true treasure is its people.",
            AuntPortrait, () => StoryAsk(npc,
                "This town brings back so many good memories. I have photos of everyone. Would you like to see them?", AuntPortrait,
                (T("Of course", "Claro"), OpenAuntGallery),
                (T("Maybe later", "Talvez mais Tarde"), null)));

        private void OpenAuntGallery() => OpenTownCollection(TitlePage.Gallery);

        // TOWN.BIN 0x569006–0x5696B6.
        private bool RestaurantAmbientDialogue(NPCController npc) => npc.npcId switch
        {
            "coppe" => CoppeRestaurantDialogue(npc),
            "dar" => TownDialogueSequence(npc, null, null,
                "It’s good, it’s good, it’s great.This is a great place.",
                "With this place, we don’t need any other restaurant."),
            "bet" => TownDialogueSequence(npc, null, null,
                "The food here is the best in Monsbaiya. Well, it’s the only restaurant in Monsbaiya.",
                "But I don’t like this place.",
                "Everything on the menu is delicious, so there’s no risk in ordering anything.",
                "As a gambler, the lack of risk is hard to take."),
            "restaurant_hunter" => StoryTalk(npc, "The food’s great and Patty’s got a great personality.\nThis is a superb store."),
            _ => false
        };

        private bool CoppeRestaurantDialogue(NPCController npc)
        {
            if (StoryStage("patty") < StoryComplete &&
                !TownRetailScriptFlags.CreatePersistent().IsFlagSet(PattyLoveFlag))
                return StoryTalk(npc, "Hi-ya {name}!\nMaking good food comes from the heart!");

            const string nextLineKey = "dialogue.coppe.patty_complete_next";
            int line = TownSaveVariables.GetInt(nextLineKey) & 1;
            return StoryTalk(npc,
                line == 0
                    ? "Your father was a great man and taught you well. I say that because my daughter seems to have grown fond of you. That makes me happy. You’re a good young man."
                    : "Know that you’re always welcome here. Be careful up in the tower. There are people here who care about you.",
                () =>
                {
                    TownSaveVariables.SetInt(nextLineKey, 1 - line);
                    PersistTownProgress();
                });
        }
    }
}
