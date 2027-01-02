using System.Collections.Generic;
using System.Diagnostics;
using GE.Survival.Core;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace GE.Survival.Swarm
{
    // SWARM-1 (Lead 12-19): many cheap swarm machines. No per-enemy pathfinding, Animator, rigidbody or GameObject: plain arrays,
    // shared flow maps (to the target; to the player for the ones that saw him) built a slice per frame, a spatial hash for keeping
    // apart, procedural spike-leg motion, all drawn instanced (body, legs, the eye; corpses and debris). Only some get a
    // pooled collider (body + an "eye" child; the close ones and those along the aim line) so the gun hits them through IHit. Grey box; every number is a start value.
    // SWARM-1b (Lead 12-19, after the gun play): 2 body hits or 1 eye hit; waves come in clumps and lines (SpawnGroup); a body on a
    // ledge jumps down (drops allowed) and an unreachable one scrambles to the nearest reachable cell.
    [System.Serializable]
    public sealed class SwarmSettings
    {
        [Tooltip("HARM-1: what a machine is made of (a row of Tables/materials.csv): its share of each kind of hit, with harm.materials on")] public string material = "metal";
        [Tooltip("Run speed on the snow, m/s (min, max); a group shares one speed so clumps and lines hold together")] public Vector2 speedMs = new Vector2(4.2f, 5.4f);
        [Tooltip("Turn rate toward the flow, deg/s")] public float turnDeg = 360f;
        [Tooltip("Keep this far apart, m, and how hard")] public float apartM = 0.9f, apartPush = 6f;
        [Tooltip("Body: length, width, height of the shell, m; its belly above the snow, m")] public Vector3 bodyM = new Vector3(0.7f, 0.42f, 0.22f); public float bellyM = 0.42f;
        [Tooltip("Spike legs: stride, lift, steps per metre")] public float strideM = 0.32f, liftM = 0.12f, stepsPerM = 1.6f;
        [Tooltip("SWARM-4: each body's health; a hit takes its damage (pistol/rifle 10 = two hits, axe 30 = one, a blast of 20+ = one); an eye hit always kills")] public float hp = 40f;
        [Tooltip("SWARM-4: a hit that does not kill: the body rears back up to this, deg (a hit under a quarter of its health: a small jolt, never none); its own knock, this loud (0 = only the weapon's sound)")] public float flinchDeg = 24f, flinchVol = 0.35f;
        [Tooltip("A body hit shoves it back, m/s")] public float knockMs = 3f;
        [Tooltip("Colliders for this many (the gun's targets), within this range, m: every one within closeM first, then the ones nearest the camera's aim line (by angle), so any one you can see and aim at answers a shot")] public int colliders = 96; public float colliderRangeM = 150f, colliderCloseM = 4f;
        [Tooltip("Flow map: cell size, m; rebuilt at most this often, s; CPU per frame for a rebuild in progress, ms")] public float flowCellM = 1f, flowEveryS = 0.2f, flowBudgetMs = 0.8f;
        [Tooltip("Flow map: a local window this wide round the site (the sleeper), m; outside it they run straight at the window")] public float windowM = 128f;
        [Tooltip("MAP-READ-1: the map moves to another place (a sleeper he comes near, the crash again): this much of the new one is read each frame, ms; until it is whole they walk on the old one. Sheet row enemy.map_read_ms")] public float siteReadMs = 1f;
        [Tooltip("A climb higher than this between neighbouring cells blocks (a rock face), m per cell (0.9 at 1 m = 42 deg)")] public float maxStepM = 0.9f;
        [Tooltip("A drop down higher than this between neighbouring cells blocks; lower ones they jump down, m")] public float dropM = 2.5f;
        [Tooltip("Uphill: each metre of rise adds this many cells' cost; speed x (1 - this x the slope) going up")] public float climbCost = 4f, climbSlow = 0.8f;
        [Tooltip("A wall cell in the way costs this many open cells (they go round if it is shorter, else gnaw through)")] public int wallCost = 25;
        [Tooltip("Stop this far from the target, m")] public float reachM = 1.1f;
        // SWARM-3 (Lead 12-19): a wall one piece high they scrabble up and over (slowed); two pieces or more they go round or gnaw
        [Tooltip("SWARM-3: a wall this high or lower (its top over the ground) they climb over, m (one piece is 1.2 m); higher: round or gnaw")] public float climbWallM = 1.5f;
        [Tooltip("SWARM-3: one climb over takes this long, s (the slow-down)")] public float climbWallS = 1.0f;
        [Tooltip("SWARM-3: a climbable wall cell costs this many open cells in the flow (going round is taken if it is shorter)")] public int climbWallCost = 8;
        [Tooltip("SWARM-3b: a busy climb cell: the next one goes over at a free one within this, m (along the wall)")] public float climbSpreadM = 3f;
        [Tooltip("SWARM-3b: how far ahead a body claims the low wall cell it heads for, m")] public float climbLookM = 2.5f;
        // PILE-1 (director 12-20, Lead approved): at a wall too high to climb, the ones pressing one face pile up on each other, a ramp
        // leaning on the wall (widest at the foot); the top one goes over when its feet + the climb reach the wall top. Off: as before
        [Tooltip("PILE-1: the swarm climbs over each other at a wall too high to climb (off = as before)")] public bool pileOn = false;
        // SWARM-CLIMB-1 step 1, off: SwarmClimb.cs
        [Tooltip("SWARM-CLIMB-1: some climb a wall of any height, up, over and down (off = as before: over a low one, else round or gnaw)")] public bool climbHigh = false;
        [Tooltip("SWARM-CLIMB-1: this share climbs, the rest gnaws (fixed for each at birth); up and down a face, m/s; a part standing out this far closes that side, m; no higher than this, m (0 = any height)")] public float climbShare = 0.5f, climbSpeedMs = 1f, climbDownMs = 2f, climbLipM = 0.5f, climbMaxM = 0f;
        [Tooltip("PILE-1: bodies a layer (this many pressing one wall face make one layer)")] public int pileLayerN = 3;
        [Tooltip("PILE-1: one layer of bodies is this high, m")] public float pileLayerM = 0.64f;
        [Tooltip("PILE-1: a pile up to this high (the top one's feet), m")] public float pileMaxM = 2.4f;
        [Tooltip("PILE-1: pressing the wall this long joins the pile, s; rising into a place takes this long, s; a kill under them drops the ones above in this, s")] public float pilePressS = 0.3f, pileRiseS = 0.4f, pileDropS = 0.25f;
        [Tooltip("PILE-1: one pressing the same wall face within this of a pile (along the wall) joins it (the biggest in reach), scrambling along the wall to its place, m")] public float pileFaceM = 3f;
        [Tooltip("A wall piece blocks a cell only if it starts within this over the ground, m (the body's back is at 0.96: above it they walk under)")] public float wallBandM = 0.95f;
        [Tooltip("Corpses lie this long, s, then sink away")] public float corpseS = 8f;
        [Tooltip("Drawn by groups: one square of this many metres each, left out when no camera or shadow picture sees it (0 = all in one, always drawn)")] public float drawCellM = 32f;
        // SWARM-1e (Lead 12-19): a wave fans out in the open instead of one file down the flow line. Each one keeps a lane (-1..1, from
        // where it stood in its group: a line keeps its whole width, a clump about two thirds, each group its own share) and steers that
        // share sideways off the flow; none where the side is closed (a wall, a rock face: they squeeze), fading out near the target.
        // SWARM-5 (Lead 12-19, director approved): fewer, bigger, harder. Every number a start value (Alt+T); balance is the director's.
        [Tooltip("SWARM-5: body size x this (shell, legs, belly height, keep-apart distance, the gun's hit box)")] public float size = 1.5f;
        [Tooltip("SWARM-5: run speed = the player's walk speed x a share in this range per group (off: speedMs as set); the walk is read from the player's mover at the start")] public bool walkSpeed = true; public Vector2 walkShare = new Vector2(0.92f, 1.08f);
        [Tooltip("SWARM-5: snow slows them as it slows him (his own snow rule at their feet)")] public bool snowSlows = true;
        [Tooltip("ENEMY-GROUND-1 (Coder 3, Lead grant 12-28; off = as before): the ground rules of the player on the machines. Shares: 1 = as the player, 0 = none. Snow slowing; uphill slowing by his slope rule (in place of climbSlow); how deep the drawn body stands in loose snow (look only); the extra map cost of deep snow")] public bool groundRules = true; public float snowSlowShare = 1f, slopeSlowShare = 1f, sinkShare = 1f, snowCostShare = 1f;
        [Tooltip("ENEMY-GROUND-1 office (all OFF = as before; each is a my-switches row enemy.*). slopeEveryFrame: the uphill slowing on the run speed every frame (off: one frame a cell, then it speeds back up). slopeStretch: the slope angle read through his SLOPE-50 stretch (his walk cap), as he reads it. trailReread: every trailRereadS s the deep-snow cost of the cells within trailRereadM of him is read again, so their way finds a trail he packed, and the map's prices are counted in twelfths (each pass makes it cheaper). packsSnow: a kind that packs snow (GroundFeet.PackShare; today only the charger, the swarm packs none) leaves a lane. waterCloses: open water deeper than their belly is closed ground (they go round)")] public bool slopeEveryFrame = false, slopeStretch = false, waterCloses = false, trailReread = false, packsSnow = false; public float trailRereadS = 3f, trailRereadM = 12f;
        [Tooltip("SWARM-5: shells never come closer than this share of the keep-apart (a hard floor)")] public float hardShare = 0.8f;
        [Tooltip("SWARM-5: unused (SwarmLife's keep-out sets the ring now); circles at this, deg/s")] public float pressM = 2.5f, circleDegS = 28f;
        [Tooltip("Fan-out: how far each steers sideways off the flow line (0 = one file down the flow)")] [Range(0f, 1f)] public float fanShare = 0.4f;
        [Tooltip("Fan-out: the most a lane turns off the straight line at share 1, deg")] public float fanDeg = 60f;
        [Tooltip("SWARM-FLIP-1, off: a machine is not pushed off a ledge into a cell its own map rates dearer when it could not step back up; and a map finished after the ground changed is made again")] public bool steadyWay;
        [Tooltip("Fan-out fades from full beyond the far, to none inside the near, m from the target")] public Vector2 fanFadeM = new Vector2(5f, 14f);
    }

    public sealed partial class SwarmRig : MonoBehaviour
    {
        public SwarmSettings settings = new SwarmSettings();
        public static SwarmRig I { get; private set; }
        // TWO-PLAYS (12-23): Play starts without a domain reload: a static lives into the next Play
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { I = null; RelaxPasses = RelaxPasses0; GateOldMove = PileWhy = false; PressN.Clear(); PressSaid.Clear(); }
        public IGroundHost Host;

        // ---------------- the agents (struct of arrays) ----------------
        public const int Max = 1024;
        public int Count { get; private set; }
        public readonly Vector3[] Pos = new Vector3[Max];
        public readonly Vector3[] Vel = new Vector3[Max];
        readonly float[] yaw = new float[Max], gait = new float[Max], speed = new float[Max], hitT = new float[Max], flinchK = new float[Max];
        public readonly float[] Hp = new float[Max], LungeT = new float[Max];
        // what each one is doing (SwarmLife sets it): Run = the flow to the target; Chase = the flow to the player; Go = straight at
        // Goal (a burning piece); Drag = straight at Goal, slower, carrying the wood
        public enum Mode : byte { Run, Chase, Go, Drag }
        public readonly Mode[] Doing = new Mode[Max];
        public readonly Vector3[] Goal = new Vector3[Max];
        public readonly float[] Lane = new float[Max];
        // SWARM-5: a hunter's place round him: Ring > 0 = keep that far on its bearing RingDeg (it circles); 0 = straight in (a biter)
        public readonly int[] Gen = new int[Max]; // bumped at each spawn (SwarmLife's tickets know a reused slot)
        public readonly float[] Ring = new float[Max], RingDeg = new float[Max]; public readonly sbyte[] RingDir = new sbyte[Max];
        readonly float[] snowK = new float[Max];
        readonly float[] sinkM = new float[Max]; byte[] snowC; public int SnowCostCells { get; private set; } float trailT; public int TrailCellsChanged { get; private set; } // ENEMY-GROUND-1 office // ENEMY-GROUND-1: how deep each is drawn in the snow, m; the map's extra cost per cell for deep snow; cells that carry one
        // SWARM-5 part 2: how it reads (0 a raider, 1 a hunter, 2 a biter), its bite wind-up (0..1), backing off after a hit till,
        // its own run target (a wall-gnawer's wall, a guard's place round the site)
        public readonly byte[] Look = new byte[Max]; public readonly float[] Wind = new float[Max], BackUntil = new float[Max];
        public float KeepOutC; public Vector3 CamBack; public float CamKeepC, CamCos = 0.82f; // SWARM-5: the wedge from him to his camera (no non-biter stands in it)
        float KeepOf(Vector3 dmUnit) => CamKeepC > KeepOutC && Vector3.Dot(dmUnit, CamBack) > CamCos ? CamKeepC : KeepOutC; // SWARM-5: centre distance from him the non-biters keep out of (SwarmLife sets it: keep-out + half a body)
        public readonly Vector3[] RunTo = new Vector3[Max]; public readonly byte[] HasRunTo = new byte[Max];
        public float WalkMs { get; private set; } // SWARM-5 read-out: the player's walk speed the bodies were set from, m/s (0 = not read)
        public float SizeK => Mathf.Max(0.2f, settings.size);
        public Vector3 BodyM => settings.bodyM * SizeK; public float BellyM => settings.bellyM * SizeK; public float ApartM => settings.apartM * SizeK; // fan-out lane, -1..1 (SpawnGroup sets it; a lone one gets a small random one)
        readonly byte[] alive = new byte[Max];
        public int Alive { get; private set; }
        public float UpdateMs { get; private set; }   // the swarm's own CPU time this frame (move + flow slices + draw lists)
        public float FlowMs => main != null ? (float)main.BuildMs : 0f;          // one whole rebuild, ms (spread over frames)
        public float FlowSliceMs => main != null ? (float)main.SliceMaxMs : 0f;  // the most one frame spent on it, ms
        int stuck; public int StuckNow => stuck; // agents in the window with no reachable cell near them
        // SYS-WATCH-1, machines that leave: sent by the raid clock (it sets RaidSpawn round its spawns), where it was born, on its way out (SwarmLeave)
        public bool RaidSpawn; public readonly bool[] FromRaid = new bool[Max], Leaving = new bool[Max]; public readonly Vector3[] Born = new Vector3[Max];
        public Vector3 Target;                         // where the flow leads (the player, the pulse source)
        public bool FollowPlayer = true;
        public Vector3 Site;              // the flow window's centre (the sleeper); unset = the player's start
        bool siteSet; public void SetSite(Vector3 p) { Site = p; siteSet = true; main = null; hgt = null; if (soonOn) { if (SoonAt(p)) soonRush = true; else SoonDrop(); } }
        // the world's own blocks the flat ground cannot see (the one world: open water; rocks): true = no way through
        public System.Func<float, float, bool> Blocked;
        // HULL-NIGHT-BUGS-1 (Lead grant 12-28, 'solid means solid'): a scene may name a solid floor over the ground (a machine stands on it, as he does) and a rule that keeps a body out of a solid
        // (from where it stood, to where it would stand: the place it may take). Neither set = the ground alone and no rule, as before
        public System.Func<float, float, float> FloorOver; public System.Func<Vector3, Vector3, Vector3> BodyRule;
        float FeetY(IGroundQuery g, float x, float z) { float h = g.SurfaceHeight(x, z); return FloorOver != null ? Mathf.Max(h, FloorOver(x, z)) : h; }

        void Awake() { I = this; if (System.Environment.GetEnvironmentVariable("SWARM_PILE") == "1") settings.pileOn = true; } // PILE-1: gates may switch it on (the bot siege, a curiosity)
        void OnDestroy() { SoonDrop(); KeepHook(null); PileLog(); if (I == this) I = null; }

        public int Spawn(Vector3 at, float yawDeg)
        {
            int k = -1; for (int i = 0; i < Count; i++) if (alive[i] == 0) { k = i; break; }
            if (k < 0) { if (Count >= Max) return -1; k = Count++; }
            PileReset(k); FromRaid[k] = RaidSpawn; Leaving[k] = false; Born[k] = at;
            Pos[k] = at; Vel[k] = Vector3.zero; yaw[k] = yawDeg; gait[k] = Random.value * 10f; speed[k] = Random.Range(settings.speedMs.x, settings.speedMs.y);
            Hp[k] = Mathf.Max(1f, settings.hp); walkLate[k] = walkLost[k] = 0; DownUntil[k] = 0f; Gen[k]++; climbT0[k] = 0f; climbPitch[k] = 0f; aimCell[k] = -1; Ring[k] = 0f; Look[k] = 0; Wind[k] = 0f; BackUntil[k] = 0f; HasRunTo[k] = 0; snowK[k] = 1f; RingDir[k] = (sbyte)(Random.value < 0.5f ? -1 : 1); hitT[k] = -9f; flinchK[k] = 0f; LungeT[k] = -9f; Doing[k] = Mode.Run; alive[k] = 1; Alive++; Lane[k] = Random.Range(-0.5f, 0.5f); ClimbBorn(k);
            return k;
        }
        public enum Shape { Clump, Line }
        // a wave group: a tight clump (a disc packed at the keep-apart distance) or a line abreast, all at one speed
        const float LaneMost = 1.3f; // the widest fan share a group can draw
        /// <summary>the most a member of a group turns off the straight line to its target while it runs (the fan-out), deg</summary>
        public float FanMostDeg => Mathf.Clamp01(settings.fanShare * LaneMost) * settings.fanDeg;
        public int SpawnGroup(Vector3 at, Vector3 toward, int n, Shape shape)
        {
            toward.y = 0f; toward = toward.sqrMagnitude > 1e-4f ? toward.normalized : Vector3.forward; var side = Vector3.Cross(Vector3.up, toward);
            float sp = Random.Range(settings.speedMs.x, settings.speedMs.y), yw = Mathf.Atan2(toward.x, toward.z) * Mathf.Rad2Deg, a = ApartM; int made = 0;
            float gm = Random.Range(0.6f, LaneMost), rMax = a * 0.62f * Mathf.Sqrt(Mathf.Max(1, n - 1)); // this group's own fan share; the clump's radius
            for (int i = 0; i < n; i++)
            {
                Vector3 p;
                if (shape == Shape.Line) p = at + side * ((i - (n - 1) * 0.5f) * a * 1.15f) + toward * Random.Range(-0.25f, 0.25f);
                else { float r = a * 0.62f * Mathf.Sqrt(i), ang = i * 2.39996f; p = at + side * (Mathf.Cos(ang) * r) + toward * (Mathf.Sin(ang) * r); }
                if (Host != null && Host.Ground != null) { if (!Host.Ground.Contains(p.x, p.z)) continue; p.y = Host.Ground.SurfaceHeight(p.x, p.z); }
                int k = Spawn(p, yw); if (k < 0) break; speed[k] = sp * Random.Range(0.97f, 1.03f); made++;
                float lat = Vector3.Dot(p - at, side); // where it stands across the group
                Lane[k] = shape == Shape.Line ? Mathf.Clamp(lat / Mathf.Max(0.5f, (n - 1) * 0.5f * a * 1.15f), -1f, 1f) * gm
                                              : Mathf.Clamp(lat / Mathf.Max(0.5f, rMax) * 0.7f + Random.Range(-0.15f, 0.15f), -1f, 1f) * gm;
            }
            return made;
        }
        public void Kill(int k)
        {
            if (k < 0 || k >= Count || alive[k] == 0) return; PileLeave(k, true); alive[k] = 0; Alive--;
            Died?.Invoke(k, Pos[k]);
            if (Mover == null) Corpse(k);
        }
        public void Remove(int k) { if (k < 0 || k >= Count || alive[k] == 0) return; PileLeave(k, true); alive[k] = 0; Alive--; } // taken away: no corpse, no scrap, no kill
        public event System.Action<int, Vector3> Died; // agent, where (SwarmLife: scrap drops, a dragged piece let go)
        public void Clear() { piles.Clear(); for (int i = 0; i < Max; i++) PileReset(i); for (int i = 0; i < Count; i++) alive[i] = 0; Count = 0; Alive = 0; corpseN = 0; debrisN = 0; }
        public bool IsAlive(int k) => k >= 0 && k < Count && alive[k] != 0;
        public float Yaw(int k) => yaw[k];

        // ---------------- the ground grid (the flow window) ----------------
        int fnx, fnz; Vector2 fo; float fc; float[] hgt; byte[] open; byte[] wall; int[] wallId, wallLow; float[] wallTop, topAll, lowMin; int wallsVer = -1, wallsSeen = int.MinValue; float wallsClimbM = -1f; // wall: 0 none, 1 standing (gnaw or round), 2 low (climb over)
        IBreakCell[] wallCells = new IBreakCell[0];
        public int Nx => fnx; public int Nz => fnz;
        void GridSetup()
        {
            if (!siteSet) Site = Host.StartPoint;
            fc = settings.flowCellM; fnx = fnz = Mathf.Max(8, Mathf.RoundToInt(settings.windowM / fc)); fo = new Vector2(Site.x - fnx * fc * 0.5f, Site.z - fnz * fc * 0.5f);
            int n = fnx * fnz; hgt = new float[n]; open = new byte[n]; wall = new byte[n]; wallId = new int[n]; wallLow = new int[n]; wallTop = new float[n]; topAll = new float[n]; lowMin = new float[n]; climbBusy = new float[n]; climbClaim = new float[n]; claimBy = new int[n]; wallsSeen = int.MinValue;
            if (soonWhole || SoonRushIn()) { SoonTake(); KeepFrom(); } else { ReadAll(); WholeReads++; } Walls();
            hashHead = new int[n]; hashNext = new int[Max];
            main = new Flow(this); toPlayer = new Flow(this); kind = null; mainHigh = toPlayerHigh = null; asks.Clear();
        }
        public bool InWindow(Vector3 p) => hgt != null && p.x >= fo.x && p.z >= fo.y && p.x < fo.x + fnx * fc && p.z < fo.y + fnz * fc;
        // the same ground the one world reads (the host's GroundData: firm ground + snow); off its grid or blocked by the world = closed
        public void ReadGround() { SoonNoPlace("a ground rule changed"); ReadAll(); }
        void ReadAll() { if (hgt == null || Host == null || Host.Ground == null) return; solidsSeen = SwarmSolids.Version; ReadCells(0, 0, fnx - 1, fnz - 1); KeepFrom(); }
        // ENV-1: only the cells this box touches (a hole in the ice): the flow is made again round it
        public void ReadGround(Vector2 min, Vector2 max)
        {
            SoonMark(min.x, min.y, max.x, max.y);
            if (hgt == null || Host == null || Host.Ground == null) return; // not set up yet: the set-up reads it all
            ReadCells(Mathf.Max(0, Mathf.FloorToInt((min.x - fo.x) / fc)), Mathf.Max(0, Mathf.FloorToInt((min.y - fo.y) / fc)), Mathf.Min(fnx - 1, Mathf.FloorToInt((max.x - fo.x) / fc)), Mathf.Min(fnz - 1, Mathf.FloorToInt((max.y - fo.y) / fc)));
        }
        /// <summary>HULL-OPEN-1: the same, and how many cells of the map opened and closed by it</summary>
        public void ReadGround(Vector2 min, Vector2 max, out int opened, out int shut)
        {
            opened = shut = 0; var was = open != null ? (byte[])open.Clone() : null; ReadGround(min, max); if (was == null || hgt == null) return;
            for (int c = 0; c < open.Length; c++) if (was[c] != open[c]) { if (open[c] != 0) opened++; else shut++; }
        }
        int solidsSeen;
        void ReadCells(int x0, int z0, int x1, int z1)
        {
            var g = Host.Ground; var gc = GroundCall; var feet = Feet;
            for (int z = z0; z <= z1; z++)
                for (int x = x0; x <= x1; x++)
                {
                    float wx = fo.x + (x + 0.5f) * fc, wz = fo.y + (z + 0.5f) * fc; int c = z * fnx + x;
                    CellRead(g, gc, feet, wx, wz, out open[c], out hgt[c], out byte snow);
                    if (settings.groundRules) { if (snowC == null || snowC.Length != open.Length) { snowC = new byte[open.Length]; SnowCostCells = 0; } if (snowC[c] != 0) SnowCostCells--; snowC[c] = snow; if (snowC[c] != 0) SnowCostCells++; } // ENEMY-GROUND-1: a cell where the snow halves the speed costs 2 more
                }
            CellsRead();
        }
        // one cell, the one answer for a map read at once and for one read a little each frame (SwarmSiteRead)
        void CellRead(GroundData g, SwarmGround gc, in GroundFeet feet, float wx, float wz, out byte isOpen, out float high, out byte snow)
        {
            bool on = !gc.Closed(wx, wz, feet, Blocked); // the shared ground call: the land's edge, the scene's older hook, the handed-over solids, deep open water (its switch off = as before)
            isOpen = (byte)(on ? 1 : 0); high = on ? g.SurfaceHeight(wx, wz) : 0f; snow = settings.groundRules ? SnowPrice(on ? SnowLeaves(gc, wx, wz, feet) : 1f) : (byte)0;
        }
        void CellsRead()
        {
            if (main != null) { main.Built = toPlayer.Built = new Vector2Int(int.MinValue, 0); main.Stale = toPlayer.Stale = true; if (mainHigh != null) { mainHigh.Built = toPlayerHigh.Built = main.Built; mainHigh.Stale = toPlayerHigh.Stale = true; } }
            wallsSeen = int.MinValue; reachOld = true; // the low/high wall marks read the ground height
        }
        // ENEMY-GROUND-1 (home 12-29, "easier each pass"): with enemy.trail_reread on, the map counts in twelfths of a point, so a trail walked once, three
        // times and six times has three prices; in whole points all three were 0. Off = whole points, as before. Every price is in the same unit (StepCost)
        const int FinePoint = 12; /* the finest a byte holds: 20 points x 12 = 240 */ int point = 1; public int PointParts => point;
        byte SnowPrice(float sh) => (byte)Mathf.Clamp(Mathf.RoundToInt(settings.snowCostShare * (1f / Mathf.Max(0.1f, sh) - 1f) * 2f * point), 0, 20 * point);
        // one source: with the switch on the map asks the very question the bodies ask (their own share of the snow with it); off = his whole rule, as before
        float SnowLeaves(SwarmGround gc, float x, float z, in GroundFeet feet) => point > 1 ? gc.Snow(x, z, feet) : gc.SnowRule(x, z);
        void PointUnit()
        {
            int want = settings.groundRules && settings.trailReread ? FinePoint : 1; if (want == point) return;
            point = want; main.Stop(); toPlayer.Stop(); if (mainHigh != null) { mainHigh.Stop(); toPlayerHigh.Stop(); } ReadGround(); // the old map's steps are in the other unit: read and made again
        }
        // a step from cell a to its neighbour b: -1 = no way (a rock face up, a drop too high, closed ground), else its cost
        internal int StepCost(int a, int b)
        {
            if (open[b] == 0) return -1; float rise = hgt[b] - hgt[a];
            if (rise > settings.maxStepM * fc || rise < -settings.dropM) return -1;
            return (1 + Mathf.RoundToInt(Mathf.Max(0f, rise) * settings.climbCost) + (wall[b] == 1 ? settings.wallCost : wall[b] == 2 ? settings.climbWallCost : 0)) * point + (settings.groundRules && snowC != null && snowC.Length == open.Length ? snowC[b] : 0);
        }
        Vector2Int CellOf(Vector3 p) => new Vector2Int(Mathf.Clamp(Mathf.FloorToInt((p.x - fo.x) / fc), 0, fnx - 1), Mathf.Clamp(Mathf.FloorToInt((p.z - fo.y) / fc), 0, fnz - 1));
        int Idx(Vector3 p) { var c = CellOf(p); return c.y * fnx + c.x; }
        void Walls()
        {
            System.Array.Clear(wall, 0, wall.Length); for (int q = 0; q < topAll.Length; q++) topAll[q] = -1e9f; var all = BreakCells.All; if (capped == null || capped.Length != wall.Length) capped = new byte[wall.Length]; else System.Array.Clear(capped, 0, capped.Length); if (wallCells.Length < all.Count) wallCells = new IBreakCell[all.Count];
            for (int w = 0; w < all.Count; w++)
            {
                var c = all[w]; wallCells[w] = c; if (c == null || !c.Blocking) continue; var b = c.Bounds; if (!InWindow(b.max) && !InWindow(b.min)) continue; var a0 = CellOf(b.min); var a1 = CellOf(b.max);
                for (int j = a0.y; j <= a1.y; j++) for (int i = a0.x; i <= a1.x; i++)
                {   // a stack: the cell keeps its highest piece (gnawed first while in reach; then the stack is lower) and its lowest (gnawed
                    // when the top is out of reach: 3+ high, Lead 12-19). A piece starting above wallBandM over the ground blocks nothing:
                    // the bodies walk under it (a piece left hanging when the one under it broke: Grid has no support rule)
                    int c2 = j * fnx + i; if (b.max.y > topAll[c2]) { topAll[c2] = b.max.y; wallId[c2] = w; }
                    if (c is ICapped cp && cp.Capped) capped[c2] = 1; // FALL-1b: a capped top (a floor over it): gnawed, piled to bite height, never climbed onto
                    if (b.min.y > hgt[c2] + settings.wallBandM) continue;
                    if (wall[c2] == 0 || b.max.y > wallTop[c2]) wallTop[c2] = b.max.y;
                    if (wall[c2] == 0 || b.min.y < lowMin[c2]) { lowMin[c2] = b.min.y; wallLow[c2] = w; }
                    wall[c2] = 1;
                }
            }
            for (int c2 = 0; c2 < wall.Length; c2++) if (wall[c2] != 0) { wallTop[c2] = Mathf.Max(wallTop[c2], topAll[c2]); if (wallTop[c2] - hgt[c2] <= settings.climbWallM && capped[c2] == 0) wall[c2] = 2; }
            wallCol.Clear(); wallsSeen = BreakCells.Version; wallsClimbM = settings.climbWallM; wallsVer++; // the flow rebuilds when the walls or the climb height (slider) change
        }
        // the wall cell the flow leads it into next (it gnaws that), or null
        public IBreakCell WallAhead(int k, out Vector3 at)
        {
            at = Vector3.zero; if (!IsAlive(k) || !InWindow(Pos[k]) || high[k] != High.No) return null; if (settings.climbHigh && MapOf(k, main) != main && MapOf(k, Doing[k] == Mode.Chase && !FollowPlayer ? toPlayer : main).High) return null; /* SWARM-CLIMB-1: a climber with a way over gnaws nothing */ if (pileOf[k] != null && pileOf[k].M.IndexOf(k) >= PileN) return null; /* PILE-1: up on the pile: no gnaw */ var f = FlowOf(k); if (f == Vector2.zero) return null;
            var ahead = Pos[k] + new Vector3(f.x, 0f, f.y) * (fc * 0.9f); if (!InWindow(ahead)) return null; int c = Idx(ahead);
            if (wall[c] != 1) return null; var mouth = Pos[k] + Vector3.up * 0.5f;
            var w = wallCells[wallId[c]];
            if (w != null && w.Blocking) { at = w.Bounds.ClosestPoint(mouth); if ((at - Pos[k]).sqrMagnitude < 1.4f * 1.4f) return w; }
            w = wallCells[wallLow[c]]; // the top is out of its reach (3+ high): it gnaws the lowest piece
            if (w == null || !w.Blocking) return null;
            at = w.Bounds.ClosestPoint(mouth); return (at - Pos[k]).sqrMagnitude < 1.4f * 1.4f ? w : null;
        }

        // ---------------- the flow maps (built in slices) ----------------
        // Dijkstra on the grid with small integer costs (a bucket queue, 4 neighbours), then each cell points at its cheapest of 8
        // neighbours (smooth diagonals). One rebuild runs over several frames (flowBudgetMs each) into spare arrays, then swaps in, so
        // no frame pays for a whole one.
        internal sealed class Flow
        {
            readonly SwarmRig g; public int[] Cost; public Vector2[] Dir; int[] work; Vector2[] dwork;
            readonly List<int>[] buckets = new List<int>[64 * FinePoint]; int nb = 64; int cur, left, bi, row, phase; // phase 0 idle, 1 costs, 2 directions
            public Vector2Int Built = new Vector2Int(int.MinValue, 0), Doing; public int WallsVer = -1; public float T = -9f;
            public double BuildMs, SliceMaxMs; double acc; public bool Stale; public int StaleMaps; public bool High; public int Want, Floor, built0; int Price(int a, int b) => High ? g.StepHigh(a, b, built0) : g.StepCost(a, b); /* SWARM-CLIMB-1: a climbers' map; Floor: the roof whose floor counts */ // Stale: the ground changed while this map was being made
            public bool Busy => phase != 0; public bool Ready => Built.x != int.MinValue || everBuilt; bool everBuilt;
            public Flow(SwarmRig g)
            {
                this.g = g; int n = g.fnx * g.fnz; Cost = new int[n]; work = new int[n]; Dir = new Vector2[n]; dwork = new Vector2[n];
                for (int i = 0; i < n; i++) Cost[i] = int.MaxValue; for (int i = 0; i < buckets.Length; i++) buckets[i] = new List<int>(256);
            }
            public void Stop() { phase = 0; Built = new Vector2Int(int.MinValue, 0); T = -9f; }
            public void Begin(Vector2Int t)
            {
                nb = 64 * g.point; Doing = t; built0 = Want; Stale = false; WallsVer = g.wallsVer; for (int i = 0; i < work.Length; i++) work[i] = int.MaxValue; foreach (var b in buckets) b.Clear();
                int t0 = t.y * g.fnx + t.x; work[t0] = 0; buckets[0].Add(t0); cur = 0; left = 1; bi = 0; row = 0; phase = 1; acc = 0; SliceMaxMs = 0;
            }
            public void Step(double budgetMs)
            {
                var sw = Stopwatch.StartNew(); int fnx = g.fnx, fnz = g.fnz;
                while (phase == 1)
                {
                    if (left <= 0) { phase = 2; break; }
                    var bk = buckets[cur % nb]; bool outOfTime = false;
                    for (; bi < bk.Count; bi++)
                    {
                        if ((bi & 127) == 127 && sw.Elapsed.TotalMilliseconds > budgetMs) { outOfTime = true; break; }
                        int c = bk[bi]; left--; if (work[c] != cur) continue;
                        int cx = c % fnx, cz = c / fnx;
                        for (int d = 0; d < 4; d++)
                        {
                            int x = cx + (d == 0 ? 1 : d == 1 ? -1 : 0), z = cz + (d == 2 ? 1 : d == 3 ? -1 : 0);
                            if (x < 0 || z < 0 || x >= fnx || z >= fnz) continue;
                            int n = z * fnx + x, w = Price(n, c); if (w < 0) continue; w = Mathf.Clamp(w, 1, nb - g.point); int nc = cur + w;
                            if (nc < work[n]) { work[n] = nc; buckets[nc % nb].Add(n); left++; }
                        }
                    }
                    if (outOfTime) break;
                    bk.Clear(); bi = 0; cur++;
                    if (sw.Elapsed.TotalMilliseconds > budgetMs) break;
                }
                while (phase == 2 && row < fnz)
                {
                    int z = row++;
                    for (int x = 0; x < fnx; x++)
                    {
                        int c = z * fnx + x, best = work[c]; Vector2 dir = Vector2.zero;
                        for (int dz = -1; dz <= 1; dz++)
                            for (int dx = -1; dx <= 1; dx++)
                            {
                                if (dx == 0 && dz == 0) continue; int xx = x + dx, zz = z + dz; if (xx < 0 || zz < 0 || xx >= fnx || zz >= fnz) continue;
                                int v = work[zz * fnx + xx]; if (v >= best) continue; if (Price(c, zz * fnx + xx) < 0) continue;
                                if (dx != 0 && dz != 0 && (Price(c, z * fnx + xx) < 0 || Price(c, zz * fnx + x) < 0)) continue;
                                best = v; dir = new Vector2(dx, dz);
                            }
                        dwork[c] = dir.normalized;
                    }
                    if (sw.Elapsed.TotalMilliseconds > budgetMs) break;
                }
                if (phase == 2 && row >= fnz)
                {
                    var t = Cost; Cost = work; work = t; var d = Dir; Dir = dwork; dwork = d; Built = Doing; Floor = built0; everBuilt = true; phase = 0; if (Stale) { StaleMaps++; if (g.settings.steadyWay) Built = new Vector2Int(int.MinValue, 0); }
                }
                double ms = sw.Elapsed.TotalMilliseconds; acc += ms; SliceMaxMs = System.Math.Max(SliceMaxMs, ms); if (phase == 0) BuildMs = acc;
            }
        }
        Flow main, toPlayer;
        void Keep(Flow f, Vector3 to, float share = 1f)
        {
            var tc = GateOldMove ? CellOf(to) : f == toPlayer ? WayEnd(to) : OpenNear(CellOf(to));
            if (!f.Busy && (tc != f.Built || f.WallsVer != wallsVer || f.Want != f.Floor) && Time.time - f.T >= settings.flowEveryS) { f.T = Time.time; f.Begin(tc); }
            if (f.Busy) f.Step(settings.flowBudgetMs * share);
        }
        Vector2 FlowOf(int k) { var f = Doing[k] == Mode.Chase && !FollowPlayer ? toPlayer : main; return f.Ready ? f.Dir[Idx(Pos[k])] : Vector2.zero; }
        public Vector2 FlowAt(Vector3 p) => main != null && main.Ready ? main.Dir[Idx(p)] : Vector2.zero;
        public string FlowNote(int k) { var f = Doing[k] == Mode.Chase && !FollowPlayer ? toPlayer : main; if (!InWindow(Pos[k])) return "off window"; int i = Idx(Pos[k]); return $"{Doing[k]} {(f == main ? "main" : "toPlayer")} ready {f.Ready} cost {(f.Ready ? f.Cost[i] : -1)} wall {wall[i]} open {open[i]}"; } // gates
        public bool FlowReady => main != null && main.Ready; // a wave can be placed (Reachable answers)
        public bool Reachable(Vector3 p) => main != null && main.Ready && InWindow(p) && main.Cost[Idx(p)] != int.MaxValue; // the flow to the target reaches here
        public bool WallAt(Vector3 p) => wall != null && InWindow(p) && wall[Idx(p)] != 0;

        // ---------------- the spatial hash (keeping apart) ----------------
        int[] hashHead, hashNext;
        public bool InWindowPub(Vector3 p) => InWindow(p);
        // SWARM-5 (Lead 12-19, bodies piled on him): after the moves, any two shells closer than the hard floor are set apart (each half the
        // overlap, twice over), then the non-biters are put back outside his keep-out. Bodies never stand in each other or on him.
        const int RelaxPasses0 = 3; public static int RelaxPasses = RelaxPasses0; // gates may set it (SWARM_RELAX) to find what the passes hide
        public int Relaxed { get; private set; } public int RelaxRefused; // read-outs (gates): pair corrections made / refused (into a closed cell)
        public bool OpenPub(Vector3 a, Vector3 b) => Open(a, b);
        bool Open(Vector3 a, Vector3 b) { if (!InWindow(a) || !InWindow(b)) return true; int ia = Idx(a), ib = Idx(b); return ia == ib || (StepCost(ia, ib) >= 0 && wall[ib] == 0); } // never set into a closed cell
        // SWARM-3c (Lead 12-19: on the real fence a body stood inside a plank at a seam, 42 frames): the cell grid is 1 m, a plank 0.33 m, so
        // the cells alone cannot keep a 0.63 m shell out of it. After every move: a body not climbing is put out of any standing wall piece's
        // own collider by its half width (the nearest side). No body enters a wall piece except by the climb
        readonly Collider[] wallHits = new Collider[8]; readonly Dictionary<Collider, IBreakCell> wallCol = new Dictionary<Collider, IBreakCell>();
        public int WallPushes; // read-out (gates)
        IBreakCell WallOfCol(Collider col)
        {
            if (wallCol.TryGetValue(col, out var w)) return w;
            w = col.GetComponentInParent<IBreakCell>(); if (w is SwarmBreaker) w = null; wallCol[col] = w; return w;
        }
        void OutOfWalls()
        {
            if (BreakCells.All.Count == 0) return; float r = BodyM.x * 0.5f, up = BodyM.y * 0.5f;
            for (int k = 0; k < Count; k++)
            {
                if (alive[k] == 0 || Air(k) || Doing[k] == Mode.Drag) continue;
                var c = Pos[k] + Vector3.up * up; int n = Physics.OverlapSphereNonAlloc(c, r, wallHits, ~0, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < n; i++)
                {
                    var col = wallHits[i]; var w = WallOfCol(col); if (w == null || !w.Blocking) continue;
                    if (col is MeshCollider mc && !mc.convex) continue;
                    Vector3 push; var cp = col.ClosestPoint(c); var d = c - cp; d.y = 0f;
                    if (d.sqrMagnitude > 1e-6f) { float dl = d.magnitude; if (dl >= r) continue; push = d / dl * (r - dl); }
                    else if (col is BoxCollider bx)
                    {   // the centre inside the box: out by the nearer long side (or end), plus the half width
                        var t = bx.transform; var ls = t.lossyScale; var cw = t.TransformPoint(bx.center); var ax = t.right; ax.y = 0f; ax.Normalize(); var az = t.forward; az.y = 0f; az.Normalize();
                        float ex = Mathf.Abs(bx.size.x * ls.x) * 0.5f, ez = Mathf.Abs(bx.size.z * ls.z) * 0.5f; var o = c - cw; float px = Vector3.Dot(o, ax), pz = Vector3.Dot(o, az);
                        float penX = ex - Mathf.Abs(px) + r, penZ = ez - Mathf.Abs(pz) + r;
                        push = penX < penZ ? ax * (px >= 0f ? penX : -penX) : az * (pz >= 0f ? penZ : -penZ);
                    }
                    else continue;
                    var q = Pos[k] + push; q.y = Pos[k].y; Pos[k] = q; c += push; WallPushes++;
                }
            }
        }
        void Relax(Vector3 me, float hardM, int hn, GroundData g)
        {
            Relaxed = 0; float h2 = hardM * hardM;
            for (int it = 0; it < RelaxPasses; it++)
            {
                Hash();
                for (int k = 0; k < Count; k++)
                {
                    if (alive[k] == 0 || !InWindow(Pos[k]) || Doing[k] == Mode.Drag || Air(k)) continue;
                    var c = CellOf(Pos[k]);
                    for (int dz = -hn; dz <= hn; dz++)
                        for (int dx = -hn; dx <= hn; dx++)
                        {
                            int x = c.x + dx, z = c.y + dz; if (x < 0 || z < 0 || x >= fnx || z >= fnz) continue;
                            for (int o = hashHead[z * fnx + x]; o >= 0; o = hashNext[o])
                            {
                                if (o <= k || Doing[o] == Mode.Drag || Air(o)) continue; var d = Pos[k] - Pos[o]; d.y = 0f; float d2 = d.sqrMagnitude; if (d2 >= h2) continue;
                                float dd = Mathf.Sqrt(d2); var n = dd > 1e-4f ? d / dd : new Vector3(Mathf.Cos(k), 0f, Mathf.Sin(k));
                                // a biter squeezing past a ring hunter takes the whole step (the ring holds its place at the keep-out);
                                // on the last pass the hunter yields half: a biter caught between two hunters closer than its width was pushed
                                // into one by the other on every pass (P8 0.30-0.58 m, cause found 12-19), so the ring must give way
                                bool lastPass = it == RelaxPasses - 1, mixed = (Look[k] == 2) != (Look[o] == 2);
                                float wk = mixed && lastPass ? 0.5f : Look[k] == 2 && Look[o] != 2 ? 1f : Look[o] == 2 && Look[k] != 2 ? 0f : 0.5f;
                                // a hunter backing off (look 3) goes out through the ring: the ring gives way to it (P7 held at the keep-out, cause 12-19)
                                if (!mixed && (Look[k] == 3) != (Look[o] == 3)) wk = Look[k] == 3 ? 0f : 1f;
                                var corr = n * (hardM - dd); var pk = Pos[k] + corr * wk; var po = Pos[o] - corr * (1f - wk);
                                if (mixed && lastPass && Host.Player)
                                {   // the hunter's half goes straight out from him (away from the ring line), not along it into its ring neighbour
                                    var me0 = Host.Player.transform.position; float half = (hardM - dd) * 0.5f;
                                    if (Look[k] != 2) { var r = Pos[k] - me0; r.y = 0f; if (r.sqrMagnitude > 1e-4f) pk = Pos[k] + r.normalized * half; }
                                    else { var r = Pos[o] - me0; r.y = 0f; if (r.sqrMagnitude > 1e-4f) po = Pos[o] + r.normalized * half; }
                                }
                                if (Open(Pos[k], pk)) Pos[k] = pk; else RelaxRefused++; if (Open(Pos[o], po)) Pos[o] = po; else RelaxRefused++; Relaxed++;
                            }
                        }
                }
                if (KeepOutC > 0f && Host.Player)
                    for (int k = 0; k < Count; k++)
                    {
                        if (alive[k] == 0 || Look[k] == 2 || Air(k)) continue; var dm = Pos[k] - me; dm.y = 0f; float dl = dm.magnitude;
                        var o = dl > 1e-3f ? dm / dl : Quaternion.Euler(0f, yaw[k], 0f) * Vector3.back; float ko = KeepOf(o); if (dl >= ko) continue;
                        var pk = Pos[k]; pk.x = me.x + o.x * ko; pk.z = me.z + o.z * ko; if (Open(Pos[k], pk)) Pos[k] = pk;
                    }
            }
            for (int k = 0; k < Count; k++) if (alive[k] != 0 && !Air(k)) { var p = Pos[k]; if (BodyRule != null) p = BodyRule(p, p); p.y = FeetY(g, p.x, p.z); Pos[k] = p; }
        }
        void Hash()
        {
            for (int i = 0; i < hashHead.Length; i++) hashHead[i] = -1;
            for (int k = 0; k < Count; k++) { if (alive[k] == 0 || !InWindow(Pos[k])) continue; int h = Idx(Pos[k]); hashNext[k] = hashHead[h]; hashHead[h] = k; }
        }
        // the live ones within r of p (the hash: inside the window only)
        public int Near(Vector3 p, float r, List<int> into)
        {
            into.Clear(); if (hashHead == null || !InWindow(p)) return 0; var c = CellOf(p); int n = Mathf.CeilToInt(r / fc); float r2 = r * r;
            for (int z = Mathf.Max(0, c.y - n); z <= Mathf.Min(fnz - 1, c.y + n); z++)
                for (int x = Mathf.Max(0, c.x - n); x <= Mathf.Min(fnx - 1, c.x + n); x++)
                    for (int o = hashHead[z * fnx + x]; o >= 0; o = hashNext[o]) if (alive[o] != 0 && (Pos[o] - p).sqrMagnitude <= r2) into.Add(o);
            return into.Count;
        }

        // ---------------- update ----------------
        float hostLookT = -9f;
        void FindHost()
        {
            if (Time.time - hostLookT < 1f) return; hostLookT = Time.time;
            Host = FindAnyObjectByType<SwarmHost>();
            if (Host == null) foreach (var mb in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)) if (mb is IGroundHost h && h.Ready) { Host = h; break; }
        }
        public int Chasers { get; private set; }
        public bool Frozen; // gates: hold every one where it stands (the hit pool, the hash and the drawing still run)
        void Update()
        {
            if (Host == null) FindHost();
            if (Host == null || !Host.Ready || Host.Ground == null) return;
            RollerTick(); // ROLLER-1
            PartIs(0); if (hgt == null || main == null) GridSetup();
            PartIs(1); var sw = Stopwatch.StartNew(); float dt = Mathf.Min(Time.deltaTime, 0.05f); var S = settings; var g = Host.Ground;
            var me = Host.Player ? Host.Player.transform.position : Target;
            if (FollowPlayer && Host.Player) Target = me;
            if (S.walkSpeed && WalkMs <= 0f && Host.Player) ReadWalk();
            if (S.snowSlows) SnowShares(g);
            PointUnit();
            PartIs(2); if (S.groundRules && S.trailReread && Host.Player && Time.time >= trailT) { trailT = Time.time + S.trailRereadS; TrailReread(g, me); }
            PartIs(3); if (BreakCells.Version != wallsSeen || settings.climbWallM != wallsClimbM) Walls();
            PartIs(4); if (solidsSeen != SwarmSolids.Version) ReadAll(); // a scene handed over (or took back) solids: the map is read again
            PartIs(5); Keep(main, Target);
            Chasers = 0; for (int k = 0; k < Count; k++) if (alive[k] != 0 && Doing[k] == Mode.Chase) Chasers++;
            if (!FollowPlayer && Chasers > 0 && Host.Player) Keep(toPlayer, me);
            PartIs(6); HighMaps(me);
            PartIs(7); Hash(); stuck = 0; float hardM = ApartM * S.hardShare; int hn = Mathf.Max(1, Mathf.CeilToInt(ApartM / fc));
            float apartM = ApartM, apart2 = apartM * apartM, turn = S.turnDeg * dt;
            if (Mover != null && !Frozen) Mover(dt); // ROLLER-1: another body goes the way these maps show
            for (int k = 0; k < Count; k++)
            {
                if (alive[k] == 0 || Frozen || Mover != null) continue;
                if (ThrowStep(k)) continue;
                if (ClimbStep(k, dt)) continue;
                if (HighStep(k, dt)) continue;
                if (PileStep(k, dt)) continue;
                var p = Pos[k]; var m = Doing[k]; var tgt = m == Mode.Chase ? me : m == Mode.Go || m == Mode.Drag ? Goal[k] : HasRunTo[k] != 0 ? RunTo[k] : Target;
                bool back = m == Mode.Chase && Time.time < BackUntil[k]; // SWARM-5: hit and alive: it backs off a few metres, facing him, then comes again
                bool ring = m == Mode.Chase && Ring[k] > 0f && !back; // SWARM-5: a hunter with no bite ticket: its place on the ring, which turns (it circles)
                if (ring) { var mf = me - p; mf.y = 0f; if (mf.magnitude < Ring[k] + 4f) { RingDeg[k] += RingDir[k] * S.circleDegS * dt; } var rd = Quaternion.Euler(0f, RingDeg[k], 0f) * Vector3.forward; tgt = me + rd * Ring[k]; }
                if (back) { var aw = p - me; aw.y = 0f; aw = aw.sqrMagnitude > 1e-4f ? aw.normalized : Quaternion.Euler(0f, yaw[k], 0f) * Vector3.back; tgt = p + aw * 3f; }
                bool own = m == Mode.Run && HasRunTo[k] != 0;
                var to = tgt - p; to.y = 0f; float dist = to.magnitude;
                Vector2 f; Flow on = null; bool scramble = false; float stopAt = back ? 0.1f : ring ? 0.15f : own ? 0.3f : m == Mode.Run || m == Mode.Chase ? S.reachM : 0.2f;
                if (!InWindow(p)) f = new Vector2(to.x, to.z) / Mathf.Max(0.01f, dist); // off the flow window (a carried core far away): straight at the target
                // straight at it near the end, only on a clear line (SWARM-2 stuck fix: the target, him or the fire spot, a few metres the
                // other side of a sleeper's block: the straight line ran them into the block and they stood there)
                // SWARM-5: a hunter heads for its own place on the ring (its bearing) once the line there is clear: they come in from
                // all sides, not down one file; one backing off, and a raider near its own target (a wall, a guard place), the same
                else if (back || (ring && dist < 25f && Mathf.Abs(tgt.y - p.y) < 2f && LineOpen(p, tgt)) || (own && (Leaving[k] || OwnLine(k, p, tgt, to, dist)))) f = new Vector2(to.x, to.z) / Mathf.Max(0.01f, dist);
                else if (m == Mode.Go || m == Mode.Drag || (dist < 6f && Mathf.Abs(tgt.y - p.y) < 1f && (GateOldMove || LineOpen(p, tgt)))) f = new Vector2(to.x, to.z) / Mathf.Max(0.01f, dist);
                else if (m == Mode.Chase && !ring && !FollowPlayer && LastWay(p, tgt, dist, out var last)) { f = last; scramble = true; } // HULL-OPEN-1: the last metres to him
                else
                {
                    var fl = MapOf(k, m == Mode.Chase && !FollowPlayer ? toPlayer : main);
                    if (!fl.Ready) f = new Vector2(to.x, to.z) / Mathf.Max(0.01f, dist);
                    else
                    {
                        int c0 = fl.High ? StandCell(k, fl) : Idx(p); f = fl.Dir[c0]; on = fl;
                        if (fl.Cost[c0] == int.MaxValue) { if (!FineDir(p, fineOut, out f)) f = Escape(fl, p); scramble = true; if (f == Vector2.zero) stuck++; } // on a ledge or in a pocket: to the nearest reachable cell
                    }
                }
                if (aimCell[k] >= 0)
                {   // SWARM-3b: to the front of its free climb cell, then over
                    int ac = aimCell[k]; var front = CellMid(ac) - aimDir[k] * (fc * 0.9f); var tf = front - p; tf.y = 0f;
                    if (Time.time - aimT[k] > 4f || wall[ac] != 2 || climbBusy[ac] >= Time.time) aimCell[k] = -1;
                    else if (tf.magnitude < 0.35f) { if (StartClimb(k, p, aimDir[k], ac)) { Vel[k] = Vector3.zero; continue; } aimCell[k] = -1; }
                    else { f = new Vector2(tf.x, tf.z).normalized; dist = Mathf.Max(dist, 1f); scramble = false; }
                }
                if (!scramble && aimCell[k] < 0 && TryFace(k, p, f, on)) { Vel[k] = Vector3.zero; continue; } // SWARM-CLIMB-1
                if (scramble || aimCell[k] >= 0 || !S.steadyWay || (on != null && on.High)) on = null; // SWARM-FLIP-1: only one that walks by its map; null = today's rule
                var way = f; if (S.fanShare > 0f && !Leaving[k] && aimCell[k] < 0 && !ring && !back && (m == Mode.Run || m == Mode.Chase) && dist > S.fanFadeM.x && f != Vector2.zero && !scramble) f = Fan(k, p, f, new Vector2(to.x, to.z) / Mathf.Max(0.01f, dist), dist, S);
                float run = speed[k] * (m == Mode.Drag ? 0.45f : back ? 1f : 1f) * snowK[k];
                if (S.groundRules && S.slopeEveryFrame && f != Vector2.zero) { float rs = g.SurfaceHeight(p.x + f.x * fc, p.z + f.y * fc) - g.SurfaceHeight(p.x, p.z); if (rs > 0f) run *= SlopeSpeed(rs); } // ENEMY-GROUND-1 office G1: the uphill rule on the run speed every frame (one cell ahead on its way)
                if (ring) run = Mathf.Min(run, 0.6f + dist * 2.5f); // eases onto its place on the ring, then walks round with it (never stands)
                Vector3 want = new Vector3(f.x, 0f, f.y) * (dist > stopAt ? run : 0f);
                // keep apart: the 3x3 cells round it
                Vector3 push = Vector3.zero, hard = Vector3.zero;
                if (InWindow(p))
                {
                    var c = CellOf(p);
                    for (int dz = -hn; dz <= hn; dz++) // SWARM-5: the cells within the keep-apart (x1.5 bodies: 1.35 m, over one 1 m cell)
                        for (int dx = -hn; dx <= hn; dx++)
                        {
                            int x = c.x + dx, z = c.y + dz; if (x < 0 || z < 0 || x >= fnx || z >= fnz) continue;
                            for (int o = hashHead[z * fnx + x]; o >= 0; o = hashNext[o])
                            {
                                if (o == k) continue; var d = p - Pos[o]; d.y = 0f; float d2 = d.sqrMagnitude;
                                if (d2 < apart2 && d2 > 1e-6f) { float dd = Mathf.Sqrt(d2); push += d / dd * (apartM - dd); if (dd < hardM) hard += d / dd * (hardM - dd) * 0.5f; }
                            }
                        }
                }
                var v = Vector3.MoveTowards(Vel[k], want + push * S.apartPush, 18f * dt);
                var np = p + v * dt; hard = Vector3.ClampMagnitude(hard, 4f * dt * Mathf.Max(1f, run)); // SWARM-5: shells never sink into each other (a hard floor under the soft keep-apart)
                if (KeepOutC > 0f && Look[k] != 2 && Host.Player)
                {   // SWARM-5 (Lead 12-19): only a biter steps inside his keep-out ring; the rest stay out (their shell's edge KeepOut from him)
                    var dm = np - me; dm.y = 0f; float dl = dm.magnitude; var o = dl > 1e-3f ? dm / dl : Quaternion.Euler(0f, yaw[k], 0f) * Vector3.back; float ko = KeepOf(o);
                    if (dl < ko) { np.x = me.x + o.x * ko; np.z = me.z + o.z * ko; dl = ko; }
                    float inward = -Vector3.Dot(hard, o);
                    if (inward > 0f && dl + Vector3.Dot(hard, o) < ko)
                    {   // pushed in against the keep-out by one outside it (lined up from him): it steps aside round the ring instead
                        var tg = Vector3.Cross(Vector3.up, o); float sd = Vector3.Dot(hard, tg); if (Mathf.Abs(sd) < 1e-4f) sd = (k & 1) == 0 ? 1f : -1f;
                        hard = hard + o * inward + tg * Mathf.Sign(sd) * inward;
                    }
                }
                np += hard; var held = np - (p + v * dt); np = p + v * dt; // the keep-out and the hard floor: put on after the ground's say below
                if (!scramble && aimCell[k] < 0 && m != Mode.Drag && !own && v.sqrMagnitude > 0.01f && climbClaim != null)
                {   // SWARM-3b: look ahead along its way; a low wall cell there is claimed by the first one heading at it, the ones behind take another
                    var vd = v; vd.y = 0f; vd.Normalize(); var la = p + vd * settings.climbLookM;
                    if (InWindow(la) && InWindow(p))
                    {
                        int lc = Idx(la), here = Idx(p);
                        if (lc != here && wall[lc] == 2 && open[lc] != 0)
                        {
                            float now = Time.time;
                            if (climbBusy[lc] < now && (climbClaim[lc] < now || claimBy[lc] == k)) { climbClaim[lc] = now + 0.6f; claimBy[lc] = k; }
                            else AimFree(k, p, vd, lc, now);
                        }
                    }
                }
                if (!scramble && InWindow(p) && InWindow(np))
                {
                    int a = Idx(p), b = Idx(np);
                    if (S.pileOn && a != b && wall[b] == 1 && m != Mode.Drag && Press(k, p, a, b)) continue; // PILE-1: pressing a wall too high: it joins the pile there
                    if (S.pileOn && a == b && m != Mode.Drag && want.sqrMagnitude > 1e-4f)
                    {   // PILE-1 (FR12 stall, 12-20): the wall's collider stops it before its step reaches the wall's cell (1 m cells, their edges
                        // set by the site: up to a cell off the face); so it looks a shell's reach (0.6 m) ahead on its way for the wall it is up against
                        var wd = want; wd.y = 0f; wd.Normalize(); var ah = p + wd * 0.6f;
                        int b2 = InWindow(ah) ? Idx(ah) : a;
                        if (!(b2 != a && wall[b2] == 1) && dist > 0.1f)
                        {   // the flow runs it along the wall (round the box): it looks toward its target too (FR12 run 3, 12-20: 0 Press calls,
                            // or presses so broken the 0.25 s gap restarted the press each time)
                            var at = p + to / dist * 0.6f; b2 = InWindow(at) ? Idx(at) : a;
                        }
                        if (b2 != a && wall[b2] == 1 && Press(k, p, a, b2)) continue;
                    }
                    if (a != b && wall[b] == 2 && open[b] != 0 && m != Mode.Drag && !(own && dist < 1.5f))
                    {
                        if (climbBusy[b] < Time.time && (climbClaim[b] < Time.time || claimBy[b] == k) && StartClimb(k, p, v, b)) { Vel[k] = Vector3.zero; continue; }
                        if (aimCell[k] < 0) AimFree(k, p, v, b, Time.time); // busy: the nearest free one along the wall (this frame it slides)
                    }
                    if (a != b && (StepCost(a, b) < 0 || wall[b] != 0) && GateOldMove) { v = Vector3.zero; np = p; }
                    else if (a != b && (StepCost(a, b) < 0 || wall[b] != 0 || (on != null && Drifts(on, a, b))))
                    {   // a rock face up / a drop too high / a standing wall cell (gnawed till it falls): no way here. SWARM-2: slide along it
                        // (the part of the move along x or z that stays open) instead of standing still against it
                        var vx = new Vector3(v.x, 0f, 0f); var vz = new Vector3(0f, 0f, v.z); bool slid = false;
                        foreach (var vs in Mathf.Abs(v.x) >= Mathf.Abs(v.z) ? new[] { vx, vz } : new[] { vz, vx })
                        {
                            var q = p + vs * dt; if (!InWindow(q)) continue; int qb = Idx(q);
                            if (qb == a || (StepCost(a, qb) >= 0 && wall[qb] == 0 && !(on != null && Drifts(on, a, qb)))) { v = vs; np = q; slid = true; Slides++; break; }
                        }
                        if (!slid) { v = Vector3.zero; np = p; }
                    }
                    else if (a != b && !(S.groundRules && S.slopeEveryFrame)) { float rise = hgt[b] - hgt[a]; if (rise > 0f) { float slow = S.groundRules ? SlopeSpeed(rise) : Mathf.Clamp(1f - S.climbSlow * rise / fc, 0.4f, 1f); v *= slow; np = p + v * dt; } }
                }
                if (held != Vector3.zero)
                {   // on top of the step the ground allowed, unless it would put it into a closed cell
                    var q2 = np + held;
                    if (!InWindow(np) || !InWindow(q2)) np = q2;
                    else { int a2 = Idx(np), b2 = Idx(q2); if (a2 == b2 || (StepCost(a2, b2) >= 0 && wall[b2] == 0 && !(on != null && Drifts(on, a2, b2)))) np = q2; }
                }
                if (k == TraceK) TraceNote = $"at ({Pos[k].x:0.00}, {Pos[k].z:0.00}) way ({way.x:0.0}, {way.y:0.0}) fan ({f.x - way.x:0.00}, {f.y - way.y:0.00}) push ({push.x * S.apartPush:0.00}, {push.z * S.apartPush:0.00}) hard ({hard.x:0.000}, {hard.z:0.000}) moved ({np.x - Pos[k].x:0.000}, {np.z - Pos[k].z:0.000}) slides {Slides}";
                Vel[k] = v; p = np;
                if (!g.Contains(p.x, p.z)) { p.x = Mathf.Clamp(p.x, g.Origin.x + 0.5f, g.Origin.x + g.SizeX - 0.5f); p.z = Mathf.Clamp(p.z, g.Origin.y + 0.5f, g.Origin.y + g.SizeZ - 0.5f); }
                if (BodyRule != null) p = BodyRule(Pos[k], p);
                p.y = FeetY(g, p.x, p.z); Pos[k] = p;
                float hs = new Vector2(v.x, v.z).magnitude;
                if ((m == Mode.Drag || back) && hs > 0.2f) yaw[k] = Mathf.MoveTowardsAngle(yaw[k], Mathf.Atan2(-v.x, -v.z) * Mathf.Rad2Deg, turn); // backs away, the wood in its jaws
                else if (hs > 0.2f) yaw[k] = Mathf.MoveTowardsAngle(yaw[k], Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg, turn);
                else if (m == Mode.Chase && dist > 0.1f) yaw[k] = Mathf.MoveTowardsAngle(yaw[k], Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, turn);
                gait[k] += hs * dt * S.stepsPerM * Mathf.PI * 2f;
            }
            PartIs(8); if (!Frozen && Mover == null) { Relax(me, hardM, hn, g); OutOfWalls(); }
            PartIs(9); if (Mover == null) { boxesOff = false; Colliders(); } else BoxesOff();
            Dead(dt);
            Draw(); PartIs(-1);
            UpdateMs = (float)sw.Elapsed.TotalMilliseconds;
        }
        // SWARM-5: the bodies walk at his walk speed (his mover's walk x its walk multiplier), a spread per group; the speedMs slider stays
        void ReadWalk()
        {
            var pl = Host.Player; var mb = pl.GetComponent<GE.Survival.Move.MoveBody>(); float w = 0f;
            if (mb && mb.Spec != null) w = mb.Spec.walkSpeed * (mb.Settings && mb.Settings.climb != null ? mb.Settings.climb.walkSpeedMul : 1f);
            if (w <= 0f && pl.Settings != null) w = pl.Settings.walkSpeed;
            if (w <= 0f) return; WalkMs = w; settings.speedMs = new Vector2(w * settings.walkShare.x, w * settings.walkShare.y);
            Respeed();
            Debug.Log($"SWARM-5 bodies walk at his walk {w:0.00} m/s x {settings.walkShare.x:0.00}-{settings.walkShare.y:0.00} = {settings.speedMs.x:0.00}-{settings.speedMs.y:0.00} m/s");
        }
        public void Respeed() { for (int k = 0; k < Count; k++) if (alive[k] != 0) speed[k] = Random.Range(settings.speedMs.x, settings.speedMs.y); }
        // his own snow rule at their feet (a quarter of them a frame): the loose depth through his mover's ground rule, else the walker's knee/waist rule
        // ENEMY-GROUND-1: the player's own rules, read from his mover (nothing of his changes)
        // ENEMY-GROUND-1 contract 1: the one shared ground call (SwarmGround), asked with what these machines are to the ground (data, from the settings)
        readonly SwarmGround ground = new SwarmGround(); public SwarmGround GroundCall { get { ground.Host = Host; return ground; } }
        public GroundFeet Feet => new GroundFeet { SnowShare = settings.snowSlowShare, SlopeShare = settings.slopeSlowShare, WaterCloseM = settings.groundRules && settings.waterCloses ? BellyM : 0f, Stretch = settings.slopeStretch, PlainClimbSlow = settings.climbSlow };
        float SlopeSpeed(float rise) => GroundCall.Uphill(rise, fc, Feet);
        // ENEMY-GROUND-1 office G3: the deep-snow cost of the cells near him read again (his trail packs the snow after the map was read); the flow is made again only if a cost changed
        void TrailReread(GroundData g, Vector3 me)
        {
            var gc = GroundCall; var feet = Feet; if (snowC == null || snowC.Length != open.Length) return; int r = Mathf.CeilToInt(settings.trailRereadM / fc), cx = Mathf.FloorToInt((me.x - fo.x) / fc), cz = Mathf.FloorToInt((me.z - fo.y) / fc), changed = 0;
            for (int z = Mathf.Max(0, cz - r); z <= Mathf.Min(fnz - 1, cz + r); z++)
                for (int x = Mathf.Max(0, cx - r); x <= Mathf.Min(fnx - 1, cx + r); x++)
                {
                    int c = z * fnx + x; if (open[c] == 0) continue; float sh = SnowLeaves(gc, fo.x + (x + 0.5f) * fc, fo.y + (z + 0.5f) * fc, feet);
                    byte nb = SnowPrice(sh); if (nb == snowC[c]) continue;
                    SnowCostCells += (nb != 0 ? 1 : 0) - (snowC[c] != 0 ? 1 : 0); snowC[c] = nb; changed++;
                }
            TrailCellsChanged += changed; if (changed > 0 && main != null) { main.Built = toPlayer.Built = new Vector2Int(int.MinValue, 0); main.Stale = toPlayer.Stale = true; if (mainHigh != null) { mainHigh.Built = toPlayerHigh.Built = main.Built; mainHigh.Stale = toPlayerHigh.Stale = true; } }
        }
        int snowNext;
        void SnowShares(GroundData g)
        {
            var gc = GroundCall; var mb = gc.Mover; int n = Count; if (n == 0) return;
            int each = Mathf.Max(1, n / 4 + 1);
            for (int i = 0; i < each; i++)
            {
                int k = snowNext = (snowNext + 1) % n; if (alive[k] == 0) continue; var p = Pos[k];
                float depth = gc.LooseDepth(p.x, p.z); snowK[k] = gc.SnowRuleAt(depth);
                if (settings.groundRules) { snowK[k] = Mathf.Lerp(1f, snowK[k], Mathf.Clamp01(settings.snowSlowShare)); float sink = mb && mb.Settings && mb.Spec != null ? GE.Survival.Move.MoveRules.SinkShare(mb.Settings.bearing, mb.Spec) : 1f; sinkM[k] = Mathf.Min(Mathf.Max(0f, depth) * sink * settings.sinkShare, BellyM); } else sinkM[k] = 0f;
            }
        }
        public float SnowShareOf(int k) => snowK[k]; public float SinkOf(int k) => sinkM[k]; // ENEMY-GROUND-1 read-out
        // SWARM-2 stuck fix (the real cause, gate 12-20): he stands against a sleeper's block (or a rock face) and his own cell reads
        // closed (its centre inside the block's margin); a flow seeded in a closed cell spreads nowhere, so every chaser out of
        // straight-line reach stood still. Seed it from the nearest open cell instead.
        Vector2Int OpenNear(Vector2Int c)
        {
            if (open[c.y * fnx + c.x] != 0) return c; Vector2Int best = c; float bd = float.MaxValue;
            for (int r = 1; r <= 4 && bd == float.MaxValue; r++)
                for (int z = c.y - r; z <= c.y + r; z++)
                    for (int x = c.x - r; x <= c.x + r; x++)
                    {
                        if (x < 0 || z < 0 || x >= fnx || z >= fnz || (Mathf.Abs(x - c.x) != r && Mathf.Abs(z - c.y) != r) || open[z * fnx + x] == 0) continue;
                        float d = (x - c.x) * (x - c.x) + (z - c.y) * (z - c.y); if (d < bd) { bd = d; best = new Vector2Int(x, z); }
                    }
            return best;
        }
        /// <summary>HULL-OPEN-1 (crash.hull_open; both null = off): is there steel between two places; can a machine's body not stand at a place (steel, rock, a closed bank). Handed over, the way to a player whose
        /// cell no machine can walk to ends at the cell (they can walk to it from the map's edge) from which a whole body can walk on to him in steps of 25 cm; there they follow that fine way in, and by it out again.
        /// The fine way is made a little each frame (FineMs), only while a hunter is within FineNearM of him; till a new one is whole they use the last one. Hunters further off head for the nearest cell they can walk to.
        /// No such way within 5 m: as without it. One such map for the one player the swarm hunts, as toPlayer is</summary>
        public System.Func<Vector3, Vector3, bool> WayShut; public System.Func<Vector3, bool> PlaceShut; bool hisShut;
        const float FineM = 0.25f, FineNearM = 20f; const double FineMs = 0.4; const int FineCells = 20; readonly Dictionary<Vector2Int, float> fineY = new Dictionary<Vector2Int, float>(); // the height a body stands at there, NaN = it cannot; kept until the map is read again
        Dictionary<Vector2Int, int> fineCost = new Dictionary<Vector2Int, int>(), newCost = new Dictionary<Vector2Int, int>(); Dictionary<Vector2Int, Vector2Int> fineIn = new Dictionary<Vector2Int, Vector2Int>(), fineOut = new Dictionary<Vector2Int, Vector2Int>(), newIn = new Dictionary<Vector2Int, Vector2Int>(), newOut = new Dictionary<Vector2Int, Vector2Int>();
        readonly SortedSet<(int c, int x, int y)> fineNext = new SortedSet<(int c, int x, int y)>(); readonly Queue<Vector2Int> fineQ = new Queue<Vector2Int>();
        static readonly Vector2Int[] Eight = { new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1), new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1) };
        Vector2Int fineEnd, newEnd, newEndN; Vector3 fineHim, newHim, noneHim; float fineLong, fineBegan = -9f; int fineWalls = -1, yWalls = -1, newWalls, newStep, newSeed, newStop; bool noneThere; // newStep: 0 none in the making, 1 the places round him, 2 outward to the first cell they can walk to, 3 the way out
        /// <summary>gates: body tests asked, ms on the fine map in all, the most in one frame, how many frames, how many were made and the longest one from its start till whole (s); the flood that says which cells have a way in, its longest ms; machine-frames on the fine way in; does he stand where no machine can walk to by the map</summary>
        public int FitAsked { get; private set; } public double FitMs { get; private set; } public double FitMost { get; private set; } public int FineFrames { get; private set; } public int FineMade { get; private set; } public float FineTook { get; private set; } public double ReachMost { get; private set; } public int ReachMade { get; private set; } public int LastWays { get; private set; } public bool HisShut => hisShut; public bool FineWay => fineCost.Count > 0;
        static Vector2Int FineAt(Vector3 p) => new Vector2Int(Mathf.RoundToInt(p.x / FineM), Mathf.RoundToInt(p.z / FineM));
        static double MsSince(long t0) => (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
        Vector2Int WayEnd(Vector3 to)
        {
            var c = CellOf(to); hisShut = false; if (WayShut == null || PlaceShut == null) { if (fineCost.Count > 0 || newStep > 0) FineClear(); return OpenNear(c); }
            if (reachOld) FindReach();
            if (reach[c.y * fnx + c.x]) { newStep = 0; return c; } hisShut = true;
            if (HunterNear(to)) FineTick(to, FineMs);
            if (FineFor(to)) return fineEnd; if (noneThere && (to - noneHim).sqrMagnitude < 1f) return OpenNear(c); return ReachNear(c);
        }
        bool FineFor(Vector3 him) => fineCost.Count > 0 && (him - fineHim).sqrMagnitude < 9f; // the last whole one leads to where he stands, or stood a moment ago
        bool HunterNear(Vector3 him) { for (int k = 0; k < Count; k++) if (alive[k] != 0 && Doing[k] == Mode.Chase && (Pos[k] - him).sqrMagnitude < FineNearM * FineNearM) return true; return false; }
        // while no fine way is known: the nearest cell within 5 that has a way in from the map's edge
        Vector2Int ReachNear(Vector2Int c)
        {
            var best = OpenNear(c); int bd = int.MaxValue;
            for (int z = Mathf.Max(0, c.y - 5); z <= Mathf.Min(fnz - 1, c.y + 5); z++) for (int x = Mathf.Max(0, c.x - 5); x <= Mathf.Min(fnx - 1, c.x + 5); x++) { int d = (x - c.x) * (x - c.x) + (z - c.y) * (z - c.y); if (d < bd && reach[z * fnx + x]) { bd = d; best = new Vector2Int(x, z); } }
            return best;
        }
        void FineClear() { fineCost.Clear(); fineIn.Clear(); fineOut.Clear(); newStep = 0; noneThere = false; fineBegan = -9f; fineWalls = -1; }
        void FineTick(Vector3 him, double budget)
        {
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            if (newStep > 0 && newWalls != wallsVer) newStep = 0;
            if (newStep == 0)
            {   // made again when he has moved 40 cm, once a second at most, or when a built wall changed
                bool known = noneThere || fineCost.Count > 0; var at = noneThere ? noneHim : fineHim;
                if (known && fineWalls == wallsVer && ((him - at).sqrMagnitude < 0.16f || Time.time - fineBegan < 1f)) return;
                if (yWalls != wallsVer) { yWalls = wallsVer; fineY.Clear(); } newStep = 1; newSeed = 0; newHim = him; newWalls = wallsVer; newStop = int.MaxValue; fineBegan = Time.time; newCost.Clear(); newIn.Clear(); newOut.Clear(); fineNext.Clear(); fineQ.Clear();
            }
            while (newStep > 0 && MsSince(t0) < budget) FineMore();
            double ms = MsSince(t0); FitMs += ms; FitMost = System.Math.Max(FitMost, ms); FineFrames++;
        }
        // one small piece of the making: one place round him, or one place's eight steps
        void FineMore()
        {
            var h = FineAt(newHim);
            if (newStep == 1)
            {   // where one can stand and bite him: within 75 cm, no steel between
                int x = newSeed / 7 - 3, z = newSeed % 7 - 3; if (++newSeed >= 49) newStep = 2;
                var n = new Vector2Int(h.x + x, h.y + z); if (x * x + z * z > 9 || !FineStand(n, out float y) || Mathf.Abs(y - newHim.y) > 1f || WayShut(new Vector3(n.x * FineM, y, n.y * FineM), newHim)) return;
                int c = Mathf.RoundToInt(10f * Mathf.Sqrt(x * x + z * z)); newCost[n] = c; fineNext.Add((c, n.x, n.y)); return;
            }
            if (newStep == 2)
            {   // outward, nearest first, till the first cell they can walk to (its middle), and 1 m on
                if (fineNext.Count > 0 && fineNext.Min.c <= newStop)
                {
                    var top = fineNext.Min; fineNext.Remove(top); var a = new Vector2Int(top.x, top.y); var p = new Vector3(a.x * FineM, 0f, a.y * FineM);
                    if (newStop == int.MaxValue) { int i = Idx(p); var m = CellMid(i); if (reach[i] && Mathf.Abs(m.x - p.x) < 0.2f && Mathf.Abs(m.z - p.z) < 0.2f) { newEnd = CellOf(p); newEndN = a; newStop = top.c + 40; } }
                    for (int k = 0; k < 8; k++)
                    {
                        if (!FineStep(a, Eight[k], out var b) || Mathf.Abs(b.x - h.x) > FineCells || Mathf.Abs(b.y - h.y) > FineCells) continue; int c = top.c + (k < 4 ? 10 : 14);
                        if (newCost.TryGetValue(b, out int was) && was <= c) continue; if (newCost.ContainsKey(b)) fineNext.Remove((was, b.x, b.y)); newCost[b] = c; newIn[b] = a; fineNext.Add((c, b.x, b.y));
                    }
                    return;
                }
                if (newStop == int.MaxValue) { noneThere = true; noneHim = newHim; fineCost.Clear(); fineIn.Clear(); fineOut.Clear(); FineWhole(); return; } // no body can come to him
                fineQ.Enqueue(newEndN); newOut[newEndN] = newEndN; newStep = 3; return;
            }
            if (fineQ.Count > 0) { var a = fineQ.Dequeue(); for (int k = 0; k < 8; k++) if (FineStep(a, Eight[k], out var b) && newCost.ContainsKey(b) && !newOut.ContainsKey(b)) { newOut[b] = a; fineQ.Enqueue(b); } return; }
            (fineCost, newCost) = (newCost, fineCost); (fineIn, newIn) = (newIn, fineIn); (fineOut, newOut) = (newOut, fineOut); fineHim = newHim; fineEnd = newEnd; fineLong = newStop / 40f - 1f; noneThere = false; FineWhole();
        }
        void FineWhole() { newStep = 0; fineWalls = newWalls; FineMade++; FineTook = Mathf.Max(FineTook, Time.time - fineBegan); }
        // a built wall that stands, by its own shape (the cells above count one that hangs over lower ground as nothing)
        bool WallIn(Vector3 q)
        {
            if (BreakCells.All.Count == 0) return false; float r = Mathf.Max(0.25f, BodyM.x * 0.5f); int n = Physics.OverlapCapsuleNonAlloc(q + Vector3.up * (r + 0.1f), q + Vector3.up * Mathf.Max(r + 0.11f, BodyM.y - r), r, wallHits, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) { var w = WallOfCol(wallHits[i]); if (w != null && w.Blocking) return true; } return false;
        }
        bool FineStand(Vector2Int n, out float y)
        {
            var q = new Vector3(n.x * FineM, 0f, n.y * FineM); y = 0f; if (!InWindow(q) || wall[Idx(q)] != 0) return false; // a cell with a built wall that stands: never kept, walls come and go
            if (!fineY.TryGetValue(n, out y))
            {
                FitAsked++; q.y = Host.Ground.SurfaceHeight(q.x, q.z); if (FloorOver != null) q.y = Mathf.Max(q.y, FloorOver(q.x, q.z)); var gc = GroundCall;
                fineY[n] = y = PlaceShut(q) || WallIn(q) || gc.WaterCloses(q.x, q.z, Feet) || (SwarmSolids.Count > 0 && SwarmSolids.At(q.x, q.z, Host.Ground)) ? float.NaN : q.y;
            }
            return !float.IsNaN(y);
        }
        bool FineStep(Vector2Int a, Vector2Int d, out Vector2Int b)
        {
            b = a + d; if (!FineStand(a, out float ya) || !FineStand(b, out float yb) || Mathf.Abs(yb - ya) > 0.35f) return false;
            return d.x == 0 || d.y == 0 || (FineStand(new Vector2Int(a.x + d.x, a.y), out _) && FineStand(new Vector2Int(a.x, a.y + d.y), out _)); // never across a corner
        }
        // the nearest place of the fine way it stands on (within one step), then two steps on; false = it stands on none
        bool FineDir(Vector3 p, Dictionary<Vector2Int, Vector2Int> way, out Vector2 f)
        {
            f = Vector2.zero; if (fineCost.Count == 0) return false; var n = FineAt(p); var at = n; float bd = float.MaxValue;
            for (int x = -1; x <= 1; x++) for (int z = -1; z <= 1; z++) { var q = new Vector2Int(n.x + x, n.y + z); if (!fineCost.ContainsKey(q)) continue; float d = (new Vector2(q.x * FineM, q.y * FineM) - new Vector2(p.x, p.z)).sqrMagnitude; if (d < bd) { bd = d; at = q; } }
            if (bd == float.MaxValue) return false; var to = at; for (int i = 0; i < 2; i++) if (way.TryGetValue(to, out var next)) to = next;
            if (wall[Idx(new Vector3(to.x * FineM, 0f, to.y * FineM))] != 0) return false; // a wall was built on it since
            f = new Vector2(to.x * FineM - p.x, to.y * FineM - p.z); f = f.sqrMagnitude > 1e-4f ? f.normalized : Vector2.zero; return true;
        }
        // the last metres to him over cells the map calls closed (its body stays out of the steel by BodyRule too)
        bool LastWay(Vector3 p, Vector3 him, float dist, out Vector2 f)
        {
            f = Vector2.zero; if (!hisShut || !FineFor(him) || dist > FineCells * FineM * 1.5f || !FineDir(p, fineIn, out f)) return false;
            if (!fineIn.ContainsKey(FineAt(p)) && dist < 1f) f = new Vector2(him.x - p.x, him.z - p.z) / Mathf.Max(0.01f, dist); LastWays++; return true;
        }
        public bool CutOff(Vector3 p) { if (!InWindow(p)) return false; if (reach == null || reachOld) FindReach(); return !reach[Idx(p)]; }
        bool[] reach; bool reachOld = true; readonly Queue<int> reachQ = new Queue<int>();
        void FindReach()
        {
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); if (reachOld) { fineY.Clear(); FineClear(); } reachOld = false; if (reach == null || reach.Length != open.Length) reach = new bool[open.Length]; else System.Array.Clear(reach, 0, reach.Length); reachQ.Clear();
            for (int c = 0; c < open.Length; c++) { int x = c % fnx, z = c / fnx; if (open[c] != 0 && (x == 0 || z == 0 || x == fnx - 1 || z == fnz - 1)) { reach[c] = true; reachQ.Enqueue(c); } }
            while (reachQ.Count > 0)
            {
                int c = reachQ.Dequeue(), cx = c % fnx, cz = c / fnx;
                for (int d = 0; d < 4; d++) { int x = cx + (d == 0 ? 1 : d == 1 ? -1 : 0), z = cz + (d == 2 ? 1 : d == 3 ? -1 : 0); if (x < 0 || z < 0 || x >= fnx || z >= fnz) continue; int n = z * fnx + x; if (reach[n] || StepCost(c, n) < 0) continue; reach[n] = true; reachQ.Enqueue(n); }
            }
            ReachMost = System.Math.Max(ReachMost, MsSince(t0)); ReachMade++;
        }
        /// <summary>gates: where the way to a place ends, its fine way made whole at once; then forgotten, so that play makes its own</summary>
        public Vector3 WayEndNow(Vector3 p) { var e = EndWhole(p, out _); return CellMid(e.y * fnx + e.x); }
        Vector2Int EndWhole(Vector3 p, out string note)
        {
            note = ""; if (WayShut == null) return WayEnd(p); if (reachOld) FindReach(); var c = CellOf(p); bool shut = !reach[c.y * fnx + c.x]; if (!shut) return c;
            int asked = FitAsked, made = FineMade; float took = FineTook; fineY.Clear(); FineClear(); newStep = 1; newSeed = 0; newHim = p; newWalls = wallsVer; newStop = int.MaxValue; fineBegan = Time.time; newCost.Clear(); newIn.Clear(); newOut.Clear(); fineNext.Clear(); fineQ.Clear(); while (newStep > 0) FineMore();
            var e = fineCost.Count > 0 ? fineEnd : OpenNear(c); note = fineCost.Count > 0 ? $"a fine way of {fineLong:0.0} m from there to him" : "NO fine way to him within 5 m"; note += $", {FitAsked - asked} body tests; the places 25 cm apart, 5 m round him (# no body stands there, . one does, * on the way in, blank not asked, H him):\n";
            var on = new HashSet<Vector2Int>(); if (fineCost.Count > 0) { var n = FineAt(CellMid(e.y * fnx + e.x)); for (int i = 0; i < 400; i++) { on.Add(n); if (!fineIn.TryGetValue(n, out n)) break; } }
            var h = FineAt(p); for (int z = 20; z >= -20; z--) { for (int x = -20; x <= 20; x++) { var q = new Vector2Int(h.x + x, h.y + z); note += x == 0 && z == 0 ? "H" : on.Contains(q) ? "*" : !fineY.TryGetValue(q, out float y) ? " " : float.IsNaN(y) ? "#" : "."; } note += "\n"; }
            fineY.Clear(); FineClear(); FitAsked = asked; FineMade = made; FineTook = took; return e;
        }
        /// <summary>gates: the map round a place, north up: # closed, . open with a way in from the edge, o open but walled in, H the place itself (h where its cell is closed); and which cell the way to it ends at</summary>
        public string MapRound(Vector3 p, int half)
        {
            FindReach(); var c = CellOf(p); string s = "";
            for (int z = c.y + half; z >= c.y - half; z--) { for (int x = c.x - half; x <= c.x + half; x++) { if (x < 0 || z < 0 || x >= fnx || z >= fnz) { s += " "; continue; } int i = z * fnx + x; s += x == c.x && z == c.y ? (open[i] != 0 ? "H" : "h") : open[i] == 0 ? "#" : reach[i] ? "." : "o"; } s += "\n"; }
            var e = EndWhole(p, out string note); int ei = e.y * fnx + e.x; return s + $"the way to him ends {e.x - c.x} east, {e.y - c.y} north of his cell: {(open[ei] == 0 ? "CLOSED" : reach[ei] ? "a way in" : "WALLED IN")}; {(note == "" ? "no fine way needed" : note)}";
        }
        public static bool GateOldMove; // gates: the movement before SWARM-2 (to show the stuck cause)
        public int Slides; // read-out (gates): moves turned into a slide along a closed cell
        // ---------------- PILE-1 (director 12-20, Lead approved): the swarm climbs over each other ----------------
        // One pressing a wall cell too high to climb (wall 1) for pilePressS joins the pile of that face (a new one if none within
        // pileFaceM): place s is layer s / N, across s % N. A place is a ramp leaning on the wall: the top layer against it, each lower
        // one further back and wider. Rising into a place takes pileRiseS (legs running, the scrabble louder with the layer). The top
        // one, risen, goes over (the climb, climbWallS) when its feet + climbWallM reach the wall top, never onto a capped top.
        // A kill or a throw takes it off its place and drops every one in the layers above it (pileDropS); they press again to rejoin.
        sealed class Pile { public int Cell; public Vector3 In, Side, Face; public readonly List<int> M = new List<int>(); }
        readonly List<Pile> piles = new List<Pile>(); readonly Pile[] pileOf = new Pile[Max];
        readonly float[] pressFrom = new float[Max], pressSeen = new float[Max], pileT = new float[Max], pileDur = new float[Max], pileDropTo = new float[Max];
        readonly Vector3[] pileFrom = new Vector3[Max]; readonly byte[] pileRise = new byte[Max];
        byte[] capped; // FALL-1b capped tops (ICapped), set in Walls()
        bool Capped(int c) => capped != null && c >= 0 && c < capped.Length && capped[c] != 0;
        public int PileJoins, PileClimbs, PileCollapses, PileDropped, PileLayerMost; public float FirstPressT = -1f, RiseSMin = 99f; // read-outs (gates)
        public int Piles => piles.Count; public static bool PileWhy; float pileWhyT;
        public static readonly System.Collections.Generic.Dictionary<int, int> PressN = new System.Collections.Generic.Dictionary<int, int>(); // PileWhy only (gates): Press calls and its last say, per body
        public static readonly System.Collections.Generic.Dictionary<int, string> PressSaid = new System.Collections.Generic.Dictionary<int, string>();
        public string PileOfSay(int k) => pileOf != null && k < pileOf.Length && pileOf[k] != null ? $"in pile {pileOf[k].Cell}" : "-";
        public string PileList { get { var sb = new System.Text.StringBuilder(); foreach (var q in piles) sb.Append(q.M.Count).Append(q.M.Count > 0 ? "@" + q.Cell : "").Append(' '); return sb.ToString(); } } // read-out (gates): each pile's size and cell
        public bool InPile(int k) => k >= 0 && k < Max && pileOf[k] != null;
        // the biggest pile: its size, its top layer, the body at a place (-1 if none)
        public int PileSize => Biggest()?.M.Count ?? 0;
        public int PileTop => Biggest() is Pile b && b.M.Count > 0 ? (b.M.Count - 1) / PileN : -1;
        public Vector3 PileFaceOf(out Vector3 inDir) { var b = Biggest(); inDir = b != null ? b.In : Vector3.forward; return b != null ? b.Face : Vector3.zero; } // the biggest pile: its wall face, the way in
        public int PileAt(int s) { var b = Biggest(); return b != null && s >= 0 && s < b.M.Count ? b.M[s] : -1; }
        Pile Biggest() { Pile b = null; foreach (var q in piles) if (b == null || q.M.Count > b.M.Count) b = q; return b; }
        int PileN => Mathf.Max(1, settings.pileLayerN);
        int PileCap => (Mathf.FloorToInt(settings.pileMaxM / Mathf.Max(0.1f, settings.pileLayerM) + 1e-3f) + 1) * PileN;
        void PileReset(int k) { pileOf[k] = null; pressFrom[k] = -1f; pressSeen[k] = -9f; pileDropTo[k] = 0f; pileRise[k] = 0; }
        bool Press(int k, Vector3 p, int a, int b)
        {
            float now = Time.time; if (PileWhy) { PressN.TryGetValue(k, out int pn); PressN[k] = pn + 1; }
            if (Downed(k)) { if (PileWhy) PressSaid[k] = "downed"; return false; }
            if (now - pressSeen[k] > 0.25f) pressFrom[k] = now; pressSeen[k] = now; if (FirstPressT < 0f) FirstPressT = now;
            if (now - pressFrom[k] < settings.pilePressS) { if (PileWhy) PressSaid[k] = $"pressing {now - pressFrom[k]:0.00} of {settings.pilePressS:0.00} s"; return false; }
            // the face it presses: from the open side cell of b (4 round it) nearest to it, into b (not its step: at a corner that runs along the wall)
            int bx = b % fnx, bz = b / fnx, best = -1; float bd = float.MaxValue;
            for (int n = 0; n < 4; n++) { int nx = bx + (n == 0 ? 1 : n == 1 ? -1 : 0), nz = bz + (n == 2 ? 1 : n == 3 ? -1 : 0); if (nx < 0 || nz < 0 || nx >= fnx || nz >= fnz) continue; int nc = nz * fnx + nx; if (wall[nc] != 0 || open[nc] == 0 || !Crosses(bx, bz, bx - nx, bz - nz)) continue; var dd = CellMid(nc) - p; dd.y = 0f; if (dd.sqrMagnitude < bd) { bd = dd.sqrMagnitude; best = nc; } }
            if (best < 0) { if (PileWhy) PressSaid[k] = $"no open face by cell {b}"; return false; } var ab = new Vector3(bx - best % fnx, 0f, bz - best / fnx); ab.Normalize();
            Pile P = null; var bm = CellMid(b);
            foreach (var q in piles) { var d = CellMid(q.Cell) - bm; d.y = 0f; if (q.M.Count < PileCap && d.magnitude <= settings.pileFaceM && Vector3.Dot(q.In, ab) > 0.5f && (P == null || q.M.Count > P.M.Count)) P = q; }
            if (P == null)
            {
                var w = wallId[b] >= 0 && wallId[b] < wallCells.Length ? wallCells[wallId[b]] : null; var face = w != null ? w.Bounds.ClosestPoint(p) : bm - ab * (fc * 0.5f);
                var fd = face - bm; fd.y = 0f; face = bm + ab * Mathf.Min(0f, Vector3.Dot(fd, ab)); face.y = p.y; // on the pressed cell's middle line, at the wall's near face
                P = new Pile { Cell = b, In = ab, Side = Vector3.Cross(Vector3.up, ab), Face = face }; piles.Add(P);
            }
            if (PileWhy) PressSaid[k] = $"joined the pile at {P.Cell} (in {P.In.x:0.0}, {P.In.z:0.0})"; P.M.Add(k); pileOf[k] = P; pileFrom[k] = p; pileT[k] = now; int L = (P.M.Count - 1) / PileN;
            var go = PileSlot(P, P.M.Count - 1) - p; go.y = 0f; pileDur[k] = Mathf.Max(L > 0 ? Mathf.Max(0.05f, settings.pileRiseS) : 0.3f, go.magnitude / 2.5f); /* sideways to its place along the wall at 2.5 m/s */ pileRise[k] = (byte)(L > 0 ? 1 : 0); PileJoins++; PileLayerMost = Mathf.Max(PileLayerMost, L);
            if (L > 0) Sfx.Play("swarm_scrabble_wood", p, Mathf.Min(1f, 0.45f + 0.18f * L), Random.Range(0.9f, 1.1f));
            Settle(P, k); Vel[k] = Vector3.zero; return true;
        }
        // from wall cell (x, z) on along (dx, dz): open ground within 3 cells (a face to go over, not a wall's end, where it runs on)
        bool Crosses(int x, int z, int dx, int dz)
        {
            for (int i = 1; i <= 3; i++) { int cx = x + dx * i, cz = z + dz * i; if (cx < 0 || cz < 0 || cx >= fnx || cz >= fnz) return false; int c = cz * fnx + cx; if (open[c] == 0) return false; if (wall[c] == 0) return true; }
            return false;
        }
        Vector3 PileSlot(Pile P, int s)
        {
            int N = PileN, L = s / N, i = s % N, top = (P.M.Count - 1) / N;
            float back = BodyM.x * 0.5f + 0.1f + (top - L) * 0.45f, across = (i - (N - 1) * 0.5f) * 0.6f * (1f + 0.3f * (top - L));
            var q = P.Face - P.In * back + P.Side * across; q.y = Host.Ground.SurfaceHeight(q.x, q.z) + L * settings.pileLayerM; return q;
        }
        // the ones already in place ease to their new places (the ramp shifts back as it grows or shrinks); one still rising keeps its rise
        void Settle(Pile P, int except)
        {
            float now = Time.time;
            foreach (int o in P.M) if (o != except && now - pileT[o] >= pileDur[o]) { pileFrom[o] = Pos[o]; pileT[o] = now; pileDur[o] = Mathf.Max(0.05f, settings.pileDropS); pileRise[o] = 0; }
        }
        void PileFall(int o) { pileOf[o] = null; climbPitch[o] = 0f; pileFrom[o] = Pos[o]; pileDropTo[o] = Time.time + Mathf.Max(0.05f, settings.pileDropS); pressFrom[o] = -1f; pressSeen[o] = -9f; }
        void PileLeave(int k, bool collapse)
        {
            var P = pileOf[k]; if (P == null) return; int s = P.M.IndexOf(k); P.M.RemoveAt(s); pileOf[k] = null; climbPitch[k] = 0f;
            if (collapse)
            {
                int L = s / PileN, dropped = 0;
                for (int j = P.M.Count - 1; j >= s; j--) if ((j + 1) / PileN > L) { int o = P.M[j]; P.M.RemoveAt(j); PileFall(o); dropped++; }
                if (dropped > 0) { PileCollapses++; PileDropped += dropped; }
            }
            if (P.M.Count == 0) piles.Remove(P); else Settle(P, -1);
        }
        Vector3 PileLine(Pile P, Vector3 q) { var c = P.Face - P.In * 0.35f; c.y = q.y; return c; }
        void PileBreak(Pile P) { foreach (int o in P.M) PileFall(o); P.M.Clear(); piles.Remove(P); }
        bool PileStep(int k, float dt)
        {
            float now = Time.time; var P = pileOf[k];
            if (P == null)
            {   // dropped off a pile: falls to the ground where it is
                if (now >= pileDropTo[k]) return false;
                float u0 = 1f - (pileDropTo[k] - now) / Mathf.Max(0.05f, settings.pileDropS); var p0 = Pos[k];
                p0.y = Mathf.Lerp(pileFrom[k].y, Host.Ground.SurfaceHeight(p0.x, p0.z), u0 * u0); Pos[k] = p0; Vel[k] = Vector3.zero; gait[k] += dt * 20f; return true;
            }
            if (!settings.pileOn || !InWindow(Pos[k]) || wall[P.Cell] != 1) { PileBreak(P); return true; } // switched off, or the wall is down: all drop
            int s = P.M.IndexOf(k), L = s / PileN; var to = PileSlot(P, s);
            float u = Mathf.Clamp01((now - pileT[k]) / Mathf.Max(0.05f, pileDur[k])); var q = u >= 1f ? to : Vector3.Lerp(pileFrom[k], to, Mathf.SmoothStep(0f, 1f, u));
            if (u >= 1f && pileRise[k] != 0) { pileRise[k] = 0; RiseSMin = Mathf.Min(RiseSMin, now - pileT[k]); }
            Pos[k] = q; Vel[k] = Vector3.zero; yaw[k] = Mathf.MoveTowardsAngle(yaw[k], Mathf.Atan2(P.In.x, P.In.z) * Mathf.Rad2Deg, settings.turnDeg * dt * 2f);
            climbPitch[k] = L > 0 ? 28f : 12f; gait[k] += dt * Mathf.PI * 2f * (u < 1f ? 4.5f : 2.5f); // the legs keep running
            if (u < 1f && L > 0 && Random.value < dt * 2.2f) Sfx.Play("swarm_scrabble_wood", q, Mathf.Min(1f, 0.35f + 0.15f * L), Random.Range(0.9f, 1.15f));
            // the top one, in place, over the wall when its feet + the climb reach the top (never onto a capped top)
            if (u >= 1f && s == P.M.Count - 1 && L > 0 && !Capped(P.Cell) && wallTop[P.Cell] - q.y <= settings.climbWallM && climbBusy[P.Cell] < now && StartClimb(k, PileLine(P, q), P.In, P.Cell, true))
            {   // the way over is found from the pile's middle line (a place off to the side may be in line with a corner's other wall); it climbs from where it is
                climbA[k] = q; P.M.RemoveAt(s); pileOf[k] = null; PileClimbs++; if (P.M.Count == 0) piles.Remove(P); else Settle(P, -1); return true;
            }
            if (PileWhy && u >= 1f && s == P.M.Count - 1 && L > 0 && Time.time - pileWhyT > 2f)
            {   // gates: why the top one does not go over
                pileWhyT = Time.time; var sb = new System.Text.StringBuilder(); var dir = P.In; var q0 = q; q = PileLine(P, q0); int a0 = Idx(q);
                for (float z = fc * 0.5f; z <= 4f; z += fc * 0.25f) { var qq = q + dir * z; if (!InWindow(qq)) { sb.Append("out "); break; } int qb = Idx(qq); if (qb == a0) continue; sb.Append($"{z:0.0}:{qb} w{wall[qb]} o{open[qb]} h{hgt[qb] - hgt[P.Cell]:0.0} "); if (wall[qb] == 0) break; }
                Debug.Log($"PILE why: top {k} at layer {L}, feet {q0.y - Host.Ground.SurfaceHeight(q.x, q.z):0.00}, wall top over feet {wallTop[P.Cell] - q.y:0.00} (reach {settings.climbWallM:0.0}), capped {Capped(P.Cell)}, busy {climbBusy[P.Cell] >= now}, cell {P.Cell} w{wall[P.Cell]}, in {P.In}, slot cell {a0}: {sb}");
            }
            return true;
        }
        void PileLog() { if (settings.pileOn) Debug.Log($"PILE joins {PileJoins}, over from a pile {PileClimbs}, collapses {PileCollapses} (dropped {PileDropped}), most layers {PileLayerMost + 1}, rise min {RiseSMin:0.00} s"); }
        // SWARM-3: one over a low wall: from A up to the top, down to B, in climbWallS
        readonly float[] climbT0 = new float[Max], climbTop = new float[Max]; readonly Vector3[] climbA = new Vector3[Max], climbB = new Vector3[Max];
        public int Climbs, ClimbsDone; public float ClimbSMin = 99f, ClimbSMax; // read-outs (gates)
        public bool Climbing(int k) => climbT0[k] > 0f;
        // PULSE-1 (director 12-20): the last pulse's blast throws a body back and downs it: it flies an arc (ThrowFlightS), lands,
        // lies on its side, then gets up. While thrown or down it is out of the flow, the keep-apart and the wall push
        public const float ThrowFlightS = 0.55f;
        public readonly float[] DownUntil = new float[Max]; readonly float[] throwT0 = new float[Max]; readonly Vector3[] throwA = new Vector3[Max], throwB = new Vector3[Max];
        public int Thrown { get; private set; } float landSndT = -9f; // read-out (gates)
        public bool Downed(int k) => Time.time < DownUntil[k];
        bool Air(int k) => climbT0[k] > 0f || high[k] >= High.Up || Time.time < DownUntil[k] || pileOf[k] != null || Time.time < pileDropTo[k]; /* PILE-1: on a pile or dropping off one */
        public void Throw(int k, Vector3 dir, float distM, float downS)
        {
            if (Mover != null && IsAlive(k)) { DownUntil[k] = Time.time + ThrowFlightS + Mathf.Max(0f, downS); Thrown++; Flung?.Invoke(k, dir, distM); return; } // ROLLER-1
            if (!IsAlive(k)) return; PileLeave(k, true); pileDropTo[k] = 0f; /* PILE-1: thrown off its place; the ones above it drop */
            dir.y = 0f; if (dir.sqrMagnitude < 1e-4f) dir = Quaternion.Euler(0f, yaw[k], 0f) * Vector3.back; dir.Normalize();
            var a = Pos[k]; var b = a + dir * distM; var g = Host.Ground;
            if (g != null && !g.Contains(b.x, b.z)) { b.x = Mathf.Clamp(b.x, g.Origin.x + 0.5f, g.Origin.x + g.SizeX - 0.5f); b.z = Mathf.Clamp(b.z, g.Origin.y + 0.5f, g.Origin.y + g.SizeZ - 0.5f); }
            /* never lands inside a wall or a closed cell: it falls short of it */
            for (int i = 0; i < 8 && InWindow(b) && (open[Idx(b)] == 0 || wall[Idx(b)] != 0); i++) b -= dir * (distM / 8f);
            climbT0[k] = 0f; climbPitch[k] = 0f; aimCell[k] = -1; high[k] = High.No; Vel[k] = Vector3.zero;
            throwA[k] = a; throwB[k] = b; throwT0[k] = Time.time; DownUntil[k] = Time.time + ThrowFlightS + Mathf.Max(0f, downS); Thrown++;
        }
        bool ThrowStep(int k)
        {
            float now = Time.time; if (now >= DownUntil[k]) return false;
            float u = Mathf.Clamp01((now - Mathf.Abs(throwT0[k])) / ThrowFlightS); var p = Vector3.Lerp(throwA[k], throwB[k], u); var g = Host.Ground;
            /* PULSE-1b: the landing heard (SND-RAID-2 body_thrown_land), at most one every 0.06 s so a whole ring landing is not a wall of sound */
            if (u >= 1f && throwT0[k] > 0f) { throwT0[k] = -throwT0[k]; if (now - landSndT > 0.06f) { landSndT = now; Sfx.Play("body_thrown_land", throwB[k], 0.8f, Random.Range(0.9f, 1.05f)); } }
            p.y = (g != null ? g.SurfaceHeight(p.x, p.z) : p.y) + 4f * 1.3f * u * (1f - u); Pos[k] = p; Vel[k] = Vector3.zero; return true;
        }
        /* seen: it tumbles in the air, lies on its side, rights itself in the last 0.3 s */
        float DownRoll(int k, float now)
        {
            if (now >= DownUntil[k]) return 0f; float t = now - Mathf.Abs(throwT0[k]);
            if (t < ThrowFlightS) return t / ThrowFlightS * 430f;
            return Mathf.Lerp(0f, 70f, Mathf.Clamp01((DownUntil[k] - now) / 0.3f));
        }
        public float WallTopAt(Vector3 p) => wall != null && InWindow(p) && wall[Idx(p)] != 0 ? wallTop[Idx(p)] : float.NegativeInfinity;
        bool StartClimb(int k, Vector3 p, Vector3 dir, int b, bool over = false)
        {
            var S = settings; dir.y = 0f; if (dir.sqrMagnitude < 1e-4f) return false; dir.Normalize(); int a = Idx(p);
            for (float s = fc * 0.5f; s <= 4f; s += fc * 0.25f)
            {   // the far side: the first open cell past the wall along the way it was going
                var q = p + dir * s; if (!InWindow(q)) return false; int qb = Idx(q); if (qb == a) continue;
                if ((wall[qb] == 1 && !over) || open[qb] == 0) return false; if (wall[qb] != 0) continue; /* PILE-1 over: from a pile, across the high wall cells */
                if (Mathf.Abs(hgt[qb] - hgt[b]) > S.climbWallM + 0.5f) return false;
                climbA[k] = p; climbB[k] = q + dir * (BodyM.x * 0.5f); climbB[k].y = Host.Ground.SurfaceHeight(climbB[k].x, climbB[k].z);
                climbTop[k] = wallTop[b]; climbT0[k] = Time.time; Climbs++; climbBusy[b] = Time.time + settings.climbWallS * 0.8f; aimCell[k] = -1;
                Sfx.Play("swarm_scrabble_wood", p, 0.8f, Random.Range(0.9f, 1.1f));
                return true;
            }
            return false;
        }
        // returns true while it is on the wall (the move is the climb's)
        bool ClimbStep(int k, float dt)
        {
            if (climbT0[k] <= 0f) return false; var S = settings; float dur = Mathf.Max(0.2f, S.climbWallS), t = (Time.time - climbT0[k]) / dur;
            if (t >= 1f)
            {
                float took = Time.time - climbT0[k]; ClimbSMin = Mathf.Min(ClimbSMin, took); ClimbSMax = Mathf.Max(ClimbSMax, took); ClimbsDone++;
                climbT0[k] = 0f; Pos[k] = climbB[k]; climbPitch[k] = 0f; return false;
            }
            // up the near face (the first 55%: slow, scrabbling), over the top, a quick drop down the far side
            float up = 0.55f, y0 = climbA[k].y, y1 = climbB[k].y, top = climbTop[k] - BellyM * 0.5f;
            float h = t < up ? Mathf.Lerp(y0, top, Mathf.SmoothStep(0f, 1f, t / up)) : Mathf.Lerp(top, y1, Mathf.SmoothStep(0f, 1f, (t - up) / (1f - up)));
            float along = t < up ? 0.35f * (t / up) : 0.35f + 0.65f * ((t - up) / (1f - up));
            var p = Vector3.Lerp(climbA[k], climbB[k], along); p.y = h; Pos[k] = p; Vel[k] = Vector3.zero;
            var d = climbB[k] - climbA[k]; yaw[k] = Mathf.MoveTowardsAngle(yaw[k], Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, S.turnDeg * dt * 2f);
            climbPitch[k] = t < up ? 50f : -35f; gait[k] += dt * Mathf.PI * 2f * 4.5f; // the legs scrabble fast
            if (t < up && Random.value < dt * 2.2f) Sfx.Play("swarm_scrabble_wood", p, 0.55f, Random.Range(0.9f, 1.15f));
            return true;
        }
        readonly float[] climbPitch = new float[Max];
        // SWARM-3b (Lead 12-19: they queued in one file at a 1-high fence): a low wall cell is busy while one is on it; the next one
        // takes the nearest free low cell along the wall within climbSpreadM (it walks to the front of it and goes over there)
        float[] climbBusy, climbClaim; int[] claimBy; readonly int[] aimCell = new int[Max]; readonly Vector3[] aimDir = new Vector3[Max]; readonly float[] aimT = new float[Max];
        public int ClimbAims; // read-out (gates): spread to another cell
        Vector3 CellMid(int c) { int x = c % fnx, z = c / fnx; return new Vector3(fo.x + (x + 0.5f) * fc, hgt[c], fo.y + (z + 0.5f) * fc); }
        bool FreeLow(int c, int k, float now) => wall[c] == 2 && open[c] != 0 && climbBusy[c] < now && (climbClaim[c] < now || claimBy[c] == k);
        bool AimFree(int k, Vector3 p, Vector3 dir, int busy, float now)
        {
            dir.y = 0f; if (dir.sqrMagnitude < 1e-4f) return false; dir.Normalize(); var bc = CellOf(CellMid(busy)); int r = Mathf.Max(1, Mathf.CeilToInt(settings.climbSpreadM / fc)); int best = -1; float bd = float.MaxValue;
            for (int dz = -r; dz <= r; dz++) for (int dx = -r; dx <= r; dx++)
                {
                    int x = bc.x + dx, z = bc.y + dz; if (x < 0 || z < 0 || x >= fnx || z >= fnz) continue; int c = z * fnx + x; if (c == busy || !FreeLow(c, k, now)) continue;
                    var front = CellMid(c) - dir * (fc * 0.9f); if (!InWindow(front)) continue; int fcI = Idx(front); if (wall[fcI] != 0 || open[fcI] == 0) continue; // its front is open on this side
                    float d = (front - p).sqrMagnitude; if (d < bd && d < (settings.climbSpreadM + 1f) * (settings.climbSpreadM + 1f)) { bd = d; best = c; }
                }
            if (best < 0) return false;
            aimCell[k] = best; aimDir[k] = dir; aimT[k] = now; climbClaim[best] = now + 2.5f; claimBy[best] = k; ClimbAims++; return true;
        }
        // the straight line p -> q crosses no closed step (half-metre steps on the grid)
        // SWARM-5 (Coder 2 12-19: gnawers sat at the fire 30 m from their wall): a raider with its own target (a wall, a guard place) walks
        // straight at it whenever the line is clear, at any range; the line is checked to 1 m short of it (the target is often IN a wall
        // cell, which closed every line), once each 0.4 s per body
        readonly float[] lineT = new float[Max]; readonly byte[] lineOk = new byte[Max];
        bool OwnLine(int k, Vector3 p, Vector3 tgt, Vector3 to, float dist)
        {
            float now = Time.time; if (now < lineT[k]) return lineOk[k] != 0;
            lineT[k] = now + 0.4f + (k % 7) * 0.01f; var end = dist > 1.2f ? tgt - to / dist * 1f : p;
            lineOk[k] = (byte)(LineOpen(p, end) ? 1 : 0); return lineOk[k] != 0;
        }
        bool LineOpen(Vector3 p, Vector3 q)
        {
            if (!InWindow(p) || !InWindow(q)) return true; var d = q - p; d.y = 0f; int n = Mathf.CeilToInt(d.magnitude / (fc * 0.5f)); int a = Idx(p);
            for (int i = 1; i <= n; i++) { int b = Idx(p + d * (i / (float)n)); if (b == a) continue; if (StepCost(a, b) < 0 || wall[b] != 0) return false; a = b; }
            return true;
        }
        // SWARM-FLIP-1: the step a to b is a drift off its way that it cannot undo: b is dearer on its own map and the step back up is closed. A diagonal
        // way may cut the cells beside it, but not a dearer one from which the step on to where the way leads is closed (the low cell under a ledge)
        bool Drifts(Flow fl, int a, int b)
        {
            if (!fl.Ready || fl.Cost[a] == int.MaxValue || fl.Cost[b] <= fl.Cost[a]) return false;
            int dx = b % fnx - a % fnx, dz = b / fnx - a / fnx; var d = fl.Dir[a]; int wx = d.x > 0.1f ? 1 : d.x < -0.1f ? -1 : 0, wz = d.y > 0.1f ? 1 : d.y < -0.1f ? -1 : 0;
            if ((dx == 0 || dx == wx) && (dz == 0 || dz == wz)) { int on = a + wz * fnx + wx; if (on == b || StepCost(b, on) >= 0) return false; } else if (StepCost(b, a) >= 0) return false;
            DriftsHeld++; return true;
        }
        public int DriftsHeld; public int TraceK = -1; public string TraceNote = ""; // read-outs (gates)
        // fan-out: steer the lane's share sideways off the flow line, only where the side is open (else it squeezes back into the file)
        public int FanTried, FanShut, FanOut; // read-outs (gates)
        readonly float[] fanHold = new float[Max];
        // In the open the 8-way flow cells bend every one back onto the same line (seen 12-19: a 6 m clump closed to a 1 m file), so
        // where the flow agrees with the straight line to the target it runs that line turned by its lane's angle (a slow curve in:
        // wide far out, closing near); where the flow bends round something it keeps the flow, only nudged.
        Vector2 Fan(int k, Vector3 p, Vector2 f, Vector2 straight, float dist, SwarmSettings S)
        {
            FanTried++; float w = S.fanShare * Lane[k] * Mathf.Clamp01((dist - S.fanFadeM.x) / Mathf.Max(0.1f, S.fanFadeM.y - S.fanFadeM.x)); if (Mathf.Abs(w) < 0.01f) return f;
            // seen again 12-19: even on open snow the cheapest flow route is one line (climb costs), so every one joins it. Now: run the
            // straight line turned by its lane's angle while a step 3 m that way is walkable and still lowers the flow cost (progress,
            // not a dead end); else the flow, and stay on it 2 s (no jitter along a rock face)
            float ang = Mathf.Clamp(w, -1f, 1f) * S.fanDeg * Mathf.Deg2Rad, cs = Mathf.Cos(ang), sn = Mathf.Sin(ang);
            var turned = new Vector2(straight.x * cs + straight.y * sn, -straight.x * sn + straight.y * cs); // toward its lane's side (side = (y, -x))
            bool open1 = Time.time >= fanHold[k];
            if (open1 && InWindow(p))
            {
                var fl = Doing[k] == Mode.Chase && !FollowPlayer ? toPlayer : main; int a0 = Idx(p);
                for (int st = 1; st <= 2 && open1; st++)
                {
                    var q = p + new Vector3(turned.x, 0f, turned.y) * (1.5f * st); if (!InWindow(q)) break;
                    int a = Idx(p + new Vector3(turned.x, 0f, turned.y) * (1.5f * (st - 1))), b = Idx(q);
                    if (open[b] == 0 || wall[b] != 0 || (a != b && StepCost(a, b) < 0)) open1 = false;
                    else if (st == 2 && fl.Ready && fl.Cost[b] >= fl.Cost[a0]) open1 = false;
                }
                if (!open1) { fanHold[k] = Time.time + 2f; FanShut++; }
            }
            if (open1) return turned;
            var side = new Vector2(f.y, -f.x);
            if (InWindow(p))
            {
                var q = p + new Vector3(side.x, 0f, side.y) * (Mathf.Sign(w) * 1.5f);
                if (!InWindow(q)) { FanOut++; return f; } int a = Idx(p), b = Idx(q);
                if (open[b] == 0 || wall[b] != 0 || (a != b && StepCost(a, b) < 0)) { FanShut++; return f; }
            }
            return (f + side * w).normalized;
        }
        // the nearest reachable cell within 6 cells, any step allowed (they scramble and jump): its direction, or zero
        Vector2 Escape(Flow fl, Vector3 p)
        {
            var c = CellOf(p); int best = -1; float bd = float.MaxValue;
            for (int r = 1; r <= 6 && best < 0; r++)
                for (int z = c.y - r; z <= c.y + r; z++)
                    for (int x = c.x - r; x <= c.x + r; x++)
                    {
                        if (x < 0 || z < 0 || x >= fnx || z >= fnz || (Mathf.Abs(x - c.x) != r && Mathf.Abs(z - c.y) != r)) continue;
                        int i = z * fnx + x; if (open[i] == 0 || fl.Cost[i] == int.MaxValue) continue; float d = (x - c.x) * (x - c.x) + (z - c.y) * (z - c.y);
                        if (d < bd) { bd = d; best = i; }
                    }
            if (best < 0) return Vector2.zero;
            return new Vector2(best % fnx - c.x, best / fnx - c.y).normalized;
        }

        // ---------------- corpses and debris (seen: a kill flips it over, bits fly, it lies, then sinks) ----------------
        const int MaxCorpse = 384, MaxDebris = 1536;
        readonly Vector3[] cPos = new Vector3[MaxCorpse]; readonly float[] cYaw = new float[MaxCorpse], cT = new float[MaxCorpse], cRoll = new float[MaxCorpse]; int corpseN, corpseNext;
        readonly Vector3[] dPos = new Vector3[MaxDebris], dVel = new Vector3[MaxDebris], dSpin = new Vector3[MaxDebris]; readonly float[] dT = new float[MaxDebris]; int debrisN, debrisNext;
        void Corpse(int k)
        {
            int i = corpseNext; corpseNext = (corpseNext + 1) % MaxCorpse; corpseN = Mathf.Min(MaxCorpse, corpseN + 1);
            cPos[i] = Pos[k]; cYaw[i] = yaw[k]; cT[i] = 0f; cRoll[i] = Random.value < 0.5f ? 1f : -1f; cFall[i] = high[k] >= High.Up ? 0f : -1f;
            Debris(Pos[k] + Vector3.up * (BellyM + 0.1f), 5, Vel[k] * 0.4f + Vector3.up * 1.5f, 3.5f);
        }
        public void Debris(Vector3 at, int n, Vector3 baseVel, float spread)
        {
            for (int j = 0; j < n; j++)
            {
                int i = debrisNext; debrisNext = (debrisNext + 1) % MaxDebris; debrisN = Mathf.Min(MaxDebris, debrisN + 1);
                dPos[i] = at; dVel[i] = baseVel + Random.insideUnitSphere * spread + Vector3.up * Random.Range(0.5f, 2.5f); dT[i] = 0f; dSpin[i] = Random.insideUnitSphere * 720f;
            }
        }
        void Dead(float dt)
        {
            var g = Host.Ground;
            for (int i = 0; i < corpseN; i++) { cT[i] += dt; if (cFall[i] >= 0f) CorpseFalls(i, dt); }
            for (int i = 0; i < debrisN; i++)
            {
                if (dT[i] > 3f) continue; dT[i] += dt; dVel[i] += Vector3.down * 9.8f * dt; var p = dPos[i] + dVel[i] * dt;
                if (g.Contains(p.x, p.z)) { float y = g.SurfaceHeight(p.x, p.z); if (p.y < y) { p.y = y; dVel[i] = Vector3.zero; } }
                dPos[i] = p;
            }
        }

        // ---------------- drawing (instanced) ----------------
        Mesh cube, ball; Material hotMat; RenderParams rpHot; Material bodyMat, legMat, eyeMat, flashMat, deadMat; RenderParams rpBody, rpLeg, rpEye, rpFlash, rpDead;
        // Lead 12-24: machines, dead ones and thrown parts are drawn by groups, one square of drawCellM each with its own bound, so Unity can
        // leave out what a camera or a shadow picture does not see (it was one bound of 20 km round them all: never left out)
        sealed class DrawSet { public readonly List<Matrix4x4> Body = new List<Matrix4x4>(), Leg = new List<Matrix4x4>(), Eye = new List<Matrix4x4>(), Hot = new List<Matrix4x4>(), Flash = new List<Matrix4x4>(), Dead = new List<Matrix4x4>(); public Bounds B; }
        readonly Dictionary<Vector2Int, DrawSet> sets = new Dictionary<Vector2Int, DrawSet>(); readonly Stack<DrawSet> setPool = new Stack<DrawSet>();
        public int DrawCalls { get; private set; } // read-out: draws asked for this frame
        DrawSet SetAt(Vector3 p)
        {
            float c = settings.drawCellM; var key = c > 0f ? new Vector2Int(Mathf.FloorToInt(p.x / c), Mathf.FloorToInt(p.z / c)) : Vector2Int.zero;
            if (sets.TryGetValue(key, out var d)) { d.B.Encapsulate(p); return d; }
            d = setPool.Count > 0 ? setPool.Pop() : new DrawSet(); d.B = new Bounds(p, Vector3.zero); sets[key] = d; return d;
        }
        void Put(RenderParams rp, Mesh mesh, List<Matrix4x4> m, Bounds b) { if (m.Count == 0) return; rp.worldBounds = b; Graphics.RenderMeshInstanced(rp, mesh, 0, m); DrawCalls++; }
        // gates: how far inside its group's bound the outermost part is, m (below 0 = something sticks out and may vanish)
        public float DrawSlack()
        {
            float least = 99f;
            foreach (var d in sets.Values) foreach (var l in new[] { d.Body, d.Leg, d.Eye, d.Hot, d.Flash, d.Dead }) foreach (var m in l) for (int i = 0; i < 8; i++)
            {
                var p = m.MultiplyPoint3x4(new Vector3((i & 1) - 0.5f, ((i >> 1) & 1) - 0.5f, ((i >> 2) & 1) - 0.5f)); var a = p - d.B.min; var b = d.B.max - p;
                least = Mathf.Min(least, Mathf.Min(Mathf.Min(a.x, Mathf.Min(a.y, a.z)), Mathf.Min(b.x, Mathf.Min(b.y, b.z))));
            }
            return least;
        }
        static readonly Vector3[] hips = { new Vector3(-0.5f, 0f, 0.38f), new Vector3(0.5f, 0f, 0.38f), new Vector3(-0.5f, 0f, -0.38f), new Vector3(0.5f, 0f, -0.38f) };
        // the glows of a machine; SwarmGlow (ICE-BLUE) gives them their colour when its switch changes
        static readonly Color eyeC = new Color(1f, 0.45f, 0.15f), eyeE = new Color(2.4f, 0.8f, 0.22f), hotC = new Color(1f, 0.85f, 0.6f), hotE = new Color(9f, 4.5f, 1.6f), flashE = new Color(1.2f, 1.1f, 1f); bool glowIs;
        void Glows()
        {
            if (glowIs == SwarmGlow.IceBlue || !eyeMat) return; glowIs = SwarmGlow.IceBlue;
            eyeMat.SetColor("_BaseColor", SwarmGlow.Lamp(eyeC)); eyeMat.SetColor("_EmissionColor", SwarmGlow.Hdr(eyeE)); hotMat.SetColor("_BaseColor", SwarmGlow.Lamp(hotC)); hotMat.SetColor("_EmissionColor", SwarmGlow.Hdr(hotE)); flashMat.SetColor("_EmissionColor", SwarmGlow.Hdr(flashE));
        }
        void Draw()
        {
            Glows();
            if (!cube)
            {
                var a = GameObject.CreatePrimitive(PrimitiveType.Cube); cube = a.GetComponent<MeshFilter>().sharedMesh; Destroy(a);
                var b = GameObject.CreatePrimitive(PrimitiveType.Sphere); ball = b.GetComponent<MeshFilter>().sharedMesh; Destroy(b);
                bodyMat = Mat(new Color(0.16f, 0.16f, 0.17f), Color.black); legMat = Mat(new Color(0.10f, 0.10f, 0.11f), Color.black); eyeMat = Mat(eyeC, eyeE); hotMat = Mat(hotC, hotE);
                flashMat = Mat(new Color(0.85f, 0.85f, 0.82f), flashE); glowIs = false; deadMat = Mat(new Color(0.09f, 0.09f, 0.095f), Color.black);
                rpBody = new RenderParams(bodyMat) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On, receiveShadows = true };
                rpLeg = new RenderParams(legMat) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off };
                rpHot = new RenderParams(hotMat) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off };
                rpEye = new RenderParams(eyeMat) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off };
                rpFlash = new RenderParams(flashMat) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On };
                rpDead = new RenderParams(deadMat) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On, receiveShadows = true };
            }
            foreach (var d in sets.Values) { d.Body.Clear(); d.Leg.Clear(); d.Eye.Clear(); d.Hot.Clear(); d.Flash.Clear(); d.Dead.Clear(); setPool.Push(d); } sets.Clear(); DrawCalls = 0; var S = settings; var bm = BodyM; float now = Time.time, z = SizeK, belly = BellyM, strideM = S.strideM * z, liftM = S.liftM * z;
            for (int k = 0; k < Count; k++)
            {
                if (alive[k] == 0 || Mover != null) continue; var ds = SetAt(Pos[k]);
                float bob = Mathf.Abs(Mathf.Sin(gait[k])) * 0.04f, lunge = Mathf.Clamp01(1f - (now - LungeT[k]) / 0.35f), l2 = Mathf.Sin(lunge * Mathf.PI);
                float fl = flinchK[k] > 0f ? Mathf.Sin(Mathf.Clamp01((now - hitT[k]) / 0.24f) * Mathf.PI) * flinchK[k] * S.flinchDeg : 0f; // SWARM-4: it rears back from a hit it lives through
                // SWARM-5: a hunter carries its head up and its eye burns hot; a biter winding up rears higher and draws back, the eye flaring
                bool hot = Look[k] == 1 || Look[k] == 2; float wd = Wind[k], headUp = hot ? 9f : 0f, wr = Mathf.SmoothStep(0f, 1f, wd) * 26f;
                var rot = Quaternion.Euler(-l2 * 25f - fl - headUp - wr + (Doing[k] == Mode.Drag ? 12f : 0f) - climbPitch[k], yaw[k], DownRoll(k, now)); var c = Pos[k] + Vector3.up * (belly + bm.z * 0.5f + bob * z + wd * 0.08f * z - sinkM[k]) + rot * Vector3.forward * ((l2 * 0.35f - wd * 0.18f) * z); var cMid = c; if (high[k] >= High.Up) { cMid = Pos[k] + Vector3.up * MidM; c += EdgeMid(k, cMid) - cMid; drawnMid[k] = c; } // SWARM-CLIMB-1
                bool flash = now - hitT[k] < 0.09f;
                (flash ? ds.Flash : ds.Body).Add(Matrix4x4.TRS(c, rot, new Vector3(bm.y, bm.z, bm.x)));
                // a hunter backing off (Look 3): its eye gutters (dim, flickering) while it backs away facing him
                float es = hot ? 0.17f + 0.1f * wd : Look[k] == 3 ? (Mathf.Sin(now * 31f + k) > -0.2f ? 0.07f : 0.02f) : 0.12f;
                (hot ? ds.Hot : ds.Eye).Add(Matrix4x4.TRS(c + rot * new Vector3(0f, bm.z * 0.25f, bm.x * 0.5f), rot, Vector3.one * es * z));
                for (int l = 0; l < 4; l++)
                {
                    var h = hips[l]; var hip = c + rot * new Vector3(h.x * bm.y, -bm.z * 0.3f, h.z * bm.x);
                    float ph = gait[k] + (l == 0 || l == 3 ? 0f : Mathf.PI); float sw = Mathf.Sin(ph), up = Mathf.Max(0f, Mathf.Cos(ph));
                    var ry = Quaternion.Euler(0f, yaw[k], 0f);
                    var foot = Pos[k] + ry * new Vector3(h.x * bm.y * 1.7f, 0f, h.z * bm.x * 1.25f + sw * strideM * 0.5f) + Vector3.up * (up * liftM - sinkM[k]);
                    // a knee: the spike bends up and out (two segments)
                    var ku = Vector3.up; if (high[k] >= High.Up) { ry = Quaternion.Euler(-climbPitch[k], yaw[k], 0f); ku = ry * Vector3.up; foot = c + ry * new Vector3(h.x * bm.y * 1.7f, up * liftM - FeetReach(k, belly + bm.z * 0.5f), h.z * bm.x * 1.25f + sw * strideM * 0.5f); foot = drawnFoot[k * 4 + l] = FootOn(k, EdgeFoot(k, cMid, Quaternion.Euler(0f, yaw[k], 0f) * new Vector3(h.x * bm.y * 1.7f, 0f, 0f), h.z * bm.x * 1.25f + sw * strideM * 0.5f, up * liftM, foot)); } // SWARM-CLIMB-1: its feet are on the face, or on both sides of an edge
                    var knee = (hip + foot) * 0.5f + ku * (0.16f * z) + ry * new Vector3(Mathf.Sign(h.x) * 0.12f * z, 0f, 0f);
                    Seg(ds.Leg, hip, knee, 0.05f * z); Seg(ds.Leg, knee, foot, 0.035f * z);
                }
            }
            // corpses: flipped onto the back in 0.3 s, legs curled up, sink into the snow over the last 2 s
            for (int i = 0; i < corpseN; i++)
            {
                float t = cT[i]; if (t > S.corpseS) continue; var mDead = SetAt(cPos[i]).Dead; float flip = Mathf.SmoothStep(0f, 1f, t / 0.3f), sink = Mathf.Clamp01((t - (S.corpseS - 2f)) / 2f);
                var rot = Quaternion.Euler(0f, cYaw[i], 0f) * Quaternion.Euler(0f, 0f, 170f * flip * cRoll[i]);
                var c = cPos[i] + Vector3.up * (bm.z * 0.5f + 0.05f - sink * 0.4f * z);
                mDead.Add(Matrix4x4.TRS(c, rot, new Vector3(bm.y, bm.z, bm.x)));
                for (int l = 0; l < 4; l++) { var h = hips[l]; var hip = c + rot * new Vector3(h.x * bm.y, -bm.z * 0.5f, h.z * bm.x); var tip = hip + rot * new Vector3(h.x * 0.25f, -0.3f, h.z * 0.12f) * z; Seg(mDead, hip, tip, 0.04f * z); }
            }
            for (int i = 0; i < debrisN; i++) { if (dT[i] > 3f) continue; var mDead = SetAt(dPos[i]).Dead; float s = 0.07f * Mathf.Clamp01((3f - dT[i]) / 0.5f); mDead.Add(Matrix4x4.TRS(dPos[i], Quaternion.Euler(dSpin[i] * dT[i]), new Vector3(s, s * 0.6f, s * 1.4f))); }
            foreach (var d in sets.Values)
            {
                var b = d.B; b.Expand(S.drawCellM > 0f ? 5f * Mathf.Max(1f, z) : 20000f); // the group's places, and 2.5 m round them for body, legs and leaps
                Put(rpBody, cube, d.Body, b); Put(rpFlash, cube, d.Flash, b); Put(rpLeg, cube, d.Leg, b); Put(rpEye, ball, d.Eye, b); Put(rpHot, ball, d.Hot, b); Put(rpDead, cube, d.Dead, b); d.B = b;
                if (SwarmGlow.IceBlue) { foreach (var m in d.Eye) SwarmGlow.Ring(m); foreach (var m in d.Hot) SwarmGlow.Ring(m); }
            }
        }
        static void Seg(List<Matrix4x4> into, Vector3 a, Vector3 b, float w) { var d = b - a; float n = d.magnitude; if (n < 1e-4f) return; into.Add(Matrix4x4.TRS((a + b) * 0.5f, Quaternion.FromToRotation(Vector3.up, d / n), new Vector3(w, n, w))); }
        static Material Mat(Color c, Color glow)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { enableInstancing = true }; m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", 0.15f);
            if (glow.maxColorComponent > 0f) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", glow); }
            return m;
        }

        // ---------------- hit colliders (pooled: the close ones, then the ones along the aim line) ----------------
        // The body carries the IHit; the eye is a child collider named "eye" with none of its own, so the gun finds the body's IHit from
        // either (one target per machine for pierce and bounce) and reads the weak point from the collider's name.
        internal sealed class Proxy : MonoBehaviour, IHit
        {
            public SwarmRig Rig; public int K = -1;
            public void Hit(float dmg, Vector3 point, bool weakPoint) { if (Rig) Rig.HitAgent(K, dmg, point, weakPoint); }
            public void Hit(float dmg, Vector3 point, bool weakPoint, string kind) { if (Rig) Rig.HitAgent(K, GE.Survival.Items.Harm.Take(dmg, Rig.settings.material, kind), point, weakPoint); } // HARM-1: off, the hit as it came
        }
        readonly List<Proxy> pool = new List<Proxy>(); CharacterController ignored; readonly List<int> near = new List<int>(); float[] nearD;
        public int CollidersOn { get; private set; }
        public float PoolMs { get; private set; } // choosing the pool this frame, ms
        public bool HasCollider(int k) { for (int i = 0; i < pool.Count && i < CollidersOn; i++) if (pool[i].K == k) return true; return false; }
        public static int AgentOf(Collider c) { var p = c ? c.GetComponentInParent<Proxy>() : null; return p ? p.K : -1; }
        void Colliders()
        {
            var S = settings; if (S.colliders <= 0 || !Host.Player) return;
            while (pool.Count < S.colliders)
            {
                var go = new GameObject("swarm hit " + pool.Count); go.transform.SetParent(transform, false); go.layer = gameObject.layer;
                go.AddComponent<BoxCollider>(); var pb = go.AddComponent<Proxy>(); pb.Rig = this;
                var ego = new GameObject("eye"); ego.transform.SetParent(go.transform, false); ego.AddComponent<SphereCollider>().radius = 0.5f;
                var rb = go.AddComponent<Rigidbody>(); rb.isKinematic = true;
                pool.Add(pb); ignored = null;
            }
            // SWARM-5 (gate 12-19: the bigger bodies' boxes shoved him 36 m in a minute): the gun's boxes never push the player
            var cc = Host.Player.GetComponent<CharacterController>();
            if (cc && ignored != cc) { ignored = cc; foreach (var pb in pool) foreach (var c in pb.GetComponentsInChildren<Collider>(true)) Physics.IgnoreCollision(cc, c, true); }
            var sw = Stopwatch.StartNew();
            var me = Host.Player.transform.position; float r2 = S.colliderRangeM * S.colliderRangeM, close2 = S.colliderCloseM * S.colliderCloseM; near.Clear();
            if (nearD == null || nearD.Length < Max) nearD = new float[Max];
            // the aim line: the camera's ray (the gun's aim point comes from it); key = the angle off it (close ones first, key -1)
            var camT = Host.Camera ? Host.Camera.transform : null; var camAt = camT ? camT.position : me + Vector3.up * 1.6f; var fwd = camT ? camT.forward : Host.Player.transform.forward;
            float mid = BellyM + BodyM.z * 0.5f;
            for (int k = 0; k < Count; k++)
            {
                if (alive[k] == 0) continue; float d = (Pos[k] - me).sqrMagnitude; if (d > r2) continue;
                if (d <= close2) { near.Add(k); nearD[k] = -1f; continue; }
                var to = Pos[k] + Vector3.up * mid - camAt; float n = to.magnitude; nearD[k] = n > 1e-3f ? 1f - Vector3.Dot(to / n, fwd) : 0f; near.Add(k);
            }
            if (near.Count > pool.Count) near.Sort((a, b) => nearD[a].CompareTo(nearD[b]));
            PoolMs = (float)sw.Elapsed.TotalMilliseconds;
            var bm = BodyM; CollidersOn = Mathf.Min(near.Count, pool.Count);
            for (int i = 0; i < pool.Count; i++)
            {
                var pb = pool[i]; bool on = i < near.Count;
                if (pb.gameObject.activeSelf != on) pb.gameObject.SetActive(on);
                if (!on) { pb.K = -1; continue; }
                int k = near[i]; pb.K = k; var rot = Quaternion.Euler(0f, yaw[k], 0f);
                var c = Pos[k] + Vector3.up * (BellyM + bm.z * 0.5f);
                pb.transform.SetPositionAndRotation(c, rot); pb.transform.localScale = new Vector3(bm.y, bm.z * 1.6f, bm.x);
                var eye = pb.transform.GetChild(0); eye.localPosition = new Vector3(0f, 0.25f, 0.5f); eye.localScale = new Vector3(0.15f * SizeK / bm.y, 0.15f * SizeK / (bm.z * 1.6f), 0.15f * SizeK / bm.x);
            }
            // more machines than boxes: they change hands with his aim. Physics sees a moved box only at its next step (20 ms): tell it now, or a shot goes through the one he turned to
            if (near.Count > pool.Count) Physics.SyncTransforms();
        }
        public System.Action<int, Vector3, bool, bool> OnHit; // agent, point, weak point, killed (the swarm's own seen/heard hook)
        public int Kills { get; private set; }
        float dieSndT, flinchSndT;
        public int Flinches { get; private set; }     // SWARM-4 read-outs (gates)
        public int FlinchSounds { get; private set; }
        public float FlinchOf(int k) => flinchK[k];
        public static float HpAfter(float hp, float dmg, bool weak) => weak ? 0f : hp - Mathf.Max(0f, dmg); // the health left after one hit
        public void HitAgent(int k, float dmg, Vector3 point, bool weak)
        {
            if (Mover != null) { if (IsAlive(k)) Struck?.Invoke(k, dmg, point, weak); return; } // ROLLER-1: a roller's own health
            if (!IsAlive(k)) return; float top = Mathf.Max(1f, settings.hp); Hp[k] = HpAfter(Hp[k], dmg, weak); bool dead = Hp[k] <= 0f; hitT[k] = Time.time;
            if (!dead)
            {   // SWARM-4: the reaction follows the share of its health the hit took; under a quarter still a small jolt (never a silent, still hit)
                float share = Mathf.Clamp01(dmg / top), r = share < 0.25f ? 0.3f : Mathf.Lerp(0.6f, 1f, (share - 0.25f) / 0.75f); flinchK[k] = r; Flinches++;
                var away = Pos[k] - point; away.y = 0f; if (away.sqrMagnitude > 1e-4f) Vel[k] += away.normalized * settings.knockMs * r;
                if (settings.flinchVol > 0f && Time.time - flinchSndT > 0.05f) { flinchSndT = Time.time; Sfx.Play("core_pulse_knock", point, settings.flinchVol * (0.4f + 0.6f * r), Random.Range(1.6f, 1.9f)); FlinchSounds++; } // its own knock: a short high clank of the shell
            }
            // many die at once: one die sound per 50 ms (the shared pool has 16 voices), each a little apart in pitch
            if (dead && Time.time - dieSndT > 0.05f) { dieSndT = Time.time; Sfx.Play("machine_die", point, 1f, Random.Range(0.85f, 1.2f)); }
            // a hit that does not kill is voiced by the gun (bullet_hit_b, Coder 2), not here (Lead 12-19: no double hit sound)
            if (dead) { Kills++; Kill(k); }
            OnHit?.Invoke(k, point, weak, dead);
        }
    }
}
