using System.Collections.Generic;
using GE.Survival.Inventory;
using UnityEngine;
using UnityEngine.UI;
using Inv = GE.Survival.Inventory.Inventory;

namespace GE.Survival.Hud
{
    // HUD-1 (ONE-1, Lead 12-23): the one HUD of every scene. It knows HudState, HudLook and an inventory, and nothing of the world.
    // One canvas, 1080 px high whatever the screen; every part stays with its own screen edge.
    // Late, so that everybody's Update has written the state.
    [DefaultExecutionOrder(30000)]
    public sealed partial class GameHud : MonoBehaviour
    {
        public HudLook look;
        public readonly HudState State = new HudState();
        public InventoryView Pack { get; private set; }
        /// <summary>The bars of things with a battery (hud.battery_bar)</summary>
        public HudBatteries Batteries { get; private set; }
        /// <summary>Everything on the bottom edge stands this much higher, screen px (a test panel lies there)</summary>
        public float LiftPx;
        /// <summary>All of it away, whatever is told (a run is over)</summary>
        public bool Hidden;
        /// <summary>A gate's camera that sees only the UI: the HUD is drawn by it instead of over the screen</summary>
        public Camera StillCam;

        /// <summary>The scene's HUD, made if there is none; null: the look is not in the project</summary>
        public static GameHud Get()
        {
            var h = FindAnyObjectByType<GameHud>();
            if (h) return h;
            var look = Resources.Load<HudLook>("HudLook");
            if (!look) return null;
            h = new GameObject("HUD").AddComponent<GameHud>();
            h.look = look;
            return h;
        }

        sealed class Shown
        {
            public HudLook.Part P;
            public RectTransform Rt;
            public HudStrip Face;
            // its colour before the light of the place
            public Color Tone;
            public bool NoKey;
            public Text Words;
            public bool On;
            public Shown In;
            // where it is now, in the part it lies in
            public Rect Now;
        }
        readonly List<Shown> all = new List<Shown>();
        readonly Dictionary<string, Shown> byName = new Dictionary<string, Shown>();
        readonly Dictionary<int, string> numbers = new Dictionary<int, string>();
        Canvas canvas;
        RectTransform root;
        int laid = -1;
        // pictures and plates are mixed as the UI Designer's were: on the screen's own values
        Material art;
        Color metal = Color.white, glass = Color.white;
        bool lit;
        public HudTop Top { get; private set; }

        void OnEnable()
        {
            foreach (var other in FindObjectsByType<GameHud>(FindObjectsSortMode.None))
            {
                if (other == this || !other.isActiveAndEnabled) continue;
                Debug.LogError($"HUD-1: there is a HUD already, on '{other.name}'; the one on '{name}' goes off");
                enabled = false;
                return;
            }
            if (!canvas) Make();
            canvas.enabled = true;
        }
        void OnDisable()
        {
            if (canvas) canvas.enabled = false;
        }

        /// <summary>The bar and the pack of this inventory, in this HUD's canvas</summary>
        public InventoryView ShowPack(Inv inv)
        {
            if (Pack) return Pack;
            Pack = gameObject.AddComponent<InventoryView>();
            Pack.BarCell = look.barCell;
            Pack.BarPitch = look.barPitch;
            Pack.BarTop = look.barTop;
            Pack.PackCell = look.packCell;
            Pack.PackPitch = look.packPitch;
            Pack.PackTop = look.packTop;
            Pack.PackHead = look.packHead;
            Pack.PackPad = look.packPad;
            Pack.PackFoot = look.packFoot;
            Pack.Art = Art;
            Pack.PackPicture = look.packPicture;
            Pack.PackBleed = look.packBleed;
            Pack.SlotPicture = look.slotPicture;
            Pack.SlotBleed = look.slotBleed;
            Pack.IconOf = Picture;
            Pack.Begin(inv, look.font, root);
            Batteries = new HudBatteries(look, Pack, root, Art);
            return Pack;
        }

