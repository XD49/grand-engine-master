using System;
using System.Collections.Generic;
using GE.Survival.Fire;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;

namespace GE.Survival.FireScene
{
    // WOOD-DRAW (Coder 4, the Lead's go 12-12): all the wood drawn by one BatchRendererGroup instead of a GameObject per segment.
    // The same meshes (the primitive cylinder and cube) and the same URP Lit materials; each segment, end disc or snow cap is an
    // instance with its own matrix and its own _BaseColor / _EmissionColor (URP Lit reads those per instance under DOTS instancing).
    // The ambient light is the scene's ambient probe (the scene has no light probes), given once for all. Forward+ lights it with the fire lamps.
    // Slots are kept: a piece owns its slots while it lives and writes them only when it changed (WoodDirty); a slot's kind -1 = hidden.
    // Only the written slots go up to the GPU. A build draws the wood only while GraphicsSettings "BatchRendererGroup variants" is "keep
    // all" (BUILD-1 set it; stripped, a build has no wood).
    public sealed unsafe class WoodDraw : IDisposable
    {
        public const byte BatchLayer = 1;
        public struct Kind { public Mesh Mesh; public Material Mat; }
        readonly Kind[] kinds; readonly BatchMeshID[] meshIds; readonly BatchMaterialID[] matIds;
        BatchRendererGroup brg; GraphicsBuffer buf; BatchID batch; int gpuCap;
        // the slots, CPU side: matrices packed 3x4, colours, kind
        int cap, used; float[] o2w = new float[0], w2o = new float[0], col = new float[0], em = new float[0]; sbyte[] kindOf = new sbyte[0];
        readonly Dictionary<int, Stack<int>> free = new Dictionary<int, Stack<int>>();
        readonly List<(int at, int n)> dirty = new List<(int, int)>();
        // what the cull callback draws: the shown slots grouped by kind
        int[] vis = new int[0]; readonly int[] start, count; int total; bool visDirty = true;
        Bounds bounds; bool hasBounds; readonly float[] head = new float[(Header + ShBytes + OccBytes) / 4];
        static readonly int O2W = Shader.PropertyToID("unity_ObjectToWorld"), W2O = Shader.PropertyToID("unity_WorldToObject"),
            BaseId = Shader.PropertyToID("_BaseColor"), EmisId = Shader.PropertyToID("_EmissionColor"), ShId = Shader.PropertyToID("unity_SHCoefficients"),
            OccId = Shader.PropertyToID("unity_ProbesOcclusion");
        const int Header = 64, ShBytes = 112, OccBytes = 16; // the zero header, then one SH block and the probe occlusion for all
        public int Instances => total;
        public int Slots => used;
        public int Written { get; private set; } // slots written (sent up) the last frame
        public bool Ok => brg != null;

        public WoodDraw(params Kind[] k)
        {
            kinds = k; int n = k.Length;
            meshIds = new BatchMeshID[n]; matIds = new BatchMaterialID[n]; start = new int[n]; count = new int[n];
            if (!SystemInfo.supportsComputeShaders || BatchRendererGroup.BufferTarget != BatchBufferTarget.RawBuffer) { Debug.LogWarning("WOOD-DRAW: no raw-buffer BatchRendererGroup here; the old path draws the wood"); return; }
            brg = new BatchRendererGroup(Cull, IntPtr.Zero);
            for (int i = 0; i < n; i++) { meshIds[i] = brg.RegisterMesh(k[i].Mesh); matIds[i] = brg.RegisterMaterial(k[i].Mat); }
        }
        public void Dispose()
        {
            if (brg != null) { if (gpuCap > 0) brg.RemoveBatch(batch); brg.Dispose(); brg = null; }
            buf?.Dispose(); buf = null; gpuCap = 0;
        }

