# build_real.sh <name> <srcdir> <prog2> [extra sources] : as build2.sh, but Mathf, Vector2, Vector3, Rect, Color come from Unity's own UnityEngine.CoreModule.dll
U="C:/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Data"; REF="$U/DotNetSdk/packs/Microsoft.NETCore.App.Ref/8.0.21/ref/net8.0"; CSC="$U/DotNetSdk/sdk/8.0.318/Roslyn/bincore/csc.dll"; L="$U/MonoBleedingEdge/lib/mono/4.5"; UE="$U/Managed/UnityEngine/UnityEngine.CoreModule.dll"
mkdir -p out; A=(); for f in "$REF"/*.dll; do A+=("-r:$f"); done; SRC=(stub_real.cs prog.cs $3 $4); for f in $2/*.cs; do case "$f" in *Gate.cs|*NetJobs.cs) ;; *) SRC+=("$f");; esac; done
"$U/DotNetSdk/dotnet.exe" "$CSC" -nologo -nostdlib -langversion:9 -optimize+ -nowarn:0649,0414,0169,0108,0660,0661,0436 -out:out/$1.dll "${A[@]}" "-r:$UE" "${SRC[@]}" 2>&1 | grep -v ": warning" | head -30
"$U/DotNetSdk/dotnet.exe" "$CSC" -nologo -noconfig -nostdlib -langversion:9 -optimize+ -nowarn:0649,0414,0169,0108,0660,0661,0436 -out:out/$1.exe "-r:$L/mscorlib.dll" "-r:$L/System.dll" "-r:$L/System.Core.dll" "-r:$L/Facades/netstandard.dll" "-r:$UE" "${SRC[@]}" 2>&1 | grep -v ": warning" | head -30
cp -n "$UE" out/ 2>/dev/null
cat > out/$1.runtimeconfig.json <<'J'
{"runtimeOptions":{"tfm":"net8.0","framework":{"name":"Microsoft.NETCore.App","version":"8.0.0"}}}
J
ls -la out | grep "$1\."
