using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GE.Survival.Shepherd.Room.EditorTools
{
    // ROLLERS AT THE REAL HULL: he sits where he wakes, they start round it. Do they come in by its opening, and what does one cost? Only the rules run here: nothing is drawn
    public static partial class CrashWalk
    {
        static IEnumerator Hull(Vector3 wake)
        {
            var n = ShepherdNumbers.Now; feel.BodyR = n.rollerRadiusM; var him = wake; him.y = feel.Ground(wake + Vector3.up * 0.3f, 0.5f); bool roof = !feel.Clear(him + Vector3.up * 1f, him + Vector3.up * 12f); int open = 0; var ways = new List<string>(); for (int i = 0; i < 24; i++) { var d = Quaternion.Euler(0f, i * 15f, 0f) * Vector3.forward; if (!((IRollerWorld)feel).Ahead(him, d, 6f, n.rollerOverM, out _)) { open++; ways.Add((i * 15).ToString()); } }
            Say($"he wakes at ({him.x:0.0}, {him.y:0.0}, {him.z:0.0}), something over him: {roof}; of 24 ways out {open} are open 6 m far for a roller: {string.Join(" ", ways)}");
            foreach (var (count, piles) in new[] { (8, false), (8, true), (40, true) })
            {
                var m = new SwarmMoves(n, feel) { Piles = piles }; var rs = new List<Roller>(); for (int i = 0; i < count; i++) { float a = i * 2.399f, r = 12f + i * 0.2f; var p = On(him.x + Mathf.Sin(a) * r, him.z + Mathf.Cos(a) * r); rs.Add(new Roller { Id = 900 + i, At = p, Goal = him, Prey = 0, State = RollerState.Free }); }
                var seen = new List<Seen> { new Seen { Player = 0, At = him, There = true, RangeM = 50f, TallM = 1.8f } }; int bites = 0, heaps = 0, over = 0, gnaws = 0, frames = 0, c0 = feel.Casts; float first = -1f, t = 0f; double ms = 0, worst = 0; var near = new HashSet<int>(); var sw = new System.Diagnostics.Stopwatch();
                for (; t < 60f; t += 1f / 30f) { foreach (var r in rs) { r.Prey = 0; r.Goal = him; } sw.Restart(); m.Step(1f / 30f, rs, seen); sw.Stop(); double k = sw.Elapsed.TotalMilliseconds; ms += k; if (frames > 5 && k > worst) worst = k; frames++; foreach (var e in m.Events) { if (e.Kind == SwarmEventKind.Bite) { bites++; if (first < 0f) first = t; } if (e.Kind == SwarmEventKind.Pile) heaps++; if (e.Kind == SwarmEventKind.Over) over++; if (e.Kind == SwarmEventKind.Gnaw) gnaws++; } foreach (var r in rs) if (Dist(r.At, him) < 2.2f && Mathf.Abs(r.At.y - him.y) < 1.2f) near.Add(r.Id); if (frames % 4 == 0) yield return null; }
                float mean = rs.Average(r => Dist(r.At, him)); string line = $"{count} rollers, piles {(piles ? "on" : "off")}, 60 s: {near.Count} came to him, {bites} bites, the first after {first:0} s, {heaps} piles, {over} over the top, {gnaws} frames of eating, {mean:0.0} m off on average at the end; {(feel.Casts - c0) / (float)frames / count:0.0} casts a frame each, {ms / frames:0.00} ms a frame for all, worst {worst:0.0}"; if (piles) Say(line); else Check(near.Count > 0 && bites > 0, line);
            }
        }
    }
}
