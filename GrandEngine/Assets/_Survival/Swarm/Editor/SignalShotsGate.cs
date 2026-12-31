using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using GE.Survival.Loop.GunPlay;
using GE.Survival.Signals;
using UnityEngine;
using Sig = GE.Survival.Signals.Signals;

namespace GE.Survival.Swarm.EditorTools
{
    // SIGNALS-1: the real gun of the crash world and the signals list. Off, it writes nothing; on, every shot is on the list once, at the
    // gun's muzzle, by both of its firing places. Only the trigger and the magazine are the gate's. Started by -lootGate -signalShots
    public static partial class LootGate
    {
        static IEnumerator SignalShots()
        {
            var cw = Named("CrashWatchPatrol"); if (!cw) { Check(false, "the patrol's script is found"); yield break; }
            var t = cw.GetType(); one.Move.Place(On((Vector3)t.GetProperty("RifleAt").GetValue(cw)), 0f); yield return Wait(1f);
            t.GetMethod("TakeRifle").Invoke(cw, null); yield return Wait(3f);
            var gun = t.GetProperty("Gun").GetValue(cw) as LoopGun; Check(gun, "he has the rifle"); if (!gun) yield break;

            var muzzle = typeof(LoopGun).GetProperty("Muzzle", BindingFlags.NonPublic | BindingFlags.Instance); Vector3 Muz() => (Vector3)muzzle.GetValue(gun);
            Check(!Sig.On, "signals.list is off as the game starts");
            foreach (bool listed in new[] { false, true })
            {
                Sig.On = listed; Sig.Clear();
                foreach (var frame in new[] { GunFrame.Rifle, GunFrame.Pistol })
                {
                    LoopGun.RifleOnly = frame == GunFrame.Rifle; gun.SetFrame(frame, true); gun.GateFill(); yield return Wait(1f);
                    int shots = gun.Shots, made = Sig.Made(SignalKind.Shot), here = 0; var near = new List<Signal>(); float off = 0f;
                    for (int k = 0; k < 60; k++)
                    {
                        if (gun.InMag <= 0) gun.GateFill();
                        int was = gun.Shots;
                        if (frame == GunFrame.Rifle) LoopGun.GateHold = true; else if (k % 20 == 0) LoopGun.GateTrigger = true;
                        yield return Wait(0f); yield return null;
                        if (gun.Shots == was) continue;
                        Sig.Near(SignalKind.Shot, gun.transform.position, 5000f, Time.time, near);
                        if (near.Count > 0) { here++; off = Mathf.Max(off, near.Min(s => (s.At - Muz()).magnitude)); }
                    }
                    LoopGun.GateHold = false; yield return Wait(0.3f);
                    int fired = gun.Shots - shots, listedN = Sig.Made(SignalKind.Shot) - made;
                    Check(fired > 0 && listedN == (listed ? fired : 0), $"{frame}, list {(listed ? "on" : "off")}: {fired} shots, {listedN} on the list");
                    if (listed) Check(here > 0 && off < 0.5f, $"{frame}: the newest is {off:0.00} m at most from the muzzle");
                }
                if (listed)
                {
                    yield return Wait(Sig.Set.shotKeepS + 0.5f); var left = new List<Signal>(); Sig.Near(SignalKind.Shot, gun.transform.position, 5000f, Time.time, left);
                    Check(left.Count == 0, $"{Sig.Set.shotKeepS + 0.5f:0.0} s after the last shot {left.Count} are left");
                }
            }
            Sig.On = false; LoopGun.RifleOnly = true;
        }
    }
}
