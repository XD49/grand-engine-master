using System.Collections.Generic;
using UnityEngine;
using GE.Survival.Inventory.Make;

namespace GE.Survival.Inventory
{
    // PACK-WINDOW-1 step 4: where everything of the one window is, px at 1080 from the middle of the screen (x) and its top (y), as
    // InventoryView counts. The drawing and the clicks read these same numbers, and the tests read them with no screen at all.
    // The approved picture is 1140 x 590 on 1280 x 720: 1710 x 885 here. Left EQUIPMENT (318 of 1140), middle PACK, right MAKE.
    // The slots come from the gear_slots rows (side left / right / under, and their order), so a changed slot list is a changed table
    public sealed class OneWindowLook
    {
        public const float Wide = 1710f, High = 885f, Top = 30f, LeftWide = 477f, RightWide = 540f, Pad = 18f, Head = 46f;
        public const float GearCell = 64f, GearPitch = 86f, UnderPitch = 90f, AvatarWide = 150f, AvatarHigh = 408f, // pitch: the box and its name under it (22 px), not on the next box's edge
                            Cell = 60f, Pitch = 66f, Cols = 6;
        public const float TileWide = 160f, TileHigh = 96f, TileGap = 10f, TabHigh = 34f, MarkWide = 74f, MarkHigh = 26f, QueueHigh = 120f;

        /// <summary>The window's height: the approved one, or less, so it ends above the bar (which stays at the bottom of the screen)</summary>
        public readonly float Height;
        public readonly int PackSlots, BarSlots;
        readonly List<GearSlot> slots;
        public OneWindowLook(List<GearSlot> slots, int barSlots, int packSlots, float barTop)
        {
            this.slots = slots ?? new List<GearSlot>(); BarSlots = barSlots; PackSlots = packSlots;
            Height = Mathf.Min(High, barTop - 14f - Top);
        }

        public static float X0 => -Wide * 0.5f;
        public Rect Window => new Rect(X0, Top, Wide, Height);
        public Rect Left => new Rect(X0, Top, LeftWide, Height);
        public Rect Middle => new Rect(X0 + LeftWide, Top, Wide - LeftWide - RightWide, Height);
        public Rect Right => new Rect(X0 + Wide - RightWide, Top, RightWide, Height);
        static Rect Title(Rect r) => new Rect(r.x + Pad, r.y + 8f, r.width - 2f * Pad, 34f);
        public Rect LeftTitle => Title(Left);
        public Rect MiddleTitle => Title(Middle);
        public Rect RightTitle => Title(Right);

        // ---- the equipment side ----
        float Cx => Left.x + Left.width * 0.5f;
        float GearY0 => Top + Head + 24f;
        public Rect Avatar => new Rect(Cx - AvatarWide * 0.5f, GearY0, AvatarWide, AvatarHigh);
        int SideCount(string side) { int n = 0; foreach (var s in slots) if (Side(s) == side) n++; return n; }
        static string Side(GearSlot s) => s.Side == "left" || s.Side == "right" ? s.Side : "under";
        int Rank(int i) { var me = slots[i]; int k = 0; for (int j = 0; j < slots.Count; j++) { var o = slots[j]; if (j != i && Side(o) == Side(me) && (o.Order < me.Order || o.Order == me.Order && j < i)) k++; } return k; }
        /// <summary>A gear slot, by its index in the rows</summary>
        public Rect Gear(int i)
        {
            if (i < 0 || i >= slots.Count) return default;
            string side = Side(slots[i]); int k = Rank(i);
            if (side == "left") return new Rect(Cx - AvatarWide * 0.5f - 18f - GearCell, GearY0 + k * GearPitch, GearCell, GearCell);
            if (side == "right") return new Rect(Cx + AvatarWide * 0.5f + 18f, GearY0 + k * GearPitch, GearCell, GearCell);
            int n = SideCount("under"); float across = n * UnderPitch - (UnderPitch - GearCell);
            return new Rect(Cx - across * 0.5f + k * UnderPitch, UnderY, GearCell, GearCell);
        }
        // the row under him: below the avatar and below the longer side column (a longer slot list pushes it down, never into a column)
        float UnderY => GearY0 + Mathf.Max(AvatarHigh, Mathf.Max(SideCount("left"), SideCount("right")) * GearPitch) + 40f;
        /// <summary>A slot's name under it</summary>
        public Rect GearName(int i) { var g = Gear(i); return new Rect(g.x - 20f, g.yMax + 1f, g.width + 40f, 18f); }
        public Rect FeelsLike => new Rect(Left.x + Pad, Left.y + 8f, Left.width - 2f * Pad, 34f);
        public Rect GearLine => new Rect(Left.x + Pad, Top + Height - 44f, Left.width - 2f * Pad, 30f);

        // ---- the pack ----
        float GridWide => Cols * Pitch - (Pitch - Cell);
        float GridX => Middle.x + (Middle.width - GridWide) * 0.5f;
        float GridY => Top + Head + 10f;
        int Rows => Mathf.CeilToInt(PackSlots / (float)Cols);
        /// <summary>A pack place, k = 0 .. PackSlots-1 (the inventory's place BarSlots + k)</summary>
        public Rect Pack(int k) => new Rect(GridX + k % (int)Cols * Pitch, GridY + k / (int)Cols * Pitch, Cell, Cell);
        /// <summary>Where a thing is drawn: from its place, w x h squares (1 x 1 for all today; shaped gear later only gives a size)</summary>
        public Rect PackThing(int k, int w, int h) { var a = Pack(k); return new Rect(a.x, a.y, Cell + (Mathf.Max(1, w) - 1) * Pitch, Cell + (Mathf.Max(1, h) - 1) * Pitch); }
        public Rect Weight => new Rect(GridX, GridY + Rows * Pitch + 2f, GridWide, 30f);
        public Rect Info => new Rect(Middle.x + Pad, Weight.yMax + 12f, Middle.width - 2f * Pad, Mathf.Max(60f, Top + Height - 60f - (Weight.yMax + 12f)));
        public Rect Help => new Rect(Middle.x + Pad, Top + Height - 46f, Middle.width - 2f * Pad, 38f); // two lines of key help

        // ---- the make side (drawn in step 5; its places are here so the clicks and the tests read one set) ----
        public Rect Mark(int i, int n) => new Rect(Right.xMax - Pad - (n - i) * (MarkWide + 6f) + 6f, Right.y + 12f, MarkWide, MarkHigh);
        public Rect TabAt(int i, int n) { float w = (Right.width - 2f * Pad - (n - 1) * 6f) / Mathf.Max(1, n); return new Rect(Right.x + Pad + i * (w + 6f), Top + Head + 6f, w, TabHigh); }
        float TilesY => Top + Head + 6f + TabHigh + 12f;
        public Rect Tile(int i) { float across = 3f * TileWide + 2f * TileGap; return new Rect(Right.x + (Right.width - across) * 0.5f + i % 3 * (TileWide + TileGap), TilesY + i / 3 * (TileHigh + TileGap), TileWide, TileHigh); }
        public Rect Queue => new Rect(Right.x + Pad, Top + Height - 14f - QueueHigh, Right.width - 2f * Pad, QueueHigh);
        /// <summary>The parts box under the tiles: what the tile pointed at needs</summary>
        public Rect Parts => new Rect(Right.x + Pad, Queue.y - 8f - 150f, Right.width - 2f * Pad, 150f);
        /// <summary>How many tile rows fit above the parts box</summary>
        public int TileRows => Mathf.Max(1, Mathf.FloorToInt((Parts.y - 8f - TilesY + TileGap) / (TileHigh + TileGap)));
    }
}
