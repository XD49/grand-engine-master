using System;
using System.Collections.Generic;
using System.IO;

namespace GE.Survival.Kept
{
    // KEPT-1 (design section 5, step 0): the save's "things" section. It goes at the END of the world save (SOW1, One/OneSave.cs),
    // after everything today's reader reads: a build without it stops before it, and with the switch off nothing is written, so the
    // file is today's file byte for byte. Layout: magic "KTH1", version, the byte length of the rest, the makers' counters (by maker),
    // the rows (by id; rows that still wait for their pair hold no id and come last, by kind and birth place).
    // Same store in, same bytes out: save, load, save gives the same section.
    public static class KeptSave
    {
        public const int Magic = 0x3148544B, Version = 1; // "KTH1"

        // the two calls One/OneSave.cs makes: WriteTail as WriteWorld's last write, ReadTail after ReadWorld's last read
        public static void WriteTail(BinaryWriter w)
        {
            var s = KeptWorld.Store; if (s == null) return; // the switch is off: not one byte
            if (KeptWorld.MadeOn) KeptWorld.RaiseSaving();
            long at = w.BaseStream.CanSeek ? w.BaseStream.Position : -1;
            Write(w, s); w.Flush();
            if (at >= 0) KeptWorld.BytesWritten += w.BaseStream.Position - at;
        }
        // After today's reader has read the world. NEVER throws and never stops a load: whatever is wrong with the section, the world
        // has loaded as today and the store keeps what the pages' own lists gave it. One line in the log says which case it was.
        // false: no section was read (an older save, a cut or damaged or newer section, or the switch is off).
        public static bool ReadTail(BinaryReader r)
        {
            var s = KeptWorld.Store; if (s == null) return false; // the switch is off: nothing read, nothing said
            string why;
            try
            {
                if (r.BaseStream.CanSeek && r.BaseStream.Position >= r.BaseStream.Length) why = "the save has no things section (made before the store, or with it off)";
                else if (Read(r, s, out why)) { KeptWorld.TailsRead++; UnityEngine.Debug.Log($"KEPT: the save's things section is read: {s.Count} rows"); KeptWorld.RaiseLoaded(); return true; }
                else why ??= "what follows the world is not a things section";
            }
            catch (EndOfStreamException) { why = "the things section is cut short"; }
            catch (Exception e) { why = "the things section is damaged (" + e.GetType().Name + ")"; }
            UnityEngine.Debug.LogWarning("KEPT: " + why + "; the world loaded as before, the store is filled from the pages' own lists");
            return false;
        }

        public static void Write(BinaryWriter w, KeptStore s)
        {
            var body = new MemoryStream();
            using (var b = new BinaryWriter(body, System.Text.Encoding.UTF8, true))
            {
                int n = 0; foreach (var c in s.Counters) n++;
                b.Write(n); foreach (var c in s.Counters) { b.Write(c.Key); b.Write(c.Value); }
                var rows = new List<KeptRow>(s.Rows); rows.Sort(Order);
                b.Write(rows.Count); foreach (var r in rows) Row(b, r);
            }
            w.Write(Magic); w.Write(Version); w.Write((int)body.Length); w.Write(body.GetBuffer(), 0, (int)body.Length);
        }
        static bool Waits(KeptRow r) => KeptId.IsWaiting(r.Id);
        static int Order(KeptRow a, KeptRow b)
        {
            bool wa = Waits(a), wb = Waits(b); if (wa != wb) return wa ? 1 : -1;
            if (!wa) return a.Id.CompareTo(b.Id);
            int c = a.Layer.CompareTo(b.Layer); if (c != 0) return c; c = a.Kind.CompareTo(b.Kind); if (c != 0) return c;
            c = Bits(a.BornX).CompareTo(Bits(b.BornX)); if (c != 0) return c; c = Bits(a.BornZ).CompareTo(Bits(b.BornZ)); if (c != 0) return c;
            c = Bits(a.BornY).CompareTo(Bits(b.BornY)); if (c != 0) return c; return ((ushort)a.State).CompareTo((ushort)b.State);
        }
        static int Bits(float f) => BitConverter.SingleToInt32Bits(f);

