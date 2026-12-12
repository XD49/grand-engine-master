using System.Collections;
using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.Snow;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.FireScene.EditorTools
{
    // Gate leg 15: the director's question pack (pictures only, no rules). The pictures the other legs already take are reused
    // (12 shelter, 13 forest at 5 and 10 m/s and the snowed crowns, 14c ring vs open); this leg adds the missing ones:
    // 15a the forest stand at 5 min in calm (the same stand and seed as leg 13), 15b one shovel load landing on a campfire
    // (before / after, a 1.75 m grey figure beside it for scale), 15c the pile's comeback (dug out: at 0 s and 60 s).
    public static partial class WoodFireGate
    {
        static bool packOnly;
        public static void RunPack() { snowOnly = true; packOnly = true; Run(); } // leg 15 alone: the director's pack pictures (about 5 min)

        static IEnumerator PackLeg(WoodFireRig r)
        {
            Wind(0f); O.Snow.SetWeatherNow(WeatherKind.Calm); Wind(0f); yield return Ticks(5); yield return CalibratePitch();
            // 15a: the leg 13 stand (seed 3, 4 + 3 + 3 rows of 10, 6 m and 12 m firebreaks, lit along its upwind edge) in calm, at 5 min
            {
                var east = Vector2.right; float y0 = Body.position.y; var origin = new Vector3(Body.position.x - 33f, y0, Body.position.z - 18f);
                var f = new ForestStand(r.W.Set, null, 3); float x = 0f; int[] rows = { 4, 3, 3 }; float[] gaps = { 6f, 12f };
                for (int b = 0; b < 3; b++) { for (int row = 0; row < rows[b]; row++, x += 4f) for (int c = 0; c < 10; c++) f.Add(origin + new Vector3(x, 0f, c * 4f), 0.4f, 7f, 0.1f, 0f); if (b < 2) x += gaps[b] - 4f; }
                for (int c = 0; c < 10; c++) f.Light(c);
                for (float t = 0f; t < 300f - 1e-3f; t += 0.5f) f.Tick(0.5f, east, 0f, 0f);
                var poles = MakePoles(f); var mid = origin + new Vector3(x * 0.5f, 0f, 18f); mid.y = O.Snow.Field.Data.SurfaceHeight(mid.x, mid.z);
                yield return TopDown(r, mid, 48f, "15a_forest_calm_05min", $"calm, 5 min: {Counts(f)}");
                poles.Clear();
            }
            // 15b: one shovel load on a campfire, by real keys
            {
                r.Setup(); yield return Ticks(10); Wind(0f);
                r.W.Pieces.RemoveAll(p => !p.Held && Vector2.Distance(Xz(p.Mid), Xz(r.CampAt)) < 1.3f);
                var fwd = Body.forward; fwd.y = 0f; fwd.Normalize(); var side = Vector3.Cross(Vector3.up, fwd);
                var at = Body.position + fwd * 2.2f; ResetSnow(O.Snow.Field, at, 6f, 0.3f); yield return Ticks(3);
                at.y = Surf(at); var mine = BuildFire(r, at, "campfire");
                Time.captureDeltaTime = 0.2f; float till = r.SceneS + 60f; while (r.SceneS < till) yield return Ticks(1); Time.captureDeltaTime = 1f / 30f;
                var man = Figure(OnSnow(at - side * 1.1f + fwd * 0.3f));
                yield return SideStill(r, at, fwd, side, "15b_load_before", $"campfire before: {Fires(r)}");
                yield return Tap(Key.Digit1); float load = 0f; yield return Load(at - fwd * 1.6f + side * 1.2f, at, (l, h) => load = l);
                yield return Ticks(30);
                Log($"15b one load: {load:0.00} m3; {Dome(at, out _)}; {SnowOn(r, mine, at)} | flames {Flames(mine)}");
                yield return SideStill(r, at, fwd, side, "15b_load_after", $"one load ({load:0.00} m3) on it");
                Object.DestroyImmediate(man);
            }
            // 15c: the 20-piece pile smothered (a 1.2 m dome of loose snow laid by the gate, as the shovel leaves it), then dug
            // out (the gate clears the snow off it): at 0 s and at 60 s
            {
                r.Setup(); yield return Ticks(10); Wind(0f);
                r.W.Pieces.RemoveAll(p => !p.Held && Vector2.Distance(Xz(p.Mid), Xz(r.CampAt)) < 1.3f);
                var fwd = Body.forward; fwd.y = 0f; fwd.Normalize(); var side = Vector3.Cross(Vector3.up, fwd);
                var at = Body.position + fwd * 2.2f; ResetSnow(O.Snow.Field, at, 6f, 0.3f); yield return Ticks(3);
                at.y = Surf(at); var mine = BuildFire(r, at, "pile");
                Time.captureDeltaTime = 0.2f; float till = r.SceneS + 60f; while (r.SceneS < till) yield return Ticks(1);
                Snow(at, 1.6f, 1.2f, false); till = r.SceneS + 60f; while (r.SceneS < till) yield return Ticks(1); Time.captureDeltaTime = 1f / 30f;
                Log($"15c pile 60 s under 1.2 m: {SnowOn(r, mine, at)} | flames {Flames(mine)} | {Fires(r)}");
                Snow(at, 1.3f, 0f, true); yield return Ticks(3);
                Log($"15c dug out, 0 s: {SnowOn(r, mine, at)} | flames {Flames(mine)} | {Fires(r)}");
                yield return SideStill(r, at, fwd, side, "15c_comeback_00s", "pile dug out, 0 s");
                Time.captureDeltaTime = 0.2f; till = r.SceneS + 60f; while (r.SceneS < till) yield return Ticks(1); Time.captureDeltaTime = 1f / 30f;
                Log($"15c dug out, 60 s: {SnowOn(r, mine, at)} | flames {Flames(mine)} | {Fires(r)}");
                yield return SideStill(r, at, fwd, side, "15c_comeback_60s", "pile dug out, 60 s");
            }
            O.Snow.SetWeatherNow(WeatherKind.Calm); Wind(0f); r.Setup(); yield return Ticks(5);
        }
        // a plain grey 1.75 m figure standing on p (shots only, no collider)
        static GameObject Figure(Vector3 p)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Capsule); g.name = "gate figure 1.75 m"; Object.DestroyImmediate(g.GetComponent<Collider>());
            g.GetComponent<Renderer>().sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = new Color(0.45f, 0.45f, 0.47f) };
            g.transform.localScale = new Vector3(0.45f, 0.875f, 0.45f); g.transform.position = p + Vector3.up * 0.875f; return g;
        }
        // loose snow: a dome `h` high in the middle over radius R (add), or all snow within R cleared (clear)
        static void Snow(Vector3 at, float R, float h, bool clear)
        {
            var d = O.Snow.Field.Data; d.Nearest(at.x - R, at.z - R, out int i0, out int j0); d.Nearest(at.x + R, at.z + R, out int i1, out int j1);
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                float m = Vector2.Distance(Xz(d.PointAt(i, j)), Xz(at)); if (m >= R) continue;
                if (clear) d.SetSnow(i, j, 0f, 0f); else d.SetSnow(i, j, d.LooseAt(i, j) + h * (1f - m * m / (R * R)), d.PackedAt(i, j));
            }
            d.MarkSnowChanged(i0, j0, i1, j1);
        }
    }
}
