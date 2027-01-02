using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    // THE WALKING GUARD (the director 2 Jan: "while the shepherd is walking. The swarm might come to defense mode and create moveable guard for the shepherd", a try).
    // While its staff is out of the ground it strikes nobody and wakes nobody: that is its weak moment. So from the moment it draws the staff out to follow
    // somebody until the staff stands again, a share of its living rollers leaves the chase and goes round with it, most of them on the side of the players
    // its squad sees. A roller's only order is its slot on the ring; it rolls there by its own way of moving (SwarmMoves). A player who comes near the
    // Shepherd is attacked by every one of them. The others go on chasing. World state; the same players and ids in, the same guard out.
    public sealed class WalkGuard
    {
        readonly ShepherdNumbers n; readonly List<int> ids = new List<int>(); readonly Dictionary<int, int> after = new Dictionary<int, int>();
        readonly List<KeyValuePair<int, float>> ways = new List<KeyValuePair<int, float>>(); readonly List<float> slots = new List<float>();
        public WalkGuard(ShepherdNumbers numbers) { n = numbers; }

        public int Count => ids.Count;
        /// <summary>The guard has just been called together</summary>
        public bool Formed { get; private set; }

        /// <summary>on: it follows somebody and its staff does not stand yet</summary>
        public void Step(bool on, Vector3 at, List<Roller> rollers, SquadEyes eyes)
        {
            Formed = false; foreach (var r in rollers) r.Guards = false; if (!on || n.guardWalkOn < 0.5f) { ids.Clear(); after.Clear(); return; }
            int had = ids.Count, alive = 0; foreach (var r in rollers) if (!r.Under) alive++; int want = Mathf.Min(alive, Mathf.Max(Mathf.CeilToInt(alive * n.guardWalkShare - 1e-3f), n.guardWalkLeast));
            bool other = ids.RemoveAll(i => !rollers.Exists(r => r.Id == i && r.State == RollerState.Free)) > 0; while (ids.Count > want) { after.Remove(ids[ids.Count - 1]); ids.RemoveAt(ids.Count - 1); other = true; }
            while (ids.Count < want && Nearest(at, rollers) is Roller r) { ids.Add(r.Id); other = true; } // those nearest to it; one in its leap ends that first
            if (ids.Count == 0) return; Formed = had == 0; Ways(at, eyes); float mid = ways.Count > 0 ? ways[0].Value : 0f; Slots();
            if (other) { var where = new Dictionary<int, float>(); foreach (var r in rollers) where[r.Id] = Mathf.DeltaAngle(mid, Flat.Yaw(Flat.Dir(at, r.At))); ids.Sort((a, b) => where[a] != where[b] ? where[a].CompareTo(where[b]) : a.CompareTo(b)); } // once, by where they are, so that they do not cross
            for (int i = 0; i < ids.Count; i++)
            {
                var r = rollers.Find(x => x.Id == ids[i]); var way = Flat.Turned(Vector3.forward, mid + slots[i]); r.Guards = true; r.Look = way; r.Goal = at + way * n.guardWalkRingM; r.Prey = -1;
                int held = after.TryGetValue(r.Id, out int h) ? h : -1; float best = float.MaxValue;
                foreach (var p in eyes.Players) { float d = Flat.Dist(p.Value.At, r.At); if (Flat.Dist(p.Value.At, at) > n.guardWalkReachM + (p.Key == held ? n.guardWalkMarginM : 0f) || d > best || (d == best && p.Key > r.Prey)) continue; best = d; r.Prey = p.Key; r.Goal = p.Value.At; }
                after[r.Id] = r.Prey;
            }
        }
        Roller Nearest(Vector3 at, List<Roller> rollers) { Roller got = null; float best = float.MaxValue; foreach (var r in rollers) { if (r.State != RollerState.Free || r.Busy || r.ScatterS > 0f || ids.Contains(r.Id)) continue; float d = Flat.Dist(r.At, at); if (d < best || (d == best && r.Id < got.Id)) { best = d; got = r; } } return got; }
        // the ways to the players it sees now; nobody in sight for a moment: to where those it knows of were
        void Ways(Vector3 at, SquadEyes eyes)
        {
            bool sees = false; foreach (var p in eyes.Players) sees |= p.Value.Now; ways.Clear(); foreach (var p in eyes.Players) if (!sees || p.Value.Now) ways.Add(new KeyValuePair<int, float>(p.Key, Flat.Yaw(Flat.Dir(at, p.Value.At)))); ways.Sort((a, b) => a.Key.CompareTo(b.Key));
        }
        // one fan of slots before each of them, all fans together guard.walk_arc_deg wide; then pushed apart to guard.walk_gap_deg
        void Slots()
        {
            slots.Clear(); int c = ids.Count, k = Mathf.Max(1, ways.Count);
            for (int i = 0; i < c; i++) { int j = i % k, of = (c - j + k - 1) / k; float to = ways.Count > 0 ? Mathf.DeltaAngle(ways[0].Value, ways[j].Value) : 0f; slots.Add(to + ((i / k + 0.5f) / of - 0.5f) * n.guardWalkArcDeg / k); }
            slots.Sort(); float gap = Mathf.Min(n.guardWalkGapDeg, 360f / c), was = 0f, now = 0f; foreach (float s in slots) was += s; for (int i = 1; i < c; i++) slots[i] = Mathf.Max(slots[i], slots[i - 1] + gap); foreach (float s in slots) now += s; for (int i = 0; i < c; i++) slots[i] += (was - now) / c;
        }
    }
}
