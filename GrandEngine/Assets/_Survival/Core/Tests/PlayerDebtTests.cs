using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Core.Tests
{
    // CO-OP-BASE-1, step 1: the debt counter. It counts the places in the game's code that know only one player.
    // A kind may fall and never rise. Red for your new code: take a PlayerHandle (Core/Players) instead of raising the number.
    // The ceilings are the sums of player_debt.csv: kind,file,hits. After a fall, write the lower numbers there.
    // Everything found now is written to Temp/player_debt_now.csv in the same form.
    public class PlayerDebtTests
    {
        const string Any = @"\bFind(Any|First)?Objects?(ByType|OfType)\b";
        static readonly Dictionary<string, Regex> Kinds = new Dictionary<string, Regex>
        {
            ["Valley.Player"] = new Regex(@"\bValley\.Player\b"),
            ["Player.transform"] = new Regex(@"\.Player\.transform\b"),
            ["find by type"] = new Regex(Any),
            ["find OneRig"] = new Regex(@"\bFind(Any|First)ObjectByType<([\w.]+\.)?OneRig>"),
            ["Keyboard or Mouse.current"] = new Regex(@"\b(Keyboard|Mouse)\.current\b"),
            ["Camera.main"] = new Regex(@"\bCamera\.main\b"),
            ["static I"] = new Regex(@"\bstatic\s+[\w.]+\s+I\b\s*[{;=]"),
            ["static field"] = new Regex(@"^\s*(\[[^\]]*\]\s*)*((public|internal|private|protected)\s+)?static\s+(?!readonly|class|void|partial|event|extern|unsafe|implicit|explicit)[\w.<>,\[\]? ]+?\s+\w+\s*(=(?!>)|;|,)")
        };

        static int Hits(Regex kind, string text) => text.Split('\n').Sum(l => kind.Matches(Regex.Replace(l, "//.*$", "")).Count);

        static SortedDictionary<string, int> Found()
        {
            var found = new SortedDictionary<string, int>(StringComparer.Ordinal);
            string root = Application.dataPath.Replace('\\', '/') + "/_Survival";
            foreach (string f in Directory.GetFiles(root, "*.cs", SearchOption.AllDirectories))
            {
                string path = f.Replace('\\', '/').Substring(root.Length + 1);
                if (("/" + path).Contains("/Editor/") || ("/" + path).Contains("/Tests/"))
                    continue;
                string text = File.ReadAllText(f).Replace("\r", "");
                foreach (var k in Kinds)
                {
                    int n = Hits(k.Value, text);
                    if (n > 0)
                        found[k.Key + "," + path] = n;
                }
            }
            return found;
        }

        static int Total(IDictionary<string, int> of, string kind) => of.Where(x => x.Key.StartsWith(kind + ",", StringComparison.Ordinal)).Sum(x => x.Value);

        static List<string> Grown(IDictionary<string, int> found, IDictionary<string, int> ceiling)
        {
            var wrong = new List<string>();
            foreach (string kind in Kinds.Keys)
            {
                int now = Total(found, kind);
                int most = Total(ceiling, kind);
                if (now <= most)
                    continue;
                wrong.Add($"{kind}: {now} places, {most} are allowed. Take a player (Core/Players) instead. Grown in:");
                foreach (var f in found.Where(x => x.Key.StartsWith(kind + ",", StringComparison.Ordinal)))
                {
                    ceiling.TryGetValue(f.Key, out int was);
                    if (f.Value > was)
                        wrong.Add($"   {f.Key.Substring(kind.Length + 1)}: {f.Value}, was {was}");
                }
            }
            return wrong;
        }

        static Dictionary<string, int> Ceiling()
        {
            var most = new Dictionary<string, int>();
            foreach (string line in File.ReadAllLines(Application.dataPath + "/_Survival/Core/Tests/player_debt.csv").Skip(1))
            {
                if (line.Trim().Length == 0)
                    continue;
                int cut = line.LastIndexOf(',');
                most[line.Substring(0, cut)] = int.Parse(line.Substring(cut + 1));
            }
            return most;
        }

        [Test]
        public void No_new_code_knows_only_one_player()
        {
            var found = Found();
            File.WriteAllText(Application.dataPath + "/../Temp/player_debt_now.csv", "kind,file,hits\n" + string.Concat(found.Select(x => $"{x.Key},{x.Value}\n")));
            foreach (string kind in Kinds.Keys)
                Assert.Greater(Total(found, kind), 0, $"{kind}: nothing found at all, the scan looks in the wrong place");
            var most = Ceiling();
            TestContext.WriteLine(string.Join("\n", Kinds.Keys.Select(k => $"{k}: {Total(found, k)} of {Total(most, k)}")));
            var wrong = Grown(found, most);
            Assert.IsEmpty(wrong, string.Join("\n", wrong));
        }

        [Test]
        public void One_place_more_is_red_and_names_its_file()
        {
            var found = Found();
            var most = new Dictionary<string, int>(found);
            Assert.IsEmpty(Grown(found, most));
            found["Valley.Player,Loop/New.cs"] = 1;
            var wrong = Grown(found, most);
            Assert.AreEqual(2, wrong.Count);
            StringAssert.Contains("Loop/New.cs: 1, was 0", wrong[1]);
        }

        [TestCase("Valley.Player", "var p = o.Valley.Player; var q = Valley.Player.Body;", 2)]
        [TestCase("Valley.Player", "// Valley.Player", 0)]
        [TestCase("find OneRig", "Object.FindAnyObjectByType<GE.Survival.One.OneRig>();", 1)]
        [TestCase("static field", "        public static float KnockedUntil = -9f;", 1)]
        [TestCase("static field", "        static readonly List<int> ids = new List<int>();", 0)]
        [TestCase("static field", "        public static int LocalId => SaveParts.Me;", 0)]
        [TestCase("static field", "        public static bool On { get => a; set => a = value; }", 0)]
        public void The_scan_counts_what_it_says(string kind, string code, int hits) => Assert.AreEqual(hits, Hits(Kinds[kind], code));
    }
}
