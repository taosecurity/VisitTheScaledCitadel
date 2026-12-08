"""Draw a top-down map of each level of the Scaled Citadel copy (2026-12-07).

Input: the builder's `level-maps.json` (written next to its report since 0.0.16): each level's walkable floor (the
game's navmesh triangles, which the builder also places everything on) and its marks: the Citadel Lift, the doors to
other levels, the way out, where you arrive, prayer groups, seating areas, every resident (Friendly and Hostile),
and room names taken from the game's own wall signs and terminals.
    python -I level_maps.py <level-maps.json> <output folder> <file name prefix>
Writes two PNGs per level, one for each Citadel Residents setting (Friendly, Hostile). Floors are shaded by height
(darker is higher), higher floors drawn over lower ones.
"""
import json
import math
import os
import sys
from PIL import Image, ImageDraw, ImageFont

src, outdir, prefix = sys.argv[1], sys.argv[2], sys.argv[3]
data = json.load(open(src, encoding='utf-8'))
try:
    F = lambda n: ImageFont.truetype('C:/Windows/Fonts/segoeui.ttf', n)
    B = lambda n: ImageFont.truetype('C:/Windows/Fonts/segoeuib.ttf', n)
    F(10)
except OSError:
    F = B = lambda n: ImageFont.load_default()

STYLE = {  # kind: (color, shape, legend)
    'lift': ((120, 40, 160), 'diamond', 'Citadel Lift'),
    'exit': ((190, 30, 30), 'star', 'way out to Dazra'),
    'door': ((200, 70, 40), 'square', 'door to another level'),
    'entry': ((30, 130, 60), 'triangle', 'where the stairs or doors bring you'),
    'prayer': ((230, 140, 20), 'circle', 'prayer group'),
    'seats': ((40, 110, 190), 'circle', 'seated audience'),
    'room': ((25, 25, 25), 'dot', 'room name (from a wall sign or terminal)'),
    'signpost': ((110, 110, 110), 'post', 'signpost (signs with arrows)'),
    'friendly': ((40, 150, 70), 'small', 'resident'),
    'zealot': ((200, 30, 30), 'small', 'Va\'ruun Zealot'),
    'phantom': ((140, 40, 170), 'small', 'Vortex Phantom'),
    'robot': ((90, 90, 90), 'small', 'robot'),
    'switch': ((230, 170, 0), 'square', 'Pod Room Lights lever'),
    'pod': ((30, 120, 220), 'small', 'soldier pod: opening it wakes a Vortex Phantom'),
}
VARIANTS = {   # Citadel Residents setting: the kinds left out
    'Friendly': {'zealot', 'phantom', 'robot'},
    'Hostile': {'friendly', 'prayer', 'seats'},
}


def kind_of(m):
    if m['kind'] != 'hostile':
        return m['kind']
    b = m['label'].lower()
    return 'phantom' if 'phantom' in b else 'robot' if any(w in b for w in ('robot', 'bot_', 'turret', 'modelb', 'modela', 'dropship')) else 'zealot'


LABELLED = {'lift', 'exit', 'door', 'entry', 'prayer', 'seats', 'room', 'signpost'}


def shade(z, z0, z1):
    t = 0.0 if z1 - z0 < 0.5 else (z - z0) / (z1 - z0)
    # low floors light sand, high floors deep slate
    a, b = (236, 226, 205), (120, 128, 150)
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3))


def draw_mark(d, kind, X, Y):
    col, shape, _ = STYLE[kind]
    r = 11
    if shape == 'small':
        d.ellipse([X - 5, Y - 5, X + 5, Y + 5], fill=col, outline=(255, 255, 255))
    elif shape == 'dot':
        d.ellipse([X - 3, Y - 3, X + 3, Y + 3], fill=col)
    elif shape == 'post':
        d.line([X, Y - 9, X, Y + 6], fill=col, width=2)
        d.polygon([(X, Y - 9), (X + 9, Y - 6), (X, Y - 3)], fill=col)
    elif shape == 'diamond':
        d.polygon([(X, Y - r - 3), (X + r + 3, Y), (X, Y + r + 3), (X - r - 3, Y)], fill=col, outline=(255, 255, 255))
    elif shape == 'square':
        d.rectangle([X - r + 2, Y - r + 2, X + r - 2, Y + r - 2], fill=col, outline=(255, 255, 255))
    elif shape == 'triangle':
        d.polygon([(X, Y - r - 2), (X + r, Y + r - 2), (X - r, Y + r - 2)], fill=col, outline=(255, 255, 255))
    elif shape == 'star':
        pts = []
        for k in range(10):
            rr = r + 4 if k % 2 == 0 else (r + 4) * 0.45
            a = -math.pi / 2 + k * math.pi / 5
            pts.append((X + rr * math.cos(a), Y + rr * math.sin(a)))
        d.polygon(pts, fill=col, outline=(255, 255, 255))
    else:
        d.ellipse([X - r, Y - r, X + r, Y + r], fill=col, outline=(255, 255, 255))


