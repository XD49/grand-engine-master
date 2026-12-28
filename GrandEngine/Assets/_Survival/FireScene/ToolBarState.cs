using System.Collections.Generic;

namespace GE.Survival.FireScene
{
    // TOOLBAR (Lead 12-13, agreed with Coder 4): the seven fixed slots, keys 1-7. A scene sets the kit (which slots it has) and the
    // counts (matches, kindling, sticks); the keys pick a slot, the same key again puts it away (empty hands). Plain C#: the rules
    // only, tested without a scene; ToolBar.cs does the keys, the hands and the drawing.
    public sealed class ToolBarState
    {
        public static readonly string[] Ids = { "axe", "shovel", "pick", "level", "matches", "kindling", "sticks" };
        public const int Count = 7;
        public const int None = -1;
        public static int SlotOf(string id) { for (int i = 0; i < Count; i++) if (Ids[i] == id) return i; return None; }
        public static bool IsTool(int slot) => slot >= 0 && slot <= 3;      // the dig rig's tools: the hands swing them
        public static bool IsCounted(int slot) => slot >= 4 && slot < Count; // used up: the slot shows how many are left

        readonly bool[] kit = new bool[Count];
        readonly int[] counts = new int[Count];
        public int Selected { get; private set; } = None;
        public string SelectedId => Selected >= 0 ? Ids[Selected] : null;
        public string Last { get; private set; } = "";

        // without a kit from the scene: the four tools and the matches (the fire scenes as they are)
        public ToolBarState() { SetKit(new[] { "axe", "shovel", "pick", "level", "matches" }); Selected = None; }

        public bool Has(int slot) => slot >= 0 && slot < Count && kit[slot];
        public bool Has(string id) => Has(SlotOf(id));
        public int CountOf(int slot) => slot >= 0 && slot < Count ? counts[slot] : 0;
        public int CountOf(string id) => CountOf(SlotOf(id));

        // unknown ids are ignored (and named in Last); a slot that leaves the kit is put away if it was in the hands
        public void SetKit(IEnumerable<string> ids)
        {
            for (int i = 0; i < Count; i++) kit[i] = false;
            var unknown = new List<string>();
            if (ids != null) foreach (var id in ids) { int s = SlotOf(id); if (s >= 0) kit[s] = true; else unknown.Add(id); }
            if (Selected >= 0 && !kit[Selected]) Selected = None;
            Last = unknown.Count > 0 ? "not a tool bar slot: " + string.Join(", ", unknown) : "";
        }

        // a count on a slot that is not counted is ignored; below 0 reads 0; at 0 a counted slot in the hands is put away
        public void SetCount(string id, int n)
        {
            int s = SlotOf(id); if (!IsCounted(s)) return;
            counts[s] = n < 0 ? 0 : n;
            if (Selected == s && counts[s] == 0) Selected = None;
        }

        // a key (slot 0..6): the same slot again puts it away; a slot the kit lacks, or one with none left, changes nothing
        public int Press(int slot)
        {
            if (slot < 0 || slot >= Count) return Selected;
            if (!kit[slot]) { Last = $"no {Ids[slot]}"; return Selected; }
            if (slot == Selected) { Selected = None; Last = $"{Ids[slot]} away"; return Selected; }
            if (IsCounted(slot) && counts[slot] == 0) { Last = $"no {Ids[slot]} left"; return Selected; }
            Selected = slot; Last = Ids[slot]; return Selected;
        }

        public void PutAway() { Selected = None; }
        // shows a slot picked elsewhere (a check through the dig rig) without the key rules
        public void Show(int slot) { if (slot >= None && slot < Count) Selected = slot; }
    }
}
