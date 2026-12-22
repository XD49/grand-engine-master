using UnityEngine;

namespace GE.Survival.AnimMix
{
    // ANIM-2d: the scramble (the move rules' hands band, 42 to 50 degrees) made proper.
    //   one state: he goes down onto his hands when the slope's share reaches handsOnAt and stands up again under handsOffAt (it does not sit half-way on a 40 degree slope).
    //   way in:    the rifle goes to his back first, then the all-fours loop comes in over handsInS; the feet stay where they stand, the hands are set down on the real ground.
    //   on it:     he faces up the slope (he backs down, he shuffles across). Each hand and foot is held in the world where it came down for the clip's own stance window
    //              (read by the import), and steps back to the loop in its swing. The body lies on the real slope under him and rides the height of the limbs that are down.
    //   way out:   the loop goes out over handsOutS: the hands let go first, the feet keep their places till the walk's own foot lock has them; the rifle comes back last.
    public sealed partial class MixBody
    {
        /// <summary>The real surface along a ray (the world driver gives it: colliders and the height grid). Null: the host's height map.</summary>
        public delegate bool CastFn(Vector3 from, Vector3 dir, float len, out Vector3 point, out Vector3 normal);
        public CastFn HandsCast;
        public bool OnHands => handsFull; /// <summary>2e: part of the way down (a stoop with his hands on the slope in front of him) or all the way</summary>
        public bool HandsPart => handsOn; public float HandsShare { get; private set; }
        /// <summary>2e: the climb that just ended topped out onto hands ground: he goes on on his hands without waiting for a key</summary>
        public void HandsAfterClimb() => handsTopOut = true;
        /// <summary>Limb 0..3 = left hand, right hand, left toe, right toe: is it held on the ground now; where</summary>
        public bool HandsDown(int i) => grip[i].On; public Vector3 HandsHold(int i) => grip[i].At;
        public int HandsPulled { get; private set; } public int HandsPlants { get; private set; } public float HandsHip => handsHip; public Vector3 SlopeNormal => slopeN; public float HandsPhase { get; private set; }
        public string HandsDbg => $"layer {handsLayerW:0.00} on {(handsOn ? 1 : 0)} share {HandsW:0.00} rate {handsRateNow:0.00} phase {HandsPhase:0.00} down {(grip[0].On ? 1 : 0)}{(grip[1].On ? 1 : 0)}{(grip[2].On ? 1 : 0)}{(grip[3].On ? 1 : 0)} feet {feetW:0.00} lock {(lockL.Planted ? 1 : 0)}{(lockR.Planted ? 1 : 0)} stow {stowW:0.00} state {State} yaw {BodyYaw:0} grounded {(Walker.Grounded ? 1 : 0)} fall {(falling ? 1 : 0)} y {Walker.transform.position.y:0.00}";
        public Transform HandsBone(int i) => i == 0 ? handL : i == 1 ? handR : i == 2 ? toeL : toeR;

        static readonly int hHands = Animator.StringToHash("Hands"); float handsTime;
        bool handsOn, handsFull, handsWait, handsTopOut, limbFeet, limbHands; float limbFeetW, limbHandsW, handsLean; Vector3 slopeN = Vector3.up; float handsHip, handsRateNow, handsSign = 1f;
        struct Grip { public bool On, Has; public Vector3 At, Off, Shown; public float T, Dur, Lift; }
        readonly Grip[] grip = new Grip[4];

        bool SurfRay(Vector3 o, Vector3 d, float len, out Vector3 p, out Vector3 n)
        {
            if (HandsCast != null && HandsCast(o, d, len, out p, out n)) return true;
            p = o; n = Vector3.up; if (Ground == null) return false;
            const float e = 0.15f; var at = o + d * (len * 0.5f); float y = Ground(at.x, at.z);
            p = new Vector3(at.x, y, at.z); n = new Vector3(Ground(at.x - e, at.z) - Ground(at.x + e, at.z), 2f * e, Ground(at.x, at.z - e) - Ground(at.x, at.z + e)).normalized; return HandsCast == null;
        }
        // the surface nearest a point, looked for along the slope's own normal (on a steep slope straight down is a long way off)
        bool Surf(Vector3 near, out Vector3 p, out Vector3 n) => SurfRay(near + slopeN * 0.7f, -slopeN, 1.6f, out p, out n) || SurfRay(near + Vector3.up * 0.7f, Vector3.down, 1.8f, out p, out n);

