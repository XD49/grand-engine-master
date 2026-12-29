using System;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // THE ONE BERM (director 12-29): a berm is the ground's own height surface, never a mesh laid on it. So it is solid everywhere, takes tracks and the snow's rules, and machines path over it.
    // One function for every wreck and every later one: it reads its height, width and falloff from a row of Tables/berms.csv.
    //   high_m    the crest over the land;  high_vary  the seed moves it this share up or down
    //   half_m    half the flat crest's width;  falloff_m  from the crest to the land, m (made wider by the caller's steepest-face limit, never narrower)
    //   run_*, gap_*  a berm that runs beside a gouge: how long each stretch is and the gap to the next (0 for one that lies across a hull's front)
    // Row ids: side; ahead; ahead_<piece> for a piece that has its own.
    public static class CrashBerm
    {
        public readonly struct Shape
        {
            public readonly string Id; public readonly float High, Vary, Half, Falloff, RunLo, RunHi, GapLo, GapHi;
            public Shape(TableRow r) { Id = r.Id; High = r.Number("high_m"); Vary = r.Number("high_vary"); Half = r.Number("half_m"); Falloff = r.Number("falloff_m"); RunLo = r.Number("run_lo_m"); RunHi = r.Number("run_hi_m"); GapLo = r.Number("gap_lo_m"); GapHi = r.Number("gap_hi_m"); }
            /// <summary>the crest's height for a seed's roll of 0 to 1</summary>
            public float HighAt(float roll) => High * (1f - Vary + 2f * Vary * roll);
            public float Reach => Half + Falloff;
        }
        /// <summary>the row for a berm of this kind at this piece: the piece's own, else the kind's. False (and said once per cut) when the table has neither</summary>
        public static bool Find(string kind, string piece, out Shape s)
        {
            var t = TableReader.Get("berms"); var r = (piece != null ? t[kind + "_" + piece.ToLowerInvariant()] : null) ?? t[kind]; if (r != null) { s = new Shape(r); return true; }
            s = default; return false;
        }
        /// <summary>the stamp that raises the ground: from a to b, the crest high over the land, falling to it over falloff metres</summary>
        public static LandStamp Stamp(in Shape s, string name, Vector2 a, Vector2 b, float high, float falloff) => new LandStamp { Name = name, Mode = LandStampMode.Add, A = a, B = b, HalfWidth = s.Half, Rim = falloff, Depth = high, DepthB = high };
    }
}
