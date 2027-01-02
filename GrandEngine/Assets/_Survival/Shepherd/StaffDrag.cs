using System;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    /// <summary>What the staff's end drags over</summary>
    public enum DragOn { Snow, Soil, Ice, Rock, Floor }

    // THE DRAGGED STAFF (the director 1 Jan: "The staffs need to drag on every ground terrain"). The hand holds one end, the other lies on the land behind. The land is read along
    // the line under the staff and it leans as low as that land lets it: on level, sloped and rough ground its end lies on the ground; where an edge stands between the hand
    // and the end it lies on that edge and its end is drawn up and over. Going down, the end drops off the edge and falls. Sums only, a test reads them.
    public sealed class StaffDrag
    {
        const float StepM = 0.25f, SteepMost = 1.73f; static readonly float[] fine = { -0.125f, 0.125f, -0.0625f, 0.0625f, -0.03f, 0.03f }; float fall, tan; bool on;
        /// <summary>Where it touches, m out from the hand, level; the land's height there; whether that is its end; it has come down from a fall of this many m/s this step (0 = no)</summary>
        public float TouchM { get; private set; } public float TouchY { get; private set; } public bool AtEnd { get; private set; } public float Landed { get; private set; } public bool Falls { get; private set; }

        /// <summary>The steepest lean (m down for each m out) of a staff `length` long held at `handY` over the land `heights` gives at each m out, `thick` m off it</summary>
        public float Rest(Func<float, float, float> heights, float handY, float length, float thick, float now = 99f)
        {
            float low = SteepMost, y = heights(0.5f, handY - 2.5f), x = 0.5f + StepM; float shaft = 0f, shaftY = 0f; AtEnd = true; TouchM = 0f; TouchY = y; float Out() => length / Mathf.Sqrt(1f + low * low);
            for (int k = 0; k < 60; k++)
            {
                float end = Out(); bool tip = x >= end; float at = tip ? end : x; y = heights(at, y); float t = (handY - thick - y) / at; if (t < low - 1e-3f) { low = t; TouchM = at; TouchY = y; AtEnd = tip; if (!tip) { shaft = at; shaftY = y; } } else if (tip) break; if (!tip) x += StepM; // the end itself, between two readings, or the shaft
            }
            if (shaft > 0f) foreach (float off in fine) { float at = shaft + off; if (at < 0.5f || at > Out()) continue; float h = heights(at, shaftY), t = (handY - thick - h) / at; if (t < low) { low = t; TouchM = shaft = at; TouchY = shaftY = h; AtEnd = false; } } // an edge between two readings
            if (now < low) // it lies higher now than it could: what is still under its end holds it until the end is clear of it (an edge it comes off)
            {
                float far = length / Mathf.Sqrt(1f + now * now), tipY = handY - low * Out(); for (float at = Out() + 0.06f; at < far; at += 0.06f) { float h = heights(at, TouchY), t = (handY - thick - h) / at; if (h > tipY + 0.15f && t < low) { low = t; TouchM = at; TouchY = h; } }
            }
            if (TouchM > Out() - StepM) AtEnd = true; return low;
        }
        /// <summary>The same with weight: it gives way upward at once and falls by its own weight</summary>
        public float Step(float dt, Func<float, float, float> heights, float handY, float length, float thick, float from)
        {
            Landed = 0f; if (!on) { on = true; tan = from; fall = 0f; } float rest = Rest(heights, handY, length, thick, tan);
            if (rest <= tan + 0.02f) { if (fall > 0.9f) Landed = fall; fall = 0f; Falls = false; tan = tan - rest > 0.3f ? Mathf.MoveTowards(tan, rest, 4f * dt) : rest; }
            else { Falls = true; fall += 9.8f * dt; float cos2 = 1f / (1f + tan * tan); tan = Mathf.Min(rest, tan + fall * dt / Mathf.Max(0.5f, length * cos2 * Mathf.Sqrt(cos2))); if (tan >= rest - 1e-4f) { if (fall > 0.9f) Landed = fall; fall = 0f; Falls = false; } }
            return tan;
        }
        /// <summary>How it leans now, m down for each m out</summary>
        public float Tan => on ? tan : 0.6f;
        public void Off() { on = false; Falls = false; Landed = 0f; }
    }
}
