using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // -cw55 : OFFICE-FIRST-TEN-1, an office test, not a gate (the Lead, 12-25). Scripted input events, NOT a hand play: nobody had the mouse.
    // The director's own start (the sleeper start line, seed from -cwSeed), windowed. Only keys and mouse moves a player has, through the
    // input system (GateInput, as the gates do): no teleport, no clock change, no held machines, no calls into game code that change it.
    // The bot reads where things are to steer (as the walk gate does); that is the one thing a player would get from his eyes instead.
    // Every still is the Game view as the player sees it, HUD included (ScreenCapture), into reports/office/first-ten-1/stills/.
    public static partial class CwProbe
    {
        static bool Cw55 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw55") >= 0 || Cw56 || Cw59;
        static string dir55, lastFile55 = ""; static int shots55; static readonly List<string> notDone55 = new List<string>(); static int logs55; static WoodPiece piece55; static string lastLog55 = "";
        static void Log55(string m, string st, LogType t) { if (m.StartsWith("CWPROBE")) return; logs55++; lastLog55 = (t == LogType.Log ? "" : t + ": ") + (m.Length > 160 ? m.Substring(0, 160) : m); }

        static string State55()
        {
            var pl = T ? T.Player : null; var cb = Object.FindAnyObjectByType<ColdBody>(); var inv = Object.FindAnyObjectByType<LoopInventory>();
            return $"at ({(pl ? pl.transform.position.x : 0):0.0}, {(pl ? pl.transform.position.z : 0):0.0}), {(O && O.Clock != null ? O.Clock.Face : "?")}, warmth {(cb ? cb.Warmth : -1):0}, health {(cb ? cb.Health : -1):0}, pack {(inv && inv.Inv != null ? inv.Inv.Total : -1)}, '{(W ? W.LastSay : "")}'";
        }
        // the Game view as it is drawn, HUD included, at the end of this frame
        static IEnumerator Snap55(string name, string note)
        {
            shots55++; string file = $"{shots55:00}_{name}.png", path = dir55 + file; if (File.Exists(path)) File.Delete(path); lastFile55 = file;
            ScreenCapture.CaptureScreenshot(path); float t = Time.realtimeSinceStartup;
            while (!File.Exists(path) && Time.realtimeSinceStartup - t < 3f) yield return null;
            Say($"  still {file}: {note} | {State55()}{(File.Exists(path) ? "" : " | NOT WRITTEN (no Game view?)")}");
            File.AppendAllText(dir55 + "stills.txt", $"{file}: {note} | {State55()}\n");
        }
        static void Release55() { foreach (var k in new[] { Key.W, Key.A, Key.S, Key.D, Key.LeftShift, Key.LeftAlt, Key.F }) GateInput.Hold(k, false); GateInput.Mouse(false); }
        static bool Has55(CrashWatchPatrol pat) => pat && pat.HasRifle;
        // walk by W and the mouse; a machine near and the rifle in hand: the rifle first
        static IEnumerator GoF55(Vector3 to, float within, float maxS, bool run = false, System.Func<bool> watch = null)
        {
            float t0 = Time.time;
            while (!Dead30 && Time.time - t0 < maxS)
            {
                yield return Go30(to, within, maxS - (Time.time - t0), run, false, () => { if (watch != null && watch()) return true; Nearest30(T.Player.transform.position, out float bd); return Has55(CrashWatchPatrol.I) && bd < 9f; });
                if (go30Ok || Dead30) yield break;
                if (go30Why == "stopped") { Nearest30(T.Player.transform.position, out float bd); if (Has55(CrashWatchPatrol.I) && bd < 9f) { Say("  a machine within 9 m: the rifle (left mouse)"); yield return Fight30(14f, 25f); } continue; }
                yield break;
            }
        }
        // the way a standing body can walk (the game's own way search, read only), point by point with W and the mouse
        static bool runWay55;   // cw56: run (Shift) on the long walk to the trees
        static IEnumerator Way55(Vector3 to, float within, float maxS, System.Func<bool> watch = null)
        {
            var r = CrashWatchRig.I; var pl = T.Player.transform; float t0 = Time.time;
            var way = r.WayOnFoot(pl.position, to);
            if (way == null && Flat(pl.position - r.PileAt).magnitude > 2f) { Say("  no way on foot from here: to the wood pile first (outside)"); yield return GoF55(r.PileAt, 1.0f, maxS * 0.6f, runWay55, watch); if (Dead30) yield break; way = r.WayOnFoot(pl.position, to); }
            if (way == null) { Say("  no way on foot: straight"); yield return GoF55(to, within, Mathf.Max(5f, maxS - (Time.time - t0)), runWay55, watch); yield break; }
            float len = 0f; for (int k = 1; k < way.Count; k++) len += Flat(way[k] - way[k - 1]).magnitude; Say($"  the way on foot: {way.Count} points, {len:0.0} m");
            for (int k = 1; k < way.Count && !Dead30; k++)
            {
                bool last = k == way.Count - 1; if (!last && Flat(way[k] - pl.position).magnitude < 1.0f) continue;
                yield return GoF55(last ? to : way[k], last ? within : 0.5f, Mathf.Max(5f, maxS - (Time.time - t0)), runWay55, watch); if (!go30Ok) yield break;
            }
        }
        static IEnumerator Settle55(float maxS)
        {
            float t = Time.time; yield return null;
            while (Time.time - t < maxS && (T == null || T.Player == null || CrashWatchRig.I == null || !CrashWatchRig.I.CrashLaid || WorldPlayer.I == null || !WorldPlayer.I.Rig || CrashWatchPatrol.I == null || Object.FindAnyObjectByType<ColdBody>() == null)) yield return null;
            cb30 = Object.FindAnyObjectByType<ColdBody>(); deaths30 = cb30 ? cb30.Deaths : 0;
        }
        // after a death: the death screen, the restart by itself, and when he can see and walk (real s from the death)
        // run 2 (12-25, the Lead): from the death (or the key) to the first picture: a still every 2 s, a screen sample every 0.5 s (how much
        // is black), the first picture = the moment the game says the black went ("the black screen stayed"), W pressed AT that picture and held
        static int blackN57 = -1; static float blackAt57 = -1f; static string blackLine57 = "", notReady57 = "";
        static void Black57(string m, string st, LogType t) { if (m.StartsWith("CW restart") && m.Contains("the black screen stayed")) { blackN57 = CrashWatchRestart.Count; blackAt57 = Time.realtimeSinceStartup; blackLine57 = m.Length > 260 ? m.Substring(0, 260) : m; } if (m.Contains("NOT ready")) notReady57 += (m.Length > 200 ? m.Substring(0, 200) : m) + " | "; }
        static float Lum57(string f) { try { var tx = new Texture2D(2, 2); if (!tx.LoadImage(File.ReadAllBytes(f))) return -1f; var px = tx.GetPixels32(); double sum = 0; int n = 0; for (int i = 0; i < px.Length; i += 97) { sum += (0.2126 * px[i].r + 0.7152 * px[i].g + 0.0722 * px[i].b) / 255.0; n++; } Object.DestroyImmediate(tx); return n > 0 ? (float)(sum / n) : -1f; } catch { return -1f; } }
        static IEnumerator Back55(string tag, float tD, int n0, Object tr0)
        {
            Application.logMessageReceived -= Black57; Application.logMessageReceived += Black57; bool late = blackN57 > n0; if (late) Say($"  {tag}: the death was seen only after the restart was done (the timeline below starts late)"); else { blackAt57 = -1f; blackLine57 = ""; notReady57 = ""; }
            var bdir = dir55 + "black/"; Directory.CreateDirectory(bdir); var samp = new List<(float t, string f)>(); int i = 0; float nextS = 0f, nextStill = 0f, cAt = -1f;
            while (Time.realtimeSinceStartup - tD < 90f)
            {
                float el = Time.realtimeSinceStartup - tD;
                if (cAt < 0f && CrashWatchRestart.Count != n0) cAt = el;
                if (blackAt57 > 0f && T != null && T != tr0 && T.Player != null && T.Camera != null) break;
                if (el >= nextStill) { nextStill += 2f; yield return Snap55($"{tag}_{el:00.0}s", $"{tag}: {el:0.0} real s after the {(tag.Contains("alt") ? "key" : "death")}; the death line '{CrashWatchDeath.Line}'; restarts {CrashWatchRestart.Count - n0}; the top line '{(W ? W.LastSay : "")}'"); samp.Add((el, dir55 + lastFile55)); continue; }
                if (el >= nextS) { nextS += 0.5f; var f = bdir + $"{tag}_{i++:000}.png"; ScreenCapture.CaptureScreenshot(f); samp.Add((el, f)); }
                yield return null;
            }
            float see = Time.realtimeSinceStartup - tD; bool came = blackAt57 > 0f && T != null && T != tr0 && T.Player != null;
            Say($"  {tag}: the restart counter changed {(cAt >= 0f ? $"{cAt:0.0}" : "NEVER")} real s after the {(tag.Contains("alt") ? "key" : "death")}; the first picture {(came ? $"{see:0.0} real s after it" : "NOT within 90 s")}; the game: '{blackLine57}'");
            if (!came) yield break;
            // W on the first picture itself, held; the still of that picture in the same frames
            var p0 = T.Player.transform.position; GateInput.Hold(Key.W, true); float tw = Time.realtimeSinceStartup; float walk = -1f;
            shots55++; var ff = $"{shots55:00}_{tag}_first_picture.png"; ScreenCapture.CaptureScreenshot(dir55 + ff);
            var cb = Object.FindAnyObjectByType<ColdBody>(); var fr = Object.FindAnyObjectByType<WoodFireRig>(); var rr = CrashWatchRig.I;
            string firstNote = $"{tag}: the first picture, {see:0.0} real s after the {(tag.Contains("alt") ? "key" : "death")}, W pressed in this frame; {(rr ? Fire56(rr.HullFireAt, p0) : "no rig")}; felt {(cb ? cb.FeltNow : -99f):0.0}; the fire rig's top line '{(fr ? fr.SayNow : "no fire rig")}'";
            while (Time.realtimeSinceStartup - tw < 30f) { if (T == null || T.Player == null) break; if (Flat(T.Player.transform.position - p0).magnitude > 0.1f) { walk = Time.realtimeSinceStartup - tw; break; } yield return null; }
            GateInput.Hold(Key.W, false);
            Say($"  still {ff}: {firstNote} | {State55()}"); File.AppendAllText(dir55 + "stills.txt", $"{ff}: {firstNote} | {State55()}\n");
            Say($"  {tag}: W held from the first picture moves him 0.1 m {(walk >= 0f ? $"{walk:0.00} real s after the picture ({see + walk:0.0} s after the {(tag.Contains("alt") ? "key" : "death")})" : "NOT within 30 s")}");
            yield return Seconds(0.5f);
            // the screen through it: mean brightness of each sample (0 black .. 1 white)
            var lum = samp.Select(x => (x.t, l: Lum57(x.f))).ToList(); float blackS = 0f; var runs = new List<string>(); string cur = null; float from = 0f;
            for (int k = 0; k < lum.Count; k++)
            {
                string c = lum[k].l < 0f ? "?" : lum[k].l < 0.03f ? "black" : lum[k].l < 0.10f ? "dark" : "lit";
                float dt = (k + 1 < lum.Count ? lum[k + 1].t : see) - lum[k].t; if (c == "black") blackS += dt;
                if (c != cur) { if (cur != null) runs.Add($"{from:0.0}-{lum[k].t:0.0} s {cur}"); cur = c; from = lum[k].t; }
            }
            if (cur != null) runs.Add($"{from:0.0}-{see:0.0} s {cur}");
            Say($"  {tag}: the screen from the {(tag.Contains("alt") ? "key" : "death")} to the first picture ({see:0.0} s, {lum.Count} samples): black {blackS:0.0} s; {string.Join(", ", runs)}; brightness {string.Join(" ", lum.Select(x => $"{x.t:0.0}:{x.l:0.00}"))}");
            if (notReady57.Length > 0) Say($"  {tag}: the log said NOT ready: {notReady57}");
            yield return Settle55(60f);
        }
        // wait game seconds, but at most 4x in real seconds: if game time stands still, say so instead of hanging (the trial hung after K)
        static bool stood55;
        static IEnumerator Wait55(float s) { float t0 = Time.time, r0 = Time.realtimeSinceStartup; while (Time.time - t0 < s && Time.realtimeSinceStartup - r0 < s * 4f + 2f) yield return null; stood55 = Time.time - t0 < s * 0.5f; }
        static Vector3 NoseGap55(out string how)
        {
            var nose = GameObject.Find("HULL_Nose"); var berm = GameObject.Find("COL_BERM_Wedge_Nose_Open");
            var cn = nose ? nose.GetComponentInChildren<Collider>() : null; var cbm = berm ? berm.GetComponentInChildren<Collider>() : null;
            if (cn && cbm) { var a = cbm.ClosestPoint(cn.bounds.center); var b = cn.ClosestPoint(a); a = cbm.ClosestPoint(b); how = $"between HULL_Nose and COL_BERM_Wedge_Nose_Open, {Flat(a - b).magnitude:0.00} m apart there"; var m = (a + b) * 0.5f; m.y = CrashWatchRig.I.GroundY(m.x, m.z); return m; }
            how = $"NOT FOUND by name (HULL_Nose {(nose ? "found" : "missing")}, COL_BERM_Wedge_Nose_Open {(berm ? "found" : "missing")}): the place from the sweep page, (-23.2, -151.6)";
            return new Vector3(-23.2f, CrashWatchRig.I.GroundY(-23.2f, -151.6f), -151.6f);
        }

        static IEnumerator Run55()
        {
            Application.logMessageReceived += Log55; Application.logMessageReceived -= Black57; Application.logMessageReceived += Black57; blackN57 = -1; notDone55.Clear(); shots55 = 0; fails22 = 0; stuck30 = 0; walked30 = 0f;
            dir55 = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/office/first-ten-2/stills/")) ; Directory.CreateDirectory(dir55); File.WriteAllText(dir55 + "stills.txt", "");
            yield return Up6(); yield return Settle55(240f);
            { float t = Time.time; while ((CrashWatchSleepers.Made.Count == 0 || !CrashWatchRig.I.AxeLaid) && Time.time - t < 120f) yield return null; }
            var r = CrashWatchRig.I; if (r == null || T == null || cb30 == null) { Say("the world did not come up"); Done(2); yield break; }
            Say($"=== OFFICE-FIRST-TEN-1 seed {T.Seed}: scripted input events, NOT a hand play; the director's start line; nothing forced ===");
            Say($"  start: hour switch {CrashWatchRig.DayStartHour}, patrol held {CrashWatchPatrol.ProbeOff}, rifle forced in hand {CrashWatchPatrol.ProbeRifleInHand}, maze kept {CrashWatchRig.ProbeKeepMaze}");
            GateInput.Begin(); yield return Seconds(1.0f);
            int lives = 0; bool did3 = false, did4 = false, did5 = false, did7 = false, did6 = false;
            life:
            var pl = T.Player.transform; var cam = T.Camera; var pat = CrashWatchPatrol.I; var inv = Object.FindAnyObjectByType<LoopInventory>(); var craft = Object.FindAnyObjectByType<LoopCraft>(); var axe = Object.FindAnyObjectByType<WoodAxe>();
            r = CrashWatchRig.I; GateInput.Begin();
            if (lives > 0) { yield return GateInput.Click(); yield return Seconds(0.5f); Say($"  === life {lives + 1}: going on from the first step not done; {State55()} ==="); goto walk; }

            // ===== 1. the wake frame =====
            yield return Snap55("wake_frame", "1: the first frame I can take, before any key");
            yield return GateInput.Click(); yield return Seconds(0.5f);
            Say($"  1: he wakes {Flat(pl.position - r.SpawnAt).magnitude:0.0} m from the wake spot; {State55()}; the rifle lies {pat.RifleLies}, in his hands {pat.HasRifle}; sleepers {CrashWatchSleepers.Made.Count}; maze taken out {r.MazeRemoved}");

            // ===== 2. the walk to the hull =====
            walk:
            var hb = r.HullBodyAt; Say($"  2: his hull place is {Flat(hb - pl.position).magnitude:0.0} m from where he wakes; the hull fire {Flat(r.HullFireAt - hb).magnitude:0.0} m from it; the pile {Flat(r.PileAt - hb).magnitude:0.0} m");
            if (lives == 0) { yield return GateInput.LookAt(cam, hb + Vector3.up * 1.0f, 2f, 200); yield return Snap55("hull_from_wake", "2: turned toward his hull place from where he wakes"); }
            if (lives == 0)
            {   // the director sees the hull and walks at it: straight, until held twice
                int st0 = stuck30; float t0 = Time.time;
                yield return Go30(hb, 0.8f, 90f, false, false, () => stuck30 - st0 >= 2);
                Say($"  2: walked STRAIGHT at his hull place from the wake spot: {(go30Ok ? "there" : "NOT there: " + go30Why)} in {Time.time - t0:0} s, {Flat(hb - pl.position).magnitude:0.0} m off, at ({pl.position.x:0.0}, {pl.position.z:0.0}), held {stuck30 - st0} times");
                if (!go30Ok && !Dead30)
                {
                    Release55(); yield return GateInput.LookAt(cam, hb + Vector3.up * 1.0f, 2f, 200); yield return Seconds(0.3f);
                    yield return Snap55("straight_walk_held", $"2: where the straight walk is held, {Flat(hb - pl.position).magnitude:0.0} m from his place, looking at it");
                    var p0 = pl.position; GateInput.Hold(Key.S, true); yield return Seconds(1.5f); GateInput.Hold(Key.S, false); yield return Seconds(0.3f);
                    Say($"  2: S for 1.5 s: he moved {Flat(pl.position - p0).magnitude:0.00} m back, to ({pl.position.x:0.0}, {pl.position.z:0.0})");
                }
                if (Dead30) goto died;
            }
            { float d0 = Flat(hb - pl.position).magnitude, t0 = Time.time; int st0 = stuck30; bool half = lives > 0;
              if (!go30Ok || lives > 0) yield return Way55(hb, 0.8f, 180f, () => { if (!half && Flat(hb - pl.position).magnitude < d0 * 0.5f) { half = true; ScreenCapture.CaptureScreenshot(dir55 + $"{++shots55:00}_walk_to_hull_halfway.png"); Say($"  still {shots55:00}_walk_to_hull_halfway.png: 2: halfway to the hull | {State55()}"); File.AppendAllText(dir55 + "stills.txt", $"{shots55:00}_walk_to_hull_halfway.png: 2: halfway | {State55()}\n"); } return false; });
              Say($"  2: the walk to the hull place: {(go30Ok ? "there" : "NOT there: " + go30Why)} in {Time.time - t0:0} s, {Flat(hb - pl.position).magnitude:0.0} m off, stuck {stuck30 - st0} times"); }
            if (lives == 0) yield return Snap55("at_hull_place", "2: at his hull place (where he arrived)");
            if (Dead30) goto died;

            // ===== 3. the rifle at the hull place; can he reach the fire, the rifle and the bunk =====
            if (!did3) {
            if (pat.RifleLies)
            {
                var ra = pat.RifleAt; Say($"  3: the rifle lies {Flat(ra - hb).magnitude:0.0} m from his hull place, at ({ra.x:0.0}, {ra.y:0.0}, {ra.z:0.0})");
                for (int k = 0; k < 4 && !pat.HasRifle && !Dead30; k++)
                {
                    var by = ra + Quaternion.Euler(0f, k * 90f, 0f) * Flat(hb - ra).normalized * 0.8f;
                    yield return GoF55(by, 0.35f, 20f); yield return GateInput.LookAt(cam, ra + Vector3.up * 0.06f, 1.5f, 200); yield return Seconds(0.3f);
                    bool reach = pat.RifleInReach(); if (k == 0) yield return Snap55("rifle_aimed", $"3: aiming at the lying rifle from {Flat(pl.position - ra).magnitude:0.0} m; in reach {reach}");
                    yield return GateInput.Tap(Key.F); yield return Seconds(0.6f);
                    Say($"  3: try {k + 1}: {Flat(pl.position - ra).magnitude:0.0} m from it, in reach {reach}, F: has the rifle {pat.HasRifle}, magazines {(pat.Gun ? pat.Gun.RifleMags : -1)}; '{W.LastSay}'");
                    if (W.Hands.Count > 0) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.3f); }
                }
                yield return Snap55("rifle_after_F", $"3: after F on the rifle: in his hands {pat.HasRifle}");
            }
            else Say($"  3: the rifle does not lie anywhere (in his hands {pat.HasRifle})");
            foreach (var (what, at, within) in new[] { ("the hull fire", r.HullFireAt, 1.0f), ("his bunk (his hull place)", hb, 0.5f) })
            {
                if (Dead30) break; float t0 = Time.time; yield return Way55(at, within, 40f);
                yield return GateInput.LookAt(cam, at + Vector3.up * 0.2f, 2f, 200);
                Say($"  3: can he reach {what}: {(go30Ok ? "yes" : "NO: " + go30Why)}, {Flat(at - pl.position).magnitude:0.00} m off in {Time.time - t0:0} s");
                yield return Snap55(what.StartsWith("the hull") ? "reach_hull_fire" : "reach_bunk", $"3: walked to {what}: {(go30Ok ? "reached" : "not reached")}, {Flat(at - pl.position).magnitude:0.0} m off");
            }
            if (Dead30) goto died; did3 = true; }

            // ===== 4. the fire words =====
            if (!did4) { yield return GoF55(r.HullFireAt + Flat(hb - r.HullFireAt).normalized * 1.0f, 0.4f, 15f); yield return GateInput.LookAt(cam, r.HullFireAt, 1.5f, 200); yield return Seconds(1.0f);
              Say($"  4: at the hull fire, the crosshair on it: aimed '{(W.Aimed != null ? W.Aimed.Name : "nothing")}', the fire rig says '{W.LastSay}'");
              yield return Snap55("fire_words", "4: the crosshair on the hull fire: the words on screen"); if (!Dead30) did4 = true; }
            if (Dead30) goto died;

            // ===== 5. F on kindling, a stick, a thin tree, a felled piece =====
            if (!did5) {
            {   // the axe first (by the wake spot), as a player would
                for (int k = 0; k < 3 && !r.AxeTaken && !Dead30; k++)
                {
                    var by = r.AxeAt + Quaternion.Euler(0f, k * 120f, 0f) * Flat(pl.position - r.AxeAt).normalized * 1.0f;
                    yield return Way55(by, 0.4f, 90f); yield return GateInput.LookAt(cam, r.AxeAt + Vector3.up * 0.1f, 1.5f, 200); yield return Seconds(0.2f);
                    yield return GateInput.Tap(Key.F); yield return Seconds(0.5f);
                }
                Say($"  5: the axe: taken {r.AxeTaken}; '{W.LastSay}'");
                if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.3f); }
            }
            WoodPiece Near(string kind) => W.W.Pieces.Where(p => p != null && p.Kind == kind && Flat(p.Mid - hb).magnitude < 80f).OrderBy(p => Flat(p.Mid - pl.position).magnitude).FirstOrDefault();
            foreach (var kind in new[] { "twig", "stick" })
            {
                if (Dead30) break; var p = Near(kind); string word = kind == "twig" ? "kindling" : "stick";
                if (p == null) { Say($"  5: no {word} lies within 80 m of the hull"); notDone55.Add($"5 ({word}): none lies within 80 m of the hull"); continue; }
                Say($"  5: the nearest {word}: '{p.Name}' {p.Len:0.00} m, {Flat(p.Mid - pl.position).magnitude:0} m away"); int tot0 = inv.Inv.Total;
                var at = p.Mid + Flat(pl.position - p.Mid).normalized * 1.0f; yield return GoF55(at, 0.4f, 60f); yield return GateInput.LookAt(cam, p.Mid, 1.0f, 200); yield return Seconds(0.3f);
                yield return Snap55($"{word}_aimed", $"5: the crosshair on the {word} (aimed '{(W.Aimed != null ? W.Aimed.Name : "nothing")}')");
                yield return GateInput.Tap(Key.F); yield return Seconds(0.6f);
                Say($"  5: F on the {word}: the pack {tot0} to {inv.Inv.Total}; in hands {W.Hands.Count}, dragged {(W.Dragged != null ? W.Dragged.Name : "none")}; still lying {W.W.Pieces.Contains(p)}; '{W.LastSay}'");
                yield return Snap55($"{word}_after_F", $"5: after F on the {word}");
                if (W.Dragged != null) yield return GateInput.Tap(Key.F); else if (W.Hands.Count > 0) yield return GateInput.Tap(Key.Q); yield return Seconds(0.3f);
            }
            WoodAxe.Standing thin = axe ? axe.Trees.Where(t => t != null && !t.Falling && t.Go && Flat(t.At - hb).magnitude < 80f).OrderBy(t => t.ButtCm).ThenBy(t => Flat(t.At - pl.position).magnitude).FirstOrDefault() : null;
            if (thin != null && !Dead30)
            {
                var lr = Object.FindAnyObjectByType<LoopRig>(); int hf0 = lr ? lr.HandFelled : -1; int tot0 = inv.Inv.Total;
                Say($"  5: the thinnest standing tree near the hull: {thin.ButtCm:0} cm, {thin.H:0.0} m tall, {Flat(thin.At - pl.position).magnitude:0} m away");
                yield return GoF55(thin.At, 1.2f, 60f); yield return GateInput.LookAt(cam, thin.At + Vector3.up * 0.8f, 1.2f, 200); yield return Seconds(0.3f);
                yield return Snap55("thin_tree_aimed", "5: the crosshair on the thinnest standing tree");
                yield return GateInput.Tap(Key.F); yield return Seconds(0.8f);
                Say($"  5: F on the thin tree: still standing {axe.Trees.Contains(thin) && !thin.Falling}, felled by hand {hf0} to {(lr ? lr.HandFelled : -1)}, pack {tot0} to {inv.Inv.Total}, in hands {W.Hands.Count}, dragged {(W.Dragged != null ? W.Dragged.Name : "none")}; '{W.LastSay}'");
                yield return Snap55("thin_tree_after_F", "5: after F on the thin tree");
                if (W.Dragged != null) yield return GateInput.Tap(Key.F); else if (W.Hands.Count > 0) yield return GateInput.Tap(Key.Q); yield return Seconds(0.3f);
            }
            else if (thin == null) notDone55.Add("5 (thin tree): no standing tree within 80 m of the hull");
            // fell one tree with the axe for a felled piece
            WoodPiece piece = null; int axeSlot = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == "axe") axeSlot = i;
            WoodAxe.Standing tree = axe ? axe.Trees.Where(t => t != null && !t.Falling && t.Go && t != thin && Flat(t.At - hb).magnitude < 80f).OrderBy(t => Flat(t.At - pl.position).magnitude).FirstOrDefault() : null;
            if (tree != null && axeSlot >= 0 && !Dead30)
            {
                var before = new HashSet<WoodPiece>(W.W.Pieces); float tF = Time.time; int sw0 = axe.SwingsFell;
                while (!Dead30 && Time.time - tF < 180f && axe.Trees.Contains(tree) && !tree.Falling)
                {
                    yield return GoF55(tree.At, 1.7f, 90f); if (!go30Ok) break;
                    if (!craft.AxeInHand) { yield return GateInput.Tap(GateInput.Digit(axeSlot)); float t = Time.time; while (!craft.AxeInHand && Time.time - t < 2f) yield return null; }
                    var notch = tree.At + Vector3.up * 0.5f; yield return GateInput.LookAt(cam, notch, 1.2f, 200);
                    GateInput.Mouse(true); float tc = Time.time; int swHere = axe.SwingsFell;
                    while (!Dead30 && axe.Trees.Contains(tree) && !tree.Falling && Time.time - tc < 60f) { Aim30(cam, notch, 1.5f); if (Time.time - tc > 8f && axe.SwingsFell == swHere) break; yield return null; }
                    GateInput.Mouse(false); yield return Seconds(0.3f);
                    if (axe.SwingsFell == swHere) { Say($"  5: 8 s of the left mouse and no strike landed (axe in hand {craft.AxeInHand})"); break; }
                }
                { float t = Time.time; while (axe.Trees.Contains(tree) && tree.Falling && Time.time - t < 12f) yield return null; } yield return Seconds(0.8f);
                var fresh = W.W.Pieces.Where(p => !before.Contains(p)).ToList();
                Say($"  5: the axe on a tree {tree.ButtCm:0} cm thick: {axe.SwingsFell - sw0} strikes in {Time.time - tF:0} s, felled {!axe.Trees.Contains(tree)}; {fresh.Count} pieces ({string.Join(", ", fresh.GroupBy(p => p.Name).Select(x => x.Count() + " " + x.Key))})");
                if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.4f); }
                int Rank(WoodPiece p) => p.Kind == "log" ? 0 : p.Kind == "stick" ? 1 : p.Kind == "branch" ? 2 : 3;
                foreach (var p in fresh.OrderBy(Rank).ThenBy(p => Flat(p.Mid - pl.position).magnitude).Take(4))
                {
                    if (Dead30) break; yield return Take30(p);
                    if (k30First) { yield return Snap55("felled_piece_aimed", $"5: the felled piece '{p.Name}' {p.Len:0.0} m"); k30First = false; }
                    Say($"  5: F on the felled piece '{p.Name}' ({p.Kind}, {p.Len:0.0} m): taken {took30}; {take30Note}'{W.LastSay}'");
                    if (took30) { piece = p; break; }
                }
                yield return Snap55("felled_piece_after_F", $"5: after F on the felled piece: in hands {W.Hands.Count}, dragged {(W.Dragged != null ? W.Dragged.Name : "none")}");
            }
            else if (!Dead30) notDone55.Add($"5 (felled piece): {(tree == null ? "no tree to fell near the hull" : "the axe is not on the bar")}");
            if (Dead30) goto died; did5 = true; piece55 = piece; }

            // ===== 7. carrying wood past the nose and the bank to his place =====
            {
                var gap = NoseGap55(out string how); Say($"  7: the nose gap: ({gap.x:0.0}, {gap.z:0.0}), {how}");
                var piece = piece55; if (!did7 && piece != null && (W.Dragged == piece || W.Hands.Contains(piece)))
                {
                    float near = 1e9f; bool shot = false; int st0 = stuck30; float t0 = Time.time;
                    System.Func<bool> watch = () => { float d = Flat(pl.position - gap).magnitude; if (d < near) near = d; if (!shot && d < 1.5f) { shot = true; ScreenCapture.CaptureScreenshot(dir55 + $"{++shots55:00}_carry_at_nose_gap.png"); Say($"  still {shots55:00}_carry_at_nose_gap.png: 7: carrying, {d:0.0} m from the nose gap | {State55()}"); File.AppendAllText(dir55 + "stills.txt", $"{shots55:00}_carry_at_nose_gap.png: 7: carrying at the nose gap | {State55()}\n"); } return false; };
                    yield return GoF55(r.PileAt, 1.5f, 120f, false, watch); Say($"  7: with the wood to the pile: {(go30Ok ? "there" : "NOT there: " + go30Why)}");
                    yield return Way55(hb, 0.8f, 150f, watch);
                    bool still = W.Dragged == piece || W.Hands.Contains(piece);
                    Say($"  7: with the wood from the pile to his place: {(go30Ok ? "there" : "NOT there: " + go30Why)} in {Time.time - t0:0} s, stuck {stuck30 - st0} times, {Flat(hb - pl.position).magnitude:0.0} m off; the wood still his {still}; nearest to the nose gap {near:0.0} m; at ({pl.position.x:0.0}, {pl.position.z:0.0})");
                    yield return Snap55("carry_end", $"7: where the carry ended ({(go30Ok ? "at his place" : "held")})");
                    if (W.Dragged != null) yield return GateInput.Tap(Key.F); else if (W.Hands.Count > 0) yield return GateInput.Tap(Key.Q); yield return Seconds(0.4f);
                }
                else if (!did7) notDone55.Add("7 (carry): no felled piece in his hands");
                if (!Dead30 && !did7)
                {   // the gap from his eyes
                    var side = gap + Flat(r.PileAt - gap).normalized * 2.0f; yield return GoF55(side, 0.5f, 60f); yield return GateInput.LookAt(cam, gap + Vector3.up * 0.9f, 1.5f, 200); yield return Seconds(0.4f);
                    yield return Snap55("nose_gap_from_his_eyes", $"7: the nose gap from his eyes, from the pile side, {Flat(pl.position - gap).magnitude:0.0} m off");
                }
            }
            if (Dead30) goto died; did7 = true;

            // ===== 6. footprints, a trail over three passes =====
            if (!did6) {
                yield return Way55(r.SpawnAt, 1.0f, 120f); var a = pl.position; var dir = Flat(r.SpawnAt - r.HullMid).normalized; var b = a + dir * 12f; b.y = r.GroundY(b.x, b.z);
                var sp = Object.FindAnyObjectByType<SnowPrints>();
                string Depth() { if (!sp) return "no SnowPrints"; var ds = new List<float>(); for (int i = 1; i < 12; i++) { var q = Vector3.Lerp(a, b, i / 12f); ds.Add(sp.PressDepth(q.x, q.z)); } return $"pressed points {sp.PressedPoints}; depth along the line mean {ds.Average() * 100f:0.0} cm, max {ds.Max() * 100f:0.0} cm, trodden {ds.Count(x => x > 0.005f)} of {ds.Count}"; }
                Say($"  6: a line of 12 m from the wake spot, away from the hull: before {Depth()}");
                for (int pass = 1; pass <= 3 && !Dead30; pass++)
                {
                    yield return GoF55(pass % 2 == 1 ? b : a, 0.5f, 40f); Say($"  6: pass {pass} {(go30Ok ? "done" : "NOT done: " + go30Why)}: {Depth()}");
                    if (pass == 1 || pass == 3) { var mid = Vector3.Lerp(a, b, 0.5f); yield return GateInput.LookAt(cam, mid, 1.5f, 200); yield return Seconds(0.4f); yield return Snap55($"trail_after_pass_{pass}", $"6: the trail after pass {pass}, from its end"); }
                }
            }

            if (Dead30) goto died; did6 = true; goto death;

            // a death before the end: its screen, the restart by itself, then the next life goes on from the first step not done
            died:
            Release55();
            if (lives < 3)
            {
                int n0 = CrashWatchRestart.Count; float tD = Time.realtimeSinceStartup; var tr0 = T;
                yield return Seconds(0.5f); yield return Snap55($"death_{lives + 1}", $"he died (life {lives + 1}): '{CrashWatchDeath.Line}'");
                yield return Back55($"restart_{lives + 1}", tD, n0, tr0); lives++; goto life;
            }
            notDone55.Add("he died 4 times: the steps not done by then were not done");

            // ===== 8. death, the restart by itself, its first frame; then Alt+R once; the maze =====
            death:
            Release55();
            if (!Dead30)
            {
                Say($"  8: he stands where he is and no key is pressed until he dies (at most 15 min): {State55()}");
                float t = Time.time, said = Time.time; while (!Dead30 && Time.time - t < 900f) { if (Time.time - said > 60f) { said = Time.time; Nearest30(pl.position, out float bd); Say($"  8: {Time.time - t:0} s: {State55()}; nearest machine {bd:0} m"); } yield return null; }
            }
            if (!Dead30) { notDone55.Add("8: he did not die in 15 min of standing"); }
            else
            {
                int n0 = CrashWatchRestart.Count; float tD = Time.realtimeSinceStartup; var tr0 = T;
                yield return Seconds(0.5f); yield return Snap55("death_line", $"8: he died: '{CrashWatchDeath.Line}'");
                yield return Back55("8_restart_by_itself", tD, n0, tr0); yield return Seconds(10f);
                yield return GateInput.Click(); yield return Seconds(0.5f);
                Say($"  8: 10 s in: the maze taken out {CrashWatchRig.I.MazeRemoved}; {State55()}");
                yield return Snap55("maze_after_restart", $"8: 10 s after the restart by itself: are the old maze boulders back (taken out {CrashWatchRig.I.MazeRemoved})");
                int n1 = CrashWatchRestart.Count; var tr1 = T; float tA = Time.realtimeSinceStartup;
                GateInput.Hold(Key.LeftAlt, true); yield return null; yield return GateInput.Tap(Key.R); GateInput.Hold(Key.LeftAlt, false);
                yield return Back55("8_alt_r", tA, n1, tr1); yield return Seconds(10f); yield return GateInput.Click(); yield return Seconds(0.5f);
                Say($"  8: 10 s after Alt+R: the maze taken out {CrashWatchRig.I.MazeRemoved}; {State55()}");
                yield return Snap55("maze_after_alt_r", $"8: 10 s after Alt+R: are the old maze boulders back (taken out {CrashWatchRig.I.MazeRemoved})");
            }

            // ===== 9. F12 off; do test keys other than Alt+R, Alt+F5, Alt+F9 do anything =====
            {
                yield return Settle55(30f); pl = T.Player.transform; inv = Object.FindAnyObjectByType<LoopInventory>();
                Say($"  9: the test words shown {OldHud.Tests} (F12)");
                if (OldHud.Tests) { yield return GateInput.Tap(Key.F12); yield return Seconds(0.5f); Say($"  9: F12 tapped: the test words shown {OldHud.Tests}"); }
                yield return Snap55("f12_off", $"9: F12 off: the test words shown {OldHud.Tests}");
                string Sig() { var c = Object.FindAnyObjectByType<ColdBody>(); return $"tests {OldHud.Tests}|scale {Time.timeScale:0.00}|cursor {Cursor.lockState}|at {pl.position.x:0.0},{pl.position.z:0.0}|pack {(inv && inv.Inv != null ? inv.Inv.Total : -1)}|restarts {CrashWatchRestart.Count}|health {(c ? c.Health : -1):0}"; }
                var fk = new[] { Key.F1, Key.F2, Key.F3, Key.F4, Key.F5, Key.F6, Key.F7, Key.F8, Key.F9, Key.F10, Key.F11 };
                var letters = new[] { Key.Backquote, Key.I, Key.H, Key.K, Key.L, Key.P, Key.O, Key.N, Key.M, Key.B, Key.J, Key.U, Key.Y, Key.T, Key.Z, Key.X, Key.E, Key.Home, Key.End, Key.Insert, Key.Delete, Key.PageUp, Key.PageDown };
                var list = new List<(Key k, bool alt)>(); foreach (var k in fk) list.Add((k, false)); foreach (var k in letters) list.Add((k, false));
                foreach (var k in fk) if (k != Key.F4) list.Add((k, true)); foreach (var k in letters) list.Add((k, true));
                for (int d = 0; d < 10; d++) list.Add((GateInput.Digit(d), true));
                int changed = 0;
                foreach (var (k, alt) in list)
                {
                    if (T == null || T.Player == null) { yield return Settle55(30f); pl = T.Player.transform; inv = Object.FindAnyObjectByType<LoopInventory>(); }
                    string name = (alt ? "Alt+" : "") + k; string s0 = Sig(); int l0 = logs55;
                    if (alt) { GateInput.Hold(Key.LeftAlt, true); yield return null; } yield return GateInput.Tap(k); if (alt) GateInput.Hold(Key.LeftAlt, false); yield return Wait55(1.0f);
                    if (stood55) { Say($"  9: after {name} game time STOOD STILL (Time.time {Time.time:0.0}, time scale {Time.timeScale:0.00}, editor paused {UnityEditor.EditorApplication.isPaused})"); yield return Snap55($"key_{name.Replace("+", "_")}_time_stood", $"9: game time stood still after {name}"); if (UnityEditor.EditorApplication.isPaused) { notDone55.Add($"9: the editor was paused after {name}; the keys after it not tried"); break; } }
                    string s1 = Sig(); bool logged = logs55 != l0;
                    if (s1 != s0 || logged)
                    {
                        changed++; Say($"  9: {name} DID something: {(s1 != s0 ? $"[{s0}] to [{s1}]" : "")}{(logged ? $" log: '{lastLog55}'" : "")}");
                        yield return Snap55($"key_{name.Replace("+", "_")}", $"9: after {name}");
                        if (alt) { GateInput.Hold(Key.LeftAlt, true); yield return null; } yield return GateInput.Tap(k); if (alt) GateInput.Hold(Key.LeftAlt, false); yield return Wait55(1.0f);
                        Say($"  9: {name} pressed again: [{Sig()}]");
                    }
                }
                Say($"  9: {list.Count} keys tried with the test words off; {changed} did something (above); every other one changed nothing I measure (the test words, time scale, cursor, where he stands, the pack, restarts, health, a log line)");
            }
            Release55(); GateInput.End(); Application.logMessageReceived -= Log55;
            foreach (var n in notDone55) Say($"  NOT DONE: {n}");
            Say($"RESULT cw55 seed {(T ? T.Seed : seed)}: done; {shots55} stills; stuck {stuck30} times; {notDone55.Count} parts not done");
            Done(0);
        }
        static bool k30First = true;
    }
}
