using System.Collections.Generic;
using System.Globalization;
using System.IO;
using GE.Survival.Inventory;
using GE.Survival.Loop;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Playground.EditorTools
{
    /// <summary>PLAY-INV-1: writes the asset that hands the game's inventory numbers to the pack. -executeMethod ...PlaygroundPackSetup.Make</summary>
    public static class PlaygroundPackSetup
    {
        const string At = "Assets/_Survival/Playground/Resources/PlaygroundPackRefs.asset", CarryAt = "Assets/_Survival/Inventory/Settings/CarrySettings.asset";
        const string Csv = "../reports/systems/sys-carry-1/weights.csv";

        /// <summary>Systems' weights.csv (id, name, weight, stack, ...) into the asset: weights and stacks only, the limit and its rule stay as set</summary>
        [MenuItem("GE/Playground/Carry weights from Systems' table")]
        public static void FromTable()
        {
            var c = AssetDatabase.LoadAssetAtPath<CarrySettings>(CarryAt);
            Weights(c);
            AssetDatabase.SaveAssets();
        }
        static void Weights(CarrySettings c)
        {
            var rows = new List<CarrySettings.Row>();
            var lines = File.ReadAllLines(Csv);
            for (int i = 1; i < lines.Length; i++)
            {
                var f = lines[i].Split(',');
                if (f.Length < 4) continue;
                // sticks: the wood rules say how many (the table's note); the soldiers' cloth is 'scrap' in the code
                string id = f[0] == "scrap_cloth" ? "scrap" : f[0];
                rows.Add(new CarrySettings.Row(id, float.Parse(f[2], CultureInfo.InvariantCulture), id == "stick" ? 0 : int.Parse(f[3])));
            }
            c.weights = rows;
            EditorUtility.SetDirty(c);
            Debug.Log($"PLAY-INV-1 weights: {rows.Count} kinds from {Csv}");
        }
        public static void Make()
        {
            var r = AssetDatabase.LoadAssetAtPath<PlaygroundPackRefs>(At);
            if (!r)
            {
                r = ScriptableObject.CreateInstance<PlaygroundPackRefs>();
                AssetDatabase.CreateAsset(r, At);
            }
            r.loop = AssetDatabase.LoadAssetAtPath<LoopSettings>("Assets/_Survival/Loop/Settings/LoopSettings.asset");
            // made once from Systems' table; after that the asset is Systems' to change
            r.carry = AssetDatabase.LoadAssetAtPath<CarrySettings>(CarryAt);
            if (!r.carry)
            {
                if (!AssetDatabase.IsValidFolder("Assets/_Survival/Inventory/Settings")) AssetDatabase.CreateFolder("Assets/_Survival/Inventory", "Settings");
                r.carry = ScriptableObject.CreateInstance<CarrySettings>();
                AssetDatabase.CreateAsset(r.carry, CarryAt);
                Weights(r.carry);
            }
            EditorUtility.SetDirty(r);
            AssetDatabase.SaveAssets();
            Debug.Log($"PLAY-INV-1 refs: {(r.loop ? r.loop.name : "MISSING")}, {(r.carry ? r.carry.name : "MISSING")}");
        }
    }
}
