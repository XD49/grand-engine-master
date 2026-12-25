using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.Hud;
using GE.Survival.Snow;
using GE.Survival.Swarm;
using GE.Survival.WatchGaze;
using UnityEngine;
using UnityEngine.UI;

namespace GE.Survival.FullMap
{
    // What the map shows. After WorldHud (29000) has told the HUD everything and before GameHud (30000) draws it: while the map is up only the two bars are left of it.
    [DefaultExecutionOrder(29500)]
    public sealed class FullMapView : MonoBehaviour
    {
        public const float R = 504f, Dot = 7f;
        public const int N = 144;
        public FullMapRig Rig;
        FullMapSettings S => Rig.S;
        /// <summary>A still's own: the white boxes without the Watcher, stopped at this part of their closing (0 to 1); under 0: the game's</summary>
        public static float HoldAt = -1f;

        Canvas canvas;
        RectTransform root;
        Material glass, plate;
        RawImage plateImg, ringImg;
        MapMarks marks;
        Text north, near, sleeper;
        readonly Text[] ringNo = new Text[3];
        Texture2D dots;
        readonly Color32[] px = new Color32[N * N];
        // dots in the order the arm meets them
        int[] order;
        float[] bearing;
        int next;
        float armWas;
        bool shown;
        Vector3 middle;
        int linesRow = N, fresh;

        /// <summary>For the gate: warm dots now, and where a machine is drawn</summary>
        public int WarmDots { get; private set; }
        public float WarmAt(int i) => px[i].g > 1 ? (px[i].g - 2) / 253f : -1f;
        /// <summary>For the gate: the amber at the rim, how dark the dead side is there, the marks as drawn, and whether a fault lies over that height now</summary>
        public float RimAt(int i) => px[i].b / 255f;
        public float DeadAt(int i) => px[i].a / 240f;
        public int DotOf(Vector2 onGlass) => Mathf.Clamp((int)((onGlass.y + R) / Dot), 0, N - 1) * N + Mathf.Clamp((int)((onGlass.x + R) / Dot), 0, N - 1);
        public IEnumerable<(Vector2 at, float r)> Machine()
        {
            foreach (var d in drawn) yield return (d.At, d.R);
        }
        public bool FaultOver(float y)
        {
            foreach (var s in slips) if (Mathf.Abs(s.z) > 6f && Mathf.Abs(y - s.x) < s.y) return true;
            return false;
        }
        public int OpenDots { get; private set; }
        public int Necks { get; private set; }
        public float NearestM { get; private set; }
        public float WorstReadMs { get; private set; }
        public int GroundDots { get; private set; }
        float sumMs;
        int frames;
        public float MeanReadMs => frames > 0 ? sumMs / frames : 0f;
        public bool Filled => fresh <= 0;
        /// <summary>For the gate: what the two metres labels lie over now (0: nothing)</summary>
        public int LabelsOver { get; private set; }
        public float Step => stepM;
        public Vector3 DotPos(int i)
        {
            float m = Rig.ReachM / R;
            return middle + new Vector3((i % N + .5f) * Dot - R, 0f, (i / N + .5f) * Dot - R) * m;
        }

        // ---- machines: where the arm last met them ----
        public struct Blip { public int K; public SwarmBreaker Big; public Vector3 At; public float Met; }
        public readonly List<Blip> Blips = new List<Blip>();
        readonly Dictionary<int, int> smallAt = new Dictionary<int, int>();

        static float Bearing(float x, float z) => Mathf.Repeat(Mathf.Atan2(x, z) * Mathf.Rad2Deg, 360f);
        public float Arm => Mathf.Repeat(Time.time / Mathf.Max(.1f, S.turnS) * 360f, 360f);
        static bool Swept(float from, float to, float b)
        {
            float span = Mathf.Repeat(to - from, 360f), at = Mathf.Repeat(b - from, 360f);
            return at > 0f && at <= span;
        }

