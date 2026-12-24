using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using GE.Survival.Core;
using GE.Survival.Playground.EditorTools;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Vehicle.EditorTools
{
    // VEH-1: the gate. It looks for bugs only; how it drives is for the director. Two Plays in one Unity (domain reload off, as he plays), real key presses.
    //   VEH_ONLY=timing: the snow redraw at 10 m/s alone. VEH_ONLY=speed: what the presets settle at in fresh snow. VEH_ONLY=panel: pictures of the panel (in a window). VEH_ONLY=quick: one preset. VEH_STILLS=<folder>: pictures on the way.
    public static partial class VehicleGate
    {
        const string Out = "../reports/vehicle/veh1/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>();
        static readonly StringBuilder log = new StringBuilder();
        static readonly List<string> fails = new List<string>();
        static int play, errors;
        static string firstError, only, stills;
        static double t0;
        static VehicleHost H;
        static VehicleBody C => H.Car;

        public static void Run()
        {
            only = System.Environment.GetEnvironmentVariable("VEH_ONLY") ?? "";
            stills = System.Environment.GetEnvironmentVariable("VEH_STILLS");
            log.Clear();
            fails.Clear();
            jobs.Clear();
            errors = 0;
            firstError = "";
            play = 0;
            Directory.CreateDirectory(Out);
            bool off = EditorSettings.enterPlayModeOptionsEnabled && (EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableDomainReload) != 0;
            Log($"VEH-1 gate; domain reload is {(off ? "off, as he plays" : "ON")}{(only == "" ? "" : "; only " + only)}");
            if (!off) Fail("domain reload is on: two Plays prove nothing");
            VehiclePresets.TestPath = Path.GetFullPath("Temp/VehiclePresets_gate.json");
            File.Delete(VehiclePresets.TestPath);
            Application.logMessageReceived += OnLog;
            VehicleTools.MakeScene();
            EditorSceneManager.OpenScene(VehicleTools.ScenePath);
            t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            next = true;
        }
        static bool next;
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 5400) { Fail("timeout"); Done(); return; }
            if (next)
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                next = false;
                if (play == 2 || play == 1 && (only is "timing" or "speed" or "panel" or "tow" or "short")) { Done(); return; }
                play++;
                H = null;
                Log($"---- Play {play}");
                EditorApplication.isPlaying = true;
                return;
            }
            if (H || !EditorApplication.isPlaying) return;
            H = Object.FindAnyObjectByType<VehicleHost>();
            if (!H) return;
            FreeClimbKeys.Begin();
            CursorGate.Driven = true;
            jobs.Clear();
            jobs.Push(only == "timing" ? TimingOnly() : only == "speed" ? Speeds() : only == "panel" ? PanelShots() : only == "tow" ? TowOnly() : only == "short" ? Short() : only == "sound" ? Sounds() : only == "modules" ? Modules() : Whole());
            H.FrameDone += Tick;
        }
        static void Tick()
        {
            if (jobs.Count == 0) return;
            if (hearing) Hear();
            try
            {
                while (jobs.Count > 0)
                {
                    var top = jobs.Peek();
                    if (!top.MoveNext()) jobs.Pop();
                    else if (top.Current is IEnumerator inner) jobs.Push(inner);
                    else break;
                }
                FreeClimbKeys.Tick();
            }
            catch (System.Exception e) { Fail("exception " + e); jobs.Clear(); }
            if (jobs.Count > 0) return;
            FreeClimbKeys.End();
            CursorGate.Driven = false;
            Time.captureFramerate = 0;
            EditorApplication.isPlaying = false;
            next = true;
        }
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            errors++;
            if (firstError == "") firstError = msg + " | " + (stack ?? "").Split('\n')[0];
        }
        static void Log(string s) { log.AppendLine(s); Debug.Log("VEH " + s); }
        static void Fail(string s) { fails.Add($"Play {play}: {s}"); Log("FAILED: " + s); }
        static void Done()
        {
            EditorApplication.update -= Step;
            Application.logMessageReceived -= OnLog;
            VehiclePresets.TestPath = null;
            if (errors > 0) fails.Add($"{errors} errors in the log, the first: {firstError}");
            Log($"==== {(fails.Count == 0 ? "PASSED" : $"FAILED: {fails.Count}")}, {EditorApplication.timeSinceStartup - t0:0} s");
            foreach (var f in fails) log.AppendLine("  " + f);
            File.WriteAllText((only is "sound" or "modules" ? "../reports/vehicle/veh2/" : Out) + (only == "timing" ? "timing.txt" : only == "" ? "gate.txt" : only + ".txt"), log.ToString());
            EditorApplication.Exit(fails.Count == 0 ? 0 : 1);
        }

        // ---------------- helpers ----------------
        static string at = "";
        static Transform head;
        static Vector3 lastAt;
        static int putAt;
        static float sat, inTop, inS;
        static float headTop, maxGap, maxV, high;
        static readonly HashSet<string> said = new HashSet<string>();
        static void Once(string s) { if (said.Add(at + s)) Fail($"{at}: {s}"); }
        // looked at in every frame of every drive
        static void Watch(float flyM)
        {
            Body(C, "the vehicle", flyM);
            // put somewhere else by the gate: he is moved into the seat in his own turn, a frame later
            if ((C.transform.position - lastAt).sqrMagnitude > 4f) putAt = Time.frameCount;
            lastAt = C.transform.position;
            sat = H.Riding ? sat + Time.deltaTime : 0f;
            if (H.Riding && C.Roofed && Time.frameCount > putAt + 2)
            {
                if (!head) head = H.Player.GetComponentsInChildren<Animator>().Select(o => o.isHuman ? o.GetBoneTransform(HumanBodyBones.Head) : null).FirstOrDefault(o => o);
                // the head bone is at the neck: 0.22 m more to the crown
                if (!head) Once("no head bone found to check the roof with");
                else
                {
                    float top = C.transform.InverseTransformPoint(head.position).y + 0.22f;
                    headTop = Mathf.Max(headTop, top);
                    if (only == "short" && (top > H.Spec.heightM || Time.frameCount - putAt < 40 && Time.frameCount % 4 == 0)) Log($"      head {at}: {Time.frameCount - putAt} frames after the put, top {top:0.00} of {H.Spec.heightM:0.00}, his feet {H.Player.transform.position.y - C.transform.TransformPoint(C.Seat).y:0.00} off the seat, head {head.position.y - C.transform.TransformPoint(C.Seat).y:0.00} over it, car {C.transform.position.y:0.00} at {C.Rb.linearVelocity.y:0.00} m/s, tilt {Vector3.Angle(C.transform.up, Vector3.up):0}");
                    // the crouch comes in over 0.1 s: that long he may be through it, and it is written down
                    if (top > H.Spec.heightM && sat < 0.25f) { inTop = Mathf.Max(inTop, top - H.Spec.heightM); inS = Mathf.Max(inS, sat); }
                    else if (top > H.Spec.heightM) Once($"his head is {top - H.Spec.heightM:0.00} m through the roof");
                }
            }
            if (H.Riding && H.Camera.Faded > 0) Once("the camera makes the hull see-through");
            if (H.Tow == null) return;
            Body(H.Tow.Sled, "the sledge", flyM);
            maxGap = Mathf.Max(maxGap, H.Tow.Gap);
            if (!H.Tow.Joint) Once("the tow is gone");
            else if (H.Tow.Gap > 0.25f) Once($"the hitch is {H.Tow.Gap:0.00} m apart");
        }
        static void Body(VehicleBody b, string who, float flyM)
        {
            var p = b.Rb.position;
            var v = b.Rb.linearVelocity;
            if (!float.IsFinite(p.x + p.y + p.z + v.x + v.y + v.z)) { Once(who + " is not a number"); return; }
            if (!H.Inside.Contains(new Vector2(p.x, p.z))) { Once($"{who} left the ground at {p}"); return; }
            float over = p.y - H.Ground.FirmHeight(p.x, p.z);
            // on its side or its roof its own zero is above the ground, never far under it
            if (over < -0.7f) Once($"{who} is {-over:0.0} m under the ground at {p}");
            if (over > flyM) Once($"{who} is {over:0.0} m in the air at {p}");
            if (v.magnitude > 45f) Once($"{who} goes {v.magnitude:0} m/s");
            if (b == C) { maxV = Mathf.Max(maxV, v.magnitude); high = Mathf.Max(high, over); }
        }
        static IEnumerator Go(float s, float flyM = 4f, System.Func<bool> until = null)
        {
            for (float t = 0f; t < s && (until == null || !until()); t += Time.deltaTime) { Watch(flyM); yield return null; }
        }
        static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }
        static void Keys(float gas, float steer, bool brake = false) { FreeClimbKeys.Move(steer, gas); FreeClimbKeys.Hold(Key.Space, brake); }
        static void Toward(Vector3 to, float gas = 1f)
        {
            var d = to - C.transform.position;
            float off = Mathf.DeltaAngle(C.transform.eulerAngles.y, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg);
            // a key is on or off: tapped when it is nearly straight
            Keys(gas, Mathf.Abs(off) > 12f || Mathf.Abs(off) > 2f && Time.frameCount % 4 < 2 ? Mathf.Sign(off) : 0f);
        }
        static IEnumerator Ready()
        {
            while (!H.Ready || !H.Rig.Ready || !H.Car) yield return null;
            yield return Frames(20);
        }
        static IEnumerator In()
        {
            if (H.Riding) yield break;
            // on his feet, as a player is: in the air he took the fall pose into the seat, and the roof check passed on that.
            // Beside a ramp's edge he falls off: then from the other side, or from in front
            var turn = Quaternion.Euler(0f, C.transform.eulerAngles.y, 0f);
            float wide = H.Spec.widthM * 0.5f + 0.9f;
            foreach (var o in new[] { new Vector3(wide, 0.2f, 0f), new Vector3(-wide, 0.2f, 0f), new Vector3(0f, 0.2f, H.Spec.lengthM * 0.5f + 0.9f) })
            {
                H.Player.Teleport(C.transform.position + turn * o, 0f);
                for (int k = 0; k < 60 && (k < 3 || !H.Player.Grounded); k++) yield return null;
                yield return Frames(10);
                if (!H.Player.Grounded) continue;
                FreeClimbKeys.Tap(Key.E);
                yield return Frames(6);
                if (H.Riding) yield break;
            }
            Once($"E did not put him in ({H.Note})");
        }
        static void Shot(string name)
        {
            if (string.IsNullOrEmpty(stills)) return;
            Directory.CreateDirectory(stills);
            var cam = H.Camera.Cam;
            var rt = RenderTexture.GetTemporary(960, 540, 24);
            var old = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var t = new Texture2D(960, 540, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, 960, 540), 0, 0);
            t.Apply();
            RenderTexture.active = null;
            cam.targetTexture = old;
            RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(Path.Combine(stills, name.Replace(' ', '_') + ".png"), t.EncodeToPNG());
            Object.Destroy(t);
        }

        // ---------------- the parts ----------------
        static readonly string[] four = { "light scout", "sledge hauler", "heavy crawler", "wheeled truck" };
        const string Mine = "gate's own";
        static IEnumerator Whole()
        {
            yield return Ready();
            Time.captureFramerate = 60; // the same steps on any machine
            var names = H.Presets.Names();
            foreach (var n in four) if (!names.Contains(n)) Fail($"preset \"{n}\" is missing");
            if (play == 1)
            {
                // save, copy, delete, and a number left unsaved
                at = "presets";
                var s = H.Presets.Get(four[0]);
                s.name = Mine;
                s.massKg = 333f;
                H.Presets.Save(s);
                var c = s.Copy(H.Presets.FreeName(Mine));
                H.Presets.Save(c);
                if (!H.Presets.Names().Contains(c.name)) Fail("a copy is not in the list");
                H.Presets.Delete(c.name);
                if (H.Presets.Names().Contains(c.name)) Fail("a deleted preset is still in the list");
                var file = H.Presets.Export(s, Path.GetFullPath("Temp"));
                if (!JsonUtility.FromJson<VehicleSpec>(File.ReadAllText(file)).Same(s)) Fail("the exported file is not the preset");
                // tuned, not saved, then another vehicle and back
                H.Use(H.Presets.Get(four[0]));
                float was = H.Spec.massKg;
                H.Spec.massKg = 444f;
                H.Switch(four[2]);
                if (H.Spec.name != four[2]) Fail("the switch did not take the other preset");
                H.Spec.brake = 0.66f;
                H.Switch(four[0]);
                if (H.Spec.massKg != 444f) Fail($"an unsaved number was lost by driving another vehicle ({H.Spec.massKg})");
                H.Undo();
                if (H.Spec.massKg != was || H.Presets.HasDraft(four[0])) Fail("Undo does not bring the saved number back");
                H.Switch(four[1]);
                if (H.Presets.HasDraft(four[0])) Fail("an unchanged preset is marked as changed");
            }
            else
            {
                at = "presets after a restart";
                if (H.Presets.Get(Mine)?.massKg != 333f) Fail("the saved preset did not come through the restart");
                if (H.Spec.name != Mine || H.Spec.brake != 0.77f) Fail($"the unsaved number did not come through the restart ({H.Spec.name}, brake {H.Spec.brake})");
                if (H.Presets.AsLeft(four[2]).brake != 0.66f) Fail("the other vehicle's unsaved number did not come through the restart");
                H.Presets.DropDraft(four[2]);
                if (H.TowOn) Fail("the tow is on, it was left off");
            }
            var list = only == "quick" ? four.Take(1).ToArray() : four;
            foreach (var n in list)
            {
                at = n;
                H.SetTow(false);
                H.Use(H.Presets.Get(n));
                yield return In();
                if (!H.Riding) yield break;
                // each meets the lanes as they were made, not the last one's ruts
                H.FreshSnow();
                yield return Frames(30);
                yield return Lanes(n);
                yield return Park(n);
                yield return Flip(n);
            }
            yield return Hulls();
            yield return Towing(only == "quick" ? new[] { "sledge hauler" } : four);
            yield return Exits();
            if (play == 1 && only == "") yield return Ends();
            yield return Timing();
            // left for the next Play: a preset of his with one number moved and not saved
            H.SetTow(false);
            var last = H.Presets.Get(Mine);
            last.brake = 0.77f;
            H.Use(last);
            Keys(0f, 0f);
            yield return Frames(60);
            Log($"   Play {play} is stopped with him {(H.Riding ? "in the vehicle" : "on foot")}");
        }

        static IEnumerator Lanes(string n, VehicleCourse.Lane one = null)
        {
            foreach (var l in H.Course.Lanes)
            {
                if (one != null && l != one) continue;
                at = $"{n}, {l.Name}";
                H.GoTo(l);
                maxV = high = 0f;
                yield return Go(0.5f);
                float s = 0f, slip = 0f, z0 = C.transform.position.z, x0 = C.transform.position.x;
                float fly = l.SlopeDeg > 0f || l.Land ? 20f : 4f;
                float most = l.Land ? 45f : l.SlopeDeg > 0f ? 30f : l == H.Course.Bumps ? 30f : l == H.Course.Slalom ? 40f : 14f;
                bool shot = false;
                for (; s < most; s += Time.deltaTime)
                {
                    var p = C.transform.position;
                    if (C.Spinning) slip += Time.deltaTime;
                    if (l.Land)
                    {
                        if (p.x > H.Course.X1 - 25f) break;
                        Toward(new Vector3(p.x + 15f, 0f, l.Half + VehicleCourse.LandZ + 45f * Mathf.Sin((p.x - x0) * 0.04f)));
                    }
                    else
                    {
                        if (p.z > l.End - (l == H.Course.Bumps ? 4f : 12f)) break;
                        float x = l.X;
                        if (l == H.Course.Slalom)
                        {
                            int k = Mathf.Clamp(Mathf.CeilToInt((p.z - 20f) / 14f), 0, 11);
                            x += (k % 2 == 0 ? 1f : -1f) * (H.Spec.widthM * 0.5f + 1.6f);
                            Toward(new Vector3(x, 0f, Mathf.Max(p.z + 3f, 20f + k * 14f)), C.Speed > 5f ? 0f : 1f);
                        }
                        else Toward(new Vector3(x, 0f, p.z + 12f));
                    }
                    if (!shot && s > 5f) { shot = true; if (play == 1) Shot(at); }
                    if (only == "short" && Mathf.FloorToInt(s) != Mathf.FloorToInt(s - Time.deltaTime)) Log($"      {s:0} s: x {p.x - l.X:0.0}, z {p.z:0.0}, yaw {C.transform.eulerAngles.y:0}, {C.Speed:0.0} m/s{(C.Spinning ? ", no grip" : "")}");
                    Watch(fly);
                    yield return null;
                }
                var e = C.transform.position;
                float far = l.Land ? e.x - x0 : e.z - z0;
                string how = l.SlopeDeg > 0f ? e.z > l.TopZ + 2f ? $"UP in {s:0.0} s" : $"does not get up (as far as {Mathf.Max(0f, e.z - l.Foot):0} m of {l.TopZ - l.Foot:0})" : $"{far:0} m in {s:0.0} s";
                Log($"   {at}: {how}, top {maxV:0.0} m/s, no grip {slip:0.0} s, highest {high:0.0} m{(C.Upright ? "" : ", ENDED ON ITS SIDE")}");
                if (!C.Upright) { FreeClimbKeys.Tap(Key.R); yield return Go(1f, fly); if (!C.Upright) Fail($"{at}: R did not set it upright"); }
                Keys(0f, 0f);
            }
            if (H.Course.Lanes.Count == 0) yield break;
            // into the boulder at full speed
            at = $"{n}, into the boulder";
            var b = H.Course.Boulder;
            H.GoTo(new Vector3(b.x, 0f, b.z + 40f), 180f);
            for (float s = 0f; s < 9f; s += Time.deltaTime) { Toward(b); Watch(4f); yield return null; }
            var q = C.transform.position;
            if (Vector2.Distance(new Vector2(q.x, q.z), new Vector2(b.x, b.z)) < 1.2f && q.y < 2f) Fail($"{at}: it is inside the boulder");
            Keys(0f, 0f);
        }

        static IEnumerator Park(string n)
        {
            var l = H.Course.Lanes.Find(o => o.SlopeDeg == 15f && o.Loose == 0f);
            foreach (float yaw in new[] { 0f, 90f, 180f })
            {
                at = $"{n}, parked on 15 packed, heading {yaw:0}";
                float z = (l.Foot + l.TopZ) * 0.5f;
                H.GoTo(new Vector3(l.X, 0f, z), yaw);
                Keys(0f, 0f, true);
                yield return Go(1.5f);
                var p = C.Rb.position;
                yield return Go(5f);
                float d = Vector3.Distance(p, C.Rb.position);
                if (d > 0.1f) Fail($"{at}: with the brake on it moved {d:0.00} m in 5 s");
                Keys(0f, 0f);
                yield return Frames(3);
                FreeClimbKeys.Tap(Key.E);
                yield return Go(1f);
                if (H.Riding) Fail($"{at}: E did not let him out ({H.Note})");
                p = C.Rb.position;
                yield return Go(4f);
                float d2 = Vector3.Distance(p, C.Rb.position);
                if (d2 > 0.1f) Fail($"{at}: empty it moved {d2:0.00} m in 4 s");
                Log($"   {at}: {d * 100f:0.0} cm in 5 s with the brake, {d2 * 100f:0.0} cm in 4 s empty");
                yield return In();
            }
        }

        static IEnumerator Flip(string n)
        {
            at = $"{n}, on its roof";
            H.GoTo(H.Course.Lanes[0]);
            C.Rb.position += Vector3.up * (H.Spec.heightM + 0.5f);
            C.Rb.rotation = Quaternion.Euler(0f, 0f, 170f);
            C.transform.SetPositionAndRotation(C.Rb.position, C.Rb.rotation);
            yield return Go(3f);
            bool lay = !C.Upright;
            FreeClimbKeys.Tap(Key.R);
            yield return Go(1.5f);
            if (!C.Upright) Fail($"{at}: R did not set it upright");
            var p = C.transform.position;
            Keys(1f, 0f);
            yield return Go(3f);
            Keys(0f, 0f);
            float d = Vector3.Distance(p, C.transform.position);
            if (d < 1f) Fail($"{at}: after R it does not drive ({d:0.0} m)");
            Log($"   {at}: {(lay ? "lay there" : "rolled back by itself")}, R, then {d:0.0} m in 3 s");
        }

        static IEnumerator Towing(string[] list)
        {
            foreach (var n in list)
            {
                at = n + " towing";
                H.Use(H.Presets.Get(n));
                H.SetTow(true);
                H.FreshSnow();
                yield return Frames(30);
                yield return In();
                foreach (var l in H.Course.Lanes)
                {
                    at = $"{n} towing, {l.Name}";
                    if (l.Land) { yield return TowLand(l, only == "tow"); continue; }
                    H.GoTo(l);
                    maxV = maxGap = 0f;
                    float s = 0f, x0 = C.transform.position.x, z0 = C.transform.position.z, late = 0f, z8 = 0f, fly = l.SlopeDeg > 0f ? 20f : 4f;
                    for (; s < 12f; s += Time.deltaTime)
                    {
                        var p = C.transform.position;
                        Toward(new Vector3(l.X + (l == H.Course.Slalom ? 5f * Mathf.Sin(p.z * 0.15f) : 0f), 0f, p.z + 8f));
                        if (s < 9f) { late = s; z8 = p.z; }
                        Watch(fly);
                        yield return null;
                    }
                    if (play == 1 && l == H.Course.Lanes[1]) Shot(at);
                    float steady = (C.transform.position.z - z8) / Mathf.Max(0.1f, s - late);
                    // backwards into the bar, steering: it folds, it must not break
                    Keys(-1f, 1f);
                    yield return Go(3f, fly);
                    Keys(0f, 0f);
                    Log($"   {at}: {z8 - z0:0} m in 9 s, then {steady:0.0} m/s, hitch at most {maxGap * 100f:0.0} cm apart");
                }
                H.SetTow(false);
            }
        }

        // Art's hull is the one drawn, its moving parts hang where Art's table puts them (stretched to the preset), and it is as big as the solid box
        static IEnumerator Hulls()
        {
            foreach (var n in four)
            {
                at = n + " hull";
                H.Use(H.Presets.Get(n));
                H.GoTo(H.Course.Lanes[0]);
                yield return Go(1.5f);
                var look = C.GetComponent<VehicleLook>();
                if (!look.FromArt) { Fail($"{at}: Art's hull is not drawn"); continue; }
                var z = look.Root.localScale;
                int parts = 0;
                foreach (Transform p in look.Root)
                {
                    bool ski = p.name.Contains("_Ski_"), wheel = p.name.Contains("_Wheel_"), track = p.name.Contains("_Track");
                    if (!ski && !wheel && !track) continue;
                    parts++;
                    var want = ski ? new Vector3(0.468f, 0f, 0.98f) : wheel ? new Vector3(0.85f, 0.6f, 1.564f) : p.name == "Sled_Track" ? new Vector3(0f, 0.165f, -0.62f) : new Vector3(0.938f, 0.45f, 0f);
                    if (p.name.EndsWith("_L") || p.name.EndsWith("BL") || p.name.EndsWith("FL")) want.x = -want.x;
                    if (p.name.Contains("_Wheel_B")) want.z = -want.z;
                    var off = p.localPosition - want;
                    if (Mathf.Abs(off.x) > 0.01f || Mathf.Abs(off.z) > 0.01f || Mathf.Abs(off.y) > C.S.travelM / z.y + 0.02f) Fail($"{at}: {p.name} is at {p.localPosition:0.00}, Art's place is {want:0.00}");
                }
                if (parts != (C.S.runs == Runs.Wheels ? 4 : C.S.runs == Runs.Tracks ? 2 : 3)) Fail($"{at}: {parts} moving parts found");
                var back = Quaternion.Inverse(C.transform.rotation);
                Bounds? all = null;
                foreach (var f in look.Root.GetComponentsInChildren<MeshFilter>())
                {
                    var b = f.sharedMesh.bounds;
                    for (int k = 0; k < 8; k++)
                    {
                        var corner = b.center + Vector3.Scale(b.extents, new Vector3(k % 2 * 2 - 1, k / 2 % 2 * 2 - 1, k / 4 * 2 - 1));
                        // a wheel is round: turned, the corners of its box stand out further than it does
                        var world = f.name.Contains("_Wheel_") ? f.transform.position + look.Root.rotation * Vector3.Scale(f.transform.lossyScale, corner) : f.transform.TransformPoint(corner);
                        var q = back * (world - C.transform.position);
                        if (all == null) all = new Bounds(q, Vector3.zero); else { var a = all.Value; a.Encapsulate(q); all = a; }
                    }
                }
                var size = all.Value.size;
                if (Mathf.Abs(size.x - C.S.widthM) > 0.15f || Mathf.Abs(size.z - C.S.lengthM) > 0.15f) Fail($"{at}: drawn {size:0.00}, the preset is {C.S.widthM:0.00} wide, {C.S.lengthM:0.00} long");
                Log($"   {at}: {parts} moving parts in place, drawn {size.x:0.00} x {size.y:0.00} x {size.z:0.00} m, stretched {z:0.00}");
                if (play != 1) continue;
                var cam = H.Camera.Cam.transform;
                var (was, turn) = (cam.position, cam.rotation);
                cam.position = C.transform.TransformPoint(new Vector3(C.S.widthM * 0.9f + 1.8f, C.S.heightM + 0.5f, C.S.lengthM * 0.5f + 2.6f));
                cam.LookAt(C.transform.TransformPoint(new Vector3(0f, C.S.heightM * 0.45f, 0f)));
                Shot(at);
                cam.SetPositionAndRotation(was, turn);
            }
        }
        // the crawler's and the truck's parking, the crawler's slalom and the getting out, with the head's height written down
        static IEnumerator Short()
        {
            yield return Ready();
            Time.captureFramerate = 60;
            foreach (var n in new[] { four[2], four[3] })
            {
                at = n;
                H.Use(H.Presets.Get(n));
                yield return In();
                H.FreshSnow();
                yield return Frames(30);
                if (n == four[2]) yield return Lanes(n, H.Course.Slalom);
                yield return Park(n);
                yield return Flip(n);
            }
            yield return Hulls();
            yield return Exits();
        }
        static IEnumerator TowOnly()
        {
            yield return Ready();
            yield return Hulls();
            foreach (var n in four)
            {
                at = n + " towing";
                H.Use(H.Presets.Get(n));
                H.SetTow(true);
                H.FreshSnow();
                yield return Frames(30);
                yield return In();
                var l = H.Course.Square;
                at = $"{n} towing, {l.Name}";
                yield return TowLand(l, true);
                H.SetTow(false);
            }
        }
        // the same weaving way over the game's land as without the sledge, as long; what it covers is measured along the way it went, and standing still with W down is a fault
        static IEnumerator TowLand(VehicleCourse.Lane l, bool trace)
        {
            H.GoTo(l);
            maxV = maxGap = 0f;
            yield return Go(0.5f);
            float x0 = C.transform.position.x, s = 0f, way = 0f, way9 = -1f, still = 0f, longest = 0f, slip = 0f, next = 0f;
            var was = C.transform.position;
            Vector3 stuckAt = default;
            float needN = 0f, haveN = 0f;
            for (; s < 45f; s += Time.deltaTime)
            {
                var p = C.transform.position;
                if (p.x > H.Course.X1 - 25f) break;
                Toward(new Vector3(p.x + 15f, 0f, l.Half + VehicleCourse.LandZ + 45f * Mathf.Sin((p.x - x0) * 0.04f)));
                float d = Vector2.Distance(new Vector2(p.x, p.z), new Vector2(was.x, was.z));
                was = p;
                way += d;
                if (C.Spinning) slip += Time.deltaTime;
                if (s > 2f && C.Rb.linearVelocity.magnitude < 0.3f) { still += Time.deltaTime; if (still > longest) 
                    {
                        longest = still;
                        stuckAt = p;
                        // what the numbers of this preset give here, and what this slope and snow ask
                        var v = C.S;
                        var t = H.Tow.Sled;
                        float a = Mathf.Asin(C.transform.forward.y), b = Mathf.Asin(t.transform.forward.y), w = v.massKg * 9.81f, u = t.S.massKg * 9.81f;
                        haveN = Mathf.Min(v.engineN, v.gripSnow * w * Mathf.Cos(a));
                        needN = w * (Mathf.Sin(a) + (v.drag + v.snowDrag * C.LooseNow) * Mathf.Cos(a)) + u * (Mathf.Sin(b) + (t.S.drag + t.S.snowDrag * t.LooseNow) * Mathf.Cos(b));
                    }
 } else still = 0f;
                if (way9 < 0f && s >= 9f) way9 = way;
                if (trace && s >= next)
                {
                    next += 1f;
                    var t = H.Tow.Sled;
                    Log($"      {s:0} s: {way:0.0} m, x {p.x - x0:0.0} z {p.z:0.0}, {C.Speed:0.0} m/s, nose up {-Mathf.DeltaAngle(0f, C.transform.eulerAngles.x):0} deg, yaw {C.transform.eulerAngles.y:0}, places down {C.DownShare:0.00}, {C.On}{(C.Spinning ? ", NO GRIP" : "")}; sledge {t.Speed:0.0} m/s, yaw {t.transform.eulerAngles.y:0}, down {t.DownShare:0.00}, {t.On}");
                }
                Watch(20f);
                yield return null;
            }
            float net = C.transform.position.x - x0, end = C.Rb.linearVelocity.magnitude;
            Log($"   {at}: {way9:0} m of way in 9 s; {way:0} m of way and {net:0} m across in {s:0.0} s, {end:0.0} m/s at the end, top {maxV:0.0} m/s, no grip {slip:0.0} s, longest stand {longest:0.0} s, hitch at most {maxGap * 100f:0.0} cm apart");
            if (longest > 3f)
            {
                string why = $"stops for {longest:0.0} s with W down at {stuckAt}: it can push {haveN:0} N, the slope, the snow and the sledge ask {needN:0} N";
                if (haveN > needN * 1.1f) Fail($"{at}: {why}"); else Log($"      TOO HEAVY FOR IT, not a fault of the hitch: {why}");
            }
            Keys(-1f, 1f);
            yield return Go(3f, 20f);
            Keys(0f, 0f);
        }

        // out of it in many places: he is never put inside anything
        static IEnumerator Exits()
        {
            var spots = new List<(Vector3 P, float Yaw)>();
            var c = H.Course;
            foreach (var p in c.Posts.Take(3)) { spots.Add((p + new Vector3(-1.4f, 0f, 0f), 0f)); spots.Add((p + new Vector3(1.4f, 0f, 0f), 180f)); }
            spots.Add((c.Boulder + new Vector3(3.6f, 0f, 0f), 0f));
            spots.Add((c.Boulder + new Vector3(-3.6f, 0f, 0f), 0f));
            var r = H.Inside;
            spots.Add((new Vector3(r.xMin + 1.8f, 0f, 60f), 0f));
            spots.Add((new Vector3(r.xMin + 2.6f, 0f, r.yMin + 3.5f), 90f));
            foreach (var l in c.Lanes.Where(o => o.SlopeDeg > 0f)) { spots.Add((new Vector3(l.X + 4.5f, 0f, l.TopZ - 6f), 0f)); spots.Add((new Vector3(l.X - 4.5f, 0f, l.TopZ + 4f), 180f)); }
            var rnd = new System.Random(3);
            float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a);
            for (int k = 0; k < 14; k++) spots.Add((new Vector3(c.Bumps.X + R(-6f, 6f), 0f, R(52f, 94f)), R(0f, 360f)));
            if (c.Land) for (int k = 0; k < 24; k++) spots.Add((new Vector3(R(VehicleCourse.LandX + 10f, c.X1 - 25f), 0f, R(20f, 200f)), R(0f, 360f)));
            int outs = 0, no = 0;
            var cols = new Collider[16];
            foreach (var n in new[] { four[0], four[2] })
            {
                H.Use(H.Presets.Get(n));
                foreach (var (p, yaw) in spots)
                {
                    at = $"{n}, out at {p.x:0}, {p.z:0}";
                    if (!H.Riding) yield return In();
                    if (!H.Riding) yield break;
                    H.GoTo(p, yaw);
                    Keys(0f, 0f, true);
                    yield return Go(1.2f, 6f);
                    Keys(0f, 0f);
                    yield return Frames(2);
                    FreeClimbKeys.Tap(Key.E);
                    yield return Frames(2);
                    if (H.Riding) { yield return Frames(4); }
                    if (H.Riding) { no++; continue; }
                    outs++;
                    var w = H.Player;
                    float rad = w.Controller.radius, h = w.Controller.height;
                    var foot = w.transform.position;
                    int hit = Physics.OverlapCapsuleNonAlloc(foot + Vector3.up * (rad + 0.05f), foot + Vector3.up * (h - rad), rad * 0.95f, cols);
                    for (int i = 0; i < hit; i++) if (!cols[i].GetComponentInParent<GroundChunks>() && !cols[i].transform.IsChildOf(w.transform)) { Fail($"{at}: he stands inside {cols[i].name}"); break; }
                    yield return Go(0.7f, 6f);
                    float under = H.Ground.FirmHeight(w.transform.position.x, w.transform.position.z) - w.transform.position.y;
                    if (under > 0.5f) Fail($"{at}: he is {under:0.0} m under the ground");
                    if (!w.Controller.enabled || !H.Input.enabled) Fail($"{at}: he has not got his keys back");
                    var from = w.transform.position;
                    FreeClimbKeys.Move(0f, 1f);
                    yield return Go(0.4f, 6f);
                    FreeClimbKeys.Move(0f, 0f);
                    walked = Mathf.Max(walked, Vector3.Distance(from, w.transform.position));
                }
            }
            if (walked < 0.3f) Fail($"after getting out he never walked ({walked:0.0} m)");
            if (outs < 20) Fail($"he got out only {outs} times");
            Log($"   getting in: his head is up to {inTop:0.00} m through the roof, the last of it {inS:0.00} s after E");
            Log($"   out {outs} times, \"no room\" {no} times; he walks after it");
            yield return In();
        }
        static float walked;

        // every slider at both its ends: ugly is fine, broken is not
        static IEnumerator Ends()
        {
            int n = 0;
            foreach (var r in VehicleHost.Rows) foreach (float v in new[] { r.Min, r.Max })
            {
                at = $"{r.F.Name} at {v:0.##}";
                H.Use(H.Presets.Get(four[0]));
                H.SetTow(true);
                if (!H.Riding) yield return In();
                H.GoTo(H.Course.Bumps);
                r.F.SetValue(H.Spec, v);
                H.Changed(r.Shape);
                for (float s = 0f; s < 3f; s += Time.deltaTime) { Keys(1f, s < 1.5f ? 0f : 1f); Watch(9f); yield return null; }
                Keys(0f, 0f);
                n++;
            }
            H.SetTow(false);
            Log($"   {n} slider ends driven over the ridges with the sledge on");
        }

        // the panel, which batch mode never draws: run in a window (no -batchmode), pictures of the whole Game view
        static IEnumerator PanelShots()
        {
            yield return Ready();
            var dir = string.IsNullOrEmpty(stills) ? Path.GetFullPath(Out) : stills;
            Directory.CreateDirectory(dir);
            yield return In();
            Keys(1f, 0f);
            yield return Go(4f);
            ScreenCapture.CaptureScreenshot(Path.Combine(dir, "panel_closed.png"));
            yield return Frames(5);
            Keys(0f, 0f);
            FreeClimbKeys.Tap(Key.Tab);
            yield return Frames(20);
            ScreenCapture.CaptureScreenshot(Path.Combine(dir, "panel_open.png"));
            yield return Frames(10);
            Log("   panel pictures written to " + dir);
        }

        // the speeds the presets settle at, each lane once in fresh snow, alone and with the sledge
        static IEnumerator Speeds()
        {
            yield return Ready();
            Time.captureFramerate = 60;
            foreach (var n in four) foreach (bool tow in new[] { false, true })
            {
                at = n;
                H.Use(H.Presets.Get(n));
                H.SetTow(tow);
                H.FreshSnow();
                yield return Frames(30);
                yield return In();
                headTop = 0f;
                var line = new StringBuilder($"   {n}{(tow ? " towing" : "")}:");
                foreach (var l in H.Course.Lanes.Take(3))
                {
                    H.GoTo(l);
                    float z = 0f;
                    for (float s = 0f; s < 18f; s += Time.deltaTime)
                    {
                        Toward(new Vector3(l.X, 0f, C.transform.position.z + 12f));
                        if (s < 14f) z = C.transform.position.z;
                        Watch(4f);
                        yield return null;
                    }
                    line.Append($" {l.Name} {(C.transform.position.z - z) / 4f:0.0} m/s;");
                    Keys(0f, 0f);
                }
                if (C.Roofed) line.Append($" his crown at most {headTop:0.00} m up, the roof at {H.Spec.heightM:0.00} m;");
                if (!tow) Shot("seat " + n);
                Log(line.ToString());
            }
        }
        // The main thread's own work in cycles: a frame that is long on the clock but not here was waiting (another program had the core, or the picture was not ready)
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern System.IntPtr GetCurrentThread();
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern bool QueryThreadCycleTime(System.IntPtr thread, out ulong cycles);
        static double Cycles() { QueryThreadCycleTime(GetCurrentThread(), out ulong c); return c; }
        static double cyclesPerMs;
        static void CountCycles()
        {
            // the fastest of many short spins: the one nobody interrupted
            cyclesPerMs = 0;
            for (int k = 0; k < 60; k++)
            {
                double c0 = Cycles();
                var sw = System.Diagnostics.Stopwatch.StartNew();
                while (sw.Elapsed.TotalMilliseconds < 2.0) { }
                cyclesPerMs = System.Math.Max(cyclesPerMs, (Cycles() - c0) / sw.Elapsed.TotalMilliseconds);
            }
        }
        static IEnumerator TimingOnly() { yield return Ready(); yield return Timing(); }
        // the snow redraw at 10 m/s, in real time, each part alone
        static IEnumerator Timing()
        {
            at = "timing";
            Time.captureFramerate = 0;
            // 60 pictures a second, as on his screen: faster ones would spread the same marks over more frames and look cheap
            int vs = QualitySettings.vSyncCount, was = Application.targetFrameRate;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;
            H.SetTow(false);
            var s = H.Presets.Get(four[0]);
            s.engineN = 9000f;
            s.gripSnow = 1.5f;
            s.topMs = 10.6f;
            H.Use(s);
            yield return In();
            CountCycles();
            Log("   10 m/s in loose snow, ms:   frame mid / 95% / worst    the snow's own work, all of it: mid / 95% / worst    mean    its parts at 95%: marks, ground, ruts   frames");
            // VEH_PAIR=1: the old way and the new one by turns, three times each, so whatever else the PC does falls on both
            bool pair = System.Environment.GetEnvironmentVariable("VEH_PAIR") == "1";
            var alone = new[] { (false, false, 1f, 2f, false, "no marks"), (true, true, 0f, 0f, false, "both at once"), (true, false, 1f, 2f, false, "packs only"), (false, true, 1f, 2f, false, "ruts only"), (true, true, 1f, 2f, false, "both") };
            var turns = Enumerable.Range(1, 3).SelectMany(k => new[] { (true, true, 1f, 0f, true, $"before {k}"), (true, true, 1f, 0f, false, $"part {k}"), (true, true, 1f, 2f, false, $"spread {k}") }).ToArray();
            foreach (float loose in new[] { 0.3f, 0.6f })
                foreach (var (press, ruts, batch, spread, whole, what) in pair ? turns : alone)
                {
                    GroundChunks.WholePieces = whole;
                    VehicleTracks.SpreadMs = spread;
                    H.FreshSnow();
                    VehicleTracks.Press = press;
                    VehicleTracks.Ruts = ruts;
                    VehicleTracks.BatchM = batch;
                    var l = H.Course.Lanes.Find(o => o.Loose == loose && o.SlopeDeg == 0f);
                    H.GoTo(l);
                    yield return Frames(90);
                    var fr = new List<float>();
                    var gr = new List<float>();
                    var ru = new List<float>();
                    var mk = new List<float>();
                    var sum = new List<float>();
                    var own = new List<float>();
                    float worst = 0f;
                    string worstIs = "";
                    double c0 = Cycles();
                    int gc = System.GC.CollectionCount(0);
                    float v = 0f;
                    int seen = H.Chunks.Rebuilds;
                    for (float t = 0f; t < 20f && C.transform.position.z < 270f; t += Time.unscaledDeltaTime)
                    {
                        Toward(new Vector3(l.X, 0f, C.transform.position.z + 12f));
                        if (C.transform.position.z > 40f)
                        {
                            fr.Add(Time.unscaledDeltaTime * 1000f);
                            gr.Add(H.Chunks.Rebuilds != seen ? H.Chunks.LastRebuildMs : 0f);
                            ru.Add(H.Rig.Prints.LastFlushMs);
                            mk.Add(H.Tracks.Ms);
                            sum.Add(gr[^1] + ru[^1] + mk[^1]);
                            v += C.Speed;
                            float mine = (float)((Cycles() - c0) / cyclesPerMs);
                            own.Add(mine);
                            if (fr[^1] > worst)
                            {
                                worst = fr[^1];
                                worstIs = $"{worst:0.0} on the clock, {mine:0.0} its own work, snow {sum[^1]:0.0} on the clock (marks {mk[^1]:0.0}, ground {gr[^1]:0.0}, ruts {ru[^1]:0.0}), memory clean-ups {System.GC.CollectionCount(0) - gc}";
                            }
                        }
                        seen = H.Chunks.Rebuilds;
                        c0 = Cycles();
                        gc = System.GC.CollectionCount(0);
                        yield return null;
                    }
                    Keys(0f, 0f, true);
                    yield return Frames(30);
                    Keys(0f, 0f);
                    if (fr.Count == 0) { Fail($"timing: it never got to 40 m ({what})"); continue; }
                    v /= fr.Count;
                    fr.Sort();
                    gr.Sort();
                    ru.Sort();
                    mk.Sort();
                    sum.Sort();
                    own.Sort();
                    float At(List<float> a, float q) => a[Mathf.Clamp((int)(a.Count * q), 0, a.Count - 1)];
                    Log($"   {loose * 100f:0} cm, {what,-12} at {v:0.0} m/s   {At(fr, 0.5f),5:0.0} / {At(fr, 0.95f),5:0.0} / {fr[^1],5:0.0}      {At(sum, 0.5f),5:0.0} / {At(sum, 0.95f),5:0.0} / {sum[^1],5:0.0}   {sum.Average(),4:0.0}      {At(mk, 0.95f):0.0}, {At(gr, 0.95f):0.0}, {At(ru, 0.95f):0.0}   {fr.Count}");
                    Log($"      its own work, all of the frame: {At(own, 0.5f):0.0} / {At(own, 0.95f):0.0} / {own[^1]:0.0}; the worst frame: {worstIs}");
                }
            VehicleTracks.Press = VehicleTracks.Ruts = true;
            VehicleTracks.BatchM = 1f;
            VehicleTracks.SpreadMs = 2f;
            GroundChunks.WholePieces = false;
            H.FreshSnow();
            yield return Frames(30);
            QualitySettings.vSyncCount = vs;
            Application.targetFrameRate = was;
            Time.captureFramerate = 60;
        }
    }
}
