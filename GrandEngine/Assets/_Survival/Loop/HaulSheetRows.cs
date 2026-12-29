using System.Collections.Generic;
using static GE.Survival.Core.SheetRows;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.Loop.HaulSheetRows))]

namespace GE.Survival.Loop
{
    // HAUL-WEIGHT-1: hauling's rows of the balance sheet (numbers.csv), the SHEET-READER-1 way.
    // The names and their homes are HaulRules.Rows: a new haul number is one line there and one row in numbers.csv.
    static class HaulSheetRows
    {
        static void Rows()
        {
            Where<HaulRules>(HaulRulesLive);
            foreach (var r in HaulRules.Rows) H<HaulRules>(r.Name, r.Get, r.Set);
            Where<GE.Survival.FireScene.ArmfulSettings>(ArmfulLive);
            H<GE.Survival.FireScene.ArmfulSettings>("haul.alone_kg_real", a => a.pieceMaxKgReal, (a, v) => a.pieceMaxKgReal = v); // ONE-WEIGHT-1 ruling 1: read only with haul.one_weight on
            // ONE-WEIGHT-1 (home 12-29), off: every weight as before. On: the pack, the arms, the drag and the sledge weigh volume x density
            // (Inventory CarrySettings, FireScene ArmfulSettings), and the hand rock is drawn small (Items ItemRule.Size). One switch, three homes
            SwStatic("haul.one_weight", () => GE.Survival.FireScene.ArmfulSettings.OneWeight, v => { GE.Survival.FireScene.ArmfulSettings.OneWeight = v; GE.Survival.Inventory.CarrySettings.OneWeight = v; GE.Survival.Items.ItemRule.SmallCobble = v; });
        }

        static IEnumerable<GE.Survival.FireScene.ArmfulSettings> ArmfulLive()
        {
            yield return GE.Survival.FireScene.ArmfulSettings.Live;
        }
        static IEnumerable<HaulRules> HaulRulesLive()
        {
            yield return HaulRules.Live;
        }
    }
}
