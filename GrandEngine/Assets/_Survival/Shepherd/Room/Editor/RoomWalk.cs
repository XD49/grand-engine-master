using System.Collections;
using System.IO;
using UnityEngine;

namespace GE.Survival.Shepherd.Room.EditorTools
{
    // SHEPHERD-FIGHT-1, the terrain step: the Shepherd over the rough strip, filmed
    static partial class RoomGate
    {
        static float Flat2(Vector3 v) => new Vector2(v.x, v.z).magnitude;
        static IEnumerator Five()
        {
            R.GateSafe = true; R.Restart("gate"); yield return Secs(1f); F.Players = () => System.Array.Empty<Seen>(); var o = ShepherdRoom.RoughAt; Stand(o + new Vector3(-16f, 0f, 0f), 90f); yield return Secs(3f); // its snow and ground are laid fine about him
            var a = o + new Vector3(0f, 0f, -29f); a.y = R.T.Ground.SurfaceHeight(a.x, a.z); Q.Path.Stand(1f); Q.At = a; yield return Secs(1f); var film = new WalkFilm(Path.Combine(outDir, "film")); var close = new WalkFilm(Path.Combine(outDir, "film_staff")) { Fov = 40f }; float up = 0f; var w = new WalkWatch(F, (x, z) => R.T.Ground.SurfaceHeight(x, z)) { Sink = R.Land.Sink };
            var to = o + new Vector3(0f, 0f, 27f); to.y = Q.At.y; bool way = Q.Path.Go(Q.At, to, 700f); Check(way, $"there is a way over the strip, {F.Walk.LengthM:0.0} m, {F.Walk.Looked} looks"); if (!way) yield break; float t = Time.time + 700f; bool p1 = false, p2 = false, p3 = false; int trod0 = R.Land.Presses; float least = 1f;
            while (Time.time < t && Flat2(Q.At - to) > 0.6f && Q.Path.Walks)
            {
                w.Tick(Time.deltaTime); least = Mathf.Min(least, F.Walk.Share); film.Tick(Q.At + new Vector3(-8.5f, 2.2f, 3.5f), Q.At + Vector3.up * 2f); { var e = F.Crane.StaffEnd; close.Tick(e + new Vector3(3.6f, 1.5f, 1.2f), e + new Vector3(0f, 0.35f, 0.7f)); } float z = Q.At.z - o.z; if (z > -5.2f && z < 3f) up = Mathf.Max(up, Q.At.y - o.y);
                if (!p1 && z > -17f) { p1 = true; yield return Pic("5_rough_his_view"); } if (!p2 && z > -4.6f) { p2 = true; yield return Look("5_step_up", Q.At + new Vector3(-6f, 1.2f, 2f), Q.At + Vector3.up * 1.6f); } if (!p3 && z > 10f) { p3 = true; yield return Look("5_ridge", Q.At + new Vector3(-8f, 1.5f, 1f), Q.At + Vector3.up * 1.8f); } yield return null;
            }
            film.End(); close.End(); Check(w.EndHigh < 0.12f && w.EndLow > -0.15f, w.Staff); { var m = R.Land.Marks.Metres; Debug.Log($"ROOMGATE staff over snow {m[0]:0.0} m, soil {m[1]:0.0}, ice {m[2]:0.0}, rock {m[3]:0.0}, floor {m[4]:0.0}; {R.Land.Marks.Furrows} furrow marks"); } Check(Flat2(Q.At - to) < ShepherdNumbers.Now.wanderArriveM + 0.2f, $"it came over the strip: {w.Say}"); Check(up > 0.9f, $"it stood {up:0.00} m up on the 1 m rock"); Check(w.WorstOff < 0.12f, $"soles on the ground"); Check(w.StuckS < Mathf.Max(3f, 1.3f / ShepherdNumbers.Now.walkMs), $"never on the spot: {w.StuckS:0.0} s for 0.3 m at the slowest (a foot going up a metre)"); Debug.Log($"ROOMGATE {F.Steps} steps, {R.Land.Presses - trod0} pressed the snow, slowest share {least:0.00}, wind {R.Land.WindMs:0.0} m/s, looked again {F.Walk.Again}, held {F.HeldUp}; film {film.Frames} frames");
            float s0 = R.Land.Share(new Vector3(o.x, 0f, o.z - 28f), Vector3.forward); // its own trail is easier
            var fresh = R.Land.Share(new Vector3(o.x + 6f, 0f, o.z - 28f), Vector3.forward); Debug.Log($"ROOMGATE share of its speed on its trail {s0:0.000}, on fresh snow beside it {fresh:0.000}"); Q.Path.Stand(99f); yield return Look("5_trail", o + new Vector3(-5f, 3f, -33f), o + new Vector3(0f, 0f, -24f));
            // the 1.6 m rock: round it
            a = o + new Vector3(14f, 0f, -10f); a.y = R.T.Ground.SurfaceHeight(a.x, a.z); Q.At = a; yield return Secs(0.5f); w = new WalkWatch(F, (x, z) => R.T.Ground.SurfaceHeight(x, z)) { Sink = R.Land.Sink }; float hi = 0f, side = 0f; to = o + new Vector3(14f, 0f, 6.5f); way = Q.Path.Go(Q.At, to, 400f); Check(way, "a way past the 1.6 m rock"); t = Time.time + 400f; while (way && Time.time < t && Flat2(Q.At - to) > 0.6f && Q.Path.Walks) { w.Tick(Time.deltaTime); hi = Mathf.Max(hi, Q.At.y - o.y); side = Mathf.Max(side, Mathf.Abs(Q.At.x - o.x - 14f)); yield return null; } Check(Flat2(Q.At - to) < ShepherdNumbers.Now.wanderArriveM + 0.2f && hi < 1.3f && side > 3f, $"past the 1.6 m rock by its side ({side:0.0} m out, highest {hi:0.0} m), {Flat2(Q.At - to):0.0} from its goal, {Q.State}, walks {Q.Path.Walks}: {w.Say}");
            // planted on the ridge's slope and on rock
            foreach (var (name, off) in new[] { ("slope", new Vector3(3f, 0f, 10f)), ("rock", new Vector3(0f, 0f, -1f)) })
            {
                R.Restart("gate"); yield return null; a = o + off; a.y = F.Feel.Ground(a + Vector3.up * 6f, 1f); Q.At = a; Q.Path.Stand(99f); yield return Secs(1f); var him = a + new Vector3(-14f, 0f, 9f); Stand(him, 120f); F.Players = () => new[] { new Seen { Player = 0, At = R.Me, There = true, RangeM = 60f, TallM = 1.8f } }; yield return Until(() => Q.State == ShepherdState.Stands, 20f); yield return Secs(13f);
                float g = F.Feel.Ground(F.Crane.StaffFoot + Vector3.up * 2f, 1f); Check(Q.State == ShepherdState.Stands && F.Blows > 1, $"on {name}: planted, {F.Blows} blows, {F.Woke} woken, staff foot at {F.Crane.StaffFoot.y - a.y:0.00} m from its feet's ground, ground there {g - a.y:0.00}"); foreach (var r in Q.Rollers) if (r.Under && !R.Land.Opens(r.At)) Check(false, "a roller comes up through what is not plain snow"); yield return Look("5_planted_" + name, Q.At + new Vector3(-8f, 2f, 4f), Q.At + Vector3.up * 2f);
            }
        }
    }
}
