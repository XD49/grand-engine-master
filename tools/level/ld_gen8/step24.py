import sys,json,os,numpy as np; S=os.environ['S']; bio=sys.argv[1]; sys.argv=['x','a','b']; from biomes12 import field; from scipy.ndimage import map_coordinates
O=[]
for s in range(1,51):
    d=field('n',s); c=d['cell']
    for r in json.load(open(f'{S}/{bio}/near{s}.json')):
        if r['b']%100 not in(28,38): continue
        q=(np.arange(16)-7.5)*5/c; Y,X=np.meshgrid(r['at'][0]+q,r['at'][1]+q,indexing='ij'); h=map_coordinates(d['H'],[Y,X],order=1)
        for nm,l in(('median',np.median(h)),('mean',h.mean())): O.append((nm,r['b'],h.max()-l,l-h.min(),np.abs(h-l).sum()*25/2,s))
for nm in('median','mean'):
    for f,t in((lambda b:b<100,'eight'),(lambda b:b>99,'extra'),(lambda b:1,'all')):
        q=np.array([o[2:5] for o in O if o[0]==nm and f(o[1])])
        if len(q): print(bio,nm,t,len(q),np.median(q,0).round(1),q.max(0).round(1))
