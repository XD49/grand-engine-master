using System.Collections;
using GE.Survival.AnimMix;
using GE.Survival.Loop.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // CLIMB-SNOW-1: the snow bank east of the hull on seed 2, where W stopped him in the climb (HudGate.Legs with LEGS_ONLY=bank)
    public static partial class HudGate
    {
        static readonly Vector3 bankFrom = new Vector3(38.4f, 0f, -113.7f);

        static object Ask(string f, params object[] with)
        {
            const System.Reflection.BindingFlags all = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
            return typeof(FreeClimber).GetMethod(f, all).Invoke(Free, with);
        }

        static IEnumerator Bank()
        {
            FindSoles();
            badHolds = holds = hangs = 0;
            int stops = 0, n = 0;
            foreach (float aside in new[] { 0f, -0.6f, 0.6f, 1.2f, -1.2f })
            foreach (float yaw in new[] { 63f, 50f, 76f })
            {
                n++;
                var dir = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                var side = Vector3.Cross(Vector3.up, dir);
                var from = bankFrom + side * aside;
                from.y = SnowTop(from);
                O.Move.Place(from, yaw);
                O.Valley.Camera.ResetView(yaw);
                yield return Frames(30);
                var him = O.Valley.Player.transform;
                string name = $"BANK {n} ({aside:0.0} m aside, {yaw:0} deg)";
                GateInput.Hold(Key.W, true);
                float t = 0f, still = 0f, far = 0f;
                var mark = him.position;
                string last = "";
                bool stuck = false;
                int lost = 0;
                while (t < 16f && far < 8f)
                {
                    O.Valley.Camera.Yaw = yaw;
                    yield return null;
                    Keep();
                    t += Time.deltaTime;
                    still += Time.deltaTime;
                    far = MixFlat(him.position - from).magnitude;
                    if ((him.position - mark).magnitude > 0.3f)
                    {
                        mark = him.position;
                        still = 0f;
                    }
                    string say = $"on {Free.OnWall}, {Free.Note} | {Free.Way}";
                    if (n <= 3 && say != last && Free.OnWall != false)
                    {
                        Log($"{name}: {t:0.0} s {him.position:0.00} {say}");
                        last = say;
                    }
                    // the test's own key goes lost at times (a keyboard of Unity's own takes its place): pressed again, said
                    if (still > 0.5f && !Free.OnWall && O.Valley.Player.Move == Vector2.zero && lost < 5)
                    {
                        lost++;
                        Log($"{name}: the test's own W was lost at {t:0.0} s, pressed again");
                        GateInput.Hold(Key.W, false);
                        yield return Frames(2);
                        GateInput.Hold(Key.W, true);
                        still = 0f;
                    }
                    if (still < 3f) continue;
                    stuck = true;
                    stops++;
                    Log($"{name}: STOPPED at {him.position:0.00}, on the wall {Free.OnWall}; {say}; {Insides()}");
                    if (Free.OnWall) BankGround();
                    else BankFeet(dir);
                    break;
                }
                GateInput.Hold(Key.W, false);
                Log($"{name}: {(stuck ? "stopped" : "goes on")}, {far:0.0} m in {t:0.0} s, {him.position.y - from.y:0.0} m up");
                if (Free.OnWall) yield return GateInput.Tap(Key.LeftCtrl);
                yield return Frames(20);
            }
            Say(stops == 0, $"BANK seed 2, W up the snow bank east of the hull: he stopped {stops} times in {n}");
        }

        // on his feet: what stands in front of him
        static void BankFeet(Vector3 dir)
        {
            var w = O.Valley.Player;
            var at = w.transform.position;
            Log($"   on his feet: grounded {w.Grounded}, controller {w.Controller.velocity:0.00} m/s, on {w.Controller.collisionFlags}, enabled {w.enabled}, keys {(Keyboard.current != null && Keyboard.current.wKey.isPressed)}, hurt {Cold.Health:0}, stamina {Free.Body.Stamina:0}, snow {SnowTop(at) - at.y:0.00}");
            foreach (var c in Physics.OverlapSphere(at + Vector3.up * 0.9f, 1.3f, ~0, QueryTriggerInteraction.Collide))
            {
                if (c.transform.IsChildOf(w.transform)) continue;
                var near = c is MeshCollider m && !m.convex || c is TerrainCollider ? at : c.ClosestPoint(at + Vector3.up * 0.9f);
                Log($"   near him: {c.name} ({c.GetType().Name}, trigger {c.isTrigger}, layer {LayerMask.LayerToName(c.gameObject.layer)}), {Vector3.Dot(near - at, dir):0.00} m on, {near.y - at.y:0.00} m up, passes {Physics.GetIgnoreCollision(c, w.Controller)}");
            }
            foreach (float up in new[] { 0.15f, 0.4f, 0.9f, 1.5f })
                if (Physics.Raycast(at + Vector3.up * up, dir, out var h, 1.5f, ~(1 << w.gameObject.layer), QueryTriggerInteraction.Ignore))
                    Log($"   {up:0.00} m up a ray ahead meets {h.collider.name} at {h.distance:0.00} m, {Vector3.Angle(h.normal, Vector3.up):0} deg");
        }

        // what the climb sees over the crest
        static void BankGround()
        {
            var hips = (Vector3)Inner("Hips");
            float yaw = (float)Inner("yaw");
            var f = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            var r = Vector3.Cross(Vector3.up, f);
            var q = Climb.Query();
            Log($"   hips {hips:0.00}, the face {Free.FaceDeg:0.0} deg, on it down to {Inner("WalkTop")}");
            foreach (float sd in new[] { 0f, 0.3f, -0.3f })
            {
                string row = "";
                for (float d = -0.3f; d < 2.4f; d += 0.2f)
                {
                    var o = hips + r * sd + f * d;
                    o.y = hips.y + 1.7f;
                    if (!LedgeFind.Down(q, o, 4f, out var g, out var gn, out bool land))
                    {
                        row += $" {d:0.0}: none;";
                        continue;
                    }
                    bool keeps = (bool)Ask("Keeps", g);
                    bool inside = (bool)Ask("Inside", g + Vector3.up * 0.02f);
                    row += $" {d:0.0}: {g.y - hips.y:0.00} m {Vector3.Angle(gn, Vector3.up):0} deg{(land ? "" : " thing")}{(keeps ? " keeps" : "")}{(inside ? " INSIDE" : "")};";
                }
                Log($"   the ground {sd:0.0} aside, ahead of his hips:{row}");
            }
        }
    }
}
