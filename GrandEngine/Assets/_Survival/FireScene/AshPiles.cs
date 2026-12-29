using System;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.Rendering;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.FireScene.AshSheetRows))]

namespace GE.Survival.FireScene
{
    // ASH-1 (the director, 12-29): "Yes burnt out ash pile leave on the ground." Wood that has burnt to ash leaves a low heap.
    // It is only a mark he can see: no collider, no rule reads it, it keeps nothing clear and burns nothing.
    // Which thing it is comes from the thing table: the made row whose material is ash. No such row, no piles.
    // A pile lives with its ground page (Extra "ash"), so it comes back with the page and with a save.
    // Behind fire.ash_pile, off: nothing of this exists in the scene and nobody listens to the fire.
    [Serializable]
    public sealed class AshSettings
    {
        public float joinM = 1f;
        public float fullKg = 12f;
        public float mostM = 0.7f;
        public float highCm = 6f;
    }

    static class AshSheetRows
    {
        static void Rows()
        {
            SheetRows.Where<AshSettings>(() => new[] { AshPiles.S });
            SheetRows.H<AshSettings>("fire.ash_join_m", s => s.joinM, (s, v) => s.joinM = v);
            SheetRows.H<AshSettings>("fire.ash_full_kg", s => s.fullKg, (s, v) => s.fullKg = v);
            SheetRows.H<AshSettings>("fire.ash_most_m", s => s.mostM, (s, v) => s.mostM = v);
            SheetRows.H<AshSettings>("fire.ash_high_cm", s => s.highCm, (s, v) => s.highCm = v);
            SheetRows.SwStatic("fire.ash_pile", () => AshPiles.On, v => AshPiles.On = v);
        }
    }

    // the piles as numbers: joining and the page's floats, no scene in it (tested alone)
    public sealed class AshBook
    {
        public sealed class Pile
        {
            public Vector2 At;
            public float Kg;
            public GameObject Go;
            public bool Dirty = true;
        }

        public const int Per = 3;
        public readonly List<Pile> Piles = new List<Pile>();
        public Action<Pile> Gone;

        // wood of this weight burnt out here: the nearest pile within joinM takes it, else a new one starts
        public Pile Add(Vector2 at, float kg, float joinM)
        {
            if (!(kg > 0f)) return null;
            var p = Near(at, joinM, null);
            if (p == null)
            {
                p = new Pile { At = at, Kg = kg };
                Piles.Add(p);
                return p;
            }
            Pour(p, at, kg);
            // its middle has moved: a neighbour may be within reach now
            for (var q = Near(p.At, joinM, p); q != null; q = Near(p.At, joinM, p))
            {
                Pour(p, q.At, q.Kg);
                Drop(q);
            }
            return p;
        }

        static void Pour(Pile p, Vector2 at, float kg)
        {
            p.At = (p.At * p.Kg + at * kg) / (p.Kg + kg);
            p.Kg += kg;
            p.Dirty = true;
        }

        Pile Near(Vector2 at, float m, Pile not)
        {
            Pile best = null;
            float bd = m * m;
            foreach (var p in Piles)
            {
                float d = (p.At - at).sqrMagnitude;
                if (p == not || d > bd) continue;
                bd = d;
                best = p;
            }
            return best;
        }

        public void Drop(Pile p)
        {
            Piles.Remove(p);
            Gone?.Invoke(p);
        }

        // the piles on a page, as floats from the page's corner (null: none)
        public float[] Encode(Rect page, bool take)
        {
            List<float> a = null;
            for (int k = Piles.Count - 1; k >= 0; k--)
            {
                var p = Piles[k];
                if (p.At.x < page.xMin || p.At.x >= page.xMax || p.At.y < page.yMin || p.At.y >= page.yMax) continue;
                a ??= new List<float>();
                a.Add(p.At.x - page.xMin);
                a.Add(p.At.y - page.yMin);
                a.Add(p.Kg);
                if (take) Drop(p);
            }
            return a?.ToArray();
        }

        public void Decode(float[] a, Vector2 corner)
        {
            for (int k = 0; k + Per <= a.Length; k += Per)
                Piles.Add(new Pile { At = corner + new Vector2(a[k], a[k + 1]), Kg = a[k + 2] });
        }

        // the heap's radius: it grows with the wood burnt, ever slower, and stops at mostM
        public static float RadiusM(float kg, AshSettings s) => s.mostM * Mathf.Lerp(0.4f, 1f, Mathf.Sqrt(Mathf.Clamp01(kg / Mathf.Max(0.01f, s.fullKg))));
    }

