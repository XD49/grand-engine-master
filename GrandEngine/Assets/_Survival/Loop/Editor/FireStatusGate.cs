using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.One;
using GE.Survival.Playground;
using GE.Survival.Playground.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // FIRE-STATUS-1: the fire's words "Lasts the night" / "Will not last the night", in Survival_Playground with the world's rigs.
    //   wood at dusk says no; a second feeding says yes behind good walls; a gap opened says no again; the count against the real burn.
    // Set by the gate, not by the player: the clock, the wind, the logs laid on the fire, the walls (boxes in the game's own wind list,
    // as a built wall piece puts them there; not built pieces).
    //   Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.FireStatusGate -logFile <log>   (WINDOWED)
    public static partial class LoopTools
    {
        public static void FireStatusGate() => GateGo(FireStatusRun(), PlaygroundTools.ScenePath, () => { GateInput.StopToTurn = true; PlaygroundTools.MakeScene(); });

        // The fire's words are test text now: off by default, behind F12 (Coder 3, FireScene/WoodFireLast.cs, e8fe272f2), until FIRE-STATUS-1 passes the
        // Checker. This gate reads those words, so it switches the test text on for its run and puts the switch back when it ends.
        static bool fsTests0;
        static void FsDone() { GE.Survival.Core.OldHud.ShowTests = fsTests0; Debug.Log($"LOOPC the test text switch is back to {fsTests0}"); Done(); }
        static IEnumerator FireStatusRun()
        {
            fsTests0 = GE.Survival.Core.OldHud.ShowTests; GE.Survival.Core.OldHud.ShowTests = true; Debug.Log($"LOOPC the test text switched on for this gate (it was {fsTests0})");
            float t = Time.time; PlaygroundWorld pw = null; PlaygroundHost host = null;
            while ((W == null || !W.Ready || K == null || I == null || I.Inv == null || L == null || (pw = Object.FindAnyObjectByType<PlaygroundWorld>()) == null || !pw.Started || pw.Relaid < 3
                || (host = Object.FindAnyObjectByType<PlaygroundHost>()) == null || !host.Ready) && Time.time - t < 120f) yield return null;
            if (pw == null || !pw.Started || host == null) { Check(false, "the playground with the world's rigs did not come up"); FsDone(); yield break; }
            var rig = W; var o = O; var ls = L.settings; var pl = o.Valley.Player.transform; var g = o.Valley.Ground; var sn = o.Snow; var clock = o.Clock; var cam = o.Valley.Camera;
            Time.captureFramerate = 30;
            yield return Seconds(2f);
            GateInput.Begin(); yield return null; yield return null;
            yield return GateInput.Click(); yield return null;
            Vector3 On(Vector3 p) => new Vector3(p.x, g.SurfaceHeight(p.x, p.z), p.z);
            float night = DayClock.NightS(clock.S), day = DayClock.DayS(clock.S);
            var S = rig.Last;
            Debug.Log($"LOOPC FIRE-STATUS settings: day {day / 60f:0} min, night {night / 60f:0} min; wind eats x(1 + {rig.Fire.windEatPerMs:0.00} per m/s); wood lasts x{rig.Fire.fuelLastsMul:0.0}; burn speed x{rig.Fire.burnSpeed:0.0}; close {S.lookM} m, looking {S.lookDeg} deg, out when no flame for {S.flameGoneS} s, yes from {S.yesPastS} s past dawn, a count takes at most {S.countMs} ms of a frame");

            // The Playground holds the day at noon and has no wind rule. The gate lets the clock go and adds the camp's own wind rule
            // (Camp/WindShelter, as CampRig adds it in the world: the wind eats the wood, the wood reads the walls).
            pw.Held = false;
            var wsT = System.Type.GetType("GE.Survival.Camp.WindShelter, GE.Survival.Camp"); var campSet = UnityEditor.AssetDatabase.LoadAssetAtPath<ScriptableObject>("Assets/_Survival/Camp/Settings/CampSettings.asset");
            if (wsT == null || !campSet) { Check(false, "the camp's wind rule (Camp/WindShelter) or its settings were not found"); FsDone(); yield break; }
            var ws = rig.GetComponent(wsT) ?? rig.gameObject.AddComponent(wsT); wsT.GetField("settings").SetValue(ws, campSet);
            const float windWant = 6f; // the night's wind in the world (NightSettings.nightWindMs)
            // the wind held by the gate: a weather kind the night scene does not drive keeps the wind it is given
            void HoldWind(float ms)
            {
                var ns = rig.GetComponent<GE.Survival.FireScene.NightScene>(); var kind = GE.Survival.Snow.WeatherKind.Calm;
                if (ns && (ns.settings.mild.kind == kind || ns.settings.duskKind == kind || ns.settings.nightKind == kind)) kind = GE.Survival.Snow.WeatherKind.Clear;
                sn.SetWeatherNow(kind); sn.Weather.WindAdd = ms - sn.Settings.weather.Get(kind).windMs; sn.Weather.FallSet = 0f; rig.LastWindReset();
            }
            yield return Seconds(1.5f);
            var up = new Vector3(-sn.WindToward.x, 0f, -sn.WindToward.y).normalized; var across = Vector3.Cross(Vector3.up, up);

            // the fire: the yard's kindling pile, lit by a match (real keys), then two logs laid on it by the gate
            var lay = pw.KindlingPile; lay.y = g.SurfaceHeight(lay.x, lay.z);
            var tinder = rig.W.Pieces.Where(p => p.Kind == "twig" && !p.Held && Flat(p.Mid - lay).magnitude < 1.5f).OrderBy(p => Flat(p.Mid - lay).magnitude).ToList();
            var stand = On(lay - up * 0.2f + across * 2.4f);
            yield return Walk(stand, 0.35f, 90f);
            bool lit = false; int tries = 0;
            for (; tries < 6 && !lit && tinder.Count > 0; tries++)
            {
                var tw = tinder[tries % tinder.Count]; var at = Vector3.Lerp(tw.A, tw.B, tries < tinder.Count ? 0.5f : 0.3f);
                yield return Walk(Stop(at, 1.3f), 0.3f, 30f);
                yield return Aim(at, 0.5f); yield return Seconds(0.4f); yield return Aim(at, 0.5f); yield return Frames(3);
                yield return GateInput.Tap(Key.C); float t1 = Time.time;
                while (Time.time - t1 < 4f && !lit) { lit = rig.W.Pieces.Any(p => p.AnyHot && Flat(p.Mid - lay).magnitude < 1.5f); yield return null; }
            }
            Check(lit, $"0: the kindling pile lit with a match ({tries} tries), by day, open wind {sn.Weather.WindMs:0.0} m/s");
            if (!lit) { FsDone(); yield break; }
            var logs = new List<WoodPiece>();
            void Feed(int n, string why, int sticks = 0, float cm = 0f)
            {
                for (int i = 0; i < sticks; i++)
                {
                    var at = lay + across * ((i % 3 - 1) * 0.1f) + Vector3.up * (0.12f + 0.03f * (i / 3)); var dir = (up * (i % 2 == 0 ? 1f : -1f) + across * ((i % 3 - 1) * 0.5f)).normalized;
                    var p = rig.W.MakeOf("stick", ls.stickCm, ls.stickLenM, rig.startWet, at - dir * (ls.stickLenM * 0.5f), at + dir * (ls.stickLenM * 0.5f)); rig.W.Pieces.Add(p); rig.PlaceAt(p, at, dir);
                }
                if (cm <= 0f) cm = ls.logMinCm + 2f;
                for (int i = 0; i < n; i++)
                {
                    var at = lay + across * (i == 0 ? -0.12f : 0.12f) + Vector3.up * 0.25f; var dir = (up + across * (i == 0 ? 0.25f : -0.25f)).normalized;
                    var p = rig.W.MakeOf(WoodFire.KindOf(cm), cm, ls.logLenM, rig.startWet, at - dir * (ls.logLenM * 0.5f), at + dir * (ls.logLenM * 0.5f)); rig.W.Pieces.Add(p); rig.PlaceAt(p, at, dir); logs.Add(p);
                }
                Debug.Log($"LOOPC FIRE-STATUS fed by the gate ({why}): {(sticks > 0 ? $"{sticks} sticks of {ls.stickCm:0.0} cm and " : "")}{n} logs of {cm:0} cm, {ls.logLenM:0.0} m, laid on the fire");
            }
            WoodGroup Fire() { WoodGroup b = null; foreach (var q in rig.W.Groups) if (!q.Held && Flat(q.At - lay).magnitude < 2f && (b == null || q.Kw > b.Kw)) b = q; return b; }
            int Hot(IEnumerable<WoodPiece> ps) => ps.Count(p => p.AnyHot);
            // two counts done since now: the second began after whatever the gate just changed
            IEnumerator Counted() { int c = rig.LastCounts; float t = Time.time; while ((rig.LastCounts < c + 2 || rig.LastBusy) && Time.time - t < 30f) yield return null; }
            IEnumerator LookAtFire() { var f = Fire(); var at = f != null ? f.At + Vector3.up * 0.15f : lay + Vector3.up * 0.2f; yield return Aim(at, 0.35f); yield return Frames(4); }
            IEnumerator Burn(float gameS, float scale)
            {
                int steps0 = rig.maxStepsPerFrame; rig.maxStepsPerFrame = Mathf.Max(steps0, Mathf.CeilToInt(scale / 30f / WoodFireRig.StepS) + 1);
                // the fire runs on game time, the clock on real time: the gate moves the clock by the same game seconds
                bool ran = !clock.Paused; clock.Paused = true; float c0 = Time.time; Time.timeScale = scale; while (Time.time - c0 < gameS) { Warm(); yield return null; } Time.timeScale = 1f; rig.maxStepsPerFrame = steps0;
                if (ran) { clock.Jump(Time.time - c0); clock.Paused = false; } yield return Frames(3);
            }
            // the count with no cap, for the gate's own lines: at this wind at the fire, min
            float Full(float windAtFire) { var f = Fire(); return f != null ? rig.LastFor(f, windAtFire, 7200f) / 60f : 0f; }
            string Fulls() => $"the count with no cap: {Full(rig.LastWindAt(Fire())):0.0} min at the wind at the fire now ({rig.LastWindAt(Fire()):0.0} m/s); {Full(0f):0.0} min in no wind, {Full(windWant):0.0} min in the open wind of {windWant:0} m/s";
            // the Checker's send-back: what each piece in the fire is doing (kind, kg, wet share, segments in flame / ember / not lit / ash)
            string Trace() { var sb = new System.Text.StringBuilder(); foreach (var p in rig.W.Pieces) { if (p.Held || Flat(p.Mid - lay).magnitude >= 3f) continue; int b = 0, e = 0, a = 0, u = 0; foreach (var g in p.S) { if (g.S == SegState.Burning) b++; else if (g.S == SegState.Ember) e++; else if (g.S == SegState.Ash) a++; else u++; } if (a == p.S.Length) continue; sb.Append($" [{p.Name} {p.Cm:0} cm {p.Kg:0.00} kg wet {p.Wet:0.00}: flame {b} ember {e} unlit {u} ash {a}]"); } return sb.ToString(); }
            string Line() => $"holds {rig.LastLeftS / 60f:0.0} min, dawn in {rig.LastToDawnS / 60f:0.0} min, wind at the fire {rig.LastWindAtFire:0.0} m/s (shelter {(Fire() != null ? rig.LastShelterAt(Fire().At) : 0f):0.00}), fire {(Fire() != null ? Fire().Kw : 0f):0.0} kW";

            // ===== 1. he does not look: no words; he looks from close by: words; from far: none =====
            // the first feeding in the calm before dusk, as a player lays a fire: sticks on the kindling, two logs on the sticks
            Feed(2, "the first feeding, before dusk", 6);
            float tc = Time.time; while (Time.time - tc < 150f && Hot(logs) < 2) { Warm(); yield return null; }
            if (Fire() == null) { Check(false, $"1: the fire went out before the logs caught ({Time.time - tc:0} s)"); FsDone(); yield break; }
            clock.Set(day); yield return Frames(3); HoldWind(windWant); // dusk: the night begins, with the night's wind
            clock.Set(day); clock.Paused = true; yield return Seconds(1.2f); // the count is asked AT dusk
            Check(Hot(logs) >= 1 && Mathf.Abs(sn.Weather.WindMs - windWant) < 0.3f && rig.Fire.windEatPerMs > 0f, $"1: dusk ({clock.Face}), the logs caught after {Time.time - tc:0} s (burning or embers: {Hot(logs)} of 2); open wind {sn.Weather.WindMs:0.0} m/s (held by the gate at {windWant:0}), blowing toward ({sn.WindToward.x:0.0}, {sn.WindToward.y:0.0}); the wind eats the wood x(1 + {rig.Fire.windEatPerMs:0.00} per m/s)");
            yield return Walk(stand, 0.35f, 60f);
            yield return Aim(On(stand + across * 6f) + Vector3.up * 1.2f, 0.6f); yield return Frames(6);
            Check(rig.LastWords == "", $"1: he stands {Flat(pl.position - lay).magnitude:0.0} m from the fire and looks away: no words ('{rig.LastWords}')");
            yield return LookAtFire(); yield return Counted();
            string atDusk = rig.LastWords; float duskLeft = rig.LastLeftS;
            Check(atDusk == S.no, $"1: two logs at dusk, in the open, he looks at the fire: '{atDusk}' ({Line()}; {Fulls()})");
            Shot("firestatus_1_wood_at_dusk", null, null, "FIRE-STATUS-1: two logs at dusk in the open (the words are on a screen layer this picture does not draw; the gate laid the logs and holds the wind)");
            var far = On(lay + across * (S.lookM + 4f)); yield return Walk(far, 0.4f, 60f); yield return LookAtFire();
            Check(rig.LastWords == "", $"1: from {Flat(pl.position - lay).magnitude:0.0} m, looking at it: no words ('{rig.LastWords}'; close is {S.lookM} m)");
            yield return Walk(stand, 0.35f, 60f); yield return LookAtFire();

            // ===== 2. good walls: the count takes less wind =====
            var walls = new List<Collider>();
            void Wall(Vector3 mid, Vector3 facing, float len)
            {
                var w = GameObject.CreatePrimitive(PrimitiveType.Cube); w.name = "gate wall (FIRE-STATUS-1)"; w.transform.SetPositionAndRotation(On(mid) + Vector3.up * 1.1f, Quaternion.LookRotation(facing)); w.transform.localScale = new Vector3(len, 2.4f, 0.15f);
                var c = w.GetComponent<Collider>(); walls.Add(c); sn.ExtraWalls.Add(c); sn.ExtraShare[c] = 1f;
            }
            if (Fire() == null) { Check(false, "2: the fire is out at dusk: nothing to wall in"); FsDone(); yield break; }
            float openWind = rig.LastWindAt(Fire());
            Wall(lay + up * 1.6f, up, 3.6f); Wall(lay + up * 0.2f - across * 1.8f, across, 3.2f); Physics.SyncTransforms(); // upwind, and the side he does not stand on
            yield return Seconds(2.6f); yield return LookAtFire(); yield return Counted();
            float wallWind = rig.LastWindAt(Fire()), wallLeft = rig.LastLeftS; string behind = rig.LastWords;
            Check(wallWind < openWind * 0.5f && rig.LastWhy != "", $"2: two walls set upwind: the wind at the fire {openWind:0.0} -> {wallWind:0.0} m/s; it counted again ('{rig.LastWhy}'); two logs at dusk now hold {wallLeft / 60f:0.0} min (in the open {duskLeft / 60f:0.0}); the words '{behind}'");

            Check(behind == S.no, $"2: two logs at dusk behind good walls: '{behind}' (the night is {night / 60f:0} min; Systems' sum says no: one feeding is not enough; {Fulls()})");

            // ===== 3. the night runs; the second feeding behind good walls: yes =====
            clock.Paused = false;
            // the night runs in half minutes; each one: the real fire, and what the count says it still holds (no cap). He feeds again when the count says 1.5 min are left
            float burnt = 0f, full0 = rig.LastFor(Fire(), rig.LastWindAt(Fire()), 7200f);
            Debug.Log($"LOOPC FIRE-STATUS trace:  0.0 min after dusk: fire {Fire().Kw,5:0.0} kW, {rig.W.Pieces.Count(p => p.AnyHot)} pieces hot; the count: holds {full0 / 60f:0.0} min more");
            while (burnt < night)
            {
                yield return Burn(30f, 8f); burnt += 30f; var f = Fire(); float full = f != null ? rig.LastFor(f, rig.LastWindAt(f), 7200f) : 0f;
                Debug.Log($"LOOPC FIRE-STATUS trace: {burnt / 60f,4:0.0} min after dusk: fire {(f != null ? f.Kw : 0f),5:0.0} kW, {rig.W.Pieces.Count(p => p.AnyHot)} pieces hot, logs hot {Hot(logs)}; the count: holds {full / 60f:0.0} min more (from dusk {(burnt + full) / 60f:0.0}; at dusk it said {full0 / 60f:0.0})");
                if (f == null || full <= 90f || burnt >= 90f) break; // he feeds again while the first wood burns down
            }
            yield return LookAtFire(); yield return Counted();
            string before2 = rig.LastWords; float before2Left = rig.LastLeftS, before2Dawn = rig.LastToDawnS; int counts0 = rig.LastCounts;
            int logs2 = int.TryParse(System.Environment.GetEnvironmentVariable("FS_LOGS2"), out int l2) ? l2 : 2;
            float cm2 = float.TryParse(System.Environment.GetEnvironmentVariable("FS_CM2"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float c2) ? c2 : 0f;
            Feed(logs2, "the second feeding", 0, cm2);
            yield return Frames(2); string whyFed = "";
            float tf = Time.time; while (Time.time - tf < 10f && whyFed == "") { if (rig.LastWhy.StartsWith("fuel")) whyFed = rig.LastWhy; yield return null; }
            tc = Time.time; while (Time.time - tc < 60f && Hot(logs.Skip(2)) < logs2) yield return null;
            yield return Burn(45f, 8f); // the new logs burn in before the count is read (while they catch, the count moves fast)
            clock.Paused = true; yield return LookAtFire();
            { var f = Fire(); float w = rig.LastWindAt(f); var a = rig.LastWhole(f, w, 3600f, 0.1f); var b = rig.LastWhole(f, w, 3600f, 0.5f); var c = rig.LastWhole(f, w, 3600f, 1f);
              Debug.Log($"LOOPC FIRE-STATUS the count's step: 0.1 s (the fire's own) last flame {a.FlameS:0} s, heat {a.HeatS:0} s, {a.Ms:0} ms; 0.5 s: {b.FlameS:0} s, {b.HeatS:0} s, {b.Ms:0} ms; 1 s: {c.FlameS:0} s, {c.HeatS:0} s, {c.Ms:0} ms"); }
            // the hour for the gap check: the dawn must fall between what this wood holds behind the walls and what it holds in the open wind.
            // Where the night's own hour does not, the gate sets the clock (and says so)
            float cyc = GE.Survival.One.DayClock.CycleS(clock.S), lw = Full(rig.LastWindAt(Fire())) * 60f, lo = Full(windWant) * 60f, dawnNow = rig.LastDawnInS(); string hour = $"the night's own hour: dawn in {dawnNow / 60f:0.0} min";
            if (!(lo < dawnNow * 0.85f && dawnNow * 1.15f < lw))
            {
                float want = Mathf.Min(Mathf.Sqrt(Mathf.Max(1f, lw) * Mathf.Max(1f, lo)), cyc - 60f); clock.Set(Mathf.Repeat(cyc - want, cyc));
                hour = $"THE GATE SET THE CLOCK: dawn in {rig.LastDawnInS() / 60f:0.0} min (the night's own hour had it {dawnNow / 60f:0.0} min away; this wood holds {lw / 60f:0.0} min behind the walls, {lo / 60f:0.0} in the open wind)";
            }
            Debug.Log($"LOOPC FIRE-STATUS {hour}");
            Check(lw > lo, $"3: behind the walls the fed fire flames longer in the count than in the open wind (no cap: {lo / 60f:0.0} -> {lw / 60f:0.0} min)");
            float fw0 = rig.LastFor(Fire(), 0f, 3600f); var tonight0 = rig.TonightWindMs; rig.TonightWindMs = () => 0f; float a0 = rig.LastFor(Fire(), rig.LastWindAt(Fire()), 3600f); rig.TonightWindMs = tonight0;
            Check(Mathf.Abs(fw0 - a0) < 0.5f, $"3 (Systems 5a, full walls): the count takes only the wind at the fire: no wind at the fire gives {fw0:0} s whatever the open wind ({a0:0} s)");
            yield return Counted();
            string fed2 = rig.LastWords; float fed2Left = rig.LastLeftS, fed2Dawn = rig.LastToDawnS;
            Check(whyFed != "", $"3: the logs laid on: it counted again at once ('{whyFed}'; counts {counts0} -> {rig.LastCounts})");
            Check(before2 == S.no && fed2 == S.yes, $"3: {burnt / 60f:0.0} min into the night, before the second feeding '{before2}' (holds {before2Left / 60f:0.0} min, dawn in {before2Dawn / 60f:0.0}); two more logs on, behind good walls: '{fed2}' ({Line()}; {Fulls()})");
            Shot("firestatus_2_fed_again_walls", null, null, "FIRE-STATUS-1: fed a second time behind walls (the walls are the test's boxes; the gate may have set the clock, see its lines; the words are not drawn on this picture)");

            // ===== 4. a gap opened: no again; closed: yes again =====
            var gap = walls[0]; sn.ExtraWalls.Remove(gap); sn.ExtraShare.Remove(gap); gap.gameObject.SetActive(false); Physics.SyncTransforms();
            float tg = Time.time; string gapWords = fed2; while (Time.time - tg < 20f && gapWords == fed2) { gapWords = rig.LastWords; yield return null; }
            float gapS = Time.time - tg, gapLeft = rig.LastLeftS, gapWind = rig.LastWindAtFire; string gapWhy = rig.LastWhy;
            Check(gapWords == S.no, $"4: the upwind wall taken away: '{gapWords}' after {gapS:0.0} s ('{gapWhy}'; wind at the fire {wallWind:0.0} -> {gapWind:0.0} m/s; holds {fed2Left / 60f:0.0} -> {gapLeft / 60f:0.0} min, dawn in {rig.LastToDawnS / 60f:0.0}; {Fulls()})");
            Shot("firestatus_3_gap_opened", null, null, "FIRE-STATUS-1: the upwind wall gone (the walls are the test's boxes; the gate may have set the clock, see its lines; the words are not drawn on this picture)");
            gap.gameObject.SetActive(true); sn.ExtraWalls.Add(gap); sn.ExtraShare[gap] = 1f; Physics.SyncTransforms();
            tg = Time.time; string closed = gapWords; while (Time.time - tg < 20f && closed == gapWords) { closed = rig.LastWords; yield return null; }
            Check(closed == S.yes, $"4: the wall set again: '{closed}' after {Time.time - tg:0.0} s ('{rig.LastWhy}')");

            // ===== 5. tonight's wind: the one input. Behind good walls a storm changes little; the count must take the number given =====
            float sh5 = rig.LastShelterAt(Fire().At);
            rig.TonightWindMs = () => 15f; yield return Counted();
            string storm = rig.LastWords; float stormWind = rig.LastWindAtFire;
            rig.TonightWindMs = null; yield return Counted();
            Check(Mathf.Abs(stormWind - 15f * (1f - sh5)) < 0.05f && Mathf.Abs(rig.LastWindAtFire - windWant * (1f - sh5)) < 0.3f, $"5: tonight's wind given as 15 m/s: the count took {stormWind:0.00} m/s at the fire (15 x the {(1f - sh5) * 100f:0}% the walls let in), '{storm}'; given back: {rig.LastWindAtFire:0.00} m/s (the wind now, {windWant:0} m/s), '{rig.LastWords}'");
            var open15 = rig.LastWhole(Fire(), 15f, 7200f); var open6 = rig.LastWhole(Fire(), windWant, 7200f);
            Check(open15.FlameS < open6.FlameS, $"5: the same fire with no walls: flames {open6.FlameS / 60f:0.0} min at {windWant:0} m/s, {open15.FlameS / 60f:0.0} min at 15 m/s");

            // ===== 7 (only with FS_DAWN_S set; it takes the place of 6). The promise itself: a fire that says "Lasts the night" by that many seconds,
            // behind the walls, left alone until dawn: is there a flame at 07:00? (Systems SYS-COAL-2 5a; the Checker's main owed proof) =====
            if (float.TryParse(System.Environment.GetEnvironmentVariable("FS_DAWN_S"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float margin7))
            {
                float seen7At = 0f; bool Flame7() => rig.W.Pieces.Any(p => !p.Held && p.AnyBurning && Flat(p.Mid - lay).magnitude < 3f);
                // this wood holds longer than a whole night: it burns down, nobody near, until the count says less than a night is left
                float down = 0f, cyc7 = GE.Survival.One.DayClock.CycleS(clock.S); clock.Paused = false;
                while (Fire() != null && Full(rig.LastWindAt(Fire())) * 60f > night - 30f && down < 3600f) { float tb = Time.time; yield return Burn(30f, 8f); down += Time.time - tb; Debug.Log($"LOOPC   7 burning down, {down / 60f:0.0} min in: the count says {Full(rig.LastWindAt(Fire())):0.0} min, fire {Fire().Kw:0.0} kW;{Trace()}"); }
                clock.Paused = true; yield return LookAtFire(); yield return Counted();
                if (Fire() == null) { Check(false, "7: the fire went out while it burnt down to a night's worth"); FsDone(); yield break; }
                float holds7 = Full(rig.LastWindAt(Fire())) * 60f; clock.Set(Mathf.Repeat(cyc7 - Mathf.Max(30f, holds7 - margin7), cyc7)); yield return Counted(); yield return LookAtFire(); yield return Counted();
                holds7 = Full(rig.LastWindAt(Fire())) * 60f; float dawn7 = rig.LastDawnInS(); string words7 = rig.LastWords; float kw7 = Fire().Kw;
                Debug.Log($"LOOPC FIRE-STATUS 7: THE GATE SET THE CLOCK to {clock.Face}: dawn in {dawn7 / 60f:0.00} min; it let the fire burn down {down / 60f:0.0} min first; the count (no cap) says the last flame goes out in {holds7 / 60f:0.00} min, that is {holds7 - dawn7:0} s past dawn (asked {margin7:0}); {Line()}");
                Check(words7 == S.yes, $"7: the words are '{words7}' with the count {holds7 - dawn7:0} s past dawn (yes is from {S.yesPastS} s past dawn)");
                Shot("firestatus_4_lasts_left_alone", null, null, "FIRE-STATUS-1: says Lasts the night, about to be left alone until dawn (THE GATE SET THE CLOCK; the walls are the test's boxes; the words are not drawn on this picture)");
                Debug.Log($"LOOPC   7 left alone now:{Trace()}");
                // is the count's rough step (countStepS) what makes it miss? the same count at the fire's own step, once, here
                float rough7 = rig.LastWhole(Fire(), rig.LastWindAt(Fire()), 7200f).FlameS, fine7 = rig.LastWhole(Fire(), rig.LastWindAt(Fire()), 7200f, WoodFireRig.StepS).FlameS;
                Debug.Log($"LOOPC   7 the count at this moment: {rough7 / 60f:0.00} min at its own step ({S.countStepS} s), {fine7 / 60f:0.00} min at the fire's step ({WoodFireRig.StepS} s)");
                // the Checker's send-back: the time since he left is the game's own (Time.time), not 5 s a step (a step really burns about 5.17 s); and the flame is read as the clock passes dawn, the last stretch at plain speed
                clock.Paused = false; float t7 = Time.time, seen7 = 0f, c7 = 0f, kwDawn = -1f, said7 = 0f; bool flameDawn = false, dawnSeen = false; string faceDawn = "";
                while (seen7 < dawn7 + holds7 + 300f)
                {
                    float rem7 = dawn7 - seen7; if (dawnSeen || rem7 > 7f) yield return Burn(5f, 8f); else if (rem7 > 1.5f) yield return Burn(rem7 - 1f, 8f); else { while (Time.time - t7 < dawn7) { Warm(); yield return null; } }
                    seen7 = Time.time - t7; if (Flame7()) c7 = seen7;
                    if (seen7 - said7 >= 30f) { said7 = seen7; Debug.Log($"LOOPC   7 left alone {seen7 / 60f:0.00} min, clock {clock.Face}: fire {(Fire() != null ? Fire().Kw : 0f):0.0} kW;{Trace()}"); }
                    if (!dawnSeen && seen7 >= dawn7) { dawnSeen = true; seen7At = seen7; flameDawn = Flame7(); kwDawn = Fire() != null ? Fire().Kw : 0f; faceDawn = clock.Face; Shot("firestatus_5_at_dawn", null, null, "FIRE-STATUS-1: the same fire at dawn, nobody fed it (THE GATE SET THE CLOCK; the walls are the test's boxes)"); }
                    if (dawnSeen && seen7 - c7 >= S.flameGoneS) break;
                }
                Check(flameDawn, $"7: it said '{words7}' {dawn7 / 60f:0.00} min before dawn and was left alone behind the walls: at dawn (clock {faceDawn}, read {seen7At:0.00} s after he left against dawn at {dawn7:0.00} s) the fire {(flameDawn ? "has a flame" : "has NO flame")} ({kwDawn:0.0} kW; it was {kw7:0.0} kW when left); its last flame went out {c7 / 60f:0.00} min after it was left, {c7 - dawn7:0} s {(c7 >= dawn7 ? "after" : "BEFORE")} dawn; the count had said {holds7 / 60f:0.00} min, at the fire's own step {fine7 / 60f:0.00} min ({(holds7 > 0f ? Mathf.Abs(c7 - holds7) / holds7 * 100f : 100f):0}% off)");
                clock.Paused = true; Debug.Log($"LOOPC FIRE-STATUS at the end: clock {clock.Face}, fire {(Fire() != null ? Fire().Kw : 0f):0.0} kW");
                foreach (var c in walls) { sn.ExtraWalls.Remove(c); sn.ExtraShare.Remove(c); }
                FsDone(); yield break;
            }

            // ===== 6. the count against the real burn, in the wind: the gap opened again and left open =====
            sn.ExtraWalls.Remove(gap); sn.ExtraShare.Remove(gap); gap.gameObject.SetActive(false); Physics.SyncTransforms(); yield return Seconds(2.6f); yield return LookAtFire(); yield return Counted();
            float windOpen6 = rig.LastWindAt(Fire()), c1 = 0f, h1 = 0f; var sim6 = rig.LastWhole(Fire(), windOpen6, 7200f); float said = sim6.FlameS; string words6 = rig.LastWords; float dawn6 = rig.LastToDawnS; clock.Paused = false;
            float seen = 0f, t6 = Time.time; bool Flame() => rig.W.Pieces.Any(p => !p.Held && p.AnyBurning && Flat(p.Mid - lay).magnitude < 3f);
            while (seen < said * 2.5f + 120f) { yield return Burn(5f, 8f); seen = Time.time - t6; if (Flame()) c1 = seen; var f = Fire(); if (f != null && f.Kw >= S.outKw) h1 = seen; if (seen - c1 >= S.flameGoneS && seen - h1 >= S.flameGoneS) break; }
            Debug.Log($"LOOPC FIRE-STATUS by heat (the glow counts): the count said {sim6.HeatS / 60f:0.0} min, the fire's heat fell under {S.outKw} kW after {h1 / 60f:0.0} min ({(sim6.HeatS > 0f ? Mathf.Abs(h1 - sim6.HeatS) / sim6.HeatS * 100f : 100f):0}% off)");
            float off = said > 0f ? Mathf.Abs(c1 - said) / said : 1f; bool truth = c1 >= dawn6;
            Check(off <= 0.10f, $"6: the gap open, wind at the fire {windOpen6:0.0} m/s: the count (no cap) said the fire holds {said / 60f:0.0} min; left alone its last flame went out after {c1 / 60f:0.0} min ({off * 100f:0}% off, Systems' limit 10%); the last count took {rig.LastSimMs:0} ms over {rig.LastSimFrames} frames ({rig.LastSimSteps} steps)");
            Check((words6 == S.yes) == truth, $"6: the words were '{words6}' with dawn {dawn6 / 60f:0.0} min away; the fire {(truth ? "was still burning at dawn" : "was out before dawn")} ({c1 / 60f:0.0} min)");
            clock.Paused = true; yield return LookAtFire(); yield return Seconds(1f);
            Debug.Log($"LOOPC FIRE-STATUS at the end: clock {clock.Face}, the words '{rig.LastWords}', fire {(Fire() != null ? Fire().Kw : 0f):0.0} kW");
            foreach (var c in walls) { sn.ExtraWalls.Remove(c); sn.ExtraShare.Remove(c); }
            FsDone();
        }
    }
}
