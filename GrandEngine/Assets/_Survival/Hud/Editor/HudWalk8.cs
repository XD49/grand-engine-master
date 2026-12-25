using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.AnimMix;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Snow;
using GE.Survival.Terrain;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // CLIMB-SNOW-1 (the Lead, 12-25): W alone from where he wakes, 8 ways, 40 m each (HudGate.Legs with LEGS_ONLY=walk8).
    // No climb on ground under 42 degrees, none on a way down, and he is never left hanging where W and S do nothing.
    // It also looks how deep his drawn feet are under the snow top while he climbs. GE_FROMTOP=on: the rule as it was before.
    public static partial class HudGate
    {
        const float WalkTo = 40f;
        static readonly float[] headings = { 0f, 45f, 90f, 135f, 180f, 225f, 270f, 315f, 63f };
        static int badHolds, hangs, holds;
        // where W stopped him last, and whether a run ended with his death (the world loads again by itself after one)
        static Vector3? stopAt;
        static bool dead;
        static Transform[] soles;

        static float SnowTop(Vector3 p) => O.Valley.Ground.SurfaceHeight(p.x, p.z);
        // the snow's own slope there, over 60 cm, and the way down it
        static float SnowDeg(Vector3 p, out Vector3 down)
        {
            const float d = 0.3f;
            var g = new Vector3(SnowTop(p + Vector3.right * d) - SnowTop(p - Vector3.right * d), 0f, SnowTop(p + Vector3.forward * d) - SnowTop(p - Vector3.forward * d)) / (2f * d);
            down = -g.normalized;
            return Mathf.Atan(g.magnitude) * Mathf.Rad2Deg;
        }
        // what is under a point: the thing's name and its angle
        static string Below(Vector3 p, out float deg)
        {
            deg = 0f;
            if (!LedgeFind.Ray(Climb.Query(), p + Vector3.up * 0.8f, Vector3.down, 2.5f, out var h)) return "nothing";
            deg = Vector3.Angle(h.normal, Vector3.up);
            return LedgeFind.IsTerrain(h.collider) ? "ground" : h.collider.name;
        }
        // how deep the lower toe is, straight down from the snow top and from the solid ground under it, m; and the loose snow there
        static void ToeDeep(out float snow, out float solid, out float loose)
        {
            var t = soles[0].position.y < soles[1].position.y ? soles[0].position : soles[1].position;
            snow = SnowTop(t) - t.y;
            solid = LedgeFind.Ray(Climb.Query(), t + Vector3.up * 1.2f, Vector3.down, 3f, out var h) ? h.point.y - t.y : float.NaN;
            loose = O.Valley.Ground is GE.Survival.Core.IFirmGround f ? f.LooseDepth(t.x, t.z) : 0f;
        }

        static void FindSoles()
        {
            var an = Climb.Mix.Anim;
            soles = new[] { an.GetBoneTransform(HumanBodyBones.LeftToes), an.GetBoneTransform(HumanBodyBones.RightToes) };
        }

        static IEnumerator Walk8(Vector3 start, List<Spot> steep)
        {
            bool old = System.Environment.GetEnvironmentVariable("GE_FROMTOP") == "on";
            var FreeSettings = Free.S;
            bool was = Free.S.slopeFromTop;
            Free.S.slopeFromTop = old;
            badHolds = hangs = holds = 0;
            FindSoles();
            Log($"WALK8 seed {Object.FindAnyObjectByType<TerrainOne>()?.Seed}; the rule {(old ? "BEFORE: slopes taken from the brink" : "NOW: no hold on the way down")}; from {start:0.0}");
            dead = false;
            foreach (float yaw in headings)
            {
                stopAt = null;
                yield return Walk1(start, yaw, $"{yaw:0} deg", WalkTo, 90f);
                if (dead) break;
                if (stopAt == null) continue;
                // is it the new rule? the same last metres again, both rules in turn
                var s0 = stopAt.Value - Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 4f;
                int b0 = badHolds, h0 = holds, g0 = hangs;
                for (int i = 0; i < 6 && !dead; i++)
                {
                    Free.S.slopeFromTop = i % 2 == 1;
                    yield return Walk1(s0, yaw, $"   again from 4 m before, the rule {(i % 2 == 1 ? "before" : "now")}", 9f, 14f);
                    // the old rule's own holds are not counted
                    if (i % 2 == 1) (badHolds, holds, hangs) = (b0, h0, g0);
                }
                Free.S.slopeFromTop = old;
            }
            Say(badHolds == 0, $"WALK8 {headings.Length} ways of {WalkTo:0} m, W alone: he took hold {holds} times, {badHolds} of them on ground under 42 degrees or on the way down");
            Say(hangs == 0, $"WALK8 left hanging where neither W nor S moves him: {hangs} times");
            // over the edge and up again at the steepest snow near him: the same drops from above and from below
            int n = 0;
            int bad0 = badHolds;
            int hang0 = hangs;
            foreach (var (top, s) in Drops(start, steep))
            {
                n++;
                float up = Mathf.Atan2(s.Into.x, s.Into.z) * Mathf.Rad2Deg;
                yield return Walk1(top, up + 180f, $"drop {n} ({s.Height:0} deg, {top.y - s.Feet.y:0.0} m), down", 9f, 12f);
                if (!dead) yield return Walk1(s.Feet, up, $"drop {n}, up", 9f, 14f);
                if (dead) break;
            }
            Say(badHolds == bad0 && hangs == hang0, $"WALK8 {n} snow drops walked down and up: wrong holds {badHolds - bad0}, hangs {hangs - hang0}");
            Say(!dead, "WALK8 no walk killed him");
            FreeSettings.slopeFromTop = was;
        }

        // the steepest snow near him with a place to stand on above it
        static List<(Vector3 top, Spot s)> Drops(Vector3 start, List<Spot> steep)
        {
            var l = new List<(Vector3, Spot)>();
            var used = new List<Vector3>();
            foreach (var s in steep.Where(q => q.Height is > 42f and < 58f).OrderBy(q => (q.Feet - start).sqrMagnitude))
            {
                if (l.Count >= 12) break;
                if (used.Any(u => (u - s.Feet).magnitude < 5f)) continue;
                var top = s.Feet + s.Into * 5f;
                top.y = SnowTop(top);
                if (top.y - s.Feet.y < 1.5f || SnowDeg(top, out _) > 30f) continue;
                if (Physics.CheckCapsule(top + Vector3.up * 0.5f, top + Vector3.up * 1.6f, 0.3f, ~0, QueryTriggerInteraction.Ignore)) continue;
                used.Add(s.Feet);
                // a fall from there may kill him and the world would load again: only told
                if (top.y - s.Feet.y > 6f)
                {
                    Log($"WALK8 not walked: a drop of {top.y - s.Feet.y:0.0} m at {s.Feet:0.0}, {s.Height:0} deg at its foot");
                    continue;
                }
                l.Add((top, s));
            }
            return l;
        }

        static IEnumerator Walk1(Vector3 from, float yaw, string name, float far, float most)
        {
            var him = O.Valley.Player.transform;
            var dir = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            from.y = SnowTop(from);
            O.Move.Place(from, yaw);
            O.Valley.Camera.ResetView(yaw);
            yield return Frames(30);
            Keep();
            from = him.position;
            var mark = from;
            float t = 0f, markT = 0f, fastest = 0f, walkDeep = -9f, walkMark = -9f;
            float climbDeep = -9f, climbSolid = -9f, climbMark = -9f, climbLoose = 0f, onT = 0f;
            float health = Cold.Health, hurt = 0f, topY = from.y;
            bool on = false;
            int took = 0;
            string end = "";
            string holdSays = "";
            var onAt = Vector3.zero;
            var at = from;
            var pace = new Queue<(float, Vector3)>();
            float slid = 0f, air = 0f;
            int lost = 0;
            int falls0 = WorldPlayer.I.Rig.Body.Falls;
            GateInput.Hold(Key.W, true);
            while (t < most)
            {
                O.Valley.Camera.Yaw = yaw;
                yield return null;
                float dt = Time.deltaTime;
                t += dt;
                if (Cold) hurt += Mathf.Max(0f, health - Cold.Health);
                if (!him || Cold.Dying)
                {
                    dead = true;
                    end = $"DIED, last at {at:0.0}";
                    break;
                }
                Keep();
                health = Cold.Health;
                var p = him.position;
                at = p;
                float out_ = new Vector2(p.x - from.x, p.z - from.z).magnitude;
                ToeDeep(out float snow, out float solid, out float loose);
                float markIn = SnowTop(p) - p.y;
                // how fast he really goes, over a fifth of a second, height too
                pace.Enqueue((t, p));
                while (pace.Count > 2 && t - pace.Peek().Item1 > 0.2f) pace.Dequeue();
                if (t - pace.Peek().Item1 > 0.15f) fastest = Mathf.Max(fastest, (p - pace.Peek().Item2).magnitude / (t - pace.Peek().Item1));
                if (Climb.SteepSliding || WorldPlayer.I.Rig.Body.Sliding) slid += dt;
                if (!O.Valley.Player.Grounded) air += dt;
                bool wall = Free.OnWall;
                if (wall && !on)
                {
                    holds++;
                    took++;
                    onT = 0f;
                    onAt = p;
                    var hold = Free.P;
                    float snowDeg = SnowDeg(hold, out var down);
                    string on_ = Below(hold, out float solidDeg);
                    bool wayDown = Vector3.Dot(down, dir) > 0.26f && Vector3.Dot(MixFlat(Free.N), dir) > 0f;
                    bool wrong = Free.FaceDeg < 42f || wayDown;
                    if (wrong) badHolds++;
                    holdSays += $" | {t:0.0} s, {out_:0.0} m out at {p:0.0}: TOOK HOLD of {on_}, the face {Free.FaceDeg:0} deg, the snow top there {snowDeg:0} deg, loose snow {(O.Valley.Ground is GE.Survival.Core.IFirmGround f ? f.LooseDepth(hold.x, hold.z) : 0f):0.00} m, {(wayDown ? "going DOWN" : "going up")}{(wrong ? " WRONG" : "")}";
                }
                if (!wall && on) holdSays += $"; off after {onT:0.0} s ({Free.LastExit})";
                on = wall;
                if (wall)
                {
                    onT += dt;
                    if (Inner("outW") is float w && w >= 1f)
                    {
                        if (snow > climbDeep) climbLoose = loose;
                        climbDeep = Mathf.Max(climbDeep, snow);
                        climbSolid = Mathf.Max(climbSolid, solid);
                        climbMark = Mathf.Max(climbMark, markIn);
                    }
                }
                else if (O.Valley.Player.Grounded)
                {
                    walkDeep = Mathf.Max(walkDeep, snow);
                    walkMark = Mathf.Max(walkMark, markIn);
                }
                if (out_ >= far)
                {
                    end = "the whole way";
                    break;
                }
                if ((p - mark).magnitude > 0.3f)
                {
                    mark = p;
                    markT = 0f;
                }
                markT += dt;
                // the test's own key goes lost at times (a keyboard of Unity's own takes its place): pressed again, and counted
                if (markT > 0.5f && O.Valley.Player.Move == Vector2.zero && !Free.OnWall && lost < 5)
                {
                    lost++;
                    markT = 0f;
                    GateInput.Hold(Key.W, false);
                    yield return Frames(3);
                    GateInput.Hold(Key.W, true);
                    yield return Frames(3);
                }
                if (markT < 3f) continue;
                // W does nothing for 3 s: does S?
                bool hung = Free.OnWall || Climb.Mix.Climbing;
                stopAt = p;
                Below(p, out float downDeg);
                string by = $"the ground under him {downDeg:0} deg, the snow top {SnowDeg(p, out _):0}, he says {O.Valley.Player.Speed:0.0} m/s, told {O.Valley.Player.Move}, grounded {O.Valley.Player.Grounded}, busy {GE.Survival.Move.MoveAct.Busy}, stamina {WorldPlayer.I.Rig.Body.Stamina:0}, state '{Climb.Mix.State}', {Free.Note}, near him {Near(p)}";
                GateInput.Hold(Key.W, false);
                GateInput.Hold(Key.S, true);
                var s0 = him.position;
                float st = 0f;
                while (st < 3f && (him.position - s0).magnitude < 0.3f)
                {
                    O.Valley.Camera.Yaw = yaw;
                    yield return null;
                    Keep();
                    st += Time.deltaTime;
                }
                GateInput.Hold(Key.S, false);
                bool freed = (him.position - s0).magnitude >= 0.3f;
                if (!freed) hangs++;
                end = $"{(hung ? "HELD IN A CLIMB" : "stopped")} at {p:0.00} ({by}); S {(freed ? $"moves him after {st:0.0} s" : "does NOT move him: HANGS")}";
                break;
            }
            GateInput.Hold(Key.W, false);
            if (dead)
            {
                Log($"WALK8 {name}: {end}, after {t:0.0} s, {new Vector2(at.x - from.x, at.z - from.z).magnitude:0.0} m on and {from.y - at.y:0.0} m down; fastest {fastest:0.0} m/s, hurt before it {hurt:0.0}; {took} holds{holdSays}");
                yield break;
            }
            float gone = new Vector2(him.position.x - from.x, him.position.z - from.z).magnitude;
            Log($"WALK8 {name}: {gone:0.0} m in {t:0} s, {(end == "" ? "time over" : end)}; {(took == 0 ? "no climb" : $"{took} holds")}; fastest {fastest:0.0} m/s, sliding {slid:0.0} s, in the air {air:0.0} s, falls {WorldPlayer.I.Rig.Body.Falls - falls0}, hurt {hurt:0.0} (machines too), height {him.position.y - from.y:+0.0;-0.0} m; toe under the snow top at most: walking {walkDeep * 100f:0} cm (his marker {walkMark * 100f:0}){(lost > 0 ? $"; the test lost its key {lost} times" : "")}{(took == 0 ? "" : $", CLIMBING {climbDeep * 100f:0} cm (loose snow there {climbLoose * 100f:0}; under the solid ground {climbSolid * 100f:0}; his marker {climbMark * 100f:0})")}{holdSays}");
            if (Free.OnWall) yield return GateInput.Tap(Key.LeftCtrl);
            yield return Frames(10);
        }
        static string Near(Vector3 p)
        {
            var c = O.Valley.Player.Controller;
            var l = Physics.OverlapCapsule(p + Vector3.up * 0.4f, p + Vector3.up * 1.4f, 0.5f, ~0, QueryTriggerInteraction.Ignore);
            return string.Join(", ", l.Where(q => q != c && !q.transform.IsChildOf(c.transform) && !Physics.GetIgnoreCollision(q, c)).Select(q => q.name).Distinct());
        }
        static Vector3 MixFlat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
