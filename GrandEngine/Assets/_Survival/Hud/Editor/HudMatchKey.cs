using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Inventory;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // MATCH-FAULT (home 172900): the director, with his 51 rows, seed 1: "I cant light a match on any kindling". The REAL key: C tapped by the
    // gate's keyboard, aimed by the camera at kindling laid on the ground before him. FORCED: noon and clear, matches in the pack, the hand
    // empty, the creatures stopped. Reads the fire's own thickness of the kindling against the match limit, before and after.
    public static partial class HudGate
    {
        public static void MatchKey()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            GateRun.Begin();
            mostS = 900;
            Begin("match_key.txt", RunMatchKey());
        }
        static IEnumerator RunMatchKey()
        {
            yield return Play(true);
            if (errors.Count > 0) { Log($"   --   {errors.Count} error(s) logged by the editor before the play began, not counted: {errors[0]}"); errors.Clear(); }
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                H = Object.FindAnyObjectByType<GameHud>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && H && H.Pack && WorldPlayer.I && CrashWatchPatrol.I && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            while (CrashWatchRestart.BlackUp) yield return null;
            GateInput.Begin();
            CursorGate.Driven = Application.isBatchMode;
            yield return Wait(8);
            yield return GateInput.Click();
            keepWell = true;
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var death in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) death.enabled = false;
            var bag = Object.FindAnyObjectByType<LoopInventory>();
            var v = bag.Inv; var w = Wood.W;
            Log($"   --   his rows: fire.fat_sticks {WoodFire.FatSticksOn}, haul.one_weight {WoodFire.OneWeightOn}, size C wood x{GE.Survival.Core.SizeLook.Wood}, wood rules {LoopInventory.WoodRules}");
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f); O.Snow.SetWeatherNow(WeatherKind.Clear);
            for (float w0 = Time.realtimeSinceStartup; Time.realtimeSinceStartup - w0 < 20f;) { var gb0 = Object.FindAnyObjectByType<GE.Survival.Loop.Grid.GridBuild>(); if (gb0 && gb0.StartDone) break; yield return null; } // the start pack given (or no builder)
            var hull = O.Valley.Player.transform.position;
            { // the director 1 Jan: no neat stick pile by the hull. Every wood piece within 40 m of where he woke, in heaps (pieces within 1.5 m of each other)
                var near = new System.Collections.Generic.List<WoodPiece>(); foreach (var p in w.Pieces) { if (p.Stone) continue; var d = p.Mid - hull; d.y = 0f; if (d.magnitude <= 40f) near.Add(p); }
                var used = new bool[near.Count]; int heaps = 0;
                for (int i = 0; i < near.Count; i++)
                {
                    if (used[i]) continue; var g = new System.Collections.Generic.List<WoodPiece> { near[i] }; used[i] = true;
                    for (int a = 0; a < g.Count; a++) for (int j = 0; j < near.Count; j++) if (!used[j] && Vector3.Distance(g[a].Mid, near[j].Mid) < 1.5f) { used[j] = true; g.Add(near[j]); }
                    var c = Vector3.zero; int hot = 0; var kinds = new System.Collections.Generic.SortedDictionary<string, int>(); foreach (var p in g) { c += p.Mid; if (p.AnyHot) hot++; kinds[p.Kind] = kinds.TryGetValue(p.Kind, out var kn) ? kn + 1 : 1; }
                    c /= g.Count; var dd = c - hull; dd.y = 0f; heaps++; string ks = ""; foreach (var kv in kinds) ks += $" {kv.Value} {kv.Key}";
                    float far = 0f, yawSd = 0f; foreach (var p in g) { var e = p.Mid - c; e.y = 0f; far = Mathf.Max(far, e.magnitude); } if (g.Count > 1) { float sx = 0f, sz = 0f; foreach (var p in g) { var ax = p.B - p.A; float a2 = 2f * Mathf.Atan2(ax.z, ax.x); sx += Mathf.Cos(a2); sz += Mathf.Sin(a2); } yawSd = 1f - Mathf.Sqrt(sx * sx + sz * sz) / g.Count; }
                    Log($"   --   wood near the hull: heap {heaps} of {g.Count} ({ks.Trim()}; {hot} burning) at ({c.x:0.0}, {c.z:0.0}), {dd.magnitude:0.0} m from where he woke; spread {far:0.00} m, lie {(g.Count > 1 ? (yawSd < 0.15f ? "all one way (neat)" : "every way (strewn)") : "-")} {yawSd:0.00}");
                }
                Log($"   --   wood near the hull: {near.Count} pieces in {heaps} heaps within 40 m (crash.pile_pieces reads {CrashWatchRigPile()})");
            }
            { // the director 1 Jan: no stones in his pack at the start, none beside him. Loose stones (cobble) lying near the wake point
                int n100 = 0, n10 = 0; float nearest = 1e9f; var things = Object.FindObjectsByType<GE.Survival.Items.ItemThing>(FindObjectsSortMode.None);
                foreach (var th in things) { if (!th || th.Id != "cobble") continue; var d = th.transform.position - hull; d.y = 0f; float m = d.magnitude; if (m <= 100f) n100++; if (m <= 10f) { n10++; Log($"   --   a stone {m:0.0} m from where he woke at ({th.transform.position.x:0.0}, {th.transform.position.z:0.0}), member {th.Member}"); } nearest = Mathf.Min(nearest, m); }
                var gb = Object.FindAnyObjectByType<GE.Survival.Loop.Grid.GridBuild>();
                Log($"   --   stones: {n100} loose within 100 m of where he woke ({n10} within 10 m; nearest {nearest:0.0} m); in his pack {bag.Inv.CountOf("cobble")}; the builder stocked {(gb ? gb.StockedStones + " and laid " + gb.LooseStonesLaid : "nothing (no builder)")}");
                var gun = Object.FindAnyObjectByType<GE.Survival.Loop.GunPlay.LoopGun>(); var pat = CrashWatchPatrol.I;
                Log($"   --   ammunition at the start: {(gun ? $"pistol magazines {gun.Mags}, shells {gun.Shells}, rifle spare {gun.RifleMags}" : "no gun")}; rifle magazines in the pack {(pat ? pat.PackMags.ToString() : "?")}; matches {bag.Inv.CountOf(LoopInventory.Match)} (on the bar: {MatchOnBar(bag)})");
            }
            yield return MatchAt("by the wreck", hull + new Vector3(12f, 0f, 0f), bag);
            if (CrashWatchSleepers.Spots.Count > 0)
            {
                var sl = CrashWatchSleepers.Spots[0].At; var off = Quaternion.Euler(0f, CrashWatchSleepers.Spots[0].FaceDeg, 0f) * Vector3.forward * 3.5f;
                Log($"   --   the sleeper lies at ({sl.x:0}, {sl.z:0}), {Vector3.Distance(sl, hull):0} m from where he woke");
                yield return MatchAt("beside the sleeper, on its thaw ground", sl + off, bag, sl);
            }
            else Log("   --   NOT PLAYED: no sleeper in this world");
        }
        static IEnumerator MatchAt(string where, Vector3 from, LoopInventory bag, Vector3 faceTo = default)
        {
            var v = bag.Inv; var w = Wood.W; Log($"   ===  {where}");
            O.Move.Place(Ground(from), 0f); var cam = O.Valley.Camera; if (cam) cam.ResetView(0f); yield return Kept(faceTo != default ? 8 : 3); O.Move.Place(Ground(from), 0f); yield return Kept(1);
            if (v.CountOf(LoopInventory.Match) < 3) bag.GiveMatches(3);
            v.Selected = -1; yield return Frames(2);
            var me = O.Valley.Player.transform.position; var fwd = faceTo != default ? Vector3.ProjectOnPlane(me - faceTo, Vector3.up).normalized : Vector3.forward; if (fwd.sqrMagnitude < 0.5f) fwd = Vector3.forward;
            var spot = Ground(me + fwd * 1.6f);
            // three kindling as the game makes them (LoopInventory.Kindling: the twig row's own cm and length), laid side by side on the ground
            float kcm = 1f, klen = 0.5f; foreach (var kd0 in WoodFire.Kinds) if (kd0.kind == "twig") { kcm = kd0.cm; klen = kd0.len; }
            var side = Vector3.Cross(Vector3.up, fwd).normalized; var kin = new System.Collections.Generic.List<WoodPiece>();
            for (int i = 0; i < 3; i++) { var c0 = spot + side * ((i - 1) * 0.05f) + Vector3.up * 0.03f; var tw = w.MakeOf("twig", kcm, klen, 0f, c0 - fwd * klen * 0.5f, c0 + fwd * klen * 0.5f); if (!w.Pieces.Contains(tw)) w.Pieces.Add(tw); Wood.PlaceAt(tw, c0, fwd); kin.Add(tw); }
            yield return Kept(1); var k = kin[1];
            Say(k != null, $"{where}: kindling laid on the ground 1.6 m before him ({kin.Count} pieces)"); if (k == null) yield break;
            Log($"   --   the kindling: its own {k.Cm:0.00} cm, the fire's {k.FireCm:0.00} cm; a match lights below {w.Set.fatMatchCm:0.00} cm (fat sticks) or up to {w.Set.tinderCm:0.00} cm; too thick: {w.MatchTooThick(k)}; wet {k.Wet:0.00}");
            yield return GateInput.LookAt(cam, k.Mid, 1f, 240); yield return Frames(5);
            Log($"   --   aimed: the match pick is {(Wood.MatchPick == null ? "none" : Wood.MatchPick == k ? "this kindling" : Wood.MatchPick.Name)}, under the crosshair {(Wood.Aimed == null ? "none" : kin.Contains(Wood.Aimed) ? "the kindling" : Wood.Aimed.Name)}");
            int m0 = v.CountOf(LoopInventory.Match), s0 = bag.MatchesStruck;
            yield return GateInput.Tap(Key.C); yield return Kept(1.5);
            bool lit = kin.Exists(p => p.AnyHot);
            Log($"   --   after C: matches {m0} to {v.CountOf(LoopInventory.Match)}, struck {bag.MatchesStruck - s0}; it said \"{Wood.LastSay}\"");
            Say(lit, $"{where}: C on the kindling before him lights it");
            if (!lit) { w.Light(k, k.Mid, false); Log("   --   NOT THE KEY: lit by code (a flame, not a match) only to read the second door: does it burn and pass the fire on"); }
            // a stick laid across the kindling
            var a = k.Mid + Vector3.Cross(Vector3.up, fwd) * 0.35f + Vector3.up * 0.06f; var b = k.Mid - Vector3.Cross(Vector3.up, fwd) * 0.35f + Vector3.up * 0.06f;
            var st = w.MakeOf("stick", 2f, 0.7f, 0f, a, b); if (!w.Pieces.Contains(st)) w.Pieces.Add(st); Wood.PlaceAt(st, k.Mid + Vector3.up * 0.06f, b - a);
            Log($"   --   a stick laid on it: its own {st.Cm:0.00} cm, the fire's {st.FireCm:0.00} cm");
            double t0 = NowS, caught = -1; while (NowS < t0 + 45) { Keep(); if (caught < 0 && st.AnyHot) caught = NowS - t0; if (caught >= 0) break; yield return null; }
            Say(kin.Exists(p => p.AnyHot || p.Kg < K0(p) * 0.95f) || caught >= 0, $"{where}: the kindling burns (kg left {Kg(kin):0.00} of {Kg0(kin):0.00})");
            Say(caught >= 0, caught >= 0 ? $"{where}: the stick on it catches after {caught:0.0} s" : $"{where}: the stick on it does not catch within 45 s (kindling hot {kin.Exists(p => p.AnyHot)})");
            t0 = NowS; while (NowS < t0 + 60) { Keep(); yield return null; }
            bool alive = st.AnyHot || kin.Exists(p => p.AnyHot);
            Say(alive, $"{where}: the fire still lives 60 s later (stick hot {st.AnyHot}, kg left {st.Kg:0.00} of {K0(st):0.00}; kindling hot {kin.Exists(p => p.AnyHot)})");
        }
        static string CrashWatchRigPile() { var r = Object.FindAnyObjectByType<GE.Survival.CrashWatch.CrashWatchRig>(); return r == null ? "no crash rig" : r.PileWood.Count + " laid"; }
        static bool MatchOnBar(LoopInventory bag) { var v = bag.Inv; for (int i = 0; i < v.Slots.Length && i < 10; i++) if (!v.Slots[i].Empty && v.Slots[i].Id == LoopInventory.Match) return true; return false; }
        static float Kg(System.Collections.Generic.List<WoodPiece> l) { float k = 0f; foreach (var p in l) k += p.Kg; return k; }
        static float Kg0(System.Collections.Generic.List<WoodPiece> l) { float k = 0f; foreach (var p in l) k += K0(p); return k; }
        static float K0(WoodPiece p) { float k = 0f; foreach (var s in p.S) k += s.Kg0; return k; }
    }
}
