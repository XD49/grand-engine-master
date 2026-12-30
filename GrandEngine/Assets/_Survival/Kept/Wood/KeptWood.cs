using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using UnityEngine;

namespace GE.Survival.Kept.Wood
{
    // KEPT-2: every wood piece gets a MADE id and a row in the one store, in SHADOW. Switch kept.made (with kept.store), OFF: the
    // fire's hook stays empty and nothing here runs. This file only READS the wood: the pieces, their numbers, the fire and Extra
    // "wood" stay exactly as they are, and the game goes by them alone.
    //
    // How a piece and its row stay together:
    //   made:   Fire/WoodFire.cs calls MadeHook in MakeOf: the piece gets its id in the moment it is made (maker: KeptWorld.MakerNow)
    //   looked: before the save writes the things section (and when a check asks), every piece that lies (live or on a frozen page)
    //           is looked at: a piece without an id gets one (made without MakeOf: read from a save); a row without a piece ends
    //   loaded: the pieces of a save are new objects. A row keeps the piece's number of today (part 1), and a piece without an id
    //           takes the row of its number and kind. The number is only this bridge: ids are never given out twice, numbers are.
    // What each thing that happens to a piece does to its row (design section 2):
    //   split (log to halves, a cut):  the old piece is gone: its row ENDS. The parts are new pieces: new made ids.
    //   burns away to ash:             the piece is gone: its row ENDS (a made thing leaves no "gone" row: nothing grows it again)
    //   chars, turns to charcoal:      the same piece in another state: the SAME id and row (the charring is in its parts' numbers)
    //   moved, carried, laid again:    the same id; the row's place follows at the next look
    //   its page leaves (frozen):      the same id; the row waits with the place it had at the last look
    public struct WoodDiff
    {
        public int Pieces, Rows;   // pieces lying (live and frozen), wood rows after the look
        public int Same;           // pieces that had their id and their row
        public int ByNumber;       // pieces without an id that took the row of their number and kind (after a load)
        public int LateId;         // pieces without an id and without a row: a new id now (made without MakeOf, or before the switch)
        public int Ended;          // rows whose piece is no more (burnt away, split, cut, cleared)
        public int Moved;          // rows whose place followed their piece
        public int NumberTwice;    // pieces that share today's number with another piece (the old counter gave it out again)
        public int Lost;           // pieces that had an id whose row was gone: a DIFFERENCE (the row is made again)
        public int Differences => Lost;
        public override string ToString() => $"pieces {Pieces}, rows {Rows}: same {Same}, by number {ByNumber}, late id {LateId}, ended {Ended}, moved {Moved}, number twice {NumberTwice}, lost {Lost}";
    }

    public static class KeptWood
    {
        sealed class Box { public ulong Id; }
        static ConditionalWeakTable<WoodPiece, Box> ids = new ConditionalWeakTable<WoodPiece, Box>();
        static bool hooked;
        public static int HookCalls, Looks, DiffLooks; public static WoodDiff Last; public static double Ms;
        public static bool Hooked => hooked;

        // Play begins: the hook is set only with the switch on
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Start() { Unhook(); ids = new ConditionalWeakTable<WoodPiece, Box>(); HookCalls = Looks = DiffLooks = 0; Last = default; Ms = 0; if (KeptWorld.MadeOn) Hook(); }
        public static void Hook() { Unhook(); WoodFire.MadeHook += OnMade; KeptWorld.Saving += OnSaving; KeptWorld.Loaded += OnLoaded; hooked = true; }
        public static void Unhook() { WoodFire.MadeHook -= OnMade; KeptWorld.Saving -= OnSaving; KeptWorld.Loaded -= OnLoaded; hooked = false; }

        public static ulong IdOf(WoodPiece p) => p != null && ids.TryGetValue(p, out var b) ? b.Id : 0;
        static KeptStore Store => KeptWorld.MadeOn ? KeptWorld.Store : null;

