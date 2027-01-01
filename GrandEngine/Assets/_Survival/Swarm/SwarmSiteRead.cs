using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Swarm
{
    // MAP-READ-1: the machines' one map moves to another place without a stop. SetSite throws the map away and the next frame reads every cell of the new
    // one (128 x 128; about 250 to 430 ms in one frame). Here the new map is read beside the old one, a few cells a frame; every machine walks on the old,
    // whole one until the last cell is in, then the map changes in one frame. Each cell is read by the same call as before (CellRead), so the cells are the
    // same. What changes the ground meanwhile (a solid handed over, a hole in the ice, another rule) starts the reading over; his own new trail is put in as it goes.
    public sealed partial class SwarmRig
    {
        bool soonOn; Vector3 soonSite; int soonNext, soonSolids, soonPoint, soonFrame, soonNx, soonNz; bool soonRules; System.Func<float, float, bool> soonBlocked; Vector2 soonO; float soonFc, soonBegan;
        float[] soonHgt; byte[] soonOpen, soonSnow; bool soonWhole; // whole: GridSetup takes these instead of reading
        /// <summary>where the map is going: the place it is being read for, else where it is</summary>
        public Vector3 SiteWanted => soonOn ? soonSite : Site;
        public bool SiteReading => soonOn;
        /// <summary>gates: moves made this way; of the last one: ms of reading in all, the most in one frame, its frames, seconds from start till whole, ms of the frame's change of maps; how often a reading was started over</summary>
        public int SoonMoves { get; private set; } public double SoonMs { get; private set; } public double SoonMost { get; private set; } public int SoonFrames { get; private set; } public float SoonTook { get; private set; } public double SoonSwapMs { get; private set; } public int SoonOvers { get; private set; }

        /// <summary>Ask each frame while the map should be round p: reads a little more of it (settings.siteReadMs). True in the frame the map has become p's. With no map yet there is nothing to walk on meanwhile: then it is set at once, as SetSite does</summary>
        public bool SiteSoon(Vector3 p)
        {
            if (hgt == null || main == null || Host == null || !Host.Ready || Host.Ground == null) { SetSite(p); return true; }
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            int nx = Mathf.Max(8, Mathf.RoundToInt(settings.windowM / settings.flowCellM));
            bool same = soonOn && (soonSite - p).sqrMagnitude < 1e-4f && Time.frameCount - soonFrame <= 1; // a pause in the asking (a raid had the map): what was read may be old
            if (!same || soonNext < 0 || soonSolids != SwarmSolids.Version || soonPoint != point || soonRules != settings.groundRules || soonBlocked != Blocked || soonFc != settings.flowCellM || soonNx != nx)
            {
                if (same) SoonOvers++; else { soonBegan = Time.time; SoonMs = SoonMost = 0; SoonFrames = 0; }
                soonOn = true; soonSite = p; soonNext = 0; soonSolids = SwarmSolids.Version; soonPoint = point; soonRules = settings.groundRules; soonBlocked = Blocked; soonFc = settings.flowCellM; soonNx = soonNz = nx;
                soonO = new Vector2(p.x - nx * soonFc * 0.5f, p.z - nx * soonFc * 0.5f); // as GridSetup lays it
                int n = nx * nx; if (soonHgt == null || soonHgt.Length != n) { soonHgt = new float[n]; soonOpen = new byte[n]; soonSnow = new byte[n]; }
            }
            soonFrame = Time.frameCount; var g = Host.Ground; var gc = GroundCall; var feet = Feet; int all = soonNx * soonNz;
            do { int c = soonNext++; CellRead(g, gc, feet, soonO.x + (c % soonNx + 0.5f) * soonFc, soonO.y + (c / soonNx + 0.5f) * soonFc, out soonOpen[c], out soonHgt[c], out soonSnow[c]); }
            while (soonNext < all && MsSince(t0) < settings.siteReadMs);
            double ms = MsSince(t0); SoonMs += ms; SoonMost = System.Math.Max(SoonMost, ms); SoonFrames++;
            if (soonNext < all) return false;
            t0 = System.Diagnostics.Stopwatch.GetTimestamp(); SetSite(p); soonWhole = true; GridSetup(); soonWhole = false; SoonSwapMs = MsSince(t0); SoonTook = Time.time - soonBegan; SoonMoves++;
            return true;
        }
        /// <summary>the map stays where it is: a reading begun for another place is dropped</summary>
        public void SiteStay() { soonOn = false; }
        // the whole map is in: the new lists take the old one's place (GridSetup, after the lists of this size are made)
        void SoonTake()
        {
            (hgt, soonHgt) = (soonHgt, hgt); (open, soonOpen) = (soonOpen, open); solidsSeen = soonSolids;
            if (settings.groundRules) { if (snowC == null || snowC.Length != open.Length) snowC = new byte[open.Length]; (snowC, soonSnow) = (soonSnow, snowC); SnowCostCells = 0; for (int c = 0; c < snowC.Length; c++) if (snowC[c] != 0) SnowCostCells++; }
            CellsRead();
        }
        // the ground changed under this box (none given: everywhere): a reading that has it starts over
        void SoonOver() { if (soonOn) soonNext = -1; }
        void SoonOver(Vector2 min, Vector2 max) { if (soonOn && max.x >= soonO.x && max.y >= soonO.y && min.x <= soonO.x + soonNx * soonFc && min.y <= soonO.y + soonNz * soonFc) soonNext = -1; }
        // his trail (TrailReread) on the part already read
        void SoonTrail(Vector3 me)
        {
            if (!soonOn || soonNext <= 0 || !soonRules || soonPoint != point) return; var gc = GroundCall; var feet = Feet; int r = Mathf.CeilToInt(settings.trailRereadM / soonFc), cx = Mathf.FloorToInt((me.x - soonO.x) / soonFc), cz = Mathf.FloorToInt((me.z - soonO.y) / soonFc);
            for (int z = Mathf.Max(0, cz - r); z <= Mathf.Min(soonNz - 1, cz + r); z++)
                for (int x = Mathf.Max(0, cx - r); x <= Mathf.Min(soonNx - 1, cx + r); x++) { int c = z * soonNx + x; if (c < soonNext && soonOpen[c] != 0) soonSnow[c] = SnowPrice(SnowLeaves(gc, soonO.x + (x + 0.5f) * soonFc, soonO.y + (z + 0.5f) * soonFc, feet)); }
        }
    }
}
