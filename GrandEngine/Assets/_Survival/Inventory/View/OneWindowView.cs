using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using GE.Survival.Inventory.Make;
using Inv = GE.Survival.Inventory.Inventory;

namespace GE.Survival.Inventory
{
    // PACK-WINDOW-1 step 4: the one window (play.one_window). Equipment on the left, the pack 6 x 5 in the middle with a weight line, a box
    // for what he points at and one line of key help; the make side on the right (step 5). The bar of 10 stays at the bottom of the screen,
    // drawn by InventoryView as before; this window only asks it where its places are, so a drag can end there.
    // Every move goes through Moves (Inventory/Moves.cs): drag moves, right click splits (or wears gear, the old piece back to the pack),
    // shift click goes to the bar and back, ctrl click drops the stack, a drag out of the window drops at his feet. A grab takes nothing
    // until it lands; closing the window or a hit in between loses nothing. The game's own rules (the hand, laying at his feet) stay with
    // the caller, through Moving and DropOut, as for the old view. The input is given by the caller each frame (the same for a bot).
    public sealed partial class OneWindowView : MonoBehaviour
    {
        public struct Pointer { public Vector2 At; public bool LeftDown, LeftUp, RightDown, Shift, Ctrl; }

        public Inv Inv { get; private set; }
        public MakeBook Book { get; private set; }
        public OneWindowLook Look { get; private set; }
        public bool Open { get; private set; }
        public Func<string, string> NameOf = id => id;
        public Func<string, Texture> IconOf = _ => null;
        /// <summary>What a kind is and does, one or two short lines (the caller knows the tables)</summary>
        public Func<string, string> AboutOf = _ => "";
        /// <summary>A gear slot worn by the game's own flag today (warm clothes, the head light, the rifle), not a thing in a place: its id, or null</summary>
        public Func<int, string> WornByFlag = _ => null;
        /// <summary>WORN-BY-HAND-1: this place holds a thing he wears by his own click: a shift click does what its right click does. Null: a shift click moves every thing, as before</summary>
        public Func<int, bool> WearClick;
        /// <summary>A gear slot's charge, 0 to 1, or below 0: none drawn</summary>
        public Func<int, float> ChargeOf = _ => -1f;
        /// <summary>A thing's size in squares; 1 x 1 for every thing today (shaped gear: its own step)</summary>
        public Func<string, Vector2Int> SizeOf = _ => Vector2Int.one;
        /// <summary>Lines written by the caller: the weight under the pack (and whether it stands out), feels like, the gear line</summary>
        public string Weight = "", FeelsLike = "", GearLine = "";
        public bool WeightLoud;
        /// <summary>A stack is about to leave a place for another: the hand gives back what it took (as InventoryView.Moving)</summary>
        public Action<int, int> Moving;
        /// <summary>Lay n of a place at his feet (the game's DropOut); the window has checked the place still holds them</summary>
        public Action<int, int> DropOut;
        public event Action<string> Refused;
        // a no is said in the help line for a few seconds, and told to the caller
        string said = ""; float saidUntil; const string HelpLine = "click: pick up, click a place: put down (or drag)    right click: split / wear    shift click: to the bar and back\nctrl click, or click or drag out of the window: drop    click a recipe: make    I or Esc: close";
        const string WearHelp = "click: pick up, click a place: put down (or drag)    right click: split / wear    shift click: wear / bar\nctrl click, or click or drag out of the window: drop    click a recipe: make    I or Esc: close"; // WORN-BY-HAND-1
        void No(string why) { said = why; saidUntil = Time.unscaledTime + 3f; Refused?.Invoke(why); }
        public string Said => Time.unscaledTime < saidUntil ? said : "";
        /// <summary>The bar's places on the screen (InventoryView.PlaceRect), so a drag can end on the bar</summary>
        public InventoryView Bar;

        // the grab (first half of a drag) and what is pointed at
        Moves.Grab grab; Vector2 downAt; int pointed = -1;
        // PLAY-FIX-5 (the director: "click to pickup and click again to drop on the cell"): a press let go within DragPx of where it began, on
        // its own place, keeps the grab on the cursor (onCursor); the next left click puts it down: on a place = as a drag's end (swap, join or
        // a no), outside the window = dropped at his feet (the director: "Clicking out side the window drops it"), on the window between places
        // = it stays on the cursor, on its own place = back. Esc, a right click or the window shutting put it back. As with a drag, nothing
        // moves until it is put down, so a thing on the cursor is never lost or doubled; a press that travels more than DragPx is still a drag.
        bool onCursor; public const float DragPx = 6f;
        public bool Holding => grab.Held;
        public bool OnCursor => grab.Held && onCursor;
        public int Pointed => pointed;

