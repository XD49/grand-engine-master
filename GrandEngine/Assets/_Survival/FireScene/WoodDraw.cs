using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;

namespace GE.Survival.FireScene
{
    // WOOD-DRAW (Coder 4, the Lead's go 12-12): all the wood drawn by one BatchRendererGroup instead of a GameObject per segment.
    // The same meshes (the primitive cylinder and cube) and the same URP Lit materials; each segment, end disc or snow cap is an
    // instance with its own matrix and its own _BaseColor / _EmissionColor (URP Lit reads those per instance under DOTS instancing),
    // so the look is the colours ShowWood already works out, written into one GPU buffer a frame. The ambient light is the scene's
    // ambient probe (the scene has no light probes), given once for all. Forward+ (the PC renderer) lights it with the fire lamps.
    // To do for the first player build: GraphicsSettings "BatchRendererGroup variants" must keep the DOTS variants (now: strip).
    public sealed unsafe class WoodDraw : IDisposable
    {
        public struct Kind { public Mesh Mesh; public Material Mat; }
        readonly Kind[] kinds; readonly BatchMeshID[] meshIds; readonly BatchMaterialID[] matIds;
        readonly List<Matrix4x4>[] mats; readonly List<Vector4>[] cols, ems;
        readonly int[] start, count;
        BatchRendererGroup brg; GraphicsBuffer buf; BatchID batch; int cap; float[] up = new float[0];
        static readonly int O2W = Shader.PropertyToID("unity_ObjectToWorld"), W2O = Shader.PropertyToID("unity_WorldToObject"),
            BaseId = Shader.PropertyToID("_BaseColor"), EmisId = Shader.PropertyToID("_EmissionColor"), ShId = Shader.PropertyToID("unity_SHCoefficients"),
            OccId = Shader.PropertyToID("unity_ProbesOcclusion");
        const int Header = 64, ShBytes = 112, OccBytes = 16; // the zero header, then one SH block and the probe occlusion for all
        int total; Bounds bounds;
        public int Instances => total;
        public bool Ok => brg != null;

        public WoodDraw(params Kind[] k)
        {
            kinds = k; int n = k.Length;
            meshIds = new BatchMeshID[n]; matIds = new BatchMaterialID[n]; mats = new List<Matrix4x4>[n]; cols = new List<Vector4>[n]; ems = new List<Vector4>[n];
            start = new int[n]; count = new int[n];
            for (int i = 0; i < n; i++) { mats[i] = new List<Matrix4x4>(); cols[i] = new List<Vector4>(); ems[i] = new List<Vector4>(); }
            if (!SystemInfo.supportsComputeShaders || BatchRendererGroup.BufferTarget != BatchBufferTarget.RawBuffer) { Debug.LogWarning("WOOD-DRAW: no raw-buffer BatchRendererGroup here; the old path draws the wood"); return; }
            brg = new BatchRendererGroup(Cull, IntPtr.Zero);
            for (int i = 0; i < n; i++) { meshIds[i] = brg.RegisterMesh(k[i].Mesh); matIds[i] = brg.RegisterMaterial(k[i].Mat); }
        }
        public void Dispose()
        {
            if (brg != null) { if (cap > 0) brg.RemoveBatch(batch); brg.Dispose(); brg = null; }
            buf?.Dispose(); buf = null; cap = 0;
        }

        public void Begin() { for (int i = 0; i < kinds.Length; i++) { mats[i].Clear(); cols[i].Clear(); ems[i].Clear(); } }
        // colours as Material.SetColor takes them (the colour space handled here)
        public void Add(int kind, Matrix4x4 m, Color col, Color em)
        {
            bool lin = QualitySettings.activeColorSpace == ColorSpace.Linear;
            mats[kind].Add(m); cols[kind].Add(lin ? (Vector4)col.linear : (Vector4)col); ems[kind].Add(lin ? (Vector4)em.linear : (Vector4)em);
        }

