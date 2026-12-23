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
        float FirmY(float x, float z) => firmY != null ? firmY(x, z) : SurfaceY(x, z);

        /// <summary>The camera, the walker and the keys, as children of `on` (the scene host's own object)</summary>
        public static PlayerRig Build(GameObject on, PlayerRigSettings s, float cameraFar)
        {
            if (!on || !s) { Debug.LogError("PlayerRig: no object or no PlayerRigSettings"); return null; }
            if (on.GetComponent<PlayerRig>()) { Debug.LogError("PlayerRig: this scene has a player already"); return on.GetComponent<PlayerRig>(); }
            var rig = on.AddComponent<PlayerRig>(); rig.Settings = s;
            var camGo = new GameObject("Camera"); camGo.transform.SetParent(on.transform, false); camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>(); cam.farClipPlane = cameraFar;
            rig.Cam = camGo.AddComponent<FollowCamera>(); rig.Cam.Settings = s.camera; rig.Cam.Clip = s.camClip;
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
            return rig;
        }

        /// <summary>The ground: what the walker stands on, the snow top and the firm ground under it</summary>
        public void World(IGroundQuery ground, Func<float, float, float> surface, Func<float, float, float> firm)
        {
            surfaceY = surface; firmY = firm;
            Player.Ground = ground; Cam.SnowTop = SurfaceY;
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
            Mix = go.AddComponent<MixBody>(); Mix.Bind(MixCopy, Player, Cam, rifleMat); Mix.Ground = SurfaceY;
            Climber = gameObject.AddComponent<MixClimber>(); Climber.S = MixCopy; Climber.Mix = Mix; Climber.Player = Player; Climber.Input = Input; Climber.World = true;
            Climber.ViewYaw = () => Cam.Yaw; Climber.GroundY = SurfaceY; Climber.FirmY = FirmY; Climber.SnowTopY = SurfaceY;
            if (Settings.freeClimb)
            {
                Free = gameObject.AddComponent<FreeClimber>();
                FreeCopy = Instantiate(Settings.freeClimb); FreeCopy.name = Settings.freeClimb.name + " (Play copy)";
                Free.S = FreeCopy; Free.Climber = Climber; Free.Cam = Cam;
            }
        }

        void Update()
        {
            if (seat) Follow();
            if (!Mix) return;
            if (Climber && !seat)
            {
                if (!Climber.Act) Climber.Act = Act;
                if (!Climber.Body) Climber.Body = Body;
                Climber.Tick();
            }
            if (Free && !Free.Body) Free.Body = Body;
            // the right mouse button aims
            var ms = Mouse.current; Mix.Aiming = !seat && Input.enabled && ms != null && ms.rightButton.isPressed;
        }
        void LateUpdate() { if (seat) Follow(); }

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
