using System.Collections;
using GE.Survival.FireScene;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // WAKE-GROUND-1 (Coder 5): he dies 380 m and more from the wake place, in four directions, and the OLD waking puts him back (ColdBody).
    // -cw31 -cw38 -cwWake -cwSeed 1, with body.wake_on_ground,1 or 0 in the -mySwitches file (the same lines for both).
    // FORCED and said in the lines: the crash world's own restart after a death is taken off (it comes before this waking, so the game never reaches it today); noon, calm, no machines; he is set down far off and killed by a call.
    public static partial class CwProbe
    {
        static bool CwWake => Arg("-cwWake");
        // the land's own height at the point of the window round `from` that lies nearest the wake place
        static float WakeEdge(Vector3 home, Vector3 from) { float hx = T.Ground.Nx * T.Ground.Cell * 0.5f, hz = T.Ground.Nz * T.Ground.Cell * 0.5f; return T.Gen.Height(Mathf.Clamp(home.x, from.x - hx, from.x + hx), Mathf.Clamp(home.z, from.z - hz, from.z + hz)); }
        static IEnumerator WakeRun()
        {
            bool on = ColdBody.WakeOnGround; Say($"=== WAKE-GROUND, seed {T.Seed}, body.wake_on_ground {(on ? "ON" : "OFF")} ===");
            { float tw = Time.realtimeSinceStartup; while (CrashWatchRestart.KeysDead && Time.realtimeSinceStartup - tw < 180f) yield return null; }
            CrashWatchPatrol.ProbeHold = true; O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); O.Clock.Paused = true; O.Snow.SetWeatherNow(GE.Survival.Snow.WeatherKind.Calm); Time.captureFramerate = 30;
            var cb = Object.FindAnyObjectByType<ColdBody>(); var stop = Object.FindAnyObjectByType<CrashWatchDeath>(); var w = T.Player; var mb = Object.FindAnyObjectByType<GE.Survival.Move.MoveBody>();
            Check22(cb && stop && w && mb && cb.WakeAt != null, "his body, the restart after a death and a wake place are there"); if (!cb || !stop || !w || !mb || cb.WakeAt == null) yield break;
            stop.enabled = false; Say("  FORCED: the restart after a death is off in this check; in the game it comes first");
            var home = cb.WakeAt().at; float homeH = T.Gen.Height(home.x, home.z); var high = Vector3.zero; int woke = 0; cb.Woke += () => woke++;
            for (int c = 0; c < 4; c++)
            {
                // where he dies: two plain directions, then the two spots whose made land ends highest over the wake place (off reads the wake height off that edge: he would fall)
                var far = home + Quaternion.Euler(0f, 90f * c + 135f, 0f) * Vector3.forward * (380f + 60f * c); float edge = WakeEdge(home, far) - homeH;
                if (c >= 2) for (int a = 0; a < 72; a++) for (float m = 380f; m <= 800f; m += 20f)
                { var q = home + Quaternion.Euler(0f, a * 5f, 0f) * Vector3.forward * m; if (!T.InsideEdge(q) || c == 3 && Flat(q - high).magnitude < 200f) continue; float e = WakeEdge(home, q) - homeH; if (e > edge) { edge = e; far = q; } }
                if (c == 2) high = far; float farH = T.Gen.Height(far.x, far.z);
                // set down the safe way: held until the window has come and the ground stands still
                w.enabled = false; w.Teleport(new Vector3(far.x, farH + 0.05f, far.z), 0f); for (int i = 0; i < 90; i++) { w.transform.position = new Vector3(far.x, farH + 0.05f, far.z); yield return null; }
                w.enabled = true; w.Place(far, 0f); cb.Health = 100f; cb.Warmth = 100f; cb.Hold = false; for (int i = 0; i < 30; i++) yield return null;
                bool away = !T.Ground.Contains(home.x, home.z); float apart = Flat(w.transform.position - home).magnitude;
                int d0 = cb.Deaths, f0 = mb.Falls, w0 = woke; cb.Kill("FORCED: killed by the gate"); var fell = w.transform.position; float t0 = Time.realtimeSinceStartup, last = t0, longest = 0f; void Frame() { float n = Time.realtimeSinceStartup; longest = Mathf.Max(longest, n - last); last = n; }
                while (cb.Deaths == d0 && Time.realtimeSinceStartup - t0 < 60f) { yield return null; Frame(); }
                bool thereAtWake = T.Ground.Contains(home.x, home.z); float first = w.transform.position.y, off = first - T.Gen.Height(w.transform.position.x, w.transform.position.z), most = 0f, lowest = 0f, drop = 0f; int falls = f0;
                for (int i = 0; i < 300; i++) // ten seconds after the waking
                {
                    yield return null; Frame(); var p = w.transform.position; if (T.Ground.Contains(p.x, p.z)) { float d = p.y - w.SupportHeight(p.x, p.z); most = Mathf.Max(most, d); lowest = Mathf.Min(lowest, d); }
                    if (mb.Falls != falls) { falls = mb.Falls; drop = Mathf.Max(drop, mb.LastDropM); }
                }
                float end = Flat(w.transform.position - home).magnitude; bool well = cb.Deaths == d0 + 1 && !cb.Dying && falls == f0 && most < 0.5f && lowest > -0.5f && end < 3f && woke == w0 + 1 && w.enabled;
                string line = $"case {c + 1}: he died {apart:0} m off, the ground there {farH - homeH:+0;-0} m against the wake place (the wake place outside the made land: {away}); the land was made as he woke: {thereAtWake}; put {off:+0.0;-0.0} m from the land's height; in 10 s most {most:0.0} m over it, {-lowest:0.0} m under it; falls {falls - f0} (longest {drop:0.0} m); health {cb.Health:0}; deaths {cb.Deaths - d0}; he stands {end:0.0} m from the wake place; the longest frame {longest:0.0} real s. The made land's edge nearest the wake place is {edge:+0;-0} m against it. {cb.WakeNote}";
                Check22(away, $"case {c + 1}: the wake place lies outside the land made round him when he dies");
                if (on) Check22(well && thereAtWake && cb.WakeNote.StartsWith("held") && !cb.WakeNote.Contains("GAVE UP"), line);
                else { Check22(cb.WakeNote == "", "off: no wait, put there at once as before"); Say("  TODAY " + line); }
                { float t = Time.realtimeSinceStartup; while (cb.Dying && Time.realtimeSinceStartup - t < 30f) yield return null; }
            }
            Time.captureFramerate = 0;
        }
    }
}
