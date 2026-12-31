using System;
using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Dig
{
    public enum DigTool { Dig, Raise, Level, Wall, Floor, Roof }

    // The hook for sound: every moment that should make a noise calls Sound(); nothing plays yet.
    public enum DigSound { Swing, BiteSoil, BiteRubble, BiteIce, BiteSnow, Clank, Fill, Refuse, Slump, Place, Snap, Remove, Mantle }

    // S0-DIG: the ground tools and the first building pieces, on top of the S0-CORE valley (SurvivalValley in the same scene).
    // Keys (cursor locked by a click): 1 dig, 2 raise, 3 level, 4 wall, 5 floor, 6 roof. Left mouse: swing (hold to keep swinging)
    // or place. Wheel: brush size (ground tools) or turn (pieces); Q/E turn too. X takes the aimed piece away.
    // Runs before WalkerInput so the click that locks the cursor does not also swing.
    [DefaultExecutionOrder(-50)]
    public sealed class DigRig : MonoBehaviour
    {
        [SerializeField] DigSettings settings;
        [SerializeField] SurvivalValley valley;
        public DigSettings Settings => settings;
        public SurvivalValley Valley => valley;
#if UNITY_EDITOR
        public void EditorSet(DigSettings s, SurvivalValley v) { settings = s; valley = v; } // the scene maker only
#endif

        [Header("State (read only, or set by the checks)")]
        public DigTool Tool = DigTool.Dig;
        public float Radius;
        public float PieceYaw;            // the piece's turn relative to the camera
        public bool UseInput = true;      // the checks drive the rig by hand
        public bool Hold;                 // the use button is held (swing again and again)
        public bool HasAimOverride; public Vector3 AimOverride; // the checks aim by hand
        public float Soil;                // dug ground carried, m^3
        public float SnowShovelled;       // m^3, for the HUD
        public int Swings, Strikes, Placed;
        public bool HasAim, AimInReach; public Vector3 AimPoint;
        public bool LevelSet; public float LevelTarget;
        public bool UnderRoof;
        public string Status = ""; float statusLeft;
        public DigPlan LastPlan { get; private set; }
        public float LastSlumpMoved { get; private set; }
        public bool Settling => pending != null || slumpOn;

        public event Action<DigSound, Vector3> SoundCue;
        public readonly List<PlacedPiece> Pieces = new List<PlacedPiece>();

        GroundData ground; Transform root; Walker player; CameraKick kick;
        float swingT = -1f; bool struck; Vector3 swingAt;
        DigPlan pending; float pendingShare;
        bool slumpOn; int si0, sj0, si1, sj1, quietFrames; float slumpSoundT;
        // ghost
        Mesh patchMesh, discMesh; GameObject patch, disc; Material patchMat, discMat, ghostOkMat, ghostBadMat, ghostSnapMat;
        PlacedPiece ghostPiece; PieceKind ghostKind; bool ghostValid, ghostSnapped; PiecePose ghostPose;
        // body
        Transform toolPivot; ParticleSystem crumbs;
        float mantleT = -1f, mantleTime = 0.4f; Vector3 mantleFrom, mantleTo, lastPos; float stuckT;

        static readonly Color DigCol = new Color(1f, 0.62f, 0.25f), RaiseCol = new Color(0.55f, 0.8f, 1f), LevelCol = new Color(0.55f, 1f, 0.6f), RockCol = new Color(1f, 0.25f, 0.2f), FarCol = new Color(0.6f, 0.6f, 0.6f);

        void Start()
        {
            if (!settings || !valley) { Debug.LogError("DigRig: settings or valley missing"); enabled = false; return; }
            Radius = settings.ground.radius;
            root = new GameObject("Dig").transform; root.SetParent(transform, false);
            patchMesh = new Mesh { name = "Dig ghost" }; patchMesh.MarkDynamic();
            patchMat = new Material(settings.ghostMaterial); discMat = new Material(settings.ghostMaterial);
            ghostOkMat = Tinted(settings.pieces.ghostOk); ghostBadMat = Tinted(settings.pieces.ghostBad); ghostSnapMat = Tinted(settings.pieces.ghostSnap);
            patch = MeshObject("Ghost patch", patchMesh, patchMat);
            discMesh = Disc(48); disc = MeshObject("Level height", discMesh, discMat);
            crumbs = MakeCrumbs();
        }

        Material Tinted(Color c) { var m = new Material(settings.ghostMaterial); m.SetColor("_Tint", c); m.SetFloat("_Hidden", 0.4f); return m; }
        GameObject MeshObject(string name, Mesh mesh, Material mat)
        {
            var g = new GameObject(name); g.transform.SetParent(root, false);
            g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; g.SetActive(false);
            return g;
        }

        void OnDestroy()
        {
            Unbind();
            foreach (var o in new UnityEngine.Object[] { patchMesh, discMesh, patchMat, discMat, ghostOkMat, ghostBadMat, ghostSnapMat }) if (o) Destroy(o);
        }

        // ---------------- binding to the valley (it can be rebuilt with a new seed) ----------------
        void Bind()
        {
            Unbind();
            ground = valley.Ground; player = valley.Player;
            ground.CellChanged += OnCellChanged;
            if (!kick) kick = valley.Camera.gameObject.AddComponent<CameraKick>();
            if (!toolPivot) toolPivot = MakeTool(player.transform);
            Soil = 0f; SnowShovelled = 0f; pending = null; slumpOn = false; LevelSet = false; swingT = -1f;
        }
        void Unbind()
        {
            if (ground != null) ground.CellChanged -= OnCellChanged;
            foreach (var p in Pieces) if (p) Destroy(p.gameObject);
            Pieces.Clear();
            if (ghostPiece) Destroy(ghostPiece.gameObject);
            ghostPiece = null; ground = null;
        }

        void OnCellChanged(int i, int j)
        {
            var w = new Vector2(ground.Origin.x + i * ground.Cell, ground.Origin.y + j * ground.Cell);
            foreach (var p in Pieces)
            {
                var d = new Vector2(p.Pose.Pos.x, p.Pose.Pos.z) - w;
                if (d.sqrMagnitude < 4f) p.Dirty = true;
            }
        }

        // ---------------- the frame ----------------
        void Update()
        {
            if (!valley || !valley.Ready) return;
            if (valley.Ground != ground) Bind();
            var s = settings;
            Radius = Mathf.Clamp(Radius, s.ground.minRadius, s.ground.maxRadius);
            if (UseInput) ReadInput();
            Aim();

            bool groundTool = Tool <= DigTool.Level;
            toolPivot.gameObject.SetActive(groundTool);
            if (groundTool) SwingUpdate(); else swingT = -1f;
            CrumbleUpdate();
            SlumpUpdate();
            MantleUpdate();
            UnderRoof = RoofOver(player.transform.position);
            if (statusLeft > 0f && (statusLeft -= Time.deltaTime) <= 0f) Status = "";
        }

        void LateUpdate()
        {
            if (ground == null) return;
            foreach (var p in Pieces) if (p.Dirty) p.Refit(ground);
            Ghosts();
            ToolPose();
        }

        // ---------------- input ----------------
        bool pressed;
        void ReadInput()
        {
            var kb = Keyboard.current; var mouse = Mouse.current;
            bool locked = Cursor.lockState == CursorLockMode.Locked;
            if (kb != null)
            {
                if (kb.digit1Key.wasPressedThisFrame) SelectTool(DigTool.Dig);
                if (kb.digit2Key.wasPressedThisFrame) SelectTool(DigTool.Raise);
                if (kb.digit3Key.wasPressedThisFrame) SelectTool(DigTool.Level);
                if (kb.digit4Key.wasPressedThisFrame) SelectTool(DigTool.Wall);
                if (kb.digit5Key.wasPressedThisFrame) SelectTool(DigTool.Floor);
                if (kb.digit6Key.wasPressedThisFrame) SelectTool(DigTool.Roof);
                if (kb.qKey.wasPressedThisFrame) PieceYaw -= settings.pieces.rotateStep;
                if (kb.eKey.wasPressedThisFrame) PieceYaw += settings.pieces.rotateStep;
                if (kb.xKey.wasPressedThisFrame && locked) RemoveAimed();
            }
            if (mouse == null) return;
            float wheel = GE.Survival.Core.WheelGate.Tool(); // WHEEL-BAR-1: the old dig scene; 0 with play.wheel_bar on
            if (Mathf.Abs(wheel) > 0.01f && locked)
            {
                float notches = Mathf.Sign(wheel) * Mathf.Max(1f, Mathf.Round(Mathf.Abs(wheel) / 120f));
                if (Tool <= DigTool.Level) Radius = Mathf.Clamp(Radius + 0.1f * notches, settings.ground.minRadius, settings.ground.maxRadius);
                else PieceYaw += settings.pieces.rotateStep * notches;
            }
            // only a click on a locked cursor uses the tool (the first click locks it)
            bool down = mouse.leftButton.isPressed && locked;
            if (mouse.leftButton.wasPressedThisFrame && !locked) pressed = false;
            bool clicked = down && !pressed; pressed = down;
            if (Tool <= DigTool.Level)
            {
                if (Tool == DigTool.Level && clicked) SetLevelHere();
                if (!down) LevelSet = false;
                Hold = down;
            }
            else { Hold = false; if (clicked) PlaceNow(); }
        }

        public void SelectTool(DigTool t)
        {
            Tool = t; LevelSet = false; Hold = false;
            if (ghostPiece) { Destroy(ghostPiece.gameObject); ghostPiece = null; }
        }

        // the level height = the hard ground where the level swing starts
        public void SetLevelHere()
        {
            if (!HasAim) return;
            LevelTarget = ground.GroundHeight(AimPoint.x, AimPoint.z); LevelSet = true;
            Say($"level to {LevelTarget:0.0} m");
        }

        // ---------------- aim ----------------
        static readonly RaycastHit[] hits = new RaycastHit[16];
        Collider aimCollider;
        void Aim()
        {
            aimCollider = null;
            var chest = player.transform.position + Vector3.up * 1.2f;
            if (HasAimOverride)
            {
                HasAim = true; AimPoint = AimOverride;
                foreach (var col in Physics.OverlapSphere(AimOverride, 0.06f, ~0, QueryTriggerInteraction.Ignore))
                    if (col.GetComponentInParent<PlacedPiece>() && (!ghostPiece || !col.transform.IsChildOf(ghostPiece.transform))) { aimCollider = col; break; }
                AimInReach = Vector3.Distance(chest, AimPoint) <= Reach();
                return;
            }
            var cam = valley.Camera.Cam; var ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            int n = Physics.RaycastNonAlloc(ray, hits, 80f, ~0, QueryTriggerInteraction.Ignore);
            float best = float.MaxValue; HasAim = false;
            for (int k = 0; k < n; k++)
            {
                var h = hits[k]; if (h.distance >= best) continue;
                if (h.transform == player.transform || h.transform.IsChildOf(player.transform)) continue;
                if (ghostPiece && h.transform.IsChildOf(ghostPiece.transform)) continue;
                best = h.distance; AimPoint = h.point; aimCollider = h.collider; HasAim = true;
            }
            AimInReach = HasAim && Vector3.Distance(chest, AimPoint) <= Reach();
        }
        float Reach() => Tool <= DigTool.Level ? settings.swing.reach : settings.pieces.reach;

        // ---------------- the swing ----------------
        void SwingUpdate()
        {
            var sw = settings.swing;
            if (swingT < 0f)
            {
                if (!Hold) return;
                if (!HasAim || !AimInReach) { if (HasAim) Say("too far"); return; }
                if (Tool == DigTool.Level && !LevelSet) SetLevelHere();
                swingT = 0f; struck = false; swingAt = AimPoint; Swings++;
                Sound(DigSound.Swing, swingAt);
            }
            // face the swing
            var to = swingAt - player.transform.position; to.y = 0f;
            if (to.sqrMagnitude > 0.01f)
                player.transform.rotation = Quaternion.RotateTowards(player.transform.rotation, Quaternion.LookRotation(to), sw.faceTurnDeg * Time.deltaTime);
            swingT += Time.deltaTime;
            if (!struck && swingT >= sw.windUp) { struck = true; Strike(swingAt); }
            if (swingT >= sw.windUp + sw.recover) swingT = -1f;
        }

        public DigPlan PlanAt(Vector3 at)
        {
            var g = settings.ground; var c = new Vector2(at.x, at.z);
            switch (Tool)
            {
                case DigTool.Dig: return DigRules.Dig(ground, c, Radius, g);
                case DigTool.Raise: return DigRules.Raise(ground, c, Radius, g, Soil);
                case DigTool.Level: return DigRules.Level(ground, c, Radius, LevelSet ? LevelTarget : ground.GroundHeight(at.x, at.z), g, Soil);
            }
            return null;
        }

        void Strike(Vector3 at)
        {
            if (pending != null) { pending.Apply(ground, 1f - pendingShare); pending = null; }
            var plan = PlanAt(at); LastPlan = plan; Strikes++;
            var sw = settings.swing; var toCam = (valley.Camera.transform.position - at).normalized;
            if (plan == null || plan.Empty)
            {
                if (plan != null && plan.HitRock) { Say("rock: the tool rings off it"); Sound(DigSound.Clank, at); kick.Kick(sw.rockShake, sw.shakeTime * 1.3f, toCam); Crumbs(at, 4, Color.grey, 3.5f); }
                else if (plan != null && plan.NoSoil) { Say("no soil to put down: dig first"); Sound(DigSound.Refuse, at); }
                else if (plan != null && plan.Limited > 0) { Say(Tool == DigTool.Dig ? "as deep as it goes here" : Tool == DigTool.Raise ? "as high as it goes here" : "level"); Sound(DigSound.Refuse, at); }
                else Sound(DigSound.Refuse, at);
                return;
            }
            Soil = Mathf.Max(0f, Soil + plan.NetSoil); SnowShovelled += plan.SnowMoved;
            pending = plan; pendingShare = 0f;
            int pad = Mathf.CeilToInt(3f / ground.Cell);
            if (!slumpOn) { si0 = plan.MinI - pad; sj0 = plan.MinJ - pad; si1 = plan.MaxI + pad; sj1 = plan.MaxJ + pad; }
            else { si0 = Mathf.Min(si0, plan.MinI - pad); sj0 = Mathf.Min(sj0, plan.MinJ - pad); si1 = Mathf.Max(si1, plan.MaxI + pad); sj1 = Mathf.Max(sj1, plan.MaxJ + pad); }
            slumpOn = true; quietFrames = 0;

            if (plan.HitRock) { Say("mostly rock here"); Sound(DigSound.Clank, at); }
            else if (plan.SoilSpent > plan.SoilGained) Sound(DigSound.Fill, at);
            else if (plan.HitSnowOnly) Sound(DigSound.BiteSnow, at);
            else Sound(plan.Softest == GroundKind.Rubble ? DigSound.BiteRubble : plan.Softest == GroundKind.Ice ? DigSound.BiteIce : DigSound.BiteSoil, at);
            if (plan.NoSoil) Say("out of soil");
            float big = Mathf.Clamp01((plan.SoilGained + plan.SoilSpent + plan.SnowMoved) / 0.25f);
            kick.Kick(sw.shake * (0.6f + 0.6f * big), sw.shakeTime, Vector3.down * 0.7f + toCam * 0.3f);
            var col = plan.HitSnowOnly ? valley.Settings.look.snow : GroundChunks.KindColour(valley.Settings.look, plan.Softest);
            if (plan.SoilSpent > plan.SoilGained) col = valley.Settings.look.frozenSoil;
            Crumbs(at, Mathf.RoundToInt(sw.debris * (0.5f + big)), col, 2.2f);
        }

        void CrumbleUpdate()
        {
            if (pending == null) return;
            float t = settings.swing.crumbleTime, next = t <= 0f ? 1f : Mathf.Min(1f, pendingShare + Time.deltaTime / t);
            pending.Apply(ground, next - pendingShare); pendingShare = next;
            if (pendingShare >= 1f) pending = null;
        }

        void SlumpUpdate()
        {
            if (!slumpOn) return;
            float moved = 0f; for (int k = 0; k < 3; k++) moved += DigRules.Slump(ground, si0, sj0, si1, sj1, settings.ground);
            LastSlumpMoved = moved;
            if (moved > 0.004f && Time.time > slumpSoundT) { Sound(DigSound.Slump, AimPoint); slumpSoundT = Time.time + 0.5f; }
            if (moved < 1e-5f && pending == null) { if (++quietFrames > 3) slumpOn = false; } else quietFrames = 0;
        }

        // let it all settle now (the checks)
        public void SettleNow()
        {
            if (pending != null) { pending.Apply(ground, 1f - pendingShare); pending = null; }
            if (slumpOn) DigRules.SlumpUntilStable(ground, si0, sj0, si1, sj1, settings.ground);
            slumpOn = false;
        }

        // ---------------- pieces ----------------
        PieceKind KindOf(DigTool t) => t == DigTool.Wall ? PieceKind.Wall : t == DigTool.Floor ? PieceKind.Floor : PieceKind.Roof;

        void PieceGhost()
        {
            var kind = KindOf(Tool);
            if (!ghostPiece || ghostKind != kind)
            {
                if (ghostPiece) Destroy(ghostPiece.gameObject);
                ghostPiece = PlacedPiece.Make(root, new PiecePose { Shape = PieceShape.Make(kind, settings.pieces), Pos = Vector3.zero, Yaw = 0f }, ghostOkMat, settings.pieces.postRadius, false, "Ghost piece");
                foreach (var r in ghostPiece.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                ghostKind = kind;
            }
            ghostPiece.gameObject.SetActive(HasAim);
            if (!HasAim) { ghostValid = false; return; }
            var shape = PieceShape.Make(kind, settings.pieces); // live sizes from the Inspector
            float yaw = valley.Camera.Yaw + PieceYaw;
            var xz = new Vector2(AimPoint.x, AimPoint.z);
            float y = aimCollider && aimCollider.GetComponentInParent<PlacedPiece>() ? AimPoint.y : PieceRules.RestHeight(ground, shape, xz, yaw, settings.pieces);
            var pose = new PiecePose { Shape = shape, Pos = new Vector3(xz.x, y, xz.y), Yaw = yaw };
            var placed = new List<PiecePose>(Pieces.Count); foreach (var p in Pieces) placed.Add(p.Pose);
            int snapTo = PieceRules.Snap(pose, placed, settings.pieces.snapDistance, out var sp, out var sy);
            ghostSnapped = snapTo >= 0; if (ghostSnapped) { pose.Pos = sp; pose.Yaw = sy; }
            ghostPose = pose;
            if (ghostPiece.Box) { ghostPiece.Box.localScale = shape.Size; ghostPiece.Box.localPosition = shape.BoxCentre; }
            ghostPiece.SetPose(pose, ground);
            string why = "too far";
            ghostValid = AimInReach && Fits(pose, out why);
            ghostPiece.SetMaterial(!ghostValid ? ghostBadMat : ghostSnapped ? ghostSnapMat : ghostOkMat);
            pieceWhy = ghostValid ? "" : why;
        }
        string pieceWhy = "";

        bool Fits(PiecePose pose, out string why)
        {
            why = "";
            foreach (var l in PieceRules.PostLengths(ground, pose)) if (l > settings.pieces.maxPost) { why = "posts too long"; return false; }
            PieceRules.Box(pose, out var c, out var half, out var rot);
            var cols = Physics.OverlapBox(c, half - Vector3.one * 0.06f, rot, ~0, QueryTriggerInteraction.Ignore);
            foreach (var col in cols)
            {
                if (col.transform == player.transform) { why = "you are in the way"; return false; }
                if (ghostPiece && col.transform.IsChildOf(ghostPiece.transform)) continue;
                if (col.GetComponentInParent<PlacedPiece>()) { why = "another piece is there"; return false; }
            }
            return true;
        }

        // place the ghost now (the click; the checks call it too). Returns the new piece or null.
        public PlacedPiece PlaceNow()
        {
            if (Tool <= DigTool.Level || ground == null) return null;
            if (!ghostPiece) PieceGhost();
            if (!ghostValid) { Say(string.IsNullOrEmpty(pieceWhy) ? "cannot place here" : pieceWhy); Sound(DigSound.Refuse, AimPoint); return null; }
            var p = PlacedPiece.Make(root, ghostPose, settings.pieceMaterial, settings.pieces.postRadius, true, ghostPose.Shape.Kind.ToString());
            p.Refit(ground); Pieces.Add(p); Placed++;
            Physics.SyncTransforms(); // the next ghost, the aim and the roof check see it at once
            Sound(ghostSnapped ? DigSound.Snap : DigSound.Place, ghostPose.Pos);
            kick.Kick(settings.swing.shake * 0.8f, settings.swing.shakeTime, Vector3.down);
            Crumbs(ghostPose.Pos, 6, valley.Settings.look.snow, 1.5f);
            return p;
        }
        public bool GhostValid => ghostValid;
        public bool GhostSnapped => ghostSnapped;
        public PiecePose GhostPose => ghostPose;

        public void RemoveAimed()
        {
            if (!aimCollider) return;
            var p = aimCollider.GetComponentInParent<PlacedPiece>(); if (!p || !Pieces.Contains(p)) return;
            Pieces.Remove(p); Sound(DigSound.Remove, p.transform.position); p.gameObject.SetActive(false); Destroy(p.gameObject);
        }

        // a roof or floor piece over this point (not a wall)
        public bool RoofOver(Vector3 feet)
        {
            var from = feet + Vector3.up * 0.5f;
            int n = Physics.RaycastNonAlloc(from, Vector3.up, hits, 4f, ~0, QueryTriggerInteraction.Ignore);
            for (int k = 0; k < n; k++) { var p = hits[k].collider.GetComponentInParent<PlacedPiece>(); if (p && p.Pose.Shape.Kind != PieceKind.Wall) return true; }
            return false;
        }

        // ---------------- the ghost of a ground tool ----------------
        void Ghosts()
        {
            bool groundTool = Tool <= DigTool.Level;
            if (ghostPiece) ghostPiece.gameObject.SetActive(!groundTool && HasAim);
            if (!groundTool) { patch.SetActive(false); disc.SetActive(false); PieceGhost(); return; }
            patch.SetActive(HasAim);
            bool showDisc = Tool == DigTool.Level && HasAim;
            disc.SetActive(showDisc);
            if (!HasAim) return;
            var plan = PlanAt(AimPoint);
            DrawPatch(plan, new Vector2(AimPoint.x, AimPoint.z));
            if (showDisc)
            {
                float y = LevelSet ? LevelTarget : ground.GroundHeight(AimPoint.x, AimPoint.z);
                disc.transform.SetPositionAndRotation(new Vector3(AimPoint.x, y + 0.01f, AimPoint.z), Quaternion.identity);
                disc.transform.localScale = new Vector3(Radius, 1f, Radius);
                discMat.SetColor("_Tint", AimInReach ? new Color(LevelCol.r, LevelCol.g, LevelCol.b, LevelSet ? 0.5f : 0.3f) : new Color(0.6f, 0.6f, 0.6f, 0.25f));
            }
        }

        readonly List<Vector3> pv = new List<Vector3>(); readonly List<Color> pc = new List<Color>(); readonly List<int> pt = new List<int>();
        void DrawPatch(DigPlan plan, Vector2 c)
        {
            var d = ground; var g = settings.ground; float outer = Radius + Mathf.Max(d.Cell, g.snowRimWidth) + d.Cell;
            int i0 = Mathf.Max(0, Mathf.FloorToInt((c.x - outer - d.Origin.x) / d.Cell)), i1 = Mathf.Min(d.Nx - 1, Mathf.CeilToInt((c.x + outer - d.Origin.x) / d.Cell));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((c.y - outer - d.Origin.y) / d.Cell)), j1 = Mathf.Min(d.Nz - 1, Mathf.CeilToInt((c.y + outer - d.Origin.y) / d.Cell));
            int w = i1 - i0 + 1, h = j1 - j0 + 1; pv.Clear(); pc.Clear(); pt.Clear();
            Color tool = Tool == DigTool.Dig ? DigCol : Tool == DigTool.Raise ? RaiseCol : LevelCol;
            float per = Tool == DigTool.Dig ? g.digPerSwing * g.frozenSoil : Tool == DigTool.Raise ? g.raisePerSwing : g.levelPerSwing;
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                var wp = new Vector2(d.Origin.x + i * d.Cell, d.Origin.y + j * d.Cell); float r = Vector2.Distance(wp, c);
                float dSurf = plan != null ? plan.DeltaAt(d, i, j, true) : 0f, dGround = plan != null ? plan.DeltaAt(d, i, j, false) : 0f;
                pv.Add(new Vector3(wp.x, d.SurfaceAt(i, j) + Mathf.Max(0f, dSurf) + 0.03f, wp.y) - root.position);
                Color col = tool; float a = 0f;
                if (r < Radius)
                {
                    a = 0.08f + 0.5f * Mathf.Clamp01(Mathf.Abs(dGround != 0f ? dGround : dSurf) / Mathf.Max(0.01f, per));
                    if (dGround > 0f) col = RaiseCol; else if (dGround < 0f) col = DigCol; else if (dSurf < 0f) col = Color.white;
                    if (g.Hardness(d.KindAt(i, j)) <= 0f) { col = RockCol; a = 0.45f; }
                }
                else if (dSurf > 0f) { col = Color.white; a = 0.12f; } // where the snow will land
                if (Mathf.Abs(r - Radius) < d.Cell * 0.55f) a = Mathf.Max(a, 0.75f);
                if (!AimInReach) { col = FarCol; a *= 0.5f; }
                col.a = a; pc.Add(col);
            }
            for (int j = 0; j < h - 1; j++) for (int i = 0; i < w - 1; i++)
            {
                int k = j * w + i; pt.Add(k); pt.Add(k + w); pt.Add(k + 1); pt.Add(k + 1); pt.Add(k + w); pt.Add(k + w + 1);
            }
            patchMesh.Clear(); patchMesh.SetVertices(pv); patchMesh.SetColors(pc); patchMesh.SetTriangles(pt, 0); patchMesh.RecalculateBounds();
            patch.transform.SetPositionAndRotation(root.position, Quaternion.identity);
        }

        static Mesh Disc(int seg)
        {
            var m = new Mesh { name = "Level disc" }; var v = new List<Vector3> { Vector3.zero }; var c = new List<Color> { new Color(1, 1, 1, 0.35f) }; var t = new List<int>();
            for (int k = 0; k <= seg; k++) { float a = k * Mathf.PI * 2f / seg; v.Add(new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a))); c.Add(new Color(1, 1, 1, 1f)); }
            for (int k = 1; k <= seg; k++) { t.Add(0); t.Add(k + 1); t.Add(k); }
            m.SetVertices(v); m.SetColors(c); m.SetTriangles(t, 0); m.RecalculateBounds(); return m;
        }

        // ---------------- the body: tool, crumbs, climbing out of a pit ----------------
        Transform MakeTool(Transform body)
        {
            var pivot = new GameObject("Tool").transform; pivot.SetParent(body, false); pivot.localPosition = new Vector3(0.32f, 1.25f, 0.05f);
            var mat = settings.pieceMaterial;
            Part(pivot, new Vector3(0f, 0f, 0.5f), new Vector3(0.04f, 0.04f, 1.0f), mat);
            Part(pivot, new Vector3(0f, -0.06f, 1.02f), new Vector3(0.24f, 0.14f, 0.03f), mat);
            return pivot;
        }
        static void Part(Transform parent, Vector3 at, Vector3 size, Material mat)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(g.GetComponent<Collider>());
            g.transform.SetParent(parent, false); g.transform.localPosition = at; g.transform.localScale = size; g.GetComponent<Renderer>().sharedMaterial = mat;
        }

        // the tool's pitch through a swing: rest pointing down ahead, raised over the shoulder, a fast strike into the ground, back
        void ToolPose()
        {
            if (!toolPivot) return;
            var sw = settings.swing; float rest = 35f, up = -95f, down = 70f, a;
            if (swingT < 0f) a = rest;
            else if (swingT < sw.windUp) a = Mathf.Lerp(rest, up, Mathf.SmoothStep(0f, 1f, swingT / Mathf.Max(0.01f, sw.windUp)));
            else
            {
                float t = swingT - sw.windUp;
                a = t < 0.05f ? Mathf.Lerp(up, down, t / 0.05f) : Mathf.Lerp(down, rest, Mathf.SmoothStep(0f, 1f, (t - 0.05f) / Mathf.Max(0.01f, sw.recover - 0.05f)));
            }
            toolPivot.localRotation = Quaternion.Euler(a, 0f, 0f);
        }

        ParticleSystem MakeCrumbs()
        {
            var g = new GameObject("Crumbs"); g.transform.SetParent(root, false);
            var ps = g.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.playOnAwake = false; main.loop = false; main.startLifetime = 0.9f; main.startSize = 0.08f; main.gravityModifier = 1.6f;
            main.simulationSpace = ParticleSystemSimulationSpace.World; main.maxParticles = 400;
            var em = ps.emission; em.enabled = false;
            var shape = ps.shape; shape.enabled = false;
            var r = g.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = settings.debrisMaterial; r.renderMode = ParticleSystemRenderMode.Billboard;
            return ps;
        }
        void Crumbs(Vector3 at, int n, Color col, float speed)
        {
            if (!crumbs || n <= 0) return;
            for (int k = 0; k < n; k++)
            {
                var v = UnityEngine.Random.insideUnitSphere; v.y = Mathf.Abs(v.y) + 0.6f;
                var e = new ParticleSystem.EmitParams
                {
                    position = at + UnityEngine.Random.insideUnitSphere * Radius * 0.4f + Vector3.up * 0.05f,
                    velocity = v * speed * UnityEngine.Random.Range(0.4f, 1f),
                    startColor = Color.Lerp(col, Color.black, UnityEngine.Random.Range(0f, 0.25f)),
                    startSize = UnityEngine.Random.Range(0.04f, 0.13f), startLifetime = UnityEngine.Random.Range(0.5f, 1f)
                };
                crumbs.Emit(e, 1);
            }
        }

        // Pressing into a wall of ground or snow no higher than the chest climbs over it (there is no jump; you must never be
        // stuck in your own pit).
        void MantleUpdate()
        {
            var t = player.transform;
            if (mantleT >= 0f)
            {
                mantleT += Time.deltaTime / mantleTime; float k = Mathf.SmoothStep(0f, 1f, Mathf.Min(1f, mantleT));
                var p = Vector3.Lerp(mantleFrom, mantleTo, k); p.y = Mathf.Lerp(mantleFrom.y, mantleTo.y, Mathf.Sqrt(Mathf.Min(1f, mantleT * 1.6f)));
                t.position = p;
                if (mantleT >= 1f) { mantleT = -1f; player.enabled = true; player.Place(mantleTo, t.eulerAngles.y); }
                return;
            }
            var move = player.Move; var pos = t.position;
            var dir = Quaternion.Euler(0f, player.Yaw, 0f) * new Vector3(move.x, 0f, move.y).normalized;
            float progress = Time.deltaTime > 0f ? Vector3.Dot(pos - lastPos, dir) / Time.deltaTime : 0f; lastPos = pos;
            if (move.sqrMagnitude < 0.25f || progress > 0.6f) { stuckT = 0f; return; }
            stuckT += Time.deltaTime; if (stuckT < 0.25f) return;
            // find the lip: the first point ahead that is higher than the feet and flat enough to stand on. You can scramble out
            // of anything you are allowed to dig (the depth limit + a little).
            float most = settings.ground.maxDepth + 1.0f; // + soft snow lying over the lip
            for (float k = 0.35f; k <= 2.6f; k += 0.15f)
            {
                var ahead = pos + dir * k; float top = ground.SurfaceHeight(ahead.x, ahead.z), rise = top - pos.y;
                if (rise > most) return;
                if (rise < 0.25f || ground.Slope(ahead.x, ahead.z) > 38f) continue;
                if (Physics.Raycast(pos + Vector3.up * 1.0f, dir, out var hit, k + 0.3f, ~0, QueryTriggerInteraction.Ignore) && hit.collider.GetComponentInParent<PlacedPiece>()) return;
                mantleFrom = pos; mantleTo = new Vector3(ahead.x, top + 0.05f, ahead.z); mantleT = 0f; mantleTime = 0.25f + 0.22f * rise; player.enabled = false; stuckT = 0f;
                Sound(DigSound.Mantle, pos);
                return;
            }
        }
        public bool Mantling => mantleT >= 0f;

        // ---------------- hooks and HUD ----------------
        void Sound(DigSound s, Vector3 at)
        {
            SoundCue?.Invoke(s, at);
            // TODO sound: play the clip for `s` at `at` here (the hook is in place; there are no sounds yet)
        }

        void Say(string s) { Status = s; statusLeft = 1.6f; }

        GUIStyle style, hi;
        void OnGUI()
        {
            if (!valley || !valley.Ready || ground == null) return;
            if (style == null)
            {
                style = new GUIStyle(GUI.skin.label) { fontSize = 15 }; style.normal.textColor = new Color(0.88f, 0.9f, 0.93f);
                hi = new GUIStyle(style) { fontStyle = FontStyle.Bold }; hi.normal.textColor = Color.white;
            }
            float x = 16f, y = 12f;
            string[] names = { "1 dig", "2 raise", "3 level", "4 wall", "5 floor", "6 roof" };
            for (int k = 0; k < names.Length; k++)
            {
                var st = (int)Tool == k ? hi : style; var size = st.CalcSize(new GUIContent(names[k]));
                if ((int)Tool == k) GUI.Box(new Rect(x - 4f, y - 1f, size.x + 8f, size.y + 2f), GUIContent.none);
                GUI.Label(new Rect(x, y, size.x + 4f, size.y), names[k], st); x += size.x + 16f;
            }
            GUI.Label(new Rect(16f, y + 24f, 600f, 24f), $"soil {Soil:0.00} m³" + (Tool <= DigTool.Level ? $"    brush {Radius * 2f:0.0} m" : "") + (UnderRoof ? "    under a roof" : ""), style);
            if (!string.IsNullOrEmpty(Status)) GUI.Label(new Rect(16f, y + 46f, 600f, 24f), Status, hi);
            else if (Tool > DigTool.Level && !string.IsNullOrEmpty(pieceWhy) && HasAim) GUI.Label(new Rect(16f, y + 46f, 600f, 24f), pieceWhy, style);
            // crosshair
            float cx = Screen.width * 0.5f, cy = Screen.height * 0.5f;
            GUI.Label(new Rect(cx - 6f, cy - 11f, 14f, 22f), "+", AimInReach ? hi : style);
        }
    }
}
