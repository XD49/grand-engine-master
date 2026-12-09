using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using GrandEngine.Raider4Bench;
using static GrandEngine.Explore.ExploreWorld;

namespace GrandEngine.Explore
{
    // EXP-1 bench (Scenes/Bench_Explore.unity): the seeded world as a Unity Terrain, giant trees, ring 1 fog, a third-person walker
    // (WASD, mouse look, run explore_run_v), N plants a mast, hold Tab for the radar (half speed), hold L to level the ground,
    // a nest of Raider4Body raiders. Stand-in shapes only. Everything runs through Tick, so the capture tool drives it in batch.
    public class ExploreBench : MonoBehaviour
    {
        public Shader tall, flake; public Camera cam;
        public ExploreWorld W; public Terrain Ter; public Transform Walker; public ParticleSystem Snow, SnowNear; public GrandEngine.MasterBody.MasterBody Body;
        public float Yaw, Pitch = 8f, GenMs, BuildMs, SweepT, T, FogEnd; // T: the bench's clock (blinks, the far fog's swell); FogEnd: the ground fog's end just now
        public ExploreColossus Col; public Shader glow;
        public ExploreCold Cold; public int Groans; GameObject sack; AudioSource voice; static AudioClip groan; bool thinWas; // EXP-5: the cold, the dropped pockets, the colossus's far sound
        public class Bowl { public int i; public Vector3 at; public Light lamp; public GameObject flame, column; public Transform ember, fed; public bool on; }
        public readonly List<Bowl> Bowls = new(); static Mesh colMesh; // EXP-6: the braziers (one per far light; the one that lies has a dead bowl)
        public Transform Guest; // TERR-1: the real Engineer walks here in place of the bench's own walker (Ring1Terrain sets it before Build)
        public bool RadarOn;
        public readonly List<RadarThing> Things = new();
        public readonly List<Blip> Blips = new();
        public readonly List<Vector3> Masts = new();
        class Foe { public Transform host; public Raider4Body body; public Vector3 nest, goal; public float yaw, pause, v; public RadarThing rt; }
        readonly List<Foe> foes = new();
        public Transform HunterHost, hunterEye; Raider4Body hunterBody; static Mesh flameMesh; // EXP-7: the hunter's body (its rules are ExploreHunter, in Cold)
        System.Random rnd; Transform skin; float baseY, span, camY, camK = 1f, lvT, lvTarget; bool leveling, camSnap = true;
        static Mesh cone, quad;

        void Start() { Build(); Cursor.lockState = CursorLockMode.Locked; }
        void OnDestroy() { Raider4Rig.GroundY = p => 0f; Ground.Clear(); }

