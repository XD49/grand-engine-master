using GE.Survival.Fire;
using GE.Survival.Snow;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // FLAME-4: a GPU test for PC1 (menu GE > Survival > Fire > Crowd 25). In Play, 24 more views of the first fire with wood on it,
    // in a 5 x 5 grid 5 m apart starting 4 m in front of the camera, each shown every frame exactly as the rig shows a fire.
    // Not in the game: made only by the menu; removed with the second menu item.
    public sealed class FireCrowd : MonoBehaviour
    {
        FireView[] views; FireRig rig; SnowRig snow; Vector3 origin, ahead, right;

        public static FireCrowd Make()
        {
            var go = new GameObject("FireCrowd (GPU test)"); return go.AddComponent<FireCrowd>();
        }

        void Start()
        {
            rig = FindAnyObjectByType<FireRig>(); snow = FindAnyObjectByType<SnowRig>();
            var cam = Camera.main; var fwd = cam ? Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized : Vector3.forward;
            if (fwd.sqrMagnitude < 0.5f) fwd = Vector3.forward;
            origin = (cam ? cam.transform.position : Vector3.zero) + fwd * 4f; ahead = fwd; right = Vector3.Cross(Vector3.up, fwd);
            views = new FireView[24];
            for (int i = 0; i < 24; i++) views[i] = FireView.Make(transform, rig ? rig.Settings : null, "crowd" + i);
            Debug.Log("FIRECROWD: 24 copies of the first fire with wood; FullNear " + FireView.FullNear + ", LightNear " + FireView.LightNear);
        }

        void LateUpdate()
        {
            if (!rig || views == null) return;
            FireRig.WorldFire f = null; foreach (var x in rig.Fires) if (x.B.Pieces.Count > 0) { f = x; break; }
            if (f == null) return;
            float wet = 0f, kg = f.B.WoodKg; foreach (var p in f.B.Pieces) wet += p.Wet * p.Kg; wet = kg > 0f ? wet / kg : 0f;
            var toward = snow ? snow.WindToward : Vector2.right;
            for (int i = 0; i < views.Length; i++)
            {
                int n = i + 1; var at = origin + right * ((n % 5) - 2) * 5f + ahead * (n / 5) * 5f;
                at.y = rig.FirePos(f).y;
                views[i].Source = f.B;
                views[i].Show(f.B.Looks(rig.B), f.B.Kw, f.B.Pieces.Count, wet, kg, at, toward, f.B.WindAtFire, Time.deltaTime, f.B.LitCount, f.B.Fading, f.B.WaterKg);
            }
        }
    }
}
