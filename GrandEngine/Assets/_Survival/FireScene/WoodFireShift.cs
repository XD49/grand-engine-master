using GE.Survival.Core;
using GE.Survival.FireScene.Build;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // TERRAIN-1b step 3 (Lead 12-14): the wood, the fire, the hands and the axe on the ground window that follows the player.
    // ONE-WORLD-1 1b: fixed world coordinates, nothing in the world moves at a shift. When the window has taken in its new pages
    // (IGroundHost.WindowMoved) the wood of the pages that came back lies again, standing trees outside the window hide, and the
    // fire model's near-grid is filed once. A fixed grid never shifts.
    public sealed partial class WoodFireRig
    {
        IGroundHost shiftHost;
        public int Shifts { get; private set; }
        public float LastShiftMs { get; private set; }  // the wood's part of the last shift (the freeze included), ms
        public float WorstShiftMs { get; private set; }
        public float WorstFreezeMs { get; private set; }
        float freezeMs;
        void HookShift()
        {
            var h = one ? one.Valley : null; if (h == shiftHost) return;
            if (shiftHost != null) shiftHost.WindowMoved -= OnWindowMoved;
            shiftHost = h; if (h != null) h.WindowMoved += OnWindowMoved;
        }
        void UnhookShift() { if (shiftHost != null) shiftHost.WindowMoved -= OnWindowMoved; shiftHost = null; UnhookFreeze(); }

        void OnWindowMoved()
        {
            float t0 = Time.realtimeSinceStartup;
            Thaw(); TreesInWindow(); // the pages that came back: their wood lies again (their bodies are made at the next frame's sync)
            W?.BuildNear(); // once, for the freeze and the thaw
            Shifts++; LastShiftMs = (Time.realtimeSinceStartup - t0) * 1000f + freezeMs; WorstShiftMs = Mathf.Max(WorstShiftMs, LastShiftMs); WorstFreezeMs = Mathf.Max(WorstFreezeMs, freezeMs); freezeMs = 0f;
        }
    }
}
