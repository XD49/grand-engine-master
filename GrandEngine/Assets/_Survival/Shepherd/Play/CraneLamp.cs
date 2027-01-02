using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    // ITS LAMP ON THE MODEL: on top of the clip's own swing, the kicks of the rounds that met it (LampSwing), turned about the part the lamp hangs on. Parts by name, so a later model brings its own place, arm and clips.
    public sealed class CraneLamp
    {
        readonly Transform hinge, head, root; readonly Vector3 ball; readonly float ballR, reach; readonly List<(Transform on, Renderer seen, Vector3[] v, Vector3 middle, float r)> iron = new List<(Transform, Renderer, Vector3[], Vector3, float)>(); readonly List<Vector3> near = new List<Vector3>();
        /// <summary>A check's numbers: degrees the kicks add now, the most so far, how often the iron stopped it, and the room between the lamp and the nearest iron, m (below 0: in it)</summary>
        public float Deg { get; private set; } public float Most; public int Stopped; public float Gap { get; private set; } = 9f; public float Deeper { get; private set; } /* m the kick has it deeper in the iron than the clip */ public double Ms { get; private set; } readonly System.Diagnostics.Stopwatch watch = new System.Diagnostics.Stopwatch(); public float Droop { get; private set; } public Vector3 Place => head.TransformPoint(ball); public Vector3 Down => (Place - hinge.position).normalized;

        /// <summary>parts: what it may not go through (not the lamp, nor what it hangs on)</summary>
        public CraneLamp(Transform root, Transform hinge, Transform head, Mesh lamp, IEnumerable<(Transform on, Renderer seen, Mesh mesh)> parts)
        {
            this.root = root; this.hinge = hinge; this.head = head; ball = lamp.bounds.center; var e = lamp.bounds.extents; ballR = Mathf.Min(e.x, Mathf.Min(e.y, e.z)); reach = (Place - hinge.position).magnitude + ballR + 0.02f;
            foreach (var p in parts) iron.Add((p.on, p.seen, p.mesh.vertices, p.mesh.bounds.center, p.mesh.bounds.extents.magnitude));
        }
        /// <summary>After the clip's pose is on the model</summary>
        public void Pose(IShepherdLamp s, ShepherdNumbers n)
        {
            watch.Restart(); Deeper = 0f; Droop = s.LampBroken ? LampSwing.Droop(s.LampBrokenS, n) : 0f; Deg = 0f; var o = LampSwing.Of(s.Kicks, s.Clock, n);
            if (o.sqrMagnitude > 1e-4f)
            {
                var right = root.right; right.y = 0f; right.Normalize(); var ahead = new Vector3(-right.z, 0f, right.x); var k = LampSwing.Limit(new Vector2(o.x * right.x + o.y * right.z, o.x * ahead.x + o.y * ahead.z), n);
                var way = right * k.x + ahead * k.y; float deg = way.magnitude; if (deg > 0.01f) { var axis = Vector3.Cross(Vector3.down, way / deg); var arm = Place - hinge.position; Near(); float own = GapAt(Place), room = LampSwing.Room(x => GapAt(hinge.position + Quaternion.AngleAxis(deg * x, axis) * arm)); if (room < 1f) Stopped++; Deg = deg * room; Most = Mathf.Max(Most, Deg); hinge.rotation = Quaternion.AngleAxis(Deg, axis) * hinge.rotation; Gap = GapAt(Place); Deeper = Mathf.Max(0f, Mathf.Min(0f, own) - Gap); }
            }
            if (Droop > 0.01f) head.rotation = Quaternion.AngleAxis(Droop, root.right) * head.rotation; Ms = watch.Elapsed.TotalMilliseconds;
        }
        // the triangles it could meet at all, in the world
        void Near()
        {
            near.Clear(); var h = hinge.position; float path = (Place - h).magnitude - ballR - 0.02f; path *= path; // the ball goes round on a shell about the hinge: what lies wholly inside it is never met
            foreach (var p in iron)
            {
                if (!p.seen.enabled || (p.on.TransformPoint(p.middle) - h).magnitude > p.r + reach) continue; var l = p.on.InverseTransformPoint(h);
                for (int i = 0; i < p.v.Length; i += 3) { Vector3 a = p.v[i], b = p.v[i + 1], c = p.v[i + 2]; if (((a - l).sqrMagnitude > path || (b - l).sqrMagnitude > path || (c - l).sqrMagnitude > path) && LampSwing.Apart2(l, a, b, c) < reach * reach) { near.Add(p.on.TransformPoint(a)); near.Add(p.on.TransformPoint(b)); near.Add(p.on.TransformPoint(c)); } }
            }
        }
        float GapAt(Vector3 at) { float d = 81f; for (int i = 0; i < near.Count; i += 3) d = Mathf.Min(d, LampSwing.Apart2(at, near[i], near[i + 1], near[i + 2])); return Mathf.Sqrt(d) - ballR; }
    }
}
