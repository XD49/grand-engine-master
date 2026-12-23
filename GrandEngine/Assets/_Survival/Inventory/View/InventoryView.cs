using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Inv = GE.Survival.Inventory.Inventory;

namespace GE.Survival.Inventory
{
    // PLAY-INV-1 (Lead 12-23): the one picture of an inventory: the bar, the pack's grid, the clicks that move a stack. It knows an
    // Inventory and nothing of the world, so the playground and the game can use the same. The game's rules stay in Loop/LoopInventory, the playground's in PlaygroundPack.
    // Sizes are px at 1920 x 1080 (UI-STATE-1's picture) and go with the screen's height; the places are ten to a row.
    // Left click a stack, then a place: it moves there, tops up its own kind, or the two change places. Right click takes half.
    // A click outside with a stack picked drops it (Dropped). Nothing leaves its place before the second click: closing loses nothing.
    public sealed class InventoryView : MonoBehaviour
    {
        public const float Cell = 60f, Pitch = 66f, PlateTop = 381f, Pad = 16f, Head = 50f, WearPx = 4f;
        const int Cols = 10;
        /// <summary>What a point of the screen is, when it is no place</summary>
        public const int OnPlate = -1, Outside = -2;

        public Inv Inv { get; private set; }
        public Func<string, string> NameOf = id => id;
        /// <summary>A white picture of a kind; none: its name is written</summary>
        public Func<string, Texture> IconOf = _ => null;
        public bool Open { get; private set; }
        /// <summary>The bar stands this much higher, screen px (something else is at the bottom of the screen)</summary>
        public float LiftPx;
        /// <summary>One place of the bar, from one to the next, and the bar's top, px at 1080; set before Begin (the one HUD has its own)</summary>
        public float BarCell = Cell, BarPitch = Pitch, BarTop = 953f;
        /// <summary>The pack's place, from one to the next, the top of its plate, from there to its first row, and the plate's rim at the sides and below; set before Begin</summary>
        public float PackCell = Cell, PackPitch = Pitch, PackTop = PlateTop, PackHead = Head, PackPad = Pad, PackFoot = Pad;
        /// <summary>The "made by hand" row over the pack: its title and one row of two, px at 1080</summary>
        public float HandHead = 42f, HandHigh = 75f;

        /// <summary>One thing he can make with his bare hands</summary>
        public sealed class Handmade
        {
            public string Name = "", Needs = "";
            public Texture Icon;
            /// <summary>He has what it takes: bright; else dim</summary>
            public bool Can;
        }
        /// <summary>What stands over the pack to be made by hand; none: no such row</summary>
        public readonly List<Handmade> Hands = new List<Handmade>();
        /// <summary>A handmade thing was clicked, bright or dim</summary>
        public event Action<int> Made;
        /// <summary>A list of words over the middle of the screen (the bench's), pack open or not; empty: not there</summary>
        public string List = "";
        public event Action ListClicked;
        /// <summary>A stack is about to leave a place for another (or Outside): the hand can give back what it took from there</summary>
        public Action<int, int> Moving;
        /// <summary>Written at the right of the pack's title (the weight), and whether it stands out</summary>
        public string Aside = "";
        public bool AsideLoud;
        /// <summary>How tall the panel on the left is now, px at 1080; its clicks drop nothing</summary>
        public float LeftHigh;
        /// <summary>The place picked by the first click (-1: none) and how many of it move</summary>
        public int Picked { get; private set; } = -1;
        public int PickedN { get; private set; }
        /// <summary>A stack was thrown out of the pack: its place, how many</summary>
        public event Action<int, int> Dropped;
        /// <summary>Why a click did nothing</summary>
        public event Action<string> Refused;

