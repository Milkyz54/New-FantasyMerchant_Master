"""The moving pictures of the opening story and of the title screen: 480 by 270 pixels, shown four times as large. Every page is a
pile of layers; UI/Story/IntroStoryStage slides the wide ones past each other. Rock, sky, trees and masonry are painted by vista.py;
houses, people and beasts come from the finished sheet, so run pack.py first. Run from this folder:  python3 story.py [page numbers]
"""
import math, os, random, sys
from multiprocessing import Pool
from PIL import Image
import kit
from kit import OUT, b, o, l, poly
from clay import Clay, noise, fur, scales
from leaves import LEAF, canopy, boulder
import vista as v
from vista import hx, lerp, clip, mood

W, H, WIDE = 480, 270, 960
_sheet = {}


def world(name):
    """A picture from the finished sheet."""
    if not _sheet:
        _sheet[''] = Image.open(os.path.join(OUT, 'World.png')).convert('RGBA')
        for line in open(os.path.join(OUT, 'World.txt')):
            p = line.split()
            if len(p) == 7: _sheet[p[0]] = tuple(map(int, p[1:5]))
    x, y, w, h = _sheet[name if name in _sheet else name + '-0']; return _sheet[''].crop((x, y, x + w, y + h))


def begin(w, h, seed=1): kit.begin(w, h); random.seed(seed)
def keep(name): kit.im.save(os.path.join(OUT, 'Story', name + '.png'), optimize=True)


def small(im, size):
    """The same picture farther away: averaged down, then drawn again with few colours so it stays crisp."""
    im = im.resize((max(1, round(im.width * size)), max(1, round(im.height * size))), Image.BOX); a = im.getchannel('A').point(lambda k: 255 if k > 128 else 0)
    im = im.convert('RGB').quantize(26, dither=Image.Dither.NONE).convert('RGBA'); im.putalpha(a); return im


def put(what, x, g, size=1, flip=False, mul=None, add=(0, 0, 0), lit=True, haze=None, t=0):
    """Stands a picture with the middle of its foot at (x, g). mul and add change its light, haze fades it into the distance."""
    im = world(what) if isinstance(what, str) else what
    if flip: im = im.transpose(Image.FLIP_LEFT_RIGHT)
    if size != 1: im = small(im, size)
    if mul: im = mood(im, mul, add, lit)
    if t: h = hx(haze); im = mood(im, (1 - t,) * 3, tuple(q * t for q in h), False)
    kit.im.alpha_composite(im, (round(x - im.width / 2), round(g - im.height))) if x - im.width / 2 >= 0 and g - im.height >= 0 else kit.im.paste(im, (round(x - im.width / 2), round(g - im.height)), im)


