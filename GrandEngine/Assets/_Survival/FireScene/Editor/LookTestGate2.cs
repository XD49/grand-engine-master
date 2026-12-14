using System.Collections;
using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // LOOK-TEST pass 2 proof (Survival_Fire2, night). Gate-only grey props round the camp: 8 trunks (2 each at 3, 6, 10, 15 m)
    // and a cliff 20 m wide, 8 m high, 6 m behind the fire. A small (~15 kW) then a big (~100 kW) fire. For each: stills look
    // OFF/ON at the fire and from 15 m, and LIT METRES: a small camera at the fire looks at each trunk, at the ground every metre
    // and up/along the cliff, rendering once with the fire's lamps and once without; a point counts as lit when the lamps add
    // >= 8/255 (sRGB) to it. The torch (a burning stick in the hands) and the flashlight: the body 5/10/20 m from the fire,
    // facing away, ground read every metre ahead from the player's camera (all local lights vs none). The lighthouse: the
    // pool on the ground (lit metres along the beam). Frame cost: the blizzard at-fire view, each pass-2 part added in turn.
    //   unity command --project-path . script eval "GE.Survival.FireScene.EditorTools.LookTestGate.Run2(); 1"
    public static partial class LookTestGate
    {
        const float Lit = 8f;
        static readonly List<GameObject> props = new List<GameObject>(); static readonly List<Vector3> trunks = new List<Vector3>(); static readonly List<float> trunkM = new List<float>();
        static Camera eye; static RenderTexture eyeRt; static Texture2D eyeTex; static Vector3 cliffC, cliffRight; static Material greyMat;

        [MenuItem("Survival/LOOK-TEST pass 2 gate (lit metres + stills)")]
        public static void Run2()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("LOOKGATE: stop Play first"); return; }
            Dir = "../reports/playtest/2026-12-12_look2/"; limit = 2700; pass3 = false; Start(Gate2());
        }
        // pass 3: the same, plus the tree ring and cliff as silhouettes from 15 and 25 m before any fire is lit, the unlit
        // ground's own brightness, and the hand lights' stills at 10 and 20 m
        [MenuItem("Survival/LOOK-TEST pass 3 gate (slate night)")]
        public static void Run3()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("LOOKGATE: stop Play first"); return; }
            Dir = "../reports/playtest/2026-12-12_look3/"; limit = 3000; pass3 = true; Start(Gate2());
        }
        static bool pass3;

        // pass 3b: three darker nights (the cold part's HSV value about 0.18 / 0.13 / 0.09; pass 3 is 0.24), hue kept. The night
        // dial is set for each step by measuring the player's view of the ring (no fire), then the same dial gives the ring, the
        // 15 m fire view and the flashlight at 10 m. Each step logs the trunks against the haze beside them at 15 m.
        [MenuItem("Survival/LOOK-TEST pass 3b gate (three darker nights)")]
        public static void Run3b()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("LOOKGATE: stop Play first"); return; }
            Dir = "../reports/playtest/2026-12-12_look3b/"; limit = 1800; pass3 = true; Start(Gate3b());
        }
        static readonly float[] stepV = { 0.24f, 0.18f, 0.13f, 0.09f }; static readonly string[] stepTag = { "v24", "v18", "v13", "v09" };
        static IEnumerator Gate3b()
        {
            float give = Time.realtimeSinceStartup + 120f; while ((!O || !O.Ready || !R || !R.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var o = O; rig = R; if (!o || !o.Ready || !rig || !rig.Ready) { Log("scene not ready"); yield break; }
            if (!grab) grab = rig.gameObject.AddComponent<Grabber>();
            var lt = LookTest.I; if (!lt) { Log("STUCK no LookTest in the scene"); yield break; }
            var ds = o.DaySettings.clock; night = DayClock.DayS(ds) + DayClock.NightS(ds) * 0.5f;
            o.Snow.SetWeatherNow(WeatherKind.Calm); o.Snow.Weather.WindAdd = 0f; stoked = 0; lastStoke = -1e9f; targetKw = 15f;
            var c = rig.CampAt + Vector3.up * 0.05f;
            var aw = new Vector2(c.x - rig.StoreAt.x, c.z - rig.StoreAt.z); aw = aw.sqrMagnitude > 1e-3f ? aw.normalized : Vector2.down; var ax = new Vector3(aw.x, 0f, aw.y);
            Props(o, c, ax); lt.Lighthouse = false; lt.Flashlight = false; lt.BounceOn = false;
            float k0 = lt.settings.night; var ks = new float[stepV.Length];
            // the dial per step, from the ring view at 15 m (no fire): secant on the measured value
            Face(c, c + ax * 15f, 2f); lt.Set(true); yield return Frames(60);
            for (int i = 0; i < stepV.Length; i++)
            {
                float k = i == 0 ? 1f : ks[i - 1] * stepV[i] / stepV[i - 1]; float v = 0f;
                for (int it = 0; it < 6; it++)
                {
                    lt.settings.night = k; yield return Frames(20); v = ViewValue(out _, out _);
                    if (Mathf.Abs(v - stepV[i]) < 0.004f || i == 0) break;
                    k = Mathf.Clamp(k * stepV[i] / Mathf.Max(0.01f, v), 0.05f, 1f);
                }
                ks[i] = k; ViewValue(out float hue, out float sat);
                Log($"STEP {stepTag[i]}: night dial {k:0.000} -> ring view cold part value {v:0.000}, hue {hue:0}, sat {sat:0.00}");
            }
            for (int i = 1; i < stepV.Length; i++)
            {
                lt.settings.night = ks[i]; Face(c, c + ax * 15f, 2f); yield return Frames(45);
                yield return Shot($"ring_15m_nofire_{stepTag[i]}"); yield return SilLine(stepTag[i]);
            }
            lt.settings.night = 1f; yield return SilLine("v24");
            // the fire (as pass 3)
            string[] lay = { "twig", "twig", "twig", "twig", "stick", "stick", "stick", "branch", "branch", "log", "log" }; WoodPiece first = null;
            for (int k = 0; k < lay.Length; k++) { var d = Quaternion.Euler(0f, 37f * k, 0f) * Vector3.forward * (0.12f + 0.02f * k); var p = rig.W.Make(lay[k], 0.12f, c - d + Vector3.up * 0.04f * k, c + d + Vector3.up * 0.04f * k); rig.W.Pieces.Add(p); if (first == null) first = p; }
            Log($"lit: {rig.W.Light(first, first.Mid, true)}");
            Time.captureDeltaTime = 0.2f; float till = rig.SceneS + 420f; WoodGroup g0 = null;
            while (rig.SceneS < till && ((g0 = Biggest(rig)) == null || g0.Kw < 13f)) { Keep(); yield return null; }
            Time.captureDeltaTime = 1f / 30f;
            var g = Biggest(rig); if (g == null || g.Kw < 3f) { Log("STUCK no campfire"); yield break; }
            var fire = g.At; var away = new Vector2(fire.x - rig.StoreAt.x, fire.z - rig.StoreAt.z); away = away.sqrMagnitude > 1e-3f ? away.normalized : Vector2.down; var a3 = new Vector3(away.x, 0f, away.y);
            Log($"fire {g.Kw:0.0} kW flame {g.FlameM:0.00} m");
            for (int i = 1; i < stepV.Length; i++)
            {
                lt.settings.night = ks[i]; lt.Flashlight = false;
                Face(fire, fire + a3 * 15f, 6f); yield return Frames(60); yield return Shot($"s15_15m_{stepTag[i]}");
                ViewValue(out float h1, out float s1); Log($"  s15_15m_{stepTag[i]}: cold value {ViewValue(out _, out _):0.000} hue {h1:0} sat {s1:0.00}, fire {(Biggest(rig) != null ? Biggest(rig).Kw : 0f):0} kW");
                var from = fire + a3 * 10f; Face(from + a3 * 5f, from, 6f); lt.Flashlight = true; yield return Frames(60); yield return Shot($"flashlight_10m_{stepTag[i]}");
                var cam = O.Valley.Camera.Cam; var pts = new List<Vector3>(); var pp = O.Valley.Player.transform.position;
                for (int q = 1; q <= 20; q++) { var gp = pp + a3 * q; gp.y = O.Valley.Ground.SurfaceHeight(gp.x, gp.z); pts.Add(gp); }
                var local = FireLamps(); if (lt.FlashLight) local.Add(lt.FlashLight); var dif = Diff(cam.transform.position, pts, local); var abs = Abs(cam.transform.position, pts);
                int a0 = -1, a1 = -1; for (int q = 0; q < dif.Length; q++) if (dif[q] >= Lit) { if (a0 < 0) a0 = q + 1; a1 = q + 1; }
                Log($"  flashlight_10m_{stepTag[i]}: ground lit {a0}-{a1} m ahead; level at 2/5/10/15 m: {abs[1]:0} {abs[4]:0} {abs[9]:0} {abs[14]:0} (of 255)");
                lt.Flashlight = false;
            }
            lt.settings.night = k0; lt.Set(false);
            foreach (var p in props) if (p) Object.Destroy(p); props.Clear();
            if (eye) Object.Destroy(eye.gameObject); if (eyeRt) { eyeRt.Release(); Object.DestroyImmediate(eyeRt); } if (eyeTex) Object.DestroyImmediate(eyeTex);
            if (viewRt) { viewRt.Release(); Object.DestroyImmediate(viewRt); } if (viewTex) Object.DestroyImmediate(viewTex);
        }
        // the 15 m ring: each trunk and the cliff top against the haze beside it, and the ratio haze / trunk
        static IEnumerator SilLine(string tag)
        {
            yield return Frames(10); var cam = O.Valley.Camera.Cam; var e = cam.transform.position; var pts = new List<Vector3>(); var lb = new List<string>();
            for (int i = 0; i < trunks.Count; i++)
            {
                var tp = trunks[i] + Vector3.up * 2.5f; var vp = cam.WorldToViewportPoint(tp); if (vp.z <= 0f || vp.x < 0.05f || vp.x > 0.95f || vp.y < 0.05f || vp.y > 0.95f) continue;
                var side = Vector3.Cross(Vector3.up, (tp - e).normalized); pts.Add(tp); pts.Add(tp + side * 0.9f + (tp - e).normalized * 25f); lb.Add($"{trunkM[i]}");
            }
            var lv = Abs(e, pts); var sb = new System.Text.StringBuilder(); float rs = 0f; int rn = 0;
            for (int i = 0; i < lb.Count; i++) { float rr = lv[2 * i + 1] / Mathf.Max(1f, lv[2 * i]); rs += rr; rn++; sb.Append($"{lv[2 * i]:0}/{lv[2 * i + 1]:0} "); }
            Log($"SIL15 {tag}: trunk/haze {sb}| mean haze:trunk ratio {(rn > 0 ? rs / rn : 0f):0.00}, mean gap {(rn > 0 ? Gap(lv) : 0f):0}");
        }
        static float Gap(float[] lv) { float s = 0f; int n = 0; for (int i = 0; i + 1 < lv.Length; i += 2) { s += lv[i + 1] - lv[i]; n++; } return n > 0 ? s / n : 0f; }
        static RenderTexture viewRt; static Texture2D viewTex;
        // the player's view as hue.py reads it: the mean colour of the cold pixels (warm saturated fire pixels left out), HSV
        static float ViewValue(out float hue, out float sat)
        {
            var cam = O.Valley.Camera.Cam;
            if (!viewRt) { viewRt = new RenderTexture(192, 108, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); viewTex = new Texture2D(192, 108, TextureFormat.RGBA32, false); }
            var prevT = cam.targetTexture; cam.targetTexture = viewRt; cam.Render(); cam.targetTexture = prevT;
            var prev = RenderTexture.active; RenderTexture.active = viewRt; viewTex.ReadPixels(new Rect(0, 0, 192, 108), 0, 0, false); viewTex.Apply(false); RenderTexture.active = prev;
            double r = 0, gg = 0, b = 0; int n = 0;
            foreach (var p in viewTex.GetPixels32())
            {
                Color.RGBToHSV(p, out float h, out float s, out _); if (s > 0.35f && (h < 0.17f || h > 0.92f)) continue;
                r += p.r; gg += p.g; b += p.b; n++;
            }
            n = Mathf.Max(1, n); var m = new Color((float)(r / n / 255.0), (float)(gg / n / 255.0), (float)(b / n / 255.0));
            Color.RGBToHSV(m, out float hh, out float ss, out float vv); hue = hh * 360f; sat = ss; return vv;
        }

        static IEnumerator Gate2()
        {
            float give = Time.realtimeSinceStartup + 120f; while ((!O || !O.Ready || !R || !R.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var o = O; rig = R; if (!o || !o.Ready || !rig || !rig.Ready) { Log("scene not ready"); yield break; }
            if (!grab) grab = rig.gameObject.AddComponent<Grabber>();
            var lt = LookTest.I; if (!lt) { Log("STUCK no LookTest in the scene"); yield break; }
            var ds = o.DaySettings.clock; night = DayClock.DayS(ds) + DayClock.NightS(ds) * 0.5f;
            o.Snow.SetWeatherNow(WeatherKind.Calm); o.Snow.Weather.WindAdd = 0f; stoked = 0; lastStoke = -1e9f; targetKw = 15f;
            var c = rig.CampAt + Vector3.up * 0.05f; WoodPiece first = null;
            if (pass3)
            {
                var aw = new Vector2(c.x - rig.StoreAt.x, c.z - rig.StoreAt.z); aw = aw.sqrMagnitude > 1e-3f ? aw.normalized : Vector2.down; var ax = new Vector3(aw.x, 0f, aw.y);
                Props(o, c, ax); lt.Lighthouse = false; lt.Flashlight = false; lt.BounceOn = false;
                yield return Silhouettes(lt, c, ax);
            }
            string[] lay = { "twig", "twig", "twig", "twig", "stick", "stick", "stick", "branch", "branch", "log", "log" };
            for (int k = 0; k < lay.Length; k++) { var d = Quaternion.Euler(0f, 37f * k, 0f) * Vector3.forward * (0.12f + 0.02f * k); var p = rig.W.Make(lay[k], 0.12f, c - d + Vector3.up * 0.04f * k, c + d + Vector3.up * 0.04f * k); rig.W.Pieces.Add(p); if (first == null) first = p; }
            Log($"lit: {rig.W.Light(first, first.Mid, true)}");
            Time.captureDeltaTime = 0.2f; float till = rig.SceneS + 420f; WoodGroup g0 = null;
            while (rig.SceneS < till && ((g0 = Biggest(rig)) == null || g0.Kw < 13f)) { Keep(); yield return null; }
            Time.captureDeltaTime = 1f / 30f;
            var g = Biggest(rig); if (g == null || g.Kw < 3f) { Log("STUCK no campfire"); yield break; }
            var fire = g.At; var away = new Vector2(fire.x - rig.StoreAt.x, fire.z - rig.StoreAt.z); away = away.sqrMagnitude > 1e-3f ? away.normalized : Vector2.down;
            var a3 = new Vector3(away.x, 0f, away.y);
            if (!pass3) Props(o, fire, a3);
            Log($"night {night:0} s, fire {g.Kw:0.0} kW flame {g.FlameM:0.00} m at {rig.SceneS:0} s; props: trunks {string.Join(", ", trunkM)} m, cliff 20 x 8 m at 6 m behind");
            lt.Lighthouse = false; lt.Flashlight = false; lt.BounceOn = false;

            // SMALL fire, calm: lit metres (scene lamp vs pass-2 lamp), stills
            yield return Reach(lt, "small", fire, a3);
            yield return Pair(lt, "s15_fire", fire, fire + a3 * 2.6f, 16f);
            yield return Pair(lt, "s15_15m", fire, fire + a3 * 15f, 6f);
            // light in hand, calm: torch then flashlight, 5/10/20 m out facing away
            yield return InHand(lt, fire, a3);
            // SMALL fire, blizzard: the snow (item 1) and the cost table
            o.Snow.SetWeatherNow(WeatherKind.Blizzard); o.Snow.Weather.WindAdd = 0f; yield return Frames(90);
            yield return Pair(lt, "s15_fire_bliz", fire, fire + a3 * 2.6f, 16f);
            yield return Pair(lt, "s15_15m_bliz", fire, fire + a3 * 15f, 6f);
            yield return Costs(lt, fire, a3);
            yield return FlashBliz(lt, fire, a3);
            // the lighthouse pool, blizzard then calm
            yield return House(lt, fire, a3, "house_bliz");
            o.Snow.SetWeatherNow(WeatherKind.Calm); o.Snow.Weather.WindAdd = 0f; yield return Frames(30);
            yield return House(lt, fire, a3, "house");
            // BIG fire, calm: fed burning logs to ~100 kW
            targetKw = 100f; Time.captureDeltaTime = 0.2f; till = rig.SceneS + 400f;
            while (rig.SceneS < till && ((g = Biggest(rig)) == null || g.Kw < 92f)) { Keep(); yield return null; }
            Time.captureDeltaTime = 1f / 30f; g = Biggest(rig);
            Log($"big fire: {(g != null ? g.Kw : 0f):0} kW flame {(g != null ? g.FlameM : 0f):0.00} m radius {(g != null ? g.Radius : 0f):0.00} m at {rig.SceneS:0} s");
            yield return Reach(lt, "big", fire, a3);
            yield return Pair(lt, "b100_fire", fire, fire + a3 * 3.5f, 16f);
            yield return Pair(lt, "b100_15m", fire, fire + a3 * 15f, 6f);
            foreach (var p in props) if (p) Object.Destroy(p); props.Clear();
            if (eye) Object.Destroy(eye.gameObject); if (eyeRt) { eyeRt.Release(); Object.DestroyImmediate(eyeRt); } if (eyeTex) Object.DestroyImmediate(eyeTex);
        }

        // the gate's props: trunks fan out to the sides (off the cliff's shadow line), the cliff behind the fire (from the camp view)
        static void Props(OneRig o, Vector3 fire, Vector3 a3)
        {
            var gr = o.Valley.Ground; trunks.Clear(); trunkM.Clear();
            greyMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "Gate grey" }; greyMat.SetColor("_BaseColor", new Color(0.32f, 0.31f, 0.3f));
            float[] at = { 3f, 6f, 10f, 15f }, deg = { 60f, 85f, 110f, 135f }; var back = -a3;
            for (int i = 0; i < 4; i++) for (int side = -1; side <= 1; side += 2)
            {
                var dir = Quaternion.Euler(0f, deg[i] * side, 0f) * back; var pos = fire + dir * at[i]; pos.y = gr.SurfaceHeight(pos.x, pos.z);
                var t = GameObject.CreatePrimitive(PrimitiveType.Cylinder); t.name = $"Gate trunk {at[i]} m"; Object.Destroy(t.GetComponent<Collider>());
                t.transform.position = pos + Vector3.up * 3f; t.transform.localScale = new Vector3(0.35f, 3f, 0.35f); t.GetComponent<MeshRenderer>().sharedMaterial = greyMat;
                props.Add(t); trunks.Add(pos); trunkM.Add(at[i]);
            }
            cliffC = fire + back * 6f; cliffC.y = gr.SurfaceHeight(cliffC.x, cliffC.z); cliffRight = new Vector3(back.z, 0f, -back.x);
            var cl = GameObject.CreatePrimitive(PrimitiveType.Cube); cl.name = "Gate cliff"; Object.Destroy(cl.GetComponent<Collider>());
            cl.transform.position = cliffC + back * 1f + Vector3.up * 3.5f; cl.transform.rotation = Quaternion.LookRotation(back); cl.transform.localScale = new Vector3(20f, 9f, 2f);
            cl.GetComponent<MeshRenderer>().sharedMaterial = greyMat; props.Add(cl);
        }

        // OFF/ON stills (look off = the scene today, look on = pass 2)
        static IEnumerator Pair(LookTest lt, string name, Vector3 at, Vector3 from, float pitch)
        {
            Face(at, from, pitch);
            lt.Set(false); yield return Frames(45); yield return Settle(3f); yield return Shot(name + "_off");
            lt.Set(true); yield return Frames(60); yield return Shot(name + "_on");
        }
        static void Face(Vector3 at, Vector3 from, float pitch)
        {
            var o = O; var v = o.Valley; from.y = v.Ground.SurfaceHeight(from.x, from.z);
            var dir = at - from; dir.y = 0f; float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
            o.Move.Place(from, yaw); v.Camera.Yaw = yaw; v.Camera.Pitch = pitch; o.Snow.WindDeg = yaw + 90f;
        }

        // lit metres of one fire, look OFF (the scene's lamp) and ON (pass 2)
        static IEnumerator Reach(LookTest lt, string tag, Vector3 fire, Vector3 a3)
        {
            Face(fire, fire + a3 * 2.6f, 16f);
            for (int on = 0; on < 2; on++)
            {
                lt.Set(on == 1); yield return Frames(30);
                var lamps = FireLamps(); string lampTxt = "";
                foreach (var l in lamps) lampTxt += $"{l.intensity:0.0}/{l.range:0.0} m @ {l.transform.position.y - fire.y:0.0} m; ";
                var from = fire + Vector3.up * 1.2f; var pts = new List<Vector3>(); var labels = new List<string>();
                for (int i = 0; i < trunks.Count; i++) { var tp = trunks[i] + Vector3.up * 1f; var to = (from - tp); to.y = 0f; pts.Add(tp + to.normalized * 0.18f); labels.Add($"trunk {trunkM[i]}"); }
                for (int m = 1; m <= 30; m++) { var gp = fire + a3 * m; gp.y = O.Valley.Ground.SurfaceHeight(gp.x, gp.z); pts.Add(gp); labels.Add($"ground {m}"); }
                for (float h = 0.5f; h <= 8.01f; h += 0.5f) { pts.Add(cliffC + Vector3.up * h); labels.Add($"cliff up {h}"); }
                for (int x = 1; x <= 10; x++) { pts.Add(cliffC + cliffRight * x + Vector3.up * 1f); labels.Add($"cliff side {x}"); }
                var dif = Diff(from, pts, lamps);
                var sb = new System.Text.StringBuilder(); float tLit = 0f; int gLit = 0; float cUp = 0f; int cSide = 0; 
                for (int i = 0; i < pts.Count; i++)
                {
                    bool lit = dif[i] >= Lit; var lb = labels[i];
                    if (lb.StartsWith("trunk") && lit) tLit = Mathf.Max(tLit, trunkM[i]);
                    if (lb.StartsWith("ground ") && lit) gLit = int.Parse(lb.Substring(7));
                    if (lb.StartsWith("cliff up") && lit) cUp = Mathf.Max(cUp, float.Parse(lb.Substring(9)));
                    if (lb.StartsWith("cliff side") && lit) cSide = Mathf.Max(cSide, int.Parse(lb.Substring(11)));
                    sb.Append($"{lb}:{dif[i]:0} ");
                }
                var g = Biggest(rig);
                Log($"REACH {tag} look {(on == 1 ? "ON" : "OFF")}: fire {(g != null ? g.Kw : 0f):0} kW | lamps {lampTxt}| trunk lit to {tLit} m, ground lit to {gLit} m, cliff lit up to {cUp} m and {cSide} m each side of centre");
                Log($"  raw (+level from the lamps, of 255): {sb}");
            }
            lt.Set(false);
        }

        static List<Light> FireLamps() { var r = new List<Light>(); foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.name == "Firelight" && l.isActiveAndEnabled) r.Add(l); return r; }

        // a small camera at 'from' looks at each point (a ~0.25 m patch): luminance with all lights as they are minus with 'off' off
        static float[] Diff(Vector3 from, List<Vector3> pts, List<Light> off)
        {
            Eye(); var hide = Hide(); var a = new float[pts.Count]; var b = new float[pts.Count];
            for (int pass = 0; pass < 2; pass++)
            {
                var was = new List<Light>(); if (pass == 1) foreach (var l in off) if (l && l.enabled) { l.enabled = false; was.Add(l); }
                for (int i = 0; i < pts.Count; i++)
                {
                    float d = Vector3.Distance(from, pts[i]); eye.fieldOfView = Mathf.Clamp(2f * Mathf.Atan2(0.125f, d) * Mathf.Rad2Deg, 0.3f, 40f);
                    eye.transform.SetPositionAndRotation(from, Quaternion.LookRotation(pts[i] - from)); (pass == 0 ? a : b)[i] = Lum();
                }
                foreach (var l in was) l.enabled = true;
            }
            foreach (var r in hide) if (r) r.enabled = true;
            var dif = new float[pts.Count]; for (int i = 0; i < pts.Count; i++) dif[i] = a[i] - b[i]; return dif;
        }
        // everything in the air (flames, smoke, flakes, halos, beams) and the body hidden: only lit surfaces are compared
        static List<Renderer> Hide()
        {
            var h = new List<Renderer>();
            foreach (var r in Object.FindObjectsByType<ParticleSystemRenderer>(FindObjectsSortMode.None)) if (r.enabled) { r.enabled = false; h.Add(r); }
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) if (r.enabled && (r.name.StartsWith("Halo") || r.name.EndsWith("beam"))) { r.enabled = false; h.Add(r); }
            var v = O.Valley; if (v != null && v.Player) foreach (var r in v.Player.GetComponentsInChildren<Renderer>()) if (r.enabled) { r.enabled = false; h.Add(r); }
            return h;
        }
        static void Eye()
        {
            if (eye) return;
            eyeRt = new RenderTexture(32, 32, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); eyeTex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
            eye = new GameObject("Gate eye").AddComponent<Camera>(); eye.enabled = false; eye.targetTexture = eyeRt; eye.nearClipPlane = 0.05f; eye.farClipPlane = 60f;
            var main = O.Valley.Camera.Cam; eye.clearFlags = CameraClearFlags.SolidColor; eye.backgroundColor = Color.black; eye.cullingMask = main.cullingMask;
            LookTest.PostOn(eye);
        }
        static float Lum()
        {
            eye.Render(); var prev = RenderTexture.active; RenderTexture.active = eyeRt; eyeTex.ReadPixels(new Rect(0, 0, 32, 32), 0, 0, false); eyeTex.Apply(false); RenderTexture.active = prev;
            var px = eyeTex.GetPixels32(); double s = 0; int n = 0;
            for (int y = 8; y < 24; y++) for (int x = 8; x < 24; x++) { var c = px[y * 32 + x]; s += 0.2126 * c.r + 0.7152 * c.g + 0.0722 * c.b; n++; }
            return (float)(s / n);
        }

        // light in hand: the ground the player can read ahead (every metre, from the player's camera), torch then flashlight
        static IEnumerator InHand(LookTest lt, Vector3 fire, Vector3 a3)
        {
            lt.Set(true); yield return Frames(20);
            foreach (string kind in new[] { "none", "torch", "flashlight" })
            {
                WoodPiece torch = null;
                if (kind == "torch")
                {
                    var hp = O.Valley.Player.transform.position + Vector3.up * 1f;
                    torch = rig.W.Make("stick", 0.1f, hp, hp + Vector3.forward * 0.7f); Burn(torch, 0.4f); rig.W.Pieces.Add(torch); torch.Held = true; rig.Hands.Add(torch);
                }
                lt.Flashlight = kind == "flashlight";
                foreach (float m in new[] { 5f, 10f, 20f })
                {
                    var from = fire + a3 * m; Face(from + a3 * 5f, from, 6f); yield return Frames(40);
                    var cam = O.Valley.Camera.Cam; var pts = new List<Vector3>(); var p = O.Valley.Player.transform.position;
                    for (int k = 1; k <= 30; k++) { var gp = p + a3 * k; gp.y = O.Valley.Ground.SurfaceHeight(gp.x, gp.z); pts.Add(gp); }
                    var local = FireLamps(); if (lt.FlashLight) local.Add(lt.FlashLight);
                    var dif = Diff(cam.transform.position, pts, local);
                    int a0 = -1, a1 = -1, n = 0; for (int k = 0; k < dif.Length; k++) if (dif[k] >= Lit) { if (a0 < 0) a0 = k + 1; a1 = k + 1; n++; }
                    var sb = new System.Text.StringBuilder(); for (int k = 0; k < dif.Length; k++) sb.Append($"{dif[k]:0} ");
                    string tk = ""; if (torch != null) { var tg = TorchGroup(); tk = $" (torch {(tg != null ? tg.Kw : 0f):0.0} kW, its lamp {(TorchLight() ? TorchLight().range : 0f):0.0} m)"; }
                    Log($"HAND {kind} {m} m from the fire{tk}: ground lit from {a0} to {a1} m ahead ({n} of those metres lit) | per metre +{sb}");
                    if (kind == "none" && pass3) yield return Bare(m);
                    if ((m == 10f || (pass3 && m == 20f)) && kind != "none") { lt.Set(false); if (kind == "flashlight") lt.Flashlight = false; yield return Frames(30); yield return Shot($"{kind}_{m}m_off"); lt.Set(true); lt.Flashlight = kind == "flashlight"; yield return Frames(40); yield return Shot($"{kind}_{m}m_on"); }
                }
                if (torch != null) { rig.Hands.Remove(torch); torch.Held = false; rig.W.Pieces.Remove(torch); }
                lt.Flashlight = false;
            }
            lt.Set(false);
        }
        // the unlit ground's own brightness ahead (no light of its own is on it but what the scene gives), of 255
        static IEnumerator Bare(float m)
        {
            yield return null; var cam = O.Valley.Camera.Cam; var p = O.Valley.Player.transform.position; var a = cam.transform.forward; a.y = 0f; a.Normalize();
            var pts = new List<Vector3>(); foreach (int k in new[] { 2, 5, 10, 15, 20 }) { var gp = p + a * k; gp.y = O.Valley.Ground.SurfaceHeight(gp.x, gp.z); pts.Add(gp); }
            var lv = Abs(cam.transform.position, pts); Log($"BARE ground ahead {m} m from the fire (look on): 2 m {lv[0]:0}, 5 m {lv[1]:0}, 10 m {lv[2]:0}, 15 m {lv[3]:0}, 20 m {lv[4]:0} (of 255)");
        }
        static float[] Abs(Vector3 from, List<Vector3> pts)
        {
            Eye(); var hide = Hide(); var a = new float[pts.Count];
            for (int i = 0; i < pts.Count; i++) { float d = Vector3.Distance(from, pts[i]); eye.fieldOfView = Mathf.Clamp(2f * Mathf.Atan2(0.125f, d) * Mathf.Rad2Deg, 0.3f, 40f); eye.transform.SetPositionAndRotation(from, Quaternion.LookRotation(pts[i] - from)); a[i] = Lum(); }
            foreach (var r in hide) if (r) r.enabled = true; return a;
        }
        // before any fire: the ring and the cliff from 15 and 25 m, look off/on; each trunk and the cliff against the haze beside it
        static IEnumerator Silhouettes(LookTest lt, Vector3 fire, Vector3 a3)
        {
            foreach (float m in new[] { 15f, 25f })
            {
                Face(fire, fire + a3 * m, 2f);
                lt.Set(false); yield return Frames(45); yield return Shot($"ring_{m}m_nofire_off");
                lt.Set(true); yield return Frames(60); yield return Shot($"ring_{m}m_nofire_on");
                var cam = O.Valley.Camera.Cam; var e = cam.transform.position; var pts = new List<Vector3>(); var lb = new List<string>();
                for (int i = 0; i < trunks.Count; i++)
                {
                    var tp = trunks[i] + Vector3.up * 2.5f; var vp = cam.WorldToViewportPoint(tp); if (vp.z <= 0f || vp.x < 0.05f || vp.x > 0.95f || vp.y < 0.05f || vp.y > 0.95f) continue;
                    var side = Vector3.Cross(Vector3.up, (tp - e).normalized); pts.Add(tp); pts.Add(tp + side * 0.9f + (tp - e).normalized * 25f); lb.Add($"trunk {trunkM[i]} m ({Vector3.Distance(e, tp):0} m away)");
                }
                var cp = cliffC + Vector3.up * 6f; pts.Add(cp); pts.Add(cp + Vector3.up * 4f + (cp - e).normalized * 25f); lb.Add($"cliff top ({Vector3.Distance(e, cp):0} m away)");
                var lv = Abs(e, pts); var sb = new System.Text.StringBuilder();
                for (int i = 0; i < lb.Count; i++) sb.Append($"{lb[i]}: {lv[2 * i]:0} vs haze {lv[2 * i + 1]:0}; ");
                Log($"SILHOUETTE {m} m, no fire, look on: {sb}");
                lt.Set(false);
            }
        }
        static WoodGroup TorchGroup() { foreach (var g in rig.W.Groups) if (g.Held && g.Kw > 0f) return g; return null; }
        static Light TorchLight() { var g = TorchGroup(); if (g == null) return null; Light b = null; float bd = 2.5f; foreach (var l in FireLamps()) { float d = Vector3.Distance(l.transform.position, g.At); if (d < bd) { bd = d; b = l; } } return b; }

        static IEnumerator FlashBliz(LookTest lt, Vector3 fire, Vector3 a3)
        {
            var from = fire + a3 * 10f; Face(from + a3 * 5f, from, 6f);
            lt.Set(false); yield return Frames(40); yield return Shot("flashlight_10m_bliz_off");
            lt.Set(true); lt.Flashlight = true; yield return Frames(60); yield return Shot("flashlight_10m_bliz_on");
            lt.Flashlight = false; lt.Set(false);
        }

        // the lighthouse held still, its beam on the ground in view: the pool's lit metres along the beam, and the stills
        static IEnumerator House(LookTest lt, Vector3 fire, Vector3 a3, string name)
        {
            lt.Set(true); lt.Lighthouse = true; yield return Frames(10);
            var h = lt.HouseLight; if (!h) { Log("no lighthouse"); lt.Lighthouse = false; yield break; }
            var baseP = h.transform.position; baseP.y = O.Valley.Ground.SurfaceHeight(baseP.x, baseP.z);
            var toFire = fire - baseP; toFire.y = 0f; var beamDir = Quaternion.Euler(0f, 50f, 0f) * toFire.normalized;
            lt.HouseYaw = Mathf.Atan2(beamDir.x, beamDir.z) * Mathf.Rad2Deg; yield return Frames(10);
            var pts = new List<Vector3>(); for (int m = 10; m <= 60; m++) { var gp = baseP + beamDir * m; gp.y = O.Valley.Ground.SurfaceHeight(gp.x, gp.z); pts.Add(gp); }
            var dif = Diff(h.transform.position, pts, new List<Light> { h });
            int a = -1, b = -1; for (int k = 0; k < dif.Length; k++) if (dif[k] >= Lit) { if (a < 0) a = k + 10; b = k + 10; }
            float peak = 0f; int at = 0; for (int k = 0; k < dif.Length; k++) if (dif[k] > peak) { peak = dif[k]; at = k + 10; }
            Log($"HOUSE {name}: beam {h.transform.eulerAngles.x:0} deg down, pool on the ground from {a} to {b} m out (peak +{peak:0} at {at} m), sweeping {lt.settings.lighthouseSweep} deg/s");
            var pool = baseP + beamDir * Mathf.Max(20, at); var right = new Vector3(beamDir.z, 0f, -beamDir.x);
            Face(pool, pool + right * 16f - beamDir * 4f, 2f); yield return Frames(30);
            lt.Set(false); yield return Frames(30); yield return Shot(name + "_off");
            lt.Set(true); lt.Lighthouse = true; yield return Frames(40); yield return Shot(name + "_on");
            lt.HouseYaw = float.NaN; lt.Lighthouse = false; lt.Set(false);
        }

        // frame cost, blizzard at the small fire: look off, pass 1 (all pass-2 parts off), then each part added
        static IEnumerator Costs(LookTest lt, Vector3 fire, Vector3 a3)
        {
            Face(fire, fire + a3 * 2.6f, 16f);
            lt.Set(false); yield return Frames(30); yield return Measure("cost look off");
            lt.Set(true); lt.LitFlakes = false; lt.LitSmoke = false; lt.BigLamps = false; yield return Frames(40); yield return Measure("cost pass 1");
            lt.LitFlakes = true; yield return Frames(30); yield return Measure("cost + lit flakes");
            lt.LitSmoke = true; yield return Frames(30); yield return Measure("cost + lit smoke");
            lt.BigLamps = true; yield return Frames(30); yield return Measure("cost + fire lamps (all pass 2)");
            lt.Set(false);
        }
    }
}
