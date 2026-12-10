"""Remove the Portuguese half of the story/dialogue pair helpers (TASK-046.02).

Syntax-aware: declarations are discovered from the parse tree, then every
declaration, call site and tuple argument is rewritten from the same tree.

usage: rewrite.py SCRIPTS_DIR [--apply] [--flatten-t FILE ...]
"""
import collections
import pathlib
import re
import sys

import tree_sitter_c_sharp as cs
from tree_sitter import Language, Parser

PT_NAME = re.compile(r"^(pt|ptBr|PtBr|portuguese|Portuguese|\w+(Pt|PtBr|Portuguese))$")
EXCLUDED = {"Text", "DebugQuestVariable", "WithCancelHint", "WithInteractHint", "InflictByLuck", "T", "DamageFromTrap", "RecordTowerHazard"}
TUPLE_EN = {"English", "En"}
TUPLE_PT = {"Portuguese", "Pt"}
SAFE_T_ARG = {
    "string_literal", "interpolated_string_expression", "identifier", "member_access_expression",
    "invocation_expression", "element_access_expression", "parenthesized_expression",
    "verbatim_string_literal", "raw_string_literal",
}
STRINGY = {"string_literal", "interpolated_string_expression", "verbatim_string_literal", "raw_string_literal", "binary_expression", "conditional_expression"}
DECLS = {"method_declaration", "local_function_statement", "constructor_declaration"}

parser = Parser(Language(cs.language()))


def walk(node):
    yield node
    for child in node.children:
        yield from walk(child)


def args_of(arglist):
    return [c for c in arglist.children if c.type == "argument"]


def params_of(plist):
    return [c for c in plist.children if c.type == "parameter"]


def text(src, n):
    return src[n.start_byte:n.end_byte].decode()


def discover(files):
    """Return (global rules, per-file local rules, sequence helper names)."""
    glob, local, seq = {}, collections.defaultdict(dict), set()
    for path, src, tree in files:
        for n in walk(tree.root_node):
            if n.type not in DECLS:
                continue
            name_node = n.child_by_field_name("name")
            plist = n.child_by_field_name("parameters")
            if name_node is None or plist is None:
                continue
            name = text(src, name_node)
            if name in EXCLUDED:
                continue
            for i, p in enumerate(params_of(plist)):
                pn = p.child_by_field_name("name")
                if pn is not None and PT_NAME.match(text(src, pn)):
                    target = local[path] if n.type == "local_function_statement" else glob
                    if name in target and target[name] != i:
                        raise SystemExit(f"{path.name}: {name} has two pt indexes {target[name]} and {i}")
                    target[name] = i
            if tuple_pair_types(src, plist):
                seq.add(name)
    return glob, local, seq


def tuple_pair_types(src, param):
    """Return the (English, Portuguese) tuple_type nodes inside a parameter list."""
    found = []
    for n in walk(param):
        if n.type == "tuple_type":
            elems = [c for c in n.children if c.type == "tuple_element"]
            names = [text(src, e.child_by_field_name("name")) for e in elems if e.child_by_field_name("name")]
            if len(names) == 2 and names[0] in TUPLE_EN and names[1] in TUPLE_PT:
                found.append(n)
    return found


def implicit_new_type(src, call):
    """Resolve the type of a target-typed new(...) from a typed initializer, field initializer or ternary arm."""
    node = call.parent
    while node is not None and node.type in ("conditional_expression", "parenthesized_expression"):
        node = node.parent
    if node is None or node.type not in ("initializer_expression", "equals_value_clause", "variable_declarator"):
        return None
    for anc in walk_up(node):
        if anc.type in ("variable_declaration", "array_creation_expression", "object_creation_expression"):
            tnode = anc.child_by_field_name("type")
            if tnode is None:
                return None
            m = re.search(r"([A-Za-z_]\w*)(?:\[\])*>?$", text(src, tnode))
            return m.group(1) if m else None
    return None


def walk_up(node):
    while node is not None:
        yield node
        node = node.parent


