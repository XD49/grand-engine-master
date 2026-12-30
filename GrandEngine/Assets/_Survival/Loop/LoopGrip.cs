using System.Collections.Generic;
using System.Reflection;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Hold;
using GE.Survival.One;
using UnityEngine;

namespace GE.Survival.Loop
{
    // HAND-HOLD (Lead 12-17): the hands hold what they hold. Visuals only: no timing, hit rule or hold physics changes here.
    //   The axe (Dig2Rig's grey "Pick", parented to the body root, posed body-local in Dig2Rig.LateUpdate) is moved after
    //   LoopSwing has posed the arms: its handle runs through the right fist (the knuckle row's across-the-palm line, thumb side
    //   to the head), so the arm swing carries it, overhead and sideways. Over the strike the wrist bends (up to wristMax) and
    //   the shoulder steers (up to steerMax) so the head comes to the aimed point at the hit; the wind-up cocks the head back.
    //   At rest it stays in the hand, head up, until Dig2Rig hangs it on the back (its own 1.5 s rule); between hand and back it
    //   eases over backBlendS (no pop).
    //   Held wood: the right arm reaches (two-bone IK) to the hold's grip point on the piece in the hand, the stick through
    //   the fist; a piece carried across the arms gets both forearms under it; a dragged trunk gets the right hand on its end.
    //   Bones are read through the humanoid Animator, so either body (plain or not) works; the grip frame comes from where the
    //   bones are (wrist, knuckles), not from any bone's local axes.
    [DefaultExecutionOrder(30100)] // after LoopSwing (30000) has posed the arms; Dig2Rig (-50) has posed its Pick before
    public sealed partial class LoopGrip : MonoBehaviour
    {
        [System.Serializable]
        public sealed class GripSettings
        {
            [Tooltip("The fist holds the handle this far from its butt, m (the Pick's handle is 0.9 m)")] public float gripAlong = 0.12f;
            [Tooltip("AXE-MIX, two hands: the left hand comes on and off the handle in this long, s; the sideways clip sweeps left to right, so the bit looks right")] public float twoHandS = 0.15f; public bool sideBitRight = false;
            [Tooltip("AXE-WHIP-1: after a two-handed swing the handle turns back to the one-handed hold at most this fast, deg/s; it settles in this long, s; and lets go of the easing over this long once the cut has left his body, s")] public float backTurnDegS = 240f, backSettleS = 0.1f, backFreeS = 0.3f; [Tooltip("AXE-WHIP-2: the handle's turn gets up to that speed over this long, s; the left hand comes off the handle over this long, s (while it does the axe slides in the right hand)")] public float backStartS = 0.12f, twoHandOffS = 0.4f;
            [Tooltip("The forearm turns the hand at most this much about its own line, deg; then the wrist bends at most wristMax, deg")] public float twistMax = 180f, wristMax = 70f;
            [Tooltip("Over the strike the upper body leans toward the aimed point at most this much, deg (reach)")] public float leanMax = 38f;
            [Tooltip("The shoulder steers at most this much toward the aimed point over the strike, deg")] public float steerMax = 45f;
            [Tooltip("The wind-up cocks the head back by this much at the top: overhead, sideways, deg")] public float cockTop = 70f, cockSide = 55f;
            [Tooltip("At rest the handle points forward, this far up and this far out to the right, deg (the head up, off the body)")] public float restUp = 55f, restOut = 35f;
            [Tooltip("Hand to back (and back to hand) over this long, s")] public float backBlendS = 0.25f;
            [Tooltip("Held wood: the arm reaches to it (IK weight 0..1) and eases in/out over this long, s")] public float woodIK = 1f, woodEaseS = 0.2f;
            [Tooltip("HAND-HOLD 3: the pick box drawn as an axe (a one-sided head from primitives on the same handle); off = Dig2Rig's own box")] public bool axeLook = true;
        }
        public GripSettings settings = new GripSettings();
        [Tooltip("Off: the old look (the Pick body-local, empty hands)")] public bool On = true;

