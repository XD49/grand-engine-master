using System.Collections;
using System.Collections.Generic;
using System.Text;
using GE.Survival.Core;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // COLD-1 torch on flat snow (batch with graphics, about 3 min): Survival_Cold1 at night, calm, the look on, the hand torch.
    // Finds the flattest open snow near the camp, stands the mannequin on it with markers at 5 / 10 / 20 m, and per variant and aim
    // (level, 20 deg down) takes a still from above and behind plus the torch's own light on the snow along its heading at 2 / 5 /
    // 10 / 20 m (pixel brightness 0..255 with the torch on minus off). Diagnostics: a white quad on the snow (does the snow take the
    // spot light?), close stills with the air beam / the spill / the halo off (what is the crescent at the hand?). Lines: TORCH
    //   Unity.exe -batchmode -projectPath . -executeMethod GE.Survival.FireScene.EditorTools.TorchProbe.Run -logFile torch.log
    public static class TorchProbe
    {
        static string Out => System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "Temp/TorchProbe/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static double t0; static readonly StringBuilder log = new StringBuilder();
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static WoodFireRig R => Object.FindAnyObjectByType<WoodFireRig>();
        static ColdMannequin M => Object.FindAnyObjectByType<ColdMannequin>();
        const int W = 960, H = 540;
        static readonly float[] Marks = { 2f, 5f, 10f, 15f, 20f, 25f };

        // a variant: what is set on the look settings
        public struct V { public string name; public bool capLight; public float carry, intensity, range, angle, inner, spill; }
        // TORCH_AFTER env "intensity,range,angle,inner,spill,carry" overrides the after variant (tuning without a recompile)
        static V After()
        {
            var v = new V { name = "after", capLight = true, carry = 1.5f, intensity = 2000f, range = 42f, angle = 24f, inner = 0.12f, spill = 0.07f };
            var e = System.Environment.GetEnvironmentVariable("TORCH_AFTER");
            if (!string.IsNullOrEmpty(e)) { var p = e.Split(','); var c = System.Globalization.CultureInfo.InvariantCulture; v.intensity = float.Parse(p[0], c); v.range = float.Parse(p[1], c); v.angle = float.Parse(p[2], c); v.inner = float.Parse(p[3], c); v.spill = float.Parse(p[4], c); v.carry = float.Parse(p[5], c); }
            return v;
        }

        [MenuItem("Survival/COLD-1 torch on flat snow")]
        public static void Run()
        {
            System.IO.Directory.CreateDirectory(Out); log.Clear();
            EditorSceneManager.OpenScene(ColdSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(Probe()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.isPlaying = true;
        }
        static void L(string s) { log.AppendLine(s); Debug.Log("TORCH " + s); }
        static void End(string why)
        {
            EditorApplication.update -= Step; L("end " + why); Time.captureDeltaTime = 0f;
            System.IO.File.WriteAllText(Out + "torch.txt", log.ToString());
            if (Application.isBatchMode) EditorApplication.Exit(0); else EditorApplication.isPlaying = false;
        }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 900) { End("timeout"); return; }
            if (!EditorApplication.isPlaying) return;
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } if (jobs.Count == 0) End("done"); } catch (System.Exception e) { L("EXC " + e); End("exception"); }
        }
        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) yield return null; }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static float GY(float x, float z) => O.Valley.Ground.SurfaceHeight(x, z);

        // render from a pose (null = the play camera as it is)
        static Texture2D Render(Vector3? pos, Vector3 lookAt)
        {
            var cam = O.Valley.Camera.Cam; var tr = cam.transform; var p0 = tr.position; var r0 = tr.rotation;
            if (pos is Vector3 pp) { tr.position = pp; tr.LookAt(lookAt); }
            var rt = RenderTexture.GetTemporary(W, H, 24, RenderTextureFormat.ARGB32);
            var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = old;
            var prev = RenderTexture.active; RenderTexture.active = rt; var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply(); RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
            tr.position = p0; tr.rotation = r0; return tex;
        }
        // mean luma (0..255) in a 7 x 7 px patch where a world point lands, -1 off screen
        static float Luma(Texture2D tex, Camera cam, Vector3 pos, Vector3 lookAt, Vector3 world)
        {
            var tr = cam.transform; var p0 = tr.position; var r0 = tr.rotation; tr.position = pos; tr.LookAt(lookAt);
            var sp = cam.WorldToViewportPoint(world); tr.position = p0; tr.rotation = r0;
            if (sp.z <= 0f || sp.x < 0f || sp.x > 1f || sp.y < 0f || sp.y > 1f) return -1f;
            int cx = Mathf.RoundToInt(sp.x * W), cy = Mathf.RoundToInt(sp.y * H); float sum = 0f; int n = 0;
            for (int y = cy - 3; y <= cy + 3; y++) for (int x = cx - 3; x <= cx + 3; x++) { if (x < 0 || y < 0 || x >= W || y >= H) continue; var c = tex.GetPixel(x, y); sum += 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b; n++; }
            return n > 0 ? 255f * sum / n : -1f;
        }
        static void Save(Texture2D t, string name) { System.IO.File.WriteAllBytes(Out + name + ".png", t.EncodeToPNG()); }

        static void Apply(LookTest.LookTestSettings s, V v)
        {
            s.flashCapByLight = v.capLight; s.handCarryDown = v.carry; s.flashIntensity = v.intensity; s.flashRange = v.range; s.flashAngle = v.angle; s.flashInner = v.inner; s.flashSpill = v.spill;
        }

        static IEnumerator Probe()
        {
            float give = Time.realtimeSinceStartup + 120f; ColdScene cs = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (cs = R.GetComponent<ColdScene>()) == null || !cs.Done)) yield return null;
            if (cs == null || !cs.Done) { L("STUCK: the scene never got ready"); yield break; }
            var o = O; var m = M; if (!m || !m.Rig || !m.Rig.Body) { L("NO MANNEQUIN"); yield break; }
            var input = Object.FindAnyObjectByType<WalkerInput>(); if (input) input.enabled = false;
            Time.captureDeltaTime = 1f / 30f;
            var ds = o.DaySettings.clock; o.Clock.Set(DayClock.DayS(ds) + ds.turnMin * 60f + 90f); o.Clock.Paused = true; o.Snow.SetWeatherNow(WeatherKind.Calm);
            var look = LookTest.I; look.Set(true); look.Flashlight = true; yield return Frames(60);
            var s = look.settings; var cam = o.Valley.Camera.Cam;
            var before = new V { name = "before", capLight = false, carry = 0f, intensity = 110f, range = 34f, angle = 38f, inner = 0.66f, spill = 0.12f }; var keepV = new V { name = "now", capLight = s.flashCapByLight, carry = s.handCarryDown, intensity = s.flashIntensity, range = s.flashRange, angle = s.flashAngle, inner = s.flashInner, spill = s.flashSpill };

            // the flattest open snow 18..70 m from the camp: the most any point 0..26 m ahead (and 3 m either side) differs in height
            var chunks = new List<Bounds>(); foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) if (r.sharedMaterial && r.sharedMaterial.shader.name.Contains("GroundVertexLit") && r.bounds.size.x > 8f) chunks.Add(r.bounds);
            bool Drawn(Vector3 q) { foreach (var b in chunks) if (q.x > b.min.x + 0.5f && q.x < b.max.x - 0.5f && q.z > b.min.z + 0.5f && q.z < b.max.z - 0.5f) return true; return false; }
            L($"ground chunks: {chunks.Count}");
            var camp = R.CampAt; Vector3 best = camp; Vector3 bestDir = Vector3.forward; float bestDev = 99f;
            for (float r = 14f; r <= 90f; r += 4f) for (int a = 0; a < 16; a++) for (int h = 0; h < 8; h++)
            {
                float ang = a * 22.5f * Mathf.Deg2Rad; var at = camp + new Vector3(Mathf.Sin(ang), 0f, Mathf.Cos(ang)) * r; float hy = h * 45f * Mathf.Deg2Rad;
                var dir = new Vector3(Mathf.Sin(hy), 0f, Mathf.Cos(hy)); var side = Vector3.Cross(Vector3.up, dir); float y0 = GY(at.x, at.z), dev = 0f;
                if (Vector3.Dot(dir, Flat(camp - at).normalized) > 0.3f) continue; // not toward the fire
                for (float d = -4f; d <= 30f; d += 2f) for (int k = -1; k <= 1; k++) { var q = at + dir * d + side * (3f * k); if (!Drawn(q)) dev = 99f; else if (d >= 0f && d <= 26f) dev = Mathf.Max(dev, Mathf.Abs(GY(q.x, q.z) - y0)); }
                if (dev < bestDev) { bestDev = dev; best = at; bestDir = dir; }
            }
            best.y = GY(best.x, best.z); float yaw = Mathf.Atan2(bestDir.x, bestDir.z) * Mathf.Rad2Deg;
            L($"flat snow: {Vector3.Distance(Flat(best), Flat(camp)):0} m from the camp, height within {bestDev * 100f:0} cm over 26 m x 6 m");
            o.Move.Place(best, yaw); var c = o.Valley.Camera; c.Yaw = yaw; c.Pitch = 10f; yield return Frames(30);

            // markers at 5 / 10 / 20 m, 1.2 m to the left of the heading (off the measured line), no colliders
            var left = -Vector3.Cross(Vector3.up, bestDir); var marks = new List<GameObject>();
            var mm = new Material(Shader.Find("Universal Render Pipeline/Unlit")); mm.color = new Color(1f, 0.45f, 0.1f);
            foreach (var d in new[] { 5f, 10f, 20f })
            {
                var g = GameObject.CreatePrimitive(PrimitiveType.Cylinder); Object.DestroyImmediate(g.GetComponent<Collider>()); g.GetComponent<Renderer>().sharedMaterial = mm;
                var q = best + bestDir * d + left * 1.2f; q.y = GY(q.x, q.z) + 0.75f; g.transform.position = q; g.transform.localScale = new Vector3(0.2f, 0.75f, 0.2f); marks.Add(g);
                var tl = new GameObject($"mark {d:0} m"); var tm = tl.AddComponent<TextMesh>(); tm.text = $"{d:0} m"; tm.characterSize = 0.12f * (1f + d / 10f); tm.fontSize = 64; tm.anchor = TextAnchor.LowerCenter; tm.color = new Color(1f, 0.6f, 0.2f);
                tl.transform.position = q + Vector3.up * 0.9f; tl.transform.rotation = Quaternion.LookRotation(bestDir); marks.Add(tl);
            }
            var feet = best; var hi = feet - bestDir * 3f + Vector3.up * 6.5f; var hiLook = feet + bestDir * 9f;
            Vector3 OnSnow(float d) { var q = feet + bestDir * d; q.y = GY(q.x, q.z) + 0.01f; return q; }

            var sweep = System.Environment.GetEnvironmentVariable("TORCH_SWEEP");
            if (!string.IsNullOrEmpty(sweep))
            {
                var ci = System.Globalization.CultureInfo.InvariantCulture; int si = 0;
                foreach (var row in sweep.Split(';'))
                {
                    var p = row.Split(','); var v = new V { name = "sweep" + (si++), capLight = true, intensity = float.Parse(p[0], ci), range = float.Parse(p[1], ci), angle = float.Parse(p[2], ci), inner = float.Parse(p[3], ci), spill = float.Parse(p[4], ci), carry = float.Parse(p[5], ci) };
                    float capE = float.Parse(p[6], ci); Apply(s, v); s.flashCapE = capE;
                    foreach (var (an, down) in new[] { ("level", 0f), ("down20", 20f) })
                    {
                        var aimDir = Quaternion.AngleAxis(down, Vector3.Cross(Vector3.up, bestDir)) * bestDir; m.AimOverride = feet + Vector3.up * 1.3f + aimDir * 30f;
                        o.Move.Place(best, yaw); c.Yaw = yaw; c.Pitch = 10f; yield return Frames(30);
                        look.Flashlight = false; yield return Frames(2); var off = Render(hi, hiLook); look.Flashlight = true; yield return Frames(4); var on = Render(hi, hiLook);
                        var sb = new StringBuilder(); float top = 0f; foreach (var d in Marks) { float a1 = Luma(on, cam, hi, hiLook, OnSnow(d)), a0 = Luma(off, cam, hi, hiLook, OnSnow(d)); sb.Append($"  {d:0}m {a1 - a0:0}"); }
                        for (int y = 0; y < H; y += 3) for (int x = 0; x < W; x += 3) top = Mathf.Max(top, on.GetPixel(x, y).grayscale);
                        L($"SWEEP {row} {an}: cap x{look.CapNow:0.00}:{sb}  brightest px {top * 255f:0}"); Save(on, $"sweep{si - 1}_{an}"); Object.DestroyImmediate(on); Object.DestroyImmediate(off);
                    }
                }
                s.flashCapE = 1.2f;
            }
            var vs = new[] { before, new V { name = "cap by light only", capLight = true, carry = 0f, intensity = before.intensity, range = before.range, angle = before.angle, inner = before.inner, spill = before.spill }, After() };
            var aims = new (string n, float down)[] { ("level", 0f), ("down20", 20f) };
            foreach (var v in vs) foreach (var a in aims)
            {
                Apply(s, v);
                var lamp0 = feet + Vector3.up * 1.3f; var aimDir = Quaternion.AngleAxis(a.down, Vector3.Cross(Vector3.up, bestDir)) * bestDir; m.AimOverride = lamp0 + aimDir * 30f;
                o.Move.Place(best, yaw); c.Yaw = yaw; c.Pitch = 10f; yield return Frames(40);
                look.Flashlight = false; yield return Frames(2); var off = Render(hi, hiLook);
                look.Flashlight = true; yield return Frames(4); var on = Render(hi, hiLook);
                var fl = look.FlashLight; float pitch = fl ? -Mathf.Asin(Mathf.Clamp(fl.transform.forward.y, -1f, 1f)) * Mathf.Rad2Deg : 0f;
                var sb = new StringBuilder();
                foreach (var d in Marks) { float a1 = Luma(on, cam, hi, hiLook, OnSnow(d)), a0 = Luma(off, cam, hi, hiLook, OnSnow(d)); sb.Append($"  {d:0}m {a1 - a0:0}"); }
                L($"{v.name}, aim {a.n}: lamp {(pitch >= 0 ? pitch.ToString("0.0") + " deg down" : (-pitch).ToString("0.0") + " deg UP")}, lamp {fl.transform.position.y - feet.y:0.00} m up, near cap x{look.CapNow:0.00} -> intensity {fl.intensity:0.0}; torch light on the snow (0..255):{sb}");
                Save(on, $"top_{v.name.Replace(' ', '_')}_{a.n}"); Object.DestroyImmediate(off); Object.DestroyImmediate(on);
            }

            // diagnostics, after, aim level
            var after = After(); Apply(s, after); m.AimOverride = feet + Vector3.up * 1.3f + bestDir * 30f; yield return Frames(30);
            // 1. a white matte quad flat on the snow at 7 m: snow beside it should be about as bright if it takes the spot light fully
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad); Object.DestroyImmediate(quad.GetComponent<Collider>());
            var qm = new Material(Shader.Find("Universal Render Pipeline/Lit")); qm.color = new Color(0.9f, 0.92f, 0.95f); qm.SetFloat("_Smoothness", 0f); quad.GetComponent<Renderer>().sharedMaterial = qm;
            var qp = OnSnow(7f); qp.y += 0.02f; quad.transform.position = qp; quad.transform.rotation = Quaternion.LookRotation(Vector3.down, bestDir); quad.transform.localScale = Vector3.one * 0.8f;
            yield return Frames(3);
            look.Flashlight = false; yield return Frames(2); var off2 = Render(hi, hiLook); look.Flashlight = true; yield return Frames(3); var on2 = Render(hi, hiLook);
            float Q(Texture2D t, float d) => Luma(t, cam, hi, hiLook, OnSnow(d));
            L($"white quad at 7 m (albedo 0.9): {Q(on2, 7f) - Q(off2, 7f):0} vs the snow at 6 m {Q(on2, 6f) - Q(off2, 6f):0} and 8 m {Q(on2, 8f) - Q(off2, 8f):0} (torch light only, 0..255)");
            Save(on2, "diag_white_quad"); Object.DestroyImmediate(quad); Object.DestroyImmediate(off2); Object.DestroyImmediate(on2);
            // 1b. the same patch drawn with the ground's own material (GroundVertexLit), next to a Lit one, both 1.2 m left of the line at 7 m
            var gmr = Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None); Material groundMat = null; foreach (var r in gmr) if (r.sharedMaterial && r.sharedMaterial.shader.name.Contains("GroundVertexLit")) { groundMat = r.sharedMaterial; break; }
            var pg = GameObject.CreatePrimitive(PrimitiveType.Quad); Object.DestroyImmediate(pg.GetComponent<Collider>());
            var pmesh = Object.Instantiate(pg.GetComponent<MeshFilter>().sharedMesh); var cols = new Color[pmesh.vertexCount]; for (int k = 0; k < cols.Length; k++) cols[k] = new Color(0.9f, 0.92f, 0.95f, 1f); pmesh.colors = cols; pmesh.uv = new Vector2[pmesh.vertexCount]; pg.GetComponent<MeshFilter>().sharedMesh = pmesh;
            if (groundMat) pg.GetComponent<Renderer>().sharedMaterial = groundMat;
            var pl2 = GameObject.CreatePrimitive(PrimitiveType.Quad); Object.DestroyImmediate(pl2.GetComponent<Collider>()); pl2.GetComponent<Renderer>().sharedMaterial = qm;
            var gp = OnSnow(7f) + bestDir * 0f - left * 0.45f; gp.y = GY(gp.x, gp.z) + 0.03f; pg.transform.position = gp; pg.transform.rotation = Quaternion.LookRotation(Vector3.down, bestDir); pg.transform.localScale = Vector3.one * 0.8f;
            var lp = OnSnow(7f) + left * 0.45f; lp.y = GY(lp.x, lp.z) + 0.03f; pl2.transform.position = lp; pl2.transform.rotation = pg.transform.rotation; pl2.transform.localScale = Vector3.one * 0.8f;
            yield return Frames(3);
            look.Flashlight = false; yield return Frames(2); var off3 = Render(hi, hiLook); look.Flashlight = true; yield return Frames(3); var on3 = Render(hi, hiLook);
            float Qp(Texture2D t, Vector3 w) => Luma(t, cam, hi, hiLook, w);
            L($"side by side at 7 m, torch light only: ground material ({(groundMat ? groundMat.shader.name : "NOT FOUND")}) {Qp(on3, gp) - Qp(off3, gp):0}, URP Lit {Qp(on3, lp) - Qp(off3, lp):0}, snow between {Qp(on3, OnSnow(7f)) - Qp(off3, OnSnow(7f)):0}");
            Save(on3, "diag_ground_vs_lit"); Object.DestroyImmediate(pg); Object.DestroyImmediate(pl2); Object.DestroyImmediate(off3); Object.DestroyImmediate(on3);
            // 1d. the ground chunk under 7 m: its snow colour, the nearest vertex's normal, uv, colour
            foreach (var r in gmr)
            {
                if (!r || !r.enabled || !r.bounds.Contains(new Vector3(gp.x, r.bounds.center.y, gp.z)) || r.bounds.size.magnitude < 3f) continue; L($"under 7 m: {r.name} ({(r.sharedMaterial ? r.sharedMaterial.shader.name : "-")}, bounds {r.bounds.size})");
                var mpb = new MaterialPropertyBlock(); r.GetPropertyBlock(mpb); var mf = r.GetComponent<MeshFilter>(); if (!mf || !mf.sharedMesh) continue;
                var mesh = mf.sharedMesh; var vtx = mesh.vertices; var nrm = mesh.normals; var uvs = mesh.uv; var vc = mesh.colors; int bi = -1; float bd = 1e9f; var lpnt = r.transform.InverseTransformPoint(OnSnow(7f));
                for (int k = 0; k < vtx.Length; k++) { float dd = (vtx[k] - lpnt).sqrMagnitude; if (dd < bd) { bd = dd; bi = k; } }
                L($"chunk {r.name}: verts {vtx.Length}, _SnowColor {mpb.GetColor("_SnowColor")}, mat _Tint {groundMat.GetColor("_Tint")}, nearest vertex {Mathf.Sqrt(bd):0.00} m off, normal {(nrm.Length > bi ? nrm[bi].ToString("F2") : "none")}, uv {(uvs.Length > bi ? uvs[bi].ToString("F2") : "none")}, colour {(vc.Length > bi ? vc[bi].ToString() : "none")}, vertex y {r.transform.TransformPoint(vtx[bi]).y - GY(gp.x, gp.z):0.00} m vs the ground height");
            }
            { var big = new Dictionary<string, int>(); foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None)) { if (r.bounds.size.x < 8f && r.bounds.size.z < 8f) continue; string k = $"{r.GetType().Name} {(r.sharedMaterial ? r.sharedMaterial.shader.name : "-")} active {r.gameObject.activeInHierarchy} enabled {r.enabled} under7m {(r.bounds.Contains(new Vector3(gp.x, r.bounds.center.y, gp.z)))}"; big[k] = big.TryGetValue(k, out var nn) ? nn + 1 : 1; } foreach (var kv in big) L($"big renderers: {kv.Value} x {kv.Key}"); L($"ground probe point {gp} y {GY(gp.x, gp.z):0.00}"); }
            // 1c. what draws at the lamp (the white bar at the hand)
            var lampAt = look.FlashLight.transform.position; var near = new StringBuilder();
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)) if (r.enabled && r.bounds.SqrDistance(lampAt) < 0.04f && r.bounds.size.magnitude < 3f) near.Append($" [{(r.transform.parent ? r.transform.parent.name + "/" : "")}{r.name} at {(r.bounds.center - lampAt).ToString("F2")} scale {r.transform.lossyScale.ToString("F2")} ({r.GetType().Name}, {(r.sharedMaterial ? r.sharedMaterial.shader.name : "-")}, size {r.bounds.size.magnitude:0.00})]");
            L("drawn within 0.2 m of the lamp:" + near);
            // 2. the crescent at the hand: the play camera from behind, with each part of the torch off in turn
            c.Yaw = yaw; c.Pitch = 6f; yield return Frames(20);
            var parts = new (string n, System.Action off, System.Action on)[] {
                ("all on", () => { }, () => { }),
                ("air beam off", () => SetR(look, "flashBeam", false), () => SetR(look, "flashBeam", true)),
                ("spill off", () => SetL(look, "spill", false), () => SetL(look, "spill", true)),
                ("spot off (spill + beam only)", () => SetL(look, "flash", false), () => SetL(look, "flash", true)) };
            foreach (var pt in parts)
            {
                yield return Frames(2); pt.off(); var t = Render(null, Vector3.zero); pt.on(); Save(t, "diag_hand_" + pt.n.Split(' ')[0] + "_" + pt.n.Split(' ')[1]); Object.DestroyImmediate(t);
            }
            L("hand stills: diag_hand_* (all on / air beam off / spill off / spot off)");
            foreach (var g in marks) Object.DestroyImmediate(g); m.AimOverride = null; Apply(s, keepV);
            if (input) input.enabled = true;
        }
        // the look test's private lights and beam, for the diagnostic stills only (switched right before the render; LateUpdate is not run in between)
        static void SetL(LookTest t, string field, bool on) { var f = typeof(LookTest).GetField(field, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); if (f?.GetValue(t) is Light l) l.enabled = on; }
        static void SetR(LookTest t, string field, bool on) { var f = typeof(LookTest).GetField(field, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); if (f?.GetValue(t) is MeshRenderer r) r.enabled = on; }
    }
}
