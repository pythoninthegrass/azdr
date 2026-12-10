"""Drop the Portuguese element of the (Speaker, En, Pt) prologue line tuples (TASK-046.02)."""
import pathlib
import sys

from rewrite import STRINGY, parser, text, walk

FILES = sys.argv[2:]
ROOT = pathlib.Path(sys.argv[1])


def names_of(src, tuple_type):
    return [text(src, e.child_by_field_name("name")) for e in tuple_type.children if e.type == "tuple_element"]


for name in FILES:
    path = ROOT / name
    src = path.read_bytes()
    tree = parser.parse(src)
    cuts = []  # (start, end) byte ranges to delete
    for n in walk(tree.root_node):
        if n.type == "tuple_type" and names_of(src, n) == ["Speaker", "En", "Pt"]:
            last = [c for c in n.children if c.type == "tuple_element"][-1]
            cuts.append((last.prev_sibling.start_byte, last.end_byte))
        elif n.type == "tuple_expression" and n.parent is not None and n.parent.type in ("initializer_expression", "conditional_expression"):
            elems = [c for c in n.children if c.type == "argument"]
            if len(elems) == 3 and all(e.children[-1].type in STRINGY for e in elems):
                last = elems[-1]
                cuts.append((last.prev_sibling.start_byte, last.end_byte))
    out, pos = [], 0
    for a, b in sorted(cuts):
        out.append(src[pos:a])
        pos = b
    out.append(src[pos:])
    path.write_bytes(b"".join(out))
    print(name, len(cuts), "cuts")
