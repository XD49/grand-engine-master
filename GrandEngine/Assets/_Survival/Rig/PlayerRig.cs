using System;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.Move;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Rig
{
    // ONE-1 sha 2: the one builder of the player. A scene's host calls Build once, gives the ground with World and stands him
    // in it with Enter. Nothing else may make a player camera, a player walker, the player's input or the player's body.
    //   Build : the camera, the walker (its capsule), the keys
    //   World : the ground he walks and climbs on (may be given again when the world changes)
    //   Enter : puts him at a place; the first time it also makes the body, its climbs and the free climb
    // The move rules (MoveBody, MoveAct) are put on the walker by the scene's MoveRig, as before.
    // It runs before everything at the usual order: the climbs are ticked here, where the scene host ticked them.
    [DefaultExecutionOrder(-1)]
    public sealed class PlayerRig : MonoBehaviour
    {
        public PlayerRigSettings Settings { get; private set; }
        public Walker Player { get; private set; }
        public FollowCamera Cam { get; private set; }
        public WalkerInput Input { get; private set; }
        public MixBody Mix { get; private set; }
        public MixClimber Climber { get; private set; }
        public FreeClimber Free { get; private set; }
        public MixSettings MixCopy { get; private set; }
        public FreeClimbSettings FreeCopy { get; private set; }
        public MoveBody Body => Player ? Player.GetComponent<MoveBody>() : null;
        public MoveAct Act => Player ? Player.GetComponent<MoveAct>() : null;
        /// <summary>The body and its climbs are made (after the first Enter)</summary>
        public bool Embodied => Mix;

        Func<float, float, float> surfaceY, firmY;
        float SurfaceY(float x, float z) => surfaceY != null ? surfaceY(x, z) : 0f;
        // WATER-1: the camera stays over the water, not over the bed; and his feet hang in it (no bed to reach for)
        float TopY(float x, float z) { float y = SurfaceY(x, z); return Player && Player.Ground is IWaterGround g && g.WaterDepth(x, z) > 0f && g.WaterLevel(x, z, out float l) ? Mathf.Max(y, l) : y; }
        // KNEES-1: his feet stand where his body stands. He sinks through the loose snow, and feet set on its top were lifted to 14 cm over his body: his knees stayed bent. Off: as before, on the snow's top
        /// <summary>anim.knee_reach</summary>
        public static bool KneeReach;
        float FeetY(float x, float z) => !Player || !KneeReach && !Player.Swimming ? SurfaceY(x, z) : Player.Swimming ? Player.transform.position.y : Player.SupportHeight(x, z);
        float FirmY(float x, float z) => firmY != null ? firmY(x, z) : SurfaceY(x, z);

        /// <summary>The camera, the walker and the keys, as children of `on` (the scene host's own object)</summary>
        /// <summary>A collider that follows him without being his child (the hold's body keep-out): the climbs and the hands-full rule do not take it for the world</summary>
        public void NotTheWorld(Collider c) { if (c) LedgeFind.Skip.Add(c); }
        public static PlayerRig Build(GameObject on, PlayerRigSettings s, float cameraFar)
        {
            LedgeFind.Skip.Clear();
            if (!on || !s) { Debug.LogError("PlayerRig: no object or no PlayerRigSettings"); return null; }
            if (on.GetComponent<PlayerRig>()) { Debug.LogError("PlayerRig: this scene has a player already"); return on.GetComponent<PlayerRig>(); }
            var rig = on.AddComponent<PlayerRig>(); rig.Settings = s; MixSettings.Source = s.mix;
            var camGo = new GameObject("Camera"); camGo.transform.SetParent(on.transform, false); camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>(); cam.farClipPlane = cameraFar;
            rig.Cam = camGo.AddComponent<FollowCamera>(); rig.Cam.Settings = s.camera; rig.Cam.Clip = s.camClip; rig.Cam.AimFromView = true;
            camGo.AddComponent<AudioListener>();

            var body = new GameObject("Player"); body.transform.SetParent(on.transform, false);
            body.AddComponent<CharacterController>();
            rig.Player = body.AddComponent<Walker>(); rig.Player.Settings = s.walker; rig.Player.ApplyBody();
            var shape = GameObject.CreatePrimitive(PrimitiveType.Capsule); shape.name = "Body";
            Destroy(shape.GetComponent<Collider>()); shape.transform.SetParent(body.transform, false);
            shape.transform.localPosition = new Vector3(0f, s.walker.height * 0.5f, 0f);
            shape.transform.localScale = new Vector3(s.walker.radius * 2f, s.walker.height * 0.5f, s.walker.radius * 2f);
            if (s.bodyMaterial) shape.GetComponent<Renderer>().sharedMaterial = s.bodyMaterial;
            if (s.mix && s.mix.body) shape.GetComponent<Renderer>().enabled = false; // the mannequin stands in it
            rig.Cam.Target = rig.Player;
            rig.Input = on.AddComponent<WalkerInput>(); rig.Input.Walker = rig.Player; rig.Input.Cam = rig.Cam;
            Players.Add(Players.LocalId, rig.Player, new PlayerView { Cam = rig.Cam, Keys = rig.Input });
            return rig;
        }

        /// <summary>The ground: what the walker stands on, the snow top and the firm ground under it</summary>
        public void World(IGroundQuery ground, Func<float, float, float> surface, Func<float, float, float> firm)
        {
            surfaceY = surface; firmY = firm;
            Player.Ground = ground; Cam.SnowTop = TopY; Player.CanSwim = ground is IWaterGround;
        }

        /// <summary>He stands at `place`, facing `yaw`. The first time, his body, its climbs and the free climb are made here</summary>
        public void Enter(Vector3 place, float yaw)
        {
            Player.Place(place, yaw); Cam.ResetView(yaw);
            var b = Body; if (b) b.ResetStamina();
            if (Mix || !Settings.mix || !Settings.mix.body) return;
            // the player's real body and its climbs (one driver: MixClimber), on the real ground
            MixCopy = Instantiate(Settings.mix); MixCopy.name = Settings.mix.name + " (Play copy)";
            var go = Instantiate(Settings.mix.body, Player.transform, false); go.name = "Mannequin_v03";
            var rifleMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "MixRifleProxy" }; rifleMat.SetColor("_BaseColor", Settings.rifleProxy);
            Mix = go.AddComponent<MixBody>(); Mix.Bind(MixCopy, Player, Cam, rifleMat); Mix.Ground = FeetY; Mix.KneeReach = () => KneeReach;
            Climber = gameObject.AddComponent<MixClimber>(); Climber.S = MixCopy; Climber.Mix = Mix; Climber.Player = Player; Climber.Input = Input; Climber.World = true;
            Climber.ViewYaw = () => Cam.Yaw; Climber.GroundY = SurfaceY; Climber.FirmY = FirmY; Climber.SnowTopY = SurfaceY;
            if (Settings.freeClimb)
            {
                Free = gameObject.AddComponent<FreeClimber>();
                FreeCopy = Instantiate(Settings.freeClimb); FreeCopy.name = Settings.freeClimb.name + " (Play copy)";
                Free.S = FreeCopy; Free.Climber = Climber; Free.Cam = Cam;
            }
            HeadLamp.Begin(this); // HEADLAMP-1: only with gear.head_lamp on
            Snowshoes.Begin(this); // FOREST-ITEMS-A: only with gear.snowshoes on
            BodyLook.Begin(Player.GetComponent<PlayerHandle>().Id, go, GetComponent<HeadLamp>()); // SUIT-IN-1: only with body.suit on
        }

        void Update()
        {
            if (seat) Follow();
            if (!Mix) return;
            bool full = !string.IsNullOrEmpty(HandsFull) && !seat, swims = Player.Swimming && !seat, noClimb = full || swims; // WATER-1: from the water only the way out over an edge (MoveAct)
            if (swims) Mix.HandsW = 0f;
            if (Climber && !seat)
            {
                if (!Climber.Act) Climber.Act = Act;
                if (!Climber.Body) Climber.Body = Body;
                if (!(noClimb && !Mix.Climbing && !Mix.ClimbExiting)) Climber.Tick(); else Climber.LetGo(); // hands full: no climb begins (one he is on goes on to its end)
            }
            if (Free && !Free.Body) Free.Body = Body;
            if (Free && !seat)
            {   // only the switch this rule threw is thrown back (a gate or a ride may hold the free climb off for its own reasons)
                if (noClimb && Free.enabled && !Free.OnWall) { Free.enabled = false; fullOff = true; }
                else if (!noClimb && fullOff) { Free.enabled = true; fullOff = false; }
                // STEP-OVER-1: loaded, the climb is off, the slow walk up a steep solid is not
                if (noClimb && !Free.enabled) Free.SteepWalkStep();
            }
            if (full) FullAsked(); else fullT = 0f;
            // the right mouse button aims
            var ms = Mouse.current; Mix.Aiming = !seat && Input.enabled && (AimWhen != null ? AimWhen() : ms != null && ms.rightButton.isPressed);
        }
        void LateUpdate() { if (seat) Follow(); }
        /// <summary>The scene's own aim rule (the world: only with the rifle in his hands, by the gun's own right-mouse rule); null = the right mouse button</summary>
        [NonSerialized] public Func<bool> AimWhen;

        // ---------------- hands full (ONE-1 sha 3: wood in his arms, a log dragged, the sledge's rope) ----------------
        /// <summary>Not empty: his hands are full, so no climb begins, and this short line is the answer when he tries one. The scene's carry rules set it every frame and clear it when his hands are free</summary>
        [NonSerialized] public string HandsFull;
        /// <summary>Times he tried a climb with his hands full (Space at a wall or a steep face, or walking into one)</summary>
        public int FullRefusals { get; private set; }
        /// <summary>Gates: why the last frame with full hands did or did not refuse</summary>
        [NonSerialized] public string FullWhy;
        /// <summary>The line to show, once for each try (the scene's own top line says it)</summary>
        public event Action<string> Refused;
        bool fullOff; float fullT, fullSaidT = -9f; readonly RaycastHit[] fullHits = new RaycastHit[8];
        void FullAsked()
        {
            if (!Player.Grounded || Mix.Climbing || (Free && Free.OnWall)) { fullT = 0f; FullWhy = $"grounded {Player.Grounded}, climbing {Mix.Climbing}"; return; }
            var kb = Keyboard.current; bool keys = Input.enabled && kb != null; bool space = keys && kb.spaceKey.wasPressedThisFrame;
            var mv = Player.Move; bool pushing = mv.sqrMagnitude > 0.25f;
            var fwd = Quaternion.Euler(0f, Cam.Yaw, 0f) * (pushing ? new Vector3(mv.x, 0f, mv.y).normalized : Vector3.forward);
            var at = Player.transform.position; const float reach = 0.7f;
            float rise = FirmY(at.x + fwd.x * reach, at.z + fwd.z * reach) - Mathf.Min(at.y, FirmY(at.x, at.z)); // firm ground to firm ground: he may stand on snow that lies on it
            bool face = rise > reach * Mathf.Tan((Settings.move ? Settings.move.climb.handsFromDeg : 42f) * Mathf.Deg2Rad);
            float fromDeg = Settings.move ? Settings.move.climb.handsFromDeg : 42f;
            // the face he stands on already, or the one a step ahead (lanes and rocks are colliders: read what is really there)
            if (!face) face = SteepAt(at + Vector3.up * 0.6f, 1.6f, fromDeg) || SteepAt(at + fwd * reach + Vector3.up * 1.6f, 2.4f, fromDeg);
            if (!face)
            {   // a wall or a block in front of his chest; what he carries (it has a body of its own) is not a wall
                int n = Physics.RaycastNonAlloc(at + Vector3.up * 1.0f, fwd, fullHits, 1.3f, // (a log across his arms keeps him this far off a wall)
                     ~0, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < n && !face; i++) face = Vector3.Angle(fullHits[i].normal, Vector3.up) >= fromDeg /* STEP-OVER-1: a slope he walks up is no wall */ && !fullHits[i].rigidbody && !LedgeFind.Skip.Contains(fullHits[i].collider) && !fullHits[i].collider.transform.IsChildOf(transform) && !fullHits[i].collider.transform.IsChildOf(Player.transform);
            }
            FullWhy = $"face {face} (rise {rise:0.00} m), pushing {pushing}, space {space}, held {fullT:0.00} s";
            if (!face) { fullT = 0f; return; }
            fullT = pushing ? fullT + Time.deltaTime : 0f;
            if (!(space || fullT > 0.35f) || Time.time - fullSaidT < 2f) return;
            fullSaidT = Time.time; fullT = 0f; FullRefusals++; Refused?.Invoke(HandsFull);
        }

        bool SteepAt(Vector3 from, float len, float fromDeg)
        {   // the nearest thing under this point that is ground (not what he carries, not himself): is it a climb by its angle?
            int n = Physics.RaycastNonAlloc(from, Vector3.down, fullHits, len, ~0, QueryTriggerInteraction.Ignore); float best = float.MaxValue; bool steep = false;
            for (int i = 0; i < n; i++)
            {
                var h = fullHits[i]; if (h.rigidbody || LedgeFind.Skip.Contains(h.collider) || h.collider.transform.IsChildOf(transform) || h.collider.transform.IsChildOf(Player.transform) || h.distance >= best) continue;
                best = h.distance; steep = Vector3.Angle(h.normal, Vector3.up) >= fromDeg;
            }
            return steep;
        }

        // ---------------- riding (VEH-1: what a vehicle asks of the one body) ----------------
        Transform seat; bool inputWas, actWas, freeWas, faceAimWas; Func<float, float, float> groundWas;
        public bool Riding => seat;
        /// <summary>"straddle" or "sit". No sitting clips exist yet: he is carried as he stands</summary>
        public string RidePose { get; private set; } = "";
        /// <summary>False while he rides: the gun and the pack read it and keep their keys off</summary>
        public bool KeysOn => !seat;

        /// <summary>He sits in `at` and follows it; walking, climbing and the aim are off</summary>
        public void Ride(Transform at, string pose)
        {
            if (!at || seat) return;
            if (Free && Free.OnWall) Free.LetGo("he gets in");
            seat = at; RidePose = pose ?? "";
            inputWas = Input.enabled; Input.enabled = false;
            Player.Move = Vector2.zero; Player.Sprint = false; Player.SprintShare = 0f; Player.Held = true; Player.Controller.enabled = false;
            var act = Act; actWas = act && act.enabled; if (act) act.enabled = false;
            freeWas = Free && Free.enabled; if (Free) Free.enabled = false;
            if (Mix) { groundWas = Mix.Ground; faceAimWas = Mix.FaceAim; Mix.FaceAim = false; Mix.Aiming = false; Mix.Ground = (x, z) => seat ? seat.position.y : SurfaceY(x, z); }
            Follow();
        }
        /// <summary>He stands at `place`, facing `yaw`, and has his keys back</summary>
        public void EndRide(Vector3 place, float yaw)
        {
            if (!seat) return;
            seat = null; RidePose = "";
            if (Mix) { Mix.Ground = groundWas; Mix.FaceAim = faceAimWas; }
            Player.Held = false;
            var act = Act; if (act) act.enabled = actWas;
            if (Free) Free.enabled = freeWas;
            Player.Teleport(place, yaw); // it turns his controller on again
            Input.enabled = inputWas;
        }
        void Follow()
        {
            float yaw = seat.eulerAngles.y;
            Player.transform.SetPositionAndRotation(seat.position, Quaternion.Euler(0f, yaw, 0f));
            Player.Yaw = yaw;
        }
    }
}
