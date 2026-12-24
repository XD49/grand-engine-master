using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Loop.Grid
{
    // FLOOR-1 (director 12-20): one floor unit, a 1 x 1 m plank tile on the grid. Its top is flush with the top of the level
    // under it (a pole's top): Thick m of it sits down over the pole, so the climb onto a floor is the climb onto that level.
    // GridBuild owns the rule (held = a path of at most N floor units to a capped unit); this is the unit's body:
    //   creak: shakes and tilts toward the gap, a low crack; fall: the collider off at once (he and anything on it drop),
    //   it tips and drops to what is under it, splits into three planks (no colliders: nothing to catch on), they fade.
    public sealed class GridFloor : MonoBehaviour
    {
        public const float Thick = 0.08f;
        public GridBuild.Slab S; public Vector2Int K; public int Level; // Level: the level it caps (a floor on 1-high walls: 1)
        public float TopY;          // world y of its top (the level's top)
        public int Dist = -1;       // floor steps to a capped unit (0: capped), -1: not held
        public float FallAt = -1f, CreakFrom = -1f; public Vector3 GapDir; // a fall booked (the crumble), its creak start, toward the lost support
        public bool Falling { get; private set; }
        public bool Down { get; private set; } // fallen and landed
        public float FellAtT = -1f, LandedAtT = -1f, CreakedAtT = -1f; // read-outs (gates)
        public float LandY;
        public BoxCollider Col; Transform plank; Vector3 plankHome; Material mat;
        readonly List<Transform> riders = new List<Transform>(); // the ammo box (anything placed on it rides it down)

        public static GridFloor Make(Transform parent, Vector3 cellMid, float topY, float yaw, float cellM, Material m)
        {
            var go = new GameObject("floor unit (FLOOR-1)"); go.transform.SetParent(parent, true);
            go.transform.SetPositionAndRotation(new Vector3(cellMid.x, topY, cellMid.z), Quaternion.Euler(0f, yaw, 0f));
            var f = go.AddComponent<GridFloor>(); f.TopY = topY; f.mat = m;
            var p = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(p.GetComponent<Collider>()); p.name = "planks";
            p.transform.SetParent(go.transform, false); p.transform.localPosition = new Vector3(0f, -Thick * 0.5f, 0f); p.transform.localScale = new Vector3(cellM * 0.995f, Thick, cellM * 0.995f);
            p.GetComponent<MeshRenderer>().sharedMaterial = m; f.plank = p.transform; f.plankHome = p.transform.localPosition;
            // the seams between planks (dark lines across): read as boards, not a stone tile
            for (int i = 1; i < 4; i++) { var s = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(s.GetComponent<Collider>()); s.transform.SetParent(p.transform, false); s.transform.localPosition = new Vector3(-0.5f + i * 0.25f, 0.51f, 0f); s.transform.localScale = new Vector3(0.012f, 0.02f, 1f); s.GetComponent<MeshRenderer>().sharedMaterial = Seam; }
            f.Col = go.AddComponent<BoxCollider>(); f.Col.center = new Vector3(0f, -Thick * 0.5f, 0f); f.Col.size = new Vector3(cellM, Thick, cellM);
            return f;
        }
        static Material seam; static Material Seam { get { if (!seam) { seam = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "floor seams" }; seam.SetColor("_BaseColor", new Color(0.18f, 0.13f, 0.08f)); } return seam; } }
        // WALLS-STEP-1: a hidden ramp up to a higher floor beside it. Straight at a 0.3 m step he walks up, slantwise he slid along it and
        // off the floor's edge. No picture; the aim does not see it (it holds no GridFloor). rise 0: none
        readonly BoxCollider[] lips = new BoxCollider[4]; const float LipDeg = 40f;
        public void Lip(int side, float rise, float cellM)
        {
            var c = lips[side]; bool on = rise > 0.05f && Standing; if (!on) { if (c) c.enabled = false; return; }
            if (!c) { var g = new GameObject("col lip " + side); g.transform.SetParent(transform, false); c = lips[side] = g.AddComponent<BoxCollider>(); }
            var d = new Vector3(GridWall.D4[side].x, 0f, GridWall.D4[side].y); var rot = Quaternion.LookRotation(d) * Quaternion.Euler(-LipDeg, 0f, 0f); float len = rise / Mathf.Sin(LipDeg * Mathf.Deg2Rad), thick = 0.04f;
            c.transform.localRotation = rot; c.transform.localPosition = d * (cellM * 0.5f) + Vector3.up * rise - rot * Vector3.forward * (len * 0.5f) - rot * Vector3.up * (thick * 0.5f); c.size = new Vector3(cellM, thick, len); c.enabled = true;
        }
        public bool Standing => !Falling && !Down;
        public void Ride(Transform t) { if (t && !riders.Contains(t)) { riders.Add(t); t.SetParent(transform, true); } }
        public void Unride(Transform t) { riders.Remove(t); }
        public IReadOnlyList<Transform> Riders => riders;

        public void Creak(Vector3 gapDir) { GapDir = gapDir; CreakedAtT = Time.time; Sfx.Play("wood_crack", transform.position, 0.9f, Random.Range(0.45f, 0.6f)); }
        public void Uncreak() { FallAt = -1f; CreakFrom = -1f; CreakedAtT = -1f; if (plank) { plank.localPosition = plankHome; plank.localRotation = Quaternion.identity; } }
        float fallT0; Vector3 fromPos; Quaternion fromRot, toRot; float vy;
        public void Fall(float landY)
        {
            if (Falling || Down) return;
            Falling = true; FellAtT = Time.time; LandY = landY; foreach (var l in lips) if (l) l.enabled = false; Col.enabled = false; // at once: he drops with it, nothing to catch on
            if (plank) { plank.localPosition = plankHome; plank.localRotation = Quaternion.identity; }
            fromPos = transform.position; fromRot = transform.rotation; vy = 0f; fallT0 = Time.time;
            var axis = Vector3.Cross(Vector3.up, GapDir.sqrMagnitude > 0.01f ? GapDir.normalized : Vector3.forward);
            toRot = Quaternion.AngleAxis(Random.Range(10f, 25f), axis) * fromRot;
            Sfx.Play("wall_smash_wood", transform.position, 0.55f, Random.Range(1.0f, 1.2f));
        }
        void Update()
        {
            if (Falling)
            {
                vy -= 9.81f * Time.deltaTime; var p = transform.position; p.y += vy * Time.deltaTime;
                float k = Mathf.Clamp01((fromPos.y - p.y) / Mathf.Max(0.3f, fromPos.y - LandY));
                transform.rotation = Quaternion.Slerp(fromRot, toRot, k);
                if (p.y <= LandY) { p.y = LandY; transform.position = p; Land(); return; }
                transform.position = p; return;
            }
            if (Down) return;
            if (CreakFrom >= 0f && Time.time >= CreakFrom && plank)
            {   // the creak: a shake (about 2 cm) and a tilt toward the gap growing to 4 degrees
                float k = Mathf.Clamp01((Time.time - CreakFrom) / Mathf.Max(0.05f, FallAt - CreakFrom));
                plank.localPosition = plankHome + new Vector3(Mathf.Sin(Time.time * 53f), 0f, Mathf.Cos(Time.time * 47f)) * 0.02f - Vector3.up * 0.03f * k;
                var ax = transform.InverseTransformDirection(Vector3.Cross(Vector3.up, GapDir.sqrMagnitude > 0.01f ? GapDir.normalized : Vector3.forward));
                plank.localRotation = Quaternion.AngleAxis(4f * k, ax);
            }
        }
        void Land()
        {
            Falling = false; Down = true; LandedAtT = Time.time;
            Sfx.Play("log_drop_snow", transform.position, 0.9f, 0.75f); Sfx.Play("wall_smash_wood", transform.position, 0.3f, 0.8f);
            foreach (var r in riders) if (r) { r.SetParent(S != null ? S.Root : null, true); var e = r.eulerAngles; r.rotation = Quaternion.Euler(0f, e.y, 0f); var q = r.position; q.y = LandY; r.position = q; }
            riders.Clear();
            // three planks, no colliders, fade (shrink) over 6 s
            if (plank) Destroy(plank.gameObject);
            for (int i = 0; i < 3; i++)
            {
                var b = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(b.GetComponent<Collider>()); b.name = "floor plank (debris)";
                b.transform.SetParent(transform, false); b.transform.localPosition = new Vector3(-0.33f + i * 0.33f + Random.Range(-0.05f, 0.05f), 0.02f, Random.Range(-0.1f, 0.1f));
                b.transform.localRotation = Quaternion.Euler(Random.Range(-8f, 8f), Random.Range(-25f, 25f), Random.Range(-8f, 8f)); b.transform.localScale = new Vector3(0.3f, Thick, 0.95f);
                b.GetComponent<MeshRenderer>().sharedMaterial = mat;
            }
            Destroy(gameObject, 6.2f); fade = 6f;
        }
        float fade = -1f;
        void LateUpdate() { if (fade > 0f) { fade -= Time.deltaTime; float k = Mathf.Clamp01(fade / 2f); transform.localScale = new Vector3(1f, Mathf.Max(0.05f, k), 1f); } }
    }
}
