using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // PLAY3-3 (Coder 3, director decision 12-10 00:00): ONE placing rule everywhere, ring1_place_cold (ships 1; 0 = today's rule).
    //   - Placing: every building can go down anywhere (no build circle, no mast-circle rule, no home-only turret).
    //   - Running: a MACHINE runs only while it stands in heat (Heat.HotAt: a lit stove, field burner or campfire covers it), "the
    //     same as electricity in Factorio". Cold = stopped, not broken: its speed is 0 (Power.At), so no ore, coal or time moves in
    //     it; it picks up where it was the moment heat covers it again.
    //   - Machines: smelter, forge, burner drill (and the heat drill), arm, burner arm, fitter, lab. Passive (work cold): chest, wall,
    //     belt, splitter, rack, the hopper, the bench, the stoves themselves (they ARE the heat), the field mast. The turret keeps
    //     its own rule (ring1_turret_needs_warm).
    //   - A machine stopped by the cold shows it on itself (ColdLook): dark, frosted, its lights, smoke and flames out. No text.
    public static class ColdRule
    {
        public static bool On => Ring1.On && Knobs.Get("ring1_place_cold", 1f) > 0.5f;
        // PLAY3-4: under the one rule "home" follows the player's base: the lit stove with the most burn time (now + stored fuel),
        // falling back to the start spot (Ring1.HomeHeatPos) when nothing burns
        public static Vector3 HomePos
        {
            get
            {
                if (!On) return Ring1.HomeHeatPos;
                Stove best = null; float bf = -1f;
                foreach (var s in Stove.Stoves) { if (s == null || !s.Lit) continue; float f = s.burnLeft + s.Coal * s.StoveBurnS; if (f > bf) { bf = f; best = s; } }
                return best != null ? best.HeatPos : Ring1.HomeHeatPos;
            }
        }
        // where a made stove or bunk is set down under the one rule: in front of the player
        public static Vector3 SetDownAt(Engineer en) { var f = en.transform.forward; f.y = 0f; if (f.sqrMagnitude < 0.01f) f = Vector3.forward; var p = en.transform.position + f.normalized * Knobs.Get("ring1_cold_setdown_m", 2f); p.y = 0f; return p; }
        public static bool IsMachine(Building b) => b is Machine || b is Inserter || b is Assembler || b is Lab; // Smelter, Forge, BurnerDrill are Machines; BurnerArm is an Inserter
        public static bool Stopped(Building b) => b != null && On && !b.wrecked && IsMachine(b) && !Heat.HotAt(b.Centre);
    }

    // the cold look on every stopped machine's view, a few times a second (one object for the world, made when ring 1 plays)
    public class ColdLook : MonoBehaviour
    {
        static ColdLook I;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() { if (I) return; var go = new GameObject("ColdLook"); DontDestroyOnLoad(go); I = go.AddComponent<ColdLook>(); }

        class Saved { public Renderer[] rs; public Color[] col; public bool[] hasCol; public Light[] lights; public bool[] lightOn; public ParticleSystem[] ps; public Behaviour[] smoke; public bool[] smokeOn; }
        readonly Dictionary<int, Saved> cold = new Dictionary<int, Saved>();
        readonly List<int> drop = new List<int>();
        static MaterialPropertyBlock mpb;
        static readonly int idBase = Shader.PropertyToID("_BaseColor"), idColor = Shader.PropertyToID("_Color"), idEmit = Shader.PropertyToID("_EmissionColor");
        public static int ColdShown => I ? I.cold.Count : 0; // tests
        float t;

        void LateUpdate()
        {
            if ((t -= Time.unscaledDeltaTime) > 0f) return;
            t = 0.2f;
            drop.Clear();
            foreach (var kv in cold) { var b = Grid.Get(kv.Key); if (b == null || !ColdRule.Stopped(b) || !Views.Get(kv.Key)) drop.Add(kv.Key); }
            foreach (var id in drop) { Warm(id); cold.Remove(id); }
            if (!ColdRule.On) return;
            foreach (var b in Grid.all)
            {
                if (b == null || cold.ContainsKey(b.id) || !ColdRule.Stopped(b)) continue;
                var v = Views.Get(b.id); if (!v) continue;
                cold[b.id] = Frost(v);
            }
        }
        public static void Refresh() { if (!I) I = new GameObject("ColdLook").AddComponent<ColdLook>(); I.t = 0f; I.LateUpdate(); } // tests (edit mode: no boot)
        public static void Kill() { if (I) { foreach (var id in new List<int>(I.cold.Keys)) I.Warm(id); I.cold.Clear(); Object.DestroyImmediate(I.gameObject); } I = null; } // tests

        static Saved Frost(View v)
        {
            if (mpb == null) mpb = new MaterialPropertyBlock();
            var s = new Saved();
            s.rs = v.GetComponentsInChildren<Renderer>(true);
            s.col = new Color[s.rs.Length]; s.hasCol = new bool[s.rs.Length];
            var frost = new Color(0.72f, 0.78f, 0.86f);
            float dark = Knobs.Get("ring1_cold_dark", 0.55f), rime = Knobs.Get("ring1_cold_frost", 0.35f);
            for (int i = 0; i < s.rs.Length; i++)
            {
                var r = s.rs[i]; if (!r || r is ParticleSystemRenderer) continue;
                var m = r.sharedMaterial; if (!m) continue;
                int id = m.HasProperty(idBase) ? idBase : m.HasProperty(idColor) ? idColor : -1;
                r.GetPropertyBlock(mpb);
                if (id >= 0) { var c = m.GetColor(id); s.col[i] = c; s.hasCol[i] = true; var f = Color.Lerp(c * dark, frost, rime); f.a = c.a; mpb.SetColor(id, f); }
                if (m.HasProperty(idEmit)) mpb.SetColor(idEmit, Color.black);
                r.SetPropertyBlock(mpb);
            }
            s.lights = v.GetComponentsInChildren<Light>(true); s.lightOn = new bool[s.lights.Length];
            for (int i = 0; i < s.lights.Length; i++) { s.lightOn[i] = s.lights[i].enabled; s.lights[i].enabled = false; }
            s.ps = v.GetComponentsInChildren<ParticleSystem>(true);
            foreach (var p in s.ps) if (p) p.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            var sm = v.GetComponentsInChildren<ChimneySmoke>(true); s.smoke = sm; s.smokeOn = new bool[sm.Length];
            for (int i = 0; i < sm.Length; i++) { s.smokeOn[i] = sm[i].enabled; sm[i].enabled = false; sm[i].gameObject.SetActive(false); }
            return s;
        }

        void Warm(int id)
        {
            if (!cold.TryGetValue(id, out var s)) return;
            if (mpb == null) mpb = new MaterialPropertyBlock();
            for (int i = 0; i < s.rs.Length; i++) { var r = s.rs[i]; if (!r || r is ParticleSystemRenderer) continue; r.SetPropertyBlock(null); }
            for (int i = 0; i < s.lights.Length; i++) if (s.lights[i]) s.lights[i].enabled = s.lightOn[i];
            foreach (var p in s.ps) if (p) p.Play(true);
            for (int i = 0; i < s.smoke.Length; i++) if (s.smoke[i]) { s.smoke[i].gameObject.SetActive(true); s.smoke[i].enabled = s.smokeOn[i]; }
        }
    }
}
