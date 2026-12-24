using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground
{
    /// <summary>CLIFF-PG-1: the cliff wall in the climbing playground, on flat ground past the short lanes. U goes to the foot of way A, then of way B, then to the wall that bends.</summary>
    public sealed class PlaygroundCliff : MonoBehaviour
    {
        // the middle of row 1's front; he comes from the south and faces +Z
        public const float X = 200f, Z = 170f, SnowM = 0.1f;
        /// <summary>The part of the bench's ground that is the wall's: flat snow in front, the hill behind</summary>
        public static readonly Rect Land = Rect.MinMaxRect(X - 125f, Z - 125f, X + 125f, Z + 115f);

        /// <summary>The wall of 15 degree turns: he comes from the west and faces +X</summary>
        public const float BendX = 372f, BendZ = 175f, BendYaw = 90f;
        public static readonly Rect BendLand = Rect.MinMaxRect(328f, 50f, 436f, 300f);

        public static bool GroundAt(float x, float z, out float g)
        {
            g = 0f;
            var p = new Vector2(x, z);
            if (Land.Contains(p))
            {
                g = CliffGround.Main.Height(x - X, z - Z);
                return true;
            }
            if (!BendLand.Contains(p)) return PlaygroundCrag.GroundAt(x, z, out g);
            var l = Quaternion.Euler(0f, -BendYaw, 0f) * new Vector3(x - BendX, 0f, z - BendZ);
            g = CliffGround.Bend.Height(l.x, l.z);
            return true;
        }

        public PlaygroundHost Host { get; private set; }
        public CliffWall Wall { get; private set; }
        public CliffWall Bend { get; private set; }
        int went;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            var h = FindAnyObjectByType<PlaygroundHost>();
            if (h && !h.GetComponent<PlaygroundCliff>()) h.gameObject.AddComponent<PlaygroundCliff>().Host = h;
        }

        public static Vector3 Foot(CliffLine.Hand h, float before) => new Vector3(X + h.U, SnowM, Z - before);

        void Update()
        {
            if (!Host || !Host.Ready) return;
            if (!Wall)
            {
                var kit = Resources.Load<CliffKit>("CliffKit");
                if (!kit)
                {
                    Debug.LogError("CLIFF-PG-1: no CliffKit asset");
                    enabled = false;
                    return;
                }
                var data = Host.Course.Data;
                Wall = CliffWall.Build(CliffGround.Main, transform, new Vector3(X, SnowM, Z), 0f, kit, Host.Settings.groundMaterial, (x, z) => data.SurfaceHeight(x, z));
                Bend = CliffWall.Build(CliffGround.Bend, transform, new Vector3(BendX, SnowM, BendZ), BendYaw, kit, Host.Settings.groundMaterial, (x, z) => data.SurfaceHeight(x, z));
            }
            var kb = Keyboard.current;
            if (kb == null || !Host.Input.enabled || !kb.uKey.wasPressedThisFrame) return;
            if (Host.Mix && Host.Mix.Climbing) return;
            int to = went++ % 5;
            // the crag first: the closed wall behind it was rejected
            if (to < 2)
            {
                Host.GoTo(PlaygroundCrag.World(to == 0 ? PlaygroundCrag.Whole : PlaygroundCrag.Lumps, 1.8f, 0f, -18f));
                return;
            }
            to -= 2;
            Host.GoTo(to < 2 ? Foot(CliffGround.Main.Hands[to], 14f) : new Vector3(BendX - 25f, SnowM, BendZ));
        }
    }
}
