using UnityEngine;
using AzureDreams.Core;

namespace AzureDreamsReimagined
{
    public sealed partial class TowerGameController
    {
        private const string PattyMeals = StoryPrefix + "patty.meals";
        private const string PattyAllMealsDay = StoryPrefix + "patty.allMealsDay";
        private const string PattyMealDue = StoryPrefix + "patty.mealDue";
        private const string PattyRouteVersion = StoryPrefix + "patty.routeVersion";
        private const int PattyLoveFlag = 5242;
        private const int PattyUnpaidMealFlag = 1003; // F_paty_kuinige
        // Keep the existing stage numbers for restaurant visits and saves.
        private const int PattyFirstMeal = 0;
        private const int PattySecondMeal = 1;
        private const int PattyChooseMeal = 2;
        private const int PattyGhoshScene = 3;
        private const int PattyFinalTalk = 4;
        private const int PattyOctopusMeal = 5;
        private const string PattyPortraitPrefix = "Dialogue/PattyRetail_variant";
        private static readonly int[][] PattyPortraitFrameDurations =
        {
            new[] { 96, 4, 8, 2 },
            new[] { 128, 4, 6, 32, 2, 2 },
            new[] { 128, 4, 48, 2 },
            new[] { 96, 4, 8, 2 },
            new[] { 2 }
        };
        private static readonly (string English, int Gold, string DescriptionEnglish)[] RestaurantMeals =
        {
            ("Rice", 20, "One order of rice, coming up."),
            ("Natto soy beans", 30, "One order Natto soy beans, coming up."),
            ("Hiyayakko tofu", 40, "One order Hiyayakko tofu, coming up."),
            ("Sandsand", 60, "One order Sandsand, coming up."),
            ("Zuroro cutlet", 70, "One order Zuroro cutlet, coming up."),
            ("Crystal curry", 80, "One order Crystal curry, coming up."),
            ("Spiral fried rice", 90, "One order Spiral fried rice, coming up."),
            ("Yakitori chicken", 100, "One order Yakitori chicken, coming up."),
            ("Fried Shining Prawn", 150, "One order Fried Shining Prawn, coming up."),
            ("Stewed Beef on Rice", 290, "One order Stewed Beef on Rice coming up."),
            ("Special", 300, "One order of the Special, coming up."),
            ("Red Sushi", 500, "One order Red Sushi, coming up."),
            ("Blue Sushi", 500, "One order Blue Sushi, coming up."),
            ("Yellow Sushi", 500, "One order Yellow Sushi, coming up."),
            ("Green Sushi", 500, "One order Green Sushi, coming up.")
        };
        private bool _pattyFinalScenePlaying;

        private static int[] PattyPortraitFrameDurationsFor(string portraitPath)
        {
            if (string.IsNullOrEmpty(portraitPath) ||
                !portraitPath.StartsWith(PattyPortraitPrefix, System.StringComparison.Ordinal) ||
                portraitPath.Length <= PattyPortraitPrefix.Length) return null;
            int variant = portraitPath[PattyPortraitPrefix.Length] - '0';
            return variant >= 0 && variant < PattyPortraitFrameDurations.Length ? PattyPortraitFrameDurations[variant] : null;
        }

        private static string PattyPortrait(int variant) =>
            $"{PattyPortraitPrefix}{Mathf.Clamp(variant, 0, PattyPortraitFrameDurations.Length - 1)}_frame0";

        private bool PattyTalk(NPCController npc, int portrait, string en, System.Action next = null) =>
            StoryTalk(npc, en, PattyPortrait(portrait), next);

        private bool PattyAsk(NPCController npc, int portrait, string en,
            params (string Label, System.Action Apply)[] choices) =>
            StoryAsk(npc, en, PattyPortrait(portrait), choices);

        private bool PattyStory(NPCController npc)
        {
            const string route = "patty";
            if (StoryRoom != RestaurantRoom) return false;
            int due = TownSaveVariables.GetInt(PattyMealDue);
            if (due > 0) return PattyOutstandingMeal(npc, due);
            int stage = PattyStage();
            if (stage == PattyFirstMeal) return PattyFirstSceneReady ? PattyFirstVisit(npc) : PattyRegularVisit(npc);
            if (stage == PattySecondMeal)
                return StoryNewDay(route) ? PattySecondVisit(npc) : PattyClosedVisit(npc);
            if (stage == PattyChooseMeal)
                return StoryNewDay(route) ? PattyThirdVisit(npc) : PattyRegularVisit(npc);
            if (stage == PattyOctopusMeal)
                return StoryNewDay(route) ? PattyOctopusVisit(npc) : PattyRegularVisit(npc);
            if (stage == PattyGhoshScene)
            {
                if (!StoryNewDay(route)) return PattyRegularVisit(npc);
                if (!_pattyFinalScenePlaying) StartCoroutine(PlayPattyFinalScene());
                return true;
            }
            if (stage == PattyFinalTalk)
                return PattySpecialVisit(npc);
            return PattyRegularVisit(npc);
        }

        // TOWN.BIN 0x56C61A–0x56C754.
        private bool PattyRegularVisit(NPCController npc) =>
            PattyVisitChoice(npc, 0, "Hello.  Can I help you?",
                () =>
                {
                    if (StoryStage("patty") >= StoryComplete) PattyMealAdvice(npc, () => PattyRegularMealMenu(npc));
                    else PattyTalk(npc, 0, "Really?  You want something to eat?\nThen please sit there.",
                        () => PattyRegularMealMenu(npc));
                },
                () => PattyTalk(npc, 0, "That’s what I thought."));

        // TOWN.BIN 0x56D519–0x56D624: Ghosh objects to sharing his table when already dining.
        private void PattyRegularMealMenu(NPCController patty)
        {
            var ghosh = FindStoryActor("patty_ghosh");
            if (!ghosh || !ghosh.gameObject.activeSelf) { OpenPattyMealMenu(patty); return; }
            BeginRestaurantGhoshMusic();
            void Menu() { EndRestaurantGhoshMusic(); OpenPattyMealMenu(patty); }
            StoryAsk(ghosh, "Don’t sit close to me.\nThis wonderful taste will be\nruined with your presence.", GhoshPortrait,
                ("Shut up.", () => GhoshIrritatedTalk(ghosh,
                    "Who are you telling to shut up!\nYou need your mouth washed\nwith soap!", Menu)),
                ("Don’t sit close to me too.", Menu));
        }

        private bool PattyMealAdvice(NPCController npc, System.Action next) =>
            PattyTalk(npc, 0, "You don’t have to show off by having anything expensive, just have what you really want, okay?", next);

        private bool PattyVisitChoice(NPCController npc, int portrait, string en,
            System.Action accept, System.Action decline) =>
            PattyAsk(npc, portrait, en,
                ("I’d like something to eat.", accept),
                ("No.", decline));

        private int PattyStage()
        {
            int stage = StoryStage("patty");
            if (TownSaveVariables.GetInt(PattyRouteVersion) >= 2) return stage;

            // Migrate saves made with the short-lived all-menu-items route.
            // Its final three states had different meanings from retail.
            int retailStage = stage switch
            {
                3 => PattyChooseMeal,
                4 => PattyGhoshScene,
                5 => PattyFinalTalk,
                _ => stage
            };
            TownSaveVariables.SetInt(StoryPrefix + "patty.stage", retailStage);
            TownSaveVariables.SetInt(PattyRouteVersion, 2);
            PersistTownProgress();
            return retailStage;
        }

        private bool PattyFirstVisit(NPCController npc)
        {
            PattySequence(npc, 0, () => PattyAsk(npc, 0, "Are you hungry? I'll make you something.",
                    ("Will you? Please!", () => PattyFirstMealMenu(npc)),
                    ("No, don’t bother.", () =>
                        PattyTalk(npc, 0, "If you say so..."))),
                "Hi {name}.\nWe’re closed today.",
                "My father has gone on a trip to the city of Haruka to stock up on food.",
                "My father still hasn't returned from his trip.");
            return true;
        }

        private bool PattyFirstSceneReady
        {
            get
            {
                int allMeals = (1 << RestaurantMeals.Length) - 1;
                if ((TownSaveVariables.GetInt(PattyMeals) & allMeals) != allMeals) return false;
                int completedDay = TownSaveVariables.GetInt(PattyAllMealsDay, -1);
                if (completedDay < 0)
                {
                    // Older saves have the meal mask but no completion date.
                    // Start their next-day wait now instead of triggering on entry.
                    TownSaveVariables.SetInt(PattyAllMealsDay, StoryDay);
                    TownSaveVariables.Save();
                    return false;
                }
                return StoryDay > completedDay;
            }
        }

        private bool PattyRestaurantClosed
        {
            get
            {
                int stage = PattyStage();
                return (stage == PattyFirstMeal && PattyFirstSceneReady) ||
                    (stage == PattySecondMeal && !StoryNewDay("patty"));
            }
        }

        // The later private scenes also take place without Koppe or the regular
        // customers. Ghosh is spawned explicitly by his dialogue sequences.
        private bool PattyAloneInRestaurant => PattyRestaurantClosed ||
            (PattyStage() is PattyChooseMeal or PattyOctopusMeal or PattyGhoshScene && StoryNewDay("patty")) ||
            PattyStage() == PattyFinalTalk;

        private bool PattyClosedVisit(NPCController npc)
        {
            PattySequence(npc, 0, null,
                "Hi {name}.\nWe’re closed today.",
                "My father still hasn't returned from his trip.");
            return true;
        }

        private void PattyFirstMealMenu(NPCController npc) =>
            PattyAsk(npc, 0, "Let's see, what should I make.",
                ("I’ll tell you what I’d like.", () => PattySpecialtyMenu(npc)),
                ("Anything would be fine.", () =>
                    PattyTalk(npc, 1, "I can’t stand people who can’t make up their minds.", () => PattySpecialtyMenu(npc))));

        private void PattySpecialtyMenu(NPCController npc) =>
            PattyAsk(npc, 0, "What would you like?",
                ("Deep Fried Prawns", () => PattySequence(npc, 0,
                    () => ServePattyFirstMeal(npc, 8),
                    "I’m glad you chose Deep Fried Prawns.\nI’m pretty good at making this.",
                    "Just wait a moment.")),
                ("Crystal curry", () =>
                    PattyTalk(npc, 0, "Okay, curry it is.", () => ServePattyFirstMeal(npc, 5))),
                ("Spiral fried rice", () =>
                    PattyTalk(npc, 0, "Okay, fried rice it is.",
                        () => ServePattyFirstMeal(npc, 6))));

        private void ServePattyFirstMeal(NPCController npc, int dish)
        {
            // The first meal is prepared privately while Koppe is away.
            AdvanceTownStory("patty", PattySecondMeal);
            PattyTalk(npc, 0, "I'm almost done, can you wait at the table?", () => BeginRestaurantMeal(npc, dish,
                    () => ShowRestaurantDishDescription(npc, dish, () => PattyFirstMealAfter(npc))));
        }

        // TOWN.BIN 0x56E6CE–0x56EB54.
        private bool PattySecondVisit(NPCController npc) =>
            PattyVisitChoice(npc, 0, "Hi {name}.\nWelcome.",
                () => PattySequence(npc, 0, () => PattySecretInterruption(npc),
                    "Please be seated here.",
                    "{name}, don’t tell anybody about the other day."),
                () => PattyTalk(npc, 0, "Oh, that’s too bad."));

        private void PattySecretInterruption(NPCController npc)
        {
            void DiscussSecret() => PattyTalk(npc, 0,
                "That’s right!  {name}, you and I have a secret that only we know about.", () =>
                PattyAsk(npc, 0, "That means we’ve got a secret relationship, what shall we do?",
                    ("What do you mean?", () => PattySecretMealMenu(npc)),
                    ("Let’s take good care of it!", () => PattySecretMealMenu(npc))));
            var ghosh = FindPattyGhosh();
            if (!ghosh) { DiscussSecret(); return; }
            GhoshSequence(ghosh, () => { EndRestaurantGhoshMusic(); PattyTalk(npc, 0, "Huh...", DiscussSecret); },
                "What, what’s that?\nPatty, it would be bad luck to share a secret with this guy.",
                "You just concentrate on how you can show your love to me.");
        }

        private void PattySecretMealMenu(NPCController npc) =>
            PattyTalk(npc, 0, "This is exciting.",
                () => OpenPattyMealMenu(npc, PattyChooseMeal,
                    prompt: "Well, what would you like to eat today?"));