def turret(x, g, w, h, cone, tones, roof, seed=0, lit='ffd27a', flag=None):
    """A round tower of small stones with a pointed roof, its light side to the left."""
    px, W_, H_ = v.pen(); tones, roof = v.ramp(tones), v.ramp(roof); n = len(tones)
    for i in range(w):
        u = (i + .5) / w; side = .80 - abs(u - .27) * 1.15
        for j in range(h):
            row = j // 4; seam = j % 4 == 3 or (i + row * 3 + seed) % 6 == 0; t = side - .13 * seam + (noise((i + row * 3) // 6 + row * 9.1, row * 1.7, seed) - .5) * .26 - (.16 if j < 3 else 0); X, Y = x + i, g - h + j
            if 0 <= X < W_ and 0 <= Y < H_: px[X, Y] = tones[int(clip(t, 0, .999) * n)] + (255,)
    top = g - h
    for i in range(-2, w + 2):                                           # a jutting gallery with teeth
        for j in range(4):
            if j == 0 and (i // 2) % 2: continue
            px[x + i, top - 3 + j] = tones[int(clip(.86 - abs((i + .5) / w - .25) * 1.0 - .25 * (j == 3), 0, .999) * n)] + (255,)
    for j in range(cone):
        r = (w / 2 + 2.6) * ((j + 1) / cone) ** 1.12
        for i in range(int(-r), int(r + 1)):
            t = .62 - i / max(1, r) * .42 - .20 * (j % 3 == 2) + (noise(i * .8, j * .5, seed) - .5) * .3; X, Y = int(x + w / 2 + i), top - 3 - cone + j
            if 0 <= X < W_ and 0 <= Y < H_: px[X, Y] = roof[int(clip(t, 0, .999) * len(roof))] + (255,)
    for j in range(9, h - 7, 12): b(x + w * .42, top + j, 2, 4, lit if noise(j, seed, 2) > .35 else '2a2c42'); b(x + w * .42, top + j - 1, 2, 1, '2a2c42')
    if flag: l([(x + w / 2, top - 3 - cone), (x + w / 2, top - 13 - cone)], '3a3448'); poly([(x + w / 2 + 1, top - 13 - cone), (x + w / 2 + 10, top - 11 - cone), (x + w / 2 + 1, top - 8 - cone)], flag)


def rippled(y0, y1, inside, tones, seed, mirror=.55, glint=.80, sparkle='fffbe0'):
    """Still water: the picture above it upside down and broken by ripples, with light lying on the crests."""
    px, w, h = v.pen(); src = kit.im.copy().load(); tones = v.ramp(tones); n = len(tones); sp = hx(sparkle)
    for y in range(y0, y1):
        d = (y - y0) / max(1, y1 - y0); wide = 2 + d * 9
        for x in range(w):
            if not inside(x, y): continue
            shift = int((noise(x / 14 / (.6 + d), y * 1.9, seed) - .5) * 5 * (.4 + d * 2)); up = src[int(clip(x + shift, 0, w - 1)), int(clip(y0 - (y - y0) * 1.25 - 1 + shift * .4, 0, h - 1))]; k = noise(x / wide, y * 1.35, seed + 1); t = .72 - d * .55 + (k - .5) * .9; c = tones[int(clip(t, 0, .999) * n)]
            if up[3]: c = lerp(c, up[:3], mirror * (1 - d * .6) * (.45 + .55 * (k > .42)))
            if k > glint + d * .08: c = lerp(c, sp, .62)
            px[x, y] = c + (255,)


def leafy(spots, seed, tones='green', density=.95, blossom=None): random.seed(seed); canopy(spots, LEAF[tones] if tones in LEAF else tones.split(), blossom, density)


SHADE = '081a20 0c2629 12362f 1c4a36 2f6640 4f8a45 86b450'.split()          # leaves close by, against the light
DAY = '16402f 215638 337144 4f8f48 7bb04e aecb5c d8e27a'
ROCK = '2f4454 41586a 56707c 74888a 98a294 bfb79c e2d2ac'
COLD = '1f2636 2c3547 3c475a 505c6c 6b7580 8c918f b1ae9c'
EARTH = '3f2a22 5e3f2c 81593a a4784c c49a63 dcbb80 efd8a2'
TIMBER = '1c0f12 301a18 4a2a1f 673d28 875534 a87246 cb9660 e8bf84'
BARKS = '140d14 241719 38231f 513327 6e4a32 8f6641 b38a58'
FLOWERS = (('f6f0e0', 'f2b83a'), ('f7c948', 'fff2b0'), ('e2647c', 'ffd0d0'), ('7f8fe0', 'dfe4ff'), ('d8483c', 'ffc08a'))


def bough(seed, line, tones=SHADE, thick=15, x0=-10, x1=W + 10, step=9):
    """Leaves hanging into the picture from above, down to line(x)."""
    dice = random.Random(seed); spots = []; tones = tones.split() if isinstance(tones, str) else tones
    for x in range(x0, x1, step):
        low = line(x)
        if low <= 0: continue
        y = low - dice.uniform(3, 7)
        while y > -thick: spots.append((x + dice.uniform(-5, 5), y, thick * dice.uniform(.55, 1.0))); y -= thick * .85
    random.seed(seed); canopy(spots, tones, None, .9)
    for x in range(x0, x1, 3):                                           # single leaves at the ragged edge
        low = line(x) + dice.uniform(2, 9); k = dice.randint(1, 4)
        if line(x) > 0: b(x, low, 2, 2, tones[k]); b(x + 1, low + 2, 1, 2, tones[max(0, k - 1)])


def birds():
    for f in range(4):                                                   # a far bird: wings up, level, down, level
        begin(16, 10); e = (-4, -1, 2, -1)[f]; l([(8, 5), (4, 5 + e), (1, 6 + e * .4)], '34506e'); l([(8, 5), (12, 5 + e), (15, 6 + e * .4)], '34506e'); b(7, 5, 3, 1, '22384e'); keep(f'bird-{f}')


def signpost(x, g, word, wide=None):
    """A board on a post with carved, gilded letters."""
    n = sum(len(kit.GLYPHS[ch].split()[0]) + 1 for ch in word) - 1; w = wide or n + 14; v.beam(x - 4, g - 62, x + 4, g, TIMBER, 66); v.beam(x - w // 2, g - 56, x + w // 2, g - 39, TIMBER, 67, .06); a = x - n // 2
    for s in (-1, 1): b(x + s * (w // 2 - 3), g - 53, 1, 1, '1c0f12'); b(x + s * (w // 2 - 3), g - 43, 1, 1, '1c0f12')
    for ch in word:
        rows = kit.GLYPHS[ch].split()
        for j, row in enumerate(rows):
            for i, q in enumerate(row):
                if q == '1': b(a + i, g - 51 + j, 1, 2, '1c0f12')
        for j, row in enumerate(rows):
            for i, q in enumerate(row):
                if q == '1': b(a + i, g - 51 + j, 1, 1, 'ffe2a4' if j < 4 else 'eebc68')
        a += len(rows[0]) + 1


def pot(x, g, seed, cols, r=8, tones='4a1f1a 7a3322 a84c2c cf7040 eaa062 fbd098'):
    """A clay pot of flowers."""
    px, w, h = v.pen(); t_ = v.ramp(tones); dice = random.Random(seed)
    for j in range(int(r * 1.7)):
        half = r * (.72 + .30 * math.sin(math.pi * (j / (r * 1.7)) ** .8)) if j > 2 else r * .92
        for i in range(int(-half), int(half) + 1):
            t = .74 - abs(i / half + .35) * .62 + (.18 if j < 3 else 0) - (.3 if j == 3 else 0) - (.12 if j == int(r) else 0) + (noise(i * .7, j * .7, seed) - .5) * .16; X, Y = int(x + i), int(g - r * 1.7 + j)
            if 0 <= X < w and 0 <= Y < h: px[X, Y] = t_[int(clip(t, 0, .999) * len(t_))] + (255,)
    top = g - r * 1.7; v.creep(lambda q: (x + q.uniform(-r, r) * .8, top + 1), 9, '143324 215638 3c7a40 6ca04a a8cc5c', seed, r * 1.2, 2)
    for _ in range(int(r * 2)):
        a, e = x + dice.gauss(0, r * .55), top - dice.uniform(1, r * 1.1); c, z = dice.choice(cols); b(a - 1, e, 3, 1, c); b(a, e - 1, 1, 3, c); b(a, e, 1, 1, z)


def ivy(x0, x1, y0, y1, seed, tones='0f2c28 1b4636 2f6640 548c48 8ab858', dense=.5):
    """Leaves climbing over stone."""
    dice = random.Random(seed); t = tones.split()
    for _ in range(int((x1 - x0) * (y1 - y0) * .16 * dense * 2)):
        x, y = dice.uniform(x0, x1), y0 + (y1 - y0) * dice.random() ** 1.6
        if noise(x * .10, y * .07, seed) < 1 - dense: continue
        k = dice.randint(1, len(t) - 1); b(x, y, 3, 2, t[k - 1]); b(x, y, 2, 1, t[k])


def valley():
    """The overlook above Amberlake: the lake between its cliffs, the old keep, the town on the shore, and an oak to stand under."""
    begin(W, H); v.heaven('2c5f9c 3a78b0 5296c4 74b4d0 9ccdd6 c6dfd2 ece6c0 f8e2ac', 3, 156); v.orb(292, 50, 12, 'fffbe2', 'fdf0c4', 2, 1.8); v.wisps(16, 'dcebe4 c4dfe2 eef0dc', 5, 12, 96, (24, 80), False); keep('arrive_sky')
    begin(WIDE, 90); v.cumulus([(80, 60, 120, 26), (250, 74, 160, 30), (470, 52, 110, 22), (640, 70, 170, 32), (860, 58, 130, 24)], 'fbf6e2 e6ebe2 c9dde0 aeccd9 98bcd2', 11, 'c2dcdc'); keep('arrive_far')
    begin(WIDE, 150); v.cumulus([(130, 128, 230, 76), (430, 104, 150, 44), (700, 134, 260, 88), (905, 100, 120, 38)], 'fffdf2 f7f3e4 dfe7e6 bcd2de 97b7d0 7ea2c4', 12, 'c6dde0'); keep('arrive_near')
    begin(W, H, 4); air = 'b9d8d4'
    v.cliffs([(250, 88, 64, 1.3), (212, 98, 60, 1.4), (318, 96, 60, 1.4)], '7aa9bb 86b3c0 94bdc6 a4c8cc b6d2ce', 21, 150, 'c4dcd4', 292, 1.0, None, fall=1.0, blur=.6)
    v.cliffs([(150, 84, 62, 1.8), (90, 40, 74, 2.8), (30, 26, 70, 3.0)], '3a5a72 4b6d80 61848f 7e9c9c 9db0a2 bfc3a4 dfd4ac', 22, 158, air, 292, 1.2, '3f7466 5a9068 82ac6c acc47c', fall=1.6, blur=.6)
    v.cliffs([(356, 96, 54, 1.8), (404, 66, 66, 2.8), (452, 58, 74, 3.6)], '35546c 46677c 5c7e8c 7a989a 9aae a0'.replace('9aae a0', '9aaea0') + ' bcc1a2 ddd2aa', 23, 158, air, 292, 1.2, '3f7466 5a9068 82ac6c acc47c', fall=1.6, blur=.55)
    st, rf = '46546c 5c6a7c 78848c 9a9c9a bfbca4 e2d8b2', '45384e 6a4a58 95605a bc7a5a dd9f66 f2c684'                                   # the keep on its rock
    for x, g, w, h, c, fl in ((420, 62, 14, 40, 22, 'd9604e'), (399, 66, 10, 26, 14, None), (442, 66, 11, 30, 16, None), (454, 72, 9, 22, 13, None)): turret(x, g, w, h, c, st, rf, x, flag=fl)
    v.stones([(58 + i * 4, 4, 392, 464) for i in range(4)], '46546c 5c6a7c 78848c 9a9c9a bfbca4 d8d0ac', 5, wide=1.5); [b(x, 56, 3, 2, '9a9c9a') for x in range(392, 464, 5)]
    for x, g, w, h, c, fl in ((410, 78, 12, 26, 14, None), (434, 80, 12, 28, 15, None)): turret(x, g, w, h, c, st, rf, x + 1, flag=fl)
    b(425, 66, 7, 9, '2a3048'); b(426, 65, 5, 1, '2a3048'); v.crowns([(x, 80 + x % 4, 4 + x % 2) for x in (390, 398, 406, 424, 430, 450, 458, 466)], 'a9c67c 7faa70 58886a 3f6c62', 24)
    shore = lambda x: 146 + 3 * math.sin(x * .03); v.conifers(lambda x: 144 + 3 * math.sin(x * .05), '3a6c78 4a8280 60987f 80ae86 a2c48c', 31, (6, 12), 4, hx(air)); v.crowns([(x, 146 + (x * 7) % 3, 4 + x % 2) for x in range(4, 480, 11)], 'a9c880 86b27a 649a76 4c8472 3c6e6c', 32)
    near = lambda x: 184 + 5 * math.sin(x * .021 + 2.2) - 16 * math.exp(-((x - 480) / 60) ** 2) - 14 * math.exp(-((x - 70) / 80) ** 2) - 9 * math.exp(-((x - 236) / 70) ** 2)
    rippled(146, 204, lambda x, y: y >= shore(x), '1f5486 286a98 348ab0 4fa2be 78bcc8 a8d6d0', 41, .5, .86); water = kit.im.copy().load()
    for x in range(W):                                                   # a pale line of foam along the far shore
        if noise(x * .3, 1, 9) > .35: kit.im.putpixel((x, int(shore(x))), hx('d8ead8') + (255,))
    v.meadow(near, DAY, 51, 214, lambda x, y: .12, .7)
    for x in range(W):
        if noise(x * .3, 4, 9) > .3: kit.im.putpixel((x, int(near(x)) - 1), hx('e8e6bc') + (255,))
    fir = '1a443e 26604c 3a7a56 5a965a 86b062'; v.conifers(lambda x: near(x) + 3, fir, 52, (13, 24), 7, None, x0=404); v.conifers(lambda x: near(x) + 2, fir, 53, (12, 22), 7, None, x1=128)
    far = dict(size=.27, mul=(.88, .94, .96), add=(18, 22, 22)); mid = dict(size=.33, mul=(.98, 1, .97), add=(6, 8, 6))
    for n, x, g in (('b_EC002', 194, 181), ('b_MARKET_HALL', 254, 179), ('shop_Pharmacy', 222, 180), ('b_SV004', 286, 181), ('b_RS002', 166, 184), ('shop_Seed', 308, 184)): put(n, x, g, **far)
    v.crowns([(x, 185 + x % 3, 4 + x % 2) for x in (150, 180, 208, 238, 272, 298, 322, 334)], 'd6e070 a4c456 6a9c48 427a42 28583c', 54)
    for n, x, g in (('shop_Cake', 180, 192), ('house', 212, 194), ('b_RS002', 262, 193), ('shop_Fishing', 296, 192), ('shop_Livestock', 324, 193)): put(n, x, g, **mid)
    v.crowns([(x, 196 + x % 3, 5 + x % 3) for x in (158, 194, 236, 280, 310, 342, 350)], 'd6e070 a4c456 6a9c48 427a42 28583c', 55)
    b(330, 186, 34, 2, 'a87246'); b(330, 188, 34, 1, '4a2a1f'); [b(x, 188, 1, 4, '4a2a1f') for x in range(332, 364, 6)]                    # the landing stage and a boat
    poly([(368, 186), (384, 186), (381, 190), (371, 190)], '673d28'); b(368, 186, 17, 1, 'cb9660'); l([(376, 185), (376, 172)], '4a2a1f'); poly([(377, 172), (385, 183), (377, 184)], 'f6ead0')
    keep('arrive_valley'); done = kit.im.copy().load(); open_ = lambda x, y: done[x, y] == water[x, y] and water[x, y][3]
    for f in range(3):                                                   # light dancing on the lake
        begin(W, 40, f + 60); q = random.Random(f * 17 + 2)
        for _ in range(90):
            x, y = q.randrange(100, 440), q.randrange(3, 38); n = q.randint(2, 6) if abs(x - 292) > 40 else q.randint(4, 11); all(open_(min(W - 1, x + i), y + 146) for i in range(n)) and b(x, y, n, 1, 'fffbe0' if q.random() < .6 else 'd2efe4')
        keep(f'arrive_glint-{f}')
    # where the traveller stands
    begin(W, H, 5); floor = lambda x: 197 + 2 * math.sin(x * .05) - 10 * math.exp(-((x - 10) / 60) ** 2); shade = lambda x, y: -.26 * clip((130 - x) / 110) - .10 * clip((x - 400) / 80) + .12 * math.exp(-((x - 250) / 90) ** 2); grass = '0f2c28 17402f 245636 3c7440 649646 98b954 cbd870'
    left, right = lambda y: 186 - (y - 198) * .9 + 7 * math.sin(y * .16), lambda y: 276 + (y - 198) * 1.0 + 6 * math.sin(y * .13 + 1)
    v.meadow(floor, grass, 61, None, shade, 1.2); v.path(left, right, 199, H, '33262a ' + EARTH, 62, 10, 3, light=lambda x, y: .08 - .2 * abs(x - 232) / 130); v.creep(lambda q: (lambda y: ((left(y) if q.random() < .5 else right(y)) + q.uniform(-3, 3), y))(q.uniform(200, 276)), 260, grass, 63, 6, 4)
    v.wall(384, W, 180, 232, '161c2a ' + COLD, 64, 10, light=lambda x, y: .10 * clip((430 - x) / 60)); v.stones([(175, 6, 380, W)], '1c2434 4a5666 6b7682 8c948f b4b4a0 d6d0b0', 65, wide=3.0); signpost(412, 180, 'AMBERLAKE'); ivy(430, W, 172, 226, 5); pot(462, 176, 3, FLOWERS[:3]); pot(372, 214, 4, FLOWERS[1:], 9)
    v.creep(lambda q: (q.uniform(380, W), 234 + q.uniform(-2, 3)), 70, grass, 66, 9, 5); v.blooms(60, lambda q: (q.choice((q.uniform(40, 170), q.uniform(320, 470))), q.uniform(214, 266)), FLOWERS, 67, 1.4)
    keep('arrive_hill')
    begin(W, H, 6); v.bark(lambda y: -8 - 10 * clip((y - 150) / 50) ** 2, lambda y: 34 + 5 * math.sin(y * .035) + 34 * clip((y - 160) / 50) ** 2 + 22 * clip((50 - y) / 50) ** 1.5, 0, 212, BARKS, 71); v.creep(lambda q: (q.uniform(0, 74), 214 + q.uniform(-3, 4)), 60, grass, 72, 9, 5)
    arm = lambda x: 24 - 26 * clip((x - 40) / 150) ** .8; v.bark(lambda y: 0, lambda y: 0, 0, 0, BARKS, 1); px = kit.im.load(); bk = v.ramp(BARKS)
    for x in range(36, 200):                                             # a limb reaching over the view
        a = arm(x); th = 13 * (1 - (x - 36) / 180)
        for j in range(int(th)):
            y = int(a + j + 2 * math.sin(x * .07))
            if 0 <= y < H: px[x, y] = bk[int(clip(.70 - j / th * .6 + (noise(x * .06, j * .7, 8) - .5) * .5, 0, .999) * len(bk))] + (255,)
    keep('arrive_oak')
    begin(W + 12, 100); leaves = lambda x: 42 + 10 * math.sin(x * .05) - 38 * clip((x - 70) / 120) + 44 * clip((x - 448) / 32) + 14 * math.exp(-((x - 340) / 30) ** 2) + 4 * math.sin(x * .21)
    bough(73, lambda x: leaves(x - 6), x1=W + 22); keep('arrive_leaves')


def travellers(q, x, y):
    """Grandfather with the reins, and a child beside him."""
    skin, coat, hat, beard, vest, cap = (k.split() for k in ('6a3420 9a5230 c87c4c e8a670 f8c890 ffe2b4', '142a2c 1f4440 2e6654 44896a 6cae80 a2d09c', '4a2c14 76491e a8702c d29c44 eec468 ffe69a', '8a8490 aea8b0 ccc8cc e4e2e0 f6f4ee ffffff', '4a1518 7a2220 a83a2a d0583a ec8656 ffb888', '1a2444 2a3c6e 3e5c9c 5c84c4 88b0e0 c0dcf8'))
    c = q.lump(z=2); c.limb(vest, (x + 17, y + 1, 5), (x + 17, y - 6, 4)); c.limb(vest, (x + 19, y - 4, 2.2), (x + 24, y, 1.8)); c.ball(skin, x + 18, y - 13, 5.4, 5); h = q.lump(z=5); h.ball(cap, x + 17, y - 17, 5.6, 3.4); h.limb(cap, (x + 20, y - 15, 1.4), (x + 25, y - 15, 1))
    g = q.lump(z=4); g.limb(coat, (x, y + 2, 8), (x + 1, y - 9, 6)); g.limb(coat, (x + 3, y - 8, 3.4), (x + 10, y - 3, 3)); g.ball(skin, x + 12, y - 3, 2.2); g.limb(coat, (x + 4, y + 3, 4), (x + 12, y + 4, 3.4), (x + 14, y + 11, 2.8)); g.ball(skin, x + 3, y - 19, 6, 5.8); f = q.lump(z=7); f.slab(beard, [(x - 1, y - 18), (x + 9, y - 18), (x + 8, y - 11), (x + 4, y - 6), (x + 1, y - 10)], rise=1.4); t = q.lump(z=8); t.ball(hat, x + 3, y - 24, 10, 2.6); t.ball(hat, x + 2, y - 27, 5.6, 4.4); q.mark(x + 6, y - 20, '20141a', 1, 2); q.mark(x + 20, y - 13, '20141a', 1, 2)


def wagon(f):
    """Grandfather's shop on wheels: carved panels under a shingled bow roof, drawn by the bay horse."""
    begin(250, 136, 5); g = 126; bob = (0, 1, 1, 0)[f]; y = g - 28 + bob; px, w_, h_ = v.pen(); panel, gold = v.ramp('12282e 1b3e42 285a58 38786e 559a84 86bea0'), v.ramp('5a3210 8a5418 bc8026 e6b044 ffdc7c')
    for i in range(210): d = abs(i - 105) / 105; [px.__setitem__((20 + i, g + j - 2), (20, 16, 30, 110)) for j in range(int(6 * math.sqrt(1 - d * d)))]
    v.beam(120, y + 2, 176, y + 6, TIMBER, 3)                            # shafts
    horse = mood(world(f'animal_horse-{(2, 3, 2, 3)[f]}'), (1, 1, 1)); kit.im.alpha_composite(horse, (178, g - horse.height + (f in (1, 3)))); l([(162, y - 14), (178, y - 10), (206, g - 40)], '2a1512'); l([(150, y + 3), (196, g - 24), (208, g - 26)], '3a1e14', 2); l([(196, g - 40), (194, g - 24)], '3a1e14', 2)
    for i in range(24, 134):                                             # the body: painted boards between gilded rails
        for j in range(y - 38, y + 1):
            u = (i - 24) % 10; t = .62 - (i - 24) / 110 * .22 - (.34 if u == 9 else 0) + (.12 if u == 0 else 0) + (noise(i * .6, j * .10, 4) - .5) * .30 - (.26 if j < y - 32 else 0) - (.10 if j > y - 5 else 0); px[i, j] = panel[int(clip(t, 0, .999) * 6)] + (255,)
    for e, n in ((y - 38, 3), (y - 14, 2), (y - 1, 3)):
        for i in range(22, 136): [px.__setitem__((i, e + j), gold[int(clip(.74 - j * .26 - (i - 22) / 300 - .2 * (i % 9 == 0), 0, .999) * 5)] + (255,)) for j in range(n)]
    for a in range(30, 132, 14): o(a, y - 7, 3, 3, '8a5418'); o(a - .4, y - 7.4, 2, 2, 'ffdc7c'); b(a, y - 7, 1, 1, 'b83a2c')
    for a in (22, 78, 132): v.beam(a, y - 38, a + 4, y + 2, TIMBER, a)
    b(33, y - 34, 40, 19, '1c0f12')                                      # the hatch, full of goods, under a striped awning
    for i in range(35, 71):
        for j in range(y - 33, y - 16): t = 1 - math.hypot((i - 53) / 24, (j - y + 26) / 14) * .8; px[i, j] = v.ramp('5a2a18 8f4a20 c87a2c f0ac48 ffd884')[int(clip(t, 0, .999) * 5)] + (255,)
    for i, (p, k) in enumerate((('d8483c', 0), ('7ab648', 1), ('f0a030', 0), ('6cc3d0', 1), ('b77fd8', 0), ('e8d080', 1))): o(38 + i * 6, y - 19 - k, 2.6, 3 + k, kit.mix(p, '2b2038', .45)); o(37.4 + i * 6, y - 20 - k, 1.8, 2.2 + k, p); b(37 + i * 6, y - 22 - k, 1, 1, 'fff8e0')
    b(35, y - 27, 36, 1, '4a2a1f'); [b(36 + i * 5, y - 31, 3, 4, ('c8463c', '5c9a8a', 'e0b050', '7a6ab0')[i % 4]) for i in range(7)]
    for j in range(10):                                                  # the awning, leaning out over the goods
        for i in range(-j // 4, 46 + (j + 2) // 4):
            c = min(5, max(0, i // 8))
            if j == 9 and (i % 8 in (0, 7)): continue
            b(30 + i, y - 38 + j, 1, 1, (('d8583a', 'b83a2c', '8a2420') if c % 2 == 0 else ('fff2cc', 'e0d0a8', 'b8a888'))[min(2, j // 4)])
    v.beam(30, y - 15, 76, y - 11, TIMBER, 9, .1)
    v.beam(84, y - 34, 130, y - 31, TIMBER, 11); v.planks(108, 128, y - 31, y, TIMBER, 12, size=5); o(124, y - 15, 1.4, 1.4, 'ffdc7c')                           # window and door
    b(87, y - 31, 17, 16, '2a1512'); b(89, y - 29, 13, 12, 'ffc860'); b(89, y - 29, 13, 4, 'ffe8a0'); b(95, y - 29, 1, 12, '4a2a1f'); b(89, y - 24, 13, 1, '4a2a1f'); [b(a, y - 31, 4, 16, 'a84c2c') or b(a, y - 31, 1, 16, 'e08050') for a in (83, 104)]
    v.creep(lambda q: (q.uniform(86, 105), y - 13), 9, '143324 215638 3c7a40 6ca04a a8cc5c', 6, 5, 1); [b(87 + i * 3, y - 18 + i % 2, 2, 2, FLOWERS[i % 5][0]) for i in range(6)]; v.beam(85, y - 13, 106, y - 10, TIMBER, 14)
    shingle = v.ramp('2a1522 47222c 6e3432 97503a be7844 e2a860 f8d490')                                                                                # roof
    for i in range(12, 146):
        u = (i - 79) / 67; arch = 31 * math.sqrt(max(0, 1 - u * u * .80)); top = y - 38 - arch + 13 + 7 * abs(u) ** 5
        for j in range(int(top), y - 36):
            k = (j - top) / max(1, y - 36 - top); row = int(k * 7 + .001); t = .80 - k * .50 - u * .20 - (.26 if (k * 7) % 1 > .74 else 0) - (.20 if (i + row * 4) % 8 == 0 else 0) + (noise((i + row * 4) // 8, row, 6) - .5) * .34; px[i, j] = shingle[int(clip(t, 0, .999) * 7)] + (255,)
        px[i, y - 36] = px[i, y - 35] = v.hx('e6b044' if i % 4 else '8a5418') + (255,)
        if i % 8 < 5: px[i, y - 34] = v.hx('bc8026') + (255,)
    v.wall(98, 106, y - 72, y - 56, '1c2434 4a5666 6b7682 8c948f b4b4a0', 5, 4); b(96, y - 74, 12, 3, '8c948f'); b(96, y - 74, 12, 1, 'd6d0b0')                         # stove pipe of stone
    for a, e, n in ((40, 0, 5), (52, 0, 7), (114, 0, 6)): l([(a, y - 33), (a, y - 33 + n)], '2a1512')
    v.planks(8, 22, y - 18, y + 1, TIMBER, 21, size=5); v.beam(7, y - 20, 23, y - 17, TIMBER, 22, .1); v.beam(6, y, 26, y + 3, TIMBER, 23); o(15, y - 24, 7, 6, '6b4a30'); o(14, y - 25, 5.6, 4.6, 'b08850'); o(13, y - 26, 3, 2.4, 'e0c080'); b(9, y - 21, 13, 1, '3a2418')     # crate and sack behind
    v.beam(134, y - 6, 164, y - 2, TIMBER, 24, .1); v.beam(158, y - 2, 162, y + 8, TIMBER, 25); l([(134, y - 33), (147, y - 37)], '2a2530', 2); b(143, y - 36, 8, 10, 'e88a30'); b(144, y - 35, 6, 8, 'ffdc7c'); b(145, y - 34, 3, 5, 'fffbe0'); b(142, y - 38, 10, 2, '2a2530'); b(142, y - 26, 10, 2, '2a2530')
    body = kit.im; q = Clay(250, 136); travellers(q, 144, y - 8); q.fire(); men = kit.im; kit.im = body; kit.d = kit.ImageDraw.Draw(body); body.alpha_composite(men); l([(157, y - 11), (180, y - 14), (214, g - 45)], '2a1512')
    v.beam(28, y + 2, 142, y + 7, TIMBER, 26, -.05); iron = '1c1a26 3a3a4a 6a6e7c a8acb0'.split()
    for cx, r in ((52, 19), (116, 19)):                                  # wheels
        cy = g - r
        for i in range(-r - 1, r + 2):
            for j in range(-r - 1, r + 2):
                d = math.hypot(i, j); t = .6 - (i + j) / r * .28
                if d <= r + .4 and d > r - 1.6: px_ = iron[int(clip(t, 0, .999) * 4)]
                elif r - 5 < d <= r - 1.6: px_ = TIMBER.split()[int(clip(t + .10 - .25 * (d < r - 4.2), 0, .999) * 8)]
                else: continue
                b(cx + i, cy + j, 1, 1, px_)
        for k in range(10): a = k * math.pi / 5 + f * math.pi / 20; p, z = (cx + (r - 4) * math.cos(a), cy + (r - 4) * math.sin(a)), (cx + 3 * math.cos(a), cy + 3 * math.sin(a)); l([(p[0] + 1, p[1] + 1), (z[0] + 1, z[1] + 1)], '301a18', 2); l([p, z], 'c08a50', 2); l([p, z], 'e8bf84')
        o(cx, cy, 5, 5, '4a2a1f'); o(cx - .5, cy - .5, 3.6, 3.6, 'a87246'); o(cx - .6, cy - .6, 1.8, 1.8, 'ffdc7c')


def road():
    """The road over the hills, with the wagon rolling along it."""
    begin(W, H); v.heaven('2f6aa4 3d82b6 57a0c8 7cbcd2 a6d4d4 d0e4cc f0e8bc fae0a4', 13, 150); v.orb(392, 60, 13, 'fffbe2', 'fdf0c4', 2, 1.8); v.wisps(12, 'dcebe4 c4dfe2 eef0dc', 15, 10, 90, (24, 80), False); keep('road_sky')
    begin(WIDE, 120); v.cumulus([(90, 84, 150, 34), (300, 70, 190, 40), (540, 92, 130, 28), (760, 76, 210, 44)], 'fbf6e2 e6ebe2 c9dde0 aeccd9 98bcd2', 21, 'c2dcdc'); keep('road_far')
    begin(WIDE, 150); v.cumulus([(150, 126, 250, 84), (520, 138, 210, 60), (800, 118, 280, 92)], 'fffdf2 f7f3e4 dfe7e6 bcd2de 97b7d0 7ea2c4', 22, 'c6dde0'); keep('road_near')
    begin(WIDE, 140); air = 'b9d8d4'
    v.cliffs([(i * 96 + 30 + (i * 37) % 40, 40 + (i * 53) % 34, 66, 1.4) for i in range(10)], '7aa9bb 86b3c0 94bdc6 a4c8cc b6d2ce', 31, 139, 'c4dcd4', 9999, 1.0, None, True, 1.0, .6)
    v.cliffs([(80, 26, 84, 2.4), (260, 58, 60, 2.0), (410, 14, 96, 2.6), (600, 50, 70, 2.0), (760, 24, 88, 2.4), (900, 60, 56, 2.0)], '3a5a72 4b6d80 61848f 7e9c9c 9db0a2 bfc3a4 dfd4ac', 32, 139, air, 9999, 1.2, '3f7466 5a9068 82ac6c acc47c', True, 1.6, .62); keep('road_mountains')
    begin(WIDE, 120); wave = lambda x: 34 + 12 * math.sin(x * math.tau / 480) + 6 * math.sin(x * math.tau / 320 + 1)
    v.conifers(lambda x: wave(x) + 4, '2f6470 3f7a78 569080 74a886 98be8c', 41, (12, 24), 6, v.hx(air), True); v.meadow(lambda x: wave(x) + 2, '2b6a54 3a7f58 55975a 79b062 a4c874 cfde8e', 42, 120, lambda x, y: .10, .6, True)
    v.crowns([(x, wave(x) + 10 + (x * 13) % 9, 5 + (x * 7) % 4) for x in range(8, 950, 23)], 'c8da78 98bc62 5f9658 3a7454 285a4c', 43, wrap=True); front = lambda x: wave(x + 170) + 34
    for n, x, s in (('b_WATCH_TOWER', 214, .42), ('house', 560, .34), ('shop_Seed', 596, .34), ('b_RS002', 528, .32)): put(n, x, round(wave(x)) + 16, s, mul=(.92, .96, .94), add=(16, 20, 16))
    v.conifers(front, '16403c 215644 37754c 589254 88b25e', 44, (22, 40), 13, None, True); v.meadow(front, DAY, 45, 120, lambda x, y: .14, .8, True); keep('road_hills')
    begin(WIDE, 110); grass = '123229 1c4a30 2f6838 4f8a42 7eae4e b2ca60 dce480'
    v.wall(0, WIDE, 4, 26, '1c2434 ' + '3c475a 505c6c 6b7580 8c918f b1ae9c d2ccb0', 51, 7, wrap=True); v.stones([(1, 4, 0, WIDE)], '1c2434 5a6672 7c868a a09f94 c8c4a8 e4dcb8', 52, wide=3.0, wrap=True); ivy(0, WIDE, 2, 26, 7, dense=.42); v.creep(lambda q: (q.uniform(0, WIDE), 28), 260, grass, 53, 8, 5)
    v.meadow(lambda x: 26, grass, 54, 40, lambda x, y: .10, .7, True); v.stones([(y, t, 0, WIDE) for y, t in ((38, 4), (42, 5), (47, 6), (53, 7), (60, 8), (68, 10))], '3a2a26 ' + EARTH, 55, wide=2.2, wrap=True, light=lambda x, y: .02 + .10 * math.sin(x * math.tau / 320))
    for x in range(0, WIDE, 1):                                          # ruts worn by a hundred years of wheels
        for y in (56, 57, 68, 69):
            if noise(x * .05, y, 3) > .35: p = kit.im.getpixel((x, y)); kit.im.putpixel((x, y), tuple(round(k * .72) for k in p[:3]) + (255,))
    v.creep(lambda q: (q.uniform(0, WIDE), q.choice((39, 40, 41, 78))), 330, grass, 56, 6, 4); v.meadow(lambda x: 77, grass, 57, 110, None, 1.3, True); v.blooms(90, lambda q: (q.uniform(6, WIDE - 6), q.choice((q.uniform(30, 38), q.uniform(82, 106)))), FLOWERS, 58, 1.2)
    for x in (130, 610): v.beam(x, 0, x + 4, 40, TIMBER, x); v.beam(x - 14, 6, x + 18, 14, TIMBER, x + 1, .1)
    keep('road_ground')
    begin(WIDE, H, 9)                                                    # tree trunks and boughs that pass close by
    for cx in (200, 760):
        v.bark(lambda y: cx - 15 - 16 * clip((y - 190) / 60) ** 2, lambda y: cx + 13 + 18 * clip((y - 190) / 60) ** 2, 0, 262, '0a0c14 120f18 1e1720 30222a 4a3434 6a4c40', cx, .2)
    bough(91, lambda x: 20 * max(math.exp(-((x - 200) / 90) ** 2), math.exp(-((x - 760) / 100) ** 2)) * 2.0 - 5 + 5 * math.sin(x * .11), '060f16 091a1f 0f2829 173a30 25523a 3d7040 648c48', 14, 0, WIDE); keep('road_trees')
    begin(WIDE, 60, 7); v.meadow(lambda x: 44 + 3 * math.sin(x * math.tau / 192), '060f16 0a1c20 112c2a 1b4030 2c5a38', 60, None, None, 1.4, True); v.creep(lambda q: (q.uniform(0, WIDE), 58), 420, '060f16 0a1c20 112c2a 1b4030 2c5a38 487a40', 61, 22, 7); v.blooms(70, lambda q: (q.uniform(8, WIDE - 8), q.uniform(22, 44)), FLOWERS, 62, 1.6, '12302a'); keep('road_front')
    for f in range(4): wagon(f); keep(f'wagon-{f}')
    birds()


def barrel(x, g, r=9, h=20, light=0):
    """An oak barrel with iron hoops."""
    px, w, h_ = v.pen(); t_ = v.ramp(TIMBER); iron = v.ramp('14121c 2a2a38 4a4a5a 7a7c88 b0b0b0')
    for j in range(h):
        half = r * (.82 + .20 * math.sin(math.pi * j / (h - 1)))
        for i in range(int(-half), int(half) + 1):
            u = i / half; stave = int((u + 1) * 3.5); t = .78 - abs(u + .35) * .55 + light + (noise(stave * 3.1, j * .16, 5) - .5) * .28 - (.22 if (u + 1) * 3.5 % 1 < .14 else 0); X, Y = int(x + i), g - h + j; hoop = j in (2, 3, h - 5, h - 4, h // 2)
            if 0 <= X < w and 0 <= Y < h_: px[X, Y] = (iron[int(clip(t - .1, 0, .999) * 5)] if hoop else t_[int(clip(t, 0, .999) * 8)]) + (255,)
    o(x, g - h, r * .82, 2.4, '4a2a1f'); o(x, g - h, r * .68, 1.6, '1c0f12')


def stall(x, g, seed, cloth, goods, w=62):
    """A market stall: posts, a scalloped awning, boxes of goods and a lantern."""
    px, W_, H_ = v.pen(); dice = random.Random(seed); a = x - w // 2
    for i in range(a, a + w):
        for j in range(g - 42, g - 17): px[i, j] = v.hx('241420') + (255,) if 0 <= i < W_ else 0
        for j in range(g - 42, g - 17):
            k = 1 - math.hypot((i - x) / (w * .52), (j - g + 34) / 22); k > .12 and 0 <= i < W_ and px.__setitem__((i, j), v.ramp('40201f 6b3424 a0562a d08a3c f4c060')[int(clip(k * 1.1, 0, .999) * 5)] + (255,))
    v.planks(a, a + w, g - 17, g, TIMBER, seed, size=7, light=lambda p, q: -.10); v.beam(a - 2, g - 20, a + w + 2, g - 16, TIMBER, seed + 1, .14)
    for i in range(int(w / 9)):                                          # heaps in baskets
        c = goods[i % len(goods)]; p = a + 5 + i * 9; b(p - 4, g - 24, 9, 4, '8a5a2c'); b(p - 4, g - 24, 9, 1, 'd0a05c')
        for _ in range(9): e, q = p + dice.uniform(-3.4, 3.4), g - 25 - dice.uniform(0, 3.4); o(e, q, 1.7, 1.7, kit.mix(c, '2a1428', .35)); o(e - .4, q - .5, 1, 1, c)
    for p in (a - 1, a + w - 3): v.beam(p, g - 58, p + 4, g, TIMBER, seed + p)
    for j in range(17):                                                  # cloth
        lean = 7 - j // 3
        for i in range(a - 8 + lean, a + w + 8 - lean):
            u = i - a + 8; k = u // 8; edge = 14 + (2.6 if 2 <= u % 8 <= 5 else 1 if 1 <= u % 8 <= 6 else 0)
            if j > edge or not 0 <= i < W_: continue
            t = .80 - j / 17 * .45 - (.18 if u % 8 == 7 else 0) - (.16 if 11 < j < 13 else 0) + (noise(i * .2, j * .2, seed) - .5) * .2; px[i, g - 62 + j] = v.ramp(cloth[k % 2])[int(clip(t, 0, .999) * 4)] + (255,)


def lantern(x, y, r=4):
    b(x - 1, y - 2, 3, 2, '2a2030'); b(x - r + 1, y, r * 2 - 1, r * 2 + 1, 'c8642a'); b(x - r + 2, y + 1, r * 2 - 3, r * 2 - 1, 'ffb84a'); b(x - 1, y + 2, 3, r * 2 - 4, 'fff2b8'); b(x - r + 1, y, r * 2 - 1, 1, '6a2a24'); b(x - r + 1, y + r * 2, r * 2 - 1, 1, '6a2a24')


def strings(points, seed, sag=14, gap=22, flags=True):
    """Ropes with lanterns and pennants from house to house."""
    dice = random.Random(seed)
    for (x0, y0), (x1, y1) in zip(points, points[1:]):
        n = abs(x1 - x0); at = lambda k: (x0 + (x1 - x0) * k, y0 + (y1 - y0) * k + sag * 4 * k * (1 - k)); l([at(i / 20) for i in range(21)], '1e1428')
        for i in range(8, n - 6, gap // 2):
            x, y = at(i / n)
            if (i // (gap // 2)) % 2 == 0: lantern(round(x), round(y) + 1, 3)
            elif flags: c = dice.choice(('c8463c', 'e0b050', '4f9a8a', '7a6ab0', 'e8d8b0')); poly([(x - 3, y + 1), (x + 3, y + 1), (x, y + 8)], c); l([(x - 3, y + 1), (x, y + 8)], kit.mix(c, 'ffffff', .3))


DUSKSTONE = '1a1428 2c2238 443450 5e4a60 806468 a8866e d4b07c f4d898'


def town():
    """Amberlake as Grandfather knew it: market day at sunset, with the lake at the end of the street."""
    begin(W, H); v.heaven('2a2560 40307a 5e3e8c 864a90 b45c88 dc7678 f59a62 fcc26a fee09a', 23, 160); v.orb(262, 126, 24, 'fff6d0', 'ffcf80', 3, 1.7); v.wisps(30, 'f8b07a ee8a70 fcd084 b8628c', 24, 56, 128, (30, 130), False)
    dice = random.Random(4); [b(dice.randrange(W), dice.randrange(40), 1, 1, dice.choice(('b8a8e0', 'f0e4f8', '8a7ac0'))) for _ in range(60)]; keep('town_sky')
    begin(WIDE, 150); v.cumulus([(120, 84, 220, 44), (330, 106, 150, 36), (560, 78, 200, 42), (770, 112, 210, 46), (920, 70, 110, 26)], 'ffeab0 fdc07e ee8c78 c66a8c 94548e 6c4688', 25, 'd87c80', True, (.5, -.6)); keep('town_clouds')
    begin(620, 200)                                                       # the far shore and the lake, with the sun's road across it
    v.cliffs([(120, 60, 120, 2.0), (500, 54, 130, 2.2), (240, 104, 70, 1.6), (400, 108, 60, 1.6)], '4a3a70 5c467a 745488 90648e ae7a8c d09a88 f0be90', 26, 144, 'e89c80', 322, 1.1, None, fall=1.1, blur=.6)
    v.conifers(lambda x: 143, '4c3a6c 5e4676 745482 90688a', 27, (4, 10), 4, v.hx('d08c84')); rippled(144, 200, lambda x, y: True, '5c4a8a 7a5894 a0688e c88084 eaa078 fcc880', 28, .42, .84, 'fff0b8')
    px = kit.im.load()
    for y in range(144, 200):
        for x in range(622 - 620, 620):
            k = abs(x - 322) / (9 + (y - 144) * .55); g_ = noise(x / 7, y * 1.3, 3)
            if k < 1.3 and g_ > .30 + k * .34: px[x, y] = v.lerp(px[x, y][:3], v.hx('fff2b8'), .85 - k * .4) + (255,)
    for x, g, s in ((226, 156, 1), (396, 160, -1)): poly([(x, g), (x + 15, g), (x + 12, g + 4), (x + 3, g + 4)], '3a2444'); l([(x + 7, g - 1), (x + 7, g - 16)], '3a2444'); poly([(x + 8, g - 16), (x + 8 + 9 * s, g - 3), (x + 8, g - 2)], 'ffd8a0')
    for i, (x, g) in enumerate(((120, 176), (160, 172), (196, 176), (450, 176), (488, 172), (526, 176), (84, 178), (562, 178))): put(('shop_Seed', 'b_RS002', 'shop_Pharmacy', 'house', 'shop_Cake', 'b_EC002')[i % 6], x, g, .42, i % 2 == 1, (.74, .56, .76), (40, 16, 34))
    keep('town_mountains')
    begin(640, H, 4); warm = dict(mul=(1.0, .88, .90), add=(6, 0, 8)); lampx = (108, 232, 410, 540)
    for n, x, g in (('grand5', 24, 186), ('willow', 176, 186), ('grand2', 452, 186), ('fir1', 622, 184)): put(n, x, g, mul=(.80, .62, .74), add=(18, 4, 20))
    for n, x, g in (('shop_Cake', 60, 190), ('shop_Pharmacy', 172, 192), ('b_EC002', 446, 191), ('b_RS002', 566, 192)): put(n, x, g, **warm)
    glow = lambda x, y: sum(.34 * max(0, 1 - math.hypot((x - a) / 62, (y - 206) / 26)) for a in lampx) + .30 * max(0, 1 - math.hypot((x - 322) / (40 + (y - 180) * .9), (y - 190) / 70)); rows, y = [], 180
    while y < H: t = 3 + (y - 180) * .13; rows.append((round(y), max(3, round(t)), 0, 640)); y += max(3, round(t))
    houses = kit.im.copy(); begin(640, H, 4); v.stones(rows, DUSKSTONE, 28, glow, wide=2.0, worn=.42); mask = kit.im; q, src = mask.load(), houses.load(); kit.im = houses; kit.d = kit.ImageDraw.Draw(houses)
    for y in range(180, 193):                                            # the houses keep their doorsteps
        for x in range(640):
            if src[x, y][3]: q[x, y] = (0, 0, 0, 0)
    houses.alpha_composite(mask); v.wall(228, 412, 176, 186, '2a1e3a ' + '4a3854 6a5068 90706e c09878 ecc890', 38, 6); v.stones([(173, 4, 226, 414)], '2a1e3a 7a5c70 a88472 d8b080 fcdc98', 39, wide=3); b(304, 172, 36, 15, '2a1e3a')
    for i, y in enumerate((172, 175, 178, 182, 186)): v.stones([(y, 3 + i // 3, 305, 339)], DUSKSTONE, 40 + i, glow, wide=2.2)
    for x in (300, 340): v.wall(x, x + 6, 162, 188, '2a1e3a 4a3854 6a5068 90706e c09878 ecc890', x, 5); v.stones([(159, 4, x - 1, x + 7)], '2a1e3a a88472 d8b080 fcdc98', x + 1, wide=3); lantern(x + 3, 149, 4)
    strings([(96, 84), (150, 104), (214, 96), (404, 88), (500, 106), (560, 96), (640, 104)], 5, 16)
    stall(150, 206, 31, ('8a2420 b83a2c dc5a3c f4886a', 'a08a78 d0bc98 f0e0b8 fff6dc'), ('d8483c', 'f0a030', '7ab648', 'e8d080')); stall(470, 206, 32, ('1f4a50 2f6e6c 4a968a 80c0a4', 'a08a78 d0bc98 f0e0b8 fff6dc'), ('6cc3d0', 'c8d0d8', 'f0a030', 'b77fd8'))
    for x in lampx: put('lamp', x, 208)
    for x, g, s in ((92, 204, 1), (246, 200, 2), (396, 200, 3), (576, 206, 4), (520, 207, 5)): pot(x, g, s, FLOWERS, 7)
    for x, g in ((196, 206), (208, 208), (512, 206)): barrel(x, g, 8, 18)
    for n, x, g, f, z in (('person3', 184, 212, True, 1), ('person10', 262, 206, False, 1), ('person7', 288, 211, True, 1), ('person1', 372, 206, False, 1), ('person5', 500, 212, True, 1), ('animal_cat', 330, 208, True, .55), ('animal_dog', 224, 214, False, .7)): put(n, x, g, z, f, **warm)
    keep('town_street')
    front = '0c0810 1a1018 2c1a20 45281f 663c26 8e5a30 b87e44'; begin(700, H, 9); v.beam(18, 0, 34, H, front, 33, .02); v.beam(0, 26, 100, 38, front, 34); poly([(34, 64), (34, 52), (62, 38), (74, 38)], '2c1a20'); l([(34, 63), (73, 38)], '663c26'); l([(84, 38), (84, 50)], '1a1018')
    b(76, 50, 17, 22, '1a1420'); b(78, 53, 13, 16, 'f09030'); b(80, 54, 9, 14, 'ffcc5c'); b(82, 57, 5, 9, 'fff6cc'); b(78, 60, 13, 1, '3a2018'); b(84, 53, 1, 16, '3a2018'); b(79, 47, 11, 3, '2a2030')
    bough(35, lambda x: 34 * clip((x - 420) / 90) - 6 + 6 * math.sin(x * .12), '0a0814 160f20 26182e 40283a 6a4040 a0604a dc9458', 14, 380, 700)
    v.wall(530, 700, 214, H, '120e1c 1e1830 2e2440 42324e 5c4658 7c6062 a48468', 35, 11); v.stones([(208, 7, 526, 700)], '120e1c 3a2e48 5c4658 806468 b08c70 dcb884', 36, wide=3); pot(556, 210, 8, FLOWERS, 10); pot(646, 210, 9, FLOWERS[1:], 11); ivy(570, 640, 210, 262, 6, '0c1820 143028 224a34 3a6c40 6c944c')
    barrel(58, 254, 15, 36, -.12); barrel(92, 262, 14, 34, -.16); v.creep(lambda q: (q.uniform(0, 130), H + 2), 40, '0c1820 122a28 1e4632 38683c 648c48', 37, 14, 5); keep('town_front')
    for f in range(3):                                                   # the glow round a lamp
        begin(120, 120, f); q = kit.im.load()
        for y in range(120):
            for x in range(120):
                k = 1 - math.hypot(x - 60, y - 60) / (58 - f * 3)
                if k > 0: q[x, y] = (255, 200, 104, 12 * math.ceil(k * k * 7))
        keep(f'glow-{f}')


def dragon(f):
    """Hovering over the roofs with both wings spread, scaled and horned, fire behind its teeth."""
    D, V, M, N = (k.split() for k in ('1c0818 451019 7c1c20 b2352a dc5f34 f8a45c', '50201a 8a3f22 bc6a30 dc9a4c f2c676 ffe8ac', '1e0a22 45142c 7a2430 a83c2c d0642e f09a48', '5a3c34 8c6a52 c0a07c e4ca9e f8e8c8 fff8e8'))
    begin(260, 176); q = Clay(260, 176); turn = (-16, 0, 24, 8)[f]; y = (4, 1, -4, 0)[f]; T = scales(.5, 5, 3)
    def wing(sx, sy, side, z):
        a = math.radians(turn) * side; at = lambda u, w: (sx + side * u * math.cos(a) - w * math.sin(a) * 1, sy + y + side * u * math.sin(a) + w * math.cos(a)); elbow, wrist = at(16, -26), at(38, -50); tips = [at(112, -62), at(116, -22), at(98, 10), at(66, 26)]; root = at(4, 20)
        web = [at(0, 0), elbow, wrist, tips[0]]
        for p, r in zip(tips, tips[1:] + [root]): m = ((p[0] + r[0]) / 2, (p[1] + r[1]) / 2); web += [(m[0] + (wrist[0] - m[0]) * .20, m[1] + (wrist[1] - m[1]) * .20), r]
        q.lump(z=z, tex=lambda x, w: .55 * math.sin(math.atan2(w - wrist[1], x - wrist[0]) * 26) + (noise(x * .2, w * .2, 3) - .5) * .8).slab(M, web, rise=1.6); h = q.lump(z=z + 2.6, tex=T); h.limb(D, (*at(0, 0), 7), (*elbow, 4.6), (*wrist, 3.4))
        for p in tips: h.limb(D, (*wrist, 2.6), ((wrist[0] + p[0]) / 2 - side * 2, (wrist[1] + p[1]) / 2 - 3, 1.8), (*p, .7))
        q.lump(z=z + 4).tuft(N, wrist[0], wrist[1] - 2, 9, -90 - side * 26, 1.8)
    wing(114, 86, -1, -16); wing(140, 84, 1, -12)
    t = q.lump(z=-4, tex=T); pts = [(142 + i * 5.4, 112 + y + 26 * math.sin(i * .24) + 3 * math.sin(i * .5 + f * 1.57), 11 - i * .72) for i in range(14)]; t.limb(D, *pts); ex, ey, _ = pts[-1]; t.slab(D, [(ex - 1, ey), (ex + 6, ey - 9), (ex + 17, ey - 2), (ex + 7, ey + 7)], rise=1.6)
    for i in range(0, 13, 2): e, w, r = pts[i]; q.lump(z=2).tuft(N, e, w - r * .8, 5.6, -62, 1.6)
    m = q.lump(tex=T, paint=lambda e, w: V if e < 122 - (w - 92 - y) * .16 and int(w) % 5 else None); m.ball(D, 128, 96 + y, 21, 25, a=18); m.ball(D, 142, 112 + y, 15, 14)
    for sx, z in ((118, 9), (140, -6)):                                  # hanging legs with talons
        g = q.lump(z=z, tex=T); g.limb(D, (sx + 6, 112 + y, 9), (sx - 4, 126 + y, 6), (sx + 4, 137 + y, 4.4)); [g.tuft(N, sx + 3 + i * 3, 138 + y, 7, 100 - i * 16, 1.6) for i in (-1, 0, 1)]
    for sx, z in ((108, 12), (126, 8)): g = q.lump(z=z, tex=T); g.limb(D, (sx + 6, 90 + y, 6), (sx - 8, 98 + y, 4), (sx - 14, 92 + y, 3)); [g.tuft(N, sx - 15, 91 + y + i * 2, 6, 196 - i * 20, 1.3) for i in (-1, 0, 1)]
    neck = [(120, 82 + y, 14), (110, 64 + y, 11), (96, 50 + y, 9), (80, 44 + y, 8)]; q.lump(z=3, tex=T, paint=lambda e, w: V if w > 50 + y + (e - 80) * .62 and int(w + e) % 5 else None).limb(D, *neck)
    for e, w in ((126, 72), (118, 58), (106, 46), (92, 38)): q.lump(z=4).tuft(N, e, w + y, 7, -52, 1.9)
    for d, z in ((0, 9), (5, 3)): q.lump(z=z).limb(N, (80 + d, 36 + y - d * .4, 3), (92 + d, 28 + y - d * .4, 2.4), (104 + d, 26 + y - d, .8))
    j = q.lump(z=5, tex=scales(.4, 4, 3)); j.limb(D, (76, 50 + y, 5), (56, 60 + y, 3)); fire_ = 'c0301c e8602a fc9a3a ffcc5a fff0a0 ffffff'.split(); q.lump(z=6, gloss=1).limb(fire_, (74, 48 + y, 3), (60, 54 + y, 2.6)); q.lump(z=7, tex=fur(1, 160, 5, 2)).limb(fire_, (58, 55 + y, 2.4), (48 - f % 2 * 3, 58 + y, 1.8), (38 - f % 3 * 4, 58 + y - f % 2 * 3, .7))
    h = q.lump(z=8, tex=scales(.4, 4, 3)); h.ball(D, 77, 41 + y, 10.4, 8.6); h.limb(D, (72, 42 + y, 7), (56, 47 + y, 4.8)); h.ball(D, 54, 45 + y, 3.2, 2.6); h.ball(D, 74, 36 + y, 7, 2.8, a=14); [q.lump(z=12).tuft(N, 56 + i * 5, 51 + y, 4, 96, 1.2) for i in range(4)]
    q.mark(69, 40 + y, 'ffe45a', 5, 2); q.mark(71, 40 + y, '1c0818', 1, 2); q.mark(68, 38 + y, '1c0818', 6, 1); q.mark(53, 44 + y, '1c0818', 2, 1); q.fire()


def torch(x, y, f, s=1):
    l([(x, y + 1), (x + 2, y + 9 * s)], '2a1520', 2)
    for r, h, c in ((3.4, 9, 'c8381c'), (2.6, 7, 'f5842a'), (1.6, 4.6, 'ffd05a'), (.9, 2.6, 'fff8d0')): poly([(x - r * s, y + 1), (x - r * .7 * s, y - h * .4 * s), (x + (f % 3 - 1) * 1.4, y - h * s), (x + r * .8 * s, y - h * .3 * s), (x + r * s, y + 1)], c)


def raid():
    """The night the dungeon opened: goblins on the hill road, a dragon under the moon, and a market with no lamp lit."""
    begin(W, H); v.heaven('100c26 1a1238 2a1a4c 42235c 64305f 943f56 c85a48 f08a48 fcc064', 43, 190); v.orb(300, 66, 34, 'ffe9c4', 'e0906e', 3, 1.45); px = kit.im.load(); dice = random.Random(6)
    for x, y, r in ((290, 56, 7), (308, 72, 9), (296, 82, 4), (316, 54, 4), (284, 72, 3)):                                             # seas of the moon
        for j in range(-r, r + 1):
            for i in range(-r, r + 1):
                if math.hypot(i, j) < r * (.75 + .4 * noise(i * .5 + x, j * .5, 2)): px[x + i, y + j] = v.hx('f0cca0') + (255,)
    [b(dice.randrange(W), dice.randrange(70), 1, 1, dice.choice(('9a88c8', 'e8dcf4', '6a5a9a'))) for _ in range(70)]; keep('raid_sky')
    begin(WIDE, 160); v.cumulus([(130, 120, 260, 44), (430, 142, 240, 50), (720, 112, 220, 38), (900, 146, 180, 40)], 'f8a860 d8684a 9a3e4e 5e2a4c 3a1e44 241638', 45, 'a84a4c', True, (-.4, .5)); keep('raid_clouds')
    begin(700, 170); v.cliffs([(90, 40, 120, 2.0), (340, 70, 110, 1.7), (590, 30, 130, 2.1)], '1c1636 281e44 3a2850 54345a 784460 a85c5c d88858', 46, 160, 'b0503c', 9999, 1.2, None, fall=1.3, blur=.6); v.conifers(lambda x: 160 + 4 * math.sin(x * .03), '140e28 1e1432 2e1c3e 4a2a48', 47, (14, 30), 7); keep('raid_mountains')
    # the hill with the old gate
    begin(600, H, 8); slope = lambda x: 150 + 34 / (1 + math.exp(-(x - 190) / 26)) - 5 * math.sin(x * .05) + (6 * math.sin(x * .02)); night = '0a0a18 141226 221a34 36283e 52383e 7a5040'
    v.conifers(lambda x: slope(x) + 4, '0a0a1a 14122a 1e1a36 2e2442', 48, (30, 56), 12, None, x0=230, x1=600); v.cliffs([(70, 14, 96, 3.6), (130, 44, 70, 2.6), (0, 26, 70, 3)], '0e0c1e 191630 262040 383050 524460 7c6068 b88868', 49, 190, '2a1c38', 9999, 1.3, '16302e 24463a 3a6244', fall=2.0, blur=.3)
    v.meadow(slope, night, 50, None, lambda x, y: .22 * math.exp(-((x - 110) / 60) ** 2) * clip(1 - (y - 150) / 70), 1.1)
    cx, cy = 106, 152; q = kit.im.load()                                  # the gate: a dressed arch with a glow in its throat
    for y in range(86, 156):
        for x in range(cx - 40, cx + 41):
            arch = lambda r, up: abs(x - cx) <= r and (y >= cy - up or math.hypot(x - cx, (y - (cy - up)) * .92) <= r)
            if arch(24, 28): k = clip(1 - math.hypot((x - cx) / 27, (y - 150) / 52)); q[x, y] = v.ramp('0a0614 1c0a24 3c1030 702038 b0402e e87a30 fcc050')[int(clip(k * 1.15 + (noise(x * .15, y * .1, 5) - .5) * .25, 0, .999) * 7)] + (255,)
            elif arch(34, 28):
                a = math.atan2(cy - 28 - y, x - cx) if y < cy - 28 else 0; seg = int(a * 5.2) if y < cy - 28 else y // 9; edge = (a * 5.2) % 1 < .14 if y < cy - 28 else y % 9 == 0; inner = arch(26, 28); t = .30 + (noise(seg * 3.3, 1, 8) - .5) * .3 + (.34 if inner else 0) + (noise(x * .5, y * .5, 4) - .5) * .25 + (.12 if x < cx else 0); q[x, y] = v.hx('0a0814') + (255,) if edge else v.ramp('1e1a30 322c44 4c4258 6c5a64 98786c d8a070')[int(clip(t, 0, .999) * 6)] + (255,)
    skull = kit.im; bone = '4a3c48 8a7468 c4a888 ecd8b0 fff4d4'; k = Clay(60, 60); h = k.lump(z=2); h.ball(bone.split() + ['ffffff'], 30, 26, 15, 13); h.ball(bone.split() + ['ffffff'], 30, 37, 9, 7); [k.mark(30 + s * 6 - 3, 24, '1a0a18', 6, 7) for s in (-1, 1)]; [k.mark(30 + s * 6 - 1, 27, 'ff7a30', 2, 3) for s in (-1, 1)]; k.mark(29, 34, '1a0a18', 2, 3); [k.mark(24 + i * 3, 40, '1a0a18', 1, 4) for i in range(5)]
    begin(60, 60); k.fire(); im = kit.im; kit.im = skull; kit.d = kit.ImageDraw.Draw(skull); skull.alpha_composite(im, (cx - 30, 58)); [l([(cx + s * 13, 82), (cx + s * 22, 74), (cx + s * 26, 62)], '4a3c48', 5) or l([(cx + s * 13, 81), (cx + s * 22, 73), (cx + s * 26, 61)], 'c4a888', 3) for s in (-1, 1)]
    v.path(lambda y: cx - 22 - (y - 152) * .3, lambda y: cx + 24 + (y - 152) * 2.6, 153, H, '0e0a18 1e1628 2e2234 463040 6a4444 9a6448 cc8c54', 51, 9, 3, light=lambda x, y: .34 * clip(1 - (y - 152) / 60) - .05); v.creep(lambda q_: (lambda y: (cx + 24 + (y - 152) * 2.6 + q_.uniform(-3, 4), y))(q_.uniform(156, 268)), 90, night, 52, 7, 4)
    for x, g in ((58, 158), (158, 162)): v.wall(x - 5, x + 6, g - 26, g, '0e0c1a 221c34 383048 54465a 7a6260 a88464', x, 6); b(x - 7, g - 30, 15, 5, '383048'); b(x - 7, g - 30, 15, 1, 'a88464')
    keep('raid_gate')
    for f in range(4):                                                   # braziers by the gate and the fire within
        begin(130, 60, f); [([poly([(x - r, 52), (x - r * .8, 42), (x + s, 52 - h - (f + i) % 2 * 3), (x + r * .7, 40), (x + r, 52)], c) for r, h, c in ((7, 24, 'c8381c'), (5.4, 18, 'f5842a'), (3.6, 12, 'ffc84a'), (1.8, 7, 'fff8d0'))]) for i, (x, s) in enumerate(((15, (-2, 1, 3, 0)[f]), (115, (2, -1, 0, 3)[f])))]; keep(f'raid_fire-{f}')
        begin(300, 84, 5)                                                 # goblins on the road
        for i, n in enumerate(('mob_MS002', 'mob_MS005', 'mob_MS002', 'mob_MS002', 'mob_MS005', 'mob_MS002')):
            x = 22 + i * 46 + (i * 7) % 11; g = (38, 52, 66, 78, 74, 80)[i] - (f + i) % 2; im = world(f'{n}-{(f + i) % 4}'); put(im, x, g, 1, mul=(.82, .60, .66), add=(16, 2, 14)); i % 2 == 0 and torch(x - 13, g - 30, f + i, .9)
        keep(f'raiders-{f}'); dragon(f); kit.im = mood(kit.im, (.84, .66, .74), (4, 0, 16)); keep(f'dragon-{f}')
    # the market with its lamps out
    begin(560, H, 9); dead = lambda im: mood(im, (.40, .36, .62), (6, 2, 16), False); names = (('shop_Seed_dmg1', 92, 208, 1), ('shop_Cake', 236, 210, 1), ('b_RS002_dmg1', 372, 212, 1), ('shop_Pharmacy', 510, 210, 1))
    for n, x, g, s in names:
        im = world(n if n in _sheet or _sheet and n in _sheet else n.replace('_dmg1', '')).copy(); q = im.load()
        for y in range(im.height):                                       # not a window is lit
            for x_ in range(im.width):
                p = q[x_, y]
                if p[3] and p[0] > 195 and p[1] > 110 and p[0] - p[2] > 95: q[x_, y] = (58, 46, 84, 255)
        put(dead(im), x, g, s)
    px = kit.im.load(); lit = kit.im.copy().load()                        # firelight from the left along every edge
    for y in range(H):
        for x in range(1, 560):
            if lit[x, y][3] and not lit[x - 1, y][3]:
                for i in range(2): x + i < 560 and lit[x + i, y][3] and px.__setitem__((x + i, y), v.lerp(lit[x + i, y][:3], (232, 120, 66), .72 - i * .3) + (255,))
    rows, y = [], 206
    while y < H: t = 4 + (y - 206) * .14; rows.append((round(y), round(t), round(16 - (y - 206) * .5 + 5 * noise(y * .2, 1, 3)), 560)); y += round(t)
    v.stones(rows, '08060f 120e1e 1c162c 2a2038 3e2c44 5e3e48 8a5848', 53, lambda x, y: .22 * clip(1 - x / 190), wide=2.0, worn=.5)
    v.creep(lambda q_: (lambda y: (max(0, 16 - (y - 206) * .5) + q_.uniform(-4, 4), y))(q_.uniform(208, 262)), 60, night, 55, 7, 4)
    for x, g, a in ((156, 222, -24), (300, 226, 60), (440, 224, -70)): im = world('lamp').rotate(a, expand=True, resample=Image.NEAREST); put(mood(im, (.34, .30, .50), (4, 2, 12), False), x, g)
    barrel(196, 226, 9, 20, -.42); barrel(420, 230, 9, 20, -.46); v.beam(40, 214, 88, 219, night, 3); v.beam(58, 206, 64, 224, night, 4); [b(x, 219 + x % 9, 3, 2, '3e2c44') for x in range(30, 540, 17)]
    v.creep(lambda q_: (q_.uniform(0, 560), H + 3), 120, '05050c 0a0a16 121224 1e1a32', 54, 16, 6); keep('raid_town')
    for f in range(6):                                                   # smoke over the roofs
        begin(70, 130, f)
        for i in range(9): t = (i + f / 6) / 9; r = 3 + 13 * t; a = 26 + 24 * t + 5 * math.sin(t * 7); puffs_ = [(a, 124 - 112 * t, r), (a + r * .7, 124 - 112 * t + 3, r * .7)]; v.puffs(puffs_, v.ramp('7a4048 4e2c42 34203a 241832'), sun=(-1, .4))
        q = kit.im.load(); [q.__setitem__((x, y), q[x, y][:3] + (round(210 * clip(y / 100) ** .7) // 30 * 30,)) for y in range(130) for x in range(70) if q[x, y][3]]; keep(f'raid_smoke-{f}')


def book(x, g, w, h, c, seed):
    """A spine on a shelf, with gilt bands."""
    d_, m, z = kit.mix(c, '100818', .5), c, kit.mix(c, 'ffe0b0', .35); b(x, g - h, w, h, m); b(x, g - h, 1, h, z); b(x + w - 1, g - h, 1, h, d_); b(x, g - h, w, 1, z); [b(x, g - h + e, w, 1, 'd8a048') for e in (3, h - 4)]


def letter():
    """A desk under the window of a rented room, the evening the letter came."""
    begin(W, 180); v.heaven('3b3a78 5a4a92 8660a0 b87aa0 e09a90 f6bc84 fcd890 fdeab0', 63, 150); v.orb(300, 92, 17, 'fff8da', 'ffdc98', 3, 1.6); v.wisps(18, 'fcc48c f0a088 fde0a0', 64, 40, 120, (30, 110), False)
    v.cliffs([(170, 108, 60, 1.7), (370, 100, 70, 1.8), (250, 122, 60, 1.6)], '6a5488 80648e 9a7894 b8909a d4aa9c', 65, 150, 'f0c09c', 300, 1, None, fall=1, blur=.6); v.conifers(lambda x: 150 + 3 * math.sin(x * .05), '43366a 544272 6a527c 846488', 66, (10, 22), 6)
    for i, x in enumerate((150, 196, 246, 338, 384)): put(('b_RS002', 'shop_Seed', 'house', 'shop_Pharmacy', 'shop_Cake')[i], x, 176, .4, i % 2 == 1, (.70, .54, .74), (30, 12, 34))
    keep('letter_sky')
    begin(W, H, 2); sunset = lambda x, y: .40 * clip(1 - math.hypot((x - 250) / 210, (y - 120) / 130)) - .10; stone_ = '16121e 2a2430 41363e 5b4a4a 7a6254 a08262 ccaa7c'
    v.wall(0, W, 0, 196, stone_, 67, 12, light=lambda x, y: sunset(x, y) - .06, worn=.42); px = kit.im.load()
    for x in range(W):                                                   # plaster left on parts of the wall
        for y in range(16, 170):
            k = noise(x * .03, y * .035, 9) + .18 * noise(x * .2, y * .2, 4)
            if k > .70: t = .42 + sunset(x, y) + (noise(x * .15, y * .15, 5) - .5) * .25; px[x, y] = (v.ramp('4a3632 6a4c3e 8c684e b08a62 d4b07c')[int(clip(t, 0, .999) * 5)] if k > .715 else v.hx('2a2024')) + (255,)
    v.beam(0, 0, W, 15, TIMBER, 68); [v.beam(x, 12, x + 14, 190, TIMBER, 69 + x, -.02) for x in (96, 372)]
    for s, x in ((1, 110), (-1, 371)): poly([(x, 40), (x + s * 22, 14), (x + s * 32, 14), (x, 54)], '4a2a1f'); l([(x, 40), (x + s * 22, 14)], 'a87246')
    x0, y0, x1, y1 = 136, 26, 346, 150                                   # a wide window of small panes set in lead, under a flat arch
    v.stones([(y, 9, 122, 136) for y in range(24, 158, 9)] + [(y, 9, 346, 360) for y in range(24, 158, 9)], '16121e 41363e 5b4a4a 7a6254 a08262 ccaa7c eed0a0', 70, sunset, wide=1.6); v.stones([(16, 10, 122, 360)], '16121e 41363e 5b4a4a 7a6254 a08262 ccaa7c', 71, sunset, wide=1.7)
    kit.im.paste((0, 0, 0, 0), (x0, y0, x1, y1))
    for i in range(x0, x1): l_ = int(7 * abs((i - 241) / 105) ** 2.6); b(i, y0, 1, l_ + 2, '2a1a1a'); b(i, y0 + l_ + 2, 1, 1, '8a5a38')
    for i in range(-14, 26):                                             # the lead between the panes
        for s in (1, -1):
            pts = [(x0 + i * 15 + k * s * .62, y0 + k) for k in range(0, y1 - y0)]; [px.__setitem__((int(p), int(e)), v.hx('3a2c38') + (255,)) for p, e in pts if x0 <= p < x1]
    for x in (x0, 204, 273, x1 - 5): v.beam(x, y0, x + 6, y1, TIMBER, x, .04)
    v.beam(x0, 84, x1, 90, TIMBER, 72, .04); v.beam(118, 150, 364, 160, TIMBER, 73, .16); v.beam(124, 160, 358, 164, TIMBER, 74, -.16)
    for s, edge in ((1, 112), (-1, 370)):                                # heavy curtains, tied back
        for i in range(44):
            x = edge + s * i; tie = 112; half = lambda y: 44 - 26 * clip((y - 30) / 82) ** 1.4 if y < tie else 18 + 9 * clip((y - tie) / 60)
            for y in range(20, 176):
                if i < half(y): u = i / half(y); t = .52 + .34 * math.sin(u * 17 + noise(u * 3, y * .02, 6) * 2) - (.18 if abs(y - tie) < 5 else 0) + .16 * (u > .85) + (noise(x * .4, y * .06, 5) - .5) * .2 - .06; px[x, y] = v.ramp('2a0c1a 4a1424 701f2c 9a3034 c44c3c e87a50 fcb078')[int(clip(t, 0, .999) * 7)] + (255,)
        b(edge - (0 if s > 0 else 22), 110, 23, 5, 'b07c2c'); b(edge - (0 if s > 0 else 22), 110, 23, 1, 'ffdc7c'); o(edge + s * 19, 120, 2.4, 5, 'dca040')
    v.beam(100, 14, 382, 20, TIMBER, 75, .1); [o(x, 17, 4, 4, 'a87028') or o(x - 1, 16, 2, 2, 'ffdc7c') for x in (100, 382)]
    # shelves with the things a merchant's child keeps
    dice = random.Random(12)
    for x_, y_, w_ in ((8, 74, 82), (8, 122, 82), (392, 70, 82), (392, 118, 82)):
        v.beam(x_ - 4, y_, x_ + w_, y_ + 5, TIMBER, x_ + y_, .08); [poly([(q, y_ + 5), (q + 6, y_ + 5), (q, y_ + 13)], '301a18') for q in (x_ + 6, x_ + w_ - 14)]
        x = x_ + 2
        while x < x_ + w_ - 24: w = dice.randint(4, 8); book(x, y_, w, dice.randint(17, 27), dice.choice(('8a2f2c', '2f5a5c', '5a4a86', '8a5a24', '3f6a3a', '9a4a5a', '40506e')), x); x += w + (dice.random() < .2) * 5
    pot(82, 74, 5, FLOWERS, 6); pot(462, 118, 6, FLOWERS, 6); o(456, 62, 8, 8, '2f5a6c'); o(454, 60, 6, 6, '4a8a9a'); o(452, 58, 3, 2.6, '8cc8c0'); b(455, 58, 5, 3, '5a9a5a'); b(449, 63, 6, 3, '5a9a5a'); l([(446, 56), (464, 68)], 'dca040'); b(452, 69, 9, 1, 'a87028')
    for x, y in ((78, 121), (72, 121)): pass
    # the desk
    lamp_ = lambda x, y: .34 * clip(1 - math.hypot((x - 416) / 120, (y - 196) / 50)) + .22 * clip(1 - math.hypot((x - 240) / 190, (y - 184) / 44)) - .10; v.planks(0, W, 172, H, TIMBER, 76, True, 17, lamp_); v.beam(0, 168, W, 174, TIMBER, 77, .24)
    # an open map under the letter, a compass and a purse
    def sheet(pts, tones, seed, lines=0):
        x_, X_, y_, Y_ = min(p[0] for p in pts), max(p[0] for p in pts), min(p[1] for p in pts), max(p[1] for p in pts); m = Image.new('L', (W, H)); kit.ImageDraw.Draw(m).polygon(pts, fill=255); m = m.load(); q = kit.im.load(); t_ = v.ramp(tones)
        for y in range(int(y_), int(Y_) + 5):
            for x in range(int(x_), int(X_) + 5):
                if x < W and y < H and not m[x, y] and m[max(0, x - 3), max(0, y - 3)]: q[x, y] = v.lerp(q[x, y][:3], (16, 8, 20), .5) + (255,)
        for y in range(int(y_), min(H, int(Y_) + 1)):
            for x in range(int(x_), min(W, int(X_) + 1)):
                if m[x, y]: edge = not m[max(0, x - 1), y] or not m[min(W - 1, x + 1), y] or not m[x, max(0, y - 1)]; k = .72 + (noise(x * .09, y * .09, seed) - .5) * .5 + (noise(x * .5, y * .5, seed) - .5) * .12 - .25 * edge - .18 * clip((y - y_) / (Y_ - y_)); q[x, y] = t_[int(clip(k, 0, .999) * len(t_))] + (255,)
    sheet([(96, 186), (232, 178), (246, 236), (84, 244)], '8a6238 a87c48 c49a60 d8b47a', 5); q = random.Random(4)
    for i in range(3): p = [(112 + k * 12, 196 + i * 12 + 5 * math.sin(k * .9 + i * 2)) for k in range(10)]; l(p, ('3f7a8a', '6a4a30', '8a3a2c')[i])
    [poly([(x, y), (x + 3, y - 6), (x + 6, y)], '6a4a30') for x, y in ((130, 200), (138, 202), (146, 199))]; l([(196, 214), (204, 222)], 'b83a2c', 2); l([(204, 214), (196, 222)], 'b83a2c', 2)
    sheet([(184, 182), (306, 176), (318, 250), (176, 256)], 'c8a878 dcc090 ecd8ac f6e8c4 fff6dc', 6); q = random.Random(8)
    for i in range(7):
        y = 189 + i * 7; x = 194 - i * .8; end = (240, 298, 292, 300, 296, 288, 250)[i]
        while x < end:
            w = q.randint(5, 14); [b(x + k, y - (x + k - 190) * .045 + q.choice((0, 0, -1, 1)), 1, 1, '4a2c2a') for k in range(w)]; x += w + 3
    o(301, 206, 8, 7, '4a0e14'); o(300, 205, 7, 6.2, '9a1f22'); o(299, 204, 5, 4.2, 'c8362c'); o(297.6, 202.6, 2.4, 1.6, 'f08a68'); b(298, 202, 1, 5, '6a141a'); b(296, 204, 5, 1, '6a141a')
    room = kit.im; c = Clay(W, H); C = '2a1210 5a2c1c 8a4e2c b07640 d4a060 f4cc90'.split(); G = '4a240c 8a5014 c88a24 f0b83a ffde70 fff8c8'.split(); g = c.lump(tex=fur(.5, 80, 9, 3)); g.ball(C, 60, 200, 21, 17); g.ball(C, 60, 190, 13, 11); c.lump(z=2, tex=fur(.6, 90, 6, 2)).slab(C, [(49, 170), (54, 174), (60, 169), (66, 174), (72, 170), (67, 182), (53, 182)]); c.lump(z=7).limb('4a1014 7a1c20 a83028 d0523a ee8458 ffc090'.split(), (50, 183, 2.4), (60, 185, 2.4), (70, 183, 2.4))
    for i, (x, y) in enumerate(((86, 209), (94, 205), (80, 214), (99, 213), (90, 216), (92, 200))): c.lump(z=3 + i, gloss=.6).ball(G, x, y, 5.6, 3)
    ink = c.lump(z=3, gloss=.8); ink.ball('0c1024 1a2444 2c4070 4a6aa4 86a8d8 e0f0ff'.split(), 344, 198, 10, 9); ink.limb('1a2444 2c4070 4a6aa4 86a8d8 c0dcf8 ffffff'.split(), (344, 189, 4), (344, 186, 4.6)); f_ = c.lump(z=8, tex=fur(.7, -62, 6, 1.4)); f_.limb('5a5468 8a8498 b8b4c0 dcd8dc f4f0ec ffffff'.split(), (345, 186, 1), (352, 168, 3.6), (364, 148, 4.4), (376, 136, 1)); c.lump(z=12).limb('5a5468 b8b4c0 f4f0ec ffffff'.split() * 1 + ['ffffff', 'ffffff'], (344, 187, .8), (370, 142, .7))
    k_ = c.lump(z=4, gloss=.8); [k_.ball(G, 336 + 7 * math.cos(t), 226 + 5.4 * math.sin(t), 2.1) for t in (i * math.tau / 24 for i in range(24))]; k_.limb(G, (343, 227, 2), (376, 233, 1.8)); [k_.limb(G, (x, 233, 1.7), (x - 1.4, 240, 1.5)) for x in (366, 373)]; c.fire(); things = kit.im; kit.im = room; kit.d = kit.ImageDraw.Draw(room); q = room.load(); t_ = things.load()
    for y in range(170, H):                                              # what lies on the desk throws a shadow away from the window
        for x in range(W): not t_[x, y][3] and (t_[max(0, x - 3), y - 2][3] or t_[max(0, x - 2), y - 1][3]) and q.__setitem__((x, y), v.lerp(q[x, y][:3], (16, 8, 20), .45) + (255,))
    room.alpha_composite(things); keep('letter_room')
    for f in range(4):                                                   # the candle and its light on the desk
        begin(110, 110, f); q = kit.im.load()
        for y in range(110):
            for x in range(110):
                k = 1 - math.hypot(x - 55, y - 44) / (52 - f % 2 * 2)
                if k > 0: q[x, y] = (255, 190, 96, 11 * math.ceil(k * k * 7))
        c = Clay(110, 110); W_ = 'a08a70 c4ac88 dccaa4 efe2c0 fbf4dc ffffff'.split(); w = c.lump(z=2, tex=fur(.3, 90, 10, 2)); w.limb(W_, (55, 60, 6.4), (55, 84, 6.4)); w.ball(W_, 55, 56, 6.6, 2.4); w.limb(W_, (60, 60, 1.6), (60.6, 70, 1.8)); d_ = c.lump(z=0, gloss=.7); d_.ball(G, 55, 89, 18, 4.4); d_.ball(G, 55, 87, 9, 4); d_.ball(G, 75, 86, 4, 3.4); back = kit.im; begin(110, 110); c.fire(); im = kit.im; kit.im = back; kit.d = kit.ImageDraw.Draw(back); back.alpha_composite(im)
        s = (-1.4, 0, 1.6, .4)[f]; b(55, 48, 1, 6, '3a2420')
        for r, h, col in ((4.6, 20, 'e8602a'), (3.6, 16, 'fc9a3a'), (2.4, 12, 'ffd872'), (1.3, 7, 'fffbe0')): poly([(55 - r, 50), (55 - r * .85, 45), (55 + s, 53 - h - f % 2), (55 + r * .85, 44), (55 + r, 50), (55, 54)], col)
        keep(f'candle-{f}')
    v.shafts(W, H, [(190, 24, -.10), (240, 26, .02), (296, 24, .14)], 'ffdca0', 40); keep('letter_light')


def home():
    """The first morning: sunrise behind the hills, dew on the rows, and a house that has waited."""
    begin(W, H); v.heaven('34508e 4a6ca8 6c8cbc 98a8c4 c8bcc0 ecc8ac fcdc9c ffeeb8', 83, 168); v.orb(352, 118, 21, 'fffbe0', 'ffe09a', 3, 1.65); v.wisps(20, 'f8d8b4 f0c0ac fce8c0', 84, 24, 128, (30, 120), False); keep('home_sky')
    begin(WIDE, 140); v.cumulus([(140, 98, 220, 50), (430, 72, 170, 34), (690, 112, 250, 56), (900, 80, 130, 30)], 'fffbe8 fdeacb f6cdb4 dcaab2 b092b0 8c84ac', 85, 'e8bfae', True, (.6, -.7)); keep('home_clouds')
    begin(W, 200); air = 'e8d2b8'; v.cliffs([(60, 66, 90, 2.0), (230, 100, 70, 1.6), (440, 58, 100, 2.4)], '58688e 6c7c9a 8894a4 a6aaac c8c0b0 e6d4b4', 86, 152, air, 352, 1.1, '5c8a78 86a878 b8c884', fall=1.3, blur=.65)
    v.conifers(lambda x: 146 + 4 * math.sin(x * .04), '5a7a88 6e8e8c 8ca492 b0b898', 87, (8, 16), 5, v.hx(air)); hill = lambda x: 150 + 7 * math.sin(x * .017 + 1) + 3 * math.sin(x * .05)
    v.meadow(hill, '2f6250 437c54 62965a 8eb464 bccc78 e6e09c', 88, 200, lambda x, y: .10 + .16 * math.exp(-((x - 352) / 90) ** 2), .6); v.crowns([(x, hill(x) + 6 + (x * 7) % 14, 5 + (x * 3) % 4) for x in range(190, 480, 17)], 'f0e088 bcc866 7aa256 47794c 2f5a46', 89, (1, -1))
    for i in range(7): y = 170 + i * 4; l([(196, y), (330, y - 5 + i)], '8a6a3c' if i % 2 else 'c0a45c')
    put('b_WATCH_TOWER', 410, 166, .34, mul=(.9, .84, .86), add=(24, 18, 14)); put('shop_Livestock', 300, 172, .36, mul=(.92, .84, .84), add=(20, 14, 10)); keep('home_hills')
    begin(W, H, 4); warm = dict(mul=(1.0, .95, .90), add=(8, 4, 0)); grass = '0f2c28 17402f 245636 3c7440 649646 98b954 d6dc78'; sun = lambda x, y: .14 * math.exp(-((x - 330) / 110) ** 2 - ((y - 190) / 50) ** 2) - .20 * clip((90 - x) / 90) - .10 * clip((y - 230) / 40)
    yard = lambda x: 178 + 3 * math.sin(x * .03); v.meadow(yard, grass, 90, None, sun, 1.1)
    put('grand0', 14, 184, 1, **warm); put('grand2', 470, 186, 1, True, **warm); put('birch', 246, 180, .8, **warm); put('house', 128, 190, 1, **warm)
    left, right = lambda y: 116 + (y - 188) * .55 + 4 * math.sin(y * .18), lambda y: 148 + (y - 188) * 1.25 + 4 * math.sin(y * .15 + 1); v.path(left, right, 189, H, '33262a ' + EARTH, 91, 9, 3, light=lambda x, y: .06); v.creep(lambda q: (lambda y: ((left(y) if q.random() < .5 else right(y)) + q.uniform(-3, 3), y))(q.uniform(191, 268)), 170, grass, 92, 6, 4)
    px = kit.im.load(); soil = v.ramp('24130f 3c2118 5a3322 7c4a2e a0683e c89058 ecc08a')
    for r in range(4):                                                   # tilled beds, each row with its own crop
        y0 = 188 + r * 16; a, e = 262 - r * 8, 452 + r * 6
        for x in range(a, e):
            for j in range(12):
                t = .70 - j / 12 * .62 + (noise(x * .28, j * .5 + r * 7, 5) - .5) * .55 + (.12 if j < 2 else 0) + sun(x, y0) * .6; edge = noise(x * .4, r, 8) * 2
                if x - a > j * .3 + edge and e - x > j * .3 + edge: px[x, y0 + j] = soil[int(clip(t, 0, .999) * 7)] + (255,)
        crop = ('crop_Tomato_2', 'crop_Lettuce_3', 'crop_Chili_2', 'crop_Lettuce_2')[r]
        for x in range(a + 12, e - 6, 19): put(crop, x, y0 + 9, .82, **warm)
    for x in range(272, 480, 47): put('fence', x, 186, **warm)
    put('well', 224, 200, .86, **warm); put('hydrangea0', 40, 198, **warm); put('hydrangea2', 192, 192, **warm); put('hay', 372, 184, .8, **warm); put('animal_chicken', 232, 210, .7, **warm); put('animal_cat', 84, 200, .55, **warm);
    v.blooms(70, lambda q: (q.choice((q.uniform(6, 110), q.uniform(200, 256))), q.uniform(200, 262)), FLOWERS, 93, 1.4); [b(x, y, 1, 1, 'fffbe0') for x, y in ((random.randrange(W), random.randrange(196, 268)) for _ in range(90)) if px[x, y][1] > px[x, y][0]]
    keep('home_yard')
    begin(W, H, 5); v.wall(388, W, 222, H, '161c2a ' + COLD, 94, 10, light=lambda x, y: .06); v.stones([(216, 7, 384, W)], '1c2434 4a5666 6b7682 8c948f b4b4a0 e6dcb4', 95, wide=3); pot(414, 218, 11, FLOWERS, 9); pot(458, 218, 12, FLOWERS[1:], 10); ivy(420, 478, 220, 262, 13)
    v.creep(lambda q: (q.uniform(380, W), H + 2), 30, grass, 97, 13, 5); keep('home_front')
    begin(W + 12, 80); bough(96, lambda x: 40 * clip((76 - x) / 90) + 46 * clip((x - 406) / 80) - 8 + 7 * math.sin(x * .13), SHADE, 14, x1=W + 22); keep('home_leaves')
    v.shafts(W, H, [(420, 22, -.62), (372, 16, -.50), (468, 20, -.70)], 'ffe8b0', 44); keep('home_light')
    for f in range(6):                                                   # smoke from the chimney
        begin(40, 70, 8)
        for i in range(7): t = (i + f / 6) / 7; r = 2 + 6 * t; a = 10 + 17 * t + 3 * math.sin(t * 6); v.puffs([(a, 66 - 58 * t, r), (a + r * .7, 67 - 58 * t, r * .66)], v.ramp('fff6e4 f0dcd0 d4c0c4'), sun=(1, -.6))
        q = kit.im.load(); [q.__setitem__((x, y), q[x, y][:3] + (round(230 * clip(y / 56) ** .7) // 32 * 32,)) for y in range(70) for x in range(40) if q[x, y][3]]; keep(f'smoke-{f}')


def logo():
    """The name of the game in carved golden letters."""
    begin(420, 78, 1); gold = '5a2a0c 9a5416 d88a28 f6b840 ffdc78 fff6c8'.split(); s = 'FANTASY MERCHANT'; k = 4; total = sum(len(kit.GLYPHS[ch].split()[0]) + 1 for ch in s) * k - k; x = (420 - total) // 2; y = 22; cells = []
    for ch in s:
        rows = kit.GLYPHS[ch].split(); cells += [(x + i * k, y + j * k, j) for j, r in enumerate(rows) for i, v in enumerate(r) if v == '1']; x += (len(rows[0]) + 1) * k
    for a, e, j in cells: b(a - 3, e - 3, k + 6, k + 9, '2a1210')
    for a, e, j in cells: b(a - 1, e - 1, k + 2, k + 6, '7a3a14')
    for a, e, j in cells: b(a, e, k, k, gold[max(1, 5 - j * 5 // 8)]); b(a, e + k, k, 1, gold[1]) if (a, e + k, j + 1) not in cells else None; b(a, e, k, 1, gold[min(5, 6 - j * 5 // 8)]) if (a, e - k, j - 1) not in cells else None
    for m, w in ((210, 150),):
        for i in range(w): t = i / w; [b(m + sgn * i, 62 + 2 * math.sin(t * 9), 1, 2 if t < .7 else 1, gold[max(1, 4 - int(t * 4))]) for sgn in (1, -1)]
        o(m, 62, 5, 5, gold[1]); o(m, 62, 3.6, 3.6, gold[4]); o(m - 1, 61, 1.4, 1.4, 'ffffff'); [o(m + sgn * 14, 62, 2.4, 2.4, 'c8463c') for sgn in (1, -1)]
    keep('logo')


PAGES = {'1': road, '2': town, '3': raid, '4': letter, '5': valley, '6': home, '7': logo}


def paint(n): PAGES[n]()


if __name__ == '__main__':
    os.makedirs(os.path.join(OUT, 'Story'), exist_ok=True)
    with Pool(4) as pool: pool.map(paint, sys.argv[1:] or list(PAGES), chunksize=1)
