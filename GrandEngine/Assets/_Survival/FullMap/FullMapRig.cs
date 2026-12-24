using System;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Hud;
using GE.Survival.Loop;
using GE.Survival.Loop.GunPlay;
using GE.Survival.Move;
using GE.Survival.One;
using GE.Survival.Rig;
using GE.Survival.Snow;
using GE.Survival.Swarm;
using GE.Survival.Terrain;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace GE.Survival.FullMap
{
    // The full map (BUILD-RADAR-4): M raises it over the whole screen, he stands still, the game goes on. This part: the keys, holding him still, hits, and what is remembered.
    // It runs before everything that reads keys, so the key that raises or drops the map is not read by the walk or the gun in the same frame.
    [DefaultExecutionOrder(-5000)]
    public sealed class FullMapRig : MonoBehaviour
    {
        public static bool ForceOn, PlayOn;
        public static FullMapRig I { get; private set; }
        /// <summary>A gate's own file, so that no run writes over the player's</summary>
        public static string SavePath;
        static bool hooked;
        public static bool SwitchedOn(FullMapSettings s) => s && (s.on || ForceOn || PlayOn || Array.IndexOf(Environment.GetCommandLineArgs(), "-fullMap") >= 0);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Clear()
        {
            hooked = false;
            I = null;
            SavePath = null;
            FullMapView.HoldShown = false;
            LoopHaul.StandStill = false;
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (!hooked)
            {
                hooked = true;
                SceneManager.sceneLoaded += (s, m) => Attach();
            }
            Attach();
        }
        static void Attach()
        {
            if (I) return;
            var bag = FindAnyObjectByType<LoopInventory>();
            if (!bag) return;
            var s = FullMapSettings.Load();
            if (!SwitchedOn(s)) return;
            var r = new GameObject("Full map").AddComponent<FullMapRig>();
            r.S = s;
            r.gameObject.AddComponent<FullMapView>().Rig = r;
        }

        public enum Now { Down, Rising, Up, Dropping }
        public Now State { get; private set; }
        public bool IsUp => State != Now.Down;
        /// <summary>0 down, 1 up</summary>
        public float Raised { get; private set; }
        public FullMapSettings S;
        public readonly FullMapMemory Memory = new FullMapMemory();
        public FullMapSettings.Radar Radar
        {
            get => Memory.Radar >= 0 ? (FullMapSettings.Radar)Memory.Radar : S.radar;
            set => Memory.Radar = (int)value;
        }
        public float ReachM => FullMapSettings.ReachOf(Radar);

        // read-outs (gates)
        public int Opens, Drops, Hits, Refusals;
        public string LastWhy = "";

        public OneRig One { get; private set; }
        public WoodFireRig Fire { get; private set; }
        public LoopGun Gun { get; private set; }
        LoopRig loop;
        LoopHaul haul;
        WalkerInput input;
        PlayerRig rig;
        KnockDown knock;
        MoveAct act;
        GroundData ground;
        TerrainOne terrain;
        float lookT, walkT, findT;
        int builds = -1;
        bool loadNext;

        public Walker Him => One && One.Valley != null ? One.Valley.Player : null;
        public GroundData Ground => One && One.Valley != null ? One.Valley.Ground : null;

        /// <summary>The land beyond the fine ground round him</summary>
        public float FarHeight(float x, float z) => terrain && terrain.Gen != null ? terrain.Gen.Height(x, z) : float.NaN;

        void Awake() => I = this;
        void OnDestroy()
        {
            Hook(null);
            if (IsUp) LetGo(false);
            if (I == this) I = null;
        }

        void Look()
        {
            if (Time.unscaledTime < lookT) return;
            lookT = Time.unscaledTime + 1f;
            if (!One) One = FindAnyObjectByType<OneRig>();
            if (!Fire) Fire = FindAnyObjectByType<WoodFireRig>();
            if (!Gun) Gun = FindAnyObjectByType<LoopGun>();
            if (!loop) loop = FindAnyObjectByType<LoopRig>();
            if (!haul) haul = FindAnyObjectByType<LoopHaul>();
            if (!terrain) terrain = FindAnyObjectByType<TerrainOne>();
            rig = WorldPlayer.I ? WorldPlayer.I.Rig : null;
            input = rig ? rig.Input : FindAnyObjectByType<WalkerInput>();
            var him = Him;
            if (!him) return;
            knock = him.GetComponent<KnockDown>();
            act = him.GetComponent<MoveAct>();
        }

        void Hook(GroundData g)
        {
            if (g == ground) return;
            if (ground != null)
            {
                ground.Saving -= Save;
                ground.Reloading -= LoadSoon;
            }
            ground = g;
            if (ground == null) return;
            ground.Saving += Save;
            ground.Reloading += LoadSoon;
        }
        static string File => SavePath ?? OneSave.Path + ".map";
        void Save() => Memory.Write(File);
        void LoadSoon() => loadNext = true;

        void Update()
        {
            Look();
            if (!One || !One.Ready || !Him) return;
            Hook(Ground);
            if (terrain && terrain.Builds != builds)
            {
                // another land: nothing of the old one holds
                if (builds >= 0) Memory.Clear();
                builds = terrain.Builds;
            }
            if (loadNext)
            {
                loadNext = false;
                Memory.Read(File);
            }
            Remember();
            Keys();
            Move();
        }

        // ---- what he learns by being there, map up or down ----
        void Remember()
        {
            var me = Him.transform.position;
            if (Time.time >= walkT)
            {
                walkT = Time.time + .25f;
                Memory.Walk(me);
            }
            if (Time.time < findT) return;
            findT = Time.time + .3f;
            foreach (var s in SwarmSleeper.All)
                if (s && !s.Taken && !Memory.IsFound(s.transform.position) && Sees(s, me)) Memory.Found.Add(s.transform.position);
        }
        bool Sees(SwarmSleeper s, Vector3 me)
        {
            // the map hides the world: he finds nothing while it is up
            if (IsUp || FullMapMemory.Flat(s.transform.position - me) > S.findM) return false;
            var cam = One.Valley.Camera ? One.Valley.Camera.Cam : Camera.main;
            if (!cam) return false;
            var at = s.CorePos;
            var on = cam.WorldToViewportPoint(at);
            if (on.z < 0f || on.x < 0f || on.x > 1f || on.y < 0f || on.y > 1f) return false;
            var from = cam.transform.position;
            foreach (var h in Physics.RaycastAll(from, at - from, Vector3.Distance(from, at), ~0, QueryTriggerInteraction.Ignore))
                if (!h.transform.IsChildOf(s.transform) && !h.transform.IsChildOf(Him.transform) && Vector3.Distance(h.point, at) > 2f) return false;
            return true;
        }

        // ---- keys ----
        static readonly Key[] acting =
        {
            Key.W, Key.A, Key.S, Key.D, Key.Space, Key.LeftCtrl, Key.LeftShift, Key.RightShift, Key.R, Key.Escape, Key.Tab,
            Key.F, Key.Q, Key.G, Key.C, Key.E, Key.B, Key.U, Key.K,
            Key.Digit0, Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9
        };
        enum After { None, Space, Ctrl, Reload, Shoot }
        After after;

        void Keys()
        {
            var kb = Keyboard.current;
            if (kb == null) return;
            bool alt = kb.leftAltKey.isPressed || kb.rightAltKey.isPressed, m = kb.mKey.wasPressedThisFrame && !alt;
            if (State == Now.Down || State == Now.Dropping)
            {
                if (m) Raise();
                return;
            }
            if (m)
            {
                Drop("M");
                return;
            }
            var ms = Mouse.current;
            if (ms != null && (ms.leftButton.wasPressedThisFrame || ms.rightButton.wasPressedThisFrame))
            {
                after = ms.leftButton.wasPressedThisFrame ? After.Shoot : After.None;
                Drop("mouse button");
                return;
            }
            if (alt) return;
            foreach (var k in acting)
            {
                if (!kb[k].wasPressedThisFrame) continue;
                after = k == Key.Space ? After.Space : k == Key.LeftCtrl ? After.Ctrl : k == Key.R ? After.Reload : After.None;
                Drop(k.ToString());
                return;
            }
        }

        /// <summary>Why he cannot raise it now; empty: he can</summary>
        public string Cannot()
        {
            if (loop && loop.RunOver) return "the run is over";
            if (MoveAct.Busy || (knock && knock.Down)) return "he is down or busy";
            if (!Him.Grounded) return "he is in the air";
            if (rig)
            {
                var mix = rig.Mix;
                if (rig.Riding) return "he rides";
                if (mix && (mix.Dead || mix.Climbing || mix.ClimbExiting || mix.Falling)) return "he climbs or falls";
                if (rig.Free && rig.Free.OnWall) return "he is on a wall";
            }
            // set aside by someone else (a panel): the haul's own is known, it stands still when told
            if (State == Now.Down && input && !input.enabled && !(haul && haul.NoRun)) return "his keys are taken";
            return "";
        }
        public void Raise()
        {
            string why = Cannot();
            if (why != "")
            {
                Refusals++;
                LastWhy = why;
                LoopSound.Play(LoopSound.Refused, Him.transform.position + Vector3.up);
                return;
            }
            if (State == Now.Down) Hold();
            after = After.None;
            State = Now.Rising;
            Opens++;
            LastWhy = "";
            LoopSound.Play("map_up", Him.transform.position + Vector3.up);
        }
        public void Drop(string why)
        {
            if (State != Now.Rising && State != Now.Up) return;
            State = Now.Dropping;
            Drops++;
            LastWhy = why;
            LoopSound.Play("map_down", Him.transform.position + Vector3.up);
        }
        void Move()
        {
            if (State == Now.Down) return;
            if (loop && loop.RunOver || rig && rig.Mix && rig.Mix.Dead)
            {
                LastWhy = "he is dead";
                Gone();
                return;
            }
            Raised = Mathf.MoveTowards(Raised, State == Now.Dropping ? 0f : 1f, Time.deltaTime / Mathf.Max(.01f, S.moveS));
            if (State == Now.Rising && Raised >= 1f) State = Now.Up;
            if (State == Now.Dropping && Raised <= 0f)
            {
                State = Now.Down;
                LetGo(true);
                return;
            }
            Still();
        }

        // ---- he stands still while it is up; the world does not ----
        bool ownInput, actWas, ownAct;
        Func<bool> triggerWas, triggerMine;
        void Hold()
        {
            LoopHaul.StandStill = true;
            ownInput = input && input.enabled;
            if (ownInput)
            {
                // its OnDisable frees the mouse
                bool locked = Cursor.lockState == CursorLockMode.Locked;
                input.enabled = false;
                if (locked)
                {
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                }
            }
            ownAct = act;
            if (act)
            {
                actWas = act.InputOn;
                act.InputOn = false;
            }
            triggerWas = LoopGun.TriggerTaken;
            triggerMine = () => IsUp || (triggerWas != null && triggerWas());
            LoopGun.TriggerTaken = triggerMine;
            CountHits();
            Still();
        }
        void Still()
        {
            Him.Move = Vector2.zero;
            Him.Sprint = false;
        }
        void LetGo(bool act2)
        {
            LoopHaul.StandStill = false;
            if (ownInput && input) input.enabled = true;
            ownInput = false;
            if (ownAct && act) act.InputOn = actWas;
            ownAct = false;
            if (LoopGun.TriggerTaken == triggerMine) LoopGun.TriggerTaken = triggerWas;
            if (act2) Then();
            after = After.None;
        }
        // keys that count only when they go down: he held one through the drop, so it is done now
        void Then()
        {
            var kb = Keyboard.current;
            var ms = Mouse.current;
            if (kb == null || Cannot() != "") return;
            var d = Vector2.zero;
            if (kb.wKey.isPressed) d.y += 1f;
            if (kb.sKey.isPressed) d.y -= 1f;
            if (kb.dKey.isPressed) d.x += 1f;
            if (kb.aKey.isPressed) d.x -= 1f;
            var way = Quaternion.Euler(0f, Him.Yaw, 0f) * new Vector3(d.x, 0f, d.y).normalized;
            switch (after)
            {
                case After.Space when kb.spaceKey.isPressed:
                    if (rig && rig.Mix) rig.Mix.Crouched = false;
                    if (rig && rig.Climber) rig.Climber.Key(way);
                    else if (act) act.Space();
                    break;
                case After.Ctrl when kb.leftCtrlKey.isPressed:
                    if (d != Vector2.zero && act) act.Dive(way, "Left Ctrl");
                    else if (rig && rig.Mix) rig.Mix.Crouched = !rig.Mix.Crouched;
                    break;
                case After.Reload when kb.rKey.isPressed:
                    if (GunFree) LoopGun.GateReload = true;
                    break;
                case After.Shoot when ms != null && ms.leftButton.isPressed:
                    if (GunFree && CursorGate.Locked) LoopGun.GateTrigger = true;
                    break;
            }
        }
        bool GunFree => Gun && Gun.Ready && Gun.enabled && (LoopGun.TriggerTaken == null || !LoopGun.TriggerTaken());

        // ---- a hit knocks it out of his hands. Not health: the cold takes that too ----
        int bites, charges;
        float gunHp;
        int Charges()
        {
            int n = 0;
            foreach (var b in SwarmBreaker.All) if (b) n += b.PlayerHits;
            return n;
        }
        void CountHits()
        {
            bites = SwarmLife.I ? SwarmLife.I.Bites : 0;
            charges = Charges();
            gunHp = Gun ? Gun.Hp : 0f;
        }
        /// <summary>After everything that can hurt him has run this frame</summary>
        public void AfterTheFrame()
        {
            if (!IsUp) return;
            int b = bites, c = charges;
            float h = gunHp;
            CountHits();
            string by = bites > b ? "a bite" : charges > c ? "a charger" : Gun && gunHp < h - .01f ? "a blast" : knock && knock.Down ? "knocked down" : "";
            if (by == "") return;
            Hits++;
            LastWhy = by;
            LoopSound.Play("map_hit", Him.transform.position + Vector3.up);
            Gone();
        }
        void Gone()
        {
            State = Now.Down;
            Raised = 0f;
            LetGo(false);
        }
    }
}
