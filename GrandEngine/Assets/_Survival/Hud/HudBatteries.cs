using System;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Inventory;
using UnityEngine;
using UnityEngine.UI;

[assembly: SheetRowsFrom(typeof(GE.Survival.Hud.HudBatterySheetRows))]

namespace GE.Survival.Hud
{
    static class HudBatterySheetRows
    {
        static void Rows()
        {
            SheetRows.SwStatic("hud.battery_bar", () => HudBatteries.On, v => HudBatteries.On = v);
        }
    }

    // BATTERY-BAR-1 (the director 12-30: the head lamp's battery "can be shown like a durability bar on the inventory or equipment").
    // A thin bar low in the place of anything with a battery: in the bar, in the pack, and in one small place beside the open pack for each
    // device he wears. That place is a stand-in for an equipment view and is only looked at. Drawn over the pack; InventoryView knows nothing of it.
    // A new device: one line, HudBatteries.Wears(its id, its CellPower while he wears it, else null).
    public sealed class HudBatteries
    {
        /// <summary>hud.battery_bar</summary>
        public static bool On;

        sealed class Device
        {
            public string Id;
            public Func<CellPower> Worn;
        }
        static readonly List<Device> devices = new List<Device>();
        /// <summary>A kind of device with a battery; worn gives its battery while he wears it, else null</summary>
        public static void Wears(string id, Func<CellPower> worn)
        {
            devices.RemoveAll(d => d.Id == id);
            devices.Add(new Device { Id = id, Worn = worn });
        }

        /// <summary>How full the battery of a thing in the pack is, 0 to 1; -1: it has none. A device that is not worn has no cell in it, a loose cell is a full one (CellPower's rule)</summary>
        public static float ShareOf(string id)
        {
            if (string.IsNullOrEmpty(id)) return -1f;
            foreach (var d in devices)
                if (d.Id == id) return 0f;
            return CellPower.ChargeOf(id) > 0f ? 1f : -1f;
        }

        // stand-ins: the colours, and where they change
        static readonly Color full = C(228, 234, 240), low = C(232, 138, 40), last = C(214, 52, 38);
        static readonly Color groove = C(22, 24, 27), dead = C(96, 26, 20);
        const float LowAt = 0.3f, LastAt = 0.1f;
        /// <summary>The bar's colour: pale from full to half, then through orange to red</summary>
        public static Color Tint(float share)
        {
            if (share <= LastAt) return last;
            if (share <= LowAt) return Color.Lerp(last, low, (share - LastAt) / (LowAt - LastAt));
            return Color.Lerp(low, full, (share - LowAt) / (0.5f - LowAt));
        }
        static Color C(int r, int g, int b, float a = 1f) => new Color(r / 255f, g / 255f, b / 255f, a);

        // px at 1080 in a place of 69: under the count, which ends at 63
        const float BarX = 6f, BarY = 63f, BarWide = 57f, BarHigh = 5f, Rim = 1f;
        const float Gap = 10f;

        sealed class Bar
        {
            public RectTransform Back, Left;
            public Image BackInk, LeftInk;
            public float Share = -1f;
        }
        sealed class Slot
        {
            public RectTransform Rt;
            public Text Name;
            public RawImage Icon;
            public Bar Bar;
        }
        readonly HudLook look;
        readonly InventoryView pack;
        readonly RectTransform root;
        readonly Material art;
        readonly List<Bar> bars = new List<Bar>();
        readonly List<Slot> slots = new List<Slot>();
        // where the worn places are now, screen px from the top left
        static readonly List<Rect> wornAt = new List<Rect>();
        int version = -1;

        public HudBatteries(HudLook look, InventoryView pack, RectTransform canvas, Material art)
        {
            this.look = look;
            this.pack = pack;
            this.art = art;
            root = new GameObject("batteries").AddComponent<RectTransform>();
            root.SetParent(canvas, false);
            root.anchorMin = root.anchorMax = root.pivot = new Vector2(0.5f, 1f);
            root.sizeDelta = Vector2.zero;
        }

        /// <summary>A click here is on a worn device's place: it moves and drops nothing. The mouse's px, from the bottom left</summary>
        public static bool Over(Vector2 mouse)
        {
            foreach (var r in wornAt)
                if (r.Contains(new Vector2(mouse.x, Screen.height - mouse.y))) return true;
            return false;
        }

        public void Draw()
        {
            wornAt.Clear();
            bool shown = On && pack.IsVisible;
            if (root.gameObject.activeSelf != shown) root.gameObject.SetActive(shown);
            if (!shown) return;
            // the parts and the pack may have been laid anew
            if (root.GetSiblingIndex() != root.parent.childCount - 1) root.SetAsLastSibling();
            InPack();
            Worn();
        }

        void InPack()
        {
            var inv = pack.Inv;
            while (bars.Count < inv.Size) bars.Add(MakeBar(root, 0.5f));
            bool changed = version != inv.Version;
            version = inv.Version;
            for (int i = 0; i < inv.Size; i++)
            {
                var b = bars[i];
                if (changed) b.Share = inv.Slots[i].Empty ? -1f : ShareOf(inv.Slots[i].Id);
                bool on = b.Share >= 0f && (pack.Open || i < inv.BarSlots);
                Show(b, on);
                if (!on) continue;
                var at = At(pack.PlaceRect(i));
                Lay(b, at.x, at.y);
            }
        }

