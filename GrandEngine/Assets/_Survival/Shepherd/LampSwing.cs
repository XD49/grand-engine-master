using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    /// <summary>A FACT: a round met its lamp. Shepherd: its lasting id. Nr: 1, 2, 3 for this Shepherd. T: on its own clock (PatrolSquad.Clock). Way: level, the way the round flew. Deg: how far this one alone throws the lamp while it hangs. Hard: 1, the round that breaks it more</summary>
    public struct LampKick { public int Shepherd, Player, Nr; public float T, Deg, Hard; public Vector3 Way; }

    /// <summary>What a view of its lamp hangs on. World state. The swing is worked out from these facts and the clock alone (LampSwing.Of): a client that is told of a kick, or comes late and reads Kicks, sees the same swing</summary>
    public interface IShepherdLamp
    {
        int Id { get; } float Clock { get; } bool LampBroken { get; } /// <summary>Seconds since it broke; 0 while it is whole. Loaded broken: long ago</summary>
        float LampBrokenS { get; } IReadOnlyList<LampKick> Kicks { get; } event Action<LampKick> LampKicked;
        /// <summary>Its arm: 0 hangs and swings, 1 raised: a neck that is never locked</summary>
        float LampUp { get; } /// <summary>The one player its head is on, by id (he stays it for shepherd.lamp_hold_s after another has come nearer); -1: nobody, or the lamp is broken or down. Which way it looks: degrees to the right of the body's front, and up</summary>
        int LampOn { get; } Vector2 LampAim { get; } /// <summary>What its neck shows: one mood at a time. LampMoodOf: the player it is about, by id, -1 = none (who hurt it; who was just found)</summary>
        LampMood LampMood { get; } int LampMoodOf { get; }
    }

    // THE LAMP AND A ROUND (the director 2 Jan: "swing around and react to when shoot it. It bounc or break from the force"). Only what a round adds: the lamp's own swing is baked in Art's clips.
    public static class LampSwing
    {
        /// <summary>One kick's swing after t seconds, as a part of its degrees: out, back, out, and exactly nothing at settle. beat: seconds for once out and back. Its first throw reaches 1</summary>
        public static float Wave(float t, float beat, float settle)
        {
            if (t <= 0f || t >= settle) return 0f; beat = Mathf.Max(0.1f, beat); return Raw(t, beat, settle) / Top(beat, settle);
        }
        static float Raw(float t, float beat, float settle) { float u = 1f - t / settle; return u * u * Mathf.Sin(2f * Mathf.PI * t / beat); }
        /// <summary>How high its first throw goes: where Raw stops rising, tan(w t) = w (settle - t) / 2, found by halving</summary>
        static float Top(float beat, float settle)
        {
            float w = 2f * Mathf.PI / beat, a = 0f, b = Mathf.Min(settle, beat * 0.25f); for (int i = 0; i < 20; i++) { float m = (a + b) * 0.5f; if (w * (settle - m) * 0.5f * Mathf.Cos(w * m) > Mathf.Sin(w * m)) a = m; else b = m; } return Mathf.Max(1e-4f, Raw(a, beat, settle));
        }
        /// <summary>All kicks together at this clock: degrees along the world's x and z</summary>
        public static Vector2 Of(IReadOnlyList<LampKick> kicks, float clock, ShepherdNumbers n)
        {
            var o = Vector2.zero; for (int i = 0; i < kicks.Count; i++) { var k = kicks[i]; o += new Vector2(k.Way.x, k.Way.z) * (k.Deg * Wave(clock - k.T, n.lampKickBeatS, n.lampKickSettleS)); } return o;
        }
        /// <summary>One hinge: the clip's own angle and the kick, together inside its stops. What would go past a stop comes back off it (bounce: how much). Where the clip itself is past a stop (the dead arm's clip, which Art did not bake) the stops say nothing: the kick alone is held, and the iron</summary>
        public static float Hinge(float clip, float kick, float lo, float hi, float bounce)
        {
            if (clip > hi || clip < lo) { float half = (hi - lo) * 0.5f; return clip + Mathf.Clamp(kick, -half, half); } float t = clip + kick; if (t > hi) t = hi - (t - hi) * bounce; else if (t < lo) t = lo + (lo - t) * bounce; return Mathf.Clamp(t, lo, hi);
        }
        /// <summary>Broken, its head has nothing that holds it: it drops by this and nods until it hangs still</summary>
        public static float Droop(float brokenS, ShepherdNumbers n) => brokenS <= 0f ? 0f : n.lampDeadDeg * (1f - Mathf.Exp(-3f * brokenS) * Mathf.Cos(2f * Mathf.PI * brokenS / Mathf.Max(0.1f, n.lampKickBeatS)));

        /// <summary>How much of the kick there is room for: 1, or the part at which the lamp (a ball) meets a triangle. gap(part): room left, m. Where the clip itself already has it in the iron, the kick may not take it deeper</summary>
        public static float Room(Func<float, float> gap, int steps = 16)
        {
            float own = Mathf.Min(0f, gap(0f)) - 1e-3f, free = 0f;
            for (int i = 1; i <= steps; i++)
            {
                float s = i / (float)steps; if (gap(s) >= own) { free = s; continue; }
                for (int k = 0; k < 5; k++) { float m = (free + s) * 0.5f; if (gap(m) >= own) free = m; else s = m; } return free;
            }
            return 1f;
        }
        /// <summary>From p to the nearest place on a triangle, squared</summary>
        public static float Apart2(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
        {
            Vector3 ab = b - a, ac = c - a, ap = p - a; float d1 = Vector3.Dot(ab, ap), d2 = Vector3.Dot(ac, ap); if (d1 <= 0f && d2 <= 0f) return ap.sqrMagnitude;
            var bp = p - b; float d3 = Vector3.Dot(ab, bp), d4 = Vector3.Dot(ac, bp); if (d3 >= 0f && d4 <= d3) return bp.sqrMagnitude; float vc = d1 * d4 - d3 * d2; if (vc <= 0f && d1 >= 0f && d3 <= 0f) return (ap - ab * (d1 / Mathf.Max(1e-12f, d1 - d3))).sqrMagnitude;
            var cp = p - c; float d5 = Vector3.Dot(ab, cp), d6 = Vector3.Dot(ac, cp); if (d6 >= 0f && d5 <= d6) return cp.sqrMagnitude; float vb = d5 * d2 - d1 * d6; if (vb <= 0f && d2 >= 0f && d6 <= 0f) return (ap - ac * (d2 / Mathf.Max(1e-12f, d2 - d6))).sqrMagnitude;
            float va = d3 * d6 - d5 * d4; if (va <= 0f && d4 - d3 >= 0f && d5 - d6 >= 0f) return (bp - (c - b) * ((d4 - d3) / Mathf.Max(1e-12f, d4 - d3 + d5 - d6))).sqrMagnitude; float s = va + vb + vc; if (s < 1e-12f) return ap.sqrMagnitude; return (ap - ab * (vb / s) - ac * (vc / s)).sqrMagnitude;
        }
    }
}
