using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop.GunPlay;
using GE.Survival.One;
using GE.Survival.Swarm;
using GE.Survival.World;
using UnityEngine;

namespace GE.Survival.Loop.IcePlay
{
    // ENV-1 (SYS-ENV-1 section 3): the ice's rules. Kilos it holds = strength x cm x cm. Everything on one round patch adds up.
    //   under 90% of what it holds: silent. 90 to 100%: it creaks, thin lines at the feet. Over 100%: a loud crack, white lines run out;
    //   breakS later it goes, unless the load came down first (he stepped back). A landing counts double, and a landing that cracks it
    //   cannot be taken back: it goes breakS later where he landed, with or without him.
    //   A hole opens under everything that stood on the patch. He drops in and is wet (the game's own rule; it never kills him itself).
    //   Small machines die in open water and never step into it; a breaker only wades slowly.
    //   A blast or the axe opens ice at once. A fire thins it: dark pool, hiss and steam, then the wood drops in.
    [DefaultExecutionOrder(60)]
    public sealed class IceField : MonoBehaviour
    {
        public static IceField I { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { I = null; } // TWO-PLAYS

        public enum Body { Him, Machine, Breaker, Sled, Crawler, Wood }
        public struct Load { public Vector3 P; public float Kg; public Body B; }
        public sealed class Patch { public Vector3 P, Drawn; public float Share, Kg, Holds, Cm, CrackT, CreakAt, SeenT; public bool Latched, Cracked, Creaked; public readonly List<Load> On = new List<Load>(); }
        public sealed class Block { public Transform T; public float Kg; public Body B; public Vector3 Dir; public float Left; public bool Sunk; }
        public sealed class Melt { public Vector3 At; public float Cm0, Gone, R, Kw, SeenT, Hiss; public GameObject Pool; public int Stage; }

        IceHost host; GroundData g; SwarmRig swarm; WoodFireRig fire; Dig2Rig dig; public IceLook Look { get; private set; }
        public IceSettings S => host ? host.S : null; public bool Ready => Look != null;
        public readonly List<Load> Loads = new List<Load>(); public readonly List<Patch> Patches = new List<Patch>(); public readonly List<Block> Blocks = new List<Block>(); public readonly List<Melt> Melts = new List<Melt>();
        readonly List<int> wet = new List<int>();
        // read-outs (the panel, the gate)
        public int Creaks { get; private set; } public int Cracks { get; private set; } public int Breaks { get; private set; } public int Holes { get; private set; } public int Drowned { get; private set; } public int Landings { get; private set; } public int AxeHoles { get; private set; } public int BlastHoles { get; private set; }
        public string Why { get; private set; } = "";      // why the last hole opened, in words
        public float UnderShare { get; private set; } public float UnderCm { get; private set; } public float UnderKg { get; private set; } public float UnderHolds { get; private set; } // at his feet now
        public float Ms { get; private set; }

        // the same three calls, timed: they are the part of a slow frame no other clock sees
        readonly System.Diagnostics.Stopwatch part = new System.Diagnostics.Stopwatch(); float webMs, hearMs, noteMs; public int Slow { get; private set; }
        void Hear(string id, Vector3 at, float vol, float pitch) { part.Restart(); Sfx.Play(id, at, vol, pitch); hearMs += (float)part.Elapsed.TotalMilliseconds; }
        void Web(Vector3 at, bool small, float reach) { part.Restart(); Look.Crack(at, small, reach); webMs += (float)part.Elapsed.TotalMilliseconds; }
        void Note(string l) { part.Restart(); Debug.Log(l); noteMs += (float)part.Elapsed.TotalMilliseconds; }
        public float WorstMs; public string WorstNote { get; private set; } = ""; float paintMs, groundMs, slabMs; // the slowest frame so far, by part (set WorstMs to 0 to start again)

        void Awake() => I = this;
        void OnDestroy() { if (I == this) I = null; LoopGun.Blasted -= Blast; if (dig && dig.IceHit == Axe) dig.IceHit = null; if (swarm && swarm.Blocked == WaterCell) swarm.Blocked = null; Look?.Close(); }

        void Update()
        {
            if (!host) { host = FindAnyObjectByType<IceHost>(); return; }
            if (!host.Ready || !host.Player) return;
            if (g == null)
            {
                g = host.Ground; Look = new IceLook(g, host.transform); LoopGun.Blasted += Blast;
                foreach (var id in new[] { "wood_crack", "ice_crack_big", "log_drop_snow" }) Sfx.Play(id, IceHost.Camp, 0f); // read from the disk now, silent: the first crack of a Play took 5 to 8 ms
                for (int n = 0; n < g.Nx * g.Nz; n++) if (g.HasWater(n % g.Nx, n / g.Nx)) wet.Add(n);
            }
            if (!fire) fire = FindAnyObjectByType<WoodFireRig>();
            if (!dig) dig = FindAnyObjectByType<Dig2Rig>(); if (dig && dig.IceHit != Axe) dig.IceHit = Axe;
            if (!swarm && SwarmRig.I) { swarm = SwarmRig.I; swarm.SetSite(Vector3.zero); swarm.Blocked = WaterCell; }
            var sw = System.Diagnostics.Stopwatch.StartNew(); float dt = Mathf.Min(0.1f, Time.deltaTime);
            host.Player.Settings.wetChillC = S.wetChillC;
            paintMs = groundMs = slabMs = webMs = hearMs = noteMs = 0f; double T() => sw.Elapsed.TotalMilliseconds;
            Bare(); double a = T();
            Gather(); double b = T();
            Step(dt);
            Landing(dt); double c = T();
            Swim(); double d = T();
            Out(dt);
            Drive(dt);
            if (S.fireThins) Thin(dt);
            Night(); double e = T();
            Look.Tick();
            Ms = (float)T();
            if (Ms > 5f) Slow++;
            if (Ms > 5f || Ms > WorstMs) { string l = $"{Ms:0.0} ms: snow off {a:0.0}, weighing {b - a:0.0}, cracks and holes {c - b:0.0} (all holes: picture {paintMs:0.0}, the swarm's ground {groundMs:0.0}, slabs {slabMs:0.0}), drowned {d - c:0.0}, climb/blocks/fire {e - d:0.0}, picture to the card {Look.UploadMs:0.0}, lines {Look.GrowMs:0.0}; in those: new crack lines {webMs:0.0}, sounds {hearMs:0.0}, log lines {noteMs:0.0}"; if (Ms > WorstMs) { WorstMs = Ms; WorstNote = l; } if (Ms > 5f && Slow <= 30) Debug.Log("ICE slow " + l); }
        }

        // ---------------- the ground ----------------
        bool IceUnder(Vector3 p, out float cm)
        {
            cm = 0f; if (!g.Contains(p.x, p.z)) return false; g.Nearest(p.x, p.z, out int i, out int j); if (!g.HasWater(i, j)) return false;
            float t = g.IceAt(i, j); if (t < GroundData.MinWalkIce) return false; cm = t * 100f; return true;
        }
        public bool Open(Vector3 p) { if (!g.Contains(p.x, p.z)) return false; g.Nearest(p.x, p.z, out int i, out int j); return g.WaterDepthAt(i, j) > 0.05f; }
        // the swarm's 1 m cell has open water in it (its nine grid points): closed to the small ones
        bool WaterCell(float x, float z)
        {
            for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) if (Open(new Vector3(x + a * 0.5f, 0f, z + b * 0.5f))) return true;
            return false;
        }
        public float Holds(float cm) => S.strength * cm * cm;
        // the wind keeps this ice bare (snow on it would hide the cracks and count as ground to his feet)
        float bareT;
        void Bare()
        {
            if (Time.time < bareT) return; bareT = Time.time + 0.5f; float most = 0f;
            foreach (int n in wet) { float s = g.LooseLayer[n] + g.PackedLayer[n]; if (s <= 0f) continue; most = Mathf.Max(most, s); g.AddSnowQuiet(n % g.Nx, n / g.Nx, -s); }
            if (most > 0.01f) g.MarkSnowChanged(0, 0, g.Nx - 1, g.Nz - 1);
        }

