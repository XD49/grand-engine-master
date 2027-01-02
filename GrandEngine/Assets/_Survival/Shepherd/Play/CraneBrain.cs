using System;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    /// <summary>The look of the canister on the Shepherd's head: the brain, the cold light behind it, the glass, and the faint light under the cowl. One number drives it: alive (1, 0 = dead), and a round that went in turns it deep blue for a moment.
    /// Art's three 128 px pictures lie as text in Resources/Shepherd/brain.txt (Tools~/head_to_text.py)</summary>
    public sealed class CraneBrain
    {
        sealed class Made { public Material Brain, Wall, Puck, Glass; } static readonly Made made = new Made(); [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { made.Brain = made.Wall = made.Puck = made.Glass = null; }
        static readonly Color Cold = new Color(0.10f, 0.55f, 0.95f), Deep = new Color(0.03f, 0.22f, 1f); const float FlashS = 0.35f, DieS = 0.8f; static readonly int AliveId = Shader.PropertyToID("_Alive"), HitId = Shader.PropertyToID("_Hit"), PowerId = Shader.PropertyToID("_Power");
        readonly Renderer[] parts; readonly Light glow; readonly MaterialPropertyBlock block = new MaterialPropertyBlock(); float hit;
        /// <summary>1 alive, 0 dead</summary>
        public float Alive { get; private set; } = 1f; /// <summary>1 as a round goes in, back to 0 in a third of a second</summary>
        public float Flash => hit; /// <summary>How bright the light under the cowl is now</summary>
        public float Glow => glow.enabled ? glow.intensity : 0f;

        public static bool Is(string material) => material == "M_Brain" || material.StartsWith("M_Brain_Fluid", StringComparison.Ordinal);
        public static Material MatOf(string material)
        {
            if (!made.Brain)
            {
                var file = Resources.Load<TextAsset>("Shepherd/brain"); var shader = Resources.Load<Shader>("Shepherd/CraneBrain"); if (!file || !shader) { Debug.LogError("SHEPHERD no Resources/Shepherd/brain.txt or CraneBrain.shader"); return FightBits.Mat("other", Color.grey); }
                Texture2D Pic(string name, bool linear, FilterMode filter) { foreach (var line in file.text.Split('\n')) if (line.StartsWith(name + " ", StringComparison.Ordinal)) { var t = new Texture2D(2, 2, TextureFormat.RGBA32, true, linear) { name = name, filterMode = filter, wrapMode = TextureWrapMode.Repeat }; t.LoadImage(Convert.FromBase64String(line.Substring(name.Length + 1).Trim()), true); return t; } Debug.LogError("SHEPHERD brain.txt has no " + name); return null; }
                Material New(string name, float kind, float strength) { var m = new Material(shader) { name = "crane " + name }; m.SetFloat("_Kind", kind); m.SetFloat("_Strength", strength); return m; }
                made.Brain = New("brain", 0f, 1f); made.Brain.SetTexture("_BaseMap", Pic("T_Crane_Brain", false, FilterMode.Point)); made.Brain.SetTexture("_BumpMap", Pic("T_Crane_Brain_N", true, FilterMode.Bilinear)); made.Wall = New("brain wall", 1f, 1.7f); made.Puck = New("brain puck", 1f, 3.2f);
                var g = made.Glass = New("brain glass", 2f, 1f); g.SetTexture("_BaseMap", Pic("T_Crane_BrainGlass", false, FilterMode.Bilinear)); g.SetFloat("_Src", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); g.SetFloat("_Dst", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); g.SetFloat("_ZW", 0f); g.renderQueue = 2460; g.SetShaderPassEnabled("DepthOnly", false); g.SetShaderPassEnabled("DepthNormals", false);
            }
            return material == "M_Brain" ? made.Brain : material == "M_Brain_Fluid_Back" ? made.Wall : material == "M_Brain_Fluid_Base" ? made.Puck : made.Glass;
        }

        public CraneBrain(Renderer[] parts, Transform head, Vector3 under)
        {
            this.parts = parts; foreach (var r in parts) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            glow = new GameObject("Cowl_Glow").AddComponent<Light>(); glow.transform.SetParent(head, false); glow.transform.localPosition = under; glow.type = LightType.Point; glow.range = 0.6f; glow.shadows = LightShadows.None; glow.color = Cold;
        }
        public void Hit() => hit = 1f;
        /// <summary>strength: the row shepherd.cowl_glow. bright: the row shepherd.brain_glow. cowl: it is on. With it gone the bare canister shines by itself</summary>
        public void Step(float dt, bool dead, bool cowl, float strength, float bright)
        {
            hit = Mathf.Max(0f, hit - dt / FlashS); Alive = Mathf.MoveTowards(Alive, dead ? 0f : 1f, dt / DieS); block.SetFloat(AliveId, Alive); block.SetFloat(HitId, hit); block.SetFloat(PowerId, bright); foreach (var r in parts) r.SetPropertyBlock(block);
            float i = cowl ? strength * Alive * (1f + 0.5f * hit) : 0f; glow.enabled = i > 0.001f; glow.intensity = i; glow.color = Color.Lerp(Cold, Deep, hit);
        }
    }
}
