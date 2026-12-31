"""The Merchant's Journal as it lies on the desk, one binding for each town in which it is opened: lake blue with waves, amber and gold for Amberlake,
red lacquer with plum blossom, jade and gold for Plumhollow. The whole stage is painted, 640 x 360 dots; the pages of the game are laid on its sheet.
    python3 journal.py [amber|plum] [out.png]    a look at it
    python3 journal.py pack                      writes Journal.png/.txt"""
import math, os, random, sys
from PIL import Image, ImageDraw
import kit, longblue, vista as v, lantern_coach as coach
from clay import noise
from deepfish import S, curve
from forge import Fine, Light
from hollow import AMBER, BLUE, DARKWOOD, GILT, GLOW, JADE, LEAF, MARBLE, PLUM, RED, WHITE, blossom, hexa, put
from kit import b, l, mix, o, poly
from story import small
from vista import clip, hx, lerp
from voyage import cut, lay

W, H = 640, 360
parts = {}
BOOK, SHEET, PLATE = (58, 22, 582, 350), (92, 106, 548, 298), (206, 50, 434, 78)      # x0, y0, x1, y1
SEALS = [(320 + (i - 2) * 31, 323) for i in range(5)]
GOLD, OLDGOLD = S('ffc542', '7a3014', 'fff8cc'), S('e09a34', '5c2412', 'ffe290')
SHINE = Light(rim='fff2b8', side=(.8, -.35), strength=.9, key=1.0, amb=.44, ink=.30)
THEMES = dict(
    amber=dict(desk='1a0d18 2c1620 44222a 5c3230 744238 8c5642', cover='0a1032 101c4c 18306c 224c8e 3a74b4 6cacd8', line='6cacd8', gem=S('ff8420', '7a1408', 'ffd870'), plate='0c1440 14265c 1e3c7c', cloth='1c3a78 2a5a9c 4a8cc4', cord='ffb43c', sheet='d8b078 eccc94 f8e2b4 fdeecb fff6de'),
    plum=dict(desk='180a14 2a101c 401a24 58262a 703630 8a4c3a', cover='2c0818 4c1024 761c30 a03038 c85048 ec8a6a', line='f0a878', gem=S('48c094', '0c3c40', 'e0ffe4'), plate='0c2c30 14464a 1e6460', cloth='1c6563 2f8c74 5fb68c', cord='f0a0b8', sheet='d8b078 eccc94 f8e2b4 fdeecb fff6de'))


def keep(name, im=None, px=None, py=None): im = im or kit.im; parts[name] = (im, im.width / 2 if px is None else px, im.height / 2 if py is None else py, False)


def on(im): kit.im = im; kit.d = ImageDraw.Draw(im); return im.load()


def edge(x, y, box, r):
    """How deep a dot lies inside a box with round corners."""
    x0, y0, x1, y1 = box; dx, dy = min(x - x0, x1 - 1 - x), min(y - y0, y1 - 1 - y)
    return r - math.hypot(r - dx, r - dy) if dx < r and dy < r else min(dx, dy)


def glow(im, x, y, r, col, strength=.5, steps=7):
    """Lamplight on what lies round about, in rings."""
    px = im.load(); c = hx(col)
    for j in range(max(0, int(y - r)), min(im.height, int(y + r) + 1)):
        for i in range(max(0, int(x - r)), min(im.width, int(x + r) + 1)):
            d = math.hypot(i - x, (j - y)) / r
            if d < 1 and px[i, j][3]: k = int((1 - d) ** 1.6 * steps + noise(i * .9, j * .9, 3) * .8) / steps * strength; p = px[i, j]; px[i, j] = tuple(min(255, int(a + (255 - a) * k * e / 255)) for a, e in zip(p[:3], c)) + (255,)


def spiral(x, y, r, turns, a0, way=1, thick=2.6, n=30):
    """A scroll: from its open end into its eye."""
    out = []
    for i in range(n + 1): t = i / n; a = a0 + way * t * turns * math.tau; k = r * (1 - t) ** .8 + .6; out.append((x + math.cos(a) * k, y + math.sin(a) * k, thick * (1 - .45 * t)))
    return out


# ---- the desk and the cover --------------------------------------------------------------------------------------------------------------------------
def waves(x, y, R=11):
    """Scales of water, one row behind the other: how near a dot is to a line of them."""
    row = math.floor(y / (R * .5)); best = 9
    for r in range(row, row + 4):
        cy = r * R * .5 + R * .5; cx = (round((x - (r % 2) * R) / (2 * R)) * 2 * R + (r % 2) * R); d = math.hypot(x - cx, y - cy)
        if d <= R: best = min(abs(d - R), abs(d - R * .66), abs(d - R * .33)); hit = d; return best, hit / R
    return best, 1


def lattice(x, y, s=22):
    """Lozenges with a flower in every other one."""
    u, w = (x + y * 1.6) / s, (x - y * 1.6) / s; d = min(abs(u - round(u)), abs(w - round(w))) * s * .53; return d, (math.floor(u) + math.floor(w)) % 2, ((math.floor(u) + math.floor(w) + 1) * s / 2, (math.floor(u) - math.floor(w)) * s / 3.2)


def cover(im, T, kind):
    px = on(im); R = v.ramp(T['cover']); x0, y0, x1, y1 = BOOK
    for y in range(y0, min(H, y1 + 12)):                      # its shadow on the wood
        for x in range(x0 - 4, x1 + 12):
            d = edge(x - 5, y - 8, BOOK, 16)
            if d > -5 and edge(x, y, BOOK, 14) < 0: p = px[x, y] if 0 <= x < W else None; p and px.__setitem__((x, y), tuple(int(c * (.42 if d > 0 else .66)) for c in p[:3]) + (255,))
    flowers = []
    for y in range(y0, y1):
        for x in range(x0, x1):
            d = edge(x, y, BOOK, 14)
            if d < 0: continue
            if d < 1: c = hx('1a0c1c')
            elif d < 6: lit = (x - x0 < 14 or y - y0 < 14); c = hx(GILT[(4, 5, 4, 3, 2)[int(d) - 1]] if lit else GILT[(3, 4, 3, 2, 1)[int(d) - 1]])
            elif d < 7: c = hx('1a0c1c')
            elif 12 <= d < 13.2: c = hx(GILT[3])
            elif 13.2 <= d < 14.4: c = hx('140a1e')
            else:
                k = 2.1 + (noise(x / 34, y / 26, 5) - .5) * 1.2 - (x + y - 320) / 700
                if d >= 14.4:
                    if kind == 'amber': near, t = waves(x, y); k += (1.35 if near < .8 else 0) + (.5 - t) * .7
                    else:
                        near, odd, mid = lattice(x, y); k += 1.3 if near < .8 else 0
                        if odd: flowers.append((round(mid[0]), round(mid[1])))
                else: k += .5
                c = tuple(R[int(clip(k, 0, 5.99))])
            px[x, y] = c[:3] + (255,)
    for q in set(flowers):
        if all(edge(q[0] + a, q[1] + e, BOOK, 14) > 16 for a in (-5, 5) for e in (-5, 5)): blossom(q[0], q[1], 4, (T['cover'].split()[3], T['cover'].split()[4]), GILT[3])