for (n, lv), (variant, leave_out) in [(a, v) for a in enumerate(data['levels'], 1) for v in VARIANTS.items()]:
    marks = [dict(m, kind=kind_of(m)) for m in lv['marks']]
    marks = [m for m in marks if m['kind'] not in leave_out]
    tris = lv['tris']
    xs = [v for t in tris for v in (t[0], t[3], t[6])]
    ys = [v for t in tris for v in (t[1], t[4], t[7])]
    zs = sorted(v for t in tris for v in (t[2], t[5], t[8]))
    x0, x1, y0, y1 = min(xs) - 4, max(xs) + 4, min(ys) - 4, max(ys) + 4
    z0, z1 = zs[len(zs) // 50], zs[-len(zs) // 50 - 1]   # ignore the odd stray triangle when shading
    S = min(1500 / (x1 - x0), 1150 / (y1 - y0))
    M, TOP, BOTTOM = 40, 70, 140
    W, H = int((x1 - x0) * S) + 2 * M, int((y1 - y0) * S) + TOP + BOTTOM
    px = lambda x, y: (M + (x - x0) * S, TOP + (y1 - y) * S)
    img = Image.new('RGB', (W, H), (250, 248, 244))
    d = ImageDraw.Draw(img)
    for t in sorted(tris, key=lambda t: (t[2] + t[5] + t[8]) / 3):
        z = max(z0, min(z1, (t[2] + t[5] + t[8]) / 3))
        c = shade(z, z0, z1)
        d.polygon([px(t[0], t[1]), px(t[3], t[4]), px(t[6], t[7])], fill=c, outline=c)
    # marks: symbols first, then labels in white boxes, nudged apart when they would overlap
    placed = []
    order = lambda m: (m['kind'] in LABELLED, -list(STYLE).index(m['kind']))
    for m in sorted(marks, key=order):
        X, Y = px(m['x'], m['y'])
        draw_mark(d, m['kind'], X, Y)
    for m in sorted([m for m in marks if m['kind'] in LABELLED], key=lambda m: list(STYLE).index(m['kind'])):
        X, Y = px(m['x'], m['y'])
        text = m['label']
        f = B(15) if m['kind'] == 'room' else F(13) if m['kind'] == 'signpost' else F(15)
        tw = d.textlength(text, font=f)
        lx, ly = X + 16, Y - 10
        if lx + tw > W - 5:
            lx = X - 16 - tw
        for _ in range(12):
            if any(abs(ly - py) < 22 and lx < qx + qw and qx < lx + tw for qx, py, qw in placed):
                ly += 22
            else:
                break
        placed.append((lx, ly, tw))
        d.rectangle([lx - 3, ly - 1, lx + tw + 3, ly + 20], fill=(255, 255, 255))
        d.text((lx, ly), text, font=f, fill=STYLE[m['kind']][0])
    name = lv['name'].replace('Scaled Citadel - ', '')
    counts = {k: sum(1 for m in marks if m['kind'] == k) for k in ('friendly', 'zealot', 'phantom', 'robot')}
    people = sum(counts.values())
    d.text((M, 18), f"Scaled Citadel copy: {name}  ({variant}: {counts['friendly']} standing residents)" if variant == "Friendly" else f"Scaled Citadel copy: {name}  (Hostile: {people} enemies)", font=B(26), fill=(30, 30, 30))
    d.text((M, 50), "Top-down, north up, drawn from the game's walk map (the floor you can walk on). Darker is higher.", font=F(15), fill=(80, 80, 80))
    # legend, scale bar, north arrow
    ly = H - 70
    lx = M
    for kind, (col, shape, label) in STYLE.items():
        if not any(m['kind'] == kind for m in marks):
            continue
        draw_mark(d, kind, lx + 10, ly + 10)
        d.text((lx + 26, ly), label, font=F(15), fill=(30, 30, 30))
        lx += 46 + int(d.textlength(label, font=F(15)))
        if lx > W - 300:
            lx, ly = M, ly - 26
    for i in range(6):
        c = shade(z0 + (z1 - z0) * i / 5, z0, z1)
        d.rectangle([M + i * 40, H - 40, M + i * 40 + 40, H - 24], fill=c)
    d.text((M + 250, H - 44), f"floor height {z0:.0f} m (light) to {z1:.0f} m (dark)", font=F(14), fill=(60, 60, 60))
    bar = 10 if (x1 - x0) < 120 else 20
    sx = W - M - bar * S
    d.line([sx, H - 30, W - M, H - 30], fill=(0, 0, 0), width=3)
    d.text((sx, H - 26), f"{bar} m", font=F(14), fill=(0, 0, 0))
    cx, cy = W - M - 20, 30
    d.polygon([(cx, cy - 18), (cx - 8, cy + 2), (cx + 8, cy + 2)], fill=(0, 0, 0))
    d.text((cx - 5, cy + 4), 'N', font=B(16), fill=(0, 0, 0))
    out = os.path.join(outdir, f"{prefix}-{n}-{name.replace(' ', '')}-{variant}.png")
    img.save(out)
    print('wrote', out, len(tris), 'triangles', len(marks), 'marks', counts)