        // Update: the slope under him (from four points round his feet, smoothed), the state's on and off, the loop's layer
        void HandsState(float dt, bool moving)
        {
            var s = Settings; var p = Walker.transform.position; var f = transform.forward; f.y = 0f; f.Normalize(); var r = new Vector3(f.z, 0f, -f.x);
            if (HandsW > 0.01f || handsLayerW > 0f)
            {
                bool a = SurfRay(p + f * 0.3f + Vector3.up * 0.9f, Vector3.down, 2.2f, out var pf, out _), b = SurfRay(p - f * 0.3f + Vector3.up * 0.9f, Vector3.down, 2.2f, out var pb, out _);
                bool c = SurfRay(p + r * 0.25f + Vector3.up * 0.9f, Vector3.down, 2.2f, out var pr, out _), d = SurfRay(p - r * 0.25f + Vector3.up * 0.9f, Vector3.down, 2.2f, out var pl, out _);
                if (a && b && c && d) { var n = Vector3.Cross(pf - pb, pr - pl); if (n.y < 0f) n = -n; if (n.sqrMagnitude > 1e-8f && n.normalized.y > 0.3f) slopeN = Vector3.Slerp(slopeN, n.normalized, 1f - Mathf.Exp(-dt / 0.15f)).normalized; }
            }
            else slopeN = Vector3.up;
            bool can = climb == null && !exiting && !Dead && !rolling && !falling;
            // 2e: after a climb he stands where it put him till the player moves (he went straight down onto his hands on a steep rock top, turning under a pinned foot)
            if (handsWait && (moving || climb != null)) handsWait = false;
            float share;
            if (s.handsGradual)
            {   // 2e: the way onto his hands comes with the slope. Under the rules' hands angle he stoops and puts his hands on the ground in front of him, more the steeper it gets, and only while he faces up it
                // (there is no ground in reach of his hands down or across a slope he can still walk); at the rules' angle he is on his hands whole, whichever way he goes (he turns to face up it)
                var upS = new Vector3(-slopeN.x, 0f, -slopeN.z); float facing = upS.sqrMagnitude > 1e-4f ? Vector3.Dot(f, upS.normalized) : 1f;
                float g = Mathf.InverseLerp(s.handsOffAt, 1f, HandsW); bool ok = can && !handsWait;
                handsFull = ok && (handsFull ? g > 0.5f : g >= 0.999f);
                share = !ok ? 0f : handsFull ? 1f : s.handsPartStoop ? g * Mathf.InverseLerp(s.handsPartFace.x, s.handsPartFace.y, facing) : 0f;
                // 2f: under the hands angle he stays on his feet and leans into the slope, more the steeper it gets. (The stoop of 2e had his hands in the air: half way down they do not reach the ground, a hand held 11 % of the time on the 40 deg lane.)
                handsLean = Mathf.Lerp(handsLean, ok && !handsFull && !s.handsPartStoop ? g * Mathf.InverseLerp(s.handsPartFace.x, s.handsPartFace.y, facing) : 0f, 1f - Mathf.Exp(-dt / 0.25f));
                handsOn = share >= (handsOn ? 0.02f : s.handsPartFrom); if (!handsOn) share = 0f;
            }
            else
            {
                if (!handsOn && can && !handsWait && HandsW >= s.handsOnAt) handsOn = true; else if (handsOn && (!can || HandsW <= s.handsOffAt)) handsOn = false;
                handsFull = handsOn; share = handsOn ? 1f : 0f;
            }
            HandsShare = share;
            if (layerHands < 0) { handsLayerW = 0f; return; }
            float to = handsOn && (stowW > 0.55f || !RifleOn) ? share : 0f; // the rifle is on his back before his hands go down
            handsLayerW = Mathf.MoveTowards(handsLayerW, to, dt / Mathf.Max(0.05f, to > handsLayerW ? s.handsInS : can ? s.handsOutS : 0.12f)); Anim.SetLayerWeight(layerHands, Mathf.SmoothStep(0f, 1f, handsLayerW));
            bool back = moving && dir.y < -0.35f; handsSign = Mathf.MoveTowards(handsSign, back && s.handsDownReverse ? -1f : 1f, dt * 5f);
            handsDir = Mathf.MoveTowards(handsDir, back && !s.handsDownReverse ? -1f : s.handsRun ? 1f : 0f, dt * 3f);
            float nat = handsDir < -0.5f ? s.handsBackSpeed : handsDir > 0.5f ? s.handsRunSpeed : s.handsCrawlSpeed; { var st = StanceNow(); if (st != null && st.speed > 0.05f) nat = st.speed * Mathf.Clamp(s.handsStride, 0.2f, 1f); } // the loop's own ground speed (read from its limbs), and the share of its stride he takes
            float along = Walker.Controller.velocity.magnitude; // on a slope the clip's ground speed is his speed along the slope, not the level share of it
            HandsClipSpeed = moving && nat > 0.05f ? nat * Mathf.Clamp(along / nat, s.handsRateMin, s.handsRateMax) : 0f; handsRateNow = (nat > 0.05f ? HandsClipSpeed / nat : 0f) * handsSign;
            // the loop's time is kept here and set every frame (a negative speed in the Animator wrapped its time when the speed came back through zero: the whole pose jumped)
            float loop = handsDir >= 0f ? Mathf.Lerp(Len("crawl"), Len("crawl run"), handsDir) : Mathf.Lerp(Len("crawl"), Len("crawl back"), -handsDir);
            handsTime = Mathf.Repeat(handsTime + handsRateNow * dt / Mathf.Max(0.1f, loop), 1f); HandsPhase = handsTime;
            Anim.SetFloat(pHandsDir, handsDir); Anim.SetFloat(pHandsRate, 0f); if (handsLayerW > 0f) Anim.Play(hHands, layerHands, handsTime);
        }
        /// <summary>On his hands he faces up the slope. False: the usual facing (the view).</summary>
        bool HandsFacing(out float yaw)
        {
            yaw = BodyYaw; if (!handsFull || Settings.handsFaceDegS <= 0f) return false;
            var up = new Vector3(-slopeN.x, 0f, -slopeN.z); if (up.sqrMagnitude < 0.04f) return true; // nearly level under him: he keeps the way he faces
            yaw = Mathf.Atan2(up.x, up.z) * Mathf.Rad2Deg; return true;
        }