        RectTransform root, dim, win, ghost; Text ghostText; RawImage ghostIcon;
        Font font; Text leftTitle, midTitle, count, rightTitle, weight, feels, gearLine, info, help;
        sealed class Place { public RectTransform Thing; public RectTransform Rt; public Image Back; public Image[] Edge; public RawImage Icon; public Text Name, Count, Label; public RectTransform Charge, ChargeFill; }
        readonly List<Place> pack = new List<Place>(), gear = new List<Place>();
        int shownVersion = -1, shownPointed = -2; bool shownHolding;

        static readonly Color plate = C(14, 16, 19, 0.92f), edge = C(96, 104, 114, 0.8f), pale = C(190, 208, 224), ink = C(228, 234, 240), dimInk = C(140, 150, 160), moving = C(232, 138, 40), red = C(224, 92, 80);
        static Color C(int r, int g, int b, float a = 1f) => new Color(r / 255f, g / 255f, b / 255f, a);
        /// <summary>The screen, px (the tests give one; the game: the real screen)</summary>
        public Func<Vector2> ScreenPx = () => new Vector2(Screen.width, Screen.height);
        float SW => ScreenPx().x; float SH => ScreenPx().y; float U => SH / 1080f;

        /// <summary>into: the one HUD's canvas (1080 px high). The inventory gets its gear places from the slot rows here</summary>
        /// <summary>The game's window: the live rows (a caller outside the make assembly never names a MakeBook)</summary>
        public void Begin(Inv inv, Font type, RectTransform into, float barTop) => BeginWith(inv, type, into, barTop, null);
        /// <summary>With rows of the caller's own (the tests)</summary>
        public void BeginWith(Inv inv, Font type, RectTransform into, float barTop, MakeBook book)
        {
            Inv = inv; Book = book ?? MakeBook.Live; font = type ? type : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Gear(inv, Book);
            Look = new OneWindowLook(Book.Slots, inv.BarSlots, inv.PackSlots, barTop);
            Make(into);
            Show(false);
        }

        /// <summary>The gear places of the slot rows, and what each takes: the kinds in its holds_today (a changed list is a changed table)</summary>
        public static void Gear(Inv inv, MakeBook book)
        {
            if (inv.Gear.Length != book.Slots.Count) inv.SetGear(book.Slots.Count);
            var before = inv.Takes;
            if (before != null && before.Target is GearRule) return;
            inv.Takes = new GearRule { Inv = inv, Book = book, Before = before }.Takes;
        }
        sealed class GearRule
        {
            public Inv Inv; public MakeBook Book; public Func<int, string, bool> Before;
            public bool Takes(int place, string id)
            {
                if (place < Inv.Size) return Before == null || Before(place, id);
                int g = place - Inv.Size; if (g >= Book.Slots.Count) return false;
                var h = Book.Slots[g].HoldsToday; if (string.IsNullOrEmpty(h)) return false;
                foreach (var k in h.Split(';')) if (k.Trim() == id) return true; return false;
            }
        }

        public void Show(bool open)
        {
            if (Open && !open) { grab = default; onCursor = false; if (Inv != null) Inv.Dragging = false; } // closing forgets the grab: nothing has moved
            Open = open; if (!root) return;
            win.gameObject.SetActive(open); dim.gameObject.SetActive(open); if (!open) ghost.gameObject.SetActive(false);
        }

        // ---- where things are ----
        Rect OnScreen(Rect r) => new Rect(SW * 0.5f + r.x * U, r.y * U, r.width * U, r.height * U);
        public const int OnWindow = -1, Outside = -2;
        /// <summary>The place under a point (px from the top left): a bar, pack or gear place (Moves' numbering), OnWindow or Outside</summary>
        public int At(Vector2 p)
        {
            for (int k = 0; k < Inv.PackSlots; k++) if (OnScreen(Look.Pack(k)).Contains(p)) return Inv.BarSlots + k;
            for (int g = 0; g < Inv.Gear.Length && g < Book.Slots.Count; g++) if (OnScreen(Look.Gear(g)).Contains(p)) return Inv.Size + g;
            if (Bar) for (int i = 0; i < Inv.BarSlots; i++) if (Bar.PlaceRect(i).Contains(p)) return i;
            if (OnScreen(Look.Window).Contains(p)) return OnWindow;
            if (Bar && Bar.At(p) == InventoryView.OnPlate) return OnWindow; // the bar's plate between its places
            return Outside;
        }
        public Rect PlaceRect(int place) => place < Inv.BarSlots ? (Bar ? Bar.PlaceRect(place) : default) : place < Inv.Size ? OnScreen(Look.Pack(place - Inv.BarSlots)) : OnScreen(Look.Gear(place - Inv.Size));

