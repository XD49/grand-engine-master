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
        static KeptStore store; static string world;

        // null while the switch is off
        public static KeptStore Store => On ? (store ??= new KeptStore()) : null;

        // the land the store belongs to: a user names its world before it reads or writes; another land starts an empty store
        public static KeptStore For(string worldKey)
        {
            if (!On) return null;
            if (store == null || world != worldKey) { store = new KeptStore(); world = worldKey; Worlds++; }
            return store;
        }

        // counted for the switch's off proof (all 0 with the switch off)
        public static long BytesWritten; public static int Worlds, TailsRead;
        public static long IdsMade => store != null ? store.IdsMade : 0;
        public static bool Exists => store != null;

        // the save's things section has just replaced the store's rows: a user puts back what only it knows
        public static event Action Loaded;
        internal static void RaiseLoaded() => Loaded?.Invoke();

        // Play begins: nothing of the last Play stays (the switch itself is the sheet reader's to set)
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset() { store = null; world = null; BytesWritten = 0; Worlds = 0; TailsRead = 0; Loaded = null; }
    }

    static class KeptSheetRows
    {
        static void Rows()
        {
            SheetRows.SwStatic("kept.store", () => KeptWorld.On, v => KeptWorld.On = v); // KEPT-1, off: no store, no id, no byte; the items as before
        }
    }
}
