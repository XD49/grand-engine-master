using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // SLED-1 (the director's design, 12-09 play 2: "the sledge doesn't really work yet"). Behind ring1_sled_window (ships 0).
    //   The sledge gets a window. E on a sledge (or left click while you face it) opens SACK + SLEDGE side by side; the sledge
    //   shows its room as slots, stacked like the sack. Whenever the sledge is hooked to you or parked within ring1_sled_window_m
    //   and a container window opens (chest, lab, smelter, burner drill, tap, fitter, the engine), the sledge panel opens under it:
    //   three panels at most (sack, the building, the sledge). Moving: Shift + left click moves that stack to the other side
    //   (building <-> sledge when both are open, else sack <-> the open one); Ctrl + left click moves every one of that kind.
    //   Plain clicks keep what they did. TUNE-1's E-press transfers (E: Load sledge, E at the hopper tips it) stay the quick path.
    //   Big machines ride the sledge only (INV-1): they never go into the sack from here; they are placed off the sledge as before.
    //   Every move is one command (CmdKind.SledMove), applied by the sim like Put / Take.
    public static class SledWin
    {
        static readonly KnobF kOn = new KnobF("ring1_sled_window", 0f), kM = new KnobF("ring1_sled_window_m", 3f);
        public static int OnForTest = -1; // tests: -1 = the knob
        public static bool On => Ring1.On && (OnForTest >= 0 ? OnForTest == 1 : kOn.V > 0.5f);
        public static float M => Mathf.Max(0.5f, kM.V);
        public enum Dest { ToSack = 0, FromSack = 1, FromBuilding = 2, ToBuilding = 3 }

        static float D2(Vector3 a, Vector3 b) { var v = a - b; v.y = 0f; return v.sqrMagnitude; }

        // the sledge that goes with this player's windows: the one hooked to them, else the nearest parked within ring1_sled_window_m
        public static Sledge.Sled For(Engineer en)
        {
            if (!On || !en || en.Dead) return null;
            var h = Sledge.HookedTo(en.id); if (h != null) return h;
            return Sledge.Nearest(en.transform.position, M);
        }
        // a window on s stays usable: hooked to you, or within the range (half a metre of slack so it does not flicker at the edge)
        public static bool InReach(Sledge.Sled s, Engineer en)
        {
            if (s == null || !en || en.Dead || !Sledge.All.Contains(s)) return false;
            if (s.hookedBy == en.id) return true;
            float m = M + 0.5f; return s.hookedBy < 0 && D2(s.pos, en.transform.position) <= m * m;
        }
        // E / left click: the sledge you face (a parked one in front of you within range, or the one you pull)
        public static Sledge.Sled Faced(Engineer en)
        {
            var s = For(en); if (s == null) return null;
            if (s.hookedBy == en.id) return s;
            var v = s.pos - en.transform.position; v.y = 0f;
            if (v.sqrMagnitude < 0.25f) return s;
            var f = en.transform.forward; f.y = 0f;
            return Vector3.Dot(f.normalized, v.normalized) > 0.5f ? s : null; // within 60 degrees
        }

        // the slot size of t on the sledge: the sack's stacks under INV-1 (a big machine fills its own tile), else Item.StackSize
        public static int StackOf(OreType t)
        {
            int id = Inv1.IdOf(t);
            if (Inv1.On) { int st = Inv1.Stack(id); return st > 0 ? st : 1; }
            return Mathf.Max(1, Item.StackSize(Item.Of(t)));
        }
        public struct SStack { public OreType t; public int n; public SStack(OreType t, int n) { this.t = t; this.n = n; } }
        static readonly List<SStack> stacks = new List<SStack>();
        static readonly int[] counts = new int[Ore.All.Length];
        // one entry per stack, in Ore.All order (kept list: don't hold it past the call)
        public static List<SStack> Stacks(Sledge.Sled s)
        {
            stacks.Clear(); if (s == null) return stacks;
            System.Array.Clear(counts, 0, counts.Length);
            foreach (var t in s.load) counts[(int)t]++;
            foreach (var t in Ore.All)
            {
                int left = counts[(int)t], size = StackOf(t);
                while (left > 0) { stacks.Add(new SStack(t, Mathf.Min(size, left))); left -= size; }
            }
            return stacks;
        }
        // the room in slots: INV-1 = inv1_sledge_slots; without it the sledge counts ore (ring1_sledge_cap), shown as tiles of stacks
        public static int SlotsMax => Inv1.On ? Inv1.SledgeSlots : Mathf.Max(10, Mathf.CeilToInt(Sledge.Cap / 10f));
        public static int SlotsUsed(Sledge.Sled s) => s == null ? 0 : Inv1.On ? Sledge.Used(s) : Stacks(s).Count;
        public static string CountText(Sledge.Sled s) => s == null ? "" : Inv1.On ? $"{Sledge.Used(s)} / {Inv1.SledgeSlots}" : $"{s.load.Count} / {Sledge.Cap}";
        public static int Count(Sledge.Sled s, OreType t) { int n = 0; if (s != null) foreach (var u in s.load) if (u == t) n++; return n; }
        // big machines ride the sledge only
        public static bool SledgeOnly(OreType t) => Ore.IsBuild(t) && (!Inv1.On || Inv1.IsBig(Ore.KindOf(t)));
    }

    public static partial class Cmds
    {
        // SLED-1: one move between the sledge and the sack or an open building. dir = SledWin.Dest, a = ore, b = how many,
        // tile.x = the sledge (index in Sledge.All), id = the building (FromBuilding / ToBuilding), tile.y = its slot (smelter, drill)
        public static void SledMove(SledWin.Dest d, Sledge.Sled s, int building, OreType t, int max, int zone = -1, int player = 0) =>
            Send(new Cmd { kind = CmdKind.SledMove, player = player, id = building, a = (int)t, b = max, dir = (int)d, tile = new Vector2Int(Sledge.All.IndexOf(s), zone) });

        static CmdResult ApplySledMove(Cmd c)
        {
            var en = Who(c.player);
            if (en == null || en.Dead) return No("no player");
            if (!SledWin.On) return No("off");
            if (c.tile.x < 0 || c.tile.x >= Sledge.All.Count) return No("no sledge");
            var s = Sledge.All[c.tile.x];
            if (!SledWin.InReach(s, en)) return No(Tune.TooFar);
            if (c.a < 0 || c.a >= Ore.All.Length || c.b <= 0) return No("nothing to move");
            var t = (OreType)c.a; int max = c.b, n = 0; var d = (SledWin.Dest)c.dir;
            Building b = null;
            if (d == SledWin.Dest.FromBuilding || d == SledWin.Dest.ToBuilding)
            {
                b = Grid.Get(c.id);
                if (b == null || b.wrecked) return No("gone");
                if (!InReachOf(b, en.transform.position)) return No("Too far: walk closer");
            }
            switch (d)
            {
                case SledWin.Dest.ToSack:
                    if (SledWin.SledgeOnly(t)) return No("It rides the sledge");
                    for (int i = s.load.Count - 1; i >= 0 && n < max; i--)
                    {
                        if (s.load[i] != t) continue;
                        if (Pack.Room(t, en, 0, null) <= 0) break;
                        s.load.RemoveAt(i); en.Add(t); n++;
                    }
                    if (n == 0) return No(SledWin.Count(s, t) > 0 ? Pack.FullText : "empty");
                    break;
                case SledWin.Dest.FromSack:
                    while (n < max && en.CountOf(t) > 0 && Sledge.HasRoom(s, t)) { if (!en.Take(t, 1)) break; s.load.Add(t); n++; }
                    if (n == 0) return No(en.CountOf(t) > 0 ? "Sledge full" : "not carried");
                    break;
                case SledWin.Dest.FromBuilding:
                    n = TakeIntoSled(b, t, max, c.tile.y, s);
                    if (n == 0) return No(Sledge.HasRoom(s, t) ? "empty" : "Sledge full");
                    break;
                case SledWin.Dest.ToBuilding:
                    for (int i = s.load.Count - 1; i >= 0 && n < max; i--)
                    {
                        if (s.load[i] != t) continue;
                        if (!Fits(b, t, Via.Window) || !PutOne(b, t, Via.Window)) break;
                        s.load.RemoveAt(i); n++;
                    }
                    if (n == 0) return No("it doesn't fit");
                    break;
                default: return No("no such move");
            }
            Sledge.Version++;
            Telemetry.Log("sled_move", "dir", d.ToString(), "item", t.ToString(), "n", n);
            var ok = Done(); ok.n = n; return ok;
        }

        // out of a container onto the sledge (Chest, Lab: newest of that kind; Smelter, Burner Drill: tile.y = the slot)
        static int TakeIntoSled(Building b, OreType want, int max, int zone, Sledge.Sled s)
        {
            int n = 0;
            System.Func<OreType, bool> fit = u => Sledge.HasRoom(s, u);
            switch (b)
            {
                case Chest ch: return TakeNewest(ch.items, want, max, i => ch.TakeAt(i), s.load, fit);
                case Lab lab: return TakeNewest(lab.items, want, max, i => lab.TakeAt(i), s.load, fit);
                case Smelter sm:
                {
                    int slot = Mathf.Clamp(zone, 0, 2);
                    while (n < max) { var so = sm.PeekSlot(slot); if (!so.HasValue || so.Value != want || !fit(so.Value) || !sm.TakeOne(slot, out var o)) break; s.load.Add(o); n++; }
                    return n;
                }
                case BurnerDrill bd:
                {
                    int slot = Mathf.Clamp(zone, 0, 1);
                    while (n < max) { var so = bd.PeekSlot(slot); if (!so.HasValue || so.Value != want || !fit(so.Value) || !bd.TakeOne(slot, out var o)) break; s.load.Add(o); n++; }
                    return n;
                }
            }
            return 0;
        }
    }
}
