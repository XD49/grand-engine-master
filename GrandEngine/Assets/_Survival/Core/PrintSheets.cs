using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace GE.Survival.Core
{
    // SnowPrints draws trodden snow in 1 m tiles, each its own mesh, so one tile can be rebuilt while a foot sinks. Drawn like that a
    // raid leaves hundreds of draw calls for every camera. Here the tiles that have been still for a moment are copied, bit for bit,
    // into one sheet per SpanM square and their own renderers go off. A tile that is trodden again leaves its sheet in that same
    // frame (its triangles there are zeroed) and draws itself until it is still again. Draw only: no press, page or save data is here.
    sealed class PrintSheets
    {
        const int Span = 8;             // tiles per side of a sheet (8 m with 1 m tiles)
        const float StillS = 0.5f;      // a tile joins after this long untouched; a sheet is made again at most this often
        sealed class Sheet { public GameObject Go; public Mesh Mesh; public MeshRenderer Mr; public readonly List<MeshFilter> In = new List<MeshFilter>(); public float At = -99f; }
        struct Slot { public Sheet S; public int Start, Count; }
        readonly Dictionary<Vector2Int, Sheet> sheets = new Dictionary<Vector2Int, Sheet>();
        readonly Dictionary<MeshFilter, Slot> slots = new Dictionary<MeshFilter, Slot>();
        readonly Dictionary<MeshFilter, float> loose = new Dictionary<MeshFilter, float>(); // drawn by themselves: when last built
        readonly Dictionary<Vector2Int, List<MeshFilter>> ready = new Dictionary<Vector2Int, List<MeshFilter>>();
        readonly Stack<List<MeshFilter>> spare = new Stack<List<MeshFilter>>();
        readonly List<Mesh> src = new List<Mesh>(); readonly List<MeshFilter> put = new List<MeshFilter>();
        static readonly ushort[] none = new ushort[4096];
        readonly Transform home; bool apart, drawn = true;
        public int Count => sheets.Count; public int Joined => slots.Count; public int Loose => loose.Count; public float LastMs { get; private set; } public int Made { get; private set; }
        public PrintSheets(Transform home) { this.home = home; }

        // a tile was drawn anew: it is out of its sheet this frame
        public void Built(MeshFilter mf, bool empty) { Leave(mf); if (empty) loose.Remove(mf); else loose[mf] = Time.time; }
        public void Gone(MeshFilter mf) { Leave(mf); loose.Remove(mf); }
        void Leave(MeshFilter mf)
        {
            if (!slots.TryGetValue(mf, out var s)) return; slots.Remove(mf); s.S.In.Remove(mf); if (mf) mf.GetComponent<MeshRenderer>().enabled = true;
            if (s.S.In.Count == 0) { foreach (var kv in sheets) if (kv.Value == s.S) { sheets.Remove(kv.Key); break; } Kill(s.S); return; }
            for (int i = 0; i < s.Count; i += none.Length) s.S.Mesh.SetIndexBufferData(none, 0, s.Start + i, Mathf.Min(none.Length, s.Count - i), Quiet);
        }
        const MeshUpdateFlags Quiet = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices;

        // at most one sheet a frame, the one with the most waiting tiles. LOAD-1: thousands of tiles wait after a load; looking through them
        // took 4-6 ms, so the look goes on over as many frames as it needs, LookMs in each, and what it found is used up before the next
        const float LookMs = 0.6f; readonly List<MeshFilter> look = new List<MeshFilter>(); int lookAt; bool found;
        public void Tick(float tileM)
        {
            LastMs = 0f; if (loose.Count == 0) return; float now = Time.time;
            if (found && Join(now)) return;
            if (found || look.Count == 0) { found = false; foreach (var l in ready.Values) { l.Clear(); spare.Push(l); } ready.Clear(); look.Clear(); look.AddRange(loose.Keys); lookAt = 0; }
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp(), most = (long)(LookMs * 0.001 * System.Diagnostics.Stopwatch.Frequency);
            while (lookAt < look.Count)
            {
                if ((lookAt & 31) == 31 && System.Diagnostics.Stopwatch.GetTimestamp() - t0 > most) { lookAt++; Look(look[lookAt - 1], now, tileM); return; }
                Look(look[lookAt++], now, tileM);
            }
            look.Clear(); found = true; Join(now);
        }
        void Look(MeshFilter mf, float now, float tileM)
        {
                if (!mf || !loose.TryGetValue(mf, out float at) || now - at < StillS) return; var c = mf.sharedMesh.bounds.center; var k = new Vector2Int(Mathf.FloorToInt(c.x / (tileM * Span)), Mathf.FloorToInt(c.z / (tileM * Span)));
                if (!ready.TryGetValue(k, out var l)) ready[k] = l = spare.Count > 0 ? spare.Pop() : new List<MeshFilter>(); l.Add(mf);
        }
        bool Join(float now)
        {
            List<MeshFilter> best = null; Vector2Int at = default;
            foreach (var kv in ready) { sheets.TryGetValue(kv.Key, out var s); if (s != null ? now - s.At < StillS : kv.Value.Count < 2) continue; if (best == null || kv.Value.Count > best.Count) { best = kv.Value; at = kv.Key; } }
            if (best == null) return false; ready.Remove(at);
            best.RemoveAll(m => !m || !loose.TryGetValue(m, out float t) || now - t < StillS); if (best.Count > 0) Make(at, best); // trodden or gone since the look
            best.Clear(); spare.Push(best); return true;
        }

        void Make(Vector2Int at, List<MeshFilter> more)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            put.Clear(); if (sheets.TryGetValue(at, out var s)) put.AddRange(s.In); put.AddRange(more);
            var like = put[0].sharedMesh; int stride = like.GetVertexBufferStride(0), attrs = like.vertexAttributeCount, nv = 0, ni = 0; src.Clear();
            for (int i = 0; i < put.Count; i++)
            {
                var m = put[i].sharedMesh; int v = m.vertexCount;
                if (m.GetVertexBufferStride(0) != stride || m.vertexAttributeCount != attrs || m.vertexBufferCount != 1 || m.indexFormat != IndexFormat.UInt16 || nv + v > 65000) { put.RemoveAt(i--); continue; } // it stays by itself
                src.Add(m); nv += v; ni += (int)m.GetIndexCount(0);
            }
            if (put.Count < 2) return;
            if (s == null)
            {
                s = new Sheet { Go = new GameObject($"Snow prints sheet {at.x},{at.y}"), Mesh = new Mesh { name = "Snow prints sheet" } }; s.Go.transform.SetParent(home, false); s.Go.SetActive(drawn);
                s.Go.AddComponent<MeshFilter>().sharedMesh = s.Mesh; s.Mr = s.Go.AddComponent<MeshRenderer>(); var r0 = put[0].GetComponent<MeshRenderer>(); s.Mr.sharedMaterial = r0.sharedMaterial;
                if (r0.HasPropertyBlock()) { var b = new MaterialPropertyBlock(); r0.GetPropertyBlock(b); s.Mr.SetPropertyBlock(b); } s.Mr.enabled = !apart; s.Go.layer = r0.gameObject.layer; s.Mr.renderingLayerMask = r0.renderingLayerMask; sheets[at] = s;
            }
            var bytes = new NativeArray<byte>(nv * stride, Allocator.Temp, NativeArrayOptions.UninitializedMemory); var ix = new NativeArray<ushort>(ni, Allocator.Temp, NativeArrayOptions.UninitializedMemory); var box = src[0].bounds; int v0 = 0, i0 = 0;
            s.In.Clear();
            using (var data = Mesh.AcquireReadOnlyMeshData(src))
                for (int k = 0; k < src.Count; k++)
                {
                    var d = data[k]; var vb = d.GetVertexData<byte>(0); int len = d.vertexCount * stride; NativeArray<byte>.Copy(vb, 0, bytes, v0 * stride, len);
                    var ib = d.GetIndexData<ushort>(); int n = (int)src[k].GetIndexCount(0); for (int i = 0; i < n; i++) ix[i0 + i] = (ushort)(ib[i] + v0);
                    box.Encapsulate(src[k].bounds); slots[put[k]] = new Slot { S = s, Start = i0, Count = n }; loose.Remove(put[k]); s.In.Add(put[k]); put[k].GetComponent<MeshRenderer>().enabled = apart; v0 += d.vertexCount; i0 += n;
                }
            s.Mesh.Clear(); s.Mesh.SetVertexBufferParams(nv, like.GetVertexAttributes()); s.Mesh.SetVertexBufferData(bytes, 0, 0, bytes.Length, 0, Quiet);
            s.Mesh.SetIndexBufferParams(ni, IndexFormat.UInt16); s.Mesh.SetIndexBufferData(ix, 0, 0, ni, Quiet); s.Mesh.subMeshCount = 1; s.Mesh.SetSubMesh(0, new SubMeshDescriptor(0, ni) { bounds = box, vertexCount = nv }, Quiet); s.Mesh.bounds = box;
            bytes.Dispose(); ix.Dispose(); s.At = Time.time; Made++; LastMs = (float)sw.Elapsed.TotalMilliseconds;
        }

        // the checks' before/after: every tile by itself again, with nothing rebuilt
        public void Apart(bool on) { apart = on; foreach (var s in sheets.Values) s.Mr.enabled = !on; foreach (var mf in slots.Keys) if (mf) mf.GetComponent<MeshRenderer>().enabled = on; }
        public void Show(bool on) { drawn = on; foreach (var s in sheets.Values) s.Go.SetActive(on); }
        public void Clear() { foreach (var mf in slots.Keys) if (mf) mf.GetComponent<MeshRenderer>().enabled = true; foreach (var s in sheets.Values) Kill(s); sheets.Clear(); slots.Clear(); loose.Clear(); ready.Clear(); look.Clear(); found = false; }
        static void Kill(Sheet s) { if (Application.isPlaying) { Object.Destroy(s.Mesh); Object.Destroy(s.Go); } else { Object.DestroyImmediate(s.Mesh); Object.DestroyImmediate(s.Go); } }
    }
}
