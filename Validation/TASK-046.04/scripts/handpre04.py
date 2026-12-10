import pathlib, re
R = pathlib.Path("Assets/AzureDreams/Scripts")

def edit(name, fn):
    p = R / name
    s = p.read_text()
    t = fn(s)
    assert t != s, name
    p.write_text(t)

def sub1(s, old, new):
    assert s.count(old) == 1, (old, s.count(old))
    return s.replace(old, new)

def settings(s):
    s = sub1(s, "new (InputAction, int, string, string)[]", "new (InputAction, int, string)[]")
    a = s.index("_mappingRows = new (InputAction, int, string)[]")
    b = s.index("};", a)
    block, n = re.subn(r'^(\s+\(_\w+, \d, "[^"\n]*"), "[^"\n]*"\),$', r'\1),', s[a:b], flags=re.M)
    print("settings rows", n)
    return s[:a] + block + s[b:]
edit("TowerGameController.Settings.cs", settings)

def casino(s):
    s = sub1(s, "(string id, string en, string pt) role", "(string id, string en) role")
    s = re.sub(r'(\(\w+, "\w+"\) =>|\(true, "fur"\) =>|\(false, "\w+"\) =>)', r'\1', s)
    a = s.index("(string id, string en) role")
    b = s.index("};", a)
    blk = re.sub(r'("[^"\n]*"), "[^"\n]*"\),', r'\1),', s[a:b])
    blk = blk.replace("(null, null, null)", "(null, null)")
    return s[:a] + blk + s[b:]
edit("TowerGameController.Casino.cs", casino)

def traps(s):
    s = sub1(s, "private static (string en, string pt) TrapNames(", "private static string TrapName(")
    a = s.index("string TrapName(")
    b = s.index("};", a)
    blk = re.sub(r'\(("[^"\n]*"), "[^"\n]*"\)', r'\1', s[a:b])
    s = s[:a] + blk + s[b:]
    s = sub1(s, "var names = TrapNames(effect);\n            return T(names.en, names.pt);", "return TrapName(effect);")
    return s
edit("TowerGameController.Traps.cs", traps)

def beldo(s):
    return sub1(s, "private (string Speaker, string En, string Pt)[] HomecomingReunion", "private (string Speaker, string En)[] HomecomingReunion")
edit("TowerGameController.BeldoHomecoming.cs", beldo)

def ambient(s):
    return re.sub(r'^\s+string portuguese = milk \?.*\n', '', s, flags=re.M)
edit("TowerGameController.AmbientTown.cs", ambient)