        // ---- the input, once a frame (mouse px from the bottom left, as the mouse has it) ----
        public void Tick(Pointer m) { if (Inv == null || !Open) return; Mouse(m); Inv.Dragging = grab.Held; }
        void Mouse(Pointer m)
        {
            var p = new Vector2(m.At.x, SH - m.At.y); Input2D = p;
            int at = At(p); pointed = at >= 0 ? at : -1;
            if (!grab.Held && MakeClick(p, m)) return; // the make side: tabs, tiles, cancel
            if (grab.Held && !Moves.Still(Inv, grab)) grab = default; // a hit or a make took the whole stack: the grab is forgotten
            if (!grab.Held) onCursor = false;
            if (onCursor)
            {   // PLAY-FIX-5: the second click
                if (m.RightDown) { grab = default; onCursor = false; return; } // back where it came from
                if (!m.LeftDown || at == OnWindow) return; // between places in the window: it stays on the cursor
                onCursor = false; Put(at); return;
            }
            // PLAY-FIX-3: a piece of this bar place that is in his hand goes back first, so the whole stack is there to take
            if ((m.LeftDown || m.RightDown) && !grab.Held && at >= 0 && at == Inv.Selected) Moving?.Invoke(at, at);
            if (m.LeftDown && at >= 0 && !Moves.At(Inv, at).Empty)
            {
                if (m.Ctrl) { Drop(at, Moves.At(Inv, at).Count); return; }
                if (m.Shift && WearClick != null && WearClick(at)) { Right(at); return; } // WORN-BY-HAND-1
                if (m.Shift) { Quick(at); return; }
                grab = Moves.Hold(Inv, at, Moves.At(Inv, at).Count); downAt = p; return;
            }
            if (m.LeftUp && grab.Held)
            {
                if (at == grab.From && (p - downAt).magnitude <= DragPx * Mathf.Max(1f, U)) { onCursor = true; return; } // a click: it rides the cursor
                Put(at); return;
            }
            if (m.RightDown && at >= 0 && !Moves.At(Inv, at).Empty && !grab.Held) Right(at);
        }
        // the grab is put down at a place, outside (dropped at his feet) or on the window (back)
        void Put(int at)
        {
            {
                var g = grab; grab = default;
                if (at == g.From || at == OnWindow) return;
                int n = Mathf.Min(g.N, Moves.At(Inv, g.From).Count);
                if (at == Outside) { Drop(g.From, n); return; }
                Moving?.Invoke(g.From, at);
                if (!Moves.Still(Inv, g)) return; // the hand took it back meanwhile
                if (Moves.Drop(Inv, g, at) == Moves.Result.Refused) No(Why(g.From, at));
            }
        }
        string Why(int from, int to)
        {
            var a = Moves.At(Inv, from); var b = Moves.At(Inv, to); string what = NameOf(a.Id);
            if (to < Inv.BarSlots && GE.Survival.Core.WearRule.OffBar(a.Id) || from < Inv.BarSlots && !b.Empty && GE.Survival.Core.WearRule.OffBar(b.Id)) return "weapons and magazines stay in the pack"; // WEAPONS-OFF-BAR
            if (!Inv.Takes(to, a.Id)) return Moves.IsGear(Inv, to) ? $"{what} is not worn there" : $"{what} does not go there";
            if (!b.Empty && b.Id == a.Id) return $"that stack of {NameOf(b.Id)} is full";
            return $"{what} and {NameOf(b.Id)} do not change places";
        }
        void Drop(int place, int n)
        {
            if (n <= 0 || Moves.At(Inv, place).Empty) return;
            Moving?.Invoke(place, OnWindow); DropOut?.Invoke(place, n);
        }
        void Quick(int place)
        {
            Moving?.Invoke(place, place < Inv.BarSlots ? Inv.BarSlots : 0);
            if (Moves.Quick(Inv, place) == 0) No(place < Inv.BarSlots ? "the pack is full" : "the bar is full");
        }
        // right click: gear is worn (the old piece back to the pack) or taken off; any other stack splits, half to an empty place beside it
        void Right(int place)
        {
            var a = Moves.At(Inv, place); string id = a.Id;
            if (Moves.IsGear(Inv, place)) { int e = EmptyPack(); if (e < 0) { No("the pack is full"); return; } Moving?.Invoke(place, e); Moves.Move(Inv, place, e, 1); return; }
            int slot = SlotFor(id);
            if (slot >= 0)
            {
                var s = Moves.At(Inv, slot);
                if (!s.Empty) { int e = EmptyPack(); if (e < 0 && a.Count > 1) { No("the pack is full"); return; } if (e >= 0) Moves.Move(Inv, slot, e, 1); }
                Moving?.Invoke(place, slot);
                if (Moves.At(Inv, slot).Empty) Moves.Move(Inv, place, slot, 1); else Moves.Move(Inv, place, slot, a.Count); // a full pack: the two change places
                return;
            }
            if (a.Count < 2) return;
            int to = place < Inv.BarSlots ? EmptyIn(0, Inv.BarSlots) : -1; if (to < 0) to = EmptyPack();
            if (to < 0) { No("no empty place to split into"); return; }
            Moving?.Invoke(place, to); Moves.Move(Inv, place, to, a.Count / 2);
        }
        int EmptyIn(int lo, int hi) { for (int i = lo; i < hi; i++) if (Inv.Slots[i].Empty) return i; return -1; }
        int EmptyPack() => EmptyIn(Inv.BarSlots, Inv.Size);
        /// <summary>The gear place a kind is worn in: an empty one that takes it first, else the first that takes it; -1: not gear</summary>
        public int SlotFor(string id)
        {
            int first = -1;
            for (int g = 0; g < Inv.Gear.Length; g++) { int pl = Inv.Size + g; if (!Inv.Takes(pl, id)) continue; if (Inv.Gear[g].Empty) return pl; if (first < 0) first = pl; }
            return first;
        }

