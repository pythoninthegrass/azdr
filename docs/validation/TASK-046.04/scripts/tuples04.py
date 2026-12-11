"""Drop Portuguese-named elements from tuple-typed table fields and their initializer rows (TASK-046.03)."""
import pathlib
import sys

from rewrite04 import parser, text, walk

root = pathlib.Path(sys.argv[1])
for name in sys.argv[2:]:
    path = root / name
    src = path.read_bytes()
    tree = parser.parse(src)
    cuts = []
    for field in [n for n in walk(tree.root_node) if n.type == "field_declaration"]:
        types = [t for t in walk(field) if t.type == "tuple_type"]
        for tt in types:
            elems = [c for c in tt.children if c.type == "tuple_element"]
            drop = [i for i, e in enumerate(elems) if text(src, e.child_by_field_name("name")) in ("Portuguese", "Pt", "pt", "AgreePt", "TalkPt")]
            if not drop:
                continue
            for i in drop:
                cuts.append((elems[i].prev_sibling.start_byte if i else elems[i].start_byte, elems[i].end_byte))
                if not i:  # first element: also take the comma after it
                    cuts[-1] = (elems[i].start_byte, elems[i].next_sibling.end_byte)
            for row in [n for n in walk(field) if n.type == "tuple_expression" and n.parent.type == "initializer_expression"]:
                args = [c for c in row.children if c.type == "argument"]
                assert len(args) == len(elems), (name, text(src, row)[:80])
                for i in drop:
                    cuts.append((args[i].prev_sibling.start_byte, args[i].end_byte))
            print(name, text(src, field.child_by_field_name("declaration") or field)[:60].replace("\n", " "), "drop", drop, "rows", len([1 for n in walk(field) if n.type == "tuple_expression" and n.parent.type == "initializer_expression"]))
    out, pos = [], 0
    for a, b in sorted(cuts):
        out.append(src[pos:a])
        pos = b
    out.append(src[pos:])
    path.write_bytes(b"".join(out))
