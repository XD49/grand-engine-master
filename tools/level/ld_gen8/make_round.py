# Turns a copy of the game's ValleyNet.cs into the round 8 km version (LD-MAP8-1). python make_round.py <ValleyNet.cs in> <out>. With roundR = 0 nothing changes.
import sys
t=open(sys.argv[1],encoding='utf-8-sig').read().replace('\r\n','\n')
def r(a,b,n=1):
    global t
    assert t.count(a)==n,(t.count(a),a[:90]); t=t.replace(a,b)
r("        public float startAtR = 400f;","""        // MAP8 (Level Designer): the round world. The land is a rough circle; past it flat, low, deep snow. Every river leaves where it meets the edge
        public float roundR = 0f;             // base radius of the land, m (0 = the square world, as before)
        public float roundFadeM = 800f;       // the land sinks to the flat over this, m
        public float roundWobbleM = 300f;     // the edge wanders in and out by up to this, m
        public float roundWobbleSizeM = 1500f; // the size of its bays, m
        public float roundGiantClearM = 500f; // a giant near the edge pushes it out: this much land past the giant's foot, m
        public bool trunk = true;             // one broad winding valley crosses the land from gap to gap; the side valleys join it (false = short rivers all round)
        public float trunkLow = 0.12f;        // the uplift along it, share of the land's
        public float trunkHalfM = 120f;       // its low belt's half width, m
        public float trunkWideM = 900f;       // ...rising to the full uplift this far from its middle, m
        public float trunkBendM = 750f;       // it wanders by up to about this, m
        public float roundRim = 0.35f;        // hills near the edge: extra uplift (x uplift), coming and going round the circle
        public float roundRise = 0.02f;       // the whole land climbs inland by this much per m, so the trunk valley runs out to the edge instead of lying dead flat
        public float roundRiseMaxM = 70f;     // ...up to this, m
        public float roundTilt = 0.004f;      // starting tilt toward the trunk valley
        public float startInlandM = 2000f;    // the start at least this far from the flat snow, m (gives way 250 m at a time if no spot is found)
        public float startAtR = 400f;""")
