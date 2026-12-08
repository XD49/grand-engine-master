using UnityEngine;

namespace GrandEngine.MasterBody
{
    // the files the body is made from (Art/Master/MasterKit.asset)
    public class MasterKit : ScriptableObject
    {
        public GameObject model;
        public AnimationClip idle, walk, run, fire, hit, fall, dig, chop, lift;
    }
}