        // TOWN.BIN 0x56EBBA–0x56F55D.
        private bool PattyThirdVisit(NPCController npc) =>
            PattyVisitChoice(npc, 0, "Oh, hi {name}.",
                () => PattyTalk(npc, 0, "Please be seated here.",
                    () => PattyPersonalOrderScene(npc)),
                () => PattyTalk(npc, 0, "Aww, that’s a pity.\nWell come again."));

        private void PattyPersonalOrderScene(NPCController npc)
        {
            void AskPattyToCook() => PattyAsk(npc, 0, "I know!  {name}, do you mind if I prepared your order?",
                ("I’d love that!", () => PattyTalk(npc, 0,
                    "Oh great!  It may not be as tasty as what my father makes, but I’ll do my best.",
                    () => OpenPattyMealMenu(npc, PattyOctopusMeal, prompt: "So what do you want?"))),
                ("Leave me with my meal.", () => PattyTalk(npc, 0,
                    "I guess you’re right.  You are paying for this.  Well, please enjoy what my father made.",
                    () => OpenPattyMealMenu(npc, prompt: "And what will it be."))));
            var ghosh = FindPattyGhosh();
            if (!ghosh) { AskPattyToCook(); return; }
            GhoshTalk(ghosh, "Yes!  The food prepared by Patty is the best!", () =>
                PattyTalk(npc, 0, "Actually, the food is prepared by my father...", () =>
                    GhoshSequence(ghosh, () => { EndRestaurantGhoshMusic(); PattyTalk(npc, 0, "R...Really?", AskPattyToCook); },
                        "Oh, well your love for me is absorbed by the food when you bring it to me.",
                        "This great taste is the taste of your love, and therefore it is the same as if you had",
                        "prepared it yourself.")));
        }

        // 0x56F5DC and 0x56F6D7 select IMG_BPATY_L for this meal.
        private bool PattyOctopusVisit(NPCController npc) =>
            PattyVisitChoice(npc, 3, "Hi {name}!",
                () => PattySequence(npc, 3, () => OpenPattyMealMenu(npc, PattyGhoshScene, 3),
                    "Please be seated here.",
                    "{name}...",
                    "You seem much tougher and stronger compared to before you went to the tower.",
                    "Although from the outside, you haven’t changed much...\nEat lots today now."),
                () => PattyTalk(npc, 3, "Aww.  Recently, I’ve wanted to make something for you so badly, {name}."));

        private void PattySequence(NPCController npc, int portrait, System.Action done,
            params string[] lines)
        {
            void ShowLine(int index)
            {
                if (index >= lines.Length)
                {
                    done?.Invoke();
                    return;
                }
                PattyTalk(npc, portrait, lines[index],
                    () => ShowLine(index + 1));
            }
            ShowLine(0);
        }

        private bool OpenPattyMealMenu(NPCController npc, int advance = 0, int portrait = 0, string prompt = null)
        {
            var choices = new (string Label, System.Action Apply)[RestaurantMeals.Length + 1];
            for (int i = 0; i < RestaurantMeals.Length; i++)
            {
                int mealIndex = i;
                var meal = RestaurantMeals[i];
                bool ordered = (TownSaveVariables.GetInt(PattyMeals) & (1 << i)) != 0;
                string status = ordered ? " (Tried)" : string.Empty;
                choices[i] = ($"{meal.English}{status}  ·  {meal.Gold} G",
                    () => BuyPattyMeal(npc, mealIndex, advance, portrait));
            }
            choices[^1] = ("Leave", () =>
                PattyTalk(npc, portrait, "Are you going home?"));
            string line = prompt ?? "What would you like?";
            return PattyAsk(npc, portrait, line, choices);
        }

        private void BuyPattyMeal(NPCController npc, int index, int advance = 0, int portrait = 0)
        {
            var meal = RestaurantMeals[index];
            // Story meals still advance at the order. Ordinary meals go
            // through the original post-meal bill, even if dialogue is closed.
            if (advance > 0 && _gold < meal.Gold)
            {
                PattyTalk(npc, portrait, "You don’t have enough gold for that dish.", () => OpenPattyMealMenu(npc, advance, portrait));
                return;
            }
            if (TownSaveVariables.GetInt(PattyMealDue) > 0) return;
            int mask = TownSaveVariables.GetInt(PattyMeals) | (1 << index);
            TownSaveVariables.SetInt(PattyMeals, mask);
            int allMeals = (1 << RestaurantMeals.Length) - 1;
            if ((mask & allMeals) == allMeals && TownSaveVariables.GetInt(PattyAllMealsDay, -1) < 0)
                TownSaveVariables.SetInt(PattyAllMealsDay, StoryDay);
            if (advance > 0)
            {
                _gold -= meal.Gold;
                AdvanceTownStory("patty", advance);
            }
            else
            {
                TownSaveVariables.SetInt(PattyMealDue, meal.Gold);
                PersistTownProgress();
            }
            System.Action afterServe = advance switch
            {
                PattySecondMeal => () => ShowRestaurantDishDescription(npc, index, () => PattyFirstMealAfter(npc)),
                PattyChooseMeal => () => PattyTalk(npc, 0, "Here you go, enjoy.",
                    () => ShowRestaurantDishDescription(npc, index, null)),
                PattyOctopusMeal => () => ShowRestaurantDishDescription(npc, index, () => PattyThirdMealAfter(npc)),
                PattyGhoshScene => () => ShowRestaurantDishDescription(npc, index, () => PattyOctopusMealAfter(npc)),
                _ => () => PattyTalk(npc, 0, "Here you are.",
                    () => ShowRestaurantDishDescription(npc, index, () => PattyRegularMealAtTable(npc, index, meal.Gold)))
            };
            PattyTalk(npc, portrait, meal.DescriptionEnglish,
                () => BeginRestaurantMeal(npc, index, afterServe));
        }

        // TOWN.BIN 0x56CEBD–0x56D0E2.
        private void PattyRegularMealAtTable(NPCController npc, int mealIndex, int due)
        {
            var present = FindStoryActor("patty_ghosh");
            var ghosh = !PattyAloneInRestaurant &&
                (!_pattyCheapMealGhoshSeen || (present && present.gameObject.activeSelf))
                ? FindPattyGhosh() : null;
            if (!ghosh) { PattyBill(npc, due); return; }

            _pattyCheapMealGhosh = ghosh;
            if (_pattyCheapMealGhoshSeen)
            {
                PattyMealGhoshReaction(npc, ghosh, due, mealIndex);
                return;
            }
            _restaurantMealAnimating = true;
            _restaurantMealRoutine = StartCoroutine(PlayPattyCheapMealGhoshEntrance(npc, ghosh, due, mealIndex));
        }

        private System.Collections.IEnumerator PlayPattyCheapMealGhoshEntrance(NPCController patty, NPCController ghosh, int due, int mealIndex)
        {
            var door = HomeEntry(_interior);
            ghosh.transform.position = RetailTownActorPosition(door, 0f);
            yield return WalkPattyGhosh(ghosh, RestaurantDoorAisle(door));
            yield return WalkPattyGhosh(ghosh, new Vector3(18f, 0f, 13.4f));
            _restaurantMealRoutine = null;
            _restaurantMealAnimating = false;
            if (!patty || StoryRoom != RestaurantRoom) yield break;
            if (!ghosh || !_player) { PattyBill(patty, due); yield break; }

            ghosh.GetComponent<ActorLocomotionView>()?.Present(_player.transform.position - ghosh.transform.position, 0f, false);
            _pattyCheapMealGhoshSeen = true;
            GhoshTalk(ghosh, "{name}?  It’s you.\nFancy meeting you here.\nBy the way...",
                () => PattyMealGhoshReaction(patty, ghosh, due, mealIndex));
        }

        private void PattyMealGhoshReaction(NPCController patty, NPCController ghosh, int due, int mealIndex)
        {
            void Done()
            {
                EndRestaurantGhoshMusic();
                _pattyCheapMealGhosh = null;
                PattyBill(patty, due);
            }
            if (mealIndex <= 2) { PattyCheapMealGhoshDialogue(patty, ghosh, due); return; }
            if (mealIndex == 10)
            {
                GhoshTalk(ghosh, "Hm!  For once you’re ordering\nsomething decent.", Done);
                return;
            }
            if (mealIndex >= 11)
            {
                GhoshIrritatedTalk(ghosh, "Wha..., you couldn’t possibly\nknow the quality of it’s taste.\nDarn!", () =>
                    {
                        _restaurantMealAnimating = true;
                        _restaurantMealRoutine = StartCoroutine(PlayPattyCheapMealGhoshExit(patty, ghosh, due));
                    });
                return;
            }
            StoryAsk(ghosh, "What you’re having suits you\nbetter.", GhoshPortrait,
                ("You only consider the price.", () =>
                    GhoshIrritatedTalk(ghosh, "What!?  Are you suggesting\nthat I don’t know what this\ntastes like!?  What an insult!", Done)),
                ("Did you ever taste it?", () => GhoshSequence(ghosh, Done,
                    "Well, it’s got this nice\ngentle taste that...",
                    "No, no, no, I’ve never had\nsuch thing in my life.")));
        }

        private void PattyCheapMealGhoshDialogue(NPCController npc, NPCController ghosh, int due)
        {
            StoryAsk(ghosh, "Can humans eat that?", GhoshPortrait,
                ("It’s good, you want some?", () =>
                    GhoshTalk(ghosh, "How could I possibly put that\nin my mouth?", () =>
                        {
                            EndRestaurantGhoshMusic();
                            _pattyCheapMealGhosh = null;
                            PattyBill(npc, due);
                        })),
                ("Patty, listen to this guy.", () =>
                {
                    var view = ghosh.GetComponent<ActorLocomotionView>();
                    view?.Present(npc.transform.position - ghosh.transform.position, 0f, false);
                    GhoshTalk(ghosh, "Ah, no.\nI’m not implying anything\nagainst the restaurant food...", () =>
                            PattyTalk(npc, 1, "... Will you please leave!", () =>
                            {
                                view?.Present(_player.transform.position - ghosh.transform.position, 0f, false);
                                GhoshIrritatedTalk(ghosh, "Darn!  {name},\nI’ll get back at you for this!", () =>
                                    {
                                        _restaurantMealAnimating = true;
                                        _restaurantMealRoutine = StartCoroutine(PlayPattyCheapMealGhoshExit(npc, ghosh, due));
                                    });
                            }));
                }));
        }

        private System.Collections.IEnumerator PlayPattyCheapMealGhoshExit(NPCController patty, NPCController ghosh, int due)
        {
            EndRestaurantGhoshMusic();
            var door = HomeEntry(_interior);
            yield return WalkPattyGhosh(ghosh, RestaurantDoorAisle(door));
            yield return WalkPattyGhosh(ghosh, door);
            DismissPattyCheapMealGhosh();
            _restaurantMealRoutine = null;
            _restaurantMealAnimating = false;
            if (patty && StoryRoom == RestaurantRoom) PattyBill(patty, due);
        }

        private static Vector3 RestaurantDoorAisle(Vector3 door) => new Vector3(18f, 0f, door.z - 1f);

        private System.Collections.IEnumerator WalkPattyGhosh(NPCController ghosh, Vector3 destination)
        {
            if (!ghosh) yield break;
            var target = RetailTownActorPosition(destination, 0f);
            yield return PlayStoryWalk(ghosh, target, Mathf.Max(.25f, Vector3.Distance(ghosh.transform.position, target) / 3f));
        }

        // TOWN.BIN 0x56CA36–0x56CC74 and 0x57010D–0x5702C1.
        private void PattyBill(NPCController npc, int due) =>
            PattyAsk(npc, 0, $"The bill comes to {due}G.",
                ("I’m paying.", () =>
                {
                    if (PayPattyBill(due)) PattyTalk(npc, 0, "Thank you very much.");
                    else PattyWashDishes(npc);
                }),
                ("I don’t have that much.", () => PattyWashDishes(npc)),
                ("I’m running away.", () =>
                {
                    TownRetailScriptFlags.CreatePersistent().SetBit(PattyUnpaidMealFlag);
                    PersistTownProgress();
                    PattyTalk(npc, 1, "Hey! Wait!", () =>
                        StartCoroutine(PlayRestaurantBillEscape()));
                }));