        // ---------------- who stands on the ice ----------------
        public float HisKg => S.emptyKg + Mathf.Clamp01(S.packFill / 500f) * S.fullPackKg + host.Player.CarriedKg;
        void Gather()
        {
            Loads.Clear(); var pl = host.Player; var me = pl.transform.position;
            if (pl.Grounded || air < 0.12f) Put(me, HisKg, Body.Him);
            if (swarm) for (int k = 0; k < swarm.Count; k++) if (swarm.IsAlive(k)) Put(swarm.Pos[k], S.machineKg, Body.Machine);
            foreach (var b in SwarmBreaker.All) if (b && b.Now != SwarmBreaker.State.Dead) Put(b.transform.position, S.breakerKg, Body.Breaker);
            foreach (var b in Blocks) if (!b.Sunk) Put(b.T.position, b.Kg, b.B);
            if (fire && fire.W != null) foreach (var p in fire.W.Pieces) if (!p.Held && !p.Carried && p.Kg > 2f) Put(p.Mid, p.Kg, Body.Wood);
        }
        void Put(Vector3 p, float kg, Body b) { if (IceUnder(p, out _)) Loads.Add(new Load { P = p, Kg = kg, B = b }); }
        // everything within half a patch of c: what it weighs against what the ice under it holds (each body asks the ice it stands on)
        float Share(Vector3 c, List<Load> all, out float kg, out float holds, List<Load> on = null)
        {
            kg = 0f; holds = 0f; float r2 = S.patchM * S.patchM * 0.25f; on?.Clear();
            foreach (var l in all) { float dx = l.P.x - c.x, dz = l.P.z - c.z; if (dx * dx + dz * dz > r2 || !IceUnder(l.P, out float cm)) continue; kg += l.Kg; holds += l.Kg * Holds(cm); on?.Add(l); }
            if (kg <= 0f) return 0f; holds /= kg; return kg / holds;
        }
        readonly List<Load> left = new List<Load>(); readonly List<Load> on = new List<Load>();
        void Step(float dt)
        {
            var me = host.Player.transform.position; UnderShare = Share(me, Loads, out float uk, out float uh); UnderKg = uk; UnderHolds = uh; UnderCm = IceUnder(me, out float ucm) ? ucm : 0f;
            foreach (var p in Patches) p.Share = 0f;
            left.Clear(); left.AddRange(Loads);
            for (int round = 0; round < 8 && left.Count > 0; round++)
            {
                float best = 0f; Vector3 at = default;
                foreach (var l in left)
                {
                    float s = Share(l.P, left, out _, out _); if (s > best) { best = s; at = l.P; }
                }
                Share(at, left, out _, out _, on); var mid = Vector3.zero; float w = 0f; foreach (var l in on) { mid += l.P * l.Kg; w += l.Kg; }
                if (w > 0f) { mid /= w; float s = Share(mid, left, out _, out _); if (s >= best) { best = s; at = mid; } } // the middle of them may hold more of them
                if (best < S.creakFrom) break;
                float sh = Share(at, left, out float kg, out float holds, on); if (on.Count == 0) break;
                Patch p = null; float bd = S.patchM * S.patchM * 0.36f; foreach (var q in Patches) { if (q.Share > 0f || q.Latched) continue; float d = (q.P - at).sqrMagnitude; if (d < bd) { bd = d; p = q; } }
                if (p == null) Patches.Add(p = new Patch { Drawn = new Vector3(1e6f, 0f, 0f) });
                p.P = at; p.Share = sh; p.Kg = kg; p.Holds = holds; p.Cm = Mathf.Sqrt(holds / Mathf.Max(0.01f, S.strength)); p.SeenT = Time.time; p.On.Clear(); p.On.AddRange(on);
                foreach (var l in on) left.Remove(l);
            }
            for (int i = Patches.Count - 1; i >= 0; i--)
            {
                var p = Patches[i]; bool over = p.Latched || p.Share > 1f;
                if (over)
                {
                    if (!p.Cracked) { p.Cracked = true; Cracks++; p.Drawn = p.P; Hear("ice_crack_big", p.P, 1f, 1.2f); Web(p.P, false, S.patchM * 0.6f); }
                    else if ((p.P - p.Drawn).sqrMagnitude > 1.3f * 1.3f) { p.Drawn = p.P; Hear("ice_crack_big", p.P, 0.7f, 1.4f); Web(p.P, false, S.patchM * 0.42f); } // the load walks on: the cracks run with it
                    p.CrackT += dt; if (p.CrackT >= S.breakS) { Patches.RemoveAt(i); Break(p); continue; }
                }
                else
                {
                    p.CrackT = Mathf.Max(0f, p.CrackT - dt * 0.5f); if (p.CrackT <= 0f) p.Cracked = false;
                    if (p.Share >= S.creakFrom && Time.time >= p.CreakAt)
                    {
                        float k = Mathf.InverseLerp(S.creakFrom, 1f, p.Share); p.CreakAt = Time.time + Mathf.Lerp(1.7f, 0.8f, k); Creaks++; Hear("wood_crack", p.P, 0.55f + 0.35f * k, Mathf.Lerp(0.42f, 0.55f, k)); // a stand-in: a slow, low crack
                        if ((p.P - p.Drawn).sqrMagnitude > 0.8f * 0.8f) { p.Drawn = p.P; foreach (var l in p.On) if (l.B == Body.Him || p.On.Count == 1 || Random.value < 0.35f) Web(l.P, true, l.B == Body.Him ? 2.4f : l.B == Body.Machine ? 1.3f : 2.8f); }
                        else Look.Flash(p.P, S.patchM * 0.5f); // it creaks on under the same feet: the lines there flash again
                    }
                    if (Time.time - p.SeenT > 4f) Patches.RemoveAt(i);
                }
            }
        }

