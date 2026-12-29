using UnityEngine;

namespace GE.Survival.Loop
{
    // HAUL-WEIGHT-1: the camera while a rope or a dragged log is in his hand. Two switches must be on: the haul rule and haul.camera,
    // which is off until the director has judged it. Off, nothing is written to the camera.
    // The distance brings the load into the picture; the small lift and look down only keep the camera over the snow behind him on a slope.
    public sealed partial class LoopHaul
    {
        float watchK;
        GE.Survival.Core.FollowCamera watched;
        /// <summary>How far the camera is in its hauling place, 0 to 1</summary>
        public float WatchK => watchK;

        void Watch()
        {
            var cam = one.Valley.Camera;
            bool want = On && Rules.camera && (Roped || rig.Dragged != null);
            if (!cam || (!want && watchK <= 0f)) return;
            watched = cam;
            watchK = Mathf.MoveTowards(watchK, want ? 1f : 0f, Time.deltaTime / Mathf.Max(0.05f, Rules.cameraS));
            float k = Mathf.SmoothStep(0f, 1f, watchK);
            cam.HaulBack = Rules.cameraBack * k;
            cam.HaulUp = Rules.cameraUp * k;
            cam.HaulDown = Rules.cameraDown * k;
        }
        void WatchOff()
        {
            watchK = 0f;
            if (!watched) return;
            watched.HaulBack = 0f;
            watched.HaulUp = 0f;
            watched.HaulDown = 0f;
        }
    }
}
