using System.Collections;
using System.Collections.Generic;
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
                if (x.Near != "nose" && !r.OpenSky(x.At.x, x.At.z)) { under++; Say($"  under the wreck: {x.Row}"); }
            }
            foreach (var x in CrashFinds.All)
            {
                float f = Mathf.Min(Flat(x.At - r.HullFireAt).magnitude, Flat(x.At - home).magnitude, Flat(x.At - r.PileAt).magnitude); foreach (var fp in r.FirePoints) f = Mathf.Min(f, Flat(fp - x.At).magnitude); if (f < 1.49f) { near2++; Say($"  {f:0.0} m from a fire, his place or the pile: {x.Row}"); } if (x.Wide) wide++;
                if (x.Near == "mid" || x.Near == "tail") { var h = CrashFinds.Hull(x.Near); var w = rows[x.Row]; if (!h.Inside(new Vector2(x.At.x, x.At.z), w.Number("to_m") * CrashFinds.WideX)) { band++; Say($"  too far from its hull: {x.Row}"); } }
            }
            Check22(wet == 0, $"{wet} on water"); Check22(under == 0, $"{under} under the wreck (the Nose's rows may be)"); Check22(near2 == 0, $"{near2} too near a fire, his place or the pile"); Check22(band == 0, $"{band} away from their hull"); Say($"  laid by the wider band (more snow, half as far again): {wide} of {CrashFinds.All.Count}");
            // steps 1 to 7 of the ladder: enough within sight for the axe, the bench and the first clothes with the coat on
            int In(string what) { int n = 0; foreach (var x in CrashFinds.All) if (x.What == what && (x.Near == "sight" || x.Near == "nose")) n++; return n; } int metal = S.craftBenchMetal + S.craftClothesMetal, cloth = Camp.FrozenDead.I.settings.frozen.scrapsForClothes, stones = Object.FindAnyObjectByType<LoopCraft>().settings.axeStones;
            Check22(In("metal") >= metal, $"metal in sight {In("metal")}, the bench and the first clothes take {metal}"); Check22(In("cloth") >= cloth, $"cloth in sight {In("cloth")}, the first clothes with the coat take {cloth}"); Check22(In("rock") >= stones, $"hand rocks in sight {In("rock")}, an axe takes {stones}");
            // he can walk to each of them
            O.Move.Place(home, 0f); yield return Wait(4f); int cut = 0, seen = 0, inSight = 0; foreach (var x in CrashFinds.All) if (x.Near == "sight" || x.Near == "nose") { if (r.WayOnFoot(home, x.At) == null) { cut++; Say($"  no way on foot: {x.Row} at ({x.At.x:0.0}, {x.At.z:0.0})"); } if (x.Near == "sight") { inSight++; if (CrashFinds.Seen(x.At)) seen++; else Say($"  not in sight from the pile: {x.Row} at ({x.At.x:0.0}, {x.At.z:0.0})"); } yield return null; }
            Check22(cut == 0, $"{cut} with no way on foot from his place"); Check22(seen == inSight, $"{seen} of {inSight} in sight from the pile");
            // the coat, taken as he takes it
            var coat = se.Spots.Find(s => s.Row.name == "nose_coat"); if (coat != null) { float c0 = Camp.FrozenDead.CoatC; string got = se.Search(coat); Check22(Camp.FrozenDead.CoatC > c0, $"the coat is worn after the search ({got}), {Flat(coat.At - home).magnitude:0.0} m from his place"); }
            In5.End();
        }
    }
}
