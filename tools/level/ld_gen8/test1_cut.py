# LDGEN2_DATA=<dump folder> python test1_cut.py <cut1.npz> : the land round the crash of seed 1, cut out of the round 8 km land, for test1.py
import sys; from check8 import *
d=load8('m','1'); c=d['cell']; sx,sz=d['start']; T=np.maximum(d['H'],d['ice'])-d['h0']; i,j=int(sz/c)-60,int(sx/c)-60; k=slice(i,i+121),slice(j,j+121); g=lambda k:(np.arange(k,k+121)+.5)*c
np.savez(sys.argv[1],z=g(i)-sz,x=g(j)-sx,T=T[k],W=d['W'][k],h0=d['h0'],start=np.array([sx,sz]))
