using UnityEngine;

namespace GE.Survival.Swarm
{
    // For cost measures and stills only (the Watcher's lock pool, Coder 2): real swarm machines held on their places round a point.
    // They cost what a real wave costs: they think, find their way, walk with their legs and throw shadows; they are only put back on
    // their places every frame and do not bite. In any scene with a ground host. Nothing in the game calls this.
    //   var c = SwarmCrowd.Stand(middle, 6f, 40);   ...measure...   c.Clear();
    [DefaultExecutionOrder(-50)] // before the swarm moves and draws
    public sealed class SwarmCrowd : MonoBehaviour
    {
        SwarmRig rig; bool made, lost, follow; Vector3[] home = new Vector3[0]; int[] who = new int[0]; int[] gen = new int[0];
        public int Standing { get { int n = 0; for (int i = 0; i < who.Length; i++) if (Mine(i)) n++; return n; } }
        public SwarmRig Rig => rig;
        bool Mine(int i) => rig && who[i] >= 0 && rig.IsAlive(who[i]) && rig.Gen[who[i]] == gen[i];

        // n machines inside radiusM of the middle, none nearer than innerM (his own place). Null = the scene has no ground yet
        public static SwarmCrowd Stand(Vector3 middle, float radiusM, int n, float innerM = 1.5f)
        {
            IGroundHostOf(out var host); if (host == null) return null;
            var c = new GameObject("swarm crowd (a measure)").AddComponent<SwarmCrowd>(); c.rig = SwarmRig.I;
            if (!c.rig) { c.made = true; c.rig = new GameObject("SwarmRig (a measure)").AddComponent<SwarmRig>(); c.rig.Host = host; c.rig.SetSite(middle); }
            c.follow = c.rig.FollowPlayer; c.rig.FollowPlayer = true; var life = c.rig.GetComponent<SwarmLife>(); if (life) { c.lost = life.Lost; life.Lost = true; }
            c.home = new Vector3[n]; c.who = new int[n]; c.gen = new int[n];
            for (int i = 0; i < n; i++)
            {
                float r = Mathf.Sqrt(Mathf.Lerp(innerM * innerM, radiusM * radiusM, (i + 0.5f) / n)), a = i * 2.39996f; var p = middle + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
                p.y = host.Ground.SurfaceHeight(p.x, p.z); c.home[i] = p; c.who[i] = c.rig.Spawn(p, Mathf.Atan2(middle.x - p.x, middle.z - p.z) * Mathf.Rad2Deg); c.gen[i] = c.who[i] >= 0 ? c.rig.Gen[c.who[i]] : 0;
            }
            Debug.Log($"SWARMCROWD {c.Standing} machines stand within {radiusM:0.0} m of {middle}{(c.made ? " (their own swarm)" : "")}");
            return c;
        }
        static void IGroundHostOf(out GE.Survival.Core.IGroundHost host)
        {
            host = SwarmRig.I ? SwarmRig.I.Host : null; if (host != null && host.Ready) return; host = null;
            foreach (var mb in FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None)) if (mb is GE.Survival.Core.IGroundHost h && h.Ready && h.Ground != null) { host = h; return; }
        }
        void Update() { for (int i = 0; i < who.Length; i++) if (Mine(i)) rig.Pos[who[i]] = home[i]; }
        // they are gone and the swarm is as it was
        public void Clear()
        {
            if (rig)
            {
                if (made) Destroy(rig.gameObject);
                else { for (int i = 0; i < who.Length; i++) if (Mine(i)) rig.Remove(who[i]); rig.FollowPlayer = follow; var life = rig.GetComponent<SwarmLife>(); if (life) life.Lost = lost; }
            }
            who = new int[0]; Destroy(gameObject);
        }
    }
}
