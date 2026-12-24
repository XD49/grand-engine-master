using UnityEngine;

namespace GE.Survival.AnimMix
{
    // B37: the view is his alone on a climb, so W may be held up the face with the view turned right round. On the top the same held key would mean "back over the edge": he went down again at once.
    // A key held since the climb does not take him back over: he stands till it is let go or he turns. Also after the body's own climb, with and without the gear
    public sealed partial class FreeClimber
    {
        readonly object topKeyWho = new object();
        bool topKey, wasUp;
        Vector3 upFrom, upInto, topKeyDir;
        /// <summary>He stands on the top because the key held since the climb would take him back over the edge</summary>
        public bool TopKeyHeld => topKey;
        // he has come up at least this far, m
        const float TopKeyRise = 0.5f;

        void TopKeyStep()
        {
            bool up = Now != Mode.Off || Mix.Climbing || Mix.ClimbExiting;
            if (up)
            {
                if (!wasUp)
                {
                    upFrom = Player.transform.position;
                    upInto = Vector3.zero;
                }
                if (Now != Mode.Off) upInto = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                wasUp = true;
                TopKeyEnd();
                return;
            }
            var key = Held();
            if (wasUp)
            {
                wasUp = false;
                var went = MixClimber.Flat(Player.transform.position - upFrom);
                // the body's own climb: the way in is the way he went
                if (upInto == Vector3.zero && went.magnitude > 0.2f) upInto = went.normalized;
                var by = HeldByView();
                bool rose = Player.transform.position.y > upFrom.y + TopKeyRise;
                if (Player.Grounded && rose && by != Vector3.zero && upInto != Vector3.zero && Vector3.Angle(by, upInto) > 100f)
                {
                    topKey = true;
                    topKeyDir = by;
                    Player.SetSpeedShare(topKeyWho, 0f);
                }
            }
            if (!topKey) return;
            if (key == Vector3.zero || !Player.Grounded || Vector3.Angle(HeldByView(), topKeyDir) > 60f)
            {
                TopKeyEnd();
                return;
            }
            BodyWaits(true);
        }

        void TopKeyEnd()
        {
            if (!topKey) return;
            topKey = false;
            Player.SetSpeedShare(topKeyWho, 1f);
        }
    }
}
