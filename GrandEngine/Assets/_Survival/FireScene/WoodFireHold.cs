using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.Hold;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.FireScene
{
    // FIRE2-HOLD (Coder 4): the hold bench's hands in Survival_Fire2. Every piece of wood has a twin on a hosted HoldRig: a capsule
    // with no look of its own. At rest the twin follows the wood (the fire model moves it: burning thins it, Settle drops it); in
    // the hand and in the air the wood follows the twin (the mover carries it, physics throws it, the rule pose lays it down).
    // Keys: F tap: take / set down (the ghost shows where); F on another light piece while the hand holds a light piece: into the
    // armful (each under ArmMaxKg, never burning, never a log, round or trunk); hold F: the whole armful falls; G throws the top
    // piece at the crosshair; Tab the other mover (A physics / B slide). A piece over handsMaxKg (a trunk) is dragged as before
    // (FIRE-WOOD-1 step 3, Coder 3's rules: Held false, the end in the fire burns on, walking into it pushes it in).
    public sealed partial class WoodFireRig
    {
        public HoldRig Hold { get; private set; }
        public WoodPiece Live { get; private set; }   // the top piece: in the mover's hand (F / G / the ghost act on it)
        public const float ArmMaxKg = 4f, DropAllS = 0.5f, AirMaxS = 8f;
        readonly Dictionary<WoodPiece, HoldPiece> twin = new Dictionary<WoodPiece, HoldPiece>();
        readonly Dictionary<WoodPiece, float> airborne = new Dictionary<WoodPiece, float>();
        readonly List<WoodPiece> twinGone = new List<WoodPiece>(), landed = new List<WoodPiece>();
        float fDownAt = -1f; bool fDropped;
        public int Rested { get; private set; }
        public int ForcedRests { get; private set; }
        public int InAir => airborne.Count;
        public HoldPiece TwinOf(WoodPiece p) => p != null && twin.TryGetValue(p, out var t) ? t : null;

        void MakeHold()
        {
            Hold = gameObject.AddComponent<HoldRig>(); Hold.Bench = false; Hold.InputOn = false; Hold.EditorSet(one); Hold.CrosshairOf = () => AimPoint;
        }

        // light, cold, not a log / round / trunk: may go in the arms with others
        // with a piece in the hand, F takes another whenever the label names a light, unlit piece (else F sets down at the ghost)
        // (the Lead's pick 2: the piece the label names; a log or a burning piece named: F sets down onto it, the ghost shows where)
        // (StackDirectOnly: only a direct hit takes into the armful, else a lay of light pieces could never be built: the cone would
        // always name the twig beside the spot)
        public bool StackDirectOnly = true;
        public bool StackAimed => Live != null && Aimed != null && (!StackDirectOnly || AimedDirect) && CanTake(Aimed, out _);
        public bool ArmOk(WoodPiece p) => p != null && !p.AnyHot && p.Kg + p.S[0].Water * p.S.Length < ArmMaxKg && p.Kind != "log" && p.Kind != "round" && p.Kind != "trunk";

        void HoldKeys(Keyboard kb)
        {
            if (kb.fKey.wasPressedThisFrame) { fDownAt = Time.time; fDropped = false; }
            if (kb.fKey.isPressed && fDownAt >= 0f && !fDropped && Time.time - fDownAt >= DropAllS && Hands.Count > 0) { fDropped = true; DropAll(); }
            if (kb.fKey.wasReleasedThisFrame) { if (fDownAt >= 0f && !fDropped) FTap(); fDownAt = -1f; }
            if (kb.gKey.wasPressedThisFrame) ThrowTop();
            if (kb.tabKey.wasPressedThisFrame) SwapHands();
        }

        // F tap: a dragged trunk is let go; with a piece in the hand: a light one under the crosshair goes on the armful, else the
        // hand sets its piece down; empty hands: take what is under the crosshair
        public bool FTap()
        {
            if (Hold == null || !Hold.Ready) return false;
            if (Dragged != null) return LetGoDragged();
            if (Live != null)
            {
                if (StackAimed) return Take();
                return SetDown();
            }
            return Take();
        }

        bool HoldTake(WoodPiece p, bool hot)
        {
            var t = TwinOf(p); if (t == null || Hold == null || !Hold.Ready) { Say("the hands are not ready"); return false; }
            var prev = Live; var prevGrip = prev != null ? Hold.Mover.GripPoint : default;
            if (prev != null) Hold.Stow(TwinOf(prev));
            // a burning piece by its cooler end (the flame at the far end: a torch); else where the crosshair's ray passes its axis
            Vector3 grip;
            if (hot)
            {
                int e = ColdEnd(p); bool byA = e >= 0 ? e == 0 : Hot(p.S[0]) <= Hot(p.S[p.S.Length - 1]);
                grip = byA ? Vector3.Lerp(p.A, p.B, 0.08f) : Vector3.Lerp(p.B, p.A, 0.08f);
            }
            else { var ray = one.Valley.Camera.Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)); HoldRig.ClosestRaySegment(ray, p.A, p.B, out _, out grip, out _); }
            t.Col.enabled = true; airborne.Remove(p);
            if (!Hold.GrabAt(t, grip))
            {
                if (prev != null) { var pt = TwinOf(prev); pt.Col.enabled = true; pt.Held = false; Hold.GrabAt(pt, prevGrip); }
                Say($"the hand could not take the {p.Kind}"); return false;
            }
            p.Held = true; Hands.Add(p); Live = p; PlacedAt.Remove(p.Id);
            Say(hot ? $"took the burning {p.Kind} out" : prev != null ? $"took the {p.Kind} too ({Hands.Count} in the arms)" : $"took the {p.Kind}");
            return true;
        }

        // F with the hand full: the top piece goes where the ghost shows (else it drops with the hand's swing); the next comes up
        public bool SetDown()
        {
            var p = Live; if (p == null) { Say("nothing in the hands"); return false; }
            Hold.LetGo(); Off(p); Say(Hold.LastSay); NextUp(); return true;
        }
        // G: the top piece thrown at the crosshair (the bench's throw: the speed the arms give its mass)
        public bool ThrowTop()
        {
            if (Hold == null || !Hold.Ready) return false;
            if (Dragged != null) { Say($"the {Dragged.Kind} is too heavy to throw: F lets it go"); return false; }
            var p = Live; if (p == null) { Say("nothing in the hands"); return false; }
            Hold.Throw(); Off(p); Say(Hold.LastSay); NextUp(); return true;
        }
        // hold F: the whole armful falls from the arms, each a physics piece, then laid to rest by the rule
        public int DropAll()
        {
            if (Dragged != null) { LetGoDragged(); return 1; }
            int n = Hands.Count; var v = one.Valley.Player.FlatVelocity;
            foreach (var p in Hands) { var t = TwinOf(p); if (t == null) continue; Pose(t, p); Hold.LetFall(t, v); airborne[p] = SceneS; }
            Hands.Clear(); Live = null; Say($"dropped the armful ({n})"); return n;
        }
        public void SwapHands()
        {
            if (Hold == null || !Hold.Ready) return;
            Hold.SwapMoverKeep(Live != null ? Hold.Mover.GripPoint : Vector3.zero); Say(Hold.Mover.Name);
        }
        bool LetGoDragged()
        {
            var p = Dragged; Dragged = null; var mid = (p.A + p.B) * 0.5f; PlaceAt(p, mid, p.B - p.A);
            if (p.AnyHot) CaughtAfter[p.Id] = 0f; Say($"let the {p.Kind} go"); return true;
        }
        // out of the hands and into the air (it stays Held, a torch, until it is down)
        void Off(WoodPiece p) { Hands.Remove(p); if (Live == p) Live = null; airborne[p] = SceneS; }
        // the armful's next piece comes up into the hand
        void NextUp()
        {
            if (Hands.Count == 0) return; var p = Hands[Hands.Count - 1]; var t = TwinOf(p); if (t == null) return;
            Pose(t, p); t.Col.enabled = true; t.Held = false;
            if (Hold.GrabAt(t, t.transform.position)) Live = p; else { Debug.Log($"WOODFIRE the hand could not take the {p.Kind} up from the arms: it falls"); Hands.Remove(p); Hold.LetFall(t, Vector3.zero); airborne[p] = SceneS; NextUp(); }
        }

        static void Pose(HoldPiece t, WoodPiece p)
        {
            var ax = p.B - p.A; var pos = (p.A + p.B) * 0.5f; var rot = Quaternion.FromToRotation(Vector3.up, ax.sqrMagnitude > 1e-8f ? ax : Vector3.right);
            if ((t.transform.position - pos).sqrMagnitude < 1e-6f && Quaternion.Angle(t.transform.rotation, rot) < 0.1f) return;
            t.transform.SetPositionAndRotation(pos, rot); if (t.Body) { t.Body.position = pos; t.Body.rotation = rot; }
        }

        // every frame (after the keys and the armful's pose): twins made and removed, poses copied the right way
        void SyncHold()
        {
            if (Hold == null || !Hold.Ready) return;
            foreach (var p in W.Pieces)
            {
                if (p.AllAsh || twin.ContainsKey(p)) continue;
                twin[p] = Hold.NewPiece(p.Kind, p.A, p.B, Mathf.Max(0.004f, VisR(p)), Mathf.Max(0.01f, p.Kg));
            }
            twinGone.Clear(); foreach (var kv in twin) if (kv.Key.AllAsh || !W.Pieces.Contains(kv.Key)) twinGone.Add(kv.Key);
            foreach (var p in twinGone)
            {
                bool wasLive = p == Live; Hold.Remove(twin[p]); twin.Remove(p); Hands.Remove(p); airborne.Remove(p);
                if (wasLive) { Live = null; NextUp(); }
            }
            // the grip slipped (the mover dropped it)
            if (Live != null && Hold.Mover.Piece != TwinOf(Live)) { var p = Live; Off(p); Say($"the grip slipped off the {p.Kind}"); NextUp(); }
            foreach (var kv in twin)
            {
                var p = kv.Key; var t = kv.Value;
                float r = Mathf.Max(0.004f, VisR(p)); if (Mathf.Abs(t.RadiusM - r) > 0.002f) t.ShrinkTo(r / Mathf.Max(1e-4f, t.StartRadiusM));
                if (p == Live || airborne.ContainsKey(p)) { p.A = t.A; p.B = t.B; p.Held = true; p.Layout(); continue; }
                if (Hands.Contains(p)) { Pose(t, p); continue; }   // the armful: posed in the arms, no collider
                // at rest (or dragged): the twin follows the wood; a dragged trunk goes through the other wood (no collider)
                t.Col.enabled = p != Dragged; Pose(t, p);
            }
            // in the air: down once the hold has laid it to rest (frozen, not gliding); stuck in the air too long: laid down level
            landed.Clear();
            foreach (var kv in airborne)
            {
                var p = kv.Key; var t = TwinOf(p); if (t == null) { landed.Add(p); continue; }
                if (t.Frozen && !Hold.IsGliding(t)) { p.A = t.A; p.B = t.B; Rested++; }
                else if (SceneS - kv.Value > AirMaxS) { var m = (t.A + t.B) * 0.5f; PlaceAt(p, m, t.B - t.A); t.Thaw(); Pose(t, p); t.Freeze(); ForcedRests++; Debug.Log($"WOODFIRE the {p.Kind} did not come to rest in {AirMaxS:0} s: laid down level"); }
                else continue;
                p.Held = false; p.Layout(); PlacedAt[p.Id] = SceneS; if (p.AnyHot) CaughtAfter[p.Id] = 0f; else CaughtAfter.Remove(p.Id); landed.Add(p);
            }
            foreach (var p in landed) airborne.Remove(p);
        }
    }
}
