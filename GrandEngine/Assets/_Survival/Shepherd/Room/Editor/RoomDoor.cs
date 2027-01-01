using System.Collections;
using UnityEngine;

namespace GE.Survival.Shepherd.Room.EditorTools
{
    // SHEPHERD-FIGHT-1: a closed shelter with one opening lower than a man: the rollers come in under it; lower than a roller: they do not
    static partial class RoomGate
    {
        // he stands on a block, and the Shepherd is set down 12 m off where it has a free line to him: the piles are what is looked at, not its eyes
        static IEnumerator OnTop(Vector3 block)
        {
            R.Rig.Player.Teleport(new Vector3(block.x, block.y + 1.25f, block.z), R.StartYaw); yield return null; for (int i = 0; i < 48; i++) { float a = i * 2.399f, m = 11f + i * 0.08f; var p = block + new Vector3(Mathf.Sin(a) * m, 0f, Mathf.Cos(a) * m); p.y = R.T.Ground.SurfaceHeight(p.x, p.z); if (!F.Feel.Room(p, 1f, 1.2f, 4.2f) || !F.Feel.Clear(p + Vector3.up * 2f, R.Me + Vector3.up * 1.2f)) continue; Q.At = p; Q.Eyes.ConeDeg = 360f; break; }
            yield return Until(() => Q.Eyes.Players.Count > 0, 5f); Check(Q.Eyes.Players.Count > 0, $"it knows of him on the block, {Flat2(Q.At - R.Me):0} m off");
        }
        static IEnumerator LowDoor()
        {
            foreach (float high in new[] { 1.2f, 0.6f })
            {
                yield return Fresh(-R.Forward * 20f, $"a shelter, its opening {high:0.0} m high"); yield return Until(() => Q.Fights, 40f); var c = R.Me; c.y = R.T.Ground.SurfaceHeight(c.x, c.z); var box = new GameObject("shelter").transform; box.SetPositionAndRotation(c, Quaternion.LookRotation(R.Forward));
                void Wall(float x, float y, float z, float sx, float sy, float sz) { var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = "shelter wall"; g.transform.SetParent(box, false); g.transform.localPosition = new Vector3(x, y, z); g.transform.localScale = new Vector3(sx, sy, sz); }
                Wall(0f, 1.2f, -2f, 4.2f, 3.4f, 0.2f); Wall(-2f, 1.2f, 0f, 0.2f, 3.4f, 4.2f); Wall(2f, 1.2f, 0f, 0.2f, 3.4f, 4.2f); Wall(0f, 2.9f, 0f, 4.4f, 0.2f, 4.4f); Wall(-1.4f, 1.2f, 2f, 1.4f, 3.4f, 0.2f); Wall(1.4f, 1.2f, 2f, 1.4f, 3.4f, 0.2f); Wall(0f, (high + 2.9f) * 0.5f, 2f, 1.4f, 2.9f - high, 0.2f); Physics.SyncTransforms();
                int bites = F.Bites, inside = 0, casts = F.Feel.Casts, frames = Time.frameCount; float t = Time.time, first = -1f; bool pic = false; while (Time.time - t < 45f) { int n = 0; foreach (var r in Q.Rollers) { var l = box.InverseTransformPoint(r.At); if (Mathf.Abs(l.x) < 1.9f && Mathf.Abs(l.z) < 1.9f && l.y < 2.5f) n++; } if (n > 0 && first < 0f) first = Time.time - t; inside = Mathf.Max(inside, n); if (!pic && n > 0) { pic = true; yield return Look($"4_door_{high:0.0}", c + R.Forward * 7f + Vector3.up * 2f, c + Vector3.up); } yield return null; }
                float per = (F.Feel.Casts - casts) / (float)Mathf.Max(1, Time.frameCount - frames) / Mathf.Max(1, Q.Rollers.Count); if (high > 1f) Check(inside > 0 && F.Bites > bites, $"opening {high:0.0} m: {inside} inside at once, the first after {first:0} s, {F.Bites - bites} bites"); else Check(inside == 0, $"opening {high:0.0} m, lower than a roller: {inside} inside"); Debug.Log($"ROOMGATE casts a frame for each of {Q.Rollers.Count} rollers, all the eyes and the Shepherd in it: {per:0.0}"); Object.Destroy(box.gameObject);
            }
        }
    }
}
