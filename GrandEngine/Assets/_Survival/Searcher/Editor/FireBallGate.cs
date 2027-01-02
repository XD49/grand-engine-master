using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Look.Forest;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.LoopScene.EditorTools;
using GE.Survival.One;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Searcher.EditorTools
{
    // FIRE-LIGHT-FIX-1's check in the director's own world at night, batch:
    //   -executeMethod GE.Survival.Searcher.EditorTools.FireBallGate.RunAndQuit -fbOut <folder> -mySwitches <his csv>
    // Before and after stills, and what draws the ball: each thing that glows is taken out alone. What the check forces is said by FORCED.
    [InitializeOnLoad]
    public static class FireBallGate
    {
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        static readonly string dir = Arg("-fbOut"); static int fails, frame = -1, errs;
        static readonly Stack<IEnumerator> stack = new Stack<IEnumerator>();
        static FireBallGate() { if (dir != null) EditorApplication.update += Step; }
        static void Say(string s) { Debug.Log("FIREBALL " + s); File.AppendAllText(Path.Combine(dir, "fireball.txt"), s + "\n"); }
        static void Check(bool ok, string s) { if (!ok) fails++; Say((ok ? "PASS " : "FAIL ") + s); }
        public static void RunAndQuit() { Directory.CreateDirectory(dir); File.Delete(Path.Combine(dir, "fireball.txt")); LoopSceneTools.Land().seed = int.TryParse(Arg("-fbSeed"), out int s) ? s : 1; EditorApplication.delayCall += () => SleeperStart.Play(); }
        static void Step()
        {
            if (!EditorApplication.isPlaying || Time.frameCount == frame) return;
            if (frame < 0) Application.logMessageReceived += (m, t, k) => { if (k == LogType.Exception || k == LogType.Error || k == LogType.Assert) { errs++; if (errs < 6) Say("  error: " + m); } };
            frame = Time.frameCount; if (GateInput.On) GateInput.Tick();
            try { if (stack.Count == 0) stack.Push(Run()); while (stack.Count > 0) { var top = stack.Peek(); if (!top.MoveNext()) { stack.Pop(); continue; } if (top.Current is IEnumerator inner) { stack.Push(inner); continue; } return; } } catch (System.Exception e) { fails++; Say("EXCEPTION " + e); }
            EditorApplication.update -= Step; Say($"errors in the run: {errs}"); Say($"RESULT FIREBALL: {(fails == 0 ? "PASSED" : fails + " FAILED")}"); EditorApplication.Exit(fails == 0 ? 0 : 1);
        }

        static OneRig one; static ColdBody body; static WoodFireRig wood; static CrashWatchRig cw; static Transform Him => one.Valley.Player.transform;
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static void Keep() { if (body && !body.Dying) { body.Warmth = 100f; body.Health = 100f; } }
        static IEnumerator Wait(float s) { float u = Time.time + s; while (Time.time < u) { Keep(); yield return null; } }
        static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) { Keep(); yield return null; } }
        const int W = 1280, H = 720;
        static Camera eye; static RenderTexture rt;
        // from his own camera as it stands (or from a place), with the game's own post
        static Color32[] Still(string name, Vector3? from = null, Vector3 to = default)
        {
            if (!eye) { eye = new GameObject("fireball still").AddComponent<Camera>(); rt = new RenderTexture(W, H, 24); }
            var main = one.Valley.Camera.Cam; eye.CopyFrom(main); eye.enabled = false; LookTest.PostOn(eye); eye.targetTexture = rt; eye.aspect = (float)W / H;
            if (from.HasValue) { eye.transform.position = from.Value; eye.transform.LookAt(to); } else eye.transform.SetPositionAndRotation(main.transform.position, main.transform.rotation);
            eye.Render(); RenderTexture.active = rt; var t = new Texture2D(W, H, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, W, H), 0, 0); t.Apply(); RenderTexture.active = null;
            if (name != null) File.WriteAllBytes(Path.Combine(dir, name + ".png"), t.EncodeToPNG()); var px = t.GetPixels32(); Object.Destroy(t); return px;
        }
        // the mean red of a small patch round a place in the world, as the last still saw it; -1 = not in the picture
        static float Red(Color32[] px, Vector3 at, int r = 6)
        {
            var v = eye.WorldToViewportPoint(at); int x = (int)(v.x * W), y = (int)(v.y * H); if (v.z <= 0f || x < r || y < r || x >= W - r || y >= H - r) return -1f;
            float s = 0f; int n = 0; for (int i = -r; i <= r; i++) for (int j = -r; j <= r; j++) { s += px[(y + j) * W + x + i].r; n++; } return s / n;
        }
        static string Lamps(FireView v) => string.Join("; ", v.GetComponentsInChildren<Light>().Select(l => $"{l.name} on {l.enabled} strength {l.intensity:0.0000} reach {l.range:0.0000} at {l.transform.position - v.transform.position:0.000}"));
        static FireView Biggest() => FireView.All.Where(v => v && v.isActiveAndEnabled && !v.Held).OrderByDescending(v => v.KwShown).FirstOrDefault();

        static IEnumerator Run()
        {
            float up = Time.realtimeSinceStartup;
            while (!(one = Object.FindAnyObjectByType<OneRig>()) || !one.Ready || !(cw = CrashWatchRig.I) || !cw.Built || CrashWatchRestart.BlackUp || !(wood = Object.FindAnyObjectByType<WoodFireRig>()) || wood.W == null) { if (Time.realtimeSinceStartup - up > 900f) { Check(false, "the world came up (900 s)"); yield break; } yield return null; }
            body = Object.FindAnyObjectByType<ColdBody>(); foreach (var d in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) d.enabled = false;
            Say($"switches: no_air_ball {FireAirGlow.On}, torch_light_at_tip {TorchTip.On}, airglow {ForestLook.AirGlow}, airshafts {ForestLook.AirShafts}, light_follows_warmth {FireLight.On}, torch {LoopTorch.On}"); Check(FireAirGlow.On && TorchTip.On, "both are on without a row in his file");
            var c = one.Clock; c.Set(DayClock.DayS(c.S) + 0.35f * DayClock.NightS(c.S)); Say($"FORCED: the clock set to {c.Face}"); yield return Wait(8f);
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-fbGround") >= 0) { yield return Ground(); yield break; }
            yield return Fire(); yield return Torch(); yield return Ground();
        }

        static IEnumerator Fire()
        {
            var v = Biggest(); Check(v, "a fire burns"); if (!v) yield break;
            foreach (var o in FireView.All.Where(o => o && o.isActiveAndEnabled)) Say($"  fire {o.KwShown:0.0} kW, {Flat(o.transform.position - v.transform.position).magnitude:0.0} m from the biggest: {Lamps(o)}");
            // 8 m from it, where nothing stands between
            Vector3 best = Him.position; float bq = -1f; var f = v.transform.position + Vector3.up * 1.2f;
            for (int k = 0; k < 36; k++) { var d = Quaternion.Euler(0f, k * 10f, 0f) * Vector3.forward; var p = v.transform.position + d * 8f; p.y = cw.T.Player.SupportHeight(p.x, p.z) + 1.6f; float q = 0f; for (int j = 0; j < 4; j++) if (!Physics.Linecast(p + d * 2.5f + Vector3.up * 0.6f, f + Vector3.up * j)) q++; if (Mathf.Abs(p.y - 1.6f - v.transform.position.y) > 2f) q -= 3f; if (q > bq) { bq = q; best = p; } }
            best.y -= 1.5f; var to = v.transform.position - best; float yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; cw.T.Player.Teleport(best, yaw); one.Valley.Camera.ResetView(yaw); Say($"FORCED: put 8 m from the biggest fire, {v.KwShown:0.0} kW"); yield return Wait(4f);
            v = FireView.All.Where(o => o && o.isActiveAndEnabled && !o.Held).OrderBy(o => Flat(o.transform.position - v.transform.position).magnitude).First();
            var near = v.Lamp; var far = v.GetComponentsInChildren<Light>().FirstOrDefault(l => l != near && l.enabled);
            string was = Lamps(v); FireAirGlow.On = false; var a = Still("fire_1_before"); string off = Lamps(v); FireAirGlow.On = true; var b = Still("fire_2_after"); string on = Lamps(v);
            Say("  lamps: " + was); Check(was == off && was == on, "the fire's lamps are the same with it on and off");
            foreach (var l in new[] { near, far }) if (l) Say($"  red in the picture at '{l.name}' ({l.transform.position.y - v.transform.position.y:0.0} m over the fire): before {Red(a, l.transform.position):0}, after {Red(b, l.transform.position):0}");
            // above the frame of his own camera: looked at from his place, a little up
            var eyeAt = one.Valley.Camera.Cam.transform.position; var aim = far ? (near.transform.position + far.transform.position) * 0.5f : near.transform.position;
            FireAirGlow.On = false; a = Still("fire_3_before_up", eyeAt, aim); FireAirGlow.On = true; b = Still("fire_4_after_up", eyeAt, aim);
            foreach (var l in new[] { near, far }) if (l) { float ra = Red(a, l.transform.position), rb = Red(b, l.transform.position); Say($"  looking up, red at '{l.name}': before {ra:0}, after {rb:0}"); if (l == far && ra >= 0f) Check(ra > rb + 15f, "the ball at the high lamp was there before and is gone"); }
            float s0 = FireAirGlow.S.softM; foreach (float m in new[] { 1.5f, 4f }) { FireAirGlow.S.softM = m; Still($"fire_4_soft_{m:0.0}", eyeAt, aim); } FireAirGlow.S.softM = s0;
            // what else glows there: each taken out alone, in the same frame
            FireAirGlow.On = false; var quads = Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).Where(r => r.enabled && r.name == "Halo (look test)").ToArray(); foreach (var r in quads) r.enabled = false; Still("fire_5_before_no_halo", eyeAt, aim); foreach (var r in quads) r.enabled = true;
            FireAirGlow.On = true; foreach (var r in quads) r.enabled = false; Still("fire_6_after_no_halo", eyeAt, aim); foreach (var r in quads) r.enabled = true;
            bool g = ForestLook.AirGlow, s = ForestLook.AirShafts; FireAirGlow.On = false; ForestLook.AirGlow = ForestLook.AirShafts = false; yield return Frames(3); Still("fire_7_before_lit_air_off", eyeAt, aim); ForestLook.AirGlow = g; ForestLook.AirShafts = s; FireAirGlow.On = true; yield return Frames(3);
        }

        static FireView Held() => FireView.All.FirstOrDefault(v => v && v.isActiveAndEnabled && v.Held);
        static bool Off(out float m) { m = 0f; var v = Held(); if (!v || !v.Lamp || !TorchTip.Flame(v, out var f)) return false; m = (v.Lamp.transform.position - f).magnitude; return true; }
        static IEnumerator Torch()
        {
            // away from the fires, on open snow
            var away = Flat(Him.position - Biggest().transform.position).normalized; Vector3 at = Him.position; for (float d = 25f; d < 60f; d += 5f) { at = Him.position + away * d; at.y = cw.T.Player.SupportHeight(at.x, at.z); if (!Physics.CheckSphere(at + Vector3.up * 1.6f, 1.2f)) break; }
            float yaw = Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg; cw.T.Player.Teleport(at + Vector3.up * 0.1f, yaw); one.Valley.Camera.ResetView(yaw); Say("FORCED: put on open snow away from the fires"); yield return Wait(3f);
            var p = Stick(); Say($"  a found stick: {p.Cm} cm, {p.Len} m; wind {wood.WindMs:0.0} m/s"); yield return Frames(2);
            bool took = wood.TakeIntoHand(p); Lit(p); yield return Wait(2f); Check(took && wood.Live == p && Held(), "FORCED: a burning stick is in the hand"); if (!Held()) yield break;
            yield return Pair("torch_1", "fresh"); GateInput.Begin(); GateInput.Hold(Key.W, true); yield return Follow("walking", 4f); GateInput.Hold(Key.W, false);
            float burn = LoopTorch.S.burnGs; LoopTorch.S.burnGs = burn * 100f; yield return Follow("burning shorter (FORCED: a hundred times as fast)", 60f, () => TorchRule.Left(p) < 0.5f); LoopTorch.S.burnGs = burn; yield return Wait(4f);
            float drawn = LoopTorch.I && LoopTorch.I.Torches.TryGetValue(p, out var t) ? t.Drawn : -1f; Say($"  {drawn * p.Len:0.00} m of {p.Len:0.00} m left"); yield return Pair("torch_2_short", "burnt shorter"); Check(drawn > 0f && drawn < 0.7f, "it did burn shorter");
            // the wind puts a let-go stick to embers at once: no flame, no lamp to judge
            var hook = wood.W.WindHook; wood.W.WindHook = _ => (Vector2.right, 0f); Say("FORCED: no wind at the wood for the set down and the throw");
            yield return Down(p, "set down", () => wood.SetDown()); p = Stick(); yield return Frames(2); wood.TakeIntoHand(p); Lit(p); yield return Wait(2f); yield return Down(p, "thrown", () => wood.ThrowTop()); wood.W.WindHook = hook;
        }
        // what puts a let-go stick out: the numbers of the fire's own rule (WoodFire, case Burning) on the step a part stops flaming
        static string Rule(WoodPiece p, int i)
        {
            var s = wood.W.Set; var g = p.S[i]; float self = s.selfShare * s.kjPerKg * 2f * Mathf.Sqrt(g.Kg0 * g.Kg) / wood.W.LifeS(p.LifeCm);
            return $"own heat {self:0.000} + from others {g.QOther:0.000} kW, needs {wood.W.KeepNeed(p.FireCm):0.000} ({p.FireCm:0.0} cm to the fire, {p.Cm:0.0} cm drawn; at {p.Cm:0.0} cm it would need {wood.W.KeepNeed(p.Cm):0.000}); wood left {g.Kg / Mathf.Max(1e-5f, g.Kg0) * 100f:0}%, turns to embers at {s.emberShare * 100f:0}%; wet {g.Wet:0.00}, snow over it {g.Cover:0.00}, buried {g.Buried}";
        }
        static IEnumerator Ground()
        {
            var away = Flat(Him.position - Biggest().transform.position).normalized; var at = Him.position + away * 30f; at.y = cw.T.Player.SupportHeight(at.x, at.z); float yaw = Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg; cw.T.Player.Teleport(at + Vector3.up * 0.1f, yaw); one.Valley.Camera.ResetView(yaw); yield return Wait(3f);
            bool fat = WoodFire.FatSticksOn; Say($"THE GROUND: fire.fat_sticks {fat}");
            yield return LetGo("as his file", false, null); WoodFire.FatSticksOn = false; yield return LetGo("FORCED fire.fat_sticks off", false, null); WoodFire.FatSticksOn = fat;
            // the game's own way to keep it: changing to the weapon lays the torch at his feet and keeps it lit (LoopModes, LoopTorch.KeepLit)
            yield return LetGo("laid down and kept lit", true, "torch_4_lit_on_ground");
        }
        static IEnumerator LetGo(string what, bool keep, string still)
        {
            var p = Stick(); yield return Frames(2); wood.TakeIntoHand(p); Lit(p); yield return Wait(3f); if (!p.S.Any(s => s.S == SegState.Burning)) { Say($"  {what}: NOT JUDGED, it went out in the hand"); yield break; }
            wood.DropAll(); if (keep) LoopTorch.I.KeepLit(p); float t0 = Time.time, held = -1f, last = 0f, most = 0f, old = 0f, lift = 0f; int n = 0; bool told = false; string was = ""; 
            while (Time.time - t0 < 12f)
            {
                int b = System.Array.FindIndex(p.S, s => s.S == SegState.Burning); if (b >= 0) { last = Time.time - t0; was = Rule(p, b); } else if (!told) { told = true; Say($"  {what}: no flame after {Time.time - t0:0.00} s, held {p.Held}, wind {wood.WindMs:0.0} m/s. Its last flaming step: {was}"); }
                if (held < 0f && !p.Held) held = Time.time - t0;
                Keep(); yield return new WaitForEndOfFrame(); if (p.Held || b < 0) continue;
                var v = FireView.All.Where(o => o && o.isActiveAndEnabled && !o.Held && o.Feet.Count > 0 && o.Lamp).OrderBy(o => (o.transform.position - p.Mid).magnitude).FirstOrDefault(); if (!v || (v.transform.position - p.Mid).magnitude > 1.5f || !TorchTip.Flame(v, out var f)) continue;
                var l = v.Lamp.transform.position; n++; most = Mathf.Max(most, Flat(l - f).magnitude); lift = l.y - f.y; old = Mathf.Max(old, Flat(v.transform.position - f).magnitude);
                if (still != null && n == 60) { one.Valley.Camera.ResetView(one.Valley.Camera.Yaw); var c = p.Mid + Vector3.up * 1.6f - Him.forward * 3f; TorchTip.On = false; FireAirGlow.On = false; yield return Frames(3); Still(still + "_before", c, p.Mid); TorchTip.On = true; FireAirGlow.On = true; yield return Frames(3); Still(still + "_after", c, p.Mid); }
            }
            Say($"  {what}: down after {held:0.00} s, last flame at {last:0.00} s, {n} frames with a flame on the ground"); if (n > 0) Check(most < 0.05f, $"{what}: on the ground the lamp is at most {most:0.00} m beside the flame and {lift:0.00} m over it (the old place {old:0.00} m beside)"); else if (keep) Check(false, $"{what}: it burns on the ground");
            wood.W.Pieces.Remove(p); yield return Wait(1f);
        }
        static WoodPiece Stick() { var q = Him.position + Him.forward * 0.6f + Vector3.up * 0.3f; var k = WoodFire.Kinds.First(o => o.kind == "stick"); var p = wood.W.MakeOf("stick", k.cm, k.len, 0f, q - Vector3.right * k.len * 0.5f, q + Vector3.right * k.len * 0.5f); Lit(p); wood.W.Pieces.Add(p); return p; }
        static IEnumerator Down(WoodPiece p, string what, System.Func<bool> go)
        {
            Check(wood.Live == p && go(), $"{what}: it leaves the hand"); yield return Follow(what + ", on its way down", 8f, () => !p.Held, 0);
            float u = Time.time + 3f, most = 0f, up = 0f; int n = 0; bool shot = false;
            while (Time.time < u)
            {
                Keep(); yield return new WaitForEndOfFrame(); var v = FireView.All.Where(o => o && o.isActiveAndEnabled && !o.Held && o.Feet.Count > 0 && o.Lamp).OrderBy(o => (o.transform.position - p.Mid).magnitude).FirstOrDefault();
                if (!v || (v.transform.position - p.Mid).magnitude > 1.5f || !TorchTip.Flame(v, out var f)) continue; var l = v.Lamp.transform.position; n++; most = Mathf.Max(most, Flat(l - f).magnitude); up = l.y - f.y; if (!shot && n > 15) { shot = true; Still("torch_3_" + what.Replace(' ', '_')); }
            }
            Say($"  {what}: {string.Join(" ", p.S.Select(s => s.S))}, a flame on the ground in {n} frames"); if (n > 0) Check(most < 0.05f, $"{what}: on the ground the lamp is at most {most:0.00} m beside the burning end, {up:0.00} m over it"); else Say($"  {what}: NOT JUDGED on the ground, no flame there");
        }
        static void Lit(WoodPiece p) { for (int i = 0; i < p.S.Length; i++) { p.S[i].S = SegState.Burning; p.S[i].Heat = 1f; p.S[i].Charred = true; } }
        static IEnumerator Pair(string name, string what)
        {
            TorchTip.On = false; FireAirGlow.On = false; yield return Frames(3); Off(out float was); Still(name + "_before"); Side(name + "_before_side");
            TorchTip.On = true; FireAirGlow.On = true; yield return Frames(3); bool h = Off(out float now); Still(name + "_after"); Side(name + "_after_side");
            Check(h && now < 0.02f, $"{what}: the lamp is {now:0.000} m from the torch's flame, before {was:0.00} m");
        }
        static void Side(string name) { var c = Him.position + Vector3.up * 1.3f; Still(name, c - Him.forward * 2f + Him.right * 1.6f + Vector3.up * 0.3f, c + Him.forward * 0.4f); }
        static IEnumerator Follow(string what, float s, System.Func<bool> till = null, int least = 20)
        {
            float u = Time.time + s, most = 0f; int n = 0, none = 0; var from = Him.position; while (Time.time < u && !(till != null && till())) { Keep(); yield return new WaitForEndOfFrame(); if (Off(out float m)) { most = Mathf.Max(most, m); n++; } else none++; }
            if (least == 0 && n == 0) { Say($"  {what}: NOT JUDGED, no torch flame in {none} frames"); yield break; }
            Check(n > least && most < 0.02f, $"{what} {s:0} s, {Flat(Him.position - from).magnitude:0.0} m: the lamp never more than {most:0.000} m from the flame ({n} frames, {none} without a torch)");
        }
    }
}
