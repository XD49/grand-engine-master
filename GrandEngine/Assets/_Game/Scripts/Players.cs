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
        public int life;          // +1 on every respawn: the view moves the body to the pod when it changes
        public float coldTaken;   // hp lost to the cold this stretch (logged as cold_hurt when the stretch ends)
        public bool dark;         // going dark (M1 one page v03 section 6): the lamp is off
        public float stillT;      // seconds without moving (the Kindler hide reads it)
        Vector3 lastPos; bool hasPos;
        public void Track(Vector3 q, float dt) { if (hasPos && (q - lastPos).sqrMagnitude < 0.0025f) stillT += dt; else stillT = 0f; lastPos = q; hasPos = true; }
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

        // ---- going dark (Systems "M1 on one page v03" section 6), the player side. L toggles the lamp; sprinting, a shot, a bash
        // or a craft relights it at once. While anyone is dark the COLD timer drains x dark_cold_mult (EngineCore.ColdDrain); the
        // lamp's light drops lamp_r_m -> dark_r_m (Engineer view). The Kindler hide and the heat targeting read these (Coder 2):
        public static bool IsDark(int id) => map.TryGetValue(id, out var p) && p.dark && !p.Dead;
        public static float StillFor(int id) => map.TryGetValue(id, out var p) ? p.stillT : 0f;
        public static bool Crouched(int id) => false; // there is no crouch in the game yet: always false until one is built
        public static bool AnyDark { get { foreach (var p in map.Values) if (p.dark && !p.Dead) return true; return false; } }
        public static System.Action<int, bool> OnLamp; // the lamp clicked off (true) or on (false): Sound's click (ColdSounds)
        public static string LampWhy = ""; // why the last OnLamp: key, sprint, shoot, craft, bash, down (ColdSounds skips the shot relight)
        // host only: the L key and sprint come through CmdKind.Lamp (Cmds.Lamp); shots, crafts, bashes and a down relight here
        public static void SetDark(int id, bool on, string why)
        {
            var p = Get(id);
            if (p.dark == on || (on && p.Dead)) return;
            p.dark = on;
            Telemetry.Log(on ? "dark_on" : "dark_off", "player", id, "why", why);
            LampWhy = why; OnLamp?.Invoke(id, on);
        }
        public static void Relight(int id, string why) { if (map.TryGetValue(id, out var p) && p.dark) SetDark(id, false, why); }
        // a shot, a craft or a clip craft relights whoever sent it (applied commands; the gun's own files are left alone)
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void HookRelight() { Cmds.OnResult -= RelightOn; Cmds.OnResult += RelightOn; }
        public static void RelightOnForTest(Cmd c) => RelightOn(c, new CmdResult { code = 1 });
        static void RelightOn(Cmd c, CmdResult r)
        {
            if (!r.Ok) return;
            if (c.kind == CmdKind.Shoot) Relight(c.player, "shoot");
            else if (c.kind == CmdKind.Craft || c.kind == CmdKind.CraftClip) Relight(c.player, "craft");
        }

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
                var who = Cmds.Who(p.id); if (who != null) p.Track(who.transform.position, dt);
                if (p.Dead && p.dark) { p.dark = false; Telemetry.Log("dark_off", "player", p.id, "why", "down"); LampWhy = "down"; OnLamp?.Invoke(p.id, false); } // back from the pod lit
                if (p.Dead)
                {
                    p.deadT -= dt;
                    if (p.deadT <= 0) { p.deadT = 0; p.hp = Fight.DiverHp; p.hurtT = 99f; p.life++; }
                    continue;
                }
                p.hurtT += dt;
                if (OutInTheCold(p.id)) // Systems M1 v02 section 5: COLD, outside the heat ring: cold_hurt_hps and no regen
                {
                    float hurt = Knobs.Get("cold_hurt_hps", 4f) * dt;
                    p.hp -= hurt; p.coldTaken += hurt;
                    if (p.hp <= 0) { Telemetry.Log("cold_hurt", "player", p.id, "hp", Mathf.Round(p.coldTaken), "down", 1); p.coldTaken = 0f; Down(p); }
                    continue;
                }
                if (p.coldTaken > 0f) { Telemetry.Log("cold_hurt", "player", p.id, "hp", Mathf.Round(p.coldTaken), "down", 0); p.coldTaken = 0f; } // back in the warm
                if (p.hurtT > Fight.RegenDelay) p.hp = Mathf.Min(Fight.DiverHp, p.hp + Fight.RegenRate * dt);
            }
        }
    }

    // going dark: the lamp as a command (co-op ready). a = 1 dark / 0 lit, b = why (0 key, 1 sprint)
    public static partial class Cmds
    {
        public static void Lamp(bool dark, int player = 0, int why = 0) { if (!IsPending(CmdKind.Lamp)) Send(new Cmd { kind = CmdKind.Lamp, a = dark ? 1 : 0, b = why, player = player }); }
        static CmdResult ApplyLamp(Cmd c)
        {
            bool dark = c.a == 1;
            if (dark && Players.Get(c.player).Dead) return No("down");
            if (Players.IsDark(c.player) == dark) return No(dark ? "already dark" : "already lit");
            Players.SetDark(c.player, dark, c.b == 1 ? "sprint" : "key");
            return Done();
        }
    }
}
