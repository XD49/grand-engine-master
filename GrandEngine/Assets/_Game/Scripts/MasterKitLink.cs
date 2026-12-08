using UnityEngine;

namespace GrandEngine
{
    // CHAR-2: Resources/Master/MasterKitLink.asset points at Art/Master/MasterKit.asset, so the player (made in code) can load the kit
    // without moving CHAR-1's files.
    public class MasterKitLink : ScriptableObject
    {
        public GrandEngine.MasterBody.MasterKit kit;
        public static GrandEngine.MasterBody.MasterKit Load() { var l = Resources.Load<MasterKitLink>("Master/MasterKitLink"); return l ? l.kit : null; }
    }
}