        // LateUpdate, before the limbs: the body is laid on the slope (about his feet's place)
        void HandsTilt()
        {
            float w = Mathf.SmoothStep(0f, 1f, HandsLayerW);
            if (w <= 0.001f || !hips) { handsTiltDeg = 0f; handsHip = 0f; return; }
            var p = transform.position; var q = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, slopeN), Settings.handsPitch * w);
            handsTiltDeg = Quaternion.Angle(Quaternion.identity, q) * Mathf.Sign(Vector3.Dot(transform.forward, new Vector3(-slopeN.x, 0f, -slopeN.z)) + 1e-4f);
            hips.position = p + q * (hips.position - p); hips.rotation = q * hips.rotation;
        }

        MixSettings.HandsStance StanceNow()
        {
            string n = handsDir < -0.5f ? "crawl back" : handsDir > 0.5f ? "crawl run" : "crawl"; var l = Settings.handsStance;
            for (int i = 0; i < l.Count; i++) if (l[i].clip == n && l[i].win != null && l[i].win.Length == 4) return l[i];
            return null;
        }
        static bool InWin(Vector2 w, float ph) { if (w.y >= 0.999f) return true; if (w.y <= 0f) return false; float d = Mathf.Repeat(ph - w.x, 1f); return d < w.y; }

        // LateUpdate, after the tilt: each hand and foot on the real ground
        void HandsLimbs()
        {
            var s = Settings; float dt = Time.deltaTime;
            // 2e: a limb is held whole or not at all (a stoop that stays part of the way down must not hold its feet and hands by half): each pair comes in over a time once the pose is far enough down
            limbFeet = HandsLayerW >= (limbFeet ? 0.25f : 0.3f); limbHands = HandsLayerW >= (limbHands ? s.handsTouchAt - 0.03f : s.handsTouchAt);
            limbFeetW = Mathf.MoveTowards(limbFeetW, limbFeet ? 1f : 0f, dt / 0.2f); limbHandsW = Mathf.MoveTowards(limbHandsW, limbHands ? 1f : 0f, dt / 0.25f);
            float wH = Mathf.SmoothStep(0f, 1f, limbHandsW), wF = Mathf.SmoothStep(0f, 1f, limbFeetW);
            if (HandsLayerW <= 0.001f) { limbFeetW = limbHandsW = 0f; limbFeet = limbHands = false; }
            if (handsLean > 0.002f && spine && s.handsLeanDeg > 0f) { float dg = s.handsLeanDeg * handsLean * (1f - Mathf.Clamp01(AimLayerW)) * (1f - Mathf.Clamp01(HandsLayerW)); var axl = transform.right; spine.rotation = Quaternion.AngleAxis(dg * 0.6f, axl) * spine.rotation; if (chest) chest.rotation = Quaternion.AngleAxis(dg * 0.4f, axl) * chest.rotation; var hd = Anim.GetBoneTransform(HumanBodyBones.Head); if (hd) hd.rotation = Quaternion.AngleAxis(-dg * 0.6f, axl) * hd.rotation; }
            if (HandsLayerW <= 0.001f || layerHands < 0 || !handL || !handR || !toeL || !toeR || !armL || !armR || !upL || !upR) { for (int i = 0; i < 4; i++) grip[i] = default; handsHip = 0f; return; }
            var st = StanceNow(); bool moving = Mathf.Abs(handsRateNow) > 0.001f;
            float len = handsDir < -0.5f ? Len("crawl back") : handsDir > 0.5f ? Len("crawl run") : Len("crawl");
            // the body rides the height of the limbs the clip has down: how far the real ground under them is from where the clip has them, along the slope's normal
            {
                float sum = 0f; int n = 0;
                for (int i = 0; i < 4; i++) { var c = HandsBone(i); bool down = st == null || !moving || InWin(st.win[i], HandsPhase); if (!down || !Surf(c.position, out var g, out var gn)) continue; sum += Vector3.Dot(g - c.position, slopeN) + Mathf.Max(st != null ? st.low[i] : 0f, i < 2 ? 0.05f : 0.02f); n++; }
                float want = n > 0 ? Mathf.Clamp(sum / n, -0.3f, 0.3f) : 0f; handsHip = Mathf.Lerp(handsHip, want, 1f - Mathf.Exp(-dt / 0.18f));
                hips.position += slopeN * (handsHip * wF);
                // 2f: the loop is a bear crawl (hips high, chest 45 deg off the ground): his hips are brought down toward the slope and his back bent down to it, his head kept up; the held hands and feet stay where they are (the limbs bend more)
                float lowW = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.5f, 1f, HandsLayerW)); hips.position -= slopeN * (s.handsLow * lowW);
                if (spine && s.handsSpineDeg != 0f) { var ax = Vector3.Cross(slopeN, transform.forward).normalized; if (ax.sqrMagnitude > 0.5f) { spine.rotation = Quaternion.AngleAxis(s.handsSpineDeg * lowW, ax) * spine.rotation; var hd = Anim.GetBoneTransform(HumanBodyBones.Head); if (hd) hd.rotation = Quaternion.AngleAxis(-s.handsSpineDeg * 0.8f * lowW, ax) * hd.rotation; } }
            }
            if (!s.handsPlant) { for (int i = 0; i < 4; i++) grip[i] = default; return; }
            for (int i = 0; i < 4; i++)
            {
                bool hand = i < 2; float w = hand ? wH : wF; ref var k = ref grip[i];
                Transform a = i == 0 ? armL : i == 1 ? armR : i == 2 ? upL : upR, b = i == 0 ? foreL : i == 1 ? foreR : i == 2 ? loL : loR, e = i == 0 ? handL : i == 1 ? handR : i == 2 ? ftL : ftR, c = HandsBone(i);
                if (w <= 0.001f || !a || !b || !e) { k = default; continue; }
                var cp = c.position; float low = Mathf.Max(st != null ? st.low[i] : 0f, hand ? 0.05f : 0.02f); bool want = st == null || !moving || InWin(st.win[i], HandsPhase);
                if (!hand && s.handsAcrossFeet < 1f) { var rt = Vector3.Cross(slopeN, transform.forward).normalized; cp -= rt * (Vector3.Dot(cp - hips.position, rt) * (1f - s.handsAcrossFeet)); } // 2f: the loop has his feet wide apart (from behind, the play view, a frog squat; worst going across): they are set nearer under him, in every direction (across plays the same loop)
                var shown = k.Has ? k.Shown : cp; // where the limb was shown last (before this frame's change of mind)
                float reach = (Vector3.Distance(a.position, b.position) + Vector3.Distance(b.position, e.position)) * s.handsPullShare; var root = a.position + (c.position - e.position);
                if (want && !k.On)
                {
                    if (Surf(cp, out var g, out var gn) && Vector3.Distance(root, g + gn * low) <= reach)
                    {
                        k.On = true; k.At = g + gn * low; k.Off = shown - k.At; k.T = 0f; HandsPlants++;
                        float far = k.Off.magnitude; k.Dur = moving ? Mathf.Clamp(far / 1.2f, 0.04f, 0.12f) : Mathf.Max(0.08f, s.handsSettleS); k.Lift = moving || far < 0.04f ? 0f : s.handsStepLift;
                    }
                }
                else if (k.On && (!want || Vector3.Distance(root, k.At) > reach))
                {
                    if (want) HandsPulled++;
                    float swing = st != null && Mathf.Abs(handsRateNow) > 0.01f ? (1f - st.win[i].y) * len / Mathf.Abs(handsRateNow) : 0.3f;
                    k.On = false; k.Off = shown - cp; k.T = 0f; k.Dur = Mathf.Clamp(swing * s.handsSwingShare, 0.1f, 0.6f); k.Lift = s.handsStepLift;
                }
                k.T += dt; float u = Ease(k); var normal = slopeN;
                var target = (k.On ? k.At : cp) + k.Off * (1f - u);
                if (k.Lift > 0f && k.T < k.Dur) target += slopeN * (k.Lift * Mathf.Sin(Mathf.Clamp01(k.T / k.Dur) * Mathf.PI));
                if (!k.On && Surf(target, out var g2, out var gn2)) { float h = Vector3.Dot(target - g2, gn2); if (h < low * 0.6f) target += gn2 * (low * 0.6f - h); normal = gn2; } // a limb in the air is kept out of the ground
                k.Shown = target; k.Has = true;
                var rot = e.rotation; TwoBone(a, b, e, Vector3.Lerp(e.position, e.position + (target - c.position), w), hand ? (Vector3?)null : transform.right); e.rotation = rot;
            }
        }
        static float Ease(Grip k) => k.Dur <= 0f ? 1f : Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(k.T / k.Dur));
    }
}
