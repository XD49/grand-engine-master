using UnityEngine;

namespace GE.Survival.Loop.IcePlay
{
    // ENV-1: every number of the ice (SYS-ENV-1 sections 3, 4 and 7a). All are start values. Play works on a copy; Save writes the asset.
    public sealed class IceSettings : ScriptableObject
    {
        [Header("the ice")]
        [Tooltip("Kilos it holds = this x thickness x thickness (cm)")] public float strength = 3.5f;
        [Tooltip("Pond ice: at the edge / in the middle, cm; river ice, cm")] public float edgeCm = 6f, middleCm = 30f, riverCm = 15f;
        [Tooltip("The edge stays this thin for this far from the shore, m; then it thickens over this far, m")] public float edgeBandM = 4f, edgeRampM = 7f;
        [Tooltip("Everything on a round patch this wide adds up, m. Systems' page says 2 (14 machines do not fit on it); 6 was agreed, but measured 12-23 twenty walking machines never put more than 13 on 6 m (99%, 0 breaks of 8); on 8 m it broke 8 of 8")] public float patchM = 8f;
        [Tooltip("It creaks from this share of what it holds; over 1 it cracks")] public float creakFrom = 0.9f;
        [Tooltip("From the crack to the break, s")] public float breakS = 1.2f;
        [Header("who weighs what on the ice, kg")]
        public float emptyKg = 80f, fullPackKg = 100f, machineKg = 60f, breakerKg = 2000f, sledKg = 120f, crawlerKg = 4000f;
        [Tooltip("How full his pack counts for the ice, of 500 (the pack itself has no weight in the game yet)")] public float packFill;
        [Tooltip("A landing counts this many times his weight")] public float landX = 2f;
        [Header("opening it")]
        [Tooltip("An axe or shovel hit opens a hole this wide, m across")] public float axeHoleM = 1.4f;
        [Tooltip("A blast opens the ice out to this share of its radius")] public float blastShare = 0.8f;
        [Header("freezing over again (at night only)")]
        [Tooltip("Off: a hole stays open")] public bool holesFreeze = true;
        [Tooltip("After one night a hole carries this much ice, cm (5 = the least he can stand on)")] public float skinCm = 5f;
        [Tooltip("After this many nights the ice is as thick as it was")] public float fullNights = 3f;
        [Header("fire on ice")]
        [Tooltip("Off: a fire does not touch the ice")] public bool fireThins = true;
        [Tooltip("A steady camp fire, kW: it thins the ice by cmPerMin; a bigger one faster in proportion, at most bigX")] public float campKw = 25f, cmPerMin = 1f, bigX = 3f;
        [Tooltip("Faster than real play, for a look at it (1 = as designed)")] public float fireSpeed = 1f;
        [Header("water")]
        [Tooltip("How much colder it feels when soaked, deg C (the game's own number, live)")] public float wetChillC = 15f;
    }
}
