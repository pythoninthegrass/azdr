"""Hash the English view of each Town JSON file: every scalar except pt keys, translationLanguage and the root 'source'."""
import hashlib, json, sys

class Num(str):
    pass


SKIP = {"pt", "ptBr", "portuguese", "translationLanguage"}


def skipped(key, depth):
    return key in SKIP or key.endswith("PtBr") or (depth == 0 and key == "source")


def walk(node, path, depth, out):
    if isinstance(node, dict):
        out.append(f"{path}={{}}")
        for key, value in node.items():
            if not skipped(key, depth):
                walk(value, f"{path}/{key}", depth + 1, out)
    elif isinstance(node, list):
        out.append(f"{path}=[{len(node)}]")
        for i, value in enumerate(node):
            walk(value, f"{path}[{i}]", depth + 1, out)
    elif isinstance(node, Num):
        out.append(f"{path}=n:{node}")
    elif isinstance(node, str):
        out.append(f"{path}=s:{node}")
    elif node is True or node is False:
        out.append(f"{path}=b:{'true' if node else 'false'}")
    elif node is None:
        out.append(f"{path}=b:null")
    else:
        out.append(f"{path}=n:{node}")


def english_hash(path):
    with open(path, "rb") as f:
        doc = json.loads(f.read().decode("utf-8"), parse_float=Num, parse_int=Num)
    out = []
    walk(doc, "", 0, out)
    return hashlib.sha256("\n".join(out).encode("utf-8")).hexdigest()


if __name__ == "__main__":
    for p in sys.argv[1:]:
        print(english_hash(p), p)
