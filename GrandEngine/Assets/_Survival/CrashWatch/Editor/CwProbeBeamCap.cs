using System.Collections;
using System.IO;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // The rifle's drop beam with its cap (drop.beam_grow_cap_m). -cwBeamCap -cwOut <folder> [-cwSeed n]. FORCED: noon then the night hour he starts at, clear, no patrol, the camera set by hand
    //   JUDGES: the drawn widths at 8, 27, 40 and 540 m, with the cap 0 (as before) and 40; the beam is gone after the rifle is taken. The look is judged by eye, from the stills
    public static partial class CwProbe
    {
        static bool CwBeamCap => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwBeamCap") >= 0;
        static IEnumerator RunBeamCap()
        {
            var args = System.Environment.GetCommandLineArgs(); int ox = System.Array.IndexOf(args, "-cwOut"); CrashWatchRestart.ProbeFocus = true; double w0 = EditorApplication.timeSinceStartup;
            while ((!CrashWatchRig.I || !CrashWatchRig.I.StartSettled || !CrashWatchPatrol.I || !CrashWatchPatrol.I.RifleLies) && EditorApplication.timeSinceStartup - w0 < 900) yield return null;
            var r = CrashWatchRig.I; var pat = CrashWatchPatrol.I; if (!r || !pat || !pat.RifleLies || ox < 0) { Say("RESULT cwBeamCap: 1 FAILED (no rifle lies there, or no -cwOut)"); Done(1); yield break; }
            string dir = Path.GetFullPath(args[ox + 1]); Directory.CreateDirectory(dir); CrashWatchPatrol.ProbeOff = true; yield return Seconds(3f); int bad = 0; float play = r.S.dropBeamGrowCapM; float startT = O.Clock.T;
            Say($"=== the rifle's drop beam, seed {T.Seed}; the cap in the sheet is {play:0} m; the rifle at ({pat.RifleAt.x:0.0}, {pat.RifleAt.z:0.0})"); if (!Mathf.Approximately(play, 40f)) { bad++; Say("  RED: the sheet's row did not reach the game (40 wanted)"); }
            var fc = T.Camera; var cam = Cam(); var at = pat.RifleAt + Vector3.up * 2f;
            LineRenderer Line(string n) { foreach (var l in Object.FindObjectsByType<LineRenderer>(FindObjectsSortMode.None)) if (l.name == n) return l; return null; }
            Vector3 Eye(float d) { Vector3 best = at + Vector3.forward * d; for (int k = 0; k < 72; k++) { var e = at + Quaternion.Euler(0f, k * 5f, 0f) * Vector3.forward * d; e.y = T.Gen.Height(e.x, e.z) + 1.7f; if (k == 0) best = e; if (!Physics.Linecast(e, pat.RifleAt + Vector3.up * (pat.DropBeamTopM - 1f), ~0, QueryTriggerInteraction.Ignore)) return e; } return best; }
            foreach (bool night in new[] { false, true })
            {
                O.Clock.Set(night ? startT : DayClock.DayS(O.Clock.S) * 0.5f); O.Snow.SetWeatherNow(WeatherKind.Clear); yield return Seconds(3f);
                foreach (float d in new[] { 8f, 27f, 40f, 540f }) foreach (float cap in new[] { 0f, play })
                {
                    r.S.dropBeamGrowCapM = cap; if (fc) fc.enabled = false; var eye = Eye(d); cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(at + Vector3.up * 3f - eye)); yield return null; cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(at + Vector3.up * 3f - eye)); yield return null; cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(at + Vector3.up * 3f - eye));
                    var b = Line("drop beam (stand-in)"); var g = Line("drop beam glow (stand-in)"); if (!b || !g) { bad++; Say("  RED: the beam or its glow is not there"); continue; }
                    float dm = (b.GetPosition(0) - eye).magnitude, k = Mathf.Max(1f, (cap > 0f ? Mathf.Min(dm, cap) : dm) / 8f), w = CrashWatchPatrol.BeamW0 * k; bool ok = Mathf.Abs(b.startWidth - w) < 0.02f * w && Mathf.Abs(g.startWidth - 3.6f * w) < 0.02f * 3.6f * w; if (!ok) bad++;
                    if (!night) Say($"  {(ok ? "ok " : "RED")} from {dm:0.0} m, cap {cap:0}: the beam {b.startWidth:0.00} m wide (wanted {w:0.00}), its glow {g.startWidth:0.00} m, {pat.DropBeamTopM:0} m high");
                    if (d < 20f) continue; var rt = new RenderTexture(1600, 900, 24); var was = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = was; RenderTexture.active = rt; var tx = new Texture2D(1600, 900, TextureFormat.RGB24, false); tx.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0); RenderTexture.active = null; File.WriteAllBytes(Path.Combine(dir, $"beam_{(night ? "night" : "noon")}_{d:0}m_cap{cap:0}.png"), tx.EncodeToPNG()); Object.Destroy(tx); rt.Release(); Object.Destroy(rt);
                }
            }
            r.S.dropBeamGrowCapM = play; if (fc) fc.enabled = true; O.Move.Place(pat.RifleAt + Vector3.up * 0.2f, 0f); yield return Seconds(1f); bool took = pat.TakeRifle(); yield return null; yield return null;
            bool gone = took && !Line("drop beam (stand-in)") && !Line("drop beam glow (stand-in)") && !GameObject.Find("drop beam foot glow (stand-in)"); if (!gone) bad++; Say($"  {(gone ? "ok " : "RED")} the rifle taken: {took}; two frames later beam, glow, foot glow and word are gone: {gone}");
            Say($"RESULT cwBeamCap seed {T.Seed}: {(bad == 0 ? "PASS" : bad + " FAILED")}"); CrashWatchRestart.ProbeFocus = false; Done(bad == 0 ? 0 : 1);
        }
    }
}
