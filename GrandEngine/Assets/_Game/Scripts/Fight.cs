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
        public const float SwitchTime = 0.6f, FireRate = 5f, GunRange = 35f, GunDamage = 1f;
        public const float DiverHp = 100f, RegenDelay = 6f, RegenRate = 5f, DownTime = 8f, RunMult = 1.5f;
        public const float BuildingHp = 10f, WallHp = 30f;
        public const float FirstRaidLo = 300f, FirstRaidHi = 420f, RaidGapCalm = 240f, RaidGapHot = 120f, RaidJitter = 0.35f, BruteFrom = 600f; // v8.1: surprise raids, no countdown
        public const float AttSurge = 12f, AttDeep = 35f, AttPerStep = 3f, AttCoolPerSec = 0.1f; // cools 1 every 10 s
        public const float BiteCrack = 0.5f;           // engine integrity (%) per Gleaner bite
        public const float StrikeBase = 12f, StrikePer = 6f, StrikeCap = 45f;
        public const float BreachWarn = 20f, BreachWaveGap = 30f, BreachCooldown = 120f, BreachQuiet = 60f, BreachHold = 1.5f;
        public const float DropPlus = 0.25f, DropHoard = 1f / 40f, BruteDropPlus = 0.5f, BruteDropHoard = 0.1f;
        public const int BountyMin = 12, BountyMax = 24; public const float BountyX3 = 0.1f;

        public static Fight I;
        public static bool On, Aiming;
        public static float Blend, Yaw = 45f, Pitch = 15f, T, Attention, HitMarkT, NextRaid, RaidQuietUntil;
        public static int RaidSide = -1, RaidSize, RaidBrutes;
        public static bool RaidWarned;
        public static int Charges;
        public static readonly bool[] Open = new bool[4];
        public static int BreachSide = -1, BreachWave, BreachTotal;
        public static float BreachT, BreachCool;
        public static int Kills, Stolen, Downs, Raids, Breaches, BreachFails, Broken, Bites;
        public static float Cracked;
        public static System.Action<string> OnNote;
        static float fireT;
        static bool swoopPending;
        static bool lowWarned;
        struct Pending { public float at; public int side; public bool brute, breach; }
        static readonly List<Pending> pending = new List<Pending>();

        public static int OpenCount { get { int n = 0; foreach (var o in Open) if (o) n++; return n; } }
        public static bool Breaching => BreachSide >= 0;
        public static bool BreachLive => BreachSide >= 0 && BreachT >= 0;
        public static bool CanBreach => Charges > 0 && !Breaching && BreachCool <= 0;
        public static float RaidIn => NextRaid - T;
        public static int RaidSizeNow => Mathf.Max(1, Mathf.RoundToInt((2f + 10f * Attention / 100f) * Pacing.Threat));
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
        static void Flash(string s, Color c) => EngineCore.I?.Flash?.Invoke(s, c);
        static void Note(string s) => OnNote?.Invoke(s);

        public static void Make()
        {
            On = false; Aiming = false; Blend = 0; T = 0; Attention = 0; HitMarkT = 0; NextRaid = Random.Range(FirstRaidLo, FirstRaidHi); RaidQuietUntil = 0; swoopPending = false; StrikeCall.Reset(); RaidWarned = false; RaidSide = -1;
            Charges = 0; for (int i = 0; i < 4; i++) Open[i] = i == 2;
            BreachSide = -1; BreachCool = 0; BreachWave = 0;
            Kills = Stolen = Downs = Raids = Breaches = BreachFails = Broken = Bites = 0; Cracked = 0; lowWarned = false;
            pending.Clear(); Gleaner.All.Clear();
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
            I = new GameObject("Fight").AddComponent<Fight>();
            I.gameObject.AddComponent<StrikeCall>();
        }

        void Update()
        {
            float dt = Time.deltaTime;
            var en = Engineer.I; var sh = Shift.I;
            bool modal = (sh && sh.Modal) || Hud.Typing;
            if (!modal && en && In.Down(K.Fight))
            {
                On = !On; swoopPending = false;
                if (On) { Yaw = IsoCamera.I ? IsoCamera.I.Yaw : 45f; Pitch = 15f; if (Builder.I) Builder.I.on = false; }
                Telemetry.Log("mode", "fight", On);
            }
            // v8.1: a raid swoops you into Fight mode (after any open window closes). H takes you back.
            if (swoopPending && !modal && en && !Hud.WindowOpen)
            {
                swoopPending = false;
                if (!On) { On = true; Yaw = IsoCamera.I ? IsoCamera.I.Yaw : 45f; Pitch = 15f; if (Builder.I) Builder.I.on = false; Telemetry.Log("mode", "fight", true, "auto", true); }
            }
            Blend = Mathf.MoveTowards(Blend, On ? 1f : 0f, Time.unscaledDeltaTime / SwitchTime);
            bool look = On && !modal && !Hud.WindowOpen && !(en && en.FeedMode) && Application.isFocused;
            var want = look ? CursorLockMode.Locked : CursorLockMode.None;
            if (Cursor.lockState != want) { Cursor.lockState = want; Cursor.visible = !look; }
            Aiming = look && In.RightHeld;
            if (look)
            {
                var d = In.MouseDelta * (Aiming ? 0.06f : 0.12f);
                Yaw += d.x; Pitch = Mathf.Clamp(Pitch - d.y, -15f, 60f);
            }
            HitMarkT -= Time.unscaledDeltaTime;
            fireT -= dt;
            if (look && In.LeftHeld && en && !en.Dead && fireT <= 0) { fireT = 1f / FireRate; ShootFromCamera(); }
            if (dt <= 0) return;

            T += dt;
            Attention = Mathf.Max(0, Attention - AttCoolPerSec * dt);
            BreachCool = Mathf.Max(0, BreachCool - dt);
            RaidTick();
            BreachTick();
            for (int i = pending.Count - 1; i >= 0; i--)
                if (T >= pending[i].at) { var p = pending[i]; pending.RemoveAt(i); Spawn(p.side, p.brute, p.breach); }
            if (!lowWarned && GameState.Integrity < 30f) { lowWarned = true; Flash("ENGINE INTEGRITY BELOW 30%   defend it, ship well to mend", Red); }
            else if (GameState.Integrity > 40f) lowWarned = false;
        }

        // ---------------- raids ----------------
        // v8.1: raids come on a rough interval with no countdown, like Factorio. Attention makes them
        // bigger and more frequent (shown on the HUD). The alarm sounds as they appear at the edge.
        public static float RaidGap() => Mathf.Lerp(RaidGapCalm, RaidGapHot, Attention / 100f) * Random.Range(1f - RaidJitter, 1f + RaidJitter);
        void RaidTick()
        {
            bool quiet = Breaching || T < RaidQuietUntil;
            if (quiet && NextRaid - T < 5f) NextRaid = Mathf.Max(T, RaidQuietUntil) + 5f + Random.Range(0f, 30f);
            if (quiet || T < NextRaid) return;
            Raids++;
            RaidSide = PickSide(); RaidSize = RaidSizeNow; RaidBrutes = T >= BruteFrom ? 1 + RaidSize / 8 : 0;
            string what = $"{RaidSize} Gleaners" + (RaidBrutes > 0 ? $" + {RaidBrutes} Brute" + (RaidBrutes > 1 ? "s" : "") : "");
            for (int i = 0; i < RaidSize; i++) pending.Add(new Pending { at = T + i * 0.4f, side = RaidSide });
            for (int i = 0; i < RaidBrutes; i++) pending.Add(new Pending { at = T + 1f + i * 1.5f, side = RaidSide, brute = true });
            Flash($"RAID!   {what} at the {SideName(RaidSide)} side", Red);
            Sfx.Alarm(); IsoCamera.Kick(0.3f);
            Note($"RAID: {what} at the {SideName(RaidSide)} (attention {Attention:0})");
            Telemetry.Log("raid", "side", SideName(RaidSide), "gleaners", RaidSize, "brutes", RaidBrutes, "attention", Attention);
#if UNITY_EDITOR
            if (!BotPlayer.I) swoopPending = true;
#else
            swoopPending = true;
#endif
            NextRaid = T + RaidGap();
        }

        // An open side, leaning toward the one with the most loot lying around.
        static int PickSide()
        {
            var w = new float[4]; float sum = 0;
            for (int s = 0; s < 4; s++) if (Open[s]) w[s] = 1f;
            foreach (var p in Spill.All) if (p) w[SideOfPos(p.transform.position)] += p.ore.Count * 0.2f;
            foreach (var c in Chest.All) if (c) w[SideOfPos(c.Centre)] += c.items.Count * 0.05f;
            for (int s = 0; s < 4; s++) { if (!Open[s]) w[s] = 0; sum += w[s]; }
            float r = Random.value * sum;
            for (int s = 0; s < 4; s++) { if (w[s] <= 0) continue; if ((r -= w[s]) <= 0) return s; }
            return 2;
        }

        static void Spawn(int side, bool brute, bool breach)
        {
            float far = Mathf.Min(EngineCore.Half + Power.Radius + 14f, 57f);
            var at = Out(side) * far + Across(side) * Random.Range(-Power.HalfWidth, Power.HalfWidth);
            Gleaner.Make(at, side, brute, breach);
        }

        // ---------------- breach raids ----------------
        public static void OnStage()
        {
            if (OpenCount + Charges >= 4) return;
            Charges++;
            Note($"BREACH CHARGE earned ({Charges})");
            Telemetry.Log("breach_charge", "charges", Charges);
        }

        public static bool StartBreach(int side)
        {
            if (!CanBreach || Open[side]) return false;
            BreachSide = side; BreachT = -BreachWarn; BreachWave = 0;
            BreachTotal = Mathf.Max(6, Mathf.RoundToInt(1.5f * RaidSizeNow));
            Flash($"BREACH in {BreachWarn:0}s: the {SideName(side)} side. Get in place!", Gold);
            Sfx.Alarm(); IsoCamera.Kick(0.2f);
            Note($"BREACH started at the {SideName(side)} side ({BreachTotal} Gleaners in 3 waves)");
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
                if (w == 0) { Flash("THE SEAL CRACKS   hold the line: 3 waves", Gold); IsoCamera.Kick(0.45f); Sfx.Boom(); }
                else Flash($"BREACH WAVE {w + 1}/3", Gold);
            }
            if (BreachWave >= 3 && !pending.Exists(p => p.breach) && Gleaner.CountBreach() == 0) WinBreach();
        }

        void WinBreach()
        {
            int side = BreachSide;
            Open[side] = true; Charges--; BreachSide = -1; RaidQuietUntil = T + BreachQuiet; Breaches++;
            // the breach bounty: a bonus spill on the new side, odds on the banner
            bool x3 = Random.value < BountyX3;
            int n = Random.Range(BountyMin, BountyMax + 1) * (x3 ? 3 : 1);
            var t = SideOre(side);
            var at = WallPoint(side, Vector3.zero, 3f) + Across(side) * Random.Range(-4f, 4f);
            Spill.MakeAt(at, t, n);
            SurgeColumn.Make(at, Ore.Color(t), x3);
            Sfx.Surge(x3); IsoCamera.Kick(0.6f);
            Flash($"{SideName(side).ToUpper()} SIDE OPEN!   BOUNTY: {n} {Ore.Name(t).ToLower()}" + (x3 ? "  x3!" : "") + $"   ({BountyMin}-{BountyMax} ore, x3 at 1 in {Mathf.RoundToInt(1f / BountyX3)})", Gold);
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

        public static void OnDowned()
        {
            Downs++;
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
        public static void OnSurge(bool deep) => Attention = Mathf.Min(100f, Attention + (deep ? AttDeep : AttSurge));

        public static void OnShip(float steps, int tier)
        {
            Attention = Mathf.Min(100f, Attention + AttPerStep * steps);
            StrikeCall.OnShip(steps, tier); // v8.1: ships store strikes; you call them in a fight
        }

        public static void Crack(float pct)
        {
            GameState.Integrity = Mathf.Max(0, GameState.Integrity - pct);
            Cracked += pct;
            if (GameState.Integrity <= 0) { Telemetry.Log("engine_dark_by_gleaners"); Shift.I?.EngineDark(); }
        }

        // ---------------- the gun ----------------
        static int ShotMask => ~((1 << Layers.Player) | (1 << Layers.Debris));

        void ShootFromCamera()
        {
            var cam = Camera.main; var en = Engineer.I;
            if (!cam || !en) return;
            var ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            var chest = en.transform.position + Vector3.up * 1.3f;
            float skip = Mathf.Max(0, Vector3.Dot(chest - ray.origin, ray.direction)); // never hit what's between the camera and you
            var muzzle = chest + Quaternion.Euler(0, Yaw, 0) * new Vector3(0.3f, 0, 0.55f);
            Shoot(ray.origin + ray.direction * skip, ray.direction, GunRange, muzzle);
            Pitch -= Aiming ? 0.25f : 0.5f; // recoil
            IsoCamera.Kick(0.015f);
        }

        // The bot fires from the hip at a Gleaner (it stays in Build mode).
        public static void BotShoot(Gleaner g)
        {
            var en = Engineer.I;
            if (!g || !en || en.Dead || fireT > 0) return;
            fireT = 1f / FireRate;
            var from = en.transform.position + Vector3.up * 1.3f;
            var to = g.transform.position + Vector3.up * (g.brute ? 1f : 0.6f);
            var dir = (to - from).normalized + Random.insideUnitSphere * 0.04f;
            Shoot(from, dir.normalized, GunRange, from);
        }

        static void Shoot(Vector3 from, Vector3 dir, float range, Vector3 muzzle)
        {
            var end = from + dir * range;
            if (Physics.Raycast(from, dir, out var hit, range, ShotMask, QueryTriggerInteraction.Ignore))
            {
                end = hit.point;
                var g = hit.collider.GetComponentInParent<Gleaner>();
                if (g) { g.Hit(GunDamage, dir); HitMarkT = 0.12f; Sfx.Tick(); }
            }
            Tracer.Make(muzzle, end);
            Sfx.Shot();
        }
    }

    // A shot: a bright streak, a muzzle flash and a shell casing.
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
            var fl = Prim.Shape(PrimitiveType.Sphere, "Muzzle", null, Vector3.one * 0.25f, a, Color.white);
            fl.GetComponent<Renderer>().sharedMaterial = flashM;
            Destroy(fl, 0.04f);
            var shell = Prim.Shape(PrimitiveType.Cube, "Casing", null, new Vector3(0.05f, 0.05f, 0.1f), a, new Color(0.85f, 0.7f, 0.3f), true);
            shell.layer = Layers.Debris;
            var rb = shell.AddComponent<Rigidbody>(); rb.linearVelocity = Random.insideUnitSphere * 1.5f + Vector3.up * 2.5f; rb.angularVelocity = Random.insideUnitSphere * 20f;
            Destroy(shell, 1.2f);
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

    // v8 slice 2: walls. Cheap, tough, block Gleaners (Brutes chew through).
    public class Wall : Building
    {
        public static Wall Make(Vector2Int tile)
        {
            var go = new GameObject("Wall");
            go.transform.position = Grid.ToWorld(tile);
            var w = go.AddComponent<Wall>();
            w.kind = BKind.Wall; w.origin = tile; w.dir = 0;
            Prim.Box("Block", go.transform, new Vector3(1f, 1.4f, 1f), Vector3.zero, new Color(0.42f, 0.43f, 0.46f));
            Prim.Box("Cap", go.transform, new Vector3(1.04f, 0.12f, 1.04f), new Vector3(0, 1.4f, 0), new Color(0.6f, 0.5f, 0.25f), false);
            Grid.Register(w);
            return w;
        }
        public override bool CanRotate => false;
    }
}
