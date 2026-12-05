using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // v8 slice 1: every ore a drill puts out is a strike:
    // most strikes give 1 ore (a klink in the drill's own note), some give 2 (a twin), a rare few SURGE:
    // a spill of ore lands beside the drill, too big for its buffer, to be gathered by hand (hold E).
    // A good ship makes the ground RESONATE for a while: surge odds rise with the multiplier and the fire tier.
    // The odds are always shown honestly (drill window, HUD strip).
    public static class Surges
    {
        public const float TwinOdds = 1f / 12f;
        public const float SurgeOdds = 1f / 300f, DeepOdds = 1f / 4000f; // tuned by bot runs: about every 2-4 min / 15-20 min
        public const int PileMin = 8, PileMax = 15;                 // on a starter vein; richer rings pay more (Deposit.Rich)
        // The Swell: every strike on the floor (drill or hand) adds to it; a Deep Surge releases all of it, at fixed odds
        public const float SwellSeed = 25f, SwellPerStrike = 0.008f;
        public const float ResonanceTime = 60f, ResonancePerMult = 0.5f, ResonancePerTier = 0.5f, ResonanceCap = 4f;
        public const float PileReach = 1.9f;

        public static float ResonanceUntil = -999f, ResonanceMult = 1f, Swell = SwellSeed;
        public static int PileLo(float rich) => Mathf.RoundToInt(PileMin * rich);
        public static int PileHi(float rich) => Mathf.RoundToInt(PileMax * rich);
        public static int Strikes, Twins, SurgeHits, DeepHits, SurgeOre;
        public static bool Resonant => Time.time < ResonanceUntil;
        public static float ResonanceLeft => Mathf.Max(0, ResonanceUntil - Time.time);
        public static float SurgeNow => SurgeOdds * (Resonant ? ResonanceMult : 1f);
        public static float DeepNow => DeepOdds * (Resonant ? ResonanceMult : 1f);
        public static string OneIn(float p) => p <= 0 ? "never" : $"1 in {Mathf.RoundToInt(1f / p)}";

        public static void Reset() { ResonanceUntil = -999f; ResonanceMult = 1f; Swell = SwellSeed; Strikes = Twins = SurgeHits = DeepHits = SurgeOre = 0; Spill.All.Clear(); Spill.ResetIds(); }

        // called by the engine when it ships
        public static void OnShip(float mult, int tier)
        {
            float m = Mathf.Min(ResonanceCap, 1f + ResonancePerMult * Mathf.Max(0, mult - 1f) + ResonancePerTier * tier);
            if (m <= 1.05f) return;
            ResonanceMult = Resonant ? Mathf.Max(ResonanceMult, m) : m;
            ResonanceUntil = Time.time + ResonanceTime;
            Telemetry.Log("resonance", "mult", ResonanceMult, "odds", SurgeNow);
        }

        // one strike for a drill; returns how many ore go into its buffer
        public static int Strike(Drill d)
        {
            Strikes++; Swell += SwellPerStrike * d.deposit.Rich;
            float r = Random.value;
            if (r < DeepNow) { Surge(d.Centre, d, d.deposit.type, true, d.deposit.Rich); return 0; }
            if (r < DeepNow + SurgeNow) { Surge(d.Centre, d, d.deposit.type, false, d.deposit.Rich); return 0; }
            // day 14: the pop and the klink are the view's (DrillView reads the drill's strike counters); the sim only counts
            d.StrikeNo++;
            if (r < DeepNow + SurgeNow + TwinOdds) { Twins++; d.TwinNo++; return 2; }
            return 1;
        }

        // a hand pick: same odds, the pile lands at your feet
        public static int StrikeHand(Vector3 at, OreType t, float rich = 1f)
        {
            Strikes++; Swell += SwellPerStrike * rich;
            float r = Random.value;
            if (r < DeepNow + SurgeNow) { Surge(at + new Vector3(0.9f, 0, 0.9f), null, t, r < DeepNow, rich); return 1; }
            if (r < DeepNow + SurgeNow + TwinOdds) { Twins++; Sfx.Klink(1.25f, true); return 2; }
            Sfx.Klink(1f, false);
            return 1;
        }

        // d = the drill (null for a hand pick: the pile lands at 'at')
        static void Surge(Vector3 at, Drill d, OreType t, bool deep, float rich)
        {
            int n = deep ? Mathf.FloorToInt(Swell) : Random.Range(PileLo(rich), PileHi(rich) + 1);
            if (deep) Swell = SwellSeed;
            else if (Resonant) n = Mathf.RoundToInt(n * (1f + 0.25f * (ResonanceMult - 1f)));
            if (deep) DeepHits++; else SurgeHits++;
            SurgeOre += n;
            if (d != null) Spill.Make(d, n); else Spill.MakeAt(at, t, n);
            SurgeColumn.Make(d != null ? d.Centre : at, Ore.Color(t), deep);
            Sfx.Surge(deep);
            IsoCamera.Kick(deep ? 1.1f : 0.45f);
            string where = deep ? (d != null ? $"a {Ore.Name(t).ToLower()} drill released the Swell: {n} ore" : $"your pick released the Swell: {n} {Ore.Name(t).ToLower()}") : d != null ? $"a {Ore.Name(t).ToLower()} drill spilled {n} ore" : $"your pick broke open {n} {Ore.Name(t).ToLower()}";
            EngineCore.I?.Flash?.Invoke((deep ? "DEEP SURGE!!!   " : "SURGE!   ") + where + "   (hold E to gather it)", deep ? new Color(1f, 0.95f, 0.5f) : new Color(1f, 0.85f, 0.25f));
            Telemetry.Log(deep ? "deep_surge" : "surge", "ore", t.ToString(), "n", n, "resonant", Resonant, "odds", deep ? DeepNow : SurgeNow, "source", d != null ? "drill" : "hand");
        }
    }

    // A small pop over the drill: an ore cube jumps up and fades. A double throws two and a gold glint.
    // Day 14 speed pass: pooled cubes and one shared material per colour and glow (a new GameObject and Material per strike cost
    // about 160 us). Made by DrillView from the drill's strike counters, never by the sim.
    public class StrikePop : MonoBehaviour
    {
        float t; Vector3 v;
        static readonly Stack<StrikePop> pool = new Stack<StrikePop>();
        static readonly Dictionary<(Color, float), Material> mats = new Dictionary<(Color, float), Material>();
        static Material Mat(Color c, float glow)
        {
            if (mats.TryGetValue((c, glow), out var m) && m) return m;
            m = Prim.Emissive(c); m.SetColor("_EmissionColor", c * glow);
            mats[(c, glow)] = m; return m;
        }
        public static void Make(Drill d, int n)
        {
            if (d == null || !Camera.main) return;
            for (int i = 0; i < n; i++)
            {
                var c = n > 1 && i == 1 ? new Color(1f, 0.85f, 0.3f) : Ore.Color(d.deposit.type);
                StrikePop p = null;
                while (pool.Count > 0 && !p) p = pool.Pop(); // a scene change destroys pooled cubes
                if (!p) p = Prim.Shape(PrimitiveType.Cube, "StrikePop", null, Vector3.one, Vector3.zero, Color.white).AddComponent<StrikePop>();
                var tr = p.transform;
                tr.position = d.Centre + Vector3.up * (1.2f + 0.7f * d.size.x); tr.rotation = Quaternion.identity; tr.localScale = Vector3.one * (n > 1 ? 0.38f : 0.3f);
                p.GetComponent<Renderer>().sharedMaterial = Mat(c, n > 1 ? 2.5f : 1.2f);
                p.t = 0f; p.v = new Vector3((i - (n - 1) * 0.5f) * 1.2f, 3.2f + (n > 1 ? 1f : 0f), 0);
                p.gameObject.SetActive(true);
            }
        }
        void Update()
        {
            t += Time.deltaTime;
            v += Vector3.down * 9f * Time.deltaTime;
            transform.position += v * Time.deltaTime;
            transform.Rotate(0, 400f * Time.deltaTime, 0);
            transform.localScale *= 1f - 0.9f * Time.deltaTime;
            if (t > 0.6f) { gameObject.SetActive(false); pool.Push(this); }
        }
    }

    // The spill: a heap of ore cubes beside the drill. Hold E to gather it into your carry.
    public class Spill : MonoBehaviour
    {
        public static readonly List<Spill> All = new List<Spill>();
        public readonly List<OreType> ore = new List<OreType>();
        readonly List<GameObject> cubes = new List<GameObject>();
        public float age;
        // recode part 2 (Sat 5 Dec): a sim id, so a PickUp command names its pile (co-op: the client's nearest may differ)
        public int id;
        static int nextId = 1;
        public static void ResetIds() => nextId = 1;
        static Spill Register(Spill p) { p.id = nextId++; All.Add(p); return p; }
        public static Spill ById(int id) { foreach (var q in All) if (q && q.id == id) return q; return null; }

        public static Spill Make(Drill d, int n)
        {
            // the first free tile on the drill's ring, else on top of the drill's edge
            Vector3 at = d.Centre + new Vector3(d.size.x * 0.5f + 1f, 0, 0);
            int s = d.size.x;
            for (int k = 0; k < 4 * (s + 2); k++)
            {
                int side = k % 4, j = k / 4 - 1;
                var t = side == 0 ? d.origin + new Vector2Int(j, s) : side == 1 ? d.origin + new Vector2Int(s, j) : side == 2 ? d.origin + new Vector2Int(j, -1) : d.origin + new Vector2Int(-1, j);
                if (Grid.Free(t)) { at = Grid.ToWorld(t); break; }
            }
            var go = new GameObject("Spill"); go.transform.position = new Vector3(at.x, 0, at.z);
            var p = go.AddComponent<Spill>();
            for (int i = 0; i < n; i++) p.Add(d.deposit.type);
            return Register(p);
        }

        public static Spill MakeAt(Vector3 at, OreType t, int n)
        {
            var go = new GameObject("Spill"); go.transform.position = new Vector3(at.x, 0, at.z);
            var p = go.AddComponent<Spill>();
            for (int i = 0; i < n; i++) p.Add(t);
            return Register(p);
        }

        // v8 slice 2: a spill of mixed items (a downed Diver, a dead Gleaner's loot)
        public static Spill MakeMixed(Vector3 at, List<OreType> items)
        {
            if (items.Count == 0) return null;
            var go = new GameObject("Spill"); go.transform.position = new Vector3(at.x, 0, at.z);
            var p = go.AddComponent<Spill>();
            foreach (var t in items) p.Add(t);
            return Register(p);
        }

        void Add(OreType t)
        {
            ore.Add(t);
            int i = cubes.Count;
            if (i >= 40) return; // big spills show 40 cubes; the label shows the count
            float a = i * 2.4f, r = 0.15f + 0.08f * Mathf.Sqrt(i);
            var c = Prim.Shape(PrimitiveType.Cube, "PileOre", transform, Vector3.one * 0.28f, new Vector3(Mathf.Cos(a) * r, 0.14f + 0.12f * (i / 8), Mathf.Sin(a) * r), Ore.Color(t));
            c.transform.localRotation = Quaternion.Euler(Random.Range(0, 40f), Random.Range(0, 360f), Random.Range(0, 40f));
            cubes.Add(c);
        }

        public OreType TakeOne()
        {
            var t = ore[ore.Count - 1]; ore.RemoveAt(ore.Count - 1);
            if (cubes.Count > ore.Count) { var c = cubes[cubes.Count - 1]; cubes.RemoveAt(cubes.Count - 1); Destroy(c); }
            if (ore.Count == 0) { All.Remove(this); Destroy(gameObject); }
            return t;
        }

        void Update()
        {
            age += Time.deltaTime;
            // the pile glints now and then so you can find it
            if (cubes.Count > 0 && Random.value < Time.deltaTime * 2f) cubes[Random.Range(0, cubes.Count)].transform.Rotate(0, 90, 0);
        }
        void OnDestroy() { All.Remove(this); }

        public static Spill Nearest(Vector3 p, float r)
        {
            Spill best = null; float bd = r * r;
            foreach (var q in All) { if (!q) continue; var v = q.transform.position - p; v.y = 0; if (v.sqrMagnitude < bd) { bd = v.sqrMagnitude; best = q; } }
            return best;
        }
    }

    // A column of light over a drill that surged: you can see it from across the field.
    public class SurgeColumn : MonoBehaviour
    {
        float t, size = 1f, life = 2.6f; Material m; Light l; Color c; Transform beam;
        public static void Make(Vector3 at, Color ore, bool deep = false)
        {
            var go = new GameObject("SurgeColumn"); go.transform.position = at;
            var j = go.AddComponent<SurgeColumn>();
            j.c = Color.Lerp(ore, new Color(1f, 0.85f, 0.3f), 0.6f);
            j.m = Prim.Emissive(j.c); j.m.SetColor("_EmissionColor", j.c * 6f);
            if (deep) { j.size = 2.6f; j.life = 5f; j.c = new Color(1f, 0.92f, 0.55f); j.m.SetColor("_EmissionColor", j.c * 6f); }
            j.beam = Prim.Shape(PrimitiveType.Cylinder, "Beam", go.transform, new Vector3(0.9f * j.size, 14f * j.size, 0.9f * j.size), new Vector3(0, 14f * j.size, 0), Color.white).transform;
            j.beam.GetComponent<Renderer>().sharedMaterial = j.m;
            j.l = new GameObject("Light").AddComponent<Light>(); j.l.transform.SetParent(go.transform, false); j.l.transform.localPosition = Vector3.up * 3f;
            j.l.type = LightType.Point; j.l.range = 14f * j.size; j.l.color = j.c; j.l.intensity = 30f;
            for (int i = 0; i < (deep ? 60 : 18); i++)
            {
                var spark = Prim.Shape(PrimitiveType.Cylinder, "Spark", null, new Vector3(0.35f, 0.04f, 0.35f), at + Vector3.up * 2f, new Color(1f, 0.82f, 0.3f), true);
                spark.layer = Layers.Debris;
                var rb = spark.AddComponent<Rigidbody>(); rb.linearVelocity = Random.insideUnitSphere * (deep ? 8f : 4f) + Vector3.up * (deep ? 14f : 9f); rb.angularVelocity = Random.insideUnitSphere * 20f;
                Destroy(spark, deep ? 4f : 2.5f);
            }
        }
        void Update()
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(1f - t / life);
            float wob = size > 1f ? 1f + 0.15f * Mathf.Sin(t * 14f) : 1f;
            beam.localScale = new Vector3(0.9f * size * (0.4f + 0.6f * k) * wob, 14f * size, 0.9f * size * (0.4f + 0.6f * k) * wob);
            m.SetColor("_EmissionColor", c * 6f * k);
            l.intensity = 30f * k;
            if (t > life) Destroy(gameObject);
        }
        void OnDestroy() { if (m) Destroy(m); }
    }
}
