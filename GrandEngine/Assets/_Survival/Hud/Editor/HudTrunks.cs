using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Swarm;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // TRUNKS-BLOCK-1 (crash.trunks_block): one play, any seed (-hoSeed n), the rows from -mySwitches with the switch on. The place comes from this world's own trunks: one with room on both sides, he on one,
    // three machines on the other. Near him the trunk is a real log: do they go round it to him and never through? The same with the rule off by hand, to show the check sees one that walks through. Is the map the same
    // whether the trunks are still shapes or real? Cut: its cells open. A save from before the cut, loaded: they are closed again. "Through" is measured from the trunk's own line, not by asking the rule.
    public static partial class HudGate
    {
        static bool trunkProof;
        public static void Trunks()
        {
            var args = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(args, "-hoSeed"); int seed = i >= 0 && i + 1 < args.Length && int.TryParse(args[i + 1], out int n) ? n : 1;
            UnityEditor.AssetDatabase.LoadAssetAtPath<GE.Survival.Terrain.TerrainSettings>(LandAsset).seed = hullSeed = seed; trunkProof = true;
            EditorSceneManager.OpenScene(SleeperStart.LoopScene); SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1"); GateRun.Begin(); mostS = 1200;
            Begin("trunks.txt", RunWindowBites());
        }

        static float FeetAt(Vector3 p) => Mathf.Max(CrashWatchRig.I.GroundY(p.x, p.z), CrashWatchRig.I.FloorTop(p.x, p.z));
        static float ThickM(CrashLogs.Log l) => SizeLook.Wood * (l.Name == "burnt trunk" ? l.ButtCm * 0.00425f : (l.ButtCm + l.TopCm) * 0.0025f);
        /// <summary>is the middle of a body (a core of 7 cm) in that trunk</summary>
        static bool InTrunk(CrashLogs.Log l, Vector3 p, bool itsFeet = false) { float y = itsFeet ? Mathf.Max(FeetAt(p), p.y) : FeetAt(p); /* one in the air is as high as it is */ return CrashWatchPatrol.LinesApart(new Vector3(p.x, y + 0.45f, p.z), new Vector3(p.x, y + 0.90f, p.z), l.A, l.B) < ThickM(l) + 0.07f; }
        /// <summary>the cells within 2 m of that trunk: how many are closed on the stored map, and for how many the rule says otherwise now</summary>
        static (int shut, int differ) RoundTrunk(SwarmRig sw, CrashLogs.Log l)
        {
            var open = Map<byte[]>(sw, "open"); var o = Map<Vector2>(sw, "fo"); float fc = Map<float>(sw, "fc"); int nx = sw.Nx, shut = 0, differ = 0; Physics.SyncTransforms(); Vector2 a = new Vector2(l.A.x, l.A.z), b = new Vector2(l.B.x, l.B.z);
            for (int c = 0; c < open.Length; c++) { var m = new Vector2(o.x + (c % nx + 0.5f) * fc, o.y + (c / nx + 0.5f) * fc); if (CrashLane.Seg(m, a, b) > 2f) continue; if (open[c] == 0) shut++; if (sw.GroundCall.Closed(m.x, m.y, sw.Feet, sw.Blocked) != (open[c] == 0)) differ++; }
            return (shut, differ);
        }

        /// <summary>the cells within 2 m of that trunk: shut or open on the stored map, and the ground at the middle and at the 25 places of each where the rule asks for a body</summary>
        static Dictionary<int, (bool shut, Vector2 mid, float[] feet)> CellsRound(SwarmRig sw, CrashLogs.Log l)
        {
            var d = new Dictionary<int, (bool, Vector2, float[])>(); var open = Map<byte[]>(sw, "open"); var o = Map<Vector2>(sw, "fo"); float fc = Map<float>(sw, "fc"); Vector2 a = new Vector2(l.A.x, l.A.z), b = new Vector2(l.B.x, l.B.z);
            for (int c = 0; c < open.Length; c++) { var m = new Vector2(o.x + (c % sw.Nx + 0.5f) * fc, o.y + (c / sw.Nx + 0.5f) * fc); if (CrashLane.Seg(m, a, b) > 2f) continue; var f = new float[25]; for (int k = 0; k < 25; k++) f[k] = FeetAt(new Vector3(m.x + (k / 5 - 2) * fc * 0.25f, 0f, m.y + (k % 5 - 2) * fc * 0.25f)); d[c] = (open[c] == 0, m, f); }
            return d;
        }
        /// <summary>how far the trunk stands out of that ground in this cell, m: its highest top within a body's 25 cm of one of the 25 places, over the ground at that place, and in the cell's box over the ground in its middle. Less than nothing: not there</summary>
        static float StandsOut(CrashLogs.Log l, Vector2 mid, float[] feet, float fc)
        {
            float R = ThickM(l), most = -9f; int n = Mathf.CeilToInt(Vector3.Distance(l.A, l.B) / 0.02f);
            for (int i = 0; i <= n; i++)
            {
                var q = Vector3.Lerp(l.A, l.B, i / (float)n); var at = new Vector2(q.x, q.z); if ((at - mid).sqrMagnitude > 4f) continue;
                void Ask(float off, float feetY) { if (off < R) most = Mathf.Max(most, q.y + Mathf.Sqrt(R * R - off * off) - feetY); } // the trunk's round back: its top is lower to the side of its line
                for (int k = 0; k < 25; k++) Ask(Mathf.Max(0f, Vector2.Distance(at, mid + new Vector2(k / 5 - 2, k % 5 - 2) * (fc * 0.25f)) - 0.25f), feet[k]);
                Ask(new Vector2(Mathf.Max(0f, Mathf.Abs(at.x - mid.x) - 0.45f), Mathf.Max(0f, Mathf.Abs(at.y - mid.y) - 0.45f)).magnitude, feet[12]);
            }
            return most;
        }
        /// <summary>each cell that is otherwise than before: right only where the trunk now stands more than 20 cm (the step a body walks over) out of the measured ground and before did not, or the other way round</summary>
        static bool ChangedRight(SwarmRig sw, CrashLogs.Log l, Dictionary<int, (bool shut, Vector2 mid, float[] feet)> was, out string say)
        {
            var now = CellsRound(sw, l); float fc = Map<float>(sw, "fc"); int n = 0, right = 0; say = "";
            foreach (var kv in was)
            {
                if (!now.TryGetValue(kv.Key, out var b)) { n++; say += " a cell is gone from the map;"; continue; } var a = kv.Value; if (a.shut == b.shut) continue; n++; float h0 = StandsOut(l, a.mid, a.feet, fc), h1 = StandsOut(l, b.mid, b.feet, fc); bool ok = b.shut ? h0 <= 0.20f && h1 > 0.20f : h0 > 0.20f && h1 <= 0.20f; if (ok) right++;
                float low = 9f, high = -9f; for (int k = 0; k < 25; k++) { float d = b.feet[k] - a.feet[k]; low = Mathf.Min(low, d); high = Mathf.Max(high, d); }
                say += $" ({a.mid.x:0.0}, {a.mid.y:0.0}) {(b.shut ? "closed" : "opened")}: the trunk stood out {h0 * 100f:0.0} cm, now {h1 * 100f:0.0} cm, the ground there moved {low * 100f:0.0} to {high * 100f:0.0} cm{(ok ? "" : " NOT EXPLAINED")};";
            }
            say = n == 0 ? "no cell is otherwise than before" : $"{n} cells otherwise than before, {right} of them because the trunk passed 20 cm over the ground:{say}"; return right == n;
        }

        static IEnumerator TrunksAsked(CrashWatchPatrol patrol)
        {
            var sw = patrol.Swarm; var r = CrashWatchRig.I; var life = patrol.Life; var logs = r.LogsNow; O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f); O.Snow.SetWeatherNow(WeatherKind.Clear); yield return Kept(3);
            Say(CrashWatchPatrol.TrunksBlock && CrashLogs.On && logs, $"seed {r.T.Seed}: crash.trunks_block {CrashWatchPatrol.TrunksBlock}, crash.real_logs {CrashLogs.On}, the logs' script {(bool)logs}"); if (!CrashWatchPatrol.TrunksBlock || !logs) yield break;
            Say(patrol.TrunksRuled > 0 && patrol.TrunksPlain == 0, $"{patrol.TrunksRuled} trunks of the wreck are under the rule, {patrol.TrunksPlain} have no still shape"); MapDiffers("the first look", patrol);

            // a trunk with room on both sides: he 3 m to one side, they 3 m to the other, both with a way on their map
            CrashLogs.Log log = null; Vector3 him = default, it = default, mid = default; float best = float.MaxValue; int tried = 0, rooms = 0; yield return Frames(3); Physics.SyncTransforms(); var wake = r.HullBodyAt;
            bool Room(Vector3 p) => sw.InWindow(p) && O.Valley.Ground.Contains(p.x, p.z) && O.Valley.Ground.WaterDepth(p.x, p.z) < 0.05f && !Asked<bool>(patrol, "Blocked", p) && !Asked<bool>(patrol, "BodyIn", p.x, p.z, 0.25f) && !sw.CutOff(p);
            foreach (var l in logs.Logs)
            {
                if (l.His || l.ButtCm < 15f) continue; var ax = l.B - l.A; ax.y = 0f; ax.Normalize(); var side = new Vector3(ax.z, 0f, -ax.x);
                for (float k = 0.2f; k < 0.85f; k += 0.1f) for (int s = -1; s <= 1; s += 2)
                {
                    var m = Vector3.Lerp(l.A, l.B, k); tried++; if (!sw.InWindow(m) || !InTrunk(l, m) || !Asked<bool>(patrol, "Blocked", m)) continue; Vector3 h = m + side * (3f * s), q = m - side * (3f * s); h.y = FeetAt(h); q.y = FeetAt(q);
                    if (Mathf.Abs(h.y - q.y) > 1.2f || !Room(h) || !Room(q)) continue; rooms++; float d = FlatM(m, wake); if (d < best) { best = d; log = l; him = h; it = q; mid = m; }
                }
            }
            Say(log != null, $"a trunk with room on both sides: {rooms} of {tried} places looked at{(log == null ? "" : $"; the nearest to the wake place: a '{log.Name}' of {log.ButtCm:0} cm, {Vector3.Distance(log.A, log.B):0.0} m long, at ({mid.x:0.0}, {mid.z:0.0}), {best:0} m from it")}"); if (log == null) yield break;
            var still = RoundTrunk(sw, log); O.Move.Place(him + Vector3.up * 0.1f, 0f); yield return Until(() => log.P != null, 30); yield return Kept(8); // it settles
            Say(log.P != null && !log.His, $"he stands 3 m from it and it is a real log now ({log.P != null}), not his ({!log.His})"); if (log.P == null) yield break; int reads = patrol.TrunkReads, wreckN = patrol.WreckOnMap; var first = CellsRound(sw, log);

            var real = RoundTrunk(sw, log); Say(real.shut > 0 && real.shut == still.shut && real.differ == 0, $"round it {still.shut} cells were closed while it was a still shape, {real.shut} now that it is real; the rule says otherwise in {real.differ}"); MapDiffers("the trunk is real", patrol);

            yield return ThreeCome("the trunk is a real log", patrol, log, him, it, mid, true);
            // the same with the rule off: the check must see them walk through
            CrashWatchPatrol.TrunksBlock = false; yield return Kept(1); Physics.SyncTransforms(); sw.ReadGround(); var without = RoundTrunk(sw, log); Log($"   --   the rule off by hand: round it {without.shut} cells are closed, {real.shut - without.shut} fewer");
            yield return ThreeCome("the rule off by hand", patrol, log, him, it, mid, false);
            CrashWatchPatrol.TrunksBlock = true; yield return Kept(1); Physics.SyncTransforms(); sw.ReadGround(); var again = RoundTrunk(sw, log); bool fair = ChangedRight(sw, log, first, out string why); Say(without.shut < real.shut && again.differ == 0 && fair, $"the rule on again: {again.shut} cells closed round it ({real.shut} at first), {without.shut} without it; {why}"); var second = CellsRound(sw, log);

            // all of them still shapes, then real again: nothing of the map changes and no cell is read for it
            var was = CopyMap(sw); logs.Paused = true; yield return Kept(7); bool drawn = log.P == null; var a = RoundTrunk(sw, log); int reads2 = patrol.TrunkReads; logs.Paused = false; yield return Until(() => log.P != null, 20); yield return Kept(7); var b = RoundTrunk(sw, log); int turned = 0; var now = Map<byte[]>(sw, "open"); for (int c = 0; c < now.Length; c++) if (now[c] != was.Open[c]) turned++;
            Say(drawn && log.P != null && a.differ == 0 && b.differ == 0 && turned == 0 && patrol.TrunkReads == reads && reads2 == reads && patrol.WreckOnMap == wreckN, $"from real to still ({drawn}) and back ({log.P != null}): the rule says otherwise in {a.differ} and {b.differ} cells round it, {turned} cells of the map turned, {patrol.TrunkReads - reads} readings; solids counted {wreckN} and {patrol.WreckOnMap}");

            // cut: its cells open. And a save from before, loaded: closed again
            string save = Path.Combine(Path.GetTempPath(), "trunks_check.sav"); Log("   --   " + O.SaveDebug(save)); yield return Kept(1);
            var axe = Object.FindAnyObjectByType<WoodAxe>(); int off = axe.RoundsOff, hits = 0; var piece = log.P; axe.GateTarget = piece; while (axe.RoundsOff == off && hits < 80) { axe.Hit(piece.Mid); hits++; yield return Kept(0.2); } axe.GateTarget = null; yield return Until(() => log.His, 5); yield return Kept(0.5);
            var cut = RoundTrunk(sw, log); Say(log.His && patrol.TrunkReads == reads + 1 && cut.shut < real.shut && cut.differ == 0, $"cut after {hits} strikes it is his ({log.His}): {real.shut} cells were closed round it, {cut.shut} are now, the rule says otherwise in {cut.differ}; read again {patrol.TrunkReads - reads} time(s), {patrol.TrunkReadMs:0.0} ms in that frame"); MapDiffers("the trunk is cut", patrol);
            Log("   --   " + O.LoadDebug(save)); yield return Kept(7); File.Delete(save); patrol = CrashWatchPatrol.I; patrol.EnsureSwarm(); yield return Kept(2); sw = patrol.Swarm; yield return Until(() => Map<byte[]>(sw, "open") != null, 20); yield return Kept(1);
            CrashLogs.Log twin = null; foreach (var l in CrashWatchRig.I.LogsNow.Logs) if ((l.A - log.A).sqrMagnitude < 1e-4f) twin = l; if (twin == null) { Say(false, "after the load the trunk is there"); yield break; }
            var back = RoundTrunk(sw, twin); bool fair2 = ChangedRight(sw, twin, second, out string why2); Say(!twin.His && back.differ == 0 && fair2, $"the save from before the cut: it is the wreck's again ({!twin.His}), {back.shut} cells closed round it ({again.shut} before the save), the rule says otherwise in {back.differ}; {why2}"); MapDiffers("the save loaded", patrol);
        }

        /// <summary>Three are sent at him from the other side of the trunk, 30 s. must: none may pass through it and one must reach him. Else: at least one must be seen in it, or the check is blind</summary>
        static IEnumerator ThreeCome(string name, CrashWatchPatrol patrol, CrashLogs.Log log, Vector3 him, Vector3 it, Vector3 mid, bool must)
        {
            var sw = patrol.Swarm; var life = patrol.Life; TakeAway(life); O.Move.Place(him + Vector3.up * 0.1f, 0f); yield return Kept(1); int gone = 0; for (int k = 0; k < SwarmRig.Max; k++) if (sw.IsAlive(k)) { sw.Remove(k); gone++; }
            foreach (var line in sw.MapRound(him, 8).Split('\n')) Log("          " + line); var along = log.B - log.A; along.y = 0f; along.Normalize(); sent.Clear(); sentGen.Clear();
            for (int i = -1; i <= 1; i++) { var p = it + along * (0.6f * i); if (Asked<bool>(patrol, "BodyIn", p.x, p.z, 0.25f)) p = it; p.y = FeetAt(p); int k = sw.Spawn(p, 0f); if (k >= 0) { sent.Add(k); sentGen.Add(sw.Gen[k]); } }
            life.enabled = true; yield return Frames(2); life.Call(O.Valley.Player.transform.position, 60f); int n = sent.Count, through = 0, b0 = life.Bites, held0 = patrol.BodyHeld + patrol.BodyPushes; var last = new Vector3[n]; var went = new float[n]; var inIt = new bool[n]; var near = new float[n]; var wentAt = new float[n]; for (int i = 0; i < n; i++) { last[i] = sw.Pos[sent[i]]; near[i] = 99f; }
            float t0 = Time.time, next = 0f;
            while (Time.time - t0 < 30f)
            {
                Keep(); yield return null; var he = O.Valley.Player.transform.position; if (life.Hunters == 0) life.Call(he, 60f);
                for (int i = 0; i < n; i++)
                {
                    if (!StillMine(sw, i)) continue; var p = sw.Pos[sent[i]]; float step = FlatM(p, last[i]); went[i] += step; bool now = false; int parts = Mathf.Max(1, Mathf.CeilToInt(step / 0.05f)); for (int j = 1; j <= parts && !now; j++) now = InTrunk(log, Vector3.Lerp(last[i], p, j / (float)parts), true); last[i] = p; // also between two frames
                    if (now && !inIt[i]) { through++; if (through <= 5) Log($"   --   {name}: machine {sent[i]} is in the trunk at ({p.x:0.0}, {p.z:0.0}), {Time.time - t0:0.0} s"); } inIt[i] = now; float d = FlatM(p, he); if (d < near[i]) { near[i] = d; wentAt[i] = went[i]; }
                }
                if (Time.time - t0 >= next) { next += 5f; string row = ""; for (int i = 0; i < n; i++) row += StillMine(sw, i) ? $" [{last[i].x:0.0}, {last[i].z:0.0}; {FlatM(last[i], he):0.0} m from him, went {went[i]:0.0} m]" : " [gone]"; Log($"   --   {name} {Time.time - t0:0} s:{row}"); }
            }
            int reached = 0; string ways = ""; for (int i = 0; i < n; i++) { if (near[i] < 2f) reached++; ways += $" {near[i]:0.0} m after {wentAt[i]:0.0} m of way;"; }
            string said = $"{name}: {gone} others taken away, {n} sent from {FlatM(it, him):0.0} m: in the trunk {through} time(s), {reached} came within 2 m of him, nearest:{ways} bites {life.Bites - b0}; the body rule turned or held a step {patrol.BodyHeld + patrol.BodyPushes - held0} times";
            if (must) { Say(n == 3 && through == 0, $"none goes through it. {said}"); Say(reached > 0, $"{name}: at least one comes round it to him ({reached} of {n})"); } else Say(through > 0, $"the check sees them go through. {said}");
            TakeAway(life); life.enabled = false; yield return Kept(1);
        }
    }
}