        // ---------------- a landing ----------------
        float air, top; bool wasUp;
        void Landing(float dt)
        {
            var pl = host.Player; float y = pl.transform.position.y;
            if (!pl.Grounded) { if (!wasUp) top = y; wasUp = true; air += dt; top = Mathf.Max(top, y); return; }
            bool land = wasUp && air > 0.12f && top - y > 0.2f; wasUp = false; air = 0f; if (!land) return;
            var me = pl.transform.position; if (!IceUnder(me, out float cm)) return; Landings++;
            float s = Share(me, Loads, out float kg, out float holds); if (kg <= 0f) { kg = HisKg; holds = Holds(cm); }
            kg += HisKg * (S.landX - 1f); s = kg / holds; if (s < S.creakFrom) return;
            var p = new Patch { P = me, Drawn = new Vector3(1e6f, 0f, 0f), Share = s, Kg = kg, Holds = holds, Cm = cm, SeenT = Time.time, Latched = s > 1f }; p.On.Add(new Load { P = me, Kg = kg, B = Body.Him }); Patches.Add(p);
        }

        // ---------------- a hole ----------------
        static float Wide(Body b) => b == Body.Crawler ? 2.8f : b == Body.Breaker ? 2.2f : b == Body.Sled ? 1.5f : b == Body.Him ? 1.2f : b == Body.Machine ? 0.95f : 0.6f;
        readonly List<Vector3> discs = new List<Vector3>(); // x, z = the middle; y = the radius
        void Break(Patch p)
        {
            Breaks++; discs.Clear(); foreach (var l in p.On) discs.Add(new Vector3(l.P.x, Wide(l.B), l.P.z));
            int m = 0; foreach (var l in p.On) if (l.B == Body.Machine) m++;
            Hole(discs, $"{p.Kg:0} kg on {p.Cm:0.0} cm of ice that holds {p.Holds:0} ({(p.Latched ? "a landing" : p.On.Count == 1 ? Name(p.On[0].B) : m > 0 ? $"{m} machines and {p.On.Count - m} more" : $"{p.On.Count} bodies")})");
        }
        public static string Name(Body b) => b == Body.Him ? "he" : b == Body.Machine ? "a small machine" : b == Body.Breaker ? "a breaker" : b == Body.Sled ? "the sled block" : b == Body.Crawler ? "the crawler block" : "wood";
        // open the ice in these discs; returns the grid points opened
        public int Hole(List<Vector3> ds, string why)
        {
            int i0 = int.MaxValue, j0 = int.MaxValue, i1 = -1, j1 = -1, n = 0; float thick = 0f; var mid = Vector3.zero;
            foreach (var d in ds)
            {
                int a0 = Mathf.CeilToInt((d.x - d.y - g.Origin.x) / g.Cell), a1 = Mathf.FloorToInt((d.x + d.y - g.Origin.x) / g.Cell), b0 = Mathf.CeilToInt((d.z - d.y - g.Origin.y) / g.Cell), b1 = Mathf.FloorToInt((d.z + d.y - g.Origin.y) / g.Cell);
                for (int j = Mathf.Max(0, b0); j <= Mathf.Min(g.Nz - 1, b1); j++) for (int i = Mathf.Max(0, a0); i <= Mathf.Min(g.Nx - 1, a1); i++)
                    {
                        float dx = g.Origin.x + i * g.Cell - d.x, dz = g.Origin.y + j * g.Cell - d.z; if (dx * dx + dz * dz > d.y * d.y || !g.HasWater(i, j)) continue; float t = g.IceAt(i, j); if (t < GroundData.MinWalkIce) continue;
                        thick = Mathf.Max(thick, t); g.ChangeIce(i, j, -t); hurt.Add(j * g.Nx + i); n++; i0 = Mathf.Min(i0, i); j0 = Mathf.Min(j0, j); i1 = Mathf.Max(i1, i); j1 = Mathf.Max(j1, j); mid += new Vector3(dx + d.x, 0f, dz + d.z);
                    }
            }
            if (n == 0) return 0; mid /= n; mid.y = IceHost.Level; Holes++; Why = why;
            Changed(i0, j0, i1, j1); var sw = System.Diagnostics.Stopwatch.StartNew(); Look.Cut(); Look.Slabs(ds, thick); slabMs += (float)sw.Elapsed.TotalMilliseconds;
            Hear("ice_crack_big", mid, 1f, 0.78f); Hear("log_drop_snow", mid, 0.8f, 0.7f); // stand-ins: the break and the splash
            Note($"ICE a hole of {n * g.Cell * g.Cell:0.0} m2 at {mid.x:0.0},{mid.z:0.0}: {why}"); return n;
        }
        // the ice here changed: the picture, and the swarm's ground (it must see that the way is gone)
        void Changed(int i0, int j0, int i1, int j1)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew(); Look.Paint(i0, j0, i1, j1); paintMs += (float)sw.Elapsed.TotalMilliseconds; sw.Restart();
            if (swarm) swarm.ReadGround(new Vector2(g.Origin.x + (i0 - 1) * g.Cell, g.Origin.y + (j0 - 1) * g.Cell), new Vector2(g.Origin.x + (i1 + 1) * g.Cell, g.Origin.y + (j1 + 1) * g.Cell));
            groundMs += (float)sw.Elapsed.TotalMilliseconds;
        }
        readonly List<Vector3> one = new List<Vector3>();
        public int ShovelHoles { get; private set; }
        void Blast(Vector3 p, float r)
        {
            if (g == null || Mathf.Abs(p.y - IceHost.Level) > r) return; one.Clear(); one.Add(new Vector3(p.x, r * S.blastShare, p.z)); if (Hole(one, "a blast") > 0) { BlastHoles++; }
        }
        // the axe's or the shovel's hit point (Dig2Rig.IceHit): true = it was ice
        bool Axe(Vector3 p)
        {
            if (g == null || Mathf.Abs(p.y - IceHost.Level) > 0.35f || !IceUnder(p, out _)) return false; one.Clear(); one.Add(new Vector3(p.x, S.axeHoleM * 0.5f, p.z)); bool sh = dig && dig.Tool == Dig2Tool.Shovel; if (Hole(one, sh ? "his shovel" : "his axe") > 0) { if (sh) ShovelHoles++; else AxeHoles++; } return true;
        }
        public void NewIce()
        {
            hurt.Clear(); toFreeze.Clear(); owed = 0f; host.Refreeze(); Patches.Clear(); Look.ClearAll(); foreach (var m in Melts) if (m.Pool) Destroy(m.Pool); Melts.Clear(); Changed(0, 0, g.Nx - 1, g.Nz - 1);
        }

