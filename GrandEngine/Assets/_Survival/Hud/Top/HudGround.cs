using UnityEngine;

namespace GE.Survival.Hud
{
    // The Lead, 12-24: there is no 'out of breath' sign; the stamina glass by his hands shows on the ground too, whenever his stamina is not full.
    // Empty until the breath is back: the glass is red and has a mark where that is.
    public sealed class HudGround
    {
        Vector3 at, atV;
        bool on, left;

        /// <param name="hips">The middle of his body in the world</param>
        /// <param name="share">Stamina, 0 to 1</param>
        /// <param name="full">What it can be now, 0 to 1 (the cold lowers it)</param>
        /// <param name="tired">Out of breath: he cannot run until 'back' is reached</param>
        public void Tell(HudState s, HudLook look, Camera cam, Vector3 hips, float share, float full, bool tired, float back, float dt)
        {
            if (!look.groundGlass || !cam || share >= full - (on ? 0.002f : 0.01f))
            {
                on = false;
                return;
            }
            if (!on) at = hips;
            if (!on) atV = Vector3.zero;
            on = true;
            if (dt > 0f) at = Vector3.SmoothDamp(at, hips, ref atV, 0.12f, 99f, dt);
            var v = cam.WorldToScreenPoint(at);
            if (v.z < 0.2f) return;
            float perM = Screen.height / (2f * v.z * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad)), px = Screen.height / 1080f;
            float side = look.groundSide * perM;
            // never on the aim mark: there it stands on his other side, and stays until the first side is well clear
            float free = Mathf.Abs(v.x + side - Screen.width * 0.5f);
            left = free < (left ? 110f : 70f) * px;
            s.Climb = share;
            s.ClimbAt = new Vector2(v.x + (left ? -side : side), v.y + look.groundUp * perM);
            s.Tired = tired;
            s.TiredBack = tired ? back : HudState.None;
        }
    }
}
