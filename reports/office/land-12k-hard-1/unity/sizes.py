# how far the Unity editor's ground (plain code, Release) lies from the .NET ground (= the mended ground on every runtime), per seed
import array, math, sys
def load(p):
    a = array.array('f'); a.frombytes(open(p,'rb').read()); return a
U, D = sys.argv[1], sys.argv[2]
for mode in ('off','on'):
    print(f"\nland12k {mode.upper()}: Unity editor (Mono, plain code) against .NET; near = 1 m grid 1024 m round the start, far = 16 m grid over the whole net, water = water level on the near grid")
    for seed in range(1,9):
        for name in ('near','far','water'):
            a = load(f"{U}/{mode}_s{seed}_{name}.f32"); b = load(f"{D}/{mode}_s{seed}_{name}.f32"); n = int(round(math.sqrt(len(a))))
            diff = 0; mx = 0.0; at = -1; s = 0.0; h = [0]*6; flips = 0
            for i in range(len(a)):
                x = a[i]; y = b[i]
                if x != y:
                    if x != x and y != y: continue
                    d = abs(x - y); diff += 1; s += d
                    if d > mx: mx = d; at = i
                    h[0 if d < 1e-4 else 1 if d < 1e-3 else 2 if d < 1e-2 else 3 if d < 0.1 else 4 if d < 1 else 5] += 1
            where = ""
            if at >= 0:
                cx, cz = at % n, at // n; step = 1 if name != 'far' else 16
                where = f"at {'x' if name!='far' else 'net x'} {cx*step - (512 if name!='far' else 0)} m, z {cz*step - (512 if name!='far' else 0)} m ({a[at]:.5f} / {b[at]:.5f})"
            print(f"  seed {seed} {name:5}: {100.0*diff/len(a):6.2f} % of {len(a)} points differ; largest {mx*1000:8.3f} mm {where}; mean {1000*s/max(1,diff):.4f} mm; <0.1mm {h[0]}, <1mm {h[1]}, <1cm {h[2]}, <10cm {h[3]}, <1m {h[4]}, more {h[5]}")
