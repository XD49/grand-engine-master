using System.Collections.Generic;
using GE.Survival.FireScene;
using GE.Survival.One;
using UnityEngine;

namespace GE.Survival.Loop
{
    // HAUL-WEIGHT-1: a boulder of rock or ore that the axe breaks into pieces with their own kg. The numbers and the shape are
    // stand-ins (the crash site's low cover rock, tinted). It shrinks as it gives, and the last piece is the end of it.
    public sealed class HaulSource : MonoBehaviour
    {
        public static readonly List<HaulSource> All = new List<HaulSource>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => All.Clear();

        public string Kind = "rock";
        public int PiecesLeft = 6;
        public int StrikesPerPiece = 4;
        public float PieceCm = 20f;
        public float PieceLenM = 0.24f;
        [Tooltip("His chest to the place the axe lands, m")] public float ReachM = 2.4f;
        public int Strikes { get; private set; }
        public int Given { get; private set; }
        int all;
        Collider body;
        Vector3 fullSize;
        Material mat;
        System.Random dice;

        public static HaulSource Make(string kind, Vector3 at, Vector3 size, int pieces, Color colour)
        {
            var go = new GameObject("haul source: " + kind);
            go.SetActive(false);
            var s = go.AddComponent<HaulSource>();
            s.Kind = kind;
            s.PiecesLeft = pieces;
            s.all = pieces;
            s.fullSize = size;
            s.dice = new System.Random(kind.GetHashCode() ^ pieces);
            var mesh = WoodFireRig.StoneShape();
            var shape = mesh ? new GameObject("shape") : GameObject.CreatePrimitive(PrimitiveType.Cube);
            shape.transform.SetParent(go.transform, false);
            if (mesh)
            {
                var b = mesh.bounds;
                shape.transform.localScale = new Vector3(1f / b.size.x, 1f / b.size.y, 1f / b.size.z);
                // its foot a little under the snow
                shape.transform.localPosition = new Vector3(-b.center.x / b.size.x, 0.4f - b.center.y / b.size.y, -b.center.z / b.size.z);
                shape.AddComponent<MeshFilter>().sharedMesh = mesh;
                shape.AddComponent<MeshRenderer>();
                var c = shape.AddComponent<MeshCollider>();
                c.sharedMesh = mesh;
                c.convex = true;
            }
            s.body = shape.GetComponent<Collider>();
            s.mat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = colour };
            s.mat.SetFloat("_Smoothness", 0.2f);
            shape.GetComponent<Renderer>().sharedMaterial = s.mat;
            go.transform.position = at;
            go.transform.localScale = size;
            go.SetActive(true);
            return s;
        }
        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);
        void OnDestroy()
        {
            if (mat) Destroy(mat);
        }

        /// <summary>The boulder under the crosshair that the axe reaches, and the place on it</summary>
        public static bool Aimed(OneRig one, out HaulSource source, out Vector3 on)
        {
            source = null;
            on = default;
            var eye = one.Valley.Camera ? one.Valley.Camera.Cam : Camera.main;
            if (!eye) return false;
            var chest = one.Valley.Player.transform.position + Vector3.up * 1.1f;
            var ray = new Ray(eye.transform.position, eye.transform.forward);
            float near = 12f;
            foreach (var s in All)
            {
                if (!s.body.Raycast(ray, out var hit, near)) continue;
                if ((s.body.ClosestPoint(chest) - chest).magnitude > s.ReachM) continue;
                near = hit.distance;
                source = s;
                on = hit.point;
            }
            return source;
        }

        /// <summary>One blow of the axe. Every few blows a piece comes off toward him</summary>
        public bool Strike(Vector3 on, WoodFireRig rig, Vector3 him)
        {
            Strikes++;
            // it wears the axe like a blow on wood
            LoopCraft.ExtraStrikes++;
            LoopSound.Play(LoopSound.AxeCut, on);
            if (Strikes % StrikesPerPiece != 0) return true;
            float Size() => 1f + 0.3f * ((float)dice.NextDouble() - 0.5f);
            float cm = PieceCm * Size();
            float len = PieceLenM * Size();
            var back = him - transform.position;
            back.y = 0f;
            back = back.sqrMagnitude > 0.01f ? back.normalized : Vector3.forward;
            // laid out in a fan at its foot, on his side
            var side = Quaternion.Euler(0f, (Given % 5 - 2) * 26f, 0f) * back;
            var foot = body.ClosestPoint(transform.position + side * 5f);
            var at = foot + side * (0.35f + 0.3f * (Given / 5));
            at.y = on.y;
            var along = Vector3.Cross(Vector3.up, side);
            var p = rig.W.MakeOf(Kind, cm, len, 0f, at - along * (len * 0.5f), at + along * (len * 0.5f));
            rig.W.Pieces.Add(p);
            rig.PlaceAt(p, at, along);
            Given++;
            PiecesLeft--;
            LoopSound.Play(LoopSound.LogSplit, on);
            if (PiecesLeft <= 0)
            {
                Destroy(gameObject);
                return true;
            }
            transform.localScale = fullSize * Mathf.Lerp(0.5f, 1f, PiecesLeft / (float)all);
            return true;
        }
    }
}
