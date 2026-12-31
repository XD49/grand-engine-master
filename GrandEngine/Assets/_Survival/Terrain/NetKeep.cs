#if UNITY_5_3_OR_NEWER
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using GE.Survival.World;
using UnityEngine;

namespace GE.Survival.Terrain
{
    // LAND-12K-1 cut 2: the finished river net kept on this PC's disk, so the second start of a seed need not cut the rivers again.
    // The file is one net exactly, every number's own bits. Its key holds the seed, every setting and the build of the code that made it, so a net from
    // other code is never read; its sum is checked, and a broken file is made again. Only the game's own start asks for it (TerrainOne): the gates always
    // make the real net. The first start of a seed on a PC costs what it did.
    public static class NetKeep
    {
        const int Magic = 0x314B4E47, KeepFiles = 4; // about 35 MB each on the 12 km land
        /// <summary>Set by TerrainOne round a start's own land, on the main thread</summary>
        public static bool On;
        public static readonly bool Never = Array.IndexOf(Environment.GetCommandLineArgs(), "-netNotKept") >= 0;
        public static string LastSaid { get; private set; } = "";
        public static Task Writing { get; private set; }
        public static string Folder => Application.isEditor ? Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Library", "GE-net")) : Path.Combine(Application.persistentDataPath, "net");

        static readonly FieldInfo[] Fields = Array.FindAll(typeof(ValleyNetSettings).GetFields(BindingFlags.Public | BindingFlags.Instance), f => f.FieldType == typeof(float) || f.FieldType == typeof(int) || f.FieldType == typeof(bool));
        static void Put(BinaryWriter w, ValleyNetSettings s) { foreach (var f in Fields) { var v = f.GetValue(s); if (v is float a) w.Write(a); else if (v is int b) w.Write(b); else w.Write((bool)v); } }
        static void Take(BinaryReader r, ValleyNetSettings s) { foreach (var f in Fields) f.SetValue(s, f.FieldType == typeof(float) ? r.ReadSingle() : f.FieldType == typeof(int) ? (object)r.ReadInt32() : r.ReadBoolean()); }

        /// <summary>Everything the net is made from; null when this build cannot say which code it is (then nothing is kept)</summary>
        public static string Key(int seed, ValleyNetSettings s)
        {
            Guid a, b; try { a = typeof(ValleyNet).Module.ModuleVersionId; b = typeof(Noise).Module.ModuleVersionId; } catch (Exception) { return null; }
            if (a == Guid.Empty || b == Guid.Empty) return null;
            foreach (var f in typeof(ValleyNetSettings).GetFields(BindingFlags.Public | BindingFlags.Instance)) if (Array.IndexOf(Fields, f) < 0 && f.Name != "giants") return null; // a setting of a kind this does not know
            using var m = new MemoryStream(); using var w = new BinaryWriter(m); Put(w, s); w.Write(s.giants.Count); foreach (var g in s.giants) { w.Write(g.x); w.Write(g.z); w.Write(g.heightM); w.Write(g.radiusM); }
            w.Flush(); return $"{seed}|{a:N}|{b:N}|{Application.unityVersion}|{Convert.ToBase64String(m.ToArray())}";
        }
        internal static ulong Sum(byte[] d, int n) { ulong h = 1469598103934665603UL; int k = 0; for (; k + 8 <= n; k += 8) { h ^= BitConverter.ToUInt64(d, k); h *= 1099511628211UL; } for (; k < n; k++) { h ^= d[k]; h *= 1099511628211UL; } return h; }
        static string FileOf(int seed, string key) { var k = System.Text.Encoding.UTF8.GetBytes(key); return Path.Combine(Folder, $"net_{seed}_{Sum(k, k.Length):x16}.bin"); }

        /// <summary>The net for a seed: from the disk if this very net is there, else made (and written on another thread)</summary>
        public static ValleyNet Get(int seed, ValleyNetSettings s)
        {
            string key = On && !Never ? Key(seed, s) : null; if (key == null) { LastSaid = "made, not kept"; return new ValleyNet(seed, s); }
            string file = FileOf(seed, key); var sw = System.Diagnostics.Stopwatch.StartNew(); string why = "not on the disk yet";
            try
            {
                if (File.Exists(file))
                {
                    var d = File.ReadAllBytes(file); var n = Read(d, key, s, out why);
                    if (n != null) { LastSaid = $"read from the disk in {sw.ElapsedMilliseconds} ms"; n.BuildMs = sw.Elapsed.TotalMilliseconds; try { File.SetLastWriteTimeUtc(file, DateTime.UtcNow); } catch (Exception) { } return n; }
                }
            }
            catch (Exception e) { why = e.Message; }
            var made = new ValleyNet(seed, s); LastSaid = "made: " + why;
            // its bytes now (the valley map changes the heights under its lakes right after this), the disk on another thread
            try { var bytes = Bytes(made, key); Writing = Task.Run(() => Write(file, bytes)); } catch (Exception e) { LastSaid += "; not kept: " + e.Message; }
            return made;
        }