        // ---------------- a hole freezes over again (SYS-ENV-1 section 3, rule 6) ----------------
        // At night only: skinCm after one night, as thick as before after fullNights. The thickness itself is all it needs to know, so the
        // save's own ice number is enough to go on from. Nights come from the clock, so a jump of the clock counts too.
        readonly HashSet<int> hurt = new HashSet<int>();                                        // the grid points thinner than they were made
        readonly Queue<(List<int> n, float nights)> toFreeze = new Queue<(List<int>, float)>(); // one 8 m square a frame
        OneRig oneRig; float clockT = -1f, owed; public int Hurt => hurt.Count; public int FrozenOver { get; private set; } // points that carry again
        // ice of now cm that was full cm, after so many nights
        public static float Regrown(IceSettings s, float now, float full, float nights)
        {
            float skin = Mathf.Min(s.skinCm + 0.01f, full); // a hair over: 5 cm must count as ice
            if (now < skin) { float rate = (s.skinCm + 0.01f) * 1.002f, need = (skin - now) / rate; if (nights < need) return now + rate * nights; nights -= need; now = skin; }
            return Mathf.Min(full, now + Mathf.Max(0f, full - s.skinCm) / Mathf.Max(0.05f, s.fullNights - 1f) * nights);
        }
        // how much of the night is behind at this time of the clock, 0 to 1
        static float NightGone(DayClockSettings s, float t) => Mathf.Clamp01((t - DayClock.DayS(s)) / DayClock.NightS(s));
        void Night()
        {
            if (!oneRig) oneRig = FindAnyObjectByType<OneRig>(); var c = oneRig ? oneRig.Clock : null; if (c == null) return;
            float t = c.T; if (clockT >= 0f && t != clockT) owed += Mathf.Max(0f, NightGone(c.S, t) - NightGone(c.S, clockT) + (t < clockT ? 1f : 0f)); clockT = t;
            if (!S.holesFreeze || hurt.Count == 0) owed = 0f;
            float gone = NightGone(c.S, t); if (owed >= 0.1f || owed > 0f && (gone <= 0f || gone >= 1f)) { Freeze(owed); owed = 0f; } // ten steps a night, and the rest at dawn
            if (toFreeze.Count > 0) { var (n, k) = toFreeze.Dequeue(); FreezeSquare(n, k); }
        }
        // so many nights pass for every hole
        public void Freeze(float nights)
        {
            for (int i = Melts.Count - 1; i >= 0; i--) { var m = Melts[i]; if (m.Stage < 3 && !Burning(m)) { if (m.Pool) Destroy(m.Pool); Melts.RemoveAt(i); } } // a dead fire's pool freezes; a new fire there starts from the ice it finds
            var sq = new Dictionary<int, List<int>>(); int per = Mathf.Max(1, Mathf.RoundToInt(8f / g.Cell));
            foreach (int n in hurt) { int k = n / g.Nx / per * 4096 + n % g.Nx / per; if (!sq.TryGetValue(k, out var l)) sq[k] = l = new List<int>(); l.Add(n); }
            foreach (var l in sq.Values) toFreeze.Enqueue((l, nights));
        }
        static bool Burning(Melt m) => Time.time - m.SeenT < 5f;
        void FreezeSquare(List<int> pts, float nights)
        {
            int i0 = int.MaxValue, j0 = int.MaxValue, i1 = -1, j1 = -1;
            foreach (int n in pts)
            {
                if (!hurt.Contains(n)) continue; int i = n % g.Nx, j = n / g.Nx; float less = -g.EditAt(i, j).Ice; if (less <= 1e-5f) { hurt.Remove(n); continue; }
                var p = new Vector3(g.Origin.x + i * g.Cell, 0f, g.Origin.y + j * g.Cell); bool warm = false; foreach (var m in Melts) if (m.Stage < 3 && Burning(m) && Flat2(m.At, p) < (m.R + 0.5f) * (m.R + 0.5f)) { warm = true; break; } if (warm) continue;
                float now = g.IceAt(i, j) * 100f, full = now + less * 100f, to = Regrown(S, now, full, nights); bool closes = now * 0.01f < GroundData.MinWalkIce && to * 0.01f >= GroundData.MinWalkIce;
                if (closes && Kept(p)) { to = Mathf.Max(now, 4.9f); closes = false; }
                g.ChangeIce(i, j, to >= full - 0.001f ? less : (to - now) * 0.01f); if (to >= full - 0.001f) hurt.Remove(n);
                if (closes) FrozenOver++; if (to * 0.01f >= GroundData.MinWalkIce) { i0 = Mathf.Min(i0, i); j0 = Mathf.Min(j0, j); i1 = Mathf.Max(i1, i); j1 = Mathf.Max(j1, j); }
            }
            if (i1 >= 0) Changed(i0, j0, i1, j1);
        }
        static float Flat2(Vector3 a, Vector3 b) { float x = a.x - b.x, z = a.z - b.z; return x * x + z * z; }
        // the water stays open round anyone who stands in it: nobody is ever shut in under the ice
        bool Kept(Vector3 p)
        {
            var pl = host.Player; if (Open(pl.transform.position) && Flat2(pl.transform.position, p) < 2.5f * 2.5f) return true;
            foreach (var b in SwarmBreaker.All) if (b && b.Now != SwarmBreaker.State.Dead && Open(b.transform.position) && Flat2(b.transform.position, p) < 9f) return true;
            foreach (var b in Blocks) if (b.Sunk && Flat2(b.T.position, p) < 9f) return true;
            return false;
        }

