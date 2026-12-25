"""The stage on which a hero answers a boss's heart (UI/Story/SummonScene): a glade by night with old stones, and in white, to be coloured by the
game: the circle on the ground, the pillar of light and the rays, each a loop of a few pictures. And the heart itself, large. Run after pack.py:
    python3 summon.py [back front circle rays pillar heart star]"""
import math, random, sys
from multiprocessing import Pool
from PIL import Image
import kit
from forge import Fine, Light, folds, hide
from lairs import W, H, dusk, moon, mushroom, soil, stars
from story import begin, bough, keep, v
from vista import clip, hx

CX, CY, RX, RY = 240, 206, 152, 33                                      # the circle on the ground, seen from the front
TURNS = 6                                                               # pictures until the next sign is where the last one was
SIGNS = 12


def back():
    """Moon, misty woods in three depths, seven standing stones round the clearing."""
    begin(W, H, 21); v.heaven('0a0c26 12143a 1e1c52 302a6c 4a3c8a 6c56a4 9478bc', 31, 190); stars(150, 120, 8); moon(240, 62, 34, 'f4ecff', 'c8b0f8', 'c8b8e8', 5, 2.3)
    v.wisps(9, '6a5ab0 5a4aa0 4a3c8c', 41, 30, 120, (60, 170))
    dice = random.Random(3); px = kit.im.load()
    for depth, (top, tones, step, wide) in enumerate(((66, '4a4488 3c3878', 17, 5), (40, '2c2a62 24224f', 27, 8), (6, '181838 10102a', 58, 14))):          # trunks, the near ones darker
        for x in range(-10, W + 20, step):
            x += dice.randint(-step // 3, step // 3); mid = abs(x - 240)
            if mid < (34, 82, 150)[depth]: continue
            t = tones.split(); w = wide * dice.uniform(.7, 1.3); lean = dice.uniform(-.05, .05)
            for y in range(top - dice.randint(0, 30), 196):
                if y < 0: continue
                q = w * (1 + max(0, (y - 176) / 20) ** 2 * .8) * (.72 + .28 * y / 196); c = x + lean * (196 - y) + math.sin(y * .05 + x) * 1.2
                for i in range(round(c - q / 2), round(c + q / 2) + 1):
                    if 0 <= i < W: px[i, y] = hx(t[0] if (i - c) * (1 if x < 240 else -1) > q * .12 else t[1]) + (255,)
        mist = ((150, 196, '8a78c8', .40), (164, 200, '6a5cb0', .34), (178, 204, '4c4690', .30))[depth]; m = hx(mist[2])
        for y in range(mist[0], mist[1]):
            for x in range(W):
                k = mist[3] * (y - mist[0]) / (mist[1] - mist[0]); k = round(k * 6 + (((x & 1) * 2 + (y & 1) * 3) % 4) / 4 - .5) / 6
                if k > 0: p = px[x, y]; px[x, y] = tuple(round(a + (e - a) * k) for a, e in zip(p, m)) + (255,)
    soil(lambda x: 186 + 3 * math.sin(x * .02) + 2 * math.sin(x * .071), '0c1230 141e42 1e3054 2c4668 446484 6a8ca0', 9, lambda x, y: .42 * max(0, 1 - math.hypot((x - 240) / 230, (y - 212) / 60)))
    random.seed(4); stone = '12142c 20244a 343c68 505c88 7884a8 a8b4c8'
    for x, g, w, h in ((66, 200, 26, 62), (118, 194, 20, 48), (166, 190, 16, 36), (314, 190, 16, 38), (362, 194, 20, 46), (414, 200, 27, 66)): standing(x, g, w, h, stone, x)
    [mushroom(x, g, h, r, 'c0308a f070b0 ffb0d0 fff0f4' if i % 2 else '2060a0 40a8d8 90e4f4 f0ffff', i) for i, (x, g, h, r) in enumerate(((28, 214, 13, 8), (42, 220, 8, 5), (440, 216, 12, 8), (456, 222, 8, 6), (96, 208, 7, 4), (388, 208, 8, 5)))]
    dusk('9a90d8', [(240, 60, 190, 'd8c8ff', .55), (240, 214, 200, 'a8b8ff', .40), (34, 208, 56, '80d0ff', .5), (446, 210, 56, 'ff90c8', .45)], .30, 6, .52); kit.im = kit.im.convert('RGB').convert('RGBA'); keep('summon_back')


def standing(x, g, w, h, tones, seed):
    """A rough upright stone with a sign cut in it."""
    dice = random.Random(seed); t = tones.split(); px = kit.im.load(); s = 1 if x < 240 else -1
    for y in range(-h, 1):
        q = y / h; half = w / 2 * (1 - .26 * abs(q) ** 3 - (.5 if q < -.93 else 0) * (-.93 - q) / .07); c = x + s * (1 + q) * -1 + 1.2 * math.sin(y * .13 + seed)
        for i in range(round(c - half), round(c + half) + 1):
            u = (i - c) / half * s; n = math.sin(i * .9 + seed) * math.sin(y * .37 + seed * 2) * .5 + math.sin(i * .31 - y * .21 + seed) * .4; k = 2.6 + 2.2 * u + n - .9 * (q + 1) + (1.2 if q < -.9 else 0)
            if 0 <= i < W: px[i, g + y] = hx(t[int(clip(k, 0, 5))]) + (255,)
    lit = hx('b8c8ff') + (255,); dim = hx('7c8ce0') + (255,); r = max(3, w // 5); cy = g - round(h * .56); kind = seed % 3
    for j in range(-r, r + 1):
        for i in range(-r, r + 1):
            d = math.hypot(i, j); on = (abs(d - r * .8) < .6, abs(abs(i) + abs(j) - r) < .7, i == 0 or j == -abs(i) + 1)[kind] or (i == 0 and j == 0)
            if on: px[x + i, cy + j] = lit if (i + j) % 3 else dim
    for i in range(round(x - w * .8), round(x + w * .8)): d = dice.randint(1, 4); [px.__setitem__((i, g - e), hx(('20344c', '2c4a5c', '3e6470')[min(2, e // 2)]) + (255,)) for e in range(d) if 0 <= i < W]


def front():
    """Dark boughs at the edges, near to us."""
    begin(W, H, 5); dark = '080818 0e0e26 161636 20204a 2c2c5e'; bough(3, lambda x: 4 + 26 * (abs(x - 240) / 240) ** 2.6, dark, 14); px = kit.im.load()
    for x in range(W):                                                     # and grass
        h = round(4 + 15 * (abs(x - 240) / 240) ** 1.8 + 4 * math.sin(x * 1.9) * math.sin(x * .37)); [px.__setitem__((x, H - 46 - e), hx('0a0a1e' if e < h - 3 else '18183a') + (255,)) for e in range(max(0, h))]; [px.__setitem__((x, y), hx('0a0a1e') + (255,)) for y in range(H - 46, H)]
    keep('summon_front')


STEPS = 9
def alpha(v_): return round(clip(v_, 0, 1) * STEPS) * 255 // STEPS       # few steps, as in painted light


def white(name, w, h, at):
    im = Image.new('RGBA', (w, h)); px = im.load()
    for y in range(h):
        for x in range(w):
            a = alpha(at(x + .5, y + .5) + ((((x & 1) * 2 + (y & 1) * 3) % 4) / 4 - .375) / STEPS)
            if a: px[x, y] = (255, 255, 255, a)
    kit.im = im; keep(name)


def sign(n, u, w_):
    """Twelve signs, each a few strokes in a square from -1 to 1. How bright this point is."""
    line = lambda x0, y0, x1, y1: (lambda L, s: abs((u - x0) * (y1 - y0) - (w_ - y0) * (x1 - x0)) / L < .20 and -.1 <= s <= L + .1)(math.hypot(x1 - x0, y1 - y0), ((u - x0) * (x1 - x0) + (w_ - y0) * (y1 - y0)) / math.hypot(x1 - x0, y1 - y0))
    lines = (((0, -1, 0, 1), (0, -1, .8, -.3)), ((-.7, -1, .7, 1), (.7, -1, -.7, 1)), ((-.6, 1, -.6, -1), (-.6, -1, .6, -.2), (.6, -.2, .6, 1)), ((0, -1, .8, 0), (.8, 0, 0, 1), (0, 1, -.8, 0), (-.8, 0, 0, -1)))[n % 4]; return any(line(*q) for q in lines)


def circle(f):
    turn = f / TURNS * math.tau / SIGNS; w, h = RX * 2 + 24, RY * 2 + 20
    def at(x, y):
        u, q = (x - w / 2) / RX, (y - h / 2) / RY; d = math.hypot(u, q); a = math.atan2(q, u) - turn; glow_ = .30 * max(0, 1 - abs(d - .84) / .30) + .10 * max(0, 1 - d)
        k = max(1 - abs(d - 1.0) / .030, 1 - abs(d - .70) / .030, .7 - abs(d - .965) / .024, 0) ; part = a / math.tau * SIGNS; n = math.floor(part + .5); s = (part - n) * math.tau / SIGNS * .84 / .095
        if abs(s) < 1.2 and abs(d - .84) < .11 and sign(n, s, (.84 - d) / .082): k = max(k, .95)
        for j in range(SIGNS):                                             # a star of straight lines, turning the same way
            p, z = j * math.tau / SIGNS + turn, (j + 5) * math.tau / SIGNS + turn; x0, y0, x1, y1 = math.cos(p) * .68, math.sin(p) * .68, math.cos(z) * .68, math.sin(z) * .68; L = math.hypot(x1 - x0, y1 - y0); s_ = ((u - x0) * (x1 - x0) + (q - y0) * (y1 - y0)) / L
            if 0 <= s_ <= L and abs((u - x0) * (y1 - y0) - (q - y0) * (x1 - x0)) / L < .016: k = max(k, .62)
        return max(k, glow_)
    white(f'summon_circle-{f}', w, h, at)


def rays(f):
    """Twelve broad rays and twelve thin ones round a point a little above the middle; from picture to picture they turn a twelfth of the way."""
    turn = f / TURNS * math.tau / SIGNS
    def at(x, y):
        dx, dy = x - 240, y - 116; d = math.hypot(dx, dy); a = ((math.atan2(dy, dx) - turn) / math.tau * SIGNS) % 1; broad = clip((.24 - abs(a - .5)) * 9, 0, 1); thin = clip((.055 - min(a, 1 - a)) * 26, 0, 1); return max(broad * .62, thin * .42) * clip(1.12 - d / 300, 0, 1) * clip(d / 26, 0, 1) + .55 * max(0, 1 - d / 120) ** 1.6
    white(f'summon_rays-{f}', W, H, at)


def pillar(f):
    """Light that rises out of the circle, brightest in the middle, with threads in it."""
    w, h = 184, 214
    def at(x, y):
        u = abs(x - w / 2) / (w / 2); up = y / h; wide = .62 + .38 * up ** 2; body = clip(1 - u / wide, 0, 1) ** 1.25; thread = .5 + .5 * math.sin(x * .55 + 2.2 * math.sin((y + f * 9) * .045 + x * .02) + f * math.tau / 4); return body * (.34 + .34 * up) * (.66 + .34 * thread) + .45 * body ** 6
    white(f'summon_pillar-{f}', w, h, at)


def heart(f):
    """A boss's heart, large: ruby, with veins that still glow. Rest, swelling, full."""
    k = (1, 1.06, 1.12)[f]; S = 64; q = Fine(S, S, 1); red = '2c0818 5c0c20 96162a cc2c34 f0645a ffb098'.split(); deep = '1c0614 3c0a24 6a1230 9a2038 c84048 f07868'.split(); ember = 'a02418 e05a20 ffa038 ffd870 fff4c0 ffffff'.split(); p = lambda x, y: (32 + (x - 32) * k, 34 + (y - 34) * k)
    g = q.lump(z=0, soft=6, flat=.9, gloss=.9, tex=hide(.35, 7, 10)); [g.ball(red, *p(x, y), r * k, e * k, a=a) for x, y, r, e, a in ((23, 27, 12.5, 12, 0), (41, 28, 11.5, 11.5, 0), (31, 34, 16, 13, 0), (31, 42, 11.5, 11, 0), (31, 50, 6, 7, 0))]; g.limb(red, (*p(31, 50), 5.4 * k), (*p(31.4, 58), 1.2 * k))
    for pts, r in ((((26, 20), (24, 11), (17, 6)), 4.4), (((36, 20), (38, 10), (47, 5)), 5.0), (((31, 21), (31, 12), (30, 7)), 3.6)): q.lump(z=-4, flat=.9, gloss=.6, tex=folds(.4, 0, 4, 6)).limb(deep, *[(*p(x, y), (r - i * .5) * k) for i, (x, y) in enumerate(pts)])
    for pts in (((31, 20), (28, 29), (33, 37), (30, 47)), ((28, 29), (20, 33), (17, 39)), ((33, 37), (41, 40), (43, 45)), ((38, 21), (42, 29), (47, 32))): q.lump(z=13, gloss=.2, lit=.9, flat=.6).limb(ember, *[(*p(x, y), (1.7 - i * .28) * (1 + f * .22)) for i, (x, y) in enumerate(pts)])
    q.fire(Light(rim='ffb0d8', side=(.8, .3), strength=1.0, key=.86, amb=.34, brush=.03)); keep(f'summon_heart-{f}')



def star(on):
    """The mark of a grade: gold, or an empty setting."""
    q = Fine(24, 24, 1); pts = [(12 + math.cos(a) * r, 12.6 + math.sin(a) * r) for i in range(10) for a, r in ((i * math.pi / 5 - math.pi / 2, 11 if i % 2 == 0 else 5.0),)]; inner = [(12 + (x - 12) * .74, 12.6 + (y - 12.6) * .74) for x, y in pts]
    q.lump(gloss=.6, soft=1).slab('3a1c14 6e3c18 a86a24 d49a3c f0c868 fff0b8'.split() if on else '141020 241e34 3a324e 544a6a 766a8c a098b4'.split(), pts, rise=2, wide=3); q.lump(z=2, gloss=1.2 if on else 0, lit=.4).slab('8a4a10 d08420 f8b830 ffdc60 fff4a8 ffffff'.split() if on else '0c0a18 14101f 1e182c 2a2240 383050 484064'.split(), inner, rise=2.4, wide=5); q.fire(Light(key=.9, amb=.4, brush=0)); keep(f'summon_star-{on}')


JOBS = [('back', back, None), ('front', front, None)] + [('circle', circle, f) for f in range(TURNS)] + [('rays', rays, f) for f in range(TURNS)] + [('pillar', pillar, f) for f in range(4)] + [('heart', heart, f) for f in range(3)] + [('star', star, f) for f in (0, 1)]
def one(i): n, do, f = JOBS[i]; do() if f is None else do(f); return n


if __name__ == '__main__':
    only = sys.argv[1:]
    with Pool(4) as pool: print(pool.map(one, [i for i, j in enumerate(JOBS) if not only or j[0] in only], chunksize=1))