r("        void Build(int seed)\n","""        // MAP8: metres of land left before the flat snow at a place (0 or less = outside)
        bool[] sea, off; public float[] Inland8 => inland; float[] inland, gateX, gateZ, pathD, pathU;
        bool Out(int i) => i == Outlet || (sea != null && sea[i]) || (off != null && off[i]);
        float Inland(float x, float z)
        {
            float c = (float)(S.worldM * 0.5f), dx = (float)(x - c), dz = (float)(z - c), d = Sqrtf((float)((float)(dx * dx) + (float)(dz * dz)));
            float w = Clamp((float)(2.2f * Fbm(bSeed + 71, x, z, (float)(1f / S.roundWobbleSizeM), 3)), -1f, 1f);
            float v = (float)((float)((float)(S.roundR + S.roundFadeM) + (float)(w * S.roundWobbleM)) - d);
            foreach (var g in S.giants)
            {
                float ex = (float)(x - (float)(g.x * S.worldM)), ez = (float)(z - (float)(g.z * S.worldM));
                float e = (float)((float)((float)(g.radiusM + S.roundGiantClearM) + (float)(w * S.roundWobbleM)) - Sqrtf((float)((float)(ex * ex) + (float)(ez * ez)))); if (e > v) v = e;
            }
            float b = (float)(Math.Min(Math.Min(x, (float)(S.worldM - x)), Math.Min(z, (float)(S.worldM - z))) - (float)(2f * Cell)); // always some flat before the grid ends
            return v < b ? v : b;
        }

        void Build(int seed)
""")
r("            Outlet = oz * N + ox; kf","""            sea = null; inland = null;
            float W0 = S.worldM;
            if (S.roundR > 0f)
            {
                sea = new bool[n2]; inland = new float[n2];
                for (int i = 0; i < n2; i++) { inland[i] = Inland(X(i), Z(i)); sea[i] = inland[i] <= 0f; }
            }
            pathD = null;
            if (S.roundR > 0f && S.trunk)
            {
                // the trunk valley: from one gap past the middle to the other, on the far side of the giant, bent by noise
                float c0 = (float)(W0 * 0.5f), gr = (float)(S.roundR + S.roundFadeM); bool any = S.giants.Count > 0;
                double ga = any ? Math.Atan2(S.giants[0].z - 0.5, S.giants[0].x - 0.5) : Rnd(seed, 21) * Math.PI * 2;
                double a1 = ga + (0.42 + 0.22 * Rnd(seed, 22)) * Math.PI, a2 = ga - (0.42 + 0.22 * Rnd(seed, 23)) * Math.PI; float off0 = (float)(any ? 500f + 500f * Rnd(seed, 24) : 900f * Rnd(seed, 24));
                gateX = new float[2]; gateZ = new float[2]; const int M = 160; var px = new float[M + 1]; var pz = new float[M + 1];
                float ax0 = (float)(gr * Math.Cos(a1)), az0 = (float)(gr * Math.Sin(a1)), bx0 = (float)(gr * Math.Cos(a2)), bz0 = (float)(gr * Math.Sin(a2));
                float mx = (float)(-off0 * Math.Cos(ga)), mz = (float)(-off0 * Math.Sin(ga)), kx = (float)(2f * mx - 0.5f * (ax0 + bx0)), kz = (float)(2f * mz - 0.5f * (az0 + bz0));
                for (int q = 0; q <= M; q++)
                {
                    float u = (float)q / M, v = 1f - u, x = v * v * ax0 + 2f * v * u * kx + u * u * bx0, z = v * v * az0 + 2f * v * u * kz + u * u * bz0;
                    float bend = 2.5f * S.trunkBendM * (float)Math.Sqrt(Math.Max(0f, 4f * u * v));
                    px[q] = c0 + x + bend * Fbm(seed + 61, u * 7000f, 11f, 1f / 1500f, 3); pz[q] = c0 + z + bend * Fbm(seed + 62, u * 7000f, 37f, 1f / 1500f, 3);
                }
                gateX[0] = px[0]; gateZ[0] = pz[0]; gateX[1] = px[M]; gateZ[1] = pz[M]; pathD = new float[n2]; pathU = new float[n2];
                for (int i = 0; i < n2; i++)
                {
                    float x = X(i), z = Z(i), b = float.MaxValue; int bq = 0;
                    for (int q = 0; q <= M; q++) { float dx = x - px[q], dz = z - pz[q], d2 = dx * dx + dz * dz; if (d2 < b) { b = d2; bq = q; } }
                    pathD[i] = Sqrtf(b); pathU[i] = (float)Math.Min(bq, M - bq) / M; // how far along from the nearer gap, share
                }
            }
            else gateX = null;
            // while the rivers cut, only the gaps are open; the rest of the outside is left out (off). The land sinks to the flat afterwards
            bool[] seaAll = sea; off = null;
            if (gateX != null)
            {
                off = new bool[n2]; sea = new bool[n2];
                ox = Math.Max(0, Math.Min(N - 1, (int)(float)(gateX[0] / Cell))); oz = Math.Max(0, Math.Min(N - 1, (int)(float)(gateZ[0] / Cell))); // the outlet = the first gap
                for (int i = 0; i < n2; i++)
                {
                    if (!seaAll[i]) continue; bool near = false;
                    for (int q = 0; q < gateX.Length; q++) { float ax = (float)(X(i) - gateX[q]), az = (float)(Z(i) - gateZ[q]); if ((float)((float)(ax * ax) + (float)(az * az)) < 250000f) near = true; }
                    if (near) sea[i] = true; else off[i] = true;
                }
            }
            Outlet = oz * N + ox; kf""")
r("                rim = (float)(rim * Smooth(300f, 900f, dOut)); // the outlet's gap in the rim","""                rim = (float)(rim * Smooth(300f, 900f, dOut)); // the outlet's gap in the rim
                if (sea != null) { rim = 0f; dOut = inland[i] > 0f ? inland[i] : 0f; }
                if (sea != null && pathD != null)
                {
                    float come = Smooth(-0.1f, 0.25f, Fbm(seed + 63, x, z, (float)(1f / 1700f), 2));
                    rim = (float)((float)((float)(1f - Smooth(S.roundFadeM, (float)(S.roundFadeM + S.rimM), inland[i])) * come) * (float)(S.roundRim / S.rimUplift));
                    dOut = (float)((float)(pathD[i] * (float)(S.roundTilt / S.startTilt)) + (float)(pathU[i] * 2000f));
                }""")
