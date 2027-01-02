using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using GE.Survival.Core;
using GE.Survival.Move;

namespace GE.Survival.AnimMix
{
    // CLIMB-2 B14: out of stamina, shown with clips (the director, 12-23: "Try the clip first"; no ragdoll).
    // On a slope he rolls down it, lying across the fall line, for as long as the walker goes down; where the walker stops he gets up.
    // Off a wall the air is MixBody's own fall; a landing that hurts is the flat landing, then the same get-up.
    // The walker does all the moving; this is only the picture, laid over the finished pose like the hold itself.
    public sealed partial class FreeClimber
    {
        enum Lie { None, Roll, Settle, Air, Land, GetUp }
        const int RollC = 0, FlatC = 1, UpC = 2;
        // the roll clip turns once between these, s, and goes this far doing it, m
        const float RollFrom = 0.4f, RollTo = 2.5f, RollM = 1.14f;
        // the flat landing: from the moment his body meets the ground, s
        const float FlatFrom = 0.3f, FlatTo = 0.9f, FlatSpeed = 1.5f;
        // the same clip begins in the air, belly down with his arms out: held there while he falls. There his hips are this far over his feet, m;
        // from the air the landing is the clip from its start, at this speed; by this time in it the clip has his hips where the walker has them, s
        const float AirHips = 1.0f, AirSpeed = 1.1f, AirTo = 0.2f;
        // the get-up clip lies still till the first of these and stands by the second, s; he ends turned this far from where his head lay, deg
        const float UpFrom = 2.0f, UpTo = 5.3f, UpTurn = 58f;

        Lie lying;
        PlayableGraph lieGraph;
        AnimationMixerPlayable lieMix;
        AnimationPlayableOutput lieOut;
        AnimationClipPlayable[] liePlay;
        FreeClimbSettings.Clip[] lieClip;
        bool lieBound, lieTried;
        readonly float[] lieW = new float[LieN];
        readonly float[] lieAt = new float[LieN];
        float lieK, rollPh, lieT, upU;
        Vector3 lieAcross, lieN, lieWas, upStart, upEnd;
        bool fallOut, airLand;
        int fallOutFalls;
        float fallOutGround;
        float fallOutTop;

        /// <summary>He is down: rolling, landing flat or getting up. The keys do nothing till it ends</summary>
        public bool IsDown => lying != Lie.None;
        public string DownNow => lying.ToString();
        /// <summary>How much of the picture is the fall clips, 0..1</summary>
        public float DownShown => lieK;
        /// <summary>For the gate's lines: what the fall's clips are at</summary>
        /// <summary>For the gate: the weight of the hold's own pose on his body now, 0 to 1</summary>
        public float HoldWeight => graph.IsValid() ? UnityEngine.Playables.PlayableOutputExtensions.GetWeight(output) : 0f;
        public string DownState => $"k {lieK:0.00} w {lieW[0]:0.00}/{lieW[1]:0.00}/{lieW[2]:0.00} at {lieAt[0]:0.00}/{lieAt[1]:0.00}/{lieAt[2]:0.00} up {upU:0.00} fade {fade:0.00} limbW {limbW:0.00} seamT {seamT:0.0} mix {Mix.State} climbing {Mix.Climbing}/{Mix.ClimbExiting} tumbling {tumbling} ph {rollPh:0.000} across {lieAcross.x:0.00},{lieAcross.z:0.00} n {lieN.x:0.00},{lieN.y:0.00},{lieN.z:0.00}";
        /// <summary>For the gate: every fall clip that has a weight, the ground under him and how he lies on it</summary>
        public string FootState
        {
            get
            {
                string s = $"k {lieK:0.00} n {Deg(lieN):0} deg up {upU:0.00} drag {dragW:0.00}";
                for (int i = 0; i < LieN; i++) if (lieW[i] > 0f) s += $", {LieNames[i]} {lieW[i]:0.00} at {lieAt[i]:0.00}";
                return s;
            }
        }
        /// <summary>How fast he falls now, m/s</summary>
        public float FallMs => fallV;
        /// <summary>How long the last one took from where he stopped (or landed) to the keys back, s</summary>
        public float LastDownS { get; private set; }
        public int Downs { get; private set; }
        float lieStopT;

