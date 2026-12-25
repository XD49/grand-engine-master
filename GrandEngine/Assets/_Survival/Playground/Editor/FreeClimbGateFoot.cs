using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground.EditorTools
{
    // CLIMB-2 B32 (Coder 2's key pass on 219e5ff20): the foot of a slope after tumble B, Ctrl right after the edge, the block between him and the camera as he turns to it
    public static partial class FreeClimbGate
    {
        const float FootStillS = 0.25f, CtrlStepCm = 15f, SeenHidS = 0.2f;

        // ---- 1: tumble B, from the end of the slide to the keys back ----
        static IEnumerator SlopeFoot()
        {
            Log("-- tumble B at the foot of the slope (part foot): from the slide's end to the keys back");
            foreach (string lane in new[] { "55 rock", "60 rock" })
                foreach (float up in new[] { 5f, 8f })
                {
                    Lane(lane, -1.2f, out var at);
                    yield return Put(at, Vector3.forward);
                    yawFor = 0f;
                    float y0 = H.Player.transform.position.y;
                    bare = true;
                    Mv(0f, 1f);
                    yield return Go(60f, () =>
                    {
                        H.Body.Stamina = 60f;
                        return H.Player.transform.position.y - y0 >= up;
                    });
                    F.S.slopeTumble = 1;
                    yield return FootOne($"tumble B, {lane}, {up:0} m", $"foot_{lane.Substring(0, 2)}_{up:0}");
                    bare = false;
                    F.S.slopeTumble = Built.slopeTumble;
                }
        }

        static IEnumerator FootOne(string nm, string sheet)
        {
            Mv(0f, 0f);
            H.Body.Stamina = 0.01f;
            yield return Go(1.5f, () => F.IsDown);
            FilmSide(0.1f);
            var was = new Vector3[4];
            float still = 0f, longest = 0f, t = 0f, end = -1f, stillAt = 0f;
            bool have = false;
            int n = 0;
            var walk = H.Player.transform.position;
            yield return Go(20f, () =>
            {
                sideAt = hips.position;
                float dt = Mathf.Max(1e-4f, Time.deltaTime);
                t += dt;
                float v = 0f;
                for (int i = 0; i < 4; i++)
                {
                    var q = bones[i].position - hips.position;
                    if (have) v = Mathf.Max(v, (q - was[i]).magnitude / dt);
                    was[i] = q;
                }
                float w = (H.Player.transform.position - walk).magnitude / dt;
                walk = H.Player.transform.position;
                have = true;
                still = F.IsDown && v < 0.25f ? still + dt : 0f;
                if (still > longest)
                {
                    longest = still;
                    stillAt = t;
                }
                if (only.Contains("foot") && n++ % 4 == 0) Log($"   ft {t:0.00} {F.DownNow} walker {w:0.0} m/s limbs {v:0.0} m/s {F.FootState}");
                return !F.IsDown && F.DownShown <= 0f && H.Player.Grounded;
            });
            side = Vector3.zero;
            Sheet(sheet, 8, 48);
            Log($"   {nm}: down for {t:0.00} s; nothing moves for {longest:0.00} s at the longest, till {stillAt:0.00} s");
            if (longest > FootStillS) Fail($"{nm}: he is stiff for {longest:0.00} s (limit {FootStillS:0.00})");
            H.Body.ResetStamina();
            yield return Go(4f, () => Settled(0.5f));
        }

        // ---- 2: Ctrl so long after he went over the edge ----
        static IEnumerator EdgeCtrl()
        {
            Log("-- Ctrl in the hold under an edge (part ctrl): so long after he went over it");
            foreach (string where in new[] { "face 90", "block 2.4", "block 3.2" })
                foreach (float at in new[] { 0.02f, 0.035f, 0.05f, 0.067f, 0.083f, 0.1f, 0.15f, 0.2f, 0.3f, 0.4f, 0.6f, 1f, 2f })
                {
                    string nm = $"{where}, Ctrl {at:0.00} s after the take";
                    if (where.StartsWith("face"))
                    {
                        var f = PlaygroundFreeClimb.Faces[where == "face 90" ? 4 : 2];
                        yield return PutTop(new Vector3(f.Foot.x, 6f, TopZ(f) + 0.9f), Vector3.back);
                    }
                    else
                    {
                        float h = where.EndsWith("2.4") ? 2.4f : 3.2f;
                        var b = PlaygroundYard.Blocks.First(x => x.Row == 0 && Mathf.Abs(x.H - h) < 0.05f);
                        yield return PutTop(new Vector3(b.X, b.H, b.ZFront + 0.9f), Vector3.back);
                    }
                    F.Gear = true;
                    Mv(0f, 1f);
                    yield return Go(3f, () => F.OnWall);
                    if (!F.OnWall)
                    {
                        Fail($"{nm}: no hold");
                        continue;
                    }
                    if (at > 0.5f) Mv(0f, 0f);
                    yield return Go(at - 0.5f / 60f);
                    var was = hips.position;
                    float most = 0f, mostAt = 0f, t = 0f, off = -1f;
                    Vector3 step = Vector3.zero;
                    Tap(Key.LeftCtrl);
                    yield return Go(0.7f, () =>
                    {
                        t += Time.deltaTime;
                        var d = hips.position - was;
                        was = hips.position;
                        if (off < 0f && !F.OnWall) off = t;
                        if (only == "ctrl" && at < 0.13f && t < 0.3f) Log($"   ct {at:0.00} {t:0.000} {F.Now} {F.LastExit} step {d * 100f} fall {F.FallMs * Time.deltaTime * 100f:0.0} fade {F.Fade:0.00} hips-walker {(hips.position.y - H.Player.transform.position.y) * 100f:0.0} walker y {H.Player.transform.position.y:0.000} gr {H.Player.Grounded} root {H.Mix.transform.position.y - H.Player.transform.position.y:0.000} {H.Mix.State} {F.FootState}");
                        // the fall itself goes faster than this in the end: only as far as his own fall speed does not explain it
                        float over = d.magnitude - Mathf.Max(0f, F.FallMs * Time.deltaTime);
                        if (over > most)
                        {
                            most = over;
                            mostAt = t - off;
                            step = d;
                        }
                        return off >= 0f && t - off > 0.45f;
                    });
                    Mv(0f, 0f);
                    Log($"   {nm}: hips {most * 100f:0.0} cm in a frame over his fall, {mostAt:0.00} s after the let-go, step {step * 100f}");
                    if (most * 100f > CtrlStepCm) Fail($"{nm}: his hips go {most * 100f:0.0} cm in a frame, {mostAt:0.00} s after the let-go (limit {CtrlStepCm:0})");
                    yield return Go(6f, () => Settled(0.4f) && !F.IsDown);
                }
        }

        // ---- 3: his back to a block: how long is it drawn solid between him and the camera ----
        static IEnumerator TurnSeen()
        {
            Log("-- turning round to a block with S + Space (part seen): how long it stands solid between him and the camera");
            foreach (string where in only.Contains("seen") ? new[] { "block 2.0", "block 2.2", "block 2.4", "face 90", "face 75" } : new[] { "block 2.2", "face 90" })
            foreach (float gap in new[] { 0.6f, 0.9f, 1.3f, 1.8f })
            foreach (float lead in new[] { 0f, 0.1f, 0.6f })
            {
                Vector3 at;
                if (where.StartsWith("face")) at = PlaygroundFreeClimb.Faces[where == "face 90" ? 4 : 2].Foot + new Vector3(where == "face 75" ? 2f : 0f, 0f, -gap);
                else
                {
                    float h = float.Parse(where.Substring(6), System.Globalization.CultureInfo.InvariantCulture);
                    var b = PlaygroundYard.Blocks.FirstOrDefault(x => x.Row == 0 && Mathf.Abs(x.H - h) < 0.05f);
                    if (b.H <= 0f)
                    {
                        Log($"   {where}: no such block");
                        continue;
                    }
                    at = new Vector3(b.X, 0f, b.ZFront - gap);
                }
                yield return Put(at, Vector3.back);
                F.Gear = true;
                yawFor = 180f;
                yield return Go(0.6f);
                float t = 0f, tapped = -1f, hid = 0f, from = -1f, to = 0f, before = 0f;
                int takes = F.Attaches, turns = H.Climber.TurnRounds;
                int n = 0;
                Mv(0f, -1f);
                yield return Go(2.8f, () =>
                {
                    float dt = Time.deltaTime;
                    t += dt;
                    if (tapped < 0f && t > lead)
                    {
                        tapped = t;
                        Tap(Key.Space);
                    }
                    var cam = H.Camera.Cam.transform.position;
                    int parts = 0;
                    foreach (var q in new[] { hips.position, hips.position + Vector3.up * 0.6f })
                    {
                        var d = cam - q;
                        foreach (var h in Physics.RaycastAll(q, d.normalized, d.magnitude, ~0, QueryTriggerInteraction.Ignore))
                        {
                            if (h.collider.transform.IsChildOf(H.Player.transform) || h.collider.transform.IsChildOf(H.Mix.transform) || Faded(h.collider)) continue;
                            parts++;
                            break;
                        }
                    }
                    if (parts > 0 && tapped < 0f) before += dt;
                    if (parts > 0 && tapped >= 0f)
                    {
                        hid += dt;
                        if (from < 0f) from = t - tapped;
                        to = t - tapped;
                    }
                    if (only.Contains("seen") && lead < 0.05f && where == "block 2.2" && n++ % 3 == 0) Log($"   sn {t - tapped:0.00} hid {parts} thr {F.Through} faded {H.Camera.Faded} yaw {H.Camera.Yaw:0} boom {H.Camera.DistNow:0.00} {F.Now} climb {H.Mix.Climbing} {(H.Mix.ClimbNow != null ? H.Mix.ClimbNow.name : "")} camz {cam.z - at.z:0.00} hipz {hips.position.z - at.z:0.00} hipy {hips.position.y:0.00}");
                    return false;
                });
                Mv(0f, 0f);
                string nm = $"{where}, {gap:0.0} m off, S {lead:0.0} s before Space";
                Log($"   {nm}: solid between him and the camera for {hid:0.00} s after Space ({from:0.00} to {to:0.00} s), {before:0.00} s before it; holds taken {F.Attaches - takes}, turned by the ledge climb {H.Climber.TurnRounds - turns}");
                // a hop back that takes no hold is only written down: the shared camera fades what is before his head, and over a 2 m block his head looks out while his hips do not
                if (hid > SeenHidS && F.Attaches > takes) Fail($"{nm}: he is hidden for {hid:0.00} s as he turns to it (limit {SeenHidS:0.0})");
                if (F.OnWall) Tap(Key.LeftCtrl);
                yield return Go(6f, () => Settled(0.4f) && !F.IsDown);
            }
        }
    }
}
