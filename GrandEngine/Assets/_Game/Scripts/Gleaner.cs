using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // v8 slice 2: Gleaners, scavengers from the Dark. They come for your winnings: spills, then chests,
    // then drill buffers, then the engine's bar tray. They walk straight (no pathfinding) and bite whatever blocks them.
    // Brutes are big and slow and smash anything in their path. Breach Gleaners go for the seal and for you.
    // Killing one rolls: it drops its loot plus a bonus (odds in Fight).
    public class Gleaner : MonoBehaviour
    {
        public static readonly List<Gleaner> All = new List<Gleaner>();
        public bool brute, breach, fleeing, biter, raider;
        public bool hunter; // #36: the hunter (working name Glowplug): wants the Driver, never ore or buildings
        int hState; float hT; Vector3 hFrom, hTo; bool hHit; float orbitDir = 1f; Transform head; // 0 circle, 1 tell, 2 leap, 3 stuck, 4 dash
        float dashCd, dashT; Vector3 dashTo; // Coder 2 (fight gap 2): the hunter's dash (flank in / jink on the circle)
        public bool stray; // retune 2: with stray_biters 0, a stray never goes for the Driver (it wants buffers and spills)
        bool Calm => stray && Knobs.GetI("stray_biters", 0) == 0;
        public Vector3? guardAt; // the herald Knocker: holds this spot by the first nest, goes for the Driver who comes close // raider: part of a raid (the raid report counts these) // biter (Build A item 8): goes for the Driver from any range
        public float chargeT; // a Knocker that is hit charges the Driver
        // Locked fight-knocker-charge-tell (director 2026-12-02): before the charge the Knocker stands for fight_knocker_charge_tell_s
        // while Sound's three-knock clip plays (Sfx.KnockerTell, 3D on the Knocker), and Fight.OnKnockerTell fires (hook only: the director
        // turned down a HUD flare). The knocks are in the clip at KnockAt times; here they only drive the body lunge.
        public float tellT; int knocksDone;
        public static float TellS => Mathf.Max(0f, Knobs.Get("fight_knocker_charge_tell_s", 0.6f));
        public const int TellKnocks = 3;
        public static float KnockAt(int i, float tell) => tell * i / TellKnocks; // knock i plays this long after the tell starts (0, 1/3, 2/3)
        public const float ChargeTime = 3f, ChargeKnock = 9f;
        public static float ChargeHit => Knobs.Get("fight_knocker_charge_hit", 30f);
        public int side;
        public float hp;
        public readonly List<OreType> loot = new List<OreType>();
        Vector3 home;
        object target; Vector3 tpos; bool targetEngine, targetPlayer; // plain-data base: target is a Spill (Component) or a building (plain data), so object
        float thinkT, actT, flashT, age, lunge;
        bool viaHole; // wall v3: heading for the raid's break-in hole
        public Building chewTile; // wall v3 gather: the wave's breach tile
        public int front; // R3: the front this raider came from (id + 1, 0 none)
        public int gapKey = -1, gapStage; Vector3 gapA, gapB; Building gapWall; // R3 gap-seek: 1 to the outer point, 2 to the inner point, 3 chewing a wall on the row
        int engineBites;
        Transform body, sack;
        RaiderRig rig; // brief 12 item 4: Art's Siphon / Glowplug rig (null = the code shapes, and always for the Knocker)
        Renderer[] rends; Material[] mats;
        static Material white, lantern, bruteEye, tellM;
        // co-op plan (host-authoritative): the one place an enemy picks the player it goes for. One Driver today;
        // with more players this becomes the nearest (or the biggest threat), decided on the host.
        public static Engineer Target(Vector3 from) => Engineer.I;
        // Readable tells: during a Siphon or Knocker wind-up and the Knocker's charge knocks the whole body glows hot
        // (fight_tell_glow = its brightness, 0 = off). Pure visual, local to each player.
        bool tellOn;
        void Tell(bool on)
        {
            float k = Knobs.Get("fight_tell_glow", 3f);
            if (on && k <= 0f) return;
            if (on && !tellM) { tellM = Prim.Emissive(new Color(1f, 0.35f, 0.15f)); tellM.SetColor("_EmissionColor", new Color(1f, 0.3f, 0.1f) * k); }
            tellOn = on;
            if (flashT <= 0) Unflash();
        }

        public int Cap => brute ? 12 : Knobs.GetI("siphon_carry", 8);
        // sys-fight-numbers-v1 (Helldivers research, locked 2026-12-02): health, hits and speeds as fight_* knobs
        public float MaxHp => LadderB ? (brute ? Knobs.Get("ladder_b_knocker_hp", 40f) : hunter ? Knobs.Get("ladder_b_hunter_hp", 10f) : Knobs.Get("ladder_b_siphon_hp", 3f))
            : brute ? Knobs.Get("fight_knocker_hp", 12f) : hunter ? Knobs.Get("fight_hunter_hp", 6f) : Knobs.Get("fight_siphon_hp", 3f);
        // brief 12c step 14: raider ladder B (Locked 12-02 of-sys-raider-size B; Systems "Raider ladder v1 Coder list" steps 1 and 3, hp and
        // the front plate only; no Seizer, not M1). Knob fight_ladder_b, default 0 = today's numbers: the Locked rule says no build change
        // until home's bot runs check fight length and Master downs.
        public static bool LadderB => Knobs.GetI("fight_ladder_b", 0) == 1;
        // The Knocker's front plate: a gun hit coming at its face (within fight_knocker_front_deg / 2 of its facing) does x0.25.
        // Only the gun calls this (Fight.Shoot); the Power Stroke ignores the plate.
        public float PlateMult(Vector3 shotDir)
        {
            if (!brute || !LadderB || !body) return 1f;
            float half = Knobs.Get("fight_knocker_front_deg", 90f) * 0.5f;
            bool front = Vector3.Angle(body.forward, Flat(-shotDir)) <= half;
            if (front) Telemetry.Log("knocker_plate_hit");
            return front ? Knobs.Get("fight_knocker_front_mult", 0.25f) : 1f;
        }
        float Speed => hunter ? Knobs.Get("fight_hunter_speed", 6f) : brute ? (chargeT > 0 ? Knobs.Get("fight_knocker_charge_speed", 6f) : Knobs.Get("fight_knocker_speed", 2.4f)) : fleeing && loot.Count > 0 ? 3.4f : Knobs.Get("fight_siphon_speed", 5f);
        float HitDmg => brute ? Knobs.Get("fight_knocker_hit", 35f) : Knobs.Get("fight_siphon_hit", 25f);
        float SwingS => brute ? Knobs.Get("fight_knocker_swing_s", 1.4f) : Knobs.Get("fight_siphon_swing_s", 1f);
        float windT = -1f, windS = 0.3f, backT; bool winding, smashHit; // Siphon strike: wind-up (the tell; -1 = none), then back off and come again

        public static int CountBreach() { int n = 0; foreach (var g in All) if (g && g.breach && !g.fleeing) n++; return n; }

        public static Gleaner Make(Vector3 at, int side, bool brute, bool breach, bool hunter = false)
        {
            if (!white) { white = Prim.Emissive(Color.white); white.SetColor("_EmissionColor", Color.white * 2f); }
            if (!lantern) { lantern = Prim.Emissive(new Color(1f, 0.6f, 0.2f)); lantern.SetColor("_EmissionColor", new Color(1f, 0.55f, 0.15f) * 4f); }
            if (!bruteEye) { bruteEye = Prim.Emissive(new Color(1f, 0.2f, 0.15f)); bruteEye.SetColor("_EmissionColor", new Color(1f, 0.15f, 0.1f) * 5f); }
            var go = new GameObject(brute ? "Knocker" : hunter ? "Glowplug" : "Siphon"); // rename batch 1 (class stays Gleaner)
            go.transform.position = new Vector3(at.x, 0, at.z);
            var g = go.AddComponent<Gleaner>();
            g.brute = brute; g.hunter = hunter; g.breach = breach; g.side = side; g.home = go.transform.position; g.hp = g.MaxHp;
            g.body = new GameObject("Body").transform; g.body.SetParent(go.transform, false);
            var dark = new Color(0.13f, 0.11f, 0.15f);
            if (brute)
            {
                var col = go.AddComponent<BoxCollider>(); col.size = new Vector3(1.6f, 2f, 1.4f); col.center = new Vector3(0, 1f, 0);
                Prim.Shape(PrimitiveType.Cube, "Hulk", g.body, new Vector3(1.5f, 1.4f, 1.2f), new Vector3(0, 1.15f, 0), new Color(0.24f, 0.13f, 0.13f));
                Prim.Shape(PrimitiveType.Cube, "ArmL", g.body, new Vector3(0.45f, 1.3f, 0.45f), new Vector3(-0.95f, 0.75f, 0.25f), new Color(0.2f, 0.11f, 0.11f));
                Prim.Shape(PrimitiveType.Cube, "ArmR", g.body, new Vector3(0.45f, 1.3f, 0.45f), new Vector3(0.95f, 0.75f, 0.25f), new Color(0.2f, 0.11f, 0.11f));
                Prim.Shape(PrimitiveType.Cube, "Legs", g.body, new Vector3(1.1f, 0.5f, 0.8f), new Vector3(0, 0.25f, 0), dark);
                var eye = Prim.Shape(PrimitiveType.Cube, "Eyes", g.body, new Vector3(0.9f, 0.15f, 0.1f), new Vector3(0, 1.55f, 0.62f), Color.white);
                eye.GetComponent<Renderer>().sharedMaterial = bruteEye;
            }
            else if (hunter)
            {
                // grey box: low and long (1.8 m nose to tail, 0.9 m high), a hard blunt head, red eyes, legs coiled
                var col = go.AddComponent<BoxCollider>(); col.size = new Vector3(0.8f, 0.9f, 1.8f); col.center = new Vector3(0, 0.45f, 0);
                var rust = new Color(0.36f, 0.14f, 0.1f);
                Prim.Shape(PrimitiveType.Cube, "Body", g.body, new Vector3(0.6f, 0.42f, 1.3f), new Vector3(0, 0.55f, -0.1f), rust);
                for (int i = 0; i < 4; i++)
                    Prim.Shape(PrimitiveType.Cube, "Leg", g.body, new Vector3(0.12f, 0.4f, 0.22f), new Vector3(i < 2 ? -0.34f : 0.34f, 0.2f, i % 2 == 0 ? -0.5f : 0.35f), dark);
                Prim.Shape(PrimitiveType.Cube, "Tail", g.body, new Vector3(0.06f, 0.06f, 0.5f), new Vector3(0, 0.62f, -0.95f), dark);
                g.head = Prim.Shape(PrimitiveType.Cylinder, "Head", g.body, new Vector3(0.34f, 0.25f, 0.34f), new Vector3(0, 0.62f, 0.75f), new Color(0.32f, 0.3f, 0.3f)).transform;
                g.head.localRotation = Quaternion.Euler(90, 0, 0);
                var eyes = Prim.Shape(PrimitiveType.Cube, "Eyes", g.body, new Vector3(0.36f, 0.08f, 0.08f), new Vector3(0, 0.82f, 0.62f), Color.white);
                eyes.GetComponent<Renderer>().sharedMaterial = bruteEye;
            }
            else
            {
                var col = go.AddComponent<CapsuleCollider>(); col.radius = 0.45f; col.height = 1.3f; col.center = new Vector3(0, 0.65f, 0);
                Prim.Shape(PrimitiveType.Capsule, "Body", g.body, new Vector3(0.7f, 0.42f, 0.95f), new Vector3(0, 0.55f, 0), dark).transform.localRotation = Quaternion.Euler(90, 0, 0);
                for (int i = 0; i < 4; i++)
                    Prim.Shape(PrimitiveType.Cube, "Leg", g.body, new Vector3(0.08f, 0.45f, 0.08f), new Vector3(i < 2 ? -0.32f : 0.32f, 0.22f, i % 2 == 0 ? -0.25f : 0.25f), dark);
                Prim.Shape(PrimitiveType.Cube, "Stalk", g.body, new Vector3(0.05f, 0.45f, 0.05f), new Vector3(0, 1f, 0.3f), dark);
                var l = Prim.Shape(PrimitiveType.Sphere, "Lantern", g.body, Vector3.one * 0.26f, new Vector3(0, 1.28f, 0.34f), Color.white);
                l.GetComponent<Renderer>().sharedMaterial = lantern;
            }
            if (brute) g.AttachKnockerA();
            else { g.rig = RaiderRig.Attach(go, g.body, hunter, lantern); if (g.rig && g.rig.Tip) g.head = g.rig.Tip; } // the tell glow goes on the lance tip
            RaiderVoice.Attach(go, brute, hunter); // brief 12c step 12: the Siphon move loop, the Knocker steps
            if (!hunter) TankBurst.AddTank(g.body, brute); // K1: the tank of stolen fuel on its back
            g.sack = Prim.Shape(PrimitiveType.Cube, "Sack", g.body, Vector3.one * 0.34f, new Vector3(0, brute ? 2.05f : 0.95f, -0.35f), Color.white).transform;
            g.sack.gameObject.SetActive(false);
            g.rends = g.body.GetComponentsInChildren<Renderer>(true);
            g.mats = new Material[g.rends.Length];
            for (int i = 0; i < g.rends.Length; i++) g.mats[i] = g.rends[i].sharedMaterial;
            All.Add(g);
            return g;
        }

        static Vector3 Flat(Vector3 v) { v.y = 0; return v; }

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0) return;
            age += dt;
            if (flashT > 0 && (flashT -= dt) <= 0) Unflash();
            lunge = Mathf.MoveTowards(lunge, 0, dt * 4f);
            body.localPosition = new Vector3(0, 0, lunge * 0.5f);
            var en = Target(transform.position); var p = transform.position;
            bool playerOk = en && !en.Dead;
            float pd = playerOk ? Flat(en.transform.position - p).magnitude : 999f;
            actT -= dt;
            // the charge tell: stand, face the Driver, knock three times, then charge
            if (tellT > 0)
            {
                float tell = TellS, el = tell - tellT;
                while (knocksDone < TellKnocks && el >= KnockAt(knocksDone, tell)) { knocksDone++; lunge = 0.35f; }
                if (playerOk) { var to = Flat(en.transform.position - p); if (to.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(to); }
                tellT -= dt;
                if (tellT <= 0) { tellT = 0; Tell(false); if (playerOk && hp > 0) { chargeT = ChargeTime; Telemetry.Log("knocker_charge"); } }
                return;
            }
            // a charging Knocker rushes the Driver; the first contact hits hard and shoves
            if (chargeT > 0)
            {
                chargeT -= dt;
                if (!playerOk) chargeT = 0;
                else if (pd < 1.8f)
                {
                    chargeT = 0; actT = 1.4f; lunge = 1f; Sfx.KnockerChargeHit();
                    en.Hurt(ChargeHit); en.Knock(Flat(en.transform.position - p).normalized * ChargeKnock);
                    Telemetry.Log("knocker_charge_hit");
                }
                else { MoveTo(en.transform.position, dt, true); return; }
            }
            if (hunter) { HunterTick(en, playerOk, pd, dt); return; }
            // Siphon: after a strike it backs off for fight_siphon_backoff_s, then comes again (Helldivers' Scavenger)
            if (backT > 0f)
            {
                backT -= dt;
                if (playerOk && !brute) { var away = Flat(p - en.transform.position); if (away.sqrMagnitude > 0.01f && Free(p, away.normalized)) { Step(away.normalized, dt, 0.7f); return; } }
                backT = 0f;
            }
            // the strike: a short wind-up (crouch + lunge back, the tell), then the hit if the Driver is still in reach
            float reachM = brute ? 2.3f : 1.5f;
            if (winding)
            {
                windT -= dt; Face(playerOk ? en.transform.position : p + body.forward);
                if (anim) { if (!smashHit && windT > -0.6f) return; } // Knocker A: the smash clip's event lands it (0.6 s fallback)
                else
                {
                    float wk = 1f - Mathf.Clamp01(windT / Mathf.Max(0.01f, windS)); // the crouch deepens up to the strike
                    body.localScale = Vector3.Lerp(Vector3.one, new Vector3(1.15f, 0.72f, 1.05f), wk);
                    if (windT > 0f) return;
                }
                winding = smashHit = false; windT = -1f; Tell(false); body.localScale = Vector3.one; actT = SwingS; lunge = anim ? 0f : 1f; if (brute) Sfx.Bite(); else Sfx.SiphonStrike();
                if (playerOk && pd < Knobs.Get(brute ? "fight_knocker_lunge_m" : "fight_siphon_lunge_m", brute ? 3f : 2.2f)) { en.Hurt(HitDmg); Telemetry.Log("raider_hit", "kind", brute ? "knocker" : "siphon", "dmg", HitDmg); }
                if (!brute) backT = Knobs.Get("fight_siphon_backoff_s", 1.2f);
                return;
            }
            if (playerOk && pd < reachM && !Calm)
            {
                Face(en.transform.position);
                if (actT <= 0)
                {
                    windS = windT = Knobs.Get(brute ? "fight_knocker_windup_s" : "fight_siphon_windup_s", brute ? 0.45f : 0.3f); winding = true; smashHit = false; Tell(true);
                    if (anim) PlayAnim("smash", Knobs.Get("fight_knocker_smash_sync", 1f) >= 1f ? Mathf.Clamp(smashEvtS / windS, 0.5f, 4f) : 1f); // the clip's hit frame lands at the end of the wind-up
                    if (rig) rig.Attack(windS, 9f / 30f); // the Siphon take's tell ends at frame 9
                }
                return;
            }
            if (guardAt.HasValue && !fleeing)
            {
                if (playerOk && pd < 18f) { MoveTo(en.transform.position, dt); return; }
                if (Flat(guardAt.Value - p).magnitude > 1.5f) MoveTo(guardAt.Value, dt);
                return;
            }
            if (fleeing)
            {
                MoveTo(home, dt);
                if (Flat(home - transform.position).magnitude < 1.2f) Escape();
                return;
            }
            if (!breach && age > 150f) { fleeing = true; return; } // a raid doesn't hang around forever
            thinkT -= dt;
            if (thinkT <= 0) { thinkT = 0.8f; Think(en, pd); }
            if (fleeing) return;
            if (targetPlayer && playerOk) tpos = en.transform.position;
            float reach = targetEngine ? 0.6f : targetPlayer ? 1.2f : TargetReach();
            if (Flat(tpos - p).magnitude > reach) { MoveTo(tpos, dt); return; }
            Face(tpos);
            if (targetPlayer) return;
            if (targetEngine) { if (actT <= 0) { actT = breach ? 1.5f : 1f; BiteEngine(); } return; }
            if (actT <= 0)
            {
                actT = 0.25f;
                if (target is Drill bd && bd.Alive && !bd.wrecked && bd.buffer.Count == 0 && !Calm) { actT = 1f; Cmds.DamageBuilding(bd.id, 1f, DmgSource.Gleaner); lunge = 1f; Sfx.Bite(); } // the drill itself (rebuild: damage is a sim command, lands next step)
                else if (!TakeOne()) { thinkT = 0; target = null; if (loot.Count > 0) fleeing = true; }
                else if (loot.Count >= Cap) fleeing = true;
            }
        }

        void Think(Engineer en, float pd)
        {
            targetPlayer = false; targetEngine = false; target = null;
            bool playerOk = en && !en.Dead;
            if (breach)
            {
                if (playerOk && pd < 14f) { targetPlayer = true; return; }
                targetEngine = true; tpos = Fight.WallPoint(side, transform.position); return;
            }
            if (loot.Count >= Cap) { fleeing = true; return; }
            if (brute && !guardAt.HasValue) { int bs0 = NearestOpen(transform.position); if (bs0 >= 0) { targetEngine = true; tpos = Fight.WallPoint(bs0, transform.position); return; } } // raid addendum B: Knockers wreck their way to the engine
            if (biter && playerOk) { targetPlayer = true; return; }
            if (!brute && !Calm && playerOk && pd < Knobs.Get("fight_siphon_aggro_m", 8f)) { targetPlayer = true; return; } // sys-fight-numbers-v1: within 8 m a Siphon turns and fights (was 5 m, empty-handed only)
            var p = transform.position;
            float bd = float.MaxValue;
            foreach (var pl in Spill.All) { if (!pl || pl.ore.Count == 0) continue; float d = Flat(pl.transform.position - p).sqrMagnitude; if (d < bd) { bd = d; target = pl; tpos = pl.transform.position; } }
            if (target != null) return;
            foreach (var c in Chest.All) { if (c == null || c.wrecked || c.items.Count == 0) continue; float d = Flat(c.Centre - p).sqrMagnitude; if (d < bd) { bd = d; target = c; tpos = c.Centre; } }
            if (target != null) return;
            foreach (var b in Grid.all) { if (!(b is Drill dr) || dr.wrecked || dr.buffer.Count == 0) continue; float d = Flat(dr.Centre - p).sqrMagnitude; if (d < bd) { bd = d; target = dr; tpos = dr.Centre; } }
            if (target != null) return;
            if (!Calm) foreach (var b in Grid.all) { if (!(b is Drill dr) || dr.wrecked) continue; float d = Flat(dr.Centre - p).sqrMagnitude; if (d < bd) { bd = d; target = dr; tpos = dr.Centre; } } // raid addendum B: an empty drill gets bitten
            if (target != null) return;
            // nothing lying around: go for the engine's winnings at the nearest open side
            int best = -1; float bs = float.MaxValue;
            for (int s = 0; s < 4; s++) { if (!Fight.Open[s]) continue; float d = Flat(Fight.WallPoint(s, p) - p).sqrMagnitude; if (d < bs) { bs = d; best = s; } }
            if (best < 0) { fleeing = true; return; }
            targetEngine = true; tpos = Fight.WallPoint(best, p);
        }

        static int NearestOpen(Vector3 p)
        {
            int best = -1; float bs = float.MaxValue;
            for (int s = 0; s < 4; s++) { if (!Fight.Open[s]) continue; float d = Flat(Fight.WallPoint(s, p) - p).sqrMagnitude; if (d < bs) { bs = d; best = s; } }
            return best;
        }

        float TargetReach()
        {
            if (target is Drill d) return d.size.x * 0.5f + 0.9f;
            if (target is Chest) return 1.2f;
            return 0.9f;
        }

        bool TakeOne()
        {
            if (target is Spill pl) { if (!pl || pl.ore.Count == 0) return false; loot.Add(pl.TakeOne()); }
            else if (target is Chest c) { if (!c.Alive || c.wrecked || c.items.Count == 0) return false; loot.Add(c.Steal()); }
            else if (target is Drill d) { if (!d.Alive || d.wrecked || d.buffer.Count == 0) return false; loot.Add(d.Steal()); }
            else return false;
            lunge = 0.6f;
            ShowSack(); StealSound();
            return true;
        }
        float stealNext; // Sound swap list M1: siphon_steal repeats with a 0.3 s gap while it steals
        void StealSound() { if (!brute && !hunter && Time.time >= stealNext && Sfx.SiphonSteal()) stealNext = Time.time + Sfx.SiphonStealLen + 0.3f; }

        void BiteEngine()
        {
            var eng = EngineCore.I;
            if (!eng) return;
            Fight.Bites++;
            if (!breach)
                for (int k = 0; k < 2 && loot.Count < Cap && eng.Dock.TakeLast(out var bar); k++) loot.Add(bar); // rebuild: the newest bars, off the engine dock (a host call)
            Fight.Crack(Fight.BiteCrack);
            lunge = 1f; Sfx.Bite();
            ShowSack(); if (!breach) StealSound();
            engineBites++;
            if (!breach && (loot.Count >= Cap || engineBites >= 4)) fleeing = true;
        }

        // Walk straight at dest. A building in the way gets bitten (Gleaners only bite tall things; Brutes smash all).
        void MoveTo(Vector3 dest, float dt, bool rush = false)
        {
            var p = transform.position;
            // Wall v3: once a raider meets a wall and the raid has a hole within 30 m, it crowds through that hole.
            var hole = Fight.Hole;
            if (viaHole && (hole == null || Flat(hole.Value - p).sqrMagnitude < 0.5f)) viaHole = false;
            if (viaHole) dest = hole.Value;
            var dir = Flat(dest - p);
            if (dir.sqrMagnitude < 0.0001f) return;
            dir.Normalize();
            if (!brute && Gasket.On) GapSeek(p, dest, ref dir); // R3: Knockers step over the footing; the rest find a gap
            var ahead = Grid.At(Grid.ToTile(p + dir * 0.75f));
            if (hunter)
            {
                // #36: a hunter never bites buildings: it steps around them (through the hole when there is one)
                if (ahead != null && !ahead.wrecked && Blocks(ahead))
                {
                    if (ahead is EngineDock) { var a = Fight.Across(Fight.SideOfPos(p)); dir = a * Mathf.Sign(Vector3.Dot(dest - p, a) + 0.001f); }
                    else if (WallStep(p, dest, out var st)) dir = st;
                    else { var sd = Vector3.Cross(Vector3.up, dir) * orbitDir; if (!WallStep(p, p + sd * 3f, out dir)) { orbitDir = -orbitDir; return; } }
                }
                Step(dir, dt); return;
            }
            if (ahead is Wall && !ahead.wrecked && hole != null && !rush)
            {
                if (!viaHole && Flat(hole.Value - p).sqrMagnitude < 900f) { viaHole = true; dest = hole.Value; }
                if (viaHole && WallStep(p, hole.Value, out var step)) { dir = step; ahead = null; }
            }
            else if (ahead is Wall && !ahead.wrecked && hole == null && !rush)
            {
                // Wall v3 gather: chew the wave's tile, or one being chewed nearby, together; full -> the tile beside it.
                var t = PickChew(p, ahead);
                if (t != ahead)
                {
                    var to = Flat(t.Centre - p);
                    if (Grid.At(Grid.ToTile(p + to.normalized * 0.75f)) == t || to.sqrMagnitude < 1.7f) ahead = t; // at it: bite it
                    else if (WallStep(p, t.Centre, out var step)) { dir = step; ahead = null; }
                }
            }
            if (ahead != null && !ahead.wrecked && (object)ahead != target && Blocks(ahead) && (!rush || ahead is EngineDock)) // a charge goes past buildings
            {
                if (ahead is EngineDock)
                {
                    // slide along the engine wall toward the destination
                    var a = Fight.Across(Fight.SideOfPos(p));
                    dir = a * Mathf.Sign(Vector3.Dot(dest - p, a) + 0.001f);
                }
                else
                {
                    Face(ahead.Centre);
                    if (actT <= 0) { actT = 1f; if (ahead is Wall) Fight.Chewed(ahead, this); if (brute && ahead is Wall && !ahead.wrecked && (ahead.hp < 0f ? ahead.MaxHp : ahead.hp) <= 5f) RaiderVoice.WallBreak(ahead.Centre); Cmds.DamageBuilding(ahead.id, brute ? 5f : 1f, brute ? DmgSource.Brute : DmgSource.Gleaner); lunge = 1f; Sfx.Bite(); if (rig) rig.Attack(0.15f, 9f / 30f); }
                    return;
                }
            }
            Step(dir, dt);
        }

        void Step(Vector3 dir, float dt, float mult = 1f)
        {
            transform.position += dir * Speed * mult * dt;
            body.rotation = Quaternion.Slerp(body.rotation, Quaternion.LookRotation(dir), 1f - Mathf.Exp(-10f * dt));
            if (!brute) body.localPosition += Vector3.up * Mathf.Abs(Mathf.Sin(age * 18f)) * 0.06f;
        }

        // ---------------- #36 the hunter ----------------
        // Circles the Driver at 6-8 m. One hunter at a time holds the pounce token (Fight): it closes in, crouches with its
        // head glowing for 0.5 s (hiss), then leaps 4 m in a straight line; a hit does 12, then it is stuck 1.5 s either way.
        // Up close it bites (6/s). While the Driver is down it guards the nearest Siphon. It never touches ore or buildings.
        static Material glowHead, headMat;
        public static float HunterDmgMult => Fight.Raids <= 1 ? Knobs.Get("first_raid_hunter_dmg_mult", 0.75f) : 1f;
        public bool Pouncing => hState == 1 || hState == 2;
        public bool Stuck => hState == 3;

        void HunterTick(Engineer en, bool playerOk, float pd, float dt)
        {
            var p = transform.position;
            body.localScale = Vector3.one;
            if (!fleeing && age > 150f) fleeing = true;
            if (fleeing && hState == 0)
            {
                Fight.ReleasePounce(this);
                MoveTo(home, dt);
                if (Flat(home - transform.position).magnitude < 1.2f) Escape();
                return;
            }
            float pounceM = Knobs.Get("fight_hunter_pounce_m", 10f);
            if (dashCd > 0f) dashCd -= dt;
            if (hState == 4) // the dash: fast, straight, ends early against a building
            {
                dashT -= dt;
                var d = Flat(dashTo - p); float step = Knobs.Get("fight_dash_speed", 14f) * dt;
                bool free = d.sqrMagnitude > 0.0001f && Free(p, d.normalized);
                if (free) { var m = d.normalized * Mathf.Min(step, d.magnitude); transform.position = p + m; body.rotation = Quaternion.LookRotation(d.normalized); }
                body.localScale = new Vector3(0.9f, 0.85f, 1.25f); // stretched low: reads as a burst
                if (!free || d.magnitude <= step || dashT <= 0f) hState = 0;
                return;
            }
            if (hState == 1) // the tell: crouch, head glows, hiss
            {
                hT -= dt;
                float hk = 1f - Mathf.Clamp01(hT / Mathf.Max(0.01f, Knobs.Get("hunter_pounce_tell_s", 0.5f)));
                body.localScale = Vector3.Lerp(new Vector3(1.04f, 0.85f, 1f), new Vector3(1.12f, 0.62f, 1.05f), hk); // coils deeper to the leap
                Face(p + hTo); // the aim is locked when the tell starts: a dash during the tell dodges
                if (hT <= 0f)
                {
                    hFrom = p; hTo = p + hTo * pounceM; hT = 0f; hHit = false; hState = 2;
                    Sfx.GlowplugPounce(); lunge = 1f; // at the dodge click, as the tell ends
                }
                return;
            }
            if (hState == 2) // the leap: a straight line, it can not turn
            {
                float leapS = Knobs.Get("fight_hunter_leap_s", 0.5f);
                hT = Mathf.Min(1f, hT + dt / leapS);
                var np = Vector3.Lerp(hFrom, hTo, hT);
                var b = Grid.At(Grid.ToTile(np + Flat(hTo - hFrom).normalized * 0.5f));
                if (b != null && !b.wrecked && Blocks(b)) hT = 1f; // hit a building: the leap ends there
                else transform.position = np;
                body.localPosition = new Vector3(0, Mathf.Sin(hT * Mathf.PI) * 0.7f, 0);
                // test the whole path this frame, not just the end: at 20 m/s (and the bot's 8x time) one frame moves past the 1.1 m reach
                if (!hHit && playerOk && SegDist(p, transform.position, en.transform.position) < Knobs.Get("fight_hunter_pounce_reach_m", 1.1f))
                {
                    hHit = true;
                    float dmg = Knobs.Get("fight_hunter_pounce_dmg", 25f) * HunterDmgMult;
                    en.Hurt(dmg); en.Knock(Flat(hTo - hFrom).normalized * 6f);
                    Telemetry.Log("hunter_pounce", "hit", true, "dmg", dmg);
                }
                if (hT >= 1f)
                {
                    if (!hHit) Telemetry.Log("hunter_pounce", "hit", false);
                    hState = 3; hT = Knobs.Get("hunter_recover_s", 1.5f); HeadGlow(false);
                }
                return;
            }
            if (hState == 3) // stuck after the leap: the moment to shoot it
            {
                hT -= dt;
                body.localScale = new Vector3(1.05f, 0.8f, 1f);
                if (hT <= 0f) { hState = 0; Fight.ReleasePounce(this); }
                return;
            }
            if (!playerOk)
            {
                // the Driver is down: guard the loot (stay by the nearest Siphon)
                Fight.ReleasePounce(this);
                Gleaner best = null; float bd = float.MaxValue;
                foreach (var g in All) { if (!g || g.hunter || g.brute) continue; float d = Flat(g.transform.position - p).sqrMagnitude; if (d < bd) { bd = d; best = g; } }
                if (best && bd > 16f) MoveTo(best.transform.position, dt);
                return;
            }
            // up close: bite
            if (pd < 1.5f)
            {
                Face(en.transform.position);
                if (actT <= 0) { actT = Knobs.Get("fight_hunter_claw_s", 0.6f); en.Hurt(Knobs.Get("fight_hunter_claw", 12f) * HunterDmgMult); lunge = 1f; Sfx.Bite(); if (rig) rig.Attack(0.2f, 10f / 30f); }
                return;
            }
            // the pounce token: the holder closes in, then tells
            bool mine = Fight.Holds(this) || Fight.TryPounce(this, pd);
            if (mine)
            {
                if (pd > pounceM * 0.85f)
                {
                    // fight gap 2: dash in to the Driver's flank, away from the aim, so the tell starts where they aren't looking
                    if (dashCd <= 0f && pd < Knobs.Get("fight_pounce_take_m", 14f) + 1f)
                    {
                        var look = Fight.PlayerLook(en); var side = Vector3.Cross(Vector3.up, look);
                        var mineSide = Vector3.Dot(p - en.transform.position, side) >= 0f ? 1f : -1f; // flank on the side it already is
                        float fd = Knobs.Get("fight_flank_deg", 120f);
                        var dir = Quaternion.Euler(0, fd * mineSide, 0) * look;
                        StartDash(en.transform.position + dir * pounceM * 0.75f, Knobs.Get("fight_dash_cd_s", 2f), "flank");
                        return;
                    }
                    MoveTo(en.transform.position, dt); return;
                }
                // aim where the Driver will be: lead their walk by fight_hunter_lead of the tell + half the leap. A dash in the
                // tell still dodges (the aim is locked), plain walking sideways no longer does.
                float leadS = Knobs.Get("fight_hunter_lead", 0.7f) * (Knobs.Get("hunter_pounce_tell_s", 0.5f) + 0.5f * Knobs.Get("fight_hunter_leap_s", 0.5f));
                var aim = Flat(en.transform.position + Fight.PlayerVel * leadS - transform.position); if (aim.sqrMagnitude < 0.01f) aim = body.forward;
                hTo = aim.normalized; // hTo holds the locked direction during the tell
                hState = 1; hT = Knobs.Get("hunter_pounce_tell_s", 0.5f); HeadGlow(true); if (!Sfx.GlowplugTell(gameObject)) Sfx.Squeal(false);
                if (rig) rig.Attack(hT, 10f / 30f); // the Glowplug take's tell (Tip push) ends at frame 10
                Telemetry.Log("hunter_tell");
                return;
            }
            // circle at fight_orbit_m (was 7): close enough to crowd the Driver while the token holders strike
            float orbit = Knobs.Get("fight_orbit_m", 5.5f);
            if (pd > orbit + 4f) { MoveTo(en.transform.position, dt); return; }
            var to = Flat(p - en.transform.position).normalized;
            var tan = Vector3.Cross(Vector3.up, to) * orbitDir;
            // fight gap 2: a sideways jink along the circle now and then, so a circling hunter is hard to track
            if (dashCd <= 0f && Random.value < dt / Mathf.Max(0.1f, Knobs.Get("fight_jink_every_s", 2.5f)))
            {
                if (Random.value < 0.35f) orbitDir = -orbitDir;
                StartDash(p + Vector3.Cross(Vector3.up, to) * orbitDir * Knobs.Get("fight_jink_m", 3f), Knobs.Get("fight_jink_cd_s", 1.5f), "jink");
                return;
            }
            var want = (tan + to * Mathf.Clamp((orbit - pd) * 0.7f, -1f, 1f)).normalized;
            if (!Free(p, want)) want = tan;                                    // blocked: go round without closing in
            if (!Free(p, want)) { orbitDir = -orbitDir; want = -tan; }         // still blocked: turn around along the circle
            if (!Free(p, want)) { MoveTo(en.transform.position, dt); return; } // boxed in: walk at the Driver (it steps around)
            Step(want, dt, 0.8f);
        }

        // Flat distance from point c to the segment a-b.
        static float SegDist(Vector3 a, Vector3 b, Vector3 c)
        {
            var ab = Flat(b - a); var ac = Flat(c - a); float l = ab.sqrMagnitude;
            float t = l < 1e-6f ? 0f : Mathf.Clamp01(Vector3.Dot(ac, ab) / l);
            return (ac - ab * t).magnitude;
        }

        void StartDash(Vector3 to, float cd, string kind)
        {
            dashTo = new Vector3(to.x, transform.position.y, to.z); dashCd = cd; hState = 4;
            dashT = Knobs.Get("fight_dash_s", 0.45f); lunge = 0.6f;
            if (kind == "flank") Sfx.Squeal(false);
            Telemetry.Log("hunter_dash", "kind", kind);
        }

        bool Free(Vector3 p, Vector3 d) { var b = Grid.At(Grid.ToTile(p + d * 0.75f)); return b == null || b.wrecked || !Blocks(b); }

        void HeadGlow(bool on)
        {
            if (!head) return;
            if (!glowHead) { glowHead = Prim.Emissive(new Color(1f, 0.75f, 0.45f)); glowHead.SetColor("_EmissionColor", new Color(1f, 0.6f, 0.3f) * 6f); }
            var r = head.GetComponent<Renderer>();
            int i = System.Array.IndexOf(rends, r);
            if (i < 0) return;
            if (!headMat) headMat = mats[i];
            mats[i] = on ? glowHead : headMat;
            if (flashT <= 0 && !tellOn) r.sharedMaterial = mats[i];
        }

        Building PickChew(Vector3 p, Building ahead)
        {
            Building t = null;
            if (Building.Live(chewTile) && !chewTile.wrecked && Flat(chewTile.Centre - p).sqrMagnitude < 40f * 40f) t = chewTile;
            if (t == null && front > 0)
            {
                // R3: join this front's hole within front_gather_m; at front_holes_max, its nearest hole anywhere
                t = Fronts.HoleNear(front - 1, p, Fronts.GatherM);
                if (t == null && Fronts.HoleCount(front - 1) >= Fronts.HolesMax) t = Fronts.HoleNear(front - 1, p, 999f);
            }
            else if (t == null) t = Fight.ChewedNear(p, Knobs.Get("wall_gather_m", 6f));
            if (t == null) return ahead;
            int max = Knobs.GetI("wall_chew_max", 6);
            if (Fight.ChewCount(t, this) < max) return t;
            if (Flat(t.Centre - p).sqrMagnitude > 9f) return t; // queue: walk up to within 3 m first
            Building best = null; int bn = int.MaxValue; // full: the standing wall tile beside it with the fewest chewers
            foreach (var d in Grid.Dirs)
            {
                var b = Grid.At(t.origin + d);
                if (!(b is Wall) || b.wrecked) continue;
                int n = Fight.ChewCount(b, this); if (n < bn) { bn = n; best = b; }
            }
            if (best != null) chewTile = best;
            return best != null ? best : t;
        }

        // A step toward the hole that isn't into a standing wall: straight, else along one axis (walking the wall's face).
        bool WallStep(Vector3 p, Vector3 to, out Vector3 dir)
        {
            var d = Flat(to - p);
            var ax = new Vector3(Mathf.Sign(d.x), 0, 0); var az = new Vector3(0, 0, Mathf.Sign(d.z));
            var first = Mathf.Abs(d.x) > Mathf.Abs(d.z) ? ax : az; var second = first == ax ? az : ax;
            foreach (var c in new[] { d.normalized, first, second })
            {
                if (c.sqrMagnitude < 0.5f) continue;
                var b = Grid.At(Grid.ToTile(p + c * 0.75f));
                if (b == null || b.wrecked || !Blocks(b)) { dir = c; return true; }
            }
            dir = d; return false;
        }

        bool Blocks(Building b) => brute || Solid(b);
        public static bool Solid(Building b) => b is EngineDock || b is Wall || b is Chest || b is Drill || b is Assembler || b is Lab || b is Smelter || b is Forge || b is Rack;

        // R3 gap-seek (ld-raid-routes R3): the Gasket footing is knee-high. A Siphon or Glowplug whose next step crosses it walks to
        // a gap instead (an open port sill or a corner gap): two waypoints, 1.6 m outside then 1.6 m inside. A gap takes
        // gap_cap_per_8m raiders per 8 m at once (hunters ignore it); within gap_seek_m, else (no wall ahead) any gap.
        // No gap at all (every gap walled): walk to the nearest wall on the row and chew it.
        void GapSeek(Vector3 p, Vector3 dest, ref Vector3 dir)
        {
            if (gapStage == 3)
            {
                if (gapWall != null && !gapWall.wrecked) { dir = Flat(gapWall.Centre - p).normalized; return; }
                gapStage = 0; gapWall = null;
            }
            if (gapStage == 1 || gapStage == 2)
            {
                var wp = gapStage == 1 ? gapA : gapB;
                if (Flat(wp - p).sqrMagnitude < 0.5f)
                {
                    if (gapStage == 1 && Building.Live(gapWall)) { gapStage = 3; chewTile = gapWall; dir = Flat(gapWall.Centre - p).normalized; return; }
                    if (gapStage == 2) { gapStage = 0; gapKey = -1; return; }
                    gapStage = 2; wp = gapB;
                }
                var to = Flat(wp - p); if (to.sqrMagnitude > 0.0001f) dir = to.normalized;
                return;
            }
            var nt = Grid.ToTile(p + dir * 0.75f);
            if (!Gasket.Barrier(nt, out int face) || !Gasket.Crosses(face, p, dest)) return;
            bool wall = Grid.At(nt) is Wall w0 && !w0.wrecked;
            bool ok = Gasket.FindGap(face, p, hunter, Knobs.Get("gap_seek_m", 20f), out gapA, out gapB, out gapKey);
            if (!ok && !wall) ok = Gasket.FindGap(face, p, true, 999f, out gapA, out gapB, out gapKey);
            if (ok) { gapStage = 1; gapWall = null; dir = Flat(gapA - p).normalized; return; }
            if (wall) return; // a wall straight ahead: chew it, as before
            gapWall = Gasket.NearestWallOnRow(face, p); if (gapWall == null) return;
            gapA = Gasket.Beside(face, gapWall.Centre, p); gapKey = -1; gapStage = 1; dir = Flat(gapA - p).normalized;
        }
        public static int GapLoad(int key) { int n = 0; foreach (var g in All) if (g && g.gapKey == key && (g.gapStage == 1 || g.gapStage == 2)) n++; return n; }

        void Face(Vector3 at) { var d = Flat(at - transform.position); if (d.sqrMagnitude > 0.01f) body.rotation = Quaternion.LookRotation(d); }

        void ShowSack()
        {
            sack.gameObject.SetActive(loot.Count > 0);
            if (loot.Count > 0) { sack.GetComponent<Renderer>().sharedMaterial = Prim.Mat(Ore.Color(loot[0])); sack.localScale = Vector3.one * (0.25f + 0.04f * loot.Count); }
        }

        public void Hit(float dmg, Vector3 dir)
        {
            hp -= dmg;
            flashT = Knobs.Get("fight_hit_flash_s", 0.08f);
            for (int i = 0; i < rends.Length; i++) if (rends[i]) rends[i].sharedMaterial = white;
            if (rig) rig.Hit();
            if (!brute && !Pouncing) transform.position += Flat(dir).normalized * Knobs.Get("fight_hit_push_m", 0.12f);
            else if (chargeT <= 0 && tellT <= 0 && !fleeing && hp > 0)
            {
                float tell = TellS;
                if (tell <= 0f) { chargeT = ChargeTime; Telemetry.Log("knocker_charge"); }
                else { tellT = tell; knocksDone = 0; Tell(true); if (anim) PlayAnim("hit_react", 1f); Sfx.KnockerTell(gameObject); Telemetry.Log("knocker_tell", "s", tell); Fight.OnKnockerTell?.Invoke(transform.position, tell); }
            }
            if (hp <= 0) Kill(false);
        }
        void Unflash() { for (int i = 0; i < rends.Length; i++) if (rends[i]) rends[i].sharedMaterial = tellOn ? tellM : mats[i]; }

        public void Retreat() { breach = false; fleeing = true; }

        // Dead: the loot drops, plus the drop roll.
        public void Kill(bool strike)
        {
            if (!this || !gameObject) return;
            var p = transform.position;
            Fight.ReleasePounce(this);
            if (rig) { flashT = 0f; Unflash(); rig.Corpse(); } // the death take plays on a corpse after the Gleaner goes
            if (hunter)
            {
                // a hard crack and a short burst; no ore. The heat it stole goes back to the engine: a little Power Stroke charge.
                Fight.Kills++; if (raider) { Fight.LastKillAt = p; Fight.RaidKills++; }
                Fight.HunterKills++;
                Sfx.DieRaider(false, true);
                StrikeCall.AddCharge(Knobs.Get("hunter_kill_charge", 0.03f));
                for (int i = 0; i < 6; i++)
                {
                    var c = Prim.Shape(PrimitiveType.Cube, "Gib", null, Vector3.one * 0.2f, p + Vector3.up * 0.5f, new Color(0.36f, 0.14f, 0.1f), true);
                    c.layer = Layers.Debris;
                    var rb = c.AddComponent<Rigidbody>(); rb.linearVelocity = Random.insideUnitSphere * 5f + Vector3.up * 3f;
                    Destroy(c, 1.5f);
                }
                Telemetry.Log("hunter_kill", "strike", strike);
                All.Remove(this); Destroy(gameObject); return;
            }
            var drop = new List<OreType>(loot);
            var t = loot.Count > 0 && Ore.Raw(loot[0]) ? loot[0] : Random.value < 0.5f ? OreType.Iron : OreType.Copper;
            float r = Random.value;
            float mini = brute ? Fight.BruteDropHoard : Fight.DropHoard, plus = brute ? Fight.BruteDropPlus : Fight.DropPlus;
            if (r < mini)
            {
                for (int k = 0; k < (brute ? 12 : 6); k++) drop.Add(t);
                SurgeColumn.Make(p, Ore.Color(t)); Sfx.Surge(false);
                EngineCore.I?.Flash?.Invoke($"GUSHER!   a {(brute ? "Knocker" : "Siphon")}'s full tank", new Color(1f, 0.85f, 0.3f)); // K1 (gm-kill-reward)
            }
            else if (r < mini + plus) for (int k = 0; k < (brute ? 4 : 2); k++) drop.Add(t);
            TankBurst.Make(p, drop, brute, r < mini); // K1: the tank bursts, a pillar of flame, the ore sprays out as hot nuggets
            if (drop.Count > 0) Spill.MakeMixed(p, drop);
            Fight.Kills++; if (raider) { Fight.LastKillAt = p; Fight.RaidKills++; }
            Sfx.DieRaider(brute, false);
            for (int i = 0; i < (brute ? 10 : 5); i++)
            {
                var c = Prim.Shape(PrimitiveType.Cube, "Gib", null, Vector3.one * (brute ? 0.3f : 0.18f), p + Vector3.up * 0.7f, new Color(0.15f, 0.12f, 0.16f), true);
                c.layer = Layers.Debris;
                var rb = c.AddComponent<Rigidbody>(); rb.linearVelocity = Random.insideUnitSphere * 4f + Vector3.up * 4f;
                Destroy(c, 1.5f);
            }
            Telemetry.Log("gleaner_kill", "brute", brute, "breach", breach, "loot", loot.Count, "dropped", drop.Count, "strike", strike);
            All.Remove(this);
            Destroy(gameObject);
        }

        void Escape()
        {
            Fight.Stolen += loot.Count;
            if (raider) Fight.Escaped++;
            if (loot.Count > 0) Telemetry.Log("gleaner_escape", "stolen", loot.Count);
            All.Remove(this);
            Destroy(gameObject);
        }

        void OnDestroy() { All.Remove(this); Fight.ReleasePounce(this); }

        // ---------------- Knocker A (Art/Creatures/KnockerA, via Resources/Creatures/KnockerA.prefab) ----------------
        // Swaps the brute's grey-box for the animated model. The collider (1.6 x 2 x 1.4) stays as it was; the model is scaled
        // to fight_knocker_model_m tall (it is authored ~5.4 m). fight_knocker_model 0 = keep the grey box.
        Animator anim; float smashEvtS = 1f; string animState = ""; Vector3 animLastP;
        static GameObject knockerA; static bool knockerATried;
        void AttachKnockerA()
        {
            if (Knobs.Get("fight_knocker_model", 1f) < 1f) return;
            if (!knockerATried) { knockerATried = true; knockerA = Resources.Load<GameObject>("Creatures/KnockerA"); }
            if (!knockerA) return;
            for (int i = body.childCount - 1; i >= 0; i--) DestroyImmediate(body.GetChild(i).gameObject); // the grey box goes
            var m = Instantiate(knockerA, body, false); m.name = "KnockerA";
            m.transform.localPosition = Vector3.zero; m.transform.localRotation = Quaternion.identity; m.transform.localScale = Vector3.one;
            var rs = m.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) { Destroy(m); return; }
            var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            float k = Knobs.Get("fight_knocker_model_m", 2.2f) / Mathf.Max(0.1f, b.size.y);
            m.transform.localScale = Vector3.one * k;
            m.transform.localPosition = new Vector3(0f, -(b.min.y - transform.position.y) * k, 0f); // feet on the ground
            anim = m.GetComponent<Animator>();
            if (!anim) return;
            m.AddComponent<KnockerAEvents>().g = this;
            foreach (var c in anim.runtimeAnimatorController.animationClips)
                if (c.name == "smash") foreach (var e in c.events) if (e.functionName == "Smash") smashEvtS = e.time;
            animLastP = transform.position; PlayAnim("idle", 1f);
        }
        void PlayAnim(string st, float speed)
        {
            if (!anim) return;
            animState = st; anim.speed = speed;
            if (st == "smash" || st == "hit_react") anim.Play(st, 0, 0f); else anim.CrossFadeInFixedTime(st, 0.15f);
        }
        public void OnSmash() { if (winding) smashHit = true; } // the smash clip's hit frame
        void LateUpdate()
        {
            if (!anim) return;
            float dt = Time.deltaTime; if (dt <= 0f) return;
            float v = Flat(transform.position - animLastP).magnitude / dt; animLastP = transform.position;
            if (winding || tellT > 0f) return; // the smash or the hit react is playing
            if ((animState == "smash" || animState == "hit_react") && anim.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f) return;
            bool walk = v > 0.3f;
            if (walk && animState != "walk") PlayAnim("walk", 1f);
            else if (!walk && animState != "idle") PlayAnim("idle", 1f);
            if (walk) anim.speed = Mathf.Clamp(v / Knobs.Get("fight_knocker_walk_clip_ms", 1.8f), 0.5f, 3f); // feet keep up with the ground
        }
    }

    // receives the Knocker A smash clip's import event (frame 30) and hands it to its Gleaner
    public class KnockerAEvents : MonoBehaviour
    {
        public Gleaner g;
        public void Smash() { if (g) g.OnSmash(); }
    }
}
