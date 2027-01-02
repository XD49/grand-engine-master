using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Swarm;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // FIRE-PULL-1 (patrol.fire_pull): which fire a due visit goes to. -hoSeed n, the rows from -mySwitches (patrol.by_player and crash.patrol_search on). Each case is asked with the switch off, then on:
    //   before    his fire is lit inside the second between two readings of the fires, then the visit falls due
    //   wait      his fire is lit after the pick, before the patrol is made
    //   dies      his fire is the one picked and goes out before the patrol is made
    //   bigfar    a fire three times his burns 60 m off: his own must win
    //   bignear   a weak fire at his feet, a great one 22 m off: on, the great one wins; off, the nearest
    //   equal     two fires of the same wood, 20 m and 30 m off: the nearer wins
    //   alone     (on only, far from the wreck) his fire is picked and goes out with no other fire in reach: he himself draws them, as without a fire
    //   two       (on only) a second player 40 m off with a fire, none at the first
    // All but alone and two are asked at two frame rates.
    // The fires are real burning wood. The gate moves the clock, and the moment the visit sets out (dueT); the pick and the goal are the game's own. Every patrol made is taken away at once.
    public static partial class HudGate
    {
        public static void FirePull()
        {
            var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-hoSeed"); int seed = i >= 0 && int.TryParse(a[i + 1], out int s) ? s : 1;
            UnityEditor.AssetDatabase.LoadAssetAtPath<GE.Survival.Terrain.TerrainSettings>(LandAsset).seed = hullSeed = seed;
            EditorSceneManager.OpenScene(SleeperStart.LoopScene); SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1"); GateRun.Begin(); mostS = 2700;
            Begin("fire_pull.txt", PullRun());
        }

        static IEnumerator PullRun()
        {
            yield return Play(true); errors.Clear();
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>(); Wood = Object.FindAnyObjectByType<WoodFireRig>(); H = Object.FindAnyObjectByType<GameHud>(); Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && H && H.Pack && WorldPlayer.I && CrashWatchPatrol.I && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            while (CrashWatchRestart.BlackUp) yield return null;
            GateInput.Begin(); CursorGate.Driven = Application.isBatchMode; yield return Wait(8); keepWell = true;
            foreach (var death in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) death.enabled = false;
            var pat = CrashWatchPatrol.I; Say(pat.EnsureSwarm(), "the swarm is in this world"); if (!pat.Swarm) yield break; var r = CrashWatchRig.I; bool was = CrashWatchPatrol.FirePull;
            Log($"   --   seed {r.T.Seed}; patrol.by_player {CrashWatchPatrol.ByPlayer}, patrol search {CrashWatchPatrol.SearchOn}, signals.list {FireSignals.Listed}, patrol.fire_pull {was}, no fire counts nearer than {r.S.firePullNearM} m");
            Say(CrashWatchPatrol.ByPlayer && CrashWatchPatrol.SearchOn && r.S.ownJobOn, "the patrol's rule by player is on");
            var at = PlaceOff(100f); yield return SetPieceDown(at, "fire pull"); at = O.Valley.Player.transform.position; var w = r.SiteAt - at; w.y = 0f; w.Normalize();
            Vector3 G(Vector3 p) { p.y = r.GroundY(p.x, p.z); return p; }
            var his = G(at + Vector3.forward * 1.8f); var old = G(at + w * 74f);
            // the first visit of the first night is the crash's: it is let go by
            yield return PullPart(pat, 0); yield return Until(() => pat.Visits > 0, 20); Inside2(pat, "dueT", Time.time); yield return Until(() => TakeOut(pat) > 0, 60); Log($"   --   the first visit was drawn by '{pat.DrawnBy}'");
            int part = 1;
            int fps0 = Application.targetFrameRate, sync0 = QualitySettings.vSyncCount; QualitySettings.vSyncCount = 0;
            foreach (int fps in new[] { 60, 10 }) foreach (bool on in new[] { false, true })
            {
                CrashWatchPatrol.FirePull = on; Application.targetFrameRate = fps; int f0 = Time.frameCount; float rt0 = Time.realtimeSinceStartup; yield return Kept(4); Log($"   --   switch {(on ? "ON" : "OFF")}, asked for {fps} frames a second, it runs {(Time.frameCount - f0) / (Time.realtimeSinceStartup - rt0):0.0}");
                foreach (string c in new[] { "before", "wait", "dies", "bigfar", "bignear", "equal" }) { yield return PullCase(pat, c, on, at, his, old, w, part, null); part = (part + 1) % 3; }
            }
            Application.targetFrameRate = fps0; QualitySettings.vSyncCount = sync0;
            var mate = new GameObject("second player (gate)").transform; mate.position = G(at + Quaternion.Euler(0f, 90f, 0f) * w * 40f);
            SwarmLife.Players.Clear(); SwarmLife.Players.Add(O.Valley.Player.transform); SwarmLife.Players.Add(mate);
            yield return PullCase(pat, "two", true, at, G(mate.position + Vector3.forward * 2f), old, w, part, mate); SwarmLife.Players.Clear(); Object.Destroy(mate.gameObject);
            var lone = PlaceOff(260f); yield return PullPart(pat, 0); yield return SetPieceDown(lone, "alone"); lone = O.Valley.Player.transform.position; yield return PullCase(pat, "alone", true, lone, G(lone + Vector3.forward * 1.8f), lone, w, (part + 1) % 3, null);
            CrashWatchPatrol.FirePull = was; keepWell = false; CursorGate.Driven = false; GateInput.End(); Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }

        static void Inside2(object o, string name, object v) => o.GetType().GetField(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).SetValue(o, v);
        static IEnumerator PullPart(CrashWatchPatrol pat, int part) { TakeOut(pat); Inside2(pat, "dueT", -1f); Inside2(pat, "ownPendN", 0); yield return PartTo(part); }
        static WoodPiece[] FireOf(Vector3 at, int logs, float kgShare = 1f)
        {
            var all = new List<WoodPiece>(); for (int k = 0; k * 3 < logs; k++) all.AddRange(SootFire(at + Quaternion.Euler(0f, k * 120f, 0f) * Vector3.forward * (logs > 3 ? 0.55f : 0f)));
            while (all.Count > logs) { Wood.W.Pieces.Remove(all[all.Count - 1]); all.RemoveAt(all.Count - 1); }
            return all.ToArray();
        }
        // the gate's own count, from the burning wood alone: the heaps over half a kW within reach of a player, the one nearest to a player and the one felt most
        static (Vector3 near, Vector3 felt, string say) PullCount(Transform mate)
        {
            var S = CrashWatchRig.I.S; var me = O.Valley.Player.transform.position; var heaps = new List<(Vector3 at, float kw, float m)>();
            foreach (var g in Wood.W.Groups)
            {
                if (g.Held || g.Kw <= 0f) continue; bool known = false; foreach (var h in heaps) known |= FlatM(h.at, g.At) < 2f; if (known) continue; float kw = 0f; var mid = Vector3.zero;
                foreach (var q in Wood.W.Groups) if (!q.Held && FlatM(q.At, g.At) < 2f) { kw += q.Kw; mid += q.At * q.Kw; } float m = FlatM(g.At, me); if (mate) m = Mathf.Min(m, FlatM(g.At, mate.position)); if (kw > 0.5f && m <= S.drawReachM) heaps.Add((mid / kw, kw, m));
            }
            Vector3 near = Vector3.zero, felt = near; float bm = 1e9f, bp = 0f; heaps.Sort((x, y) => x.m.CompareTo(y.m)); var sb = new System.Text.StringBuilder();
            foreach (var h in heaps) { float p = h.kw / Mathf.Pow(Mathf.Max(S.firePullNearM, h.m), 2f); if (h.m < bm) { bm = h.m; near = h.at; } if (p > bp) { bp = p; felt = h.at; } sb.Append($" {h.kw:0.0} kW {h.m:0} m ({p * 1000f:0.0});"); }
            return (near, felt, sb.ToString());
        }

        static IEnumerator PullCase(CrashWatchPatrol pat, string name, bool on, Vector3 at, Vector3 his, Vector3 old, Vector3 w, int part, Transform mate)
        {
            string nm = $"{name}, switch {(on ? "ON" : "OFF")}"; var far = name == "alone" ? new WoodPiece[0] : FireOf(old, 1); WoodPiece[] mine = null, big = null; var c = O.DaySettings.clock; var bigAt = Vector3.zero;
            void Fed() { Keep(); Feed(far); if (mine != null) Feed(mine); if (big != null) Feed(big); }
            IEnumerator For(float s) { float t = Time.time; while (Time.time - t < s) { Fed(); yield return null; } }
            IEnumerator Burn(Vector3 p, float kw) { float t = Time.time; while (Time.time - t < 30f && FireKw(p) <= kw) { Fed(); yield return null; } }
            TakeOut(pat); Inside2(pat, "dueT", -1f); Inside2(pat, "ownPendN", 0); O.Clock.Set(DayClock.DayS(c) * 0.5f); if (far.Length > 0) yield return Burn(old, 0.6f);
            if (name == "bigfar") { bigAt = old + (at - old).normalized * 14f; bigAt.y = CrashWatchRig.I.GroundY(bigAt.x, bigAt.z); big = FireOf(bigAt, 9); mine = FireOf(his, 3); }
            if (name == "bignear") { bigAt = at - w * 22f; bigAt.y = CrashWatchRig.I.GroundY(bigAt.x, bigAt.z); big = FireOf(bigAt, 12); mine = FireOf(his, 1); }
            if (name == "equal") { his = at - w * 20f; his.y = CrashWatchRig.I.GroundY(his.x, his.z); bigAt = at + Quaternion.Euler(0f, 90f, 0f) * w * 30f; bigAt.y = CrashWatchRig.I.GroundY(bigAt.x, bigAt.z); mine = FireOf(his, 3); big = FireOf(bigAt, 3); }
            if (name == "dies" || name == "alone" || name == "two") mine = FireOf(his, 3);
            if (mine != null) yield return Burn(his, 1f); if (big != null) yield return Burn(bigAt, 1f); yield return For(4f);
            float read = (float)Inside(pat, "burnT"); while ((float)Inside(pat, "burnT") == read) { Fed(); yield return null; } // the fires were read in this frame: the list is now one second old at most
            float tick = Time.time; if (name == "before") { mine = FireOf(his, 3); while (FireKw(his) <= 1f && Time.time - tick < 0.9f) { Fed(); yield return null; } }
            int v0 = pat.Visits, made0 = pat.Spawned; float h = CrashWatchRig.I.S.startHour + part * 12f / Mathf.Max(1, CrashWatchRig.I.S.nightVisits) + 0.05f; O.Clock.Set(DayClock.DayS(c) + Mathf.Repeat(h - 19f, 24f) / 12f * DayClock.NightS(c));
            float lag = Time.time - tick, t0 = Time.time; while (pat.Visits == v0 && Time.time - t0 < 10f) { Fed(); yield return null; }
            Inside2(pat, "dueT", Time.time + 60f); var picked = (Vector3)Inside(pat, "drawAt"); var hisWas = his;
            if (name == "wait") { mine = FireOf(his, 3); yield return Burn(his, 1f); }
            if (name == "dies" || name == "alone") { foreach (var l in mine) Wood.W.Pieces.Remove(l); mine = null; }
            yield return For(3f); Inside2(pat, "dueT", Time.time); var want = PullCount(mate); t0 = Time.time;
            while (pat.Spawned == made0 && Time.time - t0 < 60f) { want = PullCount(mate); Fed(); yield return null; }
            var to = pat.DrawnTo; bool made = pat.Spawned > made0; var start = pat.LastSpawnAt; TakeOut(pat);
            Log($"   ==   {nm}: {(name == "before" ? $"lit {lag:0.00} s after a reading, {FireKw(his):0.0} kW; " : "")}picked a place {FlatM(picked, hisWas):0} m from his fire; the patrol made {made}, sent to '{pat.DrawnBy}' {FlatM(to, hisWas):0} m from his fire, {FlatM(to, old):0} m from the old one{(big != null ? $", {FlatM(to, bigAt):0} m from the big one" : "")}; burning then, nearest first (kW, m, pull x 1000):{want.say}");
            Say(made, $"{nm}: a patrol is made"); bool mineIs = FlatM(to, hisWas) < 2f;
            if (on && name != "alone") Say(FlatM(to, want.felt) < 2f, $"{nm}: it goes to the fire felt most ({FlatM(to, want.felt):0.0} m from it)");
            switch (name)
            {
                case "before": Say(lag < 0.95f, $"{nm}: the list was older than the fire"); Say(on ? mineIs && FlatM(picked, hisWas) < 2f : !mineIs, on ? $"{nm}: his fire is picked at once" : $"{nm}: today's fault is there, his fire is passed by"); break;
                case "wait": Say(mineIs == on, on ? $"{nm}: his new fire takes over" : $"{nm}: today's fault is there, his fire is passed by"); break;
                case "dies": Say(FlatM(picked, hisWas) < 2f && mineIs != on, on ? $"{nm}: the dead fire is dropped" : $"{nm}: as today, they go where it burned"); break;
                case "bigfar": Say(mineIs, $"{nm}: his own fire wins over the big one far off"); break;
                case "bignear": Say(on ? FlatM(to, bigAt) < 2f : mineIs, on ? $"{nm}: the great fire near him wins over the weak one" : $"{nm}: as today, the nearest"); break;
                case "equal": Say(mineIs, $"{nm}: the nearer of two equal fires wins"); break;
                case "alone": Say(FlatM(picked, hisWas) < 2f && want.say == "" && pat.DrawnBy == CrashWatchPatrol.Himself.Name && FlatM(to, O.Valley.Player.transform.position) < 2f, $"{nm}: with no fire left he himself draws them, as today"); break;
                case "two": Say(mineIs && FlatM(start, mate.position) < CrashWatchRig.I.S.routeFarM * 1.15f + 3f, $"{nm}: the second player's fire draws them, and they start round that player ({FlatM(start, mate.position):0} m)"); break;
            }
            foreach (var set in new[] { far, mine, big }) if (set != null) foreach (var l in set) Wood.W.Pieces.Remove(l); yield return Kept(1);
        }
    }
}
