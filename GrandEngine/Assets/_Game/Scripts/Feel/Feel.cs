using UnityEngine;

namespace GrandEngine.Feel
{
    // FEEL-1 (first hand-in: hit given, hit taken, raid warning horn, cold on screen). One object that starts itself in Play mode
    // and only acts under ring 1. It reads the game and answers the player; it never changes a game value.
    //   Hit given: sparks, a metal sound, a small camera kick when a raider loses health; a kill is stronger. (The 60-80 ms white
    //     flash is the game's own Gleaner.Flash, fight_hit_flash_s.)
    //   Hit taken: red screen edge, shake by damage, a low thud; a slow heartbeat under feel_heart_hp of health.
    //   Raid warning: a horn feel_horn_before_s before the raiders come, panned to their side; a harder note at the first building hit.
    //   Cold: frost from the screen edges with the lost warmth, a rising wind, breath puffs; back in the warm it clears with an exhale.
    public class Feel : MonoBehaviour
    {
        static Feel I;
        static float K(string k, float d) => Knobs.Get("feel_" + k, d);
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() { if (I) return; var g = new GameObject("Feel"); DontDestroyOnLoad(g); I = g.AddComponent<Feel>(); g.AddComponent<FeelWorld>(); }

        public readonly FeelCore.Watch<Raider> Raiders = new FeelCore.Watch<Raider>();
        public readonly FeelCore.Watch<Building> Buildings = new FeelCore.Watch<Building>();
        public float Red, Frost, hornIn = -1f, hornPan, heartT, breathT, lastHp = -1f; public bool RaidOn, FirstHit, wasLosing; int loads = Ring1Save.Loads;
        ParticleSystem breath, sparks;
        // a small pool of bits thrown out on demand (sparks, breath): size m, life s, speed m/s, gravity, growth over life (> 0 = soft and see-through)
        // THU-PACK: the soft bits (breath) had no texture, so each drew as a white square by the player's shoulder. A round soft dot, made here.
        static Texture2D softDot;
        static Texture2D SoftDot
        {
            get
            {
                if (softDot) return softDot;
                const int n = 32; softDot = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
                for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                { float d = new Vector2(x + 0.5f - n * 0.5f, y + 0.5f - n * 0.5f).magnitude / (n * 0.5f), k = Mathf.Clamp01(1f - d); softDot.SetPixel(x, y, new Color(1f, 1f, 1f, k * k)); }
                softDot.Apply(); return softDot;
            }
        }
        public static ParticleSystem Bits(Transform parent, string name, Color c, float size, float life, float speed, float gravity, float grow)
        {
            var ps = new GameObject(name).AddComponent<ParticleSystem>(); ps.transform.SetParent(parent, false); ps.Stop();
            var m = ps.main; m.loop = false; m.playOnAwake = false; m.startLifetime = new ParticleSystem.MinMaxCurve(life * 0.6f, life); m.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.4f, speed); m.startSize = size; m.startColor = c; m.simulationSpace = ParticleSystemSimulationSpace.World; m.gravityModifier = gravity;
            var e = ps.emission; e.enabled = false; var sh = ps.shape; sh.shapeType = grow > 0f ? ParticleSystemShapeType.Cone : ParticleSystemShapeType.Sphere; sh.angle = 14f; sh.radius = 0.03f;
            if (grow > 0f) { var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.5f, 1f, grow)); }
            var col = ps.colorOverLifetime; col.enabled = true; var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(Color.white, 0f) }, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }); col.color = g;
            var sp = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Sprites/Default");
            if (sp) { var mat = new Material(sp); mat.SetColor("_BaseColor", c); if (grow > 0f) { mat.SetTexture("_BaseMap", SoftDot); mat.mainTexture = SoftDot; mat.SetFloat("_Surface", 1f); mat.SetOverrideTag("RenderType", "Transparent"); mat.renderQueue = 3000; mat.SetFloat("_SrcBlend", 5f); mat.SetFloat("_DstBlend", 10f); mat.SetFloat("_ZWrite", 0f); mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); } ps.GetComponent<ParticleSystemRenderer>().sharedMaterial = mat; }
            return ps;
        }

        void OnEnable() { Ring1Visits.Called += OnCalled; Ring1Visits.Came += OnCame; }
        void OnDisable() { Ring1Visits.Called -= OnCalled; Ring1Visits.Came -= OnCame; }
        public void OnCalled(Ring1Visits.Site s)
        {
            var cam = Camera.main; hornPan = FeelCore.Pan(cam ? cam.transform.right : Vector3.right, s.dir); hornIn = FeelCore.HornDelay(Ring1Visits.CallS);
            // FUN-1: the far call, the first of the two warnings: low, distant, quiet, from the raid's side (the horn still comes at feel_horn_before_s)
            if (Ring1.On && FeelCore.On("horn") && K("farcall_on", 1f) > 0.5f) FeelSound.Play(FeelSound.FarCall, K("farcall_vol", 0.45f) * K("horn_str", 1f), 1f, hornPan);
        }
        public void OnCame(Ring1Visits.Site s) { RaidOn = true; FirstHit = false; }

        void Update() => Step(Time.deltaTime);

        public void Step(float dt)
        {
            if (!Ring1.On || K("on", 1f) < 0.5f) { Red = Frost = 0f; FeelSound.WindLevel(0f); return; }
            if (loads != Ring1Save.Loads) { loads = Ring1Save.Loads; Raiders.Clear(); Buildings.Clear(); lastHp = -1f; } // a loaded world: its first look is never a hit
            HitGiven(); HitTaken(dt); Raid(dt); Cold(dt);
        }

        void HitGiven()
        {
            Raiders.Begin(); foreach (var r in Raider.All) if (r.ring1) Raiders.See(r, r.hp + r.Armour, r.dead); // RAID-4: a hit on a plate is a hit too
            Raiders.End(r => r.hp <= 0f || r.dead);
            if (!FeelCore.On("hit")) return;
            float s = K("hit_str", 1f), km = K("kill_mult", 3f);
            foreach (var (r, _) in Raiders.Hits) if (!Raiders.Kills.Contains(r)) Burst(r.pos, s, 1f, false);
            foreach (var r in Raiders.Kills) Burst(r.pos, s, km, true);
        }
        public static bool BreakOn => Knobs.GetI("ring1_enemy_break_on", 1) == 1; // FUN-1: the kill pay-off (also Raider4Rig.BreakOn)
        public int Breaks; // tests
        void Burst(Vector3 at, float s, float mult, bool kill)
        {
            bool brk = kill && BreakOn; float sm = mult; if (brk) { Breaks++; sm = K("break_sparks_mult", 5f); }
            FeelSound.Play(brk ? FeelSound.Break : kill ? FeelSound.Clang : FeelSound.Ting, (brk ? 1f : kill ? 0.8f : 0.5f) * s, Random.Range(0.94f, 1.08f));
            if (!Application.isPlaying) return;
            IsoCamera.Kick(K("hit_kick", 0.04f) * s * mult);
            if (!sparks) // PLAY-0b (Coder 1, Lead call): bigger, brighter, a short streak (was 0.05 m, a tiny square)
            {
                sparks = Bits(transform, "Feel sparks", new Color(1f, 0.95f, 0.7f), 0.12f, 0.25f, 5f, 1.5f, 0f);
                var pr = sparks.GetComponent<ParticleSystemRenderer>(); pr.renderMode = ParticleSystemRenderMode.Stretch; pr.velocityScale = 0.05f; pr.lengthScale = 1f;
                var sm0 = SparkMat(); if (sm0) pr.sharedMaterial = sm0; // FUN-1: soft, glowing (added light), not flat squares
            }
            var m = sparks.main; m.startSize = K("spark_size", 0.16f); // FUN-1: width; with the length below a streak is about 4x PLAY-0b's 0.12 dot
            m.startSpeed = new ParticleSystem.MinMaxCurve(2f, brk ? 9f : 5f); m.startColor = new Color(1f, 0.78f, 0.42f);
            var rr = sparks.GetComponent<ParticleSystemRenderer>(); rr.lengthScale = K("spark_len", 2.5f); rr.velocityScale = 0.06f;
            var toCam = Camera.main ? Camera.main.transform.position - at : Vector3.zero; toCam.y = 0f; // PLAY-0b: on the side you see, not inside the hull
            var p = at + Vector3.up * 0.9f + toCam.normalized * 0.9f;
            sparks.transform.position = p; sparks.Emit(Mathf.RoundToInt(K("hit_sparks", 8f) * s * sm));
            if (K("hit_light", 1f) > 0.5f) Glow(p, brk ? K("kill_light_int", 14f) : K("hit_light_int", 6f), brk ? K("kill_light_s", 0.14f) : K("hit_light_s", 0.06f));
        }
        // FUN-1: a round soft dot, drawn additive (it adds light), for the sparks
        static Material sparkMat;
        static Material SparkMat()
        {
            if (sparkMat) return sparkMat;
            var sh = Shader.Find("Universal Render Pipeline/Particles/Unlit"); if (!sh) return null;
            const int n = 32; var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { float d = new Vector2(x + 0.5f - n / 2f, y + 0.5f - n / 2f).magnitude / (n / 2f); float a = Mathf.Clamp01(1f - d); a *= a; t.SetPixel(x, y, new Color(1f, 1f, 1f, a)); }
            t.Apply();
            var m = new Material(sh) { hideFlags = HideFlags.HideAndDontSave }; m.SetTexture("_BaseMap", t); m.SetColor("_BaseColor", new Color(1f, 0.85f, 0.55f, 1f));
            m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 2f); m.SetOverrideTag("RenderType", "Transparent"); m.renderQueue = 3000;
            m.SetFloat("_SrcBlend", 5f); m.SetFloat("_DstBlend", 1f); m.SetFloat("_ZWrite", 0f); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.EnableKeyword("_BLENDMODE_ADD");
            return sparkMat = m;
        }

        // FUN-1: one warm point light at the hit, full for its time then gone (a kill: brighter and longer: the flash)
        Light lamp; float lampT, lampS, lampI;
        void Glow(Vector3 at, float intensity, float secs)
        {
            if (!lamp) { lamp = new GameObject("Feel hit light").AddComponent<Light>(); lamp.transform.SetParent(transform, false); lamp.type = LightType.Point; lamp.color = new Color(1f, 0.72f, 0.38f); lamp.shadows = LightShadows.None; }
            lamp.transform.position = at; lamp.range = K("hit_light_m", 6f); lampI = intensity; lampS = lampT = Mathf.Max(0.01f, secs); lamp.intensity = intensity; lamp.enabled = true;
        }
        void LateUpdate()
        {
            if (!lamp || !lamp.enabled) return;
            lampT -= Time.deltaTime; if (lampT <= 0f) { lamp.enabled = false; return; }
            lamp.intensity = lampI * Mathf.Clamp01(lampT / lampS * 2f); // full, then out over the last half
        }

        void HitTaken(float dt)
        {
            var en = Engineer.I; Red = Mathf.MoveTowards(Red, 0f, dt / Mathf.Max(0.05f, K("hurt_flash_s", 0.35f)));
            if (!en) { lastHp = -1f; return; }
            var p = Players.Get(en.id); float drop = lastHp - p.hp; bool on = FeelCore.On("hurt"); float s = K("hurt_str", 1f);
            if (on && lastHp >= 0f && FeelCore.IsHit(drop))
            {
                Red = Mathf.Clamp01(0.45f + drop / Fight.DiverHp) * s; FeelSound.Play(FeelSound.Thud, Mathf.Clamp01(0.5f + drop / Fight.DiverHp) * s);
                if (Application.isPlaying) IsoCamera.Rumble(K("hurt_shake", 0.012f) * drop * s);
            }
            lastHp = p.hp; heartT -= dt;
            if (on && FeelCore.HeartOn(p.hp, Fight.DiverHp, p.Dead) && heartT <= 0f) { heartT = K("heart_s", 1.1f); FeelSound.Play(FeelSound.Heart, 0.9f * s); }
        }

        void Raid(float dt)
        {
            bool on = FeelCore.On("horn"); float s = K("horn_str", 1f);
            if (hornIn >= 0f) { hornIn -= dt; if (hornIn < 0f && on) FeelSound.Play(FeelSound.Horn, s, 1f, hornPan); }
            // NOTE: reads every building every frame. Fine for ring 1; must move to events before the scale work (20k belts).
            Buildings.Begin(); foreach (var b in Grid.all) Buildings.See(b, b.hp < 0f ? b.MaxHp : b.hp, b.wrecked); // hp -1 = full
            Buildings.End(b => false);
            if (RaidOn && !FirstHit && Buildings.Hits.Count > 0) { FirstHit = true; if (on) FeelSound.Play(FeelSound.HornHard, s, 1f, hornPan); }
            if (RaidOn && Ring1Enemy.Alive == 0) RaidOn = false;
        }

        void Cold(float dt)
        {
            var en = Engineer.I; if (!en || !FeelCore.On("cold")) { Frost = 0f; FeelSound.WindLevel(0f); return; }
            var p = Players.Get(en.id); float s = K("cold_str", 1f);
            bool losing = !p.Dead && p.warm >= 0f && !Heat.WarmAt(en.transform.position);
            if (wasLosing && !losing && Frost > 0.1f) FeelSound.Play(FeelSound.Exhale, 0.7f * s);
            wasLosing = losing;
            Frost = FeelCore.Frost(Frost, p.warm < 0f ? 1f : p.warm / WarmthMeter.Max(en.id), losing, dt);
            FeelSound.WindLevel(Mathf.Max(losing ? Mathf.Clamp01(0.15f + 0.85f * Frost) * s : Frost * 0.5f * s, WeatherLook.WindSound)); // WX-1: the blizzard wind (0 with the weather off)
            breathT -= dt;
            if (losing && breathT <= 0f && Application.isPlaying) { breathT = K("breath_s", 2.5f); Puff(en.transform); }
        }
        void Puff(Transform who)
        {
            if (!breath) breath = Bits(transform, "Feel breath", new Color(1f, 1f, 1f, 0.3f), 0.2f, 1.1f, 0.5f, -0.05f, 2.2f);
            breath.transform.SetPositionAndRotation(who.position + Vector3.up * 1.6f + who.forward * 0.25f, who.rotation); breath.Emit(5);
        }

        // FEEL-1c, the two screen overlays: a soft frame whose alpha is exactly 0 in the middle (FeelCore.FrostAt / HurtAt).
        // The texture holds the shape at full strength; the tint's alpha is the cap (feel_frost_max, feel_hurt_max).
        // (FEEL-1 used Mathf.SmoothStep(0.55, 1.05, d), which in Unity blends BETWEEN 0.55 and 1.05: alpha never under 0.55. That was the white-out.)
        static readonly Texture2D[] edgeTex = new Texture2D[2]; static readonly float[] edgeFor = new float[2];
        public static Texture2D EdgeTex(bool frosty)
        {
            int i = frosty ? 1 : 0; float key = frosty ? FeelCore.FrostClear : FeelCore.HurtClear;
            if (edgeTex[i] && Mathf.Approximately(edgeFor[i], key)) return edgeTex[i];
            const int n = 256; var t = edgeTex[i] ? edgeTex[i] : new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                float u = Mathf.Abs((x + 0.5f) / n * 2f - 1f), v = Mathf.Abs((y + 0.5f) / n * 2f - 1f), a = frosty ? FeelCore.FrostAt(u, v, 1f) : FeelCore.HurtAt(u, v);
                if (frosty) a *= Mathf.Clamp(0.6f + 0.4f * Mathf.PerlinNoise(x * 0.1f, y * 0.1f) + 0.25f * (Mathf.PerlinNoise(x * 0.45f, y * 0.45f) - 0.5f), 0.3f, 1f); // broken up, never over the cap
                px[y * n + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(a));
            }
            t.SetPixels32(px); t.Apply(); edgeTex[i] = t; edgeFor[i] = key; return t;
        }
        // where and how each overlay is drawn on a w x h screen (the batch sheet tool draws with the same three)
        public static Rect FrostRect(float w, float h, float k) { float s = FeelCore.FrostScale(k); return new Rect(w * (1f - s) * 0.5f, h * (1f - s) * 0.5f, w * s, h * s); }
        public static Color FrostTint => new Color(0.82f, 0.92f, 1f, FeelCore.FrostMax);
        public static Color HurtTint(float red) => new Color(0.85f, 0.05f, 0.03f, FeelCore.HurtMax * Mathf.Clamp01(red));
        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || (Red <= 0.002f && Frost <= 0.002f)) return;
            var was = GUI.color; GUI.depth = 50;
            if (Frost > 0.002f) { GUI.color = FrostTint; GUI.DrawTexture(FrostRect(Screen.width, Screen.height, Frost * K("cold_str", 1f)), EdgeTex(true)); }
            if (Red > 0.002f) { GUI.color = HurtTint(Red); GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), EdgeTex(false)); }
            GUI.color = was;
        }
    }
}
