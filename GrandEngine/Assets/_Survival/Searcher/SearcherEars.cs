using System.Collections.Generic;
using GE.Survival.Loop.GunPlay;
using UnityEngine;

namespace GE.Survival.Searcher
{
    // SEARCHER-HEARS (the director 1 Jan), behind watch.searcher_hears, OFF: heavy shooting calls the searcher to the place of the sound.
    // Only the guns' shots and the blasts are heard. The axe, a falling tree and his steps are never asked about: gathering makes no noise here.
    // The count belongs to a PLACE in the world, not to a player: everybody's shots there add to it, and it fades all the time, so a shot now and
    // then never gets there. Co-op: world state; the guns are all the guns there are, each with its own number of shots.
    public sealed class SearcherEars
    {
        public static bool On;
        public sealed class Noise { public Vector3 At; public float Loud, Fresh; } // At: its newest shot; Loud: what makes it a call; Fresh: what is new since the last call, which moves one that is under way
        public readonly List<Noise> Places = new List<Noise>();
        public int Calls { get; private set; } public int Moves { get; private set; } public Vector3 LastAt { get; private set; }

        readonly SearcherRig rig; readonly Dictionary<LoopGun, int> shots = new Dictionary<LoopGun, int>(); LoopGun[] guns = new LoopGun[0]; float lookT = -9f;
        static SearcherSettings S => SearcherRig.S;
        public SearcherEars(SearcherRig r) { rig = r; LoopGun.Blasted += Blast; }
        public void Close() { LoopGun.Blasted -= Blast; }
        void Blast(Vector3 at, float r) { if (r >= S.hearBlastM) Hear(at, S.hearBlast); } // where it goes off, not where he stands; a core's blast too. A bursting round is counted as its shot only

        // each frame; deaf: it has found somebody. Then the shots are counted as heard, and nothing is left over: who shakes it off is not called back to by the fight itself
        public void Step(float dt, bool deaf)
        {
            if (Time.time - lookT > 1f) { lookT = Time.time; guns = Object.FindObjectsByType<LoopGun>(FindObjectsSortMode.None); }
            foreach (var g in guns)
            {
                if (!g) continue; int now = g.Shots; if (!shots.TryGetValue(g, out int was)) was = now; shots[g] = now;
                if (now > was && !deaf) Hear(g.Held ? g.Held.position : g.transform.position, (now - was) * S.hearShot);
            }
            if (deaf) { Places.Clear(); return; }
            for (int i = Places.Count - 1; i >= 0; i--) { var n = Places[i]; n.Loud -= S.hearFade * dt; n.Fresh = Mathf.Max(0f, n.Fresh - S.hearFade * dt); if (n.Loud <= 0f) Places.RemoveAt(i); }
        }
        void Hear(Vector3 at, float loud)
        {
            if (!On || loud <= 0f || !rig.Up) return; float fx = at.x - rig.transform.position.x, fz = at.z - rig.transform.position.z; if (fx * fx + fz * fz > S.hearFarM * S.hearFarM) return; Noise n = null; float bd = S.hearPlaceM;
            foreach (var p in Places) { float x = p.At.x - at.x, z = p.At.z - at.z, d = Mathf.Sqrt(x * x + z * z); if (d <= bd) { bd = d; n = p; } }
            if (n == null) Places.Add(n = new Noise()); n.At = at; n.Loud = Mathf.Min(n.Loud + loud, S.hearTrip); n.Fresh += loud; bool under = rig.Called.HasValue;
            if (under ? n.Fresh < S.hearAgain : n.Loud < S.hearTrip) return;
            n.Fresh = 0f; LastAt = at; if (under) Moves++; else Calls++; rig.CallTo(at);
        }
    }
}
