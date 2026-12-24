using UnityEngine;

namespace GE.Survival.Loop.BuildPlay
{
    // ONE-1 sha 3: what a playground gives the world's wood rules: a Play copy of the loop's numbers and three piles that fill up
    // again. The build pad (BuildPlayRules) and the playground (PlaygroundWorld) both do; the one gate reads either.
    public interface IPlayPiles
    {
        LoopSettings Asset { get; }
        LoopSettings Copy { get; }
        int Relaid { get; }
        float PileEveryS { get; }
        Vector3 LogPile { get; }
        Vector3 StickPile { get; }
        Vector3 KindlingPile { get; }
    }
}
