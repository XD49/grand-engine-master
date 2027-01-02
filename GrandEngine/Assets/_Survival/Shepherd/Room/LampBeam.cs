using GE.Survival.Core;
using GE.Survival.Terrain;
using GE.Survival.WatchBeam;
using UnityEngine;

namespace GE.Survival.Shepherd.Room
{
    // THE LIGHT FROM ITS LAMP (the director 2 Jan: "I also want same as watcher / searcher light cone effect too. From the lamp"): the Watcher's own light, asked for as the searcher asks for it (a cone from a lamp close by). No second cone is written.
    // It goes the way the lamp really looks, so a round in the lamp shakes it. That rig holds ONE light: a searcher at the same time would take it (the Lead's file).
    public sealed class LampBeam : MonoBehaviour
    {
        public ShepherdDriver Fight; public TerrainOne T; float foundT = -99f; int was = -1; bool mine; float air0;
        /// <summary>A check's: is it lit, from where, to where</summary>
        public bool Lit { get; private set; } public Vector3 Eye { get; private set; } public Vector3 Lands { get; private set; } public float Strength => WatchBeamRig.I ? WatchBeamRig.I.Strength : 0f;
        void Update()
        {
            var n = ShepherdNumbers.Now; var s = Fight ? Fight.Squad : null; Lit = s != null && WatchBeamRig.I && n.lampConeOn > 0.5f && s.State != ShepherdState.Dead && !s.LampBroken && Strong(s, n) > 0.01f; if (!Lit) { Out(); return; }
            WatchBeamRig.I.S.blocker = false; if (s.LampOn != was) { if (s.LampOn >= 0 && was < 0) foundT = Time.time; was = s.LampOn; }
            Eye = Fight.Crane.Swing.Lens; var w = Fight.Crane.Swing.Looks; Lands = Ground(Eye, w, n.lampConeM); if (!mine) air0 = WatchBeamRig.I.S.airDay; mine = true; WatchBeamRig.I.S.airDay = n.lampConeAir; /* the rig's own copy; given back when it goes out */ WatchBeamRig.Near = true;
            WatchBeamRig.Set(Eye, Lands, 2f * Mathf.Tan(n.lampConeDeg * 0.5f * Mathf.Deg2Rad) * Mathf.Max(1f, (Lands - Eye).magnitude), WatchBeamRig.I.S.white, Strong(s, n), true, Time.time - foundT < n.lampConeDimS);
        }
        static float Strong(PatrolSquad s, ShepherdNumbers n) => n.lampConeLight * Mathf.Lerp(n.lampConeWalk, 1f, s.LampUp);
        // where its look meets the land; over the land all the way: the land under the end of its reach
        Vector3 Ground(Vector3 eye, Vector3 way, float most)
        {
            float a = 0f; for (float m = 0.5f; m <= most; m += 0.5f) { var p = eye + way * m; if (p.y > T.Ground.SurfaceHeight(p.x, p.z)) { a = m; continue; } float b = m; for (int i = 0; i < 6; i++) { float c = (a + b) * 0.5f; p = eye + way * c; if (p.y > T.Ground.SurfaceHeight(p.x, p.z)) a = c; else b = c; } break; }
            var e = eye + way * Mathf.Max(a, 0.5f); e.y = T.Ground.SurfaceHeight(e.x, e.z); return e;
        }
        void Out() { was = -1; if (!mine) return; mine = false; if (WatchBeamRig.I) WatchBeamRig.I.S.airDay = air0; WatchBeamRig.Release(); WatchBeamRig.Near = false; } void OnDestroy() => Out();
    }
}
