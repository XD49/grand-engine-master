using System;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
using GE.Survival.Inventory;
using GE.Survival.Loop;
using GE.Survival.Loop.GunPlay;
using GE.Survival.One;
using GE.Survival.Rig;
using GE.Survival.Shepherd.Room;
using GE.Survival.Terrain;
using GE.Survival.WatchBeam;
using GE.Survival.WatchGaze;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[assembly: SheetRowsFrom(typeof(RoomSheetRows))]

namespace GE.Survival.Shepherd.Room
{
    static class RoomSheetRows { static void Rows() => SheetRows.SwStatic("shepherd.room", () => ShepherdRoom.On, v => ShepherdRoom.On = v); }

    // SHEPHERD-FIGHT-1 (the director 1 Jan: "I agree sheperd fight need playable first"): a room with ONE Crane and its rollers.
    // The playground standard: the one world minus the world: the same body, keys, rifle, pack, snow and cold code, on a levelled piece of land, with no
    // crash site, no Watcher and no raid. Only in its own scene (Survival_ShepherdRoom) and only with shepherd.room on.
    // The room holds: a hide wall, a wooden and an iron block to stand on, an ammo box, noon, full warmth. The fight itself is ShepherdDriver's.
    [DefaultExecutionOrder(-400)]
    public sealed class ShepherdRoom : MonoBehaviour
    {
        public const string SceneName = "Survival_ShepherdRoom"; const float FlatM = 120f, RimM = 30f;
        /// <summary>shepherd.room, OFF</summary>
        public static bool On; public static bool ForceOn; public static ShepherdRoom I { get; private set; }
        static bool Here() { if (ForceOn) return true; if (!On) return false; if (!Application.isEditor) return SceneManager.sceneCountInBuildSettings > 0 && SceneUtility.GetScenePathByBuildIndex(0).Contains(SceneName); return SceneManager.GetActiveScene().name == SceneName; }
        static readonly Action<TerrainGen, Vector3> flat = Level; static readonly Func<string> flatKey = () => "shepherd room";
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { I = null; LandStamps.Makers.Remove(flat); LandStamps.Keys.Remove(flatKey); }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)] static void WorldOff() { if (!Here()) return; CrashWatchRig.PlayOn = false; WatchBeamRig.ForceOn = true; /* its lamp's cone (LampBeam) */ GazeRig.ForceOn = false; WorldPlayer.PlayOn = true; } // the world's big rigs stay out
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void Hook() { if (!Here()) return; WorldOff(); if (!LandStamps.Makers.Contains(flat)) { LandStamps.Makers.Add(flat); LandStamps.Keys.Add(flatKey); } }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Begin() { if (Here() && !I) new GameObject("Shepherd room (SHEPHERD-FIGHT-1)").AddComponent<ShepherdRoom>(); }
        static void Level(TerrainGen g, Vector3 start) { var c = new Vector2(start.x, start.z); float h = g.Height(c.x, c.y); g.Stamps.Add(new LandStamp { Name = "shepherd room", Mode = LandStampMode.Level, A = c, B = c, HalfWidth = FlatM, Rim = RimM, LevelA = h, LevelB = h }); Rough(g, start, h); }
        // A ROUGH STRIP 60 m east of the start, 52 m long south to north: humps and hollows, then a rock step of 1 m (and one of 1.6 m beside it), then a ridge of 30 degrees. The Shepherd can be sent over it (a check does)
        public static Vector3 RoughAt { get; private set; }
        static void Rough(TerrainGen g, Vector3 start, float h)
        {
            RoughAt = new Vector3(start.x + 60f, h, start.z); void Hump(float x, float z, float half, float rim, float up) { var c = new Vector2(RoughAt.x + x, RoughAt.z + z); g.Stamps.Add(new LandStamp { Name = "rough", Mode = LandStampMode.Add, A = c, B = c, HalfWidth = half, Rim = rim, Depth = up, DepthB = up }); }
            Hump(-2f, -22f, 0.8f, 3f, 0.7f); Hump(1.5f, -19f, 0.8f, 2.6f, -0.6f); Hump(-0.5f, -15.5f, 1f, 3f, 0.9f); Hump(-4f, -17f, 0.8f, 2.5f, 0.5f); Hump(3.5f, -14f, 0.8f, 3f, -0.5f); Hump(3f, -23f, 0.8f, 3f, 0.6f); Hump(-3f, -12f, 0.6f, 2.5f, -0.4f);
            g.Stamps.Add(new LandStamp { Name = "rough ridge", Mode = LandStampMode.Add, A = new Vector2(RoughAt.x - 12f, RoughAt.z + 15f), B = new Vector2(RoughAt.x + 12f, RoughAt.z + 15f), HalfWidth = 1.5f, Rim = 8f, Depth = 3.1f, DepthB = 3.1f });
        }
        void Rock(string name, Vector3 off, Vector3 size)
        {
            var at = RoughAt + off; at.y = T.Ground.SurfaceHeight(at.x, at.z); var r = new GameObject(name); r.transform.SetParent(things.transform, false); r.transform.position = at + Vector3.up * (size.y - 1f); r.transform.localScale = new Vector3(size.x, 2f, size.z); r.AddComponent<MeshFilter>().sharedMesh = FightBits.Cube; r.AddComponent<MeshRenderer>().sharedMaterial = FightBits.Mat("rock", new Color(0.3f, 0.3f, 0.31f), 0.1f); r.AddComponent<BoxCollider>();
        }

        public ShepherdDriver Fight { get; private set; } public LandFeel Land { get; private set; } public LoopGun Gun { get; private set; } public LoopInventory Bag { get; private set; } public ColdBody Body { get; private set; } public OneRig One { get; private set; } public TerrainOne T { get; private set; } public PlayerRig Rig { get; private set; }
        public Vector3 StartAt { get; private set; } public float StartYaw { get; private set; } public Vector3 Forward { get; private set; } public bool Ready { get; private set; } public int Rounds { get; private set; } public int BitesOnHim { get; private set; } public Vector3 AmmoAt { get; private set; }
        public readonly List<FightPiece> Pieces = new List<FightPiece>(); public bool Night; /* the room at night: what its lamp is for */ public bool GateSafe; /* a check only: he takes no harm */ public bool GateHidden; /* a check only: nothing sees him, as behind a wall */ public string Line { get; private set; } = "";
        NightScene night; WoodFireRig wood; WorldFeel feel; GameObject things; readonly List<Seen> seen = new List<Seen>(); readonly List<Collider> bodies = new List<Collider>(); readonly SightAir air = new SightAir(); float readyT = -1f, coneDeg = 110f, lineT, ammoT, wakeS = -1f, cap = -1f; Vector2 scroll; bool seeHooked, panel, armed, ended; GUIStyle big, small;

        void Awake() { I = this; Sheet(); OneRig.RestartHook = () => { if (!Ready) return false; Restart("again"); return true; }; }
        void OnDestroy() { if (I == this) { I = null; OneRig.RestartHook = null; } }

        /// <summary>In the crash world the balance file is read by the crash world's own reader. Here: the Shepherd's rows, and the two sight rows a player is seen by</summary>
        void Sheet()
        {
            try
            {
                var sh = SheetRows.Parse(File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "Balance/numbers.csv"))); if (sh.Refused) { Debug.LogError("ROOM numbers.csv is refused: " + string.Join("; ", sh.Faults)); return; }
                int k = 0; foreach (var h in SheetRows.homes) if (h.On == typeof(ShepherdNumbers) && h.Set != null && sh.Numbers.TryGetValue(h.Name, out var r)) { h.Set(ShepherdNumbers.Now, r.Value); k++; }
                float Row(string name, float or) => sh.Numbers.TryGetValue(name, out var v) ? v.Value : or; ShepherdNumbers.Now.rifleRounds = Row("rifle.magazine", 45f); air.Rows = new SightRows { DayM = Row("patrol.sight_day_m", 35f), NightM = Row("patrol.sight_night_m", 18f), ForestDayM = Row("patrol.sight_forest_day_m", 20f), ForestNightM = Row("patrol.sight_forest_night_m", 10f), FogShare = Row("patrol.sight_fog_share", 0.6f) }; if (sh.Numbers.TryGetValue("patrol.sight_cone_deg", out var b)) coneDeg = b.Value; Debug.Log($"ROOM numbers.csv: {k} rows of the Shepherd read; he is seen from {air.Rows.DayM:0} m by day, {air.Rows.NightM:0} m at night or in thick snowfall, in {coneDeg:0} degrees");
            }
            catch (Exception e) { Debug.LogException(e); }
        }
        void GunSheet() { var sh = SheetRows.Parse(File.ReadAllText(Path.Combine(Application.streamingAssetsPath, "Balance/numbers.csv"))); if (!sh.Refused) foreach (var h in SheetRows.homes) if (h.On == typeof(LoopGun) && h.Set != null && sh.Numbers.TryGetValue(h.Name, out var r)) h.Set(Gun, r.Value); }

        void Update()
        {
            if (!T) T = FindAnyObjectByType<TerrainOne>(); if (!One) One = FindAnyObjectByType<OneRig>(); if (!T || !T.Ready || !One || !One.Ready || !WorldPlayer.I) return; Rig = WorldPlayer.I.Rig; if (!Rig || !Rig.Mix) return;
            if (!Bag) Bag = FindAnyObjectByType<LoopInventory>(); if (!Body) Body = FindAnyObjectByType<ColdBody>(); if (!night) night = FindAnyObjectByType<NightScene>(); if (!wood) wood = FindAnyObjectByType<WoodFireRig>(); if (!Bag || Bag.Inv == null || !Body || !wood || !wood.Ready) return;
            if (readyT < 0f) readyT = Time.time; GunTick(); if (!armed || Time.time - readyT < 1.5f) return; // the night scene lays his camp in the first frames
            if (!Ready) Lay(); Hold(); Keys(); People(); if (lineT > 0f) lineT -= Time.deltaTime;
            Gun.rifleDamage = UnityEngine.Random.Range(ShepherdNumbers.Now.fightRifleLeast, ShepherdNumbers.Now.fightRifleMost) + ShepherdNumbers.Now.fightMagazineAdd; // each round its own roll
            if (ammoT > 0f) ammoT -= Time.deltaTime; else if (Flat.Dist(Me, AmmoAt) < 2f && Gun.RifleMags < Gun.rifleSpareMax) { ammoT = 2f; Gun.TopUpRifle(Gun.rifleSpareMax, Gun.rifleSpareMax); Sfx.Play("pickup_rustle", AmmoAt, 1f, 1.1f); Say("magazines taken"); }
            if (Fight && !ended && Fight.Squad.State == ShepherdState.Dead && Fight.Squad.BurstLeft <= 0f) { ended = true; Say(Fight.Squad.Life.Lost("shepherd_core") ? "Its core is destroyed: nothing of it to take.   (Alt+R: again)" : "It is down and its core is whole.   (Alt+R: again)", 12f); }
        }
        public Vector3 Me => Rig.Player.transform.position; float coreX, rollerHealth; void Say(string s, float t = 4f) { Line = s; lineT = t; }

        string First => "it is ahead of you" + (LoopModes.Active && !LoopModes.WeaponOut ? $"   ({LoopModes.SwitchKey}: the rifle in your hands)" : "");
        void Lay()
        {
            StartAt = night ? night.StartAt : Me; StartYaw = night ? night.StartYaw : Rig.Player.transform.eulerAngles.y; Forward = Quaternion.Euler(0f, StartYaw, 0f) * Vector3.forward; StartAt = Spot(16f, 0f); StartYaw = Mathf.Round(StartYaw / 90f) * 90f; if (Mathf.Abs(Mathf.DeltaAngle(StartYaw, 90f)) < 1f) StartYaw = 0f; Forward = Quaternion.Euler(0f, StartYaw, 0f) * Vector3.forward; /* the fight never lies on the rough strip in the east */ // past the night scene's own camp and its boulders
            Body.WakeAt = () => (StartAt, StartYaw); Body.Woke = () => { Body.Warmth = Body.Health = 100f; Restart("again", false); };
            feel = new WorldFeel((x, z) => T.Ground.SurfaceHeight(x, z), c => bodies.Contains(c) || c.transform.IsChildOf(Rig.Player.transform) || c == (wood.Hold != null ? wood.Hold.KeepOut : null)); air.Fog = FindAnyObjectByType<GE.Survival.Camp.DayFog>(); ShepherdNumbers.Now.pileOn = 1f; /* the room shows the piling; the row is 0 everywhere else */ Ready = true; Restart(First);
        }
        Vector3 Spot(float ahead, float right) { var p = StartAt + Forward * ahead + Vector3.Cross(Vector3.up, Forward) * right; p.y = T.Ground.SurfaceHeight(p.x, p.z); return p; }
        FightPiece Put(string name, Vector3 at, Vector3 size, float yaw, BarrierKind kind)
        {
            var g = new GameObject(name); g.transform.SetParent(things.transform, false); g.transform.SetPositionAndRotation(at + Vector3.up * (size.y * 0.5f - 0.1f), Quaternion.Euler(0f, StartYaw + yaw, 0f)); g.transform.localScale = size; g.AddComponent<MeshFilter>().sharedMesh = FightBits.Cube;
            g.AddComponent<MeshRenderer>().sharedMaterial = kind == BarrierKind.Wood ? FightBits.Mat("wood", new Color(0.33f, 0.25f, 0.17f), 0.15f) : FightBits.Mat("iron", new Color(0.3f, 0.32f, 0.35f), 0.4f, 0.6f); g.AddComponent<BoxCollider>(); var p = g.AddComponent<FightPiece>(); p.Kind = kind; p.Health = ShepherdNumbers.Now.fightPieceHealth; Pieces.Add(p); return p;
        }
        public void Restart(string say, bool place = true)
        {
            Rounds++; ended = false; if (Fight) Destroy(Fight.gameObject); if (things) Destroy(things); Pieces.Clear(); things = new GameObject("the room's things"); float d = ShepherdNumbers.Now.fightAwayM;
            for (int i = 0; i < 3; i++) Put("hide wall " + (i + 1), Spot(d * 0.5f, -5f + (i - 1) * 2.05f), new Vector3(2f, 2.3f, 0.2f), 0f, BarrierKind.Wood); // a small wall to hide behind, off the straight line
            Put("wooden block", Spot(d * 0.45f, 9f), new Vector3(3f, 2.3f, 3f), 0f, BarrierKind.Wood); Put("iron block", Spot(d * 0.45f, 13.5f), new Vector3(3f, 2.3f, 3f), 0f, BarrierKind.Metal);
            { var fl = RoughAt + new Vector3(0f, 0f, -8f); fl.y = T.Ground.SurfaceHeight(fl.x, fl.z); Put("wooden floor", fl, new Vector3(9f, 0.35f, 4f), -StartYaw, BarrierKind.Wood); }
            Rock("rock step 1 m", new Vector3(0f, 0f, -1f), new Vector3(16f, 1f, 7f)); Rock("rock 1.6 m", new Vector3(14f, 0f, -1f), new Vector3(8f, 1.6f, 7f));
            AmmoAt = Spot(d * 0.5f - 3f, -5f); var box = new GameObject("ammo box"); box.transform.SetParent(things.transform, false); box.transform.SetPositionAndRotation(AmmoAt + Vector3.up * 0.15f, Quaternion.Euler(0f, StartYaw + 12f, 0f)); box.transform.localScale = new Vector3(0.7f, 0.35f, 0.4f); box.AddComponent<MeshFilter>().sharedMesh = FightBits.Cube; box.AddComponent<MeshRenderer>().sharedMaterial = FightBits.Mat("ammo", new Color(0.3f, 0.34f, 0.2f), 0.2f); box.AddComponent<BoxCollider>();
            if (place) { Body.Warmth = Body.Health = 100f; One.Move.Place(new Vector3(StartAt.x, T.Ground.SurfaceHeight(StartAt.x, StartAt.z), StartAt.z), StartYaw); if (T.Camera) T.Camera.Yaw = StartYaw; }
            Gun.GateFill(); Gun.TopUpRifle(Gun.rifleSpareMax, Gun.rifleSpareMax); People(); Physics.SyncTransforms(); if (!Beam) Beam = gameObject.AddComponent<LampBeam>(); Beam.T = T;
            var f = Fight = OnLand.Make(1, T.Seed * 31 + Rounds, Spot(d, 0f), 1, T, feel, coneDeg, out var land); Land = land; land.Built = c => c.GetComponent<FightPiece>(); ShepherdNumbers.Now.wanderHomeM = ShepherdNumbers.Now.fightHomeM; Beam.Fight = f; if (wakeS > 0f) f.Tier.WakeS = wakeS; else wakeS = f.Tier.WakeS; if (cap > 0f) f.Tier.Cap = Mathf.RoundToInt(cap); else cap = f.Tier.Cap; if (coreX > 0f) f.Squad.Life.CoreIs(coreX); else coreX = f.Squad.Life.CoreShare; if (rollerHealth > 0f) f.Squad.RollerKind.Health = rollerHealth;
            f.Players = () => { for (int i = 0; i < seen.Count; i++) { var s = seen[i]; s.RolledS = GE.Survival.Core.Dodge.Since(s.Player, Time.time); seen[i] = s; } return seen; }; f.PlayerBodies = () => bodies; f.Shooter = () => (0, Camera.main ? Camera.main.transform.position : Me); f.Harm = Harm; f.Thrown = Throw; f.Pushed = Push; Say(say, 5f); Debug.Log($"ROOM round {Rounds}: the Shepherd {d:0} m ahead, wake {wakeS:0.0} s, cap {cap:0}, a plate {ShepherdNumbers.Now.PlateHealth(f.Kind["shepherd_front"]):0} = {ShepherdNumbers.Now.plateMagazines:0.0} magazines of {ShepherdNumbers.Now.rifleRounds:0} rounds");
        }

        void Harm(int player, float x, Vector3 at)
        {
            if (player != 0 || !Body || Body.Dying) return; BitesOnHim++; if (Fight.HarmBy != "strike") Sfx.Play("bite", Me + Vector3.up, 0.9f); Gun.Jolt(Fight.HarmBy == "strike" && Fight.LastHit != StrikeKind.Pulse ? 1f : 0.55f); if (GateSafe || Body.Hold || !Body.Cold.healthOn) return;
            Body.Health = Mathf.Max(0f, Body.Health - x); if (Body.Health <= 0f) { Debug.Log($"ROOM he died after {BitesOnHim} hits, the last by a {Fight.HarmBy}"); Body.Kill(Fight.HarmBy == "strike" ? "the Shepherd struck you down" : "the rollers got you"); }
        }
        /// <summary>The pulse: he slides off and stays on his feet</summary>
        void Push(int player, Vector3 way, float m) { if (player != 0 || !Body || Body.Dying || !Rig || Knock && Knock.Down) return; Pushing = Rig.Player.GetComponent<Shove>(); if (!Pushing) Pushing = Rig.Player.gameObject.AddComponent<Shove>(); Pushing.Begin(way, m); }
        public LampBeam Beam { get; private set; } public Shove Pushing { get; private set; } /// <summary>The charged strike's hit: the game's own knock-down, on that player's own body. It goes as his walk does, so a wall stops him</summary>
        void Throw(int player, Vector3 way, float m, float s) { if (player != 0 || !Body || Body.Dying || !Rig) return; Knock = Rig.Player.GetComponent<GE.Survival.Swarm.KnockDown>(); if (!Knock) Knock = Rig.Player.gameObject.AddComponent<GE.Survival.Swarm.KnockDown>(); Knock.Begin(way, m, s); }
        public GE.Survival.Swarm.KnockDown Knock { get; private set; }
        RollWatch rolls;
        void People()
        {
            if (!rolls && Rig && Rig.Act) { rolls = gameObject.AddComponent<RollWatch>(); rolls.Act = Rig.Act; }
            if (Rig && bodies.Count == 0) foreach (var c in Rig.Player.GetComponentsInChildren<Collider>(true)) bodies.Add(c); seen.Clear();
            seen.Add(new Seen { Player = 0, At = Me, There = !Body.Dying && !GateHidden, Night = One.Clock != null && One.Clock.Night, Fog = air.Hides(air.Rows.DayM) >= air.Rows.FogShare, RangeM = air.Range(One.Clock != null && One.Clock.Night, T.Gen != null && T.Gen.InForest(Me.x, Me.z)), TallM = Rig.Mix && Rig.Mix.Crouched ? 1.15f : 1.8f });
        }
        void Hold()
        {
            if (One.Clock != null) { One.Clock.Paused = true; float noon = Night ? DayClock.DayS(One.Clock.S) + DayClock.NightS(One.Clock.S) * 0.5f : DayClock.DayS(One.Clock.S) * 0.5f; if (Mathf.Abs(One.Clock.T - noon) > 1f) One.Clock.Set(noon); } if (!Body.Dying) Body.Warmth = 100f;
            var cam = T.Camera; if (cam && !seeHooked && Time.time - readyT > 2f) { seeHooked = true; var hold = wood.Hold; cam.SeeThrough = c => c && (c.gameObject.layer == FightBits.Layer || hold != null && c == hold.KeepOut || c.GetComponent<GE.Survival.Hold.HoldPiece>() != null); } // a roller beside him does not push his view about. The whole rule, never the one before it: the pack wraps whatever stands here in its own, and two that wrap each other never end
        }

        // the crash site's rifle rules in short: the rifle is out while his hands are empty and no place of the bar is picked (or, with two modes, as the mode says)
        void GunTick()
        {
            if (!Gun) { LoopGun.RifleOnly = true; Gun = Bag.GetComponent<LoopGun>(); if (!Gun) { Gun = Bag.gameObject.AddComponent<LoopGun>(); Gun.makeRange = false; } return; }
            if (!Gun.Ready) return;
            if (!armed) { armed = true; GunSheet(); Gun.SetFrame(GunFrame.Rifle, true); Gun.HandOverRifle(); if (!Gun.AmmoOn) Gun.SetAmmo(true); Gun.TopUpRifle(Gun.rifleSpareMax, Gun.rifleSpareMax); gameObject.AddComponent<RoomLate>(); return; }
            if (LoopModes.Active) { if (Gun.enabled && !LoopModes.WeaponOut) Away(); else if (!Gun.enabled && LoopModes.WeaponOut) Out(); return; }
            bool busy = Bag.Inv.Selected >= 0 || wood.Hands.Count > 0 || wood.Dragged != null; if (Gun.enabled && busy) Away(); else if (!Gun.enabled && !busy) Out();
        }
        void Away() { var h = Gun.Held; Gun.enabled = false; if (h) h.gameObject.SetActive(false); } void Out() { Gun.enabled = true; Gun.SetFrame(GunFrame.Rifle, true); }

        // ---------------- the sliders (the key ` left of 1) ----------------
        void Keys()
        {
            var kb = Keyboard.current; if (kb == null || !kb.backquoteKey.wasPressedThisFrame && !(panel && kb.escapeKey.wasPressedThisFrame)) return; Panel(!panel);
        }
        public void Panel(bool open) { if (panel && !open) KeepMine(); panel = open; Rig.Input.enabled = !open; Rig.Player.Move = Vector2.zero; Rig.Player.Sprint = false; Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked; Cursor.visible = open; LoopGun.TriggerTaken = open ? (Func<bool>)(() => true) : null; }
        void OnGUI()
        {
            if (!Ready) return; if (big == null) { big = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(Screen.height * 0.022f), alignment = TextAnchor.MiddleCenter }; small = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(Screen.height * 0.016f) }; big.normal.textColor = small.normal.textColor = Color.white; }
            if (lineT > 0f && !panel) { var r = new Rect(0f, Screen.height * 0.16f, Screen.width, Screen.height * 0.05f); var c = GUI.color; GUI.color = new Color(0f, 0f, 0f, 0.7f); GUI.Label(new Rect(r.x + 1.5f, r.y + 1.5f, r.width, r.height), Line, big); GUI.color = c; GUI.Label(r, Line, big); }
            if (!panel) return; float u = Screen.height * 0.01f; GUI.Box(new Rect(3f * u, 20f * u, 62f * u, 60f * u), ""); GUILayout.BeginArea(new Rect(5f * u, 21.5f * u, 58f * u, 58f * u)); var n = ShepherdNumbers.Now; var t = Fight.Tier;
            GUILayout.Label("The Shepherd's fight. These change it at once.", small); n.clipSpeed = Slide("its speed (1 = as Art made it): wind-up, plant, haul", n.clipSpeed, 0.1f, 2f, "0.00"); n.walkMs = Slide("its walk, m/s", n.walkMs, 0.05f, 2f, "0.00"); wakeS = t.WakeS = Slide("seconds from blow to blow", t.WakeS, 0.5f, 8f, "0.0"); n.wakesABlow = Mathf.RoundToInt(Slide("rollers one blow wakes", n.wakesABlow, 0f, 5f, "0")); n.shakeDeg = Slide("camera shake, degrees", n.shakeDeg, 0f, 10f, "0.0"); n.searchHit = Slide("harm before it comes to look (a round is about 14)", n.searchHit, 0f, 1000f, "0"); cap = Slide("most rollers awake", t.Cap, 1f, 60f, "0"); t.Cap = Mathf.RoundToInt(cap);
            float x = Slide($"magazines one plate takes ({n.PlateHealth(Fight.Kind["shepherd_front"]):0} health)", n.plateMagazines, 0.1f, 6f, "0.0"); if (Mathf.Abs(x - n.plateMagazines) > 1e-4f) { Fight.Squad.Life.PlatesTimes(x / n.plateMagazines); n.plateMagazines = x; }
            float cs = Slide("the core's own health, as a part of the body's", coreX, 0.05f, 2f, "0.00"); if (Mathf.Abs(cs - coreX) > 1e-4f) Fight.Squad.Life.CoreIs(coreX = cs);
            if (GUILayout.Button(Night ? "make it day" : "make it night  (its lamp matters only then)", GUILayout.Height(2.8f * u))) Night = !Night; scroll = GUILayout.BeginScrollView(scroll);
            if (Rig.Act && GE.Survival.Move.MoveAct.LeapOn)
            {   // FIGHT-LEAP-1
                var l = Rig.Act.leap;
                l.farM = Slide("LEAP (Space): goes so far, m", l.farM, 1f, 8f, "0.0");
                l.airS = Slide("leap: seconds in the air", l.airS, 0.2f, 1.2f, "0.00");
                l.earlyS = Slide("leap: the second press counts from so long before he lands, s", l.earlyS, 0f, 0.6f, "0.00");
                l.lateS = Slide("leap: and so long after, s", l.lateS, 0f, 0.3f, "0.00");
                l.rollS = Slide("leap: seconds the roll takes", l.rollS, 0.2f, 1.2f, "0.00");
                l.keepShare = Slide("leap: part of his speed he keeps after the roll", l.keepShare, 0f, 1.5f, "0.00");
                l.upS = Slide("leap: seconds to stand up from lying", l.upS, 0.2f, 2f, "0.00");
                l.noKeyBack = Mathf.Round(Slide("leap: no direction held: 0 the way he looks, 1 backward", l.noKeyBack, 0f, 1f, "0"));
            }
            n.keepM = Slide("BAND 1: it stays planted while he is within, m", n.keepM, 5f, 80f, "0"); n.followAfterS = Slide("BAND 2: he is beyond that so long, it comes after him, s", n.followAfterS, 0f, 30f, "0.0"); n.followX = Slide("band 2: times its walking speed", n.followX, 0.5f, 8f, "0.0"); n.walkMaxS = Slide("band 2: walks so long, then it plants again, s (0 = until it is near)", n.walkMaxS, 0f, 40f, "0"); n.plantHoldS = Slide("band 2: and stays planted so long, s", n.plantHoldS, 0f, 40f, "0");
            n.lastWakes = Mathf.RoundToInt(Slide("LAST BIG HIT before it walks: wakes so many (0 = no last hit)", n.lastWakes, 0f, 20f, "0")); n.cowlGlow = Slide("COWL: how strong the cold light under it is (0 = none)", n.cowlGlow, 0f, 10f, "0.0"); n.brainGlow = Slide("BRAIN in the glass: how bright (1 = as Art made it)", n.brainGlow, 0f, 6f, "0.0"); n.lampOffPort = Slide("LAMP off the glass, cowl gone: 0 as before, 1 it settles to one side of your line to it", n.lampOffPort, 0f, 1f, "0"); n.lampOffConeDeg = Slide("LAMP off the glass: how wide, degrees of your sight beside its own size", n.lampOffConeDeg, 0.5f, 15f, "0.0"); n.lampOffStrength = Slide("LAMP off the glass: how strong", n.lampOffStrength, 0f, 1f, "0.00"); n.armourBright = Slide("ARMOUR: how bright its white plates are (1 = as Art made them)", n.armourBright, 0.5f, 6f, "0.0"); n.chargeLook = Slide("CHARGED STRIKE looks: 0 the weight glows, 1 it spins", n.chargeLook, 0f, 1f, "0"); n.lampKickDeg = Slide("LAMP: degrees one round throws it", n.lampKickDeg, 0f, 90f, "0"); n.lampKickSettleS = Slide("LAMP: seconds until it hangs still again", n.lampKickSettleS, 0.2f, 6f, "0.0"); n.lampKickBeatS = Slide("LAMP: seconds once out and back", n.lampKickBeatS, 0.3f, 3f, "0.0"); n.lampMoods = Slide("NECK MOODS: 1 on, 0 off (it only watches, as you approved it)", n.lampMoods, 0f, 1f, "0"); n.lampAngryAgainS = Slide("ANGRY: seconds of plain watching before it can be angry again", n.lampAngryAgainS, 0f, 60f, "0"); n.lampOffPort = Slide("NECK: 1 = the lamp keeps out of your line to the head's weak place", n.lampOffPort, 0f, 1f, "0"); n.lampTurnDegS = Slide("NECK: the eye turns after you, degrees a second", n.lampTurnDegS, 0f, 360f, "0"); n.lampNeckDelayS = Slide("NECK: how late it follows the eye, seconds", n.lampNeckDelayS, 0f, 3f, "0.00"); n.lampRootLeftM = Slide("NECK: its post, m to the LEFT of the middle (minus = right)", n.lampRootLeftM, -1.2f, 1.2f, "0.00"); n.lampNeckM = Slide("NECK: how long, m", n.lampNeckM, 1.8f, 8f, "0.0"); n.lampJointDeg = Slide("NECK: most degrees a joint bends", n.lampJointDeg, 10f, 110f, "0"); n.lampViewDeg = Slide("NECK: how far over your own line of sight it stays, degrees", n.lampViewDeg, 0f, 60f, "0"); n.lampLowM = Slide("NECK: how low the lamp comes, m", n.lampLowM, 1f, 6f, "0.0"); n.lampEaseS = Slide("NECK motor: seconds to get up to speed", n.lampEaseS, 0.05f, 1.5f, "0.00"); n.lampStartDeg = Slide("NECK motor: degrees off before a joint starts", n.lampStartDeg, 0.5f, 15f, "0.0"); n.lampSettleDeg = Slide("NECK motor: the knock when it stops, degrees", n.lampSettleDeg, 0f, 6f, "0.0"); n.lampTiltDegS = Slide("NECK: how fast the head leans, degrees a second", n.lampTiltDegS, 5f, 120f, "0"); n.lampMoodHoldS = Slide("MOOD: lasts at least, seconds", n.lampMoodHoldS, 0f, 8f, "0.0"); n.lampSearchDegS = Slide("SEARCHING: degrees a second", n.lampSearchDegS, 5f, 120f, "0"); n.lampSearchHoldS = Slide("SEARCHING: seconds it stares at a spot", n.lampSearchHoldS, 0.3f, 8f, "0.0"); n.lampSearchWideDeg = Slide("SEARCHING: how far to each side", n.lampSearchWideDeg, 10f, 150f, "0"); n.lampCuriousS = Slide("CURIOUS: seconds after it finds you", n.lampCuriousS, 0f, 20f, "0.0"); n.lampCuriousDegS = Slide("CURIOUS: degrees a second", n.lampCuriousDegS, 5f, 120f, "0"); n.lampCuriousTiltDeg = Slide("CURIOUS: how far the head leans, degrees", n.lampCuriousTiltDeg, 0f, 60f, "0"); n.lampCuriousTiltS = Slide("CURIOUS: seconds it holds a lean", n.lampCuriousTiltS, 0.5f, 6f, "0.0"); n.lampCuriousReachM = Slide("CURIOUS: m it cranes towards you", n.lampCuriousReachM, 0f, 2.5f, "0.0"); n.lampAngryS = Slide("ANGRY: seconds after the last hit", n.lampAngryS, 0f, 30f, "0.0"); n.lampAngryDegS = Slide("ANGRY: degrees a second", n.lampAngryDegS, 10f, 200f, "0"); n.lampAngryRearS = Slide("ANGRY: seconds it rears first", n.lampAngryRearS, 0f, 4f, "0.0"); n.lampAngryReachM = Slide("ANGRY: m it comes forward at you", n.lampAngryReachM, 0f, 2.5f, "0.0"); n.lampAngryLowM = Slide("ANGRY: how low, m over your feet", n.lampAngryLowM, 1.5f, 6f, "0.0"); n.lampAngryTrembleDeg = Slide("ANGRY: how much it trembles, degrees", n.lampAngryTrembleDeg, 0f, 4f, "0.0"); n.lampRecoilDeg = Slide("NECK: degrees a round throws all of it", n.lampRecoilDeg, 0f, 45f, "0"); n.lampRecoilS = Slide("NECK: seconds until it is back", n.lampRecoilS, 0.1f, 4f, "0.0"); n.lampConeOn = Slide("LIGHT of its lamp (0 = none)", n.lampConeOn, 0f, 1f, "0"); n.lampConeDeg = Slide("LIGHT: how wide, degrees", n.lampConeDeg, 4f, 60f, "0"); n.lampConeM = Slide("LIGHT: how far, m", n.lampConeM, 5f, 100f, "0"); n.lampConeLight = Slide("LIGHT: how strong", n.lampConeLight, 0f, 3f, "0.00"); n.lampConeWalk = Slide("LIGHT: how strong on the walk, share", n.lampConeWalk, 0f, 1f, "0.00"); n.lampConeAir = Slide("LIGHT: how much the air in the cone glows by day", n.lampConeAir, 0f, 0.6f, "0.00"); n.lampConeDimS = Slide("LIGHT: seconds your view is dimmed when it finds you", n.lampConeDimS, 0f, 10f, "0.0"); n.lampFlinchDeg = Slide("NECK: degrees a round throws its head", n.lampFlinchDeg, 0f, 60f, "0"); n.lampUpS = Slide("NECK: seconds it takes to rise", n.lampUpS, 0f, 4f, "0.0"); n.headWeakM = Slide("CRITICAL: the small port on its nose, m across (cowl off)", n.headWeakM, 0f, 1f, "0.00"); n.headCritX = Slide("CRITICAL: a round in that port, times harm to the body", n.headCritX, 0f, 5f, "0.00"); n.guardWalkOn = Mathf.Round(Slide("GUARD while it walks: 1 on, 0 off", n.guardWalkOn, 0f, 1f, "0")); n.guardWalkShare = Slide("guard: this share of its rollers", n.guardWalkShare, 0f, 1f, "0.00"); n.guardWalkRingM = Slide("guard: m from it", n.guardWalkRingM, 2f, 12f, "0.0"); n.guardWalkReachM = Slide("guard: attacks who comes this near to it, m", n.guardWalkReachM, 0f, 30f, "0"); n.guardWalkArcDeg = Slide("guard: degrees of the ring, towards him", n.guardWalkArcDeg, 0f, 360f, "0");
            n.sightByRollers = Mathf.Round(Slide("what its rollers see it knows too: 1 yes, 0 no (its own eye alone)", n.sightByRollers, 0f, 1f, "0"));
            n.plantRangeM = Slide("WALKING: he is this near, it plants at once, m", n.plantRangeM, 0f, 60f, "0"); n.plantWaitS = Slide("walking: farther off, but in its reach, it faces him so long first, s", n.plantWaitS, 0f, 20f, "0.0"); n.knownDayM = Slide("AGGRO: one it fights it goes on seeing this far by day, m", n.knownDayM, 10f, 200f, "0"); n.knownNightM = Slide("aggro: at night or in fog, m", n.knownNightM, 5f, 200f, "0"); n.loseS = Slide("aggro: band 3: gone so long after he was last seen, s", n.loseS, 1f, 60f, "0"); n.coreBright = Slide("its core just before it goes: times as bright", n.coreBright, 1f, 10f, "0.0");
            n.callHarm = Slide("CALL SLAM: harm", n.callHarm, 0f, 100f, "0"); n.callRadiusM = Slide("call slam: m round the hammer", n.callRadiusM, 0f, 12f, "0.0"); n.callPushM = Slide("call slam: pushes him this far, m", n.callPushM, 0f, 6f, "0.0"); n.pulseRadiusM = Slide("PULSE, each drop: m round the hammer", n.pulseRadiusM, 0f, 12f, "0.0"); n.pulsePushM = Slide("pulse: pushes him this far, m", n.pulsePushM, 0f, 6f, "0.0"); n.pulseHarm = Slide("pulse: harm", n.pulseHarm, 0f, 50f, "0");
            n.chargeNearM = Slide("CHARGED SLAM: he is this near the hammer, m (0 = never)", n.chargeNearM, 0f, 12f, "0.0"); n.chargeHoldS = Slide("charged: for so many seconds, then it begins", n.chargeHoldS, 0f, 10f, "0.0"); n.chargeS = Slide("charged: seconds it charges", n.chargeS, 1f, 10f, "0.0"); n.chargeSpreadS = Slide("charged: up to so many seconds shorter or longer", n.chargeSpreadS, 0f, 3f, "0.0"); n.chargeRadiusM = Slide("charged: m round the hammer", n.chargeRadiusM, 0f, 15f, "0.0"); n.chargeHarm = Slide("charged: harm", n.chargeHarm, 0f, 150f, "0"); n.chargeThrowM = Slide("charged: throws him this far, m", n.chargeThrowM, 0f, 12f, "0.0"); n.chargeDownS = Slide("charged: seconds he is on the ground", n.chargeDownS, 0.3f, 5f, "0.0"); n.chargeRestS = Slide("charged: seconds it rests after it", n.chargeRestS, 0f, 10f, "0.0");
            n.scatterM = Slide("charged: rollers in the ring fly this far, m", n.scatterM, 0f, 12f, "0.0"); n.scatterS = Slide("charged: and are lost for so many seconds", n.scatterS, 0f, 12f, "0.0"); n.scatterHarm = Slide("charged: harm to those rollers", n.scatterHarm, 0f, 150f, "0"); { var dn = GE.Survival.Core.Dodge.Numbers.Now; dn.safeFromS = Slide("his roll: safe from, seconds after the press", dn.safeFromS, 0f, 0.5f, "0.00"); dn.safeS = Slide("his roll: safe for, seconds (0 = never)", dn.safeS, 0f, 0.8f, "0.00"); } n.lampNightSightX = Slide("its lamp shot out: its own sight at night, times", n.lampNightSightX, 0f, 1f, "0.00");
            if (Fight.Squad.RollerKind is EnemyKind rk) { float h = Mathf.Round(Slide("ROLLER HEALTH: body; the eye has half of it (rollers that wake from now on)", rk.Health, 14f, 224f, "0")); if (h != rk.Health) rk.Health = rollerHealth = h; } n.rollerBite = Slide("harm of one roller's leap", n.rollerBite, 0f, 50f, "0"); n.rollerMs = Slide("rollers' speed, m/s", n.rollerMs, 0.5f, 8f, "0.0"); n.rollerBall = Mathf.Round(Slide("ROLLERS: 1 a ball with its own speed, 0 as they were before", n.rollerBall, 0f, 1f, "0"));
            n.rollerAccel = Slide("rollers: how fast they pick up speed, m/s each second", n.rollerAccel, 0.3f, 8f, "0.0"); n.rollerBrake = Slide("rollers: how fast they roll out to a stop", n.rollerBrake, 0.3f, 8f, "0.0"); n.rollerTurn = Slide("rollers: how tight they turn (small = wide curves)", n.rollerTurn, 0.5f, 20f, "0.0");
            n.rollerStopM = Slide("ROLLER'S ATTACK: it stops this far from him, m", n.rollerStopM, 2f, 14f, "0.0"); n.rollerAimS = Slide("attack: it looks at him, s", n.rollerAimS, 0.2f, 4f, "0.0"); n.rollerChargeS = Slide("attack: it spins up, s", n.rollerChargeS, 0.1f, 4f, "0.0"); n.rollerLockAtLeap = Mathf.Round(Slide("attack: 1 it aims at him until it leaps, 0 the place is fixed when it begins to spin", n.rollerLockAtLeap, 0f, 1f, "0")); { float fly = n.rollerStopM / Mathf.Max(1f, n.rollerLeapMs), to = Slide("attack: HIS TIME TO DODGE, s in the air from where it stops", fly, 0.35f, 1.5f, "0.00"); if (!Mathf.Approximately(fly, to)) n.rollerLeapMs = n.rollerStopM / to; } n.rollerHitM = Slide("attack: hurts this near to where it lands, m", n.rollerHitM, 0.3f, 4f, "0.0"); n.rollerAimSpreadS = Slide("attack: at least so long between two that begin to look, s", n.rollerAimSpreadS, 0f, 2f, "0.00"); n.rollerLeapMost = Mathf.Round(Slide("attack: so many at once on one player", n.rollerLeapMost, 1f, 12f, "0"));
            n.rollerLeapMost = Mathf.RoundToInt(Slide("attack: so many at most look, spin up or leap at him at once", n.rollerLeapMost, 1f, 20f, "0")); n.rollerLeapM = Slide("attack: its longest leap, m", n.rollerLeapM, 1f, 14f, "0.0"); n.rollerBiteM = Slide("attack: in the leap it hits him this near, m", n.rollerBiteM, 0.3f, 2f, "0.00");
            n.rollerStunS = Slide("SHOT: a round in its body stops it, s", n.rollerStunS, 0f, 3f, "0.0"); n.rollerCoreStunS = Slide("shot: a round in its eye stuns it, s", n.rollerCoreStunS, 0f, 4f, "0.0"); n.rollerCorePushM = Slide("shot: and pushes it back, m", n.rollerCorePushM, 0f, 5f, "0.0"); n.rollerEyeHolds = Mathf.Round(Slide("shot in its eye: 1 pushed without turning, 0 it rolls back", n.rollerEyeHolds, 0f, 1f, "0")); n.rollerHitBreaks = Mathf.Round(Slide("shot while it looks or spins up: 1 it must begin again, 0 it is only held up", n.rollerHitBreaks, 0f, 1f, "0"));
            n.rollerBounceShare = Slide("AFTER A LEAP: part of its speed it bounces off with", n.rollerBounceShare, 0f, 1f, "0.00"); n.rollerBounceUp = Slide("after: how high it bounces", n.rollerBounceUp, 0f, 0.8f, "0.00"); n.rollerRunDown = Slide("after: how fast that runs down (small = far)", n.rollerRunDown, 0.5f, 10f, "0.0");
            n.guardFlowDegS = Slide("SHIELD: goes round the Shepherd at most, degrees/s", n.guardFlowDegS, 5f, 180f, "0"); n.guardSwayDeg = Slide("shield: rocks to and fro, degrees", n.guardSwayDeg, 0f, 20f, "0"); n.guardJoinS = Slide("shield: one jumps in every, s", n.guardJoinS, 0.2f, 5f, "0.0");
            n.fightMagazineAdd = Slide("harm the magazine adds to a round", n.fightMagazineAdd, 0f, 40f, "0");
            GUILayout.EndScrollView(); GUILayout.Space(u); if (GUILayout.Button("start the fight again  (Alt+R)", GUILayout.Height(3.4f * u))) { Panel(false); Restart("again"); } GUILayout.Label("` closes this. What you moved is kept in MY NUMBERS.txt beside the game; the game itself starts with its own numbers again; the lasting numbers are in Balance/numbers.csv, Tables/enemy_parts.csv and Tables/shepherd_tiers.csv.", small); GUILayout.EndArea();
        }
        float Slide(string what, float v, float lo, float hi, string f)
        {
            var inv = System.Globalization.CultureInfo.InvariantCulture; GUILayout.Label($"{what}:  {v.ToString(f, inv)}", small); float to = GUILayout.HorizontalSlider(v, lo, hi);
            if (!Mathf.Approximately(to, v)) { string key = what.Split('(')[0].Trim(), was = mine.TryGetValue(key, out var old) ? old.Split('>')[0].Trim() : v.ToString(f, inv); mine[key] = $"{was} > {to.ToString(f, inv)}"; }
            return to;
        }
        /// <summary>What he moved, from > to: kept beside the game each time he closes the list, so his numbers outlive the game</summary>
        readonly System.Collections.Generic.SortedDictionary<string, string> mine = new();
        void KeepMine()
        {
            if (mine.Count == 0 || Application.isEditor) return;
            try { var t = new System.Text.StringBuilder($"What was moved in the list, {DateTime.Now:d MMM yyyy HH:mm}\r\n\r\n"); foreach (var m in mine) t.Append(m.Key).Append(":  ").Append(m.Value).Append("\r\n"); System.IO.File.WriteAllText(System.IO.Path.Combine(Application.dataPath, "..", "MY NUMBERS.txt"), t.ToString()); }
            catch (Exception e) { Debug.LogWarning("ROOM: his numbers could not be written: " + e.Message); }
        }
    }

    /// <summary>After the one HUD has asked the crash site for a rifle (there is none here): he has one</summary>
    [DefaultExecutionOrder(29001)]
    public sealed class RoomLate : MonoBehaviour { void LateUpdate() { LoopModes.HasWeapon = true; } }

    static class Flat { public static float Dist(Vector3 a, Vector3 b) { a.y = b.y = 0f; return Vector3.Distance(a, b); } }
}
