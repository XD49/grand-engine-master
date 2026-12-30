using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // STICK-TRACE-1: a stick put down the ordinary way (Q) in the play world as it stands: where it is each second for a minute and a half, and what moved it.
    // It only watches. Every wake of THIS stick is caught with its reason (the rest rule's own count is of all wood in the world, the
    // wreck's burning branches too), and what it went while awake is added to that reason. What it went while frozen is another writer's.
    // He stands still all the while: how near it comes to his feet, whether it burns him, and when it last moved are told too.
    // Cases: he stands below it, so downhill is toward him; above it, so a pull toward him would show against the slope; with fire.log_turn;
    // with fire.torch; cold wood; near level snow.
    public static partial class HudGate
    {
        const int TraceS = 90;

        public static void StickTrace()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            GateRun.Begin();
            mostS = 3600;
            Begin("stick_trace.txt", RunStickTrace());
        }

        static IEnumerator RunStickTrace()
        {
            Say(!LoopTorch.On && !WoodBodies.LogTurnOn, "fire.torch and fire.log_turn are off as the game stands");
            yield return Play(true);
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            while (CrashWatchRestart.BlackUp) yield return null;
            GateInput.Begin();
            yield return Wait(8);
            yield return GateInput.Click();
            keepWell = true;
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var death in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) death.enabled = false;
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) + 60f);
            var home = O.Valley.Player.transform.position;
            // each case has snow no fire has melted yet, 4 m on, with about the same slope
            var below = new List<Vector3>();
            var above = new List<Vector3>();
            var level = new List<Vector3>();
            for (int z = -4; z <= 4; z++)
            {
                for (int x = 0; x <= 8; x++)
                {
                    var at = Ground(home + new Vector3(20f + x * 4f, 0f, z * 4f));
                    // he looks along +x, the stick lies that way: downhill toward -x is toward him
                    var s = SnowSlope(at + Vector3.right * 0.8f);
                    if (s.magnitude < 0.05f) level.Add(at);
                    if (s.magnitude > 0.45f) continue;
                    if (s.x < -0.2f) below.Add(at);
                    if (s.x > 0.2f) above.Add(at);
                }
            }
            Log($"places near him with a slope of 0.2 to 0.45: {below.Count} where he stands below the stick, {above.Count} above it; {level.Count} under 0.05");
            if (below.Count < 4 || above.Count < 1) Say(false, "too few sloping places");
            else
            {
                yield return StickCase("he is below, burning", below[0], true);
                yield return StickCase("he is above, burning", above[0], true);
                WoodBodies.LogTurnOn = true;
                yield return StickCase("he is below, burning, fire.log_turn", below[1], true);
                WoodBodies.LogTurnOn = false;
                LoopTorch.On = true;
                yield return Kept(1);
                yield return StickCase("he is below, burning, fire.torch", below[2], true);
                LoopTorch.On = false;
                yield return Kept(1);
                yield return StickCase("he is below, cold", below[3], false);
            }
            if (level.Count > 0) yield return StickCase("level, burning", level[0], true);
            errors.RemoveAll(e => e.Contains("UnityConnectWebRequestException"));
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
            GateInput.End();
        }

        // which way the snow falls there and how steeply, over half a metre
        static Vector2 SnowSlope(Vector3 at)
        {
            var g = O.Valley.Ground;
            return new Vector2(g.SurfaceHeight(at.x - 0.25f, at.z) - g.SurfaceHeight(at.x + 0.25f, at.z), g.SurfaceHeight(at.x, at.z - 0.25f) - g.SurfaceHeight(at.x, at.z + 0.25f)) / 0.5f;
        }

        sealed class Cause
        {
            public int N;
            public float M;
            public float Most;
            public float Turned;
        }

        static IEnumerator StickCase(string name, Vector3 spot, bool lit)
        {
            O.Move.Place(spot, 90f);
            O.Valley.Camera.ResetView(90f);
            yield return Kept(3);
            var from = O.Valley.Player.transform.position + O.Valley.Player.transform.forward * 0.6f + Vector3.up * 0.3f;
            var p = lit ? TorchStick(2.5f, 0.7f) : Wood.W.MakeOf("stick", 2.5f, 0.7f, 0f, from - Vector3.forward * 0.35f, from + Vector3.forward * 0.35f);
            if (!lit) Wood.W.Pieces.Add(p);
            yield return IntoHand(p, lit);
            yield return Kept(1);
            yield return GateInput.Tap(Key.Q);
            yield return Until(() => !p.Held && Wood.Bodies.Of(p) != null, 12);
            if (p.Held)
            {
                Say(false, $"{name}: still held 12 s after Q");
                Wood.DropAll();
                yield return Until(() => !p.Held, 12);
            }
            var causes = new Dictionary<string, Cause>();
            var start = p.Mid;
            var last = p.Mid;
            float side = p.Side;
            string why = "put down";
            var down = SnowSlope(start);
            var downhill = down.magnitude > 0.001f ? down.normalized : Vector2.right;
            var him = O.Valley.Player.transform;
            var stood = him.position;
            var health = Object.FindAnyObjectByType<NightHealth>();
            var toHim = new Vector2(stood.x - start.x, stood.z - start.z).normalized;
            float nearest = FeetGap(p, stood);
            float atStart = nearest;
            float burntS = 0f;
            double movedAt = 0;
            var rested = start;
            int wakes = 0;
            bool wasLoose = true;
            bool wokeNow = false;
            string second = "";
            System.Action<WoodBody, string> seen = (b, w) =>
            {
                if (b.P != p) return;
                wakes++;
                wokeNow = true;
                // the height in the reason would make each one a cause of its own
                why = System.Text.RegularExpressions.Regex.Replace(w, "[@(][^ )]*[^)]*\\)?", "").Trim();
                if (!causes.TryGetValue(why, out var c)) causes[why] = c = new Cause();
                c.N++;
                second += (second == "" ? "" : "; ") + w;
            };
            Wood.Bodies.Rest.OnWakeWhy += seen;
            Log($"{name}: Q laid it at slope {down.magnitude:0.00}, it slopes {Slope(p):0} deg; put at {start}, side {side:0}; {Parts(p)}; wind {Wood.WindMs:0.0} m/s");
            double t = NowS;
            for (int s = 1; s <= TraceS; s++)
            {
                float awake = 0f;
                float still = 0f;
                int frames = 0;
                int up = 0;
                while (NowS < t + s)
                {
                    Keep();
                    yield return null;
                    if (!Wood.W.Pieces.Contains(p)) break;
                    var body = Wood.Bodies.Of(p);
                    var step = p.Mid - last;
                    float went = step.x * downhill.x + step.z * downhill.y;
                    float flat = new Vector2(step.x, step.z).magnitude;
                    bool loose = body != null && body.Awake;
                    frames++;
                    if (loose) up++;
                    // the step that froze it moved it too
                    bool his = loose || wasLoose || wokeNow;
                    wasLoose = loose;
                    wokeNow = false;
                    if (his) awake += went;
                    else still += went;
                    string of = his ? why : "frozen, moved by something else";
                    if (!causes.TryGetValue(of, out var c)) causes[of] = c = new Cause();
                    c.M += went;
                    c.Most = Mathf.Max(c.Most, flat);
                    c.Turned += Mathf.Abs(Mathf.DeltaAngle(side, p.Side));
                    last = p.Mid;
                    side = p.Side;
                    nearest = Mathf.Min(nearest, FeetGap(p, him.position));
                    if (health && health.BurnPerS > 0f) burntS += Time.deltaTime;
                    // under 1 cm in all is no going on
                    if (new Vector2(last.x - rested.x, last.z - rested.z).magnitude < 0.01f) continue;
                    rested = last;
                    movedAt = NowS - t;
                }
                if (!Wood.W.Pieces.Contains(p))
                {
                    Log($"{name}: {s} s: it is gone from the world");
                    break;
                }
                var off = p.Mid - start;
                float snow = O.Valley.Ground.SurfaceHeight(p.Mid.x, p.Mid.z);
                Log($"{name} {s,2} s: from its place {off.x:+0.000;-0.000} {off.z:+0.000;-0.000}, up {off.y:+0.000;-0.000}; this second {awake * 100f:+0.0;-0.0} cm downhill awake, {still * 100f:+0.0;-0.0} frozen; awake {up} of {frames} frames; {FeetGap(p, him.position):0.00} m from his feet; over the snow {p.Mid.y - snow - WoodFireRig.VisR(p):+0.000;-0.000}, slope {SnowSlope(p.Mid).magnitude:0.00}, it slopes {Slope(p):0} deg, side {p.Side:0}; {(p.AnyHot ? "hot" : "out")}; {(second == "" ? "no wake" : second)}");
                second = "";
            }
            Wood.Bodies.Rest.OnWakeWhy -= seen;
            var all = p.Mid - start;
            Log($"{name}: SUM {new Vector2(all.x, all.z).magnitude:0.00} m from its place, {all.x * downhill.x + all.z * downhill.y:0.00} m of it downhill, {all.y:0.00} up; {wakes} wakes of its own");
            Log($"{name}: SUM toward him {Vector2.Dot(new Vector2(all.x, all.z), toHim) * 100f:0.0} cm; from his feet {atStart:0.00} m at the start, {nearest:0.00} m at the nearest; it burned him {burntS:0.0} s; it last went on by 1 cm at {movedAt:0} s of {TraceS}; he moved {Vector3.Distance(him.position, stood):0.00} m");
            foreach (var c in causes.OrderByDescending(c => Mathf.Abs(c.Value.M))) Log($"{name}: CAUSE '{c.Key}': {c.Value.N} times, {c.Value.M * 100f:0.0} cm downhill, most in one frame {c.Value.Most * 100f:0.0} cm, turned {c.Value.Turned:0} deg about its length");
            Wood.W.Pieces.Remove(p);
            yield return Kept(1);
        }

        // from the middle of his feet to the nearest side of the wood, seen from above (the rule that burns him measures the same way)
        static float FeetGap(WoodPiece p, Vector3 feet)
        {
            var a = new Vector2(p.A.x, p.A.z);
            var ab = new Vector2(p.B.x, p.B.z) - a;
            var f = new Vector2(feet.x, feet.z);
            float k = ab.sqrMagnitude > 1e-8f ? Mathf.Clamp01(Vector2.Dot(f - a, ab) / ab.sqrMagnitude) : 0f;
            return Vector2.Distance(f, a + ab * k) - p.R;
        }

        static float Slope(WoodPiece p) => Vector3.Angle(p.B - p.A, Vector3.ProjectOnPlane(p.B - p.A, Vector3.up));
    }
}
