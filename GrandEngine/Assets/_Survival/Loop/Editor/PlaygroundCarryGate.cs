using GE.Survival.Playground.EditorTools;
using UnityEditor.SceneManagement;

namespace GE.Survival.Loop.EditorTools
{
    // ONE-1 sha 3: the build pad's wood, pack and bench gate, run in Survival_Playground on the one player (PlayerRig).
    //   Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.PlaygroundCarryGate -logFile <log>   (WINDOWED)
    public static partial class LoopTools
    {
        public static void PlaygroundCarryGate() => PilesGate(() => { GateInput.StopToTurn = true; PlaygroundTools.MakeScene(); EditorSceneManager.OpenScene(PlaygroundTools.ScenePath); });
    }
}
