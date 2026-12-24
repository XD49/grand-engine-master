using System.Collections.Generic;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.Move;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Vehicle
{
    // VEH-1: Survival_VehiclePlay. The game's own ground, snow, look, walker and camera (as the climbing playground has them), one vehicle, a towed stand-in sledge and the panel.
    // Keys: E in and out; W S A D; Space brake; T engine on and off; R set upright; Tab panel; Esc frees the mouse.
    public sealed partial class VehicleHost : MonoBehaviour, IGroundHost
    {
        [SerializeField] ValleySettings settings;
        [SerializeField] MoveSettings move;
        [SerializeField] MixSettings mix;
        [SerializeField] VehicleLand land;
        [SerializeField] MoveRig rig;
#if UNITY_EDITOR
        public void EditorSet(ValleySettings s, MoveSettings m, MixSettings x, VehicleLand l, MoveRig r) { settings = s; move = m; mix = x; land = l; rig = r; }
#endif
        public const float ReachM = 2.2f, ExitMaxMs = 3f;

        public MoveRig Rig => rig;
        public VehicleCourse Course { get; private set; }
        public GroundData Ground { get; private set; }
        public GroundChunks Chunks { get; private set; }
        public Walker Player { get; private set; }
        public FollowCamera Camera { get; private set; }
        public WalkerInput Input { get; private set; }
        public MixBody Mix { get; private set; }
        public Vector3 StartPoint { get; private set; }
        public bool Ready { get; private set; }
        event System.Action IGroundHost.WindowMoved { add { } remove { } }
        LookSettings Look => move && move.reviewLook != null ? move.reviewLook : settings.look;
        LookSettings IGroundHost.Look => settings ? Look : null;
        Material IGroundHost.GroundMaterial => settings ? settings.groundMaterial : null;

        public VehicleBody Car { get; private set; }
        public VehicleTracks Tracks { get; private set; }
        public VehicleEngine Engine { get; private set; }
        public VehicleSound Sound { get; private set; }
        public VehicleTow Tow { get; private set; }
        public VehiclePresets Presets { get; private set; }
        /// <summary>The numbers in use: the vehicle reads these</summary>
        public VehicleSpec Spec { get; private set; }
        public IRideBody Rider { get; set; }
        public bool Riding => Rider != null && Rider.Riding;
        public string Note { get; private set; } = "";
        public Rect Inside { get; private set; }

        VehicleLook look;
        VehicleLook.Kit kit;
        Transform world, seat;
        float noteT = -99f;

        void Awake()
        {
            if (!settings || !move || !rig) { Debug.LogError("VehicleHost: the scene is not set up; make it again with Survival/Vehicle Playground"); enabled = false; return; }
            float t0 = Time.realtimeSinceStartup;
            var camGo = new GameObject("Camera") { tag = "MainCamera" };
            camGo.transform.SetParent(transform, false);
            var cam = camGo.AddComponent<Camera>();
            cam.farClipPlane = 1500f;
            Camera = camGo.AddComponent<FollowCamera>();
            Camera.Settings = settings.camera;
            Camera.Clip = footClip = new CamClip();
            camGo.AddComponent<AudioListener>();
            var sky = new GameObject("Look").AddComponent<SurvivalLook>();
            sky.transform.SetParent(transform, false);
            sky.Settings = JsonUtility.FromJson<LookSettings>(JsonUtility.ToJson(Look));
            sky.Cam = cam;
            sky.Sun = SurvivalLook.MakeSun(sky.transform);
            sky.Apply();

            Course = new VehicleCourse(land);
            Ground = Course.Build();
            world = new GameObject("World").transform;
            world.SetParent(transform, false);
            Chunks = new GameObject("Ground").AddComponent<GroundChunks>();
            Chunks.transform.SetParent(world, false);
            Chunks.Build(Ground, settings.generation.chunkSize, Look, settings.groundMaterial);
            Chunks.MaxRebuildsPerFrame = 4; // as the one world draws its ground
            kit = new VehicleLook.Kit { Hull = Lit("placeholder hull", 0.42f), Run = Lit("placeholder runs", 0.13f), Glass = Lit("placeholder glass", 0.25f), Clear = Clear() };
            Course.Solids(world, Lit("test rock", 0.3f), Lit("test post", 0.15f));
            Signs();
            Fence();

            var body = new GameObject("Player");
            body.transform.SetParent(transform, false);
            body.AddComponent<CharacterController>();
            Player = body.AddComponent<Walker>();
            Player.Settings = settings.walker;
            Player.ApplyBody();
            Player.Ground = Ground;
            Camera.Target = Player;
            Camera.SnowTop = (x, z) => Ground.SurfaceHeight(x, z);
            Input = gameObject.AddComponent<WalkerInput>();
            gameObject.AddComponent<BuildLabel>();
            Input.Walker = Player;
            Input.Cam = Camera;
            StartPoint = new Vector3(Course.Lanes[0].X + 3f, 0f, -10f);
            Player.Place(StartPoint, 0f);
            Camera.ResetView(0f);
            if (mix && mix.body)
            {
                var copy = Instantiate(mix);
                var go = Instantiate(mix.body, body.transform, false);
                Mix = go.AddComponent<MixBody>();
                Mix.Bind(copy, Player, Camera, Lit("rifle proxy", 0.2f));
                Mix.Ground = (x, z) => Ground.SurfaceHeight(x, z);
            }
            var r = gameObject.AddComponent<VehicleStandInRider>();
            r.Player = Player;
            r.Input = Input;
            r.Mix = Mix;
            Rider = r;
            var last = gameObject.AddComponent<VehicleRiderLean>();
            last.Rider = r;
            last.Then = () => FrameDone?.Invoke();

            Presets = new VehiclePresets();
            Spec = Presets.Kept(out towOn) ?? Presets.Get(FirstPreset) ?? new VehicleSpec();
            MakeHome();
            Ready = true;
            Debug.Log($"VEH ground {Ground.Nx}x{Ground.Nz} points, {Course.Lanes.Count} places, land {(land ? land.note : "NOT BAKED")}, built in {(Time.realtimeSinceStartup - t0) * 1000f:0} ms");
        }
        public const string FirstPreset = "light scout";

        static Material Lit(string n, float grey)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = n };
            m.SetColor("_BaseColor", new Color(grey, grey, grey * 1.04f));
            m.SetFloat("_Smoothness", 0.15f);
            return m;
        }

        static Material Clear()
        {
            var m = Lit("hull glass", 0.35f);
            m.SetColor("_BaseColor", new Color(0.35f, 0.37f, 0.4f, 0.35f));
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.SetOverrideTag("RenderType", "Transparent");
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            return m;
        }

        // ---------------- signs and the edge ----------------
        Font font;
        void Signs()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            kit.Font = font;
            // the font's own material does not draw in URP
            Material Glyphs(float grey, float cull)
            {
                var m = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                m.SetFloat("_AlphaClip", 1f);
                m.EnableKeyword("_ALPHATEST_ON");
                m.SetFloat("_Cutoff", 0.4f);
                m.SetFloat("_Cull", cull);
                m.SetColor("_BaseColor", new Color(grey, grey, grey));
                return m;
            }
            var dark = Glyphs(0.08f, 0f);
            kit.Sign = Glyphs(0.95f, 2f);
            Font.textureRebuilt += OnFont;
            foreach (var l in Course.Lanes)
            {
                var go = new GameObject("Sign " + l.Name);
                go.transform.SetParent(world, false);
                var at = Course.Start(l);
                bool east = l.Land;
                go.transform.SetPositionAndRotation(new Vector3(at.x, 4.2f, at.z) + (east ? Vector3.right : Vector3.forward) * 9f, Quaternion.Euler(0f, Course.StartYaw(l), 0f));
                var t = go.AddComponent<TextMesh>();
                t.text = l.Name;
                t.font = font;
                t.fontSize = 64;
                t.characterSize = 0.14f;
                t.anchor = TextAnchor.MiddleCenter;
                go.GetComponent<MeshRenderer>().sharedMaterial = dark;
            }
            signs = new[] { dark, kit.Sign };
            OnFont(font);
        }
        Material[] signs = new Material[0];
        void OnFont(Font f) { if (f == font) foreach (var m in signs) if (m) m.SetTexture("_BaseMap", f.material.mainTexture); }

        void Fence()
        {
            float x0 = VehicleCourse.X0 + 1.5f, x1 = Course.X1 - 1.5f, z0 = VehicleCourse.Z0 + 1.5f, z1 = VehicleCourse.Z1 - 1.5f;
            Inside = Rect.MinMaxRect(x0, z0, x1, z1);
            var mat = Lit("edge kerb", 0.2f);
            void Side(float cx, float cz, float sx, float sz)
            {
                var wall = new GameObject("Edge wall").AddComponent<BoxCollider>();
                wall.transform.SetParent(world, false);
                wall.transform.position = new Vector3(cx, 90f, cz);
                wall.size = new Vector3(sx, 220f, sz);
                var kerb = GameObject.CreatePrimitive(PrimitiveType.Cube);
                kerb.name = "Edge kerb";
                Destroy(kerb.GetComponent<Collider>());
                kerb.transform.SetParent(world, false);
                kerb.transform.position = new Vector3(cx, 0.6f, cz);
                kerb.transform.localScale = new Vector3(sx, 1.2f, sz);
                kerb.GetComponent<Renderer>().sharedMaterial = mat;
            }
            float mx = (x0 + x1) * 0.5f, mz = (z0 + z1) * 0.5f;
            Side(mx, z0 - 0.5f, x1 - x0 + 2f, 1f);
            Side(mx, z1 + 0.5f, x1 - x0 + 2f, 1f);
            Side(x0 - 0.5f, mz, 1f, z1 - z0);
            Side(x1 + 0.5f, mz, 1f, z1 - z0);
        }

        // ---------------- the vehicle ----------------
        void MakeCar()
        {
            var go = new GameObject("Vehicle");
            go.transform.SetParent(world, false);
            Car = go.AddComponent<VehicleBody>();
            Car.Ground = Ground;
            Car.Set(Spec);
            Modules = new VehicleModules(Car);
            Engine = go.AddComponent<VehicleEngine>();
            Sound = go.AddComponent<VehicleSound>();
            Sound.Towed = () => Tow?.Sled;
            Tracks = go.AddComponent<VehicleTracks>();
            Tracks.Rig = rig;
            look = go.AddComponent<VehicleLook>();
            look.Build(Car, kit);
            seat = new GameObject("Seat").transform;
            seat.SetParent(go.transform, false);
            seat.localPosition = Car.Seat;
            var l = Course.Lanes[0];
            Car.Put(Course.Start(l), Course.StartYaw(l));
            SetTow(towOn);
        }
        bool towOn;
        public bool TowOn => Tow != null;
        public void SetTow(bool on)
        {
            towOn = on;
            if (Tow != null) { Tow.Drop(); Tow = null; }
            if (on) Tow = VehicleTow.Make(Car, Ground, rig, world, kit);
            Touch();
        }
        /// <summary>Another vehicle in the same place</summary>
        /// <summary>To another preset; this one keeps its unsaved numbers</summary>
        public void Switch(string n)
        {
            Presets.Leave(Spec);
            if (Presets.AsLeft(n) is { } s) Use(s);
        }
        /// <summary>Back to the saved numbers</summary>
        public void Undo()
        {
            if (Presets.Get(Spec.name) is not { } was) return;
            Presets.DropDraft(Spec.name);
            Use(was);
        }
        public void Use(VehicleSpec s)
        {
            Spec = s;
            Car.Set(s);
            look.Build(Car, kit);
            seat.localPosition = Car.Seat;
            Car.Put(Car.transform.position, Car.transform.eulerAngles.y);
            Tracks.Forget();
            if (Tow != null) SetTow(true);
            Touch();
        }
        /// <summary>A number was moved. The shape is built again only when it is one of the shape's</summary>
        public void Changed(bool shape)
        {
            Car.Set(Spec);
            if (shape)
            {
                look.Build(Car, kit);
                seat.localPosition = Car.Seat;
                if (Tow != null) SetTow(true);
            }
            else if (Tow != null) Tow.Sled.Set(Spec.Towed());
            Touch();
        }
        float keepT = -1f;
        void Touch() { keepT = 0.5f; }

        public void GoTo(VehicleCourse.Lane l) => GoTo(Course.Start(l), Course.StartYaw(l));
        public void GoTo(Vector3 at, float yaw)
        {
            Note = ""; // it was said about the place he left
            noteT = -99f;
            Car.Put(at, yaw);
            Tracks.Forget();
            if (Tow != null) Tow.Behind();
            if (!Riding) Player.Place(at + Quaternion.Euler(0f, yaw, 0f) * new Vector3(Spec.widthM * 0.5f + 1.2f, 0f, 0f), yaw);
            Camera.ResetView(yaw);
        }
        public void FreshSnow()
        {
            Ground.ClearEdits();
            rig.Pack.Clear();
            var p = rig.Settings.pack;
            rig.Prints.Bind(Ground, Chunks, Look, settings.groundMaterial, p.fineDiv, (1f - p.density) / p.density);
        }

        void Say(string s) { Note = s; noteT = Time.time; }

        // ---------------- in and out ----------------
        public bool Near()
        {
            if (!Car || Riding) return false;
            var p = Player.transform.position + Vector3.up;
            return Vector3.Distance(p, Car.Hull.ClosestPoint(p)) < ReachM;
        }
        CamClip footClip, rideClip;
        System.Func<Vector3> footFollow;
        CameraSettings rideCam;
        public void GetIn()
        {
            if (!Near()) return;
            if (!Car.Upright) { Say("it lies on its side: R sets it upright"); return; }
            bool locked = CursorGate.Locked;
            string pose = Spec.runs == Runs.SkisAndTrack ? "straddle" : "sit";
            Rider.Ride(seat, pose);
            Car.Parked = false;
            Engine.Switch(true); // it stays running when he gets out: T switches it off
            footFollow = Camera.Follow;
            rideCam = JsonUtility.FromJson<CameraSettings>(JsonUtility.ToJson(settings.camera));
            rideCam.right = 0f;
            // the walk's rules for tight spots would swing the view about at speed
            // (fadeMax 0: its fade of thin things in front of him made the whole hull see-through)
            rideClip = new CamClip { slotOn = false, feelDeg = new float[0], fallLeadS = 0f, fadeMax = 0f };
            Camera.ResetFades();
            Camera.Settings = rideCam;
            Camera.Clip = rideClip;
            Camera.Follow = () => Car.transform.position;
            if (locked) Lock(true);
        }
        public bool GetOut()
        {
            if (!Riding) return false;
            if (Car.Rb.linearVelocity.magnitude > ExitMaxMs) { Say("too fast to get out"); return false; }
            if (!FindExit(out var at)) { Say("no room to get out here"); return false; }
            bool locked = CursorGate.Locked;
            Car.Throttle = Car.Steer = 0f;
            Car.Brake = false;
            Car.Parked = true;
            Camera.Settings = settings.camera;
            Camera.Clip = footClip;
            Camera.Follow = footFollow;
            Rider.EndRide(at, Camera.Yaw);
            if (panel) Input.enabled = false;
            else if (locked) Lock(true);
            return true;
        }
        static readonly Collider[] over = new Collider[16];
        bool FindExit(out Vector3 at)
        {
            float w = Spec.widthM * 0.5f + 0.7f, l = Spec.lengthM * 0.5f + 0.8f;
            foreach (float more in new[] { 0f, 1f, 2.2f })
                foreach (var o in new[] { new Vector3(-w - more, 0f, 0f), new Vector3(w + more, 0f, 0f), new Vector3(-w - more, 0f, -l * 0.6f), new Vector3(w + more, 0f, -l * 0.6f), new Vector3(0f, 0f, l + more), new Vector3(0f, 0f, -l - more) })
                {
                    at = Car.transform.position + Quaternion.Euler(0f, Car.transform.eulerAngles.y, 0f) * o;
                    if (Free(ref at)) return true;
                }
            at = default;
            return false;
        }
        /// <summary>He can stand here: inside the edge, not steep, not a big drop, nothing solid in the way</summary>
        public bool Free(ref Vector3 at)
        {
            if (!Inside.Contains(new Vector2(at.x, at.z))) return false;
            float y = Player.SupportHeight(at.x, at.z), r = Player.Controller.radius + 0.06f, h = Player.Controller.height;
            if (Mathf.Abs(y - Car.transform.position.y) > 1.5f) return false;
            foreach (var d in new[] { Vector3.right, Vector3.forward })
                if (Mathf.Abs(Ground.FirmHeight(at.x + d.x * 0.4f, at.z + d.z * 0.4f) - Ground.FirmHeight(at.x - d.x * 0.4f, at.z - d.z * 0.4f)) > 0.8f) return false;
            at.y = y + 0.06f;
            int n = Physics.OverlapCapsuleNonAlloc(at + Vector3.up * (r + 0.05f), at + Vector3.up * (h - r), r, over, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) if (!over[i].GetComponentInParent<GroundChunks>() && !over[i].transform.IsChildOf(Player.transform)) return false;
            return true;
        }
        static void Lock(bool on)
        {
            Cursor.lockState = on ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !on;
        }

        // ---------------- each frame ----------------
        float mouseT = -99f, widen;
        void Update()
        {
            if (!Ready || !rig.Ready) return;
            if (!Car) MakeCar();
            if (keepT >= 0f && (keepT -= Time.unscaledDeltaTime) < 0f) Presets.Keep(Spec, towOn);
            Chunks.Focus = Riding ? Car.transform.position : Player.transform.position;
            var kb = Keyboard.current;
            var ms = Mouse.current;
            if (kb == null || typing) { if (Riding) Drive(0f, 0f, false); return; }
            if (kb.tabKey.wasPressedThisFrame) ShowPanel(!panel);
            if (kb.eKey.wasPressedThisFrame) { if (Riding) GetOut(); else GetIn(); }
            if (kb.rKey.wasPressedThisFrame && (Riding || Near()))
            {
                Car.Right();
                Tracks.Forget();
                if (Tow != null) Tow.Behind();
            }
            if (kb.tKey.wasPressedThisFrame && (Riding || Near())) { Engine.Switch(!Engine.On); Say(Engine.On ? "engine on" : "engine off: it cools down"); }
            if (!Riding) return;
            float Axis(UnityEngine.InputSystem.Controls.KeyControl up, UnityEngine.InputSystem.Controls.KeyControl down) => (up.isPressed ? 1f : 0f) - (down.isPressed ? 1f : 0f);
            Drive(Axis(kb.wKey, kb.sKey), Axis(kb.dKey, kb.aKey), kb.spaceKey.isPressed);
            if (kb.escapeKey.wasPressedThisFrame) Lock(false);
            if (ms != null)
            {
                if (ms.leftButton.wasPressedThisFrame && !CursorGate.Locked && !panel) Lock(true);
                var d = ms.delta.ReadValue();
                if (CursorGate.Locked && d.sqrMagnitude > 0.2f) { Camera.Look(d); mouseT = Time.time; }
            }
            RideCamera();
        }
        void Drive(float gas, float steer, bool brake)
        {
            Car.Throttle = gas;
            Car.Steer = steer;
            Car.Brake = brake;
        }
        void RideCamera()
        {
            float dt = Time.deltaTime, v = Car.Speed, share = Mathf.Clamp01(Mathf.Abs(v) / Mathf.Max(1f, Spec.topMs));
            widen = Mathf.Lerp(widen, Spec.camWiden * share, 1f - Mathf.Exp(-dt * 3f));
            rideCam.back = Spec.camBack + (Tow != null ? 1.5f : 0f);
            rideCam.up = Spec.camUp;
            rideCam.fov = settings.camera.fov + widen;
            // the mouse looks where it likes; once it is left alone the view comes back behind
            if (Time.time - mouseT < 1.2f || Spec.camSwing <= 0f || Mathf.Abs(v) < 0.8f) return;
            Camera.Yaw = Mathf.LerpAngle(Camera.Yaw, Car.transform.eulerAngles.y, 1f - Mathf.Exp(-dt * Spec.camSwing * Mathf.Clamp01(Mathf.Abs(v) / 3f)));
        }
        /// <summary>Every frame, when all has moved (the gates)</summary>
        public event System.Action FrameDone;
        void LateUpdate()
        {
            if (Chunks && Ready) GroundCost();
        }
        void OnDestroy()
        {
            Font.textureRebuilt -= OnFont;
            if (Home != null) HomeAreas.Remove(Home);
            if (keepT >= 0f && Presets != null) Presets.Keep(Spec, towOn);
        }
    }
}
