using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.AnimMix
{
    // ANIM-2: the climb driver, on its own (it lived in the bench host). One component for the bench, the playground and later the game (the playground standard: no copies).
    // It chains the climb clips (ClimbOut), offers the two outs every frame (Outs: let go, cut), and ends on the rifle idle (Finish). The host calls Tick() once a frame.
    // Bench: the host puts him at a clip's own stand and gives the stand's block (StandBlock). World (ANIM-2): the surfaces are the real colliders and the ground (see the World part below).
    [DefaultExecutionOrder(300)]
    public sealed partial class MixClimber : MonoBehaviour
    {
        public MixSettings S; public MixBody Mix; public Walker Player; public WalkerInput Input; public System.Func<float, float, float> GroundY;
        float Gy(float x, float z) => World ? WorldBase(x, z) : GroundY(x, z);
        float TopY(Vector3 p) { if (!World) return chainY; p.y = chainY; float y = SupportAt(p); return Mathf.Abs(y - chainY) < 0.6f ? y : chainY; }
        public void ResetChain(float y) { chainY = y; Chain.Clear(); LiftedSteps = 0; ExitNote = ""; }
        /// <summary>Once a frame, from the host: the outs, then the next clip of the chain when one ends. False = a clip ended with the exits off (the bench's plain look at one clip): the host puts him back.</summary>
        int tpSeen; public int MovedOff { get; private set; } void Tp(Vector3 p, float yaw) { Player.Teleport(p, yaw); tpSeen = Player.Teleports; }
        /// <summary>ANIM-3, for the free climb (Coder 6): puts him somewhere as part of a climb: the teleport guard in Tick does not take it for a move from outside</summary>
        public void OwnMove(Vector3 p, float yaw) => Tp(p, yaw);
        public bool Tick()
        {
            if (Player.Teleports != tpSeen) { tpSeen = Player.Teleports; if (World && (Mix.Climbing || Mix.ClimbExiting)) /* the bench host places him itself as part of its exits */ { Mix.EndClimb(); Mix.Snap(Player.transform.eulerAngles.y); Chain.Clear(); MovedOff++; } catchUntil = 0f; downHeldT = 0f; LowTop = JumpCatch = false; tapT = -9f; } // ANIM-3: he was put somewhere by something that is not this climb (a respawn, a test): no climb, no catch and no climb down is left running
            if (World) WorldTick();
            Outs();
            if (Mix.Climbing && Mix.ClimbDone) { if (ExitsOn) ClimbOut(); else return false; }
            return true;
        }
        // ANIM-1i / 1j: the way out of each climb on the bench, as a chain of clips; the feet are pinned through each change of clip
        public GameObject StandBlock; public string ExitNote = ""; public bool ExitsOn = true; public int ExitCount { get; private set; } public float ExitBlend { get; private set; }
        public readonly List<string> Chain = new List<string>(); public int LiftedSteps { get; private set; } float chainY; public float ChainY { get => chainY; set => chainY = value; }
        public MixSettings.Climb Part(string n) => S.climbs.Find(x => x.name == n);
        public static float Heading(Vector3 v) => Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg; public static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }
        public float Cut(MixSettings.Climb c)
        {
            var s = S;
            switch (c.name)
            {
                case "climb box": return s.climbBoxCutS; case "climb down": return s.climbCutDown; case "climb freehang": return c.length - s.climbHangAt;
                case "climb wall up": return c.length - s.climbUpAt; case "climb wall down": return c.length - s.climbDownAt; // a loop goes on under the blend: the next clip takes over while both hands hold
                case "climb braced to crouch": return 0.03f; case "climb crouch to stand rifle": return 0.05f; case "climb braced drop": case "climb braced drop turned": return 0.1f; case "climb to top": return c.length - s.climbTopAt; case "climb low b": return s.ledge.mantleCutS; case "climb hop": return 0.04f; // ANIM-1q: both hand over to the shared top-out early in their own clip
            }
            return 0f;
        }
        const float Heel = 0.22f; // toe to heel
        /// <summary>Is this point over the stand's block (when he is up on it)? On the ground every point is.</summary>
        bool OnTop(Vector3 p)
        {
            if (World) { p.y = chainY; return Mathf.Abs(SupportAt(p) - chainY) < 0.25f; }
            if (!StandBlock || chainY < Gy(p.x, p.z) + 0.3f) return true;
            var l = StandBlock.transform.InverseTransformPoint(p); var sc = StandBlock.transform.lossyScale; return Mathf.Abs(l.x) * sc.x < sc.x * 0.5f - 0.03f && Mathf.Abs(l.z) * sc.z < sc.z * 0.5f - 0.03f;
        }
        /// <summary>ANIM-1m: the two outs of a climb: let go (before the body is over the top), cut the rest short (feet planted)</summary>
        /// <summary>ANIM-3: climbs down ended as soon as his feet were down (no key)</summary>
        public int DownEnds;
        public bool DropOK { get; private set; } public bool CutOK { get; private set; }
        public bool TestDrop, TestCut; public int Drops { get; private set; } public int Cuts { get; private set; } public string OutNote { get; private set; } = "";
        readonly object climbKey = new object(); Vector3 pToeL, pToeR; bool haveToes; bool moveFresh, backFresh, dodgeFresh, heldAll, narrowHold; public bool NarrowHold => narrowHold; float startGround; public bool OnStartGround { get; private set; }
        float SupportAt(Vector3 p)
        {
            if (World) return WorldSupport(p);
            float g = Gy(p.x, p.z);
            if (StandBlock) { var l = StandBlock.transform.InverseTransformPoint(p); if (Mathf.Abs(l.x) < 0.5f && Mathf.Abs(l.z) < 0.5f) g = Mathf.Max(g, StandBlock.GetComponent<Renderer>().bounds.max.y); }
            return g;
        }
        // Every frame of a climb: which out is on offer, and take it when asked. Before the body is over the top (his hips still out in front of the face, his feet not both down): the drop key (S) lets go at once and he falls.
        // With both feet down on one level and his hips up over them: a move input or the dodge keys cut the rest of the clip, blending to the rifle idle where he stands.
        public void Outs()
        {
            var s = S; var A = Mix.Anim; var tl = A.GetBoneTransform(HumanBodyBones.LeftToes); var tr = A.GetBoneTransform(HumanBodyBones.RightToes); var hips = A.GetBoneTransform(HumanBodyBones.Hips);
            var kb0 = Keyboard.current; bool play0 = Input.enabled && kb0 != null; bool moveHeld = Player.Move.sqrMagnitude > 0.09f, backHeld = play0 && kb0.sKey.isPressed;
            if (!moveHeld) heldAll = narrowHold = false; // 2f: held W carried him off the far side of a top narrower than 1 m: after such a climb he stands till the key is let go
            Player.SetSpeedShare(climbKey, Mix.Climbing || Mix.ClimbExiting || narrowHold ? 0f : 1f);
            if (!Mix.Climbing || Mix.ClimbNow == null) { DropOK = CutOK = false; haveToes = false; OnStartGround = false; return; }
            // 2c: a key held since before the climb key (W held through Space, as a player presses it) asks for nothing until it has been let go and pressed again
            if (!haveToes) { heldAll = moveHeld; moveFresh = !moveHeld; backFresh = !backHeld; startGround = SupportAt(Player.transform.position); }
            if (!moveHeld) moveFresh = true; if (!backHeld) backFresh = true;
            var c = Mix.ClimbNow; float dt = Mathf.Max(1e-4f, Time.deltaTime); float vl = haveToes ? (tl.position - pToeL).magnitude / dt : 9f, vr = haveToes ? (tr.position - pToeR).magnitude / dt : 9f; pToeL = tl.position; pToeR = tr.position; haveToes = true;
            float sl = SupportAt(tl.position), sr = SupportAt(tr.position), sup = Mathf.Max(sl, sr);
            bool down = tl.position.y - sl < 0.07f && tr.position.y - sr < 0.07f && tl.position.y - sl > -0.1f && tr.position.y - sr > -0.1f && Mathf.Abs(sl - sr) < 0.1f && vl < 0.4f && vr < 0.4f;
            // ANIM-1o: one foot down on the surface is enough when his hips are up over that same surface (the other foot takes its step in the blend): the cut comes as early as he can stand
            bool dl = Mathf.Abs(tl.position.y - sl - 0.02f) < 0.08f && vl < 0.4f, dr = Mathf.Abs(tr.position.y - sr - 0.02f) < 0.08f && vr < 0.4f; float one = dl && dr ? Mathf.Max(sl, sr) : dl ? sl : sr;
            bool over = (dl || dr) && Mathf.Abs(SupportAt(hips.position) - one) < 0.1f && hips.position.y - one > 0.45f && Flat(hips.position - (dl && (!dr || sl >= sr) ? tl : tr).position).magnitude < 0.45f;
            if (over) sup = one;
            bool cutBase = (down || over) && hips.position.y - sup > 0.45f && !Mix.ClimbJoining && Mix.ClimbTime > 0.1f;
            // 2c: a cut that would stand him back on the ground he started from (going up: still at the foot; going down: still on the top) is not on offer: only S asks for that
            OnStartGround = Mathf.Abs(sup - startGround) < s.ledge.cutStartBand; CutOK = cutBase && !OnStartGround;
            // 2c2: held since before the climb key, it still asks for nothing on the ground he started from; with his feet down on the surface he ends on it counts as a press (the cut comes where a tap would get it)
            if (CutOK && Mathf.Abs(sup - chainY) < s.ledge.cutStartBand) moveFresh = true;
            float u = Vector3.Dot(Mix.ClimbLocal(hips.position), c.into) - c.face; bool hasFace = c.face > -50f;
            // ANIM-1p: all of him is on the surface he ends on: both feet near it and his hips over it (a foot may still be settling). From here there is nothing to let go of: back cuts like any move
            float hs = SupportAt(hips.position); bool landed = Mathf.Abs(sl - sr) < 0.1f && Mathf.Abs(hs - sl) < 0.1f && tl.position.y - sl < 0.2f && tr.position.y - sr < 0.2f && tl.position.y - sl > -0.1f && tr.position.y - sr > -0.1f && hips.position.y - hs > 0.3f;
            // where a let-go would put the capsule: under his hips, clear of the wall. ANIM-1p: if that is on the block (his hips are over the top) there is nothing to let go of: no let-go there
            var dropInto = Quaternion.Euler(0f, Mix.ClimbYaw, 0f) * c.into; var dropAt = hips.position; dropAt.y = Mathf.Min(tl.position.y, tr.position.y) - 0.02f;
            if (hasFace && u > -0.35f) dropAt -= dropInto * (u + 0.35f);
            dropAt.y = Mathf.Max(dropAt.y, Gy(dropAt.x, dropAt.z) + 0.02f); bool OnBlock(Vector3 p) => SupportAt(p) > (Hanging ? hips.position.y : Gy(p.x, p.z) + 0.1f); /* hanging on a far edge: the floor under him can be a floor over the ground (a slab, a rock): it is no block to him, S did nothing there */ bool dropOnBlock = OnBlock(dropAt);
            // ANIM-1p: just outside the block the capsule still caught its edge and he stood there instead of falling (the freehang, let go at 1.3 s): it goes out till its whole width is clear
            if (!dropOnBlock) { float rad = Player.Controller.radius + 0.06f; for (int i = 0; i < 12 && OnBlock(dropAt + dropInto * rad); i++) dropAt -= dropInto * 0.05f; }
            DropOK = !landed && !dropOnBlock && !Mix.ClimbJoining && (Mix.ClimbTime > 0.4f || Hanging) && (!hasFace || u < 0.05f) && hips.position.y - Gy(hips.position.x, hips.position.z) > 0.3f;
            var kb = Keyboard.current; bool play = Input.enabled && kb != null;
            // ANIM-1p: S / back lets go while any part of him is still off the surface he ends on (both feet are not down on it yet), also when the cut is on offer; forward, sideways or a dodge cut the tail.
            // With all of him on it, back cuts like any move
            bool fallNow = World && downFall && !landed && !dropOnBlock && ((c.name == "climb braced drop turned" && Mix.ClimbClipS >= s.ledge.fallShift.x) || (c.name == "climb drop to freehang" && !downBraced && Mix.ClimbClipS >= c.length - s.ledge.hangTailCutS - 0.06f)); // ANIM-3: too high to be let down to the ground: at the end of the turn on the edge he lets go, and falls for real from the hang
            bool back = TestDrop || fallNow || (play && kb.sKey.isPressed && backFresh) || (Hanging && (HangLetGo || (play && (kb.sKey.isPressed || kb.leftCtrlKey.wasPressedThisFrame))));
            bool early = World && c.name == "climb low b" && Mix.ClimbTime < s.ledge.mantleMinS; // ANIM-3 (Lead 12-23, Coder 2: W held gave control back after 0.77 s at 1.4 m, a tap after 1.35 s): a held move key cuts only the settle at the end of the mantle, not the climb
            bool cut = TestCut || (!back && moveFresh && !early && Player.Move.sqrMagnitude > 0.25f && !(play && kb.sKey.isPressed)) || (back && landed) || (play && (kb.spaceKey.wasPressedThisFrame || kb.leftCtrlKey.wasPressedThisFrame)), drop = back && !landed;
            float face = Heading(Flat(hips.forward));
            // ANIM-3 (Lead 12-23, Coder 2: feet down 2.1 to 2.3 s after the edge, keys back at 2.8 to 3.0 s): going down, with both feet down on the ground he ends on and his hips over it, the rest of the clip (he only stands up in it) is blended out at once: keys back downOutS later
            bool downEnd = World && s.ledge.downOutS > 0f && !TestDrop && (c.name == "climb braced drop turned" || c.name == "climb freehang drop" || c.name == "climb down") && down && !OnStartGround && Mathf.Abs(hs - sup) < 0.1f && hips.position.y - sup > 0.25f && !Mix.ClimbJoining && Mix.ClimbTime > 0.1f && !(back && !landed);
            if ((CutOK && cut) || downEnd || (cutBase && OnStartGround && back && landed && !TestDrop))
            {
                chainY = sup; bool byKey = (CutOK && cut) || !downEnd; if (byKey) Cuts++; else DownEnds++; OutNote = byKey ? $"cut at {Mix.ClimbTime:0.00} s of '{c.name}'" : $"feet down at {Mix.ClimbTime:0.00} s of '{c.name}'";
                if (!float.IsNaN(SquareYaw)) { if (Mathf.Abs(Mathf.DeltaAngle(face, SquareYaw)) < 70f) face = SquareYaw; else SquareYaw = float.NaN; } else
                { float view = ViewYaw != null ? ViewYaw() : Player.Yaw; if (Mathf.Abs(Mathf.DeltaAngle(face, view)) < s.climbCutViewDeg && (!World || TopY(IdleAt(view)) > TopY(IdleAt(face)) - 0.1f)) face = view; } // 2e: cut while he roughly faces the view, he ends facing it (the clip's hips are turned up to 41 deg from the way he climbs: he stood that far off the view after a cut on a low step)
                
                Finish(byKey ? s.climbCutBlendS : s.ledge.downOutS, face, byKey ? " (cut short by the player)" : " (his feet are down)"); DropOK = CutOK = false; return;
            }
            if ((DropOK || fallNow) && drop)
            {
                if (fallNow && !float.IsNaN(SquareYaw) && Mathf.Abs(Mathf.DeltaAngle(face, SquareYaw)) < 90f) face = SquareYaw; /* ANIM-6: square to the wall (his hips are turned 36 deg in the clip there: he fell, landed and stood that far off, then turned back) */
                var into = Quaternion.Euler(0f, Mix.ClimbYaw, 0f) * c.into; var hipsWas = hips.position; var rotWas = Mix.transform.rotation; var p = dropAt;
                if (StandBlock && !StandBlock.GetComponent<Collider>()) StandBlock.AddComponent<BoxCollider>();
                Drops++; OutNote = $"{(fallNow ? "too high to climb down: he lets go" : "let go")} at {Mix.ClimbTime:0.00} s of '{c.name}', {p.y - Gy(p.x, p.z):0.00} m up"; Chain.Add(c.name + (fallNow ? " -> lets go (too high to climb down: a real fall)" : " -> let go (the drop key)")); if (fallNow) { DownFalls++; downFall = false; }
                bool hung = Hanging; Tp(p, face); ClearOfBlock(face); Mix.ReleaseClimb(hipsWas, face, s.climbDropS * (Hanging ? 1.4f : 1f) /* the arms are straight up: a hand went 17 cm in a frame */, rotWas, false, fallNow); if (World) LetGoAway(hipsWas, hung); ExitCount++; DropOK = CutOK = false;
            }
        }
        // the walker's capsule out of the block, level (on its top he is not in it)
        void ClearOfBlock(float yaw)
        {
            if (World) { WorldClear(yaw); return; }
            var bc = StandBlock ? StandBlock.GetComponent<BoxCollider>() : null; var cc = Player.GetComponent<CharacterController>(); if (!bc || !cc) return; Physics.SyncTransforms();
            for (int i = 0; i < 3; i++)
            {
                if (!Physics.ComputePenetration(cc, Player.transform.position, Player.transform.rotation, bc, bc.transform.position, bc.transform.rotation, out var d, out float dist) || dist < 0.001f) return;
                d.y = 0f; if (d.magnitude < 0.2f) return; Tp(Player.transform.position + d.normalized * (dist + 0.03f), yaw); Physics.SyncTransforms(); ClearedCm = Mathf.Max(ClearedCm, dist * 100f);
            }
        }
        public float ClearedCm; public bool InBlock() { if (World) return WorldPen(out _, out float wd) && wd > 0.02f; var bc = StandBlock ? StandBlock.GetComponent<BoxCollider>() : null; var cc = Player.GetComponent<CharacterController>(); if (!bc || !cc) return false; Physics.SyncTransforms(); return Physics.ComputePenetration(cc, Player.transform.position, Player.transform.rotation, bc, bc.transform.position, bc.transform.rotation, out var d, out float dist) && dist > 0.02f && new Vector2(d.x, d.z).magnitude > 0.5f; }
        void Say(string note) { ExitNote = note; Chain.Add(note); }
        public void ClimbOut()
        {
            if (World && WorldOut()) return;
            var s = S; var c = Mix.ClimbNow; var at = Mix.transform.position; float yaw = Mix.ClimbYaw; var rot = Quaternion.Euler(0f, yaw, 0f);
            var over = Part("climb braced to crouch"); var up = Part("climb crouch to stand rifle"); var drop = Part("climb braced drop");
            var tl = Mix.Anim.GetBoneTransform(HumanBodyBones.LeftToes); var tr = Mix.Anim.GetBoneTransform(HumanBodyBones.RightToes);
            if ((c.name == "climb to top" || c.name == "climb freehang") && over != null && up != null)
            {   // ANIM-1q: one top-out for every tall climb. Both hands are on the edge: Braced Hang To Crouch takes over, put so that its top and wall face are this clip's; then he stands up
                bool hang = c.name == "climb freehang"; var a2 = at + rot * new Vector3(0f, c.top - over.top, c.face - over.face); chainY = a2.y + over.top;
                Mix.Climb(over, 1, a2, hang ? s.climbHangFrom : s.climbTopOutFrom, s.climbTopOutBlendS, Cut(over), yaw); Say($"{(hang ? "free hang" : "to top")} -> 'braced hang to crouch' from {(hang ? s.climbHangFrom : s.climbTopOutFrom):0.00} s, blended {s.climbTopOutBlendS:0.00} s"); return;
            }
            if (c.name == "climb wall up" && over != null && up != null)
            {   // both hands hold: the upper one is the ledge's edge. Braced hang to crouch takes over, then he stands up
                var a2 = at + rot * new Vector3(0f, s.climbUpDy, c.face - over.face); chainY = a2.y + over.top;
                Mix.Climb(over, 1, a2, s.climbUpFrom, s.climbUpBlendS, Cut(over), yaw); Say($"wall up -> 'braced hang to crouch' from {s.climbUpFrom:0.00} s, blended {s.climbUpBlendS:0.00} s"); return;
            }
            if (c.name == "climb drop to freehang")
            {   // ANIM-2b: he has turned round on the edge and holds it. High enough: Freehang Drop, put so its ledge and its hands are these; lower: the braced drop (feet on the wall), since his legs would be in the floor
                var R = s.ledge; float edgeY = at.y + c.top; var free = Part("climb freehang drop"); var dropT = Part("climb braced drop turned"); bool lo = ((World ? downBraced : edgeY - Gy(at.x, at.z) < R.hangFreeFrom) || free == null) && dropT != null; var d2 = lo ? dropT : free;
                if (d2 != null)
                {
                    var a2 = at + rot * new Vector3(-0.30f, 0f, -c.face + d2.face); /* both are imported turned round: their root stands as this clip's does */ a2.y = lo ? edgeY - R.hangHandsY : edgeY - d2.top; float floor = Gy(a2.x, a2.z); chainY = floor;
                    Mix.Climb(d2, 1, a2, lo ? R.hangBracedFrom : 0f, lo ? R.hangToBracedS : R.hangDropBlendS, lo ? Cut(drop) : 0.1f, yaw);
                    var fs = lo ? R.fallShift : R.hangFallShift; Mix.ClimbShift(downFall ? Vector3.zero /* ANIM-3: he lets go where the fall begins: the clip is not stretched to a floor many metres down (a hand went 168 cm in a frame off the back of face 65) */ : Vector3.up * (floor - a2.y), fs.x, fs.y, true);
                    if (lo && (!World || R.hangLandOut)) Mix.ClimbSpin(s.climbDropTurn, s.climbDropTurnFrom, s.climbDropTurnTo); // 2c2: in the world he lands facing the wall, the camera behind him and outside it (turned away, the camera had to go between his back and the wall: only his head was in the picture)
                    Say($"turned round on the edge -> '{(lo ? "braced hang drop" : "freehang drop")}', falls {Mathf.Max(0f, a2.y - floor - (lo ? 0f : 0f)):0.00} m more than the clip"); return;
                }
            }
            if (c.name == "climb wall down" && drop != null)
            {   // both hands hold, 2.5 m over the ground: he lets go, turns in the air and lands
                var a2 = at + rot * new Vector3(0f, s.climbDownDy, c.face - drop.face); a2.y = Gy(a2.x, a2.z); chainY = a2.y;
                Mix.Climb(drop, 1, a2, 0f, s.climbDropBlendS, Cut(drop), yaw); Mix.ClimbSpin(s.climbDropTurn, s.climbDropTurnFrom, s.climbDropTurnTo);
                Say($"wall down -> 'braced hang drop', blended {s.climbDropBlendS:0.00} s, turning {s.climbDropTurn:0} deg in the air"); return;
            }
            if ((c.name == "climb braced to crouch" || c.name == "climb box") && up != null)
            {   // crouched on the top (the box: one foot on it): the stand-up clip is put where the foot that bears him is; the other foot steps to its place
                bool box = c.name == "climb box"; if (box) chainY = at.y + c.top; float face = box ? yaw + Heading(c.into) : yaw, blend = box ? s.climbBoxStandS : s.climbStandBlendS; var r2 = Quaternion.Euler(0f, face, 0f);
                bool left = box; var toe = (left ? tl : tr).position; var a2 = toe - r2 * (left ? up.l0 : up.r0); a2.y = chainY;
                if (StandBlock && !StandBlock.GetComponent<Collider>()) StandBlock.AddComponent<BoxCollider>();
                // the box: his foot is on the very edge, and the clip would put the other foot behind it, off the top. He stands up as far in as it takes for that foot, heel too, to be on it
                if (box) for (int i = 0; i < 9 && !OnTop(a2 + r2 * (up.r0 - Vector3.forward * Heel)); i++) a2 += r2 * Vector3.forward * 0.05f;
                var other = a2 + r2 * (left ? up.r0 : up.l0); if (World) other.y = TopY(other) + (left ? up.r0 : up.l0).y;
                Mix.PinFoot(left, new Vector3(toe.x, TopY(toe) + (left ? up.l0 : up.r0).y, toe.z)); Mix.StepFoot(!left, other, blend, s.climbStepLift); LiftedSteps++;
                Mix.Climb(up, 1, a2, 0f, blend, Cut(up), face); Say($"{(box ? "box" : "crouched on the top")} -> 'crouch to standing with rifle', blended {blend:0.00} s, {(left ? "left" : "right")} foot pinned, the other steps"); return;
            }
            Finish(s.climbIdleS, !float.IsNaN(SquareYaw) ? SquareYaw : Mix.transform.eulerAngles.y + c.endFace, "");
        }
        // the last blend, to the rifle idle: the idle is put where his feet are (the foot nearer under him stays, the other stays too or takes one lifted step)
        // 2e: where Finish would stand the idle for a facing (the same choice of foot): a cut asks before it turns him to the view (turned, the idle stood off a 0.4 m block's edge and he ended on the ground)
        Vector3 IdleAt(float toYaw)
        {
            var s = S; var tl = Mix.Anim.GetBoneTransform(HumanBodyBones.LeftToes); var tr = Mix.Anim.GetBoneTransform(HumanBodyBones.RightToes); var hp = Mix.Anim.GetBoneTransform(HumanBodyBones.Hips).position; var rq = Quaternion.Euler(0f, toYaw, 0f);
            Vector3 toL = tl.position - rq * s.idleToeL, toR = tr.position - rq * s.idleToeR; bool keepL = Flat(toL + rq * s.idleHips - hp).magnitude <= Flat(toR + rq * s.idleHips - hp).magnitude;
            bool okL = OnTop(toL + rq * (s.idleToeR - Vector3.forward * Heel)), okR = OnTop(toR + rq * (s.idleToeL - Vector3.forward * Heel)); if (okL != okR) keepL = okL;
            return keepL ? toL : toR;
        }
        /// <summary>2c3: a going-down ends with him and the view square to the wall he came down: its heading, deg (NaN = no going-down, or it was cut while he faced another way). The clips end 46-81 deg off it: W then went slantwise into the wall</summary>
        public float SquareYaw = float.NaN;
        void Finish(float bl, float toYaw, string why)
        {
            var s = S; var c = Mix.ClimbNow; var at = Mix.transform.position; float yaw = Mix.ClimbYaw;
            var tl = Mix.Anim.GetBoneTransform(HumanBodyBones.LeftToes); var tr = Mix.Anim.GetBoneTransform(HumanBodyBones.RightToes);
            var hp = Mix.Anim.GetBoneTransform(HumanBodyBones.Hips).position; var fromRot = Quaternion.Euler(0f, Mix.transform.eulerAngles.y, 0f);
            Vector3 a = tl.position, b = tr.position; var rq = Quaternion.Euler(0f, toYaw, 0f);
            Vector3 toL = a - rq * s.idleToeL, toR = b - rq * s.idleToeR; // the idle put on his left foot, or on his right: the one that moves his hips less
            bool keepL = Flat(toL + rq * s.idleHips - hp).magnitude <= Flat(toR + rq * s.idleHips - hp).magnitude;
            bool okL = OnTop(toL + rq * (s.idleToeR - Vector3.forward * Heel)), okR = OnTop(toR + rq * (s.idleToeL - Vector3.forward * Heel)); if (okL != okR) keepL = okL; // not the one that would put the other foot off the top
            Vector3 to = keepL ? toL : toR; to.y = chainY; if (World) to.y = chainY = TopY(to);
            if (World && thinUp && LastLedge.Thin && Mathf.Abs(chainY - LastLedge.Crest.y) < 0.3f)
            {
                // climb.ledge_on_built: a built top is too thin for where the clip ends
                // a key held stands still till it is let go
                to.x = LastLedge.Stand.x;
                to.z = LastLedge.Stand.z;
                to.y = chainY = LastLedge.Stand.y;
                narrowHold |= Player.Move.sqrMagnitude > 0.09f;
            }
            thinUp = false;
            bool high = to.y > Gy(to.x, to.z) + 0.3f, pushed = false;
            if (World && heldAll && s.climbNarrowM > 0f && Player.Move.sqrMagnitude > 0.09f) { var m = Vector2.ClampMagnitude(Player.Move, 1f); var dir = Flat(Quaternion.Euler(0f, Player.Yaw, 0f) * new Vector3(m.x, 0f, m.y)).normalized; float was = to.y; var on = WorldUnder(to); for (float d = 0.1f; d <= s.climbNarrowM + 0.01f && !narrowHold; d += 0.1f) { var p = to + dir * d; p.y = was; float y = SupportAt(p); var cu = WorldUnder(p); if (y < was - 0.3f || (cu != on && !(LedgeFind.IsTerrain(cu) && LedgeFind.IsTerrain(on)))) narrowHold = true; was = y; } } // the top ends within 1 m the way he is going: another thing is underfoot there (a top tilted away runs down to the ground with no drop), or the ground drops over 0.3 m in 0.1 m
            bl = Mathf.Max(bl, Mathf.Abs(Mathf.DeltaAngle(Mix.transform.eulerAngles.y, toYaw)) / 240f); // ANIM-1o: a big turn takes its time (a cut on the wall climb down turned him 168 deg in 0.18 s: a hand went 25 cm a frame)
            if (StandBlock && !StandBlock.GetComponent<Collider>()) StandBlock.AddComponent<BoxCollider>(); // the block is solid from here: the top holds him, and from the ground he cannot walk into it (ANIM-1o: cut at the wall's foot, he walked inside)
            if (high) Tp(to + Vector3.up * 0.02f, toYaw); else { if (World) Tp(to + Vector3.up * 0.02f, toYaw); else { Player.Place(to, toYaw); tpSeen = Player.Teleports; } var was = Player.transform.position; ClearOfBlock(toYaw); to = Player.transform.position; pushed = Flat(to - was).magnitude > 0.01f; }
            Vector3 gl = to + rq * s.idleToeL, gr = to + rq * s.idleToeR; gl.y = TopY(gl) + s.idleToeL.y; gr.y = TopY(gr) + s.idleToeR.y; string feet = "";
            void Foot(bool isLeft, Vector3 now, Vector3 goal) { if (Flat(goal - now).magnitude < (pushed ? 0.03f : s.climbStepMin) && Mathf.Abs(goal.y - now.y) < 0.06f) { Mix.PinFoot(isLeft, goal, now); feet += (isLeft ? "left" : "right") + " foot pinned, "; } else { Mix.StepFoot(isLeft, goal, bl, s.climbStepLift, now); LiftedSteps++; feet += $"{(isLeft ? "left" : "right")} foot steps {Flat(goal - now).magnitude * 100f:0} cm, "; } }
            Foot(true, a, gl); Foot(false, b, gr);
            Mix.ExitClimb(at, fromRot, hp, to, toYaw, bl); ExitBlend = bl; ExitCount++; Say($"{c.name} -> rifle idle{why}, blended {bl:0.00} s, {feet}facing {Mathf.DeltaAngle(yaw, toYaw):+0;-0} deg from the way he climbed");
        }
    }
}
