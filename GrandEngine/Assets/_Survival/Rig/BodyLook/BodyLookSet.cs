using System;
using UnityEngine;

namespace GE.Survival.Rig
{
    // SUIT-IN-1: every piece a body can be drawn with. Each is its own skinned mesh on the same skeleton; a new balaclava or new goggles
    // is one more row here with its own lasting id. Made by BodyLookTools; loaded only while body.suit is on.
    public sealed class BodyLookSet : ScriptableObject
    {
        public const string ResourceName = "BodyLookSet";
        public enum Slot { Always, BareHead, Head, Eyes, BareHands, Hands, BareFeet, Feet, Lamp } // kept as numbers in the asset: new ones at the end
        public enum Tint { None, Suit, Cap }

        [Serializable]
        public sealed class Piece
        {
            [Tooltip("Lasting id, never changed once saved")] public string id;
            public Slot slot;
            [Tooltip("The model, and the name of the skinned mesh in it")] public GameObject model; public string mesh;
            public Material material;
            [Tooltip("Which of his colours it takes, and where (white = all of it)")] public Tint tint; public Texture2D albedo, mask;
            [Tooltip("The material of the mesh's second part, where it has one (the suit's shoulder pads); takes none of his colours")] public Material second;
            [Tooltip("A lamp: the material of its lens (the mesh's second part), and where its light starts and points, m from the head's joint in his own axes (right, up, ahead)")] public Material lens; public Vector3 beamAt, beamWay;
        }
        public Piece[] pieces = Array.Empty<Piece>();

        /// <summary>Is this piece drawn on a player who looks like that? A worn piece hides the bare part under it</summary>
        public bool Shown(Piece p, PlayerLook look)
        {
            switch (p.slot)
            {
                case Slot.Always: return true;
                case Slot.BareHead: return !Wears(Slot.Head, look.Head);
                case Slot.Head: return p.id == look.Head;
                case Slot.Eyes: return p.id == look.Eyes && Wears(Slot.Head, look.Head);
                case Slot.BareHands: return !Wears(Slot.Hands, look.Hands);
                case Slot.Hands: return p.id == look.Hands;
                case Slot.BareFeet: return !Wears(Slot.Feet, look.Feet);
                case Slot.Feet: return p.id == look.Feet;
                case Slot.Lamp: return p.id == look.Lamp;
                default: return false;
            }
        }
        /// <summary>Only a piece that exists covers him: an id this build does not know leaves that part bare, never missing</summary>
        bool Wears(Slot slot, string id) => Array.Exists(pieces, p => p.slot == slot && p.id == id);
    }
}
