using UnityEngine;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.Core.LookHealthRows))]

namespace GE.Survival.Core
{
    // TREE-HARM, the health bar at the look-at (the director, 1 Jan: "For harmed tree i think i want health bar").
    // ONE part for every thing on the harm rule: a tree, a stump, later a wall. It picks nothing: whoever answers the look-at (the axe, the
    // fists) says each frame how much health is left in the thing he looks at, from the same line that names it. The HUD draws the bar.
    // A whole thing has no bar, and a thing with nothing left has none. Said again every frame, or it is gone.
    // Co-op: the health is the world's, the same for every player; what he looks at is this screen's own.
    // Switch look.health_bar, OFF: nothing is kept and nothing is drawn.
    public static class LookHealth
    {
        /// <summary>look.health_bar</summary>
        public static bool On;
        static object what; static Vector3 at; static float left, near; static int frame = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() { what = null; frame = -1; }

        /// <summary>He looks at this now. left: health left / full health, 0 to 1. at: where its words stand in the world. nearM: how far from him</summary>
        public static void Say(object thing, Vector3 place, float share, float nearM) { if (On) Say(thing, place, share, nearM, Time.frameCount); }
        /// <summary>The bar of this frame; false: none. Read it after everybody's Update</summary>
        public static bool Now(out Vector3 place, out float share) { place = default; share = 0f; return On && Now(Time.frameCount, out _, out place, out share); }

        // the same with the frame given (the checks). Two things said in one frame: the nearer one
        public static void Say(object thing, Vector3 place, float share, float nearM, int now)
        {
            if (!On || thing == null || float.IsNaN(share) || frame == now && what != null && nearM >= near) return;
            frame = now; what = thing; at = place; left = Mathf.Clamp01(share); near = nearM;
        }
        public static bool Now(int now, out object thing, out Vector3 place, out float share)
        {
            bool shown = On && frame == now && what != null && left > 0f && left < 1f;
            thing = shown ? what : null; place = shown ? at : default; share = shown ? left : 0f; return shown;
        }
    }

    static class LookHealthRows { static void Rows() => SheetRows.SwStatic("look.health_bar", () => LookHealth.On, v => LookHealth.On = v); }
}
