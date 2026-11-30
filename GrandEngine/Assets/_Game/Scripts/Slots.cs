using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // v8 casino, slice 1: every drill is a slot machine. Each ore it puts out is a spin:
    // most spins give 1 ore (a klink in the drill's own note), some give 2, a rare few hit the JACKPOT:
    // a pile of ore spills beside the drill, too big for its buffer, to be scooped by hand (hold E).
    // A good ship makes the floor HOT for a while: jackpot odds rise with the multiplier and the fire tier.
    // The odds are always shown honestly (drill window, HUD strip).
    public static class Slots
    {
        public const float DoubleOdds = 1f / 12f;
        public const float JackpotOdds = 1f / 300f, GrandOdds = 1f / 4000f; // tuned by bot runs: about every 2-4 min / 15-20 min
        public const int PileMin = 8, PileMax = 15;                 // on a starter vein; richer rings pay more (Deposit.Rich)
        // GRAND is a progressive pot: every spin on the floor (drill or hand) adds to it, any spin can win it at fixed odds
        public const float PotSeed = 25f, PotPerSpin = 0.008f;
        public const float HotTime = 60f, HotPerMult = 0.5f, HotPerTier = 0.5f, HotCap = 4f;
        public const float PileReach = 1.9f;

        public static float HotUntil = -999f, HotMult = 1f, Pot = PotSeed;
        public static int PileLo(float rich) => Mathf.RoundToInt(PileMin * rich);
        public static int PileHi(float rich) => Mathf.RoundToInt(PileMax * rich);
        public static int Spins, Doubles, Jackpots, Grands, JackpotOre;
        public static bool Hot => Time.time < HotUntil;
        public static float HotLeft => Mathf.Max(0, HotUntil - Time.time);
        public static float JackpotNow => JackpotOdds * (Hot ? HotMult : 1f);
        public static float GrandNow => GrandOdds * (Hot ? HotMult : 1f);
        public static string OneIn(float p) => p <= 0 ? "never" : $"1 in {Mathf.RoundToInt(1f / p)}";

        public static void Reset() { HotUntil = -999f; HotMult = 1f; Pot = PotSeed; Spins = Doubles = Jackpots = Grands = JackpotOre = 0; JackpotPile.All.Clear(); }

        // called by the engine when it ships
        public static void OnShip(float mult, int tier)
        {
            float m = Mathf.Min(HotCap, 1f + HotPerMult * Mathf.Max(0, mult - 1f) + HotPerTier * tier);
            if (m <= 1.05f) return;
            HotMult = Hot ? Mathf.Max(HotMult, m) : m;
            HotUntil = Time.time + HotTime;
            Telemetry.Log("hot_floor", "mult", HotMult, "odds", JackpotNow);
        }

        // one spin for a drill; returns how many ore go into its buffer
        public static int Spin(Drill d)
        {
            Spins++; Pot += PotPerSpin * d.deposit.Rich;
            float r = Random.value;
            if (r < GrandNow) { Jackpot(d.Centre, d, d.deposit.type, true, d.deposit.Rich); return 0; }
            if (r < GrandNow + JackpotNow) { Jackpot(d.Centre, d, d.deposit.type, false, d.deposit.Rich); return 0; }
            if (r < GrandNow + JackpotNow + DoubleOdds) { Doubles++; SlotPop.Make(d, 2); Sfx.Klink(d.Note, true); return 2; }
            SlotPop.Make(d, 1); Sfx.Klink(d.Note, false);
            return 1;
        }

        // a hand pick: same odds, the pile lands at your feet
        public static int SpinHand(Vector3 at, OreType t, float rich = 1f)
        {
            Spins++; Pot += PotPerSpin * rich;
            float r = Random.value;
            if (r < GrandNow + JackpotNow) { Jackpot(at + new Vector3(0.9f, 0, 0.9f), null, t, r < GrandNow, rich); return 1; }
            if (r < GrandNow + JackpotNow + DoubleOdds) { Doubles++; Sfx.Klink(1.25f, true); return 2; }
            Sfx.Klink(1f, false);
            return 1;
        }

        // d = the drill (null for a hand pick: the pile lands at 'at')
        static void Jackpot(Vector3 at, Drill d, OreType t, bool grand, float rich)
        {
            int n = grand ? Mathf.FloorToInt(Pot) : Random.Range(PileLo(rich), PileHi(rich) + 1);
            if (grand) Pot = PotSeed;
            else if (Hot) n = Mathf.RoundToInt(n * (1f + 0.25f * (HotMult - 1f)));
            if (grand) Grands++; else Jackpots++;
            JackpotOre += n;
            if (d) JackpotPile.Make(d, n); else JackpotPile.MakeAt(at, t, n);
            JackpotColumn.Make(d ? d.Centre : at, Ore.Color(t), grand);
            Sfx.Jackpot(grand);
            IsoCamera.Kick(grand ? 1.1f : 0.45f);
            string where = grand ? (d ? $"a {Ore.Name(t).ToLower()} drill won the pot: {n} ore" : $"your pick won the pot: {n} {Ore.Name(t).ToLower()}") : d ? $"a {Ore.Name(t).ToLower()} drill spilled {n} ore" : $"your pick broke open {n} {Ore.Name(t).ToLower()}";
            EngineCore.I?.Flash?.Invoke((grand ? "GRAND JACKPOT!!!   " : "JACKPOT!   ") + where + "   (hold E to scoop it)", grand ? new Color(1f, 0.95f, 0.5f) : new Color(1f, 0.85f, 0.25f));
            Telemetry.Log(grand ? "grand_jackpot" : "jackpot", "ore", t.ToString(), "n", n, "hot", Hot, "odds", grand ? GrandNow : JackpotNow, "source", d ? "drill" : "hand");
        }
    }

    // A small pop over the drill: an ore cube jumps up and fades. A double throws two and a gold glint.
    public class SlotPop : MonoBehaviour
    {
        float t; Vector3 v; Material m; Color c;
        public static void Make(Drill d, int n)
        {
            if (!d || !Camera.main) return;
            for (int i = 0; i < n; i++)
            {
                var c = n > 1 && i == 1 ? new Color(1f, 0.85f, 0.3f) : Ore.Color(d.deposit.type);
                var g = Prim.Shape(PrimitiveType.Cube, "SlotPop", null, Vector3.one * (n > 1 ? 0.38f : 0.3f), d.Centre + Vector3.up * (1.2f + 0.7f * d.size.x), Color.white);
                var p = g.AddComponent<SlotPop>();
                p.c = c; p.m = Prim.Emissive(c); p.m.SetColor("_EmissionColor", c * (n > 1 ? 2.5f : 1.2f));
                g.GetComponent<Renderer>().sharedMaterial = p.m;
                p.v = new Vector3((i - (n - 1) * 0.5f) * 1.2f, 3.2f + (n > 1 ? 1f : 0f), 0);
            }
        }
        void Update()
        {
            t += Time.deltaTime;
            v += Vector3.down * 9f * Time.deltaTime;
            transform.position += v * Time.deltaTime;
            transform.Rotate(0, 400f * Time.deltaTime, 0);
            transform.localScale *= 1f - 0.9f * Time.deltaTime;
            if (t > 0.6f) Destroy(gameObject);
        }
        void OnDestroy() { if (m) Destroy(m); }
    }

    // The jackpot pile: a heap of ore cubes beside the drill. Hold E to scoop it into your carry.
    public class JackpotPile : MonoBehaviour
    {
        public static readonly List<JackpotPile> All = new List<JackpotPile>();
        public readonly List<OreType> ore = new List<OreType>();
        readonly List<GameObject> cubes = new List<GameObject>();
        public float age;

        public static JackpotPile Make(Drill d, int n)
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
            var go = new GameObject("JackpotPile"); go.transform.position = new Vector3(at.x, 0, at.z);
            var p = go.AddComponent<JackpotPile>();
            for (int i = 0; i < n; i++) p.Add(d.deposit.type);
            All.Add(p);
            return p;
        }

        public static JackpotPile MakeAt(Vector3 at, OreType t, int n)
        {
            var go = new GameObject("JackpotPile"); go.transform.position = new Vector3(at.x, 0, at.z);
            var p = go.AddComponent<JackpotPile>();
            for (int i = 0; i < n; i++) p.Add(t);
            All.Add(p);
            return p;
        }

        void Add(OreType t)
        {
            ore.Add(t);
            int i = cubes.Count;
            float a = i * 2.4f, r = 0.15f + 0.08f * Mathf.Sqrt(i);
            var c = Prim.Shape(PrimitiveType.Cube, "PileOre", transform, Vector3.one * 0.28f, new Vector3(Mathf.Cos(a) * r, 0.14f + 0.12f * (i / 8), Mathf.Sin(a) * r), Ore.Color(t));
            c.transform.localRotation = Quaternion.Euler(Random.Range(0, 40f), Random.Range(0, 360f), Random.Range(0, 40f));
            cubes.Add(c);
        }

        public OreType TakeOne()
        {
            var t = ore[ore.Count - 1]; ore.RemoveAt(ore.Count - 1);
            var c = cubes[cubes.Count - 1]; cubes.RemoveAt(cubes.Count - 1); Destroy(c);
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

        public static JackpotPile Nearest(Vector3 p, float r)
        {
            JackpotPile best = null; float bd = r * r;
            foreach (var q in All) { if (!q) continue; var v = q.transform.position - p; v.y = 0; if (v.sqrMagnitude < bd) { bd = v.sqrMagnitude; best = q; } }
            return best;
        }
    }

    // A column of light over a drill that hit the jackpot: you can see it from across the field.
    public class JackpotColumn : MonoBehaviour
    {
        float t, size = 1f, life = 2.6f; Material m; Light l; Color c; Transform beam;
        public static void Make(Vector3 at, Color ore, bool grand = false)
        {
            var go = new GameObject("JackpotColumn"); go.transform.position = at;
            var j = go.AddComponent<JackpotColumn>();
            j.c = Color.Lerp(ore, new Color(1f, 0.85f, 0.3f), 0.6f);
            j.m = Prim.Emissive(j.c); j.m.SetColor("_EmissionColor", j.c * 6f);
            if (grand) { j.size = 2.6f; j.life = 5f; j.c = new Color(1f, 0.92f, 0.55f); j.m.SetColor("_EmissionColor", j.c * 6f); }
            j.beam = Prim.Shape(PrimitiveType.Cylinder, "Beam", go.transform, new Vector3(0.9f * j.size, 14f * j.size, 0.9f * j.size), new Vector3(0, 14f * j.size, 0), Color.white).transform;
            j.beam.GetComponent<Renderer>().sharedMaterial = j.m;
            j.l = new GameObject("Light").AddComponent<Light>(); j.l.transform.SetParent(go.transform, false); j.l.transform.localPosition = Vector3.up * 3f;
            j.l.type = LightType.Point; j.l.range = 14f * j.size; j.l.color = j.c; j.l.intensity = 30f;
            for (int i = 0; i < (grand ? 60 : 18); i++)
            {
                var coin = Prim.Shape(PrimitiveType.Cylinder, "Coin", null, new Vector3(0.35f, 0.04f, 0.35f), at + Vector3.up * 2f, new Color(1f, 0.82f, 0.3f), true);
                coin.layer = Layers.Debris;
                var rb = coin.AddComponent<Rigidbody>(); rb.linearVelocity = Random.insideUnitSphere * (grand ? 8f : 4f) + Vector3.up * (grand ? 14f : 9f); rb.angularVelocity = Random.insideUnitSphere * 20f;
                Destroy(coin, grand ? 4f : 2.5f);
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
