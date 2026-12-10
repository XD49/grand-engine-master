using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.World
{
    // The save holds only what the player changed: the seed (the world grows again from it), the player, the changed cells and
    // the removed things. Binary, gzipped.
    public static class WorldSave
    {
        public const uint Magic = 0x57534547; // "GESW"
        public const int Version = 2; // 2 = CellEdit.Packed (S0-MOVE-3); version 1 saves still load

        public struct Edit { public int Gx, Gz; public CellEdit Value; }
        public sealed class Data
        {
            public int Seed; public float Cell, PieceSize; public Vector3 Player; public float Yaw;
            public readonly List<Edit> Edits = new List<Edit>(); public readonly List<long> Removed = new List<long>();
        }

        public static byte[] ToBytes(Data d)
        {
            using (var mem = new MemoryStream())
            {
                using (var z = new GZipStream(mem, System.IO.Compression.CompressionLevel.Optimal, true))
                using (var w = new BinaryWriter(z))
                {
                    w.Write(Magic); w.Write(Version); w.Write(d.Seed); w.Write(d.Cell); w.Write(d.PieceSize);
                    w.Write(d.Player.x); w.Write(d.Player.y); w.Write(d.Player.z); w.Write(d.Yaw);
                    w.Write(d.Edits.Count);
                    foreach (var e in d.Edits) { w.Write(e.Gx); w.Write(e.Gz); w.Write(e.Value.Ground); w.Write(e.Value.Snow); w.Write(e.Value.Ice); w.Write(e.Value.Packed); }
                    w.Write(d.Removed.Count);
                    foreach (var id in d.Removed) w.Write(id);
                }
                return mem.ToArray();
            }
        }

        public static Data FromBytes(byte[] bytes)
        {
            using (var mem = new MemoryStream(bytes))
            using (var z = new GZipStream(mem, CompressionMode.Decompress))
            using (var r = new BinaryReader(z))
            {
                if (r.ReadUInt32() != Magic) throw new InvalidDataException("not a survival world save");
                int v = r.ReadInt32(); if (v < 1 || v > Version) throw new InvalidDataException($"save version {v}, this build reads {Version}");
                var d = new Data { Seed = r.ReadInt32(), Cell = r.ReadSingle(), PieceSize = r.ReadSingle() };
                d.Player = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()); d.Yaw = r.ReadSingle();
                int n = r.ReadInt32();
                for (int i = 0; i < n; i++) d.Edits.Add(new Edit { Gx = r.ReadInt32(), Gz = r.ReadInt32(), Value = new CellEdit { Ground = r.ReadSingle(), Snow = r.ReadSingle(), Ice = r.ReadSingle(), Packed = v >= 2 ? r.ReadSingle() : 0f } });
                n = r.ReadInt32();
                for (int i = 0; i < n; i++) d.Removed.Add(r.ReadInt64());
                return d;
            }
        }

        public static string PathFor(string slot) => Path.Combine(Application.persistentDataPath, "Survival", (string.IsNullOrEmpty(slot) ? "world" : slot) + ".sav");

        public static int Write(string path, Data d)
        {
            var bytes = ToBytes(d);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var tmp = path + ".tmp"; File.WriteAllBytes(tmp, bytes);
            if (File.Exists(path)) File.Delete(path);
            File.Move(tmp, path);
            return bytes.Length;
        }

        public static bool TryRead(string path, out Data d)
        {
            d = null; if (!File.Exists(path)) return false;
            try { d = FromBytes(File.ReadAllBytes(path)); return true; }
            catch (Exception e) { Debug.LogWarning($"SURV world save {path} unreadable: {e.Message}"); return false; }
        }
    }
}
