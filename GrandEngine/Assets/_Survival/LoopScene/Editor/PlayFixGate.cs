using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Camp;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop.EditorTools;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.LoopScene.EditorTools
{
    // PLAY-FIX (Lead 12-19, after the director's play of 9c68404b): a windowed gate for the three fixes.
    //   1. the warm zone = the lit pool: felt warmth at 1/2/3/5/8/15 m, old rule vs new, for a small and a big fire; the light's
    //      seen end on the snow measured from a top-down still (luminance along 8 rays) against the warm edge; stills at night
    //   2. the night air at 18/20/22/00/03/06, the old straight arc (pow 1) vs the new (pow 3)
    //   3. the buried box: aimed, the hint shows; hold F digs it out; hold F opens it (lid, light, sound), the lamp in the hands
    // Lines start "PLAYFIX"; stills go to reports/loopscene/playfix/.
    public static partial class LoopGate
    {
        public static void PlayFix()
        {
            seed = 1; sweepMode = true; frameN = 0;
            outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/loopscene/playfix/")); Directory.CreateDirectory(outDir); File.Delete(outDir + "stills.txt");
            running = true; errors = 0; firstError = ""; fails.Clear();
            Application.logMessageReceived += OnLog;
            LoopSceneTools.Make(); var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = seed;
            EditorSceneManager.OpenScene(LoopSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(PlayFixRun()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += GateInput.Tick; EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        static void PF(string s) => Debug.Log("PLAYFIX " + s);
        static float Felt(Vector3 chest) => FireRig.FeltCap(W.W.FeltC(chest), 35f); // the rig's cap (feltFireMaxC 35); the wind strip on top is left out

        static IEnumerator PlayFixRun()
        {
            CampRig camp = null; Expedition ex = null;
            while (T == null || !T.Ready || O == null || !O.Ready || W == null || !W.Ready || N == null || L == null || (camp = Object.FindAnyObjectByType<CampRig>()) == null || camp.Planted == 0 || (ex = Object.FindAnyObjectByType<Expedition>()) == null || ex.MazeN == 0) yield return null;
            var gd = O.Valley.Ground; var cb = C; if (cb) { cb.Warmth = 100f; cb.Hold = true; }
            Vector3 G(Vector3 p) { p.y = gd.SurfaceHeight(p.x, p.z); return p; }
            var ns = N; var fire = ns.Camp; var pl = O.Valley.Player.transform; var snow = O.Snow;
            yield return Seconds(2f);

            // ---- 2. the night air ----
            var clk = O.Clock; var cs = clk.S; var m = ns.Settings.mild; float powWas = m.nightArcPow;
            float TAt(float h) { float day = GE.Survival.One.DayClock.DayS(cs), night = GE.Survival.One.DayClock.NightS(cs); return h >= 7f && h < 19f ? (h - 7f) / 12f * day : day + Mathf.Repeat(h - 19f, 24f) / 12f * night; }
            float[] hours = { 12f, 18f, 19f, 20f, 22f, 0f, 3f, 4.6f, 6f };
            float t0c = clk.T;
            // the air NightScene gives (its own formula, the arc's shape old = pow 1, new = this build's), plus the cold start's shift
            float Air(float h, float pow)
            {
                float t = TAt(h), tn = Mathf.Repeat(t, GE.Survival.One.DayClock.CycleS(cs)) - GE.Survival.One.DayClock.DayS(cs);
                float arc = tn < 0f ? 0f : Mathf.Clamp01(tn / Mathf.Max(1f, GE.Survival.One.DayClock.NightS(cs) - GE.Survival.One.DayClock.TurnS(cs)));
                float nightC = Mathf.Lerp(m.nightDuskC, m.nightDawnC, 1f - Mathf.Pow(1f - arc, pow));
                return Mathf.Lerp(nightC, m.dayAirC, GE.Survival.One.DayClock.Daylight(cs, t)) + NightScene.ColdShiftC;
            }
            PF($"air: cold start shift {NightScene.ColdShiftC:0.0} C (both columns), arc pow old 1 / new {m.nightArcPow:0.#}");
            foreach (float h in hours) PF($"air {Mathf.FloorToInt(h):00}:{Mathf.RoundToInt(Mathf.Repeat(h, 1f) * 60f):00}  old {Air(h, 1f):0.0}  new {Air(h, m.nightArcPow):0.0}");
            float aDay = Air(12f, m.nightArcPow), a20 = Air(20f, m.nightArcPow), aCold = Air(4.6f, m.nightArcPow), share = (aDay - a20) / Mathf.Max(0.1f, aDay - aCold);
            PF($"air: day {aDay:0.0}, 20:00 {a20:0.0}, coldest {aCold:0.0}: 20:00 is {share * 100f:0}% of the way to the coldest");
            Check(share > 0.4f && share < 0.65f, $"PLAYFIX night air about half way to the coldest by 20:00 ({share * 100f:0}%)");
            // live check: the rig's air a few s after setting 20:00 (the weather blends in)
            clk.Set(TAt(20f)); yield return Seconds(6f); PF($"air live at 20:00 after 6 s: {snow.AirC:0.0} (formula {a20:0.0})");
            // ---- 5. the cold start (director 12-19): felt and the bar's life, unclothed / clothed, day, dusk, coldest ----
            float zk = cb ? cb.Cold.zeroK : 0.104f, clothes = GE.Survival.Camp.FrozenDead.I ? GE.Survival.Camp.FrozenDead.I.settings.frozen.clothesC : 6f;
            foreach (var (h, word) in new[] { (12f, "day"), (18.4f, "dusk"), (4.6f, "coldest") })
            {
                clk.Set(TAt(h)); yield return Seconds(6f);
                float wind = snow.Weather.WindMs, air = Air(h, m.nightArcPow);
                var r = GE.Survival.Snow.Felt.At(snow.Settings.felt, air, wind, pl.position.y, 0f, 0f, snow.ColdFloorY);
                float bare = r.FeltC, dressed = bare + clothes;
                string Bar(float f) => f >= 0f ? "holds / refills" : $"empties in {100f / (zk * -f):0} s";
                PF($"cold {word} ({h:0.0} h): air {air:0.0}, wind {wind:0.0} m/s (live), felt unclothed {bare:0.0} ({Bar(bare)}), clothed {dressed:0.0} ({Bar(dressed)}); HUD felt now {(cb ? cb.FeltNow : 0f):0.0}");
            }
            clk.Set(t0c);

            // ---- 3. the buried box (by day) ----
            var box = ex.BoxAt; var fromFire = Flat(box - fire).normalized; var side = Vector3.Cross(Vector3.up, fromFire);
            var standAt = G(box - fromFire * 2.0f); O.Move.Place(standAt, Mathf.Atan2(fromFire.x, fromFire.z) * Mathf.Rad2Deg); yield return Seconds(1.5f);
            GateInput.Begin(); var fc = O.Valley.Camera;
            PF($"box look: camera {(fc ? fc.GetType().Name : "none")}, settings {(fc && fc.Settings != null ? "yes" : "NONE")}, before: dist {ex.BoxDistNow:0.00} m, aim off {ex.BoxAimDegNow:0.0} deg");
            yield return LookBox(fc, box); 
            PF($"box look after: dist {ex.BoxDistNow:0.00} m (reach {ex.settings.boxReachM}), aim off {ex.BoxAimDegNow:0.0} deg (cone {ex.settings.boxAimDeg}), cam yaw {fc.Yaw:0} pitch {fc.Pitch:0}");
            PF($"box: snow over its top {ex.SnowOverBoxM * 100f:0} cm, aimed {ex.BoxAimed}, hint '{W.LastSay}'");
            Check(ex.BoxAimed && W.LastSay.Contains("hold F to dig"), "PLAYFIX box aimed (buried): 'hold F to dig it out' shown");
            yield return Grab("b1_box_aimed_buried", $"PLAY-FIX: aiming at the buried box (hint '{W.LastSay}')");
            float td = Time.time; GateInput.Hold(Key.F, true); bool shotDig = false;
            while (!ex.Uncovered && Time.time - td < 60f) { if (!shotDig && ex.FScoops >= 3) { shotDig = true; yield return Grab("b2_box_digging", $"PLAY-FIX: hold F digs: snow thrown off ({ex.FScoops} scoops)"); } yield return null; }
            GateInput.Hold(Key.F, false); yield return Frames(4);
            PF($"box dig: hold F {Time.time - td:0.0} s, {ex.FScoops} scoops, uncovered {ex.Uncovered}, snow over {ex.SnowOverBoxM * 100f:0} cm");
            Check(ex.Uncovered, "PLAYFIX hold F digs the box out");
            yield return LookBox(fc, box);
            PF($"box dug look: dist {ex.BoxDistNow:0.00} m, aim off {ex.BoxAimDegNow:0.0} deg");
            PF($"box dug: aimed {ex.BoxAimed}, hint '{W.LastSay}'");
            Check(ex.BoxAimed && W.LastSay.Contains("hold F to open"), "PLAYFIX box dug out: 'hold F to open it' shown");
            yield return Grab("b3_box_aimed_dug", $"PLAY-FIX: the dug-out box aimed (hint '{W.LastSay}')");
            float to = Time.time; GateInput.Hold(Key.F, true); while (!ex.BoxOpen && Time.time - to < 5f) yield return null;
            float held = Time.time - to; yield return Seconds(0.25f);
            Shot("b4_box_opening", box - fromFire * 3.2f + side * 1.4f + Vector3.up * 1.9f, box + Vector3.up * 0.3f, "PLAY-FIX: the box opening: the lid swings up, a warm light from inside");
            GateInput.Hold(Key.F, false); yield return Seconds(0.6f);
            Shot("b5_box_open", box - fromFire * 3.2f + side * 1.4f + Vector3.up * 1.9f, box + Vector3.up * 0.3f, $"PLAY-FIX: the box open, {(ex.HasLamp ? "the lamp taken" : "no lamp in it (light.box_lamp off)")}");
            PF($"box open: hold {held:0.00} s, lamp taken {ex.HasLamp}, said '{W.LastSay}', clunk clip {(Resources.Load<AudioClip>("Sfx/stone_clack_01") ? "found" : "MISSING")}, click clip {(Resources.Load<AudioClip>("Sfx/lamp_on") ? "found" : "MISSING")}");
            Check(ex.BoxOpen && ex.HasLamp == Expedition.BoxLamp, $"PLAYFIX hold F opens the box, a lamp in the hands only with light.box_lamp on ({ex.HasLamp})");
            ex.SetLamp(false);

            // ---- 5b. the cold hurts before the end: unclothed, flat day, in the open (40 m from the fire); stills at bar 60 / 35 / 15 ----
            {
                clk.Set(TAt(12f)); var openAt = G(fire - fromFire * 40f); O.Move.Place(openAt, 0f); yield return Seconds(5f);
                bool wasClothes = GE.Survival.Camp.FrozenDead.ClothesOn; if (GE.Survival.Camp.FrozenDead.I) GE.Survival.Camp.FrozenDead.I.SetClothes(false);
                cb.Warmth = 100f; cb.Hold = false; float tc = Time.time; int at = 0; float[] marks = { 60f, 35f, 15f };
                var heardT = new Dictionary<AudioSource, float>(); string lastStage = "";
                while (at < marks.Length && Time.time - tc < 300f && !cb.Dying)
                {
                    if (cb.Stage.ToString() != lastStage) { lastStage = cb.Stage.ToString(); PF($"cold open day: stage {lastStage} at bar {cb.Warmth:0} after {Time.time - tc:0} s"); }
                    foreach (var src in Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
                    {
                        if (!src.isPlaying || !src.clip) { heardT.Remove(src); continue; }
                        bool fresh = !heardT.TryGetValue(src, out float was) || src.time < was; heardT[src] = src.time;
                        if (fresh && !src.loop) PF($"cold open day: heard '{src.clip.name}' at bar {cb.Warmth:0} ({cb.Stage}), vol {src.volume:0.00}");
                    }
                    if (cb.Warmth <= marks[at]) { PF($"cold open day: bar {cb.Warmth:0} after {Time.time - tc:0} s, felt {cb.FeltNow:0.0}, rate {cb.RateNow:0.00}/s, stage {cb.Stage}, frost {cb.IceAmount:0.00}, health {cb.Health:0}"); yield return Grab($"c_open_day_bar{marks[at]:0}", $"PLAY-FIX item 5: unclothed, flat day, in the open, bar {cb.Warmth:0} after {Time.time - tc:0} s"); at++; }
                    yield return null;
                }
                float rate = cb.RateNow; cb.Hold = true; cb.Warmth = 100f; cb.Health = 100f;
                PF($"cold open day: a full bar would last {(rate < 0f ? 100f / -rate : 0f):0} s at {rate:0.00}/s");
                if (GE.Survival.Camp.FrozenDead.I && wasClothes) GE.Survival.Camp.FrozenDead.I.SetClothes(true);
            }

            // ---- the key list's "hold left mouse: punch a thin tree down": true here? ----
            {
                var loop = Object.FindAnyObjectByType<GE.Survival.Loop.LoopRig>(); var axe = Object.FindAnyObjectByType<WoodAxe>();
                WoodAxe.Standing thin = null; int nThin = 0; float bd = 1e9f;
                if (loop && axe) foreach (var t in axe.Trees) if (!t.Falling && t.Go && loop.Thin(t)) { nThin++; float d = Flat(t.At - fire).magnitude; if (d < bd) { bd = d; thin = t; } }
                PF($"punch: {nThin} thin standing trees in the scene, nearest {(thin != null ? $"{bd:0} m from the fire, butt {thin.ButtCm:0} cm{(thin.Burnt ? " burnt" : "")}" : "none")}");
                if (thin != null)
                {
                    var tf = Flat(thin.At - fire).normalized; O.Move.Place(G(thin.At - tf * (1.3f + thin.ButtCm * 0.005f)), Mathf.Atan2(tf.x, tf.z) * Mathf.Rad2Deg); yield return Seconds(1f);
                    var fcp = O.Valley.Camera; var dd = thin.At - O.Valley.Player.transform.position; fcp.Yaw = Mathf.Atan2(dd.x, dd.z) * Mathf.Rad2Deg; fcp.Pitch = 5f; yield return Frames(6);
                    int hf0 = loop.HandFelled; float tp = Time.time; loop.GateTree = thin; GateInput.Mouse(true);
                    while (loop.HandFelled == hf0 && Time.time - tp < 120f) { cb.Warmth = 100f; yield return null; }
                    GateInput.Mouse(false); loop.GateTree = null; yield return Frames(4);
                    PF($"punch: held left mouse {Time.time - tp:0.0} s, felled by hand {loop.HandFelled - hf0}");
                    Check(loop.HandFelled > hf0, "PLAYFIX the key list's punch is true here: a thin tree came down by hand");
                }
                else Check(false, "PLAYFIX a thin tree to punch stands in this scene");
            }

            // ---- 1. the warm zone = the lit pool (night) ----
            float bt = 0f, bl = 9f; for (float s = 0f; s < 200000f; s += 60f) { clk.Set(s); if (clk.Light < bl - 1e-4f) { bl = clk.Light; bt = s; } if (s > 0f && Mathf.Abs(clk.T - s) > 1f) break; }
            clk.Set(bt); clk.Paused = true;
            var awayDir = Flat(fire - ex.LightAt).normalized; if (awayDir.sqrMagnitude < 0.5f) awayDir = Vector3.forward;
            O.Move.Place(G(fire + awayDir * 25f), 0f); yield return Seconds(1f); // out of the pool and the shots
            // light the camp: a few dry branches on it, a match
            float kwSmall = 2.5f, kwBig = 18f;
            yield return FeedTo(fire, kwSmall, 4f, 1);
            yield return PoolCheck(fire, "small");
            yield return FeedTo(fire, kwBig, 40f, 26);
            yield return PoolCheck(fire, "big");
            clk.Paused = false;
            GateInput.End(); EditorApplication.update -= GateInput.Tick;
            sweepMode = false; Done();
        }

        // a still of the whole game view (OnGUI included: the hint line, the frost, the back gauge), as the player sees it
        static string grabName; static bool grabbed;
        sealed class Grabber : MonoBehaviour
        {
            void OnEnable() => StartCoroutine(Loop());
            IEnumerator Loop()
            {
                var w = new WaitForEndOfFrame();
                while (true)
                {
                    yield return w; if (grabName == null) continue;
                    var tex = ScreenCapture.CaptureScreenshotAsTexture(); if (!tex) continue;
                    File.WriteAllBytes(outDir + grabName + ".png", tex.EncodeToPNG()); Debug.Log($"LOOPA still {grabName}: {tex.width}x{tex.height} game view"); Object.Destroy(tex); grabName = null; grabbed = true;
                }
            }
        }
        static IEnumerator Grab(string name, string note)
        {
            if (!Object.FindAnyObjectByType<Grabber>()) new GameObject("PlayFix grabber").AddComponent<Grabber>();
            grabbed = false; grabName = name; int k = 0; while (!grabbed && k++ < 30) yield return null;
            if (!grabbed) { grabName = null; Shot(name, null, null, note + " (camera only: the game view grab failed)"); yield break; }
            File.AppendAllText(outDir + "stills.txt", $"{name}.png: {note} (the game view, overlays included)\n");
        }

        // the camera turned to the box as a player would (heading on it, looking down at it)
        static IEnumerator LookBox(GE.Survival.Core.FollowCamera fc, Vector3 box)
        {
            var d = box - O.Valley.Player.transform.position; fc.Yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; fc.Pitch = 28f;
            yield return Frames(10);
        }

        // branches laid across the camp till its free output reaches kw (then a short settle), lit if it is out
        static IEnumerator FeedTo(Vector3 fire, float kw, float maxKw, int maxPieces)
        {
            int k = 0; float t = Time.time;
            while (N.CampKw() < kw && k < maxPieces && Time.time - t < 240f)
            {
                var d = Quaternion.Euler(0f, k * 67f, 0f) * Vector3.forward; float len = kw > 8f ? 1.4f : 0.9f, cm = kw > 8f ? 7f : 3.5f;
                var pc = W.W.MakeOf("branch", cm, len, 0f, fire - d * len * 0.5f, fire + d * len * 0.5f); W.W.Pieces.Add(pc); W.PlaceAt(pc, fire + Vector3.up * (0.1f + 0.04f * (k % 4)), d); k++;
                if (k == 1 && N.CampKw() < 0.05f) W.W.Light(pc, pc.A, true);
                yield return Seconds(kw > 8f ? 4f : 8f);
            }
            float w = Time.time; while (Time.time - w < 25f && (N.CampKw() < kw * 0.85f || N.CampKw() > maxKw)) yield return null;
            PF($"fed {k} branches: camp {N.CampKw():0.0} kW");
        }

        static IEnumerator PoolCheck(Vector3 fire, string tag)
        {
            WoodGroup g = null; float bd = 9f; foreach (var gr in W.W.Groups) { float d = Flat(gr.At - fire).magnitude; if (!gr.Held && d < bd) { bd = d; g = gr; } }
            if (g == null) { Check(false, $"PLAYFIX {tag}: no camp fire"); yield break; }
            var at = g.At; float kw = g.Kw - g.CarriedKw, edge = W.W.WarmEdgeM(g);
            // felt, new and old rule, on four sides
            string Row()
            {
                var s = ""; foreach (float d in new[] { 1f, 2f, 3f, 5f, 8f, 15f })
                { float sum = 0f; for (int q = 0; q < 4; q++) { var dir = Quaternion.Euler(0f, 45f + 90f * q, 0f) * Vector3.forward; var p = at + dir * d; p.y = O.Valley.Ground.SurfaceHeight(p.x, p.z) + 1.2f; sum += Felt(p); } s += $" {d:0} m {sum / 4f:0.0}"; }
                return s;
            }
            string nw = Row(); W.W.Set.warmPool = false; string old = Row(); W.W.Set.warmPool = true;
            PF($"{tag} fire {kw:0.0} kW, warm edge {edge:0.0} m; felt NEW{nw}");
            PF($"{tag} fire {kw:0.0} kW; felt OLD{old}");
            yield return Frames(3);
            var lamps = new List<Light>(); foreach (var v in Object.FindObjectsByType<FireView>(FindObjectsSortMode.None)) if (v.isActiveAndEnabled && v.Lamp && v.Lamp.enabled && Flat(v.transform.position - at).magnitude < 1.5f) lamps.Add(v.Lamp);
            float range = lamps.Count > 0 ? lamps[0].range : 0f, inten = lamps.Count > 0 ? lamps[0].intensity : 0f;
            foreach (var v in Object.FindObjectsByType<FireView>(FindObjectsSortMode.None)) if (v.isActiveAndEnabled && Flat(v.transform.position - at).magnitude < 3f) PF($"{tag} view '{v.name}' at {Flat(v.transform.position - at).magnitude:0.0} m: pool {v.PoolM:0.0}, lamp {(v.Lamp && v.Lamp.enabled ? $"range {v.Lamp.range:0.0} intensity {v.Lamp.intensity:0.0}" : "off")}");
            // markers at the warm edge: four thin dark poles (no collider), between the sample rays
            var marks = new List<GameObject>();
            for (int q = 0; q < 4; q++)
            {
                var dir = Quaternion.Euler(0f, 90f * q, 0f) * Vector3.forward; var p = at + dir * edge; p.y = O.Valley.Ground.SurfaceHeight(p.x, p.z);
                var mk = GameObject.CreatePrimitive(PrimitiveType.Cylinder); Object.DestroyImmediate(mk.GetComponent<Collider>()); mk.name = "PLAYFIX edge marker";
                mk.transform.position = p + Vector3.up * 0.5f; mk.transform.localScale = new Vector3(0.05f, 0.5f, 0.05f); marks.Add(mk);
            }
            yield return Frames(3);
            // top-down: the luminance of the snow along 8 rays (between the markers), the seen end = where it falls to 10% / 5% of the way from the far snow to the snow at 1 m
            var fcam = O.Valley.Camera; var cam = fcam.GetComponent<Camera>(); fcam.enabled = false;
            float hgt = 2f * edge + 6f; cam.transform.position = at + Vector3.up * hgt; cam.transform.rotation = Quaternion.LookRotation(Vector3.down, Vector3.forward);
            const int Wd = 1280, Ht = 720; var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var oldT = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = oldT; RenderTexture.ReleaseTemporary(rt);
            float Lum(Vector3 w) { var vp = cam.WorldToViewportPoint(w); var sp = new Vector2(vp.x * Wd, vp.y * Ht); int x = Mathf.Clamp((int)sp.x, 0, Wd - 1), y = Mathf.Clamp((int)sp.y, 0, Ht - 1); float s = 0f; int n = 0; for (int j = -2; j <= 2; j++) for (int i = -2; i <= 2; i++) { var c = tex.GetPixel(Mathf.Clamp(x + i, 0, Wd - 1), Mathf.Clamp(y + j, 0, Ht - 1)); s += 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b; n++; } return s / n; }
            float far = edge * 1.8f + 2f; var ends10 = new List<float>(); var ends5 = new List<float>(); string prof = "";
            for (int q = 0; q < 8; q++)
            {
                var dir = Quaternion.Euler(0f, 22.5f + 45f * q, 0f) * Vector3.forward; Vector3 P(float d) { var p = at + dir * d; p.y = O.Valley.Ground.SurfaceHeight(p.x, p.z); return p; }
                float bg = Lum(P(far)), near = Lum(P(1f)); float e10 = 0f, e5 = 0f;
                for (float d = 1f; d <= far; d += 0.1f) { float f = (Lum(P(d)) - bg) / Mathf.Max(1e-4f, near - bg); if (f >= 0.10f) e10 = d; if (f >= 0.05f) e5 = d; }
                ends10.Add(e10); ends5.Add(e5);
                if (q == 0) for (float d = 1f; d <= far + 0.01f; d += 1f) prof += $" {d:0}:{Lum(P(d)):0.000}";
            }
            ends10.Sort(); ends5.Sort(); float m10 = (ends10[3] + ends10[4]) * 0.5f, m5 = (ends5[3] + ends5[4]) * 0.5f;
            File.WriteAllBytes(outDir + $"n_{tag}_topdown.png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            File.AppendAllText(outDir + "stills.txt", $"n_{tag}_topdown.png: PLAY-FIX {tag} fire {kw:0.0} kW from above at night; poles at the warm edge {edge:0.0} m\n");
            fcam.enabled = true;
            PF($"{tag} light: range {range:0.0} m, intensity {inten:0.00}; seen end on the snow (median of 8 rays) {m10:0.0} m at 10%, {m5:0.0} m at 5%; warm edge {edge:0.0} m; profile{prof}");
            Check(Mathf.Abs(m5 - edge) < Mathf.Max(0.8f, 0.2f * edge), $"PLAYFIX {tag}: the lit pool ends near the warm edge (seen, 5% above the dark, {m5:0.0} m vs warm {edge:0.0} m)");
            if (FireLight.On) Check(Mathf.Abs(m5 - edge) <= 0.3f, $"PLAYFIX {tag}: FIRE-LIGHT-1 on, the 5% line lies on the warm edge within 0.3 m ({m5:0.00} m vs warm {edge:0.00} m)");
            var sd = Vector3.Cross(Vector3.up, Vector3.forward);
            Shot($"n_{tag}_side", at - Vector3.forward * (edge + 4f) + sd * 2f + Vector3.up * 2.6f, at + Vector3.forward * 1.5f, $"PLAY-FIX {tag} fire {kw:0.0} kW at night, eye height-ish; poles at the warm edge {edge:0.0} m");
            foreach (var mk in marks) Object.Destroy(mk);
            yield return null;
        }
    }
}