        // ---- the drawing ----
        void Make(RectTransform into)
        {
            root = new GameObject("one window (PACK-WINDOW-1)").AddComponent<RectTransform>();
            root.SetParent(into, false); root.anchorMin = Vector2.zero; root.anchorMax = Vector2.one; root.sizeDelta = Vector2.zero;
            dim = Box(root, "darker world", C(0, 0, 0, 0.45f)).rectTransform; dim.anchorMin = Vector2.zero; dim.anchorMax = Vector2.one; dim.sizeDelta = Vector2.zero;
            win = Group(root, "window");
            MakeFlash(); // PACK-FLASH-1: the red band, behind every panel
            Panel(Look.Left, "equipment"); Panel(Look.Middle, "pack"); Panel(Look.Right, "make");
            leftTitle = Write(win, 24, TextAnchor.MiddleLeft, ink, Look.LeftTitle); leftTitle.text = "EQUIPMENT";
            feels = Write(win, 18, TextAnchor.MiddleRight, pale, Look.FeelsLike);
            midTitle = Write(win, 24, TextAnchor.MiddleLeft, ink, Look.MiddleTitle); midTitle.text = "PACK";
            count = Write(win, 22, TextAnchor.MiddleRight, ink, Look.MiddleTitle);
            rightTitle = Write(win, 24, TextAnchor.MiddleLeft, ink, Look.RightTitle); rightTitle.text = "MAKE";
            MakeSide();
            var av = Box(win, "avatar", C(40, 44, 50, 0.6f)); Put(av.rectTransform, Look.Avatar); Dashes(av.rectTransform, edge, true);
            var avName = Write(av.rectTransform, 16, TextAnchor.MiddleCenter, dimInk, default); Stretch(avName.rectTransform, 4f); avName.text = "him";
            for (int g = 0; g < Book.Slots.Count; g++) { var o = MakePlace(Look.Gear(g), true); o.Label = Write(win, 14, TextAnchor.UpperCenter, pale, Look.GearName(g)); o.Label.text = Book.Slots[g].Name; gear.Add(o); }
            for (int k = 0; k < Inv.PackSlots; k++) pack.Add(MakePlace(Look.Pack(k), false));
            foreach (var o in pack) o.Thing.SetAsLastSibling(); // things over every square, so a bigger one is not hidden by the next square
            weight = Write(win, 20, TextAnchor.MiddleLeft, ink, Look.Weight);
            gearLine = Write(win, 18, TextAnchor.MiddleLeft, pale, Look.GearLine);
            var ib = Box(win, "pointed at", C(24, 27, 31, 0.9f)); Put(ib.rectTransform, Look.Info);
            info = Write(win, 18, TextAnchor.UpperLeft, ink, new Rect(Look.Info.x + 14f, Look.Info.y + 10f, Look.Info.width - 28f, Look.Info.height - 20f)); info.horizontalOverflow = HorizontalWrapMode.Wrap;
            help = Write(win, 14, TextAnchor.MiddleLeft, dimInk, Look.Help);
            help.text = HelpLine;
            ghost = Group(root, "held"); ghost.sizeDelta = new Vector2(OneWindowLook.Cell, OneWindowLook.Cell); ghost.pivot = new Vector2(0.5f, 0.5f);
            var gb = Box(ghost, "edge", moving); Stretch(gb.rectTransform, 0f); var gi = Box(ghost, "back", plate); Stretch(gi.rectTransform, 2f);
            ghostIcon = Picture(ghost, "icon"); Stretch(ghostIcon.rectTransform, 4f); ghostText = Write(ghost, 14, TextAnchor.MiddleCenter, ink, default); Stretch(ghostText.rectTransform, 3f); ghostText.horizontalOverflow = HorizontalWrapMode.Wrap;
            ghost.gameObject.SetActive(false);
        }
        void Panel(Rect r, string n) { var e = Box(win, n + " edge", edge); Put(e.rectTransform, r); var b = Box(win, n, plate); Put(b.rectTransform, new Rect(r.x + 1f, r.y + 1f, r.width - 2f, r.height - 2f)); }
        Place MakePlace(Rect at, bool isGear)
        {
            var o = new Place();
            o.Back = Box(win, "place", C(0, 0, 0, 0.3f)); o.Rt = o.Back.rectTransform; Put(o.Rt, at);
            o.Edge = Dashes(o.Rt, edge, isGear);
            o.Thing = Box(win, "thing", C(0, 0, 0, 0)).rectTransform; Put(o.Thing, at); // the thing is drawn at its own rect (place and size), over the squares
            o.Icon = Picture(o.Thing, "icon"); o.Icon.color = pale; Stretch(o.Icon.rectTransform, 4f);
            o.Name = Write(o.Thing, 13, TextAnchor.MiddleCenter, pale, default); Stretch(o.Name.rectTransform, 3f); o.Name.horizontalOverflow = HorizontalWrapMode.Wrap;
            o.Count = Write(o.Thing, 18, TextAnchor.LowerRight, ink, default); Stretch(o.Count.rectTransform, 4f);
            if (isGear)
            {
                o.Charge = Box(o.Rt, "charge", C(20, 20, 20, 0.9f)).rectTransform; Low(o.Charge, at.width - 8f);
                o.ChargeFill = Box(o.Rt, "charge left", ink).rectTransform; Low(o.ChargeFill, at.width - 8f);
            }
            return o;
        }
        // a dashed rim (empty slot) or a plain one: 4 sides, each of short pieces when dashed
        Image[] Dashes(RectTransform r, Color c, bool dashed)
        {
            var l = new List<Image>(); float w = r.sizeDelta.x, h = r.sizeDelta.y, dash = dashed ? 7f : Mathf.Max(w, h), gap = dashed ? 5f : 0f;
            for (int side = 0; side < 4; side++)
            {
                float len = side < 2 ? w : h;
                for (float s = 0f; s < len - 0.5f; s += dash + gap)
                {
                    float d = Mathf.Min(dash, len - s); var im = Box(r, "rim", c); var t = im.rectTransform;
                    t.anchorMin = t.anchorMax = t.pivot = new Vector2(0f, 1f);
                    if (side == 0) { t.anchoredPosition = new Vector2(s, 0f); t.sizeDelta = new Vector2(d, 2f); }
                    else if (side == 1) { t.anchoredPosition = new Vector2(s, -h + 2f); t.sizeDelta = new Vector2(d, 2f); }
                    else if (side == 2) { t.anchoredPosition = new Vector2(0f, -s); t.sizeDelta = new Vector2(2f, d); }
                    else { t.anchoredPosition = new Vector2(w - 2f, -s); t.sizeDelta = new Vector2(2f, d); }
                    l.Add(im);
                }
            }
            return l.ToArray();
        }

