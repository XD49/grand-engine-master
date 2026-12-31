using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Fire;
using GE.Survival.Loop.Grid;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // BUILD-1 (Lead 31 Dec): with haul.one_weight on a hand-made test stick on the far pad once got a weight that is not a number.
    // This run asks whether that can happen in play: the seeded world with the director's switches (haul.one_weight on,
    // haul.by_weight off, grid.frame on), wood made in several ways, and after each way every piece is read for a number that is
    // not one, and the log for a refused body weight.
    //   Unity -batchmode -nographics -executeMethod GE.Survival.Loop.EditorTools.LoopTools.GridWeightCheck -gridSeed 1
    public static partial class LoopTools
    {
        public static void GridWeightCheck()
        {
            int seed = 1; var args = System.Environment.GetCommandLineArgs(); int ai = System.Array.IndexOf(args, "-gridSeed");
            if (ai >= 0 && ai + 1 < args.Length) int.TryParse(args[ai + 1], out seed);
            GateGo(GridWeightRun(seed), "Assets/_Survival/LoopScene/Scenes/Survival_Loop.unity", () =>
            { foreach (var id in AssetDatabase.FindAssets("t:TerrainSettings")) { var ts = AssetDatabase.LoadAssetAtPath<TerrainSettings>(AssetDatabase.GUIDToAssetPath(id)); ts.newSeedEachPlay = false; ts.seed = seed; EditorUtility.SetDirty(ts); } });
        }
        static int weightBad; static string weightFirst = "";
        static void WeightLog(string msg, string stack, LogType type) { if (type != LogType.Log && (msg.Contains("NaN") || msg.Contains("is not valid"))) { weightBad++; if (weightFirst == "") weightFirst = msg.Length > 200 ? msg.Substring(0, 200) : msg; } }
        static bool Num(float f) => !float.IsNaN(f) && !float.IsInfinity(f);
        static bool Num(Vector3 v) => Num(v.x) && Num(v.y) && Num(v.z);
        static void WeightScan(string what, bool probe = false)
        {
            var w = W.W; int bad = 0; string first = ""; var kinds = new SortedDictionary<string, int>();
            foreach (var p in w.Pieces)
            {
                kinds[p.Kind] = kinds.TryGetValue(p.Kind, out int c) ? c + 1 : 1;
                bool ok = Num(p.Cm) && Num(p.Len) && Num(p.A) && Num(p.B) && Num(p.Kg);
                foreach (var s in p.S) if (!Num(s.Kg) || !Num(s.Kg0) || !Num(s.Water)) ok = false;
                if (!ok) { bad++; if (first == "") first = $"{p.Kind} {p.Id}: cm {p.Cm}, len {p.Len}, kg {p.Kg}, A {p.A}, B {p.B}, seg0 kg {p.S[0].Kg} kg0 {p.S[0].Kg0} water {p.S[0].Water}, held {p.Held}"; }
            }
            var ks = new List<string>(); foreach (var kv in kinds) ks.Add($"{kv.Value} {kv.Key}");
            string line = $"WEIGHT {what}: {w.Pieces.Count} pieces ({string.Join(", ", ks)}); {bad} with a number that is not one{(bad > 0 ? " (first: " + first + ")" : "")}; {weightBad} such lines in the log so far{(weightFirst != "" ? " (first: " + weightFirst + ")" : "")}";
            if (probe) Debug.Log("LOOPC probe: " + line); else Check(bad == 0 && weightBad == 0, line);
        }
        static IEnumerator GridWeightRun(int seed)
        {
            float t = Time.time;
            while ((W == null || !W.Ready || I == null || I.Inv == null || O == null || O.Valley == null || O.Valley.Ground == null || !O.Valley.Player) && Time.time - t < 240f) yield return null;
            if (W == null || !W.Ready || I == null || O == null || O.Valley == null) { Check(false, $"seed {seed}: the seeded world did not come up"); Done(); yield break; }
            var o = O; var gd = o.Valley.Ground; var pl = o.Valley.Player.transform; Time.captureFramerate = 30; weightBad = 0; weightFirst = ""; Application.logMessageReceived += WeightLog;
            var one = GE.Survival.Core.SheetRows.switches.Find(x => x.Name == "haul.one_weight");
            Check(one != null, "the switch haul.one_weight is in the list"); if (one == null) { Application.logMessageReceived -= WeightLog; Done(); yield break; }
            FrameSwitchSet(true); one.Set(GE.Survival.Core.SheetRows.StaticSwitch.One, 1f); HaulRules.Live.byWeight = false; yield return Seconds(4f);
            var w = W.W; Vector3 At(float fwd, float side) { var p = pl.position + pl.forward * fwd + pl.right * side; p.y = gd.SurfaceHeight(p.x, p.z) + 0.15f; return p; }
            Debug.Log($"LOOPC WEIGHT seed {seed}: haul.one_weight {GE.Survival.FireScene.ArmfulSettings.OneWeight}, haul.by_weight {HaulRules.Live.byWeight}, grid.frame on; the ground under him {gd.SurfaceHeight(pl.position.x, pl.position.z):0.00}");
            WeightScan("the land's own wood as the world starts");
            one.Set(GE.Survival.Core.SheetRows.StaticSwitch.One, 0f); yield return Frames(10); one.Set(GE.Survival.Core.SheetRows.StaticSwitch.One, 1f); yield return Frames(10);
            WeightScan("the switch turned off and on again");
            // made as the game's own makers do (WoodFire.MakeOf), lying on real ground
            var made = new List<WoodPiece>(); int i = 0;
            foreach (var kind in new[] { "stick", "twig", "log", "round" })
            { var a = At(2f, -1.5f + i++); var q = w.MakeOf(kind, kind == "round" ? 22f : kind == "log" ? 12f : kind == "twig" ? 1f : 3f, 0.9f, 0.2f, a - pl.right * 0.45f, a + pl.right * 0.45f); w.Pieces.Add(q); made.Add(q); }
            yield return Seconds(2f); WeightScan("a stick, kindling, a split log and a round made on the ground");
            // out of the pack
            var pack = I.Inv; for (int n = 0; n < 3; n++) pack.Add("stick", null); int slot = -1; for (int n = 0; n < pack.Slots.Length; n++) if (!pack.Slots[n].Empty && pack.Slots[n].Id == "stick") slot = n;
            int before = w.Pieces.Count; if (slot >= 0) I.DropOut(slot, 3); yield return Seconds(2f);
            WeightScan($"three sticks dropped out of the pack ({w.Pieces.Count - before} new pieces)");
            // an armful put down by the rig's own call
            { var a = pl.position + Vector3.up; var st = w.MakeOf("stick", 3f, 0.9f, 0f, a, a + pl.right * 0.9f); w.Pieces.Add(st); st.Held = true; W.Hands.Add(st); yield return Frames(4); W.QAll(); yield return Seconds(2f); }
            WeightScan($"a stick in the hands, put down by the hold of Q ({W.Hands.Count} left in the hands)");
            // the game's own save and load
            string dir = Path.Combine(Path.GetTempPath(), "grid-weight-check"); Directory.CreateDirectory(dir); string sv = Path.Combine(dir, "w.sav");
            string said = o.SaveDebug(sv); yield return Seconds(1f); string back = o.LoadDebug(sv); yield return Seconds(4f);
            WeightScan($"saved and loaded (\"{said}\", \"{back}\")");
            // what the pad's check did: a stick held, then taken away as stock while the switch is turned
            { var a = pl.position + Vector3.up; var st = w.MakeOf("stick", 3f, 0.9f, 0f, a, a + pl.right * 0.9f); w.Pieces.Add(st); st.Held = true; W.Hands.Add(st); yield return Frames(4);
              W.Hands.Remove(st); st.Held = false; HaulStock.TakeCount("stick", 1, st.Mid, 1.5f); if (w.Pieces.Contains(st)) w.Pieces.Remove(st);
              one.Set(GE.Survival.Core.SheetRows.StaticSwitch.One, 0f); yield return Frames(10); one.Set(GE.Survival.Core.SheetRows.StaticSwitch.One, 1f); yield return Seconds(1f); }
            WeightScan("the pad check's own steps on real ground (a held stick taken away as stock, the switch turned)");
            // a probe, not play: a stick at a place with no height, as the far pad gives
            int logBefore = weightBad;
            { var a = At(3f, 0f); a.y = float.NaN; var st = w.MakeOf("stick", 3f, 0.9f, 0f, a - pl.right * 0.45f, a + pl.right * 0.45f); w.Pieces.Add(st); yield return Seconds(1.5f);
              WeightScan("PROBE, not play: a stick laid at a height that is not a number", true);
              Debug.Log($"LOOPC probe: that stick gave {weightBad - logBefore} log lines of this kind: {(weightBad > logBefore ? "a place with no height is enough to give them" : "a place with no height alone does not give them")}");
              w.Pieces.Remove(st); yield return Frames(5); }
            foreach (var q in made) w.Pieces.Remove(q);
            Application.logMessageReceived -= WeightLog; FrameSwitchSet(false); one.Set(GE.Survival.Core.SheetRows.StaticSwitch.One, 0f); yield return Frames(3);
            Done();
        }
    }
}
