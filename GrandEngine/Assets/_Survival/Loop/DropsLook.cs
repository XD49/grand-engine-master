using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Items;
using UnityEngine;

namespace GE.Survival.Loop
{
    // SMALL-DROPS-LOOK-1: the rows drops.* put on the wood and the stones that lie about. At 1, 1, 1 nothing here runs.
    public sealed partial class LoopHaul
    {
        LoopWood look;
        Vector3 dropSet = Vector3.one;
        bool fatWas; // FIRE-FAT-STICKS-1: the switch as the fuel was last set
        static readonly System.Func<string, float> fatK = k => k == "stick" ? DropLook.Stick : k == "twig" ? DropLook.Kindling : 1f;

        void Drops()
        {
            var r = Rules;
            var want = new Vector3(r.fatStick, r.fatKindling, r.fatStone);
            WoodFire.FireKHook = fatK; // FIRE-FAT-STICKS-1: the fire's sticks and kindling follow the same rows (only with fire.fat_sticks on)
            if (want == dropSet) { if (WoodFire.FatSticksOn != fatWas) { fatWas = WoodFire.FatSticksOn; rig.W.FireThickAgain(); } return; }
            dropSet = want;
            if (!look) look = GetComponent<LoopWood>();
            WakeNear(one.Valley.Player.transform.position, 100000f);
            DropLook.Set(want.x, want.y, want.z);
            // the playground's wood rules draw the fat themselves; in the play world, where they are off, it is put on here
            if (WoodFireRig.RadiusHook == Fat) WoodFireRig.RadiusHook = null;
            if (!look && WoodFireRig.RadiusHook == null && (want.x != 1f || want.y != 1f)) WoodFireRig.RadiusHook = Fat;
            // thicker wood rests farther apart; the fire counts the gaps it always counted
            WoodFire.ExtraR = want.x == 1f && want.y == 1f ? null : ExtraR;
            rig.RestAgain(p => p.Kind == "stick" || p.Kind == "twig");
            fatWas = WoodFire.FatSticksOn; rig.W.FireThickAgain(); // FIRE-FAT-STICKS-1: wood lying cold takes the new fuel
            foreach (var t in FindObjectsByType<ItemThing>(FindObjectsInactive.Include, FindObjectsSortMode.None)) ItemShapes.Fit(t);
            Debug.Log($"DROPS: sticks x{want.x:0.00}, kindling x{want.y:0.00}, stones x{want.z:0.00}");
        }
        static float Fat(WoodPiece p) => p.Kind == "stick" ? DropLook.Stick : p.Kind == "twig" ? DropLook.Kindling : 1f;
        float ExtraR(WoodPiece p) => p.R * SizeLook.Wood * (look ? look.FatRadius(p) : Fat(p) - 1f);
        void DropsOff()
        {
            if (WoodFire.ExtraR == ExtraR) WoodFire.ExtraR = null;
            if (WoodFire.FireKHook == fatK) WoodFire.FireKHook = null;
            if (WoodFireRig.RadiusHook == Fat) WoodFireRig.RadiusHook = null;
        }
    }
}
