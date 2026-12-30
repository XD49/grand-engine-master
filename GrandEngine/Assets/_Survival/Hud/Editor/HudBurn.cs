using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.One;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // BURN-SIGN-1 check: add -burnSigns to the quiet start (CwProbe ... -cw38 -cwQuiet15 -cwQuietStand). He is moved into the hull fire, health
    // held: with the switch off nothing is there; on, each sign comes when it should and is gone within 1 s of stepping out; embers weaker.
    // -burnRed: the switch is never turned on, so the checks must go red. -burnPics <folder>: pictures by night and by day (never in git).
    [InitializeOnLoad]
    public static class HudBurn
    {
        static string[] A => System.Environment.GetCommandLineArgs(); static bool Arg(string a) => System.Array.IndexOf(A, a) >= 0;
        static readonly bool on = Arg("-burnSigns"), red = Arg("-burnRed"); static readonly string pics = Arg("-burnPics") ? A[System.Array.IndexOf(A, "-burnPics") + 1] : null;
        static readonly List<string> lines = new List<string>(); static int fails, frame = -1; static readonly Stack<IEnumerator> job = new Stack<IEnumerator>(); static bool embers;
        static HudBurn() { if (on) EditorApplication.update += Step; }
        static void Say(string s) { lines.Add(s); Debug.Log("BURNSIGN " + s); }
        static void Check(bool ok, string s) { if (!ok) fails++; Say((ok ? "ok     " : "FAILED ") + s); }
        static void Step()
        {
            if (!EditorApplication.isPlaying || Time.frameCount == frame) return; frame = Time.frameCount; Keep();
            try { if (job.Count == 0) job.Push(Run()); while (job.Count > 0) { var j = job.Peek(); if (!j.MoveNext()) { job.Pop(); continue; } if (j.Current is IEnumerator i) { job.Push(i); continue; } return; } End(fails == 0 ? 0 : 1); } catch (System.Exception e) { Say("EXCEPTION " + e); End(3); }
        }
        static void End(int code)
        {
            Say($"RESULT BURN-SIGN-1{(red ? " (RED RUN: the switch stays off)" : "")}: {(code == 0 ? "PASSED" : code == 1 ? $"{fails} FAILED" : "EXCEPTION")}"); EditorApplication.update -= Step;
            if (pics == null) try { var dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/office/burn-sign-1")); Directory.CreateDirectory(dir); File.WriteAllLines(Path.Combine(dir, red ? "gate_red.txt" : "gate.txt"), lines); } catch { }
            EditorApplication.Exit(code);
        }

        static ColdBody body; static OneRig one; static NightHealth h; static WoodFireRig rig; static GameHud hud; static Vector3 fire, dir, wake; static NightSettings st;
        static float yaw = float.NaN, pitch = 12f; // the quiet start sets his view to one fixed way every frame: this check's own view is set after it
        static void Place(Vector3 q, float y) { yaw = y; one.Move.Place(q, y); }
        static void Keep()
        {
            if (!float.IsNaN(yaw) && one) { one.Valley.Camera.Yaw = yaw; one.Valley.Camera.Pitch = pitch; }
            if (body) { body.Hold = true; body.Warmth = body.Health = 100f; }
            if (embers && rig) foreach (var p in rig.W.Pieces) for (int i = 0; i < p.S.Length; i++) if (p.S[i].S == SegState.Burning) p.S[i].S = SegState.Ember;
        }
        static IEnumerator Wait(float s) { float u = Time.time + s; while (Time.time < u) yield return null; }
        static float Flat(Vector3 v) => new Vector2(v.x, v.z).magnitude;
        static Vector3 Me => one.Valley.Player.transform.position;
        // only what is on the screen: a hidden part keeps its old text
        static string Line { get { foreach (var n in hud.OnScreen) if (n == HudParts.Message) return hud.Written(n); return ""; } }
        static BurnSigns B => BurnSigns.I; static float Edge => B ? B.Edge : 0f; static float Crackle => B ? B.Crackle : 0f;
        // turn: where the fire is from his view, degrees: 0 ahead, 90 to his right
        static void Stand(float m, float turn = 0f) { var q = fire + dir * m; q.y = wake.y; Place(q, Mathf.Atan2(-dir.x, -dir.z) * Mathf.Rad2Deg - turn); }
        static bool Free(Vector3 q) => !Physics.CheckCapsule(q + Vector3.up * 0.5f, q + Vector3.up * 1.6f, 0.3f, ~0, QueryTriggerInteraction.Ignore) || Mine(q);
        static bool Mine(Vector3 q) { foreach (var c in Physics.OverlapCapsule(q + Vector3.up * 0.5f, q + Vector3.up * 1.6f, 0.3f, ~0, QueryTriggerInteraction.Ignore)) if (!c.transform.IsChildOf(one.Valley.Player.transform)) return false; return true; }

        static IEnumerator Run()
        {
            float up = Time.realtimeSinceStartup;
            while (!(one = Object.FindAnyObjectByType<OneRig>()) || one.Valley == null || !one.Valley.Player || !one.Move || one.Clock == null || !(h = Object.FindAnyObjectByType<NightHealth>()) || !(body = Object.FindAnyObjectByType<ColdBody>()) || !(rig = Object.FindAnyObjectByType<WoodFireRig>()) || !rig.Ready || !(hud = Object.FindAnyObjectByType<GameHud>()))
            { if (Time.realtimeSinceStartup - up > 900f) { Check(false, "the world came up (waited 900 s)"); yield break; } yield return null; }
            var ns = Object.FindAnyObjectByType<NightScene>(); while (!ns.Settings) yield return null; st = ns.Settings; yield return Wait(6f); wake = Me; EditorApplication.update -= Step; EditorApplication.update += Step; // last in line
            Say($"=== BURN-SIGN-1, batch {Application.isBatchMode}; FORCED: warmth and health held, he is moved by code; clock {one.Clock.Face}; the burn starts at {st.fireBurnTouchM} m, the faint edge at {BurnSigns.S.nearM} m");
            // the hull fire: the nearest flame to where he wakes
            float w0 = Time.time; while (h.FlameGap > 12f && Time.time - w0 < 30f) yield return null;
            Check(h.FlameGap <= 12f, $"a fire burns near where he wakes, {h.FlameGap:0.0} m from his feet"); if (h.FlameGap > 12f) yield break;
            fire = new Vector3(h.FlameSpot.x, wake.y, h.FlameSpot.y); var to = wake - fire; to.y = 0f; float best = -1f; dir = to.normalized;
            for (int a = 0; a < 24; a++) { var d = Quaternion.Euler(0f, a * 15f, 0f) * to.normalized; float r = 0.7f; while (r < 2.3f && Free(fire + d * r)) r += 0.1f; if (r > best + 0.05f) { best = r; dir = d; } }
            Check(best >= 1.5f, $"he can walk up to it from {best:0.0} m"); float far = Mathf.Min(best, 2.2f);
            // off
            Check(!BurnSigns.On && !B, "the switch starts OFF and nothing is made"); Stand(0.05f); yield return Wait(2f); string offLine = Line;
            Check(h.BurnPerS > 0f && !B && offLine != BurnSigns.Say && BurnSigns.DarkShare == 1f, $"OFF, standing in it: the rule burns him ({h.BurnPerS:0.0} a second, {h.UnderKw:0} kW round his feet), and there is no edge, no word, no sound; the hurt edge as before");
            Stand(far); yield return Wait(1f); if (!red) BurnSigns.On = true; yield return Wait(1f);
            Check(Edge == 0f && Crackle == 0f && Line != BurnSigns.Say, $"ON, {h.FlameGap:0.0} m from the flame: no sign");
            // walk in, 1 m a second
            float edgeAt = -1f, burnAt = -1f, faint = 0f, early = 0f, wordsLate = -1f, edgeLate = -1f, tBurn = 0f; bool wordsEarly = false, soundEarly = false; int ticks0 = B ? B.FirstTicks : 0;
            for (float m = far; m > 0.05f; m -= Time.deltaTime)
            {
                Stand(m); yield return null; bool words = Line == BurnSigns.Say;
                if (h.BurnPerS <= 0f && burnAt < 0f) { if (Edge > 0f && edgeAt < 0f) edgeAt = h.FlameGap; if (h.FlameGap > BurnSigns.S.nearM + 0.05f) early = Mathf.Max(early, Edge); faint = Mathf.Max(faint, Edge); wordsEarly |= words; soundEarly |= Crackle > 0f || B && B.FirstTicks > ticks0; }
                else if (burnAt < 0f) { burnAt = h.FlameGap; tBurn = Time.time; }
                if (burnAt >= 0f) { if (words && wordsLate < 0f) wordsLate = Time.time - tBurn; if (Edge > 0.7f && edgeLate < 0f) edgeLate = Time.time - tBurn; }
            }
            float u = Time.time + 5f; float low = 1f, loud = 0f; bool words5 = true; yield return Wait(0.5f); int g0 = B ? B.Grunts : 0; while (Time.time < u) { yield return null; if (h.BurnPerS <= 0f) continue; low = Mathf.Min(low, Edge); loud = Mathf.Max(loud, Crackle); words5 &= Line == BurnSigns.Say; if (wordsLate < 0f && Line == BurnSigns.Say) wordsLate = Time.time - tBurn; if (edgeLate < 0f && Edge > 0.7f) edgeLate = Time.time - tBurn; }
            Check(edgeAt > st.fireBurnTouchM && edgeAt <= BurnSigns.S.nearM + 0.01f && early == 0f, $"walking in: the edge comes {edgeAt:0.00} m from the flame, before it hurts ({burnAt:0.00} m), and not sooner");
            Check(faint > 0.05f && faint <= 0.35f && !wordsEarly && !soundEarly, $"before it hurts: the edge is faint ({faint:0.00} of 1), no word and no sound");
            Check(wordsLate >= 0f && wordsLate <= 0.2f && words5, $"it hurts: the words '{(Line)}' stand there after {wordsLate:0.00} s and stay");
            Check(edgeLate >= 0f && edgeLate <= 0.5f && low >= 0.8f, $"it hurts: the edge is strong after {edgeLate:0.00} s ({low:0.00} at the least)");
            Check(B && B.FirstTicks == ticks0 + 1 && loud >= 0.7f && B.Grunts - g0 >= 2, $"it hurts: the first-tick sound {(B ? B.FirstTicks - ticks0 : 0)} time, then the crackle (volume {loud:0.00}) and {(B ? B.Grunts - g0 : 0)} grunts in 4.5 s");
            Check(BurnSigns.DarkShare < 0.1f, $"while he burns the orange takes the dark hurt edge's place ({BurnSigns.DarkShare:0.00} of it left)");
            Say($"the rule meanwhile: {h.BurnPerS:0.0} health a second"); if (pics != null) yield return Snap("night_2_burning");
            yield return Out("the flames", far);
            // the side
            for (int s = -1; s <= 1; s += 2) { float at = 0.45f; for (float m = 1.2f; m > 0.1f && h.FlameGap > at; m -= 0.02f) { Stand(m, 90f * s); yield return null; } yield return Turn(90f * s); Where(); Check(h.BurnPerS <= 0f && Edge > 0.05f && B.Side * s > 0.7f, $"the fire {h.FlameGap:0.00} m to his {(s > 0 ? "right" : "left")}: the faint edge is on that side ({(B ? B.Side : 0f):0.00})"); if (pics != null) yield return Snap(s > 0 ? "night_1_near_fire_right" : "night_1_near_fire_left"); }
            if (pics != null) { BurnSigns.On = false; yield return Wait(1f); yield return Snap("night_1_near_fire_right_switch_off"); Stand(0.05f); yield return Wait(1.5f); yield return Snap("night_2_burning_switch_off"); BurnSigns.On = !red; }
            // embers
            Stand(far); yield return Wait(1f); embers = true; yield return Wait(1f); Say("FORCED: every flame turned to embers"); int t1 = B ? B.FirstTicks : 0; Stand(0.05f); yield return Wait(3f);
            Check(h.OnEmbers && Mathf.Abs(h.BurnPerS - st.emberBurnHpPerS) < 0.01f, $"on embers the rule takes {h.BurnPerS:0.0} health a second (the ember rate; a flame that licks up for a frame adds nothing)");
            Check(Edge > 0.35f && Edge < 0.6f && Line == BurnSigns.Say && Crackle > 0.2f && Crackle < 0.4f && B && B.FirstTicks == t1 + 1, $"on embers: the same signs, weaker (edge {Edge:0.00}, crackle {Crackle:0.00}, the words stand there)"); if (pics != null) yield return Snap("night_3_embers");
            yield return Out("the embers", far); embers = false; foreach (var p in rig.W.Pieces) for (int i = 0; i < p.S.Length; i++) if (p.S[i].S == SegState.Ember) p.S[i].S = SegState.Burning;
            if (pics != null)
            {
                one.Clock.Set(DayClock.DayS(one.DaySettings.clock) * 0.5f); yield return Wait(8f); Say($"FORCED: the clock set to {one.Clock.Face}"); foreach (var p in rig.W.Pieces) for (int i = 0; i < p.S.Length; i++) if (p.S[i].S == SegState.Ember) p.S[i].S = SegState.Burning;
                for (float m = 1.2f; m > 0.1f && h.FlameGap > 0.45f; m -= 0.02f) { Stand(m, 90f); yield return null; } yield return Turn(90f); yield return Snap("day_1_near_fire_right"); Stand(0.05f); yield return Wait(1.5f); Check(h.BurnPerS > 0f, "by day he burns"); yield return Snap("day_2_burning");
                embers = true; yield return Wait(2f); yield return Snap("day_3_embers"); embers = false; Stand(far); yield return Wait(2f); yield return Snap("day_4_stepped_out");
            }
            BurnSigns.On = false; Stand(0.05f); yield return Wait(1.5f); Check(Edge == 0f && Crackle == 0f && Line != BurnSigns.Say, "switched off again while he burns: all signs are gone");
        }
        // the flame nearest to him, which may not be the one he walked up to, is put at this angle of his view
        static IEnumerator Turn(float turn) { yield return null; var d = h.FlameSpot - new Vector2(Me.x, Me.z); Place(Me, Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg - turn); yield return Wait(1f); }
        static void Where() { var c = one.Valley.Camera; var d = h.FlameSpot - new Vector2(Me.x, Me.z); float a = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg; Say($"read-out: the nearest flame lies {Mathf.DeltaAngle(c.transform.eulerAngles.y, a):0} degrees off the camera's own facing, {Mathf.DeltaAngle(c.Yaw, a):0} off the look he steers, {Mathf.DeltaAngle(one.Valley.Player.transform.eulerAngles.y, a):0} off his body; middle of the wood {d.magnitude:0.00} m off"); }
        static IEnumerator Out(string of, float far)
        {
            Stand(far); float t = Time.time, gone = -1f; while (Time.time - t < 3f) { yield return null; if (Edge == 0f && Crackle == 0f && Line != BurnSigns.Say) { if (gone < 0f) gone = Time.time - t; } else gone = -1f; }
            Say($"read-out: he stands {Flat(Me - fire):0.00} m from the flame he walked to; the nearest flame is {(h.FlameGap > 99f ? "none" : $"{h.FlameGap:0.00} m from his feet, {Vector2.Distance(h.FlameSpot, new Vector2(fire.x, fire.z)):0.00} m from that one")}, embers {(h.EmberGap > 99f ? "none" : $"{h.EmberGap:0.00} m")}; edge {Edge:0.00}, crackle {Crackle:0.00}, line '{Line}'");
            Check(gone >= 0f && gone <= 1f && h.BurnPerS <= 0f, $"stepped out of {of}: every sign is gone after {gone:0.00} s and stays gone");
        }
        static IEnumerator Snap(string name)
        {
            Directory.CreateDirectory(pics); var fc = one.Valley.Camera; pitch = 30f; yield return Wait(0.3f); Say($"picture {name}: gap {h.FlameGap:0.00} m, burn {h.BurnPerS:0.0} a second, edge {Edge:0.00}, side {(B ? B.Side : 0f):0.00}, words '{Line}'");
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) yield break;
            var cam = fc.Cam; var rt = new RenderTexture(1920, 1080, 24); var old = cam.targetTexture; LoopInventory.StillCam = cam; LoopInventory.StillMode = true; cam.targetTexture = rt; var swapped = new List<Canvas>();
            foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None)) if (c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay && (c.name.StartsWith("Burn edge") || c.name.StartsWith("Cold frost"))) { c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = cam; c.planeDistance = cam.nearClipPlane * 1.1f; swapped.Add(c); }
            for (int i = 0; i < 4; i++) yield return null; Canvas.ForceUpdateCanvases(); cam.Render(); RenderTexture.active = rt; var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = old;
            foreach (var c in swapped) if (c) c.renderMode = RenderMode.ScreenSpaceOverlay; LoopInventory.StillMode = false; LoopInventory.StillCam = null;
            File.WriteAllBytes(Path.Combine(pics, name + ".png"), tex.EncodeToPNG()); Object.DestroyImmediate(tex); rt.Release(); Object.Destroy(rt); yield return null;
        }
    }
}
