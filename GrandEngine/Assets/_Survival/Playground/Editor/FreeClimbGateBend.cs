using System.IO;
using System.Text;
using GE.Survival.AnimMix;
using UnityEditor.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Move;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground.EditorTools
{
    /// <summary>CLIFF-PG-1: the wall of 15 degree turns. Does a back face show, does a look go through, can bare hands get up. Parts of FreeClimbGate.Cliff: backs, bend</summary>
    public static partial class FreeClimbGate
    {
        const string BackShader = @"Shader ""Hidden/CliffBacks""
{
    Properties { _Back (""Back"", Color) = (1,0,0,1) }
    SubShader
    {
        Tags { ""RenderPipeline"" = ""UniversalPipeline"" ""RenderType"" = ""Opaque"" ""Queue"" = ""Geometry"" }
        Pass
        {
            Tags { ""LightMode"" = ""UniversalForward"" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include ""Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl""
            half4 _Back;
            float4 vert(float4 p : POSITION) : SV_POSITION { return TransformObjectToHClip(p.xyz); }
            half4 frag(bool front : SV_IsFrontFace) : SV_Target { return front ? half4(0.0, 0.4, 0.0, 1.0) : _Back; }
            ENDHLSL
        }
    }
}";

        /// <summary>Every piece is drawn green in front and red (rock) or blue (snow) behind, both sides; red or blue in the picture = he looks at a back, which the game draws as nothing</summary>
        static IEnumerator CliffBacks()
        {
            var sh = ShaderUtil.CreateShaderAsset(BackShader, false);
            if (!sh || ShaderUtil.ShaderHasError(sh))
            {
                Fail("the back face test has no shader");
                yield break;
            }
            var rock = new Material(sh);
            rock.SetColor("_Back", Color.red);
            var snow = new Material(sh);
            snow.SetColor("_Back", Color.blue);
            foreach (var (name, wall) in new[] { ("bend", Yard.Bend), ("straight", Yard.Wall) })
            {
                var line = wall.Line;
                var root = wall.transform;
                H.Player.Place(root.TransformPoint(new Vector3(0f, 0f, -30f)), root.eulerAngles.y);
                yield return Frames(60);
                foreach (bool far in new[] { false, true })
                {
                    wall.swapAt = far ? 0.01f : 0f;
                    yield return Frames(3);
                    // an in-turn and an out-turn see the wall's own inside only at a slant: so he looks along it too
                    var eyes = new List<(string n, float y, float up)>();
                    foreach (float y in far ? new[] { -25f, -40f } : new[] { -4f, -10f, -25f, -40f }) eyes.Add(("ground", y, 1.7f));
                    if (!far)
                    {
                        eyes.Add(("on the wall, half way", -2.5f, 12f));
                        eyes.Add(("at the top, before the edge", -1.5f, 25f));
                        eyes.Add(("on the top", 9f, 26f));
                    }
                    foreach (var e in eyes)
                    {
                        int n = 0, seenR = 0, seenB = 0, worst = 0, worstR = 0;
                        long allR = 0, allB = 0;
                        Vector3 wAt = default, wTo = default;
                        for (float u = -line.HalfM + 4f; u <= line.HalfM - 4f; u += 4f)
                            foreach (float look in new[] { -75f, -45f, 0f, 45f, 75f })
                            {
                                var at = root.TransformPoint(line.World(u, e.y, out float yaw));
                                if (e.up < 5f)
                                {
                                    // on the side banks he stands on the bank, not inside it
                                    var l = root.InverseTransformPoint(at);
                                    at.y = root.position.y + line.Height(l.x, l.z);
                                }
                                at += Vector3.up * e.up;
                                var dir = Quaternion.Euler(0f, root.eulerAngles.y + yaw + look, 0f) * Vector3.forward;
                                var to = at + dir * 20f + Vector3.up * (e.up < 5f ? 6f : e.n == "on the top" ? -2f : 0f);
                                Backs(wall, rock, snow, at, to, null, out int red, out int blue);
                                n++;
                                allR += red;
                                allB += blue;
                                worstR = Mathf.Max(worstR, red);
                                if (red > 20) seenR++;
                                if (blue > 20) seenB++;
                                if (red + blue <= worst) continue;
                                worst = red + blue;
                                wAt = at;
                                wTo = to;
                            }
                        const float px = 640f * 360f;
                        Log($"backs, {name} wall, {(far ? "far" : "near")} pieces, {e.n}, {-e.y:0.0} m before the front: {n} looks; a rock back in {seenR}, a snow back in {seenB} (over 20 of {px:0} pixels); mean {100f * allR / n / px:0.000} % and {100f * allB / n / px:0.000} %, worst look {100f * worst / px:0.00} %, rock alone {100f * worstR / px:0.00} %");
                        if (worst > 20)
                        {
                            string f = $"backs_{name}_{(far ? "far" : "near")}_{e.n.Split(' ')[0]}{e.n.Split(' ').Last()}_{-e.y:0}";
                            Backs(wall, rock, snow, wAt, wTo, f + "_marked", out _, out _);
                            CliffShot(f, wAt, wTo, 1280, 720, 60f, true);
                        }
                        // specks along the crest are on every wall; more than a thousandth of the picture is a back one sees
                        if (worstR > px * 0.001f && !far && e.up < 13f) Fail($"a rock back shows: {name} wall, {e.n}, {-e.y:0.0} m before the front, up to {100f * worstR / px:0.00} % of the picture");
                        yield return null;
                    }
                }
                wall.swapAt = 210f;
            }
        }
        static void Backs(CliffWall wall, Material rock, Material snow, Vector3 at, Vector3 to, string save, out int red, out int blue)
        {
            var was = new List<(MeshRenderer r, Material m)>();
            foreach (var p in wall.Parts)
                foreach (var r in new[] { p.Near, p.Far })
                {
                    if (!r) continue;
                    was.Add((r, r.sharedMaterial));
                    r.sharedMaterial = p.Name.Contains("Snow") ? snow : rock;
                }
            var go = new GameObject("backs");
            var cam = go.AddComponent<Camera>();
            cam.CopyFrom(H.Camera.Cam);
            cam.fieldOfView = 60f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 1000f;
            cam.transform.position = at;
            cam.transform.LookAt(to);
            bool fog = RenderSettings.fog;
            RenderSettings.fog = false;
            var rt = RenderTexture.GetTemporary(640, 360, 24);
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var t = new Texture2D(640, 360, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, 640, 360), 0, 0);
            t.Apply();
            RenderTexture.active = null;
            cam.targetTexture = null;
            RenderTexture.ReleaseTemporary(rt);
            RenderSettings.fog = fog;
            red = blue = 0;
            foreach (var c in t.GetPixels32())
            {
                if (c.r > 200 && c.g < 40 && c.b < 40) red++;
                if (c.b > 200 && c.g < 40 && c.r < 40) blue++;
            }
            if (save != null) System.IO.File.WriteAllBytes(COut + save + ".png", t.EncodeToPNG());
            Object.DestroyImmediate(t);
            Object.DestroyImmediate(go);
            foreach (var (r, m) in was) r.sharedMaterial = m;
        }

        /// <summary>He is put on the notch's floor and holds W out through the dip; where he stops he presses Space. With the walk rules and, test only, without</summary>
        static IEnumerator CliffNotch()
        {
            var o = Yard.Wall.transform.position;
            foreach (var h in CliffGround.Main.Hands)
                foreach (bool rulesOn in new[] { true, false })
                    foreach (float back in new[] { 5.2f, 7.5f, 8.5f, 9.5f, 11f })
                    {
                        yield return Put(PlaygroundCliff.Foot(h, 12f), Vector3.forward, false);
                        rec = null;
                        if (!LedgeFind.Down(H.Climber.Query(), o + new Vector3(h.Dip, 23f, back), 9f, out var at, out _, out _)) continue;
                        H.Player.Teleport(at + Vector3.up * 0.03f, 0f);
                        var rules = H.Player.Rules;
                        if (!rulesOn) H.Player.Rules = null;
                        string way = "";
                        float t = 0f, stood = 0f;
                        int presses = 0;
                        var was = at;
                        while (t < 14f)
                        {
                            var p = H.Player.transform.position;
                            if (p.z - o.z > 20f || p.y - o.y < 14f) break;
                            Face(new Vector3(o.x + h.Dip - p.x, 0f, 5f));
                            Mv(0f, 1f);
                            yield return null;
                            t += Time.deltaTime;
                            p = H.Player.transform.position;
                            if ((p - was).magnitude > 0.15f || Busy)
                            {
                                was = p;
                                stood = 0f;
                                continue;
                            }
                            stood += Time.deltaTime;
                            if (stood < 0.6f) continue;
                            way += $"; stops at {p.y - o.y:0.0} m, {p.z - o.z:0.0} behind (rules read {H.Body.SlopeDeg:0} deg{(H.Body.Refused ? ", refused" : "")}{(H.Body.Sliding ? ", sliding" : "")}), Space";
                            Tap(Key.Space);
                            stood = -1f;
                            if (++presses >= 4) break;
                        }
                        Mv(0f, 0f);
                        H.Player.Rules = rules;
                        var e = H.Player.transform.position - o;
                        string end = e.z > 14f ? "OUT" : e.y < 14f ? "FELL off the wall" : "STUCK";
                        Log($"notch {(h.A ? "A" : "B")}, walk rules {(rulesOn ? "on " : "off (test only)")}, put at {at.y - o.y:0.0} m, {back:0.0} behind: {end}, {e.y:0.0} m, {e.z:0.0} behind after {t:0.0} s{way}");
                        if (rulesOn && end != "OUT") Fail($"notch {(h.A ? "A" : "B")}: from {back:0.0} m behind: {end}");
                    }
        }

        static Rect? floodIn;
        static IEnumerator CliffBend()
        {
            var wall = Yard.Bend;
            var line = wall.Line;
            var root = wall.transform;
            var o = root.position;
            float half = line.HalfM;
            Vector3 W(float u, float y, out float yaw)
            {
                var p = root.TransformPoint(line.World(u, y, out yaw));
                yaw += root.eulerAngles.y;
                return p;
            }
            // looks straight at it
            int n = 0;
            var bad = new SortedDictionary<int, int>();
            for (float u = -half + 0.1f; u < half; u += 0.2f)
                for (float up = 0.4f; up < 23f; up += 0.2f)
                {
                    n++;
                    var from = W(u, -3f, out float yaw) + Vector3.up * up;
                    if (Physics.Raycast(from, Quaternion.Euler(0f, yaw, 0f) * Vector3.forward, out var hit, 30f) && !LedgeFind.IsTerrain(hit.collider)) continue;
                    int col = Mathf.FloorToInt((u + half) / 8f);
                    bad[col] = bad.TryGetValue(col, out int k) ? k + 1 : 1;
                }
            Log($"bend, holes: {n} straight looks; through it: {bad.Values.Sum()}{(bad.Count > 0 ? " (column: looks) " + string.Join(", ", bad.Select(b => $"{b.Key + 1} {line.Rows[0][b.Key]}: {b.Value}")) : "")}");
            foreach (var b in bad) if (b.Key > 0 && b.Key < line.Columns - 1) Fail($"bend: {b.Value} looks go through column {b.Key + 1} ({line.Rows[0][b.Key]})");

            // the game's own ledge finder, from the whole foot
            var starts = new List<Vector3>();
            for (float u = -half + 2f; u <= half - 2f; u += 0.4f)
                if (LedgeFind.Down(H.Climber.Query(), W(u, -4f, out _) + Vector3.up * 6f, 8f, out var p, out _, out _)) starts.Add(p);
            H.Player.Place(W(0f, -30f, out float y0), y0);
            Physics.SyncTransforms();
            floodIn = Rect.MinMaxRect(o.x - 30f, o.z - half, o.x + 30f, o.z + half);
            var all = Flood(starts, 0f, 0f, 21f, out _);
            floodIn = null;
            var by = new SortedDictionary<int, float>();
            foreach (var q in all.Values)
            {
                int best = 0;
                float near = float.MaxValue;
                for (int c = 0; c < line.Columns; c++)
                {
                    var d = q.P - root.TransformPoint(line.Place(c, 0));
                    d.y = 0f;
                    if (d.sqrMagnitude >= near) continue;
                    near = d.sqrMagnitude;
                    best = c;
                }
                by[best] = Mathf.Max(by.TryGetValue(best, out float h) ? h : 0f, q.P.y - o.y);
            }
            Log($"bend, every place he can come to from the foot ({all.Count}); by column, the highest, m: " + string.Join("; ", by.Select(b => $"{b.Key + 1} {line.Rows[0][b.Key]} {b.Value:0.0}")));
            foreach (var b in by) if (b.Value > 6f) Fail($"bend: he comes to {b.Value:0.0} m in column {b.Key + 1} ({line.Rows[0][b.Key]})");

            // real keys: he runs at it and presses Space all the time
            var held = new SortedDictionary<int, float>();
            int runs = 0;
            for (float u = -half + 0.5f; u < half; u += 1f)
            {
                int col = Mathf.FloorToInt((u + half) / 8f);
                runs++;
                var at = W(u, -5f, out float yaw);
                var into = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                yield return Put(new Vector3(at.x, o.y, at.z), into, false);
                rec = null;
                float t = 0f, nextTap = 0.9f, hold = 0f;
                while (t < 6f)
                {
                    Face(Quaternion.Euler(0f, 25f * Mathf.Sin(t * 2f), 0f) * into);
                    Mv(0f, 1f);
                    if (t > nextTap)
                    {
                        Tap(Key.Space);
                        nextTap = t + 0.7f;
                    }
                    yield return null;
                    t += Time.deltaTime;
                    if (H.Player.Grounded) hold = Mathf.Max(hold, H.Player.transform.position.y - o.y);
                }
                Mv(0f, 0f);
                held[col] = Mathf.Max(held.TryGetValue(col, out float h) ? h : 0f, hold);
            }
            Log($"bend, push: {runs} runs, 1 m apart, 6 s each; by column, the highest he stood, m: " + string.Join("; ", held.Select(b => $"{b.Key + 1} {line.Rows[0][b.Key]} {b.Value:0.0}")));
            foreach (var b in held) if (b.Value > 3.3f && b.Key > 0 && b.Key < line.Columns - 1) Fail($"bend, push: he stood {b.Value:0.0} m up in column {b.Key + 1} ({line.Rows[0][b.Key]})");
        }
        static void BendPics()
        {
            var root = Yard.Bend.transform;
            foreach (var (n, at, to) in new[]
            {
                ("front", new Vector3(0f, 14f, -41f), new Vector3(0f, 11f, 0f)),
                ("left", new Vector3(-42f, 10f, -36f), new Vector3(-10f, 10f, 0f)),
                ("right", new Vector3(42f, 10f, -40f), new Vector3(20f, 10f, 0f)),
                ("top", new Vector3(0f, 80f, -40f), new Vector3(0f, 10f, 5f)),
            }) CliffShot("bend_" + n, root.TransformPoint(at), root.TransformPoint(to), 1600, 900, n == "front" ? 75f : 60f, true);
        }
    }
}
