using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;

namespace GE.Survival.Terrain
{
    // FOREST-KEEP-1 (the switch land.biomes_kept, off): the finished biome map, its start and the land's tiers kept on this PC's disk beside the river net, so the second start of a seed need not work
    // them out again. The file's key is what the map is made from: the net's own numbers, the wind, every cell of the three rule tables and the build of the code. Change any of them and the old file
    // is never read; the new one takes its place. Its sum is checked too. Only the game's own start asks for it (NetKeep.On): the gates always make the real map.
    public static class LandGeoKeep
    {
        const int Magic = 0x324B4547, KeepFiles = 4; // about 13 MB each
        public static bool On;
        public static string LastSaid { get; private set; } = "";
        public static Task Writing { get; private set; }
        /// <summary>Where the files lie; a gate puts its own folder here and null back</summary>
        public static string GateFolder; public static string Folder => GateFolder ?? NetKeep.Folder;

        static ulong Mix(ulong h, ReadOnlySpan<byte> b) { var w = MemoryMarshal.Cast<byte, ulong>(b); foreach (ulong v in w) { h ^= v; h *= 1099511628211UL; } for (int k = w.Length * 8; k < b.Length; k++) { h ^= b[k]; h *= 1099511628211UL; } return h; }
        static ulong Mix<T>(ulong h, T[] a) where T : struct { h = (h ^ (ulong)(a == null ? -1L : a.Length)) * 1099511628211UL; return a == null ? h : Mix(h, MemoryMarshal.AsBytes(new ReadOnlySpan<T>(a))); }
        /// <summary>Everything the map is made from; null when this build cannot say which code it is (then nothing is kept). The net is read as it was made, before its lakes are filled</summary>
        public static string Key(int seed, ValleyNet net, float seedWindToward)
        {
            string k = NetKeep.Key(seed, net.S), rules = LandGeo.KeyNow(); if (k == null || rules == "") return null;
            ulong h = 1469598103934665603UL; h = Mix(h, net.H); h = Mix(h, net.Water); h = Mix(h, net.Area); h = Mix(h, net.Recv); h = Mix(h, net.Inland8);
            return $"{k}|{net.N}|{net.Pad}|{Bits(net.Cell)}|{Bits(net.StartX)}|{Bits(net.StartZ)}|{h:x16}|{Bits(seedWindToward)}|{rules}";
        }
        static string Bits(float v) => BitConverter.SingleToInt32Bits(v).ToString("x8");
        static string FileOf(int seed, string key) { var k = System.Text.Encoding.UTF8.GetBytes(key); return Path.Combine(Folder, $"geo_{seed}_{NetKeep.Sum(k, k.Length):x16}.bin"); }

        /// <summary>The map of a net: from the disk if this very map is there, else worked out (and written on another thread)</summary>
        public static LandGeo Get(int seed, ValleyNet net, float seedWindToward)
        {
            string key = On && NetKeep.On && !NetKeep.Never && !LandGeo.KeepFacts ? Key(seed, net, seedWindToward) : null; if (key == null) { LastSaid = "not kept"; return new LandGeo(seed, net, seedWindToward); }
            string file = FileOf(seed, key), why = "not on the disk yet"; var sw = System.Diagnostics.Stopwatch.StartNew();
            try { if (File.Exists(file)) { var g = Read(File.ReadAllBytes(file), key, seed, net, out why); if (g != null) { LastSaid = $"read from the disk in {sw.ElapsedMilliseconds} ms"; try { File.SetLastWriteTimeUtc(file, DateTime.UtcNow); } catch (Exception) { } return g; } } }
            catch (Exception e) { why = e.Message; }
            var made = new LandGeo(seed, net, seedWindToward); LastSaid = "made: " + why; if (made.Fault != "") { LastSaid += "; not kept: " + made.Fault; return made; }
            Writing = Task.Run(() => Write(seed, file, key, made)); return made; // nothing changes a finished map, so its bytes are taken on the other thread too
        }
        static void Write(int seed, string file, string key, LandGeo g)
        {
            try
            {
                byte[] d; using (var m = new MemoryStream(g.N * g.N * 9 + 65536)) using (var w = new BinaryWriter(m)) { w.Write(Magic); w.Write(key); g.Put(w); w.Flush(); ulong sum = NetKeep.Sum(m.GetBuffer(), (int)m.Length); w.Write(sum); w.Flush(); d = m.ToArray(); }
                Directory.CreateDirectory(Folder); string part = file + ".part"; File.WriteAllBytes(part, d); if (File.Exists(file)) File.Delete(file); File.Move(part, file);
                // its own old files only: this seed's maps of other rules or other code go, and of the rest the newest few stay
                foreach (var f in Directory.GetFiles(Folder, $"geo_{seed}_*.bin")) if (Path.GetFileName(f) != Path.GetFileName(file)) File.Delete(f);
                var all = new List<FileInfo>(new DirectoryInfo(Folder).GetFiles("geo_*.bin")); all.Sort((a, b) => b.LastWriteTimeUtc.CompareTo(a.LastWriteTimeUtc)); for (int k = KeepFiles; k < all.Count; k++) all[k].Delete();
            }
            catch (Exception e) { Debug.LogWarning("BIOME MAP not kept on the disk: " + e.Message); }
        }
        static LandGeo Read(byte[] d, string key, int seed, ValleyNet net, out string why)
        {
            why = null; if (d.Length < 32 || NetKeep.Sum(d, d.Length - 8) != BitConverter.ToUInt64(d, d.Length - 8)) { why = "its file is broken"; return null; }
            using var r = new BinaryReader(new MemoryStream(d)); if (r.ReadInt32() != Magic || r.ReadString() != key) { why = "its file is another map's"; return null; }
            return new LandGeo(seed, net, r);
        }
    }

