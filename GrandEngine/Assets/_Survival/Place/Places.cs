using System;
using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Place
{
    /// <summary>One place. Id is the spot's number in its row: with the world's seed and the row's name it is always the same spot, so a save keeps the number, never the position</summary>
    public struct PlaceSpot { public string Row; public int Id; public Vector2 At; public float TurnDeg; } // At: world x, z. TurnDeg: 0 to 360, from the seed

    /// <summary>
    /// The places of this world, for whoever stands things on them. Nothing is worked out until somebody asks.
    ///   Places.Ask()                      once, at the start, by the system whose switch is on
    ///   Places.Ready                      false until the land, the crash and the Watcher stand; then the lists are final. False again from the moment another land is there until that land's places are done; while it is false every call answers as if there were no rows
    ///   Places.Of(row)                    the row's places, in rank order. Fewer than its count when so few fit; never null
    ///   Places.NextSpare(row, him, notNearM, used, out spot)   the next place in rank order that is not in used, not within the row's spacing of one in used, and not within notNearM of him. False: none
    ///   Places.Next(row, ref from, used, him, awayM, apartM, out at)   the same for a caller that keeps positions (Thaw's IThawPlaces.Next has this shape): reads the row's list on from "from" and moves it past the place taken and past every one it looked at before that (those are not offered again until the caller starts from 0). A save may keep "from": the order is the seed's alone (only another tries in the sheet changes it). used: places that stand now, of any row; apartM may ask for more than the row's own spacing, never less. False: none, from is left as it was
    ///   Places.Wanted(row)                how many the row is to have in this world
    ///   Places.BackDays(row)              game days until a taken one is there again, for TakenThings.IsGone(row, (ulong)spot.Id, ...)
    /// used is the caller's: every Id of the row that stands now or has been used. The caller saves it. The same question gets the same answer on every machine.
    /// </summary>
    public static class Places
    {
        static readonly Dictionary<string, Placed> lists = new Dictionary<string, Placed>(); static readonly PlaceSpot[] none = new PlaceSpot[0];
        public static bool Asked { get; private set; } static bool made; static Func<bool> still; public static bool Ready => made && (still == null || still()); public static int Seed { get; private set; }
        public static event Action OnAsk; // the starter that knows the crash world (Place/Shadow)
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { Asked = false; OnAsk = null; Clear(); }

        public static void Ask() { if (Asked) return; Asked = true; OnAsk?.Invoke(); }
        public static void Clear() { lists.Clear(); made = false; still = null; }
        static bool Get(string row, out Placed p) { p = null; return Ready && lists.TryGetValue(row, out p); }
        /// <summary>Works out every row of the table for this world. Called by the starter; a check may call it with its own world</summary>
        /// <param name="stands">asked by Ready: is the world these places are of still the one that stands</param>
        public static void Make(PlaceWorld w, Table t, List<string> faults, Func<bool> stands = null)
        {
            Clear(); Seed = w.Seed; foreach (var r in PlaceRule.All(t, faults)) { var p = w.Place(r, out var why); if (p == null) faults.Add("PLACE-1 " + why); else lists[r.Id] = p; } still = stands; made = true;
        }
        public static IReadOnlyList<PlaceSpot> Of(string row) => Get(row, out var p) ? p.Spots : none;
        public static int Wanted(string row) => Get(row, out var p) ? p.Wanted : 0;
        public static bool Next(string row, ref int from, IReadOnlyList<Vector2> used, Vector2? him, float awayM, float apartM, out Vector2 at) { at = default; return Get(row, out var p) && p.Next(ref from, used, him, awayM, apartM, out at); }
        public static float BackDays(string row) => Get(row, out var p) ? p.Rule.BackDays : 0f;
        public static bool Has(string row) => Get(row, out _);
        public static bool NextSpare(string row, Vector2 him, float notNearM, ICollection<int> used, out PlaceSpot spot) { spot = default; return Get(row, out var p) && p.NextSpare(him, notNearM, used, out spot); }
    }
}