        // PACK-WINDOW-1 step 4: the one window (play.one_window only; the caller asks nothing of this with the switch off), in the same canvas, the bar kept below it
        public GE.Survival.Inventory.OneWindowView Window { get; private set; }
        public GE.Survival.Inventory.OneWindowView ShowWindow(Inv inv)
        {
            if (Window) return Window;
            Window = gameObject.AddComponent<GE.Survival.Inventory.OneWindowView>();
            Window.IconOf = Picture; Window.Bar = Pack;
            Window.Begin(inv, look.font, root, look.barTop);
            return Window;
        }

        // charcoal has no picture file yet: one drawn in code stands in
        Texture Picture(string id)
        {
            var p = look.ThingPicture(id);
            return p ? p : id == HudCoal.Id ? HudCoal.Picture : null;
        }

        // ---- making it ----
        void Make()
        {
            canvas = new GameObject("The one HUD").AddComponent<Canvas>();
            canvas.transform.SetParent(transform, false);
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 40;
            var cs = canvas.gameObject.AddComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1920f, 1080f);
            cs.matchWidthOrHeight = 1f;
            root = (RectTransform)canvas.transform;
        }
        // PACK-WINDOW-1: the mode sign. Until the look has a part of that name, it is the gun name's letters (same font, size and colour),
        // just above the bar plate's left end. A part named "mode sign" in the look takes its place
        void ModeSignPart()
        {
            if (byName.ContainsKey(HudParts.ModeSign)) return;
            var name = look.Of(HudParts.GunName); var bar = look.Of(HudParts.BarPlate);
            if (name == null || bar == null || name.fontPx <= 0) return;
            var b = look.Full(bar);
            var p = new HudLook.Part { name = HudParts.ModeSign, color = name.color, warn = name.warn, fontPx = name.fontPx, align = TextAnchor.MiddleLeft,
                at = new Rect(b.xMin + 6f, b.yMin - name.fontPx - 8f, 200f, name.fontPx + 4f), across = bar.across, up = bar.up };
            var s = new Shown { P = p, Now = p.at };
            s.Rt = new GameObject(p.name).AddComponent<RectTransform>();
            s.Rt.SetParent(root, false);
            s.Words = Letters(s.Rt.gameObject, p);
            s.Rt.gameObject.SetActive(false);
            all.Add(s); byName[p.name] = s;
        }

