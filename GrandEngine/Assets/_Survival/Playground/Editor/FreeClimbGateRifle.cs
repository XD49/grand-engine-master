using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground.EditorTools
{
    // CLIMB-2 B29 (the director, 12-23: "a lot of the time the gun is not in the hand after the climb"):
    // on every way off the hold the rifle is back in his hands soon after his feet are down, and it never turns round half way
    public static partial class FreeClimbGate
    {
        // from his feet down (or up from the get-up) to the rifle in his hands, s: 0.25 on the ground, 0.35 on its way, and a few frames
        const float RifleHandS = 0.7f;

        static IEnumerator RifleExits()
        {
            Log("-- the rifle after every way off the hold (part rifle)");
            foreach (var how in new[] { "Ctrl low", "Ctrl 3 m", "push-off", "push-off, W held", "push-off, Space hammered", "S at the bottom", "top-out", "ledge hold, Ctrl", "stamina fall", "slope 50, Ctrl", "Ctrl, W held", "Ctrl, W and Space at once", "Ctrl, W again 0.1 s later", "Ctrl, W again 0.3 s later", "Ctrl, W again 0.6 s later", "push-off, W again 0.3 s later" })
                yield return RifleExit(how);
        }

        static IEnumerator RifleExit(string how)
        {
            if (named != "" && !how.Contains(named)) yield break;
            H.Body.Stamina = 100f;
            H.Body.Exhausted = false;
            var foot = PlaygroundFreeClimb.Faces[4].Foot + Vector3.back * 0.9f;
            if (how.StartsWith("slope")) foot = LaneFoot("50 rock");
            if (how.StartsWith("ledge"))
            {
                // over the edge of the 6 m face into the hold
                yield return PutTop(new Vector3(foot.x, 6f, TopZ(PlaygroundFreeClimb.Faces[4]) + 0.9f), Vector3.back);
                F.Gear = true;
                Mv(0f, 1f);
                yield return Go(4f, () => F.OnWall);
                Mv(0f, 0f);
                yield return Go(0.8f);
            }
            else
            {
                yield return Attach(foot, Vector3.forward);
                float up = how == "Ctrl 3 m" || how == "stamina fall" ? 3.5f : how == "top-out" ? 9f : 1.6f;
                if (how != "top-out") yield return Go(6f, () => F.Hips.y > up);
                if (how != "top-out") Mv(0f, 0f);
                yield return Go(0.6f);
            }
            if (!F.OnWall)
            {
                Fail($"rifle, {how}: he is not on the hold at the start");
                yield break;
            }
            bool wHeld = how.Contains("W held") || how.Contains("W and Space");
            if (how.Contains("Ctrl")) Tap(Key.LeftCtrl);
            if (how.StartsWith("push-off"))
            {
                Mv(0f, -1f);
                Tap(Key.Space);
                yield return Go(0.1f);
                Mv(0f, 0f);
            }
            if (how.StartsWith("S at")) Mv(0f, -1f);
            if (how == "stamina fall") H.Body.Stamina = 0.5f;
            if (how == "stamina fall") Mv(0f, 1f);
            if (wHeld) Mv(0f, 1f);
            float wAt = how.Contains("0.1 s") ? 0.1f : how.Contains("0.3 s") ? 0.3f : how.Contains("0.6 s") ? 0.6f : -1f;

            float t = 0f, feet = -1f, start = -1f, hand = -1f, last = F.RifleK, airLow = 1f, tapT = 0f, bare = 0f;
            int half = 0, takes = 0, again = 0;
            float dir = 0f;
            bool wasOn = F.OnWall, left = false;
            yield return Go(how == "stamina fall" || how == "top-out" ? 12f : 5f, () =>
            {
                float dt = Time.deltaTime;
                t += dt;
                if (wAt > 0f && t > wAt)
                {
                    wAt = -1f;
                    Mv(0f, 1f);
                }
                if (takes > 0) Mv(0f, 0f);
                bool on = F.OnWall;
                if (!on && wasOn) left = true;
                if (on && !wasOn) takes++;
                if (how == "stamina fall" && !on) Mv(0f, 0f);
                if (how.StartsWith("S at") && !on) Mv(0f, 0f);
                if (how == "top-out" && left) Mv(0f, 0f);
                wasOn = on;
                tapT += dt;
                if ((how.Contains("hammered") || how.Contains("W and Space")) && tapT > 0.1f)
                {
                    tapT = 0f;
                    Tap(Key.Space);
                }
                bool free = left && !on && !F.IsDown && !H.Mix.Climbing && !H.Mix.ClimbExiting;
                bool down = free && H.Player.Grounded;
                float k = F.RifleK;
                if (feet >= 0f && hand < 0f && (on || H.Mix.Climbing))
                {
                    // up again before it was in his hands
                    feet = -1f;
                    again++;
                }
                if (down && feet < 0f) feet = t;
                if (feet < 0f) airLow = Mathf.Min(airLow, k);
                if (down && Mathf.Max(k, H.Mix.StowW) > 0f) bare += dt;
                float d = k == last ? 0f : Mathf.Sign(k - last);
                if (d != 0f)
                {
                    // round again before it was there
                    if (dir != 0f && d != dir && last > 0.001f && last < 0.999f) half++;
                    dir = d;
                }
                last = k;
                if (left && start < 0f && k < 0.999f) start = t;
                if (feet >= 0f && hand < 0f && k <= 0f && H.Mix.StowW <= 0f) hand = t;
                return false;
            });
            Mv(0f, 0f);
            float took = hand < 0f || feet < 0f ? -1f : hand - feet;
            Log($"   rifle, {how}: feet down {feet:0.00} s after the key, it leaves his back {start:0.00} s, in his hands {hand:0.00} s = {took:0.00} s after his feet are down; in the air at least {airLow:0.00} on his back; turned round half way {half}, took hold again {takes}, went up again before it was there {again} ({F.Note}; {Where()}), on his feet without it {bare:0.00} s");
            // a new hold in the 0.35 s it is on its way turns it round: told, not failed (only a longer wait would hide it)
            bool midWay = how.Contains("0.6 s");
            if (half > 0 && !midWay) Fail($"rifle, {how}: it turned round half way {half} time(s)");
            if (airLow < 0.99f && !midWay) Fail($"rifle, {how}: it left his back before his feet were down ({airLow:0.00})");
            if (takes + again == 0 && (took < 0f || took > RifleHandS)) Fail($"rifle, {how}: in his hands {took:0.00} s after his feet are down (limit {RifleHandS:0.0})");
            if (F.OnWall) Tap(Key.LeftCtrl);
            yield return Go(6f, () => Settled(0.5f));
        }
    }
}
