using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Turret FIRING (Coder 2; spec E3 §9, director approved the split 12-05): Coder 1's Turret (plain data, a Building) owns
    // placing, hp and ammo (rounds, UseRound); this is its gun. Each sim step its FireTick hook calls Step: pick a target in
    // range, turn the pivot (yaw, world deg) at turret_turn_dps, fire turret_rate rounds a second while it faces the target.
    // It works only inside heat. Target order: a raider biting a building -> the nearest raider -> Swarmlings last.
    // A Knocker's front plate cuts a turret round to turret_plate_mult. targetId: a raider id (>0), -1 a Swarmling, 0 none.
    public static class TurretFire
    {
        static float K(string k, float d) => Knobs.Get(k, d);
        public static float Range => Turret1.K("ring1_turret_range_m", "turret_range_m", 14f, 18f); // TUR-1: the ring 1 knob under ring1_turret_on
        public static int Kills, Shots, Hits; // for the bot check (turret share of kills) and the Gym meter
        public static int DryClicks; // TUR-1: empty clicks (tests)

        // per-turret gun state that isn't in the Turret record: the time to the next shot and the time to the next re-pick
        class Gun { public float fireT, pickT; }
        static readonly Dictionary<int, Gun> guns = new Dictionary<int, Gun>();
        public static void Reset() { guns.Clear(); seen.Clear(); Kills = Shots = Hits = DryClicks = 0; }
        public static void Forget(int key) { guns.Remove(key); seen.Remove(key); }
        // where each turret stood when it last stepped (cold ones too): the Caller plants outside their range (E3e)
        static readonly Dictionary<int, (Vector3 p, float t)> seen = new Dictionary<int, (Vector3, float)>();
        static readonly List<Vector3> spots = new List<Vector3>();
        public static List<Vector3> Spots() { spots.Clear(); float now = Time.time; foreach (var kv in seen) if (now - kv.Value.t < 1f) spots.Add(kv.Value.p); return spots; }

        static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }

        // One sim step of one turret. key: a stable id (the building id). muzzle may be null (no art yet: Centre + 1.2 m).
        public static void Step(int key, Vector3 pos, ref float yaw, ref int targetId, bool heated, System.Func<bool> useRound, Transform muzzle, float dt)
        {
            if (!guns.TryGetValue(key, out var g)) guns[key] = g = new Gun();
            g.fireT -= dt; g.pickT -= dt; seen[key] = (pos, Time.time);
            if (Turret1.On && g.fireT < 0f) g.fireT = 0f; // TUR-1: idle time does not bank shots (else the first target gets two rounds at once)
            if (!heated && (Turret1.On || Knobs.GetI("turret_needs_heat", 0) == 1)) { targetId = 0; return; } // C2-B: the gun turret needs no heat (turret_needs_heat 0); 1 = the old rule, cold it sleeps. TUR-1: frozen outside the warm field (no aim, no turn)
            float range = Range;
            // keep the target while it's alive and in range; otherwise (and every turret_repick_s) pick again
            Vector3 aim; Raider tr = targetId > 0 ? Find(targetId) : null;
            bool keep = tr != null && Flat(tr.pos - pos).sqrMagnitude <= range * range;
            if (!keep || g.pickT <= 0f || targetId == -1) { targetId = Pick(pos, range, out tr, out _); g.pickT = K("turret_repick_s", 0.5f); }
            int si = -1;
            if (targetId == 0) return;
            if (targetId == -1) { si = NearestSwarm(pos, range); if (si < 0) { targetId = 0; return; } aim = Swarm.Pos[si]; }
            else aim = tr.pos;
            // turn
            var to = Flat(aim - pos);
            float want = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
            yaw = Mathf.MoveTowardsAngle(yaw, want, Turret1.K("ring1_turret_turn_dps", "turret_turn_dps", 45f, 180f) * dt);
            if (Mathf.Abs(Mathf.DeltaAngle(yaw, want)) > K("turret_aim_deg", 6f) || g.fireT > 0f) return;
            // fire
            if (!useRound()) // empty: no shot, no tracer (Coder 1's Empty drives the icon)
            {
                if (Turret1.On) { g.fireT = 1f; DryClicks++; if (Application.isPlaying && Near(pos)) Sfx.Tick(); } // TUR-1: a dry click once a second while a target is in range
                return;
            }
            g.fireT += 1f / Mathf.Max(0.1f, Turret1.K("ring1_turret_rate", "turret_rate", 1f, 4f)); if (g.fireT < 0f) g.fireT = 0f;
            Shots++;
            var from = muzzle ? muzzle.position : pos + Vector3.up * 1.2f;
            var hitAt = aim + Vector3.up * (tr != null && tr.brute ? 1.2f * Raider.KnockerK : 0.6f);
            bool hit = Random.value < Turret1.K("ring1_turret_acc", "turret_acc", 0.9f, 0.9f);
            if (hit)
            {
                Hits++;
                float dmg = Turret1.K("ring1_turret_dmg", "turret_dmg", 1f, 1f);
                var dir = Flat(hitAt - from).normalized;
                if (si >= 0) { int before = Swarm.Kills; Swarm.Hit(si, dmg, dir); if (Swarm.Kills > before) Kills++; }
                else
                {
                    if (Turret1.On && tr.ring1 && Grid.Get(key) is Turret me) Sides.Hit(tr, dmg, dir, me); // TUR-1: the turret is the shooter (its raider and the pack turn on it). Lead 12-09 for Coder 2: turret hits are NOT subject to WEAK-1, full damage x1, no hit point
                    else if (tr.v2) tr.HitV2(dmg, dir, tr.SurfacePoint(dir), true, pos); // Knocker v2 (Gym only): pen 1, its armour zones
                    else
                    {
                        if (tr.brute && Vector3.Dot(tr.rot * Vector3.forward, -dir) > K("turret_plate_cos", 0.5f)) dmg *= K("turret_plate_mult", 0.25f); // the Knocker's front plate
                        tr.Hit(dmg, dir, false); // push 3: a turret's hit does not anger the pack
                    }
                    if (tr.dead) { Kills++; Telemetry.Log("turret_kill", "kind", tr.brute ? "knocker" : tr.hunter ? "hunter" : "siphon"); }
                }
            }
            else hitAt += new Vector3(Random.Range(-1.2f, 1.2f), Random.Range(0f, 0.8f), Random.Range(-1.2f, 1.2f)); // a miss goes wide
            Tracer.Make(from, hitAt);
            if (Near(pos)) Sfx.Shot(); // the sound only near the player: a turret across the map stays quiet
        }
        static bool Near(Vector3 pos) { var en = Engineer.I; float m = K("turret_sound_m", 25f); return en && Flat(en.transform.position - pos).sqrMagnitude < m * m; }

        static Raider Find(int id) { foreach (var r in Raider.All) if (r.id == id && !r.dead) return r; return null; }

        // Target order (spec §9): a raider biting a building, then the nearest raider, then Swarmlings last.
        public static int Pick(Vector3 pos, float range, out Raider best, out int swarmIdx)
        {
            best = null; swarmIdx = -1; float bd = float.MaxValue; bool bestBiting = false, r2ok;
            float r2 = range * range;
            foreach (var r in Raider.All)
            {
                if (r.dead || (Turret1.On && !r.ring1)) continue; // TUR-1: ring 1 raiders only
                float d = Flat(r.pos - pos).sqrMagnitude; r2ok = d <= r2;
                if (!r2ok) continue;
                bool biting = r.Biting;
                if (biting && !bestBiting) { best = r; bd = d; bestBiting = true; continue; }
                if (biting == bestBiting && d < bd) { best = r; bd = d; }
            }
            if (best != null) return best.id;
            if (Turret1.On) return 0; // TUR-1: no swarm in ring 1
            swarmIdx = NearestSwarm(pos, range);
            return swarmIdx >= 0 ? -1 : 0;
        }

        static int NearestSwarm(Vector3 pos, float range)
        {
            int b = -1; float bd = range * range;
            for (int i = 0; i < Swarm.Count; i++) { if (!Swarm.Hittable(i)) continue; float d = Flat(Swarm.Pos[i] - pos).sqrMagnitude; if (d <= bd) { bd = d; b = i; } }
            return b;
        }
    }
}
