using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // CRASH-KINDS (12-30): THE LIST OF PLACES THE PATROL READS, one for all crash sites. The builder of a site writes its entries when the site is laid or moved; nobody else writes.
    // It says where a thing CAN burn or be looked into. Whether a fire burns there now is the wood's own answer (the office's signals list later), never this list's.
    // A second site adds entries, not code. Today there is one site, number 0, the player's own.
    public enum PlaceKind { CrashFire, HullFire, Hull, Opening }
    public struct CrashPlaceAt
    {
        public int Site; public PlaceKind Kind; public Vector3 At;
        public string Name; // the row or the part it came from, for the log
        public Vector3 Out; // an opening: the way it faces, flat, 1 long. The rest: zero
    }
    public sealed partial class CrashWatchRig
    {
        /// <summary>every crash site's places; a site's entries stand together: its crash fires in their rows' order, its hull fire, its hulls, its openings</summary>
        public readonly List<CrashPlaceAt> Places = new List<CrashPlaceAt>();
        // the first site's entries, from its own fields: called wherever one of them is set (a lay, the hull's night, a fire moved to open sky, a new start)
        void FillPlaces()
        {
            const int site = 0; Places.RemoveAll(p => p.Site == site);
            for (int i = 0; i < FirePoints.Count; i++) Places.Add(new CrashPlaceAt { Site = site, Kind = PlaceKind.CrashFire, At = FirePoints[i], Name = i < FireNames.Count ? FireNames[i] : "F?" });
            if (HullNightLaid) Places.Add(new CrashPlaceAt { Site = site, Kind = PlaceKind.HullFire, At = HullFireAt, Name = HullPart });
            if (crashRoot && FirePoints.Count > 0) foreach (var mr in crashRoot.GetComponentsInChildren<MeshRenderer>()) if (mr.name == "HULL_Nose" || mr.name == "HULL_Mid" || mr.name == "HULL_Tail") Places.Add(new CrashPlaceAt { Site = site, Kind = PlaceKind.Hull, At = mr.bounds.center, Name = mr.name });
            if (HullNightLaid) Places.Add(new CrashPlaceAt { Site = site, Kind = PlaceKind.Opening, At = HullBodyAt, Name = HullPart, Out = Flat(WakeView).normalized }); // the one opening known today: his own hull's, looked into from the front of his place
        }
        /// <summary>the entry of a kind nearest to a point, any site's; false when there is none</summary>
        public bool PlaceNear(PlaceKind kind, Vector3 to, out CrashPlaceAt at)
        {
            at = default; float bd = float.MaxValue; foreach (var p in Places) { if (p.Kind != kind) continue; float d = Flat(p.At - to).sqrMagnitude; if (d < bd) { bd = d; at = p; } }
            return bd < float.MaxValue;
        }
    }
}
