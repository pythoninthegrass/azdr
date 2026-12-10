namespace AzureDreamsReimagined
{
    public sealed partial class TowerGameController
    {
        // Retail dialogue recovered from TOWN.BIN 0x62C026-0x636C9E.
        private const string ShielaReadingKey = "town.shiela.reading";
        private const int QuestionsPerReading = 5;

        private static readonly TownStoryLine[] LoveQuestions =
        {
            new("Would you like to play outside if the weather is good?"),
            new("Can you laugh and listen to selfish remarks by a person you like?"),
            new("Would you like the woman to be a family oriented person?"),
            new("Do you think money is everything?"),
            new("Are you a good listener?"),
            new("Do you think someone bugs you loves you in that person's heart?"),
            new("Do you think slyness is necessary to live on?"),
            new("When being kind to someone, do you think it should be done without being obvious about it?"),
            new("Would you say a tomboy type of woman would be your type?"),
            new("Do you think flowers are beautiful because they do not last forever?"),
            new("Do you believe making something yourself will lead to greater joy?"),
            new("Do you feel uneasy unless you are doing something?"),
            new("Are you the type that can focus on one thing and one thing only?"),
            new("Do you like people that have confidence in their actions?"),
            new("Are you unable to leave someone alone when they are depressed?"),
            new("Do you like cultural things?"),
            new("Do you think you are good at making people laugh at dirty jokes?"),
            new("Do you often see yourself judging people by their appearances?"),
            new("Do you have more fun being with your buddies than with girls?"),
            new("Would you rather not even think about going out with a girl?"),
            new("Do you often think about falling in love with a good looking man?"),
            new("Do you think not to fight those that are weak?"),
            new("Funny to say so yourself, but do you consider yourself spoiled?"),
            new("Do you believe dreams are achieved without the help of others?"),
            new("Do you think that you are broad-minded?"),
            new("Do you feel that being somewhat self centered helps you gain identity?"),
            new("Do you find you do not know how someone feels from time to time?"),
            new("Are you happy just thinking of the person you like?"),
            new("Do you find childishness in an adult woman attractive?"),
            new("To you, is being a good cook a prerequisite for a lover?"),
            new("Do you feel that there are times you must have the courage to step away from the one you love?"),
        };

        private static readonly TownStoryLine[] CombatQuestions =
        {
            new("Do you like animals?"),
            new("Do you believe you take good care of others?"),
            new("Are you interested in mystical things?"),
            new("Have you felt an urge to use magic?"),
            new("Have you been told that you were short tempered?"),
            new("Do you feel that allies are wonderful to have?"),
            new("Are you better at individual sports than team sports?"),
            new("Do you feel that you presently do not have time to think of anyone other than yourself?"),
            new("Do you feel you absolutely do not want to get involved in anything complicated?"),
            new("Are you normally quick to throw old items away, even if you've been close to it for years?"),
            new("Are you totally against evil?"),
            new("Do you consider mathematics a nightmare?"),
            new("Do you often find yourself acting as a mediator in a fight?"),
            new("Generally, do you take good care of things?"),
        };

        private static readonly TownStoryLine[] LifeQuestions =
        {
            new("Between work and love, what's important is love, right?"),
            new("Do you believe you cannot live through life alone?"),
            new("Are you the type that can easily get excited and then easily calm down?"),
            new("Is there somebody of the opposite sex that you truly love?"),
            new("Are you very shy around other people?"),
            new("Do you hate to lose?"),
            new("Do you dislike studying?"),
            new("Do you think that you have more patience than the average person?"),
            new("Do you feel that you'd like to conquer life itself?"),
            new("Are you easily swayed by other people's opinions?"),
            new("Do you feel that people can become stronger because there are other people that are there to support them?"),
            new("Window shopping is wonderful, isn't it?"),
            new("If your friend was hurt, would you not be able to sit still?"),
            new("Do you feel that there's nothing better than to earn easy money?"),
            new("Would you be able to give up your feelings for a girl to a love rival if that love rival was your friend?"),
            new("It's a great feeling to see an increase in the number of items in your room, isn't it?"),
            new("Are you the kind of person that will never forget the feeling of gratefulness under any situation?"),
            new("Do you frequently feel that you need someone that will root for you?"),
            new("Are you good at taking care of animals?"),
            new("Do you feel you are finally at peace with yourself?"),
            new("Do you feel that gambling is not a good thing?"),
            new("You do enjoy games, don't you?"),
        };

        private static readonly TownStoryLine[] LoveResults =
        {
            new("Haw! I can see the perfect woman for you! That woman is a bit on the vicious side, but is very kind hearted... you could say she's a healthy and pretty woman. To have her notice you, you must support her dream. You might think of her as a hard-to-handle tomboy, but deep inside there is no doubt she is very much a lady. Sometimes you can't see the forest for the trees. Pay special attention to that."),
            new("Haw! I can see the perfect woman for you right here in my crystal ball! Ironically, I can also see the [Flame of Destiny] with it. It may be that this person is a sister of your arch rival. To have her notice you, your manliness might be the key. A location of beauty, such as the fountain at the park, may be the place fit for her."),
            new("Haw! I can see the perfect woman for you! That woman appears to have a realistic sense of spending, and may often be saying things that upset you. The person is very shy, and hides her true feelings. Your lucky item is octopus dumplings. Good luck!"),
            new("Haw! I can see the perfect woman for you! She is a very family oriented and clear minded person. She will be an excellent wife! To have her notice you, bring out the motherhood side of her. Eating everything on your plate is a main ingredient to your good health."),
            new("Haw! I can see the perfect woman for you! In one word this person can be compared to a star. But the destiny of this star is headed on a different road from your own. Depending on your actions, you may meet this star. Your lucky color is [Blue]. Anyway, Blue, think Blue."),
            new("Haw! I can see the perfect woman for you! First you will meet each other in a bar without knowing the existence of each other... and then, love in the air! A star needs the light of the sun to shine brightly. You must be her sun to fulfill her dream."),
            new("Haw! I can see the perfect woman for you! She's a cute girl, younger than yourself. It appears here that you have not met this person yet. I see lots of books. That should be enough to give you an idea, right?"),
            new("Haw! I can see the perfect woman for you! She dislikes having men even talk to her. Continue to talk to her, and she will open up her heart. Be careful, though. She is one young lady you don't want as an enemy."),
            new("Haw! I can see the perfect woman for you! Her aura is much weaker than what you would normally expect from a girl. Your lucky zone is the hospital. Always tell yourself that you truly want to meet this girl. Good luck!"),
            new("Haw! I can see the perfect woman for you! She's a cute person you'd want to take good care of. The lucky item is an herb that I have never seen before. Depending on your actions, you may completely change the life of a young lady. Be very careful."),
            new("Haw! I can see the perfect woman... what? No, a man... what am I seeing? The perfect man for you is brought up by rich parents, stingy, a show-off, and arrogant. Seeing how much he loves women, perhaps there is no way to have him think seriously of you."),
        };

        private static readonly TownStoryLine[] CombatResults =
        {
            new("Hah! I see it! The one thing you lack the most when you fight is how to control your familiars! Other monsters have feelings too. Pay special attention to their physical and magical powers. The best place to return monsters is in the Monster Hut. I pray for your health."),
            new("Hah! I see it! The one thing you lack the most when you fight is how to use your tools! Pay attention to the timing, direction, placement and height of the target. Many misses can be caused by simple misunderstandings. I pray for your health."),
            new("Hah! I see it! The one thing you lack the most when you fight is magic. Fire, water and wind are the three categories. For fire monsters use water magic; for water monsters use wind magic; for wind monsters use fire magic. Your specific commands make the difference. I pray for your health."),
            new("Hah! I see it! The one thing you lack the most when you fight is how to use your weapons. You cannot leave all the fighting to your monsters. Use one weapon well and keep getting better at it. Choose weapons depending on who you are fighting. I pray for your health."),
            new("Hah! I see it! The one thing you lack the most when you fight is knowing your enemy first! Study their physical and magical levels, magic and special powers. Even harmless-looking monsters may have unusual defenses. I pray for your health."),
            new("Hah! I see it! The one thing you lack the most when you fight is fusion! The post fusion monster will be of the stronger category, and its appearance will be that of the higher level monster. Fusing monsters without magic can still produce new magic or increase basic status."),
        };

        private static readonly TownStoryLine[] LifeResults =
        {
            new("Haw! I can see it. This is the exciting lifestyle I recommend to you! Start placing an emphasis on your love life. It is more than possible to have a Monsbaiya woman fall in love with you!"),
            new("Haw! I can see it. Collect all the monsters you can. Obtain every type of familiar that exists in Monsbaiya, accommodate them in your home, and collect every page of the illustrated monster book."),
            new("Haw! I can see it. Throw your heart and soul into volunteer work! Provide donations to places like the temple and hospital. Being appreciated by the people is not a bad feeling."),
            new("Haw! I can see it. Enjoy your life to the fullest! A gambler's life! How about building facilities such as a casino, or a horse track? That depends on whether the local carpenter knows how to build those."),
            new("Haw! I can see it. Thank your mother! Take good care of your mother. Your mother brought you up alone through tough times. By making your house bigger using the money you've earned, she will be relieved."),
            new("Haw! I can see it. A lifestyle full of entertainment suits you! You could build an entertainment center, a bowling center and a pool. Just imagine the girl of your dreams in a swimsuit!"),
            new("Haw! I can see it. The total conquest of the Monster Tower! You, along with your most loyal monsters, heading for the top level of the tower! What could be waiting at the final level?"),
            new("Haw! I can see it. Enjoy your life collecting items! This city sells an abundance of items. Consider the Aura Bike: it is pricey, but any collector would go crazy for it."),
        };

        private bool ShielaConsultation(NPCController npc) => ShielaSequence(npc, () => StoryAsk(npc,
            "Would you like to know your fortune?",
            ("Yes", () => ShielaTopics(npc)),
            ("Charge — 200 G", () => ShielaChargeMenu(npc)),
            ("I won't believe what you say", () => ShielaSequence(npc, null,
                new TownStoryLine("Haw! Don't kid around with me."), new TownStoryLine("I'm even giving away a prize of a special pendant that makes a person's love come true just by wearing it, to a lucky winner...")))),
            new TownStoryLine("Welcome to the Fortune Telling Palace."), new TownStoryLine("I'm Mademoiselle Shiela, known as the mother of Monsbaiya."));

        private bool ShielaTopics(NPCController npc) => StoryAsk(npc, "What would you like me to look into today?",
            ("Charge — 200 G", () => ShielaChargeMenu(npc)),
            ("On my love life", () => ShielaBegin(npc, LoveQuestions, LoveResults, new TownStoryLine("Haw! You're still young, naturally this is what you want to know. All right. Relax and answer my questions."))),
            ("On how to fight", () => ShielaBegin(npc, CombatQuestions, CombatResults, new TownStoryLine("Haw! You're very clear-minded person. It has to do with your work, doesn't it? All right. Relax and answer my questions please."))),
            ("On how to enjoy life", () => ShielaBegin(npc, LifeQuestions, LifeResults, new TownStoryLine("Haw! There's no limit to the number of ways on how. All right. Relax and give me answers to my questions."))));

        private void ShielaBegin(NPCController npc, TownStoryLine[] questions, TownStoryLine[] results, TownStoryLine intro)
        {
            int reading = TownSaveVariables.GetInt(ShielaReadingKey);
            TownSaveVariables.SetInt(ShielaReadingKey, reading + 1);
            PersistTownProgress();
            ShielaSequence(npc, () => ShielaQuestion(npc, questions, results, reading, 0, 0), intro);
        }

        private void ShielaQuestion(NPCController npc, TownStoryLine[] questions, TownStoryLine[] results, int reading, int index, int yes)
        {
            if (index >= QuestionsPerReading)
            {
                ShielaSequence(npc, () => ShielaAfterReading(npc), results[(reading + yes) % results.Length]);
                return;
            }

            TownStoryLine question = questions[(reading * QuestionsPerReading + index) % questions.Length];
            StoryAsk(npc, question.English,
                ("Yes", () => ShielaQuestion(npc, questions, results, reading, index + 1, yes + 1)),
                ("No", () => ShielaQuestion(npc, questions, results, reading, index + 1, yes)));
        }

        private void ShielaAfterReading(NPCController npc) => StoryAsk(npc,
            "Is there anything else you would like to know?",
            ("Yes there is", () => ShielaTopics(npc)),
            ("I'm leaving", () => ShielaSequence(npc, null,
                new TownStoryLine("Thank you very much."), new TownStoryLine("Come back again whenever you have something on your mind."), new TownStoryLine("I, Mademoiselle Shiela, mother of Monsbaiya, shall solve your problems."))));

        private bool ShielaSequence(NPCController npc, System.Action next, params TownStoryLine[] lines)
        {
            void Show(int index)
            {
                if (index >= lines.Length) { next?.Invoke(); return; }
                StoryTalk(npc, lines[index].English, () => Show(index + 1));
            }
            Show(0);
            return true;
        }
    }
}
