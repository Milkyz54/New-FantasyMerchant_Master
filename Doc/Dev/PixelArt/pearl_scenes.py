"""The painted stages of Pearlmere's told scenes, 640 x 360 dots each, in layers that move past each other. Every layer of the city exists dark and
lit, so the windows can go on from the near to the far.

python3 pearl_scenes.py        writes PearlScenes.png/.txt and Pearl_Deep.png          python3 pearl_scenes.py look   shows them"""
import math, os, random, sys
from PIL import Image, ImageDraw
import kit, longblue, pearl, vista as v
from clay import noise
from kit import b, l, lamp, mix, o, poly
from pearl import ROOF, ball, branch, jelly, post, scallop, weed
from story import small
from vista import clip, hx, lerp

W, H = 640, 360
parts = {}
HERE = os.path.dirname(os.path.abspath(__file__)); SHEETS = os.path.join(HERE, '../../../Assets/Resources/PixelArt')


def houses():
    kit.parts.clear(); [q() for q in pearl.HOUSES.values()]; [pearl.THINGS[n]() for n in ('lamp', 'lamp2', 'corals', 'weeds', 'fountain', 'market', 'small', 'air')]; return {n: q for n, q in kit.parts.items()}


def dark(im, mul=(.30, .42, .58), add=(4, 10, 26)): return v.mood(im, mul, add, False)


def haze(im, col, t):
    im = im.copy(); q = im.load(); c = hx(col)
    for y in range(im.height):
        for x in range(im.width):
            p = q[x, y]
            if p[3]: hot = p[0] > 195 and p[1] > 100 and p[0] - p[2] > 105; q[x, y] = tuple(int(i) for i in lerp(p[:3], c, t * (.35 if hot else 1))) + (p[3],)
    return im


def keep(name, im, px=None, py=None): parts[name] = (im, im.width / 2 if px is None else px, im.height if py is None else py, False)


def lay(im, name, art, x, g, z=1.0, flip=False):
    p, px, py, _ = art[name]; p = small(p, z) if z != 1 else p; p = p.transpose(Image.FLIP_LEFT_RIGHT) if flip else p; X, Y = round(x - p.width / 2), round(g - py * z)
    if X < im.width and X + p.width > 0: im.alpha_composite(p, (max(0, X), max(0, Y)), (max(0, -X), max(0, -Y)))


def hill(im, line, tones, seed):
    kit.im = im; kit.d = ImageDraw.Draw(im); px, w, h = v.pen(); t_ = v.ramp(tones); n = len(t_)
    for x in range(w):
        y0 = int(line(x))
        for y in range(max(0, y0), h): t = .82 - (y - y0) / 70 + (noise(x * .10, y * .5, seed) - .5) * .5 + (noise(x * .6, y * .9, seed + 2) - .5) * .25 + (.2 if y - y0 < 2 else 0); px[x, y] = t_[int(clip(t, 0, .999) * n)] + (255,)


def pave(left, right, y0, y1, tones, seed, near=16, far=7):
    """The city's pavement of round slabs, small in the distance and large in front."""
    px, w, h = v.pen(); t_ = v.ramp(tones); n = len(t_); rows, y = [], float(y0) - far
    while y < y1: s = far + (near - far) * clip((y - y0) / max(1, y1 - y0), 0, 1); rows.append((y, s)); y += s * .46
    for y in range(int(y0), min(h, int(y1))):
        for x in range(max(0, int(left(y))), min(w, int(right(y)))):
            for r, (top, s) in enumerate(rows):
                if top + s * .62 < y: continue
                off = r % 2 * s * .5; c = math.floor((x - w / 2 - off) / s + .5); dx, dy = x - w / 2 - off - c * s, (y - top) / .92; d = math.hypot(dx, dy)
                if dy >= -.5 and d <= s * .56: break
            else: continue
            e = noise(r * 7.3, c * 3.1, seed); k = s * .56 - d; px[x, y] = t_[int(clip(.58 + (e - .5) * .5 - dx / s * .2 + (noise(x * .3, y * .3, seed) - .5) * .2 - (.36 if k < 1 else 0) + (.14 if 1 <= k < 2 and dx < 1 else 0), 0, .999) * n)] + (255,)


