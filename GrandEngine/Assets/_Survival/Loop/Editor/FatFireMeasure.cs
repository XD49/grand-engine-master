using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using GE.Survival.Core;
using GE.Survival.Fire;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // SMALL-DROPS-LOOK-1 check (the haul-weight merge, 29 Dec): does drawing sticks and kindling 1.6x thick move the fire? In the play world
    // the look adds WoodFire.ExtraR = R x SizeLook.Wood x (fat - 1) to every gap the fire counts (Loop/DropsLook.cs), and the pieces are
    // rested again farther apart. This runs the fire alone (no scene, no physics), the same layouts at drops 1 and at 1.6, and writes:
    //   1. a standard fire, laid the game's way (touching surfaces: the centres spread by the fat), its hours and when each piece catches
    //   2. the same fire with the centres left where the thin pieces lay (the worst case: nothing rested again)
    //   3. a loose scatter: sticks and kindling 2 to 10 cm (surface to surface, thin) beside a burning lay, when each catches
    // Wind 2 m/s, dt 0.5 s, up to 24 game hours. Nothing in the game changes; read only.
    // Run: Unity -batchmode -nographics -executeMethod GE.Survival.Loop.EditorTools.FatFireMeasure.Run -fatOut FILE
    public static class FatFireMeasure
    {
        const float Dt = 0.5f, Wind = 2f, MaxH = 24f;
        static readonly CultureInfo C = CultureInfo.InvariantCulture;

        public static void Run()
        {
            string to = Arg("-fatOut") ?? "fat-fire.txt";
            var sb = new StringBuilder();
            sb.AppendLine("FAT FIRE MEASURE (SMALL-DROPS-LOOK-1 on the fire): drops 1 against 1.6, wind 2 m/s, dt 0.5 s");
            sb.AppendLine("== 0. the fire tests' standard pile (WoodFireTests.FireOf(4, 3, 2): 4 logs, 3 branches, 2 sticks, all lit), calm and wind 2 m/s");
            foreach (float w in new[] { 0f, Wind })
            {
                var a0 = Pile(1f, w); var b0 = Pile(1.6f, w);
                sb.AppendLine($"wind {w:0} m/s  burn hours: drops 1 {H(a0.outS)}   drops 1.6 {H(b0.outS)}   difference {(b0.outS - a0.outS) / 60f:0.0} min   heat-hours (kW h): {a0.kwh:0.000} / {b0.kwh:0.000}");
            }
            foreach (bool rested in new[] { true, false })
            {
                sb.AppendLine(rested ? "== 1. a fire started small (6 kindling, 6 sticks across, 2 logs; one kindling lit), laid touching (centres spread by the fat, as the game rests them)" : "== 2. the same small start, centres where the thin pieces lay (worst case)");
                var thin = Standard(1f, rested); var fat = Standard(1.6f, rested);
                sb.AppendLine($"burn hours: drops 1 {H(thin.outS)}   drops 1.6 {H(fat.outS)}   difference {(fat.outS - thin.outS) / 60f:0.0} min");
                sb.AppendLine($"heat-hours (kW h): drops 1 {thin.kwh:0.000}   drops 1.6 {fat.kwh:0.000}");
                for (int i = 0; i < thin.names.Count; i++) sb.AppendLine($"  {thin.names[i],-12} catches at  drops 1 {S(thin.catchS[i])}   drops 1.6 {S(fat.catchS[i])}");
            }
            sb.AppendLine("== 3. loose scatter beside a burning lay of 4 logs (gaps surface to surface, thin)");
            var a = Scatter(1f); var b = Scatter(1.6f);
            for (int i = 0; i < a.names.Count; i++) sb.AppendLine($"  {a.names[i],-24} catches at  drops 1 {S(a.catchS[i])}   drops 1.6 {S(b.catchS[i])}");
            FatSticks(sb);
            WoodFire.ExtraR = null; WoodFire.FatSticksOn = false; WoodFire.FireKHook = null;
            File.WriteAllText(to, sb.ToString());
            Debug.Log(sb.ToString());
            Debug.Log($"FAT FIRE MEASURE written: {to}");
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }

        // FIRE-FAT-STICKS-1: the same fires with the drops rows at 1.6, the switch fire.fat_sticks off and on
        static void FatSticks(StringBuilder sb)
        {
            sb.AppendLine("== FAT STICKS (fire.fat_sticks), drops 1.6, off against on");
            Result[] pile = new Result[4], start = new Result[2]; string[] four = new string[2], alone = new string[2], match = new string[2];
            for (int o = 0; o < 2; o++)
            {
                bool on = o == 1; WoodFire.FatSticksOn = on; WoodFire.FireKHook = kind => kind == "stick" || kind == "twig" ? 1.6f : 1f;
                pile[o] = Pile(1.6f, 0f); pile[2 + o] = Pile(1.6f, Wind); start[o] = Standard(1.6f, true);
                var (f4, h4) = Sticks(4); var (f1, _) = Sticks(1); four[o] = $"flame {f4:0} s, hot {h4:0} s"; alone[o] = $"flame {f1:0} s";
                Fat(1.6f); var w = new WoodFire(new WoodFireSettings()); var tw = Lay(w, "twig", Vector3.zero, 0f); var st = Lay(w, "stick", Vector3.right, 0f);
                match[o] = $"one kindling {w.Light(tw, tw.S[0].At, true)}, one stick {w.Light(st, st.S[0].At, true)}";
            }
            sb.AppendLine($"standard pile, calm:   off {H(pile[0].outS)} {pile[0].kwh:0.000} kWh   on {H(pile[1].outS)} {pile[1].kwh:0.000} kWh");
            sb.AppendLine($"standard pile, wind 2: off {H(pile[2].outS)} {pile[2].kwh:0.000} kWh   on {H(pile[3].outS)} {pile[3].kwh:0.000} kWh");
            sb.AppendLine($"small start, touching: off {H(start[0].outS)} {start[0].kwh:0.000} kWh   on {H(start[1].outS)} {start[1].kwh:0.000} kWh");
            for (int i = 0; i < start[0].names.Count; i++) sb.AppendLine($"  {start[0].names[i],-12} catches at  off {S(start[0].catchS[i])}   on {S(start[1].catchS[i])}");
            sb.AppendLine($"four sticks together, dry, calm, all lit: off {four[0]}   on {four[1]}");
            sb.AppendLine($"one stick alone, dry, calm, lit:          off {alone[0]}   on {alone[1]}");
            sb.AppendLine($"a match: off {match[0]}   on {match[1]}");
            float nightS = NightS();
            sb.AppendLine($"== STICKS PER NIGHT: the fire alone (no hull, no shelter), wind {Wind:0} m/s, wet 0.1; a bed of 6 kindling and 2 sticks across, lit at one kindling with a match;");
            sb.AppendLine($"   one stick laid across the middle whenever the flame falls below the line, at most one every {FeedGapS:0} s; one night = {nightS:0} s (world.night_min, the game's clock)");
            foreach (float line in FeedKw)
            {
                var n = new string[2];
                for (int o = 0; o < 2; o++) { WoodFire.FatSticksOn = o == 1; WoodFire.FireKHook = kind => kind == "stick" || kind == "twig" ? 1.6f : 1f; n[o] = Night(line, nightS); }
                sb.AppendLine($"   below {line:0.0} kW:  off {n[0]}   on {n[1]}");
            }
        }

        const float FeedGapS = 20f; static readonly float[] FeedKw = { 1f, 1.5f, 2.5f };
        // the night's length from the game's clock: world.night_min in numbers.csv, else the clock's own default
        static float NightS()
        {
            var c = new GE.Survival.One.DayClockSettings();
            var f = Path.Combine(Application.streamingAssetsPath, "Balance", "numbers.csv");
            if (File.Exists(f)) foreach (var l in File.ReadAllLines(f)) { var x = l.Split(','); if (x.Length > 1 && x[0] == "world.night_min" && float.TryParse(x[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var v)) c.nightMin = v; }
            return GE.Survival.One.DayClock.NightS(c);
        }
        // feeds one stick at a time so that the fire never dies; gives the sticks laid on, and whether it lived to the end
        static string Night(float lineKw, float nightS)
        {
            Fat(1.6f);
            var f = new WoodFire(new WoodFireSettings { throwP = 0.01f });
            float kr = RadiusOf("twig") * SizeLook.Wood * 1.6f, sr = RadiusOf("stick") * SizeLook.Wood * 1.6f;
            var bed = new List<WoodPiece>();
            for (int i = 0; i < 6; i++) bed.Add(Lay(f, "twig", new Vector3((i - 2.5f) * 2f * kr, kr, 0f), 0f));
            float y1 = 2f * kr + sr;
            for (int i = 0; i < 2; i++) Lay(f, "stick", new Vector3(0f, y1, (i - 0.5f) * 2f * sr), 90f);
            f.Light(bed[2], bed[2].S[0].At, true);
            float t = 0f, lastFeed = -FeedGapS, minKw = float.MaxValue; int fed = 0; string died = null;
            while (t < nightS)
            {
                f.Step(Dt, Vector2.right, Wind); t += Dt;
                float flame = 0f; bool hot = false;
                foreach (var p in f.Pieces) foreach (var s in p.S) { if (s.S == SegState.Burning) flame += s.Kw; if (s.S == SegState.Burning || s.S == SegState.Ember) hot = true; }
                if (!hot) { died = $"went out at {t:0} s"; break; }
                if (t > 30f) minKw = Mathf.Min(minKw, flame);
                if (t > 30f && flame < lineKw && t - lastFeed >= FeedGapS)
                {
                    Lay(f, "stick", new Vector3(((fed % 3) - 1) * sr, y1 + 2f * sr, 0f), fed % 2 == 0 ? 0f : 90f); fed++; lastFeed = t;
                }
            }
            return $"{fed} sticks{(died != null ? $", {died}" : ", alive at dawn")}, flame at least {(minKw == float.MaxValue ? 0f : minKw):0.00} kW after the first 30 s";
        }

        // Coder 6's burn table (HudWeights.Burns): dry sticks side by side, touching as drawn, all lit, no wind; flame and hot seconds
        static (float flame, float hot) Sticks(int n)
        {
            Fat(1.6f);
            var w = new WoodFire(new WoodFireSettings()); var ps = new List<WoodPiece>();
            for (int k = 0; k < n; k++)
            {
                var p = w.MakeOf("stick", 2f, 0.7f, 0f, Vector3.zero, Vector3.right * 0.7f);
                float gap = 2f * p.R * SizeLook.Wood + 2f * (WoodFire.ExtraR != null ? WoodFire.ExtraR(p) : 0f);
                p.A += Vector3.forward * gap * k; p.B += Vector3.forward * gap * k;
                for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; s.S = SegState.Burning; s.Heat = 1f; s.Charred = true; p.S[i] = s; }
                p.Layout(); w.Pieces.Add(p); ps.Add(p);
            }
            float t = 0f, flame = 0f;
            while (t < 40000f) { bool hot = false, fl = false; foreach (var p in ps) foreach (var s in p.S) { if (s.S == SegState.Burning) fl = true; if (s.S == SegState.Burning || s.S == SegState.Ember) hot = true; } if (!hot) break; if (fl) flame = t; w.Step(0.1f, Vector2.up, 0f); t += 0.1f; }
            return (flame, t);
        }

        static void Fat(float k) => WoodFire.ExtraR = k == 1f ? null : (System.Func<WoodPiece, float>)(p => p.Kind == "stick" || p.Kind == "twig" ? p.R * SizeLook.Wood * (k - 1f) : 0f);

        struct Result { public float outS, kwh; public List<string> names; public List<float> catchS; }

        static WoodPiece Lay(WoodFire f, string kind, Vector3 mid, float yawDeg)
        {
            float len = 0.5f; foreach (var k in WoodFire.Kinds) if (k.kind == kind) len = k.len;
            var d = Quaternion.Euler(0f, yawDeg, 0f) * Vector3.forward * (len * 0.5f);
            var p = f.Make(kind, 0.1f, mid - d, mid + d); f.Pieces.Add(p); return p;
        }
        static float RadiusOf(string kind) { foreach (var k in WoodFire.Kinds) if (k.kind == kind) return k.cm / 200f; return 0.01f; }

        // the fire tests' pile, laid exactly as WoodFireTests.FireOf lays it (wet 0.1), everything lit at once
        static Result Pile(float k, float wind)
        {
            Fat(k);
            var f = new WoodFire(new WoodFireSettings()); float y = 0.05f;
            for (int i = 0; i < 4; i++) Lay(f, "log", new Vector3(((i % 2) - 0.5f) * 0.18f, y + 0.09f * (i / 2), 0f), (i / 2) % 2 == 0 ? 0f : 90f);
            for (int i = 0; i < 3; i++) Lay(f, "branch", new Vector3(0f, y + 0.1f + 0.04f * i, ((i % 2) - 0.5f) * 0.1f), 45f + 90f * i);
            for (int i = 0; i < 2; i++) Lay(f, "stick", new Vector3(((i % 2) - 0.5f) * 0.06f, y + 0.12f + 0.02f * i, 0f), 30f * i);
            foreach (var p in f.Pieces) for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; s.S = SegState.Burning; s.Heat = 1f; s.Charred = true; p.S[i] = s; }
            var r = new Result { names = new List<string>(), catchS = new List<float>() };
            Run(f, new List<WoodPiece>(), ref r, MaxH * 3600f, wind);
            return r;
        }

        // a fire started small: 6 kindling in a bed, 6 sticks across them, 2 logs on top, lit at one kindling
        static Result Standard(float k, bool rested)
        {
            Fat(k);
            var f = new WoodFire(new WoodFireSettings { throwP = 0.01f });
            float kr = RadiusOf("twig") * SizeLook.Wood, sr = RadiusOf("stick") * SizeLook.Wood, lr = RadiusOf("log") * SizeLook.Wood;
            float kf = rested ? k : 1f; // the game rests fat pieces farther apart; the worst case leaves them where the thin ones lay
            var r = new Result { names = new List<string>(), catchS = new List<float>() }; var ps = new List<WoodPiece>();
            for (int i = 0; i < 6; i++) { ps.Add(Lay(f, "twig", new Vector3((i - 2.5f) * 2f * kr * kf, kr * kf, 0f), 0f)); r.names.Add($"kindling {i + 1}"); }
            float y1 = 2f * kr * kf + sr * kf;
            for (int i = 0; i < 6; i++) { ps.Add(Lay(f, "stick", new Vector3(0f, y1, (i - 2.5f) * 2f * sr * kf), 90f)); r.names.Add($"stick {i + 1}"); }
            float y2 = y1 + sr * kf + lr;
            for (int i = 0; i < 2; i++) { ps.Add(Lay(f, "log", new Vector3((i - 0.5f) * 2.2f * lr, y2, 0f), 0f)); r.names.Add($"log {i + 1}"); }
            f.Light(ps[2], ps[2].S[0].At, true);
            Run(f, ps, ref r);
            return r;
        }

        // a burning lay of 4 logs at 0; sticks and kindling lying across, at gaps of 2 to 10 cm on four sides
        static Result Scatter(float k)
        {
            Fat(k);
            var f = new WoodFire(new WoodFireSettings { throwP = 0.01f });
            for (int i = 0; i < 4; i++) Lay(f, "log", new Vector3((i % 2 - 0.5f) * 0.18f, 0.06f + 0.1f * (i / 2), 0f), (i / 2) % 2 == 0 ? 0f : 90f);
            foreach (var p in f.Pieces) for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; s.S = SegState.Burning; s.Heat = 1f; s.Charred = true; p.S[i] = s; }
            var r = new Result { names = new List<string>(), catchS = new List<float>() }; var ps = new List<WoodPiece>();
            float[] gaps = { 0.02f, 0.04f, 0.06f, 0.10f };
            string[] kinds = { "stick", "twig" };
            for (int g = 0; g < gaps.Length; g++)
                for (int j = 0; j < kinds.Length; j++)
                {
                    float rad = RadiusOf(kinds[j]) * SizeLook.Wood, d = 0.3f + gaps[g] + rad; // the lay's half width, the gap, the piece's own radius
                    var side = (g * 2 + j) % 4; var dir = side == 0 ? Vector3.right : side == 1 ? Vector3.left : side == 2 ? Vector3.forward : Vector3.back;
                    ps.Add(Lay(f, kinds[j], dir * d + Vector3.up * rad, side < 2 ? 0f : 90f));
                    r.names.Add($"{(kinds[j] == "twig" ? "kindling" : "stick")} gap {gaps[g] * 100f:0} cm {(side == 0 ? "downwind" : side == 1 ? "upwind" : "side")}");
                }
            Run(f, ps, ref r, 1800f);
            return r;
        }

        static void Run(WoodFire f, List<WoodPiece> ps, ref Result r, float maxS = MaxH * 3600f, float wind = Wind)
        {
            var at = new float[ps.Count]; for (int i = 0; i < at.Length; i++) at[i] = -1f;
            float t = 0f, kwh = 0f, lastLive = 0f;
            while (t < maxS)
            {
                f.Step(Dt, Vector2.right, wind); t += Dt;
                float kw = 0f; bool live = false;
                foreach (var p in f.Pieces) foreach (var s in p.S) { kw += s.Kw; if (s.S == SegState.Burning || s.S == SegState.Ember) live = true; }
                kwh += kw * Dt / 3600f; if (live) lastLive = t;
                for (int i = 0; i < ps.Count; i++) if (at[i] < 0f) foreach (var s in ps[i].S) if (s.S == SegState.Burning) { at[i] = t; break; }
                if (!live && t > 60f) break;
            }
            r.outS = lastLive; r.kwh = kwh; r.catchS.AddRange(at);
        }

        static string H(float s) => $"{s / 3600f:0.00} h";
        static string S(float s) => s < 0f ? "never" : $"{s:0.0} s";
        static string Arg(string name) { var a = System.Environment.GetCommandLineArgs(); for (int i = 0; i < a.Length - 1; i++) if (a[i] == name) return a[i + 1]; return null; }
    }
}
