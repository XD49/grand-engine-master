using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace GE.Survival.Loop.IcePlay
{
    // ENV-1: what the ice looks like (grey box). One dark water sheet, one ice sheet over it (a painted picture: thin ice is dark, thick
    // ice pale; a hole is cut out of it), the crack lines (white strips with a dark core once it really cracks), and the broken slabs.
    public sealed class IceLook
    {
        const int Px = 6; // picture points a metre
        readonly GroundData g; readonly Transform root; readonly Texture2D tex; readonly Color32[] px; readonly int w, h, iw, ih; bool touchedAll; // w, h: whole tiles; iw, ih: the part the ice uses
        const int Tile = 128, Mips = 8; readonly Texture2D stage; readonly bool[] dirty; readonly Color32[][] mip = new Color32[Mips][]; readonly byte[] nShade, nFrost, nEdge; // the noise, made once
        readonly Material iceMat, waterMat, whiteMat, creakMat, coreMat, slabMat;
        public int Lines { get; private set; }
        public Material Water => waterMat;

        static Material Lit(string name, Color c, float smooth, Color glow)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name }; m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", smooth); m.SetFloat("_Cull", 0f);
            if (glow != Color.black) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", glow); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; }
            return m;
        }
        public IceLook(GroundData ground, Transform parent)
        {
            g = ground; root = new GameObject("Ice look").transform; root.SetParent(parent, false);
            waterMat = Lit("open water", new Color(0.012f, 0.022f, 0.03f), 0.45f, Color.black);
            iceMat = Lit("ice", Color.white, 0.72f, Color.black); iceMat.EnableKeyword("_ALPHATEST_ON"); iceMat.SetFloat("_AlphaClip", 1f); iceMat.SetFloat("_Cutoff", 0.5f); iceMat.renderQueue = (int)RenderQueue.AlphaTest;
            whiteMat = Lit("crack, white", new Color(0.93f, 0.97f, 1f), 0.2f, new Color(0.09f, 0.105f, 0.12f)); // a little of its own: read at night, not a lamp
            creakMat = Lit("creak lines", new Color(0.93f, 0.97f, 1f), 0.2f, new Color(0.16f, 0.19f, 0.22f)); // its light is set for each web: it flashes at every creak
            coreMat = Lit("crack, core", new Color(0.01f, 0.02f, 0.03f), 0.9f, Color.black);
            slabMat = Lit("ice slab", new Color(0.42f, 0.52f, 0.57f), 0.7f, Color.black);
            iw = Mathf.CeilToInt(g.SizeX * Px); ih = Mathf.CeilToInt(g.SizeZ * Px); w = (iw + Tile - 1) / Tile * Tile; h = (ih + Tile - 1) / Tile * Tile; px = new Color32[w * h]; dirty = new bool[w / Tile * (h / Tile)]; for (int k = 0; k < Mips; k++) mip[k] = new Color32[(Tile >> k) * (Tile >> k)];
            nShade = new byte[w * h]; nFrost = new byte[w * h]; nEdge = new byte[w * h];
            for (int b = 0; b < ih; b++) for (int a = 0; a < iw; a++)
                {
                    float x = (a + 0.5f) / Px, z = (b + 0.5f) / Px, n1 = Mathf.PerlinNoise(x * 2.3f, z * 2.3f), n2 = Mathf.PerlinNoise(x * 0.35f + 40f, z * 0.35f), n3 = Mathf.PerlinNoise(x * 9f + 11f, z * 9f); int q = b * w + a;
                    nShade[q] = (byte)Mathf.RoundToInt(Mathf.Clamp01((0.82f + 0.24f * n2 + 0.16f * n3) / 1.3f) * 255f); nFrost[q] = (byte)Mathf.RoundToInt(Mathf.Clamp01((n2 * n1 - 0.36f) * 2.2f) * 255f); nEdge[q] = (byte)Mathf.RoundToInt(Mathf.Clamp01(n1) * 255f);
                }
            stage = new Texture2D(Tile, Tile, TextureFormat.RGBA32, Mips, false) { name = "ice picture, one tile" };
            tex = new Texture2D(w, h, TextureFormat.RGBA32, Mips, false) { name = "ice picture", wrapMode = TextureWrapMode.Clamp, anisoLevel = 8 };
            iceMat.SetTexture("_BaseMap", tex); Paint(0, 0, g.Nx - 1, g.Nz - 1); Tick();
            Sheet("open water", IceHost.Level - 0.03f, waterMat); Sheet("ice sheet", IceHost.Level + 0.012f, iceMat);
        }
        void Sheet(string name, float y, Material m)
        {
            var o = g.Origin; float x1 = o.x + g.SizeX, z1 = o.y + g.SizeZ;
            var mesh = new Mesh { name = name, vertices = new[] { new Vector3(o.x, y, o.y), new Vector3(o.x, y, z1), new Vector3(x1, y, z1), new Vector3(x1, y, o.y) }, uv = new[] { Vector2.zero, new Vector2(0f, g.SizeZ * Px / h), new Vector2(g.SizeX * Px / w, g.SizeZ * Px / h), new Vector2(g.SizeX * Px / w, 0f) }, triangles = new[] { 0, 1, 2, 0, 2, 3 } };
            mesh.RecalculateNormals(); mesh.RecalculateTangents(); Show(name, mesh, false, m);
        }
        GameObject Show(string name, Mesh mesh, bool shadow, params Material[] m)
        {
            var go = new GameObject(name); go.transform.SetParent(root, false); go.AddComponent<MeshFilter>().sharedMesh = mesh; go.AddComponent<GE.Survival.Move.MeshOwner>().Mesh = mesh;
            var r = go.AddComponent<MeshRenderer>(); r.sharedMaterials = m; r.shadowCastingMode = shadow ? ShadowCastingMode.On : ShadowCastingMode.Off; return go;
        }
        static readonly Color thin = new Color(0.13f, 0.18f, 0.21f), mid = new Color(0.27f, 0.35f, 0.39f), thick = new Color(0.47f, 0.55f, 0.59f);
        static Color Tone(float cm) => cm < 15f ? Color.Lerp(thin, mid, (cm - 5f) / 10f) : Color.Lerp(mid, thick, (cm - 15f) / 15f);
        // paint the picture over grid points i0..i1, j0..j1
        public void Paint(int i0, int j0, int i1, int j1)
        {
            float cell = g.Cell; int a0 = Mathf.Max(0, Mathf.FloorToInt((i0 - 1) * cell * Px)), a1 = Mathf.Min(iw - 1, Mathf.CeilToInt((i1 + 1) * cell * Px)), b0 = Mathf.Max(0, Mathf.FloorToInt((j0 - 1) * cell * Px)), b1 = Mathf.Min(ih - 1, Mathf.CeilToInt((j1 + 1) * cell * Px));
            for (int b = b0; b <= b1; b++) for (int a = a0; a <= a1; a++)
                {
                    float x = (a + 0.5f) / Px, z = (b + 0.5f) / Px, fx = Mathf.Min(x / cell, g.Nx - 1.001f), fz = Mathf.Min(z / cell, g.Nz - 1.001f); int i = (int)fx, j = (int)fz; float u = fx - i, v = fz - j;
                    float have = 0f, cm = 0f, ws = 0f; bool any = false;
                    for (int q = 0; q < 4; q++)
                    {
                        int ii = i + (q & 1), jj = j + (q >> 1); float k = ((q & 1) == 1 ? u : 1f - u) * (q > 1 ? v : 1f - v);
                        if (!g.HasWater(ii, jj)) { have += k; continue; } // under the bank: it reaches in
                        any = true; float t = g.IceAt(ii, jj); if (t >= GroundData.MinWalkIce) { have += k; cm += t * 100f * k; ws += k; }
                    }
                    if (!any) { px[b * w + a] = new Color32(60, 75, 82, 255); continue; }
                    int q0 = b * w + a; const float B = 1f / 255f;
                    var c = Tone(ws > 0f ? cm / ws : 5f) * (nShade[q0] * B * 1.3f); c = Color.Lerp(c, new Color(0.6f, 0.66f, 0.7f), nFrost[q0] * B * 0.5f); // frost blown in patches
                    c.a = have > 0.5f + (nEdge[q0] * B - 0.5f) * 0.55f ? 1f : 0f; px[q0] = c;
                }
            if (a0 == 0 && b0 == 0 && a1 == iw - 1 && b1 == ih - 1) { touchedAll = true; return; }
            for (int b = b0 / Tile; b <= b1 / Tile; b++) for (int a = a0 / Tile; a <= a1 / Tile; a++) dirty[b * (w / Tile) + a] = true;
        }
        public float UploadMs { get; private set; } public float GrowMs { get; private set; } // read-outs (the slow-frame note)
        public void Tick()
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            if (touchedAll) { touchedAll = false; System.Array.Clear(dirty, 0, dirty.Length); tex.SetPixels32(px); tex.Apply(true); }
            else for (int k = 0; k < dirty.Length; k++) if (dirty[k]) { dirty[k] = false; Send(k % (w / Tile), k / (w / Tile)); }
            UploadMs = (float)sw.Elapsed.TotalMilliseconds; FloatSome(); Grow(); Pulse(); GrowMs = (float)sw.Elapsed.TotalMilliseconds - UploadMs;
        }
        // one 21 m tile of the picture to the card (the whole picture took 4 to 8 ms for each hole)
        void Send(int tx, int ty)
        {
            for (int y = 0; y < Tile; y++) System.Array.Copy(px, (ty * Tile + y) * w + tx * Tile, mip[0], y * Tile, Tile);
            stage.SetPixels32(mip[0], 0);
            for (int m = 1; m < Mips; m++)
            {
                int n = Tile >> m, n2 = n * 2; var s = mip[m - 1]; var d = mip[m];
                for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                    { Color32 a = s[y * 2 * n2 + x * 2], b = s[y * 2 * n2 + x * 2 + 1], c = s[(y * 2 + 1) * n2 + x * 2], e = s[(y * 2 + 1) * n2 + x * 2 + 1]; d[y * n + x] = new Color32((byte)((a.r + b.r + c.r + e.r + 2) >> 2), (byte)((a.g + b.g + c.g + e.g + 2) >> 2), (byte)((a.b + b.b + c.b + e.b + 2) >> 2), (byte)((a.a + b.a + c.a + e.a + 2) >> 2)); }
                stage.SetPixels32(d, m);
            }
            stage.Apply(false); for (int m = 0; m < Mips; m++) Graphics.CopyTexture(stage, 0, m, 0, 0, Tile >> m, Tile >> m, tex, 0, m, tx * Tile >> m, ty * Tile >> m);
        }

        // ---------------- the crack lines ----------------
        sealed class Seg { public Vector3 A, B; public float Wa, Wb, From; public bool Core; }
        sealed class Web { public GameObject Go; public Mesh M; public readonly List<Seg> S = new List<Seg>(); public float Shown, Far, Speed; public bool Dirty = true, Small; public Vector3 At; public float R, Lit = -9f; public Renderer Rend; }
        readonly List<Web> webs = new List<Web>(); const int MaxWebs = 60;
        // small: the thin lines at the feet of a creak; else the long white lines that run out
        public void Crack(Vector3 at, bool small, float reach)
        {
            var web = new Web { At = at, R = reach, Speed = small ? 4f : 9f, Small = small, Lit = Time.time }; float a0 = Random.value * 360f; int arms = small ? 7 : 11;
            for (int k = 0; k < arms; k++) Arm(web, new Vector3(at.x, 0f, at.z), a0 + (k + Random.Range(-0.3f, 0.3f)) * 360f / arms, reach * Random.Range(0.6f, 1f), small ? 0.045f : 0.06f, 0f, !small, small ? 1 : 2);
            if (!small) foreach (float rr in new[] { 0.55f, 1.25f, 2.2f })
                { // broken rings between the arms: it reads as a plate about to go
                    if (rr > reach) break; float an = Random.value * 60f;
                    for (int k = 0; k < 9; k++) { float s0 = an + k * 40f, s1 = s0 + Random.Range(22f, 40f), r0 = rr * Random.Range(0.88f, 1.12f), r1 = rr * Random.Range(0.88f, 1.12f); Add(web, P(at, s0, r0), P(at, s1, r1), 0.035f, 0.025f, rr, true); }
                }
            web.S.Sort((x, y) => x.From.CompareTo(y.From)); foreach (var s in web.S) web.Far = Mathf.Max(web.Far, s.From + 0.4f);
            web.M = new Mesh { name = "cracks" }; web.Go = Show("cracks", web.M, false, small ? creakMat : whiteMat, coreMat); web.Rend = web.Go.GetComponent<Renderer>(); webs.Add(web); Lines += web.S.Count;
            if (webs.Count > MaxWebs) { Object.Destroy(webs[0].Go); webs.RemoveAt(0); }
        }
        // every creak is seen: the lines already there flash again (he stands still, it creaks on); false = none here yet
        public bool Flash(Vector3 at, float within)
        {
            bool any = false; foreach (var web in webs) { if (!web.Small) continue; var d = web.At - at; d.y = 0f; if (d.sqrMagnitude > within * within) continue; web.Lit = Time.time; any = true; Flashes++; }
            return any;
        }
        public int Flashes { get; private set; } MaterialPropertyBlock block; static readonly int Em = Shader.PropertyToID("_EmissionColor"); static readonly Color creakGlow = new Color(0.8f, 0.92f, 1f);
        public float FlashOn = 0.9f, FlashRest = 0.16f, FlashS = 0.9f; // how bright at the creak, how bright after it, s it takes
        void Pulse()
        {
            if (block == null) block = new MaterialPropertyBlock();
            foreach (var web in webs) { if (!web.Small || !web.Rend) continue; float k = Mathf.Clamp01(1f - (Time.time - web.Lit) / FlashS); block.SetColor(Em, creakGlow * Mathf.Lerp(FlashRest, FlashOn, k * k)); web.Rend.SetPropertyBlock(block, 0); }
        }
        static Vector3 P(Vector3 at, float deg, float r) => new Vector3(at.x + Mathf.Sin(deg * Mathf.Deg2Rad) * r, 0f, at.z + Mathf.Cos(deg * Mathf.Deg2Rad) * r);
        void Arm(Web web, Vector3 p, float deg, float len, float wide, float from, bool core, int forks)
        {
            float run = 0f, dir = deg;
            while (run < len)
            {
                float step = Mathf.Min(len - run + 0.02f, Random.Range(0.14f, 0.42f)); dir = deg + Random.Range(-26f, 26f); var q = P(p, dir, step);
                float a = wide * (1f - 0.75f * run / len), b = wide * (1f - 0.75f * Mathf.Min(1f, (run + step) / len)); Add(web, p, q, a, b, from + run, core); p = q; run += step;
                if (forks > 0 && run > 0.4f && Random.value < 0.22f) Arm(web, p, dir + (Random.value < 0.5f ? -1f : 1f) * Random.Range(30f, 60f), (len - run) * 0.55f, b * 0.8f, from + run, core, forks - 1);
            }
        }
        void Add(Web web, Vector3 a, Vector3 b, float wa, float wb, float from, bool core) { if (Sound(a) && Sound(b)) web.S.Add(new Seg { A = a, B = b, Wa = wa, Wb = wb, From = from, Core = core }); }
        bool Sound(Vector3 p) { g.Nearest(p.x, p.z, out int i, out int j); return g.HasWater(i, j) && g.IceAt(i, j) >= GroundData.MinWalkIce; }
        readonly List<Vector3> vs = new List<Vector3>(), ns = new List<Vector3>(); readonly List<int> t0 = new List<int>(), t1 = new List<int>();
        void Grow()
        {
            foreach (var web in webs)
            {
                if (!web.Dirty && web.Shown >= web.Far) continue; web.Shown = Mathf.Min(web.Far, web.Shown + web.Speed * Mathf.Min(0.05f, Time.deltaTime)); web.Dirty = false;
                vs.Clear(); ns.Clear(); t0.Clear(); t1.Clear();
                foreach (var s in web.S)
                {
                    if (s.From > web.Shown) break; float k = Mathf.Clamp01((web.Shown - s.From) / 0.3f); var b = Vector3.Lerp(s.A, s.B, k);
                    Strip(t0, s.A, b, s.Wa, s.Wb, IceHost.Level + 0.02f); if (s.Core && s.Wa > 0.03f) Strip(t1, s.A, b, s.Wa * 0.28f, s.Wb * 0.28f, IceHost.Level + 0.024f);
                }
                web.M.Clear(); web.M.SetVertices(vs); web.M.SetNormals(ns); web.M.subMeshCount = 2; web.M.SetTriangles(t0, 0); web.M.SetTriangles(t1, 1); web.M.RecalculateBounds();
            }
        }
        void Strip(List<int> t, Vector3 a, Vector3 b, float wa, float wb, float y)
        {
            var d = b - a; d.y = 0f; if (d.sqrMagnitude < 1e-8f) return; d.Normalize(); var s = new Vector3(d.z, 0f, -d.x) * 0.5f; a.y = b.y = y; int n = vs.Count; a -= d * wa * 0.3f; b += d * wb * 0.3f; // a little over: no gaps at the bends
            vs.Add(a - s * wa); vs.Add(a + s * wa); vs.Add(b - s * wb); vs.Add(b + s * wb); for (int i = 0; i < 4; i++) ns.Add(Vector3.up); t.Add(n); t.Add(n + 2); t.Add(n + 1); t.Add(n + 1); t.Add(n + 2); t.Add(n + 3);
        }
        // after a break: the lines over the hole go with it
        public void Cut()
        {
            for (int i = webs.Count - 1; i >= 0; i--) { var web = webs[i]; if (web.S.RemoveAll(s => !Sound(s.A) || !Sound(s.B)) > 0) web.Dirty = true; if (web.S.Count == 0) { Object.Destroy(web.Go); webs.RemoveAt(i); } }
        }
        public void ClearAll() { toFloat.Clear(); foreach (var web in webs) Object.Destroy(web.Go); webs.Clear(); foreach (var s in slabs) Object.Destroy(s); slabs.Clear(); Lines = 0; }

        // ---------------- the broken slabs ----------------
        readonly List<GameObject> slabs = new List<GameObject>();
        readonly Queue<(Vector3 p, float t)> toFloat = new Queue<(Vector3, float)>(); // the slabs of a big hole come up over a few frames (all at once took 3 to 5 ms)
        void FloatSome()
        {
            for (int n = 0; n < 3 && toFloat.Count > 0; n++)
            {
                var (p, t) = toFloat.Dequeue(); if (Sound(p)) continue;
                var go = Show("slab", Slab(Random.Range(0.22f, 0.5f), t), true, slabMat); go.transform.position = new Vector3(p.x, IceHost.Level - t * 0.55f, p.z);
                go.transform.rotation = Quaternion.Euler(Random.Range(-13f, 13f), Random.value * 360f, Random.Range(-13f, 13f)); slabs.Add(go);
            }
            while (slabs.Count > 90) { Object.Destroy(slabs[0]); slabs.RemoveAt(0); }
        }
        public void Slabs(List<Vector3> discs, float thickM)
        {
            float t = Mathf.Clamp(thickM, 0.04f, 0.22f);
            foreach (var d in discs)
            {
                int n = Mathf.Clamp(Mathf.RoundToInt(d.y * 2.2f), 1, 7);
                for (int k = 0; k < n; k++)
                {
                    var p = P(d, Random.value * 360f, d.y * Mathf.Sqrt(Random.value) * 0.85f); if (!Sound(p)) toFloat.Enqueue((p, t));
                }
            }
        }
        static Mesh Slab(float r, float t)
        {
            int n = Random.Range(4, 7); var v = new List<Vector3>(); var tr = new List<int>(); var ring = new Vector3[n];
            for (int i = 0; i < n; i++) ring[i] = P(Vector3.zero, (i + Random.Range(-0.3f, 0.3f)) * 360f / n, r * Random.Range(0.7f, 1.15f));
            int c = v.Count; for (int i = 0; i < n; i++) v.Add(ring[i] + Vector3.up * t * 0.5f); for (int i = 1; i < n - 1; i++) { tr.Add(c); tr.Add(c + i); tr.Add(c + i + 1); }
            for (int i = 0; i < n; i++) { int b = v.Count; var p = ring[i]; var q = ring[(i + 1) % n]; v.Add(p + Vector3.up * t * 0.5f); v.Add(p - Vector3.up * t * 0.5f); v.Add(q + Vector3.up * t * 0.5f); v.Add(q - Vector3.up * t * 0.5f); tr.Add(b); tr.Add(b + 1); tr.Add(b + 2); tr.Add(b + 2); tr.Add(b + 1); tr.Add(b + 3); }
            var m = new Mesh { name = "slab" }; m.SetVertices(v); m.SetTriangles(tr, 0); m.RecalculateNormals(); m.RecalculateBounds(); return m;
        }
        // a small machine that fell in: dark, half under, frozen in where it went (a stand-in body)
        public void Drowned(Vector3 p, float yaw)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube); Object.Destroy(go.GetComponent<Collider>()); go.name = "a drowned machine"; go.transform.SetParent(root, false); go.GetComponent<Renderer>().sharedMaterial = coreMat;
            go.transform.localScale = new Vector3(0.45f, 0.34f, 0.8f); go.transform.SetPositionAndRotation(new Vector3(p.x, IceHost.Level - 0.02f, p.z), Quaternion.Euler(Random.Range(-28f, 28f), yaw, Random.Range(-28f, 28f))); slabs.Add(go);
        }
        // the dark pool of meltwater round a fire
        public GameObject Pool()
        {
            var v = new List<Vector3> { Vector3.zero }; var t = new List<int>(); const int n = 28; for (int i = 0; i < n; i++) v.Add(P(Vector3.zero, i * 360f / n, 0.9f + 0.18f * Mathf.PerlinNoise(i * 0.7f, 3f))); for (int i = 0; i < n; i++) { t.Add(0); t.Add(1 + i); t.Add(1 + (i + 1) % n); }
            var m = new Mesh { name = "melt pool" }; m.SetVertices(v); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds(); return Show("melt pool", m, false, waterMat);
        }
        public void Close() { if (tex) Object.Destroy(tex); if (stage) Object.Destroy(stage); foreach (var m in new[] { iceMat, waterMat, whiteMat, creakMat, coreMat, slabMat }) if (m) Object.Destroy(m); }
    }
}
