using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Swarm
{
    // MAP-READ-1: the machines' one map moves to another place without a stop. SetSite throws the map away and the next frame reads every cell of the new
    // one (128 x 128; about 250 to 430 ms in one frame). Here the new map is read beside the old one, a few cells a frame; every machine walks on the old,
    // whole one until the last cell is in, then the map changes in one frame. Each cell is read by the same call as before (CellRead), so the cells are the same.
    // What changes meanwhile is read again, only the cells it touches: the land tells each point, box, slide of its window and page (GroundData's events), the
    // handed-over solids tell their boxes (SwarmSolids.ChangedSince), a hole in the ice its box (ReadGround(min, max)). Only a change without a place (a rule,
    // another land) starts the reading over. What needs the map at once (a raid) finishes the rest in one frame, never more than the whole reading of before.
    public sealed partial class SwarmRig
    {
        bool soonOn, soonRush, soonWhole, soonRules; Vector3 soonSite, soonTarget; int soonNext, soonSolids, soonPoint, soonFrame, soonNx; System.Func<float, float, bool> soonBlocked; Vector2 soonO, soonLand; float soonFc, soonBegan; string soonOver;
        float[] soonHgt; byte[] soonOpen, soonSnow; bool[] soonMark; readonly Queue<int> soonQueue = new Queue<int>(); GroundData soonGround; readonly List<Bounds> soonBoxes = new List<Bounds>();
        /// <summary>where the map is going: the place it is being read for, else where it is</summary>
        public Vector3 SiteWanted => soonOn ? soonSite : Site;
        /// <summary>a new map is being read beside the one they walk on</summary>
        public bool SiteReading => soonOn && !soonRush;
        /// <summary>moves of the map by SiteSoon and SiteFinish, and how the last one went, in words</summary>
        public int SiteMoves { get; private set; } public string SiteNote { get; private set; } = "";
        /// <summary>gates, of the last reading: ms in all, the most in one of its frames, its frames, seconds from start till whole, ms of the change of maps, cells read again because the ground changed</summary>
        public double SoonMs { get; private set; } public double SoonMost { get; private set; } public int SoonFrames { get; private set; } public float SoonTook { get; private set; } public double SoonSwapMs { get; private set; } public int SoonAgain { get; private set; }
        /// <summary>gates, since the start: readings started over from nothing; finished in one frame because a raid needed it; finished in one frame because more cells had changed than the map has; ms of the last such frame</summary>
        public int SoonOvers { get; private set; } public int SoonRushes { get; private set; } public int SoonForced { get; private set; } public double SoonRushMs { get; private set; }

        /// <summary>Ask each frame while the map should be round p: reads a little more of it (settings.siteReadMs). True in the frame the map has become p's; then target is where they go. With no map yet there is nothing to walk on meanwhile: it is set at once, as SetSite does</summary>
        public bool SiteSoon(Vector3 p, Vector3 target)
        {
            if (hgt == null || main == null || Host == null || !Host.Ready || Host.Ground == null) { SetSite(p); Target = target; SiteMoves++; SiteNote = "read whole in one frame: there was no map to walk on meanwhile"; return true; }
            bool same = soonOn && SoonAt(p); string over = !same ? null : Time.frameCount - soonFrame > 1 ? "it was not asked for a while" : SoonUnfit();
            if (!same || over != null) SoonStart(p, over);
            soonTarget = target; soonFrame = Time.frameCount; double ms = SoonRead(settings.siteReadMs); SoonMs += ms; SoonMost = System.Math.Max(SoonMost, ms); SoonFrames++;
            if (SoonLeft > 0)
            {
                if (SoonAgain <= soonOpen.Length) return false;
                SoonForced++; SoonRushMs = SoonRead(double.MaxValue); SoonSwap($", the last {SoonRushMs:0} ms in one frame: more cells had changed meanwhile than the map has"); return true; // the ground changes faster than it is read: never longer than one whole reading
            }
            SoonSwap(""); return true;
        }
        /// <summary>something needs the new map now (a raid): the rest is read in this frame and the map changes. False: nothing was being read</summary>
        public bool SiteFinish()
        {
            if (!SiteReading) return false; if (Host == null || !Host.Ready || Host.Ground == null) { SoonDrop(); return false; }
            var over = SoonUnfit(); if (over != null) SoonStart(soonSite, over); SoonRushes++; SoonRushMs = SoonRead(double.MaxValue); SoonSwap($", the last {SoonRushMs:0} ms in one frame: a raid needed it"); return true;
        }
        /// <summary>the map stays where it is: a reading begun for another place is dropped</summary>
        public void SiteStay() { if (soonOn && !soonRush) SoonDrop(); }

        bool SoonAt(Vector3 p) => (soonSite - p).sqrMagnitude < 1e-8f;
        int SoonLeft => soonOpen.Length - soonNext + soonQueue.Count;
        void SoonStart(Vector3 p, string over)
        {
            if (over != null) { SoonOvers++; Debug.Log($"SWARM map: the reading of the new map is started over after {soonNext} cells: {over}"); } else { soonBegan = Time.time; Who.Clear(); SoonMostWas = ""; SoonMs = SoonMost = 0; SoonFrames = SoonAgain = 0; }
            SoonHook(null); soonQueue.Clear(); soonOn = true; soonRush = false; soonOver = null; soonSite = p; soonNext = 0; soonFrame = Time.frameCount;
            soonSolids = SwarmSolids.Version; soonPoint = point; soonRules = settings.groundRules; soonBlocked = Blocked; soonFc = settings.flowCellM; soonNx = SoonCells;
            soonO = new Vector2(p.x - soonNx * soonFc * 0.5f, p.z - soonNx * soonFc * 0.5f); // as GridSetup lays it
            int n = soonNx * soonNx; if (soonHgt == null || soonHgt.Length != n) soonHgt = new float[n]; if (soonOpen == null || soonOpen.Length != n) soonOpen = new byte[n]; if (soonSnow == null || soonSnow.Length != n) soonSnow = new byte[n];
            if (soonMark == null || soonMark.Length != n) soonMark = new bool[n]; else System.Array.Clear(soonMark, 0, n);
            SoonHook(Host.Ground);
        }
        int SoonCells => Mathf.Max(8, Mathf.RoundToInt(settings.windowM / settings.flowCellM));
        void SoonDrop() { SoonHook(null); soonQueue.Clear(); soonOn = soonRush = false; soonOver = null; }
        // a change without a place: why what was read can't be used. The solids' changes have a place: their cells are read again
        string SoonUnfit()
        {
            if (soonOver != null) return soonOver; if (soonGround != Host.Ground) return "another land"; if (soonPoint != point || soonRules != settings.groundRules) return "another ground rule"; if (soonBlocked != Blocked) return "another closing rule"; if (soonFc != settings.flowCellM || soonNx != SoonCells) return "another size of the map";
            if (soonSolids != SwarmSolids.Version) { if (!SwarmSolids.ChangedSince(soonSolids, soonBoxes)) return "more solids changed than are remembered"; soonSolids = SwarmSolids.Version; foreach (var b in soonBoxes) SoonMark(b.min.x, b.min.z, b.max.x, b.max.z); }
            return null;
        }
        double SoonRead(double ms)
        {
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); var g = Host.Ground; var gc = GroundCall; var feet = Feet; int all = soonOpen.Length;
            int gcs = GateWho ? System.GC.CollectionCount(0) : 0, fresh = 0, again = 0, worstC = -1; double worstMs = 0, at0 = 0;
            while (SoonLeft > 0)
            {
                bool re = soonNext >= all; byte o0 = 0, s0 = 0; float h0 = 0f;
                int c; if (soonNext < all) c = soonNext++; else { c = soonQueue.Dequeue(); soonMark[c] = false; SoonAgain++; if (GateWho) { o0 = soonOpen[c]; s0 = soonSnow[c]; h0 = soonHgt[c]; } }
                CellRead(g, gc, feet, soonO.x + (c % soonNx + 0.5f) * soonFc, soonO.y + (c / soonNx + 0.5f) * soonFc, out soonOpen[c], out soonHgt[c], out soonSnow[c]);
                if (GateWho)
                {
                    double t = MsSince(t0); if (t - at0 > worstMs) { worstMs = t - at0; worstC = c; } at0 = t; if (!re) fresh++;
                    else { again++; var w = WhoRow(whoOf?[c] ?? "?"); w[2]++; bool same = o0 == soonOpen[c] && s0 == soonSnow[c]; if (same && Mathf.Abs(h0 - soonHgt[c]) <= 0.01f) w[3]++; else if (same) w[4]++; }
                }
                if (MsSince(t0) >= ms) break;
            }
            double took = MsSince(t0); if (GateWho && took > SoonMost) SoonMostWas = $"{fresh} cells for the first time and {again} again; the slowest one took {worstMs:0.00} ms (cell {worstC}, open {(worstC >= 0 ? soonOpen[worstC] : 0)}); C#'s memory clean-ups in it {System.GC.CollectionCount(0) - gcs}";
            return took;
        }
        void SoonSwap(string more)
        {
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); var target = soonTarget; SoonDrop(); SetSite(soonSite); soonWhole = true; GridSetup(); soonWhole = false; Target = target; SoonSwapMs = MsSince(t0); SoonTook = Time.time - soonBegan; SiteMoves++;
            SiteNote = $"read in {SoonFrames} frames, {SoonTook:0.0} s, {SoonAgain} cells again as the ground changed{more}; the change of maps {SoonSwapMs:0.0} ms; since the start: started over {SoonOvers}, finished for a raid {SoonRushes}, for too many changes {SoonForced}";
        }
        // SetSite was called for the very place being read (a raid claims the map): the set-up reads only what is left
        bool SoonRushIn()
        {
            if (!soonOn || !soonRush) return false; var over = SoonUnfit(); if (over != null) SoonStart(soonSite, over);
            SoonRushes++; SoonRushMs = SoonRead(double.MaxValue); SoonDrop(); Debug.Log($"SWARM map: a raid claimed the map while it was being read: the last {SoonRushMs:0} ms of it in one frame"); return true;
        }
        // the whole map is in: the new lists take the old one's place (GridSetup, after the lists of this size are made)
        void SoonTake()
        {
            (hgt, soonHgt) = (soonHgt, hgt); (open, soonOpen) = (soonOpen, open); solidsSeen = soonSolids;
            if (settings.groundRules) { if (snowC == null || snowC.Length != open.Length) snowC = new byte[open.Length]; (snowC, soonSnow) = (soonSnow, snowC); SnowCostCells = 0; for (int c = 0; c < snowC.Length; c++) if (snowC[c] != 0) SnowCostCells++; }
            CellsRead();
        }

        // ---- what changes while it is read ----
        void SoonNoPlace(string why) { if (soonOn) soonOver = why; }
        // every cell whose middle lies in this box and that is read already is read again, once, after the rest
        /// <summary>gates only (off: nothing of this runs): who marked cells to be read again, and how many of them had not changed. Per name: marks, cells marked, read again, of these the same (open and price the same, height within 1 cm), by height alone</summary>
        public static bool GateWho; public readonly Dictionary<string, int[]> Who = new Dictionary<string, int[]>(); string[] whoOf; string whoNow;
        /// <summary>gates only: what the frame with the most reading was made of</summary>
        public string SoonMostWas { get; private set; } = "";
        int[] WhoRow(string w) { if (!Who.TryGetValue(w, out var r)) Who[w] = r = new int[5]; return r; }
        static string WhoCalls() { var t = new System.Diagnostics.StackTrace(2, false); string s = ""; int n = 0; for (int i = 0; i < t.FrameCount && n < 3; i++) { var m = t.GetFrame(i).GetMethod(); string c = m?.DeclaringType?.Name; if (c == null || c == "SwarmRig" || c == "GroundData" && m.Name != "Import" || c.StartsWith("Action")) continue; s += (n++ > 0 ? " < " : "") + c + "." + m.Name; } return s; }
        void SoonMark(float x0, float z0, float x1, float z1)
        {
            if (!soonOn) return; if (GateWho) { whoNow = WhoCalls(); if (whoOf == null || whoOf.Length != soonOpen.Length) whoOf = new string[soonOpen.Length]; WhoRow(whoNow)[0]++; }
            int i0 = Mathf.Max(0, Mathf.FloorToInt((x0 - soonO.x) / soonFc)), j0 = Mathf.Max(0, Mathf.FloorToInt((z0 - soonO.y) / soonFc)), i1 = Mathf.Min(soonNx - 1, Mathf.FloorToInt((x1 - soonO.x) / soonFc)), j1 = Mathf.Min(soonNx - 1, Mathf.FloorToInt((z1 - soonO.y) / soonFc));
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) { int c = j * soonNx + i; if (c < soonNext && !soonMark[c]) { soonMark[c] = true; soonQueue.Enqueue(c); if (GateWho) { whoOf[c] = whoNow; WhoRow(whoNow)[1]++; } } }
        }
        void SoonHook(GroundData g)
        {
            if (soonGround != null) { soonGround.CellChanged -= SoonPoint; soonGround.RegionChanged -= SoonBox; soonGround.Shifted -= SoonShifted; soonGround.PageImported -= SoonPage; soonGround.Reloading -= SoonReload; }
            soonGround = g; if (g == null) return; soonLand = g.Origin; g.CellChanged += SoonPoint; g.RegionChanged += SoonBox; g.Shifted += SoonShifted; g.PageImported += SoonPage; g.Reloading += SoonReload;
        }
        void SoonPoint(int i, int j) { if (!soonGround.InRegionMark) SoonBox(i, j, i, j); }
        // a point of the land bears on the heights up to one point's step round it, and a cell asks up to half a body to each side of its middle
        void SoonBox(int i0, int j0, int i1, int j1) { var g = soonGround; float m = g.Cell + 0.5f; SoonMark(g.Origin.x + i0 * g.Cell - m, g.Origin.y + j0 * g.Cell - m, g.Origin.x + i1 * g.Cell + m, g.Origin.y + j1 * g.Cell + m); }
        void SoonPage(GroundData.Page p, int i0, int j0) => SoonBox(i0, j0, i0 + p.W - 1, j0 + p.H - 1);
        void SoonReload() => SoonNoPlace("the land was loaded anew");
        // the land's window slid (it follows him): off it a cell is closed. The cells that came under it or left it are read again, with its edge
        void SoonShifted(int di, int dj)
        {
            var g = soonGround; var a = soonLand; var b = g.Origin; soonLand = b; float m = g.Cell + 0.5f, x0 = Mathf.Max(a.x, b.x) + m, z0 = Mathf.Max(a.y, b.y) + m, x1 = Mathf.Min(a.x, b.x) + g.SizeX - m, z1 = Mathf.Min(a.y, b.y) + g.SizeZ - m; // in both: the same land as before
            for (int c = 0; c < soonNext; c++) { float x = soonO.x + (c % soonNx + 0.5f) * soonFc, z = soonO.y + (c / soonNx + 0.5f) * soonFc; if (x > x0 && x < x1 && z > z0 && z < z1) continue; if (!soonMark[c]) { soonMark[c] = true; soonQueue.Enqueue(c); if (GateWho) { if (whoOf == null || whoOf.Length != soonOpen.Length) whoOf = new string[soonOpen.Length]; whoOf[c] = "the land's window slid"; WhoRow(whoOf[c])[1]++; } } }
        }
    }
}
