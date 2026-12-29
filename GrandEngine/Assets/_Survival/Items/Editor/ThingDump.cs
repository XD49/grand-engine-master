using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Items.EditorTools
{
    // REWORK-1 1a (home 12-29): every value a thing has, as the running game reads it, written to one file, so a scene and a switch set can be
    // compared before and after a step that moves things to the thing table (tools/studio/thing-dump-compare.sh), like the 182-row sheet dump.
    // It reads by reflection (type names, no assembly references), so it works before and after the code moves. Three parts:
    //   obj   every serialized value of each loaded settings object that holds thing numbers (assets and scene copies), one JSON line each;
    //   kind  the playground pack's known kinds (id, name, stack), which are not serialized;
    //   eff   what the game gives: for each live inventory, how many of each id one place holds (its own StackOf, with every wrapper on it),
    //         and for each carry table, each id's kilos and stack (KgOf, StackOf); plus the switches that change them.
    // Run: -executeMethod GE.Survival.Items.EditorTools.ThingDump.RunScene -dumpScene Assets/....unity -thingDump <file> [-dumpWait 15] [-mySwitches <file>]
    //   (plain Play does not read -mySwitches: there the switch-set runs equal the plain ones and prove nothing about switches)
    // The crash world (the director's game: its pack wrap, the magazine, craft.slice's metal), with the switches read:
    //   CwProbe.RunAndQuit -cwSeed 1 -cw41 -cw19 -cwSheetHomes -mySwitches <file> -sheetDump <file> -thingDump <file>
    //   written as soon as the crash world is armed (its rifle handed over), before the probe's own sheet dump ends the run.
    [InitializeOnLoad]
    public static class ThingDump
    {
        static ThingDump()
        {
            if (Arg("-thingDump") == null || Arg("-dumpScene") != null) return;
            double armedT = -1, playT = -1; bool done = false;
            EditorApplication.update += () =>
            {
                if (done || !EditorApplication.isPlaying) return; double now = EditorApplication.timeSinceStartup; if (playT < 0) playT = now;
                var patT = Find("CrashWatchPatrol"); var pat = patT?.GetProperty("I", S)?.GetValue(null);
                bool armed = pat != null && (bool)patT.GetProperty("Armed").GetValue(pat);
                if (armed && armedT < 0) armedT = now;
                bool late = now - playT > 120;
                if (!(armed && now - armedT > 1.0) && !late) return;
                done = true; string to = Arg("-thingDump"); int n = Write(to, armed ? "crash world armed" : "crash world NOT armed after 120 s");
                Debug.Log($"THING DUMP written: {n} lines to {to} (crash world{(armed ? "" : ", NOT armed")})");
            };
        }
        static string Arg(string n) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        public static void RunScene()
        {
            string scene = Arg("-dumpScene"), to = Arg("-thingDump"); float wait = float.Parse(Arg("-dumpWait") ?? "15", CultureInfo.InvariantCulture); double t0 = -1;
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene(scene);
            EditorApplication.update += () =>
            {
                if (!EditorApplication.isPlaying) return; if (t0 < 0) t0 = EditorApplication.timeSinceStartup;
                if (EditorApplication.timeSinceStartup - t0 < wait) return;
                int n = Write(to); Debug.Log($"THING DUMP written: {n} lines to {to} ({scene}, plain Play)"); EditorApplication.Exit(0);
            };
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        // the settings that hold thing numbers today (system audit 12-29 and Coder 6's sources list)
        static readonly string[] Holders = { "CarrySettings", "ArmfulSettings", "ToolBarSettings", "ItemTable", "LoopSettings", "CrashWatchSettings", "FoodSettings" };
        // ids asked of every inventory and carry table, on top of the ids the tables and kinds name themselves: Coder 6's list (things-1, 51 + 14)
        // and the names the code stores (powder tin, magazine). Asking an id the game does not know shows its fallback, which is part of today's play.
        static readonly string[] Asked = {
            "stick", "kindling", "branch", "log", "trunk", "round", "plank", "rock", "ore", "plate", "glow_scrap", "metal", "cobble", "reeds", "twigs", "charred_bark",
            "grass", "boughs", "flake", "scrap", "machine_scrap", "core", "edge_rock", "log_jam", "dead_tree", "machine", "boulder", "clothes", "ammo_box", "matches",
            "axe", "shovel", "pick", "level", "tin", "bar", "officer", "injector", "flare", "blanket", "powder_tin", "powder tin", "powder", "coat", "magazine",
            "rifle_mag", "rifle", "launcher", "pistol", "mag", "shell", "stone", "sledge", "bench", "twig", "cloth", "burnt", "component", "flashbang", "shotgun",
            "sniper", "mg", "pistol_mag", "shotgun_shells", "sniper_clip", "mg_belt", "mod", "pickaxe", "mount", "coal" };
        // statics that change what a thing gives (switches), read where they live
        static readonly (string type, string member)[] Switches = { ("LoopInventory", "WoodRules"), ("CraftSlice", "On"), ("FireRocks", "On"), ("CrashWatchSheet", "SwitchedOff") };

        const BindingFlags I = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, S = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        static string F(object v) => v is float f ? f.ToString("R", CultureInfo.InvariantCulture) : v is double d ? d.ToString("R", CultureInfo.InvariantCulture) : v is IFormattable x ? x.ToString(null, CultureInfo.InvariantCulture) : v?.ToString() ?? "null";
        static readonly Regex InstanceId = new Regex("\"instanceID\": -?\\d+");

        static Type Find(string name) => AppDomain.CurrentDomain.GetAssemblies().Where(a => a.GetName().Name.StartsWith("GE.Survival", StringComparison.Ordinal))
            .SelectMany(a => { try { return a.GetTypes(); } catch (ReflectionTypeLoadException e) { return e.Types.Where(t => t != null); } }).FirstOrDefault(t => name.Contains('.') ? t.FullName == name : t.Name == name);

        static string Label(UnityEngine.Object o)
        {
            string path = AssetDatabase.GetAssetPath(o);
            if (!string.IsNullOrEmpty(path)) return "asset " + path + (AssetDatabase.IsMainAsset(o) ? "" : "#" + o.name);
            if (o is Component c) { var t = c.transform; string p = t.name; while (t.parent) { t = t.parent; p = t.name + "/" + p; } return "scene " + p; }
            return "runtime " + o.name;
        }

        static IEnumerable<MonoBehaviour> Live() => UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Where(mb => mb && (mb.GetType().Namespace ?? "").StartsWith("GE.Survival", StringComparison.Ordinal));

        public static int Write(string path, string where = "plain Play")
        {
            var lines = new List<string> { $"where {where}" };
            var ids = new SortedSet<string>(Asked, StringComparer.Ordinal);
            // obj: every serialized value
            foreach (var name in Holders)
            {
                var t = Find(name); if (t == null) { lines.Add($"obj {name} | no such type"); continue; }
                List<(string label, object o)> objs;
                if (typeof(UnityEngine.Object).IsAssignableFrom(t))
                    objs = Resources.FindObjectsOfTypeAll(t).Where(o => o).Select(o => (label: Label(o), o: (object)o)).OrderBy(x => x.label, StringComparer.Ordinal).ToList();
                else // a plain settings class (FoodSettings): the copies live components hold
                    objs = Live().SelectMany(mb => mb.GetType().GetFields(I).Where(f => f.FieldType == t).Select(f => (label: $"{mb.GetType().Name}.{f.Name} {Label(mb)}", o: f.GetValue(mb))))
                        .Where(x => x.o != null).OrderBy(x => x.label, StringComparer.Ordinal).ToList();
                if (objs.Count == 0) lines.Add($"obj {name} | none loaded");
                var seen = new Dictionary<string, int>();
                foreach (var (label, o) in objs)
                {
                    seen.TryGetValue(label, out int k); seen[label] = k + 1; string l = k == 0 ? label : $"{label} [{k + 1}]";
                    foreach (var j in (o is UnityEngine.Object uo ? EditorJsonUtility.ToJson(uo, true) : JsonUtility.ToJson(o, true)).Split('\n')) { var s = j.Trim(); if (s.Length > 0) lines.Add($"obj {name} {l} | {InstanceId.Replace(s, "\"instanceID\": _")}"); }
                    // ids the tables name
                    if (name == "CarrySettings" && t.GetField("weights")?.GetValue(o) is IEnumerable rows) foreach (var r in rows) ids.Add((string)r.GetType().GetField("id").GetValue(r));
                    if (name == "ItemTable" && t.GetField("rows")?.GetValue(o) is IEnumerable irows) foreach (var r in irows) ids.Add((string)r.GetType().GetField("id").GetValue(r));
                }
            }
            // kind: the playground pack's kinds
            var packT = Find("PlaygroundPack");
            if (packT != null)
                foreach (var pack in UnityEngine.Object.FindObjectsByType(packT, FindObjectsInactive.Include, FindObjectsSortMode.None).Cast<Component>().OrderBy(c => Label(c), StringComparer.Ordinal))
                    if (packT.GetField("Kinds", I)?.GetValue(pack) is IDictionary kinds)
                        foreach (var key in kinds.Keys.Cast<string>().OrderBy(k => k, StringComparer.Ordinal))
                        {
                            var kd = kinds[key]; var kt = kd.GetType(); ids.Add(key);
                            lines.Add($"kind {Label(pack)} | {key} name {F(kt.GetField("Name")?.GetValue(kd))} stack {F(kt.GetField("Stack")?.GetValue(kd))}");
                        }
            // eff: switches, then each live inventory and each carry table
            foreach (var (tn, m) in Switches)
            {
                var t = Find(tn); object v = null;
                if (t != null) v = t.GetField(m, S)?.GetValue(null) ?? t.GetProperty(m, S)?.GetValue(null);
                lines.Add($"eff switch {tn}.{m} {(t == null ? "no such type" : F(v))}");
            }
            var invT = Find("GE.Survival.Inventory.Inventory"); var invs = new List<(string label, object inv)>();
            if (invT != null)
                foreach (var mb in Live())
                {
                    var mt = mb.GetType();
                    foreach (var f in mt.GetFields(I).Where(f => f.FieldType == invT)) { var v = f.GetValue(mb); if (v != null) invs.Add(($"{mt.Name}.{f.Name} {Label(mb)}", v)); }
                    foreach (var p in mt.GetProperties(I).Where(p => p.PropertyType == invT && p.GetIndexParameters().Length == 0 && p.CanRead))
                    { object v = null; try { v = p.GetValue(mb); } catch { } if (v != null && !invs.Any(x => ReferenceEquals(x.inv, v))) invs.Add(($"{mt.Name}.{p.Name} {Label(mb)}", v)); }
                }
            invs = invs.GroupBy(x => x.inv).Select(g => g.OrderBy(x => x.label, StringComparer.Ordinal).First()).OrderBy(x => x.label, StringComparer.Ordinal).ToList();
            if (invs.Count == 0) lines.Add("eff inventory | none live");
            foreach (var (label, inv) in invs)
            {
                var stackOf = (Func<string, int>)invT.GetField("StackOf").GetValue(inv);
                lines.Add($"eff inventory {label} | places bar {F(invT.GetField("BarSlots").GetValue(inv))} pack {F(invT.GetField("PackSlots").GetValue(inv))}");
                foreach (var id in ids) { string n; try { n = F(stackOf(id)); } catch (Exception e) { n = "error " + e.GetType().Name; } lines.Add($"eff inventory {label} | stack {id} {n}"); }
            }
            var carryT = Find("CarrySettings");
            if (carryT != null)
                foreach (var c in Resources.FindObjectsOfTypeAll(carryT).Select(o => (label: Label(o), o)).OrderBy(x => x.label, StringComparer.Ordinal))
                    foreach (var id in ids)
                        lines.Add($"eff carry {c.label} | {id} kg {F(carryT.GetMethod("KgOf").Invoke(c.o, new object[] { id }))} stack {F(carryT.GetMethod("StackOf").Invoke(c.o, new object[] { id }))} known {F(carryT.GetMethod("Knows").Invoke(c.o, new object[] { id }))}");
            File.WriteAllLines(path, lines); return lines.Count;
        }
    }
}
