using System;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace GE.Survival.Terrain
{
    // LAND-12K-1: the river cutting of ValleyNet as compiled jobs: the same steps in the same order as ValleyNet's own C# (Route, stream power,
    // SlopeLimit), every float step rounded, strict floats. The C# stays: it runs outside Unity and off the main thread, and the gate checks both make one land
    public static class NetJobs
    {
        public static bool On = true; // off: ValleyNet's own C# (the gate's comparison)
        static int mainThread;
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)] static void Main1() => mainThread = System.Threading.Thread.CurrentThread.ManagedThreadId;
#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod] static void Main2() => Main1();
#endif
        public static bool Can => On && mainThread != 0 && System.Threading.Thread.CurrentThread.ManagedThreadId == mainThread;

        // steps = 0: the routing once. Else: steps x (routing, stream power, slope limit, the giant's ceiling)
        public static void Cut(int n, float cell, int outlet, int steps, float stt, float k, float maxSlope, float[] h, float[] hf, float[] area, int[] recv, int[] order,
            float[] jit, bool[] sea, bool[] off, float[] kf, float[] upl, float[] cap, float[] top)
        {
            int n2 = n * n; const Allocator J = Allocator.TempJob;
            var c = new Net { N = n, Cell = cell, Outlet = outlet, HasSea = sea != null, HasOff = off != null };
            NativeArray<float> none = new NativeArray<float>(1, J), H = new NativeArray<float>(h, J), HF = new NativeArray<float>(n2, J), A = new NativeArray<float>(n2, J), Jit = new NativeArray<float>(jit, J);
            NativeArray<float> Kf = steps > 0 ? new NativeArray<float>(kf, J) : none, Up = steps > 0 ? new NativeArray<float>(upl, J) : none;
            NativeArray<float> Cap = steps > 0 && cap != null ? new NativeArray<float>(cap, J) : none, Top = steps > 0 && top != null ? new NativeArray<float>(top, J) : none;
            NativeArray<int> R = new NativeArray<int>(recv, J), O = new NativeArray<int>(order, J);
            NativeArray<byte> F = new NativeArray<byte>(n2, J), D = new NativeArray<byte>(n2, J); var Hp = new NativeArray<ulong>(n2 + 1, J);
            for (int i = 0; i < n2; i++) F[i] = (byte)((sea != null && sea[i] ? 1 : 0) | (off != null && off[i] ? 2 : 0));
            try
            {
                JobHandle w = default;
                for (int s = 0; s < Math.Max(1, steps); s++)
                {
                    w = new Flood { C = c, H = H, Hf = HF, Order = O, Flag = F, Done = D, Heap = Hp }.Schedule(w);
                    w = new Down { C = c, Hf = HF, Jit = Jit, Flag = F, Recv = R }.Schedule(n, 16, w);
                    w = new Sum { C = c, Area = A, Recv = R, Order = O }.Schedule(w);
                    if (steps > 0) w = new Wear { C = c, K = k, Stt = stt, MaxSlope = maxSlope, HasCap = cap != null, HasTop = top != null, H = H, Hf = HF, Area = A, Recv = R, Order = O, Flag = F, Kf = Kf, Upl = Up, Cap = Cap, Top = Top }.Schedule(w);
                }
                w.Complete();
                H.CopyTo(h); HF.CopyTo(hf); A.CopyTo(area); R.CopyTo(recv); O.CopyTo(order);
            }
            finally
            {
                H.Dispose(); HF.Dispose(); A.Dispose(); Jit.Dispose(); R.Dispose(); O.Dispose(); F.Dispose(); D.Dispose(); Hp.Dispose();
                if (steps > 0) { Kf.Dispose(); Up.Dispose(); if (cap != null) Cap.Dispose(); if (top != null) Top.Dispose(); }
                none.Dispose();
            }
        }

        struct Net
        {
            public int N, Outlet; public float Cell; public bool HasSea, HasOff;
            // the 8 neighbours, in ValleyNet's order
            public static int Dx(int d) { switch (d) { case 0: return 1; case 1: return -1; case 2: return 0; case 3: return 0; case 4: return 1; case 5: return 1; case 6: return -1; default: return -1; } }
            public static int Dz(int d) { switch (d) { case 0: return 0; case 1: return 0; case 2: return 1; case 3: return -1; case 4: return 1; case 5: return -1; case 6: return 1; default: return -1; } }
            public static float Dl(int d) => d < 4 ? 1f : 1.41421356f;
            public bool Out(int i, byte f) => i == Outlet || f != 0;
        }

        // hollows filled from the outlet and the sea, lowest first
        [BurstCompile(FloatMode = FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
        struct Flood : IJob
        {
            public Net C; [ReadOnly] public NativeArray<float> H; public NativeArray<float> Hf; public NativeArray<int> Order; [ReadOnly] public NativeArray<byte> Flag; public NativeArray<byte> Done; public NativeArray<ulong> Heap;
            int count;
            static ulong Key(float h, int v)
            {
                uint b = Unity.Mathematics.math.asuint(h == 0f ? 0f : h); // -0 and 0 are one height
                uint u = (b & 0x80000000u) != 0 ? ~b : b | 0x80000000u; return ((ulong)u << 32) | (uint)v;
            }
            void Push(float key, int val)
            {
                ulong k = Key(key, val); int i = count++;
                while (i > 0) { int p = (i - 1) >> 2; ulong pk = Heap[p]; if (k >= pk) break; Heap[i] = pk; i = p; }
                Heap[i] = k;
            }
            int Pop()
            {
                int top = (int)(uint)Heap[0], n = --count; if (n == 0) return top;
                ulong k = Heap[n]; int i = 0;
                while (true)
                {
                    int c = 4 * i + 1; if (c >= n) break; ulong m = Heap[c]; int mi = c, e = c + 4 < n ? c + 4 : n;
                    for (int j = c + 1; j < e; j++) { ulong t = Heap[j]; if (t < m) { m = t; mi = j; } }
                    if (m >= k) break; Heap[i] = m; i = mi;
                }
                Heap[i] = k; return top;
            }
            public void Execute()
            {
                int N = C.N, n2 = N * N, k = 0; count = 0; for (int i = 0; i < n2; i++) Done[i] = 0;
                Hf[C.Outlet] = H[C.Outlet]; Push(Hf[C.Outlet], C.Outlet); Done[C.Outlet] = 1;
                if (C.HasSea) for (int i = 0; i < n2; i++) if ((Flag[i] & 1) != 0 && Done[i] == 0) { Hf[i] = H[i]; Push(Hf[i], i); Done[i] = 1; }
                while (count > 0)
                {
                    int i = Pop(); Order[k++] = i; int x = i % N, z = i / N; float lim = (float)(Hf[i] + 1e-3f);
                    for (int d = 0; d < 8; d++)
                    {
                        int nx = x + Net.Dx(d), nz = z + Net.Dz(d); if (nx < 0 || nz < 0 || nx >= N || nz >= N) continue;
                        int j = nz * N + nx; if (Done[j] != 0 || (Flag[j] & 2) != 0) continue; Done[j] = 1;
                        float hj = H[j]; Hf[j] = hj > lim ? hj : lim; Push(Hf[j], j);
                    }
                }
                if (C.HasOff) for (int i = 0; i < n2; i++) if ((Flag[i] & 2) != 0) { Hf[i] = H[i]; Order[k++] = i; }
            }
        }

        // the steepest way down from each cell (a row a time, any core)
        [BurstCompile(FloatMode = FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
        struct Down : IJobParallelFor
        {
            public Net C; [ReadOnly] public NativeArray<float> Hf, Jit; [ReadOnly] public NativeArray<byte> Flag; [NativeDisableParallelForRestriction, WriteOnly] public NativeArray<int> Recv;
            public void Execute(int z)
            {
                int N = C.N;
                for (int x = 0; x < N; x++)
                {
                    int i = z * N + x; if (C.Out(i, Flag[i])) { Recv[i] = i; continue; }
                    int best = -1; float bs = 0f;
                    for (int d = 0; d < 8; d++)
                    {
                        int nx = x + Net.Dx(d), nz = z + Net.Dz(d); if (nx < 0 || nz < 0 || nx >= N || nz >= N) continue;
                        int j = nz * N + nx; if ((Flag[j] & 2) != 0) continue; float s = (float)((float)((float)(Hf[i] - Hf[j]) / Net.Dl(d)) * Jit[i * 8 + d]);
                        if (s > bs) { bs = s; best = j; }
                    }
                    Recv[i] = best;
                }
            }
        }

        // the drained area, summed down the flow
        [BurstCompile(FloatMode = FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
        struct Sum : IJob
        {
            public Net C; public NativeArray<float> Area; [ReadOnly] public NativeArray<int> Recv, Order;
            public void Execute()
            {
                int n2 = C.N * C.N; float a0 = (float)(C.Cell * C.Cell); for (int i = 0; i < n2; i++) Area[i] = a0;
                for (int q = n2 - 1; q > 0; q--) { int i = Order[q], r = Recv[i]; if (r == i) continue; Area[r] = (float)(Area[r] + Area[i]); }
            }
        }

        // stream power in flow order, then the hillside limit, then the giant's ceiling
        [BurstCompile(FloatMode = FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
        struct Wear : IJob
        {
            public Net C; public float K, Stt, MaxSlope; public bool HasCap, HasTop; public NativeArray<float> H; [ReadOnly] public NativeArray<float> Hf, Area, Kf, Upl, Cap, Top; [ReadOnly] public NativeArray<int> Recv, Order; [ReadOnly] public NativeArray<byte> Flag;
            public void Execute()
            {
                int N = C.N, n2 = N * N;
                for (int k = 0; k < n2; k++)
                {
                    int i = Order[k]; if (C.Out(i, Flag[i])) { H[i] = 0f; continue; }
                    int r = Recv[i], dx = i % N - r % N, dz = i / N - r / N; float L = (float)((dx != 0 && dz != 0 ? 1.41421356f : 1f) * C.Cell);
                    float Fk = (float)((float)((float)((float)(K * Kf[i]) * Stt) * Unity.Mathematics.math.sqrt(Area[i])) / L);
                    H[i] = (float)((float)((float)(Hf[i] + (float)(Upl[i] * Stt)) + (float)(Fk * H[r])) / (float)(1f + Fk));
                }
                float sm = (float)(MaxSlope * C.Cell);
                for (int k = 0; k < n2; k++)
                {
                    int i = Order[k], x = i % N, z = i / N; float h = H[i], smi = HasCap ? Cap[i] : sm;
                    for (int d = 0; d < 8; d++)
                    {
                        int nx = x + Net.Dx(d), nz = z + Net.Dz(d); if (nx < 0 || nz < 0 || nx >= N || nz >= N) continue;
                        int j = nz * N + nx; if ((Flag[j] & 2) != 0) continue; float lim = (float)(H[j] + (float)(smi * Net.Dl(d))); if (h > lim) h = lim;
                    }
                    H[i] = h;
                }
                if (HasTop) for (int i = 0; i < n2; i++) if (H[i] > Top[i]) H[i] = Top[i];
            }
        }
    }
}
