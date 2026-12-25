# LD-GIANT-2: turns the round 8 km ValleyNet.cs (make_round.py) into one that can build the new giants. python make_massif.py <round ValleyNet.cs> <out>. With form = 0 nothing changes.
# form 1 = massif, 2 = A wide giant with three flat steps, 3 = C highland, 4 = D1 broad hill, 5 = D2 broad hill with a steep crown
import sys
t=open(sys.argv[1],encoding='utf-8-sig').read().replace('\r\n','\n')
def r(a,b,n=1):
    global t
    assert t.count(a)==n,(t.count(a),a[:90]); t=t.replace(a,b)
r("        public float startAtR = 400f;","""        // LD-GIANT-2: the first giant's form. 0 = the old bell
        public int form = 0;
        public float formClearM = 350f;      // land left past the massif's foot, m
        public float formCrownSlope = 1.7f;  // the steepest hillside allowed on the crown (tan; 1.7 = 60 deg)
        public float formCutM = 45f;         // rivers may cut this far below the form on its slopes, m (3 on the flats)
        public float formScale = 1f;         // the massif's size on the ground (1 = as counted in LD-GIANT-2; only the back and the far wings grow; heights, slopes, front and crown stay)
        public float startSeesM = 170f;       // the start must see this much of the crown over the land between, m (0 = no rule)
        public float startAtR = 400f;""")
