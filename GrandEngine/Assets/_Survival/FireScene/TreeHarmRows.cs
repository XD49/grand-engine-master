using GE.Survival.Fire;
using static GE.Survival.Core.SheetRows;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.FireScene.TreeHarmRows))]

namespace GE.Survival.FireScene
{
    // TREE-HARM: the switch and the number of the one tree rule (Fire/TreeHarm.cs). NOTHING in play asks the rule yet: the axe, the fists and
    // the haul are joined to it on top of joint-16. Until then on or off the game is today's.
    static class TreeHarmRows
    {
        static void Rows()
        {
            SwStatic("tree.harm", () => TreeHarm.On, v => TreeHarm.On = v);
            Where<TreeHarmSettings>(() => new[] { TreeHarm.S });
            H<TreeHarmSettings>("tree.stroke_harm", s => s.strokeHarm, (s, v) => s.strokeHarm = v);
        }
    }
}
