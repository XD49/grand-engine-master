using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace GE.Survival.Shepherd.Room
{
    // THE ROOM'S GAME LOOKS AT ITSELF: started with -roomShot <folder> it takes four pictures, writes what it found to its log and ends. So a build is seen running before anybody plays it. Without the word it does nothing.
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
            Put(r, 5f); float until = Time.time + 12f; while (q.Combo.Phase != SwingPhase.Strikes && Time.time < until) yield return null; yield return new WaitForSeconds(0.2f); yield return Take("4_swings");
            Debug.Log($"ROOMSHOT done: sees him {q.Fights}, {blows} blows in 9 s, {q.Rollers.Count} rollers, swings {q.State == ShepherdState.Swings}"); yield return new WaitForSeconds(0.5f); Application.Quit(0);
        }
        static void Put(ShepherdRoom r, float m) { var q = r.Fight.Squad; var p = q.At - r.Forward * m; p.y = r.T.Ground.SurfaceHeight(p.x, p.z); r.One.Move.Place(p, r.StartYaw); if (r.T.Camera) r.T.Camera.Yaw = r.StartYaw; }
        IEnumerator Take(string name) { yield return new WaitForEndOfFrame(); ScreenCapture.CaptureScreenshot(Path.Combine(folder, name + ".png")); yield return null; yield return null; }
    }
}
