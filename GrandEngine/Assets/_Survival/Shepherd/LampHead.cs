using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    // ITS LAMP WHILE IT IS PLANTED (the director 2 Jan: "in attack mode the lamp swing up into upright position and the leg kinda lock the lamp in upright position. And the lamp head can rotate freely to lock on to us player. Indicate that it still agro to us").
    // The arm swings up as it plants and is latched: rounds do not move it. Its head turns to the one player the Shepherd is after. World state, of numbers alone: no model is asked.
    public sealed class LampHead
    {
        /// <summary>Where on it the head sits when latched: to its right, up, ahead, m (v13c; the new lamp brings its own)</summary>
        public Vector3 Seat = new Vector3(0.52f, 7f, -0.25f);
        /// <summary>The arm: 0 hangs, 1 latched upright</summary>
        public float Up { get; private set; } public bool Latched => Up >= 1f;
        /// <summary>Where the head looks: degrees to the right of the body's front, and up</summary>
        public Vector2 Aim { get; private set; }

        /// <summary>up: it is planted or plants. works: the lamp is whole and it lives. front: the way its body faces. after: it is after somebody, last known at to</summary>
        public void Step(float dt, bool up, bool works, Vector3 at, Vector3 front, bool after, Vector3 to, ShepherdNumbers n)
        {
            Up = Mathf.MoveTowards(Up, up ? 1f : 0f, n.lampUpS <= 0f ? 1f : dt / n.lampUpS); if (Up <= 0f) { Aim = Vector2.zero; return; } if (!works) return; // broken: the head stays turned as it was, and hangs (LampSwing.Droop)
            var want = after && up ? To(at, front, to + Vector3.up * ChestM, n) : Vector2.zero; float step = n.lampTurnDegS * dt; Aim = new Vector2(n.lampPanDeg >= 180f ? Mathf.DeltaAngle(0f, Aim.x + Mathf.Clamp(Mathf.DeltaAngle(Aim.x, want.x), -step, step)) : Mathf.MoveTowards(Aim.x, want.x, step), Mathf.MoveTowards(Aim.y, want.y, step));
        }
        const float ChestM = 1.2f;
        /// <summary>The head's turn and tilt to a place, inside its stops. With shepherd.lamp_pan_deg 180 it has none and turns all the way round; with less it never turns through its back, it goes round by the front</summary>
        public Vector2 To(Vector3 at, Vector3 front, Vector3 to, ShepherdNumbers n)
        {
            float yaw = Flat.Yaw(front); front.y = 0f; front = front.normalized; var d = to - (at + new Vector3(front.z, 0f, -front.x) * Seat.x + Vector3.up * Seat.y + front * Seat.z); float flat = Mathf.Sqrt(d.x * d.x + d.z * d.z), pan = flat < 0.05f ? 0f : Mathf.DeltaAngle(yaw, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg);
            return new Vector2(Mathf.Clamp(pan, -n.lampPanDeg, n.lampPanDeg), Mathf.Clamp(Mathf.Atan2(d.y, flat) * Mathf.Rad2Deg, -n.lampTiltDownDeg, n.lampTiltUpDeg));
        }
        /// <summary>What the rounds add to the head's turn and tilt at this clock: knocked away from the shot, and back. look: the way the head faces, level. The same facts as the swing (LampKick)</summary>
        public static Vector2 Flinch(IReadOnlyList<LampKick> kicks, float clock, Vector3 look, ShepherdNumbers n)
        {
            var o = Vector2.zero; var right = new Vector3(look.z, 0f, -look.x); for (int i = 0; i < kicks.Count; i++) { var k = kicks[i]; float w = n.lampFlinchDeg * k.Hard * LampSwing.Wave(clock - k.T, n.lampFlinchS * 0.8f, n.lampFlinchS); o += new Vector2(Vector3.Dot(k.Way, right), -Vector3.Dot(k.Way, look)) * w; } return o; // from the front: the face goes up
        }
    }
}
