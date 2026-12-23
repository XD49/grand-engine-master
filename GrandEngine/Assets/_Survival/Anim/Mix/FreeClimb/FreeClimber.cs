using GE.Survival.Core;
using GE.Survival.Move;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.AnimMix
{
    // CLIMB-1: free climbing with climbing gear. Off by default: without the gear this component does nothing at all.
    // Gear on: the move key held into a face too steep for his hands sticks him to it. The clips' own hips movement carries him over the face (so
    // no hand or foot slides), rays along the surface normal keep him on it, and every limb the clip holds still is held on the real surface.
    // He is on the wall as a climb of MixBody's (camera, stowed rifle, no walking) whose place is given anew every frame; at the crest the
    // shared top-out (MixClimber) takes over, at the ground and over a laid-back crest MixBody's own way out of a climb.
    // Keys: Space lunge up, A / D + Space lunge sideways, S + Space push off, Left Ctrl let go. At an edge from above: the move key toward it + Space takes hold of the face.
    // CLIMB-1b (FreeClimberMore.cs): thin tops, taking hold from the top, the catch in mid-air, early keys, the picture, the rifle on the back, the fall's height.
    [DefaultExecutionOrder(190)] // after the climb driver (its host, 0), before MixBody (200)
    public sealed partial class FreeClimber : MonoBehaviour
    {
        public enum Mode { Off, On, Hop, Corner, Slide, Push, Over }
        public FreeClimbSettings S; public MixClimber Climber; public MoveBody Body; public FollowCamera Cam;
        /// <summary>He carries too much: holding still on a slope does not bring stamina back</summary>
        [System.NonSerialized] public bool NoRest;
        /// <summary>He takes no new hold (one he has, he keeps)</summary>
        [System.NonSerialized] public bool NoTake;
        public bool Gear; // the switch
        MixBody Mix => Climber.Mix; Walker Player => Climber.Player;

        // ---- what the bot and the readout see ----
        public Mode Now { get; private set; } public bool OnWall => Now != Mode.Off; public string Note { get; private set; } = "";
        public Vector3 N { get; private set; } = Vector3.back; public Vector3 P { get; private set; } public Vector3 Hips => P + N * dist; public float FaceDeg => Vector3.Angle(N, Vector3.up);
        public float LimbErrCm { get; private set; } public string LimbErrAt { get; private set; } = ""; public int NoSurface { get; private set; } public float Spent { get; private set; }
        public int Attaches { get; private set; } public int LetGos { get; private set; } public int Lunges { get; private set; } public int Corners { get; private set; } public string LastExit { get; private set; } = ""; public float HopT => hopT; public float Fade => fade;
        public bool TestLunge, TestLetGo, TestDown;

        // ---- clips ----
        const int Up = 0, Down = 1, Left = 2, Right = 3, HopC = 4; const float FaceUp = 0.36f, FaceDown = 0.45f, FaceBraced = 0.46f; // the wall's plane in each clip's own frame, m in front of its origin
        FreeClimbSettings.Clip[] clip; readonly float[] face = { FaceUp, FaceDown, FaceBraced, FaceBraced, FaceBraced }, w = new float[5], wTo = new float[5];
        UnityEngine.Playables.PlayableGraph graph; UnityEngine.Animations.AnimationMixerPlayable mixer; UnityEngine.Animations.AnimationPlayableOutput output; UnityEngine.Animations.AnimationClipPlayable[] play;
        FreeClimbSettings.Clip hopL, hopR, hopU; UnityEngine.Animations.AnimationClipPlayable pHopL, pHopR, pHopU;
        float phV, phH, dist = 0.48f, yaw; // phV: up the wall 0..1 (the down clip is the same climb run backwards); phH: to the left 0..1 (to the right backwards)

        // ---- state ----
        float outW, inT, fade, fadeDur, slideV, armed, holdT, groundT; bool needRelease, topping; Vector3 hips0, walk0; Vector3 v0, lastHips; float yaw0, aSoft, pull, need; Vector3 nSoft;
        Vector3 aP, aN, bP, bN, pushV; float gT, gDur, hopT, hopEnd, hopA, hopB; Vector3 hopDir; float hopExtra; bool cornerLeft, cornerOut;
        IWalkRules rules; MixBody.HandSurfaceFn handFn; System.Func<Vector3, float> floorFn; LedgeRules gearLedge; MixSettings.Climb held;
        Transform hips; Transform[] bone; Quaternion[] pose0; readonly Limb[] limb = new Limb[4]; bool bound; Vector3 plainP; Quaternion plainR; bool tilted;
        sealed class Limb { public string Name; public Transform A, B, C, Tip; public bool Hand, Planted, Have, Real; public Vector3 Fix, Was, Pt, Prev, Out, E0, Sh, PtN, N = Vector3.back; public bool First; public float ET = 9f, Wait, Air, Keep; }

        void Start()
        {
            if (S == null) S = Resources.Load<FreeClimbSettings>("FreeClimbSettings");
        }
        bool Bind()
        {
            if (bound) return true; if (!S || Climber == null || !Mix || !Mix.Anim || !Player) return false;
            var A = Mix.Anim; var bl = new System.Collections.Generic.List<Transform>(); for (int i = 0; i < (int)HumanBodyBones.LastBone; i++) { var t = A.GetBoneTransform((HumanBodyBones)i); if (t) bl.Add(t); } bone = bl.ToArray(); pose0 = new Quaternion[bone.Length]; hips = A.GetBoneTransform(HumanBodyBones.Hips);
            Limb L(string n, HumanBodyBones a, HumanBodyBones b, HumanBodyBones c, HumanBodyBones tip, bool hand) => new Limb { Name = n, A = A.GetBoneTransform(a), B = A.GetBoneTransform(b), C = A.GetBoneTransform(c), Tip = A.GetBoneTransform(tip), Hand = hand };
            limb[0] = L("left hand", HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, HumanBodyBones.LeftHand, true); limb[1] = L("right hand", HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, HumanBodyBones.RightHand, true);
            limb[2] = L("left foot", HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, HumanBodyBones.LeftToes, false); limb[3] = L("right foot", HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, HumanBodyBones.RightToes, false);
            clip = new[] { S.Get("climb wall up"), S.Get("climb wall down"), S.Get("fc shimmy a"), S.Get("fc shimmy b"), S.Get("fc hop up") }; hopU = clip[HopC]; hopL = S.Get("fc hop left"); hopR = S.Get("fc hop right");
            foreach (var c in new[] { clip[0], clip[1], clip[2], clip[3], hopU, hopL, hopR }) if (c == null || !c.clip || c.Rows < 2) { Note = "a climb clip is missing"; return false; }
            graph = UnityEngine.Playables.PlayableGraph.Create("FreeClimb"); graph.SetTimeUpdateMode(UnityEngine.Playables.DirectorUpdateMode.GameTime);
            mixer = UnityEngine.Animations.AnimationMixerPlayable.Create(graph, 7); play = new UnityEngine.Animations.AnimationClipPlayable[7];
            var all = new[] { clip[0], clip[1], clip[2], clip[3], hopU, hopL, hopR };
            for (int i = 0; i < 7; i++) { play[i] = UnityEngine.Animations.AnimationClipPlayable.Create(graph, all[i].clip); play[i].SetApplyFootIK(false); UnityEngine.Playables.PlayableExtensions.SetSpeed(play[i], 0); UnityEngine.Playables.PlayableExtensions.ConnectInput(mixer, i, play[i], 0); }
            output = UnityEngine.Animations.AnimationPlayableOutput.Create(graph, "FreeClimb", A); UnityEngine.Experimental.Animations.AnimationPlayableOutputExtensions.SetSortingOrder(output, 1000);
            UnityEngine.Playables.PlayableOutputExtensions.SetSourcePlayable(output, mixer); UnityEngine.Playables.PlayableOutputExtensions.SetWeight(output, 0f); graph.Play(); // it is never stopped: a stopped graph gives one frame of nothing
            Mix.AfterPose += AfterPose; CamBind(); gameObject.AddComponent<FreeClimbUndo>().Of = this;
            held = new MixSettings.Climb { name = "climb wall up", into = Vector3.forward, face = -99f, top = -99f, length = 2f }; bound = true; return true;
        }
        void OnDisable() { BodyWaits(false); PushedOffEnd(); HideHands(false); CamBack(); EdgeBack(); TopOver(); CamFree(); }
        void OnDestroy() { LieDestroy(); if (graph.IsValid()) graph.Destroy(); if (bound && Mix) Mix.AfterPose -= AfterPose; }

        // ---- the surface ----
        LedgeFind.Query Q => Climber.Query();
        float HandsTop => S.fromDeg > 0f ? S.fromDeg : Body && Body.Settings && Body.Settings.climb.handsToDeg > 0f ? Body.Settings.climb.handsToDeg : 50f; // the move rules' own: steeper than this they let him slide
        float WalkTop => S.slope ? SlopeFrom - (Now != Mode.Off ? S.slopeBack : 0f) : HandsTop; // where walking ends and the face begins (once on it, a little less: he does not go back and forth where the ground bends)
        float Laid => S.slope ? WalkTop - 1f : WalkTop - 10f; // over an upright face, ground this steep is still the face (he climbs on over it, he does not stand up on it)
        static float Deg(Vector3 n) => Vector3.Angle(n, Vector3.up);
        static Vector3 UpOn(Vector3 n) { var u = Vector3.ProjectOnPlane(Vector3.up, n); return u.sqrMagnitude < 1e-6f ? Vector3.forward : u.normalized; }
        Vector3 U => FaceDeg > 15f ? UpOn(N) : Vector3.ProjectOnPlane(Quaternion.Euler(0f, yaw, 0f) * Vector3.forward, N).normalized;
        Vector3 R => Vector3.Cross(U, -N).normalized; // to his right as he faces it
        /// <summary>Why this place will not hold him, or null: only the terrain knows its kind and its snow</summary>
        string Refuses(RaycastHit h)
        {
            if (Deg(h.normal) > S.overhangDeg) return "overhang"; if (Deg(h.normal) < WalkTop) return null; if (!Gear && Deg(h.normal) > S.bareTo + 10f) return "too steep for bare hands"; /* a single ray may meet a step: the face as a whole is judged in Follow */ // a top or a floor is no hold: the walker's own rules say who stands there
            if (!LedgeFind.IsTerrain(h.collider) || Player.Ground == null) return null; if (S.slope && Deg(h.normal) <= S.bareTo + 1f) return SlopeRefuses(h.point, h.normal);
            if (S.refuseIce && Player.Ground.Kind(h.point.x, h.point.z) == GroundKind.Ice) return "ice";
            if (Player.Ground is IFirmGround f && f.LooseDepth(h.point.x, h.point.z) > S.looseSnowMax) return "loose snow";
            return null;
        }
        bool Probe(Vector3 p, Vector3 n, out RaycastHit h, float deep = 0.6f) => LedgeFind.Ray(Q, p + n * 0.6f, -n, 0.6f + deep, out h);
        static readonly Vector2[] fan = { new Vector2(0f, 0f), new Vector2(0f, 0.4f), new Vector2(0f, 0.8f), new Vector2(-0.3f, 0.55f), new Vector2(0.3f, 0.55f), new Vector2(-0.2f, -0.35f), new Vector2(0.2f, -0.35f), new Vector2(0f, -0.65f) };
        /// <summary>The plane of the surface round a point: its height along n there and its normal, from a fan of rays where his hands, hips and feet are</summary>
        int Fit(Vector3 p, Vector3 n, out float a, out Vector3 nn, out string refused)
        {
            var u = UpOn(n); if (Deg(n) <= 15f) u = U; var r = Vector3.Cross(u, -n); int cnt = 0; refused = null; bool steep = Deg(n) >= S.topOutFrom;
            float s1 = 0f, su = 0f, sr = 0f, suu = 0.06f, srr = 0.06f, sur = 0f, sh = 0f, shu = 0f, shr = 0f;
            for (int i = 0; i < fan.Length; i++)
            {
                if (!Probe(p + r * fan[i].x + u * fan[i].y, n, out var h)) continue; float dg = Deg(h.normal); if (fan[i].y < 0f ? dg < WalkTop : steep && dg < Laid) continue; // the floor in front, or a flat top behind the edge, is not his face
                if (Vector3.Angle(h.normal, n) > 75f) continue;
                var bad = Refuses(h); if (bad != null && i < 5) refused = bad;
                float x = fan[i].x, y = fan[i].y, hh = Vector3.Dot(h.point - p, n); cnt++; s1++; su += y; sr += x; suu += y * y; srr += x * x; sur += x * y; sh += hh; shu += hh * y; shr += hh * x;
            }
            a = 0f; nn = n; if (cnt < 3) return cnt;
            // least squares: height = a + b u + c r
            float det = s1 * (suu * srr - sur * sur) - su * (su * srr - sur * sr) + sr * (su * sur - suu * sr); if (Mathf.Abs(det) < 1e-6f) return cnt;
            a = (sh * (suu * srr - sur * sur) - su * (shu * srr - sur * shr) + sr * (shu * sur - suu * shr)) / det;
            float b = (s1 * (shu * srr - sur * shr) - sh * (su * srr - sur * sr) + sr * (su * shr - shu * sr)) / det;
            float c = (s1 * (suu * shr - shu * sur) - su * (su * shr - shu * sr) + sh * (su * sur - suu * sr)) / det;
            nn = (n - u * b - r * c).normalized; return cnt;
        }
        /// <summary>Would a man hang here: something under both hands, his middle and a foot, all steep enough, none of it refused</summary>
        bool HoldAt(ref Vector3 p, ref Vector3 n, out string why)
        {
            why = null; var u = UpOn(n); var r = Vector3.Cross(u, -n); float hi = -9f, lo = 9f;
            foreach (var o in new[] { new Vector2(0f, 0f), new Vector2(-0.33f, 0.8f), new Vector2(0.33f, 0.8f), new Vector2(0f, -0.35f) })
            {
                if (!Probe(p + r * o.x + u * o.y, n, out var h, 0.5f)) { why = "nothing to hold"; return false; }
                if (Deg(h.normal) < WalkTop) { why = "nothing to hold"; return false; } why = Refuses(h); if (why != null) return false;
                float d = Vector3.Dot(h.point - p, n); hi = Mathf.Max(hi, d); lo = Mathf.Min(lo, d);
            }
            if (hi - lo > 0.6f) { why = "too uneven"; return false; }
            for (int i = 0; i < 3; i++) { if (Fit(p, n, out float a, out var nn, out why) < 4 || why != null) { why ??= "nothing to hold"; return false; } p += n * a; n = nn; }
            return true;
        }

        // ---- every frame ----
        void Update()
        {
            BodyWaits(false);
            if (!bound && !Able) return; if (!Bind()) return; float dt = Time.deltaTime; // nothing is made before the gear is first put on
            // B17: he was put somewhere by something that is not this climb (a respawn, a lane key, a test): no hold is left on the face he was on
            if (Player.Teleports != tpSeen)
            {
                tpSeen = Player.Teleports;
                // the walker's climb driver places him too, in a climb the free climb handed it (0.5 m at the most seen): that is no move away
                bool far = (Player.transform.position - tpWas).magnitude > MovedAwayM;
                if (far && (Now != Mode.Off || taking)) MovedAway();
            }
            tpWas = Player.transform.position;
            // B18 (Coder 2's real-key pass): W still held after the body's own climb down: he took hold of the wall he had come down. No new hold till the key is let go once
            bool theirs = (Mix.Climbing || Mix.ClimbExiting) && Now == Mode.Off && !taking && !topping;
            if (theirs && !theirsWas) theirsY = Player.transform.position.y;
            if (!theirs && theirsWas && Player.transform.position.y < theirsY - 0.5f && Now == Mode.Off)
            {
                needRelease = true;
                leftAt = Player.transform.position;
                // any direction: the key has to come up
                leftDir = Vector3.zero;
                leftT = 0f;
                DownHolds++;
            }
            theirsWas = theirs;
            if (dt <= 0f) return;
            PushedOffStep(dt);
            EdgeJumpStep(dt);
            overT = Now == Mode.Over ? 0f : overT + dt; NoCrawl(); Stow(dt); TumbleStep(dt); LieStep(dt); WarnStep(dt); if (Now == Mode.Off) { Clear(dt); CamFall(); if (Taking()) return; }
            if (Now == Mode.Off)
            {
                if (fade > 0f) { fade = Mathf.Max(0f, fade - dt / Mathf.Max(0.02f, fadeDur)); UnityEngine.Playables.PlayableOutputExtensions.SetWeight(output, outW * fade); }
                if (lying == Lie.None && !tumbling && !NoTake) TryAttach(dt); return;
            }
            var kb = Keyboard.current; bool keys = Climber.Input && Climber.Input.enabled && kb != null; var m = Vector2.ClampMagnitude(Player.Move, 1f); if (m.magnitude < 0.3f) m = Vector2.zero;
            if (Mathf.Abs(m.x) < 0.25f * Mathf.Abs(m.y)) m.x = 0f; if (Mathf.Abs(m.y) < 0.25f * Mathf.Abs(m.x)) m.y = 0f;
            bool lunge = TestLunge || (keys && kb.spaceKey.wasPressedThisFrame), drop = TestLetGo || (keys && kb.leftCtrlKey.wasPressedThisFrame); TestLunge = TestLetGo = false;
            // a Space a moment too late at the edge was meant as the jump: it is the jump
            if (lunge && edgeTake && inT < EdgeCancelS && Now == Mode.On)
            {
                EdgeJump();
                return;
            }
            // later still it is no push-off from the hold (W is still down, and means down here): he shows that he cannot
            if (lunge && edgeTake && inT < EdgeSpaceS)
            {
                lunge = false;
                noGoWaits = true;
            }
            NoGoStep(dt);
            BackKey(ref m);
            Early(ref m, ref lunge, dt);
            if (inT < 0.12f && Now == Mode.On) { var g = (caught ? v0 : MixClimber.Flat(v0)) * (dt * (1f - inT / 0.12f)); hips0 += g; walk0 += g; } // he comes in with the speed he had
            inT += dt; outW = Mathf.Clamp01(inT / Mathf.Max(0.05f, takeS));
            bool offNow = gearWas && !Gear; gearWas = Gear; if (!Able || (offNow && FaceDeg > S.bareTo + 3f)) { LetGo(Able ? "the gear was taken off: too steep for bare hands" : S.slope ? "the gear was taken off" : "no gear on, and climbing slopes is switched off"); return; }
            if (drop) { if (OnSlope && StandHere("stands up on the slope", S.bareTo + 2f)) return; LetGo("let go (Left Ctrl)"); return; }
            TurnKeys(ref m);
            if (LowDrain(m, dt)) { } else if (Body && Now != Mode.Push) Drain((m != Vector2.zero && Now != Mode.Slide ? S.drainMove : S.drainHold) * dt);
            if (lunge && Now == Mode.On && outW >= 1f) Lunge(m);
            // the director, 12-23: out of stamina he falls, and the fall hurts by its height. No slide, no grace
            if (Now == Mode.On && Body && Body.Exhausted)
            {
                if (!OnSlope && !(S.slope && S.tiredTumbles && FaceDeg <= DownMostDeg))
                {
                    LetGo("out of stamina: he falls");
                    FallOutBegin();
                    return;
                }
                if (S.tiredTumbles)
                {
                    Tumble();
                    return;
                }
                m = Vector2.zero;
                Note = "out of breath: he rests on the slope";
            }
            switch (Now)
            {
                case Mode.On: Climb(m, dt); break;
                case Mode.Hop: Hopping(dt); break;
                case Mode.Corner: Cornering(dt); break;
                case Mode.Over: Crossing(dt); break;
                case Mode.Slide: Sliding(dt); break;
                case Mode.Push: Pushing(dt); if (Now == Mode.Off) return; break;
            }
            if (Now == Mode.Off) return;
            CamSoft();
            Weights(dt); Place(); View(dt);
        }
        void Drain(float x)
        {
            float feel = Player.Env.Fed ? Mathf.Lerp(1f, S.coldMul, Mathf.InverseLerp(S.coldFromC, S.coldFullC, Player.Env.FeltC + Player.Env.ChillC)) : 1f, /* the wind's share of what he feels is taken out: it has its own multiplier */ wind = Player.Env.Fed ? Mathf.Lerp(1f, S.windMul, Mathf.InverseLerp(5f, 15f, Player.Env.WindMs)) : 1f;
            float was = Body.Stamina; Body.Stamina = Mathf.Max(0f, was - x * feel * wind); Body.StaminaSpent += was - Body.Stamina; Spent += was - Body.Stamina; if (Body.Stamina <= 0f) Body.Exhausted = true;
        }

        // ---- taking hold ----
        Vector3 Held() { var m = Vector2.ClampMagnitude(Player.Move, 1f); if (m.magnitude < 0.3f) return Vector3.zero; return MixClimber.Flat(Quaternion.Euler(0f, Player.Yaw, 0f) * new Vector3(m.x, 0f, m.y)).normalized; }
        void TryAttach(float dt)
        {
            v0 = Vector3.ClampMagnitude((hips.position - lastHips) / dt, 6f); { float y = Player.transform.position.y; fallV = Mathf.Lerp(fallV, Mathf.Max(0f, (lastY - y) / dt), 0.6f); lastY = y; } lastHips = hips.position; var dir = Held(); groundT = Player.Grounded && !OnSteep() ? 0f : groundT + dt; Released(dir, dt); EdgeStep();
            if (pushedOff)
            {
                holdT = 0f;
                return;
            }
            if (BackAttach(dir)) return;
            if (Catch(dir)) return;
            if (!Able || needRelease || dir == Vector3.zero || Mix.Climbing || Mix.ClimbExiting || MoveAct.Busy || groundT > 0.12f || fade > 0f || (Body && Body.Exhausted)) { holdT = 0f; return; }
            bool brink = false;
            bool held = Look(dir, out var p, out var n, out var why) || Under(ref p, ref n, ref why);
            // heading down a slope that ends within a drop he would take: he walks it
            if (held && Vector3.Dot(MixClimber.Flat(n).normalized, dir) > 0.5f && Drop(Player.transform.position, dir) < DownFrom) held = false;
            if (!held)
            {
                brink = Brink(dir, ref p, ref n);
                if (!brink) { holdT = 0f; if (why != null) Note = "no hold: " + why; return; }
            }
            // his back or his side to it: only Space turns him round to it
            if (held && BackTo(n, dir))
            {
                holdT = 0f;
                Note = "no hold: he does not face it (Space turns him round)";
                return;
            }
            holdT += dt; if (holdT < (brink ? 0.05f : S.attachHoldS)) return;
            holdT = 0f; Attach(p, n);
        }
        /// <summary>The face in front of him, if it would hold him</summary>
        public bool Look(Vector3 dir, out Vector3 p, out Vector3 n, out string why)
        {
            p = n = Vector3.zero; why = null; var feet = Player.transform.position; var q = Q;
            if (!LedgeFind.Ray(q, feet + Vector3.up * 0.5f - dir * 0.1f, dir, S.attachReach + 0.1f, out var lo)) return false;
            float d1 = Deg(lo.normal); if (d1 < WalkTop) return false; if (!Gear && d1 > S.bareTo + 1f) { why = $"too steep for bare hands ({d1:0} deg)"; return false; } if (d1 > S.overhangDeg) { why = $"overhang ({d1:0} deg)"; return false; }
            var into = -MixClimber.Flat(lo.normal).normalized; if (Vector3.Angle(into, dir) > S.attachAngle) { why = "not facing it"; return false; }
            float far = S.attachReach + 0.25f + (S.minFace - 0.5f) / Mathf.Max(0.3f, Mathf.Tan(Mathf.Min(d1, 89f) * Mathf.Deg2Rad));
            bool tall = LedgeFind.Ray(q, feet + Vector3.up * S.minFace - dir * 0.1f, dir, far, out var hi) && Deg(hi.normal) >= WalkTop;
            if (!tall)
            {   // a low face: Space climbs it with bare hands. Where that finds no ledge (a steep foot under a slope he can only crawl) the gear holds him too, if the steep part comes up to his hips
                if (!inAir && SpaceClimbs(feet, dir, into, lo.distance)) { why = "the face is too low (Space climbs it)"; return false; }
                if (!LedgeFind.Ray(q, feet + Vector3.up * 0.95f - dir * 0.1f, dir, far, out hi) || Deg(hi.normal) < WalkTop) { why = "the face is too low"; return false; }
            }
            why = Refuses(lo) ?? Refuses(hi); if (why != null) return false;
            n = lo.normal; float g = feet.y + 1.05f; p = lo.point;
            for (int i = 0; i < 4; i++) { var u = UpOn(n); p += u * ((g - (p + n * 0.48f).y) / Mathf.Max(0.3f, u.y)); if (Fit(p, n, out float a, out var nn, out why) < 3) { why ??= "nothing to hold"; return false; } if (why != null) return false; p += n * a; n = nn; }
            if (!Gear && Deg(n) > S.bareTo + 1f) { why = $"too steep for bare hands ({Deg(n):0} deg)"; return false; } return true;
        }
        public static bool Trace;
        // Play starts without a domain reload: a static lives into the next Play
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Trace = false;
            FeetHold = true;
        }
        void Attach(Vector3 p, Vector3 n)
        {
            PushedOffEnd();
            edgeTake = false;
            noGoWaits = false;
            noGoT = 9f;
            // taken near its top (a catch, a step back onto it from the edge): his hips came to the edge and both hands hung in the air over it. He takes it as far down as his hands need, if the ground is not in the way
            if (!topView && !Probe(p + UpOn(n) * 0.62f, n, out _)) for (int i = 1; i < 12; i++) { var q = p - UpOn(n) * (0.1f * i); var qn = n; if (LedgeFind.Down(Q, q + n * 0.48f, 1.15f, out _, out _, out _)) break; if (!HoldAt(ref q, ref qn, out _)) continue; p = q; n = qn; break; }
            if (Trace) Debug.Log($"   at {p} n {n} full {full} hand {Probe(p + UpOn(n) * 0.62f, n, out _)} feet {Player.transform.position} low {LedgeFind.Down(Q, p - UpOn(n) * 0.1f + n * 0.48f, 1.15f, out _, out _, out _)}");
            P = p; N = nSoft = n; aSoft = 0f; hips0 = shown = hips.position; walk0 = Player.transform.position; TopOver(); yaw0 = Mix.transform.eulerAngles.y; yaw = MixClimber.Heading(-MixClimber.Flat(n)); takeS = S.attachS * (1f + S.slopeTurn * Mathf.Abs(Mathf.DeltaAngle(yaw0, yaw)) / 180f); if (topView || inAir || caughtNow) takeS = topView ? S.topTakeS : S.attachS; if (backTake) takeS = BackTakeS; SteepSlide(false); phV = S.startPhase; /* both hands and feet are down there: at 0 the clip begins with a reach, and his left hand went out 37 cm and back before it first held */ phH = 0f; for (int i = 0; i < 5; i++) w[i] = wTo[i] = i == Left ? 1f : 0f;
            caught = full = flip = false; skid = 0f; NoTopEnd(); bufS = playT = 0f; tapM = Vector2.zero; lastM = Vector2.one * 9f; need = 0f; pull = S.slope && Deg(n) <= S.bareTo + 1f ? S.slopePull : 0f; dist = Dist() - pull; inT = 0f; outW = 0f; fade = 0f; Spent = 0f; LimbErrCm = 0f; LimbErrAt = ""; NoSurface = 0; foreach (var l in limb) { l.Have = l.Planted = false; l.ET = 9f; l.Wait = takeS * 0.7f; l.Air = 0.05f; l.Keep = 0f; l.Fix = Vector3.zero; }
            Freeze(takeS); PushEnd();
            EdgeBack(); rules = Player.Rules is FromHere fh ? fh.Inner : Player.Rules; Player.Rules = null; Climber.Query(); handFn = Mix.HandSurface; floorFn = Mix.ClimbFloor; Mix.HandSurface = null; Mix.ClimbFloor = null;
            Now = Mode.On; Attaches++; if (!topView) viewV = 0f; viewIn = !topView && Cam && Mathf.Abs(Mathf.DeltaAngle(Cam.Yaw, yaw)) > 60f; /* he backed onto it: the camera would stand between him and the face */ Note = $"on the wall: {FaceDeg:0} deg"; LastExit = ""; Place(); CamSoft();
        }

        // ---- moving ----
        void Climb(Vector2 m, float dt)
        {
            if (outW < 1f || OnEdge) { Skid(dt); return; } // he takes hold first: a way out from the middle of it is a pop
            var u = U; var r = R; Note = $"on the wall: {FaceDeg:0} deg"; if (Aside(ref m)) return;
            bool upKey = m.y > 0f; if (upKey && Narrow()) { noTop = true; m = Vector2.zero; Note = "too narrow to hold"; Way = "too narrow for his hands: he shakes his head"; } else if (upKey && AtCrest(ref m)) return;
            if (Now != Mode.On) return; Stuck(ref m, upKey, dt); if (Now != Mode.On) return;
            if (m.y < 0f && AtGround(Mathf.Abs(m.y))) return; if (S.slope && m != Vector2.zero && FaceDeg < WalkTop && StandHere("walks on")) return;
            if (m.x != 0f)
            {
                float sx = Mathf.Sign(m.x); var side = r * sx; string why = null;
                if (LedgeFind.Ray(Q, Hips, side, 0.62f, out var ih) && Deg(ih.normal) >= WalkTop && Vector3.Angle(ih.normal, N) > 40f && Refuses(ih) == null) { var ip = ih.point; var inn = ih.normal; if (HoldAt(ref ip, ref inn, out _)) { Corner(ip, inn, sx < 0f, false); return; } }
                bool ok = true; foreach (var h in new[] { 0.55f, -0.25f }) { if (!Probe(P + side * 0.42f + u * h, N, out var ph) || Deg(ph.normal) < WalkTop) { ok = false; why ??= "no hold that way"; } else { var bad = Refuses(ph); if (bad != null) { ok = false; why = bad; } } }
                if (!ok && why == "no hold that way" && LedgeFind.Ray(Q, P + side * 0.75f - N * 0.38f, -side, 0.9f, out var oh) && Vector3.Angle(oh.normal, N) > 40f && Deg(oh.normal) >= WalkTop && Deg(oh.normal) <= S.overhangDeg)
                {   // round an outside corner, if there is room for him there (not into a gap)
                    var op = oh.point; var on = oh.normal; if (!LedgeFind.Ray(Q, op + on * 0.05f, on, 1.2f, out _) && HoldAt(ref op, ref on, out _)) { Corner(op, on, sx < 0f, true); return; }
                }
                if (!ok && S.slope && OffSide(side)) return; if (!ok) { m.x = 0f; Note = why; }
            }
            if (m == Vector2.zero) return;
            // the clips carry him: how far their hips went this frame, along the face
            float sum = Mathf.Abs(m.x) + Mathf.Abs(m.y); float ax = Mathf.Abs(m.x) / sum, ay = Mathf.Abs(m.y) / sum; for (int i = 0; i < 5; i++) wTo[i] = 0f;
            wTo[m.y > 0f ? Up : Down] = ay; wTo[m.x < 0f ? Left : Right] = ax;
            float len = ay * clip[Up].length + ax * clip[Left].length, rate = (ay * (m.y > 0f ? S.rateUp : S.rateDown) + ax * S.rateSide) * (OnSlope ? S.slopeRate : 1f), d = dt * rate * Mathf.Min(1f, m.magnitude) / len;
            float v0 = phV, h0 = phH; if (ay > 0f) phV += d * Mathf.Sign(m.y);
            if (ax > 0f)
            {
                phH -= d * Mathf.Sign(m.x);
                if (ay > 0f)
                {   // on a slant the two clips are brought in step: the same hand goes in both
                    float want = m.y > 0f ? (m.x < 0f ? phV : 1.5f - phV) : (m.x < 0f ? 0.4f - phV : 0.05f + phV); float e = Mathf.Repeat(want - phH + 0.5f, 1f) - 0.5f; phH += Mathf.Clamp(e, -0.6f * d, 0.6f * d);
                }
            }
            var go = Vector3.zero; go += Moved(Up, v0, phV) * w[Up] + Moved(Down, 1f - v0, 1f - phV) * w[Down] + Moved(Left, h0, phH) * w[Left] + Moved(Right, 1f - h0, 1f - phH) * w[Right];
            phV = Mathf.Repeat(phV, 1f); phH = Mathf.Repeat(phH, 1f);
            // what the way was refused in is not gone (the clips sway from side to side)
            if (m.x == 0f && Mathf.Abs(go.x) > 0f && !Probe(P + r * (Mathf.Sign(go.x) * 0.42f), N, out _)) go.x = 0f;
            Follow(P + r * go.x + u * go.y, dt);
        }
        /// <summary>The hips' way in a clip between two phases (either may be past an end: the cycle's whole step is added)</summary>
        Vector3 Moved(int i, float a, float b) => Track(i, b) - Track(i, a);
        Vector3 Track(int i, float t) { float k = Mathf.Floor(t); var c = clip[i]; var step = c.At(0, 1f) - c.At(0, 0f); step.z = 0f; if (i <= Down) step.x = 0f; else step.y = 0f; return c.At(0, t - k) + step * k; }
        void Follow(Vector3 to, float dt)
        {
            int c = Fit(to, N, out float a, out var nn, out var bad);
            if (c < 3 || bad != null) { Note = bad ?? "nothing to hold"; return; }
            if (Deg(nn) > S.overhangDeg + 2f) { Note = "overhang"; return; } if (!Gear && Deg(nn) > S.bareTo + 1.5f && Deg(nn) > FaceDeg) { Note = $"too steep for bare hands ({Deg(nn):0} deg)"; return; }
            // two steps each (the correction itself comes in smoothly): one step set the body off at once where the ground bends
            aSoft = Mathf.Lerp(aSoft, a, 1f - Mathf.Exp(-dt / Mathf.Max(0.01f, S.distS))); nSoft = Vector3.Slerp(nSoft, nn, 1f - Mathf.Exp(-dt / Mathf.Max(0.01f, S.turnS * 0.5f))).normalized;
            P = to + N * (aSoft * (1f - Mathf.Exp(-dt / Mathf.Max(0.01f, S.distS * 2f)))); N = Vector3.Slerp(N, nSoft, 1f - Mathf.Exp(-dt / Mathf.Max(0.01f, S.turnS))).normalized;
            var f = MixClimber.Flat(-N); if (f.magnitude > 0.35f) yaw = MixClimber.Heading(f);
        }
        float Dist() { float s = 0f, d = 0f; for (int i = 0; i < 5; i++) { if (w[i] <= 0f) continue; s += w[i]; d += w[i] * (face[i] - HipsOf(i).z); } return s > 0f ? d / s : 0.48f; }
        float TimeOf(int i) => i switch { Up => phV, Down => 1f - phV, Left => phH, Right => Mathf.Repeat(1f - phH, 1f), _ => hopT };
        Vector3 HipsOf(int i) => (i == HopC && hop != null ? hop : clip[i]).At(0, TimeOf(i));

        // ---- the crest and the ground ----
        bool AtCrest(ref Vector2 m)
        {
            var u = U; float wt = WalkTop;
            if (LedgeFind.Ray(Q, Hips, u, 0.95f, out var roof) && Deg(roof.normal) > S.overhangDeg) { m.y = 0f; Note = "overhang above"; return false; }
            if (Probe(P + u * 0.95f, N, out var up)) { var bad = Refuses(up); if (bad != null) { m.y = 0f; Note = bad + " above"; return false; } }
            if (FaceDeg >= S.topOutFrom)
            {
                if (Probe(P + u * 1.12f, N, out var h, 0.35f) && Deg(h.normal) >= wt) return false; // more wall
                bool leans = Probe(P + u * 1.0f, N, out var hb, 0.9f) && Deg(hb.normal) >= Laid; // the wall goes on, laid further back
                gearLedge ??= new LedgeRules(); gearLedge.wallFromDeg = wt; gearLedge.boxTo = gearLedge.topTo = gearLedge.hangTo = 0f; gearLedge.maxHeight = 1.5f; gearLedge.reach = 1.3f; gearLedge.minHeight = 0.3f;
                var keep = Climber.S.ledge; gearLedge.minDepth = keep.minDepth; gearLedge.headroom = keep.headroom; gearLedge.handRoom = keep.handRoom; gearLedge.topMaxDeg = keep.topMaxDeg; gearLedge.handSink = keep.handSink;
                Climber.S.ledge = gearLedge; var fwd = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; var feet = Hips + Vector3.up * 0.05f; var l = LedgeFind.Find(Q, feet, fwd);
                if (l.Ok && !Keeps(l.Stand)) { l.Verdict = "too steep to stand on"; if (!leans) leans = Deg(l.TopNormal) >= Laid; }
                if (l.Ok && l.Crest.y - Hips.y <= 1.03f) { TopOut(feet, fwd, keep); return true; }
                Climber.S.ledge = keep; Climber.Query();
                if (!l.Ok && !leans) { if (!Probe(P + u * 0.8f, N, out h, 0.35f) || Deg(h.normal) < wt) { m.y = 0f; Note = "cannot get up here: " + l.Verdict; if (NoTop()) return true; } }
                return false;
            }
            // laid back: he climbs on over the crest until what is under him can be walked or crawled
            // a sharp ridge: no more face for his hands and no ground past it to climb on to
            if (!Probe(P + u * 0.95f, N, out _) && !Probe(P + u * 0.75f, N, out _)) { var fw = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; bool flat = false; for (float d = 0.3f; d < 1.7f && !flat; d += 0.2f) flat = LedgeFind.Down(Q, Hips + fw * d + Vector3.up * 1.2f, 2.6f, out _, out var gn, out _) && Deg(gn) < wt; if (!flat) { m.y = 0f; Note = "cannot get up here: a sharp ridge"; if (NoTop()) return true; } }
            return FaceDeg < (S.slope ? S.bareTo + 2f : wt + 12f) && Walkable(0.25f, 1.1f, out var g) && Keeps(g) && Stand(g, "over the laid-back crest");
        }
        void TopOut(Vector3 feet, Vector3 fwd, LedgeRules keep)
        {
            var over = Climber.Part("climb braced to crouch"); if (over == null) { Climber.S.ledge = keep; return; }
            GiveBack(); var from = From(); Climber.TryUp(feet, fwd); Climber.S.ledge = keep; Climber.Query(); var l = Climber.LastLedge; if (!l.Ok) return;
            // the driver has looked at the ledge and knows it; its first clip (the wall climb) is what he has just done: the shared top-out follows at once
            var at = l.Crest - l.Into * (over.face + Mathf.Clamp(l.WallDist < 9f ? Vector3.Dot(l.Crest - l.WallPoint, l.Into) : 0f, 0f, 0.12f)); at.y = l.Crest.y - over.top; float yw = MixClimber.Heading(l.Into);
            Tp(l.Stand + Vector3.up * 0.02f, yw); Climber.ChainY = l.Crest.y; Mix.transform.position = from; Mix.Climb(over, 1, at, Climber.S.climbUpFrom, Climber.S.climbUpBlendS, Climber.Cut(over), yw);
            Leave(Climber.S.climbUpBlendS, "top-out"); topping = true; EdgeHold(l.Stand);
            // on a leaning face the shared rule finds the top up to 45 cm over a toe and throws the foot onto it: here only a toe that is nearly up is set on the top; below it the feet are kept out of the face by Limbs()
            float wt = WalkTop, low = l.Crest.y - 0.5f; Mix.ClimbFloor = p => LedgeFind.Down(Q, p + Vector3.up * 0.12f, 1f, out var f, out var fn, out _) && Deg(fn) < wt && f.y > low ? f.y : p.y - 2f;
            topFn = Mix.ClimbTopY; Mix.ClimbTopY = p => { float inD = Vector3.Dot(p - l.Crest, l.Into); var x = inD < 0.05f ? p + l.Into * (0.05f - inD) : p; x.y = l.Crest.y + 0.5f; return LedgeFind.Down(Q, x, 1f, out var top, out var tn, out _, true) && Deg(tn) < wt ? top.y : float.NaN; }; // the hands' top is this one, not the last ledge the bare hands looked at
            Climber.Chain.Add($"free climb {FaceDeg:0} deg -> 'braced hang to crouch'");
        }
        bool Walkable(float fwd, float len, out Vector3 g)
        {
            g = Vector3.zero; var f = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; var o = Hips + f * fwd;
            if (!LedgeFind.Down(Q, o, len, out var p, out var n, out _) || Deg(n) >= WalkTop - 1f) return false;
            if (!LedgeFind.Down(Q, o + f * 0.25f, len + 0.3f, out _, out var n2, out _) && fwd > 0f) return false; else if (fwd > 0f && Deg(n2) >= WalkTop) return false; g = p; return true;
        }
        /// <summary>The ground round a place keeps him: nowhere within a step is it steeper than his hands hold (he slid off again)</summary>
        bool Keeps(Vector3 g)
        {
            var f = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; var r = Vector3.Cross(Vector3.up, f); float wt = S.slope ? WalkTop : WalkTop - 5f; // near his hands' limit the move rules let him slide back down it
            foreach (var o in new[] { new Vector2(0f, 0f), new Vector2(0.25f, 0f), new Vector2(-0.25f, 0f), new Vector2(0f, 0.3f), new Vector2(0f, 0.55f) })
                if (!LedgeFind.Down(Q, g + r * o.x + f * o.y + Vector3.up * 0.7f, 1.4f, out _, out var n, out _) || Deg(n) > wt) return false;
            return true;
        }
        bool AtGround(float pull)
        {
            foreach (var back in new[] { -0.05f, -0.25f }) if (Walkable(back, 0.98f, out var g) && Hips.y - g.y > 0.3f) return Stand(g, "down on the ground");
            var foot = P - U * 0.62f; if (Probe(foot, N, out _) || Probe(P - U * 0.35f, N, out _)) return false;
            Note = "the face ends below"; return false;
        }
        bool Stand(Vector3 g, string how)
        {
            float yw = yaw; if (!Clear(ref g, yw)) return false;
            GiveBack(); var from = From(); Tp(g + Vector3.up * 0.02f, yw); Mix.ExitClimb(from, Quaternion.Euler(0f, yaw, 0f), shown, g, yw, S.exitS); Leave(S.exitS, how); LeftStanding = true; stepOff = true; if (how.StartsWith("over")) EdgeHold(g); return true;
        }
        // the body hangs under the walker: where it was drawn (its hips as last seen, without the tilt) is read before the walker is moved
        Vector3 shown; Quaternion wantRot = Quaternion.identity; Vector3 From() => Mix.transform.position + shown - hips.position;
        static readonly Collider[] cols = new Collider[16];
        bool Inside(Vector3 p)
        {
            var cc = Player.Controller; float r = cc.radius; int n = Physics.OverlapCapsuleNonAlloc(p + Vector3.up * (r + 0.12f), p + Vector3.up * (cc.height - r), r, cols, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) if (cols[i] && !LedgeFind.Own(Q, cols[i]) && !LedgeFind.IsTerrain(cols[i])) return true; return false;
        }
        bool Clear(ref Vector3 p, float yw) { var o = MixClimber.Flat(N).normalized; var q = p; for (int i = 0; i < 16; i++) { if (!Inside(q)) { p = q; return true; } q += o * 0.05f; } return false; }

        // ---- on a cliff's top ----
        // the move rules read the slide's slope over 1 m each side: just behind a cliff's edge that reads the cliff, and he slid back off the top he had climbed. They stay paused till he is clear of the edge (or 1.6 m on)
        IWalkRules edgeRules; Vector3 edgeAt;
        void EdgeHold(Vector3 at) { if (!LedgeFind.Down(Q, at + Vector3.up * 0.3f, 1f, out _, out _, out bool land) || !land || !Straddles(at)) return; edgeRules = Player.Rules; edgeAt = at; Player.Rules = null; }
        bool Straddles(Vector3 p) { float q = Body && Body.Settings ? Body.Settings.slope.fallProbe : 1f; float H(float x, float z) => Player.SupportHeight(x, z); return Deg(new Vector3(H(p.x - q, p.z) - H(p.x + q, p.z), 2f * q, H(p.x, p.z - q) - H(p.x, p.z + q))) >= HandsTop - 12f; }
        public bool HoldingEdge => edgeRules != null;
        void EdgeBack() { if (edgeRules != null && Player) Player.Rules = edgeRules; edgeRules = null; }
        void EdgeStep() { if (edgeRules == null || Mix.Climbing || Mix.ClimbExiting) return; var p = Player.transform.position; if (groundT > 0.2f || MixClimber.Flat(p - edgeAt).magnitude > 1.6f || !Straddles(p)) EdgeBack(); }

        // ---- letting go ----
        System.Func<Vector3, float> topFn;
        void TopOver() { if (topping && Mix) { Mix.ClimbFloor = floorFn; Mix.ClimbTopY = topFn; } topping = false; } // the shared floor rule goes back as soon as the top-out's first clip is over: the bare-hands climbs must find it as it was
        bool theirsWas; float theirsY;
        /// <summary>How often a climb down of the body's own held the next hold back till the key came up</summary>
        public int DownHolds;
        int tpSeen;
        Vector3 tpWas;
        const float MovedAwayM = 1.5f;
        /// <summary>How often a hold was ended because he was put somewhere else</summary>
        public int MovedOff { get; private set; }
        // every move of the walker that is the free climb's own goes through here
        void Tp(Vector3 p, float yw)
        {
            // the walker's climb driver ends its climb on a move it did not make itself (ANIM-3), and the free climb hands it climbs it has just placed:
            // B20: the move goes through the driver's own call (MixClimber.OwnMove, Coder 5's 244e7ec5d), which does not count it as a move from outside
            if (Climber) Climber.OwnMove(p, yw);
            else Player.Teleport(p, yw);
            tpSeen = Player.Teleports;
        }
        void MovedAway()
        {
            GiveBack();
            if (Mix.Climbing || Mix.ClimbExiting)
            {
                Mix.EndClimb();
                Mix.Snap(Player.transform.eulerAngles.y);
            }
            taking = false;
            clearT = 9f;
            Debug.Log($"FreeClimber: put somewhere else ({(Player.transform.position - tpWas).magnitude:0.0} m, was {Now}, taking {taking}): the hold is ended");
            Leave(0.02f, "put somewhere else");
            MovedOff++;
        }
        void GiveBack() { if (rules != null) Player.Rules = new FromHere { Inner = rules }; rules = null; Mix.HandSurface = handFn; Mix.ClimbFloor = floorFn; }
        void Freeze(float s) { for (int i = 0; i < bone.Length; i++) pose0[i] = bone[i].localRotation; poseT = 0f; poseDur = Mathf.Max(0.02f, s); }
        void Leave(float s, string how) { Now = Mode.Off; backTake = false; backKey = Vector2.zero; SteepSlide(true); viewIn = topView = false; /* the turn of the view ends with the hold: left on, the next fall in front of a face had the camera stopped by it */ fadeDur = Mathf.Max(0.02f, s); fade = 1f - Time.deltaTime / fadeDur; UnityEngine.Playables.PlayableOutputExtensions.SetWeight(output, outW * fade); // in step with MixBody's own blend, which starts this frame
            needRelease = true;
            leftAt = Player.transform.position; leftDir = Held(); leftT = 0f; NoTopEnd(); LastExit = how; Note = how;
            LeftStanding = how == "top-out"; }
        public void LetGo(string how)
        {
            if (Now == Mode.Off) return; var h = shown; float yw = yaw; var p = h - Vector3.up * Climber.S.idleHips.y; Clear(ref p, yw);
            if (LedgeFind.Down(Q, h, 1.2f, out var g, out var gn, out _) && Deg(gn) < Mathf.Max(WalkTop, HandsTop)) p.y = Mathf.Max(p.y, g.y + 0.02f);
            if (how == "pushed off" || tumbleNow) ClearOfSlope(ref p, h);
            var rot = Mix.transform.rotation;
            // on a face that leans back he goes into the low slide pose, hips half a metre lower than the fall's: that takes longer
            float blend = how == "pushed off" ? S.pushAirS : FaceDeg < 75f ? S.dropS * 1.5f : S.dropS;
            GiveBack();
            Tp(p, yw);
            Mix.ReleaseClimb(h, yw, blend, rot);
            LetGos++;
            DropBegin(h, how);
            clearT = 0f;
            Leave(blend, how);
        }
        // let go of a leaning face he comes down along it and lands with his head in it: he is carried off it while he falls and lands, till there is room for the landing's bow
        float clearT = 9f; void Clear(float dt)
        {
            Carry(dt);
            if (clearT > 1.2f) return; clearT += dt; if (!Player.Grounded) clearT = Mathf.Min(clearT, 0.5f); /* CLIMB-1e: all the way down, not only the first 0.9 s */ if (clearT > 0.9f) return; var f = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; if (Mix.Climbing) { clearT = 9f; return; }
            if (LedgeFind.Ray(Q, Player.transform.position + Vector3.up * 1.0f, f, 0.95f, out var h) && Deg(h.normal) >= WalkTop) Player.Controller.Move(-f * (Mathf.Min(Mathf.Max(1.8f, fallV * 0.55f), (0.95f - h.distance) * 8f) * dt) + (Player.Grounded ? Vector3.down * 0.05f : Vector3.zero)); // on the ground pressed down too: a purely sideways move tells the walker he is in the air
        }
        void Sliding(float dt)
        {
            slideV = Mathf.MoveTowards(slideV, S.slideSpeed, S.slideSpeed / Mathf.Max(0.05f, S.slideInS) * dt);
            if (AtGround(1f)) return; var to = P - U * slideV * dt; if (!Probe(P - U * 0.3f, N, out _)) { LetGo("slid off the face"); return; }
            var was = P; Follow(to, dt); Note = "out of stamina: he slides"; if ((P - was).sqrMagnitude < 1e-8f) LetGo("slid off the face");
        }

        // ---- lunges ----
        FreeClimbSettings.Clip hop; int hopIn;
        void Lunge(Vector2 m)
        {
            if (m.y < -0.3f && Mathf.Abs(m.x) < 0.5f) { Drain(S.lungeCost); PushStart(); Lunges++; Note = "pushed off"; return; }
            bool side = Mathf.Abs(m.x) > 0.3f && Mathf.Abs(m.x) >= Mathf.Abs(m.y); var c = !side ? hopU : m.x < 0f ? hopL : hopR; var dir = !side ? U : R * Mathf.Sign(m.x);
            float own = !side ? c.At(0, 1f).y - c.At(0, 0f).y : Mathf.Abs(c.At(0, 1f).x - c.At(0, 0f).x), found = -1f; Vector3 lp = P, ln = N; string why = "nothing to hold";
            bool Land(float d) { var p = P + dir * d; var n = N; if (!HoldAt(ref p, ref n, out why)) return false; lp = p; ln = n; found = d; return true; }
            if (side) { for (float d = own; d <= S.lungeSideMax + 0.01f; d += 0.06f) if (Land(d)) break; if (found < 0f) for (float d = own - 0.1f; d >= 0.5f; d -= 0.1f) if (Land(d)) break; }
            else for (float d = S.lungeUp; d >= 0.35f; d -= 0.08f) if (Land(d)) break;
            if (found > 0f && Physics.SphereCast(Hips, 0.22f, dir, out var hit, found, ~0, QueryTriggerInteraction.Ignore) && !LedgeFind.Own(Q, hit.collider) && Vector3.Angle(hit.normal, N) > 50f) { found = -1f; why = "something in the way"; }
            if (found < 0f) { Note = "no lunge: " + why; NoGo(); return; }
            Drain(S.lungeCost); Lunges++; hop = c; hopIn = !side ? 4 : m.x < 0f ? 5 : 6; hopT = c == hopU ? S.hopUpFrom : 0f; crT = 0f; hopEnd = c == hopU ? 0.86f : 0.88f; hopA = c == hopU ? 0.27f : c == hopL ? 0.27f : 0.2f; hopB = c == hopU ? 0.5f : c == hopL ? 0.5f : 0.42f;
            aP = P; aN = N; bP = lp; bN = ln; Now = Mode.Hop; Note = $"lunge {(side ? m.x < 0f ? "left" : "right" : "up")} {found:0.00} m";
        }
        void Hopping(float dt)
        {
            Crouch(dt); if (crT >= S.crouchS) hopT = Mathf.Min(hopEnd, hopT + dt * S.lungeRate / hop.length); for (int i = 0; i < 5; i++) wTo[i] = i == HopC ? 1f : 0f;
            // the clip's own hips on the start's face, and what the landing is further on (or nearer) added while no hand or foot holds
            var u = UpOn(aN); var r = Vector3.Cross(u, -aN); var o = hop.At(0, hopT) - hop.At(0, 0f); var end = hop.At(0, hopEnd) - hop.At(0, 0f); float k = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(hopA, hopB, hopT));
            P = aP + r * o.x + u * o.y + (bP - (aP + r * end.x + u * end.y)) * k; N = Vector3.Slerp(aN, bN, k).normalized; var f = MixClimber.Flat(-N); if (f.magnitude > 0.35f) yaw = MixClimber.Heading(f);
            if (hopT >= hopEnd) { Now = Mode.On; nSoft = N; aSoft = 0f; phH = 0f; phV = 0f; for (int i = 0; i < 5; i++) wTo[i] = i == Left ? 1f : 0f; }
        }

        // ---- corners ----
        void Corner(Vector3 p, Vector3 n, bool left, bool outside)
        {
            aP = P; aN = N; bP = p + n * 0f; bN = n; gT = 0f; cornerLeft = left; cornerOut = outside; gDur = Mathf.Max(0.5f, ((bP + bN * 0.48f) - Hips).magnitude / 0.8f); Now = Mode.Corner; Corners++; Note = outside ? "round the corner" : "onto the next face";
        }
        void Cornering(float dt)
        {
            gT += dt / gDur; float k = Mathf.SmoothStep(0f, 1f, gT); for (int i = 0; i < 5; i++) wTo[i] = i == (cornerLeft ? Left : Right) ? 1f : 0f; phH = Mathf.Repeat(phH + (cornerLeft ? 1f : -1f) * dt * S.rateSide / clip[Left].length, 1f);
            N = Vector3.Slerp(aN, bN, k).normalized; var c = Vector3.Lerp(aP + aN * dist, bP + bN * dist, k) + (cornerOut ? N * (0.22f * Mathf.Sin(k * Mathf.PI)) : Vector3.zero); P = c - N * dist; var f = MixClimber.Flat(-N); if (f.magnitude > 0.35f) yaw = MixClimber.Heading(f);
            if (gT >= 1f) { P = bP; N = nSoft = bN; aSoft = 0f; Now = Mode.On; }
        }

        // ---- the pose ----
        void Weights(float dt)
        {
            float s = 0f; for (int i = 0; i < 5; i++) { w[i] = Mathf.MoveTowards(w[i], wTo[i], dt / Mathf.Max(0.02f, i == HopC && wTo[i] > 0f ? 0.1f : S.blendS)); s += w[i]; }
            if (s < 1e-4f) { w[Left] = s = 1f; } for (int i = 0; i < 5; i++) w[i] /= s; pull = Mathf.MoveTowards(pull, Mathf.Clamp(pull + (need > 0f ? need : -0.02f), OnSlope ? S.slopePull : 0f, 0.12f + (OnSlope ? S.slopePull * 0.5f : 0f)), (need > 0f && inT < NearFor ? (edgeTake ? EdgeNearMs : S.nearMs) : 0.15f) * dt); need = 0f; dist = Dist() - pull; // a hand that cannot reach its hold brings him nearer to the face
        }
        Vector3 HipsLocal() { var h = Vector3.zero; for (int i = 0; i < 5; i++) if (w[i] > 0f) h += w[i] * HipsOf(i); return h; }
        void Place()
        {
            for (int i = 0; i < 4; i++) { UnityEngine.Playables.PlayableExtensions.SetInputWeight(mixer, i, w[i]); Set(i, TimeOf(i) * clip[i].length); }
            for (int i = 4; i < 7; i++) { bool on = w[HopC] > 0f && hop != null && i == hopIn; UnityEngine.Playables.PlayableExtensions.SetInputWeight(mixer, i, on ? w[HopC] : 0f); if (on) Set(i, hopT * hop.length); }
            void Set(int i, float t) { var p = play[i]; UnityEngine.Playables.PlayableExtensions.SetTime(p, Mathf.Min(t, (float)p.GetAnimationClip().length - 1e-3f)); UnityEngine.Playables.PlayableExtensions.SetTime(p, Mathf.Min(t, (float)p.GetAnimationClip().length - 1e-3f)); }
            UnityEngine.Playables.PlayableOutputExtensions.SetWeight(output, full ? 1f : BodyW);
            float e = Ease; var rot = Quaternion.Euler(0f, Mathf.LerpAngle(yaw0, yaw, TurnEase), 0f); var c = Want(); var loc = Vector3.Lerp(Climber.S.idleHips, HipsLocal(), BodyW);
            var at = c - rot * loc; wantRot = rot; Mix.transform.SetPositionAndRotation(at, rot);
            // the climb state under this layer comes in over the same time as the layer (it was cut in: a pop of 30 cm); once the layer covers it, it is only held
            if (inT <= 0f) Mix.Climb(held, 1000, at, 0f, takeS, 0f, rot.eulerAngles.y); else if (outW >= 1f) Mix.Climb(held, 1000, at, 0f, 1e6f, 0f, rot.eulerAngles.y);
            Tp(Vector3.Lerp(walk0, c - Vector3.up * Climber.S.idleHips.y, e), yaw); Mix.transform.SetPositionAndRotation(at, rot); // the body hangs under the walker: moved with him
        }
        float Ease => Mathf.SmoothStep(0f, 1f, BodyW); Vector3 Want() => (edgeTake ? OverEdge() : Vector3.Lerp(hips0, Hips, Ease)) + Crouched() + NoGoBy() + Lifted() + (full ? MixClimber.Flat(N).normalized * (0.08f * Mathf.Sin(Mathf.PI * Ease)) : Vector3.zero); // from the top he comes round the edge, not through it
        Quaternion Tilt() { var u = U; return Quaternion.LookRotation(-N, u) * Quaternion.Inverse(Quaternion.Euler(0f, yaw, 0f)); }
        Quaternion lastTilt = Quaternion.identity; float limbW, footW, poseT = 1f, poseDur;
        internal void Undo() { if (!tilted || !Mix) return; Mix.transform.SetPositionAndRotation(plainP, plainR); tilted = false; }

        // the camera comes in softly (on a slope the body is far from the walker: 13% of that at once was a jolt): only for this frame's camera step, given back in AfterPose
        void CamSoft() { float cs = Mathf.Max(0.5f, takeS + 0.3f); if (inT < cs && camS < 0f) { camS = Climber.S.climbCamS; Climber.S.climbCamS = Mathf.Lerp(1.2f, camS, Mathf.SmoothStep(0f, 1f, inT / cs)); } }
        // the fall after a let-go: the picture keeps up with him (at 0.12 s behind he is 35 cm under it by the time he lands, and his hips leave it)
        float downT; void CamFall() { if (clearT > 1.2f || camS >= 0f || Mix.Climbing) return; camS = Climber.S.climbCamS; camB = Climber.S.climbCamBackS; downT = Player.Grounded && clearT > 0.1f ? downT + Time.deltaTime : 0f; float k = Mathf.SmoothStep(0f, 1f, clearT / 0.25f) * (downT > 0f ? 0f : 1f); /* feet down: soft again, so the stop is eased */ Climber.S.climbCamS = Mathf.Lerp(camS, Mathf.Min(camS, 0.075f), k); Climber.S.climbCamBackS = Mathf.Lerp(camB, Mathf.Min(camB, 0.10f), k); }
        float camS = -1f, camB = -1f; void CamBack() { if (Climber != null && Climber.S) { if (camS >= 0f) Climber.S.climbCamS = camS; if (camB >= 0f) Climber.S.climbCamBackS = camB; } camS = camB = -1f; }
        void AfterPose() { CamBack(); StowBack(); /* B18: the hold's own pose runs under the fall's clips too (it was skipped while he lay, and came back for a frame at the end of the get-up) */ Pose(); FeetIn(Mathf.Max(1e-4f, Time.deltaTime)); bool lies = LiePose(); if (!lies) { WarnPose(); Head(); } LieIn(Mathf.Max(1e-4f, Time.deltaTime)); RifleOnBack(); LegsOut(Mathf.Max(1e-4f, Time.deltaTime)); Seen(); Seams(Mathf.Max(1e-4f, Time.deltaTime)); }
        // the last word on every limb, on the wall and 1.5 s after it: it follows the pose exactly as long as that asks for no more than this change of step (and this step) against the body in one frame.
        // A foot set on ground half a metre higher as a way out ends, a pin that comes on at once, the first frame of taking hold: those are caught up with in 2 to 4 frames
        const float SeamStep = 0.16f, SeamChange = 0.09f; float seamT; bool seamHave; readonly Vector3[] sO = new Vector3[4], sV = new Vector3[4];
        void Seams(float dt)
        {
            seamT = Now != Mode.Off ? 0f : seamT + dt; /* B22: down on the ground the fall's clips turn his whole body 10 to 16 degrees a frame: a toe held to 16 cm a frame threw his knee 75 cm (the knee whip of the roll). There it only watches */ bool only = seamT > 1.5f || lieK > 0f; if (only && !Able) { seamHave = false; return; } // off the wall it only watches, so the first frame of taking hold is known too
            float f = Mathf.Clamp(dt * 60f, 0.5f, 3f);
            for (int i = 0; i < 4; i++)
            {
                var l = limb[i]; var q = l.Tip.position - hips.position; if (!seamHave) { sO[i] = q; sV[i] = Vector3.zero; continue; } if (only) { sV[i] = (q - sO[i]) / f; sO[i] = q; continue; }
                var v = Vector3.ClampMagnitude(sV[i] * f + Vector3.ClampMagnitude(q - sO[i] - sV[i] * f, SeamChange * f), SeamStep * f); sV[i] = v / f; sO[i] += v; var e = sO[i] - q; if (e.sqrMagnitude < 1e-6f) continue;
                var keep = l.C.rotation; MixBody.TwoBone(l.A, l.B, l.C, l.C.position + e); l.C.rotation = keep; sO[i] = l.Tip.position - hips.position; // as far as the limb reaches
            }
            seamHave = true;
        }
        void Pose()
        {
            float dt = Mathf.Max(1e-4f, Time.deltaTime); if (topping && !(Now == Mode.Off && Mix.Climbing && Mix.ClimbNow != null && Mix.ClimbNow.name == "climb braced to crouch")) TopOver(); footW = topping ? 1f : Mathf.MoveTowards(footW, 0f, dt / 0.2f); if (Now == Mode.Off && sprT >= 9f && fade <= 0f && footW <= 0f && limbW <= 0f && poseT >= poseDur && !taking && !dropping) return; var T = Mix.transform; plainP = T.position; plainR = T.rotation; tilted = true;
            // taking hold: every joint goes from how it was last drawn (the aim's bend and the hands on the rifle end in one frame under this) to the clip's pose
            if (poseT < poseDur) { float k = Mathf.SmoothStep(0f, 1f, poseT / poseDur); poseT += dt; for (int i = 0; i < bone.Length; i++) bone[i].localRotation = Quaternion.Slerp(pose0[i], bone[i].localRotation, k); }
            if (Now != Mode.Off) { lastTilt = full ? Quaternion.Slerp(Lean(), Tilt(), Ease) : Quaternion.Slerp(Quaternion.identity, Tilt(), Ease); if (pitch != 0f) lastTilt = Quaternion.AngleAxis(pitch, Vector3.Cross(U, N)) * lastTilt; T.rotation = lastTilt * wantRot; T.position += Want() - hips.position; if (full && (upBy > 0f || nodA > 0f || eW[1] > 0f)) { var lift = LiftBy(); T.position += lift; } shown = hips.position; limbW = Ease; Bow(); }
            else { if (taking) EdgeRead(); var h = DropSoft(StepOff(hips.position, dt), dt); T.rotation = (taking ? Lean() : Quaternion.Slerp(Quaternion.identity, lastTilt, Mathf.SmoothStep(0f, 1f, fade))) * T.rotation; T.position += h - hips.position + (taking ? OutOf() : Vector3.zero); if (taking) { var lift = LiftBy(); T.position += lift; } /* LiftBy turns him too: its place is read after it */ shown = h; limbW = Mathf.MoveTowards(limbW, 0f, dt / 0.15f); if (limbW <= 0f && footW <= 0f && sprT >= 9f) { EdgeHands(); return; } }
            for (int i = 0; i < 4; i++) Limbs(limb[i], dt); EdgeHands();
        }
        // just after taking hold he may be too far out for both arms, s
        const float NearFor = 1.2f;
        // a limb the clip holds still is held on the real surface; one that moves goes with the clip, kept out of the surface. Every change is eased from where the limb is
        void Limbs(Limb l, float dt)
        {
            float limbW = l.Hand ? this.limbW : Mathf.Max(this.limbW, footW); if (Now == Mode.Off && sprT < 9f) { PushLimb(l, l.Tip.position, dt); return; } if (limbW <= 0f) return;
            var m = l.Tip.position; float off = l.Hand ? S.wristOff : S.toeOff; float deep = l.Hand && (l.Air > S.handAirS * 0.5f || l.Keep > 0f) ? 0.7f : S.reachMax; bool real = Probe(m, N, out var h, deep) && Vector3.Dot(h.point - m, N) < S.reachMax + 0.2f; var on = real ? h.point + h.normal * off : m;
            if (!real && l.Hand && Now == Mode.On && (!full || inT < 2f || l.Air > 0.1f || l.Keep > 0f)) for (float s = 0.08f; s < 0.95f && !real; s += 0.08f) if (Probe(m - U * s, N, out var hs, S.reachMax) && Vector3.Dot(hs.point - m, N) < S.reachMax + 0.2f) { real = true; h = hs; on = h.point + h.normal * off; } // just under the edge his next hold would be above it
            // at the side of a face (a gap, a corner) his hold is nearer to the middle of him
            if (!real && l.Hand && Now == Mode.On && (l.Air > 0.1f || l.Keep > 0f)) { var to = Vector3.ProjectOnPlane(l.A.position - m, N); float len = to.magnitude; for (float s = 0.08f; s < Mathf.Min(0.7f, len) && !real; s += 0.08f) if (Probe(m + to / len * s, N, out var hs, deep) && Vector3.Dot(hs.point - m, N) < S.reachMax + 0.2f) { real = true; h = hs; on = h.point + h.normal * off; } }
            if (!l.Have) { l.Prev = m; l.Out = m; l.Have = true; l.Planted = false; l.N = N; } float v = (m - l.Prev).magnitude / dt; var mv = (m - l.Prev) / dt; l.Prev = m; l.Wait -= dt; if (l.Hand && Now == Mode.Over && OverHand(l, m, mv, dt)) return; if (PushLimb(l, m, dt)) return; if (Crouching) v = 0f; bool drag = Now == Mode.Slide;
            bool want = Now != Mode.Off && Now != Mode.Push && Now != Mode.Over && !drag && real && l.Wait <= 0f && v < (l.Planted ? S.plantSpeed * 1.4f : S.plantSpeed);
            // CLIMB-1e: a hand that has been off the rock for longer than a reach takes holds on where it is, till the clip's hand is still again or his arm is too short
            if (l.Hand) { bool held = l.Planted && l.ET > 0.05f; l.Air = held || Now != Mode.On ? 0f : l.Air + dt; if (real && (l.Air > S.handAirS || l.Keep > 0f && v < 0.1f)) l.Keep = 0.4f; l.Keep = Now == Mode.On ? l.Keep - dt : 0f; if (l.Keep > 0f && real) want = true; }
            if (l.Planted && l.Keep <= 0f && (l.Pt - m).magnitude > S.plantReach + (on - m).magnitude) { want = false; l.Wait = S.plantS; }
            var fix = real && Vector3.Dot(m - on, h.normal) < 0f ? on - m : Vector3.zero; l.Fix = fix == l.Fix ? fix : Vector3.Lerp(l.Fix, fix, 1f - Mathf.Exp(-dt / 0.05f)); // kept out of the surface, eased: over an edge the nearest way out turns from the face to the top
            Vector3 F() => l.Planted ? l.Pt : drag && real ? on : m + l.Fix;
            float arm = ((l.B.position - l.A.position).magnitude + (l.C.position - l.B.position).magnitude) * 0.985f; var heel = l.C.position - m;
            // a hand in the air whose arm is too short for the rock in front of it: he comes nearer
            if (l.Hand && real && Now == Mode.On && inT < NearFor && !l.Planted && l.Air > 0.05f)
            {
                float shortBy = (on + heel - l.A.position).magnitude - arm;
                if (shortBy > 0f) need = Mathf.Max(need, shortBy);
            }
            if (want && !l.Planted)
            {   // a hold he cannot reach is no hold: it is looked for nearer to the shoulder (or hip)
                var at = on; for (int i = 0; i < 4; i++) { var d = on + heel - l.A.position; float far = d.magnitude - arm; if (far <= 0.005f) break; at -= Vector3.ProjectOnPlane(d, N).normalized * Mathf.Min(0.12f, far * 1.6f); if (!Probe(at, N, out var hr, S.reachMax)) break; h = hr; on = hr.point + hr.normal * off; }
            }
            else if (l.Planted && (l.Pt + heel - l.A.position).magnitude > arm + 0.05f) { want = false; l.Wait = S.plantS; if (l.Keep > 0f) { l.Keep = 0f; l.Air = -0.2f; } }
            if (Now == Mode.Off) want = l.Planted && !topping; drag &= real;
            var way = (want == l.Planted && drag == l.Real) ? F() - m : Vector3.zero; // the place asked for may itself jump (an edge, a ray that misses): that is eased too
            if (want != l.Planted || drag != l.Real || (!want && (way - l.Was).magnitude > 0.05f)) { l.Planted = want; l.Real = drag; if (want) l.Pt = on; l.E0 = l.Out - F(); l.ET = 0f; }
            l.Was = F() - m; l.ET += dt; float k = 1f - Mathf.SmoothStep(0f, 1f, l.ET / Mathf.Max(0.02f, S.plantS * 2f)); var o = F() + l.E0 * k; l.Out = o; l.N = Vector3.Slerp(l.N, real ? h.normal : N, 1f - Mathf.Exp(-dt / 0.08f)).normalized;
            var goal = Vector3.Lerp(m, o, limbW); float gw = Feel(l, ref goal);
            if ((goal - m).sqrMagnitude > 1e-8f) { var keep = l.C.rotation; MixBody.TwoBone(l.A, l.B, l.C, l.C.position + goal - m); l.C.rotation = keep; }
            float turn = (1f - gw) * limbW * (l.Planted || drag ? 1f - k : 0f); if (turn > 0f) { var tip = l.C.position; l.C.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(N, Vector3.RotateTowards(N, l.N, 45f * Mathf.Deg2Rad, 0f)), turn) * l.C.rotation; l.C.position = tip; }
            if (Now == Mode.On && l.Planted && k < 0.02f && limbW > 0.99f && gw <= 0f)
            {   // how far the held limb really is from the real surface
                float err = Probe(l.Tip.position, N, out var hh, 0.8f) ? Mathf.Abs(Vector3.Dot(l.Tip.position - hh.point, hh.normal) - off) * 100f : 99f; if (err > 9f && !l.Hand) { l.Planted = false; l.E0 = l.Out - (m + l.Fix); l.ET = 0f; l.Wait = S.plantS; } else if (err > LimbErrCm) { LimbErrCm = err; LimbErrAt = $"{l.Name}, face {FaceDeg:0} deg"; }
                if (l.Hand && err < 90f) need = Mathf.Max(need, err * 0.01f - 0.04f);
            }
            if (Now == Mode.On && !real && limbW > 0.99f && v < S.plantSpeed) NoSurface++;
        }
        public string Dbg => string.Join(" ", System.Array.ConvertAll(limb, l => l == null ? "-" : l.Planted ? "1" : "0")) + $" w {w[0]:0.0}/{w[1]:0.0}/{w[2]:0.0}/{w[3]:0.0}/{w[4]:0.0} ph {phV:0.00}/{phH:0.00} dist {dist:0.00}";

        // ---- the view ----
        void View(float dt)
        {
            if (!Cam || S.viewDegS <= 0f) return; if (topView) { TopTurn(dt); return; } if (OnSlope) { viewIn = false; viewV = 0f; return; } /* on a slope the keys follow the view, not the view the slope */ float d = Mathf.DeltaAngle(Cam.Yaw, yaw); if (viewIn) { if (Mathf.Abs(d) < 2f) viewIn = false; else { viewV = Mathf.MoveTowards(viewV, Mathf.Clamp(Mathf.Abs(d) * 4f, 8f, S.turnDegS), S.turnAcc * dt); Cam.Yaw += Mathf.Sign(d) * Mathf.Min(Mathf.Abs(d), viewV * dt); return; } } viewV = 0f; if (Mathf.Abs(d) <= S.viewOffDeg) return;
            Cam.Yaw += Mathf.Sign(d) * Mathf.Min(Mathf.Abs(d) - S.viewOffDeg, S.viewDegS * dt);
        }
    }

    /// <summary>The tilt onto the face is laid over the finished pose; it is taken off again before anything reads the body the next frame</summary>
    [DefaultExecutionOrder(-60)] sealed class FreeClimbUndo : MonoBehaviour { public FreeClimber Of; void Update() { if (Of) { Of.Undo(); Of.FromTop(); Of.KeepSpace(); } } }
}
