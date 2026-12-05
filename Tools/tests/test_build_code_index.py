"""Regression checks for searchable code-index coverage."""
import importlib.util
from pathlib import Path
import tempfile
import unittest

TOOLS = Path(__file__).resolve().parents[1]


def module(name):
    spec = importlib.util.spec_from_file_location(name, TOOLS / (name + '.py'))
    result = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(result)
    return result


index = module('build_code_index')


class IndexTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name)

    def test_csharp_methods_include_multiline_implicit_and_overloads_not_calls(self):
        script = self.root / 'Example.cs'
        script.write_text('''/// <summary>Owns a feature.</summary>
class Example {
 private static readonly (string, string)[] Labels = {};
 void OnGUI() { }
 public static int
 Calculate(int value) { return value; }
 public int Calculate() { return Calculate(1); }
 private void Caller() {
   Calculate();
   if (true) Calculate();
   return;
 }
 // void Fake() {}
 string text = "void AlsoFake() {}";
}
''', encoding='utf-8')
        description, methods = index.describe_cs(script)
        self.assertEqual(description, 'Owns a feature.')
        self.assertEqual([m.split(':')[0] for m in methods], ['OnGUI', 'Calculate', 'Calculate', 'Caller'])

    def test_recursive_python_and_forbidden_directory_pruning(self):
        (self.root / 'Tools/nested').mkdir(parents=True)
        (self.root / 'Tools/nested/utility.py').write_text('def extract():\n    pass\n', encoding='utf-8')
        (self.root / 'Tools/Library').mkdir()
        (self.root / 'Tools/Library/forbidden.py').write_text('raise RuntimeError()', encoding='utf-8')
        found = index.script_files(self.root / 'Tools', '.py')
        self.assertEqual([p.name for p in found], ['utility.py'])
        self.assertEqual(index.python_methods(found[0]), ['extract:1'])


if __name__ == '__main__':
    unittest.main()
