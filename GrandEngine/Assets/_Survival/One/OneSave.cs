using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.One
{
    // S0-SNOW-MERGE: Survival_One's DEBUG save (F5 save, F9 load). Not the real save file: one binary file next to the Dig3 one.
    // The valley is made from its seed, so the save holds only what changed: the ground edits (dug, raised, ice), the whole snow
    // layer (loose + packed, every point), and the player, weather, wind, time scale, the fire and the clock.
    // PIT-1: the dug 0.1 m patches go at the end (version-numbered; an old save loads with none).
        // Not kept: Move's fine footprint marks (0.1 m, they redraw flat until walked again), the Dig swing list, a drift step in flight.
    public static class OneSave
    {
        const int Magic = 0x314E4F53, Version = 1; // "SON1"

        public sealed class Rest
        {
            public Vector3 Player; public float Yaw; public int Weather; public float WindDeg, TimeScale;
            public bool FireLit; public Vector3 FirePos; public float ClockT; public bool ClockPaused;
        }

        public static string Path => System.IO.Path.Combine(Application.persistentDataPath, "survival_one_debug.sav");

        // a fingerprint of the generated valley: a save only loads onto the same one
        public static int Stamp(GroundData g)
        {
            unchecked
            {
                int h = g.Nx * 73856093 ^ g.Nz * 19349663 ^ Mathf.RoundToInt(g.Cell * 1000f);
                int step = Mathf.Max(1, g.Nx * g.Nz / 997);
                for (int n = 0; n < g.Nx * g.Nz; n += step) h = h * 31 + Mathf.RoundToInt(g.BaseGroundAt(n % g.Nx, n / g.Nx) * 1000f) + Mathf.RoundToInt(g.BaseSnowAt(n % g.Nx, n / g.Nx) * 1000f) * 7;
                return h;
            }
        }

        public static void Write(Stream s, GroundData g, Rest r)
        {
            using var w = new BinaryWriter(s, System.Text.Encoding.UTF8, true);
            w.Write(Magic); w.Write(Version); w.Write(Stamp(g));
            var ground = new List<KeyValuePair<int, CellEdit>>();
            foreach (var kv in g.Edits) if (kv.Value.Ground != 0f || kv.Value.Ice != 0f) ground.Add(kv);
            w.Write(ground.Count);
            foreach (var kv in ground) { w.Write(kv.Key); w.Write(kv.Value.Ground); w.Write(kv.Value.Ice); }
            var loose = g.LooseLayer; var packed = g.PackedLayer; w.Write(loose.Length);
            for (int n = 0; n < loose.Length; n++) { w.Write(loose[n]); w.Write(packed[n]); }
            W(w, r.Player); w.Write(r.Yaw); w.Write(r.Weather); w.Write(r.WindDeg); w.Write(r.TimeScale);
            w.Write(r.FireLit); W(w, r.FirePos); w.Write(r.ClockT); w.Write(r.ClockPaused);
            // PIT-1: the dug patches at the end (an older save simply stops before them and loads with none)
            var pl = g.Detail != null ? g.Detail.Save() : new List<SnowPatches.Saved>();
            w.Write(SnowPatches.SaveVersion); w.Write(pl.Count);
            foreach (var p in pl) { w.Write(p.N); for (int k = 0; k < SnowPatches.Points; k++) w.Write(p.S[k]); }
        }

        // onto the same generated valley: the edits cleared, then the saved ones and the snow put back. Returns null (and why) if the
        // save is for another valley or another version.
        public static Rest Read(Stream s, GroundData g, out string why)
        {
            using var rd = new BinaryReader(s, System.Text.Encoding.UTF8, true);
            why = "";
            if (rd.ReadInt32() != Magic || rd.ReadInt32() != Version) { why = "not a Survival_One save of this version"; return null; }
            if (rd.ReadInt32() != Stamp(g)) { why = "the save is for another valley (seed or size changed)"; return null; }
            g.ClearEdits();
            int ng = rd.ReadInt32();
            for (int k = 0; k < ng; k++)
            {
                int n = rd.ReadInt32(); float dg = rd.ReadSingle(), di = rd.ReadSingle(); int i = n % g.Nx, j = n / g.Nx;
                if (dg != 0f) g.ChangeGround(i, j, dg); if (di != 0f) g.ChangeIce(i, j, di);
            }
            int len = rd.ReadInt32(); if (len != g.LooseLayer.Length) { why = "snow layer size differs"; return null; }
            var loose = g.LooseLayer; var packed = g.PackedLayer;
            for (int n = 0; n < len; n++) { loose[n] = rd.ReadSingle(); packed[n] = rd.ReadSingle(); }
            g.MarkSnowChanged(0, 0, g.Nx - 1, g.Nz - 1);
            var r = new Rest();
            r.Player = V(rd); r.Yaw = rd.ReadSingle(); r.Weather = rd.ReadInt32(); r.WindDeg = rd.ReadSingle(); r.TimeScale = rd.ReadSingle();
            r.FireLit = rd.ReadBoolean(); r.FirePos = V(rd); r.ClockT = rd.ReadSingle(); r.ClockPaused = rd.ReadBoolean();
            var pl = new List<SnowPatches.Saved>(); int pv = 0;
            if (s.CanSeek && s.Length - s.Position >= 8)
            {
                pv = rd.ReadInt32(); int np = rd.ReadInt32();
                for (int k = 0; k < np; k++) { var p = new SnowPatches.Saved { N = rd.ReadInt32(), S = new float[SnowPatches.Points] }; for (int q = 0; q < SnowPatches.Points; q++) p.S[q] = rd.ReadSingle(); pl.Add(p); }
            }
            if (g.Detail != null || pl.Count > 0) g.AttachDetail().Load(pl, pv);
            return r;
        }

        static void W(BinaryWriter w, Vector3 v) { w.Write(v.x); w.Write(v.y); w.Write(v.z); }
        static Vector3 V(BinaryReader r) => new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
    }
}
