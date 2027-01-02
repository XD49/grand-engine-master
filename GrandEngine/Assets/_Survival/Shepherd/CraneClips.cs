using System;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    /// <summary>One clip of Art's model: its first and last frame</summary>
    [Serializable] public sealed class CraneClip { public string name; public int first, last; }
    /// <summary>The frames in which things happen: the plant's blow and the staff's drop into it; the weight hauled up, let go and down; the charged blow; the staff free of the ground</summary>
    [Serializable] public sealed class CraneHits { public int plantStrike, plantHit, haulFrom, haulTo, letGo, dropHit, chargeHit, pullFree; }

    // WHICH FRAME OF ART'S CLIPS IT SHOWS. The rules have the clock (PatrolSquad): every blow lands when they say so, and the clip is stretched between two blows so that its own hit frame meets that moment.
    // The last half second of a fall always runs at Art's speed. Names and frames come with the model (Resources/Shepherd/crane.json), so a later model swaps in.
    public sealed class CraneClips
    {
        public enum Kind { Idle, Walk, Plant, Stands, Crippled, Charge, Pull }
        readonly CraneHits h; readonly CraneClip walk, plant, loop, haul, hold, drop, toLoop, pull, crippled, armDead; readonly float fps;
        float since, lastLeft = -1f, from, to; ShepherdState was;
        public Kind Now { get; private set; } public float Frame { get; private set; } /// <summary>Its staff stands in the ground; the weight is being hauled up; it winds up for a blow</summary>
        public bool Planted { get; private set; } public bool Hauls { get; private set; } public bool Winds { get; private set; } public float ArmDead => armDead.first;
        public CraneClips(CraneClip[] clips, CraneHits hits, float framesASecond)
        {
            CraneClip C(string n) { foreach (var c in clips) if (c.name == n) return c; throw new ArgumentException("the Shepherd's model has no clip " + n); }
            h = hits; fps = framesASecond; walk = C("WalkHeavy"); plant = C("State1_PlantAttack"); loop = C("State2_DropLoop"); haul = C("State2_ChargeHaul"); hold = C("State2_ChargeHold"); drop = C("State2_ChargeDrop"); toLoop = C("State2_ChargeToLoop"); pull = C("PullOut"); crippled = C("Crippled"); armDead = C("ArmDead"); from = h.dropHit; to = loop.last;
        }
        /// <summary>stride 0..1: how far through its walk. True: this is another clip and not the one that goes on from the last: blend into it</summary>
        public bool Step(PatrolSquad s, ShepherdNumbers n, float dt, float stride, bool leg)
        {
            var st = s.State; var kind = st == ShepherdState.Plants ? Kind.Plant : st == ShepherdState.Stands ? Kind.Stands : st == ShepherdState.Walks ? Kind.Walk : st == ShepherdState.Charges ? Kind.Charge : st == ShepherdState.Pulls ? Kind.Pull : leg ? Kind.Idle : Kind.Crippled; float f;
            switch (kind)
            {
                case Kind.Plant: f = Mathf.Lerp(plant.first, h.plantHit, s.PlantT / Mathf.Max(0.05f, n.WindS + n.SwingS)); break;
                case Kind.Stands:
                    if (was != ShepherdState.Stands) { since = 0f; lastLeft = -1f; if (was == ShepherdState.Charges) { from = h.chargeHit; to = toLoop.last; } else { from = h.plantHit; to = plant.last; } }
                    float left = s.DropIn; since += dt; if (left > lastLeft + 0.3f && lastLeft >= 0f) { since = 0f; from = h.dropHit; to = loop.last; } lastLeft = left; f = Between(left); break;
                case Kind.Charge: f = Charged(s.Strike.ChargeT, s.Strike.ChargeS); break;
                case Kind.Pull: f = Mathf.Lerp(pull.first, pull.last, s.PullShare); break;
                case Kind.Walk: f = Mathf.Lerp(walk.first, walk.last, stride); break;
                case Kind.Crippled: f = crippled.first; break;
                default: f = walk.first; break;
            }
            bool on = Now == kind || Now == Kind.Plant && kind == Kind.Stands || Now == Kind.Charge && kind == Kind.Stands || Now == Kind.Pull && kind == Kind.Idle || Now == Kind.Idle && kind == Kind.Plant;
            Now = kind; Frame = f; was = st; Planted = kind == Kind.Stands || kind == Kind.Charge || kind == Kind.Plant && f >= h.plantStrike || kind == Kind.Pull && f < h.pullFree; Hauls = kind == Kind.Stands && f >= h.haulFrom && f <= h.haulTo; Winds = kind == Kind.Plant || kind == Kind.Charge && f < drop.first; return !on;
        }
        // from the last blow (what follows it: the plant, a drop or the charged drop has its own settling) through the haul to the next
        float Between(float left)
        {
            if (left < 0f) return Mathf.Min(from + since * fps, to); float fall = (h.dropHit - h.letGo) / fps; if (left <= fall) return h.dropHit - left * fps;
            float a = to - from, b = h.letGo - loop.first, x = since / Mathf.Max(0.01f, since + left - fall) * (a + b); return x <= a ? from + x : loop.first + x - a;
        }
        // hauled right up, it hangs there (the hold goes round whole times), it falls
        float Charged(float t, float whole)
        {
            float fall = (h.chargeHit - drop.first) / fps, left = whole - t; if (left <= fall) return h.chargeHit - Mathf.Max(0f, left) * fps; float up = Mathf.Min((haul.last - haul.first) / fps, (whole - fall) * 0.9f); if (t < up) return Mathf.Lerp(haul.first, haul.last, t / up);
            float hang = whole - fall - up; int times = Mathf.Max(1, Mathf.RoundToInt(hang * fps / (hold.last - hold.first))); return Mathf.Lerp(hold.first, hold.last, Mathf.Repeat((t - up) / Mathf.Max(0.01f, hang) * times, 1f));
        }
    }
}