        // ---- gates ----
        public struct Sample { public string Phase; public bool Side; public float PalmCm, HeadAimCm, EdgeAimCm, WristDeg, TwistDeg, LeanDeg, HandW, SteerDeg, ArmToAimM, HandTurnDeg, HandBendDeg, LeftCm, ClipHandleDeg; public float At, CarryCm; }
        public readonly List<Sample> Samples = new List<Sample>();
        public bool InHand { get; private set; }          // the axe drawn in the hand (weight > 0.5)
        public float HandW => handW;                      // 1 = in the hand, 0 = on the back
        public float PalmCm { get; private set; } = -1f;  // the palm's centre to the handle's axis, cm (-1: the axe is not in the hand)
        bool twoSide; // the last swing was the sideways one
        // AXE-WHIP-1: the one-handed hold wants its own line for the handle in the very frame a two-handed swing ends, and the head whipped round (38 to 62 cm in a frame).
        // So the handle's turn (against his body) goes on from where the swing left it, at a speed that has a limit
        bool easeOn, rawHad; float easeFree, easeV; Quaternion easeQ = Quaternion.identity, rawWas = Quaternion.identity;
        /// <summary>Gates: how far the one-handed hold's own line for the handle turned in this frame, before the easing, deg; the two hands' share; the hand's share against the back</summary>
        public float RawTurnDeg { get; private set; } public float TwoW => twoW; public float HandW01 => handW;
        bool Ease(float t, float hw, Quaternion rot, out Quaternion eased)
        {
            eased = rot; var raw = Quaternion.Inverse(body.rotation) * rot; RawTurnDeg = rawHad ? Quaternion.Angle(rawWas, raw) : 0f; rawWas = raw; rawHad = true;
            if (sw && sw.ClipSwing && t >= 0f && twoW >= 1f) { easeQ = raw; easeOn = true; easeFree = easeV = 0f; return false; } // in the swing: this is where the swing has the handle
            if (!easeOn || !sw) return false;
            float dt = Time.deltaTime, off = Quaternion.Angle(easeQ, raw); easeFree = t < 0f && sw.ChopLeft <= 0f ? Mathf.MoveTowards(easeFree, 1f, dt / Mathf.Max(0.01f, settings.backFreeS)) : 0f;
            if (easeFree >= 1f && off < 1f) { easeOn = false; return false; }
            easeV = Mathf.MoveTowards(easeV, settings.backTurnDegS, settings.backTurnDegS * dt / Mathf.Max(0.01f, settings.backStartS));
            float step = Mathf.Min(easeV * dt, off * (1f - Mathf.Exp(-dt / Mathf.Max(0.001f, settings.backSettleS * (1f - easeFree))))); easeV = Mathf.Min(easeV, step / Mathf.Max(1e-4f, dt) + settings.backTurnDegS * 0.25f);
            easeQ = Quaternion.RotateTowards(easeQ, raw, step);
            // a new swing takes the handle over as the left hand comes on; so does his back, when he puts the axe away
            eased = body.rotation * Quaternion.Slerp(raw, easeQ, hw * (t >= 0f ? 1f - Mathf.SmoothStep(0f, 1f, twoW) : 1f)); return true;
        }
        /// <summary>Gates: the handle's line and facing, world</summary>
        public Quaternion HandleRot => pick ? pick.rotation : Quaternion.identity;
        public Vector3 HeadAt { get; private set; }       // the head's centre, world
        public Vector3 EdgeAt { get; private set; }       // the blade's edge, world
        public bool HasAim { get; private set; } public Vector3 AimAt { get; private set; }
        public float WristDeg { get; private set; } public float TwistDeg { get; private set; } public float LeanDeg { get; private set; }
        public string WoodPose { get; private set; } = ""; // "", "hand", "across", "drag", "armful"
        public float WoodHandCm { get; private set; } = -1f;   // the right palm to the held piece (its physics twin), cm
        public float WoodModelCm { get; private set; } = -1f;  // ... to the fire model's piece (its A..B), cm: the number a probe reading p.A/p.B sees
        public bool WoodLeftHand { get; private set; } // the one-hand hold is in the left hand
        public Vector3 WoodTargetLocal { get; private set; } // where the right hand is wanted, body-local
        public float WoodReachM { get; private set; } = -1f; public float ArmM { get; private set; } // the right shoulder to where the hand is wanted, and the arm's length (upper + fore + to the fist), m
        public float WoodLeftCm { get; private set; } = -1f;   // across: the left palm to the piece, cm

        // the Pick's own shape (Dig2Rig.MakePick): the handle along local z 0..0.9, the head at z 0.9, its edge (the point) at y -0.3
        static readonly Vector3 HeadLocal = new Vector3(0f, -0.11f, 0.9f), EdgeLocal = new Vector3(0f, -0.2f, 0.9f); // the blade's middle and its edge (AxeLook)
        static readonly Vector3 BackPos = new Vector3(-0.12f, 0.62f, -0.4f); static readonly Quaternion BackRot = Quaternion.Euler(-90f, 0f, -22f); // Dig2Rig's back pose

        OneRig one; LoopSwing sw; WoodFireRig rig; Animator anim; Transform body;
        Transform spine, uaR, laR, hR, uaL, laL, hL, idxR, midR, litR, idxL, midL, litL;
        Transform pick; static FieldInfo fPick;
        LoopCraft craft; bool wasDrawn; float drawnAt = -99f;
        float handW = -1f, woodW, lastT = -1f; Vector3 backPos = BackPos; Quaternion backRot = BackRot;

        void Awake() { sw = GetComponent<LoopSwing>(); rig = GetComponent<WoodFireRig>(); craft = GetComponent<LoopCraft>(); }
        bool Bones()
        {
            if (!one) one = FindAnyObjectByType<OneRig>(); if (!one || one.Valley == null || !one.Valley.Player) return false;
            if (anim && anim.isActiveAndEnabled && anim.isHuman) return uaR && laR && hR;
            anim = null; foreach (var a in one.Valley.Player.GetComponentsInChildren<Animator>()) if (a.isActiveAndEnabled && a.isHuman) { anim = a; break; }
            if (!anim) return false;
            body = one.Valley.Player.transform; spine = anim.GetBoneTransform(HumanBodyBones.Spine);
            uaR = anim.GetBoneTransform(HumanBodyBones.RightUpperArm); laR = anim.GetBoneTransform(HumanBodyBones.RightLowerArm); hR = anim.GetBoneTransform(HumanBodyBones.RightHand);
            uaL = anim.GetBoneTransform(HumanBodyBones.LeftUpperArm); laL = anim.GetBoneTransform(HumanBodyBones.LeftLowerArm); hL = anim.GetBoneTransform(HumanBodyBones.LeftHand);
            idxR = anim.GetBoneTransform(HumanBodyBones.RightIndexProximal); midR = anim.GetBoneTransform(HumanBodyBones.RightMiddleProximal); litR = anim.GetBoneTransform(HumanBodyBones.RightLittleProximal);
            idxL = anim.GetBoneTransform(HumanBodyBones.LeftIndexProximal); midL = anim.GetBoneTransform(HumanBodyBones.LeftMiddleProximal); litL = anim.GetBoneTransform(HumanBodyBones.LeftLittleProximal);
            return uaR && laR && hR;
        }

