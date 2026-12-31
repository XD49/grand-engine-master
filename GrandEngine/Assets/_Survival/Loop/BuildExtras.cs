using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Loop
{
    // A piece the build mode offers after its own, without knowing what it is.
    // The builder does the menu, the aim, the turn, the ghost and the two mouse buttons, and says Placed after a set that worked.
    // The owner does the rest: may it stand, what it costs, its body, its save, and clearing on a restart.
    // An extra is in BuildExtras.All only while its own switch is on; that is how it is not offered at all.
    // This one aims by its own rule (a hearth goes round the fire he looks at)
    public interface IBuildExtra
    {
        /// <summary>Its row in pieces.csv</summary>
        string Id { get; }
        string Name { get; }
        string Cost { get; }
        /// <summary>It can be set where he aims; else why not</summary>
        bool Ok(out string why);
        /// <summary>Set it where he aims and take what it costs. why: empty when it was set</summary>
        void Set(out string why);
        /// <summary>The right mouse: true when one of these was under the crosshair. why: empty when it was taken back</summary>
        bool Back(out string why);
    }

    // One that stands where the builder aims (a bench, a box). For these the builder asks the three below, not Ok, Set and Back
    public interface IBuildExtraAt : IBuildExtra
    {
        /// <summary>Its box for the ghost, m: wide, high, deep</summary>
        Vector3 Size { get; }
        /// <summary>foot: the middle of its underside, world. yaw: degrees</summary>
        bool OkAt(Vector3 foot, float yaw, out string why);
        /// <summary>Set it there and take what it costs. why: empty when it was set</summary>
        void SetAt(Vector3 foot, float yaw, out string why);
        /// <summary>The right mouse: true when what he aims at is one of these. why: empty when it was taken back</summary>
        bool BackAt(Collider aimed, out string why);
    }

    public static class BuildExtras
    {
        public static readonly List<IBuildExtra> All = new List<IBuildExtra>();

        /// <summary>One stands: its id, foot and yaw. After a set, and for each one after a load</summary>
        public static event Action<string, Vector3, float> Placed;
        /// <summary>One is gone: its id and foot. Taken down, broken or cleared</summary>
        public static event Action<string, Vector3> Gone;

        /// <summary>The builder after a set that worked; the owner for each one after a load</summary>
        public static void SayPlaced(string id, Vector3 at, float yaw) => Placed?.Invoke(id, at, yaw);

        /// <summary>The owner, when one is taken down, broken or cleared</summary>
        public static void SayGone(string id, Vector3 at) => Gone?.Invoke(id, at);

        // Play may start without a fresh load of the code: nothing of the last play may stay. Listen from Awake or later
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Fresh()
        {
            All.Clear();
            Placed = null;
            Gone = null;
        }
    }
}