        private bool PattyOutstandingMeal(NPCController npc, int due) =>
            PattyAsk(npc, 1, "What are you doing here?",
                ("To pay for the last meal.", () =>
                    PattyAsk(npc, 0, $"It’ll be {due}G.",
                        ("I’ll pay it.", () =>
                        {
                            if (PayPattyBill(due))
                                PattyTalk(npc, 0, "As long as you pay, you’re a customer to us. Please have a seat, right over there.");
                            else PattyTalk(npc, 1, "Get out, please!");
                        }),
                        ("I haven’t got enough.", () =>
                            PattyWashDishes(npc)))),
                ("No particular reason.", () =>
                    PattyTalk(npc, 0, "Okay, bye.")));

        private bool PayPattyBill(int due)
        {
            if (due <= 0 || TownSaveVariables.GetInt(PattyMealDue) != due || _gold < due) return false;
            _gold -= due;
            ClearPattyBill();
            return true;
        }

        private void ClearPattyBill()
        {
            TownSaveVariables.SetInt(PattyMealDue, 0);
            TownRetailScriptFlags.CreatePersistent().ClearBit(PattyUnpaidMealFlag);
            PersistTownProgress();
        }

        // TOWN.BIN 0x570C20–0x570D44.
        private void PattyWashDishes(NPCController npc) =>
            PattyTalk(npc, 2, "... you haven’t got the money?\nCome with me!", () =>
                StartCoroutine(PlayRestaurantDishEscort(npc, () =>
                {
                    var koppe = FindStoryActor("coppe");
                    var speaker = koppe ? koppe : npc;
                    void FinishDishes()
                    {
                        StoryTalk(speaker, "Scrub-a-dub.\nScrub-a-dub.\nScrub-a-dub.", () =>
                                StoryTalk(speaker, "That should do it.\nNext time, bring enough money for what you’re having.", ClearPattyBill));
                        _dialogueSpeaker = HeroName;
                        _dialoguePortrait = null;
                    }
                    if (koppe)
                        StoryTalk(koppe, "We’ll have him wash dishes, then.", FinishDishes);
                    else FinishDishes();
                })));

        private void PattyFirstMealAfter(NPCController npc)
        {
            PattyAsk(npc, 0, "Sorry to keep you waiting.\nHere you go.",
                ("Yum, Yum, Yum.", () => PattySequence(npc, 0,
                    () => PattyTasteCheck(npc),
                    "{name}, you eat it like you really enjoy it.",
                    "I love to see a man chug his food down like you do.",
                    "Oh, you got some on your cheek. Let me get it for you.")),
                ("Yum, Oh this is delicious!", () => PattySequence(npc, 0,
                    () => PattyTasteCheck(npc),
                    "{name}, you do eat like a gentleman.")));
        }

        private void PattyTasteCheck(NPCController npc) =>
            PattyAsk(npc, 0, "How does it taste?",
                ("It’s delicious.", () => PattySequence(npc, 0,
                    () => PattyCookingConfession(npc), "Is it? Great!")),
                ("It’s not too good.", () =>
                    PattyAsk(npc, 2, "Really!?\nWhat’s wrong with it?",
                        ("I don’t think it has enough salt.", () =>
                            PattySequence(npc, 0, () => PattyCookingConfession(npc),
                                "I see.  I guess you’re used to stronger seasoning in your food.",
                                "I’ll remember that for next time.")))));

        private void PattyCookingConfession(NPCController npc)
        {
            PattySequence(npc, 0, () => PattyAsk(npc, 0,
                    "How do you feel about that, {name}?",
                    ("Your father is a great person, Patty.", () => PattySequence(npc, 0, null,
                        "Oh... my father...?",
                        "Yes, of course!",
                        "He's appreciated and liked by the people of this city for his great tasting cooking.",
                        "Oh!  I see!",
                        "So you’re telling me that only knowing the art of cooking is still a very wonderful thing.",
                        "Thank you {name}.",
                        "I wish I could be a chef liked by everyone, just like my father...",
                        "Come again when we’re open."))),
                "Cooking is really the only thing I do well...",
                "It's not as if I've got any hobbies, and I'm helping my father everyday from morning to evening...");
        }

        private void PattyThirdMealAfter(NPCController npc)
        {
            var ghosh = FindStoryActor("patty_ghosh");
            if (!ghosh) { PattyThirdMealTasting(npc); return; }
            BeginRestaurantGhoshMusic();
            GhoshTalk(ghosh, "Hmmmmm.\nI’m not feeling well!\nI’m leaving.", () =>
                {
                    EndRestaurantGhoshMusic();
                    _pattyCheapMealGhoshSeen = true;
                    StartCoroutine(PlayGhoshDeparture(ghosh, Vector3.right));
                    void OnAnswer() => PattyTalk(npc, 1, "Oh no!  He hasn’t paid yet!\nMan!\nAnd I was in such a good mood!", () => PattyThirdMealTasting(npc));
                    PattyAsk(npc, 0, "Huh?  Where’d Ghosh go?",
                        ("He left.", OnAnswer),
                        ("He’s escaped from reality.", OnAnswer));
                });
        }

        private void PattyThirdMealTasting(NPCController npc)
        {
            void TasteReply(int portrait, string en) => PattyTalk(npc, portrait, en, () =>
            {
                void FinishMeal() => PattyTalk(npc, 0, "There’s no rush, take your time eating.");
                PattyAsk(npc, 0, "{name}, you really eat your food with enjoyment.  It feels good just watching you eat.",
                    ("Really?", FinishMeal),
                    ("Would you leave me?", FinishMeal));
            });
            PattyAsk(npc, 0, "Oh well.\nHere’s your food.",
                ("Looks good", () => TasteReply(0, "Thanks.")),
                ("I’ll give it a try.", () =>
                    TasteReply(1, "That’s a rude thing to say...")));
        }

        private void PattyOctopusMealAfter(NPCController npc) =>
            PattyTalk(npc, 3, "Here you are.  I’ve added wieners to your order.", () =>
                PattyAsk(npc, 3, "Look, they’re cut in the shape of an octopus.",
                    ("Thank you", () => PattySequence(npc, 3, null,
                        "I just love to watch you eat, {name}.",
                        "Take your time.")),
                    ("I don’t want them.", () => PattySequence(npc, 3, null,
                        "Oh...\nSorry, I thought I was doing you a favor...",
                        "Take your time."))));

        private System.Collections.IEnumerator PlayPattyServeAnimation(NPCController patty)
        {
            if (!patty) yield break;
            var view = patty.GetComponent<ActorLocomotionView>();
            Vector3 direction = patty.transform.forward.sqrMagnitude > 0.001f ? patty.transform.forward : Vector3.forward;
            for (float elapsed = 0f; patty && elapsed < 0.45f; elapsed += Time.unscaledDeltaTime)
            {
                view?.Present(direction, elapsed * 5f, true);
                yield return null;
            }
            if (patty) view?.Present(Vector3.zero, 0f, false);
        }

        private NPCController FindPattyGhosh()
        {
            var ghosh = FindStoryActor("patty_ghosh");
            if (ghosh)
            {
                ghosh.gameObject.SetActive(true);
                BeginRestaurantGhoshMusic();
                return ghosh;
            }
            SpawnStoryResident("ghosh", "patty_ghosh", "Ghosh", default);
            ghosh = FindStoryActor("patty_ghosh");
            if (ghosh) BeginRestaurantGhoshMusic();
            return ghosh;
        }

        private System.Collections.IEnumerator PlayPattyFinalScene()
        {
            if (_pattyFinalScenePlaying) yield break;
            _pattyFinalScenePlaying = true;
            yield return null;
            if (StoryRoom != RestaurantRoom || StoryStage("patty") != PattyGhoshScene ||
                !StoryNewDay("patty") || TownSaveVariables.GetInt(PattyMealDue) > 0)
            {
                _pattyFinalScenePlaying = false;
                yield break;
            }
            var patty = FindStoryActor("patty");
            if (!patty)
            {
                _pattyFinalScenePlaying = false;
                yield break;
            }
            var ghosh = FindPattyGhosh();
            if (!ghosh)
            {
                AdvanceTownStory("patty", PattyFinalTalk);
                _pattyFinalScenePlaying = false;
                yield break;
            }
            Vector3 side = Vector3.right;
            Vector3 stop = patty.transform.position + side * 1.25f;
            ghosh.transform.position = patty.transform.position + side * 4f;
            yield return PlayStoryWalk(ghosh, stop, 0.65f);
            if (!patty || !ghosh || StoryRoom != RestaurantRoom)
            {
                _pattyFinalScenePlaying = false;
                yield break;
            }
            patty.transform.rotation = Quaternion.LookRotation(side, Vector3.up);
            ghosh.transform.rotation = Quaternion.LookRotation(-side, Vector3.up);
            void LeaveRestaurant()
            {
                EndRestaurantGhoshMusic();
                _pattyCheapMealGhoshSeen = true;
                AdvanceTownStory("patty", PattyFinalTalk);
                StartCoroutine(PlayGhoshDeparture(ghosh, side));
            }

            // TOWN.BIN 0x56FA99–0x56FCDF.
            void AskException() => GhoshTalk(ghosh, "Can’t you make an exception for me?", () =>
                    PattyTalk(patty, 0, "Why?", () =>
                        GhoshTalk(ghosh, "Hmmmmmmm.\nI’m leaving.", LeaveRestaurant)));
            void DiscussKoh() => GhoshTalk(ghosh, "But the other day you prepared food for {name}.", () =>
                    PattyTalk(patty, 3, "{name} is different.\nI asked my father to make an exception in {name}’s case.", AskException));
            GhoshTalk(ghosh, "I’ll pay twice, no, three times.", () =>
                PattySequence(patty, 0, DiscussKoh,
                    "It’s not the money.",
                    "My cooking is still not at the level where I can serve it to customers."));
            _pattyFinalScenePlaying = false;
        }

        // TOWN.BIN 0x56FF32–0x570079.
        private bool PattySpecialVisit(NPCController patty)
        {
            var ghosh = FindPattyGhosh();
            if (!ghosh)
                return PattyMealAdvice(patty, CompletePattyStory);
            return GhoshTalk(ghosh, "Let’s see...", () =>
                GhoshTalk(ghosh, "Patty, I’ve changed my mind.\nI’ll have what I always have.", () =>
                {
                    PattyTalk(patty, 0, "Okay, the special, right?", () =>
                        GhoshTalk(ghosh, "And Patty, add some of your love to that.", () =>
                                PattyTalk(patty, 3, "R...Right...", () =>
                                {
                                    CompletePattyStory();
                                    EndRestaurantGhoshMusic();
                                    _restaurantMealAnimating = true;
                                    _restaurantMealRoutine = StartCoroutine(SeatRestaurantGhosh(ghosh));
                                })));
                }));
        }

        private void PattyWakeUpStory(NPCController npc) =>
            PattySequence(npc, 0, null, // TOWN.BIN 0x4177D7–0x417B22.
                "Hi {name}!",
                "Get up, get up!\nIt is the start of today, yet another important day!",
                "Don’t let this great day pass with you sleeping in!",
                "Yes, as always, you look swell!",
                "I envy the other girls.",
                "I wanted myself to be the first girl you see when waking up, {name}.",
                "To tell you the truth, I want to be here to wake you up everyday,",
                "but my Dad’s store is so busy.",
                "I’ll find the time to come again, okay?",
                "So I want you to visit our store too, {name}.\nBye!");

        private bool PattyPoolStory(NPCController npc)
        {
            PattySequence(npc, 4, null, // TOWN.BIN 0x536863–0x5368EF.
                "Yeeeoooow!\nThis is just great, to come swimming every once in a while.",
                "Oh, it feels good just being here along the pool side.");
            return true;
        }

        private System.Collections.IEnumerator PlayGhoshDeparture(NPCController ghosh, Vector3 direction)
        {
            if (!ghosh) yield break;
            yield return PlayStoryWalk(ghosh, ghosh.transform.position + direction * 3f, 0.5f);
            if (ghosh) ghosh.gameObject.SetActive(false);
        }

        private void CompletePattyStory()
        {
            TownRetailScriptFlags.CreatePersistent().SetBit(PattyLoveFlag);
            AdvanceTownStory("patty", StoryComplete);
        }

        private const string MiaFirstGreetingKey = StoryPrefix + "mia.firstGreeting";
        private const int MiaFollowStartedFlag = 5217;
        private const int MiaFollowEndedFlag = 5218;
        private const int MiaLoveFlag = 5236;
        private const int MiaFollowCompletionFlag = 3465;

