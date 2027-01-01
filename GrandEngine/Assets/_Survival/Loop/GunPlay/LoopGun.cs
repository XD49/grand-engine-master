using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Move;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.GunPlay
{
    [System.Flags] public enum AttackType { None = 0, Projectile = 1, Blast = 2, Slash = 4 }
    public enum GunMod { None, Spread, Pierce, Bounce, Burst, BiggerArea }
    public enum GunFrame { Pistol = 0, Launcher = 1, Axe = 2, Rifle = 3 }
    // GUN-3 (director's Draft 1 rule 4): mods by KIND. A gun lists the kinds it takes; a mod of another kind is refused (greyed, with why)
    [System.Flags] public enum ModKind { None = 0, Bullet = 1, Explosive = 2, Any = 3 }

    // GUN-PLAY-2 (Lead + director 12-19): the weapon FRAMES of the playground Survival_GunPlay.
    // Attacks have TYPES (Path of Exile tags); a frame is a row with its types, a mod is a row with the types it fits and its drawback
    // numbers (two sliders each in the K panel). A mod fits a frame when they share a type; one that does not is greyed with its reason.
    // Drawbacks multiply when the same mod is stacked (n in the slots = the number to the power n).
    //   1 PISTOL (projectile): one shot per pull, 14 rounds. Plain: a dummy falls in 2 hits, the eye in 1.
    //   2 LAUNCHER (projectile + blast): an arcing shell, an area blast that hurts you too, 1 in the tube, a long reload (starts by itself)
    //   4 RIFLE (projectile, GUN-4): hold to fire, 10 a second; the spread grows while held and settles on release; a light kick on the view
    //     (its numbers all in one place below, "rifle (GUN-4)", and on the K panel while the rifle is up)
    //   3 AXE (slash): the game's own axe swing (Dig2 + LoopCraft; a strike with no dummy in front goes to the wood as before)
    //   spread (projectile): 1+2n projectiles, each at A^n damage          pierce (projectile, slash): through n more, each body costs A
    //   bounce (projectile, slash): n jumps, each at A of the last hit     burst (projectile, slash): the hit at A^n, a blast of B x the hit to others
    //   bigger area (blast, slash, and the burst's small blast when burst is slotted too): area x A^n (blast radius, sweep arc and reach:
    //     the axe then hits every dummy in its arc, not only the nearest), damage of those area hits x B^n
    // Keys: left click fires (the axe: hold to keep swinging), right mouse aims, R reload, 1/2/3 the frame, K the mod panel (+ sliders),
    // Alt+M ammo ON/OFF, Alt+R the rushing clump ON/OFF.
    // Seen: flash + light, tracers, sparks, shells in flight, blast balls, the sweep arc; dummies flash and lean by the damage, darken as hurt, fall;
    // a red edge when you are hurt. Heard: Sound's real CC0 placeholders (rifle_shot / rifle_reload / rifle_empty / bullet_hit / blast_small,
    // unjudged) and the game's real recordings for the rest (axe_chop_wood, grunt_ledge, pickup_rustle, stone_clack, cloth_pack_open). No synth.
    [DefaultExecutionOrder(1000)]
    public sealed class LoopGun : MonoBehaviour
    {
        [System.Serializable] public sealed class FrameRow { public GunFrame Kind; public string Name; public AttackType Types; }
        [System.Serializable] public sealed class ModRow
        {
            public GunMod Mod; public string Name; public AttackType Fits; public string Only;
            public string ALabel; public float A, AMin, AMax; public string BLabel; public float B, BMin, BMax; // B unused when BLabel is empty
        }
        public FrameRow[] FrameRows =
        {
            new FrameRow { Kind = GunFrame.Pistol, Name = "pistol", Types = AttackType.Projectile },
            new FrameRow { Kind = GunFrame.Launcher, Name = "launcher", Types = AttackType.Projectile | AttackType.Blast },
            new FrameRow { Kind = GunFrame.Axe, Name = "axe", Types = AttackType.Slash },
            new FrameRow { Kind = GunFrame.Rifle, Name = "rifle", Types = AttackType.Projectile },
        };
        public ModRow[] ModRows =
        {
            new ModRow { Mod = GunMod.Spread, Name = "spread", Fits = AttackType.Projectile, Only = "projectile only", ALabel = "damage each", A = 0.55f, AMin = 0.1f, AMax = 1f, BLabel = "" },
            new ModRow { Mod = GunMod.Pierce, Name = "pierce", Fits = AttackType.Projectile | AttackType.Slash, Only = "projectile or slash", ALabel = "cost per body", A = 0.2f, AMin = 0f, AMax = 0.8f, BLabel = "" },
            new ModRow { Mod = GunMod.Bounce, Name = "bounce", Fits = AttackType.Projectile | AttackType.Slash, Only = "projectile or slash", ALabel = "carried per jump", A = 0.55f, AMin = 0.1f, AMax = 1f, BLabel = "" },
            new ModRow { Mod = GunMod.Burst, Name = "burst", Fits = AttackType.Projectile | AttackType.Slash, Only = "projectile or slash (not on a blast)", ALabel = "direct hit", A = 0.8f, AMin = 0.1f, AMax = 1f, BLabel = "blast to others", B = 0.45f, BMin = 0.05f, BMax = 1f },
            new ModRow { Mod = GunMod.BiggerArea, Name = "bigger area", Fits = AttackType.Blast | AttackType.Slash, Only = "an area only: blast, slash, or with burst", ALabel = "area x", A = 1.5f, AMin = 1f, AMax = 3f, BLabel = "damage", B = 0.7f, BMin = 0.1f, BMax = 1f },
        };
        [Header("pistol")] public int pistolMag = 14; public float pistolReloadS = 1.4f, minShotS = 0.12f, rangeM = 90f, damage = 10f, weakX = 2f;
        // ===== GUN-4: THE RIFLE'S NUMBERS, all here (the Lead's simulator defaults 12-19; Helldivers 2 baseline: 45 in + 6 spare = 315) =====
        [Header("rifle (GUN-4)")] public float rifleDamage = 10f, rifleRps = 10f, rifleReloadS = 2.0f; public int rifleMag = 45, rifleSpareStart = 6, rifleSpareMax = 6;
        [Tooltip("the cone, deg: base + this much per round while held, up to the most; it settles this fast, deg/s, once you let go; the view kick, deg")]
        public float rifleSpreadDeg = 0.5f, rifleBloomPerShot = 0.25f, rifleBloomMaxDeg = 4f, rifleSettleDegPerS = 12f, rifleKickDeg = 0.6f; public int rifleLowAt = 10;
        [Header("launcher")] public float shellSpeed = 24f, shellG = 9.81f, shellR = 0.12f, blastR = 3f, blastDmg = 30f, launcherReloadS = 2.6f, hopS = 0.45f, secondR = 1.3f, secondSpreadM = 2.6f, shellHitDmg = 10f, shellSpreadDeg = 7f;
        [Header("axe")] public float axeReachM = 2.6f, axeConeDeg = 70f, axeDmg = 30f, axeBehindM = 2f, axeSwingS = 1.5f; // GUN-PLAY-3: reach and one whole swing, s (K panel sliders); the hit lands at 70% of it
        [Header("mods")] public bool burstOncePerPull = true; /* GUN-3 rule 2 (K panel switch: "loosen rule 2 last") */ public float spreadDeg = 3f, bounceM = 10f, burstR = 1.5f, burstRPer = 0.5f; public int stockEach = 6;
        [Header("ammo")] public bool ammoOn = true; public int magsStart = 6, magsMax = 16, shellsStart = 8, shellsMax = 20, pileKept = 4; public float pileEveryS = 5f, pileTakeM = 1.4f;
        [Header("the player")] public float playerHp = 100f, selfX = 0.5f, rushHurt = 8f, regenS = 3f, regenPerS = 10f;
        [Header("the rush")] public bool rushOn = true; public int rushers = 12; public float rushMs = 3.6f, rushGapS = 6f, rushFromM = 24f; // GUN-PLAY-3: 3.6 m/s = 3/4 of the player's run (4.8), 2x his walk (1.8); was 4.2 x 0.85-1.1
        [Header("aim")] public float aimFovX = 0.7f, aimS = 0.1f;
        [Header("the range")] public bool makeRange = true;

        public sealed class Frame { public GunFrame Kind; public readonly GunMod[] Slots = new GunMod[6]; public int Mag, MagSize; public float ReloadS; }
        public readonly Frame[] Frames = new Frame[4];
        public Frame Cur => Frames[(int)FrameNow];
        public GunFrame FrameNow { get; private set; } = GunFrame.Pistol;
        public FrameRow CurRow => FrameRows[(int)FrameNow];
        public GunMod[] Slots => Cur.Slots;
        public readonly Dictionary<GunMod, int> Stock = new Dictionary<GunMod, int>();
        public int InMag => Cur.Mag;
        public int magSize => Cur.MagSize;
        public float reloadS => Cur.ReloadS;
        public static System.Func<bool> TriggerTaken; // GRID-1: set by the grid build: while it returns true the mouse places and removes, it does not fire or aim
        public bool AmmoOn => ammoOn;
        // GRID-1: the ammo box: top up from a stock (returns what was taken) / hand over the spare (what is carried, not what is loaded)
        public (int mags, int shells) TopUp(int mags, int shells, int toMags = -1, int toShells = -1)
        {
            int wm = Mathf.Min(mags, Mathf.Max(0, (toMags < 0 ? magsMax : Mathf.Min(magsMax, toMags)) - Mags)), ws = Mathf.Min(shells, Mathf.Max(0, (toShells < 0 ? shellsMax : Mathf.Min(shellsMax, toShells)) - Shells));
            Mags += wm; Shells += ws; if (wm + ws > 0 && Cur.Mag == 0 && CanReload()) StartReload(); return (wm, ws);
        }
        public (int mags, int shells) HandOver() { var r = (Mags, Shells); Mags = 0; Shells = 0; return r; }
        // GUN-4: the rifle's own ammo kind (spare rifle magazines): the same top-up / hand-over
        public int TopUpRifle(int mags, int toMags = -1)
        {
            int w = Mathf.Min(mags, Mathf.Max(0, (toMags < 0 ? rifleSpareMax : Mathf.Min(rifleSpareMax, toMags)) - RifleMags)); RifleMags += w;
            if (w > 0 && Cur.Kind == GunFrame.Rifle && Cur.Mag == 0 && CanReload()) StartReload(); return w;
        }
        public int HandOverRifle() { int r = RifleMags; RifleMags = 0; return r; }
        public int RifleMags { get; private set; }
        public int RifleRounds => Frames[3].Mag + RifleMags * Frames[3].MagSize; // what he carries for it, in rounds
        public float KickNow => kickK; // the view kick now (0 = none; the gate reads it)
        public float Bloom { get; private set; } // the rifle's spread on top of its base, deg (grows while held)
        public int RifleShots, LowTicks, DryClicks, BusyNos, AutoLoops, AutoTails; public float BloomMaxSeen; public string BusyLine = "";
        [Tooltip("The rifle's sound: on = Sound's recorded automatic burst as a loop while rounds go (rifle_auto_loop_01, its rate matched to the rate slider) and its tail on release; off = one recorded shot a round (rifle_auto_shot_01..03)")] public bool rifleLoopSound = true;
        AudioSource autoSrc; bool autoOn; public bool AutoOn => autoOn; public static bool GateHold; // the gate's held trigger (the real path is the mouse)
        public void Line(string s) => Say(s);
        // FIRST-RAID-1 (Coder 4, Lead grant 12-20): the first raid's switch (Swarm/FirstRaid sets it): the rifle only; the other frames
        // (keys 1-3) and the mods panel (K) are out of the way, not deleted; off = everything as before
        public static bool RifleOnly;
        // FIRST-RAID-1b (Lead 12-20, Sound SND-RAID-1): the heavy recorded shot by default; off = the old thin rifle_shot_01..03
        public static bool HeavyShot = true;
        static string ShotId => HeavyShot && Has("rifle_shot_heavy") ? "rifle_shot_heavy" : "rifle_shot";
        // FIRST-RAID-1: a hit on him from outside the gun (a swarm bite): the same jolt as his own blast's, this strong (0..1)
        public void Jolt(float k) { if (!Ready) return; shakeK = Mathf.Max(ShakeNow, Mathf.Clamp01(k)); shakeT = Time.time; }
        public int Casings, MissSnow, MissWood, MissHard; // read-outs (gates)
        public int Mags { get; private set; }
        public int Shells { get; private set; }
        public int PileMags { get; private set; }
        public float Hp { get; private set; }
        public bool Reloading => reloadT >= 0f;
        public bool PanelOpen { get; private set; }
        public bool Aiming { get; private set; }
        public Vector3 PilePos { get; private set; }
        public int Shots, Pellets, Hits, Bounces, Blasts, Empties, Reloads, PileTakes, Misses, PileEmptyVisits, ShellsFired, Skips, Seconds, PassedThrough, Swings, Sweeps, SelfHurts, Downs, RushWaves, RushReached, Refused;
        public float SelfHurtSum;
        public readonly List<float> HitLog = new List<float>(); // the damage of every hit (the gate reads the drawbacks off it)
        public string LastLine { get; private set; } = "";
        public readonly Dictionary<string, int> Heard = new Dictionary<string, int>();
        public readonly HashSet<string> HeardStandIn = new HashSet<string>();
        public static bool GateTrigger, GateAim, GateReload; // the gate's pull / aim / reload (the real input path is the mouse and R)
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetGate() { GateTrigger = GateAim = GateReload = false; } // AUDIT-STATICS-1: Play starts without a domain reload
        public bool Ready { get; private set; }
        public readonly List<Vector3> ClumpAt = new List<Vector3>();
        public readonly List<GunDummy> Rushers = new List<GunDummy>();

        OneRig one; LoopInventory inv; Transform player; Camera cam; Dig2Rig dig; float flashT = -9f, reloadT = -1f, lastShotT = -9f, pileT, hurtT = -9f, rushT; bool rushLive;
        Transform pistol, launcher, muzzleP, muzzleL, magMesh, shellInTube; GameObject flashP, flashL;
        Transform rifle, muzzleR, magMeshR; GameObject flashR; float nextShotT, kickK, kickSide; bool dryClick;
        Material matGun, matDummy, matEye, matTracer, matBlast, matMag, matShell; ParticleSystem sparks; float fov0 = -1f, aimK; Transform pileRoot; readonly List<GameObject> pileShown = new List<GameObject>();
        sealed class Tracer { public LineRenderer L; public float T; public float W; public float Life = 0.08f; }
        readonly List<Tracer> tracers = new List<Tracer>();
        sealed class Blast { public Transform T; public float At, R; }
        readonly List<Blast> blasts = new List<Blast>(); readonly List<Light> blastLights = new List<Light>(); int blastLightNext;
        sealed class Shell { public Vector3 P, V; public int Bounce, Pierce, Burst, Pull; public float K, Born; public Transform Vis; public readonly HashSet<IHit> Passed = new HashSet<IHit>(); }
        readonly List<Shell> shells = new List<Shell>(); readonly Stack<Transform> shellPool = new Stack<Transform>();
        struct Later { public float At, Dmg, R; public Vector3 P; public int Pull; }
        readonly List<Later> seconds = new List<Later>();
        static readonly RaycastHit[] buf = new RaycastHit[64]; static readonly Collider[] overlap = new Collider[256];
        readonly HashSet<IHit> pelletHit = new HashSet<IHit>(); readonly HashSet<IHit> blastHit = new HashSet<IHit>();
        float hitSndT, blastSndT; int blastSndN;
        // GUN-3 (director's Draft 1 rule 2): one burst blast per enemy per trigger pull. Every pull (a shot, a shell and its skips and
        // second blasts, an axe swing) has a number; a burst blast passes over a body this pull's bursts already blasted (the ball and
        // the pop still show at every landing). Direct hits and the launcher's own blast still count.
        int pullNo; readonly Dictionary<int, HashSet<IHit>> burstBy = new Dictionary<int, HashSet<IHit>>(); readonly List<int> burstOrder = new List<int>();
        public int BurstSpared, BurstBodies; public int PullNo => pullNo;
        public readonly Dictionary<IHit, int> BurstOnBody = new Dictionary<IHit, int>(); // the last pull's burst blasts per body (the gate reads it)
        void NewPull()
        {
            pullNo++; burstOrder.Add(pullNo); BurstOnBody.Clear();
            while (burstOrder.Count > 24) { burstBy.Remove(burstOrder[0]); burstOrder.RemoveAt(0); } // shells live 6 s at most; 24 pulls is plenty
        }
        HashSet<IHit> BurstSet(int pull) { if (!burstBy.TryGetValue(pull, out var h)) burstBy[pull] = h = new HashSet<IHit>(); return h; }
        System.Func<Vector3, bool> axeHitOrig, axeHitMine; System.Func<Vector3?> axeTargetOrig, axeTargetMine;
        GE.Survival.FireScene.ColdMannequin mq; GE.Survival.Anim.HandAim handAim; GE.Survival.Anim.HandAim.HandAimSettings aimOrig, aimMine; Transform handBone;
        System.Func<float, float, float> ground;

        // ---------------- the tables ----------------
        public ModRow Row(GunMod m) { foreach (var r in ModRows) if (r.Mod == m) return r; return null; }
        // GUN-3: the kinds. Pierce and bounce are bullet mods; spread, burst and bigger area fit any gun. The pistol takes bullet mods,
        // the launcher explosive mods (none of its own yet), the axe keeps all it took before. Set in code (not in the scene's rows).
        public static ModKind KindOf(GunMod m) => m == GunMod.Pierce || m == GunMod.Bounce ? ModKind.Bullet : ModKind.Any;
        public static ModKind Takes(GunFrame f) => f == GunFrame.Pistol || f == GunFrame.Rifle ? ModKind.Bullet : f == GunFrame.Launcher ? ModKind.Explosive : ModKind.Any;
        static string KindName(ModKind k) => k == ModKind.Bullet ? "bullet" : k == ModKind.Explosive ? "explosive" : "any";
        public string KindLine(GunMod m) => KindOf(m) == ModKind.Any ? "any gun" : $"a {KindName(KindOf(m))} mod";
        public string TakesLine => Takes(FrameNow) == ModKind.Any ? "takes all mods" : $"takes {KindName(Takes(FrameNow))} mods";
        public bool KindFits(GunMod m) => (KindOf(m) & Takes(FrameNow)) != 0;
        public bool Fits(GunMod m) { var r = Row(m); return r != null && KindFits(m) && ((r.Fits & CurRow.Types) != 0 || m == GunMod.BiggerArea && Count(GunMod.Burst) > 0); }
        // the short line why a mod is refused here ("" when it fits)
        public string WhyNot(GunMod m)
        {
            var r = Row(m); if (r == null || Fits(m)) return "";
            if (!KindFits(m)) return $"{KindLine(m)}: the {CurRow.Name} {TakesLine}";
            return r.Only;
        }
        public int Count(GunMod m) { int n = 0; foreach (var s in Cur.Slots) if (s == m) n++; return n; }
        float A(GunMod m) => Row(m).A; float B(GunMod m) => Row(m).B;
        float Pow(GunMod m, bool b = false) { int n = Count(m); return n == 0 ? 1f : Mathf.Pow(b ? B(m) : A(m), n); }
        public string ModLine() { var l = new List<string>(); foreach (var s in Cur.Slots) l.Add(s == GunMod.None ? "-" : Row(s).Name); return string.Join(" ", l); }
        static string Pct(float k) => $"{Mathf.RoundToInt(k * 100f)}%";
        // the one text line: what the slotted mods do now, drawbacks included (e.g. 'spread x3 55% | bounce 65%')
        public string EffectLine()
        {
            var l = new List<string>();
            foreach (var r in ModRows)
            {
                int n = Count(r.Mod); if (n == 0) continue;
                switch (r.Mod)
                {
                    case GunMod.Spread: l.Add($"spread x{1 + 2 * n} {Pct(Mathf.Pow(r.A, n))}"); break;
                    case GunMod.Pierce: l.Add(n == 1 ? $"pierce -{Pct(r.A)}/body" : $"pierce x{n} -{Pct(r.A)}/body"); break;
                    case GunMod.Bounce: l.Add(n == 1 ? $"bounce {Pct(r.A)}" : $"bounce x{n} {Pct(r.A)}"); break;
                    case GunMod.Burst: l.Add($"burst hit {Pct(Mathf.Pow(r.A, n))} blast {Pct(r.B)}"); break;
                    case GunMod.BiggerArea: l.Add($"area x{Mathf.Pow(r.A, n):0.0} {Pct(Mathf.Pow(r.B, n))}"); break;
                }
            }
            return l.Count == 0 ? "plain" : string.Join(" | ", l);
        }
        public bool SlotMod(GunMod m)
        {
            if (m == GunMod.None || !Stock.TryGetValue(m, out int n) || n <= 0) return false;
            if (!Fits(m)) { Refused++; Snd("rifle_empty", "cant_thud", Me, 0.3f); Say($"{Row(m).Name}: {WhyNot(m)}"); return false; }
            for (int i = 0; i < Cur.Slots.Length; i++) if (Cur.Slots[i] == GunMod.None) { Cur.Slots[i] = m; Stock[m] = n - 1; Snd("stone_clack", "stone_clack", Me, 0.35f, 1.4f); return true; }
            return false;
        }
        public void UnslotAt(int i)
        {
            if (i < 0 || i >= Cur.Slots.Length || Cur.Slots[i] == GunMod.None) return; Stock[Cur.Slots[i]]++; Cur.Slots[i] = GunMod.None; Snd("stone_clack", "stone_clack", Me, 0.3f, 1.2f);
            // bigger area rode on the burst's blast here: with the last burst out it no longer fits, so it comes out too
            for (int j = 0; j < Cur.Slots.Length; j++) if (Cur.Slots[j] != GunMod.None && !Fits(Cur.Slots[j])) { Stock[Cur.Slots[j]]++; Cur.Slots[j] = GunMod.None; }
        }
        public void ClearMods() { for (int i = 0; i < Cur.Slots.Length; i++) UnslotAt(i); }
        public void SetAmmo(bool on) { ammoOn = on; Say(on ? $"ammo ON: from the pile ({Mags} magazines, {Shells} shells, {RifleMags} rifle magazines)" : "ammo OFF: endless, reload only"); }
        public void SetRush(bool on) { rushOn = on; foreach (var r in Rushers) r.Park(true); rushLive = false; rushT = 0f; Say(on ? "the rush: ON (a clump runs at you)" : "the rush: OFF"); }
        public void GateRushNow() { rushT = rushGapS; }
        public void GateEmpty() { Cur.Mag = 0; reloadT = -1f; }
        public void GateFill() { Cur.Mag = Cur.MagSize; reloadT = -1f; }
        public void GateHeal() { Hp = playerHp; }
        Vector3 Me => player ? player.position : Vector3.zero;

        void Awake()
        {
            foreach (GunMod m in System.Enum.GetValues(typeof(GunMod))) if (m != GunMod.None) Stock[m] = stockEach;
            Frames[0] = new Frame { Kind = GunFrame.Pistol, MagSize = pistolMag, Mag = pistolMag, ReloadS = pistolReloadS };
            Frames[1] = new Frame { Kind = GunFrame.Launcher, MagSize = 1, Mag = 1, ReloadS = launcherReloadS };
            Frames[2] = new Frame { Kind = GunFrame.Axe, MagSize = 0, Mag = 0, ReloadS = 0f };
            Frames[3] = new Frame { Kind = GunFrame.Rifle, MagSize = rifleMag, Mag = rifleMag, ReloadS = rifleReloadS };
            // scenes saved before GUN-4 carry three frame rows: the rifle's row is added here
            if (FrameRows == null || FrameRows.Length < 4) { var fr = new List<FrameRow>(FrameRows ?? new FrameRow[0]); fr.Add(new FrameRow { Kind = GunFrame.Rifle, Name = "rifle", Types = AttackType.Projectile }); FrameRows = fr.ToArray(); }
            Hp = playerHp;
        }
        void OnEnable() { LoopRig.MouseHint = () => FrameNow == GunFrame.Axe ? "left mouse: swing (hold: keep swinging)" : FrameNow == GunFrame.Rifle ? "left mouse: fire (hold: automatic)   right mouse: aim" : "left mouse: fire   right mouse: aim"; LoopRig.HandsTaken = () => Ready && FrameNow != GunFrame.Axe; LoopInventory.DigitsTaken = true; GunDummy.PlayerAt = () => Me; }
        void OnDisable()
        {
            LoopRig.HandsTaken = null; LoopRig.MouseHint = null; LoopInventory.DigitsTaken = false; TriggerTaken = null; GunDummy.PlayerAt = null;
            if (cam && fov0 > 0f) cam.fieldOfView = fov0;
            if (handAim && aimOrig != null) handAim.Settings = aimOrig;
            if (dig) { if (dig.AxeOtherTarget == axeOtherMine) dig.AxeOtherTarget = null; if (dig.AxeHit == axeHitMine) dig.AxeHit = axeHitOrig; if (dig.AxeTarget == axeTargetMine) dig.AxeTarget = axeTargetOrig; }
        }

        bool Find()
        {
            if (one == null) one = FindAnyObjectByType<OneRig>();
            if (one == null || one.Valley == null || !one.Valley.Player || one.Valley.Camera == null || !one.Dig) return false;
            inv = GetComponent<LoopInventory>(); if (!inv || inv.Inv == null) return false;
            player = one.Valley.Player.transform; cam = one.Valley.Camera.Cam; dig = one.Dig; return cam;
        }

        void Begin()
        {
            Ready = true;
            var host = FindAnyObjectByType<GE.Survival.Loop.BuildPlay.BuildPlayHost>();
            ground = (x, z) => host ? host.Ground.SurfaceHeight(x, z) : player.position.y;
            matGun = Mat("Universal Render Pipeline/Lit", new Color(0.16f, 0.16f, 0.17f)); matMag = Mat("Universal Render Pipeline/Lit", new Color(0.3f, 0.27f, 0.2f));
            matShell = Mat("Universal Render Pipeline/Lit", new Color(0.36f, 0.4f, 0.22f));
            matDummy = Mat("Universal Render Pipeline/Lit", new Color(0.46f, 0.45f, 0.43f)); matEye = Mat("Universal Render Pipeline/Unlit", new Color(1f, 0.55f, 0.1f));
            matTracer = Mat("Universal Render Pipeline/Unlit", new Color(1f, 0.85f, 0.45f)); matBlast = Mat("Universal Render Pipeline/Unlit", new Color(1f, 0.5f, 0.15f));
            MakePistol(); MakeLauncher(); MakeRifle(); MakeFx();
            Mags = magsStart; Shells = shellsStart; RifleMags = rifleSpareStart;
            if (makeRange) MakeRange();
            SetFrame(GunFrame.Pistol, true);
            Debug.Log($"GUNPLAY start: pistol {pistolMag} rounds, launcher 1 in the tube, the axe, the rifle {rifleMag} + {RifleMags} magazines ({RifleRounds} rounds); ammo {(ammoOn ? "ON" : "OFF")}; {GunDummy.All.Count} dummies ({Rushers.Count} rushers); the pile at {PilePos}");
        }
        static Material Mat(string shader, Color c) { var m = new Material(Shader.Find(shader)); m.SetColor("_BaseColor", c); m.color = c; return m; }

        // ---------------- the frames' grey-box models ----------------
        void MakePistol()
        {
            pistol = new GameObject("pistol").transform;
            Box(pistol, "slide", new Vector3(0f, 0.035f, 0.06f), new Vector3(0.035f, 0.035f, 0.19f), matGun);
            Box(pistol, "frame", new Vector3(0f, 0.005f, 0.05f), new Vector3(0.032f, 0.025f, 0.16f), matGun);
            Box(pistol, "grip", new Vector3(0f, -0.05f, -0.015f), new Vector3(0.03f, 0.1f, 0.045f), matGun).localRotation = Quaternion.Euler(-14f, 0f, 0f);
            magMesh = Box(pistol, "magazine", new Vector3(0f, -0.1f, -0.025f), new Vector3(0.024f, 0.03f, 0.035f), matMag);
            Box(pistol, "guard", new Vector3(0f, -0.022f, 0.035f), new Vector3(0.008f, 0.02f, 0.05f), matGun);
            muzzleP = new GameObject("muzzle").transform; muzzleP.SetParent(pistol, false); muzzleP.localPosition = new Vector3(0f, 0.035f, 0.16f);
            flashP = MakeFlash(muzzleP, 0.7f);
        }
        void MakeLauncher()
        {
            launcher = new GameObject("launcher").transform;
            var tube = GameObject.CreatePrimitive(PrimitiveType.Cylinder); tube.name = "tube"; Object.Destroy(tube.GetComponent<Collider>()); tube.transform.SetParent(launcher, false);
            tube.transform.localPosition = new Vector3(0f, 0.06f, 0.12f); tube.transform.localRotation = Quaternion.Euler(90f, 0f, 0f); tube.transform.localScale = new Vector3(0.11f, 0.42f, 0.11f); tube.GetComponent<Renderer>().sharedMaterial = matGun;
            Box(launcher, "grip", new Vector3(0f, -0.04f, 0f), new Vector3(0.03f, 0.1f, 0.045f), matGun);
            Box(launcher, "front grip", new Vector3(0f, -0.02f, 0.3f), new Vector3(0.03f, 0.08f, 0.04f), matGun);
            Box(launcher, "sight", new Vector3(0.06f, 0.1f, 0.18f), new Vector3(0.02f, 0.05f, 0.05f), matGun);
            shellInTube = Box(launcher, "shell", new Vector3(0f, 0.06f, 0.52f), new Vector3(0.07f, 0.07f, 0.06f), matShell);
            muzzleL = new GameObject("muzzle").transform; muzzleL.SetParent(launcher, false); muzzleL.localPosition = new Vector3(0f, 0.06f, 0.56f);
            flashL = MakeFlash(muzzleL, 1.4f);
        }
        void MakeRifle()
        {
            // GUN-4: grey-box rifle, the pistol grip at the origin (it sits in the fist like the others)
            rifle = new GameObject("rifle").transform;
            Box(rifle, "receiver", new Vector3(0f, 0.03f, 0.1f), new Vector3(0.045f, 0.06f, 0.3f), matGun);
            Box(rifle, "handguard", new Vector3(0f, 0.03f, 0.31f), new Vector3(0.042f, 0.048f, 0.16f), matGun);
            Box(rifle, "barrel", new Vector3(0f, 0.04f, 0.43f), new Vector3(0.02f, 0.02f, 0.2f), matGun);
            Box(rifle, "stock", new Vector3(0f, 0.015f, -0.15f), new Vector3(0.035f, 0.07f, 0.2f), matGun);
            Box(rifle, "grip", new Vector3(0f, -0.045f, 0f), new Vector3(0.03f, 0.09f, 0.04f), matGun).localRotation = Quaternion.Euler(-14f, 0f, 0f);
            Box(rifle, "sight", new Vector3(0f, 0.072f, 0.1f), new Vector3(0.016f, 0.022f, 0.07f), matGun);
            magMeshR = Box(rifle, "magazine", new Vector3(0f, -0.06f, 0.13f), new Vector3(0.028f, 0.12f, 0.05f), matMag); magMeshR.localRotation = Quaternion.Euler(12f, 0f, 0f);
            muzzleR = new GameObject("muzzle").transform; muzzleR.SetParent(rifle, false); muzzleR.localPosition = new Vector3(0f, 0.04f, 0.54f);
            flashR = MakeFlash(muzzleR, 0.85f);
            // FIRST-RAID-1b (Lead 12-20): rifle-sized (about 1 m stock to muzzle) and a flash that reads from behind him
            rifle.localScale = Vector3.one * RifleScale; flashR.transform.localScale = Vector3.one * 1.5f; var fl = flashR.GetComponent<Light>(); fl.intensity = 9f; fl.range = 7f;
        }
        const float RifleScale = 1.3f; Transform shoulderBone;
        GameObject MakeFlash(Transform at, float k)
        {
            var flash = new GameObject("flash"); flash.transform.SetParent(at, false);
            var fm = Mat("Universal Render Pipeline/Unlit", new Color(1f, 0.9f, 0.6f));
            for (int i = 0; i < 3; i++)
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad); Object.Destroy(q.GetComponent<Collider>()); q.transform.SetParent(flash.transform, false);
                q.transform.localRotation = i == 2 ? Quaternion.identity : Quaternion.Euler(0f, 90f, i * 90f);
                q.transform.localScale = (i == 2 ? new Vector3(0.13f, 0.13f, 1f) : new Vector3(0.09f, 0.22f, 1f)) * k; q.transform.localPosition = i == 2 ? Vector3.zero : new Vector3(0f, 0f, 0.1f * k);
                q.GetComponent<Renderer>().sharedMaterial = fm; q.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            var l = flash.AddComponent<Light>(); l.type = LightType.Point; l.range = 5f * k; l.intensity = 4f; l.color = new Color(1f, 0.8f, 0.5f); l.shadows = LightShadows.None;
            flash.SetActive(false); return flash;
        }
        static Transform Box(Transform p, string n, Vector3 at, Vector3 s, Material m)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = n; Object.Destroy(g.GetComponent<Collider>());
            g.transform.SetParent(p, false); g.transform.localPosition = at; g.transform.localScale = s; g.GetComponent<Renderer>().sharedMaterial = m; return g.transform;
        }

        void MakeFx()
        {
            var root = new GameObject("gun fx").transform;
            for (int i = 0; i < 96; i++)
            {
                var l = new GameObject("tracer").AddComponent<LineRenderer>(); l.transform.SetParent(root, false);
                l.sharedMaterial = matTracer; l.positionCount = 2; l.useWorldSpace = true; l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; l.enabled = false;
                tracers.Add(new Tracer { L = l, T = -9f });
            }
            for (int i = 0; i < 48; i++)
            {
                var g = GameObject.CreatePrimitive(PrimitiveType.Sphere); g.name = "blast"; Object.Destroy(g.GetComponent<Collider>()); g.transform.SetParent(root, false);
                g.GetComponent<Renderer>().sharedMaterial = matBlast; g.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; g.SetActive(false);
                blasts.Add(new Blast { T = g.transform, At = -9f });
            }
            for (int i = 0; i < 4; i++) { var l = new GameObject("blast light").AddComponent<Light>(); l.transform.SetParent(root, false); l.type = LightType.Point; l.range = 6f; l.color = new Color(1f, 0.6f, 0.3f); l.shadows = LightShadows.None; l.enabled = false; blastLights.Add(l); }
            sparks = new GameObject("sparks").AddComponent<ParticleSystem>(); sparks.transform.SetParent(root, false);
            sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = sparks.main; main.loop = false; main.playOnAwake = false; main.simulationSpace = ParticleSystemSimulationSpace.World; main.maxParticles = 4000; main.gravityModifier = 1.2f; main.startLifetime = 0.3f;
            var em = sparks.emission; em.enabled = false; var sh = sparks.shape; sh.enabled = false;
            var pr = sparks.GetComponent<ParticleSystemRenderer>(); pr.sharedMaterial = Mat("Universal Render Pipeline/Particles/Unlit", new Color(1f, 0.8f, 0.4f)); pr.renderMode = ParticleSystemRenderMode.Stretch; pr.velocityScale = 0.04f; pr.lengthScale = 1f;
            sparks.Play();
            // warm the blast's first use (the 12-19 bench's one 84 ms frame was the first blast)
            var b0 = blasts[0]; b0.T.gameObject.SetActive(true); b0.T.position = Vector3.down * 500f; b0.At = Time.time; b0.R = 0.1f;
        }

        // ---------------- the range: 30 dummies in clumps and lines, a rushing clump, the pile ----------------
        void MakeRange()
        {
            var root = new GameObject("GunPlay range").transform;
            Vector3[] clumps = { new Vector3(-10f, 0f, 11f), new Vector3(0f, 0f, 13f), new Vector3(10f, 0f, 11f) };
            int id = 0;
            foreach (var c in clumps)
            {
                ClumpAt.Add(new Vector3(c.x, ground(c.x, c.z), c.z));
                for (int i = 0; i < 6; i++)
                {
                    float a = i * Mathf.PI * 2f / 6f; var h = c + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (i % 2 == 0 ? 1.1f : 2.0f); h.y = ground(h.x, h.z);
                    var d = GunDummy.Make(root, h, matDummy, matEye); d.name = $"dummy {id++} (clump)"; d.PathKind = 0; d.PathM = 0.6f; d.SpeedMs = 0.5f; d.Phase = a; d.GroundAt = ground;
                }
            }
            float[] lineZ = { 6f, 17f };
            for (int r = 0; r < 2; r++)
                for (int i = 0; i < 6; i++)
                {
                    var h = new Vector3(-7.5f + i * 3f, 0f, lineZ[r]); h.y = ground(h.x, h.z);
                    var d = GunDummy.Make(root, h, matDummy, matEye); d.name = $"dummy {id++} (line {r})"; d.PathKind = 1; d.PathM = 2.5f; d.SpeedMs = 1.2f; d.Phase = r * 1.5f; d.PathAxis = Vector3.right; d.GroundAt = ground;
                }
            rangeRoot = root; GrowRush(rushers);
            var pp = player.position + player.right * 3.5f + player.forward * 1f; PilePos = new Vector3(pp.x, ground(pp.x, pp.z), pp.z);
            pileRoot = new GameObject("ammo pile").transform; pileRoot.position = PilePos;
            var crate = GameObject.CreatePrimitive(PrimitiveType.Cube); crate.name = "crate"; crate.transform.SetParent(pileRoot, false); crate.transform.localPosition = new Vector3(0f, 0.25f, 0f); crate.transform.localScale = new Vector3(0.8f, 0.5f, 0.5f);
            crate.GetComponent<Renderer>().sharedMaterial = Mat("Universal Render Pipeline/Lit", new Color(0.35f, 0.3f, 0.22f));
            for (int i = 0; i < pileKept; i++)
            {
                var m = new GameObject("ammo").transform; m.SetParent(pileRoot, false); m.localPosition = new Vector3(-0.27f + i * 0.18f, 0.5f, 0f);
                Box(m, "mag", new Vector3(-0.03f, 0.07f, 0f), new Vector3(0.05f, 0.14f, 0.08f), matMag); Box(m, "shell", new Vector3(0.04f, 0.06f, 0f), new Vector3(0.06f, 0.12f, 0.06f), matShell);
                pileShown.Add(m.gameObject); pileHome.Add(m.localPosition);
            }
            PileMags = pileKept;
        }

        Transform rangeRoot; readonly List<float> rushJitter = new List<float>();
        void GrowRush(int n)
        {
            while (Rushers.Count < n)
            {
                var d = GunDummy.Make(rangeRoot, Vector3.down * 50f, matDummy, matEye); d.name = $"rusher {Rushers.Count}"; d.PathKind = 2; d.GroundAt = ground; d.respawnS = 9999f;
                Rushers.Add(d); rushJitter.Add(Random.Range(0.9f, 1.0f)); d.Park(true);
            }
        }

        // ---------------- each frame ----------------
        void Update()
        {
            if (!Ready) { if (Find()) Begin(); else return; }
            var kb = Keyboard.current; var ms = Mouse.current;
            bool alt = kb != null && (kb.leftAltKey.isPressed || kb.rightAltKey.isPressed);
            if (kb != null && kb.kKey.wasPressedThisFrame && !alt && !RifleOnly) { PanelOpen = !PanelOpen; CursorFree(PanelOpen); Snd("cloth_pack_open", "cloth_pack_open", Me, 0.35f); }
            if (kb != null && alt && kb.mKey.wasPressedThisFrame && GE.Survival.Core.OldHud.Tests) SetAmmo(!ammoOn);
            if (kb != null && alt && kb.rKey.wasPressedThisFrame && GE.Survival.Core.OldHud.Tests) SetRush(!rushOn);
            if (RifleOnly) { if (FrameNow != GunFrame.Rifle) SetFrame(GunFrame.Rifle, true); if (PanelOpen) { PanelOpen = false; CursorFree(false); } } // FIRST-RAID-1
            if (kb != null && !alt && !RifleOnly) { if (kb.digit1Key.wasPressedThisFrame) SetFrame(GunFrame.Pistol); if (kb.digit2Key.wasPressedThisFrame) SetFrame(GunFrame.Launcher); if (kb.digit3Key.wasPressedThisFrame) SetFrame(GunFrame.Axe); if (kb.digit4Key.wasPressedThisFrame) SetFrame(GunFrame.Rifle); }
            RifleNumbers();
            bool locked = Cursor.lockState == CursorLockMode.Locked && !PanelOpen;
            bool mouseFree = TriggerTaken == null || !TriggerTaken(); // GRID-1: building owns the mouse
            Aiming = GateAim || (ms != null && ms.rightButton.isPressed && locked && mouseFree);
            bool pull = GateTrigger || (ms != null && ms.leftButton.wasPressedThisFrame && locked && lockedBefore && mouseFree); GateTrigger = false;
            bool held = GateHold || (ms != null && ms.leftButton.isPressed && locked && lockedBefore && mouseFree); // GUN-4: the rifle fires while held
            lockedBefore = locked;
            // MOVE-1 (Lead 12-19): no firing or swinging while MoveAct.Busy (climbing, diving, prone, the stumble, knocked down); a press
            // then is a "no": the line + a dull thud, one per press. The axe's own swing is held off in LoopCraft (dig.Hold) and a strike
            // that comes due while busy is swallowed (AxeHit)
            if (MoveAct.Busy)
            {
                if (pull) { BusyNos++; Say(BusyLine = BusyWhy()); Snd("cant_thud", "stone_clack", Me + Vector3.up * 1.1f, 0.4f, 0.95f); }
                pull = false; held = false;
            }
            // STAIR-1: in the build mode R turns the stair, no reload
            if ((kb != null && kb.rKey.wasPressedThisFrame && !alt && !PanelOpen && (TriggerTaken == null || !TriggerTaken())) || GateReload) { GateReload = false; StartReload(); }
            if (Reloading && Time.time - reloadT >= Cur.ReloadS) FinishReload();
            if (FrameNow == GunFrame.Axe) AxeFrame(); else if (FrameNow == GunFrame.Rifle) Auto(held || pull, pull); else if (pull) Pull();
            AutoSound();
            Hook(); AxeTime();
            Shells_();
            Seconds_();
            Pile();
            Rush();
            if (Time.time - hurtT > regenS && Hp < playerHp) Hp = Mathf.Min(playerHp, Hp + regenPerS * Time.deltaTime);
        }
        bool lockedBefore;
        static string BusyWhy()
        {
            if (Time.time < MoveAct.KnockedUntil) return "no: knocked down";
            var a = MoveAct.I; var n = a ? a.Now : MoveAct.Act.None;
            return n == MoveAct.Act.Climb ? "no: climbing" : n == MoveAct.Act.Refuse ? "no: out of breath" : "no: on the ground";
        }
        // GUN-4 sound (Lead 12-19, Sound's SOUND-6 clips): the recorded burst loops while rounds go; the tail when they stop
        void AutoSound()
        {
            if (!autoOn) return;
            float gap = 1f / Mathf.Max(0.5f, rifleRps);
            if (Time.time - lastShotT > gap * 1.5f || FrameNow != GunFrame.Rifle || Reloading || MoveAct.Busy || !rifleLoopSound)
            {
                autoOn = false; if (autoSrc) autoSrc.Stop();
                AutoTails++; Snd("rifle_auto_tail", "rifle_shot", Muzzle, 0.5f, 1f);
                return;
            }
            if (autoSrc) { autoSrc.transform.position = Muzzle; autoSrc.pitch = Mathf.Clamp(rifleRps / AutoClipRps, 0.5f, 2f); autoSrc.volume = Mathf.Clamp01(0.5f * Sfx.Master); }
        }
        float AutoClipRps => autoSrc && autoSrc.clip ? 10f / autoSrc.clip.length : 10f; // the loop holds 10 shots
        void AutoStart()
        {
            if (!autoSrc) autoSrc = Sfx.Loop("rifle_auto_loop", "rifle auto", true);
            if (!autoSrc || !autoSrc.clip) return;
            autoOn = true; AutoLoops++; Heard.TryGetValue("rifle_auto_loop", out int n); Heard["rifle_auto_loop"] = n + 1;
            autoSrc.transform.position = Muzzle; autoSrc.pitch = Mathf.Clamp(rifleRps / AutoClipRps, 0.5f, 2f); autoSrc.volume = Mathf.Clamp01(0.5f * Sfx.Master);
            autoSrc.time = 0f; autoSrc.Play();
        }
        void CursorFree(bool free) { Cursor.lockState = free ? CursorLockMode.None : CursorLockMode.Locked; Cursor.visible = free; }

        public void SetFrame(GunFrame f, bool quiet = false)
        {
            if (FrameNow == f && !quiet) return;
            reloadT = -1f; FrameNow = f;
            // the axe frame = the pack's axe in the hand (LoopCraft swings it); the guns = hands free of the bar
            if (f == GunFrame.Axe) inv.Inv.Selected = AxeSlot(true);
            else inv.Inv.Selected = -1;
            if (!quiet) { Snd("pickup_rustle", "pickup_rustle", Me, 0.45f, f == GunFrame.Launcher ? 0.8f : f == GunFrame.Rifle ? 0.95f : 1.1f); Say(CurRow.Name); }
            if ((f == GunFrame.Launcher || f == GunFrame.Rifle) && Cur.Mag == 0 && CanReload()) StartReload();
        }
        int AxeSlot(bool give)
        {
            for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == "axe") return i;
            if (!give) return -1;
            inv.Inv.Add("axe", GE.Survival.Loop.LoopCraft.NewAxe());
            return AxeSlot(false);
        }

        void LateUpdate()
        {
            if (!Ready) return;
            // aim: the view narrows (after the follow camera set its own field of view this frame)
            if (fov0 < 0f || !Aiming && aimK <= 0f) fov0 = cam.fieldOfView;
            aimK = Mathf.MoveTowards(aimK, Aiming && FrameNow != GunFrame.Axe ? 1f : 0f, Time.deltaTime / Mathf.Max(0.01f, aimS));
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, cam.fieldOfView * aimFovX, aimK);
            float sk = ShakeNow; // the jolt (the follow camera sets its pose afresh each frame, so this does not build up)
            if (sk > 0f) { float a = 3.5f * sk, tt = Time.time; cam.transform.rotation *= Quaternion.Euler(Mathf.Sin(tt * 61f) * a - 1.5f * sk, Mathf.Sin(tt * 47f) * a * 0.6f, Mathf.Sin(tt * 53f) * a * 0.8f); cam.fieldOfView *= 1f + 0.05f * sk; }
            // GUN-4: the rifle's kick: the view tips up a little each round and comes back by itself (the follow camera sets its pose
            // afresh each frame); light, so it never fights the aim
            if (kickK > 0f) { cam.transform.rotation *= Quaternion.Euler(-rifleKickDeg * kickK, rifleKickDeg * 0.35f * kickSide * kickK, 0f); kickK = Mathf.MoveTowards(kickK, 0f, Time.deltaTime / 0.09f); }
            HoldPose();
            flashP.SetActive(Time.time - flashT < 0.05f && FrameNow == GunFrame.Pistol); flashL.SetActive(Time.time - flashT < 0.07f && FrameNow == GunFrame.Launcher);
            flashR.SetActive(Time.time - flashT < 0.04f && FrameNow == GunFrame.Rifle); // a flash each round (10 a second: it flickers)
            CasingsMove(); // FIRST-RAID-1
            foreach (var t in tracers) if (t.L.enabled) { float k = (Time.time - t.T) / t.Life; if (k >= 1f) t.L.enabled = false; else t.L.widthMultiplier = t.W * (1f - k); }
            foreach (var b in blasts) if (b.T.gameObject.activeSelf)
                {
                    float k = (Time.time - b.At) / 0.3f; if (k >= 1f) { b.T.gameObject.SetActive(false); continue; }
                    float s = k < 0.35f ? Mathf.Lerp(0.2f, 2f * b.R, k / 0.35f) : 2f * b.R * (1f - (k - 0.35f) / 0.65f); b.T.localScale = Vector3.one * Mathf.Max(0.01f, s);
                }
            foreach (var l in blastLights) if (l.enabled) { l.intensity -= Time.deltaTime * 40f; if (l.intensity <= 0f) l.enabled = false; }
        }

        // the body holds the gun: the mannequin's own HandAim (Anim) with its hand IK on (a copy of its settings), the gun in the right fist
        public bool InHand { get; private set; }
        public Transform HandBone => handBone; public Transform Held => FrameNow == GunFrame.Pistol ? pistol : FrameNow == GunFrame.Launcher ? launcher : FrameNow == GunFrame.Rifle ? rifle : null;
        void HoldPose()
        {
            if (!mq) mq = FindAnyObjectByType<GE.Survival.FireScene.ColdMannequin>();
            var ha = mq ? mq.Hand : null;
            if (ha != handAim) { handAim = ha; aimOrig = ha ? ha.Settings : null; aimMine = null; handBone = null; }
            bool gunUp = FrameNow != GunFrame.Axe;
            if (handAim)
            {
                if (aimMine == null && aimOrig != null) { aimMine = JsonUtility.FromJson<GE.Survival.Anim.HandAim.HandAimSettings>(JsonUtility.ToJson(aimOrig)); aimMine.handIK = true; }
                var want = gunUp ? aimMine : aimOrig; if (want != null && handAim.Settings != want) handAim.Settings = want;
                if (!handBone) { var a = handAim.GetComponent<Animator>(); if (a && a.isHuman) handBone = a.GetBoneTransform(HumanBodyBones.RightHand); }
            }
            var aimPt = AimPoint(out _);
            pistol.gameObject.SetActive(FrameNow == GunFrame.Pistol); launcher.gameObject.SetActive(FrameNow == GunFrame.Launcher); rifle.gameObject.SetActive(FrameNow == GunFrame.Rifle);
            if (!gunUp) return;
            var g = FrameNow == GunFrame.Pistol ? pistol : FrameNow == GunFrame.Launcher ? launcher : rifle;
            Vector3 at; InHand = handBone;
            if (handBone) at = handBone.position;
            else { var yawF = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized; at = player.position + Vector3.up * 1.38f + Vector3.Cross(Vector3.up, yawF) * 0.3f + yawF * 0.3f; }
            var dir = aimPt - at; if (dir.sqrMagnitude < 0.25f) dir = cam.transform.forward;
            var rot = Quaternion.LookRotation(dir.normalized, Vector3.up);
            float rk = Reloading ? Mathf.Sin(Mathf.Clamp01((Time.time - reloadT) / Cur.ReloadS) * Mathf.PI) : 0f;
            float kick = Mathf.Clamp01(1f - (Time.time - lastShotT) / (FrameNow == GunFrame.Launcher ? 0.25f : FrameNow == GunFrame.Rifle ? 0.07f : 0.1f)) * (FrameNow == GunFrame.Launcher ? 2.5f : FrameNow == GunFrame.Rifle ? 0.6f : 1f);
            var grip = new Vector3(0f, -0.04f, FrameNow == GunFrame.Pistol ? -0.01f : 0f); // the grip sits in the fist
            g.SetPositionAndRotation(at - rot * grip - rot * Vector3.forward * (0.04f * kick), rot * Quaternion.Euler(30f * rk - 6f * kick, 0f, -20f * rk));
            // FIRST-RAID-1b (Lead 12-20): the rifle is shouldered: its butt in the right shoulder, the barrel along the aim (the fist stays on the
            // hand IK near the grip; a two-hand hold needs its own animation)
            if (g == rifle && handBone)
            {
                if (!shoulderBone) { var a = handAim.GetComponent<Animator>(); if (a && a.isHuman) shoulderBone = a.GetBoneTransform(HumanBodyBones.RightUpperArm); }
                if (shoulderBone)
                {
                    var sh = shoulderBone.position + Vector3.down * 0.04f; var d2 = aimPt - sh; if (d2.sqrMagnitude < 0.25f) d2 = cam.transform.forward; var r2 = Quaternion.LookRotation(d2.normalized, Vector3.up);
                    var butt = new Vector3(0f, 0.015f, -0.25f) * RifleScale; // the stock's end, the gun's own frame
                    var tilt = Quaternion.Euler(30f * rk - 4f * kick, 0f, -20f * rk);
                    g.SetPositionAndRotation(sh - r2 * tilt * butt - r2 * Vector3.forward * (0.05f * kick), r2 * tilt);
                }
            }
            magMesh.gameObject.SetActive(!(FrameNow == GunFrame.Pistol && Reloading && Mathf.Abs(Time.time - reloadT - Cur.ReloadS * 0.5f) < Cur.ReloadS * 0.25f));
            magMeshR.gameObject.SetActive(!(FrameNow == GunFrame.Rifle && Reloading && Mathf.Abs(Time.time - reloadT - Cur.ReloadS * 0.5f) < Cur.ReloadS * 0.25f)); // the magazine out mid-reload
            shellInTube.gameObject.SetActive(Frames[1].Mag > 0);
        }

        Vector3 AimPoint(out Collider hitC)
        {
            hitC = null; var r = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            int n = Physics.RaycastNonAlloc(r, buf, rangeM, ~0, QueryTriggerInteraction.Ignore); float best = float.MaxValue; var p = r.GetPoint(rangeM);
            for (int i = 0; i < n; i++) { var h = buf[i]; if (Mine(h.collider)) continue; if (h.distance < best && h.distance > 0.3f) { best = h.distance; p = h.point; hitC = h.collider; } }
            return p;
        }
        // GUN-KEEPOUT-1 (Coder 5, the Lead 12-27): the hold's "body keep-out" capsule follows him without being his child; it is his too (it took the aim point and stopped the round: seeds 2 and 4, 45 deg at his hull place)
        bool Mine(Collider c) => c.transform.IsChildOf(player) || (mq && c.transform.IsChildOf(mq.transform)) || c.name == "body keep-out";

        // ---------------- the trigger: pistol and launcher ----------------
        void Pull()
        {
            if (Reloading) return;
            if (Time.time - lastShotT < minShotS) return;
            var f = Cur;
            if (f.Mag <= 0)
            {
                if (CanReload()) { StartReload(); return; }
                Empties++; Snd("rifle_empty", "cant_thud", Muzzle, 0.45f); Say(f.Kind == GunFrame.Launcher ? "no shells: walk over the pile" : "empty, and no magazines: walk over the pile"); return;
            }
            f.Mag--; Shots++; lastShotT = Time.time; flashT = Time.time; NewPull();
            GE.Survival.FireScene.FireSignals.Shot(this, Muzzle, Time.time); // SIGNALS-1 (signals.list)
            var aimPt = AimPoint(out _); var o = Muzzle; var d0 = (aimPt - o).normalized;
            int many = 1 + 2 * Count(GunMod.Spread); float k = Pow(GunMod.Spread); blastSndN = 0;
            if (f.Kind == GunFrame.Pistol)
            {
                Snd(ShotId, "tool_break", o, 0.7f, 1.12f);
                for (int i = 0; i < many; i++) Pellet(o, Quaternion.AngleAxis((i - (many - 1) * 0.5f) * spreadDeg, Vector3.up) * d0, damage * k);
                if (f.Mag == 0) { if (CanReload()) StartReload(); else Say("last round: no magazines left"); }
            }
            else
            {
                Snd("rifle_shot", "tool_break", o, 0.95f, 0.55f); // the launcher's thump: the same recorded shot pitched down (a stand-in until a launcher clip)
                // the shell flies where the view's centre is, lifted for its fall over the distance
                float dist = Vector3.Distance(o, aimPt), tof = dist / shellSpeed; var v0 = (aimPt - o) / Mathf.Max(0.05f, tof) + Vector3.up * (0.5f * shellG * tof);
                if (v0.magnitude > shellSpeed * 1.6f) v0 = v0.normalized * shellSpeed * 1.6f;
                for (int i = 0; i < many; i++) Launch(o, Quaternion.AngleAxis((i - (many - 1) * 0.5f) * shellSpreadDeg, Vector3.up) * v0, Count(GunMod.Bounce), Count(GunMod.Pierce), Count(GunMod.Burst), k);
                if (CanReload()) StartReload(); else Say("no shells left: walk over the pile");
            }
        }
        Vector3 Muzzle => FrameNow == GunFrame.Launcher ? muzzleL.position : FrameNow == GunFrame.Rifle ? muzzleR.position : muzzleP.position;

        // ---------------- GUN-4: the rifle (hold = automatic) ----------------
        void RifleNumbers()
        {
            // the sliders, live: the magazine size, the reload, the spare it can carry
            var f = Frames[3]; rifleMag = Mathf.Max(1, rifleMag); f.MagSize = rifleMag; if (f.Mag > f.MagSize) f.Mag = f.MagSize; f.ReloadS = rifleReloadS;
            rifleSpareMax = Mathf.Max(0, rifleSpareMax); if (RifleMags > rifleSpareMax) RifleMags = rifleSpareMax;
            if (FrameNow != GunFrame.Rifle || Time.time - lastShotT > 0.12f) Bloom = Mathf.MoveTowards(Bloom, 0f, rifleSettleDegPerS * Time.deltaTime); // let go: it settles
        }
        void Auto(bool held, bool pressed)
        {
            if (!held) { dryClick = false; return; }
            if (Reloading) return;
            var f = Cur; float gap = 1f / Mathf.Max(0.5f, rifleRps);
            if (f.Mag <= 0)
            {
                if (CanReload()) { StartReload(); return; }
                // empty and nothing to load: one click and the line per press (not a click every frame it is held)
                if (!dryClick || pressed) { dryClick = true; Empties++; DryClicks++; Snd("rifle_empty", "cant_thud", Muzzle, 0.5f); Say(ammoOn ? "empty, no rifle magazines: the ammo box or the pile" : "empty"); }
                return;
            }
            // a steady rate: the clock steps by the gap; a slow frame fires the rounds it owes (3 at most)
            if (nextShotT < Time.time - gap) nextShotT = Time.time;
            for (int n = 0; n < 3 && Time.time >= nextShotT && f.Mag > 0; n++) { RifleRound(); nextShotT += gap; }
            if (f.Mag == 0) { if (CanReload()) StartReload(); else Say("last round: no rifle magazines left"); }
        }
        void RifleRound()
        {
            var f = Cur; bool burstStart = Time.time - lastShotT > 1.5f / Mathf.Max(0.5f, rifleRps); f.Mag--; Shots++; RifleShots++; lastShotT = Time.time; flashT = Time.time;
            GE.Survival.FireScene.FireSignals.Shot(this, Muzzle, Time.time); // SIGNALS-1 (signals.list)
            NewPull(); // each round is a pull: rule 2 (one burst blast per enemy) counts per round
            var aimPt = AimPoint(out _); var o = Muzzle; var d0 = (aimPt - o).normalized;
            var d = RifleCone(d0, (rifleSpreadDeg + Bloom) * (Aiming ? 0.5f : 1f)); // aiming halves the cone
            int many = 1 + 2 * Count(GunMod.Spread); float k = Pow(GunMod.Spread); blastSndN = 0;
            if (rifleLoopSound && Has("rifle_auto_loop")) { if (!autoOn) AutoStart(); if (!autoOn) Snd("rifle_auto_shot", "rifle_shot", o, 0.5f, Random.Range(0.97f, 1.04f)); }
            else Snd("rifle_auto_shot", "rifle_shot", o, 0.5f, Random.Range(0.97f, 1.04f)); // one recorded shot a round (the loop off)
            if (f.Mag < rifleLowAt) { LowTicks++; Snd("rifle_empty", "cant_thud", o, 0.2f, 1.7f); } // the last rounds: a dry tick under each shot
            for (int i = 0; i < many; i++) Pellet(o, Quaternion.AngleAxis((i - (many - 1) * 0.5f) * spreadDeg, Vector3.up) * d, rifleDamage * k);
            Bloom = Mathf.Min(rifleBloomMaxDeg, Bloom + rifleBloomPerShot); BloomMaxSeen = Mathf.Max(BloomMaxSeen, Bloom);
            kickK = Mathf.Min(1.5f, kickK + 1f); kickSide = Random.Range(-1f, 1f);
            Casing(); // FIRST-RAID-1
            if (burstStart) Snd(ShotId, "rifle_shot", o, 0.55f, Random.Range(0.97f, 1.03f)); // FIRST-RAID-1b: the heavy report on the first round of a burst (one a round would fill the sound pool: the takes are 0.6-1.5 s)
            flashR.transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)); // FIRST-RAID-1b: each flash a new star
        }
        static Vector3 RifleCone(Vector3 d, float deg)
        {
            if (deg <= 0f) return d; var r = Random.insideUnitCircle * Mathf.Tan(deg * Mathf.Deg2Rad);
            var right = Vector3.Cross(Vector3.up, d); if (right.sqrMagnitude < 1e-4f) right = Vector3.right; right.Normalize(); var up = Vector3.Cross(d, right);
            return (d + right * r.x + up * r.y).normalized;
        }

        void Pellet(Vector3 o, Vector3 dir, float dmg)
        {
            Pellets++; pelletHit.Clear();
            int n = Physics.RaycastNonAlloc(o, dir, buf, rangeM, ~0, QueryTriggerInteraction.Ignore);
            System.Array.Sort(buf, 0, n, Near.I);
            int pierce = Count(GunMod.Pierce), bounce = Count(GunMod.Bounce); var end = o + dir * rangeM;
            for (int i = 0; i < n; i++)
            {
                var h = buf[i]; if (Mine(h.collider)) continue;
                var t = h.collider.GetComponentInParent<IHit>();
                if (t == null && GE.Survival.Fire.TreeHarm.On) TreeShot.Bullet(h, dir, dmg, SaveParts.Me); // TREE-HARM
                if (t == null) { end = h.point; Miss(h); break; } // FIRST-RAID-1: by what it hit (snow, wood, hard)
                if (pelletHit.Contains(t)) continue;
                Land(t, h.collider, h.point, -dir, bounce, dmg, Count(GunMod.Burst));
                end = h.point;
                if (pierce-- <= 0) break;
                PassedThrough++; dmg *= 1f - A(GunMod.Pierce);
            }
            Trace(o, end, 0.022f);
        }
        sealed class Near : IComparer<RaycastHit> { public static readonly Near I = new Near(); public int Compare(RaycastHit a, RaycastHit b) => a.distance.CompareTo(b.distance); }

        // a hit on a target, then its bounces (pistol and axe). dmg = before the burst's cut
        void Land(IHit t, Collider c, Vector3 p, Vector3 back, int bouncesLeft, float dmg, int burst)
        {
            pelletHit.Add(t); bool weak = c && c.name == "eye";
            float hit = dmg * (burst > 0 ? Mathf.Pow(A(GunMod.Burst), burst) : 1f) * (weak ? weakX : 1f);
            t.Hit(hit, p, weak, FrameNow == GunFrame.Axe ? "cut" : "bullet"); Hits++; HitLog.Add(hit); if (HitLog.Count > 4000) HitLog.RemoveRange(0, 2000);
            float loud = Mathf.Clamp01(hit / damage);
            Spark(p, back, Mathf.RoundToInt(Mathf.Lerp(3f, weak ? 16f : 10f, loud)));
            if (Time.time - hitSndT > 0.03f) { hitSndT = Time.time; if (FrameNow == GunFrame.Axe) Snd("axe_chop_wood", "axe_chop_wood", p, 0.3f + 0.4f * loud, 1.15f); else if (!(t is GunDummy)) Snd("bullet_hit_metal", "bullet_hit", p, 0.2f + 0.35f * loud, Random.Range(0.92f, 1.08f)); /* SIEGE-JOIN: a machine of the swarm: metal */ else Snd("bullet_hit", "stone_clack", p, 0.15f + 0.35f * loud, weak ? 1.25f : 1f); }
            if (burst > 0) Blow(p, (burstR + (burst - 1) * burstRPer) * Pow(GunMod.BiggerArea), hit * B(GunMod.Burst) * Pow(GunMod.BiggerArea, true), false, 1.3f, t, pullNo);
            if (bouncesLeft <= 0) return;
            if (!NextTarget(p, pelletHit, bounceM, out var best, out var bestC, out var bp)) return;
            Bounces++; Trace(p, bp, 0.02f, 0.14f);
            if (FrameNow != GunFrame.Axe) Snd("bullet_hit", "stone_clack", bp, 0.25f, 1.4f); else Snd("stone_clack", "stone_clack", bp, 0.35f, 1.6f);
            Land(best, bestC, bp, (p - bp).normalized, bouncesLeft - 1, dmg * A(GunMod.Bounce), burst);
        }
        // SIEGE-JOIN: a target is any standing IHit: a dummy's "body" collider, or a collider that carries the IHit itself (the
        // swarm's pooled machine colliders; their "eye" child maps to the same IHit, so one machine = one target)
        public struct Tgt { public IHit H; public Collider C; public Vector3 Centre; public Vector3 Flat => new Vector3(Centre.x, 0f, Centre.z); }
        readonly List<Tgt> tgts = new List<Tgt>(); readonly HashSet<IHit> tgtSeen = new HashSet<IHit>();
        public List<Tgt> TargetsNear(Vector3 p, float r)
        {
            tgts.Clear(); tgtSeen.Clear();
            int k = Physics.OverlapSphereNonAlloc(p, r, overlap, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < k; i++)
            {
                var o = overlap[i]; var h = o.GetComponent<IHit>(); if (h == null && o.name == "body") h = o.GetComponentInParent<IHit>(); if (h == null) continue;
                if (h is GunDummy gd && (gd.Down || gd.Parked)) continue; if (h is MonoBehaviour mb && !mb.isActiveAndEnabled) continue;
                if (!tgtSeen.Add(h)) continue; tgts.Add(new Tgt { H = h, C = o, Centre = o.bounds.center });
            }
            return tgts;
        }
        bool NextTarget(Vector3 p, HashSet<IHit> not, float within, out IHit best, out Collider bestC, out Vector3 bp)
        {
            best = null; bestC = null; float bd = float.MaxValue; bp = p;
            foreach (var o in TargetsNear(p, within))
            {
                if (not.Contains(o.H)) continue;
                var q = o.Centre; float d = (q - p).sqrMagnitude; if (d < 0.04f) continue; if (d < bd) { bd = d; best = o.H; bestC = o.C; bp = q; }
            }
            return best != null;
        }

        // a blast: every target in r takes dmg (not 'not': the burst's first target); the player too when hurtsMe (the launcher's)
        // ENV-1: every blast, where and how wide (the launcher's here; the sleeper's too): the ice listens
        public static event System.Action<Vector3, float> Blasted; public static void TellBlast(Vector3 p, float r) => Blasted?.Invoke(p, r);
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetBlasted() { Blasted = null; }
        void Blow(Vector3 p, float r, float dmg, bool hurtsMe, float pitch, IHit not = null, int burstPull = -1)
        {
            Blasted?.Invoke(p, r);
            if (GE.Survival.Fire.TreeHarm.On) TreeShot.Blast(p, r, dmg, SaveParts.Me); // TREE-HARM
            Blasts++; blastHit.Clear(); if (not != null) blastHit.Add(not);
            var once = burstPull >= 0 && burstOncePerPull ? BurstSet(burstPull) : null;
            foreach (var b in blasts) if (!b.T.gameObject.activeSelf) { b.T.gameObject.SetActive(true); b.T.position = p; b.At = Time.time; b.R = r; break; }
            var l = blastLights[blastLightNext]; blastLightNext = (blastLightNext + 1) % blastLights.Count; l.transform.position = p; l.intensity = 5f; l.range = r * 3f; l.enabled = true;
            if (blastSndN < 4 && Time.time - blastSndT > 0.02f) { blastSndN++; blastSndT = Time.time; Snd("blast_small", "log_drop_snow", p, Mathf.Clamp01(0.3f + r * 0.12f), pitch); }
            int k = Physics.OverlapSphereNonAlloc(p, r, overlap, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < k; i++)
            {
                var h = overlap[i].GetComponentInParent<IHit>(); if (h == null || blastHit.Contains(h)) continue; blastHit.Add(h);
                if (once != null) { if (!once.Add(h)) { BurstSpared++; continue; } BurstBodies++; }
                if (burstPull >= 0 && burstPull == pullNo) { BurstOnBody.TryGetValue(h, out int bn); BurstOnBody[h] = bn + 1; }
                h.Hit(dmg, overlap[i].ClosestPoint(p), false, "blast"); HitLog.Add(dmg);
            }
            Spark(p, Vector3.up, Mathf.RoundToInt(10 + r * 6));
            if (hurtsMe)
            {
                float d = Vector3.Distance(p, Me + Vector3.up * 0.9f), reach = r + 0.5f;
                if (d < reach) Hurt(dmg * selfX * (1f - d / reach), "your own blast");
            }
        }

        // GUN-3 (director's Draft 1 rule 5): the launcher's blast (and its burst's second blasts) hurt him inside the radius: selfX of the
        // blast's damage at the centre (slider, default half), less to the edge. Seen: the red edge with a hot flash and the view jolts
        // (0.35 s); heard: his grunt (grunt_ledge, the game's own recording)
        float shakeT = -9f, shakeK; public float LastSelfHurt { get; private set; } public float ShakeNow => Mathf.Clamp01(1f - (Time.time - shakeT) / 0.35f) * shakeK;
        void Hurt(float h, string why)
        {
            if (h <= 0.5f) return;
            Hp -= h; hurtT = Time.time; bool mine = why.StartsWith("your"); if (mine) { SelfHurts++; SelfHurtSum += h; shakeT = Time.time; shakeK = Mathf.Clamp01(0.35f + h / 15f); LastSelfHurt = h; }
            Snd("grunt_ledge", "grunt_ledge", Me + Vector3.up * 1.6f, Mathf.Clamp01(0.35f + h * 0.02f));
            Say($"{why}: -{h:0} ({Mathf.Max(0f, Hp):0} left)");
            if (Hp <= 0f) { Downs++; Hp = playerHp; Say($"knocked down by {why}: back up (the playground does not end the run)"); }
        }

        // ---------------- the launcher's shells ----------------
        void Launch(Vector3 o, Vector3 v, int bounce, int pierce, int burst, float k, int pull = -1)
        {
            ShellsFired++;
            var vis = shellPool.Count > 0 ? shellPool.Pop() : Box(null, "shell", Vector3.zero, new Vector3(0.09f, 0.09f, 0.2f), matShell);
            vis.gameObject.SetActive(true); vis.position = o;
            shells.Add(new Shell { P = o, V = v, Bounce = bounce, Pierce = pierce, Burst = burst, K = k, Born = Time.time, Vis = vis, Pull = pull < 0 ? pullNo : pull });
        }
        void Shells_()
        {
            float dt = Time.deltaTime;
            for (int s = shells.Count - 1; s >= 0; s--)
            {
                var sh = shells[s]; var v = sh.V - Vector3.up * shellG * dt; var step = (sh.V + v) * 0.5f * dt; sh.V = v;
                float len = step.magnitude; bool boom = false; Vector3 at = sh.P + step;
                if (len > 1e-5f)
                {
                    int n = Physics.SphereCastNonAlloc(sh.P, shellR, step / len, buf, len, ~0, QueryTriggerInteraction.Ignore);
                    System.Array.Sort(buf, 0, n, Near.I);
                    for (int i = 0; i < n; i++)
                    {
                        var h = buf[i]; if (Mine(h.collider)) continue;
                        var t = h.collider.GetComponentInParent<IHit>();
                        if (t != null && sh.Passed.Contains(t)) continue;
                        var hp = h.distance <= 0f ? sh.P : h.point;
                        if (t != null && sh.Pierce > 0)
                        {
                            // pierce: through this body (a hit on the way), the shell loses A of what it carries
                            sh.Pierce--; sh.Passed.Add(t); PassedThrough++; float d = shellHitDmg * sh.K; t.Hit(d, hp, h.collider.name == "eye", "bullet"); HitLog.Add(d); Hits++;
                            sh.K *= 1f - A(GunMod.Pierce); Spark(hp, -step, 10); Snd("bullet_hit", "stone_clack", hp, 0.45f, 0.75f); continue;
                        }
                        at = hp; boom = true; break;
                    }
                }
                if (!boom && at.y <= ground(at.x, at.z)) { at.y = ground(at.x, at.z); boom = true; }
                if (!boom && Time.time - sh.Born > 6f) boom = true;
                sh.P = at; sh.Vis.position = at; if (sh.V.sqrMagnitude > 1e-4f) sh.Vis.rotation = Quaternion.LookRotation(sh.V);
                if (!boom) continue;
                shells.RemoveAt(s); sh.Vis.gameObject.SetActive(false); shellPool.Push(sh.Vis);
                Detonate(sh, at);
            }
        }
        void Detonate(Shell sh, Vector3 p)
        {
            float area = Pow(GunMod.BiggerArea), wide = Pow(GunMod.BiggerArea, true);
            float main = blastDmg * sh.K * wide * (sh.Burst > 0 ? Mathf.Pow(A(GunMod.Burst), sh.Burst) : 1f);
            Blow(p, blastR * area, main, true, 0.8f);
            for (int i = 0; i < 3 * sh.Burst; i++)
            {
                var r = Random.insideUnitCircle * secondSpreadM * area; var q = p + new Vector3(r.x, 0f, r.y); q.y = Mathf.Max(q.y, ground(q.x, q.z) + 0.2f);
                seconds.Add(new Later { At = Time.time + Random.Range(0.12f, 0.4f), P = q, Dmg = main * B(GunMod.Burst), R = secondR * area, Pull = sh.Pull });
            }
            if (sh.Bounce <= 0) return;
            // the skip: on to the nearest dummy still standing, past this blast, carrying A of the last
            Tgt best = default; float bd = float.MaxValue;
            foreach (var d in TargetsNear(p, bounceM)) { float m = (d.Centre - p).magnitude; if (m < blastR * area * 0.8f || m > bounceM) continue; if (m < bd) { bd = m; best = d; } }
            if (best.H == null) return;
            Skips++; Bounces++; Snd("bullet_hit", "stone_clack", p, 0.4f, 0.6f);
            var from = p + Vector3.up * 0.4f; var to = best.Centre; float T = hopS * Mathf.Clamp(bd / 6f, 0.7f, 1.6f);
            var v = (to - from) / T + Vector3.up * (0.5f * shellG * T);
            Launch(from, v, sh.Bounce - 1, 0, sh.Burst, sh.K * A(GunMod.Bounce), sh.Pull); ShellsFired--; // a skip is the same shell
        }
        void Seconds_()
        {
            for (int i = seconds.Count - 1; i >= 0; i--) if (Time.time >= seconds[i].At) { var s = seconds[i]; seconds.RemoveAt(i); Seconds++; Blow(s.P, s.R, s.Dmg, true, 1.35f, null, s.Pull); }
        }

        // ---------------- the axe frame: the game's own swing, the mods on dummies ----------------
        void AxeFrame()
        {
            // LoopCraft drives the swing from the mouse while the axe is in the hand (as in the game); keep the axe there
            int s = inv.Inv.Selected; if (s < 0 || s >= inv.Inv.BarSlots || inv.Inv.Slots[s].Id != "axe") inv.Inv.Selected = AxeSlot(true);
        }
        void Hook()
        {
            if (dig.AxeHit != axeHitMine) { axeHitOrig = dig.AxeHit; axeHitMine = AxeHit; dig.AxeHit = axeHitMine; }
            if (dig.AxeTarget != axeTargetMine) { axeTargetOrig = dig.AxeTarget; axeTargetMine = AxeTarget; dig.AxeTarget = axeTargetMine; }
            if (axeOtherMine == null) axeOtherMine = () => FrameNow == GunFrame.Axe && InFront() != null; // AXE-MIX-1 (Coder 5, the Checker's bug): an enemy in the arc is swung at even with the crosshair on a tree out of reach
            if (dig.AxeOtherTarget != axeOtherMine) dig.AxeOtherTarget = axeOtherMine;
        }
        float Reach => axeReachM * Pow(GunMod.BiggerArea);
        float Cone => Mathf.Min(300f, axeConeDeg * Pow(GunMod.BiggerArea));
        // a dummy in front within reach takes the swing; else the wood, as before
        // GUN-PLAY-3: the axe frame always has a target (the nearest dummy in the arc, else the air in front), so every press swings
        // in full; at the hit moment it lands on what is in the arc then, or whooshes through the air. No wood in this frame.
        // GUN-PLAY-3b (director 12-19 "make axe do 2 things"): one swing, decided at the hit moment: an enemy in the arc takes it (it
        // wins when a tree is there too); else the wood rule's own target and Hit (WoodAxe: its point asked for again at the hit);
        // else the air: a whoosh. Every swing is a full swing (the air target when nothing else is there).
        System.Func<bool> axeOtherMine;
        Vector3? AxeTarget()
        {
            if (FrameNow != GunFrame.Axe) return axeTargetOrig?.Invoke();
            var d = InFront(); if (d != null) return d.Value.Centre;
            var w = axeTargetOrig?.Invoke(); if (w != null) return w;
            var f = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized; return Me + f * (Reach * 0.8f) + Vector3.up * 1.1f;
        }
        public int WoodChops, EnemySwings, ArcBodies;
        bool AxeHit(Vector3 at)
        {
            if (FrameNow != GunFrame.Axe) return axeHitOrig != null && axeHitOrig(at);
            if (MoveAct.Busy) { BusyNos++; Say(BusyLine = BusyWhy()); return true; } // MOVE-1: a strike that comes due while he dives or is down: swallowed
            if (Melee()) { EnemySwings++; LoopCraft.ExtraStrikes++; return true; } // an enemy hit wears the axe like a wood strike (Lead 12-19)
            var wood = axeTargetOrig?.Invoke();
            if (wood is Vector3 wp && axeHitOrig != null) { WoodChops++; axeHitOrig(wp); return true; } // the wood rule as it is (its own sounds, wear, refusals)
            if (dig && dig.IceHit != null && dig.HasAim && dig.AimInReach && dig.IceHit(dig.AimPoint)) return true; // ENV-1: ice under the crosshair
            Misses++; Snd("axe_whoosh", "pickup_rustle", Me + Vector3.up * 1.2f, 0.5f, Random.Range(0.82f, 0.92f)); var f = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized; Arc(Me + Vector3.up * 1.1f, f, Reach, Cone);
            return true;
        }
        float axeBaseS = -1f;
        void AxeTime()
        {
            // the swing's length: Dig2's axe (wind-up + strike + recover) times AxeTimeMul; WoodAxe sets its own each frame before this
            // (order 0 < 1000) and Dig2 (-50) reads ours on the next frame
            if (axeBaseS < 0f) { var fl = dig.Settings.feel; axeBaseS = Mathf.Max(0.05f, fl.axeWindUp + fl.axeStrike + fl.axeRecover); }
            if (FrameNow == GunFrame.Axe) dig.AxeTimeMul = axeSwingS / axeBaseS;
        }
        List<Tgt> InArc()
        {
            var f = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized; var r = new List<Tgt>();
            foreach (var d in TargetsNear(Me + Vector3.up * 0.8f, Reach + 1f))
            {
                var to = d.Flat - new Vector3(Me.x, 0f, Me.z); float m = to.magnitude; if (m > Reach || m < 1e-3f) continue;
                if (Vector3.Angle(f, to) > Cone * 0.5f) continue; r.Add(d);
            }
            r.Sort((a, b) => (a.Flat - new Vector3(Me.x, 0f, Me.z)).sqrMagnitude.CompareTo((b.Flat - new Vector3(Me.x, 0f, Me.z)).sqrMagnitude));
            return r;
        }
        Tgt? InFront() { var r = InArc(); return r.Count > 0 ? r[0] : (Tgt?)null; }
        bool Melee()
        {
            int pierce = Count(GunMod.Pierce), bounce = Count(GunMod.Bounce), burst = Count(GunMod.Burst), wide = Count(GunMod.BiggerArea);
            var f = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized; var chest = Me + Vector3.up * 1.1f;
            // GUN-3 (director's Draft 1 rule 7): the plain axe hits every body in its arc (cone and reach as before); bigger area widens it
            var first = InArc();
            if (first.Count == 0) return false;
            if (wide > 0) { Sweeps++; Snd("pickup_rustle", "pickup_rustle", chest, 0.5f, 0.7f); }
            if (wide > 0 || first.Count > 1) Arc(chest, f, Reach, Cone); // seen: the arc's fan when the swing takes more than one
            Swings++; ArcBodies = first.Count; pelletHit.Clear(); blastSndN = 0; NewPull(); float sw = axeDmg * Pow(GunMod.BiggerArea, true);
            foreach (var d in first)
            {
                if (pelletHit.Contains(d.H)) continue;
                var p = d.Centre - (d.Centre - chest).normalized * 0.25f;
                Land(d.H, d.C, p, (chest - p).normalized, bounce, sw, burst);
                // pierce: on into the ones behind, along the swing, each body costing A
                var dir = d.Flat - new Vector3(Me.x, 0f, Me.z); dir.Normalize(); var last = d.Flat; float dmg = sw;
                for (int k = 0; k < pierce; k++)
                {
                    Tgt nb = default; float nd = float.MaxValue;
                    foreach (var o in TargetsNear(last + Vector3.up * 0.8f, axeBehindM + 1f)) { if (pelletHit.Contains(o.H)) continue; var to = o.Flat - last; float m = to.magnitude; if (m > axeBehindM || m < 1e-3f || Vector3.Angle(dir, to) > 40f) continue; if (m < nd) { nd = m; nb = o; } }
                    if (nb.H == null) break;
                    dmg *= 1f - A(GunMod.Pierce); PassedThrough++; Trace(last + Vector3.up * 1.1f, nb.Centre, 0.05f, 0.18f);
                    Land(nb.H, nb.C, nb.Centre, -dir, 0, dmg, burst); last = nb.Flat;
                }
            }
            return true;
        }
        void Arc(Vector3 c, Vector3 f, float r, float deg)
        {
            // the sweep's arc: a fan of short tracers at chest height
            int n = 9; Vector3 prev = c + Quaternion.AngleAxis(-deg * 0.5f, Vector3.up) * f * r;
            for (int i = 1; i <= n; i++) { var q = c + Quaternion.AngleAxis(-deg * 0.5f + deg * i / n, Vector3.up) * f * r; Trace(prev, q, 0.05f, 0.2f); prev = q; }
        }

        // ---------------- reload, the pile, the rush ----------------
        bool CanReload() => Cur.Kind != GunFrame.Axe && Cur.Mag < Cur.MagSize && (!ammoOn || (Cur.Kind == GunFrame.Pistol ? Mags > 0 : Cur.Kind == GunFrame.Rifle ? RifleMags > 0 : Shells > 0));
        void StartReload()
        {
            if (Reloading || Cur.Kind == GunFrame.Axe || Cur.Mag >= Cur.MagSize) return;
            if (!CanReload()) { Snd("rifle_empty", "cant_thud", Muzzle, 0.35f); Say(Cur.Kind == GunFrame.Pistol ? "no magazines: walk over the pile" : Cur.Kind == GunFrame.Rifle ? "no rifle magazines: the ammo box or the pile" : "no shells: walk over the pile"); return; }
            reloadT = Time.time; Snd("rifle_reload", "pickup_rustle", Muzzle, 0.6f, Cur.Kind == GunFrame.Launcher ? 0.8f : Cur.Kind == GunFrame.Rifle ? 0.95f : 1.05f); Say("reloading");
        }
        void FinishReload()
        {
            reloadT = -1f; Reloads++;
            if (Cur.Kind == GunFrame.Rifle) { if (ammoOn) RifleMags--; Cur.Mag = Cur.MagSize; Bloom = 0f; Snd("reload_end", "stone_clack", Muzzle, 0.5f, 1f); Say(ammoOn ? $"loaded: {Cur.Mag} rounds, {RifleMags} rifle magazines left" : $"loaded: {Cur.Mag} rounds"); }
            else if (Cur.Kind == GunFrame.Pistol) { if (ammoOn) Mags--; Cur.Mag = Cur.MagSize; Say(ammoOn ? $"loaded: {Cur.Mag} rounds, {Mags} magazines left" : $"loaded: {Cur.Mag} rounds"); }
            else { if (ammoOn) Shells--; Cur.Mag = 1; Snd("stone_clack", "stone_clack", Muzzle, 0.4f, 0.8f); Say(ammoOn ? $"a shell in the tube, {Shells} left" : "a shell in the tube"); }
        }
        readonly List<float> flyT = new List<float>(); readonly List<Vector3> pileHome = new List<Vector3>(); bool atPile;
        void Pile()
        {
            if (!pileRoot) return;
            if (PileMags < pileKept && (pileT += Time.deltaTime) >= pileEveryS) { pileT = 0f; PileMags++; }
            // the pile: what is there stands on the crate; what is taken flies to the player (0.35 s), then is gone until it comes back
            for (int i = 0; i < pileShown.Count; i++)
            {
                var g = pileShown[i]; float ft = i < flyT.Count ? flyT[i] : -1f;
                if (ft >= 0f)
                {
                    float k = (Time.time - ft) / 0.35f;
                    if (k >= 1f) { flyT[i] = -1f; g.transform.localPosition = pileHome[i]; g.SetActive(i < PileMags); continue; }
                    g.SetActive(true); g.transform.position = Vector3.Lerp(pileRoot.TransformPoint(pileHome[i]), Me + Vector3.up * 1.1f, k * k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 0.6f;
                    continue;
                }
                g.SetActive(i < PileMags);
            }
            if (!ammoOn) return;
            var d = Me - PilePos; d.y = 0f; bool at = d.magnitude < pileTakeM;
            if (at && PileMags > 0 && (Mags < magsMax || Shells < shellsMax || RifleMags < rifleSpareMax))
            {
                int take = PileMags, m0 = Mags, s0 = Shells, r0 = RifleMags; Mags = Mathf.Min(magsMax, Mags + take); Shells = Mathf.Min(shellsMax, Shells + take); RifleMags = Mathf.Min(rifleSpareMax, RifleMags + take); PileTakes++;
                for (int i = 0; i < take && i < pileShown.Count; i++) { while (flyT.Count <= i) flyT.Add(-1f); flyT[i] = Time.time + i * 0.06f; }
                PileMags = 0;
                Snd("pickup_rustle", "pickup_rustle", PilePos, 0.6f); Say($"ammo: +{Mags - m0} magazines, +{Shells - s0} shells, +{RifleMags - r0} rifle magazines ({Mags} / {Shells} / {RifleMags})");
                if (Cur.Mag == 0 && CanReload()) StartReload();
            }
            else if (at && !atPile)
            {
                // GUN-PLAY-3: an empty pile (or full pockets) answers too
                if (PileMags == 0) { PileEmptyVisits++; Say($"the pile is empty: one comes back every {pileEveryS:0} s"); Snd("rifle_empty", "cant_thud", PilePos, 0.25f, 0.8f); }
                else Say($"carrying all you can ({Mags} magazines, {Shells} shells, {RifleMags} rifle magazines)");
            }
            atPile = at;
        }
        void Rush()
        {
            if (!rushOn || Rushers.Count == 0) return;
            if (!rushLive)
            {
                if ((rushT += Time.deltaTime) < rushGapS) return;
                rushT = 0f; rushLive = true; RushWaves++;
                // from ahead of the view, a dense clump
                var f = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized; var c = Me + f * rushFromM;
                c.x = Mathf.Clamp(c.x, -18f, 18f); c.z = Mathf.Clamp(c.z, -18f, 18f);
                GrowRush(rushers);
                for (int i = 0; i < rushers; i++) { float a = i * 2.39996f, r = 0.45f * Mathf.Sqrt(i + 0.5f); var p = c + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r); p.y = ground(p.x, p.z); Rushers[i].SpeedMs = rushMs * rushJitter[i]; Rushers[i].Rush(p); }
                Say("a rush is coming"); Snd("grunt_ledge", "grunt_ledge", c, 0.6f, 0.7f);
                return;
            }
            int live = 0;
            foreach (var r in Rushers)
            {
                if (r.Parked) continue;
                r.SpeedMs = rushMs * rushJitter[Rushers.IndexOf(r)]; // the slider, live
                if (r.Down) { if (Time.time - r.DownAt > 1.6f) r.Park(true); else live++; continue; }
                live++;
                var d = r.transform.position - Me; d.y = 0f;
                if (d.magnitude < 1.0f) { RushReached++; Hurt(rushHurt, "a rusher"); r.Park(true); }
            }
            if (live == 0) rushLive = false;
        }

        // ---------------- words and sounds ----------------
        void Say(string s) { LastLine = s; lineT = Time.time; }
        float lineT = -9f;
        static readonly Dictionary<string, bool> has = new Dictionary<string, bool>();
        public static bool Has(string id)
        {
            if (!has.TryGetValue(id, out bool b)) has[id] = b = Resources.Load<AudioClip>("Sfx/" + id) || Resources.Load<AudioClip>($"Sfx/{id}_01");
            return b;
        }
        void Snd(string id, string standIn, Vector3 at, float vol, float pitch = 1f)
        {
            Heard.TryGetValue(id, out int n); Heard[id] = n + 1;
            if (Has(id)) Sfx.Play(id, at, vol, pitch); else { HeardStandIn.Add(id); Sfx.Play(standIn, at, vol, pitch); }
        }
        void Trace(Vector3 a, Vector3 b, float w, float life = 0.08f)
        {
            Tracer t = null; foreach (var x in tracers) if (!x.L.enabled) { t = x; break; }
            if (t == null) t = tracers[(Shots + Hits) % tracers.Count];
            t.L.SetPosition(0, a); t.L.SetPosition(1, b); t.L.enabled = true; t.T = Time.time; t.W = w; t.Life = life; t.L.widthMultiplier = w;
        }
        // ---------------- FIRST-RAID-1 (Coder 4, Lead grant 12-20): casings and misses by surface ----------------
        // A brass casing out of the rifle's right side each round: it arcs, drops, lies 3 s in the snow (pooled, no physics bodies).
        sealed class Case { public Transform T; public Vector3 V, Spin; public float Born, FloorY; public bool Down, Hard; }
        float caseSndT = -9f; public int CaseSounds;
        readonly List<Case> cases = new List<Case>(); int caseNext; Material matCase;
        void Casing()
        {
            if (!rifle || !rifle.gameObject.activeInHierarchy) return;
            if (cases.Count == 0)
            {
                matCase = Mat("Universal Render Pipeline/Lit", new Color(0.62f, 0.48f, 0.22f)); matCase.SetFloat("_Metallic", 0.8f); matCase.SetFloat("_Smoothness", 0.55f);
                var root = new GameObject("casings").transform;
                for (int i = 0; i < 40; i++) { var b = Box(root, "casing", Vector3.zero, new Vector3(0.009f, 0.009f, 0.026f), matCase); b.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; b.gameObject.SetActive(false); cases.Add(new Case { T = b }); }
            }
            var c = cases[caseNext]; caseNext = (caseNext + 1) % cases.Count; Casings++;
            var at = rifle.TransformPoint(new Vector3(0.03f, 0.05f, 0.12f));
            c.T.gameObject.SetActive(true); c.T.SetPositionAndRotation(at, rifle.rotation); c.Born = Time.time; c.Down = false;
            c.V = rifle.right * Random.Range(1.8f, 2.6f) + Vector3.up * Random.Range(1.2f, 2f) - rifle.forward * Random.Range(0.2f, 0.6f);
            c.Spin = Random.insideUnitSphere * 1400f;
            // where it lands: about 0.8 m out to his right; the floor there (his own body left out); above the snow surface (a slab, a rock, a log) = the hard tinkle
            var land = at + Vector3.ProjectOnPlane(rifle.right, Vector3.up).normalized * 0.8f; c.FloorY = ground(land.x, land.z); c.Hard = false;
            int nf = Physics.RaycastNonAlloc(land + Vector3.up * 1.5f, Vector3.down, buf, 4f, ~0, QueryTriggerInteraction.Ignore); float bestF = float.MaxValue;
            for (int i = 0; i < nf; i++) { var fh = buf[i]; if (Mine(fh.collider) || fh.distance >= bestF) continue; bestF = fh.distance; c.FloorY = fh.point.y; c.Hard = fh.point.y > ground(fh.point.x, fh.point.z) + 0.05f; }
        }
        void CasingsMove()
        {
            float dt = Time.deltaTime;
            foreach (var c in cases)
            {
                if (!c.T.gameObject.activeSelf) continue;
                if (Time.time - c.Born > 3f) { c.T.gameObject.SetActive(false); continue; }
                if (c.Down) continue;
                c.V += Vector3.down * 9.81f * dt; var p = c.T.position + c.V * dt; c.T.rotation *= Quaternion.Euler(c.Spin * dt);
                if (p.y <= c.FloorY + 0.005f) { p.y = c.FloorY + 0.005f; c.Down = true; c.T.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 90f);
                    if (Time.time - caseSndT > 0.07f) { caseSndT = Time.time; CaseSounds++; Snd(c.Hard ? "casing_hard" : "casing_snow", "stone_clack", p, 1f, 1f); } } // FIRST-RAID-1b: a tinkle as it lands (the clips are very quiet: full volume)
                c.T.position = p;
            }
        }
        // a round that hits no target: snow (white puff, soft thud), wood (brown chips, a knock), else hard (the old sparks, a ping)
        ParticleSystem puffs; float missSndT = -9f;
        void Miss(RaycastHit h)
        {
            var c = h.collider; string n = c.name.ToLowerInvariant(); var cell = c.GetComponentInParent<IBreakCell>();
            bool wood = cell != null || n.Contains("wood") || n.Contains("log") || n.Contains("stick") || n.Contains("plank") || n.Contains("wall") || n.Contains("trunk") || n.Contains("tree");
            bool snow = !wood && (c is TerrainCollider || n.Contains("snow") || n.Contains("ground") || n.Contains("terrain") || n.Contains("field") || h.normal.y > 0.75f);
            if (!puffs)
            {
                puffs = new GameObject("puffs").AddComponent<ParticleSystem>(); puffs.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                var main = puffs.main; main.loop = false; main.playOnAwake = false; main.simulationSpace = ParticleSystemSimulationSpace.World; main.maxParticles = 2000; main.gravityModifier = 0.6f;
                var em = puffs.emission; em.enabled = false; var sh = puffs.shape; sh.enabled = false;
                var pr = puffs.GetComponent<ParticleSystemRenderer>(); pr.sharedMaterial = PuffMat(); pr.renderMode = ParticleSystemRenderMode.Billboard;
                puffs.Play();
            }
            var ep = new ParticleSystem.EmitParams(); bool snd = Time.time - missSndT > 0.04f; if (snd) missSndT = Time.time;
            if (snow)
            {
                MissSnow++;
                for (int i = 0; i < 8; i++) { ep.position = h.point + h.normal * 0.03f; ep.velocity = (h.normal + Random.insideUnitSphere * 0.7f).normalized * Random.Range(0.6f, 2.2f); ep.startSize = Random.Range(0.05f, 0.14f); ep.startLifetime = Random.Range(0.35f, 0.7f); ep.startColor = new Color(0.92f, 0.94f, 0.97f, 0.85f); puffs.Emit(ep, 1); }
                if (snd) Snd("bullet_snow", "footstep_snow", h.point, 0.45f, 1f);
            }
            else if (wood)
            {
                MissWood++;
                for (int i = 0; i < 7; i++) { ep.position = h.point + h.normal * 0.02f; ep.velocity = (h.normal + Random.insideUnitSphere * 0.8f).normalized * Random.Range(1.5f, 4f); ep.startSize = Random.Range(0.02f, 0.05f); ep.startLifetime = Random.Range(0.3f, 0.6f); ep.startColor = new Color(0.42f, 0.31f, 0.2f); puffs.Emit(ep, 1); }
                if (snd) Snd("bullet_wood", "fist_thud_wood", h.point, 0.45f, 1f);
            }
            else
            {
                MissHard++; Spark(h.point, h.normal, 6);
                if (snd) Snd("bullet_hit_metal", "bullet_hit", h.point, 0.22f, Random.Range(1.05f, 1.2f));
            }
        }
        // a soft round dot, see-through at its edge (snow puffs and wood chips)
        static Material PuffMat()
        {
            var tex = new Texture2D(32, 32, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++) { float d = new Vector2(x - 15.5f, y - 15.5f).magnitude / 15.5f; tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(1f - d) * Mathf.Clamp01(1f - d))); }
            tex.Apply();
            var m = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")); m.SetTexture("_BaseMap", tex); m.SetColor("_BaseColor", Color.white);
            m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f); m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent; return m;
        }
        void Spark(Vector3 p, Vector3 n, int count)
        {
            var ep = new ParticleSystem.EmitParams();
            for (int i = 0; i < count; i++)
            {
                ep.position = p; ep.velocity = (n.normalized + Random.insideUnitSphere * 0.9f).normalized * Random.Range(3f, 8f);
                ep.startSize = Random.Range(0.02f, 0.045f); ep.startLifetime = Random.Range(0.12f, 0.3f); ep.startColor = new Color(1f, Random.Range(0.6f, 0.9f), 0.35f);
                sparks.Emit(ep, 1);
            }
        }

        // ---------------- the HUD: the lines, the crosshair, the hurt edge, the panel ----------------
        // HUD-1 step 2: for the one HUD
        public string LineNow => Time.time - lineT < 2.5f ? LastLine : "";
        public float ReloadShare => Reloading ? Mathf.Clamp01((Time.time - reloadT) / Mathf.Max(0.01f, Cur.ReloadS)) : -1f;
        GUIStyle line, big, btn, small, tiny, count;
        // GUN-4: the magazine count, big, bottom right: white, orange for the last rounds, red EMPTY; reloading = a bar filling
        void RifleCounter(float w, float h)
        {
            if (count == null) { count = new GUIStyle(GUI.skin.label) { fontSize = 40, fontStyle = FontStyle.Bold, alignment = TextAnchor.LowerRight }; }
            var c0 = GUI.color; var f = Cur; var r = new Rect(w - 430f, h - 222f, 400f, 54f); // above the pack's own bottom-right line
            bool low = f.Mag > 0 && f.Mag <= rifleLowAt;
            count.normal.textColor = Reloading ? new Color(0.75f, 0.75f, 0.72f) : f.Mag == 0 ? new Color(1f, 0.25f, 0.15f) : low ? new Color(1f, 0.62f, 0.15f) : new Color(0.95f, 0.95f, 0.92f);
            count.fontSize = Reloading || f.Mag == 0 ? 30 : 40; GUI.Label(r, Reloading ? "RELOADING" : f.Mag == 0 ? "EMPTY" : $"{f.Mag} / {f.MagSize}", count);
            GUI.Label(new Rect(w - 430f, h - 168f, 400f, 22f), !ammoOn ? "endless" : $"{RifleMags} spare magazines", new GUIStyle(small) { alignment = TextAnchor.MiddleRight });
            if (Reloading) { float k = Mathf.Clamp01((Time.time - reloadT) / Mathf.Max(0.01f, f.ReloadS)); GUI.color = new Color(1f, 1f, 1f, 0.25f); GUI.DrawTexture(new Rect(w - 230f, h - 142f, 200f, 6f), Texture2D.whiteTexture); GUI.color = new Color(1f, 0.85f, 0.45f, 0.95f); GUI.DrawTexture(new Rect(w - 230f, h - 142f, 200f * k, 6f), Texture2D.whiteTexture); }
            GUI.color = c0;
        }
        GE.Survival.Loop.Grid.GridBuild grid;
        void Slide(float x, float y, string label, ref float v, float lo, float hi) { GUI.Label(new Rect(x, y - 2f, 260f, 22f), label, small); v = GUI.HorizontalSlider(new Rect(x, y + 22f, 240f, 16f), v, lo, hi); }
        void OnGUI()
        {
            if (!Ready) return;
            if (line == null)
            {
                line = new GUIStyle(GUI.skin.label) { fontSize = 18, alignment = TextAnchor.MiddleCenter }; line.normal.textColor = new Color(0.92f, 0.92f, 0.9f);
                big = new GUIStyle(line) { fontSize = 22 }; btn = new GUIStyle(GUI.skin.button) { fontSize = 16 }; small = new GUIStyle(line) { fontSize = 14, alignment = TextAnchor.MiddleLeft }; tiny = new GUIStyle(small) { fontSize = 11, alignment = TextAnchor.UpperCenter };
            }
            float w = Screen.width, h = Screen.height;
            float hk = Mathf.Clamp01(1f - (Time.time - hurtT) / 0.5f);
            float fk = Mathf.Clamp01(1f - (Time.time - shakeT) / 0.18f) * shakeK; // own blast: a hot flash over the whole view first
            if (fk > 0f) { var c1 = GUI.color; GUI.color = new Color(1f, 0.55f, 0.25f, 0.3f * fk); GUI.DrawTexture(new Rect(0, 0, w, h), Texture2D.whiteTexture); GUI.color = c1; }
            if (hk > 0f) { var c0 = GUI.color; GUI.color = new Color(0.8f, 0.05f, 0.02f, 0.35f * hk); float e = 60f; GUI.DrawTexture(new Rect(0, 0, w, e), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(0, h - e, w, e), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(0, 0, e, h), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(w - e, 0, e, h), Texture2D.whiteTexture); GUI.color = c0; }
            bool old = !GE.Survival.Core.OldHud.Off;
            if (old && FrameNow != GunFrame.Axe)
            {
                float g = Mathf.Lerp(9f, 5f, aimK), L = 6f; var c = GUI.color; GUI.color = new Color(1f, 1f, 1f, 0.85f);
                GUI.DrawTexture(new Rect(w * 0.5f - g - L, h * 0.5f - 1f, L, 2f), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(w * 0.5f + g, h * 0.5f - 1f, L, 2f), Texture2D.whiteTexture);
                GUI.DrawTexture(new Rect(w * 0.5f - 1f, h * 0.5f - g - L, 2f, L), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(w * 0.5f - 1f, h * 0.5f + g, 2f, L), Texture2D.whiteTexture);
                GUI.color = c;
            }
            string ammo = FrameNow == GunFrame.Axe ? "axe" : Reloading ? $"{CurRow.Name} reloading" : FrameNow == GunFrame.Pistol ? $"pistol {Cur.Mag}/{Cur.MagSize}" : FrameNow == GunFrame.Rifle ? $"rifle {Cur.Mag}/{Cur.MagSize}" : $"launcher {Cur.Mag}/1";
            string carried = !ammoOn ? "endless" : FrameNow == GunFrame.Pistol ? $"{Mags} mags" : FrameNow == GunFrame.Launcher ? $"{Shells} shells" : FrameNow == GunFrame.Rifle ? $"{RifleMags} mags ({RifleRounds} rounds)" : "";
            if (old && FrameNow == GunFrame.Rifle) RifleCounter(w, h);
            if (old || GE.Survival.Core.OldHud.Help) GUI.Label(new Rect(0f, h - (old ? 92f : 150f), w, 26f), $"{ammo}   {carried}   {EffectLine()}   hp {Hp:0}", line);
            if (old || GE.Survival.Core.OldHud.Help) GUI.Label(new Rect(0f, h - (old ? 66f : 174f), w, 24f), $"{(RifleOnly ? "the rifle only (first raid)" : "1 pistol  2 launcher  3 axe  4 rifle   K mods")}   R reload   Alt+M ammo {(ammoOn ? "ON" : "OFF")}   Alt+R rush {(rushOn ? "ON" : "OFF")}", line);
            if (old && Time.time - lineT < 2.5f) GUI.Label(new Rect(0f, h * 0.5f + 40f, w, 28f), LastLine, big);
            if (!PanelOpen) return;
            float pw = 820f, ph = FrameNow == GunFrame.Rifle ? 750f : 650f, x = (w - pw) * 0.5f, y = h * 0.06f;
            GUI.Box(new Rect(x, y, pw, ph), ""); GUI.Box(new Rect(x, y, pw, ph), "");
            GUI.Label(new Rect(x, y + 6f, pw, 26f), $"the {CurRow.Name} ({CurRow.Types.ToString().ToLowerInvariant()}, {TakesLine}): six slots, click one to take its mod out", line);
            for (int i = 0; i < Cur.Slots.Length; i++) if (GUI.Button(new Rect(x + 14f + i * 133f, y + 36f, 127f, 40f), Cur.Slots[i] == GunMod.None ? "-" : Row(Cur.Slots[i]).Name, btn)) UnslotAt(i);
            GUI.Label(new Rect(x, y + 82f, pw, 24f), EffectLine(), line);
            GUI.Label(new Rect(x, y + 108f, pw, 24f), "the mods (click to slot; grey = does not fit this frame)   the sliders set each mod's drawback, live", line);
            for (int j = 0; j < ModRows.Length; j++)
            {
                var r = ModRows[j]; float ry = y + 138f + j * 52f; bool fit = Fits(r.Mod);
                var was = GUI.enabled; GUI.enabled = fit && Stock[r.Mod] > 0;
                if (GUI.Button(new Rect(x + 14f, ry, 170f, 40f), fit ? $"{r.Name} x{Stock[r.Mod]}" : r.Name, btn)) SlotMod(r.Mod);
                GUI.Label(new Rect(x + 14f, ry + 38f, 170f, 14f), KindLine(r.Mod), tiny);
                GUI.enabled = was;
                if (!fit) { GUI.Label(new Rect(x + 190f, ry, 225f, 40f), WhyNot(r.Mod), small); }
                float sx = fit ? x + 190f : x + 420f;
                GUI.Label(new Rect(sx, ry - 2f, 200f, 22f), $"{r.ALabel} {(r.ALabel.EndsWith("x") ? r.A.ToString("0.00") : Pct(r.A))}", small);
                r.A = GUI.HorizontalSlider(new Rect(sx, ry + 22f, 190f, 16f), r.A, r.AMin, r.AMax);
                if (!string.IsNullOrEmpty(r.BLabel) && fit)
                {
                    GUI.Label(new Rect(sx + 210f, ry - 2f, 200f, 22f), $"{r.BLabel} {(r.BLabel.EndsWith("x") ? r.B.ToString("0.00") : Pct(r.B))}", small);
                    r.B = GUI.HorizontalSlider(new Rect(sx + 210f, ry + 22f, 190f, 16f), r.B, r.BMin, r.BMax);
                }
            }
            // GUN-PLAY-3: the playground's handles (the director's balance)
            float py = y + 138f + ModRows.Length * 52f + 6f;
            if (FrameNow == GunFrame.Rifle)
            {
                // GUN-4: the rifle's numbers (placeholders: the Lead's simulator defaults)
                Slide(x + 14f, py, $"rifle damage {rifleDamage:0} a round", ref rifleDamage, 1f, 40f); Slide(x + 284f, py, $"rate {rifleRps:0.0} rounds a second", ref rifleRps, 2f, 20f);
                float mg = rifleMag; Slide(x + 554f, py, $"magazine {rifleMag} rounds", ref mg, 10f, 100f); rifleMag = Mathf.RoundToInt(mg);
                Slide(x + 14f, py + 46f, $"reload {rifleReloadS:0.0} s", ref rifleReloadS, 0.5f, 5f);
                float sp = rifleSpareMax; Slide(x + 284f, py + 46f, $"spare magazines {rifleSpareMax} (carried {rifleMag * (rifleSpareMax + 1)})", ref sp, 0f, 15f); rifleSpareMax = Mathf.RoundToInt(sp);
                Slide(x + 554f, py + 46f, $"spread {rifleSpreadDeg:0.0} deg at rest", ref rifleSpreadDeg, 0f, 5f);
                Slide(x + 14f, py + 92f, $"spread grows {rifleBloomPerShot:0.00} deg a round", ref rifleBloomPerShot, 0f, 1.5f); Slide(x + 284f, py + 92f, $"to at most +{rifleBloomMaxDeg:0.0} deg", ref rifleBloomMaxDeg, 0f, 12f);
                Slide(x + 554f, py + 92f, $"settles {rifleSettleDegPerS:0} deg/s on release", ref rifleSettleDegPerS, 1f, 60f);
                Slide(x + 14f, py + 138f, $"view kick {rifleKickDeg:0.00} deg a round", ref rifleKickDeg, 0f, 3f);
                rifleLoopSound = GUI.Toggle(new Rect(x + 284f, py + 132f, 520f, 22f), rifleLoopSound, " sound: the recorded burst loop + tail (off: one recorded shot a round)", small);
                burstOncePerPull = GUI.Toggle(new Rect(x + 284f, py + 156f, 520f, 22f), burstOncePerPull, " one burst blast per enemy per pull (rule 2; a pull = a round)", small);
                // SWARM-5 (Lead 12-19): the ammo for the siege's end, live: what the box holds now, and what he starts with (it goes in the box)
                var gb = grid ? grid : (grid = FindAnyObjectByType<GE.Survival.Loop.Grid.GridBuild>()); var bx = gb != null && gb.Boxes.Count > 0 ? gb.Boxes[0] : null;
                if (bx != null)
                {
                    float bm = bx.Mags; Slide(x + 14f, py + 184f, $"the ammo box: pistol magazines {bx.Mags}", ref bm, 0f, 40f); bx.Mags = Mathf.RoundToInt(bm);
                    float br = bx.Rifle; Slide(x + 284f, py + 184f, $"the ammo box: rifle magazines {bx.Rifle}", ref br, 0f, 30f); bx.Rifle = Mathf.RoundToInt(br);
                    float bs = bx.Shells; Slide(x + 554f, py + 184f, $"the ammo box: shells {bx.Shells}", ref bs, 0f, 40f); bx.Shells = Mathf.RoundToInt(bs);
                }
                else GUI.Label(new Rect(x + 14f, py + 186f, 780f, 22f), "the ammo box: none set yet (B: build, then a box)", small);
                float ms0 = magsStart; Slide(x + 14f, py + 230f, $"start: pistol magazines {magsStart} (next Play)", ref ms0, 0f, magsMax); magsStart = Mathf.RoundToInt(ms0);
                float rs0 = rifleSpareStart; Slide(x + 284f, py + 230f, $"start: rifle magazines {rifleSpareStart} (next Play)", ref rs0, 0f, rifleSpareMax); rifleSpareStart = Mathf.RoundToInt(rs0);
                float pk = pileKept; Slide(x + 554f, py + 230f, $"the pile keeps {pileKept} magazines", ref pk, 0f, 12f); pileKept = Mathf.RoundToInt(pk);
                GUI.Label(new Rect(x, y + ph - 30f, pw, 26f), "each frame keeps its own slots: 1 / 2 / 3 / 4 switch (K closes)", line);
                return;
            }
            Slide(x + 14f, py, $"axe reach {axeReachM:0.0} m", ref axeReachM, 1.5f, 5f); Slide(x + 284f, py, $"axe swing {axeSwingS:0.00} s (hit at {axeSwingS * 0.7f:0.00})", ref axeSwingS, 0.4f, 2.5f);
            Slide(x + 554f, py, $"rush speed {rushMs:0.0} m/s (run 4.8)", ref rushMs, 1f, 6f);
            float cnt = rushers; Slide(x + 14f, py + 46f, $"rush count {rushers}", ref cnt, 1f, 40f); rushers = Mathf.RoundToInt(cnt);
            Slide(x + 284f, py + 46f, $"gap between rushes {rushGapS:0} s", ref rushGapS, 1f, 30f);
            Slide(x + 554f, py + 46f, $"your own blast hurts you {Pct(selfX)}", ref selfX, 0f, 1f); // GUN-3: default half
            burstOncePerPull = GUI.Toggle(new Rect(x + 14f, py + 92f, 520f, 22f), burstOncePerPull, " one burst blast per enemy per pull (rule 2)", small);
            GUI.Label(new Rect(x, y + ph - 30f, pw, 26f), "each frame keeps its own slots: 1 / 2 / 3 / 4 switch (K closes)", line);
        }
    }
}