        // ---------------- the holes in the save ----------------
        // the world's own save format (WorldSave), which already carries the ice change of a point
        public WorldSave.Data Capture()
        {
            if (owed > 0f) { Freeze(owed); owed = 0f; } // the part of the night not yet given to the ice (up to a tenth) goes in first, or the load would lose it
            while (toFreeze.Count > 0) { var (n, k) = toFreeze.Dequeue(); FreezeSquare(n, k); }
            var d = new WorldSave.Data { Cell = g.Cell, Player = host.Player.transform.position };
            foreach (int n in hurt) { float e = g.EditAt(n % g.Nx, n / g.Nx).Ice; if (e != 0f) d.Edits.Add(new WorldSave.Edit { Gx = n % g.Nx, Gz = n / g.Nx, Value = new CellEdit { Ice = e } }); }
            return d;
        }
        public void Restore(WorldSave.Data d)
        {
            NewIce(); clockT = -1f; foreach (var e in d.Edits) { if (!g.InRange(e.Gx, e.Gz) || !g.HasWater(e.Gx, e.Gz)) continue; g.ChangeIce(e.Gx, e.Gz, e.Value.Ice); hurt.Add(e.Gz * g.Nx + e.Gx); }
            Changed(0, 0, g.Nx - 1, g.Nz - 1);
        }
        public static string SavePath => WorldSave.PathFor("iceplay");
        public int SaveHoles() { var d = Capture(); WorldSave.Write(SavePath, d); return d.Edits.Count; }
        public int LoadHoles() { if (!WorldSave.TryRead(SavePath, out var d)) return -1; Restore(d); return d.Edits.Count; }

