using System.Collections;
using GE.Survival.AnimMix;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground.EditorTools
{
    // CLIMB-2 B33: the walk's rifle across his chest near a wall (Coder 5, ANIM-4) against the climb's rifle on his back: he is always near a wall when he takes hold and when he is let down
    public static partial class FreeClimbGate
    {
        sealed class NearRun
        {
            public float Hand, HandAt, Gun, GunAt, Turn, TurnAt, In, InAt, OnUp, Up;
            public int GunBack, NearBack;
            public string HandIn = "", GunIn = "", TurnIn = "";
        }

        static IEnumerator RifleNear()
        {
            Log("-- the rifle across his chest near a wall against the rifle on his back (part near): each with the rifle-up off, then on");
            var s = H.Climber.S;
            bool was = s.nearRaise;
            foreach (string where in new[] { "face 90", "face 75", "55 rock" })
                foreach (string how in new[] { "walks in, up, Ctrl, stands at it, W again", "walks in, up, S down to the ground, stands at it", "aims at it, then W into the hold", "S + Space with his back to it" })
                {
                    if (named != "" && !(where + " " + how).Contains(named)) continue;
                    var runs = new NearRun[2];
                    for (int i = 0; i < 2; i++)
                    {
                        s.nearRaise = i == 1;
                        runs[i] = new NearRun();
                        yield return NearOne(where, how, runs[i], i == 1);
                    }
                    s.nearRaise = was;
                    string nm = $"{where}, {how}";
                    for (int i = 0; i < 2; i++)
                    {
                        var r = runs[i];
                        Log($"   {nm}: rifle-up {(i == 1 ? "ON " : "off")}: hand {r.Hand * 100f:0.0} cm a frame ({r.HandAt:0.00} s, {r.HandIn}), rifle {r.Gun * 100f:0.0} cm ({r.GunAt:0.00} s, {r.GunIn}) and {r.Turn:0} deg ({r.TurnAt:0.00} s, {r.TurnIn}), muzzle {r.In * 100f:0} cm in the rock ({r.InAt:0.00} s), raised {r.Up:0.00} at most, {r.OnUp:0.00} on the hold after 0.5 s; turned back on its way to or from his back {r.GunBack}, raised and lowered {r.NearBack}");
                    }
                    var a = runs[0];
                    var b = runs[1];
                    if (b.Hand > 0.15f && b.Hand > a.Hand + 0.02f) Fail($"{nm}: with the rifle-up a hand goes {b.Hand * 100f:0.0} cm in a frame (without {a.Hand * 100f:0.0}; limit 15)");
                    if (b.Gun > 0.2f && b.Gun > a.Gun + 0.03f) Fail($"{nm}: with the rifle-up the rifle goes {b.Gun * 100f:0.0} cm in a frame (without {a.Gun * 100f:0.0})");
                    if (b.Turn > 25f && b.Turn > a.Turn + 5f) Fail($"{nm}: with the rifle-up the rifle turns {b.Turn:0} deg in a frame (without {a.Turn:0})");
                    if (b.OnUp > 0.02f) Fail($"{nm}: the rifle-up still holds his arm on the hold ({b.OnUp:0.00})");
                    if (b.GunBack > a.GunBack) Fail($"{nm}: the rifle turns back on its way {b.GunBack} times (without {a.GunBack})");
                }
        }

        static IEnumerator NearOne(string where, string how, NearRun r, bool up)
        {
            H.Body.ResetStamina();
            bool back = how.StartsWith("S + Space");
            Vector3 at;
            if (where == "55 rock") Lane(where, back ? -1.0f : -1.6f, out at);
            else at = PlaygroundFreeClimb.Faces[where == "face 90" ? 4 : 2].Foot + new Vector3(where == "face 75" ? 2f : 0f, 0f, back ? -1.0f : -1.6f);
            yield return Put(at, back ? Vector3.back : Vector3.forward);
            F.Gear = true;
            yawFor = back ? 180f : 0f;
            yield return Go(0.8f);
            var hand = bones[1];
            Vector3 hWas = Vector3.zero, gWas = Vector3.zero;
            Quaternion qWas = Quaternion.identity;
            bool have = false;
            float t = 0f, on = 0f, kWas = 0f, nWas = 0f;
            int kDir = 0, nDir = 0;
            var M = H.Mix;
            bool Watch()
            {
                float dt = Time.deltaTime;
                t += dt;
                on = F.OnWall ? on + dt : 0f;
                var g = M.Rifle;
                var h = hand.position - hips.position;
                string now = $"{F.Now} back {F.RifleK:0.00} raised {M.NearW:0.00}";
                if (have && g)
                {
                    float d = (h - hWas).magnitude;
                    if (d > r.Hand)
                    {
                        r.Hand = d;
                        r.HandAt = t;
                        r.HandIn = now;
                    }
                    d = (g.position - hips.position - gWas).magnitude;
                    if (d > r.Gun)
                    {
                        r.Gun = d;
                        r.GunAt = t;
                        r.GunIn = now;
                    }
                    d = Quaternion.Angle(g.rotation, qWas);
                    if (d > r.Turn)
                    {
                        r.Turn = d;
                        r.TurnAt = t;
                        r.TurnIn = now;
                    }
                }
                hWas = h;
                if (g)
                {
                    gWas = g.position - hips.position;
                    qWas = g.rotation;
                    have = true;
                    // from his hips' own line to the muzzle: rock on the way is what the muzzle is in
                    float k = H.Climber.S.rifleLength / 0.9f;
                    var tip = g.position + g.rotation * (new Vector3(0f, 0.06f, 0.65f) * k);
                    var o = new Vector3(hips.position.x, tip.y, hips.position.z);
                    var d = tip - o;
                    if (F.Now == FreeClimber.Mode.Off && d.magnitude > 0.05f && LedgeFind.Ray(H.Climber.Query(), o, d.normalized, d.magnitude, out var hit))
                    {
                        float deep = d.magnitude - hit.distance;
                        if (deep > r.In)
                        {
                            r.In = deep;
                            r.InAt = t;
                        }
                    }
                }
                r.Up = Mathf.Max(r.Up, M.NearW);
                if (on > 0.5f) r.OnUp = Mathf.Max(r.OnUp, M.NearW);
                int kd = F.RifleK > kWas + 1e-4f ? 1 : F.RifleK < kWas - 1e-4f ? -1 : 0;
                // turned round halfway, not at an end
                if (kd != 0 && kDir != 0 && kd != kDir && kWas > 0.02f && kWas < 0.98f) r.GunBack++;
                if (kd != 0) kDir = kd;
                int nd = M.NearW > nWas + 0.004f ? 1 : M.NearW < nWas - 0.004f ? -1 : 0;
                if (nd != 0 && nDir != 0 && nd != nDir) r.NearBack++;
                if (nd != 0) nDir = nd;
                kWas = F.RifleK;
                nWas = M.NearW;
                return false;
            }
            string nm = $"{where}, {how}";
            if (up && only.Contains("near")) FilmSide(0.12f);
            if (how.StartsWith("aims"))
            {
                FreeClimbKeys.Aim(true);
                float t0 = t;
                yield return Go(1.2f, () => Watch() || t - t0 > 1.2f);
                FreeClimbKeys.Aim(false);
            }
            if (back)
            {
                Mv(0f, -1f);
                yield return Go(0.4f, Watch);
                Tap(Key.Space);
            }
            else Mv(0f, 1f);
            yield return Go(4f, () => Watch() || on > 0.5f);
            if (!F.OnWall) Fail($"{nm}, rifle-up {(up ? "on" : "off")}: no hold");
            else if (back)
            {
                Mv(0f, 0f);
                yield return Go(0.8f, Watch);
                Tap(Key.LeftCtrl);
                yield return Go(2.5f, Watch);
            }
            else
            {
                yield return Go(1.4f, Watch);
                bool down = how.Contains("S down");
                Mv(0f, down ? -1f : 0f);
                if (!down) yield return Go(0.3f, Watch);
                if (!down) Tap(Key.LeftCtrl);
                yield return Go(6f, () => Watch() || !F.OnWall);
                Mv(0f, 0f);
                // he stands at the face while the rifle comes back to his hands
                yield return Go(2.5f, Watch);
                if (how.Contains("W again"))
                {
                    Mv(0f, 1f);
                    yield return Go(3f, () => Watch() || on > 0.8f);
                }
            }
            Mv(0f, 0f);
            if (up && only.Contains("near"))
            {
                side = Vector3.zero;
                Sheet("near_" + nm.Replace(",", "").Replace("+ ", "").Replace(' ', '_'), 10, 80);
            }
            if (F.OnWall) Tap(Key.LeftCtrl);
            yield return Go(5f, () => Settled(0.4f) && !F.IsDown);
        }
    }
}
