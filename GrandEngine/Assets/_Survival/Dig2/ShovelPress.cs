using UnityEngine;

namespace GE.Survival.Dig2
{
    // LEVEL-PACK, the shovel rule (pure, EditMode tested). One press of the button = ONE scoop at the aim point; it never scoops
    // again while the button stays down, wherever the crosshair goes. Holding grows that one load from a normal scoop up to
    // CapScoops normal scoops over GrowTime (in Steps steps), always taken from the spot where the press landed. Release = throw
    // (the rig throws at the crosshair). A quick tap = a normal scoop thrown at once.
    // The rig calls Step every frame; Busy = a swing or a throw is still playing (a release during it is remembered).
    public sealed class ShovelPress
    {
        public enum Act { None, Swing, TooFar, Grow, Throw }
        public float Scoop = 1f, CapScoops = 2.5f, GrowTime = 0.8f; public int Steps = 4;
        public Vector2 At { get; private set; }   // where this press's scoop landed (the growth is taken here)
        public bool Latched { get; private set; } // a press is in progress (until its release)
        public int Grown { get; private set; }
        bool wasHold, scooped, released, pending; float heldS;

        // the load the hold has grown to after `step` of Steps steps
        public float TargetAt(int step) => Scoop * (1f + (Mathf.Max(1f, CapScoops) - 1f) * Mathf.Clamp(step, 0, Steps) / Mathf.Max(1, Steps));

        public Act Step(bool hold, bool busy, bool aimOk, float dt, out float target)
        {
            target = 0f;
            bool edge = hold && !wasHold; wasHold = hold;
            if (Latched && !hold) released = true;
            if (!Latched && edge) pending = true; // a press while a swing or throw plays starts once it is done
            if (!hold) pending = false;
            if (busy) return Act.None;
            if (Latched)
            {
                if (released) { Latched = false; released = false; return Act.Throw; }
                if (!scooped) return Act.None;
                heldS += dt;
                int want = Mathf.FloorToInt(Steps * Mathf.Clamp01(heldS / Mathf.Max(1e-3f, GrowTime)) + 1e-4f);
                if (want > Grown) { Grown = want; target = TargetAt(Grown); return Act.Grow; }
                return Act.None;
            }
            if (!pending) return Act.None;
            pending = false; Latched = true; released = false; scooped = false; heldS = 0f; Grown = 0;
            return aimOk ? Act.Swing : Act.TooFar;
        }

        // the press's scoop has landed at `at`; took = it took snow (no snow = nothing to grow)
        public void Moved(Vector2 d) => At += d; // TERRAIN-1b: the window shifted
        public void Struck(Vector2 at, bool took) { At = at; scooped = took; heldS = 0f; }
        public void Reset() { Latched = false; released = false; pending = false; scooped = false; wasHold = false; heldS = 0f; Grown = 0; }
    }
}
