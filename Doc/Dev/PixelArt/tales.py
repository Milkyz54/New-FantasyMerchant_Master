"""The scenes of The Forgotten Debt. Each is a stage of 480 x 270 dots that fills the view; the words stand in a box over its foot, so what matters
happens above line 186. The people are grand.py's: the same hand as Plumhollow, twice as fine.
    python3 tales.py sheet out.png [names]   a look at them
    python3 tales.py pack [names]            writes Assets/Resources/PixelArt/Tales/<name>.png"""
import math, os, random, sys
from concurrent.futures import ProcessPoolExecutor
from PIL import Image, ImageDraw
import grand, kit, vista as v
from clay import noise
from hollow import AMBER, BLUE, DARKWOOD, GILT, GLOW, GREY, JADE, LEAF, MARBLE, PLUM, RED, ROSE, STONE, WHITE, blossom, column, hexa, lantern, put, roof
from kit import b, l, mix, o, poly
from night_market import night, shine
from story import small
from vista import clip, hx, lerp
from voyage import cut, lay

W, H, FLOOR = 480, 270, 184
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../Assets/Resources/PixelArt/Tales')
SEA = 'b0'


def on(im): kit.im = im; kit.d = ImageDraw.Draw(im); return im.load()


def actor(name, x, g=FLOOR + 1, flip=False, mood=None, tint=None, **more):
    """Somebody on the stage: x is their middle, g where they stand. tint = (colour, how much)."""
    im = kit.im; p, px, py = grand.person(name, mood, **more); on(im); p = p.transpose(Image.FLIP_LEFT_RIGHT) if flip else p; px = p.width - px if flip else px
    if tint: q = p.load(); c = hx(tint[0]); [q.__setitem__((i, j), lerp(q[i, j][:3], c, tint[1])[:3] + (q[i, j][3],)) for j in range(p.height) for i in range(p.width) if q[i, j][3]]
    shadow = Image.new('RGBA', im.size); ImageDraw.Draw(shadow).ellipse((x - 27, g - 4, x + 27, g + 4), fill=(16, 8, 30, 96)); im.alpha_composite(shadow); im.alpha_composite(p, (round(x - px), round(g - py))); return on(im)


def glow(x, y, r, c='ffb450', k=.4): return (x, y, r, c, k)


# ---- the sky and the lake --------------------------------------------------------------------------------------------------------------------------------
NIGHT = '0b0b2c 12123e 1b1c54 292a6c 40387e 5e488c 845c94 b07898'
DUSK = '1c1450 35206c 5a3080 8c4486 c25c80 ea8478 fcb07c ffd898'
DAWN = '3a3a80 5a5298 8a6cac c0849c e89c8c fcb888 ffd49c fff0c4'


def stars(n, foot, seed=3):
    q = random.Random(seed)
    for i in range(n): x, y = q.randrange(W), int(q.uniform(0, foot) * q.uniform(.4, 1)); b(x, y, 1, 1, q.choice(('fff8dc', 'c8d0ff', 'ffe0d0'))); i % 13 == 0 and [b(x + a, y + e, 1, 1, '7078b8') for a, e in ((1, 0), (-1, 0), (0, 1), (0, -1))]


def disc(cx, cy, r, reach=5.2, tones='e8b878 f4d090 fce4a8 fff2c8 fffce8', col='ffcf90', k=.5):
    """The moon with its seas, or a sun, and the shine round it that fades away."""
    px = kit.im.load(); T = v.ramp(tones); R = r * reach
    for y in range(max(0, int(cy - R)), min(kit.im.height, int(cy + R))):
        for x in range(max(0, int(cx - R)), min(kit.im.width, int(cx + R))):
            d = math.hypot(x - cx, y - cy)
            if d < r: m = noise(x / r * 3.4, y / r * 3.4, 11) * .7 + noise(x / 2.6, y / 2.6, 3) * .3; px[x, y] = T[int(clip(3.9 - (x - cx + y - cy) / r * .8 - (1.5 if m > .60 else 0) + (.5 if d > r - 2 else 0), 0, 4.99))][:3] + (255,)
            elif d < R: g = int((1 - (d - r) / (R - r)) ** 2.2 * 14 + noise(x * .9, y * .9, 4) * .8) / 14; px[x, y] = lerp(px[x, y][:3], hx(col), k * g)[:3] + (255,)


def clouds(banks, base, lit, moon):
    px = kit.im.load()
    for cx, cy, w, s in banks:
        for y in range(cy - 9, cy + 10):
            for x in range(max(0, cx - w), min(W, cx + w)):
                if not 0 <= y < H: continue
                u = (x - cx) / w; k = (1 - u * u) * 6.4 * (.4 + noise(x / 13, s, s)) - abs(y - cy + 1.5 * math.sin(x / 9 + s)) * (1 if y > cy else 1.35)
                if k > 0: near = clip(1 - math.hypot(x - moon[0], y - moon[1]) / 230, 0, 1); px[x, y] = lerp(hx(base[0] if k > 1.3 else base[1]), hx(lit[0] if k <= 1.3 or y < cy else lit[1]), .12 + .72 * near)[:3] + (255,)


def water(y0, tones, moon=None, seed=7, light='ffdc98', y1=H):
    """The lake: long strokes that widen towards the reader, and the way of light across it."""
    px = kit.im.load(); T = v.ramp(tones); n = len(T) - .01
    for y in range(y0, y1):
        d = (y - y0) / max(1, H - y0); e = 5 + d * 26
        for x in range(W):
            k = noise(x / e, y / (1.1 + d * 2.0), seed) * .72 + noise(x / (e * .3), y * .8, seed + 1) * .28; c = T[int(clip(1.5 + d * -1.0 + (k - .5) * 4.4, 0, n))][:3]
            if moon is not None:
                a = abs(x - moon + 6 * math.sin(y * .7)) / (9 + d * 44)
                if a < 1 and noise(x / (3 + d * 12), y * .62, seed + 5) > .40 + a * .34: c = lerp(c, hx(light), .92 - a * .45)[:3]
            px[x, y] = c + (255,)


def mountains(foot, moon, tones='1c1e4e 262a60 343872 4a4684 685896 8a6ca0', fog='6a5a98', seed=5, h=1.0):
    im = kit.im; far = Image.new('RGBA', (W, foot)); on(far); v.cliffs([(20, foot - 74 * h, 66, 2.0), (110, foot - 46 * h, 60, 1.6), (210, foot - 30 * h, 80, 1.7), (330, foot - 42 * h, 74, 1.7), (446, foot - 84 * h, 70, 2.0)], tones, seed, foot, fog, moon, 1.6, '244a58 2f6464 4c8468'); q = far.load()
    for x in range(W):
        for y in range(foot):
            if q[x, y][3]: t = clip((y - foot + 40) / 40 + (noise(x / 40, y / 9, seed) - .5) * .4, 0, 1); q[x, y] = lerp(q[x, y][:3], hx(fog), t * .75)[:3] + (255,)
    im.alpha_composite(far); on(im)


def shore(y, seed=3, sheet='World', deep='1c1a50', lit=True):
    """Houses on the other side, their panes lit, and the same once more in the water."""
    im = kit.im; row = Image.new('RGBA', (W, 90)); T = cut(sheet); q = random.Random(seed)
    names = (('home1', 'home3', 'b_MARKET_HALL', 'home2', 'house', 'home4', 'shop_Cake', 'b_SV004', 'home2', 'home1', 'shop_Seed') if sheet == 'World' else ('h_river3', 'h_pagoda', 'h_home1', 'h_mansion', 'h_river4', 'h_theatre', 'h_home3', 'h_records', 'h_river5', 'h_pagoda', 'h_home2')); x = 6
    for i, n in enumerate(names * 2):
        if n not in T: continue
        z = .40 if sheet == 'World' else .30; wide = T[n][0].width * z; lay(row, T[n], x + wide / 2, 80 + q.uniform(-2, 2), z); x += wide * .92
        if x > W: break
    night(row, deep, .44, (.80, .74, .98), .8 if lit else 0); im.alpha_composite(row, (0, y - 80)); px = im.load(); r = row.load()
    for j in range(46):                                      # upside down in the water, broken by the strokes
        for i in range(W):
            s = 79 - j - int(noise(i / 7, j / 2, 4) * 3); d = i + int(3 * math.sin(j * .9 + i * .04))
            if 0 <= d < W and s >= 0 and r[d, s][3] and noise(i / 6, j / 1.4, 9) > .36: px[i, y + j] = lerp(px[i, y + j][:3], r[d, s][:3], .55 * (1 - j / 46))[:3] + (255,)
    on(im)


def jetty(cx=240, top=150, w0=96, w1=330, R=('1c0f1c', '3a1c28', '5c2c34', '824838', 'a86a44', 'cc9460')):
    """A landing stage that comes towards the reader, with lamps on its posts."""
    px = kit.im.load(); y = top; row = 0; T = [hx(c) for c in R]
    while y < H:
        d = (y - top) / (H - top); h = 3 + int(d * 8)
        for j in range(h + 1):
            if y + j >= H: break
            e = (y + j - top) / (H - top); half = (w0 + (w1 - w0) * e) / 2
            for x in range(int(cx - half), int(cx + half) + 1):
                if not 0 <= x < W: continue
                u = (x - cx) / half; k = 2.9 + (noise(row * 3.3, 1, 5) - .5) * 1.5 + (noise(x / 11, (y + j) * .8, row) - .5) * 1.1 + (.9 if j == 0 else -2.4 if j == h else 0) - (1.1 if abs(u) > .97 else 0) - .6 * abs(u); px[x, y + j] = T[int(clip(k, 0, 5.99))][:3] + (255,)
        y += h + 1; row += 1
    spots = []
    for y, k in ((top - 2, .7), (top + 32, 1.0)):
        e = (y - top) / (H - top); half = (w0 + (w1 - w0) * max(0, e)) / 2
        for s in (-1, 1):
            x = round(cx + s * (half + 4)); h = round(46 * k); b(x - 2, y - h, 5, h + 12, R[1]); b(x - 2, y - h, 2, h + 12, R[3]); b(x - 3, y - h, 7, 2, R[4]); b(x + (0 if s > 0 else -9), y - h - 1, 10, 2, R[3]); lantern(x + s * 8, y - h + 1, round(6 * k + 1), RED, string=2); spots.append(glow(x + s * 8, y - h + 10, 40 * k + 8, 'ffb050', .42))
    return spots


def bough(flip=False, y=0, z=1.0, name='v_branch'):
    p = cut('Voyage', name)[name][0]; p = p.transpose(Image.FLIP_LEFT_RIGHT) if flip else p; box = p.getbbox(); p = p.crop(box); kit.im.alpha_composite(p.crop((0, 0, min(p.width, W), min(p.height, H))), (0 if not flip else W - min(p.width, W), max(0, y)))


def lotus(spots, seed=1):
    q = random.Random(seed)
    for x, y, r in spots:
        o(x, y, r, r * .36, '143c44'); o(x - 1, y - 1, r - 1, r * .32, '2a6a58'); o(x - r * .25, y - 2, r * .5, r * .16, '5a9a68'); l([(x, y), (x + r * .7, y + 1)], '143c44', 1)
        if q.random() < .55:
            for a, c in ((-4, 'c8587e'), (4, 'c8587e'), (-2, 'f08cab'), (2, 'f08cab'), (0, 'ffd0dc')): poly([(x + a * .4, y - 2), (x + a * 1.5 - 2, y - 8), (x + a * 1.2, y - 12 + abs(a) * .8), (x + a * 1.5 + 2, y - 8)], c)
            b(round(x) - 1, round(y) - 5, 3, 2, GILT[4])


def lake(seed=5, moon=(330, 58), sky=NIGHT, sea='0c1238 141e50 1c2e6a 2c4a8a 4a74ac 8aa8cc', sheet='World', r=30):
    """The lake at night, seen from the landing stage."""
    kit.begin(W, H); v.heaven(sky, seed, 124, .4); dark = sky is NIGHT; dark and stars(150, 90); disc(moon[0], moon[1], r) if dark else disc(moon[0], moon[1], r, 5, 'f6a03c ffc86c ffe08c fff0b0 fffbe0', 'ffd890', .6)
    clouds(((moon[0] + 50, moon[1] + 12, 70, 1), (90, 34, 60, 3), (moon[0] - 70, moon[1] - 18, 50, 2), (420, 24, 54, 6)), ('342e74', '54488e') if dark else ('b0708c', 'e0948c'), ('f8c8a0', 'b87a94') if dark else ('fff0c8', 'f8b890'), moon)
    mountains(122, moon[0]) if dark else mountains(122, moon[0], '4a3a78 5e4a88 7c5e98 a0769c c4909c e4ac9c', 'e0a094'); water(120, sea if dark else '3a3a78 5a5290 8c6c9c c88c98 f0b098 ffe0b0', moon[0]); shore(126, seed, sheet, '1c1a50' if dark else '7a4a78', dark)
    lotus([(30, 214, 17), (66, 236, 22), (18, 250, 20), (440, 222, 18), (462, 246, 22), (404, 252, 16), (88, 200, 12), (410, 200, 11)], seed); return kit.im


