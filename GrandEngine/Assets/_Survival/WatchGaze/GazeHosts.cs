using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.One;
using UnityEngine;

namespace GE.Survival.WatchGaze
{
    // What the gaze needs of the scene it is in. It knows no crash, no siege and no body.
    public interface IGazeHost
    {
        bool Ready { get; }
        Vector3 Eye { get; }
        Transform Him { get; }                    // his feet
        float Surface(float x, float z);          // the ground he can stand on (the snow's top)
        Vector3 WanderAt { get; }                 // where the slow search lands now
        bool DrawsWide { get; }                   // the host draws the wide search light itself (the crash world's approved ribbon)
        float WideWidthM { get; }                 // that light's width, m (0: the gaze's own setting)
        void Wide(Vector3? land);                 // the wide light goes here; null = the host's own slow search
        void Pale(float share);                   // the wide light keeps this share of its strength (blind); 1 = as approved
        bool FarBlocked(Vector3 eye, Vector3 at); // land too far for colliders stands between
    }

    // SEARCHER-1: a host whose eye flies (the searcher). Its light goes along the ground at a speed instead of by the eye's turn, it draws its own light in every state,
    // and it may take no call (it is shot down). The hosts below are not one, so for them nothing in the gaze is changed.
    public interface IGazeMover
    {
        bool Takes { get; }                       // false: no call is taken
        float MoveMs { get; }                     // its light goes to a called place at this speed, m a second
        float FallX { get; }                      // wanted falls at this share of the gaze's own pace while he is not seen (0 = hiding alone does not free him)
        void Light(Vector3 land, float widthM, bool small, bool locked); // drawn by the host, every frame
    }

    // The crash world: the Watcher's body and eye are CrashWatchRig's; it hands the eye over and its ribbon runs where the gaze looks
    public sealed class CrashGazeHost : IGazeHost
    {
        readonly CrashWatchRig cw; readonly OneRig one;
        public CrashGazeHost(CrashWatchRig c, OneRig o) { cw = c; one = o; }
        public bool Ready => cw && cw.Built && cw.S && cw.S.beamOn && one && one.Ready && one.Valley.Player && cw.SwingDir != Vector3.zero;
        public Vector3 Eye => cw.EyeAt;
        public Transform Him => one.Valley.Player.transform;
        public float Surface(float x, float z) => cw.GroundY(x, z);
        public Vector3 WanderAt => cw.SwingLandAt;
        public bool DrawsWide => true;
        public float WideWidthM => cw.S.beamEndWidthM;
        public void Wide(Vector3? land) { if (cw) cw.GazeAim = land; }
        public void Pale(float share) { if (cw) cw.GazeShare = share; }
        public bool FarBlocked(Vector3 eye, Vector3 at) => !cw.Sight(eye, at, out _);
    }

    // A field with no Watcher (the siege): a bare eye point high up and far off, no body; the scene's own ground
    public sealed class FieldGazeHost : IGazeHost
    {
        readonly OneRig one; readonly WatchGazeSettings S;
        public FieldGazeHost(OneRig o, WatchGazeSettings s) { one = o; S = s; }
        public bool Ready => one && one.Ready && one.Valley.Player && one.Valley.Ground != null;
        Vector3 Mid => one.Valley.StartPoint;
        public Vector3 Eye => Mid + Quaternion.Euler(0f, S.fieldEyeYawDeg, 0f) * Vector3.forward * S.fieldEyeAwayM + Vector3.up * S.fieldEyeUpM;
        public Transform Him => one.Valley.Player.transform;
        public float Surface(float x, float z) => one.Valley.Ground.SurfaceHeight(x, z);
        public Vector3 WanderAt { get { var to = Mid - Eye; to.y = 0f; var p = Eye + Quaternion.Euler(0f, S.fieldSweepDeg * Mathf.Sin(Time.time / Mathf.Max(1f, S.fieldSweepS) * Mathf.PI * 2f), 0f) * to; p.y = Surface(p.x, p.z); return p; } }
        public bool DrawsWide => false;
        public float WideWidthM => 0f;
        public void Wide(Vector3? land) { }
        public void Pale(float share) { }
        public bool FarBlocked(Vector3 eye, Vector3 at) => false;
    }
}
