using System.Collections.Generic;
using GE.Survival.AnimMix;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground
{
    // CLIMB-1: the free-climb piece of the playground, added from outside (PlaygroundHost is not touched): the climbing-gear switch (N, off at the start),
    // its label, the live settings, and a lane of five 6 m faces (55, 65, 75 with a 1 m gap, 85, 90 degrees) in the free strip between the yard and the slopes.
    public sealed class PlaygroundFreeClimb : MonoBehaviour
    {
        public const float FaceH = 6f, FootZ = -38.5f, Top = 3f;
        public struct Face { public string Name; public float Deg, X, W, Gap; public Vector3 Foot => new Vector3(X, 0f, FootZ); public Vector3 CrestAt => new Vector3(X, FaceH, FootZ + (Deg >= 89.5f ? 0f : FaceH / Mathf.Tan(Deg * Mathf.Deg2Rad))); }
        public static readonly Face[] Faces =
        {
            new Face { Name = "face 55", Deg = 55f, X = 7f, W = 4.5f }, new Face { Name = "face 65", Deg = 65f, X = 14f, W = 4.5f }, new Face { Name = "face 75 with a 1 m gap", Deg = 75f, X = 22f, W = 9f, Gap = 1f },
            new Face { Name = "face 85", Deg = 85f, X = 30.5f, W = 4.5f }, new Face { Name = "face 90", Deg = 90f, X = 37.5f, W = 4.5f },
        };
        public PlaygroundHost Host { get; private set; } public FreeClimber Climb { get; private set; }
        Font font; Material signMat; GUIStyle style;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() { var h = FindAnyObjectByType<PlaygroundHost>(); if (h && !h.GetComponent<PlaygroundFreeClimb>()) h.gameObject.AddComponent<PlaygroundFreeClimb>().Host = h; }

        void Update()
        {
            if (!Host || !Host.Ready || !Host.Climber) return;
            if (!Climb)
            {
                Lane(); Climb = gameObject.AddComponent<FreeClimber>(); var s = Resources.Load<FreeClimbSettings>("FreeClimbSettings"); if (!s) { Debug.LogError("CLIMB-1: no FreeClimbSettings"); enabled = false; return; }
                Climb.S = Instantiate(s); Climb.S.name = s.name + " (Play copy)"; Climb.Climber = Host.Climber; Climb.Cam = Host.Camera;
            }
            if (!Climb.Body) Climb.Body = Host.Body;
            var kb = Keyboard.current; if (kb != null && Host.Input.enabled && kb.nKey.wasPressedThisFrame) Climb.Gear = !Climb.Gear;
        }

        void Lane()
        {
            var root = new GameObject("Free climb lane (CLIMB-1)").transform; root.SetParent(transform, false);
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); signMat = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = "FreeClimbSign" };
            signMat.SetFloat("_AlphaClip", 1f); signMat.EnableKeyword("_ALPHATEST_ON"); signMat.SetFloat("_Cutoff", 0.4f); signMat.SetFloat("_Cull", 0f); signMat.SetColor("_BaseColor", new Color(0.08f, 0.08f, 0.1f));
            var rock = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "free climb face" }; rock.SetColor("_BaseColor", new Color(0.36f, 0.4f, 0.44f)); rock.SetFloat("_Smoothness", 0.1f);
            foreach (var f in Faces)
            {
                if (f.Gap <= 0f) Wedge(root, f.Name, f.X, f.W, f.Deg, rock);
                else { float w = (f.W - f.Gap) * 0.5f; Wedge(root, f.Name + ", left", f.X - (f.Gap + w) * 0.5f, w, f.Deg, rock); Wedge(root, f.Name + ", right", f.X + (f.Gap + w) * 0.5f, w, f.Deg, rock); }
                Sign(root, $"{f.Deg:0}°" + (f.Gap > 0f ? "  gap 1 m" : ""), new Vector3(f.X, 0.04f, FootZ - 1.6f), 0.9f);
            }
            Sign(root, "FREE CLIMB  (N: climbing gear)", new Vector3(22f, 0.04f, FootZ - 3.2f), 0.9f); signMat.SetTexture("_BaseMap", font.material.mainTexture); Font.textureRebuilt += Rebuilt;
        }
        void Rebuilt(Font f) { if (f == font && signMat) signMat.SetTexture("_BaseMap", f.material.mainTexture); }
        void OnDestroy() { Font.textureRebuilt -= Rebuilt; }
        static void Wedge(Transform root, string name, float x, float w, float deg, Material mat)
        {
            float run = deg >= 89.5f ? 0f : FaceH / Mathf.Tan(deg * Mathf.Deg2Rad), x0 = x - w * 0.5f, x1 = x + w * 0.5f, z0 = FootZ, z1 = FootZ + run, z2 = z1 + Top; const float b = -0.5f; float zb = z0 + b * (deg >= 89.5f ? 0f : 1f / Mathf.Tan(deg * Mathf.Deg2Rad));
            var side = new[] { new Vector2(zb, b), new Vector2(z1, FaceH), new Vector2(z2, FaceH), new Vector2(z2, b) }; var v = new List<Vector3>(); var t = new List<int>();
            void Quad(Vector3 p, Vector3 q, Vector3 r, Vector3 s) { int i = v.Count; v.Add(p); v.Add(q); v.Add(r); v.Add(s); t.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 }); }
            Vector3 At(int i, float xx) => new Vector3(xx, side[i % 4].y, side[i % 4].x);
            for (int i = 0; i < 4; i++) Quad(At(i, x0), At(i + 1, x0), At(i + 1, x1), At(i, x1));
            Quad(At(0, x0), At(3, x0), At(2, x0), At(1, x0)); Quad(At(0, x1), At(1, x1), At(2, x1), At(3, x1));
            var m = new Mesh { name = name }; m.SetVertices(v); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds();
            var go = new GameObject(name); go.transform.SetParent(root, false); go.AddComponent<MeshFilter>().sharedMesh = m; go.AddComponent<MeshRenderer>().sharedMaterial = mat; var c = go.AddComponent<MeshCollider>(); c.convex = true; c.sharedMesh = m;
        }
        void Sign(Transform root, string s, Vector3 at, float h)
        {
            var go = new GameObject("Sign " + s); go.transform.SetParent(root, false); go.transform.SetPositionAndRotation(at, Quaternion.Euler(90f, 0f, 0f)); var t = go.AddComponent<TextMesh>(); t.text = s; t.font = font; t.fontSize = 64; t.characterSize = h / 6.4f;
            t.anchor = TextAnchor.MiddleCenter; t.alignment = TextAlignment.Center; t.color = Color.white; go.GetComponent<MeshRenderer>().sharedMaterial = signMat;
        }

        void OnGUI()
        {
            if (!Climb || !Host.ShowReadout) return; style ??= new GUIStyle(GUI.skin.label) { fontSize = 16, richText = true }; var b = Host.Body; var s = Climb.S;
            GUI.Box(new Rect(10, 312, 760, 96), ""); string line = Climb.Gear ? "<b>CLIMBING GEAR: ON</b>   (N takes it off)" : "<b>CLIMBING GEAR: OFF</b>   (N puts it on)";
            GUI.Label(new Rect(20, 316, 600, 24), line, style); GUI.Label(new Rect(20, 338, 740, 46), Climb.Gear ? "walk into a steep face = hold on; WASD climb; Space lunge (A / D sideways, S + Space push off); Left Ctrl let go\nfrom the top: walk at the edge + Space = turn round and hold; falling: press toward the face = catch it (costs stamina)" : "bare hands: as before", style);
            GUI.Label(new Rect(20, 382, 740, 24), Climb.Gear ? $"{Climb.Note}   stamina {(b ? b.Stamina : 0f):0}" : "", style);
            if (!Climb.Gear || Cursor.lockState == CursorLockMode.Locked) return;
            float y = 414f; GUI.Box(new Rect(10, y, 460, 272), ""); y += 6f; // the mouse is free (Tab): the live settings
            void Row(string n, ref float v, float lo, float hi) { GUI.Label(new Rect(20, y, 230, 22), $"{n}: {v:0.00}"); v = GUI.HorizontalSlider(new Rect(255, y + 6f, 200, 16), v, lo, hi); y += 22f; }
            Row("stamina a second, moving", ref s.drainMove, 0f, 30f); Row("stamina a second, holding", ref s.drainHold, 0f, 15f); Row("stamina for a lunge", ref s.lungeCost, 0f, 50f); Row("stamina for a catch, at no speed", ref s.catchCost, 0f, 40f); Row("drain x when cold (1 = off)", ref s.coldMul, 1f, 4f); Row("drain x in a 15 m/s wind (1 = off)", ref s.windMul, 1f, 4f);
            Row("speed up", ref s.rateUp, 0.5f, 2.5f); Row("speed down", ref s.rateDown, 0.5f, 2.5f); Row("speed sideways", ref s.rateSide, 0.5f, 2.5f); Row("slide speed, m/s", ref s.slideSpeed, 0.5f, 6f); Row("loose snow refused from, m", ref s.looseSnowMax, 0f, 1f); Row("overhang refused from, deg", ref s.overhangDeg, 60f, 120f);
        }
    }
}
