using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Anim
{
    // A body's torso, measured once from its own mesh in the rest pose (right after it is made, before the Animator runs):
    // the vertices bound mostly to the hips, spine, chest or upper legs, in a band from the hips up part of the way to the neck,
    // in the body's own frame (right = left upper arm -> right upper arm, up = hips -> neck). Half widths per side and depth
    // front / back are a high percentile of how far out those vertices go. Used to keep the arms out of a bulky coat
    // (the clips were made for the slim reference body) and to measure how far a forearm goes into the torso.
    public struct TorsoShape
    {
        public bool Valid;
        public float Left, Right, Front, Back; // m from the hips -> neck line
        public float Lo, Hi;                   // the band, m above the hips along the spine
        public int Verts;

        static readonly HumanBodyBones[] Torso = { HumanBodyBones.Hips, HumanBodyBones.Spine, HumanBodyBones.Chest, HumanBodyBones.UpperChest, HumanBodyBones.LeftUpperLeg, HumanBodyBones.RightUpperLeg };

        public static TorsoShape Measure(Animator a, float bandTop, float percentile)
        {
            var t = new TorsoShape();
            var hips = a.GetBoneTransform(HumanBodyBones.Hips); var neck = a.GetBoneTransform(HumanBodyBones.Neck) ?? a.GetBoneTransform(HumanBodyBones.Head);
            var ual = a.GetBoneTransform(HumanBodyBones.LeftUpperArm); var uar = a.GetBoneTransform(HumanBodyBones.RightUpperArm);
            if (!hips || !neck || !ual || !uar) return t;
            Vector3 o = hips.position, up = (neck.position - o); float span = up.magnitude; if (span < 0.1f) return t; up /= span;
            var right = uar.position - ual.position; right -= Vector3.Project(right, up); if (right.sqrMagnitude < 1e-6f) return t; right.Normalize();
            var fwd = Vector3.Cross(right, up);
            t.Lo = -0.02f; t.Hi = span * bandTop;
            var torso = new HashSet<Transform>(); foreach (var b in Torso) { var tr = a.GetBoneTransform(b); if (tr) torso.Add(tr); }
            List<float> L = new List<float>(), R = new List<float>(), F = new List<float>(), B = new List<float>();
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
                }
            }
            t.Verts = L.Count + R.Count;
            if (L.Count < 10 || R.Count < 10 || F.Count < 10 || B.Count < 10) return t;
            t.Left = Pct(L, percentile); t.Right = Pct(R, percentile); t.Front = Pct(F, percentile); t.Back = Pct(B, percentile);
            t.Valid = true; return t;
        }

        static float Pct(List<float> v, float p) { v.Sort(); return v[Mathf.Clamp(Mathf.RoundToInt(p * (v.Count - 1)), 0, v.Count - 1)]; }

        // how far a point is inside the torso (0 = outside): the torso as an ellipse per quadrant around the spine line, within the band.
        // hips/up/right are the body's frame now (pure; tested)
        public float Inside(Vector3 p, Vector3 hips, Vector3 up, Vector3 right)
        {
            if (!Valid) return 0f;
            var d = p - hips; float h = Vector3.Dot(d, up); if (h < Lo || h > Hi) return 0f;
            var fwd = Vector3.Cross(right, up);
            float x = Vector3.Dot(d, right), z = Vector3.Dot(d, fwd); float r = Mathf.Sqrt(x * x + z * z); if (r < 1e-4f) return Mathf.Min(Left, Right);
            float w = x < 0f ? Left : Right, dp = z < 0f ? Back : Front;
            // the ellipse's radius in this direction
            float cx = x / r, cz = z / r; float edge = 1f / Mathf.Sqrt(cx * cx / (w * w) + cz * cz / (dp * dp));
            return Mathf.Max(0f, edge - r);
        }
    }
}
