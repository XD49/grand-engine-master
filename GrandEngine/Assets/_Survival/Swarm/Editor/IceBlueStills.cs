using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.FireScene;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;
using UnityEngine.LowLevel;

namespace GE.Survival.Swarm.EditorTools
{
    // ICE-BLUE pictures for the director (home 29 Dec): add -iceStills -iceOut <folder> to the quiet start of the crash world (see EnemyGroundGate).
    // His own game camera, 1920 x 1080, no text. Every pair is one frozen moment: time stands, OFF, ON, OFF again (the last one is only compared
    // with the first: what else moved). With -nographics nothing is drawn: every scene, freeze and switch is walked through and what stands in the
    // frame is written down. -iceClip adds two short films of a bite (jpg frames). Pictures never go into git.
    [InitializeOnLoad]
    public static class IceBlueStills
    {
        const int W = 1920, H = 1080;
        static string[] Args => System.Environment.GetCommandLineArgs(); static bool Arg(string a) => System.Array.IndexOf(Args, a) >= 0;
        static readonly bool on = Arg("-iceStills"); static bool Dry => SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null;
        static readonly List<string> lines = new List<string>(); static readonly Stack<IEnumerator> stack = new Stack<IEnumerator>(); static int fails, taken; static string dir; static bool hooked, done;
        static OneRig one; static TerrainOne T; static SwarmRig rig; static SwarmLife life; static WoodFireRig wood; static ColdBody body; static readonly HashSet<int> mine = new HashSet<int>();
        static float yaw, pitch = 12f; static bool hold; static int track = -1; static float side = 16f; static string blocker = ""; static Transform own;
        static IceBlueStills() { if (on) EditorApplication.update += Hook; }
        struct First { } struct Last { }

        // the camera's yaw goes in before the game's own scripts run, the pictures are taken after its LateUpdate: the machines and the camera are this frame's
        static void Hook()
        {
            if (!EditorApplication.isPlaying || hooked) return; hooked = true; EditorApplication.update -= Hook; ShaderUtil.allowAsyncCompilation = false; // no stand-in colour while a shader compiles
            int i = System.Array.IndexOf(Args, "-iceOut"); dir = i >= 0 && i + 1 < Args.Length ? Args[i + 1] : Path.Combine(Application.temporaryCachePath, "ice-blue"); Directory.CreateDirectory(dir);
            var loop = PlayerLoop.GetCurrentPlayerLoop();
            for (int k = 0; k < loop.subSystemList.Length; k++)
            {
                var s = loop.subSystemList[k]; var l = s.subSystemList.ToList();
                if (s.type == typeof(UnityEngine.PlayerLoop.PreUpdate)) l.Add(new PlayerLoopSystem { type = typeof(First), updateDelegate = Before });
                else if (s.type == typeof(UnityEngine.PlayerLoop.PreLateUpdate)) l.Add(new PlayerLoopSystem { type = typeof(Last), updateDelegate = After }); else continue;
                s.subSystemList = l.ToArray(); loop.subSystemList[k] = s;
            }
            PlayerLoop.SetPlayerLoop(loop);
        }
        static void Before()
        {
            if (done || !hold || !T || !T.Camera) return;
            if (track >= 0 && rig.IsAlive(track)) { var d = rig.Pos[track] - T.Player.transform.position; yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg - side; } // it stands right of him in the frame, not behind his back (at arm's length the camera must look well past it)
            T.Camera.Yaw = yaw; T.Camera.Pitch = pitch;
        }
        static void After()
        {
            if (done || !EditorApplication.isPlaying) return;
            try { if (stack.Count == 0) stack.Push(Run()); while (stack.Count > 0) { var top = stack.Peek(); if (!top.MoveNext()) { stack.Pop(); continue; } if (top.Current is IEnumerator inner) { stack.Push(inner); continue; } return; } End(fails == 0 ? 0 : 1); }
            catch (System.Exception e) { Say("EXCEPTION " + e); End(3); }
        }
        static void Say(string s) { lines.Add(s); Debug.Log("ICESTILLS " + s); try { File.WriteAllLines(Path.Combine(dir, Dry ? "dry.txt" : "stills.txt"), lines); } catch { } }
        static void Check(bool ok, string s) { if (!ok) fails++; Say((ok ? "ok     " : "FAILED ") + s); }
        static void End(int code) { done = true; Time.timeScale = 1f; Say($"RESULT ICE-BLUE stills{(Dry ? " (nothing drawn)" : "")}: {(code == 0 ? "PASSED" : code == 1 ? $"{fails} FAILED" : "EXCEPTION")}, {taken} pictures, {Time.realtimeSinceStartup / 60f:0.0} minutes since Unity's start"); EditorApplication.Exit(code); }

