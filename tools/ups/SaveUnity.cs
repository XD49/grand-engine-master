// Saves every open scene that has a file path, then all assets. Never opens a Save As dialog.
using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine.SceneManagement;
if (EditorApplication.isPlaying) EditorApplication.isPlaying = false;
int n = 0;
for (int i = 0; i < SceneManager.sceneCount; i++) {
  var s = SceneManager.GetSceneAt(i);
  if (s.isDirty && !string.IsNullOrEmpty(s.path) && EditorSceneManager.SaveScene(s)) n++;
}
AssetDatabase.SaveAssets();
return "saved scenes: " + n;
