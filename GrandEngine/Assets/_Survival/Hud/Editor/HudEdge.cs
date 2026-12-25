using System.Collections;
using System.Collections.Generic;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Move;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // CLIMB-SNOW-1, the Checker's points 1 and 2 (HudGate.Legs with LEGS_ONLY=edge): over the top of a slope Space is the jump,
    // on its edge and on its first steep step. With the climbing gear on W alone turns him round on the edge and holds: any angle is a climb then (the Lead, 12-25).
    public static partial class HudGate
    {
        static IEnumerator Edges(Vector3 start, List<Spot> steep)
        {
            var drops = Drops(start, steep);
            Say(drops.Count > 0, $"EDGE {drops.Count} snow drops to go over");
            bool gear = Free.Gear;
            dead = false;
            FindSoles();
            foreach (bool g in new[] { false, true })
            {
                Free.Gear = g;
                int b0 = badHolds, tried = 0, jumped = 0, n = 0;
                foreach (var (top, s) in drops)
                {
                    n++;
                    float yaw = Mathf.Atan2(s.Into.x, s.Into.z) * Mathf.Rad2Deg + 180f;
                    foreach (bool onIt in new[] { false, true })
                    {
                        if (dead) break;
                        edgeTried = edgeJumped = false;
                        yield return EdgeJump(top, yaw, $"drop {n} ({s.Height:0} deg, {top.y - s.Feet.y:0.0} m), gear {g}, Space {(onIt ? "on the first steep step" : "just before the edge")}", onIt);
                        if (!edgeTried) continue;
                        tried++;
                        if (edgeJumped) jumped++;
                    }
                    if (!dead) yield return Walk1(top, yaw, $"drop {n}, gear {g}, W alone", 9f, 8f);
                }
                Say(tried > 0 && jumped == tried, $"EDGE gear {g}: Space at the top of a slope, going down: {jumped} jumps of {tried} presses");
                int took = badHolds - b0;
                Say(g ? took > 0 : took == 0, $"EDGE gear {g}: W alone over {n} drops, he takes the slope from its top {took} times ({(g ? "wanted: any angle is a climb" : "never wanted")})");
            }
            Free.Gear = gear;
            Say(!dead, "EDGE no walk killed him");
        }

        static bool edgeTried, edgeJumped;

        // the ground's angle there, and whether it falls away along the walk
        static float DegAt(Vector3 p, Vector3 dir, out bool falls)
        {
            falls = false;
            if (!LedgeFind.Ray(Climb.Query(), p + Vector3.up * 1.4f, Vector3.down, 2.6f, out var h)) return 0f;
            falls = Vector3.Dot(MixFlat(h.normal), dir) > 0f;
            return Vector3.Angle(h.normal, Vector3.up);
        }

        static IEnumerator EdgeJump(Vector3 top, float yaw, string name, bool onIt)
        {
            var him = O.Valley.Player.transform;
            var act = him.GetComponentInChildren<MoveAct>();
            var dir = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            top.y = SnowTop(top);
            O.Move.Place(top, yaw);
            O.Valley.Camera.ResetView(yaw);
            yield return Frames(30);
            Keep();
            GateInput.Hold(Key.W, true);
            float t = 0f;
            bool ready = false;
            float under = 0f, ahead = 0f;
            while (t < 7f && !ready)
            {
                O.Valley.Camera.Yaw = yaw;
                yield return null;
                t += Time.deltaTime;
                if (!him || Cold.Dying) break;
                Keep();
                if (!O.Valley.Player.Grounded || MoveAct.Busy || Free.OnWall) continue;
                under = DegAt(him.position, dir, out bool fallsHere);
                if (onIt)
                {
                    ready = under >= 42f && under <= 61f && fallsHere;
                    continue;
                }
                if (under >= 42f) break;
                for (float d = 0.3f; d < 1f && !ready; d += 0.2f)
                {
                    ahead = DegAt(him.position + dir * d, dir, out bool falls);
                    ready = ahead >= 42f && ahead <= 61f && falls;
                }
            }
            if (!ready)
            {
                GateInput.Hold(Key.W, false);
                Log($"EDGE {name}: never stood there on his feet, not pressed");
                yield return Frames(10);
                yield break;
            }
            edgeTried = true;
            int jumps = act.Jumps;
            float y0 = him.position.y, up = 0f;
            bool held = false;
            var at = him.position;
            yield return GateInput.Tap(Key.Space);
            t = 0f;
            while (t < 1.2f)
            {
                yield return null;
                t += Time.deltaTime;
                if (!him || Cold.Dying)
                {
                    dead = true;
                    break;
                }
                Keep();
                up = Mathf.Max(up, him.position.y - y0);
                held |= Free.OnWall;
            }
            GateInput.Hold(Key.W, false);
            // with the gear he may take the slope after the jump, W is still held
            edgeJumped = act && act.Jumps > jumps && (!held || Free.Gear);
            Log($"EDGE {name}: at {at:0.0}, {under:0} deg under him{(onIt ? "" : $", {ahead:0} ahead")}: {(edgeJumped ? $"JUMPS, {up:0.00} m up" : $"NO JUMP ({up:0.00} m up)")}, took hold {held}{(dead ? ", DIED" : "")}");
            if (dead) yield break;
            if (Free.OnWall) yield return GateInput.Tap(Key.LeftCtrl);
            yield return Wait(1);
        }
    }
}