        void Make()
        {
            canvas = new GameObject("Full map screen").AddComponent<Canvas>();
            canvas.transform.SetParent(transform, false);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            // under the HUD (40): its two bars stay over the plate
            canvas.sortingOrder = 39;
            var fit = canvas.gameObject.AddComponent<CanvasScaler>();
            fit.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            fit.referenceResolution = new Vector2(1920f, 1080f);
            fit.matchWidthOrHeight = 1f;
            root = Part("Map", canvas.transform);
            root.anchorMin = Vector2.zero;
            root.anchorMax = Vector2.one;
            root.sizeDelta = Vector2.zero;

            plateImg = Part("Plate", root).gameObject.AddComponent<RawImage>();
            var p = plateImg.rectTransform;
            p.anchorMin = Vector2.zero;
            p.anchorMax = Vector2.one;
            p.sizeDelta = Vector2.zero;
            plate = new Material(S.plateShader);
            plate.SetTexture("_Normal", S.plateNormal);
            plateImg.texture = S.plate;
            plateImg.material = plate;

            dots = new Texture2D(N, N, TextureFormat.RGBA32, false, true) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "Full map dots" };
            var g = Part("Glass", root).gameObject.AddComponent<RawImage>();
            g.rectTransform.sizeDelta = Vector2.one * (R + 2f) * 2f;
            glass = new Material(S.glassShader);
            g.texture = dots;
            g.material = glass;

            marks = Part("Marks", root).gameObject.AddComponent<MapMarks>();
            marks.rectTransform.sizeDelta = Vector2.one * R * 2f;

            var look = Resources.Load<HudLook>("HudLook");
            var font = look && look.font ? look.font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var ice = new Color32(176, 212, 230, 255);
            north = Words("N", font, 42, new Color32(212, 238, 246, 255), new Vector2(0f, R - 44f));
            for (int i = 0; i < 3; i++) ringNo[i] = Words("Ring", font, 25, ice, Vector2.zero);
            near = Words("Nearest", font, 30, new Color32(250, 96, 76, 255), Vector2.zero);
            sleeper = Words("Sleeper", font, 26, new Color32(226, 172, 160, 255), Vector2.zero);
            north.text = "N";

            ringImg = Part("Ring", root).gameObject.AddComponent<RawImage>();
            ringImg.rectTransform.sizeDelta = Vector2.one * 1170f;
            ringImg.texture = S.ring;
            foreach (var x in canvas.GetComponentsInChildren<Graphic>()) x.raycastTarget = false;

            bearing = new float[N * N];
            order = new int[N * N];
            for (int i = 0; i < order.Length; i++)
            {
                order[i] = i;
                bearing[i] = Bearing(i % N + .5f - N * .5f, i / N + .5f - N * .5f);
            }
            System.Array.Sort((float[])bearing.Clone(), order);
            canvas.gameObject.SetActive(false);
        }
        static RectTransform Part(string name, Transform on)
        {
            var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            r.SetParent(on, false);
            return r;
        }
        Text Words(string name, Font f, int size, Color c, Vector2 at)
        {
            var t = Part(name, root).gameObject.AddComponent<Text>();
            t.font = f;
            t.fontSize = size;
            t.color = c;
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.rectTransform.sizeDelta = new Vector2(140f, 50f);
            t.rectTransform.anchoredPosition = at;
            return t;
        }

        void OnDestroy()
        {
            if (dots) Destroy(dots);
            if (glass) Destroy(glass);
            if (plate) Destroy(plate);
        }

        void LateUpdate()
        {
            if (!Rig.One || !Rig.One.Ready || !Rig.Him) return;
            Rig.AfterTheFrame();
            if (!canvas) Make();
            float arm = Arm;
            Machines(armWas, arm);
            if (Rig.IsUp)
            {
                HideTheRest(true);
                if (!shown) Open();
                Draw(arm);
            }
            else if (shown)
            {
                shown = false;
                canvas.gameObject.SetActive(false);
                HideTheRest(false);
            }
            else
            {
                warmAsked = false;
                Fires();
                if (warmAsked) Rig.One.Snow.ReadingAt(Rig.Him.transform.position);
            }
            armWas = arm;
        }

        // ---- the HUD: the two bars stay ----
        GameHud hud;
        void HideTheRest(bool hide)
        {
            if (!hud) hud = FindAnyObjectByType<GameHud>();
            if (!hud) return;
            if (hud.Pack) hud.Pack.Visible(!hide);
            if (!hide) return;
            var s = hud.State;
            float life = s.Life, warmth = s.Warmth, light = s.Light;
            bool healing = s.Healing, warming = s.Warming;
            s.Clear();
            s.Life = life;
            s.Warmth = warmth;
            s.Light = light;
            s.Healing = healing;
            s.Warming = warming;
        }

