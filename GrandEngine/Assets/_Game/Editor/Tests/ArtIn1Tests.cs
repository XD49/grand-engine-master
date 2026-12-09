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
            void Check(string part, string res, string atlas, Vector3 size, float floor = 0.1f) // Art's size of the version in (VERSION.txt) +-0.15 m; v02 pile sits 9 cm into the snow
            {
                var root = Hold(new GameObject("t")); root.transform.position = new Vector3(5f, 0f, 7f);
                var g = BaseArt.Make(part, res, atlas, root.transform); var b = Rb(g);
                Assert.AreEqual(0f, b.min.y, floor, res + " stands on the ground: min y " + b.min.y);
                Assert.AreEqual(size.x, b.size.x, 0.15f, res + " x " + b.size); Assert.AreEqual(size.y, b.size.y, 0.15f, res + " height " + b.size); Assert.AreEqual(size.z, b.size.z, 0.15f, res + " z " + b.size);
                Assert.AreEqual(5f, b.center.x, size.x * 0.1f, res + " centred on its spot"); Assert.AreEqual(7f, b.center.z, size.z * 0.1f, res + " centred on its spot");
            }
            Check(BaseArt.HomeHeat, BaseArt.HomeHeatRes, "atlas_512", new Vector3(1.578f, 1.888f, 1.6f));
            Check(BaseArt.Hopper, BaseArt.HopperRes, "atlas_512", new Vector3(0.976f, 1.254f, 0.95f));
            Check(BaseArt.Bunk, BaseArt.BunkRes, "atlas_512", new Vector3(1.245f, 1.64f, 2.1f));
            Check(BaseArt.Scrap, BaseArt.ScrapRes, "atlas_256", new Vector3(2.493f, 0.997f, 2.185f));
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
        [Test] public void HomeHeatLitAndOut()
        {
            ArtOn();
            var h = HomeHeat.Make(O); var v = (HomeHeatView)Views.Get(h.id);
            var r = System.Array.FindAll(v.Art.GetComponentsInChildren<Renderer>(true), x => !(x is ParticleSystemRenderer) && !x.name.StartsWith("HH_Fuel_") && x.name != "HH_VentPlate"); // the body (vents: own test)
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
            Assert.IsNotNull(v.FillEmpty, "v01b anchors"); Assert.IsNotNull(v.FillFull); Assert.IsNotNull(v.Mark); Assert.IsNotNull(v.MarkEmpty); Assert.IsNotNull(v.MarkFull);
            var s0 = v.Fill.localScale;
            Draw(v); Assert.IsFalse(v.Fill.gameObject.activeSelf, "empty: no fill");
            Assert.Less(Vector3.Distance(v.Mark.position, v.MarkEmpty.position), 0.001f, "empty: the mark at the bottom");
            var load = new List<OreType>(); for (int i = 0; i < hop.Limit / 2; i++) load.Add(OreType.Iron);
            hop.Pour(load); Draw(v);
            Assert.IsTrue(v.Fill.gameObject.activeSelf);
            Assert.Less(Vector3.Distance(v.Fill.position, Vector3.Lerp(v.FillEmpty.position, v.FillFull.position, 0.5f)), 0.001f, "half: half way down to FillEmpty");
            Assert.Less(Vector3.Distance(v.Fill.localScale, Vector3.Scale(s0, new Vector3(0.8f, 0.8f, 0.5f))), 0.001f, "half: (0.6+0.4k, 0.6+0.4k, k)");
            Assert.Less(Vector3.Distance(v.Mark.position, Vector3.Lerp(v.MarkEmpty.position, v.MarkFull.position, 0.5f)), 0.001f, "the mark half way up");
            var mpb = new MaterialPropertyBlock(); v.Fill.GetComponent<Renderer>().GetPropertyBlock(mpb);
            Assert.Less(Dist(Ore.Color(OreType.Iron), mpb.GetColor("_BaseColor")), 0.01f, "tinted by the ore");
            load.Clear(); for (int i = 0; i < hop.Limit; i++) load.Add(OreType.Copper); hop.Pour(load); Draw(v);
            Assert.Less(Vector3.Distance(v.Fill.position, v.FillFull.position), 0.001f, "full: at FillFull");
            Assert.Less(Vector3.Distance(v.Fill.localScale, s0), 0.001f, "full: Art's own size");
            Assert.Less(Vector3.Distance(v.Mark.position, v.MarkFull.position), 0.001f);
            v.Fill.GetComponent<Renderer>().GetPropertyBlock(mpb); Assert.Less(Dist(Ore.Color(OreType.Copper), mpb.GetColor("_BaseColor")), 0.01f, "the ore on top");
            while (hop.items.Count > 1) hop.TakeAt(0); Draw(v);
            Assert.AreEqual(0.05f * s0.z, v.Fill.localScale.z, 1e-4f, "one ore: a thin layer, not nothing");
            hop.TakeAt(0); Draw(v); Assert.IsFalse(v.Fill.gameObject.activeSelf, "emptied: hidden again");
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
                Assert.AreEqual(0f, Rb(Ring1.ScrapArt.gameObject).min.y - Ring1.ScrapPos.y, 0.1f, "pile on the ground (v02 sits 9 cm into the snow)");
                foreach (Transform c in world.transform) objs.Add(c.gameObject);
            }
        }
        static float Dist(Color a, Color b) => Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b);
        static int Count(Transform t, string name) { int n = 0; foreach (Transform c in t) if (c.name == name) n++; return n; }

        // ---- ART-IN-2: home heat v01c vents (director-locked): five slots, bottom up by the fuel share, the bottom one pulses alone, dark when out ----
        [Test] public void HomeHeatVentsFollowTheFuel()
        {
            ArtOn();
            var h = HomeHeat.Make(O); var v = (HomeHeatView)Views.Get(h.id);
            Assert.IsNull(v.Needle, "v01c has no dial"); Assert.IsNotNull(v.Slots); Assert.AreEqual(5, v.Slots.Length);
            for (int i = 0; i < 5; i++) Assert.AreEqual("HH_Fuel_" + (i + 1), v.Slots[i].name);
            Assert.Less(v.Slots[0].position.y, v.Slots[4].position.y, "HH_Fuel_1 is the bottom");
            var plate = BaseArt.Node(v.Art.transform, "HH_VentPlate").GetComponent<Renderer>();
            StringAssert.EndsWith("parts_128", plate.sharedMaterial.GetTexture("_BaseMap").name, "the vent plate keeps Art's parts texture");
            int Lit() { int n = 0; foreach (var t in v.Slots) if (t.GetComponent<Renderer>().sharedMaterial.name == "ART1_HomeHeat_slot") n++; return n; }
            void Fuel(float k) { h.on = true; h.items.Clear(); h.burnLeft = k * (h.StoveCap + 1) * h.StoveBurnS; Draw(v); }
            Fuel(0.1f); Assert.IsTrue(h.Lit); Assert.AreEqual(1, Lit(), "nearly empty: the bottom one");
            Assert.AreEqual("ART1_HomeHeat_slot", v.Slots[0].GetComponent<Renderer>().sharedMaterial.name);
            Assert.IsTrue(v.Slots[0].GetComponent<Renderer>().HasPropertyBlock(), "alone, it pulses");
            Fuel(0.5f); Assert.AreEqual(3, Lit(), "ceil(0.5 x 5)"); Assert.IsFalse(v.Slots[0].GetComponent<Renderer>().HasPropertyBlock(), "no pulse with more left");
            Fuel(1f); Assert.AreEqual(5, Lit(), "full: all five");
            h.items.Clear(); h.burnLeft = 0f; h.items.Add(OreType.Coal); h.on = false; Draw(v);
            Assert.IsFalse(h.Lit); Assert.AreEqual(0, Lit(), "out: all dark, even with coal inside");
            Assert.AreEqual(0, HomeHeatView.SlotsLit(0f, 5)); Assert.AreEqual(1, HomeHeatView.SlotsLit(0.2f, 5)); Assert.AreEqual(2, HomeHeatView.SlotsLit(0.21f, 5)); Assert.AreEqual(5, HomeHeatView.SlotsLit(1f, 5));
        }

        // ---- ART-IN-2: chimney smoke: always with the model (weather off too), by fuel, none when out, a puff on coal ----
        [Test] public void ChimneySmokeByFuel()
        {
            ArtOn(); Weather.OnForTest = 0;
            try
            {
                var h = HomeHeat.Make(O); var v = (HomeHeatView)Views.Get(h.id);
                Assert.IsNotNull(v.Smoke, "the model smokes, weather off"); var smoke = BaseArt.Node(v.Art.transform, "HH_Smoke");
                Assert.Less(Vector3.Distance(v.Smoke.transform.position, smoke.position), 0.01f, "from HH_Smoke");
                h.on = false; h.items.Clear(); h.burnLeft = 0f; v.Smoke.Tick(); Assert.AreEqual(0f, v.Smoke.Rate, "out: none");
                h.on = true; h.burnLeft = 0.1f * (h.StoveCap + 1) * h.StoveBurnS; v.Smoke.Tick(); float thin = v.Smoke.Rate; Assert.Greater(thin, 0f, "wisps"); int p0 = v.Smoke.Puffs;
                h.burnLeft = (h.StoveCap + 1) * h.StoveBurnS; v.Smoke.Tick(); Assert.Greater(v.Smoke.Rate, thin * 3f, "a full fire: a thick column");
                Assert.AreEqual(p0 + 1, v.Smoke.Puffs, "coal in (the share jumped): one puff");
                v.Smoke.Tick(); Assert.AreEqual(p0 + 1, v.Smoke.Puffs, "no jump: no puff");
                var m = v.Smoke.Ps.main; float up = m.startSpeed.constantMin * m.startLifetime.constant;
                Assert.Greater(up, 4f, "it rises several metres above the chimney");
            }
            finally { Weather.OnForTest = -1; }
        }
        [Test] public void MaterialKnobs()
        {
            ArtOn();
            var root = Hold(new GameObject("t"));
            var m = BaseArt.Make(BaseArt.Bunk, BaseArt.BunkRes, "atlas_512", root.transform).GetComponentInChildren<Renderer>().sharedMaterial;
            Assert.AreEqual(0.1f, m.GetFloat("_Metallic"), 1e-4f, "metallic low (0.3 made the steel near-black)"); Assert.AreEqual(0.2f, m.GetFloat("_Smoothness"), 1e-4f);
            Knobs.Set("ring1_art_metallic", 0f); Knobs.Set("ring1_art_smooth", 0.4f); Knobs.Set("ring1_art_albedo", 1.5f); BaseArt.Refilter();
            Assert.AreEqual(0f, m.GetFloat("_Metallic"), 1e-4f); Assert.AreEqual(0.4f, m.GetFloat("_Smoothness"), 1e-4f); Assert.AreEqual(1.5f, m.GetColor("_BaseColor").r, 1e-4f);
        }

        // ---- home heat fuel read without the dial (v01c): five slots or a coal pile, whichever nodes exist; none = no error ----
        [Test] public void HomeHeatCoalPileAndNoRead()
        {
            ArtOn();
            var h = HomeHeat.Make(O); var v = (HomeHeatView)Views.Get(h.id);
            foreach (var n in new[] { "HH_FuelNeedle", "HH_Fuel_1", "HH_Fuel_2", "HH_Fuel_3", "HH_Fuel_4", "HH_Fuel_5" }) { var t = BaseArt.Node(v.Art.transform, n); if (t) Object.DestroyImmediate(t.gameObject); }
            v.FindFuel(); Assert.IsNull(v.Needle); Assert.IsNull(v.Slots); Assert.IsNull(v.Coal);
            h.on = true; h.burnLeft = 10f; Assert.DoesNotThrow(() => Draw(v), "no read at all: no error");
            Transform Add(string n, Vector3 at) { var t = new GameObject(n).transform; t.SetParent(v.Art.transform, false); t.localPosition = at; return t; }
            var coal = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; coal.name = "HH_Coal"; coal.SetParent(v.Art.transform, false);
            var e = Add("HH_CoalEmpty", new Vector3(0f, 0f, 0.2f)); var f = Add("HH_CoalFull", new Vector3(0f, 0f, 0.6f));
            v.FindFuel(); Assert.AreSame(coal, v.Coal);
            h.items.Clear(); h.burnLeft = 0f; Draw(v); Assert.IsFalse(coal.gameObject.activeSelf, "no fuel: no coal");
            h.burnLeft = 0.5f * (h.StoveCap + 1) * h.StoveBurnS; Draw(v);
            Assert.IsTrue(coal.gameObject.activeSelf); Assert.Less(Vector3.Distance(coal.position, Vector3.Lerp(e.position, f.position, 0.5f)), 0.001f, "half: half way");
            Assert.AreEqual(0.5f, coal.localScale.z, 1e-4f); Assert.AreEqual(0.8f, coal.localScale.x, 1e-4f);
        }

        // ---- the pick shows only mining, only owned, never down; the texture filter knob ----
        [Test] public void PickOnlyWhenMiningAndOwned()
        {
            Assert.IsTrue(Ring1Master.ShowPick(true, false, 1));
            Assert.IsFalse(Ring1Master.ShowPick(true, false, 0), "no pick owned: bare hands");
            Assert.IsFalse(Ring1Master.ShowPick(false, false, 1), "not mining: the pick is away");
            Assert.IsFalse(Ring1Master.ShowPick(true, true, 1), "down");
        }
        [Test] public void FilterKnob()
        {
            ArtOn();
            var root = Hold(new GameObject("t"));
            var g = BaseArt.Make(BaseArt.Bunk, BaseArt.BunkRes, "atlas_512", root.transform);
            var t = g.GetComponentInChildren<Renderer>().sharedMaterial.GetTexture("_BaseMap");
            Assert.AreEqual(1f, Knobs.Get("ring1_art_bilinear", 0f), "ships 1 (director 12-09: smooth filtering is the standard)");
            Assert.AreEqual(FilterMode.Bilinear, t.filterMode, "1 = Bilinear");
            Knobs.Set("ring1_art_bilinear", 0f); BaseArt.Refilter(); Assert.AreEqual(FilterMode.Point, t.filterMode, "0 = Point");
            Knobs.Set("ring1_art_bilinear", 1f); BaseArt.Refilter(); Assert.AreEqual(FilterMode.Bilinear, t.filterMode, "1 = Bilinear");
            Knobs.Set("ring1_art_bilinear", 0f); BaseArt.Refilter(); Assert.AreEqual(FilterMode.Point, t.filterMode);
        }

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
