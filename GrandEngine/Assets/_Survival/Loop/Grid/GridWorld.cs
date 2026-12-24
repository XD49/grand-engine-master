using System;
using GE.Survival.FireScene;
using UnityEngine;

namespace GE.Survival.Loop.Grid
{
    // WALLS-CW-1 (Lead 12-24): the build grid (GridBuild) in the one world, so in the crash world too: walls, floors, stairs, the ammo
    // box, with their approved costs (wall 3 sticks, floor 2) and the crumbling floor, on real land. ONE switch, off by default: ForceOn
    // (a gate), PlayOn (the start line, this Play only) or -buildGrid on the command line. No scene file holds it: it joins the fire
    // rig's object at run time, beside the loop's pack. The playground's start pack (free stones, sticks and full ammo) and its big
    // test slab stay out. The land's rules are GridBuild's own "on real land" numbers.
    [DefaultExecutionOrder(9500)]
    public sealed class GridWorld : MonoBehaviour
    {
        public static bool ForceOn, PlayOn;
        public static bool SwitchedOn => ForceOn || PlayOn || Array.IndexOf(Environment.GetCommandLineArgs(), "-buildGrid") >= 0;
        public static GridBuild Grid { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { Grid = null; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install() { if (SwitchedOn) new GameObject("Build grid in the one world (WALLS-CW-1)").AddComponent<GridWorld>(); }
        void Update()
        {
            var fire = FindAnyObjectByType<WoodFireRig>(); if (!fire || !fire.GetComponent<LoopInventory>()) return;
            Grid = fire.GetComponent<GridBuild>();
            if (!Grid)
            {
                Grid = fire.gameObject.AddComponent<GridBuild>();
                Grid.startStones = Grid.startSticks = Grid.looseStones = Grid.looseSticks = 0; Grid.startAmmo = false; Grid.testSlab = false; Grid.onLand = true; Grid.wallStarts = true; // WALLS-CW-2: no slab here
                if (!Grid.GetComponent<WallsTune>()) Grid.gameObject.AddComponent<WallsTune>();
                Debug.Log("GRID in the one world: on (no start pack)");
            }
            enabled = false;
        }
    }
}
