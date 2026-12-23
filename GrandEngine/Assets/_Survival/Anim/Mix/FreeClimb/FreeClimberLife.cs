using UnityEngine;

namespace GE.Survival.AnimMix
{
    // B30 (Coder 2, 12-23: 'a stiff board for the whole slide', 'one pose 0.40 s in the air'): two clips of the fall have a stretch in which nothing moves.
    // Laid over the clip's pose: on the slide his arms and heels drag by the speed he goes at and jolt by the ground he covers; in the air his arms and legs row
    public sealed partial class FreeClimber
    {
        // slower than the first nothing drags, from the second on all of it, m/s
        const float DragFrom = 0.3f, DragFull = 2.5f;
        // jolts a metre of ground
        const float DragJolts = 1.1f;
        // how fast he rows in the air, times a second
        const float RowHz = 1.5f;
        float dragV, dragM, dragW, rowW, rowT;
        /// <summary>For the gate: how much of the drag is on him, 0 to 1</summary>
        public float DragW => dragW;

        void LifeStep(float moved, float dt)
        {
            dragV = Mathf.Lerp(dragV, moved / Mathf.Max(1e-4f, dt), 1f - Mathf.Exp(-dt / 0.1f));
            dragM += moved;
            bool slides = lying == Lie.Roll && Slides;
            dragW = Mathf.MoveTowards(dragW, slides ? Mathf.InverseLerp(DragFrom, DragFull, dragV) : 0f, dt / 0.3f);
            bool rows = lying == Lie.Air && airPick == 0;
            if (rows && rowW <= 0f) rowT = 0f;
            rowW = Mathf.MoveTowards(rowW, rows ? 1f : 0f, dt / 0.15f);
            rowT += dt;
        }

        // 0 to 1, another one for every limb
        // (the noise stays near its middle: drawn out to both ends)
        float Jolt(float of) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.25f, 0.75f, Mathf.PerlinNoise(dragM * DragJolts + of * 17.3f, of * 5.1f + 0.5f)));

        static void Aim(Transform a, Transform b, Vector3 to, float w)
        {
            var from = (b.position - a.position).normalized;
            a.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(from, to.normalized), w) * a.rotation;
        }

        void LifePose()
        {
            if (dragW > 0f) Drag(Mathf.SmoothStep(0f, 1f, dragW) * lieK);
            if (rowW > 0f) Row(Mathf.SmoothStep(0f, 1f, rowW) * lieK);
        }

        void Drag(float w)
        {
            // down the slope, his feet first
            var on = SlideWay;
            var up = lieN;
            var side = Vector3.Cross(up, on).normalized;
            var at = hips.position;
            // he slews on his back
            hips.rotation = Quaternion.AngleAxis((Jolt(1f) - 0.5f) * 24f * w, up) * hips.rotation;
            hips.position = at;
            for (int i = 0; i < 4; i++)
            {
                var l = limb[i];
                float s = i % 2 == 0 ? -1f : 1f;
                float j = Jolt(2f + i), j2 = Jolt(8f + i);
                if (l.Hand)
                {
                    if (slidePick == 2)
                    {
                        // sitting: his hands brake behind him, a bump throws one off the snow
                        Aim(l.A, l.B, side * (s * 0.6f) - on * (0.45f + 0.35f * j2) + up * (-0.55f + 0.7f * j * j), w * 0.85f);
                        Aim(l.B, l.C, side * (s * (0.1f + 0.3f * j)) - on * 0.45f + up * (-0.8f + 0.8f * j * j), w * 0.85f);
                        continue;
                    }
                    // his arms trail behind him, thrown up by the bumps
                    // out to his own side first: from beside his hips straight to over his head there is no one way round
                    Aim(l.A, l.B, side * s + up * 0.15f, w);
                    Aim(l.A, l.B, -on * 0.8f + side * (s * (0.35f + 0.6f * j2)) + up * (-0.15f + 0.5f * j * j), w * 0.9f);
                    Aim(l.B, l.C, l.B.position - l.A.position, w * 0.7f);
                    Aim(l.B, l.C, -on * 0.9f + side * (s * (0.6f * j - 0.1f)) + up * (-0.2f + 0.45f * j2 * j2), w * 0.8f);
                    continue;
                }
                // a knee comes up, the heel stays on the ground
                float a = Mathf.Lerp(4f, 58f, j) * Mathf.Deg2Rad;
                Aim(l.A, l.B, on * Mathf.Cos(a) + up * Mathf.Sin(a) + side * (s * (0.08f + 0.25f * j2)), w * 0.85f);
                float shin = (l.C.position - l.B.position).magnitude;
                float high = Vector3.Dot(l.B.position - Player.transform.position, up);
                float b = Mathf.Asin(Mathf.Clamp((high - 0.1f) / Mathf.Max(0.1f, shin), -0.2f, 0.9f));
                Aim(l.B, l.C, on * Mathf.Cos(b) - up * Mathf.Sin(b), w * 0.85f);
            }
        }

        void Row(float w)
        {
            // belly down: his head points along lieAcross' own line, his arms are out
            var up = lieN;
            var neck = Vector3.ProjectOnPlane((limb[0].A.position + limb[1].A.position) * 0.5f - hips.position, up).normalized;
            var side = Vector3.Cross(up, neck).normalized;
            float ph = rowT * RowHz * 2f * Mathf.PI;
            for (int i = 0; i < 4; i++)
            {
                var l = limb[i];
                float s = i % 2 == 0 ? -1f : 1f;
                float k = Mathf.Sin(ph + (i % 2) * 2.4f), late = Mathf.Sin(ph + (i % 2) * 2.4f - 0.9f);
                if (l.Hand)
                {
                    l.A.rotation = Quaternion.AngleAxis(26f * k * w, neck) * Quaternion.AngleAxis(14f * late * s * w, up) * l.A.rotation;
                    l.B.rotation = Quaternion.AngleAxis(20f * late * w, neck) * l.B.rotation;
                    continue;
                }
                l.A.rotation = Quaternion.AngleAxis(17f * k * w, side) * l.A.rotation;
                l.B.rotation = Quaternion.AngleAxis(-14f * (1f + late) * w, side) * l.B.rotation;
            }
        }
    }
}
