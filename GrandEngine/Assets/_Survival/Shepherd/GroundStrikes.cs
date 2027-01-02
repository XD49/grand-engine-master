using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    /// <summary>Call: the slam that plants the hammer and calls the rollers. Pulse: each drop that wakes rollers. Charged: the big one, when somebody stays too near</summary>
    public enum StrikeKind { Call, Pulse, Charged }
    /// <summary>The next strike everybody can see and hear coming: where, how wide, when</summary>
    public struct StrikeMark { public StrikeKind Kind; public Vector3 At; public float RadiusM, LeftS, WholeS; }

    // THE THREE GROUND STRIKES (the director 2 Jan: "So no swinging anymore"). The hammer hurts through the ground, in a ring round the place it stands ("Center on shepherd hammer").
    // No move of its own: each hangs on what the Shepherd does anyway (the director 2 Jan: "Not new attack animation. Use the old animation").
    //   call     as the staff is driven in: it hurts and pushes off near by
    //   pulse    each drop of the hammer that wakes rollers: it pushes him off a little and hurts a little
    //   charged  somebody stays near it: the same hammer goes to the top slowly, hangs, and comes down hard. Once begun it comes, whether he leaves or not. Rollers in the ring are thrown about
    // What a strike is, is the world's state; each player in the ring is tested on their own, once, as it lands. The roll's window saves him, a jump does not.
    public sealed class GroundStrikes
    {
        readonly ShepherdNumbers n; readonly int seed, id; readonly Func<Vector3, Vector3, bool> clear; readonly Dictionary<int, float> near = new Dictionary<int, float>(); readonly List<int> gone = new List<int>();
        /// <summary>How many charges it has begun (to save: the spread of their lengths comes from it)</summary>
        public int Charges { get; private set; }
        /// <summary>Seconds into the charge, and how long this one lasts</summary>
        public float ChargeT { get; private set; } public float ChargeS { get; private set; } = 1f; public float RestLeft { get; private set; }
        public GroundStrikes(ShepherdNumbers numbers, int worldSeed, int shepherd, Func<Vector3, Vector3, bool> lineClear) { n = numbers; seed = worldSeed; id = shepherd; clear = lineClear; }

        public float Radius(StrikeKind k) => k == StrikeKind.Call ? n.callRadiusM : k == StrikeKind.Pulse ? n.pulseRadiusM : n.chargeRadiusM;
        float Harm(StrikeKind k) => k == StrikeKind.Call ? n.callHarm : k == StrikeKind.Pulse ? n.pulseHarm : n.chargeHarm;
        /// <summary>Where the hammer meets the ground when it stands here, turned this way</summary>
        public Vector3 HammerAt(Vector3 at, Vector3 face) => at + new Vector3(face.z, 0f, -face.x) * n.hammerXM + face * n.hammerZM;

        /// <summary>Who has stayed near the hammer for strike.charge_hold_s; -1 = nobody. Each player has their own time; out of the ring or out of sight it starts again</summary>
        public int Stays(float dt, Vector3 hammer, SquadEyes eyes, IReadOnlyList<Seen> players)
        {
            int who = -1; float most = 0f; gone.Clear(); foreach (int k in near.Keys) gone.Add(k);
            foreach (var p in players)
            {
                if (!p.There || !eyes.Players.TryGetValue(p.Player, out var k) || !k.Now || Flat.Dist(p.At, hammer) > n.chargeNearM) continue;
                gone.Remove(p.Player); near.TryGetValue(p.Player, out float t); near[p.Player] = t += dt; if (t >= n.chargeHoldS && (t > most || t == most && p.Player < who)) { most = t; who = p.Player; }
            }
            foreach (int k in gone) near.Remove(k); return who;
        }
        public void Begin() { near.Clear(); ChargeT = 0f; ChargeS = Mathf.Max(0.3f, n.chargeS + (Roll.Share(seed, id, Charges, 31) * 2f - 1f) * n.chargeSpreadS); Charges++; }
        /// <summary>True: it comes down now; late: how long before the end of this step</summary>
        public bool Step(float dt, out float late) { ChargeT += dt; late = ChargeT - ChargeS; return late >= 0f; }
        public void Rest(float s) { RestLeft = s; near.Clear(); }
        public bool Resting(ref float dt) { if (RestLeft <= 0f) return false; float d = Mathf.Min(RestLeft, dt); RestLeft -= d; dt -= d; return dt <= 0f; }
        public void Forget() { near.Clear(); RestLeft = 0f; }

        /// <summary>The hammer meets the ground. late: how long before the end of this step</summary>
        public void Land(StrikeKind k, Vector3 hammer, float late, IReadOnlyList<Seen> players, List<PatrolEvent> say)
        {
            float r = Radius(k); say.Add(new PatrolEvent { Kind = PatrolEventKind.Strikes, Strike = k, At = hammer, Player = -1, Late = late, M = r });
            foreach (var p in players)
            {
                if (!p.There || Flat.Dist(p.At, hammer) > r || Mathf.Abs(p.At.y - hammer.y) > n.strikeUpM) continue;
                var e = new PatrolEvent { Kind = PatrolEventKind.StrikeHits, Strike = k, At = p.At, Player = p.Player, Late = late, Way = Flat.Dir(hammer, p.At), Harm = Harm(k), M = k == StrikeKind.Pulse ? n.pulsePushM : k == StrikeKind.Charged ? n.chargeThrowM : n.callPushM, DownS = k == StrikeKind.Charged ? n.chargeDownS : 0f };
                if (Core.Dodge.Covers(p.RolledS - late)) e.Kind = PatrolEventKind.StrikeDodged;
                else if (n.strikeWallsStop > 0.5f && clear != null && !clear(hammer + Vector3.up * 0.5f, p.At + Vector3.up * 0.5f)) e.Kind = PatrolEventKind.StrikeWalled;
                say.Add(e);
            }
        }
    }
}
