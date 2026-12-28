using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.Items;
using UnityEngine;

namespace GE.Survival.Loop
{
    // SMALL-DROPS-LOOK-1: the rows drops.* put on the wood and the stones that lie about. At step 0 nothing here runs.
    public sealed partial class LoopHaul
    {
        /// <summary>The step in use: 0 the look he played, 1 fat, 2 fatter</summary>
        public int DropStep { get; private set; }
        LoopWood look;
        Vector3 dropSet = Vector3.one;

        void Drops()
        {
            var r = Rules;
            int step = Mathf.Clamp(Mathf.RoundToInt(r.dropStep), 0, 2);
            var want = step == 0 ? Vector3.one : step == 1 ? new Vector3(r.stick1, r.kindling1, r.stone1) : new Vector3(r.stick2, r.kindling2, r.stone2);
            if (want == dropSet) return;
            dropSet = want;
            DropStep = step;
            if (!look) look = GetComponent<LoopWood>();
            WakeNear(one.Valley.Player.transform.position, 100000f);
            DropLook.Set(want.x, want.y, want.z);
            // thicker wood rests farther apart; the fire counts the gaps it always counted
            WoodFire.ExtraR = step == 0 ? null : ExtraR;
            rig.RestAgain(p => p.Kind == "stick" || p.Kind == "twig");
            foreach (var t in FindObjectsByType<ItemThing>(FindObjectsInactive.Include, FindObjectsSortMode.None)) ItemShapes.Fit(t);
            Debug.Log($"DROPS step {step}: sticks x{want.x:0.00}, kindling x{want.y:0.00}, stones x{want.z:0.00}");
        }
        float ExtraR(WoodPiece p) => look ? p.R * SizeLook.Wood * look.FatRadius(p) : 0f;
        void DropsOff()
        {
            if (WoodFire.ExtraR == ExtraR) WoodFire.ExtraR = null;
        }
    }
}
