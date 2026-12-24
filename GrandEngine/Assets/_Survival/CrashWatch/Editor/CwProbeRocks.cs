using System.Collections;
using System.Collections.Generic;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.WatchGaze;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // ART-ROCK-1: the seven cover rocks in the crash world against the gaze's own sight check. -cw28 -cwSeed N.
    // Standing and crouching are FORCED by the gate (GazeRig.CrouchForce): the crash world's body has no crouch key today.
    public static partial class CwProbe
    {
        static bool Cw28 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw28") >= 0;
        static IEnumerator Run28()
        {
            fails22 = 0; yield return Up6(); var r = CrashWatchRig.I; var g = GazeRig.I;
            { float t = Time.time; while ((g == null || !g.Ready) && Time.time - t < 60f) { g = GazeRig.I; yield return null; } }
            if (T == null || r == null || !r.CrashLaid || g == null || !g.Ready || !g.Calls) { Say("the gaze did not come up"); Done(2); yield break; }
            { float t = Time.time; while (CrashWatchRocks.Rocks.Count == 0 && CrashWatchRocks.Note == "" && Time.time - t < 30f) yield return null; }
            var cb = Object.FindAnyObjectByType<ColdBody>(); var pt = O.Valley.Player.transform; var sp = r.SpawnAt; var S = g.S; pre = $"rock_seed{seed}_";
            int locked = 0; g.OnLocked += () => locked++;
            void Keep() { if (cb) { cb.Warmth = 100f; cb.Health = 100f; } }
            IEnumerator Wait(float s) { float until = Time.time + s; while (Time.time < until) { Keep(); yield return null; } }
            IEnumerator Until(System.Func<bool> ok, float max) { float until = Time.time + max; while (Time.time < until && !ok()) { Keep(); yield return null; } }
            var toEye = Flat(r.EyeAt - sp).normalized; var side = new Vector3(-toEye.z, 0f, toEye.x);
            float down = Mathf.Atan2(r.EyeAt.y - sp.y, Flat(r.EyeAt - sp).magnitude) * Mathf.Rad2Deg;
            Say($"=== ART-ROCK-1 by LD-ROCK-1, seed {T.Seed}: {CrashWatchRocks.Groups.Count} groups, {CrashWatchRocks.Rocks.Count} rocks laid; the eye looks down at {down:0} degrees; standing and crouching are FORCED by the gate (points 1.6/0.9 m and {S.crouchHeadM:0.0}/{S.crouchBodyM:0.0} m) ===");
            if (CrashWatchRocks.Note != "") Say("      " + CrashWatchRocks.Note);
            // ---- the rule's own limits, measured on what was laid ----
            {
                var G = CrashWatchRocks.Groups; int[] kinds = new int[3]; float nearStart = 1e9f, nearPair = 1e9f, steep = 0f; int unseen = 0, half80 = 0;
                for (int a = 0; a < G.Count; a++)
                {
                    kinds[G[a].Kind]++; nearStart = Mathf.Min(nearStart, Flat(G[a].Spot - sp).magnitude); steep = Mathf.Max(steep, CrashWatchRocks.SlopeDeg(r, G[a].Spot.x, G[a].Spot.z)); if (!CrashWatchRocks.LandSeen(r, G[a].Spot.x, G[a].Spot.z)) unseen++;
                    float nn = 1e9f; for (int b2 = 0; b2 < G.Count; b2++) if (b2 != a) nn = Mathf.Min(nn, Flat(G[a].Spot - G[b2].Spot).magnitude); nearPair = Mathf.Min(nearPair, nn); if (nn <= 80f) half80++;
                }
                Say($"  groups: {kinds[0]} Lone rock, {kinds[1]} Two stones, {kinds[2]} Long wall; nearest to the start {nearStart:0} m; nearest two groups {nearPair:0} m apart; {half80} of {G.Count} have a neighbour within 80 m; steepest spot {steep:0} degrees");
                Check22(G.Count >= 3 && kinds[0] > 0 && kinds[1] > 0 && kinds[2] > 0, $"groups of all three kinds were laid ({G.Count} groups)");
                Check22(nearStart > r.S.coverRockStartM, $"no group within {r.S.coverRockStartM:0} m of the start (nearest {nearStart:0} m)");
                Check22(nearPair >= r.S.coverRockSpaceM, $"no two groups nearer than {r.S.coverRockSpaceM:0} m (nearest {nearPair:0} m)");
                Check22(steep <= 25f && unseen == 0, $"every group stands on 25 degrees or less ({steep:0}) where the Watcher sees the land ({unseen} not seen)");
                // the sled road: none exists in the crash world. The marked band on the snow near the crash is measured against instead, if the game can name it
                Say("  the sled road: the crash world has no sled road, so the rule's 12 m limit is NOT applied and NOT checked");
            }
            // the gate runs on the nearest group of each kind (a run on every rock would take an hour)
            var gate = new List<Transform>(); for (int kd = 0; kd < 3; kd++) { CrashWatchRocks.Group best = null; foreach (var gg in CrashWatchRocks.Groups) if (gg.Kind == kd && (best == null || Flat(gg.Spot - sp).sqrMagnitude < Flat(best.Spot - sp).sqrMagnitude)) best = gg; if (best != null) { Say($"  the gate's {CrashWatchRocks.KindName[kd]}: {Flat(best.Spot - sp).magnitude:0} m from the wake spot"); gate.AddRange(best.Rocks); } }
            Check22(CrashWatchRocks.Drifts == CrashWatchRocks.Rocks.Count, $"a drift lies at the foot of every rock ({CrashWatchRocks.Drifts} of {CrashWatchRocks.Rocks.Count})");
            var shots = new List<(string name, Vector3 at, Vector3 hide, string how, Vector3 toEye, float down)>();
            foreach (var rock in gate)
            {
                var mc = rock.GetComponentInChildren<MeshCollider>(); var b = mc.bounds; var c = b.center; float dist = Flat(c - sp).magnitude; toEye = Flat(r.EyeAt - c).normalized; side = new Vector3(-toEye.z, 0f, toEye.x); down = Mathf.Atan2(r.EyeAt.y - c.y, Flat(r.EyeAt - c).magnitude) * Mathf.Rad2Deg;
                bool Free(Vector3 q) { foreach (var o in Physics.OverlapCapsule(q + Vector3.up * 0.45f, q + Vector3.up * 1.5f, 0.3f, ~0, QueryTriggerInteraction.Ignore)) if (!o.name.StartsWith("Chunk") && !o.name.EndsWith(" drift") && !o.transform.IsChildOf(pt)) return false; return true; }
                int cells = 0, hidS = 0, hidC = 0, under = 0, underSeenS = 0, underSeenC = 0, seenFront = 0, seenBack = 0, seenLowRoof = 0; Vector3 bestS = c, bestC = c; bool gotS = false, gotC = false; const float cell = 0.5f;
                // GATEFIX-1: every cell is kept; a hiding place must have all 8 neighbours hidden too (or no room to stand there), so a small slip
                // or a few cm of height cannot show him. Nearest-the-middle first, as before
                var gfFree = new HashSet<(int, int)>(); var gfS = new Dictionary<(int, int), (Vector3 q, float d)>(); var gfC = new Dictionary<(int, int), (Vector3 q, float d)>();
                for (float u = -1f; u <= 8f; u += cell) for (float v = -5f; v <= 5f; v += cell)
                {
                    var q = c - toEye * u + side * v; q.y = r.GroundY(q.x, q.z); if (!Free(q)) continue; cells++; var key = (Mathf.RoundToInt((u + 1f) / cell), Mathf.RoundToInt((v + 5f) / cell)); gfFree.Add(key);
                    GazeRig.CrouchForce = 0; bool hs = !g.SightFree(q); GazeRig.CrouchForce = 1; bool hc = !g.SightFree(q);
                    float d = Mathf.Abs(v) + u * 0.3f; if (hs) { hidS++; gfS[key] = (q, d); } if (hc) { hidC++; gfC[key] = (q, d); }
                }
                List<Vector3> GfSafe(Dictionary<(int, int), (Vector3 q, float d)> hid)
                {
                    var l = new List<(Vector3 q, float d)>();
                    foreach (var kv in hid) { bool all = true; for (int du = -1; du <= 1 && all; du++) for (int dv = -1; dv <= 1 && all; dv++) { var n = (kv.Key.Item1 + du, kv.Key.Item2 + dv); if (gfFree.Contains(n) && !hid.ContainsKey(n)) all = false; } if (all) l.Add(kv.Value); }
                    l.Sort((a2, b2) => a2.d.CompareTo(b2.d)); var o = new List<Vector3>(); foreach (var x in l) o.Add(x.q); return o;
                }
                var safeS = GfSafe(gfS); var safeC = GfSafe(gfC);
                gotS = safeS.Count > 0; gotC = safeC.Count > 0; if (gotS) bestS = safeS[0]; if (gotC) bestC = safeC[0];
                Say($"      {rock.name}: hidden cells with all neighbours hidden too: standing {safeS.Count} of {gfS.Count}, crouching {safeC.Count} of {gfC.Count}");
                // pressed under an overhang: rock overhead, room for a body against it (a finer grid, a thin body)
                for (float x = b.min.x - 0.5f; x <= b.max.x + 0.5f; x += 0.25f) for (float z = b.min.z - 0.5f; z <= b.max.z + 0.5f; z += 0.25f)
                {
                    var q = new Vector3(x, r.GroundY(x, z), z); bool roof = false; foreach (var hit in Physics.RaycastAll(q + Vector3.up * 0.2f, Vector3.up, 5f)) if (hit.collider.transform.IsChildOf(rock)) roof = true; if (!roof) continue;
                    bool room = true; foreach (var o in Physics.OverlapCapsule(q + Vector3.up * 0.4f, q + Vector3.up * 1.0f, 0.15f, ~0, QueryTriggerInteraction.Ignore)) if (o.transform.IsChildOf(rock)) room = false; if (!room) continue;
                    under++; GazeRig.CrouchForce = 0; bool seenS = g.SightFree(q); if (seenS) underSeenS++; GazeRig.CrouchForce = 1; if (g.SightFree(q)) underSeenC++;
                    if (seenS) { float roofH = 9f; foreach (var hit in Physics.RaycastAll(q + Vector3.up * 0.2f, Vector3.up, 5f)) if (hit.collider.transform.IsChildOf(rock)) roofH = Mathf.Min(roofH, hit.distance + 0.2f); if (Vector3.Dot(q - c, toEye) > 0f) seenFront++; else seenBack++; if (roofH < 1.6f) seenLowRoof++; }
                }
                GazeRig.CrouchForce = -1;
                Say($"  {rock.name}: {dist:0} m from the wake spot; shows {b.max.y - r.GroundY(c.x, c.z):0.0} m over the snow; hidden ground behind it: standing {hidS * cell * cell:0.0} m2, crouching {hidC * cell * cell:0.0} m2; under its overhang {under * 0.0625f:0.0} m2 with room for a body, seen there standing on {underSeenS * 0.0625f:0.0} m2, crouching on {underSeenC * 0.0625f:0.0} m2");
                if (underSeenS > 0) Say($"      seen under the overhang: {seenFront * 0.0625f:0.0} m2 on the Watcher's side of the rock, {seenBack * 0.0625f:0.0} m2 on the far side; the rock over him is lower than his head (1.6 m) on {seenLowRoof * 0.0625f:0.0} m2");
                bool big = !rock.name.Contains("Low") && !rock.name.EndsWith("_E"); bool crouchRun = !gotS && gotC;
                if (big) Check22(gotS, $"{rock.name}: a standing man has a hidden place behind it (with all its neighbours hidden too)");
                if (rock.name == "CoverRock_A" || rock.name == "CoverRock_B") Say($"  FOR ART (not in the Lead's gate): {rock.name}, pressed under its overhang: {(underSeenS == 0 ? "not seen anywhere" : "SEEN on " + (underSeenS * 0.0625f).ToString("0.0") + " m2")} of {under * 0.0625f:0.0} m2 tried, standing");
                shots.Add((rock.name, c, gotS ? bestS : gotC ? bestC : c - toEye * 3f, gotS ? "he stands at its best hidden place" : gotC ? "he stands where only a CROUCHING man is hidden (the body cannot crouch here; a standing man has no hidden place)" : "he stands 3 m behind it; nobody is hidden there", toEye, down));
                if (!gotS && gfS.Count > 0) Say($"      {rock.name}: NO SAFE STANDING PLACE ({gfS.Count} hidden standing cells, none with all its neighbours hidden): the standing case is not tested here (its own result, not a pass)");
                if (!gotS && !gotC) { Say($"      {rock.name}: NO SAFE HIDDEN PLACE (no hidden cell with all its neighbours hidden), standing or crouching: no run with the gaze (its own result, not a pass)"); continue; }
                // ---- the real gaze: called to him behind the rock, then he steps out ----
                var hide = gotS ? bestS : bestC; GazeRig.CrouchForce = crouchRun ? 1 : 0; float yaw = Mathf.Atan2(toEye.x, toEye.z) * Mathf.Rad2Deg;
                if (g.Found) g.LetGo(); yield return Until(() => g.State == GazeState.Wandering, 60f);
                // GATEFIX-1: placed, settled 1 s, then tested where his feet really are with the game's own check; the next safe cell if he shows
                bool gfHid = false; int gfTried = 0, gfShown = 0; var gfList = crouchRun ? safeC : safeS; foreach (var cand in gfList) { if (gfTried >= 6) break; gfTried++; O.Move.Place(cand, yaw); yield return Wait(1f); if (!g.SightFree(pt.position)) { hide = cand; gfHid = true; break; } gfShown++; }
                Say($"      {rock.name}, {(crouchRun ? "crouching" : "standing")}: safe places tried {gfTried} (of {gfList.Count} on the grid), {gfShown} of them showed him where his feet settled{(gfHid ? $", the {gfTried}th hid him" : ", none hid him")}");
                if (!gfHid) { Check22(false, $"{rock.name}, {(crouchRun ? "crouching (forced)" : "standing")}: NO SAFE HIDDEN PLACE once he stands there: in {gfTried} safe cells the game's check sees him where his feet settle"); GazeRig.CrouchForce = -1; continue; }
                Say($"      {rock.name}: he settled at {Flat(pt.position - c).magnitude:0.0} m from the rock's middle, his feet {pt.position.y - r.GroundY(pt.position.x, pt.position.z):+0.00;-0.00} m from the ground the grid tests; hidden by the game's check there");
                int l0 = locked; bool beat = g.Calls.Beat(pt.position); yield return Until(() => g.Found, 40f); yield return Wait(S.relockS + 2f);
                bool stayedHidden = locked == l0 && g.State != GazeState.Locked; var st = g.State; float slid = Flat(pt.position - hide).magnitude;
                Vector3 outAt = hide; bool gotOut = false; for (float k = 4f; k <= 14f && !gotOut; k += 1f) foreach (var sg in new[] { 1f, -1f }) { var q = hide + side * sg * k; q.y = r.GroundY(q.x, q.z); if (Free(q) && g.SightFree(q)) { outAt = q; gotOut = true; break; } }
                O.Move.Place(outAt, yaw); yield return Wait(0.3f); if (g.Free) g.Calls.Beat(pt.position); float t0 = Time.time; yield return Until(() => g.State == GazeState.Locked, 30f); bool lockedOut = g.State == GazeState.Locked;
                string how = crouchRun ? "crouching (forced)" : "standing";
                Check22(beat && stayedHidden && gotOut && lockedOut, $"{rock.name}, {how}: called to him behind the rock it settles and does not lock ({st}; he moved {slid:0.0} m from his place while he waited); {Flat(outAt - hide).magnitude:0} m out to the side it locks after {Time.time - t0:0.0} s");
                GazeRig.CrouchForce = -1; g.LetGo(); yield return Wait(0.5f);
            }
            // ---- stills: the world's own light first, then noon (the hour SET) ----
            if (g.Found) g.LetGo(); GE.Survival.WatchGaze.GazeRig.CrouchForce = -1;
            foreach (var (name, at, hide, how, te, dn) in shots) { toEye = te; side = new Vector3(-te.z, 0f, te.x); O.Move.Place(hide, 0f); yield return Wait(0.4f); Shot(name + "_own_light", at - toEye * 9f + side * 7f + Vector3.up * 3f, at + Vector3.up * 1.2f, $"{name} in the world's own light (the crash night, nothing forced but his place): from behind, {how}"); yield return null; }
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); yield return Wait(6f);
            foreach (var (name, at, hide, how, te, dn) in shots)
            {
                toEye = te; side = new Vector3(-te.z, 0f, te.x); down = dn;
                O.Move.Place(hide, 0f); yield return Wait(0.4f);
                Shot(name + "_noon_behind", at - toEye * 9f + side * 7f + Vector3.up * 3f, at + Vector3.up * 1.2f, $"FORCED: the hour is set to 12:00. {name} from behind, {how}"); yield return null;
                Shot(name + "_noon_watcher_side", at + toEye * 12f + Vector3.up * (12f * Mathf.Tan(down * Mathf.Deg2Rad)), at + Vector3.up * 1f, $"FORCED: the hour is set to 12:00. {name} from the Watcher's side, along its own line of sight, 12 m off"); yield return null;
            }
            // ---- OFFICE-TRACE-1: CoverRock_Low_B from the Watcher's real eye, the body painted bright (after every check: nothing checked is changed) ----
            foreach (var (name, at, hide, how, te, dn) in shots)
            {
                if (name != "CoverRock_Low_B") continue;
                O.Move.Place(hide, 0f); yield return Wait(0.4f);
                foreach (var line in ($"TRACE {name} at its hidden place ({how}): his feet {TrV(pt.position)}, the place {TrV(hide)}; the eye {TrV(r.EyeAt)} ({Vector3.Distance(r.EyeAt, pt.position):0} m)\n          the sight check aims at {(g.IsCrouched ? $"{S.crouchHeadM:0.00} and {S.crouchBodyM:0.00}" : "1.60 and 0.90")} m over his feet (GazeRig.SightFree):{TrSight(g, r, pt)}").Split('\n')) Say(line);
                var cam = Cam(); float fov0 = cam.fieldOfView, far0 = cam.farClipPlane, near0 = cam.nearClipPlane;
                var sh = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color"); var hot = new Material(sh); hot.color = Color.magenta; if (hot.HasProperty("_BaseColor")) hot.SetColor("_BaseColor", Color.magenta);
                var rends = pt.GetComponentsInChildren<Renderer>(); var mats0 = new Material[rends.Length][]; for (int i = 0; i < rends.Length; i++) { mats0[i] = rends[i].sharedMaterials; var m = new Material[mats0[i].Length]; for (int k = 0; k < m.Length; k++) m[k] = hot; rends[i].sharedMaterials = m; }
                var aim = pt.position + Vector3.up * 1.2f; float dEye = Vector3.Distance(r.EyeAt, aim);
                cam.farClipPlane = dEye + 50f; cam.nearClipPlane = 1f; cam.fieldOfView = 2f * Mathf.Atan(2.5f / dEye) * Mathf.Rad2Deg;
                Shot(name + "_TRACE_from_the_eye", r.EyeAt, aim, $"FORCED: the hour is set to 12:00, his body painted magenta. {name} from the Watcher's real eye, {dEye:0} m off, a 5 m wide view (fog as the world has it)"); yield return null;
                var dir = (r.EyeAt - aim).normalized; cam.nearClipPlane = 0.1f; cam.farClipPlane = far0; cam.fieldOfView = 2f * Mathf.Atan(2.5f / 30f) * Mathf.Rad2Deg;
                Shot(name + "_TRACE_eye_line_30m", aim + dir * 30f, aim, $"FORCED: the hour is set to 12:00, his body painted magenta. {name} on the eye's own line 30 m from him, a 5 m wide view"); yield return null;
                cam.fieldOfView = 2f * Mathf.Atan(1.2f / 30f) * Mathf.Rad2Deg;
                Shot(name + "_TRACE_eye_line_30m_zoom", aim + dir * 30f, aim, $"FORCED: the hour is set to 12:00, his body painted magenta. {name} on the eye's own line 30 m from him, a 2.4 m wide view"); yield return null;
                cam.fieldOfView = fov0; cam.farClipPlane = far0; cam.nearClipPlane = near0; for (int i = 0; i < rends.Length; i++) rends[i].sharedMaterials = mats0[i]; Object.DestroyImmediate(hot);
            }
            Say($"RESULT cw28 seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1);
        }
    }
}
