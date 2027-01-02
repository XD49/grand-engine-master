using System;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop.GunPlay;
using GE.Survival.Rig;
using GE.Survival.Terrain;
using GE.Survival.Move;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop
{
    // ONE-1 / SLEEPER-1 (Lead 12-24): the one player (PlayerRig: the new body, its climbs, its crouch) in the one world
    // (Survival_Loop, so the crash world too). ONE switch, off by default: ForceOn (a gate), PlayOn (the start line, this Play
    // only) or -onePlayer on the command line. Off: TerrainOne builds its own camera, walker and keys and the old body
    // (ColdMannequin) stands in it, as before. On: the rig builds them, the old body's object is switched off before its Start,
    // Left Ctrl crouches (fight.leap off: only with no direction held, with one it is the dive), and the world's rifle (LoopGun,
    // handed over by the crash world) rides on the body's own rifle: in his hands, on his back, and the reach between.
    [DefaultExecutionOrder(2000)]
    public sealed class WorldPlayer : MonoBehaviour
    {
        public static bool ForceOn, PlayOn;
        public static bool SwitchedOn => ForceOn || PlayOn || Array.IndexOf(Environment.GetCommandLineArgs(), "-onePlayer") >= 0;
        public static WorldPlayer I { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { I = null; TerrainOne.PlayerMaker = null; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void Install() { TerrainOne.PlayerMaker = Make; }

        static (FollowCamera, Walker) Make(GameObject on)
        {
            if (!SwitchedOn) return default;
            var s = PlayerRigSettings.Load();
            if (!s) { Debug.LogError("ONE player: no PlayerRigSettings asset; this world builds its own player"); return default; }
            var rig = PlayerRig.Build(on, s, 1000f); if (!rig) return default;
            int old = 0; foreach (var m in FindObjectsByType<ColdMannequin>(FindObjectsInactive.Include, FindObjectsSortMode.None)) { m.gameObject.SetActive(false); old++; } // before its Start: no second body is made
            var w = on.AddComponent<WorldPlayer>(); w.Rig = rig; w.T = on.GetComponent<TerrainOne>(); I = w; on.AddComponent<WorldFeet>(); // FOOT-PRINTS-1: his feet press their prints (the old body's did, and it is switched off)
            Debug.Log($"ONE player: the PlayerRig is this world's player ({old} old body switched off)");
            return (rig.Cam, rig.Player);
        }

        public PlayerRig Rig { get; private set; }
        public TerrainOne T { get; private set; }
        public LoopGun Gun { get; private set; }
        /// <summary>The rifle is his and in his hands (not on his back, not put away for the bar)</summary>
        public bool RifleOut { get; private set; }
        public int CrouchToggles { get; private set; }
        int builds = -1; float gunLook, gripLook; LoopGrip grip; Renderer[] proxy;

        void Update()
        {
            if (!T || !T.Ready || !Rig) return;
            if (builds != T.Builds)
            {   // a fresh land: the same walker, the new ground
                builds = T.Builds; Rig.World(Rig.Player.Ground, (x, z) => T.Ground.SurfaceHeight(x, z), (x, z) => T.Ground.FirmHeight(x, z));
                if (!Rig.Mix) { var p = Rig.Player.transform; Rig.Enter(p.position, p.eulerAngles.y); Rig.AimWhen = () => RifleOut && Gun.Aiming; }
            }
            var mix = Rig.Mix; if (!mix) return;
            if (!Gun && Time.time >= gunLook) { gunLook = Time.time + 0.5f; Gun = FindAnyObjectByType<LoopGun>(); }
            bool owns = Gun && Gun.Ready && Gun.FrameNow == GunFrame.Rifle;
            RifleOut = owns && Gun.enabled && !mix.Dead;
            // no rifle in his hands: it stays on his back and his arms hang (the body's own rule, as after a climb); in his hands it comes round in one reach
            mix.RifleOn = true; if (!RifleOut) mix.StowKeepUntil = Mathf.Max(mix.StowKeepUntil, Time.time + 0.3f);
            if (!grip && Time.time >= gripLook) { gripLook = Time.time + 0.5f; grip = FindAnyObjectByType<LoopGrip>(); }
            mix.HandHolds = grip && (grip.HandW > 0.01f || !string.IsNullOrEmpty(grip.WoodPose)) || ShovelTool.InHand; // WALK-UNARMED-1: what he carries stays carried as before

            var kb = Keyboard.current; bool keys = kb != null && Rig.Input && Rig.Input.enabled;
            bool onFeet = Rig.Player.Grounded && !Rig.Player.Swimming && !mix.Climbing && !mix.ClimbExiting && !(Rig.Free && Rig.Free.OnWall) && !mix.Dead;
            if (keys && onFeet && kb.leftCtrlKey.wasPressedThisFrame && (MoveAct.LeapOn ? !MoveAct.Busy : Rig.Player.Move.sqrMagnitude < 0.04f)) /* FIGHT-LEAP-1: Ctrl is the crouch, moving or not */ { mix.Crouched = !mix.Crouched; CrouchToggles++; }
            if (mix.Crouched && (Rig.Player.Swimming || mix.Climbing || mix.Dead || (Rig.Free && Rig.Free.OnWall) || (keys && kb.spaceKey.wasPressedThisFrame))) mix.Crouched = false; // a jump or a climb: he stands
        }

        void LateUpdate()
        {   // after the body (200) and the gun (1000): the gun's own rifle model lies where the body holds its rifle
            var mix = Rig ? Rig.Mix : null; if (!mix || !mix.Rifle) return;
            if (proxy == null) proxy = mix.Rifle.GetComponentsInChildren<Renderer>(true);
            foreach (var r in proxy) if (r && r.enabled) r.enabled = false; // the grey stand-in is never seen in the world
            if (!Gun || !Gun.Ready || Gun.FrameNow != GunFrame.Rifle) return;
            var held = Gun.Held; if (!held) return;
            if (!held.gameObject.activeSelf) held.gameObject.SetActive(true); // put away for the bar or for wood: seen on his back
            held.SetPositionAndRotation(mix.Rifle.position, mix.Rifle.rotation);
        }
    }
}
