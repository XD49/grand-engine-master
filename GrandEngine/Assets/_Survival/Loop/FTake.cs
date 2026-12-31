using System;
using System.Collections.Generic;
using GE.Survival.FireScene;
using GE.Survival.One;
using UnityEngine;

namespace GE.Survival.Loop
{
    // FOREST-ITEMS-B: things F takes that are not the bag's own (the berries of a bush, a hot stone). They join here and the cheapest aim
    // among them wins, by the rule every pick-up uses (FireRig.AimCostOf). Whoever claimed F before (the core, a case, the embers tin)
    // goes first. One hook in the bag's chain for all of them; with nobody joined there is no hook.
    public static class FTake
    {
        sealed class Taker
        {
            public UnityEngine.Object Owner;
            public Func<float> Cost;
        }

        static readonly List<Taker> takers = new List<Taker>();
        static bool hooked;
        // the others are being asked: this one's own hook says no
        static bool asking;
        // F took something: it is nobody else's until it is up again
        static bool spent;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            takers.Clear();
            hooked = false;
            asking = false;
            spent = false;
        }

        /// <summary>cost: what F would take now, by Aim.Cost; float.MaxValue is nothing</summary>
        public static void Join(UnityEngine.Object owner, Func<float> cost)
        {
            takers.RemoveAll(t => !t.Owner || t.Owner == owner);
            takers.Add(new Taker { Owner = owner, Cost = cost });
            if (hooked) return;
            hooked = true;
            var before = LoopInventory.FClaimed;
            LoopInventory.FClaimed = () => before != null && before() || !GE.Survival.Core.FPick.On && !asking && (Spent() || Winner() != null); // LOOK-AT-1: with the arbiter the pack asks there
        }

        static bool Spent()
        {
            if (GE.Survival.Core.FPick.On) return spent = false;
            if (!GE.Survival.Core.FPick.Held(null) && !GE.Survival.Core.FPick.Up(null)) spent = false; // the switch is off here: the plain key
            return spent;
        }

        // asked anew each time, so it does not matter who joined the chain first
        static bool Others()
        {
            asking = true;
            try
            {
                return LoopInventory.FClaimed();
            }
            finally
            {
                asking = false;
            }
        }

        static UnityEngine.Object Winner()
        {
            UnityEngine.Object best = null;
            float least = float.MaxValue;
            foreach (var t in takers)
            {
                if (!t.Owner) continue;
                float c = t.Cost();
                if (c >= least) continue;
                least = c;
                best = t.Owner;
            }
            return best;
        }

        /// <summary>A press of F now would be this one's to answer. It only asks, nothing is taken. For WillAct</summary>
        public static bool Mine(UnityEngine.Object owner) => GE.Survival.Core.FPick.On ? GE.Survival.Core.FPick.Wins(owner) : !LoopInventory.CoreOwnsF && !Spent() && !Others() && Winner() == owner;

        /// <summary>F went down now, and it is this one's to answer. From here to the key's release F is nobody else's</summary>
        public static bool Pressed(UnityEngine.Object owner)
        {
            // LOOK-AT-1: with the arbiter on, whose press it is is asked there, and what it is for is FPick.What
            if (GE.Survival.Core.FPick.On)
            {
                if (!GE.Survival.Core.FPick.Down(owner)) return false;
                GE.Survival.Core.FKey.ActedFrame = Time.frameCount;
                return true;
            }
            if (!GE.Survival.Core.FPick.Down(null) || Spent()) return false;
            if (LoopInventory.CoreOwnsF || Others()) return false;
            if (Winner() != owner) return false;
            spent = true;
            GE.Survival.Core.FKey.ActedFrame = Time.frameCount;
            return true;
        }
    }

    // where he looks and stands, for the aim's cost
    public readonly struct Aim
    {
        readonly Vector2 look;
        readonly Vector2 eye;
        readonly Vector2 him;

        public Aim(OneRig one)
        {
            var cam = one.Valley.Camera ? one.Valley.Camera.Cam : Camera.main;
            var p = one.Valley.Player.transform.position;
            var f = cam ? cam.transform.forward : one.Valley.Player.transform.forward;
            var e = cam ? cam.transform.position : p;
            look = new Vector2(f.x, f.z).normalized;
            eye = new Vector2(e.x, e.z);
            him = new Vector2(p.x, p.z);
        }

        public float Metres(Vector3 at) => Vector2.Distance(him, new Vector2(at.x, at.z));
        public float Cost(Vector3 at) => FireRig.AimCostOf(look, eye, him, new Vector2(at.x, at.z));
        /// <summary>The wood he aims at, as a rival</summary>
        public float Wood(WoodFireRig rig) => rig.Aimed == null ? float.MaxValue : Cost(rig.Aimed.Mid);
    }
}
