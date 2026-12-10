"""Drop the Portuguese elements of the RestaurantMeals tuple array (TASK-046.02)."""
import pathlib
import sys

from rewrite import parser, text, walk

path = pathlib.Path(sys.argv[1]) / "TowerGameController.TownStoryServices.cs"
src = path.read_bytes()
tree = parser.parse(src)
cuts = []
for n in walk(tree.root_node):
    if n.type == "field_declaration" and b"RestaurantMeals" in src[n.start_byte:n.end_byte].split(b"=")[0]:
        decl = n
        break
for n in walk(decl):
    if n.type == "tuple_type":
        elems = [c for c in n.children if c.type == "tuple_element"]
        for i in (1, 4):
            cuts.append((elems[i].prev_sibling.start_byte, elems[i].end_byte))
    elif n.type == "tuple_expression" and n.parent.type == "initializer_expression":
        elems = [c for c in n.children if c.type == "argument"]
        assert len(elems) == 5, text(src, n)
        for i in (1, 4):
            cuts.append((elems[i].prev_sibling.start_byte, elems[i].end_byte))
out, pos = [], 0
for a, b in sorted(cuts):
    out.append(src[pos:a])
    pos = b
out.append(src[pos:])
path.write_bytes(b"".join(out))
print("meal cuts", len(cuts))
