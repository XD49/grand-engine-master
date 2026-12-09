using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Recode part 2 (Sat 5 Dec): each player's health, down and respawn timer, owned by the host and ticked in Sim.Step.
    // Plain data (no Unity object), so co-op can send it later. Engineer keeps its old API (hp, Dead, Hurt, Die) as
    // forwarders and only plays the view half: hide the body, the flash, the drop pod, back at the pod on respawn.
    public class PlayerState
    {
        public int id;
        public float hp = Fight.DiverHp;
        public float deadT;       // > 0 = down; the pod brings you back when it runs out
        public float hurtT = 99f; // seconds since the last hit (regen waits Fight.RegenDelay)
        public int spilled;       // how many items the last down spilled (for the flash)
        public float wokeT = -99f; // W1: sim time of the last wake (ring 1: enemies leave a waking player alone for ring1_wake_safe_s)
        public int life;          // +1 on every respawn: the view moves the body to the pod when it changes
        public float coldTaken;   // hp lost to the cold this stretch (logged as cold_hurt when the stretch ends)
        public float mineCredit = 1f, mineAt; // M1 v2 C1-2 review: the hand-mining beat (HandMine), in sim time
        public bool mineNoRoll;               // C1-5b: an off-beat tap: the next strike can't roll
        public float warm = -1f;  // Ring 1 R2: seconds of warmth left (WarmthMeter; -1 = full on the next tick)
        public Vector3? wakeAt;   // START-1b: where the last wake put you (the view's respawn goes there; null = Engineer.WakePos)
        public bool Dead => deadT > 0;
    }

    public static class Players
    {
        static readonly Dictionary<int, PlayerState> map = new Dictionary<int, PlayerState>();

        public static PlayerState Get(int id)
        {
            if (!map.TryGetValue(id, out var p)) { p = new PlayerState { id = id }; map[id] = p; }
            return p;
        }

        public static void Reset() => map.Clear();

        // host: a hit. Down at 0: the carry spills (not on the first down ever), a drop pod brings you back.
        public static void Hurt(int id, float d)
        {
            var p = Get(id);
            if (p.Dead || d <= 0) return;
            p.hp -= d; p.hurtT = 0;
            if (p.hp <= 0) Down(p);
        }

        static void Down(PlayerState p)
        {
            var en = Cmds.Who(p.id);
            bool first = Fight.Downs == 0 && Knobs.GetI("first_down_soft", 1) == 1; // #36: the first down ever: no spill, a short wait (the lesson)
            if (WarmthMeter.On) // Ring 1 R2: the sack stays where you fell, you wake at the bunk
            {
                p.deadT = WarmthMeter.Down(p); p.hp = 0;
                Telemetry.Log("downed", "spilled", p.spilled);
                en?.ShowDown(true); Fight.OnDowned();
                return;
            }
            var spill = new List<OreType>();
            if (!first && en != null) { spill.AddRange(en.carry); en.DropAll(); }
            if (spill.Count > 0 && en != null) Spill.MakeMixed(en.transform.position, spill);
            p.deadT = first ? Knobs.Get("first_down_s", 4f) : Fight.DownTime; p.hp = 0; p.spilled = spill.Count;
            Telemetry.Log("downed", "spilled", spill.Count);
            en?.ShowDown(true); // the host's own view at once (the flash before a breach-fail flash, as before)
            Fight.OnDowned();
        }

        // host: killed outright (the engine's blast). What you carried burns with you.
        public static void Die(int id)
        {
            var p = Get(id);
            if (p.Dead) return;
            p.deadT = Tune.RespawnTime; p.spilled = 0;
            var en = Cmds.Who(id);
            en?.DropAll();
            en?.ShowDown(false);
            Fight.OnDowned(); // v8: a breach fails if you go down
        }

        // Systems M1 v02 section 5: the Engine has gone COLD (after its first light) and this player stands outside the heat ring.
        // The ring is the build/power edge (Power.Covers) plus the engine itself; R is not moved here (the lock: R never drops).
        public static bool OutInTheCold(int id)
        {
            var e = EngineCore.I;
            if (!e || !e.EverLit || e.Running) return false;
            if (EngineCore.Continuous ? !e.NeedsCrank : !e.Cold) return false;
            var en = Cmds.Who(id); if (en == null) return false;
            var q = en.transform.position;
            if (Mathf.Max(Mathf.Abs(q.x), Mathf.Abs(q.z)) < EngineCore.Half + 1f) return false; // on or by the engine
            return !Power.Covers(q);
        }

        // host, every sim step: the down timer and respawn, then regen
        public static void Tick(float dt)
        {
            foreach (var p in map.Values)
            {
                if (p.Dead)
                {
                    p.deadT -= dt;
                    if (p.deadT <= 0) { p.deadT = 0; p.hp = WarmthMeter.On ? Mathf.Clamp(Knobs.Get("ring1_wake_hp", 50f), 1f, Fight.DiverHp) : Fight.DiverHp; p.hurtT = 99f; p.life++; p.wokeT = Sim.Time; if (WarmthMeter.On) WarmthMeter.Wake(p); Start1.WakeAmmo(); }
                    continue;
                }
                p.hurtT += dt;
                float r1 = WarmthMeter.On ? WarmthMeter.Tick(p, dt) : 0f; // Ring 1 R2: the meter is empty: health drains, no regen
                if (r1 > 0f || (!WarmthMeter.On && OutInTheCold(p.id))) // Systems M1 v02 section 5: COLD, outside the heat ring: cold_hurt_hps and no regen
                {
                    float hurt = r1 > 0f ? r1 : Knobs.Get("cold_hurt_hps", 4f) * dt;
                    p.hp -= hurt; p.coldTaken += hurt;
                    if (p.hp <= 0) { Telemetry.Log("cold_hurt", "player", p.id, "hp", Mathf.Round(p.coldTaken), "down", 1); p.coldTaken = 0f; Down(p); }
                    continue;
                }
                if (p.coldTaken > 0f) { Telemetry.Log("cold_hurt", "player", p.id, "hp", Mathf.Round(p.coldTaken), "down", 0); p.coldTaken = 0f; } // back in the warm
                if (WarmthMeter.On) { if (Ring1Hold.HealBunkOnly) { if (p.warm > 0f && Ring1Hold.AtBunkHeal(Cmds.Who(p.id) ? Cmds.Who(p.id).transform.position : Vector3.one * 1e6f)) p.hp = Mathf.Min(Fight.DiverHp, p.hp + Ring1Hold.BunkHeal * dt); } else if (p.warm >= WarmthMeter.Max(p.id) - 1e-3f) p.hp = Mathf.Min(Fight.DiverHp, p.hp + Ring1Hold.Creep * dt); } // R14: health creeps back only while the warmth is full
                else if (p.hurtT > Fight.RegenDelay) p.hp = Mathf.Min(Fight.DiverHp, p.hp + Fight.RegenRate * dt);
            }
        }
    }
}
