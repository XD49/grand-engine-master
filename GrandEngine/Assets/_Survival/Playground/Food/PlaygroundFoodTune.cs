using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using GE.Survival.Food;
using UnityEngine;

namespace GE.Survival.Playground
{
    /// <summary>FOOD-1: what the playground adds to the food numbers: the air, the fire, the biting post</summary>
    public sealed class PlaygroundFoodPlace
    {
        public bool On, Numbers = true, FireBurns = true, StopsAt1 = true;
        /// <summary>A meal gives stamina also while he carries too much</summary>
        public bool HeavyToo = true;
        /// <summary>The air as he feels it, degrees; the fire comes on top</summary>
        public float AirC;
        public float Bite = 14f, BiteEvery = 1f, BiteReach = 1.5f;
    }

    // FOOD-1: every number is a live row in the Tab panel and lives through a Play restart, as PlaygroundFeelTune does it: only what was
    // moved away from the built-in value is kept, in UserSettings/PlaygroundFood.txt (this computer only, not in git).
    // Batch runs never read it; the gate names a file of its own in PLAYGROUND_FOOD_FILE.
    public sealed class PlaygroundFoodTune
    {
        public sealed class Row
        {
            public string Key, Label;
            public float Lo, Hi, Built;
            public bool Toggle;
            public Func<float> Get;
            public Action<float> Set;
            public bool Moved => Mathf.Abs(Get() - Built) > 0.0005f;
        }
        public readonly List<Row> Rows = new List<Row>();
        public int Changed { get; private set; }
        string lastText = "";
        float dirtyT = -1f;

        static string UsePath
        {
            get
            {
                string own = Environment.GetEnvironmentVariable("PLAYGROUND_FOOD_FILE");
                if (!string.IsNullOrEmpty(own)) return own;
                return Application.isBatchMode ? null : Path.Combine(Path.GetDirectoryName(Application.dataPath), "UserSettings", "PlaygroundFood.txt");
            }
        }

        public PlaygroundFoodTune(FoodSettings s, PlaygroundFoodPlace p)
        {
            void R(string key, string label, float lo, float hi, Func<float> get, Action<float> set) =>
                Rows.Add(new Row { Key = key, Label = label, Lo = lo, Hi = hi, Get = get, Set = set, Built = get() });
            void T(string key, string label, Func<bool> get, Action<bool> set) =>
                Rows.Add(new Row { Key = key, Label = label, Hi = 1f, Toggle = true, Get = () => get() ? 1f : 0f, Set = v => set(v > 0.5f), Built = get() ? 1f : 0f });
            T("on", "FOOD AND HEALING", () => p.On, v => p.On = v);
            T("numbers", "numbers on the squares", () => p.Numbers, v => p.Numbers = v);
            T("fire", "the camp fire burns", () => p.FireBurns, v => p.FireBurns = v);
            T("stopsAt1", "health stops at 1 (off: he can die)", () => p.StopsAt1, v => p.StopsAt1 = v);
            T("heavyToo", "a meal gives stamina when too heavy too", () => p.HeavyToo, v => p.HeavyToo = v);
            R("air", "air feels, deg", -30f, 20f, () => p.AirC, v => p.AirC = v);
            R("bite", "post: bite, health", 0f, 60f, () => p.Bite, v => p.Bite = v);
            R("biteEvery", "post: every, s", 0.3f, 5f, () => p.BiteEvery, v => p.BiteEvery = v);
            R("biteReach", "post: reach, m", 0.5f, 4f, () => p.BiteReach, v => p.BiteReach = v);
            foreach (var f in s.foods)
            {
                var k = f;
                R(k.id + ".hotC", k.name + " hot: deg", 0f, 15f, () => k.hotC, v => k.hotC = v);
                R(k.id + ".hotStamina", k.name + " hot: stamina/s", 0f, 6f, () => k.hotStamina, v => k.hotStamina = v);
                R(k.id + ".hotS", k.name + " hot: lasts, s", 5f, 600f, () => k.hotS, v => k.hotS = v);
                R(k.id + ".coldStamina", k.name + " cold: stamina/s", 0f, 6f, () => k.coldStamina, v => k.coldStamina = v);
                R(k.id + ".coldS", k.name + " cold: lasts, s", 5f, 600f, () => k.coldS, v => k.coldS = v);
            }
            R("fedHealth", "fed: health/s", 0f, 3f, () => s.fedHealth, v => s.fedHealth = v);
            R("eatS", "eating takes, s", 0.5f, 8f, () => s.eatS, v => s.eatS = v);
            R("heatS", "heating takes, s", 1f, 60f, () => s.heatS, v => s.heatS = v);
            R("warmPerDeg", "warmth: health/s a deg", 0f, 0.2f, () => s.warmPerDeg, v => s.warmPerDeg = v);
            R("warmMax", "warmth: at most /s", 0f, 5f, () => s.warmMax, v => s.warmMax = v);
            R("warmFrom", "warmth: from (0 to 1)", 0f, 1f, () => s.warmFrom, v => s.warmFrom = v);
            R("hurtWait", "after a hurt, wait s", 0f, 20f, () => s.hurtWaitS, v => s.hurtWaitS = v);
            R("injHealth", "injector: health", 0f, 100f, () => s.injHealth, v => s.injHealth = v);
            R("injOver", "injector: over, s", 0.1f, 10f, () => s.injOverS, v => s.injOverS = v);
            R("injUse", "injector: use, s", 0.1f, 4f, () => s.injUseS, v => s.injUseS = v);
            R("injWait", "injector: wait, s", 0f, 60f, () => s.injWaitS, v => s.injWaitS = v);
            R("injCarry", "injector: carry", 1f, 6f, () => s.injCarry, v => s.injCarry = Mathf.Round(v));
            Load();
            lastText = Text();
        }
        public Row Find(string key) => Rows.Find(r => r.Key == key);

        string Text()
        {
            var moved = Rows.Where(r => r.Moved).Select(r => r.Key + "=" + r.Get().ToString("0.####", CultureInfo.InvariantCulture)).ToArray();
            Changed = moved.Length;
            return string.Join("\n", moved);
        }
        void Load()
        {
            var path = UsePath;
            if (path == null || !File.Exists(path)) return;
            foreach (var line in File.ReadAllLines(path))
            {
                int i = line.IndexOf('=');
                var r = i > 0 ? Find(line.Substring(0, i)) : null;
                if (r != null && float.TryParse(line.Substring(i + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out float v)) r.Set(v);
            }
        }
        void Save()
        {
            dirtyT = -1f;
            var path = UsePath;
            if (path == null) return;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, Text());
        }
        /// <summary>Every number back to the built-in one; the switch itself stays</summary>
        public void BackToBuilt()
        {
            foreach (var r in Rows)
                if (r.Key != "on") r.Set(r.Built);
        }
        public void Step(float dt)
        {
            var t = Text();
            if (t != lastText)
            {
                lastText = t;
                dirtyT = 0.5f;
            }
            else if (dirtyT >= 0f && (dirtyT -= dt) < 0f) Save();
        }
        public void End()
        {
            if (Text() != lastText || dirtyT >= 0f) Save();
        }
    }
}
