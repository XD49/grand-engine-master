using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Playground
{
    /// <summary>
    /// CLIMB-ROCK-1: Art's crag (ART-CLIFF-REAL-1, 1b44a8e4b) on a snow slope in the climbing playground, and past it a second cliff made of the four loose lumps.
    /// The ground is Art's own slope (crag.py ground, render_crag.py G0), eased down to the flat at the sides and the back. x = right as he faces the rock, y = into the hill, m.
    /// </summary>
    public sealed class PlaygroundCrag : MonoBehaviour
    {
        public const float SnowM = 0.1f;
        /// <summary>The whole crag's zero, and the lumps'</summary>
        public static readonly Vector2 Whole = new Vector2(33f, 92f), Lumps = new Vector2(33f, 212f);
        static readonly Rect WholeLand = Rect.MinMaxRect(-4f, 48f, 70f, 162f), LumpsLand = Rect.MinMaxRect(-4f, 168f, 70f, 282f);
        /// <summary>The middle of the find's ledge, Art's pick: x, up, into the hill</summary>
        public static readonly Vector3 Find = new Vector3(1.8f, 8.3f, 0.8f);

        struct Lump
        {
            public string Name;
            public float X, Y, Z, Turn, Size, OwnX, OwnY;
        }
        // Art's picture of the second cliff: which lump, where, how deep, how far turned (Blender, + = to the left seen from above), how big, and the lump's own place in the whole crag
        static readonly Lump[] Second =
        {
            new Lump { Name = "Crag_P1", X = 7.4f, Y = 1f, Z = -3.2f, Turn = -24f, Size = 1f, OwnX = 1.2f, OwnY = -0.8f },
            new Lump { Name = "Crag_P2", X = -3.2f, Y = 0.6f, Z = 0f, Turn = 26f, Size = 1.1f, OwnX = -9.9f, OwnY = 1.2f },
            new Lump { Name = "Crag_P3", X = -11.4f, Y = 1.6f, Z = -0.3f, Turn = -48f, Size = 1.15f, OwnX = 12.2f, OwnY = 1.9f },
            new Lump { Name = "Crag_P3", X = 1.6f, Y = 3.4f, Z = 0.8f, Turn = -14f, Size = 1f, OwnX = 12.2f, OwnY = 1.9f },
        };

        static float Ss(float a, float b, float x)
        {
            float t = Mathf.Clamp01((x - a) / (b - a));
            return t * t * (3f - 2f * t);
        }

        /// <summary>Art's snow slope with its two gullies and cones</summary>
        public static float Slope(float x, float y)
        {
            float n = 0.5f * Mathf.Sin(0.21f * x + 0.13f * y + 1f) + 0.35f * Mathf.Sin(0.41f * x - 0.31f * y + 2f) + 0.15f * Mathf.Sin(0.9f * x + 0.7f * y);
            float t = Mathf.Clamp01((y + 1.2f + 0.8f * n) / 16f);
            float up = 11.4f * t * t * (3f - 2f * t) + 0.06f * Mathf.Max(y - 16f, 0f);
            up += -0.05f * Mathf.Clamp(-y - 3f, 0f, 60f) + 0.22f * n;
            Gully(-5.6f, 1f);
            Gully(7.7f, 0.5f);
            return up;

            void Gully(float gx, float s)
            {
                float d = y + 1f;
                float r = Mathf.Abs(x - gx - 0.1f * Mathf.Min(d, 0f));
                float half = 1.7f + 0.62f * Mathf.Clamp(-d, 0f, 9f);
                if (d < 0f) up += s * 3.1f * Mathf.Clamp01(1f + d / 7.5f) * Ss(1f, 0f, r / half / 1.25f);
                else up += s * 3.1f * Ss(1f, 0f, r / 2.6f) * Mathf.Clamp01(1f - d / 9f);
            }
        }
        /// <summary>Art's ground for the second cliff</summary>
        static float SlopeTwo(float x, float y)
        {
            float k = (x + 2.5f) / 2.5f;
            return Slope(x * 0.8f + 61f, y * 0.9f - 0.02f * x) - 0.9f * Mathf.Exp(-k * k);
        }

        // whole within 19 m of the middle, flat at the edge of its land
        static float Eased(float up, float x, float y) => up * Ss(36.5f, 19f, Mathf.Abs(x)) * Ss(-43f, -25f, y) * Ss(68f, 34f, y);

        public static bool GroundAt(float x, float z, out float g)
        {
            g = 0f;
            var p = new Vector2(x, z);
            bool one = WholeLand.Contains(p);
            if (!one && !LumpsLand.Contains(p)) return false;
            var l = p - (one ? Whole : Lumps);
            g = Eased(one ? Slope(l.x, l.y) : SlopeTwo(l.x, l.y), l.x, l.y);
            return true;
        }

        public PlaygroundHost Host { get; private set; }
        public readonly List<MeshCollider> Solid = new List<MeshCollider>();
        public bool Built { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            var h = FindAnyObjectByType<PlaygroundHost>();
            if (h && !h.GetComponent<PlaygroundCrag>()) h.gameObject.AddComponent<PlaygroundCrag>().Host = h;
        }

        /// <summary>A place over the crag's zero: x, up, into the hill</summary>
        public static Vector3 World(Vector2 zero, float x, float up, float y) => new Vector3(zero.x + x, SnowM + up, zero.y + y);

        void Update()
        {
            if (Built || !Host || !Host.Ready) return;
            Built = true;
            var rock = Resources.Load<Material>("CragRock");
            if (!rock)
            {
                Debug.LogError("CLIMB-ROCK-1: no CragRock material");
                enabled = false;
                return;
            }
            Put("Crag_A", World(Whole, 0f, 0f, 0f), 0f, 1f, rock);
            foreach (var l in Second)
            {
                float z = l.Z + SlopeTwo(l.X, l.Y + 2f) - l.Size * Slope(l.OwnX, l.OwnY + 2f) - 0.3f;
                // Blender turns to the left, Unity to the right
                Put(l.Name, World(Lumps, l.X, z, l.Y + 2f), -l.Turn, l.Size, rock);
            }
        }

        void Put(string n, Vector3 at, float yaw, float size, Material rock)
        {
            var from = Resources.Load<GameObject>("Crag/" + n);
            if (!from)
            {
                Debug.LogError("CLIMB-ROCK-1: no " + n);
                return;
            }
            var root = new GameObject(n);
            root.transform.SetParent(transform, false);
            // the files' own front looks to +Z, he comes from the south: half round
            root.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw + 180f, 0f));
            root.transform.localScale = Vector3.one * size;
            foreach (var mf in from.GetComponentsInChildren<MeshFilter>(true))
            {
                var go = new GameObject(mf.name);
                go.transform.SetParent(root.transform, false);
                go.transform.localPosition = mf.transform.localPosition;
                go.transform.localRotation = mf.transform.localRotation;
                go.transform.localScale = mf.transform.lossyScale;
                go.AddComponent<MeshFilter>().sharedMesh = mf.sharedMesh;
                bool snow = mf.name.EndsWith("_Snow");
                go.AddComponent<MeshRenderer>().sharedMaterial = snow ? Host.Settings.groundMaterial : rock;
                var c = go.AddComponent<MeshCollider>();
                c.convex = false;
                c.sharedMesh = mf.sharedMesh;
                Solid.Add(c);
            }
        }
    }
}
