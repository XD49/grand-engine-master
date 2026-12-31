using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GE.Survival.Core;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Place
{
    /// <summary>
    /// PLACE-4 in play (place.fill, off): the places of places_fill.csv in this world, for whoever lays things there. Main thread, all of it.
    ///   PlaceLand.On                                     is there such a world
    ///   PlaceLand.Laid(kind, area, into)                 what lies there now. False: that ground is not worked out yet, ask again later (it is being worked out from now on); it never waits
    ///   PlaceLand.NextSpare(kind, emptied, him, awayM, out spot)   where an emptied one comes back; changes nothing. NotYet: ask again later. None: it stays empty
    ///   PlaceLand.Take(kind, id) / Keep(spot) / Settle(kind, emptied, spot) / Emptied(kind, into)   what he changed. It is saved with the world by the place's number
    /// The forest leaves out every footprint, laid or spare, from the moment the land is made. The pages round him are made while the world loads, later ones ahead of him on a worker, part by part.
    /// </summary>
    public static class PlaceLand
    {
        public sealed class Numbers { public static readonly Numbers[] All = { new Numbers() }; } // where the sheet finds the row
        public static bool TunedReachesOld = true; const string Key = "places"; public const float AheadM = 700f, SeesM = 200f; // he sees a tree at 140 m, and the forest's tiles reach 54 m further
        public static LandPlaces I { get; private set; } public static bool On => I != null; public static TerrainGen Gen { get; private set; }
        /// <summary>Whoever knows more of the world says it here: see LandPlaces.Never and Busy</summary>
        public static Func<string, Vector2, float, bool> Never; public static Func<Vector2, float, bool> Busy;
        /// <summary>Does everything stand that Never asks about. Until then no call is answered (asked again until yes, then no more)</summary>
        public static Func<bool> Planted; static bool planted; static bool Up => planted || (planted = Planted == null || Planted());
        public static double LoadMs { get; private set; } public static double SlowestPageMs { get; private set; } public static int PagesMade { get; private set; } public static string Said { get; private set; } = "";
        static Func<PlaceFill, Vector2, bool> lost; static Func<string, List<PlaceFill>> make; static Func<float, float, bool> crash, mine; static string sheet; static Rect box; static Vector2 start; static GroundData ground; static bool put, loading; static readonly List<Rect> oldPages = new List<Rect>(); static readonly List<int> need = new List<int>(), asked = new List<int>(); static Task job; static LandPlaces jobFor; static int jobKey; static long jobT0;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { Drop(null); Never = null; Busy = null; Planted = null; Notes.Clear(); }

        /// <summary>The land is made anew. From the land's makers, after the crash's own</summary>
        public static void Drop(TerrainGen g) { var f = g?.Valley?.Forest; if (f != null && mine != null && f.KeepFree == mine) f.KeepFree = crash; Hook(null); I = null; Gen = null; mine = crash = null; loading = false; oldPages.Clear(); asked.Clear(); job = null; planted = false; Said = ""; }
        public static void Make(TerrainGen g, Vector2 middle, Dictionary<string, Func<float, float, bool>> grounds, Func<PlaceFill, Vector2, bool> gone)
        {
            Drop(g); var f = g.Valley?.Forest; if (f == null) return; var t = TableReader.Get("places_fill"); if (t.Refused) { Debug.LogError("PLACE-4: places_fill.csv is refused, no places in this world: " + string.Join("; ", t.Faults)); return; }
            var faults = new List<string>(); int seed = g.Seed; lost = gone; box = LandBiome.Box(g.Valley); start = g.Valley.SpawnM; crash = f.KeepFree; Gen = g;
            make = text => { var no = new List<string>(); var l = PlaceFill.All(TableReader.Parse(TableReader.Spec("places_fill"), text, "places_fill.csv (as the world knows it)"), seed, g, grounds, no); foreach (var x in no) Debug.LogError(x); return l; };
            sheet = LandPlaces.Short(PlaceFill.All(t, seed, g, grounds, faults)); foreach (var x in faults) Debug.LogError(x); if (faults.Count > 0 && sheet.IndexOf('\n') == sheet.Length - 1) { Gen = null; return; }
            Take(new LandPlaces(start, box, new List<string> { sheet }, null, make, lost)); Now(middle); if (Application.isPlaying) PlaceLandRig.Begin();
        }
        static void Take(LandPlaces l)
        {
            I = l; var c = crash; mine = (x, z) => c != null && c(x, z) || l.TreesOff(x, z); var f = Gen.Valley.Forest; f.KeepFree = mine; l.Trunk = (p, m) => Trunk(f, p, m); l.Never = (k, p, m) => Never != null && Never(k, p, m); l.Busy = (p, m) => Busy != null && Busy(p, m);
        }
        const float LongestM = 24f; // no trunk is longer
        static bool Trunk(DeadForest f, Vector2 p, float m)
        {
            foreach (var t in f.Near(p.x, p.y, m + LongestM)) { var d = t.Pos - p; if (d.sqrMagnitude < m * m) return true; if (t.Kind != ForestTreeKind.Fallen) continue; var way = DeadForestView.Tip(t) - t.Pos; float u = Mathf.Clamp01(-Vector2.Dot(d, way) / Mathf.Max(0.01f, way.sqrMagnitude)); if ((d + way * u).sqrMagnitude < m * m) return true; } return false;
        }
        // while the world loads: the nine pages round him, here and now
        static void Now(Vector2 p) { long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); I.Missing(p, LandPlaces.PageM, need); int n = need.Count; foreach (int k in need) I.MakePage(k); LoadMs = Since(t0); Said = $"PLACE-4 seed {Gen.Seed}: {n} pages of places made in {LoadMs:0} ms while the world loads"; Debug.Log(Said); }
        static double Since(long t0) => (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;

        // ---- the calls ----
        static void Want() { foreach (int k in need) if (!asked.Contains(k)) asked.Add(k); }
        public static bool Laid(string kind, Rect area, List<PlaceSpot> into) { if (I == null || !Up) return false; need.Clear(); bool ok = I.Laid(kind, area, into, need); if (!ok) Want(); return ok; }
        public static PlaceAnswer NextSpare(string kind, int emptied, Vector2 him, float awayM, out PlaceSpot spot) { spot = default; if (I == null) return PlaceAnswer.None; if (!Up) return PlaceAnswer.NotYet; need.Clear(); var a = I.NextSpare(kind, emptied, him, awayM, out spot, need); if (a == PlaceAnswer.NotYet) Want(); return a; }
        public static bool Knows(string kind) => I != null && I.Knows(kind); public static Vector2 At(int id) => PlaceFill.Where(id, start);
        static double S => ground != null ? ground.PlayTime : 0.0;
        public static void Take(string kind, int id) => I?.Take(kind, id, S); public static void Keep(PlaceSpot s) => I?.Keep(s, S); public static void Settle(string kind, int emptied, PlaceSpot at) => I?.Settle(kind, emptied, at, S); public static void Emptied(string kind, List<(int Id, double AtS)> into) => I?.Emptied(kind, into);

        // ---- once a frame ----
        internal static void Tick(TerrainOne T)
        {
            if (I == null || T.Gen != Gen) return; if (ground != T.Ground) Hook(T.Ground); if (loading) Old(T); var at = T.Player.transform.position; var p = new Vector2(at.x, at.z);
            if (job != null && job.IsCompleted) { if (job.IsFaulted) Debug.LogError($"PLACE-4: page {jobKey} could not be made: {job.Exception.GetBaseException()}"); else { PagesMade++; SlowestPageMs = Math.Max(SlowestPageMs, Since(jobT0)); } if (!job.IsFaulted) job = null; } // a page that cannot be made is said once, and the worker stops
            I.See(p, SeesM); if (job != null) return; I.Missing(p, AheadM, need); int k = -1; if (need.Count > 0) k = need[0]; else while (asked.Count > 0 && k < 0) { k = asked[0]; asked.RemoveAt(0); if (I.Made(k)) k = -1; }
            if (k < 0) return; var l = jobFor = I; jobKey = k; jobT0 = System.Diagnostics.Stopwatch.GetTimestamp(); job = Task.Run(() => l.MakePage(k));
        }

        /// <summary>A guest's own notes, saved beside the places. In is called after every load, with null when the save has none</summary>
        public static readonly Dictionary<string, (Func<float[]> Out, Action<float[]> In)> Notes = new Dictionary<string, (Func<float[]>, Action<float[]>)>();
        // ---- the save, in the ground's pages: one lump on the first page the save writes, so nothing far from him is lost ----
        static void Hook(GroundData g) { if (ground != null) { ground.PageExported -= Out; ground.PageImported -= In; ground.Reloading -= Reload; } ground = g; if (g != null) { g.PageExported += Out; g.PageImported += In; g.Reloading += Reload; } }
        static void Out(GroundData.Page p, int i0, int j0) { if (!ground.SaveExport) { put = false; return; } if (i0 == 0 && j0 == 0) put = false; if (put || I == null) return; put = true; (p.Extra ??= new Dictionary<string, float[]>())[Key] = I.Save(); foreach (var n in Notes) { var a = n.Value.Out(); if (a != null) p.Extra[Key + "." + n.Key] = a; } p.Changed = true; }
        static void Reload() { loading = true; oldPages.Clear(); }
        static void In(GroundData.Page p, int i0, int j0)
        {
            var o = ground.Origin; float c = ground.Cell; if (loading) oldPages.Add(new Rect(o.x + i0 * c - SeesM, o.y + j0 * c - SeesM, p.W * c + 2f * SeesM, p.H * c + 2f * SeesM));
            if (p.Extra == null || !p.Extra.TryGetValue(Key, out var f)) return; p.Extra.Remove(Key); if (!loading) return;
            var l = LandPlaces.Load(f, sheet, TunedReachesOld, start, box, make, lost, out string say); if (l == null) { Debug.LogError("PLACE-4: the save's places are not read: " + say); return; } loading = false; Loaded(l, new Vector2(o.x + ground.SizeX * 0.5f, o.y + ground.SizeZ * 0.5f), say); foreach (var n in Notes) { p.Extra.TryGetValue(Key + "." + n.Key, out var a); p.Extra.Remove(Key + "." + n.Key); n.Value.In(a); }
        }
        // a save made without the switch: the ground it holds was seen without places
        static void Old(TerrainOne T) { loading = false; var l = new LandPlaces(start, box, new List<string> { "", sheet }, null, make, lost); foreach (var r in oldPages) l.SawWithout(r); var p = T.Player.transform.position; Loaded(l, new Vector2(p.x, p.z), $"it was made without places, {oldPages.Count} pages of it count as seen"); foreach (var n in Notes) n.Value.In(null); }
        static void Loaded(LandPlaces l, Vector2 middle, string say)
        {
            var was = I; bool odd = l.OddTrees || was.OddTrees || l.SheetNow != was.SheetNow; l.PagesFrom(was); asked.Clear(); job = null; Take(l); Now(middle); Said += $"; from a save: {l.Changes} changed places, {l.SeenCells} squares seen, {l.Sheets} sheet(s) known{(say.Length > 0 ? "; " + say : "")}"; Debug.Log(Said); if (odd) Remake?.Invoke(r => l.OtherTrees(was, new Rect(r.xMin - LongestM, r.yMin - LongestM, r.width + 2f * LongestM, r.height + 2f * LongestM)) /* a fallen trunk asks along its whole length */);
        }
        /// <summary>A check only: the world as another sheet would have it, nothing seen or changed yet</summary>
        public static void AsIf(string other, Vector2 middle) => Loaded(new LandPlaces(start, box, new List<string> { other }, null, make, lost), middle, "");
        /// <summary>The drawn trees must be made again: the save's world has others than the one that stood here</summary>
        public static Action<Func<Rect, bool>> Remake;
    }

    [DefaultExecutionOrder(-500)] // before the forest's view and the axe's trees
    public sealed class PlaceLandRig : MonoBehaviour
    {
        static PlaceLandRig I; TerrainOne T; internal static void Begin() { if (!I) I = new GameObject("PLACE-4 places").AddComponent<PlaceLandRig>(); }
        void Update() { if (!T) T = FindAnyObjectByType<TerrainOne>(); if (T && T.Ready && T.Player) PlaceLand.Tick(T); }
    }
}
