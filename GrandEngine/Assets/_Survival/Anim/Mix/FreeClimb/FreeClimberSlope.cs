using GE.Survival.Core;
using GE.Survival.Move;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.AnimMix
{
    // CLIMB-2 B: no crawl. From the hands band's angle up he is on the slope with the wall climb's own movement and clips; bare hands hold to S.bareTo, the gear holds above it.
    // S.slope is the one switch: off, everything is as it was (the crawl, and the wall climb with the gear only)
    public sealed partial class FreeClimber
    {
        public bool Able => Gear || (S && S.slope && !S.slopeNeedsGear && !WalksSlopes); /* STEP-OVER-1: where he walks the slopes, bare hands climb none */ bool gearWas; float takeS = 0.35f; bool caughtNow;
        public float SlopeFrom => S.slopeFrom > 0f ? S.slopeFrom : Body && Body.Settings && Body.Settings.climb.handsFromDeg > 0f ? Body.Settings.climb.handsFromDeg : 42f;
        /// <summary>On a slope bare hands hold: its cost, its keys and its view are the slope's, not the wall's</summary>
        public bool OnSlope => S.slope && Now != Mode.Off && FaceDeg <= S.bareTo + 1f;

        // what the move rules' hands take: loose snow and rock, no ice, and packed snow only if S.slopePacked (it slides from 39 today: spikes are to fix that)
        string SlopeRefuses(Vector3 p, Vector3 n)
        {
            var g = Player.Ground; if (!g.Contains(p.x, p.z)) return null; float loose = g is IFirmGround f ? f.LooseDepth(p.x, p.z) : 0f, bare = Body && Body.Settings ? Body.Settings.ground.bareUnder : 0.03f; var k = g.Kind(p.x, p.z);
            if (k == GroundKind.Ice) return "ice"; if (DownOver) return null; if (loose >= bare || k == GroundKind.Rock || S.slopePacked) return null;
            // the snowed-over rim of a rock slope: with ground he can walk on just behind it, his hands go on through it
            var inw = -MixClimber.Flat(n).normalized; for (float d = 0.2f; d < S.slopeRim; d += 0.2f) if (LedgeFind.Down(Q, p + inw * d + Vector3.up * 1f, 2f, out _, out var gn, out _) && Deg(gn) < WalkTop - 1f) return null; return "packed snow";
        }
        // with slope climbing on he is never shown on his hands (the driver's own switch); off, it is as it was set
        bool handsWas = true;
        bool handsOff;
        void NoCrawl()
        {
            LiftStep(Time.deltaTime);
            HideHands(S.slope && (Able || WalksSlopes));
        }
        void HideHands(bool on)
        {
            if (on == handsOff || !Climber || !Climber.S) return;
            if (taking) return; // the ledge rules are the climb's own for a moment
            var rules = Climber.S.ledge;
            if (on) handsWas = rules.handsState;
            rules.handsState = on ? false : handsWas;
            handsOff = on;
        }

        // the climb driver slides him down any steep shape: not while he holds on
        bool slideWas = true;
        bool slideHeld;
        void SteepSlide(bool on)
        {
            if (on != slideHeld) return;
            if (!on) slideWas = Climber.SteepSlide;
            Climber.SteepSlide = on && slideWas;
            slideHeld = !on;
        }

        /// <summary>Space is the climb's while he is held, and at the foot of a slope he can hold it is no jump: walking in takes hold.
        /// Called before the climb driver reads the key; the body sets the flag again at the end of every frame.</summary>
        internal void KeepSpace()
        {
            if (!bound || !Climber.Act) return;
            Climber.Act.OnWall = Now != Mode.Off || taking || pushedOff; // FIGHT-LEAP-1
            bool back = Now == Mode.Off && !pushedOff && BackSpace();
            if (Now != Mode.Off || taking || pushedOff || back || AtSlope()) Climber.Act.NoJump = true;
        }
        bool AtSlope()
        {
            if (!S.slope || !Able || Mix.Climbing || Mix.ClimbExiting || !Player.Grounded) return false;
            var kb = Keyboard.current;
            if (kb == null || !kb.spaceKey.wasPressedThisFrame) return false;
            var p = Vector3.zero;
            var n = Vector3.up;
            string why = null;
            if (Under(ref p, ref n, ref why)) return true;
            var dir = Held();
            if (dir == Vector3.zero) dir = MixClimber.Flat(Mix.transform.forward).normalized;
            if (Look(dir, out _, out n, out _) && Deg(n) <= S.bareTo + 1f) return true;
            // a low slope is still out of reach at the hips when his toes are at its foot
            for (float d = 0.3f; d < 1f; d += 0.2f)
            {
                var from = Player.transform.position + dir * d + Vector3.up * 1.4f;
                if (!LedgeFind.Ray(Q, from, Vector3.down, 1.8f, out var h)) continue;
                float deg = Deg(h.normal);
                if (deg >= WalkTop && deg <= S.bareTo + 1f && Refuses(h) == null) return true;
            }
            return false;
        }

        // W is where he looks: with the view swung round to look down, W takes him down
        // looking along the slope, W is a way sideways and the small part of it up or down is dropped. Where the side is refused
        // (the end of a snow bank) that left him hanging with W held (HANG-PORT-1): W then takes him on up, S on down, until he is past the place
        // Where up is refused as well (packed snow beside him and above him), W takes him down and round it: S always could
        float dropped;
        bool sideShut;
        Vector3 shutAt;
        const float ShutFor = 0.4f;
        const float UpWait = 0.8f;
        bool upShut;
        // his way leads down along the slope by this share of its way sideways (minus = down)
        float lean;
        // where the side is refused and his way leads clearly down, W takes him down at once, and keeps to that while it is refused:
        // on the edge between the two (109 to 111 deg off, the snow bank in the hull's mouth) W took him up and down in turns and he hung there
        bool leanDown;
        const float LeanFrom = 0.2f;
        const float LeanKept = 0.6f;
        float upT;
        Vector3 upAt;
        Vector3 openAt;
        // side and up are both refused and W takes him down: packed snow does not stop that. In snow he trod hard himself it lay on every side, and he hung in it
        bool DownOver => Now == Mode.On && sideShut && (upShut || leanDown) && dropped > 0f;
        void TurnKeys(ref Vector2 m)
        {
            dropped = 0f;
            Turned(ref m);
            if (dropped == 0f)
            {
                sideShut = false;
                upShut = false;
                leanDown = false;
                return;
            }
            if (sideShut && (P - shutAt).magnitude > ShutFor)
            {
                sideShut = false;
                openAt = P;
            }
            if (!sideShut)
            {
                // the side is open again: he got past it. Counted only while he goes sideways: swaying on the way down is not getting past
                if (upShut && Mathf.Abs(Vector3.Dot(P - openAt, R)) > 0.3f) upShut = false;
                return;
            }
            if (dropped > 0f && !upShut)
            {
                upT += Time.deltaTime;
                if ((P - upAt).magnitude > 0.05f)
                {
                    upAt = P;
                    upT = 0f;
                }
                if (upT > UpWait)
                {
                    // no way down either: then up is tried
                    if (leanDown) leanDown = false;
                    else upShut = true;
                    upT = 0f;
                }
            }
            m = new Vector2(0f, upShut || leanDown ? -1f : dropped);
        }
        // the way sideways is refused here: by the look to the side, or by where his body would come to
        void ShutSide()
        {
            if (dropped == 0f || sideShut) return;
            sideShut = true;
            leanDown = dropped > 0f && lean < -LeanFrom;
            shutAt = P;
            upAt = P;
            upT = 0f;
        }
        void Turned(ref Vector2 m)
        {
            float key = m.y > 0f ? 1f : m.y < 0f ? -1f : 0f;
            if (!OnSlope || m == Vector2.zero || !Cam || topView || flip || keyKept || playT > 0f) return; float a = Mathf.DeltaAngle(yaw, Cam.Yaw); if (Mathf.Abs(a) < 30f) return; // near enough: straight up stays straight up
            var v = Quaternion.Euler(0f, a, 0f) * new Vector3(m.x, 0f, m.y); m = new Vector2(v.x, v.z); if (Mathf.Abs(m.x) < 0.35f * Mathf.Abs(m.y)) m.x = 0f;
            lean = Mathf.Abs(m.x) > 0.01f ? m.y / Mathf.Abs(m.x) : 0f;
            // once the side is refused the edge is wider, so that a sway of a degree or two does not switch the keys over
            if (Mathf.Abs(m.y) >= (sideShut ? LeanKept : 0.35f) * Mathf.Abs(m.x)) return;
            // by the key, not by the small part itself: that turns over with every bend of the slope and he swayed up and down in one place
            dropped = key;
            m.y = 0f;
        }

        // the hands' cost of today: by the metre of height, and holding still gives a share of the rest's refill back. Above it, over a few degrees, the wall's cost
        float lowY = float.NaN;
        // B18: a metre sideways on a slope costs what a metre up costs (it cost nothing: a full bar was 200 m of slope)
        Vector3 lowAt;
        /// <summary>What a metre on a slope costs now, up or sideways</summary>
        public float SlopeMetreCost => Body && Body.Settings ? Body.Settings.climb.staminaPerMetreUp * Body.Settings.climb.handsStaminaMul * S.slopeCost : 0f;
        // B22 (Coder 2's real keys: the row said 0.50 a metre, up cost 0.75, sideways 0.6, down 0.36). His hold point wavers a few cm up, down and sideways on the rock
        // as he goes, and every waver up or sideways was paid for. Height and the way sideways are paid past a slack of LowSlack only: wavering inside it is free
        // sideways his hips swing about 20 cm with every reach: the slack there is wider
        const float LowSlack = 0.12f, LowSlackSide = 0.25f;
        float paidY, latS, latLo, latHi;
        /// <summary>For the gate: the stamina paid for height and for the way sideways on slopes, and how often the count began anew</summary>
        public float LowPaidUp, LowPaidSide;
        public int LowResets;
        void LowPay(float rate)
        {
            float y = Hips.y;
            if (float.IsNaN(lowY) || Now != Mode.On)
            {
                lowY = y;
                paidY = y;
                lowAt = Hips;
                LowResets++;
                latS = 0f;
                latLo = -LowSlackSide * 0.5f;
                latHi = LowSlackSide * 0.5f;
                return;
            }
            lowY = y;
            if (y > paidY)
            {
                Drain((y - paidY) * rate);
                LowPaidUp += (y - paidY) * rate;
                paidY = y;
            }
            else if (y < paidY - LowSlack) paidY = y + LowSlack;
            var ax = Vector3.Cross(U, N);
            float step = ax.sqrMagnitude > 1e-6f ? Vector3.Dot(Hips - lowAt, ax.normalized) : 0f;
            lowAt = Hips;
            // a jump of the point is no climbing
            if (Mathf.Abs(step) >= 0.5f) return;
            latS += step;
            if (latS > latHi)
            {
                Drain((latS - latHi) * rate);
                LowPaidSide += (latS - latHi) * rate;
                latHi = latS;
                latLo = latS - LowSlackSide;
            }
            else if (latS < latLo)
            {
                Drain((latLo - latS) * rate);
                LowPaidSide += (latLo - latS) * rate;
                latLo = latS;
                latHi = latS + LowSlackSide;
            }
        }
        bool LowDrain(Vector2 m, float dt)
        {
            if (!OnSlope || !Body || Now == Mode.Push || !Body.Settings) { lowY = float.NaN; return false; } var c = Body.Settings.climb; var r = Body.Settings.stamina; LowPay(c.staminaPerMetreUp * c.handsStaminaMul * S.slopeCost);
            if (m == Vector2.zero && Now == Mode.On && !NoRest) { Body.Stamina = Mathf.Min(Mathf.Max(Body.Stamina, Mathf.Min(Body.Top, r.max)), Body.Stamina + r.refillRest * c.handsRestRegen * dt); if (Body.Exhausted && Body.Stamina >= r.recoverAt) Body.Exhausted = false; }
            return true;
        }

        /// <summary>The slope under his feet, too steep to walk: whichever way he goes on it (along it, or down over its top edge) he goes down on it, facing it</summary>
        bool Under(ref Vector3 p, ref Vector3 n, ref string why)
        {
            if (!Gear && GoesDown(Held()))
            {
                why = "he goes down it on his feet";
                return false;
            }
            if (!S.slope || Mix.Climbing) return false; var feet = Player.transform.position; if (!LedgeFind.Ray(Q, feet + Vector3.up * 0.6f, Vector3.down, 1.1f, out var h)) return false; float d = Deg(h.normal); if (d < WalkTop || d > S.bareTo + 1f) return false;
            var no = Refuses(h); if (no != null) { why = no; return false; } p = h.point + UpOn(h.normal) * S.slopeHipsUp; n = h.normal; if (!HoldAt(ref p, ref n, out no)) { why = no; return false; } if (Deg(n) < WalkTop || (!Gear && Deg(n) > S.bareTo + 1f)) return false; why = null; return true;
        }
        // BANK-PORT-1: the key points down the slope under his feet, by more than this off the level way along it (15 deg): with bare hands that is a walk down or a slide, no climb
        const float DownhillDot = 0.26f;
        bool GoesDown(Vector3 dir)
        {
            if (dir == Vector3.zero) return false;
            var feet = Player.transform.position;
            if (!LedgeFind.Ray(Q, feet + Vector3.up * 0.6f, Vector3.down, 1.1f, out var h)) return false;
            var down = MixClimber.Flat(h.normal);
            return down.sqrMagnitude > 1e-6f && Vector3.Dot(down.normalized, dir) > DownhillDot;
        }
        /// <summary>Walking over the top of a slope he can hold: he takes it from the brink, at the first place down it where both hands find it (he went over on his feet, slid, and caught it at 4 m/s)</summary>
        bool Brink(Vector3 dir, ref Vector3 p, ref Vector3 n)
        {
            // BANK-PORT-1: with bare hands he walks over it
            if (!Gear) return false;
            if (!S.slope || Mix.Climbing || !Player.Grounded) return false;
            var feet = Player.transform.position;
            if (Drop(feet, dir) < DownFrom) return false;
            // the turn on the edge is on its way (FromTop counts the key's 0.2 s)
            if (edgeT > 0f) return false;
            bool edge = false;
            for (float d = 0f; d < 1.7f; d += 0.15f)
            {
                if (!LedgeFind.Ray(Q, feet + dir * d + Vector3.up * 0.6f, Vector3.down, 3f, out var h)) return false;
                float deg = Deg(h.normal);
                if (deg < WalkTop)
                {
                    // flat again below the brink: a step down, no slope
                    if (edge) return false;
                    continue;
                }
                // a steeper face is not walked onto, with the gear either: from its top Space turns him round to hold it
                if (deg > S.bareTo + 1f) return false;
                if (Vector3.Dot(MixClimber.Flat(h.normal).normalized, dir) < 0.5f) return false;
                // the brink is still ahead of him: he walks on
                if (!edge && d > 0.5f) return false;
                edge = true;
                if (Refuses(h) != null) return false;
                var q = h.point;
                var qn = h.normal;
                if (!HoldAt(ref q, ref qn, out _)) continue;
                if (Deg(qn) < WalkTop) continue;
                p = q;
                n = qn;
                return true;
            }
            return false;
        }
        // ---- out of stamina on a slope: there is no air to fall through, so the height he loses going down it is judged as a fall
        bool tumbling;
        float tumbleTop, tumblePaid, tumbleStand, tumbleWasY;
        int tumbleFalls;
        /// <summary>How many times he lost his hold on a slope, tired; the height the last one cost him, m; its hurt</summary>
        public int Tumbles { get; private set; }
        public float LastTumbleM { get; private set; }
        public float LastTumbleHurt { get; private set; }
        /// <summary>He came to rest after losing his hold on a slope: the height lost, m; the loose snow where he stopped, m; the hurt by the fall rules. Who keeps his health listens here, as to MoveBody.Fell</summary>
        public event System.Action<float, float, float> Tumbled;
        void Tumble()
        {
            float top = Player.transform.position.y;
            var n = N;
            // where he was drawn stays where it was, wherever the walker is put
            var drawn = Player.transform.position + drawnOff;
            tumbleNow = true;
            LetGo("out of stamina: he loses his hold");
            tumbleNow = false;
            drawnOff = drawn - Player.transform.position;
            TumbleFrom(top, Body.Falls, n);
        }
        void TumbleStep(float dt)
        {
            if (!tumbling) return;
            // a drop on the way was judged by the walker's own fall rule: not paid twice
            if (Body.Falls != tumbleFalls)
            {
                tumbleFalls = Body.Falls;
                tumblePaid += Body.LastFallHurt;
            }
            var feet = Player.transform.position;
            if ((feet - downWas).magnitude > 3f)
            {
                // he was put somewhere else (a lane key, a new start): nothing to pay
                TumbleEnd();
                return;
            }
            // it ends where he is on ground he can walk on and no longer going (the slope's foot, a shelf, a hollow), or holds on again
            bool stands = Player.Grounded && !downSteep && downV < 0.3f && Mathf.Abs(feet.y - tumbleWasY) < 0.3f * dt;
            tumbleWasY = feet.y;
            tumbleStand = stands ? tumbleStand + dt : 0f;
            if (lying == Lie.None) MoveAct.KnockedUntil = Mathf.Max(MoveAct.KnockedUntil, Time.time + 0.1f);
            if (tumbleStand < 0.25f && Now == Mode.Off && !DownStuck(dt)) return;
            TumbleEnd();
            float drop = tumbleTop - feet.y;
            if (drop < 0.5f || Body.Settings == null) return;
            float loose = Body.LooseUnder(feet.x, feet.z);
            float hurt = Mathf.Max(0f, Body.Settings.fall.Hurt(drop, loose) - tumblePaid);
            LastTumbleM = drop;
            LastTumbleHurt = hurt;
            Tumbles++;
            Tumbled?.Invoke(drop, loose, hurt);
        }
        /// <summary>A way down taller than this is climbed down, a lower one he walks or drops off, m. A stand-in: Coder 5 owns the live setting, and this accessor is the one place to read it</summary>
        // the walker's own setting (Coder 5, ANIM-3): from this height on, walking at an edge is the climb down; 0 switches that off
        float DownFrom
        {
            get
            {
                float m = Climber != null && Climber.S ? Climber.S.ledge.downFromM : 2f;
                return m > 0f ? m : float.PositiveInfinity;
            }
        }
        /// <summary>How far down the first ground he could stand on is, going on the way he walks: from his feet, m (99: none within 12 m)</summary>
        float Drop(Vector3 feet, Vector3 dir)
        {
            // a slope's own soft patches are not its foot: two samples running, well under the walking limit
            int flat = 0;
            for (float d = 0.3f; d < 12f; d += 0.3f)
            {
                bool hit = LedgeFind.Ray(Q, feet + dir * d + Vector3.up * 0.5f, Vector3.down, 60f, out var h);
                float down = hit ? feet.y - h.point.y : 0f;
                // down < 0.3: still the top he stands on
                if (!hit || Deg(h.normal) >= WalkTop - 6f || down < 0.3f)
                {
                    flat = 0;
                    continue;
                }
                flat++;
                if (flat >= 2) return down;
            }
            return 99f;
        }
        bool StandHere(string how, float most = 0f)
        {
            if (!LedgeFind.Down(Q, Hips, 1.3f, out var g, out var gn, out _) || Deg(gn) >= (most > 0f ? most : HandsTop)) return false; return Stand(g, how);
        }
        /// <summary>To the side the slope is flat enough to walk: he walks out of it</summary>
        bool OffSide(Vector3 side)
        {
            for (float d = 0.35f; d < 0.8f; d += 0.2f) if (LedgeFind.Down(Q, Hips + side * d + Vector3.up * 0.3f, 1.6f, out var g, out var gn, out _) && Deg(gn) < WalkTop - 1f && Keeps(g)) return Stand(g, "walks out to the side"); return false;
        }

        // the lower the slope, the more he carries his weight on his feet: hips up off it, chest bent down to it, arms bent, the head still up
        float liftW, downW; Vector3 bowAt; Transform spineB, neckB; Vector3 Lifted() => N * (S.slopeOut * liftW);
        void LiftStep(float dt) { float to = S.slope && (Now == Mode.On || Now == Mode.Corner) ? Mathf.InverseLerp(S.bareTo + 2f, SlopeFrom, FaceDeg) : 0f; liftW = Mathf.MoveTowards(liftW, to, dt / 0.35f); }
        void Bow()
        {
            if (!spineB) { spineB = Mix.Anim.GetBoneTransform(HumanBodyBones.Spine); neckB = Mix.Anim.GetBoneTransform(HumanBodyBones.Neck); if (!neckB) neckB = Mix.Anim.GetBoneTransform(HumanBodyBones.Head); }
            float dt = Mathf.Max(1e-4f, Time.deltaTime), v = Vector3.Dot(shown - bowAt, U) / dt; bowAt = shown; downW = Mathf.MoveTowards(downW, v < -0.12f && v > -3f ? 1f : 0f, dt / 0.35f);
            float a = S.slopeBow * liftW * Ease, up = a * 0.8f + S.slopeHead * downW * liftW * Ease; if (!spineB || (Mathf.Abs(a) < 0.05f && up < 0.05f)) return;
            var ax = Vector3.Cross(U, -N).normalized;
            spineB.rotation = Quaternion.AngleAxis(a, ax) * spineB.rotation;
            if (neckB) neckB.rotation = Quaternion.AngleAxis(-up, ax) * neckB.rotation;
        }

        // B32: let go, MixBody holds his hips over the walker and gives them to the fall's pose, which sits half a metre lower, in the blend's last frames (15 cm in one).
        // They go up or down against his own fall by no more than this, and take the rest up in the next frames
        const float DropMs = 4.8f, DropMostS = 0.9f;
        bool dropping;
        float dropT, dropY, dropWalkY;
        void DropBegin(Vector3 from, string how)
        {
            // a push-off has its own speed up and out; off a slope he is down again before that is over (his hips went 31 to 37 cm in a frame there)
            dropping = how != "pushed off" || FaceDeg <= DownMostDeg;
            dropT = 0f;
            dropY = from.y;
            dropWalkY = Player.transform.position.y;
        }
        Vector3 DropSoft(Vector3 to, float dt)
        {
            if (!dropping) return to;
            float walkY = Player.transform.position.y;
            float walked = walkY - dropWalkY;
            dropWalkY = walkY;
            dropT += dt;
            if (taking || Now != Mode.Off || Mix.Climbing || dropT > DropMostS || Mathf.Abs(walked) > 1f)
            {
                dropping = false;
                return to;
            }
            float most = DropMs * dt;
            // the walker goes up here only where he was let go inside the block's edge and is pushed out of it (16 cm in one frame): that is not followed at once
            float y = Mathf.Clamp(to.y, dropY + Mathf.Min(0f, walked) - most, dropY + most);
            // the blend is over and he is where the pose has him
            if (fade <= 0f && Mathf.Abs(y - to.y) < 0.002f) dropping = false;
            dropY = y;
            to.y = y;
            return to;
        }

        // stepping off onto his feet, the way out lifts the body in its first frame till the lower toe is on the ground (MixBody, 10 to 25 cm where that toe was still down the slope).
        // The hips start from where they were drawn and take that up over a quarter of a second
        const float StepOffS = 0.25f;
        bool stepOff;
        float stepY;
        float stepT = StepOffS;
        Vector3 StepOff(Vector3 to, float dt)
        {
            if (stepOff)
            {
                stepOff = false;
                stepY = Mathf.Clamp(shown.y - to.y, -0.35f, 0.35f);
                stepT = 0f;
            }
            if (stepT >= StepOffS || taking) return to;
            stepT += dt;
            float left = 1f - Mathf.SmoothStep(0f, 1f, stepT / StepOffS);
            return to + Vector3.up * (stepY * left);
        }
    }
}
