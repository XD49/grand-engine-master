using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // E3f the ranged raider's shells (Coder 2; spec E3 §8, working name). Plain data stepped from Raider.StepAll (the sim step):
    // a lobbed arc from the tube to a ground point, ranged_flight_s long. A red ground ring (r ranged_splash_m) shows for the last
    // ranged_tell_s before impact: that is the tell, and you can step out of it. On impact: ranged_dmg to the player inside the
    // ring, ranged_bld_dmg to every building it touches. RangedShellView draws them (a ball on the arc + the ring).
    public static class RangedShells
    {
        public sealed class Shell { public Vector3 from, to; public float t, T; public int id; public bool atPlayer; }
        public static readonly List<Shell> Live = new List<Shell>();
        public static int Fired, HitPlayer, HitBuildings; // for the Gym line and the bot report
        static int nextId;
        static float K(string k, float d) => Knobs.Get(k, d);
        public static float Splash => K("ranged_splash_m", 3f);
        public static float Flight => Mathf.Max(0.2f, K("ranged_flight_s", 1.2f));
        public static float Tell => Mathf.Clamp(K("ranged_tell_s", 1f), 0f, Flight);

        public static void Reset() { Live.Clear(); Fired = HitPlayer = HitBuildings = 0; }

        public static void Fire(Vector3 from, Vector3 to, bool atPlayer)
        {
            to.y = 0f;
            Live.Add(new Shell { from = from, to = to, t = 0f, T = Flight, id = ++nextId, atPlayer = atPlayer });
            Fired++;
            RangedShellView.Ensure();
        }

        // the shell's point on its arc at 0..1 (apex ranged_arc_m above the higher end)
        public static Vector3 At(Shell s, float u)
        {
            var p = Vector3.Lerp(s.from, s.to, u);
            p.y = Mathf.Lerp(s.from.y, s.to.y, u) + 4f * K("ranged_arc_m", 9f) * u * (1f - u);
            return p;
        }

        public static void Step(float dt)
        {
            for (int i = Live.Count - 1; i >= 0; i--)
            {
                var s = Live[i]; s.t += dt;
                if (s.t < s.T) continue;
                Live.RemoveAt(i);
                Land(s);
            }
        }

        static void Land(Shell s)
        {
            float r = Splash; bool hitP = false; int blds = 0;
            var en = Engineer.I;
            if (en && !en.Dead)
            {
                var d = en.transform.position - s.to; d.y = 0f;
                if (d.magnitude <= r)
                {
                    hitP = true; HitPlayer++;
                    en.Hurt(K("ranged_dmg", 35f));
                    if (d.sqrMagnitude > 0.01f) en.Knock(d.normalized * K("ranged_knock", 4f));
                }
            }
            float bd = K("ranged_bld_dmg", 20f);
            foreach (var b in Grid.all)
            {
                if (b == null || b.wrecked || !b.Alive) continue;
                var v = b.Centre - s.to; v.y = 0f;
                float half = 0.5f * Mathf.Max(b.size.x, b.size.y);
                if (Mathf.Max(Mathf.Abs(v.x), Mathf.Abs(v.z)) - half > r * 0.7f) continue; // the blast reaches into the tile
                Cmds.DamageBuilding(b.id, bd, DmgSource.Brute); blds++;
            }
            if (blds > 0) HitBuildings++;
            Sfx.Boom();
            RangedShellView.Blast(s.to);
            Telemetry.Log("ranged_shot", "target", s.atPlayer ? "player" : "building", "hit_player", hitP, "buildings", blds);
        }
    }

    // draws the live shells: a dark ball on its arc, and the red ring on the ground for the last ranged_tell_s
    public class RangedShellView : MonoBehaviour
    {
        static RangedShellView I;
        static Material ringM, ballM, blastM;
        readonly Dictionary<int, (Transform ball, Transform ring)> views = new Dictionary<int, (Transform, Transform)>();
        readonly List<int> gone = new List<int>();

        public static void Ensure()
        {
            if (I) return;
            I = new GameObject("RangedShells").AddComponent<RangedShellView>();
        }

        public static void Blast(Vector3 at)
        {
            if (!I) return;
            if (!blastM) { blastM = Prim.Emissive(new Color(1f, 0.45f, 0.15f)); blastM.SetColor("_EmissionColor", new Color(1f, 0.4f, 0.1f) * 4f); }
            var b = Prim.Shape(PrimitiveType.Sphere, "ShellBlast", null, Vector3.one * RangedShells.Splash * 1.2f, at + Vector3.up * 0.3f, Color.white, true);
            b.GetComponent<Renderer>().sharedMaterial = blastM;
            var c = b.GetComponent<Collider>(); if (c) Destroy(c);
            Destroy(b, 0.18f);
        }

        Transform MakeRing()
        {
            if (!ringM) { ringM = Prim.Emissive(new Color(1f, 0.1f, 0.08f)); ringM.SetColor("_EmissionColor", new Color(1f, 0.08f, 0.05f) * 3f); }
            var ring = new GameObject("ShellRing").transform; ring.SetParent(transform, false);
            for (int i = 0; i < 24; i++)
            {
                float a = i * Mathf.PI * 2f / 24f;
                var seg = Prim.Shape(PrimitiveType.Cube, "Seg", ring, new Vector3(0.5f, 0.05f, 0.14f), new Vector3(Mathf.Cos(a), 0.04f, Mathf.Sin(a)), Color.white);
                seg.transform.localRotation = Quaternion.Euler(0, -a * Mathf.Rad2Deg + 90f, 0); seg.GetComponent<Renderer>().sharedMaterial = ringM;
                var c = seg.GetComponent<Collider>(); if (c) Destroy(c);
            }
            // the inner fill fades in toward impact
            var dot = Prim.Shape(PrimitiveType.Cylinder, "Fill", ring, new Vector3(2f, 0.01f, 2f), new Vector3(0, 0.02f, 0), new Color(0.5f, 0.05f, 0.04f));
            var dc = dot.GetComponent<Collider>(); if (dc) Destroy(dc);
            return ring;
        }

        void LateUpdate()
        {
            if (!ballM) { ballM = Prim.Mat(new Color(0.1f, 0.09f, 0.08f)); }
            float a = Mathf.Clamp01(Sim.Alpha) * Sim.Dt;
            foreach (var s in RangedShells.Live)
            {
                if (!views.TryGetValue(s.id, out var v))
                {
                    var ball = Prim.Shape(PrimitiveType.Sphere, "Shell", transform, Vector3.one * 0.45f, s.from, Color.white).transform;
                    ball.GetComponent<Renderer>().sharedMaterial = ballM; var c = ball.GetComponent<Collider>(); if (c) Destroy(c);
                    v = (ball, MakeRing()); views[s.id] = v;
                }
                float t = s.t + a, u = Mathf.Clamp01(t / s.T);
                v.ball.position = RangedShells.At(s, u);
                bool tell = s.T - t <= RangedShells.Tell;
                v.ring.gameObject.SetActive(tell);
                if (tell)
                {
                    float r = RangedShells.Splash, k = 1f - Mathf.Clamp01((s.T - t) / Mathf.Max(0.01f, RangedShells.Tell));
                    v.ring.position = s.to; v.ring.localScale = new Vector3(r, 1f, r);
                    var fill = v.ring.Find("Fill"); if (fill) fill.localScale = new Vector3(2f * k, 0.01f, 2f * k);
                }
            }
            gone.Clear();
            foreach (var kv in views) { bool live = false; foreach (var s in RangedShells.Live) if (s.id == kv.Key) { live = true; break; } if (!live) gone.Add(kv.Key); }
            foreach (var id in gone) { var v = views[id]; if (v.ball) Destroy(v.ball.gameObject); if (v.ring) Destroy(v.ring.gameObject); views.Remove(id); }
        }
    }
}