        void Open()
        {
            shown = true;
            canvas.gameObject.SetActive(true);
            middle = Rig.Him.transform.position;
            System.Array.Clear(px, 0, px.Length);
            DeadSide();
            Walked();
            linesRow = 0;
            GroundDots = 0;
            WorstReadMs = sumMs = 0f;
            frames = 0;
            // all round once in the first moments, then with the arm: the glass is not empty when it comes up
            fresh = order.Length;
            next = 0;
            System.Array.Fill(shared, float.NaN);
            System.Array.Fill(feltAt, float.NaN);
            float step = FullMapSettings.StepOf(Rig.Radar), stepPx = step / Rig.ReachM * R;
            var way = new Vector2(Mathf.Sin(128f * Mathf.Deg2Rad), Mathf.Cos(128f * Mathf.Deg2Rad));
            for (int i = 0; i < 3; i++)
            {
                ringNo[i].text = $"{step * (i + 1):0}{(i == 2 ? " m" : "")}";
                ringNo[i].rectTransform.anchoredPosition = way * stepPx * (i + 1);
            }
            glass.SetFloat("_StepPx", stepPx);
        }

        // ---- the ground ----
        void DeadSide()
        {
            if (Rig.Radar != FullMapSettings.Radar.Early80) return;
            for (int i = 0; i < px.Length; i++)
            {
                float x = (i % N + .5f) * Dot - R, y = (i / N + .5f) * Dot - R;
                float d = (-x * .7f - y * .55f) / R + (Mathf.PerlinNoise(x / 60f + 40f, y / 60f + 40f) - .5f) * .3f - .55f;
                px[i].a = (byte)(240f * Mathf.Clamp01(d * 6f));
            }
        }
        bool[] walked;
        int wx0, wz0, wn;
        void Walked()
        {
            const float C = FullMapMemory.CellM;
            float reach = Rig.ReachM;
            var from = FullMapMemory.CellOf(middle - new Vector3(reach, 0f, reach));
            wx0 = from.x;
            wz0 = from.y;
            wn = Mathf.CeilToInt(reach * 2f / C) + 2;
            walked = new bool[wn * wn];
            int w = Mathf.CeilToInt(S.walkedM / C);
            foreach (var c in Rig.Memory.Walked)
            {
                int x = c.x - wx0, z = c.y - wz0;
                if (x < -w || z < -w || x >= wn + w || z >= wn + w) continue;
                for (int j = Mathf.Max(0, z - w); j <= Mathf.Min(wn - 1, z + w); j++)
                    for (int i = Mathf.Max(0, x - w); i <= Mathf.Min(wn - 1, x + w); i++)
                        if (((i - x) * (i - x) + (j - z) * (j - z)) * C * C <= S.walkedM * S.walkedM) walked[j * wn + i] = true;
            }
        }
        bool IsWalked(Vector3 p)
        {
            var c = FullMapMemory.CellOf(p);
            int x = c.x - wx0, z = c.y - wz0;
            return x >= 0 && z >= 0 && x < wn && z < wn && walked[z * wn + x];
        }
        // heights at the dots' corners; a line passes where two sides of a dot stand on different steps
        readonly float[] high = new float[(N + 1) * (N + 1)];
        float stepM;
        void Lines()
        {
            if (linesRow > N) return;
            float m = Rig.ReachM / R * Dot, x0 = middle.x - Rig.ReachM, z0 = middle.z - Rig.ReachM;
            var g = Rig.Ground;
            for (int to = Mathf.Min(N + 1, linesRow + 16); linesRow < to; linesRow++)
                for (int i = 0; i <= N; i++)
                {
                    float x = x0 + i * m, z = z0 + linesRow * m;
                    high[linesRow * (N + 1) + i] = g.Contains(x, z) ? g.GroundHeight(x, z) : Rig.FarHeight(x, z);
                }
            if (linesRow <= N) return;
            float lo = float.MaxValue, hi = float.MinValue;
            for (int j = 0; j <= N; j += 4)
                for (int i = 0; i <= N; i += 4)
                {
                    float h = high[j * (N + 1) + i];
                    if (float.IsNaN(h)) continue;
                    lo = Mathf.Min(lo, h);
                    hi = Mathf.Max(hi, h);
                }
            stepM = 1f;
            foreach (float s in new[] { 1f, 2f, 3f, 5f, 8f, 10f, 15f, 20f, 30f, 50f })
            {
                stepM = s;
                if ((hi - lo) / s <= S.heightSteps) break;
            }
            for (int j = 0; j < N; j++)
                for (int i = 0; i < N; i++)
                {
                    int q = j * (N + 1) + i, k = j * N + i;
                    float a = high[q], b = high[q + 1], c = high[q + N + 1];
                    if (float.IsNaN(a) || float.IsNaN(b) || float.IsNaN(c)) continue;
                    int s = Mathf.FloorToInt(a / stepM);
                    if (s == Mathf.FloorToInt(b / stepM) && s == Mathf.FloorToInt(c / stepM) || !IsWalked(DotPos(k))) continue;
                    px[k].r = 255;
                    GroundDots++;
                }
        }