        private void MiaSequence(NPCController mia, int portrait, System.Action done,
            params string[] lines)
        {
            void ShowLine(int index)
            {
                if (index >= lines.Length)
                {
                    done?.Invoke();
                    return;
                }
                MiaTalk(mia, portrait, lines[index],
                    () => ShowLine(index + 1));
            }
            ShowLine(0);
        }

        private bool MiaStory(NPCController npc)
        {
            const string route = "mia";
            int stage = MiaStage();
            if (StoryRoom == LibraryRoom)
            {
                if (!StoryBuilding("library"))
                    return MiaTalk(npc, 0, "I'm sorry.\nI just feel uncomfortable whenever a man approaches me like that.");
                if (stage == MiaFirstBook)
                {
                    if (!TownSaveVariables.GetBool(MiaFirstGreetingKey))
                    {
                        return MiaTalk(npc, 0, "I'm sorry.\nI just feel uncomfortable whenever a man approaches me like that.", () =>
                        {
                            TownSaveVariables.SetBool(MiaFirstGreetingKey, true);
                            PersistTownProgress();
                        });
                    }
                    return MiaFirstBookConversation(npc);
                }
                if (stage == MiaBookInterest) return MiaSecondBookConversation(npc);
                if ((stage is MiaBookAmused or MiaGhoshCollision) && StoryNewDay(route))
                {
                    StartCoroutine(PlayMiaGlassesScene());
                    return true;
                }
                if (stage == MiaGlassesOnFloor)
                    return MiaTalk(npc, 3, "My glasses...\nwhere are my glasses...");
                if (stage == MiaGlassesReturned) return MiaGlassesReturnConversation(npc);
                if (stage == MiaAfterGlasses && StoryNewDay(route)) return MiaNameConversation(npc);
                if (stage == MiaOpenUp && StoryNewDay(route)) return MiaOpenUpConversation(npc);
                if (stage == MiaPoolInvitation && StoryNewDay(route)) return MiaPoolInvitationConversation(npc);
                if (stage == MiaLibraryFollowUpOne && StoryNewDay(route))
                {
                    MiaSequence(npc, 2, () => AdvanceTownStory(route, MiaLibraryFollowUpTwo),
                        "Oh, hi, how are you?",
                        "Recently, even when I read my favorite books, I'm just not satisfied...",
                        "Do you know why, {name}?");
                    return true;
                }
                if (stage == MiaLibraryFollowUpTwo && StoryNewDay(route))
                {
                    MiaSequence(npc, 2, () => AdvanceTownStory(route, MiaFollowStarts),
                        "Oh, hi, how are you?",
                        "I think I've found something I like better than books.",
                        "Do you know what that is, {name}?");
                    return true;
                }
                if ((stage == MiaFollowStarts && StoryNewDay(route)) || stage >= MiaFollowing)
                {
                    MiaSequence(npc, 2, stage == MiaFollowStarts ? StartMiaFollowing : null,
                        "Hi! How are ya?\n......",
                        "Recently, I never come to the library to read books...",
                        "Do you know why I'm coming here?");
                    return true;
                }
                if (stage == MiaOpenUp)
                    return MiaTalk(npc, 2, "Mr. {name}... you appear to me like a prince on a white horse.");
                if (stage >= MiaPoolInvitation)
                    return MiaTalk(npc, 2, "You look like a prince on a white horse, {name}.");
                return MiaTalk(npc, 0, "We meet a lot, don't we.\nYou enjoy books too, don't you?");
            }
            if (StoryRoom == PoolOpenRoom)
            {
                if (stage == MiaPoolDate) return MiaPoolConversation(npc);
                if (stage > MiaPoolDate || TownRetailScriptFlags.CreatePersistent().IsFlagSet(MiaPoolPresentFlag))
                {
                    MiaSequence(npc, 6, null, // TOWN.BIN 0x5366BF
                        "Ever since you brought me here, I'm now able to come here alone.",
                        "Let's... come again... together...",
                        "okay? Ow, I said it, I'm so embarrassed.");
                    return true;
                }
            }
            if (StoryRoom.Length == 0 && (stage is MiaFollowing or MiaFollowingReady))
            {
                const string greeting = "Oh, Hello.\nSuch a coincidence to meet at a place like this...";
                if (stage == MiaFollowing)
                    return MiaTalk(npc, 2, greeting, () => MiaFollowingCoincidence(npc));
                return MiaAsk(npc, 2, greeting,
                    ("Yes.", () => MiaFollowingCoincidence(npc)),
                    ("Why are you following me?", () => MiaFollowingConversation(npc)));
            }
            return false;
        }

        private bool MiaFirstBookConversation(NPCController mia)
        {
            // TOWN.BIN 0x43D14E–0x43D89B.
            MiaSequence(mia, 0, () => MiaAsk(mia, 0,
                    "Don't you find me kind of boring?",
                    ("No, it's quite interesting.", () => MiaSequence(mia, 2,
                        () => { AdvanceTownStory("mia", MiaBookInterest); MiaWalkOut(mia); },
                        "Wow,\nI've never met anyone like you before.",
                        "Well, I must be going.")),
                    ("You're boring.", () => MiaTalk(mia, 0,
                        "That's right.\nThat's what everyone says."))),
                "We meet a lot, don't we. You enjoy books too, don't you?",
                "My favorite books are the novels written by Yuki Katsu.",
                "In his novels,\nI feel I'm actually there!",
                "I just can't put them down!\nThey're so good that...",
                "And then...\nmumble, mumble...",
                "Oh, I'm sorry.\nI just get so carried away...",
                "I've been often told that much of what I say doesn't make any sense.");
            return true;
        }

        private bool MiaSecondBookConversation(NPCController mia)
        {
            // TOWN.BIN 0x43D93A–0x43E0A8.
            MiaSequence(mia, 0, () => MiaAsk(mia, 0,
                    "I'm going on again with topics that don't make sense.",
                    ("It's actually pretty amusing.", () => MiaSequence(mia, 2,
                        () => { AdvanceTownStory("mia", MiaGhoshCollision); MiaWalkOut(mia); },
                        "Wow,\nit's the first time.",
                        "The first time anyone has actually listened to what I have to say.",
                        "Well, I've got to go.")),
                    ("You're boring.", () => MiaTalk(mia, 0,
                        "That's right.\nThat's what everyone tells me."))),
                "We meet a lot, don't we.\nYou enjoy books too, don't you?",
                "As I told you before, I enjoy reading novels by Yuki Katsu.",
                "I feel something very human in his writing.",
                "It reminds me of being hugged by my mother when I was a child.",
                "And then...\nmumble, mumble...",
                "Oh, I'm sorry.\nI just get so carried away.");
            return true;
        }

        private bool MiaGlassesReturnConversation(NPCController mia)
        {
            // TOWN.BIN 0x43E4C3–0x43EC16.
            return MiaTalk(mia, 1, "Oh, thank you very much.\nI'm okay.", () => MiaSequence(mia, 2, () => MiaAsk(mia, 0,
                    "I just said some pretty scary things, didn't I?",
                    ("Yeah, it was kind of scary", () => MiaTalk(mia, 4,
                        "Oh no, what should I do.\nThat was a big mistake.",
                        () => { AdvanceTownStory("mia", MiaAfterGlasses); MiaLeaveUntilTower(mia); })),
                    ("I wasn't listening", () => MiaTalk(mia, 0,
                        "Oh, good.\nWell, I've got to get going.",
                        () => { AdvanceTownStory("mia", MiaAfterGlasses); MiaLeaveUntilTower(mia); }))),
                "I can't stand people like that.\nNext time we meet, I'm going to put tacks in his shoes.",
                "Or maybe hide his shoes.\nOr even better, I'll call in 50 orders of deluxe sushi to be paid and delivered under his name...",
                "mumble, mumble...",
                "Oh, I'm sorry.\nI just get so carried away."));
        }

        private bool MiaNameConversation(NPCController mia)
        {
            // Both answers at 0x43ED73 point to 0x43EDAB.
            return MiaTalk(mia, 0, "Um, ahh...\nOh, I didn't get your name.", () =>
                MiaAsk(mia, 0, "My name is Mia Myria.\nWould you mind telling me your name?",
                    ($"It's Mr. {HeroName}", () => MiaNameBook(mia)),
                    ($"It's {HeroName}", () => MiaNameBook(mia))));
        }

        private void MiaNameBook(NPCController mia)
        {
            MiaSequence(mia, 0, () => MiaAsk(mia, 0,
                    "I'm going on with a boring subject again, right?",
                    ("Actually quite interesting.", () => MiaTalk(mia, 2,
                        "!!!\nMr. {name}... you appear to me like a prince on a white horse.",
                        () => AdvanceTownStory("mia", MiaOpenUp))),
                    ("You're boring.", () => MiaTalk(mia, 0,
                        "That's right.\nBut...\nIt won't get better, will it?"))),
                "So it's Mr. {name}.",
                "The lead character in the novel called Love for Loli is also named {name}.",
                "According to the novel,\n{name} helps a young lady he met at the library develop into a gorgeous woman.",
                "mumble, mumble...",
                "oh, I'm sorry.\nI just get so carried away...");
        }

        private bool MiaOpenUpConversation(NPCController mia)
        {
            // Both replies at 0x43F5AB lead to the same topic menu.
            return MiaTalk(mia, 0, "Hello.", () => MiaAsk(mia, 0,
                "Umm... Ahh...\nI can't think of anything to talk about.",
                ("I'm not forcing you to speak.", () => MiaOpenUpTopics(mia)),
                ("You're usually talkative.", () => MiaOpenUpTopics(mia))));
        }

        private void MiaOpenUpTopics(NPCController mia)
        {
            MiaSequence(mia, 0, () => MiaAsk(mia, 0,
                    "But when it comes to topics that girls are likely to talk about...",
                    ("Animation? Eavesdropping?", () => MiaEavesdroppingConversation(mia)),
                    ("Talk what you want to.", () => MiaOpenUpConclusion(mia, false))),
                "Ask me anything regarding novels, cartoons or animation.",
                "Even topics on pictures and eavesdropping.");
        }

        private void MiaEavesdroppingConversation(NPCController mia)
        {
            void KohReacts()
            {
                StoryTalk(mia, "!!!",
                    () => MiaTalk(mia, 4, "Why did I say that, the words just slipped out of my mouth.\nI'm so embarrassed...",
                        () => MiaOpenUpConclusion(mia, true)));
                ShowTownDialogue(HeroName, "!!!", null);
            }

            MiaSequence(mia, 0, KohReacts,
                "All right.",
                "Regularly, I rely on demons and fairies to eavesdrop on someone, but aside from that,\nat the magic store in town of Haruka, they have this awesome miniature tapping device.",
                "You see, there are these bugs, found in the village of Dokoka,\nthat can communicate with each other from a distance.",
                "The tapping device uses these bugs.",
                "Actually, I'm already using one on you, {name}.");
        }

        private void MiaOpenUpConclusion(NPCController mia, bool startled) =>
            MiaTalk(mia, 2, (startled ? "!!!!\n" : "") + "You look like a prince on a white horse, {name}.",
                () => AdvanceTownStory("mia", MiaPoolInvitation));

        private bool MiaPoolInvitationConversation(NPCController mia)
        {
            if (!PoolRestored)
                return MiaTalk(mia, 2, "I'm afraid to go anyplace where there are a lot of people.");
            MiaSequence(mia, 2, () => MiaAsk(mia, 2,
                    "Could you come to the pool with me right now?",
                    ("I'd be delighted to.", () => MiaTalk(mia, 2, "I'm so happy.", () =>
                    {
                        AdvanceTownStory("mia", MiaPoolDate);
                        StartCoroutine(LoadInterior(PoolOpenRoom));
                    })),
                    ("No way.", () => MiaTalk(mia, 4,
                        "Oh... I understand...\nIt's not any fun coming to the pool with me anyway..."))),
                "Oh right!  {name}!\nHave you ever been in a pool before?",
                "I went to the pool, but...\nI've got to take my glasses off, and...",
                "I'm afraid to go anyplace where there are a lot of people.");
            return true;
        }

        private bool MiaPoolConversation(NPCController mia)
        {
            // TOWN.BIN 0x536A0A–0x536E39. The adjacent compliments at
            // 0x5360B5 belong to the Vivian scene (actor 0x0C).
            if (WearingPoolSprite(mia)) return MiaSwimsuitQuestion(mia);
            return MiaTalk(mia, 2, "Um, I'm going to go and get changed.", () =>
            {
                ChangePoolOutfit(mia, () => MiaSwimsuitQuestion(mia), MiaBesideKoh());
            });
        }

