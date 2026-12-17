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
        public int SnowLifts { get; private set; }
        public int InAir => airborne.Count;
        public HoldPiece TwinOf(WoodPiece p) => p != null && twin.TryGetValue(p, out var t) ? t : null;

        void MakeHold()
        {
            Hold = gameObject.AddComponent<HoldRig>(); Hold.Bench = false; Hold.InputOn = false; Hold.EditorSet(one); Hold.CrosshairOf = () => AimPoint; Hold.HostInput = true; // HANDS-1: the bench's wheel and right-mouse poke
        }

        // light, cold, not a log / round / trunk: may go in the arms with others
        // (the Lead's pick a2, 12-12: with a piece in the hand F always sets down at the ghost, on anything; Z on a light, unlit
        // piece the crosshair names adds it to the armful; with empty hands F takes and Z does nothing)
        public bool StackAimed => Live != null && Aimed != null && CanTake(Aimed, out _);
        // HANDS-1 ARMFUL (director 12-13): an armful piece costs by its kind (ArmfulSettings); 0 = alone in empty arms
        public bool ArmOk(WoodPiece p) => p != null && !p.AnyHot && ArmfulSettings.Live.CostOf(p) > 0;
        public int ArmLoad { get { int n = 0; foreach (var h in Hands) n += ArmfulSettings.Live.CostOf(h); return n; } }
        public bool ArmFits(WoodPiece p) => ArmLoad + ArmfulSettings.Live.CostOf(p) <= ArmfulSettings.Live.budget;
        public Vector3 FedAt { get; private set; }
        public int Fed { get; private set; }   // pieces laid on a fire by hold-Q (all trips)

        // HANDS-1 keys (director 12-13): F takes, and with a piece in the hand adds the aimed light piece to the armful (with nothing
        // to add it sets the hand's piece down, as on the bench); Q tap puts one piece down where the ghost shows; Q held lays the whole
        // armful on the fire the crosshair is on, else drops it; G throws the top piece; a dragged trunk: F or Q lets it go
        void HoldKeys(Keyboard kb)
        {
            if (kb.fKey.wasPressedThisFrame) FTap();
            if (kb.qKey.wasPressedThisFrame) { fDownAt = Time.time; fDropped = false; }
            if (kb.qKey.isPressed && fDownAt >= 0f && !fDropped && Time.time - fDownAt >= ArmfulSettings.Live.allHoldS && (Hands.Count > 0 || Dragged != null)) { fDropped = true; QAll(); }
            if (kb.qKey.wasReleasedThisFrame) { if (fDownAt >= 0f && !fDropped) QTap(); fDownAt = -1f; }
            if (kb.gKey.wasPressedThisFrame) ThrowTop();
            if (kb.tabKey.wasPressedThisFrame) SwapHands();
        }
        public bool QTap()
        {
            if (Hold == null || !Hold.Ready) return false;
            if (Dragged != null) return LetGoDragged();
            return SetDown();
        }
        // Q held: on a fire (the crosshair near its middle) the armful is laid on it to breathe; else it falls
        public int QAll()
        {
            if (Dragged != null) { LetGoDragged(); return 1; }
            var g = FireNearAim(); return g != null ? FeedAll(g) : DropAll();
        }
        WoodGroup FireNearAim()
        {
            WoodGroup best = null; float bd = ArmfulSettings.Live.feedReachM;
            foreach (var g in W.Groups) { if (g.Held || g.Kw <= 0f) continue; var d = AimPoint - g.At; d.y = 0f; if (d.magnitude <= bd) { bd = d.magnitude; best = g; } }
            return best;
        }
        // the armful laid on a fire as a crib: layers crossing at right angles (the first across the view), the pieces of a layer
        // side by side with feedGapM between them, thickest first (the base), so air gets in from every side; the rest rule settles
        // each one onto what is under it
        public int FeedAll(WoodGroup g)
        {
            int n = Hands.Count; if (n == 0) return 0;
            var list = new List<WoodPiece>(Hands); list.Sort((a, b) => b.Cm.CompareTo(a.Cm));
            foreach (var p in list) { var t = TwinOf(p); if (t != null) { if (p == Live) Hold.LetGo(); t.Thaw(); Pose(t, p); t.Freeze(); } }
            Hands.Clear(); Live = null;
            var look = one.Valley.Camera.Cam.transform.forward; look.y = 0f; look = look.sqrMagnitude > 1e-4f ? look.normalized : Vector3.forward;
            var across = Vector3.Cross(Vector3.up, look); float gap = ArmfulSettings.Live.feedGapM; int i = 0, layer = 0;
            while (i < list.Count)
            {
                var dir = layer % 2 == 0 ? across : look; var side = Vector3.Cross(Vector3.up, dir);
                int per = Mathf.Clamp(Mathf.CeilToInt(Mathf.Sqrt(list.Count - i)), 2, 4); per = Mathf.Min(per, list.Count - i);
                float w = 0f; for (int k = 0; k < per; k++) w += list[i + k].R * 2f + (k > 0 ? gap : 0f);
                float x = -w * 0.5f;
                for (int k = 0; k < per; k++)
                {
                    var p = list[i + k]; x += p.R; var at = g.At + side * x; x += p.R + gap;
                    PlaceAt(p, OnSurface(at), dir); var t = TwinOf(p); if (t != null) { t.Thaw(); Pose(t, p); t.Freeze(); }
                }
                i += per; layer++;
            }
            Fed += n; FedAt = g.At; Say($"laid the armful on the fire ({n}, {layer} layer{(layer == 1 ? "" : "s")})"); return n;
        }

        // F tap: a dragged trunk is let go; with a piece in the hand: the hand sets its piece down at the ghost; empty hands: take
        // what is under the crosshair
        public bool FTap()
        {
            if (Hold == null || !Hold.Ready) return false;
            if (Dragged != null) return LetGoDragged();
            if (Live == null) return Take();
            // HANDS-1: a piece aimed that could go on the armful goes there; one that cannot says why (it stays in the hands)
            if (Aimed != null && Aimed != Live && !Hands.Contains(Aimed) && !Aimed.Held)
            {
                if (StackAimed) return Take();
                if (!Aimed.AnyHot && !CanTake(Aimed, out var why)) { Say(why); return false; } // a cold piece that will not go on: full arms, or one carried alone (Q sets down; F on the fire still lays the piece in)
            }
            return SetDown();
        }
        // the old Z (gates): add the aimed light piece to the armful
        public bool ZTap()
        {
            if (Hold == null || !Hold.Ready || Dragged != null || Live == null || !StackAimed) return false;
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
                Say($"the hand could not take the {p.Name}"); return false;
            }
            p.Held = true; Hands.Add(p); Live = p; PlacedAt.Remove(p.Id);
            Say(hot ? $"took the burning {p.Name} out" : prev != null ? $"took the {p.Name} too ({Hands.Count} in the arms)" : $"took the {p.Name}");
            return true;
        }

        // F with the hand full: the top piece goes where the ghost shows (else it drops with the hand's swing); the next comes up
        public bool SetDown()
        {
            var p = Live; if (p == null) { Say("nothing in the hands"); return false; }
            var fg = FireNearAim(); bool onFire = fg != null; if (onFire) { Fed++; FedAt = fg.At; } Hold.LetGo(); Off(p); Debug.Log(Hold.LastSay); Say(onFire ? $"the {p.Name} on the fire" : $"set the {p.Name} down"); NextUp(); return true; // AUDIT 12-17: plain words on screen, the hold's numbers to the log
        }
        public bool TakeIntoHand(WoodPiece p) => p != null && !p.Held && TwinOf(p) != null && HoldTake(p, p.AnyHot); // LOOP-D: the bar's next piece comes up into the hand
        public bool PutAway(WoodPiece p) { if (p == null || p != Live) return false; Hold.LetGo(); Hands.Remove(p); Live = null; p.Held = false; airborne.Remove(p); return true; } // LOOP-D
        // G: the top piece thrown at the crosshair (the bench's throw: the speed the arms give its mass)
        public bool ThrowTop()
        {
            if (Hold == null || !Hold.Ready) return false;
            if (Dragged != null) { Say($"the {Dragged.Name} is too heavy to throw: F lets it go"); return false; }
            var p = Live; if (p == null) { Say("nothing in the hands"); return false; }
            Hold.Throw(); Off(p); Debug.Log(Hold.LastSay); Say($"threw the {p.Name}"); NextUp(); return true; // AUDIT 12-17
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
            var p = Dragged; Dragged = null; p.Carried = false; var mid = (p.A + p.B) * 0.5f; PlaceAt(p, mid, p.B - p.A);
            if (p.AnyHot) CaughtAfter[p.Id] = 0f; Say($"let the {p.Name} go"); return true;
        }
        // out of the hands and into the air (it stays Held, a torch, until it is down)
        void Off(WoodPiece p) { Hands.Remove(p); if (Live == p) Live = null; airborne[p] = SceneS; }
        // the armful's next piece comes up into the hand
        void NextUp()
        {
            if (Hands.Count == 0) return; var p = Hands[Hands.Count - 1]; var t = TwinOf(p); if (t == null) return;
            Pose(t, p); t.Col.enabled = true; t.Held = false;
            if (Hold.GrabAt(t, t.transform.position)) Live = p; else { Debug.Log($"WOODFIRE the hand could not take the {p.Name} up from the arms: it falls"); Hands.Remove(p); Hold.LetFall(t, Vector3.zero); airborne[p] = SceneS; NextUp(); }
        }

        // the hold rests a let-go piece on the firm ground (its colliders): loose snow over it then buried it (director 12-17: a
        // stick put down or thrown sank under the snow). Wood that small stays on the snow top: lifted onto it, its twin with it
        public int SnowCatches { get; private set; }
        bool InLooseSnow(WoodPiece p, HoldPiece t)
        {
            if (!(one.Valley.Ground is GE.Survival.Core.IFirmGround fg) || (t.Body && t.Body.linearVelocity.y > 0.2f)) return false;
            var m = (t.A + t.B) * 0.5f; return fg.LooseDepth(m.x, m.z) > 0.03f && m.y < one.Valley.Ground.SurfaceHeight(m.x, m.z);
        }
        void OnSnowTop(WoodPiece p, HoldPiece t)
        {
            var g = one.Valley.Ground; float r = VisR(p), need = 0f;
            for (int k = 0; k <= 4; k++) { var q = Vector3.Lerp(p.A, p.B, k / 4f); need = Mathf.Max(need, g.SurfaceHeight(q.x, q.z) + r - q.y); }
            if (need <= 0.005f) return;
            p.A += Vector3.up * need; p.B += Vector3.up * need; if (t != null) { t.Thaw(); Pose(t, p); t.Freeze(); } SnowLifts++;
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
            // NIGHT1-FIX-2 bug 2: the camera looks through wood (a stick set down behind you pulled it in for a frame) and the body keep-out
            var fc = one.Valley != null ? one.Valley.Camera : null; if (fc && fc.SeeThrough == null) fc.SeeThrough = c => c && (c == Hold.KeepOut || c.GetComponent<HoldPiece>() != null);
            // the grip slipped (the mover dropped it)
            if (Live != null && Hold.Mover.Piece != TwinOf(Live)) { var p = Live; Off(p); Say($"the grip slipped off the {p.Name}"); NextUp(); }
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
                // STICK-TOP 2 (Lead 12-17): the hold's colliders are the firm ground under the loose snow, so a piece falling into loose
                // snow (a thin fast stick most of all) rolls and slides on the firm ground beneath the top and never rests: loose snow
                // stops it where it goes in. Falling (not rising) with its middle under the snow top where there is loose snow: landed
                else if (SceneS - kv.Value > 0.1f && InLooseSnow(p, t)) { p.A = t.A; p.B = t.B; t.Freeze(); SnowCatches++; }
                else if (SceneS - kv.Value > AirMaxS) { var m = (t.A + t.B) * 0.5f; PlaceAt(p, m, t.B - t.A); t.Thaw(); Pose(t, p); t.Freeze(); ForcedRests++; Debug.Log($"WOODFIRE the {p.Name} did not come to rest in {AirMaxS:0} s: laid down level"); }
                else continue;
                OnSnowTop(p, t);
                GE.Survival.Core.Sfx.Play("log_drop_snow", (p.A + p.B) * 0.5f, Mathf.Clamp(0.3f + 0.1f * p.Kg, 0.3f, 0.8f)); // SFX-1: it lands (thrown, dropped, set down)
                p.Held = false; p.Layout(); PlacedAt[p.Id] = SceneS; if (p.AnyHot) CaughtAfter[p.Id] = 0f; else CaughtAfter.Remove(p.Id); landed.Add(p);
            }
            foreach (var p in landed) airborne.Remove(p);
        }
    }
}
