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
        public int crownForm = 0;            // 0 = the wedge of LD-GIANT-2, 1 = a pyramid: the ridge stays low until close to the top
        public int formOpen = 0;             // 1 = LD-GIANT-3: the massif turned round, its high bowl opens toward the start; 2 = LD-GIANT-4: the same way round, one body: the ridges climb to the crown, a second summit, a wide high base
        public bool formSaddle = false;      // LD-GIANT-5: beside the crown the crest never falls under a drawn line, on both sides, on every seed
        public float saddleLower = 0f;       // the same line drawn this much lower on the shoulders, m (0 = no lower than half the crown's height)
        public bool startRefuse = false;     // LD-GIANT-5: a start that does not see startSeesPocket is never taken: first rougher ground, then the next land
        public float startFrontTan = 0f;     // the start lies in front of the massif: at most this much aside for each metre in front (0 = no rule)
        public float startSeesPocket = 0f;   // the start must see this share of the high pocket's floor (0 = no rule); given up last, only if no spot has it
        public float startLevelM = 0f;       // no flat spot: take ground that varies up to this much and level the circle, m (0 = no)
        public bool startCount = false;      // print how many spots each start rule leaves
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
        static readonly float[] RidgeLow = { -1800, 100, 400, -1350, 60, 520, -950, 60, 585, -560, 170, 575, -330, 200, 545, -130, 228, 590, 0, 250, 748, 120, 224, 590, 260, 190, 545, 440, 130, 540, 700, 110, 580, 960, 60, 662, 1300, 100, 585, 1650, 80, 500, 2000, 50, 400 };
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
        // the open massif (second shape: a long steep wall behind the pocket), in the same turned frame: the start lies toward -w
        static readonly float[] Bowl = { 760, -330, 430, 180, 470, -560, 405, 210, 150, -690, 360, 200, 20, -1050, 265, 180, 0, -1450, 150, 150 };
        static readonly float[] RidgeOpen = { -1800, 100, 480, -1350, 60, 660, -950, 60, 790, -700, 130, 830, -560, 170, 800, -330, 200, 830, -130, 228, 900, 0, 250, 970, 120, 224, 900, 260, 190, 830, 440, 130, 800, 700, 110, 880, 960, 60, 810, 1300, 100, 700, 1650, 80, 570, 2000, 50, 430 };
        static readonly float[] Arm1 = { 960, 60, 810, 1150, -250, 700, 1120, -600, 590, 960, -930, 430 };
        static readonly float[] Arm2 = { -950, 60, 790, -1170, -280, 690, -1120, -650, 580, -880, -950, 430 };
        // LD-GIANT-4: the ridge line climbs to the crown from both sides, with a second summit (560), a west top (-880), a col between (-590), notches, a hanging shelf in the wall under the col; two more basins behind it
        static readonly float[] Ridge4 = { -1800, 130, 500, -1400, 40, 660, -1150, 90, 740, -880, 40, 880, -740, 110, 835, -590, 150, 825, -440, 180, 870, -300, 205, 925, -130, 235, 1015, 0, 250, 1100, 130, 230, 1020, 290, 180, 945, 410, 150, 920, 560, 120, 965, 740, 70, 850, 930, 90, 765, 1130, 40, 800, 1350, 110, 690, 1650, 60, 575, 2000, 90, 440 };
        static readonly float[] Saddle5 = { -690, 135, 940, -600, 150, 1012, -520, 160, 1022, -400, 190, 1010, -270, 210, 1015, -130, 235, 1035, 0, 250, 1080, 130, 230, 1035, 270, 185, 998, 400, 152, 990, 560, 120, 1000, 660, 95, 935 };   // the lowest the crest may be, 500 m to each side of the crown and a little over
        static readonly float[] Arm41 = { 930, 90, 765, 1110, -250, 720, 1150, -430, 590, 1120, -640, 610, 960, -930, 430 };
        static readonly float[] Arm42 = { -880, 40, 880, -1110, -260, 700, -1160, -480, 640, -1100, -700, 520, -880, -950, 430 };
        static readonly float[] Spur4 = { 0, 250, 1100, -20, 120, 910, -45, -40, 690, -60, -230, 480 };
        static readonly float[] Back4 = { 0, 250, 1100, -40, 420, 860, 60, 640, 620, 30, 850, 470 };
        static readonly float[] Col4 = { -640, -10, 625, 60, -520, 10, 640, 55 };
        static readonly float[] Basin41 = { 420, 720, 520, 120, 950, 640, 480, 150 };
        static readonly float[] Basin42 = { -1050, 640, 500, 150, -480, 740, 540, 120 };
        static readonly float[] HighBowl = { -800, -200, 500, 130, -620, -420, 485, 160, -360, -520, 450, 100, -130, -760, 385, 80 };
        static readonly float[] SpurLow = { 0, 250, 970, -25, 120, 740, -50, -60, 520, -60, -200, 430 };
        static readonly float[] ShoulderLow = { -640, 150, 566, 100, -460, 180, 556, 95 };
        static readonly float[] ShoulderOpen = { -640, 150, 760, 90, -460, 180, 752, 85 };
        static readonly float[] TopShelf = { 0, 440, 730, 78, -10, 550, 724, 92 };
        static readonly float[] Front2Open = { 0, 250, 970, -70, 480, 700, -130, 700, 460 };
        static readonly float[] Low2 = { 130, -1620, 145, 92, 430, -1590, 148, 92 };
        static readonly float[] Low3 = { -480, -1440, 238, 96, -170, -1480, 236, 96 };
        static readonly float[] Step2 = { 480, 1190, 145, 92, 800, 1130, 148, 92 };
        static readonly float[] Step3 = { -760, 960, 238, 96, -420, 1010, 236, 96 };
        float Form(float x, float z, out float hold)
        {
            hold = 0f; Local(x, z); float f1 = 1f / 900f, f2 = 1f / 260f, big = 2.2f * Fbm(bSeed + 91, x, z, f1, 3), big2 = 2.2f * Fbm(bSeed + 92, x, z, f1, 3), sm1 = 2.2f * Fbm(bSeed + 94, x, z, f2, 3), sm2 = 2.2f * Fbm(bSeed + 95, x, z, f2, 3), roll = 2.2f * Fbm(bSeed + 96, x, z, 1f / 420f, 3);
            // only the back and the far wings are stretched: the front, the crown and the way from the start stay as at 8 km
            float ks = S.formScale, au = Math.Abs(fu), u = ks == 1f || au < 600f ? fu : Math.Sign(fu) * (600f + (au - 600f) / ks), w = ks == 1f || fw > 0f ? fw : fw / ks, ru = fu, rw = fw;
            ks = ks == 1f ? 1f : 1f + (ks - 1f) * Math.Max(Smooth(0f, 500f, -fw), Smooth(600f, 1100f, au));
            bool op = S.formOpen >= 1, m4 = S.formOpen == 2;
            if (op)
            {   // turned round; the crown's side of the massif is now the back, and only that and the wings are stretched
                float kb = 1f + 2f * (S.formScale - 1f); rw = -fw; w = kb == 1f || rw < 500f ? rw : 500f + (rw - 500f) / kb;
                ks = S.formScale == 1f ? 1f : 1f + Math.Max((kb - 1f) * Smooth(500f, 1000f, rw), (S.formScale - 1f) * Smooth(600f, 1100f, au));
            }
            if (S.form == 1)
            {
                float ew = w > 0f ? w / (m4 ? 1400f : 1050f) : w / (op ? 1450f : 1700f), eu = u / (m4 ? 2600f : 2350f), e = (float)Math.Sqrt(eu * eu + ew * ew) * (1f + 0.16f * big) + 0.03f * sm1;
                float foot = 1f - Smooth(m4 ? 0.98f : 0.86f, (m4 ? 1.24f : 1.26f) + 0.12f * big2, e); if (foot <= 0f) return 0f;
                float mouth = op ? Smooth(500f, 950f, -w) * (1f - Smooth(450f, 1000f, au)) : 0f;   // in front of the pocket the foothills stay low, so the pocket's floor and the wall show over them
                float v = foot * (1f - 0.6f * mouth) * (338f + (m4 ? 80f * Smooth(-500f, 0f, w) : 0f) - (op ? 150f * Smooth(450f, 1150f, -w) * (m4 ? 1f - 0.85f * Smooth(900f, 1350f, au) : 1f) : 60f * Smooth(250f, 800f, w)) + 45f * (1f - Smooth(0.25f, 0.9f, e)) + 26f * roll + 70f * Smooth(0.72f, 0.95f, 1f - Math.Abs(Fbm(bSeed + 97, x, z, 1f / 1100f, 3)) * 2.4f));
                float uu = u + 70f * big + 55f * sm1, ww = w + 70f * big2 + 55f * sm2, top = 0f, fl = 1f - 3f * Math.Abs(Fbm(bSeed + 98, x, z, 1f / 210f, 2));
                // the crest line goes up and down along the ridge, by the seed; quiet at the crown
                float crest = m4 ? (95f * 2.2f * Fbm(bSeed + 99, u, 0f, 1f / 420f, 2) - 70f * Smooth(0.72f, 0.95f, 1f - 2.4f * Math.Abs(Fbm(bSeed + 100, u, 0f, 1f / 380f, 1)))) * Smooth(150f, 600f, Math.Abs(ru)) + 38f * 2.2f * Fbm(bSeed + 101, u, w * 0.5f, 1f / 120f, 2) * Smooth(100f, 300f, Math.Abs(ru)) : 0f;
                top = Math.Max(Roof(uu, ww, ks * ((op ? 1.4f : 1.15f) + 0.2f * sm1), m4 ? Ridge4 : op ? RidgeOpen : S.crownForm == 1 ? RidgeLow : MainRidge), Math.Max(Roof(uu, ww, ks * ((op ? 1.2f : 0.95f) + 0.2f * sm2), m4 ? Arm41 : op ? Arm1 : Wall1), Roof(uu, ww, ks * ((op ? 1.2f : 0.95f) + 0.2f * sm1), m4 ? Arm42 : op ? Arm2 : Wall2)));
                top = Math.Max(Math.Max(top, Roof(ru + 70f * big + 55f * sm1, rw + 70f * big2 + 55f * sm2, op ? 1.4f : 1.1f, m4 ? Spur4 : op ? SpurLow : Spurs)), Math.Max(Roof(uu, ww, ks * (0.9f), Front1), Math.Max(Roof(uu, ww, ks * (0.95f), m4 ? Back4 : op ? Front2Open : Front2), Roof(uu, ww, ks * (0.85f), Front3))));
                // the crown: a four sided pyramid on the ridge, steeper than the ridge
                float cu = ru + 14f * sm1, cw = rw - 250f + 14f * sm2, c1 = Math.Abs(0.82f * cu + 0.57f * cw), c2 = Math.Abs(-0.57f * cu + 0.82f * cw); c1 = Math.Max(c1, c2); top = Math.Max(top, op ? 1100f - 1.4f * Math.Min(c1, 120f) - 1.12f * Math.Max(0f, c1 - 120f) : 748f - 1.35f * c1);
                // the faces are fluted, the crest is jagged
                top += crest * Smooth(520f, 700f, top);
                top += (16f * fl + 14f * sm2 + (op ? 26f * sm1 + 30f * big : 0f)) * Smooth(0f, 60f, top - v) * (1f - Smooth(m4 ? 990f : op ? 930f : 670f, m4 ? 1060f : op ? 990f : 720f, top));
                if (m4 && S.formSaddle) top = Math.Max(top, Roof(uu, ww, ks * (1.4f + 0.2f * sm1), Saddle5) - S.saddleLower * Smooth(60f, 260f, Math.Abs(ru)) + 40f * Math.Max(0f, 2.2f * Fbm(bSeed + 102, u, 0f, 1f / 170f, 2)) * Smooth(100f, 250f, Math.Abs(ru)));
                float under = v - top; v = 0.5f * (v + top + (float)Math.Sqrt(under * under + 900f)); if (foot < 1f) v = Math.Min(v, foot * 480f);
                float h, k;
                h = Floor(uu, ww, op ? 150f : 70f, op ? Bowl : Basin1, out k); if (k > 0f) { v = v + k * (h + 4f * roll - v); hold = Math.Max(hold, k); }
                h = Floor(uu, ww, 70f, op ? HighBowl : Basin2, out k); if (k > 0f) { v = v + k * (h + 4f * roll - v); hold = Math.Max(hold, k); }
                if (m4) { h = Floor(uu, ww, 80f, Basin41, out k); if (k > 0f) { v = v + k * (h + 4f * roll - v); hold = Math.Max(hold, k); } h = Floor(uu, ww, 80f, Basin42, out k); if (k > 0f) { v = v + k * (h + 4f * roll - v); hold = Math.Max(hold, k); } }
                h = Floor(u, w, 45f, m4 ? Col4 : op ? ShoulderOpen : S.crownForm == 1 ? ShoulderLow : Shoulder, out k); if (k > 0f) { v = v + k * (h - v); hold = Math.Max(hold, k); }
                h = Floor(0.5f * (ru + (ru + 70f * big + 55f * sm1)), 0.5f * (rw + (rw + 70f * big2 + 55f * sm2)), 45f, op ? TopShelf : BackShelf, out k); if (k > 0f && (op ? rw > 310f : rw < 190f)) { v = v + k * (h - v); hold = Math.Max(hold, k); }
                h = Floor(u, w, op ? 190f : 60f, op ? Low2 : Step2, out k); if (k > 0f) { v = v + k * (h - v); hold = Math.Max(hold, k); }
                h = Floor(u, w, op ? 190f : 60f, op ? Low3 : Step3, out k); if (k > 0f) { v = v + k * (h - v); hold = Math.Max(hold, k); }
                // the cliff band round the crown: 24 m of height from 622 up is stretched to 48 m, everything above moves up by 24 m. So the crown is drawn 24 m too low
                float cr = (float)Math.Sqrt(ru * ru + (rw - 200f) * (rw - 200f)), on = 1f - Smooth(430f, 520f, cr);
                float cb = m4 ? 985f : op ? 850f : 622f; if (on > 0f && v > cb) { v += on * 24f * Math.Min(1f, (v - cb) / 24f); hold = Math.Max(hold, 0.9f * on); }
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
r("            for (int pass = 0; pass < 2 && bi < 0; pass++)\n            {","            var cn = new int[9];\n            for (int pass = 0; pass < 2 && bi < 0; pass++)\n            {")
r("                if (Water[i] > 0f || (pass == 0 ? dLake[i] > S.startPondM","                if (S.form == 1 && S.startFrontTan > 0f) { Local(xm, zm); if (fw <= 0f || Math.Abs(fu) > S.startFrontTan * fw) continue; }\n                if (S.startCount && Water[i] <= 0f && dRiver[i] >= S.startRiverM && dLake[i] >= 25f) { cn[0]++; bool wa = pass == 0 ? dLake[i] <= S.startPondM : dRiver[i] <= S.startRiverBesideM, ju = dJunc[i] <= S.startJunctionM, se = S.startSeesM <= 0f || SeesCrown(x, z), hi_ = !(S.startAboveWaterM > 0f) || AboveWater(x, z, Math.Min(dLake[i], dRiver[i])); float l0 = 1e9f, h0_ = -1e9f; for (int dz = -fr; dz <= fr; dz += 2) for (int dx = -fr; dx <= fr; dx += 2) if (dx * dx + dz * dz <= fr * fr) { int j = (z + dz) * N + x + dx; if (Water[j] > 0f) continue; l0 = Math.Min(l0, H[j]); h0_ = Math.Max(h0_, H[j]); } bool fl_ = h0_ - l0 <= S.startFlatM; if (wa) cn[1]++; if (ju) cn[2]++; if (fl_) cn[3]++; if (se) cn[4]++; if (wa && ju && fl_ && hi_) cn[5]++; if (wa && ju && se && hi_) cn[6]++; if (wa && fl_ && se && hi_) cn[7]++; if (ju && fl_ && se && hi_) cn[8]++; }\n                if (Water[i] > 0f || (pass == 0 ? dLake[i] > S.startPondM")
r("            if (bi < 0) return false;\n            StartX","            if (S.startCount) System.Console.WriteLine($\"   inland {inl:F0}: spots {cn[0]} near water {cn[1]} near junction {cn[2]} flat {cn[3]} sees {cn[4]} | all but: sees {cn[5]} flat {cn[6]} junction {cn[7]} water {cn[8]}\");\n            if (S.startCount && bi < 0) return true;\n            if (bi < 0) return false;\n            StartX")
r("                best = score; bi = i;","                if (S.form == 1 && S.startSeesM > 0f && !SeesCrown(x, z)) continue;\n                if (S.formOpen >= 1 && S.startSeesPocket > 0f && SeesPocket(x, z) < S.startSeesPocket) continue;\n                best = score; bi = i;")
r("        bool AboveWater(int x, int z, float d)","        bool SeesCrown(int x, int z)\n        {\n            int t = 0; for (int i = 1; i < H.Length; i++) if (gH[i] > gH[t]) t = i;\n            float x1 = t % N, z1 = t / N, h0 = H[z * N + x] + 1.7f, h1 = H[t] - S.startSeesM; int n = (int)Math.Max(Math.Abs(x1 - x), Math.Abs(z1 - z));\n            for (int k = 1; k < (S.formOpen >= 1 ? n - 480f / Cell : n * 0.93f); k++) { float q = (float)k / n; int j = (int)(z + (z1 - z) * q + 0.5f) * N + (int)(x + (x1 - x) * q + 0.5f); if (H[j] > h0 + (h1 - h0) * q) return false; }\n            return true;\n        }\n        bool AboveWater(int x, int z, float d)")
# no flat spot that sees the mountain: take the least uneven one and level its circle
r("            if (FindStartAt(inl, dSea, big, dLake, dRiver, dJunc)) return true;","            float ff = S.startFlatM; bool got = FindStartAt(inl, dSea, big, dLake, dRiver, dJunc);\n            for (float q = ff + 2f; !got && q <= S.startLevelM; q += 2f) { S.startFlatM = q; got = FindStartAt(inl, dSea, big, dLake, dRiver, dJunc); }\n            StartUneven = S.startFlatM; S.startFlatM = ff; if (got) { if (StartUneven > ff) LevelStart(); return true; }")
r("        bool FindStartAt(float inl,","        public float StartUneven; public bool StartNoPocket; List<int> pocket;\n        // the share of the pocket's floor a man at the spot sees (points every 50 m on its line, five across; the lowest ramp left out)\n        float SeesPocket(int x, int z)\n        {\n            if (pocket == null)\n            {\n                pocket = new List<int>(); var g = S.giants[0]; double a = Math.Atan2(g.z - 0.5, g.x - 0.5); float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);\n                for (int k = 0; k + 11 < Bowl.Length; k += 4) { float ax = Bowl[k], az = Bowl[k + 1], bx = Bowl[k + 4] - ax, bz = Bowl[k + 5] - az, l = Sqrtf(bx * bx + bz * bz); for (float q = 0f; q < l; q += 50f) for (int j = -2; j <= 2; j++) { float u = ax + bx * q / l - bz / l * j * 75f, w = -(az + bz * q / l + bx / l * j * 75f), px = g.x * S.worldM + u * sa - w * ca, pz = g.z * S.worldM - u * ca - w * sa; pocket.Add((int)(pz / Cell) * N + (int)(px / Cell)); } }\n            }\n            int see = 0; float h0 = H[z * N + x] + 1.7f;\n            foreach (int t in pocket)\n            {\n                float x1 = t % N, z1 = t / N, h1 = H[t] + 0.5f; int n = (int)Math.Max(Math.Abs(x1 - x), Math.Abs(z1 - z)); bool ok = true;\n                for (int k = 1; k < n && ok; k++) { float q = (float)k / n; int j = (int)(z + (z1 - z) * q + 0.5f) * N + (int)(x + (x1 - x) * q + 0.5f); if (H[j] > h0 + (h1 - h0) * q) ok = false; }\n                if (ok) see++;\n            }\n            return (float)see / pocket.Count;\n        }\n        void LevelStart()\n        {   // the circle goes to the start's own height, over 90 m more it runs out into the land; rivers and lakes stay\n            int x0 = (int)(StartX / Cell), z0 = (int)(StartZ / Cell), n = (int)((S.startFlatR + 90f) / Cell) + 1; float h = H[z0 * N + x0];\n            for (int z = z0 - n; z <= z0 + n; z++) for (int x = x0 - n; x <= x0 + n; x++) { int i = z * N + x; if (Water[i] > 0f || Area[i] >= S.riverMinArea) continue; float d = Sqrtf((float)((x - x0) * (x - x0) + (z - z0) * (z - z0))) * Cell; H[i] += (1f - Smooth(S.startFlatR, S.startFlatR + 90f, d)) * (h - H[i]); }\n        }\n        bool FindStartAt(float inl,")
# no start straight in front (startFrontTan): look further to the sides, up to 0.9
r("            if (sea == null || inl <= S.startEdgeM) return false;","            if (sea == null || inl <= S.startEdgeM) { if (S.startFrontTan > 0f && S.startFrontTan < 0.89f) { S.startFrontTan = Math.Min(0.9f, S.startFrontTan + 0.2f); inl = S.startInlandM + 250f; continue; } if (S.startRefuse && S.startSeesPocket > 0f) { if (S.startLevelM >= level0 + 8f) return false; S.startLevelM += 8f; S.startFrontTan = front0; inl = S.startInlandM + 250f; continue; } if (S.startSeesPocket > 0f && S.startFrontTan > 0f) { StartNoPocket = true; S.startSeesPocket = 0f; S.startFrontTan = front0; inl = S.startInlandM + 250f; continue; } return false; }")
# the land's edge goes round the new foot
r("            for (float inl = sea != null","            float front0 = S.startFrontTan, level0 = S.startLevelM;\n            for (float inl = sea != null")
r("                if (e > v) v = e;" if "                if (e > v) v = e;" in t else "if (e > v) v = e;","if (S.form > 0) { Local(x, z); float hu = S.form == 1 ? 1050f * S.formScale : 0f, hr = S.form == 1 ? 1750f * S.formScale : S.form == 2 ? 1950f : S.form == 3 ? 1500f : 2150f, qu = Math.Max(0f, Math.Abs(fu) - hu); e = hr + S.formClearM + w * S.roundWobbleM * 0.5f - Sqrtf(qu * qu + fw * fw); }\n                if (e > v) v = e;")
open(sys.argv[2],'w',encoding='utf-8',newline='\n').write(t)
