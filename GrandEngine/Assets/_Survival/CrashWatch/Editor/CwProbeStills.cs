using System.Collections.Generic;
using System.IO;
using GE.Survival.FireScene;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // STILLS (the Lead 12-28): six stills of the hull night for the director, from standing height, no text on them. -cwStills, with -cwFireNight -cwAtHull.
    // Stills 3 and 6 need wood on a soot lane and on a bank: the probe lets sticks go there itself (said in stills.txt, not on the picture).
    public static partial class CwProbe
    {
        static bool CwStills => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwStills") >= 0;
        static readonly bool[] stDone = new bool[7]; static float stWoodT = -1f; static Vector3 stSoot, stBank; static bool stSootOk, stBankOk;
        static void StShot(string name, Vector3 camAt, Vector3 lookAt, string note)
        {
            string od = outDir, pr = pre; outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/world/crash-watcher/stills-1769/")); Directory.CreateDirectory(outDir); pre = "";
            try { Shot(name, camAt, lookAt, note); } finally { outDir = od; pre = pr; }
        }
        // a camera place d m from the target at eye height with nothing of the wreck between; prefers the side away from 'awayFrom'
        static bool stClear;
        static Vector3 StCam(Vector3 target, float d, Vector3 awayFrom, float eye = 1.6f)
        {
            stClear = false;
            var rr = CrashWatchRig.I; var t = T; Vector3 baseDir = Flat(target - awayFrom).sqrMagnitude > 0.01f ? Flat(target - awayFrom).normalized : Vector3.forward; Vector3 best = target + baseDir * d;
            foreach (float deg in new[] { 0f, 25f, -25f, 50f, -50f, 80f, -80f, 120f, -120f, 150f, -150f, 180f })
            {
                var c = target + Quaternion.Euler(0f, deg, 0f) * baseDir * d; if (t.Ground == null || !t.Ground.Contains(c.x, c.z)) continue; c.y = Mathf.Max(t.Ground.SurfaceHeight(c.x, c.z), rr.FloorTop(c.x, c.z)) + eye;
                if (deg == 0f) best = c; if (!Physics.Linecast(c, target, ~0, QueryTriggerInteraction.Ignore)) { stClear = true; return c; }
            }
            return best;
        }
        static void StDrop(Vector3 at, int n)
        {
            var wf = W; float len = 1.1f; foreach (var k in WoodFire.Kinds) if (k.kind == "stick") len = k.len;
            for (int i = 0; i < n; i++)
            {
                var q = at + Quaternion.Euler(0f, i * 67f, 0f) * Vector3.forward * (0.15f * i); var dir = Quaternion.Euler(0f, 30f + i * 55f, 0f) * Vector3.forward;
                var p = wf.W.Make("stick", 0.1f, q, q + dir * len); p.Alone = true; wf.W.Pieces.Add(p); wf.PlaceAt(p, q, dir); var b = wf.Bodies != null ? wf.Bodies.Of(p) : null; if (b != null) { b.Lift(0.25f); b.Settle(); }
            }
        }
        static void StillsTick(float hn)
        {
            var rr = CrashWatchRig.I; var pat = Object.FindAnyObjectByType<CrashWatchPatrol>(); if (!rr || !rr.HullNightLaid || N == null || N.Phase != "night") return;
            var fireAt = rr.HullFireAt; var me = T.Player.transform.position;
            if (stWoodT < 0f)
            {
                stWoodT = Time.time; stSootOk = rr.SootPoint(out stSoot); stBankOk = rr.BankPoint(out stBank);
                if (stSootOk) StDrop(stSoot + Vector3.up * 0.3f, 4); if (stBankOk) StDrop(stBank + Vector3.up * 0.3f, 3);
                Say($"  STILLS: sticks let go by the probe on a soot lane at {(stSootOk ? $"({stSoot.x:0.0}, {stSoot.z:0.0})" : "NO SPOT FOUND")} and on a bank at {(stBankOk ? $"({stBank.x:0.0}, {stBank.z:0.0})" : "NO SPOT FOUND")}");
                return;
            }
            if (Time.time - stWoodT < 10f) return;
            if (!stDone[1]) { stDone[1] = true; var c = Cam().transform; StShot("1_wake_view", c.position, c.position + c.forward * 10f, "the play camera as it stands: him at his place in the first hull, the hull fire lit, night"); }
            if (!stDone[2])
            {
                stDone[2] = true; Vector3 mid = Vector3.zero; int n = 0; foreach (var f in rr.FirePoints) if (Flat(f - fireAt).magnitude < 20f) { mid += f; n++; }
                var from = n > 0 ? fireAt - Flat(mid / n - fireAt) : fireAt - Vector3.forward; var cam = StCam(fireAt + Vector3.up * 1.2f, 25f, from, 1.7f);
                StShot("2_crash_from_25m", cam, fireAt + Vector3.up * 1.5f, $"the crash at night from {Flat(cam - fireAt).magnitude:0} m outside, eye height 1.7 m, looking at the hull fire");
            }
            if (!stDone[3] && stSootOk) { stDone[3] = true; var cam = StCam(stSoot + Vector3.up * 0.1f, 2.6f, fireAt, 1.65f); StShot("3_black_lane_sticks", cam, stSoot + Vector3.up * 0.05f, "a soot lane in a site fire's light with four sticks the probe let go 0.5 m over it 10 s before; standing height 1.65 m, 2.6 m away"); }
            if (!stDone[6] && stBankOk) { stDone[6] = true; var cam = StCam(stBank + Vector3.up * 0.1f, 2.8f, fireAt, 1.65f); StShot("6_bank_with_wood", cam, stBank, "a drift bank in a fire's light with three sticks the probe let go 0.5 m over it 10 s before; standing height 1.65 m, 3.5 m away"); }
            if (pat && pat.Swarm)
            {
                var sw = pat.Swarm;
                if (!stDone[4] && Time.time - pat.LastHeldT < 0.05f && Flat(pat.LastHeldAt - fireAt).magnitude < 14f)
                {
                    int k4 = -1; float bd = 0.3f; for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k)) { float d = Flat(sw.Pos[k] - pat.LastHeldAt).magnitude; if (d < bd) { bd = d; k4 = k; } }
                    if (k4 >= 0 && !Physics.Linecast(sw.Pos[k4] + Vector3.up * 0.6f, me + Vector3.up * 1f, ~0, QueryTriggerInteraction.Ignore) == false)
                    { var tgt = sw.Pos[k4] + Vector3.up * 0.5f; var cam = StCam(tgt, 3.5f, me, 1.6f); if (stClear) { stDone[4] = true; StShot("4_machine_held_at_wall", cam, tgt, $"machine {k4} held by the body rule against a wreck solid, {Flat(sw.Pos[k4] - me).magnitude:0.0} m from him, a solid between them; 3.5 m away, eye height 1.6 m, a clear line from the camera to it"); } }
                }
                if (!stDone[5]) for (int k = 0; k < sw.Count && !stDone[5]; k++)
                {
                    if (!sw.IsAlive(k)) continue; var p = sw.Pos[k]; float g = T.Ground.SurfaceHeight(p.x, p.z), f = rr.FloorTop(p.x, p.z); if (f - g < 0.05f || Flat(p - fireAt).magnitude > 9f || rr.OpenSky(p.x, p.z)) continue;
                    var tgt = p + Vector3.up * 0.3f; var cam = StCam(tgt, 2.6f, fireAt, 1.1f); if (!stClear) continue; stDone[5] = true; StShot("5_machine_on_floor_plates", cam, tgt, $"machine {k} standing on a wreck floor {(f - g) * 100f:0} cm over the ground, {Flat(p - me).magnitude:0.0} m from him; 2.6 m away, camera 1.1 m up, a clear line from the camera to it");
                }
            }
        }
        static void StillsEnd() { string o = ""; for (int i = 1; i <= 6; i++) if (!stDone[i]) o += " " + i; Say(o == "" ? "  STILLS: all six taken" : "  STILLS NOT TAKEN:" + o + " (the case did not come up in this night)"); }
    }
}
