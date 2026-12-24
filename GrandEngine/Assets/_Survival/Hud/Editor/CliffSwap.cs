using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Camp;
using GE.Survival.One;
using GE.Survival.Playground;
using GE.Survival.Snow;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // CLIFF-PG-1: at which distance does the change from near to far pieces show? The game's own light and day fog, and the same without fog.
    // The near and the far picture are drawn in the same frame, so nothing else can differ. The land is swapped for flat snow with a slope up to the foot.
    // -executeMethod GE.Survival.Hud.EditorTools.HudGate.CliffSwap
    public static partial class HudGate
    {
        public static void CliffSwap()
        {
            cLine = CliffGround.Main;
            Begin("cliff_swap.txt", RunCliffSwap());
        }
        /// <summary>The same with the wall of 15 degree turns</summary>
        public static void CliffSwapBend()
        {
            cLine = CliffGround.Bend;
            Begin("cliff_swap_bend.txt", RunCliffSwap());
        }

        static IEnumerator RunCliffSwap()
        {
            yield return CliffWorld();
            var T = Object.FindAnyObjectByType<TerrainOne>();
            float floor = T.Gen.Height(T.StartSite.x, T.StartSite.z);
            O.Clock.Set(cNoon);
            O.Snow.SetWeatherNow(WeatherKind.Calm);
            DayFog.ForceLift = 0f;
            DayFog.ForceDrift = 0.5f;
            yield return Wait(8);
            var fog = Object.FindAnyObjectByType<DayFog>();
            Log($"   calm noon, light {O.Clock.Light:0.00}; the crash floor at {floor:0.0} m; the tail's end {fog.TailEndM:0} m; fog share on the floor at 100 / 150 / 210 / 300 m: {fog.ShareAt(100f):0.00} / {fog.ShareAt(150f):0.00} / {fog.ShareAt(210f):0.00} / {fog.ShareAt(300f):0.00}");
            // only the wall, its hill and the stand-in snow are drawn
            var veil = GameObject.Find("day fog veil");
            var hidden = Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(r => r.enabled && !r.transform.IsChildOf(cWall.transform) && r != cHill && !(veil && r.gameObject == veil)).ToList();
            foreach (var r in hidden) r.enabled = false;
            var terrains = Object.FindObjectsByType<UnityEngine.Terrain>(FindObjectsSortMode.None).Where(t => t.enabled).ToList();
            foreach (var t in terrains) t.enabled = false;
            cWall.enabled = false;
            // test only (CLIFF_BEND=1): the far caps carry -0.10 and 0.25 in the bend set where the near caps carry -0.26 and -0.35,
            // so the ground shader draws rock and shade on them; here they get the near caps' values, in memory, the files stay as they are
            bool mend = System.Environment.GetEnvironmentVariable("CLIFF_BEND") == "1";
            if (mend) foreach (var p in cWall.Parts.Where(p => p.Far && p.Name.Contains("Snow")))
                {
                    var f = p.Far.GetComponent<MeshFilter>();
                    var m = Object.Instantiate(f.sharedMesh);
                    m.uv2 = m.uv2.Select(q => new Vector2(q.x < -0.05f ? -0.26f : q.x > 0.05f ? -0.35f : 0f, 0f)).ToArray();
                    f.sharedMesh = m;
                }
            Log($"   the far caps' bend values: {(mend ? "MENDED for the test, not as the files are" : "as the files are")}");
            var base0 = cWall.transform.position;
            bool bend = cLine == CliffGround.Bend;
            float midU = bend ? 0f : cLine.Hands[0].U + 8f;
            var dists = new[] { 90f, 120f, 150f, 180f, 210f, 240f, 300f, 400f };
            var views = new (string n, float deg)[] { ("straight on", 90f), ("side 45", 45f), ("side 20", 20f) };
            foreach (float h in new[] { 0f, 20f, 40f })
            {
                // the crash floor lies h - 1.7 m under the eye's level, so the foot is h m over the eye
                float foot = floor + 1.7f + h;
                var up = Vector3.up * (foot - base0.y);
                cWall.transform.position = base0 + up;
                cHill.transform.position = up;
                var plane = Plain(h + 1.7f, base0 + up);
                foreach (bool clear in new[] { false, true })
                    foreach (var v in views)
                    {
                        var line = new List<string>();
                        foreach (float d in dists)
                        {
                            // the wall's middle is d away; what lies farther is swapped
                            var mid = base0 + up + cInto * new Vector3(midU, 0f, 0f);
                            var off = new Vector3(Mathf.Cos(v.deg * Mathf.Deg2Rad), 0f, -Mathf.Sin(v.deg * Mathf.Deg2Rad)) * d;
                            if (-off.z < 5f + 0.8f * (h + 1.7f) + 4f)
                            {
                                line.Add($"{d:0} m: -");
                                continue;
                            }
                            var eye = mid + cInto * off;
                            eye.y = floor + 1.7f;
                            var to = mid + Vector3.up * 12f;
                            cWall.swapAt = 0f;
                            cWall.Swap(eye);
                            var near = Eye(eye, to, clear);
                            cWall.swapAt = v.deg > 80f ? 0.01f : d - 0.5f;
                            cWall.Swap(eye);
                            int swapped = cWall.FarNow;
                            var far = Eye(eye, to, clear);
                            Patch(near, far, out float worst, out var at, out float mean);
                            line.Add($"{d:0} m: {worst:0.0}");
                            if (swapped == 0) line.Add("(none swapped!)");
                            string key = $"{(mend ? "mended_" : "")}{(bend ? "bend" : "swap")}_{(clear ? "clear" : "fog")}_{h:0}m_{v.n.Replace(" ", "")}_{d:0}";
                            if (v.deg > 80f || d == 210f) Pair(near, far, at, key);
                            Object.DestroyImmediate(near);
                            Object.DestroyImmediate(far);
                        }
                        Log($"   SWAP {(clear ? "NO FOG " : "day fog")} foot {h,2:0} m over the eye, {v.n,-11}| {string.Join(" | ", line)}");
                        yield return null;
                    }
                Object.Destroy(plane);
                yield return null;
            }
            foreach (var r in hidden) if (r) r.enabled = true;
            foreach (var t in terrains) if (t) t.enabled = true;
            DayFog.ForceLift = -1f;
            DayFog.ForceDrift = -1f;
            yield return Play(false);
            Say(errors.Count == 0, $"errors logged: {errors.Count}{(errors.Count > 0 ? " (" + errors[0] + ")" : "")}");
        }

        /// <summary>The worst 8 x 8 patch: how far its mean grey moves, of 255 (Art's measure)</summary>
        static void Patch(Texture2D a, Texture2D b, out float worst, out Vector2Int at, out float mean)
        {
            var p = a.GetPixels32();
            var q = b.GetPixels32();
            int w = a.width, h = a.height;
            worst = 0f;
            at = default;
            float all = 0f;
            for (int y = 0; y + 8 <= h; y += 8)
                for (int x = 0; x + 8 <= w; x += 8)
                {
                    float s = 0f;
                    for (int j = 0; j < 8; j++)
                        for (int i = 0; i < 8; i++)
                        {
                            var c = p[(y + j) * w + x + i];
                            var e = q[(y + j) * w + x + i];
                            s += 0.299f * (c.r - e.r) + 0.587f * (c.g - e.g) + 0.114f * (c.b - e.b);
                        }
                    s = Mathf.Abs(s) / 64f;
                    all += s;
                    if (s <= worst) continue;
                    worst = s;
                    at = new Vector2Int(x, y);
                }
            mean = all / (w / 8 * (h / 8));
        }
        // near and far side by side round the worst patch, true size, for the eye
        static void Pair(Texture2D a, Texture2D b, Vector2Int at, string name)
        {
            const int w = 640, h = 480;
            int x = Mathf.Clamp(at.x - w / 2, 0, a.width - w);
            int y = Mathf.Clamp(at.y - h / 2, 0, a.height - h);
            var t = new Texture2D(w * 2 + 6, h, TextureFormat.RGB24, false);
            t.SetPixels(0, 0, w, h, a.GetPixels(x, y, w, h));
            t.SetPixels(w + 6, 0, w, h, b.GetPixels(x, y, w, h));
            Directory.CreateDirectory(CliffOut + "swap");
            File.WriteAllBytes($"{CliffOut}swap/{name}.png", t.EncodeToPNG());
            Object.DestroyImmediate(t);
        }

        // flat snow at the crash floor, and a slope up to the wall's foot
        static GameObject Plain(float down, Vector3 foot)
        {
            const float g = 8f;
            var us = new List<float>();
            for (float u = -600f; u <= 600f; u += g) us.Add(u);
            var ys = new List<float>();
            for (float y = -520f; y < -5f - 0.8f * down; y += g) ys.Add(y);
            for (int i = 0; i <= 8; i++) ys.Add(-5f - 0.8f * down * (1f - i / 8f));
            for (float y = 3f; y <= 200f; y += g) ys.Add(y);
            var v = new List<Vector3>();
            foreach (float y in ys)
                foreach (float u in us)
                    v.Add(foot + cInto * new Vector3(u, -down * Mathf.Clamp01((-5f - y) / (0.8f * down)), y));
            var tri = new List<int>();
            int n = us.Count;
            for (int j = 0; j + 1 < ys.Count; j++)
                for (int i = 0; i + 1 < n; i++)
                {
                    int k = j * n + i;
                    tri.AddRange(new[] { k, k + n, k + 1, k + 1, k + n, k + n + 1 });
                }
            var m = new Mesh { name = "plain", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            m.SetVertices(v);
            m.uv = Enumerable.Repeat(Vector2.one, v.Count).ToArray();
            m.uv2 = new Vector2[v.Count];
            m.colors = Enumerable.Repeat(Color.white, v.Count).ToArray();
            m.SetTriangles(tri, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            var go = new GameObject("plain");
            go.AddComponent<MeshFilter>().sharedMesh = m;
            go.AddComponent<MeshRenderer>().sharedMaterial = cSnow;
            return go;
        }
    }
}
