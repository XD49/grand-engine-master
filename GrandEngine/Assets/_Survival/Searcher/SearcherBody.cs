using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace GE.Survival.Searcher
{
    // SEARCHER-1's STAND-IN body, sound and blown snow: plain shapes made in code (art comes after the director's verdict), and sounds the
    // project already has, chopped like rotor blades. Nothing here decides anything.
    public sealed class SearcherBody : MonoBehaviour
    {
        SearcherRig rig; SearcherSettings S; Transform lamp; readonly List<Transform> rotors = new List<Transform>(); readonly List<Collider> shells = new List<Collider>();
        Material steel, dark, glass, puff; Mesh hullMesh; ParticleSystem snow, smoke; ParticleSystemForceField push; AudioSource wind, hum; RotorChop chopA, chopB; float turning = 1f, flicker, hurt = 1f, wokeN; bool alive = true; ParticleSystem flakes; bool flakesWere; Texture2D soft; float flakeT = -9f;
        public Vector3 Lamp => lamp.position;
        public float LampShare => !alive ? 0f : Time.time < flicker && Mathf.PerlinNoise(Time.time * 30f, 0.2f) < 0.45f ? 0.35f : 1f;
        public float SoundNow => wind ? wind.volume : 0f; public int PuffsNow => snow ? snow.particleCount : 0; public float BlowNow { get; private set; }

        public static SearcherBody Make(SearcherRig r, SearcherSettings s) { var go = new GameObject("body (stand-in)"); go.transform.SetParent(r.transform, false); var b = go.AddComponent<SearcherBody>(); b.rig = r; b.S = s; b.Build(); return b; }

        static Material Lit(Color c, float metal, float smooth) { var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = c }; m.SetColor("_BaseColor", c); m.SetFloat("_Metallic", metal); m.SetFloat("_Smoothness", smooth); return m; }
        void Build()
        {
            steel = Lit(new Color(0.16f, 0.17f, 0.19f), 0.3f, 0.35f); dark = Lit(new Color(0.06f, 0.06f, 0.07f), 0.1f, 0.2f); glass = new Material(Shader.Find("Universal Render Pipeline/Unlit")); glass.SetColor("_BaseColor", new Color(3f, 3f, 3f));
            float k = S.sizeM / 12f; transform.localScale = Vector3.one * k; var parts = new List<CombineInstance>();
            void Part(PrimitiveType t, Vector3 at, Vector3 size, Quaternion q) { parts.Add(new CombineInstance { mesh = Prim(t), transform = Matrix4x4.TRS(at, q, size) }); }
            var id = Quaternion.identity;
            // a flying tank: a long thick hull with sloped plates, a deck and a belly block, four square rotor housings of thick walls at the corners (12 m in all)
            void Box(float x, float y, float z, float w, float h, float l, float rx = 0f, float ry = 0f, float rz = 0f) => Part(PrimitiveType.Cube, new Vector3(x, y, z), new Vector3(w, h, l), Quaternion.Euler(rx, ry, rz));
            Box(0f, 0f, 0f, 4.4f, 2f, 9f); Box(0f, 1.25f, -0.8f, 3.2f, 0.9f, 5.2f); Box(0f, -1.25f, 0.2f, 3.2f, 0.8f, 6.2f); Box(0f, 0.25f, 4.6f, 4.2f, 2.1f, 1.1f, 32f); Box(0f, -0.5f, 4.5f, 4f, 1.4f, 1f, -28f); Box(0f, 0.5f, -5f, 3.6f, 2.2f, 1.6f); Box(0f, 1.9f, -2.6f, 1.6f, 0.8f, 1.6f); Box(-1.1f, 1.9f, 0.9f, 0.5f, 0.7f, 1.8f); Box(1.1f, 1.9f, 0.9f, 0.5f, 0.7f, 1.8f);
            foreach (int q in new[] { -1, 1 }) { Box(q * 2.35f, 0.2f, 0f, 0.35f, 1.5f, 7.6f, 0f, 0f, q * 9f); for (int j = -1; j <= 1; j++) Box(q * 2.6f, 0.1f, j * 2.1f, 0.25f, 1.1f, 1.7f, 0f, 0f, q * 9f); }
            Part(PrimitiveType.Cylinder, new Vector3(0f, -1.8f, 2.6f), new Vector3(2.2f, 0.3f, 2.2f), id); // the lamp's turning ring
            for (int i = 0; i < 4; i++)
            {
                float x = i % 2 == 0 ? -4.2f : 4.2f, z = i < 2 ? 3.3f : -3.3f; var c = new Vector3(x, 0.3f, z); Box(x, 0.3f, z + 1.6f, 3.6f, 1.5f, 0.45f); Box(x, 0.3f, z - 1.6f, 3.6f, 1.5f, 0.45f); Box(x + 1.6f, 0.3f, z, 0.45f, 1.5f, 3.6f); Box(x - 1.6f, 0.3f, z, 0.45f, 1.5f, 3.6f); Box(x, 0.1f, z, 3.2f, 0.3f, 0.4f); Box(x, 0.1f, z, 0.9f, 0.8f, 0.9f);
                var rt = new GameObject("rotor").transform; rt.SetParent(transform, false); rt.localPosition = c + Vector3.up * 0.35f; rotors.Add(rt); for (int j = 0; j < 2; j++) Piece(PrimitiveType.Cube, rt, Vector3.zero, new Vector3(0.34f, 0.06f, 2.6f), Quaternion.Euler(0f, j * 90f, 8f), dark);
                var bc = gameObject.AddComponent<BoxCollider>(); bc.center = c; bc.size = new Vector3(3.6f, 1.5f, 3.6f); shells.Add(bc);
            }
            hullMesh = new Mesh { name = "searcher stand-in", indexFormat = IndexFormat.UInt32 }; hullMesh.CombineMeshes(parts.ToArray(), true, true); var h = new GameObject("hull"); h.transform.SetParent(transform, false); h.AddComponent<MeshFilter>().sharedMesh = hullMesh; h.AddComponent<MeshRenderer>().sharedMaterial = steel;
            var mid = gameObject.AddComponent<BoxCollider>(); mid.center = new Vector3(0f, 0.1f, -0.3f); mid.size = new Vector3(4.6f, 2.8f, 10.8f); shells.Add(mid);
            // the lamp hangs under the front, clear of the shells so that its own line of sight starts free
            lamp = Piece(PrimitiveType.Sphere, transform, new Vector3(0f, -2.3f, 2.6f), new Vector3(1.5f, 1.5f, 1.5f), id, glass); lamp.name = "lamp";
            var rb = gameObject.AddComponent<Rigidbody>(); rb.isKinematic = true; rb.useGravity = false;
            Blown(); Sounds();
        }
        static readonly Dictionary<PrimitiveType, Mesh> prims = new Dictionary<PrimitiveType, Mesh>();
        static Mesh Prim(PrimitiveType t) { if (prims.TryGetValue(t, out var m) && m) return m; var g = GameObject.CreatePrimitive(t); m = g.GetComponent<MeshFilter>().sharedMesh; DestroyImmediate(g); return prims[t] = m; }
        static Transform Piece(PrimitiveType t, Transform under, Vector3 at, Vector3 size, Quaternion q, Material m) { var g = new GameObject(t.ToString()); g.transform.SetParent(under, false); g.transform.localPosition = at; g.transform.localRotation = q; g.transform.localScale = size; g.AddComponent<MeshFilter>().sharedMesh = Prim(t); var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = m; return g.transform; }

        // ---- the blown snow: powder driven outward over the ground under it, and the falling flakes pushed away. Only seen: the snow's depth does not change ----
        void Blown()
        {
            soft = new Texture2D(32, 32, TextureFormat.RGBA32, false); for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++) { float d = new Vector2(x - 15.5f, y - 15.5f).magnitude / 15.5f; float a = Mathf.Clamp01(1f - d); soft.SetPixel(x, y, new Color(1f, 1f, 1f, a * a * (0.7f + 0.3f * Mathf.PerlinNoise(x * 0.3f, y * 0.3f)))); } soft.Apply();
            puff = new Material(Shader.Find("Sprites/Default")) { mainTexture = soft };
            snow = Puffs("blown snow", 900); smoke = Puffs("smoke", 200); var g = new GameObject("downwash"); g.transform.SetParent(rig.transform, false); push = g.AddComponent<ParticleSystemForceField>(); push.shape = ParticleSystemForceFieldShape.Sphere; push.startRange = 0f; push.endRange = 26f; push.gravityFocus = 0f; push.gravity = 0f;
        }
        ParticleSystem Puffs(string n, int most)
        {
            var g = new GameObject(n); g.transform.SetParent(rig.transform.parent, false); var p = g.AddComponent<ParticleSystem>(); p.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); var m = p.main; m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = most; m.startSpeed = 0f; m.playOnAwake = false; m.loop = true;
            var em = p.emission; em.enabled = false; var sh = p.shape; sh.enabled = false; var c = p.colorOverLifetime; c.enabled = true; var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.15f), new GradientAlphaKey(0f, 1f) }); c.color = gr;
            var z = p.sizeOverLifetime; z.enabled = true; z.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.35f, 1f, 1f)); var l = p.limitVelocityOverLifetime; l.enabled = true; l.dampen = 0.06f; l.limit = 1.5f; var r = g.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = puff; r.shadowCastingMode = ShadowCastingMode.Off; p.Play(); return p;
        }
        void Puff(ParticleSystem p, Vector3 at, Vector3 v, float size, float life, Color c) => p.Emit(new ParticleSystem.EmitParams { position = at, velocity = v, startSize = size, startLifetime = life, startColor = c, rotation = Random.value * 360f }, 1);
        // the cloud takes the day's brightness, and the lamp's where the lamp is on it
        Color Shade(Vector3 at, float a, float grey = 0.9f) { float day = rig.One.Clock != null ? Mathf.Clamp01(rig.One.Clock.Light) : 1f; var q = at - rig.Pool; q.y = 0f; float lit = alive && q.magnitude < S.lightM * 0.5f ? 0.55f : 0f; float b = grey * Mathf.Max(Mathf.Lerp(0.07f, 0.95f, day), lit); return new Color(b, b, b * 1.03f, a); }
        void Blow(float dt)
        {
            var p = rig.transform.position; float h = p.y - rig.Crash.GroundY(p.x, p.z); float k = BlowNow = alive ? S.blow * Mathf.Clamp01(1.15f - h / 45f) * turning : 0f;
            wokeN += k * 130f * dt; var g = rig.One.Valley.Ground;
            while (wokeN >= 1f)
            {
                wokeN -= 1f; float a = Random.value * Mathf.PI * 2f, r = Mathf.Lerp(2f, 11f, Mathf.Sqrt(Random.value)); var o = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)); var q = p + o * r; if (!g.Contains(q.x, q.z) || g.LooseDepth(q.x, q.z) < 0.03f) continue; // no loose snow there: nothing flies
                q.y = g.SurfaceHeight(q.x, q.z) + 0.25f; Puff(snow, q, o * Random.Range(5f, 11f) * (0.5f + k) + Vector3.up * Random.Range(0.3f, 1.6f), Random.Range(1.6f, 4.2f), Random.Range(1.2f, 2.6f), Shade(q, 0.34f * Mathf.Clamp01(0.4f + k)));
            }
            push.transform.position = new Vector3(p.x, p.y - h * 0.5f, p.z); push.gravity = -0.9f * k; push.directionY = -6f * k;
            if (!flakes && Time.time - flakeT > 1f) { flakeT = Time.time; foreach (var f in FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None)) if (f.name == "Falling snow") { flakes = f; var x = f.externalForces; flakesWere = x.enabled; x.enabled = true; x.multiplier = 1f; x.influenceFilter = ParticleSystemGameObjectFilter.List; x.AddInfluence(push); break; } } // only this field, so nothing else can begin to push the snowfall
        }

        // ---- the sound: two of the project's own loops, chopped ----
        void Sounds()
        {
            wind = Loop("wind_blizzard_loop", 0.8f, out chopA); hum = Loop("hum_buried_loop", 1.5f, out chopB);
        }
        AudioSource Loop(string clip, float pitch, out RotorChop chop)
        {
            var g = new GameObject("sound " + clip); g.transform.SetParent(transform, false); var a = g.AddComponent<AudioSource>(); a.clip = Resources.Load<AudioClip>("Sfx/" + clip); if (!a.clip) Debug.LogWarning("SEARCHER: no sound " + clip); a.loop = true; a.spatialBlend = 1f; a.pitch = pitch; a.dopplerLevel = 0.3f; a.playOnAwake = false; a.volume = 0f; a.priority = 32;
            a.rolloffMode = AudioRolloffMode.Custom; a.maxDistance = 320f; a.SetCustomCurve(AudioSourceCurveType.CustomRolloff, new AnimationCurve(new Keyframe(0f, 1f, 0f, 0f), new Keyframe(0.06f, 0.95f), new Keyframe(0.2f, 0.55f), new Keyframe(0.5f, 0.2f), new Keyframe(1f, 0f, 0f, 0f))); chop = g.AddComponent<RotorChop>(); if (a.clip) a.Play(); return a;
        }
        void Sound()
        {
            float v = S.loud * Mathf.Clamp01(turning); chopA.Hz = chopB.Hz = 11.5f * Mathf.Lerp(0.5f, 1f, turning); chopA.Deep = 0.85f; chopB.Deep = 0.6f; wind.volume = Sfx.Vol("searcher", 1.6f * v); hum.volume = Sfx.Vol("searcher", 1.2f * v); wind.pitch = 0.8f * Mathf.Lerp(0.5f, 1f, turning); hum.pitch = 1.5f * Mathf.Lerp(0.5f, 1f, turning);
        }

        // ---- what happens to it ----
        public void Struck(float healthLeft) { hurt = healthLeft; flicker = Time.time + 0.25f; }
        public void Dead() { alive = false; glass.SetColor("_BaseColor", new Color(0.05f, 0.05f, 0.05f)); Sfx.Play("machine_die", transform.position, 1f, 0.5f); Sfx.Play("breaker_windup", transform.position, 1f, 0.6f); }
        public void Crashed(bool solid)
        {
            Sfx.Play("blast_small", transform.position, 1f, 0.55f); Sfx.Play("breaker_crash", transform.position, 1f, 0.6f); foreach (var c in shells) c.enabled = solid; // it came down on him: he can walk out of it
            for (int i = 0; i < 160; i++) { var o = Quaternion.Euler(0f, Random.value * 360f, 0f) * Vector3.forward; var q = transform.position + o * Random.Range(1f, S.sizeM * 0.5f); Puff(snow, q, o * Random.Range(4f, 15f) + Vector3.up * Random.Range(1f, 7f), Random.Range(2f, 6f), Random.Range(1.5f, 4f), Shade(q, 0.5f)); }
        }
        float smokeN;
        void LateUpdate()
        {
            float dt = Time.deltaTime; if (dt <= 0f) return; turning = Mathf.MoveTowards(turning, alive ? 1f : 0f, dt * 0.35f); for (int i = 0; i < rotors.Count; i++) rotors[i].Rotate(0f, (i % 2 == 0 ? 1f : -1f) * 1050f * turning * dt, 0f, Space.Self);
            Blow(dt); Sound(); smokeN += dt * (alive ? (hurt < 0.5f ? 14f : 0f) : rig.Falling ? 40f : 7f);
            while (smokeN >= 1f) { smokeN -= 1f; var q = transform.position + Random.insideUnitSphere * 1.2f; Puff(smoke, q, Vector3.up * Random.Range(1f, 3f) + Random.insideUnitSphere, Random.Range(1.5f, 4f), Random.Range(2f, 4.5f), Shade(q, 0.5f, 0.12f)); }
        }
        void OnDestroy()
        {
            if (flakes) { var x = flakes.externalForces; x.RemoveInfluence(push); x.enabled = flakesWere; } foreach (var o in new Object[] { snow ? snow.gameObject : null, smoke ? smoke.gameObject : null, push ? push.gameObject : null, steel, dark, glass, puff, hullMesh, soft }) if (o) Destroy(o);
        }
    }

    // the blades: the loop's loudness is cut many times a second, in the audio itself (a volume set each frame is too coarse for it)
    public sealed class RotorChop : MonoBehaviour
    {
        public volatile float Hz = 11.5f, Deep = 0.8f; double at; float rate; void Awake() => rate = AudioSettings.outputSampleRate;
        void OnAudioFilterRead(float[] data, int channels)
        {
            if (rate <= 0f) return; double step = Hz / rate; float deep = Deep;
            for (int i = 0; i < data.Length; i += channels) { at += step; if (at >= 1.0) at -= 1.0; float u = (float)at; float beat = u < 0.12f ? u / 0.12f : Mathf.Exp(-(u - 0.12f) * 5f); float k = (1f - deep + deep * beat) * 1.3f; for (int c = 0; c < channels; c++) data[i + c] *= k; }
        }
    }
}
