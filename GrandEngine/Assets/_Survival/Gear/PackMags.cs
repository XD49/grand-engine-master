using System;
using System.Collections.Generic;
using System.Linq;

namespace GE.Survival.Gear
{
    // The magazines a player carries: full ones only, each kind a stack of its own in his pack (the stack is the row's in things.csv), and no cap
    // but the pack's room (the director, 25 December). It works on the one pack it is given, so it is each player's own.
    public static class PackMags
    {
        /// <summary>Every kind in the pack that this gun takes, in the order of the table</summary>
        public static List<(string id, int count)> Kinds(Weapon w, Inventory.Inventory pack) =>
            w.Book.Magazines.Keys.Where(w.Takes).Select(id => (id, pack.CountOf(id))).Where(k => k.Item2 > 0).ToList();

        /// <summary>What the next reload puts in: the kind he chose, else the kind that is in, else the first he has. Null: he has none</summary>
        public static string Next(Weapon w, Inventory.Inventory pack)
        {
            var have = Kinds(w, pack);
            foreach (var id in new[] { w.Wants, w.Loaded })
                if (id != null && have.Any(k => k.id == id))
                    return id;
            return have.Count > 0 ? have[0].id : null;
        }

        /// <summary>He chooses the next kind he carries. The gun keeps the choice, also when that kind runs out and comes back</summary>
        public static string Choose(Weapon w, Inventory.Inventory pack)
        {
            var have = Kinds(w, pack);
            if (have.Count == 0)
                return w.Wants;
            string now = Next(w, pack);
            return w.Wants = have[(have.FindIndex(k => k.id == now) + 1) % have.Count].id;
        }

        /// <summary>A full gun reloads only to change the kind</summary>
        public static bool CanReload(Weapon w, Inventory.Inventory pack)
        {
            string next = Next(w, pack);
            return next != null && (next != w.Loaded || w.Left < w.Numbers.Rounds);
        }

        /// <summary>At the end of the reload, so one that is broken off costs nothing. Out: the magazines it took; 0: it did not reload</summary>
        public static int Reload(Weapon w, Inventory.Inventory pack, bool keepLeft = false)
        {
            if (!CanReload(w, pack))
                return 0;
            string id = Next(w, pack);
            int used = w.Load(id, pack.CountOf(id), keepLeft);
            for (int i = 0; i < used; i++)
                pack.TakeFrom(Smallest(pack, id));
            return used;
        }

        // the smallest stack first, so that a place comes free
        static int Smallest(Inventory.Inventory pack, string id)
        {
            int best = -1;
            for (int i = 0; i < pack.Slots.Length; i++)
                if (pack.Slots[i].Id == id && !pack.Slots[i].Empty && (best < 0 || pack.Slots[i].Count < pack.Slots[best].Count))
                    best = i;
            return best;
        }
    }
}
