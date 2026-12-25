using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Snow.Tests
{
    // ONE-WORLD-1 (the NaN of the director's play, 12-25): the physics can give a hit on a mesh wall a hair PAST the ray's reach.
    // The shelter rule then took the root of a negative number: NaN, which went through wind, chill and felt cold into his warmth for good.
    // A hit at the very end of the reach shelters 0, as it does one hair nearer; it is never NaN.
    public class RayReachEdgeTests
    {
        [Test]
        public void A_hit_a_hair_past_the_reach_shelters_nothing_and_is_never_NaN()
        {
            var f = new FeltSettings { rays = 1 }; // the middle ray only: the wall straight upwind
            var g = new GroundData(Vector2.zero, 5, 5, 0.25f); for (int j = 0; j < 5; j++) for (int i = 0; i < 5; i++) g.SetGenerated(i, j, 0f, 0f, GroundKind.FrozenSoil);
            var go = new GameObject("a mesh wall"); var m = new Mesh();
            m.vertices = new[] { new Vector3(0f, -10f, -10f), new Vector3(0f, 10f, -10f), new Vector3(0f, 10f, 10f), new Vector3(0f, -10f, 10f) }; m.triangles = new[] { 0, 1, 2, 0, 2, 3, 0, 2, 1, 0, 3, 2 }; m.RecalculateBounds();
            var mc = go.AddComponent<MeshCollider>(); mc.sharedMesh = m;
            int asked = 0, past = 0, nan = 0, pastNotZero = 0; float worst = 0f;
            try
            {
                foreach (var wallAt in new[] { new Vector3(-54.2f, 18.8f, -127f), new Vector3(133.7f, 41.3f, 260.4f), new Vector3(-310.3f, 7.1f, 12.9f) })
                    for (int tilt = 0; tilt < 6; tilt++)
                    {
                        go.transform.SetPositionAndRotation(wallAt, Quaternion.Euler(tilt * 4.3f, tilt * 7.9f, tilt * 2.1f)); go.transform.localScale = new Vector3(1f, 0.37f + tilt * 0.21f, 1.9f - tilt * 0.13f); /* a hull wall: leaning, its mesh scaled */ Physics.SyncTransforms();
                        for (int k = 0; k < 400; k++)
                        {
                            // he stands a ray's length (to a few millionths less) downwind of the wall; the wind blows toward +x
                            float scale = 1f - 5e-6f * (k / 399f); var at = wallAt + new Vector3(f.rayReach * scale, -f.bodyRayHighM, 0f); // the high ray goes through the wall's own middle point, the reach * scale away
                            var o = at + Vector3.up * f.bodyRayHighM; bool hitPast = mc.Raycast(new Ray(o, Vector3.left), out var rh, f.rayReach) && rh.distance > f.rayReach;
                            float s = SnowRig.Rays(f, g, at, new Vector2(1f, 0f), f.bodyRayHighM, f.bodyRayHighM, mc); asked++; // both rays at the one height: the wall leans, a lower ray would meet it nearer and shelter for real
                            if (float.IsNaN(s)) nan++; if (hitPast) { past++; worst = Mathf.Max(worst, rh.distance - f.rayReach); if (!(s <= 1e-3f)) pastNotZero++; }
                            Assert.IsTrue(s >= 0f && s <= 1f, $"shelter {s} at scale {scale:R}: a number from 0 to 1 at every place");
                        }
                    }
            }
            finally { Object.DestroyImmediate(go); Object.DestroyImmediate(m); }
            Assert.AreEqual(0, nan, $"NaN {nan} of {asked}");
            Assert.Greater(past, 0, $"the test must meet the case: no hit past the reach in {asked} asks (the physics changed? find the case again)");
            Assert.AreEqual(0, pastNotZero, $"a hit past the reach (up to {worst * 1000f:0.000} mm past) shelters 0");
            Debug.Log($"RayReachEdge: {asked} asked, {past} hits past the reach (the farthest {worst * 1000f:0.0000} mm past), NaN {nan}");
        }
    }
}