def paper(im, T, kind):
    """The open sheet: a stack of leaves in a gilded frame, on the top one a wash of the town."""
    px = on(im); x0, y0, x1, y1 = SHEET; P = v.ramp(T['sheet'])
    for i, c in ((7, '140a1e'), (6, GILT[2]), (5, GILT[4]), (4, GILT[5]), (3, GILT[3]), (2, GILT[1]), (1, '3a1c1e')): b(x0 - i, y0 - i, x1 - x0 + 2 * i, y1 - y0 + 2 * i + (0 if i > 0 else 0), c)
    for i in range(3): b(x0, y1 - 3 + i, x1 - x0, 1, ('c89a60', 'f2d8a4', 'b07e48')[i]); b(x1 - 3 + i, y0, 1, y1 - y0, ('c89a60', 'f2d8a4', 'b07e48')[i])
    wash = town(kind)
    for y in range(y0, y1 - 3):
        for x in range(x0, x1 - 3):
            d = min(x - x0, y - y0, x1 - 4 - x, y1 - 4 - y); g = noise(x / 3.1, y / 2.3, 4) * .5 + noise(x / 40, y / 30, 8) * .5; t = .80 + (g - .5) * .55 - (.40 if d < 1 else .22 if d < 4 else .10 if d < 9 else 0) * (.7 + g * .6); c = P[int(clip(t, 0, .999) * 5)][:3]
            w = wash.getpixel((x - x0, y - y0)) if wash else (0, 0, 0, 0)
            if w[3]: c = lerp(c, w[:3], w[3] / 255)
            px[x, y] = tuple(c) + (255,)
    for sx, sy in ((1, 1), (-1, 1), (1, -1), (-1, -1)):       # a thin line that ends in curls at the corners
        X = x0 + 5 if sx > 0 else x1 - 9; Y = y0 + 5 if sy > 0 else y1 - 9
        for q in (spiral(X + sx * 9, Y + sy * 5, 5, 1.1, math.pi if sx > 0 else 0, sx * sy, 1), spiral(X + sx * 5, Y + sy * 9, 5, 1.1, -math.pi / 2 if sy > 0 else math.pi / 2, -sx * sy, 1)): l([p[:2] for p in q], 'd6a25a', 1)
    for a in range(x0 + 22, x1 - 26): (a // 3) % 2 or [b(a, y, 1, 1, 'e2b878') for y in (y0 + 5, y1 - 9)]


def town(kind):
    """The roofs of the place in thin brown ink, low on the sheet."""
    w, h = SHEET[2] - SHEET[0] - 3, SHEET[3] - SHEET[1] - 3; im = Image.new('RGBA', (w, h)); q = random.Random(3)
    if kind == 'amber':
        T = cut('World'); row = [('lighthouse-0', 432, .42), ('house', 34, .42), ('home1', 78, .40), ('shop_Seed', 116, .38), ('home3', 158, .40), ('b_SV004', 206, .40), ('home2', 252, .40), ('shop_Cake', 292, .38), ('home0', 330, .38), ('windmill', 376, .42), ('home4', 404, .36)]
    else: T = cut('HollowTown'); row = [('h_pagoda', 30, .34), ('h_hua', 84, .34), ('h_bridge', 140, .34), ('h_lian', 186, .34), ('h_mansion', 240, .34), ('h_theatre', 308, .32), ('h_gu', 358, .34), ('h_yushan', 398, .34), ('h_pagoda', 436, .30)]
    for n, x, z in row:
        if n in T: lay(im, T[n], x, h - 9, z)
        else: print('no', n)
    px = im.load(); out = Image.new('RGBA', (w, h)); to = out.load(); ink = (150, 92, 58)
    for y in range(h):
        for x in range(w):
            p = px[x, y]
            if p[3]: g = (p[0] * 3 + p[1] * 5 + p[2] * 2) / 2550; a = (1 - g) ** 1.2 * .40 * clip((y - h * .42) / (h * .36), 0, 1); to[x, y] = ink + (int(int(a * 9) / 9 * 255),)
            elif y > h - 9: to[x, y] = ink + (int(38 if noise(x / 9, y * .8, 2) > .52 else 14),)
    return out


def relief(im, T, kind):
    """All that is of gold and stands out of the cover."""
    q = Fine(W, H, 1); x0, y0, x1, y1 = BOOK
    for sx, sy in ((1, 1), (-1, 1), (1, -1), (-1, -1)):       # corner pieces: a stone in a setting, scrolls along both edges
        X, Y = (x0 if sx > 0 else x1) + sx * 15, (y0 if sy > 0 else y1) + sy * 15; way = sx * sy
        P = lambda pts: [(X + sx * a, Y + sy * e, r) for a, e, r in pts]
        q.lump(z=2, gloss=.5).slab(OLDGOLD, [(X + sx * a, Y + sy * e) for a, e in ((-13, -13), (34, -13), (42, -7), (32, -3), (20, 4), (12, 10), (4, 20), (-3, 32), (-7, 42), (-13, 34))], rise=2.4)
        for pts in ([(8, 4, 2.6), (22, 1, 2.8), (34, -3, 2.4), (41, 2, 2.2), (38, 8, 1.8), (32, 6, 1.4), (34, 2.6, 1)], [(4, 8, 2.6), (1, 22, 2.8), (-3, 34, 2.4), (2, 41, 2.2), (8, 38, 1.8), (6, 32, 1.4), (2.6, 34, 1)], [(10, 10, 2.6), (17, 17, 2.4), (24, 17, 2), (24, 12, 1.6), (20, 12, 1)], [(10, 10, 2.6), (17, 17, 2.4), (17, 24, 2), (12, 24, 1.6), (12, 20, 1)]): q.lump(z=5, gloss=.8).limb(GOLD, *curve(*P(pts), n=5))
        q.lump(z=8, gloss=.8).ball(GOLD, X, Y, 9.4, 9.4, rz=5); q.lump(z=12, gloss=1.6).ball(T['gem'], X, Y, 6.8, 6.8, rz=6)
        for a in range(6): t = a / 6 * math.tau; q.lump(z=13, gloss=1).ball(GOLD, X + math.cos(t) * 8, Y + math.sin(t) * 8, 1.7, 1.7)
    cx = W / 2                                                # the crown over the title
    for s in (-1, 1):
        P = lambda pts: [(cx + s * a, e, r) for a, e, r in pts]
        for z, pts in ((3, [(16, 34, 4.4), (40, 30, 4.8), (64, 26, 4.2), (86, 28, 3.6), (100, 35, 3), (98, 42, 2.4), (90, 41, 1.8), (91, 36.5, 1.1)]), (5, [(20, 26, 3.6), (36, 16, 4), (54, 12, 3.4), (68, 17, 2.8), (66, 25, 2.2), (59, 24, 1.6), (60, 19.6, 1)]), (4, [(56, 27, 2.8), (74, 18, 3), (90, 17, 2.4), (98, 23, 1.8), (93, 27.6, 1.3), (89, 25, .9)]), (2, [(96, 38, 3), (112, 40, 3), (126, 46, 2.6), (134, 55, 2.4), (130, 63, 1.8), (123, 61, 1.3), (125, 56, .9)])): q.lump(z=z, gloss=.8).limb(GOLD, *curve(*P(pts), n=6))
        for a, e, r in ((47, 24, 3.6), (79, 24, 3), (111, 47, 2.6)): q.lump(z=9, gloss=.8).ball(GOLD, cx + s * a, e, r + 1.4, r + 1.4); q.lump(z=11, gloss=1.6).ball(T['gem'], cx + s * a, e, r, r)
        for i in range(3): q.lump(z=1).limb(OLDGOLD, *curve(*P([(26 + i * 22, 30 + i, 3), (30 + i * 24, 40 + i, 2.4), (40 + i * 25, 44 + i, 1)]), n=4))
    ring(q, T, kind)
    side = tide if kind == 'amber' else spray
    for s in (-1, 1): side(q, T, cx + s * 245, 203, s)
    for i in range(6): X = 320 + (i - 2.5) * 31; q.lump(z=2, gloss=.6).ball(GOLD, X, SEALS[0][1], 1.8, 1.8)
    for s in (-1, 1):                                         # the rail with the five seals ends in leaves
        P = lambda pts: [(cx + s * a, SEALS[0][1] + e, r) for a, e, r in pts]
        for pts in ([(80, 0, 1.8), (110, 1, 2.2), (140, -3, 2.2), (158, 1, 2), (156, 7, 1.6), (150, 6, 1.2), (151, 2.6, .9)], [(112, 1, 1.8), (128, 7, 1.8), (138, 6, 1.4), (137, 2, 1)]): q.lump(z=3, gloss=.8).limb(GOLD, *curve(*P(pts), n=6))
        q.lump(z=6, gloss=1.5).ball(T['gem'], cx + s * 90, SEALS[0][1], 3, 3)
    q.fire(SHINE); kit.outline('1c0a18'); im.alpha_composite(kit.im)


def ring(q, T, kind):
    """The setting of the moon in the middle of the crown."""
    cx = W / 2
    for i in range(24): a = i / 24 * math.tau; q.lump(z=6, gloss=.8).ball(GOLD, cx + math.cos(a) * 33, 34 + math.sin(a) * 33, 3, 3, rz=3)


def tide(q, T, x, y, s):
    """A column of water in gold: curls above and below a large stone."""
    P = lambda pts, e: [(x + s * a, y + e * c, r) for a, c, r in pts]
    for e in (-1, 1):
        for z, pts in ((3, [(-3, 10, 2.6), (9, 20, 3.2), (9, 34, 3.2), (-1, 42, 2.8), (-9, 36, 2.2), (-6, 28, 1.6), (0, 30, 1)]), (4, [(3, 10, 2.4), (-9, 18, 2.6), (-11, 26, 2), (-6, 26, 1.3)]), (2, [(0, 40, 2.6), (8, 50, 2.6), (6, 62, 2.2), (-2, 66, 1.8), (-5, 60, 1.4), (-1, 57, .9)])): q.lump(z=z, gloss=.8).limb(GOLD, *curve(*P(pts, e), n=6))
        for a, c, r in ((3, 72, 2), (0, 78, 1.5), (0, 83, 1.1)): q.lump(z=3, gloss=1).ball(GOLD, x + s * a, y + e * c, r, r)
    q.lump(z=6, gloss=.8).ball(GOLD, x, y, 9, 11, rz=5); q.lump(z=10, gloss=1.6).ball(T['gem'], x, y, 6.2, 8, rz=6)


def spray(q, T, x, y, s):
    """A branch of plum in gold, with flowers of red enamel."""
    P = lambda pts: [(x + s * a, y + e, *r) for a, e, *r in pts]; petal = S('ff8aa4', '8a1c40', 'ffe8ec')
    for pts in ([(-9, 48, 3.2), (-4, 34, 3), (4, 20, 2.8), (0, 4, 2.4), (-6, -12, 2), (-2, -30, 1.4), (4, -42, 1)], [(4, 20, 2.2), (10, 10, 1.8), (12, -2, 1.2)], [(-2, 0, 2), (6, -10, 1.6), (12, -22, 1)], [(-4, 34, 2.2), (-11, 24, 1.6), (-12, 14, 1)]): q.lump(z=3, gloss=.7).limb(GOLD, *curve(*P(pts), n=6))
    for a, e, r in ((-2, 32, 3), (5, 14, 3.4), (-8, -8, 3), (3, -24, 3.2), (12, -8, 2.4), (-11, 16, 2.4)):
        X, Y = x + s * a, y + e
        for i in range(5): t = i / 5 * math.tau - math.pi / 2; q.lump(z=8, gloss=.6).ball(petal, X + math.cos(t) * r, Y + math.sin(t) * r, r * .8, r * .8, rz=2)
        q.lump(z=12, gloss=.8).ball(GOLD, X, Y, r * .5, r * .5)


def title(im, T, kind):
    """The enamelled plate the title stands on, and the moon with Nightpaw's face above it."""
    px = on(im); x0, y0, x1, y1 = PLATE; E = v.ramp(T['plate']); cx, cy, R = 320, 34, 31
    for j in range(-R - 1, R + 2):
        for i in range(-R - 1, R + 2):
            d = math.hypot(i + .5, j + .5)
            if d < R + 1: t = clip(.66 + (-i - j) / R * .20 + (noise(i / 7 + 9, j / 7 + 9, 3) - .5) * .4, 0, .999); c = hx('3a1c1e') if d > R else v.ramp('e8b45c f6d080 fce4a0 fff2c4 fffae0')[int(t * 5)]; px[cx + i, cy + j] = tuple(c[:3]) + (255,)
    for y in range(y0, y1):
        for x in range(x0 - 10, x1 + 10):
            m = (y0 + y1) / 2; bulge = 9 * (1 - ((y - m + .5) / ((y1 - y0) / 2)) ** 2); d = min(y - y0, y1 - 1 - y, x - (x0 - bulge), x1 + bulge - x)
            if d < 0: continue
            c = hx('1c0a18') if d < 1 else hx(GILT[5 if y < y0 + 4 else 4]) if d < 2 else hx(GILT[4 if y < m else 3]) if d < 3 else hx(GILT[2]) if d < 4 else hx('12081c') if d < 5 else E[int(clip(1.1 + (noise(x / 22, y / 7, 6) - .5) * 1.4 - (y - m) / 22, 0, 2.99))][:3]
            px[x, y] = tuple(c[:3]) + (255,)
    own = im; q = Fine(90, 90, 1); coach.head(q, 45, 50, 30, happy=True); q.fire(coach.NIGHT); kit.outline(coach.INK); coach.whiskers(); face = kit.im; on(own); own.alpha_composite(face, (cx - 45, 34 - 50)); on(own)


def lamp(im, T, x, kind):
    """A lantern on a chain, as tall as a hand is wide. y: 0 is the edge of the stage."""
    on(im); r = 21; top = 58
    for y in range(0, top - 14): (y // 3) % 2 == 0 and b(x - 1, y, 3, 2, GILT[3] if y % 6 else GILT[4]); (y // 3) % 2 and b(x, y, 1, 3, GILT[2])
    q = Fine(80, 110, 1); X, Y = 40, 46
    paper_ = S('ff9a2c', 'a02c10', 'fff0b0') if kind == 'amber' else S('f0503a', '7a1028', 'ffd090')
    q.lump(z=2, gloss=.3).ball(paper_, X, Y, r, r * .92, rz=12)
    q.lump(z=16, gloss=.8).slab(GOLD, [(X - 11, Y - 24), (X + 11, Y - 24), (X + 14, Y - 17), (X - 14, Y - 17)], rise=2); q.lump(z=16, gloss=.8).slab(GOLD, [(X - 13, Y + 16), (X + 13, Y + 16), (X + 9, Y + 23), (X - 9, Y + 23)], rise=2); q.lump(z=18, gloss=.8).ball(GOLD, X, Y - 27, 4.4, 4.4)
    for s in (-1, 1): q.lump(z=15, gloss=.8).limb(GOLD, *curve((X + s * 12, Y - 20, 2), (X + s * 20, Y - 24, 1.8), (X + s * 25, Y - 19, 1.4), (X + s * 21, Y - 15, 1), n=5))
    q.fire(SHINE); px = kit.im.load()
    for j in range(80):                                       # the ribs of the paper, and the flame behind it
        for i in range(80):
            u, w = (i + .5 - X) / r, (j + .5 - Y) / (r * .92); d = math.hypot(u, w)
            if d < .97 and -17 < j - Y < 16:
                rib = abs(((math.asin(clip(u / max(.05, math.sqrt(max(.01, 1 - w * w))), -1, 1)) / math.pi + .5) * 7) % 1 - .5) > .42; k = clip(1 - math.hypot(u * .9, (w - .1) * .9), 0, 1); c = lerp(px[i, j][:3], hx('fff2b0' if kind == 'amber' else 'ffd884'), int(k * 6) / 6 * .85); px[i, j] = tuple(int(e * (.80 if rib else 1)) for e in c) + (255,)
    if kind == 'amber': [l([(X - 7 + i * 7, Y + 5), (X - 3.5 + i * 7, Y + 1), (X + i * 7, Y + 5)], 'c8641c', 1) for i in range(-0, 2)]; o(X, Y - 5, 4, 4, 'c8641c'); o(X + 1.4, Y - 5.6, 3.4, 3.4, 'ffe49a')
    else: blossom(X, Y, 8, ('b01c34', 'f8a49a'), GILT[4])
    b(X, Y + 23, 1, 3, GILT[4]); o(X, Y + 28, 2.4, 2.4, GILT[3]); [b(X - 3 + i, Y + 30, 1, 14 + (i * 5) % 4, ('d8402f', 'a02838', 'f07048')[i % 3] if kind == 'plum' else ('f0a030', 'b86018', 'ffd070')[i % 3]) for i in range(7)]
    kit.outline('1c0a18'); im.alpha_composite(kit.im, (x - X, top - 30)); on(im)
    return x, top + 16


# ---- what lies on the desk -----------------------------------------------------------------------------------------------------------------------------
def coins(q, x, y, n, z=0, r=8):
    for i in range(n): q.lump(z=z + i * 2, gloss=.7).ball(GOLD if i % 2 else OLDGOLD, x + ((i * 7) % 3 - 1) * .8, y - i * 3, r, r * .42, rz=2.4)


def nap(f):
    """Nightpaw asleep on a cushion, rolled up like a bun."""
    q = Fine(92, 66, 1); x, y = 46, 40; br = .8 * f; pad = S('c83a48', '4a0c24', 'ffb0a0')
    q.lump(z=-6, gloss=.3).ball(pad, x, y + 12, 41, 11, rz=8); [q.lump(z=0, gloss=.7).ball(GOLD, x + s * 40, y + 12, 3, 3) for s in (-1, 1)]
    q.lump(z=2).ball(coach.FUR, x + 3, y - 2 - br * .5, 32, 17 + br, rz=15); q.lump(z=6).ball(coach.FUR, x + 19, y + 1, 16, 12, rz=12)
    tail = curve((x + 33, y + 4, 6), (x + 28, y + 13, 6.4), (x + 12, y + 15, 6.4), (x - 4, y + 13.6, 6), n=7); q.lump(z=16).limb(coach.FUR, *tail); q.lump(z=17, gloss=.2).limb(coach.SOCK, *tail[-6:]).ball(coach.SOCK, x - 5, y + 13.4, 6, 5.6)
    coach.head(q, x - 14, y - 4 - br * .4, 22, shut=True, tilt=-9); q.lump(z=48, gloss=.25).ball(coach.SOCK, x - 25, y + 13, 7, 4.4)
    q.fire(coach.NIGHT); kit.outline(coach.INK); coach.whiskers(); return kit.im


def things_left(im, T, kind):
    """Coins, a purse and a cup of something hot."""
    q = Fine(100, 120, 1); purse = S('b04a34', '3c0f1c', 'ffb088') if kind == 'amber' else S('2f8c74', '0c3038', 'b8f0c8')
    q.lump(z=6, gloss=.15).ball(purse, 30, 78, 19, 17, rz=14); q.lump(z=9).limb(purse, (22, 64, 5), (30, 60, 6), (38, 64, 5)); q.lump(z=10).slab(purse, [(18, 58), (24, 50), (30, 54), (36, 49), (43, 58), (36, 63), (24, 63)], rise=2); q.lump(z=22, gloss=.7).limb(GOLD, (20, 64, 1.6), (30, 67, 1.8), (41, 64, 1.6)); q.lump(z=26, gloss=.9).ball(GOLD, 30, 80, 6, 6, rz=3)
    coins(q, 57, 98, 7, 20); coins(q, 73, 101, 4, 24); coins(q, 46, 104, 3, 40); coins(q, 64, 108, 2, 46); q.lump(z=60, gloss=.7).ball(GOLD, 82, 108, 6, 3.4, rz=2)
    q.fire(SHINE); blossom(30, 80, 3.4, (GILT[1], GILT[2]), GILT[5]) if kind == 'plum' else [b(30 + a, 80 + e, 1, 1, GILT[1]) for a, e in ((-2, 1), (-1, 0), (0, 1), (1, 0), (2, 1), (-1, -2), (0, -2), (1, -2))]
    kit.outline('1c0a18'); im.alpha_composite(kit.im, (-8, 246))
    q = Fine(60, 80, 1); china = S('f4ecdc', '5a5488', 'ffffff'); q.lump(z=0, gloss=.5).ball(china, 28, 62, 19, 6, rz=3); q.lump(z=6, gloss=.6).slab(china, [(14, 40), (42, 40), (39, 54), (33, 61), (23, 61), (17, 54)], rise=4, belly=6); q.lump(z=4, gloss=.5).limb(china, *curve((41, 43, 2.4), (49, 44, 2.4), (49, 52, 2.2), (39, 55, 2), n=4))
    q.fire(SHINE); o(28, 41, 13, 3.6, '5a5488'); o(28, 41.4, 12, 2.8, 'a8561c' if kind == 'amber' else '5a8a3c'); o(25, 41, 5, 1.2, 'e09a4c' if kind == 'amber' else 'a8c868'); [blossom(20 + i * 8, 50, 2.6, ('2a5a9c', '6cacd8') if kind == 'amber' else ('c0466e', 'f29ab2'), GILT[4]) for i in range(3)]; kit.outline('1c0a18')
    im.alpha_composite(kit.im, (0, 196)); on(im)
    for i, (x, y0) in enumerate(((22, 226), (31, 222))): [b(round(x + 2.6 * math.sin(k * .34 + i * 2)), y0 - k, 1 + (k < 12), 1, mix('8a6a6a', 'fff4e0', .3 + .5 * (1 - k / 30))) for k in range(26) if (k + i) % 7]


def things_right(im, T, kind):
    """The ink, the pen, and a glass with sand that runs through the evening."""
    q = Fine(80, 130, 1); glass = S('4a86c8', '101c4c', 'f0fcff'); wood = S('a85a34', '32101c', 'ffc890')
    for y in (22, 74): q.lump(z=2, gloss=.6).slab(GOLD, [(14, y - 3), (46, y - 3), (48, y + 3), (12, y + 3)], rise=2)
    for x in (16, 44): q.lump(z=6, gloss=.5).limb(wood, (x, 26, 1.8), (x, 72, 1.8))
    q.lump(z=3, gloss=1.4).ball(glass, 30, 36, 11, 11.6, rz=7); q.lump(z=3, gloss=1.4).ball(glass, 30, 60, 11, 11.6, rz=7)
    q.lump(z=12, gloss=.3).ball(GOLD, 30, 66, 8.6, 5, rz=3); q.lump(z=12, gloss=.3).slab(GOLD, [(22, 38), (38, 38), (31, 46), (29, 46)], rise=2)
    q.fire(SHINE); b(30, 46, 1, 16, 'ffe08a'); kit.outline('1c0a18'); im.alpha_composite(kit.im, (586, 196)); on(im)


def binding(kind):
    T = THEMES[kind]; kit.begin(W, H); im = kit.im; v.planks(0, W, 0, H, T['desk'], 7, True, 30); cloth(im, T, kind); glow(im, 30, 74, 190, 'ffb45c', .46); glow(im, 610, 74, 190, 'ffb45c', .46); cover(im, T, kind); paper(im, T, kind); relief(im, T, kind); title(im, T, kind)
    things_left(im, T, kind); things_right(im, T, kind); a = lamp(im, T, 30, kind); lamp(im, T, 610, kind)
    px = im.load()                                            # the light of both lanterns on the cover's gold, night in the corners below
    for y in range(H):
        for x in range(W):
            d = min(math.hypot(x - 30, y - 74), math.hypot(x - 610, y - 74)); inside = edge(x, y, SHEET, 2) >= 0; k = 1.0 if inside or d < 34 else 1.10 - min(.30, max(0, d - 60) / 700) - (.16 if y > 330 else 0); k = round(k * 12) / 12; p = px[x, y]; px[x, y] = tuple(min(255, int(c * k)) for c in p[:3]) + (255,)
    keep(f'j_{kind}', im)


def cloth(im, T, kind):
    """A runner of silk under the book, its fringe towards the reader."""
    px = on(im); C = v.ramp(T['cloth']); 
    for x0, x1 in ((0, 640),):
        for y in range(150, 292):
            for x in range(x0, x1):
                d = min(y - 150, 291 - y); near = waves(x, y, 9)[0] if kind == 'amber' else lattice(x, y, 16)[0]; k = .7 + (noise(x / 16, y / 5, 3) - .5) * 1.1 + (.8 if near < .8 and d > 9 else 0); c = hx(GILT[4 if d < 5 else 3]) if 3 <= d < 6 else hx(GILT[2]) if d == 7 else C[int(clip(k, 0, 2.99))]; px[x, y] = tuple(c[:3]) + (255,)


# ---- ribbons, seals and buttons ---------------------------------------------------------------------------------------------------------------------------
def icon(no, x, y, lit):
    """What a ribbon is about, 15 dots large: the day, the ledger, an order, a clue, a face."""
    I = '2a1024'; g, y_, w = GILT[3], GILT[4], 'fffbe6'
    if no == 0: o(x, y, 7, 7, I); o(x, y, 6, 6, g); o(x - 1, y - 1, 4.6, 4.6, y_); o(x - 2, y - 2, 2, 2, w); [b(round(x + math.cos(a / 8 * math.tau) * 8.4), round(y + math.sin(a / 8 * math.tau) * 8.4), 1, 1, y_) for a in range(8)]
    if no == 1:
        for s in (-1, 1): poly([(x, y - 4), (x + s * 8, y - 6), (x + s * 8, y + 5), (x, y + 7)], I); poly([(x + s, y - 3), (x + s * 7, y - 5), (x + s * 7, y + 4), (x + s, y + 5.6)], w if s < 0 else 'f0dcb0'); [b(x + (s * 6 if s < 0 else 2), y - 2 + i * 2, 4, 1, 'b07a4a') for i in range(3)]
    if no == 2: b(x - 6, y - 7, 12, 14, I); b(x - 5, y - 6, 10, 12, w); b(x - 7, y - 8, 14, 3, I); b(x - 6, y - 7, 12, 1, g); b(x - 7, y + 5, 14, 3, I); b(x - 6, y + 6, 12, 1, g); [b(x - 3, y - 3 + i * 2, 6 - i, 1, 'b07a4a') for i in range(3)]; o(x + 2.5, y + 3, 2, 2, 'd8402f')
    if no == 3: l([(x + 2, y + 2), (x + 7, y + 7)], I, 4); l([(x + 2, y + 2), (x + 6, y + 6)], g, 2); o(x - 2, y - 2, 6.4, 6.4, I); o(x - 2, y - 2, 5.4, 5.4, y_); o(x - 2, y - 2, 4, 4, '3b70b4'); o(x - 3, y - 3, 1.8, 1.8, w)
    if no == 4: o(x, y, 7, 7.6, I); o(x, y, 6, 6.6, 'ffd8b0'); b(x - 6, y - 7, 12, 4, '5a2c28'); o(x, y - 5, 5.6, 2.6, '7a4030'); [b(x - 3 + i * 5, y, 1, 2, I) for i in range(2)]; [b(x - 5 + i * 8, y + 2, 2, 1, 'ff8a80') for i in range(2)]; b(x - 1, y + 3, 3, 1, 'b03a34')


def ribbons():
    """Silk ribbons that hang out of the book. The one that is read is longer and of the town's own stone."""
    for kind, T in THEMES.items():
        for lit in (0, 1):
            for no in range(5):
                w, h = 86, 34; kit.begin(w, h); px = kit.im.load(); C = v.ramp('8a3008 c85a10 f0901c ffbc3c' if kind == 'amber' else '5a0f28 9c2434 cc4040 f07a5c') if lit else v.ramp(T['cover'])[1:5]; tall = 33 if lit else 29
                for y in range(tall):
                    for x in range(w):
                        dip = 0; d = min(x, w - 1 - x, y, tall - 1 - y - dip)
                        if min(x, w - 1 - x) + y < 3 or d < 0: continue
                        k = 1.5 - (y - 12) / 22 + (noise(x / 9, y / 26, no) - .5) * .8 + (.45 if (x + y) % 6 == 0 else 0); c = hx('1c0a18') if d < 1 or min(x, w - 1 - x) + y < 4 else hx(GILT[5 if lit else 4]) if d < 2 else hx(GILT[3 if lit else 2]) if d < 3 else C[int(clip(k, 0, 3.99))]; px[x, y] = tuple(c[:3]) + (255,)
                icon(no, 14, tall // 2 + 1, lit); keep(f'j_{kind}{no}-{lit}', kit.im)


def seals():
    """Five stones along the lower edge: empty settings that fill up with the pages of the story."""
    for kind, T in THEMES.items():
        for f in range(2):
            q = Fine(27, 27, 1); [q.lump(z=1, gloss=.8).ball(GOLD, 13.5 + math.cos(i / 10 * math.tau) * 10, 13.5 + math.sin(i / 10 * math.tau) * 10, 2.6, 2.6) for i in range(10)]; q.lump(z=0, gloss=.6).ball(OLDGOLD, 13.5, 13.5, 11, 11, rz=3)
            if f: q.lump(z=6, gloss=1.7).ball(T['gem'], 13.5, 13.5, 8, 8, rz=7)
            q.fire(SHINE)
            if f: coach.b(10, 8, 3, 2, 'fffff0'); [b(13 + a, 14 + e, w, 1, mix('ffffff', 'ffb43c' if kind == 'amber' else '5fb68c', .35)) for a, e, w in ((-1, 0, 3), (-1, 1, 3), (0, 2, 1), (-3, -2, 1), (-1, -3, 1), (1, -3, 1), (3, -2, 1))]
            else: o(13.5, 13.5, 8, 8, '140a1e'); o(13.5, 14, 7, 7, T['cover'].split()[1]); [b(13 + a, 14 + e, w, 1, T['cover'].split()[3]) for a, e, w in ((-1, 0, 3), (-1, 1, 3), (0, 2, 1), (-3, -2, 1), (-1, -3, 1), (1, -3, 1), (3, -2, 1))]
            kit.outline('1c0a18'); keep(f'j_{kind}seal-{f}', kit.im)


BUTTONS = dict(green='123c30 1c5c40 2e8450 58b068 a4e090', red='4c0c20 7c1a2c b4303c dc5a4c ffa480', gold='6a2c08 9c4c10 d07c1c f4aa38 ffe08c', blue='101c50 1c3474 2c5aa4 4c8cd0 9cd0f4', plum='300f44 4e1c60 74348c a05cb4 dca4e0', wood='2c121c 4a2024 6e3830 985840 d09868', grey='2c2a38 403e4c 5a5866 7c7a88 a8a4b0')


def bright(im):
    """The same button under the pointer."""
    im = im.copy(); px = im.load()
    for y in range(im.height):
        for x in range(im.width): p = px[x, y]; px[x, y] = tuple(min(255, int(c * 1.10 + 12)) for c in p[:3]) + (p[3],) if p[3] and sum(p[:3]) > 90 else p
    return im


def buttons():
    """Lacquer in a gold setting with a scroll at both ends; the middle is drawn out."""
    for n, t in BUTTONS.items():
        w, h = 60, 27; kit.begin(w, h); px = kit.im.load(); R = v.ramp(t); G = GILT if n != 'grey' else ('1c1a26', '3c3a48', '5c5a68', '7c7a88', '9c98a8', 'c0bcc8')
        for y in range(h):
            for x in range(w):
                dx = min(x, w - 1 - x); d = min(dx, y, h - 1 - y); cut_ = dx + min(y, h - 4 - y) if y < h - 3 else dx + h - 1 - y
                if cut_ < 4: continue
                foot = y >= h - 4; k = 2.0 - (y - 11) / 9
                c = '1c0a18' if d < 1 or cut_ < 5 else (G[1] if foot else G[5] if y < 2 else G[4] if d < 2 or cut_ < 6 else None)
                if c is None: c = G[2] if d < 3 or cut_ < 7 or y == h - 5 else None
                c = hx(c) if c else hx(t.split()[4]) if y == 3 else R[int(clip(k + (1.0 if y == 4 else 0), 0, 3.99))]; px[x, y] = tuple(c[:3]) + (255,)
        keep(f'j_s_{n}', kit.im.copy()); keep(f'j_s_{n}_hi', bright(kit.im))
        for s in (-1, 1):                                     # a curl of gold at both ends
            X = 11 if s < 0 else w - 12; l([(X - s * 4, 12), (X, 8), (X + s * 3, 11), (X, 14), (X - s * 1, 11)], G[3], 1); b(X + (0 if s < 0 else 0), 11, 1, 1, G[5]); b(X - s * -4, 11, 1, 1, G[4])
        keep(f'j_b_{n}', kit.im); keep(f'j_b_{n}_hi', bright(kit.im))


# ---- what the pages are made of ---------------------------------------------------------------------------------------------------------------------------
SHEET_, LETTER, INKY = S('fff1cf', 'a06a44', 'ffffff'), S('f4dcae', '8a5236', 'fffbe8'), '4a2a34'
CLOTH = S('d23a42', '4e0c28', 'ffb09a')


def lines(q, x, y, n, w, step=6, c='a8784e'):
    """Writing that nobody has to read."""
    q.after.append(lambda d, K: [b(round(x * K), round((y + i * step) * K), max(1, round((w - (i * 7) % 11) * K)), max(1, round(1.3 * K)), c) for i in range(n)])


def wax(q, x, y, r=7, z=20, ramp=CLOTH):
    q.lump(z=z, gloss=.9).ball(ramp, x, y, r, r, rz=3).ball(ramp, x + r * .7, y + r * .3, r * .5, r * .5, rz=2).ball(ramp, x - r * .6, y + r * .5, r * .5, r * .45, rz=2); q.lump(z=z + 4, gloss=.6).ball(ramp, x, y, r * .55, r * .55, rz=1.6)


def print_(q, x, y, s=1.0, c='8a3a1c'):
    """The print of a paw."""
    q.after.append(lambda d, K: [o(X * K, Y * K, max(.6, r * K * s), max(.6, e * K * s), c) for X, Y, r, e in ((x, y + 2 * s, 3.6, 2.8), (x - 4.4 * s, y - 2 * s, 1.6, 2), (x - 1.5 * s, y - 4.6 * s, 1.6, 2), (x + 1.5 * s, y - 4.6 * s, 1.6, 2), (x + 4.4 * s, y - 2 * s, 1.6, 2))])


def clue(no, q):
    """The twelve things that are found, in a room of 142 x 95 dots."""
    x, y = 71, 50
    if no == 0:
        for s in (-1, 1): q.lump(z=2, gloss=.35).slab(CLOTH, [(x, y - 27), (x + s * 20, y - 40), (x + s * 33, y - 36), (x + s * 30, y - 22), (x + s * 17, y - 19)], rise=4); q.lump(z=1).slab(CLOTH, [(x + s * 2, y - 24), (x + s * 27, y + 4), (x + s * 20, y + 7), (x + s * 14, y + 14), (x, y - 10)], rise=3)
        q.lump(z=6, gloss=1.2).ball(GOLD, x, y + 9, 28, 27, rz=22); q.lump(z=9, gloss=.8).limb(OLDGOLD, *curve((x - 28, y + 10, 2.4), (x, y + 19, 3), (x + 28, y + 10, 2.4), n=8)); q.lump(z=20, gloss=.6).ball(CLOTH, x, y - 24, 7, 6)
        q.after.append(lambda d, K: (b((x - 15) * K, (y + 24) * K, 30 * K, max(1, 3 * K), '3a1420'), o((x - 15) * K, (y + 25) * K, 3.4 * K, 3.4 * K, '3a1420'), o((x + 15) * K, (y + 25) * K, 3.4 * K, 3.4 * K, '3a1420'), K > .5 and b(x + 8, y + 24, 9, 3, 'a88c80')))
    if no == 1:
        q.lump(z=2, gloss=.4).limb(CLOTH, *curve((x - 44, y - 8, 7), (x - 30, y + 14, 7.4), (x, y + 22, 7.6), (x + 30, y + 14, 7.4), (x + 44, y - 8, 7), n=10)); q.lump(z=1, gloss=.3).limb(S('8a2230', '30081c', 'e06a60'), *curve((x - 44, y - 8, 6), (x - 26, y - 24, 6), (x, y - 28, 6), (x + 26, y - 24, 6), (x + 44, y - 8, 6), n=10))
        q.lump(z=16, gloss=.9).ball(GOLD, x, y + 27, 16, 15, rz=5); print_(q, x, y + 29, 1.7); q.lump(z=14, gloss=.8).slab(GOLD, [(x - 48, y - 14), (x - 34, y - 16), (x - 32, y - 2), (x - 46, y)], rise=2)
        q.after.append(lambda d, K: K > .5 and [l([(x + 18 + i * 5, y + 11 - i * 2), (x + 22 + i * 5, y + 18 - i * 2)], 'fff0cc', 1) for i in range(4)])
    if no == 2:
        q.pose(-5, x, y); q.lump(z=0, gloss=.1).slab(LETTER, [(24, 18), (88, 18), (88, 84), (24, 84)], rise=1.4); lines(q, 34, 30, 7, 44); q.pose(7, x, y); q.lump(z=6, gloss=.15).slab(SHEET_, [(58, 34), (122, 34), (122, 78), (58, 78)], rise=1.6); q.lump(z=8, gloss=.1).slab(LETTER, [(58, 34), (122, 34), (90, 60)], rise=1.4); wax(q, 90, 58, 8, 16)
    if no == 3:
        q.pose(4, x, y); q.lump(z=2, gloss=.15).slab(SHEET_, [(46, 8)] + [(96, 8)] + [(96 - i * 5, 88 - (i % 2) * 5) for i in range(11)], rise=1.6); q.after.append(lambda d, K: [b(round(54 * K), round((17 + i * 7) * K), max(1, round((20 + i * 5 % 13) * K)), max(1, round(1.6 * K)), 'a8784e' if i % 3 else 'c0392b') or b(round(84 * K), round((17 + i * 7) * K), max(1, round(6 * K)), max(1, round(1.6 * K)), 'a8784e') for i in range(6)])
        q.after.append(lambda d, K: (o(82 * K, 68 * K, 12 * K, 12 * K, 'c0392b'), o(82 * K, 68 * K, 9 * K, 9 * K, 'f4d8b0'), o(82 * K, 68 * K, 6 * K, 6 * K, 'c0392b'), b(80 * K, 63 * K, max(1, 2 * K), max(1, 7 * K), 'ffe0c0')))
    if no == 4:
        q.lump(z=2, gloss=.9).ball(GOLD, x, y + 4, 37, 37, rz=8); q.lump(z=8, gloss=.2).ball(SHEET_, x, y + 4, 29, 29, rz=2); q.lump(z=3, gloss=.8).limb(GOLD, *curve((x - 9, y - 38, 3), (x, y - 46, 3), (x + 9, y - 38, 3), n=5)); q.lump(z=5, gloss=.8).ball(GOLD, x, y - 35, 6, 4)
        def hands(d, K):
            for i in range(12): a = i / 12 * math.tau; b((x + math.cos(a) * 24 - 1) * K, (y + 4 + math.sin(a) * 24 - 1) * K, max(1, 3 * K), max(1, 3 * K), 'c0392b' if i in (9,) else INKY)
            l([(x * K, (y + 4) * K), ((x - 15) * K, (y + 4) * K)], INKY, max(1, round(3 * K))); l([(x * K, (y + 4) * K), (x * K, (y - 16) * K)], INKY, max(1, round(2 * K))); o(x * K, (y + 4) * K, 3 * K, 3 * K, 'c0392b')
        q.after.append(hands); q.lump(z=14, gloss=.7).limb(GOLD, *curve((x + 34, y + 22, 2), (x + 48, y + 34, 2), (x + 58, y + 26, 2), (x + 66, y + 34, 2), n=6))
    if no == 5:
        q.pose(-4, x, y); q.lump(z=0, gloss=.1).slab(LETTER, [(30, 12), (108, 12), (108, 86), (30, 86)], rise=1.6); q.pose(0, 0, 0); q.lump(z=8, gloss=.8).limb(GOLD, (x, 26, 2.4), (x, 66, 3)); q.lump(z=9, gloss=.8).limb(GOLD, (x - 26, 34, 2), (x + 26, 30, 2)); q.lump(z=8, gloss=.8).slab(GOLD, [(x - 15, 68), (x + 15, 68), (x + 11, 62), (x - 11, 62)], rise=2); q.lump(z=11, gloss=1).ball(GOLD, x, 26, 4, 4)
        for s, e in ((-1, 34), (1, 30)): q.lump(z=9, gloss=.8).ball(OLDGOLD, x + s * 26, e + 20, 12, 4.4, rz=4); q.after.append(lambda d, K, s=s, e=e: [l([((x + s * 26) * K, e * K), ((x + s * 26 + a) * K, (e + 18) * K)], GILT[2], 1) for a in (-10, 10)])
        q.lump(z=14, gloss=1.3).ball(S('58b8e8', '143a6c', 'f0ffff'), x - 26, 46, 6, 6); lines(q, 44, 76, 2, 50, 5)
    if no == 6:
        q.lump(z=0, gloss=.1).slab(SHEET_, [(34, 16), (108, 16), (108, 86), (34, 86)], rise=1.8); q.lump(z=4, gloss=.4).slab(CLOTH, [(32, 12), (110, 12), (110, 30), (32, 30)], rise=2.4); [q.lump(z=9, gloss=.8).limb(GOLD, (48 + i * 23, 7, 2.2), (48 + i * 23, 18, 2.2)) for i in range(3)]
        q.after.append(lambda d, K: [b((42 + i % 6 * 11) * K, (38 + i // 6 * 11) * K, max(1, 6 * K), max(1, 5 * K), 'd8b48c' if i != 15 else 'c0392b') for i in range(24)]); q.after.append(lambda d, K: kit.d.ellipse((69 * K, 54 * K, 88 * K, 72 * K), outline='#c0392b', width=max(1, round(2.4 * K))))
    if no == 7:
        mask = S('7a4aa8', '1c0a38', 'e8c0ff'); q.lump(z=2, gloss=.7).slab(mask, [(26, 34), (46, 24), (71, 32), (96, 24), (116, 34), (108, 58), (88, 66), (71, 54), (54, 66), (34, 58)], rise=5, belly=8); [q.lump(z=9, gloss=.8).limb(GOLD, *curve(*[(x + s * a, e, r) for a, e, r in ((4, 36, 2), (24, 27, 2.2), (44, 35, 2), (38, 56, 1.8), (20, 63, 1.8), (5, 53, 1.6))], n=6)) for s in (-1, 1)]
        q.after.append(lambda d, K: [o((x + s * 22) * K, 45 * K, 10 * K, 5.4 * K, '140a1e') for s in (-1, 1)]); q.lump(z=16, gloss=1.5).ball(S('48c094', '0c3c40', 'e0ffe4'), x, 35, 5, 6); [q.lump(z=1, gloss=.5).limb(S(c, '3a1030', 'fff0d0'), *curve((x + a * .3, 32, 3), (x + a * .7, 14, 4), (x + a, 4, 1.6), n=6)) for a, c in ((-34, '3b70b4'), (-14, 'd8402f'), (6, 'f0a030'), (26, '2f8c74'), (42, 'a05cb4'))]
    if no == 8:
        q.lump(z=2, gloss=.3).ball(S('ff9a2c', 'a02c10', 'fff0b0'), x, y, 32, 29, rz=18); q.lump(z=22, gloss=.8).slab(GOLD, [(x - 15, y - 34), (x + 15, y - 34), (x + 19, y - 24), (x - 19, y - 24)], rise=2.4); q.lump(z=22, gloss=.8).slab(GOLD, [(x - 18, y + 23), (x + 18, y + 23), (x + 13, y + 32), (x - 13, y + 32)], rise=2.4); q.lump(z=20, gloss=.8).limb(GOLD, *curve((x - 11, y - 34, 1.8), (x, y - 46, 1.8), (x + 11, y - 34, 1.8), n=6)); q.lump(z=1).limb(CLOTH, (x, y + 30, 2), (x, y + 44, 3.4))
        q.after.append(lambda d, K: [o((x - 2) * K, (y + e) * K, r * K, r * K * 1.1, c) for r, e, c in ((20, 0, 'ffc45c'), (14, 1, 'ffe08c'), (8, 2, 'fffbe0'))])
    if no == 9:
        q.pose(-4, x, y); q.lump(z=0, gloss=.15).slab(SHEET_, [(18, 20), (124, 20), (124, 84), (18, 84)], rise=1.8); lines(q, 30, 56, 3, 50, 8); stamp_ = S('3b70b4', '101c4c', 'c0e0ff'); q.lump(z=4, gloss=.2).slab(stamp_, [(94, 27), (117, 27), (117, 53), (94, 53)], rise=1.2); q.after.append(lambda d, K: o(106 * K, 39 * K, 7 * K, 7 * K, 'ffe49a')); q.after.append(lambda d, K: [kit.d.ellipse(((84 - r) * K, (46 - r) * K, (84 + r) * K, (46 + r) * K), outline='#8a3a5c', width=1) for r in (16, 11)]); q.after.append(lambda d, K: [l([(100 * K, (40 + i * 5) * K), (120 * K, (38 + i * 5) * K)], '8a3a5c', 1) for i in range(4)])
    if no == 10:
        china = S('f4ecf4', '6a5488', 'ffffff'); q.lump(z=2, gloss=.7).slab(china, [(48, 14), (71, 8), (94, 14), (100, 42), (90, 70), (71, 86), (52, 70), (42, 42)], rise=7, belly=12); q.after.append(lambda d, K: [l([((x + s * 6) * K, 44 * K), ((x + s * 13) * K, 48 * K), ((x + s * 21) * K, 43 * K)], INKY, max(1, round(2.4 * K))) for s in (-1, 1)]); q.after.append(lambda d, K: [l([((x + s * 7) * K, 31 * K), ((x + s * 20) * K, 34 * K)], '8a7aa0', max(1, round(2 * K))) for s in (-1, 1)])
        q.after.append(lambda d, K: l([(63 * K, 71 * K), (71 * K, 68 * K), (79 * K, 71 * K)], 'b84a5c', max(1, round(2.4 * K)))); tear = S('4aa8e8', '143a7c', 'f0ffff'); q.lump(z=22, gloss=1.4).limb(tear, (56, 53, 1.6), (55, 60, 4.2)); q.lump(z=22, gloss=1.4).limb(tear, (87, 52, 1.4), (88, 57, 3.2)); [q.lump(z=16, gloss=.8).ball(GOLD, x + a, 15 + abs(a) * .22, 3, 3) for a in (-16, -8, 0, 8, 16)]
    if no == 11:
        q.pose(-3, x, y); q.lump(z=0, gloss=.1).slab(LETTER, [(22, 26), (118, 26), (118, 82), (22, 82)], rise=1.8); lines(q, 34, 36, 3, 72, 7); q.pose(0, 0, 0); q.after.append(lambda d, K: l([(a * K, e * K) for a, e in ((38, 70), (46, 60), (50, 70), (56, 62), (62, 70), (70, 60), (72, 72), (82, 64), (92, 68))], '25376c', max(1, round(2 * K))))
        feather = S('5a8ad0', '142050', 'e0f4ff'); q.lump(z=12, gloss=.3).limb(feather, *curve((94, 66, 1), (104, 48, 5), (114, 28, 8), (122, 8, 2), n=8)); q.lump(z=16, gloss=.7).limb(GOLD, (92, 68, 1.2), (100, 56, 1.8), (121, 10, .8)); wax(q, 104, 73, 7, 14)


def clues():
    """Each thing twice: as a sign on its card, and large on a dark cushion when it is looked at."""
    for no in range(12):
        q = Fine(142, 95, .30); clue(no, q); q.fire(SHINE); kit.outline('2a1024'); keep(f'j_clue{no}', kit.im)
        q = Fine(142, 95, 1); clue(no, q); q.fire(SHINE); kit.outline('1c0a18'); art = kit.im; kit.begin(142, 95); px = kit.im.load(); C = v.ramp('0c1434 14204c 1c2e68 284488 3a5ca4')
        for y in range(95):
            for x in range(142):
                d = min(x, y, 141 - x, 94 - y); k = 3.4 - math.hypot((x - 71) / 71, (y - 46) / 48) * 2.6 + (.7 if waves(x, y, 9)[0] < .8 else 0) + (noise(x / 8, y / 8, no) - .5) * .5; c = hx('1c0a18') if d < 1 else hx(GILT[5 if x < 71 and y < 47 else 4]) if d < 2 else hx(GILT[3]) if d < 3 else hx(GILT[1]) if d < 4 else hx('0a0620') if d < 5 else C[int(clip(k, 0, 4.99))]; px[x, y] = tuple(c[:3]) + (255,)
        for j in range(95):                                   # its shadow
            for i in range(142):
                if art.getpixel((i, j))[3] and 5 <= i + 4 < 137 and 5 <= j + 5 < 90: p = px[i + 4, j + 5]; px[i + 4, j + 5] = tuple(int(c * .55) for c in p[:3]) + (255,)
        kit.im.alpha_composite(art); keep(f'j_find{no}', kit.im)


def slip(name, w, h, face, window=0, dim=False, round_=False):
    """A card of stiff paper in a thin gold frame, on the left a window for a picture."""
    kit.begin(w, h); px = kit.im.load(); P = v.ramp(face); G = GILT if not dim else ('1c1a26', '3c3a48', '5c5a68', '7c7a88', '9c98a8', 'c0bcc8')
    for y in range(h):
        for x in range(w):
            dx = min(x, w - 1 - x); dy = min(y, h - 3 - y); d = min(dx, dy)
            if dx + min(y, h - 1 - y) < 2: continue
            if y > h - 3: px[x, y] = hx('1c0a18' if y == h - 1 or dx < 2 else G[1]) + (255,) if len(hx('000000')) == 3 else hx('1c0a18' if y == h - 1 else G[1]); continue
            c = hx('1c0a18') if d < 1 or dx + dy < 3 else hx(G[5 if y < h / 2 else 4]) if d < 2 else hx(G[3]) if d < 3 else P[int(clip(len(P) * (.72 + (noise(x / 5, y / 3, w) - .5) * .5 - (.3 if d < 4 else 0)), 0, len(P) - .01))]; px[x, y] = tuple(c[:3]) + (255,)
    if window:
        m = (h - 2) / 2
        if round_: o(3 + window / 2, m, window / 2, window / 2, '1c0a18'); o(3 + window / 2, m, window / 2 - 1, window / 2 - 1, G[4]); o(3 + window / 2, m + .6, window / 2 - 1.6, window / 2 - 1.6, G[2]); o(3 + window / 2, m, window / 2 - 2.6, window / 2 - 2.6, '18305c' if not dim else '2c2a38'); o(2.4 + window / 2, m - 1, window / 2 - 5, window / 2 - 5, '2a5a9c' if not dim else '34323f')
        else: b(4, 4, window, h - 10, G[1]); b(5, 5, window - 2, h - 12, '16265a' if not dim else '2c2a38'); b(5, 5, window - 2, 1, '0c1440' if not dim else '1c1a26'); [b(5, 6 + i * 4, window - 2, 1, '1e3270' if not dim else '34323f') for i in range(5)]; b(4 + window, 4, 1, h - 10, G[3])
    keep(name, kit.im)


def cards():
    slip('j_card-1', 139, 32, 'e8c890 f6dca8 fdecc4 fff6de', 42); slip('j_card-0', 139, 32, '3c3a4c 464458 504e64 5a586e', 42, True)
    slip('j_face', 211, 32, 'e8c890 f6dca8 fdecc4 fff6de', 30, round_=True); slip('j_strip321', 321, 29, 'e8c890 f6dca8 fdecc4 fff6de'); slip('j_strip', 428, 31, 'e8c890 f6dca8 fdecc4 fff6de'); slip('j_strip-0', 428, 31, 'c8b490 d2c09c dccaa8 e4d4b4', 0, True)
    # the watch of the grandfather, and a plate of brass for the hour
    q = Fine(48, 60, 1); q.lump(z=2, gloss=.9).ball(GOLD, 24, 36, 20, 20, rz=6); q.lump(z=7, gloss=.2).ball(SHEET_, 24, 36, 15.4, 15.4, rz=1); q.lump(z=3, gloss=.8).ball(GOLD, 24, 14, 4, 3.4); q.lump(z=2, gloss=.8).limb(GOLD, *curve((18, 12, 1.6), (24, 3, 1.6), (30, 12, 1.6), n=6)); q.fire(SHINE)
    for i in range(12): a = i / 12 * math.tau; b(round(24 + math.cos(a) * 12.6 - .5), round(36 + math.sin(a) * 12.6 - .5), 1 + (i % 3 == 0), 1 + (i % 3 == 0), 'c0392b' if i == 9 else INKY)
    kit.outline('1c0a18'); keep('j_watch', kit.im)
    slip('j_hour', 52, 17, '101c4c 18306c 224c8e')
    # a board that hangs under two small lanterns: what is on tonight
    kit.begin(146, 60); [b(x, 0, 1, 16, GILT[2]) for x in (24, 121)]; own = kit.im; slip('j_', 146, 46, '3a1a24 4c2428 5e302e 6e3c34'); plate = parts.pop('j_')[0]; own.alpha_composite(plate, (0, 12)); on(own); [coach.cat_lantern(x, 0, 6, col=RED) for x in (10, 135)]; kit.outline('1c0a18'); keep('j_board', kit.im)


def talk(kind):
    """The box in which somebody speaks, bound like the journal of the town, and the plate with the name that sits on its upper edge."""
    T = THEMES[kind]; w, h = 604, 117; kit.begin(w, h); im = kit.im; px = im.load(); C = v.ramp(T['cover']); P = v.ramp(T['sheet'])
    for y in range(h):
        for x in range(w):
            dx, dy = min(x, w - 1 - x), min(y, h - 1 - y); d = min(dx, dy); c = dx + dy
            if c < 7: continue
            if d < 1 or c < 8: k = hx('140a1e')
            elif d < 2 or c < 9: k = hx(GILT[5 if y < h / 2 else 4])
            elif d < 3 or c < 10: k = hx(GILT[3])
            elif d < 8: near = abs((x + y) % 16 - 8) + abs((x - y) % 16 - 8); k = hx(GILT[4]) if near < 2 and 4 <= d < 7 else C[int(clip(3.0 - (d - 3) * .35 + (y < 9) * .8, 0, 5))]
            elif d < 9: k = hx(GILT[5 if y < h / 2 else 3])
            elif d < 10: k = hx(GILT[2])
            elif d < 11: k = hx('3a1c1e')
            else: g = noise(x / 3.1, y / 2.3, 4) * .5 + noise(x / 40, y / 30, 8) * .5; t = .80 + (g - .5) * .5 - (.34 if d < 12 else .18 if d < 15 else .08 if d < 20 else 0) * (.7 + g * .6); k = P[int(clip(t, 0, .999) * 5)]
            px[x, y] = tuple(k[:3]) + (255,)
    for a in range(34, w - 34): (a // 3) % 2 or [b(a, y, 1, 1, 'd6a25a') for y in (15, h - 16)]
    q = Fine(w, h, 1)
    for sx, sy in ((1, 1), (-1, 1), (1, -1), (-1, -1)):       # the corners of the binding, small
        X, Y = (0 if sx > 0 else w - 1) + sx * 11, (0 if sy > 0 else h - 1) + sy * 11; way = lambda pts: [(X + sx * a, Y + sy * e, r_) for a, e, r_ in pts]
        for pts in ([(4, 1, 2.2), (16, -1, 2.4), (28, -4, 2), (34, 0, 1.7), (31, 4, 1.3), (27, 2, .8)], [(1, 4, 2.2), (-1, 14, 2.4), (-4, 22, 2), (0, 28, 1.7), (4, 25, 1.3), (2, 21, .8)]): q.lump(z=3, gloss=.8).limb(GOLD, *curve(*way(pts), n=5))
        q.lump(z=6, gloss=.8).ball(GOLD, X, Y, 7.4, 7.4, rz=4); q.lump(z=10, gloss=1.6).ball(T['gem'], X, Y, 5.2, 5.2, rz=5)
    q.fire(SHINE); own = kit.im; on(own); kit.outline('1c0a18'); im.alpha_composite(own); on(im)
    if kind == 'plum': [blossom(w / 2 + a, 4 if s_ < 0 else h - 5, r_, (RED[2], 'f08cab'), GILT[4]) for a, r_ in ((-14, 4), (0, 6), (14, 4)) for s_ in (1,)]
    else: [o(w / 2 + a, h - 5, r_, r_, GILT[2]) or o(w / 2 + a - .5, h - 5.5, r_ - 1, r_ - 1, BLUE[4]) or o(w / 2 + a - 1, h - 6.5, 1, 1, 'e8fbff') for a, r_ in ((-14, 4), (0, 6), (14, 4))]
    keep('j_say_' + kind, im); w, h = 168, 31; kit.begin(w, h); im = kit.im; px = im.load(); L = v.ramp(T['plate'])
    for y in range(h):
        for x in range(w):
            dx, dy = min(x, w - 1 - x), min(y, h - 1 - y); e = dx - abs(y - h / 2 + .5) * .75; d = min(e, dy)
            if d < 0: continue
            k = hx('140a1e') if d < 1 else hx(GILT[5 if y < h / 2 else 4]) if d < 2 else hx(GILT[3]) if d < 3 else hx(GILT[1]) if d < 4 else L[int(clip(2.7 - y / h * 2.0 + (noise(x / 24, y / 4, 5) - .5) * .8, 0, 2.99))]; px[x, y] = tuple(k[:3]) + (255,)
    q = Fine(w, h, 1)
    for s_ in (0, 1): X = 9 if s_ == 0 else w - 10; q.lump(z=4, gloss=.8).ball(GOLD, X, h / 2 - .5, 7, 7, rz=4); q.lump(z=8, gloss=1.6).ball(T['gem'], X, h / 2 - .5, 4.8, 4.8, rz=5)
    q.fire(SHINE); own = kit.im; on(own); kit.outline('1c0a18'); im.alpha_composite(own); keep('j_name_' + kind, im)


def all_():
    for kind in THEMES: binding(kind); talk(kind)
    ribbons(); seals(); buttons(); clues(); cards()
    for f in range(2): keep(f'j_nap-{f}', nap(f))


def look(kind, out):
    binding(kind); ribbons(); seals(); buttons(); im = parts[f'j_{kind}'][0].copy()
    for i in range(5): im.alpha_composite(parts[f'j_{kind}{i}-{int(i == 0)}'][0], (99 + i * 89, 76)); im.alpha_composite(parts[f'j_{kind}seal-{int(i < 3)}'][0], (SEALS[i][0] - 14, SEALS[i][1] - 14))
    im.alpha_composite(nap(0), (556, 296)); 
    for i, n in enumerate(BUTTONS): im.alpha_composite(parts[f'j_b_{n}'][0], (106 + i * 62, 180))
    im.resize((W * 2, H * 2), Image.NEAREST).convert('RGB').save(out)


def sheet(out):
    """All small parts beside each other."""
    clues(); cards(); buttons(); im = Image.new('RGBA', (640, 560), (253, 236, 200, 255)); x = y = 4; tall = 0
    for n, (p, *_) in parts.items():
        if x + p.width > 636: x, y, tall = 4, y + tall + 4, 0
        im.alpha_composite(p, (x, y)); x += p.width + 4; tall = max(tall, p.height)
    im.resize((1280, 1120), Image.NEAREST).convert('RGB').save(out)


if __name__ == '__main__':
    if sys.argv[1:] == ['pack']: all_(); longblue.pack(longblue.crop(parts), 'Journal', 2048)
    elif sys.argv[1:2] == ['sheet']: sheet(sys.argv[2])
    else: look(*(sys.argv[1:3] if len(sys.argv) > 2 else ('amber', 'journal_look.png')))
