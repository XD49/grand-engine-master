
using GE.Survival.AnimMix;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace GE.Survival.Shepherd.Room
{
    /// <summary>STAND-IN poses for the leap, from clips we have: the running dive roll is the leap, the landing roll and the getting up; "fc fall flat" is the lying. They play on a skeleton of
    /// their own and his joints are taken from it (the walker's foot IK bends any clip that plays over it, FreeClimberFall found). Between the animator and MixBody, so the rifle follows the hand</summary>
    public sealed class LeapPose
    {
        // s in "roll running dive": the spring, the hands at the ground, on his feet again; where the getting up joins
        public static float LeapFrom = 0.12f, LeapTo = 0.5f, RollTo = 1.25f, StandFrom = 0.95f, LieAt = 1.5f;
        readonly MixBody mix; readonly GameObject doll; readonly Transform[] to = new Transform[24], from = new Transform[24]; readonly Transform hips, dollHips; readonly PlayableGraph graph; readonly AnimationMixerPlayable mixer; readonly AnimationClipPlayable[] play = new AnimationClipPlayable[2];
        public readonly bool Ok; public float W { get; private set; } float flat, lieYaw; Vector2 lieOff; public float RollLen, FlatLen;
        public LeapPose(MixBody body, FreeClimbSettings falls)
        {
            mix = body; var roll = mix.Settings.Find("roll running dive")?.clip; var lie = falls ? falls.Get("fc fall flat") : null; if (!roll || lie == null || !lie.clip) return; RollLen = roll.length; FlatLen = lie.clip.length;
            var a = mix.Anim; doll = new GameObject("leap doll") { hideFlags = HideFlags.DontSave }; doll.transform.localScale = a.transform.lossyScale; var map = new System.Collections.Generic.Dictionary<Transform, Transform>(); Copy(a.transform, doll.transform, map);
            var d = doll.AddComponent<Animator>(); d.avatar = a.avatar; d.applyRootMotion = false; d.cullingMode = AnimatorCullingMode.AlwaysAnimate; hips = a.GetBoneTransform(HumanBodyBones.Hips); dollHips = map[hips];
            for (int i = 1; i < 24; i++) { to[i] = a.GetBoneTransform((HumanBodyBones)i); if (to[i]) from[i] = map[to[i]]; } // not the fingers: they keep the rifle
            graph = PlayableGraph.Create("Leap"); graph.SetTimeUpdateMode(DirectorUpdateMode.Manual); mixer = AnimationMixerPlayable.Create(graph, 2); var clips = new[] { roll, lie.clip };
            for (int i = 0; i < 2; i++) { play[i] = AnimationClipPlayable.Create(graph, clips[i]); play[i].SetApplyFootIK(false); play[i].SetSpeed(0); mixer.ConnectInput(i, play[i], 0); }
            var o = AnimationPlayableOutput.Create(graph, "Leap", d); o.SetSourcePlayable(mixer); graph.Play();
            // he lies with his head where he leaps to, whichever way the clip was made
            Sample(0f, LieAt, 1f); var head = map[a.GetBoneTransform(HumanBodyBones.Head)].position - dollHips.position; lieYaw = -Mathf.Atan2(head.x, head.z) * Mathf.Rad2Deg; var h = dollHips.position; Sample(LeapTo, 0f, 0f); lieOff = new Vector2(dollHips.position.x - h.x, dollHips.position.z - h.z); Ok = true;
        }
        static void Copy(Transform a, Transform b, System.Collections.Generic.Dictionary<Transform, Transform> map) { foreach (Transform c in a) { var x = new GameObject(c.name) { hideFlags = HideFlags.DontSave }.transform; x.SetParent(b, false); x.localPosition = c.localPosition; x.localRotation = c.localRotation; x.localScale = c.localScale; map[c] = x; Copy(c, x, map); } }
        public void Drop() { if (graph.IsValid()) graph.Destroy(); if (doll) Object.Destroy(doll); }
        void Sample(float rollS, float flatS, float flatW) { play[0].SetTime(Mathf.Clamp(rollS, 0f, RollLen - 0.01f)); play[1].SetTime(Mathf.Clamp(flatS, 0f, FlatLen - 0.01f)); mixer.SetInputWeight(0, 1f - flatW); mixer.SetInputWeight(1, flatW); graph.Evaluate(0f); }
        /// <summary>For the gate: the clip's hips and head over its ground at this time, m</summary>
        public (float hips, float head) Heights(float s) { Sample(s, 0f, 0f); Transform hd = from[(int)HumanBodyBones.Head]; return (dollHips.position.y, hd.position.y); }

        /// <summary>After the animator, once a frame. lift: how far the snow's top is over his feet, m; n: the ground he lies on</summary>
        public void Show(LeapRule r, LeapNumbers num, float dt, float lift, Vector3 n)
        {
            W = Mathf.MoveTowards(W, r.On ? 1f : 0f, dt / (r.On ? 0.07f : 0.18f)); if (!Ok || W <= 0f) { flat = 0f; return; } float u, s = RollTo;
            switch (r.Now)
            {
                case LeapRule.Phase.Leap: u = Mathf.Clamp01(r.T / Mathf.Max(0.05f, num.airS)); s = Mathf.Lerp(LeapFrom, LeapTo, u); break;
                case LeapRule.Phase.Roll: u = Mathf.Clamp01(r.T / Mathf.Max(0.05f, num.rollS)); s = Mathf.Lerp(LeapTo, RollTo, u); break;
                case LeapRule.Phase.Lie: s = LeapTo; break;
                case LeapRule.Phase.Stand: u = Mathf.Clamp01(r.T / Mathf.Max(0.05f, num.standS)); s = Mathf.Lerp(StandFrom, RollTo, u); break;
            }
            flat = Mathf.MoveTowards(flat, r.Now == LeapRule.Phase.Lie ? 1f : 0f, dt / (r.Now == LeapRule.Phase.Stand ? Mathf.Max(0.05f, num.standS * 0.55f) : 0.14f));
            float f = Mathf.SmoothStep(0f, 1f, flat), k = Mathf.SmoothStep(0f, 1f, W); Sample(s, LieAt, 0f); var p0 = dollHips.position; var r0 = dollHips.rotation; var body = mix.transform; var turn = Quaternion.identity;
            var q0 = new Quaternion[24]; for (int i = 1; i < 24; i++) if (from[i]) q0[i] = from[i].localRotation;
            if (f > 0f) { Sample(s, LieAt, 1f); turn = Quaternion.Euler(0f, lieYaw, 0f); p0 = Vector3.Lerp(p0, dollHips.position + new Vector3(lieOff.x, lift, lieOff.y), f); r0 = Quaternion.Slerp(r0, turn * dollHips.rotation, f); }
            for (int i = 1; i < 24; i++) if (from[i] && to[i]) to[i].localRotation = Quaternion.Slerp(to[i].localRotation, f > 0f ? Quaternion.Slerp(q0[i], from[i].localRotation, f) : q0[i], k);
            var lean = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, n), f); var at = body.position + lean * (body.rotation * p0); hips.SetPositionAndRotation(Vector3.Lerp(hips.position, at, k), Quaternion.Slerp(hips.rotation, lean * body.rotation * r0, k));
        }
    }
}
