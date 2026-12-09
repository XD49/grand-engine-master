using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // LOOK-3 (Coder 3): the wash. ring1_look_wash ships 0 = nothing changes; 1 = exp-squared air from the camera, never thinner than the sight,
    // a darker cooler air, the grade volume at full weight, the albedo lift on Art's models; 0 again puts the fog back.
    public class Look3Tests
    {
        readonly List<GameObject> objs = new List<GameObject>();
        Camera cam; readonly List<Camera> hidden = new List<Camera>();
        bool fog0; FogMode mode0; float dens0, start0, end0; Color col0, amb0;

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Knobs.Reload(); Ring1.OnForTest = 1; Weather.OnForTest = 0; BaseArt.WashMul = 1f;
            fog0 = RenderSettings.fog; mode0 = RenderSettings.fogMode; dens0 = RenderSettings.fogDensity; start0 = RenderSettings.fogStartDistance; end0 = RenderSettings.fogEndDistance;
            col0 = RenderSettings.fogColor; amb0 = RenderSettings.ambientLight;
            hidden.Clear(); foreach (var o in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None)) if (o.enabled) { o.enabled = false; hidden.Add(o); }
            var c = new GameObject("L3 cam") { tag = "MainCamera" }; cam = c.AddComponent<Camera>(); objs.Add(c);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogStartDistance = 3f; RenderSettings.fogEndDistance = 85f;
            RenderSettings.fogColor = new Color(0.8f, 0.82f, 0.84f); RenderSettings.ambientLight = new Color(0.4f, 0.41f, 0.42f);
        }
        [TearDown] public void Down()
        {
            foreach (var o in objs) if (o) Object.DestroyImmediate(o);
            foreach (var o in hidden) if (o) o.enabled = true; hidden.Clear(); objs.Clear();
            RenderSettings.fog = fog0; RenderSettings.fogMode = mode0; RenderSettings.fogDensity = dens0; RenderSettings.fogStartDistance = start0; RenderSettings.fogEndDistance = end0;
            RenderSettings.fogColor = col0; RenderSettings.ambientLight = amb0;
            Ring1.OnForTest = -1; Weather.OnForTest = -1; BaseArt.WashMul = 1f; Knobs.Reload(); FreshStatics.End();
        }
        LookWash Make() { var g = new GameObject("LookWash"); objs.Add(g); return g.AddComponent<LookWash>(); }

        [Test] public void Ships_off_and_changes_nothing()
        {
            Assert.AreEqual(0f, Knobs.Get("ring1_look_wash", 1f), "the wash ships 0");
            var w = Make(); w.Step(cam);
            Assert.AreEqual(FogMode.Linear, RenderSettings.fogMode); Assert.AreEqual(3f, RenderSettings.fogStartDistance);
            Assert.AreEqual(new Color(0.8f, 0.82f, 0.84f), RenderSettings.fogColor); Assert.AreEqual(1f, BaseArt.WashMul);
            Assert.IsNull(w.transform.Find("LookWash Grade"), "no grade volume while off");
        }

        [Test] public void Wash_on_air_grade_albedo_then_back()
        {
            Knobs.Set("ring1_look_wash", 1f); var w = Make(); w.Step(cam);
            Assert.AreEqual(FogMode.ExponentialSquared, RenderSettings.fogMode);
            Assert.AreEqual(0.05f, RenderSettings.fogDensity, 1e-4f, "long sight: the near air density");
            float at30 = 1f - Mathf.Exp(-Mathf.Pow(RenderSettings.fogDensity * 30f, 2f)), at3 = 1f - Mathf.Exp(-Mathf.Pow(RenderSettings.fogDensity * 3f, 2f));
            Assert.Greater(at30, 0.8f, "30 m is mostly air"); Assert.Less(at3, 0.05f, "3 m stays clear (the player keeps their darks)");
            Assert.Less(RenderSettings.fogColor.r, 0.8f, "the air is darker"); Assert.Greater(RenderSettings.fogColor.b, RenderSettings.fogColor.r, "and cooler");
            var vol = w.transform.Find("LookWash Grade").GetComponent<UnityEngine.Rendering.Volume>(); Assert.AreEqual(1f, vol.weight);
            Assert.AreEqual(1.3f, BaseArt.WashMul, 1e-4f, "the albedo lift on Art's models");
            // a storm-short sight: never thinner than the weather says
            RenderSettings.fogEndDistance = 15f; w.Step(cam);
            Assert.AreEqual(2.1f / 15f, RenderSettings.fogDensity, 1e-3f);
            // back to 0: the fog as it was
            Knobs.Set("ring1_look_wash", 0f); w.Step(cam);
            Assert.AreEqual(FogMode.Linear, RenderSettings.fogMode); Assert.AreEqual(new Color(0.8f, 0.82f, 0.84f), RenderSettings.fogColor);
            Assert.AreEqual(1f, BaseArt.WashMul); Assert.AreEqual(0f, vol.weight);
        }

        [Test] public void No_compounding_frame_to_frame()
        {
            Knobs.Set("ring1_look_wash", 1f); var w = Make();
            w.Step(cam); var c1 = RenderSettings.fogColor; var a1 = RenderSettings.ambientLight;
            for (int i = 0; i < 5; i++) w.Step(cam);   // nobody upstream rewrites the fog colour (weather off): the wash keeps its base
            Assert.AreEqual(c1, RenderSettings.fogColor); Assert.AreEqual(a1, RenderSettings.ambientLight);
            RenderSettings.fogColor = new Color(0.5f, 0.5f, 0.5f); w.Step(cam); // upstream wrote a new one: washed from that
            Assert.Less(RenderSettings.fogColor.r, 0.5f);
        }

        [Test] public void Plain_exponential_is_the_leads_curve()
        {
            Knobs.Set("ring1_look_wash", 1f); Knobs.Set("ring1_look_wash_fog_mode", 1f); var w = Make(); w.Step(cam);
            Assert.AreEqual(FogMode.Exponential, RenderSettings.fogMode);
            float d = RenderSettings.fogDensity;
            Assert.AreEqual(0.17f, 1f - Mathf.Exp(-d * 3f), 0.02f); Assert.AreEqual(0.46f, 1f - Mathf.Exp(-d * 10f), 0.02f); Assert.AreEqual(0.84f, 1f - Mathf.Exp(-d * 30f), 0.02f);
        }
    }
}