        // ---- warm ground ----
        float firesT;
        bool warmAsked;
        int askFire;
        /// <summary>The fires he knows. While the map is down too, so that one he walked away from is on it later</summary>
        void Fires()
        {
            var W = Rig.Fire ? Rig.Fire.W : null;
            var g = Rig.Ground;
            if (W == null || g == null) return;
            var known = Rig.Memory.Fires;
            if (Time.time >= firesT)
            {
                firesT = Time.time + .5f;
                was.Clear();
                was.AddRange(known);
                // a fire that is gone though its ground is here has burnt out; one whose ground is asleep is kept as it was
                known.RemoveAll(f => g.Contains(f.At.x, f.At.z));
                for (int i = 0; i < known.Count; i++)
                {
                    var f = known[i];
                    f.Live = false;
                    known[i] = f;
                }
                foreach (var gr in W.Groups)
                {
                    if (gr.Held || gr.Kw - gr.CarriedKw <= .05f) continue;
                    var f = new FullMapMemory.Fire { At = gr.At, EdgeM = W.WarmEdgeM(gr), Live = true, WarmM = -1f };
                    foreach (var o in was) if (FullMapMemory.Flat(o.At - gr.At) < 1f) f.WarmM = Mathf.Min(o.WarmM, f.EdgeM);
                    known.Add(f);
                }
                next1 = true;
            }
            // how far one really warms costs rays: one fire at a time, the ones never asked first
            if (known.Count == 0 || (!next1 && !Rig.IsUp)) return;
            int ask = known.FindIndex(f => f.Live && f.WarmM < 0f);
            if (ask < 0)
            {
                if (!next1) return;
                ask = askFire++ % known.Count;
            }
            next1 = false;
            if (!known[ask].Live) return;
            var one = known[ask];
            one.WarmM = WarmOut(one.At, one.EdgeM);
            known[ask] = one;
        }
        bool next1;
        readonly List<FullMapMemory.Fire> was = new List<FullMapMemory.Fire>();
        // how far out it really warms him, on the side where it reaches farthest; 0: nobody
        float WarmOut(Vector3 at, float edge)
        {
            float far = 0f;
            for (int i = 0; i < 4; i++)
                for (float m = edge * .85f; m > .8f; m *= .6f)
                {
                    if (m <= far) break;
                    var p = at + Quaternion.Euler(0f, i * 90f, 0f) * Vector3.forward * m;
                    if (Felt(p) <= 0f) continue;
                    far = m;
                    break;
                }
            return far;
        }
        /// <summary>What he would feel standing there: the number in the ring of the HUD</summary>
        public float Felt(Vector3 p)
        {
            var snow = Rig.One.Snow;
            var g = Rig.Ground;
            if (g.Contains(p.x, p.z)) p.y = g.SurfaceHeight(p.x, p.z);
            warmAsked = true;
            var w = Rig.Him;
            return snow.ReadingAt(p).FeltC + SnowRig.ClothesC - (w.Settings != null ? w.Wet * w.Settings.wetChillC : 0f);
        }
        // Asking costs rays against the snow (about 1 ms in the editor), so: on opening four dots share one answer, then the arm asks every other dot, the rest the next time round; and no longer than budgetMs in a frame
        readonly float[] shared = new float[N * N / 4];
        readonly float[] feltAt = new float[N * N];
        int turnNo;
        void Warmth(float arm)
        {
            var known = Rig.Memory.Fires;
            bool all = fresh > 0;
            float t0 = Time.realtimeSinceStartup, budget = S.budgetMs * (all ? 1.6f : 1f) * .001f;
            for (int guard = 0; guard < order.Length; guard++)
            {
                int i = order[next];
                // two dots can have the same bearing: the second is met too
                if (!all && Mathf.Repeat(bearing[i] - armDots, 360f) > Mathf.Repeat(arm - armDots, 360f)) break;
                if (Time.realtimeSinceStartup - t0 > budget) break;
                var p = DotPos(i);
                bool live = false, open = false;
                float t = -1f;
                foreach (var f in known)
                {
                    float d = FullMapMemory.Flat(p - f.At);
                    if (d > f.EdgeM) continue;
                    live |= f.Live;
                    // its ground is asleep, nothing can be asked there: as wide as it was
                    if (!f.Live && d <= f.WarmM) t = Mathf.Max(t, .6f * (1f - d / f.WarmM));
                    if (S.openFire == FullMapSettings.OpenFire.Shown) open = true;
                }
                if (live)
                {
                    float felt;
                    int four = i / N / 2 * (N / 2) + i % N / 2;
                    if (all)
                    {
                        if (float.IsNaN(shared[four])) shared[four] = Felt(p);
                        felt = shared[four];
                    }
                    else felt = float.IsNaN(feltAt[i]) || (i % N + i / N + turnNo) % 2 == 0 ? Felt(p) : feltAt[i];
                    feltAt[i] = felt;
                    if (felt > 0f) t = Mathf.Max(t, Mathf.Clamp01(felt / 22f));
                }
                else feltAt[i] = float.NaN;
                px[i].g = t < 0f ? (byte)(open ? 1 : 0) : (byte)(2 + Mathf.RoundToInt(t * 253f));
                armDots = bearing[i];
                next++;
                if (next >= order.Length)
                {
                    next = 0;
                    turnNo++;
                }
                if (all && --fresh <= 0)
                {
                    // from here on with the arm
                    next = 0;
                    while (next < order.Length - 1 && bearing[order[next]] <= arm) next++;
                    armDots = arm;
                    break;
                }
            }
            WarmDots = OpenDots = 0;
            for (int i = 0; i < px.Length; i++)
                if (px[i].g > 1) WarmDots++;
                else if (px[i].g == 1) OpenDots++;
        }
        float armDots;
        void Rim()
        {
            float reach = Rig.ReachM;
            for (int i = 0; i < px.Length; i++) px[i].b = 0;
            foreach (var f in Rig.Memory.Fires)
            {
                var d = f.At - middle;
                float m = FullMapMemory.Flat(d);
                if (m <= reach || m > reach * 2f || (f.WarmM <= 0f && S.openFire == FullMapSettings.OpenFire.NotShown)) continue;
                float b = Bearing(d.x, d.z), strong = Mathf.Lerp(1f, .45f, m / reach - 1f);
                for (int i = 0; i < px.Length; i++)
                {
                    float x = (i % N + .5f) * Dot - R, y = (i / N + .5f) * Dot - R, r = Mathf.Sqrt(x * x + y * y);
                    float deep = (r - (R - 7f * Dot)) / (7f * Dot);
                    if (deep <= 0f || deep > 1f) continue;
                    float off = Mathf.DeltaAngle(b, bearing[i]) / 9f;
                    byte v = (byte)(255f * strong * Mathf.Exp(-off * off) * Mathf.Sqrt(deep));
                    if (v > px[i].b) px[i].b = v;
                }
            }
        }

