using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.One
{
    // S0-SNOW-MERGE: Survival_One's DEBUG save (F5 save, F9 load). Not the real save file: one binary file next to the Dig3 one.
    // The valley is made from its seed, so the save holds only what changed: the ground edits (dug, raised, ice), the whole snow
    // layer (loose + packed, every point), and the player, weather, wind, time scale, the fire and the clock.
    // Not kept: Move's fine footprint marks (0.1 m, they redraw flat until walked again), the Dig swing list, a drift step in flight.
    public static class OneSave
    {
        const int Magic = 0x314E4F53, Version = 1; // "SON1"

        public sealed class Rest
        {
            public Vector3 Player; public float Yaw; public int Weather; public float WindDeg, TimeScale;
            public bool FireLit; public Vector3 FirePos; public float ClockT; public bool ClockPaused;
        }

        // SAVE-SAFE-2 (the Lead 2 Jan): in the Editor only, a check names its own file in GE_DEBUG_SAVE (read on every ask), so Alt+F5/F9 under a
        // check never touch his save; the name is cleared whenever play ends, early stops too. A built game always uses its one file.
        public static string Path { get {
#if UNITY_EDITOR
            string own = System.Environment.GetEnvironmentVariable("GE_DEBUG_SAVE"); if (!string.IsNullOrEmpty(own)) return own;
#endif
            return System.IO.Path.Combine(Application.persistentDataPath, "survival_one_debug.sav"); } }
#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod] static void ForgetOwnSave() { UnityEditor.EditorApplication.playModeStateChanged += m => { if (m == UnityEditor.PlayModeStateChange.ExitingPlayMode || m == UnityEditor.PlayModeStateChange.EnteredEditMode) System.Environment.SetEnvironmentVariable("GE_DEBUG_SAVE", null); }; }
#endif

        // SAVE-SAFE-1 (the Lead 1 Jan): the save is written whole to <file>.tmp beside it and closed; only then does it take the old one's place
        // (File.Replace keeps the old one as <file>.bak; a Move when there is none). A write or a swap that throws leaves the old save as it was
        // and goes on to the caller, which says it was not saved. The bytes are the same as before. A .tmp left by a crash is never read.
        public static void WriteSafe(string path, System.Action<Stream> write)
        {
            string tmp = path + ".tmp";
            using (var f = File.Create(tmp)) { write(f); f.Flush(true); } // on the disk before the swap: 3.4 ms more for 2.4 MB (10.9 against 7.5, most 13.4)
            if (File.Exists(path)) File.Replace(tmp, path, path + ".bak", true); else File.Move(tmp, path);
        }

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
            return r;
        }

        // ---- TERRAIN-1b step 4: the save on a moving window (IWindowSave) ----
        // The window part comes from the host: where it stands on the land, the game time, its pages with the player's changes and
        // what rigs keep on them (snow clocks, prints, frozen wood). The rest as above, its positions as world positions (from the
        // land's start), so the save does not care where the window's zero point was. Returns the pages written.
        const int WorldMagic = 0x31574F53, WorldVersion = 1; // "SOW1"
        public static int WriteWorld(Stream s, IWindowSave host, Rest r)
        {
            using var w = new BinaryWriter(s, System.Text.Encoding.UTF8, true);
            w.Write(WorldMagic); w.Write(WorldVersion);
            int pages = host.WriteWindow(w);
            W(w, host.WorldPos(r.Player)); w.Write(r.Yaw); w.Write(r.Weather); w.Write(r.WindDeg); w.Write(r.TimeScale);
            w.Write(r.FireLit); W(w, host.WorldPos(r.FirePos)); w.Write(r.ClockT); w.Write(r.ClockPaused);
            GE.Survival.Kept.KeptSave.WriteTail(w); // KEPT-1: the things section; kept.store off = not one byte
            SaveParts.WriteTail(w); // PACK-SAVE-1: what he carries and the made things; save.carried off = not one byte
            return pages;
        }
        // the window goes back where it stood (the host moves the world with it); positions come back local to the new zero point
        public static Rest ReadWorld(Stream s, IWindowSave host, out string why)
        {
            using var rd = new BinaryReader(s, System.Text.Encoding.UTF8, true);
            why = "";
            if (rd.ReadInt32() != WorldMagic || rd.ReadInt32() != WorldVersion) { why = "not a world save of this version"; return null; }
            if (!host.ReadWindow(rd, out why)) return null;
            var r = new Rest();
            r.Player = host.LocalPos(V(rd)); r.Yaw = rd.ReadSingle(); r.Weather = rd.ReadInt32(); r.WindDeg = rd.ReadSingle(); r.TimeScale = rd.ReadSingle();
            r.FireLit = rd.ReadBoolean(); r.FirePos = host.LocalPos(V(rd)); r.ClockT = rd.ReadSingle(); r.ClockPaused = rd.ReadBoolean();
            GE.Survival.Kept.KeptSave.ReadTail(rd); // KEPT-1: never throws, never stops a load; kept.store off = nothing read
            SaveParts.ReadTail(rd); // PACK-SAVE-1: never throws, never stops a load; save.carried off = nothing read
            return r;
        }

        static void W(BinaryWriter w, Vector3 v) { w.Write(v.x); w.Write(v.y); w.Write(v.z); }
        static Vector3 V(BinaryReader r) => new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
    }
}
