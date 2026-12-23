using System.Collections;
using System.Collections.Generic;
using GE.Survival.Camp;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.LoopScene.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // SOLDIERS-GROUND (Lead's grant 12-23): the frozen soldiers on their ground with the crash OFF. -cw23 -cwSeed N, with -cwOldCamp for the
    // other world (the old camp at the world's middle). He is stood by every one of them; all that Lay made is measured (soldiers, dead
    // fire rings, charred logs). HOLD-Q: the armful laid on a crash fire by a held Q (called from cw22's wood words).
    public static partial class CwProbe
    {
        static bool Cw23 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw23") >= 0;
        static bool OldCamp => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwOldCamp") >= 0;
        static IEnumerator Run23()
        {
            fails22 = 0; float t0 = Time.time; while ((T == null || !T.Ready || O == null || !O.Ready || W == null || !W.Ready || N == null || !N.Done || FrozenDead.I == null || FrozenDead.I.Bodies.Count == 0) && Time.time - t0 < 240f) yield return null;
            var fd = FrozenDead.I; if (!fd || fd.Bodies.Count == 0) { Say("no frozen soldiers came"); Done(2); yield break; }
            var cb = Object.FindAnyObjectByType<ColdBody>(); var pt = O.Valley.Player.transform; var sp = pt.position; var root = fd.Bodies[0].Root.parent;
            Say($"=== SOLDIERS-GROUND, {(OldCamp ? "the OLD CAMP" : "the new start site")}, seed {T.Seed}, the crash off ===");
            Check22(T.Settings.startSiteOn != OldCamp && CrashWatchRig.I == null, $"the world asked for: start site {(T.Settings.startSiteOn ? "new" : "old")}, no crash");
            // at once, before he has gone anywhere: how far the laid height was from the land (what hung in the air before)
            var y0 = new Dictionary<Transform, float>(); foreach (Transform c in root) y0[c] = c.position.y; int far = 0, edge = 0; float worstEdge = 0f;
            foreach (var b in fd.Bodies) if (!T.Ground.Contains(b.At.x, b.At.z)) { far++; float d = T.Ground.SurfaceHeight(b.At.x, b.At.z) - T.Gen.Height(b.At.x, b.At.z); if (Mathf.Abs(d) > 1.5f) { edge++; worstEdge = Mathf.Max(worstEdge, Mathf.Abs(d)); } }
            Say($"      {fd.Bodies.Count} soldiers, {far} of them past the loaded ground; there the old height was over 1.5 m wrong for {edge} (worst {worstEdge:0.0} m)");
            float worstSnow = 0f; int n = 0, not = 0, shown = 0; string bad = ""; foreach (Transform c in root) if (c.gameObject.activeSelf && !T.Ground.Contains(c.position.x, c.position.z)) shown++;
            Check22(shown == 0 && fd.Waiting >= far, $"nothing is shown where the ground is not loaded yet ({fd.Waiting} things wait for their ground)");
            foreach (Transform c in new List<Transform>(Kids(root)))
            {
                var at = c.position; float t = Time.time, ok = -1f;
                while (Time.time - t < 25f && (ok < 0f || Time.time - ok < 1.2f)) { bool there = T.Ground.Contains(at.x, at.z); var q = at + Vector3.right * 1.5f; q.y = there ? T.Ground.SurfaceHeight(q.x, q.z) + 0.05f : at.y + 0.3f; if (Flat(pt.position - q).magnitude > 20f || !there) O.Move.Place(q, 0f); if (cb) { cb.Warmth = 100f; cb.Health = 100f; } bool hit = there && Physics.Raycast(q + Vector3.up * 1.5f, Vector3.down, 3f, ~0, QueryTriggerInteraction.Ignore); if (!hit) ok = -1f; else if (ok < 0f) ok = Time.time; yield return null; }
                if (ok >= 0f && !c.gameObject.activeSelf) { float tw = Time.time; while (!c.gameObject.activeSelf && Time.time - tw < 2f) yield return null; }
                if (ok < 0f || !c.gameObject.activeSelf) { not++; bad += $"{c.name} at {Flat(at - sp).magnitude:0} m: its ground did not come or it is not shown; "; continue; }
                float d = Mathf.Abs(c.position.y - T.Ground.SurfaceHeight(c.position.x, c.position.z)); n++; if (d > 0.6f) { not++; bad += $"{c.name} at {Flat(at - sp).magnitude:0} m: {d:0.00} m; "; } worstSnow = Mathf.Max(worstSnow, d);
            }
            Check22(not == 0, $"all {n} things laid (soldiers, rings, logs) lie on their ground, the worst {worstSnow:0.00} m off; {fd.Grounded} moves made{(bad != "" ? "; NOT: " + bad : "")}");
            float atOff = 0f; foreach (var b in fd.Bodies) atOff = Mathf.Max(atOff, Mathf.Abs(b.At.y - b.Root.position.y)); Check22(atOff < 0.01f, "where the game looks for him is where he lies");
            int g0 = fd.Grounded; O.Move.Place(sp, 0f); { float t = Time.time; while (Time.time - t < 5f) { if (cb) { cb.Warmth = 100f; cb.Health = 100f; } yield return null; } } Check22(fd.Grounded == g0, "back at the start: nothing is moved again");
            Say($"RESULT cw23 seed {T.Seed}{(OldCamp ? " old camp" : "")}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1);
        }
        static IEnumerable<Transform> Kids(Transform r) { foreach (Transform c in r) yield return c; }

        // a held Q with four sticks: from the edge of the old 1.6 m, then at a fire whose middle has burnt out to bare snow
        static IEnumerator Armful22(CrashWatchRig r, ColdBody cb, WoodFireRig wf, Vector3 stand, float yaw, Vector3 at0, System.Action<Vector3> look)
        {
            foreach (string kind in new[] { "edge", "bare middle" })
            {
                var keep = new List<(WoodPiece p, WoodSeg[] s)>(); foreach (var q in wf.W.Pieces) keep.Add((q, (WoodSeg[])q.S.Clone()));
                void Tick() { cb.Warmth = 100f; cb.Health = 100f; In5.Tick(); }
                O.Move.Place(stand, yaw); var sticks = new List<WoodPiece>(); bool took = true;
                for (int k = 0; k < 4; k++)
                {
                    var a = stand - Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * (0.7f + 0.15f * k); var p = wf.W.Make("stick", 0.1f, a, a + Vector3.right * 0.7f); wf.W.Pieces.Add(p); wf.PlaceAt(p, a, Quaternion.Euler(0f, yaw, 0f) * Vector3.right);
                    float t = Time.time; while (Time.time - t < 0.4f) { Tick(); yield return null; } took &= wf.TakeIntoHand(p); sticks.Add(p);
                }
                WoodGroup g = null; foreach (var q in wf.W.Groups) if (!q.Held && q.Kw > 0f && (g == null || Flat(q.At - at0).magnitude < Flat(g.At - at0).magnitude)) g = q; if (g == null) { Check22(false, "no fire counted: the armful was not tried"); yield break; } var mid = g.At;
                if (kind == "bare middle") { foreach (var q in wf.W.Pieces) if (!q.Held) for (int k = 0; k < q.S.Length; k++) if (Flat(q.S[k].At - mid).magnitude < 0.3f) { var s = q.S[k]; s.S = SegState.Ash; s.Kg = 0f; s.Kw = 0f; s.Heat = 0f; q.S[k] = s; } }
                var tgt = mid; float near = 0f;
                if (kind == "edge") for (int a = 0; a < 24; a++) { var q = mid + Quaternion.Euler(0f, a * 15f, 0f) * Vector3.forward * 1.3f; q.y = T.Ground.SurfaceHeight(q.x, q.z); if (Flat(q - stand).magnitude < 0.8f) continue; for (int k = 0; k < 4; k++) { look(q); Tick(); yield return null; } near = r.HotNear(sticks[0], out _); if (near > 0.85f && near < 3f && Flat(mid - wf.AimPoint).magnitude < 1.5f) { tgt = q; break; } }
                { float t = Time.time; while (Time.time - t < 1f) { look(tgt); Tick(); yield return null; } }
                near = r.HotNear(sticks[0], out _); float reach = Flat(mid - wf.AimPoint).magnitude; int had = wf.Hands.Count; string before = wf.LastSay, said = "";
                In5.Hold(Key.Q, true); { float t = Time.time; while (Time.time - t < 0.8f) { look(tgt); Tick(); if (said == "" && wf.LastSay.Contains("armful") && wf.LastSay != before) said = wf.LastSay; yield return null; } } In5.Hold(Key.Q, false);
                float lit = -1f, t1 = Time.time, gap = 9f; while (Time.time - t1 < 45f && lit < 0f) { foreach (var p in sticks) if (p.AnyBurning) lit = Time.time - t1; if (Time.time - t1 > 2f && gap > 8f) foreach (var p in sticks) gap = Mathf.Min(gap, wf.HotGap(p)); Tick(); yield return null; }
                if (gap > 8f) foreach (var p in sticks) if (wf.W.Pieces.Contains(p)) gap = Mathf.Min(gap, wf.HotGap(p));
                bool onW = said.Contains("on the fire"); Check22(took && had == 4 && wf.Hands.Count == 0 && said != "" && onW == (lit >= 0f) && onW, $"hold Q, four sticks, {(kind == "edge" ? "from the edge of the 1.6 m" : "the fire's middle burnt out")}: crosshair {near * 100f:0} cm from hot wood, {reach:0.0} m from the middle; the game said: \"{said}\"; the nearest stick {gap * 100f:0} cm from hot wood; {(lit >= 0f ? $"caught after {lit:0.0} s" : "did not catch")}");
                foreach (var p in sticks) wf.W.Pieces.Remove(p); foreach (var (p, s) in keep) if (wf.W.Pieces.Contains(p)) System.Array.Copy(s, p.S, s.Length); { float t = Time.time; while (Time.time - t < 0.5f) { Tick(); yield return null; } }
            }
        }
    }
}
