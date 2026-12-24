using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Loop.GunPlay;
using GE.Survival.Loop.IcePlay;
using GE.Survival.One;
using GE.Survival.Swarm;
using GE.Survival.World;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // ENV-1 leftovers: a hole freezes over again at night, and holes are kept in the save. Bugs only.
    public static partial class LoopTools
    {
        public static void IceNightGate() => IceGo(IceNightRun());
        // the clock runs on by this many seconds, 5 s a frame
        static IEnumerator ClockOn(float s) { while (s > 0f) { float k = Mathf.Min(5f, s); O.Clock.Jump(k); s -= k; C.Health = 100f; C.Warmth = 100f; yield return null; } for (int i = 0; i < 40; i++) yield return null; }
        static List<(int i, int j, float t)> IceOf(Vector3 c, float r)
        {
            var g = Pad.Ground; var l = new List<(int, int, float)>(); for (int j = 0; j < g.Nz; j++) for (int i = 0; i < g.Nx; i++) { float dx = g.Origin.x + i * g.Cell - c.x, dz = g.Origin.y + j * g.Cell - c.z; if (dx * dx + dz * dz <= r * r && g.HasWater(i, j)) l.Add((i, j, g.IceAt(i, j))); }
            return l;
        }
        static void OpenAt(float x, float z, float r) => F.Hole(new List<Vector3> { new Vector3(x, r, z) }, "the gate");

        static IEnumerator IceNightRun()
        {
            yield return IceUp(); if (fails.Count > 0) { Done(); yield break; }
            var g = Pad.Ground; var pl = O.Valley.Player; var s = O.Clock.S; float day = DayClock.DayS(s), night = DayClock.NightS(s);
            float Cm(float x, float z) { g.Nearest(x, z, out int i, out int j); return g.IceAt(i, j) * 100f; }

            // ===== 1. the growth against a table made by hand: cm after half a night, 1, 2, 3 and 9 nights =====
            foreach (var (full, want) in new[] { (15f, new[] { 2.5f, 5f, 10f, 15f, 15f }), (30f, new[] { 2.5f, 5f, 17.5f, 30f, 30f }), (6f, new[] { 2.5f, 5f, 5.5f, 6f, 6f }) })
            {
                var n = new[] { 0.5f, 1f, 2f, 3f, 9f }; var got = n.Select(q => IceField.Regrown(F.S, 0f, full, q)).ToArray(); float inTen = 0f; for (int k = 0; k < 30; k++) inTen = IceField.Regrown(F.S, inTen, full, 0.1f);
                Check(got.Zip(want, (a, b) => Mathf.Abs(a - b)).Max() < 0.05f && Mathf.Abs(inTen - full) < 0.05f, $"1: ice that was {full:0} cm: {string.Join(", ", got.Select(q => q.ToString("0.0")))} cm after 0.5, 1, 2, 3, 9 nights; 3 nights in 30 steps {inTen:0.00}");
            }

            // ===== 2. by the clock: a day changes nothing, a night gives 5 cm, three nights all of it =====
            Normal(); yield return Put(20f, 8f, 0f); O.Clock.Set(1f); yield return null; yield return null; var spot = new Vector3(-30f, 0f, IceHost.RiverZ); var was = IceOf(spot, 4f); OpenAt(spot.x, spot.z, 1.6f); int hurt = F.Hurt; yield return Seconds(1f); // the picture of the hole goes to the card a frame later
            Shot("ice_night_0_hole", new Vector3(-30f, 4f, -35f), spot, "ENV-1: the hole by day");
            yield return ClockOn(day - 30f); Check(F.Open(spot) && Cm(spot.x, spot.z) == 0f && hurt > 10, $"2: a whole day: still open, {Cm(spot.x, spot.z):0.0} cm, {hurt} points");
            yield return ClockOn(30f + night * 0.9f); float c9 = Cm(spot.x, spot.z); Check(F.Open(spot) && c9 > 4f, $"2: nine tenths of the night: {c9:0.0} cm, still open");
            yield return ClockOn(night * 0.1f + 20f); float c1 = Cm(spot.x, spot.z); Check(!F.Open(spot) && Mathf.Abs(c1 - 5f) < 0.1f && F.FrozenOver == hurt, $"2: after the night: {c1:0.00} cm, {F.FrozenOver} of {hurt} points carry again"); bool shut = SwarmRig.I.Blocked(spot.x, spot.z); Check(!shut, "2: the small machines may walk there again");
            Shot("ice_night_1_skin", new Vector3(-30f, 4f, -35f), spot, "ENV-1: the same place after one night, 5 cm");
            F.S.packFill = 0f; O.Move.Place(On(spot.x, spot.z), 0f); int br = F.Breaks; yield return Seconds(3f); Check(F.Breaks == br, "2: he stands on it with no pack: it holds"); O.Move.Place(On(20f, 8f), 0f); yield return Seconds(0.5f);
            yield return ClockOn(day + night); float c2 = Cm(spot.x, spot.z); yield return ClockOn(day + night); var now = IceOf(spot, 4f); float off = 0f; for (int k = 0; k < was.Count; k++) off = Mathf.Max(off, Mathf.Abs(was[k].t - now[k].t));
            Check(Mathf.Abs(c2 - 10f) < 0.1f && off < 0.0001f && F.Hurt == 0, $"2: after two nights {c2:0.0} cm, after three {Cm(spot.x, spot.z):0.0}; most any point differs from before the hole: {off * 100f:0.000} cm; points still thin: {F.Hurt}");
            Normal(); O.Clock.Set(1f); yield return null; yield return null; OpenAt(spot.x, spot.z, 1.6f); F.Freeze(1f); yield return Seconds(1f); F.S.packFill = 500f; yield return Put(spot.x, spot.z, 0f); yield return Seconds(2.5f); Check(F.Open(spot) && pl.WaterHere > 0.3f, $"2: he stands on one night's ice with a full pack: through, {pl.WaterHere:0.0} m of water"); F.S.packFill = 0f;

            // ===== 3. he stands in the hole all night: it must not shut over him, and he gets out =====
            int stuck = 0; string outs = "";
            for (int k = 0; k < 8; k++)
            {
                bool river = k % 2 == 1; var at = river ? new Vector3(-40f + k * 2f, 0f, IceHost.RiverZ) : new Vector3(-26f + k, 0f, 16f); Normal(); string act0 = pl.GetComponent<GE.Survival.Move.MoveAct>().Now.ToString(); yield return Put(at.x, at.z, k * 45f); float miss = FlatD(pl.transform.position, at); if (miss > 0.3f) Check(false, $"3: the test did not get him to {at}: {miss:0.0} m off, he was in the act {act0}"); OpenAt(at.x, at.z, 1.3f); yield return Seconds(1f);
                F.Freeze(0.5f); yield return Seconds(0.3f); F.Freeze(0.5f); yield return Seconds(0.3f); F.Freeze(1f); yield return Seconds(0.3f); bool open = F.Open(pl.transform.position); float low = pl.transform.position.y;
                O.Valley.Camera.ResetView(k * 45f); float t = Time.time; while (Time.time - t < 12f && (pl.transform.position.y < IceHost.Level - 0.1f || !pl.Grounded)) { GateInput.Hold(Key.W, true); yield return null; }
                GateInput.Hold(Key.W, false); bool ok = open && low < IceHost.Level - 0.3f && pl.transform.position.y > IceHost.Level - 0.1f; if (!ok) stuck++; outs += $" {(river ? "river" : "pond")} {k * 45} deg {(ok ? $"{Time.time - t:0.0} s" : $"STUCK at {pl.transform.position} (open {open}, low {low:0.00})")};"; C.Health = 100f; yield return Seconds(1.5f); // the climb must end first: it holds his body, and the next Put would not take
            }
            Check(stuck == 0, $"3: in the hole for two nights, 8 holes, out by holding W: {stuck} stuck:{outs}");
            yield return Put(20f, 8f, 0f); F.Freeze(1f); yield return Seconds(1f); Check(!F.Open(new Vector3(-26f, 0f, IceHost.RiverZ)), "3: he is gone: the next night shuts it");

            // ===== 4. a burning fire keeps its ice thin; a dead one lets it grow =====
            Normal(); F.S.fireSpeed = 10f; float Left() => F.Melts.Count > 0 ? F.Melts[0].Cm0 - F.Melts[0].Gone : -1f; /* what the fire has left, cm; the ice itself follows in steps of 1 cm, so reading it at 10.0 left gave 10 or 11 by the frame: read it at 9.5 */ var fa = new Vector3(-20f, 0f, IceHost.RiverZ); P.LayFire(fa, true); float tf = Time.time; while (Time.time - tf < 120f && !(F.Melts.Count > 0 && F.Melts[0].Stage >= 1 && Left() < 9.5f)) { C.Health = 100f; C.Warmth = 100f; yield return null; }
            F.S.fireSpeed = 1f; float under = Cm(fa.x, fa.z), count = Left(); F.Freeze(1f); yield return Seconds(0.5f); float after = Cm(fa.x, fa.z); Check(under < 11f && under - count < 1.01f && after <= under + 0.05f && after > 5f && F.Melts.Count == 1, $"4: a fire thinned 15 cm to {under:0.00}, by the fire's own count {count:0.00}; a night with it burning: {after:0.0} cm");
            foreach (var p in W.W.Pieces.Where(q => FlatD(q.Mid, fa) < 2f).ToArray()) for (int i = 0; i < p.S.Length; i++) { var q = p.S[i]; q.S = GE.Survival.Fire.SegState.Cold; q.Heat = 0f; q.Water = q.Kg; p.S[i] = q; }
            yield return Seconds(8f); F.Freeze(1f); yield return Seconds(0.5f); float dead = Cm(fa.x, fa.z); Check(dead > under + 3f && F.Melts.Count == 0, $"4: the fire out, one more night: {dead:0.0} cm, the pool is gone");

            // ===== 5. the save: holes come back the same, and go on freezing =====
            Normal(); OpenAt(-30f, IceHost.RiverZ, 1.6f); F.Freeze(1f); yield return Seconds(0.5f); OpenAt(-26f, 16f, 1.3f); OpenAt(-40f, IceHost.RiverZ, 1f); yield return null; var all = IceOf(Vector3.zero, 999f); int n0 = F.SaveHoles(); long size = new System.IO.FileInfo(IceField.SavePath).Length;
            F.NewIce(); yield return null; bool gone = !F.Open(new Vector3(-26f, 0f, 16f)); int n1 = F.LoadHoles(); yield return null; var back = IceOf(Vector3.zero, 999f); float diff = 0f; for (int k = 0; k < all.Count; k++) diff = Mathf.Max(diff, Mathf.Abs(all[k].t - back[k].t));
            Check(gone && n0 == n1 && n0 > 20 && diff < 1e-6f && F.Open(new Vector3(-26f, 0f, 16f)) && F.Open(new Vector3(-40f, 0f, IceHost.RiverZ)) && !F.Open(new Vector3(-30f, 0f, IceHost.RiverZ)), $"5: saved {n0} points ({size} bytes), new ice, loaded {n1}: most any point differs {diff * 100f:0.0000} cm; two open, one with its night-old skin ({Cm(-30f, IceHost.RiverZ):0.0} cm)"); yield return Seconds(1f); /* the ground over the loaded holes is redrawn over some frames */ Shot("ice_night_2_loaded", new Vector3(-34f, 7f, -38f), new Vector3(-34f, 0f, -26f), "ENV-1: loaded: an open hole and a night-old one");
            F.Freeze(1f); yield return Seconds(0.5f); Check(!F.Open(new Vector3(-26f, 0f, 16f)) && Mathf.Abs(Cm(-30f, IceHost.RiverZ) - 10f) < 0.1f, $"5: one night after the load: the open one shut, the older one {Cm(-30f, IceHost.RiverZ):0.0} cm");
            // saved and loaded in the middle of a night, between two of the ice's ten steps: the hole must still be shut at dawn
            foreach (float at in new[] { 0.19f, 0.47f, 0.95f })
            {
                Normal(); O.Clock.Set(day - 60f); yield return null; yield return null; OpenAt(spot.x, spot.z, 1.6f); yield return ClockOn(60f + night * at); float b0 = Cm(spot.x, spot.z); int a0 = F.SaveHoles(); F.NewIce(); yield return null; int a1 = F.LoadHoles(); float b1 = Cm(spot.x, spot.z);
                yield return ClockOn(night * (1f - at) + 5f); Check(a0 == a1 && !F.Open(spot), $"5: saved and loaded {at * 100f:0}% into the night ({b0:0.00} cm, in the save {b1:0.00}): at dawn {Cm(spot.x, spot.z):0.00} cm, {(F.Open(spot) ? "OPEN" : "shut")}");
            }
            // a hole made after dusk has not had a whole night at dawn: it stays open that day and shuts in the next night
            foreach (float at in new[] { 0.05f, 0.5f })
            {
                Normal(); O.Clock.Set(day + night * at); yield return null; yield return null; OpenAt(spot.x, spot.z, 1.6f); yield return ClockOn(night * (1f - at) + 5f); float dawn = Cm(spot.x, spot.z); bool openDawn = F.Open(spot); yield return ClockOn(day + night);
                Check(openDawn && !F.Open(spot), $"5: a hole made {at * 100f:0}% into the night: {dawn:0.0} cm at dawn, {(openDawn ? "open" : "shut")}; after the next night {Cm(spot.x, spot.z):0.0} cm");
            }
            System.IO.File.Delete(IceField.SavePath);

            // ===== 6. what it costs: 24 holes freeze over in one night =====
            Normal(); for (int k = 0; k < 24; k++) OpenAt(k < 12 ? -50f + k * 3.4f : -27f + (k - 12) % 6 * 4f, k < 12 ? IceHost.RiverZ : k < 18 ? 13f : 19f, 1.3f); yield return Seconds(1.5f); int pts = F.Hurt; float worst = 0f; string note = ""; O.Clock.Set(day - 10f); yield return null; yield return null; F.WorstMs = 0f;
            float left = night + 30f; while (left > 0f) { O.Clock.Jump(5f); left -= 5f; yield return null; if (F.Ms > worst) { worst = F.Ms; note = F.WorstNote; } } for (int k = 0; k < 60; k++) { yield return null; worst = Mathf.Max(worst, F.Ms); }
            Check(F.FrozenOver > 0 && !F.Open(new Vector3(-50f, 0f, IceHost.RiverZ)), $"6: {pts} points shut in one night"); Debug.Log($"LOOPC measure the ice's slowest frame that night: {worst:0.0} ms ({note})");
            Check(errors == 0, $"errors {errors} {firstError}"); Done();
        }
    }
}
