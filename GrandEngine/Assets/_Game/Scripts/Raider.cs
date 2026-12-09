using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Week plan item 10 (Coder 2, Sat 5 Dec): the raider sim as PLAIN DATA. A Raider is a Siphon, Glowplug or Knocker's brain
    // and state: position, timers, target, loot. Sim.Step steps every Raider at the fixed sim rate (host-authoritative, like the
    // factory). The GameObject (Gleaner) is the view only: it draws the raider between two steps (Sim.Alpha), carries the
    // collider the gun hits, plays tells, flashes and the Knocker A animation, and forwards the old public API to its Raider.
    // The brain is the old Gleaner.Update moved over unchanged: same rules, same knobs, same numbers.
    public sealed partial class Raider
    {
        public static readonly List<Raider> All = new List<Raider>();
        public static float StepMs; // the last sim step's raider cost (ms), for the Fight Gym meter

        public Gleaner view;
        static int nextId;
        public readonly int id = ++nextId; // turret targets (TurretFire: targetId)
        float lastBite = -99f;
        public bool Biting => age - lastBite < 1.2f; // bit a building (or the engine) in the last 1.2 s: a turret shoots these first
        // what the view draws: this step and the one before (the view blends them with Sim.Alpha)
        public Vector3 pos, prevPos;
        public Quaternion rot = Quaternion.identity, prevRot = Quaternion.identity, rootRot = Quaternion.identity;
        public Vector3 bodyOff, prevBodyOff, bodyScale = Vector3.one, prevBodyScale = Vector3.one;
        public float lunge; public int lungeN; // a lunge kick: the view plays it out per frame
        public bool animated, smashHit, dead;

        public bool brute, breach, fleeing, biter, raider;
        public bool hunter; // #36: the hunter (working name Glowplug): wants the Driver, never ore or buildings
        int hState; float hT; Vector3 hFrom, hTo; bool hHit; float orbitDir = 1f; // 0 circle, 1 tell, 2 leap, 3 stuck, 4 dash, 5 cling (player), 6 cling (engine), 7 to the engine
        float dashCd, dashT; Vector3 dashTo; // fight gap 2: the hunter's dash (flank in / jink on the circle)
        public bool fromSump; // C2-A: sent by the Sump (one Sump raid at a time: Fight.SumpRaidLive)
        public bool stray; // retune 2: with stray_biters 0, a stray never goes for the Driver (it wants buffers and spills)
        bool Calm => stray && Knobs.GetI("stray_biters", 0) == 0;
        // E1 (playtest 2026-12-04, Coder 1): shot = they turn on you. A raider you hit drops its ore run and goes for you for
        // fight_hit_aggro_s; raiders within fight_hit_aggro_group_m of it join. A calm stray you shoot fights back too.
        float angryT;
        bool Angry => angryT > 0f;
        void Provoke(bool spread)
        {
            if (hp <= 0f || PackSiphon) return; // push 3: a pack Siphon's anger is the pack's (SiphonPack.cs)
            bool was = Angry;
            angryT = Knobs.Get("fight_hit_aggro_s", 6f); fleeing = false; thinkT = 0f;
            if (!was) Telemetry.Log("raider_aggro", "kind", brute ? "knocker" : hunter ? "hunter" : "siphon", "joined", !spread);
            if (!spread) return;
            float r = Knobs.Get("fight_hit_aggro_group_m", 10f);
            foreach (var g in All) if (g != this && !g.dead && !g.Angry && Flat(g.pos - pos).sqrMagnitude < r * r) g.Provoke(false);
        }
        public Vector3? guardAt; // the herald Knocker: holds this spot by the first nest
        public float chargeT; // a Knocker that is hit charges the Driver
        public float tellT; int knocksDone;
        public int side;
        public float hp;
        public readonly List<OreType> loot = new List<OreType>();
        public Vector3 home;
        object target; Vector3 tpos; bool targetEngine, targetPlayer; // target is a Spill (Component) or a building (plain data)
        float thinkT, actT, age;
        bool viaHole; // wall v3: heading for the raid's break-in hole
        public Building chewTile; // wall v3 gather: the wave's breach tile
        public int front; // R3: the front this raider came from (id + 1, 0 none)
        public int gapKey = -1, gapStage; Vector3 gapA, gapB; Building gapWall; // R3 gap-seek
        int engineBites;

        public int Cap => brute ? 12 : Knobs.GetI("siphon_carry", 8);
        // E3d evolution A: a grown raider (x grown_hp_mult hp, x grown_hit_mult hits; Gleaner.Grow scales and darkens the view). Same AI.
        public bool grown;
        float HitMult => grown ? Knobs.Get("grown_hit_mult", 1.25f) : 1f;
        public float MaxHp => (grown ? Knobs.Get("grown_hp_mult", 2f) : 1f) * BaseHp;
        float BaseHp => ring1 ? (heavy ? Ring1Heavy.Hp : Ring1Enemy.Hp) : ranged ? Knobs.Get("ranged_hp", 15f) : caller ? Knobs.Get("caller_hp", 12f) : brute ? (v2 ? Knobs.Get("knocker_v2_hp", 60f) : Knobs.Get("fight_knocker_hp", 12f)) : hunter ? Knobs.Get("fight_hunter_hp", 6f) : Knobs.Get("fight_siphon_hp", 3f);
        float Speed => ring1 ? (heavy ? Ring1Heavy.Speed : Knobs.Get("ring1_enemy_speed", 7f)) * Ring1Pace.EnemyMult : ranged ? (rBack ? Knobs.Get("ranged_back_speed", 1.5f) : Knobs.Get("ranged_speed", 1.5f)) : caller ? Knobs.Get("caller_speed", 3f) : hunter ? Knobs.Get("fight_hunter_speed", 6f) : brute ? (v2 ? V2Speed : chargeT > 0 ? Knobs.Get("fight_knocker_charge_speed", 6f) : Knobs.Get("fight_knocker_speed", 2.4f)) : fleeing && loot.Count > 0 ? 3.4f : Knobs.Get("fight_siphon_speed", 5f);
        float HitDmg => (brute ? Knobs.Get("fight_knocker_hit", 35f) : Knobs.Get("fight_siphon_hit", 25f)) * HitMult;
        // Knocker size (director 12-05): the model is fight_knocker_model_m tall (5.4) and plays like it. Reach, lunge, the
        // collider and the smash range scale by this over the 2.2 m it was tuned at. 1 for the grey box (fight_knocker_model 0).
        public static float KnockerK => Knobs.Get("fight_knocker_model", 1f) >= 1f ? Mathf.Max(0.5f, Knobs.Get("fight_knocker_model_m", 5.4f) / 2.2f) : 1f;
        float SizeK => brute ? KnockerK : 1f;
        float SwingS => brute ? Knobs.Get("fight_knocker_swing_s", 1.4f) : Knobs.Get("fight_siphon_swing_s", 1f);
        float windT = -1f, windS = 0.3f, backT; bool winding; // Siphon strike: wind-up (the tell; -1 = none), then back off and come again
        public bool Winding => winding;
        public void Smash() { if (winding) smashHit = true; } // the Knocker A smash clip's hit frame (via the view)
        public bool Pouncing => hState == 1 || hState == 2;
        // M1-08 the Kindler (lead-enemy-attacks-v01): clings to the Master (drains them) or to the Engine (the COLD timer x4)
        public bool Clinging => hState == 5 || hState == 6;
        public bool OnEngine => hState == 6;
        public Engineer clingOn; // the player it hangs on
        static int clingsSet;
        public static int ClingsNow() { int n = 0; foreach (var r in All) if (!r.dead && r.Clinging) n++; return n; }
        public bool Stuck => hState == 3;

        public Raider(Vector3 at, int side, bool brute, bool breach, bool hunter)
        {
            pos = prevPos = home = new Vector3(at.x, 0, at.z);
            this.side = side; this.brute = brute; this.breach = breach; this.hunter = hunter;
            hp = MaxHp;
        }

        static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
        void Lunge(float v) { lunge = v; lungeN++; }

        // C2-A (Lead 12-07): a drill is picked by kind or base class, not by the old vein Drill class, so Coder 1's BurnerDrill
        // (BKind.Drill, a new class) is robbed and bitten too. What it holds and how one is taken go through these two hooks: the
        // default reads the BurnerDrill's held stack (its output slot) or the old Drill's buffer. Tests may swap them.
        public static bool IsDrill(Building b) => b != null && (b.kind == BKind.Drill || b is Drill);
        // C2-B: what Siphons rob in the new factory (the Engine trays are gone): spills, chests, drill and smelter contents, loaded belts
        public static bool HoldsLoot(Building b) => IsDrill(b) || b is Smelter;
        public static System.Func<Building, int> DrillHeld = DefaultHeld;
        public static System.Func<Building, OreType?> DrillTake = DefaultTake;
        public static int DefaultHeld(Building b) => b is BurnerDrill bd ? bd.outN : b is Smelter sm ? sm.outN + sm.oreN + sm.fuelN : b is Drill d ? d.buffer.Count : 0;
        public static OreType? DefaultTake(Building b)
        {
            OreType o;
            if (b is BurnerDrill bd) return bd.TakeOne(1, out o) ? o : (OreType?)null;
            if (b is Smelter sm) return sm.TakeOne(2, out o) || sm.TakeOne(0, out o) || sm.TakeOne(1, out o) ? o : (OreType?)null; // bars, then ore, then coal
            return b is Drill d && d.buffer.Count > 0 ? d.Steal() : (OreType?)null;
        }

        // ---------------- the sim step (Sim.Step calls this once per fixed step) ----------------
        public static void StepAll(float dt)
        {
            Warmth.Step(dt); // C2-A: the warmth field and the Sump, on the fixed step
            PackStep(dt);
            if (All.Count == 0) { StepMs = 0f; if (clingsSet > 0) EngineCore.Clings = clingsSet = 0; RangedShells.Step(dt); return; } // M1-08: clear only a count this step wrote
            var t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            // the brain runs at fight_raider_hz (60) inside each sim step: its timers (wind-ups, tells, think) were tuned
            // per frame, and at the sim's 20 Hz every state change rounded up to 50 ms (a Siphon's strike cycle ran ~0.15 s long)
            int sub = Mathf.Clamp(Mathf.CeilToInt(Knobs.Get("fight_raider_hz", 60f) * dt - 0.001f), 1, 8);
            float sdt = dt / sub;
            for (int i = All.Count - 1; i >= 0; i--)
            {
                if (i >= All.Count) continue;
                var r = All[i];
                if (r.dead || r.view == null) { All.RemoveAt(i); continue; } // the view went with its scene
                r.prevPos = r.pos; r.prevRot = r.rot; r.prevBodyOff = r.bodyOff; r.prevBodyScale = r.bodyScale;
            }
            RangedShells.Step(dt); // E3f: the shells in flight
            for (int k = 0; k < sub; k++)
                for (int i = All.Count - 1; i >= 0; i--)
                {
                    if (i >= All.Count) continue;
                    var r = All[i];
                    if (!r.dead && r.view != null) r.Tick(sdt);
                }
            EngineCore.Clings = clingsSet = ClingsNow(); // M1-08: Systems M1 v02 s5, the COLD timer drains x cling_cold_mult while any Kindler clings
            StepMs = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000f / System.Diagnostics.Stopwatch.Frequency;
        }

        void Tick(float dt)
        {
            if (dt <= 0) return;
            age += dt;
            if (angryT > 0f) angryT -= dt;
            bodyOff = Vector3.zero;
            if (stunT > 0f) { stunT -= dt; return; } // the wrench's stun
            if (ring1) { Ring1Tick(dt); return; } // R6a: the ring 1 walker's own brain (Ring1Enemy.cs)
            var en = Gleaner.Target(pos); var p = pos;
            bool playerOk = en && !en.Dead;
            float pd = playerOk ? Flat(en.transform.position - p).magnitude : 999f;
            if (caller) { CallerTick(en, playerOk, pd, dt); return; }
            if (ranged) { RangedTick(en, playerOk, pd, dt); return; }
            actT -= dt;
            if (v2 && V2Tick(en, playerOk, pd, dt)) return; // Knocker v2 (Fight Gym only): KnockerV2.cs
            // the charge tell: stand, face the Driver, knock three times, then charge
            if (tellT > 0)
            {
                float tell = Gleaner.TellS, el = tell - tellT;
                while (knocksDone < Gleaner.TellKnocks && el >= Gleaner.KnockAt(knocksDone, tell)) { knocksDone++; Lunge(0.35f); }
                if (playerOk) { var to = Flat(en.transform.position - p); if (to.sqrMagnitude > 0.01f) rot = rootRot = Quaternion.LookRotation(to); }
                tellT -= dt;
                if (tellT <= 0) { tellT = 0; view.SetTell(false); if (playerOk && hp > 0) { chargeT = Gleaner.ChargeTime; Telemetry.Log("knocker_charge"); } }
                return;
            }
            // a charging Knocker rushes the Driver; the first contact hits hard and shoves
            if (chargeT > 0)
            {
                chargeT -= dt;
                if (!playerOk) chargeT = 0;
                else if (pd < 1.8f)
                {
                    chargeT = 0; actT = 1.4f; Lunge(1f); Sfx.Bite();
                    en.Hurt(Gleaner.ChargeHit * HitMult); en.Knock(Flat(en.transform.position - p).normalized * Gleaner.ChargeKnock);
                    Telemetry.Log("knocker_charge_hit");
                }
                else { MoveTo(en.transform.position, dt, true); return; }
            }
            if (hunter) { HunterTick(en, playerOk, pd, dt); return; }
            if (PackTick(en, playerOk, pd, dt)) return; // M1-05 push 3: angry / downed / helping (SiphonPack.cs)
            // Siphon: after a strike it backs off for fight_siphon_backoff_s, then comes again
            if (backT > 0f)
            {
                backT -= dt;
                if (playerOk && !brute) { var away = Flat(p - en.transform.position); if (away.sqrMagnitude > 0.01f && Free(p, away.normalized)) { Step(away.normalized, dt, 0.7f); return; } }
                backT = 0f;
            }
            // the strike: a short wind-up (crouch + lunge back, the tell), then the hit if the Driver is still in reach
            float reachM = brute ? (v2 ? Knobs.Get("knocker_v2_smash_reach_m", 4f) : 2.3f * KnockerK) : 1.5f;
            if (winding)
            {
                windT -= dt; Face(playerOk ? en.transform.position : p + rot * Vector3.forward);
                if (animated) { if (!smashHit && windT > -0.6f) return; } // Knocker A: the smash clip's event lands it (0.6 s fallback)
                else
                {
                    float wk = 1f - Mathf.Clamp01(windT / Mathf.Max(0.01f, windS)); // the crouch deepens up to the strike
                    bodyScale = Vector3.Lerp(Vector3.one, new Vector3(1.15f, 0.72f, 1.05f), wk);
                    if (windT > 0f) return;
                }
                winding = smashHit = false; windT = -1f; view.SetTell(false); bodyScale = Vector3.one; actT = SwingS; Lunge(animated ? 0f : 1f); Sfx.Bite();
                if (v2) V2Smashes++;
                if (playerOk && pd < (v2 ? Knobs.Get("knocker_v2_smash_reach_m", 4f) + 0.5f : Knobs.Get(brute ? "fight_knocker_lunge_m" : "fight_siphon_lunge_m", brute ? 3f : 2.2f) * SizeK)) { en.Hurt(HitDmg); Telemetry.Log("raider_hit", "kind", brute ? "knocker" : "siphon", "dmg", HitDmg); }
                if (!brute) backT = Knobs.Get("fight_siphon_backoff_s", 1.2f);
                return;
            }
            if (playerOk && pd < reachM && (!Calm || Angry) && (brute || !Thief))
            {
                Face(en.transform.position);
                if (actT <= 0)
                {
                    windS = windT = Knobs.Get(brute ? "fight_knocker_windup_s" : "fight_siphon_windup_s", brute ? 0.45f : 0.3f); winding = true; smashHit = false; view.SetTell(true);
                    if (animated) view.PlayAnim("smash", Knobs.Get("fight_knocker_smash_sync", 1f) >= 1f ? Mathf.Clamp(view.SmashEvtS / windS, 0.5f, 4f) : 1f); // the clip's hit frame lands at the end of the wind-up
                }
                return;
            }
            if (guardAt.HasValue && !fleeing)
            {
                if (playerOk && pd < 18f) { MoveTo(en.transform.position, dt); return; }
                if (Flat(guardAt.Value - p).magnitude > 1.5f) MoveTo(guardAt.Value, dt);
                return;
            }
            if (!fleeing && KneelTick(dt)) return; // M1-08b: the Siphon kneels at a running fire
            if (fleeing)
            {
                // M1-08 (lead-enemy-attacks-v01): cornered with a full sack, a Siphon swings its claws once, then runs
                if (!brute && Thief && !clawed && loot.Count >= Cap && playerOk && pd < Knobs.Get("fight_siphon_corner_m", 1.6f)
                    && Vector3.Dot(Flat(home - p).normalized, Flat(en.transform.position - p).normalized) > 0.3f)
                {
                    clawed = true; Face(en.transform.position);
                    windS = windT = Knobs.Get("fight_siphon_windup_s", 0.3f); winding = true; smashHit = false; view.SetTell(true);
                    Telemetry.Log("siphon_cornered");
                    return;
                }
                MoveTo(home, dt);
                if (Flat(home - pos).magnitude < 1.2f) Escape();
                return;
            }
            if (!breach && age > 150f && !Angry && !wrecking) { fleeing = true; return; } // a raid doesn't hang around forever (a wrecker stays until killed)
            thinkT -= dt;
            if (thinkT <= 0) { thinkT = 0.8f; Think(en, pd); }
            if (fleeing) return;
            if (!idle) idleT = 0f;
            else // M1-05 1b (lead-enemy-attacks-v01: a Siphon is a thief only): nothing to steal, it waits at the warm edge, then goes home empty
            {
                idleT += dt;
                if (idleT >= Knobs.Get("siphon_idle_leave_s", 12f)) { idle = false; fleeing = true; Telemetry.Log("siphon_idle_leave", "s", idleT); return; }
                var ec = EngineCore.I ? EngineCore.I.transform.position : Vector3.zero; var c = pos - ec;
                if (Power.HeatS(c.x, c.z) < 0f && Flat(c).magnitude > EngineCore.Half + 6f) MoveTo(ec, dt); else Face(ec);
                return;
            }
            if (targetPlayer && playerOk) tpos = en.transform.position;
            float reach = (targetEngine ? 0.6f : targetPlayer ? 1.2f : TargetReach()) + 0.8f * (SizeK - 1f); // a big Knocker smashes from further out
            if (Flat(tpos - p).magnitude > reach) { MoveTo(tpos, dt); return; }
            Face(tpos);
            if (targetPlayer) return;
            if (targetEngine) { if (actT <= 0) { actT = breach ? 1.5f : 1f; BiteEngine(); } return; }
            if (actT <= 0)
            {
                actT = 0.25f;
                if (wrecking && target is Building wb) // M1-05 push 2: a Siphon with no loot left wrecks the factory
                {
                    if (!wb.Alive || wb.wrecked) { thinkT = 0; target = null; wrecking = false; }
                    else { actT = Knobs.Get("siphon_wreck_period_s", 2.5f); Cmds.DamageBuilding(wb.id, Knobs.Get("siphon_wreck_dmg", 5f) * HitMult, DmgSource.Gleaner); lastBite = age; Lunge(1f); Sfx.Bite(); }
                }
                else if (target is Building tb && IsTurret(tb)) // a Knocker smashing a turret
                {
                    if (!tb.Alive || tb.wrecked) { thinkT = 0; target = null; }
                    else { actT = SwingS; Cmds.DamageBuilding(tb.id, Knobs.Get("knocker_turret_dmg", 10f) * HitMult, DmgSource.Brute); lastBite = age; Lunge(1f); Sfx.Bite(); Telemetry.Log("knocker_turret_hit"); }
                }
                else if (target is Building bd && IsDrill(bd) && bd.Alive && !bd.wrecked && DrillHeld(bd) == 0 && !Calm) { actT = 1f; Cmds.DamageBuilding(bd.id, 1f, DmgSource.Gleaner); lastBite = age; Lunge(1f); Sfx.Bite(); } // the drill itself (a sim command, lands next step)
                else if (!TakeOne()) { thinkT = 0; target = null; } // 1c: a pile ran dry: think again (the next loot if any, else home with what it has)
                else if (loot.Count >= Cap) fleeing = true;
            }
        }

        void Think(Engineer en, float pd)
        {
            targetPlayer = false; targetEngine = false; target = null; idle = false; wrecking = false;
            bool playerOk = en && !en.Dead;
            bool thief = !brute && Thief; // M1-08: a Siphon is a thief, it never hunts the Master
            if (Angry && playerOk && !thief) { targetPlayer = true; return; } // E1
            if (breach)
            {
                if (playerOk && pd < 14f && !thief) { targetPlayer = true; return; }
                targetEngine = true; tpos = Fight.WallPoint(side, pos); return;
            }
            if (loot.Count >= Cap) { fleeing = true; return; }
            if (brute && !guardAt.HasValue) { var tu = NearestTurret(pos, Knobs.Get("knocker_turret_m", 40f)); if (tu != null) { target = tu; tpos = tu.Centre; return; } } // turrets first (E3 §9)
            if (brute && !guardAt.HasValue) { int bs0 = NearestOpen(pos); if (bs0 >= 0) { targetEngine = true; tpos = Fight.WallPoint(bs0, pos); return; } } // raid addendum B: Knockers wreck their way to the engine
            if (biter && playerOk && !thief) { targetPlayer = true; return; }
            if (!brute && !thief && !Calm && playerOk && pd < Knobs.Get("fight_siphon_aggro_m", 12f)) { targetPlayer = true; return; } // E2 12 m
            var p = pos;
            if (!brute && !hunter) { SiphonThink(p); return; } // M1-05 push 2: the Siphon's own pick
            float bd = float.MaxValue;
            foreach (var pl in Spill.All) { if (!pl || pl.ore.Count == 0) continue; float d = Flat(pl.transform.position - p).sqrMagnitude; if (d < bd) { bd = d; target = pl; tpos = pl.transform.position; } }
            if (target != null) return;
            foreach (var c in Chest.All) { if (c == null || c.wrecked || c.items.Count == 0) continue; float d = Flat(c.Centre - p).sqrMagnitude; if (d < bd) { bd = d; target = c; tpos = c.Centre; } }
            if (target != null) return;
            foreach (var dr in Grid.all) { if (!IsDrill(dr) || dr.wrecked || DrillHeld(dr) == 0) continue; float d = Flat(dr.Centre - p).sqrMagnitude; if (d < bd) { bd = d; target = dr; tpos = dr.Centre; } }
            if (target != null) return;
            if (!Calm) foreach (var dr in Grid.all) { if (!IsDrill(dr) || dr.wrecked) continue; float d = Flat(dr.Centre - p).sqrMagnitude; if (d < bd) { bd = d; target = dr; tpos = dr.Centre; } } // an empty drill gets bitten
            if (target != null) return;
            if (loot.Count > 0) { GoHome("loot_gone"); return; } // 1c: nothing left to take: home with what it carries
            // M1-05 1b: an M1 Siphon never bites the Engine (siphon_bite_engine 0): with nothing to steal it idles (re-checks each think)
            if (!brute && !hunter && Knobs.GetI("siphon_bite_engine", 0) == 0) { idle = true; return; }
            // nothing lying around: go for the engine's winnings at the nearest open side
            int best = NearestOpen(p);
            if (best < 0) { fleeing = true; return; }
            targetEngine = true; tpos = Fight.WallPoint(best, p);
        }

        // Coder 1's Turret (a Building, Turret.cs): matched by type name so this compiles before Turret.cs lands and works once it does
        public static bool IsTurret(Building b) => b != null && b.GetType().Name == "Turret";
        // spec E3 §9: the Knocker goes for a turret first (the nearest live one within knocker_turret_m)
        static Building NearestTurret(Vector3 p, float range)
        {
            Building best = null; float bd = range * range;
            foreach (var b in Grid.all) { if (!IsTurret(b) || b.wrecked) continue; float d = Flat(b.Centre - p).sqrMagnitude; if (d < bd) { bd = d; best = b; } }
            return best;
        }

        // M1-05 push 2: the Kindler picks the warmest body within kindler_seek_m: a lit Master (3) > a Siphon's lantern (1) > a dark
        // Master (0, only within hide_lose_m). With no body, the nearest running machine. Hide (M1 has no crouch): a Master dark and still
        // for hide_still_s beyond hide_lose_m loses it; it searches the last spot for hunter_search_s, then takes the next warm target.
        // False = hunt the Master (the old code runs).
        bool KindlerSeek(Engineer en, float pd, float dt)
        {
            float seekM = Knobs.Get("kindler_seek_m", 40f);
            if (seekM <= 0f) return false;
            var p = pos; float loseM = Knobs.Get("hide_lose_m", 8f);
            bool dark = DarkRead.IsDark(en.id);
            bool hidden = dark && DarkRead.StillFor(en.id) >= Knobs.Get("hide_still_s", 3f) && pd > loseM;
            bool sees = !hidden && (dark ? pd <= loseM || tracking : pd <= seekM);
            if (sees)
            {
                if (seek != 0) Telemetry.Log("kindler_seek", "on", "master", "m", pd);
                tracking = true; searchT = 0f; seek = 0;
                if (!dark || pd <= loseM) lastSeen = Flat(en.transform.position); // the last spot it SAW you (lit or close): go dark, slip away, freeze
                return false;
            }
            if (tracking)
            {
                tracking = false; searchT = Knobs.Get("hunter_search_s", 10f); Fight.ReleasePounce(view);
                Telemetry.Log("kindler_lost", "m", pd, "hidden", hidden);
            }
            if (searchT > 0f)
            {
                searchT -= dt;
                if (Flat(lastSeen - p).magnitude > 1.2f) MoveTo(lastSeen, dt);
                else Face(lastSeen + Quaternion.Euler(0f, age * 90f, 0f) * Vector3.forward); // turns about, looking
                return true;
            }
            // the next warm target: a Siphon's lantern
            Raider best = null; float bd = seekM * seekM;
            foreach (var g in All) { if (g == this || g.dead || g.hunter || g.brute || !g.raider) continue; float d = Flat(g.pos - p).sqrMagnitude; if (d < bd) { bd = d; best = g; } }
            if (best != null)
            {
                if (seek != 1) { seek = 1; Telemetry.Log("kindler_seek", "on", "lantern", "m", Mathf.Sqrt(bd)); }
                if (bd > 9f) MoveTo(best.pos, dt); else Face(best.pos);
                return true;
            }
            if (HeatSeek.Nearest(p, seekM, out var mp))
            {
                if (seek != 2) { seek = 2; Telemetry.Log("kindler_seek", "on", "machine", "m", Flat(mp - p).magnitude); }
                if (Flat(mp - p).magnitude > 2f) MoveTo(mp, dt); else Face(mp);
                return true;
            }
            if (ClingOn && EngineCore.I) { if (seek != 3) { seek = 3; Telemetry.Log("kindler_seek", "on", "engine"); } hState = 7; return true; } // nothing warm: the Engine
            return false;
        }

        // M1-05 push 2 (Director lock 19:13, sys-siphon-take-ore): the NEAREST loot of any kind (a heap, a chest, a drill buffer, a loaded
        // belt tile, the ORE half of the Engine's tray), re-picked each think and when the target empties. Never the fuel chamber, the pack,
        // the Master or the Engine itself. A sack with something in it goes home once no loot is left; an empty one wrecks the nearest
        // factory building, then the next (siphon_wreck_when_empty). With nothing at all it waits, then leaves (siphon_idle_leave_s).
        void SiphonThink(Vector3 p)
        {
            float bd = float.MaxValue;
            void Try(object t, Vector3 at) { float d = Flat(at - p).sqrMagnitude; if (d < bd) { bd = d; target = t; tpos = at; } }
            foreach (var pl in Spill.All) if (pl && pl.ore.Count > 0) Try(pl, pl.transform.position);
            foreach (var c in Chest.All) if (c != null && !c.wrecked && c.items.Count > 0) Try(c, c.Centre);
            bool belts = Knobs.GetI("siphon_rob_belts", 1) == 1;
            foreach (var b in Grid.all)
            {
                if (b == null || b.wrecked) continue;
                if (HoldsLoot(b)) { if (DrillHeld(b) > 0) Try(b, b.Centre); }
                else if (belts && b is BeltTile bt && bt.Count > 0) Try(bt, bt.Centre);
            }
            if (Knobs.GetI("siphon_take_ore_tray", 0) == 1 && EngineCore.I && EngineCore.I.SiphonOreLeft > 0) Try(TrayTarget, Fight.WallPoint(NearestSide(p), p, 1.2f));
            if (target != null) return;
            if (loot.Count > 0) { GoHome("loot_gone"); return; } // 1c: nothing left to take: home with what it carries
            if (Knobs.GetI("siphon_wreck_when_empty", 1) == 1)
            {
                foreach (var b in Grid.all) if (b != null && !b.wrecked && !(b is EngineDock)) Try(b, b.Centre);
                if (target != null) { if (!wrecked0) { wrecked0 = true; Telemetry.Log("siphon_wreck", "kind", ((Building)target).kind.ToString()); } wrecking = true; return; }
                if (Knobs.GetI("siphon_home_when_yard_gone", 1) == 1) { GoHome("yard_gone"); return; } // Director (dir-siphon-pack-v01): every factory building is gone: home
                idle = true; return;
            }
            if (Knobs.GetI("siphon_bite_engine", 0) == 0) { idle = true; return; } // 1b: nothing at all: wait at the warm edge, then leave
            int best = NearestOpen(p);
            if (best < 0) { fleeing = true; return; }
            targetEngine = true; tpos = Fight.WallPoint(best, p);
        }
        bool wrecked0; // telemetry: the first time this Siphon turns on the factory

        static readonly object TrayTarget = new object(); // M1-05 push 2: the Engine's ore tray (not a Building or a Spill)
        static int NearestSide(Vector3 p)
        {
            int best = 0; float bs = float.MaxValue;
            for (int s = 0; s < 4; s++) { float d = Flat(Fight.WallPoint(s, p) - p).sqrMagnitude; if (d < bs) { bs = d; best = s; } }
            return best;
        }

        static int NearestOpen(Vector3 p)
        {
            int best = -1; float bs = float.MaxValue;
            for (int s = 0; s < 4; s++) { if (!Fight.Open[s]) continue; float d = Flat(Fight.WallPoint(s, p) - p).sqrMagnitude; if (d < bs) { bs = d; best = s; } }
            return best;
        }

        float TargetReach()
        {
            if (target is Building d && HoldsLoot(d) && !wrecking) return Mathf.Max(d.size.x, d.size.y) * 0.5f + 0.9f;
            if (target is Chest) return 1.2f;
            if (wrecking && target is Building wb) return Mathf.Max(wb.size.x, wb.size.y) * 0.5f + 0.9f;
            if (target is Building tb && IsTurret(tb)) return tb.size.x * 0.5f + 1.2f;
            return 0.9f;
        }

        bool TakeOne()
        {
            string from;
            if (target is Spill pl) { if (!pl || pl.ore.Count == 0) return false; loot.Add(pl.TakeOne()); from = "spill"; }
            else if (target is Chest c) { if (!c.Alive || c.wrecked || c.items.Count == 0) return false; loot.Add(c.Steal()); from = "chest"; }
            else if (target is Building d && HoldsLoot(d)) { if (!d.Alive || d.wrecked) return false; var o = DrillTake(d); if (o == null) return false; loot.Add(o.Value); from = "buffer"; }
            else if (target is BeltTile bt) { if (!bt.Alive || bt.wrecked || bt.Count == 0) return false; loot.Add(bt.TakeFront()); from = "belt"; }
            else if (ReferenceEquals(target, TrayTarget)) { var e = EngineCore.I; if (!e || !e.SiphonOre(out var ot)) return false; loot.Add(ot); from = "ore_tray"; }
            else return false;
            if (raider) Telemetry.Log("siphon_take", "from", from, "ore", loot[loot.Count - 1].ToString());
            Lunge(0.6f);
            view.ShowSack();
            return true;
        }

        void BiteEngine()
        {
            var eng = EngineCore.I;
            if (!eng) return;
            Fight.Bites++; lastBite = age;
            if (!breach)
                for (int k = 0; k < 2 && loot.Count < Cap && eng.Dock.TakeLast(out var bar); k++) loot.Add(bar); // the newest bars, off the engine dock
            Fight.Crack(Fight.BiteCrack);
            Lunge(1f); Sfx.Bite();
            view.ShowSack();
            engineBites++;
            if (!breach && (loot.Count >= Cap || engineBites >= 4)) fleeing = true;
        }

        // Walk straight at dest. A building in the way gets bitten (Gleaners only bite tall things; Brutes smash all).
        // PF-7 item 7: the slide round the Engine keeps its way (Across is always the same way round) until it has been off the wall
        // for 2 s. It was re-picked each step by the sign of dot(dest - p, across): with the target behind the Engine that dot
        // crosses 0 at the middle of the wall, so the raider swung back and forth there until its time ran out and it went home.
        int engSlide; float engTouch = -99f;
        Vector3 EngineSlide(Vector3 p, Vector3 dest)
        {
            var a = Fight.Across(Fight.SideOfPos(p));
            if (engSlide == 0 || age - engTouch > 2f) engSlide = Vector3.Dot(dest - p, a) >= 0f ? 1 : -1;
            engTouch = age; return a * engSlide;
        }
        void MoveTo(Vector3 dest, float dt, bool rush = false)
        {
            var p = pos;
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
                    if (ahead is EngineDock) dir = EngineSlide(p, dest);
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
                    dir = EngineSlide(p, dest); // slide along the engine wall toward the destination
                }
                else
                {
                    Face(ahead.Centre);
                    if (actT <= 0) { actT = 1f; if (ahead is Wall) Fight.Chewed(ahead, view); Cmds.DamageBuilding(ahead.id, brute ? 5f : 1f, brute ? DmgSource.Brute : DmgSource.Gleaner); lastBite = age; Lunge(1f); Sfx.Bite(); }
                    return;
                }
            }
            if (!brute && Thief && !PackAngry) Shoulder(dir);
            Step(dir, dt);
        }

        // M1-08 (lead-enemy-attacks-v01): a Master in a Siphon's way gets shouldered aside (knockback + small damage), it doesn't stop
        static bool Thief => Knobs.GetI("fight_siphon_thief", 1) == 1;
        public bool idle; public float idleT;
        // M1-05 push 2 (Lead 12-06): a Siphon going home logs why (loot_gone: nothing left to take, home with what it carries;
        // yard_gone: no factory building left). The first yard_gone of a raid is noted in the bot report too.
        public static int HomeYardGone, HomeLootGone;
        void GoHome(string why)
        {
            fleeing = true;
            if (why == "yard_gone") { if (HomeYardGone++ == 0) Fight.Note("SIPHONS HOME: every factory building is destroyed"); } else HomeLootGone++;
            Telemetry.Log("siphon_home", "why", why, "loot", loot.Count, "age_s", age);
        }
        public bool wrecking; // M1-05 push 2 (Director 19:13): no loot left anywhere, so it is wrecking a factory building
        // M1-05 push 2 (one page v03 §6): the Kindler's warm target. tracking = it has the Master; searchT > 0 = it lost them and
        // searches lastSeen; seek = what it goes for now (0 Master, 1 a Siphon's lantern, 2 a running machine, 3 the Engine)
        public bool tracking; public float searchT; public Vector3 lastSeen; public int seek = -1; // M1-05 1b: a Siphon with nothing to steal, waiting at the warm edge
        // M1-08b Siphon kneel (Lead call on lead-enemy-attacks-v01, "kneels 5 s at a running fire"): once per raid, when a Siphon
        // first reaches the warm ring's edge on its way in (the moving edge on its side, Power.HeatS), it kneels fight_siphon_kneel_s
        // facing the Engine, then rushes the coal as before. Only the Engine's fire counts, and only while Running: a COLD Engine
        // (or a ring at zero) gets no kneel, so it is easier to rob. It can be shot while kneeling; a hit does not break the kneel.
        public static int Kneels; // telemetry/tests: kneels started
        public bool kneelDone; public float kneelT; public bool Kneeling => kneelT > 0f;
        static readonly Vector3 KneelScale = new Vector3(1.12f, 0.62f, 1.05f);
        public bool KneelTick(float dt)
        {
            var eng = EngineCore.I;
            if (kneelT > 0f)
            {
                kneelT -= dt;
                if (eng) Face(eng.transform.position);
                bodyScale = kneelT > 0f ? KneelScale : Vector3.one;
                return kneelT > 0f;
            }
            if (kneelDone || !eng) return false;
            var c = pos - eng.transform.position;
            if (!StartKneel(Power.HeatS(c.x, c.z), eng.Running)) return false;
            Face(eng.transform.position);
            return true;
        }
        // heatS: signed metres inside the warm edge (Power.HeatS; -1000 when the ring is at zero); running: the Engine's fire is in
        public bool StartKneel(float heatS, bool running)
        {
            if (kneelDone || brute || hunter || Knobs.GetI("fight_siphon_kneel", 1) == 0) return false;
            if (heatS < 0f) return false; // still outside the edge (or the ring is at zero: never reached)
            kneelDone = true; // the edge is reached once: a cold Engine there means no kneel at all
            if (!running) { Telemetry.Log("siphon_no_kneel_cold"); return false; }
            kneelT = Knobs.Get("fight_siphon_kneel_s", 5f); Kneels++; bodyScale = KneelScale;
            Telemetry.Log("siphon_kneel", "s", kneelT);
            return true;
        }
        bool clawed; float shoulderAt = -99f;
        void Shoulder(Vector3 dir)
        {
            if (age - shoulderAt < Knobs.Get("fight_siphon_shoulder_cd_s", 1f)) return;
            var en = Gleaner.Target(pos);
            if (!en || en.Dead) return;
            var to = Flat(en.transform.position - pos);
            if (to.magnitude > Knobs.Get("fight_siphon_shoulder_m", 1.1f) || Vector3.Dot(to.normalized, dir) < 0.5f) return;
            shoulderAt = age;
            var side = Vector3.Cross(Vector3.up, dir); if (Vector3.Dot(to, side) < 0f) side = -side; // shoved off the line, to the side they stand on
            en.Knock((dir * 0.5f + side).normalized * Knobs.Get("fight_siphon_shoulder_knock", 5f));
            en.Hurt(Knobs.Get("fight_siphon_shoulder_dmg", 4f) * HitMult);
            Lunge(0.6f);
            Telemetry.Log("siphon_shoulder");
        }

        // HARD-1: ring 1 chasing turns at most ring1_enemy_turn_dps (90): it runs faster than you but you can sidestep it.
        // 0 = the old turn-on-the-spot Step.
        void R1Step(Vector3 want, float dt)
        {
            float tdps = Knobs.Get("ring1_enemy_turn_dps", 90f);
            if (tdps <= 0f) { Step(want, dt); return; }
            var fwd = rot * Vector3.forward; fwd.y = 0f;
            if (fwd.sqrMagnitude < 1e-6f) fwd = want; else fwd.Normalize();
            var h = Vector3.RotateTowards(fwd, want, tdps * Mathf.Deg2Rad * dt, 0f); h.y = 0f; h.Normalize();
            // PLAY-0: at full speed the turn circle (7 m/s at 90 deg/s = 4.5 m) is wider than the strike reach (1.6 m), so a player who
            // stood still inside it was circled forever and never hit. It brakes while it turns hard: down to ring1_enemy_turn_brake of
            // its speed with the target square to it or behind (1 = no brake). A sidestep still makes it overshoot.
            float brake = Mathf.Clamp01(Knobs.Get("ring1_enemy_turn_brake", 0.3f));
            pos += h * Speed * DragMult * R1FlinchMult * Mathf.Lerp(brake, 1f, Mathf.Clamp01(Vector3.Dot(fwd, want))) * dt; // FUN-1: the flinch
            rot = Quaternion.LookRotation(h);
        }
        void Step(Vector3 dir, float dt, float mult = 1f)
        {
            pos += dir * Speed * mult * DragMult * dt;
            rot = Quaternion.Slerp(rot, Quaternion.LookRotation(dir), 1f - Mathf.Exp(-10f * dt));
        }

        // ---------------- #36 the hunter ----------------
        // Circles the Driver at 6-8 m. One hunter at a time holds the pounce token (Fight): it closes in, crouches with its
        // head glowing for 0.5 s (hiss), then leaps 4 m in a straight line; a hit does 12, then it is stuck 1.5 s either way.
        // Up close it bites (6/s). While the Driver is down it guards the nearest Siphon. It never touches ore or buildings.
        void HunterTick(Engineer en, bool playerOk, float pd, float dt)
        {
            var p = pos;
            bodyScale = Vector3.one;
            if (!fleeing && age > 150f) fleeing = true;
            if (fleeing && (Clinging || hState == 7)) DropOff(); // the raid is over: it lets go and goes home
            if (fleeing && hState == 0)
            {
                Fight.ReleasePounce(view);
                MoveTo(home, dt);
                if (Flat(home - pos).magnitude < 1.2f) Escape();
                return;
            }
            float pounceM = Knobs.Get("fight_hunter_pounce_m", 10f);
            if (dashCd > 0f) dashCd -= dt;
            if (hState == 4) // the dash: fast, straight, ends early against a building
            {
                dashT -= dt;
                var d = Flat(dashTo - p); float step = Knobs.Get("fight_dash_speed", 14f) * dt;
                bool free = d.sqrMagnitude > 0.0001f && Free(p, d.normalized);
                if (free) { var m = d.normalized * Mathf.Min(step, d.magnitude); pos = p + m; rot = Quaternion.LookRotation(d.normalized); }
                bodyScale = new Vector3(0.9f, 0.85f, 1.25f); // stretched low: reads as a burst
                if (!free || d.magnitude <= step || dashT <= 0f) hState = 0;
                return;
            }
            if (hState == 5) { ClingPlayerTick(en, playerOk, dt); return; }
            if (hState == 6) { bodyOff = new Vector3(0f, 0.6f, 0f); bodyScale = new Vector3(1f, 0.85f, 1.05f); return; } // on the Engine: stays until knocked off
            if (hState == 7) // the Master is down (or it found no opening): it goes to cling to the Engine
            {
                if (playerOk && pd < pounceM) { hState = 0; return; } // the Master is back and close: hunt again
                var at = Fight.WallPoint(Fight.SideOfPos(p), p, 0.9f);
                if (Flat(at - p).magnitude > 1.2f) { MoveTo(at, dt); return; }
                hState = 6; Face(EngineCore.I ? EngineCore.I.transform.position : Vector3.zero); view.HeadGlow(true); Lunge(1f); Sfx.Bite();
                Telemetry.Log("kindler_cling", "on", "engine");
                return;
            }
            if (hState == 1) // the tell: crouch, head glows, hiss
            {
                hT -= dt;
                float hk = 1f - Mathf.Clamp01(hT / Mathf.Max(0.01f, CrouchS));
                bodyScale = Vector3.Lerp(new Vector3(1.04f, 0.85f, 1f), new Vector3(1.12f, 0.62f, 1.05f), hk); // coils deeper to the leap
                Face(p + hTo); // the aim is locked when the tell starts: a dash during the tell dodges
                // M1-08: the tell sound's click sits 0.5 s in: start it so the click lands on the leap
                if (!tellSfx && hT <= 0.5f) { tellSfx = true; if (!FightSfx.KindlerTell()) Sfx.Squeal(false); }
                if (hT <= 0f)
                {
                    hFrom = p; hTo = p + hTo * pounceM; hT = 0f; hHit = false; hState = 2;
                    if (!FightSfx.KindlerPounce()) Sfx.Bite(); Lunge(1f);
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
                else pos = np;
                bodyOff = new Vector3(0, Mathf.Sin(hT * Mathf.PI) * 0.7f, 0);
                // test the whole path this step, not just the end
                if (!hHit && playerOk && SegDist(p, pos, en.transform.position) < Knobs.Get("fight_hunter_pounce_reach_m", 1.1f))
                {
                    hHit = true;
                    if (ClingOn && Rolling(en)) { hRolled = true; Telemetry.Log("kindler_rolled"); } // M1-08: a roll dodges the leap
                    else if (ClingOn)
                    {
                        // M1-08: the Kindler lands on the Master and clings (lead-enemy-attacks-v01)
                        float dmg = Knobs.Get("fight_kindler_leap_dmg", 8f) * Gleaner.HunterDmgMult * HitMult;
                        en.Hurt(dmg);
                        Telemetry.Log("hunter_pounce", "hit", true, "dmg", dmg);
                        StartCling(en);
                        return;
                    }
                    else
                    {
                        float dmg = Knobs.Get("fight_hunter_pounce_dmg", 25f) * Gleaner.HunterDmgMult * HitMult;
                        en.Hurt(dmg); en.Knock(Flat(hTo - hFrom).normalized * 6f);
                        Telemetry.Log("hunter_pounce", "hit", true, "dmg", dmg);
                    }
                }
                if (hT >= 1f)
                {
                    if (!hHit || hRolled) Telemetry.Log("hunter_pounce", "hit", false);
                    hRolled = false;
                    hState = 3; hT = Knobs.Get("hunter_recover_s", 1.5f); view.HeadGlow(false);
                }
                return;
            }
            if (hState == 3) // stuck after the leap: the moment to shoot it
            {
                hT -= dt;
                bodyScale = new Vector3(1.05f, 0.8f, 1f);
                if (hT <= 0f) { hState = 0; Fight.ReleasePounce(view); }
                return;
            }
            if (!playerOk && ClingOn && EngineCore.I) { Fight.ReleasePounce(view); hState = 7; return; } // M1-08: the Master is down: cling to the Engine
            if (!playerOk)
            {
                // the Driver is down: guard the loot (stay by the nearest Siphon)
                Fight.ReleasePounce(view);
                Raider best = null; float bd = float.MaxValue;
                foreach (var g in All) { if (g.dead || g.hunter || g.brute) continue; float d = Flat(g.pos - p).sqrMagnitude; if (d < bd) { bd = d; best = g; } }
                if (best != null && bd > 16f) MoveTo(best.pos, dt);
                return;
            }
            if (KindlerSeek(en, pd, dt)) return; // M1-05 push 2: the warmest body within kindler_seek_m (never breaks a cling: states 1-7 ran above)
            // up close: bite
            if (pd < 1.5f)
            {
                Face(en.transform.position);
                if (actT <= 0) { actT = Knobs.Get("fight_hunter_claw_s", 0.6f); en.Hurt(Knobs.Get("fight_hunter_claw", 12f) * Gleaner.HunterDmgMult * HitMult); Lunge(1f); Sfx.Bite(); }
                return;
            }
            // the pounce token: the holder closes in, then tells
            bool mine = Fight.Holds(view) || Fight.TryPounce(view, pd);
            // M1-08: a Kindler that gets no turn at the Master for fight_kindler_engine_after_s goes to cling to the Engine (0 = never)
            noTurnT = mine ? 0f : noTurnT + dt;
            float engAfter = Knobs.Get("fight_kindler_engine_after_s", 12f);
            if (ClingOn && engAfter > 0f && noTurnT > engAfter && EngineCore.I) { noTurnT = 0f; hState = 7; return; }
            if (mine)
            {
                if (pd > pounceM * 0.85f)
                {
                    // fight gap 2: dash in to the Driver's flank, away from the aim, so the tell starts where they aren't looking
                    if (dashCd <= 0f && pd < Knobs.Get("fight_pounce_take_m", 14f) + 1f)
                    {
                        var look = Fight.PlayerLook(en); var sideV = Vector3.Cross(Vector3.up, look);
                        var mineSide = Vector3.Dot(p - en.transform.position, sideV) >= 0f ? 1f : -1f; // flank on the side it already is
                        float fd = Knobs.Get("fight_flank_deg", 120f);
                        var dir = Quaternion.Euler(0, fd * mineSide, 0) * look;
                        StartDash(en.transform.position + dir * pounceM * 0.75f, Knobs.Get("fight_dash_cd_s", 2f), "flank");
                        return;
                    }
                    MoveTo(en.transform.position, dt); return;
                }
                // aim where the Driver will be: lead their walk by fight_hunter_lead of the tell + half the leap
                float leadS = Knobs.Get("fight_hunter_lead", 0.7f) * (CrouchS + 0.5f * Knobs.Get("fight_hunter_leap_s", 0.5f));
                var aim = Flat(en.transform.position + Fight.PlayerVel * leadS - pos); if (aim.sqrMagnitude < 0.01f) aim = rot * Vector3.forward;
                hTo = aim.normalized; // hTo holds the locked direction during the tell
                hState = 1; hT = CrouchS; view.HeadGlow(true); tellSfx = false;
                Telemetry.Log("hunter_tell");
                return;
            }
            // circle at fight_orbit_m: close enough to crowd the Driver while the token holders strike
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

        // ---------------- M1-08 the Kindler's cling ----------------
        // On the Master: it rides their back, fins open, and drains fight_kindler_drain_hp_s; the COLD timer runs x4 (EngineCore.Clings).
        // A roll (the dash) or a hit (a shot, the wrench) shakes it off: it lands beside them, stunned fight_kindler_shaken_s.
        static bool ClingOn => Knobs.GetI("fight_kindler_cling", 1) == 1;
        static float CrouchS => Knobs.Get("fight_kindler_crouch_s", 0.6f); // the lock: a 0.6 s crouch warns before the leap
        public static int KindlerShaken, KindlerRolledOff, KindlerClings; // counts (Gym meter, bot, Play checks)
        bool hRolled, tellSfx; float noTurnT, clingT, drainAcc, clingDashCd;
        // the Engineer's Space dash is the roll: it is rolling for fight_kindler_roll_s after it starts
        static bool Rolling(Engineer en) => en && en.DashCooldown > 0f && Fight.DashCd - en.DashCooldown < Knobs.Get("fight_kindler_roll_s", 0.25f);

        void StartCling(Engineer en)
        {
            Fight.ReleasePounce(view);
            hState = 5; clingOn = en; clingT = 0f; drainAcc = 0f; clingDashCd = en.DashCooldown; noTurnT = 0f;
            view.HeadGlow(true); Lunge(1f); Sfx.Bite();
            KindlerClings++;
            Telemetry.Log("kindler_cling", "on", "player");
        }

        void ClingPlayerTick(Engineer en, bool playerOk, float dt)
        {
            var on = clingOn;
            if (!on || on.Dead) { DropOff(); return; }
            var fwd = Flat(on.transform.forward); if (fwd.sqrMagnitude < 0.01f) fwd = Vector3.forward; fwd.Normalize();
            pos = Flat(on.transform.position) - fwd * Knobs.Get("fight_kindler_cling_back_m", 1.3f);
            rot = Quaternion.LookRotation(fwd);
            bodyOff = new Vector3(0f, Knobs.Get("fight_kindler_cling_up_m", 0.7f), 0f);
            bodyScale = new Vector3(1f, 0.85f, 1.05f);
            clingT += dt;
            // a roll shakes it off: the dash cooldown jumps back up when a dash starts
            float cd = on.DashCooldown;
            if (cd > clingDashCd + 0.01f) { KnockOff(-fwd, "roll"); return; }
            clingDashCd = cd;
            float max = Knobs.Get("fight_kindler_cling_max_s", 0f);
            if (max > 0f && clingT >= max) { KnockOff(-fwd, "time"); return; }
            drainAcc += Knobs.Get("fight_kindler_drain_hp_s", 3f) * Gleaner.HunterDmgMult * HitMult * dt;
            if (drainAcc >= Knobs.Get("fight_kindler_drain_tick", 1.5f)) { on.Hurt(drainAcc); drainAcc = 0f; }
        }

        // shaken off (a roll, a hit, the wrench): it lands fight_kindler_shake_m away, stunned (the moment to shoot it)
        public void KnockOff(Vector3 dir, string by)
        {
            if (!Clinging) return;
            bool eng = hState == 6;
            dir = Flat(dir); if (dir.sqrMagnitude < 0.01f) dir = rot * Vector3.back; dir.Normalize();
            var to = pos + dir * Knobs.Get("fight_kindler_shake_m", 1.5f);
            if (Free(pos, dir)) pos = to;
            clingOn = null; bodyOff = Vector3.zero;
            hState = 3; hT = Knobs.Get("fight_kindler_shaken_s", 1.2f); view.HeadGlow(false); Lunge(0.6f);
            KindlerShaken++; if (by == "roll") KindlerRolledOff++;
            Telemetry.Log("kindler_shaken", "by", by, "on", eng ? "engine" : "player", "s", clingT);
        }

        void DropOff() { if (Clinging || hState == 7) { clingOn = null; bodyOff = Vector3.zero; hState = 0; view.HeadGlow(false); } }

        // Flat distance from point c to the segment a-b.
        static float SegDist(Vector3 a, Vector3 b, Vector3 c)
        {
            var ab = Flat(b - a); var ac = Flat(c - a); float l = ab.sqrMagnitude;
            float t = l < 1e-6f ? 0f : Mathf.Clamp01(Vector3.Dot(ac, ab) / l);
            return (ac - ab * t).magnitude;
        }

        void StartDash(Vector3 to, float cd, string kind)
        {
            dashTo = new Vector3(to.x, pos.y, to.z); dashCd = cd; hState = 4;
            dashT = Knobs.Get("fight_dash_s", 0.45f); Lunge(0.6f);
            if (kind == "flank") Sfx.Squeal(false);
            Telemetry.Log("hunter_dash", "kind", kind);
        }

        bool Free(Vector3 p, Vector3 d) { var b = Grid.At(Grid.ToTile(p + d * 0.75f * SizeK)); return b == null || b.wrecked || !Blocks(b); }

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
            if (Fight.ChewCount(t, view) < max) return t;
            if (Flat(t.Centre - p).sqrMagnitude > 9f) return t; // queue: walk up to within 3 m first
            Building best = null; int bn = int.MaxValue; // full: the standing wall tile beside it with the fewest chewers
            foreach (var d in Grid.Dirs)
            {
                var b = Grid.At(t.origin + d);
                if (!(b is Wall) || b.wrecked) continue;
                int n = Fight.ChewCount(b, view); if (n < bn) { bn = n; best = b; }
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

        bool Blocks(Building b) => brute || Gleaner.Solid(b);

        // R3 gap-seek (ld-raid-routes R3): see Gasket. Two waypoints through a gap in the footing, or chew a wall on the row.
        void GapSeek(Vector3 p, Vector3 dest, ref Vector3 dir)
        {
            if (gapStage == 3)
            {
                if (Building.Live(gapWall) && !gapWall.wrecked) { dir = Flat(gapWall.Centre - p).normalized; return; }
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

        void Face(Vector3 at) { var d = Flat(at - pos); if (d.sqrMagnitude > 0.01f) rot = Quaternion.LookRotation(d); }

        // ---------------- E3e the Caller (working name; spec E3 §7, director yes 12-04) ----------------
        // It walks out to a spot caller_plant_out_m outside your outermost building on its bearing, and caller_turret_clear_m
        // beyond every turret's range (so a turret can't solve it), keeping caller_keepaway_m from the player if it can.
        // There it plants and calls for caller_call_s (glow + a rising howl; it can't move and takes x caller_call_dmg_mult).
        // Killed before the call ends: the next raid x caller_kill_next_mult. Call done: the next raid x caller_done_next_mult
        // (capped at caller_bonus_cap), caller_now_swarm Swarmlings come now from its front, and it walks back out and can
        // call again after caller_recall_s.
        public bool caller;
        int cState, calls; float cT, cRepick; Vector3 plantAt; bool planted; // cState: 0 walk to the spot, 1 calling, 2 going back
        public bool Calling => caller && cState == 1;
        public float CallLeft => Calling ? cT : 0f; // for the view (the glow and the howl rise with it)
        public static float CallS => Mathf.Max(0.5f, Knobs.Get("caller_call_s", 6f));
        static Vector3 BaseCentre => EngineCore.I ? Flat(EngineCore.I.transform.position) : Vector3.zero;

        // the spot: the outermost building within 10 m of the caller's bearing from the base, + caller_plant_out_m,
        // then pushed out along the bearing until it is caller_turret_clear_m outside every turret's range
        public static Vector3 PlantSpot(Vector3 from)
        {
            var c = BaseCentre; var d = Flat(from - c); if (d.sqrMagnitude < 0.01f) d = Vector3.forward; d.Normalize();
            float edge = EngineCore.I ? EngineCore.Half : 0f; // the engine itself is the innermost edge
            foreach (var b in Grid.all)
            {
                if (b == null || b.wrecked) continue;
                var v = Flat(b.Centre - c); float along = Vector3.Dot(v, d);
                if (along <= 0f || (v - d * along).magnitude > 10f) continue;
                edge = Mathf.Max(edge, along + 0.5f * Mathf.Max(b.size.x, b.size.y));
            }
            float t = edge + Knobs.Get("caller_plant_out_m", 12f);
            float need = TurretFire.Range + Knobs.Get("caller_turret_clear_m", 2f);
            for (int pass = 0; pass < 4; pass++)
            {
                bool moved = false;
                foreach (var s in TurretFire.Spots())
                {
                    var v = Flat(s - c); float along = Vector3.Dot(v, d), lat = (v - d * along).magnitude;
                    if (lat >= need || Flat(c + d * t - s).magnitude >= need) continue;
                    t = along + Mathf.Sqrt(need * need - lat * lat) + 0.1f; moved = true;
                }
                if (!moved) break;
            }
            return c + d * t;
        }

        void CallerTick(Engineer en, bool playerOk, float pd, float dt)
        {
            var p = pos; bodyScale = Vector3.one;
            if (cState == 1)
            {
                Face(BaseCentre); cT -= dt;
                if (cT > 0f) return;
                // the call is done: the next raid grows, a Swarmling pack comes now, and the Caller goes back out
                Fight.CallerNext = Mathf.Min(Fight.CallerNext * Knobs.Get("caller_done_next_mult", 1.25f), Knobs.Get("caller_bonus_cap", 1.5f));
                int n = Knobs.GetI("caller_now_swarm", 12);
                var c = BaseCentre; var h = Flat(home - c);
                n = Mathf.Min(n, Mathf.Max(0, Knobs.GetI("swarm_max_alive", 120) - Swarm.Count)); // the alive cap
                if (n > 0) Swarm.SpawnArc(n, c, h, Mathf.Max(8f, h.magnitude), 12f);
                Telemetry.Log("caller_call_done", "next_mult", Fight.CallerNext, "swarm", n);
                Fight.Note($"CALLER: the call got through, the next raid x{Fight.CallerNext:0.00}" + (n > 0 ? $", {n} Swarf now" : ""));
                cState = 2; cT = Knobs.Get("caller_recall_s", 30f); planted = false; calls++;
                return;
            }
            // a raid ends when its raiders are gone: a Caller that has made caller_calls_max calls, or is older than
            // caller_leave_s and isn't calling, walks back out and leaves (Escape)
            bool leaving = calls >= Knobs.GetI("caller_calls_max", 2) || age > Knobs.Get("caller_leave_s", 150f);
            if (leaving) { cState = 2; cT = 999f; }
            if (cState == 2)
            {
                cT -= dt;
                if (Flat(home - p).magnitude > 1.5f) Step(Flat(home - p).normalized, dt);
                else if (leaving) { Escape(); return; }
                if (cT <= 0f) { cState = 0; cRepick = 0f; }
                return;
            }
            // walk to the spot (re-picked each second: walls and turrets can change)
            cRepick -= dt;
            if (!planted || cRepick <= 0f) { plantAt = PlantSpot(planted ? plantAt : p); planted = true; cRepick = 1f; }
            var to = Flat(plantAt - p); float dist = to.magnitude;
            if (dist < 0.6f)
            {
                cState = 1; cT = CallS;
                Telemetry.Log("caller_plant", "from_base_m", Flat(p - BaseCentre).magnitude, "player_m", pd);
                return;
            }
            var dir = to / dist;
            float keep = Knobs.Get("caller_keepaway_m", 10f);
            if (playerOk && pd < keep + 2f) // keep away from the player if it can: circle round them at caller_keepaway_m, back off inside it
            {
                var away = Flat(p - en.transform.position).normalized;
                var tang = new Vector3(away.z, 0f, -away.x); if (Vector3.Dot(tang, dir) < 0f) tang = -tang;
                float w = Mathf.Clamp01((keep + 2f - pd) / 2f);
                if (Vector3.Dot(dir, -away) > 0f) dir = Vector3.Lerp(dir, tang, w); // only bend if it was heading toward the player
                dir = (dir + away * Mathf.Clamp01((keep - pd) / keep) * 3f).normalized;
            }
            Step(dir, dt, Mathf.Min(1f, dist / Mathf.Max(0.01f, Speed * dt)));
        }

        // ---------------- E3f the ranged raider (working name; spec E3 §8, director yes 12-04, "start hard") ----------------
        // Very slow (ranged_speed) and long range (ranged_range_m, past the pistol's 25 m and the turret's 18 m). Target: the
        // player if in range, else the nearest turret, else the nearest building, else the engine. In range it stops, plants for
        // ranged_plant_s (the tube rises, the muzzle glows), and lobs a shell (RangedShells) at where the target is NOW, every
        // ranged_every_s. Inside ranged_min_m of the player it can't fire and backs off at ranged_back_speed, so you catch it.
        public bool ranged;
        int rState; float rT, rCd, rPick; Vector3 rAim; bool rAtPlayer, rBack; object rTarget; // rState: 0 move/stand, 1 planting
        public bool Planting => ranged && rState == 1;
        public int shotN; // the view plays the muzzle flash + smoke when this changes
        Vector3? rFirstShotPlayerAt; // for ranged_killed: how far the player ran to get it
        public bool BackingOff => ranged && rBack;

        void RangedTick(Engineer en, bool playerOk, float pd, float dt)
        {
            var p = pos; bodyScale = Vector3.one; rBack = false;
            float range = Knobs.Get("ranged_range_m", 38f), minR = Knobs.Get("ranged_min_m", 8f);
            if (age > Knobs.Get("ranged_leave_s", 180f) && rState == 0) // a raid ends when its raiders are gone
            {
                if (Flat(home - p).magnitude > 1.5f) Step(Flat(home - p).normalized, dt); else Escape();
                return;
            }
            rCd -= dt; rPick -= dt;
            if (rState == 1)
            {
                Face(rAim); rT -= dt;
                if (rT > 0f) return;
                // fire at where the target is now (the player can't stand still)
                Vector3 to = rAim;
                if (rAtPlayer && playerOk) to = en.transform.position;
                else if (rTarget is Building tb && tb.Alive) to = tb.Centre;
                var from = p + Vector3.up * 2.4f + rot * Vector3.forward * 0.6f;
                RangedShells.Fire(from, to, rAtPlayer); shotN++; Lunge(0.5f);
                if (rAtPlayer && playerOk && !rFirstShotPlayerAt.HasValue) rFirstShotPlayerAt = en.transform.position;
                rState = 0; rCd = Knobs.Get("ranged_every_s", 3.5f);
                return;
            }
            // pick a target (every 0.5 s)
            if (rPick <= 0f || rTarget == null)
            {
                rPick = 0.5f; rTarget = null; rAtPlayer = false;
                if (playerOk && pd <= range) { rTarget = en; rAtPlayer = true; }
                else
                {
                    Building best = null; float bd = float.MaxValue; bool bestTurret = false;
                    foreach (var b in Grid.all)
                    {
                        if (b == null || b.wrecked || !b.Alive) continue;
                        bool tu = IsTurret(b); float d = Flat(b.Centre - p).sqrMagnitude;
                        if (tu && !bestTurret) { best = b; bd = d; bestTurret = true; continue; }
                        if (tu == bestTurret && d < bd) { best = b; bd = d; }
                    }
                    if (best != null) rTarget = best;
                }
            }
            Vector3 tp = rAtPlayer && playerOk ? en.transform.position : rTarget is Building tb2 ? tb2.Centre : BaseCentre;
            float dist = Flat(tp - p).magnitude;
            if (rAtPlayer && pd < minR) // too close to fire: back off (slowly; you catch it)
            {
                rBack = true;
                var away = Flat(p - en.transform.position).normalized;
                if (Free(p, away)) Step(away, dt);
                else Face(en.transform.position);
                return;
            }
            if (dist > range * 0.92f) { Step(Flat(tp - p).normalized, dt); return; } // walk in until well inside range
            Face(tp);
            if (rCd <= 0f) { rState = 1; rT = Knobs.Get("ranged_plant_s", 1f); rAim = tp; }
        }

        // ---------------- hits, death, escape ----------------
        public void Hit(float dmg, Vector3 dir, bool master = true) // master: the Master's hit (a turret's is not)
        {
            if (dead) return;
            if (ring1) { Sides.Hit(this, dmg, dir, master ? Engineer.I : null); return; } // R6a: the turret, the wrench, the stroke: the one damage routine
            if (v2) { HitV2(dmg, dir, SurfacePoint(dir)); return; } // Knocker v2: armour zones (no point: the surface facing the hit)
            if (PackSiphon) { PackHit(dmg, dir, master); return; } // M1-05 push 3: anger, down, the pack
            if (Calling) dmg *= Knobs.Get("caller_call_dmg_mult", 1.5f); // E3e: planted and calling, its core is open
            hp -= dmg;
            if (Clinging) KnockOff(dir, "hit"); // M1-08: a hit shakes a Kindler off
            Provoke(true); // E1
            view.Flash();
            if (ranged) { } // heavy: a round doesn't shove it
            else if (caller) { if (!Calling) { var push = Flat(dir).normalized * Knobs.Get("fight_hit_push_m", 0.12f); pos += push; prevPos += push; } }
            else if (!brute && !Pouncing) { var push = Flat(dir).normalized * Knobs.Get("fight_hit_push_m", 0.12f); pos += push; prevPos += push; }
            else if (chargeT <= 0 && tellT <= 0 && !fleeing && hp > 0)
            {
                float tell = Gleaner.TellS;
                if (tell <= 0f) { chargeT = Gleaner.ChargeTime; Telemetry.Log("knocker_charge"); }
                else { tellT = tell; knocksDone = 0; view.SetTell(true); if (animated) view.PlayAnim("hit_react", 1f); Sfx.KnockerTell(view.gameObject); Telemetry.Log("knocker_tell", "s", tell); Fight.OnKnockerTell?.Invoke(view.transform.position, tell); }
            }
            if (hp <= 0) Kill(false);
        }

        // the wrench: shoved back (and a short stun)
        float stunT;
        public void Shove(Vector3 v, float stun) { if (dead || Pouncing) return; if (Clinging) { KnockOff(v, "bash"); return; } pos += v; prevPos += v; stunT = Mathf.Max(stunT, stun); }

        public void Retreat() { breach = false; fleeing = true; }

        // Dead: the loot drops, plus the drop roll.
        public void Kill(bool strike)
        {
            if (dead || view == null) return;
            var p = view.transform.position; // where the player saw it die
            Fight.ReleasePounce(view);
            if (ring1) { Ring1Died(p); return; } // R6a
            if (ranged)
            {
                // E3f: no ore (it carries none); a fat burst. ran_m = how far the player went from where its first shell found them.
                var en0 = Engineer.I;
                float ran = rFirstShotPlayerAt.HasValue && en0 ? Flat(en0.transform.position - rFirstShotPlayerAt.Value).magnitude : -1f;
                Fight.Kills++; if (raider) { Fight.LastKillAt = p; Fight.RaidKills++; }
                Sfx.Die(true);
                Gibs(p + Vector3.up * 0.8f, 9, 0.25f, new Color(0.26f, 0.24f, 0.2f), 4f, 4f);
                Telemetry.Log("ranged_killed", "ran_m", ran, "shots", shotN, "age_s", age);
                Remove(); return;
            }
            if (caller)
            {
                // E3e: killed before its call got through: the next raid is smaller. No ore (it carries none).
                bool before = cState != 2;
                if (before) Fight.CallerNext *= Knobs.Get("caller_kill_next_mult", 1f);
                Fight.Kills++; if (raider) { Fight.LastKillAt = p; Fight.RaidKills++; }
                Sfx.Die(false);
                Gibs(p + Vector3.up * 1f, 6, 0.2f, new Color(0.3f, 0.3f, 0.28f), 4f, 4f);
                Telemetry.Log("caller_killed", "into_call_s", cState == 1 ? CallS - cT : -1f, "state", cState == 0 ? "walking" : cState == 1 ? "calling" : "after", "next_mult", Fight.CallerNext);
                if (before && !Mathf.Approximately(Fight.CallerNext, 1f)) Fight.Note($"CALLER down" + (cState == 1 ? $" {CallS - cT:0.0} s into its call" : " before it called") + $": the next raid x{Fight.CallerNext:0.00}");
                Remove(); return;
            }
            if (hunter)
            {
                // a hard crack and a short burst; no ore. The heat it stole goes back to the engine: a little Power Stroke charge.
                Fight.Kills++; if (raider) { Fight.LastKillAt = p; Fight.RaidKills++; }
                Fight.HunterKills++;
                if (!FightSfx.KindlerDie(p)) Sfx.Die(true); // M1-08: kindler_death_b
                StrikeCall.AddCharge(Knobs.Get("hunter_kill_charge", 0.03f));
                Gibs(p + Vector3.up * 0.5f, 6, 0.2f, new Color(0.36f, 0.14f, 0.1f), 5f, 3f);
                Telemetry.Log("hunter_kill", "strike", strike);
                Remove(); return;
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
            Sfx.Die(brute);
            Gibs(p + Vector3.up * 0.7f, brute ? 10 : 5, brute ? 0.3f : 0.18f, new Color(0.15f, 0.12f, 0.16f), 4f, 4f);
            Telemetry.Log("gleaner_kill", "brute", brute, "breach", breach, "loot", loot.Count, "dropped", drop.Count, "strike", strike);
            if (PackSiphon) PackDied(p); // push 3: helpers, fear, the rout
            Remove();
        }

        static void Gibs(Vector3 at, int n, float size, Color col, float spread, float up)
        {
            for (int i = 0; i < n; i++)
            {
                var c = Prim.Shape(PrimitiveType.Cube, "Gib", null, Vector3.one * size, at, col, true);
                c.layer = Layers.Debris;
                var rb = c.AddComponent<Rigidbody>(); rb.linearVelocity = Random.insideUnitSphere * spread + Vector3.up * up;
                Object.Destroy(c, 1.5f);
            }
        }

        void Escape()
        {
            Fight.Stolen += loot.Count;
            if (raider) { if (loot.Count > 0) Fight.Escaped++; else Fight.LeftEmpty++; } // 1c: only a raider carrying loot 'got away'
            if (loot.Count > 0) Telemetry.Log("gleaner_escape", "stolen", loot.Count);
            Remove();
        }

        void Remove()
        {
            dead = true;
            All.Remove(this);
            if (view != null) { Gleaner.All.Remove(view); Object.Destroy(view.gameObject); }
        }
    }
}