        void LateUpdate() => Draw();
        /// <summary>Writes what the window shows now (each frame; tests call it, edit mode has no frames)</summary>
        public void Draw()
        {
            if (Inv == null || !root || !Open) return;
            Flashing();
            string no = Said; help.text = no.Length > 0 ? no : WearClick != null ? WearHelp : HelpLine; help.color = no.Length > 0 ? moving : dimInk;
            weight.text = Weight; weight.color = WeightLoud ? moving : ink; feels.text = FeelsLike; gearLine.text = GearLine;
            if (grab.Held)
            {
                var mp = Input2D; ghost.gameObject.SetActive(onCursor || (mp - downAt).sqrMagnitude > 16f);
                ghost.anchoredPosition = new Vector2(mp.x / U - SW * 0.5f / U, -mp.y / U);
                var ic = IconOf(grab.Id); ghostIcon.enabled = ic; ghostIcon.texture = ic; ghostText.text = (ic ? "" : NameOf(grab.Id)) + (grab.N > 1 ? $"\n{grab.N}" : "");
            }
            else ghost.gameObject.SetActive(false);
            // the charge bars, the flag gear and the make side change without the inventory's version: drawn each frame
            DrawMake();
            for (int g = 0; g < gear.Count; g++) DrawGear(g);
            if (shownVersion == Inv.Version && shownPointed == pointed && shownHolding == grab.Held) return;
            shownVersion = Inv.Version; shownPointed = pointed; shownHolding = grab.Held;
            int used = 0; for (int k = 0; k < Inv.PackSlots; k++) { var s = Inv.Slots[Inv.BarSlots + k]; if (!s.Empty) used++; var z = s.Empty ? Vector2Int.one : SizeOf(s.Id); Put(pack[k].Thing, Look.PackThing(k, z.x, z.y)); DrawPlace(pack[k], s, Inv.BarSlots + k, false); }
            count.text = $"{used} / {Inv.PackSlots}";
            info.text = About(pointed);
        }
        /// <summary>The mouse px from the top left, as the last Tick had it</summary>
        public Vector2 Input2D { get; private set; }

