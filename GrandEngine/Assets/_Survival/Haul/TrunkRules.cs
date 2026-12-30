using System;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Haul
{
    // TRUNK-1: one felled trunk the player drags by one end. Pure rules (no MonoBehaviour, no Rigidbody), so the same inputs
    // give the same end points everywhere (co-op: the host owns the state, clients see the ends).
    //  - mass from the size: dry wood per m3 x the cylinder, plus the water in it (wetness = water / dry wood, the fire rules' word);
    //  - held by one end, that end is off the ground: the hands carry (1 - groundShare) of the weight (at most maxLiftKg; that is
    //    the carried load the walker feels) and the ground bears the rest. Resistance F = ground kg x g x (mu x cos + sin along);
    //    mu by what the front meets (packed trail / crust, shallow loose, deeper loose ploughs by its depth, bare, ice);
    //  - the person: pulls at most maxPullN (more = stuck: cut it shorter or stamp a trail), at most pullPowerW (speed = power / force);
    //  - downhill: static friction holds it until the slope passes mu_s; once moving, kinetic friction (lower) is what holds it,
    //    so a trunk dragged across a slope between the two angles keeps creeping. Before it runs, the pull goes SLACK (the force
    //    needed drops to nothing) and it starts slow: readable. The hands brake it up to holdN; past that the grip is lost and a
    //    trunk sliding into the body shoves it.
    [Serializable]
    public sealed class TrunkSettings
    {
        /// <summary>Dry wood per m3 of trunk, kg. Spruce: specific gravity 0.35-0.36 (USDA Wood Handbook); its water comes on top by its wetness. ONE-WEIGHT remainder (home 12-30): the row wood_dry_trunk in Tables/materials.csv (360 as before; its own row, not wood's 500)</summary>
        public float dryKgM3 => Density("wood_dry_trunk", 360f);
        static float Density(string material, float before) // ONE-WEIGHT remainder (home 12-30): the density from Tables/materials.csv, as Fire/Materials.KgM3 reads it; a missing row keeps the number before
        {
            try { var t = TableReader.Get("materials"); if (t.Has(material) && t[material].Has("density")) return t[material].Number("density"); }
            catch (System.Collections.Generic.KeyNotFoundException) { }
            if (told.Add(material)) Debug.LogWarning($"MATERIALS: no density for {material} in Tables/materials.csv; {before} kg/m3 as before");
            return before;
        }
        static readonly System.Collections.Generic.HashSet<string> told = new System.Collections.Generic.HashSet<string>();
        [Tooltip("Water / dry wood of the debug trunk (a dead standing tree: the fire scene's deadWet)")] public float spawnWet = 0.12f;
        [Header("The axe on a lying trunk")]
        [Tooltip("One round cut off an end, m (0.33 m of the 0.40 m dead tree = about 15 kg dry: one round, one load in the hands)")] public float cutM = 0.33f;
        [Tooltip("Axe blows per cut, on a trunk fullCutDiaM thick or more")] [Min(1)] public int blowsPerCut = 4;
        [Tooltip("FOREST-1 Lead: a cut through a stem thinner than this is one blow, m")] public float oneBlowDiaM = 0.15f;
        [Tooltip("FOREST-1 Lead: from this thickness on, a cut takes blowsPerCut (between: scaled), m")] public float fullCutDiaM = 0.4f;
        [Tooltip("A rest shorter than this goes with the last round, m")] public float minLengthM = 0.6f;
        [Tooltip("CUT-1: cut in two at the side: no piece shorter than this, m")] public float minPieceM = 0.5f;
        [Tooltip("TRUNK9 Lead: standing (along the trunk) within this of an end, the axe takes a round off that end; elsewhere it cuts in two where he stands, m")] public float endZoneM = 0.6f;
        [Tooltip("F: released before this it is a tap (pick up, grab or drop an end); held past it the axe swings, s")] public float holdS = 0.3f;
        [Header("Friction (kinetic) by what the front meets")]
        [Tooltip("Wood on packed snow or crust (a trail)")] public float muPacked = 0.10f;
        [Tooltip("Wood on shallow loose snow over crust (up to a third of the trunk's radius deep)")] public float muShallow = 0.13f;
        [Tooltip("Ploughing: extra mu at ploughFullM of loose snow, growing with the depth past a third of the radius")] public float muPlough = 0.10f;
        [Tooltip("Loose depth at which the plough is full, m")] public float ploughFullM = 0.5f;
        [Tooltip("Bare frozen ground, rock, rubble")] public float muBare = 0.45f;
        [Tooltip("Bare ice")] public float muIce = 0.05f;
        [Tooltip("Static friction = kinetic x this (a still trunk needs more to start)")] public float staticFactor = 1.3f;
        [Tooltip("Under this loose depth the ground counts as packed / bare, m")] public float thinM = 0.03f;
        [Header("The person")]
        [Tooltip("Share of the weight the ground bears with the held end lifted")] [Range(0.3f, 1f)] public float groundShare = 0.58f;
        [Tooltip("The most the hands lift, kg (a heavier trunk's end drags lower: the ground bears the rest)")] public float maxLiftKg = 70f;
        [Tooltip("The most a person pulls, N (more needed = stuck)")] public float maxPullN = 270f;
        [Tooltip("Sustained pulling power, W (speed = power / force)")] public float pullPowerW = 55f;
        [Tooltip("Never faster than this when pulling, m/s")] public float pullTopMs = 1.4f;
        [Tooltip("The most the hands hold back against a sliding trunk, N (more = the grip is lost)")] public float holdN = 350f;
        [Tooltip("Body centre to the held end when the pull is taut, m")] public float reachM = 1.1f;
        [Tooltip("A trunk that comes on by itself stops this close to the body while held, m")] public float nearM = 0.6f;
        [Tooltip("Body radius for the shove, m")] public float bodyR = 0.35f;
        [Header("Reading")]
        [Tooltip("Held and the pull needed is under this share of the flat pull: SLACK (the sign it wants to run)")] public float slackShare = 0.25f;
        [Tooltip("Moving by itself under this speed: CREEPING, m/s")] public float creepMs = 0.6f;
        [Tooltip("The trunk lies this share of its radius into the surface")] [Range(0f, 1f)] public float sink = 0.3f;
        [Tooltip("An end rises or drops onto a height step at most this fast, m/s (eased, never snapped)")] public float easeYMs = 1.2f;
        [Tooltip("A held end may run ahead of the body's walk by at most this (plus its own downhill run), m/s")] public float outrunMs = 0.1f;
        [Tooltip("A taut pull takes up the slack over this long, s (the trunk trails the body, it never snaps after it)")] public float catchUpS = 0.25f;
        [Tooltip("Stuck stays the one state while the body is still this close to taut, m (no flicker)")] public float stuckKeepM = 0.3f;
    }

    public struct Trunk
    {
        public Vector3 Head, Tail;     // the held end and the other; y = the axis height
        public Vector2 Vel;            // the trunk's flat velocity, m/s (free motion)
        public float Kg, Radius;
        public float Wet;              // water / dry wood (the fire rules' wetness): Kg = dry wood x (1 + Wet)
        public bool Held;
        public float StuckT;           // seconds it has refused to move (0 = not stuck)
        public Vector2 BodyPrev; public bool HasBody;
        public float EaseT;            // seconds left of the settle after a spawn or a pick-up: it follows the body only, no run of its own // where the puller was last step (its speed paces the pull)
        public float Length => Vector2.Distance(new Vector2(Head.x, Head.z), new Vector2(Tail.x, Tail.z));
        public Vector3 Centre => (Head + Tail) * 0.5f;
        public static float Mass(float length, float radius, float dryKgM3, float wet) => Mathf.PI * radius * radius * length * dryKgM3 * (1f + Mathf.Max(0f, wet));
        public float DryKg => Kg / (1f + Mathf.Max(0f, Wet));
        // the hands lift the held end: what they carry (the walker's load) and what the ground still bears
        public float LiftKg(TrunkSettings s) => Held ? Mathf.Min(Kg * (1f - s.groundShare), s.maxLiftKg) : 0f;
        public float GroundKg(TrunkSettings s) => Kg - LiftKg(s);
        public static Trunk Make(Vector3 head, Vector3 tail, float radius, TrunkSettings s, float wet = -1f)
        {
            if (wet < 0f) wet = s.spawnWet;
            return new Trunk { Head = head, Tail = tail, Radius = radius, Wet = wet, Kg = Mass(Vector2.Distance(new Vector2(head.x, head.z), new Vector2(tail.x, tail.z)), radius, s.dryKgM3, wet) };
        }
    }

    public enum TrunkState { Still, Pulled, Slack, Stuck, Creeping, Sliding, Braked }

    public struct TrunkStep
    {
        public TrunkState State;
        public float PullN;      // what the hands give (pulling or holding back), N
        public float NeedN;      // what moving it toward the body would take (<= 0: it comes by itself), N
        public float WantN;      // stuck: what it would take to move it from here (still: with its static friction), N
        public float LoadKg;     // felt as carried load
        public float Mu, SlopeDeg, AlongDeg; // friction at the front, the fall line's slope, the slope along the pull (+ = up)
        public float Speed;      // m/s the trunk moved this step
        public bool LostGrip;    // this step the hands let go
        public Vector2 BodyFix;  // move the body by this (a taut pull holds it back; a running trunk shoves it)
        public bool Moved;
        public string Word => State switch
        {
            TrunkState.Pulled => "pulling", TrunkState.Slack => "slack", TrunkState.Stuck => "stuck: too heavy here",
            TrunkState.Creeping => "creeping", TrunkState.Sliding => "sliding", TrunkState.Braked => "holding it back", _ => "still"
        };
    }

    public static class TrunkRules
    {
        public const float G = 9.81f;
        static Vector2 Flat(Vector3 v) => new Vector2(v.x, v.z);

        // mu of what lies at (x, z), with the plough for loose snow ahead (depth over the trunk's thickness)
        public static float Mu(TrunkSettings s, IFirmGround g, float x, float z, float radius)
        {
            if (!g.Contains(x, z)) return s.muBare;
            float loose = g.LooseDepth(x, z), snow = g.SnowDepth(x, z);
            if (loose > s.thinM) { float r3 = radius / 3f; return s.muShallow + s.muPlough * Mathf.Clamp01((loose - r3) / Mathf.Max(0.05f, s.ploughFullM - r3)); }
            if (snow - loose > s.thinM || snow > s.thinM) return s.muPacked;
            return g.Kind(x, z) == GroundKind.Ice ? s.muIce : s.muBare;
        }
        // the slope is read over most of the trunk's length (a trunk lies across its own groove and small bumps)
        public static float SlopeSpan(in Trunk t) => Mathf.Max(0.75f, t.Length * 0.4f);
        // the surface's rise per metre (x, z) around a point
        public static Vector2 Gradient(IGroundQuery g, Vector2 p, float d = 0.75f)
            => new Vector2(g.SurfaceHeight(p.x + d, p.y) - g.SurfaceHeight(p.x - d, p.y), g.SurfaceHeight(p.x, p.y + d) - g.SurfaceHeight(p.x, p.y - d)) / (2f * d);

        // the resistance to moving the trunk along u (flat unit vector), N: friction + the climb (negative = it goes by itself)
        public static float Need(TrunkSettings s, IFirmGround g, in Trunk t, Vector2 u, out float mu, out float alongDeg)
        {
            var c = Flat(t.Centre); var grad = Gradient(g, c, SlopeSpan(t)); var front = Flat(t.Head) + u * (t.Radius + 0.3f);
            mu = Mu(s, g, front.x, front.y, t.Radius);
            float rise = Vector2.Dot(grad, u); float slope = grad.magnitude;
            float cos = 1f / Mathf.Sqrt(1f + slope * slope), sinAlong = rise / Mathf.Sqrt(1f + rise * rise);
            alongDeg = Mathf.Atan(rise) * Mathf.Rad2Deg;
            return t.GroundKg(s) * G * (mu * cos + sinAlong);
        }

        // one step. body = the body's centre (flat); the walker should then be moved by BodyFix.
        public static TrunkStep Step(TrunkSettings s, IFirmGround g, ref Trunk t, Vector3 body, float dt)
        {
            var r = new TrunkStep(); if (dt <= 0f) return r;
            var head = Flat(t.Head); var c = Flat(t.Centre); var b = Flat(body);
            var grad = Gradient(g, c, SlopeSpan(t)); float slope = grad.magnitude; var down = slope > 1e-5f ? -grad / slope : Vector2.zero;
            float cos = 1f / Mathf.Sqrt(1f + slope * slope), sin = slope * cos;
            r.SlopeDeg = Mathf.Atan(slope) * Mathf.Rad2Deg;
            float gkg = t.GroundKg(s), flatNeed = gkg * G * s.muPacked;

            // free motion first: what gravity and friction alone would do
            var dirFree = t.Vel.sqrMagnitude > 1e-4f ? t.Vel.normalized : down;
            var front = Flat(t.Head) + dirFree * (t.Radius + 0.3f);
            float muK = Mu(s, g, front.x, front.y, t.Radius), muS = muK * s.staticFactor;
            bool moving = t.Vel.sqrMagnitude > 0.02f * 0.02f;
            bool goes = moving ? sin > 0f : sin > muS * cos; // still: static friction holds it below mu_s
            Vector2 vel = t.Vel;
            if (goes || moving)
            {
                vel += down * (G * sin) * dt;                                  // gravity along the fall line
                float fr = muK * G * cos * dt; float v = vel.magnitude;        // kinetic friction against the motion
                vel = v > fr ? vel * ((v - fr) / v) : Vector2.zero;
            }
            else if (!t.Held) vel = Vector2.zero; // CUT-1: a lying trunk under the moving speed that static friction holds is still (a left-over
                                                  // 0.01 m/s kept a cut piece "creeping" on the flat for ever)
            float netFree = gkg * G * Mathf.Max(0f, sin - muK * cos);          // the pull downhill friction does not hold

            Vector2 move = Vector2.zero;
            if (t.Held)
            {
                var toBody = b - head; float dist = toBody.magnitude; var u = dist > 1e-4f ? toBody / dist : -down;
                r.NeedN = Need(s, g, t, u, out r.Mu, out r.AlongDeg);
                float along = Vector2.Dot(vel, u);
                if (dist > s.reachM && (r.NeedN > 0f || !moving))
                {
                    // a taut pull: the trunk follows at what the person can give (and keeps any motion of its own across the pull,
                    // so a trunk dragged along a slope steeper than its kinetic angle drifts down while you pull: the creep).
                    // A still trunk first needs its static friction overcome; a moving one stops where its pull passes maxPullN (TRUNK5).
                    float need = moving ? r.NeedN : r.NeedN + gkg * G * r.Mu * (s.staticFactor - 1f) * cos;
                    float can = need > s.maxPullN ? 0f : Mathf.Min(s.pullTopMs, s.pullPowerW / Mathf.Max(1f, need));
                    // the slack is taken up eased (over catchUpS), never in one step: the trunk does not outrun the body
                    float bodyAlong = t.HasBody ? Mathf.Max(0f, Vector2.Dot(b - t.BodyPrev, u) / dt) : 0f;
                    float closing = Mathf.Max(along, Mathf.Min(can, bodyAlong + (dist - s.reachM) / Mathf.Max(dt, s.catchUpS)));
                    if (need > s.maxPullN) { r.WantN = need; r.State = TrunkState.Stuck; r.PullN = s.maxPullN; closing = 0f; t.StuckT += dt; }
                    else if (closing > along + 1e-3f || r.NeedN >= s.slackShare * flatNeed) { r.PullN = Mathf.Max(0f, need); r.State = TrunkState.Pulled; } // keeping it going takes force: pulling
                    else r.State = TrunkState.Slack; // it comes by itself
                    vel = u * closing + (vel - u * along);
                    move = vel * dt;
                    // the body can not be further than the trunk lets it (it pulls the person back)
                    var after = head + move; var off = b - after; float od = off.magnitude;
                    if (od > s.reachM + 0.05f) r.BodyFix = -off / od * (od - s.reachM - 0.05f);
                }
                else if (vel.sqrMagnitude > 1e-6f)
                {
                    // it moves by itself: the hands hold it back if they can
                    if (netFree > s.holdN) { t.Held = false; r.LostGrip = true; move = vel * dt; r.State = TrunkState.Sliding; }
                    else
                    {
                        // kept between nearM and reachM of the body, but eased: the head moves at most as fast as it was going or
                        // as a pull can take it (a body that jumps away is held back instead, never followed by a teleport)
                        move = vel * dt; var after = head + move; var off = after - b; float od = off.magnitude; bool near = false;
                        if (od > s.reachM) { after = b + off / od * s.reachM; }
                        else if (od < s.nearM) { after = b + (od > 1e-4f ? off / od : -u) * s.nearM; near = true; }
                        // a pull or a push (the body walking into the end) goes at what the person can give, like a pull
                        float pushNeed = near ? Need(s, g, t, -u, out _, out _) : r.NeedN;
                        float give = pushNeed > s.maxPullN ? 0f : Mathf.Min(s.pullTopMs, s.pullPowerW / Mathf.Max(1f, pushNeed));
                        move = Vector2.ClampMagnitude(after - head, Mathf.Max(vel.magnitude, give) * dt);
                        if (near) { var tb = b - head; float tbl = tb.magnitude; if (tbl > 1e-4f) { float into = Vector2.Dot(vel, tb / tbl); if (into > 0f) vel -= tb / tbl * into; } }
                        var off2 = b - (head + move); float od2 = off2.magnitude;
                        if (od2 > s.reachM + 0.05f) r.BodyFix = -off2 / od2 * (od2 - s.reachM - 0.05f);
                        else if (od2 < s.nearM - 0.02f) r.BodyFix = (od2 > 1e-4f ? off2 / od2 : u) * (s.nearM - 0.02f - od2); // the end stops the body
                        r.PullN = netFree; r.State = netFree > 0f ? TrunkState.Braked : TrunkState.Slack;
                        if (move.magnitude < 0.002f) { vel = Vector2.zero; r.State = netFree > 0f ? TrunkState.Braked : TrunkState.Still; }
                    }
                }
                else if (t.StuckT > 0f && dist > s.reachM - s.stuckKeepM && r.NeedN > 0f) { r.State = TrunkState.Stuck; r.PullN = s.maxPullN; t.StuckT += dt; } // still straining: one state, no flicker
                else r.State = r.NeedN < s.slackShare * flatNeed ? TrunkState.Slack : TrunkState.Still;
            }
            else if (vel.sqrMagnitude > 1e-6f)
            {
                move = vel * dt; r.State = vel.magnitude < s.creepMs ? TrunkState.Creeping : TrunkState.Sliding;
            }
            else r.State = TrunkState.Still;
            if (!t.Held && r.State == TrunkState.Still) vel = Vector2.zero;

            // the rule the director asked for: a held end never moves faster than the body walks, plus only what it runs by itself
            // downhill (past its kinetic angle). Any snap, clamp or catch-up beyond that is spread over the next steps.
            if (t.Held && t.HasBody && move.sqrMagnitude > 0f)
            {
                float bodyV = Vector2.Distance(b, t.BodyPrev) / dt, runs = netFree > 0f && t.EaseT <= 0f ? vel.magnitude : 0f;
                float lead = t.EaseT > 0f ? 0f : s.outrunMs; // settling after a spawn or pick-up: only as fast as the body leads it
                float most = (bodyV + runs + lead) * dt;
                if (move.magnitude > most) { move = move.normalized * most; vel = Vector2.ClampMagnitude(vel, bodyV + runs + lead); }
            }

            // apply: a pull drags the head and the tail follows (a rope of the trunk's length); free motion moves the whole trunk
            float len = t.Length;
            if (move.sqrMagnitude > 0f)
            {
                bool pulled = t.Held && Vector2.Dot(move, b - head) > 0f && (r.State == TrunkState.Pulled || r.State == TrunkState.Slack);
                var nh = head + move; var tail = Flat(t.Tail);
                if (!pulled) tail += move;
                var back = tail - nh; tail = nh + (back.sqrMagnitude > 1e-8f ? back.normalized : -move.normalized) * len;
                // the ends follow the surface eased: a height step is climbed or dropped at most easeYMs, never snapped
                float ey = s.easeYMs * dt;
                t.Head = new Vector3(nh.x, Mathf.MoveTowards(t.Head.y, Lie(s, g, nh, t.Radius), ey), nh.y);
                t.Tail = new Vector3(tail.x, Mathf.MoveTowards(t.Tail.y, Lie(s, g, tail, t.Radius), ey), tail.y);
                r.Moved = true; r.Speed = move.magnitude / dt;
                // a trunk running into the body shoves it (the part of its move toward the body)
                if (!t.Held || r.State == TrunkState.Sliding)
                {
                    var q = Closest(Flat(t.Head), Flat(t.Tail), b); var gap = b - q; float gd = gap.magnitude;
                    if (gd < t.Radius + s.bodyR && Vector2.Dot(move, gap) > 0f) r.BodyFix += (gd > 1e-4f ? gap / gd : move.normalized) * (t.Radius + s.bodyR - gd + 0.02f);
                }
            }
            if (r.State == TrunkState.Pulled && r.NeedN < s.slackShare * flatNeed) r.State = TrunkState.Slack;
            t.Vel = r.State == TrunkState.Stuck ? Vector2.zero : vel;
            if (r.State != TrunkState.Stuck) t.StuckT = 0f;
            t.BodyPrev = b + r.BodyFix; t.HasBody = t.Held; t.EaseT = Mathf.Max(0f, t.EaseT - dt);
            if (t.EaseT > 0f && !r.Moved) t.Vel = Vector2.zero; // settling: at rest until the body moves it
            if (r.State == TrunkState.Creeping && vel.magnitude >= s.creepMs) r.State = TrunkState.Sliding;
            r.LoadKg = t.LiftKg(s); // the lifted end, carried
            return r;
        }

        // put the end in the hands at rest: the pull just taut, the body's place known, a settle time before it may run by itself
        public static void TakeHold(TrunkSettings s, ref Trunk t, Vector3 body, float settleS = 1f)
        {
            t.Held = true; t.Vel = Vector2.zero; t.StuckT = 0f; t.BodyPrev = Flat(body); t.HasBody = true; t.EaseT = settleS;
        }
        // lay it on the surface where it is now (after a spawn and its first groove)
        // The axe on a lying trunk: one round of m off an end (the head or the tail). Mass is kept: the round takes its share of the
        // length, so all the rounds add up to the trunk. A rest shorter than minLengthM goes with this round (whole = nothing left).
        // Returns the round's kg (wood + water); `at` = the middle of the round.
        // TRUNK6: how near an end the body must stand to take hold: the held reach plus one round, so the end just cut is still in reach
        // from where the axe stood (the trunk's own collider keeps the body about 1.3 m off a fresh end)
        public static float GrabReachM(TrunkSettings s) => s.reachM + s.cutM + 0.1f;
        // TRUNK6: the length that starts from still with the most the hands give, at this spot (the pull scales with the length on the
        // ground), rounded down to 0.5 m; 0 when not even half a metre would start
        public static float StartableM(TrunkSettings s, float lengthM, float startN)
        {
            if (startN <= s.maxPullN) return lengthM;
            return Mathf.Floor(lengthM * s.maxPullN / startN * 2f) * 0.5f;
        }
        public static float CutEnd(TrunkSettings s, ref Trunk t, bool head, float m, out bool whole, out Vector3 at)
        {
            float len = t.Length; m = Mathf.Max(0.01f, m);
            whole = len - m < s.minLengthM;
            if (whole) { at = t.Centre; float all = t.Kg; t.Kg = 0f; t.Vel = Vector2.zero; return all; }
            var a = head ? t.Head : t.Tail; var b = head ? t.Tail : t.Head; var cut = Vector3.Lerp(a, b, m / len);
            float kg = t.Kg * m / len; at = Vector3.Lerp(a, cut, 0.5f);
            if (head) t.Head = cut; else t.Tail = cut;
            t.Kg -= kg; t.Vel = Vector2.zero; return kg;
        }

        // CUT-1, TRUNK9 Lead: what one hold of the axe does to a lying trunk, by where the body stands ALONG it (alongM: the body
        // projected on the axis, metres from the head): within endZoneM of an end = a round off that end; else cut in two there
        // (both pieces over endZoneM, so never under minPieceM). A piece up to 2 x endZoneM (1.2 m) only gives rounds.
        public enum Cut : byte { None, Round, InTwo }
        public static Cut CutKind(TrunkSettings s, float alongM, float lengthM)
            => alongM <= s.endZoneM || alongM >= lengthM - s.endZoneM ? Cut.Round : lengthM >= 2f * s.minPieceM ? Cut.InTwo : Cut.None;
        // the body projected on the trunk's axis, metres from the head (not clamped: past an end is outside 0..length)
        public static float AlongM(in Trunk t, Vector3 p)
        {
            var h = Flat(t.Head); var ab = Flat(t.Tail) - h; float len = ab.magnitude; return len < 1e-4f ? 0f : Vector2.Dot(Flat(p) - h, ab / len);
        }
        // no stance along it is outside both end zones: rounds only
        public static bool TooShortToCutInTwo(TrunkSettings s, float lengthM) => lengthM <= 2f * s.endZoneM;
        // FOREST-1 Lead: blows for one cut (a round off or a cut in two) follow the stem's thickness: under oneBlowDiaM 1, from
        // fullCutDiaM on blowsPerCut, scaled between
        public static int BlowsToCut(TrunkSettings s, float radiusM)
        {
            float d = radiusM * 2f; if (d < s.oneBlowDiaM) return 1; if (d >= s.fullCutDiaM) return s.blowsPerCut;
            return Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(1f, s.blowsPerCut, (d - s.oneBlowDiaM) / Mathf.Max(1e-4f, s.fullCutDiaM - s.oneBlowDiaM))), 1, s.blowsPerCut);
        }
        // TRUNK9: would this lying trunk start to slide by itself where it lies (the slope past its static friction, as Step's still
        // test reads it)? The hands box warns before a cut that leaves such a piece.
        public static bool WouldSlide(TrunkSettings s, IFirmGround g, in Trunk t)
        {
            var grad = Gradient(g, Flat(t.Centre), SlopeSpan(t)); float slope = grad.magnitude; if (slope < 1e-5f) return false;
            var front = Flat(t.Head) - grad / slope * (t.Radius + 0.3f);
            return slope > Mu(s, g, front.x, front.y, t.Radius) * s.staticFactor;
        }
        // the cut point nearest p, as metres from the head, kept minPieceM off both ends
        public static float CutPointM(TrunkSettings s, in Trunk t, Vector3 p)
        {
            var h = Flat(t.Head); var ab = Flat(t.Tail) - h; float len = ab.magnitude; if (len < 1e-4f) return 0f;
            float m = Vector2.Dot(Flat(p) - h, ab / len); return Mathf.Clamp(m, s.minPieceM, Mathf.Max(s.minPieceM, len - s.minPieceM));
        }
        // cut the trunk in two at m from the head: t keeps head..cut, the returned trunk is cut..tail (its head at the cut).
        // Mass is kept: each piece takes its share of the length; both lie still, neither held.
        public static Trunk CutInTwo(TrunkSettings s, ref Trunk t, float m)
        {
            float len = t.Length; m = Mathf.Clamp(m, 0f, len); var cut = Vector3.Lerp(t.Head, t.Tail, len > 1e-4f ? m / len : 0f);
            var o = t; o.Head = cut; o.Kg = t.Kg * (len > 1e-4f ? (len - m) / len : 0f); o.Held = false; o.Vel = Vector2.zero; o.StuckT = 0f; o.HasBody = false; o.EaseT = 0f;
            t.Tail = cut; t.Kg -= o.Kg; t.Held = false; t.Vel = Vector2.zero; t.StuckT = 0f; t.HasBody = false; t.EaseT = 0f;
            return o;
        }

        public static void Settle(TrunkSettings s, IGroundQuery g, ref Trunk t)
        {
            t.Head.y = Lie(s, g, new Vector2(t.Head.x, t.Head.z), t.Radius); t.Tail.y = Lie(s, g, new Vector2(t.Tail.x, t.Tail.z), t.Radius);
        }
        // the axis height where the trunk lies at p: on the surface, sunk a share of its radius
        public static float Lie(TrunkSettings s, IGroundQuery g, Vector2 p, float radius) => g.SurfaceHeight(p.x, p.y) + radius * (1f - s.sink);
        public static Vector2 Closest(Vector2 a, Vector2 b, Vector2 p)
        {
            var ab = b - a; float l2 = ab.sqrMagnitude; if (l2 < 1e-8f) return a;
            return a + ab * Mathf.Clamp01(Vector2.Dot(p - a, ab) / l2);
        }
    }

    // F as two verbs: a tap (released before holdS) acts on the release; held past holdS it is the axe. Pure, so it is tested.
    public enum Press : byte { None, Tap, HoldStart, Holding }
    public struct TapHold
    {
        public float T; public bool Down;
        public Press Update(bool down, float dt, float holdS)
        {
            if (down)
            {
                if (!Down) { Down = true; T = 0f; return Press.None; }
                float was = T; T += dt;
                return T >= holdS ? (was < holdS ? Press.HoldStart : Press.Holding) : Press.None;
            }
            if (!Down) return Press.None;
            Down = false; return T < holdS ? Press.Tap : Press.None;
        }
    }
}
