using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // A loose ore chunk on the ground (spilled). The engineer has to pick it up by hand.
    public class OreItem : MonoBehaviour
    {
        public static readonly List<OreItem> All = new List<OreItem>();
        public OreType type;
        float born;

        public bool Ready => Time.time - born > 0.6f; // can't be grabbed mid-air

        public static OreItem Spawn(OreType t, Vector3 pos, Vector3 velocity)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "Ore_" + t;
            go.layer = Layers.Ore;
            go.transform.position = pos;
            go.transform.localScale = Vector3.one * 0.3f;
            go.transform.rotation = Random.rotation;
            go.GetComponent<Renderer>().sharedMaterial = Prim.Mat(Ore.Color(t), 0.5f, 0.4f);
            var rb = go.AddComponent<Rigidbody>();
            rb.mass = 0.3f;
            rb.linearVelocity = velocity;
            rb.angularVelocity = Random.insideUnitSphere * 8f;
            var it = go.AddComponent<OreItem>();
            it.type = t;
            it.born = Time.time;
            return it;
        }

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        public static OreItem Nearest(Vector3 p, float range)
        {
            OreItem best = null;
            float bd = range * range;
            foreach (var o in All)
            {
                if (!o.Ready) continue;
                var d = o.transform.position - p; d.y = 0;
                if (d.sqrMagnitude < bd) { bd = d.sqrMagnitude; best = o; }
            }
            return best;
        }
    }

    public static class Layers
    {
        public const int Player = 8, Ore = 9;
        public static void Setup()
        {
            Physics.IgnoreLayerCollision(Player, Ore, true);
        }
    }
}
