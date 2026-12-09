using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Building state icons (UI Designer - Hotbar icon set v1, section 3; Art ICO_State_*_v01): one icon per building, the worst
    // state wins, a state must last state_icon_grace_s (1.5 s) first. Billboards drawn in screen space over the building,
    // 1.2 m above its top, about 0.5 m across but never under 32 px (x UI scale), point-filtered, pulsing in brightness (1 s).
    // Hidden in fight mode except Damaged.
    public static class StateIcons
    {
        public static readonly string[] Names = { "", "Damaged", "NoPower", "NoFuel", "NoInput", "OutputFull" };
        static readonly Texture2D[] tex = new Texture2D[6];
        static bool loaded;
        struct Seen { public int raw; public float since; }
        static readonly Dictionary<Building, Seen> seen = new Dictionary<Building, Seen>();
        static readonly Dictionary<Building, float> tops = new Dictionary<Building, float>();
        public static Texture2D Tex(int st)
        {
            if (!loaded)
            {
                loaded = true;
                for (int i = 1; i < 6; i++)
                {
#if UNITY_EDITOR
                    tex[i] = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/_Game/Art/UI/StateIcons/ICO_State_{Names[i]}_v01.png");
#else
                    tex[i] = Resources.Load<Texture2D>($"UI/StateIcons/ICO_State_{Names[i]}_v01");
#endif
                    if (tex[i]) tex[i].filterMode = FilterMode.Point;
                }
            }
            if (st == 2 && Heat.On) return Flame; // PF-4 item 12: no heat shows a flame, not the electricity sign
            return st > 0 && st < 6 ? tex[st] : null;
        }
        // PF-4 item 12: the no-heat icon drawn in code, the same plate as the others: dark square, brass rim, a flame, the slash
        static Texture2D flame;
        public static Texture2D Flame
        {
            get
            {
                if (flame) return flame;
                const int N = 32; flame = new Texture2D(N, N, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
                var px = new Color[N * N];
                for (int y = 0; y < N; y++)
                    for (int x = 0; x < N; x++)
                    {
                        float u = (x + 0.5f) / N * 2f - 1f, v = (y + 0.5f) / N * 2f - 1f; // -1..1, v up
                        bool rim = Mathf.Max(Mathf.Abs(u), Mathf.Abs(v)) > 0.84f;
                        // a teardrop: a round foot (centre 0,-0.25, r 0.38) narrowing to a tip at v 0.62, the tip leaning with a sway
                        float w = v < -0.25f ? Mathf.Sqrt(Mathf.Max(0f, 0.1444f - (v + 0.25f) * (v + 0.25f))) : 0.38f * Mathf.Max(0f, 1f - (v + 0.25f) / 0.87f);
                        float fu = u - 0.12f * Mathf.Max(0f, v + 0.25f) * (v + 0.25f);
                        bool outer = Mathf.Abs(fu) < w, inner = Mathf.Abs(fu) < w * 0.5f && v < 0.25f;
                        bool slash = Mathf.Abs(u + v) < 0.13f && Mathf.Abs(u) < 0.72f; // the "no" stroke, top left to bottom right
                        px[y * N + x] = rim ? new Color(0.72f, 0.58f, 0.32f) : slash ? new Color(0.85f, 0.82f, 0.75f) : inner ? new Color(1f, 0.85f, 0.35f)
                            : outer ? new Color(0.95f, 0.45f, 0.1f) : new Color(0.13f, 0.12f, 0.11f);
                    }
                flame.SetPixels(px); flame.Apply(false);
                return flame;
            }
        }
        // job 2e: the pick-up icon for the prompt band, drawn in code on the same plate: an arrow up out of a tray
        static Texture2D pick;
        public static Texture2D Pick
        {
            get
            {
                if (pick) return pick;
                const int N = 32; pick = new Texture2D(N, N, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
                var px = new Color[N * N];
                for (int y = 0; y < N; y++)
                    for (int x = 0; x < N; x++)
                    {
                        float u = (x + 0.5f) / N * 2f - 1f, v = (y + 0.5f) / N * 2f - 1f; // -1..1, v up
                        bool rim = Mathf.Max(Mathf.Abs(u), Mathf.Abs(v)) > 0.84f;
                        bool tray = (v > -0.62f && v < -0.46f && Mathf.Abs(u) < 0.55f) || (v >= -0.62f && v < -0.2f && Mathf.Abs(u) > 0.42f && Mathf.Abs(u) < 0.58f);
                        bool stem = Mathf.Abs(u) < 0.1f && v > -0.35f && v < 0.3f;
                        bool head = v >= 0.2f && v < 0.62f && Mathf.Abs(u) < (0.62f - v) * 0.85f;
                        px[y * N + x] = rim ? new Color(0.72f, 0.58f, 0.32f) : tray ? new Color(0.72f, 0.58f, 0.32f) : stem || head ? new Color(0.85f, 0.82f, 0.75f) : new Color(0.13f, 0.12f, 0.11f);
                    }
                pick.SetPixels(px); pick.Apply(false);
                return pick;
            }
        }
        // the state to show now (after the grace), 0 = none
        public static int Shown(Building b)
        {
            int raw = b.RawState;
            if (!seen.TryGetValue(b, out var s) || s.raw != raw) { s = new Seen { raw = raw, since = Time.time }; seen[b] = s; }
            return raw > 0 && Time.time - s.since >= Knobs.Get("state_icon_grace_s", 1.5f) ? raw : 0;
        }
        // world point 1.2 m over the building's top (the top is measured once from its renderers)
        public static Vector3 Anchor(Building b)
        {
            if (!tops.TryGetValue(b, out var top))
            {
                top = 0.5f;
                var v = Views.Get(b.id); // plain-data base: the renderers are the view's
                if (v) foreach (var r in v.GetComponentsInChildren<Renderer>()) top = Mathf.Max(top, r.bounds.max.y);
                tops[b] = top;
            }
            var c = Views.PosOf(b);
            if (b.size.x > 1 || b.size.y > 1) c = new Vector3(b.origin.x + (b.size.x - 1) * 0.5f, 0f, b.origin.y + (b.size.y - 1) * 0.5f);
            return new Vector3(c.x, top + 1.2f, c.z);
        }
        public static void Forget() { seen.Clear(); tops.Clear(); }
        public static void Prune() { var dead = new List<Building>(); foreach (var k in seen.Keys) if (!Building.Live(k)) dead.Add(k); foreach (var k in dead) { seen.Remove(k); tops.Remove(k); } }
    }

    public partial class Hud
    {
        float altK, traysK; bool altWas; static int altPresses;
        public static bool AltForce; // tests and screenshots: acts as a held Alt
        float carryK, carryChangeT = -99f; int carryLast = -1, carryDelta;

        // ---- building state icons over the world
        void StateIconPass(float s)
        {
            var cam = Camera.main; if (!cam || Event.current.type != EventType.Repaint || Storm.HudBlind) return; // TUNE-1: none in a blizzard
            if (Time.frameCount % 300 == 0) StateIcons.Prune();
            float pulse = 0.78f + 0.22f * Mathf.Sin(Time.unscaledTime * Mathf.PI * 2f);
            foreach (var b in Grid.all)
            {
                if (b == null || b.wrecked) continue;
                int st = StateIcons.Shown(b);
                if (st == 0 || (Fight.On && st != 1)) continue;
                var tx = StateIcons.Tex(st); if (!tx) continue;
                var w = StateIcons.Anchor(b); if (BuildSight.Hidden(w)) continue; // PLAY3-1: none past third person's sight
                var p = cam.WorldToScreenPoint(w); if (p.z <= 0) continue;
                float px = Mathf.Max(32f * s, Mathf.Abs(cam.WorldToScreenPoint(w + cam.transform.right * 0.5f).x - p.x));
                var r = new Rect(p.x - px * 0.5f, Screen.height - p.y - px, px, px);
                if (r.xMax < 0 || r.x > Screen.width || r.yMax < 0 || r.y > Screen.height) continue;
                var old = GUI.color; GUI.color = new Color(pulse, pulse, pulse, 1f);
                GUI.DrawTexture(r, tx, ScaleMode.ScaleToFit, true);
                GUI.color = old;
            }
        }

        // ---- hold Alt: what is inside everything (ui-alt-labels A)
        void AltUpdate(float dt)
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            bool key = AltForce || kb != null && (kb.leftAltKey.isPressed || kb.rightAltKey.isPressed);
            traysK = key ? Mathf.MoveTowards(traysK, 1f, dt / 0.1f) : Mathf.MoveTowards(traysK, 0f, dt / 0.15f); // lean HUD: the trays plate on demand, any camera
            bool held = key && !IsoCamera.Third;
            if (held && !altWas) altPresses++;
            altWas = held;
            altK = held ? Mathf.MoveTowards(altK, 1f, dt / 0.1f) : Mathf.MoveTowards(altK, 0f, dt / 0.15f);
        }
        // the prompt band line while Alt is held (the first 3 holds only)
        string AltPrompt => altK > 0.5f && altPresses <= 3 ? "ALT: Held: what is inside everything" : null;

        struct AltLabel { public Vector3 w; public string name, value, sub; public Color vc; public int st; public float dist; }
        readonly List<AltLabel> altList = new List<AltLabel>();
        readonly List<Rect> altTaken = new List<Rect>();
        void AltLabels(float s)
        {
            if (altK <= 0.01f || IsoCamera.Third || Event.current.type != EventType.Repaint || Storm.HudBlind) return; // TUNE-1: none in a blizzard
            var cam = Camera.main; if (!cam) return;
            altList.Clear(); altTaken.Clear();
            var cp = cam.transform.position;
            foreach (var b in Grid.all)
            {
                if (b == null || b.wrecked) continue;
                string name, value; Color vc = CBone;
                if (b.AltInfo(out name, out int n, out int cap))
                {
                    value = cap > 0 ? $"{n} / {cap}" : $"{n}";
                    vc = cap > 0 && n >= cap ? CHeat : n == 0 ? CCold : CBone;
                }
                else if (b.AltRoute != null) { name = ""; value = b.AltRoute; }
                else continue;
                var w = StateIcons.Anchor(b); if (BuildSight.Hidden(w)) continue; // PLAY3-1
                altList.Add(new AltLabel { w = w, name = name, value = value, vc = vc, st = StateIcons.Shown(b), dist = (w - cp).sqrMagnitude });
            }
            EngineAltLabels(cp);
            altList.Sort((a, c) => a.dist.CompareTo(c.dist)); // nearest first: it keeps its place, the farther one drops
            // keep-out: the player and the prompt band
            var en = Engineer.I; Rect player = default; bool hasPlayer = false;
            if (en)
            {
                var a = cam.WorldToScreenPoint(en.transform.position); var b2 = cam.WorldToScreenPoint(en.transform.position + Vector3.up * 2f);
                if (a.z > 0) { float top = Screen.height - b2.y, bot = Screen.height - a.y; player = new Rect(a.x - 40 * s, top - 8 * s, 80 * s, bot - top + 16 * s); hasPlayer = true; }
            }
            var band = new Rect(0, 918 * s, Screen.width, 40 * s);
            var nameSt = Txt(20, A(CBone, 0.67f * altK)); var valSt = Txt(20, CBone, true);
            foreach (var l in altList)
            {
                var p = cam.WorldToScreenPoint(l.w); if (p.z <= 0) continue;
                float x = p.x, yb = Screen.height - p.y; // the stem foot
                valSt.normal.textColor = A(l.vc, altK);
                var nc = string.IsNullOrEmpty(l.name) ? Vector2.zero : nameSt.CalcSize(new GUIContent(l.name + " "));
                var vcz = valSt.CalcSize(new GUIContent(l.value));
                var tx = StateIcons.Tex(l.st);
                float icon = tx ? 24 * s + 4 * s : 0f, pad = 8 * s, h = 28 * s;
                float wdt = pad * 2 + icon + nc.x + vcz.x;
                var r = new Rect(x - wdt * 0.5f, yb - 16 * s - h, wdt, h);
                if (r.xMax < 0 || r.x > Screen.width || r.yMax < 0 || r.y > Screen.height) continue;
                if (hasPlayer && r.Overlaps(player) || r.Overlaps(band)) continue;
                bool clash = false; foreach (var t in altTaken) if (t.Overlaps(r)) { clash = true; break; }
                if (clash) continue;
                altTaken.Add(r);
                Fill(new Rect(x - 1 * s, yb - 16 * s, 2 * s, 16 * s), A(l.vc, 0.6f * altK)); // the stem
                Fill(r, A(CHaze, 0.9f * altK));
                Border(r, 2 * s, A(l.vc, 0.6f * altK));
                float cx = r.x + pad;
                if (tx) { var old = GUI.color; GUI.color = new Color(1, 1, 1, altK); GUI.DrawTexture(new Rect(cx, r.y + (h - 24 * s) * 0.5f, 24 * s, 24 * s), tx, ScaleMode.ScaleToFit, true); GUI.color = old; cx += icon; }
                if (nc.x > 0) { GUI.Label(new Rect(cx, r.y, nc.x, h), l.name + " ", nameSt); cx += nc.x; }
                GUI.Label(new Rect(cx, r.y, vcz.x + 2, h), l.value, valSt);
                if (!string.IsNullOrEmpty(l.sub)) GUI.Label(new Rect(r.x - 40 * s, r.y - 20 * s, r.width + 80 * s, 20 * s), l.sub, Txt(14, A(CBone, 0.67f * altK), false, TextAnchor.MiddleCenter)); // bar pile: "14 on the shelf"
            }
        }
        // the engine's basins (fuel, ore) and bar plates on each open side; counts are the engine's shared chamber / hopper / tray
        void EngineAltLabels(Vector3 cp)
        {
            var e = EngineCore.I; if (!e || !Layout.TraysOn || EngineCore.Hidden) return; // BASE-0: no engine shelf labels on a plain start
            var list = Layout.List;
            for (int side = 0; side < 4; side++)
            {
                if (!EngineCore.SideOpen(side)) continue;
                var d = Grid.Dirs[side]; var dir = new Vector3(d.x, 0, d.y);
                foreach (var tr in Layout.Trays)
                {
                    if (!tr.open) continue;
                    if (tr.role == "out" && tr.sort == "zoned") // DEL-1: the fuel and ore tray labels are gone with the trays
                    {
                        // P2 bar shelf: one label per zone (iron / any / copper), over the zone's middle column
                        int h = Knobs.GetI("shelf_any_half", 1); var zs = e.ShelfZones(); var n = new int[3];
                        foreach (var k in zs) n[k]++;
                        float lo = tr.offset, hi = tr.offset + tr.width - 1;
                        Add(side, (lo + (-h - 1)) * 0.5f, dir * (tr.depth * 0.5f - 0.5f), "iron bars", n[0], 0, Pile(n[0]));
                        Add(side, 0f, dir * (tr.depth * 0.5f - 0.5f), "bars", n[1], 0, Pile(n[1]));
                        Add(side, (hi + (h + 1)) * 0.5f, dir * (tr.depth * 0.5f - 0.5f), "copper bars", n[2], 0, Pile(n[2]));
                    }
                    else if (tr.role == "out" && tr.id == "out") Add(side, tr.offset + (tr.width - 1) * 0.5f, -dir * 1f, "bars", e.output.Count, 0); // plan 5: no tray cap, the count keeps going
                }
            }
            string Pile(int n) => n > BarDrop.PileCap ? $"{BarDrop.PileCap} on the shelf" : null; // Systems pile spec: some bars are hidden
            void Add(int side, float off, Vector3 shift, string name, int n, int cap, string sub = null)
            {
                int a = Mathf.FloorToInt(off); float f = off - a;
                var w = Vector3.Lerp(Grid.ToWorld(Layout.TileOf(side, a)), Grid.ToWorld(Layout.TileOf(side, a + 1)), f) + shift;
                w.y = 1.3f;
                var vc = cap > 0 && n >= cap ? CHeat : n == 0 ? CCold : CBone;
                altList.Add(new AltLabel { w = w, name = name, value = cap > 0 ? $"{n} / {cap}" : $"{n}", sub = sub, vc = vc, dist = (w - cp).sqrMagnitude });
            }
        }

        // ---- carry auto-hide (ui-carry-autohide A): the plate alpha (carryK) and the last change (carryDelta), once per frame
        void CarryUpdate(Engineer en, bool power, float dt)
        {
            int n = en.carry.Count;
            if (carryLast >= 0 && n != carryLast) { carryDelta = n - carryLast; carryChangeT = Time.unscaledTime; }
            carryLast = n;
            int cap = Knobs.GetI("carry_cap", 0);
            bool show = Time.unscaledTime - carryChangeT < Knobs.Get("carry_show_s", 3f)
                || cap > 0 && n >= cap * Knobs.Get("carry_near_cap", 0.8f)
                || power
                || !string.IsNullOrEmpty(en.Hint) && en.Hint.StartsWith("E") && Layout.NearAnyMouth(en.transform.position)
                || InvOpen
                || Knobs.GetI("carry_always", 0) == 1;
            carryK = show ? Mathf.MoveTowards(carryK, 1f, dt / 0.1f) : Mathf.MoveTowards(carryK, 0f, dt / 0.3f);
        }
    }
}
