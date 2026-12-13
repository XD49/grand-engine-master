using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // NIGHT1-FIX-2 (2), the director 12-13: fire never leaves the camp in the hands. With fireStaysPut on (NightScene sets it; off
    // elsewhere, the benches keep their torches), wood in the hands or dragged never catches (WoodFire.HeldNeverCatch); F does not take a
    // burning piece (take, the armful, the drag all go through CanTake), and wood in the hands or dragged that catches (held
    // in a flame, a pole's end pushed in) is let go at once where it is, so it cannot be carried, dragged on or thrown burning.
    // Pushing wood into the fire stays: the dragged end goes in, catches, and the pole is let go there.
    public sealed partial class WoodFireRig
    {
        [Tooltip("NIGHT1-FIX-2: burning wood cannot be taken, carried, dragged or thrown; wood that catches in the hands is let go")] public bool fireStaysPut;

        bool HotRefused(WoodPiece p, out string why)
        {
            why = ""; if (!fireStaysPut || p == null || !p.AnyHot) return false;
            why = $"the {p.Kind} is burning: it stays in the fire"; return true;
        }

        void HotOutOfHands()
        {
            if (W != null) W.HeldNeverCatch = fireStaysPut;
            if (!fireStaysPut) return;
            if (Dragged != null && Dragged.AnyHot) { var k = Dragged.Kind; LetGoDragged(); Say($"the {k} caught: you let it go"); return; }
            for (int i = 0; i < Hands.Count; i++)
                if (Hands[i].AnyHot) { var k = Hands[i].Kind; DropAll(); Say($"the {k} caught: you drop what you hold"); return; }
        }
    }
}
