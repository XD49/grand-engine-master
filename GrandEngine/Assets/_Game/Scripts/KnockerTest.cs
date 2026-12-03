using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Knocker A production test (director 2026-12-03, office item): a test scene only (KnockerTest.unity), the live Knocker
    // (Gleaner brute) is not touched. Shows Art's KnockerA_anim_v03.fbx next to a copy of the Master's grey-box figure,
    // plays the clips, and checks the smash hit (an import event at frame 30) against a test block's damage.
    // Keys: 1 idle, 2 walk (moves at 1.8 m/s), 3 smash, 4 hit_react, 5 death, R reset, +/- more or fewer Knockers.
    public class KnockerTest : MonoBehaviour
    {
        public GameObject model;                    // the FBX model (set by the scene)
        public RuntimeAnimatorController controller;
        public Material material;

        public static KnockerTest I;
        public readonly List<Animator> knockers = new List<Animator>();
        public readonly List<string> log = new List<string>();
        public Transform block; public float blockHp = 100f;
        public float smashStart = -1f;              // Time.time when the last smash started on knocker 0
        public int hits;
        string clip = "idle"; float walkSpeed = 1.8f;

        void Awake()
        {
            I = this;
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground"; ground.transform.localScale = new Vector3(8f, 1f, 8f);
            var gm = new Material(Prim.Lit); gm.SetColor("_BaseColor", new Color(0.22f, 0.23f, 0.24f));
            ground.GetComponent<Renderer>().sharedMaterial = gm;
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional; sun.intensity = 1.1f; sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.4f, 0.42f, 0.46f);
            var cam = new GameObject("Camera").AddComponent<Camera>(); cam.tag = "MainCamera";
            cam.transform.position = new Vector3(9f, 5f, 9f); cam.transform.LookAt(new Vector3(0f, 2.4f, 0f));
            cam.gameObject.AddComponent<AudioListener>();

            // the Master's grey-box figure (as Engineer.Make), 1.8 m, 2 m to the Knocker's left
            var master = new GameObject("Master (1.8 m)").transform; master.position = new Vector3(-3f, 0f, 0f);
            Prim.Shape(PrimitiveType.Capsule, "Torso", master, new Vector3(0.7f, 0.8f, 0.7f), new Vector3(0, 0.8f, 0), new Color(0.95f, 0.7f, 0.15f));
            Prim.Shape(PrimitiveType.Sphere, "Helmet", master, Vector3.one * 0.5f, new Vector3(0, 1.62f, 0), new Color(0.92f, 0.92f, 0.9f));
            Prim.Shape(PrimitiveType.Cube, "Visor", master, new Vector3(0.36f, 0.14f, 0.12f), new Vector3(0, 1.62f, 0.22f), new Color(0.25f, 0.8f, 0.85f));
            Prim.Shape(PrimitiveType.Cube, "Pack", master, new Vector3(0.5f, 0.5f, 0.25f), new Vector3(0, 1.0f, -0.38f), new Color(0.3f, 0.32f, 0.35f));
            master.rotation = Quaternion.LookRotation(Vector3.forward);

            // a test block where the hammer lands (in front of the right foot), 1 x 1 x 1 m
            block = Prim.Shape(PrimitiveType.Cube, "Test block", null, Vector3.one, new Vector3(0f, 0.5f, 3f), new Color(0.5f, 0.45f, 0.4f)).transform;
            SetCount(1);
        }

        public void SetCount(int n)
        {
            n = Mathf.Clamp(n, 1, 64);
            while (knockers.Count > n) { Destroy(knockers[knockers.Count - 1].gameObject); knockers.RemoveAt(knockers.Count - 1); }
            while (knockers.Count < n)
            {
                int i = knockers.Count;
                var go = Instantiate(model); go.name = "KnockerA " + i;
                // row 0 is the one at the origin; the rest in rows behind it, 6 m apart
                go.transform.position = i == 0 ? Vector3.zero : new Vector3(((i - 1) % 8 - 3.5f) * 6f, 0f, -8f - ((i - 1) / 8) * 7f);
                go.transform.rotation = Quaternion.identity; // faces +Z
                if (material) foreach (var r in go.GetComponentsInChildren<Renderer>()) r.sharedMaterial = material;
                var a = go.GetComponent<Animator>(); if (!a) a = go.AddComponent<Animator>();
                a.runtimeAnimatorController = controller; a.applyRootMotion = false; a.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                go.AddComponent<KnockerTestEvents>().index = i;
                knockers.Add(a);
                if (clip != "idle") a.Play(clip, 0, 0f);
            }
        }

        public void Play(string c)
        {
            clip = c;
            for (int i = 0; i < knockers.Count; i++)
            {
                knockers[i].Play(c, 0, 0f);
                if (c != "walk") knockers[i].transform.position = i == 0 ? Vector3.zero : knockers[i].transform.position;
            }
            if (c == "smash") smashStart = Time.time;
            log.Add($"{Time.time:0.00} play {c}");
        }

        public void Hit(int index)
        {
            if (index != 0) return;
            hits++;
            float dt = smashStart >= 0f ? Time.time - smashStart : -1f;
            blockHp -= Knobs.Get("fight_knocker_hit", 35f);
            log.Add($"{Time.time:0.00} SMASH event {dt:0.000} s after the smash started (clip frame {dt * 30f:0.0}); block hp {blockHp:0}");
            if (block) { block.localScale = new Vector3(1f, Mathf.Max(0.1f, blockHp / 100f), 1f); block.position = new Vector3(0f, block.localScale.y * 0.5f, 3f); }
            IsoCamera.Kick(0.3f);
        }

        void Update()
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null)
            {
                if (kb.digit1Key.wasPressedThisFrame) Play("idle");
                if (kb.digit2Key.wasPressedThisFrame) Play("walk");
                if (kb.digit3Key.wasPressedThisFrame) Play("smash");
                if (kb.digit4Key.wasPressedThisFrame) Play("hit_react");
                if (kb.digit5Key.wasPressedThisFrame) Play("death");
                if (kb.rKey.wasPressedThisFrame) { blockHp = 100f; block.localScale = Vector3.one; block.position = new Vector3(0f, 0.5f, 3f); Play("idle"); }
                if (kb.equalsKey.wasPressedThisFrame || kb.numpadPlusKey.wasPressedThisFrame) SetCount(knockers.Count * 2);
                if (kb.minusKey.wasPressedThisFrame || kb.numpadMinusKey.wasPressedThisFrame) SetCount(knockers.Count / 2);
            }
            if (clip == "walk")
                foreach (var a in knockers) { a.transform.position += Vector3.forward * walkSpeed * Time.deltaTime; if (a.transform.position.z > 20f) a.transform.position -= Vector3.forward * 30f; }
        }

        void OnGUI()
        {
            GUI.Label(new Rect(12, 12, 900, 22), $"Knocker A prod test: {knockers.Count} on screen, clip {clip}, {Time.smoothDeltaTime * 1000f:0.0} ms/frame.  1 idle 2 walk 3 smash 4 hit_react 5 death  R reset  +/- count");
            for (int i = Mathf.Max(0, log.Count - 6), y = 36; i < log.Count; i++, y += 20) GUI.Label(new Rect(12, y, 900, 20), log[i]);
        }
    }

    // receives the smash clip's import event (frame 30) on each Knocker
    public class KnockerTestEvents : MonoBehaviour
    {
        public int index;
        public void Smash() { if (KnockerTest.I) KnockerTest.I.Hit(index); }
    }
}