        static void Write(string file, byte[] d)
        {
            try
            {
                Directory.CreateDirectory(Folder); string part = file + ".part"; File.WriteAllBytes(part, d); if (File.Exists(file)) File.Delete(file); File.Move(part, file);
                // its own old files only: the newest few stay
                var all = new List<FileInfo>(new DirectoryInfo(Folder).GetFiles("net_*.bin")); all.Sort((a, b) => b.LastWriteTimeUtc.CompareTo(a.LastWriteTimeUtc)); for (int k = KeepFiles; k < all.Count; k++) all[k].Delete();
            }
            catch (Exception e) { Debug.LogWarning("NET not kept on the disk: " + e.Message); }
        }

        internal static void Put<T>(BinaryWriter w, T[] a) where T : struct { if (a == null) { w.Write(-1); return; } w.Write(a.Length); var b = new byte[Buffer.ByteLength(a)]; Buffer.BlockCopy(a, 0, b, 0, b.Length); w.Write(b); }
        internal static T[] Take<T>(BinaryReader r) where T : struct { int n = r.ReadInt32(); if (n < 0) return null; var a = new T[n]; int len = Buffer.ByteLength(a); var b = r.ReadBytes(len); if (b.Length != len) throw new EndOfStreamException(); Buffer.BlockCopy(b, 0, a, 0, len); return a; }

        public static byte[] Bytes(ValleyNet n, string key)
        {
            using var m = new MemoryStream(n.H.Length * 20 + 65536); using var w = new BinaryWriter(m);
            w.Write(Magic); w.Write(key); n.Put(w, (x, a) => Put(x, a), (x, a) => Put(x, a)); Put(w, n.S); w.Flush(); ulong sum = Sum(m.GetBuffer(), (int)m.Length); w.Write(sum); w.Flush(); return m.ToArray();
        }
        public static ValleyNet Read(byte[] d, string key, ValleyNetSettings s, out string why)
        {
            why = null; if (d.Length < 32 || Sum(d, d.Length - 8) != BitConverter.ToUInt64(d, d.Length - 8)) { why = "its file is broken"; return null; }
            using var r = new BinaryReader(new MemoryStream(d)); if (r.ReadInt32() != Magic || r.ReadString() != key) { why = "its file is another net's"; return null; }
            var n = new ValleyNet(s, r, Take<float>, Take<int>); Take(r, s); return n;
        }
    }

    public sealed partial class ValleyNet
    {
        /// <summary>A finished net's own numbers, for the disk (NetKeep). What is not here is only used while the net is made</summary>
        internal void Put(BinaryWriter w, Action<BinaryWriter, float[]> fs, Action<BinaryWriter, int[]> ns)
        {
            w.Write(N); w.Write(pad); w.Write(Seed); w.Write(UsedSeed); w.Write(Tries); w.Write(Outlet); w.Write(StartX); w.Write(StartZ); w.Write(HasStart); w.Write(StartUneven); w.Write(StartNoPocket);
            w.Write(OutletMoved); w.Write(HomeFilled); w.Write(LakeRaised); w.Write(HomeFilledCells); w.Write(Leaks); w.Write(HomeCheck ?? "");
            fs(w, H); fs(w, Water); fs(w, Area); ns(w, Recv); fs(w, inland);
            w.Write(Junctions.Count); foreach (var j in Junctions) { w.Write(j.X); w.Write(j.Z); w.Write(j.Arms); w.Write(j.Area); w.Write(j.Major); }
            w.Write(Rivers.Count); foreach (var l in Rivers) { w.Write(l.From); w.Write(l.To); fs(w, l.X.ToArray()); fs(w, l.Z.ToArray()); fs(w, l.Area.ToArray()); fs(w, l.H.ToArray()); }
        }
        internal ValleyNet(ValleyNetSettings s, BinaryReader r, Func<BinaryReader, float[]> fs, Func<BinaryReader, int[]> ns)
        {
            S = s; N = r.ReadInt32(); pad = r.ReadInt32(); Cell = (float)(S.worldM / S.cells); if (N != S.cells + 2 * S.pad || pad != S.pad) throw new InvalidDataException("another size");
            Seed = r.ReadInt32(); UsedSeed = r.ReadInt32(); Tries = r.ReadInt32(); Outlet = r.ReadInt32(); StartX = r.ReadSingle(); StartZ = r.ReadSingle(); HasStart = r.ReadBoolean(); StartUneven = r.ReadSingle(); StartNoPocket = r.ReadBoolean();
            OutletMoved = r.ReadSingle(); HomeFilled = r.ReadSingle(); LakeRaised = r.ReadSingle(); HomeFilledCells = r.ReadInt32(); Leaks = r.ReadInt32(); HomeCheck = r.ReadString();
            H = fs(r); Water = fs(r); Area = fs(r); Recv = ns(r); inland = fs(r); if (H.Length != N * N || Water.Length != N * N) throw new InvalidDataException("another size");
            for (int k = r.ReadInt32(); k > 0; k--) Junctions.Add(new Junction { X = r.ReadSingle(), Z = r.ReadSingle(), Arms = r.ReadInt32(), Area = r.ReadSingle(), Major = r.ReadBoolean() });
            for (int k = r.ReadInt32(); k > 0; k--) { var l = new RiverLine { From = r.ReadInt32(), To = r.ReadInt32() }; l.X.AddRange(fs(r)); l.Z.AddRange(fs(r)); l.Area.AddRange(fs(r)); l.H.AddRange(fs(r)); Rivers.Add(l); }
        }
    }
}
#endif
