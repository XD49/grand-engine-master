using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // The Power Stroke (Build A item 4): the engine's airstrike, called, not automatic.
    // Locked until the first nest is spotted ("the engine learns to strike"). From then on ships fill a stroke
    // charge (stroke_ships ships of your usual size = 1 stroke, at most stroke_hold stored, stroke_floor_s between calls).
    // In Fight mode: hold Q (gas) to rev and aim, press E to shift and call it; let go of Q to cancel; full revs = over-rev.
    // It lands where you aimed after a short delay, and the damage follows the shift: short, clean, perfect or over-rev.
    // Spec: reports/Systems - Call-downs and crater fuel.md. Knobs: stroke_* in knobs.csv.
    public class StrikeCall : MonoBehaviour
    {
        public const int MinSteps = 1;
        public static int Cap => Mathf.Max(1, Knobs.GetI("stroke_hold", 2));
        public static bool Unlocked;
        public static float Charge, LastCall = -999f;
        public static float FloorLeft => Mathf.Max(0f, LastCall + Knobs.Get("stroke_floor_s", 15f) - Fight.T);
        public const float Range = 40f, Delay = 2f, OverDelay = 3.5f, OverMissLo = 4f, OverMissHi = 7f, PowerPer = 0.08f, PowerCap = 1.8f;
        public static readonly float[] Damage = { 4f, 8f, 14f, 8f };     // short, clean, perfect, over
        public static readonly float[] Radius = { 3.5f, 5f, 6.5f, 5f };
        public static readonly string[] Name = { "SHORT", "CLEAN", "PERFECT", "OVER-REV" };

        public static readonly List<float> Stored = new List<float>(); // each stored strike's power (from its ship)
        public static bool Revving;
        public static float Rev, WinCenter;
        public static Vector3 Aim;
        public static int Called, Kills;
        public static readonly int[] Results = new int[4];
        static Transform marker;
        static Material markerM;

        public static float WinLo => WinCenter - Tune.WinHalf;
        public static float WinHi => WinCenter + Tune.WinHalf;
        public static float PerfectHalf => Tune.WinHalf * EngineTree.PerfectFrac;

        public static void Reset()
        {
            Stored.Clear(); Revving = false; Rev = 0; Called = Kills = 0; Unlocked = false; Charge = 0; LastCall = -999f;
            for (int i = 0; i < 4; i++) Results[i] = 0;
        }

        // The first nest is spotted: the engine learns to strike (a free tech) and gives you the first stroke.
        public static void Unlock()
        {
            if (Unlocked) return;
            Unlocked = true; Charge = 0f;
            if (Stored.Count == 0) Stored.Add(1.2f);
            EngineCore.I?.Flash?.Invoke("THE ENGINE LEARNS THE POWER STROKE: in Fight mode hold Q to rev, E to shift. Ships charge it.", new Color(1f, 0.85f, 0.3f));
            Fight.Note("POWER STROKE unlocked (first nest spotted)");
            Telemetry.Log("stroke_unlock");
        }

        // From Fight.OnShip. ratio = this ship's bars against your recent average (Director.OnShip).
        // A ship with at least one shift fills the charge; a full charge stores a stroke as strong as that ship.
        public static void OnShip(float steps, int tier, float ratio)
        {
            if (!Unlocked || steps < MinSteps || ratio <= 0f) return;
            if (Stored.Count >= Cap) { Charge = 0f; return; }
            Charge += Mathf.Min(Knobs.Get("stroke_ship_cap", 2f), ratio) / Mathf.Max(1f, Knobs.Get("stroke_ships", 10f));
            if (Charge < 1f) return;
            Charge -= 1f;
            float p = Mathf.Min(PowerCap, 1f + PowerPer * (steps + tier));
            Stored.Add(p);
            EngineCore.I?.Flash?.Invoke($"POWER STROKE CHARGED   {Stored.Count}/{Cap} stored", new Color(1f, 0.85f, 0.3f));
            Telemetry.Log("strike_stored", "power", p, "stored", Stored.Count);
        }

        // #36: a hunter kill gives back a little charge (the heat it stole)
        public static void AddCharge(float c)
        {
            if (!Unlocked || c <= 0f || Stored.Count >= Cap) return;
            Charge += c;
            if (Charge < 1f) return;
            Charge -= 1f; Stored.Add(1f);
            EngineCore.I?.Flash?.Invoke($"POWER STROKE CHARGED   {Stored.Count}/{Cap} stored", new Color(1f, 0.85f, 0.3f));
            Telemetry.Log("strike_stored", "power", 1f, "stored", Stored.Count, "from", "kills");
        }

        static float TakeBest()
        {
            int b = 0; for (int i = 1; i < Stored.Count; i++) if (Stored[i] > Stored[b]) b = i;
            float p = Stored[b]; Stored.RemoveAt(b); return p;
        }

        void Update()
        {
            var en = Engineer.I; var sh = Shift.I;
            bool modal = (sh && sh.Modal) || Hud.Typing || Hud.WindowOpen;
            bool can = Unlocked && Fight.On && Fight.Blend > 0.7f && en && !en.Dead && !modal;
            if (!can) { if (Revving) Cancel(); return; }
            AimPoint(en);
            if (In.Down(K.Gas) && !Revving)
            {
                if (Stored.Count == 0) EngineCore.I?.Flash?.Invoke($"NO POWER STROKE STORED   ships charge it ({Charge * 100f:0}%)", new Color(0.7f, 0.7f, 0.7f));
                else if (FloorLeft > 0f) EngineCore.I?.Flash?.Invoke($"THE ENGINE IS STILL RECOVERING   {FloorLeft:0}s", new Color(0.7f, 0.7f, 0.7f));
                else { Revving = true; Rev = 0; WinCenter = Random.Range(Tune.WinCenterLo, Tune.WinCenterHi); }
            }
            if (Revving)
            {
                Rev += Time.deltaTime / Tune.RevTime * (0.55f + 0.9f * Rev); // the same curve as the engine's rev
                if (Rev >= 1f) { Rev = 1f; Release(); }               // full revs: an over-rev
                else if (In.Down(K.ShiftUp)) Release();                // E shifts: the grade sets how well it lands
                else if (!In.Held(K.Gas)) Cancel();                    // let go of Q: the revs fall back, nothing called
            }
            ShowMarker();
        }

        void AimPoint(Engineer en)
        {
            var cam = Camera.main;
            var from = en.transform.position;
            Vector3 p;
            if (cam)
            {
                var ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
                var ground = new Plane(Vector3.up, Vector3.zero);
                p = ground.Raycast(ray, out float t) && t > 0 ? ray.origin + ray.direction * t : from + Vector3.ProjectOnPlane(ray.direction, Vector3.up).normalized * Range;
            }
            else p = from + Vector3.forward * 10f;
            var d = p - from; d.y = 0;
            if (d.magnitude > Range) p = from + d.normalized * Range;
            p.y = 0;
            Aim = p;
        }

        void Release()
        {
            Revving = false;
            int r = Tune.Grade(Rev, WinCenter, Tune.WinHalf, PerfectHalf);
            Call(Aim, r);
        }

        static void Cancel() { Revving = false; Rev = 0; }

        // Calls one stored stroke at a point with a shift result. The bot calls this directly. M0-3: it sends Cmds.Strike; the host lands it.
        public static bool Call(Vector3 at, int r) { if (!Unlocked || Stored.Count == 0 || FloorLeft > 0f) return false; Cmds.Strike(at, r); return true; }
        public static bool Land(Vector3 at, int r)
        {
            if (!Unlocked || Stored.Count == 0 || FloorLeft > 0f) return false;
            LastCall = Fight.T;
            float p = TakeBest();
            float delay = Delay;
            if (r == 3) { var off = Random.insideUnitCircle.normalized * Random.Range(OverMissLo, OverMissHi); at += new Vector3(off.x, 0, off.y); delay = OverDelay; }
            Called++; Results[r]++;
            float dmg = Damage[r] * p, rad = Radius[r]; // M0-3: the shift tone is the view's (Cmds.FightView)
            EngineCore.I?.Flash?.Invoke($"POWER STROKE: {Name[r]}   {dmg:0} damage, {rad:0.#} m" + (r == 3 ? "   late and off target" : "") + $"   ({Stored.Count} left)", r == 2 ? new Color(1f, 0.85f, 0.3f) : r == 0 ? new Color(0.7f, 0.7f, 0.7f) : new Color(1f, 0.6f, 0.3f));
            Telemetry.Log("strike_call", "result", Name[r], "power", p, "damage", dmg, "radius", rad, "left", Stored.Count);
            StrikeBolt.Make(at, delay, dmg, rad);
            return true;
        }

        void ShowMarker()
        {
            bool show = Revving;
            if (!marker)
            {
                if (!show) return;
                markerM = Prim.Emissive(new Color(1f, 0.6f, 0.25f)); markerM.SetColor("_EmissionColor", new Color(1f, 0.55f, 0.2f) * 2.5f);
                var g = Prim.Shape(PrimitiveType.Cylinder, "StrikeMarker", null, new Vector3(1f, 0.02f, 1f), Vector3.zero, Color.white);
                g.GetComponent<Renderer>().sharedMaterial = markerM;
                g.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                marker = g.transform;
            }
            marker.gameObject.SetActive(show);
            if (!show) return;
            float d = Radius[1] * 2f * (0.9f + 0.1f * Mathf.Sin(Time.time * 12f));
            marker.position = Aim + Vector3.up * 0.06f;
            marker.localScale = new Vector3(d, 0.02f, d);
        }

        void OnDestroy() { if (marker) Object.Destroy(marker.gameObject); }
    }

    // The called strike: a beam marks the spot, then a blast from above hurts every Gleaner in the radius.
    public class StrikeBolt : MonoBehaviour
    {
        float t, delay, dmg, rad; bool hit;
        Transform beam, blast; Material m;

        public static void Make(Vector3 at, float delay, float dmg, float rad)
        {
            var go = new GameObject("CalledStrike");
            go.transform.position = at;
            var b = go.AddComponent<StrikeBolt>();
            b.delay = delay; b.dmg = dmg; b.rad = rad;
            b.m = Prim.Emissive(new Color(1f, 0.8f, 0.45f)); b.m.SetColor("_EmissionColor", new Color(1f, 0.75f, 0.35f) * 4f);
            var beam = Prim.Shape(PrimitiveType.Cylinder, "Beam", go.transform, new Vector3(0.25f, 20f, 0.25f), Vector3.up * 20f, Color.white);
            beam.GetComponent<Renderer>().sharedMaterial = b.m;
            beam.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            b.beam = beam.transform;
        }

        void Update()
        {
            t += Time.deltaTime;
            if (!hit)
            {
                float k = Mathf.Clamp01(t / delay);
                beam.localScale = new Vector3(0.15f + 0.5f * k, 20f, 0.15f + 0.5f * k);
                if (t >= delay) Impact();
                return;
            }
            float f = Mathf.Clamp01((t - delay) / 0.45f);
            if (blast) blast.localScale = Vector3.one * rad * 2f * (0.6f + 0.4f * f);
            m.SetColor("_EmissionColor", new Color(1f, 0.75f, 0.35f) * 6f * (1f - f));
            if (f >= 1f) { Destroy(m); Destroy(gameObject); }
        }

        void Impact()
        {
            hit = true;
            if (beam) Destroy(beam.gameObject);
            var s = Prim.Shape(PrimitiveType.Sphere, "Blast", transform, Vector3.one * rad, Vector3.zero, Color.white);
            s.GetComponent<Renderer>().sharedMaterial = m;
            s.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            blast = s.transform;
            Sfx.Boom(); IsoCamera.Kick(0.25f + rad * 0.04f);
            int kills = 0;
            var c = transform.position;
            for (int i = Gleaner.All.Count - 1; i >= 0; i--)
            {
                var g = Gleaner.All[i];
                if (!g) continue;
                var d = g.transform.position - c; d.y = 0;
                if (d.magnitude > rad) continue;
                if (g.hp <= dmg) { g.Kill(true); kills++; }
                else g.Hit(dmg, d.sqrMagnitude > 0.01f ? d.normalized : Vector3.forward);
            }
            StrikeCall.Kills += kills;
            var nest = Nest.I;
            if (nest) { var d = nest.transform.position - c; d.y = 0; if (d.magnitude <= rad + 2f) { nest.Hit(dmg, false); Telemetry.Log("nest_stroke", "damage", dmg, "hp", nest.hp); } }
            Telemetry.Log("strike_hit", "kills", kills, "damage", dmg, "radius", rad);
        }
    }
}
