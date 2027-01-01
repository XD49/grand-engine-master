using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    public enum SwingPhase { Off, Winds, Strikes, Recovers }

    // ITS CLOSE ATTACK (the director 2 Jan 2027: "the attack should a slow and large swing... Alot of anticipation. And very fast swing. 3 combo if we can doge
    // it so it but still in the range it keep attacking unless we move away"). A combo of large swings of the whole staff: a sweep from its right, a sweep
    // back, and one over the top that slams down ahead. A long wind-up that turns to the nearest player in reach and then holds still, and a very fast strike.
    // After each strike it looks who is in reach: nobody = it stops; after the last it recovers, and begins again while anybody stays.
    // THE HIT SHAPE IS THE STAFF: the bar that is drawn is the bar that hits, along the whole way it goes in the strike. So a low body passes under a sweep,
    // and a step aside clears the slam. Nothing else makes him safe. All of it is the world's state; players are ids; one strike hits each of them once.
    public sealed class StaffCombo
    {
        /// <summary>m from the hand to the staff's far end, and to its short end (Art's crane)</summary>
        public const float LongM = 6f, ShortM = 1.27f; const float BodyR = 0.3f, HoldShare = 0.25f; const int Samples = 48;
        readonly ShepherdNumbers n; readonly List<int> hit = new List<int>(); float t;
        public SwingPhase Phase { get; private set; } /// <summary>Which swing of the combo, 0 first</summary>
        public int Swing { get; private set; } /// <summary>At whom, -1 = nobody yet</summary>
        public int Target { get; private set; } = -1; /// <summary>The way its body stands while it swings (flat)</summary>
        public Vector3 Way { get; private set; } = Vector3.forward; /// <summary>How much higher than its feet he stands, m: the sweep comes at his height</summary>
        public float Lift { get; private set; } /// <summary>0..1 through the phase</summary>
        public float Share => Mathf.Clamp01(t / Mathf.Max(0.01f, Long)); public bool On => Phase != SwingPhase.Off; public bool Slam => Swing == Count - 1; int Count => Mathf.Max(1, n.swingCombo);
        /// <summary>The wind-up is over but for a breath: it stands cocked and turns no more</summary>
        public bool Holds => Phase == SwingPhase.Winds && Share >= 1f - HoldShare;
        Vector3 fromHand, fromDir; // where the staff was as this wind-up began

        public StaffCombo(ShepherdNumbers numbers) { n = numbers; }
        float Long => Phase == SwingPhase.Winds ? n.Slowed(Slam && Count > 1 ? n.swingSlamS : Swing == 0 ? n.swingWindupS : n.swingNextS) : Phase == SwingPhase.Strikes ? n.swingStrikeS : n.Slowed(n.swingRecoverS);

        /// <summary>The nearest player it SEES in reach, -1 = nobody</summary>
        public int InReach(Vector3 at, SquadEyes eyes, out Vector3 where)
        {
            int who = -1; float best = n.swingRangeM; where = default; foreach (var k in eyes.Players) { if (!k.Value.Now) continue; float d = Flat.Dist(at, k.Value.At); if (d < best || d == best && (who < 0 || k.Key < who)) { best = d; who = k.Key; where = k.Value.At; } } return who;
        }
        public void Begin(Vector3 way, bool planted) { Way = way.sqrMagnitude > 0.01f ? way.normalized : Vector3.forward; Swing = 0; fromHand = new Vector3(1.56f, planted ? 5.2f : 3f, 1.85f); fromDir = planted ? Vector3.down : new Vector3(0f, -3f, -5.2f).normalized; Phase = SwingPhase.Winds; t = 0f; Target = -1; }
        public void Stop() { Phase = SwingPhase.Off; Target = -1; t = 0f; }

        /// <summary>One step. clear: nothing solid between two points; say: what happened, where, to whom. False: it is over, nobody is in reach</summary>
        public bool Step(float dt, Vector3 at, SquadEyes eyes, IReadOnlyList<Seen> players, Func<Vector3, Vector3, bool> clear, Action<PatrolEventKind, Vector3, int, float> say)
        {
            while (Phase != SwingPhase.Off)
            {
                if (Phase == SwingPhase.Winds && t <= 0f) { Target = InReach(at, eyes, out _); say(PatrolEventKind.SwingWinds, at, Target, 0f); }
                float part = Mathf.Min(dt, Mathf.Max(0f, Long - t)), was = t; t += part; dt -= part; bool done = t >= Long - 1e-5f;
                if (Phase == SwingPhase.Winds) { if (was < Long * (1f - HoldShare) && eyes.Players.TryGetValue(Target, out var k) && k.Now) { Way = Flat.Toward(Way, Flat.Dir(at, k.At), n.swingTurnDegS * part); Lift = Mathf.Clamp(k.At.y - at.y, -1.5f, 1.5f); } if (done) { Phase = SwingPhase.Strikes; t = 0f; hit.Clear(); say(PatrolEventKind.SwingStrikes, at, Target, dt); continue; } return true; }
                if (Phase == SwingPhase.Strikes)
                {
                    float whole = Mathf.Max(0.01f, Long); Reap(at, was / whole, t / whole, players, clear, say); if (!done) return true;
                    Pose(1f, out var hand, out var dir); if (Slam) say(PatrolEventKind.SwingSlams, World(at, hand + dir * LongM), Target, dt);
                    fromHand = hand; fromDir = dir; t = 0f; if (Slam) { Phase = SwingPhase.Recovers; continue; }
                    Swing++; if (InReach(at, eyes, out _) < 0) { Stop(); return false; } Phase = SwingPhase.Winds; continue;
                }
                if (!done) return true; t = 0f; Swing = 0; if (InReach(at, eyes, out _) < 0) { Stop(); return false; } Phase = SwingPhase.Winds;
            }
            return false;
        }

        /// <summary>Where the staff is now: the hand, and the way from it to the far end; x = the machine's right, y = up from its feet, z = ahead</summary>
        public void Now(out Vector3 hand, out Vector3 dir)
        {
            if (Phase == SwingPhase.Strikes) { Pose(Share, out hand, out dir); return; } if (Phase != SwingPhase.Winds) { hand = fromHand; dir = fromDir; return; }
            Pose(0f, out var h, out var d); float u = Mathf.Clamp01(Share / (1f - HoldShare)); u = u * u * (3f - 2f * u); hand = Vector3.Lerp(fromHand, h, u) + Vector3.up * (Mathf.Sin(u * Mathf.PI) * 0.8f); // over the ground on its way
            dir = Vector3.Slerp(fromDir, d, u);
        }
        // the strike, u 0..1: it gathers speed
        void Pose(float u, out Vector3 hand, out Vector3 dir)
        {
            float g = Mathf.Pow(Mathf.Clamp01(u), 1.6f);
            if (Slam && Count > 1 || Count == 1)
            {
                var end = new Vector3(0.5f, 0.9f + Mathf.Max(0f, Lift) * 0.5f, 1.8f); var tip = new Vector3(0.2f, Lift + 0.1f, 0f); tip.z = end.z + Mathf.Sqrt(Mathf.Max(1f, LongM * LongM - (tip.y - end.y) * (tip.y - end.y))); var down = (tip - end).normalized;
                hand = Vector3.Lerp(new Vector3(0.9f, 3.9f, 1.1f), end, g); float from = 105f, to = Mathf.Asin(down.y) * Mathf.Rad2Deg, e = Mathf.Lerp(from, to, g) * Mathf.Deg2Rad; dir = new Vector3(down.x * g, Mathf.Sin(e), Mathf.Cos(e)).normalized; return;
            }
            bool left = Swing % 2 == 0; float a = Mathf.Lerp(118f, -108f, left ? g : 1f - g), h = Mathf.Clamp(a, -60f, 85f) * Mathf.Deg2Rad; // from its right round the front to its left, and back
            float up = Mathf.Lerp(32f, 0f, Mathf.Clamp01(g / 0.16f)) * Mathf.Deg2Rad, r = a * Mathf.Deg2Rad; // cocked high, level before it comes round
            hand = new Vector3(0.2f + 1.7f * Mathf.Sin(h), Lift + n.swingHighM + Mathf.Sin(up) * 2.2f, 0.4f + 1.7f * Mathf.Cos(h)); dir = new Vector3(Mathf.Sin(r) * Mathf.Cos(up), Mathf.Sin(up), Mathf.Cos(r) * Mathf.Cos(up));
        }
        public Vector3 World(Vector3 at, Vector3 p) => at + new Vector3(Way.z, 0f, -Way.x) * p.x + Vector3.up * p.y + Way * p.z;

        void Reap(Vector3 at, float u0, float u1, IReadOnlyList<Seen> players, Func<Vector3, Vector3, bool> clear, Action<PatrolEventKind, Vector3, int, float> say)
        {
            int k0 = Mathf.CeilToInt(u0 * Samples - 1e-3f), k1 = Mathf.CeilToInt(u1 * Samples - 1e-3f); // fixed places on its way: the same whatever the frame time
            for (int k = k0; k < k1 || u1 >= 1f && k == Samples; k++)
            {
                Pose(k / (float)Samples, out var hand, out var dir); Vector3 a = World(at, hand - dir * ShortM), b = World(at, hand + dir * LongM);
                foreach (var p in players)
                {
                    if (!p.There || hit.Contains(p.Player)) continue; float tall = Mathf.Max(2f * BodyR, p.TallM); Vector3 low = p.At + Vector3.up * BodyR, high = p.At + Vector3.up * (tall - BodyR); if (Gap(a, b, low, high, out var on, out var him) > n.swingThickM + BodyR) continue;
                    hit.Add(p.Player); var chest = at + Vector3.up * (Lift + n.swingHighM + 0.4f); if (clear != null && !clear(chest, him)) { say(PatrolEventKind.SwingStopped, on, p.Player, 0f); continue; } // a trunk, a rock or a wall takes it
                    say(PatrolEventKind.SwingHits, on, p.Player, 0f);
                }
            }
        }
        /// <summary>m between two straight pieces; the nearest point on each</summary>
        public static float Gap(Vector3 a, Vector3 b, Vector3 c, Vector3 d, out Vector3 on, out Vector3 other)
        {
            Vector3 u = b - a, v = d - c, w = a - c; float A = Vector3.Dot(u, u), B = Vector3.Dot(u, v), C = Vector3.Dot(v, v), D = Vector3.Dot(u, w), E = Vector3.Dot(v, w), det = A * C - B * B; float s = det > 1e-6f ? Mathf.Clamp01((B * E - C * D) / det) : 0f;
            float q = C > 1e-6f ? Mathf.Clamp01((B * s + E) / C) : 0f; s = A > 1e-6f ? Mathf.Clamp01((B * q - D) / A) : 0f; on = a + u * s; other = c + v * q; return Vector3.Distance(on, other);
        }
    }
}
