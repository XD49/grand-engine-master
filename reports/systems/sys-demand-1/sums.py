# SYS-DEMAND-1 sums. Loads from SYS-VEHICLE-1 3b and 4b. Crawler rack 12 loads. Land 8 km wide, so the edge is 4 km from the middle.
F=dict(logs=(.5,8,2.5),coal=(1,4,10),oil=(1.5,8/3,15)) # crawler km a load, loads a night out, turret min a load
for out in (2.2,4):
    for n,(km,night,_) in F.items():
        u=2*out/km+night; print(f"crawler {out} km out and back + 1 night, {n}: {u:.1f} loads, room left {12-u:.1f} of 12")
for n,(_,_,t) in F.items(): print(f"turret, 10 min night, {n}: {10/t:.1f} loads; three turrets {30/t:.1f}")
print("4 logs a night, of a 6-log tree:",round(4/6,2))