        // ---------------- in the water ----------------
        void Swim()
        {
            if (!swarm) return; int now = 0;
            for (int k = 0; k < swarm.Count; k++)
            {
                if (!swarm.IsAlive(k)) continue; var p = swarm.Pos[k]; if (!Open(p) && !(p.y < IceHost.Level - 0.15f && IceUnder(p, out _))) continue; // in the water, or down the broken edge of a hole
                float yw = swarm.Yaw(k); swarm.Kill(k); Drowned++; Look.Drowned(p, yw);
                if (now++ < 3) Hear("log_drop_snow", new Vector3(p.x, IceHost.Level, p.z), 0.6f, 1.1f);
            }
            if (now > 0) Note($"ICE {now} small machines fell in and went dark ({Drowned} so far)");
        }

        // he pulls himself out: he pushes toward the ice (or the bank) for a moment and climbs it, no key to find. The body's own climb;
        // its own Space climb misses the 0.6 m river's edge from some sides (the ground there is a 48 degree ramp: no face, too steep to walk)
        float pushT; GE.Survival.Move.MoveAct act; public int ClimbedOut { get; private set; } public string OutNote { get; private set; } = ""; // why the last push found no edge (gate)
        void Out(float dt)
        {
            var pl = host.Player; var me = pl.transform.position; if (!act) act = pl.GetComponent<GE.Survival.Move.MoveAct>();
            if (!act || act.Now != GE.Survival.Move.MoveAct.Act.None || !pl.Grounded || pl.WaterHere < 0.3f || pl.Move.sqrMagnitude < 0.04f) { pushT = 0f; OutNote = $"not pushing: act {(act ? act.Now.ToString() : "none")}, grounded {pl.Grounded}, water {pl.WaterHere:0.00}, move {pl.Move}"; return; }
            OutNote = "no ice within 1.6 m";
            var d = Quaternion.Euler(0f, host.Camera.Yaw, 0f) * new Vector3(pl.Move.x, 0f, pl.Move.y).normalized;
            for (float r = 0.3f; r <= 1.6f; r += 0.1f)
            {
                var q = me + d * r; if (!g.Contains(q.x, q.z) || Open(q) || g.SurfaceHeight(q.x, q.z) < IceHost.Level - 0.08f) continue;
                var top = me + d * (r + 0.3f); if (Open(top)) { OutNote = $"a scrap at {r:0.0} m, water behind it"; continue; } top.y = g.SurfaceHeight(top.x, top.z); float rise = top.y - me.y; if (rise < 0.2f || rise > 1.3f) { OutNote = $"the edge at {r:0.0} m rises {rise:0.00} m"; continue; }
                pushT += dt; if (pushT > 0.35f) { pushT = 0f; int n = act.Climbs; act.Climb(top, rise); if (act.Climbs > n) ClimbedOut++; else OutNote = "the body refused the climb (stamina)"; } return;
            }
            pushT = 0f;
        }

