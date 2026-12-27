using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Move;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Playground.EditorTools
{
    // ONE-1 sha 3: the world's own rigs in the playground, on the one player (PlayerRig). The list is Survival_Loop's
    // (LoopTools.Make / MakePad): snow, dig, one, the wood fire rig with the night scene, the cold, the loop, the inventory, the
    // craft, the haul, the building grid. NOT the old body (ColdMannequin): the player's body is the rig's.
    public static class PlaygroundWorldTools
    {
        const string Root = "Assets/_Survival";
        const string DayPath = Root + "/FireScene/Settings/NightDaySettings.asset", NightPath = Root + "/Loop/Settings/LoopNight.asset", LoopPath = Root + "/Loop/Settings/LoopSettings.asset", LandPath = Root + "/LoopScene/Settings/LoopTerrainSettings.asset";
        public static void Add(PlaygroundHost host, MoveRig move)
        {
            var s = AssetDatabase.LoadAssetAtPath<SnowTestSettings>(Root + "/One/Settings/OneSnowSettings.asset");
            var d = AssetDatabase.LoadAssetAtPath<Dig2Settings>(Root + "/Dig2/Settings/Dig3Settings.asset");
            var fs = AssetDatabase.LoadAssetAtPath<FireSceneSettings>(Root + "/FireScene/Settings/FireSceneSettings.asset");
            // the assets Survival_Loop is made from (LoopTools.Night / Settings, NightSceneTools.Day), read by their paths
            var day = AssetDatabase.LoadAssetAtPath<OneDaySettings>(DayPath); var ns = AssetDatabase.LoadAssetAtPath<NightSettings>(NightPath); var ls = AssetDatabase.LoadAssetAtPath<LoopSettings>(LoopPath);
            if (!s || !d || !fs || !day || !ns || !ls) { Debug.LogError("PLAY scene: the world's settings are missing; the playground is made without the world's rigs"); return; }
            var snow = new GameObject("SnowRig").AddComponent<SnowRig>(); snow.EditorSetHost(host, s);
            snow.InputOn = false; snow.OwnTracks = false; snow.OwnWall = false; snow.OwnFire = false;
            var dig = new GameObject("Dig2Rig").AddComponent<Dig2Rig>(); dig.EditorSetHost(d, host); dig.ShowHelp = false; dig.UseInput = false; dig.Stowed = true;
            var one = new GameObject("OneRig").AddComponent<OneRig>(); one.EditorSetHost(host, move, dig, snow, day); one.OwnFireKey = false; one.InputOn = false; one.ShowHelp = false;
            var fire = new GameObject("WoodFireRig").AddComponent<WoodFireRig>(); fire.EditorSet(one, fs);
            var nsc = fire.gameObject.AddComponent<NightScene>(); nsc.settings = ns;
            var cb = fire.gameObject.AddComponent<ColdBody>(); cb.Cold = ns.cold;
            var loop = fire.gameObject.AddComponent<LoopRig>(); loop.settings = ls; loop.buildPlayRules = true;
            var inv = fire.gameObject.AddComponent<LoopInventory>(); inv.settings = ls;
            var craft = fire.gameObject.AddComponent<LoopCraft>(); craft.settings = ls;
            var haul = fire.gameObject.AddComponent<LoopHaul>(); haul.settings = ls;
            var grid = fire.gameObject.AddComponent<GE.Survival.Loop.Grid.GridBuild>(); grid.startSticks = 0; // no sticks in the pack at the start: the stick pile by the camp fills up again (and the bar keeps room for the axe)
            var pw = fire.gameObject.AddComponent<PlaygroundWorld>(); pw.settings = ls;
            // ONE-PLAYGROUND-1 piece 3: the world's rifle (LoopGun, as the build, ice and siege scenes add it), with its rounds; no range of dummies.
            // PlaygroundWorld makes it the rifle only and puts it away for the bar, as the world does
            var gun = fire.gameObject.AddComponent<GE.Survival.Loop.GunPlay.LoopGun>(); gun.makeRange = false;
            // ONE-PLAYGROUND-1 day fog: the world's day fog (CampRig adds it there), reading Survival_Loop's own land settings (no world here to read them from)
            var fog = fire.gameObject.AddComponent<GE.Survival.Camp.DayFog>(); fog.noLandSettings = AssetDatabase.LoadAssetAtPath<GE.Survival.Terrain.TerrainSettings>(LandPath);
            if (!fog.noLandSettings) Debug.LogError("PLAY scene: no land settings for the day fog at " + LandPath);
            foreach (var o in new Object[] { snow, dig, one, fire, nsc, cb, loop, inv, craft, haul, grid, pw, gun, fog }) EditorUtility.SetDirty(o);
        }
    }
}
