import json, os, glob, sys
from PIL import Image
from picks_src import SPEC
SP=sys.argv[1]; ROOT=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
meta={}
for d in ('cand','cand2','cand3'):
    for f in glob.glob(os.path.join(SP,d,'meta_*.json')):
        for r in json.load(open(f,encoding='utf-8')): meta[r['file']]=(d,r)
OWN=json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'own_sources.json')))
picks={}; rows=[]
for b,dest,cand,take in SPEC:
    if cand:
        d,r=meta[cand]; im=Image.open(os.path.join(SP,d,cand)).convert('RGB'); im.thumbnail((1100,1100)); im.save(os.path.join(ROOT,'refs',dest),quality=86)
        lic=r['lic']; tag=('CC0 · Cleveland Museum of Art' if 'Cleveland' in lic else 'Public domain · Wikimedia Commons')
        rows.append((b,dest,r['title'],r.get('artist',''),lic,r['page']))
    else:
        rn='raider5' in dest; tag='our own render' if rn else 'our own earlier round (AI concept)'; rows.append((b,dest,OWN[dest][0],'Grand Engine Master team','own work (own 3D render)' if rn else 'own work (AI-generated concept round)',OWN[dest][1]))
    picks.setdefault(b,[]).append((dest,take,tag))
open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'refs_picks.py'),'w',encoding='utf-8').write('PICKS = '+repr(picks)+'\n')
json.dump(rows,open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'sources_rows.json'),'w',encoding='utf-8'),indent=1,ensure_ascii=False)
print({k:len(v) for k,v in picks.items()})
