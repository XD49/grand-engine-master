using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace GE.Survival.Shepherd.Room
{
    // THE ROOM'S GAME LOOKS AT ITSELF: started with -roomShot <folder> it takes five pictures, writes what it found to its log and ends. So a build is seen running before anybody plays it. Without the word it does nothing.
    public sealed class RoomShot : MonoBehaviour
    {
        string folder;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Begin()
        {
            var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-roomShot"); if (i < 0 || i + 1 >= a.Length || Application.isEditor) return;
            new GameObject("room shot").AddComponent<RoomShot>().folder = a[i + 1];
        }
        IEnumerator Start()
        {
            Directory.CreateDirectory(folder); float end = Time.time + 90f; while ((!ShepherdRoom.I || !ShepherdRoom.I.Ready || !ShepherdRoom.I.Fight) && Time.time < end) yield return null;
            var r = ShepherdRoom.I; if (!r || !r.Ready || !r.Fight) { Debug.LogError("ROOMSHOT the room never came up"); Application.Quit(1); yield break; }
            r.GateSafe = true; var q = r.Fight.Squad; yield return new WaitForSeconds(3f); yield return Take("1_start");
            Put(r, 18f); yield return new WaitForSeconds(14f); yield return Take("2_sees"); int blows = r.Fight.Blows; yield return new WaitForSeconds(9f); yield return Take("3_hammers"); blows = r.Fight.Blows - blows;
            Put(r, 5f); int big = r.Fight.Strikes[2]; float until = Time.time + 15f; while (!(q.State == ShepherdState.Charges && q.WeightShare > 0.8f) && Time.time < until) yield return null; yield return Take("4_charges"); while (r.Fight.Strikes[2] == big && Time.time < until) yield return null; yield return new WaitForSeconds(0.1f); yield return Take("5_strikes");
            Debug.Log($"ROOMSHOT done: sees him {q.Fights}, {blows} blows in 9 s, {q.Rollers.Count} rollers, strikes call {r.Fight.Strikes[0]}, pulse {r.Fight.Strikes[1]}, charged {r.Fight.Strikes[2]}"); yield return new WaitForSeconds(0.5f); Application.Quit(0);
        }
        static void Put(ShepherdRoom r, float m) { var q = r.Fight.Squad; var p = q.At - r.Forward * m; p.y = r.T.Ground.SurfaceHeight(p.x, p.z); r.One.Move.Place(p, r.StartYaw); if (r.T.Camera) r.T.Camera.Yaw = r.StartYaw; }
        IEnumerator Take(string name) { yield return new WaitForEndOfFrame(); ScreenCapture.CaptureScreenshot(Path.Combine(folder, name + ".png")); yield return null; yield return null; }
    }
}