        void Lay()
        {
            laid = look.Version;
            foreach (var s in all) Destroy(s.Rt.gameObject);
            all.Clear();
            byName.Clear();
            foreach (var p in look.parts)
            {
                var s = new Shown { P = p };
                s.Rt = new GameObject(p.name).AddComponent<RectTransform>();
                s.Rt.SetParent(root, false);
                if (p.fontPx > 0) s.Words = Letters(s.Rt.gameObject, p);
                else if (p.name == HudParts.Aim && !p.picture) Cross(s.Rt, p);
                else
                {
                    s.Face = s.Rt.gameObject.AddComponent<HudStrip>();
                    s.Face.texture = p.picture;
                    s.Face.material = Art;
                    s.Face.raycastTarget = false;
                    s.Face.Cut = p.cut;
                    s.Face.Bleed = p.bleed;
                    s.Face.Cap = p.cap;
                    s.Face.EndLeft = p.ends.x;
                    s.Face.EndRight = p.ends.y;
                }
                s.Now = p.at;
                s.Rt.gameObject.SetActive(false);
                all.Add(s);
                byName[p.name] = s;
            }
            foreach (var s in all)
                if (look.Parent(s.P) != null) s.In = byName[s.P.parent];
            ModeSignPart();
            if (!Pack) return;
            // the pack and the bar's things over the plates
            Pack.ToFront();
        }
        Material Art
        {
            get
            {
                if (!art && look.top && look.top.spriteShader) art = new Material(look.top.spriteShader) { hideFlags = HideFlags.HideAndDontSave };
                return art;
            }
        }
        static RawImage Plain(GameObject g, Texture picture, Color c)
        {
            var r = g.AddComponent<RawImage>();
            r.texture = picture;
            r.color = c;
            r.raycastTarget = false;
            return r;
        }
        Text Letters(GameObject g, HudLook.Part p)
        {
            var t = g.AddComponent<Text>();
            t.font = look.font ? look.font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.fontSize = p.fontPx;
            t.alignment = p.align;
            t.color = p.color;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            g.AddComponent<Outline>().effectColor = look.outline;
            return t;
        }
        // four short lines round an open middle
        static void Cross(RectTransform at, HudLook.Part p)
        {
            float longPx = p.at.width * 0.32f;
            for (int i = 0; i < 4; i++)
            {
                var r = Plain(new GameObject("line"), null, p.color).rectTransform;
                r.SetParent(at, false);
                bool flat = i < 2;
                float side = i % 2 == 0 ? 0f : 1f;
                r.anchorMin = r.anchorMax = r.pivot = flat ? new Vector2(side, 0.5f) : new Vector2(0.5f, side);
                r.sizeDelta = flat ? new Vector2(longPx, 2f) : new Vector2(2f, longPx);
            }
        }
        static float Share(HudSide s) => s == HudSide.Low ? 0f : s == HudSide.Middle ? 0.5f : 1f;
        // a part in another one goes where that one is, and stays with that one's edge
        void Place(Shown s)
        {
            var at = s.Now;
            var top = s;
            for (int deep = 0; top.In != null && deep < 8; deep++)
            {
                top = top.In;
                at.position += top.Now.position;
            }
            if (top.P.up == HudSide.Low) at.y -= LiftPx * 1080f / Screen.height;
            var a = new Vector2(Share(top.P.across), Share(top.P.up));
            s.Rt.anchorMin = s.Rt.anchorMax = a;
            s.Rt.pivot = new Vector2(0f, 1f);
            s.Rt.anchoredPosition = new Vector2(at.x - 1920f * a.x, 1080f - at.y - 1080f * a.y);
            s.Rt.sizeDelta = at.size;
        }

