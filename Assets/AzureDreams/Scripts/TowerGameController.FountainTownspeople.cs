using UnityEngine;
using UnityEngine.InputSystem;

namespace AzureDreamsReimagined
{
    public sealed partial class TowerGameController
    {
        // Legacy instance ids retained for saves. Native dialogue speaker ids
        // (TOWN.BIN 0x2CE000) identify narder, kiku, nouhuko, oyaji, der, obasan, ran.
        private void SpawnFountainTownspeople()
        {
            if(_interior || !StoryBuilding("fountain")) return;
            var residents=new (string Id,string Name,Vector2Int Cell)[]
            {
                ("center_nada",T("Townswoman","Moradora"),new(62,65)),
                ("center_hear",T("Child","Criança"),new(67,65)),
                ("center_miru",T("Child","Criança"),new(61,65)),
                ("center_jacof",T("Farmer","Fazendeiro"),new(72,69)),
                ("center_pop",T("T-shirt seller","Vendedor de camisetas"),new(72,75)),
                ("center_uncle",T("Townsman","Morador"),new(67,79)),
                ("center_aunt",T("Aunt","Tia"),new(60,79)),
                ("center_aunt_2",T("Townswoman","Moradora"),new(55,73)),
            };
            foreach(var resident in residents)
            {
                if(FindStoryActor(resident.Id)) continue;
                const float loopRadius=8f;
                const float kikuAngle=-1.166f;
                const float angularSeparation=.80f;
                Vector3? placed=null;
                if(resident.Id=="center_hear") placed=FountainChildPosition(kikuAngle,loopRadius);
                else if(resident.Id=="center_miru") placed=FountainChildPosition(kikuAngle-angularSeparation,loopRadius);
                SpawnStoryResident("dar",resident.Id,resident.Name,resident.Cell,placed);
                var npc=FindStoryActor(resident.Id);
                if(!npc) continue;
                // Never inherit the restaurant customer's lines from the fallback prefab.
                npc.dialogueLines=System.Array.Empty<string>();
                npc.loopDialogue=false;
                if(resident.Id is "center_hear" or "center_miru")
                {
                    if(resident.Id=="center_miru") RetailResidentBanks.ApplyBank(npc.gameObject,"miru");
                    var startPosition=npc.transform.position;
                    var center=new Vector2(64f,72f);
                    var angle=Mathf.Atan2(startPosition.z-center.y,startPosition.x-center.x);
                    npc.ConfigureCircularPatrol(center,loopRadius,angle,.28f,_walls,
                        UsingRetailTown?RetailTownSize:MapSize,_townBuildings,FountainChildGroundPosition);
                }
                var toward=new Vector3(64f,0f,72f)-npc.transform.position;toward.y=0;
                if(toward.sqrMagnitude>.001f) npc.transform.rotation=Quaternion.LookRotation(toward);
                if(resident.Id=="center_pop") CreateTshirtStall(npc);
            }
        }

        private Vector3 FountainChildPosition(float angle,float radius) => RetailTownActorPosition(
            new Vector3(64f+Mathf.Cos(angle)*radius,0f,72f+Mathf.Sin(angle)*radius),0f);

        private Vector3 FountainChildGroundPosition(Vector3 position) => RetailTownActorPosition(position,0f);
        // Original English pages, not the fallback restaurant prefab dialogue.
        // 0x2CE009 (61), 0x2CE108 (60), 0x2CE1F1 (45), 0x2CEE5A (62),
        // 0x2CEFE0 (44), 0x2CF120 (31), 0x2CE87F (64).
        private bool FountainResidentTalk(NPCController npc)
        {
            if (StoryRoom.Length != 0 || !StoryBuilding("fountain")) return false;
            switch (npc.npcId)
            {
                case "center_nada":
                    return TownTalkSequence(npc,null,
                        new TownStoryLine("They say children's songs are messages from God, I wonder if it's true."),
                        new TownStoryLine("But I still have no idea what they are singing about."));
                case "center_miru":
                case "center_hear":
                    string attack = _attackAction?.GetBindingDisplayString() ?? "Attack";
                    string inventory = _inventoryAction?.GetBindingDisplayString() ?? "I";
                    string run = _runAction?.GetBindingDisplayString() ?? "Shift";
                    string jump = _wait?.GetBindingDisplayString() ?? "T";
                    return TownTalkSequence(npc,null,
                        new TownStoryLine($"The attack button is {attack} button.\nThe item button is {inventory}."),
                        new TownStoryLine($"To hurry, hurry, {run} button.\nTo jump, use {jump} button."));
                case "center_jacof":
                    return TownTalkSequence(npc,null,
                        new TownStoryLine("You're so cool, man.\nIntelligent agricultural methods mustn't be abandoned,"),
                        new TownStoryLine("but...\nI'm going to be a monster tamer just like you!"));
                case "center_pop":
                    return TownTalkSequence(npc,null,
                        new TownStoryLine("How about a T-shirt for a souvenir ?\nA T-shirt with the face of the hero {name}."),
                        new TownStoryLine("It would scare monsters away when you put it on."),
                        new TownStoryLine("Oh my god, it's really {name}?\nYou're giving us good business."));
                case "center_uncle":
                    return TownTalkSequence(npc,null,
                        new TownStoryLine("Cool, cool, he's so cool,\nThat monster tamer!"),
                        new TownStoryLine("They say he's climbing up the monster tower without missing a beat."),
                        new TownStoryLine("Hey, you look like the guy in this picture."));
                case "center_aunt_2":
                    return TownTalkSequence(npc,null,
                        new TownStoryLine("Are you.....by any chance ?\nAhhh !!!!!"));
                case "center_aunt":
                    int floor = TownReputation.Read().HighestFloor;
                    if (floor >= 20)
                        return TownTalkSequence(npc,null,
                            new TownStoryLine("Hey, do you know ?\n{name} the monster tamer? They say he reached the 20th floor."),
                            new TownStoryLine("Wow, I'm so thrilled.\nHey, do you know about {name}?"),
                            new TownStoryLine("He's so cool and young, and his long red hair is ponytailed in the back. He's only a 15 year-old young man."),
                            new TownStoryLine("A boy really!\nRed......Ponytail.....\n{name} !\n{name} is right here !"));
                    if (floor >= 15)
                        return TownTalkSequence(npc,null,
                            new TownStoryLine("Did you hear the news ?\nThat {name} the monster tamer who went up to the 15th floor,"),
                            new TownStoryLine("they say he's only a 15 year-old boy who attained manhood this year."),
                            new TownStoryLine("Also, he started constructing buildings, one after another, with the money he earned."),
                            new TownStoryLine("Wow, Impressive.\nHey, are you a monster tamer too? You've got to keep it up."));
                    if (floor >= 10)
                        return TownTalkSequence(npc,null,
                            new TownStoryLine("Did you hear the news ?\nI heard a monster tamer called {name} has reached the 10th floor of the monster tower."),
                            new TownStoryLine("What a guy, huh ? He must be like a monster himself."));
                    return StoryTalk(npc,"This place is so nice and peaceful.");
                default: return false;
            }
        }
    }
}
