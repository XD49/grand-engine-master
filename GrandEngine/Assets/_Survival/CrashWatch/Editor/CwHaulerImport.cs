using System.IO;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // CRASH-REBUILD-1 step 1: Art's hauler pieces as the game reads them. The import makes the meshes readable, takes the renderer off the
    // COL_ solid (it must never be drawn) and puts one static non-convex mesh collider on it. Material names are kept: the piece rule dresses by name.
    public sealed class CwHaulerImport : AssetPostprocessor
    {
        public const string Dir = "Assets/_Survival/CrashWatch/Resources/CrashWatch/Hauler/", Src = "../ArtSource/Vehicles/HaulerPieces/v01/fbx";
        public override uint GetVersion() => 2;
        bool Mine => assetPath.Replace('\\', '/').StartsWith(Dir);
        void OnPreprocessModel()
        {
            if (!Mine) return; var imp = (ModelImporter)assetImporter;
            imp.isReadable = true; imp.importCameras = false; imp.importLights = false; imp.importAnimation = false; imp.addCollider = false; imp.globalScale = 1f; imp.useFileScale = true;
        }
        void OnPostprocessModel(GameObject g)
        {
            if (!Mine) return;
            foreach (var t in g.GetComponentsInChildren<Transform>(true))
            {
                if (!t.name.StartsWith("COL_")) continue;
                var mr = t.GetComponent<MeshRenderer>(); if (mr) Object.DestroyImmediate(mr, true);
                var mf = t.GetComponent<MeshFilter>(); if (mf && mf.sharedMesh && !t.GetComponent<MeshCollider>()) t.gameObject.AddComponent<MeshCollider>().sharedMesh = mf.sharedMesh;
            }
        }

        // copies Art's files into the game's folder (same bytes), then says what the game reads from each
        [MenuItem("GE/CrashWatch/Hauler pieces: take Art's files")]
        public static void Sync()
        {
            Directory.CreateDirectory(Dir); int copied = 0; string src = Path.GetFullPath(Path.Combine(Application.dataPath, "..", Src));
            foreach (var r in CrashPieces.All)
            {
                string a = Path.Combine(src, r.Name + ".fbx"), b = Dir + r.Name + ".fbx";
                if (!File.Exists(a)) { Debug.LogError("CW hauler import: missing in ArtSource: " + a); continue; }
                var bytes = File.ReadAllBytes(a); if (File.Exists(b) && System.Linq.Enumerable.SequenceEqual(File.ReadAllBytes(b), bytes)) continue;
                File.WriteAllBytes(b, bytes); copied++;
            }
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Debug.Log($"CW hauler import: {copied} of {CrashPieces.All.Length} files copied from ArtSource (the rest were the same bytes already)");
            var holder = new GameObject("CW hauler import check");
            foreach (var r in CrashPieces.All)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Dir + r.Name + ".fbx"); if (!prefab) { Debug.LogError("CW hauler import: not imported: " + r.Name); continue; }
                int colRend = 0, colSolid = 0, unread = 0; foreach (var t in prefab.GetComponentsInChildren<Transform>(true)) { if (t.name.StartsWith("COL_")) { if (t.GetComponent<MeshRenderer>()) colRend++; if (t.GetComponent<MeshCollider>()) colSolid++; } var mf = t.GetComponent<MeshFilter>(); if (mf && mf.sharedMesh && !mf.sharedMesh.isReadable) unread++; }
                var p = CrashPieces.Make(r.Name, holder.transform, out string why);
                if (p == null) { Debug.LogError($"CW hauler import: {r.Name} REFUSED by the piece rule: {why}"); continue; }
                p.Footprint(out float aLo, out float aHi, out float cLo, out float cHi);
                Debug.Log($"CW hauler import: {r.Name} fits the piece rule: COL_ drawn {(colRend > 0 ? "YES (fault)" : "no")}, solid on it {colSolid}, meshes not readable {unread}; size number {r.Size:0.##}; along its slide {aLo:0.0} to {aHi:0.0} m, across {cLo:0.0} to {cHi:0.0} m; dug-in edge {p.DugEdgeM:0.0} m; gouge width {p.GougeWidthM:0.0} m; sink {r.SinkLo * 100f:0} to {r.SinkHi * 100f:0} cm, tilt {r.TiltAlong:0} along / {r.TiltAcross:0} across{(r.WalkIn ? "; walk-in, fire and standing points found" : "")}");
            }
            Object.DestroyImmediate(holder);
        }
        // the side-lying models (Art's page ART-HAULER-SIDE-2): same bytes into the game's folder, then what the layout reads from each
        public const string SrcSide = "../ArtSource/Vehicles/HaulerPieces/v02_skin/fbx";
        public static void SyncSide()
        {
            string src = Path.GetFullPath(Path.Combine(Application.dataPath, "..", SrcSide)); int copied = 0;
            foreach (var nm in new[] { "Hauler_Mid_Side", "Hauler_Tail_Side" })
            {
                string a = Path.Combine(src, nm + ".fbx"), b = Dir + nm + ".fbx"; if (!File.Exists(a)) { Debug.LogError("CW side import: missing in ArtSource: " + a); continue; }
                var bytes = File.ReadAllBytes(a); if (File.Exists(b) && System.Linq.Enumerable.SequenceEqual(File.ReadAllBytes(b), bytes)) continue; File.WriteAllBytes(b, bytes); copied++;
            }
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport); Debug.Log($"CW side import: {copied} of 2 files copied from ArtSource");
            foreach (var nm in new[] { "Hauler_Mid", "Hauler_Tail" }) for (int side = 0; side < 2; side++) foreach (float roll in new[] { 80f, 90f, 110f })
            {
                var s = CrashPieces.SideOf(nm, side, roll, 0.45f); if (s == null) { Debug.LogError($"CW side import: {nm} side {side} cannot be read"); continue; } var u = CrashPieces.FactsOf(nm);
                Debug.Log($"CW side import: {nm}, {s.Rule.SideDown} down, roll {s.RollDeg:0}: length ({s.Length.x:0.0}, {s.Length.z:0.0}), roof points ({s.Roof.x:0.0}, {s.Roof.z:0.0}), open end ({s.Open.x:0.0}, {s.Open.y:0.0}, {s.Open.z:0.0}); pivot {s.PivotUpM:0.00} m up; body along {s.BodyAlongLo:0.0} to {s.BodyAlongHi:0.0}, across {s.BodyAcrossLo:0.0} to {s.BodyAcrossHi:0.0}; on the ground along {s.F.LowAlongLo:0.0} to {s.F.LowAlongHi:0.0}, across {s.F.LowAcrossLo:0.0} to {s.F.LowAcrossHi:0.0}; wing ground along {s.WingAlongLo:0.0} to {s.WingAlongHi:0.0}, across {s.WingAcrossLo:0.0} to {s.WingAcrossHi:0.0}; lowest {s.F.YLo + s.PivotUpM:0.0}, highest {s.F.YHi + s.PivotUpM:0.0} m against the ground; upright it is along {u.AlongLo:0.0} to {u.AlongHi:0.0}, across {u.AcrossLo:0.0} to {u.AcrossHi:0.0}, low across {u.LowAcrossLo:0.0} to {u.LowAcrossHi:0.0}, slide ({u.Slide.x:0.0}, {u.Slide.z:0.0})");
            }
        }
        public static void SyncSideAndQuit() { SyncSide(); AssetDatabase.SaveAssets(); EditorApplication.Exit(0); }
        public static void SyncAndQuit() { Sync(); AssetDatabase.SaveAssets(); EditorApplication.Exit(0); }
    }
}
