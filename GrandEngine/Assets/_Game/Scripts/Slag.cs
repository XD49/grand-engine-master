using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // v8-night: Slagborn. Risky burns spill slag out of the open intake: an over-rev spills 1 puddle, a redline 2,
    // a meltdown 3 + 1 per charge. A puddle glows, then dims. When it has cooled (Tune.SlagWake seconds) it wakes as a
    // slagborn: a slow lump that crawls back to the engine wall. Each building it crosses, it sits on and jams.
    // At the wall it climbs in and cracks the engine.
    // Answers: hands scoop a puddle (hold E) or break a slagborn (hold E, slower). Every ship sends a shockwave
    // (bigger with the multiplier and the fire tier) that shatters slagborn back into puddles. Scooped slag pays embers.
    public static class SlagTune
    {
        public const float Wake = 75f;          // a puddle wakes after this many seconds
        public const float WarnAt = 20f;        // the last seconds: it pulses and its ring closes in
        public const float Speed = 0.45f;       // m/s
        public const float Sit = 18f;           // seconds it sits on (and jams) each building it crosses
        public const float Crack = 4f;          // integrity it takes when it climbs into the engine
        public const float ScoopTime = 0.5f, BreakTime = 1.4f, Reach = 1.7f;
        public const int SlagPerEmber = 3;
        public const int MaxPuddles = 30;
        public const int OverRev = 1, Redline = 2, MeltBase = 3, MeltPerCharge = 1;
        // shockwave reach past the engine wall: base + per multiplier step + per fire tier
        public const float WaveBase = 4f, WavePerMult = 3f, WavePerTier = 2.5f, WaveMax = 26f;
    }

    public class SlagField : MonoBehaviour
    {
        public static SlagField I;
        public readonly List<SlagPuddle> puddles = new List<SlagPuddle>();
        public readonly List<Slagborn> walkers = new List<Slagborn>();
        public static int Scooped, Broken, Woke, Climbed, Shattered, Spilled, EmbersPaid, Sits;
        public static bool Told;
        int scoopBank;

        public static void Make() { I = new GameObject("SlagField").AddComponent<SlagField>(); }
        public static void ResetStats() { Scooped = Broken = Woke = Climbed = Shattered = Spilled = EmbersPaid = Sits = 0; Told = false; }
        void OnDestroy() { if (I == this) I = null; }

        // ---- sources
        public static void Spill(int n, string why)
        {
            if (!I || n <= 0) return;
            int made = 0;
            for (int i = 0; i < n && I.puddles.Count < SlagTune.MaxPuddles; i++) if (I.SpillOne()) made++;
            if (made == 0) return;
            Spilled += made;
            Telemetry.Log("slag_spill", "n", made, "why", why, "puddles", I.puddles.Count);
            if (!Told) { Told = true; EngineCore.I?.Flash?.Invoke("SLAG SPILLS FROM THE INTAKE: scoop it (hold E) before it cools and wakes", new Color(1f, 0.5f, 0.2f)); }
        }

        bool SpillOne()
        {
            // out of the open (south) intake, onto the ground in front of it
            for (int tries = 0; tries < 24; tries++)
            {
                float x = Random.Range(-EngineCore.Half + 1f, EngineCore.Half - 1f);
                float z = -EngineCore.Half - Random.Range(1.5f, 11f);
                var p = new Vector3(x, 0, z);
                bool near = false; foreach (var q in puddles) if ((q.transform.position - p).sqrMagnitude < 1.4f) near = true;
                if (near) continue;
                if (tries < 16 && !Grid.Free(Grid.ToTile(p))) continue; // prefer open ground, but it can land on buildings
                puddles.Add(SlagPuddle.Make(p, SlagTune.Wake));
                return true;
            }
            return false;
        }

        // ---- the burn's answer: every ship shatters slagborn inside the wave
        public static float WaveReach(float mult, int tier) => Mathf.Min(SlagTune.WaveMax, SlagTune.WaveBase + SlagTune.WavePerMult * (mult - 1f) + SlagTune.WavePerTier * tier);

        public static int Shockwave(float reach, bool blast)
        {
            if (!I) return 0;
            ShockRing.Make(reach + EngineCore.Half, blast ? new Color(1f, 0.3f, 0.15f) : new Color(1f, 0.75f, 0.35f));
            int n = 0;
            foreach (var w in I.walkers.ToArray())
            {
                if (!w || Blast.EdgeDist(w.transform.position) > reach) continue;
                I.walkers.Remove(w);
                if (I.puddles.Count < SlagTune.MaxPuddles) I.puddles.Add(SlagPuddle.Make(w.transform.position, SlagTune.Wake));
                w.Shatter();
                n++;
            }
            Shattered += n;
            if (n > 0) Telemetry.Log("slag_shatter", "n", n, "reach", reach, "blast", blast);
            return n;
        }

        // ---- the hands' answer
        public void Scooped1(SlagPuddle p)
        {
            puddles.Remove(p); p.Gone();
            Scooped++; PayBank();
            Telemetry.Log("slag_scoop", "left", puddles.Count, "age", p.Age);
        }
        public void Broke1(Slagborn w)
        {
            walkers.Remove(w); w.Shatter();
            Broken++; PayBank();
            Telemetry.Log("slag_break", "walkers", walkers.Count);
        }
        void PayBank()
        {
            scoopBank++; Sfx.Pick();
            if (scoopBank >= SlagTune.SlagPerEmber) { scoopBank = 0; GameState.Embers++; EmbersPaid++; EngineCore.I?.Flash?.Invoke("+1 EMBER from the slag", new Color(1f, 0.55f, 0.2f)); }
        }
        public int BankLeft => SlagTune.SlagPerEmber - scoopBank;

        public void Wake(SlagPuddle p)
        {
            puddles.Remove(p);
            walkers.Add(Slagborn.Make(p.transform.position));
            p.Gone();
            Woke++;
            Telemetry.Log("slag_wake", "walkers", walkers.Count);
            EngineCore.I?.Flash?.Invoke("A SLAGBORN WAKES   it crawls to the engine", new Color(1f, 0.4f, 0.2f));
        }

        public void Climbed1(Slagborn w)
        {
            walkers.Remove(w); w.Gone();
            Climbed++;
            float c = Mathf.Min(SlagTune.Crack, Mathf.Max(0f, GameState.Integrity - 1f)); // it gnaws, but never puts the engine dark by itself
            GameState.Integrity -= c;
            IsoCamera.Kick(0.3f); Sfx.Shift(3, 0);
            Telemetry.Log("slag_climb", "crack", c, "integrity", GameState.Integrity);
            EngineCore.I?.Flash?.Invoke($"A SLAGBORN CLIMBED INTO THE ENGINE   -{c:0}% integrity", new Color(1f, 0.3f, 0.2f));
        }

        public SlagPuddle NearestPuddle(Vector3 p, float r)
        {
            SlagPuddle best = null; float bd = r * r;
            foreach (var q in puddles) { var v = q.transform.position - p; v.y = 0; if (v.sqrMagnitude < bd) { bd = v.sqrMagnitude; best = q; } }
            return best;
        }
        public Slagborn NearestWalker(Vector3 p, float r)
        {
            Slagborn best = null; float bd = r * r;
            foreach (var q in walkers) { var v = q.transform.position - p; v.y = 0; if (v.sqrMagnitude < bd) { bd = v.sqrMagnitude; best = q; } }
            return best;
        }
        public float SoonestWake() { float m = float.MaxValue; foreach (var q in puddles) m = Mathf.Min(m, q.Left); return m; }
        public static string Stats() => $"spilled {Spilled}, scooped {Scooped}, woke {Woke}, broken by hand {Broken}, shattered by ships {Shattered}, sat on buildings {Sits}, climbed in {Climbed}, embers from slag {EmbersPaid}" + (I ? $", left {I.puddles.Count} puddles / {I.walkers.Count} slagborn" : "");
        public int Jamming() { int n = 0; foreach (var w in walkers) if (w.On != null) n++; return n; }
    }

    // A glowing puddle. It dims as it cools; in the last seconds it pulses and a dark ring closes in on it.
    public class SlagPuddle : MonoBehaviour
    {
        public float life, t;
        public float Left => life - t;
        public float Age => t;
        Material mat; Transform ring; Renderer ringR;

        public static SlagPuddle Make(Vector3 p, float life)
        {
            var go = new GameObject("SlagPuddle");
            go.transform.position = new Vector3(p.x, 0.03f, p.z);
            var s = go.AddComponent<SlagPuddle>();
            s.life = life;
            var disc = Prim.Shape(PrimitiveType.Cylinder, "Disc", go.transform, new Vector3(1.1f, 0.03f, 1.1f), Vector3.zero, Color.white);
            s.mat = Prim.Emissive(new Color(0.25f, 0.12f, 0.06f));
            disc.GetComponent<Renderer>().sharedMaterial = s.mat;
            var lump = Prim.Shape(PrimitiveType.Sphere, "Lump", go.transform, new Vector3(0.55f, 0.18f, 0.45f), new Vector3(0.15f, 0.04f, -0.1f), Color.white);
            lump.GetComponent<Renderer>().sharedMaterial = s.mat;
            s.ring = Prim.Shape(PrimitiveType.Cylinder, "WakeRing", go.transform, new Vector3(2.4f, 0.01f, 2.4f), new Vector3(0, -0.02f, 0), new Color(0.35f, 0.05f, 0.03f)).transform;
            s.ringR = s.ring.GetComponent<Renderer>(); s.ringR.enabled = false;
            return s;
        }

        void Update()
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / life);
            // hot orange -> dull red -> almost black
            var c = Color.Lerp(new Color(1f, 0.55f, 0.15f), new Color(0.35f, 0.06f, 0.02f), Mathf.Pow(k, 0.7f));
            float glow = Mathf.Lerp(3.2f, 0.4f, k);
            if (Left < SlagTune.WarnAt)
            {
                float w = 1f - Left / SlagTune.WarnAt;
                glow *= 1f + 1.6f * Mathf.Max(0, Mathf.Sin(Time.time * (4f + 10f * w)));
                ringR.enabled = true;
                float rs = Mathf.Lerp(2.6f, 1.15f, w);
                ring.localScale = new Vector3(rs, 0.01f, rs);
            }
            mat.SetColor("_EmissionColor", c * glow);
            if (t >= life && SlagField.I) SlagField.I.Wake(this);
        }

        public void Gone() => Destroy(gameObject);
    }

    // A slow lump of half-melted metal walking back to the engine. It sits on any building in its way and jams it.
    public class Slagborn : MonoBehaviour
    {
        public Building On;    // what it sits on now
        float sitT; readonly HashSet<Building> sat = new HashSet<Building>();
        Transform body; Material glow; float phase;

        public static Slagborn Make(Vector3 p)
        {
            var go = new GameObject("Slagborn");
            go.transform.position = new Vector3(p.x, 0, p.z);
            var s = go.AddComponent<Slagborn>();
            s.body = new GameObject("Body").transform; s.body.SetParent(go.transform, false); s.body.localScale = Vector3.one * 1.4f;
            var dark = new Color(0.13f, 0.11f, 0.1f);
            Prim.Shape(PrimitiveType.Sphere, "Lump", s.body, new Vector3(1.1f, 0.8f, 1f), new Vector3(0, 0.4f, 0), dark);
            Prim.Shape(PrimitiveType.Sphere, "Head", s.body, new Vector3(0.6f, 0.55f, 0.6f), new Vector3(0.1f, 0.95f, 0.15f), dark);
            s.glow = Prim.Emissive(new Color(0.4f, 0.1f, 0.03f));
            s.glow.SetColor("_EmissionColor", new Color(1f, 0.35f, 0.08f) * 2.5f);
            for (int i = 0; i < 5; i++)
            {
                var a = i * 1.26f;
                var crack = Prim.Shape(PrimitiveType.Cube, "Crack", s.body, new Vector3(0.12f, 0.35f, 0.06f), new Vector3(Mathf.Cos(a) * 0.5f, 0.35f + 0.1f * (i % 2), Mathf.Sin(a) * 0.45f), Color.white);
                crack.transform.localRotation = Quaternion.Euler(0, -a * Mathf.Rad2Deg, 20f * (i % 3 - 1));
                crack.GetComponent<Renderer>().sharedMaterial = s.glow;
            }
            s.phase = Random.value * 6f;
            Sfx.Shift(0, 0);
            return s;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            var p = transform.position;
            // sitting: jams what it sits on
            if (On != null)
            {
                if (!On || On.wrecked) { On = null; }
                else
                {
                    On.slagJam = 0.25f;
                    sitT -= dt;
                    float pulse = 1.5f + 1.5f * Mathf.Max(0, Mathf.Sin(Time.time * 5f + phase));
                    glow.SetColor("_EmissionColor", new Color(1f, 0.3f, 0.05f) * (2f + pulse));
                    body.localPosition = new Vector3(0, 0.05f * Mathf.Sin(Time.time * 3f + phase), 0);
                    if (sitT <= 0) { On = null; glow.SetColor("_EmissionColor", new Color(1f, 0.35f, 0.08f) * 2.5f); }
                    return;
                }
            }
            // crawling straight at the engine wall
            var target = new Vector3(Mathf.Clamp(p.x, -EngineCore.Half + 1f, EngineCore.Half - 1f), 0, Mathf.Clamp(p.z, -EngineCore.Half, EngineCore.Half));
            if (Mathf.Abs(p.x) < EngineCore.Half && Mathf.Abs(p.z) < EngineCore.Half) target = p; // already inside the outline
            var d = target - p; d.y = 0;
            if (Blast.EdgeDist(p) < 0.4f) { SlagField.I?.Climbed1(this); return; }
            var dir = d.sqrMagnitude > 0.0001f ? d.normalized : -p.normalized;
            transform.position = p + dir * SlagTune.Speed * dt;
            body.localRotation = Quaternion.LookRotation(dir) * Quaternion.Euler(8f * Mathf.Sin(Time.time * 4f + phase), 0, 6f * Mathf.Sin(Time.time * 2f + phase));
            body.localPosition = new Vector3(0, 0.08f * Mathf.Abs(Mathf.Sin(Time.time * 4f + phase)), 0);
            var b = Grid.At(Grid.ToTile(transform.position));
            if (b != null && !(b is EngineCore) && !b.wrecked && !sat.Contains(b))
            {
                sat.Add(b); On = b; sitT = SlagTune.Sit; SlagField.Sits++;
                Telemetry.Log("slag_sit", "on", b.kind.ToString());
            }
        }

        public void Shatter()
        {
            for (int i = 0; i < 8; i++)
            {
                var g = Prim.Shape(PrimitiveType.Cube, "SlagBit", null, Vector3.one * Random.Range(0.2f, 0.4f), transform.position + Vector3.up * 0.6f, new Color(0.15f, 0.12f, 0.1f), true);
                g.layer = Layers.Debris;
                var rb = g.AddComponent<Rigidbody>(); rb.linearVelocity = Random.insideUnitSphere * 4f + Vector3.up * 4f;
                Destroy(g, 2.5f);
            }
            IsoCamera.Kick(0.08f);
            Destroy(gameObject);
        }
        public void Gone() => Destroy(gameObject);
    }

    // The ship's shockwave: a bright ring that runs out over the ground to its reach.
    public class ShockRing : MonoBehaviour
    {
        float t, reach; Transform disc; Material m;
        public static void Make(float reach, Color c)
        {
            var go = new GameObject("ShockRing"); go.transform.position = new Vector3(0, 0.05f, 0);
            var s = go.AddComponent<ShockRing>(); s.reach = reach;
            s.m = Prim.Emissive(c * 0.3f); s.m.SetColor("_EmissionColor", c * 3f);
            // four bars forming a square ring, because the engine and its reach are square
            for (int i = 0; i < 4; i++)
            {
                var bar = Prim.Shape(PrimitiveType.Cube, "Edge", go.transform, Vector3.one, Vector3.zero, Color.white);
                bar.GetComponent<Renderer>().sharedMaterial = s.m;
            }
            s.disc = go.transform;
        }
        void Update()
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / 0.6f);
            float r = Mathf.Lerp(EngineCore.Half, reach, 1f - (1f - k) * (1f - k));
            for (int i = 0; i < 4; i++)
            {
                var e = disc.GetChild(i);
                bool ns = i % 2 == 0; float sgn = i < 2 ? 1f : -1f;
                e.localScale = ns ? new Vector3(2f * r, 0.12f, 0.35f) : new Vector3(0.35f, 0.12f, 2f * r);
                e.localPosition = ns ? new Vector3(0, 0, sgn * r) : new Vector3(sgn * r, 0, 0);
            }
            m.SetColor("_EmissionColor", m.color * 10f * (1f - Mathf.Clamp01((t - 0.4f) / 0.5f)));
            if (t > 0.9f) Destroy(gameObject);
        }
    }
}
