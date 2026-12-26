# LD-FORTRESS-1: the 50 seeds added up. python daughter_sum.py <counts folder> [numbers.json]
import sys,json,glob; import numpy as np
F={int(f.replace('\\','/').split('/f')[-1][:-5]):json.load(open(f)) for f in glob.glob(sys.argv[1]+'/f*.json')}; NM={17:'The Cut',18:'Still Lake',27:'Great Step',28:'Lone Hill',37:'Closed Bowl',38:'Wind Gap',47:'White Table',48:'Long Spur'}; SP=('12 7 3 2','13 7 2 2','14 6 2 2'); print(len(F),'seeds'); O=dict(seeds=len(F)); q=lambda v:[round(float(np.percentile(v,p)),1) for p in(0,50,100)] if len(v) else None
for case in('level','25','35','40','45'):
    J={s:f[case] for s,f in F.items()}; o=O[case]={}; o['places_per_tier']={t:dict(least_mid_most=q([len(j[f'tier{t}']) for j in J.values()]),fortress=round(float(np.mean([sum(p[4] for p in j[f'tier{t}']) for j in J.values()])),1)) for t in(1,2,3,4)}; print('\n==',case,{t:(v['least_mid_most'],v['fortress']) for t,v in o['places_per_tier'].items()})
    for sp in SP:
        fit=[s for s in J if J[s][sp]['fits']]; P=[p for s in fit for p in J[s][sp]['pick']]; n=max(1,len(fit)); o[sp]=dict(fits=len(fit),fails=[s for s in J if s not in fit],eased=sum(p[3] for p in P),eased_seeds=sum(any(p[3] for p in J[s][sp]['pick']) for s in fit),forts_unasked=q([J[s][sp]['forts_unasked'] for s in fit]),forts=q([sum(p[4] for p in J[s][sp]['pick']) for s in fit]),forts_by_tier={t:round(sum(p[4] for p in P if p[0]//10==t)/n,1) for t in(1,2,3,4)}); print(sp,o[sp])
        if case=='level': o[sp]['most']=q([sum(j.get('most '+sp,[24])) for j in J.values()]); print('   most',o[sp]['most'])
        if sp!='14 6 2 2': continue
        T=o['types']={}
        for b in NM:
            for fo in(0,1):
                R=[p for p in P if p[0]==b and p[4]==fo]
                if R: T[NM[b]+(' F' if fo else ' C')]=r=dict(n=len(R),wall_climb=q([p[7] for p in R]),posts=q([p[6] for p in R]),slope=q([p[9] for p in R]),floors=q([p[10] for p in R]),over35=round(100*float(np.mean([p[12] for p in R]))),over25=round(100*float(np.mean([p[11] for p in R]))),wall_river_places=sum(p[13]>0 for p in R),shore_places=sum(p[14]>0 for p in R),cliff_places=sum(p[8]>0 for p in R)); print('  ',NM[b],'FC'[1-fo],r)
if len(sys.argv)>2: json.dump(dict(what='LD-FORTRESS-1, 12 km land in the LD tools, not the game',total=O,pick_columns='type,row,column,eased,fortress,drawing,posts m,wall climb m,cliff share of wall,mean slope,floors spread m,share of ground over 25 deg,over 35 deg,wall on river share,wall within 20 m of ice share',seeds={s:{c:{sp:dict(fits=f[c][sp]['fits'],pick=f[c][sp]['pick']) for sp in SP} for c in('25','35','40','45')} for s,f in sorted(F.items())}),open(sys.argv[2],'w'),separators=(',',':'))