        private bool MiaSwimsuitQuestion(NPCController mia) =>
            MiaAsk(mia, 6, "How do you like my swimsuit?",
                    ("It's cute.", () => MiaPoolAfterCompliment(mia)),
                    ("You've got a poor figure.", () => MiaSequence(mia, 6, null,
                        "Sob, sob...\nBoo hooooo!",
                        "I hate you.",
                        "But...\nfeel free to talk to me again.")));

        private void MiaPoolAfterCompliment(NPCController mia)
        {
            PoolSequence(mia, PoolMiaPortrait, () => StartCoroutine(MiaPoolWalkThenGhosh(mia)),
                "I'm so happy.\nIt's the first time ever.",
                "Or, should I say, I've always disliked any man saying those kinds of things to me, but with you it's different, {name}.",
                "I'm so excited.");
        }

        private void MiaPoolGhoshConversation(NPCController mia)
        {
            var ghosh = FindStoryActor("pool_ghosh");
            if (!ghosh)
            {
                SpawnStoryResident("ghosh", "pool_ghosh", "Ghosh", default);
                ghosh = FindStoryActor("pool_ghosh");
            }
            if (!ghosh)
            {
                PoolTalk(mia, PoolMiaPortrait, "This was supposed to be a wonderful moment with you, {name}. But now I'm feeling terrible.",
                    () => FinishMiaPoolDate(mia));
                return;
            }

            // TOWN.BIN 0x536E9D. The whole confrontation is kept page by
            // page so Ghosh's interruption, Mia's reply and his realization
            // retain their original portraits and acknowledgement cadence.
            GhoshSequence(ghosh, () =>
                PoolSequence(mia, PoolMiaPortrait, () =>
                    GhoshSequence(ghosh, () =>
                        PoolTalk(mia, PoolMiaPortrait, "No, I met you at the library!", () =>
                            GhoshSequence(ghosh, () =>
                                MiaSequence(mia, 6, () =>
                                    MiaTalk(mia, 6, "Good-bye.", () => FinishMiaPoolDate(mia)),
                                    "This was supposed to be a wonderful moment with you, {name}. But now I'm feeling terrible.",
                                    "I'm going home. Could you come with me again please?"),
                                "At the library? The only woman I met at the library...",
                                "... was that gloomy girl wearing glasses. !!!",
                                "Come to think of it, your hairstyle and facial expression look familiar...",
                                "No! You've got to be kidding! You're that girl with glasses?",
                                "You never told me you were so cute without your glasses. Oh no, what have I done!")),
                        "You dislike me? The one and only Mr. Ghosh Road, ally of all beautiful women? Ha, ha.",
                        "I don't believe you! Why this is the first time we've ever met."),
                "Even if {name} is the most disliked man of the city, he is the person I like the most in this world!",
                "And the person I dislike the most in this city is you!"),
            "Hey!  {name}!\nWho's that cute girl you're with.",
            "If I don't know her, does that mean she just moved to this city recently?",
            "I'll tell you something, Miss, that man you're with is the most disliked man of this city.",
            "Hanging out with guys like that is like walking the backstreets of life.",
            "Why not come with me to discuss love!");
        }

        private void MiaFollowingConversation(NPCController mia)
        {
            // TOWN.BIN 0x2D511B–0x2D51B4.
            MiaTalk(mia, 4, "....\nYou caught me.", () =>
                MiaAsk(mia, 4, "Ummm...\nIs it OK ?",
                    ("That's fine.", () => MiaTalk(mia, 2, "Ahhh.", CompleteMiaStory)),
                    ("No.", () => MiaTalk(mia, 4,
                        "I... I understand...\nAaa...\nWhoaaaa.", CompleteMiaStory))));
        }

        private void MiaFollowingCoincidence(NPCController mia) =>
            MiaTalk(mia, 2, "We must be destined.\nAhhh.");

        private void MiaWakeUpStory(NPCController mia, bool survived)
        {
            if (!survived)
            {
                // TOWN.BIN 0x41B967–0x41BC94.
                MiaTalk(mia, 2, "Yeah, {name}, you're awake!", () =>
                    MiaSequence(mia, 4, null,
                        "Wheeeeeeew!\nPant, pant...",
                        "I think I had forgotten to breath for some time.",
                        "I've been so so so worried.",
                        "When the tamed monster brought you home, your face was swollen and body battered so badly.\nI almost threw you out with the garbage.",
                        "Sob, sob, boo hoo.\nNow that I'm relieved, I can't keep back the tears.",
                        "Boo hoo.\nSob, sob.\nNo, please don't do anything as drastic again, please."));
                return;
            }

            // TOWN.BIN 0x4171AF–0x417531.
            MiaSequence(mia, 0, () => MiaAsk(mia, 2,
                    "Ooooooh, myyyyyy!\nOh, {name}, he's soooo cute when asleep!",
                    ("What is it!?", () => MiaTalk(mia, 4,
                        "I...I'm sorry, {name}.\nYou looked so cute while asleep, just like a teddy bear.",
                        () => MiaWakeUpFlustered(mia))),
                    ("Shut up.", () => MiaTalk(mia, 4,
                        "Oh...oh my goodness.\nI'm sorry, so sorry.\nBut I'm glad you've finally gotten up.",
                        () => MiaWakeUpFlustered(mia)))),
                "......\nUmm... Ahh...\nMorning is here.  It's time to get up.",
                "Please get up.\n......");
        }

        private void MiaWakeUpFlustered(NPCController mia)
        {
            MiaSequence(mia, 4, null,
                "mumble, mumble...\nOh, Mr. {name}!",
                "Well the blood rushed to my head, and my mind just went blank.",
                "I'm very sorry.");
        }

        private void StartMiaFollowing()
        {
            TownRetailScriptFlags.CreatePersistent().SetBit(MiaFollowStartedFlag);
            AdvanceTownStory("mia", MiaFollowing);
        }

        private int MiaStage()
        {
            const string route = "mia";
            int stage = StoryStage(route);
            // Preserve saves made while the former abbreviated Mia route was
            // active.  New playthroughs stamp this once at stage zero, before
            // any stage can overlap the old numbering.
            const string versionKey = StoryPrefix + "mia.routeVersion";
            if (!TownSaveVariables.GetBool(versionKey))
            {
                if (stage == 1) AdvanceTownStory(route, MiaBookAmused);
                else if (stage == 2) AdvanceTownStory(route, MiaPoolInvitation);
                else if (stage == 3) AdvanceTownStory(route, MiaPoolDate);
                else if (stage == 4) AdvanceTownStory(route, MiaFollowingReady);
                TownSaveVariables.SetBool(versionKey, true);
                PersistTownProgress();
                stage = StoryStage(route);
            }
            return stage;
        }

        private void CompleteMiaStory()
        {
            TownSaveVariables.SetBool("quest.mia.complete", true);
            var flags = TownRetailScriptFlags.CreatePersistent();
            flags.SetBit(MiaFollowEndedFlag);
            flags.SetBit(MiaLoveFlag);
            flags.SetBit(MiaFollowCompletionFlag);
            AdvanceTownStory("mia", StoryComplete);
        }

        private void RecordMiaGlassesPickup(TownObject source)
        {
            if (StoryStage("mia") != MiaGlassesOnFloor) return;
            if (source) Destroy(source.gameObject);
            _miaGlassesObject = null;
            AdvanceTownStory("mia", MiaGlassesReturned);
            _message = "You found Mia's glasses. Return them to her.";
        }

        private void RecordMiaLibraryFollowVisit()
        {
            if (StoryStage("mia") != MiaFollowing) return;
            const string visitsKey = StoryPrefix + "mia.followLibraryVisits";
            int visits = TownSaveVariables.GetInt(visitsKey) + 1;
            TownSaveVariables.SetInt(visitsKey, visits);
            if (visits >= 5) AdvanceTownStory("mia", MiaFollowingReady);
            else PersistTownProgress();
        }

        private System.Collections.IEnumerator PlayMiaGlassesScene()
        {
            // Residents are instantiated after the additive interior load.
            yield return null;
            if (StoryRoom != LibraryRoom || StoryStage("mia") is not (MiaBookAmused or MiaGhoshCollision)) yield break;
            var mia = FindStoryActor("mia");
            if (!mia) yield break;

            var ghosh = FindStoryActor("mia_ghosh");
            if (!ghosh)
            {
                SpawnStoryResident("ghosh", "mia_ghosh", "Ghosh", default);
                ghosh = FindStoryActor("mia_ghosh");
            }
            if (!ghosh)
            {
                SpawnMiaGlasses(mia.transform.position + Vector3.back * 0.75f);
                AdvanceTownStory("mia", MiaGlassesOnFloor);
                MiaTalk(mia, 3, "My glasses...\nwhere are my glasses...");
                yield break;
            }

            Vector3 miaPosition = mia.transform.position;
            ghosh.transform.position = miaPosition + Vector3.left * 2.1f;
            GhoshTalk(ghosh, "So this is the library. But it's no use to me, with my knowledge and intelligence.",
                () => StartCoroutine(PlayMiaGlassesCollision(mia, ghosh, miaPosition)));
        }

        private System.Collections.IEnumerator PlayMiaGlassesCollision(NPCController mia, NPCController ghosh, Vector3 miaPosition)
        {
            if (!mia || !ghosh || StoryRoom != LibraryRoom) yield break;
            yield return PlayStoryWalk(ghosh, miaPosition + Vector3.right * 0.35f, 0.75f);
            if (!mia || !ghosh || StoryRoom != LibraryRoom) yield break;
            yield return PlayStoryWalk(mia, miaPosition + Vector3.back * 0.16f, 0.12f);
            if (!mia || !ghosh || StoryRoom != LibraryRoom) yield break;

            SpawnMiaGlasses(miaPosition + Vector3.back * 0.75f);
            AdvanceTownStory("mia", MiaGlassesOnFloor);
            // TOWN.BIN 0x43E27D–0x43E46E.
            MiaTalk(mia, 5, "Ahh!", () => GhoshSequence(ghosh, () =>
                {
                    if (!mia || StoryRoom != LibraryRoom) return;
                    if (ghosh)
                    {
                        ghosh.gameObject.SetActive(false);
                        RemoveGenerated(ghosh.gameObject);
                    }
                    MiaTalk(mia, 3, "My glasses...\nwhere are my glasses...");
                },
                "Oh, I didn't see you. You've got to make yourself more visible.",
                "I'm on the side of all women worldwide,",
                "but only those women who are [beautiful] are able to receive my love.",
                "Haw, haw, haw... get outta my way."));
        }

        private System.Collections.IEnumerator RestoreMiaDroppedGlasses()
        {
            yield return null;
            if (StoryRoom != LibraryRoom || StoryStage("mia") != MiaGlassesOnFloor || _miaGlassesObject) yield break;
            var mia = FindStoryActor("mia");
            if (mia) SpawnMiaGlasses(mia.transform.position + Vector3.back * 0.75f);
        }

        private void SpawnMiaGlasses(Vector3 position)
        {
            if (_miaGlassesObject) Destroy(_miaGlassesObject);
            // Two tiles right and two up on screen, user request. Interior camera yaw is 180: screen-right is -X,
            // screen-up is -Z (doors are at the bottom).
            position += new Vector3(-2f, 0f, -2f);
            var glasses = new GameObject("Mia's dropped glasses");
            glasses.transform.SetParent(transform, false);
            glasses.transform.position = RetailTownActorPosition(position, 0.12f);
            var visual = glasses.AddComponent<SpriteRenderer>();
            visual.sprite = ItemDisplaySprite(ItemSystem.Kind.Glasses, 1);
            visual.sortingOrder = 8;
            glasses.transform.localScale = Vector3.one * 0.42f;
            glasses.AddComponent<AzureDreamsReimagined.Rendering.CameraFacingSprite>();
            var pickup = glasses.AddComponent<TownObject>();
            pickup.objectId = MiaGlassesObjectId;
            pickup.message = "Mia's glasses.";
            pickup.repeatable = false;
            pickup.persistInteraction = false;
            pickup.interactionRadius = 1.2f;
            _townObjects.Add(pickup);
            _generated.Add(glasses);
            _miaGlassesObject = glasses;
        }

