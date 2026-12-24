using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Playground
{
    /// <summary>CLIFF-PG-1: Art's cliff pieces (ArtSource/Props/CliffKit/v08_game and v10_far) by name: near, solid shape, far, picture</summary>
    public sealed class CliffKit : ScriptableObject
    {
        [Serializable]
        public sealed class Piece
        {
            public string name;
            public Mesh near;
            public Mesh solid;
            public Mesh far;
            [Tooltip("The rock's picture; empty = the ground's own snow material")] public Material rock;
        }
        public List<Piece> pieces = new List<Piece>();
        public Material farRock;
        public Piece Find(string n) => pieces.Find(p => p.name == n);
    }
}
