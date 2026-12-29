using GE.Survival.Core;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Camp
{
    // What every buried box is made of: the first one by the crash (Expedition) and the world's (WorldBoxes). Moved out of Expedition for BOX-LOOT-1, the same numbers
    static class BoxParts
    {
        /// <summary>The steam over the warm slit. big 1 = the first box's 2 to 3 m wisp, seen from 30 to 60 m; more = a wider and taller column, made to be seen from further</summary>
        public static ParticleSystem Steam(Transform root, Vector3 at, CampSettings s, float big, out Light slitLight)
        {
            float wide = big, life = Mathf.Sqrt(big); // the column's height goes with life x rise = big
            var go = new GameObject("Box steam"); go.transform.SetParent(root, false); go.transform.position = at;
            var steam = go.AddComponent<ParticleSystem>(); steam.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var m = steam.main; m.loop = true; m.playOnAwake = false; m.startLifetime = new ParticleSystem.MinMaxCurve(3.4f * life, 4.4f * life); m.startSpeed = 0f;
            m.startSize = new ParticleSystem.MinMaxCurve(0.3f * wide, 0.45f * wide); m.startColor = s.steamColour; m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = Mathf.CeilToInt(200 * life);
            var e = steam.emission; e.rateOverTime = s.steamRate; var sh = steam.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = 0.06f;
            var steamVel = steam.velocityOverLifetime; steamVel.enabled = true; steamVel.space = ParticleSystemSimulationSpace.World;
            steamVel.x = new ParticleSystem.MinMaxCurve(0f, 0f); steamVel.y = new ParticleSystem.MinMaxCurve(0.6f * life, 0.85f * life); steamVel.z = new ParticleSystem.MinMaxCurve(0f, 0f);
            var sz = steam.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 4.5f));
            var col = steam.colorOverLifetime; col.enabled = true; var gr = new Gradient();
            gr.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.15f), new GradientAlphaKey(0.75f, 0.6f), new GradientAlphaKey(0f, 1f) });
            col.color = gr;
            var r = go.GetComponent<ParticleSystemRenderer>(); var sd = Shader.Find("Universal Render Pipeline/Particles/Simple Lit");
            var tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
            for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++) { float d = new Vector2(x - 15.5f, y - 15.5f).magnitude / 15.5f; tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(1f - d) * Mathf.Clamp01(1f - d))); }
            tex.Apply();
            if (sd) { var mat = new Material(sd) { name = "box steam" }; mat.SetFloat("_Surface", 1f); mat.SetFloat("_Blend", 0f); mat.SetOverrideTag("RenderType", "Transparent");
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha); mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); mat.SetInt("_ZWrite", 0);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); mat.renderQueue = 3000; mat.SetTexture("_BaseMap", tex); mat.SetColor("_BaseColor", Color.white); r.sharedMaterial = mat; }
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            slitLight = new GameObject("slit light").AddComponent<Light>(); slitLight.transform.SetParent(go.transform, false); slitLight.transform.localPosition = Vector3.up * 0.4f;
            slitLight.type = LightType.Point; slitLight.range = 3f; slitLight.color = new Color(1f, 0.62f, 0.3f); slitLight.intensity = 0f; slitLight.shadows = LightShadows.None;
            steam.Play(); return steam;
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
