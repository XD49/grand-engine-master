using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Move;
using GE.Survival.Terrain;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // ICE-CRACK-1, the gate: -cwIce -cwSeed 1. WINDOWED, real keys. FORCED: noon, every start place, warmth 100 at every start, no patrol, 30 frames a game second.
    //   1. from thick ice toward the open water: no sound on the thick, a creak first, then the crack, 1.2 s later the hole under him; he swims, nothing hurts; he gets out
    //   2. he turns back at the crack: the ice breaks behind him and he stays dry        3. he does not stop: on over the thin band
    //   4. he stands in the warning band: it holds        5. the switch off: nothing breaks
    // Every test has its own place (a hole stays). The places are found in the ground, not written here.
    public static partial class CwProbe
    {
        static bool CwIce => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwIce") >= 0;
        struct ThinAt { public Vector3 From, Way; public float WarnM, ThinM, OpenM; }
        static float CmIc(Vector3 p) { GSw.Nearest(p.x, p.z, out int i, out int j); return GSw.HasWater(i, j) && GSw.IceAt(i, j) >= GroundData.MinWalkIce ? GSw.IceAt(i, j) * 100f : -1f; }
        // a straight way of ice: from over warn + 0.5 cm, thinner and thinner, into open water he must swim in
        static List<ThinAt> PlacesIc(Vector3 mid, float wide, int want)
        {
            var ws = WaterSettings.Live; var all = new List<ThinAt>();
            for (float x = -wide; x <= wide; x += 0.5f) for (float z = -wide; z <= wide; z += 0.5f)
            {
                var q = mid + new Vector3(x, 0f, z); if (!GSw.Contains(q.x, q.z)) continue; float c = CmIc(q); if (c < 5f || c >= ws.iceBreakCm) continue;
                for (int k = 0; k < 16; k++)
                {
                    var o = Quaternion.Euler(0f, k * 22.5f, 0f) * Vector3.forward; if (GSw.WaterDepth((q - o * 0.75f).x, (q - o * 0.75f).z) < 1.5f || GSw.WaterDepth((q - o * 3f).x, (q - o * 3f).z) < 1.5f) continue;
                    float warn = -1f, thin = -1f, from = -1f, last = c; bool ok = true;
                    for (float m = 0f; m <= 9f && ok; m += 0.25f)
                    {
                        float h = CmIc(q + o * m); if (h < 0f || h < last - 0.15f) { ok = false; break; } last = h;
                        if (thin < 0f && h >= ws.iceBreakCm) thin = m; if (warn < 0f && h >= ws.iceWarnCm) warn = m; if (warn > 0f && h >= ws.iceWarnCm + 0.5f && m > warn + 1f) { from = m; break; }
                    }
                    if (!ok || from < 0f || thin < 0.5f) continue; var a = new ThinAt { From = q + o * from, Way = -o, WarnM = from - warn, ThinM = from - thin, OpenM = from }; bool far = true;
                    foreach (var b in all) if (Flat(b.From + b.Way * b.OpenM - q).magnitude < 6f) { far = false; break; }
                    if (far) { all.Add(a); if (all.Count >= want) return all; } break;
                }
            }
            return all;
        }
        static readonly RaycastHit[] hitsIc = new RaycastHit[16];
        // the ground's collider under a point, m over the level of the water there (what really holds him; -99 = none)
        static float HeldIc(Vector3 q, float level)
        {
            float best = -99f; int n = Physics.RaycastNonAlloc(new Vector3(q.x, level + 3f, q.z), Vector3.down, hitsIc, 12f, ~0, QueryTriggerInteraction.Ignore);
            for (int k = 0; k < n; k++) if (hitsIc[k].collider is MeshCollider && hitsIc[k].collider.name.Contains("ground")) best = Mathf.Max(best, hitsIc[k].point.y - level);
            return best;
        }
        static float LevelIc(Vector3 q) { GSw.Nearest(q.x, q.z, out int i, out int j); return GSw.WaterAt(i, j); }
        // in 1 cm steps along a way. carried: the last place where the rule says the ice carries him. drawn: the last place where the ground's mesh
        // is over the water sheet. held: the last place where its collider is. hidden: how many cm on the way carry him by the rule with no ice drawn.
        // smooth: where the old measure (the smoothed height, up to the first dip) ended
        static void EdgeIc(Vector3 from, Vector3 way, float to, out float carried, out float drawn, out float held, out float smooth, out int hidden)
        {
            carried = drawn = held = smooth = 0f; hidden = 0; bool dry = true;
            for (float m = 0f; m <= to + 1.5f; m += 0.01f)
            {
                var q = from + way * m; if (CmIc(q) < 0f) break; float l = LevelIc(q); bool d = GSw.DrawnHeight(q.x, q.z) >= l - ThinIce.SheetUnderM, c = T.Ice.IceUnder(q, out _);
                if (c) carried = m; if (d) drawn = m; if (HeldIc(q, l) >= -ThinIce.SheetUnderM) held = m; if (c && !d) hidden++;
                if (dry && GSw.SurfaceHeight(q.x, q.z) > l - 0.02f) smooth = m; else dry = false;
            }
        }
        static void MapIc(Vector3 at)
        {
            GSw.Nearest(at.x, at.z, out int ci, out int cj); Say($"     the ground's points round ({at.x:0.0}, {at.z:0.0}), every {GSw.Cell:0.0#} m, north up; ice cm, 'oo' = open water, '..' = land");
            for (int j = cj + 6; j >= cj - 6; j--) { var b = new System.Text.StringBuilder(); for (int i = ci - 6; i <= ci + 6; i++) b.Append(!GSw.InRange(i, j) ? "     " : !GSw.HasWater(i, j) ? "   .." : GSw.IceAt(i, j) < GroundData.MinWalkIce ? "   oo" : $"{GSw.IceAt(i, j) * 100f,5:0.0}"); Say("      " + b); }
        }
        static string SeenIc(ThinIce t, int c0, int k0, int b0) => $"creaks {t.Creaks - c0}, cracks {t.Cracks - k0}, breaks {t.Breaks - b0}, lines {t.LinesNow}, hole cells drawn {t.HoleQuads}";

        // turns the view up or down by the mouse; 12 deg down is the view a new game starts with
        static IEnumerator PitchIc(FollowCamera cam, float want)
        {
            for (int i = 0; i < 40 && Mathf.Abs(want - cam.Pitch) > 0.7f; i++) { GateInput.MoveDelta(new Vector2(0f, -Mathf.Clamp((want - cam.Pitch) * 0.7f, -15f, 15f) / Mathf.Max(1e-4f, cam.Settings.mouseSens))); yield return null; }
        }
        static int startSeen, downSeen;
        static System.Func<string> whenIc = () => "";
        static IEnumerator LookIc(FollowCamera cam, ThinIce ti, string name, string note)
        {
            yield return PitchIc(cam, cam.Settings.startPitchDeg); yield return null; startSeen = ti.LinesInPicture(Cam()); string w1 = whenIc(); ViewSw(name + "_start_view", note + $" The view at the pitch a game starts with ({cam.Pitch:0} deg down)");
            yield return PitchIc(cam, 45f); yield return null; downSeen = ti.LinesInPicture(Cam()); string w2 = whenIc(); ViewSw(name + "_looking_down", note + $" He looks {cam.Pitch:0} deg down");
            Say($"  {name}: pieces of line in the picture: {startSeen} at the start view, {downSeen} looking down, of {ti.LinesNow}"); if (w1 != "") { Say($"  {name}: the still at the start view: {w1}"); Say($"  {name}: the still looking down: {w2}"); }
        }

        static IEnumerator RunIc()
        {
            fails22 = 0; keyLost = 0; yield return Up6(); yield return KeysLive(); var r = CrashWatchRig.I;
            { float t = Time.time; while ((WorldPlayer.I == null || !WorldPlayer.I.Rig || !WorldPlayer.I.Rig.Mix || CrashWatchPatrol.I == null || !CrashWatchPatrol.I.Armed) && Time.time - t < 240f) yield return null; }
            var wp = WorldPlayer.I; cb30 = Object.FindAnyObjectByType<GE.Survival.FireScene.ColdBody>(); var act = T.Player.GetComponent<MoveAct>(); pre = $"ice_seed{seed}_"; var ti = T.Ice;
            Say($"=== ICE-CRACK-1, the gate, seed {T.Seed} ==="); Check22(wp && wp.Rig && act && cb30 && ti, "the world, his body and the thin ice are up"); if (fails22 > 0) { Done(1); yield break; }
            pw0 = set.patrolAfterWakeS; pa0 = set.patrolAfterAxeS; r.S.patrolAfterWakeS = r.S.patrolAfterAxeS = 1e7f; var ws = WaterSettings.Live;
            Say($"  the numbers (WaterSettings): warns under {ws.iceWarnCm} cm, breaks under {ws.iceBreakCm} cm after {ws.iceBreakS} s, hole {ws.iceHoleM} m, a creak every {ws.iceCreakS} s");
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); Say("  FORCED: 12:00, every start place, warmth 100 at every start, no patrol, 30 frames a game second (all seconds are game time); health is never held");
            Time.captureFramerate = 30; yield return Seconds(1f); Pump32(true); GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            var cam = T.Camera; var pl = T.Player.transform; var mid = T.Seed == 2 ? new Vector3(-106f, 0f, 12f) : new Vector3(23f, 0f, 52f);
            yield return PutSw(cam, mid, Vector3.forward); yield return Seconds(2f); watchSw = false; var ps = PlacesIc(mid, 45f, 6);
            if (ps.Count < 5)
            {   // JOINT-17 (the Lead 1 Jan): the fixed point holds too few ways (his rows lay the land elsewhere): the thin ice of this world, searched in the ground around his start, nearest first; every claim below is as before
                var fixedAt = mid; int fixedN = ps.Count, bestN = -1; var bestAt = mid;
                yield return PutSw(cam, r.SpawnAt, Vector3.forward); yield return Seconds(2f); watchSw = false; var wsI = WaterSettings.Live;
                var tries = WaterNearSw(r.SpawnAt, (i, j) => { float c = GSw.HasWater(i, j) ? GSw.IceAt(i, j) * 100f : -1f; return c >= 5f && c < wsI.iceBreakCm; }, 60f);
                foreach (var c in tries) { int n = PlacesIc(c, 45f, 6).Count; if (n > bestN) { bestN = n; bestAt = c; } if (n >= 5) break; }
                Say($"  the fixed point ({fixedAt.x:0}, {fixedAt.z:0}) has {fixedN} ways; searched the thin ice around his start: {tries.Count} spots, the best ({bestAt.x:0.0}, {bestAt.z:0.0}) with {Mathf.Max(0, bestN)} (FOUND by search, not a fixed place)");
                if (bestN > fixedN) { mid = bestAt; yield return PutSw(cam, mid, Vector3.forward); yield return Seconds(2f); watchSw = false; ps = PlacesIc(mid, 45f, 6); }
                else { yield return PutSw(cam, mid, Vector3.forward); yield return Seconds(2f); watchSw = false; }
            }
            Say($"  places: {ps.Count} straight ways of thinning ice into deep water within 45 m of ({mid.x:0}, {mid.z:0})"); foreach (var a in ps) Say($"     from ({a.From.x:0.0}, {a.From.z:0.0}) {CmIc(a.From):0.0} cm, warns after {a.WarnM:0.0} m, breaks after {a.ThinM:0.0} m, open after {a.OpenM:0.0} m");
            float worst = 0f; foreach (var a in ps) { EdgeIc(a.From, a.Way, a.OpenM, out float ca, out float dr, out float he, out float sm, out int hid); Say($"     edge from ({a.From.x:0.0}, {a.From.z:0.0}): the rule carries him to {ca:0.00} m, drawn to {dr:0.00} m, the collider holds to {he:0.00} m: {(ca - dr) * 100f:0} cm by the rule and {(he - dr) * 100f:0} cm by the collider past the drawn ice; {hid} cm on the way carry with no ice drawn; the old measure ended at {sm:0.00} m"); worst = Mathf.Max(worst, Mathf.Abs(ca - dr) * 100f, (he - dr) * 100f, hid); if (dr - sm > 0.4f) MapIc(a.From + a.Way * sm); }
            Check22(worst <= 3f, $"0: at every edge the ice that carries ends where the drawn ice ends (worst {worst:0} cm, allowed 3)");
            {
                int all = 0, rule = 0, col = 0, old = 0; for (float x = -45f; x <= 45f; x += 0.1f) for (float z = -45f; z <= 45f; z += 0.1f)
                {
                    var q = mid + new Vector3(x, 0f, z); if (!GSw.Contains(q.x, q.z) || CmIc(q) < 0f) continue; all++; float l = LevelIc(q); if (GSw.DrawnHeight(q.x, q.z) >= l - ThinIce.SheetUnderM) continue;
                    old++; if (T.Ice.IceUnder(q, out _)) rule++; if (HeldIc(q, l) >= -ThinIce.SheetUnderM) col++;
                }
                Say($"  0: every 10 cm within 45 m: {all} points nearest to ice; no ice is drawn at {old} of them; of those the rule carries him at {rule} (before this mend: all {old}), the collider at {col}"); Check22(rule == 0 && col <= old / 100, "0: nowhere does ice carry him where none is drawn");
            }
            // JOINT-17 (the Lead 1 Jan): no place at all is NOT TESTED alone; places found but fewer than five stays red
            if (ps.Count == 0) { watchSw = false; GateInput.End(); Pump32(false); Say($"RESULT cwIce seed {T.Seed}: NOT TESTED: no way of thin ice into deep water, at the fixed point or around his start"); Done(1); yield break; }
            Check22(ps.Count >= 5, "five places of their own"); if (ps.Count < 5) { watchSw = false; GateInput.End(); Pump32(false); Say($"RESULT cwIce seed {T.Seed}: {fails22} RED, NOT TESTED: fewer than five ways of thin ice into deep water, at the fixed point or around his start"); Done(1); yield break; }

            // ===== 1. he walks out and stops at the crack =====
            {
                var a = ps[0]; yield return PutSw(cam, a.From, a.Way); int c0 = ti.Creaks, k0 = ti.Cracks, b0 = ti.Breaks; float h0 = cb30.Health, tc = -1f, cmC = 0f, cmK = 0f, tk = -1f, tb = -1f, t0 = Time.time; yield return Seconds(1.5f);
                Check22(ti.Creaks == c0 && ti.Cracks == k0, $"1: on {CmIc(pl.position):0.0} cm: silent and whole");
                yield return UntilSw(cam, () => a.Way, 20f, () => { if (tc < 0f && ti.Creaks > c0) { tc = Time.time; cmC = CmIc(pl.position); } if (ti.Cracks > k0) { tk = Time.time; cmK = CmIc(pl.position); return true; } return false; });
                Say($"  1: a creak on {cmC:0.0} cm, the crack on {cmK:0.0} cm, {tk - tc:0.0} s after the first creak; {SeenIc(ti, c0, k0, b0)}"); { EdgeIc(a.From, a.Way, a.OpenM, out float ca, out float dr, out _, out _, out _); float me = Vector3.Dot(Flat(pl.position - a.From), a.Way); GSw.Nearest(pl.position.x, pl.position.z, out int wi, out int wj); Say($"  1: at the crack he is {me:0.00} m along; drawn to {dr:0.00} m, carried to {ca:0.00} m: he stands {(me - dr) * 100f:0} cm past the drawn ice (minus = on it); his feet {(pl.position.y - GSw.WaterAt(wi, wj)) * 100f:0} cm over the water level"); }
                Check22(tc > 0f && tk > tc, "1: it creaks first, then it cracks"); Check22(ti.LinesNow > 0, "1: lines under him");
                float s0 = Time.time; EdgeIc(a.From, a.Way, a.OpenM, out float ca1, out float dr1, out _, out _, out _);
                whenIc = () => $"{Time.time - s0:0.00} s after the crack, {(ti.Breaks > b0 ? "AFTER the break" : "before the break")}, he stands {(Vector3.Dot(Flat(pl.position - a.From), a.Way) - dr1) * 100f:0} cm past the drawn ice (minus = on it), {(Vector3.Dot(Flat(pl.position - a.From), a.Way) - ca1) * 100f:0} cm past the ice that carries (both edges as before the crack)";
                yield return Seconds(0.15f); yield return LookIc(cam, ti, "1_crack", "FORCED: he lets go of W at the crack."); whenIc = () => ""; Check22(startSeen > 0, "1: at the start view a line is in the picture"); while (ti.Breaks == b0 && Time.time - s0 < 4f) yield return null; tb = Time.time;
                yield return Seconds(1.5f); ViewSw("1_hole", "1.5 s after the break"); GSw.Nearest(ti.LastHole.x, ti.LastHole.z, out int hi, out int hj);
                Say($"  1: broke {tb - tk:0.0} s after the crack; {SeenIc(ti, c0, k0, b0)}; {(T.Player.Swimming ? "swimming" : "NOT swimming")}, feet {pl.position.y:0.00}, water {GSw.WaterAt(hi, hj):0.00}, deep {GSw.WaterDepth(pl.position.x, pl.position.z):0.00}; {SeenSw()}; health {h0:0} -> {cb30.Health:0}");
                Check22(ti.Breaks == b0 + 1 && tb - tk > ws.iceBreakS - 0.1f && tb - tk < ws.iceBreakS + 0.3f, $"1: it breaks {ws.iceBreakS} s after the crack"); Check22(T.Player.Swimming, "1: he is in the water and swims"); Check22(underSw == 0 && camUnderSw == 0 && underIceSw == 0, "1: head and camera never under, never under the ice"); Check22(cb30.Health >= h0 - 0.5f, "1: nothing hurts"); Check22(ti.HoleQuads > 0, "1: the water in the hole is drawn");
                t0 = Time.time; int b1 = ti.Breaks; yield return UntilSw(cam, () => -a.Way, 30f, () => act.Now == MoveAct.Act.None && !T.Player.Swimming && T.Player.Grounded && CmIc(pl.position) >= ws.iceWarnCm); yield return Seconds(1f);
                Say($"  1: out after {Time.time - t0:0.0} s on {CmIc(pl.position):0.0} cm; it broke {ti.Breaks - b1} more times on the way"); Check22(!T.Player.Swimming && CmIc(pl.position) >= ws.iceWarnCm, "1: back the way he came, he stands on thick ice"); ViewSw("1_out", "out again, the hole behind him");
            }
            // ===== 2. back at the crack =====
            {
                var a = ps[1]; yield return PutSw(cam, a.From, a.Way); int c0 = ti.Creaks, k0 = ti.Cracks, b0 = ti.Breaks; yield return UntilSw(cam, () => a.Way, 20f, () => ti.Cracks > k0); var at = pl.position;
                yield return UntilSw(cam, () => -a.Way, 4f, () => ti.Breaks > b0); yield return Seconds(1f); float d = Flat(ti.LastHole - at).magnitude;
                Say($"  2: turned at the crack; {SeenIc(ti, c0, k0, b0)}; the hole is {d:0.0} m from the crack, he stands {Flat(pl.position - at).magnitude:0.0} m from it on {CmIc(pl.position):0.0} cm; swam {swamSw} frames"); Check22(ti.Breaks == b0 + 1, "2: it still breaks"); Check22(swamSw == 0 && !T.Player.Swimming, "2: he got off in time and stays dry"); ViewSw("2_got_off", "he turned back at the crack");
            }
            // ===== 3. he does not stop =====
            {
                var a = ps[2]; yield return PutSw(cam, a.From, a.Way); int c0 = ti.Creaks, k0 = ti.Cracks, b0 = ti.Breaks; float h0 = cb30.Health; yield return UntilSw(cam, () => a.Way, 20f, () => swamSw > 30); yield return Seconds(1.5f);
                Say($"  3: he walks on; {SeenIc(ti, c0, k0, b0)}; {SeenSw()}; health {h0:0} -> {cb30.Health:0}"); Check22(ti.Cracks > k0 && T.Player.Swimming && underSw == 0 && underIceSw == 0 && cb30.Health >= h0 - 0.5f, "3: it cracks, he ends swimming, never under, no hurt");
            }
            // ===== 4. standing in the warning band =====
            {
                var a = ps[3]; var at = a.From + a.Way * ((a.WarnM + a.ThinM) * 0.5f); yield return PutSw(cam, at, a.Way); int c0 = ti.Creaks, k0 = ti.Cracks, b0 = ti.Breaks; yield return Seconds(8f);
                Say($"  4: he stands 8 s on {CmIc(pl.position):0.0} cm; {SeenIc(ti, c0, k0, b0)}"); Check22(CmIc(pl.position) >= ws.iceBreakCm && CmIc(pl.position) < ws.iceWarnCm, "4: he stands in the warning band"); Check22(ti.Creaks > c0 && ti.Breaks == b0 && ti.Cracks == k0, "4: it creaks and holds"); yield return LookIc(cam, ti, "4_creak", "standing on ice that warns."); Check22(startSeen > 0, "4: at the start view a line is in the picture");
            }
            // ===== 5. the switch =====
            {
                ws.thinIce = false; var a = ps[4]; var at = a.From + a.Way * ((a.ThinM + a.OpenM) * 0.5f); yield return PutSw(cam, at, a.Way); int c0 = ti.Creaks, k0 = ti.Cracks, b0 = ti.Breaks; yield return Seconds(4f);
                Say($"  5: FORCED: thinIce off: 4 s on {CmIc(pl.position):0.0} cm; {SeenIc(ti, c0, k0, b0)}"); Check22(CmIc(pl.position) > 0f && CmIc(pl.position) < ws.iceBreakCm && ti.Creaks == c0 && ti.Cracks == k0 && ti.Breaks == b0, "5: switched off, thin ice holds as before"); 
                // how far his body really gets out with nothing breaking: his feet at the water's level or over it, not swimming
                for (int n5 = 3; n5 < ps.Count; n5++) // the first three have holes by now
                {
                    var b = ps[n5];
                    EdgeIc(b.From, b.Way, b.OpenM, out _, out float dr, out _, out _, out _); yield return PutSw(cam, b.From, b.Way); float far = 0f;
                    yield return UntilSw(cam, () => b.Way, 12f, () => { var f = pl.position; float m = Vector3.Dot(Flat(f - b.From), b.Way); if (!T.Player.Swimming && f.y >= LevelIc(f) - ThinIce.SheetUnderM) far = Mathf.Max(far, m); return T.Player.Swimming; });
                    Say($"  5: FORCED: thinIce off, he walks off the edge from ({b.From.x:0.0}, {b.From.z:0.0}): his feet are last over the water {(far - dr) * 100f:0} cm past the drawn ice"); Check22(far - dr < 0.4f, "5: no further than his own body's width");
                }
                ws.thinIce = true;
            }
            // ===== 6. stepping straight onto ice that is already under the breaking thickness =====
            {
                var a = ps[5 % ps.Count]; var at = a.From + a.Way * ((a.ThinM + a.OpenM) * 0.5f); Say("  6: FORCED: he stands on ice under the breaking thickness with thinIce off; then it goes on, as if he had just stepped there"); ws.thinIce = false; int c0 = ti.Creaks, k0 = ti.Cracks, b0 = ti.Breaks; float tc = -1f, tk = -1f, tb = -1f, ts = -1f; yield return PutSw(cam, at, a.Way); yield return Seconds(1.5f); ws.thinIce = true;
                for (float t = Time.time; Time.time - t < 6f && tb < 0f;) { if (ts < 0f && T.Player.Grounded && CmIc(pl.position) > 0f) ts = Time.time; if (tc < 0f && ti.Creaks > c0) tc = Time.time; if (tk < 0f && ti.Cracks > k0) tk = Time.time; if (ti.Breaks > b0) tb = Time.time; yield return null; }
                Say($"  6: on {CmIc(at):0.0} cm: creak {tc - ts:0.00} s after he stands there, crack {tk - tc:0.00} s after the creak, break {tb - tk:0.00} s after the crack"); Check22(ti.Creaks > c0 && tk > tc && tb > tk, "6: a creak, then the crack, then the break: never silent before the crack"); Check22(tb - tk > ws.iceBreakS - 0.1f && tb - tk < ws.iceBreakS + 0.3f, $"6: the crack to the break is still {ws.iceBreakS} s");
            }
            watchSw = false; GateInput.End(); Pump32(false); Say($"  the gate's own: W pressed again {keyLost} times"); Say($"RESULT cwIce seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " RED")}"); Done(fails22 == 0 ? 0 : 1);
        }
    }
}
