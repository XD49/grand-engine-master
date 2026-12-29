using GE.Survival.Core;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Camp
{
    // What every buried box is made of: the first one by the crash (Expedition) and the world's (WorldBoxes). Moved out of Expedition for BOX-LOOT-1, the same numbers
    static class BoxParts
    {
        /// <summary>The steam over the warm slit. big 1 = the first box's 2 to 3 m wisp, seen from 30 to 60 m; more = a wider and taller column, made to be seen from further</summary>
        public static ParticleSystem Steam(Transform root, Vector3 at, CampSettings s, float big, out Light slitLight, float foot = 1f)
        {
            foot = Mathf.Clamp(foot, 1f, 4f); // how much thicker the column is at its foot: more puffs, some that die low, wider at birth and seen at once (1 = the thin wisp)
            float wide = Mathf.Lerp(1f, big, 0.55f), life = Mathf.Sqrt(big); // the column's height goes with life x rise = big; it widens less than it grows, so a tall one stays thin
            var go = new GameObject("Box steam"); go.transform.SetParent(root, false); go.transform.position = at;
            var steam = go.AddComponent<ParticleSystem>(); steam.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var m = steam.main; m.loop = true; m.playOnAwake = false; m.startLifetime = new ParticleSystem.MinMaxCurve(2.8f * life / foot, 4.6f * life); m.startSpeed = 0f;
            m.startSize = new ParticleSystem.MinMaxCurve(0.22f * wide, 0.42f * wide); m.startColor = s.steamColour; m.startRotation = new ParticleSystem.MinMaxCurve(0f, 2f * Mathf.PI); m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = Mathf.CeilToInt(200 * life * foot);
            var e = steam.emission; e.rateOverTime = s.steamRate * foot; var sh = steam.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = 0.06f;
            var steamVel = steam.velocityOverLifetime; steamVel.enabled = true; steamVel.space = ParticleSystemSimulationSpace.World;
            steamVel.x = new ParticleSystem.MinMaxCurve(0f, 0f); steamVel.y = new ParticleSystem.MinMaxCurve(0.6f * life, 0.85f * life); steamVel.z = new ParticleSystem.MinMaxCurve(0f, 0f);
            var turn = steam.rotationOverLifetime; turn.enabled = true; turn.z = new ParticleSystem.MinMaxCurve(-0.4f, 0.4f);
            var stir = steam.noise; stir.enabled = true; stir.strength = 0.35f * life; stir.frequency = 0.35f / life; stir.scrollSpeed = 0.3f; stir.damping = false; // the air stirs it: strands, not one lump
            var sz = steam.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, Mathf.Min(foot, 3f), 1f, 4.5f));
            var col = steam.colorOverLifetime; col.enabled = true; var gr = new Gradient();
            gr.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.12f / (foot * foot)), new GradientAlphaKey(0.45f, 0.55f), new GradientAlphaKey(0f, 1f) });
            col.color = gr;
            var r = go.GetComponent<ParticleSystemRenderer>(); var mat = SteamMat(); if (mat) r.sharedMaterial = mat; r.receiveShadows = false;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            slitLight = new GameObject("slit light").AddComponent<Light>(); slitLight.transform.SetParent(go.transform, false); slitLight.transform.localPosition = Vector3.up * 0.4f;
            slitLight.type = LightType.Point; slitLight.range = 3f; slitLight.color = new Color(1f, 0.62f, 0.3f); slitLight.intensity = 0f; slitLight.shadows = LightShadows.None;
            steam.Play(); return steam;
        }
        // ONE-F-1: F is the box's only while he looks at it more than at a loose thing or a piece of wood (the take's own rule: degrees off the aim, and 5 a metre); a hold begun on the box stays its own.
        static GE.Survival.Loop.LoopInventory bag;
        public static bool OwnsF(Camera cam, Transform body, Vector3 box, GE.Survival.FireScene.WoodFireRig wood, bool holding)
        {
            if (!bag) bag = Object.FindAnyObjectByType<GE.Survival.Loop.LoopInventory>(); if (!bag) return true;
            if (!holding || !FKey.Owned)
            {
                if (wood && wood.Aimed != null && wood.AimedDirect) return false;
                var f = cam.transform.forward; Vector2 F2(Vector3 v) => new Vector2(v.x, v.z);
                if (bag.ItemAimed(out float loose) && loose < GE.Survival.FireScene.FireRig.AimCostOf(new Vector2(f.x, f.z).normalized, F2(cam.transform.position), F2(body.position), F2(box))) return false;
            }
            FKey.Own(); return true;
        }
        static Material steamMat;
        // one material for every box's steam
        static Material SteamMat()
        {
            if (steamMat) return steamMat; var sd = Shader.Find("GE/BoxSteam"); if (!sd) { Debug.LogError("BOX steam: shader GE/BoxSteam missing"); return null; }
            const int n = 64; var tex = new Texture2D(n, n, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, name = "steam puff" };
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f, d = Mathf.Sqrt(u * u + v * v); // ragged: soft at the rim, torn by two sizes of noise
                float torn = Mathf.Clamp01((Mathf.PerlinNoise(x * 0.07f + 3.1f, y * 0.07f + 7.7f) * 0.7f + Mathf.PerlinNoise(x * 0.19f + 11.3f, y * 0.19f + 2.9f) * 0.3f - 0.3f) * 2.2f);
                float a = Mathf.Clamp01((1f - d) * 1.5f); tex.SetPixel(x, y, new Color(1f, 1f, 1f, a * a * torn));
            }
            tex.Apply(); steamMat = new Material(sd) { name = "box steam", renderQueue = 3000 }; steamMat.SetTexture("_MainTex", tex); return steamMat;
        }
        /// <summary>The steam's light, once a frame: as bright as a falling flake (SnowIntensity's rule: the lit snow, never darker than the air); at night a little over the air, and a share of it is left by the fog near him</summary>
        public static void LightSteam(OneRig one, CampSettings s)
        {
            var mat = SteamMat(); if (!mat || !one) return; var look = one.GetComponent<GE.Survival.WeatherLook.DayLook>(); var snow = one.GetComponent<GE.Survival.WeatherLook.SnowIntensity>();
            float day = look ? look.Day : one.Clock != null ? one.Clock.Light : 1f; var c = snow && snow.Settings ? GE.Survival.WeatherLook.SnowIntensity.FlakeColour(snow.Settings, day) : RenderSettings.fogColor * 1.2f;
            c *= Mathf.Lerp(s.steamNightOver, 1f, day); c.a = 1f; mat.SetColor("_Air", c); mat.SetFloat("_Leave", s.steamNightLeft * (1f - day)); mat.SetFloat("_LeaveM", s.steamNightM);
        }
        public static void Lean(ParticleSystem steam, Vector2 push)
        {
            var v = steam.velocityOverLifetime;
            v.x = new ParticleSystem.MinMaxCurve(push.x * 0.8f, push.x * 1.2f); v.z = new ParticleSystem.MinMaxCurve(push.y * 0.8f, push.y * 1.2f);
        }
        /// <summary>The snow over a box: its height + buryM, feathered out to the snow as it lies</summary>
        public static void Hump(GroundData g, Vector3 at, CampSettings s)
        {
            float want = s.boxSize.y + s.buryM, rIn = Mathf.Max(s.boxSize.x, s.boxSize.z) * 0.6f, rOut = rIn + s.humpFeatherM;
            g.Nearest(at.x, at.z, out int ci, out int cj); int n = Mathf.CeilToInt(rOut / g.Cell);
            for (int j = cj - n; j <= cj + n; j++) for (int i = ci - n; i <= ci + n; i++)
            {
                if (!g.InRange(i, j)) continue; float r = Vector2.Distance(new Vector2(i - ci, j - cj) * g.Cell, Vector2.zero); if (r > rOut) continue;
                float cur = g.SnowAt(i, j), tgt = Mathf.Lerp(want, cur, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(rIn, rOut, r)));
                if (tgt > cur) g.AddSnow(i, j, tgt - cur);
            }
        }
        /// <summary>The lid, hinged on the buried end (its parent is the hinge), and the light from inside</summary>
        public static Transform Lid(Transform boxT, Material boxMat, out Light inner)
        {
            var hinge = new GameObject("Box lid hinge").transform; hinge.SetParent(boxT, false); hinge.localPosition = new Vector3(-0.5f, 0.5f, 0f);
            var lid = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; lid.name = "Box lid"; Object.Destroy(lid.GetComponent<Collider>()); lid.SetParent(hinge, false);
            lid.localPosition = new Vector3(0.5f, 0.04f, 0f); lid.localScale = new Vector3(1.02f, 0.08f, 1.02f); lid.GetComponent<MeshRenderer>().sharedMaterial = boxMat;
            inner = new GameObject("Box inner light").AddComponent<Light>(); inner.transform.SetParent(boxT, false); inner.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            inner.type = LightType.Point; inner.color = new Color(1f, 0.62f, 0.3f); inner.range = 3f; inner.intensity = 3f; inner.shadows = LightShadows.None;
            return lid;
        }
    }
}
