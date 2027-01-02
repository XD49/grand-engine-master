using GE.Survival.Core;
using GE.Survival.Frame;
using UnityEngine;

namespace GE.Survival.Loop.Grid
{
    // BEAM-1 (switch grid.beam, OFF; it needs grid.frame): one beam or one brace of a frame build, its body. GridBuild owns the rule
    // (GridFrameHold.cs: the count of Frame/FrameCount.cs decides what holds); this is what stands in the scene.
    //   A BEAM is one piece of 2 squares (Tables/pieces.csv, row beam) lying level along one axis of the build. It lies ON its support:
    //   its top is the top of the column or wall it rests on (a height K in half metres), so a floor on it is flush with a floor on a
    //   wall top. Its squares are the count's beam squares at K.
    //   A BRACE is one diagonal of 1 m out by 1 m up (row brace): its foot on one square at K - 2, its top under a beam square at K on the
    //   next square along the axis.
    //   It falls when the count no longer holds it (the wall drop of today: at once, with a crack), tips to the ground and fades.
    // Co-op: nothing here is a player's. Its id is where it lies in its build (lasting: the same after a save and a load).
    public sealed class GridBeam : MonoBehaviour
    {
        public const float Deep = 0.22f, Wide = 0.22f, BraceW = 0.16f;
        public GridBuild.Slab S; public bool Brace;
        public Vector2Int K0;   // a beam: its first square; a brace: its FOOT square
        public int A, D;        // the axis (0: the build's x, 1: its z) and the way along it (+1 or -1): a beam's second square, a brace's top square is K0 + D along A
        public int Len = 2;     // a beam: 2 squares, or 1 (the short beam: where a 2 m one does not fit or hold; BEAM-1 fault 2+3)
        public int K;           // a beam: the height of its top in half metres (the top of its support); a brace: the height of its top (its foot is at K - 2)
        public float Hp = 120f, MaxHp = 120f; public string RowId = "";
        public bool Falling { get; private set; }
        public float FellAtT = -1f;
        public BoxCollider Col;
        Material mat; float vy; float fade = -1f; Vector3 spin;

        public static readonly int[] EX = { 1, 0 }, EY = { 0, 1 };
        public Vector2Int Step => new Vector2Int(EX[A] * D, EY[A] * D);
        public Vector2Int K1 => Brace || Len > 1 ? K0 + Step : K0; // a beam: its second square; a brace: its top square
        /// <summary>Where it lies in its build, the same after a save and a load (co-op: a lasting name for the piece)</summary>
        public string Id => $"{(Brace ? "brace" : "beam")} {K0.x},{K0.y} k{K} a{A}{(D > 0 ? "+" : "-")}{(!Brace && Len == 1 ? " 1m" : "")}";

        /// <summary>Its pieces of the count: a beam's two squares, or the brace</summary>
        public void Pieces(System.Collections.Generic.List<FramePiece> into)
        {
            if (Brace) { into.Add(BracePiece(K0, A, D, K)); return; }
            into.Add(new FramePiece(FrameKind.Beam, K0.x, K0.y, K, A)); if (Len > 1) into.Add(new FramePiece(FrameKind.Beam, K1.x, K1.y, K, A));
        }
        /// <summary>The count's brace from its foot square, toward D along A, its top at k: the count names the bay by its lower corner</summary>
        public static FramePiece BracePiece(Vector2Int foot, int a, int d, int k)
        {
            var low = d > 0 ? foot : foot + new Vector2Int(EX[a] * d, EY[a] * d);
            return new FramePiece(FrameKind.Brace, low.x, low.y, k - 2, a, d > 0 ? 1 : -1);
        }

        public static GridBeam Make(Transform parent, Vector3 from, Vector3 to, bool brace, Material m)
        {
            var go = new GameObject(brace ? "brace (BEAM-1)" : "beam (BEAM-1)"); go.transform.SetParent(parent, true);
            var b = go.AddComponent<GridBeam>(); b.Brace = brace; b.mat = m;
            b.Lay(from, to);
            var look = GameObject.CreatePrimitive(PrimitiveType.Cube); look.name = brace ? "brace log" : "beam log"; Destroy(look.GetComponent<Collider>());
            look.transform.SetParent(go.transform, false); look.transform.localScale = Vector3.one; look.GetComponent<MeshRenderer>().sharedMaterial = m;
            b.Col = go.AddComponent<BoxCollider>(); b.Col.size = Vector3.one;
            return b;
        }
        // a box from `from` to `to` (its long side), kept upright
        void Lay(Vector3 from, Vector3 to)
        {
            var along = to - from; float len = Mathf.Max(1e-3f, along.magnitude);
            transform.SetPositionAndRotation((from + to) * 0.5f, Quaternion.LookRotation(along / len, Vector3.up));
            transform.localScale = new Vector3(Brace ? BraceW : Wide, Brace ? BraceW : Deep, len);
        }

        /// <summary>It no longer holds: it drops at once (nothing to stand on), tips and fades on the ground</summary>
        public void Fall()
        {
            if (Falling) return;
            Falling = true; FellAtT = Time.time; if (Col) Col.enabled = false; vy = 0f;
            spin = new Vector3(Random.Range(-40f, 40f), Random.Range(-15f, 15f), Random.Range(-40f, 40f));
            Sfx.Play("wood_crack", transform.position, 0.8f, Random.Range(0.55f, 0.7f)); Sfx.Play("wall_smash_wood", transform.position, 0.45f, 0.9f);
            Destroy(gameObject, 7f); fade = 6.5f;
        }
        public float GroundY = float.NaN; // set by the builder when it falls: where it comes to rest
        void Update()
        {
            if (!Falling) return;
            var p = transform.position; float rest = float.IsNaN(GroundY) ? p.y - 50f : GroundY + transform.localScale.y * 0.5f;
            if (p.y > rest) { vy -= 9.81f * Time.deltaTime; p.y = Mathf.Max(rest, p.y + vy * Time.deltaTime); transform.position = p; transform.Rotate(spin * Time.deltaTime, Space.Self); if (p.y <= rest) Sfx.Play("log_drop_snow", p, 0.8f, 0.8f); }
        }
        Vector3 size0;
        void LateUpdate() { if (fade <= 0f) return; if (size0 == Vector3.zero) size0 = transform.localScale; fade -= Time.deltaTime; if (fade < 2f) transform.localScale = size0 * Mathf.Max(0.05f, fade / 2f); }
    }
}
