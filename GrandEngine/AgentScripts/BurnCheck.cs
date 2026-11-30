using UnityEngine;
using GrandEngine;
// Play mode check: stand at the south lever box, load coal, ignite, rev; returns states for the capture steps.
public static class BurnCheck
{
    public static string Start()
    {
        var e = EngineCore.I; var en = Engineer.I;
        var cc = en.GetComponent<CharacterController>();
        if (cc) cc.enabled = false;
        en.transform.position = new Vector3(1.5f, 0.05f, -16.6f);
        if (cc) cc.enabled = true;
        for (int i = 0; i < 12; i++) e.HandFeed(OreType.Coal);
        for (int i = 0; i < 6; i++) e.HandFeed(OreType.Iron);
        e.Ignite();
        return $"state {e.State} running {e.Running} count {e.Count}";
    }
    public static string Rev() { var e = EngineCore.I; if (!e.Revving) e.BeginRev(); return $"rev {e.Rev:0.00} revving {e.Revving} side {RelicView.ActiveSide} blend {IsoCamera.I.RelicBlend:0.00} xray {(e.Relic[2].Xray)}"; }
    public static string Status() { var e = EngineCore.I; return $"state {e.State} rev {e.Rev:0.00} pushes {e.Pushes} side {RelicView.ActiveSide} blend {IsoCamera.I.RelicBlend:0.00} xrayS {e.Relic[2].Xray} cam {Camera.main.transform.position} persp {!Camera.main.orthographic}"; }
    public static string Shift() { var e = EngineCore.I; if (e.Revving) e.ReleaseRev(); return $"pushes {e.Pushes}"; }
    public static string Walk(float x, float z) { var en = Engineer.I; var cc = en.GetComponent<CharacterController>(); cc.enabled = false; en.transform.position = new Vector3(x, 0.05f, z); cc.enabled = true; return "ok"; }
}
