using GE.Survival.Fire;
using static GE.Survival.Core.SheetRows;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.FireScene.TreeHarmRows))]

namespace GE.Survival.FireScene
{
    // TREE-HARM: the switches and the numbers of the one tree rule (Fire/TreeHarm.cs).
    static class TreeHarmRows
    {
        static void Rows()
        {
            SwStatic("tree.harm", () => TreeHarm.On, v => TreeHarm.On = v);
            SwStatic("tree.stump", () => TreeHarm.StumpOn, v => TreeHarm.StumpOn = v);
            Where<TreeHarmSettings>(() => new[] { TreeHarm.S });
            H<TreeHarmSettings>("tree.stroke_harm", s => s.strokeHarm, (s, v) => s.strokeHarm = v);
            H<TreeHarmSettings>("tree.stump_high_m", s => s.stumpHighM, (s, v) => s.stumpHighM = v);
            H<TreeHarmSettings>("tree.stump_share", s => s.stumpShare, (s, v) => s.stumpShare = v);
            H<TreeHarmSettings>("tree.stump_digs", s => s.stumpDigs, (s, v) => s.stumpDigs = v);
            H<TreeHarmSettings>("tree.near_fall", s => s.nearFall, (s, v) => s.nearFall = v);
        }
    }
}
