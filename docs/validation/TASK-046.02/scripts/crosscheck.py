"""Check each pre-change English string captured by the earlier extraction survives as a literal after the rewrite."""
import codecs
import collections
import json
import pathlib
import sys

import tree_sitter_c_sharp as cs
from tree_sitter import Language, Parser

parser = Parser(Language(cs.language()))
REPO = pathlib.Path(sys.argv[1])
entries = json.load(open(REPO / "docs/validation/TASK-046.02/before-english.json"))


def decode(raw):
    # strip $ / quotes then decode C# escapes
    s = raw
    if s.startswith("$"):
        s = s[1:]
    if s.startswith('@'):
        return s[2:-1].replace('""', '"')
    s = s[1:-1]
    try:
        return codecs.decode(s.encode("latin-1", "backslashreplace"), "unicode_escape").encode("latin-1").decode("utf-8")
    except Exception:
        return s.replace("\\n", "\n").replace('\\"', '"').replace("\\\\", "\\")


cache = {}


def literals(rel):
    if rel not in cache:
        src = (REPO / rel).read_bytes()
        out = set()
        stack = [parser.parse(src).root_node]
        while stack:
            n = stack.pop()
            if n.type in ("string_literal", "interpolated_string_expression", "verbatim_string_literal"):
                out.add(decode(src[n.start_byte:n.end_byte].decode()))
            stack.extend(n.children)
        cache[rel] = out
    return cache[rel]


miss = collections.Counter()
missed = []
for e in entries:
    lits = literals(e["file"])
    if e["english"] not in lits:
        missed.append(e)
print("entries", len(entries), "missing", len(missed))
for e in missed[:40]:
    print(e["file"].split("/")[-1], e["line"], e["kind"], json.dumps(e["english"], ensure_ascii=False)[:120])
