using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Items
{
    // ITEMS-1 step 5: picked up stays picked up. The rig's own memory (Taken) is what it makes by; it is also written into the ground's
    // pages, so a save keeps it. WoodFireFreeze's pattern (GroundData hooks; no ground file touched):
    //   PageExported: the taken things placed on that page go into Page.Extra["items"] (floats), and the page is marked changed so the
    //     window keeps it. Also run by the save on the window's own pages (a copy; nothing is taken out of memory).
    //   PageImported: a page with Extra["items"] adds its things to Taken (a load), and any made from them go.
    //   Reloading: a load replaces the window: Taken is emptied and the things are made again; the loaded pages give theirs back.
    // A thing is 7 floats: cell x, cell z, the id's hash (24 bits, exact in a float), spot K, member, placed x, z. The id hash, not the
    // row's index, so a table with rows added or moved still reads an old save. Unknown hashes are kept as they are.
    public sealed partial class ItemsRig
    {
        public const string PageKey = "items"; const int Per = 7;
        public struct TakenThing { public int Cx, Cz, IdHash, K, Member; public float X, Z; }
        readonly Dictionary<string, TakenThing> takenAt = new Dictionary<string, TakenThing>();
        readonly Dictionary<int, string> idOfHash = new Dictionary<int, string>();
        GroundData keepData; bool dropTaken;
        public int KeptOut, KeptIn, Reloads; // things written into pages / read back from them, loads seen
        public IReadOnlyDictionary<string, TakenThing> TakenNow => takenAt;

        public static int IdHash(string id) { unchecked { uint h = 2166136261; foreach (char c in id) { h ^= c; h *= 16777619; } return (int)(h & 0xFFFFFF); } }
        public static string KeyOf(int cx, int cz, string id, int k, int member) => $"{cx}:{cz}:{id}:{k}.{member}";

        void Remember(ItemThing t)
        {
            takenAt[t.Key] = new TakenThing { Cx = t.Cx, Cz = t.Cz, IdHash = IdHash(t.Id), K = t.K, Member = t.Member, X = t.At.x, Z = t.At.y };
            Taken.Add(t.Key); if (Back) BackTook(takenAt[t.Key]);
        }

        // ROCKS-BACK-1 (forest.rocks_back, off): a hand rock he picked up lies there again after BackDays game days, at its own place: its name goes off the taken list, and the
        // cell lays it the next time it is made (he comes back from 260 to 450 m, or a load), so never before his eyes. When it was taken is kept in the save (Place/TakenThings, by the
        // rock's own name). A rock on the list with no time (a save from before the switch): its days start now. Off: nothing here runs and not one byte more is saved
        public static bool Back; public static float BackDays = 20f; public const string BackId = "cobble"; static readonly int BackHash = IdHash(BackId);
        public sealed class BackNumbers { public static readonly BackNumbers[] All = { new BackNumbers() }; } // where the sheet finds BackDays
        GE.Survival.One.OneRig backOne; float backNext; readonly List<string> backFree = new List<string>(); public int CameBack; // rocks taken off the list so far
        // cell 18 bits each way (8,000 km), spot 22, member 6
        public static ulong BackNo(in TakenThing t) => (ulong)(uint)(t.Cx & 0x3FFFF) << 46 | (ulong)(uint)(t.Cz & 0x3FFFF) << 28 | (ulong)(uint)(t.K & 0x3FFFFF) << 6 | (ulong)(uint)(t.Member & 63);
        static bool ComesBack(in TakenThing t) => t.IdHash == BackHash && t.Cx != ByHandCell;
        static void BackTook(in TakenThing t) { if (ComesBack(t) && GE.Survival.Place.TakenThings.InUse) GE.Survival.Place.TakenThings.Take(BackId, BackNo(t), t.X, t.Z); } // not in use (no ground yet): the next look gives it its time
        void BackLook()
        {
            GE.Survival.Place.TakenThings.Use(keepData); if (!dropTaken && Time.time < backNext) return; backNext = Time.time + 2f; // at once when a page has just brought its list
            if (!backOne) backOne = FindAnyObjectByType<GE.Survival.One.OneRig>(); float dayS = backOne && backOne.DaySettings ? GE.Survival.One.DayClock.CycleS(backOne.DaySettings.clock) : 0f; if (dayS <= 0f) return;
            BackLook(dayS);
        }
        public void BackLook(float dayS)
        {
            backFree.Clear();
            foreach (var kv in takenAt)
            {
                var t = kv.Value; if (!ComesBack(t)) continue; ulong no = BackNo(t);
                if (!GE.Survival.Place.TakenThings.TakenAt(BackId, no, out _)) GE.Survival.Place.TakenThings.Take(BackId, no, t.X, t.Z);
                else if (!GE.Survival.Place.TakenThings.IsGone(BackId, no, BackDays, dayS)) backFree.Add(kv.Key);
            }
            var s = backFree.Count > 0 ? KeptStoreNow : null;
            foreach (string key in backFree)
            {
                if (s != null) { var t = takenAt[key]; keptBuf.Clear(); s.BornAt(t.X, t.Z, keptBuf); foreach (var r in keptBuf) if (r.Layer == ItemIds.Layer && r.Is(GE.Survival.Kept.KeptState.Gone) && (r.Kind & 0xFFFFFF) == (uint)t.IdHash) { s.Remove(r.Id); break; } }
                takenAt.Remove(key); Taken.Remove(key); CameBack++;
            }
        }

        void HookKeep()
        {
            var g = T != null ? T.Ground : null; if (g == keepData) { if (Back && g != null) BackLook(); return; }
            UnhookKeep(); keepData = g;
            if (g != null) { g.PageExported += OnPageOut; g.PageImported += OnPageIn; g.Reloading += OnReloading; g.Saving += KeptOnSaving; }
        }
        void UnhookKeep()
        {
            if (keepData != null) { keepData.PageExported -= OnPageOut; keepData.PageImported -= OnPageIn; keepData.Reloading -= OnReloading; keepData.Saving -= KeptOnSaving; }
            keepData = null;
        }

        // the things taken on a page, as floats (null: none)
        public static float[] Encode(IEnumerable<TakenThing> things, Rect page)
        {
            List<float> a = null;
            foreach (var t in things)
            {
                if (t.X < page.xMin || t.X >= page.xMax || t.Z < page.yMin || t.Z >= page.yMax) continue;
                (a ??= new List<float>()).Add(t.Cx); a.Add(t.Cz); a.Add(t.IdHash); a.Add(t.K); a.Add(t.Member); a.Add(t.X); a.Add(t.Z);
            }
            return a?.ToArray();
        }
        public static List<TakenThing> Decode(float[] a)
        {
            var l = new List<TakenThing>(); if (a == null) return l;
            for (int k = 0; k + Per <= a.Length; k += Per)
                l.Add(new TakenThing { Cx = (int)a[k], Cz = (int)a[k + 1], IdHash = (int)a[k + 2], K = (int)a[k + 3], Member = (int)a[k + 4], X = a[k + 5], Z = a[k + 6] });
            return l;
        }

        Rect PageRect(GroundData g, GroundData.Page page, int i0, int j0)
        {
            // the ground's points in world xz (LocalPos is the identity since ONE-WORLD-1 1b; kept for a later floating origin)
            var c = T.WorldPos(new Vector3(g.Origin.x + i0 * g.Cell, 0f, g.Origin.y + j0 * g.Cell));
            return new Rect(c.x, c.z, page.W * g.Cell, page.H * g.Cell);
        }

        void OnPageOut(GroundData.Page page, int i0, int j0)
        {
            if (takenAt.Count == 0) { if (Back) Bare(page); return; }
            var a = Encode(takenAt.Values, PageRect(keepData, page, i0, j0)); if (a == null) { if (Back) Bare(page); return; }
            (page.Extra ??= new Dictionary<string, float[]>())[PageKey] = a; page.Changed = true; KeptOut += a.Length / Per;
        }

        // ROCKS-BACK-1: all that was taken on this page is back: its old list goes, or it would be taken again
        static void Bare(GroundData.Page page) { if (page.Extra != null && page.Extra.Remove(PageKey)) page.Changed = true; }

        void OnPageIn(GroundData.Page page, int i0, int j0)
        {
            if (page.Extra == null || !page.Extra.TryGetValue(PageKey, out var a)) return;
            if (idOfHash.Count == 0 && Table != null) foreach (var r in Table.rows) idOfHash[IdHash(r.id)] = r.id;
            foreach (var t in Decode(a))
            {
                string key = idOfHash.TryGetValue(t.IdHash, out var id) ? KeyOf(t.Cx, t.Cz, id, t.K, t.Member) : $"?{t.IdHash}:{t.Cx}:{t.Cz}:{t.K}.{t.Member}";
                if (takenAt.ContainsKey(key)) continue;
                takenAt[key] = t; Taken.Add(key); KeptIn++; dropTaken = true;
            }
            if (GE.Survival.Kept.KeptWorld.On) KeptPageIn(a, PageRect(keepData, page, i0, j0)); // KEPT-1: nothing with kept.store off
        }

        void OnReloading() { takenAt.Clear(); Taken.Clear(); Reloads++; ClearAll(); KeptReloading(); if (T != null) takenSeed = T.Seed; }

        // ITEMS-TAKEN-1: the taken list belongs to ONE land. A thing's key is its placement cell, kind and number, with no seed in it,
        // so on another seed the same key names another thing: left alone, the list of the old land took things out of the new one (and
        // was written into the new land's pages). Another seed empties it; the same seed made again (a restart, a scale step) keeps it.
        int takenSeed = int.MinValue;
        public void TakenForSeed(int seed)
        {
            if (seed == takenSeed) return;
            bool first = takenSeed == int.MinValue; takenSeed = seed;
            if (!first) { takenAt.Clear(); Taken.Clear(); dropTaken = false; KeptNewSeed(); }
        }

        // things made before their page came in (a load): take away the ones now taken
        void DropTaken()
        {
            dropTaken = false;
            foreach (var h in made.Values)
            {
                if (!h) continue;
                for (int k = h.childCount - 1; k >= 0; k--) { var th = h.GetChild(k).GetComponent<ItemThing>(); if (th && Taken.Contains(th.Key)) { Things--; Destroy(th.gameObject); } }
            }
        }
    }
}
