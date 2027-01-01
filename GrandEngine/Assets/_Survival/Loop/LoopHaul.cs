using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Move;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop
{
    // LOOP-F (first loop, step F; Lead 12-17). Beside LoopRig, LoopInventory and LoopCraft on the fire rig object.
    //   BIG TREES: bigTrees of them bigFromM out past the dead forest (upwind), one size class up. Only the axe fells them, in
    //     bigFellStrikes (live; the axe's own count is mapped onto it, as the burnt trees' is). They do not shatter: the axe's own fall,
    //     one long stem. On the ground the axe cuts it into LOGS: the stem's cut ring is offered logLenM (CUT-1b's guide hook).
    //   LOG: a cold, unburnt piece logMinCm or thicker, logLenM-ish long. Never in the inventory (LoopInventory's one-hand rule keeps
    //     it out). The fire rig's own arms take it alone (one at a time), or drag it by an end when it is over the hands' weight line
    //     (WoodFireRig.handsMaxKg). With a log in the arms or dragged, or the sledge's rope in the hand: no run (haulNoRun).
    //   SLEDGE (made at the bench, LoopCraft): a grey object pulled by a rope. F on its front: take the rope / F again let go. F on it
    //     with a log in the arms or dragged: the log is laid on it (sledgeCap). F on its back with empty hands: one log off beside it.
    //     The pull is a load on the walker (Walker.SetLoad, the Move rules' own load curve and no-run line): its weight with the logs
    //     x (friction + loose snow under it + the uphill share). Let go on ground steeper than sledgeSlideDeg it slides back down.
    [DefaultExecutionOrder(9400)]
    public sealed partial class LoopHaul : MonoBehaviour, ICutGuide
    {
        public LoopSettings settings;
        public readonly List<WoodAxe.Standing> Big = new List<WoodAxe.Standing>();
        public int BigFelled;
        public Sledge TheSledge { get; private set; }
        public bool Roped => TheSledge != null && TheSledge.Roped;
        public bool NoRun { get; private set; }
        public float PullKg { get; private set; }
        public string Hint => craft ? craft.Hint : "";

        WoodFireRig rig; LoopRig loop; LoopCraft craft; LoopInventory inv; NightScene ns; OneRig one; WoodAxe axe;
        WoodAxe.Standing plantedFor; bool ownInput;
        readonly Dictionary<WoodAxe.Standing, int> hits = new Dictionary<WoodAxe.Standing, int>(), seen = new Dictionary<WoodAxe.Standing, int>();

        void OnEnable() { if (!WoodAxe.Guides.Contains(this)) WoodAxe.Guides.Add(this); LookWake(); }
        void OnDisable() { WoodAxe.Guides.Remove(this); SwitchOff(); DropsOff(); WatchOff(); LookOff(); }
        // the axe's cut ring on a big stem: a log length (thick enough at its thin end)
        public void Needed(Vector3 near, float radiusM, List<NeededPiece> into)
        {
            if (!settings || rig == null || rig.W == null) return;
            foreach (var p in rig.W.Pieces) if (!p.Held && p.Cm >= settings.logMinCm && p.Len > settings.logLenM + 0.3f && Vector3.Distance(Flat(p.Mid), Flat(near)) < radiusM + p.Len * 0.5f) { into.Add(new NeededPiece(settings.logLenM, settings.logMinCm)); return; }
        }

        void Update()
        {
            if (!rig) { rig = GetComponent<WoodFireRig>(); loop = GetComponent<LoopRig>(); craft = GetComponent<LoopCraft>(); inv = GetComponent<LoopInventory>(); ns = GetComponent<NightScene>(); axe = GetComponent<WoodAxe>(); one = FindAnyObjectByType<OneRig>(); }
            if (!settings || !rig || !rig.Ready || !ns || !axe || one == null || one.Valley == null || one.Valley.Player == null) return;
            if (LoopRig.NewForest(axe, ref plantedFor)) Plant();
            Adopt();
            rig.handsMaxKg = On ? Rules.handsKg : Mathf.Max(rig.handsMaxKg, settings.carryMaxKg);
            if (rig.Hold != null && rig.Hold.AcrossArms == null) rig.Hold.AcrossArms = t => { if (t == acT && Time.frameCount == acF) return acWas; acT = t; acF = Time.frameCount; acWas = false; foreach (var p in rig.W.Pieces) if (rig.TwinOf(p) == t) { acWas = IsLog(p); break; } return acWas; }; // logs across the arms
            Strikes();
            ByWeight(); // HAUL-WEIGHT-1: nothing while its switch is off
            Drops(); // SMALL-DROPS-LOOK-1: nothing at step 0
            Pull();
            Watch();
            Runless();
        }

        // ---------------- the big trees ----------------
        // the new world (Survival_Loop, 12-17): the camp (Coder 4's CampRig, Camp/) plants the big trees itself; then they are taken as
        // they are ("big tree" stands of the axe) and none planted here. A scene with no such host (LOOP-C's flat valley) plants its own.
        bool Hosted => hosted ??= GetComponent("CampRig") != null; bool? hosted;
        void Adopt()
        {
            if (!Hosted) return;
            foreach (var t in axe.Trees) if (t.Name == "big tree" && !t.Falling && !Big.Contains(t)) { Big.Add(t); Debug.Log($"LOOP-F big tree from the camp: {Vector3.Distance(Flat(t.At), Flat(ns.Camp)):0} m ({t.ButtCm:0} cm, {t.H:0.0} m)"); }
        }
        void Plant()
        {
            Big.Clear(); hits.Clear(); seen.Clear(); BigFelled = 0;
            if (TheSledge != null) { ForgetLoad(); Destroy(TheSledge.Root.gameObject); TheSledge = null; }
            if (Hosted) return;
            var up = ns.Upwind.sqrMagnitude > 0.01f ? ns.Upwind.normalized : Vector3.forward; var g = one.Valley.Ground;
            var rng = new System.Random(ns.Settings ? ns.Settings.seed * 17 + 11 : 17);
            float R() => (float)rng.NextDouble();
            // 12-17: only where he can walk to and back: on the ground (inside the edge walls, bigEdgeM in), the straight line from the fire
            // no steeper than bigWalkDeg anywhere; the angle searched out from upwind both ways, the distance shortened only if nothing fits
            float camp0 = g.SurfaceHeight(ns.Camp.x, ns.Camp.z);
            bool Inside(Vector3 p) => p.x >= g.Origin.x + settings.bigEdgeM && p.z >= g.Origin.y + settings.bigEdgeM && p.x <= g.Origin.x + g.SizeX - settings.bigEdgeM && p.z <= g.Origin.y + g.SizeZ - settings.bigEdgeM;
            bool Walkable(Vector3 to)
            {
                if (!Inside(to)) return false; var a0 = ns.Camp; float last = g.SurfaceHeight(a0.x, a0.z); float len = Flat(to - a0).magnitude; float tan = Mathf.Tan(settings.bigWalkDeg * Mathf.Deg2Rad);
                for (float m = 2f; m <= len; m += 2f) { var p = a0 + Flat(to - a0).normalized * m; if (!Inside(p)) return false; float y = g.SurfaceHeight(p.x, p.z); if (Mathf.Abs(y - last) > 2f * tan) return false; last = y; }
                return true;
            }
            Vector3 Spot(float dist, float jitter)
            {
                for (float shrink = 1f; shrink > 0.4f; shrink -= 0.1f)
                    for (int a = 0; a <= 36; a++)
                    {
                        float ang = (a % 2 == 0 ? 1f : -1f) * ((a + 1) / 2) * 10f + jitter;
                        var p = ns.Camp + (Quaternion.Euler(0f, ang, 0f) * up) * dist * shrink;
                        bool taken = false; foreach (var t in Big) if (Flat(t.At - p).magnitude < 8f) taken = true;
                        if (!taken && Walkable(p)) { if (shrink < 1f || a > 0) Debug.Log($"LOOP-F big tree: {ang:0} deg off upwind, {dist * shrink:0} m (asked {dist:0} m)"); return p; }
                    }
                Debug.LogWarning("LOOP-F big tree: no walkable spot found; planted upwind as asked"); return ns.Camp + up * dist;
            }
            for (int i = 0; i < settings.bigTrees; i++)
            {
                var at = Spot(Mathf.Lerp(settings.bigFromM.x, settings.bigFromM.y, settings.bigTrees > 1 ? i / (settings.bigTrees - 1f) : 0.5f), (i % 2 == 0 ? 1f : -1f) * (6f + 6f * R())); at.y = g.SurfaceHeight(at.x, at.z);
                var t = axe.PlantAt(at, Mathf.Lerp(settings.bigButtCm.x, settings.bigButtCm.y, R()), Mathf.Lerp(settings.bigTopCm.x, settings.bigTopCm.y, R()), Mathf.Lerp(settings.bigH.x, settings.bigH.y, R()), "big tree");
                Big.Add(t);
            }
            string s = ""; foreach (var t in Big) s += $"{Vector3.Distance(Flat(t.At), Flat(ns.Camp)):0} m ({t.ButtCm:0} cm, {t.H:0.0} m)  ";
            Debug.Log($"LOOP-F big trees: {s}");
        }
        public bool IsBig(WoodAxe.Standing t) => Big.Contains(t);
        public int StrikesOn(WoodAxe.Standing t) => hits.TryGetValue(t, out var h) ? h : 0;
        // TREE-HARM (tree.harm): the big tree has the one health of every tree, made of bigFellStrikes strokes; nothing is held back
        void Harmed(WoodAxe.Standing t, int n)
        {
            t.Full = n;
            if (t.Falling) { if (!seen.TryGetValue(t, out var s0) || s0 >= 0) { hits[t] = n; seen[t] = -1; BigFelled++; craft?.Note("timber: the big tree is down. Cut it into logs with the axe", 6f); } return; }
            int h = Mathf.Min(n - 1, Mathf.RoundToInt(t.Gone * n)); seen[t] = t.Swings;
            if (h != StrikesOn(t)) { hits[t] = h; if (!LoopRig.Bar) craft?.Note($"the big tree: {h} / {n}", 2f); }
        }
        // the axe's count onto bigFellStrikes (WoodAxe recounts Need from the thickness every frame; Swings is held back instead)
        void Strikes()
        {
            int n = Mathf.Max(2, settings.bigFellStrikes);
            foreach (var t in Big)
            {
                if (TreeHarm.On) { Harmed(t, n); continue; }
                if (!seen.TryGetValue(t, out var was)) was = 0;
                // the swing that fells it (the axe's own, the same frame) is counted too: it was the bigFellStrikes-th
                if (t.Falling) { if (was >= 0) { hits[t] = (hits.TryGetValue(t, out var k0) ? k0 : 0) + 1; seen[t] = -1; BigFelled++; craft?.Note("timber: the big tree is down. Cut it into logs with the axe", 6f); } continue; }
                if (t.Swings > was)
                {
                    int h = (hits.TryGetValue(t, out var k) ? k : 0) + (t.Swings - was); hits[t] = h;
                    if (h >= n) { t.Swings = t.Need - 1; axe.GateTree = t; axe.Hit(t.At + Vector3.up); axe.GateTree = null; }
                    else { t.Swings = Mathf.Min(t.Need - 1, Mathf.FloorToInt((float)h * (t.Need - 1) / (n - 1))); craft?.Note($"the big tree: {h} / {n}", 2f); }
                }
                seen[t] = t.Falling ? -1 : t.Swings;
            }
        }

        // ---------------- logs ----------------
        GE.Survival.Hold.HoldPiece acT; bool acWas; int acF = -1;
        public bool IsLog(WoodPiece p) => p != null && !p.Stone && p.Kind != "plank" && !p.AnyHot && !p.AllAsh && p.Cm >= settings.logMinCm && p.Len >= settings.logLenM * 0.6f && p.Len <= settings.logLenM * 1.6f && !(loop && loop.BurntIds.Contains(p.Id));
        public WoodPiece LogInHands => rig.Dragged != null && IsLog(rig.Dragged) ? rig.Dragged : rig.Live != null && IsLog(rig.Live) ? rig.Live : FirstLog();
        WoodPiece FirstLog() { foreach (var p in rig.Hands) if (IsLog(p)) return p; return null; }

        // no run with a log in the arms, dragged, or the rope in the hand: the walker's own input is set aside for the loop's (the same
        // keys, Shift not read); the gate's autopilot (MoveRig.Drive) is left alone
        void Runless()
        {
            NoRun = settings.haulNoRun && (LogInHands != null || Roped);
            var sv = one.FixedValley; var input = sv ? sv.Input : null; if (!input) return;
            bool driven = one.Move && one.Move.Current != null && !one.Move.Current.Done;
            if (NoRun && !driven)
            {
                if (input.enabled) { bool locked = Cursor.lockState == CursorLockMode.Locked; input.enabled = false; ownInput = true; if (locked) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; } }
                if (ownInput) Keys(sv);
            }
            else if (ownInput) { ownInput = false; if (!driven) { bool locked = Cursor.lockState == CursorLockMode.Locked; input.enabled = true; if (locked) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; } } }
            if (NoRun) one.Valley.Player.Sprint = false;
        }
        void Keys(GE.Survival.Core.SurvivalValley sv)
        {
            var kb = Keyboard.current; var mouse = Mouse.current; Vector2 m = Vector2.zero;
            if (kb != null)
            {
                if (kb.wKey.isPressed) m.y += 1f; if (kb.sKey.isPressed) m.y -= 1f; if (kb.dKey.isPressed) m.x += 1f; if (kb.aKey.isPressed) m.x -= 1f;
                if (kb.escapeKey.wasPressedThisFrame) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
            }
            if (mouse != null)
            {
                if (mouse.leftButton.wasPressedThisFrame && !GE.Survival.Core.CursorGate.Locked && !(inv && inv.PackShown) && !GE.Survival.Core.CursorGate.ScreenHeld) { GE.Survival.Core.CursorGate.Captures++; Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
                if (sv.Camera && GE.Survival.Core.CursorGate.Locked) sv.Camera.Look(mouse.delta.ReadValue());
            }
            var w = sv.Player; w.Move = m.normalized; w.Sprint = false; if (sv.Camera) w.Yaw = sv.Camera.Yaw;
        }

        // ---------------- the sledge ----------------
        public sealed class Sledge { public Transform Root, Front; public Vector3 At; public float Yaw; public bool Roped; public float SlideV; public LineRenderer Rope; public readonly List<WoodPiece> Load = new List<WoodPiece>(); public readonly List<Transform> Shown = new List<Transform>(); public float TravelM; }
        Material grey, dark;
        public Sledge MakeSledge(Vector3 at, float yawDeg)
        {
            if (TheSledge != null) return TheSledge;
            if (!grey)
            {
                grey = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "sledge (grey)" }; grey.SetColor("_BaseColor", new Color(0.4f, 0.38f, 0.36f)); grey.SetFloat("_Smoothness", 0.1f);
                dark = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "sledge load (grey)" }; dark.SetColor("_BaseColor", new Color(0.26f, 0.24f, 0.22f)); dark.SetFloat("_Smoothness", 0.1f);
            }
            var s = new Sledge { Root = new GameObject("Sledge (LOOP-F)").transform, At = at, Yaw = yawDeg };
            Part(s.Root, PrimitiveType.Cube, new Vector3(0f, 0.2f, 0f), new Vector3(0.7f, 0.08f, 1.9f), grey);
            Part(s.Root, PrimitiveType.Cube, new Vector3(-0.3f, 0.08f, 0f), new Vector3(0.07f, 0.12f, 2.0f), grey);
            Part(s.Root, PrimitiveType.Cube, new Vector3(0.3f, 0.08f, 0f), new Vector3(0.07f, 0.12f, 2.0f), grey);
            Part(s.Root, PrimitiveType.Cube, new Vector3(0f, 0.22f, 1.0f), new Vector3(0.7f, 0.18f, 0.06f), grey);
            s.Front = new GameObject("rope end").transform; s.Front.SetParent(s.Root, false); s.Front.localPosition = new Vector3(0f, 0.25f, 1.05f);
            s.Rope = s.Root.gameObject.AddComponent<LineRenderer>(); s.Rope.positionCount = 2; s.Rope.widthMultiplier = 0.02f; s.Rope.sharedMaterial = dark; s.Rope.enabled = false;
            TheSledge = s; Pose(s); return s;
        }
        static GameObject Part(Transform parent, PrimitiveType t, Vector3 local, Vector3 scale, Material m)
        {
            var g = GameObject.CreatePrimitive(t); var c = g.GetComponent<Collider>(); if (c) Destroy(c);
            g.transform.SetParent(parent, false); g.transform.localPosition = local; g.transform.localScale = scale; g.GetComponent<MeshRenderer>().sharedMaterial = m; return g;
        }
        void Pose(Sledge s)
        {
            var g = one.Valley.Ground; var fwd = Quaternion.Euler(0f, s.Yaw, 0f) * Vector3.forward;
            float yf = g.SurfaceHeight(s.At.x + fwd.x * 0.9f, s.At.z + fwd.z * 0.9f), yb = g.SurfaceHeight(s.At.x - fwd.x * 0.9f, s.At.z - fwd.z * 0.9f);
            s.At.y = (yf + yb) * 0.5f; float pitch = -Mathf.Atan2(yf - yb, 1.8f) * Mathf.Rad2Deg;
            s.Root.SetPositionAndRotation(s.At, Quaternion.Euler(pitch, s.Yaw, 0f));
        }
        public float LoadKg { get { if (On) return loadKg; float k = 0f; if (TheSledge != null) foreach (var p in TheSledge.Load) k += p.Kg + p.S[0].Water * p.S.Length; return k; } }
        public float SlopeDegAlong(Vector3 at, Vector3 dir) { var g = one.Valley.Ground; dir.y = 0f; dir.Normalize(); return Mathf.Atan2(g.SurfaceHeight(at.x + dir.x * 0.75f, at.z + dir.z * 0.75f) - g.SurfaceHeight(at.x - dir.x * 0.75f, at.z - dir.z * 0.75f), 1.5f) * Mathf.Rad2Deg; }
        public float LooseUnder(Vector3 at) { var b = one.Valley.Player.GetComponent<MoveBody>(); return b && b.Pack != null ? Mathf.Max(0f, b.Pack.LooseDepth(at.x, at.z)) : 0f; }

        void Pull()
        {
            var s = TheSledge; var player = one.Valley.Player;
            if (s == null) { if (PullKg != 0f) { PullKg = 0f; player.SetLoad(this, 0f); } return; }
            float dt = Time.deltaTime; var me = player.transform.position;
            if (s.Roped)
            {
                var hand = me + Vector3.up * 0.9f; var to = Flat(me - s.At); float d = to.magnitude;
                if (d > settings.ropeM + 1f) { var dir = to / d; var old = s.At; s.At = me - dir * (settings.ropeM + 1f); s.Yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg; s.TravelM += Flat(s.At - old).magnitude; }
                Pose(s); s.Rope.enabled = true; s.Rope.SetPosition(0, s.Front.position); s.Rope.SetPosition(1, hand);
                // the pull, on the walker as a load: weight x (friction + loose snow under it + the uphill share)
                float kg = settings.sledgeKg + LoadKg, loose = LooseUnder(s.At), up = Mathf.Max(0f, Mathf.Sin(SlopeDegAlong(s.At, to) * Mathf.Deg2Rad));
                PullKg = On ? HaulRules.Pulled(kg, Rules.sledgeShare, Rules.sledgeLoose, loose, SlopeDegAlong(s.At, to)) : kg * (settings.sledgeMu + settings.sledgeMuPerM * loose + up);
                player.SetLoad(this, PullKg);
                if (d > settings.ropeM + 6f) { s.Roped = false; craft?.Note("the rope slipped out of the hand"); }
            }
            else
            {
                s.Rope.enabled = false; if (PullKg != 0f) { PullKg = 0f; player.SetLoad(this, 0f); }
                // let go on a steep slope: it slides back down (cheap: along the fall line, friction against the slope)
                var g = one.Valley.Ground; const float e = 0.6f;
                var n = new Vector3(g.SurfaceHeight(s.At.x - e, s.At.z) - g.SurfaceHeight(s.At.x + e, s.At.z), 2f * e, g.SurfaceHeight(s.At.x, s.At.z - e) - g.SurfaceHeight(s.At.x, s.At.z + e)).normalized;
                float fall = Mathf.Acos(Mathf.Clamp01(n.y)) * Mathf.Rad2Deg; var down = new Vector3(n.x, 0f, n.z);
                if (fall >= settings.sledgeSlideDeg && down.sqrMagnitude > 1e-6f)
                {
                    float a = 9.81f * (Mathf.Sin(fall * Mathf.Deg2Rad) - settings.sledgeMu * Mathf.Cos(fall * Mathf.Deg2Rad));
                    s.SlideV = Mathf.Clamp(s.SlideV + a * dt, 0f, 4f);
                }
                else s.SlideV = Mathf.MoveTowards(s.SlideV, 0f, 3f * dt);
                if (s.SlideV > 0f) { s.At += down.normalized * s.SlideV * dt; Pose(s); }
            }
        }

        // F on the sledge: the rope (front), a log laid on (log in the arms), one log off (back); F while roped lets go
        public bool SledgeAimed(out bool front)
        {
            front = false; var s = TheSledge; if (s == null) return false;
            var cam = one.Valley.Camera ? one.Valley.Camera.Cam : Camera.main; if (!cam) return false;
            var me = one.Valley.Player.transform.position; if (Vector3.Distance(Flat(me), Flat(s.At)) > settings.sledgeReachM) return false;
            var mid = s.At + Vector3.up * 0.25f; if (Vector3.Angle(cam.transform.forward, mid - cam.transform.position) > 30f) return false;
            front = Vector3.Distance(Flat(me), Flat(s.Front.position)) < Vector3.Distance(Flat(me), Flat(s.At - (s.Front.position - s.At)));
            return true;
        }
        // CORE-F-1c (Lead 12-27): the crosshair itself on the sledge or its load, and F would do something there (rope, let go, a log on or off)
        public bool SledgeOnCross(Ray ray, float pad)
        {
            var s = TheSledge; if (On) return s != null && s.Root && LoadBox(pad).IntersectRay(new Ray(s.Root.InverseTransformPoint(ray.origin), s.Root.InverseTransformDirection(ray.direction)));
            if (s == null || !s.Root || rig.Dragged != null) return false; bool aimed = SledgeAimed(out bool front);
            bool does = s.Roped || aimed && (LogInHands != null ? s.Load.Count < settings.sledgeCap : rig.Hands.Count == 0); if (!does) return false;
            var box = new Bounds(new Vector3(0f, 0.17f, 0f), new Vector3(0.7f, 0.34f, 2.06f)); foreach (var t in s.Shown) if (t) box.Encapsulate(s.Root.InverseTransformPoint(t.position));
            box.Expand(pad * 2f); return box.IntersectRay(new Ray(s.Root.InverseTransformPoint(ray.origin), s.Root.InverseTransformDirection(ray.direction)));
        }
        /// <summary>A tap of F would be answered by the sledge (TapF would say true). It only asks. For WillAct</summary>
        public bool AnswersF => TheSledge != null && (TheSledge.Roped || (On ? TakesFromSledge(out _) : SledgeAimed(out _)));
        public bool TapF()
        {
            if (On) return TakeKey();
            var s = TheSledge; if (s == null) return false;
            bool aimed = SledgeAimed(out bool front); var log = LogInHands;
            if (aimed && log != null) { LayOn(log); return true; }
            if (s.Roped) { s.Roped = false; craft?.Note("let the rope go"); return true; }
            if (!aimed) return false;
            if (!front && s.Load.Count > 0 && rig.Hands.Count == 0 && rig.Dragged == null) { TakeOff(); return true; }
            if (rig.Hands.Count > 0 || rig.Dragged != null) { craft?.Note("the rope needs an empty hand"); return true; }
            s.Roped = true; craft?.Note($"the rope: pull it ({s.Load.Count} logs on); F lets go", 5f); return true;
        }
        public bool LayOn(WoodPiece p)
        {
            if (On) return LoadPiece(p, out _);
            var s = TheSledge; if (s == null || p == null) return false;
            if (s.Load.Count >= settings.sledgeCap) { craft?.Note($"the sledge is full ({settings.sledgeCap} logs)"); return false; }
            if (p == rig.Dragged) rig.FTap(); // the fire rig's own let-go of a dragged piece
            else if (p == rig.Live) rig.PutAway(p); else { rig.Hands.Remove(p); p.Held = false; }
            rig.W.Pieces.Remove(p); p.Carried = false; s.Load.Add(p);
            int i = s.Load.Count - 1; float wk = GE.Survival.Core.SizeLook.Wood, r = Mathf.Clamp(p.Cm * 0.005f * wk, 0.08f, 0.22f * wk); // SIZE-C: the load drawn as thick as the wood
            var c = Part(s.Root, PrimitiveType.Cylinder, new Vector3((i % 2 == 0 ? -0.17f : 0.17f), 0.24f + r + (i / 2) * r * 1.8f, -0.1f), new Vector3(r * 2f, Mathf.Min(0.9f, p.Len * 0.5f), r * 2f), dark);
            c.transform.localRotation = Quaternion.Euler(90f, 0f, 0f); s.Shown.Add(c.transform);
            craft?.Note($"a log on the sledge ({s.Load.Count} / {settings.sledgeCap})"); return true;
        }
        public WoodPiece TakeOff()
        {
            if (On) return Unload(0);
            var s = TheSledge; if (s == null || s.Load.Count == 0) return null;
            int i = s.Load.Count - 1; var p = s.Load[i]; s.Load.RemoveAt(i); Destroy(s.Shown[i].gameObject); s.Shown.RemoveAt(i);
            var side = Quaternion.Euler(0f, s.Yaw, 0f) * Vector3.right; var at = s.At + side * (0.9f + 0.35f * (i % 2)) + Quaternion.Euler(0f, s.Yaw, 0f) * Vector3.forward * (0.4f * (i / 2) - 0.4f);
            at.y = one.Valley.Ground.SurfaceHeight(at.x, at.z);
            rig.W.Pieces.Add(p); rig.PlaceAt(p, at, Quaternion.Euler(0f, s.Yaw, 0f) * Vector3.forward);
            craft?.Note($"a log off the sledge ({s.Load.Count} left)"); return p;
        }
        public void ClearSledge() { ForgetLoad(); if (TheSledge != null && TheSledge.Root) Destroy(TheSledge.Root.gameObject); TheSledge = null; if (one != null && one.Valley != null) one.Valley.Player.SetLoad(this, 0f); PullKg = 0f; }

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