# ---- rooms ----------------------------------------------------------------------------------------------------------------------------------------------------
def damask(y1, tones, seed=1):
    """Silk on the wall with a woven pattern of blossoms."""
    px = kit.im.load(); T = v.ramp(tones)
    for y in range(y1):
        for x in range(W):
            u, w = (x + (y // 28 % 2) * 14) % 28 - 14, y % 28 - 14; f = math.hypot(u, w); a = math.atan2(w, u); p = f < 7.4 + 2.2 * math.cos(a * 5 + math.pi / 2) and f > 2; edge = abs(abs(u) * 1.0 + abs(w) - 14) < 1
            k = 2.0 + (.8 if p else 0) + (.6 if edge else 0) - 1.5 * abs(x - W / 2) / W - y / y1 * .4 + (noise(x / 20, y / 14, seed) - .5) * .7; px[x, y] = T[int(clip(k, 0, len(T) - .01))][:3] + (255,)


def boards(y0, tones='1a0c18 32161e 4e2428 6e3a30 92543c b47a50', seed=2):
    """A floor of boards that run to the reader."""
    px = kit.im.load(); T = v.ramp(tones)
    for y in range(y0, H):
        d = (y - y0 + 14) / (H - y0 + 14)
        for x in range(W):
            u = (x - W / 2) / d; c = math.floor(u / 30); f = u / 30 - c; joint = (y + int(noise(c, 1, 3) * 90)) % 44 < 1; k = 2.6 + (noise(c * 3.1, 2, seed) - .5) * 1.7 + (noise(u / 3, y / 9, seed) - .5) * 1.1 - (1.8 if f * 30 * d < 1.1 or joint else 0) + (.6 if y - y0 < 2 else 0); px[x, y] = T[int(clip(k, 0, 5.99))][:3] + (255,)


BOOKS = ((RED, 5), (BLUE, 5), (JADE, 4), (PLUM, 5), (AMBER, 3), (GREY, 2), (DARKWOOD, 4))


def shelves(x, y, w, h, seed=1, row=26, R=DARKWOOD):
    """Shelves of old books, with things between them."""
    q = random.Random(seed); b(x, y, w, h, R[1]); b(x + 4, y + 4, w - 8, h - 4, '140a16'); [b(x + s * (w - 4), y, 4, h, R[3 if s == 0 else 2]) or b(x + s * (w - 4), y, 1, h, R[5 if s == 0 else 3]) for s in (0, 1)]; b(x - 2, y - 4, w + 4, 5, R[4]); b(x - 2, y - 4, w + 4, 1, R[6]); b(x - 2, y, w + 4, 1, R[0])
    yy = y + 4 + row - 4
    while yy < y + h:
        i = x + 5
        while i < x + w - 8:
            pick = q.random()
            if pick < .08 and i < x + w - 18: o(i + 6, yy - 6, 5, 5, GILT[2]); o(i + 5, yy - 7, 4, 4, BLUE[4]); b(i + 3, yy - 2, 7, 2, GILT[3]); i += 14; continue
            if pick < .15 and i < x + w - 14: b(i + 2, yy - 9, 6, 9, JADE[2]); b(i + 2, yy - 9, 2, 9, JADE[4]); b(i + 3, yy - 11, 4, 2, GILT[4]); i += 11; continue
            wide = q.choice((3, 4, 4, 5, 6)); tall = q.randint(row - 14, row - 7); C, n = q.choice(BOOKS); k = q.randint(1, 3)
            if wide + i > x + w - 5: break
            b(i, yy - tall, wide, tall, C[k + 1]); b(i, yy - tall, 1, tall, C[min(len(C) - 1, k + 2)]); b(i + wide - 1, yy - tall, 1, tall, C[max(0, k - 1)]); b(i, yy - tall + 3, wide, 1, GILT[4 if wide > 3 else 3]); wide > 3 and b(i, yy - 4, wide, 1, GILT[3]); i += wide + (q.random() < .1) * 3
        b(x + 3, yy, w - 6, 3, R[3]); b(x + 3, yy, w - 6, 1, R[5]); b(x + 3, yy + 3, w - 6, 1, '0c0610'); yy += row


def drape(x0, x1, y0, y1, R=RED, seed=0, tie=None, side=0):
    """Heavy velvet in deep folds with a golden hem; tied, it swings out to one side."""
    px = kit.im.load()
    for y in range(y0, y1):
        t = (y - y0) / (y1 - y0); a, e = x0, x1
        if tie: f = 1 - .62 * math.exp(-((t - tie) / .20) ** 2) if t < tie else .38 + .34 * (1 - math.exp(-((t - tie) / .16) ** 2)); a, e = (x0, x0 + (x1 - x0) * f) if side < 0 else (x1 - (x1 - x0) * f, x1)
        for x in range(round(a), round(e)):
            u = (x - a) / max(1, e - a); k = 2.5 + 1.7 * math.sin(u * (x1 - x0) * .36 + seed + math.sin(t * 5) * .3) - .9 * u * (1 if side <= 0 else -1) - t * .3
            if 0 <= x < W and 0 <= y < H: px[x, y] = hx(GILT[4 if (x + y) % 3 else 2]) + (255,) if y > y1 - 4 else hx(hexa(R, clip(k, .2, 5.2))) + (255,)
    if tie: y = round(y0 + tie * (y1 - y0)); w = (x1 - x0) * .4; x = x0 if side < 0 else x1 - w; b(round(x), y - 2, round(w), 4, GILT[3]); b(round(x), y - 2, round(w), 1, GILT[5]); tx = round(x + (w if side < 0 else 0)); o(tx, y + 3, 3, 3, GILT[4]); [b(tx - 2 + i * 2, y + 5, 1, 8, GILT[3 + i % 2]) for i in range(3)]


def window(cx, top, w, h, sky, moon=None, view=None):
    """A tall window with a pointed arch and panes in lead."""
    im = kit.im; part = Image.new('RGBA', (W, H)); on(part); v.heaven(sky, 6, top + h, .4); sky is NIGHT and stars(120, top + h, 8); view and view()
    if moon: disc(*moon)
    mask = Image.new('L', (W, H)); m = ImageDraw.Draw(mask); r = w / 2; pts = [(cx - r, top + h), (cx - r, top + r * 1.25)] + [(cx - r + w * (i / 20) * .5, top + r * 1.25 * (1 - math.sin(i / 20 * math.pi / 2) ** .9)) for i in range(21)] + [(cx + r - w * ((20 - i) / 20) * .5, top + r * 1.25 * (1 - math.sin((20 - i) / 20 * math.pi / 2) ** .9)) for i in range(21)] + [(cx + r, top + h)]
    m.polygon(pts, fill=255); on(im); ImageDraw.Draw(im).polygon([(cx + (x - cx) * 1.13, top + h + 6 + (y - top - h) * 1.06) for x, y in pts], fill='#' + DARKWOOD[1]); ImageDraw.Draw(im).polygon([(cx + (x - cx) * 1.09, top + h + 4 + (y - top - h) * 1.045) for x, y in pts], fill='#' + GILT[3]); ImageDraw.Draw(im).polygon([(cx + (x - cx) * 1.06, top + h + 2 + (y - top - h) * 1.03) for x, y in pts], fill='#' + DARKWOOD[2]); im.paste(part, (0, 0), mask)
    for i in range(1, 4): x = round(cx - r + w * i / 4); [b(x, y, 2 if i == 2 else 1, 1, DARKWOOD[1]) for y in range(top, top + h) if mask.getpixel((x, y))]
    for y in range(top + round(r * 1.25), top + h, 22): b(round(cx - r), y, w, 1, DARKWOOD[1])
    b(round(cx - r - 8), top + h, w + 16, 5, DARKWOOD[4]); b(round(cx - r - 8), top + h, w + 16, 1, DARKWOOD[6]); b(round(cx - r - 8), top + h + 5, w + 16, 2, DARKWOOD[0]); return on(im)


def candles(x, g, n=3, h=30):
    """A stand with candles; returns their light."""
    b(x - 1, g - h, 3, h, GILT[3]); b(x - 1, g - h, 1, h, GILT[5]); poly([(x - 8, g), (x - 3, g - 5), (x + 4, g - 5), (x + 9, g)], GILT[2]); b(x - 5, g - 5, 11, 1, GILT[5]); out = []
    for i in range(n): a = (i - (n - 1) / 2) * 11; y = g - h - (4 if abs(a) < 2 else 0); l([(x, g - h + 8), (x + a * .6, g - h + 9), (x + a, y + 2)], GILT[3], 2); b(round(x + a) - 3, y, 7, 2, GILT[4]); b(round(x + a) - 1, y - 9, 3, 9, 'f8f0dc'); b(round(x + a) + 1, y - 9, 1, 9, 'd0b89c'); o(x + a, y - 13, 2, 3.6, 'f6a03c'); o(x + a, y - 12, 1, 2, 'fff6cc'); out.append(glow(x + a, y - 12, 34, 'ffb450', .30))
    return out


def table(x, y, w, h, R=DARKWOOD, cloth=None):
    """A heavy table with carved legs; y is its top edge."""
    b(x + 4, y + 7, w - 8, h - 7, R[1]); [b(x + 4 + i * (w - 8) // 4, y + 10, (w - 8) // 4 - 3, h - 14, R[2]) or b(x + 4 + i * (w - 8) // 4, y + 10, (w - 8) // 4 - 3, 1, R[4]) or o(x + 4 + i * (w - 8) // 4 + (w - 8) // 8 - 1, y + 10 + (h - 14) // 2, 3, 3, GILT[3]) for i in range(4)]
    if cloth: [b(x + 12 + i, y + 6, 1, round(h * .55 + 3 * math.sin(i * .4)), hexa(cloth, 2.6 + math.sin(i * .5))) for i in range(w - 24)]
    b(x, y, w, 7, R[3]); b(x, y, w, 1, R[6]); b(x, y + 1, w, 1, R[5]); b(x, y + 6, w, 1, R[0]); b(x, y + 5, w, 1, GILT[3])


def study(sky=NIGHT, moon=(240, 66, 20), closed=False):
    """Count Valerian's room: silk, velvet, books, and a window to the east that he never opens."""
    kit.begin(W, H); damask(150, '180814 2e0f20 48162c 641f36 842c40'); b(0, 146, W, 26, DARKWOOD[2]); b(0, 146, W, 1, GILT[4]); b(0, 147, W, 2, GILT[2]); [b(i * 30 + 3, 152, 24, 16, DARKWOOD[1]) or b(i * 30 + 3, 152, 24, 1, DARKWOOD[4]) for i in range(16)]; boards(170)
    window(240, 14, 104, 134, sky, moon)
    if closed: drape(178, 242, 8, 168, RED, 0); drape(238, 302, 8, 168, RED, 2)
    else: drape(166, 226, 8, 172, RED, 0, .60, -1); drape(254, 314, 8, 172, RED, 2, .60, 1)
    b(160, 4, 160, 6, GILT[2]); b(160, 4, 160, 1, GILT[5]); [o(x, 7, 5, 5, GILT[4]) or o(x - 1, 6, 2, 2, GILT[5]) for x in (160, 320)]
    for i in range(8): x = 168 + i * 18; [b(x + a, 10, 1, round(7 * math.sin(a / 18 * math.pi)) + 3, hexa(RED, 3.4 - a * .08)) for a in range(18)]
    shelves(20, 22, 120, 146, 3); shelves(340, 22, 120, 146, 8)
    for y in range(176, H):                                   # a carpet with a border of gold
        e = 150 + (y - 176) * 1.1; px = kit.im.load()
        for x in range(round(240 - e), round(240 + e)):
            if 0 <= x < W: d = min(x - 240 + e, 240 + e - x); u = (x - 240) / (1 + (y - 176) * .008); p = abs((u % 28) - 14) + abs(((y - 176) * 1.4 % 28) - 14); px[x, y] = hx(GILT[3] if 5 < d < 8 or y in (179, 180) else hexa(PLUM, 1.2) if d < 5 or y < 179 else hexa(RED, 2.2 + (.9 if 5 < p < 8 else 0) + (noise(x / 5, y / 3, 3) - .5) * .8)) + (255,)
    return kit.im


def valerian(x=318, g=FLOOR + 4, flip=True, mood=None, **k): actor('valerian', x, g, flip, mood, **k)


def coin(x, y, r=4): o(x, y, r, r * .62, GILT[1]); o(x, y - 1, r, r * .62, GILT[4]); o(x - 1, y - 1.4, r * .5, r * .28, GILT[5])


# ---- papers -------------------------------------------------------------------------------------------------------------------------------------------------------
def scribble(x, y, w, seed, col='5a4a5a'):
    q = random.Random(seed); i = x
    while i < x + w - 6: n = q.randint(5, 16); n = min(n, x + w - i); [b(i + k, y + (0, -1, 0, 1)[(k + seed) % 4] * (q.random() < .55), 1, 1, col) for k in range(n)]; q.random() < .5 and b(i + q.randint(0, max(1, n - 1)), y - 3, 1, 3, col); i += n + 4


def wax(x, y, r=11, C=RED, sign='plum'):
    q = random.Random(4)
    for i in range(9): a = i / 9 * math.tau; o(x + math.cos(a) * r * .86, y + math.sin(a) * r * .8, r * .34, r * .32, C[1])
    o(x, y, r, r * .94, C[1]); o(x - .6, y - .8, r - 1, r * .9 - 1, C[3]); o(x, y, r * .72, r * .68, C[2]); sign == 'plum' and blossom(x, y, r * .55, (C[1], C[4]), C[5]); o(x - r * .5, y - r * .6, r * .2, r * .14, C[5])
    if sign == 'wing': [poly([(x, y + 2), (x + s * r * .6, y - r * .5), (x + s * r * .55, y), (x + s * r * .3, y + r * .4)], C[5]) for s in (-1, 1)]


def quill(x, y, k=1.0, col=('b8b0c0', 'e8e4ee', 'ffffff')):
    """A feather in a hand's reach; (x, y) is its point."""
    pts = [(x + i * 1.0 * k, y - i * 1.55 * k) for i in range(44)]; l(pts[:14], '3a2a2a', 2)
    for i in range(10, 44): a, e = pts[i]; w = 8 * k * math.sin((i - 9) / 35 * math.pi) ** .7; [b(round(a + s * j * .9), round(e + j * .5), 1, 1, col[2 if s < 0 and j < w * .6 else 1 if (i + j) % 5 else 0]) for s in (-1, 1) for j in range(int(w * (1 if s < 0 else .7)))]
    l(pts, 'c8c0cc', 1)


def desk(tones='1c0e1a 34182a 502636 703a3e 945448 b87c5c', seed=5):
    """A desk by night, seen by somebody who sits at it."""
    kit.begin(W, H); px = kit.im.load(); T = v.ramp(tones)
    for y in range(H):
        r = y // 45; 
        for x in range(W): k = 2.4 + (noise(r * 5, 3, seed) - .5) * 1.2 + (noise(x / 34 + r * 9, y / 2.6, seed) - .5) * 2.0 + (noise(x / 9 + r * 9, y * 1.0, seed + 2) - .5) * .8 - (2 if y % 45 == 0 else 0) + (.5 if y % 45 == 1 else 0) - math.hypot((x - 240) / 300, (y - 100) / 190) * 1.5; px[x, y] = T[int(clip(k, 0, 5.99))][:3] + (255,)
    return kit.im


def sheet(x0, y0, x1, y1, seed=3, tones='b88a54 d8b078 eccc94 f8e2b4 fdeecb fff6de', torn=True):
    """An old sheet of paper with a worn edge that throws a shadow."""
    im = kit.im; sh = Image.new('RGBA', im.size); ImageDraw.Draw(sh).rectangle((x0 + 5, y0 + 7, x1 + 7, y1 + 8), fill=(16, 6, 22, 130)); im.alpha_composite(sh); px = on(im); T = v.ramp(tones)
    for y in range(y0 - 2, y1 + 3):
        for x in range(x0 - 2, x1 + 3):
            e = min(x - x0, x1 - x) + (noise(3, y / 5, seed) - .5) * 5 * torn, min(y - y0, y1 - y) + (noise(x / 5, 7, seed) - .5) * 5 * torn; d = min(e)
            if d < 0 or not (0 <= x < W and 0 <= y < H): continue
            g = noise(x / 3.1, y / 2.3, seed) * .5 + noise(x / 40, y / 30, seed + 4) * .5; t = .82 + (g - .5) * .5 - (.5 if d < 1 else .28 if d < 3 else .12 if d < 8 else 0) * (.6 + g * .7) - (.10 if abs(y - (y0 + y1) / 2) < 1 else 0); px[x, y] = T[int(clip(t, 0, .999) * 6)][:3] + (255,)


def inkwell(x, y): o(x, y + 1, 14, 9, '0c0a18'); b(x - 12, y - 12, 24, 14, BLUE[1]); b(x - 12, y - 12, 5, 14, BLUE[3]); b(x + 8, y - 12, 4, 14, BLUE[0]); o(x, y - 12, 12, 5, BLUE[4]); o(x, y - 12, 9, 3.4, '0a0814'); b(x - 13, y - 4, 26, 2, GILT[3]); b(x - 13, y - 4, 26, 1, GILT[5])


def candle(x, y, h=40):
    o(x, y + 3, 22, 9, GILT[1]); o(x, y + 1, 21, 8, GILT[3]); o(x - 2, y, 17, 6, GILT[4]); b(x - 7, y - h, 14, h, 'f0e4c8'); b(x - 7, y - h, 4, h, 'fffaf0'); b(x + 4, y - h, 3, h, 'c8ac90'); o(x, y - h, 7, 3, 'fffdf4'); [b(x - 7 + i * 5, y - h, 2, 6 + i * 5 % 9, 'fffaf0') for i in range(3)]; o(x, y - h - 10, 5, 10, 'f6843c'); o(x, y - h - 8, 3.6, 7, 'ffcc5c'); o(x, y - h - 6, 2, 4, 'fffbe0'); return glow(x, y - h - 8, 120, 'ffa848', .42)


# ---- every scene ----------------------------------------------------------------------------------------------------------------------------------------------------------
def finish(spots=(), dark=70):
    im = kit.im; shine(im, spots); v.edges(W, H, '0a0418', dark, .80); im.alpha_composite(kit.im); on(im); return im


def lastLake(i):
    lake(5, (330, 58)); spots = jetty(); bough(False); bough(True, 0) if i > 1 else None
    if i == 0: actor('corin', 262, 178, True, 'calm')
    if i == 1: actor('corin', 292, 180, True); actor('merchant', 190, 186)
    if i == 2: actor('corin', 292, 180, True, 'sad'); actor('merchant', 190, 186)
    if i == 3: actor('corin', 284, 182, True, 'calm', item='book'); actor('merchant', 196, 186, mood='sad')
    return finish(spots)


def lastClerk(i):
    if i == 1: lake(7, (240, 70), DAWN, r=24); spots = jetty(); bough(False); actor('corin', 292, 182, True, 'glad', hat=None, item=None); actor('merchant', 190, 186, mood='glad')
    if i == 2: lake(5, (330, 58)); spots = jetty(240, 154, 400, 620); bough(False); bough(True); actor('corin', 240, 182, True, 'glad'); [actor(n, x, 186, x > 240, 'glad') for n, x in (('merchant', 162), ('cha', 90), ('lian', 322), ('bao', 398))]
    if i == 3: lake(5, (330, 58)); spots = jetty(); bough(False); actor('corin', 262, 182, True, 'sad')
    return finish(spots)


def lastVow(i):
    lake(9, (240, 60), sheet='HollowTown', r=34); spots = jetty(); bough(False); bough(True)
    if i == 4:
        for k in range(9): x = 20 + k * 55; y = 30 + 18 * math.sin((k + .5) / 9 * math.pi); lantern(x, y, 9 + k % 2 * 2, (RED, AMBER)[k % 2], string=5); spots.append(glow(x, y + 12, 42, 'ffb050', .36))
        l([(x, 28 + 18 * math.sin((x + 8) / 496 * math.pi)) for x in range(0, W, 6)], '1c1024', 1)
    if i == 7:
        for k in range(6): kit.d.arc((240 - 30 - k * 26, 140 - k * 3, 240 + 30 + k * 26, 152 + k * 5), 0, 360, fill='#bfe8f0' if k % 2 == 0 else '#6a9ac8', width=1)
        for k in range(14): x = 20 + k * 34; y = 132 + (k * 37) % 26; poly([(x - 5, y), (x + 5, y), (x + 3, y + 3), (x - 3, y + 3)], RED[3]); b(x - 1, y - 5, 3, 5, 'fff0b0'); spots.append(glow(x, y - 3, 14, 'ffc060', .5))
    if i == 3:
        import lantern_coach as c
        for x, y, R, t in ((96, 60, RED, 0), (150, 34, BLUE, 1), (330, 34, AMBER, 2), (384, 60, RED, 3)): c.koi(x, y, t, 60, 15, R)
        l([(40, 26), (240, 12), (440, 26)], '1c1024', 1)
    return finish(spots)


def lastEnd(i):
    desk(); spots = [candle(52, 116)]; sheet(108, 14, 380, 236, 3); [scribble(136, 40 + k * 13, 216 - (k == 5) * 90, 7 + k) for k in range(6)]; b(136, 26, 216, 1, GILT[2]); blossom(244, 26, 7, (RED[2], RED[4]), GILT[4]); inkwell(424, 146); quill(420, 138, 1.15)
    if i == 1: wax(330, 146, 17); [coin(36 + k // 4 * 22, 178 - (k % 4) * 5 + k // 4 * 6, 10) for k in range(8)]; scribble(140, 146, 120, 40, '2a1a3a')
    if i == 2: [wax(140 + k * 34, 146 + (k % 2) * 3, 12, (RED, PLUM, JADE, BLUE, AMBER, RED)[k]) for k in range(6)]; spots.append(glow(244, 120, 130, 'ffd080', .16))
    if i == 3: b(150, 158, 188, 1, '6a4a4a'); wax(344, 170, 13, PLUM, 'wing')
    return finish(spots)


def lastInk():
    forest(); spots = [glow(150, 150, 70, '8cf0a0', .35)]; cauldron(150, 186, 'a07af0', 'd8c0ff', '5a3aa8'); actor('isolde', 300, 186, True, 'calm'); moonflower(236, 126); b(214, 168, 40, 18, DARKWOOD[3]); b(214, 168, 40, 2, DARKWOOD[5]); flask(228, 168, '4a2a8a'); flask(244, 168, '2a1a4a'); return finish(spots + [glow(236, 116, 60, 'd8c0ff', .5)])


def lastCurtain():
    study(closed=True); spots = candles(86, 168) + candles(394, 168); valerian(296, mood='glad'); actor('merchant', 186, 188, mood='glad'); return finish(spots, 100)


def lastDawn():
    study(DAWN, (240, 116, 17, 6.5, 'f6a03c ffc86c ffe08c fff0b0 fffbe0', 'ffe0a0', .7)); px = kit.im.load()
    for y in range(20, H):                                   # the first light lies on the floor
        for x in range(W):
            u = abs(x - 240) / (52 + max(0, y - 150) * 1.0)
            if u < 1 and y > 150: px[x, y] = lerp(px[x, y][:3], hx('ffc070'), .42 * (1 - u * .4))[:3] + (255,)
    valerian(300, mood='glad'); actor('merchant', 182, 188, mood='glad'); return finish([glow(240, 116, 150, 'ffc880', .30)], 40)


def lastSlip(wet=False):
    desk(seed=9); spots = [candle(60, 120, 34)]; sheet(150, 10, 330, 232, 8); b(170, 24, 140, 14, RED[2]); b(170, 24, 140, 1, RED[4]); blossom(240, 31, 6, (GILT[2], GILT[5]), RED[3]); [scribble(172, 54 + k * 14, 90, 50 + k) or scribble(284, 54 + k * 14, 26, 70 + k, 'a83a30') for k in range(5)]; [b(172 + i * 6, 126, 4, 1, '8a6a5a') for i in range(23)]
    kit.d.rectangle((196, 136, 284, 172), outline='#a08a78'); [b(196 + i * 8, 136, 4, 1, 'fff6de') for i in range(11)]; kit.d.ellipse((268, 176, 312, 212), outline='#c89c68', width=2); kit.d.arc((270, 178, 310, 210), 20, 200, fill='#dcb888', width=3)       # an empty field, and the ring of a cup
    b(382, 96, 60, 46, BLUE[3]); o(412, 142, 30, 10, BLUE[2]); o(412, 96, 30, 10, BLUE[5]); o(412, 97, 26, 7.5, '58a8c8'); o(405, 95, 10, 2.4, 'd0f4f4'); [blossom(392 + i * 20, 120, 6, (WHITE[4], 'ffffff'), GILT[4]) for i in range(3)]
    if wet:                                                   # the water has climbed into the paper, and something shines in it
        px = kit.im.load()
        for y in range(8, 236):
            for x in range(146, 336):
                d = math.hypot((x - 240) / 86, (y - 78) / 74) + (noise(x / 9, y / 9, 5) - .5) * .34
                if d < 1 and px[x, y][0] > 120: px[x, y] = lerp(px[x, y][:3], hx('7ac8d8' if d > .93 else 'b8e4e4' if d > .62 else 'd4f0ec'), .82 if d > .93 else .74)[:3] + (255,)
        [scribble(206 + k * 4, 118 + k * 6, 70 - k * 8, 90 + k, '3a8aa8') for k in range(2)]; [star4(240 + a, 78 + e, 'ffffff') for a, e in ((-62, -30), (60, -22), (-54, 34), (58, 30))]; spots.append(glow(240, 74, 110, 'a0f0f0', .20))
    return finish(spots)


# ---- the wagon under the plum tree ----------------------------------------------------------------------------------------------------------------------------------------
def camp(seed=3):
    """Where the wagon stands at night: a hill above the lights of the town, an old plum tree, a table and two cushions."""
    lake(seed, (96, 50), r=26); im = kit.im; px = im.load(); T = v.ramp('10203a 183444 22504a 326c4e 4c8a54 7cae62')
    for y in range(140, H):
        for x in range(W):
            e = 158 - 12 * math.sin(x / W * math.pi) + (noise(x / 4, 1, 3) - .5) * 5
            if y > e: k = noise(x * .5, y * .8, 4); near = math.hypot((x - 250) / 170, (y - 180) / 60); px[x, y] = T[int(clip(3.6 - near * 1.7 + (k - .5) * 1.9 - (y - e) / 150 + (.8 if y - e < 2 else 0), 0, 5.99))][:3] + (255,)
    C = cut('Nightpaw', 'n_wagon', 'n_cat-0', 'n_cat-8', 'n_cat-4'); lay(im, C['n_wagon'], 366, 192); on(im)
    q = random.Random(2); x, y = 28, 214; pts = [(28, 214), (34, 180), (26, 150), (44, 118), (40, 84), (70, 52), (110, 30)]           # the tree
    for (a, e), (c, d), w in zip(pts, pts[1:], (22, 18, 15, 12, 9, 6)): l([(a, e), (c, d)], '2a1428', w); l([(a - w * .25, e), (c - w * .25, d)], '6a3448', max(1, w // 3))
    for a, e, c, d in ((40, 100, 8, 60), (44, 118, 92, 96), (70, 52, 60, 14), (92, 96, 130, 90)): l([(a, e), (c, d)], '2a1428', 5); l([(a - 1, e - 1), (c - 1, d - 1)], '6a3448', 1)
    for i in range(210):
        a, e = q.choice(((110, 26), (60, 14), (8, 56), (130, 88), (84, 44), (30, 24), (150, 14), (100, 70))); a += q.gauss(0, 17); e += q.gauss(0, 9)
        if i < 90: o(a, e, q.uniform(4, 8), q.uniform(3, 5), ('7a2a4c', 'a03c68', 'c8587e')[i % 3])
        else: blossom(a, e, q.uniform(2.6, 4.4), (('b03a66', 'f08cab'), ('d0587c', 'ffc4cf'))[i % 2], GILT[4])
    lantern(98, 58, 9, AMBER, string=6); return [glow(98, 74, 62, 'ffb050', .42), glow(330, 110, 70, 'ffb050', .22)], C


def tea(x=222, y=176, cups=(-14, 14), pot=True):
    b(x - 34, y, 68, 5, DARKWOOD[4]); b(x - 34, y, 68, 1, DARKWOOD[6]); b(x - 34, y + 4, 68, 1, DARKWOOD[1]); [b(x + s * 28 - 2, y + 5, 5, 12, DARKWOOD[2]) for s in (-1, 1)]; b(x - 30, y + 7, 60, 2, GILT[2])
    if pot: o(x, y - 6, 8, 6, JADE[2]); o(x - 1, y - 7, 6, 4, JADE[4]); b(x - 3, y - 13, 6, 2, GILT[4]); l([(x + 7, y - 6), (x + 13, y - 11)], JADE[3], 2)
    for c in cups: cup(x + c * 1.6, y)


def cup(x, y): poly([(x - 5, y - 6), (x + 5, y - 6), (x + 3, y), (x - 3, y)], WHITE[5]); b(round(x) - 5, y - 6, 10, 1, GILT[4]); b(round(x) - 4, y - 4, 8, 1, BLUE[3]); [o(x + 1.4 * math.sin(k * 1.2), y - 9 - k * 2.6, 1.3, 1.2, 'e8dce8') for k in range(5)]


def mask_on(x, y, turn=0):
    """The white cat's mask, middle at (x, y); held at a slant when it is not on a face."""
    c, s = math.cos(turn), math.sin(turn); R = lambda pts: [(x + a * c - e * s, y + a * s + e * c) for a, e in pts]; poly(R([(-19, -4), (-18, -24), (-7, -14), (7, -14), (18, -24), (19, -4), (15, 12), (0, 20), (-15, 12)]), '2a1a3a'); poly(R([(-17, -4), (-16, -21), (-7, -12), (7, -12), (16, -21), (17, -4), (13, 11), (0, 18), (-13, 11)]), 'f8f0e4'); poly(R([(-17, -4), (-16, -21), (-12, -16), (-13, 8), (0, 18), (-13, 11)]), 'ffffff')
    for t in (-1, 1): poly(R([(t * 3, 2), (t * 7, -4), (t * 14, -5), (t * 11, 3)]), '140a1e'); poly(R([(t * 14, -17), (t * 14, -10), (t * 9, -12)]), 'c0392b'); [l(R([(t * 7, 8 + k * 3), (t * 16, 6 + k * 4)]), 'c0392b', 1) for k in (0, 1)]; a, e = R([(t * 9, -2)])[0]; b(round(a), round(e), 2, 2, 'ffd860')
    a, e = R([(0, 6)])[0]; o(a, e, 2.4, 1.8, 'c0392b'); a, e = R([(0, -8)])[0]; blossom(a, e, 4, ('c0392b', 'f07850'), GILT[4])


def lastFace(i):
    """At the table, a mask between two old friends: on, lifted, in his hand, and then the face itself."""
    spots, C = camp(); g = 186; tea(196, 174, (-13, 13)); actor('elder', 272, g, True, None if i < 3 else 'glad'); actor('merchant', 122, 188, mood='glad' if i == 3 else None); fx, fy = 266, g - 41
    if i == 0: mask_on(fx, fy)
    if i == 1: mask_on(fx - 5, fy - 14, -.35)
    if i == 2: mask_on(fx - 34, fy + 14, -.5)
    if i == 3: mask_on(202, 160, 1.2)
    cat = C['n_cat-8' if i == 3 else 'n_cat-0']; lay(kit.im, cat, 420, 196, .62) ; on(kit.im); return finish(spots)


def lastMask():
    spots, C = camp(); tea(196, 174, (-13, 13)); actor('elder', 272, 186, True, robe='2a2048', trim='c8a040', sash='7a2c5a', beard=None, long_beard=False, hat='hood', hatc='3a2c60'); mask_on(266, 145); actor('merchant', 122, 188); lay(kit.im, C['n_cat-0'], 420, 196, .62); on(kit.im); return finish(spots)


def lastIn():
    """Inside the wagon: a stove, two cups, everything he owns within reach."""
    kit.begin(W, H); T = v.ramp('2a1220 4a2028 6e3430 96503a c07a4c'); px = kit.im.load()
    for y in range(H):
        for x in range(W): k = 2.7 + (noise(x // 26 * 3, 2, 4) - .5) * 1.4 + (noise(x / 3, y / 30, 3) - .5) * .8 - (1.6 if x % 26 == 0 else 0) - math.hypot((x - 240) / 300, (y - 110) / 170) * 1.4; px[x, y] = T[int(clip(k, 0, 4.99))][:3] + (255,)
    boards(176); [b(0, y, W, 6, DARKWOOD[3]) or b(0, y, W, 1, DARKWOOD[6]) or b(0, y + 6, W, 2, DARKWOOD[0]) for y in (20,)]; window(240, 34, 78, 88, NIGHT, (256, 62, 13)); drape(188, 214, 30, 132, AMBER, 1, .55, -1); drape(266, 292, 30, 132, AMBER, 2, .55, 1)
    shelves(22, 48, 108, 82, 12); shelves(352, 48, 108, 82, 21); spots = []
    for x, R in ((58, RED), (160, AMBER), (318, AMBER), (424, RED)): lantern(x, 26, 9, R, string=4); spots.append(glow(x, 42, 64, 'ffb050', .34))
    [set_thing(n, x, 176) for n, x in (('furn_FAIR_01', 28), ('furn_FAIR_08', 452))]; b(60, 150, 44, 26, GREY[1]); b(60, 150, 44, 2, GREY[4]); o(82, 164, 11, 8, 'f6843c'); o(82, 166, 7, 5, 'ffdc7c'); b(76, 130, 12, 20, GREY[2]); spots.append(glow(82, 162, 70, 'ff9040', .4))
    tea(240, 172, (-14, 14)); actor('elder', 330, 188, True, 'glad'); actor('merchant', 152, 188, mood='glad'); C = cut('Nightpaw', 'n_cat-8'); lay(kit.im, C['n_cat-8'], 408, 196, .62); on(kit.im); return finish(spots, 90)


def set_thing(n, x, g, z=1.0):
    from night_market import goods
    p = goods(n); p = p.crop(p.getbbox()); p = small(p, z) if z != 1 else p; kit.im.alpha_composite(p, (round(x - p.width / 2), round(g - p.height)))


def lastOut():
    spots, C = camp(); b(150, 178, 60, 8, DARKWOOD[3]); b(150, 178, 60, 1, DARKWOOD[6]); b(146, 186, 68, 8, DARKWOOD[2]); b(146, 186, 68, 1, DARKWOOD[5]); cup(180, 178); actor('elder', 262, 188, False, 'calm'); lay(kit.im, C['n_cat-4'], 420, 196, .62); on(kit.im); return finish(spots, 90)


def cart():
    spots, C = camp(); lay(kit.im, C['n_cat-0'], 232, 196); on(kit.im); return finish(spots)


# ---- the study ------------------------------------------------------------------------------------------------------------------------------------------------------------
def lesson(i):
    study(DAWN if i == 6 else NIGHT, (240, 112, 15, 6, 'f6a03c ffc86c ffe08c fff0b0 fffbe0', 'ffe0a0', .7) if i == 6 else (252, 58, 19)); spots = candles(82, 168) + candles(398, 168) if i != 6 else [glow(240, 112, 130, 'ffc880', .28)]
    table(136, 158, 118, 34, cloth=None if i == 4 else PLUM); x = 196; y = 158
    if i == 1: [coin(152 + (k % 7) * 13 + (k // 7) * 6, y - 2 - (k // 7) * 6 - (k * 7 % 3), 7) for k in range(19)]; set_thing('i_Crystal', 238, y, 1)
    if i == 2: sheet(152, 136, 210, 160, 5); scribble(158, 144, 44, 3); scribble(158, 150, 30, 4); quill(204, 150, .7, (GILT[2], GILT[4], GILT[5])); spots.append(glow(216, 122, 40, 'ffd880', .3))
    if i == 3: b(178, 112, 36, 46, DARKWOOD[2]); b(178, 112, 36, 1, DARKWOOD[5]); roof(196, 112, 50, 12, 'amber', lift=5, beasts=0, tails=False, bells=False); o(196, 130, 13, 13, GILT[2]); o(196, 130, 11, 11, 'fff6de'); l([(196, 130), (196, 122)], '2a1a2a', 2); l([(196, 130), (203, 134)], '2a1a2a', 2); b(192, 146, 8, 9, GILT[1]); o(196, 151, 3, 3, GILT[4])
    if i == 4: o(196, 152, 20, 8, WHITE[3]); o(196, 150, 19, 7, WHITE[5]); o(196, 149, 15, 5, 'c83a28'); o(191, 148, 5, 1.6, 'f07850'); [o(186 + k * 7, 140 - (k % 2) * 4 - j * 4, 2, 1.8, 'e8dce8') for k in range(4) for j in range(3)]; l([(212, 150), (226, 136)], GILT[4], 2)
    if i == 5: b(180, 104, 34, 54, GILT[2]); o(197, 126, 18, 26, GILT[4]); o(197, 126, 15, 23, '1c2c58'); l([(188, 118), (198, 106)], '6a8ac0', 2); l([(192, 134), (208, 114)], '3a5690', 2)
    if i == 6: cup(182, y); cup(210, y)
    valerian(306, mood={1: None, 2: 'sad', 3: 'calm', 4: 'glad', 5: 'sad', 6: 'glad'}[i], item='cup' if i in (4, 6) else None); return finish(spots, 90)


def sealDoor():
    """He waits at your step until he is asked in."""
    lake(5, (100, 52), r=28); im = kit.im; px = im.load(); T = v.ramp('12182c 1c2a3c 2c4048 445a54 648068')
    for y in range(146, H):
        for x in range(W): k = noise(x * .5, y * .8, 4); px[x, y] = T[int(clip(2.3 + (k - .5) * 2 - (y - 146) / 90, 0, 4.99))][:3] + (255,)
    P = v.ramp('2a1e3c 3c2c4c 54405e 725a70 9a8088')                                                         # the house: plaster, beams, a door with a lamp over it
    for y in range(0, 172):
        for x in range(268, W): k = 2.7 + (noise(x / 9, y / 6, 3) - .5) * 1.1 - abs(x - 350) / 150; px[x, y] = P[int(clip(k, 0, 4.99))][:3] + (255,)
    [b(x, 0, 8, 172, DARKWOOD[1]) or b(x, 0, 2, 172, DARKWOOD[3]) for x in (266, 440)]; b(266, 22, W - 266, 8, DARKWOOD[1]); b(266, 22, W - 266, 2, DARKWOOD[3]); [b(x, 150, 24, 22, STONE[2 + x // 24 % 2]) or b(x, 150, 24, 1, STONE[4]) for x in range(274, W, 26)]
    b(318, 44, 84, 128, DARKWOOD[0]); b(322, 48, 76, 124, DARKWOOD[2]); [b(322 + i * 19, 48, 18, 124, DARKWOOD[3 if i % 2 else 2]) or b(322 + i * 19, 48, 1, 124, DARKWOOD[5]) for i in range(4)]; [b(322, y, 76, 5, GREY[1]) or b(322, y, 76, 1, GREY[4]) or [o(328 + k * 16, y + 2, 1.6, 1.6, GREY[5]) for k in range(5)] for y in (64, 142)]; o(390, 112, 4, 4, GILT[2]); o(389, 111, 3, 3, GILT[4])
    lantern(300, 58, 10, AMBER, string=8); b(286, 56, 16, 3, DARKWOOD[4]); [b(y0, 172 + i * 8, y1 - y0, 8, STONE[4 - i]) or b(y0, 172 + i * 8, y1 - y0, 1, STONE[6 if i == 0 else 5]) for i, (y0, y1) in enumerate(((290, 430), (278, 442), (266, 454)))]
    valerian(240, 190, False, 'calm', item=None); set_letter(336, 160); [bat(x, y, k) for x, y, k in ((150, 40, 1.2), (196, 70, .8), (56, 92, .9))]; bough(False, 0, 1); return finish([glow(300, 78, 90, 'ffb450', .5)], 90)


def set_letter(x, y): poly([(x - 12, y - 6), (x + 12, y - 8), (x + 13, y + 7), (x - 11, y + 9)], 'f8ecd0'); l([(x - 12, y - 6), (x + 1, y + 2), (x + 12, y - 8)], 'c8a880', 1); wax(x + 1, y + 2, 4)


def bat(x, y, k): [poly([(x, y), (x + s * 8 * k, y - 7 * k), (x + s * 19 * k, y - 3 * k), (x + s * 14 * k, y), (x + s * 11 * k, y + 4 * k), (x + s * 7 * k, y + 1 * k), (x + s * 3 * k, y + 5 * k)], '1a1030') for s in (-1, 1)]; o(x, y, 3 * k, 4 * k, '2a1a44'); [poly([(x + s * 1 * k, y - 3 * k), (x + s * 3 * k, y - 7 * k), (x + s * 3 * k, y - 2 * k)], '2a1a44') for s in (-1, 1)]; [b(round(x + s * 1.4), round(y - 1), 1, 1, 'ff5a5a') for s in (-1, 1)]


def sealCellar():
    kit.begin(W, H); T = v.ramp('140c18 241824 3a2834 54404a 746068'); px = kit.im.load()
    for y in range(H):
        r = y // 15
        for x in range(W): c = (x + r % 2 * 17) // 34; k = 2.4 + (noise(c * 5, r * 3, 4) - .5) * 1.8 - (1.4 if y % 15 == 0 or (x + r % 2 * 17) % 34 == 0 else 0) + (.7 if y % 15 == 1 else 0) - abs(x - 240) / 240 * 1.1; px[x, y] = T[int(clip(k, 0, 4.99))][:3] + (255,)
    for cx in (120, 360):                                     # vaults with the wine of three hundred years
        o(cx, 96, 92, 92, STONE[2]); o(cx, 96, 88, 88, STONE[4]); o(cx, 98, 82, 82, '120a16'); b(cx - 92, 96, 184, 90, STONE[2]); b(cx - 82, 96, 164, 90, '120a16')
        for r in range(3):
            for i in range(3 - (r == 2)): x = cx - 54 + i * 54 + (r == 2) * 27; y = 158 - r * 46; o(x, y, 25, 23, DARKWOOD[1]); o(x - 1, y - 1, 23, 21, DARKWOOD[3]); [b(round(x - 20 + k * 8), round(y - 18 + abs(k - 2.5) * 3), 1, round(36 - abs(k - 2.5) * 6), DARKWOOD[1]) for k in range(6)]; kit.d.ellipse((x - 23, y - 21, x + 21, y + 19), outline='#' + GREY[4]); kit.d.ellipse((x - 16, y - 15, x + 14, y + 13), outline='#' + GREY[2]); o(x, y + 8, 3, 3, GILT[3])
    boards(182, '1a1018 2a1c28 40303a 5a4650 786068 988088'); table(176, 160, 128, 28)
    for i in range(8): x = 188 + i * 15; b(x - 4, 140, 9, 20, '5a0c1c'); b(x - 4, 140, 3, 20, 'c02a40'); b(x + 3, 140, 2, 20, '34060f'); b(x - 1, 130, 4, 11, '5a0c1c'); b(x - 1, 130, 1, 11, 'e06070'); b(x - 2, 128, 6, 3, GILT[4]); b(x - 3, 147, 7, 6, 'f0e4c8'); o(x + .5, 150, 1.6, 1.6, 'c02a40')
    spots = candles(60, 178, 3) + candles(420, 178, 3); valerian(330, 190); return finish(spots + [glow(240, 130, 110, 'ff9a50', .22)], 110)


def sealFile():
    """An archive that has been closed for four hundred years: shelves up into the dark, and one page that is still open."""
    kit.begin(W, H); b(0, 0, W, H, '0e0a1c'); [shelves(x, -16, 92, 210, 30 + i, 26) for i, x in enumerate((-10, 84, 304, 398))]; px = kit.im.load()
    for y in range(H):                                       # a hall that runs away between them
        for x in range(178, 302): u = abs(x - 240) / 62; k = 1.2 + 2.6 * (1 - u) - abs(y - 84) / 60; px[x, y] = v.ramp('0a0818 141230 22204c 3a3a70 6a6c9c a8b0c8')[int(clip(k, 0, 5.99))][:3] + (255,)
    for d in range(5): s = 1 - d * .17; [b(round(240 + e * 62 * s) - (1 if e < 0 else 0), round(84 - 84 * s), 2, round(168 * s), ('3a2a44', '2c2240')[d % 2]) for e in (-1, 1)]
    for y in range(H):
        for x in range(W): px[x, y] = lerp(px[x, y][:3], hx('1c1c48'), .40)[:3] + (255,)
    beam = Image.new('RGBA', (W, H)); ImageDraw.Draw(beam).polygon([(206, 0), (264, 0), (372, H), (104, H)], fill=(170, 210, 240, 34)); ImageDraw.Draw(beam).polygon([(222, 0), (252, 0), (326, H), (146, H)], fill=(200, 230, 250, 34)); kit.im.alpha_composite(beam); on(kit.im)
    boards(188, '10101e 1c1c30 2c2c44 40405a 5a5a74 787890'); sheet(152, 24, 328, 204, 6); b(172, 38, 136, 1, GILT[2]); b(172, 41, 136, 1, GILT[2]); [scribble(174, 58 + k * 12, 130, 80 + k) for k in range(6)]; wax(290, 160, 16, RED, 'wing'); scribble(176, 156, 60, 99, '2a1a3a'); b(174, 164, 76, 1, '6a4a4a'); l([(186, 146), (194, 152), (188, 158), (204, 148), (210, 156), (226, 146)], '2a1a3a', 2); quill(346, 176, 1.0); return finish(candles(84, 196, 3, 34) + candles(402, 196, 3, 34), 120)


def mirrorroom(f=0, reply=False):
    """The glass in the study. Somebody stands in it who does not stand in the room."""
    study((NIGHT), (240, 60, 12)); im = kit.im; b(0, 0, W, 172, '000000') if False else None; damask(150, '140c24 201838 302450 443468 5e4a84'); b(0, 146, W, 26, DARKWOOD[2]); b(0, 146, W, 1, GILT[4]); b(0, 147, W, 2, GILT[2]); shelves(236, 22, 108, 146, 5); shelves(352, 22, 108, 146, 11); drape(0, 54, 0, 176, PLUM, 1, .6, -1); drape(186, 226, 0, 176, PLUM, 2, .6, 1)
    cx, cy, rx, ry = 124, 92, 62, 82
    for k, c in ((9, DARKWOOD[0]), (8, GILT[1]), (7, GILT[3]), (5, GILT[5]), (3, GILT[4]), (1, GILT[2])): o(cx, cy, rx + k, ry + k, c)
    for i in range(20): a = i / 20 * math.tau; x, y = cx + math.cos(a) * (rx + 6), cy + math.sin(a) * (ry + 6); o(x, y, 4, 4, GILT[2]); o(x - .6, y - .8, 3, 3, GILT[4]); i % 5 == 0 and blossom(x, y, 7, (GILT[1], GILT[5]), RED[3])
    pane = Image.new('RGBA', (W, H)); p = on(pane); T = v.ramp('0a1030 101c4a 1a2f68 2c4c8a 4a78ac 84b0cc')
    for y in range(8, 178):
        for x in range(58, 190): k = 2.0 + (noise(x / 22, y / 12, 3 + f) - .5) * 1.6 + 1.6 * math.exp(-((x - cx) / 40) ** 2 - ((y - 92) / 60) ** 2) - (y - 92) / 160; p[x, y] = T[int(clip(k, 0, 5.99))][:3] + (255,)
    actor('corin', cx + (f - 1) * 2, 162, True, 'glad' if reply else (None, 'calm', 'sad')[f], tint=None if reply else ('2c5a9a', (.62, .46, .34)[f])); p = on(pane)
    for k in range(3): x = 84 + k * 26; [p.__setitem__((x + j // 2, 150 - j), lerp(p[x + j // 2, 150 - j][:3], hx('c8e8f8'), .34)[:3] + (255,)) for j in range(120 - k * 26) for _ in (0,) if 58 < x + j // 2 < 190]
    m = Image.new('L', (W, H)); ImageDraw.Draw(m).ellipse((cx - rx, cy - ry, cx + rx, cy + ry), fill=255); im.paste(pane, (0, 0), m); on(im); b(74, 172, 100, 9, DARKWOOD[3]); b(74, 172, 100, 1, DARKWOOD[6]); b(66, 181, 116, 9, DARKWOOD[2]); b(66, 181, 116, 1, DARKWOOD[5]); sheet(92, 164, 150, 178, 4, torn=False); scribble(98, 170, 30 + f * 8, 5); quill(138 + f * 5, 172, .5)
    spots = candles(212, 184, 3, 40) + candles(36, 184, 3, 40); reply and spots.append(glow(124, 92, 110, 'ffe0a0', .30)); return finish(spots, 90)


# ---- four mirrors --------------------------------------------------------------------------------------------------------------------------------------------------------------
def mirror1(f):
    """The lake as a mirror: beside you in the water stands somebody else."""
    lake(11, (400, 44), r=22); im = kit.im; px = im.load(); T = v.ramp('1c0f1c 3a1c28 5c2c34 824838 a86a44 cc9460')
    for y in range(92, 108):
        for x in range(0, 262): k = 3.0 + (noise(x // 22 * 3, 1, 5) - .5) * 1.6 - (2 if x % 22 == 0 else 0) + (1.2 if y < 94 else -.9 if y > 103 else 0); px[x, y] = T[int(clip(k, 0, 5.99))][:3] + (255,)
    [b(x, 104, 7, 30, T_(T[1])) or b(x, 104, 2, 30, T_(T[3])) for x in (18, 120, 232)]; actor('merchant', 128, 95); low = Image.new('RGBA', im.size); on(low); actor('corin', 128 + (f - 1) * 2, 95, False, (None, 'calm', 'sad')[f]); low = on(low) and kit.im.transpose(Image.FLIP_TOP_BOTTOM); r = low.load(); on(im); px = im.load()
    for y in range(108, H):
        for x in range(0, 300):
            s = y + (H - 190) - 0; d = x + round((1.4 + f * .7) * math.sin(y * .55 + f * 2)); sy = H - 1 - (190 - y) if 190 - y >= 0 else -1; sy = H - 96 + (y - 108)
            if 0 <= d < W and 0 <= sy < H and r[d, sy][3]: px[x, y] = lerp(px[x, y][:3], r[d, sy][:3], .74 - (y - 108) / 330)[:3] + (255,)
    lotus([(30, 214, 17), (262, 226, 20), (300, 196, 12), (226, 250, 18)], 4); lantern(26, 40, 8, RED, string=4); b(18, 38, 16, 2, DARKWOOD[3]); b(18, 38, 3, 56, DARKWOOD[2]); bough(True); return finish([glow(26, 54, 60, 'ffb050', .45)])


def T_(c): return '%02x%02x%02x' % c[:3]


def mirror2(f, who='merchant', twin='corin', at=(56, 172)):
    """A shop full of mirrors at closing time. All of them show the shop; one of them does not."""
    kit.begin(W, H); damask(150, '1c0c18 32141f 4a1e28 66302c 8a4a34'); b(0, 146, W, 24, DARKWOOD[2]); b(0, 146, W, 1, GILT[4]); b(0, 147, W, 2, GILT[2]); [b(i * 30 + 3, 152, 24, 14, DARKWOOD[1]) or b(i * 30 + 3, 152, 24, 1, DARKWOOD[4]) for i in range(16)]; boards(170); spots = []
    [(b(x - 1, 0, 2, 26, GILT[2]), lantern(x, 22, 9, R, string=2), spots.append(glow(x, 38, 66, 'ffb050', .36))) for x, R in ((30, RED), (222, AMBER), (330, RED), (446, AMBER))]
    for x, y, a, e in ((264, 62, 22, 30), (312, 96, 18, 24), (366, 54, 26, 34), (420, 100, 24, 30), (268, 124, 16, 20), (368, 126, 18, 22), (458, 52, 16, 24)):
        o(x, y, a + 4, e + 4, GILT[1]); o(x, y, a + 3, e + 3, GILT[4]); o(x, y, a + 1, e + 1, GILT[2]); o(x, y, a, e, '1c2c58'); o(x, y - 2, a - 3, e - 5, '2a4278'); [l([(x - a * .5 + k * 6, y + e * .4), (x + a * .1 + k * 6, y - e * .5)], '6a8ac0' if k == 0 else '40609c', 2 - k) for k in (0, 1)]
    cx, cy, r = 124, 92, 72; [o(cx, cy, r + k, r + k, c) for k, c in ((11, DARKWOOD[0]), (10, RED[1]), (8, RED[3]), (6, GILT[3]), (4, GILT[5]), (2, GILT[2]))]; [blossom(cx + math.cos(i / 8 * math.tau) * (r + 7), cy + math.sin(i / 8 * math.tau) * (r + 7), 7, (GILT[1], GILT[5]), RED[3]) for i in range(8)]
    im = kit.im; pane = Image.new('RGBA', (W, H)); p = on(pane); T = v.ramp('0a1030 101c4a 1a2f68 2c4c8a 4a78ac 84b0cc')
    for y in range(18, 168):
        for x in range(50, 198): k = 2.0 + (noise(x / 22, y / 12, 13 + f) - .5) * 1.6 + 1.4 * math.exp(-((x - cx) / 40) ** 2 - ((y - 92) / 60) ** 2); p[x, y] = T[int(clip(k, 0, 5.99))][:3] + (255,)
    actor(twin, cx + 10 + f * 3, 160, True, (None, 'calm', None)[f], tint=('2c5a9a', (.60, .42, .26)[f])); m = Image.new('L', (W, H)); ImageDraw.Draw(m).ellipse((cx - r, cy - r, cx + r, cy + r), fill=255); im.paste(kit.im, (0, 0), m); on(im); actor(who, *at); table(226, 160, 214, 32, cloth=RED); [set_thing(n, x, 160) for n, x in (('furn_FAIR_01', 252), ('i_Crystal', 290), ('furn_FAIR_08', 408))]; return finish(spots, 90)


def bowl(f, wide=False):
    """A face in a bowl of tea."""
    w, h = (215, 79) if wide else (W, H); kit.begin(W, H); desk(seed=14); im = kit.im; k = 1.0; cx, cy = (240, 96); T = v.ramp('3a1410 64281a 964820 c87430 eca84c ffd888'); spots = []
    o(cx, cy + 66, 176, 34, '140a18'); o(cx, cy + 60, 170, 32, BLUE[2]); o(cx, cy + 57, 166, 29, WHITE[5]); o(cx, cy + 56, 128, 20, WHITE[4])
    for y in range(cy - 6, cy + 64): e = (y - cy) / 64; half = 140 * math.sqrt(max(0, 1 - max(0, e) ** 2.4)); [b(round(cx - half + i), y, 1, 1, hexa(WHITE, 5.6 - i / (2 * half) * 3.2)) for i in range(round(half * 2))]
    for i in range(9): a = (i - 4) * 27; blossom(cx + a, cy + 34 - abs(i - 4) * 2.2, 9 - abs(i - 4) * .8, (BLUE[2], BLUE[4]), GILT[4])
    o(cx, cy, 140, 46, GILT[3]); o(cx, cy, 138, 44, GILT[5]); o(cx, cy, 134, 41, T_(T[0])); px = kit.im.load(); face = Image.new('RGBA', im.size)
    if f: on(face); actor('elder' if f == 2 else 'corin', cx, cy + 62, False, 'calm' if f == 2 else None, **(dict(hat=None) if f == 2 else {})); face = kit.im.copy(); on(im)
    q = face.load()
    for y in range(cy - 40, cy + 40):
        for x in range(cx - 133, cx + 133):
            d = math.hypot((x - cx) / 132, (y - cy) / 39)
            if d > 1: continue
            rip = math.sin(d * 21 - f * 2) * .55 * (d > .3); c = T[int(clip(2.0 + 1.6 * math.exp(-((x - cx) / 60) ** 2 - ((y - cy + 4) / 20) ** 2) + rip + (noise(x / 20, y / 6, 3) - .5) * 1.1 - d, 0, 5.99))][:3]; sx, sy = x + round(1.6 * math.sin(y * .5 + f)), y + 6
            if f and q[sx, sy][3]: c = lerp(c, q[sx, sy][:3], .58)[:3]
            px[x, y] = c + (255,)
    if not f: disc_small(cx + 34, cy - 6, 15)
    for i in range(3): [o(cx - 70 + i * 70 + 7 * math.sin(k * .32 + i), cy - 34 - k * 3.2, 3 + k * .10, 2.6, 'e8d0c0') for k in range(0, 18, 2)] if False else None
    spots = [candle(40, 118, 38), glow(cx, cy, 150, 'ffc070', .14)]; finish(spots, 100)
    if wide: kit.im = kit.im.crop((cx - 215 // 2 * 1 - 60, cy - 52, cx + 215 // 2 + 60 + 1, cy + 72)); im = kit.im; s = 215 / im.width; kit.im = small(im, s).crop((0, 0, 215, 79)) if im.height * s >= 79 else small(im, s)
    return kit.im


def disc_small(x, y, r): o(x, y, r, r * .32, 'fff2c8'); o(x - 2, y - 1, r * .7, r * .2, 'fffce8')


# ---- the third page -----------------------------------------------------------------------------------------------------------------------------------------------------------------
def forest(seed=3):
    """The clearing where the witch works: trunks like pillars, mushrooms that shine."""
    kit.begin(W, H); v.heaven('0a1230 0e1c42 142a54 1c4064 2c5c70 4a8078 7aa884', seed, 176, .5); stars(60, 60, 5); disc(372, 40, 20, 5); im = kit.im; q = random.Random(seed)
    for k, (tone, n, w0) in enumerate((('16304a', 15, 7), ('10223c', 10, 13), ('0b1730', 6, 24))):
        for i in range(n):
            x = (i + q.uniform(.1, .9)) * W / n; w = w0 * q.uniform(.7, 1.3)
            if k == 2 and 90 < x < 390: continue
            poly([(x - w * .9, 184), (x - w * .5, 60), (x - w * .42, 0), (x + w * .42, 0), (x + w * .5, 60), (x + w * .9, 184)], tone); l([(x - w * .7, 184), (x - w * .4, 60), (x - w * .36, 0)], mix(tone, '6ab0a0', .25), max(1, round(w * .14))); [l([(x, 20 + j * 26), (x + s * w * 2.2, 4 + j * 24)], tone, max(2, round(w * .3))) for j in range(3) for s in (-1, 1)]
        for i in range(26 - k * 6): x, y = q.uniform(-10, W + 10), q.uniform(-14, 22 - k * 4); r = q.uniform(14, 30); o(x, y, r, r * .7, tone); o(x - 3, y - 3, r * .7, r * .4, mix(tone, '3a8a78', .22))
    px = on(im); T = v.ramp('0c1c2c 14302f 1e4a3c 2e6a4a 4c8c56 84b468')
    for y in range(158, H):
        for x in range(W):
            e = 172 - 8 * math.sin(x / W * math.pi) + (noise(x / 4, 1, 3) - .5) * 6
            if y > e: k = noise(x * .5, y * .8, 4); px[x, y] = T[int(clip(3.3 - math.hypot((x - 200) / 190, (y - 184) / 60) * 1.7 + (k - .5) * 1.9 + (.9 if y - e < 2 else 0), 0, 5.99))][:3] + (255,)
    for x, g, r, c in ((38, 190, 17, ('2a8a9a', '6ae0d8', 'd8fff4')), (62, 198, 10, ('2a8a9a', '6ae0d8', 'd8fff4')), (430, 188, 20, ('7a3ab0', 'c87af0', 'f4d8ff')), (456, 200, 12, ('7a3ab0', 'c87af0', 'f4d8ff')), (404, 200, 8, ('2a8a9a', '6ae0d8', 'd8fff4')), (90, 204, 7, ('7a3ab0', 'c87af0', 'f4d8ff'))): shroom(x, g, r, c)
    return im


def shroom(x, g, r, c): b(round(x - r * .22), round(g - r * 1.5), max(2, round(r * .44)), round(r * 1.5), 'c8d8c8'); b(round(x - r * .22), round(g - r * 1.5), max(1, round(r * .16)), round(r * 1.5), 'f8fff0'); [b(round(x - math.sqrt(max(0, 1 - (j / r) ** 2)) * r), round(g - r * 1.4 - j), max(1, round(2 * r * math.sqrt(max(0, 1 - (j / r) ** 2)))), 1, c[0] if j < r * .16 else c[1] if j < r * .72 else c[2]) for j in range(int(r))]; [o(x + a * r, g - r * 1.4 - e * r, r * .13, r * .10, c[2]) for a, e in ((-.5, .4), (.1, .62), (.5, .3), (-.1, .26))]; SPARE.append(glow(x, g - r * 1.7, r * 3.2, c[1], .34))


SPARE = []


def cauldron(x, g, a='6ad06a', e='d0ffb0', d='2a7a3a'):
    q = random.Random(4); [poly([(x - 34 + k * 11, g + 4), (x - 28 + k * 11, g - 16 - k * 5 % 9), (x - 22 + k * 11, g + 4)], c) for c, m in (('d8502c', 0),) for k in range(6)]; [poly([(x - 30 + k * 11, g + 4), (x - 26 + k * 11, g - 9 - k * 3 % 5), (x - 22 + k * 11, g + 4)], 'ffc04c') for k in range(6)]; [l([(x - 36 + k * 14, g + 5), (x - 14 + k * 14, g)], DARKWOOD[2 + k % 2], 5) for k in range(4)]
    o(x, g - 26, 44, 30, '0c0c1a'); o(x, g - 27, 42, 28, '232438'); o(x - 8, g - 32, 28, 17, '343850'); o(x - 18, g - 36, 9, 7, '5a607c'); o(x, g - 50, 44, 11, '141626'); o(x, g - 51, 42, 9.6, '4a4f6a'); o(x, g - 50, 38, 7.8, d); o(x - 3, g - 51, 32, 5.6, a); [o(x - 26 + k * 9, g - 52 - (k * 7) % 5, 2.4 + k % 3, 2 + k % 3 * .8, e if k % 2 else a) for k in range(7)]; [b(x + s * 42 - 3, g - 44, 6, 12, '4a4f6a') for s in (-1, 1)]
    for k in range(26): t = k / 26; r = 3 + t * 9; o(x + 13 * math.sin(t * 5 + 1) + (k % 2) * 6 * t, g - 58 - t * 88, r * .8, r * .6, mix(mix(a, 'ffffff', .3), '2c5c70', .25 + t * .55))
    [star4(x - 40 + k * 17, g - 70 - (k * 29) % 60, e) for k in range(6)]; SPARE.append(glow(x, g - 50, 86, a, .40)); SPARE.append(glow(x, g, 60, 'ff9040', .36))


def star4(x, y, c): b(x, y - 2, 1, 5, c); b(x - 2, y, 5, 1, c); b(x, y, 1, 1, 'ffffff')


def flask(x, g, c): o(x, g - 6, 6, 6, mix(c, '000010', .4)); o(x - .6, g - 6.4, 5, 5, c); o(x - 2, g - 8, 1.4, 1.4, 'ffffff'); b(x - 2, g - 16, 4, 6, mix(c, 'ffffff', .4)); b(x - 2, g - 18, 4, 2, 'b07a4a')


def moonflower(x, y, r=17):
    l([(x, y), (x + 3, y + 22), (x - 1, y + 42)], LEAF[3], 2); poly([(x + 2, y + 24), (x + 14, y + 18), (x + 18, y + 24), (x + 8, y + 28)], LEAF[4])
    for k in range(10): a = k / 10 * math.tau; o(x + math.cos(a) * r * .62, y + math.sin(a) * r * .62, r * .40, r * .40, '8a6ad8')
    for k in range(10): a = (k + .5) / 10 * math.tau; o(x + math.cos(a) * r * .46, y + math.sin(a) * r * .46, r * .36, r * .36, 'c8b0ff' if k % 2 else 'e4d8ff')
    o(x, y, r * .36, r * .36, 'fff2c8'); o(x - 1, y - 1, r * .2, r * .2, 'ffffff')


def thirdPot():
    SPARE.clear(); forest(); cauldron(170, 186); actor('isolde', 292, 186, True); x = 96; b(x - 24, 160, 48, 5, DARKWOOD[4]); b(x - 24, 160, 48, 1, DARKWOOD[6]); [b(x + s * 20 - 2, 165, 4, 22, DARKWOOD[2]) for s in (-1, 1)]; [flask(x - 16 + k * 11, 160, c) for k, c in enumerate(('58b8e8', 'e87ab8', 'f8c040', '8ad870'))]; crow(376, 126); return finish(list(SPARE), 90)


def crow(x, y): l([(x - 26, y + 14), (x + 30, y + 10)], '0b1730', 5); o(x, y, 11, 8, '10101c'); o(x - 8, y - 8, 6.4, 6, '1a1a2a'); poly([(x - 13, y - 9), (x - 21, y - 6), (x - 13, y - 5)], 'e8b040'); poly([(x + 6, y - 3), (x + 26, y + 9), (x + 9, y + 7)], '10101c'); l([(x - 5, y - 3), (x + 10, y + 3)], '3a3c58', 2); b(x - 11, y - 10, 2, 2, 'ffe08a'); [b(x - 3 + i * 5, y + 7, 1, 5, 'e8b040') for i in range(2)]


def thirdCuff():
    """What a crying man wrote on his sleeve: half a name."""
    desk(seed=22); spots = [candle(420, 118, 38)]; px = kit.im.load(); R = v.ramp('142448 1e3a6c 2c5490 4274b0 6a9ccc 9cc4e0')
    for y in range(20, 236):                                 # the cuff
        for x in range(96, 352):
            e = min(x - 96, 351 - x, y - 20, 235 - y)
            if e < 3 and (x < 100 or x > 347) and (y < 24 or y > 231): continue
            k = 3.0 + math.sin(x * .11 + y * .02) * .9 + ((x + y) % 2) * .35 + (noise(x / 18, y / 12, 3) - .5) * 1.0 - y / 300; k = 4.6 if e in (6, 7) and (x + y) % 6 < 3 else .6 if e < 1 else k; px[x, y] = R[int(clip(k, 0, 5.99))][:3] + (255,)
    [o(326, 70 + i * 60, 8, 8, GILT[1]) or o(325, 69 + i * 60, 7, 7, GILT[4]) or o(323, 67 + i * 60, 2.6, 2.4, GILT[5]) for i in range(3)]; ink_ = '0c0a20'
    brush = lambda pts: [o(x, y, 2.2 + 1.8 * math.sin(i / len(pts) * math.pi), 2.0 + 1.6 * math.sin(i / len(pts) * math.pi), ink_) for i, (x, y) in enumerate(pts)]
    brush([(150 + 24 * math.cos(a / 20), 94 - 30 * math.sin(a / 20)) for a in range(14, 112)]); brush([(204 + 17 * math.cos(a / 20), 104 - 18 * math.sin(a / 20)) for a in range(0, 127)]); brush([(238, 86 + k) for k in range(38)]); brush([(238 + k, 98 - 9 * math.sin(k / 24 * math.pi * .8)) for k in range(24)])
    [b(x, 150 + round(4 * noise(x / 7, k, 3)) + k, 2, 1, mix(ink_, '2c5490', .25 + k * .10)) for k in range(7) for x in range(132, 280, 2) if noise(x / 9, k, 8) > .30 + k * .04]; [o(x, y, r, r * 1.3, '1e3a6c') or o(x - 1, y - 1, r * .4, r * .4, '9cc4e0') for x, y, r in ((240, 96, 9), (266, 124, 6), (170, 140, 5))]; quill(64, 190, 1.0); return finish(spots)


def thirdCity():
    """Aurethia: the lamps are still lit under the lake."""
    kit.begin(W, H); v.heaven('8ad8d0 5cb4c0 3a8cac 2a6c98 1f5080 183c6a 122c54 0d2042', 5, H, .5); im = kit.im
    for k, (y, z, seed, a) in enumerate(((128, .34, 3, .62), (158, .50, 5, .40), (190, .66, 8, .20))):
        row = Image.new('RGBA', (W, H)); T = cut('HollowTown'); q = random.Random(seed); names = ['h_pagoda', 'h_home1', 'h_mansion', 'h_records', 'h_theatre', 'h_home3', 'h_lian', 'h_gu', 'h_paifang', 'h_bao']; q.shuffle(names); x = -20
        for n in names * 3:
            if n not in T: continue
            w = T[n][0].width * z; lay(row, T[n], x + w / 2, y + q.uniform(-4, 4), z, q.random() < .5); x += w * .96
            if x > W: break
        r = row.load()
        for j in range(H):
            for i in range(W):
                c = r[i, j]
                if c[3]: hot = c[0] > 215 and c[1] > 140 and c[0] - c[2] > 70; r[i, j] = (lerp(c[:3], hx('ffe08a'), .25) if hot else lerp(tuple(int(m * f) for m, f in zip(c[:3], (.34, .72, .88))), hx('2a6c98'), a))[:3] + (255,)
        im.alpha_composite(row); on(im); px = im.load()
        for j in range(y - 6, H):
            for i in range(W):
                e = y + 3 * math.sin(i * .03 + k) + (noise(i / 9, 2, k) - .5) * 6
                if j > e: t = noise(i / 9, j / 4, 4 + k); px[i, j] = v.ramp('0d2446 123458 1c4c6c 2c6a80 4a9094')[int(clip(2.2 + (t - .5) * 2.2 - k * .5 + (1 if j - e < 2 else 0), 0, 4.99))][:3] + (255,)
    beams = Image.new('RGBA', (W, H)); d = ImageDraw.Draw(beams); [d.polygon([(x, 0), (x + w, 0), (x + w + 60 + w, H), (x + 40 - w * .4, H)], fill=(200, 250, 240, a)) for x, w, a in ((40, 26, 26), (130, 40, 30), (230, 22, 24), (300, 46, 30), (400, 24, 24))]; im.alpha_composite(beams); on(im)
    C = cut('LongBlueCatch'); [lay(im, C[n], x, y, 1, f) for n, x, y, f in (('i_sea_manta', 92, 70, 0), ('i_sea_oarfish', 340, 62, 1), ('i_sea_jelly', 420, 100, 0), ('i_sea_jelly', 44, 120, 0), ('i_sea_seahorse', 268, 96, 1), ('i_sea_betta', 180, 116, 0)) if n in C]; on(im)
    for i in range(16):                                       # weed in front
        x = (i * 31 + 7) % W
        if 120 < x < 360: continue
        h = 40 + i * 13 % 50; l([(x + 5 * math.sin(k * .5 + i), 226 - k * h / 12) for k in range(13)], ('0c3040', '14484c', '1e6458')[i % 3], 3)
    return finish([glow(x, y, 46, 'ffd880', .26) for x, y in ((120, 120), (240, 110), (356, 124), (200, 160), (300, 166))], 110)


def thirdLetter():
    desk(seed=3); spots = [candle(430, 120, 40)]; poly([(70, 30), (330, 16), (344, 190), (84, 206)], '140a18'); poly([(66, 24), (326, 10), (340, 184), (80, 200)], 'c8a070'); poly([(70, 28), (322, 14), (335, 180), (84, 195)], 'e0be8c'); poly([(66, 24), (326, 10), (212, 104)], 'd4ac78'); l([(66, 24), (212, 104), (326, 10)], 'a07c50', 2)
    sheet(128, 34, 352, 214, 9); scribble(150, 54, 80, 11, '3a2a4a'); [scribble(150, 76 + k * 14, 180 - (k % 3) * 22, 20 + k, '4a3a56') for k in range(6)]; [o(x, y, 7, 8, 'd8bc94') for x, y in ((250, 118), (292, 146))]; wax(320, 192, 13); poly([(76, 170), (142, 164), (147, 206), (80, 212)], 'f4e4c0'); kit.d.rectangle((84, 176, 138, 202), outline='#a83a30'); set_thing('i_Nightbell', 112, 201, 1); [kit.d.arc((116 + k * 6, 158 + k * 3, 176 + k * 6, 208 + k * 3), 150, 330, fill='#4a3a6a', width=2) for k in range(3)]; return finish(spots)


def bell(half=False):
    """The kitten's bell, large, before the night."""
    camp(); im = kit.im
    for y in range(H):
        px = im.load()
        for x in range(W): d = clip(math.hypot((x - 240) / 190, (y - 100) / 120), 0, 1); px[x, y] = lerp(px[x, y][:3], hx('140c34'), .28 + .5 * d)[:3] + (255,)
    cx, cy, r = 240, 104, 66; on(im)
    for s in (-1, 1): poly([(cx, 34), (cx + s * 58, 12), (cx + s * 66, 40), (cx + s * 54, 58), (cx + s * 10, 46)], RED[1]); poly([(cx, 35), (cx + s * 56, 15), (cx + s * 62, 39), (cx + s * 52, 54), (cx + s * 10, 44)], RED[3]); poly([(cx + s * 4, 36), (cx + s * 50, 20), (cx + s * 40, 32)], RED[5])
    o(cx, 40, 12, 11, RED[1]); o(cx, 39, 10, 9, RED[4]); px = im.load(); T = v.ramp('4a2410 7a4416 b0721f dca032 f8cc58 fff0a8 fffdf0')
    for y in range(cy - r - 2, cy + r + 3):
        for x in range(cx - r - 2, cx + r + 3):
            d = math.hypot(x - cx, y - cy)
            if d > r or half and x > cx + 7 * math.sin(y * .5) + (3 if y % 14 < 7 else -4): continue
            k = 4.2 - 3.4 * math.hypot((x - cx + 22) / r, (y - cy + 24) / r) ** 1.25 + (noise(x / 14, y / 10, 3) - .5) * .8; k = .4 if d > r - 2 else k; k = 5.4 if abs(y - cy - 4) < 2 else 1.2 if abs(y - cy - 8) < 2 else k; px[x, y] = T[int(clip(k, 0, 6.99))][:3] + (255,)
    if not half: o(cx, cy + 34, 13, 13, '2a1410'); b(cx - 4, cy + 34, 8, 32, '2a1410'); o(cx, cy + 36, 8, 8, GILT[2]); o(cx - 1, cy + 35, 6, 6, GILT[4])
    else: b(cx - 4, cy + 44, 8, 22, '2a1410')
    o(cx - 28, cy - 32, 11, 8, 'fffdf0'); [star4(cx + a, cy + e, 'fff6cc') for a, e in ((-84, -30), (84, -10), (-70, 40), (74, 46), (40, -70))]; return finish([glow(cx, cy, 170, 'ffd070', .34)], 90)


def trail():
    """Five lanterns between the trees, and a door of stone that hums."""
    SPARE.clear(); forest(8); o(240, 118, 26, 32, STONE[1]); o(240, 118, 24, 30, STONE[4]); b(214, 118, 52, 56, STONE[1]); b(216, 118, 48, 56, STONE[3]); o(240, 120, 17, 23, '0a0a1c'); b(223, 120, 35, 54, '0a0a1c'); o(240, 134, 10, 12, '1c3a58'); o(240, 136, 6, 8, '3a7088'); [b(216 + s * 41, 120 + k * 9, 7, 1, STONE[1]) for s in (0, 1) for k in range(6)]; o(240, 94, 4, 4, 'ffc040'); o(240, 94, 2, 2, 'fff6cc')
    for x, y, r in ((170, 90, 8), (194, 104, 7), (286, 104, 7), (310, 90, 8), (240, 62, 6)): l([(x, 0), (x, y)], '0b1730', 1); lantern(x, y, r, AMBER, string=2); SPARE.append(glow(x, y + 14, r * 6, 'ffb050', .5))
    return finish(list(SPARE), 0).crop((154, 66, 327, 146))


# ---- what six neighbours saw ------------------------------------------------------------------------------------------------------------------------------------------------------------
def memory(i):
    if i == 0:                                                 # a case of small brass weights
        desk(seed=31); spots = [candle(424, 118)]; b(130, 60, 240, 130, DARKWOOD[1]); b(134, 64, 232, 122, DARKWOOD[3]); b(134, 64, 232, 2, DARKWOOD[6]); b(144, 74, 212, 104, RED[1]); [b(144, y, 212, 1, RED[2]) for y in range(76, 178, 3)]; b(130, 20, 240, 42, DARKWOOD[2]); b(136, 26, 228, 32, RED[2]); [blossom(160 + k * 45, 42, 10, (GILT[2], GILT[5]), RED[4]) for k in range(5)]; b(130, 60, 240, 3, GILT[3])
        for k, (x, r) in enumerate(((172, 20), (222, 17), (266, 14), (304, 11), (334, 8))): y = 128; o(x, y + 14, r + 2, r * .5 + 1, RED[0]); b(round(x - r), round(y - r * .6), round(r * 2), round(r * 1.2 + 6), GILT[2]); b(round(x - r), round(y - r * .6), round(r * .7), round(r * 1.2 + 6), GILT[4]); o(x, y + r * .6 + 6, r, r * .4, GILT[2]); o(x, y - r * .6, r, r * .4, GILT[5]); o(x, y - r * .6 - 5, r * .34, r * .34, GILT[3]); o(x - 1, y - r * .6 - 6, r * .2, r * .2, GILT[5])
        return finish(spots)
    if i == 1:                                                 # raw at the first bell, burning at the second
        study((NIGHT), (240, 60, 14)); damask(150, '2a1418 4a2420 6e3a2a 985a38 c08850'); b(0, 146, W, 26, DARKWOOD[2]); window(240, 20, 70, 80, NIGHT, (252, 46, 12)); b(150, 104, 180, 82, STONE[2]); [b(150 + (r % 2) * 9 + c * 18, 104 + r * 11, 17, 10, ('9c4a38', '843a30', 'b05a42')[(c + r * 2) % 3]) for r in range(8) for c in range(10) if 150 + (r % 2) * 9 + c * 18 < 322]; o(240, 152, 48, 34, '1a0a10'); b(192, 152, 96, 34, '1a0a10'); o(240, 168, 40, 22, 'c8481c'); o(240, 172, 32, 16, 'f6a03c'); o(240, 176, 22, 10, 'ffe08a')
        b(214, 146, 52, 16, 'f4dcb0'); b(214, 146, 52, 4, 'ffb0b8'); [o(218 + k * 9, 146, 4, 3, 'c8587e') for k in range(6)]; b(214, 158, 52, 4, '4a2010'); [o(200 + k * 9 + 8 * math.sin(k + j), 126 - j * 13, 7 + j, 6 + j * .6, mix('5a4a5a', '2a2030', j / 8)) for k in range(6) for j in range(6)]; shelves(24, 40, 100, 106, 41); shelves(356, 40, 100, 106, 45); return finish(candles(70, 178) + candles(410, 178) + [glow(240, 164, 120, 'ff9040', .42)], 90)
    if i == 2:                                                 # two men on the bank, one shadow
        lake(13, (330, 54)); px = kit.im.load(); [px.__setitem__((x, y), v.ramp('10203a 183444 22504a 326c4e 4c8a54')[int(clip(2.4 + (noise(x * .5, y * .8, 4) - .5) * 2.2, 0, 4.99))][:3] + (255,)) for y in range(158, H) for x in range(W) if y > 166 + 6 * math.sin(x * .02)]; poly([(262, 188), (292, 186), (180, 262), (120, 262)], '0c1428'); actor('elder', 206, 188, False, None, ('1c1c4c', .22)); actor('corin', 288, 188, True, None, ('1c1c4c', .30)); bough(False); return finish([])
    if i == 3:                                                 # the sunrise was white
        lake(15, (240, 84), '6a7aa8 8a9cc0 a8bcd4 c4d4e2 dce6ee eef4f8 fafcfc ffffff', r=30); spots = jetty(); px = kit.im.load(); [px.__setitem__((x, y), lerp(px[x, y][:3], (255, 255, 255), .42 * max(0, 1 - math.hypot((x - 240) / 260, (y - 90) / 120)))[:3] + (255,)) for y in range(H) for x in range(W)]; bough(False); return finish([glow(240, 84, 200, 'ffffff', .5)], 0)
    if i == 4:                                                 # every fish turned towards the old road
        lake(17, (240, 40), sea='0a2038 103450 1a5070 2c7490 4aa0ac 8cd0c8', r=20); C = cut('LongBlueCatch'); q = random.Random(3); im = kit.im; names = ['i_sea_betta', 'i_sea_sardine', 'i_sea_sailfish', 'i_sea_dragon', 'i_sea_angler', 'i_sea_oarfish']
        for k in range(22): x, y = 30 + (k * 83) % 430, 134 + (k * 29) % 56; a = C[names[k % 6]]; f = Image.new('RGBA', im.size); lay(f, a, x, y, 1, 1); g = f.load(); m = on(im); [m.__setitem__((u, w), lerp(m[u, w][:3], g[u, w][:3], .50)[:3] + (255,)) for u in range(max(0, x - 30), min(W, x + 30)) for w in range(y - 30, min(H, y + 6)) if g[u, w][3]]
        for x in (60, 398): b(x - 18, 166, 36, 26, DARKWOOD[3]); [b(x - 18 + j * 6, 166, 1, 26, DARKWOOD[1]) for j in range(6)]; b(x - 18, 172, 36, 2, GREY[4]); o(x, 166, 18, 5, '2c7490'); lay(im, C['i_sea_betta'], x, 172, 1, 1); on(im)
        bough(False); return finish([])
    kit.begin(W, H); street = street_view(); return finish([], 60)       # the lamps were lent


def street_view(tile=False):
    """The market street without its stalls: rows of lanterns, each with a name tag."""
    import night_market as n
    n.street(); im = n.parts['m_street'][0].convert('RGBA').crop((80, 26, 560, 296)); on(im)
    for i in range(9): x = 24 + i * 54; y = 58 + 20 * math.sin((i + .5) / 9 * math.pi); lantern(x, y, 13, (RED, AMBER)[i % 2], string=6); b(x - 5, y + 40, 11, 14, 'f8ecd0'); b(x - 5, y + 40, 11, 1, 'ffffff'); b(x - 3, y + 45, 7, 1, '5a4a5a'); b(x - 3, y + 48, 5, 1, '5a4a5a'); b(x, y + 34, 1, 7, 'a83a30')
    shine(im, [glow(24 + i * 54, 76 + 20 * math.sin((i + .5) / 9 * math.pi), 44, 'ffb050', .4) for i in range(9)]); return on(im)


def market():
    import night_market as n
    n.street(); im = n.parts['m_street'][0].copy(); [im.alpha_composite(n.parts[f'm_stall{w}-0'][0], (x - 75, 252 - 170)) for w, x in ((0, 150), (2, 272), (3, 394), (6, 516)) if (n.stall(w) or True)]; on(im.crop((80, 60, 560, 330))); return finish([], 40)


def weigh():
    import night_market as n
    n.street(); im = n.parts['m_street'][0].copy(); n.scales(); im.alpha_composite(n.parts['m_scales'][0], (320 - 75, 252 - 170)); on(im.crop((80, 60, 560, 330))); return finish([glow(240, 120, 150, 'ffd080', .16)], 90)


# ---- hearts --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
def heart(i):
    """Twelve evenings in Plumhollow: hearts.py."""
    import hearts
    return hearts.scene(i)


def airs():
    """Small things that float through the picture."""
    out = {}
    for n, rows in {'petal0': ('.pp.', 'pPPp', '.pP.'), 'petal1': ('pp.', '.PP', '..p'), 'glow0': ('.g.', 'gGg', '.g.'), 'glow1': ('G',), 'bubble0': ('.bb.', 'b..b', 'b.Bb', '.bb.'), 'bubble1': ('.b.', 'b.b', '.b.'), 'dust0': ('d',), 'dust1': ('.d.', 'dDd', '.d.')}.items():
        im = Image.new('RGBA', (len(rows[0]), len(rows))); [im.putpixel((x, y), {'p': (232, 112, 150, 255), 'P': (255, 196, 210, 255), 'g': (255, 224, 120, 130), 'G': (255, 246, 190, 255), 'b': (190, 240, 240, 200), 'B': (255, 255, 255, 255), 'd': (255, 236, 190, 90), 'D': (255, 246, 210, 170)}[c]) for y, r in enumerate(rows) for x, c in enumerate(r) if c != '.']; out['air_' + n] = im
    return out


def crown():
    """What comes up in the wet paper: a crown of gold and pearls."""
    kit.begin(72, 60); im = kit.im; tips = ((7, 18), (21, 10), (36, 5), (51, 10), (65, 18)); dips = (15, 29, 43, 57)
    for i, (x, y) in enumerate(tips):                         # five points, the light from the left
        a, z = (9, *dips)[i] - 1, (*dips, 63)[i] + 1; poly([(a, 45), (a, 34), (x, y), (z, 34), (z, 45)], GILT[3]); poly([(a + 1, 45), (a + 1, 35), (x, y + 2), (x, 45)], GILT[4]); poly([(a + 2, 45), (a + 2, 37), (x - 1, y + 7), (x - 2, 45)], GILT[5]); poly([(z - 3, 45), (z - 3, 36), (z - 1, 35), (z - 1, 45)], GILT[2])
        o(x + (i - 2) * -.6, 34, 2.4, 3.2, GILT[1]); o(x + (i - 2) * -.6, 34, 1.6, 2.4, ('3aa8b8', 'd8486c')[i % 2]); b(round(x + (i - 2) * -.6) - 1, 32, 1, 1, 'ffffff')
    b(8, 43, 56, 10, GILT[3]); b(8, 43, 56, 2, 'fff0b0'); b(8, 45, 56, 1, GILT[1]); b(8, 51, 56, 2, GILT[2])
    for i, x in enumerate(range(12, 64, 8)): o(x, 48, 2.4, 2.2, 'dceaf0'); b(x - 1, 46, 2, 1, 'ffffff')
    for x, y in tips: o(x, y - 1, 3.4, 3.4, 'cfe0ec'); o(x - .7, y - 1.7, 2.2, 2.2, 'ffffff'); b(round(x) + 1, y, 1, 1, 'e8b0c8')
    out = Image.new('RGBA', im.size); q, p = im.load(), out.load(); w, e = im.size
    for y in range(e):
        for x in range(w): p[x, y] = q[x, y] if q[x, y][3] else (32, 84, 116, 255) if any(0 <= x + u < w and 0 <= y + v_ < e and q[x + u, y + v_][3] for u, v_ in ((1, 0), (-1, 0), (0, 1), (0, -1))) else (0, 0, 0, 0)
    return out


TOWNS = ('niko', 'puri', 'marisa', 'marin', 'namisa', 'ayumi', 'astra', 'rawin', 'set', 'mawinie'); HOLLOW = ('bao', 'hua', 'dou', 'yushan', 'lian', 'gu', 'cha', 'jun')


def people():
    """Those who may stand on a stage, 96 x 120 with the feet at line 114; and the heads of the six who were witnesses, each in a small window."""
    out = {}
    for name, key in [(n, n) for n in TOWNS + ('merchant',)] + [(n, f'plum{i}') for i, n in enumerate(HOLLOW)]: out['who_' + key] = grand.person(name)[0]
    out['crown'] = crown()
    for n in ('niko', 'namisa', 'astra', 'rawin', 'set', 'marisa'):
        im = Image.new('RGBA', (84, 56)); px = on(im); T = v.ramp('141a48 1e2c68 2c4488 3c5ea4 5a82bc')
        for y in range(56):
            for x in range(84): d = min(x, 83 - x, y, 55 - y); c = min(x, 83 - x) + min(y, 55 - y); px[x, y] = (0, 0, 0, 0) if c < 3 else (hx('160a1c') if d < 1 or c < 4 else hx(GILT[5 if y < 28 else 4]) if d < 2 or c < 5 else hx(GILT[2]) if d < 3 else T[int(clip(3.8 - math.hypot((x - 42) / 26, (y - 30) / 20) * 1.8 + (noise(x / 9, y / 5, 3) - .5) * .8, 0, 4.99))][:3])[:3] + (255,)
        for x, y in ((12, 12), (70, 14), (62, 9), (19, 22)): b(x, y, 1, 1, 'fff0c0')
        p = out['who_' + n]; top = p.getbbox()[1]; y0 = max(top - 1, 88 - 50) if top > 30 else min(88 - 50, max(top, 34)); head = p.crop((4, y0, 82, y0 + 50)); im.alpha_composite(head, (3, 3)); out['bust_' + n] = im
    return out


ALL = {**{f'lastLake{i}': (lastLake, i) for i in range(4)}, **{f'lastClerk{i}': (lastClerk, i) for i in (1, 2, 3)}, **{f'lastVow{i}': (lastVow, i) for i in (4, 7, 3)}, **{f'lastEnd{i}': (lastEnd, i) for i in (1, 2, 3)}, **{f'lastFace{i}': (lastFace, i) for i in range(4)}, **{f'lesson{i}': (lesson, i) for i in range(1, 7)},
       **{f'memory{i}': (memory, i) for i in range(6)}, **{f'heartScene{i}': (heart, i) for i in range(12)}, **{f'mirror1_{f}': (mirror1, f) for f in range(3)}, **{f'mirror2_{f}': (mirror2, f) for f in range(3)}, **{f'mirror3_{f}': (bowl, f) for f in range(3)}, **{f'mirror5_{f}': (bowl, f, True) for f in range(3)}, 'sealMirror': (mirrorroom, 0), 'mirror4_1': (mirrorroom, 1), 'mirror4_2': (mirrorroom, 2), 'sealReply': (mirrorroom, 2, True),
       **{n: (globals()[n],) for n in ('lastInk', 'lastCurtain', 'lastDawn', 'lastSlip', 'lastMask', 'lastIn', 'lastOut', 'cart', 'sealDoor', 'sealCellar', 'sealFile', 'thirdPot', 'thirdCuff', 'thirdCity', 'thirdLetter', 'trail', 'market', 'weigh')}, 'thirdBell': (bell,), 'thirdHalf': (bell, True), 'lastCrown': (lastSlip, True), 'collector': (mirror2, 1, 'ape', 'ape')}


def paint(name):
    if name.startswith('mirror5'): name_, a = name, ALL[name]
    SPARE.clear(); f, *a = ALL[name]
    try: im = f(*a)
    except Exception as e: import traceback; return name, None, traceback.format_exc()[-700:]
    im = (im if isinstance(im, Image.Image) else kit.im).convert('RGB'); return name, im, ''


def everything(names):
    with ProcessPoolExecutor(6) as pool: yield from pool.map(paint, names)


if __name__ == '__main__':
    mode = sys.argv[1]; names = sys.argv[3:] if mode == 'sheet' else sys.argv[2:]; names = [n for n in ALL if not names or any(n.startswith(k) for k in names)]; got = list(everything(names)); [print(n, e) for n, im, e in got if e]; got = [(n, im) for n, im, e in got if im]
    if mode == 'pack':
        os.makedirs(OUT, exist_ok=True); [im.save(f'{OUT}/{n}.png', optimize=True) for n, im in got]; [im.save(f'{OUT}/{n}.png') for n, im in {**airs(), **people()}.items()]; print(len(got), 'scenes', sum(os.path.getsize(f'{OUT}/{n}.png') for n, _ in got) // 1024, 'KB')
    else:
        c = 3; s = Image.new('RGB', (W * c, (H + 12) * -(-len(got) // c)), (20, 20, 30)); d = ImageDraw.Draw(s); [(s.paste(im, (i % c * W, i // c * (H + 12))), d.text((i % c * W + 3, i // c * (H + 12) + H), n)) for i, (n, im) in enumerate(got)]; s.save(sys.argv[2]); print(len(got))