        // n slots in a row (hidden till set)
        public int Alloc(int n)
        {
            if (free.TryGetValue(n, out var st) && st.Count > 0) { int a = st.Pop(); for (int i = 0; i < n; i++) kindOf[a + i] = -1; return a; }
            if (used + n > cap) GrowCpu(Mathf.Max(256, Mathf.NextPowerOfTwo(used + n)));
            int at = used; used += n; for (int i = 0; i < n; i++) kindOf[at + i] = -1; return at;
        }
        public void Free(int at, int n)
        {
            for (int i = 0; i < n; i++) if (kindOf[at + i] >= 0) { kindOf[at + i] = -1; visDirty = true; }
            if (!free.TryGetValue(n, out var st)) free[n] = st = new Stack<int>(); st.Push(at);
        }
        public void Hide(int slot) { if (kindOf[slot] >= 0) { kindOf[slot] = -1; visDirty = true; } }
        // colours as Material.SetColor takes them (the colour space handled here)
        public void Set(int slot, int kind, Matrix4x4 m, Color c, Color e)
        {
            if (kindOf[slot] != kind) { kindOf[slot] = (sbyte)kind; visDirty = true; }
            Pack(o2w, slot * 12, m); Pack(w2o, slot * 12, m.inverse);
            if (QualitySettings.activeColorSpace == ColorSpace.Linear) { c = c.linear; e = e.linear; }
            int b = slot * 4; col[b] = c.r; col[b + 1] = c.g; col[b + 2] = c.b; col[b + 3] = c.a; em[b] = e.r; em[b + 1] = e.g; em[b + 2] = e.b; em[b + 3] = e.a;
            var p = (Vector3)m.GetColumn(3); float s = Mathf.Max(m.GetColumn(0).magnitude, Mathf.Max(m.GetColumn(1).magnitude, m.GetColumn(2).magnitude));
            var bb = new Bounds(p, Vector3.one * (2f * s)); if (hasBounds) bounds.Encapsulate(bb); else { bounds = bb; hasBounds = true; }
            int last = dirty.Count - 1;
            if (last >= 0 && dirty[last].at + dirty[last].n == slot) dirty[last] = (dirty[last].at, dirty[last].n + 1);
            else dirty.Add((slot, 1));
        }

