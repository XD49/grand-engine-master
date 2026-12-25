using GE.Survival.FireScene;
using UnityEngine;

namespace GE.Survival.Playground
{
    /// <summary>FOOD-1: what the food camp takes from the project (Resources/PlaygroundFoodRefs)</summary>
    public sealed class PlaygroundFoodRefs : ScriptableObject
    {
        [Tooltip("The look of the real fire")] public FireSceneSettings fire;
    }
}