        public void End()
        {
            if (brg == null) return;
            int n = 0; for (int i = 0; i < kinds.Length; i++) { start[i] = n; count[i] = mats[i].Count; n += count[i]; }
            total = n; if (n == 0) return;
            if (n > cap) Grow(Mathf.Max(256, Mathf.NextPowerOfTwo(n)));
            // the layout: header | SH | occlusion | o2w[cap] (3 x float4) | w2o[cap] | base[cap] (float4) | emission[cap]
            int fO2W = (Header + ShBytes + OccBytes) / 4, fW2O = fO2W + cap * 12, fBase = fW2O + cap * 12, fEm = fBase + cap * 4;
            var min = new Vector3(1e9f, 1e9f, 1e9f); var max = -min; int k = 0;
            for (int g = 0; g < kinds.Length; g++)
                for (int j = 0; j < count[g]; j++, k++)
                {
                    var m = mats[g][j]; Pack(m, fO2W + k * 12); Pack(m.inverse, fW2O + k * 12);
                    var c = cols[g][j]; int b = fBase + k * 4; up[b] = c.x; up[b + 1] = c.y; up[b + 2] = c.z; up[b + 3] = c.w;
                    var e = ems[g][j]; b = fEm + k * 4; up[b] = e.x; up[b + 1] = e.y; up[b + 2] = e.z; up[b + 3] = e.w;
                    var p = m.GetColumn(3); float s = Mathf.Max(m.GetColumn(0).magnitude, Mathf.Max(m.GetColumn(1).magnitude, m.GetColumn(2).magnitude));
                    min = Vector3.Min(min, (Vector3)p - Vector3.one * s); max = Vector3.Max(max, (Vector3)p + Vector3.one * s);
                }
            Sh(RenderSettings.ambientProbe, Header / 4);
            int occ = (Header + ShBytes) / 4; up[occ] = up[occ + 1] = up[occ + 2] = up[occ + 3] = 1f;
            buf.SetData(up, 0, 0, fO2W + n * 12);
            buf.SetData(up, fW2O, fW2O, n * 12);
            buf.SetData(up, fBase, fBase, n * 4);
            buf.SetData(up, fEm, fEm, n * 4);
            bounds.SetMinMax(min, max); brg.SetGlobalBounds(bounds);
        }
        void Pack(Matrix4x4 m, int at)
        {
            // a packed 3x4: the first three rows of each column
            up[at] = m.m00; up[at + 1] = m.m10; up[at + 2] = m.m20;
            up[at + 3] = m.m01; up[at + 4] = m.m11; up[at + 5] = m.m21;
            up[at + 6] = m.m02; up[at + 7] = m.m12; up[at + 8] = m.m22;
            up[at + 9] = m.m03; up[at + 10] = m.m13; up[at + 11] = m.m23;
        }
        // the ambient probe in the shader's seven float4 (as the renderer sets unity_SHAr .. unity_SHC)
        void Sh(SphericalHarmonicsL2 sh, int at)
        {
            for (int c = 0; c < 3; c++)
            {
                int a = at + c * 4; up[a] = sh[c, 3]; up[a + 1] = sh[c, 1]; up[a + 2] = sh[c, 2]; up[a + 3] = sh[c, 0] - sh[c, 6];
                int b = at + 12 + c * 4; up[b] = sh[c, 4]; up[b + 1] = sh[c, 5]; up[b + 2] = sh[c, 6] * 3f; up[b + 3] = sh[c, 7];
            }
            int d = at + 24; up[d] = sh[0, 8]; up[d + 1] = sh[1, 8]; up[d + 2] = sh[2, 8]; up[d + 3] = 1f;
        }
        void Grow(int newCap)
        {
            if (cap > 0) brg.RemoveBatch(batch);
            buf?.Dispose(); cap = newCap;
            int bytes = Header + ShBytes + OccBytes + cap * (48 + 48 + 16 + 16);
            buf = new GraphicsBuffer(GraphicsBuffer.Target.Raw, bytes / 4, 4); up = new float[bytes / 4];
            int oO2W = Header + ShBytes + OccBytes, oW2O = oO2W + cap * 48, oBase = oW2O + cap * 48, oEm = oBase + cap * 16;
            var md = new NativeArray<MetadataValue>(6, Allocator.Temp);
            md[0] = new MetadataValue { NameID = O2W, Value = 0x80000000 | (uint)oO2W };
            md[1] = new MetadataValue { NameID = W2O, Value = 0x80000000 | (uint)oW2O };
            md[2] = new MetadataValue { NameID = BaseId, Value = 0x80000000 | (uint)oBase };
            md[3] = new MetadataValue { NameID = EmisId, Value = 0x80000000 | (uint)oEm };
            md[4] = new MetadataValue { NameID = ShId, Value = (uint)Header };                 // one value for every instance
            md[5] = new MetadataValue { NameID = OccId, Value = (uint)(Header + ShBytes) };
            batch = brg.AddBatch(md, buf.bufferHandle); md.Dispose();
        }

        JobHandle Cull(BatchRendererGroup rg, BatchCullingContext ctx, BatchCullingOutput output, IntPtr user)
        {
            int n = total; if (n == 0 || cap == 0) return default;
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
            o->drawRanges[0] = new BatchDrawRange
            {
                drawCommandsBegin = 0, drawCommandsCount = (uint)ng,
                filterSettings = new BatchFilterSettings { renderingLayerMask = 0xffffffff, layer = 0, motionMode = MotionVectorGenerationMode.Camera, shadowCastingMode = ShadowCastingMode.On, receiveShadows = true, staticShadowCaster = false, allDepthSorted = false }
            };
            for (int i = 0; i < n; i++) o->visibleInstances[i] = i;
            return default;
        }
    }
}
