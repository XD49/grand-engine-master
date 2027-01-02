using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using UnityEngine;
using Inv = GE.Survival.Inventory.Inventory;

namespace GE.Survival.Loop
{
    // PACK-SAVE-1: the pack's block of the save's PLAYER part (Core/SaveParts.cs; switch save.carried, off: this file does nothing).
    // Kept: every place of the bar and the pack with its kind and its things in their order, the worn places of the window, the bar
    // place in the hand. A thing is a name (most things: a count of them), a piece of wood (its kind, thickness, length and each
    // part's wood, first wood and water: a half dried stick comes back half dried), or a tool with its uses left.
    // The bar piece that is in his hand while he saves is written into the place it came from.
    // A hot thing (a hot stone, a tin of embers) keeps its heat, its first heat and its clock, and whether it lies in the heater; the
    // hot things that are in the heater and in no place of the pack are written after the places.
    // NOT kept: wood carried in the arms or dragged (it is not the pack's), a piece burning in the hand (it comes back cold), the
    // bundles dropped on the ground.
    public static class PackSave
    {
        public const string Key = "pack"; const int Version = 1;
        const byte Name = 0, Wood = 1, Tool = 2, Hot = 3;
        public static int Saved, Loaded, Unknown; // things, for the checks

        public static void Hook(LoopInventory bag)
        {
            // one bag today, player 0's: the id is the argument a second player's bag is found by later
            SaveParts.AddPlayer(Key, (player, w) => Write(w, bag), (player, r) => Read(r, bag));
            SaveParts.AddPlayer("arms", (player, w) => ArmsOut(w, bag), (player, r) => ArmsIn(r, bag));
        }

        // ---- the wood in his arms, in his hand (not the bar's piece: the pack's block has it) and the trunk he drags ----
        // Saved by kind, size, weight and water like the pack's wood. A piece that BURNS when he saves is not kept (ArmsLost counts it).
        // A load takes what he holds now out of the world and lays the saved pieces at his feet: nothing is put into his arms.
        // The load reads this block BEFORE the game puts him where the save had him: the pieces wait (per player's bag) and are laid
        // two frames later, at his feet there. A save in those two frames writes the waiting pieces too: nothing is lost.
        public static int ArmsSaved, ArmsLaid, ArmsLost; static readonly Dictionary<LoopInventory, List<WoodPiece>> armsWait = new Dictionary<LoopInventory, List<WoodPiece>>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { armsWait.Clear(); }
        public static int ArmsWaiting(LoopInventory bag) => bag && armsWait.TryGetValue(bag, out var l) ? l.Count : 0;
        static void ArmsOut(BinaryWriter w, LoopInventory bag)
        {
            var fire = bag.GetComponent<WoodFireRig>(); var things = new List<object>(); var bar = bag.HandPiece;
            if (fire) { foreach (var p in fire.Hands) if (p != bar) { if (p.AnyHot) ArmsLost++; else things.Add(p); } var d = fire.Dragged; if (d != null && !things.Contains(d)) { if (d.AnyHot) ArmsLost++; else things.Add(d); } }
            if (armsWait.TryGetValue(bag, out var wait)) foreach (var p in wait) if (!things.Contains(p)) things.Add(p);
            w.Write(Version); SlotOut(w, things.Count > 0 ? "arms" : null, things); ArmsSaved += things.Count;
        }
        static void ArmsIn(BinaryReader r, LoopInventory bag)
        {
            int version = r.ReadInt32(); if (version != Version) throw new InvalidDataException($"the arms' block is version {version}, this build reads {Version}");
            var fire = bag.GetComponent<WoodFireRig>(); var (id, things) = SlotIn(r, fire); if (!fire) return;
            // what he holds at this moment (a load in the same run) goes: the save's pieces take its place
            var d = fire.Dragged; if (d != null) { fire.DropAll(); fire.W.Pieces.Remove(d); }
            var live = fire.Live; if (live != null && fire.PutAway(live)) fire.W.Pieces.Remove(live);
            foreach (var p in fire.Hands.ToArray()) { p.Held = false; fire.Hands.Remove(p); fire.W.Pieces.Remove(p); }
            var list = new List<WoodPiece>(); if (id != null) foreach (var o in things) if (o is WoodPiece p) list.Add(p);
            bool running = armsWait.ContainsKey(bag); armsWait[bag] = list; if (!running) bag.StartCoroutine(ArmsLay(bag, fire));
        }
        static System.Collections.IEnumerator ArmsLay(LoopInventory bag, WoodFireRig fire)
        {
            yield return null; yield return null;
            if (!armsWait.TryGetValue(bag, out var list)) yield break; armsWait.Remove(bag);
            var one = Object.FindAnyObjectByType<GE.Survival.One.OneRig>(); if (!one || !fire) yield break; var pl = one.Valley.Player.transform; int i = 0;
            foreach (var p in list)
            {
                var at = pl.position + pl.forward * (0.6f + 0.15f * (i / 3)) + pl.right * ((i % 3) - 1) * 0.25f; i++;
                fire.W.Pieces.Add(p); fire.PlaceAt(p, at, pl.right); ArmsLaid++;
            }
        }