        // ---------------- the weight blocks: stand-ins for the sled and the crawler ----------------
        public Block AddBlock(Body b, Vector3 at, Vector3 dir, float run)
        {
            bool c = b == Body.Crawler; var t = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; t.name = Name(b); t.SetParent(transform, false); t.localScale = c ? new Vector3(2.6f, 2f, 4.6f) : new Vector3(1f, 0.7f, 2.4f);
            dir.y = 0f; dir.Normalize(); t.rotation = Quaternion.LookRotation(dir); var bl = new Block { T = t, Kg = c ? S.crawlerKg : S.sledKg, B = b, Dir = dir, Left = run }; t.position = at; Blocks.Add(bl); Seat(bl); return bl;
        }
        void Seat(Block b) { var p = b.T.position; p.y = g.SurfaceHeight(p.x, p.z) + b.T.localScale.y * 0.5f + 0.02f; b.T.position = p; }
        void Drive(float dt)
        {
            foreach (var b in Blocks)
            {
                bool wetNow = Open(b.T.position); if (wetNow && !b.Sunk) { b.Sunk = true; Hear("log_drop_snow", b.T.position, 1f, 0.6f); } if (!wetNow) b.Sunk = false;
                if (b.Left > 0f && !(wetNow && b.B == Body.Sled)) { float v = wetNow ? 0.8f : b.B == Body.Sled ? 5f : 2.5f, m = Mathf.Min(b.Left, v * dt); var q = b.T.position + b.Dir * m; if (g.Contains(q.x, q.z)) { b.T.position = q; b.Left -= m; } else b.Left = 0f; } // the sled stops in water; the crawler wades out slowly
                var p = b.T.position; float want = g.SurfaceHeight(p.x, p.z) + b.T.localScale.y * 0.5f + 0.02f; p.y = Mathf.MoveTowards(p.y, want, dt * 3f); b.T.position = p;
            }
        }
        public void ClearBlocks() { foreach (var b in Blocks) if (b.T) Destroy(b.T.gameObject); Blocks.Clear(); }