        // ---------------- waiting, freezing, shooting ----------------
        static void Keep() { if (body) { body.Warmth = 100f; body.Health = 100f; } for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && !mine.Contains(k)) rig.Remove(k); } // only this scene's machines
        static IEnumerator Wait(float s) { float u = Time.time + s; while (Time.time < u) { Keep(); yield return null; } }
        static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }
        static Color32[] Render(string file, bool jpg = false, float dark = 0f)
        {
            if (Dry) return null; var cam = T.Camera.Cam; var ct = cam.transform; var cp = ct.position; var cr = ct.rotation; if (eyeAt.HasValue) { ct.position = eyeAt.Value; ct.rotation = Quaternion.LookRotation(eyeTo - eyeAt.Value); } var rt = RenderTexture.GetTemporary(W, H, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); RenderTexture.active = null; cam.targetTexture = old; ct.SetPositionAndRotation(cp, cr); RenderTexture.ReleaseTemporary(rt); var px = tex.GetPixels32();
            if (dark > 0f) { for (int i = 0; i < px.Length; i++) { px[i].r = (byte)Mathf.Lerp(px[i].r, 5f, dark); px[i].g = (byte)Mathf.Lerp(px[i].g, 4f, dark); px[i].b = (byte)Mathf.Lerp(px[i].b, 5f, dark); } tex.SetPixels32(px); } // the game draws the bite's dark blink on the screen, not in the camera: laid on here, the same strength
            tex.Apply(); if (file != null) { File.WriteAllBytes(Path.Combine(dir, file), jpg ? tex.EncodeToJPG(92) : tex.EncodeToPNG()); taken++; } Object.DestroyImmediate(tex); return px;
        }
        static Vector3? eyeAt; static Vector3 eyeTo; // set: the picture is taken from here (time stands), not from the game's camera
        // how he stands, measured: the body's state, his knees (180 = straight) and his back (0 = upright)
        static bool Pose(string when)
        {
            var mb = Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).FirstOrDefault(x => x.GetType().Name == "MixBody"); var an = mb ? mb.GetComponentInChildren<Animator>() : null; if (!an || !an.isHuman) { Say($"  pose {when}: no body found"); return false; }
            Vector3 P(HumanBodyBones b) => an.GetBoneTransform(b).position; float Knee(HumanBodyBones a, HumanBodyBones b, HumanBodyBones c) => Vector3.Angle(P(a) - P(b), P(c) - P(b)); object G(string n) => mb.GetType().GetProperty(n)?.GetValue(mb) ?? mb.GetType().GetField(n)?.GetValue(mb);
            float l = Knee(HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot), r = Knee(HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot), back = Vector3.Angle(P(HumanBodyBones.Neck) - P(HumanBodyBones.Hips), Vector3.up), hips = P(HumanBodyBones.Hips).y - Mathf.Min(P(HumanBodyBones.LeftFoot).y, P(HumanBodyBones.RightFoot).y);
            var p = T.Player.transform.position; bool good = l > 140f && r > 140f && back < 25f; Say($"  pose {when}: {(good ? "stands" : "BENT")}: state {G("State")}, crouched {G("Crouched")}, on the ground {T.Player.Grounded}, his feet {(p.y - T.Ground.SurfaceHeight(p.x, p.z)) * 100f:0} cm over the snow, knees {l:0} and {r:0} deg, back {back:0} deg from upright, hips {hips:0.00} m over his feet, animator speed {an.speed:0.00}, {G("Dbg")}"); return good;
        }
        // the game's own way: he is put by the rifle and takes it
        static IEnumerator TakeTheRifle()
        {
            var cw = Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).FirstOrDefault(x => x.GetType().Name == "CrashWatchPatrol"); if (!cw) { Check(false, "the rifle's script is found"); yield break; }
            var t = cw.GetType(); var at = (Vector3)t.GetProperty("RifleAt").GetValue(cw); one.Move.Place(On(at), T.Player.transform.eulerAngles.y); yield return Wait(1f); t.GetMethod("TakeRifle").Invoke(cw, null); yield return Wait(3f); Check((bool)t.GetProperty("HasRifle").GetValue(cw), "he took the rifle"); 
        }
        static float Differ(Color32[] a, Color32[] b) { int n = 0; for (int i = 0; i < a.Length; i++) if (Mathf.Abs(a[i].r - b[i].r) > 2 || Mathf.Abs(a[i].g - b[i].g) > 2 || Mathf.Abs(a[i].b - b[i].b) > 2) n++; return 100f * n / a.Length; }
        static readonly System.Reflection.FieldInfo eye = typeof(SwarmRig).GetField("hotMat", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        static bool EyeBlue() { var c = ((Material)eye.GetValue(rig)).GetColor("_EmissionColor"); return c.b > c.r; }
        // time already stands: the picture(s) of this moment
        static IEnumerator Shoot(string name, bool pair, float dark = 0f)
        {
            float t = Time.time; Color32[] a = null, b = null;
            if (pair) { SwarmGlow.IceBlue = false; yield return Frames(4); Check(!EyeBlue(), $"{name}: OFF, the eyes are warm"); a = Render(name + "_OFF.png", false, dark); }
            SwarmGlow.IceBlue = true; yield return Frames(4); Check(EyeBlue(), $"{name}: ON, the eyes are blue"); b = Render(name + "_ON.png", false, dark);
            if (pair) { SwarmGlow.IceBlue = false; yield return Frames(4); var c = Render(null, false, dark); if (a != null) Say($"  {name}: {Differ(a, b):0.00} % of the picture changes with the switch; {Differ(a, c):0.00} % between two OFF pictures of the same moment"); if (a != null) Check(Differ(a, c) < 0.5f, $"{name}: nothing but the switch changes the picture"); }
            Check(Time.time == t, $"{name}: time stood still"); SwarmGlow.IceBlue = false;
        }
        static void Freeze() => Time.timeScale = 0f; static void Go() => Time.timeScale = 1f;
        // what stands in the frame: each machine's place on the picture, and whether something solid is before it
        static bool Seen(Vector3 p, out Vector3 v) { var c = T.Camera.Cam; float asp = c.aspect; c.aspect = W / (float)H; v = c.WorldToViewportPoint(p); c.aspect = asp; var o = c.transform.position; return v.z > 0f && v.x > 0.03f && v.x < 0.97f && v.y > 0.03f && v.y < 0.97f && !Blocked(o, p); }
        static bool Blocked(Vector3 a, Vector3 b) { var d = b - a; blocker = ""; foreach (var h in Physics.RaycastAll(a, d.normalized, d.magnitude - 0.35f, ~0, QueryTriggerInteraction.Ignore)) if (!h.collider.transform.IsChildOf(T.Player.transform) && !h.collider.GetComponentInParent<SwarmRig>() && !(own && h.collider.transform.IsChildOf(own))) { blocker = $"{h.collider.name} {h.distance:0.0} m from the camera"; return true; } for (int i = 1; i < 12; i++) { var p = Vector3.Lerp(a, b, i / 12f); if (T.Ground.SurfaceHeight(p.x, p.z) > p.y) { blocker = $"the snow {d.magnitude * i / 12f:0.0} m from the camera"; return true; } } return false; }
        static int InFrame(string name)
        {
            int n = 0; var cam = T.Camera.Cam.transform.position; Say($"  {name}: his clock {one.Clock.Face}, night {one.Clock.Night}, weather {one.Snow.Weather.Kind}, fog {one.Snow.Weather.Fog}, camera {(cam - T.Player.transform.position).magnitude:0.0} m from him");
            foreach (int k in mine) { if (!rig.IsAlive(k)) continue; bool s = Seen(rig.Pos[k] + Vector3.up * 0.5f, out var v); if (s) n++; Say($"    machine {k}: {Flat(rig.Pos[k] - T.Player.transform.position).magnitude:0.0} m from him, {(rig.Pos[k] - cam).magnitude:0.0} m from the camera, at {v.x * 100f:0} % across, {v.y * 100f:0} % up, {(s ? "seen" : "NOT SEEN (" + (blocker == "" ? "outside the picture" : "behind " + blocker) + ")")}, look {rig.Look[k]}, wind-up {rig.Wind[k]:0.00}"); }
            return n;
        }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z); static Vector3 Dir(float deg) => Quaternion.Euler(0f, deg, 0f) * Vector3.forward;
        static Vector3 On(Vector3 p) { p.y = T.Ground.SurfaceHeight(p.x, p.z); return p; }

        // ---------------- places ----------------
        static Vector3 wreck; static float FireM(Vector3 p) { float m = 1e9f; foreach (var g in wood.W.Groups) if (g.Kw > 3f) m = Mathf.Min(m, Flat(g.At - p).magnitude); return m; }
        static bool Free(Vector3 q) => T.Ground.Contains(q.x, q.z) && rig.InWindow(q) && rig.Reachable(q) && !Physics.CheckCapsule(q + Vector3.up * 0.7f, q + Vector3.up * 1.6f, 0.4f, ~0, QueryTriggerInteraction.Ignore);
        // he stands at q and looks along deg: are the spots (right, ahead) free and seen from about his camera
        static bool View(Vector3 q, float deg, Vector2[] spots, List<Vector3> into)
        {
            var f = Dir(deg); var r = Dir(deg + 90f); var cam = q + Vector3.up * 2.1f - f * 1.8f + r * 0.4f; into.Clear(); if (Blocked(q + Vector3.up * 1.7f, cam)) return false;
            foreach (var s in spots) { var p = On(q + r * s.x + f * s.y); if (!Free(p) || Blocked(cam, p + Vector3.up * 0.5f)) return false; into.Add(p); } return true;
        }
        static bool Find(bool byFire, Vector2[] spots, out Vector3 at, out float deg, out List<Vector3> put)
        {
            put = new List<Vector3>(); at = Vector3.zero; deg = 0f; var home = T.Player.transform.position;
            if (byFire)
            {
                foreach (var g in wood.W.Groups.Where(x => x.Kw > 3f && Flat(x.At - wreck).magnitude > 25f).OrderBy(x => Flat(x.At - home).magnitude).ToList())
                    foreach (float m in new[] { 1.8f, 2.4f, 3f }) for (int a = 0; a < 24; a++)
                    {
                        var q = On(g.At + Dir(a * 15f) * m); if (!Free(q)) continue;
                        foreach (float off in new[] { 70f, -70f, 100f, -100f, 50f, -50f }) { float d = a * 15f + 180f + off; if (Vector3.Angle(Dir(d), Flat(wreck - q)) < 60f) continue; /* the wreck's panel changes by itself: never in the picture */ if (View(q, d, spots, put)) { at = q; deg = d; Say($"  by the fire of {g.Kw:0} kW at ({g.At.x:0.0}, {g.At.z:0.0}), {m:0.0} m from it, the fire {Mathf.Abs(off):0} degrees to his {(off > 0 ? "left" : "right")}"); return true; } }
                    }
                return false;
            }
            for (int r = 1; r < 14; r++) for (int a = 0; a < 16; a++)
            {
                var q = On(home + Dir(a * 22.5f) * r * 5f); if (!Free(q) || FireM(q) < 22f) continue;
                for (int d = 0; d < 12; d++) if (View(q, d * 30f, spots, put) && put.All(p => FireM(p) > 18f)) { at = q; deg = d * 30f; return true; }
            }
            return false;
        }
        // far off (the ground in memory is only the land round him): the crash world's own jump, which holds him until the land there stands
        static IEnumerator Far(Vector3 at)
        {
            MonoBehaviour cw = null; foreach (var b in Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)) if (b.GetType().Name == "CrashWatchRig") cw = b; if (!cw) { Check(false, "the crash world's jump is found"); yield break; }
            var f = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public; Clear(); hold = false; cw.StartCoroutine((IEnumerator)cw.GetType().GetMethod("JumpTo", f).Invoke(cw, new object[] { at }));
            var busy = cw.GetType().GetProperty("Jumping", f); float t = Time.realtimeSinceStartup; while ((bool)busy.GetValue(cw) && Time.realtimeSinceStartup - t < 40f) { Keep(); yield return null; }
            yield return Wait(3f); while ((!rig.FlowReady || !rig.InWindow(T.Player.transform.position)) && Time.realtimeSinceStartup - t < 60f) { Keep(); yield return null; }
            Say($"  taken to ({T.Player.transform.position.x:0}, {T.Player.transform.position.z:0}), {Flat(T.Player.transform.position - at).magnitude:0.0} m from the spot asked for, in {Time.realtimeSinceStartup - t:0.0} s; the machines' map there {(rig.FlowReady && rig.InWindow(T.Player.transform.position) ? "ready" : "NOT READY")}");
        }
        static void Clear() { mine.Clear(); track = -1; side = 16f; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) rig.Remove(k); }
        static IEnumerator Stand(Vector3 at, float deg) { Clear(); hold = true; yaw = deg; pitch = 12f; one.Move.Place(at, deg); yield return Wait(1.5f); Pose("placed for a picture"); }
        static void Put(IEnumerable<Vector3> places) { foreach (var p in places) { var d = T.Player.transform.position - p; int k = rig.Spawn(p, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg); if (k >= 0) mine.Add(k); } }
        static IEnumerator Hunted(float s) { float u = Time.time + s; while (Time.time < u) { life.Call(T.Player.transform.position, 60f); Keep(); yield return null; } }
        // only the clock is set: the weather is the game's own for that hour (its night brings its own), as he would see it
        static IEnumerator Hour(float h, float settle) { var c = one.DaySettings.clock; float day = DayClock.DayS(c), night = DayClock.NightS(c); void S() => one.Clock.Set(h >= 7f && h < 19f ? (h - 7f) / 12f * day : day + Mathf.Repeat(h - 19f, 24f) / 12f * night); S(); var ns = Object.FindAnyObjectByType<NightScene>(); ns.Settings.duskCalmMin = 0f; /* the calm minutes after dusk are skipped */ yield return Wait(settle); S(); yield return Wait(1f); Say($"  the clock set to {one.Clock.Face}: phase {ns.Phase}, {one.Snow.Weather.Kind}, wind {one.Snow.Weather.WindMs:0.0} m/s"); }

        // a real bite: one machine let go at him; stops with time frozen at its wind-up (or just after the bite landed)
        static IEnumerator Bite(bool landed)
        {
            life.Call(T.Player.transform.position, 60f); float t = Time.time; int b0 = life.Bites;
            while (Time.time - t < 25f) { Keep(); life.Call(T.Player.transform.position, 60f); if (landed ? life.Bites > b0 : life.BiteWind(track) >= 0.75f && life.BiteWind(track) < 1f) { Freeze(); yield break; } yield return null; }
        }
        static readonly Vector2[] group = { new Vector2(-1.5f, 8.5f), new Vector2(2.5f, 10f), new Vector2(0.8f, 12.5f), new Vector2(5f, 14.5f) }, far = { new Vector2(-3f, 20f), new Vector2(2f, 23f), new Vector2(6f, 26f), new Vector2(0f, 30f) }, near = { new Vector2(1.2f, 4.5f) };

        static IEnumerator Cobbles()
        {
            Clear(); hold = false; GE.Survival.Fire.WoodGroup fire = null; float ang = 0f;
            foreach (var g in wood.W.Groups.Where(x => x.Kw > 3f).OrderBy(x => Flat(x.At - T.Player.transform.position).magnitude)) { for (int a = 0; a < 24 && fire == null; a++) { var c = On(g.At + Dir(a * 15f) * 2f); if (Free(On(g.At + Dir(a * 15f) * 3.2f)) && !Blocked(c + Vector3.up * 1.65f, g.At + Vector3.up * 0.4f)) { fire = g; ang = a * 15f; } } if (fire != null) break; }
            Check(fire != null, "6: a fire with a clear view"); if (fire == null) yield break;
            bool r0 = GE.Survival.FireScene.FireRocks.On, s0 = GE.Survival.Items.ItemRule.SmallCobble, w0 = GE.Survival.FireScene.ArmfulSettings.OneWeight;
            GE.Survival.FireScene.FireRocks.On = GE.Survival.Items.ItemRule.SmallCobble = GE.Survival.FireScene.ArmfulSettings.OneWeight = true; // what the rows fire.rocks and haul.one_weight set, but for the weight in the pack (nothing is carried here)
            one.Move.Place(On(fire.At + Dir(ang) * 3.2f), ang + 180f); yield return Wait(3f); float ring = Mathf.Clamp(fire.Radius + 0.2f, 0.5f, 0.9f); var laid = new List<object>();
            for (int i = 0; i < 12; i++) { var p = On(fire.At + Dir(i * 30f) * ring); laid.Add(GE.Survival.FireScene.FireRocks.Lay(p, i * 47f)); } yield return Wait(1f);
            var found = new List<GE.Survival.FireScene.FireRocks.Stone>(); GE.Survival.FireScene.FireRocks.Find(fire.At, ring + 0.4f, found); string size = found.Count > 0 ? $"{found[0].Size.x * 100f:0} x {found[0].Size.y * 100f:0} x {found[0].Size.z * 100f:0} cm" : "none";
            Check(found.Count >= 12 && Mathf.Abs(found[0].Size.x * found[0].Size.y * found[0].Size.z - 0.14f * 0.09f * 0.12f) < 1e-4f, $"6: {found.Count} cobbles lie round the fire of {fire.Kw:0} kW, {ring:0.0} m from its middle, each {size}");
            Freeze(); yield return Frames(3); eyeAt = On(fire.At + Dir(ang) * 2f) + Vector3.up * 1.65f; eyeTo = fire.At + Vector3.up * 0.15f; Render("6_cobbles_round_a_fire.png"); eyeAt = null; Go();
            foreach (var o in laid) if (o != null) GE.Survival.FireScene.FireRocks.Unlay(o);
            GE.Survival.FireScene.FireRocks.On = r0; GE.Survival.Items.ItemRule.SmallCobble = s0; GE.Survival.FireScene.ArmfulSettings.OneWeight = w0;
        }

        static IEnumerator Run()
        {
            Say($"=== ICE-BLUE stills, {SystemInfo.graphicsDeviceName}, batch {Application.isBatchMode}"); float up = Time.realtimeSinceStartup;
            while (!rig || !life || !one || !T || !T.Player || !T.Camera || one.Move == null || one.Snow == null || one.Snow.Weather == null || !wood || wood.W == null || eye.GetValue(rig) as Material == null)
            {
                if (Time.realtimeSinceStartup - up > 900f) { Check(false, "the crash world and its patrol came up (waited 900 s)"); yield break; }
                foreach (var r in Object.FindObjectsByType<SwarmRig>(FindObjectsSortMode.None)) if (r.name.Contains("CW-17 patrol") && r.FlowReady && r.Host != null && r.Host.Player) { rig = r; life = r.GetComponent<SwarmLife>(); }
                one = Object.FindAnyObjectByType<OneRig>(); T = Object.FindAnyObjectByType<TerrainOne>(); wood = Object.FindAnyObjectByType<WoodFireRig>(); yield return null;
            }
            body = Object.FindAnyObjectByType<ColdBody>(); yield return Wait(5f); var home = T.Player.transform.position; float began = Time.realtimeSinceStartup; Check(!SwarmGlow.IceBlue, "the switch is OFF by default"); wreck = home; Pose("as he woke, nothing touched yet"); yield return TakeTheRifle(); Pose("with the rifle, by the rifle's place"); one.Move.Place(home, 0f); yield return Wait(2f); if (!Pose("with the rifle, back where he woke")) Say("  NOTE he stands bent, as the game itself has him now (MixBody, not this tool): the pictures show him so");
            Say("FORCED: he and the machines are put in place by code, warmth and health are held, the clock is set, other machines are taken away"); yield return Hour(22f, 40f);

            // 1: a group at night, by a fire and away from it
            foreach (bool fire in new[] { true, false })
            {
                string n = fire ? "1a_group_by_the_fire" : "1b_group_away_from_the_fire"; if (!Find(fire, group, out var at, out float deg, out var put)) { Check(false, $"{n}: a place with a clear view"); continue; }
                yield return Stand(at, deg); rig.Frozen = true; Put(put); yield return Hunted(1.5f); Freeze(); yield return Frames(3); int s = InFrame(n); Check(s >= 3, $"{n}: {s} of {mine.Count} machines are seen, the nearest fire {FireM(at):0.0} m from him"); yield return Shoot(n, true); Go(); rig.Frozen = false;
            }

            // 2: the bite, wound up and as it lands
            Vector3 biteAt = home; float biteDeg = 0f; List<Vector3> bitePut = null; bool place = Find(false, near, out biteAt, out biteDeg, out bitePut); Check(place, "2: an open place for the bite");
            if (place)
            {
                yield return Stand(biteAt, biteDeg); Put(bitePut); track = mine.FirstOrDefault(); side = 50f; yield return Bite(false); bool got = Time.timeScale == 0f; Check(got, "2: a bite wound up");
                if (got)
                {
                    yield return Frames(3); int s = InFrame("2a_bite_wind_up"); Check(s == 1, "2a: the biter is seen"); yield return Shoot("2a_bite_wind_up", true); { float nm = SwarmGlow.NearM; SwarmGlow.NearM = 0f; yield return Shoot("2a_bite_wind_up_plain_ring", false); SwarmGlow.NearM = nm; } Go(); yield return Bite(true); got = Time.timeScale == 0f; Check(got, "2b: the bite landed");
                    if (got) { yield return Frames(3); InFrame("2b_bite_lands"); yield return Shoot("2b_bite_lands", true, 0.45f); Go(); }
                }
                Go();
            }

            // 3: a sleeper frozen, then waking: the nearest one that can be seen well
            SwarmSleeper sl = null; bool ok = false; Vector3 slAt = Vector3.zero; float slDeg = 0f; var sleepers = SwarmSleeper.All.Where(x => x && !x.Taken).OrderBy(x => Flat(x.transform.position - home).magnitude).ToList(); Check(sleepers.Count > 0, $"3: {sleepers.Count} sleepers stand in the world");
            foreach (var x in sleepers)
            {
                if (ok) break; sl = x; own = x.transform; yield return Far(x.Front + x.transform.forward * 8f); int off = 0, full = 0, hid = 0; string by = "";
                foreach (float m in new[] { 5.5f, 6.5f, 4.5f, 7.5f, 3.5f }) foreach (float a in new[] { 20f, -20f, 35f, -35f, 0f, 50f, -50f })
                {
                    if (ok) break; var q = On(sl.Front + Quaternion.Euler(0f, a, 0f) * sl.transform.forward * m); var d = Flat(sl.Front - q); slDeg = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg - 14f;
                    if (!T.Ground.Contains(q.x, q.z)) { off++; continue; } if (Physics.CheckCapsule(q + Vector3.up * 0.8f, q + Vector3.up * 1.6f, 0.35f, ~0, QueryTriggerInteraction.Ignore)) { full++; continue; }
                    if (Blocked(q + Vector3.up * 2.1f - Dir(slDeg) * 1.8f + Dir(slDeg + 90f) * 0.4f, sl.Front + Vector3.up * 1.2f + sl.transform.forward * 0.5f)) { hid++; by = blocker; continue; } ok = true; slAt = q;
                }
                Say($"  the sleeper {x.name} at ({x.transform.position.x:0}, {x.transform.position.z:0}): {(ok ? $"seen from {Flat(slAt - x.Front).magnitude:0.0} m" : $"no place (off the land {off}, no room {full}, hidden {hid}, last behind {by})")}");
            }
            own = sl ? sl.transform : null;
            if (sl)
            {
                Check(ok, "3: a place before the sleeper with a clear view");
                if (ok)
                {
                    yield return Stand(slAt, slDeg); sl.GateSetThaw(0f); yield return Wait(1f); Freeze(); yield return Frames(3); InFrame("3a_sleeper_frozen"); Check(Seen(sl.Front + Vector3.up * 1.2f + sl.transform.forward * 0.4f, out _), "3a: the sleeper is seen"); yield return Shoot("3a_sleeper_frozen", false); Go();
                    int p0 = sl.Pulses; sl.GateFaceC = 40f; sl.GateLit = 1; sl.GateSetThaw(0.7f); float t = Time.time; while (sl.Pulses == p0 && Time.time - t < 40f) { Keep(); yield return null; }
                    Check(sl.Pulses > p0, "3b: it beats by itself as it wakes"); yield return Wait(0.2f); Freeze(); yield return Frames(3); InFrame("3b_sleeper_waking"); Say($"  3b: thaw {sl.Thaw:0.00}, {Time.time - sl.LastBeatT:0.00} s after its beat, the ring {sl.RingR:0.0} m out"); yield return Shoot("3b_sleeper_waking", false); Go(); sl.GateLit = 0; sl.GateSetThaw(0f);
                }
                // 4: from behind with the core on his back, a machine in the frame
                if (place)
                {
                    yield return Far(biteAt); yield return Stand(biteAt, biteDeg); sl.TakeNow(T.Player.transform); rig.Frozen = true; var p = On(biteAt + Dir(biteDeg) * 5f + Dir(biteDeg + 90f) * 1.8f); Put(new[] { p }); yield return Hunted(1.5f); Freeze(); yield return Frames(3);
                    int s = InFrame("4_core_on_his_back"); Check(s == 1 && sl.CarriedShown, "4: the core is on his back and the machine is seen"); yield return Shoot("4a_core_from_behind", false); var me = T.Player.transform.position; eyeTo = me + Vector3.up * 1.25f; var ball = GameObject.Find("carried core"); var behind = Vector3.ProjectOnPlane(ball.transform.position - ball.GetComponent<SwarmCarried>().Body.GetBoneTransform(HumanBodyBones.Hips).position, Vector3.up).normalized; eyeAt = eyeTo + Quaternion.AngleAxis(80f, Vector3.up) * behind * 2.4f; if (Blocked(eyeTo, eyeAt.Value)) eyeAt = eyeTo + Quaternion.AngleAxis(-80f, Vector3.up) * behind * 2.4f; Check(!Blocked(eyeTo, eyeAt.Value), "4b: a clear view from the side"); yield return Shoot("4b_core_from_the_side", false); eyeAt = eyeTo + behind * 2.4f; Check(!Blocked(eyeTo, eyeAt.Value), "4c: a clear view from straight behind"); yield return Shoot("4c_core_from_straight_behind", false); eyeAt = null; Go(); rig.Frozen = false; sl.Refreeze(); life.Lost = false; yield return Wait(0.5f); Check(!sl.CarriedShown, "the core is back in the sleeper");
                }
            }

            // 5: a white day with fog
            yield return Hour(13f, 40f);
            if (Find(false, far, out var dayAt, out float dayDeg, out var dayPut))
            { yield return Stand(dayAt, dayDeg); rig.Frozen = true; Put(dayPut); yield return Hunted(1.5f); Freeze(); yield return Frames(3); int s = InFrame("5_white_day"); Check(s >= 3, $"5: {s} of {mine.Count} machines are in the frame with nothing solid before them (the fog may still hide them)"); yield return Shoot("5_white_day", true); Go(); rig.Frozen = false; }
            else Check(false, "5: a place with a clear view");

            // 6: hand-size cobbles round a fire, from his eye height at 2 m (the Office Lead, 29 Dec)
            yield return Hour(22f, 40f); yield return Cobbles();

            // the films, last: a stopped run still has the pictures
            if (Arg("-iceClip") && place)
            {
                yield return Hour(22f, 40f);
                foreach (bool blue in new[] { false, true })
                {
                    yield return Stand(biteAt, biteDeg); SwarmGlow.IceBlue = blue; Put(bitePut); track = mine.FirstOrDefault(); side = 50f; int b0 = life.Bites, f = 0; float bitT = -9f, w0 = Time.time; while (life.BiteWind(track) <= 0f && Time.time - w0 < 25f) { Keep(); life.Call(T.Player.transform.position, 60f); yield return null; } /* the film starts as it winds up */ Time.captureDeltaTime = 1f / 30f; string sub = blue ? "clip_ON" : "clip_OFF"; Directory.CreateDirectory(Path.Combine(dir, sub));
                    while (f < 75) { Keep(); life.Call(T.Player.transform.position, 60f); if (life.Bites > b0) { b0 = life.Bites; bitT = Time.time; } Render($"{sub}/f{f:000}.jpg", true, Mathf.Clamp01(1f - (Time.time - bitT) / 0.25f) * 0.45f); f++; yield return null; }
                    Time.captureDeltaTime = 0f; Check(bitT > 0f, $"{sub}: {f} frames, a bite lands in them"); SwarmGlow.IceBlue = false;
                }
            }
            Clear(); Say($"the scenes took {(Time.realtimeSinceStartup - began) / 60f:0.0} minutes");
        }
    }
}
