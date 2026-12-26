using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.GunPlay;
using GE.Survival.Loop.Grid;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Swarm.EditorTools
{
    // TWO-PLAYS (Lead 12-23): Play starts without a domain reload here, so a static lives into the next Play. WINDOWED:
    //   Unity -projectPath . -executeMethod GE.Survival.Swarm.EditorTools.SwarmGate.TwoPlays -logFile <log>
    // Play, raid, stop in the middle of it, Play, raid again. Two checks:
    //   1. every static of the game's assemblies is read before the scene loads, in both Plays, and must be equal. Swarm and
    //      BreakCells fail the gate; the other owners' are listed only ("TWO other")
    //   2. the raid does the same in both: the cues, the first wave, the breaker, the kills, the blast
    public static partial class SwarmGate
    {
        const BindingFlags AnyStatic = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        static int twoPlay; static bool twoStopping;
        static readonly Dictionary<string, string>[] twoStart = new Dictionary<string, string>[3];
        static readonly Dictionary<string, float>[] twoDid = new Dictionary<string, float>[3];
        static bool twoCueCaught; static float twoLastCue;

        // before any Awake, after the resets (SubsystemRegistration)
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void TwoRead() { if (twoPlay > 0) { twoStart[twoPlay] = Statics(); twoWord[twoPlay] = HoldWord(); } }
        // CHECK raid-fix-1: two things a static's value does not show: what HoldPiece.Words answers (LoopRig puts the wood names in and
        // must take them out), and how many scene-load handlers ItemsRig has (one, however many Plays)
        static readonly string[] twoWord = new string[3];
        static string HoldWord() => GE.Survival.Hold.HoldPiece.Words == null ? "null" : GE.Survival.Hold.HoldPiece.Words("twig");
        static int ItemHandlers()
        {
            var f = typeof(UnityEngine.SceneManagement.SceneManager).GetField("sceneLoaded", AnyStatic); if (f == null) return -1; // -1: Unity's own field was renamed: the check fails, it does not pass blind
            return f.GetValue(null) is System.Delegate d ? d.GetInvocationList().Count(h => h.Method.DeclaringType.FullName.StartsWith("GE.Survival.Items.ItemsRig")) : 0;
        }

        public static void TwoPlays()
        {
            EditorSceneManager.OpenScene(SiegeScene);
            running = true; fails.Clear(); jobs.Clear(); t0 = EditorApplication.timeSinceStartup;
            twoStopping = false; twoCueCaught = false; twoPlay = 1; twoStart[1] = twoStart[2] = null; twoWord[1] = twoWord[2] = null; BlastOffNextPlay(); jobs.Push(TwoRaid(1));
            Check(EditorSettings.enterPlayModeOptionsEnabled && (EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableDomainReload) != 0, "TWO0: Play starts without a domain reload (else this gate proves nothing)");
            EditorApplication.update += TwoStep;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void TwoStep()
        {
            if (!running) { EditorApplication.update -= TwoStep; return; } Listen();
            if (EditorApplication.timeSinceStartup - t0 > 900) { fails.Add("timeout"); TwoEnd(); return; }
            if (twoStopping)
            {
                if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return;
                twoStopping = false; twoPlay = 2; jobs.Push(TwoRaid(2)); EditorApplication.isPlaying = true; return;
            }
            if (!EditorApplication.isPlaying || jobs.Count == 0) return;
            var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Hold = true; cb.Warmth = 100f; cb.Health = 100f; }
            GateInput.Tick();
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); }
            catch (System.Exception e) { Debug.Log("SWARMB exception " + e); fails.Add("exception"); TwoEnd(); return; }
            if (jobs.Count > 0) return;
            if (twoPlay == 1 && fails.Count(f => f.StartsWith("TWO1")) == 0) { GateInput.End(); twoStopping = true; EditorApplication.isPlaying = false; }
            else { if (twoPlay == 2) TwoCompare(); TwoEnd(); }
        }
        static void TwoEnd() { EditorApplication.update -= TwoStep; twoPlay = 0; Done(); }

        static IEnumerator TwoRaid(int play)
        {
            var did = twoDid[play] = new Dictionary<string, float>(); float t = Time.time; SwarmRig rig = null; LoopGun gun = null;
            while ((rig = R) == null || rig.Host == null || !rig.Host.Ready || (gun = Object.FindAnyObjectByType<LoopGun>()) == null || !gun.Ready || SwarmSleeper.All.Count == 0 || Time.time - t < 4f)
            { if (Time.time - t > 120f) { Check(false, $"TWO1: Play {play}: the siege scene never got ready"); yield break; } yield return null; }
            if (play == 1) { Check(SwarmSleeper.GateBlastOff, "TWO1: the blast-off gate's switch took in the Play it was armed for"); SwarmSleeper.GateBlastOff = false; }
            else Check(!SwarmSleeper.GateBlastOff, "TWO6: the Play after a blast-off gate has its last pulse blast again");
            Check(twoWord[play] == "twig" && HoldWord() == "kindling", $"TWO7: Play {play}: HoldPiece.Words before the scene says '{twoWord[play]}' for a twig (its own word: twig), with LoopRig there '{HoldWord()}' (kindling)");
            int ih = ItemHandlers(); Check(ih == 1, $"TWO8: Play {play}: ItemsRig's scene-load handlers: {ih} (want 1)");
            GateInput.Begin(); yield return Frames(2);
            var A = Named("Sleeper A") ?? SwarmSleeper.All[0]; var host = rig.Host; var pl = host.Player; var life = rig.GetComponent<SwarmLife>(); var S = A.settings;
            // three wall pieces, far behind him: cells for BreakCells (they are left standing when Play 1 stops)
            { var w = pl.transform.position - pl.transform.forward * 45f; for (int i = 0; i < 3; i++) Piece(OnGround(rig, w.x + i, w.z), Vector3.forward, 0, $"TwoPlaysWall{i}"); yield return Frames(3); }
            did["sleepers"] = SwarmSleeper.All.Count; did["breakers at the start"] = SwarmBreaker.All.Count; did["sleeper A leads"] = A.Leads ? 1 : 0;
            did["break cells"] = BreakCells.All.Count; did["break cells version"] = BreakCells.Version; did["breaker stun, s"] = SwarmTune.BreakerStunS;
            did["the rifle only"] = LoopGun.RifleOnly ? 1 : 0; did["body health"] = rig.settings.hp; did["most alive"] = S.maxAlive;
            // read-outs of Coder 2's: listed, never a fail
            Log($"TWO other: Play {play}: stair model there {GridWall.HasStairModel}");

            // the pulses, the waves and their cues. The wave cue is held back 8 s after the last one (cueUntil)
            A.GateSetThaw(0.8f); A.GateFaceC = 80f; A.GateLit = 1; float tr = Time.time; int cues0 = A.Cues;
            while (Time.time - tr < 30f && A.WaveSizes.Count(w => w > 0) == 0) yield return null;
            float firstCue = Time.time; did["first wave, bodies"] = A.WaveSizes.FirstOrDefault(w => w > 0); did["cues with the first wave"] = A.Cues - cues0; did["first wave after, s"] = Time.time - tr;
            if (play == 2) twoCueCaught = firstCue < twoLastCue + 8f; // Play 1's last cue would still hold this one back: the check can fail
            if (play == 1) twoLastCue = firstCue; int seen = A.Cues; float tc = Time.time;
            while (Time.time - tc < 25f && !A.Thawed && SwarmBreaker.All.Count == 0) { if (A.Cues != seen) { seen = A.Cues; if (play == 1) twoLastCue = Time.time; } yield return null; }
            did["a breaker came with the waves"] = SwarmBreaker.All.Count > 0 ? 1 : 0;

            // the kills: how many hits of 10 a body takes
            rig.Clear(); foreach (var b in SwarmBreaker.All.ToArray()) if (b) Object.Destroy(b.gameObject); A.GateLit = 0; A.GateFaceC = -1f; yield return Frames(3);
            var me = pl.transform.position; var fwd = pl.transform.forward; int k0 = rig.Kills, k = rig.Spawn(OnGround(rig, me.x + fwd.x * 14f, me.z + fwd.z * 14f), 0f), hits = 0;
            while (k >= 0 && rig.IsAlive(k) && hits < 20) { rig.HitAgent(k, 10f, rig.Pos[k] + Vector3.up * 0.4f, false); hits++; yield return null; }
            did["hits for a kill"] = hits; did["kills counted"] = rig.Kills - k0;

            // the breaker hunts him; it is left hunting him when Play 1 stops
            rig.Clear(); yield return Frames(2);
            var at = me + fwd * Mathf.Max(6f, life.settings.reachM - 2f); var br = SwarmBreaker.Make(OnGround(rig, at.x, at.z), me - at); float tb = Time.time;
            while (Time.time - tb < 20f && br && br.Now != SwarmBreaker.State.WindUp) yield return null;
            did["breaker winds up"] = br && br.Now == SwarmBreaker.State.WindUp ? 1 : 0; did["it is the one hunting him"] = br && SwarmBreaker.HuntsHim == br ? 1 : 0; did["its stun, s"] = br ? br.settings.stunS : -1f;

            // the thaw done: the blast
            if (play == 2 && br) { Object.Destroy(br.gameObject); yield return Frames(2); }
            var c = A.transform.position; for (int i = 0; i < 4; i++) rig.Spawn(OnGround(rig, c.x + 4f, c.z + (i - 1.5f) * 1.2f), 0f);
            yield return Frames(2); A.GateThaw(); yield return Seconds(0.5f); did["the blast killed"] = A.BlastKilled;

            if (play != 1) yield break;
            // Play 1 stops in the middle of the raid, with everything a player or a gate can leave behind
            rig.SpawnGroup(OnGround(rig, me.x + fwd.x * 25f, me.z + fwd.z * 25f), -fwd, 8, SwarmRig.Shape.Clump);
            SwarmTune.BreakerStunS = 5f; SwarmSleeper.WatcherRaid = true; SwarmSleeper.Beat += (s, p, l) => { }; SwarmSleeper.Blasted += s => { }; RaidClock.Ensure().Begin(null, me); SwarmSleeper.WaveHorn = true; SwarmSleeper.BoomAlt = true; SwarmSleeper.GateTake = true; SwarmSleeper.GateBlastOff = true;
            SwarmRig.RelaxPasses = 1; SwarmRig.GateOldMove = true; SwarmRig.PileWhy = true; SwarmRig.PressN[1] = 1; SwarmRig.PressSaid[1] = "left"; SwarmLife.Players.Add(pl.transform); LoopGun.HeavyShot = false;
            var kd = pl.GetComponent<KnockDown>(); if (!kd) kd = pl.gameObject.AddComponent<KnockDown>(); kd.Begin(-fwd, 2f, 2f); SwarmBreaker.Deferred = 5; yield return Seconds(0.3f);
            LoopGun.GateTrigger = LoopGun.GateAim = LoopGun.GateReload = true; GridBuild.GateTurn = GridBuild.GateB = GridBuild.GateLeft = GridBuild.GateRight = true; LoopCraft.ExtraStrikes = 7; // the loop's own (AUDIT-STATICS-1)
            LoopInventory.OldBarSpawn = LoopInventory.StillMode = LoopInventory.WoodRules = true; LoopInventory.StillCam = Camera.main; LoopInventory.FClaimed = () => true;
            Log($"TWO: Play 1 stops at {Time.time:0.0} s in the raid: {rig.Alive} alive, {SwarmBreaker.All.Count} breaker(s), last cue at {twoLastCue:0.0} s");
        }

        static void TwoCompare()
        {
            // 1. the statics
            Dictionary<string, string> a = twoStart[1], b = twoStart[2];
            if (a == null || b == null) { Check(false, "TWO2: the statics were not read before the scene"); return; }
            int mine = 0; var off = new List<string>(); var others = new List<string>();
            foreach (var kv in b)
            {
                bool own = Own(kv.Key); if (own) mine++; string was = a.TryGetValue(kv.Key, out var v) ? v : "(not there)";
                if (was != kv.Value) (own ? off : others).Add($"{kv.Key}: {was} -> {kv.Value}");
            }
            foreach (var o in off) Log($"TWO off: {o}"); foreach (var o in others) Log($"TWO other: {o}");
            Check(mine > 20 && off.Count == 0, $"TWO2: statics before the scene loads, Play 1 against Play 2: {mine} of Swarm, BreakCells and the loop read, {off.Count} differ{(off.Count > 0 ? ": " + string.Join("; ", off) : "")} ({others.Count} of the other owners' differ, listed as 'TWO other')");
            // 2. what the raid did
            Check(twoCueCaught, $"TWO3: Play 2's first wave came before Play 1's last cue ({twoLastCue:0.0} s) had run out: the cue check below can fail");
            var d1 = twoDid[1]; var d2 = twoDid[2]; var diff = new List<string>();
            foreach (var kv in d1) { float w = d2.TryGetValue(kv.Key, out var x) ? x : float.NaN; float tol = kv.Key.EndsWith("after, s") ? 0.5f : 0.001f; bool same = Mathf.Abs(kv.Value - w) <= tol; Log($"TWO raid: {kv.Key}: {kv.Value:0.##} | {w:0.##}{(same ? "" : "   <- differs")}"); if (!same) diff.Add($"{kv.Key} {kv.Value:0.##} -> {w:0.##}"); }
            Check(d1.Count >= 18 && d1.Count == d2.Count && diff.Count == 0, $"TWO4: the raid twice: {d1.Count} things compared, {diff.Count} differ{(diff.Count > 0 ? ": " + string.Join("; ", diff) : "")}");
            Check(d1["cues with the first wave"] == 1 && d1["first wave, bodies"] > 0 && d1["a breaker came with the waves"] == 1 && d1["breaker winds up"] == 1 && d1["the blast killed"] > 0 && d1["break cells"] >= 3,
                "TWO5: Play 1's raid did what a raid does (a wave with its cue, a breaker, a wind-up, the blast): not two empty raids");
        }
        static readonly string[] LoopOwn = { "LoopGun.GateTrigger", "LoopGun.GateAim", "LoopGun.GateReload", "GridBuild.GateTurn", "GridBuild.GateB", "GridBuild.GateLeft", "GridBuild.GateRight", "LoopCraft.ExtraStrikes",
            "LoopInventory.OldBarSpawn", "LoopInventory.StillMode", "LoopInventory.StillCam", "LoopInventory.FClaimed", "LoopInventory.CoreClaim", "LoopInventory.FActedFrame", "LoopInventory.WoodRules", "WoodFire.NameHook" };
        static bool Own(string key) => key.StartsWith("GE.Survival.Swarm.") || key.StartsWith("GE.Survival.Core.BreakCells.") || LoopOwn.Any(o => key.EndsWith("." + o));

        static Dictionary<string, string> Statics()
        {
            var d = new Dictionary<string, string>();
            foreach (var asm in System.AppDomain.CurrentDomain.GetAssemblies())
            {
                string n = asm.GetName().Name; if (!n.StartsWith("GE.Survival") || n.Contains("Editor") || n.Contains("Test")) continue;
                foreach (var ty in asm.GetTypes())
                {
                    if (ty.ContainsGenericParameters || ty.IsDefined(typeof(CompilerGeneratedAttribute), false)) continue;
                    foreach (var f in ty.GetFields(AnyStatic)) { if (f.IsLiteral) continue; object v; try { v = f.GetValue(null); } catch (System.Exception e) { v = e.GetType().Name; } d[$"{ty.FullName}.{f.Name.Replace("<", "").Replace(">k__BackingField", "")}"] = Say(v); }
                }
            }
            return d;
        }
        // a value as text: a dead Unity object, a list's length and an array's filled places show
        static string Say(object v)
        {
            if (v is null) return "null";
            if (v is Object o) return o ? "object" : "a destroyed object";
            if (v is System.Delegate) return "set";
            if (v is string || v.GetType().IsPrimitive || v.GetType().IsEnum) return System.Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture);
            if (v is System.Array ar) { int full = 0; foreach (var x in ar) if (!(x is null)) full++; return $"array {full} of {ar.Length}"; }
            if (v is ICollection c) return $"{c.Count} in it";
            return v.GetType().IsValueType ? v.ToString() : v.GetType().Name;
        }
    }
}