def seq_params_at(node, src):
    """Names of (English, Portuguese)-tuple array parameters of the enclosing declarations."""
    names = set()
    for anc in walk_up(node):
        if anc.type in DECLS:
            plist = anc.child_by_field_name("parameters")
            if plist is not None and tuple_pair_types(src, plist):
                kids = plist.children
                for i, c in enumerate(kids):
                    if c.type == "array_type" and tuple_pair_types(src, c) and i + 1 < len(kids):
                        names.add(text(src, kids[i + 1]))
    return names


def line_tuples(expr):
    """Two-element tuples reachable through ternaries and parentheses (never into lambdas)."""
    if expr.type == "tuple_expression":
        elems = [c for c in expr.children if c.type == "argument"]
        if len(elems) == 2 and all(e.children[-1].type in STRINGY for e in elems):
            return [expr]
        return []
    if expr.type in ("conditional_expression", "parenthesized_expression"):
        out = []
        for c in expr.children:
            out += line_tuples(c)
        return out
    return []


def callee_name(src, call):
    if call.type == "implicit_object_creation_expression":
        return implicit_new_type(src, call)
    fn = call.child_by_field_name("function")
    if call.type == "object_creation_expression":
        fn = call.child_by_field_name("type")
    if fn is None:
        return None
    if fn.type == "identifier":
        return text(src, fn)
    if fn.type == "member_access_expression":
        return text(src, fn.child_by_field_name("name"))
    return None


def rewrite_file(path, src, tree, glob, local, seq, flatten_t, report):
    removed = set()  # node ids skipped entirely
    repl = {}  # node id -> callable returning text
    own_local = local.get(path, {})

    def render(n):
        if n.id in repl:
            return repl[n.id]()
        if not n.children:
            return src[n.start_byte:n.end_byte].decode()
        out, pos = [], n.start_byte
        for c in n.children:
            if c.id in removed:
                pos = c.end_byte
                continue
            out.append(src[pos:c.start_byte].decode())
            out.append(render(c))
            pos = c.end_byte
        out.append(src[pos:n.end_byte].decode())
        return "".join(out)

    def drop_arg(items, idx):
        """Drop items[idx] and the comma before it from a parent's children."""
        target = items[idx]
        removed.add(target.id)
        prev = target.prev_sibling
        if prev is not None and prev.type == ",":
            removed.add(prev.id)

    for n in walk(tree.root_node):
        if n.type in ("invocation_expression", "object_creation_expression", "implicit_object_creation_expression"):
            name = callee_name(src, n)
            arglist = n.child_by_field_name("arguments") or next((c for c in n.children if c.type == "argument_list"), None)
            if name is None or arglist is None:
                continue
            args = args_of(arglist)
            idx = own_local.get(name, glob.get(name))
            if idx is not None:
                if len(args) <= idx:
                    report["short"].append(f"{path.name}:{n.start_point[0] + 1} {name} has {len(args)} args")
                elif any(c.type == "name_colon" for a in args[: idx + 1] for c in a.children):
                    report["named"].append(f"{path.name}:{n.start_point[0] + 1} {name}")
                else:
                    victim = args[idx]
                    expr = victim.children[-1]
                    report["deleted"][name] += 1
                    report["kinds"][expr.type] += 1
                    if expr.type not in ("string_literal", "interpolated_string_expression", "null_literal"):
                        report["review"].append(f"{path.name}:{n.start_point[0] + 1} {name} drops {text(src, victim)[:70]}")
                    drop_arg(args, idx)
            if name in seq:
                for a in args:
                    for expr in line_tuples(a.children[-1]):
                        elems = [c for c in expr.children if c.type == "argument"]
                        keep = elems[0].children[-1]
                        repl[expr.id] = lambda keep=keep: render(keep)
                        report["tuple_args"] += 1
            fn = n.child_by_field_name("function") if n.type == "invocation_expression" else None
            is_t = fn is not None and (
                (name == "T" and fn.type == "identifier")
                or (name == "Text" and fn.type == "member_access_expression" and text(src, fn.child_by_field_name("expression")) == "GameLanguage")
            )
            if flatten_t and is_t and len(args) == 2:
                first = args[0].children[-1]
                if first.type in SAFE_T_ARG:
                    repl[n.id] = lambda first=first: render(first)
                else:
                    repl[n.id] = lambda first=first: "(" + render(first) + ")"
                report["t_flattened"] += 1
        elif n.type == "parameter_list" and n.parent is not None and n.parent.type in DECLS:
            decl = n.parent
            name = text(src, decl.child_by_field_name("name"))
            if name in EXCLUDED:
                continue
            idx = own_local.get(name, glob.get(name)) if decl.type == "local_function_statement" else glob.get(name)
            if idx is not None:
                ps = params_of(n)
                if len(ps) > idx and PT_NAME.match(text(src, ps[idx].child_by_field_name("name"))):
                    drop_arg(ps, idx)
                    report["params"][name] += 1
            for tt in tuple_pair_types(src, n):
                repl[tt.id] = lambda: "string"
                report["tuple_types"] += 1
        elif n.type == "member_access_expression":
            member = n.child_by_field_name("name")
            expr = n.child_by_field_name("expression")
            if member is not None and expr is not None and expr.type == "element_access_expression":
                base = expr.child_by_field_name("expression")
                if text(src, member) in TUPLE_EN and base is not None and text(src, base) in seq_params_at(n, src):
                    repl[n.id] = lambda expr=expr: render(expr)
                    report["en_access"] += 1
    return render(tree.root_node)


