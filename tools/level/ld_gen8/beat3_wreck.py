# LD-BEAT-3, the wreck: does he find it when its own debris lies round it, or when a tall tail stands by it? python beat3_wreck.py <folder f2> <folder ws> <seed>
import sys; a_=sys.argv; sys.argv=['b',a_[1],a_[2],'none']; sys.path.insert(0,'tools/level/ld_gen8')
import beat3; from beat3 import *
s=int(a_[3]); L=Land1(s); new,_=fixed(s); P,G=new[0][:2],new[1][:2]; T=rule(L,new); W,_=lines(L)
full=rule(L,new,p=1.); near=[x for x in full if np.hypot(x[0]-G[0],x[1]-G[1])<270]; TORN=['slice','fin','nose','wing']; D=[x for x in T if np.hypot(x[0]-G[0],x[1]-G[1])>=270]+[(x[0],x[1],TORN[i%4]) for i,x in enumerate(sorted(near,key=lambda q:np.hypot(q[0]-G[0],q[1]-G[1])))]
def show(n,T_): print(s,n,'things',len(T_),'torn near',len(near),'share',round(total(measure(L,W,new+T_,180))[0],2),'any way',wander(L,T_,P,G),'uphill',wander(L,T_,P,G,up=True),flush=True)
show('rule',T); show('debris',D); K['wreck']=(6.3,'man','block-out'); show('tail by it',T); show('debris and tail',D)
