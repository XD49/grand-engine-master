using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    // THE GROUND SHAKES UNDER IT (the director 2 Jan: "I think camera shake really help"). The staff planting, each blow of the hammer, each footfall:
    // felt by each player in their own camera, less with the distance from it. The gun's own jolt sleeps while the gun is put away, so this one turns the
    // camera itself, after everything else has set it. Only this player's view: nothing here is the world's state.
    [DefaultExecutionOrder(29002)]
    public sealed class ShepherdShake : MonoBehaviour
    {
        float k, t; public float Now { get; private set; } public float Most; // read-outs
        /// <summary>Whose camera: the player this PC plays. A player of another PC has no view here and is shaken there</summary>
        public int Player => Players.LocalId;
        static Camera Eyes(PlayerHandle p) => p && p.View != null && p.View.Cam ? p.View.Cam.Cam : null;
        /// <summary>strength 0..1 right beside it</summary>
        public void Hit(Vector3 place, float strength)
        {
            var c = Eyes(Players.ById(Player)); if (!c) return; float s = ShakeRule.At(strength, Vector3.Distance(c.transform.position, place), ShepherdNumbers.Now.shakeReachM); if (s <= Now) return; k = s; t = 0f;
        }
        void LateUpdate()
        {
            var n = ShepherdNumbers.Now; t += Time.deltaTime; float u = Mathf.Clamp01(1f - t / Mathf.Max(0.05f, n.shakeS)); Now = k * u * u; Most = Mathf.Max(Most, Now); if (Now < 0.002f) return; var c = Eyes(Players.ById(Player)); if (!c) return;
            float a = n.shakeDeg * Now; c.transform.rotation *= Quaternion.Euler(Mathf.Cos(t * 38f) * a, Mathf.Sin(t * 29f) * a * 0.45f, Mathf.Sin(t * 33f + 1f) * a * 0.6f); // it begins with a knock down, then trembles out
        }
    }
}