TIDY = [
    (re.compile(r"^[ \t]*Portuguese = portuguese;\r?\n", re.M), ""),
    (re.compile(r" Portuguese = portuguese;"), ""),
    (re.compile(r"^[ \t]*(?:internal|public) readonly string Portuguese;\r?\n", re.M), ""),
    (re.compile(r"string English, Portuguese;"), "string English;"),
    (re.compile(r"string Id, English, Portuguese, PortraitPath;"), "string Id, English, PortraitPath;"),
]


TIDY_FILES = {
    "TowerGameController.Construction.cs", "TowerGameController.EventFloor.cs", "TowerGameController.SelfiStory.cs",
    "TowerGameController.TownStories.cs", "TowerGameController.WakeUp.cs",
}


def tidy(code, name):
    """Drop the Portuguese fields of the line types whose constructors lost the parameter."""
    if name not in TIDY_FILES:
        return code
    for pattern, replacement in TIDY:
        code = pattern.sub(replacement, code)
    return code


def main():
    root = pathlib.Path(sys.argv[1])
    apply = "--apply" in sys.argv
    flatten = {root / f for f in sys.argv[sys.argv.index("--flatten-t") + 1:]} if "--flatten-t" in sys.argv else set()
    files = []
    for path in sorted(root.glob("*.cs")):
        src = path.read_bytes()
        files.append((path, src, parser.parse(src)))
    glob, local, seq = discover(files)
    print("global rules:", len(glob), "local files:", len(local), "sequence helpers:", sorted(seq))
    report = collections.defaultdict(lambda: collections.Counter())
    for key in ("short", "named", "review"):
        report[key] = []
    report["tuple_args"] = report["tuple_types"] = report["t_flattened"] = report["en_access"] = 0
    changed = 0
    for path, src, tree in files:
        new = rewrite_file(path, src, tree, glob, local, seq, path in flatten, report)
        new = tidy(new, path.name)
        if new.encode() != src:
            changed += 1
            if apply:
                path.write_bytes(new.encode())
    print("files changed:", changed)
    for k in ("deleted", "params", "kinds"):
        print(k, dict(report[k]))
    for k in ("tuple_args", "tuple_types", "t_flattened", "en_access"):
        print(k, report[k])
    for k in ("short", "named"):
        print(k, len(report[k]))
        for line in report[k][:20]:
            print("  ", line)
    print("review (non-literal dropped args):", len(report["review"]))
    for line in report["review"][:60]:
        print("  ", line)


if __name__ == "__main__":
    main()
