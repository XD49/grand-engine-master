using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.World;
using UnityEngine;

namespace GE.Survival.Terrain
{
    // VALLEY-NET-1 stage B: the valley's land from the river net (ValleyShape.fromNet). Map metres are the net's (0..5000); the
    // spawn is still world (0, 0). What comes from where:
    //   the height   : the net's (10 m, smooth), the floor's relief on it (knolls, roll, terraces), each river's channel carved in
    //   the rivers   : every net line, resampled at 2 m and meandered on its own flat floor (amplitude and wavelength from the floor's
    //                  width; eased in at each end so the junctions hold); the water level falls along each line
    //   the pond     : the start pond, 60-120 m, drawn from its own outline (the hand-built pond's shape rule) on the river nearest the
    //                  net's start; the river runs through it
    //   other water  : the net's lakes (10 m outlines; far from the start)
    //   the frame    : the floor's edge, height and the way down from the nearest river point (sub-biomes, the wind, FloorAt)
    public sealed partial class ValleyMap
    {
        ValleyNet net;
        List<int> lineOf; float[] rLevel, rW, rSlope; Vector2[] rTan;
        public ValleyNet Net => net;
        float netBuildMs;

        void NetFrame()
        {
            float tn = Time.realtimeSinceStartup;
            net = new ValleyNet(Seed); var ns = net.S;
            netBuildMs = (Time.realtimeSinceStartup - tn) * 1000f;
            Cell = Mathf.Max(2f, S.mapCell); N = Mathf.Max(16, Mathf.RoundToInt(S.mapSize / Cell));
            regionalDeg = S.regionalWindDeg >= 0f ? S.regionalWindDeg : R(6) * 360f;

            // 0. the pond's place first: the net's river point nearest its start (the meander eases out round it, so the river runs
            // straight through the pond and meets its shore only at the two mouths)
            float prx = Mathf.Lerp(S.netPondLong.x, S.netPondLong.y, R(9)), pry = Mathf.Lerp(S.netPondShort.x, S.netPondShort.y, R(10));
            var st = new Vector2(net.StartX, net.StartZ); var pc0 = st; float bd = float.MaxValue;
            foreach (var ln in net.Rivers) for (int p = 0; p < ln.X.Count; p++) { float d = Sq(ln.X[p] - st.x) + Sq(ln.Z[p] - st.y); if (d < bd) { bd = d; pc0 = new Vector2(ln.X[p], ln.Z[p]); } }
            // 1. every line: resampled at 2 m, its level smoothed and falling downstream, meandered on its floor
            var all = new List<Vector2>(); var allLine = new List<int>(); var allLv = new List<float>(); var allW = new List<float>(); var allSl = new List<float>(); var allT = new List<Vector2>();
            int L = net.Rivers.Count; var LP = new Vector2[L][]; var LA = new float[L][]; var LV = new float[L][]; var LL = new float[L];
            for (int li = 0; li < L; li++)
            {
                var ln = net.Rivers[li]; int m = ln.X.Count; if (m < 2) continue;
                var s = new float[m]; for (int p = 1; p < m; p++) s[p] = s[p - 1] + Mathf.Sqrt(Sq(ln.X[p] - ln.X[p - 1]) + Sq(ln.Z[p] - ln.Z[p - 1]));
                float len = s[m - 1]; if (len < 4f) continue;
                int cnt = Mathf.Max(2, Mathf.RoundToInt(len / 2f) + 1); var P = new Vector2[cnt]; var A = new float[cnt]; var Hh = new float[cnt];
                int seg = 0;
                for (int q = 0; q < cnt; q++)
                {
                    float sq = len * q / (cnt - 1); while (seg < m - 2 && s[seg + 1] < sq) seg++;
                    float f = Mathf.Clamp01((sq - s[seg]) / Mathf.Max(1e-4f, s[seg + 1] - s[seg]));
                    P[q] = new Vector2(Mathf.Lerp(ln.X[seg], ln.X[seg + 1], f), Mathf.Lerp(ln.Z[seg], ln.Z[seg + 1], f));
                    A[q] = Mathf.Lerp(ln.Area[seg], ln.Area[seg + 1], f); Hh[q] = Mathf.Lerp(ln.H[seg], ln.H[seg + 1], f);
                }
                // the level: a running mean (+-20 m), then never rising downstream
                var lv = new float[cnt];
                for (int q = 0; q < cnt; q++) { int a = Mathf.Max(0, q - 10), b = Mathf.Min(cnt - 1, q + 10); float sum = 0f; for (int r = a; r <= b; r++) sum += Hh[r]; lv[q] = sum / (b - a + 1); }
                LP[li] = P; LA[li] = A; LV[li] = lv; LL[li] = len;
            }
            // a side river ends at the level the river it joins starts at (else the two channels meet at a step); then never rising
            var startLv = new Dictionary<int, float>();
            for (int li = 0; li < L; li++) if (LV[li] != null && net.Rivers[li].From >= 0 && !startLv.ContainsKey(net.Rivers[li].From)) startLv[net.Rivers[li].From] = LV[li][0];
            for (int li = 0; li < L; li++)
            {
                var lv = LV[li]; if (lv == null) continue; int to = net.Rivers[li].To; int cnt = lv.Length; float len = LL[li];
                if (to >= 0 && startLv.TryGetValue(to, out float target)) { float dl = target - lv[cnt - 1]; for (int q = 0; q < cnt; q++) lv[q] += dl * Smooth(len - 80f, len, len * q / (cnt - 1)); }
                for (int q = 1; q < cnt; q++) lv[q] = Mathf.Min(lv[q], lv[q - 1]);
            }
            for (int li = 0; li < L; li++)
            {
                var P = LP[li]; if (P == null) continue; var A = LA[li]; var lv = LV[li]; float len = LL[li]; int cnt = P.Length;
                // the meander: a sideways wave on the line, its wavelength and size from the flat floor, eased in at the ends, small where steep
                float phase = R(700 + li) * 6.283f, c2 = R(800 + li) * 6.283f; var outP = new Vector2[cnt]; var flat = new float[cnt];
                for (int q = 0; q < cnt; q++)
                {
                    int a = Mathf.Max(0, q - 3), b = Mathf.Min(cnt - 1, q + 3); var tg = (P[b] - P[a]).normalized; var nrm = new Vector2(-tg.y, tg.x);
                    float fl = ns.floorK * Mathf.Sqrt(Mathf.Sqrt(Mathf.Max(A[q], 1f))) * ns.flatShare; flat[q] = fl;
                    float wave = Mathf.Clamp(S.netMeanderWave * fl, S.netMeanderWaveM.x, S.netMeanderWaveM.y);
                    float sq = len * q / (cnt - 1), env = Smooth(0f, S.netMeanderEndsM, sq) * Smooth(0f, S.netMeanderEndsM, len - sq) * Smooth(prx + 10f, prx + 90f, (P[q] - pc0).magnitude);
                    int ga = Mathf.Max(0, q - 5), gb = Mathf.Min(cnt - 1, q + 5); float grad = (lv[ga] - lv[gb]) / Mathf.Max(2f, (gb - ga) * 2f);
                    float calm = 0.2f + 0.8f * Smooth(0.05f, 0.01f, grad);
                    float amp = S.netMeanderShare * fl * (0.6f + 0.4f * Mathf.Clamp01(Noise.Fbm(Seed + 133, P[q].x, P[q].y, 1f / 400f, 2) * 1.5f + 0.5f)) * env * calm;
                    outP[q] = P[q] + nrm * amp * (Mathf.Sin(phase) + 0.25f * Mathf.Sin(2f * phase + c2));
                    phase += 6.283f * 2f / wave * (1f + 0.35f * Noise.Fbm(Seed + 131, P[q].x, P[q].y, 1f / 300f, 2) * 2.5f);
                }
                for (int q = 0; q < cnt; q++)
                {
                    int a = Mathf.Max(0, q - 2), b = Mathf.Min(cnt - 1, q + 2); var tg = (outP[b] - outP[a]); tg = tg.sqrMagnitude > 1e-6f ? tg.normalized : Vector2.right;
                    int ga = Mathf.Max(0, q - 5), gb = Mathf.Min(cnt - 1, q + 5);
                    all.Add(outP[q]); allLine.Add(li); allLv.Add(lv[q]); allW.Add(flat[q]); allT.Add(tg); allSl.Add((lv[ga] - lv[gb]) / Mathf.Max(2f, (gb - ga) * 2f));
                }
            }
            // 2. the pond's place: the river point nearest the net's start; the map round it
            int kp = 0; bd = float.MaxValue;
            for (int k = 0; k < all.Count; k++) { float d = (all[k] - pc0).sqrMagnitude; if (d < bd) { bd = d; kp = k; } }
            var pc = all.Count > 0 ? all[kp] : st; o = pc - new Vector2(N * Cell * 0.5f, N * Cell * 0.5f);
            // up the valley: against the flow over +-30 m (the net's line steps by 45 degrees between its 10 m cells)
            if (all.Count > 1) { int a = kp, b = kp; while (a > 0 && allLine[a - 1] == allLine[kp] && kp - a < 15) a--; while (b < all.Count - 1 && allLine[b + 1] == allLine[kp] && b - kp < 15) b++; var dv = all[a] - all[b]; Up = dv.sqrMagnitude > 1e-4f ? dv.normalized : Vector2.up; } else Up = Vector2.up;
            // 3. the rivers inside the map (a new line wherever one leaves and comes back)
            var rl = new List<Vector2>(); lineOf = new List<int>(); var lvl = new List<float>(); var wl = new List<float>(); var sl = new List<float>(); var tl = new List<Vector2>();
            float lo = 2f * Cell, hi = (N - 2) * Cell; int segId = 0, lastLine = -1; bool wasIn = false;
            for (int k = 0; k < all.Count; k++)
            {
                var p = all[k] - o; bool inside = p.x > lo && p.y > lo && p.x < hi && p.y < hi;
                if (allLine[k] != lastLine) { lastLine = allLine[k]; wasIn = false; }
                if (!inside) { wasIn = false; continue; }
                if (!wasIn) segId++; wasIn = true;
                rl.Add(all[k]); lineOf.Add(segId); lvl.Add(allLv[k]); wl.Add(allW[k]); sl.Add(allSl[k]); tl.Add(allT[k]);
            }
            river = rl.ToArray(); rLevel = lvl.ToArray(); rW = wl.ToArray(); rSlope = sl.ToArray(); rTan = tl.ToArray();
            nearRiver = Nearest(river, out dRiverC);
            nearCreek = Nearest(new Vector2[0], out dCreekC);
            int kr = 0; bd = float.MaxValue; for (int k = 0; k < river.Length; k++) { float d = (river[k] - pc).sqrMagnitude; if (d < bd) { bd = d; kr = k; } }

            // 4. the start pond on that river: its outline its own (any resolution), long along the valley, the river through it
            float prot = Mathf.Atan2(Up.y, Up.x) + (R(11) * 2f - 1f) * 0.1f;
            pcM = pc; clearR = Mathf.Max(prx, pry) + 40f;
            var pond = new Water { Kind = WaterKind.Pond, C = pc, Rx = prx, Ry = pry, Rot = prot, Depth = S.pondDepth, Bank = S.bankM, Ice = S.pondIce };
            pond.Level = river.Length > 0 ? rLevel[kr] - S.channelDepth + S.riverDepth : net.HeightAt(pc.x, pc.y) - S.pondBelowFloor; pondLevel = pond.Level;
            // its bank reaches past it along the long axis (q is in short-axis units)
            Boxed(pond, Mathf.Max(prx, pry) * (1f + S.pondEdgeWobble) * (1f + (S.bankM + 4f) / Mathf.Min(prx, pry))); waters.Add(pond);
            NetLakes();
            // where moving water enters or leaves a still body: thin ice, open at the mouth
            foreach (var w in waters)
                for (int k = 0; k + 1 < river.Length; k++) if (!RiverBreak(k) && (Shape(w, river[k], out _) > 0.02f) != (Shape(w, river[k + 1], out _) > 0.02f)) mouths.Add(river[k]);

            // 5. the spawn: on the pond's shore, the first bearing 40 m clear of every river (the hand-built rule)
            Vector2 spot = pc; float spotD = -1f;
            for (int a = 0; a < 16; a++)
            {
                float ang0 = prot + 1.9f + (a % 2 == 0 ? 1f : -1f) * ((a + 1) / 2) * (Mathf.PI / 8f);
                var sdir = new Vector2(Mathf.Cos(ang0), Mathf.Sin(ang0)); float shore = 1f;
                while (shore < 3f * Mathf.Max(prx, pry)) { Shape(pond, pc + sdir * shore, out float sq); if (sq >= 1f) break; shore += 0.5f; }
                var cand = pc + sdir * (shore + S.spawnFromShore); float dr = DistRiver(cand.x, cand.y);
                if (dr > spotD) { spotD = dr; spot = cand; }
                if (dr >= 40f) break;
            }
            SpawnM = spot; PondCentre = pc - SpawnM; Beaver = new Vector2(float.NaN, float.NaN);
            var away = (SpawnM - pc).normalized; float ang = Mathf.Atan2(away.y, away.x) + (R(12) * 2f - 1f) * 0.9f;
            firstM = SpawnM + S.subs.firstIslandM * new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)); FirstIsland = firstM - SpawnM;
        }

        // the net's lakes as water bodies (inside the map; each a connected patch of the net's water). The one under the start pond
        // (the net makes one there) is filled to its surface instead: the start pond is the only water there
        void NetLakes()
        {
            int n = net.N; float c = net.Cell; var lab = new int[n * n]; var stack = new Stack<int>(); int id = 0; var cellsOf = new List<int>();
            float x0 = o.x, z0 = o.y, x1 = o.x + N * Cell, z1 = o.y + N * Cell;
            for (int s0 = 0; s0 < n * n; s0++)
            {
                if (lab[s0] != 0 || net.Water[s0] <= S.netLakeMinDepth) continue;
                id++; lab[s0] = id; stack.Push(s0); cellsOf.Clear(); float nearPond = float.MaxValue; float lv = float.MinValue, dp = 0f, bx0 = float.MaxValue, bz0 = float.MaxValue, bx1 = float.MinValue, bz1 = float.MinValue, sx = 0f, sz = 0f; int cells = 0;
                while (stack.Count > 0)
                {
                    int i = stack.Pop(), ix = i % n, iz = i / n; float x = (ix + 0.5f) * c, z = (iz + 0.5f) * c;
                    cellsOf.Add(i); nearPond = Mathf.Min(nearPond, (new Vector2(x, z) - pcM).magnitude);
                    lv = Mathf.Max(lv, net.H[i] + net.Water[i]); dp = Mathf.Max(dp, net.Water[i]); cells++; sx += x; sz += z;
                    bx0 = Mathf.Min(bx0, x); bz0 = Mathf.Min(bz0, z); bx1 = Mathf.Max(bx1, x); bz1 = Mathf.Max(bz1, z);
                    if (ix > 0) Visit(i - 1); if (ix < n - 1) Visit(i + 1); if (iz > 0) Visit(i - n); if (iz < n - 1) Visit(i + n);
                }
                if (nearPond < clearR) { foreach (int i in cellsOf) { net.H[i] = lv; net.Water[i] = 0f; } continue; }
                if (bx1 < x0 || bz1 < z0 || bx0 > x1 || bz0 > z1 || cells < 2) continue;
                var w = new Water { Kind = WaterKind.NetLake, C = new Vector2(sx / cells, sz / cells), Level = lv, Depth = dp, Bank = 0f, Ice = S.pondIce, Rx = 0.5f * (bx1 - bx0) + c, Ry = 0.5f * (bz1 - bz0) + c };
                w.Box = new Rect(bx0 - c, bz0 - c, bx1 - bx0 + 2f * c, bz1 - bz0 + 2f * c); waters.Add(w);
            }
            void Visit(int j) { if (lab[j] == 0 && net.Water[j] > S.netLakeMinDepth) { lab[j] = id; stack.Push(j); } }
        }
        // a net lake's depth share at m: its own water there (the net's surface, so a neighbour's water does not count)
        float NetLakeShape(Water w, Vector2 m, out float q)
        {
            float wa = net.WaterAt(m.x, m.y); q = 2f;
            if (wa <= 0.02f || Mathf.Abs(net.HeightAt(m.x, m.y) + wa - w.Level) > 0.5f) return 0f;
            float f = Mathf.Clamp01(wa / Mathf.Max(0.1f, w.Depth)); q = 1f - f; return f;
        }

        // the nearest river point (k, -1 outside the map) and the distance to its line, m
        void NetNearest(float x, float z, out int k, out float d)
        {
            k = -1; d = 1e9f; if (nearRiver == null || river.Length < 2) return;
            float fi = (x - o.x) / Cell - 0.5f, fj = (z - o.y) / Cell - 0.5f; int i = Mathf.FloorToInt(fi), j = Mathf.FloorToInt(fj);
            if (i < 0 || j < 0 || i >= N - 1 || j >= N - 1) return;
            int n = j * N + i; int k0 = nearRiver[n], k1 = nearRiver[n + 1], k2 = nearRiver[n + N], k3 = nearRiver[n + N + 1];
            if (k0 < 0 || k1 < 0 || k2 < 0 || k3 < 0) return;
            // far from it: the cells' distances eased between (smooth; the carve's banks would step at each 4 m cell otherwise)
            float fx = fi - i, fz = fj - j, d0 = dRiverC[n], d1 = dRiverC[n + 1], d2 = dRiverC[n + N], d3 = dRiverC[n + N + 1];
            float bil = Mathf.Lerp(Mathf.Lerp(d0, d1, fx), Mathf.Lerp(d2, d3, fx), fz);
            k = d0 <= d1 && d0 <= d2 && d0 <= d3 ? k0 : d1 <= d2 && d1 <= d3 ? k1 : d2 <= d3 ? k2 : k3;
            if (bil >= NearExactM) { d = bil; return; }
            // near it: the exact distance to the line's segments round the corners' points (each corner once), eased into the far rule
            var p = new Vector2(x, z); float ex = 1e9f; int ek = k;
            Seg(k0); if (k1 != k0) Seg(k1); if (k2 != k0 && k2 != k1) Seg(k2); if (k3 != k0 && k3 != k1 && k3 != k2) Seg(k3);
            k = ek; d = bil <= NearExactM - 15f ? ex : Mathf.Lerp(ex, bil, (bil - (NearExactM - 15f)) / 15f);
            void Seg(int kk)
            {
                int a = Mathf.Max(0, kk - 8), b = Mathf.Min(river.Length - 1, kk + 8);
                for (int s = a; s < b; s++)
                {
                    if (lineOf[s] != lineOf[s + 1]) continue;
                    var ab = river[s + 1] - river[s]; float l = ab.sqrMagnitude, t = l > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - river[s], ab) / l) : 0f;
                    float dd = (p - (river[s] + ab * t)).magnitude; if (dd < ex) { ex = dd; ek = t < 0.5f ? s : s + 1; }
                }
            }
        }
        const float NearExactM = 45f;
        float NetFrameAt(Vector2 m, out float inside, out float floorH)
        {
            NetNearest(m.x, m.y, out int k, out float dr);
            if (k < 0) { floorH = net.HeightAt(m.x, m.y); inside = 0f; return 0f; }
            inside = rW[k] - dr; floorH = rLevel[k]; return Mathf.Max(-inside, 0f);
        }
        // the ground: the net's height, the floor's relief, the channel
        float NetCarved(float x, float z)
        {
            float h = net.HeightAt(x, z);
            NetNearest(x, z, out int k, out float dr); if (k < 0) return h;
            h += NetRelief(new Vector2(x, z), k, dr, Mathf.Max(dr - rW[k], 0f));
            if (dr < S.carveWithin) h = Mathf.Min(h, rLevel[k] - S.channelDepth + S.bankRise * Mathf.Pow(Mathf.Max(dr - S.channelFlatM, 0f), S.bankPower));
            return h;
        }
        // the floor's relief (raised only): knolls, rolling, a terrace on each side of the river in patches; none by the pond, fading up
        // the walls and into the net's lakes
        float NetRelief(Vector2 m, int k, float dr, float t)
        {
            float clear = Smooth(clearR, clearR + S.reliefClearM, (m - pcM).magnitude) * Smooth(60f, 0f, t);
            if (clear <= 0.001f) return 0f;
            float lake = net.WaterAt(m.x, m.y); if (lake > 0f) clear *= Smooth(0.3f, 0f, lake); if (clear <= 0.001f) return 0f;
            float n = Noise.Fbm(Seed + 21, m.x, m.y, 1f / Mathf.Max(10f, S.knollSizeM), 2) * 1.5f + 0.5f;
            float kn = S.knollM * Sq(Mathf.Max(0f, n - (1f - S.knollShare)) / Mathf.Max(0.05f, S.knollShare));
            var off = m - river[k]; int rs = rTan[k].x * off.y - rTan[k].y * off.x > 0f ? 0 : 20;
            float edge = Mathf.Lerp(S.terraceFromRiverM.x, S.terraceFromRiverM.y, Mathf.Clamp01(Noise.Fbm(Seed + 69 + rs, m.x, m.y, 1f / 220f, 2) * 1.5f + 0.5f)) + 25f * Noise.Fbm(Seed + 25, m.x, m.y, 1f / 60f, 2);
            float ter = S.terraceM * Smooth(-0.1f, 0.35f, Noise.Fbm(Seed + 70 + rs, m.x, m.y, 1f / 180f, 2) * 2.5f) * Smooth(edge - S.terraceRiserM * 0.5f, edge + S.terraceRiserM * 0.5f, dr);
            float roll = S.rollM * Mathf.Pow(Mathf.Clamp01(Noise.Fbm(Seed + 23, m.x, m.y, 1f / Mathf.Max(20f, S.rollSizeM), 3) * 1.5f + 0.5f), 1.5f);
            return (kn + ter + roll) * clear;
        }
        float NetRiverLevel(Vector2 m, ref float depthShare, ref float iceM, ref float snowShare)
        {
            NetNearest(m.x, m.y, out int k, out float dr);
            if (k < 0 || dr >= S.channelFlatM + 6f) return GroundData.NoWater;
            depthShare = 1f;
            bool open = rSlope[k] >= S.riverOpenSlope || Mathf.Clamp01(Noise.Fbm(Seed + 101, river[k].x, river[k].y, 1f / Mathf.Max(5f, S.riffleSizeM), 2) * 1.5f + 0.5f) > 1f - S.riffleShare;
            if (S.riverIce && !open) { iceM = S.riverIceThickness * MouthShare(m); snowShare = IceSnow(m, 0.5f, iceM); }
            return rLevel[k] - S.channelDepth + S.riverDepth;
        }
        float NetShoreLevel(Vector2 m)
        {
            NetNearest(m.x, m.y, out int k, out float dr);
            return k >= 0 && dr < S.channelFlatM + 20f ? rLevel[k] - S.channelDepth + S.riverDepth : GroundData.NoWater;
        }
        Vector2 NetDown(Vector2 m) { NetNearest(m.x, m.y, out int k, out _); return k >= 0 ? rTan[k] : -Up; }
        SubBiome NetSubFar(Vector2 m)
        {
            float gx = net.HeightAt(m.x + 5f, m.y) - net.HeightAt(m.x - 5f, m.y), gz = net.HeightAt(m.x, m.y + 5f) - net.HeightAt(m.x, m.y - 5f);
            float deg = Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz) / 10f) * Mathf.Rad2Deg;
            return deg > S.subs.sideFromDeg ? SubBiome.Side : SubBiome.Burned;
        }
        // VALLEY-NET-1 stage B stills (world metres): the nearest 3- or 4-way junction past 60 m, and the nearest hanging step (a river
        // falling 12 m or more in 50 m) with the steepest ground on its bed (walkable there or not)
        public bool NetJunctionNear(out Vector2 at, out int arms)
        {
            at = default; arms = 0; if (net == null) return false; float bd = float.MaxValue; var lo = o - SpawnM; float span = N * Cell;
            foreach (var jn in net.Junctions)
            {
                if (!jn.Major || jn.Arms < 3) continue; var p = new Vector2(jn.X, jn.Z) - SpawnM;
                if (p.x < lo.x + 100f || p.y < lo.y + 100f || p.x > lo.x + span - 100f || p.y > lo.y + span - 100f) continue;
                float d = p.sqrMagnitude; if (d < 3600f || d >= bd) continue; bd = d; at = p; arms = jn.Arms;
            }
            return bd < float.MaxValue;
        }
        public bool NetStepNear(out Vector2 top, out Vector2 foot, out float drop, out float steepDeg)
        {
            top = foot = default; drop = 0f; steepDeg = 0f; if (net == null) return false; float best = float.MaxValue; int kb = -1;
            for (int k = 0; k + 25 < river.Length; k++)
            {
                if (lineOf[k] != lineOf[k + 25]) continue; float dd = rLevel[k] - rLevel[k + 25]; if (dd < 12f) continue;
                float dist = (river[k] - SpawnM).sqrMagnitude; if (dist < best) { best = dist; kb = k; drop = dd; }
            }
            if (kb < 0) return false;
            top = river[kb] - SpawnM; foot = river[kb + 25] - SpawnM;
            for (int k = kb; k < kb + 25; k++) { float a = HeightM(river[k].x, river[k].y), b = HeightM(river[k + 1].x, river[k + 1].y); steepDeg = Mathf.Max(steepDeg, Mathf.Atan(Mathf.Abs(a - b) / Mathf.Max(0.1f, (river[k + 1] - river[k]).magnitude)) * Mathf.Rad2Deg); }
            return true;
        }
        public string NetDescribe() => net == null ? "hand-built valley" :
            $"net seed {Seed} (used {net.UsedSeed}, tries {net.Tries}): built {netBuildMs:0} ms, {net.Rivers.Count} lines, {river.Length} river points in the map, {waters.Count - 1} net lakes in the map, pond {waters[0].Rx * 2f:0} x {waters[0].Ry * 2f:0} m, {mouths.Count} mouths";
    }
}
