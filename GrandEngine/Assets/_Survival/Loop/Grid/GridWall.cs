using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Loop.Grid
{
    // GRID-2 (Lead 12-19, the director's yes on reports/mockups/fence_minecraft_wall_wood_v1.png): one wall piece in the MIDDLE of a
    // 1 m cell, the stone-wall-style joining in opaque wood. Alone: a pole 0.5 x 0.5 m, 1.0 m high. A piece beside it on a side: a
    // plank arm from the pole to the cell edge on that side, 0.375 m thick, 0.875 m high. Exactly two opposite sides: no pole, one
    // straight arm across. Corner, end, T, cross: the pole stays. A piece directly above: the arms go to the full 1.0 m (no slit).
    // Pieces stack by levels (Level 0 on the ground, 1 m a level). GridBuild works out the neighbours and calls Shape.
    // It blocks bodies (box colliders the shape's own size: he can stand and walk on top), the wind (each box in SnowRig.ExtraWalls,
    // share 1) and the swarm (an IBreakCell). Damage: under 70% it leans, under 40% it leans more and cracks, at 0 it falls apart:
    // a low stump, no colliders, not Blocking; the neighbours re-shape. Heard: fist_thud_wood as it is hit, wood_crack at each stage,
    // wood_crack + log_drop_snow when it breaks.
    public sealed class GridWall : MonoBehaviour, IBreakCell, ICapped
    {
        public const float Pole = 0.5f, PoleH = 1f, Arm = 0.375f, ArmH = 0.875f, LevelH = 1f;
        public static readonly Vector2Int[] D4 = { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down }; // +x, -x, +z, -z (the slab's axes)
        public float MaxHp = 60f;
        public float Hp { get; private set; }
        public int Stage { get; private set; } // 0 whole, 1 leaning, 2 cracked, 3 broken
        public GridBuild.Slab S; public Vector2Int K; public int Level;
        public bool Capped { get; set; } // FLOOR-1: a standing floor unit rests on its top (GridBuild.Support sets it)
        public float DamageTaken { get; private set; }
        public bool HasPole { get; private set; }
        public int Arms { get; private set; }  // how many arms show
        public bool Tall { get; private set; } // arms at the full 1.0 m (a piece above)
        public string ShapeName { get; private set; } = "alone";
        System.Action<GridWall, int> onStage;
        Transform body; Transform pole; readonly Transform[] arms = new Transform[4]; GameObject cracks, stump;
        BoxCollider colPole; readonly BoxCollider[] colArms = new BoxCollider[4];
        float leanDeg, leanGoal; float hitSndT = -9f;

        public bool Blocking => Stage < 3;
        public bool Solid { get { if (colPole && colPole.enabled) return true; foreach (var c in colArms) if (c && c.enabled) return true; return false; } }
        public IEnumerable<BoxCollider> Colliders { get { if (colPole) yield return colPole; foreach (var c in colArms) if (c) yield return c; } }
        public Bounds Bounds
        {
            get
            {
                bool any = false; var b = StumpBounds;
                foreach (var c in Colliders) if (c.enabled) { if (!any) { b = c.bounds; any = true; } else b.Encapsulate(c.bounds); }
                if (any) { lastLive = b; hasLive = true; return b; }
                // broken (SWARM-3b): the box it stood in, so what rested on it can be found (the swarm's cascade); the stump's own box is StumpBounds
                return hasLive ? lastLive : b;
            }
        }
        Bounds lastLive; bool hasLive;
        public Bounds StumpBounds => new Bounds(transform.position + Vector3.up * 0.15f, new Vector3(0.45f, 0.3f, 0.45f));
        public Vector3 Mid => transform.position + Vector3.up * 0.5f;
        public Vector3 Top => transform.position + Vector3.up * (HasPole ? PoleH : Tall ? PoleH : ArmH);

        public static GridWall Make(Transform parent, Vector3 basePos, float yaw, Material wood, Material dark, System.Action<GridWall, int> onStage)
        {
            var go = new GameObject("wood wall piece (GRID-2)"); go.transform.SetParent(parent, true);
            go.transform.SetPositionAndRotation(basePos, Quaternion.Euler(0f, yaw, 0f));
            var w = go.AddComponent<GridWall>(); w.onStage = onStage; w.Hp = w.MaxHp;
            w.body = new GameObject("body").transform; w.body.SetParent(go.transform, false);
            w.pole = Part(w.body, PrimitiveType.Cube, Vector3.zero, Vector3.one, wood).transform; w.pole.name = "pole";
            for (int i = 0; i < 4; i++) { w.arms[i] = Part(w.body, PrimitiveType.Cube, Vector3.zero, Vector3.one, wood).transform; w.arms[i].name = "arm " + i; }
            // the cracks: dark splits on all four faces (shown from stage 2)
            w.cracks = new GameObject("cracks"); w.cracks.transform.SetParent(w.body, false);
            for (int f = 0; f < 4; f++)
                for (int i = 0; i < 2; i++)
                {
                    var n = new Vector3(D4[f].x, 0f, D4[f].y); var across = Vector3.Cross(Vector3.up, n);
                    var c = Part(w.cracks.transform, PrimitiveType.Cube, n * (Pole * 0.5f + 0.006f) + across * (i == 0 ? -0.1f : 0.08f) + Vector3.up * (0.35f + 0.25f * i), new Vector3(0.02f, 0.4f, 0.02f), dark);
                    c.transform.localRotation = Quaternion.LookRotation(n) * Quaternion.Euler(0f, 0f, i == 0 ? 14f : -19f);
                }
            w.cracks.SetActive(false);
            // what is left when it breaks: a low split stump
            w.stump = Part(go.transform, PrimitiveType.Cube, new Vector3(0f, 0.12f, 0f), new Vector3(0.42f, 0.24f, 0.42f), wood); w.stump.name = "stump"; w.stump.SetActive(false);
            var cp = new GameObject("col pole"); cp.transform.SetParent(go.transform, false); w.colPole = cp.AddComponent<BoxCollider>();
            for (int i = 0; i < 4; i++) { var ca = new GameObject("col arm " + i); ca.transform.SetParent(go.transform, false); w.colArms[i] = ca.AddComponent<BoxCollider>(); }
            w.Shape(new bool[4], false);
            return w;
        }

        // the joining rule (also the ghost's): which parts show, and their size; nb = a standing piece on that side (+x, -x, +z, -z)
        public static bool Straight(bool[] nb) => (nb[0] && nb[1] && !nb[2] && !nb[3]) || (nb[2] && nb[3] && !nb[0] && !nb[1]);
        public static void Lay(Transform pole, Transform[] arms, bool[] nb, bool above)
        {
            bool straight = Straight(nb); float ah = above ? PoleH : ArmH;
            pole.gameObject.SetActive(!straight); pole.localPosition = new Vector3(0f, PoleH * 0.5f, 0f); pole.localScale = new Vector3(Pole, PoleH, Pole);
            for (int i = 0; i < 4; i++)
            {
                arms[i].gameObject.SetActive(nb[i]); if (!nb[i]) continue;
                var d = new Vector3(D4[i].x, 0f, D4[i].y);
                arms[i].localPosition = d * 0.25f + Vector3.up * (ah * 0.5f);
                arms[i].localScale = D4[i].x != 0 ? new Vector3(0.5f, ah, Arm) : new Vector3(Arm, ah, 0.5f);
            }
        }
        public void Shape(bool[] nb, bool above)
        {
            Lay(pole, arms, nb, above);
            HasPole = pole.gameObject.activeSelf; Tall = above; int n = 0; foreach (var b in nb) if (b) n++; Arms = n;
            ShapeName = n == 0 ? "alone" : Straight(nb) ? "straight" : n == 1 ? "end" : n == 2 ? "corner" : n == 3 ? "T" : "cross";
            bool live = Stage < 3;
            colPole.enabled = live && HasPole; colPole.center = pole.localPosition; colPole.size = pole.localScale;
            for (int i = 0; i < 4; i++) { colArms[i].enabled = live && nb[i]; if (nb[i]) { colArms[i].center = arms[i].localPosition; colArms[i].size = arms[i].localScale; } }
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
            _ = Bounds; // keeps the standing box for after it breaks
            Hp = Mathf.Max(0f, Hp - d); DamageTaken += d;
            if (Time.time - hitSndT > 0.9f) { hitSndT = Time.time; Sfx.Play("fist_thud_wood", Mid, 0.35f, Random.Range(0.85f, 1.1f)); }
            int s = Hp <= 0f ? 3 : Hp < MaxHp * 0.4f ? 2 : Hp < MaxHp * 0.7f ? 1 : 0;
            if (s > Stage) SetStage(s);
        }
        public void SetStage(int s)
        {
            Stage = s;
            leanGoal = s == 0 ? 0f : s == 1 ? 4f : 8f; cracks.SetActive(s >= 2);
            if (s >= 3)
            {
                // it falls apart: a stump, nothing to stop a body or the wind
                body.gameObject.SetActive(false); stump.SetActive(Level == 0); // a piece up a stack leaves no stump in the air (SWARM-3b cascade)
                foreach (var c in Colliders) c.enabled = false;
                BreakCells.Changed();
                Sfx.Play("wood_crack", Mid, 0.9f, 0.85f); Sfx.Play("log_drop_snow", Mid, 0.7f);
            }
            else if (s > 0) Sfx.Play("wood_crack", Mid, 0.6f + 0.15f * s, 1.1f - 0.1f * s);
            onStage?.Invoke(this, s);
        }
        void Update()
        {
            // the lean: about its foot, toward local -z (the visual only; the colliders stay square)
            leanDeg = Mathf.MoveTowards(leanDeg, leanGoal, 30f * Time.deltaTime);
            if (body) body.localRotation = Quaternion.Euler(-leanDeg, 0f, 0f);
        }
    }
}