        // once a frame, after the sets: the written slots go up, the shown lists are remade when a slot was shown or hidden
        public void End()
        {
            Written = 0;
            if (brg == null) { dirty.Clear(); return; }
            if (cap > gpuCap) GrowGpu();
            if (gpuCap == 0) return;
            int fO2W = (Header + ShBytes + OccBytes) / 4, fW2O = fO2W + gpuCap * 12, fBase = fW2O + gpuCap * 12, fEm = fBase + gpuCap * 4;
            Sh(RenderSettings.ambientProbe, Header / 4); int occ = (Header + ShBytes) / 4; head[occ] = head[occ + 1] = head[occ + 2] = head[occ + 3] = 1f;
            buf.SetData(head, 0, 0, head.Length);
            dirty.Sort((a, b) => a.at.CompareTo(b.at));
            int i0 = -1, i1 = -1;
            foreach (var (at, n) in dirty)
            {
                if (i0 >= 0 && at <= i1) { i1 = Mathf.Max(i1, at + n); continue; }
                if (i0 >= 0) Upload(i0, i1 - i0, fO2W, fW2O, fBase, fEm);
                i0 = at; i1 = at + n;
            }
            if (i0 >= 0) Upload(i0, i1 - i0, fO2W, fW2O, fBase, fEm);
            dirty.Clear();
            if (visDirty)
            {
                visDirty = false; Array.Clear(count, 0, count.Length);
                for (int s = 0; s < used; s++) if (kindOf[s] >= 0) count[kindOf[s]]++;
                int t = 0; for (int k = 0; k < kinds.Length; k++) { start[k] = t; t += count[k]; }
                if (vis.Length < t) vis = new int[Mathf.NextPowerOfTwo(t)];
                var fill = (int[])start.Clone();
                for (int s = 0; s < used; s++) if (kindOf[s] >= 0) vis[fill[kindOf[s]]++] = s;
                total = t;
            }
            if (hasBounds) brg.SetGlobalBounds(bounds);
        }
        void Upload(int at, int n, int fO2W, int fW2O, int fBase, int fEm)
        {
            buf.SetData(o2w, at * 12, fO2W + at * 12, n * 12); buf.SetData(w2o, at * 12, fW2O + at * 12, n * 12);
            buf.SetData(col, at * 4, fBase + at * 4, n * 4); buf.SetData(em, at * 4, fEm + at * 4, n * 4);
            Written += n;
        }
        static void Pack(float[] a, int at, Matrix4x4 m)
        {
            // a packed 3x4: the first three rows of each column
            a[at] = m.m00; a[at + 1] = m.m10; a[at + 2] = m.m20;
            a[at + 3] = m.m01; a[at + 4] = m.m11; a[at + 5] = m.m21;
            a[at + 6] = m.m02; a[at + 7] = m.m12; a[at + 8] = m.m22;
            a[at + 9] = m.m03; a[at + 10] = m.m13; a[at + 11] = m.m23;
        }
        // the ambient probe in the shader's seven float4 (as the renderer sets unity_SHAr .. unity_SHC)
        void Sh(SphericalHarmonicsL2 sh, int at)
        {
            for (int c = 0; c < 3; c++)
            {
                int a = at + c * 4; head[a] = sh[c, 3]; head[a + 1] = sh[c, 1]; head[a + 2] = sh[c, 2]; head[a + 3] = sh[c, 0] - sh[c, 6];
                int b = at + 12 + c * 4; head[b] = sh[c, 4]; head[b + 1] = sh[c, 5]; head[b + 2] = sh[c, 6] * 3f; head[b + 3] = sh[c, 7];
            }
            int d = at + 24; head[d] = sh[0, 8]; head[d + 1] = sh[1, 8]; head[d + 2] = sh[2, 8]; head[d + 3] = 1f;
        }
        void GrowCpu(int newCap)
        {
            Array.Resize(ref o2w, newCap * 12); Array.Resize(ref w2o, newCap * 12); Array.Resize(ref col, newCap * 4); Array.Resize(ref em, newCap * 4);
            Array.Resize(ref kindOf, newCap); cap = newCap;
        }
        // a bigger GPU buffer: every slot goes up again
        void GrowGpu()
        {
            if (gpuCap > 0) brg.RemoveBatch(batch);
            buf?.Dispose(); gpuCap = cap;
            int bytes = Header + ShBytes + OccBytes + gpuCap * (48 + 48 + 16 + 16);
            buf = new GraphicsBuffer(GraphicsBuffer.Target.Raw, bytes / 4, 4);
            int oO2W = Header + ShBytes + OccBytes, oW2O = oO2W + gpuCap * 48, oBase = oW2O + gpuCap * 48, oEm = oBase + gpuCap * 16;
            var md = new NativeArray<MetadataValue>(6, Allocator.Temp);
            md[0] = new MetadataValue { NameID = O2W, Value = 0x80000000 | (uint)oO2W };
            md[1] = new MetadataValue { NameID = W2O, Value = 0x80000000 | (uint)oW2O };
            md[2] = new MetadataValue { NameID = BaseId, Value = 0x80000000 | (uint)oBase };
            md[3] = new MetadataValue { NameID = EmisId, Value = 0x80000000 | (uint)oEm };
            md[4] = new MetadataValue { NameID = ShId, Value = (uint)Header };                 // one value for every instance
            md[5] = new MetadataValue { NameID = OccId, Value = (uint)(Header + ShBytes) };
            batch = brg.AddBatch(md, buf.bufferHandle); md.Dispose();
            dirty.Clear(); if (used > 0) dirty.Add((0, used));
        }

