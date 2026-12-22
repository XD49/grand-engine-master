using System.Collections.Generic;
using GE.Survival.Anim;
using GE.Survival.Core;
using GE.Survival.Move;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.AnimMix
{
    // ANIM-1 bench (Survival_AnimMix), by the playground standard: the game's walker, the game's move rules (MoveRig, one-scene
    // mode) and the game's camera with CAM-CLIP, on firm flat ground with ramps (10 / 20 / 30 deg), a stair of 0.2 m steps up to a
    // 2 m platform (walk off it: the fall), and 0.5 / 1.0 m ledges (Space climbs, as in the game). The body is the new mannequin
    // on the Mixamo rifle set (MixBody). Nothing here is in the main game scene.
    // Keys: WASD / Shift / mouse as the game; RMB aim (V keeps it); C crouch; J hop; K die / up (next death each time);
    //       F body faces the aim / the way it goes; T turn steps; G rifle; ` sliders; Tab readout; Home back to the start.
    public sealed class MixPlayHost : MonoBehaviour, IGroundHost
    {
        [SerializeField] ValleySettings settings;
        [SerializeField] MoveSettings move;
        [SerializeField] MixSettings mix;
#if UNITY_EDITOR
        public void EditorSet(ValleySettings s, MoveSettings m, MixSettings x) { settings = s; move = m; mix = x; }
#endif
        public const float Half = 40f, Cell = 0.5f, Snow = 0.05f;
        public static readonly float[] RampDeg = { 10f, 20f, 30f };
        public const float RampX = 16f, RampW = 5f, RampZ = 8f, RampTop = 2f, RampFlat = 5f;
        public static readonly Vector3 StairAt = new Vector3(-18f, 0f, 8f); public const int Steps = 10; public const float StepH = 0.2f, StepD = 0.4f, StairW = 3f, Deck = 3.5f;
        public static readonly Vector3 LedgeAt = new Vector3(-28f, 0f, 8f);

        public GroundData Ground { get; private set; }
        public GroundChunks Chunks { get; private set; }
        public Walker Player { get; private set; }
        public FollowCamera Camera { get; private set; }
        public WalkerInput Input { get; private set; }
        public Vector3 StartPoint { get; private set; }
        public bool Ready { get; private set; }
        public LookSettings Look => move && move.reviewLightOnStart && move.reviewLook != null ? move.reviewLook : settings.look;
        public Material GroundMaterial => settings.groundMaterial;
        event System.Action IGroundHost.WindowMoved { add { } remove { } }

        public MoveSettings MoveCopy { get; private set; }
        public MixSettings MixCopy { get; private set; }
        public MixBody Mix { get; private set; }
        public MixPlayTune Tune { get; private set; }
        public MoveRig Rig { get; private set; }
        public MoveBody Body { get; private set; }
        public bool ShowReadout = true, AimLock;
        public string SlideSaid { get; private set; } = "-";
        float slideT; int death = -1;

        public static float RampHeight(float x, float z)
        {
            for (int k = 0; k < RampDeg.Length; k++)
            {
                float x0 = RampX + k * (RampW + 1.5f); if (x < x0 || x > x0 + RampW) continue;
                float tn = Mathf.Tan(RampDeg[k] * Mathf.Deg2Rad), run = RampTop / tn, d = z - RampZ;
                if (d <= 0f) return 0f; if (d < run) return d * tn; if (d < run + RampFlat) return RampTop; return Mathf.Max(0f, RampTop - (d - run - RampFlat) * tn);
            }
            return 0f;
        }
        public static Vector3 RampStart(int k) => new Vector3(RampX + k * (RampW + 1.5f) + RampW * 0.5f, 0f, RampZ - 2f);
        public static Vector3 DeckTop => StairAt + new Vector3(0f, Steps * StepH, Steps * StepD + Deck * 0.5f);

        void Awake()
        {
            if (!settings || !move || !mix || !mix.body) { Debug.LogError("MixPlayHost: settings missing (run Survival/ANIM-1 build first)"); enabled = false; return; }
            MoveCopy = Instantiate(move); MoveCopy.name = move.name + " (Play copy)";
            MixCopy = Instantiate(mix); MixCopy.name = mix.name + " (Play copy)";
            var walkerCopy = JsonUtility.FromJson<WalkerSettings>(JsonUtility.ToJson(settings.walker));
            var camCopy = JsonUtility.FromJson<CameraSettings>(JsonUtility.ToJson(settings.camera));

            var camGo = new GameObject("Camera"); camGo.transform.SetParent(transform, false); camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<UnityEngine.Camera>(); cam.farClipPlane = 1500f;
            Camera = camGo.AddComponent<FollowCamera>(); Camera.Settings = camCopy; Camera.Clip = new CamClip();
            camGo.AddComponent<AudioListener>();
            var lookC = new GameObject("Look").AddComponent<SurvivalLook>(); lookC.transform.SetParent(transform, false);
            lookC.Settings = JsonUtility.FromJson<LookSettings>(JsonUtility.ToJson(Look)); lookC.Cam = cam; lookC.Sun = SurvivalLook.MakeSun(lookC.transform); lookC.Apply();

            var body = new GameObject("Player"); body.transform.SetParent(transform, false);
            body.AddComponent<CharacterController>();
            Player = body.AddComponent<Walker>(); Player.Settings = walkerCopy; Player.ApplyBody();
            var shape = GameObject.CreatePrimitive(PrimitiveType.Capsule); shape.name = "Body";
            Destroy(shape.GetComponent<Collider>()); shape.transform.SetParent(body.transform, false);
            shape.transform.localPosition = new Vector3(0f, walkerCopy.height * 0.5f, 0f);
            shape.transform.localScale = new Vector3(walkerCopy.radius * 2f, walkerCopy.height * 0.5f, walkerCopy.radius * 2f);
            shape.GetComponent<Renderer>().enabled = false; // the mannequin stands in it
            Camera.Target = Player;
            Input = gameObject.AddComponent<WalkerInput>(); Input.Walker = Player; Input.Cam = Camera;

            int n = Mathf.RoundToInt(Half * 2f / Cell) + 1;
            Ground = new GroundData(new Vector2(-Half, -Half), n, n, Cell);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
            {
                Ground.SetGenerated(i, j, RampHeight(-Half + i * Cell, -Half + j * Cell), Snow, GroundKind.FrozenSoil);
                Ground.SetGeneratedPacked(i, j, Snow); // firm all over: a thin packed cover, nothing loose
            }
            var root = new GameObject("World").transform; root.SetParent(transform, false);
            Chunks = new GameObject("Ground").AddComponent<GroundChunks>(); Chunks.transform.SetParent(root, false);
            Chunks.Build(Ground, settings.generation.chunkSize, Look, settings.groundMaterial);
            Player.Ground = Ground;
            Boxes(root);
            Camera.SnowTop = (x, z) => Ground.SurfaceHeight(x, z);
            StartPoint = new Vector3(0f, Ground.SurfaceHeight(0f, 0f), 0f);
            Player.Place(StartPoint, 0f); Camera.ResetView(0f);

            var go = Instantiate(mix.body, body.transform, false); go.name = "Mannequin_v03";
            var rifleMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "MixRifleProxy" }; rifleMat.SetColor("_BaseColor", new Color(0.2f, 0.2f, 0.21f));
            Mix = go.AddComponent<MixBody>(); Mix.Bind(MixCopy, Player, Camera, rifleMat);
            Mix.Meter = new FootSlideMeter(Mix.Anim); Mix.MeterGround = (x, z) => Ground.SurfaceHeight(x, z); Mix.Ground = (x, z) => Ground.SurfaceHeight(x, z);
            Ready = true;
            Debug.Log($"ANIM1 bench: ground {n}x{n} points, body {go.name}, {MixCopy.clips.Count} clips in the table");
        }

        Material boxMat, signMat; Font font;
        void Boxes(Transform root)
        {
            boxMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "MixBenchBox" }; boxMat.SetColor("_BaseColor", new Color(0.42f, 0.42f, 0.44f));
            void Box(string name, Vector3 centre, Vector3 size)
            {
                var b = GameObject.CreatePrimitive(PrimitiveType.Cube); b.name = name; b.transform.SetParent(root, false);
                b.transform.position = centre; b.transform.localScale = size; b.GetComponent<Renderer>().sharedMaterial = boxMat;
            }
            for (int k = 0; k < Steps; k++) { float h = (k + 1) * StepH; Box($"Step {k + 1}", StairAt + new Vector3(0f, h * 0.5f, (k + 0.5f) * StepD), new Vector3(StairW, h, StepD)); }
            float top = Steps * StepH; Box("Deck 2 m", StairAt + new Vector3(0f, top * 0.5f, Steps * StepD + Deck * 0.5f), new Vector3(StairW, top, Deck));
            Box("Ledge 0.5 m", LedgeAt + new Vector3(0f, 0.25f, 1.5f), new Vector3(3f, 0.5f, 3f));
            Box("Ledge 1.0 m", LedgeAt + new Vector3(-4f, 0.5f, 1.5f), new Vector3(3f, 1f, 3f));
            Text(root, "steps 0.2 m, deck 2 m", StairAt + new Vector3(0f, top + 1.6f, Steps * StepD + Deck), 0.5f);
            Text(root, "ledges 0.5 / 1.0 m (Space)", LedgeAt + new Vector3(-2f, 2.2f, 3f), 0.5f);
            for (int k = 0; k < RampDeg.Length; k++) Text(root, $"{RampDeg[k]:0}°", RampStart(k) + new Vector3(0f, RampTop + 1.6f, 2f + RampTop / Mathf.Tan(RampDeg[k] * Mathf.Deg2Rad) + RampFlat * 0.5f), 0.9f);
        }
        void Text(Transform root, string s, Vector3 at, float heightM)
        {
            if (!font)
            {
                font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                signMat = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = "MixBenchSign" };
                signMat.SetFloat("_AlphaClip", 1f); signMat.EnableKeyword("_ALPHATEST_ON"); signMat.SetFloat("_Cutoff", 0.4f);
                signMat.SetFloat("_Cull", 0f); signMat.SetColor("_BaseColor", new Color(0.08f, 0.08f, 0.1f));
                Font.textureRebuilt += OnFontRebuilt;
            }
            var go = new GameObject("Sign " + s); go.transform.SetParent(root, false); go.transform.position = at;
            var t = go.AddComponent<TextMesh>(); t.text = s; t.font = font; t.fontSize = 64; t.characterSize = heightM / 6.4f;
            t.anchor = TextAnchor.MiddleCenter; t.alignment = TextAlignment.Center; t.color = Color.white;
            go.GetComponent<MeshRenderer>().sharedMaterial = signMat;
            signMat.SetTexture("_BaseMap", font.material.mainTexture);
        }
        void OnFontRebuilt(Font f) { if (f == font && signMat) signMat.SetTexture("_BaseMap", f.material.mainTexture); }
        void OnDestroy() { Font.textureRebuilt -= OnFontRebuilt; }

        // ANIM-1e: B plays the next climb clip at its own stand (the clip's surface built as grey blocks, no colliders: a look, not a walk)
        public static readonly Vector3 ClimbAt = new Vector3(14f, 0f, -22f);
        public int ClimbIndex { get; private set; } = -1; GameObject stand;
        public void ClimbStop() { if (Mix.Climbing) Mix.EndClimb(); if (stand) Destroy(stand); }
        public void ClimbStand(int i, int loops = 2)
        {
            ClimbStop(); if (MixCopy.climbs.Count == 0) return; ClimbIndex = i; var c = MixCopy.climbs[i];
            var at = ClimbAt; at.y = Ground.SurfaceHeight(at.x, at.z); GoTo(at, 0f); AimLock = false;
            stand = new GameObject("Climb stand: " + c.name); stand.transform.position = Player.transform.position;
            float top = Mathf.Min(c.top, 6f), bottom = c.name == "climb freehang" ? -0.3f : Mathf.Max(c.bottom, -0.3f); // ANIM-1q: the free hang tops out braced on a wall like the others: its block goes down to the ground var side = Vector3.Cross(Vector3.up, c.into);
            var b = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(b.GetComponent<Collider>()); b.transform.SetParent(stand.transform, false);
            b.transform.localPosition = c.into * (c.face + Deep * 0.5f) + Vector3.up * (top + bottom) * 0.5f; b.transform.localRotation = Quaternion.LookRotation(c.into);
            b.transform.localScale = new Vector3(3f, top - bottom, Deep); var m = b.GetComponent<Renderer>(); m.sharedMaterial = new Material(m.sharedMaterial) { color = new Color(0.42f, 0.45f, 0.5f) };
            chainY = Player.transform.position.y + (c.loop ? 0f : c.name == "climb box" ? c.top : c.end.y + 0.01f); Chain.Clear(); LiftedSteps = 0;
            if (c.loop && c.rise < 0f) Mix.Climb(c, loops, Player.transform.position + Vector3.up * (-c.rise * (loops - 1) - MixCopy.climbDownDy), 0f, 0.1f, Cut(c)); // the wall climb down begins up the wall and ends hanging, his hands 2.5 m over the ground
            else Mix.Climb(c, loops, Player.transform.position, 0f, 0.1f, Cut(c));
            var over = Part("climb braced to crouch");
            if (c.loop && c.rise > 0f && over != null) { float topY = c.rise * (loops - 1) + MixCopy.climbUpDy + over.top; b.transform.localPosition = c.into * (c.face + Deep * 0.5f) + Vector3.up * (topY + bottom) * 0.5f; b.transform.localScale = new Vector3(3f, topY - bottom, Deep); }
            standBlock = b; ExitNote = ""; Mix.CamSnapNext();
        }
        // ANIM-1i / 1j: the way out of each climb on the bench, as a chain of clips; the feet are pinned through each change of clip
        GameObject standBlock; public string ExitNote = ""; public bool ExitsOn = true; public int ExitCount { get; private set; } public float ExitBlend { get; private set; }
        const float Deep = 2.6f; // the stands' blocks, front to back: room to stand up and take a step on top
        public readonly List<string> Chain = new List<string>(); public int LiftedSteps { get; private set; } float chainY; public float ChainY => chainY;
        MixSettings.Climb Part(string n) => MixCopy.climbs.Find(x => x.name == n);
        static float Heading(Vector3 v) => Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg; static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }
        float Cut(MixSettings.Climb c)
        {
            var s = MixCopy;
            switch (c.name)
            {
                case "climb box": return s.climbBoxCutS; case "climb down": return s.climbCutDown; case "climb freehang": return c.length - s.climbHangAt;
                case "climb wall up": return c.length - s.climbUpAt; case "climb wall down": return c.length - s.climbDownAt; // a loop goes on under the blend: the next clip takes over while both hands hold
                case "climb braced to crouch": return 0.03f; case "climb crouch to stand rifle": return 0.05f; case "climb braced drop": return 0.1f; case "climb to top": return c.length - s.climbTopAt; // ANIM-1q: both hand over to the shared top-out early in their own clip
            }
            return 0f;
        }
        const float Heel = 0.22f; // toe to heel
        /// <summary>Is this point over the stand's block (when he is up on it)? On the ground every point is.</summary>
        bool OnTop(Vector3 p)
        {
            if (!standBlock || chainY < Ground.SurfaceHeight(p.x, p.z) + 0.3f) return true;
            var l = standBlock.transform.InverseTransformPoint(p); var sc = standBlock.transform.lossyScale; return Mathf.Abs(l.x) * sc.x < sc.x * 0.5f - 0.03f && Mathf.Abs(l.z) * sc.z < sc.z * 0.5f - 0.03f;
        }
        /// <summary>ANIM-1m: the two outs of a climb: let go (before the body is over the top), cut the rest short (feet planted)</summary>
        public bool DropOK { get; private set; } public bool CutOK { get; private set; }
        public bool TestDrop, TestCut; public int Drops { get; private set; } public int Cuts { get; private set; } public string OutNote { get; private set; } = "";
        readonly object climbKey = new object(); Vector3 pToeL, pToeR; bool haveToes;
        float SupportAt(Vector3 p)
        {
            float g = Ground.SurfaceHeight(p.x, p.z);
            if (standBlock) { var l = standBlock.transform.InverseTransformPoint(p); if (Mathf.Abs(l.x) < 0.5f && Mathf.Abs(l.z) < 0.5f) g = Mathf.Max(g, standBlock.GetComponent<Renderer>().bounds.max.y); }
            return g;
        }
        // Every frame of a climb: which out is on offer, and take it when asked. Before the body is over the top (his hips still out in front of the face, his feet not both down): the drop key (S) lets go at once and he falls.
        // With both feet down on one level and his hips up over them: a move input or the dodge keys cut the rest of the clip, blending to the rifle idle where he stands.
        void Outs()
        {
            var s = MixCopy; var A = Mix.Anim; var tl = A.GetBoneTransform(HumanBodyBones.LeftToes); var tr = A.GetBoneTransform(HumanBodyBones.RightToes); var hips = A.GetBoneTransform(HumanBodyBones.Hips);
            Player.SetSpeedShare(climbKey, Mix.Climbing || Mix.ClimbExiting ? 0f : 1f);
            if (!Mix.Climbing || Mix.ClimbNow == null) { DropOK = CutOK = false; haveToes = false; return; }
            var c = Mix.ClimbNow; float dt = Mathf.Max(1e-4f, Time.deltaTime); float vl = haveToes ? (tl.position - pToeL).magnitude / dt : 9f, vr = haveToes ? (tr.position - pToeR).magnitude / dt : 9f; pToeL = tl.position; pToeR = tr.position; haveToes = true;
            float sl = SupportAt(tl.position), sr = SupportAt(tr.position), sup = Mathf.Max(sl, sr);
            bool down = tl.position.y - sl < 0.07f && tr.position.y - sr < 0.07f && tl.position.y - sl > -0.1f && tr.position.y - sr > -0.1f && Mathf.Abs(sl - sr) < 0.1f && vl < 0.4f && vr < 0.4f;
            // ANIM-1o: one foot down on the surface is enough when his hips are up over that same surface (the other foot takes its step in the blend): the cut comes as early as he can stand
            bool dl = Mathf.Abs(tl.position.y - sl - 0.02f) < 0.08f && vl < 0.4f, dr = Mathf.Abs(tr.position.y - sr - 0.02f) < 0.08f && vr < 0.4f; float one = dl && dr ? Mathf.Max(sl, sr) : dl ? sl : sr;
            bool over = (dl || dr) && Mathf.Abs(SupportAt(hips.position) - one) < 0.1f && hips.position.y - one > 0.45f && Flat(hips.position - (dl && (!dr || sl >= sr) ? tl : tr).position).magnitude < 0.45f;
            if (over) sup = one;
            CutOK = (down || over) && hips.position.y - sup > 0.45f && !Mix.ClimbJoining && Mix.ClimbTime > 0.1f;
            float u = Vector3.Dot(Mix.ClimbLocal(hips.position), c.into) - c.face; bool hasFace = c.face > -50f;
            // ANIM-1p: all of him is on the surface he ends on: both feet near it and his hips over it (a foot may still be settling). From here there is nothing to let go of: back cuts like any move
            float hs = SupportAt(hips.position); bool landed = Mathf.Abs(sl - sr) < 0.1f && Mathf.Abs(hs - sl) < 0.1f && tl.position.y - sl < 0.2f && tr.position.y - sr < 0.2f && tl.position.y - sl > -0.1f && tr.position.y - sr > -0.1f && hips.position.y - hs > 0.3f;
            // where a let-go would put the capsule: under his hips, clear of the wall. ANIM-1p: if that is on the block (his hips are over the top) there is nothing to let go of: no let-go there
            var dropInto = Quaternion.Euler(0f, Mix.ClimbYaw, 0f) * c.into; var dropAt = hips.position; dropAt.y = Mathf.Min(tl.position.y, tr.position.y) - 0.02f;
            if (hasFace && u > -0.35f) dropAt -= dropInto * (u + 0.35f);
            dropAt.y = Mathf.Max(dropAt.y, Ground.SurfaceHeight(dropAt.x, dropAt.z) + 0.02f); bool dropOnBlock = SupportAt(dropAt) > Ground.SurfaceHeight(dropAt.x, dropAt.z) + 0.1f;
            // ANIM-1p: just outside the block the capsule still caught its edge and he stood there instead of falling (the freehang, let go at 1.3 s): it goes out till its whole width is clear
            if (!dropOnBlock) { float rad = Player.Controller.radius + 0.06f; for (int i = 0; i < 12 && SupportAt(dropAt + dropInto * rad) > Ground.SurfaceHeight(dropAt.x, dropAt.z) + 0.1f; i++) dropAt -= dropInto * 0.05f; }
            DropOK = !landed && !dropOnBlock && !Mix.ClimbJoining && Mix.ClimbTime > 0.4f && (!hasFace || u < 0.05f) && hips.position.y - Ground.SurfaceHeight(hips.position.x, hips.position.z) > 0.3f;
            var kb = Keyboard.current; bool play = Input.enabled && kb != null;
            // ANIM-1p: S / back lets go while any part of him is still off the surface he ends on (both feet are not down on it yet), also when the cut is on offer; forward, sideways or a dodge cut the tail.
            // With all of him on it, back cuts like any move
            bool back = TestDrop || (play && kb.sKey.isPressed);
            bool cut = TestCut || (!back && Player.Move.sqrMagnitude > 0.25f) || (back && landed) || (play && (kb.spaceKey.wasPressedThisFrame || kb.leftCtrlKey.wasPressedThisFrame)), drop = back && !landed;
            float face = Heading(Flat(hips.forward));
            if (CutOK && cut)
            {
                chainY = sup; Cuts++; OutNote = $"cut at {Mix.ClimbTime:0.00} s of '{c.name}'";
                
                Finish(s.climbCutBlendS, face, " (cut short by the player)"); DropOK = CutOK = false; return;
            }
            if (DropOK && drop)
            {
                var into = Quaternion.Euler(0f, Mix.ClimbYaw, 0f) * c.into; var hipsWas = hips.position; var rotWas = Mix.transform.rotation; var p = dropAt;
                if (standBlock && !standBlock.GetComponent<Collider>()) standBlock.AddComponent<BoxCollider>();
                Drops++; OutNote = $"let go at {Mix.ClimbTime:0.00} s of '{c.name}', {p.y - Ground.SurfaceHeight(p.x, p.z):0.00} m up"; Chain.Add(c.name + " -> let go (the drop key)");
                Player.Teleport(p, face); ClearOfBlock(face); Mix.ReleaseClimb(hipsWas, face, s.climbDropS, rotWas); ExitCount++; DropOK = CutOK = false;
            }
        }
        // the walker's capsule out of the block, level (on its top he is not in it)
        void ClearOfBlock(float yaw)
        {
            var bc = standBlock ? standBlock.GetComponent<BoxCollider>() : null; var cc = Player.GetComponent<CharacterController>(); if (!bc || !cc) return; Physics.SyncTransforms();
            for (int i = 0; i < 3; i++)
            {
                if (!Physics.ComputePenetration(cc, Player.transform.position, Player.transform.rotation, bc, bc.transform.position, bc.transform.rotation, out var d, out float dist) || dist < 0.001f) return;
                d.y = 0f; if (d.magnitude < 0.2f) return; Player.Teleport(Player.transform.position + d.normalized * (dist + 0.03f), yaw); Physics.SyncTransforms(); ClearedCm = Mathf.Max(ClearedCm, dist * 100f);
            }
        }
        // ANIM-1p: the walker put on the stand's top near its front edge, no climb (for the plain walk off the far side)
        public bool PutOnTop(float yaw)
        {
            if (!standBlock) return false; if (Mix.Climbing) Mix.EndClimb(); if (!standBlock.GetComponent<Collider>()) standBlock.AddComponent<BoxCollider>();
            var b = standBlock.GetComponent<Renderer>().bounds; var f = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; float ext = Mathf.Abs(f.x) * b.extents.x + Mathf.Abs(f.z) * b.extents.z;
            var p = b.center - f * (ext - 0.5f); p.y = b.max.y + 0.02f; Physics.SyncTransforms(); Player.Teleport(p, yaw); Camera.ResetView(yaw); Mix.Snap(yaw); Mix.CamReset(); return true;
        }
        public float ClearedCm; public bool InBlock() { var bc = standBlock ? standBlock.GetComponent<BoxCollider>() : null; var cc = Player.GetComponent<CharacterController>(); if (!bc || !cc) return false; Physics.SyncTransforms(); return Physics.ComputePenetration(cc, Player.transform.position, Player.transform.rotation, bc, bc.transform.position, bc.transform.rotation, out var d, out float dist) && dist > 0.02f && new Vector2(d.x, d.z).magnitude > 0.5f; }
        void Say(string note) { ExitNote = note; Chain.Add(note); }
        void ClimbOut()
        {
            var s = MixCopy; var c = Mix.ClimbNow; var at = Mix.transform.position; float yaw = Mix.ClimbYaw; var rot = Quaternion.Euler(0f, yaw, 0f);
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
            if (c.name == "climb wall down" && drop != null)
            {   // both hands hold, 2.5 m over the ground: he lets go, turns in the air and lands
                var a2 = at + rot * new Vector3(0f, s.climbDownDy, c.face - drop.face); a2.y = Ground.SurfaceHeight(a2.x, a2.z); chainY = a2.y;
                Mix.Climb(drop, 1, a2, 0f, s.climbDropBlendS, Cut(drop), yaw); Mix.ClimbSpin(s.climbDropTurn, s.climbDropTurnFrom, s.climbDropTurnTo);
                Say($"wall down -> 'braced hang drop', blended {s.climbDropBlendS:0.00} s, turning {s.climbDropTurn:0} deg in the air"); return;
            }
            if ((c.name == "climb braced to crouch" || c.name == "climb box") && up != null)
            {   // crouched on the top (the box: one foot on it): the stand-up clip is put where the foot that bears him is; the other foot steps to its place
                bool box = c.name == "climb box"; if (box) chainY = at.y + c.top; float face = box ? yaw + Heading(c.into) : yaw, blend = box ? s.climbBoxStandS : s.climbStandBlendS; var r2 = Quaternion.Euler(0f, face, 0f);
                bool left = box; var toe = (left ? tl : tr).position; var a2 = toe - r2 * (left ? up.l0 : up.r0); a2.y = chainY;
                if (standBlock && !standBlock.GetComponent<Collider>()) standBlock.AddComponent<BoxCollider>();
                // the box: his foot is on the very edge, and the clip would put the other foot behind it, off the top. He stands up as far in as it takes for that foot, heel too, to be on it
                if (box) for (int i = 0; i < 9 && !OnTop(a2 + r2 * (up.r0 - Vector3.forward * Heel)); i++) a2 += r2 * Vector3.forward * 0.05f;
                Mix.PinFoot(left, new Vector3(toe.x, a2.y + (left ? up.l0 : up.r0).y, toe.z)); Mix.StepFoot(!left, a2 + r2 * (left ? up.r0 : up.l0), blend, s.climbStepLift); LiftedSteps++;
                Mix.Climb(up, 1, a2, 0f, blend, Cut(up), face); Say($"{(box ? "box" : "crouched on the top")} -> 'crouch to standing with rifle', blended {blend:0.00} s, {(left ? "left" : "right")} foot pinned, the other steps"); return;
            }
            Finish(s.climbIdleS, Mix.transform.eulerAngles.y + c.endFace, "");
        }
        // the last blend, to the rifle idle: the idle is put where his feet are (the foot nearer under him stays, the other stays too or takes one lifted step)
        void Finish(float bl, float toYaw, string why)
        {
            var s = MixCopy; var c = Mix.ClimbNow; var at = Mix.transform.position; float yaw = Mix.ClimbYaw;
            var tl = Mix.Anim.GetBoneTransform(HumanBodyBones.LeftToes); var tr = Mix.Anim.GetBoneTransform(HumanBodyBones.RightToes);
            var hp = Mix.Anim.GetBoneTransform(HumanBodyBones.Hips).position; var fromRot = Quaternion.Euler(0f, Mix.transform.eulerAngles.y, 0f);
            Vector3 a = tl.position, b = tr.position; var rq = Quaternion.Euler(0f, toYaw, 0f);
            Vector3 toL = a - rq * s.idleToeL, toR = b - rq * s.idleToeR; // the idle put on his left foot, or on his right: the one that moves his hips less
            bool keepL = Flat(toL + rq * s.idleHips - hp).magnitude <= Flat(toR + rq * s.idleHips - hp).magnitude;
            bool okL = OnTop(toL + rq * (s.idleToeR - Vector3.forward * Heel)), okR = OnTop(toR + rq * (s.idleToeL - Vector3.forward * Heel)); if (okL != okR) keepL = okL; // not the one that would put the other foot off the top
            Vector3 to = keepL ? toL : toR; to.y = chainY;
            bool high = to.y > Ground.SurfaceHeight(to.x, to.z) + 0.3f, pushed = false;
            bl = Mathf.Max(bl, Mathf.Abs(Mathf.DeltaAngle(Mix.transform.eulerAngles.y, toYaw)) / 240f); // ANIM-1o: a big turn takes its time (a cut on the wall climb down turned him 168 deg in 0.18 s: a hand went 25 cm a frame)
            if (standBlock && !standBlock.GetComponent<Collider>()) standBlock.AddComponent<BoxCollider>(); // the block is solid from here: the top holds him, and from the ground he cannot walk into it (ANIM-1o: cut at the wall's foot, he walked inside)
            if (high) Player.Teleport(to + Vector3.up * 0.02f, toYaw); else { Player.Place(to, toYaw); var was = Player.transform.position; ClearOfBlock(toYaw); to = Player.transform.position; pushed = Flat(to - was).magnitude > 0.01f; }
            Vector3 gl = to + rq * s.idleToeL, gr = to + rq * s.idleToeR; gl.y = chainY + s.idleToeL.y; gr.y = chainY + s.idleToeR.y; string feet = "";
            void Foot(bool isLeft, Vector3 now, Vector3 goal) { if (Flat(goal - now).magnitude < (pushed ? 0.03f : s.climbStepMin) && Mathf.Abs(goal.y - now.y) < 0.06f) { Mix.PinFoot(isLeft, goal); feet += (isLeft ? "left" : "right") + " foot pinned, "; } else { Mix.StepFoot(isLeft, goal, bl, s.climbStepLift, now); LiftedSteps++; feet += $"{(isLeft ? "left" : "right")} foot steps {Flat(goal - now).magnitude * 100f:0} cm, "; } }
            Foot(true, a, gl); Foot(false, b, gr);
            Mix.ExitClimb(at, fromRot, hp, to, toYaw, bl); ExitBlend = bl; ExitCount++; Say($"{c.name} -> rifle idle{why}, blended {bl:0.00} s, {feet}facing {Mathf.DeltaAngle(yaw, toYaw):+0;-0} deg from the way he climbed");
        }
        public void GoTo(Vector3 p, float yaw)
        {
            p.y = Mathf.Max(p.y, Ground.SurfaceHeight(p.x, p.z));
            Player.Place(p, yaw); Camera.ResetView(yaw); Mix.Snap(yaw); Mix.CamReset(); if (Body) Body.ResetStamina();
        }

        void Hook()
        {
            if (Body) return;
            if (!Rig) Rig = FindAnyObjectByType<MoveRig>();
            if (!Rig || !Rig.Ready || !Rig.PlayerBody) return;
            Body = Rig.PlayerBody; Body.Settings = MoveCopy; Body.Spec = MoveCopy.player; Body.ResetStamina();
            Tune = gameObject.AddComponent<MixPlayTune>(); Tune.Host = this; Tune.Build(MixCopy, MoveCopy, Player.Settings, Camera.Settings);
            Debug.Log($"ANIM1 bench hooked: {Tune.All.Count} sliders, {Tune.Said}");
        }

        void Update()
        {
            if (Mix && MoveCopy) Mix.WalkSpeed = MoveCopy.player.walkSpeed * MoveCopy.climb.walkSpeedMul;
            if (!Ready) return;
            if (!Tune) Hook();
            var kb = Keyboard.current; var ms = Mouse.current; bool play = Input.enabled;
            if (kb != null)
            {
                if (kb.backquoteKey.wasPressedThisFrame && Tune) SetPanel(!Tune.Open);
                if (play)
                {
                    if (kb.cKey.wasPressedThisFrame) Mix.Crouched = !Mix.Crouched;
                    if (kb.vKey.wasPressedThisFrame) AimLock = !AimLock;
                    if (kb.jKey.wasPressedThisFrame) Mix.Hop();
                    if (kb.fKey.wasPressedThisFrame) Mix.FaceAim = !Mix.FaceAim;
                    if (kb.tKey.wasPressedThisFrame) Mix.TurnSteps = !Mix.TurnSteps;
                    if (kb.gKey.wasPressedThisFrame) Mix.RifleOn = !Mix.RifleOn;
                    if (kb.kKey.wasPressedThisFrame) { if (Mix.Dead) Mix.Revive(); else { death = (death + 1) % 6; Mix.Die(death); } }
                    if (kb.homeKey.wasPressedThisFrame) { ClimbStop(); GoTo(StartPoint, 0f); }
                    if (kb.bKey.wasPressedThisFrame && MixCopy.climbs.Count > 0) { int n = ClimbIndex; do n = (n + 1) % MixCopy.climbs.Count; while (MixCopy.climbs[n].part && n != ClimbIndex); ClimbStand(n); }
                    if (kb.tabKey.wasPressedThisFrame) ShowReadout = !ShowReadout;
                }
            }
            Outs();
            if (Mix.Climbing && Mix.ClimbDone) { if (ExitsOn) ClimbOut(); else { ClimbStop(); var back = ClimbAt; back.y = Ground.SurfaceHeight(back.x, back.z); GoTo(back, 0f); } }
            Mix.Aiming = AimLock || (play && ms != null && ms.rightButton.isPressed);
            // the live foot slide: the planted foot's speed over the ground, over the last 2 s of moving
            slideT += Time.deltaTime;
            if (slideT > 2f)
            {
                if (Mix.Speed > 0.3f && Mix.Meter.ContactFrames > 20) SlideSaid = $"{Mix.Meter.MeanSlide:0.00} m/s = {Mix.Meter.MeanSlide / Mathf.Max(0.1f, Mix.Speed) * 100f:0}% of the speed";
                Mix.Meter.Reset(); slideT = 0f;
            }
        }

        public void SetPanel(bool open)
        {
            Tune.Open = open; Input.enabled = !open;
            if (open) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; Player.Move = Vector2.zero; Player.Sprint = false; }
        }

        public string Readout()
        {
            if (!Mix) return "";
            string gait = Mix.Crouched ? "crouch" : Mix.Gait < 0.05f ? "walk" : Mix.Gait < 0.95f ? $"walk>run {Mix.Gait * 100f:0}%" : Mix.Gait < 1.05f ? "run" : Mix.Gait < 1.95f ? $"run>sprint {(Mix.Gait - 1f) * 100f:0}%" : "sprint";
            return $"speed <b>{Mix.Speed:0.00} m/s</b>   state <b>{Mix.State}</b>   gait <b>{gait}</b>   playback <b>x{Mix.Rate:0.00}</b> (clips cover {Mix.Natural:0.00} m/s)   going {Mix.DirDeg:+0;-0;0}° from the aim" +
                   $"\nfoot slide: <b>{SlideSaid}</b>   twist {Mix.Twist:+0;-0;0}°   pitch {Camera.Pitch:+0;-0;0}°   aim {Mix.AimW * 100f:0}%{(AimLock ? " (kept)" : "")}   left hand off the fore-end {Mix.LeftHandError * 100f:0.0} cm" +
                   $"\nbody faces {(Mix.FaceAim ? "the aim" : "the way it goes")}   turn steps {(Mix.TurnSteps ? "on" : "off")} ({Mix.Turns})   rifle {(Mix.RifleOn ? "on" : "off")}{(Mix.Dead ? "   DEAD (K: up)" : "")}";
        }

        void OnGUI()
        {
            if (!Ready) return;
            GUI.color = Color.white; bool full = ShowReadout && !(Tune && Tune.Open);
            string help = "ANIM-1   WASD Shift mouse   RMB aim (V keeps)   C crouch   J hop   K die/up   F facing   T turn steps   G rifle   Space climb   B climb clips (S lets go, a move key cuts the end)   ` sliders   Tab   Home";
            GUI.Box(new Rect(10, 10, 980, full ? 100 : 26), GUIContent.none);
            GUI.Label(new Rect(16, 13, 970, 22), help);
            if (full) GUI.Label(new Rect(16, 33, 970, 70), Readout(), new GUIStyle(GUI.skin.label) { richText = true, wordWrap = true });
        }
    }
}
