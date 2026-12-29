using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // SHEET-READER-1 (home 12-28): every registered row of the balance sheet and every my-switch, written to one file, so the same seed can be
    // compared before and after a change that moves rows (tools/studio/sheet-dump-compare.sh). It reads the table by reflection, so it works
    // whether the table lives in CrashWatchSheet (before) or in the Core reader (after): a static "homes" and "switches" list, and Live(Type).
    // Each row: its value in every place it lives now, and, for a settings asset, the value in every asset of that type too, so a row no play
    // reaches (climb.steep_walk_x) is still compared. Run: CwProbe.RunAndQuit -cwSeed 1 -cw41 -cw19 -cwSheetHomes -sheetDump <file>
    public static class SheetDump
    {
        const BindingFlags S = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        static string F(float v) => v.ToString("R", CultureInfo.InvariantCulture);

        public static int Write(string path)
        {
            var table = Type.GetType("GE.Survival.Core.SheetRows, GE.Survival.Core") ?? typeof(CrashWatchSheet);
            var live = table.GetMethod("Live", S, null, new[] { typeof(Type) }, null);
            var lines = new List<string>();
            foreach (var list in new[] { "homes", "switches" })
            {
                var rows = (IEnumerable)table.GetField(list, S).GetValue(null);
                foreach (var h in rows)
                {
                    var ht = h.GetType(); string name = (string)ht.GetField("Name").GetValue(h); var on = (Type)ht.GetField("On").GetValue(h);
                    var get = (Func<object, float>)ht.GetField("Get").GetValue(h);
                    string Read(IEnumerable<object> os) { var l = new List<string>(); foreach (var o in os) { try { l.Add(F(get(o))); } catch (Exception e) { l.Add("error " + e.GetType().Name); } } return l.Count == 0 ? "none" : string.Join(" ", l); }
                    var one = on.GetField("One", S);
                    string now = one != null ? Read(new[] { one.GetValue(null) }) : Read(((IEnumerable)live.Invoke(null, new object[] { on })).Cast<object>());
                    string assets = "";
                    if (typeof(ScriptableObject).IsAssignableFrom(on))
                        assets = " | assets " + Read(AssetDatabase.FindAssets("t:" + on.Name).Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p, StringComparer.Ordinal)
                            .SelectMany(p => AssetDatabase.LoadAllAssetsAtPath(p)).Where(a => a && on.IsInstanceOfType(a)).Cast<object>());
                    lines.Add($"{(list == "homes" ? "row" : "switch")} {name} ({on.Name}): now {now}{assets}");
                }
            }
            lines.Sort(StringComparer.Ordinal); // a name may have more than one home; the order of registering is not compared
            File.WriteAllLines(path, lines); return lines.Count;
        }
    }
}
