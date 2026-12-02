using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Bar shoot-out, director 2026-12-02 ("let the shoot out only the vfx... the ore just dropped into the tray"), spec in
    // reports/Systems - Bar shoot-out landing options.md (top). Visual only: output, GameState and the shelf counts don't change.
    // Plan 5 (director 2026-12-02) + Systems pile spec: landed bars stay. Each zone shows a pile of its waiting bars (max shelf_pile_cap
    // shown; the count keeps going past it). The pile follows EngineCore.ShelfZones(), so any take (hand, inserter, Siphon) shrinks it.
    // The bar is Art's PH_BarIron_s0 / PH_BarCopper_s0 (Art/Props, newest _vNN, bar_model_ver pins one; pivot bottom centre);
    // other bars use the iron one. A code cube stands in only if the model is missing (logged, rule 17).
    //   Fountain(bar): a spark burst (one ParticleSystem) + a glow from the spout high on the south face, tinted by the ore.
    //   Drop(bar, zone): the bar slides out of its zone's mouth, falls to the P2 shelf, slides to a rest spot in the zone, clinks.
    // Points: the grey box v08 empties BarMouth_Iron / _Any / _Copper and BarSpout on the south face model, else the knobs.
    public static class BarDrop
    {
        static readonly string[] MouthNames = { "BarMouth_Iron", "BarMouth_Any", "BarMouth_Copper" };
        static Transform south; static int southFrame = -1;
        static int flying; static float nextSlot;

        // the south face's grey box (Layout places it 4x, tagged N/E/S/W)
        static Transform South()
        {
            if (south || southFrame == Time.frameCount) return south;
            southFrame = Time.frameCount;
            var go = GameObject.Find(LayoutModels.Trays + "_S");
            south = go ? go.transform : null;
            return south;
        }
        static Transform Node(string name)
        {
            var s = South(); if (!s) return null;
            foreach (var t in s.GetComponentsInChildren<Transform>(true)) if (t.name == name || t.name.StartsWith(name + ".")) return t;
            return null;
        }
        static readonly Dictionary<string, Transform> nodes = new Dictionary<string, Transform>();
        static Vector3? At(string name)
        {
            if (!nodes.TryGetValue(name, out var t) || !t) { t = Node(name); nodes[name] = t; }
            return t ? t.position : (Vector3?)null;
        }

        public static Vector3 Mouth(int zone)
        {
            var p = At(MouthNames[Mathf.Clamp(zone, 0, 2)]);
            if (p.HasValue) return p.Value;
            float x = Knobs.Get("bar_mouth_x", 3f) * (zone - 1);
            return new Vector3(x, Knobs.Get("bar_mouth_y", 1.1f) + (zone == 1 ? 0.4f : 0.2f), -EngineCore.R - Knobs.Get("bar_mouth_o", -0.3f));
        }
        public static Vector3 Spout()
        {
            var p = At("BarSpout");
            return p ?? new Vector3(0f, Knobs.Get("fountain_y", 7f), -EngineCore.R - Knobs.Get("fountain_o", -1f));
        }

        // ---------------- the bar drop ----------------
        // Systems bar pile spec (reports/Systems - Bar pile on the shelf (Coder spec).md): shelf_pile_on 1 = a landed bar becomes a
        // pile bar (the pile is a picture of the ShelfZones counts, max shelf_pile_cap per zone); a bar over the cap lands on the top
        // layer and fades out in shelf_pile_hide_s. shelf_pile_on 0 = the old drop (rest anywhere in the zone, gone after bar_drop_life).
        static bool PileOn => Knobs.GetI("shelf_pile_on", 1) == 1;
        public static int PileCap => Mathf.Max(1, Knobs.GetI("shelf_pile_cap", 14));
        public static void Drop(OreType bar, int zone)
        {
            Piles.Ensure();
            if (flying > 40) return; // the visual cap: the bar still counts
            float delay = Mathf.Max(0f, nextSlot - Time.time); nextSlot = Time.time + delay + 0.05f; // a lag catch-up staggers
            var mouth = Mouth(zone);
            var g = MakeBar(bar, "BarDrop", null, mouth);
            Glow(g, Ore.Color(bar) * 1.6f);
            if (delay > 0f) foreach (var r in g.GetComponentsInChildren<Renderer>()) r.enabled = false;
            var d = g.AddComponent<Dropper>();
            int z = Mathf.Clamp(zone, 0, 2);
            d.col = Ore.Color(bar); d.delay = delay; d.zone = z; d.mouth = mouth;
            if (PileOn)
            {
                int next = Piles.Shown(z) + inFlight[z];
                d.over = next >= PileCap; d.counted = true;
                d.rest = Slot(z, Mathf.Min(next, PileCap - 1)) + (d.over ? Vector3.up * 0.3f : Vector3.zero);
                inFlight[z]++;
            }
            else
            {
                // old rest spot: o 0.4..1.6, column +-0.4 off the zone centre (+-1.2 for Any)
                float cx = Knobs.Get("bar_mouth_x", 3f) * (z - 1), half = z == 1 ? 1.2f : 0.4f;
                d.rest = new Vector3(cx + Random.Range(-half, half), Knobs.Get("bar_drop_shelf_y", 0.5f) + 0.15f, mouth.z - 0.3f - Random.Range(0.4f, 1.6f));
            }
            flying++;
        }

        class Dropper : MonoBehaviour
        {
            public Color col; public float delay; public int zone; public Vector3 mouth, rest; public bool over, counted;
            Vector3 lipEnd, land, vel; int phase; float t, life, slideV, slideLen; bool clinked, landed;
            float faceZ;

            void Start()
            {
                float push = Knobs.Get("bar_drop_push", 1.5f);
                faceZ = mouth.z - 0.3f; // the mouth empty sits 0.3 m inside the face; outward is -Z on the south face
                lipEnd = new Vector3(mouth.x, mouth.y - 0.1f, faceZ - 0.3f);
                float fallT = Mathf.Sqrt(2f * Mathf.Max(0.05f, lipEnd.y - rest.y) / 9.81f);
                float landO = Mathf.Min(push * fallT, Mathf.Max(0f, (faceZ - rest.z) - 0.3f - 0.05f)); // never land past the rest spot
                land = new Vector3(Mathf.Lerp(lipEnd.x, rest.x, 0.3f), rest.y, lipEnd.z - landO);
                slideLen = Vector3.Distance(new Vector3(land.x, 0, land.z), new Vector3(rest.x, 0, rest.z));
                float dec = Mathf.Max(0.5f, Knobs.Get("bar_drop_decel", 5f));
                slideV = Mathf.Sqrt(2f * dec * slideLen); // so it stops right on the rest spot
                transform.rotation = Quaternion.Euler(0, Random.Range(-8f, 8f), 0);
                vel = new Vector3(0, 0, -push);
                life = Knobs.Get("bar_drop_life", 2.5f);
            }

            void Update()
            {
                float dt = Time.deltaTime;
                if (delay > 0f) { delay -= dt; if (delay <= 0f) foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = true; return; }
                t += dt;
                var p = transform.position;
                if (phase == 0) // slide out along the lip
                {
                    p = Vector3.MoveTowards(p, lipEnd, Knobs.Get("bar_drop_push", 1.5f) * dt);
                    if ((p - lipEnd).sqrMagnitude < 1e-4f) { phase = 1; vel = new Vector3(0, 0, -Knobs.Get("bar_drop_push", 1.5f)); }
                }
                else if (phase == 1) // fall to the shelf
                {
                    vel.y -= 9.81f * dt;
                    p += vel * dt;
                    p.x = Mathf.MoveTowards(p.x, land.x, 1.5f * dt);
                    if (p.z < land.z) p.z = land.z;
                    transform.Rotate(Vector3.right, -90f * dt, Space.Self);
                    if (p.y <= land.y)
                    {
                        p.y = land.y; phase = 2;
                        transform.rotation = Quaternion.Euler(0, transform.eulerAngles.y, 0);
                        if (!clinked) { clinked = true; Sfx.Klink(Random.Range(0.9f, 1.15f), false); }
                    }
                }
                else if (phase == 2) // slide along the zone, slowing to a stop
                {
                    float dec = Mathf.Max(0.5f, Knobs.Get("bar_drop_decel", 5f));
                    slideV = Mathf.Max(0f, slideV - dec * dt);
                    p = Vector3.MoveTowards(p, rest, slideV * dt + 1e-4f);
                    if (slideV <= 0f || (p - rest).sqrMagnitude < 1e-4f) { phase = 3; t = 0f; }
                }
                else if (counted && !over) { landed = true; Destroy(gameObject); return; } // the pile takes over the bar, glow and all
                else if (over) // over the cap: it joins the hidden count, fading (shrinking) out
                {
                    float hide = Mathf.Max(0.05f, Knobs.Get("shelf_pile_hide_s", 0.4f));
                    transform.localScale = Vector3.one * (1f - Mathf.Clamp01(t / hide));
                    if (t >= hide) { Destroy(gameObject); return; }
                }
                else // shelf_pile_on 0: rest, the glow fades, then gone
                {
                    float k = 1f - Mathf.Clamp01(t / Mathf.Max(0.1f, life));
                    Glow(gameObject, col * 1.6f * k);
                    if (t >= life) { Destroy(gameObject); return; }
                }
                transform.position = p;
            }
            void OnDestroy()
            {
                flying--;
                if (counted) { inFlight[zone] = Mathf.Max(0, inFlight[zone] - 1); if (landed) Piles.Landed(zone); }
            }
        }

        // ---------------- glow (shared copies of the bar materials + a property block per bar) ----------------
        static readonly Dictionary<Material, Material> glowMats = new Dictionary<Material, Material>();
        static MaterialPropertyBlock mpb;
        static Material GlowMat(Material src)
        {
            if (!src) return src;
            if (glowMats.TryGetValue(src, out var m) && m) return m;
            m = new Material(src) { name = src.name + "_glow" }; m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", Color.black);
            glowMats[src] = m;
            return m;
        }
        static void Glow(GameObject g, Color c)
        {
            if (mpb == null) mpb = new MaterialPropertyBlock();
            foreach (var r in g.GetComponentsInChildren<Renderer>())
            {
                if (r.sharedMaterial && !r.sharedMaterial.name.EndsWith("_glow")) { var ms = r.sharedMaterials; for (int i = 0; i < ms.Length; i++) ms[i] = GlowMat(ms[i]); r.sharedMaterials = ms; }
                r.GetPropertyBlock(mpb); mpb.SetColor("_EmissionColor", c); r.SetPropertyBlock(mpb);
            }
        }

        // ---------------- the shelf piles ----------------
        static readonly int[] inFlight = new int[3];
        // Systems' 14 slots per zone (zone frame: x from the zone centre, o out from the face): bottom 0-7 x -0.9/-0.3/+0.3/+0.9,
        // top 8-13 x -0.6/0/+0.6 (+0.3 m), each layer the front row (o 1.4) first, then the back row (o 0.6). Past 14 (a bigger cap
        // knob) the layers keep alternating 4 and 3 columns.
        static readonly float[] Cols4 = { -0.9f, -0.3f, 0.3f, 0.9f }, Cols3 = { -0.6f, 0f, 0.6f };
        public static Vector3 Slot(int zone, int i)
        {
            var m = Mouth(zone);
            float faceZ = m.z - 0.3f, y0 = Knobs.Get("bar_drop_shelf_y", 0.5f) + 0.15f, cx = Knobs.Get("bar_mouth_x", 3f) * (zone - 1);
            int layer = 0;
            while (true) { int per = (layer % 2 == 0 ? 4 : 3) * 2; if (i < per) break; i -= per; layer++; }
            var cols = layer % 2 == 0 ? Cols4 : Cols3;
            int row = i / cols.Length, col = i % cols.Length;
            return new Vector3(cx + cols[col], y0 + layer * 0.3f, faceZ - (row == 0 ? 1.4f : 0.6f));
        }
        static float SlotYaw(int zone, int i) { float h = Mathf.Sin(i * 12.9898f + zone * 78.233f) * 43758.5453f; return (h - Mathf.Floor(h)) * 16f - 8f; } // fixed per slot: no jitter on a redraw

        // One bar, its centre at `centre` (Art's model pivot is its bottom centre, so it sits 0.15 lower inside a root).
        static GameObject MakeBar(OreType t, string name, Transform parent, Vector3 centre)
        {
            var src = LeverStand.Model(t == OreType.CopperBar ? "PH_BarCopper_s0" : "PH_BarIron_s0", "bar_model_ver");
            GameObject g;
            if (src)
            {
                g = new GameObject(name); g.transform.SetParent(parent, false); g.transform.position = centre;
                var m = Object.Instantiate(src, g.transform, false); m.name = src.name;
                m.transform.localPosition = new Vector3(0f, -0.15f, 0f);
                foreach (var c in m.GetComponentsInChildren<Collider>()) Object.Destroy(c);
            }
            else
            {
                LayoutModels.Placeholder("bar ingot (PH_BarIron_s0 / PH_BarCopper_s0)");
                g = Prim.Shape(PrimitiveType.Cube, name, parent, new Vector3(0.35f, 0.3f, 0.7f), centre, Ore.Color(t), false);
            }
            foreach (var tr in g.GetComponentsInChildren<Transform>()) tr.gameObject.layer = Layers.Debris;
            return g;
        }
        static OreType Look(OreType t) => t == OreType.CopperBar ? OreType.CopperBar : OreType.IronBar; // which model a bar shows

        class Piles : MonoBehaviour
        {
            static Piles I;
            static readonly int[] shown = new int[3], glowNext = new int[3];
            public static int Shown(int z) => shown[z];
            public static void Landed(int z) => glowNext[z]++; // the next pile bar made in zone z starts hot
            class PileBar { public GameObject g; public OreType look; public Color col; public float t0; public bool dull; }
            readonly List<PileBar>[] bars = { new List<PileBar>(), new List<PileBar>(), new List<PileBar>() };
            public static void Ensure() { if (!I) I = new GameObject("BarPiles").AddComponent<Piles>(); }
            void LateUpdate()
            {
                var e = EngineCore.I;
                bool on = PileOn && e && Layout.TraysOn && Layout.HasShelf;
                var zs = on ? e.ShelfZones() : System.Array.Empty<int>();
                var types = new List<OreType>[3];
                for (int z = 0; z < 3; z++) types[z] = new List<OreType>();
                for (int i = 0; i < zs.Length; i++) if (zs[i] >= 0 && zs[i] < 3) types[zs[i]].Add(e.output[i]);
                float life = Mathf.Max(0.1f, Knobs.Get("bar_drop_life", 2.5f)), dull = Knobs.Get("bar_pile_dull", 0.08f);
                for (int z = 0; z < 3; z++)
                {
                    int want = on ? Mathf.Clamp(types[z].Count - inFlight[z], 0, PileCap) : 0;
                    var l = bars[z];
                    while (l.Count > want) { int k = l.Count - 1; if (l[k].g) Destroy(l[k].g); l.RemoveAt(k); }
                    for (int i = 0; i < want; i++)
                    {
                        var look = Look(types[z][i]);
                        if (i < l.Count && l[i].g && l[i].look == look) continue;
                        bool fresh = i >= l.Count;
                        if (!fresh && l[i].g) Destroy(l[i].g);
                        var g = MakeBar(look, "ShelfBar", transform, Slot(z, i));
                        g.transform.rotation = Quaternion.Euler(0, SlotYaw(z, i), 0);
                        bool hot = fresh && glowNext[z] > 0; if (hot) glowNext[z]--;
                        var pb = new PileBar { g = g, look = look, col = Ore.Color(types[z][i]), t0 = hot ? Time.time : -1f };
                        if (fresh) l.Add(pb); else l[i] = pb;
                    }
                    if (want == 0) glowNext[z] = 0;
                    foreach (var b in l)
                    {
                        if (b.dull || !b.g) continue;
                        float k = b.t0 < 0f ? 0f : 1f - Mathf.Clamp01((Time.time - b.t0) / life); // hot glow -> a dull hot-metal tint, never gone
                        Glow(b.g, b.col * (1.6f * k + dull * (1f - k)));
                        if (k <= 0f) b.dull = true;
                    }
                    shown[z] = l.Count;
                }
            }
            void OnDestroy() { if (I == this) I = null; for (int z = 0; z < 3; z++) { shown[z] = 0; glowNext[z] = 0; } }
        }

        // ---------------- the fountain (VFX only) ----------------
        static ParticleSystem ps; static Light glow; static float glowT;
        public static void Fountain(OreType bar)
        {
            if (Knobs.GetI("fountain_on", 1) != 1) return;
            if (!ps) Make();
            var at = Spout();
            ps.transform.position = at; glow.transform.position = at + Vector3.back * 0.6f;
            Color c = Ore.Color(bar);
            int n = Knobs.GetI("fountain_sparks", 6);
            float life = Knobs.Get("fountain_life", 0.9f), size = Knobs.Get("fountain_size", 0.08f);
            var em = new ParticleSystem.EmitParams();
            for (int i = 0; i < n; i++)
            {
                em.position = at + Random.insideUnitSphere * 0.15f;
                em.velocity = new Vector3(Random.Range(-1f, 1f) * Knobs.Get("fountain_v_side", 2f), Random.Range(5f, 8f), -Random.Range(3.5f, 6f));
                em.startLifetime = life * Random.Range(0.75f, 1f);
                em.startSize = size * Random.Range(0.7f, 1.4f);
                em.startColor = Color.Lerp(c, new Color(1f, 0.85f, 0.5f), Random.Range(0.2f, 0.6f));
                ps.Emit(em, 1);
            }
            glow.color = Color.Lerp(c, new Color(1f, 0.7f, 0.35f), 0.4f);
            glow.intensity = Knobs.Get("fountain_glow", 6f); glowT = 0.3f;
        }
        static void Make()
        {
            var go = new GameObject("BarFountain");
            ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.playOnAwake = false; main.loop = false; main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = 1f; main.maxParticles = Knobs.GetI("fountain_max", 300);
            var emission = ps.emission; emission.enabled = false;
            var shape = ps.shape; shape.enabled = false;
            var col = ps.colorOverLifetime; col.enabled = true;
            var gr = new Gradient();
            gr.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                       new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) }); // fade before they come down
            col.color = gr;
            var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.3f));
            var r = go.GetComponent<ParticleSystemRenderer>();
            var sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            var m = new Material(sh ? sh : Prim.Emissive(Color.white).shader);
            if (sh) { m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 2f); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = 3000; } // additive
            r.sharedMaterial = m; r.renderMode = ParticleSystemRenderMode.Billboard;
            ps.Play();
            var lg = new GameObject("BarFountainGlow"); lg.transform.SetParent(go.transform, false);
            glow = lg.AddComponent<Light>(); glow.type = LightType.Point; glow.range = 9f; glow.intensity = 0f; glow.shadows = LightShadows.None;
            go.AddComponent<GlowFade>();
        }
        class GlowFade : MonoBehaviour
        {
            void Update()
            {
                if (!glow) return;
                if (glowT > 0f) { glowT -= Time.deltaTime; if (glowT <= 0f) glow.intensity = 0f; else glow.intensity *= Mathf.Pow(0.001f, Time.deltaTime / 0.3f); }
            }
        }
    }
}
