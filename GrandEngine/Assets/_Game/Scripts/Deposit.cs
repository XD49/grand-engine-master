using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // A 2x2 ore deposit. Mined by hand at first; a drill can sit on top later.
    public class Deposit : MonoBehaviour
    {
        public static readonly List<Deposit> All = new List<Deposit>();
        public float richness = 1f;
        public Drill drill;

        public static Deposit Make(Vector3 pos, float richness, Transform parent)
        {
            var root = new GameObject("OreDeposit");
            root.transform.SetParent(parent, false);
            root.transform.position = pos;
            var d = root.AddComponent<Deposit>();
            d.richness = richness;
            Prim.Box("Base", root.transform, new Vector3(2f, 0.6f, 2f), Vector3.zero, new Color(0.32f, 0.27f, 0.23f));
            // Visible ore bits hint at richness
            int bits = 3 + Mathf.RoundToInt(richness * 3);
            for (int i = 0; i < bits; i++)
            {
                var t = Ore.Roll(richness * 1.5f);
                var p = new Vector3(Random.Range(-0.7f, 0.7f), 0.6f, Random.Range(-0.7f, 0.7f));
                var b = Prim.Box("Bit", root.transform, Vector3.one * Random.Range(0.18f, 0.32f), p, Ore.Color(t), false);
                b.transform.localRotation = Random.rotation;
            }
            All.Add(d);
            return d;
        }

        void OnDestroy() => All.Remove(this);

        public static Deposit Nearest(Vector3 p, float range)
        {
            Deposit best = null;
            float bd = range * range;
            foreach (var d in All)
            {
                var v = d.transform.position - p; v.y = 0;
                if (v.sqrMagnitude < bd) { bd = v.sqrMagnitude; best = d; }
            }
            return best;
        }
    }

    // Automation step 1: mines on its own into a small buffer. Step 2: a belt carries it to the engine.
    public class Drill : MonoBehaviour
    {
        public Deposit deposit;
        public readonly Queue<OreType> buffer = new Queue<OreType>();
        public Belt belt;
        float t, beltT;
        Transform head;

        public static Drill Place(Deposit d)
        {
            var root = new GameObject("Drill");
            root.transform.SetParent(d.transform, false);
            root.transform.localPosition = new Vector3(0, 0.6f, 0);
            var dr = root.AddComponent<Drill>();
            dr.deposit = d;
            d.drill = dr;
            Prim.Box("Frame", root.transform, new Vector3(1.8f, 0.4f, 1.8f), Vector3.zero, new Color(0.38f, 0.4f, 0.44f));
            Prim.Box("Tower", root.transform, new Vector3(0.9f, 1.3f, 0.9f), new Vector3(0, 0.4f, 0), new Color(0.45f, 0.47f, 0.5f));
            dr.head = Prim.Shape(PrimitiveType.Cylinder, "Head", root.transform, new Vector3(0.6f, 0.15f, 0.6f), new Vector3(0, 1.85f, 0), new Color(1f, 0.42f, 0.1f)).transform;
            return dr;
        }

        void Update()
        {
            head.Rotate(0, 360f * Time.deltaTime, 0);
            if (buffer.Count < Tune.DrillBuffer)
            {
                t += Time.deltaTime;
                if (t >= Tune.DrillInterval) { t = 0; buffer.Enqueue(Ore.Roll(deposit.richness)); }
            }
            if (belt != null && buffer.Count > 0)
            {
                beltT += Time.deltaTime;
                if (beltT >= Tune.BeltSpacing) { beltT = 0; belt.Send(buffer.Dequeue()); }
            }
        }
    }

    // A straight graybox belt from a drill to the nearest engine intake. It never stops:
    // if the engine is full, ore spills and jolts the heat.
    public class Belt : MonoBehaviour
    {
        Vector3 a, b;
        readonly List<(Transform tr, OreType type, float s)> items = new List<(Transform, OreType, float)>();
        float len;

        public static Belt Lay(Drill d, EngineCore engine)
        {
            var root = new GameObject("Belt");
            var bl = root.AddComponent<Belt>();
            bl.a = d.transform.position + Vector3.up * 0.1f - Vector3.up * 0.6f;
            bl.b = engine.IntakePoint(bl.a);
            bl.a.y = bl.b.y = 0.15f;
            bl.len = Vector3.Distance(bl.a, bl.b);
            var dir = (bl.b - bl.a).normalized;
            var seg = Prim.Box("Track", root.transform, new Vector3(0.9f, 0.2f, bl.len), Vector3.zero, new Color(0.2f, 0.42f, 0.46f), false);
            seg.transform.position = (bl.a + bl.b) * 0.5f + Vector3.down * 0.1f;
            seg.transform.rotation = Quaternion.LookRotation(dir);
            for (float s = 0.5f; s < bl.len; s += 1f)
            {
                var rib = Prim.Box("Rib", root.transform, new Vector3(0.95f, 0.04f, 0.08f), Vector3.zero, new Color(0.12f, 0.12f, 0.14f), false);
                rib.transform.position = bl.a + dir * s + Vector3.up * 0.1f;
                rib.transform.rotation = Quaternion.LookRotation(dir);
            }
            d.belt = bl;
            bl.engine = engine;
            return bl;
        }

        EngineCore engine;

        public void Send(OreType t)
        {
            var go = Prim.Shape(PrimitiveType.Cube, "BeltOre", transform, Vector3.one * 0.3f, a, Ore.Color(t));
            items.Add((go.transform, t, 0f));
        }

        void Update()
        {
            for (int i = items.Count - 1; i >= 0; i--)
            {
                var it = items[i];
                it.s += Tune.BeltSpeed * Time.deltaTime;
                if (it.s >= len)
                {
                    engine.Accept(it.type, b, fromBelt: true);
                    Destroy(it.tr.gameObject);
                    items.RemoveAt(i);
                    continue;
                }
                it.tr.position = Vector3.Lerp(a, b, it.s / len) + Vector3.up * 0.25f;
                items[i] = it;
            }
        }
    }
}
