"""The way to Plumhollow in Nightpaw's coach: painted stages of 640 x 360 dots in layers that move past each other. Dusk over a sea of clouds, peaks that
stand out of it, sky lanterns, cranes, carp of cloth; then the clouds open and there lies the town with the five faces behind it, or Amberlake on the way home.
    python3 voyage.py [out.png]      puts the layers on top of each other to look at
    python3 voyage.py pack           writes Voyage.png/.txt"""
import math, os, random, sys
from PIL import Image, ImageDraw
import kit, longblue, vista as v
from clay import noise
from kit import b, l, mix, o, poly
from hollow import AMBER, BLUE, DARKWOOD, GILT, GLOW, JADE, LEAF, MARBLE, PLUM, RED, WHITE, blossom, hexa, lantern, put
from pearl_scenes import haze
from story import small
from vista import clip, hx, lerp

W, H = 640, 360
HERE = os.path.dirname(os.path.abspath(__file__)); SHEETS = os.path.join(HERE, '../../../Assets/Resources/PixelArt')
parts = {}


def keep(name, im=None, px=None, py=None): im = im or kit.im; parts[name] = (im, im.width / 2 if px is None else px, im.height if py is None else py, False)


def cut(sheet, *names):
    """Pictures out of a finished sheet: the town is painted already."""
    im = Image.open(os.path.join(SHEETS, sheet + '.png')).convert('RGBA'); out = {}
    for line in open(os.path.join(SHEETS, sheet + '.txt')):
        q = line.split()
        if len(q) == 7 and (not names or q[0] in names): x, y, w, h, px, py = map(int, q[1:]); out[q[0]] = (im.crop((x, y, x + w, y + h)), px, py)
    return out


def lay(im, art, x, g, z=1.0, flip=False):
    p, px, py = art; p = small(p, z) if z != 1 else p; p = p.transpose(Image.FLIP_LEFT_RIGHT) if flip else p; X, Y = round(x - (p.width - px * z if flip else px * z)), round(g - py * z)
    if X < im.width and X + p.width > 0 and Y < im.height: im.alpha_composite(p, (max(0, X), max(0, Y)), (max(0, -X), max(0, -Y)))


# ---- the sky ----------------------------------------------------------------------------------------------------------------------------------------
def sky():
    kit.begin(W, H); v.heaven('0e0f38 151a52 1f2768 30357e 4a4390 6b5199 91609e b8709c dc8894 f2a88c fcc894 ffe2ac', 4, 318, .42); q = random.Random(12); px = kit.im.load()
    for i in range(230):                                     # stars, the large ones as crosses
        x, y = q.uniform(0, W), q.uniform(0, 190) * q.uniform(.4, 1); c = q.choice(('fff8dc', 'c8d0ff', 'ffdcd0', 'ffffff')); X, Y = int(x), int(y); base = '%02x%02x%02x' % px[X, Y][:3]; b(X, Y, 1, 1, mix(base, c, .85 if i % 3 else .55))
        if i % 23 == 0: [b(X + a, Y + e, 1, 1, mix(base, c, .55)) for a, e in ((1, 0), (-1, 0), (0, 1), (0, -1))]; b(X, Y, 1, 1, 'ffffff')
    for k, (y0, amp, col) in enumerate(((60, 26, '8a9cf0'), (84, 20, 'e8a0dc'))):                      # a river of stars
        for x in range(W):
            m = y0 + math.sin(x / 120 + k) * amp + x * .05
            for y in range(int(m - 20), int(m + 20)):
                t = 1 - abs(y - m) / 20 + (noise(x / 14, y / 7, 5 + k) - .5) * 1.3
                if t > .62 and 0 <= y < H: px[x, y] = lerp(px[x, y][:3], hx(col), .20 if t < .85 else .32) + (255,)
    keep('v_sky', kit.im)
    # the moon stands by itself, because it moves less than anything else; its scars are a paw
    R = 56; kit.begin(260, 260); x = y = 130; px = kit.im.load()
    for j in range(260):
        for i in range(260):
            d = math.hypot(i + .5 - x, j + .5 - y)
            if d <= R: t = clip(.62 + (-(i - x) - (j - y)) / R * .18 + (noise(i / 16, j / 16, 3) - .5) * .30, 0, .999); px[i, j] = v.ramp('e8c07c f4d694 fce8b0 fff4cc fffbe4')[int(t * 5)] + (255,)
            elif d < 128: k = (1 - (d - R) / (128 - R)) ** 1.7; k = int(k * 7) / 7; px[i, j] = (255, 226, 168, int(118 * k)) if k > 0 else (0, 0, 0, 0)
    for a, e, r1, r2 in ((0, 14, 19, 15), (-25, -8, 8, 10), (-9, -20, 8, 11), (10, -20, 8, 11), (26, -8, 8, 10)):
        for j in range(int(y + e - r2), int(y + e + r2 + 1)):
            for i in range(int(x + a - r1), int(x + a + r1 + 1)):
                u, w = (i - x - a) / r1, (j - y - e) / r2
                if u * u + w * w < 1: px[i, j] = hx('eecb8a' if u + w > -.5 else 'dfb573') + (255,)
    keep('v_moon', kit.im, 130, 130)


