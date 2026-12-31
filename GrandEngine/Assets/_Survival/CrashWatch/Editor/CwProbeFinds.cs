using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // WRECK-FINDS-1: every row of crash_finds.csv laid, where the rule says. Run with -cw31 -cw38 -cwFinds -cwRebuild -cwSeed N and a switch file with crash.finds_by_rule and craft.slice on.
    // With the switch off it only prints what lies, to be held against another run.
    public static partial class CwProbe
    {
        static bool CwFinds => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwFinds") >= 0;
        static IEnumerator FindsRun()
        {
            var r = CrashWatchRig.I; var S = r.S; var cb = Object.FindAnyObjectByType<ColdBody>(); var inv = Object.FindAnyObjectByType<LoopInventory>(); var se = CrashWatchSearch.I; var pat = CrashWatchPatrol.I; In5.Begin();
            IEnumerator Wait(float s) { float until = Time.time + s; while (Time.time < until) { cb.Warmth = 100f; cb.Health = 100f; In5.Tick(); yield return null; } }
            Say($"=== WRECK-FINDS-1, seed {T.Seed}, by the rule: {(CrashFinds.Active(r) ? "on" : "off")}. FORCED: kept warm and alive, set down by the far hulls ==="); { float t = Time.time; while ((se == null || !se.ExtrasLaid) && Time.time - t < 90f) yield return Wait(0.5f); } yield return Wait(3f);
            if (!CrashFinds.Active(r))
            {
                foreach (var s in se.Spots) Say($"  LIES {s.Row.name}: {s.Holds} at ({s.At.x:0.000}, {s.At.y:0.000}, {s.At.z:0.000})"); foreach (var c in pat.Cases) Say($"  LIES case {c.Name} at ({c.At.x:0.000}, {c.At.y:0.000}, {c.At.z:0.000}), turned {c.Root.eulerAngles.y:0.00}");
                Check22(CrashFinds.All.Count == 0, "switch off: the rule laid nothing"); In5.End(); yield break;
            }
            Check22(CraftSlice.On, "craft.slice is on too (the loose pieces need it)"); var home = r.HullBodyAt; float d0 = Time.time;
            Check22(CrashFinds.Done("nose") && CrashFinds.Done("sight"), "what lies at the Nose and in sight is laid without him moving");
            foreach (var near in new[] { "mid", "tail" })
            {
                var h = CrashFinds.Hull(near); Check22(h != null, $"the wreck has its {near}"); if (h == null) continue; bool before = CrashFinds.Done(near);
                if (!before) { var at = new Vector3(h.Centre.x, 0f, h.Centre.y) + Flat(home - new Vector3(h.Centre.x, 0f, h.Centre.y)).normalized * (h.Rad + 8f); at.y = r.GroundY(at.x, at.z); O.Move.Place(at, 0f); float t = Time.time; while (!CrashFinds.Done(near) && Time.time - t < 40f) yield return Wait(0.5f); }
                Check22(CrashFinds.Done(near), $"the {near}'s rows laid {(before ? "as he wakes" : "once he came near")}; it lies {Vector2.Distance(h.Centre, new Vector2(home.x, home.z)):0} m from his place");
            }
            Check22(CrashFinds.Short.Count == 0, $"no row is short{(CrashFinds.Short.Count > 0 ? ": " + string.Join(" | ", CrashFinds.Short) : "")}"); Say($"  worst part took {CrashFinds.WorstMs:0} ms in one frame");
            var rows = TableReader.Get("crash_finds"); int want = 0; foreach (var w in rows.Rows) { want += w.Whole("count"); int n = CrashFinds.All.FindAll(x => x.Row == w.Id).Count; if (n != w.Whole("count")) Check22(false, $"{w.Id}: {n} of {w.Whole("count")}"); } Check22(CrashFinds.All.Count == want, $"{CrashFinds.All.Count} things of {want}");
            // what lies in the world, counted from the world itself
            var cs = CraftSlice.I; int Asks(string what) { int n = 0; foreach (var w in rows.Rows) if (w.Text("what") == what) n += w.Whole("count"); return n; } int spots = Asks("crew_slumped") + Asks("crew_side") + Asks("locker") + Asks("kit_bag");
            Check22(se.Spots.Count == spots, $"{se.Spots.Count} places to search stand, {spots} asked: none of the typed list is left"); Check22(pat.Cases.Count == Asks("ammo_case"), $"{pat.Cases.Count} ammo cases stand, {Asks("ammo_case")} asked");
            Check22(cs.Lying(0) == Asks("metal") && cs.Lying(1) == Asks("cloth") && cs.Lying(2) == Asks("powder") && cs.Plates.Count == Asks("plate"), $"loose: metal {cs.Lying(0)}, cloth {cs.Lying(1)}, powder {cs.Lying(2)}, plates {cs.Plates.Count}");
            int gone = 0; foreach (var x in CrashFinds.All) if (x.What == "rock" && !x.Item) gone++; Check22(gone == 0, $"{Asks("rock")} hand rocks lie, {gone} gone again");
            // the rules, read again here
            int wet = 0, under = 0, near2 = 0, band = 0, wide = 0; foreach (var x in CrashFinds.All)
            {
                if (!T.Ground.Contains(x.At.x, x.At.z)) continue; bool bad = false; for (float dx = -1f; dx <= 1f; dx += 0.5f) for (float dz = -1f; dz <= 1f; dz += 0.5f) if (T.Ground.Contains(x.At.x + dx, x.At.z + dz) && dx * dx + dz * dz <= 1.01f && T.Ground.WaterDepth(x.At.x + dx, x.At.z + dz) > 0.02f) bad = true; if (bad) { wet++; Say($"  on water: {x.Row}"); }
                if (!CrashFinds.Rest(r, x.At.x, x.At.z, out float restY, out bool onFloor) || Mathf.Abs(restY - x.At.y) > 0.05f || x.Near != "nose" && !onFloor && !r.OpenSky(x.At.x, x.At.z)) { under++; Say($"  under the wreck: {x.Row}"); }
            }
            foreach (var x in CrashFinds.All)
            {
                float f = Mathf.Min(Flat(x.At - r.HullFireAt).magnitude, Flat(x.At - home).magnitude, Flat(x.At - r.PileAt).magnitude); foreach (var fp in r.FirePoints) f = Mathf.Min(f, Flat(fp - x.At).magnitude); if (f < 1.49f) { near2++; Say($"  {f:0.0} m from a fire, his place or the pile: {x.Row}"); } if (x.Wide) wide++;
                if (x.Near == "mid" || x.Near == "tail") { var h = CrashFinds.Hull(x.Near); var w = rows[x.Row]; if (!h.Inside(new Vector2(x.At.x, x.At.z), w.Number("to_m") * CrashFinds.WideX)) { band++; Say($"  too far from its hull: {x.Row}"); } }
            }
            Check22(wet == 0, $"{wet} on water"); Check22(under == 0, $"{under} under the wreck or off the surface they rest on (the hull's floor is one)"); Check22(near2 == 0, $"{near2} too near a fire, his place or the pile"); Check22(band == 0, $"{band} away from their hull"); Say($"  laid by the wider band (more snow, half as far again): {wide} of {CrashFinds.All.Count}");
            // steps 1 to 7 of the ladder: enough within sight for the axe, the bench and the first clothes with the coat on
            int In(string what) { int n = 0; foreach (var x in CrashFinds.All) if (x.What == what && (x.Near == "sight" || x.Near == "nose")) n++; return n; } int metal = S.craftClothesMetal, cloth = Camp.FrozenDead.I.settings.frozen.scrapsForClothes, stones = Object.FindAnyObjectByType<LoopCraft>().settings.axeStones;
            Check22(In("metal") >= metal, $"metal in sight {In("metal")}, the bench and the first clothes take {metal}"); Check22(In("cloth") >= cloth, $"cloth in sight {In("cloth")}, the first clothes with the coat take {cloth}"); Check22(In("rock") >= stones, $"hand rocks in sight {In("rock")}, an axe takes {stones}");
            // he can walk to each of them
            O.Move.Place(home, 0f); yield return Wait(4f); int cut = 0, seen = 0, inSight = 0; foreach (var x in CrashFinds.All) if (x.Near == "sight" || x.Near == "nose") { if (r.WayOnFoot(home, x.At) == null) { cut++; Say($"  no way on foot: {x.Row} at ({x.At.x:0.0}, {x.At.z:0.0})"); } if (x.Near == "sight") { inSight++; if (x.What == "rock" ? CrashFinds.SeenAwake(x.At) : CrashFinds.Seen(x.At)) seen++; else Say($"  not in sight from {(x.What == "rock" ? "where he wakes" : "the pile")}: {x.Row} at ({x.At.x:0.0}, {x.At.z:0.0})\n    LINE as it was laid: {x.Line}\n    LINE now: {CrashFinds.LineSays(x)}"); } yield return null; }
            var lies = r.FireWoodLies(); Say("  each fire's wood: " + string.Join("; ", lies.Select(x => $"{x.name} {x.outM:0.0} m out, top {x.upM:+0.00;-0.00} m, {x.alight} of {x.pieces} hot"))); var astray = lies.Where(x => x.outM > 1f || x.upM < -0.3f || x.upM > 0.8f).Select(x => x.name).ToList(); Check22(lies.Count > 0 && astray.Count == 0, $"the wood of {lies.Count - astray.Count} of {lies.Count} fires lies at its fire{(astray.Count > 0 ? "; NOT: " + string.Join(", ", astray) : "")}"); // FIRE-LIE-1
            Check22(cut == 0, $"{cut} with no way on foot from his place"); Check22(seen == inSight, $"{seen} of {inSight} in sight (the rocks from where he wakes, the rest from the pile)");
            // by firelight (the director 12-31): so many of a row's things within so many metres of a fire, a clear line, and that fire in flames now
            foreach (var w in rows.Rows)
            {
                int ask = w.Whole("lit_n"), lit = 0; if (ask == 0) continue; float m = w.Number("lit_m"); foreach (var x in CrashFinds.All) if (x.Row == w.Id)
                {
                    bool l = CrashFinds.LitAt(x.At, m, out float off, out string by); int burn = 0; float kw = 0f; if (l) { var f = r.HullFireAt; for (int i = 0; i < r.FirePoints.Count; i++) if (r.FireName(i) == by) f = r.FirePoints[i]; r.FireRead(f, out burn, out kw); if (burn == 2) lit++; }
                    Say($"  {w.Id} at ({x.At.x:0.0}, {x.At.z:0.0}): {Flat(x.At - home).magnitude:0.0} m from where he wakes, {(l ? $"{off:0.0} m from {by}, {kw:0} kW, {(burn == 2 ? "in flames" : "NOT in flames")}" : "in no fire's light")}{(x.Wide ? ", by the wider band" : "")}");
                }
                Check22(lit >= ask, $"FIRELIGHT seed {T.Seed}: {lit} of {w.Whole("count")} {w.Id} within {m:0.#} m of a burning fire with a clear line, {ask} asked");
            }
            // step 3: no axe is given; rocks as easy to find as sticks; one picked up with F, an axe made
            Check22(!r.AxeLaid && inv.Inv.CountOf("axe") == 0, $"no axe is given: {r.AxeNote}"); int axes = 0; foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)) if (t.name.StartsWith("MRK_Axe_")) axes++; Check22(axes == 0, $"{axes} parts of a drawn axe lie about");
            Say("  " + r.HullWoodNote); int close = 0; float nearest = 99f; CrashFinds.Thing rock = null; foreach (var x in CrashFinds.All) if (x.What == "rock") { float d = Flat(x.At - home).magnitude; if (d <= S.hullLyingMaxM) close++; if (d < nearest) { nearest = d; rock = x; } }
            Check22(close >= Mathf.RoundToInt(S.hullLyingN * 0.5f), $"{close} hand rocks within {S.hullLyingMaxM:0} m of his place, the nearest {nearest:0.0} m; sticks asked there: {S.hullLyingN * 0.5f:0}");
            if (rock != null && rock.Item)
            {
                int c0 = inv.Inv.CountOf("cobble");
                for (int a = 0; a < 12 && inv.Inv.CountOf("cobble") == c0; a++)
                {
                    var from = rock.At + Quaternion.Euler(0f, a * 30f, 0f) * Vector3.forward * 1.1f; from.y = r.GroundY(from.x, from.z); if (Physics.CheckCapsule(from + Vector3.up * 0.5f, from + Vector3.up * 1.5f, 0.3f, ~0, QueryTriggerInteraction.Ignore)) continue;
                    var to = Flat(rock.At - from); float yw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; O.Move.Place(from, yw); if (T.Camera) { T.Camera.Yaw = yw; T.Camera.Pitch = 35f; } yield return Wait(0.6f);
                    for (int k = 0; k < 2; k++) { if (T.Camera) { var d3 = rock.At + Vector3.up * 0.05f - Cam().transform.position; T.Camera.Yaw = Mathf.Atan2(d3.x, d3.z) * Mathf.Rad2Deg; T.Camera.Pitch = Mathf.Asin(Mathf.Clamp(-d3.normalized.y, -1f, 1f)) * Mathf.Rad2Deg; } yield return Wait(0.2f); } inv.TapF(); yield return Wait(0.3f);
                }
                Check22(inv.Inv.CountOf("cobble") > c0, "F picks up the nearest hand rock"); var craft = Object.FindAnyObjectByType<LoopCraft>(); Say("  FORCED: sticks put in his pack"); for (int i = 0; i < craft.settings.axeSticks; i++) inv.Inv.Add("stick", "gate stick");
                Check22(craft.MakeAxe() && inv.Inv.CountOf("axe") == 1, "with a stick and that rock he makes the axe by hand");
            }
            // the coat, taken as he takes it
            var coat = se.Spots.Find(s => s.Row.name == "nose_coat"); if (coat != null) { float c0 = Camp.FrozenDead.CoatC; string got = se.Search(coat); Check22(Camp.FrozenDead.CoatC > c0, $"the coat is worn after the search ({got})"); Check22(Flat(coat.At - home).magnitude <= 7.6f, $"the coat lies {Flat(coat.At - home).magnitude:0.0} m from his place"); } else Check22(false, "the coat lies at the Nose");
            In5.End();
        }
    }
}
