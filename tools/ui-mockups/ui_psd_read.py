"""Reads the Photoshop file the director saved and prints where every layer is now, and what changed.
   python ui_psd_read.py <his file.psd> [1_screen_v3.psd | 2_map_on_M_v3.psd | 3_open_pack_v3.psd | the older ones, with _v2 or nothing]
   The second name says which of our files it started as. Left out: the one whose layer names fit best.
   Writes <his file>_spec.json and <his file>_changes.md beside his file. Layers are matched by name."""
import json
import os
import sys
from psd_tools import PSDImage

BASE = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'reports/ui/ui-psd-1/positions.json')


def rows(psd):
    out = []

    def walk(g, path, on):
        for l in g:
            if l.is_group():
                walk(l, f'{path}/{l.name}' if path else l.name, on and l.visible)
                continue
            r = dict(group=path, name=l.name, left=l.left, top=l.top, width=l.width, height=l.height, shown=bool(on and l.visible), kind=l.kind, order=len(out))
            if l.opacity != 255:
                r['opacity'] = round(l.opacity / 2.55)
            if l.blend_mode.name != 'NORMAL':
                r['blend'] = l.blend_mode.name.lower()
            if l.kind == 'type':
                r['text'] = l.text
            if l.has_mask():
                r['mask'] = True
            if l.has_effects():
                r['effects'] = [type(e).__name__ for e in l.effects]
            out.append(r)
    walk(psd, '', True)
    return out


def main(file, base=None):
    psd = PSDImage.open(file)
    now, all_ = rows(psd), json.load(open(BASE, encoding='utf8'))
    names = {r['name'] for r in now}
    base = base or max(all_, key=lambda k: len(names & {r['name'] for r in all_[k]}) / (len(names) + len(all_[k])))
    was = {r['name']: r for r in all_[base]}
    seen, lines, same = set(), [], 0
    if (psd.width, psd.height) != (1920, 1080):
        lines.append(f'- THE CANVAS IS {psd.width} x {psd.height}, not 1920 x 1080. All numbers are on his canvas.')
    for r in now:
        o = was.get(r['name'])
        if o is None or r['name'] in seen:
            lines.append(f"- NEW: {r['group']} / {r['name']} ({r['kind']}) at {r['left']}, {r['top']}, size {r['width']} x {r['height']}")
            continue
        seen.add(r['name'])
        c = []
        if (o['left'], o['top']) != (r['left'], r['top']):
            c.append(f"at {o['left']}, {o['top']} -> {r['left']}, {r['top']} (moved {r['left'] - o['left']:+d}, {r['top'] - o['top']:+d})")
        if (o['width'], o['height']) != (r['width'], r['height']):
            c.append(f"size {o['width']} x {o['height']} -> {r['width']} x {r['height']}")
        if o['shown'] != r['shown']:
            c.append('now shown' if r['shown'] else 'now hidden')
        if o['group'] != r['group']:
            c.append(f"group {o['group']} -> {r['group']}")
        c += [f'{k} {r[k]}' for k in ('opacity', 'blend', 'text', 'mask', 'effects') if k in r]
        if c:
            lines.append(f"- {r['name']}: " + '; '.join(c))
        else:
            same += 1
    lines += [f'- DELETED OR RENAMED: {n}' for n in was if n not in seen]
    keep = [r['name'] for r in now if r['name'] in seen]
    if keep != [r['name'] for r in all_[base] if r['name'] in seen]:
        lines.append('- The order of the layers has changed. The json has the new order.')
    table = ['', '## Every layer now', '', '| Group | Layer | Left | Top | Width | Height | Shown |', '|---|---|---|---|---|---|---|'] + [
        f"| {r['group']} | {r['name']} | {r['left']} | {r['top']} | {r['width']} | {r['height']} | {'yes' if r['shown'] else 'hidden'} |" for r in now]
    text = '\n'.join([f'# {os.path.basename(file)}, against our {base}', '', f'{same} layers have not changed.', ''] + (lines or ['- Nothing changed.']) + table)
    stem = os.path.splitext(file)[0]
    open(stem + '_changes.md', 'w', encoding='utf8').write(text + '\n')
    json.dump(now, open(stem + '_spec.json', 'w', encoding='utf8'), indent=1)
    print(text)


if __name__ == '__main__':
    main(*sys.argv[1:3])