        public void Build(int seed = -1)
        {
            for (int i = transform.childCount - 1; i >= 0; i--) Kill(transform.GetChild(i).gameObject);
            Things.Clear(); Blips.Clear(); Masts.Clear(); foes.Clear();
            var sw = System.Diagnostics.Stopwatch.StartNew();
            W = Make(seed < 0 ? (int)K("seed") : seed); GenMs = (float)sw.Elapsed.TotalMilliseconds;
            rnd = new System.Random(W.Seed + 7);
            float dev = K("level_max_m");
            float lo = float.MaxValue, hi = float.MinValue; foreach (float y in W.H) { lo = Mathf.Min(lo, y); hi = Mathf.Max(hi, y); } // EXP-3: from the ground as made (hills, the bowl)
            baseY = lo - dev - 2f; span = hi + dev + 2f - baseY;
            var td = new TerrainData { heightmapResolution = W.N };
            td.size = new Vector3(W.Size, span, W.Size);
            td.SetHeights(0, 0, Norm(0, 0, W.N, W.N));
            Ter = Terrain.CreateTerrainGameObject(td).GetComponent<Terrain>();
            // EXP-1b: the ground uses the tall-things shader too: snow with a low noise, dark rock on faces over the walk limit, and
            // the height fog, so the ridge stands over the fog as a dark wall. Stand-in colours.
            var gm = Tall(new Color(0.7f, 0.72f, 0.75f)); gm.SetColor("_Rock", new Color(0.82f, 0.88f, 1f) * K("rock_grey")); // EXP-2: dark, but not a black hole: its faces still take the light
            gm.SetFloat("_RockNy", Mathf.Cos(K("walk_slope_deg") * Mathf.Deg2Rad)); gm.SetFloat("_Noise", K("ground_noise")); gm.SetFloat("_NoiseM", K("ground_noise_m"));
            // EXP-2: rock breaks through on slopes well under the walk limit, in patches, and the faces are shaded so the ground has form in the fog
            gm.SetFloat("_RockFrom", 1f - Mathf.Cos(K("rock_from_deg") * Mathf.Deg2Rad)); gm.SetFloat("_RockFull", 1f - Mathf.Cos(K("rock_full_deg") * Mathf.Deg2Rad));
            gm.SetColor("_Rock2", new Color(0.9f, 0.88f, 0.86f) * K("rock_grey2")); gm.SetFloat("_RockFine", K("rock_fine")); gm.SetFloat("_RockEdge", Mathf.Max(0.01f, K("rock_edge"))); // EXP-3: two greys, a crisp broken line
            if (W.Lake.x > -1e4f) { gm.SetVector("_Lake", new Vector4(W.Lake.x, W.Lake.y, W.LakeR, Mathf.Max(0.1f, K("ice_soft_m")))); gm.SetColor("_Ice", new Color(0.72f, 0.84f, 1f) * K("ice_grey")); } // EXP-3: the ice is drawn by the ground (fog curve, soft snow edge), no disc
            gm.SetFloat("_RockBreak", K("rock_break")); gm.SetFloat("_Form", K("form")); gm.SetFloat("_FormPow", K("form_pow"));
            gm.SetVector("_Strata", new Vector4(K("strata_m"), K("strata_dip"), K("strata_warp_m"), K("strata_line"))); gm.SetFloat("_Ledge", K("strata_ledge")); // EXP-4: the rock in beds
            if (K("crease") > 0f) { gm.SetTexture("_Crease", Crease()); gm.SetVector("_CreaseK", new Vector4(K("crease"), W.Size, 0f, 0f)); }
            if (K("far_m") > 0f) FarGround(gm);
            Ter.materialTemplate = gm; Ter.drawInstanced = false; Ter.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Ter.transform.SetParent(transform); Ter.transform.position = new Vector3(0f, baseY, 0f); Ter.heightmapPixelError = 1f;
            Raider4Rig.GroundY = p => W.Sample(p.x, p.z);
            Material trunk = Tall(new Color(0.045f, 0.04f, 0.04f)), crown = Tall(new Color(0.02f, 0.028f, 0.03f)), rock = Tall(new Color(0.06f, 0.065f, 0.075f)); // EXP-1b: near-black
            foreach (var t in W.Rocks) Prim(PrimitiveType.Cube, t.p + Vector3.up * t.h * 0.15f, new Vector3(t.h, t.h * 0.7f, t.h * 0.8f), rock, false).transform.rotation = Quaternion.Euler(t.w * 0.05f, t.w, 0f);
            float cs = K("crown_share"), cr = K("crown_r_share");
            foreach (var t in W.Trees)
            {
                Prim(PrimitiveType.Cylinder, t.p + Vector3.up * (t.h * 0.5f - 1f), new Vector3(t.w, t.h * 0.5f, t.w), trunk, true);
                var c = new GameObject("Crown", typeof(MeshFilter), typeof(MeshRenderer));
                c.GetComponent<MeshFilter>().sharedMesh = Cone(); c.GetComponent<MeshRenderer>().sharedMaterial = crown;
                c.transform.SetParent(transform); c.transform.position = t.p + Vector3.up * (t.h * (1f - cs));
                c.transform.localScale = new Vector3(2f * cr * t.h, cs * t.h, 2f * cr * t.h);
            }
            Material metal = Tall(new Color(0.42f, 0.48f, 0.55f)), warm = Std(new Color(0.95f, 0.45f, 0.12f), 0.6f), nest = Tall(new Color(0.2f, 0.18f, 0.17f)); // EXP-3: plain props on the bench's fog shader
            foreach (var s in W.Spots)
            {
                if (s.kind == ExploreWorld.Start) MakeMast(s.p);
                if (s.kind == Metal) { float b = K("box_m"); Prim(PrimitiveType.Cube, s.p + Vector3.up * b * 0.4f, Vector3.one * b, metal, true); }
                if (s.kind == Warm)
                {
                    var c = Prim(PrimitiveType.Cube, s.p, Vector3.one, warm, false);
                    c.GetComponent<MeshFilter>().sharedMesh = Cone(); c.transform.localScale = new Vector3(2f * K("warm_r_m"), K("warm_h_m"), 2f * K("warm_r_m"));
                }
                if (s.kind == Metal || s.kind == Warm) Things.Add(new RadarThing { pos = s.p, kind = s.kind });
                if (s.kind != ExploreWorld.Nest) continue;
                Prim(PrimitiveType.Cylinder, s.p, new Vector3(6f, 0.3f, 6f), nest, false);
                for (int i = 0; i < (int)K("nest_raiders"); i++)
                {
                    var f = new Foe { nest = s.p, yaw = (float)rnd.NextDouble() * 360f, v = K("raider_v") };
                    f.host = new GameObject("Raider " + i).transform; f.host.SetParent(transform);
                    var p = s.p + RC(K("nest_wander_m") * 0.5f); p.y = W.Sample(p.x, p.z);
                    f.host.SetPositionAndRotation(p, Quaternion.Euler(0f, f.yaw, 0f)); f.goal = p;
                    f.body = Raider4Body.Attach(f.host.gameObject); if (f.body == null) continue;
                    f.rt = new RadarThing { pos = p, kind = Metal }; Things.Add(f.rt); foes.Add(f);
                }
            }
            Bowls.Clear(); foreach (var l in W.Lands) MakeLand(l);
            HunterHost = null; hunterBody = null;
            if (ExploreHunter.On && K("route_on") > 0.5f) // EXP-7: the hunter: one Raider4Body with a bench brain, asleep at its lair by the far ore
            {
                HunterHost = new GameObject("Hunter").transform; HunterHost.SetParent(transform); HunterHost.position = W.Lair;
                hunterBody = Raider4Body.Attach(HunterHost.gameObject);
                // its eye shows in the fog before its body does. EXP-8: it sits in the head (it follows the rig's head each tick)
                hunterEye = K("hunter_eye") > 0f ? Glow(HunterHost, new Vector3(0f, K("hunter_eye_up_m"), 0.5f), new Color(1f, 0.16f, 0.08f) * K("hunter_eye"), K("hunter_eye_m"), K("hunter_eye_reach"), 0f, 0f) : null;
            }
            if (W.HasPoor) // EXP-7: the near poor ore seam: a small heap of rust lumps beside the second light
            {
                var sm = Tall(new Color(0.3f, 0.13f, 0.07f));
                for (int i = 0; i < 4; i++) { float a = i * 1.6f; var c = Prim(PrimitiveType.Cube, W.PoorAt + new Vector3(Mathf.Cos(a) * 0.45f, 0.18f, Mathf.Sin(a) * 0.45f), new Vector3(0.55f, 0.4f, 0.5f), sm, false); c.transform.rotation = Quaternion.Euler(i * 11f, i * 77f, i * 7f); }
                if (K("poor_glow") > 0f) Glow(Mark(W.PoorAt + Vector3.up * 0.7f), Vector3.zero, new Color(0.85f, 0.3f, 0.1f) * K("poor_glow"), K("poor_glow_m"), K("poor_glow_reach"), 0f, 0f); // EXP-8: a faint rust glow so it can be found
            }
            MakeFire(); Cold = new ExploreCold(); sack = null; thinWas = false;
            var wg = new GameObject("Walker"); wg.transform.SetParent(transform); Walker = wg.transform;
            Mood();
            var kit = K("master") > 0.5f ? MasterKitLink.Load() : null; Body = null; // EXP-2: the character (CHAR-2 kit) in place of the capsule
            if (Guest) kit = null; // TERR-1: the guest brings its own body
            if (kit && kit.model) { skin = new GameObject("Master").transform; skin.SetParent(wg.transform, false); Body = GrandEngine.MasterBody.MasterBody.Attach(skin.gameObject, kit); Pitch = Knobs.Get("master_cam_pitch_deg", 12f); }
            if (Guest) skin = wg.transform;
            else if (!Body)
            {
                skin = Prim(PrimitiveType.Capsule, Vector3.zero, new Vector3(0.8f, 0.9f, 0.8f), Std(new Color(0.75f, 0.28f, 0.18f)), false).transform;
                skin.SetParent(wg.transform); skin.localPosition = Vector3.up * 0.9f;
            }
            // EXP-3: a small heat lamp, held out in front (so it lights the snow ahead and the character's front, not the legs the camera sees)
            if (!Guest || K("lamp") > 0f) Lamp(Body ? skin : wg.transform, Body ? new Vector3(0f, K("lamp_up_m"), K("lamp_fwd_m")) : Vector3.up * 1.3f, K("lamp_m"), K("lamp"), new Color(K("lamp_r"), K("lamp_g"), K("lamp_b")));
            if (!cam) cam = Camera.main;
            cam.farClipPlane = K("cam_far_m"); cam.clearFlags = CameraClearFlags.SolidColor;
            var st = W.Spots.Find(s => s.kind == ExploreWorld.Start).p; Put(st + new Vector3(4f, 0f, 0f));
            Ground.Use(W.Sample); Ground.SpeedSrc = W.SpeedOn; // TERR-1: the one ground function reads this world (only with ring1_ground_on 1)
            Col = null; T = 0f;
            if (K("colossus_on") > 0.5f) // EXP-4: it starts out past the big hill, as far as it likes to keep
            {
                var cm = Tall(new Color(0.03f, 0.034f, 0.04f)); cm.SetFloat("_Thin", K("colossus_thin")); cm.SetFloat("_FogK", K("colossus_fog"));
                float a = (float)rnd.NextDouble() * 6.2832f; var from = W.Bumps.Count > 0 ? new Vector3(W.HillTop.x, 0f, W.HillTop.y) : Walker.position;
                Col = ExploreColossus.Make(transform, W, cm, from + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * K("colossus_far_m"), a * Mathf.Rad2Deg);
                Glow(Col.Head, new Vector3(0f, -0.8f, 0f), new Color(K("colossus_light_r"), K("colossus_light_g"), K("colossus_light_b")) * K("colossus_light"), K("colossus_light_m"), K("colossus_glow_reach"), 0f, 0f, K("colossus_thin"));
            }
            Yaw = 0f; Follow();
            BuildMs = (float)sw.Elapsed.TotalMilliseconds;
        }

