using UnityEditor;

namespace GrandEngine.EditorTools
{
    // Office brief 12 item 4: Art's stage-0 raider rigs (Resources/Creatures/PH_<Name>_s0_vNN.fbx, one bone per part, one take
    // per clip) come in as Legacy animation, so the game plays the takes on an Animation component with no controller asset.
    // Bake Axis Conversion stays OFF like the other Art FBXs here (on, it turns the front to -Z). First import only.
    class RaiderRigImport : AssetPostprocessor
    {
        void OnPreprocessModel()
        {
            if (!assetPath.StartsWith("Assets/_Game/Resources/Creatures/PH_")) return;
            var mi = (ModelImporter)assetImporter;
            if (!mi.importSettingsMissing) return;
            mi.bakeAxisConversion = false;
            mi.importCameras = false;
            mi.importLights = false;
            mi.importAnimation = true;
            mi.animationType = ModelImporterAnimationType.Legacy;
            mi.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
        }
    }
}
