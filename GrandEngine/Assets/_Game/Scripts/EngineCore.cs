using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    public enum EngineState { Idle, Burning, Spooling, Report }

    // The Grand Engine. Ore in -> ignite -> overdrive (x2 per push) -> ship or meltdown.
    // The ceiling is hidden: the only tells are sound, light and shake, and they are honest
    // (they track heat against the real ceiling of this run).
    public class EngineCore : MonoBehaviour
    {
        public static EngineCore I;

        public EngineState State { get; private set; } = EngineState.Idle;
        public readonly List<OreType> contents = new List<OreType>();
        public float Fuel { get; private set; }
        public float Heat { get; private set; } = Tune.HeatIdle;
        public int Pushes { get; private set; }
        public int VentsLeft { get; private set; }
        public int Count => contents.Count;
        public float Fill => Count / (float)GameState.Capacity;
        public float FillBonus => Mathf.Lerp(Tune.FillBonusMin, Tune.FillBonusMax, Mathf.Clamp01(Fill));
        public float Multiplier => Mathf.Pow(Tune.Mult, Pushes);
        public float Projected => Fuel * FillBonus * Multiplier;
        public bool Running => State == EngineState.Burning || State == EngineState.Spooling;

        // Tell strength 0..1+: heat against the real ceiling. Idle stays low.
        public float Tell => Running ? Heat / ceiling : Heat / GameState.CeilingMean; // idle: honest about preheat

        [System.NonSerialized] public RunReport Last;
        public System.Action<string, Color> Flash;

        float ceiling, spoolFrom, spoolTo, spoolT;
        RunReport report;
        Material coreMat;
        Light coreLight;
        Transform core;
        public Vector3 Centre => transform.position;
        public const float Half = 3.5f;

        public static EngineCore Make(Vector3 pos)
        {
            var root = new GameObject("GrandEngine");
            root.transform.position = pos;
            var e = root.AddComponent<EngineCore>();
            I = e;
            var steel = new Color(0.36f, 0.38f, 0.42f);
            Prim.Box("Plinth", root.transform, new Vector3(7f, 1f, 7f), Vector3.zero, new Color(0.26f, 0.27f, 0.3f));
            for (int i = 0; i < 4; i++)
            {
                var c = new Vector3(i < 2 ? -2.6f : 2.6f, 1f, i % 2 == 0 ? -2.6f : 2.6f);
                Prim.Box("Pillar", root.transform, new Vector3(1.1f, 6.5f, 1.1f), c, steel);
            }
            Prim.Box("Crown", root.transform, new Vector3(6.6f, 0.6f, 6.6f), new Vector3(0, 7.4f, 0), steel);
            var coreGo = Prim.Box("Core", root.transform, new Vector3(3.2f, 5.6f, 3.2f), new Vector3(0, 1.2f, 0), new Color(0.2f, 0.12f, 0.08f));
            e.core = coreGo.transform;
            e.coreMat = Prim.Emissive(new Color(0.25f, 0.13f, 0.08f));
            coreGo.GetComponent<Renderer>().sharedMaterial = e.coreMat;
            // Four intake hoppers, one per side
            for (int i = 0; i < 4; i++)
            {
                var dir = Quaternion.Euler(0, 90 * i, 0) * Vector3.forward;
                var hop = Prim.Box("Intake", root.transform, new Vector3(2.2f, 0.5f, 0.8f), dir * 3.9f, new Color(0.25f, 0.55f, 0.6f));
                hop.transform.localRotation = Quaternion.LookRotation(dir);
            }
            var lg = new GameObject("CoreLight");
            lg.transform.SetParent(root.transform, false);
            lg.transform.localPosition = new Vector3(0, 4f, 0);
            e.coreLight = lg.AddComponent<Light>();
            e.coreLight.type = LightType.Point;
            e.coreLight.range = 22f;
            e.coreLight.color = new Color(1f, 0.42f, 0.1f);
            e.coreLight.intensity = 0f;
            root.AddComponent<EngineHum>().engine = e;
            return e;
        }

        public Vector3 IntakePoint(Vector3 from)
        {
            var d = from - Centre; d.y = 0;
            var dir = Mathf.Abs(d.x) > Mathf.Abs(d.z) ? new Vector3(Mathf.Sign(d.x), 0, 0) : new Vector3(0, 0, Mathf.Sign(d.z));
            return Centre + dir * 4.1f;
        }

        public bool InReach(Vector3 p)
        {
            var d = p - Centre;
            return Mathf.Abs(d.x) < Half + 1.6f && Mathf.Abs(d.z) < Half + 1.6f;
        }

        // Returns false if the ore did not go in. Hand feeding refuses when full; belts never stop, so they spill.
        public bool Accept(OreType t, Vector3 from, bool fromBelt)
        {
            if (State == EngineState.Report || Count >= GameState.Capacity)
            {
                if (!fromBelt) return false;
                Spill(t, from);
                return false;
            }
            contents.Add(t);
            Fuel += Ore.Value(t);
            if (Running) { Heat += Tune.HeatPerOreBurning; report?.Note(Heat); CheckMelt(); }
            return true;
        }

        void Spill(OreType t, Vector3 from)
        {
            var outDir = from - Centre; outDir.y = 0; outDir.Normalize();
            var side = Vector3.Cross(Vector3.up, outDir);
            var v = outDir * Random.Range(3f, 6f) + side * Random.Range(-3f, 3f) + Vector3.up * Random.Range(4f, 7f);
            OreItem.Spawn(t, from + Vector3.up * 0.8f, v);
            float jolt = Running ? Tune.SpillHeatBurning : Tune.SpillHeatIdle;
            Heat += jolt;
            IsoCamera.Kick(0.25f);
            if (Running) { report?.Note(Heat); report.spills++; CheckMelt(); }
        }

        public bool CanIgnite => State == EngineState.Idle && Count > 0;

        public void Ignite()
        {
            if (!CanIgnite) return;
            ceiling = Mathf.Max(55f, Prim.Gaussian(GameState.CeilingMean, Tune.CeilingSd));
            Pushes = 0;
            VentsLeft = Tune.VentsPerRun;
            report = new RunReport { ceiling = ceiling, startHeat = Heat };
            report.Note(Heat);
            State = EngineState.Burning;
            IsoCamera.Kick(0.4f);
        }

        public void Overdrive()
        {
            if (State != EngineState.Burning) return;
            float g = Mathf.Pow(Tune.IncGrowth, Pushes);
            spoolFrom = Heat;
            spoolTo = Heat + Random.Range(Tune.IncLo * g, Tune.IncHi * g);
            spoolT = 0;
            State = EngineState.Spooling;
            IsoCamera.Kick(0.3f);
        }

        public void Vent()
        {
            if (State != EngineState.Burning || VentsLeft <= 0) return;
            VentsLeft--;
            int remove = Mathf.RoundToInt(Count * Tune.VentFuelCut);
            for (int i = 0; i < remove && contents.Count > 0; i++) contents.RemoveAt(contents.Count - 1);
            Fuel *= 1f - Tune.VentFuelCut;
            Heat = Mathf.Max(Tune.HeatIdle, Heat - Tune.VentHeat);
            report.vents++;
            report.Note(Heat);
            Flash?.Invoke("VENT", new Color(0.25f, 0.82f, 0.85f));
        }

        // Odds the next push melts, using the true ceiling (shown only in the black box afterwards).
        float NextMeltOdds()
        {
            float g = Mathf.Pow(Tune.IncGrowth, Pushes);
            float lo = Heat + Tune.IncLo * g, hi = Heat + Tune.IncHi * g;
            if (hi <= ceiling) return 0;
            if (lo > ceiling) return 1;
            return (hi - ceiling) / (hi - lo);
        }

        public void Ship()
        {
            if (State != EngineState.Burning) return;
            float odds = NextMeltOdds();
            bool redline = odds >= Tune.RedlineOdds;
            float pay = Projected * (redline ? Tune.RedlineMult : 1f);
            long p = Mathf.RoundToInt(pay);
            GameState.Earn(p);
            GameState.Runs++;
            if (redline) GameState.Redlines++;
            report.Finish(false, redline, odds, Fuel, FillBonus, Pushes, p, 0);
            EndRun();
            Flash?.Invoke(redline ? $"REDLINE  +{p}" : $"SHIPPED  +{p}", redline ? new Color(1f, 0.85f, 0.3f) : new Color(1f, 0.55f, 0.2f));
            ShipPod();
        }

        void CheckMelt()
        {
            if (!Running || Heat <= ceiling) return;
            long salvage = Mathf.RoundToInt(Fuel);
            long repair = Mathf.RoundToInt(Fuel * Tune.RepairShare);
            GameState.Earn(salvage - repair);
            GameState.Runs++;
            GameState.Meltdowns++;
            report.Finish(true, false, 1f, Fuel, FillBonus, Pushes, salvage, repair);
            EndRun();
            IsoCamera.Kick(1.6f);
            Flash?.Invoke($"MELTDOWN   salvage {salvage}  repair -{repair}", new Color(1f, 0.3f, 0.2f));
            for (int i = 0; i < 14; i++)
            {
                var slag = Prim.Shape(PrimitiveType.Cube, "Slag", null, Vector3.one * Random.Range(0.3f, 0.55f), Centre + Vector3.up * 5f, new Color(0.15f, 0.13f, 0.12f), true);
                var rb = slag.AddComponent<Rigidbody>();
                rb.linearVelocity = Random.insideUnitSphere * 9f + Vector3.up * 8f;
                slag.layer = Layers.Ore;
                Destroy(slag, 6f);
            }
        }

        void EndRun()
        {
            Last = report;
            report = null;
            contents.Clear();
            Fuel = 0;
            Heat = Tune.HeatIdle; // a new run starts cold; only spills while idle preheat it
            Pushes = 0;
            State = EngineState.Report;
        }

        public void CloseReport()
        {
            if (State == EngineState.Report) State = EngineState.Idle;
        }

        void ShipPod()
        {
            var pod = Prim.Shape(PrimitiveType.Cube, "CargoPod", null, new Vector3(1f, 1.5f, 1f), Centre + Vector3.up * 8f, new Color(0.91f, 0.87f, 0.78f));
            pod.AddComponent<Rise>();
        }

        void Update()
        {
            if (State == EngineState.Spooling)
            {
                spoolT += Time.deltaTime / Tune.SpoolTime;
                Heat = Mathf.Lerp(spoolFrom, spoolTo, Mathf.SmoothStep(0, 1, spoolT));
                if (spoolT >= 1f)
                {
                    Heat = spoolTo;
                    Pushes++;
                    State = EngineState.Burning;
                    report.pushes.Add(new RunReport.Push { before = spoolFrom, after = spoolTo });
                    report.Note(Heat);
                    CheckMelt();
                }
                else if (Heat > ceiling) { CheckMelt(); }
            }
            else if (State == EngineState.Idle || State == EngineState.Report)
            {
                Heat = Mathf.MoveTowards(Heat, Tune.HeatIdle, 0.5f * Time.deltaTime); // idle spill preheat fades slowly
            }

            // Tells: light, glow and shake all follow the same honest ratio.
            float r = Mathf.Clamp(Tell, 0f, 1.2f);
            float flicker = Running ? 1f + 0.08f * r * Mathf.Sin(Time.time * (6f + 30f * r)) : 1f;
            // Deep red -> orange -> white only right at the limit, so the top of the range has room to read.
            var hot = r < 0.6f
                ? Color.Lerp(new Color(0.7f, 0.1f, 0.02f), new Color(1f, 0.38f, 0.06f), r / 0.6f)
                : Color.Lerp(new Color(1f, 0.38f, 0.06f), new Color(1f, 0.9f, 0.7f), Mathf.Pow((r - 0.6f) / 0.45f, 1.5f));
            float glow = (Running ? 0.25f + 3.2f * Mathf.Pow(r, 3f) : 0.04f + 0.8f * Mathf.Pow(r, 2f)) * flicker * (1f + 0.15f * GameState.Tolerance);
            coreMat.SetColor("_EmissionColor", hot * glow);
            coreLight.intensity = (Running ? 1.5f + 25f * Mathf.Pow(r, 3f) : 0.3f) * flicker;
            coreLight.color = hot;
            if (Running) IsoCamera.Rumble(Mathf.Pow(Mathf.Max(0, r - 0.45f), 2f) * 1.1f);
            core.localScale = new Vector3(3.2f, 5.6f, 3.2f) * (1f + (Running ? 0.03f * r * Mathf.Sin(Time.time * (10f + 40f * r)) : 0f));
        }
    }

    public class Rise : MonoBehaviour
    {
        float v = 2f;
        void Update() { v += 30f * Time.deltaTime; transform.position += Vector3.up * v * Time.deltaTime; transform.Rotate(0, 200 * Time.deltaTime, 0); if (transform.position.y > 80) Destroy(gameObject); }
    }

    // The black-box replay: what really happened, shown after the run.
    public class RunReport
    {
        public struct Push { public float before, after; }
        public float ceiling, startHeat, endOdds, fuel, fillBonus;
        public readonly List<Push> pushes = new List<Push>();
        public readonly List<float> heatTrace = new List<float>();
        public bool melted, redline;
        public int vents, spills, finalPushes;
        public long payout, repair;

        public void Note(float h) { if (heatTrace.Count < 400) heatTrace.Add(h); }

        public void Finish(bool melt, bool red, float odds, float fuel, float fill, int pushes, long pay, long rep)
        {
            melted = melt; redline = red; endOdds = odds; this.fuel = fuel; fillBonus = fill; finalPushes = pushes; payout = pay; repair = rep;
        }
    }
}
