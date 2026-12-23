using GE.Survival.Core;
using GE.Survival.Move;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.AnimMix
{
    // ANIM-2: the climb driver on real ground. One key (Space): LedgeFind reads what is in front of him; the height picks the clip; the clip is put so its edge is the real crest;
    // every hand goes to the real surface where the clip wants it (its own crest, its own face point), every foot the clip has down stands on what is really under it.
    // Nothing here is a fixed number: the limits are S.ledge (live), the walk / hands / refused angles are the move rules' own.
    public sealed partial class MixClimber
    {
        public bool World; public MoveAct Act; public MoveBody Body;
        public System.Func<float, float, float> FirmY, SnowTopY; // over the height grid: the firm support, the loose snow's top (null: the walker's support)
        public LedgeFind.Ledge LastLedge; public LedgeFind.Drop LastDrop; public string WorldNote { get; private set; } = "";
        /// <summary>ANIM-3: the last Space found a top under ledge.jumpTo in front: it was a jump</summary>
        public bool LowTop { get; private set; } /// <summary>ANIM-3: the last Space at a 2.0-2.4 m top was the jump with the catch to come; catches made that way; one is waited for</summary>
        public bool JumpCatch { get; private set; } public int JumpCatches { get; private set; } public bool CatchPending => catchUntil > 0f; float catchUntil, catchTop, catchPrevY; Vector3 catchFwd; /// <summary>ANIM-3: climbs down begun by walking at an edge</summary>
        public int AutoDowns { get; private set; } float spaceT = -9f, downHeldT; bool autoDown; public int DownCancels { get; private set; }
        public int Starts { get; private set; } public int AirCatches { get; private set; } public int Refused { get; private set; } public bool TestKey; public Vector3 TestDir;
        public float HandErrCm { get; private set; } public string HandErrAt { get; private set; } = ""; public float HandsW { get; private set; } public float SlopeDeg { get; private set; } public bool HandsTopNow { get; private set; }
        float downH, viewTurned; public System.Func<float> ViewYaw; /* 2c2: the camera's yaw now, for the view to end behind him */ public System.Action<float> TurnView; // ANIM-2b: the host turns the camera's yaw by this many degrees (the view goes round with him on the edge)
        float baseY, tapT = -9f; LedgeFind.Query q; static readonly Collider[] cols = new Collider[24];

        public LedgeFind.Query Query()
        {
            if (q == null)
            {
                q = new LedgeFind.Query { Ignore = Player.transform, Ignore2 = Mix.transform };
                q.Support = (x, z) => Player.SupportHeight(x, z);
                q.HandY = (x, z) => { float firm = FirmY != null ? FirmY(x, z) : Player.SupportHeight(x, z), top = SnowTopY != null ? SnowTopY(x, z) : firm; return Mathf.Max(firm, top - S.ledge.handSink); };
                Mix.HandSurface = WorldHand; Mix.ClimbTopY = p => {   // the real top under the hand (a hand still out in front of the edge: the top just past the edge, on its own side of him)
                    if (!LastLedge.Ok) return float.NaN; var L = LastLedge; float inD = Vector3.Dot(p - L.Crest, L.Into); var x = inD < 0.05f ? p + L.Into * (0.05f - inD) : p; x.y = L.Crest.y + 0.5f;
                    return LedgeFind.Down(q, x, 1f, out var top, out var tn, out _, true) && Vector3.Angle(tn, Vector3.up) <= q.TopMaxDeg + 10f ? top.y : float.NaN; }; Mix.FaceDepth = (p, into) => { if (!LedgeFind.Ray(q, p - into * 1f, into, 1f, out var fh) || fh.normal.y >= 0.5f || !LedgeFind.Ray(q, p + Vector3.up * 4f, Vector3.down, 4f, out var th)) return 0f; return (1f - fh.distance) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.02f, 0.2f, th.point.y - p.y)); }; Mix.ClimbFloor = p => LedgeFind.Down(q, p + Vector3.up * 0.45f, 1.3f, out var f, out _, out _) ? f.y : p.y - 2f;
            }
            var cl = Body && Body.Settings ? Body.Settings.climb : null; q.R = S.ledge;
            q.HandsFromDeg = cl != null && cl.handsFromDeg > 0f ? cl.handsFromDeg : 42f; float handsTo = cl != null && cl.handsFromDeg > 0f ? cl.handsToDeg : 45f;
            q.TopMaxDeg = S.ledge.topMaxDeg > 0f ? S.ledge.topMaxDeg : handsTo; q.WallFromDeg = S.ledge.wallFromDeg > 0f ? S.ledge.wallFromDeg : handsTo;
            return q;
        }
        // the floor the climb began on, under a point (the bench's ground); and what is really under a point from the level the chain is on
        float WorldBase(float x, float z) => LedgeFind.Down(Query(), new Vector3(x, baseY + 0.4f, z), 8f, out var p, out _, out _) ? p.y : baseY;
        Collider WorldUnder(Vector3 p) => LedgeFind.Ray(Query(), p + Vector3.up * 0.6f, Vector3.down, 4f, out var h) ? h.collider : null; // 2f: what he would be standing on there
        float WorldSupport(Vector3 p) { float y = Mathf.Max(p.y, chainY) + 0.5f; return LedgeFind.Down(Query(), new Vector3(p.x, y, p.z), y - baseY + 4f, out var f, out _, out _) ? f.y : WorldBase(p.x, p.z); }
        bool WorldPen(out Vector3 dir, out float dist)
        {
            dir = Vector3.zero; dist = 0f; var cc = Player.Controller; if (!cc) return false; Physics.SyncTransforms(); var p = Player.transform.position; float r = cc.radius;
            int n = Physics.OverlapCapsuleNonAlloc(p + Vector3.up * (r + 0.05f), p + Vector3.up * Mathf.Max(r + 0.06f, cc.height - r), r + 0.02f, cols, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var c = cols[i]; if (!c || c == cc || c.transform.IsChildOf(Player.transform) || c.transform.IsChildOf(Mix.transform)) continue;
                if (c is MeshCollider mc && !mc.convex) continue; // no depth to be had from an open mesh: the places he is put on are found by casts
                if (Physics.ComputePenetration(cc, p, Player.transform.rotation, c, c.transform.position, c.transform.rotation, out var d, out float di) && di > dist) { dist = di; dir = d; }
            }
            return dist > 0f;
        }
        void WorldClear(float yaw)
        {
            for (int i = 0; i < 3; i++)
            {
                if (!WorldPen(out var d, out float dist) || dist < 0.001f) return;
                d.y = 0f; if (d.magnitude < 0.2f) return; Tp(Player.transform.position + d.normalized * (dist + 0.03f), yaw); ClearedCm = Mathf.Max(ClearedCm, dist * 100f);
            }
        }
        Vector3 HeldDir() { var m = Vector2.ClampMagnitude(Player.Move, 1f); if (m.magnitude < 0.3f) return Vector3.zero; return Flat(Quaternion.Euler(0f, Player.Yaw, 0f) * new Vector3(m.x, 0f, m.y)).normalized; }

        // the view goes round with him on the edge (bench and world alike)
        void ViewTick()
        {
            bool turning = Mix.Climbing && Mix.ClimbNow != null && Mix.ClimbNow.name == "climb drop to freehang" && !viewStay;
            if (!turning) ViewBack();
            if (!turning)
            {   // the turn-round was handed on before the view was all the way round (the low drop cuts it short): the rest follows, at an even rate. Not after a cut or a let-go back to his feet.
                if (viewTurned != 0f) { bool on = Mix.Climbing && Mix.ClimbNow != null && (Mix.ClimbNow.name == "climb braced drop turned" || Mix.ClimbNow.name == "climb freehang drop"); viewLeft = on ? -S.ledge.hangViewTurn - viewTurned : 0f; viewTurned = 0f; }
                if (viewLeft != 0f && TurnView != null) { float st = Mathf.MoveTowards(0f, viewLeft, S.ledge.hangViewRestDegS * Time.deltaTime); TurnView(st); viewLeft -= st; }
                return;
            }
            viewLeft = 0f;
            if (TurnView != null && S.ledge.hangViewTurn != 0f)
            {   // the clip turns him left about (yaw 43 -> -180): the view goes the same way round, eased, so the camera ends behind him and outside the wall
                float x = Mathf.InverseLerp(S.ledge.hangViewS.x, S.ledge.hangViewS.y, Mix.ClimbClipS), to = -S.ledge.hangViewTurn * (0.5f * x + 0.5f * Mathf.SmoothStep(0f, 1f, x)); if (to != viewTurned) { TurnView(to - viewTurned); viewTurned = to; }
            }
        }
        // 2c2: the drop turns him in the air (the braced drop lands him facing away from the wall) while the view had gone round to look at the wall: the player saw his front.
        // From the turn in the drop on, the view goes to where he faces, and is behind him by the time he has control (also after a cut or a let-go of a going-down)
        bool viewDown, viewBack, viewTap; float viewVel, viewBackT;
        void ViewBack()
        {
            if (viewStay) viewDown = viewBack = false; if (!viewDown) return; var R = S.ledge; bool busy = Mix.Climbing || Mix.ClimbExiting; string nm = Mix.Climbing && Mix.ClimbNow != null ? Mix.ClimbNow.name : "";
            if (!viewBack && (!busy || ((nm == "climb braced drop turned" || nm == "climb freehang drop") && Mix.ClimbClipS >= S.climbDropTurnFrom) || (nm == "climb down" && Mix.ClimbClipS >= R.viewBackDownAt * Mix.ClimbNow.length))) { viewBack = true; viewVel = 0f; viewBackT = 0f; }
            if (!viewBack) return;
            if (ViewYaw == null || TurnView == null || R.viewBackS <= 0f) { viewDown = viewBack = false; return; }
            viewLeft = 0f; viewTurned = 0f; var hips = Mix.Anim.GetBoneTransform(HumanBodyBones.Hips); float cur = ViewYaw(), to = !float.IsNaN(SquareYaw) ? SquareYaw : Mix.Climbing && hips ? Heading(Flat(hips.forward)) : Player.Yaw; // 2c3: square to the wall (it followed his hips, which land turned 46-52 deg)
            float nx = Mathf.SmoothDampAngle(cur, to, ref viewVel, R.viewBackS, viewTap ? R.viewBackTapDegS : R.viewBackDegS, Time.deltaTime); TurnView(Mathf.DeltaAngle(cur, nx));
            if (!busy) { viewBackT += Time.deltaTime; if (Mathf.Abs(Mathf.DeltaAngle(nx, to)) < 0.5f || viewBackT > R.viewBackEndS) viewDown = viewBack = false; }
        }
        /// <summary>ANIM-3: both toes still over the top he stands on (the walker has not left it): the climb down can be dropped with the body where it is</summary>
        bool FeetOnTop() { var A = Mix.Anim; float y = Player.transform.position.y; foreach (var b in new[] { HumanBodyBones.LeftToes, HumanBodyBones.RightToes }) { var t = A.GetBoneTransform(b); if (!t || Mathf.Abs(SupportAt(t.position) - y) > 0.15f || t.position.y - y > 0.3f || t.position.y - y < -0.1f) return false; } return true; }
        float viewLeft; bool downBraced, downFall; public int DownFalls { get; private set; }
        readonly object handsKey = new object(); public float HandsCap { get; private set; } = 1f;
        /// <summary>2f: he slides down a shape's face that is steeper than the hands top. A climb that holds him on such a face (gear) turns this off while it does.</summary>
        public bool SteepSlide = true; public bool SteepSliding { get; private set; } float steepV; readonly RaycastHit[] steepHits = new RaycastHit[8];
        bool mantleL, mantleR; public float mantleSeen;
        void WorldTick()
        {
            if (World && Mix && Mix.ClimbNow != null && Mix.ClimbNow.name == "climb low b" && !Mix.ClimbJoining)
            {   // ANIM-3: the mantle's feet come down on the real top, not the clip's flat one (on a top tilted 30 deg a toe was 25 cm inside it and jumped 28-33 cm when he was handed back)
                var R3 = S.ledge; float cs = Mix.ClimbClipS; var tl3 = Mix.Anim.GetBoneTransform(HumanBodyBones.LeftToes); var tr3 = Mix.Anim.GetBoneTransform(HumanBodyBones.RightToes);
                Vector3 On(Vector3 p) { p.y = TopY(p) + S.idleToeL.y; return p; }
                bool inR = cs >= R3.mantlePinR.x && cs < R3.mantlePinR.y;
                if (inR && !mantleR && tr3) { Mix.PinFoot(false, On(tr3.position)); mantleR = true; } else if (!inR && mantleR) { if (cs >= R3.mantlePinR.y) Mix.FreeFoot(false); mantleR = false; }
                if (cs >= R3.mantlePinL && !mantleL && tl3) { Mix.PinFoot(true, On(tl3.position)); mantleL = true; }
                mantleSeen = cs;
            }
            else mantleL = mantleR = false;
            if (Act) Act.InputOn = false; // one key, one reader: this driver takes Space and Left Ctrl, and hands the dive on
            var Q = Query(); float dt = Time.deltaTime; bool busy = Mix.Climbing || Mix.ClimbExiting;
            // the hands state comes in with the slope (it does not switch): from handsBlendDeg under the move rules' hands-from angle, in full at it
            SlopeDeg = LedgeFind.Ray(Q, Player.transform.position + Vector3.up * 0.6f, Vector3.down, 1.6f, out var gh) ? Vector3.Angle(gh.normal, Vector3.up) : 0f;
            // 2f: a face of a shape steeper than the hands top holds nobody (the move rules slide him only on the land's own height map): let go of W just
            // over the edge of a 65 deg face he stood on it on his hands, legs in the block, and W crept him down at the hands speed. He slides down its fall line.
            {
                var mv = Body && Body.Settings ? Body.Settings : null; float top = mv != null && mv.climb.handsFromDeg > 0f ? mv.climb.handsToDeg : 50f;
                /* what his capsule rests on (its rim: the ray under his middle reads the flat ground when he is left on the rim at a face's foot) */ float rad = Player.Controller.radius; var from = Player.transform.position + Vector3.up * (rad + 0.3f); float restDeg = 0f, restD = 9f; var restN = Vector3.up; Collider restC = null;
                int rn = Physics.SphereCastNonAlloc(from, rad * 0.95f, Vector3.down, steepHits, 0.3f + 0.12f, ~0, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < rn; i++) { var c = steepHits[i].collider; if (!c || c.transform.IsChildOf(Player.transform) || c.transform.IsChildOf(Mix.transform) || steepHits[i].distance <= 0f || steepHits[i].distance >= restD) continue; restD = steepHits[i].distance; restN = steepHits[i].normal; restC = c; }
                if (restC) restDeg = Vector3.Angle(restN, Vector3.up);
                bool steep = SteepSlide && !busy && S.ledge.steepSlideOverDeg > 0f && restC && restDeg >= top + S.ledge.steepSlideOverDeg && restDeg < 89f && !LedgeFind.IsTerrain(restC);
                if (steep)
                {
                    float sin = Mathf.Sin(restDeg * Mathf.Deg2Rad), acc = mv != null ? mv.slope.slideAccel : 6f, max = mv != null ? mv.slope.slideTop : 9f;
                    steepV = Mathf.Min(max, Mathf.Max(steepV, 0.5f) + acc * sin * dt); var down = Vector3.ProjectOnPlane(Vector3.down, restN).normalized;
                    Player.Controller.Move(down * steepV * dt); SteepSliding = true; SlopeDeg = 0f; /* no hands state on it */
                }
                else { steepV = 0f; SteepSliding = false; }
                /* at the edge of a top, his middle just over a face nobody can be on: he is on what his capsule rests on (he was on his hands there, bent over the edge) */ if (!steep && SlopeDeg >= top + S.ledge.steepSlideOverDeg && S.ledge.steepSlideOverDeg > 0f && !LedgeFind.IsTerrain(gh.collider)) SlopeDeg = Mathf.Min(SlopeDeg, restDeg);
            }
            float want = busy || !Player.Grounded || !S.ledge.handsState /* ANIM-3: the one switch: off, he is never shown on his hands (the wall-climb takes the slopes) */ ? 0f : Body && Body.Hands ? 1f : Mathf.InverseLerp(Q.HandsFromDeg - S.ledge.handsBlendDeg, Q.HandsFromDeg, SlopeDeg);
            HandsW = Mathf.MoveTowards(HandsW, want, dt / Mathf.Max(0.02f, S.ledge.handsS)); Mix.HandsW = HandsW;
            // ANIM-2d: his hands and feet are set on the real surface (colliders, and the height grid at the height he stands on)
            if (Mix.HandsCast == null) Mix.HandsCast = (Vector3 o, Vector3 d, float len, out Vector3 hp, out Vector3 hn) => { hp = o; hn = Vector3.up; if (!LedgeFind.Ray(Query(), o, d, len, out var hh)) return false; hp = hh.point; hn = hh.normal; if (LedgeFind.IsTerrain(hh.collider) && Query().Support != null) hp.y = Query().Support(hp.x, hp.z); return true; };
            // on his hands he goes down and across no faster than the move rules let him go up there (the rules slow only the way up)
            {
                float cap = 1f; var cl = Body && Body.Settings ? Body.Settings.climb : null;
                if (S.handsCapSpeed && cl != null && Body.Spec != null && Mix.OnHands && !Body.Hands && !busy)
                { float deg = Mathf.Clamp(SlopeDeg, cl.handsFromDeg, Mathf.Max(cl.handsFromDeg, cl.handsToDeg - 0.01f)); if (MoveRules.Hands(cl, deg, true, Body.Spec.walkSpeed, out float share, out _)) { var fv = Player.FlatVelocity; var dn = Flat(Mix.SlopeNormal); float along = fv.sqrMagnitude > 1e-4f && dn.sqrMagnitude > 1e-6f ? Mathf.Abs(Vector3.Dot(fv.normalized, dn.normalized)) : 1f; /* 2e: the rules' speed is along the slope: over the map it is less by the slope along his way */ cap = Mathf.Clamp01(MoveRules.HandsMapShare(share, Mathf.Atan(Mathf.Tan(deg * Mathf.Deg2Rad) * along) * Mathf.Rad2Deg) / Mathf.Max(0.01f, Body.SpeedShare)); } }
                HandsCap = cap; Player.SetSpeedShare(handsKey, cap);
            }
            // ANIM-3 (Lead 12-23, Coder 2's real keys): Space wins over the climb down the walk began, until his body has left the top (the first downCancelS of the clip): the climb is dropped and he jumps
            { var kb0 = Keyboard.current; if (Input && Input.enabled && kb0 != null && kb0.spaceKey.wasPressedThisFrame && autoDown && Mix.Climbing && !Mix.ClimbExiting && Mix.ClimbNow != null && (Mix.ClimbNow.name == "climb drop to freehang" || Mix.ClimbNow.name == "climb down") && Mix.ClimbTime < S.ledge.downCancelS /* real seconds since the climb down began: the clip joins slowly and stands near 0 s for the first 0.6 s */ && (Mix.ClimbTime < 0.12f /* he is still in his stride, a foot in the air: Space right as it began did nothing */ || FeetOnTop())) { var hipsC = Mix.Anim.GetBoneTransform(HumanBodyBones.Hips); Mix.ReleaseClimb(hipsC.position, Player.Yaw, S.ledge.downCancelBlendS, Mix.transform.rotation, true); /* the walker has not moved: the body blends from where it is to over it, into the jump */ Chain.Clear(); autoDown = false; DownCancels++; WorldNote = "the climb down dropped for a jump (Space)"; if (TurnView != null && viewTurned != 0f) TurnView(-viewTurned); /* the view goes back the way it had begun to turn */ viewTurned = viewLeft = 0f; viewDown = viewBack = false; SquareYaw = float.NaN; Player.SetSpeedShare(climbKey, 1f); if (Act) { Act.NoJump = false; spaceT = Time.time; Act.Jump("Space"); } return; } }
            if (!Mix.Climbing) autoDown = false;
            if (!Mix.Climbing) airHold = false; Player.Held = airHold; HangTick();
            if (turnLeft > 0f && (busy || MoveAct.Busy || !Player.Grounded)) TurnOff();
            if (busy || MoveAct.Busy) return;
            if (turnLeft > 0f) { turnLeft -= Time.deltaTime; if (turnLeft > 0f) return; Player.SetSpeedShare(turnKey, 1f); Key(turnInto); if (!Mix.Climbing && catchUntil <= 0f) Mix.FaceFree(); return; } // turned round: now the climb, or the jump and the catch
            if (Mix.TurningTo && catchUntil <= 0f && !Mix.ActFaces) Mix.FaceFree(); // the catch did not come
            AwayTick(); if (GapCatch()) return;
            if (catchUntil > 0f)
            {   // ANIM-3: the catch after the jump at a 2.0-2.4 m top: when the edge is catchAtM over his feet, or at the top of the jump
                if (Time.time > catchUntil || (Player.Grounded && Time.time > catchUntil - 0.8f)) catchUntil = 0f;
                else if (!Player.Grounded && catchTop - Player.transform.position.y >= S.ledge.jumpTo) { var ft = Player.transform.position; bool top = ft.y <= catchPrevY; catchPrevY = ft.y; if (catchTop - ft.y <= S.ledge.catchAtM || top) { if (TryUpFaced(ft, catchFwd)) { Starts++; AirCatches++; JumpCatches++; catchUntil = 0f; tapT = -9f; return; } else if (top) catchUntil = 0f; } }
            }
            var kb = Keyboard.current; bool play = Input && Input.enabled && kb != null;
            if (play && kb.leftCtrlKey.wasPressedThisFrame) { var d = HeldDir(); if (d != Vector3.zero && Act) Act.Dive(d, "Left Ctrl"); return; }
            if (TestKey || (play && kb.spaceKey.wasPressedThisFrame)) { bool test = TestKey; TestKey = false; spaceT = Time.time; Key(test && TestDir != Vector3.zero ? Flat(TestDir).normalized : HeldDir(), test); }
            // ANIM-3 (director 12-23: 'to climb down is to walk straight at the ledge and it auto triggers', only where the drop is a bit above fall damage): no key. A walk (not a sprint) held downHoldS within downAtDeg of straight out over an edge that is downNearM ahead, the ground under it downFromM or more below his feet. Lower drops: he walks off. Space is the jump
            var Rl = S.ledge; bool atEdge = false, near = false; var hd = Rl.downFromM > 0f && Player.Grounded && !Player.Sprint && !Mix.Climbing && !Mix.ClimbExiting && Time.time - spaceT > 0.3f ? HeldDir() : Vector3.zero;
            if (hd != Vector3.zero)
            {
                var ft = Player.transform.position; var dr = LedgeFind.FindDrop(Query(), ft, hd);
                if (dr.Ok || dr.Fall) { var n = Flat(dr.FaceNormal); float ang = n.sqrMagnitude > 1e-4f ? Vector3.Angle(hd, n) : 0f; if (ang > 90f) ang = 180f - ang; atEdge = ft.y - dr.Floor.y >= Rl.downFromM && ang <= Rl.downAtDeg; near = Vector3.Dot(dr.Edge - ft, dr.Out) <= Rl.downNearM; if (atEdge && near && Rl.downClearM > 0f) for (float y = 0.3f; y <= 1.71f && atEdge; y += 0.7f) if (LedgeFind.Ray(Query(), dr.Edge + dr.Out * 0.05f + Vector3.down * y, dr.Out, Rl.downClearM, out _)) { atEdge = false; WorldNote = $"no climb down: less than {Rl.downClearM:0.0} m clear out from the edge (a gap: he walks off, or Space jumps it)"; } /* ANIM-3 (Lead 12-23): a 1.0 m gap between 2.2 m blocks: he climbed down into it and the camera showed a wall for 3 s */ /* the hold counts from where the drop is first read (1 m ahead): at a walk the last 0.45 m take 0.2 s */ }
                if (atEdge && near && downHeldT + Time.deltaTime >= Rl.downHoldS && TryDown(ft, hd)) { Starts++; AutoDowns++; autoDown = true; tapT = -9f; atEdge = false; }
            }
            downHeldT = atEdge ? downHeldT + Time.deltaTime : 0f;
        }
        // ANIM-3 (director 12-23: 'Is it possible to jump from one ground to another ledge and catch?' 'yes, it felt intuitive to have it'): a jump that falls short of a far top ends with his hands on its edge
        /// <summary>He hangs by his hands on the edge he caught: W or Space pulls him up, S or Left Ctrl lets go</summary>
        public bool Hanging => gapHang && Mix.Climbing && Mix.ClimbHeld; /// <summary>Catches of a far edge at the end of a jump; the test's own pull-up key; why the last jump at an edge was no catch</summary>
        public int GapCatches { get; private set; } public bool TestPull; public string GapNote { get; private set; } = ""; public float HangS { get; private set; } bool gapHang, HangLetGo, airHold; Vector3 gapGo; float gapGoT = -9f; float gapPrevY = float.NaN;
        void OnDisable() { airHold = gapHang = false; if (Player) { Player.Held = false; Player.SetSpeedShare(turnKey, 1f); } turnLeft = 0f; }
        // ANIM-3: he let go of an edge: his hands stay out of the face, and off a hang he drifts a small step away from it as he falls (he came down with a toe 12 cm in the wall)
        Vector3 awayV; float awayT;
        void LetGoAway(Vector3 hipsAt, bool hang)
        {
            var l = LastLedge; if (!l.Ok || l.Into == Vector3.zero) return; var to = l.Crest - hipsAt; if (to.y < 0f || Flat(to).magnitude > 1.2f) return; // the climb up at this edge, not an older one
            Mix.FallAlong(l.Crest, l.Into); if (hang && S.ledge.hangAwayM > 0f) { awayT = S.ledge.hangAwayS; awayV = -l.Into * (S.ledge.hangAwayM / Mathf.Max(0.05f, awayT)); }
        }
        void AwayTick() { if (awayT <= 0f) return; if (Mix.Climbing) { awayT = 0f; return; } float dt = Mathf.Min(awayT, Time.deltaTime); awayT -= dt; var cc = Player.GetComponent<CharacterController>(); if (cc && cc.enabled) cc.Move(awayV * dt); }
        void HangTick()
        {
            if (flowT >= 0f)
            {   // ANIM-4 (Coder 2, 12-23): W let go just after the catch: he meant to hang (the hands take the edge 0.8 s into the jump, a frame or two before the key is up)
                if (!Mix.Climbing || Time.time - flowT > S.ledge.gapLetGoS) flowT = -1f;
                else if (HeldDir() == Vector3.zero) { flowT = -1f; gapStart = true; bool ok = TryUp(Player.transform.position, LastLedge.Into); gapStart = false; if (ok) { Mix.ClimbLegsJoin = true; gapHang = true; hangPull = HangLetGo = false; HangS = 0f; Mix.ClimbHoldAt = S.climbHangAt - 0.1f; GapNote += ", W let go: he hangs"; } }
            }
            if (!gapHang) return; HangLetGo = false; if (!Mix.Climbing) { gapHang = false; TestPull = false; return; }
            var kb = Keyboard.current; bool play = Input && Input.enabled && kb != null; hangPull |= TestPull || (play && kb.spaceKey.wasPressedThisFrame) || Vector3.Dot(HeldDir(), LastLedge.Into) > 0.5f; TestPull = false;
            if (!Mix.ClimbHeld) return; // the hands come onto the edge first; a key pressed on the way counts then
            if (hangPull) { gapPull = true; bool ok = TryUp(Player.transform.position, LastLedge.Into); gapPull = false; if (ok) { Mix.ClimbLegsJoin = true; gapHang = false; Mix.ClimbHoldAt = float.NaN; } hangPull = false; return; }
            HangS += Time.deltaTime; if (S.ledge.hangStaminaS > 0f && Body) { Body.Stamina = Mathf.Max(0f, Body.Stamina - S.ledge.hangStaminaS * Time.deltaTime); if (Body.Stamina <= 0f) { Body.Exhausted = true; HangLetGo = true; } }
        }
        bool GapCatch()
        {
            var R = S.ledge; float y = Player.transform.position.y, vy = float.IsNaN(gapPrevY) ? 0f : (y - gapPrevY) / Mathf.Max(1e-4f, Time.deltaTime); bool air = R.gapCatch && Act && Act.InJump && !Player.Grounded; gapPrevY = air ? y : float.NaN;
            if (!air || vy >= 0f || catchUntil > 0f || -vy > R.gapMaxMs) return false;
            var feet = Player.transform.position; var held = HeldDir(); var go = held != Vector3.zero ? held : Player.FlatVelocity.magnitude > 0.5f ? Flat(Player.FlatVelocity).normalized : Vector3.zero; if (go != Vector3.zero) { gapGo = go; gapGoT = Time.time; } else if (Time.time - gapGoT < 0.4f) go = gapGo; /* W let go just before the edge */ else { GapNote = "no catch: he is not moving at it"; return false; }
            var l = LedgeFind.Find(Query(), feet, go); if (!l.Ok) return false; if (Vector3.Dot(l.Crest - feet, l.Into) < 0.75f) Mix.AirFace = l.Into;
            float ang = Mathf.Max(Vector3.Angle(go, l.Into), Vector3.Angle(Flat(Quaternion.Euler(0f, Player.Yaw, 0f) * Vector3.forward), l.Into)); ang = Mathf.Max(ang, OffFacing(l.Into)); if (ang > R.gapFaceDeg) { GapNote = $"no catch: {ang:0} deg off the edge"; return false; }
            if (l.Height < R.gapFromM || l.Height > R.gapToM) { GapNote = $"no catch: the edge {l.Height:0.00} m over his feet"; return false; }
            float inD = Vector3.Dot(l.Crest - feet, l.Into), arm = new Vector2(inD, l.Height - 1.45f).magnitude; if (arm > R.gapArmM) { GapNote = $"no catch: the edge {arm:0.00} m from his shoulders"; return false; }
            if (LedgeFind.Down(Query(), l.Crest - l.Into * 0.45f, R.gapClearM, out _, out _, out _)) { GapNote = "no catch: the ground is too near under the edge"; return false; }
            bool flow = Vector3.Dot(held, l.Into) > 0.5f; gapStart = !flow; gapSlow = 1f + ang / 200f; bool ok = TryUp(feet, l.Into); gapStart = false; gapSlow = 1f; if (!ok) { GapNote = "no catch: " + WorldNote; return false; }
            Starts++; AirCatches++; GapCatches++; tapT = -9f; gapPrevY = float.NaN; Mix.ClimbBrake(Vector3.up * vy, R.gapBrakeS); gapHang = !flow; flowT = flow ? Time.time : -1f; hangPull = HangLetGo = false; HangS = 0f; if (!flow) Mix.ClimbHoldAt = S.climbHangAt - 0.1f; GapNote = $"caught {l.Height:0.00} m over his feet, {ang:0} deg off"; return true;
        }
        float flowT = -1f; bool gapStart, gapPull, hangPull; float gapSlow = 1f; /* caught slantwise he turns as well: a little longer */
        readonly object turnKey = new object(); float turnLeft; Vector3 turnInto; bool viewStay; /// <summary>He is turning round to a wall behind or beside him, to climb it; how often he has</summary>
        public bool TurningRound => turnLeft > 0f; public int TurnRounds { get; private set; }
        void TurnOff() { turnLeft = 0f; Player.SetSpeedShare(turnKey, 1f); Mix.FaceFree(); }
        // a wall behind or beside him, within the same reach as one in front, that he can climb: he turns to it first. A low step is the plain jump and needs no turn
        bool TurnFirst(Vector3 feet, Vector3 fwd)
        {
            var l = LedgeFind.Find(Query(), feet, fwd); if (!l.Ok || l.Height < S.ledge.jumpTo || Faces(l.Into)) return false;
            float off = OffFacing(l.Into); LastLedge = l; turnInto = l.Into; turnLeft = Mathf.Max(S.ledge.turnMinS, S.ledge.turnRoundS * off / 180f); Mix.TurnTo(Heading(l.Into), turnLeft); Player.SetSpeedShare(turnKey, 0f); TurnRounds++; WorldNote = $"turns round {off:0} deg to the wall first ({turnLeft:0.00} s)"; return true;
        }
        /// <summary>How far a direction is off where his body looks, degrees; and whether he faces that way (ledge.faceDeg)</summary>
        public float OffFacing(Vector3 to) { var f = Flat(Mix.transform.forward); to = Flat(to); return f.sqrMagnitude < 1e-4f || to.sqrMagnitude < 1e-4f ? 0f : Vector3.Angle(f, to); }
        public bool Faces(Vector3 to) => OffFacing(to) <= S.ledge.faceDeg;
        // the climb the player asked for with a key, or that comes by itself in the air: only at what he faces. The climb looks where the held key points: with S held that was behind him, and it turned him round
        bool TryUpFaced(Vector3 feet, Vector3 fwd)
        {
            var l = LedgeFind.Find(Query(), feet, fwd); if (l.Verdict == "nothing" || l.Into == Vector3.zero || Faces(l.Into)) return TryUp(feet, fwd);
            LastLedge = new LedgeFind.Ledge { Verdict = "nothing", Feet = feet }; LastDrop = new LedgeFind.Drop { Verdict = "nothing" }; WorldNote = $"no climb: the wall is {OffFacing(l.Into):0} deg off where he faces"; return false;
        }
        /// <summary>Space. A ledge in front: up it. Else a jump, at an edge too (director 12-23: Space at a drop tried to climb down when he wanted to jump a hole). down: the climb down is asked for (the gate; in play it is not on Space).</summary>
        public bool Key(Vector3 held, bool down = false)
        {
            var fwd = held != Vector3.zero ? held : Flat(Mix.transform.forward).normalized; var feet = Player.transform.position;
            LowTop = false; JumpCatch = false;
            if (Player.Grounded && TurnFirst(feet, fwd)) return true;
            if (Player.Grounded || TestKey) { if (TryUp(feet, fwd) || (down && TryDown(feet, fwd))) { Starts++; tapT = -9f; return true; } }
            else if (S.ledge.airCatch && TryUpFaced(feet, fwd)) { Starts++; AirCatches++; return true; }
            else if (S.ledge.airCatch && LowTop) { catchUntil = Time.time + 0.9f; catchTop = LastLedge.Crest.y; catchFwd = fwd; catchPrevY = float.MinValue; } /* the 1 m jump has him so high that the edge is under jumpTo over his feet, too low to take: he takes it as he comes down past it (or lands on the top) */ /* ANIM-3: in the air at an edge within reach: he takes it */
            if (!LowTop && !JumpCatch && (LastLedge.Verdict != "nothing" || LastDrop.Verdict != "nothing")) Refused++;
            if (Act && Player.Grounded && LowTop) { var R = S.ledge; Act.Jump("Space", Mathf.Max(Act.settings.jumpM, LastLedge.Height + R.jumpClearM), LastLedge.Into * R.jumpPushMs, LastLedge.Height - 0.05f); } /* the same jump, with just the lift the top needs; no move key: carried onto it */
            else if (Act && Player.Grounded && JumpCatch) { if (Act.Jump("Space")) { catchUntil = Time.time + 0.9f; catchPrevY = float.MinValue; } }
            else if (Act && Player.Grounded) Act.Jump("Space"); /* ANIM-3: nothing to climb: a jump (the dodge is on Left Ctrl only) */
            return false;
        }
        void Begin(float floorY, float standY) { baseY = floorY; ResetChain(standY); HandErrCm = 0f; HandErrAt = ""; ClearedCm = 0f; HandsTopNow = false; SquareYaw = float.NaN; Mix.ClimbRate = 1f; downFall = false; }
        float Fade(Vector3 at) => Mathf.Clamp(S.ledge.startS + Vector3.Distance(at, Mix.transform.position) / Mathf.Max(0.1f, S.ledge.startSpeed), 0.1f, 1f);

        public bool TryUp(Vector3 feet, Vector3 fwd)
        {
            var R = S.ledge; var l = LedgeFind.Find(Query(), feet, fwd); LastLedge = l; LastDrop = new LedgeFind.Drop { Verdict = "nothing" };
            if (!l.Ok) { WorldNote = $"no climb: {l.Verdict}" + (l.Height > 0f ? $" ({l.Height:0.00} m)" : ""); return false; }
            if (R.jumpTo > 0f && l.Height < R.jumpTo) { LowTop = true; WorldNote = $"low top ({l.Height:0.00} m): the jump"; return false; } // ANIM-3 (director 12-23): a low step has no move of its own: the normal jump takes him onto it
            if (R.catchJump && Player.Grounded && l.Height >= R.topTo && l.Height < R.catchTo /* 2.6 m read 2.1 m over his feet at the top of the jump: the mantle put his head 11.7 cm in the block */) { JumpCatch = true; catchFwd = l.Into /* straight at the wall: along a slanted key it read the corner he slides toward */; catchTop = l.Crest.y; WorldNote = $"top {l.Height:0.00} m: the jump, then the catch"; return false; } // ANIM-3 (director 12-23): no dead hang: Space throws him up with the normal jump and he takes the edge by himself near the top of it, as Space in the air does
            string name = gapStart ? "climb freehang" : l.Height < (R.jumpTo > 0f ? 0f : R.boxTo) ? (R.hopFromS > 0f && Part("climb hop") != null ? "climb hop" : "climb box") : l.Height < (Player.Grounded ? R.topTo : Mathf.Max(R.topTo, R.airTopTo)) ? (R.mantleFromS > 0f && Part("climb low b") != null ? "climb low b" : "climb to top") : l.Height < R.hangTo ? "climb freehang" : "climb wall up";
            var c = Part(name); var over = Part("climb braced to crouch"); if (c == null || over == null) { WorldNote = "no climb: clip missing"; return false; }
            // 2c: the wall-up walks his feet up a wall: a top with no face under it (a wing plate) is no climb
            if (name == "climb wall up" && R.wallUnder > 0f)
            {
                int asked = 0, found = 0; float crestIn = Vector3.Dot(l.Crest - feet, l.Into);
                for (int k = 0; k < l.FaceP.Length; k++)
                {
                    float y = feet.y + 0.2f + k * 0.12f; if (y < feet.y + 0.35f || y > l.Crest.y - 0.25f || y < l.Crest.y - 1.6f) continue; asked++;
                    if (l.FaceN[k] != Vector3.zero && Vector3.Dot(l.FaceP[k] - feet, l.Into) >= crestIn - R.wallUnder && Vector3.Dot(l.FaceP[k] - feet, l.Into) <= crestIn + 0.6f) found++;
                }
                if (asked > 0 && found < asked * 0.6f) { WorldNote = $"no climb: no wall under the top ({found} of {asked} heights have a face within {R.wallUnder:0.00} m of the edge)"; return false; }
            }
            // 2c: on ground, the place he is handed back on must hold him by the walker's own fall-line rule (firm snow), or he slides back off the bank
            if (l.Terrain && Body && Body.Settings && R.holdCheck)
            {
                var ss = Body.Settings.slope; float fp = ss.fallProbe, lim = ss.slideSnowDeg * Body.Stretch;
                float Fall(Vector3 p) { var nn = new Vector3(Player.SupportHeight(p.x - fp, p.z) - Player.SupportHeight(p.x + fp, p.z), 2f * fp, Player.SupportHeight(p.x, p.z - fp) - Player.SupportHeight(p.x, p.z + fp)).normalized; return Mathf.Acos(Mathf.Clamp01(nn.y)) * Mathf.Rad2Deg; }
                float at0 = Fall(l.Crest + l.Into * 0.3f);
                if (at0 >= lim) { float holds = -1f; for (int i = 4; i <= 25; i++) if (Fall(l.Crest + l.Into * (0.1f * i)) < lim) { holds = 0.1f * i; break; } WorldNote = $"no climb: the top slides him back (fall line {at0:0} deg where he would stand, limit {lim:0}; it holds {(holds > 0f ? $"from {holds:0.0} m in" : "nowhere within 2.5 m")})"; return false; }
            }
            if (!l.Terrain && R.standDrop > 0f)
            {   // 2c: a thin lip is not a top: where he would stand must be there (he was handed back 41 cm above the walker and dropped)
                float low = 0f; for (int i = 3; i <= 5; i++) { var p = l.Crest + l.Into * (0.1f * i) + Vector3.up * 0.5f; float d = LedgeFind.Down(q, p, 0.5f + R.standDrop + 0.5f, out var fl, out _, out _) ? l.Crest.y - fl.y : 9f; low = Mathf.Max(low, d); }
                if (low > R.standDrop) { WorldNote = $"no climb: no place to stand on the top ({(low > 8f ? "nothing" : $"{low * 100f:0} cm lower")} 0.3 to 0.5 m in from the edge, limit {R.standDrop * 100f:0} cm)"; return false; }
            }
            // the face's line: where it comes nearest to him under the crest (his body must clear it), but no further out from the crest than his arms bridge
            float crestD = Vector3.Dot(l.Crest - feet, l.Into), near = crestD;
            for (int k = 0; k < l.FaceP.Length; k++) if (l.FaceN[k] != Vector3.zero && l.FaceP[k].y < l.Crest.y - 0.05f && Vector3.Angle(l.FaceN[k], Vector3.up) >= q.WallFromDeg) near = Mathf.Min(near, Vector3.Dot(l.FaceP[k] - feet, l.Into));
            float faceD = Mathf.Max(near, crestD - 0.25f), yaw = Heading(l.Into) - Heading(c.into);
            var at = feet + l.Into * (faceD - c.face); float top = c.name == "climb wall up" ? S.climbUpDy + over.top : c.top;
            airHold = gapPull || (!Player.Grounded && !LedgeFind.Down(Query(), l.Crest - l.Into * 0.45f, R.gapClearM, out _, out _, out _)); // nothing under him: his body is held till the climb ends (it fell on, and at the end the pose was thrown back up)
            Begin(airHold ? l.Crest.y - 3f /* over a gap there is no ground at his feet (a floor read there threw his toes) */ : feet.y, l.Crest.y); HandsTopNow = l.HandsTop;
            // ANIM-3 (director: 'under 1 m I press at the wall and the animation steps back and walks to the wall again'; 'under 1.8 m is a bit too slow'):
            // a low step goes up from where he stands: the box clip begins after its still start, where its body is where he is, and is carried to its own place while he moves; low and middle climbs play faster
            bool quick = c.name == "climb box" && R.quickRate > 0f; float rate = c.name == "climb hop" ? Mathf.Max(0.1f, R.hopRate) : quick ? R.quickRate : (c.name == "climb to top" || c.name == "climb low b") && R.mantleRate > 0f ? R.mantleRate : 1f; Mix.ClimbRate = rate;
            if (quick)
            {
                float s0 = Mathf.Clamp(R.quickFromS, 0f, c.length * 0.5f); var here = feet - l.Into * R.quickBodyBack; here.y = feet.y; var carry = at - here; carry.y = l.Crest.y - feet.y - top;
                Mix.Climb(c, 1, here, s0, R.quickFadeS, Cut(c), yaw, true); Mix.ClimbShift(carry, Mathf.Max(0f, (R.boxShift.x - s0) / rate), Mathf.Max(0.05f, (R.boxShift.y - s0) / rate));
            }
            else if (c.name == "climb box") { at.y = feet.y; Mix.Climb(c, 1, at, 0f, Fade(at), Cut(c), yaw, true); Mix.ClimbShift(Vector3.up * (l.Crest.y - feet.y - top), R.boxShift.x, R.boxShift.y); }
            else if (c.name == "climb hop") { var carry = l.Into * (faceD + R.hopIn); carry.y = l.Crest.y - feet.y - top; Mix.Climb(c, 1, feet, R.hopFromS, R.hopFadeS, Cut(c), yaw, true); Mix.ClimbShift(carry, Mathf.Max(0f, (R.hopCarryS.x - R.hopFromS) / rate), Mathf.Max(0.05f, (R.hopCarryS.y - R.hopFromS) / rate)); }
            else if (c.name == "climb low b") { at.y = l.Crest.y - top; Mix.Climb(c, 1, at, gapPull ? R.hangPullFromS : R.mantleFromS, gapPull ? R.hangPullFadeS : R.mantleFadeS * gapSlow, Cut(c), yaw, true); }
            else if (gapStart) { at.y = l.Crest.y - top; Mix.Climb(c, 1, at, Mathf.Max(0f, S.climbHangAt - 0.1f - R.mantleFadeS - 0.05f), R.mantleFadeS, Cut(c), yaw, true); }
            else { at.y = l.Crest.y - top; Mix.Climb(c, 1, at, 0f, Fade(at), Cut(c), yaw, true); }
            WorldNote = $"up {l.Height:0.00} m by '{c.name}' (clip made for {top:0.00} m: {l.Height - top:+0.00;-0.00} m made up), top {l.TopDeg:0} deg{(l.HandsTop ? " (hands)" : "")}, depth {l.Depth:0.0} m, face {l.FaceDeg:0} deg{(l.Terrain ? ", ground" : "")}";
            Chain.Add(WorldNote); return true;
        }
        public bool TryDown(Vector3 feet, Vector3 fwd)
        {
            var R = S.ledge; var s = S; var d = LedgeFind.FindDrop(Query(), feet, fwd); LastDrop = d; viewStay = !Faces(d.Out); bool backed = OffFacing(d.Out) > 180f - R.faceDeg; // backward or sideways over the edge: the view is left to the player
            if (!d.Ok && !d.Fall) { if (d.Verdict != "nothing") WorldNote = $"no climb down: {d.Verdict} ({d.Height:0.00} m)"; return false; }
            float h = feet.y - d.Floor.y, edgeD = Vector3.Dot(d.Edge - feet, d.Out);
            if (d.Verdict == "climb down")
            {
                var c = Part("climb down"); if (c == null) return false; viewDown = true; viewBack = false; viewTap = true; float yaw = Heading(-d.Out) - Heading(c.into); var at = feet + d.Out * (edgeD + c.face); at.y = feet.y - c.top;
                Begin(d.Floor.y, d.Floor.y); Mix.ClimbRate = Mathf.Max(0.1f, R.downRate); SquareYaw = Heading(-d.Out); Mix.Climb(c, 1, at, 0f, Fade(at), Cut(c), yaw, true); Mix.ClimbShift(Vector3.down * (h - c.top), R.downShift.x, R.downShift.y, true);
                WorldNote = $"down {h:0.00} m by 'climb down' (clip made for {c.top:0.00} m: {h - c.top:+0.00;-0.00} m made up)";
            }
            else
            {
                var c = Part("climb drop to freehang"); if (c == null) return false; float yaw = Heading(-d.Out) - Heading(c.into); var at = feet + d.Out * (edgeD + c.face); at.y = d.Edge.y - c.top;
                bool wall = false; { int hit = 0, asked = 0; for (float y = 0.5f; y <= 1.7f; y += 0.3f) { asked++; if (LedgeFind.Ray(Query(), d.Edge + d.Out * 0.6f + Vector3.down * y, -d.Out, 1.0f, out _)) hit++; } wall = hit * 2 > asked; }
                bool lo = h < R.hangFreeFrom || wall; downH = h; downBraced = lo; viewTurned = 0f; viewDown = true; viewBack = false; viewTap = false; /* 2c: a wall under the edge: the braced drop at any height (the free hang is made for an edge with nothing under it: his body hung 39 cm inside the block) */
                Begin(d.Floor.y, d.Floor.y); downFall = d.Fall; Mix.ClimbRate = Mathf.Max(0.1f, d.Fall ? R.downRate : Mathf.Lerp(R.downRate, R.downRateTall, Mathf.InverseLerp(R.hangTo, R.downMax, h))); if (backed) Mix.ClimbRate = Mathf.Max(0.1f, R.downBackRate); /* the long drops at full rate left the camera behind (out of the picture 0.10 s at 3.0 m) */ SquareYaw = Heading(-d.Out); Mix.Climb(c, 1, at, backed ? R.downBackFromS : 0f, backed ? R.downBackFadeS : Fade(at), lo ? c.length - R.hangTurnCutS : R.hangTailCutS, yaw, true); if (backed) Mix.ClimbNoSpin(d.Edge + d.Out * 0.37f, Heading(-d.Out) + 16f); // where the clip has his hips as the hands take the edge
                WorldNote = d.Fall ? $"down {h:0.00} m: 'drop to freehang' turns him round on the edge, then he lets go: a real fall" : $"down {h:0.00} m: 'drop to freehang' turns him round on the edge, then {(lo ? (wall ? "the braced drop (a wall under the edge)" : "the braced drop (too low to hang free)") : "'freehang drop'")}";
            }
            Chain.Add(WorldNote); return true;
        }
        // a clip of the chain ended: what the real ground changes. True = done here
        bool WorldOut()
        {
            var c = Mix.ClimbNow;
            if (c.name == "climb braced to crouch" && HandsTopNow)
            {   // the top is steeper than he may walk: he comes over the crest onto his hands and does not stand up. The hands pose's clips are not in the set: the walk stands in for it
                Finish(S.climbIdleS, Mix.ClimbYaw, Mix.HandsLayer ? " (the top is hands ground: no stand-up, he goes on on his hands)" : " (the top is hands ground: no stand-up; hands pose missing, the walk stands in)"); Mix.HandsAfterClimb(); return true;
            }
            return false;
        }
        // where a hand the clip wants on the surface really goes; false = nothing real there (the hand is not planted)
        bool WorldHand(Vector3 model, int kind, bool right, out Vector3 real)
        {
            real = model; var c = Mix.ClimbNow; if (c == null) return false; var into = Quaternion.Euler(0f, Mix.ClimbYaw, 0f) * c.into; var Q = Query();
            // the clip's own place first; a rock is narrower and rougher than the clip's block, so then half way and all the way across to the line he climbs on, and each time the next kind of hold down (palm on top -> fingers on the crest -> palm on the face)
            var side = Vector3.Cross(Vector3.up, into); float off = LastLedge.Ok ? Vector3.Dot(LastLedge.Crest - model, side) : 0f;
            for (int step = 0; step < (Mathf.Abs(off) > 0.1f ? 3 : 1); step++)
            {
                var m = model + side * (off * step * 0.5f);
                for (int k = kind; k <= 2; k++)
                {
                    bool ok = false; Vector3 r = m;
                    if (k == 0) { if (LedgeFind.Down(Q, m + Vector3.up * 0.5f, 1.2f, out var p, out var n, out _, true) && Vector3.Angle(n, Vector3.up) <= Q.TopMaxDeg + 10f) { r = p + Vector3.up * 0.04f; ok = true; } }
                    else if (k == 1) { if (LedgeFind.CrestNear(Q, m, into, out var crest, out _)) { r = crest - into * 0.06f; ok = true; } }
                    else if (LedgeFind.Ray(Q, m - into * 0.4f, into, 0.9f, out var h)) { r = h.point - into * 0.04f; ok = true; }
                    if (ok && (r - model).magnitude < 0.7f) { real = r; return true; }
                }
            }
            return false;
        }
        // ANIM-2 (gate): how far a hand is from the real surface when the clip has it on its own block or it is planted, the worst of the climb, cm
        float RealGap(Vector3 hand, Vector3 into)
        {
            var Q = Query(); float g = 0.9f;
            if (LedgeFind.Down(Q, hand + Vector3.up * 0.3f, 1.2f, out var p, out _, out _, true)) g = Mathf.Min(g, Mathf.Abs(hand.y - 0.04f - p.y));
            if (LedgeFind.Ray(Q, hand - into * 0.3f, into, 0.9f, out var h)) g = Mathf.Min(g, Mathf.Abs(h.distance - 0.3f - 0.04f));
            if (LedgeFind.Ray(Q, hand - into * 0.3f - Vector3.up * 0.1f, into, 0.9f, out h)) g = Mathf.Min(g, Mathf.Max(0f, Mathf.Abs(h.distance - 0.3f - 0.06f) - 0.02f)); // fingers over an edge: the wrist is level with the crest, out in front of the face
            if (g > 0.05f && LedgeFind.CrestNear(Q, hand, into, out var crest, out _)) g = Mathf.Min(g, Mathf.Max(0f, Vector3.Distance(hand, crest) - 0.1f));
            if (g > 0.05f && LastLedge.Ok) { var d2 = hand - LastLedge.Crest; var along = Vector3.Cross(Vector3.up, LastLedge.Into); d2 -= along * Vector3.Dot(d2, along); if (d2.magnitude < 0.15f) g = Mathf.Min(g, Mathf.Max(0f, d2.magnitude - 0.1f)); } // ANIM-3: a wrist within 15 cm of the edge line he climbs is on that edge (a wrist 4 cm over a stair's tread and 2 cm out past its edge read 20 cm: the ground under it)
            if (g >= 0.9f && LastLedge.Ok) { var d = hand - LastLedge.Crest; d -= Vector3.Cross(Vector3.up, LastLedge.Into) * Vector3.Dot(d, Vector3.Cross(Vector3.up, LastLedge.Into)); g = Mathf.Min(g, Mathf.Max(0f, d.magnitude - 0.1f)); } // no surface round the hand at all: how far it is from the edge he climbs (was the 90 cm cap, a number that said nothing)
            return g;
        }
        // why a reading is the 90 cm cap: what is really round the hand (the casts of RealGap, said out)
        string GapWhy(Vector3 hand, Vector3 into)
        {
            var Q = Query(); string dn = LedgeFind.Down(Q, hand + Vector3.up * 0.3f, 3f, out var p, out _, out bool terr, true) ? $"the surface under it is {(hand.y - p.y) * 100f:0} cm down{(terr ? " (ground)" : "")}" : "nothing under it within 2.7 m";
            string fw = LedgeFind.Ray(Q, hand - into * 0.3f, into, 3f, out var h) ? $"the face ahead is {(h.distance - 0.3f) * 100f:0} cm on" : "no face ahead within 2.7 m";
            return $"wrist {hand.y - Player.transform.position.y:0.00} m over his feet, {dn}, {fw}; the crest he climbs is {(LastLedge.Ok ? $"{Vector3.Distance(hand, LastLedge.Crest) * 100f:0} cm away" : "unknown")}";
        }
        void LateUpdate()
        {
            if (!World || !Mix || !Mix.Climbing || Mix.ClimbNow == null || Mix.ClimbJoining) return; var c = Mix.ClimbNow; if (c.top < -50f || c.face < -50f) return; if (c.name.StartsWith("climb braced drop") && Mix.ClimbClipS > S.ledge.fallShift.x) return; if (c.name == "climb freehang drop" && Mix.ClimbClipS > 0.15f) return; if (c.name == "climb hop") return; /* ANIM-3: a jump up: no hand is meant to touch anything */ // he has let go: the hands are in the air on purpose
            var into = Quaternion.Euler(0f, Mix.ClimbYaw, 0f) * c.into;
            for (int i = 0; i < 2; i++)
            {
                var hand = Mix.Anim.GetBoneTransform(i == 0 ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand); if (!hand) continue;
                bool planted = Mix.HandPlanted(i == 1, out _), onModel = MixSettings.ClimbNearest(c, Mix.ClimbLocal(hand.position - Vector3.up * Mix.HandWarp(i == 1)), out _) < 0.08f;
                if (planted || onModel) { float g = RealGap(hand.position, into) * 100f; if (g > HandErrCm) { HandErrCm = g; HandErrAt = $"{(i == 0 ? "left" : "right")} hand at {Mix.ClimbTime:0.00} s of '{c.name}'{(planted ? "" : ", not planted")}{(g >= 25f ? ": " + GapWhy(hand.position, into) : "")}"; } }
            }
        }
    }
}
