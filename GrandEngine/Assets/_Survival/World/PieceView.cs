using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;
using MeshArrays = GE.Survival.Core.GroundChunks.MeshArrays;

namespace GE.Survival.World
{
    // One loaded piece in the scene: its ground meshes + colliders (a few chunks, rebuilt alone when their cells change),
    // its open-water mesh and its trees and rocks.
    public sealed class PieceView : MonoBehaviour
    {
        public PieceData Data { get; private set; }
        public GroundData Ground => Data.Ground;
        public int Px => Data.Px;
        public int Pz => Data.Pz;
        public bool Live { get; set; }
        public int Rebuilds { get; private set; }
        public readonly Dictionary<long, GameObject> Things = new Dictionary<long, GameObject>();

        int cpc, per; LookSettings look;
        MeshFilter[] filters; MeshCollider[] colliders; Mesh[] meshes;
        readonly HashSet<int> dirty = new HashSet<int>();

        public Mesh[] Meshes => meshes;

        // stage A (main thread): meshes from the worker's arrays; colliders come after the worker has baked them
        public void Init(PieceData data, MeshArrays[] chunks, MeshArrays water, int cellsPerChunk, LookSettings lookS, Material ground, Material waterMat)
        {
            Data = data; look = lookS; cpc = cellsPerChunk; per = Mathf.RoundToInt(Mathf.Sqrt(chunks.Length));
            filters = new MeshFilter[chunks.Length]; colliders = new MeshCollider[chunks.Length]; meshes = new Mesh[chunks.Length];
            for (int c = 0; c < chunks.Length; c++)
            {
                var g = new GameObject($"Chunk {c % per},{c / per}"); g.transform.SetParent(transform, false);
                meshes[c] = new Mesh { name = $"Piece {Px},{Pz} chunk {c}" }; chunks[c].ApplyTo(meshes[c]);
                filters[c] = g.AddComponent<MeshFilter>(); filters[c].sharedMesh = meshes[c];
                g.AddComponent<MeshRenderer>().sharedMaterial = ground;
            }
            if (water != null)
            {
                var w = new GameObject("Water"); w.transform.SetParent(transform, false);
                var m = new Mesh { name = $"Piece {Px},{Pz} water" }; water.ApplyTo(m);
                w.AddComponent<MeshFilter>().sharedMesh = m; w.AddComponent<MeshRenderer>().sharedMaterial = waterMat;
            }
            Data.Ground.CellChanged += OnCellChanged;
        }

        // stage B (main thread): colliders on the baked meshes
        public void AddColliders()
        {
            for (int c = 0; c < meshes.Length; c++) { colliders[c] = filters[c].gameObject.AddComponent<MeshCollider>(); colliders[c].sharedMesh = meshes[c]; }
        }

        void OnCellChanged(int i, int j)
        {
            // the drawn points are 1..cpp+1; a changed point also bends its neighbours' normals
            for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++)
            {
                int ii = i + di - 1, jj = j + dj - 1, last = cpc * per;
                if (ii < 0 || jj < 0 || ii > last || jj > last) continue;
                int cx = Mathf.Min(ii / cpc, per - 1), cz = Mathf.Min(jj / cpc, per - 1);
                dirty.Add(cz * per + cx);
                if (ii % cpc == 0 && cx > 0 && ii / cpc == cx) dirty.Add(cz * per + cx - 1);
                if (jj % cpc == 0 && cz > 0 && jj / cpc == cz) dirty.Add((cz - 1) * per + cx);
                if (ii % cpc == 0 && jj % cpc == 0 && cx > 0 && cz > 0 && ii / cpc == cx && jj / cpc == cz) dirty.Add((cz - 1) * per + cx - 1);
            }
        }

        // rebuild the changed chunks now (mesh + collider on the main thread); returns how many
        public int Flush()
        {
            if (dirty.Count == 0 || !Live) return 0;
            int n = 0;
            foreach (var c in dirty)
            {
                GroundChunks.ChunkArrays(Ground, look, 1 + (c % per) * cpc, 1 + (c / per) * cpc, cpc).ApplyTo(meshes[c]);
                if (colliders[c]) { colliders[c].sharedMesh = null; colliders[c].sharedMesh = meshes[c]; }
                n++; Rebuilds++;
            }
            dirty.Clear();
            return n;
        }

        public void Drop()
        {
            if (Data != null) Data.Ground.CellChanged -= OnCellChanged;
            foreach (var f in GetComponentsInChildren<MeshFilter>()) if (f.sharedMesh && f.sharedMesh.name.StartsWith("Piece")) Destroy(f.sharedMesh);
            Destroy(gameObject);
        }
    }
}