    public sealed class AshPiles : MonoBehaviour
    {
        public const string PageKey = "ash";
        public const string Kind = "ash";
        const float DrawEveryS = 1f;
        const float DrawWithinM = 60f;
        const int Rings = 5;
        const int Segs = 18;

        public static readonly AshSettings S = new AshSettings();
        public static AshPiles I { get; private set; }
        static bool on;
        public static bool On
        {
            get => on;
            set
            {
                on = value;
                if (Application.isPlaying) Match();
            }
        }

        public readonly AshBook Book = new AshBook();
        public int BurntHere { get; private set; }
        public int PagesOut { get; private set; }
        public int PilesBack { get; private set; }
        WoodFireRig rig;
        OneRig one;
        GroundData data;
        string thing;
        float nextDraw;
        Material mat;
        Texture2D tex;
        readonly List<Vector3> vs = new List<Vector3>();
        readonly List<Vector2> uv = new List<Vector2>();
        readonly List<int> ts = new List<int>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Match()
        {
            if (on && !I) DontDestroyOnLoad(new GameObject("Ash piles", typeof(AshPiles)));
            if (!on && I) Destroy(I.gameObject);
        }

        void Awake()
        {
            I = this;
            Book.Gone = p => { if (p.Go) Clear(p.Go); };
            AshOut.Hook = OnBurnt;
        }

        void OnDestroy()
        {
            AshOut.Hook = null;
            Bind(null);
            if (I == this) I = null;
            if (mat) Destroy(mat);
            if (tex) Destroy(tex);
        }

        static void Clear(GameObject go)
        {
            Destroy(go.GetComponent<MeshFilter>().sharedMesh);
            Destroy(go);
        }

        void Update()
        {
            if (!rig || !one)
            {
                rig = FindAnyObjectByType<WoodFireRig>();
                one = FindAnyObjectByType<OneRig>();
            }
            Bind(one && one.Valley != null ? one.Valley.Ground : null);
            if (data == null || Time.time < nextDraw) return;
            nextDraw = Time.time + DrawEveryS;
            var me = one.Valley.Player ? one.Valley.Player.transform.position : Vector3.zero;
            foreach (var p in Book.Piles)
                if ((p.At - new Vector2(me.x, me.z)).sqrMagnitude < DrawWithinM * DrawWithinM) Draw(p);
        }

        // another ground is another world: its piles are not these
        void Bind(GroundData g)
        {
            if (g == data) return;
            if (data != null)
            {
                data.PageExported -= OnPageOut;
                data.PageImported -= OnPageIn;
                data.Reloading -= DropAll;
                DropAll();
            }
            data = g;
            if (data == null) return;
            data.PageExported += OnPageOut;
            data.PageImported += OnPageIn;
            data.Reloading += DropAll;
        }

        void DropAll()
        {
            for (int k = Book.Piles.Count - 1; k >= 0; k--) Book.Drop(Book.Piles[k]);
        }

        // a forecast burns a copy of the fire (WoodFireLast): only the rig's own fire leaves ash. A torch leaves none
        void OnBurnt(WoodFire w, WoodPiece p, WoodSeg g)
        {
            if (!rig || rig.W != w || p.Held || p.Carried || Thing() == null) return;
            BurntHere++;
            Book.Add(new Vector2(g.At.x, g.At.z), g.Kg0 - 0.02f * g.Kg0, S.joinM);
        }

        // the made thing: the thing table's made row of ash
        string Thing()
        {
            if (thing != null) return thing.Length > 0 ? thing : null;
            thing = "";
            foreach (var r in TableReader.Get("things").Rows)
                if (r.Text("today") == "made" && r.Has("material") && r.Text("material") == Kind) thing = r.Id;
            return thing.Length > 0 ? thing : null;
        }

        Rect PageRect(GroundData.Page page, int i0, int j0) => new Rect(data.Origin.x + i0 * data.Cell, data.Origin.y + j0 * data.Cell, page.W * data.Cell, page.H * data.Cell);

        void OnPageOut(GroundData.Page page, int i0, int j0)
        {
            var a = Book.Encode(PageRect(page, i0, j0), !data.SaveExport);
            if (a == null) return;
            page.Extra ??= new Dictionary<string, float[]>();
            page.Extra[PageKey] = a;
            page.Changed = true;
            PagesOut++;
        }

