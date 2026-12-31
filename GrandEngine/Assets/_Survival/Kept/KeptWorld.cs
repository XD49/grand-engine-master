using System;
using GE.Survival.Core;

[assembly: SheetRowsFrom(typeof(GE.Survival.Kept.KeptSheetRows))]

namespace GE.Survival.Kept
{
    // KEPT-1: the switch and the world's one store. Switch kept.store (reports/gate/SWITCHES.md), OFF by default: with it off there is
    // no store, no id is made and no byte is written. In this piece the store runs in SHADOW: the picked-up items fill it beside
    // today's list (Items/ItemsKeep.cs) and the two are compared at every save; the game still reads today's list only.
    public static class KeptWorld
    {
        public static bool On;
        // KEPT-2, switch kept.made (works only with kept.store on): the things that are MADE and laid get rows too, in shadow
        public static bool Made; public static bool MadeOn => On && Made;
        // who makes the things made from here on: 0 the world (the game lays it), 1 and up a player of this save. Nothing in Play sets
        // it yet (one player, and his hand makes no id of its own in this piece); the tests and the batch check do
        public static int MakerNow;
        public static double Now; // the ground's play time as the items last saw it: the as-of of a row made where no ground is at hand
        static KeptStore store; static string world;

        // null while the switch is off
        public static KeptStore Store => On ? (store ??= new KeptStore()) : null;

        // the land the store belongs to: a user names its world before it reads or writes; another land starts an empty store.
        // A store that has no land yet (rows made in this Play before the first user named it: the fire's wood is made before the
        // items come up) is this land's: it takes the name and keeps its rows. Without that its rows went and its ids were given out
        // a second time. Another land: the rows go, and a user that keeps ids of its own is told (Loaded) so it forgets them
        public static KeptStore For(string worldKey)
        {
            if (!On) return null;
            if (store != null && world == null) { world = worldKey; Worlds++; return store; }
            if (store == null || world != worldKey) { bool had = store != null; store = new KeptStore(); world = worldKey; Worlds++; if (had) RaiseLoaded(); }
            return store;
        }

        // counted for the switch's off proof (all 0 with the switch off)
        public static long BytesWritten; public static int Worlds, TailsRead;
        public static long IdsMade => store != null ? store.IdsMade : 0;
        public static bool Exists => store != null;

        // the save's things section has just replaced the store's rows: a user puts back what only it knows
        public static event Action Loaded;
        internal static void RaiseLoaded() => Loaded?.Invoke();
        // the save is about to write the things section: a user that fills the store by LOOKING (the wood) looks now. An error in a
        // user's look is said and never reaches the save
        public static event Action Saving;
        internal static void RaiseSaving() { try { Saving?.Invoke(); } catch (Exception e) { UnityEngine.Debug.LogException(e); } }

        // Play begins: nothing of the last Play stays (the switch itself is the sheet reader's to set)
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset() { store = null; world = null; BytesWritten = 0; Worlds = 0; TailsRead = 0; Loaded = null; Saving = null; MakerNow = 0; Now = 0; }
    }

    static class KeptSheetRows
    {
        static void Rows()
        {
            SheetRows.SwStatic("kept.store", () => KeptWorld.On, v => KeptWorld.On = v); // KEPT-1, off: no store, no id, no byte; the items as before
            SheetRows.SwStatic("kept.made", () => KeptWorld.Made, v => KeptWorld.Made = v); // KEPT-2, off: no row for a made or laid thing, the wood's hook stays empty
        }
    }
}