        void Update()
        {
            var kb = Keyboard.current; var ms = Mouse.current; if (kb == null || W == null) return;
            if (Guest) // TERR-1: the real Engineer does the walking, looking and shooting; the bench keeps the world, the cold and the tools
            {
                Tick(Time.deltaTime, Vector2.zero, Vector2.zero, kb.tabKey.isPressed, kb.lKey.isPressed, kb.nKey.wasPressedThisFrame, kb.mKey.isPressed, kb.eKey.isPressed);
                if (Cold != null) GrandEngine.Feel.FeelSound.WindLevel(!ExploreCold.On ? 0f : Cold.Losing ? Mathf.Clamp01(0.15f + 0.85f * Cold.Frost) : Cold.Frost * 0.5f);
                return;
            }
            var mv = new Vector2((kb.dKey.isPressed ? 1 : 0) - (kb.aKey.isPressed ? 1 : 0), (kb.wKey.isPressed ? 1 : 0) - (kb.sKey.isPressed ? 1 : 0));
            if (kb.escapeKey.wasPressedThisFrame) Cursor.lockState = CursorLockMode.None;
            if (ms != null && ms.leftButton.wasPressedThisFrame) Cursor.lockState = CursorLockMode.Locked;
            var lk = ms != null && Cursor.lockState == CursorLockMode.Locked ? ms.delta.ReadValue() * K("mouse_deg") : Vector2.zero;
            Tick(Time.deltaTime, mv, lk, kb.tabKey.isPressed, kb.lKey.isPressed, kb.nKey.wasPressedThisFrame, ms != null && ms.rightButton.isPressed, kb.eKey.isPressed);
            if (Cold != null) GrandEngine.Feel.FeelSound.WindLevel(!ExploreCold.On ? 0f : Cold.Losing ? Mathf.Clamp01(0.15f + 0.85f * Cold.Frost) : Cold.Frost * 0.5f); // the feel layer's wind, by the frost
        }

        public void Tick(float dt, Vector2 move, Vector2 look, bool tab, bool level, bool plant, bool mine = false, bool feed = false)
        {
            Yaw += look.x; Pitch = Mathf.Clamp(Pitch - look.y, -30f, 60f); T += dt;
            if (Guest) Walker.SetPositionAndRotation(Guest.position, Quaternion.Euler(0f, Guest.eulerAngles.y, 0f));
            if (tab && !RadarOn) { SweepT = 0f; Sweep(); }
            RadarOn = tab;
            if (tab && (SweepT += dt) >= K("radar_sweep_s")) { SweepT -= K("radar_sweep_s"); Sweep(); }
            var v = Quaternion.Euler(0f, Yaw, 0f) * Vector3.ClampMagnitude(new Vector3(move.x, 0f, move.y), 1f) * K("run_v") * (tab ? K("radar_slow") : 1f);
            v *= W.SpeedOn(Walker.position, v); // EXP-7: uphill is slower
            if (Cold != null) // EXP-5: the cold; down = no walking, then you wake at the start fire
            {
                var cp = Walker.position; bool up = Cold.Tick(W, ref cp, dt, mine, feed); if (!up) v = Vector3.zero;
                if (Cold.Woke) Put(cp);
                if (Guest) { if (Cold.Woke) GuestPut(Walker.position); else if (!up) GuestPut(downAt); else downAt = Guest.position; } // down in the cold: held where you fell
                if (Cold.HasDrop != (sack != null)) { if (sack) { Kill(sack); sack = null; } else sack = Prim(PrimitiveType.Cube, Cold.DropAt + Vector3.up * 0.25f, new Vector3(0.6f, 0.5f, 0.45f), Std(new Color(0.5f, 0.36f, 0.2f), 0.15f), false); if (sack && K("sack_glow") > 0f) { var sg = Glow(sack.transform, Vector3.up * 1.2f, new Color(0.55f, 0.8f, 1f) * K("sack_glow"), K("sack_glow_m"), K("sack_glow_reach"), K("sack_glow_pulse_s"), 0f); if (sg) sg.GetComponent<MeshRenderer>().sharedMaterial.SetVector("_Blink", new Vector4(K("sack_glow_pulse_s"), 0f, K("sack_glow_floor"), 1f)); } } // EXP-7: bigger, with a slow pulse // EXP-6: a small cold-blue glow so you can find it
                foreach (var b in Bowls) if (b.on != Cold.Burning(b.i)) SetBowl(b, !b.on);
                if (HunterHost) // EXP-7: the body follows the hunter's rules
                {
                    var h = Cold.Hunter; var hp = h.Placed ? h.At : W.Lair; hp.y = W.Sample(hp.x, hp.z); if (!h.Placed) h.Yaw = HunterHost.eulerAngles.y;
                    HunterHost.SetPositionAndRotation(hp, Quaternion.Euler(0f, h.Yaw, 0f));
                    if (hunterBody && hunterBody.Rig) hunterBody.Rig.Jerk = Mathf.Clamp01(h.RecoilT / Mathf.Max(0.1f, K("hunter_recoil_s")) * 1.5f); // EXP-8: it tips back from the lamp
                    if (hunterBody) { hunterBody.SetMove(hp, h.Yaw, h.Speed, 0f, null); if (!Application.isPlaying) hunterBody.Tick(dt); }
                    if (hunterEye && hunterBody && hunterBody.Rig && hunterBody.Rig.head) hunterEye.position = HeadEye(hunterBody.Rig.head, HunterHost.forward);
                }
            }
            bool thin = Col != null && Thin(T) > 0.02f; // EXP-5: as the far fog opens, a low sound from where the colossus is
            if (thin && !thinWas) Groan(); thinWas = thin;
            var f = Guest ? Walker.position : (Walker.position = W.Walk(Walker.position, v * dt, K("walk_slope_deg"), K("walker_r_m"))); // EXP-1b: glued to the ground, no falling
            camK = 1f - Mathf.Exp(-dt / Mathf.Max(1e-3f, K("cam_smooth_s")));
            if (Snow && !Application.isPlaying) { Snow.Simulate(dt, true, false, false); if (SnowNear) SnowNear.Simulate(dt, true, false, false); }
            if (!Guest && v.sqrMagnitude > 0.01f) skin.rotation = Quaternion.LookRotation(v);
            if (Body) { Body.AimPoint = Walker.position + skin.forward * 10f + Vector3.up * 1.4f; Body.SetMove(v.magnitude, 0f, false); Body.Tick(dt); }
            if (plant) MakeMast(Walker.transform.position);
            if (level) LevelStep(dt); else leveling = false;
            foreach (var e in foes) Wander(e, dt);
            if (Col != null) Col.Tick(dt, Walker.position);
            if (!Guest) Follow();
        }
        Vector3 downAt;
        // TERR-1: move the guest (a character controller will not be moved while it is on)
        public void GuestPut(Vector3 p)
        {
            if (!Guest) return; var cc = Guest.GetComponent<CharacterController>(); if (cc) cc.enabled = false;
            Guest.position = p; if (cc) cc.enabled = true; downAt = p;
        }
        // TERR-1: the bench's fog, sky colour and snow round the REAL camera (called after the game's camera has moved)
        public void GuestLook(Camera c)
        {
            if (!c || W == null) return; cam = c; c.clearFlags = CameraClearFlags.SolidColor; c.farClipPlane = K("cam_far_m");
            FogAndSnow(c.transform.position, c.transform.rotation, Walker.position);
        }

        public void Put(Vector3 p)
        {
            Walker.position = new Vector3(p.x, W.Sample(p.x, p.z), p.z); camSnap = true;
        }

        void Sweep()
        {
            var at = Walker.transform.position; float heard = K("radar_heard_m");
            Radar.Sweep(at, K("radar_range_m"), K("radar_move_m"), Things, Blips);
            if (heard > 0f) foreach (var e in foes) if (Vector2.Distance(new Vector2(e.host.position.x, e.host.position.z), new Vector2(at.x, at.z)) <= heard) { e.goal = at; e.pause = 0f; e.v = K("raider_heard_v"); }
        }

        void Wander(Foe e, float dt)
        {
            var p = e.host.position; var to = e.goal - p; to.y = 0f; float sp = 0f, turn = 0f;
            if (e.pause > 0f) e.pause -= dt;
            else if (to.magnitude < 1.5f) { e.pause = K("raider_pause_s"); e.goal = e.nest + RC(K("nest_wander_m")); e.v = K("raider_v"); }
            else
            {
                float want = Radar.Bearing(to), ny = Mathf.MoveTowardsAngle(e.yaw, want, K("raider_turn_dps") * dt);
                turn = Mathf.DeltaAngle(e.yaw, ny) / Mathf.Max(dt, 1e-4f); e.yaw = ny;
                if (Mathf.Abs(Mathf.DeltaAngle(e.yaw, want)) < 45f) { sp = e.v; p += Quaternion.Euler(0f, e.yaw, 0f) * Vector3.forward * sp * dt; }
            }
            p.y = W.Sample(p.x, p.z); e.host.SetPositionAndRotation(p, Quaternion.Euler(0f, e.yaw, 0f)); e.rt.pos = p;
            e.body.SetMove(p, e.yaw, sp, turn, null);
            if (!Application.isPlaying) e.body.Tick(dt); // in play its LateUpdate steps it
        }

