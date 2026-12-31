using System.Collections.Generic;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // FIRE-ROCKS-1 (home's ORDER 8, 28-29 Dec): cobbles round a campfire. The rock is the item 'cobble' (ItemTable, already on the trunk):
    // F takes it into the pack and Q sets it down (LoopInventory.PutStone), no new keys. Here: each cobble lying near the wood is a solid
    // box in the wood's own physics (a log rolling or creeping into it stops there), and each burning piece burns away
    // 1 + lastsEach x (cobbles within reachM of its middle, flat, at most most) times slower. The cobbles come from ItemsRig through Find
    // (FireScene cannot see Items). Switch fire.rocks, off: nothing is asked, laid or counted; the fire as before.
    public sealed class FireRocksSettings
    {
        public float lastsEach = 0.05f;  // burn time added by each cobble, share
        public float reachM = 1.5f;      // a cobble counts within this of a burning piece's middle (flat), m
        public float most = 8f;          // cobbles counted at most
        public float atStart = 4f;       // stand-in source: loose cobbles laid near where he starts
        public float shieldEach = 0.1f;  // FIRE-ROCKS-2 wind shield: shelter one cobble straight upwind within reachM gives the wood, x the cosine off the wind (0 = no shield)
    }

    public static class FireRocks
    {
        public struct Stone { public Vector3 At; public float Yaw; public Vector3 Size; public object Thing; public float Kg; public object Key; }
        /// <summary>The switch fire.rocks (my-switches.csv), off by default</summary>
        public static bool On;
        public static readonly FireRocksSettings S = new FireRocksSettings();
        /// <summary>ItemsRig: the cobbles lying within r of a point (Unity world)</summary>
        public static System.Action<Vector3, float, List<Stone>> Find;
        /// <summary>ItemsRig: lay a cobble at a point on the ground (y: the ground there), yaw degrees; returns it</summary>
        public static System.Func<Vector3, float, object> Lay;
        /// <summary>ItemsRig: take a laid cobble away again; and is it still lying where it was laid</summary>
        public static System.Action<object> Unlay; public static System.Func<object, bool> Lies;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { laidFor = null; laid.Clear(); stones.Clear(); xz.Clear(); last.Clear(); hooked = null; askT = -1f; }

        public static int Most => Mathf.Max(0, Mathf.RoundToInt(S.most));
        /// <summary>The cobbles counted for a point: those within reachM of it, flat, at most Most</summary>
        public static int Count(Vector3 mid, IList<Vector3> rocks)
        {
            float r2 = S.reachM * S.reachM; int n = 0, most = Most; if (most == 0) return 0;
            foreach (var q in rocks) { float dx = q.x - mid.x, dz = q.z - mid.z; if (dx * dx + dz * dz <= r2 && ++n >= most) break; }
            return n;
        }
        // FIRE-ROCKS-2 rule 3, the wind shield (Lead 12-29): a cobble upwind of the wood keeps some wind off it. Each cobble within reachM
        // of the point, flat, gives shieldEach x the cosine of its bearing off straight upwind (none from the side or downwind), the
        // Most nearest-upwind counted. A full ring of eight round the fire gives about 2.4 x shieldEach. It is not cached (the cobbles move).
        /// <summary>Where the wind blows to, flat (set by Tend from the wood's rig)</summary>
        /// <summary>The ring's shelter at a point (x, z), 0 open .. 1</summary>
        public static float RingShelter(Vector2 at, Vector2 windToward, IList<Vector3> rocks)
        {
            float each = Mathf.Max(0f, S.shieldEach), r2 = S.reachM * S.reachM; int most = Most; if (each <= 0f || most == 0 || rocks == null) return 0f;
            var up = -windToward; if (up.sqrMagnitude < 1e-6f) return 0f; up.Normalize();
            float sum = 0f; int n = 0;
            foreach (var q in rocks)
            {
                float dx = q.x - at.x, dz = q.z - at.y, d2 = dx * dx + dz * dz; if (d2 > r2 || d2 < 1e-4f) continue;
                float cos = (dx * up.x + dz * up.y) / Mathf.Sqrt(d2); if (cos <= 0f) continue;
                sum += each * cos; if (++n >= most) break;
            }
            return Mathf.Clamp01(sum);
        }
        /// <summary>One helper for every shelter the wood asks (GridWoodSnow.ShelterAt, WindShelter's fire term): the ring joins the other
        /// shelter by the larger of the two, so in a wall's lee it adds nothing. With the switch off: the shelter as given</summary>
        // the wind's way at the spot now, through the one call (WIND-1): a turn of the wind moves which cobbles shield, never below what walls give
        // home: the home wind's way (the fire's words count with it); the live shield takes the live way
        public static float WithRing(float shelter, Vector2 at, bool home = false) => On && S.shieldEach > 0f && xz.Count > 0 ? Mathf.Max(shelter, RingShelter(at, FireWind.At(new Vector3(at.x, 0f, at.y), home).toward, xz)) : shelter;

        /// <summary>How many times longer it burns with n cobbles</summary>
        public static float Lasts(int n) => 1f + Mathf.Max(0f, S.lastsEach) * Mathf.Clamp(n, 0, Most);

        // the cobbles near him now (asked of ItemsRig four times a second), and each piece's last count by its Id (for a page that goes away)
        static readonly List<Stone> stones = new List<Stone>(); static readonly List<Vector3> xz = new List<Vector3>();
        static readonly Dictionary<int, int> last = new Dictionary<int, int>(); static WoodFire hooked; static float askT = -1f;
        public static IReadOnlyList<Vector3> Near => xz;
        /// <summary>HEAT-1: the cobbles near him now, with their things</summary>
        public static IReadOnlyList<Stone> NearStones => stones;
        /// <summary>Tests: the cobbles as given</summary>
        public static void SetNear(IEnumerable<Vector3> at) { xz.Clear(); xz.AddRange(at); }
        /// <summary>The model's hook (WoodFire.LastsHook): 1 with the switch off</summary>
        public static void Hook(WoodFire w)
        {
            if (w == null) return; hooked = w; last.Clear();
            w.LastsHook = p => { if (!On) return 1f; int n = Count(p.Mid, xz); last[p.Id] = n; return Lasts(n); };
        }
        /// <summary>FIRE-AWAY-1: each frozen piece's factor, from the count it last had (null with the switch off)</summary>
        public static float[] Away(List<WoodPiece> pieces)
        {
            if (!On) return null;
            var f = new float[pieces.Count]; for (int k = 0; k < f.Length; k++) f[k] = Lasts(last.TryGetValue(pieces[k].Id, out int n) ? n : 0);
            return f;
        }

        /// <summary>WoodFireRig.Update: ask for the cobbles near him, give them to the wood's bodies, lay the stand-in ones</summary>
        public static void Tend(WoodFireRig rig, WoodBodies bodies, Transform me, System.Func<float, float, float> ground, float sceneS)
        {
            if (!On || rig == null || rig.W == null || !me) return;
            LayStandIn(rig, me, ground, sceneS);
            if (Find == null || Time.time - askT < 0.25f && askT >= 0f) return; askT = Time.time;
            stones.Clear(); Find(me.position, 60f, stones); xz.Clear(); foreach (var s in stones) xz.Add(s.At);
            bodies?.SetStones(stones);
        }

        // ---------------- the stand-in source ----------------
        // A few loose cobbles near where he stands when a world is laid, laid again once where the world then puts him (the crash world
        // sets him at its start after the camp is laid) while none has been taken. Real cobbles lie only on river gravel and at camp.
        static WoodFire laidFor; static readonly List<object> laid = new List<object>(); static Vector3 laidAt; static float laidS;
        static void LayStandIn(WoodFireRig rig, Transform me, System.Func<float, float, float> ground, float sceneS)
        {
            if (Lay == null) return;
            if (laidFor != rig.W) { laidFor = rig.W; laid.Clear(); laidS = sceneS; LayAt(me, ground); return; }
            if (sceneS - laidS > 60f || laid.Count == 0) return;
            var d = me.position - laidAt; d.y = 0f; if (d.magnitude < 25f) return;
            foreach (var t in laid) if (Lies == null || !Lies(t)) { laidS = -1e9f; return; } // one taken: they stay
            if (Unlay != null) foreach (var t in laid) Unlay(t);
            laid.Clear(); LayAt(me, ground); laidS = -1e9f; // once
        }
        static void LayAt(Transform me, System.Func<float, float, float> ground)
        {
            laidAt = me.position; var fwd = me.forward; fwd.y = 0f; fwd = fwd.sqrMagnitude > 0.01f ? fwd.normalized : Vector3.forward;
            int n = Mathf.Max(0, Mathf.RoundToInt(S.atStart)); var rng = new System.Random(n * 31 + 7);
            for (int i = 0; i < n; i++)
            {
                float yaw = 50f + 80f * i / Mathf.Max(1, n - 1) + (float)rng.NextDouble() * 10f, d = 2.2f + (float)rng.NextDouble() * 1.2f;
                Vector3 Spot(float turn, out bool floor) { var q = me.position + Quaternion.Euler(0f, yaw + turn, 0f) * fwd * d; q.y = ground(q.x, q.z); floor = GE.Survival.Core.SolidTop.Find(q, Mathf.Max(me.position.y, q.y) + 1f, q.y, out float top, me); if (floor) q.y = top; return q; }
                var at = Spot(0f, out bool onFloor); // FINDS-REST-1: on the floor where one is (the hull's), else on the snow as before
                // on a floor, never in a crate or behind a wall: a spot he has no clear line to turns 9 degrees on, to one side and the other
                if (onFloor) for (int k = 1; k <= 20 && Physics.Linecast(me.position + Vector3.up, at + Vector3.up * 0.15f, ~0, QueryTriggerInteraction.Ignore); k++) { var q = Spot((k % 2 == 1 ? 9f : -9f) * ((k + 1) / 2), out bool f); if (f) at = q; }
                var t = Lay(at, (float)rng.NextDouble() * 360f); if (t != null) laid.Add(t);
            }
            Debug.Log($"FIRE-ROCKS {laid.Count} loose cobbles laid near the start (stand-in source)");
        }
    }
}
