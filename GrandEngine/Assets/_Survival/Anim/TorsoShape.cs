using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Anim
{
    // A body's torso, measured once from its own mesh in the rest pose (right after it is made, before the Animator runs):
    // the vertices bound mostly to the hips, spine, chest or upper legs, in a band from the hips up part of the way to the neck,
    // in the body's own frame (right = left upper arm -> right upper arm, up = hips -> neck). Half widths per side and depth
    // front / back are a high percentile of how far out those vertices go; the rim is the same percentile per sector around
    // the spine (so belt pouches and side gear that stick out of the ellipse count). Used to keep the arms out of a bulky coat
    // (the clips were made for the slim reference body) and to measure how far a forearm goes into the torso.
    public struct TorsoShape
    {
        public bool Valid;
        public float Left, Right, Front, Back; // m from the hips -> neck line
        public float Lo, Hi;                   // the band, m above the hips along the spine
        public int Verts;
        public float[] Rim;                    // the torso's edge per sector around the spine line (from right toward front), m
        public const int Sectors = 24;

        static readonly HumanBodyBones[] Torso = { HumanBodyBones.Hips, HumanBodyBones.Spine, HumanBodyBones.Chest, HumanBodyBones.UpperChest, HumanBodyBones.LeftUpperLeg, HumanBodyBones.RightUpperLeg };

        public static TorsoShape Measure(Animator a, float bandTop, float bandBottom, float percentile)
        {
            var t = new TorsoShape();
            var hips = a.GetBoneTransform(HumanBodyBones.Hips); var neck = a.GetBoneTransform(HumanBodyBones.Neck) ?? a.GetBoneTransform(HumanBodyBones.Head);
            var ual = a.GetBoneTransform(HumanBodyBones.LeftUpperArm); var uar = a.GetBoneTransform(HumanBodyBones.RightUpperArm);
            if (!hips || !neck || !ual || !uar) return t;
            Vector3 o = hips.position, up = (neck.position - o); float span = up.magnitude; if (span < 0.1f) return t; up /= span;
            var right = uar.position - ual.position; right -= Vector3.Project(right, up); if (right.sqrMagnitude < 1e-6f) return t; right.Normalize();
            var fwd = Vector3.Cross(right, up);
            t.Lo = -span * bandBottom; t.Hi = span * bandTop;
            var torso = new HashSet<Transform>(); foreach (var b in Torso) { var tr = a.GetBoneTransform(b); if (tr) torso.Add(tr); }
            List<float> L = new List<float>(), R = new List<float>(), F = new List<float>(), B = new List<float>();
            var rim = new List<float>[Sectors]; for (int k = 0; k < Sectors; k++) rim[k] = new List<float>();
            foreach (var smr in a.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var m = smr.sharedMesh; if (!m || !m.isReadable) continue;
                var bones = smr.bones; var bind = m.bindposes; var vs = m.vertices; var bw = m.boneWeights;
                if (bw.Length != vs.Length || bones.Length == 0) continue;
                for (int i = 0; i < vs.Length; i++)
                {
                    int bi = bw[i].boneIndex0; if (bi < 0 || bi >= bones.Length || bi >= bind.Length || !bones[bi] || !torso.Contains(bones[bi])) continue;
                    var p = bones[bi].localToWorldMatrix.MultiplyPoint3x4(bind[bi].MultiplyPoint3x4(vs[i])) - o;
                    float h = Vector3.Dot(p, up); if (h < t.Lo || h > t.Hi) continue;
                    float x = Vector3.Dot(p, right), z = Vector3.Dot(p, fwd);
                    (x < 0f ? L : R).Add(Mathf.Abs(x)); (z < 0f ? B : F).Add(Mathf.Abs(z));
                    rim[Sector(x, z)].Add(Mathf.Sqrt(x * x + z * z));
                }
            }
            t.Verts = L.Count + R.Count;
            if (L.Count < 10 || R.Count < 10 || F.Count < 10 || B.Count < 10) return t;
            t.Left = Pct(L, percentile); t.Right = Pct(R, percentile); t.Front = Pct(F, percentile); t.Back = Pct(B, percentile);
            t.Valid = true;
            // the rim per sector; a sector with too few vertices takes the ellipse's edge there
            t.Rim = new float[Sectors];
            for (int k = 0; k < Sectors; k++)
            {
                float ang = (k + 0.5f) / Sectors * Mathf.PI * 2f;
                t.Rim[k] = rim[k].Count >= 8 ? Pct(rim[k], percentile) : t.Ellipse(Mathf.Cos(ang), Mathf.Sin(ang));
            }
            return t;
        }

        static int Sector(float x, float z) { float a = Mathf.Atan2(z, x); if (a < 0f) a += Mathf.PI * 2f; return Mathf.Clamp((int)(a / (Mathf.PI * 2f) * Sectors), 0, Sectors - 1); }
        // the ellipse's radius in the direction (cx, cz) (unit)
        float Ellipse(float cx, float cz) { float w = cx < 0f ? Left : Right, dp = cz < 0f ? Back : Front; return 1f / Mathf.Sqrt(cx * cx / (w * w) + cz * cz / (dp * dp)); }
        // the torso's edge in the direction of (x, z) in its own frame: the measured rim (between sector middles), else the ellipse
        public float Edge(float x, float z)
        {
            float r = Mathf.Sqrt(x * x + z * z); if (r < 1e-5f) return Mathf.Min(Left, Right);
            if (Rim == null || Rim.Length != Sectors) return Ellipse(x / r, z / r);
            float a = Mathf.Atan2(z, x); if (a < 0f) a += Mathf.PI * 2f;
            float f = a / (Mathf.PI * 2f) * Sectors - 0.5f; int i0 = Mathf.FloorToInt(f); float u = f - i0;
            return Mathf.Lerp(Rim[(i0 % Sectors + Sectors) % Sectors], Rim[((i0 + 1) % Sectors + Sectors) % Sectors], u);
        }

        // How far a point beside the torso must move out sideways (along right x side, side = -1 left / +1 right) to clear the
        // torso's edge by `margin`. 0 outside the band, across the spine line, or in front of / behind the torso: the push fades
        // out over the last `fade` share of the torso's depth that way, so it only acts while the hand passes the hips. Pure; tested.
        public float Clearance(Vector3 p, Vector3 hips, Vector3 up, Vector3 right, float side, float margin, float fade, float maxPush)
        {
            if (!Valid) return 0f;
            var d = p - hips; float h = Vector3.Dot(d, up); if (h < Lo || h > Hi) return 0f;
            var fwd = Vector3.Cross(right, up);
            float x = Vector3.Dot(d, right) * side, z = Vector3.Dot(d, fwd);
            if (x <= 0f) return 0f;
            float depth = z >= 0f ? Front : Back, a = Mathf.Abs(z) / Mathf.Max(0.01f, depth);
            float s = Mathf.Clamp01((a - (1f - fade)) / Mathf.Max(0.01f, fade)), w = 1f - s * s * (3f - 2f * s);
            if (w <= 0f) return 0f;
            const float Step = 0.0025f;
            for (float push = 0f; push <= maxPush; push += Step)
            {
                float X = (x + push) * side; if (Mathf.Sqrt(X * X + z * z) >= Edge(X, z) + margin) return push * w;
            }
            return maxPush * w;
        }

        static float Pct(List<float> v, float p) { v.Sort(); return v[Mathf.Clamp(Mathf.RoundToInt(p * (v.Count - 1)), 0, v.Count - 1)]; }

        // how far a point is inside the torso (0 = outside): the measured rim around the spine line (or, unmeasured, an ellipse per
        // quadrant), within the band.
        // hips/up/right are the body's frame now (pure; tested)
        public float Inside(Vector3 p, Vector3 hips, Vector3 up, Vector3 right)
        {
            if (!Valid) return 0f;
            var d = p - hips; float h = Vector3.Dot(d, up); if (h < Lo || h > Hi) return 0f;
            var fwd = Vector3.Cross(right, up);
            float x = Vector3.Dot(d, right), z = Vector3.Dot(d, fwd); float r = Mathf.Sqrt(x * x + z * z); if (r < 1e-4f) return Mathf.Min(Left, Right);
            return Mathf.Max(0f, Edge(x, z) - r);
        }
    }
}
