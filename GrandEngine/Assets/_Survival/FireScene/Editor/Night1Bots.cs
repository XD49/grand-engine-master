using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // NIGHT-1 gate (b): the bots play the first day and night from a fresh start (the same seed each), x4 play speed on the fixed clock.
    //  A  "prepared, stay": keeps the start fire, hauls the deadfall in by the armload and builds a pile for the night.
    //  B  "prepared, move": takes the burning stick out, walks to the forest edge, lays a new fire there (torch; the match if it fails),
    //     then hauls and piles like A, from the close stand.
    //  U  "unprepared": keeps the start fire going just in time by day, lays no pile, does not go out at night.
    // Hands work at the API (take = CanTake + into the hands, put = PlaceAt), not through the crosshair: what is measured is the cold, the
    // fire and the walking, not the aim. Every leg's done line counts reached / NOT reached and says fire lit yes/no (Lead 12-13: read the
    // log, not the exit code). Bands (plan): prepared ends the night at warmth 20-60; unprepared dies at night minute 4-8.
    public static partial class Night1Gate
    {
        [MenuItem("Survival/NIGHT-1 gate (b): the bots (A stay, B move, U unprepared)")]
        public static void RunBots()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("NIGHT1GATE: stop Play first"); return; }
            running = true; errors = 0; fails = 0; ended = null; results.Clear(); still = null;
            System.IO.Directory.CreateDirectory(Dir); StartFrames();
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(NightSceneTools.ScenePath);
            limitS = 3300; jobs.Clear(); jobs.Push(Bots()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; GateRun.Begin(); EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        public static void RunBotsAndQuit() { RunBots(); EditorApplication.update += QuitWhenDone; }

        // the timeline (Lead 12-13: why does a bot die): every 15 scene s while it plays: clock, what it does, metres to the fire,
        // warmth, stage, health, heat felt, fire kW
        static Bot tl; static string act = ""; static float tlNext;
        static void Tl(bool force = false)
        {
            var r = R; if (tl == null || r == null || (!force && r.SceneS < tlNext)) return; tlNext = r.SceneS + 15f;
            var o = O; var cb = r.GetComponent<ColdBody>(); var me = o.Valley.Player.transform.position;
            Log($"TL {tl.Name.Split(' ')[0]} {o.Clock.Face} | {act,-22} | {Flat(me - tl.Camp).magnitude,5:0.0} m from the fire | warmth {cb.Warmth,3:0} {cb.Stage,-8} health {cb.Health,3:0} | felt {cb.HeatNow,5:0.00} rate {cb.RateNow,6:0.00}/s | fire {KwAt(r, tl.Camp),4:0.0} kW | pile {Kg(tl.Stock):0.0} kg | {cb.Doing}");
        }
        sealed class Bot
        {
            public string Name; public bool Move, Pile, Unprepared;
            public Vector3 Camp; public readonly List<WoodPiece> Stock = new List<WoodPiece>(); public readonly HashSet<WoodPiece> Taken = new HashSet<WoodPiece>();
            public readonly List<string> Reached = new List<string>(), Missed = new List<string>();
            public bool Lit; public string LitBy = "-"; public int Trips, Deaths; public float HauledKg, FirstDeathNightMin = -1f, ColdestWarmth = 100f, FireOutNightMin = -1f;
            public void Goal(bool ok, string what) { (ok ? Reached : Missed).Add(what); }
        }

        static IEnumerator Bots()
        {
            float give = Time.realtimeSinceStartup + 120f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (ns = R.GetComponent<NightScene>()) == null || !ns.Done || ns.Fall == null)) yield return null;
            if (ns == null || !ns.Done) { Log("STUCK scene not ready"); yield break; }
            if (!grab) grab = R.gameObject.AddComponent<Grabber>();
            var input = Object.FindAnyObjectByType<WalkerInput>(); if (input) input.enabled = false;
            int reachedAll = 0, missedAll = 0; var lit = new List<string>();
            string only = System.Environment.GetEnvironmentVariable("NIGHT1_BOTS") ?? "ABU";
            foreach (var b in new[] { new Bot { Name = "A stay", Pile = true }, new Bot { Name = "B move", Move = true, Pile = true }, new Bot { Name = "U unprepared", Unprepared = true } })
            {
                if (only.IndexOf(b.Name[0]) < 0) continue;
                yield return Play(ns, b);
                reachedAll += b.Reached.Count; missedAll += b.Missed.Count; lit.Add($"{b.Name.Split(' ')[0]} {(b.Lit ? "yes" : "no")}");
                Log($"BOT {b.Name} done: reached {b.Reached.Count} / NOT reached {b.Missed.Count}; fire lit {(b.Lit ? "yes" : "no")} ({b.LitBy}); trips {b.Trips}, hauled {b.HauledKg:0.0} kg; deaths {b.Deaths}{(b.FirstDeathNightMin >= 0f ? $" (first at night min {b.FirstDeathNightMin:0.0})" : "")}; fire out at night min {(b.FireOutNightMin < 0f ? "-" : b.FireOutNightMin.ToString("0.0"))}; coldest warmth {b.ColdestWarmth:0}");
                Log($"BOT {b.Name} reached: {(b.Reached.Count > 0 ? string.Join("; ", b.Reached) : "-")}");
                Log($"BOT {b.Name} NOT reached: {(b.Missed.Count > 0 ? string.Join("; ", b.Missed) : "-")}");
            }
            Log($"BOTS done: reached {reachedAll} / NOT reached {missedAll}; fire lit: {string.Join(", ", lit)}");
            if (input) input.enabled = true;
        }

        static IEnumerator Play(NightScene ns, Bot b)
        {
            var o = O; var rig = R; var cb = rig.GetComponent<ColdBody>(); var w = o.Valley.Player.GetComponent<Walker>(); var ds = o.DaySettings.clock;
            var bed = ns.EmberBed; o.StartOver(); while (ns.EmberBed == bed || ns.EmberBed == null) yield return null; yield return Frames(5);
            b.Camp = ns.Camp; var up = ns.Upwind; float dayS = DayClock.DayS(ds), endS = dayS + DayClock.NightS(ds);
            Time.timeScale = 4f; int deaths0 = cb.Deaths; bool nightSeen = false; tl = b; act = "start"; tlNext = 0f; Tl(true);
            Log($"BOT {b.Name} | start {o.Clock.Face}, camp fire {KwAt(rig, b.Camp):0.0} kW, warmth {cb.Warmth:0}, matches {rig.Matches}");

            if (b.Move)
            {
                // the burning stick out, to the forest edge
                var torch = ns.Torch; bool held = torch != null && torch.AnyBurning && rig.CanTake(torch, out _);
                if (held) { torch.Held = true; rig.Hands.Add(torch); }
                b.Goal(held, "took the burning stick out");
                WoodAxe.Standing edge = null; float ed = float.MaxValue; foreach (var t in ns.Stand) { float d = Flat(t.At - b.Camp).magnitude; if (d < ed) { ed = d; edge = t; } }
                var spot = edge != null ? edge.At + Flat(b.Camp - edge.At).normalized * 3f : b.Camp + up * 38f; spot = OnGround(spot);
                yield return WalkTo(spot, 0.8f, 180f, cb);
                bool there = Flat(o.Valley.Player.transform.position - spot).magnitude < 1.5f;
                b.Goal(there, $"walked to the forest edge ({Flat(spot - ns.Camp).magnitude:0} m) with the stick{(torch != null && torch.AnyBurning ? " still flaming" : " (gone out)")}");
                // kindling from the deadfall there: the four nearest small pieces
                var kind = new List<WoodPiece>();
                for (int k = 0; k < 4; k++) { var p = Nearest(ns, b, spot, 14f, true); if (p == null) break; yield return WalkTo(p.Mid, 0.8f, 40f, cb); if (Take(rig, b, p)) kind.Add(p); }
                yield return WalkTo(spot - up * 0.9f, 0.6f, 30f, cb);
                for (int k = 0; k < kind.Count; k++) { rig.Hands.Remove(kind[k]); var dir = Quaternion.Euler(0f, 45f * k, 0f) * up; rig.PlaceAt(kind[k], spot, dir); }
                b.Goal(kind.Count >= 3, $"laid {kind.Count} pieces for a new fire");
                if (held && torch.AnyBurning) { rig.Hands.Remove(torch); rig.PlaceAt(torch, spot + Vector3.up * 0.05f, Quaternion.Euler(0f, 20f, 0f) * up); b.LitBy = "the torch"; }
                float wait = rig.SceneS + 45f; while (rig.SceneS < wait && !LitAt(rig, spot, torch)) yield return null;
                if (!LitAt(rig, spot, torch) && rig.Matches > 0 && kind.Count > 0) { rig.Matches--; rig.W.Light(kind[0], kind[0].Mid, true); b.LitBy = "the match"; wait = rig.SceneS + 45f; while (rig.SceneS < wait && !LitAt(rig, spot, torch)) yield return null; }
                b.Lit = LitAt(rig, spot, torch); if (!b.Lit) b.LitBy = "not lit";
                b.Goal(b.Lit, $"new fire at the forest edge lit (by {b.LitBy})");
                b.Camp = spot;
            }
            else { b.Lit = KwAt(rig, b.Camp) > 0.2f; b.LitBy = "the start fire"; }

            // tend: haul, pile, feed, warm up; until the night is over
            float stockGoalKg = b.Pile ? 40f : 0f, feedBelowKw = 4f;
            while (o.Clock.T < endS)
            {
                Tl();
                if (cb.Deaths - deaths0 >= 3) { Log($"BOT {b.Name} | gave up after 3 deaths at {o.Clock.Face} (the timeline above says why)"); b.Missed.Add("gave up after 3 deaths"); break; }
                bool night = o.Clock.T >= dayS; float nightMin = night ? (o.Clock.T - dayS) / 60f : -1f;
                if (night && !nightSeen) { nightSeen = true; Log($"BOT {b.Name} | dusk {o.Clock.Face}: pile {Kg(b.Stock):0.0} kg, fire {KwAt(rig, b.Camp):0.0} kW, warmth {cb.Warmth:0}, health {cb.Health:0}"); }
                b.ColdestWarmth = Mathf.Min(b.ColdestWarmth, cb.Warmth);
                if (cb.Dying) { act = "DYING"; Tl(true); while (cb.Dying) yield return null; act = "woke at the start place, walking to the camp"; Tl(true); yield return WalkTo(b.Camp - ns.Upwind * 1.2f, 0.6f, 150f, cb); b.Deaths++; if (b.FirstDeathNightMin < 0f) b.FirstDeathNightMin = night ? nightMin : -(dayS - o.Clock.T) / 60f; Log($"BOT {b.Name} | died at {o.Clock.Face} (night min {nightMin:0.0}); woke, matches {rig.Matches}"); continue; }
                float kw = KwAt(rig, b.Camp);
                // the fire gone out with wood on the pile: a match, if any left
                if (kw <= 0.05f && !LitAt(rig, b.Camp, null)) { b.Stock.RemoveAll(p => !Usable(rig, p)); if (rig.Matches > 0 && b.Stock.Count >= 3) { rig.Matches--; var fs = b.Stock[0]; b.Stock.RemoveAt(0); rig.PlaceAt(fs, b.Camp, ns.Upwind); rig.W.Light(fs, fs.Mid, true); for (int q = 0; q < 2 && b.Stock.Count > 0; q++) { yield return Feed(rig, b, 0.5f); } Log($"BOT {b.Name} | the fire was out: lit again with a match at {o.Clock.Face}"); continue; } }
                if (night && kw < 0.2f && b.FireOutNightMin < 0f) b.FireOutNightMin = nightMin;
                if (kw < feedBelowKw && b.Stock.Count > 0 && kw > 0.05f) { act = "feeding"; yield return Feed(rig, b, kw); continue; }
                bool needWood = b.Unprepared ? (b.Stock.Count == 0 && kw < feedBelowKw * 1.5f) : Kg(b.Stock) < stockGoalKg;
                bool mayGo = !night || !b.Unprepared && !b.Pile;
                if (needWood && mayGo && cb.Warmth >= 70f && kw > 0.05f) { act = $"haul trip {b.Trips + 1}"; yield return Haul(ns, rig, b, cb); continue; }
                // by the fire: warm up, wait
                act = needWood && cb.Warmth < 70f ? "warming (wants wood)" : needWood && kw <= 0.05f ? "fire out (wants wood)" : "by the fire";
                if (Flat(o.Valley.Player.transform.position - b.Camp).magnitude > 1.8f) yield return WalkTo(b.Camp - up * 1.2f, 0.5f, 60f, cb);
                yield return Frames(10);
            }
            Time.timeScale = 1f; act = "end"; Tl(true); tl = null;
            b.Deaths = cb.Deaths - deaths0;
            float warmth = cb.Warmth, health = cb.Health; bool fireLeft = KwAt(rig, b.Camp) > 0.05f;
            Log($"BOT {b.Name} | dawn {o.Clock.Face}: warmth {warmth:0}, health {health:0}, fire {(fireLeft ? "still going" : "out")}, pile left {Kg(b.Stock):0.0} kg");
            if (b.Unprepared)
            {
                bool inBand = b.FirstDeathNightMin >= 4f && b.FirstDeathNightMin <= 8f;
                b.Goal(b.Deaths > 0, "unprepared: died in the night"); Log($"BOT {b.Name} | band (dies at night min 4-8): {(b.FirstDeathNightMin < 0f ? "did not die" : $"night min {b.FirstDeathNightMin:0.0}")} -> {(inBand ? "IN BAND" : "OUT OF BAND")}");
            }
            else
            {
                bool inBand = nightSeen && b.Deaths == 0 && warmth >= 20f && warmth <= 60f;
                b.Goal(nightSeen && b.Deaths == 0, "lived through the night"); b.Goal(nightSeen && (fireLeft || b.FireOutNightMin < 0f), "fire kept all night");
                Log($"BOT {b.Name} | band (prepared: ends the night at warmth 20-60, no death): warmth {warmth:0}, deaths {b.Deaths} -> {(inBand ? "IN BAND" : "OUT OF BAND")}");
            }
        }

        static float KwAt(WoodFireRig r, Vector3 at) { float k = 0f; foreach (var g in r.W.Groups) if (!g.Held && Flat(g.At - at).magnitude < 1.6f) k += g.Kw; return k; }
        static bool LitAt(WoodFireRig r, Vector3 at, WoodPiece torch)
        {
            foreach (var p in r.W.Pieces) if (p != torch && !p.Held && Flat(p.Mid - at).magnitude < 1.2f) foreach (var g in p.S) if (g.S == SegState.Burning) return true;
            return false;
        }
        static float Kg(List<WoodPiece> l) { float k = 0f; foreach (var p in l) k += p.Kg; return k; }
        static bool Usable(WoodFireRig r, WoodPiece p) => p != null && !p.Held && !p.AnyHot && r.W.Pieces.Contains(p);
        static bool Take(WoodFireRig r, Bot b, WoodPiece p)
        {
            if (!Usable(r, p) || !r.CanTake(p, out _) || r.DragOnly(p)) return false;
            p.Held = true; r.Hands.Add(p); b.Taken.Add(p); return true;
        }
        // the nearest lying deadfall piece not taken yet (small = twigs and sticks only)
        static WoodPiece Nearest(NightScene ns, Bot b, Vector3 from, float maxM, bool small)
        {
            WoodPiece best = null; float bd = maxM;
            foreach (var t in ns.Fall.Trees) foreach (var p in t.Lying)
            {
                if (b.Taken.Contains(p) || !Usable(R, p) || (small && p.Cm > 2.5f)) continue;
                float d = Flat(p.Mid - from).magnitude; if (d < bd) { bd = d; best = p; }
            }
            return best;
        }
        // one trip: out to the nearest deadfall, an armload (to ~8 kg or 10 pieces), back; turn back early when cold
        static IEnumerator Haul(NightScene ns, WoodFireRig rig, Bot b, ColdBody cb)
        {
            b.Trips++; float kg = 0f; int n = 0; var me = O.Valley.Player.transform;
            float arm = b.Unprepared ? 3f : 8f; while (kg < arm && n < 10 && cb.Warmth > 45f && !cb.Dying)
            {
                var p = Nearest(ns, b, me.position, 70f, false);
                if (p == null)
                {
                    // nothing real near: walk to the nearest tree that still has stock so its deadfall is made real
                    Deadfall.Tree tt = null; float td = float.MaxValue; foreach (var t in ns.Fall.Trees) if (!t.Real && t.Stock > 0) { float d = Flat(t.At - me.position).magnitude; if (d < td) { td = d; tt = t; } }
                    if (tt == null || td > 80f) break; yield return WalkTo(tt.At, 3f, 120f, cb); yield return Frames(3); if (Nearest(ns, b, me.position, 70f, false) == null) break; continue;
                }
                act = $"trip {b.Trips} out {Flat(p.Mid - b.Camp).magnitude:0} m"; yield return WalkTo(p.Mid, 0.8f, 120f, cb); if (cb.Dying) break;
                if (Take(rig, b, p)) { kg += p.Kg; n++; } else b.Taken.Add(p);
            }
            act = $"trip {b.Trips} back ({kg:0.0} kg)"; if (!cb.Dying) yield return WalkTo(b.Camp - ns.Upwind * 1.2f, 0.6f, 150f, cb);
            // the pile: beside the fire, downwind side, out of its heat
            var pileAt = b.Camp + Vector3.Cross(Vector3.up, ns.Upwind) * 1.6f; int k = 0;
            foreach (var p in rig.Hands.ToArray())
            {
                if (!b.Taken.Contains(p)) continue; rig.Hands.Remove(p);
                if (cb.Dying) { rig.PlaceAt(p, me.position + Vector3.right * 0.5f * k, Vector3.forward); continue; }
                rig.PlaceAt(p, pileAt + Vector3.up * 0.1f * (k / 3), Quaternion.Euler(0f, 60f * (k % 3), 0f) * ns.Upwind); b.Stock.Add(p); b.HauledKg += p.Kg; k++;
            }
        }
        // a piece off the pile onto the fire: big when the fire is strong, small when it is weak
        static IEnumerator Feed(WoodFireRig rig, Bot b, float kw)
        {
            b.Stock.RemoveAll(p => !Usable(rig, p)); if (b.Stock.Count == 0) yield break;
            b.Stock.Sort((x, y) => x.Cm.CompareTo(y.Cm)); var pick = kw < 1.5f ? b.Stock[0] : b.Stock[b.Stock.Count - 1]; b.Stock.Remove(pick);
            rig.PlaceAt(pick, b.Camp + Vector3.up * 0.1f, Quaternion.Euler(0f, (b.Stock.Count * 53f + b.Trips * 37f) % 180f, 0f) * Vector3.forward);
            yield return Frames(20);
        }
        static IEnumerator WalkTo(Vector3 to, float within, float maxS, ColdBody cb)
        {
            var o = O; var w = o.Valley.Player.GetComponent<Walker>(); var me = o.Valley.Player.transform; var rig = R; float end = rig.SceneS + maxS;
            while (Flat(to - me.position).magnitude > within && rig.SceneS < end && !cb.Dying)
            {
                var d = Flat(to - me.position); float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; w.Yaw = yaw; w.Move = new Vector2(0f, d.magnitude < 0.6f ? 0.5f : 1f); w.Sprint = false;
                o.Valley.Camera.Yaw = yaw; Tl(); yield return null;
            }
            w.Move = Vector2.zero; yield return null;
        }
    }
}
