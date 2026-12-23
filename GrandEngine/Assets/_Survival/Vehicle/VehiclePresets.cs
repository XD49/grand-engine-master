using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GE.Survival.Vehicle
{
    // VEH-1: presets by name. The project's own are files in Resources/VehiclePresets (committed); the player's saves, and the numbers as he left them, are in one file
    // outside the project's assets, so they live through a Play restart. A save under a shipped name covers the shipped one; deleting it brings the shipped one back or, the second time, hides it.
    public sealed class VehiclePresets
    {
        [Serializable] sealed class Data
        {
            public List<VehicleSpec> saved = new List<VehicleSpec>();
            public List<VehicleSpec> drafts = new List<VehicleSpec>();
            public List<string> hidden = new List<string>();
            public VehicleSpec now;
            public bool haveNow, tow;
            public float homeM = 15f;
        }
        public const string Folder = "VehiclePresets";
        /// <summary>The gates give their own file; in batch without one nothing is read or written</summary>
        public static string TestPath;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { if (!Application.isBatchMode) TestPath = null; }
        static string FilePath
        {
            get
            {
                if (!string.IsNullOrEmpty(TestPath)) return TestPath;
                if (Application.isBatchMode) return null;
                return Application.isEditor ? "UserSettings/VehiclePresets.json" : Path.Combine(Application.persistentDataPath, "VehiclePresets.json");
            }
        }

        /// <summary>How far the stand-in home reaches, m (kept with the rest)</summary>
        public float HomeM { get => data.homeM; set => data.homeM = value; }
        readonly List<VehicleSpec> shipped = new List<VehicleSpec>();
        Data data = new Data();
        public string Note { get; private set; } = "";

        public VehiclePresets()
        {
            foreach (var t in Resources.LoadAll<TextAsset>(Folder))
            {
                try { shipped.Add(JsonUtility.FromJson<VehicleSpec>(t.text)); }
                catch (Exception e) { Debug.LogError($"VEH preset {t.name} cannot be read: {e.Message}"); }
            }
            shipped.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
            var p = FilePath;
            if (p == null || !File.Exists(p)) return;
            try { data = JsonUtility.FromJson<Data>(File.ReadAllText(p)) ?? new Data(); }
            catch (Exception e)
            {
                // his numbers are never thrown away: the file that cannot be read is kept beside the new one
                File.Copy(p, p + ".bad", true);
                Debug.LogWarning($"VEH presets: {p} cannot be read ({e.Message}); kept as {p}.bad");
                data = new Data();
            }
        }

        public List<string> Names()
        {
            var l = new List<string>();
            foreach (var s in shipped) if (!data.hidden.Contains(s.name)) l.Add(s.name);
            foreach (var s in data.saved) if (!l.Contains(s.name)) l.Add(s.name);
            foreach (var s in data.drafts) if (!l.Contains(s.name)) l.Add(s.name);
            return l;
        }
        public VehicleSpec Get(string name) => (data.saved.Find(s => s.name == name) ?? shipped.Find(s => s.name == name))?.Copy();
        // Each vehicle keeps its own unsaved numbers while he drives another one, through a Play restart too: only Save, Undo or Delete ends them
        /// <summary>He goes to another vehicle: what he changed on this one stays with its name</summary>
        public void Leave(VehicleSpec s)
        {
            var c = s.Copy(string.IsNullOrWhiteSpace(s.name) ? "no name" : s.name.Trim());
            data.drafts.RemoveAll(o => o.name == c.name);
            if (!c.Same(Get(c.name))) data.drafts.Add(c);
            Write();
        }
        /// <summary>The preset as he left it, saved or not</summary>
        public VehicleSpec AsLeft(string name) => data.drafts.Find(s => s.name == name)?.Copy() ?? Get(name);
        public bool HasDraft(string name) => data.drafts.Exists(s => s.name == name);
        public void DropDraft(string name) { if (data.drafts.RemoveAll(s => s.name == name) > 0) Write(); }
        public bool Shipped(string name) => shipped.Exists(s => s.name == name) && !data.saved.Exists(s => s.name == name);

        public void Save(VehicleSpec s)
        {
            if (string.IsNullOrWhiteSpace(s.name)) { Note = "give it a name first"; return; }
            s.name = s.name.Trim();
            data.saved.RemoveAll(o => o.name == s.name);
            data.saved.Add(s.Copy());
            data.drafts.RemoveAll(o => o.name == s.name);
            data.hidden.Remove(s.name);
            Note = $"saved \"{s.name}\"";
            Write();
        }
        public string FreeName(string from)
        {
            var all = Names();
            for (int k = 2; ; k++) if (!all.Contains($"{from} {k}")) return $"{from} {k}";
        }
        public void Delete(string name)
        {
            bool mine = data.saved.RemoveAll(s => s.name == name) > 0, ship = shipped.Exists(s => s.name == name);
            data.drafts.RemoveAll(s => s.name == name);
            if (!mine && ship && !data.hidden.Contains(name)) data.hidden.Add(name);
            Note = mine && ship ? $"your \"{name}\" is gone, the project's own is back" : $"deleted \"{name}\"";
            Write();
        }
        public void ShowAll() { data.hidden.Clear(); Note = "the project's own presets are all back"; Write(); }
        public int Hidden => data.hidden.Count;

        /// <summary>The numbers as they are now, saved or not, and whether the sledge is hitched</summary>
        public void Keep(VehicleSpec now, bool tow) { data.now = now.Copy(); data.haveNow = true; data.tow = tow; Write(); }
        public VehicleSpec Kept(out bool tow) { tow = data.tow; return data.haveNow ? data.now.Copy() : null; }

        void Write()
        {
            var p = FilePath;
            if (p == null) return;
            try { File.WriteAllText(p, JsonUtility.ToJson(data, true)); }
            catch (Exception e) { Note = "could not be written: " + e.Message; Debug.LogWarning("VEH presets: " + Note); }
        }
        /// <summary>A file of this one alone, in the project, to be committed</summary>
        public string Export(VehicleSpec s, string folder = null)
        {
            if (!Application.isEditor) { Note = "export works in the editor only"; return null; }
            var file = s.name.Trim().ToLowerInvariant();
            foreach (var c in Path.GetInvalidFileNameChars()) file = file.Replace(c, '_');
            file = (folder ?? "Assets/_Survival/Vehicle/Resources/" + Folder) + "/" + file.Replace(' ', '_') + ".json";
            File.WriteAllText(file, JsonUtility.ToJson(s, true) + "\n");
            Note = "written: " + file;
            return file;
        }
    }
}