        sealed class Place
        {
            public RectTransform Rt;
            public Image Edge, Back;
            public Text Name, Count;
            public RawImage Icon;
            public RectTransform Wear, Left;
        }
        readonly List<Place> places = new List<Place>();
        Canvas hud;
        // the canvas' own, or a part of the one HUD's canvas
        RectTransform root;
        RectTransform barRoot, packRoot, dim, handRoot, listRoot, edgeRt, plateRt;
        Text title, aside, handTitle, listText;
        sealed class HandCell
        {
            public RectTransform Rt;
            public Image Edge;
            public RawImage Icon;
            public Text Name, Needs;
        }
        readonly List<HandCell> handCells = new List<HandCell>();
        Font font;
        int shownVersion = -1, shownSelected = -2, shownPicked = -2, shownN = -1;

        static readonly Color plate = C(14, 16, 19, 0.9f), edge = C(96, 104, 114, 0.8f), pale = C(190, 208, 224), ink = C(228, 234, 240), chosen = C(228, 234, 240), moving = C(232, 138, 40);
        static Color C(int r, int g, int b, float a = 1f) => new Color(r / 255f, g / 255f, b / 255f, a);

        /// <summary>into: the one HUD's canvas (1080 px high); none: a canvas of its own</summary>
        public void Begin(Inv inv, Font type, RectTransform into = null)
        {
            Inv = inv;
            font = type ? type : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Make(into);
            Show(false);
        }
        public void Show(bool open)
        {
            Open = open;
            Unpick();
            packRoot.gameObject.SetActive(open);
            dim.gameObject.SetActive(open);
        }
        /// <summary>The whole view, bar and all</summary>
        public void Visible(bool on)
        {
            if (hud) hud.enabled = on;
            else root.gameObject.SetActive(on);
        }
        public bool IsVisible => hud ? hud.enabled : root && root.gameObject.activeSelf;
        /// <summary>Over everything drawn in the same canvas</summary>
        public void ToFront() => root.SetAsLastSibling();
        void Unpick()
        {
            Picked = -1;
            PickedN = 0;
        }

        // ---- where things are: the drawing and the clicks read the same numbers ----
        static float U => Screen.height / 1080f;
        int Rows => Mathf.CeilToInt(Inv.PackSlots / (float)Cols);
        float Wide => Cols * PackPitch - (PackPitch - PackCell);
        const int HandCols = 2;
        float HandsHigh => Hands.Count == 0 ? 0f : HandHead + Mathf.CeilToInt(Hands.Count / (float)HandCols) * HandHigh;
        float BarWide => Inv.BarSlots * BarPitch - (BarPitch - BarCell);
        // from the middle of the screen, from its top, px at 1080
        Rect PlateAt => new Rect(-Wide * 0.5f - PackPad, PackTop - HandsHigh, Wide + 2f * PackPad, HandsHigh + PackHead + Rows * PackPitch - (PackPitch - PackCell) + PackFoot);
        /// <summary>The top of the pack's plate, px at 1080 from the top of the screen</summary>
        public float PlateHighAt => PackTop - HandsHigh;
        Rect HandAt(int i)
        {
            float wide = (Wide + 6f) / HandCols;
            return new Rect(-Wide * 0.5f - 3f + i % HandCols * wide, PackTop - HandsHigh + HandHead + 3f + i / HandCols * HandHigh, wide, HandHigh);
        }
        static readonly Rect listAt = new Rect(-315f, 190f, 630f, 330f);
        Rect CellAt(int i)
        {
            if (i < Inv.BarSlots) return new Rect(-BarWide * 0.5f + i * BarPitch, BarTop - LiftPx / U, BarCell, BarCell);
            int k = i - Inv.BarSlots;
            return new Rect(-Wide * 0.5f + k % Cols * PackPitch, PackTop + PackHead + k / Cols * PackPitch, PackCell, PackCell);
        }
        static Rect OnScreen(Rect r) => new Rect(Screen.width * 0.5f + r.x * U, r.y * U, r.width * U, r.height * U);
        /// <summary>A place on the screen, px, from the top left</summary>
        public Rect PlaceRect(int i) => OnScreen(CellAt(i));
        public Rect PlateRect => OnScreen(PlateAt);
        /// <summary>The room left of the pack for a list (UI-STATE-1), px at 1080 from the top left; the pack never moves for it</summary>
        public Rect LeftRoom
        {
            get
            {
                float to = Screen.width / U * 0.5f + PlateAt.x - 12f;
                return new Rect(40f, PackTop, Mathf.Clamp(to - 40f, 0f, 565f), LeftHigh);
            }
        }
        /// <summary>The place under a point (px from the top left), or OnPlate, or Outside</summary>
        public int At(Vector2 p)
        {
            for (int i = 0; i < Inv.Size; i++)
                if ((Open || i < Inv.BarSlots) && PlaceRect(i).Contains(p)) return i;
            if (Open && PlateRect.Contains(p)) return OnPlate;
            var bar = OnScreen(new Rect(-BarWide * 0.5f, BarTop - LiftPx / U, BarWide, BarCell));
            if (bar.Contains(p)) return OnPlate;
            var l = LeftRoom;
            return new Rect(l.x * U, l.y * U, l.width * U, l.height * U).Contains(p) ? OnPlate : Outside;
        }

