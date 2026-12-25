"""Count the error, exception and assert lines in a Unity log: each different line once, with its count. Private details scrubbed."""
import os, re, sys, collections
PAT = re.compile(r'error|exception|assert', re.I)
SKIP = re.compile(r'^\s*(UnityEngine\.|at |\(Filename|GE\.Survival\..*\(at |System\.)')
def scrub(s):
    s = re.sub(r'C:[\\/]Users[\\/][^\\/\s]+', 'C:/Users/<user>', s)
    me = os.environ.get('USERNAME', '')
    if me: s = re.sub(re.escape(me) + r'\w*', '<user>', s, flags=re.I)
    s = re.sub(r'LicenseClient-\w+', 'LicenseClient-<user>', s)
    s = re.sub(r'[\w.+-]+@[\w-]+\.[\w.]+', '<email>', s)
    return s
def count(path):
    c = collections.Counter()
    last = ''; seen_last = False
    for line in open(path, encoding='utf-8', errors='replace'):
        line = line.rstrip('\n')
        if re.match(r'^\s*UnityEngine\.Debug:(LogError|LogException|LogAssertion|Assert)', line):
            if last and not seen_last: c['[logged as ' + line.strip().split(':')[1].split(' ')[0] + '] ' + scrub(last.strip())[:280]] += 1; seen_last = True
            continue
        if SKIP.match(line) or not line.strip(): continue
        last, seen_last = line, False
        if PAT.search(line): c[scrub(line.strip())[:300]] += 1; seen_last = True
    return c
if __name__ == '__main__':
    for p in sys.argv[1:]:
        c = count(p); print(f"== {p.split('/')[-1]}: {sum(c.values())} lines, {len(c)} different")
        for l, n in c.most_common(): print(f"  {n:5d}  {l}")
