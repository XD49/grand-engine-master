using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.Rig
{
    // ONE-1 sha 2: the one settings asset of the player. Every scene that has a player builds him from this asset through PlayerRig.
    // The walk and the camera are held here by value (taken once from Settings/ValleySettings.asset, the numbers the Playground had);
    // the move rules, the body with its climbs and the free climb are the assets that existed, named here.
    public sealed class PlayerRigSettings : ScriptableObject
    {
        public const string ResourceName = "PlayerRigSettings";
        public static PlayerRigSettings Load() => Resources.Load<PlayerRigSettings>(ResourceName);

        [Header("Walk and camera (by value: this asset is their one place)")]
        public WalkerSettings walker = new WalkerSettings();
        public CameraSettings camera = new CameraSettings();
        [Tooltip("The camera against the world (CAM-CLIP)")] public CamClip camClip = new CamClip();

        [Header("The assets the player is made of")]
        [Tooltip("The move rules (stamina, slopes, snow). The scene's MoveRig must use this same asset")] public MoveSettings move;
        [Tooltip("The body (the Mixamo set) and its climbs")] public MixSettings mix;
        [Tooltip("HEADLAMP-1: the head light's model. Its middle is the strap's middle, +Z ahead, +Y up; a child named lens is where the light comes from. Empty = the grey stand-in built by code")] public GameObject headLamp;
        [Tooltip("The free climb (gear, slopes from 42 degrees)")] public FreeClimbSettings freeClimb;

        [Header("Stand-ins")]
        [Tooltip("The capsule that stands in when the body is missing (hidden when the body is there)")] public Material bodyMaterial;
        [Tooltip("The colour of the rifle's stand-in")] public Color rifleProxy = new Color(0.2f, 0.2f, 0.21f);
    }
}