        static void Write(BinaryWriter w, LoopInventory bag)
        {
            var v = bag.Inv; var inHand = bag.HandPiece; // the bar's piece in the hand (or on its way there): it is its place's
            w.Write(Version); w.Write(v.BarSlots); w.Write(v.PackSlots); w.Write(v.Selected);
            w.Write(v.Slots.Length);
            for (int i = 0; i < v.Slots.Length; i++)
            {
                var s = v.Slots[i]; bool own = inHand != null && i == v.OutPlace && (s.Empty || s.Id == LoopInventory.IdOf(inHand));
                if (own) { var all = new List<object>(s.Things) { inHand }; SlotOut(w, LoopInventory.IdOf(inHand), all); inHand = null; }
                else SlotOut(w, s.Empty ? null : s.Id, s.Things);
            }
            w.Write(v.Gear.Length);
            foreach (var s in v.Gear) SlotOut(w, s.Empty ? null : s.Id, s.Things);
            // its place was taken meanwhile: it is written last, and a load adds it where there is room
            w.Write(inHand != null); if (inHand != null) SlotOut(w, LoopInventory.IdOf(inHand), new List<object> { inHand });
            var loose = new List<HotThing>(); foreach (var h in HotCarry.InHeater) if (!InPlaces(v, h)) loose.Add(h);
            w.Write(loose.Count); foreach (var h in loose) { Saved++; HotOut(w, h); }
        }
        static bool InPlaces(Inv v, object t) { foreach (var s in v.Slots) if (s.Things.Contains(t)) return true; foreach (var s in v.Gear) if (s.Things.Contains(t)) return true; return false; }
        static double Now() { var one = Object.FindAnyObjectByType<GE.Survival.One.OneRig>(); return one && one.Valley != null && one.Valley.Ground != null ? one.Valley.Ground.PlayTime : 0.0; }
        static void HotOut(BinaryWriter w, HotThing h) { w.Write(h.Kind.Id); w.Write(h.C); w.Write(h.FirstC); w.Write(h.BehindS(Now())); w.Write(Contains(HotCarry.InHeater, h)); }
        static bool Contains(IReadOnlyList<HotThing> l, HotThing h) { foreach (var x in l) if (x == h) return true; return false; }
        static readonly List<HotThing> toHeater = new List<HotThing>();
        static HotThing HotIn(BinaryReader r)
        {
            string id = r.ReadString(); float c = r.ReadSingle(), first = r.ReadSingle(), behind = r.ReadSingle(); bool inHeater = r.ReadBoolean();
            HotKind kind = null; foreach (var k in HotCarry.Kinds) if (k.Id == id) kind = k; if (kind == null) return null; // a kind this build's sheet does not have: gone
            var h = new HotThing(kind, c, first, Now(), behind); if (inHeater) toHeater.Add(h); return h;
        }
        internal static void SlotOut(BinaryWriter w, string id, List<object> things)
        {
            w.Write(id ?? ""); w.Write(id == null ? 0 : things.Count); if (id == null) return;
            foreach (var t in things)
            {
                Saved++;
                if (t is WoodPiece p)
                {
                    w.Write(Wood); w.Write(p.Kind); w.Write(p.Cm); w.Write(p.Len); w.Write(p.Side); w.Write(p.Alone); w.Write(p.S.Length);
                    foreach (var g in p.S) { w.Write(g.Kg); w.Write(g.Kg0); w.Write(g.Water); w.Write(g.Charred); }
                }
                else if (t is HotThing h) { w.Write(Hot); HotOut(w, h); }
                else if (t is GE.Survival.Inventory.Worn k) { w.Write(Tool); w.Write(k.Id); w.Write(k.Max); w.Write(k.Left); }
                else { if (!(t is string)) Unknown++; w.Write(Name); w.Write(t?.ToString() ?? id); }
            }
        }