        // ---- the clicks ----
        /// <summary>A mouse button went down at a point, px from the bottom left as the mouse has it</summary>
        public void Press(Vector2 mouse, bool right)
        {
            if (Inv == null) return;
            var p = new Vector2(mouse.x, Screen.height - mouse.y);
            if (List != "" && OnScreen(listAt).Contains(p))
            {
                if (!right) ListClicked?.Invoke();
                return;
            }
            if (!Open) return;
            int i = At(p);
            for (int h = 0; h < Hands.Count; h++)
            {
                if (right || !OnScreen(HandAt(h)).Contains(p)) continue;
                Unpick();
                Made?.Invoke(h);
                return;
            }
            if (Picked >= 0 && Inv.Slots[Picked].Count < PickedN) Unpick();
            if (right)
            {
                if (Picked >= 0) Unpick();
                else if (i >= 0 && !Inv.Slots[i].Empty) Pick(i, (Inv.Slots[i].Count + 1) / 2);
                return;
            }
            if (Picked < 0)
            {
                if (i >= 0 && !Inv.Slots[i].Empty) Pick(i, Inv.Slots[i].Count);
                return;
            }
            int from = Picked, n = PickedN;
            if (i == OnPlate) return;
            Unpick();
            if (from == i) return;
            // the hand gives back what it took from there: all of a place stays all of it
            bool all = n >= Inv.Slots[from].Count;
            Moving?.Invoke(from, i);
            if (all) n = Inv.Slots[from].Count;
            if (n == 0) return;
            if (i == Outside)
            {
                Dropped?.Invoke(from, n);
                return;
            }
            if (!Move(Inv, from, i, n)) Refused?.Invoke($"half a stack does not change places: there is {NameOf(Inv.Slots[i].Id)} there");
        }
        void Pick(int i, int n)
        {
            Picked = i;
            PickedN = n;
        }
        /// <summary>n of a place to another: a whole stack changes places or tops up, a part goes to an empty place or its own kind; false: it cannot</summary>
        public static bool Move(Inv inv, int a, int b, int n)
        {
            if (a == b || inv.Slots[a].Empty) return true;
            if (n >= inv.Slots[a].Count)
            {
                inv.Swap(a, b);
                return true;
            }
            var to = inv.Slots[b];
            string id = inv.Slots[a].Id;
            if (!to.Empty && to.Id != id) return false;
            int most = inv.StackOf(id);
            for (int k = 0; k < n && to.Count < most; k++)
            {
                var t = inv.TakeFrom(a);
                to.Id = id;
                to.Things.Add(t);
            }
            return true;
        }

