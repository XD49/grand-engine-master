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
            public RawImage Face;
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
            Pack.Begin(inv, look.font, root);
            return Pack;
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
                else s.Face = Plain(s.Rt.gameObject, p.picture, p.color);
                s.Now = p.at;
                s.Rt.gameObject.SetActive(false);
                all.Add(s);
                byName[p.name] = s;
            }
            foreach (var s in all)
                if (look.Parent(s.P) != null) s.In = byName[s.P.parent];
            if (!Pack) return;
            // the pack and the bar's things over the plates
            Pack.ToFront();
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
            foreach (var s in all)
            {
                s.On = false;
                s.Now = s.P.at;
            }
            Draw(State);
            DrawTop();
            foreach (var s in all)
                if (s.On && s.P.with == HudWith.ShowsIt && s.In != null) s.In.On = true;
            foreach (var s in all)
            {
                bool on = Seen(s, 0);
                if (s.Rt.gameObject.activeSelf != on) s.Rt.gameObject.SetActive(on);
                if (on) Place(s);
            }
            State.Clear();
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
            Top.Draw(State, Mathf.Min(Time.unscaledDeltaTime, 0.1f));
        }
        void OnDestroy() => Top?.Remove();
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
            if (s.Face) s.Face.color = c;
            if (!s.Words) return;
            s.Words.text = "+";
            s.Words.color = c;
        }
        // a part that fills from its left
        void Fill(string name, float share, bool warn = false)
        {
            var s = Show(name);
            if (s == null) return;
            s.Now.width = s.P.at.width * Mathf.Clamp01(share);
            if (s.Face) s.Face.color = warn ? s.P.warn : s.P.color;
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