        private const int FurFirstMeeting = 0;
        private const int FurFirstPurchase = 1;
        private const int FurReturnCustomer = 2;
        private const int FurSecondPurchase = 3;
        private const int FurFiveFloorTalk = 4;
        private const int FurTenFloorTalk = 5;
        private const int FurMusicBox = 6;
        private const int FurGhoshScene = 7;
        private const int FurApologyTalk = 8;
        private const int FurFinalScene = 9;
        private const int FurLoveFlag = 5232; // Ft_far_love
        private const int FurQuarrelFlag = 4603; // Fp_far_kenkatyu
        private const string FurGhoshPathKey = StoryPrefix + "fur.ghoshPath";
        private const string FurPortraitPrefix = "Dialogue/FurRetail_variant";
        private const string FurDumplingsSharedKey = StoryPrefix + "fur.dumplingsShared";
        private const string FurDumplingsThanksKey = StoryPrefix + "fur.dumplingsThanks";
        private const string FurWindmillThanksKey = StoryPrefix + "fur.windmillThanks";
        private const int FurPathNone = 0;
        private const int FurPathForgiven = 1;
        private const int FurPathUnforgiven = 2;
        private const int FurPathWalkedAway = 3;
        private static readonly int[][] FurPortraitFrameDurations =
        {
            new[] { 96, 4, 8, 2 }, new[] { 2 }, new[] { 2 },
            new[] { 6, 6, 6, 6 }, new[] { 96, 4, 8, 2 }, new[] { 96, 4, 8, 2 }
        };
        private bool _furGhoshScenePlaying;
        private bool _furMusicBoxScenePlaying;

        private static int[] FurPortraitFrameDurationsFor(string portraitPath)
        {
            const string prefix = FurPortraitPrefix;
            if (string.IsNullOrEmpty(portraitPath) || !portraitPath.StartsWith(prefix, System.StringComparison.Ordinal) ||
                portraitPath.Length <= prefix.Length) return null;
            int variant = portraitPath[prefix.Length] - '0';
            return variant >= 0 && variant < FurPortraitFrameDurations.Length
                ? FurPortraitFrameDurations[variant] : null;
        }

        private static string FurPortrait(int expression) => $"{FurPortraitPrefix}{expression}_frame0";

        private bool FurTalk(NPCController npc, int expression, string en, System.Action next = null) =>
            StoryTalk(npc, en, FurPortrait(expression), next);

        private bool FurAsk(NPCController npc, int expression, string en,
            params (string Label, System.Action Apply)[] choices) =>
            StoryAsk(npc, en, FurPortrait(expression), choices);

        private void FurSequence(NPCController npc, int expression, System.Action done,
            params string[] lines)
        {
            void ShowLine(int index)
            {
                if (index >= lines.Length)
                {
                    done?.Invoke();
                    return;
                }
                FurTalk(npc, expression, lines[index],
                    () => ShowLine(index + 1));
            }
            ShowLine(0);
        }

        private void FurOpenStore() => SetGeneralStorePage(GeneralStorePage.Services);

        private void RecordFurPurchase()
        {
            const string key = StoryPrefix + "fur.purchaseDay";
            if (TownSaveVariables.GetInt(key, -1) == StoryDay)
            {
                PersistTownProgress();
                return;
            }
            TownSaveVariables.SetInt(key, StoryDay);
            TownSaveVariables.SetInt(StoryPrefix + "fur.purchaseVisits",
                TownSaveVariables.GetInt(StoryPrefix + "fur.purchaseVisits") + 1);
            int stage = StoryStage("fur");
            if (stage == FurFirstPurchase) AdvanceTownStory("fur", FurReturnCustomer);
            else if (stage == FurSecondPurchase) AdvanceTownStory("fur", FurFiveFloorTalk);
            else PersistTownProgress();
        }

        private bool FurStory(NPCController npc)
        {
            const string route = "fur";
            int stage = StoryStage(route);
            if (stage == StoryComplete) return FurCompletedDialogue(npc);
            if (stage == FurFirstMeeting)
                return FurTalk(npc, 0, "Welcome.", () =>
                    {
                        AdvanceTownStory(route, FurFirstPurchase);
                        FurOpenStore();
                    });
            // Every later step waits for a Tower trip after the previous one (town_event_reference.json).
            if (stage != FurFirstPurchase && !StoryNewDay(route))
                return FurTalk(npc, 0, "Welcome.\n... so what do you want today?", FurOpenStore);
            if (stage == FurReturnCustomer)
                return FurFirstTowerConversation(npc);
            if (stage == FurFiveFloorTalk && TownSaveVariables.GetInt(TownReputation.HighestFloorKey) >= 5)
                return FurFiveFloorConversation(npc);
            if (stage == FurTenFloorTalk && TownSaveVariables.GetInt(TownReputation.HighestFloorKey) >= 10)
                return FurTenFloorConversation(npc);
            if (stage == FurMusicBox)
            {
                StartCoroutine(PlayFurMusicBoxScene());
                return true;
            }
            if (stage == FurGhoshScene)
            {
                if (!FindStoryActor("fur_ghosh") && !FindStoryResidentPrefab("ghosh"))
                    return FurTalk(npc, 0, "Welcome.\n... so what do you want today?", FurOpenStore);
                StartCoroutine(PlayFurGhoshScene());
                return true;
            }
            if (stage == FurApologyTalk)
                return FurAfterGhoshConversation(npc);
            if (stage == FurFinalScene)
                return FurFinalConversation(npc);
            return FurTalk(npc, 0, "Welcome.\n... so what do you want today?", FurOpenStore);
        }

        private bool FurCompletedDialogue(NPCController fur)
        {
            int dumplings = FindStoryItem(QuestItemKind, OctopusDumplingId);
            // TOWN.BIN 0x410E6E–0x411569.
            if (!TownSaveVariables.GetBool(FurDumplingsSharedKey) && dumplings >= 0)
                return FurTalk(fur, 0, "Welcome.\nWhat is it?  I smell something delicious.", () =>
                        FurAsk(fur, 1, "You've got octopus dumplings, don't you?",
                            ("You can have them, Fur.", () => GiveFurDumplings(fur, dumplings)),
                            ("I'm not giving you any.", () => FurSequence(fur, 1, FurOpenStore,
                                "{name}, you sting bum.\nYou mean, lazy, (beep!), (beep!), (beep!), (beep!),",
                                "pant, pant, that should do it for today."))));
            if (TownSaveVariables.GetBool(FurDumplingsSharedKey) && !TownSaveVariables.GetBool(FurDumplingsThanksKey))
                return FurTalk(fur, 0, "Welcome.  Munch, munch.\nI'm having octopus dumplings.\n... so what is it today?", () =>
                    {
                        TownSaveVariables.SetBool(FurDumplingsThanksKey, true);
                        PersistTownProgress();
                        FurOpenStore();
                    });
            if (!TownSaveVariables.GetBool(FurWindmillThanksKey) &&
                TownRetailScriptFlags.CreatePersistent().IsFlagSet(WindmillQuestCompleteFlag))
            {
                FurSequence(fur, 4, () =>
                    {
                        TownSaveVariables.SetBool(FurWindmillThanksKey, true);
                        PersistTownProgress();
                        FurOpenStore();
                    },
                    "I heard from the guy at the food stand, {name}, that you went through all kinds of trouble to get the windmill fixed.",
                    "Rich people with a poor past have a tendency of being greedy with their money and time, but you're really warm hearted, {name}.",
                    "... so why are you here today?");
                return true;
            }

            return FurAsk(fur, 4, "Welcome.\nAre you here to do business, or did you come to see me?",
                ("Business, of course.", FurOpenStore),
                ("Yes, I've come to see you.", () => FurTalk(fur, 3,
                    "......\nWh- what are you saying?", () => FurHeartQuestion(fur))));
        }

        private void FurHeartQuestion(NPCController fur)
        {
            // TOWN.BIN 0x410BA6–0x410E28.
            FurTalk(fur, 3, "Oh, {name}!\n......\nNo, don't look at me.", () =>
                FurAsk(fur, 3, "When you look at me, I think my heart skips a beat.\n... what do you think?",
                    ("Should I get you a doctor?", () => FurTalk(fur, 0,
                        "Chuckle.\nI like that about you, {name}.\n... but if you're saying that seriously, you've got to have your head examined.", FurOpenStore)),
                    ("You're joking again.", () => FurTalk(fur, 4,
                        "About forty to fifty percent are.\n... so, what will it be today?", FurOpenStore))));
        }

        private void GiveFurDumplings(NPCController fur, int inventoryIndex)
        {
            if (inventoryIndex < 0 || !_townInventory.ConsumeDungeonItem(inventoryIndex, QuestItemKind)) return;
            TownSaveVariables.SetBool(FurDumplingsSharedKey, true);
            PersistTownProgress();
            FurSequence(fur, 0, FurOpenStore,
                "Really? Thanks. Appreciate it.",
                "Yay, octopus dumplings. Munch, munch.",
                "For me to receive something from {name}.\nLife never ceases to amaze me.",
                "Food stand by the windmill.\nHaven't been to one of those in a while.",
                "Back out west, I had this every day.",
                "Munch, munch.  This is good.\nMunch, munch.\nMunch, munch.  Thanks.");
        }

        // TOWN.BIN 0x40DCC2–0x40DFEC, after the first purchase.
        private bool FurFirstTowerConversation(NPCController fur) =>
            FurAsk(fur, 0, "I hear you've started going to the tower!\nWhat's the tower like?",
                ("It's going okay.", () => FurTowerWildJoke(fur)),
                ("Not going too well.", () => FurTowerHeightJoke(fur)));

        private void FurTowerWildJoke(NPCController fur)
        {
            void Reply() => FurTalk(fur, 1, "Of course.", FurContinueAfterFirstTowerTalk);
            FurTalk(fur, 0, "That's good.", () =>
                FurAsk(fur, 1, "You've got that wild look, so I bet the wild monsters don't realize you're human.",
                    ("You kidding, with my face?", Reply),
                    ("I do look wild, don't I?", Reply)));
        }

        private void FurTowerHeightJoke(NPCController fur)
        {
            void Reply() => FurTalk(fur, 1, "Huh???", FurContinueAfterFirstTowerTalk);
            FurAsk(fur, 1, "Why?\nOh, I know.  The tower has a minimum height to enter, right?",
                ("I get bigger when excited!", Reply),
                ("Keep watching me!", Reply));
        }

        private void FurContinueAfterFirstTowerTalk()
        {
            AdvanceTownStory("fur", FurSecondPurchase);
            FurOpenStore();
        }

        // TOWN.BIN 0x40DFFE–0x40E72B.
        private bool FurFiveFloorConversation(NPCController fur)
        {
            void Reply() => FurTalk(fur, 1, "It looks like rather than doing better, you're bragging better.", () => FurTowerChangeQuestion(fur));
            return FurAsk(fur, 0, "How are your adventures at the tower? I hear you're doing better lately.",
                ("I'm a genius!", Reply),
                ("I'm invincible!", Reply));
        }

        private void FurTowerChangeQuestion(NPCController fur) =>
            FurAsk(fur, 0, "Since you've been going to the tower, do you think you've changed?",
                ("I'm still the same old me.", () => FurSequence(fur, 0, () => FurTownAndFurChanged(fur),
                    "That's right.",
                    "You haven't changed, but every time I see you, you seem a little different.",
                    "It's strange.")),
                ("I'm rich.", () => FurTalk(fur, 1, "Well, you do seem to be living a higher standard now.", () => FurTownAndFurChanged(fur))));

        private void FurTownAndFurChanged(NPCController fur)
        {
            void Reply() => FurTalk(fur, 1, "Hey, that's rude.", () =>
                FurAsk(fur, 0, "{name}, how do you feel about me?",
                    ("You're beautiful.", () => FurFiveFloorFinished(fur)),
                    ("You're cute", () => FurFiveFloorFinished(fur))));
            FurAsk(fur, 0, "The city of Monsbaiya is looking better and better...\n... and I'm becoming a better and better woman.",
                ("You're a tomboy.", Reply),
                ("Yeah, yeah, sure.", Reply));
        }

        private void FurFiveFloorFinished(NPCController fur)
        {
            void Finish() => AdvanceTownStory("fur", FurTenFloorTalk);
            FurTalk(fur, 4, "!!!!!\nWow, that was a direct answer, in your case.", () =>
                FurAsk(fur, 0, "What's the matter, {name}.\nYou're not the same as usual. With that serious look on your face.",
                    ("Really?", () => FurTalk(fur, 0, "See, you look a lot more serious than always.", Finish)),
                    ("I'm always serious!", () => FurTalk(fur, 1,
                        "Oh,\nyou've returned to the bratty {name} that we all know.", Finish))));
        }

