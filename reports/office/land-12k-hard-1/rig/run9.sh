# run9.sh <off|on> : seeds 1 to 8; the game's land code as it is ("plain") and after the rounding tool ("mended"),
# both built against Unity's own UnityEngine.CoreModule.dll; on .NET 8 and on Unity's Mono (default, no inlining, all optimisations)
U="C:/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Data"; M="$U/MonoBleedingEdge/bin/mono.exe"; D="$U/DotNetSdk/dotnet.exe"; SET="D:/Game Dev/Grand Engine Master/GE-fable-office/GrandEngine/Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset"
mkdir -p r_net r_mono
for s in 1 2 3 4 5 6 7 8; do
  echo "plain	$("$D" exec out/t12r.dll "$SET" $1 r_net $s 2>&1 | grep -v "^Can't")"
  echo "plain	$("$M" out/t12r.exe "$SET" $1 r_mono $s 2>&1 | grep -v "^Can't")"
  echo "plain-noinline	$("$M" -O=-inline out/t12r.exe "$SET" $1 - $s 2>&1 | grep -v "^Can't")"
  echo "mended	$("$D" exec out/t12u.dll "$SET" $1 - $s 2>&1 | grep -v "^Can't")"
  echo "mended	$("$M" out/t12u.exe "$SET" $1 - $s 2>&1 | grep -v "^Can't")"
  echo "mended-noinline	$("$M" -O=-inline out/t12u.exe "$SET" $1 - $s 2>&1 | grep -v "^Can't")"
  echo "mended-O=all	$("$M" -O=all out/t12u.exe "$SET" $1 - $s 2>&1 | grep -v "^Can't")"
done