        // ---- the machines ----
        void Machines(float from, float to)
        {
            var me = Rig.Him.transform.position;
            float reach = Rig.ReachM, turn = Mathf.Max(.1f, S.turnS);
            var sw = SwarmRig.I;
            for (int i = Blips.Count - 1; i >= 0; i--)
            {
                var b = Blips[i];
                bool lives = b.Big ? b.Big.Now != SwarmBreaker.State.Dead : b.K >= 0 && sw && sw.IsAlive(b.K);
                var at = !lives ? b.At : b.Big ? b.Big.transform.position : sw.Pos[b.K];
                bool met = Swept(from, to, Bearing(b.At.x - me.x, b.At.z - me.z));
                // the arm is where it was drawn, or a whole turn has gone by: it is there no longer, or it is drawn where it is now
                if (!met && Time.time - b.Met < turn) continue;
                Blips.RemoveAt(i);
                if (lives && FullMapMemory.Flat(at - me) <= reach) Blips.Add(new Blip { K = b.K, Big = b.Big, At = at, Met = Time.time });
            }
            smallAt.Clear();
            for (int i = 0; i < Blips.Count; i++) if (!Blips[i].Big) smallAt[Blips[i].K] = i;
            if (sw)
                for (int k = 0; k < sw.Count; k++)
                    if (sw.IsAlive(k)) Meet(k, null, sw.Pos[k]);
            foreach (var b in SwarmBreaker.All)
                if (b && b.Now != SwarmBreaker.State.Dead) Meet(-1, b, b.transform.position);

            void Meet(int k, SwarmBreaker big, Vector3 at)
            {
                float x = at.x - me.x, z = at.z - me.z;
                if (x * x + z * z > reach * reach || !Swept(from, to, Bearing(x, z))) return;
                int old = big ? Blips.FindIndex(q => q.Big == big) : smallAt.TryGetValue(k, out int s) ? s : -1;
                var b = new Blip { K = k, Big = big, At = at, Met = Time.time };
                if (old >= 0) Blips[old] = b;
                else Blips.Add(b);
            }
        }
        /// <summary>Where on the glass, px from its middle</summary>
        public Vector2 OnGlass(Vector3 p) => new Vector2(p.x - middle.x, p.z - middle.z) * (R / Rig.ReachM);