def both(name, im, hz=None, t=0.0):
    keep(name + '_lit', haze(im, hz, t) if hz else im); keep(name + '_dim', haze(dark(im), '0c2240', t * .8) if hz else dark(im))


def city(art):
    names = ['h_conch', 'h_scallop', 'h_coral', 'h_urchin', 'h_hall', 'h_pot', 'h_conch_rose', 'h_scallop_teal', 'h_nautilus', 'h_scallop_coral']; q = random.Random(5); hz = '2f7c98'
    im = Image.new('RGBA', (900, 190)); hill(im, lambda x: 132 + 6 * math.sin(x * .017) - 14 * math.exp(-((x - 450) / 200) ** 2), '1f5676 266480 2f728a 3a8092', 2)
    for i in range(50): x = 10 + i * 18 + q.uniform(-5, 5); lay(im, names[i * 7 % 10], art, x, 140 - 14 * math.exp(-((x - 450) / 200) ** 2) + q.uniform(-4, 8), .34 + .04 * (i % 3))
    both('pv_far', im, hz, .50)
    im = Image.new('RGBA', (400, 336)); p = small(art['h_palace'][0], .78); im.alpha_composite(p, (200 - p.width // 2, 336 - p.height)); both('pv_palace', im, hz, .10)
    im = Image.new('RGBA', (1000, 210)); hill(im, lambda x: 158 + 5 * math.sin(x * .02 + 1), '1c4664 27587a 34708a 4a8696 669a9c 8ab0a4', 3)
    for i in range(24):
        x = 24 + i * 41 + q.uniform(-6, 6)
        if abs(x - 500) > 118: lay(im, names[(i * 3 + 1) % 10], art, x, 172 + q.uniform(-5, 8), .62)
    for x in (396, 604, 330, 670): lay(im, 'p_lamp2', art, x, 184, .7)
    both('pv_mid', im, hz, .24)
    im = Image.new('RGBA', (1100, 260)); hill(im, lambda x: 196 + 4 * math.sin(x * .03) + (0 if abs(x - 550) > 170 else 6), '2c4660 44607a 648090 8a9c9c b4b49c d8cca0 f2e4b8', 4); pave(lambda y: 550 - 60 - (y - 200) * 2.1, lambda y: 550 + 60 + (y - 200) * 2.1, 200, 260, '4c5478 6a6f92 8c90ac b0b0c0 ccc8cc e2dad2 f2e8da', 6)
    for n, x, g, z in (('h_nautilus', 92, 222, 1), ('h_conch_bell', 236, 214, 1), ('h_pot', 352, 224, .86), ('h_coral', 752, 214, .95), ('h_scallop_teal', 874, 224, 1), ('h_hall', 1010, 226, .9)): lay(im, n, art, x, g, z)
    for x in (438, 662): lay(im, 'p_lamp2', art, x, 236, 1)
    for x, k in ((20, 0), (170, 2), (300, 4), (690, 1), (812, 3), (940, 0), (1080, 2)): lay(im, f'p_coral{k}', art, x, 250, 1.0)
    for i in range(26): x = q.choice((q.uniform(6, 420), q.uniform(680, 1094))); lay(im, f'p_weed{i % 3}-{i % 6}', art, x, 257, .8)
    both('pv_near', im)
    kit.begin(W, H); v.heaven('8ad8cc 58b8b8 3a9aac 2a7c9c 1f6088 184a74 123a62', 4, H); im = kit.im; v.shafts(W, H, [(40, 26, .35), (190, 40, .22), (330, 60, .05), (470, 34, -.12), (600, 24, -.3)], 'd8fff0', 58); im.alpha_composite(kit.im); keep('pv_water', im)
    kit.begin(W, H); v.heaven('1e4a70 183e64 123258 0e2a4c 0a2040 081a36', 4, H); keep('pv_night', kit.im)


def street(art):
    """The drowned street of the old town, and the same with the bakery lit."""
    for lit in (0, 1):
        kit.begin(960, H); v.heaven('123a5c 103250 0e2a46 0a203a 081a30', 6, H); im = kit.im; q = random.Random(3)
        for i, n in enumerate(('o_claw', 'o_seed', 'o_house', 'o_cup', 'o_stone', 'o_fish', 'o_horse', 'o_drop', 'o_orange', 'o_seed')): p = haze(v.mood(small(art[n][0], .66), (.24, .36, .50), (4, 14, 32), False), '10304e', .55); im.alpha_composite(p, (max(0, 18 + i * 96), 218 - p.height))
        hill(im, lambda x: 214 + 3 * math.sin(x * .03), '08182c 0e2438 163248 20425a 2c546a', 5); kit.im = im; kit.d = ImageDraw.Draw(im); pave(lambda y: 0, lambda y: 960, 292, 346, pearl.SUNK, 7, 18, 12)
        for i, n in enumerate(('o_drop', 'o_seed', 'o_cup', 'o_bakery', 'o_claw', 'o_fish')):
            warm = lit and n == 'o_bakery'; p = art[n + '_lit' if warm else n][0]; p = p if warm else v.mood(p, (.40, .54, .68) if not lit else (.54, .64, .74), (4, 14, 34), False); x = 88 + i * 157 - p.width // 2; im.alpha_composite(p, (max(0, x), 300 - p.height))
            if warm:
                g = Image.new('RGBA', im.size); gd = g.load()
                for y in range(120, 356):
                    for a in range(x - 90, x + p.width + 90): d = math.hypot((a - x - p.width / 2) / 1.25, y - 268) / 118; gd[a, y] = (255, 196, 104, int((1 - d) ** 1.4 * 5) * 26) if d < 1 else (0, 0, 0, 0)
                im.alpha_composite(g)
        kit.im = im; kit.d = ImageDraw.Draw(im); [weed(q.uniform(0, 960), 300, int(q.uniform(14, 46)), q.choice(('2a7674', '1f5c64', '2f7a5a')), i, 0, 1) for i in range(30)]; keep('pv_street' + ('_lit' if lit else ''), im)


def full_moon(x, y, r, core, glow):
    """A full moon in flat rings of light, narrow ones near it and wide ones far out, and with the old scars on its face."""
    v.orb(x, y, r, core, glow, 9, 1.22); px = kit.im.load()
    for a, e, q in ((-.34, -.30, .26), (.22, -.44, .15), (.34, .10, .24), (-.16, .34, .20), (-.52, .16, .11), (.10, .02, .10), (.44, .50, .12)):
        for i in range(int(-q * r) - 1, int(q * r) + 2):
            for j in range(int(-q * r) - 1, int(q * r) + 2):
                X, Y = int(x + a * r + i), int(y + e * r + j)
                if math.hypot(i, j) <= q * r and math.hypot(X - x, Y - y) < r - 1: px[X, Y] = tuple(int(c) for c in lerp(hx(core), hx(glow), .55 if i + j < -q * r * .5 else .34)) + (255,)


def sea(art):
    kit.begin(W, H); v.heaven('101a44 16245a 22306c 34407c 565290 8a6a9c c88a98 f0b08c', 5, 214); full_moon(452, 96, 34, 'fff6d8', 'f0d8c8'); q = random.Random(8); [b(q.uniform(0, W), q.uniform(0, 130), 1 + (i % 9 == 0), 1 + (i % 9 == 0), q.choice(('fff8dc', 'a8b4e0', 'ffd8c8'))) for i in range(120)]
    px, w, h = v.pen(); t_ = v.ramp('0c1a40 14285a 1e3a70 2c5288 4a74a0 a8a4b0 ffe0b4'); moon = 452
    for y in range(206, H):
        for x in range(W): d = (y - 206) / (H - 206); k = noise(x / (4 + d * 14), y * (1.0 - d * .5), 7); t = .46 - d * .22 + (k - .5) * .6; g = abs(x - moon) / (6 + d * 46); t += .62 * (1 - g * .4) if g < 1 and k > .42 + .12 * g else 0; px[x, y] = t_[int(clip(t, 0, .999) * 7)] + (255,)
    keep('pv_eve', kit.im)
    pearl.new(330, 150, 3); px = kit.im.load(); t_ = v.ramp('141c3c 26325a 40507a 647498 98a0b0 e0c8b8')                          # Mermaid Shoal, near by
    for y in range(150):
        for x in range(330):
            top = min(150, 62 + abs(x - 150) * .34 + 14 * math.sin(x * .07) + (noise(x * .11, 3, 5) - .5) * 26, 96 + abs(x - 270) * .7 + 8 * math.sin(x * .13))
            if y > top and y < 140 + 5 * math.sin(x * .05): t = .70 - (y - top) / 90 * .5 - (x - 150) / 330 * .5 + (noise(x * .16, y * .22, 6) - .5) * .5 + (.2 if y - top < 3 else 0); px[x, y] = t_[int(clip(t, 0, .999) * 6)] + (255,)
    for x, y, c in ((58, 116, 'e2647c'), (226, 110, 'f0905a'), (300, 122, 'a07ad0'), (24, 128, 'f6b8c4')): [branch(x, y, 11, a, c, 4, 3.4) for a in (1.0, 1.6, 2.2)]
    for i in range(30): b(4 + i * 11 + (i * 7) % 5, 138 + 4 * math.sin(i), 9, 2, ('fff0d8', 'a8c8e0')[i % 2])
    keep('pv_shoal', kit.im, 150, 140)
    pearl.new(330, 120, 4)                                                                                                       # the Maybe Tuesday's rail, close to us
    for i in range(6): y = 60 + i * 11; b(0, y, 330 - i * 5, 10, ('a5683a', '9a5e34', '8a5230')[i % 3]); b(0, y, 330 - i * 5, 2, 'd89a5c'); b(0, y + 9, 330 - i * 5, 1, '5e3420')
    for x in range(14, 320, 38): b(x, 16, 9, 46, '8a5230'); b(x, 16, 3, 46, 'd89a5c'); b(x + 8, 16, 1, 46, '5e3420')
    b(0, 8, 328, 10, 'b8763f'); b(0, 8, 328, 3, 'eab67c'); b(0, 17, 328, 2, '5e3420'); keep('pv_rail', kit.im, 0, 120)


def deep():
    """From the evening down to the city: one tall picture the pair sinks along."""
    h = 1440; kit.begin(W, h); v.heaven('fff0c4 f8d0a0 c8d8c0 84ccc8 50b0c0 3694b4 2878a4 1f6094 184c80 123c6c 0e305a 0a264a 0a2242 0c2a4a 123a5c', 9, h, .9); im = kit.im; v.shafts(W, h, [(60, 34, .16), (210, 56, .08), (380, 70, .0), (520, 44, -.07), (630, 26, -.16)], 'f4fff0', 74); im.alpha_composite(kit.im); kit.im = im; kit.d = ImageDraw.Draw(im); q = random.Random(2)
    for i in range(240): x, y = q.uniform(0, W), q.uniform(40, h); r = q.choice((1, 1, 1, 2, 3)); o(x, y, r, r, mix('bce8e4', '3a7ca0', y / h)); b(x - r * .5, y - r * .5, 1, 1, 'ffffff')
    im.convert('RGB').save(os.path.join(SHEETS, 'Pearl_Deep.png') if 'look' not in sys.argv else os.path.join(os.environ['S'], 'p/deep.png'), optimize=True)


def eye():
    for k, gap in enumerate((0, .12, .42, .78, 1.0)):
        kit.begin(W, H); px = kit.im.load(); sk = v.ramp('0a1c30 12283e 1c3c54 2c546c 44748a 6c9aa6 a0c4c4'); cx, cy = 320, 190
        for y in range(H):
            for x in range(W):
                u = (x - cx) / 270; low = 0 if gap else 30 * (1 - u * u); h = 128 * math.sqrt(max(0, 1 - u * u)) * gap; e = abs(y - cy - low); rim = clip((1 - abs(u)) * 7)          # a closed eye is a line that hangs down a little
                if abs(u) < 1 and e < h:
                    d = math.hypot(x - cx, y - cy); a = math.atan2(y - cy, x - cx); c = lerp(hx('7aa4ac'), hx('d8e8dc'), clip(1.1 - abs(u)))
                    if d < 142: c = lerp(hx('0c3a48'), hx('46b8a4'), clip((d - 44) / 104 + (noise(a * 11, d * .035, 2) - .5) * .8 + (noise(a * 26, d * .02, 4) - .5) * .4))
                    if 70 < d < 142: c = lerp(c, hx('f0c468'), clip((d - 70) / 84) * .62 * int(clip((y - cy + 60) / 150) * 7) / 7)
                    if 136 < d < 142: c = hx('0a2c3a')
                    if d < 64: c = hx('050d1a')
                    if math.hypot(x - 280, y - 142) < 21: c = hx('ffffff')
                    if math.hypot(x - 362, y - 234) < 11: c = hx('bcf0ec')
                    if y - cy < -h + 20: c = lerp(c, (8, 22, 40), .5 if y - cy > -h + 10 else .7)
                    px[x, y] = tuple(int(i) for i in c) + (255,)
                else:
                    r = math.hypot(u, (y - cy) / 150); t = .52 - (y - cy) / 420 - u * .10 + (noise(x * .025, y * .10, 5) - .5) * .55 + (noise(x * .2, y * .5, 7) - .5) * .14 - .30 * (abs(r - 1.14) < .022) - .22 * (abs(r - 1.34) < .018) + (-.5 if not gap and e < 3.4 * rim else .26 if h <= e < h + 8 * rim and abs(u) < 1 else -.20 if h + 8 * rim <= e < h + 14 * rim and abs(u) < 1 else 0); px[x, y] = sk[int(clip(t, 0, .999) * 7)] + (255,)
        keep(f'pv_eye{k}', kit.im)


def desk():
    """The Queen's table: a leaf of pink shell before a wall of mother-of-pearl, a jelly for a lamp and a conch for the ink."""
    kit.begin(W, H); px, w, h = v.pen(); wall, top = v.ramp('121a3a 1a2650 26386a 364e84 4c6a9c 6c8cb4 94b4cc'), v.ramp('3a1c44 6a2f50 94465e bc6872 dc9288 f0bca0 fce0c4')
    for y in range(0, 226):
        for x in range(W): u = (x % 58) / 58 * 2 - 1; t = .52 - x / W * .26 - abs(u) ** 3 * .30 + .12 * (abs(u + .35) < .12) - .12 * ((y + int(5 * u * u)) % 34 < 2) + (noise(x * .05, y * .07, 3) - .5) * .28 - (.20 if y > 205 else 0); px[x, y] = wall[int(clip(t, 0, .999) * 7)] + (255,)
    for i in range(12): x = 26 + i * 54; pearl.pearl(x, 16 + 9 * math.sin(i * 1.05) ** 2, 3.4)
    for y in range(210, H):
        for x in range(W):
            edge = 214 + 5 * abs(math.sin(x * .098)); a = math.atan2(y + 60, x - W / 2); rib = abs(math.sin(a * 21)); t = .74 - x / W * .24 - .20 * (rib < .16) + .08 * (rib > .88) - .08 * (int(math.hypot(x - W / 2, (y + 60) * 1.0)) % 23 < 2) + (noise(x * .04, y * .10, 4) - .5) * .26 + (.22 if y < edge + 3 else 0)
            if y >= edge: px[x, y] = top[int(clip(t, 0, .999) * 7)] + (255,)
            elif y > edge - 3: px[x, y] = hx('0e1430') + (255,)
    poly([(196, 40), (448, 40), (470, 330), (174, 330)], 'fff8e6'); poly([(196, 40), (448, 40), (449, 46), (195, 46)], 'ffffff'); poly([(448, 40), (456, 40), (478, 330), (470, 330)], 'c8b89c'); [b(x, 37 + (x // 5 % 3), 5, 3, 'fff8e6') for x in range(196, 448, 5)]
    [l([(196 - (y - 40) * .076, y), (448 + (y - 40) * .076, y)], 'ece0c8') for y in range(76, 330, 34)]
    jelly(96, 150, 26); b(94, 60, 3, 66, 'b98030'); b(70, 58, 52, 4, 'dfae4a'); o(556, 264, 30, 8, '5a2c48'); pearl.whelk(552, 264, 58, 62, 'gold', 5, 1.6, .3, .2, .06); o(562, 236, 17, 7, 'fff0dc'); o(562, 236.6, 13, 4.6, '141c3c'); poly([(560, 234), (604, 130), (616, 122), (606, 148), (568, 236)], 'e8f0ff'); poly([(560, 234), (604, 130), (598, 160), (566, 236)], '9cb4d8')
    keep('pv_desk', kit.im)


def lake(art):
    kit.begin(W, H); v.heaven('0a1238 0e1a48 162658 223468 34467a 50608c 7c7c98', 5, 232); full_moon(500, 74, 30, 'fff6dc', 'c8d0f0'); q = random.Random(4); [b(q.uniform(0, W), q.uniform(0, 170), 1 + (i % 11 == 0), 1 + (i % 11 == 0), q.choice(('fff8dc', 'a8b4e0'))) for i in range(150)]
    px, w, h = v.pen(); far = v.ramp('0c1a34 142644 1c3454 284464')
    for x in range(W):
        top = 196 - 34 * noise(x * .012, 2, 3) - 14 * noise(x * .05, 5, 4)
        for y in range(int(top), 236): px[x, y] = far[int(clip(.8 - (y - top) / 50 + (noise(x * .2, y * .4, 6) - .5) * .5, 0, .999) * 4)] + (255,)
    t_ = v.ramp('081430 0e2044 18305a 264a74 48708c c8d0d0')
    for y in range(228, H):
        for x in range(W): d = (y - 228) / (H - 228); k = noise(x / (4 + d * 12), y * (1.0 - d * .5), 7); t = .44 - d * .2 + (k - .5) * .6; g = abs(x - 500) / (5 + d * 34); t += .6 if g < 1 and k > .45 + .1 * g else 0; px[x, y] = t_[int(clip(t, 0, .999) * 6)] + (255,)
    keep('pv_lake', kit.im)
    im = Image.new('RGBA', (600, 330)); kit.im = im; kit.d = ImageDraw.Draw(im); px = im.load(); sk = v.ramp('0a1a30 12304a 1e4a66 2f6c84 5494a0 94c4c0')                 # the city, on the back that lifts it
    for y in range(330):
        for x in range(600):
            u = (x - 300) / 292; top = 214 + 86 * abs(u) ** 2.4
            if abs(u) < 1 and y > top: t = .72 - (y - top) / 120 * .7 - u * .2 + (noise(x * .05, y * .22, 5) - .5) * .4 + (.25 if y - top < 3 else 0); px[x, y] = sk[int(clip(t, 0, .999) * 6)] + (255,)
    names = ['h_conch_violet', 'h_scallop', 'h_coral', 'h_urchin', 'h_hall', 'h_nautilus', 'h_pot', 'h_scallop_teal', 'h_scallop_coral']
    for i in range(20):
        x = 34 + i * 28; u = (x - 300) / 292; g = 220 + 86 * abs(u) ** 2.4
        if abs(x - 300) > 92: lay(im, names[(i * 4 + 1) % 9], art, x, g + 2, .44)
    lay(im, 'h_palace', art, 300, 226, .52)
    for i in range(13):
        x = 52 + i * 41; u = (x - 300) / 292; g = 236 + 80 * abs(u) ** 2.4
        if abs(x - 300) > 70: lay(im, names[(i * 5 + 2) % 9], art, x, g + 2, .52)
    for x in (236, 364, 210, 390): lay(im, 'p_lamp2', art, x, 244, .6)
    keep('pv_rise', im)
    for f in range(3):
        kit.begin(W, 84); px = kit.im.load()
        for x in range(W):
            top = 26 + 7 * math.sin(x * .03 + f * 2.1) + 4 * math.sin(x * .11 + f * 2.1)
            for y in range(int(top), 84): e = y - top; t = .62 - e / 84 + (noise(x * .09, y * .35, 5 + f) - .5) * .5; px[x, y] = (hx('f4fff8') if e < 3 else hx('a8d4d8') if e < 7 and noise(x * .3, y, f) > .4 else t_[int(clip(t, 0, .999) * 6)]) + (255,)
        keep(f'pv_front-{f}', kit.im)
    pearl.new(230, 110, 6)                                                                                                       # Amberlake's pier
    for i in range(4): y = 52 + i * 9; b(0, y, 214 - i * 4, 8, ('6e4a34', '5e3e2c')[i % 2]); b(0, y, 214 - i * 4, 2, 'a87850')
    for x in (30, 96, 160, 204): b(x, 40, 8, 70, '4a3024'); b(x, 40, 3, 70, '8a6044')
    b(196, 14, 3, 40, '4a3024'); jelly(198, 14, 6); keep('pv_pier', kit.im, 0, 110)


def fathom():
    """She is not a monster. She is somebody who slept very well."""
    for f in range(4):
        w = math.sin(f / 4 * math.tau); pearl.new(470, 210, 2); body = lambda x, y: ((x - 175) / 165) ** 2 + ((y - 104) / (74 if y < 104 else 66)) ** 2 if x < 175 else ((x - 175) / 215) ** 2 + ((y - 104 - (x - 175) * .02 * w * 3) / max(6, (74 if y < 104 else 66) * (1 - ((x - 175) / 215) ** 1.5 * .72))) ** 2; px = kit.im.load(); sk = v.ramp('12304a 1e4a66 2f6c84 4a8c9c 78b4b4 b0dcd0'); be = v.ramp('5a88a0 8ab0b8 c0d8d0 e8f0dc')
        for y in range(210):
            for x in range(470):
                k = body(x, y)
                if k < 1:
                    low = y > 122 + (x - 20) * .02 + 12 * math.sin(x * .012); t = .72 - (y - 34) / 150 * .6 + (noise(x * .05, y * .16, 5) - .5) * .25; px[x, y] = (be[int(clip(.9 - (y - 120) / 80 - (.35 if (y - 120) % 9 < 2 and x < 260 else 0), 0, .999) * 4)] if low else sk[int(clip(t, 0, .999) * 6)]) + (255,)
        X, Y = 382, 106 + w * 8; poly([(X - 20, Y - 12), (X + 30, Y - 14 + w * 6), (X + 80, Y - 46 + w * 20), (X + 74, Y - 8 + w * 14), (X + 50, Y + 4 + w * 8), (X + 78, Y + 26 + w * 16), (X + 34, Y + 16 + w * 6), (X - 20, Y + 14)], '2f6c84'); poly([(X + 30, Y - 14 + w * 6), (X + 80, Y - 46 + w * 20), (X + 74, Y - 8 + w * 14), (X + 46, Y - 4 + w * 8)], '4a8c9c')
        poly([(150, 146), (196, 142), (176, 182 + w * 10), (138, 196 + w * 14), (140, 172)], '1e4a66'); poly([(150, 146), (180, 143), (150, 186 + w * 12), (138, 196 + w * 14), (140, 172)], '2f6c84')
        o(70, 104, 9, 10, '0a1a2c'); o(67, 100, 3.4, 3.6, 'ffffff'); o(73, 109, 1.6, 1.6, 'bcf0ec'); [b(54 + i, 118 - abs(i - 9) * 0, 1, 1, '12304a') for i in range(0)]; l([(22, 128), (60, 136), (104, 132)], '12304a', 3); o(94, 124, 9, 4, 'e89a98')
        for i in range(24): a = i * 2.4; x, y = 120 + (i * 37) % 210, 52 + (i * 23) % 50; b(x, y, 3, 3, 'b0dcd0' if i % 2 else 'dcfaec')
        keep(f'pv_fathom-{f}', kit.im, 200, 105)


def make():
    art = houses(); city(art); street(art); sea(art); deep(); eye(); desk(); lake(art); fathom()


if __name__ == '__main__':
    make()
    if 'look' in sys.argv:
        names = [n for n in parts if not n.endswith(('-1', '-2', '-3')) and not n.startswith('pv_eye') or n in ('pv_eye3',)]; x = y = row = 0; out = Image.new('RGBA', (2300, 2700), '#20304a')
        for n in names:
            im = parts[n][0]
            if x + im.width > 2300: x = 0; y += row + 6; row = 0
            out.alpha_composite(im, (x, y)); x += im.width + 6; row = max(row, im.height)
        out = out.crop((0, 0, 2300, y + row)); out.resize((out.width // 2, out.height // 2), Image.BOX).save(os.path.join(os.environ['S'], 'p/scenes.png')); print(out.size)
    else: longblue.pack(parts, 'PearlScenes')