        static KeptRow Make(KeptStore s, WoodPiece p, double now)
        {
            var m = p.Mid; var row = s.Make(KeptWorld.MakerNow, KeptId.Name(p.Kind ?? ""), m.x, m.y, m.z, 0f, 1, now); row.SetPart(KeptRow.PartWood, p.Id);
            ids.Remove(p); ids.Add(p, new Box { Id = row.Id }); return row;
        }
        // the fire made a piece (Fire/WoodFire.cs MakeOf). Reads the piece, writes only the store
        static void OnMade(WoodFire w, WoodPiece p)
        {
            var s = Store; if (s == null || p == null) return;
            HookCalls++; Make(s, p, KeptWorld.Now);
        }
        // the save's section replaced the rows (or there was none): the pieces of the load are new objects, the numbers bind them again
        static void OnLoaded() { ids = new ConditionalWeakTable<WoodPiece, Box>(); }
        static readonly List<WoodPiece> live = new List<WoodPiece>(), frozen = new List<WoodPiece>();
        static void OnSaving()
        {
            var s = Store; if (s == null) return;
            var rigs = Object.FindObjectsByType<WoodFireRig>(FindObjectsSortMode.None);
            live.Clear(); frozen.Clear(); int worlds = 0;
            foreach (var r in rigs) { if (r.W == null) continue; worlds++; live.AddRange(r.W.Pieces); foreach (var f in r.FrozenPagesNow) frozen.AddRange(f.Pieces); }
            if (worlds == 0) return; // no fire world here: nothing to look at, no row touched
            Look(s, live, frozen, KeptWorld.Now);
            if (Last.Differences > 0) Debug.LogWarning($"KEPT wood: a piece's row was lost: {Last}");
        }
        public static WoodDiff LookNow() { OnSaving(); return Last; }

        // every piece that lies against the wood rows. Frozen pieces lie relative to their page's corner: their row keeps its place
        public static WoodDiff Look(KeptStore s, IReadOnlyList<WoodPiece> livePieces, IReadOnlyList<WoodPiece> frozenPieces, double now)
        {
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); var d = new WoodDiff();
            var claimed = new HashSet<ulong>(); var numbers = new HashSet<int>(); var free = new Dictionary<int, List<KeptRow>>(); var wood = new List<KeptRow>();
            foreach (var r in s.Rows) if (r.Has(KeptRow.PartWood)) wood.Add(r);
            var late = new List<(WoodPiece p, bool live)>();
            void Place(KeptRow row, WoodPiece p) { var m = p.Mid; if ((new Vector3(row.X, row.Y, row.Z) - m).sqrMagnitude > 1e-4f) { s.Move(row.Id, m.x, m.y, m.z, row.Turn, now); d.Moved++; } }
            void First(WoodPiece p, bool isLive)
            {
                if (p == null) return; d.Pieces++; if (!numbers.Add(p.Id)) d.NumberTwice++;
                if (!ids.TryGetValue(p, out var b)) { late.Add((p, isLive)); return; }
                // its row is a wood row with its number: an id whose row is another thing's (the store began again) is a lost row, never that thing's
                if (s.TryGet(b.Id, out var row) && row.Has(KeptRow.PartWood) && row.PartInt(KeptRow.PartWood) == p.Id && claimed.Add(row.Id)) { d.Same++; if (isLive) Place(row, p); return; }
                d.Lost++; claimed.Add(Make(s, p, now).Id);
            }
            for (int k = 0; k < livePieces.Count; k++) First(livePieces[k], true);
            if (frozenPieces != null) for (int k = 0; k < frozenPieces.Count; k++) First(frozenPieces[k], false);
            // the pieces without an id: the row of their number and kind, if one is free
            if (late.Count > 0) foreach (var r in wood) if (!claimed.Contains(r.Id)) { int n = r.PartInt(KeptRow.PartWood); if (!free.TryGetValue(n, out var l)) free[n] = l = new List<KeptRow>(); l.Add(r); }
            foreach (var (p, isLive) in late)
            {
                uint kind = KeptId.Name(p.Kind ?? ""); KeptRow row = null;
                if (free.TryGetValue(p.Id, out var l)) for (int k = 0; k < l.Count; k++) if (l[k].Kind == kind) { row = l[k]; l.RemoveAt(k); break; }
                if (row != null) { ids.Remove(p); ids.Add(p, new Box { Id = row.Id }); claimed.Add(row.Id); d.ByNumber++; if (isLive) Place(row, p); }
                else { claimed.Add(Make(s, p, now).Id); d.LateId++; }
            }
            // the rows whose piece is no more
            foreach (var r in wood) if (!claimed.Contains(r.Id)) { s.End(r.Id, now); d.Ended++; }
            d.Rows = claimed.Count;
            Looks++; if (d.Differences > 0) DiffLooks++; Last = d; Ms += (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
            return d;
        }
    }
}