def peaks(name, wide, tall, masses, tones, moss, fog, seed, pines=0):
    """Pillars of rock as they stand round the river, their feet in mist."""
    kit.begin(wide, tall); v.cliffs(masses, tones, seed, tall, fog, None, 1.5, moss, False, 1.6, .98); im = kit.im; px = im.load(); q = random.Random(seed); f = hx(fog)
    if pines:
        for cx, top, half, st in masses:
            for i in range(pines):
                x = cx + q.uniform(-.5, .5) * half; y = next((j for j in range(tall) if 0 <= int(x) < wide and px[int(x), j][3]), None)
                if y is None: continue
                h = q.uniform(7, 15); lean = q.uniform(-3, 3); l([(x, y + 1), (x + lean, y - h)], '3a2446', 2)
                for k in range(3): o(x + lean * (1 - k * .3) + q.uniform(-2, 2), y - h + k * 3, 5 + k, 2, moss.split()[0 if k else 2]); o(x + lean * (1 - k * .3) - 1, y - h - 1 + k * 3, 4, 1, moss.split()[-1])
    for x in range(wide):                                    # the mist eats their feet
        for y in range(tall):
            if px[x, y][3]: t = clip((y - tall * .45) / (tall * .55) + (noise(x / 40, y / 12, seed) - .5) * .3, 0, 1); px[x, y] = lerp(px[x, y][:3], f, t * .9) + (255,)
    keep(name, im)


def cloud_sea(name, wide, tall, tones, seed, size, crest=.45, lights=None):
    """A sea of clouds: round heads one behind the other. It meets itself at the ends."""
    kit.begin(wide, tall); q = random.Random(seed); t_ = v.ramp(tones); rows = 4
    for r in range(rows):
        base = tall * (crest + r * (1 - crest) / rows); n = int(wide / (size * (1.0 + r * .16))); top = t_[min(len(t_) - 1, 0):]
        for i in range(n): x = (i + q.uniform(-.3, .3)) * wide / n; s = size * q.uniform(.65, 1.25) * (1 + r * .14); v.puffs([(x + a * s, base + q.uniform(-.5, .4) * size * .5 + e * s, s * k) for a, e, k in ((0, 0, 1), (-.8, .35, .7), (.8, .3, .75), (.1, .7, 1.05))], t_[r if r < 2 else 2:], True, None, (-.7, -1))
    px = kit.im.load(); foot = t_[-1]
    for x in range(wide):
        seen = False
        for y in range(tall): 
            if px[x, y][3]: seen = True
            elif seen: px[x, y] = foot + (255,)
    keep(name, kit.im)