        // TOWN.BIN 0x40E79A–0x40EF0D.
        private bool FurTenFloorConversation(NPCController fur)
        {
            void Reply() => FurAsk(fur, 0, "Keep up the good work.",
                ("Thanks.", () => FurTomboyConversation(fur)),
                ("... no harsh attacks today?", () => FurTalk(fur, 1,
                    "Nope.\nWhy?", () => FurTomboyConversation(fur))));
            return FurAsk(fur, 0, "I hear through the grapevine that you're doing pretty well.",
                ("You're making me blush.", Reply),
                ("That's me!  I'm terrific.", Reply));
        }

        private void FurTomboyConversation(NPCController fur)
        {
            void Reply() => FurAsk(fur, 0, "What?  But I'd always say things that harm you, without even thinking.",
                ("Cause you were unreasonable.", () => FurTalk(fur, 3,
                    "So, {name}, you were angry because I wouldn't apologize even though I knew I was wrong.",
                    () => FurTomboyResolution(fur))),
                ("I don't get hurt that easily.", () => FurTomboyResolution(fur)));
            FurTalk(fur, 0, "Mrs. Lin says that I have become a much better lady and that I have become much more modest.", () =>
                    FurAsk(fur, 0, "Do you think so too, {name}?",
                        ("I liked the tomboy.", Reply),
                        ("I like the way you are now.", Reply)));
        }

        private void FurTomboyResolution(NPCController fur) =>
            FurAsk(fur, 3, "Huh?",
                ("You're a big-hearted lady, Fur.", () => FurMusicBoxReady(fur)),
                ("I'm a man enough.", () => FurMusicBoxReady(fur)));

        private void FurMusicBoxReady(NPCController fur)
        {
            void Reply() => FurSequence(fur, 0, () => AdvanceTownStory("fur", FurMusicBox),
                "Whew, chuckle.",
                "That's a relief.  There was so much stress accumulating, I thought I would die.",
                "'Cuz I enjoy teasing you more than anything in the world.",
                "{name}!  Luv ya!");
            FurTalk(fur, 3, "Hmm.  {name}...", () =>
                FurAsk(fur, 3, "Then does that mean I can attack you with harsh jokes like before?",
                    ("Of course!", Reply),
                    ("But take it easy Fur.", Reply)));
        }

        private System.Collections.IEnumerator PlayFurMusicBoxScene()
        {
            if (_furMusicBoxScenePlaying || !InGeneralStore || StoryStage("fur") != FurMusicBox) yield break;
            _furMusicBoxScenePlaying = true;
            SetGeneralStorePage(GeneralStorePage.Closed);
            yield return null;
            var fur = FindStoryActor("fur");
            if (!fur || !InGeneralStore) { _furMusicBoxScenePlaying = false; yield break; }
            Vector3 home = fur.transform.position;
            yield return PlayStoryWalk(fur, home + Vector3.right * 0.38f, 0.28f);
            if (!fur || !InGeneralStore) { _furMusicBoxScenePlaying = false; yield break; }
            fur.transform.position = home;
            // TOWN.BIN 0x4104F6–0x410692.
            PlayRetailSound(RetailSfx.Confirm);
            FurSequence(fur, 0, () =>
                {
                    AdvanceTownStory("fur", FurGhoshScene);
                    SetGeneralStorePage(GeneralStorePage.Buy);
                    _furMusicBoxScenePlaying = false;
                },
                "Welcome.",
                "We got something re-ally rare today.  It's a mechanism called the music box.",
                "Look, when you open the top like this, you can hear beautiful music.",
                "It would be the perfect present for a girl.",
                "I'm certain that whoever gets this will fall in love with you in an instant.");
        }

        private System.Collections.IEnumerator PlayFurGhoshScene()
        {
            if (_furGhoshScenePlaying || !InGeneralStore || StoryStage("fur") != FurGhoshScene) yield break;
            _furGhoshScenePlaying = true;
            SetGeneralStorePage(GeneralStorePage.Closed);
            yield return null;
            var fur = FindStoryActor("fur");
            if (!fur || !InGeneralStore) { _furGhoshScenePlaying = false; yield break; }
            if (!FindStoryActor("fur_ghosh")) SpawnStoryResident("ghosh", "fur_ghosh", "Ghosh", default);
            var ghosh = FindStoryActor("fur_ghosh");
            if (!ghosh) { _furGhoshScenePlaying = false; yield break; }
            ghosh.gameObject.SetActive(true);
            Vector3 stop = fur.transform.position + Vector3.left * 0.8f;
            ghosh.transform.position = stop + Vector3.left * 1.2f;
            yield return PlayStoryWalk(ghosh, stop, 0.5f);
            if (!fur || !ghosh || !InGeneralStore) { _furGhoshScenePlaying = false; yield break; }

            // TOWN.BIN 0x40B17B–0x40B7AE. Fur sets the price and Ghosh repeats it.
            FurTalk(fur, 0, "Welcome...\nbut what are you doing all the way up there?", () => FurGhoshSale(fur, ghosh));
        }

        private void FurGhoshSale(NPCController fur, NPCController ghosh)
        {
            void GhoshNoticesKoh() => StoryAsk(ghosh,
                "Oh, {name}, I didn't notice you. You should not be in Ms. Fur's store.\nIt'll bring down the class of the store.",
                GhoshPortrait,
                ("What about you?", () => FurGhoshStoreReply(fur, ghosh, false)),
                ("He's blocking business, Fur.", () => FurGhoshStoreReply(fur, ghosh, true)));

            void FurClosesSale() => FurSequence(fur, 0, () => GhoshTalk(ghosh,
                    "......\nAh, no... I'll come again.", GhoshNoticesKoh),
                "My, what should I do.",
                "Even if it's a lie, I'm thrilled to hear those words from someone as charming as you.",
                "Chuckle.\nI'm in receipt of 1000 G.\nThank you very much.",
                "Anything else?");

            void GhoshPays() => GhoshSequence(ghosh, FurClosesSale,
                "Only...only 1000 G.",
                "Ha, ha, ha.  That's play money to me.  I will pay billions of Gs to see your beautiful smile.");

            GhoshTalk(ghosh, "Ms. Fur.  When you look at me, the iris of your eyes send a ray right through my heart.", () =>
                    FurSequence(fur, 1, GhoshPays,
                        "Chuckle...\nYou're such a kidder,\nMr. Ghosh.",
                        "Three Cream. that will be 1000 G."));
        }

        private void FurGhoshStoreReply(NPCController fur, NPCController ghosh, bool callsOutGhosh)
        {
            string english = callsOutGhosh
                ? "Ah... no... no I've got no intention of doing that. I'm leaving."
                : "Of... of course I'm okay. How could you say that! I'm leaving.";
            GhoshTalk(ghosh, english, () =>
            {
                if (ghosh) StartCoroutine(PlayGhoshDeparture(ghosh, Vector3.left));
                FurGhoshHonestyQuestion(fur);
            });
        }

        private void FurGhoshHonestyQuestion(NPCController fur) =>
            FurAsk(fur, 0, "Welcome.",
                ("Were you being honest?", () => FurTalk(fur, 0,
                    "When I'm speaking with a customer I dislike, I don't necessarily say what I feel, you know.",
                    () => FurGhoshLikeQuestion(fur, "Discussions might tend to be positive but more than needed."))),
                ("Did you lie?", () => FurGhoshLikeQuestion(fur,
                    "When I don't like a customer, I often charge more.")));

        private void FurGhoshLikeQuestion(NPCController fur, string english)
        {
            void Reply() => FurTalk(fur, 3, "Ah... yeah, I guess so.", () => FurGhoshInsult(fur));
            FurAsk(fur, 0, english,
                ("That means you like me.", Reply),
                ("You mean you like me?", Reply));
        }

        private void FurGhoshInsult(NPCController fur) =>
            FurTalk(fur, 1, "... before I can ever dislike you, {name}, you're miserable, so I feel sorry for you.", () =>
                FurAsk(fur, 1, "You're ugly, short, look poor, and your father was found lying dead somewhere, and... ohh...",
                    ("Hey that's too much!", () => FurGhoshResponse(fur, true)),
                    ("You're absolutely right.", () => FurGhoshResponse(fur, false))));

        private void FurGhoshResponse(NPCController fur, bool defendedKoh)
        {
            void DemandApology() => FurTalk(fur, 1, "Shut up.If you're going to go on complaining, get out of the store!  ......", () =>
                    FurTalk(fur, 2, "Done it again.\nI'm such a fool.", () =>
                        FinishFurGhoshScene(FurPathNone)));

            if (defendedKoh)
            {
                FurTalk(fur, 4, "... w-what.\nwhat are you getting all excited about, {name}.", () =>
                        FurTalk(fur, 1, "Chuckle... who do you think you are talking back to me like that, anyway.", () =>
                                FurAsk(fur, 1, "Oh well, forget it.",
                                    ("Forget it.", () => FinishFurGhoshScene(FurPathWalkedAway)),
                                    ("Apologize.", DemandApology))));
                return;
            }
            FurAsk(fur, 1, "......\n{name}, haven't you got any pride in yourself?",
                ("I don't.", () => FinishFurGhoshScene(FurPathWalkedAway)),
                ("You can apologize to me.", DemandApology));
        }

        private void FinishFurGhoshScene(int path)
        {
            TownSaveVariables.SetInt(FurGhoshPathKey, path);
            TownRetailScriptFlags.CreatePersistent().SetBit(FurQuarrelFlag);
            AdvanceTownStory("fur", FurApologyTalk);
            _furGhoshScenePlaying = false;
        }

        private bool FurAfterGhoshConversation(NPCController fur)
        {
            return TownSaveVariables.GetInt(FurGhoshPathKey) switch
            {
                FurPathForgiven => FurForgivenPath(fur),
                FurPathUnforgiven => FurUnforgivenPath(fur),
                FurPathWalkedAway => FurWalkedAwayPath(fur),
                _ => FurApologyStoreMenu(fur)
            };
        }

        // TOWN.BIN 0x40C078. All three replies lead to the apology.
        private bool FurApologyStoreMenu(NPCController fur)
        {
            void Reply() => FurApologyConversation(fur);
            return FurAsk(fur, 2, "Oh... {name}.\nWelcome...",
                ("I've come to buy.", Reply),
                ("I've come to sell.", Reply),
                ("I'm just looking.", Reply));
        }

        private void FurApologyConversation(NPCController fur) =>
            FurSequence(fur, 2, () => FurAsk(fur, 2, "I'm terribly sorry.",
                    ("I accept your apology.", () => FurAcceptedApology(fur)),
                    ("I'll never forgive you.", () => FurNeverForgive(fur))),
                "Why are you the same as always? Aren't you still angry? You've gotta be angry.",
                "Be angry. I'm the worst, aren't I?",
                "I got caught up in our conversation and spoke before thinking, and ended up saying terrible things to you.");

        private void FurAcceptedApology(NPCController fur) =>
            FurSequence(fur, 4, () => FurAsk(fur, 3, "Oops, did I say something I shouldn't again?",
                    ("I know you were just kidding.", () => FurApologyRelief(fur)),
                    ("Watch your mouth.", () => FurAsk(fur, 2,
                        "Sorry, I'll be more careful.\nI'll be sure not to say anything harsh.",
                        ("I was kidding myself.", () => FurApologyRelief(fur)),
                        ("I like your joke.", () => FurApologyRelief(fur))))),
                "Oh!  Thank you {name}.\nThat's so great.",
                "I didn't know what to do with myself.  You're something, {name}, a real man.",
                "You're not like the other shorties running around.");

        private void FurNeverForgive(NPCController fur)
        {
            FurTalk(fur, 3, "You're right.\nIt's not something that can easily be forgiven.", () => FurSetPendingPath(FurPathUnforgiven));
        }

        private void FurApologyRelief(NPCController fur) =>
            FurTalk(fur, 0, "Hmm.  {name}.\n......\nThat's a relief, 'cuz I enjoy teasing you more than anything in the world.",
                () => FurSetPendingPath(FurPathForgiven));

        private void FurSetPendingPath(int path)
        {
            TownSaveVariables.SetInt(FurGhoshPathKey, path);
            PersistTownProgress();
        }