        // the keys do nothing while he is down: the move rules are asked for no direction
        sealed class Still : IWalkRules
        {
            public IWalkRules Inner;
            public FreeClimber Of;
            public void Step(Walker w, Vector3 dir, bool sprint, float dt, ref WalkStep st)
            {
                if (Inner == null) return;
                Inner.Step(w, Vector3.zero, false, dt, ref st);
                // the rule that forgets the height he let go at is for one step only
                if (Inner is FromHere f) Inner = f.Inner;
                if (Of) Of.DownHill(dt, ref st);
            }
        }

        bool LieBind()
        {
            if (lieBound) return true;
            if (lieTried) return false;
            if (bone == null || !hips) return false;
            lieTried = true;
            lieClip = System.Array.ConvertAll(LieNames, n => S.Get(n));
            foreach (var c in lieClip)
            {
                if (c == null || !c.clip || c.Rows < 2) return false;
            }
            lieGraph = PlayableGraph.Create("FreeClimbFall");
            lieGraph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
            lieMix = AnimationMixerPlayable.Create(lieGraph, LieN);
            liePlay = new AnimationClipPlayable[LieN];
            for (int i = 0; i < LieN; i++)
            {
                liePlay[i] = AnimationClipPlayable.Create(lieGraph, lieClip[i].clip);
                liePlay[i].SetApplyFootIK(false);
                liePlay[i].SetSpeed(0);
                lieMix.ConnectInput(i, liePlay[i], 0);
            }
            DollMake();
            lieOut = AnimationPlayableOutput.Create(lieGraph, "FreeClimbFall", dollAnim);
            lieOut.SetSourcePlayable(lieMix);
            lieOut.SetWeight(1f);
            lieGraph.Play();
            lieBound = true;
            return true;
        }
        void LieDestroy()
        {
            if (lieGraph.IsValid()) lieGraph.Destroy();
            if (doll) Destroy(doll);
        }

        // B22 (the knee whip, Coder 2's real keys: a leg flicks through his body, 57 to 142 cm in a frame). It is not in the clips and not in their FBX
        // (the FBX's knees: 15 cm in 1/30 s at most). The walker's animation has 'foot IK' on in its states, and the animator solves that on the last pose
        // of the frame, whoever gave it: on the fall's clips too, toward where the walker's own clip has his feet. Measured on 'fc get up face' at 3.03 s,
        // before any IK of ours: 50 cm in a frame over the walker's animation, 2 cm with it taken off.
        // So the fall's clips play on a skeleton of their own, with no other animation on it, and his joints are taken from there
        GameObject doll;
        Animator dollAnim;
        Transform[] dollBone;
        Transform dollHips;
        void DollMake()
        {
            var a = Mix.Anim.transform;
            doll = new GameObject("FreeClimbFallDoll");
            doll.hideFlags = HideFlags.DontSave;
            doll.transform.localScale = a.lossyScale;
            var map = new System.Collections.Generic.Dictionary<Transform, Transform>();
            DollCopy(a, doll.transform, map);
            dollAnim = doll.AddComponent<Animator>();
            dollAnim.avatar = Mix.Anim.avatar;
            dollAnim.applyRootMotion = false;
            dollAnim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            dollBone = new Transform[bone.Length];
            for (int i = 0; i < bone.Length; i++) dollBone[i] = map[bone[i]];
            dollHips = map[hips];
            dollAnim.enabled = false;
        }
        static void DollCopy(Transform from, Transform to, System.Collections.Generic.Dictionary<Transform, Transform> map)
        {
            foreach (Transform c in from)
            {
                var g = new GameObject(c.name);
                g.hideFlags = HideFlags.DontSave;
                var x = g.transform;
                x.SetParent(to, false);
                x.localPosition = c.localPosition;
                x.localRotation = c.localRotation;
                x.localScale = c.localScale;
                map[c] = x;
                DollCopy(c, x, map);
            }
        }

