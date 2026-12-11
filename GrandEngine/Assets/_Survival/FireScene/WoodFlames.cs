using UnityEngine;
using GE.Survival.Fire;

namespace GE.Survival.FireScene
{
    // FIRE-VIEW-W (Coder 4, 12-12): hands a wood fire's burning segments to its FireView as flame feet (world). A segment belongs
    // to the fire when it burns, is held the same way, and lies within the fire's reach of its middle (the model's own grouping
    // is by gap; this only has to find the same segments again).
    public static class WoodFlames
    {
        public static void FeetOf(WoodFire w, WoodGroup g, FireView v)
        {
            v.OnWood = true; v.Feet.Clear();
            foreach (var p in w.Pieces)
            {
                if (p.Held != g.Held) continue;
                float segLen = p.Len / p.S.Length; var axis = p.B - p.A;
                for (int i = 0; i < p.S.Length; i++)
                {
                    var s = p.S[i]; if (s.S != SegState.Burning) continue;
                    var d = s.At - g.At; if (new Vector2(d.x, d.z).magnitude > g.Radius + 0.3f || Mathf.Abs(d.y) > 1.5f) continue;
                    v.Feet.Add(new FireView.Foot { At = s.At, Axis = axis, Kw = s.Kw, R = WoodFireRig.VisR(p, i), Len = segLen });
                }
            }
        }
    }
}
