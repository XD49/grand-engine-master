using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Dig2
{
    // S0-DIG-3: the levelling stake. Driven into the GROUND at the crosshair (never the player's feet: he may stand on snow or a
    // platform); its height is the ground there plus what the wheel nudged. Levelling within its reach flattens to that height.
    [Serializable]
    public struct Stake
    {
        public bool Planted; public Vector2 At; public float Base, Offset;
        public float Target => Base + Offset;
        public static Stake Plant(FineGround f, Vector2 at) => new Stake { Planted = true, At = at, Base = f.GroundHeight(at.x, at.y) };
        public bool Covers(Vector2 p, float reach) => Planted && (p - At).sqrMagnitude <= reach * reach;
        public Stake Nudged(float by, float max) { var s = this; s.Offset = Mathf.Clamp(Offset + by, -max, max); return s; }
    }

    // What the dig scene saves (F5 / F9): the ground option, the sizes, the op log (the ground is made again from it, as a switch
    // does) and the stake. Plain data, JSON.
    [Serializable]
    public sealed class DigSave
    {
        public int Version = 3;
        public GroundOption Option;
        public bool Big;
        public LevelMode Mode;
        public Stake Stake;
        public List<DigOp> Ops = new List<DigOp>();
        public string ToJson() => JsonUtility.ToJson(this);
        public static DigSave FromJson(string s) => JsonUtility.FromJson<DigSave>(s);
    }
}
