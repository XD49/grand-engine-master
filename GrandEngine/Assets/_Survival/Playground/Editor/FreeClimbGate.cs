using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground.EditorTools
{
    // CLIMB-1's bot gate: the real playground scene in Play, real keys pressed on a virtual keyboard (FreeClimbKeys; CLIMB-1b), everything read from the real camera and the real bones.
    // -batchmode -executeMethod GE.Survival.Playground.EditorTools.FreeClimbGate.Gate   (no -quit, no -nographics). FC_ONLY = part names, comma separated (lane,rocks,side,gap,lunge,down,slide,cut,yard,refuse,sheets)
    public static partial class FreeClimbGate
    {
        static string Out => Path.GetFullPath(Application.dataPath + "/../../reports/climb/climb2/");
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static int errors; static string firstError = ""; static double t0; static string only = "";
        static readonly StringBuilder log = new StringBuilder(); static readonly List<string> fails = new List<string>();
        static void Log(string s) { log.AppendLine(s); Debug.Log("CLIMB1 " + s); }
        static void Fail(string s) { fails.Add(s); }
        public static void Gate()
        {
            running = true; errors = 0; firstError = ""; log.Clear(); fails.Clear(); Directory.CreateDirectory(Out); only = System.Environment.GetEnvironmentVariable("FC_ONLY") ?? "";
            Application.logMessageReceived += OnLog; PlaygroundTools.MakeScene(); EditorSceneManager.OpenScene(PlaygroundTools.ScenePath);
            jobs.Clear(); jobs.Push(Run()); t0 = EditorApplication.timeSinceStartup; EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string msg, string stack, LogType type) { if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return; errors++; if (firstError == "") firstError = msg + " | " + (stack ?? "").Replace('\n', ' '); }
        static void Done(int code)
        {
            running = false; FreeClimbKeys.End(); EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureFramerate = 0; Log($"errors logged: {errors}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            bool ok = code == 0 && errors == 0 && fails.Count == 0; Log(ok ? "GATE PASSED" : $"GATE FAILED ({fails.Count} lines)"); foreach (var f in fails) Log("   FAIL " + f);
            File.WriteAllText(Out + (only == "" ? "climb2_gate.txt" : "part_" + only.Replace(',', '_') + ".txt"), log.ToString()); EditorApplication.Exit(ok ? 0 : 1);
        }
        static void Step()
        {
            if (!running) return; if (EditorApplication.timeSinceStartup - t0 > 5400) { Log("FAILED: timeout"); Done(1); return; }
            if (over >= 0) { if (more != null && more()) return; Done(over); return; } if (!EditorApplication.isPlaying || jobs.Count == 0 || looped) return;
            // the bot runs in the player loop, once a game frame, after every LateUpdate and before the picture
            looped = true; var loop = UnityEngine.LowLevel.PlayerLoop.GetCurrentPlayerLoop(); for (int i = 0; i < loop.subSystemList.Length; i++) if (loop.subSystemList[i].type == typeof(UnityEngine.PlayerLoop.PreLateUpdate)) { var l = loop.subSystemList[i].subSystemList.ToList(); l.RemoveAll(x => x.type == typeof(FreeClimbGate)); /* the loop of the Play before is kept */ l.Add(new UnityEngine.LowLevel.PlayerLoopSystem { type = typeof(FreeClimbGate), updateDelegate = Tick }); loop.subSystemList[i].subSystemList = l.ToArray(); }
            UnityEngine.LowLevel.PlayerLoop.SetPlayerLoop(loop);
        }
        static bool looped; static int over = -1; static System.Func<bool> more; // a gate of more than one Play (FreeClimbGateTwice)
        static void Tick()
        {
            if (!running || over >= 0 || jobs.Count == 0) return;
            // a job that ends or starts another hands over in the same frame (a frame each was lost to the recorder, right at every attach and way out)
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (!top.MoveNext()) jobs.Pop(); else if (top.Current is IEnumerator inner) jobs.Push(inner); else break; } if (jobs.Count == 0) over = 0; FreeClimbKeys.Tick(); }
            catch (System.Exception e) { Log("FAILED: exception " + e); over = 1; }
        }
        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) yield return null; }
        static PlaygroundHost H; static FreeClimber F; static Transform[] bones; static Transform head, hips;
        static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }

        // ---- what is measured, every frame, from the real camera and bones ----
        sealed class Rec
        {
            public float LateLimb, LateT = 9f; public string LateAt = "", OutAt = ""; public float T, WallT, OutS, OutBefore, OutDown, CamDown, OutWall, FeetOut, HandsOut, CamCm, CamJerk, LimbCm, LimbJerk, Top = -9f, Low = 99f, ErrCm, HipCm, HipJerk; public string FeetAt = "", LimbAt = "", JerkAt = "", ErrAt = "", Stops = "", CamJerkAt = "", InAt = ""; public int InShape, Att; float downT0, framedT; public float HandAir, HandFar, HandBoth, Hid; public string HandAt = ""; public float TurnDeg, TurnCm, TurnS, OverS, OverBoth, OverOne, OverFar; public float TurnUp; float yawP = 999f, wasCm; readonly float[] offT = new float[2]; public string OverAt = ""; float edgeT = 9f; readonly bool[] onEdge = new bool[2]; public Vector3 End; public bool Attached; public string Exit = "";
            readonly Vector3[] p = new Vector3[5], v = new Vector3[5]; readonly float[] js = new float[5]; Vector3 cp, cv; Vector3 tp, hp; string stop = ""; int n, hot; string last = ""; readonly int att0 = F.Attaches;
            static readonly string[] names = { "left hand", "right hand", "left toe", "right toe", "hips" }; static readonly Collider[] cols = new Collider[8];
            public void Step()
            {
                float dt = Time.deltaTime; T += dt; n++; LateT = F.OnWall || H.Mix.Climbing || H.Mix.ClimbExiting || F.Fade > 0f ? 0f : LateT + dt; bool late = LateT > 0.3f; /* off the wall, every blend over: walking, falling and landing are MixBody's own */ var cam = H.Camera.Cam; bool on = F.OnWall, down = Attached && !on && !H.Mix.Climbing && !H.Mix.ClimbExiting; /* off every climb: his own fall, landing, walk or crawl */ if (on) { WallT += dt; Attached = true; if (F.LimbErrCm > ErrCm) { ErrCm = F.LimbErrCm; ErrAt = F.LimbErrAt; } }
                bool In(Vector3 q) { var s = cam.WorldToViewportPoint(q); return s.z > 0.05f && s.x > 0f && s.x < 1f && s.y > 0f && s.y < 1f; }
                if (n > 2 && (!In(head.position) || !In(hips.position))) { if (!Attached) OutBefore += dt; else if (down) OutDown += dt; else OutS += dt; if (on) OutWall += dt; if (OutAt == "") OutAt = $" (from {T:0.0} s, {F.Now}, head {cam.WorldToViewportPoint(head.position)}, camera {(cam.transform.position - hips.position).magnitude:0.0} m away)"; }
                if (only.Contains("pic") && n % 3 == 0) { string v2(Transform t) { var w = cam.WorldToViewportPoint(t.position); return $"{w.x:0.00},{w.y:0.00}@{w.z:0.0}"; } Log($"   pic {T:0.00} {F.Now} {(H.Mix.ClimbNow != null && H.Mix.Climbing ? H.Mix.ClimbNow.name : "-")} {H.Mix.ClimbClipS:0.00} head {v2(head)} hips {v2(hips)} toes {v2(bones[2])} {v2(bones[3])} off {F.CamOff} boom {H.Camera.DistNow:0.0} rise {H.Camera.RiseNow:0.0} yaw {H.Camera.Yaw:0} pitch {H.Camera.Pitch:0} y {H.Player.transform.position.y:0.0} gr {H.Player.Grounded} fell {F.CatchNote}"); }
                {   // from the top: once a hand lies on the edge, how far each hand is from anything it could hold, till he is on the face
                    bool drop = H.Mix.Climbing && H.Mix.ClimbNow != null && H.Mix.ClimbNow.name == "climb drop to freehang"; edgeT = drop ? 0f : edgeT + dt; if (edgeT < 0.8f && (drop || on)) { int off = 0; for (int i = 0; i < 2; i++) { float d = Near(bones[i].position); if (d < 0.1f) onEdge[i] = true; if (!onEdge[i]) continue; if (d > HandFar) { HandFar = d; HandAt = $"{names[i]} at {T:0.00} s, {(drop ? $"clip {H.Mix.ClimbClipS:0.00}" : "on the face")}"; } if (d > 0.12f) off++; if (d > 0.12f && drop) HandAir += dt; } if (off == 2) HandBoth += dt; if (only.Contains("hands") && n % 3 == 0) Log($"   hands {T:0.00} {(drop ? $"clip {H.Mix.ClimbClipS:0.00}" : "on")} left {Near(bones[0].position) * 100f:0} right {Near(bones[1].position) * 100f:0} cm, plants {H.Mix.PlantL:0.0} {H.Mix.PlantR:0.0} edge {F.EdgeW(0):0.0} {F.EdgeW(1):0.0} held {F.Dbg.Substring(0, 7)}, hips {hips.position} lh {bones[0].position} rh {bones[1].position}"); } }
                Touch(dt);
                {   // CLIMB-1e: is there rock between him and the camera (drawn see-through: the camera stands in the block)
                    bool drop = H.Mix.Climbing && H.Mix.ClimbNow != null && H.Mix.ClimbNow.name == "climb drop to freehang"; bool hid = false; if (drop || on) { var a = headTop(); var d = cam.transform.position - a; foreach (var h in Physics.RaycastAll(a, d.normalized, d.magnitude, ~0, QueryTriggerInteraction.Ignore)) if (!h.collider.transform.IsChildOf(H.Player.transform) && !h.collider.transform.IsChildOf(H.Mix.transform) && !Faded(h.collider)) hid = true; if (hid) Hid += dt; } Vector3 headTop() => head.position;
                    if (only.Contains("take") && (drop || (on && F.InT < 1.5f))) Log($"   tk {T:0.00} {(drop ? $"clip {H.Mix.ClimbClipS:0.00}" : $"on {F.InT:0.00}")} yaw {H.Camera.Yaw:0} cam {(cam.transform.position - cp).magnitude * 100f:0.0} boom {H.Camera.DistNow:0.00} thr {F.Through} {(hid ? "HID" : "")} head {cam.WorldToViewportPoint(head.position)} hipy {hips.position.y:0.00} edge {F.EdgeW(0):0.0} {F.EdgeW(1):0.0} camy {cam.transform.position.y:0.0} z {cam.transform.position.z - hips.position.z:0.00} | hipz {hips.position.z:0.00} tgt-hips {(H.Mix.CamTarget - hips.position).z:0.00} walker {H.Player.transform.position.z:0.00} root {H.Mix.transform.position.z:0.00} off {F.CamOff.z:0.00} outP {(H.Camera.Follow() - hips.position).z:0.00}");
                }
                framedT = on || H.Mix.Climbing ? framedT + dt : 0f; if (framedT > 0.6f) /* the camera shows him to the thighs when he stands, as it always did: the first 0.6 s of the climb it goes back for the feet */ { if (!In(bones[2].position) || !In(bones[3].position)) { FeetOut += dt; if (FeetAt == "") FeetAt = $" (from {T:0.0} s, {F.Now}, {F.Note}, left {cam.WorldToViewportPoint(bones[2].position)} right {cam.WorldToViewportPoint(bones[3].position)}, offset {F.CamOff})"; } if (!In(bones[0].position) || !In(bones[1].position)) HandsOut += dt; }
                if (only.Contains("trace") && down && T - downT0 < 1.6f) { if (n % 3 == 0) Log($"   trace {T:0.00} head {cam.WorldToViewportPoint(head.position)} hips {cam.WorldToViewportPoint(hips.position)} at y {hips.position.y:0.00} walker y {H.Player.transform.position.y:0.00} target y {H.Mix.CamTarget.y:0.00} cam {cam.transform.position} pitch {H.Camera.Pitch:0} state {H.Mix.State} gr {H.Player.Grounded}"); } else if (!down) downT0 = T;
                Top = Mathf.Max(Top, hips.position.y); Low = Mathf.Min(Low, hips.position.y); Att = F.Attaches - att0;
                for (int i = 0; i < 5; i++)
                {
                    var q = i < 4 ? bones[i].position : hips.position; var d = q - p[i];
                    if (i < 4) d -= hips.position - hp; js[i] = n > 2 && Attached ? (d - v[i]).magnitude * 100f : 0f; // a limb is measured against the hips, the hips against the world: a landing stops the whole body, that is no pop
                    if (n > 1) { if (i < 4 && Attached && !late && d.magnitude * 100f > LimbCm) { LimbCm = d.magnitude * 100f; LimbAt = At(i); } if (i == 4 && Attached) HipCm = Mathf.Max(HipCm, d.magnitude * 100f); if (i == 4) { if (only.Contains("hipj") && (js[4] > 4f)) Log($"   hj {T:0.000} {F.Now} step {d * 100f} was {v[i] * 100f} hips {q} walker {H.Player.transform.position} gr {H.Player.Grounded} body {H.Mix.transform.position} exit {H.Mix.ClimbExiting} toe {Mathf.Min(bones[2].position.y, bones[3].position.y):0.000} floor {H.Player.SupportHeight(H.Player.transform.position.x, H.Player.transform.position.z):0.000} {F.LastExit}"); if (js[4] > HipJerk) { HipJerk = js[4]; HipAt = $"{T:0.00} s, {F.Now}, {F.LastExit}"; } } else if (late) { if (js[i] > LateLimb) { LateLimb = js[i]; LateAt = At(i); } } else if (js[i] > LimbJerk) { LimbJerk = (d - v[i]).magnitude * 100f; JerkAt = At(i); } v[i] = d; }
                    p[i] = q;
                }
                hp = hips.position; if (on && F.Note != stop && !F.Note.StartsWith("on the wall")) { stop = F.Note; if (Stops.Length < 160) Stops += (Stops == "" ? "" : "; ") + $"{stop} ({hips.position.y:0.0} m, {F.FaceDeg:0} deg)"; }
                if (only.Contains("dbg"))
                {   // the frames round every pop
                    string c0(Vector3 q) => $"({q.x * 100f:0},{q.y * 100f:0},{q.z * 100f:0})"; float j = 0f; for (int i = 0; i < 5; i++) j = Mathf.Max(j, js[i]); var st = H.Mix.Anim.GetCurrentAnimatorStateInfo(0); var line = $"{T:0.000} {F.Now} fade {F.Fade:0.00} root {H.Mix.transform.position} walker {H.Player.transform.position} hips {hips.position} lh {bones[0].position} rt {bones[3].position} base t {st.normalizedTime:0.00} tr {(H.Mix.Anim.IsInTransition(0) ? H.Mix.Anim.GetAnimatorTransitionInfo(0).normalizedTime : -1f):0.00} exit {H.Mix.ClimbExiting} j {js[0]:0}/{js[1]:0}/{js[2]:0}/{js[3]:0}/{js[4]:0} {H.Mix.Dbg}";
                    line = $"away {c0(cam.transform.position - H.Mix.CamTarget)} hit {(H.Camera.LastHit ? H.Camera.LastHit.name : "-")} boom {H.Camera.DistNow:0.000} side {H.Camera.SideM:0.000} off {c0(F.CamOff)} thr {F.Through} in {F.InT:0.00} gr {H.Player.Grounded} cam {c0(cam.transform.position - cp)} he {c0(H.Mix.CamTarget - tp)} " + line; if (((cam.transform.position - cp) - cv).magnitude > 0.07f) j = 99f;
                    if (j > 10f && hot <= 0) Log("   dbg before " + last); if (j > 10f) hot = 3; if (hot-- > 0) Log("   dbg " + line); last = line;
                }
                {   // CLIMB-1d: the view turned for him (the bot never moves the mouse): how fast, how far the camera goes in a frame meanwhile, how long
                    float y = H.Camera.Yaw, rate = yawP > 900f || n < 3 ? 0f : Mathf.Abs(Mathf.DeltaAngle(yawP, y)) / Mathf.Max(1e-4f, dt); yawP = y; if (rate > 5f) { TurnS += dt; TurnDeg = Mathf.Max(TurnDeg, rate); float cm = (cam.transform.position - cp).magnitude * 100f; TurnCm = Mathf.Max(TurnCm, cm); if (F.OnWall) TurnUp = Mathf.Max(TurnUp, cm - Mathf.Max(TurnCmMax, wasCm + 2f)); } if (!F.OnWall && !Attached && n > 2) wasCm = (cam.transform.position - cp).magnitude * 100f; // a fall is as fast as it is: a catch must not make it faster
                    if (only.Contains("swing") && T < 9f && (F.OnWall || Attached || !H.Player.Grounded)) { string vp(Vector3 q) { var w = cam.WorldToViewportPoint(q); return $"{w.x:0.00},{w.y:0.00}@{w.z:0.0}"; } var hp0 = hips.position; string rel(Transform t) { var q = t.position - hp0; return $"({q.x * 100f:0},{q.y * 100f:0},{q.z * 100f:0})"; }
                        Log($"   sw {T:0.00} {F.Now} in {F.InT:0.00} cam {(cam.transform.position - cp).magnitude * 100f:0.0} dy {(cam.transform.position - cp).y * 100f:0.0} he {(H.Mix.CamTarget - tp).magnitude * 100f:0.0} tgt {H.Mix.CamTarget} hipv {(hp0 - hp).magnitude * 100f:0.0} off {F.CamOff} yaw {y:0} pitch {H.Camera.Pitch:0} boom {H.Camera.DistNow:0.00} rise {H.Camera.RiseNow:0.00} hit {(H.Camera.LastHit ? H.Camera.LastHit.name : "-")} thr {F.Through} head {vp(head.position)} hips {vp(hp0)} | hipsat {hp0} headrel {rel(head)} shL {rel(H.Mix.Anim.GetBoneTransform(HumanBodyBones.LeftUpperArm))} lh {rel(bones[0])} rh {rel(bones[1])} near {Near(bones[0].position):0.00} {Near(bones[1].position):0.00} | {F.Dbg}"); }
                    // on his way over a top: how far his hands are from the rock
                    if (F.Now == FreeClimber.Mode.Over && !F.StandingUp) { OverS += dt; int off = 0; for (int i = 0; i < 2; i++) { float d = Near(bones[i].position); if (d > OverFar) { OverFar = d; OverAt = $"{names[i]} at {T:0.00} s"; } if (d > 0.12f) { off++; offT[i] += dt; OverOne = Mathf.Max(OverOne, offT[i]); } else offT[i] = 0f; } if (off == 2) OverBoth += dt; } else offT[0] = offT[1] = 0f;
                }
                var c = cam.transform.position; if (n > 1) { CamCm = Mathf.Max(CamCm, (c - cp).magnitude * 100f); if (down && n > 2) CamDown = Mathf.Max(CamDown, ((c - cp) - cv).magnitude * 100f); else if (n > 2 && Attached && ((c - cp) - cv).magnitude * 100f > CamJerk) { CamJerk = ((c - cp) - cv).magnitude * 100f; CamJerkAt = $"{T:0.00} s, {F.Now}, step {cv} then {c - cp}, he went {H.Mix.CamTarget - tp}" + (camTrace ? $" [rule before: {camWas}; now: {CamSay()}]" : ""); } tp = H.Mix.CamTarget; cv = c - cp; } cp = c; if (camTrace) camWas = CamSay();
                foreach (var q in new[] { hips.position, head.position }) { int k = Physics.OverlapSphereNonAlloc(q, 0.04f, cols, ~0, QueryTriggerInteraction.Ignore); for (int i = 0; i < k; i++) if (!cols[i].transform.IsChildOf(H.Player.transform)) { InShape++; if (InAt == "") InAt = $"{(q == hips.position ? "hips" : "head")} in {cols[i].name} at {T:0.0} s ({F.Now}, {F.Note})"; } }
                string At(int i) => $"{names[i]} at {T:0.00} s, {F.Now}{(H.Mix.Climbing && !on ? " " + H.Mix.ClimbNow.name : "")}{(H.Mix.ClimbExiting ? " way out" : "")}";
            }
            // CLIMB-1e: a hand off the rock on the wall (the longest time in one go), and how deep knees and toes are in the rock, each phase on its own
            public string HipAt = ""; readonly float[] airT = new float[2]; public float AirOne; public string AirAt = ""; sealed class Dip { public float Max, S, At; public string How = ""; } readonly Dictionary<string, Dip> dips = new Dictionary<string, Dip>(); Transform[] knee; static readonly string[] dipN = { "left knee", "right knee", "left toe", "right toe" };
            public static float Deep(Vector3 q)
            {
                // in the rock: covered from above and from out in front of the face. How deep: to the nearest surface up, out, slanting or to a side
                var n = F.FaceN; float Cut(Vector3 d, float far) { float hit = -1f; int k = Physics.RaycastNonAlloc(q + d * far, -d, rays, far, ~0, QueryTriggerInteraction.Ignore); for (int i = 0; i < k; i++) if (!rays[i].collider.transform.IsChildOf(H.Player.transform) && rays[i].distance > 0f) hit = Mathf.Max(hit, far - rays[i].distance); return hit; }
                float up = Cut(Vector3.up, 8f), front = Cut(n, 2f); if (up < 0f || front < 0f) return 0f; float b = Mathf.Min(up, front);
                // on the ground's own land only the firm part counts: a knee in the loose snow on top of it is a man kneeling in snow (99,-72: 11 cm of snow was read as rock)
                float firm = Loose(q) ? H.Player.SupportHeight(q.x, q.z) - q.y : up;
                if (firm < 0.02f)
                {
                    SnowDeep = Mathf.Max(SnowDeep, b);
                    return 0f;
                }
                b = Mathf.Min(b, firm); foreach (var d in new[] { (n + Vector3.up).normalized, Vector3.Cross(n, Vector3.up).normalized, -Vector3.Cross(n, Vector3.up).normalized }) { float x = Cut(d, 2f); if (x >= 0f) b = Mathf.Min(b, x); } return b;
            }
            public static float SnowDeep;
            // loose snow lies here, and what covers the point is the ground itself, not a rock on it
            static bool Loose(Vector3 q)
            {
                if (!(H.Player.Ground is IFirmGround f) || !H.Player.Ground.Contains(q.x, q.z) || f.LooseDepth(q.x, q.z) < 0.02f) return false;
                int k = Physics.RaycastNonAlloc(q + Vector3.up * 8f, Vector3.down, rays, 8f, ~0, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < k; i++)
                {
                    if (rays[i].collider.transform.IsChildOf(H.Player.transform)) continue;
                    if (!LedgeFind.IsTerrain(rays[i].collider)) return false;
                }
                return k > 0;
            }
            static readonly RaycastHit[] rays = new RaycastHit[8];
            void Touch(float dt)
            {
                if (knee == null) knee = new[] { H.Mix.Anim.GetBoneTransform(HumanBodyBones.LeftLowerLeg), H.Mix.Anim.GetBoneTransform(HumanBodyBones.RightLowerLeg), bones[2], bones[3] };
                bool on = F.OnWall, hop = F.Now == FreeClimber.Mode.Hop || F.Now == FreeClimber.Mode.Push || F.Now == FreeClimber.Mode.Slide || F.GoingOver || F.StandingUp || F.Feeling /* the hand that feels for a hold at a sign is meant to be off it */; for (int i = 0; i < 2; i++) { if (!on || hop || Near(bones[i].position) < 0.12f) { airT[i] = 0f; continue; } airT[i] += dt; if (airT[i] > AirOne) { AirOne = airT[i]; AirAt = $"{names[i]} till {T:0.00} s, {F.Now} {F.InT:0.0} s after taking hold, {F.FaceDeg:0} deg, {Near(bones[i].position) * 100f:0} cm"; } }
                FreeClimber.Trace = only.Contains("air"); if (only.Contains("air") && on && n % 3 == 0) Log($"   air {T:0.00} {F.Now} {F.InT:0.00} {F.FaceDeg:0} near {Near(bones[0].position) * 100f:0} {Near(bones[1].position) * 100f:0} | {F.Dbg} | hips {hips.position}");
                if (!Attached && !H.Mix.Climbing) return; string ph = on ? F.Now == FreeClimber.Mode.On ? F.InT < 0.6f ? "taking hold" : "on the wall" : F.Now.ToString() : H.Mix.Climbing ? "'" + H.Mix.ClimbNow.name + "'" : H.Mix.ClimbExiting ? "way out" : H.Player.Grounded ? "on his feet" : "falling"; if (ph == "on his feet" && LateT > 0.3f) return;
                for (int i = 0; i < 4; i++) { float d = Deep(knee[i].position); if (d < 0.06f) continue; string k = dipN[i] + " " + ph; if (!dips.TryGetValue(k, out var x)) dips[k] = x = new Dip(); x.S += dt; if (d > x.Max) { x.Max = d; x.At = T; } }
            }
            public string Sinks => string.Join("; ", dips.Where(x => x.Value.Max > 0.07f).OrderByDescending(x => x.Value.Max).Select(x => $"{x.Key} {x.Value.Max * 100f:0} cm, {x.Value.S:0.00} s (at {x.Value.At:0.00} s)"));
            public string SinkBad => string.Join("; ", dips.Where(x => x.Value.Max > SinkCm * 0.01f && x.Value.S > 0.05f).Select(x => $"{x.Key} {x.Value.Max * 100f:0} cm, {x.Value.S:0.00} s"));
            static float Near(Vector3 q) { float b = 0.5f; int k = Physics.OverlapSphereNonAlloc(q, 0.5f, cols, ~0, QueryTriggerInteraction.Ignore); for (int i = 0; i < k; i++) { var c = cols[i]; if (c.transform.IsChildOf(H.Player.transform)) continue; if (c is MeshCollider mc && !mc.convex) { foreach (var d in new[] { Vector3.down, Vector3.forward, Vector3.back, Vector3.left, Vector3.right }) if (c.Raycast(new Ray(q - d * 0.1f, d), out var h, b + 0.1f)) b = Mathf.Min(b, Mathf.Abs(h.distance - 0.1f)); continue; } b = Mathf.Min(b, (c.ClosestPoint(q) - q).magnitude); } return b; }
            public override string ToString() => $"wall {WallT,5:0.0} s, hips {Low:0.0} to {Top:0.0} m, limb off by {ErrCm:0.0} cm{(ErrAt != "" ? " (" + ErrAt + ")" : "")}, out of picture {OutS:0.00} s{(OutBefore > 0f ? $" (and {OutBefore:0.00} s before he took hold)" : "")}{(OutDown > 0f ? $" (and {OutDown:0.00} s after the climb, on the ground or falling)" : "")}{OutAt}, on the climb feet out {FeetOut:0.00} s{FeetAt}, hands out {HandsOut:0.00} s, worst frame: limb {LimbCm:0.0} cm ({LimbAt}), change {LimbJerk:0.0} cm ({JerkAt}), later on his feet or falling {LateLimb:0} cm, body {HipCm:0.0} cm change {HipJerk:0.0}, camera {CamCm:0.0} cm change {CamJerk:0.0} ({CamJerkAt}){(TurnS > 0f ? $", view turned for him {TurnS:0.00} s, up to {TurnDeg:0} deg/s and {TurnCm:0.0} cm a frame ({wasCm:0.0} in the fall before it)" : "")}{(OverS > 0f ? $", over the top {OverS:0.00} s: both hands off the rock {OverBoth:0.00} s, one at most {OverOne:0.00} s, farthest {OverFar * 100f:0} cm ({OverAt})" : "")}, after the climb {CamDown:0.0}, rock between him and the camera {Hid:0.00} s, in a shape {InShape} frames{(InAt != "" ? " (" + InAt + ")" : "")}{(Stops != "" ? " | said: " + Stops : "")}";
        }
        static readonly string joltTag = System.Environment.GetEnvironmentVariable("FC_JOLT") ?? ""; static readonly float joltT0 = float.TryParse(System.Environment.GetEnvironmentVariable("FC_JOLT_T"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var jt0) ? jt0 : 0f; static float joltNext; /* CAM-TIGHT-1: stills of the game camera every 0.1 s over 1.5 s of one named climb (FC_NAME) */
        static readonly bool camTrace = System.Environment.GetEnvironmentVariable("FC_CAMTRACE") == "1"; static string camWas = ""; /* CAM-TIGHT-1: what the camera rule held at the worst change of step */ static string CamSay() { var k = H.Camera; return $"room {k.RoomNow:0.00}, roof {(k.RoofNow ? k.RoofOverM.ToString("0.00") : "none")}, keep {k.KeepNow}, press {k.UpLowNow:0.000}, lift {k.HeadLiftNow:0.000}, arm {k.DistNow:0.00} (roof arm {k.RoofArmNow:0.00} of {k.RoofArmFree:0.00}), side {k.RoomSideNow:0.00}, slot {k.SlotNow:0.00}, roof hit {(k.RoofNow ? k.RoofHitSay : "-")}, feet {H.Player.transform.position}"; }
        static Rec rec; static List<Texture2D> shots; static float shotEvery, shotT;
        static IEnumerator Go(float s, System.Func<bool> until = null) { float t = 0f; while (t < s && (until == null || !until())) { yield return null; t += Time.deltaTime; rec?.Step(); if (joltTag != "" && rec != null && rec.Attached && rec.T >= joltT0 && rec.T <= joltT0 + 1.5f && rec.T >= joltNext) { joltNext = rec.T + 0.1f; int w0 = shotW; shotW = 960; var jt = Shot(); shotW = w0; Directory.CreateDirectory(Out + "../../anim/cam-tight-1/jolt"); File.WriteAllBytes(Out + $"../../anim/cam-tight-1/jolt/{joltTag}_{rec.T:0.00}.png", jt.EncodeToPNG()); Object.DestroyImmediate(jt); } if (shots != null && (shotT += Time.deltaTime) >= shotEvery) { shotT = 0f; shots.Add(Shot()); } } }
        static int shotW = 480;
        static Texture2D Shot()
        {
            var cam = H.Camera.Cam; int W = shotW, Ht = shotW * 9 / 16; if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return new Texture2D(W, Ht, TextureFormat.RGB24, false); /* -nographics (the Lead 12-27): no picture can be drawn, the stills are blank and the counts run as ever */ var rt = RenderTexture.GetTemporary(W, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; var cp = cam.transform.position; var cr = cam.transform.rotation; float fv = cam.fieldOfView; if (side != Vector3.zero) { cam.transform.position = sideAt + side; cam.transform.LookAt(sideAt); cam.fieldOfView = 40f; } cam.Render(); cam.transform.SetPositionAndRotation(cp, cr); cam.fieldOfView = fv; RenderTexture.active = rt;
            var tex = new Texture2D(W, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, Ht), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); return tex;
        }
        static void Sheet(string name, int cols = 4, int max = 12)
        {
            var l = shots; shots = null; if (l == null || l.Count == 0) return; if (l.Count > max) l = Enumerable.Range(0, max).Select(i => l[i * (l.Count - 1) / (max - 1)]).ToList();
            int w = l[0].width, h = l[0].height, rows = (l.Count + cols - 1) / cols; var t = new Texture2D(w * cols, h * rows, TextureFormat.RGB24, false); for (int i = 0; i < l.Count; i++) t.SetPixels32(i % cols * w, (rows - 1 - i / cols) * h, w, h, l[i].GetPixels32()); t.Apply(); File.WriteAllBytes(Out + name + ".png", t.EncodeToPNG());
        }
        // rock the camera has faded away hides nobody
        static MaterialPropertyBlock fadeRead;
        static bool Faded(Collider c)
        {
            var rd = c.GetComponentInChildren<MeshRenderer>();
            if (!rd) return false;
            fadeRead ??= new MaterialPropertyBlock();
            rd.GetPropertyBlock(fadeRead);
            return fadeRead.GetFloat("_Fade") > 0.5f;
        }
        static Vector3 side, sideAt; // the camera of a sheet put to the side of him (zero: the game's own)
        static void Film(float every) { shots = new List<Texture2D>(); shotEvery = every; shotT = every; }
        static float Under() => Physics.Raycast(H.Player.transform.position + Vector3.up * 0.6f, Vector3.down, out var h, 3f, ~((1 << H.Player.gameObject.layer) & ~1), QueryTriggerInteraction.Ignore) && !h.collider.transform.IsChildOf(H.Player.transform) ? Vector3.Angle(h.normal, Vector3.up) : -1f;
        static float feetT; static int feetF; static bool Settled(float s) { if (Time.frameCount > feetF + 1) feetT = 0f; feetF = Time.frameCount; feetT = OnFeet ? feetT + Time.deltaTime : 0f; return feetT >= s; } // standing this long without a break: brushing a face on the way down counts as grounded for a frame
        // what the free climb borrows from the shared body must be back once he stands: the bare-hands climbs use the same
        static object[] own; static object[] Shared() => new object[] { H.Mix.ClimbFloor, H.Mix.HandSurface, H.Player.Rules, H.Climber.S.climbCamS, H.Climber.S.climbCamBackS, H.Climber.S.ledge, H.Mix.ClimbTopY, H.Climber.S.stowPos, H.Climber.S.stowLean };
        static readonly string[] sharedN = { "ClimbFloor", "HandSurface", "Player.Rules", "climbCamS", "climbCamBackS", "ledge rules", "ClimbTopY", "the rifle's place on the back", "the rifle's lean" };
        static void Given(string where) { if (!OnFeet) return; var now = Shared(); for (int i = 0; i < now.Length; i++) if (!Equals(own[i], now[i]) && !(i == 2 && F.HoldingEdge)) Fail($"{where}: {sharedN[i]} was not given back"); }
        static bool OnFeet => !F.OnWall && !H.Mix.Climbing && !H.Mix.ClimbExiting && H.Player.Grounded;
        static bool bare; // CLIMB-2 B: the whole run without the gear
        static IEnumerator Put(Vector3 at, Vector3 dir, bool gear = true)
        {
            if (bare) gear = false; FreeClimbKeys.Begin(); H.Input.enabled = true; FreeClimbKeys.Move(0f, 0f); if (F.OnWall) Tap(Key.LeftCtrl); yield return Frames(3); for (int i = 0; i < 600 && (H.Mix.Climbing || H.Mix.ClimbExiting || F.OnWall); i++) yield return null;
            float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg; if (F.Gear != gear) { Tap(Key.N); yield return Frames(5); if (F.Gear != gear) Fail("the N key did not change the gear"); } H.GoTo(at + Vector3.up * 0.05f, yaw); H.Player.Yaw = yaw; H.Camera.Yaw = yaw; yield return Frames(50); { /* down from the run before (he fell near this start): he gets up first */ float dw = 0f; while ((F.IsDown || F.DownShown > 0f) && dw < 4f) { dw += Time.deltaTime; yield return null; } } if (own == null) own = Shared(); else Given($"before the run at {at}"); H.Body.ResetStamina(); rec = new Rec();
        }
        static void Mv(float x, float y) => FreeClimbKeys.Move(x, y); static void Tap(Key k) => FreeClimbKeys.Tap(k); static float yawFor; static readonly string named = System.Environment.GetEnvironmentVariable("FC_NAME") ?? "";
        static IEnumerator Attach(Vector3 at, Vector3 dir, bool gear = true) { yield return Put(at, dir, gear); yawFor = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg; Mv(0f, 1f); yield return Go(3f, () => F.OnWall); }
        const float DownOut = 0.25f, DownCam = 12f; // measured on the bare hands' own let-go (part base)
        const float HandOffS = 0.6f, SinkCm = 10f; const float TurnMax = 150f, TurnCmMax = 18f; // CLIMB-1d: calm, not only smooth
        static bool Want(string p) => only == "" || only.Split(',').Contains(p);
        static void Check(string name, Rec r, float topY, bool mustAttach = true, float limbCm = 30f)
        {
            r.End = H.Player.transform.position; Log($"{name,-44} | {(r.Attached ? F.LastExit == "" ? "still on: " + F.Note : F.LastExit : "NOT ATTACHED: " + F.Note)} | ends on {Under():0} deg {(H.Player.Grounded ? "standing" : "NOT STANDING")} at {r.End.y:0.0} m, stamina spent {F.Spent:0} | {r}");
            if (r.Attached) { Log($"   touch {name}: a hand off the rock {r.AirOne:0.00} s at most ({r.AirAt}); in the rock: {r.Sinks}{(Rec.SnowDeep > 0.03f ? $"; in loose snow {Rec.SnowDeep * 100f:0} cm" : "")}"); Rec.SnowDeep = 0f; if (r.AirOne > HandOffS) Fail($"{name}: a hand off the rock {r.AirOne:0.00} s ({r.AirAt})"); if (r.SinkBad != "") Fail($"{name}: in the rock: {r.SinkBad}"); }
            if (mustAttach && !r.Attached) Fail(name + ": did not attach (" + F.Note + ")"); if (!r.Attached) return; if (F.OnWall) Fail(name + ": still on the wall (" + F.Note + ")"); else if (!H.Player.Grounded) Fail(name + ": not standing at the end");
            if (!float.IsNaN(topY) && r.End.y < topY) Fail($"{name}: not on top ({r.End.y:0.0} m)"); if (r.ErrCm > 10f) Fail($"{name}: a held limb {r.ErrCm:0.0} cm off the surface ({r.ErrAt})"); if (r.OutS > 0.01f) Fail($"{name}: out of the picture {r.OutS:0.00} s"); if (r.FeetOut > 0.05f || r.HandsOut > 0.05f) Fail($"{name}: not the whole body in the picture: feet out {r.FeetOut:0.00} s{r.FeetAt}, hands out {r.HandsOut:0.00} s"); if (r.OutDown > DownOut || r.CamDown > DownCam) Fail($"{name}: after the climb worse than a bare-hands let-go: out of the picture {r.OutDown:0.00} s, camera change {r.CamDown:0.0} cm"); if (r.InShape > 0) Fail($"{name}: {r.InAt}");
            if (r.LimbCm > limbCm) Fail($"{name}: a limb went {r.LimbCm:0.0} cm in a frame ({r.LimbAt})"); if (r.LimbJerk > 15f) Fail($"{name}: a pop, a limb's step changed by {r.LimbJerk:0.0} cm in a frame ({r.JerkAt})"); if (r.HipJerk > 14f && r.End.y > 0.5f) Fail($"{name}: the body's step changed by {r.HipJerk:0.0} cm in a frame ({r.HipAt})"); if (!name.Contains("mouse swung") && (r.TurnDeg > TurnMax || r.TurnUp > 0f)) Fail($"{name}: the view was turned for him too fast: {r.TurnDeg:0} deg/s, the camera {r.TurnCm:0.0} cm in a frame"); if (r.OverBoth > 0.25f || r.OverOne > 0.35f) Fail($"{name}: hands in the air over the top: both {r.OverBoth:0.00} s, one {r.OverOne:0.00} s, up to {r.OverFar * 100f:0} cm ({r.OverAt})"); if (r.CamJerk > 8f && !name.Contains("mouse swung") /* the hand on the mouse did that */) Fail($"{name}: the camera's step changed by {r.CamJerk:0.0} cm in a frame");
        }
        static IEnumerator ToTop(string name, Vector3 at, Vector3 dir, float topY, bool must = true, float secs = 25f)
        {
            if (named != "" && !name.Contains(named)) yield break;
            int ov0 = F.Overs, as0 = F.Asides; yield return Attach(at, dir); if (rec.Attached)
            {
                float felt = 0f, still = 0f; var was = F.Hips; string way = ""; yield return Go(secs, () => { felt = F.FeelW > 0.99f ? felt + Time.deltaTime : 0f; if (F.Way != way) { way = F.Way; } bool idle = F.Now == FreeClimber.Mode.On && (F.Hips - was).magnitude < 0.02f; if (!idle) was = F.Hips; still = idle && felt <= 0f ? still + Time.deltaTime : 0f; if (still > 1.2f) { Fail($"{name}: hung still for over a second without a sign ({F.Note})"); still = -99f; } return !F.OnWall || felt > 2f; });
                if (F.OnWall && felt > 2f) { Log($"   {name}: {F.Way}; lets go"); Tap(Key.LeftCtrl); } Log($"   {name}: over {F.Overs - ov0}, aside {F.Asides - as0}{(F.Way != "" && F.Overs + F.Asides > ov0 + as0 ? ", " + F.Way : "")}");
                yield return Go(secs, () => !F.OnWall); Mv(0f, 0f); yield return Go(6f, () => Settled(0.5f)); if (F.OnWall) { var why = F.Note; Log($"   {name}: stopped at hips {F.Hips.y:0.0} m: {why} | {F.Dbg}"); Tap(Key.LeftCtrl); yield return Go(4f, () => Settled(0.5f)); } }
            Mv(0f, 0f); yield return Go(0.7f); Check(name, rec, topY, must);
        }

        static IEnumerator Run()
        {
            while (true) { H = Object.FindAnyObjectByType<PlaygroundHost>(); if (H && H.Ready && Time.frameCount > 60) { F = H.GetComponent<FreeClimber>(); if (F && H.Body) break; } yield return null; }
            {   // Play begins at the foot of the first rock lane, and the panel names the build
                var first = H.Course.Lanes.First(l => l.Name == PlaygroundHost.FirstLane);
                var p0 = H.Player.transform.position;
                string build = H.GetComponent<PlaygroundFreeClimb>().Build();
                Log($"   Play begins at {p0} (lane {H.Course.Lanes[H.LaneAt].Name}, {p0.z:0.0} m from its foot); the panel says: {build}");
                if (Mathf.Abs(p0.x - first.X) > 1f || p0.z < -6f || p0.z > 0f) Fail($"Play does not begin at the foot of {first.Name} ({p0})");
                if (build.Contains("unknown")) Fail("the panel does not name the build");
                // B16: the pieces he tries first stand a few steps from there
                foreach (var (name, z, h) in new[] { ("step", PlaygroundFreeClimb.StepZ, PlaygroundFreeClimb.StepH), ("block", PlaygroundFreeClimb.MidZ, PlaygroundFreeClimb.MidH), ("block", PlaygroundFreeClimb.HighZ, PlaygroundFreeClimb.HighH), ("block past the gap", PlaygroundFreeClimb.FarZ, PlaygroundFreeClimb.HighH) })
                {
                    var c = new Vector3(first.X + PlaygroundFreeClimb.CornerX, 0f, (z.x + z.y) * 0.5f);
                    float g = H.Course.Data.SurfaceHeight(c.x - 1.5f, c.z);
                    float top = Physics.Raycast(c + Vector3.up * 20f, Vector3.down, out var hit, 40f) ? hit.point.y - g : -1f;
                    float far = Vector3.Distance(new Vector3(p0.x, 0f, p0.z), new Vector3(c.x - 1f, 0f, Mathf.Clamp(p0.z, z.x, z.y)));
                    Log($"   beside the start: {name} {h:0.0} m: its top is {top:0.00} m over the ground beside it, {far:0.0} m from where Play begins");
                    if (Mathf.Abs(top - h) > 0.06f) Fail($"beside the start: the {name} of {h:0.0} m is {top:0.00} m high");
                    if (far > 12f) Fail($"beside the start: the {name} of {h:0.0} m is {far:0.0} m away");
                }
            }
             if (System.Environment.GetEnvironmentVariable("FC_OFF") == "1") { F.S.fallClips = false; F.S.tiredTumbles = false; F.S.tiredWarns = false; Log("   the switches are OFF: fallClips, tiredTumbles, tiredWarns"); }
             if (System.Environment.GetEnvironmentVariable("FC_SLOPE") == "0") { F.S.slope = false; Log("   the switch is OFF: the crawl"); }
            Time.captureFramerate = 60; FreeClimbKeys.Begin(); var A = H.Mix.Anim; head = A.GetBoneTransform(HumanBodyBones.Head); hips = A.GetBoneTransform(HumanBodyBones.Hips);
            bones = new[] { HumanBodyBones.LeftHand, HumanBodyBones.RightHand, HumanBodyBones.LeftToes, HumanBodyBones.RightToes }.Select(A.GetBoneTransform).ToArray(); var fc = PlaygroundFreeClimb.Faces; var f65 = fc[1]; var f75 = fc[2]; var f90 = fc[4];
            Vector3 Foot(PlaygroundFreeClimb.Face f, float dx = 0f) => f.Foot + new Vector3(dx, 0f, -0.9f);
            Log("CLIMB-1 gate: the playground scene, 60 frames a second, the game's follow camera");
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-climbKeepOutOld") >= 0) { GE.Survival.Core.FollowCamera.KeepOutIsWorld = true; Log("   SET FOR THIS RUN (-climbKeepOutOld): the camera feels the body keep-out capsule as before the mend"); } if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-climbCamPlay") >= 0 && H.Camera.Clip != null) { H.Camera.Clip.roomAnyRoof = false; H.Camera.Clip.roomKeepIn = false; H.Camera.Clip.roomSlotArmM = 0f; Log("   SET FOR THIS RUN (-climbCamPlay): the play camera by three switches (roomAnyRoof off, roomKeepIn off, roomSlotArmM 0), to set beside the mended camera"); } // CAM-TIGHT-1
            // the ground ends on every side: walking S from both starts, he is stopped inside it
            foreach (var from in new[] { PlaygroundYard.Start, H.Course.At(H.Course.Lanes.First(l => l.Name == PlaygroundHost.FirstLane), -3f) })
            {
                H.GoTo(from);
                yield return Go(0.3f);
                H.Player.Yaw = 0f;
                Mv(0f, -1f);
                yield return Go(from == PlaygroundYard.Start ? 6f : 25f, () => H.Player.transform.position.z < H.Inside.yMin - 0.5f || H.Player.transform.position.y < -2f);
                yield return Go(3f);
                Mv(0f, 0f);
                var end = H.Player.transform.position;
                bool ok = end.z > H.Inside.yMin - 0.5f && end.y > -1f;
                Log($"   walking S from {from}: ends at {end} ({(ok ? "stopped at the edge wall or before it" : "OFF THE WORLD")})");
                if (!ok) Fail($"walking S from {from}: he left the ground ({end})");
            }
            H.GoToLane(H.Course.Lanes.FindIndex(l => l.Name == PlaygroundHost.FirstLane), -3f);
            yield return Go(0.3f);
            if (Want("lane")) { Log("-- the lane, to the top"); foreach (var f in fc) yield return ToTop(f.Name, Foot(f, f.Gap > 0f ? -2.6f : 0f), Vector3.forward, 5.8f); }
            if (Want("side"))
            {
                Log("-- sideways, slanting, down"); yield return Attach(Foot(f65), Vector3.forward); yield return Go(2.5f); Mv(-1f, 0f); yield return Go(3f); float x0 = F.Hips.x; Mv(1f, 0f); yield return Go(5f); float x1 = F.Hips.x; Mv(-0.7f, 0.7f); yield return Go(2f); Mv(0.7f, -0.7f); yield return Go(1.5f); Mv(0f, -1f); yield return Go(10f, () => !F.OnWall); Mv(0f, 0f); yield return Go(3f, () => Settled(0.5f)); yield return Go(0.7f);
                Log($"   went left to {x0 - f65.X:0.0} m and right to {x1 - f65.X:0.0} m of the face's middle (its edges are at 2.25)"); if (x1 - x0 < 2f) Fail("side: moved only " + (x1 - x0).ToString("0.0") + " m sideways"); Check("face 65: left, right, slants, down", rec, float.NaN);
            }
            if (Want("gap"))
            {
                Log("-- the 1 m gap"); foreach (int sg in new[] { 1, -1 })
                {
                    yield return Attach(Foot(f75, -sg * 2.6f), Vector3.forward); yield return Go(3f); Mv(sg, 0f); yield return Go(6f, () => F.Note == "no hold that way"); float at = F.Hips.x - f75.X; string stop = F.Note; yield return Go(0.4f); Tap(Key.Space); yield return Go(0.1f); string say = F.Note; yield return Go(2.5f, () => F.Now == FreeClimber.Mode.On); float to = F.Hips.x - f75.X;
                    Mv(0f, 0f); yield return Go(0.6f); Mv(0f, 1f); yield return Go(20f, () => !F.OnWall); Mv(0f, 0f); yield return Go(6f, () => Settled(0.5f)); yield return Go(0.7f); Log($"   stopped at the gap ({stop}) {at:0.00} m from its middle, {say}, landed {to:0.00} m on the other side"); if (to * sg < 0.5f) Fail("gap: not across"); Check($"face 75: across the gap to the {(sg > 0 ? "right" : "left")}, then up", rec, 5.8f);
                }
            }
            if (Want("lunge"))
            {
                Log("-- lunge up, push off"); foreach (var f in new[] { f65, f90 })
                {
                    yield return Attach(Foot(f), Vector3.forward); Mv(0f, 0f); yield return Go(0.8f); float y0 = F.Hips.y, s0 = H.Body.Stamina; Tap(Key.Space); yield return Go(0.1f); string say = F.Note; yield return Go(2.5f, () => F.Now == FreeClimber.Mode.On); float up = F.Hips.y - y0, cost = s0 - H.Body.Stamina; yield return Go(0.5f);
                    Mv(0f, -1f); yield return Go(0.05f); Tap(Key.Space); yield return Go(2f, () => !F.OnWall); Mv(0f, 0f); yield return Go(3f, () => Settled(0.5f)); yield return Go(0.7f); Log($"   {say}: up {up:0.00} m for {cost:0} stamina"); if (up < 0.3f) Fail("lunge up: only " + up.ToString("0.00")); Check(f.Name + ": lunge up, push off", rec, float.NaN);
                }
            }
            if (Want("slide"))
            {
                Log("-- out of stamina"); foreach (var f in new[] { f65, f90 }) { yield return Attach(Foot(f), Vector3.forward); yield return Go(3.5f); H.Body.Stamina = 5f; Mv(0f, 1f); yield return Go(12f, () => !F.OnWall); Mv(0f, 0f); yield return Go(3f, () => Settled(0.5f)); yield return Go(0.7f); Check(f.Name + ": out of stamina", rec, float.NaN); if (rec.End.y > 1f) Fail(f.Name + ": the slide did not end on the ground"); }
            }
            if (Want("rocks"))
            {
                Log("-- the three rocks, every side (the bare hands' verdict first)"); foreach (var s in PlaygroundYard.Shapes.Where(x => x.Name.StartsWith("RockSlot")))
                {
                    var l = LedgeFind.Find(H.Climber.Query(), s.At, s.Face); string bare = l.Verdict + (l.Height > 0f ? $" {l.Height:0.0} m" : ""); string prof = ""; for (float y = 0.2f; y < s.H + 0.2f; y += 0.25f) prof += LedgeFind.Ray(H.Climber.Query(), s.At - s.Face * 0.4f + Vector3.up * y, s.Face, 4f, out var ph) ? $"{y:0.0}:{Vector3.Angle(ph.normal, Vector3.up):0}@{ph.distance:0.0} " : $"{y:0.0}:- "; Log("   face by height, m:deg@m away: " + prof);
                    yield return ToTop($"{s.Name} ({s.H:0.0} m; bare hands: {bare})", s.At - s.Face * 0.4f, s.Face, float.NaN, false);
                    if (rec == null || (named != "" && !s.Name.Contains(named))) continue; if (!rec.Attached && rec.Top > s.H + 0.4f) Log($"   {s.Name}: walked and crawled up it without the gear (hips to {rec.Top:0.0} m)"); else if (named == "" && !rec.Attached && s.Name.Contains("Tall") && !l.Ok) Fail(s.Name + ": bare hands refuse it and the gear does not hold either (" + F.Note + ")");
                }
            }
            if (Want("base"))
            {
                Log("-- the same measure on the bare-hands climbs as they were (gear off)"); foreach (float h in new[] { 1.8f, 2.4f, 3.2f }) foreach (float cut in new[] { 0f, 0.8f, 1.2f, 1.6f, 2f, 2.4f })
                {
                    bool drop = cut > 0f; if (drop && h < 3f) continue;
                    var b = PlaygroundYard.Blocks.First(x => x.Row == 0 && Mathf.Abs(x.H - h) < 0.05f); yield return Put(new Vector3(b.X, 0f, b.ZFront - 0.6f), Vector3.forward, false); H.Climber.TestDir = Vector3.forward; H.Climber.TestKey = true; yield return Go(1f, () => H.Mix.Climbing); rec.Attached = true;
                    if (drop) { yield return Go(cut); H.Climber.TestDrop = true; } yield return Go(9f, () => Settled(0.5f)); yield return Go(0.7f); H.Climber.TestDrop = false; Log($"bare hands, block {h:0.0} m{(drop ? $", let go at {cut:0.0} s" : "")} | ends at {H.Player.transform.position.y:0.0} m | {rec}");
                }
            }
            if (Want("yard"))
            {
                Log("-- the yard: blocks, built walls, the stair, the hull, generated land"); foreach (var b in PlaygroundYard.Blocks.Where(b => b.Row == 0 && (Mathf.Abs(b.H - 1f) < 0.05f || Mathf.Abs(b.H - 1.8f) < 0.05f || Mathf.Abs(b.H - 2.4f) < 0.05f || Mathf.Abs(b.H - 3.2f) < 0.05f))) yield return ToTop(b.Name, new Vector3(b.X, 0f, b.ZFront - 0.9f), Vector3.forward, float.NaN, b.H > 1.7f);
                foreach (var s in PlaygroundYard.Shapes.Where(x => !x.Name.StartsWith("RockSlot"))) yield return ToTop($"{s.Name} ({s.H:0.0} m)", s.At - s.Face * 0.4f, s.Face, float.NaN, false);
                var g = H.Ground; int done = 0; var used = new List<Vector3>(); for (float z = PlaygroundYard.PatchZ - 24f; z < PlaygroundYard.PatchZ + 40f && done < 8; z += 1.5f) for (float x = PlaygroundYard.PatchX - 4f; x < PlaygroundYard.PatchX + 50f && done < 8; x += 1.5f)
                {
                    float S(float a, float b) => g.SurfaceHeight(a, b); var grad = new Vector3(S(x + 0.5f, z) - S(x - 0.5f, z), 0f, S(x, z + 0.5f) - S(x, z - 0.5f)); if (grad.magnitude < Mathf.Tan(54f * Mathf.Deg2Rad) || used.Any(u => (Flat(u) - new Vector3(x, 0f, z)).magnitude < 5f)) continue; var d = grad.normalized; var at = new Vector3(x, 0f, z); int k = 0; for (; k < 12; k++) { at -= d * 0.5f; float gx = S(at.x + d.x * 0.3f, at.z + d.z * 0.3f) - S(at.x - d.x * 0.3f, at.z - d.z * 0.3f); if (gx / 0.6f < 0.8f) break; }
                    if (k == 12) continue; at.y = S(at.x, at.z); used.Add(new Vector3(x, 0f, z)); done++; string gn = $"generated land at {x:0},{z:0} ({Mathf.Atan(grad.magnitude) * Mathf.Rad2Deg:0} deg)"; yield return ToTop(gn, at, d, float.NaN, false); if (named != "" && !gn.Contains(named) || rec.Attached) continue;
                    string prof = ""; var ft = H.Player.transform.position; for (float y = 0.1f; y < 3.6f; y += 0.2f) prof += LedgeFind.Ray(H.Climber.Query(), ft - d * 0.1f + Vector3.up * y, d, 4f, out var ph) ? $"{y:0.0}:{Vector3.Angle(ph.normal, Vector3.up):0}@{ph.distance:0.00} " : $"{y:0.0}:- "; bool lk = F.Look(d, out _, out _, out var lw); LedgeFind.Ray(H.Climber.Query(), ft + Vector3.up * 0.5f, d, 3f, out var ah); Log($"   {gn}: not held, from {at} now at {ft}: look {lk} ({lw ?? "no reason given"}), the face there turned {Vector3.Angle(-Flat(ah.normal), d):0} deg from his way, stamina {H.Body.Stamina:0}; by height, m:deg@m away: {prof}");
                }
                if (done == 0) Log("   generated land: no place steeper than 54 deg in the patch");
            }
            if (Want("refuse"))
            {
                Log("-- what must not hold him"); yield return Attach(Foot(f90), Vector3.forward, false); yield return Go(1f); if (rec.Attached) Fail("gear off: he stuck to the wall"); Log($"   gear off, 90 deg face: {(rec.Attached ? "STUCK" : "nothing happens, as before")}"); Mv(0f, 0f);
                foreach (var (ice, name) in new[] { (true, "ice"), (false, "loose snow") })
                {
                    var lane = H.Course.Lanes.Where(l => ice ? l.Ground == Footing.Rock : l.Ground == Footing.Deep).OrderByDescending(l => l.Deg).ThenByDescending(l => l.SnowM).FirstOrDefault(); if (lane.Deg <= 0f) { Log($"   no {name} lane"); continue; }
                    var gd = H.Course.Data; var iced = new List<(int, int, float, float)>(); if (ice) for (int j = 0; j < gd.Nz; j++) for (int i = 0; i < gd.Nx; i++) { var q = gd.PointAt(i, j); if (Mathf.Abs(q.x - lane.X) < 2.1f && q.z > -1f && q.z < 6f) { iced.Add((i, j, gd.GroundAt(i, j), gd.SnowAt(i, j))); gd.SetGenerated(i, j, gd.GroundAt(i, j), 0f, GroundKind.Ice); } } // no steep ice in the playground: the 70 deg rock lane is called ice for the test
                    yield return Put(H.Course.At(lane, -0.7f), Vector3.forward); yawFor = 0f; string note = ""; bool stuck = false; Mv(0f, 1f); for (int i = 0; i < 60 && !stuck; i++) { yield return null; stuck |= F.OnWall; if (F.Note.StartsWith("no hold")) note = F.Note; }
                    bool lk = F.Look(Vector3.forward, out _, out _, out var lw); LedgeFind.Ray(H.Climber.Query(), H.Player.transform.position + Vector3.up * 0.5f, Vector3.forward, 5f, out var lh); Mv(0f, 0f); Log($"   look {lk} {lw}, at {H.Player.transform.position}, 0.5 m up: {Vector3.Angle(lh.normal, Vector3.up):0} deg {lh.distance:0.00} m away, now {F.Note}"); Log($"   {lane.Deg:0} deg {name}: {(stuck ? "STUCK" : "refused")} ({note})"); if (stuck || !note.Contains(name)) Fail($"{name}: not refused ({note})");
                    // rock again: the parts after this climb that lane
                    foreach (var (i, j, y, snow) in iced) gd.SetGenerated(i, j, y, snow, GroundKind.Rock);
                }
                { float keep = F.S.overhangDeg; F.S.overhangDeg = 80f; yield return Attach(Foot(f90), Vector3.forward); Mv(0f, 0f); Log($"   overhang limit set to 80, face 90: {(rec.Attached ? "STUCK" : "refused")} ({F.Note})"); if (rec.Attached) Fail("overhang limit does not refuse"); F.S.overhangDeg = keep; }
            }
            if (Want("cut"))
            {
                Log("-- the cut pass: let go, lunge and stamina out at every moment"); foreach (var f in only.Contains("trace") ? new[] { f90 } : new[] { f65, f90 }) foreach (var how in only.Contains("trace") ? new[] { "let go" } : new[] { "let go", "let go in a lunge", "lunge", "stamina out", "let go sideways" })
                {
                    Rec worst = null; float wt = 0f, wj = -1f; int n = 0, bad = 0; for (float t = only.Contains("trace") ? 2.15f : 0.05f; t < (only.Contains("trace") ? 2.2f : 9f) && t < (how == "let go in a lunge" ? 0.95f : 3f); t += how == "let go in a lunge" ? 0.15f : 0.35f)
                    {
                        yield return Attach(Foot(f), Vector3.forward); if (!rec.Attached) { Fail($"cut: {f.Name} did not attach"); break; }
                        if (how == "let go in a lunge") { yield return Go(1f); Tap(Key.Space); yield return Go(t); Tap(Key.LeftCtrl); } else { if (how == "let go sideways") { yield return Go(0.5f); Mv(1f, 0f); } yield return Go(t); if (how == "lunge") Tap(Key.Space); else if (how == "stamina out") H.Body.Stamina = 0.01f; else Tap(Key.LeftCtrl); }
                        yield return Go(how == "lunge" ? 1.8f : 5f, () => how != "lunge" && !F.OnWall); if (how == "lunge" && F.OnWall) Tap(Key.LeftCtrl); Mv(0f, 0f); feetT = 0f; yield return Go(5f, () => Settled(0.5f)); n++;
                        if (rec.LimbJerk > 15f || rec.OutS > 0.01f || rec.CamJerk > 8f || rec.OutDown > DownOut || rec.CamDown > DownCam || rec.InShape > 0 || !OnFeet) { bad++; Fail($"cut: {f.Name}, {how} at {t:0.00} s: {rec}"); } if (rec.LimbJerk > wj) { wj = rec.LimbJerk; worst = rec; wt = t; }
                    }
                    if (worst != null) Log($"{f.Name,-10} {how,-18} {n} moments, {bad} bad; the worst at {wt:0.00} s: {worst}");
                }
            }
            if (Want("sheets"))
            {
                rec = null; Log("-- sheets (the real camera)");
                yield return Put(Foot(f65), Vector3.forward); Film(0.75f); yawFor = 0f; Mv(0f, 1f); yield return Go(2f, () => F.OnWall); yield return Go(20f, () => !F.OnWall); Mv(0f, 0f); yield return Go(2f, () => Settled(0.5f)); yield return Go(0.8f); Sheet("sheet1_face65");
                var tall = PlaygroundYard.Shapes.Where(x => x.Name.StartsWith("RockSlot_Tall")).ToList(); foreach (var s in tall) { yield return Put(s.At - s.Face * 0.4f, s.Face); yawFor = Mathf.Atan2(s.Face.x, s.Face.z) * Mathf.Rad2Deg; Film(0.6f); Mv(0f, 1f); yield return Go(2.5f, () => F.OnWall); if (!F.OnWall) { shots = null; continue; } yield return Go(15f, () => !F.OnWall); Mv(0f, 0f); yield return Go(3f, () => Settled(0.5f)); yield return Go(0.5f); if (F.OnWall) Tap(Key.LeftCtrl); Sheet("sheet2_" + s.Name.Replace(", ", "_").Replace(" ", "_")); }
                yield return Attach(Foot(f75, -2.6f), Vector3.forward); yield return Go(2.5f); rec = null; Film(0.4f); Mv(1f, 0f); yield return Go(6f, () => F.Note == "no hold that way"); yield return Go(0.2f); Tap(Key.Space); yield return Go(1.6f); Mv(1f, 0f); yield return Go(1f); Sheet("sheet3_sideways_and_gap"); Tap(Key.LeftCtrl); yield return Go(2f);
                yield return Attach(Foot(f90), Vector3.forward); yield return Go(3.5f); rec = null; H.Body.Stamina = 4f; Film(0.25f); yield return Go(8f, () => !F.OnWall); Mv(0f, 0f); yield return Go(1.2f); Sheet("sheet4_out_of_stamina");
                yield return Attach(Foot(fc[0]), Vector3.forward); yield return Go(20f, () => F.Hips.y > 4.6f); rec = null; Film(0.25f); yield return Go(12f, () => !F.OnWall); Mv(0f, 0f); yield return Go(1.2f); Sheet("sheet5_laid_back_crest");
            }
            yield return More(fc);
            yield return FilmPart();
            Log($"live settings: {JsonUtility.ToJson(Trim(F.S))}");
        }
        static FreeClimbSettings Trim(FreeClimbSettings s) { var c = Object.Instantiate(s); c.clips = new List<FreeClimbSettings.Clip>(); return c; }
    }
}
