using UnityEngine;

namespace GrandEngine.Raider4Bench
{
    // RAID-1: the Blender custom property "tip" of a lower leg (its ground point in Blender local axes), kept by the import.
    public class Raider4Tip : MonoBehaviour
    {
        public bool found;
        public Vector3 raw;   // as Blender wrote it (local X out, Y hinge, Z up)
        public Vector3 tip => raw;
    }
}
