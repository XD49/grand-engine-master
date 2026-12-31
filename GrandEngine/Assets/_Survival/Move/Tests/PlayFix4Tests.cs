using System;
using GE.Survival.Core;
using GE.Survival.Swarm;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Move.Tests
{
    // PLAY-FIX-4 (the director 12-31): the loose snow takes half of the speed it took, a load 30 % of what it took. Speed only
    public sealed class PlayFix4Tests
    {
        static MoveSettings S(float snow, float load) { var s = UnityEngine.Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<MoveSettings>("Assets/_Survival/Move/Settings/MoveSettings.asset")); s.ground.snowLossShare = snow; s.windLoad.lossShare = load; return s; }
        static float Row(string name) { foreach (var l in System.IO.File.ReadAllLines(System.IO.Path.Combine(Application.streamingAssetsPath, "Balance", "numbers.csv"))) if (l.StartsWith(name + ",")) return float.Parse(l.Split(',')[1], System.Globalization.CultureInfo.InvariantCulture); return float.NaN; }

        struct Got { public float Speed, Run, Snow, Hold, Load; public bool Sprint; }
        // one body on flat ground under so much loose snow, with a load; asset numbers; what the walk rule gives him
        static Got Step(MoveSettings s, MoverSpec spec, float loose, float kg, bool shoes = false)
        {
            var go = new GameObject("play fix 4"); try
            {
                int n = 41; var d = new GroundData(Vector2.zero, n, n, 0.5f);
                for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) d.SetGenerated(i, j, 0f, loose, GroundKind.FrozenSoil);
                go.transform.position = new Vector3(10f, 0f, 10f); go.AddComponent<CharacterController>(); var w = go.AddComponent<Walker>(); w.Ground = d; w.SetLoad(go, kg);
                var b = go.AddComponent<MoveBody>(); b.Settings = s; b.Spec = spec; b.Data = d; b.Snowshoes = shoes;
                var st = new WalkStep(); b.Step(w, Vector3.forward, false, 0.02f, ref st); var g = new Got { Speed = st.Target.magnitude, Snow = b.SnowShare, Hold = b.SnowHold, Load = b.LoadShare };
                st = new WalkStep(); b.Step(w, Vector3.forward, true, 0.02f, ref st); g.Run = st.Target.magnitude; g.Sprint = st.Sprinting; return g;
            }
            finally { UnityEngine.Object.DestroyImmediate(go); }
        }
        static readonly float[] Depths = { 0f, 0.02f, 0.05f, 0.15f, 0.3f, 0.45f, 0.6f, 0.75f, 1f, 1.4f };
        static readonly float[] Loads = { 0f, 10f, 20f, 30f, 45f, 80f };

        [Test] public void OneIsExactlyTheOldRule()
        {
            var s = S(1f, 1f); for (int i = 0; i <= 1024; i++) Assert.AreEqual(i * 0.0009765625f, MoveRules.Less(i * 0.0009765625f, 1f), 0f, "a share of 1 gives back the very same number");
            foreach (float d in Depths) foreach (float kg in Loads)
            {
                var g = MoveRules.Ground(s.ground, s.player, d, GroundKind.FrozenSoil); float was = MoveRules.Combine(s.windLoad, g.Speed, 1f, MoveRules.LoadShare(s.windLoad, kg));
                var got = Step(s, s.player, d, kg); Assert.AreEqual(g.Speed, got.Snow, 1e-5f, $"{d} m (the ground gives its depth back rounded)"); Assert.AreEqual(MoveRules.LoadShare(s.windLoad, kg), got.Load, 0f, $"{kg} kg"); Assert.AreEqual(s.player.walkSpeed * s.climb.walkSpeedMul * was, got.Speed, 1e-5f, $"{d} m, {kg} kg (the last digit is the order of the products)"); Assert.AreEqual(got.Snow, got.Hold, 0f);
            }
        }

        [Test] public void EachLossOnceAndTheSpeedOnly()
        {
            var a = S(1f, 1f); var b = S(0.5f, 0.3f);
            foreach (float d in Depths) foreach (float kg in Loads)
            {
                var was = Step(a, a.player, d, kg); var now = Step(b, b.player, d, kg); string at = $"{d} m, {kg} kg";
                Assert.AreEqual((1f - was.Snow) * 0.5f, 1f - now.Snow, 1e-5f, at); Assert.AreEqual((1f - was.Load) * 0.3f, 1f - now.Load, 1e-5f, at);
                Assert.AreEqual(b.player.walkSpeed * b.climb.walkSpeedMul * now.Snow * now.Load, now.Speed, 1e-5f, at + ": the two and nothing else");
                Assert.AreEqual(was.Hold, now.Hold, 0f, "a dive's length as before"); Assert.AreEqual(was.Sprint, now.Sprint, "where he may run as before, " + at);
                var g0 = MoveRules.Ground(b.ground, b.player, d, GroundKind.FrozenSoil); var g1 = MoveRules.Ground(b.ground, b.player, d, GroundKind.FrozenSoil, 0.5f); Assert.AreEqual(g0.Effort, g1.Effort); Assert.AreEqual(g0.CanRun, g1.CanRun); Assert.AreEqual(g0.Plough, g1.Plough); Assert.AreEqual(g0.Deep, g1.Deep);
            }
            foreach (var k in new[] { GroundKind.Rock, GroundKind.Rubble, GroundKind.Ice }) Assert.AreEqual(MoveRules.Ground(b.ground, b.player, 0f, k).Speed, MoveRules.Ground(b.ground, b.player, 0f, k, 0.5f).Speed, "bare ground is no snow");
        }

        [Test] public void SnowshoesStillGainOnTop()
        {
            var b = S(0.5f, 0.3f); foreach (float d in new[] { 0.3f, 0.45f, 0.75f }) Assert.Greater(Step(b, b.player, d, 0f, true).Speed, Step(b, b.player, d, 0f).Speed + 0.01f, $"{d} m");
        }

        sealed class Host : IGroundHost
        {
            public bool Ready => true; public GroundData Ground => null; public GroundChunks Chunks => null; public Walker Player { get; set; } public FollowCamera Camera => null; public Vector3 StartPoint => default; public LookSettings Look => null; public Material GroundMaterial => null;
            public event Action WindowMoved { add { } remove { } }
        }
        // the machines ask his snow rule for their own snow (SwarmGround), and the tall walker and the box walk by the same body: none of them gains
        [Test] public void TheMachinesDoNotGain()
        {
            var a = S(1f, 1f); var b = S(0.5f, 0.3f); var go = new GameObject("machines"); try
            {
                var w = go.AddComponent<Walker>(); var mb = go.AddComponent<MoveBody>(); var g = new SwarmGround(new Host { Player = w });
                foreach (float d in Depths)
                {
                    mb.Settings = a; mb.Spec = a.player; float was = g.SnowRuleAt(d); mb.Settings = b; mb.Spec = b.player; Assert.AreEqual(was, g.SnowRuleAt(d), 0f, $"a machine in {d} m");
                    foreach (float kg in Loads) { Assert.AreEqual(Step(a, a.tallWalker, d, kg).Speed, Step(b, b.tallWalker, d, kg).Speed, 0f); Assert.AreEqual(Step(a, a.box, d, kg).Speed, Step(b, b.box, d, kg).Speed, 0f); }
                }
            }
            finally { UnityEngine.Object.DestroyImmediate(go); }
        }

        // the table for the report, with the numbers of his sheet: walking on the flat, no wind. The sledge: (15 kg + its load) x (0.06 + 0.3 x loose snow under it, m), LoopSettings' numbers
        [Test] public void TheTable()
        {
            float sn = Row("move.snow_loss_share"), lo = Row("haul.loss_share"); Assert.That(sn, Is.EqualTo(0.5f)); Assert.That(lo, Is.EqualTo(0.3f));
            var a = S(1f, 1f); var b = S(sn, lo);
            foreach (float d in new[] { 0f, 0.15f, 0.3f, 0.45f, 0.75f }) foreach (var (what, kg) in new[] { ("hands empty", 0f), ("a log of 25 kg in the arms", 25f), ("a log of 45 kg in the arms", 45f), ("a sledge with 100 kg", 115f * (0.06f + 0.3f * d)), ("a sledge with 200 kg", 215f * (0.06f + 0.3f * d)) })
            {
                var x = Step(a, a.player, d, kg); var y = Step(b, b.player, d, kg);
                Debug.Log($"PLAYFIX4 {d * 100f:0} cm loose; {what} (counts {kg:0} kg); before {x.Speed:0.00} m/s; after {y.Speed:0.00} m/s; run {(x.Sprint ? $"{x.Run:0.00} to {y.Run:0.00}" : "no")}"); Assert.GreaterOrEqual(y.Speed, x.Speed);
            }
        }
    }
}
