using System.Collections.Generic;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GE.Survival.FireScene.Tests
{
    // FIRE2-REST crib (the Lead 12-12): the gate's log cabin built on flat snow with the bodies alone (no scene), lit, burned down.
    // The crib run classes rises over 2 cm (WoodRise: a tip and a rise paid by the falling pile pass, a pop over 3 cm fails); logs how deep settled pieces sit inside each
    // other (on the colliders) and the most a frozen piece hangs over what holds it. 5 jittered seeds (the headless crib is chaotic)
    public class CribProbeTests
    {
        Scene scene; WoodFire w; WoodBodies bodies;
        [SetUp]
        public void Make()
        {
            WoodBodies.SceneMaker = () => { scene = EditorSceneManager.NewPreviewScene(); return scene; };
            w = new WoodFire(null); bodies = new WoodBodies(w, (x, z) => 0f, () => null);
        }
        [TearDown]
        public void Drop() { WoodBodies.SceneMaker = null; if (scene.IsValid()) EditorSceneManager.ClosePreviewScene(scene); }

        static float Len(string kind) { foreach (var k in WoodFire.Kinds) if (k.kind == kind) return k.len; return 0.5f; }
        float Top() { float t = 0f; foreach (var p in w.Pieces) t = Mathf.Max(t, Mathf.Max(p.A.y, p.B.y) + WoodFireRig.VisR(p)); return t; }
        System.Random rnd;
        // small jitter (the headless crib is chaotic: one setting moves it a lot): +-5 mm across, +-2 deg of yaw
        Vector3 Jit(Vector3 at) => rnd == null ? at : at + new Vector3((float)rnd.NextDouble() - 0.5f, 0f, (float)rnd.NextDouble() - 0.5f) * 0.01f;
        Vector3 Jit(Vector3 dir, bool yaw) => rnd == null ? dir : Quaternion.Euler(0f, ((float)rnd.NextDouble() - 0.5f) * 4f, 0f) * dir;
        WoodPiece Put(string kind, Vector3 at, Vector3 dir)
        {
            at = Jit(at); dir = Jit(dir, true);
            float len = Len(kind); var p = w.Make(kind, 0.1f, at - dir * len * 0.5f, at + dir * len * 0.5f); float y = Top() + p.R + WoodBodies.DropM;
            p.A.y = p.B.y = y; p.Layout(); w.Pieces.Add(p); bodies.Sync(); bodies.Put(p, false); bodies.Put(p, true); return p;
        }
        void Settle(float maxS = 10f)
        {
            for (float t = 0f; t < maxS; t += 0.02f) { bodies.Fixed(0.02f); bool any = false; foreach (var b in bodies.List) if (b.Awake) any = true; if (!any) return; }
        }
        [Test]
        public void ALogPutOnABurningPileRestsOnItAndSinks()
        {
            var fx = Vector3.forward; var fz = Vector3.right; var pile = new List<WoodPiece>();
            for (int k = 0; k < 4; k++) pile.Add(Put("twig", fx * ((k - 1.5f) * 0.03f), Quaternion.Euler(0f, k * 45f, 0f) * fz));
            Settle();
            for (int k = 0; k < 4; k++) pile.Add(Put("stick", fz * ((k - 1.5f) * 0.04f), Quaternion.Euler(0f, 90f + k * 30f, 0f) * fz));
            Settle();
            for (int k = 0; k < 4; k++) { pile.Add(Put("branch", (k % 2 == 0 ? fz : fx) * ((k < 2 ? 1f : -1f) * 0.08f), k % 2 == 0 ? fx : fz)); Settle(); }
            foreach (var p in pile) if (p.Kind == "twig") { w.Light(p, p.Mid, true); break; }
            for (int k = 0; k < 600; k++) Tick();
            var log = Put("log", Vector3.zero, Vector3.Normalize(fx + fz)); Settle(); var b = bodies.Of(log);
            float put = log.Mid.y, worst = b.Frozen ? b.GapBelow(1f) : 0f; float t = 0f; var rep = new System.Text.StringBuilder();
            rep.AppendLine($"put on: underside {put - WoodFireRig.VisR(log):0.000} m over the snow, gap {b.GapBelow(1f):0.000}");
            for (int k = 0; k < 12000 && w.Pieces.Contains(log); k++, t += 0.1f)
            {
                Tick();
                if (k % 50 == 0 && b.Frozen) worst = Mathf.Max(worst, b.GapBelow(1f));
                if (k % 600 == 0) rep.AppendLine($"{t / 60f:0} min: log mid {log.Mid.y:0.000}, gap {b.GapBelow(1f):0.000}, frozen {b.Frozen}, pile left {pile.FindAll(p => w.Pieces.Contains(p)).Count}");
                bool hot = false; foreach (var p in pile) if (w.Pieces.Contains(p) && p.AnyHot) hot = true; if (!hot && t > 120f) break;
            }
            bool gone = !w.Pieces.Contains(log); float sank = gone ? put : put - log.Mid.y;
            rep.AppendLine($"end {t / 60f:0.0} min: {(gone ? "burned away" : $"sank {sank:0.000} m")}; most hung {worst:0.000} m");
            Debug.Log("FLOATING LOG\n" + rep);
            Assert.That(worst, Is.LessThanOrEqualTo(0.02f), "it hung over what holds it\n" + rep);
            Assert.That(sank, Is.GreaterThan(0.03f), "it did not sink\n" + rep);
        }
        void Tick() { w.Step(0.1f, Vector2.zero, 0f); bodies.AfterModelStep(); bodies.Sync(); for (int f = 0; f < 5; f++) bodies.Fixed(0.02f); }
        // the tinder inside the cabin, on the ground between its first two logs (twigs crossed, sticks along the logs)
        void Tinder(List<WoodPiece> crib, Vector3 at, Vector3 fx, Vector3 fz)
        {
            for (int k = 0; k < 4; k++) crib.Add(Put("twig", at + fz * ((k - 1.5f) * 0.03f), Quaternion.Euler(0f, k * 45f, 0f) * fx));
            Settle();
            for (int k = 0; k < 4; k++) crib.Add(Put("stick", at + fz * ((k - 1.5f) * 0.035f), Quaternion.Euler(0f, (k - 1.5f) * 8f, 0f) * fx));
            Settle();
        }

        [Test]
        public void ALogCrossedOverAnotherRestsOnItNotInIt()
        {
            var a = Put("log", Vector3.zero, Vector3.forward); Settle();
            var c = Put("log", Vector3.zero, Vector3.right); Settle();
            Assert.That(c.Mid.y, Is.EqualTo(a.Mid.y + a.R + c.R).Within(0.005f), "it rests on the other log");
            Assert.That(bodies.Deepest(out var who), Is.LessThan(0.003f), who);
            // both woken together: still apart (the snow under them is real colliders now, not a lift that pushed one into the other)
            bodies.Rest.Wake(bodies.Of(a), "test"); bodies.Rest.Wake(bodies.Of(c), "test"); Settle(3f);
            Assert.That(c.Mid.y, Is.EqualTo(a.Mid.y + a.R + c.R).Within(0.005f), "woken, it still rests on the other log");
            Assert.That(bodies.Deepest(out who), Is.LessThan(0.003f), who);
        }

        // Explicit (2-3 min for the 5 seeds; run by hand): FAIL on a pop over 3 cm (tips pass) or a settled overlap over 6 cm (the guard).
        // mode 0 = the live wake rule, 1 = strict (1 cm touch, ends 8 mm), 2 = 2 cm touch
        [Test, Explicit("5 seeds, 2-3 min: run by hand")]
        public void ACribBurnsDownWithoutPopping([Values(0)] int mode, [Values(1, 2, 3, 4, 5)] int seed)
        {
            rnd = new System.Random(seed);
            bodies.Rest.TouchM = mode == 0 ? 0.04f : mode == 1 ? 0.01f : 0.02f; bodies.Rest.ByEnds = mode != 0; bodies.Rest.MovedM = mode == 0 ? 0.01f : 0.008f;
            var at = Vector3.zero; var fx = Vector3.forward; var fz = Vector3.right; var crib = new List<WoodPiece>();
            for (int layer = 0; layer < 11; layer++)
            {
                if (layer == 1) Tinder(crib, at, fx, fz);
                string kind = layer < 6 ? "log" : "branch"; var along = layer % 2 == 0 ? fx : fz; var across = layer % 2 == 0 ? fz : fx;
                crib.Add(Put(kind, at + across * 0.17f, along)); Settle(); crib.Add(Put(kind, at - across * 0.17f, along)); Settle();
            }
            var log = new System.Text.StringBuilder();
            log.AppendLine($"crib built: top {Top():0.00} m, settled inside each other {bodies.Deepest(out var who0, true):0.000} m ({who0})");
            var rw = new RiseWatch(); rw.Start(crib); var rise = new WoodRise { Inside = bodies.InsideOf, Named = p => mode == 0 && p.Kind == "branch" && (seed == 2 && p.Id == 22 || seed == 4 && p.Id == 30) };   // Named: the two a person judged (the Lead 12-26)
            var low = new WoodRise { Inside = bodies.InsideOf, Named = rise.Named, Anew = false }; low.Start(crib);   // low: every rise from the lowest, as before 12-27, only told
            rise.Start(crib); Assert.That(rise.Followed, Is.EqualTo(crib.Count), "the rule follows no wood: a green result would mean nothing");   // rw: the rule before CRIB-1, only told
            foreach (var p in crib) if (p.Kind == "twig") { w.Light(p, p.Mid, true); break; }
            // branch 30 of seed 4, its height over time (the Checker 12-27: it rose twice): a line each time it moved 1 mm, with the others that moved over 1 cm since the line before
            var tr = seed == 4 && mode == 0 ? crib.Find(p => p.Id == 30) : null; float trUp = -1f, trT = 0f; var trAt = new Dictionary<WoodPiece, Vector3>(); foreach (var p in crib) trAt[p] = p.Mid;
            // and its swings: from one turning point of its height to the next (over 3 mm back), what the others did over the WHOLE of it (a line of 0.02 s hides a slow fall beside it)
            int dir = 0; float exH = 0f, exT = 0f, toH = 0f, toT = 0f; Dictionary<WoodPiece, Vector3> Mids() { var d = new Dictionary<WoodPiece, Vector3>(); foreach (var p in crib) if (w.Pieces.Contains(p)) d[p] = p.Mid; return d; } var exM = Mids(); var toM = exM; bool ended = false;
            void Swing(float now)
            {
                if (tr == null || ended) return; if (now > 300f || !w.Pieces.Contains(tr)) { ended = true; if (dir != 0) Line(" (it had not turned back by then)"); return; } float h = tr.Mid.y; if (exT == 0f && toT == 0f) { exH = toH = h; exT = toT = now; exM = toM = Mids(); return; }
                if (dir == 0) { if (Mathf.Abs(h - exH) > 0.003f) { dir = h > exH ? 1 : -1; toH = h; toT = now; toM = Mids(); } return; }
                if ((h - toH) * dir > 0f) { toH = h; toT = now; toM = Mids(); return; } if (Mathf.Abs(h - toH) < 0.003f) return;
                Line(""); exH = toH; exT = toT; exM = toM; dir = -dir; toH = h; toT = now; toM = Mids();
            }
            void Line(string note)
            {
                var l = new List<(float d, string s)>(); foreach (var e in exM) if (e.Key != tr && toM.TryGetValue(e.Key, out var b)) { var m = b - e.Value; if (m.magnitude > 0.003f) l.Add((m.magnitude, $"{e.Key.Kind} {e.Key.Id} {m.magnitude * 100f:0.0} (height {m.y * 100f:+0.0;-0.0})")); } l.Sort((x, y) => y.d.CompareTo(x.d));
                log.AppendLine($"SWING seed {seed} {tr.Kind} {tr.Id} | {exT:0.00} to {toT:0.00} s | {(toH - exH) * 100f:+0.0;-0.0} cm in {toT - exT:0.00} s | {l.Count} others moved over 3 mm meanwhile, cm: {string.Join(", ", l.GetRange(0, Mathf.Min(6, l.Count)).ConvertAll(x => x.s))}{note}");
            }
            void Trace(float now)
            {
                Swing(now);
                if (tr == null || now > 100f || !w.Pieces.Contains(tr) || !rise.Now(tr, out float up, out float ea, out float eb, out float lowest) || trUp >= 0f && Mathf.Abs(up - trUp) < 0.001f) return;
                int c = 0; var big = new List<(float d, string s)>(); foreach (var p in crib) if (p != tr && w.Pieces.Contains(p)) { var m = p.Mid - trAt[p]; if (m.magnitude > 0.01f) { c++; big.Add((m.magnitude, $"{p.Kind} {p.Id} {m.magnitude * 100f:0.0} cm (height {m.y * 100f:+0.0;-0.0})")); } }
                big.Sort((x, y) => y.d.CompareTo(x.d)); foreach (var p in crib) trAt[p] = p.Mid;
                log.AppendLine($"TRACE seed {seed} {tr.Kind} {tr.Id} | {now:0.00} s | {up * 100f:0.0} cm over its lowest ({lowest * 100f:0.0}) | ends {ea * 100f:+0.0;-0.0} / {eb * 100f:+0.0;-0.0} | {bodies.InsideOf(tr) * 100f:0.0} cm inside another | awake {bodies.Of(tr)?.Awake} | {now - trT:0.00} s since the line before; {c} others moved over 1 cm{(c > 0 ? ": " + string.Join(", ", big.GetRange(0, Mathf.Min(3, big.Count)).ConvertAll(x => x.s)) : "")}");
                trUp = up; trT = now;
            }
            float inside = 0f, insideAny = 0f, hang = 0f; string inWho = "", hangWho = ""; float t = 0f;
            for (int min = 1; min <= 40; min++)
            {
                for (int k = 0; k < 600; k++)
                {
                    w.Step(0.1f, Vector2.zero, 0f); bodies.AfterModelStep(); bodies.Sync();
                    for (int f = 0; f < 5; f++) { bodies.Fixed(0.02f); rise.Step(t + (f + 1) * 0.02f, w.Pieces.Contains); low.Step(t + (f + 1) * 0.02f, w.Pieces.Contains); Trace(t + (f + 1) * 0.02f); }
                    t += 0.1f;
                    if (k % 5 != 0) continue;
                    foreach (var p in crib)
                    {
                        if (!w.Pieces.Contains(p)) continue;
                        rw.Check(p, t / 60f);
                    }
                    float d = bodies.Deepest(out var dw, true); if (d > inside) { inside = d; inWho = $"{dw} at {t / 60f:0.0} min"; }
                    insideAny = Mathf.Max(insideAny, bodies.Deepest(out _));
                    // hanging: a frozen piece over 2 cm above what holds it (a neighbour that should have woken it did not)
                    foreach (var b in bodies.List) if (b.Frozen) { float g = b.GapBelow(1f); if (g > hang) { hang = g; hangWho = $"{b.Kind} {b.P.Id} at {t / 60f:0.0} min"; } }
                }
                int burning = 0, awake = 0; foreach (var p in w.Pieces) if (p.AnyBurning) burning++; foreach (var b in bodies.List) if (b.Awake) awake++;
                log.AppendLine($"{min,2} min | {w.Pieces.Count,2} left | {burning,2} burning | {awake,2} awake | top {Top():0.00} | woken {bodies.Rest.Woken} | pushed up by the simulation {bodies.UpBySim} (most {bodies.UpSimMaxM:0.000} m)");
                if (w.Pieces.Count == 0 || burning == 0 && min > 3) break;
            }
            log.AppendLine($"MODE {mode} SEED {seed} {rise.Line}"); foreach (var o in rise.Told) log.AppendLine($"MODE {mode} SEED {seed} rises POP: {o}");
            // each piece the old way and the new: the highest it rose over its lowest, and what of it was counted as a pop (0: a tip or carried)
            float Of(Dictionary<WoodPiece, float> d, WoodPiece p) => d.TryGetValue(p, out float v) ? v : 0f; int small = 0; foreach (var p in crib) { float h = Mathf.Max(Of(rise.HighOf, p), Of(low.HighOf, p)); if (h <= WoodRise.RiseM) { small++; continue; } log.AppendLine($"MODE {mode} SEED {seed} PIECE {p.Kind} {p.Id}: rose {h:0.000} m at most; pop counted the old way {Of(low.PopOf, p):0.000}, the new way {Of(rise.PopOf, p):0.000}"); }
            log.AppendLine($"MODE {mode} SEED {seed} PIECES {small} of {crib.Count} never rose over 2 cm; old way {(low.Fail ? "RED" : "green")} (pops {low.Pops}, most {low.PopMax:0.000}), new way {(rise.Fail ? "RED" : "green")} (pops {rise.Pops}, most {rise.PopMax:0.000})");
            log.AppendLine($"MODE {mode} SEED {seed} by the rule before CRIB-1: {(rw.Fail ? "FAIL" : "PASS")}, {rw.Line}");
            log.AppendLine($"MODE {mode} SEED {seed} settled inside each other most {inside:0.000} m ({inWho}); while awake most {insideAny:0.000} m; most hanging {hang:0.000} m ({hangWho}); woken {bodies.Rest.Woken}");
            Debug.Log("CRIB PROBE\n" + log);
            Assert.That(rise.Fail, Is.False, "a pop over 3 cm: " + rise.PopWho + "\n" + log);
            Assert.That(inside, Is.LessThanOrEqualTo(0.06f), "a settled piece over 6 cm inside another (the guard): " + inWho + "\n" + log);
        }
    }
}
