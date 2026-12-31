using System.Collections.Generic;
using GE.Survival.Kept;
using UnityEngine;

namespace GE.Survival.Camp
{
    // TREE-HARM-1 part 1, switch tree.kept (off): the forest trees he has changed, in the store of kept changes (Kept/), one row a tree, by the tree's
    // cell: felled, or how many strokes it has and which side the notch is on. World state: nobody's name is in it, two players' strokes add up in one row.
    // It works only with kept.store on (the rows go into the save with that store). An untouched tree has no row.
    public static class KeptTrees
    {
        public static bool On;
        public const byte PartStrokes = 16; // KeptRow.Parts: the strokes in a tree that still stands (4 bytes)
        public static readonly uint Layer = KeptId.Name("forest tree"), Kind = KeptId.Name("dead tree");
        const float SameM = 0.05f;

        public static ulong Id(Vector2Int cell) => KeptId.Grown(Layer, Kind, cell.x, cell.y, 0);
        static KeptRow Row(KeptStore s, Vector2Int cell, Vector2 at, double now) { var r = s.Touch(Id(cell), Layer, Kind, at.x, 0f, at.y, 1, now); r.AsOf = now; return r; }

        public static void Fell(KeptStore s, Vector2Int cell, Vector2 at, double now) { var r = Row(s, cell, at, now); r.State |= KeptState.Felled | KeptState.Gone; r.Count = 0; r.Parts?.Remove(PartStrokes); r.Turn = 0f; }
        public static void Strokes(KeptStore s, Vector2Int cell, Vector2 at, int strokes, float faceDeg, double now)
        {
            if (strokes <= 0) { Forget(s, cell); return; }
            var old = s.Get(Id(cell)); if (old != null && old.Is(KeptState.Felled)) return; // a felled tree is never harmed back into standing
            if (old != null && old.Paired && old.PartInt(PartStrokes) == strokes && old.Turn == faceDeg) return;
            var r = Row(s, cell, at, now); r.SetPart(PartStrokes, strokes); r.Turn = faceDeg;
        }
        public static void Forget(KeptStore s, Vector2Int cell) => s.Remove(Id(cell));

        /// <summary>The strokes in the tree that stands in this cell at this place; 0 = none, or the row is of a tree that stood elsewhere (another build's land)</summary>
        public static int StrokesIn(KeptStore s, Vector2Int cell, Vector2 at, out float faceDeg)
        {
            faceDeg = 0f; var r = s.Get(Id(cell)); if (r == null || r.Is(KeptState.Felled) || Mathf.Abs(r.BornX - at.x) > SameM || Mathf.Abs(r.BornZ - at.y) > SameM) return 0;
            faceDeg = r.Turn; return r.PartInt(PartStrokes);
        }
        public static bool IsFelled(KeptStore s, Vector2Int cell) { var r = s.Get(Id(cell)); return r != null && r.Is(KeptState.Felled); }
        /// <summary>Every felled tree's cell (worked out from where it stood)</summary>
        public static void Felled(KeptStore s, float cellM, ICollection<Vector2Int> into)
        {
            foreach (var r in s.Rows) if (r.Grown && r.Layer == Layer && r.Is(KeptState.Felled)) into.Add(new Vector2Int(Mathf.FloorToInt(r.BornX / cellM), Mathf.FloorToInt(r.BornZ / cellM)));
        }
        /// <summary>A new game on this land: the trees of the last one are forgotten</summary>
        public static int NewGame(KeptStore s) => s.RemoveLayer(Layer);
    }
}
