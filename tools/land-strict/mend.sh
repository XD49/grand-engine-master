#!/bin/bash
# LAND-12K-HARD-1: makes (or checks) the rounded twins of the land code.
#   bash tools/land-strict/mend.sh           writes <name>.Strict.cs beside each plain land file
#   bash tools/land-strict/mend.sh --check   writes nothing; exit 0 only if every twin is up to date and no float step is left unrounded
# Needs only the Unity 6000.6.10f1 install (its own .NET 8 and Roslyn). Nothing is downloaded. The tool is built into a temp folder.
set -e
U="${UNITY_DATA:-C:/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Data}"
REF="$U/DotNetSdk/packs/Microsoft.NETCore.App.Ref/8.0.21/ref/net8.0"; ROS="$U/DotNetSdk/sdk/8.0.318/Roslyn/bincore"; DN="$U/DotNetSdk/dotnet.exe"
HERE="$(cd "$(dirname "$0")" && pwd)"; ROOT="$(cd "$HERE/../.." && pwd)"; T="$ROOT/GrandEngine/Assets/_Survival/Terrain"; WD="$ROOT/GrandEngine/Assets/_Survival/World"
B="${TMPDIR:-/tmp}/land-strict-bin"; mkdir -p "$B"; cp "$ROS/Microsoft.CodeAnalysis.dll" "$ROS/Microsoft.CodeAnalysis.CSharp.dll" "$ROS/System.Collections.Immutable.dll" "$ROS/System.Reflection.Metadata.dll" "$B/" 2>/dev/null || true
echo '{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"8.0.0"}}}' > "$B/rw.runtimeconfig.json"
A=(); for f in "$REF"/*.dll; do A+=("-r:$f"); done
"$DN" "$ROS/csc.dll" -nologo -nostdlib -optimize+ -nowarn:1701,1702 "-out:$B/rw.dll" "${A[@]}" "-r:$B/Microsoft.CodeAnalysis.dll" "-r:$B/Microsoft.CodeAnalysis.CSharp.dll" "$HERE/rw.cs"
# the files that make the land's numbers (rewritten), then the files only needed to compile them
LAND=("$T/ValleyMap.cs" "$T/ValleyMapNet.cs" "$T/ValleyNet.cs" "$WD/Noise.cs" "$T/LandStamps.cs" "$T/TerrainGen.cs" "$T/DeadForest.cs")
REST=("$T/Land12k.cs" "$ROOT/GrandEngine/Assets/_Survival/Core/GroundData.cs" "$T/TerrainSettings.cs" "$T/SM.cs" "$HERE/stub.cs")
REFS="$REF;$U/Managed/UnityEngine/UnityEngine.CoreModule.dll"
if [ "$1" = "--check" ]; then "$DN" exec "$B/rw.dll" "$REFS" --check "${LAND[@]}" -- "${REST[@]}"; exit $?; fi
O="$B/out"; rm -rf "$O"; mkdir -p "$O"; "$DN" exec "$B/rw.dll" "$REFS" "$O" "${LAND[@]}" -- "${REST[@]}"
for f in "$O"/*.Strict.cs; do n="$(basename "$f")"; case "$n" in Noise.*) cp "$f" "$WD/$n";; *) cp "$f" "$T/$n";; esac; done
echo "twins written; now run: bash tools/land-strict/mend.sh --check"