        Vector3? swingAim;
        /// <summary>The hand's whole turn by the grip this frame, from the pose under it, deg; and the hand's bend off the forearm's line, deg</summary>
        public float HandTurnDeg { get; private set; } public float HandBendDeg { get; private set; }
        /// <summary>AXE-MIX, two hands: the left palm to the handle's line, cm (-1 = the left hand is not on the handle)</summary>
        public float LeftCm { get; private set; } float twoW; readonly Quaternion[] keepQ = new Quaternion[7], oldQ = new Quaternion[7];
        // the seven bones the grip may turn: read their local turns, or write them back (share < 1: only that far from the read ones toward what is on the bones now)
        void Locals(Quaternion[] q, bool read, float share = 0f)
        {
            for (int i = 0; i < 7; i++)
            {
                var b = i == 0 ? spine : i == 1 ? uaR : i == 2 ? laR : i == 3 ? hR : i == 4 ? uaL : i == 5 ? laL : hL; if (!b) continue;
                if (read) q[i] = b.localRotation; else b.localRotation = share > 0f ? Quaternion.Slerp(q[i], b.localRotation, share) : q[i];
            }
        }
        /// <summary>AXE-MIX, two hands: the angle between the handle as the grip left it and the clip's own handle line (wrist to wrist), deg; -1 = not two-handed</summary>
        public float ClipHandleDeg { get; private set; } /// <summary>AXE-MIX, two hands: how far both arms carried the hands to bring the head onto the aimed wood, cm; -1 = not two-handed</summary>
        public float CarryCm { get; private set; }
        void LateUpdate()
        {
            InHand = false; PalmCm = -1f; HasAim = false; LeanDeg = 0f;
            if (!On || !Bones()) return;
            Wood();
            Axe();
            HaulLate();
        }

        // ---------------- the hand's grip frame, from where the bones are ----------------
        // the fingers' line (wrist to the knuckles), the across-the-palm line (little finger to index: the handle's way out to
        // the head), the palm's centre and the fist's centre (where a handle passes, inside the curled fingers)
        void Frame(Transform la, Transform h, Transform idx, Transform mid, Transform lit, bool right, out Vector3 fdir, out Vector3 across, out Vector3 palm)
        {
            var w = h.position;
            var knuck = mid ? mid.position : (idx ? idx.position : w + (w - la.position).normalized * 0.09f);
            fdir = knuck - w; float fl = fdir.magnitude; fdir = fl > 1e-4f ? fdir / fl : (w - la.position).normalized;
            if (idx && lit) across = Vector3.ProjectOnPlane(idx.position - lit.position, fdir);
            else across = Vector3.ProjectOnPlane(right ? body.forward : body.forward, fdir); // no fingers: the thumb side taken as forward (arm hanging)
            if (across.sqrMagnitude < 1e-6f) across = Vector3.ProjectOnPlane(body.up, fdir);
            across.Normalize();
            palm = idx && lit ? (w + idx.position + lit.position + knuck) * 0.25f : w + fdir * 0.05f;
        }
        Vector3 Fist(Transform la, Transform h, Transform mid, Transform idx)
        {
            var w = h.position; var knuck = mid ? mid.position : (idx ? idx.position : w + (w - la.position).normalized * 0.09f);
            return Vector3.Lerp(w, knuck, 0.8f);
        }

        // ---------------- the axe ----------------
        // HAND-HOLD 3: Dig2Rig's pick (a handle and a double bar across it) is drawn as an axe from primitives: its handle kept (same
        // length and grip), the bar and the point hidden, a one-sided head put on the handle's end: an eye, a cheek and a flared bit
        // toward the old point's side. Visual only: no colliders; Dig2Rig's transform and timings untouched
        Transform looked;
        public int DigStrikes => one != null && one.Dig ? one.Dig.Strikes : 0; // the gate's press-to-hit clock
        void AxeLook()
        {
            looked = pick; if (!settings.axeLook || pick.childCount < 3) return;
            Material m = null; for (int i = 0; i < pick.childCount; i++) { var r = pick.GetChild(i).GetComponent<Renderer>(); if (r) { m = r.sharedMaterial; if (i > 0) r.enabled = false; } }
            void Box(string n, Vector3 at, Vector3 size)
            {
                var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = n; Destroy(g.GetComponent<Collider>());
                g.transform.SetParent(pick, false); g.transform.localPosition = at; g.transform.localScale = size;
                if (m) g.GetComponent<Renderer>().sharedMaterial = m;
            }
            Box("AxeEye", new Vector3(0f, 0.01f, 0.9f), new Vector3(0.06f, 0.075f, 0.1f));
            Box("AxeCheek", new Vector3(0f, -0.08f, 0.9f), new Vector3(0.035f, 0.1f, 0.12f));
            Box("AxeBit", new Vector3(0f, -0.165f, 0.9f), new Vector3(0.018f, 0.075f, 0.21f));
        }

