using GE.Survival.Core;
using GE.Survival.Move;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.AnimMix
{
    // CLIMB-1b: what was added to the gear free climb after its first gate.
    public sealed partial class FreeClimber
    {
        // ---- keys pressed too early ----
        // while he takes hold (attachS), lunges or goes round a corner nothing new can start: a Space or a direction tapped then is kept and done as soon as he can
        float bufS, playT, tapS; Vector2 bufM, tapM, lastM, playM; public int Buffered { get; private set; }
        bool flip; // he came here with the key still held that brought him over an edge: held on, it means on down this side, till it is let go
        void Early(ref Vector2 m, ref bool lunge, float dt)
        {
            if (flip) { if (m == Vector2.zero) flip = false; else m = new Vector2(0f, -1f); }
            bool wait = Now == Mode.On && outW < 1f;
            if (lunge && (wait || Now == Mode.Hop || Now == Mode.Corner || Now == Mode.Over)) { bufS = 0.6f; bufM = m; lunge = false; Buffered++; }
            if (wait) { if (lastM.x > 5f) lastM = m; if (m != lastM) { if (m != Vector2.zero) { tapM = m; tapS = 0f; } lastM = m; } if (m != Vector2.zero && m == tapM) tapS += dt; return; }
            if (Now != Mode.On) { if (bufS > 0f && Now != Mode.Hop && Now != Mode.Corner && Now != Mode.Over) bufS = 0f; return; }
            if (bufS > 0f) { bufS = 0f; lunge = true; if (m == Vector2.zero) m = bufM; tapM = Vector2.zero; return; }
            if (tapM != Vector2.zero) { if (m == Vector2.zero) { playM = tapM; playT = Mathf.Max(0.25f, tapS); Buffered++; } tapM = Vector2.zero; }
            if (playT > 0f) { playT -= dt; if (m != Vector2.zero) playT = 0f; else m = playM; }
        }
        // off the wall he does not stick again with the same key still held, till he is well away from there or turns to another side
        Vector3 leftAt, leftDir; float leftT;
        void Released(Vector3 dir, float dt)
        {
            if (!Mix.Climbing) Refused(); if (!needRelease) return; if (dir == Vector3.zero || (leftDir != Vector3.zero && Vector3.Angle(dir, leftDir) > 60f)) { needRelease = false; return; }
            leftT = Player.Grounded && !Mix.Climbing && !Mix.ClimbExiting ? leftT + dt : 0f; if (leftT > 0.4f && MixClimber.Flat(Player.transform.position - leftAt).magnitude > 1.2f) needRelease = false;
        }
        /// <summary>Would the bare-hands climb key take this face, from where he stands or from close up? Then it stays with it.</summary>
        bool SpaceClimbs(Vector3 feet, Vector3 dir, Vector3 into, float d)
        {
            if (refusedT > 0f && Time.time - refusedT < 8f && (feet - refusedAt).magnitude < 1.5f) return false;
            foreach (float near in new[] { 0f, Mathf.Max(0f, d - 0.55f), Mathf.Max(0f, d - 0.4f) }) if (Takes(LedgeFind.Find(Q, feet + into * near, into)) || Takes(LedgeFind.Find(Q, feet + dir * near, dir))) return true; return false;
        }
        // ANIM-2c: the key also refuses a thin lip (no place to stand behind the edge), and says so only when it is pressed: that one is asked here the same way, any other refusal is remembered from the press
        Vector3 refusedAt; float refusedT; bool Takes(LedgeFind.Ledge l)
        {
            if (!l.Ok) return false; float sd = Climber.S.ledge.standDrop; if (l.Terrain || sd <= 0f) return true;
            for (int i = 3; i <= 5; i++) if (!LedgeFind.Down(Q, l.Crest + l.Into * (0.1f * i) + Vector3.up * 0.5f, 1f + sd, out var fl, out _, out _) || l.Crest.y - fl.y > sd) return false; return true;
        }
        void Refused() { var kb = Keyboard.current; if (kb != null && Climber.Input && Climber.Input.enabled && kb.spaceKey.wasPressedThisFrame && Player.Grounded && !Mix.Climbing && !Mix.ClimbExiting) { refusedAt = Player.transform.position; refusedT = Time.time; } }

        // ---- a face caught in the air ----
        float fallV, lastY; bool inAir; bool caught, full; float skid; public int Catches { get; private set; } public string CatchNote { get; private set; } = "";
        bool Catch(Vector3 dir)
        {
            if (!Able || groundT < 0.12f || needRelease || dir == Vector3.zero || Mix.Climbing || Mix.ClimbExiting || MoveAct.Busy || Player.Rules == null && edgeRules == null) return false;
            if (EdgeComes(dir)) return false;
            float reach = S.attachReach; S.attachReach = S.catchReach; inAir = true; bool ok = Look(dir, out var p, out var n, out var why) || (Player.Grounded && Under(ref p, ref n, ref why)); inAir = false; S.attachReach = reach; if (!ok) { if (why != null) CatchNote = Note = "no catch: " + why; return false; }
            // in his own jump there is no time to turn: only what he faces (as Coder 5's catch). Falling, he may still save himself
            if (Climber.Act && Climber.Act.InJump && BackTo(n, dir))
            {
                CatchNote = Note = "no catch: he does not face it";
                return false;
            }
            float v = fallV, cost = v < 1.5f || (Player.Grounded && Deg(n) <= S.bareTo + 1f) ? 0f : S.catchCost + S.catchPerMs * v;
            if (v > S.catchMaxMs) { CatchNote = Note = $"no catch: falling too fast ({v:0.0} m/s)"; return false; } if (Body && (Body.Exhausted || Body.Stamina < cost * CostTimes)) { CatchNote = Note = "no catch: too tired"; return false; }
            // caught, he still skids down the face for v x 0.09 s: with the ground nearer than that he skids only as far as there is room, and with none he lands
            float slip = v;
            // (asked from the new hold: Hips is still where his last hold was, and after one near the ground no fall could be caught any more)
            if (v > 4f && !Player.Grounded && LedgeFind.Down(Q, p + n * 0.48f, 0.9f + v * 0.09f, out var gp, out var fn, out _) && Deg(fn) < WalkTop)
            {
                float room = (p + n * 0.48f).y - gp.y - 0.9f;
                if (room < 0.1f)
                {
                    CatchNote = Note = "no catch: the ground is too near";
                    return false;
                }
                slip = Mathf.Min(v, room / 0.09f);
            }
            var vel = v0; clearT = 9f; caughtNow = true; Attach(p, n); caughtNow = false; caught = true; v0 = vel; skid = slip; Drain(cost); Catches++; CatchNote = Note = $"caught the face at {v:0.0} m/s for {cost * CostTimes:0} stamina"; return true;
        }
        // Coder 5's gap catch: a jump that falls short ends with his hands on the far edge, with the gear on too. While that edge can still come into his reach the face under it is left alone
        bool EdgeComes(Vector3 dir)
        {
            var R = Climber.S.ledge;
            if (!R.gapCatch || !Climber.Act || !Climber.Act.InJump || Player.Grounded) return false;
            var l = LedgeFind.Find(Q, Player.transform.position, dir);
            if (!l.Ok || l.Height > R.gapToM) return false;
            // the ground too near under the edge: his hands do not take that one
            return !LedgeFind.Down(Q, l.Crest - l.Into * 0.45f, R.gapClearM, out _, out _, out _);
        }
        // brushing a face he cannot stand on is no ground under him
        bool OnSteep() => LedgeFind.Down(Q, Player.transform.position + Vector3.up * 0.4f, 0.9f, out _, out var gn, out _) && Deg(gn) >= Mathf.Max(WalkTop, HandsTop);
        void Skid(float dt) { if (skid <= 0f) return; var was = P; Follow(P - U * (skid * dt), dt); skid = Mathf.Max(0f, skid * Mathf.Exp(-dt / 0.09f) - 2f * dt); if ((P - was).sqrMagnitude < 1e-9f) skid = 0f; }

        // ---- taking hold from the top ----
        bool taking; Vector3 tP, tN; float takeAt; LedgeRules downRules; public int FromTops { get; private set; } public string TopNote { get; private set; } = "";
        /// <summary>Before the climb driver reads the key (it would hang him by bare hands, or refuse the height)</summary>
        internal void FromTop()
        {
            // the director, 12-23: Space at an edge is a jump, always. From a top he takes the face below by walking straight at its edge, and only where the way down is taller than a drop he would take
            TestDown = false;
            if (lying != Lie.None) return;
            if (!bound || !Able || Now != Mode.Off || taking)
            {
                edgeT = 0f;
                return;
            }
            var dir = Held();
            if (dir == Vector3.zero || !Player.Grounded || Mix.Climbing || Mix.ClimbExiting || MoveAct.Busy)
            {
                edgeT = 0f;
                return;
            }
            // Space is the jump, in the frame he would take hold too
            var space = UnityEngine.InputSystem.Keyboard.current;
            if (space != null && space.spaceKey.wasPressedThisFrame)
            {
                edgeT = 0f;
                return;
            }
            // the jump has begun and he is still on the ground in that frame: the hold took him out of it (Space 0.21 to 0.23 m from the edge did nothing)
            if (edgeJumpT > 0f || (Climber.Act && Climber.Act.InJump))
            {
                edgeT = 0f;
                return;
            }
            var feet = Player.transform.position;
            // a ledge in front: that is a way up
            if (LedgeFind.Find(Q, feet, dir).Ok)
            {
                edgeT = 0f;
                return;
            }
            if (!Below(feet, dir, out var p, out var n, out var why))
            {
                edgeT = 0f;
                TopNote = why;
                if (why != "no edge" && belowEdge < EdgeNear) Note = "no hold below: " + why;
                return;
            }
            // with bare hands a slope he can walk onto is taken from its brink (Brink); with the gear he turns round on its edge as on any face
            bool slope = !Gear && S.slope && Deg(n) <= S.bareTo + 1f;
            // B27: he comes right up to the edge first, so Space there is still the jump
            if (slope || belowEdge > EdgeSee || Vector3.Angle(MixClimber.Flat(n), dir) > EdgeDeg)
            {
                edgeT = 0f;
                return;
            }
            if (Drop(feet, dir) < DownFrom)
            {
                edgeT = 0f;
                TopNote = "low enough to drop off";
                return;
            }
            if (!RoomOut(feet, dir, n, RoomLeast))
            {
                edgeT = 0f;
                TopNote = $"a gap too narrow for him: less than {RoomLeast:0.00} m";
                return;
            }
            edgeT += Time.deltaTime;
            if (edgeT < EdgeHoldS)
            {
                if (Gear) BodyWaits(true);
                return;
            }
            if (belowEdge > EdgeTakeM)
            {
                BodyWaits(true);
                return;
            }
            edgeT = 0f;
            if (Body && Body.Exhausted)
            {
                TopNote = Note = "no hold below: too tired";
                return;
            }
            // B27 (the director, 12-23: 'that whole beat can be removed, straight to holding the ledge'): no turn on the edge, he goes into the hold in topTakeS
            var side = Vector3.Cross(Vector3.up, MixClimber.Flat(n).normalized);
            var at = p + side * Vector3.Dot(hips.position - p, side);
            var an = n;
            if (HoldAt(ref at, ref an, out _))
            {
                p = at;
                n = an;
            }
            topView = true;
            tP = p;
            tN = n;
            tTop = feet.y;
            FromTops++;
            EdgeKeep();
            Attach(p, n);
            edgeTake = true;
            flip = true;
            TopNote = Note = $"over the edge into the hold ({Deg(n):0} deg)";
        }
        // the body begins its own climb down 0.45 m from the edge: not in a frame in which this hold waits for him to come up to it. Given back in the same frame, before anything else reads it
        LedgeRules waitRules;
        float waitWas;
        void BodyWaits(bool on)
        {
            if (!on)
            {
                if (waitRules != null) waitRules.downFromM = waitWas;
                waitRules = null;
                return;
            }
            if (waitRules != null) return;
            waitRules = Climber.S.ledge;
            waitWas = waitRules.downFromM;
            waitRules.downFromM = 0f;
        }
        // over the edge he goes out first, then down: straight at it his legs went through the corner
        bool edgeTake;
        // on the way over the edge, before he is at the hold: no hand can be on the rock yet
        public bool GoingOver => Now == Mode.On && edgeTake && inT < takeS;
        const float EdgeSpaceS = 0.5f;
        // over the edge he hangs too far out for one arm: he comes in this fast, m/s
        const float EdgeNearMs = 0.6f;
        // speeds up over the first 0.2 of the way, then even, then slows down
        static float EvenOut(float u)
        {
            const float a = 0.2f;
            float v = 1f / (1f - a);
            if (u < a) return v * u * u / (2f * a);
            if (u > 1f - a) return 1f - v * (1f - u) * (1f - u) / (2f * a);
            return v * (u - a * 0.5f);
        }
        Vector3 OverEdge()
        {
            float o = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 0.6f, outW));
            // down at an even speed for most of the way: with a peak in the middle his hips went 20 cm in one frame
            float d = EvenOut(Mathf.InverseLerp(0.24f, 1f, outW));
            var go = Hips - hips0;
            return hips0 + MixClimber.Flat(go) * o + Vector3.up * (go.y * d);
        }
        // ANIM-6: the view is the player's: over the edge and into the hold he may look away from the face, and the rock between is looked through
        bool topView; bool brisk; void Brisk(bool on) { if (on == brisk || !Mix || !Mix.Anim) return; brisk = on; Mix.Anim.speed = on ? S.topRate : 1f; } // the turn on the edge a little faster than it was recorded
        // is there nothing this near across from the edge? Asked straight out from the face and along his way
        bool RoomOut(Vector3 feet, Vector3 dir, Vector3 n, float room)
        {
            if (room <= 0f) return true;
            var edge = feet + dir * (belowEdge + 0.1f);
            var outw = MixClimber.Flat(n).normalized;
            foreach (var way in new[] { outw, dir })
                for (float y = 0.3f; y <= 1.71f; y += 0.7f)
                    if (LedgeFind.Ray(Q, edge + Vector3.down * y, way, room, out _)) return false;
            return true;
        }
        // walking at the edge: this near it, m; this straight at it, deg; held this long, s
        const float EdgeNear = 0.75f, EdgeDeg = 30f, EdgeHoldS = 0.2f;
        const float EdgeSee = 1.1f;
        const float EdgeTakeM = 0.15f;
        // room for him between two blocks, m
        const float RoomLeast = 0.8f;
        float edgeT, belowEdge = 9f;
        bool Below(Vector3 feet, Vector3 dir, out Vector3 p, out Vector3 n, out string why)
        {
            p = n = Vector3.zero; why = "no edge"; float edge = -1f, y = feet.y; belowEdge = 9f;
            for (float f = 0.05f; f < 1.35f; f += 0.1f) { if (LedgeFind.Down(Q, feet + dir * f + Vector3.up * 0.5f, 1.05f, out var g, out var gn, out _) && Deg(gn) < WalkTop) { y = g.y; continue; } edge = f - 0.1f; break; }
            if (edge < -0.1f) return false; belowEdge = edge; why = "nothing to hold";
            // the second time nearer to the face: across a gap of a metre the far block's top was read as his ground
            foreach (bool near in new[] { false, true })
            foreach (float d in new[] { 1.0f, 1.15f, 1.3f, 1.5f })
            {
                if (near && !Gear) break;
                var o = feet + dir * (edge + (near ? 0.5f : 0.35f + d / Mathf.Max(0.8f, Mathf.Tan(WalkTop * Mathf.Deg2Rad)))); o.y = y - d; if (LedgeFind.Down(Q, new Vector3(o.x, y + 0.6f, o.z), 0.6f + d, out _, out _, out _)) { why = "too low"; continue; }
                if (!LedgeFind.Ray(Q, o, -dir, 2.4f, out var h) || Deg(h.normal) < WalkTop || Vector3.Angle(MixClimber.Flat(h.normal), dir) > 60f) continue; p = h.point; n = h.normal; if (!HoldAt(ref p, ref n, out var w)) { why = w; continue; }
                if (LedgeFind.Down(Q, p + n * 0.48f, 1.1f, out _, out var fn, out _) && Deg(fn) < WalkTop) { why = "too low"; continue; }
                if (y - (p + n * 0.48f).y < 0.7f) continue; if (!Gear && Deg(n) > S.bareTo + 1f) { why = $"too steep for bare hands ({Deg(n):0} deg)"; return false; } why = null; return true;
            }
            return false;
        }
        // the clip hangs him from an edge with nothing under it: his hips swing in through a face. They are kept this side of it, eased
        float outBy; Vector3 OutOf() { float d = Mathf.Min(Vector3.Dot(hips.position - tP, tN), 9f), over = hips.position.y - (tP.y + 1.6f); float want = Mathf.Clamp(0.36f - d, eOn[0] || eOn[1] ? -0.4f : 0f, 0.8f) * (1f - Mathf.InverseLerp(0f, 0.5f, over)); outBy = Mathf.MoveTowards(outBy, want, 3.2f * Time.deltaTime); return MixClimber.Flat(tN).normalized * outBy; }
        // the hands lie on the edge from the moment the clip has them there: the push out of the face is taken up by the arms, and when he takes the face one hand after the other goes down to its hold
        readonly Vector3[] eP = new Vector3[2]; readonly Quaternion[] eR = new Quaternion[2]; readonly bool[] eOn = new bool[2], eFix = new bool[2], eGo = new bool[2]; readonly float[] eW = new float[2]; public float EdgeW(int i) => eW[i];
        void EdgeRead() { for (int i = 0; i < 2; i++) { float pw = i == 0 ? Mix.PlantL : Mix.PlantR; if (pw > 0.15f && !eFix[i]) { eP[i] = limb[i].C.position; eR[i] = limb[i].C.rotation; eOn[i] = true; eFix[i] = pw > 0.97f; } bool on = eOn[i]; if (taking) eW[i] = Mathf.MoveTowards(eW[i], on ? 1f : 0f, Time.deltaTime / 0.1f); } }
        // the clip hangs him at the full length of his arms: held off the face as well, his hands do not reach the edge. He hangs that much higher
        // the clip leans his shoulders back from the edge further than his arms are long: he is turned about his hips till they come to it
        float nodA; void Nod()
        {
            bool on = eW[1] > 0.3f && (taking || (full && Now == Mode.On)); var s = (limb[0].A.position + limb[1].A.position) * 0.5f; var q = s - hips.position; float want = 0f;
            if (on) { float d = Vector3.Dot(s - tP, tN), along = Mathf.Max(0.3f, Vector3.Dot(q, UpOn(tN))); want = Mathf.Clamp(Mathf.Atan2(d - 0.34f, along) * Mathf.Rad2Deg, 0f, 40f); }
            nodA = Mathf.MoveTowards(nodA, want, (want > nodA ? 220f : 110f) * Time.deltaTime); if (nodA <= 0f) return; var h = hips.position; var T = Mix.transform; T.rotation = Quaternion.AngleAxis(nodA, Vector3.Cross(UpOn(tN), -tN).normalized) * T.rotation; T.position += h - hips.position;
        }
        float upBy, leanW; Vector3 LiftBy()
        {
            Nod(); var u = UpOn(tN); float want = 0f; for (int i = 0; i < 2; i++)
            {
                if (!eOn[i] || eW[i] < 0.5f) continue; var l = limb[i]; float arm = ((l.B.position - l.A.position).magnitude + (l.C.position - l.B.position).magnitude) * 0.97f; var d = eP[i] - l.A.position; float du = Vector3.Dot(d, u), off = (d - u * du).magnitude; want = Mathf.Max(want, du - (off < arm ? Mathf.Sqrt(arm * arm - off * off) : 0f));
            }
            upBy = Mathf.MoveTowards(upBy, Mathf.Clamp(want, 0f, 0.6f), (want > upBy ? 3f : 0.7f) * Time.deltaTime); return u * upBy;
        }
        // on a leaning face he lies along it as he hangs, or his shoulders are a metre from the edge
        Quaternion Lean() { if (taking) leanW = Mathf.MoveTowards(leanW, eOn[0] || eOn[1] || Mix.PlantL > 0.1f ? 1f : 0f, Time.deltaTime / 0.22f); return Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(MixClimber.Flat(tN).normalized, tN), Mathf.SmoothStep(0f, 1f, leanW)); }
        // the hold on the face under the hand that still lies on the edge is found, and the hand's way to it is done
        bool HoldOf(int i) => limb[i].Planted && limb[i].ET > S.plantS; bool OnEdge => full && Now == Mode.On && inT < 1.5f && eW[1] > 0.05f;
        void EdgeHands()
        {
            if (eW[0] <= 0f && eW[1] <= 0f) return; if (!taking) for (int i = 0; i < 2; i++) { bool stay = full && Now == Mode.On && inT < (i == 0 ? 0.8f : 1.2f) && (!HoldOf(i) || (i == 1 && (eW[0] > 0.1f || !HoldOf(0)))); if (!stay) eGo[i] = true; if (eGo[i]) eW[i] = Mathf.MoveTowards(eW[i], 0f, Time.deltaTime / (full && Now == Mode.On ? 0.17f : 0.08f)); }
            for (int i = 0; i < 2; i++) { if (eW[i] <= 0f || !eOn[i]) continue; var l = limb[i]; var to = Vector3.Lerp(l.C.position, eP[i], Mathf.SmoothStep(0f, 1f, eW[i])); var r = Quaternion.Slerp(l.C.rotation, eR[i], eW[i]); MixBody.TwoBone(l.A, l.B, l.C, to); l.C.rotation = r; }
        }
        bool Taking()
        {
            if (!taking) return false; if (!Mix.Climbing || Mix.ClimbNow == null || Mix.ClimbNow.name != "climb drop to freehang") { taking = topView = false; Brisk(false); return false; } if (Mix.ClimbClipS < takeAt) { Brisk(!Mix.ClimbJoining); return true; } Brisk(false);
            taking = false; var hr = hips.rotation; var hp = hips.position; // the clip has turned his hips inside a body that still faces out: from here the body faces in and the hips stay as they are drawn
            var want = Quaternion.Euler(0f, MixClimber.Heading(-MixClimber.Flat(tN)), 0f); Mix.transform.rotation = want; Mix.transform.position += hp - hips.position; hips.rotation = hr;
            { var side = Vector3.Cross(Vector3.up, MixClimber.Flat(tN).normalized); var p = tP + side * Vector3.Dot(hips.position - tP, side); var n = tN; if (HoldAt(ref p, ref n, out _)) { tP = p; tN = n; } } // he takes the face where the turn has brought him, not a step to the side
            float up = 0f; for (float k = upBy; k > 0.05f; k -= 0.1f) { var p = tP + UpOn(tN) * k; var n = tN; if (HoldAt(ref p, ref n, out _)) { tP = p; tN = n; upBy -= k; up = k; break; } } Attach(tP, tN); hips0 += MixClimber.Flat(tN).normalized * outBy + UpOn(tN) * up; shown = hips0; full = true; flip = true; Note = "on the face, from the top"; return true;
        }

        // ---- tops he cannot stand on ----
        // over it to ground he can stand on; beside it to a top he can stand on; across a ridge onto its far face; else his hand finds no top and he shakes his head
        bool auto; Vector3 autoAt, seenAt; float seenT = -9f, stuckT, feelT, feelW; Vector3 stuckAt; bool noTop; public string Way { get; private set; } = ""; public int Overs { get; private set; } public int Asides { get; private set; } public float FeelW => feelW;
        void NoTopEnd() { auto = false; noTop = false; seenT = -9f; stuckT = 0f; }
        bool Aside(ref Vector2 m)
        {
            if (m.y <= 0f) { auto = false; noTop = false; return false; } if (!auto) return false; if (m.x != 0f) { auto = false; return false; }
            float d = Vector3.Dot(autoAt - Hips, R); if (Mathf.Abs(d) < 0.05f) { auto = false; return false; } var keep = m; m = new Vector2(Mathf.Sign(d), 0f); Note = "goes to where the top holds him"; return false;
        }
        // a point: rock above him, but none under either hand. He does not climb on with his hands in the air
        bool Narrow() { var a = P + U * 0.75f; return Probe(a, N, out _) && !Probe(a + R * 0.2f, N, out _) && !Probe(a - R * 0.2f, N, out _); }
        // he holds up and gets nowhere, whatever the reason was: the same search
        void Stuck(ref Vector2 m, bool up, float dt)
        {
            if (!up && !noTop && !auto) { stuckT = 0f; stuckAt = P; return; } if ((P - stuckAt).magnitude > 0.05f) { stuckAt = P; stuckT = 0f; if (!auto) noTop = false; return; }
            stuckT += dt; if (stuckT > 0.5f && !noTop && (Note.StartsWith("ice") || Note.StartsWith("loose snow") || Note.StartsWith("overhang"))) { noTop = true; m = Vector2.zero; Way = Note + ": he shakes his head"; return; } // what refuses him there is known: nothing to look for
            if (stuckT > 0.5f && !noTop) { if (auto) { auto = false; noTop = true; return; } if (NoTop()) m = Vector2.zero; }
        }
        bool NoTop()
        {
            if ((P - seenAt).magnitude < 0.08f && Time.time - seenT < 1.5f) { noTop = !auto; return false; } seenAt = P; seenT = Time.time;
            var f = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; var r = Vector3.Cross(Vector3.up, f); float top0 = Hips.y + 1.7f;
            // 1. over it: the nearest ground past the edge that keeps him, straight on or a step to the side
            foreach (float sd in new[] { 0f, 0.3f, -0.3f, 0.6f, -0.6f })
            {
                float way = -99f; for (float d = 0.1f; d < 1.75f; d += 0.12f)
                {
                    var x = Hips + r * sd + f * d; x.y = top0; if (!LedgeFind.Down(Q, x, 3.4f, out var g, out var gn, out _)) break; way = Mathf.Max(way, g.y); if (way > Hips.y + 1.15f) break;
                    if (d < 0.3f || g.y < Hips.y - 1.55f || Deg(gn) >= WalkTop - 5f || !Keeps(g)) continue; if (Inside(g + Vector3.up * 0.02f)) continue;
                    { // where his capsule really comes to rest on rough ground (the ray finds the crack between two bumps)
                    var cc = Player.Controller; if (Physics.SphereCast(g + Vector3.up * (cc.radius + 0.5f), cc.radius, Vector3.down, out var sh, 0.6f, ~(1 << Player.gameObject.layer) | 1, QueryTriggerInteraction.Ignore) && !sh.collider.transform.IsChildOf(Player.transform)) g.y = Mathf.Clamp(g.y + 0.5f - sh.distance, g.y, g.y + 0.35f); }
                    CrossTo(g + Vector3.up * Climber.S.idleHips.y, -f, way, g); Way = $"over it to ground he can stand on, {d:0.0} m on"; return true;
                }
            }
            // 2. beside it: a top that holds him, and wall all the way there
            float best = 99f; for (int sg = -1; sg <= 1; sg += 2) for (float d = 0.15f; d <= S.asideMax && d < best; d += 0.15f)
            {
                if (!Probe(P + R * (sg * d), N, out var h, 0.7f) || Deg(h.normal) < WalkTop || Refuses(h) != null) break; if (!TopAt(Hips + R * (sg * d) + Vector3.up * 0.05f, f)) continue; best = d; autoAt = Hips + R * (sg * (d + 0.06f)); auto = true;
            }
            if (auto) { Asides++; Way = $"{best:0.0} m to the {(Vector3.Dot(autoAt - Hips, R) > 0f ? "right" : "left")}, where the top holds him"; noTop = false; return false; }
            // 3. a ridge: across it onto the far face
            foreach (float back in new[] { 0.9f, 1.3f, 1.7f, 2.2f }) foreach (float dn in new[] { 0f, 0.25f, 0.5f, 0.8f, 1.1f, 1.5f })
            {
                var o = Hips + f * back - Vector3.up * dn; if (LedgeFind.Down(Q, new Vector3(o.x, top0, o.z), top0 - o.y, out _, out _, out _)) continue; if (!LedgeFind.Ray(Q, o, -f, back, out var h) || Deg(h.normal) < WalkTop || Vector3.Angle(MixClimber.Flat(h.normal), f) > 70f) continue;
                var p = h.point; var n = h.normal; if (!HoldAt(ref p, ref n, out _)) continue; float way = -99f; for (float d = 0f; d <= back; d += 0.1f) { var x = Hips + f * d; x.y = top0; if (LedgeFind.Down(Q, x, 3f, out var g, out _, out _)) way = Mathf.Max(way, g.y); } if (way > Hips.y + 1.2f) continue;
                CrossTo(p + n * 0.48f, n, way, null); Way = "across the ridge onto its far face"; return true;
            }
            Way = "no top here: his hand finds nothing"; noTop = true; return false;
        }
        bool TopAt(Vector3 feet, Vector3 fwd)
        {
            if (gearLedge == null) return false; var keep = Climber.S.ledge; Climber.S.ledge = gearLedge; var l = LedgeFind.Find(Q, feet, fwd); Climber.S.ledge = keep; Climber.Query(); return l.Ok && Keeps(l.Stand) && l.Crest.y - Hips.y <= 1.03f;
        }
        Vector3 b0, b1, b2, b3; Vector3? overStand; float ovT, ovDur, ovYaw0, ovYaw1;
        public bool StandingUp => Now == Mode.Over && overStand.HasValue && ovT > 0.6f; // the last part of a way over onto ground: his feet are under him, his hands let go
        void CrossTo(Vector3 to, Vector3 n, float way, Vector3? stand)
        {
            b0 = Hips; b3 = to; float y = way + S.overHips - (stand.HasValue ? 0f : S.ridgeLow), mid = (y - 0.125f * (b0.y + b3.y)) / 0.75f; mid = Mathf.Max(mid, stand.HasValue ? Mathf.Max(b0.y, way + 0.1f) : Mathf.Max(b0.y, b3.y)); /* onto ground: he stays low, he stands up last */ b1 = Along(b0, N); b2 = Along(b3, n); overStand = stand; ovT = 0f; aN = N; bN = n; ovYaw0 = yaw;
            Vector3 Along(Vector3 at, Vector3 fn) { var u = UpOn(fn); var o = new Vector3(at.x, mid, at.z); if (u.y < 0.3f) return o; return o + Vector3.ClampMagnitude(MixClimber.Flat(u) * ((mid - at.y) / u.y), 0.45f * MixClimber.Flat(b3 - b0).magnitude); } // up and down along the faces: straight up and down took him out of his hands' reach
            ovYaw1 = MixClimber.Heading(-MixClimber.Flat(n)); float len = 0f; var was = b0; for (int i = 1; i <= 10; i++) { var q = Bez(i * 0.1f); len += (q - was).magnitude; was = q; } ovDur = Mathf.Max(0.9f, len / Mathf.Max(0.3f, S.overMs)); Now = Mode.Over; Overs++; noTop = auto = false; Note = "over the top";
        }
        Vector3 Bez(float t) { float s = 1f - t; return b0 * (s * s * s) + b1 * (3f * s * s * t) + b2 * (3f * s * t * t) + b3 * (t * t * t); }
        void Crossing(float dt)
        {
            ovT = Mathf.Min(1f, ovT + dt / ovDur); float k = Mathf.SmoothStep(0f, 1f, ovT); for (int i = 0; i < 5; i++) wTo[i] = i == Up ? 1f : 0f; phV = Mathf.Repeat(phV + dt * S.rateUp * 0.8f / clip[Up].length, 1f);
            var flat = MixClimber.Flat(aN).normalized; float tk = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 0.4f, ovT)), ek = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.65f, 1f, ovT)); float turn = Mathf.DeltaAngle(ovYaw0, ovYaw1); yaw = ovYaw0 + turn * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.2f, 0.85f, ovT));
            var back = -(Quaternion.Euler(0f, yaw, 0f) * Vector3.forward); var up = Vector3.Slerp(back, Vector3.up, S.overLean / 90f); /* he lies low over it */ if (overStand.HasValue) up = Vector3.Slerp(up, back, ek); N = Vector3.Slerp(Vector3.Slerp(aN, up, tk), overStand.HasValue ? up : bN, overStand.HasValue ? 0f : ek).normalized; P = Bez(k) - N * dist;
            if (ovT < 1f) return;
            if (overStand.HasValue) { yaw = ovYaw1; if (!Stand(overStand.Value, "over the thin top")) LetGo("over the thin top"); return; }
            N = nSoft = bN; P = b3 - N * dist; aSoft = 0f; Now = Mode.On; flip = true; Note = "on the far face";
        }
        // CLIMB-1d: over the top his hands walk on the rock: each keeps its hold till his shoulder has gone too far from it, then goes to the next one, one hand at a time.
        // The hold is the rock under where the clip has the hand when it gets there; if his arm is too short for that, nearer to the shoulder
        const float OverStepS = 0.24f;
        bool OverHand(Limb l, Vector3 m, Vector3 mv, float dt)
        {
            var o = l == limb[0] ? limb[1] : limb[0]; float arm = ((l.B.position - l.A.position).magnitude + (l.C.position - l.B.position).magnitude) * 0.985f; var sh = l.A.position; var sv = ovT > 2f * dt / ovDur ? Vector3.ClampMagnitude((sh - l.Sh) / dt, 3f) : Vector3.zero; l.Sh = sh; mv = Vector3.ClampMagnitude(mv, 3f);
            bool idle = l.ET >= OverStepS, free = o.ET >= OverStepS || !o.Planted; float far = (l.Pt - sh).magnitude; bool must = !l.Planted || far > arm + 0.02f, due = far > arm * 0.93f || (l.Pt - m).magnitude > 0.38f;
            if ((must && (free || !l.Planted)) || (idle && free && due))
            {
                float best = 9f; Vector3 bp = l.Pt, bn = N; foreach (float look in new[] { OverStepS + 0.12f, 0.1f }) { if (best < 9f) break; // where his shoulder will be; if no rock is in reach from there, from where it is now
                float ahead = Mathf.Min(look, (1f - ovT) * ovDur); var a = sh + sv * ahead; var q = m + mv * ahead; var hp = Hips + (sh - hips.position) * 0.3f + sv * ahead;
                var ot = o.Planted ? o.Pt + (o.Pt - q).normalized * -0.12f : hp; foreach (var toward in new[] { a, hp, ot }) for (float s = 0f; s < 1.01f; s += 0.06f)
                {
                    var x = Vector3.Lerp(q, toward, s); x.y = Mathf.Max(q.y, a.y) + 0.3f; if (!LedgeFind.Down(Q, x, 2.2f, out var g, out var gn, out _)) continue; var to = g + gn * S.wristOff; float e = (to - q).magnitude; if ((to - a).magnitude > arm * 0.97f || (to - sh).magnitude > arm + 0.12f || e >= best) continue; best = e; bp = to; bn = gn;
                } }
                if (best < 9f && (!l.Planted || (bp - l.Pt).magnitude > 0.06f)) { l.Pt = bp; l.PtN = bn; l.First = !l.Planted; l.E0 = l.Out - bp; l.ET = 0f; l.Planted = true; l.Real = false; }
            }
            if (!l.Planted) return false; l.ET += dt; float t = Mathf.Clamp01(l.ET / (l.First ? 0.15f : OverStepS)), k = 1f - Mathf.SmoothStep(0f, 1f, t); var at = l.Pt + l.E0 * k + Vector3.up * (Mathf.Min(0.14f, l.E0.magnitude * 0.35f) * Mathf.Sin(Mathf.PI * t)); l.Out = at; l.Was = l.Pt - m; l.Fix = Vector3.zero; l.N = Vector3.Slerp(l.N, l.PtN, 1f - Mathf.Exp(-dt / 0.08f)).normalized;
            var keep = l.C.rotation; MixBody.TwoBone(l.A, l.B, l.C, Vector3.Lerp(m, at, limbW)); l.C.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(N, Vector3.RotateTowards(N, l.N, 45f * Mathf.Deg2Rad, 0f)), limbW * (1f - k)) * keep; return true;
        }
        // the hand that feels for a top: up past the edge, over it, down again; the other one the next time
        public bool Feeling => feelW > 0f;
        float Feel(Limb l, ref Vector3 goal)
        {
            if (feelW <= 0f || !l.Hand) return 0f; bool mine = (l == limb[0]) == (Mathf.FloorToInt(feelT / 1.7f) % 2 == 0); if (!mine) return 0f; float t = feelT % 1.7f / 1.7f, g = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.05f, 0.3f, t)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.5f, 0.75f, t))) * feelW; if (g <= 0f) return 0f;
            float sd = l == limb[0] ? -0.18f : 0.18f; var to = Hips + U * (1.12f - 0.12f * Mathf.InverseLerp(0.3f, 0.5f, t)) + R * sd - N * (0.42f + 0.12f * Mathf.InverseLerp(0.2f, 0.45f, t)); if (Probe(to, N, out var h, 0.3f) && Vector3.Dot(h.point - to, N) > -0.05f) to = h.point + h.normal * 0.06f; goal = Vector3.Lerp(goal, to, g); return g;
        }
        Transform headB;
        void Head()
        {
            float dt = Time.deltaTime; bool on = noTop && Now == Mode.On; if (on && feelW <= 0f) feelT = 0f; feelW = Mathf.MoveTowards(feelW, on ? 1f : 0f, dt / 0.25f); if (feelW <= 0f) return; feelT += dt; if (!headB) headB = Mix.Anim.GetBoneTransform(HumanBodyBones.Head); if (!headB) return;
            float t = feelT % 1.7f / 1.7f, up = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 0.2f, t)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.45f, 0.6f, t))), sh = t > 0.5f ? Mathf.Sin((t - 0.5f) * 2f * Mathf.PI * 2f) : 0f; headB.rotation = Quaternion.AngleAxis(sh * 32f * feelW, U) * Quaternion.AngleAxis(-25f * up * feelW, R) * headB.rotation;
        }

        // ---- the fall counts from where he let go ----
        // the move rules keep the last height he stood at, and they are paused on the wall: after a climb down they would count from the top. Their own way to forget it (they do so for a dive or a climb) is used for their first step
        sealed class FromHere : IWalkRules
        {
            public IWalkRules Inner;
            public void Step(Walker w, Vector3 dir, bool sprint, float dt, ref WalkStep st) { if (ReferenceEquals(w.Rules, this)) w.Rules = Inner; float was = MoveAct.KnockedUntil; MoveAct.KnockedUntil = Time.time + 1f; try { Inner.Step(w, dir, sprint, dt, ref st); } finally { MoveAct.KnockedUntil = was; } }
        }

        // ---- the rifle on his back ----
        float stowK; bool stowOut; Vector3 stowP0; float stowL0;
        // B29 (the director, 12-23: "the gun is not in the hand after the climb"): no time from the let-go any more. It stays on his back in the air,
        // and comes to his hands when his feet have been on the ground this long: a new hold taken at once finds it still there
        const float RifleFeetS = 0.25f;
        bool rifleKept;
        float rifleFeetT;
        bool rifleFeet;
        // let go of: the body's own way down from 1 runs together with mine, not before it
        bool rifleFreed;
        float bodyStowWas;
        /// <summary>Off the hold, the rifle waits on his back for his feet to be down</summary>
        public bool RifleKept => rifleKept;
        // real ground under his feet: brushing a face on the way down counts as grounded for a frame
        bool GroundUnder()
        {
            if (!Player.Grounded) return false;
            return LedgeFind.Down(Q, Player.transform.position + Vector3.up * 0.4f, 0.9f, out _, out var gn, out _) && Deg(gn) <= S.bareTo + 1f;
        }
        void RifleKeep(bool on, float dt)
        {
            // the body puts it away for a climb of its own, or its way is over: it counts again
            if (Mix.StowW <= 0f || Mix.StowW > bodyStowWas + 1e-4f) rifleFreed = false;
            bodyStowWas = Mix.StowW;
            if (on)
            {
                rifleKept = true;
                rifleFeetT = 0f;
                rifleFeet = false;
                rifleFreed = false;
            }
            else if (rifleKept)
            {
                bool body = Mix.Climbing || Mix.ClimbExiting;
                // he is about to take hold again: after a push-off with the keys down toward it, or already pressing on a face
                bool again = !needRelease && (holdT > 0f || (pushedOff && Held() != Vector3.zero));
                // from the first touch on: jumping about after it does not put it off
                rifleFeet |= !body && GroundUnder();
                if (rifleFeet && !body && !again) rifleFeetT += dt;
                // aiming brings it at once, and it stays (B23)
                if (Mix.Aiming || Mix.Dead || rifleFeetT >= RifleFeetS)
                {
                    rifleKept = false;
                    rifleFreed = true;
                    Mix.StowKeepUntil = 0f;
                }
            }
            // the body puts it away for a climb of its own, or its way is over: it counts again
            // the body's own hook is a time: a few frames ahead
            if (rifleKept) Mix.StowKeepUntil = Time.time + Mathf.Max(0.1f, dt * 3f);
        }
        void Stow(float dt)
        {
            bool on = Now != Mode.Off || topping || taking || lying != Lie.None;
            RifleKeep(on, dt);
            bool kept = rifleKept && !Mix.Dead;
            stowK = Mathf.MoveTowards(stowK, on || ((Mix.StowW > 0f || kept) && stowK > 0f) ? 1f : 0f, dt / 0.3f); if (stowK <= 0f || stowOut) return; var s = Climber.S; stowP0 = s.stowPos; stowL0 = s.stowLean; stowOut = true; float k = Mathf.SmoothStep(0f, 1f, stowK); s.stowPos = Vector3.Lerp(stowP0, S.stowPos, k); s.stowLean = Mathf.Lerp(stowL0, S.stowLean, k);
        }
        void StowBack() { if (!stowOut || Climber == null || !Climber.S) return; Climber.S.stowPos = stowP0; Climber.S.stowLean = stowL0; stowOut = false; }

        // ---- the picture ----
        // the camera follows a point (MixBody gives it). Here that point is moved so the whole body is in the picture, and its stop after a fall is eased. Nothing in Core changes
        System.Func<Vector3> follow0, followMe; Vector3 camOff, camOffV, outP, outV; int camF = -1; bool haveOut; public Vector3 CamOff => camOff;
        float overT = 9f; // since he was last on his way over a top: there the camera does fall behind rock
        System.Func<bool> lead0, leadMe; // the camera's look-ahead for a fall: he moves down a wall fast, but he does not fall
        System.Func<bool> hold0, holdMe; // HULL-CAM-1 round 3: the camera's keep-in part of the room rule stands off on a climb
        void CamBind() { if (!Cam || Cam.Follow == null) return; follow0 = Cam.Follow; followMe = Follows; Cam.Follow = followMe; lead0 = Cam.FallLeadOff; leadMe = () => (Now != Mode.Off && Now != Mode.Over && overT > 0.6f) || (fade > 0f && Player && Player.Grounded) || (lead0 != null && lead0()); Cam.FallLeadOff = leadMe; see0 = Cam.SeeThrough; seeMe = c => (through.Count > 0 && c && through.ContainsKey(c)) || (see0 != null && see0(c)); Cam.SeeThrough = seeMe; hold0 = Cam.RoomHold; holdMe = () => Now != Mode.Off || Mix.Climbing || Mix.ClimbExiting || (hold0 != null && hold0()); Cam.RoomHold = holdMe; snow0 = Cam.SnowTop; if (snow0 != null) { snowMe = (x, z) => { float y = snow0(x, z); return land ? Mathf.Min(y, landY) : y; }; Cam.SnowTop = snowMe; } }
        void CamFree() { QuickFade(false); StowBack(); through.Clear(); land = false; topView = false; Brisk(false); if (Cam && followMe != null && Cam.Follow == followMe) Cam.Follow = follow0; if (Cam && leadMe != null && Cam.FallLeadOff == leadMe) Cam.FallLeadOff = lead0; if (Cam && seeMe != null && Cam.SeeThrough == seeMe) Cam.SeeThrough = see0; if (Cam && snowMe != null && Cam.SnowTop == snowMe) Cam.SnowTop = snow0; if (Cam && holdMe != null && Cam.RoomHold == holdMe) Cam.RoomHold = hold0; follow0 = null; }
        // with the face behind him the camera stands between him and it: it was pushed up to his neck, and took 0.6 s to come back. So with the gear on, a face he could take behind him does not stop the camera:
        // it goes back into the rock (whose inside is not drawn) and the whole man stays in the picture while the view turns round. A face looked through stays so till the camera is out of it, so it never jumps
        System.Func<Collider, bool> see0, seeMe; System.Func<float, float, float> snow0, snowMe; readonly System.Collections.Generic.Dictionary<Collider, float> through = new System.Collections.Generic.Dictionary<Collider, float>(); readonly System.Collections.Generic.List<Collider> gone = new System.Collections.Generic.List<Collider>();
        bool land; float landY; static readonly RaycastHit[] seeHits = new RaycastHit[24]; static readonly Collider[] seeCols = new Collider[16]; public int Through => through.Count; public float InT => inT; public Vector3 FaceN => N;
        Collider behind; // the shared camera looks ahead along his fall and would draw in for a face the boom does not touch yet: the face itself is named too
        bool away;
        // ANIM-6 (Coder 5): the view is no longer turned by a climb. In the body's own climbs by hand, gear or not, he may look away from the wall as well: it is looked through then, till he stands
        bool bareOn; Vector3 bareN; bool BareAway => bareOn && away;
        bool BareBehind()
        {
            bool climbs = Now == Mode.Off && !topView && (Mix.Climbing || Mix.ClimbExiting);
            if (climbs && Mix.Climbing && Mix.ClimbNow != null) bareN = -MixClimber.Flat(Quaternion.Euler(0f, Mix.ClimbYaw, 0f) * Mix.ClimbNow.into).normalized;
            bareOn = climbs || (bareOn && Now == Mode.Off && !topView && !Player.Grounded);
            if (!bareOn || bareN == Vector3.zero) return false;
            float off = Mathf.Abs(Mathf.DeltaAngle(Cam.Yaw, MixClimber.Heading(-bareN))); away = off > (away ? 26f : 33f);
            if (away) behind = LedgeFind.Ray(Q, hips.position + bareN * 0.3f, -bareN, 1.5f, out var wall) ? wall.collider : null;
            return away;
        }
        bool Behind()
        {
            if (BareBehind()) return true; if (!Able) return false; if (topView)
            {
                // B28: he is under the edge in 0.3 s and the view needs 1.6 s to come round: the face is looked through from the take on, till the camera is out of the rock
                behind = LedgeFind.Ray(Q, tP + tN * 0.3f, -tN, 1.5f, out var under) ? under.collider : null;
                return Mathf.Abs(Mathf.DeltaAngle(Cam.Yaw, MixClimber.Heading(-MixClimber.Flat(tN)))) > 20f;
            }
            // CLIMB-1e: on the wall with the view swung round past the face: the camera is in the rock behind him. The same: he looks out over the land with his whole body in the picture (it was pushed up to 0.5 m from his neck, 1.3 m in one frame)
            float off = Now == Mode.Off || Now == Mode.Over ? 0f : Mathf.Abs(Mathf.DeltaAngle(Cam.Yaw, MixClimber.Heading(-MixClimber.Flat(N)))); away = off > (away ? 26f : 33f); if (away) { behind = LedgeFind.Ray(Q, hips.position + N * 0.3f, -N, 1.5f, out var held) ? held.collider : null; return true; } // named at once: the shared camera also looks ahead along the turn
            if (Now != Mode.Off || Mix.Climbing || Mix.ClimbExiting) return false;
            // HULL-CAM-1 round 3: in a room (a roof over his head) the wall behind him is not a rock face to look through. After a hop inside the hull the whole hull (one collider) went see-through and the camera stood outside it, a wall between, till he turned
            if (Cam.Clip != null && Cam.Clip.roomOn && Cam.Clip.roomKeepIn && LedgeFind.Ray(Q, Player.transform.position + Vector3.up * 1.62f, Vector3.up, Mathf.Max(0.1f, Cam.Clip.roomRoofM - 1.62f), out _)) { behind = null; return false; }
            var back = -(Quaternion.Euler(0f, Cam.Yaw, 0f) * Vector3.forward);
            behind = null; if (groundT <= 0f && Vector3.Dot(Held(), back) < 0.5f) return false; foreach (float y in groundT <= 0f ? new[] { 1.1f, 0.5f } : new[] { 1.1f, 0.5f, -0.3f, -1.1f, -2f }) if (LedgeFind.Ray(Q, Player.transform.position + Vector3.up * y, back, 2.6f, out var h) && Deg(h.normal) >= WalkTop && Refuses(h) == null) { behind = h.collider; return true; } return false;
        }
        // over the edge he is gone behind it in 0.2 s: the rock fades that much faster for this moment
        float fadeWas = -1f;
        const float EdgeFadeS = 0.04f;
        void QuickFade(bool on)
        {
            if (Cam == null || Cam.Clip == null || on == fadeWas >= 0f) return;
            if (on)
            {
                fadeWas = Cam.Clip.fadeS;
                Cam.Clip.fadeS = EdgeFadeS;
                return;
            }
            Cam.Clip.fadeS = fadeWas;
            fadeWas = -1f;
        }
        void LookThrough(float dt)
        {
            var s = Cam.Settings; if (s == null) return; bool on = Behind();
            // B32: turning round to a face or hopping back at it, the face named behind him goes see-through at once too
            bool turnsTo = on && behind && Now == Mode.Off && (backTake || Mix.TurningTo || !Player.Grounded);
            QuickFade((Now != Mode.Off && edgeTake && inT < 0.7f) || turnsTo || (on && BareAway));
            if (!on && through.Count == 0) return; var q = Quaternion.Euler(Cam.Pitch, Cam.Yaw, 0f); var hd = outP + Vector3.up * 1.6f; var pv = outP + Vector3.up * (s.up + Cam.RiseNow) + Quaternion.Euler(0f, Cam.Yaw, 0f) * Vector3.right * s.right; var at = Cam.transform.position; landY = Player.transform.position.y + 0.2f;
            gone.Clear(); foreach (var c in through.Keys) gone.Add(c); foreach (var c in gone) through[c] += dt; if (on && behind) through[behind] = 0f;
            void Seen(Collider c, bool steep) { if (!c || LedgeFind.Own(Q, c)) return; if (through.ContainsKey(c)) through[c] = 0f; else if (on && steep) through[c] = 0f; }
            int n = Physics.SphereCastNonAlloc(pv, 0.2f, q * Vector3.back, seeHits, s.back + 0.4f, ~0, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) Seen(seeHits[i].collider, seeHits[i].distance <= 0f || Deg(seeHits[i].normal) >= WalkTop || !LedgeFind.IsTerrain(seeHits[i].collider));
            var side = pv - hd; n = Physics.SphereCastNonAlloc(hd, 0.2f, side.normalized, seeHits, side.magnitude, ~0, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) Seen(seeHits[i].collider, seeHits[i].distance <= 0f || Deg(seeHits[i].normal) >= WalkTop || !LedgeFind.IsTerrain(seeHits[i].collider));
            n = Physics.OverlapSphereNonAlloc(at, 0.25f, seeCols, ~0, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) Seen(seeCols[i], !LedgeFind.IsTerrain(seeCols[i]));
            land = false; foreach (var c in gone) if (!c || through[c] > 0.15f) { if (c && LedgeFind.IsTerrain(c) && snow0 != null && snow0(at.x, at.z) + 0.3f > at.y) continue; through.Remove(c); } foreach (var c in through.Keys) if (LedgeFind.IsTerrain(c)) land = true;
        }
        Vector3 topB;
        Vector3 Follows()
        {
            if (follow0 == null) return Player.transform.position; if (camF == Time.frameCount) return outP; camF = Time.frameCount; float dt = Mathf.Max(1e-4f, Time.deltaTime), f = Mathf.Clamp(dt * 60f, 0.5f, 3f); var b = follow0();
            // taken from the top: the walker still stands on the edge while the man hangs under it, and is brought down when he has the face. The followed point stayed in the block with the walker and came out again (0.7 m in and out): it rides on the man from the drop on
            if (taking) b = Vector3.Lerp(b, hipsP + Vector3.down, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.2f, 1.05f, Mix.ClimbClipS))); if (Now == Mode.Off) topB = b - hipsP; else if (full && inT < 1.1f) b = Vector3.Lerp(hipsP + topB, b, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.5f, 1.1f, inT)));
            Frame(b, dt); var raw = b + camOff;
            if (!haveOut || (raw - outP).magnitude > 2f) { outP = raw; outV = Vector3.zero; haveOut = true; return outP; }
            var v = raw - outP; if (((Now == Mode.Off && clearT < 2.5f) || (Now != Mode.Off && (inT < Mathf.Max(caught ? 1f : 0.6f, takeS + 0.4f) || (edgeTake && inT < 2.5f && v.magnitude > 0.03f)))) && bound) { v = outV * f + Vector3.ClampMagnitude(v - outV * f, 0.058f * f); if (Now != Mode.Off) v = Vector3.ClampMagnitude(v, Mathf.Max(outV.magnitude * f, S.catchCamMs / 60f * f)); } outV = v / f; outP += v; LookThrough(dt); return outP;
        }
        Transform toeA, toeB; Vector3 Low() { if (!toeA) { toeA = Mix.Anim.GetBoneTransform(HumanBodyBones.LeftToes); toeB = Mix.Anim.GetBoneTransform(HumanBodyBones.RightToes); } return (toeA.position.y < toeB.position.y ? toeA : toeB).position - Vector3.up * 0.2f; }
        // where he was last drawn: the pose before the climb is laid over it (what the bones say when the camera asks) is somewhere else
        Vector3 headP, hipsP, lowP, handA, handB; void Seen() { handA = Mix.Anim.GetBoneTransform(HumanBodyBones.LeftHand).position; handB = Mix.Anim.GetBoneTransform(HumanBodyBones.RightHand).position; if (!headB) headB = Mix.Anim.GetBoneTransform(HumanBodyBones.Head); headP = headB.position; hipsP = hips.position; lowP = Low(); }
        void Frame(Vector3 b, float dt)
        {
            var want = Vector3.zero; bool wall = Now != Mode.Off, air = Now == Mode.Off && groundT > 0.05f && !Mix.Climbing, near = Able && bound && (wall || air || seamT < 2.5f || Climber.HandsW > 0.05f || Mix.Climbing); var s = Cam.Settings;
            if (near && s != null)
            {
                var q = Quaternion.Euler(Cam.Pitch, Cam.Yaw, 0f); var c = b + Vector3.up * s.up + Quaternion.Euler(0f, Cam.Yaw, 0f) * Vector3.right * s.right - q * Vector3.forward * s.back; var iq = Quaternion.Inverse(q); float k = Mathf.Tan(Cam.Cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * S.camFill * (!wall && Mix.Climbing ? 0.72f : 1f);
                Vector3 hi, lo; if (wall) { hi = iq * (Want() + U * 0.95f - c); lo = iq * (Want() - U * 0.98f - c); { var t = iq * (lowP - c); if (t.y < lo.y) lo = t; } if (Now == Mode.Over) { var hh = iq * (hipsP + Vector3.up * 0.75f - c); if (hh.y > hi.y) hi = hh; } } else { hi = iq * (headP + Vector3.up * 0.12f - c); lo = iq * ((Mix.Climbing || seamT < 0.6f ? lowP : hipsP - Vector3.up * 0.1f) - c); if (hi.y < lo.y) (hi, lo) = (lo, hi); } if (taking) { float k0 = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.35f, 0.9f, Mix.ClimbClipS)); if (k0 > 0f) { var t = iq * (Vector3.Lerp(lowP, tP + tN * 0.45f - UpOn(tN) * 0.9f, k0) - c); if (t.y < lo.y) lo = t; } } if (taking || (full && inT < 0.9f)) foreach (var hp in new[] { handA, handB }) { var t = iq * (hp - c); if (t.y > hi.y) hi = t; }
                float back = Mathf.Clamp((hi.y - lo.y) / (2f * k) - (hi.z + lo.z) * 0.5f, 0f, S.camBackMax), vMin = hi.y - k * (hi.z + back), vMax = lo.y + k * (lo.z + back), v = vMin > vMax ? (vMin + vMax) * 0.5f : Mathf.Clamp(0f, vMin, vMax); want = q * new Vector3(0f, Mathf.Clamp(v, -1.2f, 1.2f), -back);
                if (want.y < 0f && LedgeFind.Ray(Q, new Vector3(c.x + want.x, c.y + 0.3f, c.z + want.z), Vector3.down, 2.5f, out var gp) && !(Now != Mode.Off && through.ContainsKey(gp.collider))) want.y = Mathf.Max(want.y, Mathf.Min(0f, gp.point.y + 0.45f - c.y)); // not so low that the ground pushes the camera in
            }
            camOff = Vector3.SmoothDamp(camOff, want, ref camOffV, Mathf.Max(0.05f, S.camFrameS * (Now == Mode.Over || overT < 0.9f || Now == Mode.Hop || air || (caught && inT < 1f) || (!wall && Mix.Climbing) ? 0.4f : 0.6f) * (wall && want.y < camOff.y ? (overT < 0.9f ? 0.55f : 0.4f) : 1f)), !wall && Mix.Climbing ? 1.2f : 20f /* B19: the body's own climb down is 1.5 times faster now; the framing on top of it took the camera to 15.4 cm a frame (12.3 without) */, dt); if (want == Vector3.zero && camOff.sqrMagnitude < 1e-7f) camOff = camOffV = Vector3.zero;
        }
    }
}