        static void Row(BinaryWriter b, KeptRow r)
        {
            b.Write(Waits(r) ? 0UL : r.Id); b.Write(r.Kind);
            if (r.Is(KeptState.Held)) { b.Write(r.Holder); b.Write(r.Slot); b.Write(0); } else { b.Write(r.X); b.Write(r.Y); b.Write(r.Z); b.Write(0); }
            b.Write(r.Turn); b.Write((ushort)r.State); b.Write(r.Count); b.Write(r.AsOf);
            if (r.Grown) { b.Write(r.Layer); b.Write(r.BornX); b.Write(r.BornY); b.Write(r.BornZ); }
            b.Write((byte)(r.Parts?.Count ?? 0));
            if (r.Parts != null) foreach (var p in r.Parts) { b.Write(p.Key); b.Write(p.Value.Length); b.Write(p.Value); }
        }

        // replaces the store's rows; the counters only go up. false and why: not a section of this version (nothing changed; why is
        // null when there is simply no section)
        public static bool Read(BinaryReader r, KeptStore s, out string why)
        {
            why = null;
            if (r.ReadInt32() != Magic) return false;
            int version = r.ReadInt32(), len = r.ReadInt32();
            if (len < 0) { why = "the things section's length is wrong"; return false; }
            if (r.BaseStream.CanSeek && len > r.BaseStream.Length - r.BaseStream.Position) { why = "the things section is cut short"; return false; }
            var body = r.ReadBytes(len); if (body.Length != len) { why = "the things section is cut short"; return false; }
            if (version != Version) { why = $"the things section is version {version}, this build reads {Version}"; return false; }
            var rows = new List<KeptRow>(); var counters = new List<KeyValuePair<int, ulong>>();
            try
            {
                using var b = new BinaryReader(new MemoryStream(body));
                int nc = b.ReadInt32(); for (int k = 0; k < nc; k++) { int m = b.ReadInt32(); counters.Add(new KeyValuePair<int, ulong>(m, b.ReadUInt64())); }
                int n = b.ReadInt32();
                for (int k = 0; k < n; k++)
                {
                    var row = new KeptRow { Id = b.ReadUInt64(), Kind = b.ReadUInt32() };
                    long place = b.BaseStream.Position; b.BaseStream.Position += 16;
                    row.Turn = b.ReadSingle(); row.State = (KeptState)b.ReadUInt16(); row.Count = b.ReadInt32(); row.AsOf = b.ReadDouble();
                    long on = b.BaseStream.Position; b.BaseStream.Position = place;
                    if (row.Is(KeptState.Held)) { row.Holder = b.ReadUInt64(); row.Slot = b.ReadInt32(); } else { row.X = b.ReadSingle(); row.Y = b.ReadSingle(); row.Z = b.ReadSingle(); }
                    b.BaseStream.Position = on;
                    if (row.Grown) { row.Layer = b.ReadUInt32(); row.BornX = b.ReadSingle(); row.BornY = b.ReadSingle(); row.BornZ = b.ReadSingle(); row.FromFile = true; }
                    int np = b.ReadByte();
                    for (int p = 0; p < np; p++) { byte tag = b.ReadByte(); int pl = b.ReadInt32(); if (pl < 0 || pl > b.BaseStream.Length - b.BaseStream.Position) throw new EndOfStreamException(); (row.Parts ??= new SortedDictionary<byte, byte[]>())[tag] = b.ReadBytes(pl); }
                    rows.Add(row);
                }
            }
            catch (EndOfStreamException) { why = "the things section's rows are cut short"; return false; }
            catch (Exception e) when (e is ArgumentException || e is IOException || e is OverflowException || e is OutOfMemoryException) { why = "the things section's rows are damaged"; return false; }
            var ids = new HashSet<ulong>();
            foreach (var row in rows) if (row.Id != 0 && !(row.Grown && KeptId.IsMade(row.Id)) && !ids.Add(row.Id)) { why = "the things section holds an id twice"; return false; }
            s.Clear();
            foreach (var c in counters) s.RaiseCounter(c.Key, c.Value);
            foreach (var row in rows)
            {
                if (row.Grown && (row.Id == 0 || KeptId.IsMade(row.Id))) s.AddWaiting(row);
                else if (row.Id != 0) s.Add(row);
            }
            return true;
        }
    }
}