        // ---- a frame of it ----
        static readonly Color ice = new Color32(176, 212, 230, 255), him = new Color32(180, 236, 255, 255), ash = new Color32(226, 172, 160, 255), white = Color.white;
        static readonly Color[] red = { new Color32(240, 106, 90, 255), new Color32(255, 122, 106, 255), new Color32(236, 102, 86, 255) };
        static readonly float[] small = { 12f, 9f, 7.5f }, large = { 18f, 15f, 13f };
        readonly Vector4[] slips = new Vector4[5];
        int tick = -1;
        struct Drawn { public Vector2 At; public float R; public Color C; public bool Big; public Vector3 World; }
        readonly List<Drawn> drawn = new List<Drawn>();

        void Draw(float arm)
        {
            float up = Mathf.SmoothStep(0f, 1f, Rig.Raised);
            float tall = ((RectTransform)canvas.transform).rect.height;
            root.anchoredPosition = new Vector2(0f, (up - 1f) * (tall + 80f));

            // knocked or thrown, or on something that moves: the middle is where he is
            if (FullMapMemory.Flat(Rig.Him.transform.position - middle) > Rig.ReachM / R * Dot) Open();
            warmAsked = false;
            float ms = Time.realtimeSinceStartup;
            Lines();
            Fires();
            Warmth(arm);
            ms = (Time.realtimeSinceStartup - ms) * 1000f;
            WorstReadMs = Mathf.Max(WorstReadMs, ms);
            sumMs += ms;
            frames++;
            // the last asked is what the camp's wind rule remembers (WindKeepNow, KeepNow): his own place again
            if (warmAsked) Rig.One.Snow.ReadingAt(Rig.Him.transform.position);
            if (tick != (int)(Time.time * 6f))
            {
                tick = (int)(Time.time * 6f);
                Rim();
                int n = Rig.Radar == FullMapSettings.Radar.Early80 ? 5 : 3;
                for (int i = 0; i < 5; i++)
                    slips[i] = i < n ? new Vector4(Random.Range(-R, R), Random.Range(4f, 22f), Random.Range(-34f, 34f), 0f) : new Vector4(9999f, 0f, 0f, 0f);
            }
            dots.SetPixels32(px);
            dots.Apply(false);
            float night = Rig.One.Clock != null ? 1f - Mathf.Clamp01(Rig.One.Clock.Light) : 0f;
            glass.SetVectorArray("_Slips", slips);
            glass.SetFloat("_Arm", arm);
            glass.SetFloat("_Tick", tick % 997);
            glass.SetFloat("_Night", night);
            plate.SetFloat("_Night", night);
            plate.SetVector("_Px", ((RectTransform)canvas.transform).rect.size);
            float metal = Mathf.Lerp(1f, .62f, night);
            ringImg.color = new Color(metal, metal, metal, 1f);
            Marks(arm);
        }

