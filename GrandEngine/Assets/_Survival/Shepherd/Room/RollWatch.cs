using GE.Survival.Core;
using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.Shepherd.Room
{
    /// <summary>Says when this player's roll began (MoveAct counts them). After MoveAct's own step, so the time is the press's. One line in MoveAct.Dive would take its place: Dodge.Rolled(player, Time.time)</summary>
    public sealed class RollWatch : MonoBehaviour
    {
        public MoveAct Act; public int Player; int was = -1;
        void LateUpdate() { if (!Act) return; if (was >= 0 && Act.Dives > was) Dodge.Rolled(Player, Time.time); was = Act.Dives; }
    }
}
