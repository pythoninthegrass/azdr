"""Independent English-identity check for TASK-046.02.

For every .cs file under two script trees (before = HEAD export, after = working tree), compare the
multiset of string-literal texts:
  * added   = literals present after but not before          -> must be empty (nothing invented)
  * removed = literals present before but not after          -> must all look Portuguese
Prints the count per file, every added literal, and removed literals that do not look Portuguese.
"""
import collections
import pathlib
import re
import sys

import tree_sitter_c_sharp as cs
from tree_sitter import Language, Parser

parser = Parser(Language(cs.language()))
BEFORE, AFTER = pathlib.Path(sys.argv[1]), pathlib.Path(sys.argv[2])
ACCENT = re.compile(r"[áàâãéêíóôõúçÁÀÂÃÉÊÍÓÔÕÚÇ]")
PT_WORDS = re.compile(
    r"\b(você|voce|não|nao|para|com|uma|um|que|isso|isto|obrigad[oa]|olá|ola|muito|bem|aqui|está|esta|"
    r"vou|sim|ora|meu|minha|seu|sua|dos|das|nos|nas|por|mais|como|quando|ainda|também|"
    r"é|já|então|aí|pai|casa|torre|dia|vai|tem|ter|ser|foi|era|são|estou|quer|quero|fazer|pode|"
    r"tudo|nada|todo|toda|esse|essa|esta|este|ele|ela|eles|elas|nós|vocês|aqui|ali|lá|"
    r"oba|paf|pow|ufa|opa|hum|ah|oh)\b",
    re.I,
)


def literals(path):
    src = path.read_bytes()
    tree = parser.parse(src)
    out = collections.Counter()
    stack = [tree.root_node]
    while stack:
        n = stack.pop()
        if n.type in ("string_literal", "interpolated_string_expression", "verbatim_string_literal", "raw_string_literal"):
            out[src[n.start_byte:n.end_byte].decode()] += 1
            if n.type != "interpolated_string_expression":
                continue
        stack.extend(n.children)
    return out


def looks_portuguese(lit):
    return bool(ACCENT.search(lit) or PT_WORDS.search(lit))


tot_added = tot_removed = 0
suspect = []
added_all = []
for after in sorted(AFTER.glob("*.cs")):
    before = BEFORE / after.name
    if not before.exists():
        continue
    b, a = literals(before), literals(after)
    added = a - b
    removed = b - a
    if not added and not removed:
        continue
    tot_added += sum(added.values())
    tot_removed += sum(removed.values())
    for lit, n in added.items():
        added_all.append((after.name, lit, n))
    for lit, n in removed.items():
        if not looks_portuguese(lit) and a[lit] == 0:
            suspect.append((after.name, lit, n))
    print(f"{after.name}: removed {sum(removed.values())}, added {sum(added.values())}")
print("TOTAL removed", tot_removed, "added", tot_added)
print("ADDED literals:", len(added_all))
for name, lit, n in added_all:
    print("  +", name, lit[:120], n)
print("REMOVED literals that do not look Portuguese:", len(suspect))
for name, lit, n in suspect:
    print("  -", name, lit[:120], n)