        void Axe()
        {
            var dig = one.Dig; if (!dig || !dig.Ready) return;
            if (!pick)
            {
                if (fPick == null) fPick = typeof(Dig2Rig).GetField("pick", BindingFlags.NonPublic | BindingFlags.Instance);
                pick = fPick != null ? fPick.GetValue(dig) as Transform : null; if (!pick) return;
            }
            if (looked != pick) AxeLook();
            if (!craft) craft = GetComponent<LoopCraft>(); bool drawn = craft && craft.AxeInHand; if (drawn && !wasDrawn) drawnAt = Time.time; wasDrawn = drawn; // tracked while hidden too
            if (!pick.gameObject.activeSelf) { handW = 0f; lastT = -1f; return; } // the shovel, or nothing: Dig2Rig's own
            // drawn from the bar it is in the hand for Dig2Rig's rest time too (Dig2Rig alone would hang it straight on the back: no
            // use yet), then on the back as Dig2Rig says
            bool back = dig.OnBack && !(drawn && !dig.Stowed && Time.time - drawnAt < Dig2Rig.StowAfterS);
            if (dig.OnBack) { backPos = pick.localPosition; backRot = pick.localRotation; } // Dig2Rig's back pose this frame
            if (handW < 0f) handW = back ? 0f : 1f;
            if (Hauling && !(sw && sw.SwingT >= 0f)) back = true;
            bool swinging = sw && sw.SwingT >= 0f; // a swing out of the back (the quick draw) takes it out faster
            handW = Mathf.MoveTowards(handW, back ? 0f : 1f, Time.deltaTime / Mathf.Max(0.01f, settings.backBlendS * (swinging && !back ? 0.4f : 1f)));
            if (handW <= 0f) { lastT = -1f; return; }
            float hw = Mathf.SmoothStep(0f, 1f, handW);

            // the swing's clock (LoopSwing reads Dig2Rig's): -1 = no swing
            float t = sw ? sw.SwingT : -1f, up = sw ? sw.SwingUp : 0f, strike = sw ? sw.SwingStrike : 0f, bk = sw ? sw.SwingBack : 0f; bool side = sw && sw.SideSwing && t >= 0f;
            float cock = 0f, steer = 0f, e = 0f; bool hit = false, top = false;
            if (t >= 0f)
            {
                float cTop = side ? settings.cockSide : settings.cockTop;
                if (t < up) { float k = Mathf.SmoothStep(0f, 1f, t / Mathf.Max(0.01f, up)); cock = cTop * k; e = Mathf.SmoothStep(0f, 1f, Mathf.Min(1f, k * 2.5f)); }
                else if (t < up + strike) { float k = (t - up) / Mathf.Max(0.01f, strike); k *= k; cock = cTop * (1f - k); steer = k; e = 1f; top = lastT >= 0f && lastT < up; }
                else
                {
                    float u = Mathf.Min(1f, (t - up - strike) / Mathf.Max(0.01f, bk));
                    steer = 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((u - 0.25f) / 0.5f)); e = 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((u - 0.5f) / 0.5f));
                    hit = lastT >= 0f && lastT < up + strike;
                }
            }
            lastT = t;
            // AXE-IN-1: while the left hand comes off after a sideways swing the blade still faces as that swing had it. It turned a quarter round the handle in the one
            // frame the swing ended, and that put the head in the trunk
            if (t >= 0f) twoSide = side;
            // AXE-MIX, two hands: on a clip swing both hands hold the handle. The clip's own pose is kept here, before anything below turns the arms
            twoW = Mathf.MoveTowards(twoW, sw && sw.ClipSwing && t >= 0f ? 1f : 0f, Time.deltaTime / Mathf.Max(0.01f, t >= 0f ? settings.twoHandS : settings.twoHandOffS)); float tw2 = Mathf.SmoothStep(0f, 1f, twoW) * hw;
            bool two = tw2 > 0f && uaL && laL && hL; if (two) Locals(keepQ, true);
            ClipHandleDeg = -1f; LeftCm = -1f; CarryCm = -1f; float turn2 = -1f;

            Frame(laR, hR, idxR, midR, litR, true, out var fdir, out var across, out _);
            var S = uaR.position; var F = Fist(laR, hR, midR, idxR);
            var ax = side ? -body.up : body.right; // the swing's turn axis (the head travels +about it)
            var rest = Quaternion.AngleAxis(settings.restOut, body.up) * Quaternion.AngleAxis(-settings.restUp, body.right) * body.forward; // out to the right: off the body
            var armLine = (F - S).normalized;
            var Dfree = Vector3.Slerp(rest, Quaternion.AngleAxis(-cock, ax) * armLine, e);

