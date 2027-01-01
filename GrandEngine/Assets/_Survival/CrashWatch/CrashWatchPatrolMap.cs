using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // PATROL-MAP-1 (enemy.patrol_map_stays, OFF; the Lead 1 January). Every 5 s the patrol counts the wreck's solids, and another number threw the machines' whole map away: 260 ms in one frame as he came home,
    // 105 ms as he left. The number changed because of the wreck's burnt trees that still stand: they are the axe's, and the axe's trees are hidden while the fine ground under them is gone (WoodFireFreeze,
    // TreesInWindow; about 316 m out, back at about 245 m). The map was so read twice at the worst moment: without its ground as he left, and with a part of it as he came back.
    public sealed partial class CrashWatchPatrol
    {
        public static bool MapStays;
        // what the map was read with, each solid and its box; and what is there at this count
        readonly Dictionary<Collider, Bounds> wreckHas = new Dictionary<Collider, Bounds>(), wreckNow = new Dictionary<Collider, Bounds>();
        /// <summary>gates: burnt trees of the wreck that were only hidden at the last count</summary>
        public int TreesOnlyHidden { get; private set; }
        void WreckKnown() { wreckHas.Clear(); foreach (var kv in wreckNow) wreckHas[kv.Key] = kv.Value; }

        /// <summary>a burnt tree that is on the map and is only hidden now is still there. One that was never on the map is not counted: it comes as a new one when it is shown</summary>
        int OnlyHidden(ref Bounds all)
        {
            TreesOnlyHidden = 0; var logs = r.LogsNow; if (!logs) return 0; int n = 0;
            foreach (var s in logs.Snags)
            {
                if (s.S == null || !s.S.Go || s.S.Go.gameObject.activeInHierarchy) continue; bool had = false;
                foreach (var c in s.S.Go.GetComponentsInChildren<Collider>(true)) if (!wreckNow.ContainsKey(c) && wreckHas.TryGetValue(c, out var box)) { wreckNow[c] = box; all.Encapsulate(box); n++; had = true; }
                if (had) TreesOnlyHidden++;
            }
            return n;
        }

        const int ManySolids = 20; readonly List<(Collider c, Bounds box, bool gone)> wreckDiff = new List<(Collider, Bounds, bool)>();
        /// <summary>gates: solids of the wreck that came or went and had only their own boxes read again; ms of the last such frame</summary>
        public int SolidsReread { get; private set; } public double SolidsReadMs { get; private set; }
        /// <summary>A few solids came or went (a burnt tree he felled): only their own boxes are read again. True: this count is dealt with. More than ManySolids (the first count, a new wreck): the whole map, as before. One whose ground is not there now waits until it is: read now, its cells would close</summary>
        bool WreckChanged(Bounds all, bool floors)
        {
            if (WreckOnMap < 0) return false; wreckDiff.Clear();
            foreach (var kv in wreckHas) if (!wreckNow.ContainsKey(kv.Key)) wreckDiff.Add((kv.Key, kv.Value, true));
            foreach (var kv in wreckNow) if (!wreckHas.ContainsKey(kv.Key)) wreckDiff.Add((kv.Key, kv.Value, false));
            if (wreckDiff.Count == 0) return false; if (wreckDiff.Count > ManySolids) { WreckOnMap = -1; return false; }
            var w = System.Diagnostics.Stopwatch.StartNew(); var g = Swarm.Host != null ? Swarm.Host.Ground : null; if (g == null) return true; Physics.SyncTransforms(); float m = Swarm.settings.flowCellM * 0.5f + BodyRoundM + 0.05f; int came = 0, went = 0, opened = 0, shut = 0;
            all.Expand(1f); wreckAll = all; quiet = true; // these cells are not the count by part in the log
            foreach (var (c, box, gone) in wreckDiff)
            {
                if (!g.Contains(box.min.x - m, box.min.z - m) || !g.Contains(box.max.x + m, box.max.z + m)) continue;
                if (gone) { wreckHas.Remove(c); went++; } else { wreckHas[c] = box; came++; }
                Swarm.ReadGround(new Vector2(box.min.x - m, box.min.z - m), new Vector2(box.max.x + m, box.max.z + m), out int o, out int s); opened += o; shut += s;
            }
            quiet = false; if (came + went == 0) return true; WreckOnMap = wreckHas.Count; SolidsReread += came + went; SolidsReadMs = w.Elapsed.TotalMilliseconds;
            Debug.Log($"CW patrol map: {went} solids of the wreck went and {came} came ({WreckOnMap} now): only their own boxes are read again, {opened} cells opened, {shut} closed, {SolidsReadMs:0.0} ms"); if (floors) WreckBoxAgain(wreckAll); return true;
        }

        bool anewOn;
        /// <summary>gates: the map read anew after the ground was back; begun and thrown away because the ground went again</summary>
        public int MapAnews { get; private set; } public int MapAnewsDropped { get; private set; }
        bool AnewGoing => anewOn && Swarm.SiteReading && (Swarm.SiteWanted - Swarm.Site).sqrMagnitude < 1e-4f;
        /// <summary>He was far and is back, the ground lies under the whole map: it is read anew beside the old one, a little each frame (SwarmSiteRead), for the snow and all else that changed. They walk on the old one until it is whole. False: nothing to read, or the ground went again: what was read is thrown away by SiteStay and the old map stays</summary>
        bool MapAnew()
        {
            bool going = AnewGoing; if (!MapStays || !Swarm.LandBack) { if (going) { MapAnewsDropped++; Debug.Log("CW patrol map: the ground went again while the map was read anew: the old map stays"); } anewOn = false; return false; }
            anewOn = true; quiet = true; bool whole = Swarm.SiteSoon(Swarm.Site, Swarm.Target); quiet = false;
            if (whole) { anewOn = false; siteMoves = Swarm.SiteMoves; MapAnews++; Debug.Log("CW patrol map: he is back and so is the ground: the same map read anew; " + Swarm.SiteNote); } // not a move: not counted as one
            return true;
        }
    }
}
