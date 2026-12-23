using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using GE.Survival.AnimMix;
using GE.Survival.Move;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground.EditorTools
{
    // TWO-PLAYS (12-23): the way the director plays. One Unity, Play, a fall with no stamina, stop, Play again: jump, hold and climb must work at once.
    // The project enters Play without a domain reload, so what a static field holds lives into the next Play. Every other gate starts a fresh Unity and cannot see it.
    // -batchmode -executeMethod GE.Survival.Playground.EditorTools.FreeClimbGate.Twice   (no -quit, no -nographics)
    public static partial class FreeClimbGate
    {
        static int plays;
        static float lastFallAt;
        static Dictionary<string, string> first;
        // the first keys of the second Play come this soon, s
        const float AtOnceS = 0.5f;

        public static void Twice()
        {
            running = true;
            errors = 0;
            firstError = "";
            log.Clear();
            fails.Clear();
            only = "twoplays";
            System.IO.Directory.CreateDirectory(Out);
            bool off = EditorSettings.enterPlayModeOptionsEnabled && (EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableDomainReload) != 0;
            Log($"-- two Plays in one Unity; domain reload is {(off ? "off, as he plays" : "ON")}");
            if (!off) Fail("domain reload is on: this gate proves nothing");
            Application.logMessageReceived += OnLog;
            PlaygroundTools.MakeScene();
            EditorSceneManager.OpenScene(PlaygroundTools.ScenePath);
            plays = 1;
            more = NextPlay;
            jobs.Clear();
            jobs.Push(FirstPlay());
            t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        // the first Play is over: stop it, wait till it has stopped, start the second
        static bool NextPlay()
        {
            if (over != 0 || plays == 3) return false;
            if (plays == 1)
            {
                plays = 2;
                FreeClimbKeys.End();
                EditorApplication.isPlaying = false;
                return true;
            }
            if (EditorApplication.isPlayingOrWillChangePlaymode) return true;
            plays = 3;
            looped = false;
            feetT = 0f;
            feetF = 0;
            rec = null;
            jobs.Clear();
            jobs.Push(SecondPlay());
            over = -1;
            EditorApplication.isPlaying = true;
            return true;
        }

        static IEnumerator Ready()
        {
            while (true)
            {
                H = Object.FindAnyObjectByType<PlaygroundHost>();
                F = H ? H.GetComponent<FreeClimber>() : null;
                if (H && H.Ready && F && H.Body) break;
                yield return null;
            }
            Time.captureFramerate = 60;
            FreeClimbKeys.Begin();
            H.Input.enabled = true;
            yield return null;
        }

        static IEnumerator FirstPlay()
        {
            yield return Ready();
            first = Statics();
            yield return Works("first Play");
            // the later he falls, the longer the next Play would be dead
            yield return Go(10f);
            foreach (var (what, at) in new[] { ("the 12 m wall", PlaygroundFreeClimb.TallFoot + new Vector3(0f, 0f, -0.9f)) })
            {
                yield return ToWall(at);
                Mv(0f, 1f);
                yield return Go(20f, () => H.Player.transform.position.y >= 3f);
                H.Body.Stamina = 0.01f;
                bool down = false;
                yield return Go(6f, () =>
                {
                    down |= F.IsDown;
                    return down && !F.IsDown;
                });
                Mv(0f, 0f);
                lastFallAt = Time.time;
                Log($"   first Play: {what}, stamina out: {(down ? "fell, lay and got up" : "HE DID NOT FALL")}, at {Time.time:0.0} s of the Play; MoveAct.KnockedUntil is {MoveAct.KnockedUntil:0.0}");
                if (!down) Fail("first Play: no fall, so the second Play proves nothing");
            }
            // he stops Play while he is on the wall: nothing gets to end tidily
            yield return ToWall(PlaygroundFreeClimb.TallFoot + new Vector3(0f, 0f, -0.9f));
            Mv(0f, 1f);
            yield return Go(1f);
            Log($"   Play is stopped at {Time.time:0.0} s, {(F.OnWall ? "in the middle of a climb" : "on his feet")}");
        }

        static IEnumerator SecondPlay()
        {
            yield return Ready();
            Tell(first, Statics());
            Log($"   second Play: ready at {Time.time:0.00} s; MoveAct.KnockedUntil {MoveAct.KnockedUntil:0.0}, Busy {MoveAct.Busy}");
            if (MoveAct.Busy) Fail($"second Play: MoveAct.Busy at the start (KnockedUntil {MoveAct.KnockedUntil:0.0}, the clock {Time.time:0.0})");
            yield return Works("second Play");
            if (Time.time >= lastFallAt) Fail($"second Play: the test ended at {Time.time:0.0} s, after the time of the fall ({lastFallAt:0.0} s): it proves nothing");
        }

        static IEnumerator ToWall(Vector3 at)
        {
            Mv(0f, 0f);
            if (F.OnWall) Tap(Key.LeftCtrl);
            yield return Go(3f, () => OnFeet && !F.IsDown);
            if (!F.Gear)
            {
                Tap(Key.N);
                yield return Frames(5);
            }
            H.GoTo(at + Vector3.up * 0.05f, 0f);
            H.Player.Yaw = 0f;
            H.Camera.Yaw = 0f;
            yield return Frames(20);
            Mv(0f, 1f);
            yield return Go(3f, () => F.OnWall);
        }

        // jump, hold and climb, bare hands over a block, one after the other from the first moment
        static IEnumerator Works(string play)
        {
            yield return Go(AtOnceS);
            int j = H.Climber.Act.Jumps;
            float y = H.Player.transform.position.y, high = 0f, t = Time.time;
            Tap(Key.Space);
            yield return Go(0.7f, () =>
            {
                high = Mathf.Max(high, H.Player.transform.position.y - y);
                return false;
            });
            bool jumped = H.Climber.Act.Jumps > j && high > 0.45f;
            Log($"   {play}: Space at {t:0.0} s: {(jumped ? $"jumps, {high:0.00} m" : "NO JUMP")}");
            if (!jumped) Fail($"{play}: Space at {t:0.0} s does not jump (up {high:0.00} m)");

            // Coder 2's line: W into the 55 slope and into face 90 takes hold, and he climbs
            foreach (string what in new[] { "55 rock", "face 90" })
            {
                t = Time.time;
                yield return ToWall(what == "face 90" ? PlaygroundFreeClimb.Faces[4].Foot + new Vector3(0f, 0f, -0.9f) : LaneFoot(what));
                bool held = F.OnWall;
                float took = Time.time - t;
                y = H.Player.transform.position.y;
                yield return Go(1.5f);
                float rose = H.Player.transform.position.y - y;
                Log($"   {play}: W into {what} at {t:0.0} s: {(held ? $"holds after {took:0.0} s" : $"NO HOLD ({F.Note})")}, 1.5 s later {rose:0.00} m higher");
                if (!held) Fail($"{play}: no hold on {what} ({F.Note})");
                else if (rose < 0.4f) Fail($"{play}: on {what} he does not climb ({rose:0.00} m in 1.5 s)");
                Mv(0f, 0f);
                Tap(Key.LeftCtrl);
                yield return Go(6f, () => OnFeet && !F.IsDown);
            }

            // the walker's own climb over the 1.4 m block beside the start, with Space
            Tap(Key.N);
            yield return Frames(5);
            float x = PlaygroundFreeClimbX();
            float z = PlaygroundFreeClimb.MidZ.x;
            H.GoTo(new Vector3(x, H.Course.Data.SurfaceHeight(x, z - 1f) + 0.05f, z - 1f), 0f);
            H.Player.Yaw = 0f;
            H.Camera.Yaw = 0f;
            yield return Frames(20);
            t = Time.time;
            y = H.Player.transform.position.y;
            Mv(0f, 1f);
            yield return Go(0.35f);
            Tap(Key.Space);
            yield return Go(3f, () => H.Player.transform.position.y - y > 1.2f && OnFeet);
            float up = H.Player.transform.position.y - y;
            Mv(0f, 0f);
            Log($"   {play}: W and Space at the 1.4 m block, no gear, at {t:0.0} s: {(up > 1.2f ? "on top" : "NOT on top")} ({up:0.00} m up)");
            if (up < 1.2f) Fail($"{play}: the 1.4 m block is not climbed ({up:0.00} m up)");
            yield return Go(0.5f);
        }
        // 0.9 m before the lane's foot
        static Vector3 LaneFoot(string name)
        {
            foreach (var l in H.Course.Lanes)
                if (l.Name == name) return H.Course.At(l, -0.9f);
            Fail($"no lane {name}");
            return Vector3.zero;
        }
        static float PlaygroundFreeClimbX()
        {
            foreach (var l in H.Course.Lanes)
                if (l.Name == PlaygroundHost.FirstLane) return l.X + PlaygroundFreeClimb.CornerX;
            return 0f;
        }

        // ---- every static field of the game's own assemblies, as it is when the playground is ready ----
        static Dictionary<string, string> Statics()
        {
            var all = new Dictionary<string, string>();
            foreach (var a in System.AppDomain.CurrentDomain.GetAssemblies())
            {
                string an = a.GetName().Name;
                if (!an.StartsWith("GE.") || an.Contains("Editor") || an.Contains("Test")) continue;
                foreach (var t in a.GetTypes())
                {
                    if (t.ContainsGenericParameters || t.Name.Contains("<>c")) continue;
                    foreach (var f in t.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                    {
                        if (f.IsLiteral) continue;
                        all[t.FullName + "." + f.Name] = Say(f.GetValue(null));
                    }
                }
            }
            return all;
        }
        static string Say(object v)
        {
            if (v is Object o) return o ? "an object" : "a destroyed object";
            if (v == null) return "null";
            if (v is string || v.GetType().IsPrimitive || v.GetType().IsEnum) return v.ToString();
            if (v is System.Delegate d)
            {
                int dead = 0;
                foreach (var one in d.GetInvocationList())
                    if (one.Target is Object target && !target) dead++;
                return $"{d.GetInvocationList().Length} calls, {dead} into destroyed objects";
            }
            // a scratch buffer keeps its length; a list or a table that fills up does not
            if (v is ICollection c) return $"{c.Count} entries";
            return v.GetType().IsValueType ? v.ToString() : "something";
        }
        static void Tell(Dictionary<string, string> was, Dictionary<string, string> now)
        {
            int same = 0, made = 0;
            foreach (var k in now)
            {
                was.TryGetValue(k.Key, out string w);
                if (w == k.Value) same++;
                // made once and kept: a texture, a mesh, a reflection handle
                else if (w == "null" && (k.Value == "an object" || k.Value == "something")) made++;
                else
                {
                    Log($"   STATIC left over from the first Play: {k.Key}: {w} -> {k.Value}");
                    if (k.Key.StartsWith("GE.Survival.Move.") || k.Key.StartsWith("GE.Survival.AnimMix.") || k.Key.StartsWith("GE.Survival.Playground.")) Fail($"{k.Key} starts the second Play with {k.Value} (the first: {w})");
                }
            }
            Log($"   {now.Count} static fields in the game: {same} the same at the start of both Plays, {made} made once and kept");
        }
    }
}
