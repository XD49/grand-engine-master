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
    public sealed class GridWall : MonoBehaviour, IBreakCell, ICapped, GE.Survival.Items.IMaterial
    {
        public const float Pole = 0.5f, PoleH = 1f, Arm = 0.375f, ArmH = 0.875f, LevelH = 1f;
        public static readonly Vector2Int[] D4 = { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down }; // +x, -x, +z, -z (the slab's axes)
        public float MaxHp = 60f;
        public string Material => "plank"; // HARM-2: what it is made of (Tables/materials.csv): every grid wall piece is plank wood today
        public float Hp { get; private set; }
        public int Stage { get; private set; } // 0 whole, 1 leaning, 2 cracked, 3 broken
        public GridBuild.Slab S; public Vector2Int K; public int Level;
        // BUILD-1 (grid.frame): in a frame build Level counts half-metre steps from the build's level 0 and High is the piece's own
        // height in steps; Grounded: it was set on the ground; RowId: its row of Tables/pieces.csv. In a build of today all three stay unset.
        public bool Grounded; public int High = 2; public string RowId = "";
        // BUILD-1 step 4: a column is a wall piece in every rule (held, gnawed, broken) that is a post: Level is the level of its top
        // metre, High its whole length in steps; the rest reaches down (Down steps) to the earth and Sink m into it. No wind share.
        public bool Column { get; private set; } public int Down => Column ? Mathf.Max(0, High - 2) : 0; public float Sink { get; private set; }
        public const float ColW = 0.3f; Transform colLook;
        public void BeColumn(int steps, float sink, Material m)
        {
            Column = true; High = Mathf.Max(2, steps); Sink = Mathf.Max(0f, sink);
            colLook = Part(body, PrimitiveType.Cube, Vector3.zero, Vector3.one, m).transform; colLook.name = "column"; Shape(new bool[4], false);
        }
        void ShapeColumn()
        {
            float h = High * 0.5f + Sink; var c = new Vector3(0f, PoleH - h * 0.5f, 0f); var sz = new Vector3(ColW, h, ColW);
            colLook.localPosition = c; colLook.localScale = sz; pole.gameObject.SetActive(false); foreach (var a in arms) a.gameObject.SetActive(false);
            HasPole = true; Tall = false; Arms = 0; ShapeName = "column";
            colPole.enabled = Stage < 3; colPole.center = c; colPole.size = sz; foreach (var a in colArms) a.enabled = false;
        }
        // FOUNDATION-1 (walls reach down): a piece on the ground of a build of blocks goes on down to the earth under its level; its colliders go with it
        public float Reach { get; private set; } Transform reachFoot;
        public void BeReach(float m)
        {
            Reach = m < 0.02f || Column ? 0f : m;
            if (!Stair) return;
            if (Reach <= 0f) { if (reachFoot) reachFoot.gameObject.SetActive(false); return; }
            if (!reachFoot) { var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = "stair foot"; g.transform.SetParent(body, false); g.GetComponent<MeshRenderer>().sharedMaterial = stairWood; reachFoot = g.transform; }
            reachFoot.gameObject.SetActive(true); reachFoot.localPosition = new Vector3(0f, -Reach * 0.5f, 0f); reachFoot.localScale = new Vector3(0.96f, Reach, 0.96f);
        }
        void ReachPart(Transform t) { if (!t.gameObject.activeSelf) return; var p = t.localPosition; var s = t.localScale; t.localScale = new Vector3(s.x, s.y + Reach, s.z); t.localPosition = new Vector3(p.x, p.y - Reach * 0.5f, p.z); }
        public bool Capped { get; set; } // FLOOR-1: a standing floor unit rests on its top (GridBuild.Support sets it)
        // STAIR-1 (director 12-20): a stair is a wall piece in every rule (held, broken, gnawed, the swarm's wall) with steps for a
        // body: Face = the D4 side its high end is on (he walks up toward it), StepM = the rise a step (1 m / a whole number of steps)
        public bool Stair { get; private set; } public int Face { get; private set; } public float StepM { get; private set; }
        public int Steps => Stair ? Mathf.Max(1, Mathf.RoundToInt(1f / Mathf.Max(0.05f, StepM))) : 0;
        readonly List<BoxCollider> colSteps = new List<BoxCollider>(); BoxCollider colRamp; Material stairWood, stairTread;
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
        public IEnumerable<BoxCollider> Colliders { get { if (colPole) yield return colPole; foreach (var c in colArms) if (c) yield return c; foreach (var c in colSteps) if (c) yield return c; if (colRamp) yield return colRamp; } }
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
        public Vector3 Top => transform.position + Vector3.up * (Stair || HasPole || Tall ? PoleH : ArmH);

        public static GridWall Make(Transform parent, Vector3 basePos, float yaw, Material wood, Material dark, System.Action<GridWall, int> onStage, Material post = null) // MAT-WALL-2: the post may wear its own material (null: the wall's)
        {
            var go = new GameObject("wood wall piece (GRID-2)"); go.transform.SetParent(parent, true);
            go.transform.SetPositionAndRotation(basePos, Quaternion.Euler(0f, yaw, 0f));
            var w = go.AddComponent<GridWall>(); w.onStage = onStage; w.Hp = w.MaxHp;
            w.body = new GameObject("body").transform; w.body.SetParent(go.transform, false);
            w.pole = Part(w.body, PrimitiveType.Cube, Vector3.zero, Vector3.one, post ? post : wood).transform; w.pole.name = "pole";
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
            if (Stair) { ShapeStair(); return; }
            if (Column) { ShapeColumn(); return; }
            Lay(pole, arms, nb, above); if (Reach > 0f) { ReachPart(pole); foreach (var a in arms) ReachPart(a); }
            HasPole = pole.gameObject.activeSelf; Tall = above; int n = 0; foreach (var b in nb) if (b) n++; Arms = n;
            ShapeName = n == 0 ? "alone" : Straight(nb) ? "straight" : n == 1 ? "end" : n == 2 ? "corner" : n == 3 ? "T" : "cross";
            bool live = Stage < 3;
            colPole.enabled = live && HasPole; colPole.center = pole.localPosition; colPole.size = pole.localScale;
            for (int i = 0; i < 4; i++) { colArms[i].enabled = live && nb[i]; if (nb[i]) { colArms[i].center = arms[i].localPosition; colArms[i].size = arms[i].localScale; } }
        }
        // STAIR-1: make this piece a stair (no pole, no arms, no joining): steps of stepM, the high end on side face
        public void BeStair(int face, float stepM, Material wood, Material tread)
        {
            Stair = true; Face = ((face % 4) + 4) % 4; StepM = stepM; stairWood = wood; stairTread = tread; ShapeStair();
        }
        public void Restep(float stepM) { if (!Stair || Mathf.Approximately(stepM, StepM)) return; StepM = stepM; ShapeStair(); }
        // STAIR-1 the look (director 12-20: "from Blender, or we can't see which is which"): Art's Stair_v01 (1 x 1 x 1 m, four
        // 0.25 m steps, origin at the middle of the cell's bottom, +Z the high side), copied to Loop/Grid/Resources/Stair/; until
        // it is there, a plain wedge. The steps are colliders only: a column a step (the solid) and, under the walk, a smooth ramp
        // through the step noses (no bob from step to step: the first lip is one step, then a slope; 45 degrees at 0.25 m steps)
        public const string StairModelPath = "Stair/Stair_v01";
        static GameObject stairModel; static bool stairLooked; static Mesh wedge;
        public static bool HasStairModel { get { if (!stairLooked) { stairLooked = true; stairModel = Resources.Load<GameObject>(StairModelPath); } return stairModel != null; } }
        // the look under parent, high side toward local +Z (the caller turns it). Art's two slots: Stair_Frame takes the wall
        // piece's wood, Stair_Tread the floor's (one family, told apart); force: every slot (a ghost). The wedge: frame.
        public static Transform MakeStairLook(Transform parent, Material frame, Material tread = null, Material force = null)
        {
            Transform t; var wedgeMat = frame;
            if (HasStairModel)
            {
                var g = Instantiate(stairModel, parent, false); g.name = "stair look (Art Stair_v01)"; t = g.transform; t.localPosition = Vector3.zero; t.localRotation = Quaternion.identity; t.localScale = Vector3.one;
                foreach (var c in g.GetComponentsInChildren<Collider>()) Destroy(c);
                foreach (var r in g.GetComponentsInChildren<Renderer>())
                {
                    var ms = r.sharedMaterials;
                    for (int i = 0; i < ms.Length; i++) { string n = ms[i] ? ms[i].name : ""; bool isTread = n.Contains("Tread") || (!n.Contains("Frame") && i == 1); ms[i] = isTread && tread ? tread : frame; }
                    r.sharedMaterials = ms;
                }
            }
            else
            {
                var g = new GameObject("stair look (plain wedge: the Art model is not in yet)"); t = g.transform; t.SetParent(parent, false);
                g.AddComponent<MeshFilter>().sharedMesh = Wedge(); g.AddComponent<MeshRenderer>().sharedMaterial = wedgeMat;
            }
            if (force) foreach (var r in t.GetComponentsInChildren<Renderer>()) { var ms = r.sharedMaterials; for (int i = 0; i < ms.Length; i++) ms[i] = force; r.sharedMaterials = ms; }
            return t;
        }
        static Mesh Wedge()
        {
            if (wedge) return wedge;
            float x = 0.48f, z = 0.5f, h = PoleH;
            Vector3 a = new Vector3(-x, 0f, -z), b = new Vector3(x, 0f, -z), c = new Vector3(x, 0f, z), d = new Vector3(-x, 0f, z), e = new Vector3(-x, h, z), f = new Vector3(x, h, z);
            var v = new List<Vector3>(); var tr = new List<int>();
            void Face(params Vector3[] p) { int i0 = v.Count; v.AddRange(p); for (int i = 1; i + 1 < p.Length; i++) tr.AddRange(new[] { i0, i0 + i, i0 + i + 1 }); }
            Face(a, e, f, b); Face(d, c, f, e); Face(a, b, c, d); Face(a, d, e); Face(b, f, c); // the slope, the back, the bottom, the sides
            wedge = new Mesh { name = "stair wedge (STAIR-1 stand-in)" }; wedge.SetVertices(v); wedge.SetTriangles(tr, 0); wedge.RecalculateNormals(); wedge.RecalculateBounds(); return wedge;
        }
        // step i of n (0 = the lowest) as a box in the piece's space: centre and size
        public static void StepBox(int face, int n, int i, out Vector3 center, out Vector3 size, float cell = 1f)
        {
            var d = new Vector3(D4[face].x, 0f, D4[face].y); float deep = cell / n, h = PoleH / n * (i + 1), wide = cell * 0.96f;
            center = d * (-cell * 0.5f + deep * (i + 0.5f)) + Vector3.up * (h * 0.5f);
            size = D4[face].x != 0 ? new Vector3(deep, h, wide) : new Vector3(wide, h, deep);
        }
        Transform look;
        void ShapeStair()
        {
            pole.gameObject.SetActive(false); foreach (var a in arms) a.gameObject.SetActive(false); cracks.SetActive(false);
            HasPole = false; Arms = 0; Tall = true; ShapeName = "stair";
            var d = new Vector3(D4[Face].x, 0f, D4[Face].y);
            if (!look) look = MakeStairLook(body, stairWood, stairTread);
            look.localRotation = Quaternion.LookRotation(d);
            int n = Steps; bool live = Stage < 3; colPole.enabled = false; foreach (var c in colArms) c.enabled = false;
            while (colSteps.Count < n) { var g = new GameObject("col step " + colSteps.Count); g.transform.SetParent(transform, false); colSteps.Add(g.AddComponent<BoxCollider>()); }
            for (int i = 0; i < colSteps.Count; i++) { bool on = i < n; colSteps[i].enabled = live && on; if (on) { StepBox(Face, n, i, out var ce, out var sz); colSteps[i].center = ce; colSteps[i].size = sz; } }
            // the ramp: its top face runs from the first nose (0, rise) to the last (1 - deep, 1 m), as wide as the steps
            if (!colRamp) { var g = new GameObject("col ramp"); g.transform.SetParent(transform, false); colRamp = g.AddComponent<BoxCollider>(); }
            float deep = 1f / n, rise = PoleH / n, run = 1f - deep, up = PoleH - rise, thick = 0.06f;
            colRamp.enabled = live && n > 1; var rt = colRamp.transform;
            rt.localRotation = Quaternion.LookRotation(d) * Quaternion.Euler(-Mathf.Atan2(up, Mathf.Max(0.01f, run)) * Mathf.Rad2Deg, 0f, 0f);
            var mid = d * (-0.5f + run * 0.5f) + Vector3.up * (rise + up * 0.5f);
            rt.localPosition = mid - (rt.localRotation * Vector3.up) * (thick * 0.5f);
            colRamp.center = Vector3.zero; colRamp.size = new Vector3(0.96f, thick, Mathf.Sqrt(run * run + up * up));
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
        // BUILD-1 step 2: a load gives a piece the health it had (and the look that goes with it)
        public void Restore(float hp) { Hp = Mathf.Clamp(hp, 0f, MaxHp); int s = Hp <= 0f ? 3 : Hp < MaxHp * 0.4f ? 2 : Hp < MaxHp * 0.7f ? 1 : 0; if (s > Stage) { _ = Bounds; SetStage(s); } }
        // BUILD-1 step 3 (the hammer, behind grid.frame): mending also gives back the look of the health it has (no lean, no cracks)
        public void Mend(float hp) { Restore(hp); if (Stage >= 3) return; int s = Hp < MaxHp * 0.4f ? 2 : Hp < MaxHp * 0.7f ? 1 : 0; if (s < Stage) { Stage = s; leanGoal = s == 0 ? 0f : s == 1 ? 4f : 8f; cracks.SetActive(s >= 2 && !Stair && !Column); } }
        public void SetStage(int s)
        {
            Stage = s;
            leanGoal = s == 0 ? 0f : s == 1 ? 4f : 8f; cracks.SetActive(s >= 2 && !Stair && !Column);
            if (s >= 3)
            {
                // it falls apart: a stump, nothing to stop a body or the wind
                body.gameObject.SetActive(false); stump.SetActive(Level == 0 || Grounded); // a piece up a stack leaves no stump in the air (SWARM-3b cascade)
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