        // B18 (Coder 2's real-key pass: off face 90 he went from the wall pose to lying flat in the air in 0.1 s).
        // Every joint goes from how it was last drawn on the hold to the clip's pose in this time, s; under it the clip is whole from the first frame
        const float LieInS = 0.3f;
        // he comes off the wall with this speed away from it, m/s
        const float FallPushMs = 0.9f;
        Quaternion[] lie0;
        Quaternion lie0R, drawnR;
        Vector3 lie0Off, drawnOff;
        float lieInT = 9f, lieInS = LieInS;
        void LieIn(float dt)
        {
            if (lie0 != null && lieInT < lieInS && lying != Lie.None)
            {
                lieInT += dt;
                float k = Mathf.SmoothStep(0f, 1f, lieInT / lieInS);
                var p = hips.position;
                var r = hips.rotation;
                for (int i = 0; i < bone.Length; i++) bone[i].localRotation = Quaternion.Slerp(lie0[i], bone[i].localRotation, k);
                hips.SetPositionAndRotation(Vector3.Lerp(Player.transform.position + lie0Off, p, k), Quaternion.Slerp(lie0R, r, k));
            }
            // last, after the way in from the hold: that pulled him into the ground again
            LieClear();
            drawnOff = hips.position - Player.transform.position;
            drawnR = hips.rotation;
        }

        void LieBegin(Lie how, Vector3 across, Vector3 n)
        {
            if (!S.fallClips || !LieBind()) return;
            if (lying == Lie.None) Pick();
            if (leapLie) airPick = 0;
            airLand = lying == Lie.Air && how == Lie.Land;
            if (lying == Lie.None && bone != null && lieK <= 0f)
            {
                lie0 ??= new Quaternion[bone.Length];
                for (int i = 0; i < bone.Length; i++) lie0[i] = bone[i].localRotation;
                lie0Off = drawnOff;
                lie0R = drawnR;
                lieInT = 0f;
                lieInS = how == Lie.Roll && Slides || how == Lie.Air && airPick == 4 ? SlideInS : LieInS;
                // the hold's own way out of its pose ends here: it ran on under the clips and came back for a frame at the end of the get-up (a toe 1.6 m)
                fade = 0f;
                // B21 (Coder 2's real keys on 2041598b1: after the get-up he stood frozen in the hold's pose, a foot a metre up). The hold's output is lowered
                // only while fade is over 0 (Update): with fade ended here it stayed at the weight it had (0.95). It ends with it
                if (graph.IsValid()) UnityEngine.Playables.PlayableOutputExtensions.SetWeight(output, 0f);
                limbW = 0f;
                footW = 0f;
                lieK = 1f;
                int first = ClipOf(how);
                for (int i = 0; i < LieN; i++) lieW[i] = i == first ? 1f : 0f;
            }
            if (lying == Lie.None)
            {
                Downs++;
                if (!(Player.Rules is Still)) Player.Rules = new Still { Inner = Player.Rules, Of = this };
            }
            lying = how;
            lieAcross = across;
            lieN = n;
            lieT = 0f;
            lieStopT = 0f;
            lieWas = Player.transform.position;
            if (how == Lie.Roll) rollPh = dragV = dragW = 0f;
            if (how == Lie.Air) rowW = 0f;
            if (how == Lie.Air)
            {
                lieAt[FlatC] = lieAt[AirB] = 0f;
                airCT = 0f;
            }
            if (how == Lie.Land) if (LandClip != FlatC) lieAt[LandClip] = LandFrom;
            if (how == Lie.Land) lieAt[FlatC] = airLand ? 0f : FlatFrom;
        }
        void LieEnd()
        {
            lying = Lie.None;
            LastDownS = lieStopT;
            if (!tumbling && Player.Rules is Still s) Player.Rules = s.Inner;
        }
        void RollBegin()
        {
            var d = Vector3.ProjectOnPlane(Vector3.down, N).normalized;
            // the slide goes feet first: its clip has his head behind its origin
            LieBegin(Lie.Roll, SlopeFrame(Mathf.Clamp(S.slopeTumble, 0, 2), d, N), N);
        }
        void FallOutBegin()
        {
            fallOut = true;
            fallOutFalls = Body.Falls;
            fallOutGround = 0f;
            fallOutTop = Player.transform.position.y;
            // a fall that will hurt is shown as one from the start: belly down, arms out, along the wall
            var feet = Player.transform.position;
            float drop = LedgeFind.Ray(Q, feet + Vector3.up * 0.3f, Vector3.down, 80f, out var h) ? h.distance - 0.3f : 80f;
            if (Body.Settings.fall.Hurt(drop, 0f) > 0f)
            {
                LieBegin(Lie.Air, AirFrame(S.wallFall), Vector3.up);
                // B18: away from the wall as he comes off it
                Fly(MixClimber.Flat(N).normalized, 99f, FallPushMs, false);
            }
        }

