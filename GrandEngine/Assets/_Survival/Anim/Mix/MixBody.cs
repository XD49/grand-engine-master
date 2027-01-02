using GE.Survival.Core;
using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.AnimMix
{
    // ANIM-1: drives the Mixamo rifle set on the new mannequin from the walker's REAL velocity (never from the keys). It sits on
    // the body (the Animator's object), a child of the Walker. The clips play in place; the walker moves the body.
    //   stride: the gait (walk..run..sprint) is the blend whose feet cover the real speed at playback 1; the playback rate takes
    //           up what is left (MixSettings.Natural, from each clip's measured speed and length).
    //   facing: the walker turns itself to its velocity; this body faces the AIM (camera yaw) instead, so the 8-way blend strafes.
    //           Standing, the feet stay and the spine twists, till the aim is turnAtDeg round: then a turn step.
    //   aim:    spine, chest and upper chest pitch with the camera; the rifle rides the right hand; the left hand is put on the
    //           fore-end by a two-bone IK.
    // States are cross-faded from here (the controller holds the states and blend trees, no transition web).
    [DefaultExecutionOrder(200)]
    public sealed partial class MixBody : MonoBehaviour
    {
        public MixSettings Settings; public Walker Walker; public FollowCamera Cam; public Animator Anim;
        public float WalkSpeed; // the game's walk speed, m/s (the host gives it): the crouch speed is a share of it
        public bool Aiming, Crouched, FaceAim = true, RifleOn = true, TurnSteps = true;
        public bool Dead { get; private set; }
        public int DeathKind { get; private set; }
        public Transform Rifle { get; private set; }

        // read (bench readout, gates)
        public float Speed { get; private set; } public float HandsClipSpeed { get; private set; }
        public float Gait { get; private set; }
        /// <summary>WALK-UNARMED-1: how far he walks and stands in the plain set, 0 to 1 (1 = the rifle is on his back)</summary>
        public float PlainW { get; private set; } float plainT, plainHold, emptyW = 1f;
        /// <summary>anim.plain_walk: with no rifle in his hands he goes in the plain set. Off: the rifle set always, as before</summary>
        public static bool PlainWalkOn;
        /// <summary>Set by this body's owner each frame: something is in his hand (the axe, a stick, wood). Then his arms hang by code, so it is carried as before; empty hands swing as the plain clips swing them</summary>
        public bool HandHolds;
        public float Rate { get; private set; } = 1f;
        public float Natural { get; private set; }
        public float DirDeg { get; private set; }
        public float BodyYaw { get; private set; }
        public float Twist { get; private set; }
        public float AimW { get; private set; }
        public float Lift { get; private set; }
        public string State { get; private set; } = "";
        public int Turns { get; private set; }
        public bool Falling => falling;
        public bool Rolling => rolling; public string RollClip { get; private set; } = ""; public float RollRate { get; private set; } = 1f; public float RollLength { get; private set; }
        public float TwistRaw => twistC;                  // the whole angle between the hips and the aim, deg, never wrapped through the back
        public float GunLag { get; private set; }         // deg the body's front (hips + capped twist) is behind the aim
        public float PitchApplied { get; private set; }   // deg of camera pitch put into the spine this frame
        public float AimLayerW { get; private set; }
        public float PalmUpDeg { get; private set; }      // angle between the left palm's normal and the rifle's up, deg (0 = flat under it)
        public float LeftHandError { get; private set; } // m between the left wrist and its place on the rifle, after the IK
        public System.Func<float, float, float> Ground;  // the ground's height (the host's height map); boxes with colliders (steps) are found by a ray
        public System.Func<bool> KneeReach; // KNEES-1: his feet reach under the loose snow: the hips follow in kneeHipS
        public bool LockedL => lockL.Planted; public bool LockedR => lockR.Planted;
        public int LockFrames { get; private set; } public int LockedFrames { get; private set; } public int Releases { get; private set; } public int PullReleases { get; private set; }
        public float HipDrop { get; private set; }
        public float RifleYawOff => Rifle && Cam ? Mathf.DeltaAngle(Cam.Yaw, Mathf.Atan2(Rifle.forward.x, Rifle.forward.z) * Mathf.Rad2Deg) : 0f;
        public bool RifleDropped => dropT >= 0f;
        public void ResetLockCount() { LockFrames = LockedFrames = Releases = PullReleases = RelLift = RelFast = RelSwing = 0; ReleaseJumpSum = ReleaseJumpMax = 0f; }
        /// <summary>ANIM-1k: how far the held toe was from the clip's toe each time a foot was let go (the catch-up the foot then makes), summed and the biggest, m.</summary>
        public int RelLift { get; private set; } public int RelFast { get; private set; } public int RelSwing { get; private set; }
        public float ReleaseJumpSum { get; private set; } public float ReleaseJumpMax { get; private set; }
        // the lowest toe over its own ground, m (the gate: feet on the steps)
        public float ToeOverGround() { float m = 9f; foreach (var t in new[] { toeL, toeR }) if (t) m = Mathf.Min(m, t.position.y - GroundAt(t.position.x, t.position.z, t.position.y + 0.5f)); return m; }
        public GE.Survival.Anim.FootSlideMeter Meter; public System.Func<float, float, float> MeterGround; // sampled after the pose is final
        public void Snap(float yaw) { lockL.MinToe = lockR.MinToe = 1f; lockL.Planted = lockR.Planted = false; lockL.HavePrev = lockR.HavePrev = false; lockL.W = lockR.W = 0f; BodyYaw = yaw; twistC = 0f; turnT = -1f; haveY = false; dir = new Vector2(0f, 1f); transform.rotation = Quaternion.Euler(0f, yaw, 0f); }

        static readonly int pDirX = Animator.StringToHash("DirX"), pDirY = Animator.StringToHash("DirY"), pGait = Animator.StringToHash("Gait"), pRate = Animator.StringToHash("Rate"), pAim = Animator.StringToHash("Aim"), pPlain = Animator.StringToHash("Plain"), pGripL = Animator.StringToHash("GripL"), pGripR = Animator.StringToHash("GripR");
        Transform spine, chest, upper, handR, handL, armL, foreL, hips, upL, loL, ftL, toeL, upR, loR, ftR, toeR;
        readonly Transform[] thL = new Transform[3], thR = new Transform[3]; Transform tipIndexL, tipThumbL;
        struct FootLock { public int Sw; public bool Planted, HavePrev, Pulled; public Vector3 Toe, Prev, Off; public float W, Speed, MinToe; }
        FootLock lockL, lockR; float hip, feetW;
        float dropT = -1f; Vector3 dropPos, dropVel; Quaternion dropRot, dropTo;
        static readonly RaycastHit[] hits = new RaycastHit[8];
        Vector2 dir = new Vector2(0f, 1f); float gaitNow, smoothY, lastWy; bool haveY, wasBusy;
        string aimState = "";
        float turnT = -1f, turnDur, turnFrom, settleT, twistC; int turnSign; bool restartTurn;
        Transform foldTL, distTL; Vector3 knuckleL, fingerL, palmL, foldL, thumbRootL; bool haveHandL, haveFoldL;
        // ---- ANIM-1e: the climb ----
        Transform armR, foreR; Vector3 knuckleR, fingerR, palmR; bool haveHandR;
        MixSettings.Climb climb; Vector3 climbAt; Quaternion climbRot; float climbW, climbT0; int climbLoops; Vector3[] gunPts; Transform[] gunBoxes;
        (Transform a, Transform b, float r, float from, float to, string name)[] caps;
        public bool Climbing => climb != null; public bool ClimbDone { get; private set; } public float ClimbTime => climb != null ? Time.time - climbT0 : 0f;
        public float ClimbInSurface { get; private set; } public float ClimbInBody { get; private set; } public string ClimbBodyPart { get; private set; } = ""; public float ClimbHandLift { get; private set; } public float ClimbFlatW { get; private set; }
        public string RightHandNote = ""; public bool HaveHandR => haveHandR;
        public bool AimLocked => climb != null || study != null;
        public void Climb(MixSettings.Climb c, int loops)
        {
            climb = c; climbLoops = Mathf.Max(1, loops); climbAt = Walker.transform.position; climbRot = Quaternion.Euler(0f, transform.eulerAngles.y, 0f); climbT0 = Time.time; ClimbDone = false; climbCut = 0f; inDur = 0f; exiting = false; spinDeg = 0f; pinL = pinR = default; ClimbClipS = 0f;
            Study("C:" + c.name);
        }
        /// <summary>ANIM-3: how fast the clips of the climb now play (1 = as made). Set before Climb; back to 1 when the climb ends.</summary>
        public float ClimbRate = 1f;
        /// <summary>ANIM-3: the hang by the hands: the clip slows to a stop at this second of it and stands there till this is NaN again (then it comes back to its speed over 0.2 s)</summary>
        public float ClimbHoldAt = float.NaN; public bool ClimbHeld { get; private set; } float holdV = 1f;
        void HoldTick()
        {
            if (climb == null) { ClimbHoldAt = float.NaN; ClimbHeld = false; holdV = 1f; return; }
            float left = float.IsNaN(ClimbHoldAt) ? 9f : ClimbHoldAt - ClimbClipS; bool on = ClimbClipS > 0f && !ClimbJoining; ClimbHeld = on && left <= 0.01f;
            float v = !on ? 1f : left > 5f ? Mathf.MoveTowards(holdV, 1f, Time.deltaTime / 0.2f) : Mathf.Clamp(left / 0.1f, ClimbHeld ? 0f : 0.05f, 1f);
            if (v == 1f && holdV == 1f) return; holdV = v; Anim.speed = Mathf.Max(0.1f, ClimbRate) * v; climbT0 += Time.deltaTime * (1f - v); // the climb's own clock stands with it
        }
        public void EndClimb() { Anim.speed = 1f; ClimbRate = 1f; ClimbHoldAt = float.NaN; ClimbHeld = false; holdV = 1f; endOff = Vector3.zero; relT = 1f; relDur = 0f; camRel = Vector3.zero; camRide = false; pinL = pinR = default; spinDeg = 0f; climb = null; exiting = false; EndStudy(); ClimbDone = false; ClimbInSurface = ClimbInBody = ClimbHandLift = 0f; transform.localPosition = Vector3.zero; }
        // ANIM-1i: the way out of a climb. A climb can begin part-way into its clip, from another clip (the wall climb's top-out); it ends cutS before the
        // clip's end; ExitClimb blends to the rifle idle while the body is carried from where the clip held it to where the clip's pose ends.
        bool exiting, exitFloor; float exitT, exitDur, exitYaw, climbCut, inT, inDur; Vector3 exitFrom, exitTo, inFrom, exitHips; Quaternion exitRotFrom, exitRotTo;
        public bool ClimbExiting => exiting; public MixSettings.Climb ClimbNow => climb; public float ClimbClipS { get; private set; }
        public void Climb(MixSettings.Climb c, int loops, Vector3 at, float startS, float fade, float cutS, float yaw = float.NaN, bool fromHere = false)
        {
            bool first = climb == null; if (first) pinL = pinR = default; Anim.speed = c.name == "climb crouch to stand rifle" ? 1f : Mathf.Max(0.1f, ClimbRate); /* the stand-up's lifted step runs on the clock: faster, a knee went 69 cm in a frame */ /* ANIM-3: a low climb plays faster */
            brakeV = Vector3.zero; ClimbLegsJoin = noSpin = false; inFrom = !first || fromHere ? transform.position : at; shiftTot = shiftNow = Vector3.zero; inT = 0f; inDur = Mathf.Max(0.01f, fade / Anim.speed); /* ANIM-3: the animator's blend runs on its own speed: the body's way in keeps step with it (a clip whose root is 3.5 m from his feet left a hand 22 cm off in one frame) */ spinDeg = 0f;
            climb = c; climbLoops = Mathf.Max(1, loops); climbAt = at; climbRot = Quaternion.Euler(0f, float.IsNaN(yaw) ? transform.eulerAngles.y : yaw, 0f); climbT0 = Time.time; ClimbDone = false; climbCut = cutS; exiting = false; ClimbClipS = 0f; // 2c2: it held the end time of the climb before till the next Update (the view turn read it in between: the camera swung round and back)
            inRotFrom = first && !fromHere ? climbRot : Quaternion.Euler(0f, transform.eulerAngles.y, 0f); // ANIM-2 fromHere: a climb begun on real ground blends from where he stands to where the clip wants him
            // the next clip stands turned: the body turns under the blend, which would swing the hips on an arc; they are held on the straight line to where the next clip has them
            joinLine = !first && hips && Mathf.Abs(Mathf.DeltaAngle(inRotFrom.eulerAngles.y, climbRot.eulerAngles.y)) > 3f; if (joinLine) { joinH0 = hips.position; joinH1 = at + climbRot * c.h0; }
            study = "C:" + c.name; turnT = toT = -1f; State = study; Anim.CrossFadeInFixedTime(study, fade, 0, startS);
        }
        public void ExitClimb(Vector3 from, Quaternion fromRot, Vector3 hipsAt, Vector3 to, float yaw, float blend)
        {
            // from, hipsAt: where the clip held the body and its hips (given: the walker may already have been moved and turned to the end)
            exitFrom = from; exitRotFrom = fromRot; exitTo = to; exitRotTo = Quaternion.Euler(0f, yaw, 0f); exitYaw = yaw; exitT = 0f; exitDur = Mathf.Max(0.02f, blend); exitHips = hipsAt; exitHip0 = HipYaw() + Mathf.DeltaAngle(transform.eulerAngles.y, fromRot.eulerAngles.y); exitTurn = Mathf.Abs(Mathf.DeltaAngle(fromRot.eulerAngles.y, yaw)) > 90f;
            exiting = true; climb = null; ClimbDone = false; ClimbInSurface = ClimbInBody = ClimbHandLift = 0f; Anim.speed = 1f; ClimbRate = 1f; ClimbHoldAt = float.NaN; ClimbHeld = false; holdV = 1f;
            State = Crouched ? "CrouchIdle" : "Idle"; Anim.CrossFadeInFixedTime(State, exitDur, 0);
        }
        float toT = -1f, toS, toFrom, toBy; /// <summary>ANIM-3: he turns, or is turned, to a wall (TurnTo) and not to the aim</summary>
        public bool TurningTo => toT >= 0f;
        /// <summary>ANIM-3: turn the body to this yaw over s seconds (eased, with the turn step's clip) and keep it there till a climb begins or FaceFree is called. The camera is not touched</summary>
        public void TurnTo(float yaw, float s) { toFrom = BodyYaw; toBy = Mathf.DeltaAngle(BodyYaw, yaw); toS = Mathf.Max(0.02f, s); toT = 0f; turnSign = toBy < 0f ? -1 : 1; turnDur = toS; turnFrom = BodyYaw; turnT = 0f; settleT = 0f; Turns++; restartTurn = true; }
        /// <summary>... and back to the aim, eased</summary>
        public void FaceFree() { if (toT < 0f) return; toT = -1f; turnT = -1f; BackEase(); }
        static float Even(float u) { const float a = 0.22f; float v = 1f / (1f - a); return u < a ? v * u * u / (2f * a) : u > 1f - a ? 1f - v * (1f - u) * (1f - u) / (2f * a) : v * (u - a * 0.5f); } // speeds up, an even turn, slows down: half a turn in 0.4 s stays under 10 deg a frame
        void BackEase() { backT = 0f; backDur = Mathf.Max(0.02f, Settings.ledge.turnBackS); }
        /// <summary>ANIM-3: right after a Climb fromHere: his hips stand nearly as the clip will have them (hipsYaw, in the world, at hipsAt), only its root is turned the other way. The blend would spin him all the way round: his hips are held to the straight way from the one to the other, and his hips go out first and then down</summary>
        public void ClimbNoSpin(Vector3 hipsAt, float hipsYaw)
        {
            if (!hips) return; hipY0 = HipYaw(); hipY1 = hipsYaw; noSpin = joinLine = true; joinH0 = hips.position; joinH1 = hipsAt;
        }
        bool exitTurn; float exitHip0; /* ANIM-6: a clip that ends with its root turned half round: the root turns back under the blend, and the blended pose may go the other way round: his hips are held to the short way */
        bool noSpin; float hipY0, hipY1; public float HipsYaw => HipYaw(); float HipYaw() { var r = Anim.GetBoneTransform(HumanBodyBones.RightUpperLeg).position - Anim.GetBoneTransform(HumanBodyBones.LeftUpperLeg).position; return Mathf.Atan2(-r.z, r.x) * Mathf.Rad2Deg; }
        // ANIM-1j: the ways out as chains of clips. A clip can follow another turned (yaw); the body can turn in the air about its hips (the drop);
        // a foot is pinned where it stands through a change of clip, or carried to its new place in one lifted step.
        Quaternion inRotFrom = Quaternion.identity; float spinDeg, spinA, spinB, holdCam; bool spinHave, joinLine, faceHold; Vector3 spinPivot, joinH0, joinH1;
        /// <summary>ANIM-3: he came onto this climb at this speed (falling): his body goes on with it a little and is braked over this long, s, while the climb blends in. Set right after Climb</summary>
        public void ClimbBrake(Vector3 v, float s) { ClimbLegsJoin = true; brakeV = v; brakeS = Mathf.Max(0.01f, s); } Vector3 brakeV; float brakeS = 0.01f;
        public bool ClimbJoining => climb != null && inDur > 0f && inT < inDur; public float ClimbYaw => climbRot.eulerAngles.y;
        // ANIM-2: the clip's origin is carried by this much between two times of the climb (s since this clip began). A ledge between two clips' heights: he starts with his feet on the ground and ends with his hands on the real edge
        Vector3 shiftTot, shiftNow; float shiftA, shiftB; bool shiftClip; /// <summary>clipTime: fromS and toS are seconds of the clip (it may play faster), not seconds since it began</summary>
        public void ClimbShift(Vector3 total, float fromS, float toS, bool clipTime = false) { shiftTot = total; shiftNow = Vector3.zero; shiftA = fromS; shiftB = Mathf.Max(fromS + 0.01f, toS); shiftClip = clipTime; }
        /// <summary>ANIM-2 (world): the real place for a hand the clip wants on the surface. kind 0 = palm on the top, 1 = fingers over the edge, 2 = palm on the face. False = nothing real there: the hand is not planted.</summary>
        public delegate bool HandSurfaceFn(Vector3 model, int kind, bool right, out Vector3 real); public HandSurfaceFn HandSurface; public System.Func<Vector3, float> ClimbTopY; float warpL, warpR, warpVL, warpVR; public float HandWarp(bool right) => right ? warpR : warpL; public int HandMiss { get; private set; }
        /// <summary>ANIM-2 (world): the surface under a toe in a climb, m; a toe under it is lifted onto it</summary>
        public System.Func<Vector3, float> ClimbFloor;
        // ANIM-3: the hang clips' legs were made for a ledge with nothing under it: on a wall a knee went 19-25 cm into the face. A knee, an ankle or a toe behind the real face is put back in front of it
        // (the thigh, then the shin, then the foot: each turned about its own joint, what it loses into the wall made up downward). A pinned foot is left to its pin.
        public System.Func<Vector3, Vector3, float> FaceDepth; // the world: how far this point is behind a face, looking this way, m (0 = in front of it or over its top)
        static Vector3 OutOf(Vector3 v, Vector3 into, float d) { float len = v.magnitude, z = Mathf.Clamp(Vector3.Dot(v, into) - d, -len, len); var across = v - into * Vector3.Dot(v, into) + Vector3.down * (0.1f * Mathf.Clamp01(d / 0.1f)) /* comes with the push: a 1 cm push turned a raised shin 14 cm */; return into * z + across.normalized * Mathf.Sqrt(Mathf.Max(0f, len * len - z * z)); }
        readonly float[] legD = new float[6];
        void LegOut(Pin k, Transform up, Transform lo, Transform ft, Transform toe, Vector3 into, int at)
        {
            if (!up || !lo || !ft || !toe) return; float w = 1f - Mathf.SmoothStep(0f, 1f, k.W), step = 2f * Time.deltaTime; // a pin taking the foot: the push goes as the pin comes; no push comes faster than 2 m/s or goes faster than 1 (18 cm in a frame as a pin took hold)
            float D(int i, Vector3 p, float r) { float want = legFade || (legKnee && i > 0) ? 0f : FaceDepth(p + into * r, into); legD[at + i] = Mathf.MoveTowards(legD[at + i], want, want < legD[at + i] ? step * 0.5f : step); return legD[at + i] * w; }
            float d = D(0, lo.position, 0.07f); if (d > 0.002f) { var v = lo.position - up.position; up.rotation = Quaternion.FromToRotation(v, OutOf(v, into, d)) * up.rotation; }
            d = D(1, ft.position, 0.05f); if (d > 0.002f) { var v = ft.position - lo.position; var r = ft.rotation; lo.rotation = Quaternion.FromToRotation(v, OutOf(v, into, d)) * lo.rotation; ft.rotation = r; }
            d = climb != null && climb.name == "climb braced to crouch" ? 0f /* on the way over the top the foot is not turned (a toe 16.7 cm in a frame) */ : D(2, toe.position, 0.03f); if (d > 0.002f) { var v = toe.position - ft.position; ft.rotation = Quaternion.FromToRotation(v, OutOf(v, into, d)) * ft.rotation; }
        }
        /// <summary>ANIM-3: in the air close to a face he may take: his knees are kept out of it, looking this way (set each frame; zero = no face)</summary>
        public Vector3 AirFace;
        bool legFade, legKnee; Vector3 legInto; /// <summary>ANIM-3: this climb began in the air close to the face: his legs are kept out of it while it blends in too</summary>
        public bool ClimbLegsJoin;
        void LegsOut() { legFade = legKnee = false; var air = climb == null && !exiting ? AirFace : Vector3.zero; AirFace = Vector3.zero; bool hang = climb != null && (climb.name.Contains("freehang") || climb.name.Contains("braced")), join = climb != null && ClimbLegsJoin && (ClimbJoining || ClimbTime < 0.6f);
            if (FaceDepth != null && Settings.climbLegsOut && !hang && (join || air != Vector3.zero)) { legKnee = true; legInto = air != Vector3.zero ? air : Vector3.ProjectOnPlane(climbRot * climb.into, Vector3.up).normalized; LegOut(pinL, upL, loL, ftL, toeL, legInto, 0); LegOut(pinR, upR, loR, ftR, toeR, legInto, 3); return; }
            if (climb == null || FaceDepth == null || !Settings.climbLegsOut || !(climb.name.Contains("freehang") || climb.name.Contains("braced")) /* the hangs only: on the mantle and the wall climb the push threw a toe or a knee 18-22 cm in a frame */) { float most = 0f; for (int i = 0; i < 6; i++) most = Mathf.Max(most, legD[i]); if (most > 0.002f && legInto != Vector3.zero) { legFade = true; LegOut(pinL, upL, loL, ftL, toeL, legInto, 0); LegOut(pinR, upR, loR, ftR, toeR, legInto, 3); } /* the push goes, it is not dropped: at the end of a hang a toe went 36 cm in a frame */ return; } var into = climbRot * climb.into; into.y = 0f; if (into.sqrMagnitude < 0.01f) return; into.Normalize(); legInto = into; LegOut(pinL, upL, loL, ftL, toeL, into, 0); LegOut(pinR, upR, loR, ftR, toeR, into, 3); }
        /// <summary>ANIM-2: 0..1 how far he is into the hands-on-the-ground state (the host tells it; the pose's clips are not in the set yet: the slot only puts the rifle away)</summary>
        public float HandsW;
        // ANIM-2: the hands state's own layer (all fours): its weight follows HandsW (the slope's share), the loop follows the walker's speed, the body is tilted to the slope
        int layerHands = -1; float handsLayerW, handsDir = 1f, handsTiltDeg; static readonly int pHandsDir = Animator.StringToHash("HandsDir"), pHandsRate = Animator.StringToHash("HandsRate");
        public float HandsLayerW => layerHands >= 0 ? handsLayerW : 0f; public bool HandsLayer => layerHands >= 0; public float HandsTiltDeg => handsTiltDeg; public bool RifleStowed => stowW > 0.5f;
        // ANIM-2d: the state, the tilt and the limbs are in MixBodyHands.cs
        // ANIM-2: the feet on the real surface in a climb. A foot the clip has down (on the clip's own ground or its block's top) stands on what is really under it, each foot its own height;
        // the hips come down for the foot that has to reach lowest. A foot in the air is only kept out of the surface. A pinned or stepping foot is left to its pin.
        float floorHip, floorVel, hmL, hmR, floorWorst; public float FloorHip => floorHip; public string FloorHipAt = "";
        float ModelFloor(Vector3 toe) { var l = ToClimb(toe); bool top = climb.top < 50f && (climb.face < -50f || Vector3.Dot(l, climb.into) - climb.face > 0f); return climbAt.y + shiftNow.y + (top ? climb.top : 0f); }
        float FloorAsk(Pin k, Transform toe, float hm, Transform up, Transform lo, Transform ft)
        {
            if (!toe) return 0f;
            if (k.On || k.W > 0f) return 0f; // a held foot: the hold is the pin's work (it keeps a foot on the ground while the clip is already up the wall: the hips must not follow it down)
            if (hm < -0.1f) return 0f; // a toe under the clip's own floor is not a foot the clip has down (against the face, inside the block's line)
            if (toe.position.y - ClimbFloor(toe.position) > 1.2f) return 0f; // nothing under the foot within reach (it is on the wall)
            float f = ClimbFloor(toe.position), w = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.05f, 0.22f, hm)), d = (f + Mathf.Max(hm, 0.02f) - toe.position.y) * w;
            float under = f + 0.02f - (toe.position.y + d); if (under > 0f && under < 0.5f) d += under;
            return Mathf.Abs(d) > 0.7f ? 0f : d;
        }
        void FloorHips()
        {
            float dt = Time.deltaTime; var s = Settings;
            if (climb == null || ClimbFloor == null || !toeL || !toeR || !hips) { floorHip = Mathf.MoveTowards(floorHip, 0f, dt * 1.5f); floorWorst = 0f; if (hips && floorHip != 0f) hips.position += Vector3.up * floorHip; /* 2c: what is left of it fades in the way out (it went whole in one frame: 23 cm where the hips had risen 30) */ return; }
            hmL = toeL.position.y - ModelFloor(toeL.position); hmR = toeR.position.y - ModelFloor(toeR.position);
            float want = Mathf.Clamp(Mathf.Min(0f, Mathf.Min(FloorAsk(pinL, toeL, hmL, upL, loL, ftL), FloorAsk(pinR, toeR, hmR, upR, loR, ftR))), -0.35f, 0f);
            if (want >= 0f && s.climbHipsUp)
            {   // 2c: a foot pinned on ground higher than the clip's own floor (a top tilted up toward the back): the hips rise for it, or the folded leg has no room and the knee is thrown (37 cm in one frame)
                float Up(Pin k) => k.On && k.W > 0.5f ? k.To.y - ModelFloor(k.To) : 0f; want = Mathf.Clamp(Mathf.Max(Up(pinL), Up(pinR)) - 0.08f, 0f, 0.3f);
            }
            if (want < floorWorst - 0.01f) { floorWorst = want; float aL = FloorAsk(pinL, toeL, hmL, upL, loL, ftL), aR = FloorAsk(pinR, toeR, hmR, upR, loR, ftR); FloorHipAt = $"{ClimbClipS:0.00} s of '{climb.name}': left toe {hmL * 100f:0} cm over the clip's floor, {(toeL.position.y - ClimbFloor(toeL.position)) * 100f:0} cm over the real one, asks {aL * 100f:0}; right {hmR * 100f:0} / {(toeR.position.y - ClimbFloor(toeR.position)) * 100f:0}, asks {aR * 100f:0}"; }
            floorHip = Mathf.SmoothDamp(floorHip, want, ref floorVel, 0.12f, 1.2f, dt); hips.position += Vector3.up * floorHip; // ANIM-2b: eased in and out (it went at a flat 1.2 m/s from the first frame)
        }
        // 2c: each foot's lift to the real floor is eased (it came and went whole in one frame when the toe crossed the clip's own floor line or a pin took hold: a knee 28 to 66 cm in a frame)
        float askL, askR, askVL, askVR;
        void FloorFoot(Pin k, Transform up, Transform lo, Transform ft, Transform toe, float hm, bool left)
        {
            if (!up || !lo || !ft || !toe) return; float ask = left ? askL : askR, vel = left ? askVL : askVR, d;
            if (k.On || k.W > 0f) { if (k.W >= 1f) ask = vel = 0f; d = ask * (1f - Mathf.SmoothStep(0f, 1f, k.W)); } /* a pin takes the foot over: the lift goes as the pin comes (both at once threw the toe 31 cm) */
            else { ask = Mathf.SmoothDamp(ask, FloorAsk(k, toe, hm - floorHip, up, lo, ft), ref vel, 0.07f, 3f, Time.deltaTime); d = ask; }
            if (left) { askL = ask; askVL = vel; } else { askR = ask; askVR = vel; }
            if (Mathf.Abs(d) < 0.003f) return; LegTo(up, lo, ft, ft.position + Vector3.up * d);
        }
        /// <summary>ANIM-2 (gates): is this hand planted in full, and where</summary>
        public bool HandPlanted(bool right, out Vector3 to) { var k = right ? plantR : plantL; to = k.To; return k.W >= 0.99f; }
        public void ClimbSpin(float deg, float fromS, float toS) { spinHave = false; spinDeg = deg; spinA = fromS; spinB = Mathf.Max(fromS + 0.01f, toS); }
        struct Pin { public bool On, Step, Rel, Off0; public float W, T, Dur, Lift; public Vector3 From, To, Shown; }
        Pin pinL, pinR; float hopArmW; float airTop;
        public bool PinnedL => pinL.On && !pinL.Step; public bool PinnedR => pinR.On && !pinR.Step; public bool SteppingL => pinL.On && pinL.Step && pinL.T < pinL.Dur; public bool SteppingR => pinR.On && pinR.Step && pinR.T < pinR.Dur;
        public void PinFoot(bool left, Vector3 toe, Vector3? now = null /* where the toe is shown, when the walker has just been moved (read off the bone it was wrong by that move: cut on a top tilted 30 deg, the toe held up on the real top fell 16 cm in the frame) */) { var t = left ? toeL : toeR; var k = new Pin { On = true, To = toe, From = toe, W = (now.HasValue ? (now.Value - toe).magnitude < 0.04f : t && (t.position - toe).magnitude < 0.04f) ? 1f : (left ? pinL.W : pinR.W) }; if (t && k.W < 1f && climb != null && climb.name == "climb low b" && Settings.climbPinToMs > 0f) k.Dur = (t.position - toe).magnitude / Settings.climbPinToMs; /* ANIM-3: how long this pin takes to hold, by how far the toe has to go */ if (left) pinL = k; else pinR = k; } // at the toe already: held in full at once
        /// <summary>ANIM-3: a pinned foot is let go (it eases back to the clip over climbPinOutS)</summary>
        public void FreeFoot(bool left) { if (left) pinL.On = false; else pinR.On = false; }
        static float Smoother(float x) { x = Mathf.Clamp01(x); return x * x * x * (x * (x * 6f - 15f) + 10f); }
        // ANIM-1p: a foot still in the air from the step before starts the new step where it is, not where that step was going (a cut just after a change of clip threw the toe 46 to 59 cm in one frame)
        public void StepFoot(bool left, Vector3 toe, float dur, float lift, Vector3? from = null) // from: where the toe is now, when the walker has just been moved (ANIM-1m: read off the bone it was wrong by that move, and the leg was thrown up for the blend)
        {
            var t = left ? toeL : toeR; var was = left ? pinL : pinR; var k = new Pin { On = true, Step = true, To = toe, From = was.On && was.W > 0.5f && !(was.Step && was.T < was.Dur) ? was.To : from ?? (t ? t.position : toe), Dur = Mathf.Max(0.05f, dur), Lift = lift, W = 1f }; k.Dur = Mathf.Max(k.Dur, 0.3f + Mathf.Abs(k.To.y - k.From.y) * 0.6f + new Vector2(k.To.x - k.From.x, k.To.z - k.From.z).magnitude * 0.9f); // a long way up takes longer than the blend // it begins where the toe is: held in full at once
            if (left) pinL = k; else pinR = k;
        }
        void Pins()
        {
            if (climb == null && !exiting) { if (!(pinL.Step && pinL.T < pinL.Dur) || Walker.Speed > 0.3f) pinL.On = false; if (!(pinR.Step && pinR.T < pinR.Dur) || Walker.Speed > 0.3f) pinR.On = false; } // the way out is over: the pins let go (ANIM-1m: a step still in the air lands first, unless he is already walking)
            PinApply(ref pinL, upL, loL, ftL, toeL); PinApply(ref pinR, upR, loR, ftR, toeR);
        }
        void PinApply(ref Pin k, Transform up, Transform lo, Transform ft, Transform toe)
        {
            if ((!k.On && k.W <= 0f) || !up || !lo || !ft || !toe) return; var s = Settings; float dt = Time.deltaTime;
            float inS = s.climbPinInS; if (k.On && !k.Step && climb != null && climb.name == "climb low b" && s.climbPinToMs > 0f) inS = Mathf.Max(inS, k.Dur); /* ANIM-3: a mantle pin a long way from the clip's toe takes hold slower (a top 0.71 m up, the side of a stair: the toe went up 62 cm in 0.08 s, 17.8 cm in a frame) */
            k.W = Mathf.MoveTowards(k.W, k.On ? 1f : 0f, dt / Mathf.Max(0.01f, k.On ? inS : s.climbPinOutS));
            var goal = k.To;
            if (k.Step)
            {   // up in place, across at height, down in place: it never drags over the surface
                k.T += dt; float u = Mathf.Clamp01(k.T / k.Dur), top = Mathf.Max(k.From.y, k.To.y) + k.Lift;
                // ANIM-1m: the three parts overlap and each eases in and out (they were end to end, and a foot from well under the top was thrown up in a few frames: the knee whipped)
                float rise = Mathf.SmoothStep(0f, 1f, u / 0.4f), across = Smoother((u - 0.2f) / 0.6f), down = Mathf.SmoothStep(0f, 1f, (u - 0.65f) / 0.35f);
                goal = Vector3.Lerp(k.From, k.To, across); goal.y = down > 0f ? Mathf.Lerp(top, k.To.y, down) : Mathf.Lerp(k.From.y, top, rise);
            }
            // 2f: a pin let go while he walks off: the toe goes from where it was shown to where the walk has it at a top speed (it was a share of the way: the rifle idle's left foot is 0.7 m ahead of him, the first step back has it 0.4 m behind, and that share went 20 cm in one frame)
            if (!k.On && k.Rel && s.climbPinOutMs > 0f)
            {
                if (!k.Off0) { k.Off0 = true; k.Shown -= toe.position; } // from here: how far the shown toe is from the walk's (it rides the walk's toe and closes in on it; a place in the world would trail behind him)
                k.Shown = Vector3.MoveTowards(k.Shown, Vector3.zero, s.climbPinOutMs * dt); if (k.Shown.sqrMagnitude < 1e-6f) { k.W = 0f; k.Rel = k.Off0 = false; return; }
                k.W = Mathf.Max(k.W, 0.01f); LegTo(up, lo, ft, ft.position + k.Shown); return;
            }
            LegTo(up, lo, ft, ft.position + (goal - toe.position) * Mathf.SmoothStep(0f, 1f, k.W)); k.Shown = toe.position; k.Off0 = false; k.Rel = k.On || k.W > 0.5f;
        }
        // 2c: a leg put to a point, the knee keeping the side of the leg the clip has it on (a foot carried close under the hip swung the whole leg about: a knee 37 cm in one frame). The pins and the floor lift solve the same way
        void LegTo(Transform up, Transform lo, Transform ft, Vector3 target)
        {
            // 2f: never quite straight. A leg stretched straight at a place out of its reach throws its knee out 20-26 cm in one frame when his hips come 5-7 cm nearer (the last foot stepping up onto a rock as he settles): it stops at this share of its length
            if (Settings.climbLegReach < 1f) { float len = (lo.position - up.position).magnitude + (ft.position - lo.position).magnitude; var tv = target - up.position; if (tv.magnitude > len * Settings.climbLegReach) target = up.position + tv.normalized * (len * Settings.climbLegReach); }
            var r = ft.rotation; var kd = lo.position - up.position; TwoBone(up, lo, ft, target, transform.right);
            if (Settings.climbKneeKeep)
            {
                var s2 = Settings; var ax = ft.position - up.position; if (ax.sqrMagnitude > 1e-6f) { ax.Normalize(); var e = Vector3.ProjectOnPlane(lo.position - up.position, ax); var want = Vector3.ProjectOnPlane(kd, ax);
                    // 2f: the leg is turned part of the way to the clip's knee side. With that side opposite the solver's (half a turn either way), or with the clip's knee nearly on the hip-to-foot line
                    // (a leg folded up by a foot put high: the side is noise), that part changed by a quarter turn from one frame to the next: a knee 26-68 cm in a frame as a foot stepped up onto a rock.
                    // Where the knee is round the hip-to-foot line now changes by climbKneeDegS at the most, the short way round.
                    if (e.sqrMagnitude > 1e-5f && want.sqrMagnitude > 1e-5f)
                    {
                        float turn = Vector3.SignedAngle(e, want, ax) * Mathf.Clamp01(want.magnitude / 0.12f); bool lf = up == upL;
                        var dir = Quaternion.AngleAxis(turn, ax) * e.normalized; // the way the knee is asked to point, off the hip-to-foot line
                        if (Time.frameCount - (lf ? kneeFrL : kneeFrR) <= 1 && s2.climbKneeDegS > 0f)
                        {
                            var was = Vector3.ProjectOnPlane(transform.TransformDirection(lf ? kneeDirL : kneeDirR), ax); // the way it pointed the frame before (kept in his own frame: he may be turning)
                            if (was.sqrMagnitude > 0.04f) { float d = Vector3.SignedAngle(was, dir, ax), step = s2.climbKneeDegS * Mathf.Max(Time.deltaTime, 1f / 120f); dir = Quaternion.AngleAxis(Mathf.Clamp(d, -step, step), ax) * was.normalized; turn = Vector3.SignedAngle(e, dir, ax); }
                        }
                        if (lf) { kneeDirL = transform.InverseTransformDirection(dir); kneeFrL = Time.frameCount; } else { kneeDirR = transform.InverseTransformDirection(dir); kneeFrR = Time.frameCount; }
                        up.rotation = Quaternion.AngleAxis(turn, ax) * up.rotation;
                    } }
            }
            ft.rotation = r;
        }
        Vector3 kneeDirL, kneeDirR; int kneeFrL = -9, kneeFrR = -9;
        /// <summary>ANIM-1m: a world point in the present climb clip's own frame (x right, y up from its ground, z into the wall); and how far it is from that clip's surface, m (-1 = no climb)</summary>
        public Vector3 ClimbLocal(Vector3 world) => ToClimb(world);
        public float SurfaceGap(Vector3 world) => climb == null ? -1f : Mathf.Abs(MixSettings.ClimbNearest(climb, ToClimb(world), out _));
        /// <summary>What the camera follows: the walker, or (ANIM-1m) the point the body rides in a climb</summary>
        public Vector3 CamTarget => Cam && Cam.Follow != null ? Cam.Follow() : Walker.transform.position;
        public event System.Action AfterPose; // the pose is final for this frame (after the climb's carry and every IK)
        // ---- ANIM-1m: the camera's target rides the body in a climb ----
        Vector3 camAt, camRel; bool camRide, camSnap; public void CamSnapNext() { camSnap = true; } // a placement (the bench puts him on the wall): the camera goes with him at once
        public void CamReset() { camRel = Vector3.zero; camRide = false; endOff = Vector3.zero; }
        Quaternion flatRelQ = Quaternion.identity; Vector3 flatRelP; bool flatRelHave;
        float endTau = 0.06f; Vector3 endOff; // what is left between the body and the walker when a way out ends (the walker has settled a little): eased away, not snapped
        Vector3 CamFollow() => (camRide ? camAt : Walker.transform.position + camRel) - Vector3.up * (Settings.handsCamDrop * Mathf.SmoothStep(0f, 1f, HandsLayerW)); // ANIM-2d: on his hands the picture comes down with him
        void CamStep()
        {
            var s = Settings; float dt = Time.deltaTime; var w = Walker.transform.position; bool ride = (climb != null || exiting || relT < relDur) && hips;
            if (ride)
            {
                if (!camRide) camAt = w + camRel; if (camSnap) { camAt = hips.position - Vector3.up * s.idleHips.y; camSnap = false; }
                var body = hips.position - Vector3.up * s.idleHips.y; camAt = Vector3.Lerp(camAt, body, 1f - Mathf.Exp(-dt / Mathf.Max(0.01f, s.climbCamS))); camRel = camAt - w;
            }
            else { if (camRide) camRel = camAt - w; camRel *= Mathf.Exp(-dt / Mathf.Max(0.01f, s.climbCamBackS)); if (camRel.sqrMagnitude < 1e-8f) camRel = Vector3.zero; }
            camRide = ride;
        }
        // ---- ANIM-1m: let go of a climb at once: the walker has been put under the body; the body eases back onto it while the usual states (the fall) take over ----
        float relT = 1f, relDur, bendW = 1f, sinceClimb = 9f, flatKeepW, flatKeepDist; Vector3 flatKeepN = Vector3.up;
        string tr0 = "", tr1 = ""; static string V(Vector3 p) => $"({p.x:0.00} {p.y:0.00} {p.z:0.00})"; public string Trace => tr0 + " | " + tr1 + (Rifle ? " rifle " + V(Rifle.position) : "") + (handL ? " end handL " + V(handL.position) : "");
        public string Dbg => $"aimL {AimLayerW:0.00} ik {ikW:0.00} feet {feetW:0.00} climbW {climbW:0.00} plant {plantL.W:0.00}/{plantR.W:0.00} pin {pinL.W:0.00}/{pinR.W:0.00} flat {ClimbFlatW:0.00} bend {bendW:0.00} | {(climb != null ? climb.name : "-")} t {ClimbTime:0.00} join {ClimbJoining} exit {exiting} pinOn {pinL.On}/{pinR.On} step {pinL.Step}/{pinR.Step} floorHip {floorHip * 100f:0} hm {hmL * 100f:0}/{hmR * 100f:0} warp {warpL * 100f:0}/{warpR * 100f:0} plantTo {plantL.To.y:0.00}/{plantR.To.y:0.00} shift {shiftNow.y:0.00} body {transform.position.x:0.00} {transform.position.y:0.00} {transform.position.z:0.00} yaw {transform.eulerAngles.y:0} walker {Walker.transform.position.y:0.00} state {State}"; Vector3 relP; Quaternion relRot;
        /// <summary>hipsAt: where his hips were before the walker was moved under him</summary>
        bool relEase, relHip, relHold; float relHip0, relHip1, relYaw; /* ANIM-6: relHold: let go of a wall he keeps facing it until he is down (he turned on to the view as he fell, under the blend: all the way round, 76 deg in one frame) */
        public void ReleaseClimb(Vector3 hipsAt, float yaw, float dur, Quaternion? rotWas = null, bool easeOut = false, bool keepHips = false)
        { Anim.speed = 1f; ClimbRate = 1f; ClimbHoldAt = float.NaN; ClimbHeld = false; holdV = 1f;
            relRot = rotWas ?? transform.rotation; relP = hipsAt - (Walker.transform.position + Vector3.up * Settings.idleHips.y); relT = 0f; relDur = Mathf.Max(0.02f, dur, Mathf.Abs(Mathf.DeltaAngle(relRot.eulerAngles.y, yaw)) / Mathf.Max(1f, Settings.climbDropTurnDegS)); /* ANIM-3: a big turn takes its time, as in a cut (150 deg in 0.26 s: a hand 22 cm a frame) */ relEase = easeOut; relHip0 = HipYaw() + Mathf.DeltaAngle(transform.eulerAngles.y, relRot.eulerAngles.y); relHip1 = yaw + 45f; /* the fall pose stands half sideways */ relHold = true; relYaw = yaw; relHip = keepHips && Mathf.Abs(Mathf.DeltaAngle(relRot.eulerAngles.y, yaw)) > 90f && Mathf.Abs(Mathf.DeltaAngle(relHip0, relHip1)) < 90f; /* he faces that way already, only the root of the clip is half a turn off: he spun all the way round in the fall */
            // ANIM-1o: the pins fade out (they were dropped in one frame: a toe went 28 cm)
            pinL.On = pinR.On = false; pinL.Step = pinR.Step = false; spinDeg = 0f; climb = null; exiting = false; study = null; ClimbDone = false; ClimbInSurface = ClimbInBody = ClimbHandLift = 0f; Snap(yaw);
            // ANIM-1o: one blend into the fall pose, as long as the body takes to come over the walker; the state is held for that long (it went to the idle first, then to the fall: a hand from over his head did 17 cm a frame)
            State = "Fall"; climbRate = 0.02f; Anim.SetFloat(pClimbRate, climbRate); Anim.CrossFadeInFixedTime("Fall", relDur, 0);
        }
        // ---- ANIM-1m: the hands on the real ledge ----
        struct HandPlant { public float W; public Vector3 Prev, To; public bool Have, HaveTo; }
        HandPlant plantL, plantR; public float PlantL => plantL.W; public float PlantR => plantR.W; public int PlantNoReach { get; private set; } public float PlantShort; // how far out of the arm's reach the told hold got, m (0 = reached all the way)
        void HandPlants()
        {
            Plant(ref plantL, armL, foreL, handL); Plant(ref plantR, armR, foreR, handR);
        }
        void Plant(ref HandPlant k, Transform arm, Transform fore, Transform hand)
        {
            var s = Settings; float dt = Mathf.Max(1e-4f, Time.deltaTime); if (!arm || !fore || !hand || !hips) return;
            bool want = false; Vector3 to = k.To; bool right = hand == handR; float blendS = s.climbHandS;
            if (climb != null && s.climbHands && climb.top > -50f && climb.face > -50f)
            {
                var l = ToClimb(hand.position); float sp = k.Have ? (l - k.Prev).magnitude / dt : 9f; k.Prev = l; k.Have = true;
                float gap = MixSettings.ClimbNearest(climb, l, out _), u = Vector3.Dot(l, climb.into) - climb.face, h = l.y - climb.top;
                bool world = HandSurface != null, onIt = world && gap <= 0.1f; // ANIM-2: on real ground the clip's own block is not the surface, so a hand the clip has on its block is put on the real one as well
                if ((onIt || hand.position.y > hips.position.y + 0.1f && sp < (k.W > 0f ? 0.6f : 0.35f) && (world || gap > (k.W > 0f ? 0.03f : 0.1f))) && gap < 0.9f && (!ClimbJoining || climb.name == "climb low b" /* ANIM-3: the slower mantle has its hands on the edge as the blend in ends: they are brought to the real edge during it (they began after it: 39 cm off the side of a stair for 0.1 s) */))
                {
                    var flat = l - climb.into * Vector3.Dot(l, climb.into); flat.y = 0f; Vector3 tl; if (world && u > 0.08f && h > -0.1f && climb.top < 50f) h = 0.2f; // in over the top: a palm on it, however low the wrist
                    if (h > 0.1f) tl = flat + climb.into * (climb.face + Mathf.Max(u, 0.05f)) + Vector3.up * (climb.top + 0.04f); // over the top: the palm on it
                    else if (h > -0.1f) tl = flat + climb.into * (climb.face - 0.06f) + Vector3.up * climb.top;                    // at the top's height, out in front: the fingers over the edge
                    else tl = flat + climb.into * (climb.face - 0.04f) + Vector3.up * l.y;                                         // lower: the palm on the face
                    var tw = climbAt + shiftNow + climbRot * tl; var tw0 = tw; int kind0 = h > 0.1f ? 0 : h > -0.1f ? 1 : 2; bool real = HandSurface == null || HandSurface(tw, kind0, right, out tw); if (!real) HandMiss++; float reach = (Vector3.Distance(arm.position, fore.position) + Vector3.Distance(fore.position, hand.position)) * 0.98f;
                    if (world && real && HandSurface != null && climb.name == "climb low b") for (int k2 = kind0 + 1; k2 <= 2 && Vector3.Distance(arm.position, tw) > reach + s.climbHandOverM; k2++) { if (HandSurface(tw0, k2, right, out var t2) && Vector3.Distance(arm.position, t2) < Vector3.Distance(arm.position, tw)) tw = t2; } // ANIM-3: the slower mantle shows its hands: a top that falls away under the palm (a rock, the side of a stair) is out of reach, the arm went straight toward it and the hand hung 12-38 cm over it: he takes the edge, then the face, where he can reach
                    if (real && (world || Vector3.Distance(arm.position, tw) <= reach)) { want = true; // on real ground a hold out of reach is still reached for (the arm goes straight toward it), not left on the clip's block in the air
                        to = k.HaveTo && k.W > 0f ? Vector3.MoveTowards(k.To, Vector3.Lerp(k.To, tw, 1f - Mathf.Exp(-dt / 0.05f)), s.climbHandToMs * dt) : tw; k.HaveTo = true; } // 2f: the place asked may jump (the hand goes from the face to the top of a top tilted sideways: 43 cm): a held hand goes there at a top speed (it went 18-22 cm in one frame)
                    else if (k.W <= 0f) PlantNoReach++;
                }
                else if (ClimbJoining && k.W > 0f && k.HaveTo && s.climbHoldInJoin) want = true; // 2c: a planted hand holds its place through a change of clip (it let go for the blend and swung with the body: 50 cm in a frame where the next clip stands turned)
            }
            else k.Have = false;
            // 2c: the clip's block is flat; the real top is a tilted plane. Near the top's height the hand rides the difference all the time, so it comes down on the real top, not on the flat one and then across
            float warp = 0f;
            if (ClimbTopY != null && climb != null && s.climbHands && s.climbTopTilt && climb.top > -50f && climb.top < 50f && climb.face > -50f && (!ClimbJoining || climb.name == "climb low b" /* ANIM-3: the slower mantle shows its hands on the edge right after the blend in: the ride is already there then (it began at nothing: a hand 22 cm over a rock for 2 frames) */))
            {
                var l = ToClimb(hand.position); float h = l.y - climb.top, u = Vector3.Dot(l, climb.into) - climb.face;
                float wz = (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.15f, 0.5f, Mathf.Abs(h)))) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.3f, -0.05f, u));
                if (wz > 0f) { float flatY = (climbAt + shiftNow).y + climb.top, ty = ClimbTopY(hand.position); if (!float.IsNaN(ty)) warp = Mathf.Clamp(ty - flatY, -0.35f, 0.35f) * wz; }
            }
            if (right) warp = warpR = Mathf.SmoothDamp(warpR, warp, ref warpVR, 0.06f, 3f, dt); else warp = warpL = Mathf.SmoothDamp(warpL, warp, ref warpVL, 0.06f, 3f, dt); /* eased: where the top is lost under the hand it went to nothing in one frame (31 cm) */
            k.To = to; k.W = Mathf.MoveTowards(k.W, want ? 1f : 0f, dt / Mathf.Max(0.02f, blendS)); if (k.W <= 0f) k.HaveTo = false; if (k.W <= 0f && Mathf.Abs(warp) < 0.002f) return;
            var r = hand.rotation; TwoBone(arm, fore, hand, Vector3.Lerp(hand.position + Vector3.up * warp, k.To, Mathf.SmoothStep(0f, 1f, k.W))); hand.rotation = r;
        }
        Vector3 ToClimb(Vector3 world) => Quaternion.Inverse(climbRot) * (world - climbAt - shiftNow);
        void GunDepths()
        {
            if (gunBoxes == null)
            {
                gunBoxes = new Transform[Rifle.childCount]; for (int i = 0; i < gunBoxes.Length; i++) gunBoxes[i] = Rifle.GetChild(i);
                var l = new System.Collections.Generic.List<Vector3>(); foreach (float z in new[] { -0.5f, -0.25f, 0f, 0.25f, 0.5f }) foreach (float x in new[] { -0.5f, 0.5f }) foreach (float y in new[] { -0.5f, 0.5f }) l.Add(new Vector3(x, y, z)); gunPts = l.ToArray();
                Transform T(HumanBodyBones b) => Anim.GetBoneTransform(b);
                var chest = T(HumanBodyBones.UpperChest) ?? T(HumanBodyBones.Chest);
                caps = new[] {
                    (T(HumanBodyBones.Hips), chest, 0.12f, 0f, 1f, "torso"), (chest, T(HumanBodyBones.Head), 0.09f, 0f, 1f, "neck"), (T(HumanBodyBones.Head), T(HumanBodyBones.Head), 0.11f, 0f, 1f, "head"),
                    (armL, foreL, 0.05f, 0f, 1f, "left upper arm"), (foreL, handL, 0.04f, 0f, 1f, "left forearm"), (armR, foreR, 0.05f, 0f, 1f, "right upper arm"), (foreR, handR, 0.04f, 0f, 0.7f, "right forearm"),
                    (T(HumanBodyBones.LeftUpperLeg), T(HumanBodyBones.LeftLowerLeg), 0.075f, 0f, 1f, "left thigh"), (T(HumanBodyBones.LeftLowerLeg), T(HumanBodyBones.LeftFoot), 0.055f, 0f, 1f, "left shin"),
                    (T(HumanBodyBones.RightUpperLeg), T(HumanBodyBones.RightLowerLeg), 0.075f, 0f, 1f, "right thigh"), (T(HumanBodyBones.RightLowerLeg), T(HumanBodyBones.RightFoot), 0.055f, 0f, 1f, "right shin") };
            }
            float inS = 0f, inB = 0f; string part = "";
            var segA = new Vector3[caps.Length]; var segB = new Vector3[caps.Length];
            for (int c = 0; c < caps.Length; c++) { var a = caps[c].a.position; var b = caps[c].b.position; if (caps[c].name == "head") { a += caps[c].a.up * 0.09f; b = a; } segA[c] = Vector3.Lerp(a, b, caps[c].from); segB[c] = Vector3.Lerp(a, b, caps[c].to); }
            foreach (var box in gunBoxes) foreach (var lp in gunPts)
            {
                var p = box.TransformPoint(lp);
                if (climb != null) inS = Mathf.Max(inS, MixSettings.ClimbDepth(climb, ToClimb(p), out _));
                for (int c = 0; c < caps.Length; c++)
                {
                    var ab = segB[c] - segA[c]; float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector3.Dot(p - segA[c], ab) / ab.sqrMagnitude) : 0f;
                    float dd = caps[c].r - (p - (segA[c] + ab * t)).magnitude; if (dd > inB) { inB = dd; part = caps[c].name; }
                }
            }
            ClimbInSurface = inS; ClimbInBody = inB; ClimbBodyPart = part;
        }
        // the rifle in the climb. Offsets alone (climbSurface off): flat under the right palm all the way. Surface-aware (on): the
        // usual grip away from the surface; in reach of it the rifle turns flat onto it, the hand is raised onto the rifle, and
        // what is still inside the surface is pushed out along its normal (the rifle then leaves the palm by that much: the gap).
        public float ClimbGap { get; private set; }
        // ANIM-1f: where the left hand sits on the handguard, in the rifle's frame, cm (x: + far side, y: over the bottom face)
        public float ThumbNearest { get; private set; } public string ThumbJoints = "";
        public float ThumbSkew { get; private set; } public float ThumbOffFace { get; private set; } public float ThumbInBox { get; private set; }
        public string CupNote()
        {
            if (!Rifle || !handL || !haveFoldL || !tipIndexL || !tipThumbL) return "no left hand frame";
            float k = Settings.rifleLength / 0.9f, bottom = 0.0225f * k; Vector3 L(Vector3 w) => Rifle.InverseTransformPoint(w) * 100f;
            var fold = L(handL.TransformPoint(foldL)); var wrist = L(handL.position); var ti = L(tipIndexL.position); var tt = L(tipThumbL.position); var tr = L(handL.TransformPoint(thumbRootL));
            var el = foreL ? L(foreL.position) : Vector3.zero; float inBox = 0f;
            float near = 99f; string ys = ""; for (int i = 0; i < 3; i++) { var a = L(thL[i].position); var b = L((i < 2 ? thL[i + 1] : tipThumbL).position); ys += $" j{i + 1} x {a.x:+0.0;-0.0} y {a.y - bottom * 100f:+0.0;-0.0}"; for (int j = 0; j <= 4; j++) { var q = Vector3.Lerp(a, b, j / 4f); if (q.y > bottom * 100f + 0.4f && q.y < bottom * 100f + 5f * k) { inBox = Mathf.Max(inBox, q.x + 2.3f * k); near = Mathf.Min(near, -(q.x + 2.3f * k)); } } } ThumbNearest = near; ThumbJoints = ys;
            ThumbOffFace = -(tt.x + 2.3f * k); ThumbInBox = inBox;
            var d2 = L(thL[2].position) - L(thL[1].position); var d3 = tt - L(thL[2].position); ThumbSkew = d2.x + d3.x; ys += $"; thumb runs x {d2.x + d3.x:+0.0;-0.0} y {d2.y + d3.y:+0.0;-0.0} z {d2.z + d3.z:+0.0;-0.0} (x 0 = flat along the near face)";
            return $"fold joint x {fold.x:+0.0;-0.0} y {fold.y - bottom * 100f:+0.0;-0.0}; wrist x {wrist.x:+0.0;-0.0} y {wrist.y - bottom * 100f:+0.0;-0.0}; palm middle (fold to thumb root) x {(fold.x + tr.x) * 0.5f:+0.0;-0.0}; finger end joint x {(distTL ? L(distTL.position).x : 0f):+0.0;-0.0} y {(distTL ? L(distTL.position).y - bottom * 100f : 0f):+0.0;-0.0}; finger tip x {ti.x:+0.0;-0.0} y {ti.y - bottom * 100f:+0.0;-0.0}; thumb tip x {tt.x:+0.0;-0.0} y {tt.y - bottom * 100f:+0.0;-0.0} ({ThumbOffFace:0.0} cm off the near face; nearest thumb bone {near:0.0} cm off it, past the face {Mathf.Max(0f, inBox):0.0} cm; joints{ys}); elbow x {el.x:+0.0;-0.0} y {el.y - bottom * 100f:+0.0;-0.0}";
        }
        // ---- ANIM-1q: the rifle on his back for the tall climbs (the director: "put the gun away when doing the climb"). A plain attach behind the chest; it goes there as the climb
        // starts and comes back to the right hand as he gets control (the stand-up clip, a cut, a let-go, the last half second of the drop). The waist-high box and the climb down keep it in hand.
        /// <summary>ANIM-3, for the free climb (Coder 6): off a climb, not aiming, the rifle stays on his back till this time (Time.time)</summary>
        public float StowKeepUntil;
        float stowW; Transform chestB; Quaternion chestBind = Quaternion.identity; public float StowW => stowW;
        public static bool Tall(string n) => n == "climb to top" || n == "climb low b" || n == "climb freehang" || n == "climb wall up" || n == "climb wall down" || n == "climb braced to crouch" || n == "climb braced drop" || n == "climb braced drop turned" || n == "climb braced hang" || n == "climb idle to braced" || n == "climb drop to freehang" || n == "climb freehang drop";
        void StowStep()
        {
            var s = Settings; bool want = climb != null && !Dead && RifleOn && Tall(climb.name) && !((climb.name.StartsWith("climb braced drop") || climb.name == "climb freehang drop") && ClimbClipS > climb.length - 0.5f);
            if (climb == null && !exiting && !Dead && RifleOn && (handsOn || handsLayerW > 0.45f)) want = true; // ANIM-2: on his hands he cannot hold it
            if (Kept || (Reaching && !tookIt)) want = true; /* ANIM-3: till his hand has it, it stays on his back (MixBodyRifle) */
            stowW = Mathf.MoveTowards(stowW, want ? 1f : 0f, Time.deltaTime / Mathf.Max(0.05f, s.stowS));
            // ANIM-3: off the wall it comes back from where it was shown on his back, and the body has the last word on it (the gear climb's own clock was 0.35 s behind his arms)
            if (stowW >= 1f) { latP = backP; latQ = backQ; ownT = 0f; } bool back = !want && OffWall && Rifle && chestB && RifleOn && !Dead && !handsOn && handsLayerW <= 0f && tookW <= 0f; ownT = back ? ownT + Time.deltaTime : 9f * (stowW >= 1f ? 0f : 1f); ownGo = back && ownT < 0.8f;
            if (ownGo) { float ub = Mathf.SmoothStep(0f, 1f, stowW); var rb = chestB.rotation; ownP = Vector3.Lerp(Rifle.position, chestB.TransformPoint(latP), ub) + rb * chestBind * Vector3.right * (0.22f * Mathf.Sin(ub * Mathf.PI)); ownQ = Quaternion.Slerp(Rifle.rotation, rb * latQ, ub); Rifle.SetPositionAndRotation(ownP, ownQ); return; } ownGo = false;
            if (stowW <= 0f || !Rifle || !chestB) return;
            float cw = Mathf.SmoothStep(0f, 1f, handsLayerW); // ANIM-2b: on his hands the spine is level: the rifle lies across his back, not along it
            var r = chestB.rotation * chestBind;
            if (cw > 0.001f && hips) { var upS = (chestB.position - hips.position).normalized; var backS = Vector3.ProjectOnPlane(r * Vector3.back, upS); if (backS.sqrMagnitude > 1e-4f) r = Quaternion.Slerp(r, Quaternion.LookRotation(-backS.normalized, upS), cw); } // the chest curls forward on all fours: the rifle lies along the line of his back (hips to chest), not along the chest bone (its butt stood off his back in the air)
            var bp = chestB.position + r * Vector3.Lerp(s.stowPos, s.stowCrawlPos, cw); var bq = r * Quaternion.LookRotation(Quaternion.Euler(0f, 0f, Mathf.Lerp(s.stowLean, s.stowCrawlLean, cw)) * Vector3.up, Vector3.back);
            float u = Mathf.SmoothStep(0f, 1f, stowW); var p = Vector3.Lerp(Rifle.position, bp, u) + r * Vector3.right * (0.22f * Mathf.Sin(u * Mathf.PI)); // round his side, not through his chest
            Rifle.SetPositionAndRotation(p, Quaternion.Slerp(Rifle.rotation, bq, u));
        }
        void ClimbRifle()
        {
            var s = Settings; float k = s.rifleLength / 0.9f, half = 0.025f * k; ClimbFlatW = 0f; ClimbHandLift = 0f; ClimbGap = 0f;
            var gripP = handR.TransformPoint(s.gripPos); var gripQ = handR.rotation * s.gripRot;
            if (stowW > 0f || (climb != null && Tall(climb.name))) flatKeepW = 0f; // ANIM-1q: on a tall climb the rifle is on his back, not held flat on the surface
            if (!haveHandR || !s.climbFlat || climbW <= 0f || stowW > 0f || (climb != null && Tall(climb.name))) { Rifle.SetPositionAndRotation(gripP, gripQ); return; }
            Vector3 Palm() => handR.TransformPoint(knuckleR * 0.55f);
            var pw = Palm(); var outPalm = (handR.rotation * palmR).normalized; var N = -outPalm; float w = climbW, dist = 9f; Vector3 nS = Vector3.up;
            if (s.climbSurface)
            {
                w = 0f;
                if (climb != null)
                {
                    dist = MixSettings.ClimbNearest(climb, ToClimb(pw + outPalm * 0.02f), out var nl); nS = climbRot * nl;
                    w = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(s.climbFar, s.climbNear, dist)) * climbW;
                    if (flatKeepW > 0f) nS = Vector3.Slerp(flatKeepN, nS, 1f - Mathf.Exp(-Time.deltaTime / 0.08f)).normalized; /* 2c: the surface the rifle lies on changes over 0.2 s (top to face in one frame turned the rifle and threw the left hand 30 cm) */
                    N = nS; flatKeepW = w; flatKeepN = nS; flatKeepDist = dist;
                }
                else if (flatKeepW > 0f)
                {   // ANIM-1o: the climb is over (the last blend, a cut, a let-go): the rifle leaves the surface over 0.15 s, not in one frame (it flipped, and the left hand went with it)
                    flatKeepW = Mathf.MoveTowards(flatKeepW, 0f, Time.deltaTime / 0.15f); w = flatKeepW; N = nS = flatKeepN; dist = flatKeepDist;
                }
                if (w > 0f && s.climbHandLift && armR && foreR)
                {
                    float lift = Mathf.Clamp(2f * half + 0.016f - dist, 0f, 0.09f) * w; ClimbHandLift = lift;
                    if (lift > 0.0005f) { var hr = handR.rotation; TwoBone(armR, foreR, handR, handR.position + nS * lift); handR.rotation = hr; pw = Palm(); gripP = handR.TransformPoint(s.gripPos); }
                }
            }
            ClimbFlatW = w; if (w <= 0f) { flatRelHave = false; Rifle.SetPositionAndRotation(gripP, gripQ); return; }
            var f = handR.rotation * fingerR; f = (f - N * Vector3.Dot(f, N)).normalized; f = Quaternion.AngleAxis(s.climbBarrelDeg, N) * f;
            var rot = Quaternion.LookRotation(f, Vector3.Cross(f, s.climbGripToThumb ? N : -N));
            var centre = new Vector3(0f, 0.045f + s.climbAcross, 0.06f + s.climbAlong) * k;
            var pos = pw - N * (half + 0.012f) - rot * centre; // 0.012: the palm's skin over its bones
            {   // 2c: how the rifle lies against the hand is eased (the way round to the surface flipped from one frame to the next: the rifle turned up to 171 degrees and threw the left hand 30 cm)
                var iq = Quaternion.Inverse(gripQ); var rq = iq * Quaternion.Slerp(gripQ, rot, w); var rp = iq * (Vector3.Lerp(gripP, pos, w) - gripP);
                if (flatRelHave) { float a = 1f - Mathf.Exp(-Time.deltaTime / 0.07f); rq = Quaternion.Slerp(flatRelQ, rq, a); rp = Vector3.Lerp(flatRelP, rp, a); }
                flatRelQ = rq; flatRelP = rp; flatRelHave = true; Rifle.SetPositionAndRotation(gripP + gripQ * rp, gripQ * rq);
            }
            if (s.climbSurface && s.climbPushOut && climb != null && gunBoxes != null)
                for (int it = 0; it < 3; it++)
                {
                    float deep = 0f; Vector3 dn = Vector3.up;
                    foreach (var box in gunBoxes) foreach (var lp in gunPts) { float dd = MixSettings.ClimbDepth(climb, ToClimb(box.TransformPoint(lp)), out var n1); if (dd > deep) { deep = dd; dn = n1; } }
                    if (deep <= 0.0005f) break; Rifle.position += climbRot * dn * (deep + 0.001f); ClimbGap += deep;
                }
        }
        MoveAct act; bool rollMirror; bool rolling, rollYawPending, timingHeld; float rollYaw, keepDiveS, keepGetUpS, freeSpeed;
        static readonly int pRollRate = Animator.StringToHash("RollRate"), pClimbRate = Animator.StringToHash("ClimbRate"); float climbRate = 1f;
        static readonly string[] RollF = { "", "roll dive", "roll running dive", "roll stand", "roll sprint" };
        /* a slide down a steep slope leaves the ground for a frame every 3 to 5: he counts as on it till groundGraceS off it (his height smoothing and his feet went in each such frame: hips 30-37 cm in one frame); a jump is off the ground at once */ bool OnGround => Walker.Grounded || (airT < Settings.groundGraceS && jumpT < 0f && hopT < 0f); float airT, hopT = -1f, landUntil = -1f, jumpT = -1f, jumpFrom; int jumpsSeen; bool falling; public bool Jumping => jumpT >= 0f;
        float ikW, gripL, gripR; int layerL = -1, layerR = -1;
        public float GripL => gripL; public float GripR => gripR; public bool HandLayers => layerL >= 0 && layerR >= 0;
        object deadKey = new object();

        public void Bind(MixSettings s, Walker w, FollowCamera cam, Material rifleMat)
        {
            Settings = s; Walker = w; Cam = cam; Anim = GetComponent<Animator>(); if (cam) { cam.Follow = CamFollow; cam.FallLeadOff = () => Climbing; }
            Anim.applyRootMotion = false; Anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            spine = Anim.GetBoneTransform(HumanBodyBones.Spine); chest = Anim.GetBoneTransform(HumanBodyBones.Chest); upper = Anim.GetBoneTransform(HumanBodyBones.UpperChest);
            handR = Anim.GetBoneTransform(HumanBodyBones.RightHand); handL = Anim.GetBoneTransform(HumanBodyBones.LeftHand);
            armR = Anim.GetBoneTransform(HumanBodyBones.RightUpperArm); foreR = Anim.GetBoneTransform(HumanBodyBones.RightLowerArm);
            {
                var fs = new System.Collections.Generic.List<Transform>(); foreach (var hb in new[] { HumanBodyBones.RightIndexProximal, HumanBodyBones.RightMiddleProximal, HumanBodyBones.RightRingProximal, HumanBodyBones.RightLittleProximal }) { var t = Anim.GetBoneTransform(hb); if (t) fs.Add(t); }
                var thumb = Anim.GetBoneTransform(HumanBodyBones.RightThumbProximal); RightHandNote = $"{fs.Count} finger roots, thumb {(thumb ? "yes" : "no")}";
                if (handR && fs.Count > 0 && (fs.Count > 1 || thumb))
                {
                    var a = handR.InverseTransformPoint(fs[0].position); var b = handR.InverseTransformPoint(fs[fs.Count - 1].position); knuckleR = (a + b) * 0.5f; fingerR = knuckleR.normalized;
                    var side = fs.Count > 1 ? a - b : handR.InverseTransformPoint(thumb.position) - a; side = (side - fingerR * Vector3.Dot(side, fingerR)).normalized; palmR = Vector3.Cross(fingerR, side).normalized; haveHandR = palmR.sqrMagnitude > 0.5f;
                }
            }
            armL = Anim.GetBoneTransform(HumanBodyBones.LeftUpperArm); foreL = Anim.GetBoneTransform(HumanBodyBones.LeftLowerArm);
            hips = Anim.GetBoneTransform(HumanBodyBones.Hips);
            upL = Anim.GetBoneTransform(HumanBodyBones.LeftUpperLeg); loL = Anim.GetBoneTransform(HumanBodyBones.LeftLowerLeg); ftL = Anim.GetBoneTransform(HumanBodyBones.LeftFoot); toeL = Anim.GetBoneTransform(HumanBodyBones.LeftToes) ?? ftL;
            upR = Anim.GetBoneTransform(HumanBodyBones.RightUpperLeg); loR = Anim.GetBoneTransform(HumanBodyBones.RightLowerLeg); ftR = Anim.GetBoneTransform(HumanBodyBones.RightFoot); toeR = Anim.GetBoneTransform(HumanBodyBones.RightToes) ?? ftR;
            thL[0] = Anim.GetBoneTransform(HumanBodyBones.LeftThumbProximal); thL[1] = Anim.GetBoneTransform(HumanBodyBones.LeftThumbIntermediate); thL[2] = Anim.GetBoneTransform(HumanBodyBones.LeftThumbDistal);
            thR[0] = Anim.GetBoneTransform(HumanBodyBones.RightThumbProximal); thR[1] = Anim.GetBoneTransform(HumanBodyBones.RightThumbIntermediate); thR[2] = Anim.GetBoneTransform(HumanBodyBones.RightThumbDistal);
            var i3 = Anim.GetBoneTransform(HumanBodyBones.LeftIndexDistal); tipIndexL = i3 && i3.childCount > 0 ? i3.GetChild(0) : i3; tipThumbL = thL[2] && thL[2].childCount > 0 ? thL[2].GetChild(0) : thL[2];
            lockL.MinToe = lockR.MinToe = float.MaxValue;
            // the left hand's own frame, from its bones (fixed offsets, so any pose): the first knuckle, the way the fingers point, the palm's normal
            var ixL = Anim.GetBoneTransform(HumanBodyBones.LeftIndexProximal); var ltL = Anim.GetBoneTransform(HumanBodyBones.LeftLittleProximal) ?? Anim.GetBoneTransform(HumanBodyBones.LeftRingProximal) ?? Anim.GetBoneTransform(HumanBodyBones.LeftMiddleProximal);
            if (handL && ixL && thL[0])
            {
                knuckleL = handL.InverseTransformPoint(ixL.position); var th = handL.InverseTransformPoint(thL[0].position); thumbRootL = th;
                var i2 = Anim.GetBoneTransform(HumanBodyBones.LeftIndexIntermediate); if (i2) { foldL = handL.InverseTransformPoint(i2.position); haveFoldL = true; foldTL = i2; distTL = i3; }
                if (ltL) { var lt = handL.InverseTransformPoint(ltL.position); fingerL = ((knuckleL + lt) * 0.5f).normalized; th = knuckleL - lt; } else fingerL = knuckleL.normalized;
                var side = (th - fingerL * Vector3.Dot(th, fingerL)).normalized; palmL = -Vector3.Cross(fingerL, side).normalized; haveHandL = palmL.sqrMagnitude > 0.5f;
            }
            Rifle = BuildRifle(s.rifleLength, rifleMat).transform; Rifle.SetParent(transform, false);
            chestB = Anim.GetBoneTransform(HumanBodyBones.UpperChest) ?? Anim.GetBoneTransform(HumanBodyBones.Chest) ?? Anim.GetBoneTransform(HumanBodyBones.Spine); if (chestB) { chestBind = Quaternion.Inverse(chestB.rotation) * transform.rotation; RestBind(); } headB = Anim.GetBoneTransform(HumanBodyBones.Head); if (headB) headBind = Quaternion.Inverse(headB.rotation) * transform.rotation;
            layerL = Anim.GetLayerIndex("Hand L (fingers)"); layerR = Anim.GetLayerIndex("Hand R (fingers)"); layerHands = Anim.GetLayerIndex("Hands (all fours)");
            BodyYaw = cam ? cam.Yaw : w.transform.eulerAngles.y;
            State = "Idle";
        }

        // the grey proxy: +z the muzzle, the origin in the right palm, the fore-end on the z axis ahead of it
        public static GameObject BuildRifle(float len, Material m)
        {
            var root = new GameObject("Rifle (proxy)"); float k = len / 0.9f;
            void Box(string n, Vector3 c, Vector3 size, float tiltX = 0f)
            {
                var b = GameObject.CreatePrimitive(PrimitiveType.Cube); b.name = n; var col = b.GetComponent<Collider>(); if (col) { if (Application.isPlaying) Destroy(col); else DestroyImmediate(col); }
                b.transform.SetParent(root.transform, false); b.transform.localPosition = c * k; b.transform.localScale = size * k; b.transform.localRotation = Quaternion.Euler(tiltX, 0f, 0f);
                if (m) b.GetComponent<Renderer>().sharedMaterial = m;
            }
            Box("receiver", new Vector3(0f, 0.055f, 0.04f), new Vector3(0.05f, 0.075f, 0.30f));
            Box("handguard", new Vector3(0f, 0.05f, 0.29f), new Vector3(0.046f, 0.055f, 0.22f));
            Box("barrel", new Vector3(0f, 0.06f, 0.52f), new Vector3(0.022f, 0.022f, 0.26f));
            Box("stock", new Vector3(0f, 0.035f, -0.18f), new Vector3(0.04f, 0.10f, 0.14f));
            Box("grip", new Vector3(0f, -0.03f, -0.035f), new Vector3(0.034f, 0.10f, 0.04f), 18f);
            Box("magazine", new Vector3(0f, -0.055f, 0.09f), new Vector3(0.03f, 0.13f, 0.06f), -8f);
            return root;
        }

        // ---- the bench's (later the game's) calls ----
        public void Die(int kind) { if (Dead) return; Dead = true; DropRifle(); DeathKind = Mathf.Clamp(kind, 0, 5); if (Crouched) DeathKind = 5; Walker.SetSpeedShare(deadKey, 0f); Go("Death " + DeathKind, 0.12f); }
        public void Revive() { if (!Dead) return; Dead = false; dropT = -1f; Walker.SetSpeedShare(deadKey, 1f); Go(Crouched ? "CrouchIdle" : "Idle", 0.35f); }
        public void Hop() { if (Dead || hopT >= 0f || falling || !Walker.Grounded) return; hopT = 0f; }

        // the rifle leaves the hand (a loose proxy: it falls, tips onto its side and lies on the ground)
        void DropRifle()
        {
            if (!Rifle || !RifleOn) return;
            dropT = 0f; dropPos = Rifle.position; dropRot = Rifle.rotation;
            var v = Walker.Controller.velocity; dropVel = v * 0.5f + transform.forward * 0.5f + Vector3.up * 0.6f;
            float yaw = Mathf.Atan2(Rifle.forward.x, Rifle.forward.z) * Mathf.Rad2Deg; dropTo = Quaternion.Euler(0f, yaw, 90f);
        }
        // the ground under a point: the host's height map, or a box with a collider (a step, the deck) if that is higher; never the walker
        public float GroundAt(float x, float z, float fromY)
        {
            float g = Ground != null ? Ground(x, z) : Walker.transform.position.y;
            int n = Physics.RaycastNonAlloc(new Vector3(x, fromY, z), Vector3.down, hits, 1.6f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) { var c = hits[i].collider; if (!c || c.transform.IsChildOf(Walker.transform)) continue; g = Mathf.Max(g, hits[i].point.y); }
            return g;
        }

        // the dive began: pick the roll by where it goes against the body's front, and turn the body so the clip rolls along it
        // the turn into the dodge direction is eased over rollTurnInS, not snapped (a dodge backward is a half turn)
        float rollFrom, rollT0, backT = -1f, backDur;
        float RollFacing() { float u = Mathf.Clamp01((Time.time - rollT0) / Mathf.Max(0.01f, Settings.rollTurnInS)); return Mathf.LerpAngle(rollFrom, rollYaw, u * u * (3f - 2f * u)); }
        void StartRoll(Vector3 v)
        {
            if (act.Leaping) { StartLeap(); return; }
            var s = Settings; var d = v.sqrMagnitude > 0.04f ? v.normalized : transform.forward; float dyaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, rel = Mathf.DeltaAngle(BodyYaw, dyaw);
            string state, clip; rollMirror = false;
            if (s.rollSideClips > 0.5f && Mathf.Abs(rel) > 50f && Mathf.Abs(rel) < 130f) { bool left = rel < 0f; state = left ? "Roll L" : "Roll R"; clip = "roll left"; rollMirror = !left; rollYaw = dyaw + (left ? 90f : -90f); }
            else { int pick = Mathf.Clamp(Mathf.RoundToInt(s.rollForward), 0, 4); if (pick == 0) pick = 2; /* director 12-20: the forward dodge is always the Running Dive Roll, from a stand too */ clip = RollF[pick]; state = "Roll F" + pick; rollYaw = dyaw; } // ANIM-1i (director): every direction is the same roll, the body turned to face the dodge; a dive backward: he turns and rolls forward (no backward roll clip)
            float len = Len(clip), total = act.settings.diveS + act.settings.getUpS;
            if (s.rollOwnTiming)
            {
                RollRate = Mathf.Clamp(s.rollRate, 0.5f, 2f); float t = len / RollRate, share = Mathf.Clamp(s.rollTravelShare, 0.2f, 0.95f);
                keepDiveS = act.settings.diveS; keepGetUpS = act.settings.getUpS; timingHeld = true; act.settings.diveS = t * share; act.settings.getUpS = t * (1f - share);
            }
            else RollRate = Mathf.Clamp(len / Mathf.Max(0.2f, total), 0.3f, 3f);
            RollClip = clip; RollLength = len; rolling = true; turnT = -1f; rollFrom = transform.eulerAngles.y; rollT0 = Time.time;
            Anim.SetFloat(pRollRate, RollRate); Go(state, 0.08f, true);
        }

        // a clip held on purpose (the climbs): the usual state choice, the feet and the hands' IK stand down
        string study; public bool Studying => study != null;
        public void Study(string state) { study = state; turnT = -1f; Go(state, 0.1f, true); }
        public void EndStudy() { study = null; }

        bool jumpSlow; float bendOut, bentYaw, bentPitch; Vector3 bentRight = Vector3.right;
        void Bends(float yaw, float pitch, Vector3 right)
        {
            var s = Settings; float total = (spine ? s.pitchSpine : 0f) + (chest ? s.pitchChest : 0f) + (upper ? s.pitchUpper : 0f); if (total < 1e-3f) total = 1f;
            void Bend(Transform b, float share) { if (!b) return; float k = share / total; b.rotation = Quaternion.AngleAxis(yaw * k, Vector3.up) * Quaternion.AngleAxis(pitch * k, right) * b.rotation; }
            Bend(spine, s.pitchSpine); Bend(chest, s.pitchChest); Bend(upper, s.pitchUpper);
        }
        void Go(string state, float fade, bool restart = false, float from = 0f) { if (State == state && !restart) return; State = state; if (restart) Anim.CrossFadeInFixedTime(state, fade, 0, from); else Anim.CrossFadeInFixedTime(state, fade, 0); }
        float Len(string clip) { var c = Settings.Find(clip); return c != null && c.length > 0.05f ? c.length : 0.8f; }

        void Update()
        {
            if (!Anim || !Walker || Settings == null) return;
            var s = Settings; float dt = Time.deltaTime; if (dt <= 0f) return; RifleWas();
            Walker.SetSpeedShare(this, Crouched && !Dead ? (WalkSpeed > 0.1f ? Mathf.Clamp(s.crouchSpeed / WalkSpeed, 0.05f, 1f) : s.crouchShare) : 1f);
            var v = Walker.Controller.velocity; v.y = 0f; Speed = v.magnitude; bool moving = Speed > s.moveFrom && !Dead;
            float aimYaw = Cam ? Cam.Yaw : Walker.Yaw; bool busy = MoveAct.Busy;
            // ---- the roll: the game's dive (MoveAct: it moves the capsule and tips this body) plays a roll clip instead of the tip ----
            if (!act) act = Walker.GetComponent<MoveAct>();
            bool diving = act && !Dead && (act.Leaping || act.Now == MoveAct.Act.Dive || act.Now == MoveAct.Act.Prone);
            if (diving && !rolling) StartRoll(v);
            if (rolling && act && act.Leaping) LeapRate();
            else if (!diving && rolling) { rolling = false; rollYawPending = true; if (timingHeld && act) { act.settings.diveS = keepDiveS; act.settings.getUpS = keepGetUpS; } timingHeld = false; }
            if (!busy) freeSpeed = Speed;

            // ---- facing ----
            // ANIM-1d: the angle between the hips and the aim is kept whole (twistC, never wrapped through the back), so a fast spin
            // past 180 keeps its sign; the body follows it the same way round at no more than faceDegS; the spine takes at most twistMax.
            if (busy) { wasBusy = true; twistC = 0f; if (rolling) transform.rotation = Quaternion.Euler(0f, RollFacing(), 0f); }
            else
            {
                if (wasBusy) { wasBusy = false; BodyYaw = rollYawPending ? rollYaw : transform.eulerAngles.y; if (rollYawPending) { backT = 0f; backDur = s.rollTurnBackS; } rollYawPending = false; twistC = Mathf.DeltaAngle(BodyYaw, aimYaw); }
                if (Dead) { twistC = 0f; }
                else if (HandsFacing(out float handsYaw)) { BodyYaw = Mathf.MoveTowardsAngle(BodyYaw, handsYaw, s.handsFaceDegS * dt); BodyYaw = Mathf.Repeat(BodyYaw, 360f); turnT = -1f; twistC = 0f; faceHold = false; } // ANIM-2d: on his hands he faces up the slope
                else if (relHold && (relT < relDur || (!Walker.Grounded && !Aiming)))
                {   // ANIM-6: BodyYaw was read back from the half blended root as well
                    BodyYaw = Mathf.Repeat(relYaw, 360f); turnT = backT = -1f; settleT = 0f; twistC = Mathf.DeltaAngle(BodyYaw, aimYaw); faceHold = true; holdCam = aimYaw;
                }
                else if (TurningTo)
                {   // ANIM-3: turned to a wall he is about to climb, the aim left where it is; he keeps facing it till the climb begins or FaceFree
                    toT += dt; float ut = Mathf.Clamp01(toT / toS); BodyYaw = Mathf.Repeat(toFrom + toBy * Even(ut), 360f); turnT = ut < 1f ? toT : -1f; twistC = Mathf.DeltaAngle(BodyYaw, aimYaw); faceHold = false;
                }
                else if (ChopW > 0f)
                {   // AXE-MIX: a chop clip swings where his hips point, and the hips followed the view only loosely (57 deg off the wood, measured): in a chop he faces the wood, as the dig rig turned him
                    relHold = false; BodyYaw = Mathf.Repeat(Mathf.MoveTowardsAngle(BodyYaw, Walker.transform.eulerAngles.y, Mathf.Max(30f, s.faceDegS) * dt), 360f); turnT = -1f; twistC = Mathf.DeltaAngle(BodyYaw, aimYaw); faceHold = false;
                }
                else if (!FaceAim) { relHold = false; BodyYaw = Walker.transform.eulerAngles.y; turnT = -1f; twistC = 0f; }
                else
                {
                    if (relHold) { relHold = false; if (Aiming) BackEase(); } float d = Mathf.DeltaAngle(BodyYaw, aimYaw); twistC = d + 360f * Mathf.Round((twistC - d) / 360f);
                    if (Mathf.Abs(twistC) > 360f) twistC -= 360f * Mathf.Sign(twistC); // more than a whole turn behind: drop the whole turn
                    float cap = Mathf.Max(30f, s.faceDegS) * dt, step = 0f;
                    bool eased = false; if (faceHold && !Aiming && (moving || Mathf.Abs(Mathf.DeltaAngle(aimYaw, holdCam)) > 15f) && Mathf.Abs(twistC) > s.ledge.faceDeg) { faceHold = false; BackEase(); } // ANIM-3: he climbed a wall behind the view: round again without a swing
                    if (backT >= 0f)
                    {   eased = true;   // after a roll: the body eases back to the aim facing over rollTurnBackS, whatever the angle, with no turn clip
                        float bd = Mathf.Max(0.02f, backDur), u0 = Mathf.Clamp01(backT / bd); backT += dt; float u1 = Mathf.Clamp01(backT / bd);
                        float s0 = u0 * u0 * (3f - 2f * u0), s1 = u1 * u1 * (3f - 2f * u1);
                        step = twistC * (u1 >= 1f ? 1f : (s1 - s0) / Mathf.Max(1e-4f, 1f - s0)); turnT = -1f; settleT = 0f;
                        if (backT >= bd) backT = -1f;
                    }
                    else if (moving || hopT >= 0f || falling) { faceHold = false; step = Mathf.Clamp(twistC, -cap, cap); turnT = -1f; }
                    else if (turnT >= 0f)
                    {
                        float u0 = Mathf.Clamp01(turnT / turnDur); turnT += dt; float u1 = Mathf.Clamp01(turnT / turnDur);
                        float s0 = u0 * u0 * (3f - 2f * u0), s1 = u1 * u1 * (3f - 2f * u1);
                        step = twistC * (u1 >= 1f ? 1f : (s1 - s0) / Mathf.Max(1e-4f, 1f - s0));
                        if (turnT >= turnDur) turnT = -1f;
                    }
                    else
                    {
                        settleT = Mathf.Abs(twistC) > s.settleDeg ? settleT + dt : 0f;
                        if (faceHold && (Aiming || Mathf.Abs(Mathf.DeltaAngle(aimYaw, holdCam)) > 15f)) faceHold = false;
                        if (faceHold) settleT = 0f;
                        else if (Mathf.Abs(twistC) > s.turnAtDeg || settleT > s.settleS)
                        {
                            settleT = 0f;
                            if (TurnSteps) { turnSign = twistC < 0f ? -1 : 1; string clip = (Crouched ? "crouching turn 90 " : "turn 90 ") + (turnSign < 0 ? "left" : "right"); if (!Crouched && PlainW > 0.5f) { string pc = "turn plain " + (turnSign < 0 ? "left" : "right"); if (s.Find(pc) != null) clip = pc; } turnDur = Len(clip) * Mathf.Clamp(s.turnShare, 0.2f, 1f); turnFrom = BodyYaw; turnT = 0f; Turns++; restartTurn = true; }
                            else if (Mathf.Abs(twistC) > s.turnAtDeg) step = twistC - Mathf.Sign(twistC) * s.turnAtDeg;
                        }
                    }
                    // past the spine's limit the hips are pulled round at once (up to the rate), the same way round
                    float over = Mathf.Abs(twistC) - Mathf.Max(10f, s.twistMax);
                    if (!faceHold && !eased && over > 0f && Mathf.Abs(step) < over && Mathf.Sign(step) * Mathf.Sign(twistC) >= 0f) step = Mathf.Sign(twistC) * over;
                    step = Mathf.Clamp(step, -cap, cap);
                    BodyYaw = Mathf.Repeat(BodyYaw + step, 360f); twistC -= step;
                }
                transform.rotation = Quaternion.Euler(0f, BodyYaw, 0f);
            }
            { float lim = Mathf.Max(10f, s.twistMax); bool on = !Dead && FaceAim && !busy; Twist = on ? Mathf.Clamp(twistC, -lim, lim) : 0f; GunLag = on ? Mathf.Max(0f, Mathf.Abs(twistC) - lim) : 0f; }

            // ---- the air: a real fall (the capsule is off the ground), or the bench's hop (the body only) ----
            airT = Walker.Grounded ? 0f : airT + dt;
            bool wasFalling = falling; /* airTop: the highest he was in this fall */
            if (hopT >= 0f) { hopT += dt; float u = hopT / Mathf.Max(0.1f, s.hopS); Lift = u >= 1f ? 0f : 4f * s.hopM * u * (1f - u); if (u >= 1f) hopT = -1f; }
            else Lift = 0f;
            if (climb != null || exiting) airT = 0f; // 2f: on a climb the walker is held off the ground: that is no fall (the way out ended with a 'landing', his hips 17 cm down in one frame with a foot still stepping up)
            if (act) { act.NoJump = climb != null || exiting || OnHands; if (act.Jumps != jumpsSeen) { jumpsSeen = act.Jumps; jumpT = 0f; jumpFrom = Walker.transform.position.y; } } // ANIM-3: the game's jump (MoveAct throws the walker up)
            bool jumped = jumpT >= 0f; if (jumpT >= 0f) { jumpT += dt; if ((Walker.Grounded && jumpT > 0.12f) || climb != null || jumpT > 3f) jumpT = -1f; }
            falling = !Dead && (hopT >= 0f || jumpT >= 0f || airT > s.fallAfterS);
            float wy9 = Walker.transform.position.y; if (wasFalling && !falling) landT = Time.time; if (falling) airTop = wasFalling ? Mathf.Max(airTop, wy9) : wy9;
            // ANIM-3 (director 12-23: the jump clip and the body are not in sync): the landing clip is a jump down off a ledge, its body goes 0.5 m under its start: after a 0.5 m jump he stood to the shins in the ground for 0.4 s. A drop under landFromM has no landing clip: he unfolds from the fall pose to the idle or the walk
            if (wasFalling && !falling && !Dead && airTop - wy9 >= s.landFromM && (!jumped || jumpFrom - wy9 >= s.landJumpM) /* a jump on level ground, 1 m high, has none either */) landUntil = Time.time + Mathf.Min(0.45f, Len("jump down") * 0.6f);

            // ---- stride ----
            if (moving)
            {
                var local = Quaternion.Euler(0f, -BodyYaw, 0f) * v; var want = new Vector2(local.x, local.z).normalized;
                float a = 1f - Mathf.Exp(-dt / Mathf.Max(0.01f, s.dirSmoothS));
                float ang = Mathf.LerpAngle(Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg, Mathf.Atan2(want.x, want.y) * Mathf.Rad2Deg, a) * Mathf.Deg2Rad; // by angle: a blend of two opposite ways would never turn round
                dir = new Vector2(Mathf.Sin(ang), Mathf.Cos(ang));
            }
            DirDeg = Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg;
            { // it waits till his arms have hung for 0.5 s, then comes in over 0.4 s: straight off a climb the arms hang for a moment only, and the plain set coming in through the climb's last blend moved a knee 51 cm in a frame
                bool hang = PlainWalkOn && s.plainClips && !Crouched && Kept && relaxW > 0.99f && study == null && !exiting; plainHold = hang ? plainHold + Time.deltaTime : 0f;
                plainT = Mathf.MoveTowards(plainT, hang && plainHold > 0.5f ? 1f : 0f, Time.deltaTime / (hang ? 0.4f : 0.2f)); PlainW = Mathf.SmoothStep(0f, 1f, plainT) * s.plainWalk; emptyW = Mathf.MoveTowards(emptyW, HandHolds ? 0f : 1f, Time.deltaTime / 0.3f); } // WALK-UNARMED-1: his arms hang (the rifle is on his back): the plain walk, not the rifle set's turned stance
            float gaitWant = Crouched ? 0f : s.GaitFor(Speed, DirDeg, PlainW);
            gaitNow = Mathf.Lerp(gaitNow, gaitWant, 1f - Mathf.Exp(-dt / Mathf.Max(0.01f, s.gaitSmoothS))); Gait = gaitNow;
            Natural = s.Natural(Crouched ? 3f : gaitNow, DirDeg, PlainW);
            Rate = moving && Natural > 0.05f ? Mathf.Clamp(Speed / Natural, s.minRate, s.maxRate) : 1f;
            Anim.SetFloat(pDirX, dir.x); Anim.SetFloat(pDirY, dir.y); Anim.SetFloat(pGait, gaitNow); Anim.SetFloat(pRate, Rate); if (s.plainClips) Anim.SetFloat(pPlain, PlainW);

            // ---- the state ----
            if (jumpSlow && (State != "JumpUp" || study != null || jumpT < 0f)) { jumpSlow = false; if (climb == null) Anim.speed = 1f; }
            if (!Dead && !rolling && study == null && !(relT < relDur))
            {
                if (hopT >= 0f) Go(hopT < Mathf.Min(s.hopS * 0.4f, Len("jump up")) ? "JumpUp" : "Fall", 0.1f);
                else if (jumpT >= 0f && jumpT < Mathf.Min(Mathf.Max(s.jumpUpS, act ? act.JumpRiseS * s.jumpUpShare : 0f), Len("jump up"))) { if (State != "JumpUp") { jumpSlow = true; Anim.speed = Mathf.Clamp((Len("jump up") - s.jumpFromS) / Mathf.Max(0.05f, Mathf.Max(s.jumpUpS, act ? act.JumpRiseS * s.jumpUpShare : 0f)), 0.4f, 1f); /* his legs come up as long as he rises */ Go("JumpUp", s.jumpFadeS, true, s.jumpFromS / Anim.speed /* the animator counts in slowed seconds */); } } // ANIM-6: from its push-off: MoveAct throws him up in the frame of the key, and the clip still crouched for the jump
                else if (falling) Go("Fall", jumpT >= 0f && act ? Mathf.Max(0.15f, act.JumpRiseS * s.jumpFoldShare) : 0.15f);
                else if (Time.time < landUntil && !(moving && Time.time > landUntil - 0.2f)) Go("Land", 0.06f);
                else if (moving) Go(Crouched ? "CrouchMove" : "Move", State == "Fall" ? s.landFadeS : s.fadeS);
                else if (turnT >= 0f) { Go((Crouched ? "CrouchTurn " : "Turn ") + (turnSign < 0 ? "L" : "R"), 0.1f, restartTurn); restartTurn = false; }
                else Go(Crouched ? "CrouchIdle" : "Idle", State == "Fall" ? s.landFadeS : s.fadeS);
            }

            // ---- aim ----
            ActStep(dt); AimW = Mathf.MoveTowards(AimW, Aiming && Acting == ArmAct.None && !Dead && !AimLocked ? 1f : 0f, dt / Mathf.Max(0.02f, reachT >= 0f && !tookIt ? Mathf.Max(s.aimS, s.reachAimS * 0.5f * reachFar) : s.aimS)); // ANIM-5: his hand is still on its way to the rifle: the aim comes with it (a hand went 19 cm in a frame)
            Anim.SetFloat(pAim, AimW);
            string wantAim = Crouched ? "CrouchAim" : "Aim";
            if (aimState != wantAim) { aimState = wantAim; Anim.CrossFadeInFixedTime(wantAim, 0.2f, 1); }
            bool legsOnly = State == "Move" || State == "CrouchMove" || State == "Fall" || State == "Land" || State == "JumpUp";
            HandsState(dt, moving);
            AimLayerW = (Dead ? 0f : AimW * (legsOnly ? s.aimLayer : 1f)) * (1f - HandsLayerW) * (1f - relaxW) /* he aims once he has it */;
            hopArmW = Mathf.MoveTowards(hopArmW, climb != null && climb.name == "climb hop" && RifleOn && !Dead ? s.ledge.hopArms : 0f, dt / 0.12f); AimLayerW = Mathf.Max(AimLayerW, hopArmW); /* ANIM-3: on the low hop his arms keep the rifle (the clip throws both arms over his head) */
            Anim.SetLayerWeight(1, AimLayerW);

            // ---- fingers: the right hand grips while it holds the rifle; the left while it is held on the fore-end; else relaxed ----
            float gs = dt / Mathf.Max(0.02f, s.gripS);
            gripR = Mathf.MoveTowards(gripR, RifleOn && !Dead && stowW < 0.3f && (study == null || exiting) ? 1f : 0f, gs); gripL = Mathf.MoveTowards(gripL, RifleOn && !Dead && stowW < 0.3f && (study == null || exiting) && (!busy || (rolling && !rollMirror && s.rollLeftHand > 0.5f)) && s.leftHand > 0.5f && !(actKind == ArmAct.Inject && !actOut && actU < s.act.beltOff) && actClipW < 0.3f ? 1f : 0f, gs);
            if (layerL >= 0) { Anim.SetFloat(pGripL, gripL); Anim.SetLayerWeight(layerL, s.handPose * (1f - HandsLayerW)); }
            if (layerR >= 0) { Anim.SetFloat(pGripR, gripR); Anim.SetLayerWeight(layerR, s.handPose * (1f - HandsLayerW)); }

            // ---- height: the capsule snaps up a step; the body follows it softly ----
            float wy = Walker.transform.position.y;
            if (!haveY) { smoothY = lastWy = wy; haveY = true; }
            // LEG-RIVER-2: how far over or under his place he was drawn in the frame before
            float drawnOver = Mathf.Clamp(smoothY - lastWy, -0.3f, 0.3f);
            lastWy = wy;
            smoothY = Mathf.Lerp(smoothY, wy, 1f - Mathf.Exp(-dt / Mathf.Max(0.005f, s.ySmoothS)));
            if (busy || jumpT >= 0f || hopT >= 0f) smoothY = wy;
            // off the ground without a jump (a steep slide): what was left goes back at 2 m/s, not in one frame (his body went down 38 to 42 cm in it)
            else if (!OnGround) smoothY = wy + Mathf.MoveTowards(drawnOver, 0f, 2f * dt);
            smoothY = Mathf.Clamp(smoothY, wy - 0.3f, wy + 0.3f);
            transform.localPosition = new Vector3(0f, smoothY - wy + Lift, 0f);
        }

        // SLEEPER-1 (the red line 'the rifle while walking and aiming'): the walk clips swing his hips, and the chest, both arms and the
        // rifle with them: 4 to 24 deg to the left once a step. While he aims and walks the chest is turned back about the up axis, so
        // the rifle keeps the line it has when he stands and aims (that standing line is remembered, so nothing jumps as he sets off)
        // AIM-LINE-1: the hold is whole from the first frame he moves. It starts from the line the rifle had in the frame before, and eases to the standing line
        // over 0.2 s, so nothing jumps (it used to fade in over those 0.2 s, and the walk's first swing got through: 13 deg)
        float aimKeepW, aimStandErr, aimFrom, aimFromT = 9f, aimShownYaw; bool aimShown, aimMoved; public float AimKeepDeg { get; private set; }
        void AimKeep(float aimYaw)
        {
            var s = Settings; float dt = Time.deltaTime; AimKeepDeg = 0f;
            bool can = s.aimKeep > 0f && AimW > 0.99f && stowW <= 0f && relaxW <= 0f && reachT < 0f && HandsLayerW <= 0f && haveHandR && handR && chestB;
            if (!can) { aimKeepW = 0f; aimShown = aimMoved = false; return; }
            var f = handR.rotation * s.gripRot * Vector3.forward; f.y = 0f; if (f.sqrMagnitude < 0.04f) return;
            float err = Mathf.DeltaAngle(aimYaw, Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg); bool mv = State == "Move" || State == "CrouchMove" || turnT >= 0f /* TURN-AIM: a turn step swings his chest too: the rifle went 15 to 18 deg off the view in it */;
            if (!mv && aimKeepW <= 0f && turnT < 0f) aimStandErr = Mathf.Clamp(Mathf.Lerp(aimStandErr, err, 1f - Mathf.Exp(-dt / 0.15f)), -10f, 10f);
            if (mv && !aimMoved) { aimFrom = aimShown ? Mathf.DeltaAngle(aimYaw, aimShownYaw) : err; aimFromT = 0f; } aimMoved = mv; aimFromT += dt;
            aimKeepW = mv ? 1f : Mathf.MoveTowards(aimKeepW, 0f, dt / 0.2f);
            float line = Mathf.LerpAngle(aimFrom, aimStandErr, Mathf.SmoothStep(0f, 1f, aimFromT / 0.2f));
            float corr = Mathf.Clamp(Mathf.DeltaAngle(err, line), -35f, 35f) * Mathf.SmoothStep(0f, 1f, aimKeepW) * s.aimKeep;
            aimShown = true; aimShownYaw = aimYaw + err + corr;
            if (Mathf.Abs(corr) < 0.01f) return;
            chestB.rotation = Quaternion.AngleAxis(corr, Vector3.up) * chestB.rotation; AimKeepDeg = corr;
        }

        void LateUpdate()
        {
            if (!Anim || Settings == null) return;
            if (handL && loL && loR && toeL && toeR) { tr0 = $"raw handL {V(handL.position)} kneeL {V(loL.position)} kneeR {V(loR.position)} toeL {V(toeL.position)} toeR {V(toeR.position)} hips {V(hips.position)}"; }
            var s = Settings; bool busy = MoveAct.Busy; bool off = Dead || busy || (study != null && !exiting); PitchApplied = 0f;
            if (rolling) transform.rotation = Quaternion.Euler(0f, RollFacing(), 0f); // after MoveAct tipped the body: the clip does the rolling
            if (!off) HandsTilt(); else handsTiltDeg = 0f;
            ActHips(); Feet(off || falling || hopT >= 0f || !OnGround || (HandsLayerW > 0f && (limbFeet || limbFeetW > 0.5f)));
            if (!off) HandsLimbs();
            // ANIM-1o: after a climb the torso's bend to the view comes back over 0.25 s (it came back whole in the first frame of the last blend, of a cut and of a let-go: the hands jumped 10 to 17 cm)
            if (study != null && !exiting) { bendW = 0f; sinceClimb = 0f; bendOut = Mathf.MoveTowards(bendOut, 0f, Time.deltaTime / 0.25f); float bo = Mathf.SmoothStep(0f, 1f, bendOut); if (bo > 0f) Bends(bentYaw * bo, bentPitch * bo, bentRight); /* ANIM-6: and it goes the same way as a climb begins (it was dropped whole: his chest turned 14 deg over his hips in one frame) */ } else if (TurningTo) bendW = Mathf.MoveTowards(bendW, 0f, Time.deltaTime / 0.15f); /* he looks at the wall, not back over his shoulder at the aim */ else { bendW = Mathf.MoveTowards(bendW, 1f, Time.deltaTime / 0.25f); sinceClimb += Time.deltaTime; }
            if (!off)
            {
                float aimYaw = Cam ? Cam.Yaw : BodyYaw; float bw = Mathf.SmoothStep(0f, 1f, bendW) * (1f - Mathf.SmoothStep(0f, 1f, HandsLayerW)) * (1f - ChopW); // ANIM-2d: on his hands the torso does not bend to the view; AXE-MIX: nor in a chop (the clip has his back)
                float pitch = (Cam ? Cam.Pitch : 0f) * Mathf.Lerp(s.pitchRelaxed, 1f, AimW) * (FaceAim ? 1f : AimW) * bw;
                float follow = Twist * s.twistShare * Mathf.Lerp(s.twistRelaxed, 1f, AimW); // RMB up: the torso does not follow the camera
                float yaw = (follow + Mathf.Lerp(RifleOn ? s.restYawFix * s.restYawShare * (1f - PlainW) /* WALK-UNARMED-1: that turn squares the rifle in his hands; with his arms hanging in the plain set it turned his chest 13 deg to the right */ : 0f, s.aimYawFix, AimW)) * bw;
                var right = Quaternion.Euler(0f, BodyYaw + follow, 0f) * Vector3.right; PitchApplied = pitch;
                Bends(yaw, pitch, right); bentYaw = yaw; bentPitch = pitch; bentRight = right; bendOut = 1f;
                AimKeep(aimYaw);
            }
            Hunch(off);
            RifleArms(); OffFace(armR, foreR, handR);
            if (Rifle)
            {
                if (Rifle.gameObject.activeSelf != RifleOn) Rifle.gameObject.SetActive(RifleOn);
                if (dropT >= 0f)
                {
                    float dt = Time.deltaTime; dropT += dt; float floor = GroundAt(dropPos.x, dropPos.z, dropPos.y + 0.3f) + 0.03f;
                    if (dropPos.y > floor) { dropVel.y -= 9.81f * dt; dropPos += dropVel * dt; dropRot = Quaternion.Slerp(dropRot, dropTo, 1f - Mathf.Exp(-dt / 0.12f)); }
                    if (dropPos.y <= floor) { dropPos.y = floor; dropVel = Vector3.zero; dropRot = Quaternion.Slerp(dropRot, dropTo, 1f - Mathf.Exp(-dt / 0.05f)); }
                    Rifle.SetPositionAndRotation(dropPos, dropRot);
                }
                else if (handR)
                {
                    climbW = Mathf.MoveTowards(climbW, climb != null ? 1f : 0f, Time.deltaTime / Mathf.Max(0.02f, s.climbBlendS));
                    climbRate = relT < relDur ? 0.02f /* ANIM-3: in a let-go the clip he leaves stands still: it went on turning him round, and where its turn passed half a circle from the fall pose the blended hips flipped side in one frame (a hand 94 cm) */ : ClimbJoining || exiting ? Mathf.MoveTowards(climbRate, Mathf.Clamp(s.climbJoinRate, 0.02f, 1f), Time.deltaTime / 0.08f) : Mathf.MoveTowards(climbRate, 1f, Time.deltaTime / Mathf.Max(0.02f, s.climbJoinBackS)); Anim.SetFloat(pClimbRate, climbRate);
                    if (endOff != Vector3.zero && climb == null && !exiting) { lockL.MinToe = lockR.MinToe = 1f; // the body is not on the walker yet: the foot lock must not learn its lowest toe from here (ANIM-1m: it did after a let-go, and held nothing for the next 20 s)
                        endOff *= Mathf.Exp(-Time.deltaTime / Mathf.Max(0.06f, endTau)); if (endOff.sqrMagnitude < 1e-8f) endOff = Vector3.zero; transform.position = Walker.transform.position + endOff; }
                    if (relT < relDur) { lockL.MinToe = lockR.MinToe = 1f; relT += Time.deltaTime; float ur = Mathf.Clamp01(relT / relDur); transform.localPosition = Vector3.zero; if (ur < 1f) { transform.rotation = Quaternion.Slerp(relRot, transform.rotation, ur); if (relHip && hips) { float cor = Mathf.DeltaAngle(HipYaw(), Mathf.LerpAngle(relHip0, relHip1, ur)); transform.rotation = Quaternion.Euler(0f, cor * (1f - Mathf.SmoothStep(0f, 1f, (ur - 0.65f) / 0.35f) * Mathf.InverseLerp(60f, 20f, Mathf.Abs(cor)) /* handed over only once the blend itself is near: at half a turn off its side flips (a hand 83 cm off face 65) */), 0f) * transform.rotation; } } /* ANIM-3: straight in time, like the animator's own blend and like the exit (eased, the body's turn and the pose's turn disagreed in the middle: hands 21 to 29 cm a frame after a let-go) */ if (ur < 1f && hips) transform.position += (Walker.transform.position + Vector3.up * s.idleHips.y + relP * (1f - Mathf.SmoothStep(0f, 1f, ur)) - hips.position) * (relEase ? 1f - Mathf.SmoothStep(0f, 1f, ur) : 1f - ur * ur * ur); /* ANIM-3: 1 - ur^3 is still 0.19 on the last frame: on the dropped climb-down what was left of the hold went in that one frame (hips 14 to 25 cm), so that one eases to nothing; in a real fall the eased one was worse (a hand 31.9 cm at the 3.2 m edge), so the let-go keeps the old curve */ } // the hips go on a line from where he let go to over the walker, while the pose changes under them
                    if (exiting)
                    {   // the crossfade to the idle is linear in time, so the body is carried linearly with it: the pose's hips stay where they are
                        exitT += Time.deltaTime; float u = Mathf.Clamp01(exitT / exitDur);
                        transform.SetPositionAndRotation(Vector3.Lerp(exitFrom, exitTo, u), Quaternion.Slerp(exitRotFrom, exitRotTo, u)); // straight in time, like the animator's own blend (ANIM-1m tried easing it: the two then disagree and the legs jump 18 cm)
                        if (exitTurn && hips && u < 1f) { float cor = Mathf.DeltaAngle(HipYaw(), Mathf.LerpAngle(exitHip0, exitYaw + s.idleHipYaw, u)); transform.rotation = Quaternion.Euler(0f, cor * (1f - Mathf.SmoothStep(0f, 1f, (u - 0.75f) / 0.25f)), 0f) * transform.rotation; }
                        if (hips)
                        {   // the body turns while the pose's own turn blends out, which swings the hips on an arc: they are held on the straight line from where they were to over the end place
                            var want = Vector3.Lerp(exitHips, exitTo + exitRotTo * s.idleHips, u * u * (3f - 2f * u)); var fix = want - hips.position; fix.y = 0f; transform.position += fix; // the line ends where the idle has its hips, so nothing is left to let go of at the end
                            // the legs straighten on their own curve while the body is carried on a straight one: the lower toe is kept on the surface he ends on (not when a foot began well under it, as on the box)
                            float low = Mathf.Min(toeL ? toeL.position.y : 9f, toeR ? toeR.position.y : 9f) - exitTo.y;
                            if (exitT <= Time.deltaTime * 1.5f) exitFloor = low > -0.12f;
                            if (exitFloor && low < -0.03f) transform.position += Vector3.up * (-0.03f - low) * (1f - u * u * u) * Mathf.Clamp01(exitT / 0.1f); /* ANIM-3: it comes in over 0.1 s (whole in the first frame it threw his hands 17 cm on a top tilted 10 deg sideways: the lower toe there is under the place he ends on) */
                        }
                        if (u >= 1f) { exiting = false; study = null; endOff = transform.position - Walker.transform.position; if (endOff.magnitude > 1.2f) endOff = Vector3.zero; endTau = 0.06f + endOff.magnitude * 0.35f; /* 2c: up to 1.2 m is eased away, the bigger the slower (over 30 cm was dropped whole in one frame: 41 cm on a rock) */ Snap(exitYaw); handsWait = !handsTopOut; handsTopOut = false; faceHold = true; holdCam = Cam ? Cam.Yaw : exitYaw; } // he keeps the facing he ended with till the player aims, moves or turns the camera
                    }
                    if (climb != null)
                    {
                        var st = Anim.GetCurrentAnimatorStateInfo(0); bool on = st.IsName("C:" + climb.name) && !Anim.IsInTransition(0); float nt = on ? st.normalizedTime : 0f; ClimbClipS = nt * climb.length;
                        HoldTick(); var hold = climb.loop ? climbAt + Vector3.up * (climb.rise * Mathf.Floor(nt)) : climbAt;
                        if (shiftTot != Vector3.zero) { shiftNow = shiftTot * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(shiftA, shiftB, shiftClip ? ClimbClipS : ClimbTime)); /* ANIM-3: a clip played faster takes its shift on the clip's own time (at 1.5 the shift came late: on a 1.6 m block his toes went 0.5 m under the floor and came back) */ hold += shiftNow; }
                        var holdRot = climbRot;
                        float ui = 1f;
                        if (inDur > 0f && inT < inDur) { inT += Time.deltaTime; ui = Mathf.Clamp01(inT / inDur); hold = Vector3.Lerp(inFrom + brakeV * brakeS * (1f - Mathf.Exp(-inT / brakeS)), hold, ui); holdRot = Quaternion.Slerp(inRotFrom, climbRot, ui); }
                        transform.position = hold; transform.rotation = holdRot;
                        if (noSpin && ui < 1f) transform.rotation = Quaternion.Euler(0f, Mathf.DeltaAngle(HipYaw(), Mathf.LerpAngle(hipY0, hipY1, ui)) * (1f - Mathf.SmoothStep(0f, 1f, (ui - 0.5f) / 0.5f)), 0f) * holdRot;
                        if (joinLine && ui < 1f && hips) { var fix = Vector3.Lerp(joinH0, joinH1, noSpin ? 1f - (1f - ui) * (1f - ui) * (1f - ui) : ui) - hips.position; if (noSpin) { var o = joinH1 - joinH0; o.y = 0f; fix += o.normalized * (0.8f * ui * (1f - ui)); } /* a little further out on the way, clear of the edge */ fix.y = noSpin ? (joinH0.y - hips.position.y) * (1f - ui * Mathf.Sqrt(ui)) : 0f; transform.position += fix * (1f - ui * ui * ui); }
                        if (spinDeg != 0f && hips)
                        {   // the turn in the air: about the upright through where the hips were when it began (a fixed line: once landed, nothing moves)
                            float su = Mathf.InverseLerp(spinA, spinB, ClimbClipS);
                            if (su > 0f) { if (!spinHave) { spinHave = true; spinPivot = hips.position; } transform.RotateAround(spinPivot, Vector3.up, spinDeg * Mathf.SmoothStep(0f, 1f, su)); }
                        }
                        if (on && (climb.loop ? nt >= climbLoops - climbCut / climb.length : nt * climb.length >= climb.length * 0.995f - climbCut)) ClimbDone = true;
                    }
                    LandFloor(); FloorHips(); LegsIn(); if (loL && loR) tr1 = $"floorHips kneeL {V(loL.position)} kneeR {V(loR.position)}";
                    HandPlants(); if (handL) tr1 += $" plants handL {V(handL.position)}";
                    Pins(); if (loL && loR) tr1 += $" pins kneeL {V(loL.position)} kneeR {V(loR.position)} toeL {V(toeL.position)} toeR {V(toeR.position)} pinTo {V(pinL.To)} {V(pinR.To)} T {pinL.T:0.00}/{pinL.Dur:0.00} {pinR.T:0.00}/{pinR.Dur:0.00} ask {askL * 100f:0}/{askR * 100f:0}";
                    if (climb != null && ClimbFloor != null) { FloorFoot(pinL, upL, loL, ftL, toeL, hmL, true); FloorFoot(pinR, upR, loR, ftR, toeR, hmR, false); } else askL = askR = askVL = askVR = 0f;
                    LegsOut(); ActRifle(); NearWall();
                    if (climb != null || climbW > 0f) { if (gunBoxes == null) GunDepths(); ClimbRifle(); if (climb != null && RifleOn) GunDepths(); }
                    else Rifle.SetPositionAndRotation(handR.TransformPoint(s.gripPos), handR.rotation * s.gripRot);
                }
            }
            StowStep();
            Thumbs();
            ikW = Mathf.MoveTowards(ikW, (off && !(rolling && !Dead)) || !RifleOn || stowW > 0.2f ? 0f : s.leftHand * (rolling ? (rollMirror ? 0f : Mathf.Clamp01(s.rollLeftHand)) : 1f), Time.deltaTime / (sinceClimb < 0.8f || ownGo ? 0.5f : 0.2f)); // ANIM-1o: after a climb the left hand goes back to the fore-end slower and eased (it has a metre to go: 0.2 s straight was 25 cm in a frame)
            float ikAll = ikW; ikW *= (1f - ActEase) * (1f - actClipW); // ANIM-FOOD-1: his left hand is at something else
            if (Rifle && handL && armL && foreL && ikW > 0.001f)
            {
                var goal = Rifle.TransformPoint(s.leftPos + Vector3.down * s.leftDown); var rot = Rifle.rotation * s.leftRot;
                if (s.leftSocket && haveHandL)
                {
                    // ANIM-1d: the fore-end sits ON the palm. Palm up under the handguard, the fingers across and a little forward,
                    // the first knuckle just past the far side, so the fingers wrap up that side and the thumb lies on the near side.
                    float k = s.rifleLength / 0.9f; var up = Rifle.up;
                    var fT = Quaternion.AngleAxis(-(s.leftCup ? s.cupYaw : s.leftFingerYaw), up) * Rifle.right; var roll = Quaternion.AngleAxis(s.leftRoll, Rifle.forward);
                    rot = roll * Quaternion.LookRotation(fT, up) * Quaternion.Inverse(Quaternion.LookRotation(fingerL, palmL));
                    if (s.leftCup && haveFoldL)
                    {
                        // ANIM-1f: the U cup. The handguard's bottom face rests on the middle of the palm: the joint the fingers fold at
                        // (Art folds at the second finger joint) stands just outside the far face, so the fingers go up that side and
                        // the thumb, at the wrist end of the palm, goes up the near side.
                        var sock = Rifle.TransformPoint(new Vector3(0.023f + s.cupFoldOut, 0.0225f - s.cupUnder - s.leftDown, s.leftAlong) * k);
                        goal = sock - rot * Vector3.Scale(foldL, handL.lossyScale);
                    }
                    else
                    {
                        var sock = Rifle.TransformPoint(new Vector3(s.leftAcross, 0.0225f - s.leftGap - s.leftDown, s.leftAlong) * k);
                        goal = sock - rot * Vector3.Scale(knuckleL, handL.lossyScale);
                    }
                }
                TwoBone(armL, foreL, handL, Vector3.Lerp(handL.position, goal, sinceClimb < 0.8f ? Mathf.SmoothStep(0f, 1f, ikW) : ikW));
                if (s.leftSocket && s.elbowDown > 0f)
                {
                    // the elbow under the gun: the arm is swung about the shoulder-wrist line toward straight down
                    var ax = handL.position - armL.position; var el = foreL.position - armL.position;
                    if (ax.sqrMagnitude > 1e-6f) { ax.Normalize(); var e = Vector3.ProjectOnPlane(el, ax); var want = Vector3.ProjectOnPlane(s.leftCup ? Vector3.down : Vector3.down - transform.right * 0.2f, ax);
                        if (e.sqrMagnitude > 1e-6f && want.sqrMagnitude > 1e-6f) armL.rotation = Quaternion.AngleAxis(Vector3.SignedAngle(e, want, ax) * Mathf.Clamp01(s.elbowDown) * ikW, ax) * armL.rotation; }
                }
                handL.rotation = Quaternion.Slerp(handL.rotation, rot, ikW);
                PalmUpDeg = haveHandL ? Vector3.Angle(handL.rotation * palmL, Rifle.up) : -1f;
                LeftHandError = Vector3.Distance(handL.position, goal);
                // the left thumb up the side of the fore-end: on the side away from the fingers, pointing up the handguard
                // ANIM-1g: the cup's thumb is closed onto the near face: its base turns about the rifle's line until the tip is that far off the face
                if (s.leftCup && s.cupFingerUp > 0f && foldTL && distTL)
                {
                    // ANIM-1h: the finger block stands on the far face: its first standing bone is turned about the rifle's line until it runs straight up the face
                    var fd = Rifle.InverseTransformDirection(distTL.position - foldTL.position);
                    foldTL.rotation = Quaternion.AngleAxis((Mathf.Atan2(fd.x, fd.y) * Mathf.Rad2Deg + s.cupFingerIn) * Mathf.Clamp01(s.cupFingerUp) * gripL * ikW, Rifle.forward) * foldTL.rotation;
                }
                if (s.leftCup && s.cupThumb > 0f && thL[0] && tipThumbL)
                {
                    // the nearest thumb bone point beside the handguard (not only the tip: the thumb is bent) ends cupThumbOff off the face
                    float kk = s.rifleLength / 0.9f, xT = -(0.023f * kk + s.cupThumbOff), y0 = 0.0225f * kk, y1 = y0 + 0.05f * kk;
                    // each thumb joint in turn (base, then the two after it) turns about the rifle's line until what hangs from it lies on the face
                    float From(int i0) { float m = -9f; for (int i = i0; i < 3; i++) { var pa = Rifle.InverseTransformPoint(thL[i].position); var pb = Rifle.InverseTransformPoint((i < 2 ? thL[i + 1] : tipThumbL).position); for (int j = i == i0 ? 1 : 0; j <= 4; j++) { var q = Vector3.Lerp(pa, pb, j / 4f); if (q.y > y0 + 0.004f && q.y < y1 + 0.03f) m = Mathf.Max(m, q.x); } } return m; }
                    float share = Mathf.Clamp01(s.cupThumb) * gripL * ikW;
                    for (int jn = 0; jn < 3; jn++)
                    {
                        if (!thL[jn] || (jn > 0 && s.cupThumbJoints < 0.5f)) break;
                        var keep = thL[jn].rotation; float lo = 0f, hi = 0f;
                        if (From(jn) < xT)
                        {
                            for (int i = 0; i < 14; i++) { hi += 8f; thL[jn].rotation = Quaternion.AngleAxis(-hi, Rifle.forward) * keep; if (From(jn) >= xT) break; lo = hi; }
                            for (int i = 0; i < 8; i++) { float mid = (lo + hi) * 0.5f; thL[jn].rotation = Quaternion.AngleAxis(-mid, Rifle.forward) * keep; if (From(jn) >= xT) hi = mid; else lo = mid; }
                        }
                        thL[jn].rotation = Quaternion.AngleAxis(-lo * share, Rifle.forward) * keep;
                    }
                }
                if (s.leftThumbUp > 0f && !s.leftCup && thL[0] && tipThumbL && tipIndexL)
                {
                    var k = s.rifleLength / 0.9f; var tp = Rifle.InverseTransformPoint(thL[0].position); float side = Rifle.InverseTransformPoint(tipIndexL.position).x > 0f ? -1f : 1f;
                    var aim = Rifle.TransformPoint(new Vector3(side * 0.037f * k, 0.058f * k, tp.z + 0.055f)); // on the side face, under the top edge, pointing up the handguard
                    var q = Quaternion.FromToRotation(tipThumbL.position - thL[0].position, aim - thL[0].position);
                    thL[0].rotation = Quaternion.Slerp(Quaternion.identity, q, Mathf.Clamp01(s.leftThumbUp) * gripL * ikW) * thL[0].rotation;
                }
            }
            else LeftHandError = dropT >= 0f ? 0f : Rifle && handL ? Vector3.Distance(handL.position, Rifle.TransformPoint(s.leftPos + Vector3.down * s.leftDown)) : 0f;
            ikW = ikAll; ActLeft();
            if (Meter != null && MeterGround != null) { var f = Walker.Controller.velocity; f.y = 0f; if (f.sqrMagnitude > 1e-4f) Meter.Forward = f; Meter.Sample(MeterGround, Time.deltaTime); }
            OffFace(armL, foreL, handL); CamStep(); AfterPose?.Invoke(); RifleTaken();
        }

        // Art's thumb joints, set on the bones (Humanoid gives the two outer thumb joints one axis each and misses the pose)
        void Thumbs()
        {
            var s = Settings; float w = Mathf.Clamp01(s.thumbDirect * s.handPose); if (w <= 0f) return;
            void Hand(Transform[] b, Quaternion[] relax, Quaternion[] grip, float g) { if (relax.Length < 3 || grip.Length < 3) return; for (int i = 0; i < 3; i++) if (b[i]) b[i].localRotation = Quaternion.Slerp(b[i].localRotation, Quaternion.Slerp(relax[i], grip[i], g), w); }
            Hand(thL, s.thumbRelaxL, s.thumbGripL, gripL); Hand(thR, s.thumbRelaxR, s.thumbGripR, gripR);
        }

        // ANIM-1c: the planted-foot lock (the old BodyRig's rule: a toe that is low and slow stays where it came down, in the world,
        // till it lifts or the clip pulls away) and the ground under each foot (a step, a slope: the foot stands on its own ground,
        // the hips drop so the lower foot reaches). After the Animator, on the bones, by the two-bone IK.
        void Feet(bool off)
        {
            var s = Settings; float dt = Time.deltaTime;
            feetW = Mathf.MoveTowards(feetW, off ? 0f : 1f, dt / 0.15f);
            if (!upL || !loL || !ftL || !upR || !loR || !ftR || !hips) return;
            if (feetW <= 0f) { lockL.Planted = lockR.Planted = false; lockL.HavePrev = lockR.HavePrev = false; lockL.W = lockR.W = 0f; hip = 0f; HipDrop = 0f; return; }
            float bodyY = transform.position.y - Lift;
            Vector3 pl = ftL.position, pr = ftR.position; Quaternion rl = ftL.rotation, rr = ftR.rotation;
            Vector3 ol = s.lockFeet ? Lock(ref lockL, toeL.position, bodyY, dt) : Vector3.zero, orr = s.lockFeet ? Lock(ref lockR, toeR.position, bodyY, dt) : Vector3.zero;
            if (!s.lockFeet) { lockL.Planted = lockR.Planted = false; }
            Vector3 tl = toeL.position + ol, tr = toeR.position + orr;
            float gl = bodyY, gr = bodyY;
            bool wallL = false, wallR = false; if (s.groundFeet) { gl = FootGround(tl, bodyY, out wallL); gr = FootGround(tr, bodyY, out wallR); }
            float hipWant = s.groundFeet ? Mathf.Clamp(bodyY - Mathf.Min(gl, gr), 0f, s.maxHipDrop) : 0f;
            // LEG-RIVER-2: walking up a bank the front foot stands up to 35 cm higher, and the hips went DOWN for the back foot: his knee came over his hips.
            // From StepHigh on the hips go up with the front foot instead, at most HipsUp over where the clip has them; the back leg stretches down after its ground
            float stepUp = s.groundFeet && Walker.Move.sqrMagnitude > 0.01f ? Mathf.Clamp(Mathf.Max(gl, gr) - bodyY, 0f, 0.35f) - StepHigh : 0f;
            float backFoot = hipWant;
            if (stepUp > 0f) hipWant = Mathf.Max(hipWant - stepUp, -HipsUp);
            hip = Mathf.Lerp(hip, hipWant, 1f - Mathf.Exp(-dt / Mathf.Max(0.01f, KneeReach != null && KneeReach() ? s.kneeHipS : s.hipDampS))); HipDrop = hip;
            hips.position += Vector3.down * hip * feetW;
            // a foot goes up onto its step in full, down only as far as the hips let it (the trailing foot on a stair pushes off, it does not reach back down)
            // 2f: the foot's way up onto its ground and its way back out of a wall are eased (footRiseMs): the ground under a toe that swings over the side of a rock is 40 cm higher from one frame to the next
            float step = s.footRiseMs > 0f ? s.footRiseMs * dt : 9f; if (Time.frameCount != feetFrame + 1) { step = 9f; footOutL = footOutR = Vector3.zero; } /* the first frame his feet are set again (after a climb): no easing from where they were before it */ feetFrame = Time.frameCount;
            float footLow = -(stepUp > 0f ? Mathf.Max(hip, backFoot) : Mathf.Max(hip, 0f)) - 0.04f;
            footUpL = Mathf.MoveTowards(footUpL, Mathf.Clamp(gl - bodyY, footLow, 0.35f), step);
            footUpR = Mathf.MoveTowards(footUpR, Mathf.Clamp(gr - bodyY, footLow, 0.35f), step);
            bool walls = s.groundFeet && s.footWallDeg > 0f, walked = Walker.Move.sqrMagnitude > 0.01f; /* only while he is walked: a foot that stands (after a climb down, toes at the wall) is not slid over the ground */ if (walls && !walked) goto feetPlace; /* asked for every toe: a toe well inside a steep side has no top over it within the ground ray's reach, so the ground under it reads as plain ground */ footOutL = Vector3.MoveTowards(footOutL, walls ? OutOfWall(upL, tl + Vector3.up * footUpL) : Vector3.zero, step); footOutR = Vector3.MoveTowards(footOutR, walls ? OutOfWall(upR, tr + Vector3.up * footUpR) : Vector3.zero, step);
            feetPlace:
            Place(upL, loL, ftL, pl + ol + footOutL + Vector3.up * footUpL, rl, lockL, bodyY, gl);
            Place(upR, loR, ftR, pr + orr + footOutR + Vector3.up * footUpR, rr, lockR, bodyY, gr);
        }
        const float StepHigh = 0.12f;
        const float HipsUp = 0.12f;
        float footUpL, footUpR; Vector3 footOutL, footOutR; int feetFrame = -9;
        // 2f: the ground a foot may stand on. A face steeper than footWallDeg, or a top more than a step over his feet, is a wall: the foot is not lifted onto it (W held into a rock: the toe went 40 cm up its side in a frame and stood inside it)
        float FootGround(Vector3 toe, float bodyY, out bool wall)
        {
            wall = false; float g = Ground != null ? Ground(toe.x, toe.z) : Walker.transform.position.y; Vector3 nrm = Vector3.up; bool col = false;
            int n = Physics.RaycastNonAlloc(new Vector3(toe.x, bodyY + 0.6f, toe.z), Vector3.down, hits, 1.6f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) { var c = hits[i].collider; if (!c || c.transform.IsChildOf(Walker.transform)) continue; if (hits[i].point.y > g) { g = hits[i].point.y; nrm = hits[i].normal; col = true; } }
            var s = Settings; if (col && s.footWallDeg > 0f && Vector3.Angle(nrm, Vector3.up) > s.footWallDeg /* by its angle only: a top over his feet is his ground in the last blend of a climb, as before */) { wall = true; return bodyY; }
            return g;
        }
        // how far the toe has to come back toward his hip to be outside the wall it is in (level, along the line from the hip joint)
        Vector3 OutOfWall(Transform up, Vector3 toe)
        {
            var o = up.position; o.y = toe.y + 0.06f; var d = toe - o; d.y = 0f; float len = d.magnitude; if (len < 0.02f) return Vector3.zero; d /= len; const float keep = 0.07f;
            int n = Physics.RaycastNonAlloc(o, d, hits, len + keep, ~0, QueryTriggerInteraction.Ignore); float near = 9f;
            for (int i = 0; i < n; i++) { var c = hits[i].collider; if (!c || c.transform.IsChildOf(Walker.transform)) continue; if (Vector3.Angle(hits[i].normal, Vector3.up) <= Settings.footWallDeg) continue; /* ground that rises in front of the toe is not a wall */ near = Mathf.Min(near, hits[i].distance); }
            return near > len + keep ? Vector3.zero : -d * Mathf.Min(len, len + keep - near);
        }
        void Place(Transform up, Transform lo, Transform foot, Vector3 goal, Quaternion rot, FootLock k, float bodyY, float g)
        {
            var s = Settings; var now = foot.position;
            TwoBone(up, lo, foot, Vector3.Lerp(now, goal, feetW));
            // the sole tilts to the slope while the foot is down (not across a step's edge)
            var q = Quaternion.identity;
            if (s.groundFeet && s.footTilt > 0f)
            {
                var f = transform.forward; var r = transform.right; const float d = 0.1f; var p = foot.position; float top = bodyY + 0.6f;
                float a = GroundAt(p.x + f.x * d, p.z + f.z * d, top), b = GroundAt(p.x - f.x * d, p.z - f.z * d, top), c = GroundAt(p.x + r.x * d, p.z + r.z * d, top), e = GroundAt(p.x - r.x * d, p.z - r.z * d, top);
                if (Mathf.Abs(a - b) < 0.14f && Mathf.Abs(c - e) < 0.14f)
                {
                    var n = Vector3.Cross(f * (2f * d) + Vector3.up * (a - b), r * (2f * d) + Vector3.up * (c - e)); if (n.y < 0f) n = -n;
                    float down = 1f - Mathf.Clamp01((foot.position.y - (g + (now.y - bodyY) * 0f) - 0.12f) / 0.1f);
                    q = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, n.normalized), s.footTilt * down * feetW);
                }
            }
            foot.rotation = q * rot;
        }
        // returns the offset (level) that keeps the toe where it came down
        Vector3 Lock(ref FootLock k, Vector3 toe, float bodyY, float dt)
        {
            var s = Settings; float h = toe.y - bodyY;
            k.MinToe = Mathf.Min(k.MinToe + dt * 0.02f, h);
            var v = k.HavePrev ? toe - k.Prev : Vector3.zero; v.y = 0f; k.Speed = dt > 0f ? v.magnitude / dt : 0f;
            k.Prev = toe; bool had = k.HavePrev; k.HavePrev = true;
            float loose = Crouched ? s.crouchLockLoose : 1f; // the crouch clips drag their feet: a wider rule holds them
            float slow = Mathf.Max(s.plantSpeedMin, s.plantSpeedShare * Speed) * loose; bool moving = Speed > 0.05f && had;
            bool low = h < k.MinToe + s.plantBand * loose, lowHeld = h < k.MinToe + s.plantBand * 1.6f * loose;
            LockFrames++;
            int mode = Crouched ? s.crouchRelease : 0; var wayV = Walker.Controller.velocity; wayV.y = 0f;
            float fwd = dt > 0f && wayV.sqrMagnitude > 1e-4f ? Vector3.Dot(v, wayV.normalized) / dt : 0f; bool swing = mode == 1 && fwd > s.crouchSwingShare * Speed; k.Sw = swing ? k.Sw + 1 : 0;
            if (!lowHeld) k.Pulled = false;
            // 2e: a foot let go because the clip pulled away is not planted again in the same stance (planted the next frame, it dropped the 25 cm it was easing back over: the toe went 25-32 cm in a frame up a 35-40 deg slope);
            // and a foot planted while it still eases back is planted where it is shown
            if (!k.Planted && moving && low && k.Speed < slow && !swing && !k.Pulled) { var shown = k.W > 0f ? k.Off * Mathf.SmoothStep(0f, 1f, k.W) : Vector3.zero; shown.y = 0f; k.Planted = true; k.Toe = toe + shown; k.W = 1f; }
            var pull = k.Toe - toe; pull.y = 0f;
            float reach = mode == 2 ? 0.45f : s.lockReleaseDist * (Crouched ? Mathf.Max(0.5f, s.crouchLockReach) : 1f);
            bool lifted = mode == 2 ? h >= k.MinToe + s.plantBand * 1.6f : !lowHeld, fast = mode != 2 && k.Speed > slow * 2.5f, swung = k.Sw >= 2;
            if (k.Planted && (!moving || lifted || fast || swung || pull.magnitude > reach))
            {
                if (pull.magnitude > reach) k.Pulled = true; else if (lifted) RelLift++; else if (swung) RelSwing++; else if (fast) RelFast++;
                k.Planted = false; k.Off = pull; k.W = 1f; Releases++; ReleaseJumpSum += pull.magnitude; ReleaseJumpMax = Mathf.Max(ReleaseJumpMax, pull.magnitude); if (pull.magnitude > reach) PullReleases++;
            }
            if (k.Planted) { LockedFrames++; return pull; }
            if (k.W <= 0f) return Vector3.zero;
            k.W = Mathf.MoveTowards(k.W, 0f, dt / Mathf.Max(0.01f, s.lockBlendOut));
            return k.Off * Mathf.SmoothStep(0f, 1f, k.W);
        }

        // analytic two-bone IK: the elbow keeps its own bend plane, the wrist goes to the target (or as far as the arm reaches)
        /// <summary>pole (ANIM-1m): the axis the joint bends about when the limb is nearly straight (a straight limb has no bend plane of its own: the knee flicked aside from one frame to the next)</summary>
        public static void TwoBone(Transform a, Transform b, Transform c, Vector3 target, Vector3? pole = null)
        {
            Vector3 ap = a.position, bp = b.position, cp = c.position;
            float ab = Vector3.Distance(ap, bp), bc = Vector3.Distance(bp, cp), ac = Vector3.Distance(ap, cp);
            float at = Mathf.Clamp(Vector3.Distance(ap, target), Mathf.Abs(ab - bc) + 1e-3f, ab + bc - 1e-3f);
            float Angle(float opp) => Mathf.Acos(Mathf.Clamp((ab * ab + bc * bc - opp * opp) / (2f * ab * bc), -1f, 1f)) * Mathf.Rad2Deg;
            var axis = Vector3.Cross(bp - ap, cp - bp);
            if (pole.HasValue && ab > 1e-4f && bc > 1e-4f) { float sin = axis.magnitude / (ab * bc); axis = Vector3.Lerp(pole.Value.normalized, axis.sqrMagnitude > 1e-10f ? axis.normalized : pole.Value.normalized, Mathf.Clamp01(sin / 0.3f)); }
            if (axis.sqrMagnitude < 1e-8f) axis = Vector3.Cross(target - ap, Vector3.up);
            if (axis.sqrMagnitude < 1e-8f) axis = Vector3.right;
            b.rotation = Quaternion.AngleAxis(Angle(ac) - Angle(at), axis.normalized) * b.rotation;
            var now = c.position - ap; var want = target - ap;
            if (now.sqrMagnitude > 1e-8f && want.sqrMagnitude > 1e-8f) a.rotation = Quaternion.FromToRotation(now, want) * a.rotation;
        }
    }
}
