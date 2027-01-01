using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.GunPlay;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Swarm;
using GE.Survival.Terrain;
using GE.Survival.WatchGaze;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace GE.Survival.Hud.EditorTools
{
    /// <summary>ATTENTION-CHECK-1 (the director 1 Jan): does any loud noise raise the Watcher's attention? It only reads and logs, nothing of the game is changed.
    /// The sleeper world with the rows of -mySwitches, seed 1. By day and by night at the crash site: a quiet stretch, running, the axe and a falling tree,
    /// a full magazine with the real held trigger, one shell's blast. Then the control: one core's beat, which must raise it, and a magazine while he is found.</summary>
    public static partial class HudGate
    {
        public static void Noise() { mostS = 2400; TreeSaveBegin("noise.txt", NoiseRun()); }
        static readonly List<string> noRows = new List<string>();
        static string Rows(string row) => System.IO.File.ReadAllLines(SheetRows.MinePath()).Any(x => x.StartsWith(row + ",1")) ? "ON" : "off (not in his rows)";
        static float noMax; // the highest attention seen in the last stretch

        // one stretch: what is done runs while the attention is read each frame
        static IEnumerator NoStretch(string name, IEnumerator act, float afterS)
        {
            var g = GazeRig.I; var pat = CrashWatchPatrol.I; var gun = pat.Gun; int shots0 = gun.Shots, heard0 = pat.OwnHeard, beats0 = g.Calls.Beats, blasts0 = gun.Blasts; float before = g.Wanted, most = before, end = 0f; string state0 = $"{g.State}"; var states = new HashSet<string> { state0 };
            void Read() { most = Mathf.Max(most, g.Wanted); states.Add($"{g.State}"); Keep(); }
            var st = new Stack<IEnumerator>(); if (act != null) st.Push(act); double t0n = NowS;
            while (st.Count > 0) { if (!st.Peek().MoveNext()) { st.Pop(); continue; } if (st.Peek().Current is IEnumerator inner) { st.Push(inner); continue; } Read(); yield return null; }
            end = g.Wanted; double tAct = NowS - t0n, to = NowS + afterS; while (NowS < to) { Read(); yield return null; }
            noMax = most; var me = O.Valley.Player.transform.position; var near = 999f; var sw = pat.Swarm; if (sw) for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k)) near = Mathf.Min(near, (sw.Pos[k] - me).magnitude);
            string row = $"{name,-34} | before {before,5:0.0} | during, most {most,5:0.0} | at its end {end,5:0.0} | {afterS:0} s after {g.Wanted,5:0.0} | gaze {string.Join(">", states)} | {tAct:0.0} s, shots {gun.Shots - shots0}, blasts {gun.Blasts - blasts0}, core beats {g.Calls.Beats - beats0} | the patrol heard {pat.OwnHeard - heard0}, machines alive {pat.PatrolAlive}, nearest {(near > 900f ? "none" : near.ToString("0") + " m")} | sight free {g.SightFree(me)}";
            noRows.Add(row); Log("   " + row);
        }
        static IEnumerator NoMagazine()
        {
            var gun = CrashWatchPatrol.I.Gun; gun.GateFill(); int mag = gun.InMag, s0 = gun.Shots; LoopGun.GateHold = true; double t = NowS;
            while (gun.InMag > 0 && NowS - t < 30) yield return null; LoopGun.GateHold = false; yield return Frames(3);
            Say(gun.Shots - s0 >= mag && mag > 1, $"a full magazine: {gun.Shots - s0} shots of {mag}");
        }
        static IEnumerator NoRunOn()
        {
            var a = O.Valley.Player.transform.position; GateInput.Hold(Key.LeftShift, true); GateInput.Hold(Key.W, true); yield return Wait(5); GateInput.Hold(Key.W, false); GateInput.Hold(Key.LeftShift, false); yield return Frames(3);
            float m = Vector3.Distance(a, O.Valley.Player.transform.position); Say(m > 4f, $"he ran {m:0} m in 5 s");
        }
        static IEnumerator NoFell()
        {
            var he = O.Valley.Player.transform.position; var near = new List<ForestTree>(); DeadForestView.I.Near(he.x, he.z, 150f, near); WoodAxe.Standing s = null;
            foreach (var x in near.Where(x => x.Kind != ForestTreeKind.Stump && x.Kind != ForestTreeKind.Fallen && !x.Burnt && !x.Broken && x.ButtCm >= 15f).OrderBy(x => (x.Pos - new Vector2(he.x, he.z)).sqrMagnitude).Take(6).ToList())
            {
                O.Move.Place(Ground(new Vector3(x.Pos.x - 1.2f, 0f, x.Pos.y)), 90f); yield return Kept(2); s = TsStanding(x.Pos); if (s != null) { Log($"      a dead tree of {x.ButtCm:0} cm, {x.HeightM:0} m high, {(x.Pos - new Vector2(he.x, he.z)).magnitude:0} m from the place"); break; }
            }
            if (s == null) { Say(false, "no dead tree to fell"); yield break; }
            var axe = Object.FindAnyObjectByType<WoodAxe>(); axe.GateTree = s; int n = 0; while (s.Go && !s.Falling && n < 100) { axe.Hit(s.At + Vector3.up); n++; yield return Kept(0.5); } axe.GateTree = null;
            Say(s.Falling, $"the tree falls after {n} strokes"); yield return Kept(6);
        }
        static IEnumerator NoBlast()
        {
            var g = CrashWatchPatrol.I.Gun; var p = Ground(O.Valley.Player.transform.position + O.Valley.Player.transform.forward * 15f) + Vector3.up * 0.3f;
            typeof(LoopGun).GetMethod("Blow", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(g, new object[] { p, g.blastR, g.blastDmg, false, 1f, null, -1 }); yield return Frames(3);
        }
        static IEnumerator NoDraw(bool on) { if (LoopModes.WeaponOut != on) { yield return GateInput.Tap(LoopModes.SwitchKey); yield return Until(() => LoopModes.WeaponOut == on && !LoopModes.Changing, 4); } Say(LoopModes.WeaponOut == on, on ? "the rifle is in his hands" : "the rifle is on his back"); }

        static IEnumerator NoPart(string when, float clock, Vector3 home)
        {
            var g = GazeRig.I; O.Clock.Set(clock); O.Move.Place(Ground(home), 90f); yield return Kept(8); Log($"== {when}: clock {O.Clock.HourNow:0.0} h, {(home - CrashWatchRig.I.EyeAt).magnitude:0} m from the eye, gaze {g.State}, attention {g.Wanted:0.0}");
            float most = 0f; int beats = g.Calls.Beats; yield return NoDraw(false);
            yield return NoStretch($"{when}: quiet", null, 10f); most = Mathf.Max(most, noMax);
            yield return NoStretch($"{when}: he runs", NoRunOn(), 5f); most = Mathf.Max(most, noMax);
            yield return NoStretch($"{when}: axe and a falling tree", NoFell(), 15f); most = Mathf.Max(most, noMax);
            O.Move.Place(Ground(home), 90f); yield return Kept(2); yield return NoDraw(true);
            yield return NoStretch($"{when}: a full magazine", NoMagazine(), 30f); most = Mathf.Max(most, noMax);
            yield return NoStretch($"{when}: three more magazines", NoThree(), 30f); most = Mathf.Max(most, noMax);
            yield return NoStretch($"{when}: a shell's blast", NoBlast(), 15f); most = Mathf.Max(most, noMax);
            Say(g.Calls.Beats == beats, $"{when}: no core beat in this part, so the noise stood alone"); Log($"   RESULT {when}: the highest attention in the whole part is {most:0.0}");
        }
        static IEnumerator NoThree() { for (int i = 0; i < 3; i++) { yield return NoMagazine(); yield return Kept(1); } }

        static IEnumerator NoiseRun()
        {
            yield return Play(true); yield return ForestBegin(); yield return GateInput.Click(); int err0 = errors.Count; noRows.Clear();
            foreach (var d in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) d.enabled = false; keepWell = true; // he may not die in the middle of it; nothing else is switched off
            var g = GazeRig.I; var pat = CrashWatchPatrol.I; Say(g && g.Ready && pat && pat.Gun && DeadForestView.I, "the Watcher's gaze, the patrol, the gun and the forest are in the world"); if (!g || !g.Ready || !pat || !pat.Gun) yield break;
            var s = g.S; Log($"   seed {AssetDatabase.LoadAssetAtPath<TerrainSettings>(LandAsset).seed}; gaze on by its asset {s.on}, by the play's start {GazeRig.ForceOn}; found gives {s.wantedFound}; raid in the crash world without a sleeper {s.raidInCrash}, with one {s.raidAtSleepers}; signals.list {Rows("signals.list")}; crash.patrol_search {CrashWatchPatrol.SearchOn}; the patrol hears a shot within {CrashWatchPatrol.Shot.N(CrashWatchRig.I.S).carryM} m");
            var home = O.Valley.Player.transform.position; if (!pat.HasRifle) { O.Move.Place(pat.RifleAt + Vector3.up * 0.1f, 90f); yield return Kept(1); Say(pat.TakeRifle(), "he takes the rifle at the wreck"); yield return Kept(2); }
            var c = O.DaySettings.clock; float noon = DayClock.DayS(c) * 0.5f, night = DayClock.DayS(c) + DayClock.NightS(c) * 0.5f;
            yield return NoPart("day", noon, home); yield return NoPart("night", night, home);

            // the control: the number CAN go up, by the one thing that calls the eye
            O.Clock.Set(noon); var open = home; for (int i = 0; i < 24 && !g.SightFree(open); i++) open = Ground(home + Quaternion.Euler(0f, i * 30f, 0f) * Vector3.forward * (30f + 15f * (i / 12)));
            O.Move.Place(Ground(open), 90f); yield return Kept(3); Log($"== control: open ground, the eye's sight to him free {g.SightFree(open)}");
            bool took = g.Calls.Beat(O.Valley.Player.transform.position); Say(took, "one core's beat (the same call a thawing sleeper makes) is taken");
            yield return NoStretch("control: after one core's beat", Until(() => g.Found, 60), 1f); Say(g.Found && noMax >= s.wantedFound - 1f, $"the beat raises it to {noMax:0.0}");
            yield return NoStretch("found: 5 s without a shot", null, 5f); yield return NoStretch("found: a full magazine", NoMagazine(), 1f);
            Log("---- the table"); foreach (var r in noRows) Log(r); Say(errors.Count == err0, errors.Count == err0 ? "no new error" : $"new errors: {errors[err0]}");
        }
    }
}