        static void Read(BinaryReader r, LoopInventory bag)
        {
            int version = r.ReadInt32(); if (version != Version) throw new InvalidDataException($"the pack's block is version {version}, this build reads {Version}");
            var v = bag.Inv; var fire = bag.GetComponent<WoodFireRig>(); toHeater.Clear();
            int bar = r.ReadInt32(), pack = r.ReadInt32(), selected = r.ReadInt32();
            // everything is read first: a block cut short leaves the pack as it is
            var slots = new List<(string id, List<object> things)>(); int n = r.ReadInt32(); for (int i = 0; i < n; i++) slots.Add(SlotIn(r, fire));
            var gear = new List<(string id, List<object> things)>(); int ng = r.ReadInt32(); for (int i = 0; i < ng; i++) gear.Add(SlotIn(r, fire));
            var extra = r.ReadBoolean() ? SlotIn(r, fire) : default;
            int nl = r.ReadInt32(); for (int i = 0; i < nl; i++) HotIn(r);

            bag.HandBackForLoad(); v.Clear(); foreach (var g in v.Gear) { g.Things.Clear(); g.Id = null; }
            var over = new List<(string id, object thing)>();
            bool same = bar == v.BarSlots && pack == v.PackSlots; // another size of pack (the sheet changed): the places are not kept, the things are
            for (int i = 0; i < slots.Count; i++)
            {
                var (id, things) = slots[i]; if (id == null) continue;
                if (same && i < v.Slots.Length) { v.Slots[i].Id = id; v.Slots[i].Things.AddRange(things); }
                else foreach (var t in things) over.Add((id, t));
            }
            for (int i = 0; i < gear.Count; i++)
            {
                var (id, things) = gear[i]; if (id == null) continue;
                if (i < v.Gear.Length) { v.Gear[i].Id = id; v.Gear[i].Things.AddRange(things); }
                else foreach (var t in things) over.Add((id, t));
            }
            if (extra.id != null) foreach (var t in extra.things) over.Add((extra.id, t));
            int lost = 0; foreach (var (id, t) in over) if (v.Add(id, t) < 0) lost++;
            HotCarry.Heater = null; foreach (var h in toHeater) HotCarry.PutIn(h); toHeater.Clear();
            v.Selected = same && selected >= -1 && selected < v.BarSlots ? selected : -1; v.Touch();
            Loaded += v.Total;
            Debug.Log($"SAVE pack: {v.Total} things put back in the bar and the pack, the hand on place {v.Selected + 1}{(lost > 0 ? $"; {lost} found no room and are gone" : "")}");
        }
        internal static (string id, List<object> things) SlotIn(BinaryReader r, WoodFireRig fire)
        {
            string id = r.ReadString(); int n = r.ReadInt32(); if (id == "") return (null, null);
            var things = new List<object>(n);
            for (int k = 0; k < n; k++)
            {
                byte what = r.ReadByte();
                if (what == Wood)
                {
                    string kind = r.ReadString(); float cm = r.ReadSingle(), len = r.ReadSingle(), side = r.ReadSingle(); bool alone = r.ReadBoolean(); int segs = r.ReadInt32();
                    var p = fire && fire.W != null ? fire.W.MakeOf(kind, cm, len, 0f, Vector3.zero, Vector3.right * len) : null;
                    for (int g = 0; g < segs; g++)
                    {
                        float kg = r.ReadSingle(), kg0 = r.ReadSingle(), water = r.ReadSingle(); bool charred = r.ReadBoolean();
                        if (p != null && g < p.S.Length) { p.S[g].Kg = kg; p.S[g].Kg0 = kg0; p.S[g].Water = water; p.S[g].Charred = charred; }
                    }
                    if (p != null) { p.Side = side; p.Alone = alone; things.Add(OneStick.Of(fire.W, p)); } // WOOD-SPLIT-1: an old save's odd stick in the pack
                }
                else if (what == Tool) { string tid = r.ReadString(); int max = r.ReadInt32(), left = r.ReadInt32(); things.Add(new GE.Survival.Inventory.Worn(tid, max) { Left = left }); }
                else if (what == Hot) { var h = HotIn(r); if (h != null) things.Add(h); }
                else if (what == Name) things.Add(r.ReadString());
                else throw new InvalidDataException("a thing of a kind this build does not know");
            }
            return (id, things);
        }
    }
}
