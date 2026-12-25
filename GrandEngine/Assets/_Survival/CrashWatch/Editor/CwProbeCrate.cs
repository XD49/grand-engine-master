using System.Collections;
using System.Collections.Generic;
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
    // OFFICE-CRATE-1 (Lead 12-25): the snag in the mid hull by DEB_Mid_Crate1 and the seats. Measured, then walked by real keys.
    // Unity.exe -projectPath GrandEngine -executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cw41 -cwSeed N [-cw41Measure]
    // 1. the wreck's place and turn, and every mid part in the wreck's own frame (x across, z along, from the wreck's root)
    // 2. the free ground round the crate at three heights, as a map in the wreck's frame, and the free gap from the crate to each neighbour
    // 3. (not with -cw41Measure) through each gap from both sides by W and the mouse only; held: W on, a side step, a jump, C
    public static partial class CwProbe
    {
        static bool Cw41 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw41") >= 0;
        static Transform Find41(Transform root, string name) { if (!root) return null; if (root.name == name) return root; foreach (Transform c in root) { var f = Find41(c, name); if (f) return f; } return null; }
        static string L41(Transform site, Vector3 w) { var l = site.InverseTransformPoint(w); return $"(across {l.x:+0.00;-0.00}, along {l.z:+0.00;-0.00}, up {l.y:+0.00;-0.00})"; }
        // a point is taken when a thin upright stick at it, from 0.3 m over where he stands to `top`, meets a wreck part (not a bank) or a world thing
        static Collider Taken41(CrashWatchRig r, Vector3 p, float lo, float hi)
        {
            float y = r.StandY(p.x, p.z);
            foreach (var c in Physics.OverlapCapsule(new Vector3(p.x, y + lo, p.z), new Vector3(p.x, y + hi, p.z), 0.02f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (c.transform.IsChildOf(T.Player.transform) || CrashWatchRig.WalkBank(c)) continue;
                if (c.attachedRigidbody && !c.attachedRigidbody.isKinematic) continue;
                if (c.name.Contains("Chunk") || c.name.EndsWith("ground")) continue;
                return c;
            }
            return null;
        }
        static IEnumerator Run41()
        {
            yield return Up6(); var r = CrashWatchRig.I;
            { float t = Time.time; while ((WorldPlayer.I == null || !WorldPlayer.I.Rig || !WorldPlayer.I.Rig.Mix || CrashWatchPatrol.I == null || !CrashWatchPatrol.I.Armed || !r.AxeLaid) && Time.time - t < 240f) yield return null; }
            if (r == null || !r.CrashLaid || WorldPlayer.I == null || !WorldPlayer.I.Rig) { Say($"the crash world did not come up (rig {(r ? "ok" : "none")}, laid {(r && r.CrashLaid)}, player {(WorldPlayer.I ? "ok" : "none")})"); Done(2); yield break; }
            yield return Seconds(4f);
            var site = r.CrashRoot ? (r.CrashRoot.Find("CrashSite_v02") ?? Find41(r.CrashRoot, "CrashSite_v02")) : null;
            var hull = Find41(site, "HULL_Mid"); var crate = Find41(site, "DEB_Mid_Crate1");
            Say($"=== OFFICE-CRATE-1 the mid crate, seed {T.Seed} ===");
            if (!site || !hull || !crate) { Say($"  the wreck parts were not found (site {(site ? "ok" : "none")}, HULL_Mid {(hull ? "ok" : "none")}, DEB_Mid_Crate1 {(crate ? "ok" : "none")})"); Done(2); yield break; }
            var pl = T.Player.transform; var mb = WorldPlayer.I.Rig.Body;
            Say($"  the wreck's root at ({site.position.x:0.00}, {site.position.y:0.00}, {site.position.z:0.00}), turned {site.eulerAngles.y:0.0} deg; the wake spot ({r.SpawnAt.x:0.00}, {r.SpawnAt.z:0.00}) is {L41(site, r.SpawnAt)}");
            Say($"  his place in the hull {L41(site, r.HullBodyAt)} in {r.HullPart}; the wood pile {L41(site, r.PileAt)}; the hull fire {L41(site, r.HullFireAt)}");
            float rad = mb && mb.Spec != null ? mb.Spec.radius : -1f;
            var pcols = pl.GetComponentsInChildren<Collider>().Where(c => !c.isTrigger).Select(c => c is CharacterController cc ? $"CharacterController r {cc.radius:0.00} h {cc.height:0.00}" : c is CapsuleCollider cp ? $"Capsule r {cp.radius:0.00} h {cp.height:0.00}" : $"{c.GetType().Name} {c.bounds.size.x:0.00} x {c.bounds.size.z:0.00}").ToList();
            Say($"  his body: the mover's radius {rad:0.00} m (width {2f * rad:0.00} m); his colliders: {(pcols.Count > 0 ? string.Join("; ", pcols) : "none")}; the way rule's body: 0.30 m radius (0.60 m wide)");
            // every mid part and anything solid within 5 m of the crate
            var near = new List<Collider>();
            foreach (var c in Physics.OverlapSphere(crate.position, 5f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (c.transform.IsChildOf(pl) || c.name.Contains("Chunk") || c.name.EndsWith("ground")) continue;
                if (c.attachedRigidbody && !c.attachedRigidbody.isKinematic) continue; near.Add(c);
            }
            foreach (var c in near.OrderBy(c => (c.bounds.center - crate.position).sqrMagnitude))
            {
                var b = c.bounds; string kind = c is MeshCollider mc ? (mc.convex ? "convex mesh" : "mesh") : c.GetType().Name.Replace("Collider", "");
                Say($"    {(c.transform.parent ? c.transform.parent.name + "/" : "")}{c.name} ({kind}{(CrashWatchRig.WalkBank(c) ? ", a bank he walks on" : "")}): middle {L41(site, b.center)}, box {b.size.x:0.00} x {b.size.z:0.00} m, {b.min.y - r.StandY(b.center.x, b.center.z):+0.00;-0.00} to {b.max.y - r.StandY(b.center.x, b.center.z):+0.00;-0.00} m over where he stands");
            }
            // the free map round the crate, in the wreck's frame, 0.1 m cells, at the knee (0.3-0.6), the chest (0.6-1.3) and the head (1.3-1.8)
            const float cell = 0.1f; const int half = 35; var heights = new[] { (0.30f, 0.60f, "knee"), (0.60f, 1.30f, "chest"), (1.30f, 1.80f, "head") };
            var cl = site.InverseTransformPoint(crate.GetComponentInChildren<Collider>() ? crate.GetComponentInChildren<Collider>().bounds.center : crate.position);
            var any = new bool[(2 * half + 1) * (2 * half + 1)]; var who = new string[any.Length];
            foreach (var (lo, hi, nm) in heights)
            {
                for (int j = -half; j <= half; j++)
                {
                    for (int i = -half; i <= half; i++)
                    {
                        var w = site.TransformPoint(new Vector3(cl.x + i * cell, cl.y, cl.z + j * cell)); var c = Taken41(r, w, lo, hi);
                        int k = (j + half) * (2 * half + 1) + i + half; if (c) { any[k] = true; who[k] ??= c.name; }
                    }
                    if (j % 10 == 0) yield return null;
                }
            }
            // the map: '#' taken at some height, '.' free at all three; letters for the parts
            var letters = new Dictionary<string, char>(); string Letter(string n) { if (!letters.TryGetValue(n, out var ch)) { ch = (char)('A' + letters.Count % 26); letters[n] = ch; } return ch.ToString(); }
            Say($"  the map round the crate's middle {L41(site, site.TransformPoint(cl))}, 0.1 m cells, 7 x 7 m; across to the right, along upward; '.' free from 0.3 to 1.8 m, a letter = the part that takes it, '@' his place, 'P' the pile:");
            var hp = site.InverseTransformPoint(r.HullBodyAt); var pp = site.InverseTransformPoint(r.PileAt);
            for (int j = half; j >= -half; j--)
            {
                var sb = new System.Text.StringBuilder("    |");
                for (int i = -half; i <= half; i++)
                {
                    int k = (j + half) * (2 * half + 1) + i + half; float lx = cl.x + i * cell, lz = cl.z + j * cell;
                    if (Mathf.Abs(lx - hp.x) < 0.06f && Mathf.Abs(lz - hp.z) < 0.06f) sb.Append('@');
                    else if (Mathf.Abs(lx - pp.x) < 0.06f && Mathf.Abs(lz - pp.z) < 0.06f) sb.Append('P');
                    else sb.Append(any[k] ? Letter(who[k]) : ".");
                }
                Say(sb.Append('|').ToString());
            }
            Say("    letters: " + string.Join(", ", letters.Select(kv => $"{kv.Value} = {kv.Key}")));
            // the gaps: from the crate's middle toward each neighbour's middle, the free run between them (all three heights)
            var gaps = new List<(string n, Vector3 mid, Vector3 dir, float width)>();
            var cc0 = crate.GetComponentsInChildren<Collider>(); var cw = cc0.Length > 0 ? cc0[0].bounds.center : crate.position;
            foreach (var c in near)
            {
                if (c.transform.IsChildOf(crate) || CrashWatchRig.WalkBank(c)) continue;
                var to = c.ClosestPoint(cw); if ((to - cw).sqrMagnitude < 0.01f) to = c.bounds.center; var d = Flat(to - cw); float len = d.magnitude; if (len < 0.05f || len > 4f) continue; d /= len;
                float leave = -1f, hit = -1f;
                for (float m = 0f; m <= len + 1.5f; m += 0.02f)
                {
                    var p = cw + d * m; bool taken = false; Collider by = null; foreach (var (lo, hi, _) in heights) { by = Taken41(r, p, lo, hi); if (by) { taken = true; break; } }
                    if (leave < 0f) { if (!taken || (by && !by.transform.IsChildOf(crate))) leave = m; continue; }
                    if (taken) { hit = m; break; }
                }
                if (leave < 0f || hit < 0f) continue; float wdt = hit - leave; var mid = cw + d * ((leave + hit) * 0.5f);
                if (gaps.Any(g => g.n == c.name)) continue;
                gaps.Add((c.name, mid, d, wdt));
                Say($"  the gap from the crate to {c.name}: {wdt:0.00} m free at the knee, chest and head (his body {2f * rad:0.00} m, the way rule's 0.60 m), its middle {L41(site, mid)}; {(wdt < 2f * rad ? "TOO NARROW for him" : wdt < 0.6f ? "wide enough for him, too narrow for the way rule" : "wide enough")}");
            }
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw41Measure") >= 0) { Say($"RESULT cw41 seed {T.Seed}: measured"); Done(0); yield break; }

            // ---- through each gap from both sides, by real keys ----
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); Say("  FORCED: the clock set to 12:00 for the walks (the machines keep off by day)");
            cb30 = Object.FindAnyObjectByType<ColdBody>(); deaths30 = cb30 ? cb30.Deaths : 0; phase30 = "the crate";
            Time.captureFramerate = 30; yield return Seconds(1f); GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            var cam = T.Camera; var mix = WorldPlayer.I.Rig.Mix; int held = 0, passes = 0;
            foreach (var g in gaps.OrderBy(g => g.width).Take(4))
            {
                var across = Vector3.Cross(Vector3.up, g.dir).normalized;
                Vector3 Free(Vector3 from, Vector3 dir) { for (float m = 1.5f; m <= 4f; m += 0.25f) { var p = from + dir * m; bool ok = true; foreach (var (lo, hi, _) in heights) if (Taken41(r, p, lo, hi)) { ok = false; break; } if (ok && r.StandFree(p.x, r.StandY(p.x, p.z), p.z, 1.8f, out _)) return p; } return Vector3.zero; }
                var a = Free(g.mid, across); var b = Free(g.mid, -across);
                if (a == Vector3.zero || b == Vector3.zero) { Say($"  the gap to {g.n}: no free standing spot 1.5-4 m on {(a == Vector3.zero ? "one" : "the other")} side of it; not walked"); continue; }
                foreach (var (from, to, side) in new[] { (a, b, "side 1 to side 2"), (b, a, "side 2 to side 1") })
                {
                    yield return Go32(from, 0.4f, 60f);
                    if (Flat(pl.position - from).magnitude > 0.8f) { Say($"  the gap to {g.n}, {side}: he could not reach the start spot {L41(site, from)} ({go30Why}); not walked"); continue; }
                    yield return GateInput.LookAt(cam, to + Vector3.up * 1.2f, 2f, 200);
                    // straight through: W and the mouse on the far spot, nothing else
                    float t0 = Time.time, heldFor = 0f, stillT = Time.time; Vector3 stillAt = pl.position; string freed = "", touching = ""; int stage = 0; bool through = false;
                    GateInput.Hold(Key.W, true);
                    while (Time.time - t0 < 40f && !Dead30)
                    {
                        Aim30(cam, to + Vector3.up * 1.2f, 30f);
                        var me = pl.position; if (Vector3.Dot(Flat(me - g.mid), Flat(to - from).normalized) > 1.2f) { through = true; break; }
                        if (Flat(me - stillAt).magnitude > 0.3f) { if (stage > 0 && freed == "") freed = stage == 1 ? "W alone, held on" : stage == 2 ? "a side step (A, then D, with W)" : stage == 3 ? "a jump (Space)" : "C"; stillAt = me; stillT = Time.time; }
                        else if (Time.time - stillT > 3f)
                        {
                            if (stage == 0) { held++; touching = string.Join(" | ", Physics.OverlapCapsule(me + Vector3.up * 0.35f, me + Vector3.up * 1.6f, 0.6f, ~0, QueryTriggerInteraction.Ignore).Where(c => !c.transform.IsChildOf(pl) && !c.name.Contains("Chunk")).Select(c => c.name).Distinct()); Say($"    HELD at {L41(site, me)} (world {me.x:0.0}, {me.z:0.0}), {Flat(to - me).magnitude:0.0} m short, touching [{touching}]"); }
                            stage++; stillT = Time.time; stillAt = me; heldFor += 3f;
                            if (stage == 2) { GateInput.Hold(Key.A, true); yield return Seconds(0.8f); GateInput.Hold(Key.A, false); if (Flat(pl.position - me).magnitude < 0.3f) { GateInput.Hold(Key.D, true); yield return Seconds(0.8f); GateInput.Hold(Key.D, false); } }
                            else if (stage == 3) yield return GateInput.Tap(Key.Space);
                            else if (stage == 4) { bool c0 = mix && mix.Crouched; yield return GateInput.Tap(Key.C); yield return Seconds(0.5f); Say($"    C: crouched before {c0}, after {(mix ? mix.Crouched : false)}"); }
                            else if (stage > 4) break;
                        }
                        yield return null;
                    }
                    GateInput.Hold(Key.W, false); yield return Seconds(0.3f); passes++;
                    Say($"  the gap to {g.n} ({g.width:0.00} m), {side}: {(through ? "THROUGH" : "NOT THROUGH")} in {Time.time - t0:0.0} s; {(stage == 0 ? "never held" : $"held {heldFor:0} s or more, " + (freed != "" ? "freed by " + freed : through ? "freed" : "not freed by W, a side step, a jump or C"))}");
                }
            }
            GateInput.End();
            Say($"RESULT cw41 seed {T.Seed}: measured; {passes} walks, held {held} times");
            Done(0);
        }
    }
}
