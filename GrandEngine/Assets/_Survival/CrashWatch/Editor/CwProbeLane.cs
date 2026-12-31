using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.FireScene;
using GE.Survival.Snow;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // CRASH-REBUILD-1 layer 7: the fires on dry ground, the lane through the dead forest, the felled trees. Gates and stills of one seed. The rebuild and the forest are switched on for the run only.
    //   -cwLane -cwSeed N [-cw12k] [-cwNoForest]      -cwFarCut -cwSeed N [-cw12k]: walks up to the farthest hull on a clear day (Lead 12-29)
    public static partial class CwProbe
    {
        static bool HasArg(string a) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), a) >= 0;
        static bool CwLane => HasArg("-cwLane"); static bool CwFarCut => HasArg("-cwFarCut"); static bool forestWas;
        static string laneFile; static int laneBad;
        static void LSay(string s) { Debug.Log("CWPROBE " + s); File.AppendAllText(laneFile, s + "\n"); }
        static void LGate(bool ok, string s) { if (!ok) laneBad++; LSay($"  {(ok ? "PASS" : "FAIL")} {s}"); }
        static Vector2 V2(Vector3 p) => new Vector2(p.x, p.z);
        // the rows' own rings, worked out here and not asked of the lane: burnt ground, and ground with no lee
        static bool Ringed(CrashLayout L, CrashLane lane, Vector2 p) { if (lane == null) return CrashWatchRig.I.ZoneDist(new Vector3(p.x, 0f, p.y)) <= CrashWatchRig.I.S.noTreeM; if (Vector2.Distance(p, L.Stand) <= lane.R.WakeRingM) return true; foreach (var q in L.Fires) if (Vector2.Distance(p, q.At) <= lane.R.FireRingM) return true; return lane.Axis(p) <= lane.R.HalfM + lane.R.SingeM; }
        static bool NoLee(CrashLayout L, CrashLane lane, Vector2 p) { if (Ringed(L, lane, p) || Vector2.Distance(p, L.Stand) <= lane.R.LeeFromM) return true; foreach (var q in L.Fires) if (Vector2.Distance(p, q.At) <= lane.R.LeeFromM) return true; return false; }
        // CRASH-FIRES-1: where the fires stand, and how cold the way between the burning ones is on the first night. One rule for both switches: from his place to the nearest fire he has not been to, till he has been to all.
        // Read every 2 m at his height, five times 3 s apart (the wind gusts), never inside a piece of the wreck. The numbers are the game's own (SnowRig.ReadingAt), the ones his body feels standing there
        static IEnumerator NightCold(CrashWatchRig r, CrashLayout L, System.Func<float, IEnumerator> wait)
        {
            LSay($"--- the fires {(CrashLayout.FiresAtWreckOn ? "AT THE WRECK (crash.fires_at_wreck on)" : "by their rows (crash.fires_at_wreck off)")}");
            float worst = 0f; for (int k = 1; k < L.Fires.Count; k++)
            {
                var q = L.Fires[k]; string by = ""; float near = 1e9f; foreach (var p in L.Puts) { float m = 0f; while (m < 200f && !p.Inside(q.At, m)) m += 0.25f; if (m < near) { near = m; by = p.Name.Replace("Hauler_", ""); } } bool lit = q.Name != CrashLayout.UnlitName;
                LSay($"    {q.Name}{(lit ? "" : " (not lit)")}: {Vector2.Distance(q.At, L.Stand):0} m from him, the nearest piece is {by}, {near:0.0} m off{(L.FireOffM(k) >= 0f ? $"; its own piece {L.FireOf[k].Replace("Hauler_", "")}, {L.FireOffM(k):0.0} m off" : "")}{(q.MovedM > 0.01f ? $"; moved {q.MovedM:0.0} m" : "")}"); if (lit && !q.AtWake) worst = Mathf.Max(worst, near);
            }
            if (CrashLayout.FiresAtWreckOn) LGate(worst <= 8f, $"every lit fire but the two of his wake place stands by the wreck: the farthest is {worst:0.0} m from a piece"); else LSay($"    the farthest lit fire is {worst:0.0} m from any piece");
            foreach (var p in L.Puts) { if (p.Wake) continue; float m = 1e9f; foreach (var q in L.Fires) if (q.Name != CrashLayout.UnlitName) m = Mathf.Min(m, Vector2.Distance(q.At, p.Centre)); LSay($"    {p.Name.Replace("Hauler_", "")}: the nearest lit fire is {m:0} m from its middle"); }
            var left = new List<Vector2>(); foreach (var q in L.Fires) if (q.Name != CrashLayout.UnlitName && q.Kind != "hull") left.Add(q.At);
            var way = new List<Vector2>(); var at = L.Stand; float len = 0f, longest = 0f; while (left.Count > 0) { int bi = 0; for (int i = 1; i < left.Count; i++) if (Vector2.Distance(left[i], at) < Vector2.Distance(left[bi], at)) bi = i; float d = Vector2.Distance(at, left[bi]); len += d; longest = Mathf.Max(longest, d); for (float s = 1f; s < d; s += 2f) way.Add(Vector2.Lerp(at, left[bi], s / d)); at = left[bi]; left.RemoveAt(bi); }
            way.RemoveAll(p => { foreach (var q in L.Puts) if (q.Inside(p, 0.3f)) return true; return false; });
            var felt = new float[way.Count]; var heat = new float[way.Count]; string from = O.Clock.Face; const int reads = 5;
            for (int n = 0; n < reads; n++) { for (int i = 0; i < way.Count; i++) { var rd = O.Snow.ReadingAt(new Vector3(way[i].x, r.GroundY(way[i].x, way[i].y), way[i].y)); felt[i] += rd.FeltC / reads; heat[i] += rd.HeatC / reads; } yield return wait(3f); }
            float sum = 0f, lo = 99f, dark = 0f, run = 0f, best = 0f; int cold = 0, warm = 0; var so = new List<float>(felt); so.Sort(); for (int i = 0; i < felt.Length; i++) { sum += felt[i]; lo = Mathf.Min(lo, felt[i]); if (felt[i] <= -15f) { cold++; run += 2f; best = Mathf.Max(best, run); } else run = 0f; if (felt[i] >= 0f) warm++; if (heat[i] < 0.5f) dark += 2f; }
            LSay($"NIGHTWALK seed {T.Seed} {(CrashLayout.FiresAtWreckOn ? "ON" : "OFF")}, {from} to {O.Clock.Face}: the way to all {L.Fires.Count - 2} lit fires is {len:0} m, the longest leg {longest:0} m; felt cold: mean {sum / felt.Length:0.0} C, middle {so[so.Count / 2]:0.0} C, coldest {lo:0.0} C; {100 * cold / felt.Length} % of it at -15 C or colder, {best:0} m of that in one stretch; {100 * warm / felt.Length} % at 0 C or warmer; {dark:0} m with no fire's heat");
        }
        static IEnumerator RunLane()
        {
            outDir = Path.GetFullPath(Path.Combine(Application.dataPath, CwLayerSheets.On12k ? "../../reports/world/crash-rebuild/layer7_12k/" : "../../reports/world/crash-rebuild/layer7/")); Directory.CreateDirectory(outDir);
            bool forest = !HasArg("-cwNoForest"); pre = $"s{seed}_{(CwFarCut ? "far_" : forest ? "" : "noforest_")}"; laneFile = outDir + $"{(CwFarCut ? "far" : "lane")}_seed{seed}{(forest ? "" : "_noforest")}.txt"; File.WriteAllText(laneFile, ""); laneBad = 0;
            CrashWatchRig.PlayOn = true; yield return Up6(); var r = CrashWatchRig.I; var L = r ? r.Lay : null; if (T == null || !r || !r.CrashLaid || L == null) { LSay("the crash world did not come up"); Done(2); yield break; }
            var cb = Object.FindAnyObjectByType<ColdBody>(); void Keep() { if (cb) { cb.Warmth = 100f; cb.Health = 100f; } }
            IEnumerator Wait(float s) { float t = Time.time; while (Time.time - t < s) { Keep(); if (CwFarCut && O.Snow.Weather.Kind != WeatherKind.Clear && T.FogStepNow == 4) O.Snow.SetWeatherNow(WeatherKind.Clear); yield return null; } }
            { float t = Time.time; while (!r.HullNightLaid && Time.time - t < 60f) { Keep(); yield return null; } } yield return Wait(8f);
            var f = T.Gen.Valley?.Forest; var lane = L.Lane; Vector3 P3(Vector2 v, float up) => new Vector3(v.x, r.GroundY(v.x, v.y) + up, v.y);
            LSay($"=== LAYER 7, seed {T.Seed}, {(T.Land12kOn ? "the 12 km land" : "today's land")}, the forest {(f != null ? "ON" : "off")}: {L.Rolled()}");
            if (CwFarCut) { yield return FarCut(r, L, Wait); Done(0); yield break; }
            if (HasArg("-cwTrunks")) { if (lane == null) { LSay("NO LANE"); Done(1); yield break; } yield return Trunks(r, L, lane, Wait); LSay($"RESULT trunks seed {seed}: {(laneBad == 0 ? "PASS" : laneBad + " FAILED")}"); Done(laneBad == 0 ? 0 : 1); yield break; }
            {
                float t = Time.time; while (r.S.sleepersOn && !CrashWatchSleepers.Picked && Time.time - t < 60f) { Keep(); yield return null; }
                int ok = 0; string s = ""; foreach (var q in CrashWatchSleepers.Spots) { if (q.Ok) ok++; s += $" {Flat(q.At - r.SpawnAt).magnitude:0} m{(q.FromList ? " FROM THE LIST" : "")};"; }
                LSay($"  the seed asked {seed}, the world made {T.Seed}; the rebuild forced by this gate {CrashWatchRig.ForceRebuild}; the wreck laid by the layout {r.Lay != null}");
                LGate(T.Seed == seed && CrashWatchRig.SeedRefused == 0, "the world is the seed asked for, none refused"); LGate(!r.S.sleepersOn || ok == r.S.sleeperN, $"sleepers {(r.S.sleepersOn ? "on" : "OFF in this gate")}: {ok} of {r.S.sleeperN} placed:{s}");
                if (T.Land12kOn) { int listed = 0; foreach (var q in CrashWatchSleepers.Spots) if (q.FromList) listed++; LGate(listed == 0, $"sleepers taken from the hand list on the 12 km land: {listed}"); }
            }
            // 1 the fires
            {
                int wet = 0, moved = 0; string s = ""; foreach (var q in L.Fires) { bool dry = true; for (int k = 0; k < 17; k++) { var p = q.At + (k == 0 ? Vector2.zero : CrashLayout.Dir(k * 45f) * (k > 8 ? 2f : 1f)); if (T.Gen.WaterLevel(p.x, p.y) > T.Gen.BareHeight(p.x, p.y) + 0.05f) dry = false; } if (!dry) wet++; if (q.MovedM > 0.01f) moved++; s += $" {q.Kind} {Vector2.Distance(q.At, L.Stand):0} m{(q.MovedM > 0.01f ? $" (moved {q.MovedM:0.0})" : "")};"; }
                LGate(wet == 0, $"no fire on or within 2 m of water or ice: {wet} of {L.Fires.Count}; {moved} moved;{s}");
                int burn = 0, meant = 0; string how = ""; for (int i = 0; i < r.FireWood.Count; i++) { if (!r.FirePlan[i].Contains("NIGHT-FIX-1")) meant++; int on = 0; foreach (var p in r.FireWood[i]) foreach (var g in p.S) if (g.S == GE.Survival.Fire.SegState.Burning) { on++; break; } if (on > 0) burn++; how += $" {r.FireName(i)} {on}/{r.FireWood[i].Count}"; }
                LGate(r.FirePoints.Count == L.Fires.Count - 1 && burn == meant && meant == r.FirePoints.Count - 1, $"every wreck fire meant to burn is laid and burns: {burn} of {meant} (one of the {r.FirePoints.Count} is none by order: the old wake spot) (the layout has {L.Fires.Count} with the hull's);{how}");
                foreach (var l in r.FirePlan) LSay("    " + l);
            }
            yield return NightCold(r, L, Wait);
            var axe = Object.FindAnyObjectByType<WoodAxe>(); { int inZone = 0; foreach (var t in axe.Trees) if (t != null && t.Go && !r.HullTree(t) && !(r.LogsNow && r.LogsNow.Has(t)) && Ringed(L, lane, V2(t.At))) inZone++; LGate(inZone == 0, $"no tree he can fell on burnt ground ({(lane != null ? $"{lane.R.WakeRingM:0} m of his wake place, {lane.R.FireRingM:0} m of a fire, the lane" : $"{r.S.noTreeM:0} m of either")}), but the {r.HullTreesN} the hull night plants for him: {inZone}; the crash's own charred stand took {r.TreesCleared}, laid again {r.CharredTwice}"); }
            Transform root = null; foreach (var c in r.GetComponentsInChildren<Transform>()) if (c.name.StartsWith("Felled trees")) root = c; if (!root) { var g0 = GameObject.Find("Felled trees of the lane (no wood)"); if (g0) root = g0.transform; }
            if (f == null) LGate(lane == null && !root, "no forest: no lane, no felled trees");
            else
            {
                LSay("  " + (lane != null ? lane.Note : "NO LANE")); if (lane == null || !root) { LGate(false, "the lane is there"); Done(1); yield break; }
                var all = f.Near(L.Stand.x, L.Stand.y, 320f); int in30 = 0, in60 = 0; float nearest = 999f; int live = 0, burnt = 0, badLive = 0, badFree = 0, inHull = 0; foreach (var t in all) { if (t.Burnt) burnt++; else { live++; if (Ringed(L, lane, t.Pos)) badLive++; if (t.Kind != ForestTreeKind.Stump) { float dw = Vector2.Distance(t.Pos, L.Stand); nearest = Mathf.Min(nearest, dw); if (dw <= 30f) in30++; if (dw <= 60f) in60++; } } if (lane.Axis(t.Pos) < lane.R.HalfM - 1.5f) badFree++; foreach (var p in L.Puts) if (p.Inside(t.Pos, 1f)) inHull++; }
                LGate(badLive == 0 && live > 100, $"the forest within 320 m: {live} live trees, {burnt} burnt; live ones inside the crash's zone {badLive}"); LGate(nearest >= lane.R.WakeRingM - 0.01f && nearest <= 20f && in30 >= 10, $"wood near his wake place (the director: easy): the nearest tree he can fell {nearest:0.0} m off, {in30} within 30 m, {in60} within 60 m"); LGate(lane.Trunks.Count >= 10, $"at least 10 felled trunks along the lane: {lane.Trunks.Count}"); LGate(badFree == 0 && inHull == 0, $"trees standing in the lane {badFree}, against a piece of the wreck {inHull}");
                {   // the burnt edge: the distance the forest fades over against the edge itself, found by walking in from every side; and the live forest comes in without a step
                    int asked = 0, bad = 0, steps = 0; float worst = 0f, step = 0f; for (int k = 0; k < 72; k++) { var d = CrashLayout.Dir(k * 5f); float was = 0f; bool onBurnt = true; for (float m = 0.37f; m < 420f; m += 1f) { var p = L.Stand + d * m; bool bu = lane.Burnt(p.x, p.y); float off = lane.BurntOffM(p.x, p.y), alive = f.Alive(p.x, p.y); asked++;
                        bool still = NoLee(L, lane, p); if (bu && !still) bad++; if (still != (off <= 0.0001f)) { bad++; } else if (!still && off < 40f) { float n = 99f; for (int a = 0; a < 48; a++) { var dd = CrashLayout.Dir(a * 7.5f); if (NoLee(L, lane, p + dd * (off + 0.6f))) n = off; if (off > 0.6f && NoLee(L, lane, p + dd * (off - 0.5f))) worst = Mathf.Max(worst, 0.5f); } if (n > 98f) worst = Mathf.Max(worst, 0.6f); }
                        if (onBurnt && !still) { step = Mathf.Max(step, Mathf.Abs(alive - was)); steps++; } was = alive; onBurnt = still; } }
                    LGate(bad == 0 && worst == 0f && steps > 0 && step < 0.05f, $"the edge of the ground with no lee: {asked} places asked, {bad} where the rows and the distance do not agree, the distance off by {worst:0.0} m at most; at {steps} crossings the live forest comes in by {step:0.000} in the first metre (1 = all at once)");
                }
                float al = 0f; foreach (var q in L.Fires) al = Mathf.Max(al, f.Alive(q.At.x, q.At.y)); LGate(al == 0f, $"the live forest's shelter and deeper snow at the fires: {al:0.00} at most");
                int hit = 0, caps = 0; string who = ""; var hulls = new HashSet<Collider>(); foreach (var pc in r.Pieces) foreach (var c in pc.Root.GetComponentsInChildren<Collider>()) hulls.Add(c);
                foreach (var c in root.GetComponentsInChildren<CapsuleCollider>()) { caps++; var a = c.transform.position; var b = a + c.transform.up * c.height; foreach (var o in Physics.OverlapCapsule(a, b, c.radius * 0.9f, ~0, QueryTriggerInteraction.Ignore)) if (hulls.Contains(o)) { hit++; who += " " + o.name; break; } }
                caps = 0; foreach (var c in root.GetComponentsInChildren<CapsuleCollider>()) if (c.enabled) caps++; if (r.LogsNow) foreach (var l in r.LogsNow.Logs) if (l.Name == "felled trunk" && (l.P != null || l.His)) caps++; LGate(hit == 0 && caps == lane.Laid && caps > 0, $"{caps} felled trunks lie ({lane.Skipped} left out over dips), {hit} touch the wreck{who}");
                bool wood = false; foreach (var t in axe.Trees) if (t != null && t.Go && t.Go.IsChildOf(root)) wood = true; LGate(!wood && root.GetComponentsInChildren<Rigidbody>().Length == 0, "the felled trees are no axe trees and no loose bodies: they carry no wood");
                // the night walk is locked. The lee is read off the ground and the walls given to it (SnowRig.ExtraWalls), never off a bare collider; so: no trunk given to it, and no forest lee on his walk
                int given = 0; foreach (var c in root.GetComponentsInChildren<Collider>()) if (O.Snow.ExtraWalls.Contains(c)) given++; LGate(given == 0, $"felled trunks given to the wind's lee as walls: {given}");
                var pts = new List<Vector2>(); foreach (var q in L.Fires) { pts.Add(q.At + L.Slide * 2f); for (float k = 0.2f; k < 1f; k += 0.2f) pts.Add(Vector2.Lerp(L.OpenEdge, q.At, k)); }
                var stand = O.Snow.StandShelter; float most = 0f; int over = 0; foreach (var p in pts) { var at = P3(p, 0f); float a = O.Snow.ShelterAt(at, 1f); O.Snow.StandShelter = null; float b = O.Snow.ShelterAt(at, 1f); O.Snow.StandShelter = stand; most = Mathf.Max(most, a - b); if (a - b > 0.001f) over++; }
                LGate(stand != null && over == 0, $"the forest's lee on his walk between the fires, {pts.Count} places: {over} have any, at most {most:0.00}");
                { ForestTree t = default; float low = 9f; O.Snow.StandShelter = null; foreach (var x in all) if (!x.Burnt && f.Alive(x.Pos.x, x.Pos.y) > 0.5f && Vector2.Distance(x.Pos, L.Stand) > 150f) { float open = O.Snow.ShelterAt(P3(x.Pos, 0f), 1f); if (open < low) { low = open; t = x; if (low < 0.05f) break; } } O.Snow.StandShelter = stand; var at = P3(t.Pos, 0f); float a = O.Snow.ShelterAt(at, 1f); O.Snow.StandShelter = null; float b = O.Snow.ShelterAt(at, 1f); O.Snow.StandShelter = stand; LGate(a > b + 0.1f, $"that reading can fail: in the live forest the same reading goes from {b:0.00} to {a:0.00}"); }
                int through = 0; foreach (var k in lane.Trunks) foreach (var x in all) if (CrashLane.Seg(x.Pos, k.Foot, k.Tip) < 0.5f) { through++; break; } LGate(through == 0, $"felled trunks lying through a tree that still stands: {through}");
            }
            if (!HasArg("-cwNoStills")) for (int pass = 0; pass < 2; pass++)
            {
                string tag = pass == 0 ? "night" : "day"; if (pass == 1) { O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); yield return Wait(6f); } LSay($"--- {tag}: {O.Clock.Face}, {O.Snow.Weather.Kind}");
                var c = Cam().transform; Shot($"1_wake_{tag}", c.position, c.position + c.forward * 10f, "the play camera as he wakes"); yield return null;
                var a0 = L.OpenEdge + L.UpSlide * 9f + L.RightUp * 4f; Shot($"2_up_the_lane_{tag}", P3(a0, 1.7f), P3(L.PathAt(55f, 0f), 1.2f), "from by the hull, eye height, up the lane"); yield return null;
                Shot($"3_down_the_lane_{tag}", P3(L.PathAt(72f, 2f), 1.7f), P3(L.PathAt(20f, 0f), 1.2f), "from 72 m up the line, eye height, down the lane to the hull"); yield return null;
                if (lane != null && lane.Trunks.Count > 0) { CrashLane.Trunk best = lane.Trunks[0]; float bd = 1e9f; foreach (var t in lane.Trunks) { float d = Vector2.Distance(t.Foot, L.OpenEdge); if (d < bd && d > 14f) { bd = d; best = t; } } var m = (best.Foot + best.Tip) * 0.5f; var tgt = P3(m, 0.3f); Shot($"4_felled_{tag}", StCam(tgt, 8f, P3(L.WakePut.Centre, 0f), 1.7f), tgt, "a felled tree from 8 m, eye height"); yield return null; }
                if (pass == 1) { var mid = L.PathAt(45f, 0f); var tgt = P3(mid, 0f); Shot("5_above_day", tgt + new Vector3(L.Slide.x, 0f, L.Slide.y) * 45f + Vector3.up * 55f, tgt, "from 55 m up"); yield return null; }
            }
            LSay($"RESULT layer 7 seed {T.Seed}: {(laneBad == 0 ? "PASS" : laneBad + " FAILED")}"); Done(laneBad == 0 ? 0 : 1);
        }
        // the far cut: the ground is drawn in full only in a ring round him (128 m). He walks up to the farthest hull on a clear day; the play camera's own height and lens
        static IEnumerator FarCut(CrashWatchRig r, CrashLayout L, System.Func<float, IEnumerator> wait)
        {
            CrashLayout.Put far = null; foreach (var p in L.Puts) if (p.WalkIn && !p.Wake && (far == null || Vector2.Distance(p.Centre, L.Stand) > Vector2.Distance(far.Centre, L.Stand))) far = p; var ds = new[] { 200f, 160f, 130f, 120f, 60f };
            var aim = far.G0 - far.Fwd * (far.GougeM * 0.6f); /* the torn earth itself */ float back0 = CrashLayout.Bearing(-far.Fwd), best = float.MaxValue, brg = 0f; bool high = HasArg("-cwFarHigh"); /* down a slope toward it, over the ground haze */ for (int k = 0; k < 72; k++) { float bad = Mathf.Abs(Mathf.DeltaAngle(k * 5f, back0)) / 30f; /* from behind it, along its own gouge */ if (high) { bad = 0f; foreach (float m in ds) if (m > 100f) { var u0 = aim + CrashLayout.Dir(k * 5f) * m; bad += Mathf.Max(0f, 20f - (T.Gen.Height(u0.x, u0.y) - T.Gen.Height(aim.x, aim.y))) / 4f; } } var d = CrashLayout.Dir(k * 5f); foreach (float m in ds) { var a = aim + d * m; float ya = T.Gen.Height(a.x, a.y) + 1.9f; if (T.Gen.WaterLevel(a.x, a.y) > T.Gen.Height(a.x, a.y)) bad += 3f; float yb = T.Gen.Height(aim.x, aim.y) + 0.4f; for (float u = 6f; u < m - 8f; u += 3f) { var q = Vector2.Lerp(a, aim, u / m); float over = T.Gen.Height(q.x, q.y) - Mathf.Lerp(ya, yb, u / m); if (over > 0f) bad += Mathf.Min(1f, over); } foreach (var p in L.Puts) if (p != far && (p.Inside(a, 4f) || CrashLane.Seg(p.Centre, a, aim) < p.Rad + 6f)) bad += 5f; /* no other piece in the line of sight */ } if (bad < best) { best = bad; brg = k * 5f; } }
            LSay($"  the farthest hull is {far.Name}, {Vector2.Distance(far.Centre, L.Stand):0} m from his wake place; walked up to from bearing {brg:0} (sight fault {best:0.0}); its own gouge {far.GougeM:0} m");
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); int step0 = T.FogStepNow; T.SetFogStep(4); var night = Object.FindAnyObjectByType<GE.Survival.FireScene.NightScene>(); if (night) night.enabled = false; /* it brings the day's snowfall back */ O.Snow.SetWeatherNow(WeatherKind.Clear); yield return wait(12f); LSay($"  FORCED: midday, the weather {O.Snow.Weather.Kind}, the fog step 'the weather's own' (was step {step0})");
            foreach (float m in ds)
            {
                var a = aim + CrashLayout.Dir(brg) * m; O.Move.Place(new Vector3(a.x, T.Gen.Height(a.x, a.y) + 0.6f, a.y), brg + 180f); O.Snow.SetWeatherNow(WeatherKind.Clear); yield return wait(6f); var me = T.Player.transform.position; var h = new Vector3(aim.x, T.Gen.Height(aim.x, aim.y) + 0.3f, aim.y); var back = Flat(me - h).normalized;
                Shot($"{m:000}m_clearday{(high ? "_slope" : "")}", me + back * 3f + Vector3.Cross(Vector3.up, back) * 2.5f + Vector3.up * 2f, h, "the farthest hull"); yield return null;
                // a test view, not his: the ring is round HIM, so from 25 m over him with a long lens it shows whether the torn earth is drawn out there, whatever the haze on the ground
                { var cam = Cam(); float fov0 = cam.fieldOfView; cam.fieldOfView = Mathf.Clamp(2f * Mathf.Atan(22f / m) * Mathf.Rad2Deg, 8f, 45f); Shot($"{m:000}m_clearday{(high ? "_slope" : "")}_longlens", me + Vector3.up * 25f, h, "a test view from 25 m over him, long lens"); cam.fieldOfView = fov0; }
                LSay($"  {O.Snow.Weather.Kind}, {m:0} m: he stands {Flat(me - h).magnitude:0} m from and {me.y - h.y:0} m above the middle of its torn earth; the others: {string.Join(", ", L.Puts.FindAll(p => p.WalkIn && p != far).ConvertAll(p => $"{p.Name} {Vector2.Distance(p.Centre, new Vector2(me.x, me.z)):0} m"))}"); yield return null;
            }
            LSay("RESULT far cut: stills taken");
        }
    }
}
