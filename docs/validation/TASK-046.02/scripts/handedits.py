"""Hand edits that follow the scripted rewrite (TASK-046.02). Each needle must match exactly once."""
import sys

ROOT = sys.argv[1] + "/"


def sub(path, pairs):
    s = open(ROOT + path, encoding="utf-8", newline="").read()
    for a, b in pairs:
        assert s.count(a) == 1, (path, a, s.count(a))
        s = s.replace(a, b)
    open(ROOT + path, "w", encoding="utf-8", newline="").write(s)


sub("TowerGameController.JordaPrologue.cs", [("Dialogue = (speaker, english, portuguese);", "Dialogue = (speaker, english);")])
sub("TowerGameController.Prologue.cs", [("T(line.Value.En, line.Value.Pt)", "line.Value.En")])
sub("TowerGameController.Tutorial.cs", [("SetKewneMeetingLine(T(line.En, line.Pt));", "SetKewneMeetingLine(line);")])
sub("TowerGameController.KewneGateDialogue.cs", [("private (string En,string Pt)[] _kewneGateLines;", "private string[] _kewneGateLines;")])
sub("TowerGameController.HomeResidents.cs", [("var (english, portuguese) = pages[index];", "var english = pages[index];")])
sub("TowerGameController.Beldo.cs", [
    ("private string _beldoSpeaker, _beldoEnglish, _beldoPortuguese, _beldoPortrait;", "private string _beldoSpeaker, _beldoEnglish, _beldoPortrait;"),
    ("            _beldoPortuguese = portuguese;\n", ""),
    ("_beldoEnglish = _beldoPortuguese = string.Empty;", "_beldoEnglish = string.Empty;"),
    ("ResolveHeroName(T(_beldoEnglish, _beldoPortuguese))", "ResolveHeroName(_beldoEnglish)"),
])
sub("TowerGameController.EventFloor.cs", [(": this(selfi ? VisitorSpeaker.Selfi : VisitorSpeaker.Ghosh, english, portuguese, portraitVariant)", ": this(selfi ? VisitorSpeaker.Selfi : VisitorSpeaker.Ghosh, english, portraitVariant)")])

sub("TowerGameController.HomeResidents.cs", [
    ('0x80016BCF => ("Nico is a tremendous help to the house.", "A Nico ajuda muito aqui em casa."),', '0x80016BCF => "Nico is a tremendous help to the house.",'),
    ('0x80016C24 => ("Fur is a tremendous help to the house.", "A Fur ajuda muito aqui em casa."),', '0x80016C24 => "Fur is a tremendous help to the house.",'),
    ('0x80016C77 => ("Selfi is a tremendous help to the house.", "A Selfi ajuda muito aqui em casa."),', '0x80016C77 => "Selfi is a tremendous help to the house.",'),
    ('0x80016CCE => ("Mia is a tremendous help to the house.", "A Mia ajuda muito aqui em casa."),', '0x80016CCE => "Mia is a tremendous help to the house.",'),
    ('''_ => ("Come on, {name}.\\nAll these girlfriends, I've got to keep a closer eye on you.",
                            "Ora, {name}.\\nCom tantas namoradas, vou ter que ficar de olho em você.")''',
     '''_ => "Come on, {name}.\\nAll these girlfriends, I've got to keep a closer eye on you."'''),
])
sub("TowerGameController.Casino.cs", [
    ("TownDialogueSequence(npc, null, null,\n                        (first, firstPt),", "TownDialogueSequence(npc, null, null,\n                        first,"),
])
sub("TowerGameController.Gym.cs", [
    ('''(string.Join("\\n", System.Linq.Enumerable.Repeat("Gotta lose weight.", 6)),
                            string.Join("\\n", System.Linq.Enumerable.Repeat("Preciso emagrecer.", 6))),''',
     'string.Join("\\n", System.Linq.Enumerable.Repeat("Gotta lose weight.", 6)),'),
])
sub("TowerGameController.TownStories.cs", [
    ("(greeting, greetingPt));", "greeting);"),
])
sub("TowerGameController.WakeUp.cs", [
    ("            string portuguese = visitor.Portuguese;\n", ""),
    ("                    portuguese = visitor.Portuguese;\n", ""),
])

sub("TowerGameController.Construction.cs", [
    ("public readonly string Id, English, Portuguese, Interior, Lot;", "public readonly string Id, English, Interior, Lot;"),
    ("English = source.English; Portuguese = source.Portuguese; Price", "English = source.English; Price"),
])
sub("TowerGameController.TownStoryServices.cs", [
    ('                const string greetingPt = "Ah, olá.\\nQue coincidência encontrar você aqui...";\n', ""),
    ('''            string portuguese = callsOutGhosh
                ? "Ah... não... não tenho intenção de fazer isso. Estou indo embora."
                : "C... claro que estou bem. Como você pode dizer isso! Estou indo embora.";
''', ""),
])

sub("TowerGameController.Beldo.cs", [
    ("private (string En, string Pt) _beldoFirstChoice, _beldoSecondChoice;", "private string _beldoFirstChoice, _beldoSecondChoice;"),
    ("T(_beldoFirstChoice.En, _beldoFirstChoice.Pt), T(_beldoSecondChoice.En, _beldoSecondChoice.Pt)", "_beldoFirstChoice, _beldoSecondChoice"),
])
sub("TowerGameController.BeldoScript.cs", [
    ('_beldoFirstChoice = ("Not bad to have a talking one", "Até que um que fala não é nada mau");', '_beldoFirstChoice = "Not bad to have a talking one";'),
    ('_beldoSecondChoice = ("Betrayal is never forgiven", "Traição não se perdoa");', '_beldoSecondChoice = "Betrayal is never forgiven";'),
])
sub("TowerGameController.TownStories.cs", [
    ('9 => ("Oh, {name}, you came.", "Ah, {name}, você veio."),', '9 => "Oh, {name}, you came.",'),
    ('10 => ("Oh, {name}, I\'m so happy that you came.", "Ah, {name}, que bom que você veio."),', '10 => "Oh, {name}, I\'m so happy that you came.",'),
    ('>= 11 => ("You made it!  I\'m so glad.", "Você veio! Que bom."),', '>= 11 => "You made it!  I\'m so glad.",'),
    ('_ => ("Oh, {name}.", "Ah, {name}.")', '_ => "Oh, {name}."'),
    ('greeting.Item1 + "\\nDid you see me on stage?"', 'greeting + "\\nDid you see me on stage?"'),
])
