using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Move.Tests
{
    // CRUSTWALK: the generated packed crust (PACKED-BASE) is firm ground. The footprint read must not take it for trodden-down
    // loose snow (it read 15 cm of bare crust as 38 cm of loose: x0.53 speed with no sink drawn).
    public class CrustWalkTests
    {
        static MoveSettings S() => ScriptableObject.CreateInstance<MoveSettings>();
        static GroundData Flat(float snow, float crust, int n = 41)
        {
            var d = new GroundData(Vector2.zero, n, n, 0.5f);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { d.SetGenerated(i, j, 0f, snow, GroundKind.FrozenSoil); d.SetGeneratedPacked(i, j, crust); }
            return d;
        }
        static (float read, float speed) Read(MoveSettings s, GroundData d, GameObject go, System.Action<MovePack, SnowPrints> before = null)
        {
            var pr = go.AddComponent<SnowPrints>(); pr.Bind(d, null, null, null, 5, (1f - s.pack.density) / s.pack.density);
            var pack = new MovePack(d); before?.Invoke(pack, pr);
            var b = go.AddComponent<MoveBody>(); b.Settings = s; b.Spec = s.player; b.Pack = pack; b.Prints = pr; b.Data = d;
            float read = b.FootLoose(new Vector3(10f, 0f, 10f), Vector3.forward);
            return (read, MoveRules.Ground(s.ground, s.player, read, GroundKind.FrozenSoil).Speed);
        }

        [Test] public void TheSameLooseSnowWithAndWithoutACrustGivesTheSameSpeed()
        {
            var s = S(); var a = new GameObject("noCrust"); var c = new GameObject("crust");
            try
            {
                foreach (float loose in new[] { 0.12f, 0.3f, 0.45f, 0.7f })
                {
                    var without = Read(s, Flat(loose, 0f), a); var with = Read(s, Flat(loose + 0.26f, 0.26f), c);
                    Assert.AreEqual(loose, with.read, 0.005f, $"{loose} m loose on a crust reads as the loose snow");
                    Assert.AreEqual(without.speed, with.speed, 1e-4f, $"{loose} m loose: same speed with and without the crust");
                    Object.DestroyImmediate(a.GetComponent<MoveBody>()); Object.DestroyImmediate(a.GetComponent<SnowPrints>());
                    Object.DestroyImmediate(c.GetComponent<MoveBody>()); Object.DestroyImmediate(c.GetComponent<SnowPrints>());
                }
            }
            finally { Object.DestroyImmediate(a); Object.DestroyImmediate(c); Object.DestroyImmediate(s); }
        }

        [Test] public void BareCrustIsWalkedAtFullSpeed()
        {
            var s = S(); var go = new GameObject("bare");
            try
            {
                var d = Flat(0.15f, 0.15f); var r = Read(s, d, go);
                Assert.AreEqual(0f, r.read, 0.005f); Assert.AreEqual(1f, r.speed, 1e-4f);
                Assert.AreEqual(0f, d.LooseDepth(10f, 10f), 1e-4f, "the body sinks the same as the speed rule reads: nothing");
            }
            finally { Object.DestroyImmediate(go); Object.DestroyImmediate(s); }
        }

        // a trail trodden into loose snow on a crust still reads as the trail (pressed = packing over the crust)
        [Test] public void ATrailOnTheCrustStillReadsAsTheTrail()
        {
            var s = S(); var go = new GameObject("trail");
            try
            {
                var d = Flat(0.6f, 0.15f); float r = s.player.radius * s.player.trackShare;
                var t = Read(s, d, go, (pack, pr) => { for (float z = 3f; z <= 17f; z += 0.05f) { pack.Pass(s.pack, 0, 10f, z, r, z); pr.PressDisc(10f, z, r, d.FirmHeight(10f, z)); } });
                Assert.Less(t.read, 0.45f * 0.8f, "the trodden trail reads shallower than the untouched loose snow beside it");
            }
            finally { Object.DestroyImmediate(go); Object.DestroyImmediate(s); }
        }
    }
}