        private bool FurWalkedAwayPath(NPCController fur) =>
            FurAsk(fur, 1, "What?  Whaddaya want?",
                ("Wanna talk with you.", () => FurTalk(fur, 1,
                    "Well, I've got nothing to talk to you about.")),
                ("I don't like you now.", () => FurTalk(fur, 1,
                    "I don't like you either,\n{name}.",
                    () => FurSetPendingPath(FurPathUnforgiven))));

        private bool FurForgivenPath(NPCController fur) =>
            FurAsk(fur, 4, "Welcome.\nHey, looking good as always. Are you here today to shop?\n... or just to see my face?",
                ("I've come to buy.", () => SetGeneralStorePage(GeneralStorePage.Buy)),
                ("I've come to sell.", FurOpenStore),
                ("I've come to see you.", () => FurSeeYouPath(fur)));

        private void FurSeeYouPath(NPCController fur)
        {
            void Reply() => FurSequence(fur, 4, () => FurGhoshReconciliation(fur),
                "Because I'm usually not that modest, right!?  {name}, you're really watching me.",
                "How should I say it, you don't agree with what you don't believe in, you're always so serious.",
                "That's whet is so great about you,  ... the biggest and the only thing.");

            FurTalk(fur, 4, "Really!?\nI know exactly how you feel.", () => FurAsk(fur, 4,
                    "After we had that fight, why did you come here as always?",
                    ("I miss your joke.", Reply),
                    ("Cause I like you.", Reply)));
        }

        // TOWN.BIN 0x40CC3A–0x40D39F. The second sale reflects the reconciliation.
        private void FurGhoshReconciliation(NPCController fur)
        {
            if (!FindStoryActor("fur_ghosh_reconcile")) SpawnStoryResident("ghosh", "fur_ghosh_reconcile", "Ghosh", default);
            var ghosh = FindStoryActor("fur_ghosh_reconcile");
            if (!ghosh)
            {
                FurReconciliationAfterSale(fur);
                return;
            }
            ghosh.gameObject.SetActive(true);

            void GhoshLeaves() => GhoshTalk(ghosh, "{name}!!!\nThat's gotta be a lie!  What is this world coming to!", () =>
                {
                    if (ghosh) StartCoroutine(PlayGhoshDeparture(ghosh, Vector3.left));
                    FurReconciliationAfterSale(fur);
                });

            void FurAnswersGhosh() => FurSequence(fur, 0, () =>
                    GhoshTalk(ghosh, "...... and who is this \"man\" you're talking about.", () =>
                            FurTalk(fur, 4, "The person I'm looking at right now.", GhoshLeaves)),
                "No, you've done nothing at all.",
                "It's just that... my view of what a man should be has been polished.");

            void FurTakesPayment() => FurTalk(fur, 0, "I'm in receipt of 2000 G.\nThank you very much.\nAnything else?", () =>
                    GhoshTalk(ghosh, "Ah, no... Have I done something to make you upset?", FurAnswersGhosh));

            GhoshTalk(ghosh, "Ms. Fur.  When you look at me, the iris of your eyes sends a ray right through my heart.", () =>
                    FurTalk(fur, 0, "Is that so?\nThree Cream.\nThat will be 2000 G.", () =>
                            GhoshSequence(ghosh, FurTakesPayment,
                                "Only...only 2000 G.\nHa, ha, ha.  That's play money to me.",
                                "I will pay billions of Gs to see your beautiful smile.")));
        }

        private void FurReconciliationAfterSale(NPCController fur)
        {
            void Finish() => FurFinishBranch(FurPathForgiven);
            FurAsk(fur, 4, "Welcome.  {name}.",
                ("Take it easy Fur.", () => FurSequence(fur, 4, Finish,
                    "After meeting someone with a deep heart like yours, it seemed stupid to serve people like that.",
                    "Who do you think that someone is?  It's the person that you know most about, {name}.",
                    "Then again, it might be the person you know least about.")),
                ("Yes, I'm a \"man\".", () => FurTalk(fur, 1,
                    "You'd gross me out if you were a woman.", Finish)));
        }

        private bool FurUnforgivenPath(NPCController fur) =>
            FurAsk(fur, 1, "What?  Whaddaya want?",
                ("Wanna talk with you.", () => FurTalk(fur, 1,
                    "Well, I've got nothing to talk to you about.")),
                ("I don't like you now.", () => FurSequence(fur, 2,
                    () => FurRevisitArgument(fur),
                    "I told you, I don't like you either, {name}.",
                    "I can't stand a man with too much pride who keeps bragging about himself, but I also can't stand a man who's got no pride.",
                    "I'm talking about our fight the other day.")));

        private void FurRevisitArgument(NPCController fur)
        {
            void ReopenShop() => FurTalk(fur, 4, "Hi-ya {name}.\nWelcome.\n... so what do you want today?", () =>
                {
                    FurFinishBranch(FurPathUnforgiven);
                    FurOpenStore();
                });
            void FinalReply() => FurSequence(fur, 0, ReopenShop,
                "Uhh, umm...\nI...\n......",
                "I'm sorry.  I'm sorry.");
            void AskWhy() => FurAsk(fur, 3, "What?",
                ("You made me sad Fur...", FinalReply),
                ("Because it was you...", FinalReply));
            void Surprised() => FurAsk(fur, 3, "Huh!?",
                ("But...", AskWhy),
                ("Just the same...", AskWhy));
            FurAsk(fur, 2, "After being told off like that, how could you remain as if nothing's been said?",
                ("It's what everyone tells me.", Surprised),
                ("I'm used to it now.", Surprised));
        }

        private void FurFinishBranch(int path)
        {
            TownSaveVariables.SetInt(FurGhoshPathKey, path);
            TownRetailScriptFlags.CreatePersistent().ClearBit(FurQuarrelFlag);
            AdvanceTownStory("fur", FurFinalScene);
        }

        private bool FurFinalConversation(NPCController fur)
        {
            if (TownSaveVariables.GetInt(TownReputation.HighestFloorKey) < 26)
                return FurWaitingStore(fur);
            return FurAsk(fur, 4, "Welcome.\nHow do you feel being treated like a big man?",
                ("I've always been top notch.", () => FurFinalPages(fur)),
                ("It's not a bad feeling.", () => FurFinalStoreChoices(fur)));
        }

        // TOWN.BIN 0x40FB06–0x40FD6E.
        private bool FurWaitingStore(NPCController fur) =>
            FurTalk(fur, 1, "I was waiting for you, {name}.", () =>
                FurTalk(fur, 1, "The highlight of my day is to watch you come in, think thoroughly whether or not a 10G purchase is worthwhile, and decide not to buy it.", () =>
                        FurAsk(fur, 1, "Go ahead, show me again today.",
                            ("I've come to buy.", () => SetGeneralStorePage(GeneralStorePage.Buy)),
                            ("I've come to sell.", FurOpenStore),
                            ("!!!!  I'm going home!", () => FurTalk(fur, 4,
                                "Aaaaah!\nYou always take me too seriously.\nI'm joking.  Just joking.  Look around, see what we have!", FurOpenStore)))));

        // TOWN.BIN 0x41006E–0x4104A6.
        private void FurFinalPages(NPCController fur) =>
            FurSequence(fur, 4, () => FurFinalStoreChoices(fur),
                "Well, yes.\nNo matter how badly you're put down, you don't go around getting all upset.",
                "That's certainly one of your qualities, {name}.  That's why I can tease you without worry.");

        private void FurFinalStoreChoices(NPCController fur) =>
            FurSequence(fur, 4, () => FurAsk(fur, 0, "... so, what do you want today?",
                    ("I've come to buy.", () => CompleteFurStory(GeneralStorePage.Buy)),
                    ("I've come to sell.", () => CompleteFurStory(GeneralStorePage.Services)),
                    ("I'm just looking.", () => FurTalk(fur, 0, "Thanks a lot, come again.", () => CompleteFurStory(GeneralStorePage.Closed)))),
                "But even with all that money, your stingy nature has not changed, has it?");

        private System.Collections.IEnumerator PlayFurFinalScene()
        {
            if (_furGhoshScenePlaying || !InGeneralStore || StoryStage("fur") != FurFinalScene ||
                TownSaveVariables.GetInt(TownReputation.HighestFloorKey) < 26) yield break;
            _furGhoshScenePlaying = true;
            SetGeneralStorePage(GeneralStorePage.Closed);
            yield return null;
            var fur = FindStoryActor("fur");
            if (!fur || !InGeneralStore) { _furGhoshScenePlaying = false; yield break; }
            _furGhoshScenePlaying = false;
            FurFinalConversation(fur);
        }

        private void CompleteFurStory(GeneralStorePage page)
        {
            var flags = TownRetailScriptFlags.CreatePersistent();
            flags.ClearBit(FurQuarrelFlag);
            flags.SetBit(FurLoveFlag);
            TownSaveVariables.SetBool("quest.fur.complete", true);
            AdvanceTownStory("fur", StoryComplete);
            SetGeneralStorePage(page);
        }

        private bool FurPoolStory(NPCController fur)
        {
            // TOWN.BIN 0x535863–0x535B65.
            const int price = 100;
            void AskForPayment() => FurAsk(fur, 5, "No need to hesitate.\nFor 100 G, stare at me as long as you wish.",
                ("That's reasonable.", () =>
                {
                    if (_gold < price)
                    {
                        FurTalk(fur, 5, "You don't have the money.");
                        return;
                    }
                    _gold -= price;
                    PersistTownProgress();
                    FurTalk(fur, 5, "Get out of here,\nof course I'm serious.\n(Fur takes 100 G.)");
                }),
                ("Why should I pay!", () => FurTalk(fur, 5,
                    "You're not only a pervert, you're also stingy!")));

            return FurAsk(fur, 5, "Oh, it's you, {name}.\nSo you came to see me in my swimsuit.",
                ("That's right.", () => FurTalk(fur, 5,
                    "Well, that's natural.\nFor the privilege of viewing this beautiful body, you'd wanna pay me 100 G,\nwouldn't you?", AskForPayment)),
                ("Nope.", AskForPayment));
        }

        private void FurWakeUpStory(NPCController fur, bool survived)
        {
            if (!survived)
            {
                // TOWN.BIN 0x41B5E4–0x41B8FD.
                FurTalk(fur, 3, "Oh, {name}!\nYou're awake...\nThank goodness.", () =>
                    FurSequence(fur, 0, () => FurTalk(fur, 3,
                            "{name}, you've got to take better care of yourself."),
                        "You'd better thank that tamed monster.\nHe dragged you all the way back here.",
                        "If not for him, you'd be wrecked in that tower by now.",
                        "That would mean good-bye with you without even the chance to look after your wounds!",
                        "As stupid as you are, {name}, I would never forgive you for letting something stupid like that happen to you.\nI'm not kidding..."));
                return;
            }

            if (TownSaveVariables.GetInt(TownReputation.HighestFloorKey) >= 39 &&
                !TownSaveVariables.GetBool(BeldoClearedKey))
            {
                FurWakeUpBeforeBeldo(fur);
                return;
            }

            // TOWN.BIN 0x416BDB–0x416FAB.
            void GoToTheTower() => FurSequence(fur, 0, null,
                "You're going to the tower today too, aren't you?\nYou're not the brightest,\nwhich worries me a bit.",
                "Go out and make some cash!");
            FurTalk(fur, 0, "Good Morning, {name}!\nYou've got to get up!\n......", () =>
                FurAsk(fur, 1, "Hey! {name}!\nGet up or your brain's going to start melting!\nYou're pretty dull as it is, do you want that to get worse?",
                    ("Who are you calling dumb!?", () => FurTalk(fur, 4,
                        "Oh!  Were you listening?", GoToTheTower)),
                    ("Okay, okay, I'll get up.", () => FurTalk(fur, 1,
                        "You realize you've got a cutie like me closing shop and coming here to wake you up,\nand still you continue to sleep!", GoToTheTower))));
        }

        private void FurWakeUpBeforeBeldo(NPCController fur)
        {
            // TOWN.BIN 0x41AA65–0x41AC64.
            void Reply() => FurTalk(fur, 4, "{name}!");
            FurSequence(fur, 3, () => FurAsk(fur, 3,
                    "{name}, you mind if I stuck closer to you for a little while?",
                    ("I mind, stay where you are.", Reply),
                    ("No, I don't mind, go ahead.", Reply)),
                "Looks like it won't be long until you confront Beldo.\n...",
                "Come on, why should I have to worry about this guy...",
                "You realize how difficult it's going to be for me to wait for you downstairs?");
        }

    }
}