# ---- the town out of the clouds ----------------------------------------------------------------------------------------------------------------------
def panorama():
    """Plumhollow at dusk, seen from the air: the faces, the houses above their canals, the bridge, all lamps lit."""
    PW, PH = 760, 330; T = cut('HollowTown'); cliff = Image.open(os.path.join(SHEETS, 'Hollow_Cliff.png')).convert('RGBA'); im = Image.new('RGBA', (PW, PH)); c = small(cliff, .30); im.alpha_composite(c.crop(((c.width - PW) // 2 if c.width > PW else 0, 0, min(c.width, (c.width - PW) // 2 + PW), c.height)) if c.width > PW else c, (max(0, (PW - c.width) // 2), 4)); im = haze(v.mood(im, (.92, .76, .88), (18, 6, 22), False), 'd890a0', .16); kit.im = im; kit.d = ImageDraw.Draw(im); px = im.load(); q = random.Random(7)
    ground = v.ramp('1c3a40 26524a 3a6c4c 5c8a50 8cae5c'); water = v.ramp('1a2c5c 24427a 38609a 6488b8 e8a878 ffd89c'); y0 = 214
    for x in range(PW):                                      # terraces and the ring of water
        for y in range(y0 - 6, PH):
            d = (y - y0) / (PH - y0); e = y0 + 3 * math.sin(x * .03) + (noise(x / 9, 2, 4) - .5) * 5
            if y < e: continue
            t = .5 + (noise(x / 11, y / 5, 9) - .5) * .7 - d * .2; c_ = ground[int(clip(t, 0, .999) * 5)]
            u = ((x - PW / 2) / (PW * .43)); m = y0 + 34 + 66 * math.sqrt(max(0, 1 - u * u)) if abs(u) < 1 else 0; up = y0 + 34 - 12 * math.sqrt(max(0, 1 - u * u)) if abs(u) < 1 else 0
            if abs(u) < 1.03 and (abs(y - m) < 9 or abs(y - up) < 4): k = noise(x / 6, y * .9, 8); c_ = water[int(clip(.30 + (k - .5) * .9 + .25 * (k > .62), 0, .999) * 6)]
            px[x, y] = c_ + (255,)
    order = []
    def add(n, x, g, z=.36, flip=False): order.append((g, n, x, z, flip))
    add('h_pagoda', 122, 250, .42); add('h_mansion', 380, 252, .50); add('h_theatre', 246, 262, .42); add('h_records', 520, 262, .42); add('h_pagoda', 640, 246, .38, True)
    for n, x, g, z in (('h_yushan', 178, 288, .42), ('h_gu', 594, 288, .42), ('h_lian', 306, 296, .42), ('h_hua', 462, 296, .42), ('h_bao', 70, 292, .42), ('h_dou', 704, 294, .42), ('h_cha', 548, 322, .46), ('h_paifang', 384, 326, .52), ('h_river3', 232, 324, .44), ('h_home3', 142, 326, .46), ('h_home1', 664, 328, .46), ('h_home2', 36, 326, .44), ('h_river1', 478, 326, .4)):
        if n in T: add(n, x, g, z)
        else: print('no', n)
    for g, n, x, z, flip in sorted(order):
        if n in T: lay(im, T[n], x, g, z, flip)
    kit.im = im; kit.d = ImageDraw.Draw(im); px = im.load()
    for i in range(70):                                      # plum trees in blossom between them, and lamps on the water
        x, g = q.uniform(6, PW - 6), q.uniform(y0 + 26, PH - 6); r = q.uniform(5, 9); b(x, g - r, 1, r, '4a2434'); [o(x + q.uniform(-r, r) * .7, g - r - q.uniform(0, r), r * .5, r * .42, c) for c in ('a03c68', 'c8587e', 'e88aa4', 'f8b8c0', 'ffdce0')]
    for x in range(PW):                                      # evening light: warm above, blue towards the feet, the lit windows stay
        for y in range(PH):
            p = px[x, y]
            if not p[3]: continue
            hot = p[0] > 200 and p[1] > 130 and p[0] - p[2] > 60; d = y / PH; n_ = lerp(p[:3], hx('5a3c8c'), .20 if not hot else 0); px[x, y] = (tuple(int(c * k) for c, k in zip(n_, (.98, .90, 1.0))) if not hot else tuple(min(255, int(c * 1.04)) for c in p[:3])) + (255,)
    keep('v_town', im)


def home():
    """Amberlake, for the way back: the houses, the market hall and the light of the harbour above the lake, late in the evening."""
    PW, PH = 760, 300; im = Image.new('RGBA', (PW, PH)); T = cut('World'); kit.im = im; kit.d = ImageDraw.Draw(im); q = random.Random(3); y0 = 150
    v.cliffs([(70, 26, 120, 2.0), (250, 84, 90, 1.7), (520, 76, 110, 1.7), (700, 10, 120, 2.0)], '2c2a5e 3c3a74 504c8a 6a609c 8876ac ac8fb8', 5, 190, 'b888b0', None, 1.6, '2c5a5c 3c7a66 5c9a6c'); v.conifers(lambda x: 172, '5c8a80 3e6c72 2c5466 20405a 1a3050', 4, (12, 26), 7)
    px = im.load(); t_ = v.ramp('141c4c 1e2c64 2c4480 4668a0 e0a070 ffdc98')
    for x in range(PW):
        for y in range(168, PH): d = (y - 168) / (PH - 168); k = noise(x / (4 + d * 10), y * .8, 7); px[x, y] = t_[int(clip(.34 - d * .2 + (k - .5) * .8 + (.30 if k > .72 and noise(x / 20, 1, 3) > .45 else 0), 0, .999) * 6)] + (255,)
        g = 214 + 5 * math.sin(x * .021) + 3 * math.sin(x * .06)
        for y in range(int(g), PH): k = noise(x * .5, y * .9, 4); px[x, y] = v.ramp('142c3c 1c4044 285448 3c6c4c 5a8850')[int(clip(.62 - (y - g) / 110 + (k - .5) * .6 + (.2 if y - g < 2 else 0), 0, .999) * 5)] + (255,)
    order = [(224, 'lighthouse-0', 716, .52, 0), (232, 'house', 80, .5, 0), (236, 'windmill', 24, .5, 0), (228, 'home1', 150, .48, 0), (230, 'home3', 212, .48, 0), (228, 'b_SV004', 268, .46, 0), (230, 'home5', 322, .48, 0), (236, 'b_MARKET_HALL', 398, .60, 0), (230, 'home7', 474, .48, 0), (228, 'b_EC002', 524, .46, 0), (231, 'home9', 574, .48, 0), (233, 'home2', 626, .46, 0),
             (256, 'shop_Cake', 118, .46, 0), (258, 'shop_Pharmacy', 186, .46, 0), (259, 'home0', 246, .44, 0), (262, 'shop_Seed', 312, .46, 0), (263, 'shop_Wedding', 486, .46, 0), (260, 'home4', 550, .44, 0), (258, 'shop_Fishing', 612, .46, 0), (256, 'home6', 672, .44, 0)]
    for g, n, x, z, flip in sorted(order): lay(im, T[n], x, g, z, flip)
    for i in range(46): x, g = q.uniform(4, PW - 4), q.uniform(262, PH - 2); n = q.choice(('appletree', 'orangetree', 'willow')); lay(im, T[n], x, g, q.uniform(.30, .42))
    for x in range(PW):
        for y in range(PH):
            p = px[x, y]
            if not p[3]: continue
            hot = p[0] > 205 and p[1] > 150 and p[0] - p[2] > 60 and y > 120; px[x, y] = (tuple(int(c * k) for c, k in zip(lerp(p[:3], hx('4a3a8c'), .34), (.86, .80, 1.0))) if not hot else p[:3]) + (255,)
    keep('v_home', im)


# ---- small things ------------------------------------------------------------------------------------------------------------------------------------
def sky_lantern(name, w, h, seed):
    """A lantern that has been let go. Lit from below."""
    for f in range(2):
        kit.begin(w + 8, h + 12); cx = (w + 8) / 2
        for j in range(h):
            t = j / h; half = w / 2 * (.72 + .28 * math.sin(min(1, t * 1.6) * math.pi / 2)) * (1 if t < .82 else 1 - (t - .82) * 1.0)
            for i in range(int(cx - half), int(cx + half) + 1): u = (i + .5 - cx) / half; k = 1.6 + 3.2 * t - 1.1 * u * u + (.4 if f else 0) - (.9 if abs(abs(u) - .5) < .06 else 0); put(i, 3 + j, hexa(['8a2c1c', 'c04a20', 'e87a2c', 'fbb040', 'ffdc78', 'fff6c8'], k))
        b(cx - w * .32, 3 + h, w * .64, 2, GILT[1]); o(cx, 3 + h - 2, w * .16, 2 + f, 'fffbe0')
        if w > 12: blossom(cx, 3 + h * .42, w * .26, ('c0502c', 'e07a3c'), 'f8b848')
        keep(f'{name}-{f}', kit.im, cx, (h + 12) / 2)


def crane(f):
    """White with black wing tips, seen from the side, flying to the left."""
    kit.begin(58, 44); x, y = 28, 24; w = math.sin(f / 6 * math.tau); up = 13 * w
    far = [(x + 1, y), (x + 9, y), (x + 17, y - up * .8), (x + 14, y - up * .8 - 2), (x + 5, y - 3 - up * .3)]; poly(far, 'a9b0d0'); poly([(x + 12, y - up * .55), (x + 17, y - up * .8), (x + 14, y - up * .8 - 2)], '2a2c54')
    l([(x + 10, y + 2), (x + 24, y + 4)], '4a3c5c', 1); l([(x - 7, y - 1), (x - 14, y - 4), (x - 20, y - 3)], 'e8ecfa', 2); o(x - 20, y - 4, 2, 1.8, 'f8f8ff'); b(x - 21, y - 6, 3, 1, 'e04838'); l([(x - 22, y - 3), (x - 27, y - 2)], '6a5a4a', 1); b(x - 20, y - 4, 1, 1, '1c1a3a')
    o(x + 1, y + 1, 9, 3.6, 'e8ecfa'); o(x, y, 8, 2.6, 'ffffff'); poly([(x + 8, y), (x + 15, y + 2), (x + 8, y + 4)], '2a2c54')
    near = [(x - 4, y), (x + 6, y + 1), (x + 12, y - up), (x + 8, y - up - 3), (x - 2, y - 4 - up * .35)]; poly(near, 'ffffff'); l([(x - 4, y), (x - 2, y - 4 - up * .35), (x + 8, y - up - 3)], 'd4daf4', 1); poly([(x + 5, y - up * .62), (x + 12, y - up), (x + 8, y - up - 3)], '35376a')
    keep(f'v_crane-{f}', kit.im, x, y)


def branches():
    """Plum in blossom, close by: one corner of the picture."""
    kit.begin(250, 170); q = random.Random(5); tips = []
    def grow(x, y, a, long, w, n):
        X, Y = x, y
        for i in range(int(long)):
            a += q.uniform(-.10, .10); X2, Y2 = X + math.cos(a) * 2, Y + math.sin(a) * 2; l([(X, Y), (X2, Y2)], '2c1430', max(1, round(w))); l([(X, Y - w * .3), (X2, Y2 - w * .3)], '6a3448', max(1, round(w * .4))); X, Y = X2, Y2; w = max(1, w * .985)
            if n and i % 9 == 6: grow(X, Y, a + q.choice((-1, 1)) * q.uniform(.45, .9), long * q.uniform(.35, .55), w * .6, n - 1)
            if i > long * .35 and i % 5 == 0: tips.append((X + q.uniform(-4, 4), Y + q.uniform(-4, 4)))
        tips.append((X, Y))
    grow(250, 8, 2.75, 78, 8, 2); grow(250, 60, 2.5, 34, 5, 2); q.shuffle(tips)
    for i, (x, y) in enumerate(tips):
        r = q.uniform(4, 7.4)
        if i % 5 == 0: o(x, y, 2.4, 2.4, 'c0466e'); o(x - .5, y - .5, 1.2, 1.2, 'f29ab2')
        else: blossom(x, y, r, (('b03a66', 'f08cab'), ('d0587c', 'ffc4cf'), ('c86a90', 'ffe2e6'))[i % 3], GILT[4])
    keep('v_branch', kit.im, 250, 0)


def bits():
    for f in range(4):                                       # petals as they turn
        kit.begin(9, 9); w, h = ((3.6, 2.6), (2.4, 3.4), (3.6, 1.4), (1.4, 3.4))[f]; o(4, 4, w, h, 'd8688c'); o(3.6, 3.6, w * .7, h * .7, 'ffc0cc'); keep(f'v_petal-{f}', kit.im, 4, 4)
    kit.begin(32, 28)                                        # a print of light
    for x, y, r, s in ((16, 18, 8, 6.4), (6, 11, 3.4, 4), (12, 6, 3.4, 4.2), (20, 6, 3.4, 4.2), (26, 11, 3.4, 4)): o(x, y, r, s, 'ffcf5c'); o(x, y, r - 1.2, s - 1.2, 'fff0a8'); o(x - .6, y - .6, max(1, r - 3), max(1, s - 3), 'fffdf0')
    keep('v_paw', kit.im, 16, 14)
    for f, r in enumerate((1, 3, 5, 3)): kit.begin(13, 13); l([(6 - r, 6), (6 + r, 6)], 'ffe9a0', 1); l([(6, 6 - r), (6, 6 + r)], 'ffe9a0', 1); b(6, 6, 1, 1, 'ffffff'); r > 3 and b(5, 5, 3, 3, 'fffbe0'); keep(f'v_spark-{f}', kit.im, 6, 6)
    kit.begin(420, 170); t_ = v.ramp('fffdf6 ffe8e2 fccad4 e8a8cc c48cc4 9c78b8'); q = random.Random(4); heads = sorted(((x, 160 - (1 - abs(x - 210) / 200) ** .7 * q.uniform(30, 112), q.uniform(20, 38) * (1.15 - abs(x - 210) / 330)) for x in [18 + i * 13 for i in range(30)]), key=lambda c: c[1])
    for i, (x, y, r) in enumerate(heads): v.puffs([(x + a * r, y + e * r, r * k) for a, e, k in ((0, 0, 1), (-.8, .35, .72), (.8, .3, .75), (.1, .8, 1.1))], t_[min(2, i // 12):], False, 168, (-.7, -1))
    keep('v_puff', kit.im, 210, 168)
    for f in range(4):                                       # a carp of cloth, let go by somebody
        kit.begin(70, 40)
        import lantern_coach as lc; lc.koi(6, 18, f * math.pi / 2, 58, 11, (RED, BLUE, AMBER)[0]); keep(f'v_koi-{f}', kit.im, 35, 20)
    for f in range(4):
        kit.begin(60, 36); lc.koi(5, 16, f * math.pi / 2 + 1, 48, 9, BLUE); keep(f'v_koib-{f}', kit.im, 30, 18)


def scroll():
    """The name of the place on red silk between two rollers of gold; the game rolls it open and writes on it."""
    w, h = 330, 62; kit.begin(w, h); px = kit.im.load()
    for y in range(4, h - 4):
        for x in range(w):
            v_ = (y - 4) / (h - 8); k = 3.0 + (noise(x / 26, y / 9, 3) - .5) * 1.0 + .5 * math.sin(x * .11 + math.sin(y * .1)) * .5 - abs(v_ - .45) * .9
            if (x // 11 + (y - 4) // 11) % 2 == 0 and ((x % 11 - 5) ** 2 + ((y - 4) % 11 - 5) ** 2) in range(9, 14): k += .55
            put(x, y, hexa(RED, k))
    for y, c in ((4, GILT[1]), (5, GILT[4]), (6, GILT[3]), (9, GILT[2]), (h - 10, GILT[2]), (h - 7, GILT[3]), (h - 6, GILT[4]), (h - 5, GILT[1])): b(0, y, w, 1, c)
    keep('v_silk', kit.im, w / 2, h / 2)
    kit.begin(18, 82); b(5, 6, 8, 70, DARKWOOD[1]); [b(5 + i, 6, 1, 70, hexa(GILT, (1.4, 2.8, 4.2, 4.8, 4.0, 3.0, 2.0, 1.0)[i])) for i in range(8)]
    for y in (6, 22, 58, 73): b(4, y, 10, 3, RED[2]); b(4, y, 10, 1, RED[5])
    for y in (4, 78): o(8.5, y, 5, 3.6, GILT[1]); o(8, y - .6, 4, 2.8, GILT[4]); o(7, y - 1.2, 1.4, 1, GILT[5])
    blossom(8.5, 41, 6); keep('v_roller', kit.im, 9, 41)


def paint(only=None):
    jobs = dict(sky=sky, town=panorama, home=home, branch=branches, bits=bits, scroll=scroll,
                far=lambda: peaks('v_far', 960, 150, [(60, 70, 60, 1.7), (170, 26, 46, 2.6), (260, 80, 60, 1.6), (350, 48, 40, 2.4), (450, 18, 54, 2.7), (560, 74, 66, 1.7), (650, 40, 40, 2.5), (740, 60, 60, 1.8), (830, 22, 46, 2.6), (920, 66, 60, 1.7)], '4c4488 5c5096 7060a4 8a72ae a888b8 c8a0be e4b8c0', None, 'e8a8a8', 5),
                mid=lambda: peaks('v_mid', 1200, 220, [(40, 60, 50, 2.6), (190, 110, 70, 1.8), (330, 24, 48, 3.0), (400, 90, 50, 2.2), (560, 128, 80, 1.7), (720, 40, 52, 2.8), (790, 104, 46, 2.2), (960, 132, 80, 1.8), (1090, 30, 50, 3.0), (1160, 100, 40, 2.4)], '2c2a62 3a3674 4c4688 64589a 8270aa a88cb6 d0a8bc f0c8c0', '2c5a5c 3c7a66 5c9a6c 90ba74', 'd898b0', 8, 4),
                sea=lambda: cloud_sea('v_sea', 1280, 120, 'ffe6cc fcc8bc eca4b4 c684b0 9a6aa8 7a5a9e', 3, 24, .36), deck=lambda: cloud_sea('v_deck', 1280, 130, 'fff8ee ffdfd4 f8bcc8 dd98c0 b47cb8 8c68ac', 6, 34, .34),
                small=lambda: ([sky_lantern(n, w, h, 1) for n, w, h in (('v_lamp0', 7, 9), ('v_lamp1', 14, 18), ('v_lamp2', 26, 34))], [crane(f) for f in range(6)]))
    if only: jobs[only](); return
    # every painter in a process of its own; what they made comes back as files
    import subprocess, tempfile, pickle
    with tempfile.TemporaryDirectory() as box:
        run = [(n, subprocess.Popen([sys.executable, os.path.abspath(__file__), 'part', n, os.path.join(box, n)])) for n in jobs]
        for n, p in run:
            if p.wait(): sys.exit('failed: ' + n)
            for name, (size, raw, px, py) in pickle.load(open(os.path.join(box, n), 'rb')).items(): parts[name] = (Image.frombytes('RGBA', size, raw), px, py, False)


def show(path):
    P = parts; out = Image.new('RGBA', (W * 2 + 12, H * 2 + 12), '#101020'); import lantern_coach as lc
    kit.parts.clear(); lc.rides(); ride = kit.parts['n_ride-0']
    def at(im, n, x, y, z=1): p, px, py = P[n][:3]; X, Y = round(x - px), round(y - py); im.alpha_composite(p, (max(0, X), max(0, Y)), (max(0, -X), max(0, -Y)))
    a = Image.new('RGBA', (W, H)); at(a, 'v_sky', 320, 360); at(a, 'v_moon', 470, 92); at(a, 'v_far', 400, 300); at(a, 'v_mid', 420, 336); at(a, 'v_sea', 600, 340)
    for n, x, y in (('v_lamp0-0', 90, 90), ('v_lamp0-0', 180, 130), ('v_lamp1-0', 240, 70), ('v_lamp1-0', 70, 170), ('v_lamp2-0', 130, 60), ('v_crane-0', 330, 90), ('v_crane-2', 380, 110), ('v_koi-0', 560, 190)): at(a, n, x, y)
    at(a, 'v_deck', 500, 380); a.alpha_composite(ride[0], (150, 130)); at(a, 'v_puff', 60, 400); at(a, 'v_branch', 640, 0); out.alpha_composite(a, (0, 0))
    a = Image.new('RGBA', (W, H)); at(a, 'v_sky', 320, 360); at(a, 'v_moon', 540, 72); at(a, 'v_far', 480, 250); at(a, 'v_town', 320, 352); at(a, 'v_deck', 640, 430); at(a, 'v_puff', 40, 390); at(a, 'v_puff', 610, 396); out.alpha_composite(a, (W + 12, 0))
    a = Image.new('RGBA', (W, H)); at(a, 'v_sky', 320, 360); at(a, 'v_moon', 120, 80); at(a, 'v_home', 320, 350); at(a, 'v_deck', 640, 440); at(a, 'v_puff', 40, 400); out.alpha_composite(a, (W + 12, H + 12)); a = Image.new('RGBA', (W, H), '#403858'); at(a, 'v_silk', 320, 60); at(a, 'v_roller', 155, 60); at(a, 'v_roller', 485, 60); at(a, 'v_mid', 600, 330)
    for i in range(4): at(a, f'v_petal-{i}', 40 + i * 14, 130); at(a, f'v_spark-{i}', 120 + i * 20, 130); at(a, f'v_koi-{i}', 240 + i * 74, 130)
    at(a, 'v_paw', 40, 40); [at(a, f'v_crane-{i}', 40 + i * 60, 180) for i in range(6)]; [at(a, f'v_lamp{i}-1', 560 + i * 24, 110) for i in range(3)]; out.alpha_composite(a, (0, H + 12)); out.convert('RGB').save(path)


if __name__ == '__main__':
    if sys.argv[1:2] == ['part']:
        import pickle; paint(sys.argv[2]); pickle.dump({n: (q[0].size, q[0].tobytes(), q[1], q[2]) for n, q in parts.items()}, open(sys.argv[3], 'wb')); sys.exit()
    paint()
    if 'pack' in sys.argv: kit.lamps.clear(); longblue.pack(longblue.crop(parts), 'Voyage', 2048)
    else: show(sys.argv[1] if len(sys.argv) > 1 else 'voyage.png')
