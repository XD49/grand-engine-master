using GE.Survival.Core;
using GE.Survival.FireScene.Build;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // TERRAIN-1b step 3 (Lead 12-14): the wood, the fire, the hands and the axe on the ground window that follows the player.
    // When the window shifts, the host moves the world's zero point by d (IGroundHost.WorldShifted). Everything this rig placed in
    // the world moves by the same d in the one frame: the fire model's pieces, fires, roofs and pits; the physics bodies and the
    // rest rule's records; the hands' pieces, glides and ghost; the standing trees; the lean-to frames; the night scene's camp,
    // lighthouse and deadfall; the camp marks and every object under the rig's own root. A fixed grid never shifts.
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
            if (shiftHost != null) shiftHost.WorldShifted -= OnWorldShifted;
            shiftHost = h; if (h != null) h.WorldShifted += OnWorldShifted;
        }
        void UnhookShift() { if (shiftHost != null) shiftHost.WorldShifted -= OnWorldShifted; shiftHost = null; UnhookFreeze(); }

        void OnWorldShifted(Vector3 d)
        {
            float t0 = Time.realtimeSinceStartup;
            W?.Shift(d, false); bodies?.Shift(d); if (Hold) Hold.Shift(d);
            CampAt += d; StoreAt += d; BoardAt += d; AimPoint += d; matchAt += d; lastGroove += d; GrooveAt += d;
            if (root) foreach (Transform c in root) c.position += d;
            var axe = GetComponent<WoodAxe>(); if (axe) axe.Shift(d);
            var build = GetComponent<BuildRig>(); if (build) build.Shift(d);
            var night = GetComponent<NightScene>(); if (night) night.Shift(d);
            Thaw(); TreesInWindow(); // the pages that came back: their wood lies again (their bodies are made at the next frame's sync)
            W?.BuildNear(); // once, for the shift, the freeze and the thaw
            Physics.SyncTransforms();
            Shifts++; LastShiftMs = (Time.realtimeSinceStartup - t0) * 1000f + freezeMs; WorstShiftMs = Mathf.Max(WorstShiftMs, LastShiftMs); WorstFreezeMs = Mathf.Max(WorstFreezeMs, freezeMs); freezeMs = 0f;
        }
    }
}
