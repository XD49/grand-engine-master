using System;
using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    public sealed class RollerPart : MonoBehaviour, IHit { public int Id; public bool Core; public Action<RollerPart, float, Vector3> Struck; public void Hit(float dmg, Vector3 point, bool weakPoint) => Struck?.Invoke(this, dmg, point); }

    // ONE ROLLER: a spiked ball of 0.9 m that rolls, with one eye in a fixed place on the ball: it rolls with it (row roller.ball; without it the iris always looks where it goes). A stand-in body. While it comes up: a solid swell of snow, then the burst
    public sealed class RollerBody
    {
        public readonly GameObject Go; readonly Transform shell, iris; readonly Renderer shellR, irisR; readonly Collider[] cols; readonly Transform bulge; readonly Roller r; Vector3 was; float flash; bool rises; readonly MaterialPropertyBlock mpb = new MaterialPropertyBlock(); bool through;
        sealed class Made { public Mesh Spiked, Dome; } static readonly Made made = new Made(); static Mesh spiked => made.Spiked; static Mesh dome => made.Dome; [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { made.Spiked = made.Dome = null; }
        public RollerBody(Transform parent, Roller roller, Action<RollerPart, float, Vector3> struck)
        {
            r = roller; Go = new GameObject("roller " + r.Id) { layer = FightBits.Layer }; Go.transform.SetParent(parent, false); var rb = Go.AddComponent<Rigidbody>(); rb.isKinematic = true;
            shell = Piece("shell", Spiked(), FightBits.Mat("roller", new Color(0.16f, 0.16f, 0.18f), 0.35f, 0.5f), 1f); shellR = shell.GetComponent<Renderer>(); var a = shell.gameObject.AddComponent<SphereCollider>(); a.radius = 0.42f; var p = shell.gameObject.AddComponent<RollerPart>(); p.Id = r.Id; p.Struck = struck;
            iris = Piece("iris", FightBits.Ball, FightBits.Mat("iris", new Color(0.1f, 0.2f, 0.25f), 0.6f), 0.3f); irisR = iris.GetComponent<Renderer>(); var b = iris.gameObject.AddComponent<SphereCollider>(); b.radius = 0.55f; p = iris.gameObject.AddComponent<RollerPart>(); p.Id = r.Id; p.Core = true; p.Struck = struck; cols = new Collider[] { a, b };
            was = r.At; if (!r.Under) { Place(0f); return; }
            bulge = Piece("swell of snow", Dome(), FightBits.Mat("snow", new Color(0.86f, 0.88f, 0.93f), 0.1f), 1f); bulge.SetParent(parent, true); var c = bulge.gameObject.AddComponent<MeshCollider>(); c.sharedMesh = Dome(); c.convex = true; Go.SetActive(false);
        }
        Transform Piece(string name, Mesh m, Material mat, float size) { var g = new GameObject(name) { layer = FightBits.Layer }; g.transform.SetParent(Go.transform, false); g.transform.localScale = Vector3.one * size; g.AddComponent<MeshFilter>().sharedMesh = m; g.AddComponent<MeshRenderer>().sharedMaterial = mat; return g.transform; }

        static Mesh Spiked()
        {
            if (spiked) return spiked; var v = new List<Vector3>(); var t = new List<int>(); var ball = FightBits.Ball; foreach (var x in ball.vertices) v.Add(x * 0.76f); t.AddRange(ball.triangles);
            for (int i = 0; i < 26; i++)
            {   // spikes spread evenly over the ball
                float y = 1f - 2f * (i + 0.5f) / 26f, q = Mathf.Sqrt(1f - y * y), a = i * 2.39996f; var d = new Vector3(Mathf.Cos(a) * q, y, Mathf.Sin(a) * q); var rot = Quaternion.FromToRotation(Vector3.up, d); int o = v.Count;
                for (int k = 0; k < 4; k++) { Vector3 c0 = rot * (Quaternion.Euler(0f, k * 90f, 0f) * new Vector3(0.05f, 0.33f, 0f)), c1 = rot * (Quaternion.Euler(0f, k * 90f + 90f, 0f) * new Vector3(0.05f, 0.33f, 0f)); v.Add(c0); v.Add(c1); v.Add(d * 0.47f); t.Add(o + k * 3); t.Add(o + k * 3 + 1); t.Add(o + k * 3 + 2); }
            }
            made.Spiked = new Mesh { name = "roller stand-in" }; spiked.SetVertices(v); spiked.SetTriangles(t, 0); spiked.RecalculateNormals(); spiked.RecalculateBounds(); return spiked;
        }
        static Mesh Dome()
        {
            if (dome) return dome; const int n = 18, m = 6; var v = new List<Vector3> { Vector3.up }; var t = new List<int>();
            for (int j = 1; j <= m; j++) for (int i = 0; i < n; i++) { float u = (float)j / m, a = i * Mathf.PI * 2f / n, h = 0.5f + 0.5f * Mathf.Cos(u * Mathf.PI); v.Add(new Vector3(Mathf.Sin(a) * u, j == m ? -0.15f : h, Mathf.Cos(a) * u)); }
            for (int i = 0; i < n; i++) { int k = (i + 1) % n; t.AddRange(new[] { 0, 1 + i, 1 + k }); for (int j = 0; j < m - 1; j++) { int a = 1 + j * n + i, b = 1 + j * n + k, c = a + n, d = b + n; t.AddRange(new[] { a, c, b, b, c, d }); } }
            made.Dome = new Mesh { name = "swell" }; dome.SetVertices(v); dome.SetTriangles(t, 0); dome.RecalculateNormals(); dome.RecalculateBounds(); return dome;
        }

        /// <summary>letsBy: a strike moves a player, no roller holds him. players: their bodies; a roller in its leap goes through him instead of pushing him about</summary>
        public void Pose(float dt, SwarmMoves moves, ShepherdNumbers n, IReadOnlyList<Collider> players, bool letsBy = false)
        {
            flash = Mathf.Max(0f, flash - dt * 6f);
            if (r.State == RollerState.Bulging) { float k = 1f - Mathf.Clamp01(r.RiseLeft / Mathf.Max(0.05f, n.riseBulgeS)); bulge.position = r.At + Vector3.down * 0.03f + UnityEngine.Random.insideUnitSphere * 0.015f * k; bulge.localScale = new Vector3(0.9f, 0.08f + 0.5f * k * k, 0.9f); return; }
            if (!Go.activeSelf) Go.SetActive(true); float sink = 0f;
            if (r.State == RollerState.Rising) { float k = Mathf.Clamp01(r.RiseLeft / Mathf.Max(0.05f, n.riseRiseS)); sink = 0.9f * k * k; if (!rises) { rises = true; was = r.At; } bulge.localScale = new Vector3(0.9f + 0.5f * (1f - k), 0.05f + 0.4f * k, 0.9f + 0.5f * (1f - k)); }
            else if (bulge && bulge.gameObject.activeSelf) bulge.gameObject.SetActive(false);
            if (moves.Ball) { PoseBall(moves, n, players, letsBy, sink); return; }
            Place(sink); var act = moves.ActOf(r.Id); var v = r.At - was; was = r.At; v.y = act == RollerAct.Climbs || act == RollerAct.Over ? v.y : 0f; float m = v.magnitude;
            if (m > 1e-4f) { var axis = Vector3.Cross(Vector3.up, new Vector3(v.x, 0f, v.z).sqrMagnitude > 1e-8f ? v : r.Face); if (axis.sqrMagnitude > 1e-8f) shell.rotation = Quaternion.AngleAxis(m / 0.45f * Mathf.Rad2Deg, axis.normalized) * shell.rotation; }
            float wind = moves.WindOf(r.Id); shell.localPosition = wind > 0f ? UnityEngine.Random.insideUnitSphere * 0.03f * wind - Vector3.up * 0.12f * wind : Vector3.zero; // it gathers itself: low, shaking, its eye bright
            bool leaps = letsBy || act == RollerAct.Leaps || act == RollerAct.Falls || act == RollerAct.Flung || act == RollerAct.Recovers; if (leaps != through) { through = leaps; foreach (var p in players) if (p) foreach (var c in cols) Physics.IgnoreCollision(c, p, leaps); }
            mpb.SetColor("_EmissionColor", Color.white * flash); shellR.SetPropertyBlock(mpb); mpb.SetColor("_EmissionColor", (r.Prey >= 0 || r.State == RollerState.InWall || r.Guards ? new Color(0.5f, 1.8f, 2.6f) : new Color(0.15f, 0.5f, 0.7f)) * (1f + 3f * wind) + Color.white * flash * 2f); irisR.SetPropertyBlock(mpb);
        }
        // the ball lies as it has rolled. Its eye: bright while it hunts, brighter and brighter while it looks at him, red hot from the moment it has locked his place; dark and flickering while it is stunned
        void PoseBall(SwarmMoves moves, ShepherdNumbers n, IReadOnlyList<Collider> players, bool letsBy, float sink)
        {
            was = r.At; var act = moves.ActOf(r.Id); float charge = moves.ChargeOf(r.Id), aim = moves.AimOf(r.Id); bool stunned = act == RollerAct.Stunned, hot = act == RollerAct.Charges || act == RollerAct.Leaps;
            Go.transform.position = r.At + Vector3.up * (0.45f - sink); shell.rotation = r.Turn; iris.localPosition = r.Turn * Vector3.forward * 0.34f; iris.localRotation = r.Turn; shell.localPosition = charge > 0f ? UnityEngine.Random.insideUnitSphere * 0.025f * charge : Vector3.zero;
            bool by = letsBy || act == RollerAct.Leaps || act == RollerAct.Bounces || act == RollerAct.Jumps || act == RollerAct.Falls; if (by != through) { through = by; foreach (var p in players) if (p) foreach (var c in cols) Physics.IgnoreCollision(c, p, by); }
            mpb.SetColor("_EmissionColor", Color.white * flash); shellR.SetPropertyBlock(mpb); var c0 = r.Prey >= 0 || r.State == RollerState.InWall || r.Guards ? new Color(0.5f, 1.8f, 2.6f) : new Color(0.15f, 0.5f, 0.7f);
            c0 = hot ? new Color(5f, 1.1f, 0.15f) * (0.7f + 0.9f * charge) : stunned ? new Color(0.15f, 0.5f, 0.7f) * (UnityEngine.Random.value < 0.3f ? 1f : 0.15f) : c0 * (1f + 2.5f * aim); mpb.SetColor("_EmissionColor", c0 + Color.white * flash * 2f); irisR.SetPropertyBlock(mpb);
        }
        void Place(float sink) { Go.transform.position = r.At + Vector3.up * (0.45f - sink); var f = r.Face.sqrMagnitude > 1e-4f ? r.Face : Vector3.forward; iris.localPosition = f * 0.36f + Vector3.up * 0.06f; }
        public void Flash() => flash = 1f;
        /// <summary>burst: shot to pieces; else it is only taken away</summary>
        public void Gone(bool burst)
        {
            if (burst && Go.activeSelf)
            {
                for (int i = 0; i < 5; i++) { var g = new GameObject("at").transform; g.position = Go.transform.position + UnityEngine.Random.insideUnitSphere * 0.25f; g.rotation = UnityEngine.Random.rotation; g.localScale = new Vector3(0.3f, 0.08f, 0.22f); FightBits.Loose("roller scrap", FightBits.Cube, shellR.sharedMaterial, g, UnityEngine.Random.insideUnitSphere * 3f + Vector3.up * 2f, 8f, 20f, false); UnityEngine.Object.Destroy(g.gameObject); }
                FightBits.Burst(FightBits.Puff.Spark, Go.transform.position, Vector3.up, 14, 5f, 0.05f, 1f); FightBits.Burst(FightBits.Puff.Iron, Go.transform.position, Vector3.up, 10, 3f, 0.07f, 1f);
            }
            if (bulge) UnityEngine.Object.Destroy(bulge.gameObject); UnityEngine.Object.Destroy(Go);
        }
    }
}
