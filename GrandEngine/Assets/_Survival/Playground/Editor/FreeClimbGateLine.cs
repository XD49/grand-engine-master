using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.Hud;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground.EditorTools
{
    // UI-NIGHT-1, 1A: the stamina line beside him on a hold: never over his hands, when it comes and goes, and its stills
    public static partial class FreeClimbGate
    {
        // his hands are measured from the wrist to the fingertips, with this much round them, m
        const float HandPadM = 0.04f;
        // a place his hand comes to within this long is the next hold, s
        const float NextHoldS = 0.75f;

        sealed class LineLook
        {
            public float Px = 9999f, NextPx = 9999f;
            public string At = "", NextAt = "";
            public int Frames, Over, NextOver, InHelp;
            // the key help's box stands this high at the bottom of the screen, pixels, at any screen size
            public float Low;
            const float HelpPx = 106f;
            readonly List<(Matrix4x4 vp, Rect r, float t)> seen = new List<(Matrix4x4, Rect, float)>();
            readonly List<(Vector3[] q, float t)> hands = new List<(Vector3[], float)>();
            readonly Transform[] bone;
            readonly FreeClimbLine line;
            float t;
            const float W = 1920f, Ht = 1080f;

            public LineLook(FreeClimbLine l)
            {
                line = l;
                var a = H.Mix.Anim;
                bone = new[]
                {
                    HumanBodyBones.LeftHand, HumanBodyBones.LeftMiddleProximal, HumanBodyBones.LeftMiddleDistal, HumanBodyBones.LeftThumbDistal,
                    HumanBodyBones.RightHand, HumanBodyBones.RightMiddleProximal, HumanBodyBones.RightMiddleDistal, HumanBodyBones.RightThumbDistal,
                }.Select(a.GetBoneTransform).Where(b => b).ToArray();
            }

            // pixels of a 1080 screen between a hand and the line's backing; less than 0: over it
            static float Apart(Matrix4x4 vp, Rect r, Vector3 q)
            {
                var c = vp * new Vector4(q.x, q.y, q.z, 1f);
                if (c.w < 0.1f) return 9999f;
                float x = (c.x / c.w * 0.5f + 0.5f) * W;
                float y = (0.5f - c.y / c.w * 0.5f) * Ht;
                float pad = HandPadM * Ht * 0.5f * H.Camera.Cam.projectionMatrix.m11 / c.w;
                float dx = Mathf.Max(r.xMin - x, x - r.xMax);
                float dy = Mathf.Max(r.yMin - y, y - r.yMax);
                float d = dx > 0f && dy > 0f ? Mathf.Sqrt(dx * dx + dy * dy) : Mathf.Max(dx, dy);
                return d - pad;
            }

            public void Step()
            {
                t += Time.deltaTime;
                var cam = H.Camera.Cam;
                if (!line.Place(cam, W, Ht, out var r, out _, out _, out var dark) || dark.a < 0.02f) return;
                Frames++;
                Low = Mathf.Max(Low, r.yMax);
                line.Place(cam, 1280f, 720f, out var small, out _, out _, out _);
                if (r.yMax > Ht - HelpPx || small.yMax > 720f - HelpPx) InHelp++;
                var vp = cam.projectionMatrix * cam.worldToCameraMatrix;
                var now = bone.Select(b => b.position).ToArray();
                float least = now.Min(q => Apart(vp, r, q));
                if (least < 0f) Over++;
                if (least < Px)
                {
                    Px = least;
                    At = $"{t:0.00} s, {F.Now}";
                }
                if (!F.OnWall) return;
                seen.Add((vp, r, t));
                hands.Add((now, t));
            }

            public void End()
            {
                for (int i = 0; i < seen.Count; i++)
                {
                    float least = 9999f;
                    for (int j = i; j < hands.Count && hands[j].t < seen[i].t + NextHoldS; j++)
                        foreach (var q in hands[j].q) least = Mathf.Min(least, Apart(seen[i].vp, seen[i].r, q));
                    if (least < 0f) NextOver++;
                    if (least >= NextPx) continue;
                    NextPx = least;
                    NextAt = $"{seen[i].t:0.00} s";
                }
            }
        }

        static Vector3 LineFoot(PlaygroundFreeClimb.Face f) => f.Foot + Vector3.back * 0.9f;
        static FreeClimbLine TheLine => Object.FindAnyObjectByType<FreeClimbLine>();

        static IEnumerator StaminaLine()
        {
            var line = TheLine;
            if (!line)
            {
                Fail("the stamina line is not there");
                yield break;
            }
            H.Camera.Cam.aspect = 16f / 9f;
            Log($"-- the stamina line: {F.S.lineSide:0.00} m to his right, its middle {F.S.lineUp:0.00} m from his hips, {F.S.lineLong:0.00} m long, {F.S.lineThick:0} px");
            Log("   pixels of a 1080 screen between his hands (wrist to fingertips and 4 cm round them) and the line; less than 0: over them");
            yield return LineHands(line);
            yield return LineTimes(line);
            yield return LineStills(line);
            H.Camera.Cam.ResetAspect();
        }

        static IEnumerator LineHands(FreeClimbLine line)
        {
            var at = new List<(string name, Vector3 foot, bool gear)>();
            foreach (var f in PlaygroundFreeClimb.Faces) at.Add((f.Name, LineFoot(f), true));
            foreach (var n in new[] { "50 rock", "55 rock", "60 rock" })
            {
                Lane(n, -1f, out var p);
                at.Add((n, p, false));
            }
            foreach (var (name, foot, gear) in at)
                foreach (float turn in new[] { 0f, 40f, -40f, 75f, -75f })
                {
                    if (named != "" && !name.Contains(named)) continue;
                    // the gap in the middle of face 75: beside it
                    var from = foot + Vector3.right * (name.Contains("gap") ? 2.5f : 0f);
                    yield return Attach(from, Vector3.forward, gear);
                    string nm = $"{name}, the view turned {turn:0} deg";
                    if (!F.OnWall)
                    {
                        Fail($"{nm}: no hold ({F.Note})");
                        continue;
                    }
                    var look = new LineLook(line);
                    H.Camera.Yaw += turn;
                    yield return Go(0.35f);
                    System.Func<bool> see = () =>
                    {
                        H.Body.Stamina = 100f;
                        look.Step();
                        return !F.OnWall;
                    };
                    // the keys go by his own right and left, whichever way he is looked at
                    foreach (var (x, y, s) in new[] { (0f, 1f, 2.2f), (1f, 0f, 1.2f), (-1f, 0f, 2f), (0f, 0f, 0.8f), (0f, -1f, 1.2f), (1f, 1f, 0.8f), (-1f, 1f, 0.8f) })
                    {
                        Mv(x, y);
                        yield return Go(s, see);
                    }
                    Mv(0f, 0f);
                    look.End();
                    Log($"   {nm}: his hands {look.Px:0} px at the nearest ({look.At}), over it {look.Over} of {look.Frames} frames; the next hold {look.NextPx:0} px ({look.NextAt}), over it {look.NextOver}; its foot at {look.Low:0} of 1080, in the key help {look.InHelp} frames{(line.OtherSide ? "; the line on his left" : "")}");
                    if (look.Frames < 60) Fail($"{nm}: the line was there in {look.Frames} frames only");
                    if (look.Over > 0) Fail($"{nm}: the line is over his hands in {look.Over} frames ({look.Px:0} px, {look.At})");
                    if (turn == 0f && look.InHelp > 0) Fail($"{nm}: the line's foot is in the key help's box in {look.InHelp} frames");
                    if (look.NextOver > 0) Fail($"{nm}: the line is over the next hold in {look.NextOver} frames ({look.NextPx:0} px, {look.NextAt})");
                    if (F.OnWall) Tap(Key.LeftCtrl);
                    yield return Go(5f, () => Settled(0.4f));
                }
        }

        static IEnumerator LineTimes(FreeClimbLine line)
        {
            var f90 = PlaygroundFreeClimb.Faces[4];
            foreach (string how in new[] { "up over the top", "S down to the ground", "Ctrl", "out of stamina", "S + Space" })
            {
                yield return Put(LineFoot(f90), Vector3.forward);
                Mv(0f, 1f);
                float t = 0f, held = -1f, there = -1f;
                bool early = false;
                yield return Go(4f, () =>
                {
                    t += Time.deltaTime;
                    if (held < 0f && line.Shown > 0f && !F.OnWall) early = true;
                    if (held < 0f && F.OnWall) held = t;
                    if (there < 0f && line.Shown >= 1f) there = t;
                    return there >= 0f && F.Hips.y > 2.5f;
                });
                bool hid = line.HidesOld;
                if (how.StartsWith("S down")) Mv(0f, -1f);
                else if (how == "S + Space") Mv(0f, -1f);
                else if (!how.StartsWith("up")) Mv(0f, 0f);
                if (how == "Ctrl") Tap(Key.LeftCtrl);
                if (how == "S + Space") Tap(Key.Space);
                if (how == "out of stamina") H.Body.Stamina = 2f;
                t = 0f;
                float off = -1f, stood = -1f, gone = -1f;
                yield return Go(12f, () =>
                {
                    t += Time.deltaTime;
                    if (how.StartsWith("up")) H.Body.Stamina = 100f;
                    if (off < 0f && !F.OnWall)
                    {
                        off = t;
                        Mv(0f, 0f);
                    }
                    if (off >= 0f && stood < 0f && OnFeet) stood = t;
                    if (gone < 0f && line.Shown <= 0f) gone = t;
                    return gone >= 0f && stood >= 0f;
                });
                Mv(0f, 0f);
                bool stands = how.StartsWith("up") || how.StartsWith("S down");
                float took = gone - (stands ? stood : off);
                Log($"   {how}: all there {there - held:0.00} s after he took hold; gone {took:0.00} s after {(stands ? "he stands" : "he left the hold")}; the old number hidden meanwhile: {hid}");
                if (early || held < 0f || there - held > 0.2f) Fail($"stamina line, {how}: it does not come with the hold");
                if (gone < 0f || (stands ? Mathf.Abs(took - 1f) > 0.1f : took > 0.05f)) Fail($"stamina line, {how}: gone {took:0.00} s after (wanted {(stands ? "1 s" : "at once")})");
                if (!hid) Fail($"stamina line, {how}: the old number still shows");
                yield return Go(6f, () => Settled(0.4f));
            }
            // the colour's turn at 30 and the beat
            yield return Attach(LineFoot(f90), Vector3.forward);
            Mv(0f, 0f);
            foreach (float left in new[] { 100f, 51f, 31f, 29f, 10f })
            {
                int beats = 0;
                float was = 1f, wasD = 0f;
                yield return Go(4f, () =>
                {
                    H.Body.Stamina = left;
                    float d = line.Breath - was;
                    if (d > 0f && wasD < 0f) beats++;
                    if (d != 0f) wasD = d;
                    was = line.Breath;
                    return false;
                });
                Log($"   stamina {left:0}: {(line.Red ? "red" : "white")}, {line.Share * 100f:0} % full, {beats} beats in 4 s");
                if (line.Red != left < 30f || (beats > 0) != left < 30f) Fail($"stamina line at {left:0}: {(line.Red ? "red" : "white")}, {beats} beats");
            }
            Log($"   drawn on the game's own screen {line.Drawn} times (0: batch mode has no game screen)");
            // the switch
            F.S.lineOn = false;
            yield return Go(0.1f);
            if (line.Shown > 0f || line.HidesOld) Fail("stamina line switched off: it still shows, or the old number is still hidden");
            F.S.lineOn = true;
            Tap(Key.LeftCtrl);
            yield return Go(5f, () => Settled(0.4f));
        }

        // the game's own screen, in a window only (not batch mode): FC_ONLY=linescreen
        static IEnumerator LineScreen()
        {
            if (Application.isBatchMode) yield break;
            var line = TheLine;
            var tune = Object.FindAnyObjectByType<PlaygroundFreeClimb>();
            foreach (bool panel in new[] { true, false })
            {
                H.ShowReadout = panel;
                yield return Attach(LineFoot(PlaygroundFreeClimb.Faces[4]), Vector3.forward);
                yield return Go(1.8f);
                Mv(0f, 0f);
                foreach (float left in new[] { 60f, 15f })
                {
                    int held = 0;
                    // held some frames first: the line reads his stamina once a frame, before the picture
                    yield return Go(2.5f, () =>
                    {
                        H.Body.Stamina = left;
                        held++;
                        return held > 20 && line.Shown >= 1f && (left > 30f || line.Breath > 0.95f);
                    });
                    float share = line.Share;
                    bool red = line.Red;
                    if (Mathf.Abs(share - left / 100f) > 0.02f || red != left < 30f) Fail($"the line shows {share * 100f:0} %, red {red}, with stamina {left:0}");
                    int was = line.Drawn;
                    ScreenCapture.CaptureScreenshot(Out + $"line_screen_{(panel ? "panel" : "clean")}_{left:0}.png");
                    yield return Go(0.5f, () =>
                    {
                        H.Body.Stamina = left;
                        return false;
                    });
                    Log($"-- the game's own screen {Screen.width} x {Screen.height}, panel {panel}, stamina {left:0}: the line {share * 100f:0} %, red {red}; drawn {line.Drawn - was} times in 0.5 s; settings kept {(tune.Tune ? tune.Tune.Changed : -1)}");
                    // with the one HUD in the scene the glass is its part, and the old line keeps still
                    var one = Object.FindAnyObjectByType<PlaygroundHud>();
                    if (!one && line.Drawn == was) Fail("the stamina line is not drawn on the game's own screen");
                    if (!one) continue;
                    if (line.Drawn != was) Fail("the old stamina line is drawn beside the one HUD's");
                    float glass = one.Hud.Drawn(HudParts.ClimbFill).height / Mathf.Max(1f, one.Hud.Drawn(HudParts.ClimbGlass).height);
                    if (Mathf.Abs(glass - left / 100f) > 0.04f) Fail($"the one HUD's glass is filled {glass * 100f:0} % with stamina {left:0}");
                    if (!one.Hud.OnScreen.Contains(HudParts.ClimbGlass)) Fail("the one HUD's stamina glass is not on the screen");
                }
                Tap(Key.LeftCtrl);
                yield return Go(5f, () => Settled(0.4f));
            }
            H.ShowReadout = true;
        }

        static void Paint(Texture2D tex, Rect r, Color c)
        {
            for (int y = (int)r.yMin; y < (int)r.yMax; y++)
                for (int x = (int)r.xMin; x < (int)r.xMax; x++)
                {
                    int yy = tex.height - 1 - y;
                    if (x < 0 || yy < 0 || x >= tex.width || yy >= tex.height) continue;
                    tex.SetPixel(x, yy, Color.Lerp(tex.GetPixel(x, yy), new Color(c.r, c.g, c.b, 1f), c.a));
                }
        }

        static Texture2D LineShot(FreeClimbLine line)
        {
            var tex = Shot();
            if (line.Place(H.Camera.Cam, tex.width, tex.height, out var back, out var fill, out var ink, out var backing))
            {
                Paint(tex, back, backing);
                Paint(tex, fill, ink);
                tex.Apply();
            }
            return tex;
        }

        // the real camera; the line is painted with the same numbers the game draws it with (batch mode has no game screen)
        static IEnumerator LineStills(FreeClimbLine line)
        {
            var look = Object.FindAnyObjectByType<SurvivalLook>();
            var day = look.Settings;
            var night = JsonUtility.FromJson<LookSettings>(JsonUtility.ToJson(day));
            night.sky = new Color(0.035f, 0.045f, 0.065f);
            night.sunIntensity = 0.12f;
            night.sunColor = new Color(0.6f, 0.72f, 1f);
            bool packed = F.S.slopePacked;
            int wide = shotW;
            shotW = 1280;
            foreach (var (name, lane, dark) in new[] { ("wall_day", "", false), ("snow_day", "55 packed", false), ("wall_night", "", true), ("snow_night", "55 packed", true) })
            {
                look.Settings = dark ? night : day;
                F.S.slopePacked = lane != "";
                var at = LineFoot(PlaygroundFreeClimb.Faces[4]);
                if (lane != "") Lane(lane, -1f, out at);
                yield return Attach(at, Vector3.forward);
                if (!F.OnWall)
                {
                    Fail($"still {name}: no hold ({F.Note})");
                    continue;
                }
                yield return Go(1.8f);
                shots = null;
                var got = new List<Texture2D>();
                foreach (float left in new[] { 100f, 50f, 15f })
                {
                    Mv(0f, 1f);
                    yield return Go(0.7f, () =>
                    {
                        H.Body.Stamina = left;
                        return false;
                    });
                    Mv(0f, 0f);
                    // the low one at the beat's bright moment
                    yield return Go(2f, () =>
                    {
                        H.Body.Stamina = left;
                        return line.Shown >= 1f && (left > 30f || line.Breath > 0.95f);
                    });
                    got.Add(LineShot(line));
                }
                shots = got;
                Sheet("line_" + name, 3, 3);
                Tap(Key.LeftCtrl);
                yield return Go(6f, () => Settled(0.4f));
            }
            shotW = wide;
            look.Settings = day;
            F.S.slopePacked = packed;
        }
    }
}
