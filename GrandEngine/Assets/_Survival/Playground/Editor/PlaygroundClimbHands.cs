using System.Collections;
using System.Collections.Generic;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace GE.Survival.Playground.EditorTools
{
    // ANIM-2d: the scramble in the gate (section 6) and the real-key pass (section 7).
    //   A limb MixBody says it holds must stay where it came down: its slide = how far the shown bone moves from where it was 16 frames after it came down, till it is let go (limit 5 cm).
    //   Also per run: the most any hand, toe or the head moves in a frame, head and hips in the real camera's picture, bones under the surface, the rifle on his back before the hands go down,
    //   his speed against the move rules' hands speed for the slope, stamina spent.
    public static partial class PlaygroundClimb
    {
        sealed class HandsMeas
        {
            readonly PlaygroundHost h; readonly LedgeFind.Query q; readonly Transform[] limb = new Transform[4], body; readonly Transform head, hips; readonly string[] bodyName = { "hips", "head", "left knee", "right knee", "left elbow", "right elbow" };
            readonly Vector3[] prev = new Vector3[5], refAt = new Vector3[4]; readonly int[] heldF = new int[4]; bool have; int plants0, pulled0;
            public readonly float[] Slide = new float[4], HeldS = new float[4], PartHeld = new float[2], GapLo = { 9f, 9f, 9f, 9f }, GapHi = { -9f, -9f, -9f, -9f }; public static readonly string[] Name = { "left hand", "right hand", "left toe", "right toe" };
            public float WallS; public readonly FreeClimber Free = Object.FindAnyObjectByType<FreeClimber>(); public bool FreeOn => Free && Free.enabled; /* ONE-1: with the free climb on, a slope from 42 degrees is climbed by it, not crawled: seconds on it */ public float T, OnS, PartS, OutS, Jump, HeadJump, RifleEarly, Under = 9f, Along, MaxLayer, MaxSlope, HipsY = 9f, EnterS = -1f, ExitS = -1f, RulesS, Stamina0, Cap = 1f; public string JumpAt = "", UnderAt = "", Dbg = ""; string dbgPrev = ""; int dbgN; float onAt = -1f, offAt = -1f; bool wasOn; int n; public float Dist; Vector3 last; public int Plants, Pulled;
            public HandsMeas(PlaygroundHost host)
            {
                h = host; var a = h.Mix.Anim; q = h.Climber.Query(); for (int i = 0; i < 4; i++) limb[i] = h.Mix.HandsBone(i); head = a.GetBoneTransform(HumanBodyBones.Head); hips = a.GetBoneTransform(HumanBodyBones.Hips);
                body = new[] { hips, head, a.GetBoneTransform(HumanBodyBones.LeftLowerLeg), a.GetBoneTransform(HumanBodyBones.RightLowerLeg), a.GetBoneTransform(HumanBodyBones.LeftLowerArm), a.GetBoneTransform(HumanBodyBones.RightLowerArm) };
                plants0 = h.Mix.HandsPlants; pulled0 = h.Mix.HandsPulled; Stamina0 = h.Body ? h.Body.StaminaSpent : 0f; last = h.Player.transform.position;
            }
            float Over(Vector3 p) => LedgeFind.Ray(q, p + Vector3.up * 0.7f, Vector3.down, 1.8f, out var hit) ? Vector3.Dot(p - hit.point, hit.normal) : 9f;
            public void Step()
            {
                float dt = Time.deltaTime; T += dt; if (FreeOn && Free.OnWall) WallS += dt; var M = h.Mix; var cam = h.Camera.Cam; bool on = M.OnHands; MaxLayer = Mathf.Max(MaxLayer, M.HandsLayerW); MaxSlope = Mathf.Max(MaxSlope, h.Climber.SlopeDeg); Cap = Mathf.Min(Cap, h.Climber.HandsCap);
                for (int i = 0; i < 5; i++) { var p = i < 4 ? limb[i].position : head.position; if (have) { float d = (p - prev[i]).magnitude * 100f; if (i == 4) HeadJump = Mathf.Max(HeadJump, d); if (d > Jump) { Jump = d; JumpAt = $"{(i < 4 ? Name[i] : "head")} at {T:0.00} s"; } if (d > 15f && dbgN < 3) { dbgN++; Dbg += $"\n      {(i < 4 ? Name[i] : "head")} {d:0.0} cm at {T:0.00} s | before: {dbgPrev} | after: {M.HandsDbg}"; } } prev[i] = p; }
                have = true; dbgPrev = M.HandsDbg;
                bool In(Vector3 p) { var v = cam.WorldToViewportPoint(p); return v.z > 0.05f && v.x > 0f && v.x < 1f && v.y > 0f && v.y < 1f; }
                if (!In(head.position) || !In(hips.position)) OutS += dt; if (M.HandsLayerW > 0.5f) HipsY = Mathf.Min(HipsY, cam.WorldToViewportPoint(hips.position).y);
                if (M.HandsLayerW > 0.3f && M.RifleOn && M.StowW < 0.9f && on) RifleEarly += dt; // going down onto his hands with the rifle still coming round
                if (on && !wasOn) { onAt = T; offAt = -1f; } if (!on && wasOn) offAt = T; wasOn = on;
                bool allDown = M.HandsDown(0) && M.HandsDown(1) && M.HandsDown(2) && M.HandsDown(3);
                if (onAt >= 0f && EnterS < 0f && M.HandsLayerW >= 0.95f) EnterS = T - onAt;
                if (offAt >= 0f && ExitS < 0f && M.HandsLayerW <= 0.001f && M.StowW <= 0.001f) ExitS = T - offAt;
                var wp = h.Player.transform.position; Dist += (wp - last).magnitude; last = wp;
                if (M.HandsLayerW >= 0.25f && M.HandsLayerW < 0.95f) PartS += dt;
                if (M.HandsLayerW >= 0.95f)
                {
                    OnS += dt; Along += h.Player.FlatVelocity.magnitude; n++;
                    for (int i = 0; i < body.Length; i++) { if (!body[i]) continue; float o = Over(body[i].position); if (o < Under) { Under = o; UnderAt = $"{bodyName[i]} at {T:0.00} s"; } }
                }
                for (int i = 0; i < 4; i++)
                {
                    if (i < 2 && M.HandsLayerW >= 0.25f && M.HandsLayerW < 0.95f && M.HandsDown(i)) PartHeld[i] += dt; /* 2f: part way onto his hands (a slope of 36 to 42 deg): the hands are to be on the ground, held, not in the air */ if (!M.HandsDown(i) || M.HandsLayerW < 0.25f) { heldF[i] = 0; continue; }
                    heldF[i]++; if (M.HandsLayerW >= 0.95f) HeldS[i] += dt; var p = limb[i].position; if (heldF[i] == 16) refAt[i] = p;
                    if (heldF[i] > 16) { Slide[i] = Mathf.Max(Slide[i], (p - refAt[i]).magnitude); float o = Over(p); GapLo[i] = Mathf.Min(GapLo[i], o); GapHi[i] = Mathf.Max(GapHi[i], o); }
                }
                Plants = M.HandsPlants - plants0; Pulled = M.HandsPulled - pulled0;
            }
            public float Speed => n > 0 ? Along / n : 0f; public float Spent => (h.Body ? h.Body.StaminaSpent : 0f) - Stamina0;
            public string Limbs() { var sb = new System.Text.StringBuilder(); for (int i = 0; i < 4; i++) sb.Append($"{(i > 0 ? ", " : "")}{Name[i]} {Slide[i] * 100f:0.0} cm (held {HeldS[i] / Mathf.Max(0.01f, OnS):P0} of the time, {(GapLo[i] > 8f ? "-" : $"{GapLo[i] * 100f:0} to {GapHi[i] * 100f:0} cm over the surface")})"); return sb.ToString(); }
        }
        static float RulesHandsSpeed(PlaygroundHost h, float deg)
        {
            var cl = h.Body && h.Body.Settings ? h.Body.Settings.climb : null; if (cl == null) return 0f; deg = Mathf.Clamp(deg, cl.handsFromDeg, cl.handsToDeg);
            float rate = Mathf.Lerp(cl.handsRateFrom, cl.handsRateTo, Mathf.InverseLerp(cl.handsFromDeg, Mathf.Max(cl.handsFromDeg + 1f, cl.handsRateToDeg), deg)); return rate / 60f / Mathf.Max(0.1f, Mathf.Sin(deg * Mathf.Deg2Rad));
        }
        // one stretch of a run: the walker is driven (yaw and move by the time), measured every frame, stills from the real follow camera
        static IEnumerator Leg(PlaygroundHost h, HandsMeas m, float secs, float yaw, System.Func<float, Vector2> move, string shots, System.Func<float, float> yawAt = null)
        {
            float t = 0f, next = secs / 16f; int shot = 0; var w = h.Player;
            while (t < secs)
            {
                t += Time.deltaTime; float y = yawAt != null ? yawAt(t) : yaw; h.Camera.Yaw = y; w.Yaw = y; w.Move = move(t); m.Step();
                if (shots != null && t >= next && shot < 8) { Still("2d_" + shots, shot); Still("2e_side_" + shots, shot++, true); next += secs / 8f; } // 2e: the same moment from his side
                yield return null;
            }
            w.Move = Vector2.zero;
        }
        static void HandsLine(PlaygroundHost h, string nm, HandsMeas m, bool mustHands, float slopeDeg, bool slide = true)
        {
            float rules = RulesHandsSpeed(h, slopeDeg);
            Log($"{nm,-44} | on his hands {m.OnS:0.0} of {m.T:0.0} s (layer up to {m.MaxLayer:P0}, slope up to {m.MaxSlope:0} deg){(m.EnterS >= 0f ? $", down onto them in {m.EnterS:0.00} s" : "")}{(m.ExitS >= 0f ? $", up off them in {m.ExitS:0.00} s" : "")} | {m.Speed:0.00} m/s over the map on them (the rules' hands speed there {rules:0.00}; down-and-across cap at the least {m.Cap:P0}), went {m.Dist:0.0} m, stamina spent {m.Spent:0.0}" +
                $" | held limbs slide: {m.Limbs()} | part way onto his hands {m.PartS:0.0} s (hands held {m.PartHeld[0] / Mathf.Max(0.01f, m.PartS):P0} and {m.PartHeld[1] / Mathf.Max(0.01f, m.PartS):P0} of it) | {m.Plants} plants, {m.Pulled} let go out of reach | most in a frame {m.Jump:0.0} cm ({m.JumpAt}), head {m.HeadJump:0.0} cm | lowest bone {(m.Under > 8f ? "-" : $"{m.Under * 100f:0} cm over the surface ({m.UnderAt})")} | out of the picture {m.OutS:0.00} s, hips at the least {(m.HipsY > 8f ? "-" : $"{m.HipsY:P0}")} up the picture | rifle not on his back while the hands go down {m.RifleEarly:0.00} s{m.Dbg}");
            if (mustHands && m.FreeOn) { mustHands = false; Log($"{"",-44} | the free climb is on: it has this slope, {m.WallS:0.0} s on it"); if (m.WallS < 0.3f && m.Dist < 0.3f) Log($"{"",-44} | he stood still: the free climb takes a slope when he moves into it; standing on it he stays as he is (a question for Coder 6, no fault counted)"); else if (m.WallS < 0.3f) fails.Add($"{nm}: neither the free climb nor the crawl took the slope ({m.WallS:0.0} s on the free climb, layer {m.MaxLayer:P0})"); }
            if (mustHands && m.MaxLayer < 0.95f) { fails.Add($"{nm}: he never got onto his hands (layer {m.MaxLayer:P0}, slope up to {m.MaxSlope:0} deg)"); return; }
            if (m.PartS > 1f && Mathf.Min(m.PartHeld[0], m.PartHeld[1]) < m.PartS * 0.3f) fails.Add($"{nm}: part way onto his hands for {m.PartS:0.0} s with a hand held {Mathf.Min(m.PartHeld[0], m.PartHeld[1]) / m.PartS:P0} of it (hands in the air; at the least 30 %)");
            if (slide) for (int i = 0; i < 4; i++) if (m.Slide[i] > 0.05f) fails.Add($"{nm}: the held {HandsMeas.Name[i]} slides {m.Slide[i] * 100f:0.0} cm (limit 5)");
            if (mustHands) for (int i = 0; i < 4; i++) if (m.OnS > 1f && m.HeldS[i] < 0.2f * m.OnS) fails.Add($"{nm}: the {HandsMeas.Name[i]} is held only {m.HeldS[i] / m.OnS:P0} of the time on his hands");
            if (m.Jump > 15f) fails.Add($"{nm}: {m.JumpAt} moves {m.Jump:0.0} cm in one frame (limit 15)"); if (m.HeadJump > 10f) fails.Add($"{nm}: the head moves {m.HeadJump:0.0} cm in one frame (limit 10)");
            if (m.OutS > 0.1f) fails.Add($"{nm}: head or hips out of the picture {m.OutS:0.00} s"); if (m.RifleEarly > 0.05f) fails.Add($"{nm}: the hands go down {m.RifleEarly:0.00} s before the rifle is on his back");
            if (m.Under < -0.05f) fails.Add($"{nm}: {m.UnderAt} is {-m.Under * 100f:0} cm under the surface (limit 5)");
            if (mustHands && m.OnS > 1f && rules > 0f && m.Speed > rules * 1.25f) fails.Add($"{nm}: {m.Speed:0.00} m/s on his hands, the rules' hands speed there is {rules:0.00}");
        }
        static IEnumerator Scramble(PlaygroundHost h, string pick)
        {
            var c = h.Course; var w = h.Player; var C = h.Climber; var Q = C.Query(); var S = h.MixCopy; bool all = string.IsNullOrEmpty(pick); bool On(string nm) => all || nm.Contains(pick);
            Log(""); Log($"== 6. the scramble (2d): on his hands from {S.handsOnAt:P0} of the slope's share, up again under {S.handsOffAt:P0}; down onto them over {S.handsInS:0.00} s, up over {S.handsOutS:0.00} s; he faces up the slope; backing down plays {(S.handsDownReverse ? "the way-up loop backwards" : "'crawl back'")}; stride share {S.handsStride:0.00}; down and across no faster than the rules' way up: {(S.handsCapSpeed ? "on" : "off")}; the picture comes down {S.handsCamDrop:0.00} m ==");
            foreach (var st in S.handsStance) Log($"   stance windows '{st.clip}' ({st.speed:0.00} m/s): left hand {st.win[0].x:0.00}+{st.win[0].y:0.00}, right hand {st.win[1].x:0.00}+{st.win[1].y:0.00}, left toe {st.win[2].x:0.00}+{st.win[2].y:0.00}, right toe {st.win[3].x:0.00}+{st.win[3].y:0.00}");
            if (S.handsStance.Count == 0) fails.Add("2d: no stance windows in the settings (run MixImport.HandsStanceAndQuit)");
            Vector3 OnLane(PlaygroundCourse.Lane l, float dx, float z) => new Vector3(l.X + dx, h.Ground.SurfaceHeight(l.X + dx, z), z);
            foreach (var l in c.Lanes)
            {
                if (l.Ground != Footing.Rock) continue; bool band = l.Deg >= Q.HandsFromDeg && l.Deg < Q.TopMaxDeg; if (!band && !Mathf.Approximately(l.Deg, 40f) && !Mathf.Approximately(l.Deg, 35f)) continue;
                string b = $"2d lane {l.Deg:0}"; h.Input.enabled = false;
                if (band)
                {
                    bool sheet = Mathf.Approximately(l.Deg, 45f);
                    if (On(b + " up") || On(b + " down"))
                    {
                        w.Place(c.At(l, -3f), 0f); h.Camera.ResetView(0f); yield return Frames(40); h.Body.ResetStamina();
                        var m = new HandsMeas(h); yield return Leg(h, m, 3.2f, 0f, t => new Vector2(0f, 1f), sheet ? "entry" : null); var m1 = new HandsMeas(h); yield return Leg(h, m1, 6f, 0f, t => new Vector2(0f, 1f), sheet ? "up" : null);
                        HandsLine(h, b + " way in (walks onto it)", m, true, l.Deg); HandsLine(h, b + " up", m1, true, l.Deg);
                        var m2 = new HandsMeas(h); yield return Leg(h, m2, 5f, 0f, t => new Vector2(0f, -1f), sheet ? "down" : null); HandsLine(h, b + " down (backing)", m2, true, l.Deg);
                        var m3 = new HandsMeas(h); yield return Leg(h, m3, 6f, 0f, t => t < 4.5f ? new Vector2(0f, -1f) : Vector2.zero, sheet ? "exit_foot" : null); HandsLine(h, b + " way out at the foot", m3, false, l.Deg);
                        if (h.Mix.OnHands || h.Mix.HandsLayerW > 0.01f) fails.Add($"{b} way out at the foot: still on his hands on the level ground (layer {h.Mix.HandsLayerW:P0})");
                    }
                    if (On(b + " across"))
                    {
                        w.Place(OnLane(l, -1.3f, 2.2f), 0f); h.Camera.ResetView(0f); yield return Frames(10); h.Body.ResetStamina();
                        var m = new HandsMeas(h); yield return Leg(h, m, 2.5f, 0f, t => Vector2.zero, sheet ? "still" : null); HandsLine(h, b + " put on it, standing still", m, true, l.Deg);
                        var m1 = new HandsMeas(h); yield return Leg(h, m1, 6f, 0f, t => new Vector2(1f, 0f), sheet ? "across" : null); HandsLine(h, b + " across to the right", m1, true, l.Deg);
                        var m2 = new HandsMeas(h); yield return Leg(h, m2, 4f, 0f, t => new Vector2(-1f, 0f), null); HandsLine(h, b + " across to the left", m2, true, l.Deg);
                    }
                    if (On(b + " top"))
                    {
                        w.Place(OnLane(l, 0f, l.Run - 0.9f), 0f); h.Camera.ResetView(0f); yield return Frames(10); h.Body.ResetStamina();
                        var m = new HandsMeas(h); yield return Leg(h, m, 2f, 0f, t => Vector2.zero, null); var m1 = new HandsMeas(h); yield return Leg(h, m1, 8f, 0f, t => w.transform.position.z < l.Run + 1.5f ? new Vector2(0f, 1f) : Vector2.zero, sheet ? "exit_top" : null); HandsLine(h, b + " way out over the top", m1, false, l.Deg);
                        if (w.transform.position.z < l.Run + 0.3f) fails.Add($"{b} way out over the top: he did not get onto the top (z {w.transform.position.z:0.0}, the top starts at {l.Run:0.0})");
                        if (h.Mix.OnHands || h.Mix.HandsLayerW > 0.01f) fails.Add($"{b} way out over the top: still on his hands on the level top (layer {h.Mix.HandsLayerW:P0})");
                    }
                }
                // Coder 2 (a): the head when he turns back on the slope. Up, the view turned round and down, the view turned back and up
                if (On(b + " turn back"))
                {
                    w.Place(c.At(l, -3f), 0f); h.Camera.ResetView(0f); yield return Frames(40); h.Body.ResetStamina();
                    var m = new HandsMeas(h); yield return Leg(h, m, 11f, 0f, t => new Vector2(0f, 1f), Mathf.Approximately(l.Deg, 40f) ? "turn_40" : null, t => t < 5f ? 0f : t < 8f ? Mathf.MoveTowards(0f, 180f, (t - 5f) * 360f) : Mathf.MoveTowards(180f, 0f, (t - 8f) * 360f));
                    HandsLine(h, b + " turn back (up 5 s, the view round and down 3 s, back up 3 s)", m, false, l.Deg, band);
                }
            }
            // generated land: the first stretch of hands ground on the patch that holds its angle for 2 m
            if (On("2d generated land") && c.Patch)
            {
                bool found = false; Vector3 at = default; float yaw = 0f, deg = 0f, best = 0f; int nAll = 0, nWalk = 0, nStoop = 0, nHands = 0, nOver = 0, nRun05 = 0, nRun1 = 0, nRun2 = 0; // 2e: what share of the patch is hands ground, and how long its stretches are
                for (float v = 4f; v < c.Patch.Size - 4f; v += 0.5f) for (float u = 4f; u < c.Patch.Size - 4f; u += 0.5f)
                {
                    float x = PlaygroundYard.PatchX + u, z = PlaygroundYard.PatchZ + v, d0 = c.PatchSlopeDeg(x, z); nAll++; if (d0 < Q.HandsFromDeg - 6f) nWalk++; else if (d0 < Q.HandsFromDeg) nStoop++; else if (d0 < Q.TopMaxDeg) nHands++; else nOver++;
                    if (d0 < Q.HandsFromDeg + 0.5f || d0 > Q.TopMaxDeg - 1f) continue;
                    var g = new Vector3(c.PatchGround(x + 0.5f, z) - c.PatchGround(x - 0.5f, z), 0f, c.PatchGround(x, z + 0.5f) - c.PatchGround(x, z - 0.5f)).normalized;
                    // the longest way straight up the slope that stays hands ground (in quarter metres); the place under it must not be a wall
                    float run = 0f; for (float k = 0.25f; k <= 4f; k += 0.25f) { float dk = c.PatchSlopeDeg(x + g.x * k, z + g.z * k); if (dk < Q.HandsFromDeg || dk > Q.TopMaxDeg - 0.5f) break; run = k; }
                    if (run >= 0.5f) nRun05++; if (run >= 1f) nRun1++; if (run >= 2f) nRun2++;
                    if (run <= best || c.PatchSlopeDeg(x - g.x * 0.6f, z - g.z * 0.6f) >= Q.TopMaxDeg) continue;
                    best = run; at = new Vector3(x - g.x * 0.6f, 0f, z - g.z * 0.6f); at.y = h.Ground.SurfaceHeight(at.x, at.z); yaw = Mathf.Atan2(g.x, g.z) * Mathf.Rad2Deg; deg = d0;
                }
                Log($"2e generated land, the patch sampled every 0.5 m ({nAll} points): under {Q.HandsFromDeg - 6f:0} deg {(float)nWalk / Mathf.Max(1, nAll):P1}, {Q.HandsFromDeg - 6f:0}-{Q.HandsFromDeg:0} deg (the stoop) {(float)nStoop / Mathf.Max(1, nAll):P1}, {Q.HandsFromDeg:0}-{Q.TopMaxDeg:0} deg (hands ground) {(float)nHands / Mathf.Max(1, nAll):P1}, steeper {(float)nOver / Mathf.Max(1, nAll):P1}; hands-ground points with hands ground straight up the slope for 0.5 m: {nRun05}, for 1 m: {nRun1}, for 2 m: {nRun2}");
                found = best >= 0.75f; Log($"2d generated land: the longest stretch of hands ground straight up a slope on the patch is {best:0.00} m");
                if (!found) { Log("2d generated land: no stretch of hands ground 0.75 m long on the patch"); fails.Add("2d generated land: no hands ground found on the patch to try"); }
                else
                {
                    w.Place(at, yaw); h.Camera.ResetView(yaw); yield return Frames(10); h.Body.ResetStamina();
                    var m = new HandsMeas(h); yield return Leg(h, m, 2f, yaw, t => Vector2.zero, null); var m1 = new HandsMeas(h); yield return Leg(h, m1, 5f, yaw, t => new Vector2(0f, 1f), "land_up"); HandsLine(h, $"2d generated land up ({deg:0} deg there)", m1, true, deg);
                    var m2 = new HandsMeas(h); yield return Leg(h, m2, 4f, yaw, t => new Vector2(0f, -1f), "land_down"); HandsLine(h, "2d generated land down (backing)", m2, false, deg);
                    var m3 = new HandsMeas(h); yield return Leg(h, m3, 4f, yaw, t => new Vector2(1f, 0f), null); HandsLine(h, "2d generated land across", m3, false, deg);
                }
            }
            // the tall rock's back
            foreach (var sh in PlaygroundYard.Shapes)
            {
                if (sh.Name != "RockSlot_Tall, back" || !On("2d rock tall back")) continue; float yaw = Mathf.Atan2(sh.Face.x, sh.Face.z) * Mathf.Rad2Deg;
                var p = sh.At - sh.Face * 1.5f; p.y = h.Ground.SurfaceHeight(p.x, p.z); w.Place(p, yaw); h.Camera.ResetView(yaw); yield return Frames(40); h.Body.ResetStamina();
                bool was = false; float left = 3.5f; var m = new HandsMeas(h); yield return Leg(h, m, 9f, yaw, t => { bool wall = m.FreeOn && m.Free.OnWall; was |= h.Mix.HandsLayerW > 0.95f || wall; if (was) left -= Time.deltaTime; return left > 0f && (!was || h.Mix.OnHands || wall) ? new Vector2(0f, 1f) : Vector2.zero; }, "rock_up"); HandsLine(h, "2d rock tall back, up (3.5 s on his hands, then stops)", m, true, 45f);
                var m2 = new HandsMeas(h); yield return Leg(h, m2, 5f, yaw, t => new Vector2(0f, -1f), "rock_down"); HandsLine(h, "2d rock tall back, down (backing)", m2, false, 45f);
            }
            w.Move = Vector2.zero; yield return Frames(20);
        }
        // ---- 7. the real keys: a keyboard device in the Input System, its keys pressed by state events; WalkerInput and the climb driver read it as they read the player's ----
        static IEnumerator RealKeys(PlaygroundHost h, string pick)
        {
            if (!string.IsNullOrEmpty(pick) && !"2d real keys".Contains(pick)) yield break;
            Log(""); Log("== 7. the real keys (2d): a keyboard in the Input System; W, S and Space go through WalkerInput and the climb driver, nothing sets Walker.Move here ==");
            var set = InputSystem.settings; var bg0 = set.backgroundBehavior; var ed0 = set.editorInputBehaviorInPlayMode; set.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; set.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            var old = Keyboard.current; var kb = InputSystem.AddDevice<Keyboard>("gate keys"); kb.MakeCurrent(); void Keys(params Key[] k) { InputSystem.QueueStateEvent(kb, new KeyboardState(k)); }
            var w = h.Player; var c = h.Course; var C = h.Climber; var Q = C.Query(); bool did = false;
            foreach (var l in c.Lanes)
            {
                if (l.Ground != Footing.Rock || !Mathf.Approximately(l.Deg, 45f)) continue; did = true;
                Keys(); w.Move = Vector2.zero; w.Place(c.At(l, -3f), 0f); h.Camera.ResetView(0f); yield return Frames(40); h.Body.ResetStamina(); h.Input.enabled = true; yield return Frames(3);
                float y0 = w.transform.position.y, z0 = w.transform.position.z; bool moveSeen = false; var m = new HandsMeas(h); Keys(Key.W); float t = 0f; int shot = 0;
                while (t < 8f) { t += Time.deltaTime; m.Step(); moveSeen |= w.Move.y > 0.5f; if (t >= 1f + shot && shot < 8) Still("2d_keys", shot++); yield return null; }
                float up = w.transform.position.y - y0; HandsLine(h, "2d real keys: W held up the 45 lane", m, true, l.Deg);
                if (!moveSeen) fails.Add("2d real keys: W held, WalkerInput never asked the walker to move (the key did not arrive)");
                var m2 = new HandsMeas(h); Keys(Key.S); t = 0f; float yTop = w.transform.position.y; while (t < 4f) { t += Time.deltaTime; m2.Step(); yield return null; }
                HandsLine(h, "2d real keys: S held (backing down)", m2, false, l.Deg); float down = yTop - w.transform.position.y;
                Keys(); yield return Frames(30); var was0 = w.transform.position; float tw = Time.time; yield return Frames(6); float still = (w.transform.position - was0).magnitude / Mathf.Max(1e-3f, Time.time - tw), ctl = w.Controller.velocity.magnitude; /* ONE-1: by where he is; the controller keeps its last speed while the free climb moves him */
                Log($"2d real keys: W 8 s climbed {up:0.00} m, S 4 s came down {down:0.00} m, keys up: {still:0.00} m/s half a second later (the controller says {ctl:0.00})");
                if (up < 0.5f) fails.Add($"2d real keys: W held 8 s climbed only {up:0.00} m"); if (down < 0.2f) fails.Add($"2d real keys: S held 4 s came down only {down:0.00} m"); if (still > 0.05f) fails.Add($"2d real keys: keys up, he still moves {still:0.00} m/s");
            }
            if (!did) fails.Add("2d real keys: no 45 degree rock lane to try");
            // the climb key: W held, then Space, at the 1.6 m level block
            foreach (var b in PlaygroundYard.Blocks)
            {
                if (b.Row != 0 || Mathf.RoundToInt((b.H - 0.4f) / 0.2f) != 6) continue;
                Keys(); h.Input.enabled = false; w.Move = Vector2.zero; w.Place(new Vector3(b.X, 0f, b.ZFront - 0.55f), 0f); h.Camera.ResetView(0f); yield return Frames(40); h.Input.enabled = true; yield return Frames(3);
                Keys(Key.W); yield return Frames(6); Keys(Key.W, Key.Space); bool started = false; float t = 0f; while (t < 1f && !started) { t += Time.deltaTime; started = h.Mix.Climbing; yield return null; }
                Keys(Key.W); t = 0f; while (t < 9f && (h.Mix.Climbing || h.Mix.ClimbExiting)) { t += Time.deltaTime; yield return null; }
                Keys(); yield return Frames(40); float endY = w.transform.position.y;
                Log($"2d real keys: W then Space at block {b.Name}: {(started ? "the climb started" : "NO CLIMB")}, ends {endY:0.00} m up (the top is {b.H:0.00})");
                if (!started) fails.Add($"2d real keys: W then Space at block {b.Name}: no climb started"); else if (Mathf.Abs(endY - b.H) > 0.2f) fails.Add($"2d real keys: W then Space at block {b.Name}: ends {endY:0.00} m up, the top is {b.H:0.00}");
                break;
            }
            Keys(); yield return Frames(2); h.Input.enabled = false; InputSystem.RemoveDevice(kb); if (old != null && old.added) old.MakeCurrent(); set.backgroundBehavior = bg0; set.editorInputBehaviorInPlayMode = ed0; w.Move = Vector2.zero; yield return Frames(5);
        }
    }
}
