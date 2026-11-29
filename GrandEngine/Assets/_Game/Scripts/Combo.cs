using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // v6 combo burn. "If you push it, you feed it": only your hands and the combo arm you fire (Q) write to the fuel line.
    // Belt fuel is bulk: it keeps the burn alive, adds no heat and never touches the line.
    public class ComboDef
    {
        public string name, pattern;
        public float mult;
        public int len;
        public System.Func<OreType[], bool> match;
        public bool known;
        public int hits;
    }

    public static class Combo
    {
        static Family F(OreType t) => t == OreType.Coal ? (Family)(-1) : Ore.FamilyOf(t);
        static bool IsOre(OreType t) => !Ore.Processed(t);

        // Checked on the tail of the line, first match wins. Placeholder numbers from the Design Studio toy.
        public static readonly List<ComboDef> Defs = new List<ComboDef>
        {
            new ComboDef { name = "Spark", pattern = "2 of a metal, then aurite", mult = 3f, len = 3,
                match = a => F(a[0]) == F(a[1]) && F(a[0]) != Family.Aurite && F(a[2]) == Family.Aurite },
            new ComboDef { name = "Full spectrum", pattern = "iron, copper, aurite (any order)", mult = 2.5f, len = 3,
                match = a => F(a[0]) != F(a[1]) && F(a[1]) != F(a[2]) && F(a[0]) != F(a[2]) },
            new ComboDef { name = "Bronze weave", pattern = "I-C-I or C-I-C", mult = 2f, len = 3, known = true,
                match = a => F(a[0]) == F(a[2]) && F(a[0]) != F(a[1]) && F(a[0]) != Family.Aurite && F(a[1]) != Family.Aurite },
            new ComboDef { name = "Pure run", pattern = "3 of the same metal", mult = 1.5f, len = 3, known = true,
                match = a => F(a[0]) == F(a[1]) && F(a[1]) == F(a[2]) },
            new ComboDef { name = "Refined chain", pattern = "ore, then bar of the same metal", mult = 1.8f, len = 2,
                match = a => IsOre(a[0]) && !IsOre(a[1]) && F(a[0]) == F(a[1]) },
        };

        public const int LineMax = 4;
        public const float BaseCap = 6f, StreakStep = 0.1f, HeatPerMult = 3f, HandHeat = 1.5f;
        public const float ArmCatch = 3f; // the arm grabs one useful item from the belt inflow every few seconds

        public static float Cap => BaseCap + GameState.StreakCapBonus;

        public static ComboDef Find(List<OreType> line, int end, bool knownOnly = false, bool threeOnly = false)
        {
            foreach (var d in Defs)
            {
                if (knownOnly && !d.known) continue;
                if (threeOnly && d.len != 3) continue;
                if (end < d.len) continue;
                var a = new OreType[d.len];
                for (int i = 0; i < d.len; i++) a[i] = line[end - d.len + i];
                if (d.match(a)) return d;
            }
            return null;
        }

        public static readonly OreType[] Basic = { OreType.Iron, OreType.Copper, OreType.Aurite, OreType.IronBar, OreType.CopperBar, OreType.AuriteCut };

        // Could these held items still become a known 3-item combo?
        public static bool CanComplete(List<OreType> held)
        {
            if (held.Count >= 3) return Find(held, 3, true, true) != null;
            var tmp = new List<OreType>(held);
            foreach (var t in Basic)
            {
                tmp.Add(t);
                bool ok = CanComplete(tmp);
                tmp.RemoveAt(tmp.Count - 1);
                if (ok) return true;
            }
            return false;
        }

        public static void ResetCodex() { foreach (var d in Defs) { d.known = d.name == "Bronze weave" || d.name == "Pure run"; d.hits = 0; } }
    }

    // The fuel line of one burn, its fire streak and the built-in combo arm.
    public class ComboLine
    {
        public readonly List<OreType> line = new List<OreType>();
        public readonly List<OreType> arm = new List<OreType>();
        public int Streak, BestStreak, Landed;
        public float BonusTotal, armT;
        public ComboDef LastDef;
        public float LastMult;
        public System.Action<ComboDef, float, float, bool> OnCombo; // def, mult, bonus, discovered
        public System.Action OnBreak;
        public System.Func<float, float, float> Gentle;
        public System.Func<float> BonusMult; // x2 in the red // heat added, softened inside the red band

        public int Tier => Streak >= 6 ? 3 : Streak >= 4 ? 2 : Streak >= 2 ? 1 : 0;
        public static string TierName(int t) => t >= 4 ? "WHITE HEAT" : t == 3 ? "BLAZING" : t == 2 ? "ON FIRE" : t == 1 ? "HEATING UP" : "";
        public float StreakBoost => 1f + Combo.StreakStep * Mathf.Max(0, Streak - 1);
        public bool ArmReady => arm.Count == 3 && Combo.Find(arm, 3, true, true) != null;
        public ComboDef ArmCombo => arm.Count == 3 ? Combo.Find(arm, 3, true, true) : null;

        public void ResetBurn() { line.Clear(); Streak = 0; BestStreak = 0; Landed = 0; BonusTotal = 0; }

        // Returns the heat this item adds (combo heat included) and any bonus fuel.
        public void Feed(OreType t, bool checkNow, ref float fuel, ref float heat)
        {
            if (!Tune.Combos) return; // v7.3: combos off, feeding is plain fuel
            if (Ore.Part(t)) return; // parts are bulk fuel until fabrication combos (v8)
            line.Add(t);
            if (!checkNow) return;
            Check(ref fuel, ref heat);
        }

        public void Check(ref float fuel, ref float heat)
        {
            var d = Combo.Find(line, line.Count);
            if (d != null)
            {
                Streak++;
                BestStreak = Mathf.Max(BestStreak, Streak);
                Landed++;
                float m = Mathf.Min(Combo.Cap, d.mult * StreakBoost);
                float sum = 0;
                for (int i = line.Count - d.len; i < line.Count; i++) sum += Ore.Value(line[i]);
                float bonus = sum * (m - 1f) * (BonusMult != null ? BonusMult() : 1f);
                fuel += bonus;
                float raw = (m - 1f) * Combo.HeatPerMult;
                heat += Gentle != null ? Gentle(heat, raw) : raw;
                BonusTotal += bonus;
                bool disc = !d.known;
                d.known = true;
                d.hits++;
                LastDef = d; LastMult = m;
                line.Clear();
                OnCombo?.Invoke(d, m, bonus, disc);
                return;
            }
            while (line.Count > Combo.LineMax)
            {
                line.RemoveAt(0);
                if (Streak > 0) { Streak = 0; OnBreak?.Invoke(); }
            }
        }

        // The arm catches belt items that keep a known combo possible. Returns true if it took the item.
        public bool ArmCatch(OreType t, float now)
        {
            if (Ore.Part(t) || arm.Count >= 3 || now - armT < Combo.ArmCatch) return false;
            arm.Add(t);
            if (!Combo.CanComplete(arm)) { arm.RemoveAt(arm.Count - 1); return false; }
            armT = now;
            return true;
        }
    }

    // Fire on the crown: flame tongues by streak tier, sparks on each combo, smoke when the streak breaks.
    public class EngineFire : MonoBehaviour
    {
        readonly List<Transform> tongues = new List<Transform>();
        Material mat;
        int tier;
        float level; // smoothed tier

        public static EngineFire Make(Transform engine)
        {
            var f = new GameObject("Fire").AddComponent<EngineFire>();
            f.transform.SetParent(engine, false);
            f.mat = Prim.Emissive(new Color(1f, 0.5f, 0.1f));
            for (int i = 0; i < 10; i++)
            {
                float a = i / 10f * Mathf.PI * 2;
                var t = Prim.Shape(PrimitiveType.Cube, "Flame", f.transform, Vector3.one, new Vector3(Mathf.Cos(a) * 2.4f, 7.9f, Mathf.Sin(a) * 2.4f), Color.white);
                t.GetComponent<Renderer>().sharedMaterial = f.mat;
                t.transform.localRotation = Quaternion.Euler(0, -a * Mathf.Rad2Deg, 0);
                f.tongues.Add(t.transform);
            }
            return f;
        }

        public void SetTier(int t) => tier = t;

        void Update()
        {
            level = Mathf.MoveTowards(level, tier, Time.deltaTime * 3f);
            bool on = level > 0.02f;
            for (int i = 0; i < tongues.Count; i++)
            {
                var tr = tongues[i];
                if (tr.gameObject.activeSelf != on) tr.gameObject.SetActive(on);
                if (!on) continue;
                float flick = 0.75f + 0.25f * Mathf.PerlinNoise(Time.time * (4f + 2f * level), i * 1.7f);
                float h = (0.6f + 1.3f * level) * flick;
                tr.localScale = new Vector3(0.45f + 0.1f * level, h, 0.45f);
                var p = tr.localPosition; p.y = 7.75f + h * 0.5f; tr.localPosition = p;
            }
            if (!on) return;
            var orange = new Color(1f, 0.45f, 0.08f);
            var hot = new Color(1f, 0.75f, 0.25f);
            var blue = new Color(0.25f, 0.6f, 1f);
            var c = level < 2f ? Color.Lerp(orange, hot, Mathf.Clamp01(level - 1f)) : Color.Lerp(hot, blue, Mathf.Clamp01(level - 2f));
            mat.SetColor("_BaseColor", c); mat.SetColor("_EmissionColor", c * (0.45f + 0.25f * level));
        }

        public void Burst(int n, Color c)
        {
            for (int i = 0; i < n; i++)
            {
                var s = Prim.Shape(PrimitiveType.Cube, "Spark", null, Vector3.one * Random.Range(0.12f, 0.25f), transform.position + Vector3.up * 8.6f + Random.insideUnitSphere, Color.white);
                var m = Prim.Emissive(c); m.SetColor("_EmissionColor", c * 4f);
                s.GetComponent<Renderer>().sharedMaterial = m;
                s.layer = Layers.Debris;
                s.AddComponent<SparkFly>().v = Random.insideUnitSphere * 7f + Vector3.up * 9f;
            }
        }

        public void Smoke()
        {
            for (int i = 0; i < 6; i++)
            {
                var s = Prim.Shape(PrimitiveType.Sphere, "Smoke", null, Vector3.one * 0.8f, transform.position + Vector3.up * 8.4f + Random.insideUnitSphere * 1.5f, new Color(0.3f, 0.3f, 0.32f));
                s.AddComponent<SmokePuff>();
            }
        }
    }

    public class SparkFly : MonoBehaviour
    {
        public Vector3 v; float t;
        void Update() { t += Time.deltaTime; v += Vector3.down * 18f * Time.deltaTime; transform.position += v * Time.deltaTime; transform.localScale *= 1f - 1.2f * Time.deltaTime; if (t > 1.2f) Destroy(gameObject); }
    }

    public class SmokePuff : MonoBehaviour
    {
        float t;
        void Update() { t += Time.deltaTime; transform.position += Vector3.up * 2f * Time.deltaTime; transform.localScale += Vector3.one * 1.2f * Time.deltaTime; if (t > 1.8f) Destroy(gameObject); }
    }
}
