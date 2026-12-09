using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // ART-IN-1 (Coder 3): Art's five base models behind ring1_art_base (ships 0) and one knob each. Each loads, stands on the
    // ground at Art's size and facing, each driven node follows its value, and knob 0 gives today's grey boxes.
    public class ArtIn1Tests
    {
        static readonly Vector2Int O = new Vector2Int(0, -400);
        readonly List<GameObject> objs = new List<GameObject>();

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); Knobs.Reload(); BaseArt.ClearCache(); ViewCull.Off(); Building.SleepOn = false;
            HomeHeat.I = null; Hopper.I = null;
        }
        [TearDown] public void Down()
        {
            foreach (var v in Object.FindObjectsByType<View>(FindObjectsSortMode.None)) if (v) objs.Add(v.gameObject);
            foreach (var o in objs) if (o) Object.DestroyImmediate(o);
            objs.Clear(); Ring1.OnForTest = -1;
            Grid.Clear(); Knobs.Reload(); BaseArt.ClearCache(); Building.SleepOn = true; HomeHeat.I = null; Hopper.I = null;
            Ring1.BunkUse = Ring1.ScrapMake = Ring1.BunkArt = Ring1.ScrapArt = null; BaseArt.PickTip = null;
            FreshStatics.End();
        }

        static void ArtOn(bool on = true) => Knobs.Set("ring1_art_base", on ? 1f : 0f);
        static void Draw(View v) => typeof(View).GetMethod("Frame", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(v, new object[] { 0.05f });
        static Bounds Rb(GameObject g)
        {
            var rs = g.GetComponentsInChildren<Renderer>(true); var b = rs[0].bounds;
            foreach (var r in rs) b.Encapsulate(r.bounds);
            return b;
        }
        GameObject Hold(GameObject g) { objs.Add(g); return g; }

        // ---- every file is there and gives a model with its atlas material ----
        [Test] public void EachModelLoadsWithItsAtlas()
        {
            ArtOn();
            var parts = new[] { (BaseArt.HomeHeat, BaseArt.HomeHeatRes, "atlas_512"), (BaseArt.Hopper, BaseArt.HopperRes, "atlas_512"), (BaseArt.Bunk, BaseArt.BunkRes, "atlas_512"), (BaseArt.Scrap, BaseArt.ScrapRes, "atlas_256"), (BaseArt.Pick, BaseArt.PickRes, "atlas_128") };
            foreach (var (part, res, atlas) in parts)
            {
                var root = Hold(new GameObject("t"));
                var g = BaseArt.Make(part, res, atlas, root.transform);
                Assert.IsNotNull(g, res + " loads");
                foreach (var r in g.GetComponentsInChildren<Renderer>(true))
                {
                    var m = r.sharedMaterial; Assert.IsNotNull(m, res);
                    Assert.AreEqual("Universal Render Pipeline/Lit", m.shader.name, res);
                    Assert.IsNotNull(m.GetTexture("_BaseMap"), res + " has its atlas");
                    StringAssert.Contains(atlas, m.GetTexture("_BaseMap").name, res);
                }
            }
            Assert.IsNotNull(Resources.Load<Texture2D>(BaseArt.HomeHeatRes + "_atlas_512_out"));
            Assert.IsNotNull(Resources.Load<Texture2D>(BaseArt.HomeHeatRes + "_emit_512"));
        }

        // ---- on the ground, Art's size, upright (the Z-up import is turned by the FBX root) ----
        [Test] public void EachModelStandsOnTheGroundAtArtsSize()
        {
            ArtOn();
            void Check(string part, string res, string atlas, Vector3 size, float floor = 0.03f)
            {
                var root = Hold(new GameObject("t")); root.transform.position = new Vector3(5f, 0f, 7f);
                var g = BaseArt.Make(part, res, atlas, root.transform); var b = Rb(g);
                Assert.AreEqual(0f, b.min.y, floor, res + " stands on the ground: min y " + b.min.y);
                Assert.AreEqual(size.x, b.size.x, 0.05f, res + " x " + b.size); Assert.AreEqual(size.y, b.size.y, 0.05f, res + " height " + b.size); Assert.AreEqual(size.z, b.size.z, 0.05f, res + " z " + b.size);
                Assert.AreEqual(5f, b.center.x, size.x * 0.1f, res + " centred on its spot"); Assert.AreEqual(7f, b.center.z, size.z * 0.1f, res + " centred on its spot");
            }
            Check(BaseArt.HomeHeat, BaseArt.HomeHeatRes, "atlas_512", new Vector3(1.578f, 1.888f, 1.6f));
            Check(BaseArt.Hopper, BaseArt.HopperRes, "atlas_512", new Vector3(0.93f, 1.254f, 0.95f));
            Check(BaseArt.Bunk, BaseArt.BunkRes, "atlas_512", new Vector3(1.245f, 1.64f, 2.1f));
            Check(BaseArt.Scrap, BaseArt.ScrapRes, "atlas_256", new Vector3(2.4f, 0.963f, 2.291f));
        }

        // ---- knob 0: today's grey boxes exactly; one model's knob 0 puts only that one back ----
        [Test] public void KnobZeroIsTheGreyBoxes()
        {
            ArtOn(false);
            var h = HomeHeat.Make(O); var hv = (HomeHeatView)Views.Get(h.id);
            Assert.IsNull(hv.Art); Assert.IsNotNull(hv.transform.Find("HomeHeat"), "grey box"); Assert.IsNotNull(hv.transform.Find("HomeHeatEmber"));
            Assert.AreEqual(new Vector3(0f, 1.4f, 0f), hv.SmokeOff, "smoke where it was");
            var hop = Hopper.Make(O + new Vector2Int(5, 0), 0);
            var cv = Views.Get(hop.id); Assert.IsInstanceOf<ChestView>(cv); Assert.AreEqual(new Vector3(1.6f, 1.8f, 1.6f), cv.transform.localScale);
            var hand = Hold(new GameObject("hand")); Assert.IsNull(BaseArt.MakePick(hand.transform, hand.transform), "no pick");
            Assert.IsNull(BaseArt.Make(BaseArt.Bunk, BaseArt.BunkRes, "atlas_512", hand.transform));
        }
        [Test] public void OneModelKnobFallsBackAlone()
        {
            ArtOn(); Knobs.Set("ring1_art_hopper", 0f);
            var hop = Hopper.Make(O, 0); Assert.IsInstanceOf<ChestView>(Views.Get(hop.id), "the hopper alone is a grey box");
            var h = HomeHeat.Make(O + new Vector2Int(6, 0)); Assert.IsNotNull(((HomeHeatView)Views.Get(h.id)).Art, "the home heat still has its model");
        }

        // ---- home heat: the fuel needle, lit / out atlas swap, the light at the fire mouth, the smoke at HH_Smoke ----
        [Test] public void HomeHeatNeedleFollowsTheFuel()
        {
            ArtOn();
            var h = HomeHeat.Make(O); var v = (HomeHeatView)Views.Get(h.id);
            Assert.IsNotNull(v.Art); Assert.IsNull(v.transform.Find("HomeHeat"), "no grey box under the model");
            var n = v.Needle; Assert.IsNotNull(n); Assert.AreEqual("HH_FuelNeedle", n.name);
            Vector3 Tip() => n.position + n.rotation * Vector3.forward * 0.2f; // the needle's length runs along its +Z (Z-up inside)
            h.items.Clear(); h.burnLeft = 0f; Draw(v); var empty = Tip(); var emptyUp = n.rotation * Vector3.forward;
            while (h.Coal < h.StoveCap) h.items.Add(OreType.Coal); h.burnLeft = h.StoveBurnS; Draw(v); var full = Tip(); var fullUp = n.rotation * Vector3.forward;
            Assert.AreEqual(160f, Vector3.Angle(emptyUp, fullUp), 2f, "empty to full sweeps 160 degrees");
            Assert.Less(Mathf.Abs(emptyUp.z), 0.05f, "it turns on the dial's face (no tilt out of it)");
            Assert.Less(empty.x, full.x, "empty leans left (-X), full right, as the grey dial did");
            h.items.Clear(); h.burnLeft = h.StoveBurnS * 0.5f * (h.StoveCap + 1); Draw(v);
            Assert.AreEqual(0f, Vector3.Angle(Vector3.up, n.rotation * Vector3.forward), 3f, "half full stands straight up");
        }
        [Test] public void HomeHeatLitAndOut()
        {
            ArtOn();
            var h = HomeHeat.Make(O); var v = (HomeHeatView)Views.Get(h.id);
            var r = v.Art.GetComponentsInChildren<Renderer>(true);
            var lamp = v.GetComponentInChildren<Light>(true); var ember = v.transform.Find("HomeHeatEmber").gameObject;
            h.on = true; h.burnLeft = 10f; Assert.IsTrue(h.Lit); Draw(v);
            foreach (var x in r) { StringAssert.EndsWith("atlas_512", x.sharedMaterial.GetTexture("_BaseMap").name); Assert.IsTrue(x.sharedMaterial.IsKeywordEnabled("_EMISSION"), "the mask glows"); }
            Assert.IsTrue(lamp.enabled); Assert.IsTrue(ember.activeSelf, "WeatherLights sees it lit");
            h.burnLeft = 0f; h.items.Clear(); Assert.IsFalse(h.Lit); Draw(v);
            foreach (var x in r) { StringAssert.EndsWith("atlas_512_out", x.sharedMaterial.GetTexture("_BaseMap").name); Assert.IsFalse(x.sharedMaterial.IsKeywordEnabled("_EMISSION"), "out: no glow"); }
            Assert.IsFalse(lamp.enabled); Assert.IsFalse(ember.activeSelf);
            var mouth = BaseArt.Node(v.Art.transform, "HH_FireMouth");
            Assert.Less(Vector3.Distance(lamp.transform.position, mouth.position), 0.5f, "the light is at the fire mouth");
            var smoke = BaseArt.Node(v.Art.transform, "HH_Smoke");
            Assert.Less(Vector3.Distance(v.transform.TransformPoint(v.SmokeOff), smoke.position), 0.01f, "the smoke comes from HH_Smoke");
            Assert.Greater(v.SmokeOff.y, 1.8f, "at the chimney top");
        }

        // ---- hopper: fill grows up from the floor, hidden empty, tinted by the ore; the belt-out faces Front ----
        [Test] public void HopperFillFollowsTheLoad()
        {
            ArtOn();
            var hop = Hopper.Make(O, 0); var v = Views.Get(hop.id) as HopperView;
            Assert.IsNotNull(v, "a HopperView"); Assert.IsNotNull(v.Art); Assert.IsNotNull(v.Fill); Assert.IsNotNull(v.PourIn);
            Draw(v); Assert.IsFalse(v.Fill.gameObject.activeSelf, "empty: no fill");
            float baseY = Rb(v.Fill.gameObject).min.y;
            var load = new List<OreType>(); for (int i = 0; i < hop.Limit / 2; i++) load.Add(OreType.Iron);
            hop.Pour(load); Draw(v);
            Assert.IsTrue(v.Fill.gameObject.activeSelf);
            var half = Rb(v.Fill.gameObject);
            Assert.AreEqual(baseY, half.min.y, 0.01f, "it grows up from its floor");
            Assert.AreEqual(0.18f * 0.5f, half.size.y, 0.02f, "half full: half the fill's height");
            var mpb = new MaterialPropertyBlock(); v.Fill.GetComponent<Renderer>().GetPropertyBlock(mpb);
            Assert.Less(Dist(Ore.Color(OreType.Iron), mpb.GetColor("_BaseColor")), 0.01f, "tinted by the ore");
            load.Clear(); for (int i = 0; i < hop.Limit; i++) load.Add(OreType.Copper); hop.Pour(load); Draw(v);
            Assert.AreEqual(0.18f, Rb(v.Fill.gameObject).size.y, 0.02f, "full: the whole height");
            v.Fill.GetComponent<Renderer>().GetPropertyBlock(mpb); Assert.Less(Dist(Ore.Color(OreType.Copper), mpb.GetColor("_BaseColor")), 0.01f, "the ore on top");
            while (hop.items.Count > 0) hop.TakeAt(0); Draw(v); Assert.IsFalse(v.Fill.gameObject.activeSelf, "emptied: hidden again");
        }
        [Test] public void HopperBeltOutFacesFront()
        {
            ArtOn();
            for (int d = 0; d < 4; d++)
            {
                var hop = Hopper.Make(O + new Vector2Int(d * 6, 0), d); var v = (HopperView)Views.Get(hop.id);
                var want = Grid.ToWorld(hop.Front) - Grid.ToWorld(hop.origin); want.y = 0f;
                var got = v.BeltOut.position - v.transform.position; got.y = 0f;
                Assert.Less(Vector3.Angle(want, got), 5f, "dir " + d + ": belt-out toward Front");
                Assert.AreEqual(0f, Rb(v.Art).min.y - v.transform.position.y, 0.03f, "on the ground");
            }
        }

        // ---- bunk + scrap pile in the base: models, anchors, the old colliders; knob 0 = the grey shapes ----
        [Test] public void BunkAndPileInTheBase()
        {
            Ring1.OnForTest = 1;
            foreach (var on in new[] { false, true })
            {
                ArtOn(on); Grid.Clear(); HomeHeat.I = null; Hopper.I = null;
                var world = Hold(new GameObject("World"));
                Ring1.Build(world.transform);
                var b = world.transform.Find("Ring1Base");
                Assert.IsNotNull(b);
                if (!on)
                {
                    Assert.IsNotNull(b.Find("Bunk")); Assert.IsNotNull(b.Find("ScrapPile")); Assert.AreEqual(5, Count(b, "ScrapPlate"));
                    Assert.IsNull(Ring1.BunkUse); Assert.AreEqual(Ring1.BunkPos + new Vector3(Knobs.Get("ring1_wake_dx_m", 1.2f), 0f, 0f), Ring1.WakePos, "wake where it was");
                    continue;
                }
                Assert.IsNull(b.Find("Bunk")); Assert.IsNull(b.Find("ScrapPile")); Assert.AreEqual(0, Count(b, "ScrapPlate"));
                Assert.IsNotNull(Ring1.BunkArt); Assert.IsNotNull(Ring1.ScrapArt);
                Assert.IsNotNull(b.Find("BunkBlock").GetComponent<Collider>(), "you still bump into the bunk");
                Assert.IsNotNull(b.Find("ScrapPileBlock").GetComponent<Collider>(), "and the pile");
                Assert.AreEqual(0f, Rb(Ring1.BunkArt.gameObject).min.y - Ring1.BunkPos.y, 0.03f, "bunk on the ground");
                Assert.AreEqual(2.1f, Rb(Ring1.BunkArt.gameObject).size.z, 0.05f, "bunk long along Z as the grey cot");
                var w = Ring1.WakePos - Ring1.BunkPos;
                Assert.Greater(w.x, 0.8f, "you wake on the +X side, where you woke before, at BUNK_Use"); Assert.AreEqual(0f, w.y, 0.001f);
                Assert.AreEqual(Ring1.BunkUse.position.x, Ring1.WakePos.x, 0.001f);
                Assert.IsNotNull(Ring1.ScrapMake); Assert.Less(Vector3.Distance(Ring1.ScrapMake.position, Ring1.ScrapPos), 1.5f, "SCR_Make at the pile");
                Assert.AreEqual(0f, Rb(Ring1.ScrapArt.gameObject).min.y - Ring1.ScrapPos.y, 0.05f, "pile on the ground");
                foreach (Transform c in world.transform) objs.Add(c.gameObject);
            }
        }
        static float Dist(Color a, Color b) => Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b);
        static int Count(Transform t, string name) { int n = 0; foreach (Transform c in t) if (c.name == name) n++; return n; }

        // ---- the pick: grip at the hand, handle along the body's forward, spike down; hidden until mining ----
        [Test] public void PickSitsInTheHand()
        {
            ArtOn();
            var body = Hold(new GameObject("body")); body.transform.rotation = Quaternion.Euler(0f, 30f, 0f);
            var hand = new GameObject("hand").transform; hand.SetParent(body.transform, false); hand.localPosition = new Vector3(0.3f, 1f, 0f); hand.localRotation = Quaternion.Euler(20f, 50f, 70f); hand.localScale = Vector3.one * 0.01f; // a rig bone often carries a 100x import scale
            var p = BaseArt.MakePick(hand, body.transform);
            Assert.IsNotNull(p); Assert.IsFalse(p.activeSelf, "hidden until mining"); Assert.AreSame(hand, p.transform.parent);
            p.SetActive(true);
            Assert.Less(Vector3.Distance(p.transform.position, hand.position), 0.001f, "the grip is the hand");
            var head = BaseArt.Node(p.transform, "PICK_Head"); var tip = BaseArt.PickTip;
            Assert.IsNotNull(head); Assert.IsNotNull(tip); Assert.AreEqual("PICK_Tip", tip.name);
            Assert.Greater(Vector3.Dot(head.position - hand.position, body.transform.forward), 0.35f, "the handle runs forward from the grip");
            Assert.Less(Vector3.Dot(tip.position - head.position, body.transform.up), -0.2f, "the spike points down from the head");
            Assert.AreEqual(1f, p.transform.GetChild(0).lossyScale.x, 0.01f, "life size (the hand's scale undone)");
        }
    }
}
