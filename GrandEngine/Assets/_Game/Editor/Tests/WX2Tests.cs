using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // WX-2 (Coder 3): find home in a blizzard. The fire glow ignores the fog up to wx_glow_see_m, the smoke reads to
    // wx_smoke_see_m / _storm_m, both behind wx_fire_cue_on (ships 0); a night sleep wakes at wx_wake_light (ships 0 = as before).
    public class WX2Tests
    {
        static readonly Vector2Int O = new Vector2Int(0, -400);
        readonly List<GameObject> objs = new List<GameObject>();
        Camera cam; readonly List<Camera> hidden = new List<Camera>();

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); OrePatches.Clear(); Knobs.Reload(); BaseArt.ClearCache(); ViewCull.Off(); Building.SleepOn = true; Ring1.OnForTest = 1;
            Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Heat.Points.Clear(); HomeHeat.I = null;
            Weather.Reset(); Storm.Reset(); Ring1Visits.Reset();
            hidden.Clear(); foreach (var o in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None)) if (o.enabled) { o.enabled = false; hidden.Add(o); } // the test scene's own camera would be Camera.main
            var c = new GameObject("WX2 cam") { tag = "MainCamera" }; cam = c.AddComponent<Camera>(); objs.Add(c);
        }
        [TearDown] public void Down()
        {
            foreach (var v in Object.FindObjectsByType<View>(FindObjectsSortMode.None)) if (v) objs.Add(v.gameObject);
            foreach (var o in objs) if (o) Object.DestroyImmediate(o);
            foreach (var o in hidden) if (o) o.enabled = true; hidden.Clear();
            objs.Clear(); Ring1.OnForTest = -1; Weather.OnForTest = -1; Weather.Reset(); Storm.Reset(); Ring1Visits.Reset();
            Grid.Clear(); OrePatches.Clear(); Knobs.Reload(); BaseArt.ClearCache(); Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Heat.Points.Clear();
            HomeHeat.I = null; Ring1.BunkUse = Ring1.ScrapMake = Ring1.BunkArt = Ring1.ScrapArt = null; RenderSettings.fog = false;
            FreshStatics.End();
        }
        GameObject Hold(GameObject g) { objs.Add(g); return g; }
        void CamAt(Vector3 fire, float d) { cam.transform.position = fire + new Vector3(0f, 0f, -d); cam.transform.LookAt(fire); }

        [Test] public void Ships_off()
        {
            Assert.AreEqual(0f, Knobs.Get("wx_fire_cue_on", 1f), "the fire cue ships 0");
            Assert.AreEqual(0f, Knobs.Get("wx_wake_light", 1f), "the wake light ships 0 (as before)");
            Assert.AreEqual(35f, Knobs.Get("wx_glow_see_m", 0f)); Assert.AreEqual(30f, Knobs.Get("wx_smoke_see_m", 0f));
            Assert.IsNotNull(Resources.Load<Shader>("Wx/FireGlow"), "the glow shader is in Resources (a built player has it)");
            Assert.IsTrue(Resources.Load<Shader>("Wx/FireGlow").isSupported, "and it compiles");
            var root = Hold(new GameObject("t")); var g = FireGlow.Make(root.transform, Vector3.zero, () => true, () => 1f);
            CamAt(Vector3.zero, 20f); g.Tick(); Assert.IsFalse(g.Shown, "off: no glow"); Assert.IsFalse(g.R.enabled);
        }

        [Test] public void Campfire_has_the_glow_too()
        {
            Knobs.Set("wx_fire_cue_on", 1f); Knobs.Set("wx_glow_flicker", 0f);
            var f = Campfire.Make(new Vector2Int(O.x + 30, O.y + 30)); var v = Views.Get(f.id);
            Assert.IsNotNull(v, "the campfire has a view"); var g = v.GetComponentInChildren<FireGlow>(true); Assert.IsNotNull(g, "and a fire glow");
            f.on = true; f.burnLeft = Campfire.BurnS; CamAt(g.transform.position, 25f); g.Tick(); Assert.IsTrue(g.Shown, "lit at 25 m: seen");
            f.on = false; f.burnLeft = 0f; g.Tick(); Assert.IsFalse(g.Shown, "out: none");
        }

        [Test] public void Glow_by_distance_fuel_and_fire()
        {
            Knobs.Set("wx_fire_cue_on", 1f); Knobs.Set("wx_glow_flicker", 0f);
            bool lit = true; float fuel = 1f; var at = new Vector3(5f, 1f, 5f);
            var root = Hold(new GameObject("t")); var g = FireGlow.Make(root.transform, at, () => lit, () => fuel);
            CamAt(at, 30f); g.Tick(); Assert.IsTrue(g.Shown, "30 m: seen"); Assert.IsTrue(g.R.enabled); float a30 = g.Alpha, s1 = g.Size;
            CamAt(at, 20f); g.Tick(); Assert.GreaterOrEqual(g.Alpha, a30, "nearer: no weaker");
            CamAt(at, 36f); g.Tick(); Assert.IsFalse(g.Shown, "past wx_glow_see_m: gone");
            CamAt(at, 2f); g.Tick(); Assert.IsFalse(g.Shown, "close up the fire's own light does it");
            CamAt(at, 20f); fuel = 0.05f; g.Tick(); Assert.Less(g.Size, s1 * 0.6f, "a near-empty fire: a small glow");
            lit = false; g.Tick(); Assert.IsFalse(g.Shown, "an out fire has no glow"); Assert.IsFalse(g.R.enabled);
            Knobs.Set("wx_glow_see_m", 50f); lit = true; CamAt(at, 45f); g.Tick(); Assert.IsTrue(g.Shown, "the knob moves the see distance");
        }

        [Test] public void Glow_flickers_and_covers_by_day_only()
        {
            Knobs.Set("wx_fire_cue_on", 1f); Weather.OnForTest = 1; var at = Vector3.up;
            var root = Hold(new GameObject("t")); var g = FireGlow.Make(root.transform, at, () => true, () => 1f);
            CamAt(at, 20f);
            Weather.Set(300f); g.Tick(); Assert.AreEqual(Knobs.Get("wx_glow_cover_day", 0f), g.Cover, 1e-3f, "noon: tints the white air");
            Weather.Set(Weather.DayS + 60f); g.Tick(); Assert.AreEqual(Knobs.Get("wx_glow_cover_night", 1f), g.Cover, 1e-3f, "night: pure additive");
            Assert.LessOrEqual(g.Alpha, Knobs.Get("wx_glow_alpha", 0f) + 1e-4f, "flicker never goes past full");
        }

        [Test] public void Smoke_cue_reads_to_its_see_distance()
        {
            Assert.AreEqual(0f, FireCue.SmokeFog(15f, false)); Assert.AreEqual(0f, FireCue.SmokeFog(30f, false), "clear: all of it to 30 m");
            Assert.Greater(FireCue.SmokeFog(31f, false), 0f); Assert.AreEqual(1f, FireCue.SmokeFog(40f, false));
            Assert.AreEqual(0f, FireCue.SmokeFog(18f, true), "storm: all of it to 18 m");
            Assert.Greater(FireCue.SmokeFog(19f, true), 0f); Assert.AreEqual(1f, FireCue.SmokeFog(24f, true));
        }

        [Test] public void Chimney_smoke_keeps_its_colour_in_the_fog_with_the_cue()
        {
            Knobs.Set("ring1_art_base", 1f); Weather.OnForTest = 0;
            var h = HomeHeat.Make(O); var v = (HomeHeatView)Views.Get(h.id); Assert.IsNotNull(v.Smoke); Assert.IsNotNull(v.Glow, "the model has a glow");
            h.on = true; h.burnLeft = (h.StoveCap + 1) * h.StoveBurnS;
            RenderSettings.fog = true; RenderSettings.fogStartDistance = 3f; RenderSettings.fogEndDistance = 20f;
            CamAt(v.Smoke.transform.position, 20f); // fog: 0.6 of it taken; cue: none inside 30 m
            v.Smoke.Tick(); float off = v.Smoke.Ps.main.startColor.color.a;
            Knobs.Set("wx_fire_cue_on", 1f); v.Smoke.Tick(); float on = v.Smoke.Ps.main.startColor.color.a;
            Assert.Greater(on, off * 2f, "20 m in thick fog: the cue keeps the column (was faded by the fog)");
            CamAt(v.Smoke.transform.position, 60f); // past 39 m v.Smoke.Tick(); Assert.Less(v.Smoke.Ps.main.startColor.color.a, on, "far past the see distance the fog takes it again");
        }

        [Test] public void Grey_box_home_heat_glows_too()
        {
            Knobs.Set("ring1_art_base", 0f); Knobs.Set("wx_fire_cue_on", 1f);
            var h = HomeHeat.Make(O); var v = (HomeHeatView)Views.Get(h.id);
            Assert.IsNull(v.Art); Assert.IsNotNull(v.Glow, "the grey box has a glow");
            h.on = true; h.burnLeft = 50f; CamAt(v.Glow.transform.position, 25f); v.Glow.Tick(); Assert.IsTrue(v.Glow.Shown);
            h.on = false; h.burnLeft = 0f; h.items.Clear(); v.Glow.Tick(); Assert.IsFalse(v.Glow.Shown, "out: none");
        }

        // ---- wake at real light ----
        [Test] public void Night_sleep_wakes_at_the_wake_light_and_burns_for_it()
        {
            Weather.OnForTest = 1; Knobs.Set("ring1_sleep_night", 1f); Knobs.Set("wx_wake_light", 0.35f);
            Ring1Visits.PlayT = Ring1Visits.FirstS + 10f; Storm.ToNext = 5000f;
            var h = HomeHeat.Make(new Vector2Int(80, -160)); while (h.Coal < 20) h.items.Add(OreType.Coal);
            Weather.Set(Weather.DayS + 60f);
            float extra = WeatherSleep.DawnWakeS, want = WeatherSleep.ToDawn + extra, coal0 = h.Coal * h.StoveBurnS + h.burnLeft;
            Assert.Greater(extra, 0f); Assert.Less(extra, Weather.TurnS);
            Assert.AreEqual(WeatherSleep.Woke.Dawn, WeatherSleep.Sleep());
            Assert.AreEqual(0.35f, Weather.Light, 0.01f, "woken at the wake light, not pitch dark");
            Assert.AreEqual(want, WeatherSleep.LastSlept, 0.01f);
            Assert.AreEqual(want * Weather.FuelMult, coal0 - (h.Coal * h.StoveBurnS + h.burnLeft), 1.1f, "the extra minutes' coal is burnt too");
            Knobs.Set("wx_wake_light", 0f); Assert.AreEqual(0f, WeatherSleep.DawnWakeS, "0 = the start of the dawn turn");
        }

        [Test] public void Wake_light_with_the_factory_running()
        {
            Weather.OnForTest = 1; Knobs.Set("ring1_sleep_night", 1f); Knobs.Set("ring1_sleep_factory", 1f); Knobs.Set("wx_wake_light", 0.35f);
            Ring1Visits.PlayT = Ring1Visits.FirstS + 10f; Storm.ToNext = 5000f;
            var h = HomeHeat.Make(new Vector2Int(80, -160)); while (h.Coal < 20) h.items.Add(OreType.Coal);
            Weather.Set(Weather.DayS + 60f);
            Assert.AreEqual(WeatherSleep.Woke.Dawn, WeatherSleep.Sleep());
            Assert.AreEqual(0.35f, Weather.Light, 0.01f); Assert.IsTrue(h.Lit);
        }
    }
}
