using System;
using UnityEngine;

namespace AzureDreamsReimagined
{
    public sealed partial class TowerGameController
    {
        private enum KewneGateQuestion { Reason, Alone, Join, JoinAgain, HeroName, Tutorial }
        private KewneGateQuestion _kewneGateQuestion;
        private string[] _kewneGateLines;
        private Action _kewneGateNext;
        private string _kewneNameDraft="Kewne";
        private bool KewneMeetingHasChoices => _kewneMeeting is KewneMeeting.Question or KewneMeeting.Naming;

        private void BeginKewneGateDialogue()
        {
            _kewneNameDraft="Kewne";
            KewneGateLines(AskKewneReason,
                "Are you headed to the tower to tame monsters?");
        }
        private void KewneGateLines(Action next,params string[] lines)
        {
            _kewneGateLines=lines;_kewneGateNext=next;_kewneIntroPage=0;
            _kewneMeeting=KewneMeeting.Introduction;
            SetKewneMeetingLine(lines[0]);
        }
        private void KewneAsk(KewneGateQuestion question,string english)
        {
            _kewneGateQuestion=question;_kewneMeetingSelection=0;_kewneMeeting=KewneMeeting.Question;
            SetKewneMeetingLine(english);
        }
        private void AskKewneReason()=>KewneAsk(KewneGateQuestion.Reason,
            "Easy there. I came to talk, not to fight.");
        private void AskKewneAlone()=>KewneAsk(KewneGateQuestion.Alone,
            "Wait. Is anyone going into the tower with you?");
        private void TellKewneStory()=>KewneGateLines(AskKewneJoin,
            "You can't take this by yourself right now.\nYou have a magic collar, don't you? I can smell it.",
            "Believe or not, I once used to be a familiar for a great monster tamer.",
            "But my master passed away. And now I'm a lonely familiar.",
            "And people want to have nothing to do with me, since I know the human language.",
            "But I can't lower myself to become a monster now, they just live by instinct.");
        private void AskKewneJoin()=>KewneAsk(KewneGateQuestion.Join,
            "How about it? Will you take me with you?");
        private void AskKewneJoinAgain()=>KewneAsk(KewneGateQuestion.JoinAgain,
            "What do you say? That collar could make us partners.");
        private void BeginKewneNaming()
        {
            _kewneMeeting=KewneMeeting.Naming;
            SetKewneMeetingLine("Then we're partners! What should I answer to?");
        }
        private void ConfirmKewneName()
        {
            _kewneNameDraft=string.IsNullOrWhiteSpace(_kewneNameDraft)?"Kewne":_kewneNameDraft.Trim();
            KewneGateLines(AskKewneHeroName,
                $"Hmm... {_kewneNameDraft}.\nI could get used to that.");
        }
        private void AskKewneHeroName()=>KewneAsk(KewneGateQuestion.HeroName,"And what should I call you?");
        private (string First,string Second) KewneGateAnswers()=>_kewneGateQuestion switch
        {
            KewneGateQuestion.Reason=>("Why did you stop me?","How can you talk?"),
            KewneGateQuestion.Join=>("Alright, You can join me.","No, you look mean."),
            KewneGateQuestion.JoinAgain=>("OK. I'll let you join me.","I'm still not sure."),
            KewneGateQuestion.HeroName=>($"I'm {HeroName}.",$"I am Mr. {HeroName}."),
            _=>("Yes","No")
        };
        private void AnswerKewneGateQuestion(int selection)
        {
            bool first=selection==0;
            switch(_kewneGateQuestion)
            {
                case KewneGateQuestion.Reason:
                    if(first)AskKewneAlone();else KewneGateLines(AskKewneAlone,
                        "Is it because I speak the human language?\nI'm just smart enough to learn the human language.");
                    break;
                case KewneGateQuestion.Alone:
                    if(first)TellKewneStory();else KewneGateLines(TellKewneStory,
                        "Liar.",
                        "Monster tamers use monsters to fight, but you don't even have a single familiar on your side.",
                        "They're very important for fighting.");
                    break;
                case KewneGateQuestion.Join:
                    if(first)BeginKewneNaming();else KewneGateLines(AskKewneJoinAgain,
                        "I'm saying that I can be a familiar for you.");
                    break;
                case KewneGateQuestion.JoinAgain:
                    if(first)BeginKewneNaming();else KewneGateLines(AskKewneJoinAgain,
                        "Oh, please.\nPlease let me join you.",
                        "C'mon, put the magic collar on me.");
                    break;
                case KewneGateQuestion.HeroName:
                    KewneAsk(KewneGateQuestion.Tutorial,$"Yes, Master {HeroName}!\nYou are a beginner, aren't you?");
                    break;
                case KewneGateQuestion.Tutorial:
                    _kewneTutorialChoice=first;_kewneMeeting=KewneMeeting.Reply;
                    SetKewneMeetingLine(first?"OK, I will teach you many things about the tower. Let's go.":
                        "I can see you're a champ! Let's go.");
                    break;
            }
        }
    }
}
