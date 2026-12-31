using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace GE.Survival.Core
{
    // SHEET-READER-1 (home 12-28): the balance sheet's reader, out of the crash folder. The form of numbers.csv, the table of rows (each a name,
    // how to read it, how to write it, and the kind of thing it lives on), where each kind lives now, and the director's my-switches.csv.
    // Each area registers its own rows: one assembly line names a class whose static Rows() adds them (see SheetRowsFrom). The crash world
    // still does the loading into play (CrashWatchSheet): only it uses the sheet.
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
    public sealed class SheetRowsFromAttribute : Attribute { public readonly Type Rows; public SheetRowsFromAttribute(Type rows) { Rows = rows; } }

    public static class SheetRows
    {
        // every area's rows, once, in a fixed order (assemblies by name, then the classes they name)
        static SheetRows()
        {
            foreach (var a in AppDomain.CurrentDomain.GetAssemblies().Where(a => a.GetName().Name.StartsWith("GE.", StringComparison.Ordinal)).OrderBy(a => a.GetName().Name, StringComparer.Ordinal))
                foreach (var at in a.GetCustomAttributes(typeof(SheetRowsFromAttribute), false).Cast<SheetRowsFromAttribute>().OrderBy(x => x.Rows.FullName, StringComparer.Ordinal))
                    at.Rows.GetMethod("Rows", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, Type.EmptyTypes, null).Invoke(null, null);
        }

        // where each kind lives now: each area tells the reader; a switch on a static lives nowhere (it is set before the scene loads)
        static readonly List<Func<Type, IEnumerable<object>>> places = new List<Func<Type, IEnumerable<object>>>();
        public static void Places(Func<Type, IEnumerable<object>> where) => places.Add(where);
        static readonly Dictionary<Type, Func<IEnumerable<object>>> where = new Dictionary<Type, Func<IEnumerable<object>>>();
        public static void Where<T>(Func<IEnumerable<T>> live) where T : class
        {
            if (where.ContainsKey(typeof(T))) throw new InvalidOperationException($"SHEET {typeof(T).Name}: two areas say where it lives");
            where[typeof(T)] = () => live();
        }
        public static IEnumerable<object> Live(Type t)
        {
            if (t == typeof(StaticSwitch)) yield break;
            if (where.TryGetValue(t, out var w)) foreach (var o in w()) yield return o;
            foreach (var p in places) foreach (var o in p(t)) yield return o;
        }

        // ---------------- the file ----------------
        public sealed class Row { public string Name, Text, Unit; public float Value, Lo, Hi; public bool Ok; }
        public sealed class Sheet
        {
            public string Date = "?"; public bool Refused; public readonly List<string> Faults = new List<string>(), Unknown = new List<string>(), NotInSheet = new List<string>();
            public readonly Dictionary<string, Row> Numbers = new Dictionary<string, Row>(), Checks = new Dictionary<string, Row>();
        }
        public static bool Num(string s, out float v) => float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v) && !float.IsNaN(v) && !float.IsInfinity(v);
        // reads the text and judges it. Fresh: the names the game has that no file has had yet (none now); any other missing name refuses the file
        public static readonly HashSet<string> Fresh = new HashSet<string> { "zone.start.wind_night_ms", "zone.start.trees_n", "zone.start.trees_min_m", "zone.start.trees_max_m", "zone.start.trees_near_n", "zone.start.trees_near_m", "zone.start.lying_n", "zone.start.lying_min_m", "zone.start.lying_max_m", "zone.start.hull_fire_flame_h", "zone.start.near_fire_flame_h", "zone.start.fires_flame_min_h", "zone.start.fires_flame_max_h", "patrol.night_visits", "patrol.visit_stay_h", "patrol.sight_cone_deg", "patrol.sight_day_m", "patrol.sight_night_m", "patrol.sight_fog_share", "patrol.sight_fire_bonus_m", "patrol.sight_fire_near_m", "patrol.notice_s", "patrol.lose_s", "patrol.hear_shot_m", "patrol.look_s", "patrol.fire_see_m", "patrol.fire_near_m", "patrol.fire_look_s", "patrol.fire_search_m", "patrol.fire_search_min", "patrol.fire_search_max", "patrol.fire_search_look_s", "patrol.fire_visit_s", "patrol.fire_strength", "patrol.shot_strength", "patrol.shot_valid_s", "patrol.shot_near_m", "patrol.shot_search_m", "patrol.shot_search_min", "patrol.shot_search_max", "patrol.shot_search_look_s", "patrol.shot_visit_s", "patrol.route_points", "patrol.route_min_m", "patrol.route_max_m", "patrol.spawn_min_m", "patrol.spawn_max_m", "enemy.snow_slow_share", "enemy.slope_slow_share", "enemy.sink_share", "enemy.snow_cost_share", "patrol.alive_max", "patrol.remove_far_m", "patrol.remove_unseen_s", "zone.start.finds_near_m", "zone.start.finds_x" }; // NIGHT-FIX-1 (12-27): a last good file from before it is not refused for lacking it
        public static Sheet Parse(string text)
        {
            var sh = new Sheet(); var seen = new HashSet<string>(); var lines = text.TrimStart('\uFEFF').Replace("\r", "").Split('\n');
            if (lines.Length == 0 || lines[0].Trim() != "name,value,unit,lowest,highest") sh.Faults.Add("the first line is not name,value,unit,lowest,highest");
            for (int i = 1; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue; var c = lines[i].Split(',');
                if (c.Length != 5) { sh.Faults.Add($"line {i + 1} has {c.Length} cells, not 5"); continue; }
                string n = c[0].Trim(); if (!seen.Add(n)) { sh.Faults.Add($"{n} is there twice"); continue; }
                if (n == "sheet.date") { sh.Date = c[1].Trim(); continue; }
                var r = new Row { Name = n, Text = c[1].Trim(), Unit = c[2].Trim() }; bool check = n.StartsWith("check.", StringComparison.Ordinal);
                if (!check && !names.Contains(n)) { sh.Unknown.Add(n); continue; }
                if (check && !checkNames.Contains(n)) { sh.Unknown.Add(n); continue; }
                if (!Num(r.Text, out r.Value)) sh.Faults.Add($"{n} is {(r.Text.Length == 0 ? "empty" : r.Text)}");
                else if (!Num(c[3], out r.Lo) || !Num(c[4], out r.Hi)) sh.Faults.Add($"{n} has no lowest or highest");
                else if (r.Value < r.Lo || r.Value > r.Hi) sh.Faults.Add($"{n} {r.Text} is outside {c[3]} to {c[4]}");
                else r.Ok = true;
                (check ? sh.Checks : sh.Numbers)[n] = r;
            }
            if (!seen.Contains("sheet.date")) sh.Faults.Add("sheet.date is gone");
            foreach (var n in names) if (!seen.Contains(n)) { if (Fresh.Contains(n)) sh.NotInSheet.Add(n); else sh.Faults.Add($"{n} is gone"); }
            foreach (var n in checkNames) if (!seen.Contains(n)) sh.Faults.Add($"{n} is gone");
            sh.Refused = sh.Faults.Count > 0; return sh;
        }

        // ---------------- the table: each number and its home ----------------
        public sealed class Home { public string Name; public Type On; public Func<object, float> Get; public Action<object, float> Set; }
        public static readonly List<Home> homes = new List<Home>(); public static readonly HashSet<string> names = new HashSet<string>(); public static HashSet<string> checkNames = new HashSet<string>();
        public static void H<T>(string name, Func<T, float> get, Action<T, float> set) { homes.Add(new Home { Name = name, On = typeof(T), Get = o => get((T)o), Set = set == null ? (Action<object, float>)null : (o, v) => set((T)o, v) }); names.Add(name); }
        public static int R(float v) => Mathf.RoundToInt(v);
        public static int HomeCount => homes.Count; public static int NameCount => names.Count;
        // every home as it is now, with or without a file (gates): name -> its value in each place it lives, one after the other
        public static SortedDictionary<string, string> Snapshot()
        {
            var d = new SortedDictionary<string, string>(StringComparer.Ordinal); var live = new Dictionary<Type, List<object>>();
            foreach (var h in homes)
            {
                if (!live.TryGetValue(h.On, out var l)) live[h.On] = l = new List<object>(Live(h.On)); string v = ""; foreach (var o in l) v += (v.Length > 0 ? " " : "") + h.Get(o).ToString("R", CultureInfo.InvariantCulture);
                d[h.Name] = d.TryGetValue(h.Name, out var was) ? was + " | " + v : v;
            }
            return d;
        }

        public static string Arg(string name) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, name); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        public static bool SwitchedOff => Array.IndexOf(Environment.GetCommandLineArgs(), "-sheetOff") >= 0; // gates: the game without the file
        // ---------------- MY-SWITCHES: the director's own switches ----------------
        // GrandEngine/my-switches.csv, on his PC only (git ignores it; his fetch, checkout -f, leaves it alone). Read after numbers.csv, every start
        // of the crash world (not with -sheetOff). A row: name,value (the sheet's five cells are taken too; the rest is not read). 1, on, yes or true
        // turns a switch on; 0, off, no or false off. A name that is not in Switches, or a value that is none of those, is refused with one log line
        // and the start goes on. No file: every switch at its default. The list below is the only list (reports/gate/SWITCHES.md must name the same).
        public const string MineFile = "my-switches.csv";
        public static readonly List<Home> switches = new List<Home>();
        public sealed class StaticSwitch { public static readonly StaticSwitch One = new StaticSwitch(); }
        public static void SwStatic(string name, Func<bool> get, Action<bool> set) => Sw<StaticSwitch>(name, _ => get(), (_, v) => set(v));
        public static void Sw<T>(string name, Func<T, bool> get, Action<T, bool> set) => switches.Add(new Home { Name = name, On = typeof(T), Get = o => get((T)o) ? 1f : 0f, Set = (o, v) => set((T)o, v > 0.5f) });
        public static IEnumerable<string> Switches { get { foreach (var h in switches) yield return h.Name; } }
        // the rows of the file: what is taken (name -> 1 or 0), and one line for each row refused; allowed: the switch names
        public static Dictionary<string, float> ParseMine(string text, ICollection<string> allowed, List<string> refused)
        {
            var got = new Dictionary<string, float>(); var lines = text.TrimStart('\uFEFF').Replace("\r", "").Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim().TrimStart('\uFEFF'); if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal) || line.StartsWith("name,", StringComparison.Ordinal)) continue;
                var c = line.Split(','); string n = c[0].Trim(), v = c.Length > 1 ? c[1].Trim().ToLowerInvariant() : "";
                if (!allowed.Contains(n)) { refused.Add($"line {i + 1} \"{line}\": {n} is not a switch"); continue; }
                if (v == "1" || v == "on" || v == "yes" || v == "true") got[n] = 1f;
                else if (v == "0" || v == "off" || v == "no" || v == "false") got[n] = 0f;
                else refused.Add($"line {i + 1} \"{line}\": {(v.Length == 0 ? "no value" : v)} is not 1 or 0");
            }
            return got;
        }
        public static string MinePath() { string f = Arg("-mySwitches") ?? Path.Combine(Path.GetDirectoryName(Application.dataPath), MineFile); return !File.Exists(f) && File.Exists(f + ".txt") ? f + ".txt" : f; } // Notepad may add .txt
        // the switches on a static (SwStatic) are read once as Play starts, before the scene loads: what they change is made before the crash world
        // reads the file (the crash's land cut is made with the land), and they hold through restarts. Only rows in the file change them; Play's end puts back what was.
        static readonly List<Action> earlyUndo = new List<Action>(); static bool earlyHooked;
        // SWITCH-READ-1 (31 Dec): after the SubsystemRegistration step, where some classes clear their own switch (MakeBook, FireLight, FirePits,
        // WoodFireAway) in no fixed order; a restart runs this step again right after its clears (CrashWatchRestart)
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        static void EarlyStatics()
        {
            EarlyUndo(); if (SwitchedOff) return; string f = MinePath(); if (!File.Exists(f)) return;
            Dictionary<string, float> rows; try { rows = ParseMine(File.ReadAllText(f), new HashSet<string>(Switches), new List<string>()); } catch (Exception) { return; } // the refused lines are said at the crash world's start
            foreach (var h in switches)
            {
                if (h.On != typeof(StaticSwitch) || !rows.TryGetValue(h.Name, out var v)) continue; float was = h.Get(StaticSwitch.One);
                if (was == v) { Debug.Log($"MY-SWITCHES {h.Name}: already {(v > 0.5f ? "on" : "off")} (before the scene)"); continue; }
                h.Set(StaticSwitch.One, v); var hh = h; earlyUndo.Add(() => hh.Set(StaticSwitch.One, was)); Debug.Log($"MY-SWITCHES {h.Name}: {(was > 0.5f ? "on" : "off")} -> {(v > 0.5f ? "on" : "off")} (before the scene)");
            }
            if (!earlyHooked) { Application.quitting += EarlyUndo; earlyHooked = true; }
        }
        static void EarlyUndo() { for (int i = earlyUndo.Count - 1; i >= 0; i--) earlyUndo[i](); earlyUndo.Clear(); }
    }
}