r("        // MOUNTAIN-1: each giant is a bell","""        // ---- LD-GIANT-2. u = along the massif, w = toward the middle of the land (toward the start), m from the first giant's spot. Heights in m over the lowest gap (the start lies about 20 up)
        float fu, fw, fHalfU, fHalfW; float[] fFlat, fOut;
        void Local(float x, float z)
        {
            var g = S.giants[0]; double a = Math.Atan2(g.z - 0.5, g.x - 0.5); float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a), dx = x - g.x * S.worldM, dz = z - g.z * S.worldM;
            fw = -(dx * ca + dz * sa); fu = dx * sa - dz * ca;
        }
        // a roof: a line of points with heights, falling away on both sides at the slope sl
        static float Roof(float u, float w, float sl, float[] p)
        {
            float best = -9999f;
            for (int k = 0; k + 5 < p.Length; k += 3)
            {
                float ax = p[k], az = p[k + 1], bx = p[k + 3] - ax, bz = p[k + 4] - az, q = ((u - ax) * bx + (w - az) * bz) / (bx * bx + bz * bz); q = q < 0f ? 0f : q > 1f ? 1f : q;
                float dx = u - ax - q * bx, dz = w - az - q * bz, v = p[k + 2] + q * (p[k + 5] - p[k + 2]) - sl * (float)Math.Sqrt(dx * dx + dz * dz); if (v > best) best = v;
            }
            return best;
        }
        // a flat: a line of points with floor heights and half widths. Gives the floor height and how much it holds here (1 on the floor, 0 at its rim)
        static float Floor(float u, float w, float rim, float[] p, out float hold)
        {
            float best = 9e9f, h = 0f;
            for (int k = 0; k + 7 < p.Length; k += 4)
            {
                float ax = p[k], az = p[k + 1], bx = p[k + 4] - ax, bz = p[k + 5] - az, q = ((u - ax) * bx + (w - az) * bz) / (bx * bx + bz * bz); q = q < 0f ? 0f : q > 1f ? 1f : q;
                float dx = u - ax - q * bx, dz = w - az - q * bz, d = (float)Math.Sqrt(dx * dx + dz * dz) - (p[k + 3] + q * (p[k + 7] - p[k + 3])); if (d < best) { best = d; h = p[k + 2] + q * (p[k + 6] - p[k + 2]); }
            }
            hold = 1f - Smooth(0f, rim, best); return h;
        }
        static readonly float[] MainRidge = { -1800, 100, 400, -1350, 60, 520, -950, 60, 585, -560, 170, 606, -330, 200, 612, 0, 250, 748, 260, 190, 610, 440, 130, 555, 700, 110, 590, 960, 60, 662, 1300, 100, 585, 1650, 80, 500, 2000, 50, 400 };
        static readonly float[] Wall1 = { 960, 60, 662, 1180, -250, 590, 1150, -620, 540, 850, -930, 510, 450, -1000, 490 };
        static readonly float[] Wall2 = { -950, 60, 585, -1180, -280, 570, -1100, -680, 575, -700, -920, 560, -360, -850, 520 };
        static readonly float[] Spurs = { 0, 250, 748, -50, -130, 590, -60, -330, 500 };
        static readonly float[] Front1 = { 960, 60, 662, 890, 370, 470, 800, 600, 340 };
        static readonly float[] Front2 = { 0, 250, 748, -70, 480, 520, -130, 700, 360 };
        static readonly float[] Front3 = { -950, 60, 585, -1010, 390, 420, -960, 590, 330 };
        static readonly float[] Basin1 = { 800, -330, 440, 170, 480, -560, 430, 190, 160, -660, 420, 150, -40, -960, 385, 120 };
        static readonly float[] Basin2 = { -800, -230, 545, 130, -620, -480, 535, 160, -330, -470, 510, 90, -80, -760, 425, 70 };
        static readonly float[] Shoulder = { -600, 150, 606, 100, -430, 175, 612, 95 };
        static readonly float[] BackShelf = { 0, 110, 676, 78, 10, -10, 674, 92 };
        static readonly float[] Step2 = { 480, 1190, 145, 92, 800, 1130, 148, 92 };
        static readonly float[] Step3 = { -760, 960, 238, 96, -420, 1010, 236, 96 };
        float Form(float x, float z, out float hold)
        {
            hold = 0f; Local(x, z); float f1 = 1f / 900f, f2 = 1f / 260f, big = 2.2f * Fbm(bSeed + 91, x, z, f1, 3), big2 = 2.2f * Fbm(bSeed + 92, x, z, f1, 3), sm1 = 2.2f * Fbm(bSeed + 94, x, z, f2, 3), sm2 = 2.2f * Fbm(bSeed + 95, x, z, f2, 3), roll = 2.2f * Fbm(bSeed + 96, x, z, 1f / 420f, 3);
            // only the back and the far wings are stretched: the front, the crown and the way from the start stay as at 8 km
            float ks = S.formScale, au = Math.Abs(fu), u = ks == 1f || au < 600f ? fu : Math.Sign(fu) * (600f + (au - 600f) / ks), w = ks == 1f || fw > 0f ? fw : fw / ks, ru = fu, rw = fw;
            ks = ks == 1f ? 1f : 1f + (ks - 1f) * Math.Max(Smooth(0f, 500f, -fw), Smooth(600f, 1100f, au));
            if (S.form == 1)
            {
                float ew = w > 0f ? w / 1050f : w / 1700f, eu = u / 2350f, e = (float)Math.Sqrt(eu * eu + ew * ew) * (1f + 0.16f * big) + 0.03f * sm1;
                float foot = 1f - Smooth(0.86f, 1.26f + 0.12f * big2, e); if (foot <= 0f) return 0f;
                float v = foot * (338f - 60f * Smooth(250f, 800f, w) + 45f * (1f - Smooth(0.25f, 0.9f, e)) + 26f * roll + 70f * Smooth(0.72f, 0.95f, 1f - Math.Abs(Fbm(bSeed + 97, x, z, 1f / 1100f, 3)) * 2.4f));
                float uu = u + 70f * big + 55f * sm1, ww = w + 70f * big2 + 55f * sm2, top = 0f, fl = 1f - 3f * Math.Abs(Fbm(bSeed + 98, x, z, 1f / 210f, 2));
                top = Math.Max(Roof(uu, ww, ks * (1.15f + 0.2f * sm1), MainRidge), Math.Max(Roof(uu, ww, ks * (0.95f + 0.2f * sm2), Wall1), Roof(uu, ww, ks * (0.95f + 0.2f * sm1), Wall2)));
                top = Math.Max(Math.Max(top, Roof(ru + 70f * big + 55f * sm1, rw + 70f * big2 + 55f * sm2, 1.1f, Spurs)), Math.Max(Roof(uu, ww, ks * (0.9f), Front1), Math.Max(Roof(uu, ww, ks * (0.95f), Front2), Roof(uu, ww, ks * (0.85f), Front3))));
                // the crown: a four sided pyramid on the ridge, steeper than the ridge
                float cu = ru + 14f * sm1, cw = rw - 250f + 14f * sm2, c1 = Math.Abs(0.82f * cu + 0.57f * cw), c2 = Math.Abs(-0.57f * cu + 0.82f * cw); top = Math.Max(top, 748f - 1.35f * Math.Max(c1, c2));
                // the faces are fluted, the crest is jagged
                top += (16f * fl + 14f * sm2) * Smooth(0f, 60f, top - v) * (1f - Smooth(670f, 720f, top));
                float under = v - top; v = 0.5f * (v + top + (float)Math.Sqrt(under * under + 900f)); if (foot < 1f) v = Math.Min(v, foot * 480f);
                float h, k;
                h = Floor(uu, ww, 70f, Basin1, out k); if (k > 0f) { v = v + k * (h + 4f * roll - v); hold = Math.Max(hold, k); }
                h = Floor(uu, ww, 70f, Basin2, out k); if (k > 0f) { v = v + k * (h + 4f * roll - v); hold = Math.Max(hold, k); }
                h = Floor(u, w, 45f, Shoulder, out k); if (k > 0f) { v = v + k * (h - v); hold = Math.Max(hold, k); }
                h = Floor(0.5f * (ru + (ru + 70f * big + 55f * sm1)), 0.5f * (rw + (rw + 70f * big2 + 55f * sm2)), 45f, BackShelf, out k); if (k > 0f && rw < 190f) { v = v + k * (h - v); hold = Math.Max(hold, k); }
                h = Floor(u, w, 60f, Step2, out k); if (k > 0f) { v = v + k * (h - v); hold = Math.Max(hold, k); }
                h = Floor(u, w, 60f, Step3, out k); if (k > 0f) { v = v + k * (h - v); hold = Math.Max(hold, k); }
                // the cliff band round the crown: 24 m of height from 622 up is stretched to 48 m, everything above moves up by 24 m. So the crown is drawn 24 m too low
                float cr = (float)Math.Sqrt(ru * ru + (rw - 200f) * (rw - 200f)), on = 1f - Smooth(430f, 520f, cr);
                if (on > 0f && v > 622f) { v += on * 24f * Math.Min(1f, (v - 622f) / 24f); hold = Math.Max(hold, 0.9f * on); }
                hold = Math.Max(hold, foot > 0.98f && under > 25f ? 0.35f : 0f); return v;
            }
            if (S.form == 2)
            {
                float e = (float)Math.Sqrt(u * u + w * w) * (1f + 0.18f * big) / 2000f; if (e >= 1f) return 0f;
                float v = 340f * (1f - Smooth(0.72f, 1f, e)) + 130f * (1f - Smooth(0.36f, 0.48f, e)) + 130f * (1f - Smooth(0.19f, 0.27f, e)) + 172f * Math.Max(0f, 1f - e / 0.125f);
                hold = e < 0.72f && (e > 0.48f || (e < 0.36f && e > 0.27f) || (e < 0.19f && e > 0.125f)) ? 0.7f : 0f; return v + (hold > 0f ? 8f * roll : 0f);
            }
            if (S.form == 3)
            {
                float side = Smooth(-1500f, -500f, -w + 260f * big), v = 300f * side + 18f * roll * side; float d = (float)Math.Sqrt(u * u + w * w) * (1f + 0.2f * big) / 1000f, b = d < 1f ? (1f - d) * (1f - d) * (1f + 2f * d) : 0f; hold = side > 0.98f && b < 0.02f ? 0.7f : 0f; return v + (772f - 300f) * b;
            }
            {
                float e = (float)Math.Sqrt(u * u + w * w) * (1f + 0.18f * big) / 2200f; if (e >= 1f) return 0f; float dome = 1f - Smooth(0f, 1f, e);
                if (S.form == 4) return 772f * dome;
                float v = 590f * dome, c = 772f - 1.35f * Math.Max(Math.Abs(0.82f * (u + 14f * sm1) + 0.57f * w), Math.Abs(-0.57f * (u + 14f * sm1) + 0.82f * w)); return c > v ? c : v;
            }
        }
        void FormUplift()
        {
            int n2 = N * N; var g = new float[n2]; var cap = new float[n2]; var top = new float[n2]; fFlat = new float[n2]; fOut = new float[n2]; float sm = S.maxSlope * Cell, gm = S.giantMaxSlope * Cell, cm = S.formCrownSlope * Cell, per = S.giantKeep / (S.steps * S.stepTime);
            for (int i = 0; i < n2; i++)
            {
                float v = Form(X(i), Z(i), out float hold); if (sea != null && sea[i]) v = 0f; g[i] = v; fFlat[i] = hold; cap[i] = sm; top[i] = float.MaxValue; if (v <= 0f) continue;
                float on = Math.Max(Smooth(150f, 330f, v), Smooth(0.3f, 0.7f, hold)); fOut[i] = on; H[i] = Math.Max(H[i], v); upl[i] += v * per; cap[i] = sm + Smooth(0f, 30f, v) * (gm - sm) + Smooth(430f, 520f, v) * (cm - gm) + Smooth(600f, 625f, v) * 1.5f * cm; kf[i] *= 1f - S.giantHard * Smooth(330f, 520f, v); top[i] = v + 4f + (1f - on) * 100000f;
            }
            capOf = cap; gH = g; gTop = top; gPeak = null;
        }
        // after the rivers and the ice: nothing on the form lies more than formCutM under it (3 m on a flat), nothing higher than it
        void FormKeep() { for (int i = 0; i < H.Length; i++) { float on = fOut[i]; if (on <= 0f) continue; float cut = S.formCutM + (3f - S.formCutM) * Smooth(0f, 1f, fFlat[i]), lo = gH[i] - cut, h = H[i]; if (h < lo) h = lo; if (h > gH[i] + 4f) h = gH[i] + 4f; H[i] += on * (h - H[i]); } }

        // MOUNTAIN-1: each giant is a bell""")
