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
        static string pAct = ""; static float pTlNext, pLowW = 100f, pLowH = 100f, pColdest = 100f; static int pDeaths0, pTrips; static float pDayS, pEndS;
        static float PileKg() { float k = 0f; pStock.RemoveAll(p => p == null || !R.W.Pieces.Contains(p) || p.Held); foreach (var p in pStock) k += ArmfulSettings.KgOf(p); return k; }
        static float CampKw() { float k = 0f; foreach (var g in R.W.Groups) if (!g.Held && Vector2.Distance(Xz(g.At), Xz(pCamp)) < 1.6f) k += g.Kw; return k; }
        static float ToCamp() => Vector2.Distance(Xz(Body.position), Xz(pCamp));
        static bool Night => O.Clock.T >= pDayS;
        static float NightMin => Night ? (O.Clock.T - pDayS) / 60f : -1f;
        // leave the fire for a job only this warm; turn back when the warmth left would not carry the body home (with a margin)
        const float LeaveAt = 60f;
        static float ReturnAt() => 18f + 2.2f * ToCamp();
        // the lee of the fire (downwind, Lead 12-13): where a player warms, 1.5 m off
        const float LeeM = 1.5f;
        static Vector3 Lee(Vector3 fire) { var v = fire - pNs.Upwind * LeeM; v.y = Body.position.y; return v; }
        static Vector3 pCut;
        // warmth per second standing in the lee at 1.3-1.7 m, by the fire's kW: bins around 3, 5, 7, 10 kW
        static readonly float[] binLo = { 2f, 4f, 6f, 8.5f }, binHi = { 4f, 6f, 8.5f, 12f }, binMid = { 3f, 5f, 7f, 10f };
        static readonly float[] binSum = new float[4], binKw = new float[4]; static readonly int[] binN = new int[4];
        static void SampleLee()
        {
            if (Night || pCb.Dying || keys.Contains(Key.W)) return;
            var f = FireMid(R, pCamp); var d = Xz(Body.position) - Xz(f); float m = d.magnitude;
            if (m < 1.3f || m > 1.7f || Vector2.Dot(d / Mathf.Max(m, 1e-3f), -Xz(pNs.Upwind).normalized) < 0.8f) return;
            float kw = CampKw(); for (int b = 0; b < 4; b++) if (kw >= binLo[b] && kw < binHi[b]) { binSum[b] += pCb.RateNow; binKw[b] += kw; binN[b]++; }
        }
        static int pEvery;
        static void PEndOfFrame()
        {
            EndOfFrame();
            if (!pRec || !running || !Application.isPlaying || pFrameN++ % pEvery != 0) return;
            if (pAct != pLastAct) { pLastAct = pAct; Log($"FRAME P f{pClipN:000000} {O.Clock.Face} | {pAct} | warmth {pCb.Warmth:0} health {pCb.Health:0} | fire {CampKw():0.0} kW"); }
            var f = ScreenCapture.CaptureScreenshotAsTexture(); if (!f) return;
            System.IO.File.WriteAllBytes($"Logs/botP_frames/f{pClipN++:000000}.jpg", f.EncodeToJPG(80)); UnityEngine.Object.DestroyImmediate(f);
        }
        static void PTl(bool force = false)
        {
            var r = R; if (r == null || pCb == null) return;
            int half = Mathf.FloorToInt(O.Clock.HourNow * 2f);
            if (Night && half != pHalf) { pHalf = half; Log($"FIRE P {O.Clock.Face} (night min {NightMin:0.0}): fire {CampKw():0.0} kW | pile {PileKg():0.0} kg | fed so far {pFedKg:0.0} kg | warmth {pCb.Warmth:0} health {pCb.Health:0}"); }
            if (PDeaths > pDeathsLogged) { pDeathsLogged = PDeaths; Log($"BOT P | died at {O.Clock.Face} (night min {NightMin:0.0}) while '{pAct}' ({PDeaths} so far)"); }
            pLowW = Mathf.Min(pLowW, pCb.Warmth); pLowH = Mathf.Min(pLowH, pCb.Health); pColdest = Mathf.Min(pColdest, pCb.Warmth);
            if (!force && r.SceneS < pTlNext) return; pTlNext = r.SceneS + 15f;
            Log($"TL P {O.Clock.Face} | {pAct,-24} | {ToCamp(),5:0.0} m from the fire | warmth {pCb.Warmth,3:0} {pCb.Stage,-9} health {pCb.Health,3:0} | fire {CampKw(),5:0.0} kW | pile {PileKg(),5:0.0} kg");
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
                    pAct = "woke"; PTl(true); pAct = was;
                }
                yield return Ticks(1);
            }
        }
        static int PDeaths => pCb != null ? pCb.Deaths - pDeaths0 : 0;
        static int pDeathsLogged; static bool pNoMatchSaid; static WoodPiece pPole; static int pSnagMaxId; static WoodAxe.Standing pSnag; static readonly Dictionary<WoodPiece, int> pMiss = new Dictionary<WoodPiece, int>();
        static bool pNightSeen; static int pHalf = -1; static float pFedKg; static bool pRec; static int pFrameN, pClipN; static string pLastAct = "";
        static bool Dawn { get { if (O.Clock.T >= pDayS) pNightSeen = true; return O.Clock.T >= pEndS || (pNightSeen && O.Clock.T < pDayS); } }
        static bool PGiveUp => PDeaths >= 8 || Dawn;

        static IEnumerator BotP()
        {
            float give = Time.realtimeSinceStartup + 120f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (ns = R.GetComponent<NightScene>()) == null || !ns.Done || ns.Fall == null)) yield return null;
            if (ns == null || !ns.Done) { Log("STUCK Survival_Night1 not ready"); yield break; }
            var r = R; var axe = r.GetComponent<WoodAxe>(); SetupKeys(); Time.captureDeltaTime = 1f / 30f;
            if (!grab) grab = r.gameObject.AddComponent<WoodGateGrabber>();
            grab.OnEnd = PEndOfFrame; pNightSeen = false; pHalf = -1; pFedKg = 0f; pFrameN = 0; pClipN = 0; pLastAct = "";
            int.TryParse(System.Environment.GetEnvironmentVariable("BOTP_FRAMES") ?? "0", out pEvery); pRec = pEvery > 0;
            if (pRec) System.IO.Directory.CreateDirectory("Logs/botP_frames");
            pNs = ns; pCb = r.GetComponent<ColdBody>(); pCb.Hold = false; pStock.Clear(); pDeaths0 = pCb.Deaths; pDeathsLogged = 0; pNoMatchSaid = false; pPole = null; pSnag = null; pMiss.Clear(); for (int b = 0; b < 4; b++) { binSum[b] = binKw[b] = 0f; binN[b] = 0; } pTrips = 0; pColdest = 100f; pTlNext = 0f;
            var ds = O.DaySettings.clock; pDayS = DayClock.DayS(ds); pEndS = pDayS + DayClock.NightS(ds);
            pCamp = ns.Camp; var side = Vector3.Cross(Vector3.up, ns.Upwind).normalized;
            pPile = pCamp - side * 1.8f; pPile.y = O.Valley.Ground.SurfaceHeight(pPile.x, pPile.z);
            pCut = pCamp + side * 4.5f; pCut.y = O.Valley.Ground.SurfaceHeight(pCut.x, pCut.z);
            yield return Ticks(10);
            pAct = "start"; PTl(true);
            Log($"BOT P | start {O.Clock.Face}, camp fire {CampKw():0.0} kW, warmth {pCb.Warmth:0}, matches {r.Matches}; snags {ns.Snags.Count}; dusk at clock {pDayS / 60f:0.0} min, dawn {pEndS / 60f:0.0} min");

            // 1) sticks first: the dying fire
            yield return Trip("sticks for the dying fire", GatherSmall(ns, 6), true);

            // 2) the day, a player's priorities each step: relight; feed a low fire from the pile; warm up when cold; carry the cut
            // pieces home (onto a weak fire, else the pile); cut the felled pole; fell the next snag while the pile is short of the
            // night's need; else deadfall. 3) the night by the fire, feeding from the pile, relighting if it goes out.
            var snags = new List<WoodAxe.Standing>(); foreach (var t in ns.Snags) if (t != null && axe.Trees.Contains(t)) snags.Add(t);
            snags.Sort((a, b) => Vector2.Distance(Xz(a.At), Xz(pCamp)).CompareTo(Vector2.Distance(Xz(b.At), Xz(pCamp))));
            int fellTries = 0, cutTries = 0;
            while (!PGiveUp)
            {
                float kw = CampKw();
                if (kw <= 0.05f) { yield return Relight(ns); continue; }
                if (Night) { yield return AtFire(999f, 20f); continue; }
                if (kw < 3f && pStock.Count > 0) { yield return Feed(); continue; }
                Harvest(r, axe);
                var left = SnagPiecesLeft(r);
                if (kw < 3f && pCb.Warmth >= 25f)
                {
                    if (left.Count > 0) { yield return Trip($"wood for the weak fire from the snag ({left.Count} pieces there)", CarryFrom(left), true); continue; }
                    yield return Trip("deadfall for the weak fire", GatherSmall(ns, 6, true), true); continue;
                }
                if (pCb.Warmth < LeaveAt) { yield return AtFire(LeaveAt + 15f, 0f); continue; }
                if (pPole != null && PoleLeft(axe, pPole) && Vector2.Distance(Xz(pPole.Mid), Xz(pCamp)) > 4.5f && cutTries < 3)
                { cutTries++; var pl = pPole; yield return Trip($"carry the pole home whole ({ArmfulSettings.KgOf(pl):0.0} kg)", CarryPole(pl), false); continue; }
                if (pPole != null && PoleLeft(axe, pPole) && cutTries < 12) { cutTries++; int c = 0, r0 = axe.RoundsOff; var pl = pPole; yield return Trip("cut the pole by the fire (one length)", Chop(axe, null, pl, () => axe.RoundsOff > r0 || !PoleLeft(axe, pl), n => c += n), false); continue; }
                if (left.Count > 0) { yield return Trip($"carry from the snag ({left.Count} pieces there)", CarryFrom(left), kw < 6f); continue; }
                if (PileKg() >= NightNeedKg()) { yield return AtFire(100f, 20f); continue; }
                if (pSnag == null || !axe.Trees.Contains(pSnag) || fellTries >= 6)
                {
                    pSnag = null; fellTries = 0; cutTries = 0;
                    foreach (var t in snags) if (axe.Trees.Contains(t)) { pSnag = t; break; }
                    if (pSnag != null) { pSnagMaxId = 0; foreach (var q in r.W.Pieces) pSnagMaxId = Mathf.Max(pSnagMaxId, q.Id); Log($"BOT P | next snag {Vector2.Distance(Xz(pSnag.At), Xz(pCamp)):0.0} m out: butt {pSnag.ButtCm:0} cm, {pSnag.H:0.0} m, {pSnag.Need} swings to fell; pile {PileKg():0.0} of {NightNeedKg():0.0} kg"); }
                }
                if (pSnag != null)
                {
                    fellTries++; int f0 = axe.Felled, n0 = 0; var sn = pSnag;
                    yield return Trip($"fell the {Vector2.Distance(Xz(sn.At), Xz(pCamp)):0} m snag", Chop(axe, sn, null, () => axe.Felled > f0, n => n0 += n), false);
                    if (axe.Felled > f0) { pPole = axe.LastStem; snags.Remove(sn); pSnag = null; fellTries = 0; cutTries = 0; Log($"BOT P | felled; pole {(pPole != null ? $"{pPole.Len:0.0} m, {pPole.Kg:0.0} kg" : "none")}"); }
                    continue;
                }
                yield return Trip("deadfall for the pile", GatherSmall(ns, 8), kw < 6f);
            }
            keys.Clear();
            float wDawn = pCb.Warmth, hDawn = pCb.Health; bool fireLeft = CampKw() > 0.05f; bool nightCame = pNightSeen;
            pAct = "end"; PTl(true);
            var lee = new System.Text.StringBuilder("LEE P warmth per second standing in the lee of the fire at 1.3-1.7 m (day, hard-start wind):");
            for (int b = 0; b < 4; b++) lee.Append(binN[b] > 0 ? $" | {binMid[b]:0} kW (avg {binKw[b] / binN[b]:0.0}): {binSum[b] / binN[b]:+0.00;-0.00}/s over {binN[b]} frames" : $" | {binMid[b]:0} kW: no sample");
            Log(lee.ToString());
            Log($"BOT P | {(nightCame ? "dawn" : "stopped")} {O.Clock.Face}: warmth {wDawn:0}, health {hDawn:0}, fire {(fireLeft ? "still going" : "out")}, pile left {PileKg():0.0} kg; trips {pTrips}; deaths {PDeaths}; coldest warmth over the run {pColdest:0}");
            bool inBand = nightCame && PDeaths == 0 && wDawn >= 20f && wDawn <= 60f;
            Check("bot P reached dawn", nightCame && Dawn);
            Check("bot P lived through the night (no death)", nightCame && PDeaths == 0);
            Log($"BOT P | band (prepared: ends the night at warmth 20-60, no death): {(nightCame ? $"warmth {wDawn:0}, deaths {PDeaths}" : "the night never came")} -> {(inBand ? "IN BAND" : "OUT OF BAND")}");
        }

        // what the night burns, kg: night length times a small steady fire (~4 kW = ~0.9 kg per scene minute of dry wood at 16 MJ/kg)
        static float NightNeedKg() => (pEndS - pDayS) / 60f * 0.9f;

        // a trip: away from the fire and back; the per-trip line
        static IEnumerator Trip(string what, IEnumerator job, bool feedOnReturn)
        {
                        if (PGiveUp) yield break;
            pTrips++; float t0s = R.SceneS; pLowW = pCb.Warmth; pLowH = pCb.Health; float kg0 = PileKg(); int d0 = PDeaths;
            pAct = $"trip {pTrips}: {what}"; PTl(true);
            yield return job;
            float carried = HandsKg(R);
            yield return Home(feedOnReturn);
            Log($"TRIP P {pTrips} ({what}): away {R.SceneS - t0s:0} s; lowest warmth {pLowW:0}, health {pLowH:0}; brought {carried:0.0} kg (pile {kg0:0.0} -> {PileKg():0.0} kg){(feedOnReturn ? ", onto the fire" : "")}; fire {CampKw():0.0} kW on return{(PDeaths > d0 ? $"; DIED {PDeaths - d0}x" : "")}");
        }
        // back to the fire; the hands onto the fire (hold Q aimed at it) or onto the pile
        static IEnumerator Home(bool onFire)
        {
            var r = R; pAct = "walking home";
            yield return Walk(onFire ? Lee(FireMid(r, pCamp)) : StandAt(r, pPile, 1.0f), 0.4f, 60f);
            if (r.Hands.Count == 0) yield break;
            var at = onFire ? FireMid(r, pCamp) : pPile; var had = new List<WoodPiece>(r.Hands);
            yield return AimAt(at, 1.0f);
            keys.Add(Key.Q); yield return PTicks(Mathf.CeilToInt(ArmfulSettings.Live.allHoldS * 30f) + 6); keys.Remove(Key.Q); yield return PTicks(20);
            for (int guard = 0; guard < 8 && r.Hands.Count > 0; guard++) { yield return AimAt(at, 0.5f); yield return Tap(Key.Q); }
            if (!onFire) foreach (var p in had) if (!p.Held && !pStock.Contains(p) && p != pPole) pStock.Add(p);
            if (onFire) { float k = 0f; foreach (var p in had) if (!p.Held) k += ArmfulSettings.KgOf(p); pFedKg += k; Log($"FEED P {O.Clock.Face}: an armful {k:0.0} kg on the fire ({pFedKg:0.0} kg so far); fire {CampKw():0.0} kW"); }
        }
        // by the fire: warm to 'till' (or for 'secs' of scene time), feeding from the pile when the fire is low
        static IEnumerator AtFire(float till, float secs)
        {
            var r = R; float end = r.SceneS + secs;
            if (Vector2.Distance(Xz(Body.position), Xz(Lee(FireMid(r, pCamp)))) > 0.5f) { pAct = "walking to the lee of the fire"; yield return Walk(Lee(FireMid(r, pCamp)), 0.3f, 60f); }
            pAct = Night ? "night by the fire" : "warming";
            while (!PGiveUp && (pCb.Warmth < till || r.SceneS < end))
            {
                float kw = CampKw();
                if (kw < 4f && pStock.Count > 0) { yield return Feed(); continue; }
                if (kw <= 0.05f || (kw < 3f && pStock.Count == 0 && !Night && pCb.Warmth >= 25f)) break;
                AimStep(FireMid(r, pCamp), 2f); SampleLee(); yield return PTicks(1);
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
            yield return Walk(Lee(FireMid(r, pCamp)), 0.4f, 20f); yield return AimAt(FireMid(r, pCamp), 0.8f);
            int f0 = r.Fed; keys.Add(Key.Q); yield return PTicks(Mathf.CeilToInt(ArmfulSettings.Live.allHoldS * 30f) + 6); keys.Remove(Key.Q); yield return PTicks(10);
            if (r.Fed > f0) pFedKg += ArmfulSettings.KgOf(p);
            Log($"FEED P {O.Clock.Face}: {p.Kind} {ArmfulSettings.KgOf(p):0.0} kg on the fire (fed {r.Fed - f0}, {pFedKg:0.0} kg so far); fire {CampKw():0.0} kW, pile {PileKg():0.0} kg");
        }
        // an armful of the nearest twigs and sticks (by F), back before the cold says so
        static IEnumerator GatherSmall(NightScene ns, int max, bool desperate = false)
        {
            var r = R; var skip = new HashSet<WoodPiece>();
            for (int n = 0; n < max && !PGiveUp; n++)
            {
                if (pCb.Warmth < ReturnAt() && !(desperate && r.Hands.Count < 3)) { Log($"BOT P | turned back at warmth {pCb.Warmth:0}, {ToCamp():0.0} m out"); yield break; }
                WoodPiece p = null; float bd = 45f;
                foreach (var kind in new[] { "stick", "twig", "branch" }) { var q = NearestLying(ns, kind, Body.position, skip); if (q != null && ArmfulSettings.Live.CostOf(q) > 0 && Vector2.Distance(Xz(q.Mid), Xz(Body.position)) < bd) { bd = Vector2.Distance(Xz(q.Mid), Xz(Body.position)); p = q; } }
                if (p == null) yield break;
                if (r.ArmLoad + ArmfulSettings.Live.CostOf(p) > ArmfulSettings.Live.budget) yield break;
                skip.Add(p); int h = r.Hands.Count; pAct = $"gathering ({r.Hands.Count} in the arms)"; yield return FetchPiece(p); yield return PTicks(1);
            }
        }
        // the pieces the current snag's pole gave that still lie there (carried by hand)
        static List<WoodPiece> SnagPiecesLeft(WoodFireRig r)
        {
            var left = new List<WoodPiece>(); if (pPole == null && pSnagMaxId == 0) return left;
            foreach (var p in r.W.Pieces)
                if (p.Id > pSnagMaxId && !p.Held && !p.AnyHot && !pStock.Contains(p) && !r.DragOnly(p) && Vector2.Distance(Xz(p.Mid), Xz(pCamp)) > 3f && !(pMiss.TryGetValue(p, out var mc) && mc >= 2) && !(p == pPole && PoleLeft(r.GetComponent<WoodAxe>(), p)))
                    left.Add(p);
            return left;
        }
        // the fire out: kindling (twigs + sticks) laid at the camp spot by Q, the match struck by C on a twig
        static IEnumerator Relight(NightScene ns)
        {
            var r = R; int m0 = r.Matches;
            if (m0 <= 0) { if (!pNoMatchSaid) Log($"BOT P | {O.Clock.Face} the fire is out and no match left"); pNoMatchSaid = true; pAct = "fire out, no match"; yield return AtFireCold(); yield break; }
            bool twig = false; foreach (var h in r.Hands) if (h.Kind == "twig") twig = true;
            if (!twig) { pAct = "kindling to relight"; yield return GatherSmall(ns, 4, true); }
            pAct = "laying a new fire"; yield return Walk(StandAt(r, pCamp, 1.0f), 0.4f, 60f);
            var laid = new List<WoodPiece>(r.Hands);
            for (int g = 0; g < 12 && r.Hands.Count > 0; g++) { yield return AimAt(pCamp, 0.6f); yield return Tap(Key.Q); }
            WoodPiece t = laid.Find(p => p.Kind == "twig" && !p.Held) ?? laid.Find(p => !p.Held);
            if (t == null) { Log($"BOT P | {O.Clock.Face} relight: nothing laid"); yield return PTicks(30); yield break; }
            for (int a = 0; a < 3 && r.Matches == m0; a++) { yield return AimAt(t.Mid, 1.5f); yield return Tap(Key.C); }
            yield return PTicks(300);
            Log($"RELIGHT P {O.Clock.Face}: laid {laid.Count}, match {(r.Matches < m0 ? "struck" : "NOT struck")} (left {r.Matches}); fire {CampKw():0.0} kW 10 s later; warmth {pCb.Warmth:0}");
        }
        static IEnumerator AtFireCold() { pAct = "no fire"; yield return PTicks(150); }
        static float NearEnd(WoodPiece p) => Mathf.Min(Vector2.Distance(Xz(p.A), Xz(pCamp)), Vector2.Distance(Xz(p.B), Xz(pCamp)));
        static bool PoleLeft(WoodAxe axe, WoodPiece pole)
        {
            if (pole == null || !R.W.Pieces.Contains(pole) || pole.AnyHot) return false; // a burning pole can't be cut: the bot goes for other wood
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
        // the pole carried whole (it goes alone in empty arms) and laid by the camp, crosswind, to be cut there
        static IEnumerator CarryPole(WoodPiece pole)
        {
            var r = R; pAct = "taking the pole"; yield return FetchPiece(pole);
            if (!pole.Held && r.Dragged != pole) { Missed(pole); Log($"BOT P | the pole was not taken: \"{r.LastSay}\""); yield break; }
            pAct = "carrying the pole home"; yield return Walk(StandAt(r, pCut, 1.0f), 0.4f, 60f); yield return AimAt(pCut, 0.8f);
            if (r.Dragged == pole) { yield return Tap(Key.F); yield return PTicks(4); }
            for (int g = 0; g < 4 && r.Hands.Count > 0; g++) { yield return Tap(Key.Q); yield return PTicks(4); }
            // a dragged 4 m pole swings in behind: if an end lies near the fire it catches and can't be cut ("too hot to cut")
            for (int fix = 0; fix < 2 && NearEnd(pole) < 2.5f && !pole.AnyHot; fix++)
            {
                pAct = "pulling the pole back from the fire"; var end = Vector2.Distance(Xz(pole.A), Xz(pCamp)) > Vector2.Distance(Xz(pole.B), Xz(pCamp)) ? pole.A : pole.B;
                yield return Walk(end + (end - pCamp).normalized * 0.8f, 0.4f, 20f); yield return AimAt(end, 0.8f); yield return Tap(Key.F); yield return PTicks(6);
                if (r.Dragged != pole && !pole.Held) break;
                var away = Xz(end) - Xz(pCamp); var to = end + new Vector3(away.x, 0f, away.y).normalized * 2.5f; yield return Walk(to, 0.4f, 20f);
                if (r.Dragged == pole) { yield return Tap(Key.F); yield return PTicks(4); }
                for (int g = 0; g < 4 && r.Hands.Count > 0; g++) { yield return Tap(Key.Q); yield return PTicks(4); }
            }
            Log($"BOT P | {O.Clock.Face} the pole home: {Vector2.Distance(Xz(pole.Mid), Xz(pCamp)):0.0} m from the fire, its near end {Mathf.Min(Vector2.Distance(Xz(pole.A), Xz(pCamp)), Vector2.Distance(Xz(pole.B), Xz(pCamp))):0.0} m");
        }
        // the lengths cut off by the camp go on the pile
        static void Harvest(WoodFireRig r, WoodAxe axe)
        {
            if (pPole == null) return;
            foreach (var p in r.W.Pieces)
                if (p.Id > pSnagMaxId && !p.Held && !p.AnyHot && !pStock.Contains(p) && Vector2.Distance(Xz(p.Mid), Xz(pCamp)) < 5f && !(p == pPole && PoleLeft(axe, p))) pStock.Add(p);
        }
        static void Missed(WoodPiece p) { pMiss.TryGetValue(p, out var n); pMiss[p] = n + 1; if (n + 1 == 2) Log($"BOT P | gave up on a {p.Kind} ({ArmfulSettings.KgOf(p):0.0} kg): not taken twice"); }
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
                    pAct = $"armful ({r.ArmLoad}/{ArmfulSettings.Live.budget})"; yield return FetchPiece(p); if (!p.Held) Missed(p);
                }
                yield break;
            }
            var one = left[0]; pAct = $"carrying a {one.Kind} alone ({ArmfulSettings.KgOf(one):0.0} kg)"; yield return FetchPiece(one); if (!one.Held) Missed(one);
        }
    }
}
