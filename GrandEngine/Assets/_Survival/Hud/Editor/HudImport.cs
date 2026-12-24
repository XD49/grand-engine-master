using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // HUD-1: the places of the parts from the UI Designer's reports/ui/ui-psd-1/positions.json, or from the _spec.json that ui_psd_read.py writes of the director's own edited file.
    // Layers are found by name, hidden ones too (what he sees only while climbing is hidden). Pictures, colours and letters in the look are never touched.
    public static class HudImport
    {
        public const string LookPath = "Assets/_Survival/Hud/Resources/HudLook.asset", ScenePath = "Assets/_Survival/Scenes/Survival_Hud.unity", Screen1 = "1_screen_v4.psd";
        public static string Positions => Path.GetFullPath(Application.dataPath + "/../../reports/ui/ui-psd-1/positions.json");
        // a drawn plate this near to a side of the screen goes on to it: Art's rendered metal is bigger and reaches it
        const float FlushPx = 6f;

        [Serializable] public sealed class Layer { public string group, name; public float left, top, width, height; public bool shown; }
        [Serializable] sealed class Layers { public List<Layer> rows; }

        [MenuItem("GE/HUD/Positions from the UI Designer's file")]
        public static void FromReports() => Debug.Log(Import(Positions));
        [MenuItem("GE/HUD/Positions from another file...")]
        public static void FromFile()
        {
            string f = EditorUtility.OpenFilePanel("positions.json or a _spec.json", Path.GetDirectoryName(Positions), "json");
            if (f != "") Debug.Log(Import(f));
        }

        /// <summary>One screen of positions.json, or the whole of a _spec.json (a bare list)</summary>
        public static List<Layer> Read(string file, string screen)
        {
            string s = File.ReadAllText(file).Trim();
            if (s[0] != '[')
            {
                int at = s.IndexOf("\"" + screen + "\"", StringComparison.Ordinal);
                if (at < 0) throw new Exception($"HUD-1: no '{screen}' in {file}");
                int from = s.IndexOf('[', at);
                s = s.Substring(from, End(s, from) - from + 1);
            }
            return JsonUtility.FromJson<Layers>("{\"rows\":" + s + "}").rows;
        }
        // the bracket that closes the one at 'from'; brackets inside names do not count
        static int End(string s, int from)
        {
            int deep = 0;
            bool text = false;
            for (int i = from; i < s.Length; i++)
            {
                char c = s[i];
                if (text)
                {
                    if (c == '\\') i++;
                    else if (c == '"') text = false;
                    continue;
                }
                if (c == '"') text = true;
                else if (c == '[') deep++;
                else if (c == ']' && --deep == 0) return i;
            }
            throw new Exception("HUD-1: the file ends in the middle");
        }

        public static string Import(string file)
        {
            var look = Look();
            var layers = Read(file, Screen1);
            var said = new StringBuilder();
            int moved = 0, same = 0;
            var lost = new List<string>();
            var full = new Dictionary<string, Rect>();
            foreach (var p in look.parts)
            {
                var l = string.IsNullOrEmpty(p.layer) ? null : layers.Find(x => x.name == p.layer);
                if (l == null && !string.IsNullOrEmpty(p.layer)) lost.Add($"{p.name} <- '{p.layer}'");
                full[p.name] = l == null ? look.Full(p) : Want(p, l);
            }
            // only now, with all of them known, each one's place in the part it lies in
            foreach (var p in look.parts)
            {
                var at = full[p.name];
                var parent = look.Parent(p);
                if (parent != null) at.position -= full[parent.name].position;
                else if (!string.IsNullOrEmpty(p.parent)) lost.Add($"{p.name}'s part to lie in, '{p.parent}'");
                if (at == p.at) same++;
                else
                {
                    if (p.at.width > 0f) said.AppendLine($"   {p.name}: {p.at} -> {at}");
                    moved++;
                }
                p.at = at;
            }
            // the metal of an empty place, 1 px of rim round its shade; places 8 and 9 are the empty ones in the file
            var bar = layers.Find(x => x.name == "slot 8 shade");
            var next = layers.Find(x => x.name == "slot 9 shade");
            if (bar != null && next != null)
            {
                look.barCell = bar.width + 2f;
                look.barPitch = next.left - bar.left;
                look.barTop = bar.top - 1f;
            }
            else lost.Add("the item bar's places <- 'slot 8 shade', 'slot 9 shade'");
            look.Touch();
            EditorUtility.SetDirty(look);
            AssetDatabase.SaveAssets();
            return $"HUD-1: {moved} parts placed anew, {same} as they were, {lost.Count} not found{(lost.Count > 0 ? ": " + string.Join("; ", lost) : "")}\n{said}";
        }
        /// <summary>Where a part belongs, from its layer</summary>
        public static Rect Want(HudLook.Part p, Layer l)
        {
            var r = new Rect(l.left + p.inside.x, l.top + p.inside.y, l.width - p.inside.x - p.inside.z, l.height - p.inside.y - p.inside.w);
            return Flush(r, p.name.EndsWith(" plate"));
        }
        static Rect Flush(Rect r, bool plate)
        {
            if (!plate) return r;
            if (r.xMin > 0f && r.xMin <= FlushPx) r.xMin = 0f;
            if (r.xMax < 1920f && r.xMax >= 1920f - FlushPx) r.xMax = 1920f;
            if (r.yMax < 1080f && r.yMax >= 1080f - FlushPx) r.yMax = 1080f;
            return r;
        }

        // ---- the look as it starts: plain plates ----
        public static HudLook Look()
        {
            var look = AssetDatabase.LoadAssetAtPath<HudLook>(LookPath);
            bool made = !look;
            if (made) look = ScriptableObject.CreateInstance<HudLook>();
            if (!look.font) look.font = AssetDatabase.LoadAssetAtPath<Font>("Assets/_Survival/Hud/Fonts/B612-Bold.ttf");
            foreach (var p in First())
                if (look.Of(p.name) == null) look.parts.Add(p);
            // what is no part any more goes
            var names = First().Select(p => p.name).ToList();
            look.parts.RemoveAll(p => !names.Contains(p.name));
            if (!look.top) look.top = HudTopMake.Look();
            // drawn in the order of First, whatever was added later
            var order = First().Select(p => p.name).ToList();
            look.parts = look.parts.OrderBy(p => order.IndexOf(p.name)).ToList();
            if (made) AssetDatabase.CreateAsset(look, LookPath);
            return look;
        }
        static Color C(int r, int g, int b, float a = 1f) => new Color(r / 255f, g / 255f, b / 255f, a);
        static IEnumerable<HudLook.Part> First()
        {
            Color plate = C(22, 25, 29, 0.88f), well = C(8, 9, 11, 0.9f), ink = C(228, 234, 240), pale = C(190, 208, 224), amber = C(232, 138, 40), red = C(214, 58, 44);
            HudLook.Part P(string name, string layer, HudSide across, HudSide up, Color c, int font = 0, Color? warn = null, TextAnchor align = TextAnchor.MiddleCenter, string picture = null, Rect at = default, Vector4 inside = default, string parent = null, HudWith? with = null) => new HudLook.Part
            {
                name = name,
                layer = layer,
                across = across,
                up = up,
                color = c,
                fontPx = font,
                warn = warn ?? c,
                align = align,
                at = at,
                inside = inside,
                parent = parent,
                with = with ?? (parent == null ? HudWith.Alone : HudWith.HidesWithIt),
                picture = picture == null ? null : AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Survival/Food/Resources/Food/" + picture + ".png")
            };
            const HudSide L = HudSide.Low, M = HudSide.Middle, H = HudSide.High;
            // inside: the rendered metal's layer has its shadow and frost on it; what is left is the box of Art's ArtSource/UI/Hud3D/v03/positions.csv
            Vector4 V(float left, float top, float right, float bottom) => new Vector4(left, top, right, bottom);
            Color dark = C(92, 96, 102);
            yield return P(HudParts.BarPlate, "item bar metal", M, L, plate, inside: V(3f, 3f, 5f, 0f));

            string on = HudParts.LifePlate;
            yield return P(on, "life block metal", L, L, plate, inside: V(0f, 3f, 5f, 0f));
            // the layers of the liquids are drawn part full, so the glass says how long they get. The glass lies over them, the frost over the glass
            yield return P(HudParts.LifeRed, "life glass", L, L, C(158, 38, 32), warn: C(236, 60, 46), inside: V(0f, 3f, 0f, 2f), parent: on);
            yield return P(HudParts.LifeGlass, "life glass", L, L, well, parent: on);
            yield return P(HudParts.LifeFrost, "life glass", L, L, C(196, 224, 240, 0.4f), parent: on);
            yield return P(HudParts.Plus, "healing sign, lit", L, L, ink, 0, warn: dark, inside: V(6f, 6f, 6f, 6f), parent: on);
            yield return P(HudParts.Warm, "warmth glass", L, L, amber, warn: C(222, 190, 150), inside: V(0f, 3f, 0f, 2f), parent: on);
            yield return P(HudParts.WarmGlass, "warmth glass", L, L, well, parent: on);
            yield return P(HudParts.Frost, "warmth glass", L, L, C(196, 224, 240, 0.4f), parent: on);
            yield return P(HudParts.Flame, "warming sign, lit", L, L, amber, warn: dark, picture: "glyph_flame", parent: on);

            on = HudParts.GunPlate;
            yield return P(on, "gun block metal", H, L, plate, inside: V(3f, 3f, 0f, 0f));
            yield return P(HudParts.InjectorFeet, "injector feet", H, L, well, parent: on);
            // the names stand where the rifle's picture was, 24 px less wide: PISTOL ran into a spare count of two figures
            yield return P(HudParts.GunName, "rifle picture", H, L, pale, 24, inside: V(0f, 0f, 24f, 0f), parent: on);
            // 118 x 35 at 1644, 1020; and the sign of the magazines he has
            yield return P(HudParts.GunPicture, "", H, L, ink, at: new Rect(18f, 15f, 118f, 35f), parent: on);
            yield return P(HudParts.GunMark, "", H, L, ink, at: new Rect(110f, 40f, 15f, 16f), parent: on);
            yield return P(HudParts.GunSpare, "spare magazine number", H, L, ink, 20, align: TextAnchor.MiddleRight, parent: on);
            yield return P(HudParts.GunRounds, "rounds number 32", H, L, ink, 48, red, TextAnchor.MiddleRight, parent: on);
            yield return P(HudParts.GunReload, "gun block metal", H, L, amber, inside: V(13f, 70f, 12f, 4f), parent: on);

            // to put it in the gun block: parent 'gun plate', with 'ShowsIt', and read the positions again
            on = HudParts.InjectorPlate;
            yield return P(on, "injector tile metal", H, L, plate, inside: V(3f, 3f, 0f, 6f));
            yield return P(HudParts.Injector, "injector picture, ready", H, L, ink, warn: C(110, 116, 124), picture: "glyph_injector", inside: V(0f, 0f, 2f, 5f), parent: on);
            yield return P(HudParts.InjectorCount, "injector count", H, L, ink, 20, align: TextAnchor.MiddleRight, parent: on);
            yield return P(HudParts.InjectorClockPlate, "injector clock metal", H, L, well, inside: V(2f, 3f, 0f, 14f), parent: on);
            yield return P(HudParts.InjectorClock, "injector clock number", H, L, ink, 20, parent: on);

            // option B, the glass by his hands
            on = HudParts.ClimbPlate;
            yield return P(on, "stamina hand metal", M, M, plate, inside: V(2f, -2f, 4f, 2f));
            yield return P(HudParts.ClimbFill, "stamina hand glass", M, M, ink, warn: red, inside: V(2f, 0f, 2f, 0f), parent: on);
            yield return P(HudParts.ClimbGlass, "stamina hand glass", M, M, well, parent: on);
            // out of breath: here it is back
            yield return P(HudParts.ClimbMark, "stamina hand glass", M, M, ink, inside: V(-3f, 0f, -3f, 135f), parent: on);

            on = HudParts.PromptPlate;
            yield return P(on, "prompt plate metal", M, M, plate, inside: V(2f, 3f, 5f, 6f));
            yield return P(HudParts.PromptKey, "prompt key letter", M, M, amber, 22, parent: on);
            yield return P(HudParts.PromptWord, "prompt word", M, M, ink, 24, align: TextAnchor.MiddleLeft, parent: on);
            yield return P(HudParts.PromptHoldPlate, "hold bar metal", M, M, well, inside: V(3f, 2f, 5f, 6f), parent: on);
            yield return P(HudParts.PromptHold, "hold bar metal", M, M, amber, inside: V(9f, 7f, 11f, 11f), parent: on);

            // UI-COAL-1, 2_coal_second_dusk_1080p.png: 190 x 38 at 1113, 555; the letters 21 px (the UI Designer, 24 Dec)
            on = HudParts.FirePlate;
            yield return P(on, "", M, M, plate, at: new Rect(1113f, 555f, 190f, 38f));
            yield return P(HudParts.FireWords, "", M, M, ink, 21, align: TextAnchor.MiddleLeft, at: new Rect(19f, 3f, 152f, 32f), parent: on);

            yield return P(HudParts.Aim, "aim cross", M, M, C(236, 240, 244, 0.9f));
            yield return P(HudParts.Message, "", M, L, ink, 24, amber, at: new Rect(588f, 944.5f, 744f, 40f));
        }

        // ---- the test scene ----
        [MenuItem("GE/HUD/Make the test scene")]
        public static void MakeScene()
        {
            Debug.Log(Import(Positions));
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cam = new GameObject("Camera").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.80f, 0.83f, 0.86f);
            cam.gameObject.AddComponent<AudioListener>();
            var hud = new GameObject("HUD").AddComponent<GameHud>();
            hud.look = Look();
            new GameObject("Values").AddComponent<HudBench>().hud = hud;
            EditorSceneManager.SaveScene(scene, ScenePath);
        }
    }
}
