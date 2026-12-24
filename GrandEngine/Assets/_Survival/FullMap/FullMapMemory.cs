using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GE.Survival.FullMap
{
    /// <summary>What the map must remember and the game does not: where he walked, the sleepers he found, his radar, the fires whose ground is asleep. Saved beside the world's save.</summary>
    public sealed class FullMapMemory
    {
        public const float CellM = 4f;
        public struct Fire { public Vector3 At; public float EdgeM, WarmM; public bool Live; }
        public readonly HashSet<Vector2Int> Walked = new HashSet<Vector2Int>();
        public readonly List<Vector3> Found = new List<Vector3>();
        public readonly List<Fire> Fires = new List<Fire>();
        public int Radar = -1;

        public static Vector2Int CellOf(Vector3 p) => new Vector2Int(Mathf.FloorToInt(p.x / CellM), Mathf.FloorToInt(p.z / CellM));
        public void Walk(Vector3 at) => Walked.Add(CellOf(at));
        public bool IsFound(Vector3 at)
        {
            foreach (var f in Found) if (Flat(f - at) < 4f) return true;
            return false;
        }
        public static float Flat(Vector3 v) => Mathf.Sqrt(v.x * v.x + v.z * v.z);
        public void Clear()
        {
            Walked.Clear();
            Found.Clear();
            Fires.Clear();
            Radar = -1;
        }

        const int Format = 1;
        public void Write(string path)
        {
            using var w = new BinaryWriter(File.Create(path));
            w.Write("GEMAP");
            w.Write(Format);
            w.Write(Radar);
            w.Write(Walked.Count);
            foreach (var c in Walked) { w.Write(c.x); w.Write(c.y); }
            w.Write(Found.Count);
            foreach (var p in Found) Put(w, p);
            w.Write(Fires.Count);
            foreach (var f in Fires) { Put(w, f.At); w.Write(f.EdgeM); w.Write(f.WarmM); }
        }
        /// <summary>False: no file, or not one of ours; the memory is then empty (an old save knows nothing of the map)</summary>
        public bool Read(string path)
        {
            Clear();
            if (!File.Exists(path)) return false;
            try
            {
                using var r = new BinaryReader(File.OpenRead(path));
                if (r.ReadString() != "GEMAP" || r.ReadInt32() != Format) return false;
                Radar = r.ReadInt32();
                for (int n = r.ReadInt32(); n > 0; n--) Walked.Add(new Vector2Int(r.ReadInt32(), r.ReadInt32()));
                for (int n = r.ReadInt32(); n > 0; n--) Found.Add(Get(r));
                for (int n = r.ReadInt32(); n > 0; n--) Fires.Add(new Fire { At = Get(r), EdgeM = r.ReadSingle(), WarmM = r.ReadSingle() });
                return true;
            }
            catch (IOException e)
            {
                Debug.LogWarning("MAP: the map's save is not whole, it starts empty: " + e.Message);
                Clear();
                return false;
            }
        }
        static void Put(BinaryWriter w, Vector3 p) { w.Write(p.x); w.Write(p.y); w.Write(p.z); }
        static Vector3 Get(BinaryReader r) => new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
    }
}
