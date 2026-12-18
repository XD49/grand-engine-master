using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Loop.Grid
{
    // GRID-1 (Lead 12-19): one stick wall on a cell edge: a post at one end and a 1 m x 2 m panel of upright sticks.
    // It blocks bodies (a solid box: the player's capsule stops on it), the wind (the same box in SnowRig.ExtraWalls, share 1)
    // and the swarm (an IBreakCell: Register in OnEnable, Unregister in OnDisable, BreakCells.Changed() when Blocking flips).
    // Damage shows: under 70% it leans, under 40% it leans more and cracks, at 0 the middle sticks fall out: a gap (no longer
    // blocking: the box goes, the wind comes through). Each stage is heard: wood_crack; the gap: wood_crack + log_drop_snow.
    public sealed class GridWall : MonoBehaviour, IBreakCell
    {
        public const float W = 1f, H = 2f, Thick = 0.1f;
        public float MaxHp = 60f;
        public float Hp { get; private set; }
        public int Stage { get; private set; } // 0 whole, 1 leaning, 2 cracked, 3 a gap
        public GridBuild.Edge Edge;
        public BoxCollider Box { get; private set; }
        public float DamageTaken { get; private set; }
        System.Action<GridWall, int> onStage;
        Transform panel; readonly Transform[] sticks = new Transform[9]; GameObject cracks;
        float leanDeg, leanGoal; float hitSndT = -9f;

        public bool Blocking => Stage < 3;
        public Bounds Bounds => Box ? Box.bounds : new Bounds(transform.position + Vector3.up, new Vector3(W, H, Thick));

        public static GridWall Make(Transform parent, Vector3 mid, float yaw, Material wood, Material dark, System.Action<GridWall, int> onStage)
        {
            var go = new GameObject("stick wall (GRID-1)"); go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(mid, Quaternion.Euler(0f, yaw, 0f));
            var w = go.AddComponent<GridWall>(); w.onStage = onStage; w.Hp = w.MaxHp;
            w.panel = new GameObject("panel").transform; w.panel.SetParent(go.transform, false);
            // the post at the left end, a little taller
            Part(w.panel, PrimitiveType.Cylinder, new Vector3(-W * 0.5f, (H + 0.1f) * 0.5f - 0.1f, 0f), new Vector3(0.13f, (H + 0.1f) * 0.5f, 0.13f), wood);
            for (int i = 0; i < w.sticks.Length; i++)
            {
                float x = -W * 0.5f + 0.1f + i * (W - 0.15f) / (w.sticks.Length - 1); float h = H * (0.93f + 0.07f * Mathf.PerlinNoise(i * 0.7f, 0.3f));
                w.sticks[i] = Part(w.panel, PrimitiveType.Cylinder, new Vector3(x, h * 0.5f - 0.05f, 0f), new Vector3(0.07f, h * 0.5f, 0.07f), wood).transform;
            }
            // two cross rails that bind the sticks
            foreach (float y in new[] { 0.45f, 1.55f }) { var r = Part(w.panel, PrimitiveType.Cylinder, new Vector3(0f, y, Thick * 0.5f), new Vector3(0.05f, W * 0.5f, 0.05f), wood); r.transform.localRotation = Quaternion.Euler(0f, 0f, 90f); }
            // the cracks: dark splits over the face (shown from stage 2)
            w.cracks = new GameObject("cracks"); w.cracks.transform.SetParent(w.panel, false);
            for (int i = 0; i < 4; i++)
            {
                var c = Part(w.cracks.transform, PrimitiveType.Cube, new Vector3(-0.3f + i * 0.2f, 0.7f + 0.25f * (i % 2), -Thick * 0.55f), new Vector3(0.03f, 0.5f + 0.15f * (i % 3), 0.01f), dark);
                c.transform.localRotation = Quaternion.Euler(0f, 0f, (i % 2 == 0 ? 1f : -1f) * (12f + 7f * i));
            }
            w.cracks.SetActive(false);
            w.Box = go.AddComponent<BoxCollider>(); w.Box.center = new Vector3(0f, H * 0.5f, 0f); w.Box.size = new Vector3(W, H, Thick + 0.1f);
            return w;
        }
        static GameObject Part(Transform parent, PrimitiveType t, Vector3 local, Vector3 scale, Material m)
        {
            var g = GameObject.CreatePrimitive(t); var col = g.GetComponent<Collider>(); if (col) Destroy(col);
            g.transform.SetParent(parent, false); g.transform.localPosition = local; g.transform.localScale = scale; g.GetComponent<MeshRenderer>().sharedMaterial = m; return g;
        }

        void OnEnable() => BreakCells.Register(this);
        void OnDisable() => BreakCells.Unregister(this);

        public void Damage(float d)
        {
            if (d <= 0f || Stage >= 3) return;
            Hp = Mathf.Max(0f, Hp - d); DamageTaken += d;
            if (Time.time - hitSndT > 0.9f) { hitSndT = Time.time; Sfx.Play("fist_thud_wood", Mid, 0.35f, Random.Range(0.85f, 1.1f)); }
            int s = Hp <= 0f ? 3 : Hp < MaxHp * 0.4f ? 2 : Hp < MaxHp * 0.7f ? 1 : 0;
            if (s > Stage) SetStage(s);
        }
        public void SetStage(int s)
        {
            Stage = s;
            leanGoal = s == 0 ? 0f : s == 1 ? 6f : 12f; cracks.SetActive(s >= 2);
            if (s >= 3)
            {
                // the middle sticks fall out: a gap a body walks through
                for (int i = 2; i < sticks.Length - 2; i++) if (sticks[i]) sticks[i].gameObject.SetActive(false);
                if (Box) Box.enabled = false;
                BreakCells.Changed();
                Sfx.Play("wood_crack", Mid, 0.9f, 0.85f); Sfx.Play("log_drop_snow", Mid, 0.7f);
            }
            else if (s > 0) Sfx.Play("wood_crack", Mid, 0.6f + 0.15f * s, 1.1f - 0.1f * s);
            onStage?.Invoke(this, s);
        }
        public Vector3 Mid => transform.position + Vector3.up * 1f;
        void Update()
        {
            // the lean: away from what hits it is unknown here; it leans to the back (local -z) about its foot
            leanDeg = Mathf.MoveTowards(leanDeg, leanGoal, 30f * Time.deltaTime);
            if (panel) panel.localRotation = Quaternion.Euler(-leanDeg, 0f, 0f);
        }
    }
}