        // ---------------- a fire on the ice ----------------
        void Thin(float dt)
        {
            if (!fire || fire.W == null) return;
            foreach (var gr in fire.W.Groups)
            {
                if (gr.Held || gr.Kw < 1f || gr.At.y > IceHost.Level + 1.2f) continue; Melt m = null; foreach (var q in Melts) if (q.Stage < 3 && (q.At - gr.At).sqrMagnitude < 1.4f * 1.4f) { m = q; break; }
                if (m == null) { if (!IceUnder(gr.At, out float cm)) continue; Melts.Add(m = new Melt { At = gr.At, Cm0 = cm, R = Mathf.Clamp(gr.Radius + 0.35f, 0.8f, 1.6f) }); }
                m.R = Mathf.Max(m.R, Mathf.Clamp(gr.Radius + 0.35f, 0.8f, 1.6f)); m.Kw = gr.Kw; m.SeenT = Time.time;
                m.Gone += Mathf.Clamp(gr.Kw / Mathf.Max(1f, S.campKw), 0f, S.bigX) * S.cmPerMin * S.fireSpeed * dt / 60f;
            }
            foreach (var m in Melts)
            {
                if (m.Stage >= 3) continue; float leftShare = 1f - m.Gone / Mathf.Max(0.1f, m.Cm0); int st = leftShare <= 0f ? 3 : leftShare <= 1f / 3f ? 2 : leftShare <= 2f / 3f ? 1 : 0;
                if (st != m.Stage) { m.Stage = st; Note($"ICE a fire on the ice: {(st == 1 ? "the dark pool" : st == 2 ? "hiss and steam" : "through: the wood drops in")}, {Mathf.Max(0f, m.Cm0 - m.Gone):0.0} of {m.Cm0:0} cm left, {m.Kw:0} kW"); if (st == 3) { Through(m); continue; } }
                Shave(m, leftShare);
                if (st >= 1)
                {
                    if (!m.Pool) m.Pool = Look.Pool(); float r = m.R * Mathf.Lerp(0.45f, 1.25f, Mathf.InverseLerp(2f / 3f, 0.1f, leftShare)); m.Pool.transform.position = new Vector3(m.At.x, IceHost.Level + 0.016f, m.At.z); m.Pool.transform.localScale = new Vector3(r, 1f, r);
                }
                if (st == 2 && Time.time - m.SeenT < 1f) Soak(m, Mathf.Lerp(0.07f, 0.16f, Mathf.InverseLerp(1f / 3f, 0f, leftShare)), dt); // its lowest wood stands in the pool: it steams and hisses (the fire's own look), the flame is lower
            }
        }
        // the real ice under it, in steps of a centimetre (what it holds goes down with it)
        void Shave(Melt m, float leftShare)
        {
            int k = Mathf.CeilToInt(m.R / g.Cell); g.Nearest(m.At.x, m.At.z, out int ci, out int cj); int n = 0;
            for (int j = cj - k; j <= cj + k; j++) for (int i = ci - k; i <= ci + k; i++)
                {
                    if (!g.InRange(i, j) || !g.HasWater(i, j)) continue; float dx = g.Origin.x + i * g.Cell - m.At.x, dz = g.Origin.y + j * g.Cell - m.At.z; if (dx * dx + dz * dz > m.R * m.R) continue;
                    float want = Mathf.Max(0.052f, m.Cm0 * 0.01f * leftShare), t = g.IceAt(i, j); if (t < GroundData.MinWalkIce || t - want < 0.01f && !(leftShare < 0.4f && t - want > 0.004f)) continue; g.ChangeIce(i, j, want - t); hurt.Add(j * g.Nx + i); n++; // it carries the fire until it is through: the warning keeps its time
                }
            if (n > 0) Look.Paint(ci - k, cj - k, ci + k, cj + k);
        }
        void Soak(Melt m, float to, float dt)
        {
            foreach (var p in fire.W.Pieces)
            {
                if (p.Held || p.Carried) continue;
                for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; var d = s.At - m.At; d.y = 0f; if (d.sqrMagnitude > m.R * m.R || s.At.y > IceHost.Level + 0.16f) continue; if (s.Wet < to) { s.Water = Mathf.MoveTowards(s.Water, s.Kg * to, s.Kg * 0.05f * dt); p.S[i] = s; } }
            }
        }
        void Through(Melt m)
        {
            if (m.Pool) Destroy(m.Pool); one.Clear(); one.Add(new Vector3(m.At.x, m.R, m.At.z)); Hole(one, "a fire thawed through it");
            foreach (var p in fire.W.Pieces)
            {
                if (p.Held || p.Carried) continue; bool inIt = Open(p.Mid); if (!inIt) continue;
                for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; if (s.S == SegState.Ash) continue; s.S = SegState.Cold; s.Heat = 0f; s.Water = Mathf.Max(s.Water, s.Kg * 0.5f); p.S[i] = s; } // out and wet, not lost: it dries and burns again
                fire.PlaceAt(p, p.Mid, p.B - p.A);
            }
        }
    }
}
