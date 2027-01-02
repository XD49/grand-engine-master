using GE.Survival.Core;
using GE.Survival.Loop;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // WORN-BY-HAND-1 (gear.worn_by_hand): the rifle is a thing. Taken from the hull it goes into the pack; worn, it is in his hands or on his
    // back as before; off, its rounds stay in it.
    public sealed partial class CrashWatchPatrol
    {
        const string RifleId = "rifle", RifleKey = "rifle_lies";
        GunWear wornRifle;
        bool rifleRead, rifleGone; // what a save said of the rifle that lies at the hull, until the next frame

        sealed class GunWear : IWearEffect
        {
            public string Does => "gun";
            public string Works => I && I.Armed && I.HasRifle ? RifleId : null;
            public void On(WornGear who, WearRow row, GearThing t) { if (I) I.RifleOn(t.Rounds); }
            public void Off(WornGear who, WearRow row, GearThing t)
            {
                Sync(who, row, t);
                if (I) I.RifleOff();
            }
            public void Sync(WornGear who, WearRow row, GearThing t) { if (I && I.Gun && I.Gun.Ready) t.Rounds = I.Gun.Frames[3].Mag; }
        }

        void RifleOn(int rounds)
        {
            HasRifle = true;
            if (Gun && Gun.Ready) Gun.Frames[3].Mag = Mathf.Clamp(rounds, 0, Gun.Frames[3].MagSize);
            BodyRifle(true);
        }
        void RifleOff()
        {
            HasRifle = false;
            if (Gun && Gun.enabled) RifleAway();
            BodyRifle(false);
        }

        // each frame once the gun is ready and the rifle is laid or handed out
        void WornRifleTick()
        {
            if (!WearRule.ByHand)
            {
                if (wornRifle != null) SaveParts.Remove(RifleKey);
                wornRifle = null;
                return;
            }
            if (wornRifle == null)
            {
                WornGear.Device(wornRifle = new GunWear());
                // whether the hull's rifle is gone: the old block knows only a rifle on him. One dropped on the ground is not kept by a save, so it lies at the hull again
                SaveParts.Add(SaveParts.World, RifleKey, w => w.Write(!rifleLie && !RifleDropped()), r => { rifleGone = r.ReadBoolean(); rifleRead = true; });
            }
            if (!rifleRead) return;
            rifleRead = false;
            if (!rifleGone) { if (!rifleLie && RifleInHull) LayRifle(); }
            else if (rifleLie)
            {
                Destroy(rifleLie.gameObject);
                rifleLie = null;
            }
        }
        bool RifleDropped() => inv && inv.Bundles.Exists(b => b.Things.Exists(t => t is GearThing g && g.Id == RifleId));

        /// <summary>F on the rifle: into the pack with its rounds; no room: it stays where it lies. False: the old way counts</summary>
        bool TakeRifleToPack()
        {
            if (!WearRule.ByHand || inv.Worn?.Gear == null) return false;
            WillAct.Did(WillAct.Key.F, this, rifleLie);
            tookFrame = Time.frameCount;
            var t = new GearThing(RifleId) { Rounds = Gun.Frames[3].Mag };
            if (inv.Worn.Gear.IntoPack(RifleId, t) < 0)
            {
                Say("no room in the pack for the rifle");
                LoopSound.Play(LoopSound.Refused, RifleAt);
                return true;
            }
            RifleTakenAtS = Time.time - WokeAt;
            Destroy(rifleLie.gameObject);
            rifleLie = null;
            int spare = AddMags(S.startSpareMags);
            if (spare < S.startSpareMags) inv.DropThings(new System.Collections.Generic.List<object>(System.Linq.Enumerable.Repeat((object)MagId, S.startSpareMags - spare))); // WEAPONS-OFF-BAR: spares that find no room lie before him
            CrashWatchSheet.RifleGiven(Gun, spare);
            Say($"took the rifle: {WearRule.How}");
            Sfx.Play("pickup_rustle", RifleAt, 1f, 0.9f);
            Debug.Log($"CW rifle: into the pack {RifleTakenAtS:0} s after waking; {t.Rounds} in the magazine, {PackMags} magazines in the pack");
            return true;
        }
    }
}
