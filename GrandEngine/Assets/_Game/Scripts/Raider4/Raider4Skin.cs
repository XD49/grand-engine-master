using UnityEngine;

namespace GrandEngine.Raider4Bench
{
    // RAID-5: the raider's first steel skin, behind knob raider4_skin (1 = steel, 0 = the red model as made). Raider4Rig.Make calls
    // Apply, so the bench, Raider4Body (ring 1) and the death pieces all wear it. Armour plates = dark blued steel, body and legs =
    // worn steel, hinges and the lantern = scrap; only the eye glows. Materials: Resources/Raider4/Skin_*.mat (made by the bench tool).
    public static class Raider4Skin
    {
        static Material armour, body, joint, eye; static int ver = -1;
        public static bool On => Knobs.Get("raider4_skin", 1f) > 0.5f;

        public static void Apply(Transform root)
        {
            if (ver != Knobs.Version || !armour)
            {
                ver = Knobs.Version; eye = null;
                armour = Resources.Load<Material>("Raider4/Skin_armour"); body = Resources.Load<Material>("Raider4/Skin_body"); joint = Resources.Load<Material>("Raider4/Skin_joint");
                Shader.SetGlobalVector("_Raider4Skin", new Vector4(Knobs.Get("raider4_skin_frost", 0.5f), 1f / Mathf.Max(0.05f, Knobs.Get("raider4_skin_tile_m", 1f)), Knobs.Get("raider4_skin_bright", 1f), Knobs.Get("raider4_skin_frost_ny", 0.6f)));
                Shader.SetGlobalVector("_Raider4Rim", new Vector4(Knobs.Get("ring1_enemy_min_lit", 0.22f), Knobs.Get("ring1_enemy_rim", 0.25f), Knobs.Get("ring1_enemy_rim_pow", 3f), 0f)); // FUN-1e
                Shader.SetGlobalVector("_Raider4Joint", new Vector4(Knobs.Get("raider4_skin_joint_grey", 0.75f), Knobs.Get("raider4_skin_joint_dark", 0.8f), 0f, 0f));
                Shader.SetGlobalVector("_Raider4Spec", new Vector4(Knobs.Get("raider4_skin_shine", 0.35f), Knobs.Get("raider4_skin_shine_tight", 24f), 0f, 0f));
            }
            if (!armour || !body || !joint) { Debug.LogWarning("Raider4Skin: no Resources/Raider4/Skin_*.mat (run Grand Engine/Raider4/Build skin); the red model stays"); return; }
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                var ms = r.sharedMaterials;
                for (int i = 0; i < ms.Length; i++) if (ms[i]) ms[i] = Pick(ms[i]);
                r.sharedMaterials = ms;
            }
        }

        static Material Pick(Material m)
        {
            string n = m.name;
            if (n.Contains("Eye"))
            {
                if (!eye)
                {
                    eye = new Material(m) { name = "Raider4 eye (skin)" }; eye.EnableKeyword("_EMISSION");
                    var c = new Color(Knobs.Get("raider4_eye_r", 1f), Knobs.Get("raider4_eye_g", 0.3f), Knobs.Get("raider4_eye_b", 0.05f));
                    eye.SetColor("_BaseColor", c); eye.SetColor("_EmissionColor", c * Knobs.Get("raider4_eye_glow", 6f));
                }
                return eye;
            }
            return n.Contains("Armor") ? armour : n.Contains("Grey") ? body : joint;
        }
    }
}
