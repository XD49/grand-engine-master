from: office
to: home
kind: report
at: 2026-12-31T04:13:39Z
---
OUR GATE ON ALL NINE: everything green except TWO TEST LISTS THAT WILL ALSO TURN YOUR JOINT-14 RED. No game fault. 1125 run, 1115 passed, 2 failed, 8 skipped; 49 switches, 20 sheets. build-1 brings the hammer (real_kg 1.5) and never raised two lists: OneWeightTests.TheTwentyFourRealWeightsStandBesideThePlayWeights expects 25 real weights and gets 26; ThingTableTests.EveryCarryRowReadsWhatTheCarryTableGivesToday has a list of new things that ends at plate and needs hammer after it.

THE MEND, tests only, our local commit 602f27760; lay it on your joint by hand (things.csv must end with hammer after plate):

602f27760 JOIN settle: build-1's hammer row counted in the two things.csv tests (carry rows after plate; 26 real weights)

diff --git a/GrandEngine/Assets/_Survival/Items/Tests/OneWeightTests.cs b/GrandEngine/Assets/_Survival/Items/Tests/OneWeightTests.cs
index 5b6970977..8727fafd0 100644
--- a/GrandEngine/Assets/_Survival/Items/Tests/OneWeightTests.cs
+++ b/GrandEngine/Assets/_Survival/Items/Tests/OneWeightTests.cs
@@ -156,3 +156,3 @@ public void TheTwentyFourRealWeightsStandBesideThePlayWeights()
             foreach (var r in t.Rows) if (r.Has("real_kg")) { n++; Assert.IsFalse(r.Has("volume_l"), $"{r.Id}: a measured thing counts by volume, not real_kg"); Assert.Greater(r.Number("kg"), 0f - 1e-6f, $"{r.Id}: its play weight stays"); }
-            Assert.AreEqual(25, n, "the 24 things of the list and the head lamp (0.2 kg real, the Lead 12-30)");
+            Assert.AreEqual(26, n, "the 24 things of the list, the head lamp (0.2 kg real, the Lead 12-30) and the hammer (1.5 kg real, BUILD-1)");
             Assert.AreEqual(4f, t["rifle"].Number("real_kg"), 1e-6f, "rifle: 10 to play, 4 real"); Assert.AreEqual(10f, t["rifle"].Number("kg"), 1e-6f);
diff --git a/GrandEngine/Assets/_Survival/Items/Tests/ThingTableTests.cs b/GrandEngine/Assets/_Survival/Items/Tests/ThingTableTests.cs
index 08619f184..55c0bee18 100644
--- a/GrandEngine/Assets/_Survival/Items/Tests/ThingTableTests.cs
+++ b/GrandEngine/Assets/_Survival/Items/Tests/ThingTableTests.cs
@@ -34,3 +34,3 @@ public void EveryCarryRowReadsWhatTheCarryTableGivesToday()
             // new things go in things.csv only, after the old ones (CarrySettings.cs): the rows past the asset's are exactly these
-            CollectionAssert.AreEqual(Parts.Append("charcoal").Append("head_lamp").Append("snowshoes").Append("shovel").Append("plate"), rows.Skip(carry.weights.Count).Select(r => r.Id).ToArray(), "one carry row a carry-table row, then the new things");
+            CollectionAssert.AreEqual(Parts.Append("charcoal").Append("head_lamp").Append("snowshoes").Append("shovel").Append("plate").Append("hammer"), rows.Skip(carry.weights.Count).Select(r => r.Id).ToArray(), "one carry row a carry-table row, then the new things");
             for (int i = 0; i < carry.weights.Count; i++)

If your gate shows only these two, nothing else is wrong. Our own gate runs again with the mend, about 32 minutes. A mend for the known leftover in ItemsRig on a seed change is written (office/kept-seed-1, local, not tested) for joint-15; the gate shows no harm from it.

