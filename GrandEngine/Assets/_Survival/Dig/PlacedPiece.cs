using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Dig
{
    // A placed building piece: one box (with a collider you can stand on or hide behind) and posts that reach down to the hard
    // ground. When the ground under it is dug or raised, the posts are refitted (real height, never a fixed y).
    public sealed class PlacedPiece : MonoBehaviour
    {
        public PiecePose Pose;
        public Transform Box { get; private set; }
        Transform[] posts = new Transform[0];
        public float[] PostLengths { get; private set; } = new float[0];
        public bool Dirty;

        public static PlacedPiece Make(Transform parent, PiecePose pose, Material mat, float postRadius, bool collider, string name)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            var p = go.AddComponent<PlacedPiece>(); p.Pose = pose;
            go.transform.SetPositionAndRotation(pose.Pos, Quaternion.Euler(0f, pose.Yaw, 0f));
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube); box.name = "Box"; box.transform.SetParent(go.transform, false);
            box.transform.localPosition = pose.Shape.BoxCentre; box.transform.localScale = pose.Shape.Size;
            if (!collider) DestroyImmediate(box.GetComponent<Collider>());
            box.GetComponent<Renderer>().sharedMaterial = mat; p.Box = box.transform;
            p.posts = new Transform[pose.Shape.Posts.Length];
            for (int k = 0; k < p.posts.Length; k++)
            {
                var c = GameObject.CreatePrimitive(PrimitiveType.Cylinder); c.name = "Post"; DestroyImmediate(c.GetComponent<Collider>());
                c.transform.SetParent(go.transform, false); c.GetComponent<Renderer>().sharedMaterial = mat;
                c.transform.localScale = new Vector3(postRadius * 2f, 0.01f, postRadius * 2f); p.posts[k] = c.transform;
            }
            return p;
        }

        // move (the ghost) and refit the posts to the ground
        public void SetPose(PiecePose pose, GroundData ground)
        {
            Pose = pose; transform.SetPositionAndRotation(pose.Pos, Quaternion.Euler(0f, pose.Yaw, 0f)); Refit(ground);
        }

        public void Refit(GroundData ground)
        {
            Dirty = false; if (ground == null) return;
            PostLengths = PieceRules.PostLengths(ground, Pose);
            for (int k = 0; k < posts.Length; k++)
            {
                float len = PostLengths[k] + 0.25f; // a little into the ground
                var s = Pose.Shape.Posts[k]; var t = posts[k];
                t.gameObject.SetActive(PostLengths[k] > 0.02f);
                t.localPosition = new Vector3(s.x, Pose.Shape.PostTop - len * 0.5f, s.y);
                var sc = t.localScale; sc.y = len * 0.5f; t.localScale = sc; // the cylinder primitive is 2 m tall
            }
        }

        public void SetMaterial(Material m)
        {
            foreach (var r in GetComponentsInChildren<Renderer>(true)) r.sharedMaterial = m;
        }
    }

    // Adds a short kick to the camera after the follow camera has placed it (runs late, so the offset never accumulates).
    [DefaultExecutionOrder(1000)]
    public sealed class CameraKick : MonoBehaviour
    {
        float amp, time, left; Vector3 dir;
        public void Kick(float amplitude, float duration, Vector3 direction)
        {
            if (amplitude <= 0f) return;
            amp = Mathf.Max(amp * (left / Mathf.Max(0.001f, time)), amplitude); time = left = Mathf.Max(0.01f, duration); dir = direction.normalized;
        }
        void LateUpdate()
        {
            if (left <= 0f) return;
            left -= Time.deltaTime; float k = Mathf.Clamp01(left / time);
            // one quick dip in the swing direction, then a small shake that dies away
            var off = dir * amp * k * k + Random.insideUnitSphere * amp * 0.35f * k;
            transform.position += off;
        }
    }
}
