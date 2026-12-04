using UnityEditor;

namespace GrandEngine.EditorTools
{
    // Office brief 12 item 3: the M1 grey boxes in Assets/_Game/Art/Buildings/<Kind>/ come in as Art built them
    // (front = +Z, origin = the view root). Bake Axis Conversion stays OFF like every other Art FBX here: on, it mirrors front
    // and back (the Forge's Out and the Drill's hopper land at -Z). Art's doc asks for it on; mailed to home as a mismatch.
    // Only on first import, so a hand change in the Inspector sticks. No animation, cameras or lights.
    class BuildingModelImport : AssetPostprocessor
    {
        void OnPreprocessModel()
        {
            if (!assetPath.StartsWith("Assets/_Game/Art/Buildings/")) return;
            var mi = (ModelImporter)assetImporter;
            if (!mi.importSettingsMissing) return;
            mi.bakeAxisConversion = false;
            mi.importAnimation = false;
            mi.importCameras = false;
            mi.importLights = false;
            mi.animationType = ModelImporterAnimationType.None;
        }
    }
}
