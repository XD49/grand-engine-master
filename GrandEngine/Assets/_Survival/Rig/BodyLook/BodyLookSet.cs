using System;
using UnityEngine;

namespace GE.Survival.Rig
{
    // SUIT-IN-1: every piece a body can be drawn with. Each is its own skinned mesh on the same skeleton; a new balaclava or new goggles
    // is one more row here with its own lasting id. Made by BodyLookTools; loaded only while body.suit is on.
    public sealed class BodyLookSet : ScriptableObject
    {
        public const string ResourceName = "BodyLookSet";
        public enum Slot { Always, BareHead, Head, Eyes }
        public enum Tint { None, Suit, Cap }

        [Serializable]
        public sealed class Piece
        {
            [Tooltip("Lasting id, never changed once saved")] public string id;
            public Slot slot;
            [Tooltip("The model, and the name of the skinned mesh in it")] public GameObject model; public string mesh;
            public Material material;
            [Tooltip("Which of his colours it takes, and where (white = all of it)")] public Tint tint; public Texture2D albedo, mask;
        }
        public Piece[] pieces = Array.Empty<Piece>();

        /// <summary>Is this piece drawn on a player who looks like that?</summary>
        public static bool Shown(Piece p, PlayerLook look, bool headCovered)
        {
            switch (p.slot)
            {
                case Slot.Always: return true;
                case Slot.BareHead: return !headCovered;
                case Slot.Head: return p.id == look.Head;
                default: return headCovered && p.id == look.Eyes;
            }
        }
        /// <summary>His head is covered only by a piece that exists: an id this build does not know leaves it bare, never missing</summary>
        public bool Covered(PlayerLook look) => Array.Exists(pieces, p => p.slot == Slot.Head && p.id == look.Head);
    }
}
