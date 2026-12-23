using GE.Survival.Inventory;
using GE.Survival.Loop;
using UnityEngine;

namespace GE.Survival.Playground
{
    /// <summary>PLAY-INV-1: hands the game's own numbers (places, stacks, F's reach and hold, weights) to the playground's pack</summary>
    public sealed class PlaygroundPackRefs : ScriptableObject
    {
        public LoopSettings loop;
        public CarrySettings carry;
    }
}
