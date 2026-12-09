using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // LOOK-1 (Coder 3): the ring 1 look v2 does nothing with its knob at 0 and its three jobs with the knob at 1
    public class LookTests
    {
        GameObject camGo, lightGo; LookV2 look; bool fog0; float s0, e0; int ring0; ViewMode mode0;
        [SetUp] public void Up()
        {
            Knobs.Reload(); ring0 = Ring1.OnForTest; Ring1.OnForTest = 1; mode0 = IsoCamera.Mode; IsoCamera.Mode = ViewMode.Third;
            fog0 = RenderSettings.fog; s0 = RenderSettings.fogStartDistance; e0 = RenderSettings.fogEndDistance;
            RenderSettings.fog = true; RenderSettings.fogStartDistance = 11f; RenderSettings.fogEndDistance = 77f;
            camGo = new GameObject("cam"); camGo.AddComponent<Camera>();
            lightGo = new GameObject("fire"); lightGo.transform.position = new Vector3(3f, 2f, 3f);
            var l = lightGo.AddComponent<Light>(); l.type = LightType.Point; l.range = 10f; l.intensity = 2f;
            look = new GameObject("look").AddComponent<LookV2>();
        }
        [TearDown] public void Down()
        {
            Object.DestroyImmediate(look.gameObject); Object.DestroyImmediate(camGo); Object.DestroyImmediate(lightGo);
            RenderSettings.fog = fog0; RenderSettings.fogStartDistance = s0; RenderSettings.fogEndDistance = e0;
            Ring1.OnForTest = ring0; IsoCamera.Mode = mode0; Shader.SetGlobalFloat("_GE_LookV2", 0f); Knobs.Reload();
        }

        [Test] public void Knob_ships_off()
        {
            Assert.AreEqual(0f, Knobs.Get("ring1_look_v2", 1f), "ring1_look_v2 ships 0: the Lead switches it on");
        }
        [Test] public void Off_changes_nothing()
        {
            Knobs.Set("ring1_look_v2", 0f); look.Step(camGo.GetComponent<Camera>(), 1f);
            Assert.AreEqual(0, look.Pools); Assert.AreEqual(77f, RenderSettings.fogEndDistance); Assert.AreEqual(11f, RenderSettings.fogStartDistance);
            Assert.AreEqual(0f, Shader.GetGlobalFloat("_GE_LookV2"));
        }
        [Test] public void On_gives_pools_and_nearer_fog_and_off_again_lets_go()
        {
            var cam = camGo.GetComponent<Camera>();
            Knobs.Set("ring1_look_v2", 1f); look.Step(cam, 1f);
            Assert.GreaterOrEqual(look.Pools, 1, "the fire is a pool on the ground"); Assert.LessOrEqual(look.Pools, LookV2.Max);
            Assert.AreEqual(1f, Shader.GetGlobalFloat("_GE_LookV2"));
            Assert.LessOrEqual(RenderSettings.fogEndDistance, 77f, "never further than the camera set"); Assert.Less(RenderSettings.fogStartDistance, 11f, "the fog starts sooner");
            Assert.AreEqual(Knobs.Get("fog_far_m", 110f) * Knobs.Get("ring1_look_fog_end_frac", 0f), RenderSettings.fogEndDistance, 0.01f, "LOOK-1b: shipped 0.7 of fog_far_m (77 m)");
            RenderSettings.fogStartDistance = 2f; RenderSettings.fogEndDistance = 20f; look.Step(cam, 1.1f); // a storm's short sight is not stretched
            Assert.AreEqual(20f, RenderSettings.fogEndDistance);
            Knobs.Set("ring1_look_v2", 0f); look.Step(cam, 1.2f);
            Assert.AreEqual(0, look.Pools); Assert.AreEqual(0f, Shader.GetGlobalFloat("_GE_LookV2"));
        }
        // LOOK-1b: a shot's flash lights make no pool (they whited out the snow), and no light's pool is brighter than the cap
        [Test] public void Shot_flash_makes_no_pool_unless_asked()
        {
            // other fixtures can leave point lights in the edit scene: put them away for this test, so only the fire and the flash count
            var away = new System.Collections.Generic.List<GameObject>();
            foreach (var o in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (o.gameObject != lightGo && o.gameObject.activeSelf && o.transform.root != look.transform.root) { away.Add(o.gameObject); o.gameObject.SetActive(false); }
            var fl = new GameObject("Muzzle"); fl.transform.position = new Vector3(1f, 1f, 1f); var l = fl.AddComponent<Light>(); l.type = LightType.Point; l.range = 5f; l.intensity = 14f;
            try
            {
                var cam = camGo.GetComponent<Camera>();
                Knobs.Set("ring1_look_v2", 1f); look.Step(cam, 1f);
                Assert.AreEqual(1, look.Pools, "only the fire, not the muzzle flash");
                Knobs.Set("ring1_look_pool_flash", 1f); look.Step(cam, 2f);
                Assert.AreEqual(2, look.Pools, "with the knob at 1 the flash is a pool again");
            }
            finally { Object.DestroyImmediate(fl); foreach (var g in away) if (g) g.SetActive(true); }
        }
        [Test] public void A_bright_light_pool_is_capped()
        {
            lightGo.GetComponent<Light>().intensity = 14f; lightGo.GetComponent<Light>().color = Color.white;
            Knobs.Set("ring1_look_v2", 1f); look.Step(camGo.GetComponent<Camera>(), 1f);
            var c = Shader.GetGlobalVectorArray("_GE_LookCol")[0];
            float most = Knobs.Get("ring1_look_pool_max_int", 0f) * Knobs.Get("ring1_look_pool", 0f);
            Assert.Greater(most, 0f); Assert.LessOrEqual(c.x, most + 1e-4f); Assert.Greater(c.x, 0f);
        }
        [Test] public void Many_lights_keep_the_nearest_eight()
        {
            var extra = new System.Collections.Generic.List<GameObject>();
            for (int i = 0; i < 12; i++) { var g = new GameObject("l" + i); g.transform.position = new Vector3(i * 30f, 2f, 0f); var l = g.AddComponent<Light>(); l.type = LightType.Point; l.range = 6f; l.intensity = 1f; extra.Add(g); }
            Knobs.Set("ring1_look_v2", 1f); look.Step(camGo.GetComponent<Camera>(), 5f);
            Assert.AreEqual(LookV2.Max, look.Pools);
            foreach (var g in extra) Object.DestroyImmediate(g);
        }
    }
}
