using System.Collections.Generic;
using System.Globalization;
using GE.Survival.Inventory;

namespace GE.Survival.Loop
{
    // WORN-BY-HAND-1: a thing that keeps something of its own wherever it lies: a device's cell and charge, the hot things in a heater, the
    // rounds in a gun. A thing with nothing in it may lie anywhere as its bare name, as the makers and the loot give it.
    public sealed class GearThing
    {
        public readonly string Id;
        // a device: the kind of its cell (null: empty), what is left in it, and whether it was on
        public string Cell;
        public float Charge;
        public bool On;
        // a heater: the hot things in it, in their order
        public readonly List<HotThing> Hot = new List<HotThing>();
        // a gun: the rounds in it, and what is fitted in its places (GunMod by number)
        public int Rounds;
        public int[] Mods = new int[0];

        public GearThing(string id) { Id = id; }
        public override string ToString() => Id;
    }

    // The state of one thing as a few words and numbers, one form for every save: the storage box's (with the land page) uses it today.
    // A thing without state gives none, so a save without such things is written as before.
    public static class ThingState
    {
        const char Sep = '|';
        const string Uses = "uses", Hot = "hot", Gear = "gear";
        /// <summary>States that could not be read back: the thing came back as its bare name (for the checks)</summary>
        public static int Unread;

        /// <summary>False: the thing has no state of its own (a name, or wood, which is saved by its size and weight)</summary>
        public static bool Out(object thing, double nowS, out string words, out float[] numbers)
        {
            words = null;
            numbers = null;
            if (thing is Worn tool)
            {
                words = Uses;
                numbers = new float[] { tool.Max, tool.Left };
                return true;
            }
            var n = new List<float>();
            if (thing is HotThing h)
            {
                words = Hot + Sep + h.Kind.Id;
                HotOut(n, h, nowS);
                numbers = n.ToArray();
                return true;
            }
            if (!(thing is GearThing g)) return false;
            words = Gear + Sep + (g.Cell ?? "");
            n.Add(g.Charge);
            n.Add(g.On ? 1f : 0f);
            n.Add(g.Rounds);
            n.Add(g.Mods.Length);
            foreach (int m in g.Mods) n.Add(m);
            foreach (var t in g.Hot)
            {
                words += Sep + t.Kind.Id;
                HotOut(n, t, nowS);
            }
            numbers = n.ToArray();
            return true;
        }

        /// <summary>The thing back with its state. Words or numbers this build cannot read: its bare name</summary>
        public static object In(string id, string words, float[] n, double nowS)
        {
            var w = (words ?? "").Split(Sep);
            if (n != null && w[0] == Uses && n.Length == 2) return new Worn(id, (int)n[0]) { Left = (int)n[1] };
            if (n != null && w[0] == Hot && w.Length == 2 && n.Length == 3)
            {
                var h = HotIn(w[1], n, 0, nowS);
                if (h != null) return h;
            }
            if (n != null && w[0] == Gear && w.Length >= 2 && n.Length >= 4)
            {
                int mods = (int)n[3];
                int hots = w.Length - 2;
                if (mods >= 0 && n.Length == 4 + mods + hots * 3)
                {
                    var g = new GearThing(id) { Cell = w[1].Length > 0 ? w[1] : null, Charge = n[0], On = n[1] > 0.5f, Rounds = (int)n[2], Mods = new int[mods] };
                    for (int i = 0; i < mods; i++) g.Mods[i] = (int)n[4 + i];
                    for (int i = 0; i < hots; i++)
                    {
                        var h = HotIn(w[2 + i], n, 4 + mods + i * 3, nowS);
                        if (h != null) g.Hot.Add(h);
                        else Unread++;
                    }
                    return g;
                }
            }
            Unread++;
            return id;
        }

        // its heat, its first heat, and the play time it was last cooled at: what passed since then still cools it when it is taken out
        static void HotOut(List<float> n, HotThing h, double nowS)
        {
            n.Add(h.C);
            n.Add(h.FirstC);
            n.Add((float)(nowS - h.BehindS(nowS)));
        }
        static HotThing HotIn(string kindId, float[] n, int o, double nowS)
        {
            foreach (var k in HotCarry.Kinds)
                if (k.Id == kindId) return new HotThing(k, n[o], n[o + 1], nowS, (float)System.Math.Max(0.0, nowS - n[o + 2]));
            return null; // a kind this build's table does not have
        }

        // ---- a place of a storage box, in the land page's list of numbers: one entry for each thing that has a state ----
        const string PageKey = "boxst:";
        public static void PlaceOut(Dictionary<string, float[]> page, string box, int place, Slot slot, double nowS)
        {
            for (int i = 0; i < slot.Things.Count; i++)
                if (Out(slot.Things[i], nowS, out var words, out var n)) page[$"{PageKey}{box}:{place}:{i.ToString(CultureInfo.InvariantCulture)}:{words}"] = n;
        }
        public static bool IsPlaceKey(string key) => key.StartsWith(PageKey, System.StringComparison.Ordinal);
        /// <summary>The states of one box: for each (place, which thing in it) its words and numbers</summary>
        public static Dictionary<(int place, int i), (string words, float[] n)> BoxIn(Dictionary<string, float[]> page, string box)
        {
            Dictionary<(int, int), (string, float[])> all = null;
            string head = PageKey + box + ":";
            foreach (var kv in page)
            {
                if (!kv.Key.StartsWith(head, System.StringComparison.Ordinal)) continue;
                var p = kv.Key.Substring(head.Length).Split(new[] { ':' }, 3);
                if (p.Length < 3 || !int.TryParse(p[0], out int place) || !int.TryParse(p[1], out int i)) continue;
                (all ??= new Dictionary<(int, int), (string, float[])>())[(place, i)] = (p[2], kv.Value);
            }
            return all;
        }
    }
}
