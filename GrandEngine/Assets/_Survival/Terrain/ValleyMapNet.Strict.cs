#if LAND_STRICT // LAND-12K-HARD-1: MADE BY tools/land-strict FROM ValleyMapNet.cs - do not edit. Every float step is rounded to float.
using System.Collections.Generic;
using System.Threading.Tasks;
using GE.Survival.Core;
using GE.Survival.World;
using UnityEngine;

namespace GE.Survival.Terrain
{
    // VALLEY-NET-1 stage B/B2: the valley's land from the river net (ValleyShape.fromNet). Map metres are the net's (0..5000); the
    // spawn is still world (0, 0). What comes from where:
    //   the height   : the net's (10 m, smooth), the floor's relief on it (knolls, roll, terraces), each line's channel carved in
    //   the lines    : every net line, resampled at 2 m. B2: each is a kind by its place in the tree and what it drains: its valley's
    //                  main line draining netRiverArea or more is the river; a line draining netCreekArea or more, on the main line or
    //                  one step off it, is a creek (2-4 m); the rest are dry ravines. The river and creeks meander on their floors
    //                  (eased in at each end so the junctions hold); the water level falls along each line, never above the ground
    //   the pond     : the start pond, 60-120 m, drawn from its own outline: on a creek, netPondFromRiverM clear of the river, or
    //                  (no such creek near) a cut-off beside the river
    //   other water  : the net's lakes (their 10 m mask smoothed), oxbows outside the river's bends, a beaver pond where a creek
    //                  comes down to the floor
    //   the frame    : the floor's edge, height and the way down from the nearest line point (sub-biomes, the wind, FloorAt)
    public sealed partial class ValleyMap
    {
        ValleyNet net;
        List<int> lineOf; float[] rLevel, rW, rSlope, rHalf, rCarve, rWet, rRav; byte[] rKind; Vector2[] rTan;
        // RAPIDS-1 (director 12-15 "Yes, rapids"): a stretch steeper than netDrySlope stays wet: narrower and shallower (rNarrow),
        // open water, never frozen (rRapid). A stretch that drops RapidsFallDropM within RapidsFallRunM somewhere is a fall: dry
        // as before (falls are not built)
        bool[] rFall, rRapid; float[] rNarrow;
        const float SheetFromSlope = 0.05f; // (guess) RAPIDS-1: steeper than this the water follows the bed
        const float RapidsFallDropM = 3f, RapidsFallRunM = 10f;
        const float RapidsNarrowMin = 0.5f, RapidsFullSlope = 0.3f; // (guesses) the share of the width and depth left at RapidsFullSlope and steeper
        float WetReach(int k) => (float)(((float)(rHalf[k] + Mathf.Min(6f, rHalf[k]))) * rNarrow[k]);
        void Rapids()
        {
            int n = river.Length; rFall = new bool[n]; rRapid = new bool[n]; rNarrow = new float[n]; for (int k = 0; k < n; k++) rNarrow[k] = 1f;
            int i = 0;
            while (i < n)
            {
                if (rSlope[i] < S.netDrySlope) { i++; continue; }
                int a = i; while (i < n && rSlope[i] >= S.netDrySlope) { bool brk = i + 1 < n && lineOf[i] != lineOf[i + 1]; i++; if (brk) break; }
                int b = i - 1; bool fall = false;
                for (int p = a; p <= b && !fall; p++) { float run = 0f; int q = p; while (q < b && run < RapidsFallRunM) { run = (float)(run+(SM.Mag((river[q + 1] - river[q])))); q++; } if ((float)(rLevel[p] - rLevel[q]) >= RapidsFallDropM) fall = true; }
                for (int p = a; p <= b; p++)
                {
                    if (fall) { rFall[p] = true; continue; }
                    if (rWet[p] <= 0.05f || rRav[p] >= 0.5f) continue; // no water on it anyway (a dry line, a ravine)
                    rRapid[p] = true; rNarrow[p] = SM.Lerp(1f, RapidsNarrowMin, SM.InverseLerp(S.netDrySlope, RapidsFullSlope, rSlope[p])); rWet[p] = (float)(rWet[p]*(rNarrow[p]));
                }
            }
        }
        float[] dMainC; Vector2[] mainPts;
        public ValleyNet Net => net;
        float netBuildMs; bool pondOnCreek; float reliefR; float spawnFromMain; int[] lineOrder;

        [System.Serializable] sealed class NetPaste { public ValleyNetSettings net = new ValleyNetSettings(); }
        // MOUNTAIN-1: the tuner page's block ({"seed", "walkCapDeg", "net": {...}}) or just its net part; missing numbers keep their defaults
        public static ValleyNetSettings NetSettingsOf(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new ValleyNetSettings();
            try
            {
                if (json.Contains("\"net\"")) { var p = new NetPaste(); JsonUtility.FromJsonOverwrite(json, p); return p.net ?? new ValleyNetSettings(); }
                var s = new ValleyNetSettings(); JsonUtility.FromJsonOverwrite(json, s); return s;
            }
            catch (System.Exception e) { Debug.LogWarning($"VNET: the pasted numbers could not be read ({e.Message}); built-in numbers used"); return new ValleyNetSettings(); }
        }

