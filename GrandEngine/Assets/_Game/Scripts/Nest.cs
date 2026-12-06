using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Build A item 7: the Siphon nest. Spec: reports/Systems - Loop v3.md (item 7) and
    // reports/Systems - Call-downs and crater fuel.md. Numbers are knobs (nest_*) in knobs.csv.
    //  - The first nest digs in nest_first_after_s after Automation is researched, at the edge of an open side.
    //    Later ones come nest_every_s after the last one dies. One at a time.
    //  - Spotting it (the Driver within nest_spot_m) teaches the engine the Power Stroke (StrikeCall.Unlock).
    //  - The first nest is guarded by the herald Knocker.
    //  - Health nest_hp, guns do x nest_gun_mult, it regenerates after a pause, and it spits Siphons while hit.
    //  - While it stands, raids come from it (Fight.StartRaid). Killed: a bounty, Noise drops, a warm crater stays.
    public class Nest : MonoBehaviour
    {
        public static Nest I;
        public static float FirstSeenAt = -1;
        public static int Killed, Made;
        static float nextAt = -1;

        public float hp; public int side;
        float lastHit = -99f, spawnT, age;
        bool spotted;
        Gleaner guard;
        Transform mound, beam; Material glowM; Light glow;
        static readonly List<GameObject> craters = new List<GameObject>();

        static float K(string k, float d) => Knobs.Get(k, d);
        public static float MaxHp => K("nest_hp", 45f);

        public static void ResetAll() // not "Reset": Unity calls a MonoBehaviour's Reset() on AddComponent in the editor
        {
            if (I) Destroy(I.gameObject);
            I = null; FirstSeenAt = -1; Killed = Made = 0; nextAt = -1;
            foreach (var c in craters) if (c) Destroy(c);
            craters.Clear();
        }

        // From Fight.Update.
        public static void Tick()
        {
            if (I) { I.Live(); return; }
            if (Knobs.GetI("nests_on", 0) == 0) return; // M1-05 (Lead call): no nests in M1, so no herald Knocker either; the code stays for later
            if (nextAt < 0)
            {
                if (!Tech.Done.Contains("automation")) return; // nests come with tier 1
                nextAt = Fight.T + K("nest_first_after_s", 600f);
            }
            if (Fight.T < nextAt || Fight.Breaching) return;
            int side = Fight.PickSideFor();
            if (side < 0) return;
            if (!Make(side)) nextAt = Fight.T + 10f; // the Driver is too close to every spot: try again soon
        }

        // Retune 2: at least nest_min_dist_m from the Driver, on this side's half of the ground (120 x 120 m).
        // Item 8 (director 2026-12-02): with the Gasket, the nest digs in outside it, so its raids come through a gate: between
        // gasket_half_m + nest_gasket_gap_m and map_half_m - nest_edge_m out from the centre, in this side's quarter, and at least
        // nest_ore_clear_m from any ore. The front still follows the nest (Fronts.Pick).
        public static bool Range(out float lo, out float hi)
        {
            bool gk = Gasket.On;
            lo = gk ? Gasket.Line + K("nest_gasket_gap_m", 15f) : Mathf.Min(EngineCore.Half + Power.Radius + 10f, 54f);
            hi = gk ? Layout.MapHalf - K("nest_edge_m", 10f) : 56f;
            return gk;
        }
        public static bool OreClear(Vector3 at, float r)
        {
            var c = Grid.ToTile(at); int n = Mathf.CeilToInt(r) + 1;
            for (int dx = -n; dx <= n; dx++)
                for (int dz = -n; dz <= n; dz++)
                {
                    var t = new Vector2Int(c.x + dx, c.y + dz);
                    if (!Grid.deposits.ContainsKey(t)) continue;
                    float ex = t.x - at.x, ez = t.y - at.z; // from the exact spot, not the rounded tile
                    if (ex * ex + ez * ez < r * r) return false;
                }
            return true;
        }
        // a spot for a nest on this side, or null (the Driver too close to every try, or no room)
        public static Vector3? PickSpot(int side, int tries = 40)
        {
            var en = Engineer.I;
            float min = K("nest_min_dist_m", 60f), clear = K("nest_ore_clear_m", 8f);
            bool gk = Range(out float lo, out float hi);
            for (int i = 0; i < tries; i++)
            {
                float o = Random.Range(lo, hi);
                Vector3 at = Fight.Out(side) * o + Fight.Across(side) * (gk ? Random.Range(-o, o) : Random.Range(-50f, 50f)); // gk: inside this side's quarter
                if (Mathf.Abs(at.x) > hi || Mathf.Abs(at.z) > hi) continue;
                if (en && Flat(en.transform.position - at).magnitude < min) continue;
                if (gk && !OreClear(at, clear)) continue;
                return at;
            }
            return null;
        }
        static bool Make(int side)
        {
            var spot = PickSpot(side);
            bool found = spot.HasValue; Vector3 at = found ? spot.Value : Vector3.zero;
            if (!found) return false;
            var go = new GameObject("Nest");
            go.transform.position = new Vector3(at.x, 0, at.z);
            var n = go.AddComponent<Nest>();
            n.side = side; n.hp = MaxHp; I = n; Made++;
            var col = go.AddComponent<SphereCollider>(); col.radius = 2.2f; col.center = new Vector3(0, 1.2f, 0); // the gun's raycast hits it
            n.mound = new GameObject("Mound").transform; n.mound.SetParent(go.transform, false);
            var scrap = new Color(0.22f, 0.18f, 0.16f); var rust = new Color(0.36f, 0.2f, 0.12f);
            Prim.Shape(PrimitiveType.Sphere, "Heap", n.mound, new Vector3(4.6f, 2.4f, 4.2f), new Vector3(0, 0.6f, 0), scrap);
            for (int i = 0; i < 7; i++)
            {
                float a = i * 51f * Mathf.Deg2Rad;
                var plate = Prim.Shape(PrimitiveType.Cube, "Scrap", n.mound, new Vector3(Random.Range(0.8f, 1.6f), 0.12f, Random.Range(0.5f, 1.1f)), new Vector3(Mathf.Cos(a) * 1.4f, 1.1f + 0.2f * (i % 3), Mathf.Sin(a) * 1.3f), i % 2 == 0 ? rust : scrap);
                plate.transform.localRotation = Quaternion.Euler(Random.Range(-35f, 35f), Random.Range(0f, 360f), Random.Range(-35f, 35f));
            }
            n.glowM = Prim.Emissive(new Color(1f, 0.45f, 0.15f)); n.glowM.SetColor("_EmissionColor", new Color(1f, 0.4f, 0.1f) * 3f);
            var mouth = Prim.Shape(PrimitiveType.Cylinder, "Mouth", n.mound, new Vector3(1.3f, 0.05f, 1.3f), new Vector3(0, 1.78f, 0), Color.white);
            mouth.GetComponent<Renderer>().sharedMaterial = n.glowM;
            // the marker: a thin heat beam you can see from the engine
            var b = Prim.Shape(PrimitiveType.Cylinder, "Beam", go.transform, new Vector3(0.35f, 18f, 0.35f), new Vector3(0, 18f, 0), Color.white);
            b.GetComponent<Renderer>().sharedMaterial = n.glowM;
            b.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            n.beam = b.transform;
            n.glow = new GameObject("Glow").AddComponent<Light>(); n.glow.transform.SetParent(go.transform, false); n.glow.transform.localPosition = Vector3.up * 2.5f;
            n.glow.type = LightType.Point; n.glow.range = 10f; n.glow.color = new Color(1f, 0.5f, 0.2f); n.glow.intensity = 8f;
            n.mound.localScale = Vector3.one * 0.2f;
            // the herald Knocker guards the first nest
            if (Made == 1)
            {
                n.guard = Gleaner.Make(go.transform.position + Fight.Across(side) * 3.5f - Fight.Out(side) * 2f, side, true, false);
                n.guard.guardAt = n.guard.transform.position;
            }
            Fight.Flash($"SOMETHING DIGS IN past the {Fight.SideName(side)} side   a nest (go and look)", new Color(1f, 0.55f, 0.25f));
            Fight.Note($"NEST dug in at the {Fight.SideName(side)} side (#{Made}{(n.guard ? ", herald Knocker guarding" : "")})");
            Telemetry.Log("nest_made", "side", Fight.SideName(side), "n", Made, "guard", n.guard != null);
            return true;
        }

        void Live()
        {
            float dt = Time.deltaTime;
            age += dt;
            mound.localScale = Vector3.one * Mathf.Lerp(0.2f, 1f, Mathf.Clamp01(age / 30f)); // it grows
            float pulse = 0.75f + 0.25f * Mathf.Sin(Time.time * 2.2f);
            glowM.SetColor("_EmissionColor", new Color(1f, 0.4f, 0.1f) * 3f * pulse);
            var en = Engineer.I;
            if (!spotted && en && !en.Dead && Flat(en.transform.position - transform.position).magnitude < K("nest_spot_m", 35f))
            {
                spotted = true;
                if (FirstSeenAt < 0) { FirstSeenAt = Fight.T; StrikeCall.Unlock(); }
                Fight.Note($"NEST spotted at the {Fight.SideName(side)} side");
                Telemetry.Log("nest_spotted", "side", Fight.SideName(side));
            }
            float since = Fight.T - lastHit;
            if (since > K("nest_regen_after_s", 8f) && hp < MaxHp) hp = Mathf.Min(MaxHp, hp + K("nest_regen", 2f) * dt);
            // while it is being hit (the last 3 s), it spits Siphons that go for the Driver
            if (since < 3f)
            {
                spawnT -= dt;
                if (spawnT <= 0)
                {
                    spawnT = K("nest_spawn_every_s", 10f);
                    int n = Knobs.GetI("nest_spawn", 3);
                    if (Gleaner.All.Count + n <= Knobs.GetI("max_alive", 40))
                        for (int i = 0; i < n; i++)
                        {
                            var g = Gleaner.Make(transform.position + new Vector3(Random.Range(-2.5f, 2.5f), 0, Random.Range(-2.5f, 2.5f)), side, false, false);
                            g.biter = true;
                        }
                    Telemetry.Log("nest_spawn", "n", n, "hp", hp);
                }
            }
            else spawnT = 0f; // the first hit after a pause spits at once
        }

        static Vector3 Flat(Vector3 v) { v.y = 0; return v; }

        // gun: true for a bullet (x nest_gun_mult), false for a stroke
        public void Hit(float dmg, bool gun)
        {
            if (hp <= 0) return;
            if (gun) dmg *= K("nest_gun_mult", 0.2f);
            hp -= dmg; lastHit = Fight.T;
            if (!spotted) { spotted = true; if (FirstSeenAt < 0) { FirstSeenAt = Fight.T; StrikeCall.Unlock(); } }
            if (hp <= 0) Kill();
        }

        void Kill()
        {
            Killed++;
            Fronts.NestCleared();
            var at = transform.position;
            bool x3 = Random.value < K("raid_bounty_x3", 0.1f);
            int n = Random.Range(Knobs.GetI("nest_bounty_min", 12), Knobs.GetI("nest_bounty_max", 24) + 1) * (x3 ? 3 : 1);
            var t = Random.value < 0.5f ? OreType.Iron : OreType.Copper;
            if (n > 0) Spill.MakeAt(at - Fight.Out(side) * 4f, t, n); // M1-05: a 0 bounty pays and shows nothing
            SurgeColumn.Make(at, Ore.Color(t), true);
            Sfx.Boom(); IsoCamera.Kick(0.6f);
            float drop = K("nest_noise_drop", 40f);
            Fight.Attention = Mathf.Max(0f, Fight.Attention - drop);
            if (guard) guard.guardAt = null;
            WarmCrater.Make(at);
            Fight.Flash("Nest cleared.", new Color(0.8f, 0.8f, 0.8f)); // quiet line (Lead item 6): the bounty is still paid, no odds / x3 on screen
            Fight.Note($"NEST KILLED at the {Fight.SideName(side)} side after {age:0}s; {(n > 0 ? $"bounty {n} {t}{(x3 ? " (x3)" : "")}" : "no bounty")}; noise -{drop:0}");
            Telemetry.Log("nest_kill", "side", Fight.SideName(side), "age", age, "bounty", n, "x3", x3);
            I = null;
            nextAt = Fight.T + K("nest_every_s", 900f);
            Destroy(gameObject);
        }

        void OnDestroy() { if (glowM) Destroy(glowM); if (I == this) I = null; }

        public static void RegisterCrater(GameObject g) => craters.Add(g);
    }

    // What a killed nest leaves: a steaming, glowing crater. Not usable in Milestone 1 (crater fuel comes later).
    public class WarmCrater : MonoBehaviour
    {
        float puffT, near; bool told; Material m;

        public static void Make(Vector3 at)
        {
            var go = new GameObject("WarmCrater"); go.transform.position = new Vector3(at.x, 0, at.z);
            var c = go.AddComponent<WarmCrater>();
            Prim.Shape(PrimitiveType.Cylinder, "Rim", go.transform, new Vector3(5f, 0.12f, 5f), new Vector3(0, 0.06f, 0), new Color(0.16f, 0.13f, 0.12f));
            c.m = Prim.Emissive(new Color(1f, 0.4f, 0.12f)); c.m.SetColor("_EmissionColor", new Color(1f, 0.35f, 0.1f) * 2f);
            var core = Prim.Shape(PrimitiveType.Cylinder, "Heat", go.transform, new Vector3(2.4f, 0.02f, 2.4f), new Vector3(0, 0.13f, 0), Color.white);
            core.GetComponent<Renderer>().sharedMaterial = c.m;
            var l = new GameObject("Glow").AddComponent<Light>(); l.transform.SetParent(go.transform, false); l.transform.localPosition = Vector3.up * 1.5f;
            l.type = LightType.Point; l.range = 7f; l.color = new Color(1f, 0.45f, 0.2f); l.intensity = 4f;
            Nest.RegisterCrater(go);
        }

        void Update()
        {
            float pulse = 0.7f + 0.3f * Mathf.Sin(Time.time * 1.3f);
            m.SetColor("_EmissionColor", new Color(1f, 0.35f, 0.1f) * 2f * pulse);
            puffT -= Time.deltaTime;
            if (puffT <= 0)
            {
                puffT = 0.6f;
                var s = Prim.Shape(PrimitiveType.Sphere, "Steam", null, Vector3.one * 0.6f, transform.position + new Vector3(Random.Range(-1f, 1f), 0.4f, Random.Range(-1f, 1f)), new Color(0.75f, 0.72f, 0.7f));
                s.layer = Layers.Debris;
                s.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                s.AddComponent<SteamPuff>();
            }
            var en = Engineer.I;
            near -= Time.deltaTime;
            if (en && !en.Dead)
            {
                var d = en.transform.position - transform.position; d.y = 0;
                if (d.magnitude < 5f) { if (!told || near <= 0) { told = true; near = 30f; Fight.Flash("THE HEAT RUNS DEEP.   You need a way to tap it.", new Color(1f, 0.6f, 0.3f)); } }
            }
        }

        void OnDestroy() { if (m) Destroy(m); }
    }

    public class SteamPuff : MonoBehaviour
    {
        float t;
        void Update()
        {
            t += Time.deltaTime;
            transform.position += Vector3.up * 1.2f * Time.deltaTime;
            transform.localScale = Vector3.one * (0.6f + t * 1.2f);
            if (t > 2f) Destroy(gameObject);
        }
    }
}
