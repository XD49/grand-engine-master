using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Playground
{
    /// <summary>
    /// CLIFF-PG-1: the wall itself, piece by piece from a CliffLine. This object stands at the middle of row 1's front, at the foot's height;
    /// its +Z goes into the hill, its +X to the right as he faces the wall. Nothing is scaled or mirrored.
    /// </summary>
    public sealed class CliffWall : MonoBehaviour
    {
        /// <summary>The pieces' own front looks to +Z at turn 0 (seen in Unity on Cliff_Hand_Cone_A, 12-24), so they stand turned half round here</summary>
        public const float Turn = 180f;
        [Tooltip("Farther than this from the camera a piece is drawn by its far version, m (0 = never)")] public float swapAt = 210f;

        public sealed class Part
        {
            public string Name;
            public int Row;
            public Transform At;
            public MeshRenderer Near;
            public MeshRenderer Far;
            public MeshCollider Solid;
        }
        public readonly List<Part> Parts = new List<Part>();
        public readonly List<string> Missing = new List<string>();
        public CliffLine Line { get; private set; }
        CliffKit kit;
        Material snow;

        /// <summary>groundAt: the drawn ground's height in the world, for the end drifts</summary>
        public static CliffWall Build(CliffLine line, Transform parent, Vector3 foot, float yaw, CliffKit kit, Material snow, Func<float, float, float> groundAt)
        {
            var go = new GameObject("Cliff test wall");
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(foot, Quaternion.Euler(0f, yaw, 0f));
            var w = go.AddComponent<CliffWall>();
            w.Line = line;
            w.kit = kit;
            w.snow = snow;
            for (int r = 0; r < 3; r++)
            {
                var row = line.Rows[r];
                for (int i = 0; i < row.Length; i++) w.Column(row[i], r, i - r, groundAt);
            }
            if (w.Missing.Count > 0) Debug.LogError("CLIFF-PG-1 missing: " + string.Join(", ", w.Missing));
            return w;
        }

        void Column(string n, int r, int c, Func<float, float, float> groundAt)
        {
            var at = Line.Place(c, r);
            float yaw = Line.Yaw(c);
            bool hand = n == "HA" || n == "HB";
            bool turns = CliffLine.Turn(n) != 0f;
            string rock = hand ? $"Cliff_Hand_{n[1]}{r + 1}" : turns ? $"Cliff_Steep_Turn15_{n}_Row{r + 1}" : "Cliff_Steep_" + (r == 2 ? "Top_" : "") + n;
            Add(rock, r + 1, at, yaw, null);
            if (r == 0 && hand) Add("Cliff_Hand_Cone_" + n[1], 1, at, yaw, null);
            if (r == 2) Add("Cliff_Snow_Cap_" + (hand ? "Hand_" + n[1] : turns ? "Turn15_" + n : n), 3, at, yaw, null);
            if (n.StartsWith("End")) Add("Cliff_Snow_Skirt_" + n, r + 1, new Vector3(at.x, 0f, at.z), yaw, groundAt);
        }

        public Part Add(string n, int row, Vector3 at, float yaw, Func<float, float, float> layOn)
        {
            var p = kit.Find(n);
            if (p == null || !p.near || !p.solid)
            {
                Missing.Add(n);
                return null;
            }
            var go = new GameObject(n);
            go.transform.SetParent(transform, false);
            go.transform.localPosition = at;
            go.transform.localRotation = Quaternion.Euler(0f, yaw + Turn, 0f);
            var part = new Part { Name = n, Row = row, At = go.transform };
            var near = layOn != null ? Laid(p.near, go.transform, layOn) : p.near;
            var solid = layOn != null ? Laid(p.solid, go.transform, layOn) : p.solid;
            part.Near = Draw(go, near, p.rock ? p.rock : snow);
            part.Solid = go.AddComponent<MeshCollider>();
            part.Solid.convex = false;
            part.Solid.sharedMesh = solid;
            if (p.far)
            {
                var f = new GameObject(n + " far");
                f.transform.SetParent(go.transform, false);
                part.Far = Draw(f, p.far, p.rock ? kit.farRock : snow);
                part.Far.enabled = false;
            }
            Parts.Add(part);
            return part;
        }

        static MeshRenderer Draw(GameObject go, Mesh m, Material mat)
        {
            go.AddComponent<MeshFilter>().sharedMesh = m;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            return r;
        }

        // an end drift lies on the ground: every point is lifted by the ground's height under it, and 3 cm
        static Mesh Laid(Mesh m, Transform t, Func<float, float, float> groundAt)
        {
            var c = Instantiate(m);
            c.name = m.name + " laid";
            var v = c.vertices;
            float foot = t.position.y;
            for (int i = 0; i < v.Length; i++)
            {
                var w = t.TransformPoint(v[i]);
                v[i].y += groundAt(w.x, w.z) - foot + 0.03f;
            }
            c.vertices = v;
            c.RecalculateNormals();
            c.RecalculateBounds();
            return c;
        }

        public int FarNow { get; private set; }
        void LateUpdate()
        {
            var cam = Camera.main;
            if (!cam) return;
            Swap(cam.transform.position);
        }
        /// <summary>By the flat distance from the eye to the middle of the piece</summary>
        public void Swap(Vector3 eye)
        {
            FarNow = 0;
            foreach (var p in Parts)
            {
                if (!p.Far) continue;
                var d = p.At.position - eye;
                d.y = 0f;
                bool far = swapAt > 0f && d.magnitude > swapAt;
                if (p.Far.enabled != far)
                {
                    p.Far.enabled = far;
                    p.Near.enabled = !far;
                }
                if (far) FarNow++;
            }
        }
    }
}
