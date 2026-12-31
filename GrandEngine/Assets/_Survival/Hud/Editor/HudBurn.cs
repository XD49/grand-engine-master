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
    // held: with the switch off nothing is there; on, nothing before it hurts, then the beating edge and the sounds, gone when he steps out; embers weaker.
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
        static Vector3 Me => one.Valley.Player.transform.position;
        // only what is on the screen: a hidden part keeps its old text
        static string Line { get { foreach (var n in hud.OnScreen) if (n == HudParts.Message) return hud.Written(n); return ""; } }
        static BurnSigns B => BurnSigns.I; static float Edge => B ? B.Edge : 0f;
        static void Stand(float m) { var q = fire + dir * m; q.y = wake.y; Place(q, Mathf.Atan2(-dir.x, -dir.z) * Mathf.Rad2Deg); }
        static bool Free(Vector3 q) => !Physics.CheckCapsule(q + Vector3.up * 0.5f, q + Vector3.up * 1.6f, 0.3f, ~0, QueryTriggerInteraction.Ignore) || Mine(q);
        static bool Mine(Vector3 q) { foreach (var c in Physics.OverlapCapsule(q + Vector3.up * 0.5f, q + Vector3.up * 1.6f, 0.3f, ~0, QueryTriggerInteraction.Ignore)) if (!c.transform.IsChildOf(one.Valley.Player.transform)) return false; return true; }

        static IEnumerator Run()
        {
            float up = Time.realtimeSinceStartup;
            while (!(one = Object.FindAnyObjectByType<OneRig>()) || one.Valley == null || !one.Valley.Player || !one.Move || one.Clock == null || !(h = Object.FindAnyObjectByType<NightHealth>()) || !(body = Object.FindAnyObjectByType<ColdBody>()) || !(rig = Object.FindAnyObjectByType<WoodFireRig>()) || !rig.Ready || !(hud = Object.FindAnyObjectByType<GameHud>()))
            { if (Time.realtimeSinceStartup - up > 900f) { Check(false, "the world came up (waited 900 s)"); yield break; } yield return null; }
            var ns = Object.FindAnyObjectByType<NightScene>(); while (!ns.Settings) yield return null; st = ns.Settings; yield return Wait(6f); wake = Me; EditorApplication.update -= Step; EditorApplication.update += Step; // last in line
            Say($"=== BURN-SIGN-1, batch {Application.isBatchMode}; FORCED: warmth and health held, he is moved by code; clock {one.Clock.Face}; the burn starts at {st.fireBurnTouchM} m");
            // the hull fire: the nearest flame to where he wakes
            float w0 = Time.time; Vector2 hot; while (Gap(SegState.Burning, out hot) > 12f && Time.time - w0 < 30f) yield return null;
            float g1 = Gap(SegState.Burning, out hot); Check(g1 <= 12f, $"a fire burns near where he wakes, {g1:0.0} m from his feet"); if (g1 > 12f) yield break;
            fire = new Vector3(hot.x, wake.y, hot.y); var to = wake - fire; to.y = 0f; float best = -1f; dir = to.normalized;
            for (int a = 0; a < 24; a++) { var d = Quaternion.Euler(0f, a * 15f, 0f) * to.normalized; float r = 0.7f; while (r < 2.3f && Free(fire + d * r)) r += 0.1f; if (r > best + 0.05f) { best = r; dir = d; } }
            Check(best >= 1.5f, $"he can walk up to it from {best:0.0} m"); float far = Mathf.Min(best, 2.2f);
            // off
            Check(!BurnSigns.On && !B, "the switch starts OFF and nothing is made"); Stand(0.05f); yield return Wait(2f);
            Check(h.BurnPerS > 0f && !B && BurnSigns.DarkShare == 1f, $"OFF, standing in it: the rule burns him ({h.BurnPerS:0.0} a second, {h.UnderKw:0} kW round his feet), and there is no edge and no sound; the hurt edge as before"); float offRate = h.BurnPerS; if (pics != null) yield return Snap("night_1_burning_switch_off");
            Stand(far); yield return Wait(1f); if (!red) BurnSigns.On = true; yield return Wait(1f);
            // walk in, 1 m a second
            float burnAt = -1f, early = 0f, near = 9f, edgeLate = -1f, tBurn = 0f; bool soundEarly = false; int ticks0 = B ? B.FirstTicks : 0; string word = Line;
            for (float m = far; m > 0.05f; m -= Time.deltaTime)
            {
                Stand(m); yield return null;
                if (burnAt < 0f) { if (h.BurnPerS <= 0f) { near = Mathf.Min(near, Gap(SegState.Burning, out _)); early = Mathf.Max(early, Edge); soundEarly |= B && B.FirstTicks > ticks0; } else { burnAt = Gap(SegState.Burning, out _); tBurn = Time.time; } }
                if (burnAt >= 0f && Edge > 0.7f && edgeLate < 0f) edgeLate = Time.time - tBurn;
            }
            float u = Time.time + 5f, low = 1f, bLow = 1f, bHigh = 0f, deep = 0f, rimLow = 1f, rimHigh = 0f; bool falls = true; int beats = 0; float was = 0f; yield return Wait(0.5f); int g0 = B ? B.Grunts : 0; bool sameLine = true;
            while (Time.time < u) { yield return null; if (h.BurnPerS <= 0f) continue; float b = B ? B.Beat : 0f; low = Mathf.Min(low, Edge); if (b > was + 0.3f) beats++; was = b; bLow = Mathf.Min(bLow, b); bHigh = Mathf.Max(bHigh, b); if (edgeLate < 0f && Edge > 0.7f) edgeLate = Time.time - tBurn; sameLine &= Line == word;
                if (!B) continue; deep = Mathf.Max(deep, B.At(0.125f, 0.5f), B.At(0.5f, 0.125f), B.At(0.875f, 0.5f), B.At(0.5f, 0.875f)); float rim = B.At(0f, 0.5f); rimLow = Mathf.Min(rimLow, rim); rimHigh = Mathf.Max(rimHigh, rim);
                for (int i = 1; i <= 12; i++) falls &= B.At(i * 0.01f, 0.5f) < B.At((i - 1) * 0.01f, 0.5f) + 1e-4f && B.At(0.5f, i * 0.01f) < B.At(0.5f, (i - 1) * 0.01f) + 1e-4f;
            }
            Check(B && early == 0f && !soundEarly && near < st.fireBurnTouchM + 0.1f, $"walking in: no sign before it hurts, down to {near:0.00} m from the flame (it hurts at {burnAt:0.00} m)");
            Check(edgeLate >= 0f && edgeLate <= 0.3f && low >= 0.8f, $"it hurts: the edge is strong after {edgeLate:0.00} s ({low:0.00} at the least)");
            Check(beats >= 7 && beats <= 10 && bLow < 0.05f && bHigh > 0.9f, $"it beats: {beats} times in 4.5 s, between {bLow:0.00} and {bHigh:0.00}");
            Check(B && falls && deep < 0.01f && rimHigh < 0.95f && rimLow > 0.45f, $"it is strongest at the very rim (covers {rimLow:0.00} to {rimHigh:0.00} there), fades all the way in, and is gone 12 % in ({deep:0.00} left)");
            Check(B && B.FirstTicks == ticks0 + 1 && B.Grunts - g0 >= 2, $"it hurts: the first-tick sound {(B ? B.FirstTicks - ticks0 : 0)} time, then {(B ? B.Grunts - g0 : 0)} grunts in 4.5 s");
            Check(BurnSigns.DarkShare < 0.1f, $"while he burns the burn edge takes the dark hurt edge's place ({BurnSigns.DarkShare:0.00} of it left)");
            Check(sameLine, $"no words come: the message line says '{Line}', as before he burned"); Check(Mathf.Abs(h.BurnPerS - offRate) < 0.01f, $"the rule meanwhile: {h.BurnPerS:0.0} health a second, as with the switch off");
            if (pics != null) { yield return Snap("night_2_burning_beat_strongest", 0.95f); yield return Snap("night_3_burning_beat_weakest", -0.02f); }
            yield return Out("the flames", far);
            // embers
            Stand(far); yield return Wait(1f); embers = true; yield return Wait(1f); Say("FORCED: every flame turned to embers"); int t1 = B ? B.FirstTicks : 0; Stand(0.05f); yield return Wait(3f);
            Check(h.OnEmbers && Mathf.Abs(h.BurnPerS - st.emberBurnHpPerS) < 0.01f, $"on embers the rule takes {h.BurnPerS:0.0} health a second (the ember rate; a flame that licks up for a frame adds nothing)");
            Check(Edge > 0.4f && Edge < 0.6f && B && B.FirstTicks == t1 + 1, $"on embers: the same signs, weaker (edge {Edge:0.00})"); if (pics != null) yield return Snap("night_4_embers_beat_strongest", 0.95f);
            yield return Out("the embers", far); embers = false; Relight();
            if (pics != null)
            {
                one.Clock.Set(DayClock.DayS(one.DaySettings.clock) * 0.5f); yield return Wait(8f); Say($"FORCED: the clock set to {one.Clock.Face}"); Relight();
                Stand(0.05f); yield return Wait(1.5f); Check(h.BurnPerS > 0f, "by day he burns"); yield return Snap("day_1_burning_beat_strongest", 0.95f); yield return Snap("day_2_burning_beat_weakest", -0.02f);
                embers = true; yield return Wait(2f); yield return Snap("day_3_embers_beat_strongest", 0.95f); embers = false; Stand(far); yield return Wait(2f); yield return Snap("day_4_stepped_out"); Relight();
            }
            Stand(0.05f); yield return Wait(1.5f); Check(Edge > 0f, "he burns again"); BurnSigns.On = false; yield return Wait(1f); Check(Edge == 0f && h.BurnPerS > 0f, "switched off while he burns: the edge is gone");
        }
        static void Relight() { foreach (var p in rig.W.Pieces) for (int i = 0; i < p.S.Length; i++) if (p.S[i].S == SegState.Ember) p.S[i].S = SegState.Burning; }
        // the check's own measure: from his feet to the nearest wood in this state, m, and where that is
        static float Gap(SegState state, out Vector2 spot)
        {
            float best = 1e9f; spot = default; var f = new Vector2(Me.x, Me.z);
            foreach (var p in rig.W.Pieces) { if (p.Held) continue; for (int i = 0; i < p.S.Length; i++) { if (p.S[i].S != state) continue; WoodFire.SegEnds(p, i, out var a, out var b); var a2 = new Vector2(a.x, a.z); var ab = new Vector2(b.x, b.z) - a2; var q = a2 + ab * (ab.sqrMagnitude > 1e-8f ? Mathf.Clamp01(Vector2.Dot(f - a2, ab) / ab.sqrMagnitude) : 0f); float d = Vector2.Distance(f, q) - p.R; if (Mathf.Abs(a.y - Me.y) < 1.2f && d < best) { best = d; spot = q; } } }
            return best;
        }
        static IEnumerator Out(string of, float far)
        {
            Stand(far); float t = Time.time, gone = -1f; while (Time.time - t < 3f) { yield return null; if (Edge == 0f) { if (gone < 0f) gone = Time.time - t; } else gone = -1f; }
            Check(gone >= 0f && gone <= 0.6f && h.BurnPerS <= 0f && B, $"stepped out of {of}: the edge is gone after {gone:0.00} s and stays gone");
        }
        // beat: wait for a beat at least this strong (less than 0: at its weakest) and hold the world still there
        static IEnumerator Snap(string name, float beat = 0f)
        {
            Directory.CreateDirectory(pics); var fc = one.Valley.Camera; pitch = 30f; yield return Wait(0.3f); if (B && beat != 0f) for (int i = 0; i < 400 && (beat > 0f ? B.Beat < beat : B.Beat > -beat); i++) yield return null; Time.timeScale = 0f; Say($"picture {name}: burn {h.BurnPerS:0.0} a second, edge {Edge:0.00}, beat {(B ? B.Beat : 0f):0.00}");
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) { Time.timeScale = 1f; yield break; }
            var cam = fc.Cam; var rt = new RenderTexture(1920, 1080, 24); var old = cam.targetTexture; LoopInventory.StillCam = cam; LoopInventory.StillMode = true; cam.targetTexture = rt; var swapped = new List<Canvas>();
            foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None)) if (c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay && (c.name.StartsWith("Burn edge") || c.name.StartsWith("Cold frost"))) { c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = cam; c.planeDistance = cam.nearClipPlane * 1.1f; swapped.Add(c); }
            for (int i = 0; i < 4; i++) yield return null; Canvas.ForceUpdateCanvases(); GE.Survival.Loop.EditorTools.StillShot.Draw(cam, rt); RenderTexture.active = rt; var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = old;
            foreach (var c in swapped) if (c) c.renderMode = RenderMode.ScreenSpaceOverlay; LoopInventory.StillMode = false; LoopInventory.StillCam = null;
            File.WriteAllBytes(Path.Combine(pics, name + ".png"), tex.EncodeToPNG()); Object.DestroyImmediate(tex); rt.Release(); Object.Destroy(rt); Time.timeScale = 1f; yield return null;
        }
    }
}
