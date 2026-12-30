using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // UI-TOP-BUILD-1's gate: the places, the coming and going, the wind's way, the on and off lines; and the page's eight cases as pictures over two flat greys (tools: top_compare.py lays them beside the same made from the page's numbers).
    public static partial class HudGate
    {
        public static void Top()
        {
            HudImport.MakeScene();
            Begin("top_gate.txt", RunTopAlone());
        }
        static IEnumerator RunTopAlone()
        {
            yield return Play(true);
            Find();
            if (H.Pack) H.Pack.Visible(false);
            yield return RunTop();
            yield return Play(false);
            EditorUtility.SetDirty(HudImport.Look());
            AssetDatabase.SaveAssets();
            Say(errors.Count == 0, $"errors logged: {errors.Count}{(errors.Count > 0 ? " (" + errors[0] + ")" : "")}");
        }
        static string Row(bool good) => string.Join(" ", H.Top.Signs(good).Select(s => $"{s.name} {s.x:0} ({s.px:0})"));
        static void All()
        {
            B.burning = B.frostbite = B.wet = B.oiled = B.tooHeavy = B.heated = B.sheltered = B.fedHot = true;
            B.oilLeftS = 45f;
            B.fedLeftS = 240f;
            B.fedFullS = 300f;
        }
        static IEnumerator RunTop()
        {
            Log("-- the top: places, 1920 x 1080");
            B.enabled = true;
            B.Nothing();
            yield return Frames(3);
            Say(!H.Top.RingOn, "nothing told: no ring");
            B.felt = 4f;
            yield return Frames(3);
            Say(H.Top.RingOn && H.Top.Number == "+4°" && !H.Top.RailOn(true) && !H.Top.RailOn(false) && H.Top.Blocks == 0 && H.Top.Line < 0f, $"only the felt temperature told: the ring and '{H.Top.Number}', no rail, no wind, no line");
            B.felt = -18f;
            All();
            yield return Wait(2.0);
            Say(Row(false) == "burning 819 (45) frostbite 771 (45) wet 732 (36) oiled 693 (36) too heavy 654 (36)", "left, from the ring outwards: " + Row(false));
            Say(Row(true) == "heated 1056 (36) sheltered 1095 (36) fed hot 1134 (36)", "right: " + Row(true));
            Say(H.Top.Number == "\u221218°", $"the number is '{H.Top.Number}'");

            Log("-- coming and going");
            B.Nothing();
            B.felt = -18f;
            B.wet = true;
            yield return Wait(1.5);
            B.burning = true;
            yield return Frames(3);
            float big = H.Top.Signs(false).First().px, pushed = 0f;
            yield return Wait(0.5);
            pushed = H.Top.Signs(false).Last().x;
            yield return Wait(1.0);
            Say(big > 71f && Mathf.Abs(pushed - (864f - 72f - 3f - 36f)) < 1.5f && Row(false) == "burning 819 (45) wet 780 (36)", $"burning comes at {big:0} px next to the ring and moves 'wet' out to {pushed:0}, then: {Row(false)}");
            for (int i = 0; i < 10; i++)
            {
                B.burning = !B.burning;
                yield return Wait(0.12);
                B.frostbite = !B.frostbite;
                yield return Wait(0.12);
            }
            B.burning = B.frostbite = true;
            yield return Wait(1.6);
            Say(Row(false) == "burning 819 (45) frostbite 771 (45) wet 732 (36)", "two states ten times on and off: " + Row(false));
            B.burning = B.frostbite = false;
            yield return Wait(0.8);
            Say(Row(false) == "wet 828 (36)", "both gone, no hole: " + Row(false));

            Log("-- the wind and the number");
            float[] ms = { 0.5f, 0.7f, 0.8f, 0.65f, 0.5f, 0.7f, 3.1f, 2.6f, 2.4f, 7f, 6.6f, 11.2f, 10.6f, 10.4f, 6.4f, 0.5f };
            int[] want = { 0, 0, 1, 1, 0, 0, 2, 2, 1, 3, 3, 4, 4, 3, 2, 0 };
            var got = new List<int>();
            foreach (var w in ms)
            {
                B.windMs = w;
                yield return Frames(2);
                got.Add(H.Top.Blocks);
            }
            Say(got.SequenceEqual(want), $"blocks at {string.Join(" ", ms)} m/s: {string.Join(" ", got)}");
            B.windMs = 12f;
            B.windFrom = 180f;
            yield return Frames(3);
            float lowest = WindLit(out var at);
            Say(Mathf.Abs(at.x - 960f) < 6f && at.y > 60f, $"wind from behind: its blocks are under the ring's middle, at {at} ({lowest:0} points)");
            B.windFrom = 90f;
            yield return Frames(3);
            WindLit(out at);
            Say(at.x > 990f && Mathf.Abs(at.y - 60f) < 6f, $"from his right: on the right, at {at}");
            float[] felt = { -18f, -17.6f, -17.4f, -17.2f, -17.6f, -0.6f, 0.4f, 0.8f };
            string[] says = { "−18°", "−18°", "−18°", "−17°", "−17°", "−1°", "0°", "+1°" };
            var said = new List<string>();
            foreach (var f in felt)
            {
                B.felt = f;
                yield return Frames(2);
                said.Add(H.Top.Number);
            }
            Say(said.SequenceEqual(says), $"felt {string.Join(" ", felt)}: {string.Join(" ", said)}");

            Log("-- the wanted line");
            B.wanted = 0.2f;
            yield return Frames(2);
            float first = H.Top.Line;
            B.wanted = 0.7f;
            yield return Wait(0.25);
            float mid = H.Top.Line;
            yield return Wait(0.6);
            Say(Mathf.Abs(first - 0.2f) < 0.01f && mid > 0.35f && mid < 0.6f && Mathf.Abs(H.Top.Line - 0.7f) < 0.01f, $"it comes at {first:0.00}, is at {mid:0.00} a quarter of a second after 0.70 is told, then at {H.Top.Line:0.00}");
            B.blind = true;
            yield return Frames(3);
            Say(H.Top.Line < 0f, "blind: no line");
            Rules();

            Log("-- other screens");
            B.Nothing();
            B.felt = -18f;
            B.windMs = 8f;
            All();
            B.wanted = 0.6f;
            foreach (var s in new[] { new Vector2Int(2560, 1080), new Vector2Int(1280, 720) })
            {
                Size(s.x, s.y);
                yield return Frames(12);
                yield return Wait(1.5);
                var m = H.Top.RingMiddle;
                float u = s.y / 1080f;
                Say(Mathf.Abs(m.x - s.x * 0.5f) < 0.6f && Mathf.Abs(s.y - m.y - 60f * u) < 0.6f, $"{s.x} x {s.y}: the ring's middle is at {m.x:0.0}, {s.y - m.y:0.0} from the top");
                yield return Shot();
                Save(shot, $"top_{s.x}x{s.y}");
            }
            Size(1920, 1080);
            yield return Frames(12);
            yield return Cases();
        }
        // where the wind's picture has its lit points
        static float WindLit(out Vector2 middle)
        {
            var top = H.look.top;
            var t = top.wind[H.Top.Blocks - 1];
            // the picture's own middle of all that is seen, turned as it is drawn
            var file = AssetDatabase.GetAssetPath(t);
            var px = new Texture2D(2, 2);
            px.LoadImage(File.ReadAllBytes(file));
            var c = px.GetPixels32();
            double x = 0, y = 0, n = 0;
            for (int i = 0; i < c.Length; i++)
            {
                if (c[i].a < 128) continue;
                x += i % px.width;
                y += px.height - 1 - i / px.width;
                n++;
            }
            UnityEngine.Object.DestroyImmediate(px);
            var from = new Vector2((float)(x / n) / 2f - 96f, (float)(y / n) / 2f - 84f);
            float a = H.Top.WindTurn * Mathf.Deg2Rad;
            middle = new Vector2(960f + from.x * Mathf.Cos(a) - from.y * Mathf.Sin(a), 60f + from.x * Mathf.Sin(a) + from.y * Mathf.Cos(a));
            return (float)n;
        }
        // the on and off lines of SYS-STATE-1, section 8
        static void Rules()
        {
            Log("-- when a sign comes and when it goes");
            var look = H.look.top;
            var b = new HudBody();
            void Try(string name, Action<HudBody, float> give, float[] values, string want)
            {
                b = new HudBody();
                string got = "";
                foreach (var v in values)
                {
                    var s = new HudState();
                    give(b, v);
                    b.Tell(s, look, 0.5f);
                    got += s.Signs.Exists(x => x.Name == name) ? "1" : "0";
                }
                Say(got == want, $"{name} at {string.Join(" ", values)}: {got}");
            }
            Try(HudSigns.Wet, (o, v) => o.Wet = v, new[] { 0f, 0.09f, 0.1f, 0.06f, 0.05f, 0.09f }, "001100");
            Try(HudSigns.Heated, (o, v) => o.HeatC = v, new[] { 0f, 4.9f, 5f, 4.1f, 4f, 4.9f }, "001100");
            Try(HudSigns.Sheltered, (o, v) => o.Blocked = v, new[] { 0f, 0.49f, 0.5f, 0.41f, 0.4f, 0.49f }, "001100");
            Try(HudSigns.Frostbite, (o, v) => o.Warmth = v, new[] { 1f, 0.01f, 0f, 0.04f, 0.05f, 0.04f }, "001100");
            Try(HudSigns.Burning, (o, v) => o.Burns = v > 0f, new[] { 0f, 1f, 0f, 1f }, "0101");
            Try(HudSigns.TooHeavy, (o, v) => o.TooHeavy = v > 500f, new[] { 500f, 501f, 500f }, "010");
        }
        static readonly (string name, float felt, float wind, float from, float wanted, bool locked, bool blind, string signs)[] cases =
        {
            ("1", 4f, 0f, 0f, -1f, false, false, ""),
            ("2", -3f, 5f, 120f, -1f, false, false, "wet heated sheltered"),
            ("3", -18f, 8f, -90f, 0.0001f, false, false, "oiled fedcold"),
            ("4", -18f, 8f, -90f, 0.35f, false, false, "heavy"),
            ("5", -18f, 8f, -90f, 0.35f, true, false, "heavy"),
            ("6", -18f, 8f, -90f, 1f, true, false, "burning frostbite wet"),
            ("7", -18f, 8f, -90f, -1f, false, true, "fedhot"),
            ("8", -18f, 12f, 180f, 0.6f, false, false, "burning frostbite wet oiled heavy heated sheltered fedhot"),
            ("9", -18f, 8f, -90f, -1f, false, false, "wet heated fedhot headlight"),
        };
        static IEnumerator Cases()
        {
            Log("-- the page's eight cases and the head light's, over a light and a dark grey");
            string to = Out + "top/";
            Directory.CreateDirectory(to);
            var cam = UnityEngine.Object.FindAnyObjectByType<Camera>();
            var had = cam.backgroundColor;
            foreach (var c in cases)
            {
                B.Nothing();
                yield return Wait(0.4);
                B.felt = c.felt;
                B.windMs = c.wind;
                B.windFrom = c.from;
                B.wanted = c.wanted;
                B.lockedOn = c.locked;
                B.blind = c.blind;
                B.burning = c.signs.Contains("burning");
                B.frostbite = c.signs.Contains("frostbite");
                B.wet = c.signs.Contains("wet");
                B.oiled = c.signs.Contains("oiled");
                B.tooHeavy = c.signs.Contains("heavy");
                B.heated = c.signs.Contains("heated");
                B.sheltered = c.signs.Contains("sheltered");
                B.fedHot = c.signs.Contains("fedhot");
                B.fedCold = c.signs.Contains("fedcold");
                B.headLight = c.signs.Contains("headlight");
                B.oilLeftS = 45f;
                B.fedLeftS = B.fedCold ? 30f : 240f;
                B.fedFullS = B.fedCold ? 45f : 300f;
                yield return Wait(2.0);
                foreach (var g in new[] { 166, 30 })
                {
                    cam.backgroundColor = new Color32((byte)g, (byte)g, (byte)g, 255);
                    B.light = g > 100 ? 1f : 0f;
                    yield return Frames(4);
                    yield return Shot();
                    var cut = new Texture2D(900, 560, TextureFormat.RGB24, false);
                    cut.SetPixels(shot.GetPixels(510, 520, 900, 560));
                    cut.Apply();
                    File.WriteAllBytes($"{to}case_{c.name}_{g}.png", cut.EncodeToPNG());
                    UnityEngine.Object.Destroy(cut);
                }
            }
            B.light = 1f;
            cam.backgroundColor = had;
            Say(Directory.GetFiles(to, "case_*.png").Length == 18, "eighteen pictures are written");
        }
    }
}
