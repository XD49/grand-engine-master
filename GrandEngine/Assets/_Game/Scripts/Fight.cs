using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // v8 slice 2: Fight mode (H), the Diver's gun, Gleaners and Brutes, raids at the open sides,
    // breach raids that open a sealed side, Attention, and stored engine strikes (v8.1: called with Q).
    // Plan: reports/Plan - slice 2 fight mode prototype.md
    public class Fight : MonoBehaviour
    {
        // ---- tuning (numbers from the slice 2 plan)
        public const float SwitchTime = 0.6f;
        // sys-fight-numbers-v1 (Helldivers research, locked 2026-12-02): the gun as fight_* knobs
        public static float FireRate => Mathf.Max(0.5f, Knobs.Get("fight_fire_rate", 10f));
        public static float GunRange => Knobs.Get("fight_range_max", 25f);           // no hits past this
        public static float GunDamage => Knobs.Get("fight_gun_dmg", 1f);
        public static float FalloffFrom => Knobs.Get("fight_falloff_from_m", 12f);    // full damage up to here...
        public static float FalloffFloor => Knobs.Get("fight_falloff_floor", 0.25f);  // ...down to this share at GunRange
        // Starter gun spec v01 (director 12-05, Liberator-shaped): hip 2.5 deg, aimed 0.8 deg half-cone, plus bloom that grows
        // fight_bloom_deg a shot to fight_bloom_max_deg and recovers fight_bloom_recover_dps. Short bursts stay tight.
        public static float SpreadDeg => Mathf.Lerp(Knobs.Get("fight_spread_deg", 2.5f), Knobs.Get("fight_spread_ads_deg", 0.8f), AimK) + Bloom; // half-cone
        public static float Bloom;
        // aim (right mouse): FOV x fight_ads_fov_mult over fight_ads_in_s; you move at x fight_ads_move_mult. Engineer reads MoveMult.
        public static float MoveMult => (In.Held(K.Run) ? RunMult : 1f) * Mathf.Lerp(1f, Knobs.Get("fight_ads_move_mult", 0.6f), AimK);
        // dodge then shoot: no shot until fight_sprint_fire_s after you stop sprinting
        static float sprintT = -99f;
        public static bool SprintReady => Time.time - sprintT >= Knobs.Get("fight_sprint_fire_s", 0.15f);
        // E3g ammo, Factorio numbers first (director 12-05, tune in playtest): the pistol's mag is one clip (clip_rounds, 45).
        // You start with start_clips (6, one of them loaded; clip_rounds 45, director 12-05); a reload takes the next clip from your stock; 4 iron bars craft
        // a clip (J, clip_craft_s). Out of rounds and clips, the left click is a weak wrench bash. The stock is a plain counter
        // until the one-tab inventory (C4) exists.
        public static int Mag => Mathf.Max(1, Knobs.GetI("clip_rounds", 45));
        public static int Clips, Loose, ClipQueue; static float clipT, bashT; // clips carried; loose rounds from a part-used mag (a reload never wastes rounds); clips being crafted
        public static int RoundsCarried => Clips * Mag + Loose;
        public static bool Endless => Knobs.Get("ammo_endless", 0f) > 0f || FightGym.EndlessAmmo;
        public static bool Dry => !Endless && (!GunOn || Ammo <= 0 && RoundsCarried <= 0); // nothing to shoot: the wrench
        public static bool GunOn => true; // PF-7 item 6: First guns is gone; the Master starts armed
        // C2-B: a clip costs what its recipes.csv row says (clip = IronBar*4, 1 s); the old knobs are the fallback with no row
        public static int ClipBars { get { var r = Craft.ForItem(OreType.Clip); if (r == null || r.ins == null) return Mathf.Max(0, Knobs.GetI("clip_iron_bars", 1)); int n = 0; foreach (var o in r.ins) if (o == OreType.IronBar) n++; return n; } }
        static float ClipCraftS { get { var r = Craft.ForItem(OreType.Clip); return r != null ? r.time : Knobs.Get("clip_craft_s", 1f); } }
        public static void ResetAmmo() { int sc = Start1.On ? Start1.StartClips : Knobs.GetI("start_clips", 6); /* START-1: one clip, in the gun */ Clips = Mathf.Max(0, sc - 1); Loose = 0; ClipQueue = 0; clipT = 0f; bashT = 0f; Ammo = sc > 0 ? Mag : 0; ReloadT = 0f; }
        public static bool ClipOpen { get { var r = Craft.ForItem(OreType.Clip); return r == null || r.On; } }
        // Queue one clip: the iron bars come off your stack now, the clip lands after clip_craft_s. False if you lack the bars.
        public static bool QueueClip()
        {
            var en = Engineer.I;
            if (!ClipOpen || Inv1.ClipWhy(en) != null) { Sfx.Deny(); return false; } // INV-1: at the scrap pile, and a clip needs room // PF-6 item 5: the clip recipe decides (start in recipes.csv)
            if (!en || en.Dead || !en.Take(OreType.IronBar, ClipBars)) { Sfx.Deny(); return false; }
            ClipQueue++; if (clipT <= 0f) clipT = ClipCraftS;
            Telemetry.Log("clip_craft", "queued", ClipQueue, "clips", Clips);
            return true;
        }
        static void ClipTick(float dt)
        {
            if (ClipQueue <= 0 || (clipT -= dt) > 0f) return;
            ClipQueue--; Clips += Mathf.Max(1, Knobs.GetI("clip_per_craft", 1));
            clipT = ClipQueue > 0 ? ClipCraftS : 0f;
            Telemetry.Log("clip_made", "clips", Clips);
        }
        public static void FinishReloadNow() { ReloadT = 0f; FinishReload(); } // tests (the reload timer counts down in Update)
        static void FinishReload()
        {
            if (Endless) { Ammo = Mag; return; }
            Loose += Ammo; Ammo = 0; // the part-used mag goes back first
            while (Loose < Mag && Clips > 0) { Clips--; Loose += Mag; }
            int n = Mathf.Min(Mag, Loose); Ammo = n; Loose -= n;
        }
        // The wrench (spec 5.3): a short arc in front, hits up to bash_max raiders, shoves them back; a Siphon is stunned.
        static void Bash(Engineer en)
        {
            bashT = Knobs.Get("bash_s", 0.6f);
            var p = en.transform.position; var fwd = PlayerLook(en); fwd.y = 0f; if (fwd.sqrMagnitude < 0.01f) fwd = en.transform.forward; fwd.Normalize();
            float reach = Knobs.Get("bash_reach_m", 2f), half = Knobs.Get("bash_arc_deg", 100f) * 0.5f, dmg = Knobs.Get("bash_dmg", 1f), push = Knobs.Get("bash_push_m", 1.5f);
            int max = Knobs.GetI("bash_max", 3), n = 0;
            // M1-08: the wrench shakes off a Kindler clinging to your back (it is behind you, outside the arc)
            for (int i = Raider.All.Count - 1; i >= 0 && n < max; i--) { var r = Raider.All[i]; if (!r.Clinging || r.clingOn != en) continue; r.KnockOff(r.pos - p, "bash"); if (r.view) r.view.Hit(dmg, r.pos - p); n++; }
            for (int i = Gleaner.All.Count - 1; i >= 0 && n < max; i--)
            {
                var g = Gleaner.All[i]; if (!g || g.r == null) continue;
                var d = g.transform.position - p; d.y = 0f;
                if (d.magnitude > reach + (g.brute ? 0.8f * Raider.KnockerK : 0.4f) || Vector3.Angle(fwd, d) > half) continue;
                g.r.Shove(d.normalized * push, g.brute || g.hunter ? 0f : Knobs.Get("bash_stun_s", 0.4f));
                g.Hit(dmg, d); n++;
            }
            for (int i = Swarm.Count - 1; i >= 0 && n < max; i--)
            {
                if (!Swarm.Hittable(i)) continue; // burrowed
                var d = Swarm.Pos[i] - p; d.y = 0f;
                if (d.magnitude > reach + 0.4f || Vector3.Angle(fwd, d) > half) continue;
                Swarm.Hit(i, dmg, d); n++;
            }
            if (n > 0) { HitMarkT = 0.12f; if (!Feel.FeelCore.MuteOld("hit")) Sfx.Hit(); } else Sfx.Bite(); // FEEL-1b: the feel layer's ting replaces it in ring 1
            Telemetry.Log("bash", "hits", n);
        }
        public static float ReloadS => Knobs.Get("fight_reload_s", 1.5f);            // tactical: rounds left in the mag
        public static float ReloadEmptyS => Knobs.Get("fight_reload_empty_s", 2.2f); // empty: running dry costs you
        public static int Ammo = 30; public static float ReloadT; // ReloadT > 0 while reloading (counts down)
        public static bool Reloading => ReloadT > 0f;
        public static Vector3 PlayerVel; static Vector3 lastPos; static bool hasLastPos;
        // Engineer.hp's field initializer reads this, so it stays a const (Knobs can't load in a constructor); 100 = the locked value
        public const float DiverHp = 100f, RunMult = 1.5f;
        // Damage share at a distance: 1 up to FalloffFrom, then down in a straight line to FalloffFloor at GunRange.
        public static float Falloff(float d) => d <= FalloffFrom ? 1f : Mathf.Lerp(1f, FalloffFloor, Mathf.InverseLerp(FalloffFrom, Mathf.Max(FalloffFrom + 0.01f, GunRange), d));
        static void StartReload() { if (!Reloading && Ammo < Mag && (Endless || RoundsCarried > 0)) { bool empty = Ammo <= 0; ReloadT = empty ? ReloadEmptyS : ReloadS; Sfx.Deny(); Telemetry.Log("reload", "left", Ammo, "empty", empty); } }
        // M0-3: the trigger side only checks (a round in the mag, not reloading); the host takes the round in Cmds.ApplyShoot.
        static bool CanFire()
        {
            if (!GunOn || Reloading) return false;
            if (Ammo <= 0) { StartReload(); return false; }
            return true;
        }
        // One round out of the mag; false (and a reload starts) when it is empty. The host's side of a shot.
        internal static bool TakeRound()
        {
            if (!GunOn || Reloading) return false;
            if (Ammo <= 0) { StartReload(); return false; }
            Ammo--; if (Ammo <= 0) { if (Engineer.I) FightSfx.Empty(Engineer.I.transform.position); StartReload(); } // M1-08: gun B's empty click
            return true;
        }
        static Vector3 Spread(Vector3 dir)
        {
            float s = SpreadDeg; if (s <= 0f) return dir;
            var r = Random.insideUnitCircle * Mathf.Tan(s * Mathf.Deg2Rad); // uniform over the cone's disc
            var right = Vector3.Cross(Vector3.up, dir); if (right.sqrMagnitude < 0.001f) right = Vector3.right; right.Normalize();
            var up = Vector3.Cross(dir, right);
            return (dir + right * r.x + up * r.y).normalized;
        }
        public static float DownTime => Knobs.Get("down_time_s", 6f); // #36: 8 -> 6
        public static float DashM => Knobs.Get("dash_m", 3f);
        public static float DashCd => Knobs.Get("dash_cd_s", 1f);
        public static float RegenDelay => Knobs.Get("regen_delay", 7f);
        public static float RegenRate => Knobs.Get("regen_rate", 4f);
        public const float WallH = 4f;
        public static float BuildingHp => Knobs.Get("building_hp", 25f); // raid addendum B (was 10)
        public static float ChestHp => Knobs.Get("chest_hp", 15f); // wall v3: 4 m, you can't see or shoot over it
        public static float WallHp => Knobs.Get("wall_hp", 60f); // wall v3: Factorio's stone-wall rate (was const 30)
        // Systems - Siphon wreckers v01: hit points by kind. Live once Building.MaxHp (Grid.cs, Coder 1) reads it; until then every
        // building that is not a wall, turret or chest uses building_hp.
        public static float HpOf(BKind k)
        {
            switch (k)
            {
                case BKind.Wall: return WallHp;
                case BKind.Turret: return Knobs.Get("turret_hp", 300f);
                case BKind.Chest: return ChestHp;
                case BKind.Belt: case BKind.Splitter: case BKind.Rack: return Knobs.Get("hp_belt", 100f);
                case BKind.Inserter: case BKind.Arm: case BKind.LongArm: return Knobs.Get("hp_inserter", 80f);
                case BKind.Drill: case BKind.BigDrill: return Knobs.Get("hp_drill", 200f);
                case BKind.Smelter: case BKind.Forge: case BKind.Assembler: case BKind.Lab: return Knobs.Get("hp_machine", 200f);
                default: return IsUnderground(k) ? Knobs.Get("hp_belt", 100f) : BuildingHp; // C2-A: the Underground belt (Coder 1's belts branch) by kind name, a belt
            }
        }
        static readonly System.Collections.Generic.Dictionary<BKind, bool> undergroundOf = new System.Collections.Generic.Dictionary<BKind, bool>();
        static bool IsUnderground(BKind k)
        {
            if (!undergroundOf.TryGetValue(k, out bool u)) undergroundOf[k] = u = k.ToString().StartsWith("Underground", System.StringComparison.OrdinalIgnoreCase);
            return u;
        }
        public const float BiteCrack = 0.5f;           // engine integrity (%) per Gleaner bite
        public const float StrikeBase = 12f, StrikePer = 6f, StrikeCap = 45f;
        public const float BreachWarn = 20f, BreachWaveGap = 30f, BreachCooldown = 120f, BreachQuiet = 60f, BreachHold = 1.5f;
        public const float DropPlus = 0.25f, DropHoard = 1f / 40f, BruteDropPlus = 0.5f, BruteDropHoard = 0.1f;
        public const int BountyMin = 12, BountyMax = 24; public const float BountyX3 = 0.1f;
        // Build A: loop numbers live in knobs.csv (Knobs); these read them.
        static float TellLo => Knobs.Get("tell_lo", 5f);
        static float TellHi => Knobs.Get("tell_hi", 7f);
        static float TellHeavy => Knobs.Get("tell_heavy", 8f);                     // item 1: the tell, longer with a Knocker
        static int RaidBountyMin => Knobs.GetI("raid_bounty_min", 8);
        static int RaidBountyMax => Knobs.GetI("raid_bounty_max", 16);
        static float RaidBountyX3 => Knobs.Get("raid_bounty_x3", 0.1f);           // item 3: the raid-held bounty
        public static int BiterEvery => Mathf.Max(0, Knobs.GetI("biter_every", 0)); // #36: 0 = no biters (hunters do that job) // item 8: 1 Siphon in N goes for the Driver

        public static Fight I;
        public static bool On, Aiming;
        // A3: the gun goes away by itself fight_auto_holster_s after a raid ends (no raider within 30 m), so the crank shows again
        static float holsterAt = -1f;
        // Fight camera (director 12-05, over the shoulder): close behind the right shoulder, the Diver lower-left from the waist up,
        // the screen centre clear for aim. Right mouse pulls in with a narrower FOV. IsoCamera.FightView reads these (fight_cam_*).
        public static float AimK; // 0 = hip, 1 = aimed, eased by fight_cam_aim_speed
        static float CK(string k, float d) => Knobs.Get(k, d);
        // CAM-1/CAM-2 (Coder 3 bench, 12-09): cam_framing_v2 1 = the bench framing (fight_cam_* knobs, aim variant C, a 0.25 s
        // smoothstep blend moving<->aim, a run pull-back, a 0.2 m sphere cast from 1.6 m up); 0 = the old framing (fight_cam_v1_* knobs).
        public static bool CamV2 => CK("cam_framing_v2", 1f) > 0.5f;
        public static float CamK, RunK; // CamK: moving 0 -> aim 1 over fight_cam_blend_s; RunK: 0 -> 1 at a full run
        static float CamA => CamV2 ? Mathf.SmoothStep(0f, 1f, CamK) : AimK;
        public static float RestPitch => CamV2 ? CK("fight_cam_pitch_deg", 12f) : 15f; // the pitch the view starts at (CAM-1: 12 down)
        public static float CamBack => (CamV2 ? Mathf.Lerp(CK("fight_cam_back_m", 1.85f), CK("fight_cam_aim_back_m", 1.7f), CamA) * (1f + CK("fight_cam_run_back", 0.1f) * RunK)
                                              : Mathf.Lerp(CK("fight_cam_v1_back_m", 4f), CK("fight_cam_v1_aim_back_m", 2.8f), CamA));
        public static float CamRight => CamV2 ? Mathf.Lerp(CK("fight_cam_right_m", 0.4f), CK("fight_cam_aim_right_m", 0.5f), CamA)
                                              : Mathf.Lerp(CK("fight_cam_v1_right_m", 1f), CK("fight_cam_v1_aim_right_m", 0.9f), CamA);
        public static float CamUp => CamV2 ? Mathf.Lerp(CK("fight_cam_up_m", 1.8f), CK("fight_cam_aim_up_m", 1.84f), CamA)
                                           : Mathf.Lerp(CK("fight_cam_v1_up_m", 2.1f), CK("fight_cam_v1_aim_up_m", 1.75f), CamA);
        public static float CamFov => CamV2 ? CK("fight_cam_fov", 70f) * Mathf.Lerp(1f, CK("fight_ads_fov_mult", 0.786f), CamA) + CK("fight_cam_run_fov_deg", 5f) * RunK
                                            : CK("fight_cam_v1_fov", 60f) * Mathf.Lerp(1f, CK("fight_cam_v1_ads_fov_mult", 0.75f), CamA); // gun spec: aim = FOV x0.75
        public static float Blend, Yaw = 45f, Pitch = 15f, T, Attention, HitMarkT, RaidQuietUntil; // Attention = Noise, the raid clock (Director)
        public static int RaidSide = -1, RaidSize, RaidBrutes;
        public static bool RaidWarned;
        public static int Charges;
        public static bool Tier1Done; // Build A item 5: the tier-1 research set is done
        public const int Tier1Cols = 2; // columns 0-2 of techs.csv
        public static bool Tier2Done; // the tier-2 research set (columns 3..fight_tier2_cols) is done: second pry bar
        public static int Tier2Cols => Knobs.GetI("fight_tier2_cols", 5);
        public static float Tier2PryMin => Knobs.Get("fight_tier2_pry_min", 0f); // the tier-2 pry bar can't be used before this minute
        public static readonly bool[] Open = new bool[4];
        public static int BreachSide = -1, BreachWave, BreachTotal;
        public static float BreachT, BreachCool;
        public static float TellUntil = -1f; static bool tellHeavy, frontTell, nearDone; static Light sun; static Color sunC; static float sunI;
        public static bool Telling => TellUntil >= 0;
        // the live raid's tally (Build A item 3)
        static bool raidLive; public static bool RaidLive => raidLive; static int rKills, rStolen, rBroken, rDowns, rEscaped, rEmpty, rSize;
        public static Vector3 LastKillAt; public static int Escaped, LeftEmpty, Held, Lost, RaidKills; // Escaped = got away carrying loot; LeftEmpty = left with nothing
        public static int Kills, Stolen, Downs, Raids, Breaches, BreachFails, Broken, Bites;
        public static float Cracked;
        public static System.Action<string> OnNote;
        // Locked fight-knocker-charge-tell: a Knocker about to charge (its position, the tell length in s). A hook only: the director said no HUD flare (2026-12-02); the warning is the sound.
        public static System.Action<Vector3, float> OnKnockerTell;
        static float fireT;
        static bool swoopPending;
        static bool lowWarned;
        struct Pending { public float at; public int side; public bool brute, breach, biter, raider, stray, hasPos, hunter, shriek, caller, ranged; public float spread; public Vector3 pos; public Building chew; public int front; public bool hasG; public bool sump; public Vector3 gpos; } // R3: front = front id + 1 (0 none); gpos = the group's point on its front
        // #36 pounce token. Coder 2 (fight gap 1): fight_pounce_tokens hunters may hold it at once (was 1), staggered by
        // fight_pounce_stagger_s so two never leap on the same beat; a holder may take it from fight_pounce_take_m (it
        // dash-flanks in from there; was 9 m and a straight walk).
        public static readonly List<Gleaner> Pouncers = new List<Gleaner>(); static float pounceFreeAt;
        public static Gleaner PounceHolder => Pouncers.Count > 0 ? Pouncers[0] : null;
        public static bool Holds(Gleaner g) => Pouncers.Contains(g);
        public static int RaidHunters, HunterKills;
        public static bool TryPounce(Gleaner g, float pd)
        {
            Pouncers.RemoveAll(h => !h || h.fleeing);
            if (Pouncers.Contains(g)) return true;
            if (Pouncers.Count >= Mathf.Max(1, Knobs.GetI("fight_pounce_tokens", 2))) return false;
            if (T < pounceFreeAt || pd > Knobs.Get("fight_pounce_take_m", 14f)) return false;
            Pouncers.Add(g); pounceFreeAt = T + Knobs.Get("fight_pounce_stagger_s", 0.35f); return true;
        }
        public static void ReleasePounce(Gleaner g) { if (g != null && Pouncers.Remove(g)) pounceFreeAt = Mathf.Max(pounceFreeAt, T + Knobs.Get("fight_pounce_gap_s", 0.4f)); }
        // The way the Driver looks: the fight aim (Yaw; the body turns to it in fight mode), else the body's forward.
        public static Vector3 PlayerLook(Engineer en)
        {
            if (IsoCamera.Third) return Quaternion.Euler(0, Yaw, 0) * Vector3.forward;
            var f = en ? en.transform.forward : Vector3.forward; f.y = 0f;
            return f.sqrMagnitude > 0.01f ? f.normalized : Vector3.forward;
        }
        public static int HuntersAlive() { int n = 0; foreach (var g in Gleaner.All) if (g && g.hunter && !g.fleeing) n++; return n; }
        static readonly List<Pending> pending = new List<Pending>();
        static readonly List<List<Pending>> waves = new List<List<Pending>>(); // item 2: a raid's waves still to come
        static float waveAt; static int wavesSent; static bool waveHeldNow;

        public static int OpenCount { get { int n = 0; foreach (var o in Open) if (o) n++; return n; } }
        public static bool Breaching => BreachSide >= 0;
        // #41 the seal bar: breach raiders killed / BreachTotal (spawned so far, minus the ones still to come and the ones alive)
        public static float BreachFill
        {
            get
            {
                if (!Breaching || BreachTotal <= 0) return 0f;
                int spawned = 0;
                for (int w = 0; w < BreachWave; w++) spawned += BreachTotal / 3 + (w == 2 ? BreachTotal % 3 : 0);
                int pend = 0; foreach (var p in pending) if (p.breach && !p.brute) pend++;
                return Mathf.Clamp01((spawned - pend - Gleaner.CountBreach()) / (float)BreachTotal);
            }
        }
        public static bool BreachLive => BreachSide >= 0 && BreachT >= 0;
        public static bool CanBreach => Tier1Done && Charges > 0 && !Breaching && BreachCool <= 0 && !Tier2Held;
        // the charge in hand is the tier-2 one (two sides open already) and its minute hasn't come yet
        public static bool Tier2Held => OpenCount >= 2 && T / 60f < Tier2PryMin;
        public static int RaidSizeNow => Director.PointsNow;
        public static string SideName(int s) => s == 0 ? "north" : s == 1 ? "east" : s == 2 ? "south" : "west";
        public static int SideOfPos(Vector3 p) => Mathf.Abs(p.x) > Mathf.Abs(p.z) ? (p.x > 0 ? 1 : 3) : (p.z > 0 ? 0 : 2);
        public static Vector3 Out(int s) => new Vector3(Grid.Dirs[s].x, 0, Grid.Dirs[s].y);
        public static Vector3 Across(int s) => new Vector3(-Grid.Dirs[s].y, 0, Grid.Dirs[s].x);
        // a point just outside side s's wall, level with p
        public static Vector3 WallPoint(int s, Vector3 p, float off = 0.7f)
        {
            float a = Mathf.Clamp(Vector3.Dot(p, Across(s)), -EngineCore.Half + 2f, EngineCore.Half - 2f);
            return Out(s) * (EngineCore.Half + off) + Across(s) * a;
        }
        static readonly Color Red = new Color(1f, 0.35f, 0.25f), Gold = new Color(1f, 0.85f, 0.3f);
        public static void Flash(string s, Color c) => EngineCore.I?.Flash?.Invoke(s, c);
        public static void Note(string s) => OnNote?.Invoke(s);

        public static bool Quiet; // Fight Gym: no raids (set after Make; Make clears it)
        public static void Make()
        {
            Quiet = false; On = false; holsterAt = -1f; IsoCamera.Mode = ViewMode.Third; IsoCamera.ThirdStep = 0; Aiming = false; Blend = 1; T = 0; Attention = 0; HitMarkT = 0; RaidQuietUntil = 0; Director.Reset(); Nest.ResetAll(); waves.Clear(); wavesSent = 0; swoopPending = false; StrikeCall.Reset(); RaidWarned = false; RaidSide = -1; Fronts.Reset(); frontTell = nearDone = false;
            TellUntil = -1f; raidLive = false; holeSet = false; alarmed = false; LostKinds.Clear(); firstHintShown = false; gaps.Clear(); Escaped = LeftEmpty = Held = Lost = RaidKills = 0; Raider.PackReset(); DarkRead.Reset(); sun = null; LastKillAt = Vector3.zero;
            Charges = 0; Tier1Done = false; Tier2Done = false; for (int i = 0; i < 4; i++) Open[i] = i == 2;
            BreachSide = -1; BreachCool = 0; BreachWave = 0;
            Kills = Stolen = Downs = Raids = Breaches = BreachFails = Broken = Bites = 0; Cracked = 0; lowWarned = false;
            pending.Clear(); Gleaner.All.Clear(); Raider.All.Clear(); TurretFire.Reset(); CallerNext = 1f; RaidCallers = RaidRanged = 0; swarmPacks.Clear(); Swarm.Clear(); RangedShells.Reset(); Ruin.ClearAll(); Pouncers.Clear(); pounceFreeAt = 0f; StopLeft = 0f; StopAt = -99f; BotHits = 0; Cmds.ClearFight(); ResetAmmo(); PlayerVel = Vector3.zero; hasLastPos = false; RaidHunters = HunterKills = 0;
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
            I = new GameObject("Fight").AddComponent<Fight>();
            I.gameObject.AddComponent<StrikeCall>();
            Warmth.Reset(); I.gameObject.AddComponent<WarmthView>(); // C2-A: the warmth field, the Sump and the F8 overlay
        }

        void Update()
        {
            HitStopTick();
            float dt = Time.deltaTime;
            var en = Engineer.I; var sh = Shift.I;
            bool modal = (sh && sh.Modal) || Hud.Typing;
            if (!modal && en && !Ring1FireOnly.On && In.Down(K.Fight)) // ZERO-1: no pistol
            {
                On = !On; swoopPending = false; // third person part 2: the fight key is only the gun; holstering stays in Third
                if (On && !IsoCamera.Third) { IsoCamera.Mode = ViewMode.Third; Yaw = IsoCamera.I ? IsoCamera.I.Yaw : 45f; Pitch = RestPitch; if (Builder.I) Builder.I.on = false; } // drawing in Build: no gun in iso
                Telemetry.Log("mode", "fight", On);
            }
            // v8.1: a raid swoops you into Fight mode (after any open window closes). H takes you back.
            if (swoopPending && !modal && en && !Hud.WindowOpen)
            {
                swoopPending = false;
                if (!On) { On = true; if (!IsoCamera.Third) { IsoCamera.Mode = ViewMode.Third; Yaw = IsoCamera.I ? IsoCamera.I.Yaw : 45f; Pitch = RestPitch; } if (Builder.I) Builder.I.on = false; Telemetry.Log("mode", "fight", true, "auto", true); }
            }
            Blend = Mathf.MoveTowards(Blend, IsoCamera.Third ? 1f : 0f, Time.unscaledDeltaTime / IsoCamera.GlideS); // SCROLL-1: cam_scroll_glide_s (0.4) for the wheel and B alike
            if (holsterAt > 0f && T >= holsterAt) // A3: put the gun away after a raid, once no raider is close
            {
                if (raidLive || !On) holsterAt = -1f;
                else if (en && RaiderNear(en.transform.position, 30f)) holsterAt = T + 1f;
                else { holsterAt = -1f; On = false; Aiming = false; swoopPending = false; Telemetry.Log("mode", "fight", false, "auto", "raid_end"); }
            }
            bool look = IsoCamera.Third && !(IsoCamera.I && IsoCamera.I.Relic != IsoCamera.RelicPhase.Off) && !modal && !Hud.WindowOpen && !FightGym.PanelOpen && !TestMapsMenu.Open && Application.isFocused; // the camera's mouse-look (12-05: the F1 test maps menu frees the cursor too)
            bool armed = look && On; // the gun: aim, reload, fire
            var want = look ? CursorLockMode.Locked : CursorLockMode.None;
            if (Cursor.lockState != want) { Cursor.lockState = want; Cursor.visible = !look; }
            Aiming = armed && In.RightHeld;
            AimK = Mathf.MoveTowards(AimK, Aiming ? 1f : 0f, Time.unscaledDeltaTime / Mathf.Max(0.01f, CK("fight_ads_in_s", 0.15f))); // gun spec: in over 0.15 s
            Bloom = Mathf.MoveTowards(Bloom, 0f, Knobs.Get("fight_bloom_recover_dps", 6f) * Time.deltaTime);
            if (en && In.Held(K.Run) && In.Move().sqrMagnitude > 0.25f) sprintT = Time.time;
            float camS = Mathf.Max(0.01f, CK("fight_cam_blend_s", 0.25f)); // CAM-1: the camera eases moving<->aim on its own clock
            CamK = Mathf.MoveTowards(CamK, Aiming ? 1f : 0f, Time.unscaledDeltaTime / camS);
            RunK = Mathf.MoveTowards(RunK, !Aiming && Time.time - sprintT < 0.1f ? 1f : 0f, Time.unscaledDeltaTime / camS);
            if (look)
            {
                var d = In.MouseDelta * (Aiming ? 0.06f : 0.12f);
                Yaw += d.x; Pitch = Mathf.Clamp(Pitch - d.y, -15f, 60f);
            }
            HitMarkT -= Time.unscaledDeltaTime;
            fireT -= dt;
            if (en && dt > 0f) // the Driver's ground velocity, smoothed (hunters lead their pounce with it)
            {
                var ep = en.transform.position; ep.y = 0f;
                if (hasLastPos) { var v = (ep - lastPos) / dt; PlayerVel = v.sqrMagnitude > 400f ? Vector3.zero : Vector3.Lerp(PlayerVel, v, 1f - Mathf.Exp(-10f * dt)); } // > 20 m/s = a respawn or a knock: ignore
                lastPos = ep; hasLastPos = true;
            }
            if (ReloadT > 0f && (ReloadT -= dt) <= 0f) { ReloadT = 0f; FinishReload(); }
            ClipTick(dt); bashT -= dt;
            if (!modal && en && !Ring1FireOnly.On && UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.jKey.wasPressedThisFrame) // J: make a clip (M1's real key; audit C6)
            {
                if (QueueClip()) Flash($"CLIP MADE (bars {en.CountOf(OreType.IronBar)})", Gold);
                else Flash("NO BARS", Red);
            }
            if (en) { int ci = en.CountOf(OreType.Clip); if (ci > 0 && en.Take(OreType.Clip, ci)) Clips += ci; } // picked-up clips (a down's pile) go back to your stock until C4's pack
            if (armed && In.Down(K.Rotate)) StartReload(); // R = reload in fight mode
            bool openClick = en && en.GunOpenB != null && In.LeftDown; // PLAY3-2: this click opens the building under the crosshair
            if (armed && In.LeftHeld && en && !en.Dead && !openClick && fireT <= 0 && SprintReady && CanFire()) { fireT = 1f / FireRate; ShootFromCamera(); }
            else if (armed && In.LeftHeld && en && !en.Dead && !openClick && Dry && bashT <= 0f) Bash(en); // out of rounds and clips: the wrench
            if (dt <= 0) return;

            T += dt;
            BreachCool = Mathf.Max(0, BreachCool - dt);
            if (Quiet) return; // Fight Gym: the gun, look and reload run; no director, waves, nests or spawns
            if (!Ring1.On) Director.Tick(dt); else { Ring1Visits.Tick(dt); Storm.Tick(dt); Weather.Tick(dt); } // STORM-1; R6b: visits by heat instead // item 2: decides when a raid comes and how big (R6a: the old clock raids are off in ring 1)
            TellTick();
            WaveTick();
            Nest.Tick();      // item 7
            BreachTick();
            int alive = Gleaner.All.Count, maxAlive = Knobs.GetI("max_alive", 40);
            for (int i = pending.Count - 1; i >= 0; i--)
            {
                if (T < pending[i].at) continue;
                var p = pending[i];
                if (!p.breach && alive >= maxAlive) continue; // at most max_alive raiders at once: the rest wait
                if (p.hunter && HuntersAlive() >= Knobs.GetI("max_hunters", 8)) continue; // #36: at most max_hunters at once
                pending.RemoveAt(i); Spawn(p); alive++;
            }
            // Swarmling packs (raid 1: first_raid_swarm in first_raid_swarm_packs; raid 2+: swarm_share of the points). At most
            // swarm_max_alive at once: the rest of a pack waits at the front and comes as room opens.
            if (swarmPacks.Count > 0 && Warmth.Source && Knobs.GetI("enemy_swarm_on", 0) == 0) swarmPacks.Clear(); // C2-A: the swarm is off in M1 by knob
            for (int i = 0; i < swarmPacks.Count; i++)
            {
                var sp = swarmPacks[i]; if (T < sp.at) continue;
                int room = Mathf.Max(0, Knobs.GetI("swarm_max_alive", 120) - Swarm.Count), n = Mathf.Min(sp.n, room);
                if (n <= 0) continue;
                var o = Out(RaidSide); float far = Mathf.Min(EngineCore.Half + Power.Radius + 14f, 57f);
                Swarm.SpawnArc(n, Vector3.zero, o, far, 20f);
                if (!sp.told) Note($"SWARM: {sp.n} Swarf from the {SideName(RaidSide)}" + (n < sp.n ? $" ({sp.n - n} wait: {Swarm.Count} alive)" : ""));
                sp.n -= n; sp.told = true;
                if (sp.n <= 0) { swarmPacks.RemoveAt(i); i--; } else swarmPacks[i] = sp;
            }
            if (raidLive && !Telling && waves.Count == 0 && swarmPacks.Count == 0 && !pending.Exists(p => p.raider) && !AnyRaider()) EndRaid();
            if (!lowWarned && GameState.Integrity < 30f) { lowWarned = true; Flash("ENGINE INTEGRITY BELOW 30%   defend it, ship well to mend", Red); }
            else if (GameState.Integrity > 40f) lowWarned = false;
        }

        // ---------------- raids (Build A item 2: Director decides when and how big; this runs the tell and the groups) ----------------
        // Raid addendum A: no waves the player can see. The points are spent as a stream of groups of 1-6, each after a
        // random gap (group_gap_min_s..group_gap_max_s); the sizes ramp up then die out over 60-150 s. 1-2 directions;
        // one group in 4 comes in 30-60 deg off the main line. The tell is the world only (rumble, shriek, dust, birds):
        // no text, no countdown. Code and telemetry still say "raid" and "wave".
        static readonly List<float> gaps = new List<float>();
        public static int FirstSiphons => Knobs.GetI("first_raid_siphons", 10);
        public static int FirstHunters => Knobs.GetI("first_raid_hunters", 3);
        // E3d evolution A (director 12-05): raid points from shipping grow the raiders. evo 0..1 between evo_points_start and
        // evo_points_full; a share (evo x evo_grown_share_max) of each raid's Siphons and Glowplugs spawn grown (Gleaner.Grow).
        public static float Evo;
        public static float EvoOf(int points) { float a = Knobs.Get("evo_points_start", 25f), b = Knobs.Get("evo_points_full", 90f); return Mathf.Clamp01((points - a) / Mathf.Max(1f, b - a)); }
        // E3e the Caller: a call that got through grows the next raid, a Caller killed before it shrinks it (Raider.CallerTick/Kill).
        // The multiplier applies to the next raid's points (before evolution A reads them), then resets. Callers join live raids
        // only with caller_in_raids 1 (off until the director approves the raid-size knobs): caller_from_raid on, 2 after caller_two_after_min.
        public static float CallerNext = 1f;
        public static int RaidCallers, RaidRanged;
        struct SwarmPack { public float at; public int n; public bool told; }
        static readonly List<SwarmPack> swarmPacks = new List<SwarmPack>(); // this raid's Swarmling packs still to come
        public static int RaidSwarm; // Swarmlings this raid brings (all packs)
        // M1-05 raid table: knob rows m1_raidN_siphons / _kindlers / _swarf (N = 1..m1_raid_rows); m1_raid_table 0 = off (the old formula)
        public static bool TableOn => Knobs.GetI("m1_raid_table", 1) == 1;
        public static bool TableRow(int raid, out int siphons, out int kindlers, out int swarf)
        {
            siphons = kindlers = swarf = 0;
            if (!TableOn || raid < 1 || raid > Knobs.GetI("m1_raid_rows", 5)) return false;
            siphons = Knobs.GetI($"m1_raid{raid}_siphons", -1); kindlers = Knobs.GetI($"m1_raid{raid}_kindlers", 0); swarf = Knobs.GetI($"m1_raid{raid}_swarf", 0);
            return siphons >= 0;
        }
        public static int WaveCount => waves.Count; public static int WaveSiphons(int g) => waves[g].FindAll(q => !q.hunter && !q.brute).Count; public static int WaveKindlers(int g) => waves[g].FindAll(q => q.hunter).Count; public static float Gap(int g) => gaps[g]; // tests
        public static int SwarmPacksLeft => swarmPacks.Count; public static float SwarmPackAt(int i) => swarmPacks[i].at; public static int SwarmPackN(int i) => swarmPacks[i].n;
        public static void StartRaid(int points, int knockers)
        {
            CountRaid();
            // M1-05 (Systems - M1 on one page v03 §2): raids 1..5 come from the raid table; from raid 6 the shipping formula x raid_points_mult
            bool row = TableRow(Raids, out int tS, out int tK, out int tW); float tPts = 0f;
            if (row) { tPts = tS + tK * Mathf.Max(1, Knobs.GetI("hunter_points", 2)) + tW * Knobs.Get("swarm_points", 0.25f); points = Mathf.Max(1, Mathf.RoundToInt(tPts)); }
            else if (TableOn) points = Mathf.Max(1, Mathf.RoundToInt(points * Knobs.Get("raid_points_mult", 1.8f)));
            if (!Mathf.Approximately(CallerNext, 1f)) { int was = points; points = Mathf.Max(1, Mathf.RoundToInt(points * CallerNext)); Note($"CALLERS: this raid x{CallerNext:0.00} ({was} -> {points} points)"); Telemetry.Log("caller_raid_mult", "mult", CallerNext, "from", was, "to", points); CallerNext = 1f; }
            Evo = EvoOf(points);
            Telemetry.Log("raid_evo", "points", points, "evo", Evo);
            var nest = Nest.I;
            bool fromNest = nest != null; // a nest you left: the raid comes from it, a bit bigger
            if (fromNest) points = Mathf.RoundToInt(points * Knobs.Get("nest_raid_mult", 1.2f));
            int relief = Fronts.Relief; points = Fronts.Relieve(points);
            if (relief > 0) Note($"RELIEF: a cleared nest keeps this raid smaller ({points} points, {Fronts.Relief} more)");
            RaidSide = fromNest ? nest.side : PickSide();
            { int bait = Knobs.GetI("test_raid1_spill", 0); // M1-05 test aid (bot runs): loot on the ground before raid 1, so the robbing order shows
              int yard = Knobs.GetI("test_yard_max", -1); // M1-05 test aid: raid 1 meets a small yard: all but the N factory buildings nearest the Engine go (no ruin, no spill)
              if (yard >= 0 && Raids == 1) { var keep = new List<Building>(); foreach (var b in Grid.all) if (b != null && !b.wrecked && !(b is EngineDock)) keep.Add(b);
                keep.Sort((a, c) => a.Centre.sqrMagnitude.CompareTo(c.Centre.sqrMagnitude)); int gone = 0;
                for (int i = yard; i < keep.Count; i++) { Grid.Remove(keep[i]); gone++; }
                Note($"TEST: raid 1 yard cut to {Mathf.Min(yard, keep.Count)} buildings ({gone} removed, test_yard_max)"); Raider.HomeYardGone = Raider.HomeLootGone = 0; }
              if (bait > 0 && Raids == 1 && RaidSide >= 0) { Spill.MakeAt(Out(RaidSide) * (EngineCore.Half + 10f), OreType.Iron, bait); Note($"TEST: {bait} iron spilled on the raid side before raid 1"); } }
            // R3 smoke fronts: the raid comes out of a fog bank (the Blow-by) on a bearing that moves each raid; big raids from 2 fronts
            bool fr = Fronts.On && OpenCount > 0; float fdeg = 0f, fdeg2 = float.NaN; int f1 = 0, f2 = 0;
            if (fr)
            {
                fdeg = Fronts.Pick(fromNest ? nest.transform.position : (Vector3?)null);
                if (!fromNest) RaidSide = SideOfPos(Fronts.Dir(fdeg));
                if (points >= Knobs.GetI("front2_points", 60)) fdeg2 = Fronts.PickSecond(fdeg);
                float fw = float.IsNaN(fdeg2) ? Fronts.Width(points) : Knobs.Get("front_w_m", 30f);
                f1 = Fronts.Add(fdeg, fw).id + 1;
                if (!float.IsNaN(fdeg2)) f2 = Fronts.Add(fdeg2, fw).id + 1;
            }
            RaidBrutes = knockers;
            bool first = Raids == 1 && knockers == 0;
            int hp = Mathf.Max(1, Knobs.GetI("hunter_points", 2));
            RaidHunters = Mathf.Max(0, Mathf.RoundToInt(points * Knobs.Get("hunter_share", 0.25f) / hp)); // #36: a share of the points buys hunters
            RaidSize = Mathf.Max(1, points - knockers * Knobs.GetI("knocker_points", 6) - RaidHunters * hp);
            if (first) { RaidSize = FirstSiphons; RaidHunters = FirstHunters; } // the lesson raid: a fixed budget
            // §15 #10 + starter gun v01: raid 1 brings first_raid_swarm (40) Swarmlings; from raid 2 swarm_share of the points
            // buys Swarmlings at swarm_points each (out of the Siphons' points)
            float swPts = first ? 0f : points * Knobs.Get("swarm_share", 0.35f);
            RaidSwarm = first ? Knobs.GetI("first_raid_swarm", 40) : Mathf.FloorToInt(swPts / Mathf.Max(0.01f, Knobs.Get("swarm_points", 0.25f)));
            if (!first && RaidSwarm > 0) RaidSize = Mathf.Max(1, RaidSize - Mathf.RoundToInt(swPts));
            if (row)
            {
                // the table's roster; a nest's x1.2 or a cleared nest's relief scales it (points / the table's points)
                float tk = points / Mathf.Max(1f, Mathf.Round(tPts));
                RaidSize = Mathf.Max(1, Mathf.RoundToInt(tS * tk)); RaidHunters = Mathf.RoundToInt(tK * tk); RaidSwarm = Mathf.RoundToInt(tW * tk);
                Telemetry.Log("raid_table", "raid", Raids, "siphons", RaidSize, "kindlers", RaidHunters, "swarf", RaidSwarm, "points", points);
            }
            RaidCallers = Knobs.GetI("caller_in_raids", 0) == 1 && Raids >= Knobs.GetI("caller_from_raid", 2) ? (T / 60f >= Knobs.Get("caller_two_after_min", 60f) ? 2 : 1) : 0;
            if (RaidCallers > 0) RaidSize = Mathf.Max(1, RaidSize - RaidCallers * Knobs.GetI("caller_points", 4));
            // E3f the ranged raider: live raids only with ranged_in_raids 1 (off until the director approves); 2 after ranged_two_after_min
            RaidRanged = Knobs.GetI("ranged_in_raids", 0) == 1 && Raids >= Knobs.GetI("ranged_from_raid", 2) ? (T / 60f >= Knobs.Get("ranged_two_after_min", 75f) ? 2 : 1) : 0;
            if (RaidRanged > 0) RaidSize = Mathf.Max(1, RaidSize - RaidRanged * Knobs.GetI("ranged_points", 5));
            string what = $"{RaidSize} Siphons" + (RaidHunters > 0 ? $" + {RaidHunters} Kindlers" : "") + (RaidBrutes > 0 ? $" + {RaidBrutes} Knocker" + (RaidBrutes > 1 ? "s" : "") : "") + (RaidSwarm > 0 ? $" + {RaidSwarm} Swarf" : "");
            // the tell: rumble for 5-8 s, then the first group comes over the edge
            tellHeavy = RaidBrutes > 0;
            float tell = fr ? Fronts.TellFar : tellHeavy ? TellHeavy : Random.Range(TellLo, TellHi); // R3: far beat front_tell_far_s, near beat front_tell_near_s before they come
            frontTell = fr; nearDone = false;
            TellUntil = T + tell;
            swarmPacks.Clear();
            if (RaidSwarm > 0)
            {
                int np = first ? Mathf.Max(1, Knobs.GetI("first_raid_swarm_packs", 2)) : Mathf.Max(1, Mathf.CeilToInt(RaidSwarm / (float)Mathf.Max(1, Knobs.GetI("swarm_pack_max", 40))));
                float at0 = TellUntil + Knobs.Get("first_raid_swarm_after_s", 20f), gap = Knobs.Get("swarm_pack_gap_s", 25f);
                for (int i = 0, left = RaidSwarm; i < np; i++) { int n = i == np - 1 ? left : RaidSwarm / np; left -= n; swarmPacks.Add(new SwarmPack { at = at0 + i * gap, n = n }); }
                Telemetry.Log("raid_swarm", "n", RaidSwarm, "packs", np);
            }
            for (int i = 0; i < RaidRanged; i++) pending.Add(new Pending { at = TellUntil + 3f + i * 15f, side = RaidSide, raider = true, ranged = true, front = f1 }); // E3f
            for (int i = 0; i < RaidCallers; i++) pending.Add(new Pending { at = TellUntil + 6f + i * 12f, side = RaidSide, raider = true, caller = true, front = f1 }); // E3e
            waves.Clear(); gaps.Clear(); wavesSent = 0; waveHeldNow = false; waveAt = TellUntil;
            // group sizes: Siphons in random groups of 1..group_max, arranged to ramp up and die out
            int gmax = Mathf.Max(1, Knobs.GetI("group_max", 6));
            var sizes = new List<int>();
            int rg = Knobs.GetI("raid_groups", 2); // M1-05 (E3a): every raid lands as raid_groups groups (0 = the old random groups)
            if (rg > 0)
            {
                for (int g = 0, left = RaidSize; g < rg; g++) { int s = left / (rg - g); sizes.Add(s); left -= s; }
            }
            else if (first)
            {
                int ng = Mathf.Max(1, Knobs.GetI("first_raid_groups", 6)), left = RaidSize;
                for (int g = 0; g < ng; g++) { int rest = ng - g; int s = rest == 1 ? left : Mathf.Clamp(Random.Range(1, 4), 1, Mathf.Max(1, left - (rest - 1))); sizes.Add(Mathf.Max(0, s)); left -= s; }
            }
            else
            {
                for (int left = RaidSize; left > 0;) { int s = Random.Range(1, Mathf.Min(gmax, left) + 1); sizes.Add(s); left -= s; }
                sizes.Sort(); var up = new List<int>(); var down = new List<int>();
                for (int i = 0; i < sizes.Count; i++) (i % 2 == 0 ? up : down).Add(sizes[i]);
                down.Reverse(); up.AddRange(down); sizes = up; // small, bigger, biggest, smaller, small
            }
            int ngr = sizes.Count;
            // directions: the main side, sometimes a second open side; some groups come in off the line
            int side2 = !fr && Random.value < Knobs.Get("raid_second_side_share", 0.3f) ? PickSideExcept(RaidSide) : -1;
            float offShare = fr ? Fronts.OfflineShare : Knobs.Get("group_offline_share", 0.25f);
            int c1 = 0, c2 = 0; float split = Knobs.Get("front_split", 0.6f);
            int be = BiterEvery, k = 0;
            for (int g = 0; g < ngr; g++)
            {
                var list = new List<Pending>();
                int side = side2 >= 0 && g % 3 == 2 ? side2 : RaidSide;
                float off = Random.value < offShare ? Random.Range(30f, 60f) * (Random.value < 0.5f ? -1f : 1f) : 0f;
                int fid = 0;
                if (fr)
                {
                    fid = f2 > 0 && c2 < (c1 + c2 + sizes[g]) * (1f - split) ? f2 : f1;
                    if (fid == f2) c2 += sizes[g]; else c1 += sizes[g];
                    var fo = Fronts.Get(fid - 1); off = Fronts.Offline(fo.deg, off); // the off-line group stays in the open sectors
                    side = SideOfPos(Fronts.Dir(fo.deg + off));
                }
                for (int i = 0; i < sizes[g]; i++, k++) list.Add(new Pending { side = side, biter = be > 0 && k % be == be - 1, raider = true, spread = off, hasPos = fromNest, pos = fromNest ? nest.transform.position : Vector3.zero, front = fid });
                waves.Add(list);
            }
            // hunters: packs of 2-3 that flank (30-60 deg apart), never in the first group.
            // The lesson raid: Siphons only in the first 2 groups; the hunters together in the 3rd or 4th; the last one in one of the last 2.
            if (RaidHunters > 0)
            {
                var packs = new List<int>();
                if (first) { if (RaidHunters > 1) packs.Add(RaidHunters - 1); packs.Add(1); }
                else for (int left = RaidHunters; left > 0;) { int n = left <= 3 ? left : left == 4 ? 2 : Random.Range(2, 4); packs.Add(n); left -= n; }
                for (int pk = 0; pk < packs.Count; pk++)
                {
                    int g = ngr <= 1 ? 0
                        : first ? (pk == 0 && packs.Count > 1 ? Mathf.Min(ngr - 1, Random.Range(2, 4)) : Mathf.Max(0, ngr - 1 - Random.Range(0, 2)))
                        : Random.Range(1, ngr);
                    int side = waves[g].Count > 0 ? waves[g][0].side : RaidSide;
                    float baseOff = waves[g].Count > 0 ? waves[g][0].spread : 0f, gap = Random.Range(30f, 60f);
                    for (int i = 0; i < packs[pk]; i++)
                        waves[g].Add(new Pending { side = side, hunter = true, raider = true, spread = baseOff + (i - (packs[pk] - 1) * 0.5f) * gap, shriek = i == 0, front = waves[g].Count > 0 ? waves[g][0].front : f1 });
                }
            }
            // Knockers: with the biggest group
            if (RaidBrutes > 0)
            {
                int big = 0; for (int g = 1; g < ngr; g++) if (waves[g].Count > waves[big].Count) big = g;
                for (int i = 0; i < RaidBrutes; i++) waves[big].Add(new Pending { side = waves[big].Count > 0 ? waves[big][0].side : RaidSide, brute = true, raider = true, hasPos = fromNest, pos = fromNest ? nest.transform.position : Vector3.zero, front = waves[big].Count > 0 ? waves[big][0].front : f1 });
            }
            waves.RemoveAll(w => w.Count == 0);
            // the gaps: random, then fitted so the whole attack lasts about raid_span_min_s..raid_span_max_s
            float gmin = Knobs.Get("group_gap_min_s", 4f), gmx = Knobs.Get("group_gap_max_s", 25f), sum = 0f;
            for (int g = 0; g < waves.Count; g++) { float v = g == 0 ? 0f : Random.Range(gmin, gmx); gaps.Add(v); sum += v; }
            float smin = Knobs.Get("raid_span_min_s", 60f), smax = Knobs.Get("raid_span_max_s", 150f);
            if (rg > 0) // M1-05: the groups land raid_span_min_s..raid_span_max_s apart (2 groups: 20-40 s), no fitting
                for (int g = 1; g < gaps.Count; g++) gaps[g] = Random.Range(smin, smax) / Mathf.Max(1, gaps.Count - 1);
            else if (waves.Count > 2 && sum > 0f && (sum < smin || sum > smax))
            {
                float f = Mathf.Clamp(sum, smin, smax) / sum;
                for (int g = 1; g < gaps.Count; g++) gaps[g] = Mathf.Max(3f, gaps[g] * f);
            }
            if (rg > 0 && RaidSwarm > 0) // M1-05: the Swarf come with the groups, one pack per group, landing with it
            {
                swarmPacks.Clear(); float at = TellUntil;
                for (int g = 0, left = RaidSwarm; g < waves.Count; g++) { if (g > 0) at += gaps[g]; int n = g == waves.Count - 1 ? left : RaidSwarm / waves.Count; left -= n; if (n > 0) swarmPacks.Add(new SwarmPack { at = at, n = n }); }
                Telemetry.Log("raid_swarm_groups", "n", RaidSwarm, "packs", swarmPacks.Count);
            }
            // the world tell: a distant rumble and a shriek from that side, dust and birds rising there. No text.
            string from = fromNest ? $"the nest at the {SideName(RaidSide)}" : $"the {SideName(RaidSide)}";
            if (fr) { from += $" (front {fdeg:0} deg, {Fronts.Live[0].width:0} m" + (f2 > 0 ? $", 2nd front {fdeg2:0} deg" : "") + ")"; Telemetry.Log("front", "deg", fdeg, "w", Fronts.Live[0].width, "deg2", f2 > 0 ? fdeg2 : 999f, "holes_max", Fronts.HolesMax, "tell_far", tell); }
            if (!firstHintShown) { firstHintShown = true; Flash("They come when the engine is loud.", new Color(0.85f, 0.85f, 0.85f)); }
            Sfx.RaidWarning(RaidSide); // the raid-start tell (Sound 12-03): once per raid, at the call; no horn, siren or shriek
            if (fr) Fronts.FarBeat(); // R3: the far beat (dust all along the front, the bank rises); the shriek waits for the near beat
            else
            {
                IsoCamera.Kick(tellHeavy ? 0.4f : 0.2f); // the shriek is gone: the raid warning is the sound
                RaidFx.Dust(Out(RaidSide) * EdgeFar, 6); RaidFx.Birds(Out(RaidSide) * (EdgeFar - 10f));
            }
            if (side2 >= 0) RaidFx.Dust(Out(side2) * EdgeFar, 3);
            if (!sun) { var go = GameObject.Find("Sun"); if (go) { sun = go.GetComponent<Light>(); if (sun) { sunC = sun.color; sunI = sun.intensity; } } }
            Note($"RAID: {what} from {from}{(side2 >= 0 ? $" + the {SideName(side2)}" : "")} ({points} points, haul {Director.Haul:0}, tell {tell:0.0}s, {waves.Count} groups over {SumGaps():0}s, evo {Evo:0.00})");
            Telemetry.Log("raid", "side", SideName(RaidSide), "side2", side2 >= 0 ? SideName(side2) : "", "gleaners", RaidSize, "hunters", RaidHunters, "brutes", RaidBrutes, "points", points, "haul", Director.Haul, "tell", tell, "nest", fromNest, "groups", waves.Count, "span", SumGaps());
            Raider.PackRaidStart(RaidSize, raidLive); // push 3: the rout counts this raid's Siphons
            StartTally(RaidSize + RaidBrutes + RaidHunters);
        }
        static bool firstHintShown;
        static float SumGaps() { float s = 0f; foreach (var g in gaps) s += g; return s; }
        public static float EdgeFar => Layout.OreOn ? Mathf.Min(Mathf.Max(EngineCore.Half + Layout.P("ore_ring2_max_m") + 6f, GrandEngine.Gasket.On ? GrandEngine.Gasket.Line + Knobs.Get("front_wall_gap_m", 35f) : 0f), Layout.MapHalf - 4f) : Mathf.Min(EngineCore.Half + Power.Radius + 14f, 57f); // raiders come from just past ring 2
        static int PickSideExcept(int not)
        {
            var l = new List<int>(); for (int s = 0; s < 4; s++) if (Open[s] && s != not) l.Add(s);
            return l.Count == 0 ? -1 : l[Random.Range(0, l.Count)];
        }

        // Groups after their random gaps. While Strain is high the next group waits; if it stays very high the last group shrinks.
        void WaveTick()
        {
            if (waves.Count == 0 || Telling || T < waveAt) return;
            if (wavesSent > 0 && Director.Holding)
            {
                if (!waveHeldNow) { waveHeldNow = true; Director.OnHeldWave(); Note($"WAVE HELD (strain {Director.Strain:0})"); Telemetry.Log("wave_held", "strain", Director.Strain); }
                return;
            }
            waveHeldNow = false;
            var w = waves[0]; waves.RemoveAt(0); if (gaps.Count > 0) gaps.RemoveAt(0);
            if (waves.Count == 0 && wavesSent > 0 && Director.Shrink)
            {
                int cut = Mathf.RoundToInt(w.Count * Knobs.Get("wave_shrink", 0.3f)), done = 0;
                for (int i = w.Count - 1; i >= 0 && done < cut; i--) if (!w[i].brute && !w[i].hunter) { w.RemoveAt(i); done++; }
                rSize -= done;
                Note($"LAST WAVE SHRUNK by {done} (strain {Director.Strain:0})"); Telemetry.Log("wave_shrunk", "cut", done);
            }
            if (w.Count > 0 && w[0].front > 0 && !w[0].hasPos)
            {
                // R3: the group comes out of a random point along its front (hunters each their own point)
                var gp = Fronts.GroupPoint(w[0].front - 1, w[0].spread);
                for (int i = 0; i < w.Count; i++) { var q = w[i]; q.hasG = true; q.gpos = q.hunter ? Fronts.GroupPoint(q.front - 1, q.spread) : gp; w[i] = q; }
            }
            var chew = w.Count > 0 ? WaveBreachTile(w[0]) : null; // wall v3 gather: the whole group chews one tile
            if (chew != null && w[0].front > 0 && Fronts.HoleCount(w[0].front - 1) >= Fronts.HolesMax) chew = Fronts.HoleNear(w[0].front - 1, chew.Centre, 999f); // R3: front_holes_max per front
            if (chew != null) Telemetry.Log("wave_breach_tile", "x", chew.origin.x, "y", chew.origin.y);
            for (int i = 0; i < w.Count; i++) { var p = w[i]; p.at = T + i * 0.4f + (p.brute ? 1f : 0f); p.chew = chew; pending.Add(p); }
            if (w.Count > 0 && !w[0].hasPos) RaidFx.Dust(w[0].hasG ? w[0].gpos : Quaternion.Euler(0, w[0].spread, 0) * Out(w[0].side) * EdgeFar, 2); // dust where they come over the edge
            Telemetry.Log("raid_group", "n", w.Count, "side", w.Count > 0 ? SideName(w[0].side) : "", "off", w.Count > 0 ? w[0].spread : 0f);
            wavesSent++;
            waveAt = T + (gaps.Count > 0 ? gaps[0] : 0f);
        }

        // Strays (the director's light constant pressure): a few quiet Siphons with no tell, after a long calm.
        // C2-A (Warmth brings them): a raid the Sump paid for. n Siphons walk out of the Sump, one every sump_spawn_gap_s; their home
        // is the Sump. No tell timer, no table, no shipping points: the warmth that reached the Sump is the whole reason.
        public static void SumpRaid(int n, Vector3 at)
        {
            if (n <= 0) return;
            Director.CountRaid(); CountRaid(); RaidSize = n; RaidBrutes = 0; RaidHunters = 0; RaidCallers = RaidRanged = 0; Evo = 0f;
            Raider.PackRaidStart(n, raidLive);
            StartTally(n);
            int side = SideOfPos(at); float gap = Knobs.Get("sump_spawn_gap_s", 0.4f);
            for (int i = 0; i < n; i++) pending.Add(new Pending { at = T + i * gap, side = side, raider = true, hasPos = true, pos = at, sump = true });
            Note($"RAID: {n} Siphons from the Sump (warmth reached it: {Warmth.Absorbed:0.0} so far)");
            Flash("SIPHONS are coming from the Sump", new Color(1f, 0.55f, 0.3f));
            Telemetry.Log("raid_start", "source", "warmth", "siphons", n, "absorbed", Warmth.Absorbed);
        }
        static void CountRaid() => Raids++; // C2-A: the one place Fight.Raids goes up (StartRaid and SumpRaid)
        // C2-A: a Sump raid is still out while one of its Siphons waits to spawn or is alive (state only, no timer)
        public static bool SumpRaidLive
        {
            get
            {
                foreach (var p in pending) if (p.sump) return true;
                foreach (var r in Raider.All) if (r != null && r.fromSump && !r.dead) return true;
                return false;
            }
        }
        public static void ClearPending() => pending.Clear(); // tests
        public static void SpawnNow(Vector3 at, bool brute, bool hunter) => Spawn(new Pending { raider = true, hasPos = true, pos = at, brute = brute, hunter = hunter }); // tests
        public static int PendingRaiders { get { int n = 0; foreach (var p in pending) if (p.raider) n++; return n; } } // tests
        // C2-A: under warmth (raid_source 1) the enemies that are off in M1 (Kindler, Knocker, swarm, Caller, ranged); 1 turns one back on. raid_source 0: all as before
        static bool EnemyOn(Pending p) => !Warmth.Source ||
            (p.hunter ? Knobs.GetI("enemy_kindler_on", 0) == 1 : p.brute ? Knobs.GetI("enemy_knocker_on", 0) == 1 :
             p.caller ? Knobs.GetI("enemy_caller_on", 0) == 1 : p.ranged ? Knobs.GetI("enemy_ranged_on", 0) == 1 : true);

        public static void SpawnStrays(int n)
        {
            int side = PickSide();
            for (int i = 0; i < n; i++) pending.Add(new Pending { at = T + i * 0.8f, side = side, stray = true });
            Note($"STRAYS: {n} Siphons sneak in at the {SideName(side)} (strain {Director.Strain:0})");
            Telemetry.Log("strays", "n", n, "side", SideName(side));
        }

        // The tell: red pulsing light and a rumble that grows; at the end the raid is over the edge.
        void TellTick()
        {
            if (!Telling) return;
            float left = TellUntil - T, k = 1f - Mathf.Clamp01(left / TellHeavy);
            if (frontTell)
            {
                // R3: the far beat is a low rumble while the bank rises; the near beat (front_tell_near_s before) shrieks, rolls the bank in, reddens the sky
                if (left > Fronts.TellNear) { IsoCamera.Kick(0.015f); return; }
                if (!nearDone) { nearDone = true; Fronts.NearBeat(); Telemetry.Log("front_near", "t", Mathf.Round(T)); }
                k = 1f - Mathf.Clamp01(left / Mathf.Max(0.1f, Fronts.TellNear));
            }
            float pulse = 0.5f + 0.5f * Mathf.Sin(T * (tellHeavy ? 9f : 6f));
            if (sun) { sun.color = Color.Lerp(sunC, new Color(1f, 0.3f, 0.2f), 0.35f + 0.4f * pulse); sun.intensity = sunI * (0.75f - 0.2f * pulse); }
            IsoCamera.Kick((tellHeavy ? 0.06f : 0.03f) + (tellHeavy ? 0.1f : 0.05f) * k * pulse);
            if (left > 0) return;
            TellUntil = -1f;
            if (sun) { sun.color = sunC; sun.intensity = sunI; }
            IsoCamera.Kick(0.3f); // raid addendum A: no banner; they just come over the edge
#if UNITY_EDITOR
            if (!BotPlayer.I) swoopPending = true;
#else
            swoopPending = true;
#endif
        }

        // ---------------- the raid report, the held bounty, wreck markers (Build A item 3) ----------------
        // Wall v3: the break-in. The first wall tile wrecked in a raid rings the alarm and marks the hole;
        // raiders that meet a wall crowd to the open hole instead of chewing a new one. Mending it closes it.
        static Vector2Int holeT; static bool holeSet, alarmed;
        public static bool IsHoleTile(Vector2Int t) => holeSet && holeT == t;

        // Wall v3 gather (Systems, 596dbce): a wave picks one breach tile, the first standing wall tile on the line
        // from its spawn centre to the engine. Up to wall_chew_max raiders chew a tile at once; the rest take the tile
        // beside it. Raiders at the wall join a tile being chewed within wall_gather_m.
        static Building WaveBreachTile(Pending p)
        {
            float far = Mathf.Min(EngineCore.Half + Power.Radius + 14f, 57f);
            var from = p.hasPos ? p.pos : p.hasG ? p.gpos : Out(p.side) * far;
            var to = Vector3.zero; // the wave's target: the engine
            float len = Flat(to - from).magnitude;
            for (float d = 0; d < len; d += 0.4f)
            {
                var b = Grid.At(Grid.ToTile(Vector3.MoveTowards(from, to, d)));
                if (b is Wall && !b.wrecked) return b;
                if (b is EngineDock) break;
            }
            return null;
        }
        static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
        static readonly Dictionary<Building, Dictionary<Gleaner, float>> chewers = new Dictionary<Building, Dictionary<Gleaner, float>>();
        public static void Chewed(Building w, Gleaner g)
        {
            if (!chewers.TryGetValue(w, out var d)) chewers[w] = d = new Dictionary<Gleaner, float>();
            d[g] = T;
            if (g && g.front > 0) Fronts.AddHole(g.front - 1, w); // R3: the hole counts for this raider's front
        }
        // raiders that bit this tile in the last 1.5 s (not counting `self`)
        public static int ChewCount(Building w, Gleaner self)
        {
            if (!Building.Live(w) || !chewers.TryGetValue(w, out var d)) return 0;
            int n = 0; foreach (var kv in d) if (kv.Key && kv.Key != self && T - kv.Value < 1.5f) n++;
            return n;
        }
        // the nearest standing wall tile being chewed within r of p
        public static Building ChewedNear(Vector3 p, float r)
        {
            Building best = null; float bd = r * r;
            foreach (var kv in chewers)
            {
                var w = kv.Key; if (!Building.Live(w) || w.wrecked || ChewCount(w, null) == 0) continue;
                float d = Flat(w.Centre - p).sqrMagnitude; if (d < bd) { bd = d; best = w; }
            }
            return best;
        }
        // the hole is a tile: open while no standing wall is on it (wrecked by a blast, or destroyed and not rebuilt)
        public static Vector3? Hole => holeSet && !(Grid.At(holeT) is Wall w && !w.wrecked) ? Grid.ToWorld(holeT) : (Vector3?)null;
        public static void OnWallWrecked(Building w)
        {
            if (!raidLive || Hole != null) return;
            holeT = w.origin; holeSet = true;
            Telemetry.Log("break_in", "side", SideName(SideOfPos(w.Centre)), "x", w.origin.x, "y", w.origin.y, "first", !alarmed, "t", Mathf.Round(T));
            if (alarmed) return;
            alarmed = true;
            Flash($"BREAK-IN at the {SideName(SideOfPos(w.Centre))} wall", new Color(1f, 0.3f, 0.2f));
            if (w.wrecked) WreckMarker.MarkBreakIn(w); // a destroyed wall's ghost carries the red pin instead
        }

        static bool AnyRaider() { foreach (var g in Gleaner.All) if (g && g.raider) return true; return false; }
        static void StartTally(int size)
        {
            if (raidLive) { rSize += size; return; } // overlapping raids report together
            raidLive = true; rSize = size; rShots = rHits = 0; holeSet = false; alarmed = false; chewers.Clear(); LostKinds.Clear();
            rBase = 0; foreach (var b in Grid.all) if (b != null && !(b is EngineDock)) rBase++;
            rKills = RaidKills; rStolen = Stolen; rBroken = Broken; rDowns = Downs; rEscaped = Escaped; rEmpty = LeftEmpty;
        }
        // Held (M1-05 1c): a raid is lost by what was taken or broken. You stayed up, at most raid_held_escape of the raiders got away
        // carrying loot (empty-handed leavers do not count), and no more than raid_held_wrecked buildings were destroyed. One rule, easy to swap.
        public static bool RaidHeld(int size, int escaped, int downs, int wrecked = 0) =>
            downs == 0 && escaped <= size * Knobs.Get("raid_held_escape", 0.34f) + 1e-4f && wrecked <= Knobs.GetI("raid_held_wrecked", 0);
        // raid addendum B/C: what died this raid (by kind), for the quiet line; the base size at the start (death-spiral guard)
        public static readonly List<BKind> LostKinds = new List<BKind>();
        static int rBase;
        static void EndRaid()
        {
            raidLive = false;
            { float hs = Knobs.Get("fight_auto_holster_s", 3f); holsterAt = hs > 0f ? T + hs : -1f; } // A3
            Fronts.EndRaid(); // the banks thin out
            Swarm.RaidOver(); // the raid's Swarmlings leave too (a swarm camping the respawn is a bug, not difficulty)
            Director.OnRaidEnd();
            int kills = RaidKills - rKills, lost = Stolen - rStolen, wrecked = Broken - rBroken, downs = Downs - rDowns, esc = Escaped - rEscaped, empty = LeftEmpty - rEmpty;
            bool held = RaidHeld(rSize, esc, downs, wrecked);
            WreckMarker.MarkAll(); // blast wrecks get a pin; destroyed buildings already show as ghosts
            if (held) Held++; else Lost++;
            // raid addendum A: no banner, no payout (the bounty drops from kills). A quiet line: what you lost.
            var parts = new List<string>();
            if (lost > 0) parts.Add($"{lost} ore");
            var byKind = new Dictionary<BKind, int>();
            foreach (var k in LostKinds) byKind[k] = byKind.TryGetValue(k, out var n) ? n + 1 : 1;
            foreach (var kv in byKind) { string nm = GameState.BNames[(int)kv.Key].Replace(" x10", "").ToLower(); parts.Add($"{kv.Value} {nm}{(kv.Value > 1 && !nm.EndsWith("s") ? "s" : "")}"); }
            Flash(parts.Count == 0 ? "Quiet again." : $"Quiet again.   Lost: {string.Join(", ", parts)}.", new Color(0.8f, 0.8f, 0.8f));
            Note($"RAID {(held ? "HELD" : "LOST")}: {rSize} raiders, {kills} killed, {esc} got away, {empty} left empty, {lost} ore lost, {wrecked} destroyed of {rBase}, downs {downs}{GunTail}");
            Telemetry.Log("raid_end", "held", held, "size", rSize, "kills", kills, "escaped", esc, "left_empty", empty, "lost", lost, "wrecked", wrecked, "base", rBase, "downs", downs);
            // raid addendum C: the death-spiral guard. A raid that destroyed a quarter of the base buys a long rest.
            if (rBase > 0 && wrecked >= rBase * Knobs.Get("spiral_share", 0.25f))
            {
                RaidQuietUntil = Mathf.Max(RaidQuietUntil, T + Knobs.Get("relax_s", 60f) + Knobs.Get("spiral_rest_s", 240f));
                Note($"SPIRAL REST: {wrecked}/{rBase} destroyed, next raid not before {RaidQuietUntil / 60f:0.0} min");
                Telemetry.Log("spiral_rest", "destroyed", wrecked, "base", rBase, "until", RaidQuietUntil);
            }
            LastKillAt = Vector3.zero;
        }

        // For the nest: an open side, or -1 if none is open.
        public static int PickSideFor() { for (int s = 0; s < 4; s++) if (Open[s]) return PickSide(); return -1; }

        // An open side, leaning toward the one with the most loot lying around.
        static int PickSide()
        {
            var w = new float[4]; float sum = 0;
            for (int s = 0; s < 4; s++) if (Open[s]) w[s] = 1f;
            foreach (var p in Spill.All) if (p) w[SideOfPos(p.transform.position)] += p.ore.Count * 0.2f;
            foreach (var c in Chest.All) if (c != null) w[SideOfPos(c.Centre)] += c.items.Count * 0.05f;
            for (int s = 0; s < 4; s++) { if (!Open[s]) w[s] = 0; sum += w[s]; }
            float r = Random.value * sum;
            for (int s = 0; s < 4; s++) { if (w[s] <= 0) continue; if ((r -= w[s]) <= 0) return s; }
            return 2;
        }

        static void Spawn(Pending p)
        {
            if (!EnemyOn(p)) return; // C2-A: off in M1 by knob
            float far = Mathf.Min(EngineCore.Half + Power.Radius + 14f, 57f);
            var at = p.hasPos ? p.pos + new Vector3(Random.Range(-3f, 3f), 0, Random.Range(-3f, 3f)) : Out(p.side) * far + Across(p.side) * Random.Range(-Power.HalfWidth, Power.HalfWidth);
            if (p.hunter && !p.hasPos) at = Out(p.side) * far; // the pack flanks (spread below)
            if (!p.hasPos && p.spread != 0f) at = Quaternion.Euler(0, p.spread, 0) * at; // a group off the main line
            if (p.hasG && !p.hasPos) at = p.gpos + new Vector3(Random.Range(-2.5f, 2.5f), 0, Random.Range(-2.5f, 2.5f)); // R3: out of the front
            var g = Gleaner.Make(at, p.hasG ? SideOfPos(at) : p.side, p.brute, p.breach, p.hunter, p.caller, p.ranged);
            g.front = p.front;
            if (p.shriek) Sfx.Squeal(true); // the pack announces itself
            g.biter = p.biter; g.raider = p.raider; g.stray = p.stray; g.chewTile = p.chew; g.r.fromSump = p.sump;
            if (p.raider && !p.caller && !p.ranged && (!p.brute || Knobs.Get("grown_knocker", 0f) > 0f) && Random.value < Evo * Knobs.Get("evo_grown_share_max", 0.7f)) g.Grow(); // evolution A
        }

        // ---------------- breach raids ----------------
        // Build A item 5: tiers gate by research, not by stages (a stage clear is a gift pick only).
        // Tier 1 is complete when every tech in columns 0-2 is researched; that earns the first breach charge,
        // and no breach can start before it, even with a charge left over.
        public static int Tier1Left() { int n = 0; foreach (var t in Tech.Nodes) if (t.col <= Tier1Cols && !Tech.Done.Contains(t.id)) n++; return n; }
        // Tier 2 (columns Tier1Cols+1..fight_tier2_cols) earns the second pry bar the same way, so side 3 can open.
        public static int Tier2Left() { int n = 0, hi = Tier2Cols; foreach (var t in Tech.Nodes) if (t.col > Tier1Cols && t.col <= hi && !Tech.Done.Contains(t.id)) n++; return n; }
        public static void OnResearch()
        {
            if (!Tier1Done && Tier1Left() == 0)
            {
                Tier1Done = true;
                if (OpenCount + Charges < 4) Charges++;
                Flash("TIER 1 COMPLETE   a pry bar: hold E at a sealed side of the engine", Gold);
                Note($"TIER 1 COMPLETE at {T / 60f:0.0} min: pry bar earned ({Charges})");
                Telemetry.Log("tier1_complete", "charges", Charges, "researched", Tech.Done.Count);
            }
            if (Tier1Done && !Tier2Done && Tier2Left() == 0)
            {
                Tier2Done = true;
                if (OpenCount + Charges < 4) Charges++;
                Flash("TIER 2 COMPLETE   another pry bar: hold E at a sealed side of the engine", Gold);
                Note($"TIER 2 COMPLETE at {T / 60f:0.0} min: pry bar earned ({Charges})");
                Telemetry.Log("tier2_complete", "charges", Charges, "researched", Tech.Done.Count);
            }
        }

        public static bool StartBreach(int side)
        {
            if (!CanBreach || Open[side]) return false;
            BreachSide = side; BreachT = -BreachWarn; BreachWave = 0;
            BreachTotal = Mathf.Max(6, Mathf.RoundToInt(1.5f * RaidSizeNow));
            // #41: no flash; the objective line says "Get to the <side> seal" with a draining bar
            IsoCamera.Kick(0.2f); // no sound here (Sound 12-03: the raid warning plays once, at the raid call)
            Note($"BREACH started at the {SideName(side)} side ({BreachTotal} Siphons in 3 waves)");
            Telemetry.Log("breach_start", "side", SideName(side), "gleaners", BreachTotal);
            return true;
        }

        void BreachTick()
        {
            if (!Breaching) return;
            BreachT += Time.deltaTime;
            while (BreachWave < 3 && BreachT >= BreachWave * BreachWaveGap)
            {
                int w = BreachWave++;
                int n = BreachTotal / 3 + (w == 2 ? BreachTotal % 3 : 0);
                for (int i = 0; i < n; i++) pending.Add(new Pending { at = T + i * 0.35f, side = BreachSide, breach = true });
                if (w == 2 && Shift.I && Shift.I.index >= 1) pending.Add(new Pending { at = T + 1.5f, side = BreachSide, brute = true, breach = true });
                if (w == 0) { Flash("SEAL CRACKS", Gold); IsoCamera.Kick(0.45f); Sfx.Boom(); } // #41: two words, no wave count
                else IsoCamera.Kick(0.15f); // #41: no word; the kick and the seal bar's jump say it
            }
            if (BreachWave >= 3 && !pending.Exists(p => p.breach) && Gleaner.CountBreach() == 0) WinBreach();
        }

        void WinBreach()
        {
            int side = BreachSide;
            Open[side] = true; Charges--; BreachSide = -1; RaidQuietUntil = T + BreachQuiet; Breaches++;
            // the breach bounty: a bonus spill on the new side (paid and rolled as before; no odds or x3 on screen: hide-casino-words, HUD v1 s6)
            bool x3 = Random.value < BountyX3;
            int n = Random.Range(BountyMin, BountyMax + 1) * (x3 ? 3 : 1);
            var t = SideOre(side);
            var at = WallPoint(side, Vector3.zero, 3f) + Across(side) * Random.Range(-4f, 4f);
            Spill.MakeAt(at, t, n);
            SurgeColumn.Make(at, Ore.Color(t), x3);
            Sfx.Surge(x3); IsoCamera.Kick(0.6f);
            Flash($"{char.ToUpper(SideName(side)[0])}{SideName(side).Substring(1)} side open.", new Color(0.8f, 0.8f, 0.8f)); // quiet line (Lead item 6, WB ch 9)
            Note($"BREACH WON: {SideName(side)} side open; bounty {n} {t}{(x3 ? " (x3)" : "")}");
            Telemetry.Log("breach_win", "side", SideName(side), "bounty", n, "x3", x3);
        }

        static OreType SideOre(int side)
        {
            var c = new int[Ore.All.Length];
            foreach (var d in Deposit.All) if (d && SideOfPos(d.Centre) == side && d.type != OreType.Coal) c[(int)d.type]++;
            int best = 0; for (int i = 1; i < c.Length; i++) if (c[i] > c[best]) best = i;
            return c[best] > 0 ? (OreType)best : OreType.Iron;
        }

        // Playtest 1 item 6: leave third person for the engine (the burn uses Q/E, which are the stroke keys in Fight mode).
        public static void ToEngine()
        {
            if (!On) return;
            On = false; swoopPending = false; Aiming = false; // part 2: holsters, the view stays (the REV view glides from it and back)
            Telemetry.Log("mode", "fight", false, "auto", "ignite");
        }
        // Third person part 2: B to the Build view holsters the gun (no gun in iso).
        public static void Holster()
        {
            if (!On) return;
            On = false; swoopPending = false; Aiming = false;
            Telemetry.Log("mode", "fight", false, "auto", "build");
        }

        // PLAY3-2 (director play 3): with the gun out a left click on a building in reach opens its window, and that click is not a
        // shot. The clash with the fire button is settled by: ring1_gun_click_open 1; not while aiming (right mouse held: a click is
        // always a shot); not with a live raider within ring1_gun_open_raider_m (in a fight a click is a shot); the first press only
        // (holding the button with the crosshair off a building fires as before).
        public static bool ClickOpens(Engineer en)
        {
            if (!en || Knobs.Get("ring1_gun_click_open", 1f) < 0.5f || In.RightHeld) return false;
            float m = Knobs.Get("ring1_gun_open_raider_m", 10f);
            return m <= 0f || !RaiderNear(en.transform.position, m);
        }
        static bool RaiderNear(Vector3 p, float m)
        {
            foreach (var r in Raider.All) { if (r.dead) continue; var d = r.pos - p; d.y = 0f; if (d.sqrMagnitude < m * m) return true; }
            return false;
        }

        public static void OnDowned()
        {
            Downs++;
            // §15 #3 (hard start): a down drops down_clip_drop of your clips in a pile you can pick up. Only with first_down_soft 1 does
            // the first down keep them (M1-11 sets it 0: every down drops them, the first too). Picked-up clips go back to your stock.
            { var en0 = Engineer.I; int drop = Mathf.FloorToInt(Clips * Knobs.Get("down_clip_drop", 0.5f)); bool soft = Downs == 1 && Knobs.GetI("first_down_soft", 1) == 1;
              if (en0 && drop > 0 && !soft) { Clips -= drop; Spill.MakeAt(en0.transform.position + new Vector3(1f, 0f, 0.5f), OreType.Clip, drop); Telemetry.Log("down_clip_drop", "clips", drop, "left", Clips); } }
            if (!Breaching) return;
            int side = BreachSide;
            BreachSide = -1; BreachCool = BreachCooldown; BreachFails++; RaidQuietUntil = T + BreachQuiet;
            pending.RemoveAll(p => p.breach);
            foreach (var g in Gleaner.All) if (g && g.breach) g.Retreat();
            Flash($"BREACH FAILED   the {SideName(side)} seal slams shut. Try again in {BreachCooldown:0}s", Red);
            Note($"BREACH FAILED at the {SideName(side)} side (downed)");
            Telemetry.Log("breach_fail", "side", SideName(side));
        }

        // ---------------- engine hooks ----------------
        // Build A item 2: building never calls raids; drill surges no longer add Noise. Only ships do.
        public static void OnSurge(bool deep) { }

        public static void OnShip(float steps, int tier, int bars)
        {
            float ratio = Director.OnShip(bars);       // Noise and Haul
            StrikeCall.OnShip(steps, tier, ratio);     // item 4: ships fill the stroke charge
        }

        public static void Crack(float pct)
        {
            GameState.Integrity = Mathf.Max(0, GameState.Integrity - pct);
            Cracked += pct;
            if (GameState.Integrity <= 0) { Telemetry.Log("engine_dark_by_gleaners"); Shift.I?.EngineDark(); }
        }

        // ---------------- the gun ----------------
        // Hit stop (M0-3, recode audit): a big kill lands with an impact frame on this screen only: a white flash, a held hit
        // marker and a camera punch, for fight_hitstop_s real seconds. It no longer touches Time.timeScale: a client must never
        // slow the host's sim (fight_hitstop_scale is unused now).
        public static float StopLeft, StopAt = -99f; // StopAt: the last flash (unscaled time)
        public static void HitStop(float s)
        {
            if (s <= 0f || StopLeft > 0f) return;
            if (Time.unscaledTime - StopAt < Knobs.Get("fight_hitstop_flash_gap_s", 0.33f)) return; // at most ~3 flashes a second (no strobe)
            StopAt = Time.unscaledTime;
            StopLeft = s; HitMarkT = Mathf.Max(HitMarkT, s + 0.12f);
            IsoCamera.Kick(Knobs.Get("fight_hitstop_kick", 0.12f));
        }
        static void HitStopTick() { if (StopLeft > 0f) StopLeft = Mathf.Max(0f, StopLeft - Time.unscaledDeltaTime); }
        static int ShotMask => ~((1 << Layers.Player) | (1 << Layers.Debris));

        void ShootFromCamera()
        {
            var cam = Camera.main; var en = Engineer.I;
            if (!cam || !en) return;
            var ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            var chest = en.transform.position + Vector3.up * 1.3f;
            float skip = Mathf.Max(0, Vector3.Dot(chest - ray.origin, ray.direction)); // never hit what's between the camera and you
            var muzzle = chest + Quaternion.Euler(0, Yaw, 0) * new Vector3(0.3f, 0, 0.55f);
            Cmds.Shoot(ray.origin + ray.direction * skip, ray.direction, muzzle); // M0-3: the host takes the round and raycasts
            // gun punch: the barrel climbs a little and wanders sideways; aiming down sights halves it
            float rec = Knobs.Get("fight_recoil_deg", 0.3f) * (Aiming ? Knobs.Get("fight_recoil_ads_mult", 0.5f) : 1f);
            Pitch -= rec; Yaw += Random.Range(-1f, 1f) * Knobs.Get("fight_recoil_yaw_deg", 0.15f) * (Aiming ? 0.5f : 1f);
            IsoCamera.Kick(Knobs.Get("fight_shot_kick", 0.02f));
        }

        // Build A item 6: the bot fires along its own (imperfect) aim, in Fight mode, at the gun's fire rate.
        // Returns -1 if the gun was not ready, else 0: the shot is a command now, so a hit is counted in BotHits when the host applies it.
        public static int BotHits;
        public static int BotFire(Vector3 dir)
        {
            var en = Engineer.I;
            if (Knobs.GetI("test_bot_passive", 0) == 1) return -1; // M1-05 test aid: a bot that never shoots (wreckers seen through)
            if (!en || en.Dead || fireT > 0 || !SprintReady || !CanFire()) return -1; // the bot keeps the same mag + reload rules
            fireT = 1f / FireRate;
            var from = en.transform.position + Vector3.up * 1.3f;
            var muzzle = from + Quaternion.Euler(0, Yaw, 0) * new Vector3(0.3f, 0, 0.55f);
            Cmds.Shoot(from, dir.normalized, muzzle, 0, true); // M0-3: a command like the player's; its hit lands in BotHits
            return 0;
        }

        // retune 4: gun use per raid, for the RAID lines (fire_s = shots / fire rate)
        static int rShots, rHits;
        static string GunTail => $", shots {rShots}, hits {rHits}, fire_s {rShots / FireRate:0}";
        // M0-3: the host's side of a shot (Cmds.ApplyShoot): spread, bloom, the raycast and the damage. What the screen shows
        // (tracer, sounds, hit marker, sparks, the hit stop) is in Shot, the view's reaction to the applied command.
        public struct Shot { public Vector3 muzzle, end, at, normal; public bool hit, marker, spark, bigKill, armour; public int who; } // armour: a bounce off armour; who: the target (hit sounds, one per 60 ms each)
        public static Shot LastShot;
        // PF-3 item 9 (Lead call, as Factorio): your own shots never hurt your own buildings. They never did damage (only raiders,
        // nests and dummies take it), but a building's boxes stopped the round, so a raider behind a wall or a machine was safe.
        // Now the round passes through every building (anything under a View) and goes on to what is behind.
        // PF-3 review: one nearest-hit cast at a time, restarting just past each own building, so a shot across a long belt line or
        // wall row never drops the raider behind it (an unsorted NonAlloc buffer could). Capped so a wall of colliders cannot stall a frame.
        public static bool ShotRay(Vector3 from, Vector3 dir, float range, out RaycastHit hit)
        {
            float gone = 0f;
            for (int i = 0; i < 256 && gone < range; i++)
            {
                if (!Physics.Raycast(from, dir, out hit, range - gone, ShotMask, QueryTriggerInteraction.Ignore)) return false;
                if (!hit.collider.GetComponentInParent<View>()) { hit.distance += gone; return true; } // not ours: this is what the round hits
                float step = hit.distance + 0.01f; // our own building: the round goes through
                from += dir * step; gone += step;
            }
            hit = default; return false;
        }
        internal static bool HostShoot(Vector3 from, Vector3 dir, Vector3 muzzle)
        {
            float range = GunRange;
            var o = new Shot { muzzle = muzzle };
            dir = Spread(dir); // gun spec v01: hip 2.5 / aimed 0.8 deg + bloom; the bot's shots spread the same
            Bloom = Mathf.Min(Bloom + Knobs.Get("fight_bloom_deg", 0.08f), Knobs.Get("fight_bloom_max_deg", 2f));
            o.end = from + dir * range;
            int si = Swarm.Ray(from, dir, range, out float sd); // swarm spike: plain-data Swarmlings have no colliders
            bool wh = ShotRay(from, dir, si >= 0 ? sd : range, out var hit);
            var rg = Ring1Enemy.RayHit(from, dir, wh ? hit.distance : si >= 0 ? sd : range, out float rd); // FUN-1e: the raider as big as it looks
            if (rg)
            {
                o.end = o.at = from + dir * Mathf.Max(rd, Vector3.Dot(rg.transform.position + Vector3.up * 0.8f - from, dir) - Knobs.Get("ring1_enemy_hit_spark_m", 0.45f)); o.normal = -dir; // the spark on the body, not in the air in front of the legs
                Sides.Hit(rg.r, GunDamage * Falloff(rd), dir, Engineer.I); o.marker = o.hit = o.spark = true; o.who = rg.GetHashCode();
            }
            else if (wh)
            {
                o.end = o.at = hit.point; o.normal = hit.normal;
                float dmg = GunDamage * Falloff(hit.distance);
                var g = hit.collider.GetComponentInParent<Gleaner>();
                if (g && g.r != null && g.r.ring1) { Sides.Hit(g.r, dmg, dir, Engineer.I); o.marker = o.hit = o.spark = true; o.who = g.GetHashCode(); } // R6a build rule 2: the pistol hits through the one damage routine
                else if (g)
                {
                    Raider.GunShot = true; o.marker = g.HitAt(dmg, dir, hit.point); Raider.GunShot = false; o.hit = o.spark = true; o.armour = !o.marker; o.who = g.GetHashCode(); // a Knocker v2 bounce: sparks + the armour clank, no hit-marker
                    o.bigKill = g.hp <= 0f && (g.brute || g.hunter); // a big kill lands
                }
                else { var n = hit.collider.GetComponentInParent<Nest>(); if (n) { n.Hit(dmg, true); o.hit = o.marker = true; o.who = n.GetHashCode(); } else { var dm = hit.collider.GetComponentInParent<Dummy>(); if (dm) { dm.Hit(dmg, hit.point, hit.distance); o.hit = o.marker = o.spark = true; o.who = dm.GetHashCode(); } } } // Fight Gym practice dummies
            }
            else if (si >= 0) { o.end = from + dir * sd; Swarm.Hit(si, GunDamage * Falloff(sd), dir); o.hit = o.marker = true; o.at = o.end; o.who = -1 - si; }
            if (raidLive) { rShots++; if (o.hit) rHits++; }
            LastShot = o;
            return o.hit;
        }

        // the view's reaction to an applied Shoot (Cmds.OnResult): on this screen only
        public static int ShotsShown; // CHAR-2: the body's fire clip follows the shots this screen showed
        internal static void ShowShot(Shot o)
        {
            ShotsShown++;
            if (o.marker) { HitMarkT = Mathf.Max(HitMarkT, 0.12f); if (!HitSfx.Weak(o.at, o.who) && !Feel.FeelCore.MuteOld("hit")) Sfx.Hit(); } // FEEL-1: the feel layer's ting replaces it; // hit sounds v02: a hit that hurts
            else if (o.armour && !HitSfx.Armour(o.at, o.who)) Sfx.Chip(); // a bounce off armour (else the old ping)
            if (o.spark) Tracer.Spark(o.at, o.normal);
            if (o.bigKill) HitStop(Knobs.Get("fight_hitstop_s", 0.05f));
            Tracer.Make(o.muzzle, o.end);
            if (!FightSfx.Shot(o.muzzle, !Endless && Ammo < 5)) Sfx.Shot(); // M1-08: gun B (the last 5 rounds thin), else the old shot
        }
    }

    // A shot: a bright streak, a muzzle flash (with a short light) and a shell casing; a spark where it hits.
    public class Tracer : MonoBehaviour
    {
        static Material m, flashM;
        public static void Make(Vector3 a, Vector3 b)
        {
            if (!m) { m = Prim.Emissive(new Color(1f, 0.85f, 0.4f)); m.SetColor("_EmissionColor", new Color(1f, 0.8f, 0.35f) * 4f); }
            if (!flashM) { flashM = Prim.Emissive(new Color(1f, 0.7f, 0.3f)); flashM.SetColor("_EmissionColor", new Color(1f, 0.65f, 0.25f) * 8f); }
            var go = new GameObject("Tracer");
            var l = go.AddComponent<LineRenderer>();
            l.positionCount = 2; l.SetPosition(0, a); l.SetPosition(1, b); l.widthMultiplier = 0.05f; l.sharedMaterial = m;
            l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Destroy(go, 0.05f);
            var fl = Prim.Shape(PrimitiveType.Sphere, "Muzzle", null, Vector3.one * Knobs.Get("fight_muzzle_m", 0.3f) * Random.Range(0.8f, 1.2f), a, Color.white);
            fl.GetComponent<Renderer>().sharedMaterial = flashM;
            float li = Knobs.Get("fight_muzzle_light", 4f);
            if (li > 0f) { var L = fl.AddComponent<Light>(); L.type = LightType.Point; L.color = new Color(1f, 0.7f, 0.35f); L.intensity = li; L.range = 5f; L.shadows = LightShadows.None; }
            Destroy(fl, Knobs.Get("fight_muzzle_s", 0.05f));
            var shell = Prim.Shape(PrimitiveType.Cube, "Casing", null, new Vector3(0.05f, 0.05f, 0.1f), a, new Color(0.85f, 0.7f, 0.3f), true);
            shell.layer = Layers.Debris;
            var rb = shell.AddComponent<Rigidbody>(); rb.linearVelocity = Random.insideUnitSphere * 1.5f + Vector3.up * 2.5f; rb.angularVelocity = Random.insideUnitSphere * 20f;
            Destroy(shell, 1.2f);
        }

        static Material sparkM;
        public static void Spark(Vector3 at, Vector3 normal)
        {
            float life = Knobs.Get("fight_hit_spark_s", 0.06f);
            if (life <= 0f) return;
            if (!sparkM) { sparkM = Prim.Emissive(new Color(1f, 0.9f, 0.6f)); sparkM.SetColor("_EmissionColor", new Color(1f, 0.85f, 0.5f) * 10f); }
            var sp = Prim.Shape(PrimitiveType.Sphere, "HitSpark", null, Vector3.one * Knobs.Get("fight_hit_spark_m", 0.35f), at + normal * 0.05f, Color.white);
            sp.GetComponent<Renderer>().sharedMaterial = sparkM;
            Destroy(sp, life);
        }
    }

    // The engine strike: a square wall of light rolls out from the engine on every ship and kills Gleaners it passes.
    public class StrikeWave : MonoBehaviour
    {
        const float Dur = 0.9f;
        float t, reach;
        readonly Transform[] walls = new Transform[4];
        Material m;
        readonly HashSet<Gleaner> hit = new HashSet<Gleaner>();

        public static void Make(float reach)
        {
            var go = new GameObject("EngineStrike");
            var w = go.AddComponent<StrikeWave>();
            w.reach = reach;
            w.m = Prim.Emissive(new Color(1f, 0.8f, 0.45f)); w.m.SetColor("_EmissionColor", new Color(1f, 0.75f, 0.35f) * 5f);
            for (int s = 0; s < 4; s++)
            {
                var b = Prim.Shape(PrimitiveType.Cube, "StrikeWall", go.transform, Vector3.one, Vector3.zero, Color.white);
                b.GetComponent<Renderer>().sharedMaterial = w.m;
                b.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                b.transform.rotation = Quaternion.LookRotation(Fight.Out(s));
                w.walls[s] = b.transform;
            }
            Sfx.Boom(); IsoCamera.Kick(0.35f + reach * 0.006f);
            Telemetry.Log("engine_strike", "reach", reach);
        }

        void Update()
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / Dur);
            float d = reach * (1f - (1f - k) * (1f - k)); // fast, then easing out
            float r = EngineCore.Half + d;
            for (int s = 0; s < 4; s++)
            {
                walls[s].position = Fight.Out(s) * r + Vector3.up * 1.6f * (1f - 0.5f * k);
                walls[s].localScale = new Vector3(2f * r, 3.2f * (1f - 0.6f * k), 0.35f);
            }
            m.SetColor("_EmissionColor", new Color(1f, 0.75f, 0.35f) * 5f * (1f - k));
            for (int i = Gleaner.All.Count - 1; i >= 0; i--)
            {
                var g = Gleaner.All[i];
                if (!g || hit.Contains(g)) continue;
                if (Blast.EdgeDist(g.transform.position) <= d) { hit.Add(g); g.Kill(true); }
            }
            if (t > Dur + 0.1f) { Destroy(m); Destroy(gameObject); }
        }
    }

    // The drop pod that brings the Diver back.
    public class DropPod : MonoBehaviour
    {
        float t, dur; Vector3 land;
        public static void Make(Vector3 at, float dur)
        {
            var go = new GameObject("DropPod");
            var p = go.AddComponent<DropPod>(); p.land = at; p.dur = dur;
            Prim.Shape(PrimitiveType.Capsule, "Pod", go.transform, new Vector3(1.1f, 1.2f, 1.1f), new Vector3(0, 1.2f, 0), new Color(0.92f, 0.9f, 0.85f));
            Prim.Shape(PrimitiveType.Cube, "Stripe", go.transform, new Vector3(1.15f, 0.2f, 1.15f), new Vector3(0, 1.4f, 0), new Color(0.95f, 0.7f, 0.15f));
            go.transform.position = at + Vector3.up * 40f;
        }
        void Update()
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / dur);
            transform.position = land + Vector3.up * 40f * (1f - k * k);
            if (k >= 1f && t - Time.deltaTime < dur) { IsoCamera.Kick(0.4f); Sfx.Boom(); }
            if (t > dur + 1.2f) Destroy(gameObject);
        }
    }

    // Build A item 3: after a raid, a beacon over each wreck ("back to a damaged base"). It goes when the wreck is mended.
    public class WreckMarker : MonoBehaviour
    {
        static readonly Dictionary<Building, WreckMarker> marks = new Dictionary<Building, WreckMarker>();
        static Material m;
        Building b; Transform pin; float t;
        public static int Count => marks.Count;

        public static int MarkAll()
        {
            int n = 0;
            foreach (var b in Grid.all) if (b != null && b.wrecked && !(b is EngineDock) && !marks.ContainsKey(b)) { Make(b); n++; }
            return n;
        }

        public static void MarkBreakIn(Building b) { if (b != null && !marks.ContainsKey(b)) Make(b, true); }

        static Material mRed;
        static void Make(Building b, bool breakIn = false)
        {
            if (breakIn && !mRed) { mRed = Prim.Emissive(new Color(1f, 0.15f, 0.1f)); mRed.SetColor("_EmissionColor", new Color(1f, 0.12f, 0.08f) * 5f); }
            if (!m) { m = Prim.Emissive(new Color(1f, 0.45f, 0.2f)); m.SetColor("_EmissionColor", new Color(1f, 0.4f, 0.15f) * 3f); }
            var go = new GameObject("WreckMarker");
            var w = go.AddComponent<WreckMarker>(); w.b = b;
            go.transform.position = w.At();
            var p = Prim.Shape(PrimitiveType.Cube, "Pin", go.transform, new Vector3(0.35f, 0.35f, 0.35f), Vector3.up * 3f, Color.white);
            p.transform.localRotation = Quaternion.Euler(45f, 0, 45f);
            p.GetComponent<Renderer>().sharedMaterial = m;
            p.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var s = Prim.Shape(PrimitiveType.Cylinder, "Stem", go.transform, new Vector3(0.06f, 1f, 0.06f), Vector3.up * 1.8f, Color.white);
            s.GetComponent<Renderer>().sharedMaterial = m;
            s.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            foreach (var c in go.GetComponentsInChildren<Collider>()) Destroy(c);
            if (breakIn)
            {
                p.GetComponent<Renderer>().sharedMaterial = mRed; s.GetComponent<Renderer>().sharedMaterial = mRed;
                go.transform.localScale = Vector3.one * 1.8f; // taller than the 4 m wall around it
            }
            w.pin = p.transform;
            marks[b] = w;
        }

        // rebuild: the pin stands over the building's view xz (views spawn at the centre or origin tile); the sim Centre if it has no view
        Vector3 At()
        {
            var v = Views.Get(b.id);
            if (!v) return b.Centre; var p = v.transform.position; return new Vector3(p.x, 0f, p.z);
        }

        void Update()
        {
            if (b == null || Grid.Get(b.id) != b || !b.wrecked) { Destroy(gameObject); return; }
            transform.position = At();
            t += Time.deltaTime;
            pin.localPosition = Vector3.up * (3f + 0.25f * Mathf.Sin(t * 3f));
            pin.Rotate(0, 90f * Time.deltaTime, 0, Space.World);
            bool show = !Storm.HudBlind; if (shown != show) { shown = show; foreach (var r in GetComponentsInChildren<Renderer>(true)) r.enabled = show; } // TUNE-1: no pins in a blizzard
        }
        bool shown = true;

        void OnDestroy() { if (b != null && marks.TryGetValue(b, out var w) && w == this) marks.Remove(b); }
    }

    // v8 slice 2: walls. Cheap, tough, block Gleaners (Brutes chew through).
    public class Wall : Building
    {
        public static Wall Make(Vector2Int tile)
        {
            var w = new Wall { kind = BKind.Wall, origin = tile, dir = 0 };
            Grid.Register(w);
            Views.Spawn<WallView>(w, "Wall", Grid.ToWorld(tile)); // rebuild: the look is a view; Wall itself has no sim state beyond Building's
            return w;
        }
        public override bool CanRotate => false;
        public override void OnWreck() => Fight.OnWallWrecked(this);
    }

    // The wall's look: a block and a gold cap, dithered out between the camera and the Driver, on the Wall camera layer.
    public class WallView : View
    {
        protected override void Build()
        {
            var blk = Prim.Box("Block", transform, new Vector3(1f, Fight.WallH, 1f), Vector3.zero, new Color(0.42f, 0.43f, 0.46f));
            var cap = Prim.Box("Cap", transform, new Vector3(1.04f, 0.12f, 1.04f), new Vector3(0, Fight.WallH, 0), new Color(0.6f, 0.5f, 0.25f), false);
            WallFade.Apply(blk.GetComponent<Renderer>(), cap.GetComponent<Renderer>()); // dithers out between the camera and the Driver
            foreach (var t in GetComponentsInChildren<Transform>(true)) t.gameObject.layer = Layers.Wall; // the camera's sphere cast skips walls
        }
        protected override void Draw(float dt) { }
    }
}
