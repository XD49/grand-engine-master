using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Items;
using GE.Survival.Loop;
using UnityEngine;

namespace GE.Survival.Swarm
{
    [System.Serializable]
    public sealed class GroundDropSettings
    {
        [Tooltip("The small light on a drop: strength, how far it lights the snow, m (picked from pictures, 30 December: a faint patch, not a lamp)")] public float lightStrength = 0.05f, lightRangeM = 1f;
        [Tooltip("Its glint is seen through fog from this far, m (gone a tenth further off)")] public float seenM = 30f;
        [Tooltip("The glint is never drawn narrower than this, in pixels of a picture 1080 lines high (another height: the same share of it); near him it is 0.07 m wide")] public float glintPx = 3f;
        [Tooltip("The glint's strength at seenM (1 = as strong as near him)")] [Range(0f, 1f)] public float glintFar = 1f;
        [Tooltip("Far off the glint has a white core, its colour is the rim (home, 30 Dec: a blue one is found as easily as a white one): the core's share of its width there. It comes in from a quarter to two thirds of seenM; near him the glint is all colour. 0 = all colour everywhere")] [Range(0f, 1f)] public float glintCore = 0.7f;
        [Tooltip("The glint's slow twinkle: how much of its strength comes and goes (0 = steady)")] [Range(0f, 1f)] public float twinkle = 0.3f;
        [Tooltip("At most this many lie about; the oldest goes")] public int mostLying = 40;
        [Tooltip("Taken by walking within this, m (the machine scrap's own)")] public float takeM = 1.3f;
    }

    // LOOT-1 step 2: things that fall to the ground and are taken by walking over them, whatever left them. From() rolls a source's lists
    // (Items/DropTable) and lays what comes; Lay() lays a thing by its id. Each has a small light in its rarity's colour. Behind the switch
    // loot.parts, OFF: the machines leave what they left before, and nothing here is made. Like the machine scrap, they are not kept by a save.
    public sealed class GroundDrops : MonoBehaviour
    {
        public static bool On;
        public static readonly GroundDropSettings S = new GroundDropSettings();
        public static GroundDrops I { get; private set; }
        static readonly System.Random free = new System.Random();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() => I = null;

        public sealed class Lying { public string Item; public int Count; public Transform Root; public Light Lamp; public Renderer Glint, Core; public Color Colour; public Vector3 Speed; public bool Down; public float Beat; }
        public readonly List<Lying> All = new List<Lying>();
        public int Laid { get; private set; } public int Taken { get; private set; } // read-outs (gates): things, not piles
        IGroundHost host; LoopInventory inv; WoodFireRig fire; ItemTable items; float lookT = -9f, fullT = -9f; MaterialPropertyBlock block; Material glintMat, coreMat; Camera cam; const float GlintM = 0.07f;

