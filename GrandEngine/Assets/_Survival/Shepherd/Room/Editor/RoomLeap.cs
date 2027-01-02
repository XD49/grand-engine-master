using System;
using System.Collections;
using GE.Survival.AnimMix;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Move;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Shepherd.Room.EditorTools
{
    // FIGHT-LEAP-1: real keys in the room. Stage L of the room's gate
    static partial class RoomGate
    {
        static MoveAct A => R.Rig.Act;
        static LeapSettings Lp => A.leap;

        /// <summary>From standing or running: Space with these keys, a second press so long after the first (under 0: none)</summary>
        static IEnumerator LeapOnce(string name, Key[] keys, float runS, float again, Action<float, float, float> done)
        {
            yield return Until(() => A.Now == MoveAct.Act.None, 4f);
            yield return Secs(1.2f);
            foreach (var k in keys) GateInput.Hold(k, true);
            yield return Secs(runS);
            var w = R.Rig.Player;
            int leaps = A.Leaps;
            float before = w.Speed, pressed = Time.time;
            var from = R.Me;
            GateInput.Hold(Key.Space, true);
            yield return Until(() => A.Leaps > leaps, 1f);
            float took = Time.time - pressed;
            Check(A.Leaps == leaps + 1, $"{name}: one leap, {took:0.000} s after the press");
            yield return null;
            GateInput.Hold(Key.Space, false);
            // the keys come up in the air, so that he lies; a roll keeps them
            if (again < 0f) foreach (var k in keys) GateInput.Hold(k, false);
            float t0 = Time.time - A.PartS, low = 9f;
            bool twice = false;
            int pic = 0;
            while (A.Leaping && Time.time - t0 < 2.2f)
            {
                float s = Time.time - t0;
                if (again >= 0f && !twice && s >= again) { twice = true; GateInput.Hold(Key.Space, true); }
                else if (twice) GateInput.Hold(Key.Space, false);
                var hips = R.Rig.Mix.Anim.GetBoneTransform(HumanBodyBones.Hips).position;
                var head = R.Rig.Mix.Anim.GetBoneTransform(HumanBodyBones.Head).position;
                low = Mathf.Min(low, hips.y - R.Me.y);
                Debug.Log($"LEAP {name} {s:0.00} {A.Now} hips {hips.y - R.Me.y:0.00} head {head.y - R.Me.y:0.00} ahead {Vector3.Dot(head - hips, A.Dir):0.00} gone {Flat2(R.Me - from):0.00} shown lying {R.Rig.Free && R.Rig.Free.LeapShown} clip {R.Rig.Mix.Anim.GetCurrentAnimatorStateInfo(0).normalizedTime:0.00}");
                if (pic < 9 && s >= pic * 0.16f)
                {
                    var side = Vector3.Cross(Vector3.up, A.Dir);
                    yield return Look($"L_{name}_{pic}", R.Me + side * 4f + Vector3.up * 1.3f, R.Me + Vector3.up * 0.6f);
                    pic++;
                }
                else yield return null;
            }
            done(Time.time - t0, Flat2(R.Me - from), w.Speed);
            Debug.Log($"LEAP {name}: before {before:0.0} m/s, went {Flat2(R.Me - from):0.00} m, lowest hips {low:0.00}, now {A.Now}");
            GateInput.Hold(Key.Space, false);
        }

        static IEnumerator LeapCheck()
        {
            R.GateSafe = true;
            Check(MoveAct.LeapOn && MoveAct.LeapKeys, "fight.leap is on and he is in fight mode");
            var mix = R.Rig.Mix;
            // forward, left and back: he lies, head the way he leapt, till a key
            foreach (var (name, key) in new[] { ("forward", Key.W), ("left", Key.A), ("back", Key.S) })
            {
                yield return LeapOnce(name, new[] { key }, 1.2f, -1f, (s, m, v) => Check(m > Lp.farM * 0.3f, $"{name}: {m:0.0} m"));
                Check(A.Now == MoveAct.Act.Prone, $"{name}: he lies with no key held ({A.Now})");
                Check(R.Rig.Free && R.Rig.Free.LeapShown, $"{name}: shown lying");
                GateInput.Hold(Key.W, true);
                float t = Time.time;
                yield return Until(() => !A.Leaping, 3f);
                float up = Time.time - t;
                yield return Secs(0.5f);
                Check(up < Lp.upS + 0.2f && R.Rig.Player.Speed > 0.5f, $"{name}: a key gets him up in {up:0.00} s and he goes at {R.Rig.Player.Speed:0.0} m/s");
                GateInput.Hold(Key.W, false);
            }
            // no key: the way he looks
            yield return LeapOnce("none", new Key[0], 0f, -1f, (s, m, v) => { });
            Check(Vector3.Dot(A.Dir, Quaternion.Euler(0f, R.T.Camera.Yaw, 0f) * Vector3.forward) > 0.95f, "no key: he leaps the way he looks");
            yield return GateInput.HoldFor(Key.W, 1.2f);
            // timed: a roll and on
            int rolls = A.LeapRolls;
            yield return LeapOnce("timed", new[] { Key.W, Key.LeftShift }, 2f, Lp.airS - 0.1f, (s, m, v) => Check(s < Lp.airS + Lp.rollS + 0.15f, $"timed: {m:0.0} m in {s:0.00} s, out of it at {v:0.0} m/s"));
            Check(A.LeapRolls == rolls + 1 && A.Now == MoveAct.Act.None, "timed: the landing was a roll");
            float least = 99f, end = Time.time + 0.4f;
            while (Time.time < end) { yield return null; least = Mathf.Min(least, R.Rig.Player.Speed); }
            Check(least > 1f, $"timed: never under {least:0.0} m/s in the 0.4 s after");
            GateInput.Hold(Key.W, false);
            GateInput.Hold(Key.LeftShift, false);
            // too early: no roll
            int early = A.LeapEarly;
            yield return LeapOnce("early", new[] { Key.W }, 1f, 0.07f, (s, m, v) => { });
            Check(A.LeapRolls == rolls + 1 && A.LeapEarly == early + 1, "a press too early: no roll");
            GateInput.Hold(Key.W, false);
            yield return Until(() => !A.Leaping, 3f);
            // Ctrl: crouch, standing and walking, never a dodge
            yield return Secs(1f);
            int dives = A.Dives;
            GateInput.Hold(Key.W, true);
            yield return Secs(0.6f);
            yield return GateInput.Tap(Key.LeftCtrl);
            yield return Secs(0.4f);
            Check(mix.Crouched && A.Dives == dives, "Left Ctrl while he walks: he crouches, no dodge");
            yield return GateInput.Tap(Key.LeftCtrl);
            GateInput.Hold(Key.W, false);
            yield return Secs(0.4f);
            Check(!mix.Crouched, "Left Ctrl again: he stands");
            // work mode: Space is the jump
            yield return GateInput.Tap(GE.Survival.Loop.LoopModes.SwitchKey);
            yield return Secs(1.2f);
            int jumps = A.Jumps, was = A.Leaps;
            yield return GateInput.Tap(Key.Space);
            yield return Secs(0.3f);
            Check(A.Leaps == was && A.Jumps == jumps + 1, "work mode: Space jumps as before");
        }
    }

    public static class LeapClip
    {
        /// <summary>Where the roll clip's parts are: hips, head and hands over its lowest foot of the first frame</summary>
        public static void Measure()
        {
            var go = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Survival/Anim/Mix/Mannequin_v03.prefab"));
            AnimationClip clip = null;
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath("Assets/_Survival/Art/Characters/Mannequin_v03/Clips/roll running dive.fbx")) if (o is AnimationClip c && !c.name.StartsWith("__")) clip = c;
            var an = go.GetComponentInChildren<Animator>();
            float Y(HumanBodyBones b) => an.GetBoneTransform(b).position.y;
            for (float t = 0f; t <= clip.length + 0.001f; t += 1f / 15f)
            {
                clip.SampleAnimation(an.gameObject, t);
                Debug.Log($"LEAPCLIP {t:0.00} hips {Y(HumanBodyBones.Hips):0.00} head {Y(HumanBodyBones.Head):0.00} hands {Y(HumanBodyBones.LeftHand):0.00} {Y(HumanBodyBones.RightHand):0.00} feet {Y(HumanBodyBones.LeftFoot):0.00} {Y(HumanBodyBones.RightFoot):0.00}");
            }
            EditorApplication.Exit(0);
        }
    }
}