        void LieStep(float dt)
        {
            LeapLieStep();
            if (fallOut && (lying == Lie.None || lying == Lie.Air))
            {
                fallOutGround = Player.Grounded ? fallOutGround + dt : 0f;
                // the wall stands on a slope he cannot walk on: he goes on down it
                if ((Body.Falls != fallOutFalls || fallOutGround > 0.1f) && Now == Mode.Off && TumbleOn(fallOutTop, fallOutFalls)) fallOut = false;
                else if (Body.Falls != fallOutFalls)
                {
                    fallOut = false;
                    // he lies along the wall, not with his head in it
                    if (Body.LastFallHurt > 0f) LieBegin(Lie.Land, lying == Lie.Air ? lieAcross : AirFrame(S.wallFall), Vector3.up);
                    else if (lying == Lie.Air) LieEnd();
                }
                else if (fallOutGround > 0.3f || Now != Mode.Off)
                {
                    fallOut = false;
                    if (lying == Lie.Air) LieEnd();
                }
            }
            if (!lieBound) return;
            dollAnim.enabled = lying != Lie.None || lieK > 0f;
            int want = ClipOf(lying);
            float kTo = lying != Lie.None ? 1f : 0f;
            lieK = Mathf.MoveTowards(lieK, kTo, dt / (lying == Lie.Air ? 0.35f : lying == Lie.Land ? 0.28f : lying == Lie.None ? 0.25f : lying == Lie.Roll ? 0.4f : 0.2f));
            if (lying != Lie.None || lieK > 0f)
            {
                for (int i = 0; i < LieN; i++)
                {
                    if (lying != Lie.None) lieW[i] = Mathf.MoveTowards(lieW[i], i == want ? 1f : 0f, dt / (lieK < 0.5f ? 0.01f : lying == Lie.GetUp && lieW[SitC] > 0f ? SitUpInS : 0.2f));
                    lieMix.SetInputWeight(i, lieW[i]);
                }
            }
            if (lying == Lie.None) return;
            // no gun, no jump and no dive from the ground (not in the air: there the move rules would forget the height he fell from)
            if (lying != Lie.Air && !leapLie) MoveAct.KnockedUntil = Mathf.Max(MoveAct.KnockedUntil, Time.time + 0.1f);
            var feet = Player.transform.position;
            float moved = (feet - lieWas).magnitude;
            lieWas = feet;
            if (moved > 3f)
            {
                // he was put somewhere else (a lane key, a new start): he stands there
                LieEnd();
                fallOut = false;
                lieK = 0f;
                return;
            }
            if (LedgeFind.Ray(Q, feet + Vector3.up * 0.6f, Vector3.down, 1.6f, out var h))
            {
                var n = lying == Lie.GetUp ? Vector3.Slerp(h.normal, Vector3.up, Mathf.Clamp01(upU * 2f)) : h.normal;
                lieN = Vector3.Slerp(lieN, n, Mathf.Clamp01(10f * dt)).normalized;
                if (lying == Lie.Roll && Deg(h.normal) > 20f)
                {
                    // across the fall line of the ground he is on now
                    var d = Vector3.ProjectOnPlane(Vector3.down, h.normal).normalized;
                    var a = SlopeFrame(slidePick, d, h.normal);
                    lieAcross = Vector3.Slerp(lieAcross, a, Mathf.Clamp01(4f * dt)).normalized;
                }
            }
            lieAcross = Vector3.ProjectOnPlane(lieAcross, lieN).normalized;
            LifeStep(moved, dt);
            PickTimes(dt);
            if (lying == Lie.Roll)
            {
                // he turns with the ground he covers, but a body does not spin like a wheel
                rollPh += Mathf.Clamp(moved / Mathf.Max(1e-4f, dt) / RollM, 0.6f, 1.6f) * dt;
                if (!tumbling)
                {
                    lying = Lie.Settle;
                    // B32: he has been still as long as the tumble took to call itself over: that is part of the rest, not before it
                    settleT = tumbleStand;
                }
            }
            else if (lying == Lie.Settle)
            {
                lieStopT += dt;
                settleT += dt;
                // on his back there is no turn to finish: he lies a moment
                if (Slides)
                {
                    if (settleT >= SlideRestS) UpBegin();
                }
                // the turn he is in is finished, face down
                else
                {
                float f = rollPh - Mathf.Floor(rollPh);
                float next = rollPh + 2f * dt;
                if (f < 0.06f || f > 0.94f || Mathf.Floor(next) > Mathf.Floor(rollPh)) UpBegin();
                else rollPh = next;
                }
            }
            else if (lying == Lie.Land)
            {
                lieStopT += dt;
                if (LandClip != FlatC)
                {
                    float was = lieAt[LandClip];
                    lieAt[LandClip] = Mathf.Min(LandTo, was + dt * LandSpeed);
                    LandWalk(was, lieAt[LandClip]);
                    if (lieAt[LandClip] >= LandTo) UpBegin();
                }
                else
                {
                // from the air: the clip's own drop to the ground near its own speed (faster, his body would jump), the lying still after it quickly
                lieAt[FlatC] += dt * (!airLand ? FlatSpeed : lieAt[FlatC] < 0.35f ? AirSpeed : 3f);
                if (leapLie)
                {
                    // he lies till the leap's own rule gets him up
                    lieAt[FlatC] = Mathf.Min(lieAt[FlatC], FlatTo);
                    if (Climber.Act.Now == MoveAct.Act.Rise) UpBegin();
                }
                else if (lieAt[FlatC] >= FlatTo) UpBegin();
                }
            }
            else if (lying == Lie.GetUp)
            {
                lieStopT += dt;
                upU = Mathf.Min(1f, upU + dt / rise.Secs);
                lieAt[rise.Clip] = Mathf.Lerp(rise.From, rise.To, upU);
                // the walker goes where the clip's hips go, so the body is over him when the keys come back
                var to = Vector3.Lerp(upStart, upEnd, UpWay);
                var step = MixClimber.Flat(to - feet);
                if (step.sqrMagnitude > 1e-8f) Player.Controller.Move(step);
                lieWas = Player.transform.position;
                // the keys cut each get-up at the same part of it
                bool cut = upU * S.getUpS >= S.getUpCutS && Vector2.ClampMagnitude(Player.Move, 1f).magnitude >= 0.3f;
                if ((upU >= 1f || cut) && !leapLie) LieEnd();
            }
            float fr = rollPh - Mathf.Floor(rollPh);
            lieAt[RollC] = Mathf.Lerp(RollFrom, RollTo, fr);
            for (int i = 0; i < LieN; i++) liePlay[i].SetTime(Mathf.Min(lieAt[i], lieClip[i].clip.length - 0.001f));
        }
        float settleT;
        void UpBegin()
        {
            rise = RiseFrom(lying);
            lying = Lie.GetUp;
            upU = 0f;
            lieAt[rise.Clip] = rise.From;
            var frame = Quaternion.LookRotation(lieAcross, lieN);
            var a = lieClip[rise.Clip].At(0, rise.From / lieClip[rise.Clip].length);
            var b = lieClip[rise.Clip].At(0, rise.To / lieClip[rise.Clip].length);
            upStart = Player.transform.position;
            upEnd = upStart + MixClimber.Flat(frame * new Vector3(b.x - a.x, 0f, b.z - a.z));
            // he stands the way the clip stands him
            float yw = MixClimber.Heading(MixClimber.Flat(lieAcross)) + rise.Turn;
            Tp(upStart, yw);
        }

