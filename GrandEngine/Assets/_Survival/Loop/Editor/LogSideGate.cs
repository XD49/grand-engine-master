using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.FireScene.EditorTools;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // LOG-SIDE-1 (Lead 12-27): a true save and load in the game. Six piles of a log on two logs (the right one 20, 14 or 10 cm thick), saved with the
    // game's own save (OneRig.SaveDebug, a file on disk) and loaded five times; after each load every log is woken, as a step beside it would. Before that
    // the same logs are only woken five times: what they move anyway. SIDE_OUT: where the save and the list of its logs go. SIDE_LOAD: a save made by an
    // OLDER build (with its list) is loaded instead: is every log there, with the wood it had, and how far does it move?
    // On the game's own moving ground (TERRAIN-1b's wood scene: land, snow, dig, wood and OneRig, seed 1): the Playground's ground is fixed, and a save there
    // holds no wood at all (the first run of 12-27 was void for that).
    //   Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.LogSideGate -logFile <log>   (WINDOWED)
    public static partial class LoopTools
    {
        public static void LogSideGate() => GateGo(LogSideRun(), Terrain1bWoodScene.ScenePath, () => { foreach (var id in AssetDatabase.FindAssets("t:TerrainSettings")) { var ts = AssetDatabase.LoadAssetAtPath<TerrainSettings>(AssetDatabase.GUIDToAssetPath(id)); ts.newSeedEachPlay = false; ts.seed = 1; EditorUtility.SetDirty(ts); } }); // dirty: so that opening the scene does not drop it; never saved

        static IEnumerator LogSideRun()
        {
            float t = Time.time; while ((W == null || !W.Ready || W.Bodies == null || O == null || O.Valley == null || O.Valley.Ground == null) && Time.time - t < 120f) yield return null;
            if (W == null || !W.Ready || O == null) { Check(false, "the wood scene did not come up"); Done(); yield break; }
            var rig = W; var g = O.Valley.Ground; Time.captureFramerate = 30; yield return Seconds(4f);
            bool win = O.Valley is IWindowSave ws && ws.Windowed; Check(win, "the ground is the game's moving window, so the save is the game's own whole-world save"); if (!win) { Done(); yield break; }
            string dir = System.Environment.GetEnvironmentVariable("SIDE_OUT"), old = System.Environment.GetEnvironmentVariable("SIDE_LOAD"); if (string.IsNullOrEmpty(dir)) dir = Application.temporaryCachePath; Directory.CreateDirectory(dir);
            var inv = CultureInfo.InvariantCulture; string N(float v) => v.ToString("R", inv);
            Dictionary<int, WoodPiece> ById() { var d = new Dictionary<int, WoodPiece>(); foreach (var p in rig.W.Pieces) d[p.Id] = p; return d; }
            // move: the larger of the two ends
            float Moved(WoodPiece p, (Vector3 a, Vector3 b, float kg, bool top) w) => Mathf.Max((p.A - w.a).magnitude, (p.B - w.b).magnitude) * 100f;
            IEnumerator Wake(IEnumerable<int> ids) { var d = ById(); foreach (int id in ids) if (d.TryGetValue(id, out var p)) { var b = rig.Bodies.Of(p); if (b != null) rig.Bodies.Rest.Wake(b, "gate"); } yield return Seconds(8f); }
            string Say(Dictionary<int, (Vector3 a, Vector3 b, float kg, bool top)> was, out int gone, out float kgOff, out float worst)
            {
                var d = ById(); gone = 0; kgOff = 0f; worst = 0f; var tops = new List<string>(); float under = 0f;
                foreach (var kv in was) { if (!d.TryGetValue(kv.Key, out var p)) { gone++; continue; } kgOff = Mathf.Max(kgOff, Mathf.Abs(p.Kg - kv.Value.kg)); float m = Moved(p, kv.Value); worst = Mathf.Max(worst, m); if (kv.Value.top) tops.Add(m.ToString("0.0", inv)); else under = Mathf.Max(under, m); }
                return $"top logs moved {string.Join(" ", tops)} cm, the logs under them at most {under.ToString("0.0", inv)} cm; {gone} gone, wood off by at most {kgOff * 1000f:0} g";
            }

            if (!string.IsNullOrEmpty(old))
            {
                var had = new Dictionary<int, (Vector3 a, Vector3 b, float kg, bool top)>();
                foreach (var line in File.ReadAllLines(Path.Combine(old, "logs.txt"))) { var c = line.Split(' '); if (c.Length < 9) continue; float F(int i) => float.Parse(c[i], inv); had[int.Parse(c[0], inv)] = (new Vector3(F(1), F(2), F(3)), new Vector3(F(4), F(5), F(6)), F(7), c[8] == "1"); }
                int ld = rig.PiecesLoaded; string s0 = O.LoadDebug(Path.Combine(old, "side.sav")); yield return Frames(5);
                Check(s0.StartsWith("loaded"), $"a save made by an older build: {s0}, {rig.PiecesLoaded - ld} pieces of wood read"); string at0 = Say(had, out int g0, out float k0, out _);
                Check(g0 == 0 && k0 < 0.02f, $"every one of its {had.Count} logs is there: {at0}"); yield return Seconds(8f); yield return Wake(had.Keys); Debug.Log($"LOOPC SIDE old save, woken once: {Say(had, out _, out _, out _)}"); Done(); yield break;
            }

            // six piles, 2.5 m apart, on the nearest ground that is level to 6 cm over each pile and has no wood within 2 m
            var c0 = O.Valley.Player.transform.position; var spots = new List<Vector3>(); float H(float x, float z) => g.SurfaceHeight(x, z);
            for (float far = 3f; far < 60f && spots.Count < 6; far += 1f) for (int k = 0; k < 36 && spots.Count < 6; k++)
                {
                    var q = c0 + Quaternion.Euler(0f, k * 10f, 0f) * Vector3.forward * far; if (!g.Contains(q.x, q.z)) continue; q.y = H(q.x, q.z); float lo = q.y, hi = q.y; for (int m = 0; m < 8; m++) { var e = q + Quaternion.Euler(0f, m * 45f, 0f) * Vector3.forward * 0.6f; float h = H(e.x, e.z); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); }
                    if (hi - lo > 0.06f || spots.Any(o => Flat(o - q).magnitude < 2.5f) || rig.W.Pieces.Any(p => Flat(p.Mid - q).magnitude < 2f)) continue; spots.Add(q);
                }
            if (spots.Count < 6) { Check(false, $"only {spots.Count} level places found"); Done(); yield break; }
            var thick = new[] { 20f, 14f, 10f, 20f, 14f, 10f }; var set = new List<(WoodPiece p, bool top)>();
            WoodPiece Lay(float cm, Vector3 at, Vector3 d) { var p = rig.W.MakeOf(WoodFire.KindOf(cm), cm, 1f, 0.1f, at - d * 0.5f, at + d * 0.5f); rig.W.Pieces.Add(p); rig.PlaceAt(p, at, d); return p; }
            for (int i = 0; i < 6; i++)
            {
                var at = spots[i]; float yaw = i < 3 ? 22.5f : 33.75f; var up = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; var ac = Quaternion.Euler(0f, yaw + 90f, 0f) * Vector3.forward;
                set.Add((Lay(20f, at - ac * 0.13f + Vector3.up * 0.1f, up), false)); set.Add((Lay(thick[i], at + ac * (0.03f + thick[i] / 200f) + Vector3.up * (thick[i] / 200f), up), false)); yield return Seconds(3f);
                var top = Lay(20f, at + Vector3.up * 0.34f, up); rig.Bodies.Put(top, true); set.Add((top, true)); yield return Seconds(3f);
            }
            var ids = set.Select(x => x.p.Id).ToList(); for (int i = 0; i < 3; i++) yield return Wake(ids);
            Dictionary<int, (Vector3 a, Vector3 b, float kg, bool top)> Now() { var d = ById(); return set.Where(x => d.ContainsKey(x.p.Id)).ToDictionary(x => x.p.Id, x => { var p = d[x.p.Id]; return (p.A, p.B, p.Kg, x.top); }); }
            var w0 = Now(); Debug.Log("LOOPC SIDE piles, right log " + string.Join(" ", thick) + " cm: top log above the ground " + string.Join(" ", set.Where(x => x.top).Select(x => ((x.p.Mid.y - g.SurfaceHeight(x.p.Mid.x, x.p.Mid.z)) * 100f).ToString("0", inv))) + " cm");
            for (int i = 1; i <= 5; i++) { yield return Wake(ids); Debug.Log($"LOOPC SIDE only woken {i}: {Say(w0, out _, out _, out _)}"); }
            w0 = Now(); string path = Path.Combine(dir, "side.sav"), said = O.SaveDebug(path); Check(said.StartsWith("saved") && rig.PiecesSaved >= 18, said + $", {rig.PiecesSaved} pieces of wood in it");
            File.WriteAllLines(Path.Combine(dir, "logs.txt"), w0.Select(k => $"{k.Key} {N(k.Value.a.x)} {N(k.Value.a.y)} {N(k.Value.a.z)} {N(k.Value.b.x)} {N(k.Value.b.y)} {N(k.Value.b.z)} {N(k.Value.kg)} {(k.Value.top ? 1 : 0)}"));
            for (int i = 1; i <= 5; i++)
            {
                if (i > 1) O.SaveDebug(path + "2"); int ld = rig.PiecesLoaded; var pre = Now(); string s = O.LoadDebug(i > 1 ? path + "2" : path); yield return Frames(5); string at = Say(pre, out int gone, out float kg, out float jump);
                Check(s.StartsWith("loaded") && rig.PiecesLoaded - ld >= 18 && gone == 0 && kg < 0.02f && jump < 1f, $"load {i}: {s}, {rig.PiecesLoaded - ld} pieces read; just after it {at}"); yield return Seconds(4f); yield return Wake(ids); Debug.Log($"LOOPC SIDE loaded and woken {i}: {Say(w0, out _, out _, out _)}");
            }
            Done();
        }
    }
}
