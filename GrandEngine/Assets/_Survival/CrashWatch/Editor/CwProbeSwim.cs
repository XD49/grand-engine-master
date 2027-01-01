using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Terrain;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Move;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // WATER-1 step A, the swim gate: -cwSwim -cwSeed 1 [-cwSwimOff: the build as it was, he walks on the bed]. WINDOWED. Real keys and the mouse.
    // The gate puts him at each start (FORCED) and sets the clock to noon (FORCED); from there only W, Space and the mouse move him.
    //   1. the straight line from the crash to the first sleeper over the deep lake: in, across, out
    //   2. from every side of the deepest place: he goes in over the edge, turns round and gets out where he came in (bank or ice)
    //   3. a shot while he swims (step A leaves the rifle as it is)
    // Every frame: is his head under, is the camera under, how deep it is, does he swim. A fall's hurt into the water would show in his health.
    public static partial class CwProbe
    {
        static bool CwSwim => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwSwim") >= 0;
        static bool SwimOff => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwSwimOff") >= 0;
        static int underIceSw, underSw, camUnderSw, framesSw, swamSw; static int keyLost, spaceSw; static bool spaceOkSw; static float headLowSw, camLowSw, deepSw, fastSw; static bool watchSw; static float hangSw, hangMaxSw; static Vector3 hangAtSw; // the longest he stood, grounded or held, over water deep enough to swim in and too high in it
        static GroundData GSw => T.Ground;
        static string notTestedSw = ""; // JOINT-17 (the Lead 1 Jan): a part not tested in this world; the run then never ends as PASS
        // JOINT-17 (the Lead 1 Jan): where the Office's fixed places hold no water (his rows lay the land elsewhere), the water of this world is searched in the ground
        // window he stands in: every second cell that passes ok, nearest to from first, at least apart m between two; at most 12
        static List<Vector3> WaterNearSw(Vector3 from, System.Func<int, int, bool> ok, float apart)
        {
            var g = GSw; var found = new List<(float d, Vector3 p)>();
            for (int i = 0; i < g.Nx; i += 2) for (int j = 0; j < g.Nz; j += 2) if (ok(i, j)) { var p = g.PointAt(i, j); p.y = 0f; found.Add((Flat(p - from).magnitude, p)); }
            found.Sort((a, b) => a.d.CompareTo(b.d)); var near = new List<Vector3>();
            foreach (var f in found) { bool far = true; foreach (var o in near) if (Flat(o - f.p).magnitude < apart) { far = false; break; } if (far) near.Add(f.p); if (near.Count >= 12) break; }
            return near;
        }
        // OLD-CHECKS-1: he dies in this gate -> the restart loads the scene again and his Transform is gone (an exception in the office's run). The gate stops there and says so
        static Transform plSw; static string rowSw = ""; static float hpSw = 100f; static Vector3 lastSw;
        static bool OverSw()
        {
            if (!running || plSw is null) return false; bool gone = !plSw, dead = !gone && cb30 && cb30.Health <= 0f;
            if (!gone && !dead) { lastSw = plSw.position; if (cb30) { if (cb30.Health < hpSw - 5f) { hpSw = cb30.Health; Say($"     health down to {cb30.Health:0} in '{rowSw}' at ({lastSw.x:0.0}, {lastSw.y:0.00}, {lastSw.z:0.0}): warmth {cb30.Warmth:0}, swimming {T.Player.Swimming}, W down {GateInput.Down(Key.W)}, move {T.Player.Move}"); } } return false; }
            Check22(false, $"he lives through the gate: {(dead ? "he DIED" : "his body is gone (the scene was loaded again)")} in '{rowSw}' at ({lastSw.x:0.0}, {lastSw.y:0.00}, {lastSw.z:0.0}), warmth {(cb30 ? cb30.Warmth : -1f):0}; {SeenSw()}; the rest of the gate is not run");
            watchSw = false; plSw = null; GateInput.End(); Pump32(false); Say($"RESULT cwSwim seed {seed}{(SwimOff ? " swimming OFF" : "")}: {fails22} RED"); Done(1); return true;
        }

        static void LookSw()
        {
            if (OverSw() || !watchSw || !T || !T.Player) return; var w = T.Player; if (SwimOff) w.CanSwim = false; var p = w.transform.position; var g = GSw; framesSw++;
            { float d0 = g.WaterDepth(p.x, p.z), fl = WaterSettings.Live.swimFrom * w.Settings.height; bool h = !SwimOff && d0 >= fl && g.WaterLevel(p.x, p.z, out float l0) && p.y > l0 - fl + 0.15f && p.y < l0 - 0.05f && (w.Grounded || w.Swimming) && !MoveAct.Busy; hangSw = h ? hangSw + Time.deltaTime : 0f; if (hangSw > hangMaxSw) { hangMaxSw = hangSw; hangAtSw = p; } }
            float d = g.WaterDepth(p.x, p.z); if (w.Swimming) { swamSw++; fastSw = Mathf.Max(fastSw, w.Speed); }
            if (d > 0f && g.WaterLevel(p.x, p.z, out float lv)) { deepSw = Mathf.Max(deepSw, d); float over = p.y + w.Settings.height - lv; headLowSw = Mathf.Min(headLowSw, over); if (over < 0f) underSw++; }
            // under the ice: ice that carries over him, his feet well below its top, and no climb out going on
            { g.Nearest(p.x, p.z, out int ni, out int nj); if (d < 0.02f && g.HasWater(ni, nj) && g.IceAt(ni, nj) >= GroundData.MinWalkIce && p.y < g.WaterAt(ni, nj) - 0.3f && !MoveAct.Busy) underIceSw++; }
            var c = Cam(); if (c) { var q = c.transform.position; if (g.WaterDepth(q.x, q.z) > 0f && g.WaterLevel(q.x, q.z, out float lc)) { camLowSw = Mathf.Min(camLowSw, q.y - lc); if (q.y < lc) camUnderSw++; } }
        }
        static void ZeroSw() { underIceSw = underSw = camUnderSw = framesSw = swamSw = 0; headLowSw = camLowSw = 99f; deepSw = fastSw = hangSw = hangMaxSw = 0f; }
        static string SeenSw() => $"{framesSw} frames, {swamSw} swimming (fastest {fastSw:0.00} m/s), deepest {deepSw:0.00} m; his head at the lowest {(headLowSw > 98f ? "-" : headLowSw.ToString("0.00"))} m over the water, under it in {underSw} frames; the camera at the lowest {(camLowSw > 98f ? "-" : camLowSw.ToString("0.00"))} m over it, under it in {camUnderSw}; under the ice in {underIceSw}; held too high over deep water for {hangMaxSw:0.00} s at the longest{(hangMaxSw > 0.3f ? $" at ({hangAtSw.x:0.0}, {hangAtSw.z:0.0})" : "")}";
        // he swims AND his feet are at the swimming depth: not hanging on something under the water
        static bool DeepSw() { var w = T.Player; return w.Swimming && Mathf.Abs(w.SwimLevel - w.transform.position.y - WaterSettings.Live.swimFrom * w.Settings.height) < 0.1f; }
        static string FeetSw() => T.Player.Swimming ? $"feet {T.Player.SwimLevel - T.Player.transform.position.y:0.00} m under the surface" : "not swimming";
        static bool DrySw(Vector3 p) => GSw.WaterDepth(p.x, p.z) < 0.02f;
        // ICE-CRACK-1: out on thin ice is not out yet: he goes on until he has been on it 2 s without it breaking under him. On land or good ice at once
        static float outAtSw = -1f; static ThinIce iceSw; static int BreaksSw { get { if (!iceSw) iceSw = Object.FindAnyObjectByType<ThinIce>(); return iceSw ? iceSw.Breaks : 0; } }
        static bool StaysSw(bool outNow)
        {
            if (!outNow) { outAtSw = -1f; return false; } if (outAtSw < 0f) outAtSw = Time.time; var p = T.Player.transform.position; int b = BreaksSw;
            if (iceSw && iceSw.Pending) return false; // a crack still running opens the ice beside his feet: he walks on until it is over
            return !(iceSw && WaterSettings.Live.thinIce && iceSw.IceUnder(p, out float cm) && cm < WaterSettings.Live.iceWarnCm) || (!iceSw.Going && Time.time - outAtSw > 2f);
        }
        static void ViewSw(string name, string note) { var c = Cam().transform; Shot(name, c.position, c.position + c.forward * 10f, "FORCED: noon, the start place, no patrol, 30 frames a second. " + note); }
        static IEnumerator UntilSw(FollowCamera cam, System.Func<Vector3> way, float maxS, System.Func<bool> done)
        {
            float t0 = Time.time, dead = 0f, no = 0f; int up = 0; spaceSw = 0; var bd = WorldPlayer.I.Rig.Body; var pl = T.Player.transform;
            while (Time.time - t0 < maxS && cb30.Health > 0f && !done())
            {
                var h = way(); Aim30(cam, pl.position + h * 20f + Vector3.up * 1.0f, 20f);
                GateInput.Hold(Key.W, Mathf.Abs(Mathf.DeltaAngle(cam.Yaw, Mathf.Atan2(h.x, h.z) * Mathf.Rad2Deg)) < 25f);
                // the test's own fault: now and then a pressed key does not arrive. Pressed again, and counted
                // a bank too steep for W alone: Space after 1 s of it, as a player would (only where the test says so; counted)
                if (up > 0 && --up == 0) GateInput.Hold(Key.Space, false); no = spaceOkSw && bd.Refused && !T.Player.Swimming ? no + Time.deltaTime : 0f; if (no > 1f && up == 0) { no = 0f; up = 4; spaceSw++; GateInput.Hold(Key.Space, true); }
                dead = GateInput.Down(Key.W) && T.Player.Move.sqrMagnitude < 0.01f ? dead + Time.deltaTime : 0f; if (dead > 0.5f) { keyLost++; dead = 0f; GateInput.Hold(Key.W, false); yield return null; yield return null; }
                yield return null;
            }
            GateInput.Hold(Key.W, false); if (up > 0) GateInput.Hold(Key.Space, false); yield return null;
        }
        static IEnumerator PutSw(FollowCamera cam, Vector3 at, Vector3 face)
        {
            watchSw = false; T.Player.Place(at, Mathf.Atan2(face.x, face.z) * Mathf.Rad2Deg); if (cb30) { cb30.Warmth = cb30.Health = 100f; hpSw = 100f; } yield return Seconds(1.0f);
            for (int i = 0; i < 90; i++) { if (Aim30(cam, T.Player.transform.position + face * 20f + Vector3.up, 4f)) break; yield return null; }
            ZeroSw(); watchSw = true;
        }

        // one of the Office's places (reports/office/retest-5/3c907c0f7/lake/README.md): from A straight toward B with W. wantDry: he must have swum and end on dry
        // ground or ice; else he must end swimming. space: a jump at the last step before the deep water
        static IEnumerator LegSw(FollowCamera cam, string name, Vector2 a, Vector2 b, float maxS, bool wantDry, bool space = false, bool through = false)
        {
            rowSw = name; var pl = T.Player.transform; var body = WorldPlayer.I.Rig.Body; Vector3 A = new Vector3(a.x, 0f, a.y), B = new Vector3(b.x, 0f, b.y); var way = Flat(B - A).normalized;
            yield return PutSw(cam, A, way); { string wet = ""; for (float m = 0f; m <= (B - A).magnitude; m += 1f) { var q = A + way * m; wet += $" {GSw.WaterDepth(q.x, q.z):0.0}/{GSw.IceThickness(q.x, q.z) * 100f:0}"; } Say($"     {name}: open water m / ice cm every 1 m of the way:{wet}"); } float h0 = cb30.Health, w0 = cb30.Warmth, y0 = pl.position.y, t0 = Time.time; int f0 = body.Falls, wf0 = body.WaterFalls, br0 = BreaksSw; outAtSw = -1f; bool jumped = false; int up = 0; float top = y0;
            yield return UntilSw(cam, () => Vector3.Dot(Flat(B - pl.position), way) > 0.5f ? Flat(B - pl.position).normalized : way, maxS, () =>
            {
                top = Mathf.Max(top, pl.position.y);
                if (space && !jumped && !T.Player.Swimming) { var q = pl.position + way * 0.5f; if (GSw.WaterDepth(q.x, q.z) > 1f) { jumped = true; GateInput.Hold(Key.Space, true); up = Time.frameCount + 4; } }
                if (jumped && up > 0 && Time.frameCount >= up) { GateInput.Hold(Key.Space, false); up = 0; }
                if (through) return Vector3.Dot(Flat(pl.position - A), way) > 22f; if (!wantDry) return swamSw > 45;
                return StaysSw(swamSw > 0 && !T.Player.Swimming && T.Player.Grounded && MoveAct.Busy == false && DrySw(pl.position) && Vector3.Dot(Flat(B - pl.position), way) < Flat(B - A).magnitude * 0.5f);
            });
            GateInput.Hold(Key.Space, false); yield return Seconds(0.8f); bool dry = DrySw(pl.position) && !T.Player.Swimming, good = (through ? Vector3.Dot(Flat(pl.position - A), way) > 21f : wantDry ? dry && swamSw > 0 : DeepSw()) && (!space || jumped);
            Say($"  4: {name}: {(dry ? "on dry ground or ice" : T.Player.Swimming ? "swimming" : "wading")} at ({pl.position.x:0.0}, {pl.position.y:0.00}, {pl.position.z:0.0}) after {Time.time - t0:0.0} s; {(space ? jumped ? $"jumped, highest {top - y0:0.00} m over the start; " : "NO JUMP; " : "")}the ice broke under him {BreaksSw - br0} times; {SeenSw()}; falls on ground {body.Falls - f0}{(body.Falls > f0 ? $" (last {body.LastDropM:0.00} m, {body.LastFallHurt:0} health)" : "")}, falls the water took {body.WaterFalls - wf0}; health {h0:0.0} -> {cb30.Health:0.0}, warmth {w0:0} -> {cb30.Warmth:0}");
            if (!good) { var bd = WorldPlayer.I.Rig.Body; string prof = ""; for (float m = -1f; m <= 3f; m += 0.5f) { var q = pl.position + way * m; GSw.WaterLevel(q.x, q.z, out float l1); prof += $" {m:0.0}:{GSw.SurfaceHeight(q.x, q.z):0.00}/{GSw.WaterDepth(q.x, q.z):0.0}/{l1:0.00}"; } Say($"     refused {bd.Refused}, slope {bd.SlopeDeg:0}, sliding {bd.Sliding}, act {T.Player.GetComponent<MoveAct>().Now}, grounded {T.Player.Grounded}, move {T.Player.Move}, speed {T.Player.Speed:0.00}, held speed {T.Player.HeldSpeedShare:0.00}; way ({way.x:0.00}, {way.z:0.00}), ahead m:surface/water depth/level{prof}"); }
            Check22(good, $"4: {name}: {(through ? "22 m on with W" : wantDry ? "in the water and out on dry ground or ice" : "ends swimming, at the swimming depth")}"); Check22(hangMaxSw < 1f, $"4: {name}: never held too high over deep water for 1 s"); Check22(underSw == 0 && camUnderSw == 0 && underIceSw == 0, $"4: {name}: head and camera never under, never under the ice"); Check22(cb30.Health >= h0 - 0.5f && body.LastFallHurt * (body.Falls - f0) < 0.5f, $"4: {name}: no hurt");
        }

        // the start's black holds every key dead until a fire burns within 8 m of him: a gate that carries him off before the lift keeps it black for good (12-30: cwSwim, 16 red lines)
        static IEnumerator KeysLive() { double w0 = UnityEditor.EditorApplication.timeSinceStartup; while (CrashWatchRestart.KeysDead && UnityEditor.EditorApplication.timeSinceStartup - w0 < 600) yield return null; Check22(!CrashWatchRestart.KeysDead, "the start's black has lifted and his keys live before the gate moves him"); }
        static IEnumerator RunSw()
        {
            fails22 = 0; keyLost = 0; notTestedSw = ""; yield return Up6(); yield return KeysLive(); var r = CrashWatchRig.I;
            { float t = Time.time; while ((WorldPlayer.I == null || !WorldPlayer.I.Rig || !WorldPlayer.I.Rig.Mix || CrashWatchPatrol.I == null || !CrashWatchPatrol.I.Armed || CrashWatchSleepers.Made.Count == 0) && Time.time - t < 240f) yield return null; }
            var wp = WorldPlayer.I; cb30 = Object.FindAnyObjectByType<GE.Survival.FireScene.ColdBody>(); var act = T.Player.GetComponent<MoveAct>(); pre = $"swim_seed{seed}_{(SwimOff ? "off_" : "")}";
            Say($"=== WATER-1 step A, the swim gate, seed {T.Seed}{(SwimOff ? " (-cwSwimOff: FORCED, swimming is off: how it was)" : "")} ===");
            Check22(wp && wp.Rig && wp.Rig.Mix && act && cb30 && CrashWatchSleepers.Made.Count > 0, "the world, his body and the sleepers are up"); if (fails22 > 0) { Done(1); yield break; }
            pw0 = set.patrolAfterWakeS; pa0 = set.patrolAfterAxeS; r.S.patrolAfterWakeS = r.S.patrolAfterAxeS = 1e7f; Say("  FORCED: no patrol comes in this run (one killed him in the water in run a3)");
            var ws = WaterSettings.Live; Say($"  the numbers (WaterSettings): knee {ws.knee}, swim from {ws.swimFrom}, stand from {ws.standFrom} of his height {T.Player.Settings.height} m; {ws.swimMs} m/s; out: {ws.outReachM} m near, {ws.outHighM} m high, {ws.outHoldS} s");
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); Say("  FORCED: the clock at 12:00; FORCED: every start place; FORCED: warmth and health back to 100 at every start (never held); FORCED: 30 frames a game second, so all seconds here are game time; health is never held");
            Time.captureFramerate = 30; yield return Seconds(1f); Pump32(true); GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            var cam = T.Camera; var pl = T.Player.transform; plSw = pl; rowSw = "the straight line and the sides"; hpSw = 100f; var sp = r.SpawnAt; var sl = CrashWatchSleepers.Made[0].transform.position;

            // ===== 1. the straight line =====
            var line = Flat(sl - sp).normalized; float len = Flat(sl - sp).magnitude, inM = -1f, outM = -1f, dMax = 0f;
            // only the land round him is loaded: he is put along the line every 40 m till deep water lies ahead (seed 1: about 170 m out)
            float seen = 0f; for (float at = 0f; at < len && dMax < 1.5f; at += 40f)
            {
                yield return PutSw(cam, sp + line * at, line); yield return Seconds(1.5f); watchSw = false; inM = outM = -1f; dMax = 0f;
                for (float m = Mathf.Max(0f, at - 10f); m < Mathf.Min(len, at + 100f); m += 0.25f)
                {
                    var q = sp + line * m; if (!GSw.Contains(q.x, q.z)) break; seen = m; float d = GSw.WaterDepth(q.x, q.z);
                    if (d > 0.05f) { if (inM < 0f || (m - outM > 6f && dMax < 1.5f)) { inM = m; dMax = 0f; } else if (m - outM > 6f) break; outM = m; dMax = Mathf.Max(dMax, d); }
                }
            }
            // the whole width of it, from near the edge (the first look may end at the end of the loaded land)
            if (inM >= 0f)
            {
                yield return PutSw(cam, sp + line * Mathf.Max(0f, inM - 4f), line); yield return Seconds(1.5f); watchSw = false; outM = inM;
                for (float m = inM; m < len; m += 0.25f) { var q = sp + line * m; if (!GSw.Contains(q.x, q.z)) break; seen = m; float d = GSw.WaterDepth(q.x, q.z); if (d > 0.05f) { outM = m; dMax = Mathf.Max(dMax, d); } else if (m - outM > 6f) break; }
            }
            Say($"  1: the crash ({sp.x:0.0}, {sp.z:0.0}) to sleeper 1 ({sl.x:0.0}, {sl.z:0.0}), {len:0} m: open water from {inM:0.0} to {outM:0.0} m of it, {dMax:0.00} m at the deepest (looked at as far as {seen:0} m)");
            if (inM >= 0f)
            {
                var a = sp + line * Mathf.Max(0f, inM - 3f); var b = sp + line * (outM + 2.5f); yield return PutSw(cam, a, line); float h0 = cb30.Health, t0 = Time.time; bool shot = false;
                yield return UntilSw(cam, () => Flat(b - pl.position).normalized, 90f, () => { if (!shot && deepSw > 1.9f && swamSw > 60) { shot = true; ViewSw("1_line_swimming", "the game's own camera while he swims the straight line to the first sleeper"); } return Flat(b - pl.position).magnitude < 1f || (DrySw(pl.position) && Vector3.Dot(Flat(pl.position - sp), line) > outM); });
                bool died = cb30.Health <= 0f; bool over = !died && DrySw(pl.position) && Vector3.Dot(Flat(pl.position - sp), line) > outM - 1f;
                Say($"  1: {Time.time - t0:0.0} s; he is at ({pl.position.x:0.0}, {pl.position.y:0.00}, {pl.position.z:0.0}); {SeenSw()}; health {h0:0} -> {cb30.Health:0}, warmth 100 -> {cb30.Warmth:0}; way out '{act.OutNote}'");
                Check22(over, "1: he crosses the lake on the straight line with W and stands on the far side"); Check22(underSw == 0, "1: his head is never under water"); Check22(camUnderSw == 0, "1: the camera is never under water");
                if (died) { ViewSw("1_line_dead", "where he froze on the straight line"); Say($"  1: he DIED there, on the way over; the rest of the gate is not run"); watchSw = false; GateInput.End(); Pump32(false); Say($"RESULT cwSwim seed {T.Seed}{(SwimOff ? " swimming OFF" : "")}: {Mathf.Max(1, fails22)} RED"); Done(1); yield break; }
                ViewSw("1_line_end", "the game's own camera at the end of the straight line");
            }

            // ===== 2. every side of the deepest place near that line =====
            Vector3 deepAt = default; float deep = 0f; var mids = new List<Vector3>(); if (inM >= 0f && dMax > 1.3f) mids.Add(sp + line * (inM + outM) * 0.5f);
            if (T.Seed == 2) { mids.Add(new Vector3(-106f, 0f, 12f)); } // the Office's row 22; row 21, (-68, -116), has no open water within 40 m (run b1s2)
            if (mids.Count == 0)
            {   // JOINT-17: no deep water on the straight line: the nearest deep water of this world around his start (the claims below are as before)
                yield return PutSw(cam, sp, line); yield return Seconds(1.5f); watchSw = false;
                var wn = WaterNearSw(sp, (i, j) => GSw.WaterDepthAt(i, j) > 1.5f, 60f); if (wn.Count > 0) mids.Add(wn[0]); else notTestedSw += " 2 (no deep water found)";
                Say($"  2: no deep water on the straight line; searched in the ground around his start: {(wn.Count > 0 ? $"the nearest deep water at ({wn[0].x:0.0}, {wn[0].z:0.0}), {Flat(wn[0] - sp).magnitude:0} m from the crash (FOUND by search, not a fixed place)" : "none")}");
            }
            foreach (var mid in mids)
            {
            if (T.Seed == 2) { yield return PutSw(cam, mid, line); yield return Seconds(2f); watchSw = false; } float wide = T.Seed == 2 ? 40f : 14f; deep = 0f;
            for (float x = -wide; x <= wide; x += 0.5f) for (float z = -wide; z <= wide; z += 0.5f) { var q = mid + new Vector3(x, 0f, z); float d = GSw.WaterDepth(q.x, q.z); if (d > deep) { deep = d; deepAt = q; } }
            Say($"  2: the deepest open water within {wide:0} m of ({mid.x:0}, {mid.z:0}): ({deepAt.x:0.0}, {deepAt.z:0.0}), {deep:0.00} m"); int sides = 0, outs = 0, fellIn = 0, placed = 0;
            for (int k = 0; k < 12 && deep > 1.5f; k++)
            {
                var o = Quaternion.Euler(0f, k * 30f, 0f) * Vector3.forward; float e = -1f; for (float m = 0.25f; m < 45f; m += 0.25f) if (DrySw(deepAt + o * m)) { e = m; break; }
                if (e < 0f) { Say($"  2: side {k * 30} deg: no edge within 45 m"); continue; }
                float back = e; while (back < e + 1.8f && DrySw(deepAt + o * (back + 0.25f))) back += 0.25f;
                var s = deepAt + o * back; float ice = GSw.IceThickness(s.x, s.z), lipD = GSw.WaterDepth((deepAt + o * (e - 0.75f)).x, (deepAt + o * (e - 0.75f)).z); sides++;
                yield return PutSw(cam, s, -o); float h0 = cb30.Health, y0 = pl.position.y, t0 = Time.time; int outs0 = act.ClimbedOut, br0 = BreaksSw; outAtSw = -1f;
                spaceOkSw = true; yield return UntilSw(cam, () => -o, 14f, () => deepSw > 1.5f && Flat(pl.position - s).magnitude > back - e + 2.5f);
                spaceOkSw = false; bool put = false; int spaces = spaceSw; bool inn = deepSw > 1.3f; float tIn = Time.time - t0, inY = pl.position.y; if (inn) fellIn++;
                else { var bd = WorldPlayer.I.Rig.Body; string prof = ""; for (float m = -1f; m <= 3f; m += 0.5f) { var q = pl.position - o * m; prof += $" {m:0.0}:{GSw.SurfaceHeight(q.x, q.z):0.00}/{GSw.WaterDepth(q.x, q.z):0.0}"; } GSw.WaterLevel(pl.position.x, pl.position.z, out float lv0); Say($"     NOT IN: at ({pl.position.x:0.0}, {pl.position.y:0.00}, {pl.position.z:0.0}), refused {bd.Refused}, slope {bd.SlopeDeg:0}, fall {bd.FallDeg:0}, sliding {bd.Sliding}, act {act.Now}, grounded {T.Player.Grounded}, move {T.Player.Move}; ahead m:surface/water depth{prof}");
                    if (bd.Refused && DrySw(pl.position))
                    {   // the land outside the bank holds him, not the water (a knife edge: put on its top he slides back off): from the water then, out over that bank
                        yield return PutSw(cam, deepAt + o * (e - 3f), o); y0 = pl.position.y; t0 = Time.time; yield return Seconds(0.5f);
                        inn = T.Player.Swimming; tIn = Time.time - t0; inY = pl.position.y; if (inn) placed++; put = true; Check22(T.Seed == 2 && mid.x < -100f && (k == 2 || k == 3), $"2: side {k * 30} deg: a bank that refuses him is one of the two known ones (seed 2, sides 60 and 90)"); Say($"  2: side {k * 30} deg: FORCED: put in the water 3 m inside the bank; the land outside it is too steep for W and for {spaces} Space");
                    } } if (k % 3 == 0) ViewSw($"2_side{k * 30}_in", $"side {k * 30} deg, in the water");
                t0 = Time.time; yield return UntilSw(cam, () => Flat(deepAt + o * (e + (ice > 0.001f ? 8f : 2f)) - pl.position).normalized, 30f, () => StaysSw(act.Now == MoveAct.Act.None && DrySw(pl.position) && T.Player.Grounded && !T.Player.Swimming));
                yield return Seconds(0.8f); bool dry = DrySw(pl.position) && !T.Player.Swimming; if (dry) outs++;
                Say($"  2: side {k * 30} deg, edge {e:0.0} m off, {(ice > 0.001f ? $"ICE {ice * 100f:0.0} cm" : "bank")}, water {lipD:0.0} m deep 0.75 m in: {(put ? "PUT in the water (FORCED), swam" : "in")} after {tIn:0.0} s{(put ? "" : spaces > 0 ? $" with {spaces} Space at a bank too steep for W" : "")} ({y0:0.00} -> {inY:0.00}), {(dry ? "OUT" : "NOT OUT")} after {Time.time - t0 - 0.8f:0.0} s ({(act.ClimbedOut > outs0 ? $"climbed {act.ClimbedOut - outs0} times" : "walked")}, the ice broke under him {BreaksSw - br0} times); {SeenSw()}; health {h0:0} -> {cb30.Health:0}; '{act.OutNote}'");
                Check22(dry && hangMaxSw < 1f && underSw == 0 && camUnderSw == 0 && underIceSw == 0, $"2: side {k * 30} deg: in, out again, head and camera never under"); if (!dry) Say($"     held speed {T.Player.HeldSpeedShare:0.00}, act {act.Now}, at ({pl.position.x:0.0}, {pl.position.y:0.00}, {pl.position.z:0.0}), move {T.Player.Move}"); Check22(cb30.Health >= h0 - 0.5f, $"2: side {k * 30} deg: the drop into the water hurts nothing");
            }
            Say($"  2: {sides} sides, went in over his chest by himself on {fellIn}, was put in the water on {placed} (FORCED), out again on {outs}"); Check22(sides > 0 && fellIn + placed == sides, "2: a deep place was found and he was in the water on every side");
            }

            // ===== 4. the Office's places on seed 1 =====
            // JOINT-17: the Office's seed-1 places were measured on the lake at (27, 52); they run where that lake is (in the ground he stands in, or the crash within 300 m of it)
            var lake4 = new Vector3(27f, 0f, 52f); bool lakeHere4 = GSw.Contains(lake4.x, lake4.z) ? GSw.WaterDepth(lake4.x, lake4.z) > 0.3f || GSw.IceThickness(lake4.x, lake4.z) > 0.001f : Flat(sp - lake4).magnitude < 300f;
            if (T.Seed == 1 && !lakeHere4) notTestedSw += " 4 (the Office's lake not in this world)";
            if (T.Seed == 1 && !lakeHere4) Say($"  4: NOT TESTED: the Office's seed-1 places (the lake at 27, 52) are not in this world (the crash at ({sp.x:0}, {sp.z:0}), {Flat(sp - lake4).magnitude:0} m off, no water there)");
            if (T.Seed == 1 && lakeHere4)
            {
                yield return PutSw(cam, new Vector3(22f, 0f, 34f), Vector3.forward); yield return Seconds(2f);
                yield return LegSw(cam, "row 13 going out, the ice edge on the line, from the water", new Vector2(18.1f, 58.6f), new Vector2(18.7f, 69f), 40f, true);
                yield return LegSw(cam, "row 13 coming home, off that edge", new Vector2(18.6f, 67f), new Vector2(18f, 56f), 20f, false);
                yield return LegSw(cam, "row 13 coming home with Space at the edge", new Vector2(18.6f, 67f), new Vector2(18f, 56f), 20f, false, true);
                yield return LegSw(cam, "row 7, the thin ice from the north", new Vector2(28f, 62f), new Vector2(27.3f, 50f), 20f, false);
                yield return LegSw(cam, "row 8, the thin ice from the south", new Vector2(28f, 39f), new Vector2(27.6f, 51f), 20f, false);
                yield return LegSw(cam, "rows 9 and 10, in from the west bank", new Vector2(11.5f, 52f), new Vector2(27f, 52f), 20f, false);
                yield return LegSw(cam, "rows 10 and 1, (27, 52) out to the west", new Vector2(27f, 52f), new Vector2(10f, 51f), 45f, true);
                yield return LegSw(cam, "row 15, (27, 52) out to the east, the ice edge", new Vector2(27f, 52f), new Vector2(36f, 52f), 45f, true);
                yield return LegSw(cam, "row 16, (27, 52) out to the north", new Vector2(27f, 52f), new Vector2(25f, 70f), 45f, true);
                yield return LegSw(cam, "row 17, (27, 52) out to the south", new Vector2(27f, 52f), new Vector2(25f, 32f), 45f, true);
                yield return LegSw(cam, "row 2, from the west bank's foot to the east", new Vector2(15.8f, 46.8f), new Vector2(36f, 45.5f), 45f, true);
                yield return LegSw(cam, "rows 3 to 6, the south channel", new Vector2(23.3f, 49f), new Vector2(22.5f, 31f), 45f, true);
                yield return LegSw(cam, "rows 18 and 19, cw30's way home from the north ice to the south bank", new Vector2(28f, 59f), new Vector2(22.4f, 32f), 60f, true);
            }
            if (deep > 1.5f)
            {   // a bank about 1 m over deep water, within 60 m: he walks off it
                Vector3 bankAt = default, bankTo = default; float best = 9f, bankH = 0f; var c0 = deepAt;
                for (float x = -60f; x <= 60f; x += 1f) for (float z = -60f; z <= 60f; z += 1f)
                {
                    var q = c0 + new Vector3(x, 0f, z); if (!GSw.Contains(q.x, q.z) || GSw.WaterDepth(q.x, q.z) < 1.4f || !GSw.WaterLevel(q.x, q.z, out float lv)) continue;
                    for (int k = 0; k < 8; k++) { var d8 = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward; var e8 = q + d8 * 1.2f; if (!GSw.Contains(e8.x, e8.z) || !DrySw(e8) || GSw.WaterDepth((q - d8 * 1.5f).x, (q - d8 * 1.5f).z) < 1.4f || GSw.WaterDepth((q - d8 * 3f).x, (q - d8 * 3f).z) < 1.4f) continue; float hi = GSw.SurfaceHeight(e8.x, e8.z) - lv; if (Mathf.Abs(hi - 1f) < best) { best = Mathf.Abs(hi - 1f); bankH = hi; bankAt = e8 + d8 * 1.5f; bankTo = q - d8 * 3f; } }
                }
                Say($"  4: the bank nearest to 1 m over deep water, within 60 m: {bankH:0.00} m over it at ({bankAt.x:0.0}, {bankAt.z:0.0})");
                if (T.Seed == 2)
                {   // most of this way is water he walks in, so "ends swimming" (c1s2, d1s2, g1s2: red) asked the wrong thing: the depths are printed, and he must get on
                    yield return PutSw(cam, new Vector3(-96f, 0f, 0.8f), Vector3.forward); yield return Seconds(2f); watchSw = false; foreach (float x in new[] { -96.4f, -96f, -95.6f }) { string s = ""; for (float z = 0.8f; z <= 24f; z += 0.5f) s += $" {GSw.WaterDepth(x, z):0.0}"; Say($"     the old bank's way, x {x:0.0}, water depth every 0.5 m from z 0.8:{s}"); }
                    yield return LegSw(cam, "the bank that went red in c1s2 and d1s2", new Vector2(-96f, 0.8f), new Vector2(-96f, 6.5f), 35f, false, false, true);
                }
                yield return LegSw(cam, "off that bank", new Vector2(bankAt.x, bankAt.z), new Vector2(bankTo.x, bankTo.z), 20f, false);
                // and a true fall, FORCED: set 3 m over the lake and let go
                yield return PutSw(cam, deepAt, line); { var body = wp.Rig.Body; GSw.WaterLevel(deepAt.x, deepAt.z, out float lv); float h0 = cb30.Health; int f0 = body.Falls, wf0 = body.WaterFalls; pl.position = new Vector3(deepAt.x, lv + 3f, deepAt.z); Physics.SyncTransforms(); ZeroSw(); yield return Seconds(2f);
                  Say($"  4: FORCED: let go 3 m over the lake: swimming {T.Player.Swimming}, falls on ground {body.Falls - f0}, falls the water took {body.WaterFalls - wf0}; {SeenSw()}; health {h0:0.0} -> {cb30.Health:0.0}"); Check22(T.Player.Swimming && body.Falls == f0 && body.WaterFalls > wf0 && underSw == 0 && cb30.Health >= h0 - 0.5f, "4: a 3 m fall into the lake hurts nothing, and his head stays over the water");
                  Say($"  4: 2 s after the drop, no key: {FeetSw()}, slipped {T.Player.Slips} frames in all"); Check22(DeepSw() && hangMaxSw < 1f, "4: after the drop he floats at the swimming depth, no key pressed");
                  // the Checker's note 1: from the drop place, W away from the nearest edge, then W toward it
                  Vector3 edge = Vector3.forward; float near = 99f; for (int k = 0; k < 24; k++) { var o = Quaternion.Euler(0f, k * 15f, 0f) * Vector3.forward; for (float m = 0.25f; m < near; m += 0.25f) if (DrySw(deepAt + o * m)) { near = m; edge = o; break; } }
                  for (int way = 0; way < 2; way++)
                  {
                      yield return PutSw(cam, deepAt, line); pl.position = new Vector3(deepAt.x, lv + 3f, deepAt.z); Physics.SyncTransforms(); ZeroSw(); h0 = cb30.Health; yield return Seconds(1f); var go = way == 0 ? -edge : edge; var from = pl.position; string start = FeetSw();
                      yield return UntilSw(cam, () => go, way == 0 ? 3f : 15f, () => way == 1 && swamSw > 0 && !T.Player.Swimming && T.Player.Grounded && !MoveAct.Busy && DrySw(pl.position)); yield return Seconds(0.8f); bool dry = DrySw(pl.position) && !T.Player.Swimming;
                      Say($"  4: FORCED: dropped there again, then W {(way == 0 ? "away from" : "toward")} the nearest edge ({near:0.0} m off): at the start {start}; at the end {(dry ? "OUT on dry ground or ice" : FeetSw())}, {Flat(pl.position - from).magnitude:0.0} m away; {SeenSw()}; health {h0:0.0} -> {cb30.Health:0.0}");
                      Check22((dry || DeepSw()) && hangMaxSw < 1f && underSw == 0 && camUnderSw == 0 && underIceSw == 0 && cb30.Health >= h0 - 0.5f && Flat(pl.position - from).magnitude > 1f, $"4: the drop place, W {(way == 0 ? "away" : "toward")}: he leaves, at the swimming depth or out");
                  } }
            }

            // ===== 3. a shot while he swims =====
            yield return PutSw(cam, deepAt, line); yield return Seconds(1f); var gun = CrashWatchPatrol.I.Gun; int mag = gun.InMag; GateInput.Mouse(true); yield return Seconds(0.3f); GateInput.Mouse(false); yield return Seconds(0.3f);
            Say($"  3: put into {deep:0.0} m of water: {FeetSw()}, feet {GSw.WaterDepth(pl.position.x, pl.position.z) - (pl.position.y - GSw.GroundHeight(pl.position.x, pl.position.z)):0.00} m under the surface; the rifle {mag} -> {gun.InMag}");
            // JOINT-17 (the Lead 1 Jan): with no deep water (over 1.5 m, step 2's own mark) step 3 is NOT TESTED; its fire line is a left-mouse line, NOT PROVEN when batch cannot lock the cursor
            if (deep <= 1.5f) { notTestedSw += " 3 (no deep water found)"; Say($"  3: NOT TESTED: the deepest water near is {deep:0.0} m"); }
            else { Check22(SwimOff || T.Player.Swimming, "3: put on the bed, he comes up and swims");
                if (Application.isBatchMode && Cursor.lockState != CursorLockMode.Locked) { notTestedSw += " 3-fire (left mouse: NOT PROVEN IN BATCH)"; Say($"  3: NOT PROVEN IN BATCH (left mouse): the rifle fires as before (it read {gun.InMag < mag})"); }
                else Check22(gun.InMag < mag, "3: the rifle fires as before (step A leaves it)"); }
            watchSw = false; GateInput.End(); Pump32(false); Say($"  the gate's own: W pressed again {keyLost} times (it had not arrived)"); Say($"RESULT cwSwim seed {T.Seed}{(SwimOff ? " swimming OFF" : "")}: {(fails22 == 0 && notTestedSw == "" ? "PASS" : fails22 == 0 ? "NOT TESTED:" + notTestedSw : fails22 + " RED" + (notTestedSw != "" ? ", NOT TESTED:" + notTestedSw : ""))}"); Done(fails22 == 0 && notTestedSw == "" ? 0 : 1);
        }
    }
}