        void Worn()
        {
            int n = 0;
            if (pack.Open)
            {
                var first = At(pack.PlaceRect(pack.Inv.BarSlots));
                float x = At(pack.PlateRect).xMax + look.packBleed + Gap;
                foreach (var d in devices)
                {
                    var power = d.Worn();
                    if (power == null) continue;
                    if (n == slots.Count) slots.Add(MakeSlot());
                    var s = slots[n];
                    var at = new Rect(x, first.y + n * pack.PackPitch, pack.PackCell, pack.PackCell);
                    Put(s.Rt, at);
                    wornAt.Add(new Rect(Screen.width * 0.5f + at.x * U, at.y * U, at.width * U, at.height * U));
                    var picture = pack.IconOf(d.Id);
                    s.Icon.enabled = picture;
                    s.Icon.texture = picture;
                    s.Icon.color = pack.Metal;
                    s.Name.text = picture ? "" : pack.NameOf(d.Id);
                    s.Bar.Share = power.Share;
                    Lay(s.Bar, 0f, 0f);
                    n++;
                }
            }
            for (int i = 0; i < slots.Count; i++)
                if (slots[i].Rt.gameObject.activeSelf != i < n) slots[i].Rt.gameObject.SetActive(i < n);
        }

        // ---- for the gate ----
        /// <summary>The bar of a place as drawn, 0 to 1; -1: none</summary>
        public float Drawn(int i) => root.gameObject.activeSelf && i < bars.Count && bars[i].Back.gameObject.activeSelf ? Length(bars[i]) : -1f;
        /// <summary>The same for the worn places, from the top</summary>
        public float DrawnWorn(int i) => root.gameObject.activeSelf && i < slots.Count && slots[i].Rt.gameObject.activeSelf ? Length(slots[i].Bar) : -1f;
        /// <summary>The worn places on the screen now, px from the top left</summary>
        public static IReadOnlyList<Rect> WornAt => wornAt;
        static float Length(Bar b) => b.Left.sizeDelta.x / (BarWide - 2f * Rim);

        // ---- the parts ----
        static float U => Screen.height / 1080f;
        // screen px to px at 1080 from the middle of the top
        static Rect At(Rect r) => new Rect((r.x - Screen.width * 0.5f) / U, r.y / U, r.width / U, r.height / U);
        static void Put(RectTransform r, Rect at)
        {
            r.anchoredPosition = new Vector2(at.x, -at.y);
            r.sizeDelta = at.size;
        }
        static void Show(Bar b, bool on)
        {
            if (b.Back.gameObject.activeSelf != on) b.Back.gameObject.SetActive(on);
        }
        // x, y: the top left of its place
        static void Lay(Bar b, float x, float y)
        {
            Put(b.Back, new Rect(x + BarX, y + BarY, BarWide, BarHigh));
            Put(b.Left, new Rect(Rim, Rim, (BarWide - 2f * Rim) * b.Share, BarHigh - 2f * Rim));
            b.BackInk.color = b.Share > 0f ? groove : dead;
            b.LeftInk.color = Tint(b.Share);
        }
        static Image Box(RectTransform parent, string name, Color c, Vector2 anchor)
        {
            var g = new GameObject(name).AddComponent<Image>();
            g.color = c;
            g.raycastTarget = false;
            var r = g.rectTransform;
            r.SetParent(parent, false);
            r.anchorMin = r.anchorMax = anchor;
            r.pivot = new Vector2(0f, 1f);
            return g;
        }
        // across: 0.5 the middle of the screen, 0 the left of its place
        static Bar MakeBar(RectTransform parent, float across)
        {
            var b = new Bar();
            b.BackInk = Box(parent, "battery", groove, new Vector2(across, 1f));
            b.Back = b.BackInk.rectTransform;
            b.LeftInk = Box(b.Back, "left", full, new Vector2(0f, 1f));
            b.Left = b.LeftInk.rectTransform;
            return b;
        }
        Slot MakeSlot()
        {
            var s = new Slot();
            s.Rt = Box(root, "worn", C(96, 104, 114, 0.8f), new Vector2(0.5f, 1f)).rectTransform;
            Fill(Box(s.Rt, "back", C(14, 16, 19, 0.9f), Vector2.zero).rectTransform, 1f);
            s.Icon = new GameObject("icon").AddComponent<RawImage>();
            s.Icon.transform.SetParent(s.Rt, false);
            s.Icon.material = art;
            s.Icon.raycastTarget = false;
            Fill(s.Icon.rectTransform, 5f);
            s.Name = new GameObject("name").AddComponent<Text>();
            s.Name.transform.SetParent(s.Rt, false);
            s.Name.font = look.font ? look.font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            // the letters of a place in the pack
            s.Name.fontSize = 14;
            s.Name.alignment = TextAnchor.MiddleCenter;
            s.Name.color = C(190, 208, 224);
            s.Name.raycastTarget = false;
            s.Name.verticalOverflow = VerticalWrapMode.Overflow;
            s.Name.gameObject.AddComponent<Outline>().effectColor = look.outline;
            Fill(s.Name.rectTransform, 3f);
            s.Bar = MakeBar(s.Rt, 0f);
            return s;
        }
        static void Fill(RectTransform r, float inset)
        {
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = new Vector2(inset, inset);
            r.offsetMax = new Vector2(-inset, -inset);
        }
    }
}
