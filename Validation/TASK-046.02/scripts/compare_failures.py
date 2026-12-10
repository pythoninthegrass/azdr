"""Compare failing EditMode test names between a run and the main baseline."""
import sys
import xml.etree.ElementTree as ET


def failed(path):
    root = ET.parse(path).getroot()
    names = {c.get("fullname") for c in root.iter("test-case") if c.get("result") == "Failed"}
    return names, int(root.get("total", 0))


new, new_total = failed(sys.argv[1])
base, base_total = failed(sys.argv[2])
print(f"run total={new_total} failed={len(new)}; baseline total={base_total} failed={len(base)}")
print("new failures:", sorted(new - base))
print("fixed:", sorted(base - new))
sys.exit(1 if new - base else 0)