        void OnPageIn(GroundData.Page page, int i0, int j0)
        {
            if (page.Extra == null || !page.Extra.TryGetValue(PageKey, out var a)) return;
            page.Extra.Remove(PageKey);
            Book.Decode(a, PageRect(page, i0, j0).min);
            PilesBack += a.Length / AshBook.Per;
        }

        // ---- the look: a low ragged heap on whatever lies there (snow or bare ground), its rim sunk in. A stand-in ----
        void Draw(AshBook.Pile p)
        {
            if (!p.Go)
            {
                p.Go = new GameObject(Thing() ?? Kind);
                p.Go.transform.SetParent(transform, false);
                p.Go.AddComponent<MeshFilter>().sharedMesh = new Mesh { name = "ash pile" };
                var mr = p.Go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = Mat();
                mr.shadowCastingMode = ShadowCastingMode.Off;
            }
            float r = AshBook.RadiusM(p.Kg, S);
            float high = S.highCm * 0.01f * r / Mathf.Max(0.01f, S.mostM);
            float seed = Mathf.Repeat(p.At.x * 7.31f + p.At.y * 3.17f, 50f);
            var mid = new Vector3(p.At.x, data.SurfaceHeight(p.At.x, p.At.y), p.At.y);
            p.Go.transform.position = mid;
            vs.Clear();
            uv.Clear();
            ts.Clear();
            Vert(mid, Vector2.zero, high, seed);
            for (int k = 1; k <= Rings; k++)
            {
                float t = k / (float)Rings;
                for (int s = 0; s < Segs; s++)
                {
                    float a = s * Mathf.PI * 2f / Segs;
                    var d = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
                    float ragged = 0.65f + 0.7f * Mathf.PerlinNoise(seed + d.x * 1.6f + 5f, seed + d.y * 1.6f + 5f);
                    float lump = 0.6f + 0.8f * Mathf.PerlinNoise(seed + d.x * t * 3f + 9f, seed + d.y * t * 3f + 9f);
                    float up = k == Rings ? -0.02f : high * (1f - t * t) * lump + 0.006f;
                    Vert(mid, d * (r * t * ragged), up, seed);
                }
            }
            for (int s = 0; s < Segs; s++)
            {
                ts.Add(0);
                ts.Add(1 + s);
                ts.Add(1 + (s + 1) % Segs);
            }
            for (int k = 1; k < Rings; k++)
            {
                int a0 = 1 + (k - 1) * Segs;
                int b0 = a0 + Segs;
                for (int s = 0; s < Segs; s++)
                {
                    int s1 = (s + 1) % Segs;
                    ts.Add(a0 + s);
                    ts.Add(b0 + s);
                    ts.Add(b0 + s1);
                    ts.Add(a0 + s);
                    ts.Add(b0 + s1);
                    ts.Add(a0 + s1);
                }
            }
            var m = p.Go.GetComponent<MeshFilter>().sharedMesh;
            m.Clear();
            m.SetVertices(vs);
            m.SetUVs(0, uv);
            m.SetTriangles(ts, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            p.Dirty = false;
        }

        void Vert(Vector3 mid, Vector2 off, float up, float seed)
        {
            float x = mid.x + off.x;
            float z = mid.z + off.y;
            vs.Add(new Vector3(off.x, data.SurfaceHeight(x, z) - mid.y + up, off.y));
            uv.Add(new Vector2(off.x + seed, off.y + seed));
        }

        // grey and black flecks, a metre a tile
        Material Mat()
        {
            if (mat) return mat;
            const int N = 128;
            tex = new Texture2D(N, N, TextureFormat.RGBA32, true) { name = "ash", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Repeat };
            var rnd = new System.Random(7);
            var px = new Color32[N * N];
            for (int k = 0; k < px.Length; k++)
            {
                float broad = Mathf.PerlinNoise(k % N * 0.09f, k / N * 0.09f);
                float v = Mathf.Lerp(0.2f, 0.5f, broad) + ((float)rnd.NextDouble() - 0.5f) * 0.12f;
                double fleck = rnd.NextDouble();
                if (fleck < 0.09) v = 0.05f;
                if (fleck > 0.975) v = 0.66f;
                byte b = (byte)Mathf.Clamp(v * 255f, 4f, 255f);
                px[k] = new Color32(b, (byte)(b * 0.97f), (byte)(b * 0.94f), 255);
            }
            tex.SetPixels32(px);
            tex.Apply(true, true);
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "ash pile (stand-in)" };
            mat.SetTexture("_BaseMap", tex);
            mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_Smoothness", 0.02f);
            return mat;
        }
    }
}
