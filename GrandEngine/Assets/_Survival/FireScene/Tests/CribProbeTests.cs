using System.Collections.Generic;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GE.Survival.FireScene.Tests
{
    // FIRE2-REST crib (the Lead 12-12): the gate's log cabin built on flat snow with the bodies alone (no scene), lit, burned down.
    // Asserted: no piece's middle rises over 2 cm after the crib settled. Logged, not asserted: how deep settled pieces sit inside
    // each other (measured on the colliders; up to ~3 cm while the whole crib is awake at once, see the report)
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
        WoodPiece Put(string kind, Vector3 at, Vector3 dir)
        {
            float len = Len(kind); var p = w.Make(kind, 0.1f, at - dir * len * 0.5f, at + dir * len * 0.5f); float y = Top() + p.R + WoodBodies.DropM;
            p.A.y = p.B.y = y; p.Layout(); w.Pieces.Add(p); bodies.Sync(); bodies.Put(p, false); bodies.Put(p, true); return p;
        }
        void Settle(float maxS = 10f)
        {
            for (float t = 0f; t < maxS; t += 0.02f) { bodies.Fixed(0.02f); bool any = false; foreach (var b in bodies.List) if (b.Awake) any = true; if (!any) return; }
        }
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

        [Test]
        public void ACribBurnsDownWithoutRising()
        {
            var at = Vector3.zero; var fx = Vector3.forward; var fz = Vector3.right; var crib = new List<WoodPiece>();
            for (int layer = 0; layer < 11; layer++)
            {
                if (layer == 1) Tinder(crib, at, fx, fz);
                string kind = layer < 6 ? "log" : "branch"; var along = layer % 2 == 0 ? fx : fz; var across = layer % 2 == 0 ? fz : fx;
                crib.Add(Put(kind, at + across * 0.17f, along)); Settle(); crib.Add(Put(kind, at - across * 0.17f, along)); Settle();
            }
            var log = new System.Text.StringBuilder();
            log.AppendLine($"crib built: top {Top():0.00} m, settled inside each other {bodies.Deepest(out var who0, true):0.000} m ({who0})");
            var low = new Dictionary<WoodPiece, float>(); foreach (var p in crib) low[p] = p.Mid.y;
            foreach (var p in crib) if (p.Kind == "twig") { w.Light(p, p.Mid, true); break; }
            int rises = 0; float rose = 0f, inside = 0f, insideAny = 0f; string roseWho = "", inWho = ""; float t = 0f;
            for (int min = 1; min <= 40; min++)
            {
                for (int k = 0; k < 600; k++)
                {
                    w.Step(0.1f, Vector2.zero, 0f); bodies.AfterModelStep(); bodies.Sync();
                    for (int f = 0; f < 5; f++) bodies.Fixed(0.02f);
                    t += 0.1f;
                    if (k % 5 != 0) continue;
                    foreach (var p in crib)
                    {
                        if (!w.Pieces.Contains(p)) continue;
                        float y = p.Mid.y; if (y > low[p] + 0.02f) { rises++; if (y - low[p] > rose) { rose = y - low[p]; roseWho = $"{p.Kind} {p.Id} at {t / 60f:0.0} min"; } } if (y < low[p]) low[p] = y;
                    }
                    float d = bodies.Deepest(out var dw, true); if (d > inside) { inside = d; inWho = $"{dw} at {t / 60f:0.0} min"; }
                    insideAny = Mathf.Max(insideAny, bodies.Deepest(out _));
                }
                int burning = 0, awake = 0; foreach (var p in w.Pieces) if (p.AnyBurning) burning++; foreach (var b in bodies.List) if (b.Awake) awake++;
                log.AppendLine($"{min,2} min | {w.Pieces.Count,2} left | {burning,2} burning | {awake,2} awake | top {Top():0.00} | woken {bodies.Rest.Woken} | pushed up by the simulation {bodies.UpBySim} (most {bodies.UpSimMaxM:0.000} m)");
                if (w.Pieces.Count == 0 || burning == 0 && min > 3) break;
            }
            log.AppendLine($"rises over 2 cm {rises} (most {rose:0.000} m {roseWho}); settled inside each other most {inside:0.000} m ({inWho}); while awake most {insideAny:0.000} m");
            Debug.Log("CRIB PROBE\n" + log);
            Assert.That(rose, Is.LessThanOrEqualTo(0.02f), "a piece rose: " + roseWho + "\n" + log);
        }
    }
}
