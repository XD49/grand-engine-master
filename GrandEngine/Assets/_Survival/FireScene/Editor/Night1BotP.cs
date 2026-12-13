using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.One;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.FireScene.EditorTools
{
    // NIGHT-1 bot P (Lead 12-13): the prepared player on the real keys (W walk, F take, Q lay / hold Q lay all, the axe swing), cold ON,
    // from the scene's own start to dawn. Plan: sticks first to save the dying fire; then fell the nearest thin snag (8 m) with the
    // starting axe, cut its pole, carry the pieces home between warm-ups (armful pieces together, the rest one by one) onto a pile by
    // the fire; then the next snag (14 m, 21 m...) while the day lasts; the night by the fire, feeding from the pile.
    // Logs: a 15 s timeline (clock, what it does, m from the fire, warmth, health, fire kW, pile kg) and one line per trip (time away,
    // lowest warmth and health, kg brought, fire kW on return). The band: prepared = no death, ends the night at warmth 20-60.
    public static partial class Fire2PlayGate
    {
        [MenuItem("Survival/NIGHT-1 bot P: the prepared player on the real keys")]
        public static void RunNight1BotP()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("FIRE2GATE: stop Play first"); return; }
            Dir = "../reports/playtest/2026-12-13_botP/";
            running = true; errors = 0; reached = missed = 0; misses.Clear(); aimFights = 0; fetches = 0; firstMiss = 0; labelLies = 0; wrongTakes = 0; results.Clear(); keys.Clear(); look = Vector2.zero; recording = false; frameN = 0; clipN = 0;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, "*.png")) System.IO.File.Delete(f);
            editSettings = InputSystem.settings;
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(NightSceneTools.ScenePath);
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution(1280, 720, "Fire2Gate 1280x720");
            jobs.Clear(); jobs.Push(BotP()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        public static void RunNight1BotPAndQuit() { RunNight1BotP(); EditorApplication.update += QuitWhenDone; }

        // the bot's state
        static NightScene pNs; static ColdBody pCb; static Vector3 pCamp, pPile; static readonly List<WoodPiece> pStock = new List<WoodPiece>();
        static string pAct = ""; static float pTlNext, pLowW = 100f, pLowH = 100f, pColdest = 100f; static int pDeaths, pDeaths0, pTrips; static float pDayS, pEndS;
        static float PileKg() { float k = 0f; pStock.RemoveAll(p => p == null || !R.W.Pieces.Contains(p) || p.Held); foreach (var p in pStock) k += ArmfulSettings.KgOf(p); return k; }
        static float CampKw() { float k = 0f; foreach (var g in R.W.Groups) if (!g.Held && Vector2.Distance(Xz(g.At), Xz(pCamp)) < 1.6f) k += g.Kw; return k; }
        static float ToCamp() => Vector2.Distance(Xz(Body.position), Xz(pCamp));
        static bool Night => O.Clock.T >= pDayS;
        static float NightMin => Night ? (O.Clock.T - pDayS) / 60f : -1f;
        // leave the fire for a job only this warm; turn back when the warmth left would not carry the body home (with a margin)
        const float LeaveAt = 90f;
        static float ReturnAt() => 18f + 2.2f * ToCamp();
        static void PTl(bool force = false)
        {
            var r = R; if (r == null || pCb == null) return;
            pLowW = Mathf.Min(pLowW, pCb.Warmth); pLowH = Mathf.Min(pLowH, pCb.Health); pColdest = Mathf.Min(pColdest, pCb.Warmth);
            if (!force && r.SceneS < pTlNext) return; pTlNext = r.SceneS + 15f;
            Log($"TL P {O.Clock.Face} | {pAct,-24} | {ToCamp(),5:0.0} m from the fire | warmth {pCb.Warmth,3:0} {pCb.Stage,-9} health {pCb.Health,3:0} | fire {CampKw(),5:1} kW | pile {PileKg(),5:0.0} kg");
        }
        // a frame of the bot's life: the timeline, a death counted
        static IEnumerator PTicks(int n)
        {
            for (int k = 0; k < n; k++)
            {
                PTl();
                if (pCb.Dying)
                {
                    keys.Clear(); string was = pAct; pAct = "DYING"; PTl(true); while (pCb.Dying) yield return Ticks(1);
                    pDeaths++; pAct = "woke"; PTl(true); Log($"BOT P | died at {O.Clock.Face} (night min {NightMin:0.0}) while '{was}'"); pAct = was;
                }
                yield return Ticks(1);
            }
        }
        static bool PGiveUp => pDeaths >= 3 || O.Clock.T >= pEndS;

        static IEnumerator BotP()
        {
            float give = Time.realtimeSinceStartup + 120f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (ns = R.GetComponent<NightScene>()) == null || !ns.Done || ns.Fall == null)) yield return null;
            if (ns == null || !ns.Done) { Log("STUCK Survival_Night1 not ready"); yield break; }
            var r = R; var axe = r.GetComponent<WoodAxe>(); SetupKeys(); Time.captureDeltaTime = 1f / 30f;
            if (!grab) { grab = r.gameObject.AddComponent<WoodGateGrabber>(); grab.OnEnd = EndOfFrame; }
            pNs = ns; pCb = r.GetComponent<ColdBody>(); pCb.Hold = false; pStock.Clear(); pDeaths = 0; pTrips = 0; pColdest = 100f; pTlNext = 0f;
            var ds = O.DaySettings.clock; pDayS = DayClock.DayS(ds); pEndS = pDayS + DayClock.NightS(ds);
            pCamp = ns.Camp; var side = Vector3.Cross(Vector3.up, ns.Upwind).normalized;
            pPile = pCamp - side * 1.8f; pPile.y = O.Valley.Ground.SurfaceHeight(pPile.x, pPile.z);
            yield return Ticks(10);
            pAct = "start"; PTl(true);
            Log($"BOT P | start {O.Clock.Face}, camp fire {CampKw():0.0} kW, warmth {pCb.Warmth:0}, matches {r.Matches}; snags {ns.Snags.Count}; dusk at clock {pDayS / 60f:0.0} min, dawn {pEndS / 60f:0.0} min");

            // 1) sticks first: the dying fire
            yield return Trip("sticks for the dying fire", GatherSmall(ns, 6), true);

            // 2) the snags, nearest first, while the day lasts
            var snags = new List<WoodAxe.Standing>(); foreach (var t in ns.Snags) if (t != null && axe.Trees.Contains(t)) snags.Add(t);
            snags.Sort((a, b) => Vector2.Distance(Xz(a.At), Xz(pCamp)).CompareTo(Vector2.Distance(Xz(b.At), Xz(pCamp))));
            foreach (var snag in snags)
            {
                if (PGiveUp || Night) break;
                // the night needs about this much (Lead: the 14 m one only if the night needs it): stop when the pile holds it
                if (PileKg() >= NightNeedKg()) { Log($"BOT P | pile {PileKg():0.0} kg >= the night's need {NightNeedKg():0.0} kg: no more snags"); break; }
                yield return Snag(axe, snag);
            }

            // 3) by the fire until dawn: warm, feed from the pile
            while (!PGiveUp)
            {
                if (!Night && PileKg() < NightNeedKg()) { yield return Trip("deadfall for the pile", GatherSmall(ns, 8), false); continue; }
                yield return AtFire(Night ? 999f : 100f, 20f);
            }
            keys.Clear();
            float wDawn = pCb.Warmth, hDawn = pCb.Health; bool fireLeft = CampKw() > 0.05f; bool nightCame = O.Clock.T >= pDayS;
            pAct = "end"; PTl(true);
            Log($"BOT P | {(nightCame ? "dawn" : "stopped")} {O.Clock.Face}: warmth {wDawn:0}, health {hDawn:0}, fire {(fireLeft ? "still going" : "out")}, pile left {PileKg():0.0} kg; trips {pTrips}; deaths {pDeaths}; coldest warmth over the run {pColdest:0}");
            bool inBand = nightCame && pDeaths == 0 && wDawn >= 20f && wDawn <= 60f;
            Check("bot P reached dawn", nightCame && O.Clock.T >= pEndS);
            Check("bot P lived through the night (no death)", nightCame && pDeaths == 0);
            Log($"BOT P | band (prepared: ends the night at warmth 20-60, no death): {(nightCame ? $"warmth {wDawn:0}, deaths {pDeaths}" : "the night never came")} -> {(inBand ? "IN BAND" : "OUT OF BAND")}");
        }

        // what the night burns, kg: night length times a small steady fire (~4 kW = ~0.9 kg per scene minute of dry wood at 16 MJ/kg)
        static float NightNeedKg() => (pEndS - pDayS) / 60f * 0.9f;

        // a trip: away from the fire and back; the per-trip line
        static IEnumerator Trip(string what, IEnumerator job, bool feedOnReturn)
        {
            if (pCb.Warmth < LeaveAt && !Night) yield return AtFire(LeaveAt, 0f);
            if (PGiveUp) yield break;
            pTrips++; float t0s = R.SceneS; pLowW = pCb.Warmth; pLowH = pCb.Health; float kg0 = PileKg(); int d0 = pDeaths;
            pAct = $"trip {pTrips}: {what}"; PTl(true);
            yield return job;
            float carried = HandsKg(R);
            yield return Home(feedOnReturn);
            Log($"TRIP P {pTrips} ({what}): away {R.SceneS - t0s:0} s; lowest warmth {pLowW:0}, health {pLowH:0}; brought {carried:0.0} kg (pile {kg0:0.0} -> {PileKg():0.0} kg){(feedOnReturn ? ", onto the fire" : "")}; fire {CampKw():0.0} kW on return{(pDeaths > d0 ? $"; DIED {pDeaths - d0}x" : "")}");
        }
        // back to the fire; the hands onto the fire (hold Q aimed at it) or onto the pile
        static IEnumerator Home(bool onFire)
        {
            var r = R; pAct = "walking home";
            yield return Walk(StandAt(r, onFire ? FireMid(r, pCamp) : pPile, 1.0f), 0.4f, 60f);
            if (r.Hands.Count == 0) yield break;
            var at = onFire ? FireMid(r, pCamp) : pPile; var had = new List<WoodPiece>(r.Hands);
            yield return AimAt(at, 1.0f);
            keys.Add(Key.Q); yield return PTicks(Mathf.CeilToInt(ArmfulSettings.Live.allHoldS * 30f) + 6); keys.Remove(Key.Q); yield return PTicks(20);
            for (int guard = 0; guard < 8 && r.Hands.Count > 0; guard++) { yield return AimAt(at, 0.5f); yield return Tap(Key.Q); }
            if (!onFire) foreach (var p in had) if (!p.Held && !pStock.Contains(p)) pStock.Add(p);
        }
        // by the fire: warm to 'till' (or for 'secs' of scene time), feeding from the pile when the fire is low
        static IEnumerator AtFire(float till, float secs)
        {
            var r = R; float end = r.SceneS + secs;
            if (ToCamp() > 2.2f) { pAct = "walking to the fire"; yield return Walk(StandAt(r, FireMid(r, pCamp), 1.0f), 0.5f, 60f); }
            pAct = Night ? "night by the fire" : "warming";
            while (!PGiveUp && (pCb.Warmth < till || r.SceneS < end))
            {
                float kw = CampKw();
                if (kw < 4f && pStock.Count > 0) { yield return Feed(); continue; }
                if (kw <= 0.05f && pStock.Count == 0 && !Night) break; // the fire out, nothing piled: go get wood
                AimStep(FireMid(r, pCamp), 2f); yield return PTicks(1);
                if (secs <= 0f && pCb.Warmth >= till) break;
            }
        }
        // one piece from the pile onto the fire: F at the pile, Q at the fire
        static IEnumerator Feed()
        {
            var r = R; pAct = "feeding"; PileKg(); if (pStock.Count == 0) yield break;
            var p = pStock[0]; foreach (var q in pStock) if (ArmfulSettings.KgOf(q) < ArmfulSettings.KgOf(p)) p = q; // the smallest first (it catches)
            pStock.Remove(p);
            yield return FetchPiece(p); if (!p.Held) yield break;
            yield return Walk(StandAt(r, FireMid(r, pCamp), 1.0f), 0.4f, 20f); yield return AimAt(FireMid(r, pCamp), 0.8f);
            int f0 = r.Fed; yield return Tap(Key.Q); yield return PTicks(10);
            if (r.Hands.Count > 0) { keys.Add(Key.Q); yield return PTicks(Mathf.CeilToInt(ArmfulSettings.Live.allHoldS * 30f) + 6); keys.Remove(Key.Q); }
            Log($"FEED P {O.Clock.Face}: {p.Kind} {ArmfulSettings.KgOf(p):0.0} kg on the fire (fed {r.Fed - f0}); fire {CampKw():0.0} kW, pile {PileKg():0.0} kg");
        }
        // an armful of the nearest twigs and sticks (by F), back before the cold says so
        static IEnumerator GatherSmall(NightScene ns, int max)
        {
            var r = R; var skip = new HashSet<WoodPiece>();
            for (int n = 0; n < max && !PGiveUp; n++)
            {
                if (pCb.Warmth < ReturnAt()) { Log($"BOT P | turned back at warmth {pCb.Warmth:0}, {ToCamp():0.0} m out"); yield break; }
                WoodPiece p = null; float bd = 45f;
                foreach (var kind in new[] { "stick", "twig", "branch" }) { var q = NearestLying(ns, kind, Body.position, skip); if (q != null && ArmfulSettings.Live.CostOf(q) > 0 && Vector2.Distance(Xz(q.Mid), Xz(Body.position)) < bd) { bd = Vector2.Distance(Xz(q.Mid), Xz(Body.position)); p = q; } }
                if (p == null) yield break;
                if (r.ArmLoad + ArmfulSettings.Live.CostOf(p) > ArmfulSettings.Live.budget) yield break;
                skip.Add(p); int h = r.Hands.Count; pAct = $"gathering ({r.Hands.Count} in the arms)"; yield return FetchPiece(p); yield return PTicks(1);
            }
        }
        // a snag: walk out, fell it, cut the pole, carry every piece home; warm-ups between
        static IEnumerator Snag(WoodAxe axe, WoodAxe.Standing snag)
        {
            var r = R; float dist = Vector2.Distance(Xz(snag.At), Xz(pCamp));
            Log($"BOT P | snag {dist:0.0} m out: butt {snag.ButtCm:0} cm, {snag.H:0.0} m, {snag.Need} swings to fell");
            int maxId = 0; foreach (var p in r.W.Pieces) maxId = Mathf.Max(maxId, p.Id);
            // fell (it may take more than one trip)
            int felled0 = axe.Felled; int swingsAll = 0;
            for (int tries = 0; tries < 6 && axe.Felled == felled0 && !PGiveUp && !Night; tries++)
                yield return Trip($"fell the {dist:0} m snag", Chop(axe, snag, null, () => axe.Felled > felled0, n => swingsAll += n), false);
            if (axe.Felled == felled0) { Log($"BOT P | the {dist:0} m snag did not fall ({swingsAll} swings)"); yield break; }
            var pole = axe.LastStem; Log($"BOT P | felled in {swingsAll} swings; pole {(pole != null ? $"{pole.Len:0.0} m, {pole.Kg:0.0} kg" : "none")}");
            // cut the pole into lengths (it may take more than one trip)
            for (int tries = 0; tries < 6 && pole != null && !PGiveUp && !Night; tries++)
            {
                bool more = PoleLeft(axe, pole); if (!more) break;
                int cuts = 0; yield return Trip($"cut the {dist:0} m snag's pole", Chop(axe, null, pole, () => !PoleLeft(axe, pole), n => cuts += n), false);
            }
            // carry everything it gave home: armfuls first, then the pieces that go alone
            for (int tries = 0; tries < 14 && !PGiveUp && !Night; tries++)
            {
                var left = new List<WoodPiece>(); foreach (var p in r.W.Pieces) if (p.Id > maxId && !p.Held && !p.AnyHot && Vector2.Distance(Xz(p.Mid), Xz(snag.At)) < 9f && p.Kg <= r.handsMaxKg) left.Add(p);
                if (left.Count == 0) break;
                yield return Trip($"carry from the {dist:0} m snag ({left.Count} pieces there)", CarryFrom(left), false);
            }
        }
        static bool PoleLeft(WoodAxe axe, WoodPiece pole)
        {
            if (pole == null || !R.W.Pieces.Contains(pole)) return false;
            var st = axe.Stems.TryGetValue(pole.Id, out var s) ? s : new Stem { ButtCm = pole.Cm, TopCm = pole.Cm, Len = pole.Len };
            return WoodCut.NextCutM(axe.Cut, st) >= 0f;
        }
        // swing the axe at the standing snag or at the lying pole until done, the cold says go home, or the budget is spent
        static IEnumerator Chop(WoodAxe axe, WoodAxe.Standing tree, WoodPiece pole, System.Func<bool> done, System.Action<int> took)
        {
            var target = tree != null ? tree.At : pole.Mid;
            pAct = tree != null ? "walking to the snag" : "walking to the pole";
            var stand = tree != null ? target + (Body.position - target).normalized * 1.1f : pole.Mid + Vector3.Cross(Vector3.up, pole.B - pole.A).normalized * 1.0f;
            yield return Walk(stand, 0.3f, 60f);
            pAct = tree != null ? "felling" : "cutting";
            var d = O.Dig; d.UseInput = false; d.SelectTool(Dig2Tool.Axe); int s0 = d.Swings;
            if (tree != null) axe.GateTree = tree; else axe.GateTarget = pole;
            while (!done() && d.Swings - s0 < 30 && !PGiveUp && pCb.Warmth >= ReturnAt())
            {
                var aim = tree != null ? tree.At + Vector3.up * 0.4f : (axe.GateTarget != null ? axe.GateTarget.A + (axe.GateTarget.B - axe.GateTarget.A).normalized * 0.35f : pole.Mid);
                d.HasAimOverride = true; d.AimOverride = aim; d.Hold = true; yield return PTicks(1);
            }
            d.Hold = false; yield return PTicks(20); d.HasAimOverride = false; d.UseInput = true; axe.GateTree = null; axe.GateTarget = null;
            took(d.Swings - s0);
            if (!done()) Log($"BOT P | {pAct} stopped at warmth {pCb.Warmth:0} ({d.Swings - s0} swings this trip)");
        }
        // one load: the armful pieces (F, F, ...) or, with none left, one piece that goes alone
        static IEnumerator CarryFrom(List<WoodPiece> left)
        {
            var r = R; left.Sort((a, b) => Vector2.Distance(Xz(a.Mid), Xz(Body.position)).CompareTo(Vector2.Distance(Xz(b.Mid), Xz(Body.position))));
            var arm = left.FindAll(p => ArmfulSettings.Live.CostOf(p) > 0);
            if (arm.Count > 0)
            {
                foreach (var p in arm)
                {
                    if (PGiveUp || pCb.Warmth < ReturnAt()) break;
                    if (r.ArmLoad + ArmfulSettings.Live.CostOf(p) > ArmfulSettings.Live.budget) break;
                    pAct = $"armful ({r.ArmLoad}/{ArmfulSettings.Live.budget})"; yield return FetchPiece(p);
                }
                yield break;
            }
            var one = left[0]; pAct = $"carrying a {one.Kind} alone ({ArmfulSettings.KgOf(one):0.0} kg)"; yield return FetchPiece(one);
        }
    }
}
