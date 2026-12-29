using System.Collections;
using GE.Survival.FireScene;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // NIGHT-MATCH-1 (the Lead 12-27): the night at the fed START fire in the sleeper world. -cw38 -cwFireNight [-cwKeepBank] [-cwFireM 1.5]
    //   The sleeper world's own start (20:00). He is put 1.5 m from the start fire on the side the director stood on 24 December and stays there to dawn.
    //   FORCED: he is placed and held in place; the patrol and the search are off (-cwPatrolOn keeps both on, as in play); health is held at 100 (warmth runs free); the fire is fed by the probe
    //   (one dry log whenever it is under 30 kW, at most one per quarter game hour). A measure, not a judge.
    public static partial class CwProbe
    {
        static bool CwFireNight => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwFireNight") >= 0;
        static float LastKw;
        // -cwMostSteel: of the roofed cells of the hull part his own place lies in, with standing room and reached on foot from outside, the one with the most of 36 lines (from 3 m off, as a bite is tested) stopped by steel; the nearest to the fire of equals
        static bool MostSteel(CrashWatchRig r, out Vector3 at, out string say)
        {
            at = r.HullBodyAt; var p = CrashWatchPatrol.I; if (!p) { say = "no patrol, so no steel rule to ask: he keeps his own place"; return false; }
            int Lines(Vector3 c) { int n = 0; for (int k = 0; k < 36; k++) { var q = c + Quaternion.Euler(0f, k * 10f, 0f) * Vector3.forward * 3f; q.y = c.y; if (p.SteelBetween(q, c)) n++; } return n; }
            int best = -1, seen = 0; float bestD = 0f; foreach (var c in r.HullCells()) { if (c.part != r.HullPart || !c.tall || Flat(c.at - r.HullFireAt).magnitude < 1f) continue; seen++; int n = Lines(c.at); float d = Flat(c.at - r.HullFireAt).magnitude; if (n > best || (n == best && d < bestD)) { best = n; bestD = d; at = c.at; } }
            say = best < 0 ? "no cell fits: he keeps his own place" : $"{seen} roofed cells of {r.HullPart} asked; he is put at ({at.x:0.0}, {at.z:0.0}), {bestD:0.0} m from the hull fire, {best} of 36 lines stopped by steel; his own place has {Lines(r.HullBodyAt)}"; return best >= 0;
        }
        static IEnumerator RunFireNight()
        {
            var args = System.Environment.GetCommandLineArgs(); int ix = System.Array.IndexOf(args, "-cwFireM"); float outM = 1.5f; if (ix >= 0) float.TryParse(args[ix + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out outM);
            CrashWatchRestart.ProbeFocus = true; CrashWatchRig.ProbeWakeAtSpawn = System.Array.IndexOf(args, "-cwOldWake") >= 0; CrashWatchRig.ProbeZoneWindOff = System.Array.IndexOf(args, "-cwZoneOff") >= 0; var L = CrashWatchRestart.Lifts;
            Say($"=== NIGHT-MATCH-1 the night at the fed start fire (-cwFireNight), seed {seed}, the rock bank {(CrashWatchRig.ProbeKeepBank ? "KEPT (-cwKeepBank, as on 24 December)" : "taken out (the play branch as it is)")} ===");
            { double w0 = UnityEditor.EditorApplication.timeSinceStartup; while (L.Count < 1 && UnityEditor.EditorApplication.timeSinceStartup - w0 < 600) yield return null; }
            if (L.Count < 1 || T == null || !T.Player || N == null || W == null) { Say($"RESULT cwFireNight seed {seed}: 1 FAILED (the world did not come up)"); CrashWatchRestart.ProbeFocus = false; Done(1); yield break; }
            bool keep; float liftAt = Time.time; { bool oj = System.Array.IndexOf(args, "-cwOwnJob") >= 0; keep = oj || System.Array.IndexOf(args, "-cwPatrolOn") >= 0; CrashWatchPatrol.ProbeOff = !keep; CrashWatchPatrol.ProbeShot = oj; if (oj && CrashWatchRig.I) CrashWatchPatrol.Lay(CrashWatchRig.I);
              // the start has laid the patrol and the search by now: with the switch off, laying them again takes both away (until 30 December the switch alone was set and the patrol came all the same)
              if (!keep && CrashWatchRig.I) { CrashWatchPatrol.Lay(CrashWatchRig.I); CrashWatchSearch.Lay(CrashWatchRig.I); } } yield return Seconds(2f);
            bool windLine = System.Array.IndexOf(args, "-cwWindLine") >= 0, healthFree = System.Array.IndexOf(args, "-cwHealthFree") >= 0; if (healthFree) Say("  HEALTH FREE: his health is not held (the Lead's probe 12-28: can they bite him at his place by the hull fire)"); float lastFine = -9f, nightT = -1f; var cb = Object.FindAnyObjectByType<ColdBody>(); var sn = O.Snow; var wf = W; var r = CrashWatchRig.I; bool atHull = System.Array.IndexOf(args, "-cwAtHull") >= 0 && r && r.HullNightLaid, never = System.Array.IndexOf(args, "-cwNeverFed") >= 0; var fireAt = atHull ? r.HullFireAt : r && r.FirePoints.Count > 0 ? r.FirePoints[0] : N.Camp; var ws = GE.Survival.Camp.WindShelter.I;
            var side = Flat(new Vector3(6.6f, 0f, -129.2f) - new Vector3(7.8f, 0f, -127.6f)).normalized; var bodyAt = fireAt + side * outM; bodyAt.y = T.Gen.Height(bodyAt.x, bodyAt.z); if (atHull) { bodyAt = r.HullBodyAt; side = Flat(bodyAt - fireAt).normalized; outM = Flat(bodyAt - fireAt).magnitude; } { int fi = System.Array.IndexOf(args, "-cwAtFire"); if (fi >= 0 && fi + 1 < args.Length && r) { /* the Lead's probe 12-28: stand him 1.3 m from the named wreck fire, on the first of 8 sides where a standing man fits */ bool got = false; foreach (var f in r.FirePoints) if (r.NearFire(f, 0.5f, out string fn) && fn == args[fi + 1]) { fireAt = f; got = true; } outM = 1.3f; atHull = false; string how = "no free side found";
                for (int a8 = 0; a8 < 8 && got; a8++) { var sd = Quaternion.Euler(0f, a8 * 45f, 0f) * side; var b = fireAt + sd * outM; b.y = T.Gen.Height(b.x, b.z); if (Physics.CheckCapsule(b + Vector3.up * 0.5f, b + Vector3.up * 1.5f, 0.3f, ~0, QueryTriggerInteraction.Ignore)) continue; side = sd; bodyAt = b; how = $"side {a8 * 45} deg"; break; }
                Say($"  AT FIRE {args[fi + 1]}: {(got ? $"the fire at ({fireAt.x:0.0}, {fireAt.z:0.0}), he at ({bodyAt.x:0.0}, {bodyAt.z:0.0}), {how}" : "NO SUCH FIRE, he stays at the first fire")}"); } }
            Say($"  the wake: {(r ? (r.WokeAtHull ? r.WakeNote : "at the old wake spot (not at the hull)") : "-")}; he stood {Flat(T.Player.transform.position - bodyAt).magnitude:0.00} m from the probe's place before the probe touched him; the zone's wind rule {(CrashWatchRig.ZoneWindOn ? $"ON (the world's night wind {CrashWatchRig.WindOutMs:0.0} m/s, the starting zone's {r.S.startZoneNightWindMs:0.0} m/s, his share of the zone {r.ZoneShare:0.00})" : "off")}; the fire's heat falls by exp(-wind / {(ws ? ws.settings.wind.heatFallMs : -1f):0.0})");
            { bool pUp = CrashWatchRig.I && CrashWatchRig.I.GetComponent<CrashWatchPatrol>(), sUp = CrashWatchRig.I && CrashWatchRig.I.GetComponent<CrashWatchSearch>(); Say($"  the patrol: wanted {(keep ? "on" : "off")}, it is {(pUp ? "ON" : "OFF")}; the search is {(sUp ? "ON" : "OFF")}"); if (pUp != keep) { Say($"RESULT cwFireNight seed {seed}: 1 FAILED (the patrol is not as asked)"); CrashWatchPatrol.ProbeShot = false; CrashWatchPatrol.ProbeOff = false; CrashWatchRestart.ProbeFocus = false; CrashWatchRig.ProbeWakeAtSpawn = false; CrashWatchRig.ProbeZoneWindOff = false; Done(1); yield break; } }
            if (atHull && System.Array.IndexOf(args, "-cwMostSteel") >= 0) { if (MostSteel(r, out var ms, out string msSay)) { bodyAt = ms; side = Flat(bodyAt - fireAt).normalized; outM = Flat(bodyAt - fireAt).magnitude; } Say("  MOST STEEL: " + msSay); }
            bool slow = System.Array.IndexOf(args, "-cwSlowSpot") >= 0 && r; if (slow) { r.ProbeSlowSpot(); bodyAt = CrashWatchRig.SlowSpotAt; bodyAt.y = T.Gen.Height(bodyAt.x, bodyAt.z); never = true; }
            int pileLeft = 0; float kwStart = -1f; var pile = atHull ? new System.Collections.Generic.List<WoodPiece>(r.PileWood) : null;
            float yaw = Mathf.Atan2(-side.x, -side.z) * Mathf.Rad2Deg; if (slow) yaw = CrashWatchRig.SlowSpotYaw; var wt = new Vector3(sn.WindToward.x, 0f, sn.WindToward.y);
            Say($"  {(atHull ? "AT THE HULL FIRE" : "at the open fire")}{(never ? ", NEVER FED" : atHull ? ", fed from the pile: one pile piece laid on whenever the hull fire is under 60% of its first heat (at most one per quarter game hour)" : "")}. FORCED: he is put {outM:0.0} m from the fire at ({fireAt.x:0.0}, {fireAt.z:0.0}), at ({bodyAt.x:0.0}, {bodyAt.z:0.0}) (the side he stood on 24 December), and held there; patrol and search {(keep ? "ON" : "off")}; health held at 100, warmth free; the probe feeds one dry log when the fire is under 30 kW");
            Say($"  the wind blows toward ({wt.x:0.00}, {wt.z:0.00}); he stands {Vector3.Dot(side, wt):+0.00;-0.00} of the way downwind of the fire (+1 = straight downwind, -1 = straight upwind); the camp's bank: {(ws && ws.Bank ? $"{(ws.Bank.gameObject.activeSelf ? "STANDS" : "not standing")} at ({ws.Bank.position.x:0.0}, {ws.Bank.position.z:0.0})" : "none made")}; banks taken out {CrashWatchRig.BanksRemoved}");
            float lastFeedH = -99f, tStart = Time.realtimeSinceStartup, tBegin = Time.time, lastLine = -99f, minW = 999f, minFelt = 999f, minFeltNight = 999f, maxFeltNight = -999f; int fed = 0, moved = 0; string minWAt = "-", zeroAt = null, phase0 = ""; float zeroS = 0f; string nightAt = null;
            float nearT = 0f, nearSum = 0f, firstBiteS = -1f; int nearN = 0, nearMost = 0, nearHour = -1, nearNow = 0, nearAll = 0; string nearMostAt = "-", biteFace = "-";
            while (Time.realtimeSinceStartup - tStart < 1500f)
            {
                float hn = Mathf.Repeat(O.Clock.HourNow - 20f, 24f); if (hn > 11.2f && Time.time - tBegin > 30f) break; if (slow && CrashWatchRig.SlowSpotDone) break;
                if (Flat(T.Player.transform.position - bodyAt).magnitude > 0.3f) { O.Move.Place(bodyAt, yaw); moved++; }
                if (CwStills) StillsTick(hn);
                if (keep && CrashWatchPatrol.I && CrashWatchPatrol.I.Swarm)
                {
                    var sw2 = CrashWatchPatrol.I.Swarm; var lf2 = CrashWatchPatrol.I.Life; if (firstBiteS < 0f && lf2 && lf2.Bites > 0) { firstBiteS = Time.time - liftAt; biteFace = O.Clock.Face; Say($"  FIRST BITE at {biteFace}, {firstBiteS / 60f:0.0} real minutes after the black lifted, {(Time.time - CrashWatchPatrol.I.WokeAt) / 60f:0.0} after the patrol's own count began"); }
                    if (Time.time >= nearT)
                    {
                        nearT = Time.time + 1f; nearNow = 0; for (int k = 0; k < sw2.Count; k++) if (sw2.IsAlive(k) && Flat(sw2.Pos[k] - T.Player.transform.position).magnitude <= 2f) nearNow++;
                        int h2 = Mathf.FloorToInt(O.Clock.HourNow); if (h2 != nearHour) { if (nearN > 0) Say($"  WITHIN 2 M, the hour {nearHour:00}: {nearSum / nearN:0.0} machines on average, {nearMost} at most (looked {nearN} times)"); nearHour = h2; nearN = 0; nearSum = 0f; nearMost = 0; }
                        nearN++; nearSum += nearNow; nearMost = Mathf.Max(nearMost, nearNow); if (nearNow > nearAll) { nearAll = nearNow; nearMostAt = O.Clock.Face; }
                    }
                }
                if (!healthFree) cb.Health = 100f; else if (cb.Health <= 0f) { Say($"  HEALTH FREE: he died at {O.Clock.Face}"); break; }
                float kw = 0f; foreach (var g in wf.W.Groups) if (Flat(g.At - fireAt).magnitude < 2f) kw += g.Kw; LastKw = kw;
                if (kwStart < 0f && Time.time - tBegin > 4f) kwStart = kw;
                if (atHull && !never && kwStart > 0f && kw < 0.6f * kwStart && hn - lastFeedH > 0.25f && pile.Count > 0)
                {
                    var p = pile[0]; pile.RemoveAt(0); var tan = Vector3.Cross(Vector3.up, side); wf.PlaceAt(p, fireAt + Vector3.up * 0.12f, Quaternion.Euler(0f, fed % 2 == 0 ? 20f : -20f, 0f) * tan);
                    fed++; lastFeedH = hn; Say($"  {O.Clock.Face}  pile piece {fed} laid on the hull fire (it was at {kw:0.0} kW; {pile.Count} left in the pile)");
                }
                if (!atHull && !never && kw < 30f && hn - lastFeedH > 0.25f && Time.time - tBegin > 3f)
                {
                    float len = 0.5f; foreach (var x in WoodFire.Kinds) if (x.kind == "log") len = x.len; var at = fireAt; at.y = wf.RestY(at, at, 0f, null);
                    var p = wf.W.Make("log", 0.1f, at, at + Vector3.forward * len); wf.W.Pieces.Add(p); wf.PlaceAt(p, at + Vector3.up * 0.3f, Quaternion.Euler(0f, fed % 2 == 0 ? 90f : 0f, 0f) * Vector3.forward);
                    fed++; lastFeedH = hn; Say($"  {O.Clock.Face}  log {fed} laid on (the fire was at {kw:0.0} kW)");
                }
                if (cb.Warmth < minW) { minW = cb.Warmth; minWAt = O.Clock.Face; } if (cb.Warmth <= 0.01f) { zeroS += Time.deltaTime; if (zeroAt == null) zeroAt = O.Clock.Face; }
                minFelt = Mathf.Min(minFelt, cb.FeltNow); if (N.Phase == "night") { if (nightAt == null) nightAt = O.Clock.Face; if (Time.time - lastLine >= 0f) { minFeltNight = Mathf.Min(minFeltNight, cb.FeltNow); maxFeltNight = Mathf.Max(maxFeltNight, cb.FeltNow); } }
                bool turn = N.Phase != phase0; if (turn) phase0 = N.Phase;
                if (windLine && N.Phase != "day" && Time.time - lastFine >= 0.25f)
                {
                    lastFine = Time.time; var r2 = sn.Now; if (N.Phase == "night" && nightT < 0f) nightT = Time.time;
                    Say($"  WIND {O.Clock.Face} t {Time.time:0.00} {N.Phase} {sn.Weather.Kind}: open {sn.Weather.WindMs:0.00} m/s (added {sn.Weather.WindAdd:0.00}; the settings' night wind {N.Settings.nightWindMs:0.00}), on him {r2.WindMs:0.00}, shown {sn.ShownOpenMs:0.00}/{sn.ShownHereMs:0.00}, air {r2.AirC:0.0} (weather {sn.Weather.AirC:0.0}, shift {O.AirShiftC:0.0}), fire heat {cb.HeatNow:0.0} kept {(ws ? ws.KeepNow : -1f):0.00}, feels {cb.FeltNow:0.0}, blizzard look {GE.Survival.FireScene.LookTest.BlizzardShare:0.00}, flakes {sn.Weather.Flakes:0.00}, fall {sn.Weather.FallCmPerHour:0.0}");
                    if (nightT >= 0f && Time.time - nightT > 50f) break;
                }
                if (turn || Time.time - lastLine >= 10f)
                {
                    lastLine = Time.time; var rd = sn.Now; string sides = "";
                    foreach (var (nm, d) in new[] { ("upwind", -wt), ("downwind", wt), ("left", Vector3.Cross(Vector3.up, wt)), ("right", -Vector3.Cross(Vector3.up, wt)) }) { var q = fireAt + d * outM; q.y = T.Gen.Height(q.x, q.z); sides += $" {nm} {sn.ShelterAt(q, 1f):0.00}"; }
                    Say($"  {O.Clock.Face}  {(turn ? "PHASE " : "")}{N.Phase}, {sn.Weather.Kind}, open wind {sn.Weather.WindMs:0.0} m/s, air {rd.AirC:0.0} C | him: shelter {rd.Shelter:0.00}, wind {rd.WindMs:0.0} m/s, fire heat {cb.HeatNow:+0.0;-0.0} (kept {(ws ? ws.KeepNow : -1f):0.00}, before the wind {(ws ? ws.RawHeat(T.Player.transform.position + Vector3.up * 1.2f) : -1f):0.0}), clothes {rd.ClothesC:+0.0;-0.0}, wet {-rd.WetC:+0.0;-0.0}, feels {cb.FeltNow:0.0} C, warmth {cb.RateNow:+0.00;-0.00}/s -> {cb.Warmth:0} | fire {kw:0.0} kW, flame shelter {sn.FireShelterAt(fireAt):0.00}; body shelter {outM:0.0} m round the fire:{sides}{(keep ? $" | machines within 2 m of him: {nearNow}" : "")}");
                }
                yield return null;
            }
            if (CwStills) StillsEnd();
            if (keep && nearN > 0) Say($"  WITHIN 2 M, the hour {nearHour:00}: {nearSum / nearN:0.0} machines on average, {nearMost} at most (looked {nearN} times)");
            if (keep) Say($"  THE PATROL: first bite {(firstBiteS < 0f ? "never" : $"at {biteFace}, {firstBiteS / 60f:0.0} real minutes after the black lifted")}; the most machines within 2 m of him at once {nearAll} (at {nearMostAt})");
            Say($"RESULT cwFireNight seed {seed}, bank {(CrashWatchRig.ProbeKeepBank ? "KEPT" : "out")}, {outM:0.0} m from {(atHull ? "the hull fire" : "the open fire")}{(never ? ", never fed" : ", fed")} (first heat {kwStart:0.0} kW, at the end {LastKw:0.0} kW): the night phase began {nightAt ?? "never"}; feels-like in the night phase {minFeltNight:0.0} to {maxFeltNight:0.0} C (lowest of the whole run {minFelt:0.0}); lowest warmth {minW:0} at {minWAt}; warmth 0 from {zeroAt ?? "never"} for {zeroS:0} game s in all (health held, FORCED); logs fed {fed}; put back in place {moved} times; ended at {O.Clock.Face} (a measure: 0 FAILED)");
            { var pj = CrashWatchPatrol.I; if (pj && keep) Say($"  OWN-JOB-1: made {pj.Spawned}, visits {pj.Visits}, alive at the end {pj.PatrolAlive} (the most {pj.PatrolCap}); saw him {pj.OwnSaw}, lost him {pj.OwnLost}, heard a shot {pj.OwnHeard}, fire watches {pj.OwnWatches}, taken out far and unseen {pj.OwnRemoved}, visits held for a place {pj.OwnHeld}; the nearest a machine on a fire visit came to his place by the hull fire {(pj.OwnHullNearM < 0f ? "no visit to the hull fire" : $"{pj.OwnHullNearM:0.0} m")}; health held at 100 by the probe"); } CrashWatchPatrol.ProbeShot = false; CrashWatchRestart.ProbeFocus = false; CrashWatchPatrol.ProbeOff = false; CrashWatchRig.ProbeWakeAtSpawn = false; CrashWatchRig.ProbeZoneWindOff = false; Done(0);
        }
    }
}
