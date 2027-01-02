using System;
using UnityEngine;

namespace GE.Survival.Core
{
    // FIRE-LIGHT-FIX-1: the night look (Look/Forest) draws lit air at every point lamp, and knows lamps only. Whoever owns a lamp may say here
    // where its lit air is drawn and how soft (soft m: 0 = a hot point at the lamp, as before; more = the same haze without the point). Nobody listens: lit air at every lamp, as before. The lamp itself is never touched
    public static class LampAir
    {
        public delegate void Call(Light lamp, ref Vector3 at, ref float soft);
        public static Call Own;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { Own = null; }
    }
}
