"""Way-home rework: one table per seed from the run log (CWPROBE lines). python table62.py <log>"""
import re, sys
L = [re.sub(r'^.*?CWPROBE (\[[^]]*\] )?', '', l.rstrip()) for l in open(sys.argv[1], encoding='utf-8', errors='replace') if 'CWPROBE' in l]
grid, out, back, steep = {}, {}, {}, {}
for l in L:
    m = re.match(r'\s*1 GRID (\w+): .*?the way out ([\d.]+) m; back the same way: (YES|NO, refused at \(([-\d., ]+)\): (.*?)); the shortest way home (.*)$', l)
    if m: grid[m[1]] = (m[2], m[3], m[6]); continue
    m = re.match(r'\s*2 LINE (\w+) \(try (\d)\) OUT: (.*)$', l)
    if m: out.setdefault(m[1], []).append(m[3]); continue
    m = re.match(r'\s*2 LINE (\w+) \(try (\d)\) BACK: (.*)$', l)
    if m: back.setdefault(m[1], []).append(m[3]); continue
    m = re.match(r'\s*2 LINE (\w+) \(try (\d)\) STEEPEST on the way home walked: by his walk ([-\d.]+) deg .*?at \(([-\d., ]+)\)\)(.*?); the grid, back the same way: ([-\d]+) deg along .*?the steepest fall line it crosses (\d+) deg at \(([-\d., ]+)\)', l)
    if m: steep.setdefault(m[1], []).append((m[3], m[4], m[6], m[7], m[8])); continue
def cut(s): return re.sub(r'; warmth \d+, health \d+', '', s)
def walked_out(s):
    m = re.match(r'(there|NOT there: .*?); got ([\d.]+) m from home.*?walked ([\d.]+) m in (\d+) s', s)
    return f"{m[1] if m[1]=='there' else m[1][:160]}; {m[3]} m in {m[4]} s" if m else s[:160]
def walked_back(s):
    home = s.startswith('HOME'); w = re.search(r'walked ([\d.]+) m in (\d+) s; the grid', s)
    W = r'(died at \([^)]*\)|held at \([^)]*\) going to \([^)]*\) after \d+ STUCK lines|not there in time at \([^)]*\))'
    a, _, z = s.partition('; then the grid')
    words = re.findall(W, a); w2 = re.findall(W, z)
    det = re.search(r'then the grid.s detour from \(([^)]*)\): ([\d.]+) m by the grid, walked ([\d.]+) m in (\d+) s, (home|NOT home)', s)
    t = ('**HOME**' if home else '**NOT home**') + (' the same way' if 'the same way;' in s or s.endswith('the same way') else '')
    if words: t += '; the same way: ' + '; '.join(words)
    if det: t += f'; then the grid\'s way home from ({det[1]}): {det[2]} m [grid], walked {det[3]} m in {det[4]} s, {det[5]}' + (': ' + '; '.join(w2) if w2 else '')
    if w: t += f'; in all {w[1]} m in {w[2]} s'
    tc = re.search(r'touching ([^;]*);', s)
    if tc and not home: t += f'; touching {tc[1]}'
    return t
print('| line | way out [grid] | back the same way [grid, old step rule] | shortest home [grid] | out [walked] | back [walked] | steepest on the way home: walked / grid along / face crossed |')
print('|---|---|---|---|---|---|---|')
for d in ['E','NE','N','NW','W','SW','S','SE']:
    g = grid.get(d, ('-','-','-')); o = out.get(d, ['-']); b = back.get(d, ['-']); st = steep.get(d, [])
    s = '; '.join(f"{w} deg at ({a}){' **close to the cap**' if 45 <= float(w) < 50 else ' **at or over the cap**' if float(w) >= 50 else ''} / {ga} deg / {fl} deg at ({fa})" for (w,a,ga,fl,fa) in st)
    print(f"| {d} | {g[0]} m | {g[1].replace('|','/')} | {g[2]} | {' // '.join(walked_out(x) for x in o)} | {' // '.join(walked_back(x) for x in b)} | {s} |")