        // ---- the drawing ----
        void Make(RectTransform into)
        {
            if (into)
            {
                root = new GameObject("bar and pack").AddComponent<RectTransform>();
                root.SetParent(into, false);
                root.anchorMin = Vector2.zero;
                root.anchorMax = Vector2.one;
                root.sizeDelta = Vector2.zero;
            }
            else OwnCanvas();
            Fill();
        }
        void OwnCanvas()
        {
            hud = new GameObject("Inventory (PLAY-INV-1)").AddComponent<Canvas>();
            hud.transform.SetParent(transform, false);
            hud.renderMode = RenderMode.ScreenSpaceOverlay;
            hud.sortingOrder = 40;
            var cs = hud.gameObject.AddComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1920f, 1080f);
            cs.matchWidthOrHeight = 1f;
            root = (RectTransform)hud.transform;
        }
        void Fill()
        {
            dim = Box(root, "darker world", C(0, 0, 0, 0.55f)).rectTransform;
            dim.anchorMin = Vector2.zero;
            dim.anchorMax = Vector2.one;
            dim.sizeDelta = Vector2.zero;
            packRoot = Group("pack");
            barRoot = Group("bar");
            edgeRt = Box(packRoot, "edge", edge).rectTransform;
            plateRt = Box(packRoot, "plate", plate).rectTransform;
            LayPlate();
            title = Write(packRoot, 24, TextAnchor.MiddleLeft, ink);
            Put(title.rectTransform, new Rect(-Wide * 0.5f, PackTop + 8f, Wide, 34f));
            aside = Write(packRoot, 24, TextAnchor.MiddleRight, ink);
            Put(aside.rectTransform, new Rect(-Wide * 0.5f, PackTop + 8f, Wide, 34f));
            for (int i = 0; i < Inv.Size; i++) places.Add(MakePlace(i));
            handRoot = Group("made by hand");
            handRoot.SetParent(packRoot, false);
            handTitle = Write(handRoot, 24, TextAnchor.MiddleLeft, ink);
            handTitle.text = "Made by hand";
            listRoot = Group("list");
            Put(Box(listRoot, "edge", edge).rectTransform, listAt);
            Put(Box(listRoot, "plate", plate).rectTransform, new Rect(listAt.x + 1f, listAt.y + 1f, listAt.width - 2f, listAt.height - 2f));
            listText = Write(listRoot, 22, TextAnchor.UpperLeft, ink);
            listText.horizontalOverflow = HorizontalWrapMode.Wrap;
            Put(listText.rectTransform, new Rect(listAt.x + 24f, listAt.y + 20f, listAt.width - 48f, listAt.height - 40f));
            listRoot.gameObject.SetActive(false);
        }
        void LayPlate()
        {
            var p = PlateAt;
            Put(edgeRt, p);
            Put(plateRt, new Rect(p.x + 1f, p.y + 1f, p.width - 2f, p.height - 2f));
        }
        HandCell MakeHand(int i)
        {
            var o = new HandCell();
            o.Edge = Box(handRoot, "by hand " + (i + 1), edge);
            o.Rt = o.Edge.rectTransform;
            Stretch(Box(o.Rt, "back", plate).rectTransform, 1f);
            o.Icon = new GameObject("icon").AddComponent<RawImage>();
            o.Icon.transform.SetParent(o.Rt, false);
            o.Icon.raycastTarget = false;
            var ic = o.Icon.rectTransform;
            ic.anchorMin = ic.anchorMax = ic.pivot = new Vector2(0f, 0.5f);
            ic.anchoredPosition = new Vector2(8f, 0f);
            ic.sizeDelta = new Vector2(HandHigh - 12f, HandHigh - 12f);
            o.Name = Write(o.Rt, 20, TextAnchor.UpperLeft, ink);
            o.Needs = Write(o.Rt, 14, TextAnchor.UpperLeft, pale);
            o.Needs.horizontalOverflow = HorizontalWrapMode.Wrap;
            return o;
        }
        void DrawHands()
        {
            handRoot.gameObject.SetActive(Hands.Count > 0);
            if (Hands.Count != handCells.Count)
            {
                foreach (var c in handCells) Destroy(c.Rt.gameObject);
                handCells.Clear();
                for (int i = 0; i < Hands.Count; i++) handCells.Add(MakeHand(i));
                LayPlate();
                Put(handTitle.rectTransform, new Rect(-Wide * 0.5f, PlateHighAt + 6f, Wide, 34f));
            }
            for (int i = 0; i < Hands.Count; i++)
            {
                var h = Hands[i];
                var c = handCells[i];
                var at = HandAt(i);
                Put(c.Rt, new Rect(at.x + 3f, at.y + 3f, at.width - 6f, at.height - 6f));
                c.Icon.enabled = h.Icon;
                c.Icon.texture = h.Icon;
                float left = h.Icon ? HandHigh + 2f : 12f;
                Inside(c.Name.rectTransform, left, 7f);
                Inside(c.Needs.rectTransform, left, 32f);
                float a = h.Can ? 1f : 0.45f;
                c.Edge.color = h.Can ? chosen : edge;
                c.Icon.color = new Color(pale.r, pale.g, pale.b, a);
                c.Name.color = new Color(ink.r, ink.g, ink.b, a);
                c.Needs.color = new Color(pale.r, pale.g, pale.b, a);
                c.Name.text = h.Name;
                c.Needs.text = h.Needs;
            }
        }
        static void Inside(RectTransform r, float left, float top)
        {
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = new Vector2(left, 2f);
            r.offsetMax = new Vector2(-8f, -top);
        }
        RectTransform Group(string n)
        {
            var r = new GameObject(n).AddComponent<RectTransform>();
            r.SetParent(root, false);
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 1f);
            r.sizeDelta = Vector2.zero;
            return r;
        }
        Place MakePlace(int i)
        {
            bool bar = i < Inv.BarSlots;
            var o = new Place();
            o.Edge = Box(bar ? barRoot : packRoot, "place " + (i + 1), edge);
            o.Rt = o.Edge.rectTransform;
            var at = CellAt(i);
            if (bar) at.y = BarTop;
            Put(o.Rt, at);
            o.Back = Box(o.Rt, "back", plate);
            Stretch(o.Back.rectTransform, 1f);
            o.Icon = new GameObject("icon").AddComponent<RawImage>();
            o.Icon.transform.SetParent(o.Rt, false);
            o.Icon.color = pale;
            o.Icon.raycastTarget = false;
            Stretch(o.Icon.rectTransform, 4f);
            o.Name = Write(o.Rt, 14, TextAnchor.MiddleCenter, pale);
            Stretch(o.Name.rectTransform, 3f);
            o.Name.horizontalOverflow = HorizontalWrapMode.Wrap;
            o.Count = Write(o.Rt, 18, TextAnchor.LowerRight, ink);
            Stretch(o.Count.rectTransform, 4f);
            if (bar)
            {
                var key = Write(o.Rt, 12, TextAnchor.UpperLeft, C(140, 150, 160));
                Stretch(key.rectTransform, 4f);
                key.text = ((i + 1) % 10).ToString();
            }
            o.Wear = Box(o.Rt, "wear", C(20, 20, 20, 0.9f)).rectTransform;
            Low(o.Wear, at.width - 8f);
            o.Left = Box(o.Rt, "left", ink).rectTransform;
            Low(o.Left, at.width - 8f);
            return o;
        }
        static void Low(RectTransform r, float wide)
        {
            r.anchorMin = r.anchorMax = r.pivot = Vector2.zero;
            r.anchoredPosition = new Vector2(4f, 3f);
            r.sizeDelta = new Vector2(wide, WearPx);
        }
        static void Put(RectTransform r, Rect at)
        {
            r.anchorMin = r.anchorMax = new Vector2(0.5f, 1f);
            r.pivot = new Vector2(0f, 1f);
            r.anchoredPosition = new Vector2(at.x, -at.y);
            r.sizeDelta = at.size;
        }
        static void Stretch(RectTransform r, float inset)
        {
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = new Vector2(inset, inset);
            r.offsetMax = new Vector2(-inset, -inset);
        }
        static Image Box(Transform parent, string n, Color c)
        {
            var g = new GameObject(n).AddComponent<Image>();
            g.transform.SetParent(parent, false);
            g.color = c;
            g.raycastTarget = false;
            return g;
        }
        Text Write(Transform parent, int size, TextAnchor anchor, Color c)
        {
            var t = new GameObject("text").AddComponent<Text>();
            t.transform.SetParent(parent, false);
            t.font = font;
            t.fontSize = size;
            t.alignment = anchor;
            t.color = c;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            var sh = t.gameObject.AddComponent<Outline>();
            sh.effectColor = new Color(0.02f, 0.02f, 0.03f, 0.85f);
            return t;
        }

        /// <summary>What a place shows (the gate reads it): its name and count as written</summary>
        public string Written(int i) => places[i].Name.text + "|" + places[i].Count.text;
        /// <summary>For the gates of the game: a handmade thing's place, the list's, and a tool's wear as drawn (-1: none)</summary>
        public RectTransform HandRt(int i) => i >= 0 && i < handCells.Count ? handCells[i].Rt : null;
        public RectTransform ListRt => (RectTransform)listRoot.GetChild(0);
        public float WearShown(int i) => i >= 0 && i < places.Count && places[i].Wear.gameObject.activeSelf ? places[i].Left.sizeDelta.x / places[i].Wear.sizeDelta.x : -1f;
        public Rect HandRect(int i) => OnScreen(HandAt(i));
        public float BarWidePx => BarWide * U;
        /// <summary>The title line as written, and the px (at 1080) left between its two ends</summary>
        public string TitleWritten => title.text + "|" + aside.text;
        public float TitleGap => title.rectTransform.rect.width - title.preferredWidth - aside.preferredWidth;
        /// <summary>How far a place is drawn from where a click finds it, screen px</summary>
        public float DrawnOff(int i)
        {
            var c = new Vector3[4];
            places[i].Rt.GetWorldCorners(c);
            var r = PlaceRect(i);
            return Vector2.Distance(new Vector2(c[1].x, Screen.height - c[1].y), r.position) + Mathf.Abs(c[2].x - c[1].x - r.width);
        }

        void LateUpdate()
        {
            if (Inv == null || !root) return;
            aside.text = Aside;
            aside.color = AsideLoud ? moving : ink;
            barRoot.anchoredPosition = new Vector2(0f, LiftPx / U);
            DrawHands();
            if (listRoot.gameObject.activeSelf != (List != "")) listRoot.gameObject.SetActive(List != "");
            if (listText.text != List) listText.text = List;
            if (Picked >= 0 && Inv.Slots[Picked].Count < PickedN) Unpick();
            if (shownVersion == Inv.Version && shownSelected == Inv.Selected && shownPicked == Picked && shownN == PickedN) return;
            shownVersion = Inv.Version;
            shownSelected = Inv.Selected;
            shownPicked = Picked;
            shownN = PickedN;
            title.text = Picked < 0 ? "Pack" : $"{NameOf(Inv.Slots[Picked].Id)} x{PickedN}: a place, or outside = drop";
            for (int i = 0; i < places.Count; i++)
            {
                var s = Inv.Slots[i];
                var o = places[i];
                bool sel = i == Inv.Selected, pick = i == Picked;
                o.Edge.color = pick ? moving : sel ? chosen : edge;
                Stretch(o.Back.rectTransform, pick || sel ? 3f : 1f);
                var icon = s.Empty ? null : IconOf(s.Id);
                o.Icon.enabled = icon;
                o.Icon.texture = icon;
                o.Name.text = s.Empty || icon ? "" : NameOf(s.Id);
                o.Count.text = s.Count > 1 ? s.Count.ToString() : "";
                var w = Inv.WornAt(i);
                bool worn = w != null && !w.Full;
                o.Wear.gameObject.SetActive(worn);
                o.Left.gameObject.SetActive(worn);
                if (worn) Low(o.Left, (CellAt(i).width - 8f) * w.Share);
            }
        }
    }
}