            // the aimed point: the wood the axe will bite (Dig2Rig.AxeTarget), else the crosshair in reach
            Vector3? aim = dig.AxeTarget?.Invoke(); if (aim == null && dig.HasAim && dig.AimInReach) aim = dig.AimPoint;
            // AXE-MIX: the blow that fells the tree (or cuts the round off) takes the wood away in the frame of the hit: the swing keeps the point it was going for
            if (t < 0f) swingAim = null; else if (aim.HasValue && (t < up || !swingAim.HasValue)) swingAim = aim; else if (swingAim.HasValue) aim = swingAim; // from the strike on, the point stays
            HasAim = aim.HasValue; if (HasAim) AimAt = aim.Value;
            float ga = settings.gripAlong;
            float L = (HeadLocal - new Vector3(0f, 0f, ga)).magnitude;
            Quaternion Q = Quaternion.identity; float steerDeg = 0f;
            if (HasAim && steer > 0f)
            {
                Solve(S, F, across, fdir, AimAt, L, out Q, out var Lq, out var pivot); Q.ToAngleAxis(out steerDeg, out _); if (steerDeg > 180f) steerDeg = 360f - steerDeg;
                Lq.ToAngleAxis(out float lean, out _); if (lean > 180f) lean = 360f - lean; LeanDeg = lean;
                var Lw = Quaternion.Slerp(Quaternion.identity, Lq, steer * hw); if (spine) Turn(spine, Lw);
                var Qw = Quaternion.Slerp(Quaternion.identity, Q, steer * hw);
                Turn(uaR, Qw); if (uaL) Turn(uaL, Qw);
                Frame(laR, hR, idxR, midR, litR, true, out fdir, out across, out _); F = Fist(laR, hR, midR, idxR);
                // the head (off the handle's line by HeadLocal.y) on the aimed point, not the handle's line through it
                var axb0 = Vector3.Slerp(body.right, ax, e).normalized; var Da = (AimAt - F).normalized; float along = HeadLocal.z - ga;
                for (int it = 0; it < 3; it++)
                {
                    var yu = Vector3.Cross(Da, axb0); if (yu.sqrMagnitude < 1e-4f) break; yu.Normalize();
                    var head = F + Da * along + yu * HeadLocal.y; Da = (Da + Vector3.ProjectOnPlane(AimAt - head, Da) / along).normalized;
                }
                Dfree = Vector3.Slerp(Dfree, Da, steer);
            }
            // the wrist lays the handle (the across-the-palm line) toward the wanted way, as far as it bends
            var wr = Quaternion.Slerp(Quaternion.identity, Lay(across, fdir, Dfree, out float twist, out float bend), hw);
            var handClip = hR.localRotation; // the hand as the pose under the grip left it (the clip's, on a clip)
            hR.rotation = wr * hR.rotation; WristDeg = bend; TwistDeg = twist;
            Frame(laR, hR, idxR, midR, litR, true, out fdir, out across, out var palm); F = Fist(laR, hR, midR, idxR);