        void LevelStep(float dt)
        {
            var f = Walker.transform.position;
            if (!leveling) { leveling = true; lvT = 0f; lvTarget = Snap(W.Sample(f.x, f.z), K("level_step_m")); }
            float remain = Mathf.Max(dt, K("level_s") - lvT); lvT += dt; // every cell arrives together after explore_level_s
            var b = Level(W.H, W.H0, W.Cell, new Vector2(f.x, f.z), K("level_r_m"), lvTarget, Mathf.Min(1f, dt / remain), K("level_max_m"));
            Ter.terrainData.SetHeights(b.x, b.y, Norm(b.x, b.y, b.width, b.height));
        }

        // EXP-1b mood (bench only; the ring 1 fog knobs are read, never changed): late dusk in a blizzard
        Color Sky => new Color(K("sky_r"), K("sky_g"), K("sky_b"));
        void Lamp(Transform on, Vector3 at, float range, float power, Color? col = null)
        {
            var l = new GameObject("Lamp").AddComponent<Light>(); l.transform.SetParent(on, false); l.transform.localPosition = at;
            l.type = LightType.Point; l.range = range; l.intensity = power; l.color = col ?? new Color(1f, 0.62f, 0.3f); l.shadows = LightShadows.None;
        }
        void Mood()
        {
            foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None))
                if (l.type == LightType.Directional) { l.intensity = K("sun"); l.color = new Color(0.62f, 0.72f, 1f); l.shadows = LightShadows.None; l.transform.rotation = Quaternion.Euler(K("sun_up_deg"), 215f, 0f); }
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = Sky * K("ambient");
            Snow = MakeSnow("Snow", K("snow_box_m"), (int)K("snow_count"), K("snow_streak_s"));
            SnowNear = K("snow_near_count") >= 1f ? MakeSnow("Snow near", K("snow_near_box_m"), (int)K("snow_near_count"), K("snow_near_streak_s")) : null; // EXP-3: a dense layer right round the camera
        }
        ParticleSystem MakeSnow(string name, float box, int count, float streak)
        {
            float fall = K("snow_fall_v"), life = box / fall;
            var Snow = new GameObject(name).AddComponent<ParticleSystem>(); Snow.transform.SetParent(transform);
            Snow.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var m = Snow.main; m.loop = true; m.prewarm = true; m.maxParticles = count; m.startLifetime = life; m.startSpeed = 0f;
            m.startSize = new ParticleSystem.MinMaxCurve(K("snow_size_m") * 0.5f, K("snow_size_m")); m.simulationSpace = ParticleSystemSimulationSpace.World;
            m.startColor = new Color(0.8f, 0.86f, 0.95f, 0.9f);
            var em = Snow.emission; em.rateOverTime = count / life;
            var sh = Snow.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = Vector3.one * box;
            var vl = Snow.velocityOverLifetime; vl.enabled = true; vl.space = ParticleSystemSimulationSpace.World;
            vl.x = K("snow_wind_v"); vl.y = -fall; vl.z = K("snow_wind_v") * 0.35f;
            var fs = flake ? flake : Resources.Load<Shader>("Explore/ExploreFlake"); // EXP-2: small soft round points (EXP-3: in Resources, so a built player has it)
            var pm = new Material(fs ? fs : Shader.Find("Universal Render Pipeline/Particles/Unlit")); pm.SetColor("_BaseColor", Color.white);
            var pr = Snow.GetComponent<ParticleSystemRenderer>(); pr.sharedMaterial = pm;
            pr.maxParticleSize = K("snow_max_screen"); // EXP-2: round points; perspective makes far ones small
            if (streak > 0f) { pr.renderMode = ParticleSystemRenderMode.Stretch; pr.lengthScale = 1f; pr.velocityScale = streak; pr.cameraVelocityScale = 0f; } // EXP-5: the near layer streaks longer (falling snow, not stars) // EXP-3: a slight streak along the fall
            else pr.renderMode = ParticleSystemRenderMode.Billboard;
            Snow.Play(); return Snow;
        }

        void MoveSnow(ParticleSystem ps, float box, Vector3 p, Quaternion q)
        {
            var sp = p + q * Vector3.forward * box * 0.3f + Vector3.up * box * 0.2f; float far = box * 0.5f;
            bool jumped = (sp - ps.transform.position).sqrMagnitude > far * far; ps.transform.position = sp;
            if (jumped) { ps.Simulate(box / K("snow_fall_v"), true, true, false); ps.Play(); } // a teleport (Put): refill the box at once
        }

        public void MakeMast(Vector3 at)
        {
            float h = K("mast_h_m"); at.y = W.Sample(at.x, at.z);
            Prim(PrimitiveType.Cylinder, at + Vector3.up * h * 0.5f, new Vector3(0.15f, h * 0.5f, 0.15f), Tall(new Color(0.5f, 0.5f, 0.52f)), false);
            var top = Prim(PrimitiveType.Sphere, at + Vector3.up * h, Vector3.one * 0.5f, Std(new Color(1f, 0.85f, 0.5f), 2f), false);
            Lamp(top.transform, Vector3.zero, K("mast_light_m"), K("mast_lamp"));
            if (K("mast_glow") > 0f) Glow(top.transform, Vector3.zero, new Color(1f, 0.62f, 0.3f) * K("mast_glow"), K("mast_glow_m"), K("glow_reach"), 0f, 0f); // EXP-4: your own masts show through the fog too
            Masts.Add(at);
        }

        public void Follow()
        {
            var feet = Walker.position; var q = Quaternion.Euler(Pitch, Yaw, 0f);
            bool m1 = Body && K("cam_master") > 0.5f; // EXP-2: the CAM-1 moving framing (master_cam_*) when the character is in
            var pivot = feet + Vector3.up * (m1 ? Knobs.Get("master_cam_up_m", 1.8f) : Knobs.Get("fight_cam_up_m", 2.1f)) + Quaternion.Euler(0f, Yaw, 0f) * Vector3.right * (m1 ? Knobs.Get("master_cam_right_m", 0.4f) : Knobs.Get("fight_cam_right_m", 1f));
            var p = pivot - (m1 ? Quaternion.Euler(0f, Yaw, 0f) : q) * Vector3.forward * (m1 ? Knobs.Get("master_cam_back_m", 1.85f) : Knobs.Get("fight_cam_back_m", 4f));
            float gy = W.Sample(p.x, p.z), want = Mathf.Max(p.y, gy + 0.5f); // EXP-1b: the camera's height (ground push included) follows through a short smoothing
            camY = camSnap ? want : camY + (want - camY) * camK; camSnap = false; p.y = Mathf.Max(camY, gy + 0.15f);
            cam.transform.SetPositionAndRotation(p, q); cam.fieldOfView = m1 ? Knobs.Get("master_cam_fov", 70f) : Knobs.Get("fight_cam_fov", 60f);
            FogAndSnow(p, q, feet);
        }
        void FogAndSnow(Vector3 p, Quaternion q, Vector3 feet)
        {
            float s = K("fog_start_m"), e = FogEnd = Mathf.Max(s + 1f, K("fog_end_m")) * FogMult(p.y); // EXP-4: the fog thins with the camera's height (x explore_fog_high_mult on the big hill's top)
            Shader.SetGlobalFloat("_ExpFogEase", K("fog_ease")); Shader.SetGlobalFloat("_ExpT", T); Shader.SetGlobalFloat("_ExpThin", Col != null ? Thin(T) : 0f);
            // EXP-2: the bench's own fog: gone by about 80 m, near shapes clear (the curve)
            Shader.SetGlobalFloat("_ExpFogCurve", K("fog_curve")); Shader.SetGlobalVector("_ExpFlake2", new Vector4(Mathf.Clamp(K("snow_fade_from"), 0.01f, 0.99f), Mathf.Clamp01(K("snow_far_dim")), 0f, 0f)); Shader.SetGlobalVector("_ExpFlake", new Vector4(K("snow_near_m"), K("snow_bright"), K("snow_soft"), Mathf.Max(1f, K("snow_far_m"))));
            Shader.SetGlobalVector("_ExpFog", new Vector4(s, e, K("fog_tall_m"), feet.y));
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogEndDistance = e;
            // EXP-3: things on Unity's own material (the character, raiders, lamps' glow) only know a straight-line fog: start it later, so the line
            // crosses the bench's curve at half fog and at the end (within about 0.1 of the curve in between)
            RenderSettings.fogStartDistance = e - 2f * (e - (s + (e - s) * Mathf.Pow(0.5f, 1f / Mathf.Max(0.1f, K("fog_curve")))));
            RenderSettings.fogColor = cam.backgroundColor = Sky; // EXP-1b: dark blue-grey dusk, the bench's own colour
            if (!Snow) return;
            MoveSnow(Snow, K("snow_box_m"), p, q); if (SnowNear) MoveSnow(SnowNear, K("snow_near_box_m"), p, q);
            Shader.SetGlobalVector("_ExpFog", new Vector4(s, e, K("fog_tall_m"), feet.y));
        }

        // EXP-4: a light that shows through the fog further than its shape (Resources/Explore/ExploreGlow): size m, fog reach = the fog end x this,
        // blink period s (0 = steady) and phase; thin = how much the far fog's swell lengthens its reach (the colossus)
        public Transform Glow(Transform on, Vector3 at, Color c, float size, float reach, float period, float phase, float thin = 0f)
        {
            var sh = glow ? glow : Resources.Load<Shader>("Explore/ExploreGlow"); if (!sh) return null;
            if (!quad) { quad = new Mesh(); quad.SetVertices(new[] { new Vector3(-0.5f, -0.5f), new Vector3(0.5f, -0.5f), new Vector3(0.5f, 0.5f), new Vector3(-0.5f, 0.5f) }); quad.SetTriangles(new[] { 0, 2, 1, 0, 3, 2 }, 0); quad.bounds = new Bounds(Vector3.zero, Vector3.one * 40f); }
            var g = new GameObject("Glow", typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(on, false); g.transform.localPosition = at;
            var m = new Material(sh); m.SetColor("_BaseColor", c); m.SetVector("_Size", new Vector4(size, K("glow_min_screen"), reach, thin)); m.SetVector("_Blink", new Vector4(period, phase, K("glow_blink_floor"), K("glow_blink_sharp")));
            g.GetComponent<MeshFilter>().sharedMesh = quad; g.GetComponent<MeshRenderer>().sharedMaterial = m; return g.transform;
        }

        // EXP-4: the far things, as dark stand-in shapes on the bench's fog shader (real models come later from Art)
        void MakeLand(ExploreWorld.Land l)
        {
            var root = new GameObject(l.kind == LMast ? "Far mast" : l.kind == LRing ? "Far ring" : "Far wreck").transform; root.SetParent(transform);
            root.SetPositionAndRotation(l.p, Quaternion.Euler(0f, l.yaw, 0f)); var dark = Tall(new Color(0.045f, 0.048f, 0.055f));
            Transform Box(Vector3 p, Vector3 sz, Vector3 eul) { var g = Prim(PrimitiveType.Cube, Vector3.zero, sz, dark, false).transform; g.SetParent(root, false); g.localPosition = p; g.localRotation = Quaternion.Euler(eul); return g; }
            Transform Arc(float r, float tube, float a0, float a1, Vector3 p, Vector3 eul)
            {
                var g = new GameObject("Arc", typeof(MeshFilter), typeof(MeshRenderer)).transform; g.SetParent(root, false); g.localPosition = p; g.localRotation = Quaternion.Euler(eul);
                g.GetComponent<MeshFilter>().sharedMesh = ArcMesh(r, tube, a0, a1); g.GetComponent<MeshRenderer>().sharedMaterial = dark; return g;
            }
            if (l.kind == LMast) // a tall lattice of a mast: a leaning column in three thinner lengths, cross arms, a slow warm blink on top
            {
                float h = K("lmast_h_m"), w = K("lmast_w_m"); var lean = new Vector3(2.5f, 0f, 1.5f);
                for (int i = 0; i < 3; i++) Box(Quaternion.Euler(lean) * Vector3.up * h * (i + 0.5f) / 3f, new Vector3(w * (1f - 0.28f * i), h / 3f + 0.2f, w * (1f - 0.28f * i)), lean);
                foreach (float f in new[] { 0.55f, 0.72f, 0.88f }) Box(Quaternion.Euler(lean) * Vector3.up * h * f, new Vector3(w * (4.5f - 3f * f), w * 0.25f, w * 0.25f), lean + Vector3.up * f * 70f);
                Glow(Mark(l.light), Vector3.zero, Color.Lerp(new Color(1f, 0.55f, 0.22f), new Color(0.8f, 0.86f, 1f), l.warm || K("route_on") < 0.5f ? 0f : K("liar_tint")) * K("lmast_light"), K("lmast_light_m"), K("glow_reach"), K("lmast_blink_s"), (l.p.x * 0.37f) % 1f); // the one light that blinks
            }
            if (l.kind == LRing) // a broken halo standing out of the snow: most of a ring, its foot buried, a piece of it lying beside
            {
                float r = K("ring_r_m"), tb = K("ring_tube_m");
                Arc(r, tb, -25f, 150f, Vector3.up * r * 0.25f, new Vector3(0f, 90f, 0f) + Vector3.right * 7f);
                Arc(r, tb, 172f, 205f, Vector3.up * r * 0.25f, new Vector3(0f, 90f, 0f) + Vector3.right * 7f);
                Arc(r, tb, 0f, 38f, new Vector3(r * 0.7f, tb * 0.2f, -r * 0.5f), new Vector3(84f, 40f, 0f));
                Glow(Mark(l.light), Vector3.zero, new Color(1f, 0.62f, 0.3f) * K("ring_light"), K("ring_light_m"), K("glow_reach"), 0f, 0f); // EXP-5: a steady light hanging in the halo
            }
            if (l.kind == LWreck) // a dark hull, nose down in the snow, ribs open to the sky, one dim light still on low in it
            {
                float n = K("wreck_len_m"), w = n * 0.19f, hh = n * 0.15f; // a long low hull with a broken back: the nose down, the tail up
                Box(new Vector3(0f, hh * 0.3f, n * 0.2f), new Vector3(w, hh, n * 0.46f), new Vector3(8f, 0f, 11f));
                Box(new Vector3(w * 0.15f, hh * 0.55f, -n * 0.27f), new Vector3(w * 0.85f, hh * 0.85f, n * 0.34f), new Vector3(-12f, 9f, -6f));
                Box(new Vector3(w * 0.15f, hh * 1.7f, -n * 0.38f), new Vector3(w * 0.1f, hh * 1.6f, n * 0.14f), new Vector3(-30f, 9f, -6f)); // the fin
                for (int i = 0; i < 5; i++) Arc(w * 0.6f, n * 0.018f, 15f - i * 5f, 180f + i * 3f, new Vector3(0f, hh * 0.15f, -n * 0.02f - n * 0.03f * i), new Vector3(-4f * i, i * 3f, 4f * i)); // bare ribs where it broke
                Box(new Vector3(0f, K("wreck_light_up_m") * 0.5f, 0f), new Vector3(0.5f, K("wreck_light_up_m"), 0.5f), new Vector3(3f, 0f, -4f)); // EXP-5: a bent spar carries its light up where you can see it
                Glow(Mark(l.light), Vector3.zero, new Color(1f, 0.42f, 0.2f) * K("wreck_light"), K("wreck_light_m"), K("glow_reach"), 0f, 0f); // EXP-5: steady (only the mast blinks)
            }
            if (ExploreCold.BrazierOn && K("route_on") > 0.5f) MakeBowl(l);
            else if (l.warm) Lamp(Mark(l.seam != 0 ? Vector3.Lerp(l.p, l.seamAt, 0.75f) + Vector3.up * 3f : l.p + Vector3.up * 3f + Quaternion.Euler(0f, l.yaw, 0f) * Vector3.right * 4f), Vector3.zero, K("spot_warm_m") * 1.6f, K("spot_lamp")); // EXP-5: a real warm spot: its snow glows as far as the warmth goes
            if (l.seam != 0) // EXP-5: a seam to mine: a low heap of dark lumps (coal black, ore rust)
            {
                var sm = Tall(l.seam == 1 ? new Color(0.012f, 0.012f, 0.014f) : new Color(0.3f, 0.13f, 0.07f)); var r5 = new System.Random(W.Seed + 91 + l.seam);
                for (int i = 0; i < 9; i++)
                {
                    float a = i * 0.7f, d = 0.25f + 0.2f * i, sz = Mathf.Lerp(0.5f, 1.1f, (float)r5.NextDouble());
                    var c = Prim(PrimitiveType.Cube, l.seamAt + new Vector3(Mathf.Cos(a) * d, sz * 0.25f, Mathf.Sin(a) * d), new Vector3(sz, sz * 0.7f, sz * 0.85f), sm, false);
                    c.transform.rotation = Quaternion.Euler((float)r5.NextDouble() * 30f, (float)r5.NextDouble() * 360f, (float)r5.NextDouble() * 30f);
                }
            }
        }
        Transform Mark(Vector3 at) { var g = new GameObject("Mark").transform; g.SetParent(transform); g.position = at; return g; }

        // EXP-6: a brazier beside each far thing: a dark bowl on three legs. Unfed: a pilot ember and a small pool of light. Fed (hold E,
        // 1 coal): a flame, a wide warm pool, and a tall thin column of lit smoke you can see from further than the pilot.
        // The light that lies has the bowl and nothing in it.
        void MakeBowl(ExploreWorld.Land l)
        {
            var b = new Bowl { i = W.Lands.FindIndex(x => x.p == l.p), at = l.fireAt }; var iron = Tall(new Color(0.05f, 0.05f, 0.06f)); var m = Mark(l.fireAt);
            for (int k = 0; k < 3; k++) { float a = k * 2.094f; var leg = Prim(PrimitiveType.Cube, l.fireAt + new Vector3(Mathf.Cos(a) * 0.45f, 0.45f, Mathf.Sin(a) * 0.45f), new Vector3(0.12f, 0.95f, 0.12f), iron, false); leg.transform.rotation = Quaternion.Euler(Mathf.Sin(a) * 14f, 0f, -Mathf.Cos(a) * 14f); }
            var bowl = Prim(PrimitiveType.Cube, l.fireAt + Vector3.up * 1.25f, Vector3.one, iron, false); bowl.GetComponent<MeshFilter>().sharedMesh = Cone(); bowl.transform.localScale = new Vector3(1.5f, -0.5f, 1.5f); // a cone, tip down
            Bowls.Add(b); if (!l.warm) return;
            b.ember = Glow(m, Vector3.up * 1.35f, new Color(1f, 0.4f, 0.12f) * K("pilot_glow"), K("pilot_glow_m"), 1f, 0f, 0f);
            b.lamp = new GameObject("Lamp").AddComponent<Light>(); b.lamp.transform.SetParent(m, false); b.lamp.transform.localPosition = Vector3.up * 2.2f;
            b.lamp.type = LightType.Point; b.lamp.color = new Color(1f, 0.62f, 0.3f); b.lamp.shadows = LightShadows.None;
            var fsh = Resources.Load<Shader>("Explore/ExploreFlame"); // EXP-7: the flame: three crossed planes that lick and flicker
            if (fsh)
            {
                if (!flameMesh)
                {
                    flameMesh = new Mesh(); var vs = new List<Vector3>(); var uv = new List<Vector2>(); var tr = new List<int>();
                    for (int k = 0; k < 3; k++)
                    {
                        float a = k * Mathf.PI / 3f, cx = Mathf.Cos(a) * 0.5f, cz = Mathf.Sin(a) * 0.5f; int o = vs.Count;
                        vs.Add(new Vector3(-cx, 0f, -cz)); vs.Add(new Vector3(cx, 0f, cz)); vs.Add(new Vector3(cx, 1f, cz)); vs.Add(new Vector3(-cx, 1f, -cz));
                        uv.Add(new Vector2(0f, k / 3f)); uv.Add(new Vector2(1f, k / 3f)); uv.Add(new Vector2(1f, k / 3f)); uv.Add(new Vector2(0f, k / 3f)); // uv.y: this plane's own flicker phase
                        tr.AddRange(new[] { o, o + 2, o + 1, o, o + 3, o + 2 });
                    }
                    flameMesh.SetVertices(vs); flameMesh.SetUVs(0, uv); flameMesh.SetTriangles(tr, 0); flameMesh.bounds = new Bounds(Vector3.up, Vector3.one * 4f);
                }
                b.flame = new GameObject("Flame", typeof(MeshFilter), typeof(MeshRenderer)); b.flame.transform.SetParent(m, false); b.flame.transform.localPosition = Vector3.up * 1.2f;
                var fm = new Material(fsh); fm.SetColor("_BaseColor", new Color(1f, 0.5f, 0.16f) * K("flame_light")); fm.SetVector("_Size", new Vector4(K("flame_h_m"), K("flame_w_m"), 1f, (l.p.x * 0.13f) % 6f));
                b.flame.GetComponent<MeshFilter>().sharedMesh = flameMesh; b.flame.GetComponent<MeshRenderer>().sharedMaterial = fm;
            }
            var sh = Resources.Load<Shader>("Explore/ExploreColumn");
            if (sh && K("column_light") > 0f)
            {
                if (!colMesh) { colMesh = new Mesh(); colMesh.SetVertices(new[] { new Vector3(-0.5f, -0.5f), new Vector3(0.5f, -0.5f), new Vector3(0.5f, 0.5f), new Vector3(-0.5f, 0.5f) }); colMesh.SetTriangles(new[] { 0, 2, 1, 0, 3, 2 }, 0); colMesh.bounds = new Bounds(Vector3.zero, Vector3.one * 400f); }
                b.column = new GameObject("Column", typeof(MeshFilter), typeof(MeshRenderer)); b.column.transform.SetParent(m, false); b.column.transform.localPosition = Vector3.up * 1.6f;
                var cm = new Material(sh); cm.SetColor("_BaseColor", new Color(1f, 0.55f, 0.25f) * K("column_light")); cm.SetVector("_Size", new Vector4(K("column_h_m"), K("column_w_m"), K("column_reach"), K("column_rise"))); cm.SetFloat("_Min", K("column_min_screen"));
                cm.SetVector("_Wind", new Vector4(1f, 0.35f, K("column_lean_m"), K("column_widen"))); // EXP-7: slow lit smoke that leans downwind and widens
                b.column.GetComponent<MeshFilter>().sharedMesh = colMesh; b.column.GetComponent<MeshRenderer>().sharedMaterial = cm;
            }
            // EXP-8: a FED brazier is a clearly bigger, warmer light than a pilot from far off (the smoke column is gone: it did not read)
            if (K("brazier_fed_glow") > 0f) b.fed = Glow(m, Vector3.up * K("brazier_fed_glow_up_m"), new Color(1f, 0.5f, 0.16f) * K("brazier_fed_glow"), K("brazier_fed_glow_m"), K("glow_reach"), 0f, 0f);
            b.on = true; SetBowl(b, false);
        }
        // the middle of the head's own shape, pushed a little to its front
        static Vector3 HeadEye(Transform head, Vector3 fwd)
        {
            var r = head.GetComponentInChildren<Renderer>(); var c = r ? r.bounds.center : head.position;
            return c + fwd * (r ? Mathf.Min(r.bounds.extents.x, r.bounds.extents.z) * K("hunter_eye_fwd") : 0.3f);
        }
        public void SetBowl(Bowl b, bool on)
        {
            b.on = on; if (!b.lamp) return;
            b.lamp.range = (on ? K("brazier_fed_m") : K("spot_warm_m")) * 1.6f; b.lamp.intensity = on ? K("brazier_lamp") : K("pilot_lamp");
            if (b.flame) b.flame.SetActive(on); if (b.column) b.column.SetActive(on); if (b.fed) b.fed.gameObject.SetActive(on);
        }

        // EXP-5: the start fire (the plain-start fire is on the held thu-pack branch, so this is a bench fire with the same warm glow):
        // a ring of dark stones, a glowing heap, a lamp, and a light you can find through the fog on the way home
        void MakeFire()
        {
            var at = W.Fire; var stone = Tall(new Color(0.07f, 0.07f, 0.08f)); var ember = Std(new Color(1f, 0.36f, 0.08f), 1.1f);
            for (int i = 0; i < 8; i++) { float a = i * 0.785f; Prim(PrimitiveType.Cube, at + new Vector3(Mathf.Cos(a) * 0.8f, 0.12f, Mathf.Sin(a) * 0.8f), new Vector3(0.4f, 0.3f, 0.35f), stone, false).transform.rotation = Quaternion.Euler(0f, a * 57f, 8f); }
            var h = Prim(PrimitiveType.Cube, at, Vector3.one, ember, false); h.GetComponent<MeshFilter>().sharedMesh = Cone(); h.transform.localScale = new Vector3(0.9f, 0.45f, 0.9f);
            var m = Mark(at + Vector3.up * 1.2f); Lamp(m, Vector3.zero, K("fire_warm_m") * 2f, K("fire_lamp"));
            Glow(m, Vector3.zero, new Color(1f, 0.5f, 0.18f) * K("fire_light"), K("fire_light_m"), K("glow_reach"), 0f, 0f);
        }
        void Groan()
        {
            Groans++; if (!Application.isPlaying || K("colossus_groan") <= 0f) return;
            if (!groan) { float lp = 0f; uint sd = 88172645; groan = GrandEngine.Feel.FeelSound.Make("explore groan", 6f, (t, k) => { sd ^= sd << 13; sd ^= sd >> 17; sd ^= sd << 5; lp += ((sd / 4294967296f * 2f - 1f) - lp) * 0.004f; float sw = Mathf.Sin(k * Mathf.PI); return (Mathf.Sin(6.2832f * (41f - 6f * k) * t) * 0.5f + Mathf.Sin(6.2832f * (61.5f - 9f * k) * t) * 0.3f + lp * 6f) * sw * sw * 0.8f; }); }
            if (!voice) { voice = gameObject.AddComponent<AudioSource>(); voice.playOnAwake = false; voice.spatialBlend = 0f; }
            var d = Col.Pos - cam.transform.position; voice.panStereo = Mathf.Clamp(Vector3.Dot(cam.transform.right, d.normalized), -1f, 1f) * 0.8f;
            voice.volume = Sfx.Volume * K("colossus_groan"); voice.clip = groan; voice.Play();
        }
        // EXP-5: the ring 1 bars in their ring 1 place (Sack.WarmBar and HealthBar: same rects, same colours), and the feel layer's frost
        public void DrawCold(Action<Rect, Color> box, float sw, float sh)
        {
            if (Cold == null || !ExploreCold.On) return; float s = sh / 1080f, w1 = Knobs.Get("ring1_warm_warn1_s", 30f), w2 = Knobs.Get("ring1_warm_warn2_s", 10f);
            void Bar(Rect r, float fill, Color c) { box(r, new Color(0f, 0f, 0f, 0.6f)); box(new Rect(r.x + 2, r.y + 2, (r.width - 4) * Mathf.Clamp01(fill), r.height - 4), c); }
            bool blink = Mathf.Repeat(T, 0.6f) < 0.3f; float v = Cold.Warm, hp = Cold.Down > 0f ? 0f : Cold.Hp / ExploreCold.MaxHp;
            var c1 = v <= w2 ? new Color(1f, 0.25f, 0.2f) : v <= w1 ? new Color(1f, 0.6f, 0.2f) : new Color(0.6f, 0.85f, 1f);
            Bar(new Rect(24f * s, 900f * s, 220f, 14f), Cold.Share, v <= w2 && blink ? c1 * 0.5f : c1);
            var c2 = hp < 0.25f ? new Color(1f, 0.25f, 0.2f) : hp < 0.5f ? new Color(0.85f, 0.65f, 0.3f) : new Color(0.9f, 0.88f, 0.8f);
            Bar(new Rect(24f * s + 232f, 900f * s, 220f, 14f), hp, hp < 0.25f && blink ? c2 * 0.5f : c2);
            if (ExploreCold.BrazierOn) // EXP-6: the sack as ten pips over the bars: coal black, ore rust, empty dim (coal is what you spend on the road)
                for (int i = 0; i < ExploreCold.Cap; i++)
                {
                    var r = new Rect(24f * s + i * 18f, 900f * s - 22f, 14f, 14f); box(r, new Color(0f, 0f, 0f, 0.6f));
                    if (i < Cold.Load) box(new Rect(r.x + 2, r.y + 2, 10f, 10f), i < Cold.Coal ? new Color(0.75f, 0.78f, 0.82f) : new Color(0.8f, 0.36f, 0.16f));
                }
        }
        public float FrostK => Cold == null ? 0f : Cold.Frost * Knobs.Get("feel_cold_str", 1f);
        // part of a ring in the XY plane (angles in degrees, 0 = +x), square in section, flat shaded, seen from both sides
        static Mesh ArcMesh(float r, float tube, float a0, float a1)
        {
            var v = new List<Vector3>(); var t = new List<int>(); int segs = Mathf.Max(2, Mathf.CeilToInt(Mathf.Abs(a1 - a0) / 7f));
            Vector3 P(float a, int c) { c &= 3; float rr = r + (c == 0 || c == 3 ? -0.5f : 0.5f) * tube; return new Vector3(Mathf.Cos(a * Mathf.Deg2Rad) * rr, Mathf.Sin(a * Mathf.Deg2Rad) * rr, (c < 2 ? -0.5f : 0.5f) * tube); }
            void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d) { foreach (var q in new[] { a, b, c, a, c, d, a, c, b, a, d, c }) { t.Add(v.Count); v.Add(q); } }
            for (int i = 0; i < segs; i++)
            {
                float a = Mathf.Lerp(a0, a1, i / (float)segs), b = Mathf.Lerp(a0, a1, (i + 1) / (float)segs);
                for (int c = 0; c < 4; c++) Quad(P(a, c), P(a, c + 1), P(b, c + 1), P(b, c));
            }
            Quad(P(a0, 0), P(a0, 1), P(a0, 2), P(a0, 3)); Quad(P(a1, 0), P(a1, 1), P(a1, 2), P(a1, 3));
            var m = new Mesh(); m.SetVertices(v); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds(); return m;
        }

        // EXP-4: the ground goes on past the square's edge (explore_far_m, coarse), so from a height the far ground fades into the fog
        // instead of ending in a line. It lies a little under the real ground where the two overlap.
        void FarGround(Material gm)
        {
            float far = K("far_m"), c = Mathf.Max(4f, K("far_cell_m")); int n = Mathf.CeilToInt((W.Size + 2f * far) / c) + 1, i0 = Mathf.FloorToInt(far / c) + 1, i1 = Mathf.CeilToInt((far + W.Size) / c) - 1;
            var v = new Vector3[n * n]; var t = new List<int>();
            for (int z = 0; z < n; z++) for (int x = 0; x < n; x++)
            {
                float wx = x * c - far, wz = z * c - far; bool inside = wx > 0f && wz > 0f && wx < W.Size && wz < W.Size;
                v[z * n + x] = new Vector3(wx, W.Ground(wx, wz) - (inside ? 0.6f : 0f), wz);
            }
            for (int z = 0; z < n - 1; z++) for (int x = 0; x < n - 1; x++)
            {
                if (x >= i0 && x + 1 <= i1 && z >= i0 && z + 1 <= i1) continue; // well inside the square: the terrain is there
                int a = z * n + x; t.Add(a); t.Add(a + n); t.Add(a + 1); t.Add(a + 1); t.Add(a + n); t.Add(a + n + 1);
            }
            var m = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; m.SetVertices(v); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds();
            var g = new GameObject("Far ground", typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(transform);
            g.GetComponent<MeshFilter>().sharedMesh = m; var r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = gm; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        // EXP-4: a map of the ground's hollows (1 = a deep crease), from the height map: how far a point lies under the mean of the ground round it
        Texture2D Crease()
        {
            int n = W.N, r = Mathf.Max(1, (int)K("crease_r_cells")); float gain = 1f / Mathf.Max(0.05f, K("crease_m")); var px = new byte[n * n];
            for (int z = 0; z < n; z++) for (int x = 0; x < n; x++)
            {
                int x0 = Mathf.Max(0, x - r), x1 = Mathf.Min(n - 1, x + r), z0 = Mathf.Max(0, z - r), z1 = Mathf.Min(n - 1, z + r);
                float mean = (W.H[z, x0] + W.H[z, x1] + W.H[z0, x] + W.H[z1, x] + W.H[z0, x0] + W.H[z0, x1] + W.H[z1, x0] + W.H[z1, x1]) * 0.125f;
                px[z * n + x] = (byte)(255f * Mathf.Clamp01((mean - W.H[z, x]) * gain));
            }
            var tex = new Texture2D(n, n, TextureFormat.R8, false, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear }; tex.SetPixelData(px, 0); tex.Apply(false); return tex;
        }

        // the radar screen as plain boxes, heading up: OnGUI draws them, the capture tool paints them into its stills
        public void DrawRadar(Action<Rect, Color> box, float sw)
        {
            float px = K("radar_px"), x0 = sw - px - 16f, y0 = 16f, c = px * 0.5f, range = K("radar_range_m"), T = K("radar_sweep_s"), sb = 360f * SweepT / T;
            var f = Walker.transform.position; var inv = Quaternion.Euler(0f, -Yaw, 0f);
            Vector2 Scr(Vector3 w, float clampR) { var d = inv * (w - f); var v = new Vector2(d.x, -d.z) * (c / range); if (v.magnitude > clampR) v = v.normalized * clampR; return new Vector2(x0 + c, y0 + c) + v; }
            void Dot(Vector2 at, float s, Color col) => box(new Rect(at.x - s * 0.5f, at.y - s * 0.5f, s, s), col);
            box(new Rect(x0, y0, px, px), new Color(0.04f, 0.07f, 0.06f, 0.85f));
            float a = (sb - Yaw) * Mathf.Deg2Rad;
            for (int i = 1; i <= 24; i++) Dot(new Vector2(x0 + c, y0 + c) + new Vector2(Mathf.Sin(a), -Mathf.Cos(a)) * (c * i / 24f), 2f, new Color(0.3f, 1f, 0.5f, 0.6f));
            foreach (var m in Masts)
            {
                float d = Vector2.Distance(new Vector2(m.x, m.z), new Vector2(f.x, f.z));
                if (d <= K("radar_mast_m")) Dot(Scr(m, c - 4f), 7f, d <= range ? Color.white : new Color(1f, 1f, 1f, 0.6f));
            }
            foreach (var b in Blips)
            {
                if (b.bearing > sb) continue; // the sweep has not reached it yet
                float alpha = 1f - (sb - b.bearing) / 360f;
                var col = b.kind == Warm ? new Color(1f, 0.55f, 0.15f) : b.kind == Metal ? new Color(0.55f, 0.75f, 1f) : new Color(1f, 0.2f, 0.2f);
                col.a = alpha; Dot(Scr(b.p, c), 6f, col);
            }
            Dot(new Vector2(x0 + c, y0 + c), 4f, new Color(0.3f, 1f, 0.5f));
        }

        void OnGUI()
        {
            if (W == null) return;
            if (Guest) GUI.Label(new Rect(12, Screen.height - 30, 1100, 22), $"TERRAIN SCENE seed {W.Seed}  the game's own walk, look, aim and shoot  hold M mine  hold E feed a brazier  hold Tab radar  N mast ({Masts.Count})  hold L level");
            else GUI.Label(new Rect(12, 12, 900, 22), $"EXPLORE BENCH seed {W.Seed}  WASD walk  mouse look  hold right mouse mine  hold E feed a brazier 1 coal (the hunter will not enter a fed light)  hold Tab radar  N mast ({Masts.Count})  hold L level  Esc frees the mouse");
            if (RadarOn) DrawRadar((r, c) => { GUI.color = c; GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white; }, Screen.width);
            if (Event.current.type != EventType.Repaint) return;
            if (FrostK > 0.002f) { GUI.color = GrandEngine.Feel.Feel.FrostTint; GUI.DrawTexture(GrandEngine.Feel.Feel.FrostRect(Screen.width, Screen.height, FrostK), GrandEngine.Feel.Feel.EdgeTex(true)); GUI.color = Color.white; }
            DrawCold((r, c) => { GUI.color = c; GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = Color.white; }, Screen.width, Screen.height);
        }

        float[,] Norm(int x0, int z0, int w, int h)
        {
            var o = new float[h, w];
            for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) o[j, i] = (W.H[z0 + j, x0 + i] - baseY) / span;
            return o;
        }
        Vector3 RC(float r) { float a = (float)rnd.NextDouble() * 6.2832f, d = Mathf.Sqrt((float)rnd.NextDouble()) * r; return new Vector3(Mathf.Cos(a) * d, 0f, Mathf.Sin(a) * d); }
        GameObject Prim(PrimitiveType t, Vector3 p, Vector3 s, Material m, bool collide)
        {
            var g = GameObject.CreatePrimitive(t); g.transform.SetParent(transform); g.transform.position = p; g.transform.localScale = s;
            g.GetComponent<Renderer>().sharedMaterial = m; if (!collide) Kill(g.GetComponent<Collider>());
            return g;
        }
        static Material Std(Color c, float glow = 0f)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.SetColor("_BaseColor", c);
            if (glow > 0f) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", c * glow); }
            return m;
        }
        Material Tall(Color c) { var m = new Material(tall ? tall : Shader.Find("GrandEngine/ExploreTall")); m.SetColor("_BaseColor", c); return m; }
        static void Kill(UnityEngine.Object o) { if (Application.isPlaying) Destroy(o); else DestroyImmediate(o); }
        static Mesh Cone() // unit cone: base radius 0.5 at y 0, tip at y 1, flat shaded, with its base
        {
            if (cone) return cone;
            const int S = 16; var v = new List<Vector3>(); var t = new List<int>();
            Vector3 R(int i) { float a = i * 6.2832f / S; return new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.5f; }
            for (int i = 0; i < S; i++) foreach (var p in new[] { Vector3.up, R(i + 1), R(i), Vector3.zero, R(i), R(i + 1) }) { t.Add(v.Count); v.Add(p); }
            cone = new Mesh(); cone.SetVertices(v); cone.SetTriangles(t, 0); cone.RecalculateNormals(); return cone;
        }
    }
}
