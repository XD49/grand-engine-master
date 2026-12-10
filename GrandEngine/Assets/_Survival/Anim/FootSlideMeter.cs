using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Anim
{
    // Measures foot slide: how fast a foot that is on the ground moves along the ground (should be 0), and how far a planted
    // sole sits off its ground (floating or sunk in; should be 0). Reads the bones after animation and IK, every frame.
    public sealed class FootSlideMeter
    {
        readonly Transform[] toes = new Transform[2], feet = new Transform[2];
        readonly Vector3[] last = new Vector3[2]; readonly float[] lastGap = new float[2]; bool haveLast;
        public float ToeBase = 0.03f; // toe bone height over the sole, measured standing on flat ground
        public float ContactBand = 0.04f;

        // per frame: the lower foot (the support foot), its gap over its own ground and its speed along the ground;
        // and how deep either toe is pushed into the ground
        struct Rec { public float Gap, PrevGap, Speed, Fwd; }
        readonly System.Collections.Generic.List<Rec> rec = new System.Collections.Generic.List<Rec>();
        float sunkSum;
        public Vector3 Forward = Vector3.forward; // the way the body goes (set each frame); the signed slide is along it
        public float MeanSlideForward { get; private set; } // + = the planted foot drifts forward (the clip's feet move too slowly)
        public int Frames => rec.Count;
        public int ContactFrames { get; private set; }
        public float MeanSlide { get; private set; }
        public float SlideMax { get; private set; }
        public float MeanGap { get; private set; }
        public float MeanAbsGap { get; private set; }
        public float MeanSunk => rec.Count > 0 ? sunkSum / rec.Count : 0f; // m of toe under the ground, both feet, per frame

        public FootSlideMeter(Animator a)
        {
            feet[0] = a.GetBoneTransform(HumanBodyBones.LeftFoot); feet[1] = a.GetBoneTransform(HumanBodyBones.RightFoot);
            var tl = a.GetBoneTransform(HumanBodyBones.LeftToes); var tr = a.GetBoneTransform(HumanBodyBones.RightToes);
            toes[0] = tl != null ? tl : feet[0]; toes[1] = tr != null ? tr : feet[1];
        }

        public void Reset() { rec.Clear(); sunkSum = 0f; haveLast = false; ContactFrames = 0; MeanSlideForward = 0f; MeanSlide = SlideMax = MeanGap = MeanAbsGap = 0f; }

        // ground(x, z) = the height the sole should be at (surface, minus the snow a foot sinks into when that layer is on).
        public void Sample(System.Func<float, float, float> ground, float dt)
        {
            if (dt <= 0f) return;
            float lowGap = float.MaxValue; int low = 0; var now = new Vector3[2]; var gaps = new float[2]; float sunk = 0f;
            for (int i = 0; i < 2; i++)
            {
                now[i] = toes[i].position;
                float gap = now[i].y - ToeBase - ground(now[i].x, now[i].z); gaps[i] = gap;
                sunk += Mathf.Max(0f, -gap);
                if (gap < lowGap) { lowGap = gap; low = i; }
            }
            if (haveLast)
            {
                var d = now[low] - last[low]; d.y = 0f;
                var f = Forward; f.y = 0f; f.Normalize(); rec.Add(new Rec { Gap = lowGap, PrevGap = lastGap[low], Speed = d.magnitude / dt, Fwd = Vector3.Dot(d, f) / dt }); sunkSum += sunk;
                Compute();
            }
            last[0] = now[0]; last[1] = now[1]; lastGap[0] = gaps[0]; lastGap[1] = gaps[1]; haveLast = true;
        }

        // the support foot is planted while it is within ContactBand of its lowest point in the window (so a body that
        // floats or sinks a little everywhere still has its stance frames found); its speed along the ground between two
        // planted frames is the slide (the frame a foot comes down in is its landing, not a slide)
        void Compute()
        {
            float min = float.MaxValue; foreach (var r in rec) min = Mathf.Min(min, r.Gap);
            float cut = min + ContactBand; int n = 0; float s = 0f, mx = 0f, g = 0f, ga = 0f, sf = 0f;
            foreach (var r in rec) { if (r.Gap > cut || r.PrevGap > cut) continue; n++; s += r.Speed; sf += r.Fwd; mx = Mathf.Max(mx, r.Speed); g += r.Gap; ga += Mathf.Abs(r.Gap); }
            ContactFrames = n; MeanSlide = n > 0 ? s / n : 0f; SlideMax = mx; MeanGap = n > 0 ? g / n : 0f; MeanAbsGap = n > 0 ? ga / n : 0f; MeanSlideForward = n > 0 ? sf / n : 0f;
        }

        public float ToeHeightOver(System.Func<float, float, float> ground)
        {
            float m = float.MaxValue;
            for (int i = 0; i < 2; i++) { var p = toes[i].position; m = Mathf.Min(m, p.y - ground(p.x, p.z)); }
            return m;
        }
    }
}
