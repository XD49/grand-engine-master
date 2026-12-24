using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // VEH-2: its burning wood in the list of heat that machines notice: every burning piece that lies free (not in his hands, not carried, not part of a structure)
    public sealed partial class WoodFireRig : IHeatGiver
    {
        void OnEnable() => HeatSources.Add(this);
        void OnDisable() => HeatSources.Remove(this);
        void IHeatGiver.HotNow(List<IHeatSource> into)
        {
            if (!Ready) return;
            foreach (var p in W.Pieces) if (p != null && p.AnyBurning && !p.Held && !p.Carried && !p.Fixed) into.Add(p);
        }
    }
}
