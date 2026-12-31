using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GE.Survival.Core
{
    // PACK-SAVE-1 (home's order of 31 Dec): what the player carries, wears and holds, and the made things that stand, in the save.
    // Switch save.carried (reports/gate/SWITCHES.md), OFF by default: with it off not one byte is written and nothing is read, the
    // save file is today's file byte for byte.
    // TWO PARTS from the start (the game is co-op later and the host keeps the save): the WORLD part, and a PLAYER part for each
    // player, keyed by a player id. Today there is one player, id 0. No networking is here: only the file's shape.
    // WHERE: one more section at the end of the world save (One/OneSave.cs), behind the store's things section (Kept/KeptSave.cs)
    // and written the same way: magic "SVP1", version, the byte length of the rest. A build that does not know it stops before it;
    // this reader steps over a section it does not know. Inside, every owner has its own BLOCK under a name with its own length:
    // a block this build does not know is stepped over, a block the file does not hold leaves its owner as it stands.
    // A block's reader that throws is said in the log and never stops a load.
    public static class SaveParts
    {
        public const int Magic = 0x31505653, Version = 1; // "SVP1"
        public const byte World = 0, Player = 1;
        public static bool On;
        /// <summary>The player this PC plays: 0 until there is a second one</summary>
        public static int Me;

        public sealed class Block { public byte Part; public string Key; public Action<int, BinaryWriter> Write; public Action<int, BinaryReader> Read; }
        static readonly List<Block> blocks = new List<Block>();
        // counted for the checks (all 0 with the switch off)
        public static long BytesWritten; public static int Written, Read, Skipped, Failed; public static string LastWhy = "";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { blocks.Clear(); BytesWritten = 0; Written = Read = Skipped = Failed = 0; LastWhy = ""; Me = 0; }

        /// <summary>An owner names its block (as its object comes up). The same name again replaces the old one. The names are the file's: small letters, never changed once saved</summary>
        public static void Add(byte part, string key, Action<BinaryWriter> write, Action<BinaryReader> read)
        {
            Remove(key); blocks.Add(new Block { Part = part, Key = key, Write = (_, w) => write(w), Read = (_, r) => read(r) });
        }
        /// <summary>A block of the PLAYERS part: its calls are told WHICH player they write or put back (co-op rule 1 and 2; one player, id 0, today).
        /// A name this build does not know is stepped over, so a later record (his looks) needs no change here</summary>
        public static void AddPlayer(string key, Action<int, BinaryWriter> write, Action<int, BinaryReader> read)
        {
            Remove(key); blocks.Add(new Block { Part = Player, Key = key, Write = write, Read = read });
        }
        public static void Remove(string key) => blocks.RemoveAll(b => b.Key == key);
        public static bool Has(string key) => blocks.Exists(b => b.Key == key);

        // the call One/OneSave.cs makes as WriteWorld's last write
        public static void WriteTail(BinaryWriter w)
        {
            if (!On) return; // the switch is off: not one byte
            var body = new MemoryStream();
            using (var b = new BinaryWriter(body, System.Text.Encoding.UTF8, true))
            {
                b.Write(2); // the parts: the world, then each player (one today)
                PartOut(b, World, 0); PartOut(b, Player, Me);
            }
            w.Write(Magic); w.Write(Version); w.Write((int)body.Length); w.Write(body.GetBuffer(), 0, (int)body.Length); w.Flush();
            BytesWritten += 12 + body.Length;
        }
        static void PartOut(BinaryWriter b, byte part, int player)
        {
            var mine = blocks.FindAll(x => x.Part == part); mine.Sort((x, y) => string.CompareOrdinal(x.Key, y.Key));
            var done = new List<(string key, byte[] bytes)>();
            foreach (var k in mine)
            {
                try
                {
                    var one = new MemoryStream();
                    using (var o = new BinaryWriter(one, System.Text.Encoding.UTF8, true)) k.Write(player, o);
                    done.Add((k.Key, one.ToArray())); Written++;
                }
                catch (Exception e) { Failed++; LastWhy = $"the block '{k.Key}' was not written ({e.GetType().Name}: {e.Message})"; Debug.LogWarning("SAVE: " + LastWhy); }
            }
            b.Write(part); b.Write(player); b.Write(done.Count);
            foreach (var d in done) { b.Write(d.key); b.Write(d.bytes.Length); b.Write(d.bytes); }
        }

        // the call One/OneSave.cs makes after ReadWorld's last read (and after the store's own). NEVER throws and never stops a load.
        // false: no section of this kind was read (an older save, the switch off, or a damaged section: said in the log)
        public static bool ReadTail(BinaryReader r)
        {
            if (!On) return false; // the switch is off: nothing read, nothing said
            try
            {
                var s = r.BaseStream; if (!s.CanSeek) { LastWhy = "the save's stream cannot be stepped through"; return false; }
                // sections follow each other, each "magic, version, length": step over the ones that are not this one
                while (s.Length - s.Position >= 12)
                {
                    int magic = r.ReadInt32(), version = r.ReadInt32(), len = r.ReadInt32();
                    if (len < 0 || len > s.Length - s.Position) { LastWhy = "a section at the save's end has a wrong length"; break; }
                    if (magic != Magic) { s.Position += len; continue; }
                    var body = r.ReadBytes(len);
                    if (version != Version) { LastWhy = $"the carried section is version {version}, this build reads {Version}"; break; }
                    Body(body); Debug.Log($"SAVE: the carried section is read: {Read} blocks put back, {Skipped} not known here, {Failed} failed"); return true;
                }
                if (LastWhy == "") LastWhy = "the save has no carried section (made before it, or with save.carried off)";
            }
            catch (Exception e) { LastWhy = "the carried section is damaged (" + e.GetType().Name + ")"; }
            Debug.Log("SAVE: " + LastWhy + "; what he carries stays as it is");
            return false;
        }
        static void Body(byte[] body)
        {
            using var b = new BinaryReader(new MemoryStream(body));
            int parts = b.ReadInt32();
            for (int p = 0; p < parts; p++)
            {
                byte part = b.ReadByte(); int player = b.ReadInt32(), n = b.ReadInt32();
                for (int k = 0; k < n; k++)
                {
                    string key = b.ReadString(); int len = b.ReadInt32(); var bytes = b.ReadBytes(len);
                    if (part == Player && player != Me) { Skipped++; continue; } // another player's: kept by the host one day, not this PC's to wear
                    var owner = blocks.Find(x => x.Key == key && x.Part == part);
                    if (owner == null) { Skipped++; continue; }
                    try { using var one = new BinaryReader(new MemoryStream(bytes)); owner.Read(player, one); Read++; }
                    catch (Exception e) { Failed++; LastWhy = $"the block '{key}' was not put back ({e.GetType().Name}: {e.Message})"; Debug.LogWarning("SAVE: " + LastWhy); }
                }
            }
        }
    }
}