        void DrawPlace(Place o, Slot s, int place, bool isGear)
        {
            bool held = grab.Held && grab.From == place, on = place == pointed;
            var icon = s.Empty ? null : IconOf(s.Id);
            o.Icon.enabled = icon; o.Icon.texture = icon; o.Icon.color = new Color(pale.r, pale.g, pale.b, held ? 0.35f : 1f);
            o.Name.text = s.Empty || icon ? "" : NameOf(s.Id); o.Count.text = s.Count > 1 ? s.Count.ToString() : "";
            var c = held ? moving : on ? ink : edge; foreach (var e in o.Edge) e.color = c;
        }
        void DrawGear(int g)
        {
            var o = gear[g]; int place = Inv.Size + g; var s = g < Inv.Gear.Length ? Inv.Gear[g] : null; if (s == null) return;
            string flag = s.Empty ? WornByFlag(g) : null; bool full = !s.Empty || flag != null;
            bool held = grab.Held && grab.From == place, on = place == pointed;
            var id = !s.Empty ? s.Id : flag; var icon = id == null ? null : IconOf(id);
            o.Icon.enabled = icon; o.Icon.texture = icon; o.Icon.color = new Color(pale.r, pale.g, pale.b, held ? 0.35f : 1f);
            o.Name.text = id == null ? "" : icon ? "" : NameOf(id); o.Count.text = "";
            // empty: dashed and dim; worn: the rim whole and lit
            var c = held ? moving : on ? ink : full ? pale : C(96, 104, 114, 0.55f);
            foreach (var e in o.Edge) e.color = c;
            o.Back.color = full ? C(30, 34, 39, 0.8f) : C(0, 0, 0, 0.2f);
            float ch = full ? ChargeOf(g) : -1f; bool show = ch >= 0f;
            o.Charge.gameObject.SetActive(show); o.ChargeFill.gameObject.SetActive(show);
            if (show) { Low(o.ChargeFill, (o.Rt.sizeDelta.x - 8f) * Mathf.Clamp01(ch)); o.ChargeFill.GetComponent<Image>().color = ch < 0.15f ? red : ink; }
        }
        // the box: what he points at (or holds): its name, what it is, and for gear a line against the piece worn now
        string About(int place)
        {
            if (grab.Held) place = grab.From;
            if (place < 0) return "Point at a thing to see what it is.";
            var s = Moves.At(Inv, place); string id = s != null && !s.Empty ? s.Id : null;
            if (id == null && Moves.IsGear(Inv, place)) { int g = place - Inv.Size; var f = WornByFlag(g); var row = Book.Slots[g]; return f != null ? $"{row.Name}: {NameOf(f)}\n{AboutOf(f)}\nWorn by the game's own rule today; it is not a thing in the pack." : $"{row.Name}: empty"; }
            if (id == null) return "";
            var t = $"{NameOf(id)}{(s.Count > 1 ? $"  x{s.Count}" : "")}\n{AboutOf(id)}";
            int slot = Moves.IsGear(Inv, place) ? -1 : SlotFor(id);
            if (slot >= 0) { var w = Moves.At(Inv, slot); var f = w.Empty ? WornByFlag(slot - Inv.Size) : w.Id; t += f == null ? $"\nWorn in {Book.Slots[slot - Inv.Size].Name}: nothing now (right click wears it)" : $"\nWorn in {Book.Slots[slot - Inv.Size].Name} now: {NameOf(f)} (right click changes them)"; }
            return t;
        }

