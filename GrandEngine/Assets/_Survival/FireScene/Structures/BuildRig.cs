using System.Collections.Generic;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.FireScene.Build
{
    // LEAN-TO 1 (the director 12-13). L with empty hands: the lean-to's ghost on the ground ahead, its opening toward the body; F puts it
    // there (L again: away). Holding a piece, aim at an open slot: F puts it in (trimmed, the off-cut drops) or the slot flashes red
    // (too short, too thin, hot, or not its turn). Open slots show the length they want as a shape; the one the crosshair is on glows.
    // No text anywhere. Pieces in it are held by rule; a burnt one leaves its slot, and what it held up comes down (the collapse rule).
    // Runs before the hands (WoodFireRig) so its F is the build's when it is used for the build.
    [DefaultExecutionOrder(-50)]
    public sealed class BuildRig : MonoBehaviour
    {
        [Tooltip("The ghost goes this far ahead at most, m")] public float placeReachM = 5f;
        [Tooltip("... and this far at least, m")] public float placeMinM = 2.2f;
        [Tooltip("F reaches a slot this far from the body, m")] public float slotReachM = 2.8f;
        [Tooltip("F takes the slot whose line passes within this angle of the crosshair, deg")] public float slotConeDeg = 14f;
        [Tooltip("Open slots are drawn at least this thick, m (the cover's 2 cm lines are hard to see and aim at)")] public float minRodM = 0.03f;
        [Tooltip("A refused slot flashes red this long, s")] public float refuseFlashS = 0.5f;

        public IBuildHands Hands;
        public readonly List<LeanTo> Built = new List<LeanTo>();
        public LeanTo Preview { get; private set; }
        public (LeanTo lt, Slot s) Target { get; private set; }
        public LeanTo.Why LastWhy { get; private set; } = LeanTo.Why.Fits;
        public int Fills, Refusals, Collapsed, BurntOut;
        public static readonly List<BuildRig> All = new List<BuildRig>();
        OneRig one; int world = -1;
        Transform root; Mesh cyl; Material ghostMat; MaterialPropertyBlock mpb;
        readonly List<Renderer> pool = new List<Renderer>(); int used;
        static readonly int TintId = Shader.PropertyToID("_Tint");

        // Fire2 (any scene with the wood fire): the build comes with it, no scene edit
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Attach()
        {
            var r = Object.FindAnyObjectByType<WoodFireRig>(); if (!r || r.GetComponent<BuildRig>()) return;
            r.gameObject.AddComponent<BuildRig>();
        }
        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);
        void Start()
        {
            one = Object.FindAnyObjectByType<OneRig>();
            root = new GameObject("Build ghosts").transform; root.SetParent(transform, false);
            var c = GameObject.CreatePrimitive(PrimitiveType.Cylinder); cyl = Instantiate(c.GetComponent<MeshFilter>().sharedMesh); Destroy(c);
            var col = new Color[cyl.vertexCount]; for (int k = 0; k < col.Length; k++) col[k] = Color.white; cyl.colors = col;
            var sh = Shader.Find("GE/Survival/Ghost"); ghostMat = new Material(sh ? sh : Shader.Find("Universal Render Pipeline/Unlit")); mpb = new MaterialPropertyBlock();
        }
        void OnDestroy() { if (ghostMat) Destroy(ghostMat); if (cyl) Destroy(cyl); }
        bool Ok => one && one.Ready && Hands != null && Hands.Ready;

        void Update()
        {
            if (Hands == null) { var r = GetComponent<WoodFireRig>(); if (r && one) Hands = new WoodFireHands(r, one.Valley.Player.transform); }
            if (!Ok) return;
            if (Hands.World != world) { world = Hands.World; Built.Clear(); Preview = null; }
            WatchBurnt(); Walls();
            var kb = Keyboard.current;
            bool on = (GetComponent<WoodFireRig>()?.InputOn ?? true);
            if (Preview != null) MovePreview();
            if (on && kb != null)
            {
                if (kb.lKey.wasPressedThisFrame) { if (Preview != null) Preview = null; else if (Hands.HandsEmpty) { Preview = new LeanTo(Vector3.zero, 0f, Ground); MovePreview(); } }
                Target = Preview == null ? FindTarget() : default;
                if (kb.fKey.wasPressedThisFrame)
                {
                    if (Preview != null) { PlacePreview(); Hands.SkipKeysThisFrame(); }
                    else if (Target.s != null && Hands.Offered(out _)) { TryFill(Target.lt, Target.s); Hands.SkipKeysThisFrame(); }
                }
            }
            else Target = default;
            Show();
        }
        // LEAN-TO 1: from the fourth pole the back wall stops the drifting snow and the wind behind it (SnowField.SetWall, as the
        // test wall does; the snow's shelter reads it). The snow side has no way to take a wall away yet: a wall stays when its
        // lean-to falls (WallsLeft counts those)
        public int WallsSet, WallsLeft;
        void Walls()
        {
            var field = one && one.Snow ? one.Snow.Field : null; if (field == null) return;
            foreach (var lt in Built)
            {
                if (lt.WallOn && !lt.WallPlaced)
                {
                    var c = lt.WallCentre; c.y = Ground(c.x, c.z);
                    field.SetWall(c, lt.YawDeg, LeanTo.WallLen, LeanTo.WallThick, c.y + LeanTo.WallTop); lt.WallPlaced = true; WallsSet++;
                }
                else if (!lt.WallOn && lt.WallPlaced && !wallLeft.Contains(lt)) { wallLeft.Add(lt); WallsLeft++; }
            }
        }
        readonly List<LeanTo> wallLeft = new List<LeanTo>();
        void LateUpdate() { if (Hands is WoodFireHands h) h.EndFrame(); }

        float Ground(float x, float z) => one.Valley.Ground.SurfaceHeight(x, z);
        Ray Aim() { var c = one.Valley.Camera; var r = c.AimRay; return r.direction.sqrMagnitude > 0.5f ? r : new Ray(c.Cam.transform.position, c.Cam.transform.forward); }
        Vector3 Body => one.Valley.Player.transform.position;

        // ---- placing ----
        void MovePreview()
        {
            var r = Aim(); var at = r.origin + r.direction * 14f;
            for (float t = 0.3f; t < 14f; t += 0.05f) { var q = r.origin + r.direction * t; if (Ground(q.x, q.z) >= q.y) { at = q; break; } }
            var me = Body; var d = at - me; d.y = 0f; float m = Mathf.Clamp(d.magnitude, placeMinM, placeReachM);
            var fwd = d.sqrMagnitude > 1e-4f ? d.normalized : Flat(one.Valley.Player.transform.forward);
            PlaceGhost(me + fwd * m, Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg);
        }
        // the gate and the keys: the preview here, its back facing yawDeg
        public void PlaceGhost(Vector3 at, float yawDeg) { at.y = Ground(at.x, at.z); if (Preview == null) Preview = new LeanTo(at, yawDeg, Ground); else Preview.Layout(at, yawDeg, Ground); }
        public LeanTo PlacePreview() { var lt = Preview; if (lt == null) return null; Built.Add(lt); Preview = null; return lt; }

        // ---- filling ----
        (LeanTo, Slot) FindTarget()
        {
            // the Lead 12-13: forgiving, the nearest slot the held piece fits glows first (a fitting slot counts at half its angle,
            // one allowed but not fitting at 0.8)
            if (!Hands.Offered(out var w)) return default;
            var r = Aim(); var me = Body; LeanTo bl = null; Slot bs = null; float best = slotConeDeg;
            foreach (var lt in Built) foreach (var s in lt.Slots)
            {
                if (!s.Open) continue;
                var c = Closest(r, s.A, s.B); if (Flat(c - me).magnitude > slotReachM) continue;
                float deg = Vector3.Angle(r.direction, c - r.origin);
                deg *= lt.Check(s, w) == LeanTo.Why.Fits ? 0.5f : lt.Allowed(s) ? 0.8f : 1f;
                if (deg < best) { best = deg; bl = lt; bs = s; }
            }
            return (bl, bs);
        }
        // F on a slot: in (trimmed), or refused (the slot flashes red; the piece stays in the hands, still firewood)
        public bool TryFill(LeanTo lt, Slot s)
        {
            if (!Hands.Offered(out var w)) return false;
            LastWhy = lt.Check(s, w);
            if (LastWhy != LeanTo.Why.Fits) { s.RefusedAt = Time.time; Refusals++; return false; }
            s.Piece = Hands.Fill(s.A, s.B, s.LenM); Fills++; return true;
        }

        // ---- burnt out, the collapse ----
        void WatchBurnt()
        {
            foreach (var lt in Built)
            {
                bool lost = false;
                // burnt through: it leaves its slot and what is left of it is laid down (still burning); burnt away: the slot just opens
                foreach (var s in lt.Slots) if (!s.Open && !Hands.Alive(s.Piece)) { int id = s.Piece; s.Piece = -1; Loose(lt, s, id); BurntOut++; lost = true; }
                if (lost) Collapse(lt);
            }
        }
        public void Collapse(LeanTo lt)
        {
            // all that comes down is found first, then laid top first (the cover, the poles, the ridge): nothing is laid on a
            // piece that is still to come down (it would drop when that one goes)
            var down = new List<(Slot s, int id)>();
            for (int k = 0; k < 4; k++)
            {
                var o = lt.Unsupported(); if (o.Count == 0) break;
                foreach (var s in o) { down.Add((s, s.Piece)); s.Piece = -1; }
            }
            foreach (var role in new[] { SlotRole.Cover, SlotRole.Pole, SlotRole.Ridge, SlotRole.Post })
                foreach (var (s, id) in down) if (s.Role == role) { Loose(lt, s, id); Collapsed++; }
        }
        // a structure's piece taken out by other means (the gate's burn, a tool): its slot empties, the rest follows the rule
        public void Remove(LeanTo lt, Slot s) { if (s.Open) return; int id = s.Piece; s.Piece = -1; Loose(lt, s, id); Collapse(lt); }
        // LEAN-TO 1 collapse (the Lead: "at rest, no launch"): a piece that loses its hold is laid on the ground where it would
        // fall, not left in the air: posts along the depth falling forward, poles along the depth falling back (where they
        // leaned, clear of the rest); the ridge and the cover across, in front of the posts, one behind another (what lands on
        // another rests on it)
        int dropped;
        void Loose(LeanTo lt, Slot s, int id)
        {
            var mid = (s.A + s.B) * 0.5f; float x = Vector3.Dot(mid - lt.Origin, lt.Across);
            Vector3 at, dir;
            if (s.Role == SlotRole.Post) { dir = -lt.Back; at = lt.Origin + lt.Across * x - lt.Back * (s.LenM * 0.5f + 0.15f); }
            else if (s.Role == SlotRole.Pole) { dir = lt.Back; at = lt.Origin + lt.Across * x + lt.Back * (0.12f + s.LenM * 0.5f); }
            else { dir = lt.Across; at = lt.Origin + lt.Across * x - lt.Back * (0.45f + 0.12f * (dropped++ % 6)); }
            Hands.Loosen(id, at, dir);
        }

        // the cut guide (Coder 3's ICutGuide on survival/cut-1 wraps this once it merges): open slots near a point
        public void Needed(Vector3 near, float radiusM, List<(float lenM, float minCm)> into) { foreach (var lt in Built) lt.Needed(near, radiusM, into); }

        // ---- the ghost: open slots as see-through rods of the length and thickness they want ----
        static readonly Color Idle = new Color(0.75f, 0.85f, 1f, 0.22f), Later = new Color(0.75f, 0.85f, 1f, 0.07f), Glow = new Color(1f, 0.95f, 0.7f, 0.55f), Red = new Color(1f, 0.15f, 0.1f, 0.6f);
        void Show()
        {
            used = 0;
            if (Preview != null) foreach (var s in Preview.Slots) Rod(s, Preview.Allowed(s) ? Idle : Later);
            foreach (var lt in Built) foreach (var s in lt.Slots)
            {
                if (!s.Open) continue;
                var c = Time.time - s.RefusedAt < refuseFlashS ? Red : Target.s == s ? Glow : lt.Allowed(s) ? Idle : Later;
                Rod(s, c);
            }
            for (int k = used; k < pool.Count; k++) if (pool[k].enabled) pool[k].enabled = false;
        }
        public int RodsShown => used;
        void Rod(Slot s, Color c)
        {
            if (used == pool.Count)
            {
                var go = new GameObject("slot"); go.transform.SetParent(root, false);
                go.AddComponent<MeshFilter>().sharedMesh = cyl; var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = ghostMat;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false; pool.Add(mr);
            }
            var r = pool[used++]; r.enabled = true; var t = r.transform; var ax = s.B - s.A; float d = Mathf.Max(minRodM, s.MinCm / 100f);
            t.SetPositionAndRotation((s.A + s.B) * 0.5f, Quaternion.FromToRotation(Vector3.up, ax)); t.localScale = new Vector3(d, ax.magnitude * 0.5f, d);
            mpb.SetColor(TintId, c); r.SetPropertyBlock(mpb);
        }

        static Vector3 Flat(Vector3 v) { v.y = 0f; return v.sqrMagnitude > 1e-8f ? v : Vector3.forward; }
        // the point on a..b nearest the ray
        static Vector3 Closest(Ray r, Vector3 a, Vector3 b)
        {
            var u = r.direction; var v = b - a; var w0 = r.origin - a; float A = Vector3.Dot(u, u), B = Vector3.Dot(u, v), C = Vector3.Dot(v, v), D = Vector3.Dot(u, w0), E = Vector3.Dot(v, w0);
            float den = A * C - B * B; float t = den > 1e-8f ? Mathf.Clamp01((A * E - B * D) / den) : 0f; return a + v * t;
        }
    }
}
