using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground
{
    /// <summary>CLIFF-PG-1: the cliff wall in the climbing playground, on flat ground past the short lanes. U goes to the foot of way A, U again to way B.</summary>
    public sealed class PlaygroundCliff : MonoBehaviour
    {
        // the middle of row 1's front; he comes from the south and faces +Z
        public const float X = 200f, Z = 170f, SnowM = 0.1f;
        /// <summary>The part of the bench's ground that is the wall's: flat snow in front, the hill behind</summary>
        public static readonly Rect Land = Rect.MinMaxRect(X - 125f, Z - 125f, X + 125f, Z + 115f);

        public static bool GroundAt(float x, float z, out float g)
        {
            g = 0f;
            if (!Land.Contains(new Vector2(x, z))) return false;
            g = CliffGround.Height(x - X, z - Z);
            return true;
        }

        public PlaygroundHost Host { get; private set; }
        public CliffWall Wall { get; private set; }
        int went;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            var h = FindAnyObjectByType<PlaygroundHost>();
            if (h && !h.GetComponent<PlaygroundCliff>()) h.gameObject.AddComponent<PlaygroundCliff>().Host = h;
        }

        public static Vector3 Foot(CliffGround.Hand h, float before) => new Vector3(X + h.U, SnowM, Z - before);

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
                Wall = CliffWall.Build(transform, new Vector3(X, SnowM, Z), 0f, kit, Host.Settings.groundMaterial, (x, z) => data.SurfaceHeight(x, z));
            }
            var kb = Keyboard.current;
            if (kb == null || !Host.Input.enabled || !kb.uKey.wasPressedThisFrame) return;
            if (Host.Mix && Host.Mix.Climbing) return;
            var hand = CliffGround.Hands[went++ % CliffGround.Hands.Count];
            Host.GoTo(Foot(hand, 14f));
        }
    }
}