        // ---- the drawing ----
        void LateUpdate()
        {
            if (!look || !canvas) return;
            if (laid != look.Version) Lay();
            Canvas();
            if (Pack) Pack.LiftPx = LiftPx;
            Batteries?.Draw();
            foreach (var s in all)
            {
                s.On = false;
                s.Now = s.P.at;
                s.Tone = s.P.color;
                s.NoKey = false;
            }
            Light(State);
            Draw(State);
            DrawTop();
            foreach (var s in all)
                if (s.On && s.P.with == HudWith.ShowsIt && s.In != null) s.In.On = true;
            foreach (var s in all)
            {
                bool on = Seen(s, 0);
                if (s.Rt.gameObject.activeSelf != on) s.Rt.gameObject.SetActive(on);
                if (!on) continue;
                Place(s);
                if (!s.Face) continue;
                s.Face.Again(s.P.at.size, s.NoKey);
                s.Face.color = s.P.ink == HudInk.Metal ? s.Tone * metal : s.P.ink == HudInk.Glass ? s.Tone * glass : s.Tone;
            }
            State.Clear();
        }
        // day, night, and a fire near him: the metal is lit by what lights him
        void Light(HudState s)
        {
            float day = s.Light < 0f ? 1f : s.Light;
            var m = Color.Lerp(s.Warming ? look.metalFire : look.metalNight, Color.white, day);
            var g = Color.Lerp(s.Warming ? look.glassFire : look.glassNight, Color.white, day);
            float k = lit ? 1f - Mathf.Exp(-3f * Mathf.Min(Time.unscaledDeltaTime, 0.1f) / Mathf.Max(0.01f, look.lightS)) : 1f;
            lit = true;
            metal = Color.Lerp(metal, m, k);
            glass = Color.Lerp(glass, g, k);
            if (Pack) Pack.Metal = metal;
            if (Art && look.top) art.SetFloat("_Behind", Mathf.Lerp(look.top.behindNight, look.top.behindDay, day));
        }
        void DrawTop()
        {
            if (!look.top || !look.top.spriteShader || !look.top.haloShader) return;
            if (Top == null || Top.Old)
            {
                var was = Top;
                Top = new HudTop(look.top, root, look.font);
                if (was != null) Top.TakeFrom(was);
                was?.Remove();
            }
            Top.Metal = metal;
            Top.Draw(State, Mathf.Min(Time.unscaledDeltaTime, 0.1f));
        }
        void OnDestroy()
        {
            Top?.Remove();
            if (art) Destroy(art);
        }
        bool still;
        void Canvas()
        {
            canvas.enabled = !Hidden;
            if (still != (bool)StillCam)
            {
                still = StillCam;
                canvas.renderMode = still ? RenderMode.ScreenSpaceCamera : RenderMode.ScreenSpaceOverlay;
            }
            if (!still) return;
            canvas.worldCamera = StillCam;
            canvas.planeDistance = StillCam.nearClipPlane * 1.05f;
            foreach (var t in canvas.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 5;
        }
        static bool Seen(Shown s, int deep) => s.On && s.P.shown && (s.P.with != HudWith.HidesWithIt || s.In == null || deep > 8 || Seen(s.In, deep + 1));
        Shown Show(string name)
        {
            if (!byName.TryGetValue(name, out var s)) return null;
            s.On = true;
            return s;
        }
        void Write(string name, string words, bool warn = false)
        {
            var s = Show(name);
            if (s == null || !s.Words) return;
            if (s.Words.text != words) s.Words.text = words;
            s.Words.color = warn ? s.P.warn : s.P.color;
        }
        // a sign that is always there, lit or dark
        void Sign(string name, bool lit)
        {
            var s = Show(name);
            if (s == null) return;
            var c = lit ? s.P.color : s.P.warn;
            s.Tone = c;
        }
        // a part that fills from its left
        void Fill(string name, float share, bool warn = false)
        {
            var s = Show(name);
            if (s == null) return;
            s.Now.width = s.P.at.width * Mathf.Clamp01(share);
            Warn(s, warn);
        }
        // the picture made for it, else the warning colour
        static void Warn(Shown s, bool warn)
        {
            if (s.P.warnPicture) s.Face.texture = warn ? s.P.warnPicture : s.P.picture;
            else s.Tone = warn ? s.P.warn : s.P.color;
        }
        string Number(int n)
        {
            if (!numbers.TryGetValue(n, out var s)) numbers[n] = s = n.ToString();
            return s;
        }
        readonly Dictionary<int, string> clocks = new Dictionary<int, string>();
        // 4:05
        string Clock(float seconds)
        {
            int n = Mathf.CeilToInt(Mathf.Max(0f, seconds));
            if (!clocks.TryGetValue(n, out var s)) clocks[n] = s = $"{n / 60}:{n % 60:00}";
            return s;
        }

        // ---- for the gate ----
        /// <summary>The parts on the screen now</summary>
        public IEnumerable<string> OnScreen
        {
            get
            {
                foreach (var s in all)
                    if (s.Rt.gameObject.activeInHierarchy) yield return s.P.name;
            }
        }
        /// <summary>Where a part is drawn, screen px from the top left</summary>
        public Rect Drawn(string name)
        {
            var c = new Vector3[4];
            byName[name].Rt.GetWorldCorners(c);
            return new Rect(c[1].x, Screen.height - c[1].y, c[2].x - c[1].x, c[1].y - c[0].y);
        }
        public string Written(string name) => byName[name].Words ? byName[name].Words.text : "";
        public bool Canvases(out int n)
        {
            n = GetComponentsInChildren<Canvas>().Length;
            return n == 1;
        }
    }
}