        // ---- the metres: beside their mark, where they lie over nothing else ----
        struct Box { public Vector2 At, Half; }
        readonly List<Box> taken = new List<Box>();
        int nearWay, sleeperWay;
        /// <summary>For a gate: the ring numbers that give way to a mark just now</summary>
        public int RingNosHidden { get; private set; }
        /// <summary>For a gate: the metres written beside the nearest found sleeper, -1 if none is drawn</summary>
        public float SleeperM { get; private set; } = -1f;
        static readonly Vector2 nearHalf = new Vector2(48f, 17f), sleeperHalf = new Vector2(44f, 15f);
        int Over(Vector2 at, Vector2 half)
        {
            int n = 0;
            foreach (var d in drawn)
            {
                var q = new Vector2(Mathf.Max(0f, Mathf.Abs(d.At.x - at.x) - half.x), Mathf.Max(0f, Mathf.Abs(d.At.y - at.y) - half.y));
                if (q.magnitude < d.R + 6f) n++;
            }
            foreach (var b in taken)
                if (Mathf.Abs(b.At.x - at.x) < b.Half.x + half.x && Mathf.Abs(b.At.y - at.y) < b.Half.y + half.y) n++;
            // past the glass it cannot be read
            if (new Vector2(Mathf.Abs(at.x) + half.x, Mathf.Abs(at.y) + half.y).magnitude > R - 8f) n += 3;
            return n;
        }
        // stays where it was as long as nothing better is free, so it does not jump about
        int Best(int was, int ways, System.Func<int, Vector2> at, Vector2 half)
        {
            int best = was, least = Over(at(was), half);
            for (int i = 0; i < ways && least > 0; i++)
            {
                int n = Over(at(i), half);
                if (n >= least) continue;
                best = i;
                least = n;
            }
            LabelsOver += least;
            return best;
        }