        // As the clips hand him back he can be half a turn from where his walk has him (W held: he turns round at once). The short way
        // round then changes sides from one frame to the next and he jumps: here every joint and the hips keep the way round they began with.
        Quaternion[] backWas;
        bool backOn;
        Quaternion BackTurn(int i, Quaternion from, Quaternion to, float k)
        {
            var d = Quaternion.Inverse(from) * to;
            bool flip = backOn ? Quaternion.Dot(d, backWas[i]) < 0f : d.w < 0f;
            if (flip) d = new Quaternion(-d.x, -d.y, -d.z, -d.w);
            backWas[i] = d;
            var axis = new Vector3(d.x, d.y, d.z);
            float s = axis.magnitude;
            if (s < 1e-5f) return from;
            float deg = 2f * Mathf.Atan2(s, d.w) * Mathf.Rad2Deg;
            return from * Quaternion.AngleAxis(deg * k, axis / s);
        }

        // after the pose: the clips' own frame is laid on the ground under the walker
        bool LiePose()
        {
            if (!lieBound || lieK <= 0f) return false;
            var A = Mix.Anim.transform;
            float k = Mathf.SmoothStep(0f, 1f, lieK);
            var frame = Quaternion.LookRotation(lieAcross, lieN);
            var feet = Player.transform.position;
            Vector3 ground = feet;
            // in the air the walker carries him: the ground coming up under him is not his yet
            if (lying != Lie.Air && LedgeFind.Ray(Q, feet + Vector3.up * 0.6f, Vector3.down, 1.6f, out var h)) ground = h.point;
            ground.y = feet.y + GroundSoft(ground.y - feet.y);
            // where each clip has his hips over its own origin: taken out, the walker carries him
            Vector3 off = Vector3.zero;
            float sum = 0f;
            for (int i = 0; i < LieN; i++)
            {
                if (lieW[i] <= 0f) continue;
                off += OffOf(i) * lieW[i];
                sum += lieW[i];
            }
            if (sum > 1e-4f) off /= sum;
            // his joints, from the skeleton the clips play on
            var D = doll.transform;
            if (backWas == null || backWas.Length != bone.Length + 1) backWas = new Quaternion[bone.Length + 1];
            for (int i = 0; i < bone.Length; i++)
            {
                if (bone[i] == hips) continue;
                bone[i].localRotation = lying == Lie.None ? BackTurn(i, bone[i].localRotation, dollBone[i].localRotation, k) : Quaternion.Slerp(bone[i].localRotation, dollBone[i].localRotation, k);
            }
            var local = Quaternion.Inverse(D.rotation) * (dollHips.position - D.position) - off;
            var p = ground + frame * local;
            var r = frame * Quaternion.Inverse(D.rotation) * dollHips.rotation;
            hips.SetPositionAndRotation(Vector3.Lerp(hips.position, p, k), lying == Lie.None ? BackTurn(bone.Length, hips.rotation, r, k) : Quaternion.Slerp(hips.rotation, r, k));
            backOn = lying == Lie.None;
            LifePose();
            return true;
        }
    }
}
