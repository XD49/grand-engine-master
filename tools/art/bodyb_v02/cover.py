import bpy, numpy as np, sys
bpy.ops.wm.open_mainfile(filepath="D:/Game Dev/Dopamine Factory/ArtSource/Characters/AnimCheck/BodyB/BodyB_v01.blend")
tris=[]
for on in ["Body_B","Pack_A2b"]:
    me=bpy.data.objects[on].data; uv=me.uv_layers.active.data
    print(on,"mats",[m.name if m else None for m in me.materials])
    for p in me.polygons:
        L=[uv[i].uv[:] for i in p.loop_indices]
        if on=="Body_B" and all(0.667<=u<=0.733 and 0.267<=v<=0.329 for u,v in L): continue
        for k in range(1,len(L)-1): tris.append((L[0],L[k],L[k+1]))
np.save(sys.argv[-1]+"/tris.npy",np.array(tris))