r("            GiantUplift();\n","            if (S.form > 0 && S.giants.Count > 0) FormUplift(); else GiantUplift();\n")
r("            Shelves();\n","            if (S.form > 0) { FormKeep(); Soften(1); } else Shelves();\n")
r("                    foreach (var g in S.giants) { float dx","                    if (S.form > 0) { if (gH[i] > 0f) H[i] = hf[i]; continue; }\n                    foreach (var g in S.giants) { float dx")
r("                best = score; bi = i;","                if (S.form == 1 && S.startSeesM > 0f && !SeesCrown(x, z)) continue;\n                best = score; bi = i;")
r("        bool AboveWater(int x, int z, float d)","        bool SeesCrown(int x, int z)\n        {\n            int t = 0; for (int i = 1; i < H.Length; i++) if (gH[i] > gH[t]) t = i;\n            float x1 = t % N, z1 = t / N, h0 = H[z * N + x] + 1.7f, h1 = H[t] - S.startSeesM; int n = (int)Math.Max(Math.Abs(x1 - x), Math.Abs(z1 - z));\n            for (int k = 1; k < n * 0.93f; k++) { float q = (float)k / n; int j = (int)(z + (z1 - z) * q + 0.5f) * N + (int)(x + (x1 - x) * q + 0.5f); if (H[j] > h0 + (h1 - h0) * q) return false; }\n            return true;\n        }\n        bool AboveWater(int x, int z, float d)")
# the land's edge goes round the new foot
r("                if (e > v) v = e;" if "                if (e > v) v = e;" in t else "if (e > v) v = e;","if (S.form > 0) { Local(x, z); float hu = S.form == 1 ? 1050f * S.formScale : 0f, hr = S.form == 1 ? 1750f * S.formScale : S.form == 2 ? 1950f : S.form == 3 ? 1500f : 2150f, qu = Math.Max(0f, Math.Abs(fu) - hu); e = hr + S.formClearM + w * S.roundWobbleM * 0.5f - Sqrtf(qu * qu + fw * fw); }\n                if (e > v) v = e;")
open(sys.argv[2],'w',encoding='utf-8',newline='\n').write(t)
