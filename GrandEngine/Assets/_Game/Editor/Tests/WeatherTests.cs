using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // WX-1 (Coder 3): the weather states, the day and night clock, what the weather does to the world, and its one look owner
    public class WeatherTests
    {
        int ring0; ViewMode mode0; bool fog0; float s0, e0; Color c0, amb0;
        [SetUp] public void Up()
        {
            Knobs.Reload(); ring0 = Ring1.OnForTest; Ring1.OnForTest = 1; mode0 = IsoCamera.Mode; IsoCamera.Mode = ViewMode.Third;
            fog0 = RenderSettings.fog; s0 = RenderSettings.fogStartDistance; e0 = RenderSettings.fogEndDistance; c0 = RenderSettings.fogColor; amb0 = RenderSettings.ambientLight;
            Weather.OnForTest = -1; Weather.Reset(); Storm.Reset();
        }
        [TearDown] public void Down()
        {
            Weather.OnForTest = -1; Weather.Reset(); Storm.Reset(); Ring1Visits.Reset(); Weather.Roll = () => Random.value; Ring1.OnForTest = ring0; IsoCamera.Mode = mode0;
            RenderSettings.fog = fog0; RenderSettings.fogStartDistance = s0; RenderSettings.fogEndDistance = e0; RenderSettings.fogColor = c0; RenderSettings.ambientLight = amb0;
            Shader.SetGlobalVector("_GE_Wx", Vector4.zero); Knobs.Reload();
        }

        [Test] public void Ships_off()
        {
            Assert.AreEqual(0f, Knobs.Get("ring1_weather_on", 1f), "ring1_weather_on ships 0");
            Assert.IsFalse(Weather.On);
            Assert.AreEqual(Storm.ColdMult, Weather.ColdMult); Assert.AreEqual(Storm.FuelMult, Weather.FuelMult);
        }
        [Test] public void Day_is_20_min_night_10_with_2_min_turns()
        {
            Assert.AreEqual(1800f, Weather.CycleS, 0.01f); float day = Weather.DayS, turn = Weather.TurnS, cyc = Weather.CycleS;
            Assert.AreEqual(1f, Weather.Daylight(0f), 1e-4f, "morning");
            Assert.AreEqual(1f, Weather.Daylight(day - turn - 1f), 1e-4f, "still day just before the evening turn");
            Assert.AreEqual(0.5f, Weather.Daylight(day - turn * 0.5f), 1e-3f, "half way through the evening turn");
            Assert.AreEqual(0f, Weather.Daylight(day + 1f), 1e-4f, "night");
            Assert.AreEqual(0f, Weather.Daylight(cyc - turn - 1f), 1e-4f, "still night before the dawn turn");
            Assert.AreEqual(0.5f, Weather.Daylight(cyc - turn * 0.5f), 1e-3f, "half way through the dawn");
            Assert.AreEqual(1f, Weather.Daylight(cyc + 5f), 1e-4f, "the next morning");
        }
        [Test] public void Clock_ticks_only_when_on_and_wraps()
        {
            Weather.Tick(10f); Assert.AreEqual(-1f, Weather.T, "off: the clock does not start");
            Weather.OnForTest = 1; Weather.Tick(10f); Assert.AreEqual(Weather.StartT + 10f, Weather.T, 1e-3f);
            Weather.Set(Weather.CycleS - 1f); Weather.Tick(3f); Assert.AreEqual(2f, Weather.T, 1e-3f, "wraps to the next morning");
            Weather.Set(Weather.DayS + 10f); Assert.IsTrue(Weather.IsNight);
            Weather.Loaded(-1f); Assert.AreEqual(-1f, Weather.T, "an old save without a clock starts the clock fresh");
            Weather.Loaded(Weather.CycleS + 200f); Assert.AreEqual(200f, Weather.T, 1e-3f);
        }
        [Test] public void Night_row_is_empty_so_night_is_today()
        {
            var w = new float[4]; Weather.Weights(0f, 0f, w);
            foreach (Weather.C c in System.Enum.GetValues(typeof(Weather.C)))
            {
                Assert.IsTrue(float.IsNaN(Weather.Cell(Weather.Night, c)), "the night row has no " + c);
                Assert.AreEqual(0.123f, Weather.Mix(c, w, 0.123f), 1e-5f, c + " at night is today's");
            }
        }
        [Test] public void Weights_add_to_one()
        {
            var w = new float[4];
            foreach (var d in new[] { 0f, 0.3f, 1f }) foreach (var s in new[] { 0f, 0.6f, 1f })
            { Weather.Weights(d, s, w); Assert.AreEqual(1f, w[0] + w[1] + w[2] + w[3], 1e-5f); }
        }
        [Test] public void Table_knobs_name_real_states_and_columns()
        {
            var path = System.IO.Path.Combine(Application.dataPath, "_Game/Resources/Data/knobs.csv"); int n = 0;
            var cols = System.Enum.GetNames(typeof(Weather.C));
            foreach (var line in System.IO.File.ReadAllLines(path))
            {
                var key = line.Split(',')[0];
                if (key == "ring1_wx_day_min" || key == "ring1_wx_night_min") continue; // the clock, not the table
                foreach (var st in Weather.States)
                {
                    var pre = "ring1_wx_" + st + "_"; if (!key.StartsWith(pre)) continue;
                    Assert.Contains(key.Substring(pre.Length), cols, key + ": no such column"); n++;
                }
            }
            Assert.Greater(n, 40, "the table is in knobs.csv");
        }
        [Test] public void Blizzard_is_colder_and_burns_fuel_faster_through_the_table()
        {
            Weather.OnForTest = 1; Weather.Set(60f); // day
            Assert.AreEqual(1f, Weather.ColdMult, 1e-4f, "a clear day: no extra cold (night does nothing yet either)");
            Storm.Left = 100f; Assert.IsTrue(Storm.On, "the weather brings STORM-1's storms even with ring1_storm_on 0");
            Assert.AreEqual(Knobs.Get("ring1_wx_blizzard_day_cold", 0f), Weather.ColdMult, 1e-4f);
            Assert.AreEqual(Knobs.Get("ring1_wx_blizzard_day_fuel", 0f), Weather.FuelMult, 1e-4f);
            Weather.Set(Weather.DayS + 60f); // night
            Assert.AreEqual(Knobs.Get("ring1_wx_blizzard_night_cold", 0f), Weather.ColdMult, 1e-4f);
            Storm.Left = 0f; Assert.AreEqual(1f, Weather.ColdMult, 1e-4f); Assert.AreEqual(1f, Weather.FuelMult, 1e-4f);
        }

        // the look owner
        GameObject Cam() { var g = new GameObject("cam"); g.AddComponent<Camera>(); return g; }
        void Today() { RenderSettings.fog = true; RenderSettings.fogStartDistance = 11f; RenderSettings.fogEndDistance = 77f; RenderSettings.fogColor = new Color(0.16f, 0.19f, 0.24f); RenderSettings.ambientLight = new Color(0.2f, 0.2f, 0.3f); }
        [Test] public void Look_off_changes_nothing()
        {
            var cg = Cam(); var look = new GameObject("wl").AddComponent<WeatherLook>();
            try
            {
                Today(); look.Step(cg.GetComponent<Camera>(), 0.1f);
                Assert.AreEqual(77f, RenderSettings.fogEndDistance); Assert.AreEqual(new Color(0.16f, 0.19f, 0.24f), RenderSettings.fogColor);
                Assert.AreEqual(Vector4.zero, Shader.GetGlobalVector("_GE_Wx"));
            }
            finally { Object.DestroyImmediate(look.gameObject); Object.DestroyImmediate(cg); }
        }
        [Test] public void Look_noon_is_white_night_is_today_storm_pulls_sight_in()
        {
            var cg = Cam(); var cam = cg.GetComponent<Camera>(); var look = new GameObject("wl").AddComponent<WeatherLook>();
            try
            {
                Weather.OnForTest = 1;
                Weather.Set(60f); Today(); look.Step(cam, 0.1f); // noon (no player: the sight counts from the camera)
                Assert.AreEqual(Knobs.Get("ring1_wx_day_air_r", 0f), RenderSettings.fogColor.r, 1e-4f, "the day's air");
                Assert.AreEqual(Knobs.Get("ring1_wx_day_sight_m", 0f), RenderSettings.fogEndDistance, 1e-3f);
                Assert.Greater(Shader.GetGlobalVector("_GE_Wx").w, 0f, "pale snow takes the air colour by day");
                Weather.Set(Weather.DayS + 60f); Today(); look.Step(cam, 0.1f); // night
                Assert.AreEqual(77f, RenderSettings.fogEndDistance, 1e-3f, "night: today's fog"); Assert.AreEqual(0.16f, RenderSettings.fogColor.r, 1e-4f);
                Assert.AreEqual(new Color(0.2f, 0.2f, 0.3f), RenderSettings.ambientLight, "night: today's ambient");
                Assert.AreEqual(0f, Shader.GetGlobalVector("_GE_Wx").w, 1e-5f);
                Weather.Set(60f); Storm.Left = 100f; Today(); look.Step(cam, 100f); // a storm by day, fully in
                Assert.AreEqual(1f, look.Storm, 1e-4f);
                Assert.AreEqual(Knobs.Get("ring1_wx_blizzard_day_sight_m", 0f), RenderSettings.fogEndDistance, 1e-3f, "the blizzard pulls the sight in");
                Assert.Greater(WeatherLook.WindSound, 0.5f, "the wind rises");
                Weather.Set(Weather.DayS + 60f); Today(); look.Step(cam, 0.1f); // a storm at night: today's darkening
                Assert.AreEqual(0.16f * Knobs.Get("ring1_wx_blizzard_night_air_mult", 0f), RenderSettings.fogColor.r, 1e-4f);
                Weather.OnForTest = 0; Today(); look.Step(cam, 0.1f);
                Assert.AreEqual(77f, RenderSettings.fogEndDistance); Assert.AreEqual(Vector4.zero, Shader.GetGlobalVector("_GE_Wx"), "off lets go");
            }
            finally { Object.DestroyImmediate(look.gameObject); Object.DestroyImmediate(cg); }
        }
        // ---- part 2: the blizzard brings a raid, smoke by day, the day glow ----
        [Test] public void A_blizzard_may_pull_the_next_raid_in()
        {
            Assert.AreEqual(0.35f, Knobs.Get("ring1_storm_raid_chance", 0f), 1e-4f, "ships 0.35");
            Weather.OnForTest = 1; Weather.Set(60f);
            var near = new Ring1Visits.Site { at = Vector3.zero, heat = 10f, t = 0f };
            var far = new Ring1Visits.Site { at = Vector3.one * 50f, heat = 10f, t = 0f };
            var called = new Ring1Visits.Site { at = Vector3.one * 90f, heat = 10f, t = 0f, called = true };
            near.t = 30f; Ring1Visits.Sites.AddRange(new[] { far, near, called });
            float iv = Ring1Visits.IntervalS(10f), call = Ring1Visits.CallS;
            Ring1Visits.PlayT = Ring1Visits.FirstS - 1f;
            Assert.IsFalse(Weather.StormRaid(), "never before the first-visit gate");
            Ring1Visits.PlayT = Ring1Visits.FirstS + 1f;
            Weather.Roll = () => 0.9f; Storm.Left = 100f; Weather.Tick(0.1f); // the roll misses
            Assert.AreEqual(0, Weather.StormRaids); Assert.AreEqual(30f, near.t, 1e-4f);
            Storm.Left = 0f; Weather.Tick(0.1f); Weather.Roll = () => 0.1f; Storm.Left = 100f; Weather.Tick(0.1f); // the next storm: it hits
            Assert.AreEqual(1, Weather.StormRaids);
            Assert.AreEqual(iv - call, near.t, 1e-3f, "the soonest uncalled site is pulled to its far call");
            Assert.AreEqual(0f, far.t, 1e-4f); Assert.AreEqual(0f, called.t, 1e-4f, "a raid already called is left alone");
            Weather.Tick(0.1f); Assert.AreEqual(1, Weather.StormRaids, "one roll per storm, at its start");
            Weather.OnForTest = 0; Storm.Left = 0f; Weather.Tick(0.1f); Storm.Left = 100f; Weather.Tick(0.1f);
            Assert.AreEqual(1, Weather.StormRaids, "weather off: storms bring no extra raid");
        }
        [Test] public void Smoke_by_day_over_a_lit_fire_none_at_night()
        {
            var fire = new GameObject("fire"); var wl = new WeatherLights(null); bool lit = true;
            try
            {
                wl.AddAt(fire.transform, () => lit, Vector3.up);
                wl.Step(1f, 1f, new Vector2(2f, 0f), 0.1f);
                var ps = wl.SmokeOf(fire.transform); Assert.IsNotNull(ps, "a lit fire by day smokes");
                Assert.Greater(ps.emission.rateOverTime.constant, 0f);
                Assert.Greater(ps.velocityOverLifetime.x.constantMax, 0f, "the smoke leans with the wind");
                lit = false; wl.Step(1f, 1f, Vector2.zero, 0.1f); Assert.AreEqual(0f, ps.emission.rateOverTime.constant, "an out fire stops smoking");
                lit = true; wl.Step(0f, 1f, Vector2.zero, 0.1f); Assert.AreEqual(0f, ps.emission.rateOverTime.constant, "night: no smoke (the fire's light shows)");
                var fire2 = new GameObject("fire2"); wl.AddAt(fire2.transform, () => true, Vector3.up); wl.Step(0f, 1f, Vector2.zero, 0.1f);
                Assert.IsNull(wl.SmokeOf(fire2.transform), "no smoke made at night"); Object.DestroyImmediate(fire2);
                Assert.AreEqual(1f, Weather.Mix(Weather.C.smoke, W(1f, 0f), 0f), 1e-4f, "the table: day smoke 1");
                Assert.AreEqual(0f, Weather.Mix(Weather.C.smoke, W(0f, 0f), 0f), 1e-4f, "the table: night smoke none");
            }
            finally { Object.DestroyImmediate(fire); }
        }
        [Test] public void Masts_and_eyes_glow_three_times_by_day_and_get_it_back()
        {
            var lamp = GameObject.CreatePrimitive(PrimitiveType.Cube); var r = lamp.GetComponent<Renderer>();
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", new Color(2f, 1.4f, 0.7f)); r.sharedMaterial = m;
            var wl = new WeatherLights(null);
            try
            {
                wl.Take(r, false);
                float g = Weather.Mix(Weather.C.glow, W(1f, 0f), 1f); Assert.AreEqual(3f, g, 1e-4f, "the table: day glow 3");
                Assert.AreEqual(1f, Weather.Mix(Weather.C.glow, W(0f, 0f), 1f), 1e-4f, "night: as today");
                wl.Step(0f, g, Vector2.zero, 0.1f); Assert.AreEqual(6f, m.GetColor("_EmissionColor").r, 1e-3f);
                wl.Step(0f, g, Vector2.zero, 0.1f); Assert.AreEqual(6f, m.GetColor("_EmissionColor").r, 1e-3f, "from the kept value, not compounded");
                wl.Off(); Assert.AreEqual(2f, m.GetColor("_EmissionColor").r, 1e-3f, "off gives the lamp its own glow back");
            }
            finally { Object.DestroyImmediate(lamp); Object.DestroyImmediate(m); }
        }
        static float[] W(float day, float storm) { var w = new float[4]; Weather.Weights(day, storm, w); return w; }
    }
}
