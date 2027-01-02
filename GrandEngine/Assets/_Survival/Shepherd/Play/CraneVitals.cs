using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    // ALL OF THESE ARE STAND-INS: smoke, sparks, vapour, light. Art 2 designs the real ones on the real model; they hang on IShepherdSigns (ShepherdSigns.cs).
    // THE THREE THINGS THAT LIVE IN IT (the Lead's order of 2 Jan): the core beats red through the gaps, the walk drive smokes black, the arm drive throws
    // sparks. Each has three looks: alive, damaged, dead. They rise from the three empties in Art's model.
    public sealed class CraneVitals
    {
        static readonly Color Red = new Color(1f, 0.1f, 0.05f);
        readonly CraneBody body; readonly EnemyLife life; readonly ShepherdNumbers n; readonly Transform arm, walk; readonly Light core, flame; readonly Vector3 stack; readonly ParticleSystem smoke; float smokeT, sparkT, clock, burst;
        public Vital Core { get; private set; } public Vital Arm { get; private set; } public Vital Walk { get; private set; } public float Beat { get; private set; } /// <summary>How much of its light the core still has</summary>
        public float Glow { get; private set; } = 1f; public int Puffs, Sparks, Beats; public CraneWounds Wounds; /// <summary>It died by its core and the core has not burst yet: seconds left, of so many</summary>
        public float UntilBurst, BurstS = 1f; /// <summary>0 whole, 1 cracked, 2 badly cracked, 3 about to go</summary>
        public int CoreStage { get; private set; } bool up; float crackT; /// <summary>The core got worse (1 to 3), or a beat of a hurt heart (0), or it crackles (-1): to be heard</summary>
        public event System.Action<int> CoreSays;

        public CraneVitals(CraneBody b, EnemyLife l, ShepherdNumbers numbers, Transform armDrive, Transform walkDrive, Vector3 stackTop, Light coreLight)
        {
            body = b; life = l; n = numbers; arm = armDrive; walk = walkDrive; stack = stackTop; core = coreLight; core.color = Red; core.range = 6f; flame = new GameObject("walk drive flame").AddComponent<Light>(); flame.transform.SetParent(walk, false); flame.transform.localPosition = stack; flame.type = LightType.Point; flame.color = new Color(1f, 0.5f, 0.2f); flame.range = 4f; flame.shadows = LightShadows.None; flame.enabled = false; smoke = Smoke(b.transform);
        }

        /// <summary>Once a frame, after the pose. winds: the arm is winding up or swinging; hauls: the weight is being drawn up</summary>
        public void Step(float dt, bool winds, bool hauls, bool open)
        {
            clock += dt; Core = VitalRule.Of(life, "shepherd_core", n.damagedShare); Arm = VitalRule.Of(life, "shepherd_arm_drive", n.damagedShare); Walk = VitalRule.Of(life, "shepherd_walk_drive", n.damagedShare);
            if (Core == Vital.Dead && UntilBurst > 0f) { float u = 1f - UntilBurst / Mathf.Max(0.05f, BurstS); Glow = Beat = Mathf.Lerp(1f, 2.5f, u * u) * n.coreBright * (0.8f + 0.2f * Mathf.PerlinNoise(clock * 17f, 0.3f)); core.enabled = true; core.range = 6f + 8f * u; core.intensity = 14f * Glow; for (crackT += dt * (4f + 14f * u); crackT >= 1f; crackT -= 1f) Leak(14); Wounds?.Step(dt); flame.enabled = false; return; } // it blazes up
            if (Core == Vital.Dead) burst += dt; float flare = Core == Vital.Dead ? Mathf.Exp(-burst * 3.5f) : 0f; // the core bursts: one great light, then dark for ever
            Beat = Core == Vital.Dead ? 0f : Core == Vital.Kept ? 0.4f + 0.06f * Mathf.Sin(clock * 1.2f) : VitalRule.Heart(clock, Core == Vital.Damaged); if (Core != Vital.Dead) Beat *= Glow = Core == Vital.Kept ? 1f : VitalRule.CoreLight(clock, life.Left("shepherd_core") / life.Most("shepherd_core"), n.coreFlickerShare, n.coreBright); core.enabled = Core != Vital.Dead || flare > 0.01f; core.range = 6f + 12f * flare; core.intensity = Core == Vital.Dead ? 90f * flare : (Glow + 11f * Beat) * (open ? 1.5f : 1f);
            int cs = VitalRule.CoreHurt(life, n); if (cs > CoreStage) CoreSays?.Invoke(cs); CoreStage = cs; bool high = Beat > 0.3f * Glow && cs > 0; if (high && !up) { Beats++; CoreSays?.Invoke(0); Leak(cs == 3 ? 16 : 7); } up = high;
            if (cs == 3) for (crackT += dt * 2.2f; crackT >= 1f; crackT -= 1f) { Leak(10); CoreSays?.Invoke(-1); } // it spills: the next rounds in it lose the core
            if (cs > 0) { float gone = Mathf.Clamp01(1f - life.Left("shepherd_core") / (life.Most("shepherd_core") * Mathf.Max(0.01f, n.core1Share))); for (leakT += dt * n.coreLeakS * (0.35f + 0.65f * gone); leakT >= 1f; leakT -= 1f) { var at = Side(out var o); Leaks++; smoke.Emit(new ParticleSystem.EmitParams { position = at, velocity = o * Random.Range(0.5f, 1.1f) + Vector3.up * Random.Range(0.2f, 0.7f), startSize = Mathf.Lerp(0.35f, 0.7f, gone) * Random.Range(0.8f, 1.3f), startLifetime = Random.Range(1f, 1.9f), rotation = Random.Range(0f, 360f), startColor = new Color(0.95f, 0.06f, 0.03f, Random.Range(0.45f, 0.75f)) }, 1); } } // red vapour: the one sign of the core that is seen from far and from any side
            Wounds?.Step(dt); float rate = Walk == Vital.Alive ? 5f : Walk == Vital.Damaged ? 22f : 0f; flame.enabled = Walk == Vital.Damaged; if (flame.enabled) flame.intensity = 3f + 2f * Mathf.PerlinNoise(clock * 9f, 0.3f);
            for (smokeT += dt * rate; smokeT >= 1f; smokeT -= 1f) Puff(1, Walk == Vital.Damaged ? 0.55f : 0.25f, Walk == Vital.Damaged ? 1.6f : 1f);
            if (Walk == Vital.Damaged && Random.value < dt * 12f) FightBits.Burst(FightBits.Puff.Spark, Top, Vector3.up, 2, 1.6f, 0.05f, 0.3f, 0.5f);
            float throws = Arm == Vital.Dead ? 0f : Arm == Vital.Damaged ? 26f : 0f; if (Arm != Vital.Dead) throws += winds ? 48f : hauls ? 24f : 0f;
            for (sparkT += dt * throws; sparkT >= 1f; sparkT -= 1f) Spark(1, 2.2f);
        }
        int side; float leakT; public int Leaks; // read-out
        /// <summary>A gap round the core, each in its turn: front, right, back, left</summary>
        Vector3 Side(out Vector3 way) { var t = body.transform; way = (side = (side + 1) % 4) == 0 ? t.forward : side == 1 ? t.right : side == 2 ? -t.forward : -t.right; return core.transform.position + way * 0.85f + Random.insideUnitSphere * 0.15f; }
        void Leak(int k) { var at = Side(out var o); FightBits.Burst(FightBits.Puff.Ember, at, o + Vector3.up * 0.3f, k, 3f, 0.085f, 0.5f, 1.5f); }
        Vector3 Top => walk.TransformPoint(stack);
        /// <summary>A foot came down: the drive has pushed</summary>
        public void Footfall() { if (Walk != Vital.Dead) Puff(9, 0.6f, 1.9f); }
        /// <summary>The staff struck, or the weight fell</summary>
        public void Blow() { if (Arm != Vital.Dead) Spark(14, 5f); }
        void Spark(int k, float ms) { Sparks += k; FightBits.Burst(FightBits.Puff.Spark, arm.position, (Vector3.down + body.transform.forward * 0.6f).normalized, k, ms, 0.045f, 0.9f, 0.9f); }
        void Puff(int k, float size, float ms)
        {
            Puffs += k; for (int i = 0; i < k; i++) smoke.Emit(new ParticleSystem.EmitParams { position = Top + Random.insideUnitSphere * 0.12f, velocity = Vector3.up * ms * Random.Range(0.7f, 1.2f) - body.transform.forward * Random.Range(0.1f, 0.5f) + Random.insideUnitSphere * 0.2f, startSize = size * Random.Range(0.7f, 1.3f), startLifetime = Random.Range(1.8f, 3.2f), rotation = Random.Range(0f, 360f), startColor = new Color(0.03f, 0.03f, 0.035f, Random.Range(0.45f, 0.75f)) }, 1);
        }
        sealed class Made { public Material Mat; } static readonly Made made = new Made(); static Material mat => made.Mat; [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() => made.Mat = null;
        /// <summary>The smoke's see-through material: made with the first machine</summary>
        internal static Material Soft => mat; internal static ParticleSystem Smoke(Transform on)
        {
            if (!mat)
            {
                const int S = 64; var t = new Texture2D(S, S, TextureFormat.RGBA32, true) { name = "soft puff", wrapMode = TextureWrapMode.Clamp }; var px = new Color32[S * S];
                for (int y = 0; y < S; y++) for (int x = 0; x < S; x++) { float u = (x + 0.5f) / S * 2f - 1f, v = (y + 0.5f) / S * 2f - 1f, r = Mathf.Sqrt(u * u + v * v) + (Mathf.PerlinNoise(x * 0.11f, y * 0.11f) - 0.5f) * 0.45f; float a = Mathf.Clamp01(1.15f - r * 1.25f); px[y * S + x] = new Color32(255, 255, 255, (byte)(255f * a * a * (3f - 2f * a))); }
                t.SetPixels32(px); t.Apply(true, true); made.Mat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")) { name = "crane smoke", renderQueue = 3000 }; mat.SetTexture("_BaseMap", t); mat.SetFloat("_Surface", 1f); mat.SetFloat("_SrcBlend", 5f); mat.SetFloat("_DstBlend", 10f); mat.SetFloat("_ZWrite", 0f); mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); mat.SetOverrideTag("RenderType", "Transparent");
            }
            var g = new GameObject("walk drive smoke"); g.transform.SetParent(on, false); var p = g.AddComponent<ParticleSystem>(); p.Stop(); var m = p.main; m.playOnAwake = false; m.loop = false; m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = 400; m.gravityModifier = -0.03f; var e = p.emission; e.enabled = false; var sh = p.shape; sh.enabled = false;
            var size = p.sizeOverLifetime; size.enabled = true; size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, 2.6f)); var col = p.colorOverLifetime; col.enabled = true; var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.08f), new GradientAlphaKey(0.6f, 0.5f), new GradientAlphaKey(0f, 1f) }); col.color = gr;
            var rr = g.GetComponent<ParticleSystemRenderer>(); rr.sharedMaterial = mat; rr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; p.Play(); return p;
        }
    }
}
