using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // CLIMB-SPEED-1, the way out. Unity's controller can hold him still on uneven rock although nothing is in his way: its own push out of
    // things ("overlap recovery") gives back every step. When he asks to walk and goes nowhere, the same step is made once more without that push.
    // Only that: it may free him, never let him into anything. OFF unless the settings' wayOut is set (or env GE_WAYOUT=on, for the tests).
    public sealed partial class Walker
    {
        /// <summary>For the tests: on whatever the settings say</summary>
        public static bool WayOutForced = System.Environment.GetEnvironmentVariable("GE_WAYOUT") == "on";
        public bool WayOutOn => WayOutForced || (Settings != null && Settings.wayOut);
        /// <summary>How long he asks to walk and goes nowhere before it is tried, s</summary>
        public const float WayOutAfter = 0.1f;
        /// <summary>He may never lie deeper in a thing after it than this, m, unless he lay deeper before</summary>
        public const float WayOutDeep = 0.005f;
        /// <summary>A step that makes less of its way than this share is no step</summary>
        const float WayOutShare = 0.1f;

        /// <summary>One time that it freed him: from the first frame until he walks by himself again</summary>
        public sealed class WayOutTime
        {
            public Vector3 From;
            public Vector3 To;
            public Vector3 Asked;
            public int Frames;
            public string Touched;
        }
        /// <summary>Every time it freed him, the newest last (the oldest go after 200)</summary>
        public readonly List<WayOutTime> WayOuts = new List<WayOutTime>();
        /// <summary>Frames that it moved him, and frames that it tried and put him back (a real wall)</summary>
        public int WayOutFrames { get; private set; }
        public int WayOutRefused { get; private set; }
        float stuckT;
        bool wayOutLive;
        static readonly Collider[] wayCols = new Collider[32];

        /// <summary>Called after the walk's own step. from: where he was before it; step: what it asked</summary>
        void TryWayOut(Vector3 from, Vector3 step, bool may)
        {
            var ask = new Vector3(step.x, 0f, step.z);
            float want = ask.magnitude;
            if (!may || want < 1e-4f)
            {
                stuckT = 0f;
                EndWayOut();
                return;
            }
            var dir = ask / want;
            if (Went(from, dir) > WayOutShare * want)
            {
                stuckT = 0f;
                EndWayOut();
                return;
            }
            stuckT += Time.deltaTime;
            if (stuckT < WayOutAfter) return;
            var c = Controller;
            var stay = transform.position;
            float deep = Deep(stay, out _);
            string touched = wayOutLive ? "" : Touches(stay);
            c.enableOverlapRecovery = false;
            c.Move(step);
            c.enableOverlapRecovery = true;
            float now = Deep(transform.position, out _);
            if (Went(stay, dir) <= WayOutShare * want || (now > WayOutDeep && now > deep))
            {
                // the way is really shut: back to where the walk left him
                transform.position = stay;
                Physics.SyncTransforms();
                WayOutRefused++;
                EndWayOut();
                return;
            }
            WayOutFrames++;
            if (!wayOutLive)
            {
                wayOutLive = true;
                if (WayOuts.Count >= 200) WayOuts.RemoveAt(0);
                WayOuts.Add(new WayOutTime { From = stay, Asked = dir, Touched = touched });
            }
            var t = WayOuts[WayOuts.Count - 1];
            t.To = transform.position;
            t.Frames++;
        }
        float Went(Vector3 from, Vector3 dir) => Vector3.Dot(transform.position - from, dir);
        void EndWayOut()
        {
            if (!wayOutLive) return;
            wayOutLive = false;
            var t = WayOuts[WayOuts.Count - 1];
            Debug.Log($"WAYOUT he was held at {t.From:0.00}, asked to go {Mathf.Atan2(t.Asked.x, t.Asked.z) * Mathf.Rad2Deg:0} deg, freed to {t.To:0.00} in {t.Frames} frames; touched: {t.Touched}");
        }

        // what is solid to him here
        int Solids(Vector3 at, float more)
        {
            var c = Controller;
            float r = c.radius + more;
            int n = Physics.OverlapCapsuleNonAlloc(at + Vector3.up * c.radius, at + Vector3.up * (c.height - c.radius), r, wayCols, ~0, QueryTriggerInteraction.Ignore);
            int k = 0;
            for (int i = 0; i < n; i++)
            {
                var o = wayCols[i];
                if (o == c || o.transform.IsChildOf(transform)) continue;
                if (Physics.GetIgnoreCollision(o, c) || Physics.GetIgnoreLayerCollision(o.gameObject.layer, gameObject.layer)) continue;
                wayCols[k++] = o;
            }
            return k;
        }
        /// <summary>How deep his body would lie in something solid there, m, and in what</summary>
        public float Deep(Vector3 at, out string name)
        {
            var c = Controller;
            float most = 0f;
            name = "nothing";
            int n = Solids(at, 0f);
            for (int i = 0; i < n; i++)
            {
                var o = wayCols[i];
                if (!Physics.ComputePenetration(c, at, transform.rotation, o, o.transform.position, o.transform.rotation, out _, out float far)) continue;
                if (far <= most) continue;
                most = far;
                name = o.name;
            }
            return most;
        }
        /// <summary>The solid things at his skin there</summary>
        public string Touches(Vector3 at)
        {
            int n = Solids(at, Controller.skinWidth + 0.01f);
            var s = "";
            for (int i = 0; i < n; i++) s += (i > 0 ? ", " : "") + wayCols[i].name;
            return n > 0 ? s : "nothing";
        }
    }
}
