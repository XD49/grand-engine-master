using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop.GunPlay;
using GE.Survival.One;
using GE.Survival.Swarm;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.IcePlay
{
    // ENV-1: the scene's own rules (his kit, the camp fire already burning) and the live panel (the ` key, as in the other playgrounds; no Alt keys).
    public sealed class IcePanel : MonoBehaviour
    {
        IceHost host; IceField ice; OneRig one; WoodFireRig rig; NightScene night; LoopInventory inv; WalkerInput input;
        public bool Started { get; private set; } public bool Open { get; private set; } string said = ""; GUIStyle st, big; Vector2 scroll;
        public WoodPiece CampLog { get; private set; }

        bool Ready()
        {
            if (!host) host = FindAnyObjectByType<IceHost>(); if (!ice) ice = FindAnyObjectByType<IceField>(); if (!one) one = FindAnyObjectByType<OneRig>(); if (!rig) rig = FindAnyObjectByType<WoodFireRig>();
            if (!night) night = FindAnyObjectByType<NightScene>(); if (!inv) inv = FindAnyObjectByType<LoopInventory>(); if (!input) input = FindAnyObjectByType<WalkerInput>();
            return host && host.Ready && ice && ice.Ready && one && rig && rig.Ready && night && night.Done && inv && inv.Ready;
        }
        void Update()
        {
            if (!Ready()) return;
            if (!Started)
            {
                Started = true; if (inv.Inv.CountOf("axe") == 0) inv.Inv.Add("axe", new GE.Survival.Inventory.Worn("axe", 999)); inv.GiveMatches(Mathf.Max(0, 10 - inv.Inv.CountOf(LoopInventory.Match)));
                var c = night.Camp; CampLog = LayFire(new Vector3(c.x, 0f, c.z), true); Pile(new Vector3(c.x + 3f, 0f, c.z - 1f), 10);
                Debug.Log($"ICE start: the camp fire lit at {c}, {Vector2.Distance(new Vector2(c.x, c.z), IceHost.Mouth):0} m from the pond's mouth");
            }
            var kb = Keyboard.current; if (kb != null && kb.backquoteKey.wasPressedThisFrame) Show(!Open);
        }
        public void Show(bool on)
        {
            Open = on; if (input) input.enabled = !on;
            if (on) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; host.Player.Move = Vector2.zero; host.Player.Sprint = false; } else { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
        }
        // ---------------- what the buttons do (the gate calls the same) ----------------
        public WoodPiece LayFire(Vector3 c, bool lit)
        {
            var w = rig.W; c.y = host.Ground.SurfaceHeight(c.x, c.z); WoodPiece first = null;
            void Lay(string kind, float len, float deg, float off, float up)
            {
                var dir = new Vector3(Mathf.Cos(deg * Mathf.Deg2Rad), 0f, Mathf.Sin(deg * Mathf.Deg2Rad)); var at = c + dir * off + Vector3.up * up;
                var p = w.Make(kind, 0.02f, at - dir * len * 0.5f, at + dir * len * 0.5f); w.Pieces.Add(p); rig.PlaceAt(p, at, dir, true); if (lit && kind != "log") w.Light(p, at, false); if (kind == "log" && first == null) first = p;
            }
            for (int i = 0; i < 4; i++) Lay("twig", 0.5f, i * 90f + 20f, 0.12f, 0.05f);
            for (int i = 0; i < 4; i++) Lay("stick", 0.7f, i * 90f + 65f, 0.18f, 0.1f);
            for (int i = 0; i < 4; i++) Lay("log", 0.45f, i * 90f, 0.26f, 0.12f);
            return first;
        }
        public void Pile(Vector3 at, int n)
        {
            for (int i = 0; i < n; i++) { var p0 = at + new Vector3(0f, host.Ground.SurfaceHeight(at.x, at.z) + 0.1f + i / 5 * 0.13f, i % 5 * 0.15f); var p = rig.W.Make("log", 0.02f, p0 - Vector3.right * 0.22f, p0 + Vector3.right * 0.22f); rig.W.Pieces.Add(p); rig.PlaceAt(p, p0, Vector3.right); }
        }
        Vector3 South(float z) => new Vector3(Mathf.Clamp(host.Player.transform.position.x, -52f, -14f), 0f, z); // the river's south bank, across from him, where it is frozen
        public void Send20() { if (SwarmRig.I) SwarmRig.I.SpawnGroup(South(-42f), Vector3.forward, 20, SwarmRig.Shape.Clump); }
        public SwarmBreaker SendBreaker() { var p = South(-36f); p.y = host.Ground.SurfaceHeight(p.x, p.z); return SwarmBreaker.Make(p, Vector3.forward); }
        // a block drives north over the river's ice, past the west end of the pond
        public IceField.Block SendBlock(IceField.Body b) => ice.AddBlock(b, new Vector3(-37f, 0f, -42f), Vector3.forward, 34f);
        public void SetNight(bool on) { var s = one.Clock.S; one.Clock.Set(on ? DayClock.DayS(s) + DayClock.TurnS(s) + 60f : DayClock.DayS(s) * 0.5f); }
        public void Clear() { if (SwarmRig.I) SwarmRig.I.Clear(); foreach (var b in new List<SwarmBreaker>(SwarmBreaker.All)) if (b) Destroy(b.gameObject); ice.ClearBlocks(); }
        void Save()
        {
#if UNITY_EDITOR
            UnityEditor.EditorUtility.CopySerialized(ice.S, host.ice); host.ice.name = "IceSettings"; UnityEditor.EditorUtility.SetDirty(host.ice); UnityEditor.AssetDatabase.SaveAssets(); said = "saved";
#else
            said = "saving works in the editor only";
#endif
        }

        // ---------------- the panel ----------------
        void OnGUI()
        {
            if (!Started) return;
            if (st == null) { st = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true }; st.normal.textColor = Color.white; big = new GUIStyle(st) { fontStyle = FontStyle.Bold }; }
            if (!Open) { GUI.Label(new Rect(10, Screen.height - 26, 700, 22), "ice playground   ` opens the sliders", st); return; }
            var s = ice.S; float w = 470f, h = Mathf.Min(Screen.height - 20f, 860f); var r = new Rect(Screen.width - w - 10f, 10f, w, h); GUI.Box(r, GUIContent.none); GUI.Box(r, GUIContent.none);
            GUILayout.BeginArea(new Rect(r.x + 10, r.y + 8, w - 20, h - 16)); scroll = GUILayout.BeginScrollView(scroll);
            GUILayout.Label("Ice   (` closes)", big);
            GUILayout.Label(ice.UnderCm > 0f ? $"Under you: {ice.UnderCm:0} cm. On this patch: {ice.UnderKg:0} kg of the {ice.UnderHolds:0} it holds ({ice.UnderShare * 100f:0}%)" : "You are not on ice.", st);
            GUILayout.Label(ice.Why == "" ? "No hole yet." : "Last hole: " + ice.Why, st);
            GUILayout.BeginHorizontal(); if (B("Send 20 machines")) Send20(); if (B("Send a breaker")) SendBreaker(); if (B("Clear them")) Clear(); GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal(); if (B("Sled block, 120 kg")) SendBlock(IceField.Body.Sled); if (B("Crawler block, 4,000 kg")) SendBlock(IceField.Body.Crawler); GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal(); if (B("New ice")) ice.NewIce(); if (B("Day")) SetNight(false); if (B("Night")) SetNight(true); if (B("Light a fire on the river ice")) LayFire(new Vector3(-26f, 0f, IceHost.RiverZ), true); GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal(); if (B("Skip a night")) ice.Freeze(1f); if (B("Save the holes")) said = $"saved {ice.SaveHoles()} points of ice"; if (B("Load the holes")) { int n = ice.LoadHoles(); said = n < 0 ? "no holes saved yet" : $"{n} points of ice are back"; } GUILayout.EndHorizontal();
            GUILayout.Label("The ice (press New ice after a thickness)", big);
            s.strength = Row("How strong: kilos per cm x cm", s.strength, 1f, 8f, "0.0"); s.edgeCm = Row("Pond edge, cm", s.edgeCm, 5f, 20f, "0"); s.middleCm = Row("Pond middle, cm", s.middleCm, 5f, 50f, "0"); s.riverCm = Row("River, cm", s.riverCm, 5f, 40f, "0");
            s.patchM = Row("Weights add up across, m", s.patchM, 2f, 12f, "0.0"); s.creakFrom = Row("Creaks from this share", s.creakFrom, 0.5f, 1f, "0.00"); s.breakS = Row("From crack to break, s", s.breakS, 0.3f, 4f, "0.0"); s.landX = Row("A landing counts, times", s.landX, 1f, 4f, "0.0");
            GUILayout.Label("Weight", big);
            GUILayout.Label("Your pack weighs nothing in the game yet. This slider pretends: how heavy the ice thinks your pack is. It does not slow you.", st);
            s.packFill = Row($"Pack: {s.emptyKg + s.packFill / 500f * s.fullPackKg:0} kg with you in it", s.packFill, 0f, 500f, "0"); s.fullPackKg = Row("A full pack weighs, kg", s.fullPackKg, 0f, 250f, "0"); s.machineKg = Row("A small machine, kg", s.machineKg, 20f, 200f, "0"); s.breakerKg = Row("A breaker, kg", s.breakerKg, 500f, 5000f, "0");
            GUILayout.Label("A hole freezes over again, at night only", big);
            s.holesFreeze = GUILayout.Toggle(s.holesFreeze, "  holes freeze over"); s.fullNights = Row("As thick as before after, nights", s.fullNights, 1.5f, 8f, "0.0");
            GUILayout.Label("Water and fire", big);
            s.wetChillC = Row("Soaked feels colder by, deg", s.wetChillC, 0f, 40f, "0"); s.axeHoleM = Row("Axe or shovel hole, m across", s.axeHoleM, 1f, 3f, "0.0"); s.blastShare = Row("Blast hole, share of the blast", s.blastShare, 0.2f, 1.5f, "0.0");
            s.fireThins = GUILayout.Toggle(s.fireThins, "  a fire thaws the ice under it"); s.fireSpeed = Row("Thaw speed (1 = real, 15 min)", s.fireSpeed, 1f, 20f, "0");
            GUILayout.BeginHorizontal(); if (B("Save")) Save(); if (B("Put back")) { UnityEngine.JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(host.ice), s); said = "the saved numbers are back"; } GUILayout.Label(said, st); GUILayout.EndHorizontal();
            GUILayout.EndScrollView(); GUILayout.EndArea();
        }
        static bool B(string t) => GUILayout.Button(t, GUILayout.Height(26f));
        float Row(string name, float v, float a, float b, string f) { GUILayout.BeginHorizontal(); GUILayout.Label(name, st, GUILayout.Width(225)); float n = GUILayout.HorizontalSlider(v, a, b, GUILayout.Width(130)); GUILayout.Label(n.ToString(f), st, GUILayout.Width(50)); GUILayout.EndHorizontal(); return n; }
    }
}
