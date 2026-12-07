using System.Linq;
using UnityEngine;

namespace GrandEngine
{
    // PF-7 item 8: test starts built by code (no save files). Stage 2 = the Lab placed and a small working factory feeding it:
    // a Tap with coal, three linked Ground Shafts, chest (copper bars + gears) -> arm -> Fitter (study pack) -> arm -> Lab,
    // and some packs in the Engineer's pack. Knob dev_start_stage (0 = a normal start) or the F1 menu's "Stage 2" button.
    public static class DevStage
    {
        public static int Pending = -1; // the F1 button: survives the restart's Knobs.Reload
        public static int Built;        // the stage the last Bootstrap.Build made (tests, telemetry)

        public static void Apply()
        {
            int st = Pending >= 0 ? Pending : Knobs.GetI("dev_start_stage", 0);
            Pending = -1; Built = 0;
            if (st == 2) Stage2();
        }

        // the factory block: rows Y..Y+2 (chest, arms, Fitter, Lab) and row Y+3 (the shafts), x X-1..X+10
        static bool BlockFree(int X, int Y)
        {
            for (int x = X - 1; x <= X + 10; x++) for (int y = Y; y <= Y + 3; y++) if (!Grid.Free(new Vector2Int(x, y))) return false;
            return true;
        }
        // a Tap place and a free block whose first shaft is in link range of it (the real map has ore by the ring)
        static bool FindSpot(out Vector2Int tapT, out int X, out int Y)
        {
            foreach (var t in Heat.TapPlaces())
            {
                if (!Grid.Free(t)) continue;
                for (int dy = 0; dy <= 3; dy++) for (int dx = -6; dx <= 6; dx++)
                {
                    int x0 = t.x - 1 + dx, y0 = t.y - 7 - dy;
                    if (new Vector2(x0 + 1 - t.x, y0 + 3 - t.y).magnitude > 7f) continue;
                    if (BlockFree(x0, y0)) { tapT = t; X = x0; Y = y0; return true; }
                }
            }
            tapT = default; X = Y = 0; return false;
        }

        public static void Stage2()
        {
            // what the player would have opened by now: the free unlocks and the Fitter technology
            for (int i = 0; i < 10; i++) Unlocks.BarMade(OreType.CopperBar);
            for (int i = 0; i < 50; i++) Unlocks.BarMade(OreType.IronBar);
            Tech.Done.Add("fitter");
            Unlocks.Refresh();

            var tap = FindSpot(out var tapT, out int X, out int Y) ? Tap.Place(tapT) : null;
            if (tap == null) { Debug.LogError("Stage 2: no Tap place"); return; }
            for (int i = 0; i < 50; i++) tap.Take(OreType.Coal, tapT);

            for (int k = 0; k < 3; k++) GroundShaft.Make(new Vector2Int(X + 1 + 4 * k, Y + 3)); // chained 4 tiles apart, the first in link range of the Tap
            var src = Chest.Make(new Vector2Int(X, Y + 1));
            for (int i = 0; i < 40; i++) { src.Take(OreType.CopperBar, src.origin); src.Take(OreType.Gear, src.origin); }
            Inserter.Make(new Vector2Int(X + 1, Y + 1), 1);
            var fit = Assembler.Make(new Vector2Int(X + 2, Y), 0);
            Inserter.Make(new Vector2Int(X + 5, Y + 1), 1);
            Lab.Make(new Vector2Int(X + 6, Y), 0);
            Unlocks.Built(BKind.Lab); // opens the study pack
            fit.SetRecipe(Assembler.IndexOf(OreType.Plug));

            var en = Engineer.I;
            if (en) for (int i = 0; i < 20; i++) en.Add(OreType.Plug);
            GameState.Stock[(int)BKind.Belt] += 20; GameState.Stock[(int)BKind.Inserter] += 4; GameState.Stock[(int)BKind.Chest] += 2;
            Built = 2;
            Telemetry.Log("dev_stage", "stage", "2");
        }
    }
}
