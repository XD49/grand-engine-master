using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GE.Survival.Fire
{
    // TREE-HARM: what the WORLD remembers of its trees beside the list of the felled ones (the office's block "felled", Camp/ForestWood.cs):
    // how much of a harmed tree is gone, and the stumps. By the tree's cell in the forest, its lasting name; no player's (two players cut one tree).
    // A tree nobody touched has no line. A felled tree with no stump line has NO stump: an old save, or felled with the switch off.
    // A stump taken out keeps its line, or it would come back.
    // Pure: no scene. ForestWood fills it and hands Write and Read to Core.SaveParts (block "tree_harm", the world's part).
    public sealed class TreeBook
    {
        public const string Key = "tree_harm"; const int Version = 1, Most = 4000000;
        public struct Stump { public float Gone; public bool Out; }
        readonly Dictionary<Vector2Int, float> harmed = new Dictionary<Vector2Int, float>(); readonly Dictionary<Vector2Int, Stump> stumps = new Dictionary<Vector2Int, Stump>();
        public int Harmed => harmed.Count; public int Stumps => stumps.Count;
        public IEnumerable<KeyValuePair<Vector2Int, Stump>> AllStumps => stumps;

        /// <summary>The share of this tree's health that is gone (0: whole)</summary>
        public float Gone(Vector2Int cell) => harmed.TryGetValue(cell, out var g) ? g : 0f;
        /// <summary>After a hit. 0 takes the line away</summary>
        public void Set(Vector2Int cell, float gone) { if (gone > 0f && !stumps.ContainsKey(cell)) harmed[cell] = Mathf.Clamp01(gone); else harmed.Remove(cell); }
        /// <summary>It fell. With a stump it stands there whole</summary>
        public void Fell(Vector2Int cell, bool stump) { harmed.Remove(cell); if (stump && !stumps.ContainsKey(cell)) stumps[cell] = default; }
        /// <summary>A stump stands in this cell, and how much of it is gone</summary>
        public bool StumpIn(Vector2Int cell, out float gone) { bool is_ = stumps.TryGetValue(cell, out var s) && !s.Out; gone = is_ ? s.Gone : 0f; return is_; }
        /// <summary>After a hit on the stump: true = that took it out, for good</summary>
        public bool HarmStump(Vector2Int cell, float gone)
        {
            if (!stumps.TryGetValue(cell, out var s) || s.Out) return false; s.Gone = Mathf.Clamp01(Mathf.Max(s.Gone, gone)); s.Out = TreeHarm.Down(s.Gone); stumps[cell] = s; return s.Out;
        }
        public void Clear() { harmed.Clear(); stumps.Clear(); }

        static List<Vector2Int> Sorted(IEnumerable<Vector2Int> k) { var l = new List<Vector2Int>(k); l.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y)); return l; }
        /// <summary>In the cells' order, so the same world writes the same bytes</summary>
        public void Write(BinaryWriter w)
        {
            w.Write(Version); w.Write(harmed.Count); foreach (var c in Sorted(harmed.Keys)) { w.Write(c.x); w.Write(c.y); w.Write(harmed[c]); }
            w.Write(stumps.Count); foreach (var c in Sorted(stumps.Keys)) { var s = stumps[c]; w.Write(c.x); w.Write(c.y); w.Write(s.Gone); w.Write(s.Out); }
        }
        /// <summary>A new book from a save. It throws on a block it cannot trust; the book in use is not touched</summary>
        public static TreeBook Read(BinaryReader r)
        {
            int v = r.ReadInt32(); if (v != Version) throw new InvalidDataException($"the harmed trees' block is version {v}, this build reads {Version}");
            var b = new TreeBook(); int n = Count(r); for (int i = 0; i < n; i++) { var c = new Vector2Int(r.ReadInt32(), r.ReadInt32()); b.harmed[c] = Share(r); }
            n = Count(r); for (int i = 0; i < n; i++) { var c = new Vector2Int(r.ReadInt32(), r.ReadInt32()); float g = Share(r); b.stumps[c] = new Stump { Gone = g, Out = r.ReadBoolean() }; b.harmed.Remove(c); }
            return b;
        }
        static int Count(BinaryReader r) { int n = r.ReadInt32(); if (n < 0 || n > Most) throw new InvalidDataException($"the harmed trees' block says {n} trees"); return n; }
        static float Share(BinaryReader r) { float g = r.ReadSingle(); if (!(g >= 0f && g <= 1f)) throw new InvalidDataException($"a tree with {g} of its health gone"); return g; }
    }
}