        void Marks(float arm)
        {
            LabelsOver = 0;
            marks.Begin();
            var way = new Vector2(Mathf.Sin(arm * Mathf.Deg2Rad), Mathf.Cos(arm * Mathf.Deg2Rad));
            marks.Line(way * 40f, way * (R * .975f), 2.6f, him);

            drawn.Clear();
            int nearest = -1;
            var me = Rig.Him.transform.position;
            NearestM = -1f;
            foreach (var b in Blips)
            {
                float past = (Time.time - b.Met) / Mathf.Max(.1f, S.turnS) * 360f;
                int age = past < 60f ? 0 : past < 170f ? 1 : 2;
                var at = OnGlass(b.At);
                if (at.magnitude > R - 6f) continue;
                drawn.Add(new Drawn { At = at, R = (b.Big ? large : small)[age], C = red[age], Big = b.Big, World = b.At });
                float m = FullMapMemory.Flat(b.At - me);
                if (nearest >= 0 && m >= NearestM) continue;
                nearest = drawn.Count - 1;
                NearestM = m;
            }
            var dark = new Color(0f, 0f, 0f, .85f);
            foreach (var d in drawn) marks.Disc(d.At, d.R + 5f, dark, 1.5f);
            Necks = 0;
            for (int i = 0; i < drawn.Count; i++)
                for (int j = i + 1; j < drawn.Count; j++)
                    if (marks.Neck(drawn[i].At, drawn[i].R, drawn[j].At, drawn[j].R, 8f, drawn[i].C)) Necks++;
            foreach (var d in drawn) marks.Disc(d.At, d.R, d.C);

            taken.Clear();
            // wide: a number beside a ring's number in one row would be read as one
            foreach (var r in ringNo) taken.Add(new Box { At = r.rectTransform.anchoredPosition, Half = new Vector2(125f, 26f) });
            taken.Add(new Box { At = north.rectTransform.anchoredPosition, Half = new Vector2(22f, 24f) });
            taken.Add(new Box { At = Vector2.zero, Half = new Vector2(24f, 24f) });
            foreach (var s in SwarmSleeper.All)
                if (s && !s.Taken && Rig.Memory.IsFound(s.transform.position)) taken.Add(new Box { At = OnGlass(s.transform.position), Half = new Vector2(20f, 20f) });

            // a ring's number gives way to a mark that lies on it: the number says nothing new, the mark does
            RingNosHidden = 0;
            foreach (var r in ringNo)
            {
                var at = r.rectTransform.anchoredPosition;
                bool Under(Vector2 p, float rad) => Mathf.Abs(p.x - at.x) < 24f + rad && Mathf.Abs(p.y - at.y) < 13f + rad;
                bool hide = false;
                foreach (var d in drawn) hide |= Under(d.At, d.R);
                foreach (var s in SwarmSleeper.All)
                    if (s && !s.Taken && Rig.Memory.IsFound(s.transform.position)) hide |= Under(OnGlass(s.transform.position), 17f);
                r.enabled = !hide;
                if (hide) RingNosHidden++;
            }

            near.enabled = nearest >= 0;
            if (nearest >= 0)
            {
                var d = drawn[nearest];
                float half = d.Big ? 30f : 24f;
                // four sides near, then the same farther out
                Vector2 Turn(int i) => new Vector2(i % 2 == 0 ? -1f : 1f, i / 2 % 2 == 0 ? 1f : -1f);
                float Out(int i) => 16f + i / 4 * 22f;
                nearWay = Best(nearWay, 12, i => d.At + Turn(i) * (half + Out(i)) + new Vector2(Turn(i).x * 60f, 0f), nearHalf);
                float side = Turn(nearWay).x, rise = Turn(nearWay).y;
                var c = red[1];
                marks.Corners(d.At, half, 9f, 2.4f, c);
                var corner = d.At + new Vector2(side * half, rise * half);
                var knee = corner + new Vector2(side, rise) * Out(nearWay);
                marks.Line(corner, knee, 2f, c);
                marks.Line(knee, knee + new Vector2(side * 10f, 0f), 2f, c);
                near.text = $"{NearestM:0} m";
                near.color = c;
                near.rectTransform.anchoredPosition = knee + new Vector2(side * 60f, 0f);
                taken.Add(new Box { At = near.rectTransform.anchoredPosition, Half = nearHalf });
                taken.Add(new Box { At = d.At, Half = Vector2.one * half });
            }

            sleeper.enabled = false;
            float best = float.MaxValue;
            Vector2 bestAt = default;
            foreach (var s in SwarmSleeper.All)
            {
                if (!s || s.Taken || !Rig.Memory.IsFound(s.transform.position)) continue;
                var at = OnGlass(s.transform.position);
                if (at.magnitude > R - 20f) continue;
                marks.Disc(at, 21f, new Color(0f, 0f, 0f, .7f), 3f);
                marks.Ring(at, 17f, 6, 0f, 2.4f, ash);
                marks.Line(at - new Vector2(7f, 0f), at + new Vector2(7f, 0f), 2.4f, ash);
                float m = FullMapMemory.Flat(s.transform.position - me);
                if (m >= best) continue;
                best = m;
                bestAt = at;
                sleeper.enabled = true;
                sleeper.text = $"{m:0} m";
                sleeper.color = ash;
            }
            SleeperM = sleeper.enabled ? best : -1f;
            if (sleeper.enabled)
            {
                Vector2 Beside(int i) => i < 4 ? bestAt + new Vector2(i % 2 == 0 ? -66f : 66f, i / 2 == 0 ? 22f : -22f) : bestAt + new Vector2(0f, i == 4 ? 42f : -42f);
                sleeperWay = Best(sleeperWay, 6, Beside, sleeperHalf);
                sleeper.rectTransform.anchoredPosition = Beside(sleeperWay);
            }

            if (HoldAt >= 0f || GazeRig.I && GazeRig.I.State == GazeState.Locked)
            {
                float f = HoldAt >= 0f ? HoldAt : Time.time % 1.6f / 1.6f, s = Mathf.Lerp(84f, 32f, Mathf.Min(1f, f * 1.35f)), b = .35f + .5f * f;
                marks.Corners(Vector2.zero, s, s * .45f, 2.4f, new Color(1f, 1f, 1f, b));
                marks.Corners(Vector2.zero, 32f, 14f, 3f, white);
            }
            marks.Disc(Vector2.zero, 22f, new Color(0f, 0f, 0f, .55f), 6f);
            marks.Arrow(Vector2.zero, 18f, Rig.Him.transform.eulerAngles.y, him);
            marks.Send();
        }
    }
}
