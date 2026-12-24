using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // CLOTHES-CRAFT-1 (Coder 4, agreed with Coder 6): what the craft he is on asks for, as plain values for any HUD to draw. Written by
    // CrashWatch.ClothesTeach each frame; nothing here draws and nothing here decides a rule. Item ids are the inventory's own.
    public static class CraftAsk
    {
        public struct Need { public string Id; public int Have, Want; public bool Met => Have >= Want; }
        public static bool Open;                                   // a craft is under way: he holds some of what it takes and it is not made yet
        public static bool Done;                                   // made
        public static string Makes = "";                           // what comes out, an id ("clothes")
        public static readonly List<Need> Needs = new List<Need>(); // carried things: the coat, the cloth
        public static bool Bench, BenchBuilt; public static Vector3 BenchAt; // the bench (its ghost or built) stands there
        public static Need Wood;                                   // what the bench ghost still takes ("deadwood" or "stick")
        public static bool Next; public static Vector3 NextAt;     // where the next step is in the world
        public static float ChangedAt = -99f, LookedAt = -99f;     // Time.time a number last changed / he last looked at a thing of this craft
        // the act the thing under his aim offers: the key, the word, how far a hold is (0 to 1), the thing's place
        public static bool Verb; public static string Key = "", Word = ""; public static float Hold; public static Vector3 VerbAt;
        public static bool Ready { get { if (!Open || Needs.Count == 0) return false; foreach (var n in Needs) if (!n.Met) return false; return true; } }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset() { Open = Done = Bench = BenchBuilt = Next = Verb = false; Makes = Key = Word = ""; Needs.Clear(); Wood = default; Hold = 0f; ChangedAt = LookedAt = -99f; BenchAt = NextAt = VerbAt = Vector3.zero; }
    }
}