        // ---- for the gates and the stills ----
        public string InfoWritten => info ? info.text : "";
        public string CountWritten => count ? count.text : "";
        public string GearWritten(int g) => g >= 0 && g < gear.Count ? gear[g].Label.text + "|" + gear[g].Name.text : "";
        public RectTransform WindowRt => win;
        /// <summary>A gear slot's row, read by the caller (which knows the game's flags): what it holds today, and whether it shows a charge</summary>
        public string HoldsToday(int g) => g >= 0 && g < Book.Slots.Count ? Book.Slots[g].HoldsToday : null;
        public int SlotIndex(string id) => Book.Slots.FindIndex(s => s.Id == id);
        /// <summary>The charge bar drawn in a gear slot, 0 to 1, or -1: none drawn (read-out)</summary>
        public float ChargeDrawn(int g) => g >= 0 && g < gear.Count && gear[g].ChargeFill.gameObject.activeSelf ? gear[g].ChargeFill.sizeDelta.x / Mathf.Max(1f, gear[g].Rt.sizeDelta.x - 8f) : -1f;
        public bool Charged(int g) => g >= 0 && g < Book.Slots.Count && Book.Slots[g].Charge;

        // ---- small makers, as InventoryView's ----
        RectTransform Group(Transform parent, string n)
        {
            var r = new GameObject(n).AddComponent<RectTransform>(); r.SetParent(parent, false);
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 1f); r.sizeDelta = Vector2.zero; return r;
        }
        static void Put(RectTransform r, Rect at) { r.anchorMin = r.anchorMax = new Vector2(0.5f, 1f); r.pivot = new Vector2(0f, 1f); r.anchoredPosition = new Vector2(at.x, -at.y); r.sizeDelta = at.size; }
        static void Stretch(RectTransform r, float inset) { r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = new Vector2(inset, inset); r.offsetMax = new Vector2(-inset, -inset); }
        static void Low(RectTransform r, float wide) { r.anchorMin = r.anchorMax = r.pivot = Vector2.zero; r.anchoredPosition = new Vector2(4f, 3f); r.sizeDelta = new Vector2(wide, 4f); }
        static Image Box(Transform parent, string n, Color c) { var g = new GameObject(n).AddComponent<Image>(); g.transform.SetParent(parent, false); g.color = c; g.raycastTarget = false; return g; }
        static RawImage Picture(Transform parent, string n) { var r = new GameObject(n).AddComponent<RawImage>(); r.transform.SetParent(parent, false); r.raycastTarget = false; return r; }
        Text Write(Transform parent, int size, TextAnchor anchor, Color c, Rect at)
        {
            var t = new GameObject("text").AddComponent<Text>(); t.transform.SetParent(parent, false);
            t.font = font; t.fontSize = size; t.alignment = anchor; t.color = c; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
            var sh = t.gameObject.AddComponent<Outline>(); sh.effectColor = new Color(0.02f, 0.02f, 0.03f, 0.85f);
            if (at.width > 0f) Put(t.rectTransform, at);
            return t;
        }
    }
}
