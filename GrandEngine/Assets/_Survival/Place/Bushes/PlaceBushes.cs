using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Loop;
using GE.Survival.One;
using UnityEngine;

[assembly: SheetRowsFrom(typeof(GE.Survival.Place.PlaceBushRows))]

namespace GE.Survival.Place
{
    static class PlaceBushRows { static void Rows() { SheetRows.Where<PlaceBushNumbers>(() => PlaceBushNumbers.All); SheetRows.H<PlaceBushNumbers>("place.bush_near_m", _ => PlaceBushes.NearM, (_, v) => PlaceBushes.NearM = v); } }
    sealed class PlaceBushNumbers { public static readonly PlaceBushNumbers[] All = { new PlaceBushNumbers() }; } // where the sheet finds NearM

    /// <summary>
    /// Stands the bushes where Tables/places.csv puts them, and keeps what he picked in the save. A row of places.csv with the id of a row of bushes.csv is a bush: another kind of bush is two rows, no code.
    /// Loop/LoopBushes makes, tends and picks the bush; this only calls its Put and TakeAway, and carries its picks to and from TakenThings. Only with item.berry_bush on, read as Play starts; off, this object is never made.
    /// </summary>
    public sealed class PlaceBushes : MonoBehaviour
    {
        sealed class Stand { public PlaceSpot Spot; public string Placed; public BerryBush Body; public int NotBefore; }
        public static float NearM = 120f; const float Past = 15f, Edge = 3f; // it goes a little further out than it comes, so it does not flicker at the line
        static PlaceBushes I; readonly List<Stand> all = new List<Stand>(); OneRig one; GroundData ground; bool listed; float nextLook; int quietTo;
        public int Listed => all.Count; public int Standing { get { int n = 0; foreach (var s in all) if (s.Body) n++; return n; } }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Hook() { if (!LoopBushes.On || I) return; Places.Ask(); var go = new GameObject("PLACE-1 bushes"); DontDestroyOnLoad(go); I = go.AddComponent<PlaceBushes>(); }

        void Ground(GroundData g) { if (g == ground) return; if (ground != null) ground.Reloading -= Reload; ground = g; TakenThings.Use(g); if (g != null) g.Reloading += Reload; Reload(); }
        // a load, or another world: what LoopBushes remembers is not this world's. The save's own list says it again below
        void Reload() { if (LoopBushes.I) LoopBushes.I.Picks.Forget(); quietTo = Time.frameCount + 2; }
        void OnDestroy() { if (ground != null) ground.Reloading -= Reload; if (ground != null) TakenThings.Use(null); if (I == this) I = null; }
        void Clear() { foreach (var s in all) LoopBushes.TakeAway(s.Body); all.Clear(); listed = false; }

        void Update()
        {
            if (!one) one = FindAnyObjectByType<OneRig>(); var g = one && one.Valley != null ? one.Valley.Ground : null; if (g != ground) { Clear(); Ground(g); } // before a load reads the pages
            if (g == null || !LoopBushes.On || !LoopBushes.I || !Places.Ready) { if (listed) Clear(); return; }
            if (!listed) { listed = true; foreach (var r in TableReader.Get("bushes").Rows) foreach (var s in Places.Of(r.Id)) all.Add(new Stand { Spot = s, Placed = $"{s.Row}:{s.Id}" }); Debug.Log($"PLACE-1 bushes: {all.Count} by the sheet"); }
            if (Time.frameCount < quietTo || !one.Valley.Player) return; float dayS = DayClock.CycleS(one.DaySettings.clock); bool look = Time.time >= nextLook; if (look) nextLook = Time.time + 0.5f; var p = one.Valley.Player.transform.position;
            foreach (var s in all)
            {
                var at = s.Spot.At; if (look)
                {
                    float d = Vector2.Distance(new Vector2(p.x, p.z), at); bool here = g.Contains(at.x - Edge, at.y - Edge) && g.Contains(at.x + Edge, at.y + Edge);
                    if (s.Body && (!here || d > NearM + Past)) { LoopBushes.TakeAway(s.Body); s.Body = null; }
                    else if (!s.Body && here && d <= NearM) { Tell(s, dayS); s.Body = LoopBushes.Put(s.Spot.Row, new Vector3(at.x, 0f, at.y), s.Spot.TurnDeg, s.Placed, Places.BackDays(s.Spot.Row)); }
                }
                if (!s.Body) continue; bool had = TakenThings.TakenAt(s.Spot.Row, (ulong)s.Spot.Id, out _), gone = Tell(s, dayS); if (had && !gone) s.NotBefore = Time.frameCount + 3; // its days are over: LoopBushes sees it a frame later, that is no new picking
                if (!gone && !s.Body.Full && Time.frameCount >= s.NotBefore) TakenThings.Take(s.Spot.Row, (ulong)s.Spot.Id, at.x, at.y); // he picked it now
            }
        }
        // the saved list to LoopBushes: a bush that comes near again, or stands there after a load, is the picked one
        static bool Tell(Stand s, float dayS)
        {
            ulong id = (ulong)s.Spot.Id; if (!TakenThings.IsGone(s.Spot.Row, id, Places.BackDays(s.Spot.Row), dayS)) return false;
            if ((!s.Body || s.Body.Full) && TakenThings.TakenAt(s.Spot.Row, id, out double t)) LoopBushes.I.Picks.Set(s.Placed, t); return true;
        }
    }
}
