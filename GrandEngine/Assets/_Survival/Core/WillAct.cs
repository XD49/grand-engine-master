using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // LOOK-AT-1: which ONE thing a key will act on right now. Whoever answers the key says so, every frame, from the same line that acts:
    //   Say: "my next press acts on this" (a refusal is an answer too), only in a frame in which a press would really be this part's
    //   Did: "the press has acted on this"
    // Who gets F stays FKey's rule: while FKey.CoreOwns only the core says a thing, while FKey.Owned only the part that called Own().
    // What: always an object of a class (a number or a struct would make garbage every frame). Read Said in LateUpdate or later.
    // For F the one who picks is FPick, and the outline draws its winner. New code registers there and does not Say here: only the parts that
    // still read the key by themselves do (Core/Tests/f_readers.txt). The axe says here. The check compares what was picked with what was done.
    // With look.aim_outline off nothing is kept.
    public static class WillAct
    {
        public enum Key { F, Axe }

        public readonly struct Thing
        {
            public readonly Key On;
            public readonly Object By;
            public readonly object What;
            /// <summary>What is drawn: all the meshes under this; null for a piece of wood, which is given by its ends and radius</summary>
            public readonly Transform Root;
            public readonly Vector3 A, B;
            public readonly float R;

            public Thing(Key on, Object by, object what, Transform root, Vector3 a, Vector3 b, float r)
            {
                On = on;
                By = by;
                What = what;
                Root = root;
                A = a;
                B = b;
                R = r;
            }
        }

        /// <summary>look.aim_outline</summary>
        public static bool SwitchOn;
        /// <summary>The check listens here: the key, who, on what</summary>
        public static System.Action<Key, Object, object> OnDid;
        static readonly List<Thing> said = new List<Thing>();
        static int frame = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            said.Clear();
            frame = -1;
            OnDid = null;
        }

        /// <summary>All that was said this frame. More than one for the same key is a fault: two parts would answer one press</summary>
        public static List<Thing> Said
        {
            get
            {
                if (frame != Time.frameCount)
                {
                    said.Clear();
                    frame = Time.frameCount;
                }
                return said;
            }
        }

        // AIM-OUTLINE-2 (the Lead 1 Jan): F is not said here any more: what F is for is FPick's offers alone (Register)
        public static void Say(Key on, Object by, object what, Transform root)
        {
            if (SwitchOn && root && on != Key.F) Said.Add(new Thing(on, by, what, root, default, default, 0f));
        }

        public static void Say(Key on, Object by, object what, Vector3 a, Vector3 b, float r)
        {
            if (SwitchOn && on != Key.F) Said.Add(new Thing(on, by, what, null, a, b, r));
        }

        public static void Did(Key on, Object by, object what)
        {
            if (!SwitchOn) return;
            if (on == Key.F) FPick.Acted(by, what);
            OnDid?.Invoke(on, by, what);
        }
    }
}