            var D = across; var axb = Vector3.Slerp(body.right, ax, e).normalized;
            var yUp = Vector3.Cross(D, axb); if (yUp.sqrMagnitude < 1e-4f) yUp = Vector3.ProjectOnPlane(body.up, D);
            var handRot = Quaternion.LookRotation(D, yUp.normalized);
            var handPos = F - D * ga;
            if (hw < 1f)
            {   // between the hand and the back: Dig2Rig's back pose (body-local) eased into the hand's
                var bp = pick.parent ? pick.parent.TransformPoint(backPos) : backPos; var br = pick.parent ? pick.parent.rotation * backRot : backRot;
                if (Weighing && uaL && spine) BackPose(out bp, out br);
                handPos = Vector3.Lerp(bp, handPos, hw); handRot = Quaternion.Slerp(br, handRot, hw);
            }
            pick.SetPositionAndRotation(handPos, handRot);
            HeadAt = pick.TransformPoint(HeadLocal); EdgeAt = pick.TransformPoint(EdgeLocal);
            // AXE-MIX: on a clip the arm's pose is the clip's own, and the shoulder's steering above cannot always bring the head to the wood (44 to 57 cm off,
            // measured). So the hand turns the handle onto the point and the arm's two bones carry the fist the rest of the way: at the hit the head is on the aimed point
            if (sw && sw.ClipSwing && HasAim && steer > 0f && hw > 0f)
            {
                var want = Vector3.Lerp(HeadAt, AimAt, steer * hw);
                for (int it = 0; it < 4; it++)
                {
                    // first the hand turns the handle so the head lies on the line from the fist to the point, then the arm takes up what is left along it
                    var f0 = Fist(laR, hR, midR, idxR); var hd = pick.TransformPoint(HeadLocal); if ((want - hd).sqrMagnitude < 1e-6f) break;
                    var q = Quaternion.FromToRotation(hd - f0, want - f0); hR.rotation = q * hR.rotation; var f1 = Fist(laR, hR, midR, idxR);
                    pick.SetPositionAndRotation(f1 + q * (pick.position - f0), q * pick.rotation);
                    var dlt = want - pick.TransformPoint(HeadLocal); if (dlt.sqrMagnitude < 1e-6f) break;
                    var hr = hR.rotation; var hp0 = hR.position; Reach(uaR, laR, hR, hp0 + dlt, laR.position, 1f); hR.rotation = hr; pick.position += hR.position - hp0;
                }
                HeadAt = pick.TransformPoint(HeadLocal); EdgeAt = pick.TransformPoint(EdgeLocal);
                // the step turned the hand and moved the fist: the palm and the handle's line are taken again, or the palm-to-handle measure below is the old one
                Frame(laR, hR, idxR, midR, litR, true, out fdir, out across, out palm); D = pick.forward;
            }
            if (two)
            {
                // The body has no finger bones, so the one-handed grip above guesses the handle's line from the body's forward (the old 84 and 116 deg hand turn).
                // Here the handle lies through the two wrists of the clip's own pose (left = by the butt, right = nearer the head), and the hands are never turned:
                // from the strike on, both arms carry the hands, as they are, the distance the head still lacks to the aimed wood
                var p1 = pick.position; var r1 = pick.rotation; Locals(oldQ, true); Locals(keepQ, false);
                var rR = hR.rotation; var rL = hL.rotation; Vector3 pR = hR.position, pL = hL.position; var d2 = pR - pL;
                if (d2.sqrMagnitude > 1e-4f)
                {
                    d2.Normalize(); var clipLine = d2; CarryCm = 0f;
                    Quaternion Rot() { var y = Vector3.Cross(d2, twoSide ? (settings.sideBitRight ? body.up : -body.up) : body.right); if (y.sqrMagnitude < 1e-4f) y = Vector3.ProjectOnPlane(body.up, d2); return Quaternion.LookRotation(d2, y.normalized); }
                    if (HasAim && steer > 0f)
                    {
                        var dlt = (AimAt - (pL - d2 * settings.gripAlong + Rot() * HeadLocal)) * steer;
                        var w0 = hR.position; Reach(uaR, laR, hR, hR.position + dlt, laR.position, 1f); hR.rotation = rR; CarryCm = (hR.position - w0).magnitude * 100f; Reach(uaL, laL, hL, hL.position + dlt, laL.position, 1f); hL.rotation = rL;
                        pR = hR.position; pL = hL.position; d2 = (pR - pL).normalized; // an arm at its full length stops short: the handle goes where the hands really are
                    }
                    var pos2 = pL - d2 * settings.gripAlong; var rot2 = Rot(); ClipHandleDeg = Vector3.Angle(clipLine, d2);
                    turn2 = Quaternion.Angle(rR, hR.rotation);
                    if (tw2 < 1f) Locals(oldQ, false, tw2);
                    pick.SetPositionAndRotation(Vector3.Lerp(p1, pos2, tw2), Quaternion.Slerp(r1, rot2, tw2));
                    HeadAt = pick.TransformPoint(HeadLocal); EdgeAt = pick.TransformPoint(EdgeLocal); D = pick.forward;
                    palm = hR.position; LeftCm = DistToLine(hL.position, pick.position, D) * 100f;
                }
                else Locals(oldQ, false);
            }
            // what the grip did to the hand in all (its turn from the pose under it), and how far the hand is bent off the forearm's line now
            var rot0 = pick.rotation;
            if (Ease(t, hw, rot0, out var rot1))
            {   // the hand turns and the axe with it, about the wrist: it stays where it is in the palm
                var dq = rot1 * Quaternion.Inverse(rot0); hR.rotation = dq * hR.rotation; pick.SetPositionAndRotation(hR.position + dq * (pick.position - hR.position), rot1);
                HeadAt = pick.TransformPoint(HeadLocal); EdgeAt = pick.TransformPoint(EdgeLocal); D = pick.forward; if (two) palm = hR.position; else Frame(laR, hR, idxR, midR, litR, true, out fdir, out across, out palm);
            }
            HandTurnDeg = turn2 >= 0f ? turn2 : Quaternion.Angle(handClip, hR.localRotation); HandBendDeg = turn2 >= 0f ? -1f : Vector3.Angle(hR.position - laR.position, fdir); // two hands: not measured (no finger bones: the hand's own line is not known)
            InHand = handW > 0.5f;
            if (InHand) PalmCm = DistToLine(palm, pick.position, D) * 100f;
            if (InHand && (hit || top))
                Samples.Add(new Sample { Phase = hit ? "hit" : "top", Side = side, PalmCm = PalmCm, HeadAimCm = HasAim ? Vector3.Distance(HeadAt, AimAt) * 100f : -1f, EdgeAimCm = HasAim ? Vector3.Distance(EdgeAt, AimAt) * 100f : -1f, WristDeg = WristDeg, TwistDeg = TwistDeg, LeanDeg = LeanDeg, HandW = handW, HandTurnDeg = HandTurnDeg, HandBendDeg = HandBendDeg, LeftCm = LeftCm, ClipHandleDeg = ClipHandleDeg, CarryCm = CarryCm, SteerDeg = steerDeg, ArmToAimM = HasAim ? Vector3.Distance(S, AimAt) : -1f, At = Time.time });
        }

        // the hand's turn that lays the across-the-palm line toward want: first the forearm turns it about the fingers' line (up to
        // twistMax), then the wrist bends it (up to wristMax)
        Quaternion Lay(Vector3 across, Vector3 fdir, Vector3 want, out float twist, out float bend)
        {
            var pw = Vector3.ProjectOnPlane(want, fdir); Quaternion tw = Quaternion.identity; twist = 0f;
            if (pw.sqrMagnitude > 1e-6f) { twist = Mathf.Clamp(Vector3.SignedAngle(across, pw, fdir), -settings.twistMax, settings.twistMax); tw = Quaternion.AngleAxis(twist, fdir); }
            var a2 = tw * across; var to = Vector3.RotateTowards(a2, want, settings.wristMax * Mathf.Deg2Rad, 0f); bend = Vector3.Angle(a2, to);
            return Quaternion.FromToRotation(a2, to) * tw;
        }
        Vector3 LaidWay(Vector3 across, Vector3 fdir, Vector3 want) => Lay(across, fdir, want, out _, out _) * across;

        // the body's lean toward the aimed point (about the spine bone) and the shoulder's turn (pitch about the body's right, yaw
        // about its up) that bring the head nearest the aimed point, the hand laying the handle as far as it can; a coarse grid
        // then a fine one, nothing written while it looks
        void Solve(Vector3 S, Vector3 F, Vector3 across, Vector3 fdir, Vector3 aim, float L, out Quaternion Q, out Quaternion Lq, out Vector3 pivot)
        {
            float m = settings.steerMax, lm = spine ? settings.leanMax : 0f, best = float.MaxValue, bp = 0f, by = 0f, bl = 0f, step = m / 3f, lstep = lm / 3f;
            pivot = spine ? spine.position : S; var flat = Vector3.ProjectOnPlane(aim - S, body.up); var lAx = flat.sqrMagnitude > 1e-4f ? Vector3.Cross(body.up, flat.normalized) : body.right;
            for (int pass = 0; pass < 2; pass++)
            {
                float cp = bp, cy = by, cl = bl;
                for (int li = (lm > 0f ? -2 : 0); li <= (lm > 0f ? 2 : 0); li++)
                {
                    float l = Mathf.Clamp(cl + li * lstep, 0f, lm); var lq = Quaternion.AngleAxis(l, lAx);
                    var s2 = pivot + lq * (S - pivot); var f2 = pivot + lq * (F - pivot); var ac2 = lq * across; var fd2 = lq * fdir;
                    for (int i = -3; i <= 3; i++)
                        for (int j = -3; j <= 3; j++)
                        {
                            float p = Mathf.Clamp(cp + i * step, -m, m), y = Mathf.Clamp(cy + j * step, -m, m);
                            var q = Quaternion.AngleAxis(y, body.up) * Quaternion.AngleAxis(p, body.right);
                            var f = s2 + q * (f2 - s2); var d = LaidWay(q * ac2, q * fd2, (aim - f).normalized);
                            float c = Vector3.Distance(f + d * L, aim) + 0.0006f * (Mathf.Abs(p) + Mathf.Abs(y)) + 0.001f * l;
                            if (c < best) { best = c; bp = p; by = y; bl = l; }
                        }
                }
                step /= 3.5f; lstep /= 3.5f;
            }
            Lq = Quaternion.AngleAxis(bl, lAx); Q = Quaternion.AngleAxis(by, body.up) * Quaternion.AngleAxis(bp, body.right);
        }

        // ---------------- held wood ----------------
        // SIZE-C: wood is drawn thicker than it is simulated (GE.Survival.Core.SizeLook.Wood: drawn radius = sim radius x this; 1 when
        // off). The hands go on the drawn surface. A held piece's twin (HoldPiece) is made at WoodFire's VisR, which has it already;
        // a fire piece read directly (a dragged trunk's end) takes R x this
        static System.Func<float> sizeLook; static bool sizeLookTried;
        public static float WoodLook
        {
            get
            {
                if (!sizeLookTried)
                {
                    sizeLookTried = true;
                    foreach (var asm in System.AppDomain.CurrentDomain.GetAssemblies())
                    {
                        var t = asm.GetType("GE.Survival.Core.SizeLook"); if (t == null) continue;
                        const BindingFlags F = BindingFlags.Public | BindingFlags.Static;
                        var pr = t.GetProperty("Wood", F); var fi = pr == null ? t.GetField("Wood", F) : null;
                        if (pr != null) sizeLook = () => System.Convert.ToSingle(pr.GetValue(null)); else if (fi != null) sizeLook = () => System.Convert.ToSingle(fi.GetValue(null));
                        break;
                    }
                }
                float k = sizeLook != null ? sizeLook() : 1f; return k > 0f ? k : 1f;
            }
        }

        void Wood()
        {
            WoodPose = ""; WoodLeftHand = false; WoodHandCm = WoodModelCm = WoodLeftCm = -1f;
            if (!rig) rig = GetComponent<WoodFireRig>(); if (!rig || rig.Hold == null) { woodW = 0f; return; }
            var hold = rig.Hold; var hp = hold.Mover != null ? hold.Mover.Piece : null;
            Vector3 tR = default, tL = default, axis = default; bool both = false, any = true, alongAxis = false; WoodPiece model = null; float look = WoodLook;
            if (hp && hold.CarryingAcross)
            {   // across the arms: both forearms under it, a hand's width each side of its middle
                var c = hp.transform.position; axis = hp.Axis.normalized; var under = Vector3.up * (hp.RadiusM + 0.04f); // under the drawn surface (the twin is made at VisR: SizeLook.Wood is in it)
                if (Vector3.Dot(axis, body.right) < 0f) axis = -axis;
                tR = c + axis * 0.2f - under; tL = c - axis * 0.2f - under; both = true; WoodPose = "across";
            }
            else if (hp)
            {   // in the hand: the hand at the grabbed point, the stick through the fist
                tR = hold.Mover.GripPoint; axis = hp.Axis.normalized; alongAxis = true; WoodPose = hold.Dragging ? "drag" : "hand";
                float rd = hp.RadiusM; if (rd > 0.035f) tR -= Vector3.ProjectOnPlane(Vector3.up, axis).normalized * (rd - 0.035f); // too thick for the fist: the hand under it
                model = rig.Live;
            }
            else if (rig.Dragged != null)
            {   // a trunk dragged by its end: the hand on that end
                var d = rig.Dragged; tR = Flat(d.A - body.position).sqrMagnitude <= Flat(d.B - body.position).sqrMagnitude ? d.A : d.B; tR += Vector3.up * d.R * look; WoodPose = "drag"; model = d; // on top of the drawn end
            }
            else if (rig.Hands.Count > 0)
            {   // an armful laid across the forearms (WoodFireRig.HoldInHands: its middle 0.95 m up, 0.45 m out)
                var fwd = Flat(body.forward).normalized; var mid = body.position + Vector3.up * 0.93f + fwd * 0.45f;
                tR = mid + body.right * 0.2f; tL = mid - body.right * 0.2f; both = true; WoodPose = "armful";
            }
            else any = false;
            woodW = Mathf.MoveTowards(woodW, any ? settings.woodIK : 0f, Time.deltaTime / Mathf.Max(0.01f, settings.woodEaseS));
            if (!any || woodW <= 0f) return;
            float w = Mathf.SmoothStep(0f, 1f, woodW);
            WoodTargetLocal = body.InverseTransformPoint(tR); WoodReachM = Vector3.Distance(uaR.position, tR); ArmM = Vector3.Distance(uaR.position, laR.position) + Vector3.Distance(laR.position, hR.position) + Vector3.Distance(hR.position, Fist(laR, hR, midR, idxR));
            var elbowOut = body.right * 0.35f - body.up * 0.45f - body.forward * 0.15f;
            // one hand: the arm on the piece's side (the hold keeps it where the camera looks, which may be left of the body)
            bool useL = !both && uaL && laL && hL && (Weighing && rig.Dragged != null ? haulLeft : body.InverseTransformPoint(tR).x < 0f); WoodLeftHand = useL;
            if (useL) { var elbowL = -body.right * 0.35f - body.up * 0.45f - body.forward * 0.15f; Reach(uaL, laL, hL, tR - (Fist(laL, hL, midL, idxL) - hL.position), uaL.position + elbowL, w); WoodReachM = Vector3.Distance(uaL.position, tR); }
            else Reach(uaR, laR, hR, tR - (Fist(laR, hR, midR, idxR) - hR.position), uaR.position + elbowOut, w);
            if (alongAxis && !useL)
            {   // the stick through the fist: the across-the-palm line along the piece, the nearer way
                Frame(laR, hR, idxR, midR, litR, true, out _, out var acr, out _);
                var a = Vector3.Dot(acr, axis) >= 0f ? axis : -axis;
                var want = Vector3.RotateTowards(acr, a, settings.wristMax * Mathf.Deg2Rad, 0f);
                hR.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(acr, want), w) * hR.rotation;
            }
            if (both && uaL && laL && hL)
            {
                var elbowL = -body.right * 0.35f - body.up * 0.45f - body.forward * 0.15f;
                Reach(uaL, laL, hL, tL - (Fist(laL, hL, midL, idxL) - hL.position), uaL.position + elbowL, w);
            }
            // gates: the right palm to the piece
            Vector3 palm; if (WoodLeftHand) Frame(laL, hL, idxL, midL, litL, false, out _, out _, out palm); else Frame(laR, hR, idxR, midR, litR, true, out _, out _, out palm);
            if (hp) WoodHandCm = DistToSeg(palm, hp.A, hp.B) * 100f - hp.RadiusM * 100f; // to the drawn surface (RadiusM is VisR)
            if (model != null) WoodModelCm = DistToSeg(palm, model.A, model.B) * 100f - (hp ? 0f : model.R * look * 100f);
            if (both && hp && hL) { Frame(laL, hL, idxL, midL, litL, false, out _, out _, out var pl); WoodLeftCm = DistToSeg(pl, hp.A, hp.B) * 100f - hp.RadiusM * 100f; }
            if (!hp && model != null) WoodHandCm = WoodModelCm;
        }

        // two bones (upper arm, forearm) bring the hand to the target, the elbow toward the hint; weight eases from the pose
        static void Reach(Transform a, Transform b, Transform c, Vector3 target, Vector3 hint, float w)
        {
            var A = a.position; var C0 = c.position; var T = Vector3.Lerp(C0, target, w);
            float la = Vector3.Distance(A, b.position), lb = Vector3.Distance(b.position, C0); if (la < 1e-3f || lb < 1e-3f) return;
            var toT = T - A; float d = Mathf.Clamp(toT.magnitude, Mathf.Abs(la - lb) + 1e-3f, la + lb - 1e-3f); var dir = toT.sqrMagnitude > 1e-8f ? toT.normalized : (C0 - A).normalized;
            var pole = Vector3.ProjectOnPlane(hint - A, dir); if (pole.sqrMagnitude < 1e-6f) pole = Vector3.ProjectOnPlane(b.position - A, dir); pole.Normalize();
            float cosA = Mathf.Clamp((la * la + d * d - lb * lb) / (2f * la * d), -1f, 1f), sinA = Mathf.Sqrt(1f - cosA * cosA);
            var E = A + dir * (la * cosA) + pole * (la * sinA);
            a.rotation = Quaternion.FromToRotation(b.position - A, E - A) * a.rotation;
            b.rotation = Quaternion.FromToRotation(c.position - b.position, A + dir * d - b.position) * b.rotation;
        }
        static void Turn(Transform b, Quaternion q) { if (b) b.rotation = q * b.rotation; }
        static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }
        static float DistToLine(Vector3 p, Vector3 a, Vector3 dir) => Vector3.Cross(p - a, dir.normalized).magnitude;
        static float DistToSeg(Vector3 p, Vector3 a, Vector3 b)
        {
            var ab = b - a; float k = ab.sqrMagnitude > 1e-8f ? Mathf.Clamp01(Vector3.Dot(p - a, ab) / ab.sqrMagnitude) : 0f; return Vector3.Distance(p, a + ab * k);
        }
    }
}