r("                kf[i] = Clamp(","                if (sea != null) upl[i] = (float)(upl[i] * (float)((pathD != null ? 1f : Smooth(0f, S.roundFadeM, inland[i])) * (pathD == null ? 1f : (float)(S.trunkLow + (float)((float)(1f - S.trunkLow) * Smooth(S.trunkHalfM, S.trunkWideM, (float)(pathD[i] * (float)(1f + (float)(1.2f * Fbm(seed + 64, x, z, (float)(1f / 900f), 3))))))))));\n                kf[i] = Clamp(")
r("(float)(Fbm(seed + 13, x, z, st0, 4) + 1f)));\n","(float)(Fbm(seed + 13, x, z, st0, 4) + 1f)));\n                if (sea != null && sea[i]) H[i] = 0f;\n")
r("if (i == Outlet) { H[i] = 0f; continue; }","if (Out(i)) { H[i] = 0f; continue; }")
r("            hf[Outlet] = H[Outlet]; heap.Push(hf[Outlet], Outlet); done[Outlet] = true; int k = 0;","            hf[Outlet] = H[Outlet]; heap.Push(hf[Outlet], Outlet); done[Outlet] = true; int k = 0;\n            if (sea != null) for (int i = 0; i < n2; i++) if (sea[i] && !done[i]) { hf[i] = H[i]; heap.Push(hf[i], i); done[i] = true; }")
r("                if (i == Outlet) { Recv[i] = i; continue; }","                if (Out(i)) { Recv[i] = i; continue; }")
r("{ int i = order[q]; Area[Recv[i]] =","{ int i = order[q]; if (Recv[i] == i) continue; Area[Recv[i]] =")
r("                v = (float)(v * og); b = (float)(b * og);","                if (sea != null) og = sea[i] ? 0f : 1f; // round: rivers leave all round, no gap needed\n                v = (float)(v * og); b = (float)(b * og);")
r("            Graph(); Smooth(Rivers);\n            if (S.glacier)","            if (off != null)\n            {\n                off = null; sea = seaAll;\n                for (int i = 0; i < n2; i++) H[i] = sea[i] ? 0f : (float)((float)(H[i] * Smooth(0f, S.roundFadeM, inland[i])) + (float)(S.roundRiseMaxM * (float)(1f - (float)Math.Exp(-(float)(S.roundRise * inland[i]) / S.roundRiseMaxM))));\n                Route();\n            }\n            Graph(); Smooth(Rivers);\n            if (S.glacier)")
r("if (nx < 0 || nz < 0 || nx >= N || nz >= N) continue;\n                    int j = nz * N + nx; if (done[j]) continue;","if (nx < 0 || nz < 0 || nx >= N || nz >= N) continue;\n                    int j = nz * N + nx; if (done[j] || (off != null && off[j])) continue;")
r("            for (int i = 0; i < n2; i++)\n            {\n                if (Out(i)) { Recv[i] = i; continue; }","            if (off != null) for (int i = 0; i < n2; i++) if (off[i]) { hf[i] = H[i]; order[k++] = i; }\n            for (int i = 0; i < n2; i++)\n            {\n                if (Out(i)) { Recv[i] = i; continue; }")
r("int j = nz * N + nx; float s =","int j = nz * N + nx; if (off != null && off[j]) continue; float s =")
r("float lim = (float)(H[nz * N + nx] +","if (off != null && off[nz * N + nx]) continue; float lim = (float)(H[nz * N + nx] +")
r("H[Outlet] = Math.Min(H[Outlet], 0f);","H[Outlet] = Math.Min(H[Outlet], 0f); if (sea != null) for (int i = 0; i < H.Length; i++) if (sea[i]) H[i] = 0f;",2)
r("if (i == Outlet || Area[i] < S.riverMinArea) continue; int r","if (Out(i) || Area[i] < S.riverMinArea) continue; int r")
r("if (donors[i] >= 2 || i == Outlet)","if (donors[i] >= 2 || (Out(i) && (i == Outlet || donors[i] > 0)))")
r("(i == Outlet ? 0 : 1)","(Out(i) ? 0 : 1)")
r("if (Area[i] < S.riverMinArea || i == Outlet) continue;","if (Area[i] < S.riverMinArea || Out(i)) continue;")
r("if (c == Outlet) { line.To","if (Out(c)) { line.To")
r("            int fr = (int)(float)(S.startFlatR / Cell);","""            var dSea = sea != null ? Chamfer(i => sea[i]) : null;
            for (float inl = sea != null ? S.startInlandM : 0f; ; inl = (float)(inl - 250f))
            {
            if (FindStartAt(inl, dSea, big, dLake, dRiver, dJunc)) return true;
            if (sea == null || inl <= S.startEdgeM) return false;
            }
        }
        bool FindStartAt(float inl, float[] dSea, bool[] big, float[] dLake, float[] dRiver, float[] dJunc)
        {
            int n2 = N * N;
            int fr = (int)(float)(S.startFlatR / Cell);""")
r("< S.startEdgeM) continue;","< S.startEdgeM) continue;\n                if (dSea != null && dSea[i] < inl) continue;")
r("int i = order[k]; if (i == Outlet) continue; int r","int i = order[k]; if (Out(i)) { ok[i] = 1; continue; } int r")
r("float At(float[] f, int x, int z) { x = Mirror(x);","float At(float[] f, int x, int z) { if (sea != null && (x < 0 || z < 0 || x >= N || z >= N)) return 0f; x = Mirror(x);")
open(sys.argv[2],'w',encoding='utf-8').write(t)