    public sealed partial class LandGeo
    {
        /// <summary>This map came from the disk</summary>
        public bool Kept { get; }
        internal void Put(BinaryWriter w)
        {
            w.Write(N); w.Write(Ids.Length); foreach (var id in Ids) w.Write(id); w.Write(WindFromDeg); w.Write(StartCell); w.Write(Start.x); w.Write(Start.y); w.Write(PatchHa); w.Write(PatchMiddle.x); w.Write(PatchMiddle.y); w.Write(StartDeepM); w.Write(StartRoughM); w.Write(StartUpM); w.Write(StartPass);
            NetKeep.Put(w, biome); Tiers.Put(w);
        }
        internal LandGeo(int seed, ValleyNet net, BinaryReader r)
        {
            Fresh(); var sw = System.Diagnostics.Stopwatch.StartNew(); Net = net; N = net.N; Kept = true; if (r.ReadInt32() != N) throw new InvalidDataException("another size");
            Ids = new string[r.ReadInt32()]; for (int k = 0; k < Ids.Length; k++) Ids[k] = r.ReadString(); WindFromDeg = r.ReadSingle(); StartCell = r.ReadInt32(); Start = new Vector2(r.ReadSingle(), r.ReadSingle()); PatchHa = r.ReadSingle(); PatchMiddle = new Vector2(r.ReadSingle(), r.ReadSingle()); StartDeepM = r.ReadSingle(); StartRoughM = r.ReadSingle(); StartUpM = r.ReadSingle(); StartPass = r.ReadInt32();
            biome = NetKeep.Take<byte>(r); if (biome == null || biome.Length != N * N) throw new InvalidDataException("another size"); Tiers = new LandTiers(net, r); Made++; Keep(seed); BuildMs = sw.Elapsed.TotalMilliseconds;
        }
    }

    public sealed partial class LandTiers
    {
        internal void Put(BinaryWriter w) { w.Write(Home); w.Write(Tower); w.Write(SummitCells); NetKeep.Put(w, walk); NetKeep.Put(w, way); NetKeep.Put(w, tier); NetKeep.Put(w, top); }
        internal LandTiers(ValleyNet net, BinaryReader r)
        {
            Net = net; N = net.N; int n2 = N * N; Home = r.ReadInt32(); Tower = r.ReadInt32(); SummitCells = r.ReadInt32(); walk = NetKeep.Take<int>(r); way = NetKeep.Take<byte>(r); tier = NetKeep.Take<byte>(r); top = NetKeep.Take<bool>(r);
            if (walk?.Length != n2 || way?.Length != n2 || tier?.Length != n2 || top?.Length != n2) throw new InvalidDataException("another size");
        }
    }
}
