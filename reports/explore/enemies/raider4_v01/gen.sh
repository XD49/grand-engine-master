#!/bin/bash
cd "D:/Game Dev/Dopamine Factory/reports/explore/enemies/raider4_v01"
gen(){ n="$1"; p="$2"; [ -f "full/$n.png" ] && return; d="tmp_$n"; rm -rf "$d"; tripo generate text-to-image "$p" --model seedream_v5 -o "$d" --yes --quiet --no-open --json > "$d.log" 2>&1; f=$(find "$d" tripo-out -name "*.png" -newer prompts.txt 2>/dev/null | head -1); [ -n "$f" ] && cp "$f" "full/$n.png" && rm -rf "$d"; }
while IFS='|' read -r n p; do gen "$n" "$p" & sleep 2; done < prompts.txt
wait
python - <<'PY'
from PIL import Image
import glob,os
fs=sorted(glob.glob("full/*.png")); ims=[]
for f in fs:
    im=Image.open(f).convert("RGB"); im.thumbnail((1100,1100)); im.save(os.path.basename(f)[:-4]+".jpg",quality=86); t=im.copy(); t.thumbnail((460,460)); ims.append(t)
if ims:
    W=460*3; H=460*((len(ims)+2)//3); s=Image.new("RGB",(W,H),(10,10,12))
    for i,t in enumerate(ims): s.paste(t,((i%3)*460,(i//3)*460))
    s.save("sheet.jpg",quality=85)
print(len(fs),"pictures")
PY
ls full; tail -c 300 tmp_*.log 2>/dev/null
