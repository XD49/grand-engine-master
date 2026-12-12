using System.Collections.Generic;
using System.Text;
using GE.Survival.Core;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // Never-sleeps step 0 (the Lead 12-12): who wakes the wood in the real scene. Hooks the rest rule's wakes and the ground grid's
    // change events; a gate reads a window (counts by reason since the last read) and a piece's last wakes (for a pop).
    public sealed class WakeWatch
    {
        readonly Dictionary<string, int> win = new Dictionary<string, int>();
        readonly Dictionary<WoodPiece, List<string>> recent = new Dictionary<WoodPiece, List<string>>();
        WoodBodies bodies; GroundData ground;
        public float NowMin;          // the caller's clock (scene minutes), stamped on each wake
        public int Total, Cells, Regions; int winTotal;

        public void Attach(WoodBodies b, GroundData g)
        {
            Detach(); bodies = b; ground = g;
            b.Rest.OnWakeWhy = (wb, why) =>
            {
                string c = Cat(why); win[c] = win.TryGetValue(c, out int n) ? n + 1 : 1; Total++; winTotal++;
                if (!recent.TryGetValue(wb.P, out var l)) recent[wb.P] = l = new List<string>();
                l.Add($"{NowMin:0.00} min: {why}"); if (l.Count > 4) l.RemoveAt(0);
            };
            if (g != null) { g.CellChanged += OnCell; g.RegionChanged += OnRegion; }
        }
        public void Detach()
        {
            if (bodies != null) bodies.Rest.OnWakeWhy = null;
            if (ground != null) { ground.CellChanged -= OnCell; ground.RegionChanged -= OnRegion; }
            bodies = null; ground = null;
        }
        void OnCell(int i, int j) { if (ground == null || !ground.InRegionMark) Cells++; }
        void OnRegion(int i0, int j0, int i1, int j1) { Regions++; Cells += (i1 - i0 + 1) * (j1 - j0 + 1); }

        // the reason without numbers or piece names, so wakes group
        static string Cat(string why)
        {
            if (why.StartsWith("the ground under it changed")) return "ground dropped under it (melt / dig / drift)";
            if (why.Contains("under it moved")) return "wood under it moved";
            if (why.StartsWith("it burned thinner")) return "it burned thinner";
            if (why.Contains("under it burned thinner")) return "wood under it burned thinner";
            if (why.Contains("burned away")) return "wood under it burned away";
            if (why.Contains("was taken")) return "wood under it taken";
            return why;
        }
        // counts by reason since the last call, then the ground cells written in the same window
        public string Window()
        {
            var sb = new StringBuilder(); sb.Append($"woken {winTotal}");
            if (winTotal > 0) { sb.Append(": "); bool first = true; foreach (var kv in win) { if (!first) sb.Append(", "); sb.Append($"{kv.Key} x{kv.Value}"); first = false; } }
            sb.Append($" | ground writes {Regions} boxes / {Cells} cells");
            win.Clear(); winTotal = 0; Cells = 0; Regions = 0; return sb.ToString();
        }
        public string Recent(WoodPiece p) => recent.TryGetValue(p, out var l) && l.Count > 0 ? string.Join(" / ", l) : "no wake logged";
        public int AwakeN() { int n = 0; if (bodies != null) foreach (var b in bodies.List) if (b.Awake) n++; return n; }
    }
}
