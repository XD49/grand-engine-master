using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground.EditorTools
{
    // CLIMB-2 B30 (Coder 2's real keys on a69dfb904): Space right at the edge of the 1 m gap, Space in a hold with no face above it, life in the fall's clips
    public static partial class FreeClimbGate
    {
        static IEnumerator EdgeSpace()
        {
            Log("-- Space right at the edge of the 1 m gap (part edgespace): so far before the edge, or so long after he went over it");
            float edgeZ = PlaygroundFreeClimb.FarZ.y;
            foreach (bool gear in new[] { true, false })
                foreach (float at in new[] { 0.35f, 0.25f, 0.23f, 0.21f, 0.19f, 0.17f, 0.12f, 0.07f, 0.03f, -0.001f, -0.05f, -0.1f, -0.15f, -0.2f, -0.3f, -0.4f })
                    foreach (bool run in new[] { false, true })
                    {
                        // over 0: this far before the edge, m; under 0: this long after he went over it, s
                        if (!gear && at < 0f) continue;
                        if (run && !gear) continue;
                        yield return EdgeSpaceOne(edgeZ, gear, at, run);
                    }
            yield return HoldSpace();
        }

        static IEnumerator EdgeSpaceOne(float edgeZ, bool gear, float at, bool run)
        {
            string nm = $"{(gear ? "gear on" : "bare hands")}, {(run ? "running" : "walking")}, Space {(at > 0f ? $"{at:0.00} m before the edge" : $"{Mathf.Abs(at):0.00} s after the take")}";
            yield return PutTop(CornerTop(edgeZ - 1.3f), Vector3.forward);
            F.Gear = gear;
            int jumps = H.Climber.Act.Jumps, drops = F.EdgeJumps, noGos = F.NoGos;
            float topY = H.Player.transform.position.y;
            FreeClimbKeys.Hold(Key.LeftShift, run);
            Mv(0f, 1f);
            float took = -1f, pressed = -1f, t = 0f, takeD = -1f, pressD = 0f;
            float most = 0f, before = 0f, yawMost = 0f, turned = 0f;
            var was = hips.position;
            float yaw0 = H.Camera.Yaw, yawWas = yaw0;
            bool over = false;
            yield return Go(4f, () =>
            {
                t += Time.deltaTime;
                float d = edgeZ - H.Player.transform.position.z;
                if (took < 0f && F.OnWall)
                {
                    took = t;
                    takeD = d;
                }
                bool now = at > 0f ? d <= at : took >= 0f && t - took >= -at - 0.002f;
                if (pressed < 0f && now)
                {
                    pressed = t;
                    pressD = d;
                    Tap(Key.Space);
                }
                float step = (hips.position - was).magnitude;
                was = hips.position;
                float yawStep = Mathf.Abs(Mathf.DeltaAngle(yawWas, H.Camera.Yaw));
                yawWas = H.Camera.Yaw;
                if (pressed > 0f && t < pressed + 0.5f)
                {
                    if (F.EdgeJumps == drops && at < 0f) before = Mathf.Max(before, step);
                    else most = Mathf.Max(most, step);
                    yawMost = Mathf.Max(yawMost, yawStep);
                    turned = Mathf.Max(turned, Mathf.Abs(Mathf.DeltaAngle(yaw0, H.Camera.Yaw)));
                }
                over = pressed > 0f && t > pressed + 0.2f && H.Player.Grounded && H.Player.transform.position.z > PlaygroundFreeClimb.HighZ.x + 0.05f && H.Player.transform.position.y > topY - 0.2f;
                return over || (pressed > 0f && t > pressed + (at <= -0.25f ? 0.6f : 1.6f));
            });
            FreeClimbKeys.Hold(Key.LeftShift, false);
            Mv(0f, 0f);
            int jumped = H.Climber.Act.Jumps - jumps;
            Log($"   {nm}: pressed {pressD:0.00} m before the edge, went over it at {takeD:0.00} m, jumps {jumped} ({F.EdgeJumps - drops} out of the hold), across {over}, could not {F.NoGos - noGos}; most in a frame: hips {most * 100f:0.0} cm ({before * 100f:0.0} on the way over the edge), view {yawMost:0.0} deg; the view was {turned:0.0} deg off; {Where()} ({F.Note})");
            bool jumpWanted = at > 0f || at > -0.25f;
            if (jumpWanted && (jumped != 1 || !over)) Fail($"{nm}: Space is not the jump across (jumps {jumped}, across {over}, {Where()})");
            // W is still down: he climbs on down from here
            if (!jumpWanted && (jumped > 0 || H.Player.transform.position.y > topY - 0.5f)) Fail($"{nm}: he is not in the hold any more ({Where()})");
            if (before > 0.15f) Fail($"{nm}: his hips go {before * 100f:0.0} cm in a frame on the way over the edge (limit 15)");
            if (jumpWanted && most > 0.15f) Fail($"{nm}: his hips go {most * 100f:0.0} cm in a frame (limit 15)");
            if (!jumpWanted && F.NoGos == noGos) Fail($"{nm}: Space does nothing to be seen");
            if (F.OnWall) Tap(Key.LeftCtrl);
            yield return Go(5f, () => Settled(0.4f));
        }

        // Space alone in a hold: he goes up, or shows that he cannot
        static IEnumerator HoldSpace()
        {
            foreach (string how in new[] { "in the gap", "in the gap, twice", "face 90, 3 m up", "face 90, over its edge", "face 90, over its edge, A held" })
            {
                bool gap = how.StartsWith("in the gap");
                var f90 = PlaygroundFreeClimb.Faces[4];
                if (gap) yield return PutTop(CornerTop(PlaygroundFreeClimb.FarZ.y - 1.3f), Vector3.forward);
                else if (how.Contains("over its edge")) yield return PutTop(new Vector3(f90.Foot.x, 6f, TopZ(f90) + 0.9f), Vector3.back);
                else yield return Attach(f90.Foot + Vector3.back * 0.9f, Vector3.forward);
                F.Gear = true;
                if (how.EndsWith("3 m up")) yield return Go(6f, () => F.Hips.y > 3f);
                else
                {
                    Mv(0f, 1f);
                    yield return Go(4f, () => F.OnWall);
                }
                Mv(0f, 0f);
                yield return Go(1f);
                int lunges = F.Lunges, no = F.NoGos;
                foreach (int n in how.EndsWith("twice") ? new[] { 1, 2 } : new[] { 1 })
                {
                    float y0 = hips.position.y, up = 0f, t = 0f, seen = -1f, step = 0f, hand = 0f;
                    var p0 = hips.position;
                    var was = hips.position;
                    var h0 = new[] { bones[0].position, bones[1].position };
                    if (n == 1)
                    {
                        side = new Vector3(-3.2f, 0.4f, gap ? 0.4f : -1.4f);
                        sideAt = p0;
                        Film(0.06f);
                    }
                    Tap(Key.Space);
                    yield return Go(1f, () =>
                    {
                        t += Time.deltaTime;
                        up = Mathf.Max(up, (hips.position - p0).magnitude);
                        step = Mathf.Max(step, (hips.position - was).magnitude);
                        was = hips.position;
                        for (int i = 0; i < 2; i++) hand = Mathf.Max(hand, (bones[i].position - h0[i]).magnitude);
                        if (seen < 0f && up > 0.02f) seen = t;
                        return false;
                    });
                    Log($"   Space alone {how}, {n}: his hips go {up * 100f:0} cm, seen after {seen:0.00} s, most in a frame {step * 100f:0.0} cm, a hand moved {hand * 100f:0} cm; lunges {F.Lunges - lunges}, could not {F.NoGos - no}; {F.Note}");
                    if (up < 0.1f || seen < 0f || seen > 0.15f) Fail($"Space alone {how}: nothing to be seen ({up * 100f:0} cm after {seen:0.00} s)");
                    if (!F.OnWall) Fail($"Space alone {how}: he is off the hold ({F.LastExit})");
                }
                side = Vector3.zero;
                Sheet("space_" + how.Replace(",", "").Replace(" ", "_"), 6, 12);
                if (F.OnWall) Tap(Key.LeftCtrl);
                yield return Go(6f, () => Settled(0.5f) && !F.IsDown);
            }
        }

        // is there a stretch of the fall in which no hand and no foot moves against his hips?
        static IEnumerator FallLife()
        {
            Log("-- life in the fall's clips (part life): the longest time in which no hand or foot goes faster than 0.25 m/s against his hips");
            foreach (int pick in new[] { 0, 1, 2, 3, 4 })
            {
                yield return Attach(PlaygroundFreeClimb.TallFoot + new Vector3(0f, 0f, -0.9f), Vector3.forward);
                yield return Go(20f, () => H.Player.transform.position.y >= 6f);
                F.S.wallFall = pick;
                F.S.slopeTumble = Built.slopeTumble;
                yield return LifeOne($"wall fall {"ABCDE"[pick]}, 6 m", "Air", $"life_air_{"ABCDE"[pick]}", 0.05f, pick == 0 ? 0.15f : 9f);
            }
            F.S.wallFall = Built.wallFall;
            foreach (int slide in new[] { 1, 2 })
            foreach (string lane in new[] { "50 rock", "55 rock", "60 rock" })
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
                    return H.Player.transform.position.y - y0 >= 8f;
                });
                F.S.slopeTumble = slide;
                yield return LifeOne($"slope tumble {"ABC"[slide]}, {lane}, 8 m", "Roll", $"life_{(slide == 1 ? "slide" : "seat")}_{lane.Substring(0, 2)}", 0.12f, 0.35f);
                bare = false;
                F.S.slopeTumble = Built.slopeTumble;
            }
        }

        static IEnumerator LifeOne(string nm, string phase, string sheet, float every, float limit)
        {
            Mv(0f, 0f);
            H.Body.Stamina = 0.01f;
            yield return Go(1.5f, () => F.IsDown);
            FilmSide(every);
            var was = new Vector3[4];
            var joints = new[] { hips, bones[0], bones[1], bones[2], bones[3] };
            string when = "";
            float still = 0f, longest = 0f, secs = 0f, fastest = 0f, deep = 0f, jump = 0f, speed = 0f;
            bool have = false;
            var walk = H.Player.transform.position;
            yield return Go(15f, () =>
            {
                sideAt = hips.position;
                bool on = F.DownNow == phase;
                float dt = Mathf.Max(1e-4f, Time.deltaTime);
                float v = 0f;
                for (int i = 0; i < 4; i++)
                {
                    var q = bones[i].position - hips.position;
                    if (have) v = Mathf.Max(v, (q - was[i]).magnitude / dt);
                    if (on && have && (q - was[i]).magnitude > jump)
                    {
                        jump = (q - was[i]).magnitude;
                        when = $"{bones[i].name} at {secs:0.00} s, the walker at {(H.Player.transform.position - walk).magnitude / dt:0.0} m/s";
                    }
                    was[i] = q;
                    if (on && Physics.Raycast(bones[i].position + Vector3.up * 1f, Vector3.down, out var h, 1f, ~(1 << H.Player.gameObject.layer), QueryTriggerInteraction.Ignore)) deep = Mathf.Max(deep, 1f - h.distance);
                }
                if (on && have)
                {
                    secs += dt;
                    speed = Mathf.Max(speed, (H.Player.transform.position - walk).magnitude / dt);
                    still = v < 0.25f ? still + dt : 0f;
                    longest = Mathf.Max(longest, still);
                    fastest = Mathf.Max(fastest, v);
                }
                walk = H.Player.transform.position;
                have = true;
                return !F.IsDown && F.DownShown <= 0f && H.Player.Grounded;
            });
            side = Vector3.zero;
            Sheet(sheet, 6, 24);
            Log($"   {nm}: {phase} for {secs:0.00} s at up to {speed:0.0} m/s; nothing moves for {longest:0.00} s at the longest; a hand or foot {fastest:0.0} m/s at most, {jump * 100f:0} cm in a frame ({when}), {deep * 100f:0} cm into the ground");
            if (secs <= 0f) Fail($"{nm}: the phase was never seen");
            if (longest > limit) Fail($"{nm}: he is stiff for {longest:0.00} s (limit {limit:0.00})");
            H.Body.ResetStamina();
            yield return Go(4f, () => Settled(0.5f));
        }
    }
}
