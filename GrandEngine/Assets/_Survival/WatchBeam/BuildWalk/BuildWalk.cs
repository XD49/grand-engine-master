using System.Collections; using System.Collections.Generic; using System.IO; using System.Linq; using UnityEngine; using UnityEngine.InputSystem; using UnityEngine.InputSystem.LowLevel;
using GE.Survival.One; using GE.Survival.Terrain; using GE.Survival.CrashWatch; using GE.Survival.FireScene; using GE.Survival.Fire; using GE.Survival.WatchGaze;
namespace GE.Survival.WatchBeam
{
    // BUILD-1: the first ten minutes walked inside a BUILD that is not a development build. Compiled only with GE_BUILDWALK, so the game never holds it.
    // Started with: -gewalk <folder for the answers> [-geMinutes 10] [-cwNoon]. His keys go through the Input System (a virtual keyboard); the real ones are off for this run.
    // [-geNames <file>]: does every shader name in this file exist in this build? -geMinutes 0: only that, one still, and out.
    // FORCED: his health and warmth are kept up; a wood piece comes into his hand and goes down by the game's own calls, not by a key; the Watcher is called to him once.
    public sealed class BuildWalk : MonoBehaviour
    {
        static string to; static float minutes = 10f; TerrainOne T; OneRig O; CrashWatchRig R; ColdBody cb; Keyboard kb; Mouse ms; readonly HashSet<Key> down = new HashSet<Key>(); float t0, tBeam; int errs, locks, stills; bool beamShot;
        readonly SortedDictionary<string, int> kinds = new SortedDictionary<string, int>(); readonly SortedDictionary<string, int> bad = new SortedDictionary<string, int>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Begin()
        {
            var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-gewalk"); if (i < 0 || i + 1 >= a.Length || FindAnyObjectByType<BuildWalk>()) return; to = a[i + 1]; Directory.CreateDirectory(to);
            int k = System.Array.IndexOf(a, "-geMinutes"); if (k >= 0) float.TryParse(a[k + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out minutes);
            WoodFireRig.RoofOn = WoodFireRig.FireWordsOn = true; Debug.Log("BUILD WALK: the switches fire.roof and fire.words ON for this walk (it measures both)"); // TRUNK-MERGE-1
            Application.runInBackground = true; var g = new GameObject("build walk"); DontDestroyOnLoad(g); g.AddComponent<BuildWalk>();
        }
        void Awake() => Application.logMessageReceivedThreaded += Heard; // threaded: a missing keyword set is told by the render thread
        void Heard(string m, string st, LogType k) { if (k == LogType.Log || k == LogType.Warning) return; lock (bad) { errs++; var key = $"{k}: {m.Split('\n')[0]} @ {st.Split('\n')[0]}"; bad.TryGetValue(key, out int n); bad[key] = n + 1; } }
        void Say(string s) { s = $"{(O && O.Clock != null ? O.Clock.Face : "--:--")}  {s}"; Debug.Log("BUILDWALK " + s); File.AppendAllText(Path.Combine(to, "facts.txt"), s + "\n"); }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        Vector3 Me => T.Player.transform.position;
        void Hold(Key k, bool on) { if (on) down.Add(k); else down.Remove(k); }
        void Update()
        {
            if (kb == null) return; kb.MakeCurrent(); ms.MakeCurrent(); InputSystem.QueueStateEvent(kb, new KeyboardState(down.ToArray())); InputSystem.QueueStateEvent(ms, new MouseState { position = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f) });
            if (cb) { cb.Health = Mathf.Max(cb.Health, 80f); cb.Warmth = Mathf.Max(cb.Warmth, 60f); }
            var g = GazeRig.I; if (g && g.State == GazeState.Locked && WatchBeamRig.I && WatchBeamRig.I.Strength > 0.9f && !WatchBeamRig.I.UnderRoof) { tBeam += Time.deltaTime; if (tBeam > 2f && !beamShot) { beamShot = true; StartCoroutine(Beam()); } } else tBeam = 0f;
        }
        IEnumerator Wait(float s) { float u = Time.time + s; while (Time.time < u) yield return null; }
        IEnumerator Tap(Key k) { Hold(k, true); yield return null; yield return null; yield return null; Hold(k, false); yield return null; yield return null; yield return null; }
        IEnumerator Still(string n) { yield return new WaitForEndOfFrame(); stills++; ScreenCapture.CaptureScreenshot(Path.Combine(to, n + ".png")); Say($"still {n}: weather {O.Snow.Weather.Kind}, watcher {(GazeRig.I ? GazeRig.I.State.ToString() : "none")}"); yield return null; yield return null; }
        IEnumerator Beam() { yield return Still("beam_on_him"); // then the same light with wood in view: he turns to the nearest wood on the snow (his place and the light stay)
            var wf = FindAnyObjectByType<WoodFireRig>(); var near = wf.W.Pieces.Where(p => p != null && !p.Held).OrderBy(p => Flat(p.Mid - Me).magnitude).FirstOrDefault(); if (near == null) yield break;
            float q = Time.time + 0.7f; while (Time.time < q) { Look(near.Mid, 38f); yield return null; } Say($"the nearest wood lies {Flat(near.Mid - Me).magnitude:0.0} m from him; the light: strength {WatchBeamRig.I.Strength:0.00}, watcher {GazeRig.I.State}"); yield return Wood("in the Watcher's light", "beam_wood"); }
        // ---- the wood, drawn on its own batch layer: one frame held still (time 0), drawn over and over. "before" (layer 0) only where the layer can be changed: a proof compile, never the game ----
        readonly HashSet<Light> dark = new HashSet<Light>(); Color32[] cap;
        void Darken(UnityEngine.Rendering.ScriptableRenderContext c, List<Camera> l) { foreach (var x in dark) if (x) x.enabled = false; }
        // a picture that has come to rest: taken again until two running are the same (at most 60)
        int unrest; IEnumerator Cap(string png = null)
        {
            Color32[] last = null; for (int k = 0; k < 60; k++)
            {
                yield return null; yield return new WaitForEndOfFrame(); var x = ScreenCapture.CaptureScreenshotAsTexture(); cap = x.GetPixels32(); bool same = k > 2 && last != null; if (same) for (int i = 0; i < cap.Length; i++) if (D(cap[i], last[i]) > 0) { same = false; break; }
                last = cap; if ((same || k == 59) && png != null) { File.WriteAllBytes(Path.Combine(to, png + ".png"), x.EncodeToPNG()); stills++; } Destroy(x); foreach (var d in dark) if (d) d.enabled = true; if (same) yield break;
            }
            unrest++;
        }
        static int D(Color32 a, Color32 b) => Mathf.Max(Mathf.Abs(a.r - b.r), Mathf.Abs(a.g - b.g), Mathf.Abs(a.b - b.b));
        static string Differ(Color32[] a, Color32[] b, bool[] only = null) { int n = 0, top = 0, all = 0; for (int i = 0; i < a.Length; i++) { if (only != null && !only[i]) continue; all++; int d = D(a[i], b[i]); if (d > 0) n++; top = Mathf.Max(top, d); } return $"{n} of {all}, at most {top}"; }
        static int Shade(Color32[] with, Color32[] without) { int n = 0; for (int i = 0; i < with.Length; i++) if (without[i].r + without[i].g + without[i].b - with[i].r - with[i].g - with[i].b > 9) n++; return n; }
        static float Mean(Color32[] c, bool[] only) { double s = 0; int n = 0; for (int i = 0; i < c.Length; i++) if (only[i]) { s += (c[i].r + c[i].g + c[i].b) / 3.0; n++; } return n > 0 ? (float)(s / n) : 0f; }
        void View(params UnityEngine.Rendering.BatchCullingViewType[] t) { var dr = FindAnyObjectByType<WoodFireRig>().Draw; ((UnityEngine.Rendering.BatchRendererGroup)typeof(WoodDraw).GetField("brg", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(dr)).SetEnabledViewTypes(t); }
        IEnumerator Wood(string name, string png)
        {
            const UnityEngine.Rendering.BatchCullingViewType C = UnityEngine.Rendering.BatchCullingViewType.Camera, L = UnityEngine.Rendering.BatchCullingViewType.Light;
            var f = typeof(WoodDraw).GetField("BatchLayer"); bool can = !f.IsLiteral; float ts = Time.timeScale; Time.timeScale = 0f; unrest = 0; var hud = FindObjectsByType<Canvas>().Where(c => c.enabled).ToArray(); foreach (var c in hud) c.enabled = false; for (int i = 0; i < 5; i++) yield return null;
            yield return Cap(png); var after = cap; yield return Cap(); var again = cap; Color32[] before = null; if (can) { f.SetValue(null, (byte)0); yield return Cap(png == null ? null : png + "_before"); before = cap; f.SetValue(null, (byte)1); }
            if (can)
            { // some of the picture moves though time stands still (flames, his light's air): 12 pictures of each layer, taken in turn; a pixel counts only when the two layers' ranges do not meet
                int n = after.Length * 3; var lo = new byte[2][]; var hi = new byte[2][]; for (int l = 0; l < 2; l++) { lo[l] = new byte[n]; hi[l] = new byte[n]; for (int i = 0; i < n; i++) lo[l][i] = 255; }
                for (int k = 0; k < 24; k++)
                {
                    int l = (k + k / 2) % 2; f.SetValue(null, (byte)l); for (int i = 0; i < 4; i++) yield return null; yield return new WaitForEndOfFrame(); var x = ScreenCapture.CaptureScreenshotAsTexture(); var c = x.GetPixels32(); Destroy(x);
                    for (int i = 0; i < c.Length; i++) { int j = i * 3; Put(l, j, c[i].r); Put(l, j + 1, c[i].g); Put(l, j + 2, c[i].b); }
                }
                f.SetValue(null, (byte)1); int apart = 0, top = 0, moving = 0; for (int i = 0; i < after.Length; i++) { int g = 0; bool mv = false; for (int j = i * 3; j < i * 3 + 3; j++) { g = Mathf.Max(g, Mathf.Max(lo[0][j] - hi[1][j], lo[1][j] - hi[0][j])); mv |= hi[1][j] - lo[1][j] > 0; } if (g > 0) apart++; if (mv) moving++; top = Mathf.Max(top, g); }
                Say($"WOOD {name}, 12 pictures of each layer in turn: {apart} of {after.Length} pixels lie apart, by at most {top} of 255; {moving} pixels move by themselves in the 12 of layer 1");
                void Put(int l, int j, byte v) { if (v < lo[l][j]) lo[l][j] = v; if (v > hi[l][j]) hi[l][j] = v; }
            }
            View(L); yield return Cap(); var none = cap; View(C, L); var wood = new bool[after.Length]; int px = 0; for (int i = 0; i < wood.Length; i++) if (D(after[i], none[i]) > 2) { wood[i] = true; px++; }
            Say($"WOOD {name}: {wf0()} instances drawn; wood pixels {px}. " + (can ? $"Layer 0 (before) against 1 (after): whole picture {Differ(before, after)}; wood pixels {Differ(before, after, wood)}. " : "") + $"The same twice: {Differ(after, again)}");
            var lights = FindObjectsByType<Light>().Where(l => l.enabled && l.gameObject.activeInHierarchy).ToArray(); UnityEngine.Rendering.RenderPipelineManager.beginContextRendering += Darken;
            foreach (var kind in new[] { "sun or moon", "fire lamps" })
            {
                bool sun = kind[0] == 's'; dark.Clear(); foreach (var l in lights) if ((l.type == LightType.Directional) != sun) dark.Add(l);
                string line = ""; foreach (byte layer in can ? new byte[] { 1, 0, 1, 0 } : new byte[] { 1 }) { if (can) f.SetValue(null, layer); yield return Cap(); var with = cap; View(C); yield return Cap(); var without = cap; View(C, L); line += $" layer {layer}: {Shade(with, without)} pixels darker with the wood's shadow, wood's mean brightness {Mean(with, wood):0.0};"; }
                Say($"WOOD {name}, only the {kind} ({lights.Length - dark.Count} on):{line}");
            }
            dark.Clear(); foreach (var l in lights) dark.Add(l); yield return Cap(); Say($"WOOD {name}, no lamp and no sun: wood's mean brightness {Mean(cap, wood):0.0}"); dark.Clear(); UnityEngine.Rendering.RenderPipelineManager.beginContextRendering -= Darken; foreach (var c in hud) if (c) c.enabled = true; Say($"WOOD {name}: the HUD hidden meanwhile; pictures that never came to rest: {unrest}"); Time.timeScale = ts;
            string wf0() => FindAnyObjectByType<WoodFireRig>().Draw.Instances.ToString();
        }
        // -geWood: FORCED, he is put at three places: where he wakes beside a fire, at the wood pile, and where most trees stand, with a piece laid down there
        IEnumerator WoodPlaces(WoodFireRig wf)
        {
            yield return Wood("by the fire", "wood_1_fire"); yield return Best(R.PileAt); yield return Wood("at the pile", "wood_2_pile");
            var me = new Vector2(R.PileAt.x, R.PileAt.z); var ts = TerrainTrees.TreesNear(T.Gen, me.x, me.y, 300f); int best = -1, n = 0; for (int i = 0; i < ts.Count; i++) { if ((ts[i].Pos - me).magnitude < 60f) continue; int k = ts.Count(q => (q.Pos - ts[i].Pos).magnitude < 25f); if (k > n) { n = k; best = i; } }
            var go = new Vector3(ts[best].Pos.x - 3f, 0f, ts[best].Pos.y - 3f); go.y = T.Gen.Height(go.x, go.z) + 0.6f; T.Player.Teleport(go, 45f); yield return Wait(6f); // the wood under the trees is laid when he is near
            var lie = wf.W.Pieces.Where(p => p != null && !p.Held && Flat(p.Mid - Me).magnitude < 40f).ToList(); var mid = lie.OrderByDescending(p => lie.Count(q => (q.Mid - p.Mid).magnitude < 1.5f)).Select(p => p.Mid).FirstOrDefault();
            Say($"FORCED: put among the trees, {n} trees within 25 m, {lie.Count} pieces of wood lying within 40 m"); if (lie.Count > 0) yield return Best(mid); yield return Wood("in the forest", "wood_3_forest"); Finish(0);
        }
        // put 2.6 m from it on the side where most wood is seen
        IEnumerator Best(Vector3 at)
        {
            int top = -1, side = 0; for (int k = 0; k <= 8; k++)
            {
                int q = k < 8 ? k : side; var o = Quaternion.Euler(0f, q * 45f, 0f) * Vector3.forward * 2.6f; var p = at + o; p.y = Mathf.Max(at.y, T.Gen.Height(p.x, p.z)) + 0.4f; T.Player.Teleport(p, q * 45f + 180f); yield return Wait(1.2f); Look(at, 30f); yield return Wait(1f); if (k == 8) break;
                float ts = Time.timeScale; Time.timeScale = 0f; yield return null; yield return new WaitForEndOfFrame(); var x = ScreenCapture.CaptureScreenshotAsTexture(); var a = x.GetPixels32(); Destroy(x); View(UnityEngine.Rendering.BatchCullingViewType.Light); yield return null; yield return new WaitForEndOfFrame(); x = ScreenCapture.CaptureScreenshotAsTexture(); var b = x.GetPixels32(); Destroy(x);
                View(UnityEngine.Rendering.BatchCullingViewType.Camera, UnityEngine.Rendering.BatchCullingViewType.Light); Time.timeScale = ts; int n = 0; for (int i = 0; i < a.Length; i++) if (D(a[i], b[i]) > 8) n++; if (n > top) { top = n; side = q; }
            }
            Say($"FORCED: put 2.6 m from the wood, side {side} of 8, about {top} pixels of wood seen");
        }
        void Look(Vector3 at, float pitch) { var d = Flat(at - Me); if (d.magnitude > 0.05f && T.Camera) T.Camera.Yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; if (T.Camera) T.Camera.Pitch = pitch; }
        IEnumerator Go(string what, Vector3 goal, float near, float maxS, float pitch = 12f)
        {
            var from = Me; var way = R.WayOnFoot(from, goal); int k = 0, stuck = 0; float a = Time.time, side = -1f, prog = a, walked = 0f; Vector3 pa = from, last = from;
            while (Time.time - a < maxS && Flat(goal - Me).magnitude > near)
            {
                var me = Me; walked += Flat(me - last).magnitude; last = me; var aim = goal; if (way != null) { while (k < way.Count && Flat(way[k] - me).magnitude < 0.4f) k++; if (k < way.Count) aim = way[k]; }
                Look(aim, pitch); Hold(Key.W, true); Hold(Key.LeftShift, Flat(goal - me).magnitude > 4f); Hold(Key.D, Time.time < side);
                if (Time.time - prog > 2.5f) { if (Flat(me - pa).magnitude < 0.3f) { stuck++; side = Time.time + 0.9f; if (way != null && k < way.Count - 1) k++; } prog = Time.time; pa = me; }
                yield return null;
            }
            Hold(Key.W, false); Hold(Key.LeftShift, false); Hold(Key.D, false); yield return Wait(0.4f);
            Say($"walked to {what}: {walked:0} m in {Time.time - a:0} s, {Flat(goal - Me).magnitude:0.0} m from it, stuck {stuck}{(way == null ? ", no way by the route rule: the straight line" : "")}");
        }
        // the crosshair on the hull fire's hottest wood, as a player looks at the fire he feeds; the game counts wood as "on the fire" only near the crosshair
        IEnumerator AimAtFire(WoodFireRig wf, float forS)
        {
            float u = Time.time + forS; while (Time.time < u)
            {
                float top = 0f; Vector3 at = R.HullFireAt; foreach (var p in wf.W.Pieces) if (!p.Held && Flat(p.Mid - R.HullFireAt).magnitude < 2f) for (int i = 0; i < p.S.Length; i++) if (p.S[i].Kw > top) { top = p.S[i].Kw; WoodFire.SegEnds(p, i, out var a, out var b); at = (a + b) * 0.5f; }
                aimed = at;
                var cam = Camera.main ? Camera.main.transform : null; if (cam && T.Camera) { var d = at - cam.position; T.Camera.Yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; T.Camera.Pitch = Mathf.Atan2(-d.y, Flat(d).magnitude) * Mathf.Rad2Deg; }
                yield return null; if (feedAt != null) Parts(wf); if (wf && wf.LastGaps != gapsWas) { gapsWas = wf.LastGaps; if (gapsWas > 0) Say($"  SILENT {wf.LastGapS:0.000} s: he looked at a fire with no words, time {gapsWas}, the longest {wf.LastGapMaxS:0.000} s; the count took {wf.LastSimMs:0.0} ms over {wf.LastSimFrames} frames"); }
            }
        }
        // the fire's words, told whenever they or the fire's parts change: every part the game counts near the hull fire, and which rule keeps it from having words
        Vector3 aimed; int gapsWas; string partsWas = ""; float partsAt; bool F12On;
        void Parts(WoodFireRig wf)
        {
            var cam = T.Camera ? T.Camera.transform : null; if (!cam) return; var L = wf.Last; var sb = new System.Text.StringBuilder(); string key = wf.LastWords + "|" + F12On + "|"; int n = 0;
            foreach (var g in wf.W.Groups)
            {
                if (Flat(g.At - R.HullFireAt).magnitude > 3f) continue; n++; var to = g.At + Vector3.up * 0.15f - cam.position; float old = Vector3.Angle(cam.forward, to), a = WoodFireRig.LastLookOff(g, cam.position, cam.forward), wide = L.lookDeg + (g == wf.LastFire ? L.lookHoldDeg : 0f), d = Flat(g.At - Me).magnitude;
                string no = g.Held ? "in the hands" : d > L.lookM + g.Radius ? "too far" : a > wide ? "not looked at" : "may have words"; key += no + (g == wf.LastFire ? "*" : "") + (g.Burning > 0) + ";";
                sb.Append($" [{g.Kw:0.00} kW, {g.Burning} flaming of {g.Pieces}, {g.WoodKg:0.00} kg, {d:0.0} m from his feet, {to.magnitude:0.00} m from the eye, radius {g.Radius:0.00}, its middle {(g.At - aimed).magnitude:0.00} m from the wood he aims at, {a:0.0} of {wide:0.0} deg from hot wood (from the middle, the old way: {old:0.0}): {no}{(g == wf.LastFire ? ", the one he looks at" : "")}{(WoodFireRig.LastEmbers(g, L) ? ", embers" : "")}]");
            }
            if (key == partsWas && Time.time - partsAt < 20f) return; partsWas = key; partsAt = Time.time;
            Say($"  PARTS words '{wf.LastWords}'{(F12On ? "" : " (F12 off)")}, holds {wf.LastLeftS:0} s, counts {wf.LastCounts}{(wf.LastBusy ? ", counting" : "")}; {n} parts:{sb}");
        }
        IEnumerator F12(bool on) { if (F12On != on) { F12On = on; yield return Tap(Key.F12); } }
        // which materials the game has made by now, and whether their shader runs here
        void Count()
        {
            foreach (var m in Resources.FindObjectsOfTypeAll<Material>()) { if (!m.shader) continue; string s = $"{m.shader.name} [{string.Join(" ", m.enabledKeywords.Select(x => x.name).OrderBy(x => x))}]{(m.enableInstancing ? " instanced" : "")}{(m.shader.isSupported ? "" : " NOT SUPPORTED")}"; kinds.TryGetValue(s, out int n); kinds[s] = Mathf.Max(n, 1); }
        }
        bool oldStick => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-geOldStick") >= 0; // to make the first tester's missing words again
        float[] feedAt; // -geFeedAt 99,3,1.5: the kW the hull fire burns down to before each trip
        float HullKw() { float kw = 0f; var wf = FindAnyObjectByType<WoodFireRig>(); foreach (var p in wf.W.Pieces) if (!p.Held && Flat(p.Mid - R.HullFireAt).magnitude < 2f) foreach (var g in p.S) kw += g.Kw; return kw; } // all the wood at the hull fire, the fed sticks too
        IEnumerator Start()
        {
            t0 = Time.realtimeSinceStartup;
            while (true)
            {
                T = FindAnyObjectByType<TerrainOne>(); O = FindAnyObjectByType<OneRig>(); R = CrashWatchRig.I; if (T && T.Ready && O && O.Ready && R && R.Built && R.CrashLaid && CrashWatchPatrol.I && CrashWatchPatrol.I.Armed) break;
                if (Time.realtimeSinceStartup - t0 > (minutes <= 0f ? 60f : 300f)) { yield return new WaitForEndOfFrame(); ScreenCapture.CaptureScreenshot(Path.Combine(to, "not_up.png")); yield return null; yield return null; File.AppendAllText(Path.Combine(to, "facts.txt"), $"did not come up: land {T && T.Ready}, one {O && O.Ready}, crash {R && R.Built}, patrol {CrashWatchPatrol.I && CrashWatchPatrol.I.Armed}\n"); Finish(2); yield break; }
                yield return null;
            }
            var pat = CrashWatchPatrol.I; cb = FindAnyObjectByType<ColdBody>(); var wf = FindAnyObjectByType<WoodFireRig>();
            foreach (var d in InputSystem.devices.ToArray()) if (d is Keyboard || d is Mouse) InputSystem.DisableDevice(d);
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus; kb = InputSystem.AddDevice<Keyboard>("WalkKeyboard"); ms = InputSystem.AddDevice<Mouse>("WalkMouse");
            Say($"{(Application.isEditor ? "EDITOR" : "BUILD")}, development {Debug.isDebugBuild}, {Screen.width}x{Screen.height}, {SystemInfo.graphicsDeviceName}, quality {QualitySettings.names[QualitySettings.GetQualityLevel()]}, seed {T.Seed}; up after {Time.realtimeSinceStartup - t0:0} s; new body {(Loop.WorldPlayer.I ? "yes" : "NO")}, gaze {(GazeRig.I ? "yes" : "NO")}, beam {(WatchBeamRig.I ? "yes" : "NO")}; day start hour {CrashWatchRig.DayStartHour:0}");
            if (GazeRig.I) GazeRig.I.OnLocked += () => { locks++; Say("the Watcher has locked on him"); };
            float play0 = Time.time; yield return Wait(4f); yield return Still("1_start"); if (System.Environment.GetCommandLineArgs().Contains("-geWood")) { yield return WoodPlaces(wf); yield break; }
            yield return Go("the rifle", pat.RifleAt, 0.7f, 90f, 30f); Look(pat.RifleAt, 35f); yield return Wait(0.5f); yield return Still("2_rifle_lies");
            yield return Tap(Key.F); yield return Wait(1.2f); Say($"F: has the rifle {pat.HasRifle}, the gun is on {pat.Gun && pat.Gun.enabled}, {(pat.Gun ? pat.Gun.InMag : -1)} rounds, body's rifle renderers drawn {pat.BodyRifleDrawn()}"); Look(R.HullBodyAt, 10f); yield return Wait(0.8f); yield return Still("3_rifle_in_hand");
            Loop.GunPlay.LoopGun.GateHold = true; yield return Wait(0.25f); Loop.GunPlay.LoopGun.GateHold = false; yield return Wait(0.5f); Say($"FORCED trigger 0.25 s: {(pat.Gun ? pat.Gun.InMag : -1)} rounds left");
            yield return Go("his place in the hull", R.HullBodyAt, 0.4f, 90f); Look(R.HullFireAt, 25f); yield return Wait(1f); Say($"the hull fire {HullKw():0.0} kW, {R.HullFireWood.Count} pieces"); yield return Still("4_hull_fire"); Count(); RoofMap();
            if (System.Environment.GetCommandLineArgs().Contains("-geMouthFire")) { yield return MouthFire(wf); yield break; }
            if (System.Environment.GetCommandLineArgs().Contains("-geRoofCost")) { yield return RoofCost(wf); yield break; }
            if (System.Environment.GetCommandLineArgs().Contains("-geGround")) { yield return GroundWalk(wf); yield break; }
            if (System.Environment.GetCommandLineArgs().Contains("-geGridRoof")) { yield return GridRoof(wf); yield break; }
            int trip = 0; bool prints = false; var fed = new HashSet<WoodPiece>(); { var ca = System.Environment.GetCommandLineArgs(); int fi = System.Array.IndexOf(ca, "-geFeedAt"); if (fi >= 0) feedAt = ca[fi + 1].Split(',').Select(x => float.Parse(x, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); }
            while (Time.time - play0 < minutes * 60f)
            {
                if (feedAt != null) // stays at the hull fire, looking at it, until it has burnt down to this trip's kW: then new wood is fetched
                {
                    float want = feedAt[Mathf.Min(trip, feedAt.Length - 1)]; yield return Go("the hull fire", R.HullBodyAt, 0.4f, 60f); yield return F12(true); while (HullKw() > want && Time.time - play0 < minutes * 60f) yield return AimAtFire(wf, 0.5f); Say($"the hull fire is down to {HullKw():0.00} kW (waited for {want})"); yield return F12(false);
                }
                trip++; yield return Go("the wood pile", R.PileAt, 1.3f, 60f); Look(R.PileAt, 35f); yield return Wait(0.6f); if (trip == 1) yield return Still("5_wood_pile");
                var piece = R.PileWood.FirstOrDefault(p => p != null && !p.Held && (oldStick || !p.AnyHot && !fed.Contains(p)) && (oldStick || Flat(p.Mid - R.PileAt).magnitude < 3f) && wf.W.Pieces.Contains(p)); if (piece != null) fed.Add(piece); bool took = piece != null && wf.TakeIntoHand(piece); yield return Wait(0.8f); Say($"{(oldStick ? "FORCED the first tester's stick, out of the fire if it lies there" : "new wood")}: {(piece != null ? $"the {piece.Kind}, {piece.Kg:0.000} kg, cold {!piece.AnyHot}" : "none left at the pile")}");
                yield return Go("the rifle's place", pat.RifleAt, 0.8f, 60f); yield return Go("the hull fire", R.HullBodyAt, 0.4f, 60f); yield return F12(true); yield return AimAtFire(wf, 3.5f); // F12 (a real press): the fire's own words show only behind it
                int f0 = wf.Fed; float kw0 = HullKw(), hot = piece != null ? R.HotNear(piece, out _) : -1f; string w0 = wf.LastWords; float l0 = wf.LastLeftS; if (trip == 1) yield return Still("8_before_feeding");
                yield return Tap(Key.Q); yield return null; string said = wf.LastSay; bool laid = took && !wf.Hands.Contains(piece); yield return AimAtFire(wf, 1f);
                Say($"trip {trip}: a piece taken {took}, Q: set down {laid}, the game says '{said}', counts it on a fire {wf.Fed > f0}; the crosshair was {hot:0.00} m from hot wood; the hull fire {kw0:0.0} kW");
                if (laid) { float q = Time.time; while (Time.time - q < 45f && !piece.AnyHot) yield return AimAtFire(wf, 0.2f); float caught = Time.time - q; yield return AimAtFire(wf, 6f); Say($"  after {caught:0} s that piece is hot, {Time.time - q:0} s later: it burns {piece.AnyHot}, in flames {piece.AnyBurning}; the hull fire {HullKw():0.0} kW; its words '{w0}' ({l0:0} s left) before, '{wf.LastWords}' ({wf.LastLeftS:0} s left) now, dawn in {wf.LastToDawnS:0} s"); if (trip == 1) yield return Still("9_fed"); }
                yield return F12(false); if (feedAt != null && prints) continue;
                yield return Go("where he woke, in the open", R.SpawnAt, 1f, 90f, 40f); if (!prints) { prints = true; Look(R.HullBodyAt, 45f); yield return Wait(1f); yield return Still("6_footprints"); // back along the way he came
                    if (GazeRig.I) { bool called = GazeRig.I.Call(Me); Say($"FORCED: the Watcher called to him by the game's own call: {called}"); float q = Time.time + 90f; while (Time.time < q && !beamShot) yield return null; Say($"its light is on him: {beamShot}, state {GazeRig.I.State}"); yield return Wait(1f); } }
                Look(R.HullBodyAt, 5f); float stand = Time.time + 20f; while (Time.time < stand) yield return null; Count();
            }
            Look(R.HullBodyAt, 5f); yield return Wait(1f); yield return Still("7_end"); Count(); yield return Wait(1f);
            Say($"{(Time.time - play0) / 60f:0.0} min played, {trip} trips, locked {locks} times; machines come {pat.Spawned}"); Finish(0);
        }
        // ---- ROOF-1 (director 12-26): where the hull keeps the falling snow off, 25 cm a letter, by the fire's own rule; and a fire laid across the edge ----
        Vector3 mouthAt, mouthIn; bool mouthFound;
        Vector3 On(Vector3 p) { float y = T.Gen.Height(p.x, p.z); if (Physics.Raycast(new Vector3(p.x, y + 1f, p.z), Vector3.down, out var h, 1.3f, ~0, QueryTriggerInteraction.Ignore) && h.point.y > y && h.normal.y > 0.7f) y = h.point.y; return new Vector3(p.x, y, p.z); }
        void RoofMap()
        {
            var roof = new SnowOverhead(O.Valley.Player ? O.Valley.Player.transform : null); var way = R.WayOnFoot(R.SpawnAt, R.HullBodyAt); var was = Vector3.zero; bool open = false;
            if (way != null) for (int k = 1; k < way.Count; k++) { float d = Vector3.Distance(way[k - 1], way[k]); for (float s = 0f; s < d; s += 0.05f) { var p = Vector3.Lerp(way[k - 1], way[k], s / Mathf.Max(d, 1e-4f)); bool under = roof.At(On(p) + Vector3.up * 0.1f); if (under && open) { mouthAt = On(p); mouthIn = Flat(p - was).normalized; mouthFound = true; } open = !under; if (!under) was = p; } }
            var sb = new System.Text.StringBuilder(Inv($"the snow's roof round the hull fire, 25 cm a letter, north up: # something solid within 20 m overhead, . open sky, F the fire, B his place, M the mouth on his way in\n")); const int N = 28; int n = 0;
            for (int j = N; j >= -N; j--)
            {
                for (int i = -N; i <= N; i++)
                {
                    var p = On(R.HullFireAt + new Vector3(i * 0.25f, 0f, j * 0.25f)); bool Near(Vector3 q) => Mathf.Abs(q.x - p.x) <= 0.125f && Mathf.Abs(q.z - p.z) <= 0.125f; bool u = roof.At(p + Vector3.up * 0.1f); if (u) n++;
                    sb.Append(Near(R.HullFireAt) ? 'F' : Near(R.HullBodyAt) ? 'B' : mouthFound && Near(mouthAt) ? 'M' : u ? '#' : '.');
                }
                sb.Append('\n');
            }
            string Over(Vector3 p) { var names = Physics.RaycastAll(On(p) + Vector3.up * 0.1f, Vector3.up, 20f, ~0, QueryTriggerInteraction.Ignore).OrderBy(h => h.distance).Select(h => Inv($"{h.collider.name} {h.distance + 0.1f:0.0} m up")).ToArray(); return names.Length == 0 ? "nothing" : string.Join(", ", names); }
            sb.Append($"under: {n} of {(2 * N + 1) * (2 * N + 1)}; over the fire: {Over(R.HullFireAt)}; {(mouthFound ? Inv($"the mouth is {Flat(mouthAt - R.HullFireAt).magnitude:0.0} m from the fire; over it: {Over(mouthAt)}") : "no mouth found on his way in")}\n");
            const int C = 2000; var sw = System.Diagnostics.Stopwatch.StartNew(); for (int i = 0; i < C; i++) roof.At(R.HullFireAt + new Vector3(0.25f * (i % 50), 0.1f, 0.25f * (40 + i / 50))); double ray = sw.Elapsed.TotalMilliseconds * 1000.0 / C; sw.Restart(); for (int i = 0; i < C; i++) roof.At(R.HullFireAt); sb.Append(Inv($"cost: {ray:0.00} us for a new square, {sw.Elapsed.TotalMilliseconds * 1000.0 / C:0.00} us for a kept one\n"));
            File.WriteAllText(Path.Combine(to, "hullroof.txt"), sb.ToString()); Say($"the roof map is written; the mouth found: {mouthFound}");
        }
        // two lit branches as the hull's own, their middles on the edge, laid 10 s into the blizzard; he stands in his place. FORCED: no player lays this
        IEnumerator MouthFire(WoodFireRig wf)
        {
            if (!mouthFound) { Say("no mouth: nothing laid"); Finish(3); yield break; }
            float t1 = Time.time; while (O.Snow.Weather.Kind != GE.Survival.Snow.WeatherKind.Blizzard && Time.time - t1 < 600f) yield return null; yield return Wait(10f);
            hfAt = mouthAt; hfLast.Clear(); hfWas.Clear();
            LayTwo(wf, mouthAt, mouthIn);
            Say("FORCED: two lit branches laid across the hull's edge"); yield return Wait(3f); Look(mouthAt, 25f); yield return Wait(1f); yield return Still("m1_mouth_fire"); Say($"the mouth fire: {SnowHeat(wf, mouthAt)}");
            float q = Time.time, last = q; while (Time.time - q < 700f && Time.time - last < 40f) { foreach (var g in wf.W.Groups) if (!g.Held && g.Burning > 0 && Flat(g.At - mouthAt).magnitude < 2f) last = Time.time; yield return null; }
            Say(Inv($"the mouth fire flamed {last - q + 4f:0} s")); Finish(0);
        }
        // the fire at this place: the heat the snow takes from it, and would take with no roof, part by part; and its count with the roof and without it, from the same moment
        string SnowHeat(WoodFireRig wf, Vector3 at)
        {
            if (!hfRig) hfRig = wf; float now = 0f, open = 0f; var sb = new System.Text.StringBuilder(); WoodGroup b = null; foreach (var g in wf.W.Groups) if (!g.Held && Flat(g.At - at).magnitude < 2f && (b == null || g.Kw > b.Kw)) b = g;
            foreach (var p in wf.W.Pieces) { if (p.Held || Flat(p.Mid - at).magnitude > 2f) continue; sb.Append(Inv($" #{p.Id}")); for (int i = 0; i < p.S.Length; i++) { float x = HfSnowKw(p, i), y = HfSnowKw(p, i, true); now += x; open += y; sb.Append(Inv($" {x:0.000}/{y:0.000}")); } }
            if (b == null) return "no fire there"; float with = wf.LastWhole(b, wf.LastWindAt(b), wf.LastDawnInS()).T; var bare = wf.LastStart(b, wf.LastWindAt(b), wf.LastDawnInS()); bare.F.Overhead = null; wf.LastRun(bare, float.MaxValue);
            return Inv($"the snow takes {now:0.000} kW of its {b.Kw:0.00}, with no roof it would take {open:0.000}; counted from here it flames {with:0} s, with no roof {bare.T:0} s; kW by part, now/no roof:{sb}");
        }
        // is it a roof for a fire under it? A real breaker and a real raider's box, made by the game's own calls; each is met by a bare ray first, or the case says nothing
        IEnumerator MonstersAreNoRoof()
        {
            var roof = new SnowOverhead(O.Valley.Player ? O.Valley.Player.transform : null); var at = On(R.SpawnAt);
            string Under(Collider c) { var q = new Vector3(c.bounds.center.x, c.bounds.min.y - 0.05f, c.bounds.center.z); bool met = Physics.RaycastAll(q, Vector3.up, 20f, ~0, QueryTriggerInteraction.Ignore).Any(h => h.collider == c); return $"a bare ray from under it meets it {met}, it is a roof {roof.At(q)}"; }
            var br = Swarm.SwarmBreaker.Make(at, Vector3.forward); for (int i = 0; i < 3; i++) yield return null; Physics.SyncTransforms(); Say($"FORCED a breaker where he woke: {Under(br.GetComponent<BoxCollider>())}"); Destroy(br.gameObject); yield return null;
            // every sleeper of the world as it stands (one is made only if there is none): asked at wood height, 10 cm over the bare ground (a pit melted down to it), all round its box, just inside its edge and up to 60 cm outside
            var sls = Swarm.SwarmSleeper.All.Where(s => s).ToList(); bool made = sls.Count == 0; if (made) { var sl = new GameObject("sleeper (walk)").AddComponent<Swarm.SwarmSleeper>(); sl.layFire = false; sl.transform.position = at; sls.Add(sl); for (int i = 0; i < 3; i++) yield return null; }
            Physics.SyncTransforms(); Say($"FORCED question: {sls.Count} sleepers asked"); foreach (var sl in sls) { var sb = sl.GetComponent<BoxCollider>();
            if (!sb) Say($"FORCED question: the sleeper {sl.name} has no box: not tried");
            else foreach (float outM in new[] { -0.1f, -0.02f, 0.1f, 0.3f, 0.6f })
            {
                int n = 0, roofs = 0, inside = 0; var names = new List<string>();
                for (int side = 0; side < 4; side++) for (int m = -4; m <= 4; m++)
                {
                    float hx = sb.size.x * 0.5f, hz = sb.size.z * 0.5f, u = m / 4.5f; var l = side == 0 ? new Vector3(u * hx, 0f, hz + outM) : side == 1 ? new Vector3(u * hx, 0f, -hz - outM) : side == 2 ? new Vector3(hx + outM, 0f, u * hz) : new Vector3(-hx - outM, 0f, u * hz);
                    var q = sb.transform.TransformPoint(sb.center + l); q.y = T.Gen.Height(q.x, q.z) + 0.1f; n++; const float C = SnowOverhead.CellM; var mid = new Vector3((Mathf.Floor(q.x / C) + 0.5f) * C, q.y, (Mathf.Floor(q.z / C) + 0.5f) * C); if ((sb.ClosestPoint(mid) - mid).sqrMagnitude < 1e-8f) inside++;
                    if (!roof.At(q)) continue; roofs++; foreach (var h in Physics.RaycastAll(mid, Vector3.up, 20f, ~0, QueryTriggerInteraction.Ignore)) { string nm = h.collider == sb ? "ITS OWN BOX" : h.collider.name; if (!names.Contains(nm)) names.Add(nm); }
                }
                Say(Inv($"{(made ? "FORCED a sleeper made here" : "FORCED question, the world's own sleeper")} {sl.name} at {sl.transform.position.x:0},{sl.transform.position.z:0}, wood {outM * 100f:0} cm out from its box edge: {roofs} of {n} points have a roof, {inside} lie inside the box; over them: {(names.Count == 0 ? "nothing" : string.Join(", ", names))}"));
            }
            } if (made) { Destroy(sls[0].gameObject); yield return null; }
            var rig = FindAnyObjectByType<Swarm.SwarmRig>(); if (!rig) { Say("no raiders' rig here: a raider's box not tried"); yield break; }
            int k = rig.Spawn(On(Me + Vector3.forward * 6f), 0f); Collider box = null; float q0 = Time.time; while (Time.time - q0 < 5f && !box) { foreach (var c in rig.GetComponentsInChildren<BoxCollider>()) if (c.enabled && Swarm.SwarmRig.AgentOf(c) == k) box = c; yield return null; }
            Physics.SyncTransforms(); Say(box ? $"FORCED a raider ({k}): {Under(box)}" : $"a raider ({k}) was put 6 m from him and got no box in 5 s: not tried"); if (k >= 0) rig.HitAgent(k, 1e6f, Me, true);
        }
        void LayTwo(WoodFireRig wf, Vector3 at, Vector3 along)
        {
            for (int k = 0; k < 2; k++)
            {
                var dir = Quaternion.Euler(0f, k == 0 ? -12f : 12f, 0f) * along; var p = wf.W.MakeOf("branch", R.S.wreckWoodCm, R.S.wreckWoodLenM, 0.1f, at, at + dir * R.S.wreckWoodLenM); wf.W.Pieces.Add(p); wf.PlaceAt(p, at, dir, true);
                for (int i = 0; i < p.S.Length; i++) { var g = p.S[i]; g.Heat = 1f; g.Charred = true; g.S = SegState.Burning; p.S[i] = g; }
            }
        }
        // what the roof check costs a frame, in the blizzard, a count under way: a big fire in the open, then the same with a lean-to (its own 21 pieces) over it. FORCED: no player lays this
        IEnumerator RoofCost(WoodFireRig wf)
        {
            float t1 = Time.time; while (O.Snow.Weather.Kind != GE.Survival.Snow.WeatherKind.Blizzard && Time.time - t1 < 600f) yield return null; yield return Wait(10f); var roof = wf.SnowRoof; double per = 1000.0 / System.Diagnostics.Stopwatch.Frequency;
            var at = On(R.SpawnAt); hfAt = at + Vector3.forward * 0.6f; hfLast.Clear(); hfWas.Clear(); for (int k = 0; k < 8; k++) LayTwo(wf, at + new Vector3(-0.35f + 0.1f * k, 0f, 0.6f), k % 2 == 0 ? Vector3.forward : Vector3.right); yield return Wait(5f);
            for (int phase = 0; phase < 2; phase++)
            {
                if (phase == 1) { var lt = new FireScene.Build.LeanTo(at, 0f, (x, z) => T.Gen.Height(x, z)); foreach (var s in lt.Slots) { var p = wf.W.MakeOf("log", s.MinCm, s.LenM, 0.1f, s.A, s.B); p.Fixed = true; p.Layout(); wf.W.Pieces.Add(p); } yield return Wait(2f); }
                double sum = 0, worst = 0; int frames = 0, rays0 = roof.Rays, asked0 = roof.Asked, worstRays = 0; float f0 = Time.time;
                while (Time.time - f0 < 20f) { long a = roof.Ticks; int r = roof.Rays; yield return null; double ms = (roof.Ticks - a) * per; sum += ms; frames++; if (ms > worst) { worst = ms; worstRays = roof.Rays - r; } }
                int hot = 0, pieces = 0, built = 0; foreach (var p in wf.W.Pieces) { if (p.Fixed) built++; if (p.Held || Flat(p.Mid - at).magnitude > 3f) continue; pieces++; foreach (var g in p.S) if (g.S == SegState.Burning || g.S == SegState.Ember) hot++; }
                int asked = roof.Asked - asked0; const int N = 20000; var sw = System.Diagnostics.Stopwatch.StartNew(); var here = at + Vector3.up * 0.1f; for (int i = 0; i < N; i++) roof.At(here); double kept = sw.Elapsed.TotalMilliseconds / N;
                Say(Inv($"ROOFCOST {(phase == 0 ? "a big fire in the open" : "the same fire, a lean-to over it")}: {hot} hot parts in {pieces} pieces near, {built} built of {wf.W.Pieces.Count} in the world; {frames} frames in 20 s; the looks {sum / frames:0.0000} ms a frame on the mean, {worst:0.000} ms in the worst ({worstRays} looks); {roof.Rays - rays0} looks for {asked} askings; an asking answered from the kept ones {kept * 1000:0.000} us, so {asked * kept / frames:0.0000} ms a frame more on the mean"));
            }
            Finish(0);
        }
        // ROOF-1, the ground: which 1 m cells round the hull count as under a roof, the snow they gather in 5 minutes of the night (what the wind lays there), what the looks cost near and far, and jumps to land not known. FORCED: the jumps
        IEnumerator GroundWalk(WoodFireRig wf)
        {
            var f = O.Snow.Field; var gr = wf.GroundRoof; double per = 1000.0 / System.Diagnostics.Stopwatch.Frequency; gr.OpenFar = new List<Vector2Int>(); yield return Wait(20f); float dc = f.Data.Cell * f.K;
            (int x, int z) CellOf(Vector3 p) => (Mathf.FloorToInt((p.x - f.Data.Origin.x) / dc), Mathf.FloorToInt((p.z - f.Data.Origin.y) / dc));
            Vector3 Mid(int lx, int lz) { float m = (f.K - 1) * 0.5f; return new Vector3(f.Data.Origin.x + (lx * f.K + m) * f.Data.Cell, 0f, f.Data.Origin.y + (lz * f.K + m) * f.Data.Cell); }
            bool Cov(Vector3 p) { var c = CellOf(p); return f.InWindow(c.x, c.z) && f.Drift.Grid.Covered != null && f.Drift.Grid.Covered[f.Drift.Index(c.x - f.WinX0, c.z - f.WinZ0)]; }
            var home = R.HullBodyAt; var h0 = CellOf(home); var sb = new System.Text.StringBuilder($"cells of {dc:0.0} m, north up; # under a roof, . open, H his place in the hull\n"); var under = new List<Vector3>(); var open = new List<Vector3>();
            for (int z = 16; z >= -16; z--) { for (int x = -16; x <= 16; x++) { var m = Mid(h0.x + x, h0.z + z); bool c = Cov(m); (c ? under : open).Add(m); sb.Append(x == 0 && z == 0 ? 'H' : c ? '#' : '.'); } sb.Append('\n'); } File.WriteAllText(Path.Combine(to, "ground.txt"), sb.ToString());
            float Mean(List<Vector3> l) { float s = 0f; foreach (var p in l) s += f.DepthAt(p.x, p.z); return l.Count > 0 ? s / l.Count : 0f; }
            Say(Inv($"GROUND within 16 m of his place in the hull: {under.Count} cells under a roof, {open.Count} open; in the whole window {gr.Under} of {f.Drift.Nx * f.Drift.Nz}")); if (under.Count == 0) { Finish(3); yield break; }
            var was = under.ConvertAll(p => f.DepthAt(p.x, p.z)); float u0 = Mean(under), o0 = Mean(open); double fell0 = f.Fallen; float t0 = Time.time, told = 0f; double sum = 0, worst = 0, farSum = 0, farWorst = 0; int frames = 0, look0 = gr.Looked, far0 = gr.LookedFar;
            while (Time.time - t0 < 300f)
            {
                long a = gr.Ticks, b = gr.TicksFar; yield return null; double ms = (gr.Ticks - a) * per, fm = (gr.TicksFar - b) * per; sum += ms; farSum += fm; worst = System.Math.Max(worst, ms); farWorst = System.Math.Max(farWorst, fm); frames++;
                if (Time.time - t0 >= told) { told += 60f; float most = 0f; Vector3 mostAt = home; for (int i = 0; i < under.Count; i++) { float d = f.DepthAt(under[i].x, under[i].z) - was[i]; if (d > most) { most = d; mostAt = under[i]; } } Say(Inv($"GROUND {Time.time - t0:0} s, wind {O.Snow.Weather.WindMs:0.0} m/s: fallen {(f.Fallen - fell0) * 100:0.00} cm; under the roof {(Mean(under) - u0) * 100f:+0.00;-0.00} cm on the mean, the most {most * 100f:0.00} cm at {Flat(mostAt - home).magnitude:0.0} m from his place; open {(Mean(open) - o0) * 100f:+0.00;-0.00} cm")); }
            }
            Say(Inv($"GROUNDCOST at the hull, 300 s, {frames} frames: the store {sum / frames:0.0000} ms a frame on the mean, {worst:0.000} the worst, {gr.Looked - look0} looks; far ground {farSum / frames:0.0000} ms on the mean, {farWorst:0.000} the worst, {gr.LookedFar - far0} looks"));
            var back = T.Player.transform.position; float under1 = Mean(under);
            foreach (float far in new[] { 45f, 300f, 0f, 1000f, 0f }) // 0 = back to the hull, the one wreck whose roofed cells are known
            {
                gr.OpenFar.Clear(); var p = far == 0f ? back : back + new Vector3(far, 0f, 0f); if (far > 0f) p.y = T.Gen.Height(p.x, p.z) + 1f; int shifts = f.ShiftsTaken, l0 = gr.LookedFar, r0 = gr.RoofedFar, seen = -1, inWin = 0; T.Player.Teleport(p, 0f); double jw = 0, js = 0; float fr = 0f; int jl = 0; float j0 = Time.time;
                while (Time.time - j0 < 30f) { long b = gr.TicksFar; int l = gr.LookedFar; yield return null; if (seen < 0 && Flat(T.Player.transform.position - back).magnitude < 5f && under.All(q => { var c = CellOf(q); return f.InWindow(c.x, c.z); }) && ++inWin == 2) seen = under.Count(Cov); /* the list of covered cells is made one frame after the window moved */ double fm = (gr.TicksFar - b) * per; js += fm; if (fm > jw) { jw = fm; jl = gr.LookedFar - l; fr = Time.unscaledDeltaTime * 1000f; } }
                int now = gr.OpenFarRoofedNow(out int again); Say(Inv($"GROUNDCOST FORCED jump {(far == 0f ? "back to the hull" : $"to {far:0} m east of the hull")}: the ground's window moved {f.ShiftsTaken - shifts} times; far ground {gr.LookedFar - l0} looks in 30 s, {gr.RoofedFar - r0} of them told a roof, {js:0.0} ms in all, the worst frame {jw:0.00} ms for {jl} looks (that whole frame or the next {fr:0} ms); of {gr.OpenFar.Count} told open {again} looked at again 30 s later: {now} under a roof now") + (far == 0f ? Inv($". The hull's {under.Count} cells under a roof: told so in the first frame after the window came back {seen}, 30 s later {under.Count(Cov)}") : ""));
            }
            yield return Wait(10f); Say(Inv($"GROUND after the jumps: under the hull's roof {(Mean(under) - under1) * 100f:+0.00;-0.00} cm since he left")); Finish(0);
        }
        // the roof he builds in the play: the grid's own floor (GridFloor) over a fire in the open in the blizzard; after 30 s it falls. FORCED: no player builds this
        IEnumerator GridRoof(WoodFireRig wf)
        {
            yield return MonstersAreNoRoof();
            float t1 = Time.time; while (O.Snow.Weather.Kind != GE.Survival.Snow.WeatherKind.Blizzard && Time.time - t1 < 600f) yield return null; yield return Wait(10f);
            var at = On(R.SpawnAt); var roof = new SnowOverhead(O.Valley.Player ? O.Valley.Player.transform : null); if (roof.At(at + Vector3.up * 0.1f)) { Say("where he woke something is overhead already: nothing laid"); Finish(3); yield break; }
            hfAt = at; hfLast.Clear(); hfWas.Clear(); var tiles = new List<Loop.Grid.GridFloor>(); for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++) tiles.Add(Loop.Grid.GridFloor.Make(null, at + new Vector3(i, 0f, j), at.y + 2.6f, 0f, 1f, null)); yield return Wait(1f); LayTwo(wf, at, Vector3.forward);
            (int under, int hot) Parts() { int u = 0, n = 0; foreach (var p in wf.W.Pieces) { if (p.Held || Flat(p.Mid - at).magnitude > 2f) continue; foreach (var g in p.S) if (g.S == SegState.Burning || g.S == SegState.Ember) { n++; if (wf.W.NoFallOn(p, g)) u++; } } return (u, n); }
            WoodGroup Fire() { WoodGroup b = null; foreach (var g in wf.W.Groups) if (!g.Held && Flat(g.At - at).magnitude < 2f && (b == null || g.Kw > b.Kw)) b = g; return b; }
            float Count() { var g = Fire(); return g == null ? -1f : wf.LastWhole(g, wf.LastWindAt(g), wf.LastDawnInS()).T; }
            yield return Wait(30f); var a = Parts(); float c0 = Count(); Say(Inv($"FORCED: nine grid floor tiles of 1 m, 2.6 m over a fire of two lit branches in the open: {a.under} of {a.hot} hot parts under it; falls {hfRig.FallCmH:0.0} cm/h, wind there {(Fire() != null ? wf.LastWindAt(Fire()) : -1f):0.0} m/s; the count {c0:0} s"));
            Say($"FORCED under the tiles: {SnowHeat(wf, at)}"); float f0 = Time.time; foreach (var x in tiles) x.Fall(at.y); while (Time.time - f0 < 10f && Parts().under > 0) yield return null; float late = Time.time - f0; float c1 = Count(), q = Time.time, last = q; Say(Inv($"FORCED: they fall; no hot part is told as under it any more after {late:0.00} s; the count then {c1:0} s")); Say($"FORCED with the tiles gone: {SnowHeat(wf, at)}");
            while (Time.time - q < 400f && Time.time - last < 40f) { var g = Fire(); if (g != null && g.Burning > 0) last = Time.time; yield return null; } Say(Inv($"the fire flamed {last - q:0} s more after that count")); Finish(0);
        }
        Vector3? hfAt; Vector3 HfAt => hfAt ?? R.HullFireAt; // the fire the log below is about
        // ---- the hull fire, second by second (Lead 12-26): every piece within 2 m of it, the snow over it, and the count with its inputs, to hullfire.txt. It runs from the start to the end, he near or away. OUT: a part that lost its flame, told in the frame it is seen ----
        readonly System.Text.StringBuilder hf = new System.Text.StringBuilder(); readonly Dictionary<int, SegState[]> hfWas = new Dictionary<int, SegState[]>(); readonly Dictionary<int, string> hfLast = new Dictionary<int, string>(); float hfNext, hfWrite; WoodFireRig hfRig; WoodFireRig.LastSim hfSim; string hfCount = "none yet";
        static string Inv(System.FormattableString s) => System.FormattableString.Invariant(s);
        string HfPart(WoodPiece p, int i)
        {
            var s = p.S[i]; float top = hfRig.W.Snow.SurfaceAt(new Vector2(s.At.x, s.At.z)), land = T.Gen.Height(s.At.x, s.At.z);
            return Inv($"[{(s.S == SegState.Burning ? "F" : s.S == SegState.Ember ? "e" : s.S == SegState.Ash ? "ash" : "c")} heat {s.Heat:0.00} left {(s.Kg0 > 0f ? s.Kg / s.Kg0 : 0f):0.000} kw {s.Kw:0.00} others {s.QOther:0.00} snowtop {(top - s.At.y) * 100f:0.0}cm over its middle (its r {WoodFire.SegR(p, i) * 100f:0.0}cm, snow {(top - land) * 100f:0.0}cm deep) cover {s.Cover:0.00}{(s.Buried ? " BURIED" : "")} quench {s.Quench:0.00} wet {s.Wet:0.00}{(s.Roofed ? " roofed" : "")}{(hfRig.W.NoFallOn(p, s) ? " under" : "")} snowtakes {HfSnowKw(p, i):0.000}kW]");
        }
        // the heat the snow falling now takes from this part, kW: the fire's own rule (WoodFire.Step, step 3) with its own numbers
        float HfSnowKw(WoodPiece p, int i, bool asIfOpen = false)
        {
            var s = p.S[i]; var set = hfRig.W.Set; if (!asIfOpen && hfRig.W.NoFallOn(p, s) || s.S != SegState.Burning && s.S != SegState.Ember) return 0f;
            return Mathf.Max(0f, hfRig.FallCmH) / 3600f * set.snowWet * set.burnSpeed * (p.Cm / 100f * p.Len / p.S.Length) * (1f - s.Cover) * set.snowKjPerKg * (s.S == SegState.Ember ? set.emberSnowShare : 1f);
        }
        // the same weather ahead without its snow: the count beside it says how long the fire would hold if no snow fell on it
        sealed class NoSnow : ITonightWeather { public ITonightWeather Of; public bool Ahead(float inS, out float w, out float f) { bool k = Of.Ahead(inS, out w, out f); f = 0f; return k; } }
        WoodFireRig.LastSim hfDry; string hfDryT = ""; bool hfCost;
        string HfAhead() { string s = ""; if (hfRig.Tonight == null) return " none"; foreach (float q in new[] { 0f, 30f, 60f, 120f, 240f }) s += hfRig.Tonight.Ahead(q, out float w, out float f) ? Inv($" +{q:0}s {w:0.00} m/s {f:0.00} cm/h") : Inv($" +{q:0}s not known"); return s; }
        void HfCost()
        {
            hfCost = true; if (hfRig.Tonight == null) return; const int N = 20000; float sum = 0f; var sw = System.Diagnostics.Stopwatch.StartNew(); for (int i = 0; i < N; i++) { hfRig.Tonight.Ahead(i % 900, out float w, out float f); sum += w + f; }
            hf.Append(Inv($"COST the weather asked ahead {N} times: {sw.Elapsed.TotalMilliseconds * 1000.0 / N:0.000} us each (sum {sum:0})\n"));
        }
        // where its ends lie, from the fire's place, in cm (the Checker 12-26: did the wood move, or did only the heat change?)
        string HfEnds(WoodPiece p) { var a = (p.A - HfAt) * 100f; var b = (p.B - HfAt) * 100f; return Inv($"ends {a.x:0.0},{a.y:0.0},{a.z:0.0} {b.x:0.0},{b.y:0.0},{b.z:0.0} "); }
        void HullFire()
        {
            if (!R || !R.Built || !R.CrashLaid || !T || !T.Ready) return; if (!hfRig) hfRig = FindAnyObjectByType<WoodFireRig>(); if (!hfRig || hfRig.W == null || hfRig.W.Snow == null) return; var W = hfRig.W;
            var here = W.Pieces.Where(p => p != null && !p.Held && Flat(p.Mid - HfAt).magnitude < 2f).ToList(); string at = Inv($"{Time.time:0.0} {O.Clock.Face}");
            foreach (var p in here)
            {
                if (hfWas.TryGetValue(p.Id, out var was) && was.Length == p.S.Length) for (int i = 0; i < was.Length; i++) if (was[i] == SegState.Burning && p.S[i].S != SegState.Burning) hf.Append($"OUT {at} #{p.Id} {p.Kind} part {i} is now {HfPart(p, i)}\n");
                hfWas[p.Id] = p.S.Select(s => s.S).ToArray(); if (!hfLast.ContainsKey(p.Id)) hf.Append(Inv($"NEW {at} #{p.Id} {p.Kind} {p.Cm:0.0} cm x {p.Len:0.00} m, {p.Kg:0.000} kg\n")); hfLast[p.Id] = "";
            }
            foreach (int id in hfWas.Keys.ToList()) if (!here.Any(p => p.Id == id)) { hf.Append($"GONE {at} #{id}: it was {string.Join(" ", hfWas[id])}\n"); hfWas.Remove(id); hfLast.Remove(id); }
            WoodGroup g = null; foreach (var q in W.Groups) if (!q.Held && Flat(q.At - HfAt).magnitude < 2f && (g == null || q.Kw > g.Kw)) g = q;
            // the game's own count, asked for once a second and worked off at 2 ms a frame, whether he looks or not
            if (!hfCost && Time.time > 20f) HfCost();
            if (hfDry != null && hfRig.LastRun(hfDry, 1f)) { hfDryT = Inv($"{hfDry.T:0.0}"); hfDry = null; }
            if (hfDry == null && hfSim != null && hfRig.LastRun(hfSim, 2f)) { hfCount = Inv($"counted for {hfSim.Now:0} s in {hfSim.Frames} frames: holds {hfSim.T:0.0} s; {hfSim.Steps} steps, {hfSim.Ms:0.00} ms; if no snow fell {hfDryT} s"); hf.Append($"COUNT {at} {hfTold}: {hfCount}\n"); hfSim = null; }
            if (Time.time >= hfNext)
            {
                hfNext = Time.time + 1f; int fires = W.Groups.Count(q => !q.Held && Flat(q.At - HfAt).magnitude < 2f);
                if (hfSim == null && g != null) { hfSim = hfRig.LastStart(g, hfRig.LastWindAt(g), hfRig.LastDawnInS(), "the walk asks", true); hfDry = hfRig.LastStart(g, hfRig.LastWindAt(g), hfRig.LastDawnInS(), "the walk asks, no snow", true); hfDry.Fall = 0f; hfDry.Sky = hfRig.Tonight != null ? new NoSnow { Of = hfRig.Tonight } : null; hfTold = Inv($"begun {Time.time:0.0}: takes {string.Join(" ", hfSim.F != null ? hfSim.F.Pieces.Select(p => "#" + p.Id) : new string[0])}, {(hfSim.F != null ? hfSim.F.Pieces.Sum(p => p.Kg) : 0f):0.000} kg, wind {hfSim.Wind:0.00} m/s, {hfSim.Kw0:0.00} kW, {hfSim.Burning0} flaming, dawn in {hfSim.Horizon:0} s"); }
                hf.Append(Inv($"SEC {at} he is {Flat(Me - HfAt).magnitude:0.0} m away; {O.Snow.Weather.Kind}, falls {hfRig.FallCmH:0.00} cm/h, wind {hfRig.WindMs:0.0} m/s; fires {fires}{(g == null ? "" : Inv($"; {g.Kw:0.00} kW, {g.Burning} flaming of {g.Pieces}, {g.WoodKg:0.000} kg, radius {g.Radius:0.00}, shelter {hfRig.LastShelterAt(g.At):0.00}, wind there {hfRig.LastWindAt(g):0.00}"))}; its words '{hfRig.LastWords}' {hfRig.LastLeftS:0} s, counts {hfRig.LastCounts}\n"));
                hf.Append($"AHEAD {at}{HfAhead()}\n");
                foreach (var p in here) hf.Append($"  #{p.Id} {p.Kind}{(p.Fixed ? " fixed" : "")} {HfEnds(p)}{string.Join(" ", Enumerable.Range(0, p.S.Length).Select(i => HfPart(p, i)))}\n");
            }
            if (Time.time >= hfWrite && hf.Length > 0) { hfWrite = Time.time + 5f; File.AppendAllText(Path.Combine(to, "hullfire.txt"), hf.ToString()); hf.Clear(); }
        }
        string hfTold = "";
        void LateUpdate() => HullFire();
        void Names()
        {
            var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-geNames"); if (i < 0) return; int no = 0, all = 0; var sb = new System.Text.StringBuilder();
            foreach (var l in File.ReadAllLines(a[i + 1])) { var n = l.Trim(); if (n.Length == 0) continue; all++; bool here = Shader.Find(n); if (!here) no++; sb.Append($"  {(here ? "here   " : "MISSING")} {n}\n"); }
            File.AppendAllText(Path.Combine(to, "facts.txt"), $"shader names asked for: {all}, missing in this build: {no}\n{sb}");
        }
        void Finish(int code)
        {
            Names();
            if (hf.Length > 0) { File.AppendAllText(Path.Combine(to, "hullfire.txt"), hf.ToString()); hf.Clear(); }
            File.AppendAllText(Path.Combine(to, "facts.txt"), $"errors and exceptions: {errs}\n" + string.Concat(bad.Select(b => $"  {b.Value} x {b.Key}\n")) + "materials alive in the build (shader, keywords):\n" + string.Concat(kinds.Keys.Select(k => "  " + k + "\n")));
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(code); // the same walk in the editor, to lay beside the build's
#else
            Application.Quit(code);
#endif
        }
    }
}
