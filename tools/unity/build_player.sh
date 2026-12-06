#!/usr/bin/env bash
# Coder 2 (2026-12-06): build the Windows player from the open editor WITHOUT hanging.
# Usage (Git Bash, repo root, UNITY_PROJECT_PATH set to the GrandEngine folder):
#   ./tools/unity/build_player.sh [out_dir]          default out_dir: Builds/Player
#
# Why: BuildPipeline.BuildPlayer called straight from `unity command script eval` hangs at BuildPlayerDataGenerator /
# TypeDb-All.json (bee_backend and dotnet idle, 0 CPU): the eval holds the editor's main thread for the whole build, and
# the build's Bee step waits on the editor. Queued with EditorApplication.delayCall the eval returns at once and the
# build runs on the editor's own tick: 3.5 min, Succeeded (Coder 2 laptop, 2026-12-06). See
# reports/Coder 2 - Player build hang v01.md.
set -u
out="${1:-Builds/Player}"
root="$(cd "$(dirname "$0")/../.." && pwd)"
case "$out" in /*|?:*) ;; *) out="$root/$out" ;; esac
command -v cygpath >/dev/null && out="$(cygpath -m "$out")" # C# needs D:/..., not Git Bash's /d/...
res="$out/build_result.txt"
mkdir -p "$out"; rm -f "$res"
exe="$out/GrandEngine.exe"
unity command script eval "UnityEditor.EditorApplication.delayCall += () => {
  string res = @\"$res\";
  try {
    var o = new UnityEditor.BuildPlayerOptions {
      scenes = System.Array.ConvertAll(System.Array.FindAll(UnityEditor.EditorBuildSettings.scenes, s => s.enabled), s => s.path),
      locationPathName = @\"$exe\", target = UnityEditor.BuildTarget.StandaloneWindows64, options = UnityEditor.BuildOptions.None };
    var r = UnityEditor.BuildPipeline.BuildPlayer(o);
    System.IO.File.WriteAllText(res, r.summary.result + \" \" + r.summary.totalTime + \" errors \" + r.summary.totalErrors);
  } catch (System.Exception e) { System.IO.File.WriteAllText(res, \"Exception \" + e.Message); }
}; return \"queued\";" --timeout 30 || { echo "could not queue the build"; exit 1; }
echo "build queued -> $exe (waiting up to 30 min)"
for i in $(seq 1 180); do
  if [ -f "$res" ]; then cat "$res"; echo; grep -q "^Succeeded" "$res" && exit 0 || exit 1; fi
  sleep 10
done
echo "no result after 30 min"; exit 1
