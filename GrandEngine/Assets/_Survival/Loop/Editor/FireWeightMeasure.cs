using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // FIRE-WEIGHT-1 numbers (the director 30 Dec: "Fire uses the drawn weight. I will fine tune the size later"). The switch haul.one_weight
    // off against on, the fire alone (no scene, no physics), the play world's look: wood drawn x the land's wood size (LoopTerrainSettings
    // sizeCWood) and sticks and kindling x the drops rows (numbers.csv drops.stick, drops.kindling), the gaps as the play world rests them.
    // The fire's rules are the code's own with the sheet's fire rows put on (numbers.csv). Nothing is tuned; read only. It writes:
    //   1. each kind alone, all of it lit: its weight, how long it flames and glows, the heat it gives, the warmth at 1 m over time
    //   2. each kind laid on a small start (6 kindling, 6 sticks, one kindling lit with a match): when it catches; and what a match lights
    //   3. the crash fire's first night: the hull fire's two lit pieces (CrashWatchRig.HullFireCm, its own rule), untended
    //   4. one night fed by hand: a stick laid on whenever the flame falls below a line (sticks per night)
    //   5. the hand torch (a found stick): its weight, how long it burns in the hand, the wind that blows it out, its flame
    //   6. the fire's words (WoodFireLast): its count burns a copy of the wood; does the copy burn as the fire itself does
    // Run: Unity -batchmode -nographics -executeMethod GE.Survival.Loop.EditorTools.FireWeightMeasure.Run -fwOut FILE
    public static class FireWeightMeasure
    {
        const float Dt = 0.5f, Wind = 2f, Wet = 0.1f;
        static readonly CultureInfo C = CultureInfo.InvariantCulture;
        static readonly string[] Four = { "twig", "stick", "log", "trunk" };
        static readonly Dictionary<string, string> Says = new Dictionary<string, string> { { "twig", "kindling" }, { "stick", "stick" }, { "log", "split log" }, { "trunk", "trunk" } };
        static float wood = 2f, dropStick = 1.6f, dropKindling = 1.6f;
        static SheetRows.Sheet sheet;

        public static void Run()
        {
            string to = SheetRows.Arg("-fwOut") ?? "fire-weight.txt";
            var sb = new StringBuilder();
            float woodWas = SizeLook.Wood, tallWas = SizeLook.Tall, rockWas = SizeLook.Rock; bool oneWas = ArmfulSettings.OneWeight, fatWas = WoodFire.FatSticksOn;
            var radiusWas = WoodFireRig.RadiusHook; var extraWas = WoodFire.ExtraR;
            try
            {
                Read();
                sb.AppendLine($"FIRE WEIGHT MEASURE (FIRE-WEIGHT-1): haul.one_weight off against on; wood drawn x{wood:0.##}, sticks x{dropStick:0.##}, kindling x{dropKindling:0.##}; wind {Wind:0} m/s, wet {Wet:0.0}, dt {Dt:0.0} s; fire.fat_sticks off");
                Alone(sb); Keep(sb); Together(sb); Catch(sb); StartWarmth(sb); Hull(sb); Fed(sb); Torch(sb); Words(sb);
            }
            finally
            {
                ArmfulSettings.OneWeight = oneWas; WoodFire.FatSticksOn = fatWas; WoodFireRig.RadiusHook = radiusWas; WoodFire.ExtraR = extraWas;
                SizeLook.Wood = woodWas; SizeLook.Tall = tallWas; SizeLook.Rock = rockWas;
            }
            File.WriteAllText(to, sb.ToString());
            Debug.Log(sb.ToString());
            Debug.Log($"FIRE WEIGHT MEASURE written: {to}");
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }

        // the play world's look and the sheet, as the game reads them
        static void Read()
        {
            var f = Path.Combine(Application.streamingAssetsPath, "Balance", "numbers.csv");
            sheet = File.Exists(f) ? SheetRows.Parse(File.ReadAllText(f)) : new SheetRows.Sheet();
            if (sheet.Numbers.TryGetValue("drops.stick", out var a)) dropStick = a.Value;
            if (sheet.Numbers.TryGetValue("drops.kindling", out var b)) dropKindling = b.Value;
            var t = Path.Combine(Application.dataPath, "_Survival", "LoopScene", "Settings", "LoopTerrainSettings.asset");
            bool on = false; float w = 1f;
            if (File.Exists(t)) foreach (var l in File.ReadAllLines(t)) { var x = l.Trim(); if (x.StartsWith("sizeC: ")) on = x.EndsWith("1"); if (x.StartsWith("sizeCWood: ")) float.TryParse(x.Substring(11), NumberStyles.Float, C, out w); }
            wood = on ? w : 1f;
        }

        static WoodFireSettings Fs(float throwP = -1f)
        {
            var s = new WoodFireSettings();
            foreach (var h in SheetRows.homes) if (h.On == typeof(WoodFireSettings) && h.Set != null && sheet.Numbers.TryGetValue(h.Name, out var r)) h.Set(s, r.Value);
            if (throwP >= 0f) s.throwP = throwP;
            return s;
        }

        static float Fat(WoodPiece p) => p.Kind == "stick" ? dropStick : p.Kind == "twig" ? dropKindling : 1f;
        static void Mode(bool on)
        {
            SizeLook.Wood = wood; WoodFire.FatSticksOn = false;
            WoodFireRig.RadiusHook = Fat; // the play world's drops look (LoopHaul.Drops)
            WoodFire.ExtraR = p => p.R * SizeLook.Wood * (Fat(p) - 1f);
            ArmfulSettings.OneWeight = on;
        }
        static string OO(int o) => o == 0 ? "off" : "on ";

        static float Len(string kind) { foreach (var k in WoodFire.Kinds) if (k.kind == kind) return k.len; return 0.5f; }
        static float DrawnR(string kind) { foreach (var k in WoodFire.Kinds) if (k.kind == kind) return k.cm / 200f * wood * (kind == "stick" ? dropStick : kind == "twig" ? dropKindling : 1f); return 0.01f; }
        static WoodPiece Lay(WoodFire f, string kind, Vector3 mid, float yawDeg)
        {
            var d = Quaternion.Euler(0f, yawDeg, 0f) * Vector3.forward * (Len(kind) * 0.5f);
            var p = f.Make(kind, Wet, mid - d, mid + d); f.Pieces.Add(p); return p;
        }
        static void Burn(WoodPiece p) { for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; s.S = SegState.Burning; s.Heat = 1f; s.Charred = true; p.S[i] = s; } }
        static float Kg(WoodPiece p) { float k = 0f; foreach (var s in p.S) k += s.Kg; return k; }
        static bool Flame(WoodFire f) { foreach (var p in f.Pieces) foreach (var s in p.S) if (s.S == SegState.Burning) return true; return false; }
        static bool Hot(WoodFire f) { foreach (var p in f.Pieces) foreach (var s in p.S) if (s.S == SegState.Burning || s.S == SegState.Ember) return true; return false; }
        static float Kw(WoodFire f) { float k = 0f; foreach (var p in f.Pieces) foreach (var s in p.S) k += s.Kw; return k; }
        static string Time(float s) => s < 0f ? "never" : s < 120f ? $"{s:0} s" : s < 7200f ? $"{s / 60f:0.0} min" : $"{s / 3600f:0.00} h";

        // 1. each kind alone, all lit
        static void Alone(StringBuilder sb)
        {
            sb.AppendLine("== 1. each kind alone, all of it lit, on open ground (weight; flames until; glows until; heat given; warmth at 1 m)");
            float[] at = { 60f, 300f, 900f, 1800f, 3600f, 7200f };
            foreach (var kind in Four)
                for (int o = 0; o < 2; o++)
                {
                    Mode(o == 1);
                    var f = new WoodFire(Fs()); var p = Lay(f, kind, Vector3.up * DrawnR(kind), 0f); f.FireThickAgain(); float kg = Kg(p); Burn(p);
                    float t = 0f, flameEnd = 0f, kwh = 0f; var felt = new StringBuilder(); int ai = 0; var one = p.Mid + new Vector3(0f, 0.5f, 1f);
                    while (t < 30f * 3600f)
                    {
                        f.Step(Dt, Vector2.right, Wind); t += Dt; kwh += Kw(f) * Dt / 3600f;
                        if (Flame(f)) flameEnd = t;
                        if (ai < at.Length && t >= at[ai]) { felt.Append($" {Time(at[ai])} {f.FeltC(one):0.0}"); ai++; }
                        if (!Hot(f)) break;
                    }
                    sb.AppendLine($"  {Says[kind],-9} {OO(o)}: {kg:0.000} kg ({p.FireCm:0.0} cm counted); flames until {Time(flameEnd)}, glows until {Time(t)}; {kwh:0.000} kWh; warmth C at 1 m:{felt}");
                }
        }


        // 1b. WHY a lone piece loses its flame (WoodFire.Step, the line "g.QOther + self - snowKw < need": a burning segment turns to embers when
        // its own heat back (self = selfShare x its flame kW at full rate) and its neighbours' are under the keep need, KeepNeed(FireCm) x (1 + windKeep x wind))
        static void Keep(StringBuilder sb)
        {
            sb.AppendLine("== 1b. the keep rule, one segment of a lone piece at the start of its burn: its own heat back (self) against what it needs to keep its flame (need), kW");
            foreach (var kind in Four)
                for (int o = 0; o < 2; o++)
                {
                    Mode(o == 1); var f = new WoodFire(Fs()); var p = Lay(f, kind, Vector3.zero, 0f); f.FireThickAgain(); var S = f.Set;
                    float self = S.selfShare * S.kjPerKg * 2f * p.S[0].Kg0 / f.LifeS(p.LifeCm), need = f.KeepNeed(p.FireCm);
                    sb.AppendLine($"  {Says[kind],-9} {OO(o)}: {p.FireCm:0.0} cm counted, {p.S[0].Kg0:0.000} kg a segment, burns {f.LifeS(p.LifeCm):0} s; self {self:0.000}  need calm {need:0.000}, in 2 m/s {need * (1f + S.windKeep * 2f):0.000}  -> {(self >= need * (1f + S.windKeep * 2f) ? "keeps" : self >= need ? "keeps in calm only" : "loses its flame")} alone");
                }
        }

        // 1c. from how many pieces side by side (touching as drawn, all lit) does the flame hold
        static void Together(StringBuilder sb)
        {
            sb.AppendLine("== 1c. pieces side by side, touching as drawn, all lit, wet as above: how long the flame lasts (calm / wind 2 m/s)");
            foreach (var kind in new[] { "stick", "twig" })
                for (int o = 0; o < 2; o++)
                {
                    var line = new StringBuilder();
                    for (int n = 1; n <= 5; n++)
                    {
                        var r = new string[2];
                        for (int wi = 0; wi < 2; wi++)
                        {
                            Mode(o == 1); var f = new WoodFire(Fs()); float gap = 2f * DrawnR(kind);
                            for (int k = 0; k < n; k++) { var p = f.Make(kind, Wet, new Vector3(0f, gap * 0.5f, gap * k), new Vector3(Len(kind), gap * 0.5f, gap * k)); f.Pieces.Add(p); }
                            f.FireThickAgain(); foreach (var p in f.Pieces) Burn(p);
                            float t = 0f, end = 0f; while (t < 4f * 3600f) { f.Step(Dt, Vector2.right, wi == 0 ? 0f : Wind); t += Dt; if (Flame(f)) end = t; if (!Hot(f)) break; }
                            r[wi] = Time(end);
                        }
                        line.Append($" | {n}: {r[0]} / {r[1]}");
                    }
                    sb.AppendLine($"  {Says[kind],-9} {OO(o)}:{line}");
                }
        }

        // 2b. warmth to him from the small start alone (6 kindling, 6 sticks; one kindling lit with a match), at 1 m and 2 m from its middle
        static void StartWarmth(StringBuilder sb)
        {
            sb.AppendLine("== 2b. warmth from the small start alone (6 kindling, 6 sticks, a match), C felt at 1 m / 2 m from its middle (no setting names his usual distance; both given)");
            float[] at = { 30f, 60f, 120f, 180f, 300f, 600f, 900f, 1200f, 1800f };
            for (int o = 0; o < 2; o++)
            {
                Mode(o == 1); var f = new WoodFire(Fs(0.01f)); var bed = Start(f, out _); f.FireThickAgain(); f.Light(bed[2], bed[2].S[0].At, true);
                float t = 0f; int ai = 0; var row = new StringBuilder();
                while (ai < at.Length) { f.Step(Dt, Vector2.right, Wind); t += Dt; if (t >= at[ai]) { row.Append($" | {Time(at[ai])} {f.FeltC(new Vector3(0f, 0.5f, 1f)):0.0} / {f.FeltC(new Vector3(0f, 0.5f, 2f)):0.0}"); ai++; } }
                sb.AppendLine($"  {OO(o)}:{row}");
            }
        }

        // the small start, as the play world rests it: 6 kindling side by side, 6 sticks across on top
        static List<WoodPiece> Start(WoodFire f, out float top)
        {
            float kr = DrawnR("twig"), sr = DrawnR("stick"); var bed = new List<WoodPiece>();
            for (int i = 0; i < 6; i++) bed.Add(Lay(f, "twig", new Vector3((i - 2.5f) * 2f * kr, kr, 0f), 0f));
            float y1 = 2f * kr + sr;
            for (int i = 0; i < 6; i++) bed.Add(Lay(f, "stick", new Vector3(0f, y1, (i - 2.5f) * 2f * sr), 90f));
            top = y1 + sr; return bed;
        }

        // 2. when each kind catches on a small start lit with a match
        static void Catch(StringBuilder sb)
        {
            sb.AppendLine("== 2. each kind laid across a small start (6 kindling, 6 sticks across; the third kindling lit with a match): when the start and the piece catch");
            foreach (var kind in Four)
                for (int o = 0; o < 2; o++)
                {
                    Mode(o == 1);
                    var f = new WoodFire(Fs(0.01f)); var bed = Start(f, out float top);
                    var p = Lay(f, kind, new Vector3(0f, top + DrawnR(kind), 0f), 0f); f.FireThickAgain();
                    var lit = f.Light(bed[2], bed[2].S[0].At, true);
                    float t = 0f, allKindling = -1f, allSticks = -1f, piece = -1f, whole = -1f, flameEnd = 0f, kwh = 0f, pFlame = -1f, pHot = -1f;
                    while (t < 6f * 3600f)
                    {
                        f.Step(Dt, Vector2.right, Wind); t += Dt; kwh += Kw(f) * Dt / 3600f; if (Flame(f)) flameEnd = t;
                        if (allKindling < 0f && All(bed, 0, 6)) allKindling = t;
                        if (allSticks < 0f && All(bed, 6, 12)) allSticks = t;
                        if (piece < 0f && Any(p)) piece = t;
                        if (whole < 0f && Every(p)) whole = t;
                        if (Any(p)) pFlame = t; if (HotP(p)) pHot = t;
                        if (!Hot(f) && t > 60f) break;
                    }
                    sb.AppendLine($"  {Says[kind],-9} {OO(o)}: match {lit}; all kindling flamed by {Time(allKindling)}, all sticks by {Time(allSticks)}; the {Says[kind]} first flames at {Time(piece)}, all along at {Time(whole)}; the {Says[kind]} itself flames until {Time(pFlame)} and glows until {Time(pHot)}; the fire's flame gone at {Time(flameEnd)}; {kwh:0.000} kWh");
                }
            for (int o = 0; o < 2; o++)
            {
                Mode(o == 1); var w = new WoodFire(Fs()); var tw = Lay(w, "twig", Vector3.zero, 0f); var st = Lay(w, "stick", Vector3.right, 0f); var lg = Lay(w, "log", Vector3.left, 0f); w.FireThickAgain();
                sb.AppendLine($"  a match {OO(o)}: one kindling {w.Light(tw, tw.S[0].At, true)}, one stick {w.Light(st, st.S[0].At, true)}, one split log {w.Light(lg, lg.S[0].At, true)}");
            }
        }
        static bool HotP(WoodPiece p) { foreach (var s in p.S) if (s.S == SegState.Burning || s.S == SegState.Ember) return true; return false; }
        static bool Any(WoodPiece p) { foreach (var s in p.S) if (s.S == SegState.Burning) return true; return false; }
        static bool Every(WoodPiece p) { foreach (var s in p.S) if (s.S != SegState.Burning && s.S != SegState.Ember && s.S != SegState.Ash) return false; return true; }
        static bool All(List<WoodPiece> ps, int a, int b) { for (int i = a; i < b; i++) if (!Every(ps[i])) return false; return true; }

        static float NightS()
        {
            var c = new GE.Survival.One.DayClockSettings();
            if (sheet.Numbers.TryGetValue("world.night_min", out var r)) c.nightMin = r.Value;
            return GE.Survival.One.DayClock.NightS(c);
        }

        // 3. the crash fire's first night: CrashWatchRig.HullFireCm (its own rule, copied here: start wood thick enough to flame hullFireFlameH
        // game hours) and two of them lit side by side, untended
        static void Hull(StringBuilder sb)
        {
            // CrashWatchSettings' own values (its asset keeps the code's: longFires on, wreck wood 1.8 cm x 1.1 m, 2 pieces lit) and the sheet's zone.start.hull_fire_flame_h
            var cs = (hullFireFlameH: 9f, wreckWoodCm: 1.8f, wreckWoodLenM: 1.1f, hullFireLit: 2); float nightS = NightS();
            if (sheet.Numbers.TryGetValue("zone.start.hull_fire_flame_h", out var hr)) cs.hullFireFlameH = hr.Value;
            var W = Fs(); float playS = cs.hullFireFlameH / 12f * nightS, share = 1f - Mathf.Sqrt(Mathf.Clamp01(W.emberShare));
            float cm = Mathf.Clamp(Mathf.Pow(Mathf.Max(1f, playS * W.burnSpeed / Mathf.Max(0.1f, W.fuelLastsMul) / (share * Mathf.Max(1f, W.lifeS))), 1f / Mathf.Max(0.5f, W.lifePow)), cs.wreckWoodCm, 11f);
            sb.AppendLine($"== 3. the crash fire's first night: {cs.hullFireLit} hull pieces lit ({cm:0.0} cm thick, {cs.wreckWoodLenM:0.0} m, a branch; flames {cs.hullFireFlameH:0} game h by its rule), untended; one night = {Time(nightS)}");
            for (int o = 0; o < 2; o++)
            {
                Mode(o == 1);
                var f = new WoodFire(Fs(0.01f)); float r = cm / 200f * wood; var ps = new List<WoodPiece>();
                for (int k = 0; k < cs.hullFireLit; k++) { var q = new Vector3(0f, r, (k - (cs.hullFireLit - 1) * 0.5f) * 2f * r); var p = f.MakeOf("branch", cm, cs.wreckWoodLenM, Wet, q - Vector3.right * cs.wreckWoodLenM * 0.5f, q + Vector3.right * cs.wreckWoodLenM * 0.5f); f.Pieces.Add(p); ps.Add(p); }
                f.FireThickAgain(); float kg = 0f; foreach (var p in ps) { kg += Kg(p); Burn(p); }
                float t = 0f, flameEnd = 0f, kwh = 0f; var felt = new StringBuilder(); float next = 60f;
                while (t < nightS * 1.5f)
                {
                    f.Step(Dt, Vector2.right, Wind); t += Dt; kwh += Kw(f) * Dt / 3600f; if (Flame(f)) flameEnd = t;
                    if (t >= next) { felt.Append($" | {next / 60f:0} min {f.FeltC(new Vector3(0f, 0.5f, 1f)):0.0} / {f.FeltC(new Vector3(0f, 0.5f, 2f)):0.0}"); next += next < 300f ? 60f : 120f; }
                    if (!Hot(f)) break;
                }
                sb.AppendLine($"  {OO(o)}: {kg:0.00} kg of wood; flames until {Time(flameEnd)} ({flameEnd / nightS * 100f:0}% of the night), glows until {Time(t)}; {kwh:0.00} kWh; warmth C at 1 m / 2 m:{felt}");
            }
        }

        // 4. one night fed by hand: FatFireMeasure's night (a bed of 6 kindling and 2 sticks, one kindling lit with a match; a stick laid on
        // whenever the flame falls below the line, at most one every 20 s)
        static void Fed(StringBuilder sb)
        {
            float nightS = NightS();
            sb.AppendLine($"== 4. one night fed by hand, a stick at a time whenever the flame falls below the line (at most one every 20 s); one night = {Time(nightS)}");
            foreach (float line in new[] { 1f, 1.5f, 2.5f })
            {
                var n = new string[2];
                for (int o = 0; o < 2; o++)
                {
                    Mode(o == 1);
                    var f = new WoodFire(Fs(0.01f)); float kr = DrawnR("twig"), sr = DrawnR("stick"); var bed = new List<WoodPiece>();
                    for (int i = 0; i < 6; i++) bed.Add(Lay(f, "twig", new Vector3((i - 2.5f) * 2f * kr, kr, 0f), 0f));
                    float y1 = 2f * kr + sr;
                    for (int i = 0; i < 2; i++) Lay(f, "stick", new Vector3(0f, y1, (i - 0.5f) * 2f * sr), 90f);
                    f.FireThickAgain(); f.Light(bed[2], bed[2].S[0].At, true);
                    float t = 0f, last = -20f, kg = 0f; int fed = 0; string died = null;
                    while (t < nightS)
                    {
                        f.Step(Dt, Vector2.right, Wind); t += Dt;
                        float flame = 0f; foreach (var p in f.Pieces) foreach (var s in p.S) if (s.S == SegState.Burning) flame += s.Kw;
                        if (!Hot(f)) { died = $"went out at {Time(t)}"; break; }
                        if (t > 30f && flame < line && t - last >= 20f) { var p = Lay(f, "stick", new Vector3(((fed % 3) - 1) * sr, y1 + 2f * sr, 0f), fed % 2 == 0 ? 0f : 90f); f.FireThickAgain(); kg += Kg(p); fed++; last = t; }
                    }
                    n[o] = $"{fed} sticks ({kg:0.0} kg){(died != null ? $", {died}" : ", alive at dawn")}";
                }
                sb.AppendLine($"  below {line:0.0} kW:  off {n[0]}   on {n[1]}");
            }
        }

        // 5. the hand torch: a found stick held by one end (LoopTorch: it burns burnGs grams a second of its whole weight; TorchRule's wind and flame)
        static void Torch(StringBuilder sb)
        {
            var ts = new TorchSettings(); if (sheet.Numbers.TryGetValue("fire.torch_burn_g_s", out var r)) ts.burnGs = r.Value;
            sb.AppendLine($"== 5. the hand torch, a found stick ({ts.burnGs:0.###} g a second of its weight)");
            for (int o = 0; o < 2; o++)
            {
                Mode(o == 1); var f = new WoodFire(Fs()); var p = Lay(f, "stick", Vector3.zero, 0f); f.FireThickAgain();
                float kg0 = 0f; foreach (var s in p.S) kg0 += s.Kg0;
                sb.AppendLine($"  {OO(o)}: {kg0 * 1000f:0} g; burns in the hand {Time(kg0 / Mathf.Max(1e-6f, ts.burnGs * 0.001f))}; blown out at {TorchRule.OutAtMs(f, p):0.0} m/s; flame of its front part {TorchRule.FlameKw(f, p, 0):0.000} kW, all along {TorchRule.WholeKw(f, p):0.000} kW");
            }
        }

        // 6. the words: WoodFireLast burns a copy of the wood (kind, Cm, ends, segments, id). Does the copy burn as the fire itself does, to the bit
        static void Words(StringBuilder sb)
        {
            sb.AppendLine("== 6. the fire's words: the count burns a copy of the wood the way WoodFireLast copies it; the copy against the fire itself, 3 h on");
            for (int o = 0; o < 2; o++)
            {
                Mode(o == 1);
                var f = new WoodFire(Fs(0f)); var bed = Start(f, out float top);
                Lay(f, "log", new Vector3(0f, top + DrawnR("log"), -0.1f), 0f); Lay(f, "log", new Vector3(0f, top + DrawnR("log"), 0.1f), 0f); var cold = Lay(f, "log", new Vector3(0.6f, DrawnR("log"), 0f), 0f);
                f.FireThickAgain(); f.Light(bed[2], bed[2].S[0].At, true);
                for (int i = 0; i < 240; i++) f.Step(Dt, Vector2.right, Wind);
                var c = new WoodFire(Fs(0f));
                foreach (var p in f.Pieces) c.Pieces.Add(new WoodPiece { Kind = p.Kind, Cm = p.Cm, Len = p.Len, A = p.A, B = p.B, S = (WoodSeg[])p.S.Clone(), Id = p.Id, Fixed = p.Fixed, Alone = p.Alone });
                float fo = Run(f), co = Run(c);
                sb.AppendLine($"  {OO(o)}: flame gone at {Time(fo)} in the fire, {Time(co)} in the copy: {(fo == co && Hash(f) == Hash(c) ? "the same to the bit" : "NOT the same")}; the cold log weighs {Kg(cold):0.000} kg");
            }
        }
        static float Run(WoodFire f) { float t = 0f, end = 0f; while (t < 3f * 3600f) { f.Step(Dt, Vector2.right, Wind); t += Dt; if (Flame(f)) end = t; } return end; }
        static uint Hash(WoodFire f) { uint h = 2166136261u; foreach (var p in f.Pieces) foreach (var s in p.S) { h = (h ^ (uint)System.BitConverter.SingleToInt32Bits(s.Heat)) * 16777619u; h = (h ^ (uint)System.BitConverter.SingleToInt32Bits(s.Kg)) * 16777619u; } return h; }
    }
}