        void NetFrame()
        {
            float tn = Time.realtimeSinceStartup;
            net = new ValleyNet(Seed, S.land12k ? Land12k.Net(Seed) : NetSettingsOf(S.netJson)); var ns = net.S;
            netBuildMs = (float)(((float)(Time.realtimeSinceStartup - tn)) * 1000f);
            NetFillLakes();
            Cell = Mathf.Max(2f, S.mapCell); N = Mathf.Max(16, Mathf.RoundToInt((float)((S.land12k ? S.land12kMapM : S.mapSize) / Cell)));
            regionalDeg = S.regionalWindDeg >= 0f ? S.regionalWindDeg : (float)(R(6) * 360f);
            float prx = SM.Lerp(S.netPondLong.x, S.netPondLong.y, R(9)), pry = SM.Lerp(S.netPondShort.x, S.netPondShort.y, R(10));
            var st = new Vector2(net.StartX, net.StartZ);

            // 1. every line resampled at 2 m: its points, area, the net's height and a running mean of it (+-20 m)
            int L = net.Rivers.Count; var LP = new Vector2[L][]; var LA = new float[L][]; var LV0 = new float[L][]; var LL = new float[L];
            for (int li = 0; li < L; li++)
            {
                var ln = net.Rivers[li]; int m = ln.X.Count; if (m < 2) continue;
                var s = new float[m]; for (int p = 1; p < m; p++) s[p] = (float)(s[p - 1] + Mathf.Sqrt((float)(Sq((float)(ln.X[p] - ln.X[p - 1])) + Sq((float)(ln.Z[p] - ln.Z[p - 1])))));
                float len = s[m - 1]; if (len < 4f) continue;
                int cnt = Mathf.Max(2, Mathf.RoundToInt((float)(len / 2f)) + 1); var P = new Vector2[cnt]; var A = new float[cnt]; var Hh = new float[cnt];
                int seg = 0;
                for (int q = 0; q < cnt; q++)
                {
                    float sq = (float)((float)(len * q) / (cnt - 1)); while (seg < m - 2 && s[seg + 1] < sq) seg++;
                    float f = Mathf.Clamp01((float)(((float)(sq - s[seg])) / Mathf.Max(1e-4f, (float)(s[seg + 1] - s[seg]))));
                    P[q] = new Vector2(SM.Lerp(ln.X[seg], ln.X[seg + 1], f), SM.Lerp(ln.Z[seg], ln.Z[seg + 1], f));
                    A[q] = SM.Lerp(ln.Area[seg], ln.Area[seg + 1], f); Hh[q] = SM.Lerp(ln.H[seg], ln.H[seg + 1], f);
                    // in a net lake: its surface (the lakes are filled first; their shapes carve the beds)
                    if (net.WaterAt(P[q].x, P[q].y) > 0f) Hh[q] = Mathf.Max(Hh[q], net.HeightAt(P[q].x, P[q].y));
                }
                LP[li] = P; LA[li] = A; LV0[li] = RunMean(Hh, 10); LL[li] = len;
            }

            // 2. B2: each line's order in its tree (0 = its valley's main line; at a junction the arm draining most carries the order on,
            // the others one more), then each point's kind and its channel, smoothed along the line (+-20 m)
            lineOrder = new int[L]; for (int li = 0; li < L; li++) lineOrder[li] = -1;
            var outOf = new Dictionary<int, int>(); var armsOf = new Dictionary<int, List<int>>();
            for (int li = 0; li < L; li++)
            {
                var ln = net.Rivers[li];
                if (ln.From >= 0 && !outOf.ContainsKey(ln.From)) outOf[ln.From] = li;
                if (ln.To >= 0) { if (!armsOf.TryGetValue(ln.To, out var al)) armsOf[ln.To] = al = new List<int>(); al.Add(li); }
            }
            for (int li = 0; li < L; li++) if (net.Rivers[li].To < 0 || !outOf.ContainsKey(net.Rivers[li].To)) lineOrder[li] = 0;
            for (int pass = 0; pass < L + 2; pass++)
            {
                bool changed = false;
                foreach (var kv in armsOf)
                {
                    if (!outOf.TryGetValue(kv.Key, out int ol) || lineOrder[ol] < 0) continue;
                    int best = -1; float ba = -1f;
                    // an arm's own area: its last before the jump (its last points already carry the joined area)
                    foreach (int a in kv.Value)
                    {
                        var ar = net.Rivers[a].Area; float aa = ar[0];
                        for (int q = ar.Count - 1; q >= 0; q--) if (ar[q] < (float)(0.98f * ar[ar.Count - 1])) { aa = ar[q]; break; }
                        if (aa > ba) { ba = aa; best = a; }
                    }
                    foreach (int a in kv.Value) { int o2 = lineOrder[ol] + (a == best ? 0 : 1); if (lineOrder[a] != o2) { lineOrder[a] = o2; changed = true; } }
                }
                if (!changed) break;
            }
            // a side arm's last points run on the bigger arm's cells (they carry the joined area): cut it where it meets that arm, so
            // the two never stand over each other (the carve rippled between them); it ends at that arm's level there (below)
            var cutInto = new int[L]; for (int li = 0; li < L; li++) cutInto[li] = -1;
            foreach (var kv in armsOf)
            {
                if (!outOf.TryGetValue(kv.Key, out int ol)) continue; int main = -1;
                foreach (int a in kv.Value) if (lineOrder[a] == lineOrder[ol]) main = a;
                if (main < 0) continue;
                foreach (int a in kv.Value)
                {
                    var A = LA[a]; if (a == main || A == null) continue; int cnt = A.Length, qc = -1;
                    for (int q = 0; q < cnt; q++) if (A[q] >= (float)(0.98f * A[cnt - 1])) { qc = q; break; }
                    if (qc < 2 || qc >= cnt - 1) continue;
                    System.Array.Resize(ref LP[a], qc + 1); System.Array.Resize(ref LA[a], qc + 1); System.Array.Resize(ref LV0[a], qc + 1);
                    LL[a] = (float)((float)(LL[a] * qc) / (cnt - 1)); cutInto[a] = main;
                }
            }
            var LK = new byte[L][]; var LHalf = new float[L][]; var LCarve = new float[L][]; var LWet = new float[L][]; var LRav = new float[L][]; var LMea = new float[L][];
            for (int li = 0; li < L; li++)
            {
                var A = LA[li]; if (A == null) continue; int cnt = A.Length; int od = lineOrder[li] < 0 ? 9 : lineOrder[li];
                var kd = new byte[cnt]; var hf = new float[cnt]; var cv = new float[cnt]; var wt = new float[cnt]; var rv = new float[cnt]; var me = new float[cnt];
                if (S.netWidthFromArea)
                {
                    // WIDTH-1: one rule by area, s = sqrt(A / netRiverArea): half = channelFlatM s, channel = channelDepth s, water =
                    // riverDepth s where the line drains netCreekArea or more (else a dry ravine), meander share s; each never smaller
                    // downstream (a running max: the area can dip a little where a line is resampled)
                    float mh = 0f, mc = 0f, mw = 0f, mm = 0f;
                    for (int q = 0; q < cnt; q++)
                    {
                        float a = A[q], s = Mathf.Sqrt((float)(Mathf.Max(0f, a) / Mathf.Max(1f, S.netRiverArea)));
                        byte k = a >= S.netRiverArea ? (byte)0 : a >= S.netCreekArea ? (byte)1 : (byte)2; kd[q] = k;
                        mh = hf[q] = Mathf.Max(mh, Mathf.Max(0.5f, (float)(S.channelFlatM * s))); mc = cv[q] = Mathf.Max(mc, (float)(S.channelDepth * s));
                        mw = wt[q] = Mathf.Max(mw, k == 2 ? 0f : (float)(S.riverDepth * s)); rv[q] = k == 2 && mw <= 0f ? 1f : 0f; mm = me[q] = Mathf.Max(mm, Mathf.Clamp01(s));
                    }
                }
                else
                for (int q = 0; q < cnt; q++)
                {
                    float a = A[q]; byte k = od == 0 && a >= S.netRiverArea ? (byte)0 : od <= 1 && a >= S.netCreekArea ? (byte)1 : (byte)2; kd[q] = k;
                    float ct = Mathf.Clamp01((float)(((float)(a - S.netCreekArea)) / Mathf.Max(1f, (float)(S.netRiverArea - S.netCreekArea))));
                    hf[q] = k == 0 ? S.channelFlatM : k == 1 ? SM.Lerp(S.netCreekHalfM.x, S.netCreekHalfM.y, ct) : 0.5f;
                    cv[q] = k == 0 ? S.channelDepth : S.netCreekDepth; wt[q] = k == 0 ? S.riverDepth : k == 1 ? S.netCreekWater : 0f;
                    rv[q] = k == 2 ? 1f : 0f; me[q] = k == 0 ? 1f : k == 1 ? 0.5f : 0f;
                }
                LK[li] = kd; LHalf[li] = RunMean(hf, 10); LCarve[li] = RunMean(cv, 10); LWet[li] = RunMean(wt, 10); LRav[li] = RunMean(rv, 10); LMea[li] = RunMean(me, 10);
            }

            // 3. B2: the pond's place: the creek point nearest the net's start that stands netPondFromRiverM clear of the river (on its
            // floor, gently falling); else a cut-off beside the river point nearest the start, on its lower side
            var mainNear = new List<Vector2>();
            for (int li = 0; li < L; li++) { var P = LP[li]; if (P == null) continue; for (int q = 0; q < P.Length; q += 3) if (LK[li][q] == 0 && SM.Sqr((P[q] - st)) < 2500f * 2500f) mainNear.Add(P[q]); }
            float clearMain = (float)(Mathf.Max(prx, pry) + S.netPondFromRiverM), bestC = float.MaxValue; var pc0 = st; Vector2 pondTan = Vector2.up; pondOnCreek = false;
            if (!S.netHomeAtStart) for (int li = 0; li < L; li++)
            {
                var P = LP[li]; if (P == null) continue; var kd = LK[li]; var lv0 = LV0[li]; int cnt = P.Length;
                int span = Mathf.CeilToInt((float)(((float)(prx + 40f)) / 2f));
                for (int q = span; q < cnt - span; q += 2)
                {
                    if (kd[q] != 1 || LRav[li][q] > 0.05f) continue; float d2 = SM.Sqr((P[q] - st)); if (d2 > 900f * 900f || d2 >= bestC) continue;
                    // gentle across the whole pond and 40 m past it, and the ground round it no more than 6 m over its creek (else its bank
                    // stands as a wall)
                    if ((float)(((float)(lv0[q - span] - lv0[q + span])) / ((float)(4f * span))) > 0.03f) continue;
                    var tq = SM.Norm((P[q - 5] - P[q + 5])); var nq = new Vector2(-tq.y, tq.x); bool walled = false;
                    for (int a = 0; a < 12 && !walled; a++) { float an = (float)((float)(a * Mathf.PI) / 6f); var rim = P[q] + tq * Mathf.Cos(an) * ((float)(prx + 20f)) + nq * Mathf.Sin(an) * ((float)(pry + 20f)); if (net.HeightAt(rim.x, rim.y) > (float)(lv0[q] + 6f)) walled = true; }
                    if (walled) continue;
                    float dm = float.MaxValue; foreach (var mp in mainNear) { dm = Mathf.Min(dm, SM.Sqr((mp - P[q]))); if (dm < (float)(clearMain * clearMain)) break; }
                    if (dm < (float)(clearMain * clearMain) || dm > Sq((float)(clearMain + S.netPondRiverBandM))) continue;
                    bestC = d2; pc0 = P[q]; pondTan = SM.Norm((P[q - 5] - P[q + 5])); pondOnCreek = true;
                }
            }
            if (!pondOnCreek)
            {
                int bl = -1, bq = 0; float bd = float.MaxValue;
                for (int li = 0; li < L; li++) { var P = LP[li]; if (P == null) continue; for (int q = 5; q < P.Length - 5; q++) { if (LK[li][q] != 0) continue; float d = SM.Sqr((P[q] - st)); if (d < bd) { bd = d; bl = li; bq = q; } } }
                if (bl >= 0)
                {
                    var P = LP[bl]; pondTan = SM.Norm((P[bq - 5] - P[bq + 5])); var nrm = new Vector2(-pondTan.y, pondTan.x); float off = (float)(pry + (float)(S.netPondFromRiverM * 0.5f));
                    var a = P[bq] + nrm * off; var b = P[bq] - nrm * off; if (!S.netHomeAtStart) pc0 = net.HeightAt(a.x, a.y) <= net.HeightAt(b.x, b.y) ? a : b;
                }
            }

            // 4. the meander: a sideways wave on the line, its wavelength and size from the flat floor, eased in at the ends and round the
            // pond, small where steep, half on a creek, none on a ravine; then the level: the running mean, never above the ground under
            // the meandered line, never rising downstream
            var LPm = new Vector2[L][]; var LV = new float[L][]; var LF = new float[L][];
            for (int li = 0; li < L; li++)
            {
                var P = LP[li]; if (P == null) continue; var A = LA[li]; var lv0 = LV0[li]; float len = LL[li]; int cnt = P.Length;
                float phase = (float)(R(700 + li) * 6.283f), c2 = (float)(R(800 + li) * 6.283f); var outP = new Vector2[cnt]; var flat = new float[cnt];
                for (int q = 0; q < cnt; q++)
                {
                    int a = Mathf.Max(0, q - 3), b = Mathf.Min(cnt - 1, q + 3); var tg = SM.Norm((P[b] - P[a])); var nrm = new Vector2(-tg.y, tg.x);
                    float fl = (float)((float)(ns.floorK * Mathf.Sqrt(Mathf.Sqrt(Mathf.Max(A[q], 1f)))) * ns.flatShare); flat[q] = fl;
                    float wave = Mathf.Clamp((float)(S.netMeanderWave * fl), S.netMeanderWaveM.x, S.netMeanderWaveM.y);
                    float sq = (float)((float)(len * q) / (cnt - 1)), env = (float)((float)(Smooth(0f, S.netMeanderEndsM, sq) * Smooth(0f, S.netMeanderEndsM, (float)(len - sq))) * Smooth((float)(prx + 10f), (float)(prx + 90f), SM.Mag((P[q] - pc0))));
                    int ga = Mathf.Max(0, q - 5), gb = Mathf.Min(cnt - 1, q + 5); float grad = (float)(((float)(lv0[ga] - lv0[gb])) / Mathf.Max(2f, (float)((gb - ga) * 2f)));
                    float calm = (float)(0.2f + (float)(0.8f * Smooth(0.05f, 0.01f, grad)));
                    float amp = (float)((float)((float)((float)((float)(S.netMeanderShare * fl) * ((float)(0.6f + (float)(0.4f * Mathf.Clamp01((float)((float)(Noise.Fbm(Seed + 133, P[q].x, P[q].y, 1f / 400f, 2) * 1.5f) + 0.5f)))))) * env) * calm) * LMea[li][q]);
                    outP[q] = P[q] + nrm * amp * ((float)(Mathf.Sin(phase) + (float)(0.25f * Mathf.Sin((float)((float)(2f * phase) + c2)))));
                    phase = (float)(phase+((float)((float)(6.283f * 2f / wave) * ((float)(1f + (float)((float)(0.35f * Noise.Fbm(Seed + 131, P[q].x, P[q].y, 1f / 300f, 2)) * 2.5f))))));
                }
                var hg = new float[cnt]; for (int q = 0; q < cnt; q++) hg[q] = net.HeightAt(outP[q].x, outP[q].y);
                var lv = new float[cnt];
                for (int q = 0; q < cnt; q++)
                {
                    float lo = lv0[q]; for (int r = Mathf.Max(0, q - 3); r <= Mathf.Min(cnt - 1, q + 3); r++) lo = Mathf.Min(lo, hg[r]);
                    lv[q] = q > 0 ? Mathf.Min(lo, lv[q - 1]) : lo;
                }
                LPm[li] = outP; LV[li] = lv; LF[li] = flat;
            }
            // CROSS-1 (Lead 12-15): a side arm joins at its first touch with its bigger arm (their channels meet): the bigger arm's
            // meander could swing across the side arm's last stretch (seed 2: crossed and looped back); cut it there
            for (int li = 0; li < L; li++)
            {
                int big = cutInto[li]; if (NoCrossCut || big < 0 || LPm[li] == null || LPm[big] == null) continue;
                var P = LPm[li]; var B = LPm[big]; var grid = SegGrid(B, 16f); int first = -1;
                for (int q = 0; q < P.Length && first < 0; q++)
                {
                    long key = GridKey(P[q], 16f);
                    for (int dj = -1; dj <= 1 && first < 0; dj++) for (int di = -1; di <= 1 && first < 0; di++)
                    {
                        if (!grid.TryGetValue(key + di + dj * 100000L, out var lst)) continue;
                        foreach (int b in lst) if (SM.Mag((B[b] - P[q])) < (float)(LHalf[big][b] + LHalf[li][q])) { first = q; break; }
                    }
                }
                if (first < 2 || first >= P.Length - 1) continue; int n = first + 1;
                System.Array.Resize(ref LPm[li], n); System.Array.Resize(ref LV[li], n); System.Array.Resize(ref LF[li], n); System.Array.Resize(ref LA[li], n);
                System.Array.Resize(ref LHalf[li], n); System.Array.Resize(ref LCarve[li], n); System.Array.Resize(ref LWet[li], n); System.Array.Resize(ref LRav[li], n);
                System.Array.Resize(ref LMea[li], n); System.Array.Resize(ref LK[li], n); LL[li] = (float)((float)(LL[li] * (n - 1)) / Mathf.Max(1, P.Length - 1));
            }
            // at each junction every line meets at the lowest of their ends (lowered only, so never above the ground), then never rising
            var jLv = new Dictionary<int, float>();
            void JMin(int j, float v) { if (j < 0) return; jLv[j] = jLv.TryGetValue(j, out float o2) ? Mathf.Min(o2, v) : v; }
            for (int li = 0; li < L; li++) { var lv = LV[li]; if (lv == null) continue; JMin(net.Rivers[li].From, lv[0]); if (cutInto[li] < 0) JMin(net.Rivers[li].To, lv[lv.Length - 1]); }
            // (WIDTH-1 proof: a cut arm takes the bigger arm's level after that arm is settled, else the bigger arm's own junction
            // lowering came after and the side arm met it 0.27 m low: the uphill step the proof found; so each arm waits for its bigger arm)
            var settled = new bool[L]; bool more = true;
            for (int pass = 0; more && pass <= L; pass++)
            {
            more = false;
            for (int li = 0; li < L; li++)
            {
                if (settled[li]) continue;
                if (cutInto[li] >= 0 && LV[cutInto[li]] != null && !settled[cutInto[li]]) { more = true; continue; }
                settled[li] = true;
                var lv = LV[li]; if (lv == null) continue; int cnt = lv.Length; float len = LL[li]; var ln = net.Rivers[li];
                float d0 = ln.From >= 0 ? (float)(jLv[ln.From] - lv[0]) : 0f, d1 = ln.To >= 0 && cutInto[li] < 0 ? (float)(jLv[ln.To] - lv[cnt - 1]) : 0f;
                if (cutInto[li] >= 0 && LPm[cutInto[li]] != null)
                {
                    // a cut arm: down to the bigger arm's level where it meets it (lowered only)
                    var mp = LPm[cutInto[li]]; var end = LPm[li][cnt - 1]; int bq = 0; float bd3 = float.MaxValue;
                    for (int q = 0; q < mp.Length; q++) { float d = SM.Sqr((mp[q] - end)); if (d < bd3) { bd3 = d; bq = q; } }
                    d1 = Mathf.Min(0f, (float)(LV[cutInto[li]][bq] - lv[cnt - 1]));
                }
                for (int q = 0; q < cnt; q++) { float sq = (float)((float)(len * q) / (cnt - 1)); lv[q] = (float)(lv[q]+((float)((float)(d0 * Smooth(80f, 0f, sq)) + (float)(d1 * Smooth((float)(len - 80f), len, sq))))); }
                for (int q = 1; q < cnt; q++) lv[q] = Mathf.Min(lv[q], lv[q - 1]);
                if (cutInto[li] >= 0 && LPm[cutInto[li]] != null)
                {
                    // WIDTH-1 proof: a side arm whose end lies under the bigger arm where they meet (its own ground was lower there)
                    // stepped up into it (0.27 m at worst): the bigger arm is lowered to it from there down (lowered only)
                    var mp = LPm[cutInto[li]]; var ml = LV[cutInto[li]]; var end = LPm[li][cnt - 1]; int bq = 0; float bd3 = float.MaxValue;
                    for (int q = 0; q < mp.Length; q++) { float d = SM.Sqr((mp[q] - end)); if (d < bd3) { bd3 = d; bq = q; } }
                    for (int q = bq; q < ml.Length && ml[q] > lv[cnt - 1]; q++) ml[q] = lv[cnt - 1];
                }
            }
            }
            // ...and what that lowering reaches passes on down: every line out of a junction no higher than the lowest line in, every
            // bigger arm no higher than a side arm's end below where it meets it; lowered only, so it settles (a few rounds)
            var bqOf = new int[L];
            for (int li = 0; li < L; li++)
            {
                if (cutInto[li] < 0 || LPm[cutInto[li]] == null || LPm[li] == null) continue; var mp = LPm[cutInto[li]]; var end = LPm[li][LPm[li].Length - 1]; float bd4 = float.MaxValue;
                for (int q = 0; q < mp.Length; q++) { float d = SM.Sqr((mp[q] - end)); if (d < bd4) { bd4 = d; bqOf[li] = q; } }
            }
            for (int round = 0, changed = 1; changed > 0 && round < 50; round++)
            {
                changed = 0; var jIn = new Dictionary<int, float>();
                for (int li = 0; li < L; li++) { var lv = LV[li]; if (lv == null || cutInto[li] >= 0) continue; int t = net.Rivers[li].To; if (t >= 0) jIn[t] = jIn.TryGetValue(t, out float o3) ? Mathf.Min(o3, lv[lv.Length - 1]) : lv[lv.Length - 1]; }
                for (int li = 0; li < L; li++)
                {
                    var lv = LV[li]; if (lv == null) continue; int f = net.Rivers[li].From;
                    if (f >= 0 && jIn.TryGetValue(f, out float top)) for (int q = 0; q < lv.Length && lv[q] > top; q++) { lv[q] = top; changed++; }
                    if (cutInto[li] >= 0 && LV[cutInto[li]] != null) { var ml = LV[cutInto[li]]; float e = lv[lv.Length - 1]; for (int q = bqOf[li]; q < ml.Length && ml[q] > e; q++) { ml[q] = e; changed++; } }
                }
            }
            WidthProofOf(L, LPm, LHalf, LA, LV, cutInto);

            // 5. the lines inside the map (a new segment wherever one leaves and comes back), the map round the pond
            o = pc0 - new Vector2((float)((float)(N * Cell) * 0.5f), (float)((float)(N * Cell) * 0.5f));
            var rl = new List<Vector2>(); lineOf = new List<int>(); var lvl = new List<float>(); var wl = new List<float>(); var sl = new List<float>(); var tl = new List<Vector2>();
            var hl = new List<float>(); var cl = new List<float>(); var wtl = new List<float>(); var rvl = new List<float>(); var kl = new List<byte>();
            float lo2 = (float)(2f * Cell), hi2 = (float)((N - 2) * Cell); int segId = 0;
            for (int li = 0; li < L; li++)
            {
                var P = LPm[li]; if (P == null) continue; var lv = LV[li]; int cnt = P.Length; bool wasIn = false;
                for (int q = 0; q < cnt; q++)
                {
                    var p = P[q] - o; bool inside = p.x > lo2 && p.y > lo2 && p.x < hi2 && p.y < hi2;
                    if (!inside) { wasIn = false; continue; }
                    if (!wasIn) segId++; wasIn = true;
                    int a = Mathf.Max(0, q - 2), b = Mathf.Min(cnt - 1, q + 2); var tg = P[b] - P[a]; tg = SM.Sqr(tg) > 1e-6f ? SM.Norm(tg) : Vector2.right;
                    int ga = Mathf.Max(0, q - 5), gb = Mathf.Min(cnt - 1, q + 5);
                    rl.Add(P[q]); lineOf.Add(segId); lvl.Add(lv[q]); wl.Add(LF[li][q]); tl.Add(tg); sl.Add((float)(((float)(lv[ga] - lv[gb])) / Mathf.Max(2f, (float)((gb - ga) * 2f))));
                    hl.Add(LHalf[li][q]); cl.Add(LCarve[li][q]); wtl.Add(LWet[li][q]); rvl.Add(LRav[li][q]); kl.Add(LK[li][q]);
                }
            }
            river = rl.ToArray(); rLevel = lvl.ToArray(); rW = wl.ToArray(); rSlope = sl.ToArray(); rTan = tl.ToArray();
            rHalf = hl.ToArray(); rCarve = cl.ToArray(); rWet = wtl.ToArray(); rRav = rvl.ToArray(); rKind = kl.ToArray(); Rapids(); BuildJunctions();
            nearRiver = Nearest(river, out dRiverC);
            // the creeks (their own list: the ravine sub-biome, the beaver pond) and the river alone (the river sub-biome, the spawn)
            creek.Clear(); creekOf.Clear(); var mp2 = new List<Vector2>(); int lastSeg = -1, run = 0;
            for (int k = 0; k < river.Length; k++)
            {
                if (rKind[k] == 0) mp2.Add(river[k]);
                if (rKind[k] != 1) { lastSeg = -1; continue; }
                if (lineOf[k] != lastSeg) { run++; lastSeg = lineOf[k]; }
                creek.Add(river[k]); creekOf.Add(run);
            }
            nearCreek = Nearest(creek.ToArray(), out dCreekC); mainPts = mp2.ToArray(); Nearest(mainPts, out dMainC);
            NetCarveGrids();

            // up the valley: along the pond's line, against its flow
            Up = SM.Sqr(pondTan) > 1e-4f ? SM.Norm(pondTan) : Vector2.up;
            int kr = 0; float bd2 = float.MaxValue; for (int k = 0; k < river.Length; k++) { float d = SM.Sqr((river[k] - pc0)); if (d < bd2) { bd2 = d; kr = k; } }
            var pc = pc0;

            // 6. the start pond: its outline its own (any resolution), long along its line; on a creek at the creek's water level (the
            // creek runs through it), as a cut-off a little under the floor
            float prot = (float)(Mathf.Atan2(Up.y, Up.x) + (float)(((float)((float)(R(11) * 2f) - 1f)) * 0.1f));
            pcM = pc; clearR = (float)(Mathf.Max(prx, pry) + 40f); reliefR = clearR;
            if (S.netHomeAtStart) { HomeAtStart(pc, kr, net.S.startFlatR); return; }
            var pond = new Water { Kind = WaterKind.Pond, C = pc, Rx = prx, Ry = pry, Rot = prot, Depth = S.pondDepth, Bank = S.bankM, Ice = S.pondIce };
            pond.Level = pondOnCreek && river.Length > 0 ? (float)((float)(rLevel[kr] - rCarve[kr]) + rWet[kr]) : (float)(net.HeightAt(pc.x, pc.y) - S.pondBelowFloor); pondLevel = pond.Level;
            // its bank reaches past it along the long axis (q is in short-axis units)
            Boxed(pond, (float)((float)(Mathf.Max(prx, pry) * ((float)(1f + S.pondEdgeWobble))) * ((float)(1f + (float)(((float)(S.bankM + 4f)) / Mathf.Min(prx, pry)))))); waters.Add(pond);
            NetLakes();
            NetOxbows();
            var bp = NetBeaver(out bool hasBeaver);
            // where moving water enters or leaves a still body: thin ice, open at the mouth (dry ravines have no mouths)
            foreach (var w in waters)
                for (int k = 0; k + 1 < river.Length; k++) if (!RiverBreak(k) && rWet[k] > 0.05f && (Shape(w, river[k], out _) > 0.02f) != (Shape(w, river[k + 1], out _) > 0.02f)) mouths.Add(river[k]);

            // 7. the spawn: on the pond's shore, the first bearing 40 m clear of the river and 12 m clear of any line
            Vector2 spot = pc; float spotD = -1f;
            for (int a = 0; a < 16; a++)
            {
                float ang0 = (float)((float)(prot + 1.9f) + (float)((float)((a % 2 == 0 ? 1f : -1f) * ((a + 1) / 2)) * (Mathf.PI / 8f)));
                var sdir = new Vector2(Mathf.Cos(ang0), Mathf.Sin(ang0)); float shore = 1f;
                while (shore < (float)(3f * Mathf.Max(prx, pry))) { Shape(pond, pc + sdir * shore, out float sq); if (sq >= 1f) break; shore = (float)(shore+(0.5f)); }
                var cand = pc + sdir * ((float)(shore + S.spawnFromShore));
                // START-W: step out along the bearing until the ground stands spawnAboveWaterM over the pond (at most 40 m more)
                float rise = (float)(HeightM(cand.x, cand.y) - pond.Level);
                for (float outM = 2f; outM <= 40f && rise < S.spawnAboveWaterM; outM = (float)(outM+(2f))) { cand = pc + sdir * ((float)((float)(shore + S.spawnFromShore) + outM)); rise = (float)(HeightM(cand.x, cand.y) - pond.Level); }
                float dm = MainDist(cand), da = DistRiver(cand.x, cand.y);
                float score = (float)((float)(Mathf.Min(dm, 40f) + Mathf.Min(da, 12f)) + (float)(40f * Mathf.Clamp01((float)(rise / Mathf.Max(0.01f, S.spawnAboveWaterM)))));
                if (score > spotD) { spotD = score; spot = cand; }
                if (dm >= 40f && da >= 12f && rise >= S.spawnAboveWaterM) break;
            }
            SpawnM = spot; spawnFromMain = MainDist(spot); PondCentre = pc - SpawnM; Beaver = hasBeaver ? bp - SpawnM : new Vector2(float.NaN, float.NaN);
            for (int q = 0; q < Oxbows.Count; q++) Oxbows[q] -= SpawnM;
            var away = SM.Norm((SpawnM - pc)); float ang = (float)(Mathf.Atan2(away.y, away.x) + (float)(((float)((float)(R(12) * 2f) - 1f)) * 0.9f));
            firstM = SpawnM + S.subs.firstIslandM * new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)); FirstIsland = firstM - SpawnM;
        }
        // HOME-A (Lead 12-17): no start pond; the spawn is the net's start itself (the page dot). No lake is dropped round it (clearR 0), the
        // floor's relief stays off the flat home circle; PondCentre names the nearest water (a lake's centre or the nearest line point)
        void HomeAtStart(Vector2 st, int kr, float flatR)
        {
            clearR = 0f; reliefR = flatR;
            NetLakes();
            NetOxbows();
            var bp = NetBeaver(out bool hasBeaver);
            foreach (var w in waters)
                for (int k = 0; k + 1 < river.Length; k++) if (!RiverBreak(k) && rWet[k] > 0.05f && (Shape(w, river[k], out _) > 0.02f) != (Shape(w, river[k + 1], out _) > 0.02f)) mouths.Add(river[k]);
            Vector2 near = river.Length > 0 ? river[kr] : st + Up * 100f; float nd = SM.Sqr((near - st));
            foreach (var w in waters) { float d = SM.Sqr((w.C - st)); if (d < nd) { nd = d; near = w.C; } }
            pondLevel = river.Length > 0 ? (float)((float)(rLevel[kr] - rCarve[kr]) + rWet[kr]) : net.HeightAt(st.x, st.y);
            SpawnM = st; spawnFromMain = MainDist(st); PondCentre = near - SpawnM; Beaver = hasBeaver ? bp - SpawnM : new Vector2(float.NaN, float.NaN);
            for (int q = 0; q < Oxbows.Count; q++) Oxbows[q] -= SpawnM;
            var away = SM.Sqr(PondCentre) > 1f ? -SM.Norm(PondCentre) : Up; float ang = (float)(Mathf.Atan2(away.y, away.x) + (float)(((float)((float)(R(12) * 2f) - 1f)) * 0.9f));
            firstM = SpawnM + S.subs.firstIslandM * new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)); FirstIsland = firstM - SpawnM;
        }
        static float[] RunMean(float[] v, int r)
        {
            int n = v.Length; var o2 = new float[n]; var pre = new double[n + 1]; for (int i = 0; i < n; i++) pre[i + 1] = pre[i] + v[i];
            for (int i = 0; i < n; i++) { int a = Mathf.Max(0, i - r), b = Mathf.Min(n - 1, i + r); o2[i] = (float)((pre[b + 1] - pre[a]) / (b - a + 1)); }
            return o2;
        }
        // the distance to the river alone (map metres), exact over its points
        float MainDist(Vector2 m)
        {
            float d = float.MaxValue; foreach (var p in mainPts) d = Mathf.Min(d, SM.Sqr((p - m))); return Mathf.Sqrt(d);
        }

        // the net's lakes as water bodies (inside the map; each a connected patch of the net's water). B2: each one's cells are filled
        // to its surface and its outline comes from its mask smoothed (no 10 m steps); the bed is carved by the shape. The one under the
        // start pond (the net makes one there) is filled and dropped: the start pond is the only water there
        // first (before the lines): each net lake found and its cells filled to its surface; its water depths kept for its shape
        readonly List<(List<int> cells, float lv, float dp)> netLakeCells = new List<(List<int>, float, float)>();
        void NetFillLakes()
        {
            int n = net.N; var lab = new bool[n * n]; var stack = new Stack<int>();
            for (int s0 = 0; s0 < n * n; s0++)
            {
                if (lab[s0] || net.Water[s0] <= S.netLakeMinDepth) continue;
                lab[s0] = true; stack.Push(s0); var cellsOf = new List<int>(); float lv = float.MinValue, dp = 0f;
                while (stack.Count > 0)
                {
                    int i = stack.Pop(), ix = i % n, iz = i / n; cellsOf.Add(i); lv = Mathf.Max(lv, (float)(net.H[i] + net.Water[i])); dp = Mathf.Max(dp, net.Water[i]);
                    if (ix > 0) Visit(i - 1); if (ix < n - 1) Visit(i + 1); if (iz > 0) Visit(i - n); if (iz < n - 1) Visit(i + n);
                }
                foreach (int i in cellsOf) net.H[i] = lv;
                netLakeCells.Add((cellsOf, lv, dp));
            }
            void Visit(int j) { if (!lab[j] && net.Water[j] > S.netLakeMinDepth) { lab[j] = true; stack.Push(j); } }
        }
        void NetLakes()
        {
            int n = net.N, np = net.Pad; float c = net.Cell; // np: LAND-12K-1, the net's cell 0 lies np cells before map metre 0
            float x0 = o.x, z0 = o.y, x1 = (float)(o.x + (float)(N * Cell)), z1 = (float)(o.y + (float)(N * Cell));
            foreach (var lk in netLakeCells)
            {
                var cellsOf = lk.cells; float lv = lk.lv, dp = lk.dp, nearPond = float.MaxValue, sx = 0f, sz = 0f; int cells = 0;
                int ix0 = n, iz0 = n, ix1 = -n, iz1 = -n;
                foreach (int i in cellsOf)
                {
                    int ix = i % n - np, iz = i / n - np; float x = (float)(((float)(ix + 0.5f)) * c), z = (float)(((float)(iz + 0.5f)) * c);
                    nearPond = Mathf.Min(nearPond, SM.Mag((new Vector2(x, z) - pcM))); cells++; sx = (float)(sx+(x)); sz = (float)(sz+(z));
                    ix0 = Mathf.Min(ix0, ix); iz0 = Mathf.Min(iz0, iz); ix1 = Mathf.Max(ix1, ix); iz1 = Mathf.Max(iz1, iz);
                }
                if (nearPond < clearR) { foreach (int i in cellsOf) net.Water[i] = 0f; continue; }
                float bx0 = (float)(ix0 * c), bz0 = (float)(iz0 * c), bx1 = (float)((ix1 + 1) * c), bz1 = (float)((iz1 + 1) * c);
                if (bx1 < x0 || bz1 < z0 || bx0 > x1 || bz0 > z1 || cells < 2) continue;
                // the mask (1 in the lake), padded 3 cells, blurred twice (1-2-1 each way); the bed under it filled to the surface
                const int pad = 3; int gw = ix1 - ix0 + 1 + 2 * pad, gh = iz1 - iz0 + 1 + 2 * pad; var g = new float[gw * gh];
                foreach (int i in cellsOf) g[(i / n - np - iz0 + pad) * gw + (i % n - np - ix0 + pad)] = 1f;
                for (int b = 0; b < 2; b++) g = Blur121(g, gw, gh);
                var w = new Water { Kind = WaterKind.NetLake, C = new Vector2((float)(sx / cells), (float)(sz / cells)), Level = lv, Depth = dp, Bank = 0f, Ice = S.pondIce, Rx = (float)(0.5f * ((float)(bx1 - bx0))), Ry = (float)(0.5f * ((float)(bz1 - bz0))) };
                w.Grid = g; w.GX0 = ix0 - pad; w.GZ0 = iz0 - pad; w.GW = gw; w.GH = gh;
                w.Box = new Rect((float)(bx0 - (float)(2f * c)), (float)(bz0 - (float)(2f * c)), (float)((float)(bx1 - bx0) + (float)(4f * c)), (float)((float)(bz1 - bz0) + (float)(4f * c))); waters.Add(w);
            }
        }
        static float[] Blur121(float[] g, int w, int h)
        {
            var t = new float[g.Length]; var u = new float[g.Length];
            for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) t[j * w + i] = (float)((float)((float)(0.25f * g[j * w + Mathf.Max(0, i - 1)]) + (float)(0.5f * g[j * w + i])) + (float)(0.25f * g[j * w + Mathf.Min(w - 1, i + 1)]));
            for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) u[j * w + i] = (float)((float)((float)(0.25f * t[Mathf.Max(0, j - 1) * w + i]) + (float)(0.5f * t[j * w + i])) + (float)(0.25f * t[Mathf.Min(h - 1, j + 1) * w + i]));
            return u;
        }
        // a net lake's depth share at m: its smoothed mask (eased between cells, a small wobble), the shore where it crosses one half
        float NetLakeShape(Water w, Vector2 m, out float q)
        {
            q = 2f; float c = net.Cell;
            float gx = (float)((float)((float)(m.x / c) - 0.5f) - w.GX0), gz = (float)((float)((float)(m.y / c) - 0.5f) - w.GZ0); int i = Mathf.FloorToInt(gx), j = Mathf.FloorToInt(gz);
            if (i < 0 || j < 0 || i >= w.GW - 1 || j >= w.GH - 1) return 0f;
            float fx = (float)(gx - i), fz = (float)(gz - j); fx = (float)((float)(fx * fx) * ((float)(3f - (float)(2f * fx)))); fz = (float)((float)(fz * fz) * ((float)(3f - (float)(2f * fz))));
            var g = w.Grid; int n = j * w.GW + i;
            float f = SM.Lerp(SM.Lerp(g[n], g[n + 1], fx), SM.Lerp(g[n + w.GW], g[n + w.GW + 1], fx), fz);
            f = (float)(f+((float)(0.06f * Noise.Fbm(Seed + 99, m.x, m.y, 1f / 30f, 2))));
            if (f <= 0.5f) { q = (float)(1f + (float)(((float)(0.5f - f)) * 2f)); return 0f; }
            float s = Mathf.Clamp01((float)(((float)(f - 0.5f)) / 0.4f)); q = (float)(1f - s); return s;
        }

        // B2: oxbows: crescents outside the river's sharpest gentle bends (away from the pond, other lines and the lakes)
        void NetOxbows()
        {
            var bends = new List<int>(); float lo = 60f, hi = (float)((float)(N * Cell) - 60f);
            float Turn(int k) { var a = rTan[k - 6]; var b = rTan[k + 6]; return Mathf.Atan2((float)((float)(a.x * b.y) - (float)(a.y * b.x)), SM.Dot(a, b)); }
            for (int k = 8; k < river.Length - 8; k++)
            {
                if (rKind[k] != 0 || rSlope[k] > 0.01f || lineOf[k - 8] != lineOf[k + 8]) continue;
                float t = Mathf.Abs(Turn(k)); if (t < 0.5f || t < Mathf.Abs(Turn(k - 1)) || t < Mathf.Abs(Turn(k + 1))) continue;
                if (SM.Mag((river[k] - pcM)) < (float)(clearR + 80f)) continue; var p = river[k] - o; if (p.x < lo || p.y < lo || p.x > hi || p.y > hi) continue;
                bends.Add(k);
            }
            int made = 0;
            for (int q = 0; made < S.oxbows && bends.Count > 0 && q < 200; q++)
            {
                int pick = Mathf.Min(bends.Count - 1, (int)((float)(R(400 + q) * bends.Count))); int k = bends[pick]; bends.RemoveAt(pick);
                float t = Turn(k); var left = new Vector2(-rTan[k].y, rTan[k].x); var outer = t > 0f ? -left : left;
                var c = river[k] + outer * S.oxbowOut;
                bool clash = DistRiver(c.x, c.y) < (float)(S.oxbowOut - 6f) || net.WaterAt(c.x, c.y) > 0f;
                foreach (var ob0 in Oxbows) if (SM.Mag((ob0 - c)) < 150f) clash = true;
                if (clash) continue;
                var ob = new Water { Kind = WaterKind.Oxbow, C = c, Rx = S.oxbowRadius, Ry = S.oxbowWidth, Inner = river[k], OutR = S.oxbowOut, Depth = S.oxbowDepth, Bank = S.bankM, Ice = S.oxbowIce };
                ob.Level = (float)(rLevel[k] - S.oxbowBelowFloor); Boxed(ob, (float)((float)(S.oxbowRadius * 1.25f) + (float)(S.oxbowWidth * 1.4f))); waters.Add(ob); Oxbows.Add(c); made++;
            }
        }
        // B2: the beaver pond: where a creek comes off a steeper stretch onto gentle ground, nearest the pond (past its clear ring);
        // its level at the lowest ground there
        Vector2 NetBeaver(out bool has)
        {
            has = false; if (S.beaverRadius <= 0f) return pcM; int kb = -1; float best = float.MaxValue; float lo = 60f, hi = (float)((float)(N * Cell) - 60f);
            for (int k = 12; k < river.Length; k++)
            {
                if (rKind[k] != 1 || rWet[k] < 0.05f || rSlope[k] > 0.015f || lineOf[k - 12] != lineOf[k] || rSlope[k - 12] < 0.03f) continue;
                float d = SM.Mag((river[k] - pcM)); if (d < (float)(clearR + 100f) || d >= best) continue;
                var p = river[k] - o; if (p.x < lo || p.y < lo || p.x > hi || p.y > hi) continue;
                best = d; kb = k;
            }
            if (kb < 0) return pcM;
            var bp = river[kb]; float low = float.MaxValue;
            for (int a = -6; a <= 6; a++) for (int b = -6; b <= 6; b++)
            {
                var p = bp + new Vector2(a, b) * ((float)(S.beaverRadius / 6f)); if (SM.Mag((p - bp)) > S.beaverRadius) continue;
                low = Mathf.Min(low, NetCarved(p.x, p.y));
            }
            var bw = new Water { Kind = WaterKind.Beaver, C = bp, Rx = S.beaverRadius, Depth = S.beaverDepth, Bank = S.bankM, Level = (float)(low + S.beaverAboveLow), Ice = S.beaverIce };
            Boxed(bw, S.beaverRadius); waters.Add(bw); has = true; return bp;
        }

        // the nearest line point (k, -1 outside the map) and the distance to its line, m
        void NetNearest(float x, float z, out int k, out float d)
        {
            k = -1; d = 1e9f; if (nearRiver == null || river.Length < 2) return;
            float fi = (float)((float)(((float)(x - o.x)) / Cell) - 0.5f), fj = (float)((float)(((float)(z - o.y)) / Cell) - 0.5f); int i = Mathf.FloorToInt(fi), j = Mathf.FloorToInt(fj);
            if (i < 0 || j < 0 || i >= N - 1 || j >= N - 1) return;
            int n = j * N + i; int k0 = nearRiver[n], k1 = nearRiver[n + 1], k2 = nearRiver[n + N], k3 = nearRiver[n + N + 1];
            if (k0 < 0 || k1 < 0 || k2 < 0 || k3 < 0) return;
            // far from it: the cells' distances eased between (smooth; the carve's banks would step at each 4 m cell otherwise)
            float fx = (float)(fi - i), fz = (float)(fj - j), d0 = dRiverC[n], d1 = dRiverC[n + 1], d2 = dRiverC[n + N], d3 = dRiverC[n + N + 1];
            float bil = SM.Lerp(SM.Lerp(d0, d1, fx), SM.Lerp(d2, d3, fx), fz);
            k = d0 <= d1 && d0 <= d2 && d0 <= d3 ? k0 : d1 <= d2 && d1 <= d3 ? k1 : d2 <= d3 ? k2 : k3;
            if (bil >= NearExactM) { d = bil; return; }
            // near it: the exact distance to the line's segments round the corners' points (each corner once), eased into the far rule
            var p = new Vector2(x, z); float ex = 1e9f; int ek = k;
            Seg(k0); if (k1 != k0) Seg(k1); if (k2 != k0 && k2 != k1) Seg(k2); if (k3 != k0 && k3 != k1 && k3 != k2) Seg(k3);
            k = ek; d = bil <= NearExactM - 15f ? ex : SM.Lerp(ex, bil, (float)(((float)(bil - (NearExactM - 15f))) / 15f));
            void Seg(int kk)
            {
                int a = Mathf.Max(0, kk - 8), b = Mathf.Min(river.Length - 1, kk + 8);
                for (int s = a; s < b; s++)
                {
                    if (lineOf[s] != lineOf[s + 1]) continue;
                    var ab = river[s + 1] - river[s]; float l = SM.Sqr(ab), t = l > 1e-6f ? Mathf.Clamp01((float)(SM.Dot(p - river[s], ab) / l)) : 0f;
                    float dd = SM.Mag((p - (river[s] + ab * t))); if (dd < ex) { ex = dd; ek = t < 0.5f ? s : s + 1; }
                }
            }
        }
        const float NearExactM = 45f;
        // the line's level at m: between its 2 m points (the nearest point's alone steps on a steep bed)
        float LineLevel(int k, Vector2 m) => (float)(rLevel[k] - (float)(rSlope[k] * Mathf.Clamp(SM.Dot(m - river[k], rTan[k]), -2f, 2f)));
        float NetFrameAt(Vector2 m, out float inside, out float floorH)
        {
            NetNearest(m.x, m.y, out int k, out float dr);
            if (k < 0) { floorH = net.HeightAt(m.x, m.y); inside = 0f; return 0f; }
            inside = (float)(rW[k] - dr); floorH = rLevel[k]; return Mathf.Max(-inside, 0f);
        }
        // B2 walk: the channels' carve on the map grid: at each cell the lowest bank of every line point in reach (dry ravine points
        // left out: their V is their own), and the floor's distance past the nearest channel's edge. Both are continuous: carving
        // from the nearest line alone jumped by metres where the nearest line switched (a river and a creek 33 m off: a wall in
        // the walk, stuck spots, the collider dips)
        float[] chG, tG;
        const float GridNone = 1e5f;
        void NetCarveGrids()
        {
            int n2 = N * N; chG = new float[n2]; tG = new float[n2]; float reach = S.carveWithin, fade0 = (float)(reach * 0.7f);
            // the carve ends at its reach by rising to meet the ground (the net's plus the most relief) over its last 30%: it stopped
            // short of a hillside's height and the ground jumped up at the reach line
            float reliefTop = (float)((float)((float)(S.knollM + S.terraceM) + S.rollM) + 1f); var hn = new float[n2];
            // the floor's distance past its edge is needed until the relief has faded (60 m past it): the floor reaches far wider than
            // the carve on wide valleys, and the relief dropped off at the carve's reach
            float maxW = 0f; for (int k = 0; k < rW.Length; k++) maxW = Mathf.Max(maxW, rW[k]); float reachAll = Mathf.Max(reach, (float)(maxW + 61f));
            Parallel.For(0, N, j => { for (int i = 0; i < N; i++) hn[j * N + i] = (float)(net.HeightAt((float)(o.x + (float)(((float)(i + 0.5f)) * Cell)), (float)(o.y + (float)(((float)(j + 0.5f)) * Cell))) + reliefTop); });
            var idx = new int[river.Length]; var zs = new float[river.Length];
            for (int k = 0; k < river.Length; k++) { idx[k] = k; zs[k] = river[k].y; }
            System.Array.Sort(zs, idx);
            Parallel.For(0, N, j =>
            {
                float zc = (float)(o.y + (float)(((float)(j + 0.5f)) * Cell)); int row = j * N;
                for (int i = 0; i < N; i++) { chG[row + i] = GridNone; tG[row + i] = GridNone; }
                int a = System.Array.BinarySearch(zs, (float)(zc - reachAll)); if (a < 0) a = ~a;
                for (int q = a; q < zs.Length && zs[q] <= (float)(zc + reachAll); q++)
                {
                    int k = idx[q]; var p = river[k]; float dz = (float)(zc - p.y), rT = (float)(rW[k] + 61f), rr = Mathf.Max(reach, rT);
                    if (Mathf.Abs(dz) > rr) continue; float rx = Mathf.Sqrt(Mathf.Max(0f, (float)((float)(rr * rr) - (float)(dz * dz))));
                    int i0 = Mathf.Max(0, Mathf.CeilToInt((float)((float)(((float)((float)(p.x - rx) - o.x)) / Cell) - 0.5f))), i1 = Mathf.Min(N - 1, Mathf.FloorToInt((float)((float)(((float)((float)(p.x + rx) - o.x)) / Cell) - 0.5f)));
                    bool carve = rRav[k] < 0.5f; float lv = (float)(rLevel[k] - rCarve[k]);
                    for (int i = i0; i <= i1; i++)
                    {
                        float xc = (float)(o.x + (float)(((float)(i + 0.5f)) * Cell)), dx = (float)(xc - p.x), d = Mathf.Sqrt((float)((float)(dx * dx) + (float)(dz * dz)));
                        float t = Mathf.Max((float)(d - rW[k]), 0f); if (t < tG[row + i]) tG[row + i] = t;
                        if (!carve || d > reach) continue;
                        float b = (float)((float)(lv - (float)(rSlope[k] * Mathf.Clamp((float)((float)(dx * rTan[k].x) + (float)(dz * rTan[k].y)), -2f, 2f))) + (float)(S.bankRise * Mathf.Pow(Mathf.Max((float)(d - rHalf[k]), 0f), S.bankPower)));
                        if (d > fade0) b = (float)(b+((float)(Smooth(fade0, reach, d) * Mathf.Max(0f, (float)(hn[row + i] - b)))));
                        if (b < chG[row + i]) chG[row + i] = b;
                    }
                }
            });
        }
        float GridBil(float[] g, float x, float z)
        {
            float fi = (float)((float)(((float)(x - o.x)) / Cell) - 0.5f), fj = (float)((float)(((float)(z - o.y)) / Cell) - 0.5f); int i = Mathf.Clamp(Mathf.FloorToInt(fi), 0, N - 2), j = Mathf.Clamp(Mathf.FloorToInt(fj), 0, N - 2);
            float fx = Mathf.Clamp01((float)(fi - i)), fz = Mathf.Clamp01((float)(fj - j)); int n = j * N + i;
            return SM.Lerp(SM.Lerp(g[n], g[n + 1], fx), SM.Lerp(g[n + N], g[n + N + 1], fx), fz);
        }
        // the ground: the net's height, the floor's relief, the channels' carve (the grid's; the nearest line's own exact bank on its
        // bed, where the 4 m grid would round it off), a dry ravine's V notch
        // debug: the parts of the ground at world (x, z)
        public string NetProbe(float wx, float wz)
        {
            if (net == null) return "no net";
            float x = (float)(wx + SpawnM.x), z = (float)(wz + SpawnM.y); NetNearest(x, z, out int k, out float dr); var m = new Vector2(x, z);
            if (k < 0) return $"({wx:0},{wz:0}) k -1 net {net.HeightAt(x, z):0.00}";
            return $"({wx:0},{wz:0}) net {net.HeightAt(x, z):0.00} relief {NetRelief(m, k, dr, GridBil(tG, x, z)):0.00} grid carve {GridBil(chG, x, z):0.00} t {GridBil(tG, x, z):0.0} k {k} line {lineOf[k]} kind {rKind[k]} dr {dr:0.0} rav {rRav[k]:0.00} carved {NetCarved(x, z):0.00} height {HeightM(x, z):0.00} lake {net.WaterAt(x, z):0.00}";
        }
        float NetCarved(float x, float z)
        {
            float h = net.HeightAt(x, z), h0 = h;
            // B2 walk: the map (2 km round the pond) ends ~1 km out; the relief and the carve fade out over its last 100 m, a wall otherwise
            float edge = Mathf.Min(Mathf.Min((float)(x - o.x), (float)((float)(o.x + (float)(N * Cell)) - x)), Mathf.Min((float)(z - o.y), (float)((float)(o.y + (float)(N * Cell)) - z))), ef = Smooth(12f, 112f, edge);
            if (ef <= 0f) return h;
            NetNearest(x, z, out int k, out float dr); if (k < 0) return h;
            var m = new Vector2(x, z);
            h = (float)(h+(NetRelief(m, k, dr, GridBil(tG, x, z))));
            float ch = GridBil(chG, x, z);
            if (dr < (float)(rHalf[k] + 8f) && rRav[k] < 0.5f) ch = Mathf.Min(ch, (float)((float)(LineLevel(k, m) - rCarve[k]) + (float)(S.bankRise * Mathf.Pow(Mathf.Max((float)(dr - rHalf[k]), 0f), S.bankPower))));
            // SHORE-2: a junction's one shape carved as an arm's channel is (its bed, then its bank past the bed)
            if (JuncField(m, false, out float jd, out float jl, out float jw, out float jb))
                ch = Mathf.Min(ch, (float)((float)(jl - jw) + (float)(S.bankRise * Mathf.Pow(Mathf.Max((float)(jd + jb), 0f), S.bankPower))));
            float hc = Mathf.Min(h, ch);
            if (rRav[k] > 0.001f && dr < S.netRavineHalfM)
            {
                float rv = (float)(h - (float)(S.netRavineDepth * Sq(Mathf.Max(0f, (float)(1f - (float)(dr / Mathf.Max(1f, S.netRavineHalfM)))))));
                hc = Mathf.Min(hc, SM.Lerp(hc, rv, rRav[k]));
            }
            // LAND-12K-1: no bank, junction or ravine cuts the start's level circle; past it the ground runs down to the channel over 28 m
            if (S.land12k && hc < h)
            {
                float dh = Mathf.Sqrt((float)(Sq((float)(x - net.StartX)) + Sq((float)(z - net.StartZ)))), r0 = (float)(net.S.startFlatR + 2f);
                if (dh < (float)(r0 + 28f)) hc = SM.Lerp(hc, h, Smooth((float)(r0 + 28f), r0, dh));
            }
            return ef >= 1f ? hc : SM.Lerp(h0, hc, ef);
        }
        // the floor's relief (raised only): knolls, rolling, a terrace on each side of the river in patches; none by the pond, fading up
        // the walls and into the net's lakes
        float NetRelief(Vector2 m, int k, float dr, float t)
        {
            float clear = (float)(Smooth(reliefR, (float)(reliefR + S.reliefClearM), SM.Mag((m - pcM))) * Smooth(60f, 0f, t));
            if (clear <= 0.001f) return 0f;
            float lake = net.WaterAt(m.x, m.y); if (lake > 0f) clear = (float)(clear*(Smooth(0.3f, 0f, lake))); if (clear <= 0.001f) return 0f;
            float n = (float)((float)(Noise.Fbm(Seed + 21, m.x, m.y, (float)(1f / Mathf.Max(10f, S.knollSizeM)), 2) * 1.5f) + 0.5f);
            float kn = (float)(S.knollM * Sq((float)(Mathf.Max(0f, (float)(n - ((float)(1f - S.knollShare)))) / Mathf.Max(0.05f, S.knollShare))));
            // B2 walk: one terrace noise for both sides (the side of the nearest line flipped where the nearest line switched: a step)
            const int rs = 0;
            float edge = (float)(SM.Lerp(S.terraceFromRiverM.x, S.terraceFromRiverM.y, Mathf.Clamp01((float)((float)(Noise.Fbm(Seed + 69 + rs, m.x, m.y, 1f / 220f, 2) * 1.5f) + 0.5f))) + (float)(25f * Noise.Fbm(Seed + 25, m.x, m.y, 1f / 60f, 2)));
            float ter = (float)((float)(S.terraceM * Smooth(-0.1f, 0.35f, (float)(Noise.Fbm(Seed + 70 + rs, m.x, m.y, 1f / 180f, 2) * 2.5f))) * Smooth((float)(edge - (float)(S.terraceRiserM * 0.5f)), (float)(edge + (float)(S.terraceRiserM * 0.5f)), dr));
            float roll = (float)(S.rollM * Mathf.Pow(Mathf.Clamp01((float)((float)(Noise.Fbm(Seed + 23, m.x, m.y, (float)(1f / Mathf.Max(20f, S.rollSizeM)), 3) * 1.5f) + 0.5f)), 1.5f));
            return (float)(((float)((float)(kn + ter) + roll)) * clear);
        }
        // the water on a line: the river open where fast or on riffles, frozen between; a creek frozen; none on a ravine or a steep bed
        float NetRiverLevel(Vector2 m, ref float depthShare, ref float iceM, ref float snowShare)
        {
            NetNearest(m.x, m.y, out int k, out float dr);
            // SHORE-2: inside a junction's shape its own level rules (the arms' levels eased between), past it the lines' as before
            if (JuncField(m, true, out float jd, out float jl, out float jw, out _, out int jk) && jd < 0f)
            {
                float jlvl = jl;
                if (NoHangCut) { depthShare = 1f; return jlvl; }
                {
                    float hg = HeightM(m.x, m.y), e = (float)(jlvl - hg); if (e <= 0f) return jlvl;
                    float wd = Mathf.Max(0.05f, jw), depth = e <= wd ? e : (float)(wd * Mathf.Max(0f, (float)(1f - (float)(((float)(e - wd)) / wd))));
                    float s = Mathf.Clamp01((float)(-jd / HangFadeM)); depth = (float)(depth*((float)((float)(s * s) * ((float)(3f - (float)(2f * s))))));
                    if (depth > 0.001f)
                    {
                        jlvl = (float)(hg + depth); depthShare = 1f;
                        if (jk >= 0 || k >= 0) { bool jo = OpenAt(jk >= 0 ? jk : k, m);
                            if (S.riverIce && !jo) { iceM = (float)(S.riverIceThickness * MouthShare(m)); snowShare = IceSnow(m, 0.5f, iceM); } }
                        return jlvl;
                    }
                }
            }
            // B2 walk: the nearest line can be a dry one (a ravine, a steep stretch) beside a wet channel's bed (at a junction): the
            // nearest wet line round it then, a hole in the ice otherwise (seed 3, (298,-253): 0.6 m down to the bed, ice all round)
            // (a wet line is no nearer than the nearest line: past the widest wet reach there is none, and the search is skipped)
            if (!WetAt(k, dr)) { if (k < 0 || dr >= MaxWetReach()) return GroundData.NoWater; k = NetNearestWet(m, out dr); if (k < 0) return GroundData.NoWater; }
            // HANG-1 (seed 2 walk, 12-15): a borrowed wet line (the fallback above) or the wide reach beside a dry steep stretch laid
            // the line's level over a side hollow 1.3 m below: a frozen sheet hanging in the air, an ice cliff for its edge. A hard cut
            // only moves the cliff, so the depth runs out to nothing instead: in full to the line's own depth over the ground, then
            // thinning to none at twice that, and thinning to none over the reach's last HangFadeM. The surface then meets the ground.
            float lvl = (float)((float)(LineLevel(k, m) - rCarve[k]) + rWet[k]);
            // RAPIDS-1: on a rapid the bed under the line can lie metres under the line's smoothed level (the steep reach): the water is
            // a thin sheet rWet over the bed at the line's middle, not the smoothed level (which the taper below would cut away). The same
            // on the run-in and run-out (slope over SheetFromSlope): flat pools keep their depth
            if (rRapid[k] || rSlope[k] > SheetFromSlope) { var f = Foot(m, k); lvl = Mathf.Min(lvl, (float)(HeightM(f.x, f.y) + rWet[k])); }
            if (!NoHangCut)
            {
                float hg = HeightM(m.x, m.y), e = (float)(lvl - hg); if (e <= 0f) return lvl;
                float wd = Mathf.Max(0.05f, rWet[k]), depth = e <= wd ? e : (float)(wd * Mathf.Max(0f, (float)(1f - (float)(((float)(e - wd)) / wd))));
                float reach = WetReach(k), s = Mathf.Clamp01((float)(((float)(reach - dr)) / HangFadeM)); depth = (float)(depth*((float)((float)(s * s) * ((float)(3f - (float)(2f * s))))));
                if (depth <= 0.001f) return GroundData.NoWater;
                lvl = (float)(hg + depth);
            }
            depthShare = 1f;
            bool open = OpenAt(k, m);
            if (S.riverIce && !open) { iceM = (float)(S.riverIceThickness * MouthShare(m)); snowShare = IceSnow(m, 0.5f, iceM); }
            return lvl;
        }
        // SHORE-2 (director's junction sketch 12-16): where a line ends into another the nearest line decided the water and the carve,
        // so the banks met in straight seams on the lines' midway edges, and an end line that stopped short of the other left dry
        // ground between (seed 1: ~15 m, flat wedges each side). In a disc round each junction the arms and a piece joining the end
        // to the other line are one shape: a smooth union of their wet reaches (rounded by JuncBlendM: one curve from arm to arm, the
        // wedges water, the point of land between two arms rounded), its level the arms' own eased between them. The rounding fades
        // out over the disc's last JuncFadeM, where the shape is the lines' own again.
        struct Junc { public Vector2 A, B, C; public int E, Q; public float R; }
        Junc[] juncs = new Junc[0];
        const float JuncBlendM = 12f; // (guess) the union's rounding
        const float JuncDiscM = 30f, JuncFadeM = 10f; // (guess) the disc past the joining piece's middle, and its fading edge
        const int JuncWin = 25; // line points (2 m) either way of the end and of the point it joins, to cover the disc
        bool LineWet(int k) => rWet[k] > 0.05f && rRav[k] < 0.5f && !rFall[k];
        void BuildJunctions()
        {
            var l = new List<Junc>();
            for (int k = 0; k < river.Length; k++)
            {
                bool first = k == 0 || lineOf[k - 1] != lineOf[k], last = k == river.Length - 1 || lineOf[k + 1] != lineOf[k];
                if (!first && !last || !LineWet(k)) continue;
                int bi = -1; float bd = 25f;
                for (int q = 0; q < river.Length; q++) { if (lineOf[q] == lineOf[k] || !LineWet(q)) continue; float d = SM.Mag((river[q] - river[k])); if (d < bd) { bd = d; bi = q; } }
                if (bi < 0) continue;
                var c = (river[k] + river[bi]) * 0.5f;
                l.Add(new Junc { A = river[k], B = river[bi], C = c, E = k, Q = bi, R = (float)((float)(bd * 0.5f) + JuncDiscM) });
            }
            juncs = l.ToArray();
        }
        public int JunctionCount => juncs.Length;
        [System.ThreadStatic] static List<(int line, int a, int b)> jWin;
        // the union's distance past its wet edge (under 0 = inside), its level, its depth (rWet) and its reach past the bed (bw)
        bool JuncField(Vector2 m, bool sheet, out float d, out float lvl, out float wet, out float bw) => JuncField(m, sheet, out d, out lvl, out wet, out bw, out _);
        // kw: the arm's line point that decides open or frozen here (the nearest arm by a distance shaken by a noise of the place:
        // the nearest line alone gave a straight seam on the arms' midway edge)
        bool InJunction(Vector2 m) { if (ShoreBefore) return false; foreach (var j in juncs) if (SM.Sqr((m - j.C)) < (float)(j.R * j.R)) return true; return false; }
        bool JuncField(Vector2 m, bool sheet, out float d, out float lvl, out float wet, out float bw, out int kw)
        {
            kw = -1; d = 1e9f; lvl = 0f; wet = 0f; bw = 0f; if (juncs.Length == 0 || ShoreBefore) return false;
            float fade = 0f; jWin ??= new List<(int, int, int)>(); jWin.Clear();
            float dc = 1e9f, wc = 0f, bc = 0f, tc = 0f; bool anyCap = false; Junc jc = default;
            foreach (var j in juncs)
            {
                float dist = SM.Mag((m - j.C)); if (dist >= j.R) continue;
                fade = Mathf.Max(fade, Smooth(j.R, (float)(j.R - JuncFadeM), dist));
                AddWin(j.E); AddWin(j.Q);
                // the joining piece: from the end's reach to the other's
                var ab = j.B - j.A; float t = SM.Sqr(ab) > 1e-6f ? Mathf.Clamp01((float)(SM.Dot(m - j.A, ab) / SM.Sqr(ab))) : 0f;
                float ra = WetReach(j.E), rb = WetReach(j.Q), dd = (float)(SM.Mag((m - (j.A + ab * t))) - SM.Lerp(ra, rb, t));
                if (dd < dc) { dc = dd; anyCap = true; jc = j; tc = t; wc = SM.Lerp(rWet[j.E], rWet[j.Q], t); bc = SM.Lerp((float)(ra - rHalf[j.E]), (float)(rb - rHalf[j.Q]), t); }
            }
            if (fade <= 0f) return false;
            float kk = (float)(JuncBlendM * fade), T = Mathf.Max(0.5f, (float)(kk * 0.5f));
            // the components: the joining piece, and each line's window (the nearest wet segment)
            System.Span<float> cd = stackalloc float[9], cl = stackalloc float[9], cw = stackalloc float[9], cb = stackalloc float[9];
            System.Span<int> ck = stackalloc int[9]; int n = 0;
            if (anyCap) { cd[n] = dc; ck[n] = -1; cw[n] = wc; cb[n] = bc; n++; }
            foreach (var w in jWin)
            {
                if (n >= 9) break; float bd2 = 1e9f; int bk = -1;
                for (int s = w.a; s < w.b; s++)
                {
                    if (lineOf[s] != lineOf[s + 1]) continue;
                    var ab = river[s + 1] - river[s]; float l = SM.Sqr(ab), t = l > 1e-6f ? Mathf.Clamp01((float)(SM.Dot(m - river[s], ab) / l)) : 0f;
                    int ks = t < 0.5f ? s : s + 1; if (!LineWet(ks)) continue;
                    float dd = (float)(SM.Mag((m - (river[s] + ab * t))) - WetReach(ks)); if (dd < bd2) { bd2 = dd; bk = ks; }
                }
                if (bk < 0) continue;
                cd[n] = bd2; ck[n] = bk; cw[n] = rWet[bk]; cb[n] = (float)(WetReach(bk) - rHalf[bk]); n++;
            }
            if (n == 0) return false;
            // the levels last: the sheet's reads the ground, whose carve comes back here (jWin is spent by now)
            { float bs = 1e9f; for (int i = 0; i < n; i++) { float sh = (float)(cd[i] + (float)(IceSeamShakeM * Noise.Fbm(Seed + 141 + 7 * i, m.x, m.y, 0.5f / IceSeamSizeM, 1))); if (sh < bs) { bs = sh; kw = ck[i] >= 0 ? ck[i] : (tc < 0.5f ? jc.E : jc.Q); } } }
            for (int i = 0; i < n; i++) cl[i] = ck[i] < 0 ? SM.Lerp(Lv(jc.E, jc.A, sheet), Lv(jc.Q, jc.B, sheet), tc) : Lv(ck[i], m, sheet);
            float dmin = 1e9f; for (int i = 0; i < n; i++) dmin = Mathf.Min(dmin, cd[i]);
            d = cd[0];
            for (int i = 1; i < n; i++)
            {
                if (kk <= 1e-3f) { d = Mathf.Min(d, cd[i]); continue; }
                float h = Mathf.Clamp01((float)(0.5f + (float)((float)(0.5f * ((float)(cd[i] - d))) / kk))); d = (float)(SM.Lerp(cd[i], d, h) - (float)((float)(kk * h) * ((float)(1f - h))));
            }
            float ws = 0f;
            for (int i = 0; i < n; i++) { float w = Mathf.Exp((float)(-((float)(cd[i] - dmin)) / T)); ws = (float)(ws+(w)); lvl = (float)(lvl+((float)(w * cl[i]))); wet = (float)(wet+((float)(w * cw[i]))); bw = (float)(bw+((float)(w * cb[i]))); }
            lvl = (float)(lvl/(ws)); wet = (float)(wet/(ws)); bw = (float)(bw/(ws));
            return true;
            void AddWin(int k0)
            {
                int ln = lineOf[k0], a = Mathf.Max(0, k0 - JuncWin), b = Mathf.Min(river.Length - 1, k0 + JuncWin);
                for (int i = 0; i < jWin.Count; i++) if (jWin[i].line == ln) { jWin[i] = (ln, Mathf.Min(jWin[i].a, a), Mathf.Max(jWin[i].b, b)); return; }
                jWin.Add((ln, a, b));
            }
        }
        // a line point's water level at m (sheet: on a rapid or a steep run, a sheet rWet over the bed, as NetRiverLevel; the carve
        // reads the line's level alone: the bed under it is the line's own)
        float Lv(int k, Vector2 m, bool sheet)
        {
            float lvl = (float)((float)(LineLevel(k, m) - rCarve[k]) + rWet[k]);
            if (sheet && (rRapid[k] || rSlope[k] > SheetFromSlope)) { var f = Foot(m, k); lvl = Mathf.Min(lvl, (float)(HeightM(f.x, f.y) + rWet[k])); }
            return lvl;
        }
        // SHORE-3 (Lead 12-16: the frozen reach met the open rapid in a hard straight cut across the river): the line point that
        // decides open or frozen is moved along its line by a noise of the place (up to IceSeamJitter points, 2 m each, either way),
        // so the ice ends in a ragged edge across the water, not a straight line
        public static bool ShoreBefore = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-shoreBefore") >= 0; // SHORE-2/3's before (no junction shape, straight ice seams), for the proof (editor tools only)
        const int IceSeamJitter = 5; // (guess) +-10 m
        const float IceSeamSizeM = 5f; // (guess) the ragged edge's bays
        const float IceSeamShakeM = 6f; // (guess) at a junction: how far the arms' distances are shaken to pick which decides
        const float IceSeamAlong = 0.03f; // (guess) the shift's change along the line, noise units a point: 5 x 2 x ~2 x 0.03 < 1 point
        const float IcePoolMinM = 4f; // (guess) an open run shorter than this freezes over (the body is ~0.6 m)
        bool OpenRawPoint(int k) => rRapid[k] || rKind[k] == 0 && (rSlope[k] >= S.riverOpenSlope || Mathf.Clamp01((float)((float)(Noise.Fbm(Seed + 101, river[k].x, river[k].y, (float)(1f / Mathf.Max(5f, S.riffleSizeM)), 2) * 1.5f) + 0.5f)) > (float)(1f - S.riffleShare));
        bool[] openPts;
        bool OpenPoint(int k)
        {
            if (ShoreBefore || k < 0) return k >= 0 && OpenRawPoint(k);
            if (openPts == null || openPts.Length != river.Length)
            {
                var o = new bool[river.Length]; for (int i = 0; i < o.Length; i++) o[i] = OpenRawPoint(i);
                for (int i = 0; i < o.Length;)
                {
                    if (!o[i]) { i++; continue; }
                    int j = i; float len = 0f; while (j + 1 < o.Length && o[j + 1] && lineOf[j + 1] == lineOf[i] && !RiverBreak(j)) { len = (float)(len+(SM.Mag((river[j + 1] - river[j])))); j++; }
                    if ((float)(len + 2f) < IcePoolMinM) for (int q = i; q <= j; q++) o[q] = false;
                    i = j + 1;
                }
                openPts = o;
            }
            return openPts[k];
        }
        // SHORE-3b (Lead 12-16: small open pools inside the ice are a walk trap, you drop to the bed): the shift is a noise of the place
        // ACROSS the line (t) that changes only slowly ALONG it (under a point per point), so k + shift only grows along the line and each
        // seam is one ragged line across the water (bays, no islands); open runs under IcePoolMinM freeze over (OpenPoint)
        bool OpenAt(int k, Vector2 m)
        {
            if (ShoreBefore || k < 0) return OpenPoint(k);
            var tg = rTan[k]; var o = m - river[k]; float t = (float)((float)(tg.x * o.y) - (float)(tg.y * o.x));
            // the place's own position along the line (not the nearest point's: its 2 m steps cut the seam's peaks into specks)
            int k1 = Mathf.Min(k + 1, river.Length - 1), k0 = k1 - 1; float sp = Mathf.Max(0.5f, SM.Mag((river[k1] - river[k0]))), along = (float)(k + (float)(SM.Dot(o, tg) / sp));
            int kj = Mathf.RoundToInt((float)(along + (float)(Mathf.Clamp((float)(Noise.Fbm(Seed + 131, t, (float)((float)(along * IceSeamAlong) * IceSeamSizeM), 1f / IceSeamSizeM, 1) * 2f), -1f, 1f) * IceSeamJitter)));
            kj = Mathf.Clamp(kj, 0, river.Length - 1);
            while (kj > k && lineOf[kj] != lineOf[k]) kj--; while (kj < k && lineOf[kj] != lineOf[k]) kj++;
            return OpenPoint(kj);
        }
        float maxWetReach = -1f;
        float MaxWetReach()
        {
            if (maxWetReach >= 0f) return maxWetReach; float r = 0f;
            for (int k = 0; k < rHalf.Length; k++) if (rWet[k] > 0.05f && rRav[k] < 0.5f) r = Mathf.Max(r, WetReach(k));
            return maxWetReach = r;
        }
        bool WetAt(int k, float dr) => k >= 0 && rWet[k] > 0.05f && rRav[k] < 0.5f && !rFall[k] && dr < WetReach(k);
        // the nearest line point that carries water here: every line point nearest a cell of the 4 x 4 round m, the exact distance to
        // its line's pieces 16 m either way
        int NetNearestWet(Vector2 p, out float dBest)
        {
            dBest = 1e9f; int best = -1; if (nearRiver == null) return -1;
            int i0 = Mathf.FloorToInt((float)((float)(((float)(p.x - o.x)) / Cell) - 0.5f)), j0 = Mathf.FloorToInt((float)((float)(((float)(p.y - o.y)) / Cell) - 0.5f));
            for (int j = j0 - 1; j <= j0 + 2; j++)
                for (int i = i0 - 1; i <= i0 + 2; i++)
                {
                    if (i < 0 || j < 0 || i >= N || j >= N) continue; int kk = nearRiver[j * N + i]; if (kk < 0) continue;
                    int a = Mathf.Max(0, kk - 8), b = Mathf.Min(river.Length - 1, kk + 8);
                    for (int s = a; s < b; s++)
                    {
                        if (lineOf[s] != lineOf[s + 1]) continue;
                        var ab = river[s + 1] - river[s]; float l = SM.Sqr(ab), t = l > 1e-6f ? Mathf.Clamp01((float)(SM.Dot(p - river[s], ab) / l)) : 0f;
                        float d = SM.Mag((p - (river[s] + ab * t))); int ks = t < 0.5f ? s : s + 1;
                        if (d < dBest && WetAt(ks, d)) { dBest = d; best = ks; }
                    }
                }
            return best;
        }
        float NetShoreLevel(Vector2 m)
        {
            NetNearest(m.x, m.y, out int k, out float dr);
            return k >= 0 && rWet[k] > 0.05f && rRav[k] < 0.5f && dr < (float)(rHalf[k] + 20f) ? (float)((float)(LineLevel(k, m) - rCarve[k]) + rWet[k]) : GroundData.NoWater;
        }
        Vector2 NetDown(Vector2 m) { NetNearest(m.x, m.y, out int k, out _); return k >= 0 ? rTan[k] : -Up; }
        SubBiome NetSubFar(Vector2 m)
        {
            float gx = (float)(net.HeightAt((float)(m.x + 5f), m.y) - net.HeightAt((float)(m.x - 5f), m.y)), gz = (float)(net.HeightAt(m.x, (float)(m.y + 5f)) - net.HeightAt(m.x, (float)(m.y - 5f)));
            float deg = (float)(Mathf.Atan((float)(Mathf.Sqrt((float)((float)(gx * gx) + (float)(gz * gz))) / 10f)) * Mathf.Rad2Deg);
            return deg > S.subs.sideFromDeg ? SubBiome.Side : SubBiome.Burned;
        }
        // VALLEY-NET-1 stage B stills (world metres): the nearest 3- or 4-way junction past 60 m, and the nearest hanging step (a line
        // falling 12 m or more in 50 m) with the steepest ground on its bed (walkable there or not)
        public bool NetJunctionNear(out Vector2 at, out int arms)
        {
            at = default; arms = 0; if (net == null) return false; float bd = float.MaxValue; var lo = o - SpawnM; float span = (float)(N * Cell);
            foreach (var jn in net.Junctions)
            {
                if (!jn.Major || jn.Arms < 3) continue; var p = new Vector2(jn.X, jn.Z) - SpawnM;
                if (p.x < (float)(lo.x + 100f) || p.y < (float)(lo.y + 100f) || p.x > (float)((float)(lo.x + span) - 100f) || p.y > (float)((float)(lo.y + span) - 100f)) continue;
                float d = SM.Sqr(p); if (d < 3600f || d >= bd) continue; bd = d; at = p; arms = jn.Arms;
            }
            return bd < float.MaxValue;
        }
        public bool NetStepNear(out Vector2 top, out Vector2 foot, out float drop, out float steepDeg)
        {
            top = foot = default; drop = 0f; steepDeg = 0f; if (net == null) return false; float best = float.MaxValue; int kb = -1;
            for (int k = 0; k + 25 < river.Length; k++)
            {
                if (lineOf[k] != lineOf[k + 25]) continue; float dd = (float)(rLevel[k] - rLevel[k + 25]); if (dd < 12f) continue;
                float dist = SM.Sqr((river[k] - SpawnM)); if (dist < best) { best = dist; kb = k; drop = dd; }
            }
            if (kb < 0) return false;
            top = river[kb] - SpawnM; foot = river[kb + 25] - SpawnM;
            for (int k = kb; k < kb + 25; k++) { float a = HeightM(river[k].x, river[k].y), b = HeightM(river[k + 1].x, river[k + 1].y); steepDeg = Mathf.Max(steepDeg, (float)(Mathf.Atan((float)(Mathf.Abs((float)(a - b)) / Mathf.Max(0.1f, SM.Mag((river[k + 1] - river[k]))))) * Mathf.Rad2Deg)); }
            return true;
        }
        // WIDTH-1 proof (director 12-15): every line's points (map metres), half width and drained area for the pictures, and the
        // count of steps where the width narrows or the level rises downstream: along each line, at each junction (every line in
        // vs the line out) and where a cut side arm meets its bigger arm. 0 and 0 expected.
        public Vector2[][] ProofP { get; private set; } public float[][] ProofHalf { get; private set; } public float[][] ProofArea { get; private set; }
        public string WidthProof { get; private set; } = "";
        public static bool NoHangCut; // HANG-1's before, for the proof (editor tools only)
        const float HangFadeM = 4f; // the reach's last metres, where the line's water thins to nothing
        public static bool NoCrossCut; // CROSS-1's before, for the proof (editor tools only)
        static long GridKey(Vector2 p, float c) => Mathf.FloorToInt((float)(p.x / c)) + Mathf.FloorToInt((float)(p.y / c)) * 100000L;
        static Dictionary<long, List<int>> SegGrid(Vector2[] P, float c)
        {
            var g = new Dictionary<long, List<int>>();
            for (int q = 0; q < P.Length; q++) { long k = GridKey(P[q], c); if (!g.TryGetValue(k, out var l)) g[k] = l = new List<int>(); l.Add(q); }
            return g;
        }
        static bool SegCross(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
        {
            float Cr(Vector2 u, Vector2 v) => (float)((float)(u.x * v.y) - (float)(u.y * v.x));
            Vector2 r = b - a, s = d - c; float den = Cr(r, s); if (Mathf.Abs(den) < 1e-9f) return false;
            float t = (float)(Cr(c - a, s) / den), u2 = (float)(Cr(c - a, r) / den); return t > 0f && t < 1f && u2 > 0f && u2 < 1f;
        }
        void WidthProofOf(int L, Vector2[][] P, float[][] half, float[][] area, float[][] lv, int[] cutInto)
        {
            ProofP = P; ProofHalf = half; ProofArea = area;
            const float wEps = 1e-3f, lEps = 1e-4f;
            int steps = 0, narrow = 0, up = 0, junctions = 0, jNarrow = 0, jUp = 0, cuts = 0, cNarrow = 0, cUp = 0; float worstN = 0f, worstU = 0f, maxHalf = 0f, maxArea = 0f;
            var ins = new Dictionary<int, List<int>>(); var outs = new Dictionary<int, List<int>>();
            for (int li = 0; li < L; li++)
            {
                var h = half[li]; if (h == null || P[li] == null) continue; var v = lv[li];
                for (int q = 0; q + 1 < h.Length; q++)
                {
                    steps++; maxHalf = Mathf.Max(maxHalf, h[q + 1]); maxArea = Mathf.Max(maxArea, area[li][q + 1]);
                    if (h[q + 1] < (float)(h[q] - wEps)) { narrow++; worstN = Mathf.Max(worstN, (float)(h[q] - h[q + 1])); }
                    if (v[q + 1] > (float)(v[q] + lEps)) { up++; worstU = Mathf.Max(worstU, (float)(v[q + 1] - v[q])); }
                }
                var ln = net.Rivers[li];
                if (ln.From >= 0) { if (!outs.TryGetValue(ln.From, out var o)) outs[ln.From] = o = new List<int>(); o.Add(li); }
                if (ln.To >= 0 && cutInto[li] < 0) { if (!ins.TryGetValue(ln.To, out var i2)) ins[ln.To] = i2 = new List<int>(); i2.Add(li); }
                if (cutInto[li] >= 0 && P[cutInto[li]] != null)
                {
                    var mp = P[cutInto[li]]; var end = P[li][h.Length - 1]; int bq = 0; float bd = float.MaxValue;
                    for (int q = 0; q < mp.Length; q++) { float d = SM.Sqr((mp[q] - end)); if (d < bd) { bd = d; bq = q; } }
                    int nq = Mathf.Min(bq + 1, mp.Length - 1); cuts++; // the bigger arm just below where the side arm meets it
                    if (half[cutInto[li]][nq] < (float)(h[h.Length - 1] - wEps)) { cNarrow++; worstN = Mathf.Max(worstN, (float)(h[h.Length - 1] - half[cutInto[li]][nq])); }
                    if (lv[cutInto[li]][nq] > (float)(v[v.Length - 1] + lEps)) { cUp++; worstU = Mathf.Max(worstU, (float)(lv[cutInto[li]][nq] - v[v.Length - 1])); }
                }
            }
            foreach (var kv in outs)
            {
                if (!ins.TryGetValue(kv.Key, out var inl)) continue;
                foreach (int ol in kv.Value) foreach (int il in inl)
                {
                    junctions++; var hi = half[il]; var vi = lv[il];
                    if (half[ol][0] < (float)(hi[hi.Length - 1] - wEps)) { jNarrow++; worstN = Mathf.Max(worstN, (float)(hi[hi.Length - 1] - half[ol][0])); }
                    if (lv[ol][0] > (float)(vi[vi.Length - 1] + lEps)) { jUp++; worstU = Mathf.Max(worstU, (float)(lv[ol][0] - vi[vi.Length - 1])); }
                }
            }
            // CROSS-1: two lines' centres crossing anywhere, except within 30 m of a junction both touch (they meet there by design)
            int crossings = 0; var grids = new Dictionary<long, List<int>>[L];
            var nodeAt = new Dictionary<int, Vector2>();
            for (int li = 0; li < L; li++) if (P[li] != null) { grids[li] = SegGrid(P[li], 16f); var ln = net.Rivers[li]; if (ln.From >= 0) nodeAt[ln.From] = P[li][0]; }
            for (int li = 0; li < L; li++)
            {
                var A = P[li]; if (A == null) continue; var la = net.Rivers[li];
                for (int lj = li + 1; lj < L; lj++)
                {
                    var Bp = P[lj]; if (Bp == null) continue; var lb = net.Rivers[lj]; var g = grids[lj];
                    for (int q = 0; q + 1 < A.Length; q++)
                    {
                        long key = GridKey(A[q], 16f); bool hit = false;
                        for (int dj = -1; dj <= 1 && !hit; dj++) for (int di = -1; di <= 1 && !hit; di++)
                        {
                            if (!g.TryGetValue(key + di + dj * 100000L, out var lst)) continue;
                            foreach (int b in lst)
                            {
                                if (b + 1 >= Bp.Length || !SegCross(A[q], A[q + 1], Bp[b], Bp[b + 1])) continue;
                                bool nearNode = false;
                                foreach (int nd in new[] { la.From, la.To, cutInto[li] == lj ? -2 : -3 })
                                {
                                    if (nd == -2) { if (SM.Mag((A[A.Length - 1] - A[q])) < 30f) nearNode = true; continue; }
                                    if (nd < 0 || !(nd == lb.From || nd == lb.To) || !nodeAt.TryGetValue(nd, out var np)) continue;
                                    if (SM.Mag((np - A[q])) < 30f) nearNode = true;
                                }
                                if (cutInto[lj] == li && SM.Mag((Bp[Bp.Length - 1] - Bp[b])) < 30f) nearNode = true;
                                if (!nearNode) { crossings++; hit = true; break; }
                            }
                        }
                    }
                }
            }
            WidthProof = $"crossings {crossings}; {(S.netWidthFromArea ? "width by area" : "B2 classes")}: {steps} steps along {L} lines: narrowing {narrow}, uphill {up}; {junctions} junction pairs: narrowing {jNarrow}, uphill {jUp}; " +
                         $"{cuts} side arms into a bigger arm: narrowing {cNarrow}, uphill {cUp}; worst narrowing {worstN:0.000} m, worst rise {worstU:0.0000} m; widest half {maxHalf:0.0} m at most {(float)(maxArea / 1e6f):0.0} km2";
        }

        public string NetDescribe()
        {
            if (net == null) return "hand-built valley";
            float rk = 0f, ck = 0f, vk = 0f; for (int k = 0; k + 1 < river.Length; k++) { if (RiverBreak(k)) continue; float l = SM.Mag((river[k + 1] - river[k])); if (rKind[k] == 0) rk = (float)(rk+(l)); else if (rKind[k] == 1) ck = (float)(ck+(l)); else vk = (float)(vk+(l)); }
            int lakes = 0; foreach (var w in waters) if (w.Kind == WaterKind.NetLake) lakes++;
            return $"net seed {Seed} (used {net.UsedSeed}, tries {net.Tries}): built {netBuildMs:0} ms, {net.Rivers.Count} lines; in the map river {(float)(rk / 1000f):0.0} km, creeks {(float)(ck / 1000f):0.0} km, ravines {(float)(vk / 1000f):0.0} km; " +
                   $"{lakes} net lakes, {Oxbows.Count} oxbows, beaver {(float.IsNaN(Beaver.x) ? "none" : "yes")}; {(S.netHomeAtStart ? "no pond (home at the start)" : $"pond {(float)(waters[0].Rx * 2f):0} x {(float)(waters[0].Ry * 2f):0} m {(pondOnCreek ? "on a creek" : "a cut-off")}")}, spawn {spawnFromMain:0} m from the river; {mouths.Count} mouths";
        }
    }
}
#endif