        /// <summary>A source left something at a place (a kill rolls freely; give a seeded rng for the same things each time)</summary>
        public static int From(string source, Vector3 at, IGroundHost host, System.Random rng = null)
        {
            var got = DropTable.Roll(source, rng ?? free); if (got.Count == 0) return 0;
            for (int i = 0; i < got.Count; i++) Lay(got[i].Item, got[i].Count, at, host, Quaternion.Euler(0f, 360f * i / got.Count + Random.value * 90f, 0f) * new Vector3(0.7f, 2f, 0f));
            return got.Count;
        }
        public static Lying Lay(string item, int count, Vector3 at, IGroundHost host, Vector3 toss)
        {
            if (host == null || host.Ground == null || count <= 0) return null;
            if (!I) I = new GameObject("Things dropped on the ground (LOOT-1)").AddComponent<GroundDrops>();
            I.host = host; return I.Put(item, count, at, toss);
        }
        Lying Put(string item, int count, Vector3 at, Vector3 toss)
        {
            if (!items) items = Resources.Load<ItemTable>("ItemTable"); var row = items ? items.Row(item) : null;
            if (row == null) { Debug.LogError($"LOOT-1: drops.csv names '{item}', which has no row in the item table: nothing is laid"); return null; }
            while (All.Count > 0 && All.Count >= Mathf.Max(1, S.mostLying)) Gone(0);
            var d = new Lying { Item = item, Count = count, Speed = toss, Beat = Random.value * 6.28f, Colour = Rarities.Colour(row.rarity, out var c) ? c : new Color(0.88f, 0.9f, 0.92f) };
            var go = ItemShapes.Make(row, new PlacedItem { Id = item, Yaw = Random.value * 360f }, 0f, Vector3.zero); go.name = item + " (dropped)";
            foreach (var x in go.GetComponentsInChildren<Collider>(true)) Destroy(x); foreach (var x in go.GetComponentsInChildren<ItemThing>(true)) Destroy(x); // taken by walking over it, never by hand
            d.Root = go.transform; d.Root.SetParent(transform, false); d.Root.position = at + Vector3.up * 0.6f;
            d.Lamp = new GameObject("drop light").AddComponent<Light>(); d.Lamp.transform.SetParent(d.Root, false); d.Lamp.transform.localPosition = Vector3.up * 0.4f; d.Lamp.type = LightType.Point; d.Lamp.color = d.Colour; d.Lamp.shadows = LightShadows.None;
            // the glint: a small bright ball the fog does not cover (Sprites/Default takes no fog)
            var g = GameObject.CreatePrimitive(PrimitiveType.Sphere); g.name = "drop glint"; Destroy(g.GetComponent<Collider>()); g.transform.SetParent(d.Root, false); g.transform.localPosition = Vector3.up * 0.25f; g.transform.localScale = Vector3.one * GlintM;
            if (!glintMat) glintMat = new Material(Shader.Find("Sprites/Default")) { name = "drop glint" };
            d.Glint = g.GetComponent<Renderer>(); d.Glint.sharedMaterial = glintMat; d.Glint.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            // its white core: a smaller ball inside it, drawn after it (neither writes depth, so the later one shows)
            if (!coreMat) coreMat = new Material(glintMat) { name = "drop glint core", renderQueue = glintMat.renderQueue + 1 };
            var w = GameObject.CreatePrimitive(PrimitiveType.Sphere); w.name = "drop glint core"; Destroy(w.GetComponent<Collider>()); w.transform.SetParent(g.transform, false); d.Core = w.GetComponent<Renderer>(); d.Core.sharedMaterial = coreMat; d.Core.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            All.Add(d); Laid += count; Shine(d, at); return d;
        }
        void Gone(int i) { if (All[i].Root) Destroy(All[i].Root.gameObject); All.RemoveAt(i); }
        // the light only near him (a raid may leave many), the glint out to seenM: from some way off it grows in metres, so it stays wide enough on the screen to be found
        void Shine(Lying d, Vector3 me)
        {
            float m = (d.Root.position - me).magnitude; d.Lamp.intensity = S.lightStrength; d.Lamp.range = S.lightRangeM; d.Lamp.enabled = S.lightStrength > 0f && m < 12f;
            float far = Mathf.Max(0.1f, S.seenM), a = Mathf.Lerp(1f, S.glintFar, m / far) * Mathf.Clamp01((far * 1.1f - m) / (far * 0.1f)) * (1f - S.twinkle * (0.5f + 0.5f * Mathf.Sin(Time.time * 1.6f + d.Beat))); d.Glint.enabled = a > 0f;
            if (d.Glint.enabled)
            {   // the picture's height at the glint, in metres, by the camera's own angle: 1/1080 of it is one pixel at 1080 lines
                float w = GlintM; if (cam) { var ct = cam.transform; float deep = Vector3.Dot(d.Glint.transform.position - ct.position, ct.forward); if (deep > 0f) w = Mathf.Max(w, S.glintPx / 1080f * 2f * deep * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad)); }
                d.Glint.transform.localScale = Vector3.one * w;
            }
            float core = S.glintCore * Mathf.SmoothStep(0f, 1f, (m - far / 4f) / (far * 5f / 12f)); d.Core.enabled = d.Glint.enabled && core > 0.01f; if (d.Core.enabled) d.Core.transform.localScale = Vector3.one * core;
            block = block ?? new MaterialPropertyBlock(); var c = d.Colour; c.a = a; block.SetColor("_Color", c); d.Glint.SetPropertyBlock(block); if (d.Core.enabled) { block.SetColor("_Color", new Color(1f, 1f, 1f, a)); d.Core.SetPropertyBlock(block); }
        }
        void Update()
        {
            if (host == null || !host.Ready || !host.Player || All.Count == 0) return;
            if (!cam) cam = Camera.main;
            if (Time.time - lookT > 1f) { lookT = Time.time; if (!inv) inv = FindAnyObjectByType<LoopInventory>(); if (!fire) fire = FindAnyObjectByType<WoodFireRig>(); }
            var me = host.Player.transform.position; float dt = Time.deltaTime;
            for (int i = All.Count - 1; i >= 0; i--)
            {
                var d = All[i]; if (!d.Root) { All.RemoveAt(i); continue; }
                var p = d.Root.position;
                if (!d.Down) { d.Speed += Vector3.down * 9.81f * dt; p += d.Speed * dt; }
                float top = host.Ground.SurfaceHeight(p.x, p.z); if (d.Down || p.y <= top) { p.y = top; d.Down = true; } d.Root.position = p; // it lies on the snow, also when the snow under it changes
                Shine(d, me); if (d.Down) Take(i, me);
            }
        }
        void Take(int i, Vector3 me)
        {
            var d = All[i]; var v = d.Root.position - me; if (Mathf.Abs(v.y) > 2f) return; v.y = 0f; if (v.sqrMagnitude > S.takeM * S.takeM) return;
            int got = 0; while (inv && inv.Inv != null && d.Count > 0 && inv.Inv.Add(d.Item, d.Item) >= 0) { d.Count--; got++; }
            string name = inv ? inv.ShownName(d.Item) : d.Item;
            if (got > 0) { Taken += got; Sfx.Play("stone_clack", d.Root.position, 0.6f, 1.4f); if (fire) fire.Say(got > 1 ? $"{name} x{got}" : name, 1.5f); }
            else if (Time.time - fullT > 1f) { fullT = Time.time; if (fire) fire.Say($"no room in the pack for the {name}", 1f); }
            if (d.Count <= 0) Gone(i);
        }
        void OnDestroy() { if (glintMat) Destroy(glintMat); if (coreMat) Destroy(coreMat); if (I == this) I = null; }
    }
}
