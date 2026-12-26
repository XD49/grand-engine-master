# LD-SOUND-LAND-1 c: the same land code on .NET and on Unity's Mono, fingerprints side by side. bash two_runtimes.sh <folder with Noise.cs ValleyNet.cs Program.cs, r.rsp (.NET references) and dump.runtimeconfig.json> <seeds...>
cd "$1"; shift; U="C:/Program Files/Unity/Hub/Editor/6000.6.10f1/Editor/Data"; DN="$U/DotNetSdk/dotnet.exe"; L="$U/MonoBleedingEdge/lib/mono/4.5"; CSC="$U/DotNetSdk/sdk/8.0.318/Roslyn/bincore/csc.dll"; O="-nologo -noconfig -nostdlib -o+ -langversion:latest"
printf '/r:"%s/mscorlib.dll"\n/r:"%s/System.dll"\n/r:"%s/System.Core.dll"\n' "$L" "$L" "$L" > m.rsp; mkdir -p net mono
"$DN" "$CSC" $O -out:dump.dll @r.rsp Noise.cs ValleyNet.cs Program.cs; "$DN" "$CSC" $O -out:dumpm.exe @m.rsp Noise.cs ValleyNet.cs Program.cs
export REFUSE=1 TRIES=5 OPEN=2 CROWN=1 NEAR=2500 FRONT=0.2 SEES=300 LEVEL=17 POCKET=0.15 FORM=1 KS=1.5; A="n 5200 12000 1224 750 1410 1700"
for s in "$@"; do "$DN" exec dump.dll net $A $s; "$U/MonoBleedingEdge/bin/mono.exe" dumpm.exe mono $A $s; done
