using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using GrandEngine.Raider4Bench;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace GrandEngine.Tests
{
    // RAID-1: the four-legged raider moved by rules (Raider4Rig).
    public class Raider4Tests
    {
        Raider4Rig rig;
        static GameObject Model => AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Art/Raider4/Raider4_s0_v04_spike.fbx");

        [SetUp] public void Up() { Knobs.Reload(); Raider4Pieces.Clear(); rig = Raider4Rig.Make(Model, Vector3.zero); }
        [TearDown] public void Down() { if (rig) Object.DestroyImmediate(rig.gameObject); Raider4Pieces.Clear(); Knobs.Reload(); }

        // RAID-5: the steel skin is on every part, only the eye glows, the death pieces keep it, and the knob gives the red model back
        [Test]
        public void Skin_IsOnEveryPart_OnlyTheEyeGlows_AndTheKnobTurnsItOff()
        {
            int eyes = 0;
            foreach (var r in rig.body.GetComponentsInChildren<MeshRenderer>()) foreach (var m in r.sharedMaterials)
            {
                if (m.name.Contains("eye")) { eyes++; Assert.Greater(m.GetColor("_EmissionColor").maxColorComponent, 1f, "the eye glows"); }
                else Assert.AreEqual("GrandEngine/Raider4Skin", m.shader.name, r.name + " wears the steel skin (so it cannot glow)");
            }
            Assert.AreEqual(1, eyes, "one glowing eye");
            var leg = rig.legs[0].u.GetComponentInChildren<MeshRenderer>(); rig.Die();
            Assert.AreEqual("GrandEngine/Raider4Skin", leg.sharedMaterial.shader.name, "a death piece keeps the skin");
            Knobs.Set("raider4_skin", 0f); var red = Raider4Rig.Make(Model, Vector3.right * 9f);
            try { foreach (var r in red.body.GetComponentsInChildren<MeshRenderer>()) foreach (var m in r.sharedMaterials) Assert.AreNotEqual("GrandEngine/Raider4Skin", m.shader.name, "knob 0 = the model as made"); }
            finally { Object.DestroyImmediate(red.gameObject); }
        }

        [Test]
        public void LegSolve_ReachesInside_ClampsOutside()
        {
            float L1 = 0.9f, L2 = 1.1f;
            var t = new Vector2(1.2f, -0.6f);
            float s = Raider4Rig.SolvePlane(L1, L2, t, out var knee, out var foot);
            Assert.Less(s, 1f); Assert.AreEqual(t.x, foot.x, 1e-3f); Assert.AreEqual(t.y, foot.y, 1e-3f);
            Assert.AreEqual(L1, knee.magnitude, 1e-3f, "upper bone length kept"); Assert.AreEqual(L2, (foot - knee).magnitude, 1e-3f, "lower bone length kept");
            Assert.Greater(knee.y, Vector2.Lerp(Vector2.zero, foot, knee.x / foot.x).y, "the knee bends up");
            s = Raider4Rig.SolvePlane(L1, L2, new Vector2(3f, -1f), out knee, out foot);
            Assert.Greater(s, 1f, "the target is out of reach");
            Assert.LessOrEqual(foot.magnitude, (L1 + L2) * 0.9995f, "clamped to the reach");
            Assert.AreEqual(Mathf.Atan2(-1f, 3f), Mathf.Atan2(foot.y, foot.x), 1e-3f, "clamped along the line to the target");
            Assert.AreEqual(L2, (foot - knee).magnitude, 1e-3f);
        }

        [Test]
        public void TheModel_HasItsParts_AndTheFeetStartOnTheGround()
        {
            Assert.AreEqual(20, rig.body.GetComponentsInChildren<MeshRenderer>().Length, "20 rigid parts");
            foreach (var L in rig.legs) Assert.AreEqual(0f, rig.TipWorld(L).y, 0.03f, L.tag + " tip on the ground");
            Assert.Greater(rig.TipWorld(rig.FL).z, rig.TipWorld(rig.BL).z, "front legs at +z");
        }

        [Test]
        public void Walk_1p5_NoTwoNeighbourLegsInTheAir()
        {
            rig.Speed = 1.5f; int stepsBefore = 0; float dt = 1f / 60f;
            for (int i = 0; i < 60 * 8; i++)
            {
                rig.Turn = i > 120 && i < 240 ? 40f : 0f;
                rig.Step(dt);
                Assert.IsFalse(rig.Gallop);
                foreach (var L in rig.legs) foreach (var a in L.adj) Assert.IsFalse(L.inAir && a.inAir, $"{L.tag} and {a.tag} both up at frame {i}");
                foreach (var L in rig.legs) if (!L.inAir) Assert.AreEqual(0f, rig.TipWorld(L).y, 0.05f, "a stance foot stays down");
            }
            Assert.Greater(rig.Steps, stepsBefore + 10, "it walks");
            Assert.Greater(rig.Pos.magnitude, 9f, "1.5 m/s for 8 s");
        }

        [Test]
        public void Gallop_5_On_StretchUnder0p95()
        {
            float dt = 1f / 60f;
            for (int i = 0; i < 60 * 6; i++) { rig.Speed = Mathf.Min(5f, i * dt * 4f); rig.Step(dt); }
            Assert.IsTrue(rig.Gallop); Assert.Greater(rig.GallopMix, 0.9f);
            Assert.Less(rig.MaxStretch, 0.95f, "largest leg stretch");
        }

        [Test]
        public void Stab_HitsTheTargetGround_AfterTheWindup()
        {
            var t = new GameObject("t").transform; t.position = new Vector3(0.6f, 0f, 1.8f); rig.Target = t;
            int hits = 0; Vector3 at = default; rig.OnStabHit += p => { hits++; at = p; };
            Assert.IsTrue(rig.Stab());
            float dt = 1f / 60f, wu = Knobs.Get("raider4_stab_windup_s", 0.3f);
            for (float s = 0f; s < wu - 0.02f; s += dt) rig.Step(dt);
            Assert.AreEqual(0, hits, "no hit during the windup");
            for (int i = 0; i < 60 && rig.Stabbing; i++) rig.Step(dt);
            Assert.AreEqual(1, hits); Assert.Less(Vector3.Distance(new Vector3(at.x, 0f, at.z), new Vector3(0.6f, 0f, 1.8f)), 0.25f, "the tip lands at the target");
            Object.DestroyImmediate(t.gameObject);
        }

        [Test]
        public void Death_PiecesEqualParts_NeverOverTheCap()
        {
            Knobs.Set("ring1_enemy_break_on", 0f); // FUN-1: the RAID-3 rule, every part loose (break on: Fun1Tests)
            Assert.AreEqual(20, rig.Die()); Assert.AreEqual(20, Raider4Pieces.Count);
            Knobs.Set("raider4_piece_cap", 30f);
            var r2 = Raider4Rig.Make(Model, new Vector3(5f, 0f, 0f));
            r2.Die();
            Assert.AreEqual(30, Raider4Pieces.Count, "the oldest went first");
            Object.DestroyImmediate(r2.gameObject);
        }

        [Test]
        public void Step_50RigsAt5_AllocatesNothing_AfterWarmUp()
        {
            var rigs = new Raider4Rig[50];
            for (int i = 0; i < 50; i++) { rigs[i] = Raider4Rig.Make(Model, new Vector3((i % 10) * 4f, 0f, (i / 10) * 4f)); rigs[i].Speed = 5f; }
            float dt = 1f / 60f;
            for (int f = 0; f < 30; f++) foreach (var r in rigs) r.Step(dt); // warm-up
            var sw = System.Diagnostics.Stopwatch.StartNew();
            for (int f = 0; f < 300; f++) foreach (var r in rigs) r.Step(dt); // 5 s at 60 fps
            sw.Stop();
            Debug.Log($"RAIDER4 PERF 50 rigs at 5 m/s: {sw.Elapsed.TotalMilliseconds / 300.0:0.000} ms a frame (edit mode)");
            Assert.That(() => { for (int f = 0; f < 60; f++) foreach (var r in rigs) r.Step(dt); }, Is.Not.AllocatingGCMemory(), "no allocation in Step");
            Assert.That(() => { var junk = new byte[64]; junk[1] = 1; }, Is.AllocatingGCMemory(), "control: the check does see an allocation");
            foreach (var r in rigs) Object.DestroyImmediate(r.gameObject);
        }

        [Test]
        public void Body_FollowsTheHost_ItNeverMovesOnItsOwn()
        {
            var host = new GameObject("host");
            var b = Raider4Body.Attach(host);
            Assert.IsNotNull(b, "the model loads from Resources"); Assert.AreSame(host.transform, b.Rig.transform.parent, "the rig is a child of the host");
            foreach (var L in b.Rig.legs) Assert.AreEqual(0f, b.Rig.TipWorld(L).y, 0.03f, "tips read through the Resources copy too");
            int hits = 0; b.OnStabHit += p => hits++;
            float dt = 1f / 60f; var p0 = Vector3.zero;
            for (int f = 0; f < 120; f++)
            {
                var at = p0 + Vector3.forward * (2f * f * dt);
                b.SetMove(at, 0f, 2f, 0f, null); b.Tick(dt);
                Assert.Less(Vector3.Distance(b.Rig.Pos, new Vector3(at.x, 0f, at.z)), 1e-3f, "the rig is where the host put it");
            }
            Assert.Greater(b.Rig.Steps, 4, "it walks under the host's move");
            b.SetMove(b.Rig.Pos, 0f, 0f, 0f, null); for (int f = 0; f < 30; f++) b.Tick(dt);
            var still = b.Rig.Pos; for (int f = 0; f < 30; f++) b.Tick(dt);
            Assert.AreEqual(0f, Vector3.Distance(still, b.Rig.Pos), 1e-4f, "no host move, no rig move (Speed is only the gait)");
            b.SetMove(new Vector3(40f, 0f, 0f), 90f, 0f, 0f, null); b.Tick(dt);
            Assert.Less(Vector3.Distance(b.Rig.Pos, new Vector3(40f, 0f, 0f)), 1e-3f, "a jump snaps"); Assert.AreEqual(0, b.Rig.AirCount, "feet planted after a snap");
            Assert.IsTrue(b.Stab()); for (int f = 0; f < 60; f++) b.Tick(dt);
            Assert.AreEqual(1, hits, "the stab hit comes through the body");
            Assert.AreEqual(10, b.Die(), "FUN-1: plates and lantern ride on their part (20 with ring1_enemy_break_on 0: Death_PiecesEqualParts)"); Assert.IsTrue(b.Dead); Assert.AreEqual(0, b.Die(), "dies once");
            Object.DestroyImmediate(host);
        }
    }
}
