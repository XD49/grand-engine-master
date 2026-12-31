using System.Globalization;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Terrain;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Items.Tests
{
    // ONE-WEIGHT-1 step 2 (home 12-29, switch haul.one_weight): a thing weighs its drawn volume x its material's density, counted, never
    // typed. Off: every weight as before. On: the pack (things.csv volume_l x materials.csv density), the arms, the drag and the sledge
    // (the drawn piece, ArmfulSettings.DrawnKg), and the hand rock drawn small (ItemRule.Size).
    public class OneWeightTests
    {
        [TearDown] public void Off() { ArmfulSettings.OneWeight = false; ItemRule.SmallCobble = false; WoodFireRig.RadiusHook = null; SizeLook.Set(false, 1f, 1f, 1f); }

        static Table Things => TableReader.Load(TableReader.Spec("things"), Path.Combine(TableReader.Dir, "things.csv"), null);
        static float Density(string m) => TableReader.Load(TableReader.Spec("materials"), Path.Combine(TableReader.Dir, "materials.csv"), null)[m].Number("density");
        internal static readonly string[] PaysByMaterial = { "scrap", "metal" }; // BUILD-1: a material only to pay by, by name
        static float KgByVolume(Table t, string id) => t[id].Number("volume_l") / 1000f * Density(t[id].Text("material"));
        static float Sheet(string name)
        {
            foreach (var line in File.ReadAllLines(Path.Combine(Application.streamingAssetsPath, "Balance", "numbers.csv")))
                if (line.StartsWith(name + ",")) return float.Parse(line.Split(',')[1], CultureInfo.InvariantCulture);
            Assert.Fail($"no row {name}"); return 0f;
        }

        [Test]
        public void OnlyMeasuredThingsHaveAVolumeAndEachNamesAMaterialWithADensity()
        {
            var t = Things; var measured = t.Rows.Where(r => r.Has("volume_l")).Select(r => r.Id).ToArray();
            CollectionAssert.AreEquivalent(new[] { "stick", "kindling", "cobble", "flake", "twig", "charcoal" }, measured, "the pieces Coder 6 measured (reports/world/weights-1) and the small hand rock");
            foreach (var r in t.Rows) if (!PaysByMaterial.Contains(r.Id)) Assert.AreEqual(r.Has("volume_l"), r.Has("material"), $"{r.Id}: a volume and a material go together");
            foreach (var id in measured) Assert.Greater(Density(t[id].Text("material")), 0f, id);
            // BUILD-1: scrap and metal name a material with no volume, so the hammer pays by material; by volume does not apply to them, their kg stays the listed one
            // CarrySettings.ByVolume weighs a thing by volume only with BOTH a material and a volume (it reads no table outside Play, so the rule is checked here on the sheet)
            foreach (var id in PaysByMaterial)
            {
                Assert.IsTrue(t[id].Has("material"), $"{id}: a material to pay by");
                Assert.IsFalse(t[id].Has("volume_l"), $"{id}: no volume, so no weight by volume: the listed {t[id].Number("kg")} kg stays");
                Assert.Greater(t[id].Number("kg"), 0f, $"{id}: its listed kg");
            }
        }

        [Test]
        public void ByVolumeThePackWeightsAreTheRealOnes()
        {
            var t = Things;
            Assert.AreEqual(1.11f, KgByVolume(t, "stick"), 0.01f, "stick 2 kg -> 1.1 kg");
            Assert.AreEqual(0.20f, KgByVolume(t, "kindling"), 0.01f, "kindling 0.5 kg -> 0.2 kg");
            Assert.AreEqual(0.20f, KgByVolume(t, "twig"), 0.01f, "kindling under its old name twig: 1 kg (not listed) -> 0.2 kg");
            Assert.AreEqual(2.0f, KgByVolume(t, "cobble"), 0.03f, "the small hand rock: 2 kg as before, now counted");
            Assert.AreEqual(0.22f, KgByVolume(t, "flake"), 0.01f, "flake 1 kg -> 0.2 kg");
            Assert.AreEqual(t["kindling"].Number("volume_l"), t["twig"].Number("volume_l"), 0f, "twig is the kindling piece");
        }

        // one function for the standard piece and an odd one: the pack's stick and kindling are the drawn kind at its standard size
        [Test]
        public void ThePacksWoodVolumeIsTheDrawnStandardPiece()
        {
            var land = AssetDatabase.LoadAssetAtPath<TerrainSettings>("Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset");
            Assert.IsNotNull(land, "the play world's land settings");
            var t = Things;
            foreach (var (id, kind, drops) in new[] { ("stick", "stick", "drops.stick"), ("kindling", "twig", "drops.kindling") })
            {
                var k = WoodFire.Kinds.First(x => x.kind == kind);
                float r = k.cm / 200f * land.sizeCWood * Sheet(drops), litres = Mathf.PI * r * r * k.len * 1000f;
                // the drawn rods are not quite round: they hold 1.6% less (Coder 6's measure)
                Assert.AreEqual(litres, t[id].Number("volume_l"), litres * 0.03f, $"{id}: the row is the drawn {kind} ({k.cm * land.sizeCWood * Sheet(drops):0.0} cm x {k.len} m); if drops or the land change, measure again");
            }
        }

        [Test]
        public void TheSmallHandRockIsDrawnSmallOnlyWithTheSwitch()
        {
            var items = Resources.Load<ItemTable>("ItemTable"); var cobble = items.Row("cobble"); var bark = items.rows.First(r => r.id != "cobble");
            Assert.AreEqual(cobble.size, cobble.Size, "off: the asset's size");
            ItemRule.SmallCobble = true;
            Assert.AreEqual(new Vector3(0.14f, 0.09f, 0.12f), cobble.Size, "on: 14 x 9 x 12 cm");
            Assert.AreEqual(bark.size, bark.Size, "on: no other thing changes");
            // the drawn stone fills the same share of its box at any size: 6.23 l of 28.8 x 17.6 x 24 cm (Coder 6)
            float fill = 6.233f / (28.8f * 17.6f * 24f / 1000f), s = cobble.Size.x * cobble.Size.y * cobble.Size.z * 1000f * fill;
            Assert.AreEqual(s, Things["cobble"].Number("volume_l"), 0.01f, "the row's litres are the small stone's");
        }

        static WoodPiece Piece(string kind) { var w = new WoodFire(new WoodFireSettings()); float len = WoodFire.Kinds.First(k => k.kind == kind).len; return w.Make(kind, 0.1f, Vector3.zero, Vector3.forward * len); } // at its standard length

        [Test]
        public void TheLogJamWeighsAsBeforeWithItsDensityInTheTable()
        {
            // ONE-WEIGHT remainder (home 12-30): the frozen log's 700 moved from ItemShapes into the row wood_frozen; the log jam's mass is the same to the bit
            Assert.AreEqual(700f, Materials.KgM3("wood_frozen", -1f), "the row wood_frozen in Tables/materials.csv");
            foreach (var size in new[] { new Vector3(3f, 0.9f, 1.4f), new Vector3(2.2f, 1.3f, 1f), new Vector3(4.5f, 0.6f, 2f) })
            {
                var row = new ItemRule { id = "log_jam", shape = GreyShape.LogPile, size = size };
                float d = size.y / 2.5f, old = 4f * Mathf.PI * d * d * 0.25f * size.x * 700f;
                Assert.AreEqual(old, GE.Survival.Items.ItemShapes.MassKg(row), "log jam " + size);
            }
        }

        [Test]
        public void OffEveryPieceWeighsWhatTheFireCounts()
        {
            SizeLook.Set(true, 2f, 1f, 1f); WoodFireRig.RadiusHook = p => p.Kind == "stick" ? 1.6f : 1f;
            foreach (var kind in new[] { "twig", "stick", "branch", "log", "trunk", "round" })
            {
                var p = Piece(kind); Assert.AreEqual(p.Kg + p.S[0].Water * p.S.Length, ArmfulSettings.KgOf(p), 1e-6f, kind);
            }
        }

        [Test]
        public void OnAPieceWeighsWhatIsDrawnWhateverItsSize()
        {
            SizeLook.Set(true, 2f, 1f, 1f); WoodFireRig.RadiusHook = p => p.Kind == "stick" ? 1.6f : 1f;
            // FIRE-WEIGHT-1: a piece holds its drawn wood from the moment it is made, so the thin count comes from its twin made with the switch off
            var thinStick = Piece("stick"); var thinTrunk = Piece("trunk"); ArmfulSettings.OneWeight = true;
            var stick = Piece("stick"); float wet = thinStick.Kg + thinStick.S[0].Water * thinStick.S.Length;
            Assert.AreEqual(wet * 3.2f * 3.2f, ArmfulSettings.KgOf(stick), 1e-4f, "a stick drawn 3.2 times as thick as the fire counts it");
            var trunk = Piece("trunk"); Assert.AreEqual((thinTrunk.Kg + thinTrunk.S[0].Water * thinTrunk.S.Length) * 4f, ArmfulSettings.KgOf(trunk), 1e-3f, "a trunk drawn twice as thick: 4 times");
            float dry = Mathf.PI * Mathf.Pow(0.4f / 2f, 2f) * 2.5f * 500f; Assert.AreEqual(dry, thinTrunk.Kg * 4f, 0.5f, "the dry drawn trunk is 157 kg (40 cm x 2.5 m at 500)");
            Assert.AreEqual(dry, trunk.Kg, 0.5f, "and the made trunk holds it");
            // an odd piece: half of the stick burnt away weighs half
            for (int i = 0; i < stick.S.Length; i++) { var g = stick.S[i]; g.Kg *= 0.5f; stick.S[i] = g; }
            Assert.AreEqual(thinStick.Kg * 0.5f * 3.2f * 3.2f + thinStick.S[0].Water * thinStick.S.Length * 3.2f * 3.2f, ArmfulSettings.KgOf(stick), 1e-4f, "what is left of it counts");
        }

        // LoopInventory's one-hand check reads FireKg: as drawn, a snow-soaked stick would pass oneHandMaxKg 1.5 and be refused from the pack
        [Test]
        public void OnTheOneHandCheckKeepsTheFiresMeasure()
        {
            SizeLook.Set(true, 2f, 1f, 1f); WoodFireRig.RadiusHook = p => p.Kind == "stick" ? 1.6f : 1f; ArmfulSettings.OneWeight = true;
            var w = new WoodFire(new WoodFireSettings()); var soaked = w.Make("stick", 0.5f, Vector3.zero, Vector3.forward * 0.7f);
            Assert.Greater(ArmfulSettings.KgOf(soaked), 1.5f, "as drawn, a soaked stick is over the one-hand 1.5 kg");
            Assert.Less(ArmfulSettings.FireKg(soaked), 1.5f, "the fire's measure keeps it a one-hand piece, as today");
            ArmfulSettings.OneWeight = false; Assert.AreEqual(ArmfulSettings.KgOf(soaked), ArmfulSettings.FireKg(soaked), 0f, "off they are one number");
        }

        [Test]
        public void OnStoneStaysAsTheFireCountsIt()
        {
            SizeLook.Set(true, 2f, 1f, 1f); ArmfulSettings.OneWeight = true;
            var w = new WoodFire(new WoodFireSettings()); var rock = w.MakeOf("rock", 24.5f, 0.3f, 0f, Vector3.zero, Vector3.forward * 0.3f);
            Assert.IsTrue(rock.Stone); Assert.AreEqual(rock.Kg, ArmfulSettings.KgOf(rock), 1e-6f, "the river rock is right already (Coder 6: 24.5 kg)");
        }

        [Test]
        public void OnTheFireHoldsTheDrawnWoodFromTheStart()
        {
            var p = Piece("stick"); float kg = p.Kg;
            ArmfulSettings.OneWeight = true; SizeLook.Set(true, 2f, 1f, 1f);
            // FIRE-WEIGHT-1 (the director 30 Dec, "Fire uses the drawn weight") closed the gap this test kept: the fire's own mass is the drawn one
            Assert.AreEqual(kg * 4f, Piece("stick").Kg, kg * 1e-5f, "the fire's own mass is the drawn wood: twice as thick, 4 times (FIRE-WEIGHT-1)");
        }

        // home's rulings 12-29: the real weight of the 24 things with no measured piece stands beside the play weight (real_kg), and a
        // piece is carried alone from 3 kg (row haul.alone_kg_real), both only with the switch on
        static readonly string[] RealToday = { "reeds", "matches", "axe", "tin", "bar", "injector", "rifle_mag", "mag", "rifle", "launcher", "flare", "flashbang",
            "blanket", "pistol", "shotgun", "sniper", "mg", "pistol_mag", "shotgun_shells", "sniper_clip", "mg_belt", "coat", "clothes", "pickaxe", "head_lamp" };
        [Test]
        public void TheTwentyFourRealWeightsStandBesideThePlayWeights()
        {
            var t = Things; int n = 0;
            // a rule, not a count (FOREST-ROWS-1: a new thing, as BUILD-1's hammer, must never turn this red): today's 25 keep their real
            // weight, and any row that has one has it in range
            foreach (var id in RealToday) Assert.IsTrue(t[id] != null && t[id].Has("real_kg"), $"{id}: today's real weight is there");
            foreach (var r in t.Rows) if (r.Has("real_kg")) { n++; Assert.That(r.Number("real_kg"), Is.InRange(0.001f, 500f), $"{r.Id}: real_kg"); Assert.IsFalse(r.Has("volume_l"), $"{r.Id}: a measured thing counts by volume, not real_kg"); Assert.Greater(r.Number("kg"), 0f - 1e-6f, $"{r.Id}: its play weight stays"); }
            Assert.GreaterOrEqual(n, RealToday.Length, "the 24 things of the list and the head lamp (0.2 kg real, the Lead 12-30), and any new thing's own");
            Assert.AreEqual(4f, t["rifle"].Number("real_kg"), 1e-6f, "rifle: 10 to play, 4 real"); Assert.AreEqual(10f, t["rifle"].Number("kg"), 1e-6f);
            Assert.AreEqual(1.5f, t["axe"].Number("real_kg"), 1e-6f, "axe"); Assert.IsFalse(t["metal"].Has("real_kg"), "metal stays heavy on purpose");
        }

        [Test]
        public void TheCarriedAloneLimitIsThreeKgOnlyWithTheSwitchOn()
        {
            var a = ScriptableObject.CreateInstance<ArmfulSettings>();
            try
            {
                Assert.AreEqual(3f, Sheet("haul.alone_kg_real"), 1e-6f, "the row");
                var branch = Piece("branch"); SizeLook.Set(true, 2f, 1f, 1f);
                ArmfulSettings.OneWeight = false; Assert.AreEqual(2f, a.AloneKg, 0f, "off: 2 kg as before"); int off = a.CostOf(branch);
                ArmfulSettings.OneWeight = true; Assert.AreEqual(3f, a.AloneKg, 0f, "on: 3 kg");
                branch = Piece("branch"); // FIRE-WEIGHT-1: made with the switch on, it holds its drawn wood (one made before takes it at the next fire step)
                float kg = ArmfulSettings.KgOf(branch); Assert.That(kg, Is.InRange(2f, 3f), "a branch drawn twice as thick weighs 2 to 3 kg");
                Assert.AreEqual(a.pieceCost, a.CostOf(branch), "on: a 2.5 kg branch goes in the armful again, not alone");
                Assert.AreEqual(a.pieceCost, off, "off: the fire's light branch was an armful piece too");
            }
            finally { Object.DestroyImmediate(a); }
        }
    }
}
