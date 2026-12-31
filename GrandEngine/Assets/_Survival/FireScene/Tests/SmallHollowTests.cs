using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.Snow;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GE.Survival.FireScene.Tests
{
    // SMALL-HOLLOW-1 (switch fire.small_hollow): a small fire's hollow on the game's own snow: the 0.5 m grid and the footprints' layer
    public class SmallHollowTests
    {
        const float Snow = 0.4f; static readonly Vector2 C = new Vector2(10.1f, 9.9f);
        GameObject go; SnowPrints prints; GroundData g; SnowField field; WoodFire w; WoodPiece stick;

        // the snow without the hollow's calls: the fire as it was
        sealed class Old : IWoodSnow, IWoodSnowRing, IWoodSnowRim
        {
            public GridWoodSnow S; public float SurfaceAt(Vector2 p) => S.SurfaceAt(p); public float Melt(Vector2 p, float r, float m) => S.Melt(p, r, m); public float ShelterAt(Vector2 p) => 0f;
            public void ClearRing(Vector2 p, float a, float b) => S.ClearRing(p, a, b); public void FeatherRim(Vector2 p, float a, float b) => S.FeatherRim(p, a, b);
        }

        [SetUp] public void Make() { FirePits.SmallOn = true; Ground(); }
        [TearDown] public void Drop() { FirePits.SmallOn = false; if (go) Object.DestroyImmediate(go); }
        void Ground(bool old = false, float len = 0.15f, int parts = 0)
        {
            if (go) Object.DestroyImmediate(go);
            g = new GroundData(Vector2.zero, 41, 41, 0.5f); for (int j = 0; j < 41; j++) for (int i = 0; i < 41; i++) g.SetGenerated(i, j, 0f, Snow, GroundKind.FrozenSoil);
            field = new SnowField(g, 2); go = new GameObject("prints"); prints = go.AddComponent<SnowPrints>(); prints.Bind(g, null, null, null, 5, 1.5f);
            Fire(old, len, parts);
        }
        // a stub, so the numbers alone say how wide it gets; long: a whole stick; burning parts: from its first end, 0 = all
        void Fire(bool old = false, float len = 0.15f, int parts = 0)
        {
            var s = new GridWoodSnow(field) { Prints = () => prints }; w = new WoodFire(new WoodFireSettings { throwP = 0f }) { Snow = old ? new Old { S = s } : (IWoodSnow)s };
            float y = s.SurfaceAt(C) + 0.01f; stick = w.MakeOf("stick", 2f, len, 0f, new Vector3(C.x - 0.5f * len, y, C.y), new Vector3(C.x + 0.5f * len, y, C.y)); w.Pieces.Add(stick);
            for (int i = 0; i < (parts > 0 ? parts : stick.S.Length); i++) { stick.S[i].S = SegState.Burning; stick.S[i].Heat = 1f; stick.S[i].Charred = true; }
            w.Step(0.1f, Vector2.right, 0f); Assert.AreEqual(1, w.Groups.Count, "one fire");
        }
        // the pits alone, half a second a step, at a heat we name
        void Burn(float s, float kw) { for (float t = 0f; t < s - 0.01f; t += 0.5f) { w.Groups[0].Kw = kw; w.Pits.Step(w, 0.5f, true); } }
        FirePits.Pit Pit => w.Pits.Near(C);
        float Top(float r) => prints.TopHeight(C.x + r, C.y);
        float[] Grid() { var a = new float[41 * 41]; for (int k = 0; k < a.Length; k++) a[k] = g.LooseAt(k % 41, k / 41) + 10f * g.PackedAt(k % 41, k / 41); return a; }

        [Test] public void OffIsTodaysPitCellForCell()
        {
            float[] Run(bool old) { Ground(old, 0.7f); for (float t = 0f; t < 60f; t += 0.1f) w.Step(0.1f, Vector2.right, 2f); return Grid(); }
            FirePits.SmallOn = false; var today = Run(true); float r = Pit.R; var off = Run(false);
            Assert.AreEqual(r, Pit.R, 0f); Assert.IsFalse(Pit.Hollow); Assert.GreaterOrEqual(r, 0.5f); for (int k = 0; k < off.Length; k++) Assert.AreEqual(today[k], off[k], 0f, $"cell {k}");
            Assert.AreEqual(g.SurfaceHeight(C.x, C.y), Top(0f), 0f, "nothing is pressed"); Assert.AreEqual(0f, w.Pits.Drop(w, C), 0f);
            FirePits.SmallOn = true; var on = Run(false); float d = 0f; for (int k = 0; k < on.Length; k++) d = Mathf.Max(d, Mathf.Abs(today[k] - on[k])); Assert.Greater(d, 0.1f, "on, the grid is another");
        }

        [Test] public void AStickMeltsASmallHollowThatGrowsAndStops()
        {
            var was = Grid(); Assert.AreEqual(Snow, g.LooseDepth(C.x, C.y), 1e-3f, "all loose");
            Burn(0.5f, 1f); Assert.IsTrue(Pit.Hollow); Assert.AreEqual(0.1f, Pit.R, 0.002f, "it starts small"); Assert.Less(Pit.Depth, 0.01f, "it does not drop at once");
            Burn(29.5f, 1f); Assert.AreEqual(0.5f * Snow, Pit.Depth, 0.01f, "half way down in 30 s");
            Burn(31f, 1f); Assert.AreEqual(0f, Top(0f), 0.004f, "through the loose snow in a minute");
            Burn(120f, 1f); Assert.AreEqual(0.25f, Pit.R, 0.002f, "0.25 m in 3 minutes"); Burn(600f, 1f); Assert.AreEqual(0.25f, Pit.R, 0.002f, "and no more");
            Assert.AreEqual(Snow, Top(0.45f), 1e-3f, "the snow 0.45 m off stands"); var now = Grid(); for (int k = 0; k < now.Length; k++) Assert.AreEqual(was[k], now[k], 0f, "the 0.5 m grid is left alone");
        }

        [Test] public void TheWoodSeesTheHollowThatIsDrawn()
        {
            Burn(100f, 1.6f); float worst = 0f;
            for (float x = -0.7f; x < 0.71f; x += 0.1f) for (float z = -0.7f; z < 0.71f; z += 0.1f)
            { float px = Mathf.Round((C.x + x) * 10f) / 10f, pz = Mathf.Round((C.y + z) * 10f) / 10f; worst = Mathf.Max(worst, Mathf.Abs(g.SurfaceHeight(px, pz) - w.Pits.Drop(w, new Vector2(px, pz)) - prints.TopHeight(px, pz))); }
            Assert.Less(worst, 0.008f);
        }

        [Test] public void AWholeBurningStickSinksAndATorchDoesNotHangOverADeepHole()
        {
            Ground(false, 0.7f); Burn(0.5f, 1f); Assert.AreEqual(0.35f, Pit.R, 0.06f, "as wide as the stick burns"); Burn(65f, 1f); Assert.AreEqual(Snow, Pit.Depth, 0.01f);
            Ground(false, 0.7f, 1); Burn(65f, 1f); Assert.AreEqual(0.35f, Pit.R, 0.06f, "a torch lies in the middle of it"); Assert.AreEqual(C.x, Pit.At.x, 0.03f); Assert.AreEqual(Snow, Pit.Depth, 0.01f);
            Ground(false, 1.6f, 1); Burn(200f, 1f); Debug.Log($"SMALL-HOLLOW long one: R {Pit.R:0.00} D {Pit.Depth:0.000}"); Assert.IsTrue(Pit.Hollow); Assert.AreEqual(0.06f, Pit.Depth, 0.005f, "its cold end lies on the edge");
            for (int i = 1; i < stick.S.Length; i++) stick.S[i].S = SegState.Ash; Burn(70f, 1f); Assert.AreEqual(Snow, Pit.Depth, 0.01f, "burnt short it sinks in");
        }

        // the profile he sees, every half second, from a stick to a campfire; the largest move of any drawn point, and of the hole's width
        string when;
        void Grow(float toPitS, out float step, out float wide, out float kwAt, out float left)
        {
            Ground(); w.Set.hollowToPitS = toPitS; step = wide = 0f; kwAt = 0f; left = 0f; const int N = 25; var last = new float[N]; float lastW = 0f; for (int k = 0; k < N; k++) last[k] = Top(k * 0.1f); when = ""; float gone = 0f;
            for (float t = 0f; t < 420f; t += 0.5f)
            {
                float kw = Mathf.Min(6f, 0.5f + t * 0.02f); bool was = Pit != null && Pit.Hollow; Burn(0.5f, kw); if (kwAt == 0f && Pit.Turn > 0f) kwAt = kw;
                float wd = 0f; for (int k = 0; k < N; k++) { float y = Top(k * 0.1f); if (Mathf.Abs(y - last[k]) > step) { step = Mathf.Abs(y - last[k]); when = $"at {t:0.0} s, {k * 0.1f:0.0} m out, {(Pit.Hollow ? $"hollow turned {Pit.Turn:0.00}" : "pit")} R {Pit.R:0.00}, over at {gone:0.0} s"; } last[k] = y; }
                float half = 0.5f * (Snow + last[0]); for (int k = 1; k < N; k++) if (last[k] >= half) { wd = (k - (last[k] - half) / Mathf.Max(1e-4f, last[k] - last[k - 1])) * 0.1f; break; }
                if (last[0] < Snow - 0.05f) { if (lastW > 0f) wide = Mathf.Max(wide, Mathf.Abs(wd - lastW)); lastW = wd; }
                if (was && !Pit.Hollow) gone = t; if (was && !Pit.Hollow) left = Mathf.Abs(Top(0f) - g.FirmHeight(C.x, C.y));
            }
        }
        [Test] public void AGrowingFireGoesOverIntoTodaysPitWithNoJump()
        {
            Grow(60f, out float step, out float wide, out float kw, out float left);
            Debug.Log($"SMALL-HOLLOW goes over at {kw:0.00} kW; largest move of a drawn point in half a second {step * 1000f:0.0} mm, of the hole's half width {wide * 1000f:0.0} mm; the largest {when}");
            Assert.AreEqual(2.5f, kw, 0.02f); Assert.IsFalse(Pit.Hollow); Assert.Greater(Pit.R, 0.5f, "today's pit, today's rule"); Assert.Less(step, 0.02f, "no jump down"); Assert.Less(wide, 0.05f, "no jump out"); Assert.Less(left, 0.005f, "the floor is the ground, not under it");
            for (float r = 0f; r < 0.5f; r += 0.1f) Assert.AreEqual(0f, Top(r), 0.03f, $"bare ground {r:0.0} m from the middle, as today");
            // the check can fail: gone over at once, it jumps
            Grow(0.01f, out float jump, out _, out _, out _); Debug.Log($"SMALL-HOLLOW gone over at once: {jump * 1000f:0} mm"); Assert.Greater(jump, 0.05f);
        }
        [Test] public void AFireBornHotIsTodaysPit() { Burn(0.5f, 2.6f); Assert.IsFalse(Pit.Hollow); Assert.GreaterOrEqual(Pit.R, 0.5f); Assert.AreEqual(0f, g.LooseDepth(C.x, C.y), 0.2f); }

        [Test] public void AwayAndNearGiveTheSameHollow()
        {
            foreach (float s in new[] { 40f, 200f })
            {
                Ground(); Burn(10f, 1.4f); Burn(s, 1.4f); float r = Pit.R, d = Pit.Depth, t0 = Top(0f), t1 = Top(0.3f);
                Ground(); Burn(10f, 1.4f); w.Pits.Away(w, C, 1.4f, s);
                Assert.AreEqual(r, Pit.R, 0.005f, $"{s} s: as wide"); Assert.AreEqual(d, Pit.Depth, 0.005f, "as deep"); Assert.AreEqual(t0, Top(0f), 0.005f); Assert.AreEqual(t1, Top(0.3f), 0.01f);
            }
        }
        [Test] public void AfterALoadTheHollowIsReadFromTheSnow()
        {
            Burn(200f, 1f); float r = Pit.R, d = Pit.Depth; Fire(); Assert.AreEqual(0f, w.Pits.Drop(w, C), 0f, "a new fire knows of none"); w.Pits.Found(w, C);
            Assert.AreEqual(d, w.Pits.Drop(w, C), 0.005f); Assert.AreEqual(r, Pit.R, 0.05f); w.Pits.Found(w, C); Assert.AreEqual(1, w.Pits.Pits.Count, "once"); Burn(5f, 1f); Assert.AreEqual(1, w.Pits.Pits.Count, "lit again, the same hollow"); Assert.AreEqual(d, Pit.Depth, 0.005f);
        }
        [Test] public void SnowThatFallsInItCoversTheWoodAndMeltsAtTheFiresOwnRate()
        {
            Burn(100f, 1f); float d = Pit.Depth, floor = g.SurfaceHeight(C.x, C.y) - w.Pits.Drop(w, C);
            for (int j = 0; j < 41; j++) for (int i = 0; i < 41; i++) g.AddSnow(i, j, 0.05f);
            Burn(5f, 1f); Assert.AreEqual(floor + 0.05f, g.SurfaceHeight(C.x, C.y) - w.Pits.Drop(w, C), 0.003f, "a load thrown in lies on the wood"); Assert.AreEqual(d, Pit.Depth, 0.003f, "it is not sunk through");
            Assert.IsTrue(w.Pits.Took(C, 0.02f)); Burn(1f, 1f); Assert.AreEqual(d + 0.02f, Pit.Depth, 0.003f, "the wood's melt takes it"); w.Pits.Took(C, 1f); Burn(1f, 1f); Assert.AreEqual(d + 0.05f, Pit.Depth, 0.003f, "and no more than fell");
        }

        // every press draws tiles again in its frame: ten fires dropped together take turns, and each keeps its half-second beat
        sealed class Counts : IWoodSnow, IWoodSnowRing, IWoodSnowRim, IWoodSnowBowl
        {
            public GridWoodSnow S; public int Now; public readonly System.Collections.Generic.Dictionary<Vector2, int> Each = new System.Collections.Generic.Dictionary<Vector2, int>();
            public float SurfaceAt(Vector2 p) => S.SurfaceAt(p); public float Melt(Vector2 p, float r, float m) => S.Melt(p, r, m); public float ShelterAt(Vector2 p) => 0f;
            public void ClearRing(Vector2 p, float a, float b) => S.ClearRing(p, a, b); public void FeatherRim(Vector2 p, float a, float b) => S.FeatherRim(p, a, b);
            public float LooseAt(Vector2 p) => S.LooseAt(p); public float BowlAt(Vector2 p, out float r) => S.BowlAt(p, out r); public float Sink(Vector2 p, float a, float b, float c, float d, float e) => S.Sink(p, a, b, c, d, e);
            public bool Bowl(Vector2 p, float r, float d, float e) { Now++; Each.TryGetValue(p, out int n); Each[p] = n + 1; return S.Bowl(p, r, d, e); }
        }
        [Test] public void ManyFiresPressInTurnEachAtItsOwnBeat()
        {
            var c = new Counts { S = new GridWoodSnow(field) { Prints = () => prints } }; w = new WoodFire(new WoodFireSettings { throwP = 0f }) { Snow = c };
            for (int k = 0; k < 10; k++)
            {
                float x = 4f + 2.5f * (k % 5), z = k < 5 ? 6f : 13f, y = c.SurfaceAt(new Vector2(x, z)) + 0.01f; var p = w.MakeOf("stick", 2f, 0.15f, 0f, new Vector3(x - 0.075f, y, z), new Vector3(x + 0.075f, y, z)); w.Pieces.Add(p);
            }
            int most = 0, all = 0; const int Steps = 400;
            for (int t = 0; t < Steps; t++)
            {
                foreach (var p in w.Pieces) for (int i = 0; i < p.S.Length; i++) { p.S[i].Kg = p.S[i].Kg0; p.S[i].S = SegState.Burning; p.S[i].Heat = 1f; p.S[i].Charred = true; }
                c.Now = 0; w.Step(0.1f, Vector2.right, 0f); most = Mathf.Max(most, c.Now); all += c.Now;
            }
            int live = 0; foreach (var p in w.Pits.Pits) if (p.Live && p.Hollow) live++; Debug.Log($"SMALL-HOLLOW ten fires: {live} hollows, {all} presses in {Steps} steps, at most {most} in one step");
            Assert.AreEqual(10, live); Assert.LessOrEqual(most, 2, "never all in one step"); Assert.AreEqual(10, c.Each.Count);
            foreach (var n in c.Each.Values) Assert.AreEqual(Steps / 5, n, 5, "each about every half second");
            foreach (var p in w.Pits.Pits) Assert.AreEqual(p.Depth, Snow - prints.TopHeight(p.At.x, p.At.y), 0.01f, "drawn as deep as it is");
        }

        // a stick does not sink by itself: its pieces go down with the floor
        [Test] public void TheStickLiesOnTheHollowsFloor()
        {
            Ground(false, 0.7f); Scene scene = default; WoodBodies.SceneMaker = () => { scene = EditorSceneManager.NewPreviewScene(); return scene; };
            try
            {
                float Floor(float x, float z) => g.SurfaceHeight(x, z) - w.Pits.Drop(w, new Vector2(x, z));
                var b = new WoodBodies(w, Floor, () => null, Floor); ((GridWoodSnow)w.Snow).Moved = (x0, z0, x1, z1) => b.Rest.MarkBox(x0, z0, x1, z1);
                b.Sync(); b.Put(stick, true); float y0 = stick.Mid.y; void Go(float s) { for (float t = 0f; t < s; t += 0.5f) { Burn(0.5f, 1f); for (int k = 0; k < 25; k++) b.Fixed(0.02f); } }
                Go(200f); string at = $"A {stick.A.y:0.000} mid {stick.Mid.y:0.000} B {stick.B.y:0.000}, floor {Floor(stick.Mid.x, stick.Mid.z):0.000}, hollow R {Pit.R:0.00} D {Pit.Depth:0.00}, gap {b.Of(stick).GapBelow(1f):0.000}, moved {(stick.Mid - new Vector3(C.x, y0, C.y)).magnitude:0.00}";
                Debug.Log("SMALL-HOLLOW stick: " + at); Assert.Less(b.Of(stick).GapBelow(1f), 0.03f, at); Assert.Less(Mathf.Min(stick.A.y, stick.B.y), y0 - 0.15f, at);
            }
            finally { WoodBodies.SceneMaker = null; if (scene.IsValid()) EditorSceneManager.ClosePreviewScene(scene); }
        }
    }
}
