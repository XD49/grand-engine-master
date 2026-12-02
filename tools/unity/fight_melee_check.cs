// Coder 2: run in Play mode (unity command editor.playmode start, then unity command script eval "$(cat tools/unity/fight_melee_check.cs)" --timeout 90).
// Melee check: one enemy of each kind spawned 6 m from a still Driver; count hits and damage over 6 s each.
await Wait.Until(() => GrandEngine.Engineer.I != null && GrandEngine.EngineCore.I != null, 20000);
var en = GrandEngine.Engineer.I;
var sb = new System.Text.StringBuilder();
string[] kinds = { "siphon", "knocker", "hunter" };
foreach (var k in kinds)
{
    foreach (var g0 in new System.Collections.Generic.List<GrandEngine.Gleaner>(GrandEngine.Gleaner.All)) if (g0) UnityEngine.Object.Destroy(g0.gameObject);
    en.hp = GrandEngine.Fight.DiverHp;
    var at = en.transform.position + new UnityEngine.Vector3(6f, 0f, 0f);
    var g = GrandEngine.Gleaner.Make(at, 2, k == "knocker", false, k == "hunter");
    float t0 = UnityEngine.Time.time, minHp = en.hp; int drops = 0; float last = en.hp;
    while (UnityEngine.Time.time < t0 + 6f && !en.Dead)
    {
        await System.Threading.Tasks.Task.Delay(50);
        if (en.hp < last - 0.01f) { drops++; sb.Append($"  {k} t={UnityEngine.Time.time - t0:0.00}s -{last - en.hp:0.#}\n"); }
        last = en.hp; minHp = UnityEngine.Mathf.Min(minHp, en.hp);
    }
    sb.Append($"{k}: hits {drops}, lowest hp {minHp:0}, dead {en.Dead}\n");
    if (g) UnityEngine.Object.Destroy(g.gameObject);
}
return sb.ToString();
