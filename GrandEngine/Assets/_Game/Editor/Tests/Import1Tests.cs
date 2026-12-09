using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // IMPORT-1 (Coder 3): Art's ART-2 models behind ring1_art_props (ships 0). Every file loads at Art's size on the ground, knob 0
    // keeps the grey boxes, the views swap, the campfire shows lit / low / out, and the start trees (ring1_zero_wood_*) stand in their band.
    public class Import1Tests
    {
        static readonly Vector2Int O = new Vector2Int(0, -420);
        readonly List<GameObject> objs = new List<GameObject>();

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); BaseArt.ClearCache(); ViewCull.Off(); Building.SleepOn = false;
            FieldBurner.Reset(); Campfire.Reset(); Bench.Reset(); Heat.Points.Clear(); Stove.Stoves.Clear(); HomeHeat.I = null;
        }
        [TearDown] public void Down()
        {
            foreach (var v in Object.FindObjectsByType<View>(FindObjectsSortMode.None)) if (v) objs.Add(v.gameObject);
            foreach (var o in objs) if (o) Object.DestroyImmediate(o);
            objs.Clear(); Ring1.OnForTest = -1; Start1.OnForTest = -1; Start1.Saved = -1;
            Grid.Clear(); FieldBurner.Reset(); Campfire.Reset(); Bench.Reset(); Heat.Points.Clear(); Stove.Stoves.Clear(); HomeHeat.I = null;
            Gather.Spots.Clear(); OrePatches.Clear(); Knobs.Reload(); BaseArt.ClearCache(); Building.SleepOn = true;
            FreshStatics.End();
        }

        static void PropsOn(bool on = true) => Knobs.Set("ring1_art_props", on ? 1f : 0f);
        static void Draw(View v) => typeof(View).GetMethod("Frame", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(v, new object[] { 0.05f });
        static Bounds Rb(GameObject g)
        {
            var rs = System.Array.FindAll(g.GetComponentsInChildren<Renderer>(true), r => !(r is ParticleSystemRenderer)); var b = rs[0].bounds;
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return b;
        }
        GameObject Hold(GameObject g) { objs.Add(g); return g; }

        // Art's sizes from the import list (x, y = Blender's floor axes, h = height); the floor axes may swap with the turn
        static readonly (string name, float a, float b, float h)[] Sizes =
        {
            ("CoalHeapA", 1.77f, 1.76f, 0.50f), ("DeadTreeA", 1.29f, 1.24f, 3.00f), ("DeadTreeB", 2.52f, 2.28f, 2.60f), ("DeadTreeC", 2.63f, 2.37f, 0.70f),
            ("LogPileA", 2.33f, 1.49f, 0.70f), ("OreRockA", 1.15f, 1.66f, 1.20f), ("OreRockB", 0.93f, 1.27f, 1.20f), ("RationA", 0.28f, 0.27f, 0.30f),
            ("ScrapChunkA", 1.38f, 1.35f, 0.55f), ("ScrapChunkB", 1.11f, 1.16f, 0.40f), ("ScrapChunkC", 0.78f, 1.42f, 0.70f), ("SupplyCrateA", 0.93f, 1.60f, 0.80f),
            ("BenchA", 0.68f, 1.70f, 1.10f), ("SledgeA", 0.89f, 2.27f, 0.43f) /* 2.27 with the tow bar out front; the list says 2.05 */, ("FieldBurnerA", 0.73f, 0.65f, 0.90f), ("DrillA", 2.43f, 2.54f, 2.60f), ("CampfireA", 1.41f, 1.24f, 0.36f),
        };

        [Test] public void EachModelLoadsOnTheGroundAtArtsSize()
        {
            PropsOn();
            foreach (var (name, a, b, h) in Sizes)
            {
                var root = Hold(new GameObject("t")); root.transform.position = new Vector3(5f, 0f, 7f);
                var g = PropArt.Make(PropArt.Gather, name, root.transform); Assert.IsNotNull(g, name + " loads");
                foreach (var r in g.GetComponentsInChildren<Renderer>(true)) Assert.IsNotNull(r.sharedMaterial, name + " has a material");
                Assert.IsEmpty(g.GetComponentsInChildren<Collider>(true), name + " carries no collider");
                var bb = Rb(g); float lo = Mathf.Min(a, b), hi = Mathf.Max(a, b), w0 = Mathf.Min(bb.size.x, bb.size.z), w1 = Mathf.Max(bb.size.x, bb.size.z);
                Assert.AreEqual(h, bb.size.y, 0.2f, name + " height"); Assert.AreEqual(lo, w0, 0.2f, name + " short side"); Assert.AreEqual(hi, w1, 0.2f, name + " long side");
                Assert.AreEqual(0f, bb.min.y, 0.15f, name + " stands on the ground");
            }
        }

        [Test] public void KnobZeroIsTheGreyBoxes()
        {
            Ring1.OnForTest = 1; PropsOn(false);
            var f = Campfire.Make(O); var fv = Views.Get(f.id); Assert.IsNotNull(fv.transform.Find("Flame")); Assert.IsNull(fv.transform.Find("Art_CampfireA"));
            var bn = Bench.Make(O + new Vector2Int(4, 0)); Assert.IsNotNull(Views.Get(bn.id).transform.Find("Block"));
            var bu = FieldBurner.Make(O + new Vector2Int(8, 0)); Assert.IsNotNull(Views.Get(bu.id).transform.Find("Drum"));
            var d = BurnerDrill.Make(O + new Vector2Int(12, 0), 0); Assert.IsNotNull(Views.Get(d.id).transform.Find("Frame"));
        }

        [Test] public void KnobOneSwapsTheBuildings()
        {
            Ring1.OnForTest = 1; PropsOn();
            var f = Campfire.Make(O); var fv = Views.Get(f.id); Assert.IsNotNull(fv.transform.Find("Art_CampfireA")); Assert.IsNull(fv.transform.Find("Stone"));
            var bn = Bench.Make(O + new Vector2Int(4, 0)); var bv = Views.Get(bn.id); Assert.IsNull(bv.transform.Find("Block")); Assert.IsNotNull(bv.transform.Find("Blocker").GetComponent<Collider>(), "an unseen collider round the bench");
            var bu = FieldBurner.Make(O + new Vector2Int(8, 0)); Assert.IsNotNull(Views.Get(bu.id).transform.Find("Art_FieldBurnerA"));
            var d = BurnerDrill.Make(O + new Vector2Int(12, 0), 0); var dv = Views.Get(d.id); Assert.IsNotNull(dv.transform.Find("Art_DrillA")); Draw(dv);
            Knobs.Set("ring1_prop_bench", 0f);
            var bn2 = Bench.Make(O + new Vector2Int(20, 0)); Assert.IsNotNull(Views.Get(bn2.id).transform.Find("Block"), "one part's knob falls back alone");
        }

        [Test] public void CampfireLitLowOut()
        {
            Ring1.OnForTest = 1; PropsOn();
            var f = Campfire.Make(O); var v = Views.Get(f.id);
            var flame = v.GetComponentInChildren<ParticleSystem>(true); var glow = v.GetComponentInChildren<Light>(true);
            Assert.IsNotNull(flame); Assert.IsNotNull(glow);
            f.Take(OreType.Wood, f.origin); f.Take(OreType.Wood, f.origin); f.Take(OreType.Wood, f.origin); f.Take(OreType.Wood, f.origin);
            f.on = true; f.burnLeft = Campfire.BurnS; Draw(v);
            Assert.IsTrue(f.Lit, "lit"); { Assert.IsTrue(glow.enabled, "lit: light"); Assert.IsTrue(flame.isEmitting, "lit: flame"); }
            f.on = false; Draw(v);
            Assert.IsFalse(f.Lit); Assert.IsFalse(glow.enabled, "out: no light"); Assert.IsFalse(flame.isEmitting, "out: no flame");
        }

        static void Tick(GatherView v) => typeof(GatherView).GetMethod("Update", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(v, null); // SendMessage won't run in edit mode

        [Test] public void StartTreeHasATrunkColliderUntilFelled()
        {
            Ring1.OnForTest = 1; Start1.OnForTest = 1; Gather.Seed(31);
            var v = GatherView.Make(Hold(new GameObject("w")).transform);
            Tick(v); int i = Gather.Spots.FindIndex(s => s.kind == Gather.Kind.Snag);
            var col = v.transform.GetChild(i).Find("TrunkCol"); Assert.IsNotNull(col); Assert.IsInstanceOf<CapsuleCollider>(col.GetComponent<Collider>());
            Assert.IsTrue(col.gameObject.activeInHierarchy, "standing: solid");
            Gather.Spots[i].left.Clear(); Gather.Version++; Tick(v);
            Assert.IsFalse(col.gameObject.activeInHierarchy, "felled: gone");
        }


        [Test] public void StartTreesStandInTheirBand()
        {
            Ring1.OnForTest = 1; Start1.OnForTest = 1;
            Knobs.Set("ring1_zero_wood_n", 0); Gather.Seed(31); int before = Gather.Spots.Count; var first = Gather.Spots.ConvertAll(s => s.pos);
            Knobs.Set("ring1_zero_wood_n", 20); Knobs.Set("ring1_zero_wood_min_m", 10); Knobs.Set("ring1_zero_wood_max_m", 24); Gather.Seed(31);
            Assert.AreEqual(before + 20, Gather.Spots.Count, "20 more trees");
            for (int i = 0; i < before; i++) Assert.AreEqual(first[i], Gather.Spots[i].pos, "the scatter before them stays as it was");
            for (int i = before; i < Gather.Spots.Count; i++)
            {
                var s = Gather.Spots[i]; Assert.AreEqual(Gather.Kind.Snag, s.kind, "an axe tree");
                var d = s.pos - Start1.FirePos; d.y = 0f; Assert.That(d.magnitude, Is.InRange(9.9f, 24.1f), "in the band");
            }
        }
    }
}