        JobHandle Cull(BatchRendererGroup rg, BatchCullingContext ctx, BatchCullingOutput output, IntPtr user)
        {
            int n = total; if (n == 0 || gpuCap == 0) return default;
            int ng = 0; for (int i = 0; i < kinds.Length; i++) if (count[i] > 0) ng++;
            int al = UnsafeUtility.AlignOf<long>();
            var o = (BatchCullingOutputDrawCommands*)output.drawCommands.GetUnsafePtr();
            o->drawCommands = (BatchDrawCommand*)UnsafeUtility.Malloc(UnsafeUtility.SizeOf<BatchDrawCommand>() * ng, al, Allocator.TempJob);
            o->drawRanges = (BatchDrawRange*)UnsafeUtility.Malloc(UnsafeUtility.SizeOf<BatchDrawRange>(), al, Allocator.TempJob);
            o->visibleInstances = (int*)UnsafeUtility.Malloc(sizeof(int) * n, al, Allocator.TempJob);
            o->instanceSortingPositions = null; o->instanceSortingPositionFloatCount = 0;
            o->drawCommandCount = ng; o->drawRangeCount = 1; o->visibleInstanceCount = n;
            int c = 0;
            for (int i = 0; i < kinds.Length; i++)
            {
                if (count[i] == 0) continue;
                o->drawCommands[c++] = new BatchDrawCommand
                {
                    visibleOffset = (uint)start[i], visibleCount = (uint)count[i], batchID = batch, materialID = matIds[i], meshID = meshIds[i],
                    submeshIndex = 0, splitVisibilityMask = 0xff, flags = 0, sortingPosition = 0
                };
            }
            // batch layer 1, the wood's own (all else is on 0): read by WatchBeam/WatchBeamRig.cs, whose lock-light passes cannot draw a BatchRendererGroup and leave this layer out
            o->drawRanges[0] = new BatchDrawRange
            {
                drawCommandsBegin = 0, drawCommandsCount = (uint)ng,
                filterSettings = new BatchFilterSettings { batchLayer = BatchLayer, renderingLayerMask = 0xffffffff, layer = 0, motionMode = MotionVectorGenerationMode.Camera, shadowCastingMode = ShadowCastingMode.On, receiveShadows = true, staticShadowCaster = false, allDepthSorted = false }
            };
            fixed (int* v = vis) UnsafeUtility.MemCpy(o->visibleInstances, v, sizeof(int) * n);
            return default;
        }
    }

    // WOOD-DRAW b: which pieces must be drawn again. A piece is live (drawn every frame: its glow flickers and follows the day) while any
    // segment burns, glows as an ember or is hot enough to glow; otherwise it is drawn again only when what its look is made of changed:
    // where it lies, held, and each segment's state, char, heat, water, wood left and snow on it (a hash over them, exact).
    public sealed class WoodDirty
    {
        readonly Dictionary<WoodPiece, ulong> seen = new Dictionary<WoodPiece, ulong>();
        readonly HashSet<WoodPiece> now = new HashSet<WoodPiece>();
        public readonly List<WoodPiece> Removed = new List<WoodPiece>();
        public static bool Live(WoodPiece p)
        {
            foreach (var s in p.S) if (s.S == SegState.Burning || s.S == SegState.Ember || (s.S == SegState.Cold && s.Heat > 0.6f)) return true;
            return false;
        }
        // true the first time and whenever the look's inputs changed since the last call for it
        public bool Changed(WoodPiece p)
        {
            ulong h = Hash(p);
            if (seen.TryGetValue(p, out var was) && was == h) return false;
            seen[p] = h; return true;
        }
        // once a frame: the pieces gone since the last sweep (into Removed)
        readonly WoodFire.ListWatch same = new WoodFire.ListWatch();
        public void Sweep(List<WoodPiece> pieces, bool quick = false)
        {
            Removed.Clear(); if (quick && same.Same(pieces)) return; if (!quick) same.Forget(); now.Clear(); foreach (var p in pieces) now.Add(p);
            foreach (var kv in seen) if (!now.Contains(kv.Key)) Removed.Add(kv.Key);
            foreach (var p in Removed) { seen.Remove(p); p.DrawnTurn = -1; }
        }
        public void Clear() { foreach (var kv in seen) kv.Key.DrawnTurn = -1; same.Forget(); seen.Clear(); Removed.Clear(); }
        static ulong Mix(ulong h, float f) { unchecked { h ^= (uint)BitConverter.SingleToInt32Bits(f); h *= 1099511628211UL; return h; } }
        static ulong Mix(ulong h, Vector3 v) => Mix(Mix(Mix(h, v.x), v.y), v.z);
        public static ulong Hash(WoodPiece p)
        {
            ulong h = 14695981039346656037UL;
            h = Mix(h, p.A); h = Mix(h, p.B); h = Mix(h, p.Held ? 1f : 0f); h = Mix(h, p.Cm); h = Mix(h, p.S.Length);
            foreach (var s in p.S)
            {
                h = Mix(h, (float)(int)s.S); h = Mix(h, s.Charred ? 1f : 0f); h = Mix(h, s.Heat); h = Mix(h, s.Water);
                h = Mix(h, s.Kg); h = Mix(h, s.Kg0); h = Mix(h, s.SnowKg); h = Mix(h, s.At);
            }
            return h;
        }
    }
}
