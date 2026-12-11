using System.Collections;
using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // FLAME LOOK sheet (Coder 4): each fire size (Ember, Small, Steady, Big) x day / night / blizzard, from 3 m and from 10 m, in the
    // real Survival_Fire scene. Each fire is a real Burn (its pieces, coals and kW set, then one tiny rules step so its size class,
    // smoke and steam are the rules' own), shown through FireView exactly as FireRig shows it. One fire on at a time, far from the
    // scene's own fire. Also logs the view's cost: ms per Show and bytes allocated per Show.
    //   -executeMethod GE.Survival.FireScene.EditorTools.FlameSheet.Run   [-flameTag name] [-flameSet pieces]   stills in reports/playtest/2026-12-11_flame/<tag>/
    public static class FlameSheet
    {
        static string stills;
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static int errors; static string firstError = "";
        static double t0;

        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("FLAMESHEET: stop Play first"); return; }
            var args = System.Environment.GetCommandLineArgs(); int k = System.Array.IndexOf(args, "-flameTag");
            stills = "../reports/playtest/2026-12-11_flame/" + (k >= 0 && k + 1 < args.Length ? args[k + 1] : "sheet") + "/";
            int ks = System.Array.IndexOf(args, "-flameSet"); string set = ks >= 0 && ks + 1 < args.Length ? args[ks + 1] : ""; Sizes = set == "pieces" ? PieceSet : set == "night" ? NightSet : SizeSet; clip = set == "clip"; nightSet = set == "night"; pileSet = set == "pile"; teepeeSet = set == "teepee"; if (pileSet || teepeeSet) Sizes = NightSet;
            running = true; errors = 0; firstError = "";
            System.IO.Directory.CreateDirectory(stills);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(FireSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(Sheet()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            errors++; if (firstError == "") firstError = msg + " | " + (stack ?? "").Split('\n')[0];
        }
        static void Done(int code)
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f;
            bool ok = code == 0 && errors == 0;
            Debug.Log($"FLAMESHEET errors logged: {errors}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            Debug.Log(ok ? "FLAMESHEET DONE" : "FLAMESHEET FAILED");
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1); else EditorApplication.isPlaying = false;
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 900) { Debug.Log("FLAMESHEET timeout"); Done(1); return; }
            if (!EditorApplication.isPlaying || jobs.Count == 0) return;
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else { jobs.Pop(); if (jobs.Count == 0) Done(0); } }
            catch (System.Exception e) { Debug.Log("FLAMESHEET exception: " + e); Done(1); }
        }

        // a fire of each size, as the rules hold it: pieces (kg, cm, wet, lit), coals, output
        static Burn Fire(string size, Vector2 xz)
        {
            var b = new Burn(xz);
            void Put(int n, float kg, float cm) { for (int i = 0; i < n; i++) b.Pieces.Add(new FuelPiece { Kg = kg, Cm = cm, Water = kg * 0.05f, Lit = true }); }
            switch (size)
            {
                case "1_ember": b.Kw = 1.2f; b.CoalsKg = 0.45f; break;                          // a bed of coals, no wood
                case "2_small": b.Kw = 5f; b.CoalsKg = 0.25f; Put(3, 0.5f, 4f); break;          // three sticks
                case "3_steady": b.Kw = 14f; b.CoalsKg = 0.6f; Put(5, 1.2f, 7f); break;         // five split logs
                default: b.Kw = 30f; b.CoalsKg = 1.0f; Put(7, 2f, 9f); break;                  // seven logs
            }
            return b;
        }
        static readonly string[] SizeSet = { "1_ember", "2_small", "3_steady", "4_big" };
        // -flameSet pieces: each piece's own state, a 15 kg round (25 cm) on the fire
        static readonly string[] PieceSet = { "5_round_on_steady", "6_catching", "7_burning", "8_nearly_gone", "9_out", "10_wet", "11_snowed_on", "12_warming_by_rule", "13_out_by_rule", "14_round_on_big_by_rule" };
        static string[] Sizes = SizeSet; static bool clip, nightSet, pileSet;
        // -flameSet clip: a real fire by the rules, struck with a match on tinder + kindling + split logs, a 15 kg round put on
        // when it is steady; played from lighting to dead in 30 s (900 frames at 30 fps, f00000.jpg + captions.txt) at night
        static Burn ClipFire(Vector2 xz, out bool roundOn)
        {
            var b = new Burn(xz); roundOn = false;
            b.Add(FuelPiece.Wood(0.08f, 0.6f, 0.02f)); b.Add(FuelPiece.Wood(0.08f, 0.6f, 0.02f));         // tinder
            for (int i = 0; i < 4; i++) b.Add(FuelPiece.Wood(0.25f, 2f, 0.05f));                            // kindling
            for (int i = 0; i < 4; i++) b.Add(FuelPiece.Wood(1.2f, 7f, 0.08f));                             // split logs
            return b;
        }
        static readonly float RoundKg = 15f, RoundCm = 25f;
        static float Share(string name) => name == "7_burning" ? 0.6f : name == "8_nearly_gone" ? 0.2f : name == "9_out" ? 0.5f : name == "11_snowed_on" ? 0.7f : 1f;
        static Burn PieceFire(string name, Vector2 xz)
        {
            var b = new Burn(xz);
            void Stick(int n, bool lit) { for (int i = 0; i < n; i++) b.Pieces.Add(new FuelPiece { Kg = 0.5f, Cm = 4f, Water = 0.02f, Lit = lit }); }
            var round = new FuelPiece { Kg = RoundKg, Cm = RoundCm, Water = RoundKg * 0.08f, Lit = true };
            switch (name)
            {
                case "5_round_on_steady": b.Kw = 14f; b.CoalsKg = 0.7f; Stick(0, true); for (int i = 0; i < 4; i++) b.Pieces.Add(new FuelPiece { Kg = 1.2f, Cm = 7f, Water = 0.1f, Lit = true }); break; // a fresh round on a Steady fire of split logs
                case "6_catching": b.Kw = 4f; b.CoalsKg = 0.3f; Stick(2, true); break;          // a round just put on a small fire: lit, hardly burned
                case "7_burning": b.Kw = 14f; b.CoalsKg = 0.7f; Stick(2, true); break;          // burning well, 40% gone
                case "8_nearly_gone": b.Kw = 8f; b.CoalsKg = 0.9f; break;                       // 80% gone: a small black-and-glowing lump
                case "9_out": b.Kw = 0.05f; b.CoalsKg = 0.02f; round.Lit = false; Stick(2, false); break; // gone out half burned: charred, no glow
                case "10_wet": b.Kw = 3f; b.CoalsKg = 0.3f; round.Lit = false; round.Water = RoundKg * 0.5f; Stick(2, true); break; // a wet round on a small fire: steam
                default: b.Kw = 10f; b.CoalsKg = 0.6f; Stick(2, true); break;                  // snow thrown on a burning fire
            }
            b.Pieces.Insert(0, round);
            return b;
        }

        static IEnumerator Sheet()
        {
            float give = Time.realtimeSinceStartup + 120f;
            FireRig r = null;
            while ((r == null || !r.Ready) && Time.realtimeSinceStartup < give) { r = Object.FindAnyObjectByType<FireRig>(); yield return null; }
            if (r == null || !r.Ready) { Debug.Log("FLAMESHEET the scene never got ready"); Done(1); yield break; }
            Time.captureDeltaTime = 1f / 60f;
            var one = r.One; B0 = r.B; var g = one.Valley.Ground; var v = one.Valley; var cam = v.Camera.Cam; var B = r.B;
            one.Clock.Paused = true; r.InputOn = false; r.SceneS = 0f;
            foreach (var f in r.Fires) f.V.gameObject.SetActive(false);
            // the flattest spot 25-45 m from the scene's fire (its light must not reach it; a drift behind hides the flame)
            var fire0 = r.FirePos(r.Fires[0]); var at = fire0 + new Vector3(0f, 0f, 30f); float best = float.MaxValue;
            for (float rad = 25f; rad <= 45f; rad += 5f) for (float ang = 0f; ang < 360f; ang += 20f)
            {
                var o = fire0 + Quaternion.Euler(0f, ang, 0f) * Vector3.forward * rad; float lo = float.MaxValue, hi = float.MinValue;
                if (o.x < g.Origin.x + 15f || o.x > g.Origin.x + g.SizeX - 15f || o.z < g.Origin.y + 20f || o.z > g.Origin.y + g.SizeZ - 15f) continue; // on the drawn ground, with room for the 10 m view
                for (float x = -3f; x <= 3f; x += 1f) for (float z = -11f; z <= 3f; z += 1f) { float h = g.SurfaceHeight(o.x + x, o.z + z); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); }
                if (hi - lo < best) { best = hi - lo; at = o; }
            }
            at.y = g.SurfaceHeight(at.x, at.z); var xz = new Vector2(at.x, at.z);
            v.Player.Place(at + new Vector3(0f, 0f, -40f), 0f);
            Debug.Log($"FLAMESHEET spot {at}, bump {best:0.00} m; the grid {g.Origin} + {g.SizeX:0} x {g.SizeZ:0} m, the scene fire {fire0}");
            // a view with nothing (a post, the tree) between the 10 m camera and the fire
            var yaw = Quaternion.identity;
            for (int a = 0; a < 12; a++) { var q = Quaternion.Euler(0f, a * 30f, 0f); if (!Physics.Linecast(at + q * new Vector3(0f, 1.7f, -10f), at + Vector3.up * 0.5f)) { yaw = q; break; } }
            var root = new GameObject("Flame sheet").transform;
            var views = new FireView[Sizes.Length]; var fires = new Burn[Sizes.Length];
            for (int k = 0; k < Sizes.Length; k++) { views[k] = FireView.Make(root, r.Settings, Sizes[k]); fires[k] = Sizes == PieceSet ? PieceFire(Sizes[k], xz) : Fire(Sizes[k], xz); views[k].Source = fires[k]; views[k].gameObject.SetActive(false); }
            FireView.Eye = cam; v.Camera.enabled = false;
            if (clip) { foreach (var x in views) Object.Destroy(x.gameObject); yield return Clip(r, one, cam, at, xz, yaw, root); v.Camera.enabled = true; yield break; }
            if (nightSet) { yield return Night(r, one, cam, at, views, fires); v.Camera.enabled = true; yield break; }
            if (pileSet) { foreach (var x in views) x.gameObject.SetActive(false); yield return Pile(r, one, cam, at, root); v.Camera.enabled = true; yield break; }
            if (teepeeSet) { foreach (var x in views) x.gameObject.SetActive(false); yield return Teepee(r, one, cam, at, root); v.Camera.enabled = true; yield break; }
            float day = DayClock.DayS(one.DaySettings.clock), night = DayClock.NightS(one.DaySettings.clock);
            var sw = new System.Diagnostics.Stopwatch(); long bytes = 0; int calls = 0, timed = 0;
            foreach (var (when, T, kind) in new[] { ("day", day * 0.5f, WeatherKind.Calm), ("night", day + night * 0.5f, WeatherKind.Calm), ("blizzard", day * 0.5f, WeatherKind.Blizzard) })
            {
                one.Snow.SetWeatherNow(kind); one.Clock.Set(T);
                for (int k = 0; k < Sizes.Length; k++)
                {
                    views[k].gameObject.SetActive(true);
                    var fw = new FireWeather(one.Snow.Weather.WindMs, 0.3f);
                    if (Sizes[k].Contains("by_rule") && when == "day") ByRule(Sizes[k], fires[k], views[k], B, fw, at, one);
                    for (int f = 0; f < 150; f++)   // 2.5 s: the smoke and sparks fill in
                    {
                        var b = fires[k]; float kw = b.Kw, coals = b.CoalsKg; b.Step(B, 1e-4f, fw); b.Kw = kw; b.CoalsKg = coals; // the rules' size, smoke and steam; held still
                        float wet = 0f, kg = b.WoodKg; foreach (var p in b.Pieces) wet += p.Wet * p.Kg; wet = kg > 0f ? wet / kg : 0f;
                        var look = b.Looks(B);
                        long a0 = System.GC.GetAllocatedBytesForCurrentThread(); sw.Start();
                        views[k].Show(look, b.Kw, b.Pieces.Count, wet, kg, at, one.Snow.WindToward, b.WindAtFire, Time.deltaTime, b.LitCount, b.Fading, b.WaterKg);
                        sw.Stop();
                        if (f == 0 && Sizes == PieceSet && !Sizes[k].Contains("by_rule")) { var p0 = b.Pieces[0]; float sh = Share(Sizes[k]); p0.Water *= sh; p0.Kg = RoundKg * sh; b.Pieces[0] = p0; } // first seen whole, then burned down
                        if (f == 100 && Sizes[k] == "11_snowed_on") b.SnowOnKg += 3f;   // a shovel of snow: the burst shows in the 50 frames left
                        timed++; if (f > 10) { bytes += System.GC.GetAllocatedBytesForCurrentThread() - a0; calls++; }
                        yield return null;
                    }
                    Shot($"{Sizes[k]}_{when}_03m", at + yaw * new Vector3(0f, 1.6f, -3f), at + new Vector3(0f, 0.55f, 0f), cam);
                    Shot($"{Sizes[k]}_{when}_10m", at + yaw * new Vector3(0f, 1.7f, -10f), at + new Vector3(0f, 0.7f, 0f), cam);
                    Debug.Log($"FLAMESHEET {Sizes[k]} {when}: {fires[k].Size}, {fires[k].Kw:0.0} kW, flame {fires[k].Looks(B).FlameM:0.00} m, wind at the fire {fires[k].WindAtFire:0.0} m/s");
                    { int on = 0; float hi = 0f; foreach (Transform c in views[k].transform) if (c.name == "Tongue" && c.gameObject.activeSelf) { on++; hi = Mathf.Max(hi, c.localScale.y); }
                      Debug.Log($"FLAMESHEET {Sizes[k]} {when}: tongues {on}, tallest quad {hi:0.00} m, lit {fires[k].LitCount}"); }
                    views[k].gameObject.SetActive(false);
                }
            }
            Debug.Log($"FLAMESHEET cost: FireView.Show {sw.Elapsed.TotalMilliseconds / Mathf.Max(1, timed):0.000} ms a call, {bytes / (float)Mathf.Max(1, calls):0} bytes allocated a call after the first 10 frames of each fire ({timed} calls)");
            v.Camera.enabled = true;
        }

        static IEnumerator Clip(FireRig r, OneRig one, Camera cam, Vector3 at, Vector2 xz, Quaternion yaw, Transform root)
        {
            var B = r.B; var fw = new FireWeather(0.8f, 0.3f);
            float night = DayClock.DayS(one.DaySettings.clock) + DayClock.NightS(one.DaySettings.clock) * 0.5f;
            one.Snow.SetWeatherNow(WeatherKind.Calm); one.Clock.Set(night);
            // a dry run of the same fire for its length: lit -> dead (round put on at Steady)
            float Life()
            {
                var t = ClipFire(xz, out _); int m = 3; t.Strike(B, ref m, fw); bool on = false; float s = 0f, emberAt = -1f;
                for (; s < 7200f; s += 0.5f)
                {
                    t.Step(B, 0.5f, fw); t.PoolKg = 0f;
                    if (!on && t.Size >= FireSize.Steady) { t.Add(FuelPiece.Wood(RoundKg, RoundCm, 0.08f)); on = true; }
                    if (s > 20f && t.Size == FireSize.Dead && t.CoalsKg < 0.01f) break;
                    if (on && emberAt < 0f && t.Size <= FireSize.Ember) emberAt = s;
                    if (emberAt >= 0f && s > emberAt + 240f) break;   // 4 min of embers is enough to show it dying
                }
                return s;
            }
            float life = Life(), per = (life - 49.5f) / 720f;   // the first 180 frames (6 s) show the first 49.5 s slowly: the strike (0.05 s a frame) and the growth (0.5)
            Debug.Log($"FLAMESHEET clip: the fire lives {life:0} s of game time; 0.05 then 0.5 s a frame for 6 s, then {per:0.00} s a frame");
            var b = ClipFire(xz, out _); int mt = 3; var lr = b.Strike(B, ref mt, fw); bool roundOn = false;
            var view = FireView.Make(root, r.Settings, "clip"); view.Source = b;
            string dir = stills + "clip/"; System.IO.Directory.CreateDirectory(dir);
            var caps = new System.Text.StringBuilder(); string lastCap = ""; float gameT = 0f;
            Time.captureDeltaTime = 1f / 30f;
            for (int f = 0; f < 900; f++)
            {
                float dtf = f < 90 ? 0.05f : f < 180 ? 0.5f : per; gameT += dtf; b.Step(B, dtf, fw);
                b.PoolKg = 0f;   // the clip's fire stands on bare ground: no snow under it to melt and drown it (the scene's FireRig drains it)
                if (!roundOn && b.Size >= FireSize.Steady) { b.Add(FuelPiece.Wood(RoundKg, RoundCm, 0.08f)); roundOn = true; }
                float wet = 0f, kg = b.WoodKg; foreach (var p in b.Pieces) wet += p.Wet * p.Kg; wet = kg > 0f ? wet / kg : 0f;
                view.Show(b.Looks(B), b.Kw, b.Pieces.Count, wet, kg, at, one.Snow.WindToward, b.WindAtFire, Time.deltaTime, b.LitCount, b.Fading, b.WaterKg);
                yield return null;
                float rk = -1f; bool rl = false; foreach (var p in b.Pieces) if (p.Cm >= 12f) { rk = p.Kg; rl = p.Lit; }
                string cap = $"{b.Size}  {b.Kw:0} kW" + (rk >= 0f ? $"   round {rk:0.0} kg {(rl ? "burning" : "not lit")}" : roundOn ? "   round gone" : "");
                int mm = Mathf.FloorToInt(gameT / 60f);
                if (cap != lastCap || f % 30 == 0) { caps.Append(f).Append("\t").Append(gameT < 120f ? $"+{gameT:0} s   " : $"+{mm} min   ").Append(cap).Append("\n"); lastCap = cap; }
                cam.transform.position = at + yaw * new Vector3(0f, 1.8f, -4.5f); cam.transform.LookAt(at + new Vector3(0f, 0.6f, 0f));
                const int Wd = 1280, Ht = 720;
                var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
                var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
                RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
                System.IO.File.WriteAllBytes(dir + $"f{f:00000}.jpg", tex.EncodeToJPG(88)); Object.DestroyImmediate(tex);
            }
            System.IO.File.WriteAllText(dir + "captions.txt", caps.ToString());
            Debug.Log($"FLAMESHEET clip: strike {lr}, round on {roundOn}, end {b.Size} {b.Kw:0.0} kW");
        }

        // trunk5's rules, run for real (the view watching): a round put on a Steady fire until it is warming (Warm > 0, not lit);
        // a lit round on a fire left to die until the rules put it out (lit -> not lit, wood left)
        static void ByRule(string name, Burn b, FireView v, BurnSettings B, FireWeather fw, Vector3 at, OneRig one)
        {
            var c = ClipFire(b.At, out _); b.Pieces.Clear(); foreach (var p in c.Pieces) b.Add(p); b.Kw = 0f; b.CoalsKg = 0f;
            int mt = 3; b.Strike(B, ref mt, fw);
            float dt = 0.05f;
            void Run(float sec, System.Func<bool> stop) { for (float t = 0f; t < sec; t += dt) { b.Step(B, dt, fw); b.PoolKg = 0f; Show(b, v, at, one, dt); if (stop()) return; } }
            int R() { for (int i = 0; i < b.Pieces.Count; i++) if (b.Pieces[i].Cm >= RoundCm - 0.1f) return i; return -1; }   // pieces leave the list as they burn away
            float full = B.igniteKwPerCm * RoundCm;
            Run(120f, () => b.Kw >= B.thickCatchKw && b.Kw < full * 0.9f);       // a Steady fire, under the round's full need
            b.Add(FuelPiece.Wood(RoundKg, RoundCm, 0.08f));
            if (name.StartsWith("14"))
            {
                dt = 0.5f; Run(1200f, () => b.Pieces[R()].Lit && b.Size >= FireSize.Big);
                Debug.Log($"FLAMESHEET {name}: round lit {b.Pieces[R()].Lit}, fire {b.Size} {b.Kw:0} kW");
            }
            else if (name.StartsWith("12"))
            {
                Run(30f, () => b.Pieces[R()].Warm > 0f || b.Pieces[R()].Lit);                // the first step it warms
                var q = b.Pieces[R()];
                Debug.Log($"FLAMESHEET {name}: round caught {q.Warm:0.00} of 1 (catch time {Burn.CatchS(B, q.Cm, b.Kw):0} burn-s), lit {q.Lit}, fire {b.Size} {b.Kw:0} kW (full need {full:0})");
            }
            else
            {
                dt = 0.5f;
                Run(1200f, () => b.Pieces[R()].Lit);                                          // it catches
                Run(600f, () => b.Pieces[R()].Kg < RoundKg * 0.8f);                           // burns a while
                var keep = b.Pieces[R()]; b.Pieces.Clear(); b.Add(keep); b.Pieces[0] = keep;  // the rest burned away: the round alone
                b.CoalsKg = Mathf.Min(b.CoalsKg, 0.1f);
                Run(3600f, () => !b.Pieces[0].Lit);                                           // the fire cannot keep it: it goes out
                Debug.Log($"FLAMESHEET {name}: round lit {b.Pieces[0].Lit}, warm {b.Pieces[0].Warm:0}, {b.Pieces[0].Kg:0.0} kg left, fire {b.Size} {b.Kw:0.0} kW");
            }
        }
        // -flameSet night (NIGHT-GLOW, measure only): Small / Steady / Big at night from 10, 20, 40 m, calm and snowfall, then calm
        // with a 1 m snow rise across the line 10 m from the fire. Each view is rendered whole and by part (flame = tongues, coals,
        // wood, sparks; light = the firelight alone; smoke = smoke + steam alone) against the same view with no fire; the lift in
        // luminance over that bare view is written to night.csv (px lifted by more than 6 / 255, the peak lift)
        static readonly string[] NightSet = { "2_small", "3_steady", "4_big" };
        static IEnumerator Night(FireRig r, OneRig one, Camera cam, Vector3 at, FireView[] views, Burn[] fires)
        {
            var g = one.Valley.Ground; var B = r.B;
            float T = DayClock.DayS(one.DaySettings.clock) + DayClock.NightS(one.DaySettings.clock) * 0.5f;
            // the direction with the flattest line from 40 m (ground under the eye-to-fire line), clear of posts and the tree
            Quaternion yaw = Quaternion.identity; float bestRise = float.MaxValue;
            for (int a = 0; a < 24; a++)
            {
                var q = Quaternion.Euler(0f, a * 15f, 0f); var e = at + q * new Vector3(0f, 0f, -40f);
                if (e.x < g.Origin.x + 2f || e.x > g.Origin.x + g.SizeX - 2f || e.z < g.Origin.y + 2f || e.z > g.Origin.y + g.SizeZ - 2f) continue;
                var eye = Eye(g, at, q, 40f);
                if (Physics.Linecast(eye, at + Vector3.up * 0.5f)) continue;
                float rise = Rise(g, eye, at + Vector3.up * 0.3f);
                if (rise < bestRise) { bestRise = rise; yaw = q; }
            }
            Debug.Log($"FLAMESHEET night: yaw {yaw.eulerAngles.y:0}, ground over the 40 m line to the fire base+0.3 m: {bestRise:0.00} m (below 0 = clear)");
            var csv = new System.Text.StringBuilder("shot,part,px_lifted,peak_lift,mean_lift_in_lifted\n");
            int ridgeAt = 0;
            float Tday = DayClock.DayS(one.DaySettings.clock) * 0.5f;
            foreach (var (when, kind, ridge) in new[] { ("day", WeatherKind.Calm, false), ("calm", WeatherKind.Calm, false), ("snowfall", WeatherKind.Snowfall, false), ("rise", WeatherKind.Calm, true) })
            {
                one.Snow.SetWeatherNow(kind); one.Clock.Set(when == "day" ? Tday : T);
                if (ridge && ridgeAt == 0) { ridgeAt = 1; Ridge(g, at, yaw, 10f, 1f); }
                for (int k = 0; k < Sizes.Length; k++)
                {
                    views[k].gameObject.SetActive(true);
                    var fw = new FireWeather(one.Snow.Weather.WindMs, 0.3f);
                    for (int f = 0; f < 240; f++)   // 4 s: the smoke column fills in
                    {
                        var b = fires[k]; float kw = b.Kw, coals = b.CoalsKg; b.Step(B, 1e-4f, fw); b.Kw = kw; b.CoalsKg = coals;
                        Show(b, views[k], at, one, Time.deltaTime);
                        yield return null;
                    }
                    foreach (float d in ridge ? new[] { 20f, 40f } : when == "day" ? new[] { 10f } : new[] { 10f, 20f, 40f })
                    {
                        var eye = Eye(g, at, yaw, d); cam.transform.position = eye; cam.transform.LookAt(at + new Vector3(0f, 0.8f, 0f));
                        Show(fires[k], views[k], at, one, 0f);   // the fire faces and sizes itself for this eye (the warm-up ran with the camera elsewhere)
                        string name = $"{Sizes[k]}_{when}_{d:00}m";
                        Parts(views[k], "none"); var bare = Grab(cam);
                        foreach (var part in new[] { "all", "flame", "glow", "light", "smoke" })
                        {
                            Parts(views[k], part); var px = Grab(cam);
                            int n = 0; float peak = 0f, sum = 0f;
                            for (int i = 0; i < px.Length; i++) { float l = Y(px[i]) - Y(bare[i]); if (l > 6f) { n++; sum += l; } peak = Mathf.Max(peak, l); }
                            csv.Append($"{name},{part},{n},{peak:0},{(n > 0 ? sum / n : 0f):0.0}\n");
                            if (part == "all") Save(px, name);
                        }
                        Parts(views[k], "all");
                        { var fc = RenderSettings.fogColor; Debug.Log($"FLAMESHEET night {name}: air lum {0.2126f * fc.r + 0.7152f * fc.g + 0.0722f * fc.b:0.000}, fog {RenderSettings.fogStartDistance:0}-{RenderSettings.fogEndDistance:0} m"); }
                        Debug.Log($"FLAMESHEET night {name}: eye {eye.y - g.SurfaceHeight(eye.x, eye.z):0.0} m over its ground, rise on the line {Rise(g, eye, at + Vector3.up * 0.3f):0.00} m");
                    }
                    views[k].gameObject.SetActive(false);
                }
            }
            System.IO.File.WriteAllText(stills + "night.csv", csv.ToString());
            Debug.Log("FLAMESHEET night: done");
        }
        static Vector3 Eye(GE.Survival.Core.GroundData g, Vector3 at, Quaternion yaw, float d) { var e = at + yaw * new Vector3(0f, 0f, -d); e.y = g.SurfaceHeight(e.x, e.z) + 1.7f; return e; }
        // the most the ground stands over the straight line from a to b (sampled every 0.25 m, the ends left out)
        static float Rise(GE.Survival.Core.GroundData g, Vector3 a, Vector3 b)
        {
            float most = float.MinValue, len = Vector3.Distance(a, b);
            for (float t = 1f; t < len - 1f; t += 0.25f) { var p = Vector3.Lerp(a, b, t / len); most = Mathf.Max(most, g.SurfaceHeight(p.x, p.z) - p.y); }
            return most;
        }
        // a smooth snow rise h m tall, 10 m wide, 3 m deep, across the line d m from the fire toward the eye
        static void Ridge(GE.Survival.Core.GroundData g, Vector3 at, Quaternion yaw, float d, float h)
        {
            var c = at + yaw * new Vector3(0f, 0f, -d); var along = yaw * Vector3.forward; var side = yaw * Vector3.right;
            int i0 = int.MaxValue, j0 = int.MaxValue, i1 = int.MinValue, j1 = int.MinValue;
            for (int j = 0; j < g.Nz; j++) for (int i = 0; i < g.Nx; i++)
            {
                var p = new Vector3(g.Origin.x + i * g.Cell, 0f, g.Origin.y + j * g.Cell) - c; p.y = 0f;
                float u = Vector3.Dot(p, along), w = Vector3.Dot(p, side);
                if (Mathf.Abs(u) > 1.5f || Mathf.Abs(w) > 5f) continue;
                float k = Mathf.Cos(u / 1.5f * Mathf.PI * 0.5f); k *= k; float edge = Mathf.Clamp01((5f - Mathf.Abs(w)) / 1f);
                g.AddSnowQuiet(i, j, h * k * edge);
                i0 = Mathf.Min(i0, i); j0 = Mathf.Min(j0, j); i1 = Mathf.Max(i1, i); j1 = Mathf.Max(j1, j);
            }
            if (i1 >= i0) g.MarkSnowChanged(i0, j0, i1, j1);
            Debug.Log($"FLAMESHEET night: a {h:0.0} m snow rise at {c}, points {i0}..{i1} x {j0}..{j1}");
        }
        static void Parts(FireView v, string part)
        {
            foreach (var rd in v.GetComponentsInChildren<Renderer>(true))
            {
                bool smoke = rd.name.Contains("Smoke") || rd.name.Contains("Steam"), glow = rd.name == "Glow";
                rd.enabled = part == "all" || (part == "smoke" && smoke) || (part == "glow" && glow) || (part == "flame" && !smoke && !glow);
            }
            if (v.Lamp) v.Lamp.enabled = (part == "all" || part == "light") && v.Lamp.intensity > 0.01f;
        }
        static float Y(Color32 c) => 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;
        static Color32[] Grab(Camera cam)
        {
            const int Wd = 960, Ht = 540;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            var px = tex.GetPixels32(); Object.DestroyImmediate(tex); return px;
        }
        static void Save(Color32[] px, string name)
        {
            var tex = new Texture2D(960, 540, TextureFormat.RGB24, false); tex.SetPixels32(px); tex.Apply();
            System.IO.File.WriteAllBytes(stills + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        }

        static void Show(Burn b, FireView v, Vector3 at, OneRig one, float dt)
        {
            float wet = 0f, kg = b.WoodKg; foreach (var p in b.Pieces) wet += p.Wet * p.Kg; wet = kg > 0f ? wet / kg : 0f;
            v.Show(b.Looks(B0), b.Kw, b.Pieces.Count, wet, kg, at, windOv >= 0f ? windDirOv : one.Snow.WindToward, windOv >= 0f ? windOv : b.WindAtFire, dt, b.LitCount, b.Fading, b.WaterKg);
        }
        static BurnSettings B0; static bool teepeeSet;
        static float windOv = -1f; static Vector2 windDirOv;   // the wind the view is shown (stills at set winds; -1 = the fire's own)

        // -flameSet teepee (director 12-12, reference teepee_bonfire_in_snow): a small fire in 55 cm of snow, then sticks put on
        // one a second (twig, branch, log, branch) to 30; stills at 5/10/20/30 by dusk, licks on a piece just put on (0.1/0.4/0.8 s),
        // then burned on until the snow under it is gone: the pit by day and dusk, close and from 6 m. Logs pile, flame, draw, pit
        static IEnumerator Teepee(FireRig r, OneRig one, Camera cam, Vector3 at, Transform root)
        {
            var B = r.B; var set = r.Settings; one.Snow.SetWeatherNow(WeatherKind.Calm); var fw = new FireWeather(1f, 0.5f);
            var dc = one.DaySettings.clock; float Tday = DayClock.DayS(dc) * 0.5f, Tdusk = DayClock.DayS(dc) + 45f;
            var field = one.Snow.Field; var D = field.Data; var gsn = new GridFireSnow(field);
            { D.Nearest(at.x, at.z, out int ci, out int cj); int rr = Mathf.CeilToInt(8f / D.Cell);
              for (int j = cj - rr; j <= cj + rr; j++) for (int i = ci - rr; i <= ci + rr; i++)
              { if (i < 0 || j < 0 || i >= D.Nx || j >= D.Nz) continue; float dx = D.Origin.x + i * D.Cell - at.x, dz = D.Origin.y + j * D.Cell - at.z, d = Mathf.Sqrt(dx * dx + dz * dz);
                if (d < 8f) D.AddSnow(i, j, 0.55f * Mathf.SmoothStep(0f, 1f, (8f - d) / 2f)); }
              field.WriteAll(); }
            var yaw = Quaternion.identity;
            for (int a = 0; a < 24; a++) { var q = Quaternion.Euler(0f, a * 15f, 0f); if (!Physics.Linecast(at + q * new Vector3(2.5f, 1.7f, -5.5f), at + Vector3.up * 0.5f) && !Physics.Linecast(at + q * new Vector3(1.6f, 1.5f, -2.4f), at + Vector3.up * 0.5f)) { yaw = q; break; } }
            Vector3 S0() => new Vector3(at.x, one.Valley.Ground.SurfaceHeight(at.x, at.z), at.z);   // on the snow, as the game puts a fire (FireRig.FirePos): it sinks as it melts
            var v = FireView.Make(root, set, "teepee"); var b = new Burn(new Vector2(at.x, at.z), false); v.Source = b;
            var csv = new System.Text.StringBuilder("stage,pieces,lit,kw,size,pile_radius_m,pile_top_m,lit_top_m,lit_kg,draw,flame_h_m,snow_under_m,snow_0_5m,snow_1m,snow_1_5m\n");
            float Depth(float d) => field.DepthAt(at.x + d, at.z);
            void Step(float sec) { for (float t = 0f; t < sec; t += 0.5f) { b.Step(B, 0.5f, fw, gsn); b.PoolKg = 0f; } }
            void Log(string stage)
            {
                var pv = v.Pile; float H = FireView.FlameHeight(b.Size, b.Kw, b.LitCount);
                Debug.Log($"FLAMESHEET teepee {stage}: surface {S0().y - at.y:0.00} m over the ground; {b.Pieces.Count} pieces ({b.LitCount} lit), {b.Size} {b.Kw:0.0} kW; pile r {pv.PileRadius:0.00} top {pv.PileTop:0.00}, lit top {pv.LitTop:0.00} m, lit {pv.LitKg:0.0} kg, draw {v.Draw:0.00}; snow under {Depth(0f):0.00} m, at 0.5/1/1.5 m {Depth(0.5f):0.00}/{Depth(1f):0.00}/{Depth(1.5f):0.00}");
                csv.Append($"{stage},{b.Pieces.Count},{b.LitCount},{b.Kw:0.0},{b.Size},{pv.PileRadius:0.00},{pv.PileTop:0.00},{pv.LitTop:0.00},{pv.LitKg:0.0},{v.Draw:0.00},{H:0.00},{Depth(0f):0.00},{Depth(0.5f):0.00},{Depth(1f):0.00},{Depth(1.5f):0.00}" + "\n");
            }
            IEnumerator Shoot(string name, float T, bool far) { yield return ShootAt(name, T, far ? 1 : 0); }
            // PILE-2 views: 0 close, 1 from 6 m, 2 the player's camera at 3 m (eye 1.7 m up), 3 the player looking 70 deg down from 3 m
            IEnumerator ShootAt(string name, float T, int view)
            {
                one.Clock.Set(T);
                var off = view == 1 ? new Vector3(2.5f, 1.9f, -5.5f) : view == 2 ? new Vector3(0f, 1.7f, -3f) : view == 3 ? new Vector3(0f, 3f * Mathf.Sin(70f * Mathf.Deg2Rad), -3f * Mathf.Cos(70f * Mathf.Deg2Rad)) : new Vector3(1.6f, 1.6f, -2.4f);
                var eye = S0() + yaw * off; var look = S0() + Vector3.up * (view == 3 ? 0.2f : view == 2 ? 0.7f : 0.5f);
                cam.transform.position = eye; cam.transform.LookAt(look);
                for (int f = 0; f < 4; f++) { Show(b, v, S0(), one, 1f / 60f); yield return null; }
                Show(b, v, S0(), one, 0f); Shot(name, eye, look, cam);
            }
            // the same, with the shown views supplied by the caller each frame (FLAME-3 oil stills)
            IEnumerator ShootAtKeep(string name, float T, int view, System.Action showAll)
            {
                one.Clock.Set(T);
                var off = view == 2 ? new Vector3(0f, 1.7f, -3f) : new Vector3(1.6f, 1.6f, -2.4f);
                var eye = S0() + yaw * off; var look = S0() + Vector3.up * 0.7f;
                cam.transform.position = eye; cam.transform.LookAt(look);
                for (int f = 0; f < 4; f++) { showAll(); yield return null; }
                showAll(); Shot(name, eye, look, cam);
            }
            float Surf(Vector3 p) => one.Valley.Ground.SurfaceHeight(p.x, p.z);
            for (int k = 0; k < 6; k++) b.Add(FuelPiece.Wood(set.twig.x, set.twig.y, set.deadWet));
            for (int k = 0; k < 2; k++) b.Add(FuelPiece.Wood(set.branch.x, set.branch.y, set.deadWet));
            { int m = 3; b.Strike(B, ref m, fw); } Step(20f); Show(b, v, S0(), one, 0f); yield return null;
            Log("start_8"); yield return Shoot("teepee_08_start_dusk", Tdusk, false);
            FuelPiece Next(int i) { int k = i % 4; return k == 0 ? FuelPiece.Wood(set.twig.x, set.twig.y, set.deadWet) : k == 2 ? FuelPiece.Wood(set.log.x, set.log.y, set.deadWet) : FuelPiece.Wood(set.branch.x, set.branch.y, set.deadWet); }
            for (int i = 8; i < 30; i++)
            {
                b.Add(Next(i)); Show(b, v, S0(), one, 0f); yield return null;
                if (i == 12)
                {
                    // a lick on the piece just put on: stills by its age (real time: the view's licks run on Time.time)
                    one.Clock.Set(Tdusk); var eye = S0() + yaw * new Vector3(1.6f, 1.6f, -2.4f); var look = S0() + Vector3.up * 0.5f; cam.transform.position = eye; cam.transform.LookAt(look);
                    float t0 = Time.time;
                    foreach (float age in new[] { 0.1f, 0.4f, 0.8f })
                    { while (Time.time - t0 < age) { Show(b, v, S0(), one, 1f / 60f); yield return null; } Show(b, v, S0(), one, 0f); Shot($"teepee_13_lick_{age:0.0}s_dusk", eye, look, cam); }
                }
                Step(1f); Show(b, v, S0(), one, 0f); yield return null;
                if (i + 1 == 10 || i + 1 == 20 || i + 1 == 30) { Log($"fed_{i + 1}"); yield return Shoot($"teepee_{i + 1:00}_fed_dusk", Tdusk, false); }
            }
            yield return Shoot("teepee_30_fed_dusk_6m", Tdusk, true); yield return Shoot("teepee_30_fed_day", Tday, false);
            // PILE-2: the 30 pile before (PILE-1 look: spikes, wide light, pale wood) and after, same fire, day and dusk, four views
            foreach (int ph in new[] { 1, 2, 3 })   // 1 PILE-1 look, 2 card body, 3 FlameBody shader (tutorial 2)
            {
                bool p2 = ph > 1; FireView.OneBody = p2; FireView.TightGlow = p2; FireView.BodyShader = ph == 3; FirePieces.Bark = p2 ? 0.45f : 1f; FirePieces.StickGlow = p2 ? 0.35f : 1f; string tag = "p" + ph;
                foreach (var (T, tn) in new[] { (Tdusk, "dusk"), (Tday, "day") })
                { yield return ShootAt($"teepee_30_{tag}_{tn}_close", T, 0); yield return ShootAt($"teepee_30_{tag}_{tn}_6m", T, 1); yield return ShootAt($"teepee_30_{tag}_{tn}_player3m", T, 2); yield return ShootAt($"teepee_30_{tag}_{tn}_down70", T, 3); }
            }
            // FLAME-5: alpha and motion are judged moving: 4 s at 30 fps of game time (calm, then 8 m/s from the side), close at dusk;
            // frames in motion/<take>/, made into an mp4 outside git
            foreach (var (ms, take) in new[] { (0f, "calm"), (8f, "wind8") })
            {
                windOv = ms; windDirOv = new Vector2((yaw * Vector3.right).x, (yaw * Vector3.right).z);
                one.Clock.Set(Tdusk); var meye = S0() + yaw * new Vector3(1.6f, 1.6f, -2.4f); var mlook = S0() + Vector3.up * 0.6f;
                string md = "motion/" + take + "/"; System.IO.Directory.CreateDirectory(stills + md);
                Time.captureDeltaTime = 1f / 30f;
                for (int f = 0; f < 150; f++) { Show(b, v, S0(), one, 1f / 30f); yield return null; if (f >= 30) Shot($"{md}m{f - 30:000}", meye, mlook, cam); }
                Time.captureDeltaTime = 0f;
            }
            windOv = -1f;
            // WIND (director 12-12): 0, 3, 8 m/s at the fire, across the view (from the side) and along it (blowing away from the eye)
            foreach (float ms in new[] { 0f, 3f, 8f })
                foreach (var (dir, dn) in new[] { (yaw * Vector3.right, "side"), (yaw * Vector3.forward, "along") })
                {
                    windOv = ms; windDirOv = new Vector2(dir.x, dir.z);
                    yield return ShootAt($"teepee_30_wind{ms:0}_{dn}_dusk", Tdusk, 2);
                    { var tq = v.transform.Find("Tongue"); if (tq) Debug.Log($"FLAMESHEET wind {ms} {dn}: body card at {tq.position - S0()} scale {tq.localScale} up {tq.up} active {tq.gameObject.activeSelf}"); }
                }
            windOv = -1f;
            // FLAME-3 OIL: a flare of oil on the fire (the fire's look with soot, a 2 m flame), and a burning trail of 6 oil patches on the
            // snow 2.5 m to the side (each patch as the rig shows it: a weak, smoky, steaming flame of ~5 kW, pool radius 0.3 m)
            { var lk = b.Looks(B0); lk.Soot = 1f; lk.Smoke = 1f; lk.FlameM = 2f;
              for (int f = 0; f < 8; f++) { v.Show(lk, 140f, b.Pieces.Count, 0.1f, b.WoodKg, S0(), one.Snow.WindToward, b.WindAtFire, 1f / 60f, b.LitCount); yield return null; }
              yield return ShootAtKeep("teepee_30_oilflare_dusk_player3m", Tdusk, 2, () => v.Show(lk, 140f, b.Pieces.Count, 0.1f, b.WoodKg, S0(), one.Snow.WindToward, b.WindAtFire, 0f, b.LitCount));
              var side = yaw * Vector3.right; var pv = new FireView[6];
              for (int i = 0; i < 6; i++) { pv[i] = FireView.Make(root, r.Settings, "oiltrail" + i); pv[i].PoolRadius = 0.3f; }
              var tl = new Burn.Look { FlameM = B0.flameHPerSqrtKw * Mathf.Sqrt(5f), Smoke = 1f, Steam = 0.6f, Soot = 1f };
              System.Action showTrail = () => { for (int i = 0; i < 6; i++) { var p0 = at + side * 2.5f + yaw * Vector3.forward * (i * 0.5f - 1.25f); p0.y = Surf(p0); pv[i].Show(tl, 5f, 0, 0f, 0f, p0, one.Snow.WindToward, 1f, 1f / 60f); } };
              for (int f = 0; f < 30; f++) { showTrail(); v.Show(b.Looks(B0), b.Kw, b.Pieces.Count, 0.1f, b.WoodKg, S0(), one.Snow.WindToward, b.WindAtFire, 1f / 60f, b.LitCount); yield return null; }
              yield return ShootAtKeep("teepee_30_oiltrail_dusk_player3m", Tdusk, 2, () => { showTrail(); v.Show(b.Looks(B0), b.Kw, b.Pieces.Count, 0.1f, b.WoodKg, S0(), one.Snow.WindToward, b.WindAtFire, 1f / 60f, b.LitCount); });
              foreach (var x in pv) Object.Destroy(x.gameObject); yield return null; }
            // THE PIT (director 12-12: the player digs it): the snow dug out 1.6 m across down to the ground (the sheet takes it out the
            // way the shovel does: snow off the grid), the fire on the pit floor
            { var c = new Vector2(at.x, at.z); field.Melt(c.x, c.y, 1.6f, 1f); Show(b, v, S0(), one, 0f); yield return null;   // 1.6 m radius: the 0.5 m snow grid shows no smaller hole
              Log("dug_pit"); yield return ShootAt("teepee_30_dugpit_dusk_close", Tdusk, 0); yield return ShootAt("teepee_30_dugpit_dusk_player3m", Tdusk, 2); yield return ShootAt("teepee_30_dugpit_day_player3m", Tday, 2);
              D.Nearest(at.x, at.z, out int ci, out int cj); int rr = Mathf.CeilToInt(2f / D.Cell);   // the snow back for the run below
              for (int j = cj - rr; j <= cj + rr; j++) for (int i = ci - rr; i <= ci + rr; i++) { float add = 0.7f - field.DepthOf(D.Index(i, j)); if (add > 0f) D.AddSnow(i, j, add); }
              field.WriteAll(); }
            // burned on (no more wood) until the snow under it is gone, or 10 minutes
            float waited = 0f; while (Depth(0f) > 0.02f && waited < 600f) { Step(10f); waited += 10f; }
            Show(b, v, S0(), one, 0f); yield return null; Log($"pit_after_{waited:0}s");
            yield return Shoot("teepee_30_after10min_dusk", Tdusk, false);
            System.IO.File.WriteAllText(stills + "teepee.csv", csv.ToString());
            Object.Destroy(v.gameObject); yield return null;
        }

        // -flameSet pile (PILE-1): 10, 30, 60 pieces fed one by one into a lit fire (twigs, branches, logs, pole rounds, a big round
        // every 10th), by day and night, close and from 6 m, then the 30 pile burned 5 more minutes (it settles). Logs the pile's
        // extent, the fire, FireView.Show's cost and pieces drawn on top of each other (should be none)
        static IEnumerator Pile(FireRig r, OneRig one, Camera cam, Vector3 at, Transform root)
        {
            var B = r.B; var set = r.Settings; one.Snow.SetWeatherNow(WeatherKind.Calm); var fw = new FireWeather(1f, 0.5f);
            float Tday = DayClock.DayS(one.DaySettings.clock) * 0.5f, Tnight = DayClock.DayS(one.DaySettings.clock) + DayClock.NightS(one.DaySettings.clock) * 0.5f;
            FuelPiece PieceN(int i)
            {
                int k = i % 10; float w = set.deadWet;
                return k == 9 ? FuelPiece.Wood(set.round.x, set.round.y, w) : k % 4 == 0 ? FuelPiece.Wood(set.twig.x, set.twig.y, w) : k % 4 == 1 ? FuelPiece.Wood(set.branch.x, set.branch.y, w)
                     : k % 4 == 2 ? FuelPiece.Wood(set.log.x, set.log.y, w) : FuelPiece.Wood(1.06f, 11f, w);
            }
            var csv = new System.Text.StringBuilder("pieces,phase,shown,pile_radius_m,lit_radius_m,pile_top_m,kw,size,show_ms_mean,show_ms_max,overlaps\n");
            // a view with nothing between the eye and the fire (the stand's poles stand round the sheet's spot)
            var yaw = Quaternion.identity;
            for (int a = 0; a < 24; a++) { var q = Quaternion.Euler(0f, a * 15f, 0f); if (!Physics.Linecast(at + q * new Vector3(2.5f, 1.7f, -5.5f), at + Vector3.up * 0.3f) && !Physics.Linecast(at + q * new Vector3(1.6f, 1.5f, -1.9f), at + Vector3.up * 0.3f)) { yaw = q; break; } }
            foreach (int N in new[] { 10, 30, 60 })
            {
                var v = FireView.Make(root, set, "pile" + N); var b = new Burn(new Vector2(at.x, at.z), true); v.Source = b;
                // first the same pieces laid on a fire that is not lit: the pile's shape plain to see
                for (int i = 0; i < N; i++) b.Add(PieceN(i));
                for (int f = 0; f < 3; f++) { Show(b, v, at, one, 1f / 60f); yield return null; }
                { var pv0 = v.Pile; Debug.Log($"FLAMESHEET pile {N:00}_unlit: {b.Pieces.Count} pieces, {pv0.Shown} drawn, pile radius {pv0.PileRadius:0.00} m, top {pv0.PileTop:0.00} m");
                  csv.Append($"{N},unlit,{pv0.Shown},{pv0.PileRadius:0.00},0,{pv0.PileTop:0.00},0,Dead,0,0,0" + "\n");
                  one.Clock.Set(Tday); for (int f = 0; f < 4; f++) yield return null; foreach (var (lab, e) in new[] { ("close", new Vector3(1.6f, 1.5f, -1.9f)), ("top", new Vector3(0.3f, 2.6f, -0.9f)) }) { var eye = at + yaw * e; cam.transform.position = eye; cam.transform.LookAt(at + Vector3.up * 0.2f); Show(b, v, at, one, 0f); Shot($"pile_{N:00}_unlit_day_{lab}", eye, at + Vector3.up * 0.2f, cam); yield return null; } }
                Object.Destroy(v.gameObject); yield return null;
                v = FireView.Make(root, set, "pile" + N); b = new Burn(new Vector2(at.x, at.z), true); v.Source = b;
                for (int k = 0; k < 6; k++) b.Add(FuelPiece.Wood(set.twig.x, set.twig.y, set.deadWet));
                for (int k = 0; k < set.liveLogs; k++) b.Add(FuelPiece.Wood(set.log.x, set.log.y, set.deadWet));   // lit as the live start lights it
                int m = 3; b.Strike(B, ref m, fw); for (int k = 0; k < 60; k++) { b.Step(B, 1f, fw); Show(b, v, at, one, 0f); }
                for (int i = 6; i < N; i++) { b.Add(PieceN(i)); for (int k = 0; k < 1; k++) { b.Step(B, 1f, fw); b.PoolKg = 0f; } Show(b, v, at, one, 0f); yield return null; }
                for (int k = 0; k < 20; k++) { b.Step(B, 1f, fw); b.PoolKg = 0f; }
                foreach (var phase in N == 30 ? new[] { "fed", "burned5min" } : new[] { "fed" })
                {
                    if (phase == "burned5min") for (int k = 0; k < 300; k++) { b.Step(B, 1f, fw); b.PoolKg = 0f; Show(b, v, at, one, 0f); }
                    // the cost of FireView.Show (pieces, tongues, glow, smoke) over 120 frames
                    var sw = new System.Diagnostics.Stopwatch(); double sum = 0, worst = 0;
                    for (int f = 0; f < 120; f++) { float kw = b.Kw, co = b.CoalsKg; b.Step(B, 1e-4f, fw); b.Kw = kw; b.CoalsKg = co; sw.Restart(); Show(b, v, at, one, Time.deltaTime); sw.Stop(); double ms = sw.Elapsed.TotalMilliseconds; sum += ms; if (f > 10) worst = System.Math.Max(worst, ms); yield return null; }
                    var pv = v.Pile; int over = 0, shown = pv.Shown;
                    for (int i = 0; i < shown; i++) for (int j = i + 1; j < shown; j++) if (pv.PieceAt(i, out var pi) && pv.PieceAt(j, out var pj) && Vector3.Distance(pi, pj) < 0.03f) over++;
                    string tag = $"{N:00}_{phase}";
                    Debug.Log($"FLAMESHEET pile {tag}: {b.Pieces.Count} pieces in the fire, {shown} drawn, pile radius {pv.PileRadius:0.00} m (lit {pv.LitRadius:0.00}), top {pv.PileTop:0.00} m; fire {b.Size} {b.Kw:0.0} kW; Show {sum / 120:0.000} ms mean, {worst:0.000} ms worst; {over} pieces drawn within 3 cm of another");
                    csv.Append($"{N},{phase},{shown},{pv.PileRadius:0.00},{pv.LitRadius:0.00},{pv.PileTop:0.00},{b.Kw:0.0},{b.Size},{sum / 120:0.000},{worst:0.000},{over}\n");
                    foreach (var (when, T) in new[] { ("day", Tday), ("night", Tnight) })
                    {
                        one.Clock.Set(T); for (int f = 0; f < 4; f++) { Show(b, v, at, one, 1f / 60f); yield return null; } var close = at + yaw * new Vector3(1.6f, 1.5f, -1.9f); var far = at + yaw * new Vector3(2.5f, 1.7f, -5.5f);
                        foreach (var (lab, eye) in new[] { ("close", close), ("6m", far) })
                        {
                            cam.transform.position = eye; cam.transform.LookAt(at + Vector3.up * 0.3f);
                            for (int f = 0; f < 3; f++) { Show(b, v, at, one, 1f / 60f); yield return null; }
                            Show(b, v, at, one, 0f); Shot($"pile_{tag}_{when}_{lab}", eye, at + Vector3.up * 0.3f, cam);
                        }
                        // TOP-1: the player's camera pitched down 70 degrees, 4 m off: the tongues before (edge-on cards) and after
                        foreach (var (vw, pitch, dist) in new[] { ("top70", 70f, 4f), ("top85", 85f, 2.2f) })
                        { var eye = at + Vector3.up * 0.3f + yaw * (Quaternion.Euler(pitch, 0f, 0f) * new Vector3(0f, 0f, -dist));
                          cam.transform.position = eye; cam.transform.LookAt(at + Vector3.up * 0.3f);
                          foreach (var (ba, on) in new[] { ("before", false), ("after", true) })
                          { FireView.SteepFace = on; for (int f = 0; f < 3; f++) { Show(b, v, at, one, 1f / 60f); yield return null; }
                            Show(b, v, at, one, 0f); Shot($"pile_{tag}_{when}_{vw}_{ba}", eye, at + Vector3.up * 0.3f, cam); }
                          FireView.SteepFace = true; }
                    }
                }
                Object.Destroy(v.gameObject); yield return null;
            }
            // FLAME-3 cost: 25 fires of 30 fed pieces in a 5 x 5 grid 5 m apart, the eye at one corner: all of them shown each frame,
            // every fire full (FullNear 99) vs the cheap path past the nearest 4 and no light past the nearest 8
            {
                var cb = new Burn(new Vector2(at.x, at.z), true);
                for (int k = 0; k < 6; k++) cb.Add(FuelPiece.Wood(set.twig.x, set.twig.y, set.deadWet));
                for (int k = 0; k < set.liveLogs; k++) cb.Add(FuelPiece.Wood(set.log.x, set.log.y, set.deadWet));
                int cm = 3; cb.Strike(B, ref cm, fw); for (int k = 0; k < 60; k++) cb.Step(B, 1f, fw);
                for (int i = 6; i < 30; i++) { cb.Add(PieceN(i)); cb.Step(B, 1f, fw); cb.PoolKg = 0f; }
                for (int k = 0; k < 20; k++) { cb.Step(B, 1f, fw); cb.PoolKg = 0f; }
                var views = new FireView[25]; var spots = new Vector3[25];
                for (int i = 0; i < 25; i++) { views[i] = FireView.Make(root, set, "crowd" + i); views[i].Source = cb; spots[i] = at + new Vector3((i % 5) * 5f, 0f, (i / 5) * 5f); }
                one.Clock.Set(Tnight); cam.transform.position = at + new Vector3(-3f, 1.7f, -3f); cam.transform.LookAt(at + new Vector3(10f, 0.3f, 10f));
                foreach (var (lab, full, lights) in new[] { ("all_full", 99, 99), ("near4_lights8", 4, 8) })
                {
                    FireView.FullNear = full; FireView.LightNear = lights;
                    for (int f = 0; f < 6; f++) { for (int i = 0; i < 25; i++) Show(cb, views[i], spots[i], one, 1f / 60f); yield return null; }
                    var sw = new System.Diagnostics.Stopwatch(); double sum = 0, worst = 0;
                    for (int f = 0; f < 120; f++) { sw.Restart(); for (int i = 0; i < 25; i++) Show(cb, views[i], spots[i], one, 1f / 60f); sw.Stop(); double ms = sw.Elapsed.TotalMilliseconds; sum += ms; if (f > 10) worst = System.Math.Max(worst, ms); }
                    int lit = 0; foreach (var vv in views) foreach (var l in vv.GetComponentsInChildren<Light>()) if (l.enabled) lit++;
                    Debug.Log($"FLAMESHEET crowd {lab}: 25 fires x 30 pieces, Show all {sum / 120:0.00} ms a frame mean, {worst:0.00} worst; lights on {lit}");
                    csv.Append($"25x30,{lab},0,0,0,0,{cb.Kw:0.0},{cb.Size},{sum / 120:0.000},{worst:0.000},{lit}" + "\n");
                    for (int f = 0; f < 3; f++) { for (int i = 0; i < 25; i++) Show(cb, views[i], spots[i], one, 1f / 60f); yield return null; }
                    Shot($"crowd_{lab}_night", cam.transform.position, at + new Vector3(10f, 0.3f, 10f), cam);
                }
                FireView.FullNear = 4; FireView.LightNear = 8;
                foreach (var vv in views) Object.Destroy(vv.gameObject); yield return null;
            }
            System.IO.File.WriteAllText(stills + "pile.csv", csv.ToString());
        }

        static void Shot(string name, Vector3 at, Vector3 lookAt, Camera cam)
        {
            cam.transform.position = at; cam.transform.LookAt(lookAt);
            const int Wd = 960, Ht = 540;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(stills + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        }
    }
}
