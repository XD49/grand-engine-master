using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Core.Tests
{
    // LOOK-AT-1: nobody reads the F key but Core/FPick. Red when a file of the game does it that is not in f_readers.txt, or does it on more
    // lines than stand there. If this is red for your new code: do not add a line to the list, join the arbiter (reports/look-at-1/README.md).
    public class FReadersTests
    {
        static readonly Regex Reads = new Regex(
            @"\bfKey\b|(?<!WillAct\.)\bKey\.F\b|\bKeyCode\.F\b|<Keyboard>/f""|GetKey\w*\(\s*""f""|FindAction\(\s*""[^""]*[Ii]nteract|\bWillAct\.Say\(\s*([\w.]*\.)?Key\.F\b");

        static int LinesThatRead(string text) => text.Split('\n').Count(l => Reads.IsMatch(Regex.Replace(l, "(^|\\s)//.*$", "")));

        static Dictionary<string, int> Found()
        {
            var found = new Dictionary<string, int>();
            string root = Application.dataPath.Replace('\\', '/');
            foreach (string f in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
            {
                string path = f.Replace('\\', '/').Substring(root.Length + 1);
                if (path.Contains("/Editor/") || path.Contains("/Tests/")) continue;
                int n = LinesThatRead(File.ReadAllText(f));
                if (n > 0) found[path] = n;
            }
            return found;
        }

        static Dictionary<string, int> Allowed(out List<string> bad)
        {
            bad = new List<string>();
            var allowed = new Dictionary<string, int>();
            foreach (string line in File.ReadAllLines(Application.dataPath + "/_Survival/Core/Tests/f_readers.txt"))
            {
                if (line.Trim().Length == 0 || line[0] == '#') continue;
                var c = line.Split('|').Select(x => x.Trim()).ToArray();
                if (c.Length != 4 || !int.TryParse(c[1], out int n) || c[2] == "" || c[3] == "") bad.Add(line);
                else allowed[c[0]] = n;
            }
            return allowed;
        }

        [Test]
        public void Only_the_arbiter_and_the_written_list_read_F()
        {
            var allowed = Allowed(out var bad);
            Assert.IsEmpty(bad, "f_readers.txt: a line is path | lines | owner | reason");
            var found = Found();
            Assert.Greater(found.Count, 0, "the scan found no file at all: it looks in the wrong place");
            var wrong = new List<string>();
            foreach (var f in found)
            {
                allowed.TryGetValue(f.Key, out int n);
                if (f.Value > n) wrong.Add($"{f.Key} reads F on {f.Value} lines, {n} are allowed: join Core/FPick instead (reports/look-at-1/README.md)");
                else if (f.Value < n) wrong.Add($"{f.Key} reads F on {f.Value} lines now: write {f.Value} for {n} in f_readers.txt");
            }
            foreach (var a in allowed) if (!found.ContainsKey(a.Key)) wrong.Add($"{a.Key} reads F no more: take its line out of f_readers.txt");
            Assert.IsEmpty(wrong, string.Join("\n", wrong));
        }

        [TestCase("if (kb.fKey.wasPressedThisFrame) Take();", 1)]
        [TestCase("if (kb[Key.F].isPressed) Take();", 1)]
        [TestCase("if (Input.GetKeyDown(KeyCode.F)) Take();", 1)]
        [TestCase("var a = new InputAction(binding: \"<Keyboard>/f\");", 1)]
        [TestCase("var a = map.FindAction(\"Player/Interact\");", 1)]
        [TestCase("WillAct.Say(WillAct.Key.F, this, b, b.transform);", 1)]
        [TestCase("GE.Survival.Core.WillAct.Say(GE.Survival.Core.WillAct.Key.F, this, b, b.Root);", 1)]
        [TestCase("WillAct.Did(WillAct.Key.F, this, b);", 0)]
        [TestCase("if (FPick.Down(this)) Take(); // not kb.fKey", 0)]
        [TestCase("if (kb.f3Key.wasPressedThisFrame || kb[Key.F3].isPressed) Show();", 0)]
        public void The_scan_knows_a_reader(string line, int lines) => Assert.AreEqual(lines, LinesThatRead(line));
    }
}
