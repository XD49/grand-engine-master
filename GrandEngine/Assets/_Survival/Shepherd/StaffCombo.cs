using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    public enum SwingPhase { Off, Winds, Strikes, Follows, Rests }

    // ITS CLOSE ATTACK (the director 2 Jan 2027: "the attack should a slow and large swing... Alot of anticipation. And very fast swing. 3 combo if we can doge
    // it so it but still in the range it keep attacking unless we move away"; "shouldnt be too rigid same rhythm"; "if need to be slow then slow"). Every swing
    // is a row with its own rhythm, and its staff goes where Art's clip has it (SwingSet). Each winds up, turning to the nearest player in reach, holds still
    // for its last moment, strikes, and follows through. Then it looks who is in reach: nobody = it stops; after the last it rests, and begins again.
    // THE HIT SHAPE IS THE STAFF and the weight on it, along the whole way they go while they are fast (harm_s): what is drawn is what hits. What
    // saves him: to be out of its way, or the safe window of his roll (Core's Dodge). All of it is the world's state; players are ids; one strike hits each of them once.
    public sealed class StaffCombo
    {
        /// <summary>m from the hand to the staff's far end, and to its short end (Art's crane)</summary>
        public const float LongM = 6f, ShortM = 1.27f; const float BodyR = 0.3f, JoinS = 0.8f, ChestM = 1.5f; const int ReapsAS = 64;
        readonly ShepherdNumbers n; readonly List<int> hit = new List<int>(); float t; bool again, thud; StaffAt from;
        public SwingPhase Phase { get; private set; } /// <summary>Which swing of the combo, 0 first</summary>
        public int Swing { get; private set; } /// <summary>At whom, -1 = nobody yet</summary>
        public int Target { get; private set; } = -1; /// <summary>The way its body stands while it swings (flat)</summary>
        public Vector3 Way { get; private set; } = Vector3.forward; /// <summary>How much higher than its feet he stands, m: the staff comes down to his height</summary>
        public float Lift { get; private set; } /// <summary>0..1 through the phase</summary>
        public float Share => Mathf.Clamp01(t / Mathf.Max(0.01f, Long)); public bool On => Phase != SwingPhase.Off; public int Count => Set.Moves.Length;
        public SwingSet Set => SwingSet.Of(n.swingSet); public SwingMove Move => Set.Moves[Mathf.Min(Swing, Count - 1)]; /// <summary>This one comes down ahead of it and into the ground</summary>
        public bool Slam => Move.ThudS > 0f; bool Last => Swing >= Count - 1;
        /// <summary>The last moment of the wind-up: it stands cocked and turns no more</summary>
        public bool Holds => Phase == SwingPhase.Winds && t >= Long - Move.HoldS; /// <summary>The same moment in Art's clip</summary>
        public float Frame { get { Pose(out float f); return f; } }

        public StaffCombo(ShepherdNumbers numbers) { n = numbers; }
        float Long => Phase == SwingPhase.Winds ? Move.WindupS : Phase == SwingPhase.Strikes ? Move.StrikeS : Phase == SwingPhase.Follows ? Move.FollowS : Move.RestS + TiredS; /// <summary>s its rest is longer, so hurt is its body</summary>
        public float TiredS;

        /// <summary>The nearest player it SEES in reach, -1 = nobody</summary>
        public int InReach(Vector3 at, SquadEyes eyes, out Vector3 where)
        {
            int who = -1; float best = n.swingRangeM; where = default; foreach (var k in eyes.Players) { if (!k.Value.Now) continue; float d = Flat.Dist(at, k.Value.At); if (d < best || d == best && (who < 0 || k.Key < who)) { best = d; who = k.Key; where = k.Value.At; } } return who;
        }
        public void Begin(Vector3 way, bool planted) { Way = way.sqrMagnitude > 0.01f ? way.normalized : Vector3.forward; Swing = 0; again = false; from = planted ? new StaffAt { Hand = new Vector3(1.56f, 5.2f, 1.85f), Dir = Vector3.down, Weight = new Vector3(1.56f, 1f, 1.85f) } : new StaffAt { Hand = new Vector3(1.56f, 3.15f, 2.4f), Dir = new Vector3(0f, -3f, -5.2f).normalized, Weight = new Vector3(1.6f, 2.7f, 1.7f) }; Phase = SwingPhase.Winds; t = 0f; Target = -1; }
        public void Stop() { Phase = SwingPhase.Off; Target = -1; t = 0f; }

        /// <summary>One step. clear: nothing solid between two points; say: what happened, where, to whom. False: it is over, nobody is in reach</summary>
        public bool Step(float dt, Vector3 at, SquadEyes eyes, IReadOnlyList<Seen> players, Func<Vector3, Vector3, bool> clear, Action<PatrolEventKind, Vector3, int, float, Vector3> say)
        {
            while (Phase != SwingPhase.Off)
            {
                var m = Move; if (Phase == SwingPhase.Winds && t <= 0f) { Target = InReach(at, eyes, out _); say(PatrolEventKind.SwingWinds, at, Target, 0f, default); }
                float part = Mathf.Min(dt, Mathf.Max(0f, Long - t)), was = t; t += part; dt -= part; bool done = t >= Long - 1e-5f;
                switch (Phase)
                {
                    case SwingPhase.Winds:
                        float turn = Mathf.Min(part, Mathf.Max(0f, Long - m.HoldS - was)); if (turn > 0f && eyes.Players.TryGetValue(Target, out var k) && k.Now) { Way = Flat.Toward(Way, Aim(at, k.At, m.AimXM), n.swingTurnDegS * turn); Lift = Mathf.Clamp(k.At.y - at.y, -1.5f, 1.5f); }
                        if (!done) return true; Phase = SwingPhase.Strikes; t = 0f; hit.Clear(); thud = m.ThudS > 0f; say(PatrolEventKind.SwingStrikes, at, Target, dt, default); continue;
                    case SwingPhase.Strikes: case SwingPhase.Follows:
                        float gone = Phase == SwingPhase.Follows ? m.StrikeS : 0f; Reap(m, at, gone + was, gone + t, dt, players, clear, say);
                        if (thud && gone + t >= m.ThudS - 1e-4f) { thud = false; var p = PoseAt(m, m.ThudS, out _); say(PatrolEventKind.SwingSlams, World(at, p.Hand + p.Dir * LongM), Target, dt + gone + t - m.ThudS, default); }
                        if (!done) return true; t = 0f; if (Phase == SwingPhase.Strikes) { Phase = SwingPhase.Follows; continue; } from = m.At(SwingMove.Follow, 1f, out _); if (Last && m.RestS > 0f) { Phase = SwingPhase.Rests; continue; } break;
                    default: if (!done) return true; break;
                }
                t = 0f; again = Last; Swing = Last ? 0 : Swing + 1; if (InReach(at, eyes, out _) < 0) { Stop(); return false; } Phase = SwingPhase.Winds;
            }
            return false;
        }
        // the slam comes down beside its middle: it turns so that the staff, not its chest, points at him
        static Vector3 Aim(Vector3 at, Vector3 to, float x) { var d = Flat.Dir(at, to); float m = Flat.Dist(at, to); return x == 0f || m < 0.1f ? d : Flat.Turned(d, -Mathf.Asin(Mathf.Clamp(x / m, -0.95f, 0.95f)) * Mathf.Rad2Deg); }

        /// <summary>Where the staff is now</summary>
        public StaffAt Now() => Pose(out _);
        StaffAt Pose(out float frame)
        {
            var m = Move; if (Phase == SwingPhase.Strikes) return PoseAt(m, t, out frame); if (Phase == SwingPhase.Follows) return PoseAt(m, m.StrikeS + t, out frame);
            if (Phase != SwingPhase.Winds) { m.At(SwingMove.Follow, 1f, out frame); return from; }
            var p = Low(m.At(again && m.Has(SwingMove.Again) ? SwingMove.Again : SwingMove.Windup, Share, out frame)); float u = Mathf.Clamp01(t / Mathf.Min(JoinS, 0.5f * Long)); return u >= 1f ? p : StaffAt.Between(from, p, u * u * (3f - 2f * u)); // from where the staff really was into Art's movement
        }
        /// <summary>s since the strike began</summary>
        StaffAt PoseAt(SwingMove m, float s, out float frame) => Low(s <= m.StrikeS ? m.At(SwingMove.Strike, s / Mathf.Max(0.01f, m.StrikeS), out frame) : m.At(SwingMove.Follow, (s - m.StrikeS) / Mathf.Max(0.01f, m.FollowS), out frame));
        // he stands higher or lower than its feet: the end near the ground goes to his ground. swing.hand_down_m: the hand comes lower than in Art's clip, and as far back as the end needs to stay where Art has it: a flatter staff reaches no further out
        StaffAt Low(StaffAt p) { float down = n.swingHandDownM; if (Lift == 0f && down == 0f) return p; float y = p.Hand.y + p.Dir.y * LongM, w = Mathf.Clamp01((4f - y) / 3f); if (w == 0f) return p; float along = Mathf.Clamp01(Vector3.Dot(p.Weight - p.Hand, p.Dir) / LongM); var d = p.Dir * LongM; float l = Mathf.Sqrt(d.x * d.x + d.z * d.z), v = Mathf.Clamp(d.y + w * (Lift + down), -LongM, LongM), back = l < 1e-3f ? 0f : Mathf.Sqrt(LongM * LongM - v * v) - l; var way = l < 1e-3f ? Vector3.zero : new Vector3(d.x, 0f, d.z) / l;
            var shift = way * (back * Mathf.Clamp01(l)); p.Hand -= shift + Vector3.up * (w * down); p.Dir = (way * (l + back) + Vector3.up * v).normalized; p.Weight += Vector3.up * (w * (Lift * along - down * (1f - along))) - shift * (1f - along); return p; }
        public Vector3 World(Vector3 at, Vector3 p) => at + new Vector3(Way.z, 0f, -Way.x) * p.x + Vector3.up * p.y + Way * p.z;

        void Reap(SwingMove m, Vector3 at, float s0, float s1, float after, IReadOnlyList<Seen> players, Func<Vector3, Vector3, bool> clear, Action<PatrolEventKind, Vector3, int, float, Vector3> say)
        {
            if (s0 >= m.HarmS) return; int k0 = Mathf.CeilToInt(s0 * ReapsAS - 1e-3f), k1 = Mathf.CeilToInt(Mathf.Min(s1, m.HarmS) * ReapsAS - 1e-3f); // fixed moments: the same whatever the frame time
            for (int k = k0; k < k1 || s1 >= m.HarmS && k == k1; k++)
            {
                var q = PoseAt(m, k / (float)ReapsAS, out _); Vector3 a = World(at, q.Hand - q.Dir * ShortM), b = World(at, q.Hand + q.Dir * LongM), w = World(at, q.Weight);
                foreach (var p in players)
                {
                    if (!p.There || hit.Contains(p.Player) || Flat.Dist(at, p.At) > n.swingReachM) continue; float tall = Mathf.Max(2f * BodyR, p.TallM); Vector3 low = p.At + Vector3.up * BodyR, high = p.At + Vector3.up * (tall - BodyR);
                    if (Gap(a, b, low, high, out var on, out var him) > n.swingThickM + BodyR && Gap(w, w, low, high, out on, out him) > n.swingWeightM + BodyR) continue;
                    hit.Add(p.Player); var chest = at + Vector3.up * (Lift + ChestM); if (clear != null && !clear(chest, him)) { say(PatrolEventKind.SwingStopped, on, p.Player, 0f, default); continue; } // a trunk, a rock or a wall takes it
                    float late = after + Mathf.Max(0f, s1 - k / (float)ReapsAS); say(Core.Dodge.Covers(p.RolledS - late) ? PatrolEventKind.SwingDodged : PatrolEventKind.SwingHits, on, p.Player, late, Travel(m, at, k / (float)ReapsAS, on, a, b, p.At)); // judged once, when it first meets him: in his roll's safe window it goes through him
                }
            }
        }
        // the flat way the staff goes at the place where it meets him: that is how he is thrown. The slam comes down on him: it throws him away from the machine, never to its feet
        Vector3 Travel(SwingMove m, Vector3 at, float s, Vector3 on, Vector3 a, Vector3 b, Vector3 him)
        {
            if (m.ThudS > 0f) return Flat.Dir(at, him); const float E = 1f / ReapsAS; float u = Mathf.Clamp01(Vector3.Dot(on - a, b - a) / (b - a).sqrMagnitude); Vector3 P(float x) { var q = PoseAt(m, x, out _); return World(at, q.Hand + q.Dir * Mathf.Lerp(-ShortM, LongM, u)); }
            var v = P(s + E) - P(Mathf.Max(0f, s - E)); var f = new Vector3(v.x, 0f, v.z); return f.magnitude > 0.5f * v.magnitude && f.sqrMagnitude > 1e-8f ? f.normalized : Flat.Dir(at, him);
        }
        /// <summary>m between two straight pieces; the nearest point on each</summary>
        public static float Gap(Vector3 a, Vector3 b, Vector3 c, Vector3 d, out Vector3 on, out Vector3 other)
        {
            Vector3 u = b - a, v = d - c, w = a - c; float A = Vector3.Dot(u, u), B = Vector3.Dot(u, v), C = Vector3.Dot(v, v), D = Vector3.Dot(u, w), E = Vector3.Dot(v, w), det = A * C - B * B; float s = det > 1e-6f ? Mathf.Clamp01((B * E - C * D) / det) : 0f;
            float q = C > 1e-6f ? Mathf.Clamp01((B * s + E) / C) : 0f; s = A > 1e-6f ? Mathf.Clamp01((B * q - D) / A) : 0f; on = a + u * s; other = c + v * q; return Vector3.Distance(on, other);
        }
    }
}
