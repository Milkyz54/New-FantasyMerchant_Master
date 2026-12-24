"""Where each boss waits: the painted room behind it in the scene that opens its fight. 480 by 270, brightest in the middle, where it stands."""
import math, random
from PIL import Image, ImageDraw
import clay, kit
from clay import Clay, fur, noise, _hash
from kit import mix
from monsters import BONE, GOLD, LEATHER, ROCK, STEEL, WOOD, RED, VIOLET

W, H, FLOOR = 480, 270, 196
BAYER = ((0, 8, 2, 10), (12, 4, 14, 6), (3, 11, 1, 9), (15, 7, 13, 5))
rgb = lambda a: tuple(bytes.fromhex(a))
GREEN = ['0a3e3c', '14704a', '2cae4e', '62d858', 'b4f67c', 'f4ffd2']; TEAL = ['0c3a4a', '14707a', '22b0a4', '5ce8c8', 'b8ffe4', 'ffffff']; FIRE = ['a02c14', 'e0541c', 'fc8c2c', 'ffc04a', 'fff09a', 'ffffff']; SOUL = ['0c4a3a', '14885a', '30cc78', '7af49a', 'ccffc4', 'ffffff']; ICE = ['163a80', '2660b8', '3a94e0', '66c6f8', 'b0f0ff', 'ffffff']; GHOST = ['1c1450', '3a2a9a', '6a4ce0', '9a86ff', 'cfc4ff', 'ffffff']; BARK = ['0c0814', '1a1022', '2c1a32', '442a44', '644258', '8c6470']; IRON = ['10121c', '20263a', '38425a', '586480', '8490a6', 'c0ccd8']; LEAF = ['0c1e22', '143430', '1e5038', '347244', '5c9a4c', 'a0c860']; BRICK = ['16101c', '2a2030', '443444', '64505a', '8c7674', 'bca894']


class Lair:
    def __init__(s, ramp, lights, seed): s.ramp, s.lights, s.seed = [rgb(a) for a in ramp], lights, seed; s.im = Image.new('RGB', (W, H)); s.px = s.im.load(); s.dice = random.Random(seed)

    def light(s, x, y): return sum(k * math.exp(-((x - a) / r) ** 2 - ((y - e) / (r * q)) ** 2) for a, e, r, q, k in s.lights)

    def tone(s, x, y, v): n = len(s.ramp) - 1; v = max(0, min(n - .01, v * n)); i = int(v); return s.ramp[i + (v - i > (BAYER[y % 4][x % 4] + .5) / 16 * .7 + .15)]

    def fill(s, y0, y1, value):
        for y in range(y0, y1):
            for x in range(W): s.px[x, y] = s.tone(x, y, value(x, y))

    def rock(s, y0=0, y1=FLOOR + 6, amb=.10, rough=1.0, size=30):
        n = lambda x, y: noise(x / size, y / size * 1.3, s.seed) + .5 * noise(x / size * 2.3, y / size * 2.6, s.seed + 1) + .22 * noise(x / size * 5, y / size * 5, s.seed + 2)
        s.fill(y0, y1, lambda x, y: (amb + s.light(x, y)) * (1 + rough * max(-.6, min(.9, (n(x, y) - n(x + 2.4, y + 3)) * 2.6))))

    def bricks(s, y0=0, y1=FLOOR + 6, amb=.10, w=30, h=13):
        def v(x, y):
            row = y // h; u = (x + (row % 2) * w // 2 + int(_hash(row, 1, s.seed) * 7)); i, a, e = u // w, u % w, y % h; k = .84 + .30 * _hash(i, row, s.seed) + (noise(x / 4, y / 3, 5) - .5) * .16; return (amb + s.light(x, y)) * (.42 if a == 0 or e == 0 else k * (1.2 if a == 1 or e == 1 else .82 if a == w - 1 or e == h - 1 else 1))
        s.fill(y0, y1, v)

    def ground(s, amb=.06, slabs=0, y0=FLOOR, wet=0.0):
        def v(x, y):
            t = 16 / (y - y0 + 9); u, w = (x - W / 2) * t * .1, t * 9; k = .8 + .5 * (noise(u * 2.2, w * 3, s.seed + 5) - .5) + .28 * (noise(u * 7, w * 9, s.seed + 6) - .5)
            if slabs: a, e = (u * .55 + int(w * slabs) % 2 * .5) % 1, (w * slabs) % 1; k *= .5 if a < .05 or e < .09 else .94 + .2 * _hash(int(u * .55 + 50), int(w * slabs), s.seed)
            return (amb + s.light(x, y) * 1.15 + (.5 * math.exp(-((x - 240) / 120) ** 2 - ((y - y0 - 22) / 20) ** 2) * (1 + wet * math.sin(y * 1.9 + math.sin(x * .1) * 2) * .5))) * k
        s.fill(y0, H, v)

    def props(s, draw, dim=.55, haze=None, thick=0.0, spill=1.1):
        """Things modelled like the figures, lit by the lights of the place and fading into its air."""
        c = Clay(W, H); draw(c, s.dice); c.fire(); q = kit.im.load(); far = rgb(haze) if haze else s.ramp[1]
        for y in range(H):
            for x in range(W):
                p = q[x, y]
                if p[3] < 128: continue
                k = min(1.12, dim + spill * s.light(x, y)); s.px[x, y] = tuple(min(255, round((v * k) * (1 - thick) + a * thick)) for v, a in zip(p, far))

    def glow(s, x, y, r, col, k=.7, q=1.0):
        col = rgb(col)
        for j in range(max(0, int(y - r * q)), min(H, int(y + r * q) + 1)):
            for i in range(max(0, int(x - r)), min(W, int(x + r) + 1)):
                d = 1 - math.hypot((i - x) / r, (j - y) / (r * q))
                if d <= 0: continue
                a = d * d * k; a = (int(a * 9) + (a * 9 % 1 > (BAYER[j % 4][i % 4] + .5) / 16)) / 9; s.px[i, j] = tuple(min(255, round(v + c * a)) for v, c in zip(s.px[i, j], col))

    def dots(s, n, area, cols, size=(1, 2)):
        d = ImageDraw.Draw(s.im)
        for _ in range(n): x, y, k = s.dice.randint(area[0], area[2]), s.dice.randint(area[1], area[3]), s.dice.randint(*size); d.rectangle((x, y, x + k - 1, y + k - 1), fill='#' + s.dice.choice(cols))

    def lines(s, pts, col, w=1): ImageDraw.Draw(s.im).line(pts, fill='#' + col, width=w)

    def frame(s, k=.62):
        """The corners fall into the dark, so the eye stays on the boss."""
        for y in range(H):
            for x in range(W):
                d = math.hypot((x - W / 2) / 300, (y - 128) / 190); a = max(0, min(1, (d - .52) * 1.6)) * k; a = (int(a * 8) + (a * 8 % 1 > (BAYER[y % 4][x % 4] + .5) / 16)) / 8; p = s.px[x, y]; s.px[x, y] = tuple(round(v * (1 - a) + b * a) for v, b in zip(p, (8, 5, 14)))
        return s.im


# ---- things that stand about ---------------------------------------------------------------------------------------------------
def spikes(c, r, n, up, ramp=ROCK, tall=(30, 86), wide=(6, 13), gap=90, z=-6):
    for i in range(n):
        x = (i + r.random()) * W / n
        if abs(x - 240) < gap: continue
        h, w = r.uniform(*tall) * (.6 + .5 * abs(x - 240) / 240), r.uniform(*wide); y = FLOOR + 10 if up else -4; d = -1 if up else 1; c.lump(z=z + r.random() * 4, tex=fur(1.1, 88, 14, 5, i)).limb(ramp, (x, y, w), (x + r.uniform(-3, 3), y + d * h * .6, w * .5), (x + r.uniform(-5, 5), y + d * h, .6))


def fire(c, x, y, r, ramp=FIRE, z=30, seed=0):
    q = c.lump(z=z, tex=fur(.7, 86, 6, 2.4, seed)); q.ball(ramp, x, y, r, r * .9)
    for a, h in ((-.62, 1.8), (.1, 3.1), (.66, 2.1), (-.2, 2.4)): q.limb(ramp, (x + a * r, y - r * .2, r * .62), (x + a * r * .8, y - r * h * .6, r * .4), (x + a * r * .5, y - r * h, r * .08))
    c.lump(z=z + r).ball([ramp[3], ramp[4], ramp[4], ramp[5], 'ffffff', 'ffffff'], x, y + r * .2, r * .52, r * .5)


def torch(c, x, y, long=34, ramp=FIRE): c.lump(z=8, tex=fur(.7, 88, 8, 2)).limb(WOOD, (x, y + long, 2), (x, y, 2.8)); c.lump(z=10).ball(STEEL, x, y, 4.6, 2.6); fire(c, x, y - 5, 6, ramp, 12, int(x))


def skull(c, x, y, r, z=10, ramp=BONE):
    q = c.lump(z=z); q.ball(ramp, x, y, r, r * .9); q.ball(ramp, x + r * .1, y + r * .72, r * .66, r * .45)
    for a in (-.42, .38): c.lump(z=z + r + 1).ball(['12081a'] * 6, x + a * r, y + r * .1, r * .27, r * .32, rz=.4)


def pillar(c, x, w, ramp=BRICK, z=0, top=-6, foot=FLOOR + 14):
    c.lump(z=z, tex=lambda u, v: -.9 if int(v) % 26 == 0 else (noise(u / 3, v / 5, 3) - .5)).limb(ramp, (x, top, w), (x, foot, w)); q = c.lump(z=z + 4)
    for y, k in ((foot - 4, 1.5), (foot - 12, 1.26), (max(top, -6) + 28, 1.26), (max(top, -6) + 18, 1.5)): q.limb(ramp, (x - w * k * .6, y, 5), (x + w * k * .6, y, 5))


def cloth(c, x, y, w, h, ramp, z=6, seed=0, mark=None):
    r = random.Random(seed); low = [(x + w / 2 - i * w / 6, y + h - (r.uniform(4, h * .3) if i % 2 else 0)) for i in range(7)]; c.lump(z=z - 1).limb(WOOD, (x - w * .62, y, 2), (x + w * .62, y, 2)); c.lump(z=z, tex=lambda u, v: 1.0 * math.sin(u * .4 + v * .03)).slab(ramp, [(x - w / 2, y), (x + w / 2, y), *low], rise=3)
    if mark == 'skull': skull(c, x, y + h * .36, w * .2, z + 5)


def chain(c, x, y0, y1, z=8, ramp=IRON):
    for i, y in enumerate(range(int(y0), int(y1), 7)): c.lump(z=z + i % 2).ball(ramp, x + math.sin(y * .05) * 2, y, 2.8 if i % 2 else 1.5, 4.4)


def candle(c, x, y, h, ramp=FIRE): c.lump(z=12).limb(['7a6a5c', 'b8a488', 'e0d0ac', 'f8ecc8', 'ffffff', 'ffffff'], (x, y, 2.4), (x, y - h, 2.2)); fire(c, x, y - h - 4, 2.4, ramp, 16, int(x))


def tree(c, r, x, y, a, long, thick, z, ramp=BARK, deep=0):
    x1, y1 = x + math.cos(a) * long, y - math.sin(a) * long; mx, my = (x + x1) / 2 + r.uniform(-.16, .16) * long, (y + y1) / 2; c.lump(z=z, tex=fur(1, math.degrees(-a), 10, 2.6, deep)).limb(ramp, (x, y, thick), (mx, my, thick * .84), (x1, y1, thick * .62))
    if deep < 4 and thick > 1.2: [tree(c, r, x1, y1, a + t + r.uniform(-.2, .2), long * r.uniform(.6, .82), thick * .6, z - 1, ramp, deep + 1) for t in ((-.62, .5) if deep % 2 else (-.42, .66))]


def crystal(c, x, y, w, h, t=0, z=6, ramp=ICE):
    ca, sa = math.cos(math.radians(t)), math.sin(math.radians(t)); P = lambda u, v: (x + u * ca - v * sa, y + u * sa + v * ca); q = [P(0, -h), P(w, -h * .72), P(w * .8, 4), P(-w * .8, 4), P(-w, -h * .72)]; m = P(-w * .2, -h * .62)
    for i, k in enumerate((1, -1, -1.4, .1, .8)): c.lump(z=z, tex=(lambda k: lambda u, v: k + (noise(u / 4, v / 9, 4) - .5) * .8)(k)).slab(ramp, [q[i], q[(i + 1) % 5], m], rise=.8)


def boulders(c, r, spots, ramp=ROCK, z=2):
    for x, y, w in spots: q = c.lump(z=z, tex=lambda u, v: (noise(u / 6, v / 5, 9) - .5) * 1.7); [q.ball(ramp, x + a * w, y - e * w, w * k, w * k * .8) for a, e, k in ((0, .3, 1), (-.6, 0, .7), (.62, .05, .72))]


def pine(c, x, y, h, z=-6, ramp=LEAF):
    for i in range(5): k = i / 5; w = h * .24 * (1 - k * .8); c.lump(z=z + i, tex=fur(1, 80, 6, 2, i)).slab(ramp, [(x, y - h * (k + .34)), (x + w, y - h * k), (x + w * .4, y - h * k - 3), (x, y - h * k + 2), (x - w * .4, y - h * k - 3), (x - w, y - h * k)], rise=4)


def arch(s, x, y0, y1, w, ramp_v, inner):
    """A pointed window or doorway cut into the wall."""
    for y in range(y0, y1):
        for u in range(int(x - w - 5), int(x + w + 6)):
            a = abs(u - x); r = w * 1.9; edge = (r - (r ** 2 - max(0, y0 + w * 1.7 - y) ** 2) ** .5) if y < y0 + w * 1.7 and y0 + w * 1.7 - y < r else 0; lim = w - edge
            if a <= lim and 0 <= u < W: s.px[u, y] = s.tone(u, y, inner(u, y))
            elif a <= lim + 5 and lim > -4 and 0 <= u < W: s.px[u, y] = s.tone(u, y, ramp_v * (1.25 if u < x else .7))


# ---- the fifteen places ------------------------------------------------------------------------------------------------------------
def slime_king():
    s = Lair(['040b12', '081a20', '0e302e', '164a3a', '238048', '56bc56', 'c0f08a'], [(240, 112, 130, .9, .62), (62, 150, 44, 1, .3), (420, 146, 48, 1, .3)], 3); s.rock(); s.ground(wet=.5)
    def far(c, r): spikes(c, r, 15, False); spikes(c, r, 11, True, tall=(16, 46))
    def near(c, r):
        for x, y, k in ((52, 200, 1.5), (78, 206, 1), (30, 208, .9), (424, 200, 1.6), (452, 206, 1.1), (396, 208, .9)): c.lump(z=6).limb(['5a7a70', '8ab0a0', 'c0dcc8', 'e4f4e0', 'ffffff', 'ffffff'], (x, y, 4 * k), (x + 2 * k, y - 24 * k, 3 * k)); q = c.lump(z=10, gloss=1); q.ball(TEAL, x + 2 * k, y - 27 * k, 15 * k, 9 * k); [c.lump(z=22).ball(['b8ffe4'] * 6, x + a * k, y - e * k, 2 * k, 1.6 * k) for a, e in ((-5, 29), (4, 32), (9, 27))]
        for x, l, w in ((104, 58, 5), (128, 34, 4), (150, 70, 4.4), (338, 64, 5), (362, 40, 4), (384, 78, 5), (18, 70, 6), (466, 60, 6)): q = c.lump(z=9, gloss=1.6); q.limb(GREEN, (x, -4, w * 1.8), (x + 1, l * .6, w * .7), (x, l, w * .8)); q.ball(GREEN, x, l + w * .4, w * 1.15, w * 1.5)
        for x, y, w in ((96, 240, 44), (386, 236, 50), (30, 226, 26), (240, 214, 64)): c.lump(z=0, gloss=1.8).ball(GREEN, x, y, w, w * .17, rz=5)
    s.props(far, .32, thick=.25); s.props(near, .62); [s.glow(x, 168, 46, '1c9a86', .7) for x in (56, 428)]; s.dots(50, (0, 20, 479, 220), ['8af49a', 'd4ffb0', '5ce8c8']); return s.frame()


def goblin_chief():
    s = Lair(['0e080e', '1e1016', '36201c', '583420', '8c5628', 'cc8c3c', 'ffd880'], [(240, 118, 120, .9, .56), (86, 104, 62, 1, .42), (394, 104, 62, 1, .42)], 5); s.rock(size=24); s.ground()
    def back(c, r):
        for i in range(31):
            x = i * 16 + r.uniform(-2, 2); h = r.uniform(96, 128) - 26 * math.exp(-((x - 240) / 90) ** 2); c.lump(z=r.uniform(-3, 2), tex=fur(1.1, 88, 12, 2.4, i)).limb(WOOD, (x, FLOOR + 8, 7.6), (x + r.uniform(-3, 3), FLOOR - h, 6.8), (x + r.uniform(-3, 3), FLOOR - h - 17, .5))
        for y in (118, 168): c.lump(z=9, tex=fur(.8, 0, 9, 2)).limb(LEATHER, (0, y, 3.4), (240, y + 5, 3.4), (480, y, 3.4))
    def near(c, r):
        for x in (86, 394): torch(c, x, 112, 90)
        for x, t in ((32, 84), (448, 84)): c.lump(z=8, tex=fur(.8, 88, 9, 2)).limb(WOOD, (x, 214, 3.4), (x, t, 2.6)); skull(c, x, t - 6, 12, 12); [c.lump(z=10).limb(BONE, (x + d * 8, t - 10, 3), (x + d * 19, t - 18, 2.4), (x + d * 21, t - 32, .5)) for d in (-1, 1)]; [c.lump(z=9).slab(v, [(x + d * 4, t + 8), (x + d * 12, t + 12), (x + d * 9, t + 36)], rise=1.6) for d, v in ((-1, RED), (1, TEAL))]
        cloth(c, 146, 34, 44, 66, RED, 8, 2, 'skull'); cloth(c, 334, 34, 44, 66, RED, 8, 5, 'skull')
        for x0 in (120, 366): [c.lump(z=8 + r.random() * 6).ball(GOLD, x0 + r.gauss(0, 24), 222 - abs(r.gauss(0, 8)), 3.4, 2.4) for _ in range(46)]
        c.lump(z=10).ball(GOLD, 112, 206, 9, 8); c.lump(z=14).ball(['4a2410'] * 3 + ['8a4414'] * 3, 112, 200, 6, 2.4)
    s.props(back, .30, thick=.12); s.props(near, .60); [s.glow(x, 96, 56, 'c85a14', .8) for x in (86, 394)]; s.dots(40, (40, 10, 440, 190), ['ffb04a', 'ff7a2a', 'ffe08a'], (1, 1)); return s.frame()


def alpha_wolf():
    s = Lair(['050818', '0a1230', '132454', '24427e', '4670ae', '8cb2dc', 'e8f4ff'], [(240, 88, 126, .95, .68)], 7); s.fill(0, FLOOR + 6, lambda x, y: .16 + s.light(x, y) + .16 * (noise(x / 70, y / 14, 3) - .5) + .05 * y / 200); s.dots(90, (0, 0, 479, 110), ['cfe4ff', '8cb2dc', 'ffffff'], (1, 1)); d = ImageDraw.Draw(s.im)
    for r, col in ((62, 'c4dcf4'), (60, 'eef6ff')): d.ellipse((240 - r, 88 - r, 240 + r, 88 + r), fill='#' + col)
    [d.ellipse((240 + a - r, 88 + e - r * .8, 240 + a + r, 88 + e + r * .8), fill='#d2e2f2') for a, e, r in ((-26, -18, 13), (14, 20, 17), (30, -22, 8), (-14, 30, 7), (-40, 12, 6))]; SNOWY = ['1a2a54', '34508a', '6a90c4', 'a8c8e8', 'e0f0ff', 'ffffff']; PINE = ['060c20', '0c1a34', '143050', '224a6e', '4a7a9c', 'a0c8e0']
    def hills(c, r): [pine(c, x, FLOOR + 8, r.uniform(60, 104), -6, PINE) for x in range(6, 480, 21) if abs(x - 240) > 40]
    def den(c, r):
        for i in range(26): a = math.pi * (.02 + i / 25 * .96); x, y = 240 + math.cos(a) * 246, 204 - math.sin(a) * 206; k = r.uniform(26, 42); q = c.lump(z=6 + r.random() * 5, tex=lambda u, v: (noise(u / 7, v / 6, 9) - .5) * 2); q.ball(ROCK, x, y, k, k * .9)
        for x, y in ((90, 226), (386, 230), (132, 240), (344, 244)): c.lump(z=6).limb(BONE, (x - 14, y, 2), (x + 14, y - 3, 2)); [c.lump(z=7).ball(BONE, x + a, y + e, 3, 2.8) for a, e in ((-15, -2), (-15, 2), (15, -5), (15, -1))]
        skull(c, 62, 224, 10, 8); skull(c, 420, 222, 9, 8)
    s.fill(FLOOR, H, lambda x, y: .1); s.lights.append((240, 236, 170, .3, .34)); s.ground(.12); s.props(hills, .60, '24427e', .30, .4); s.props(den, .26, thick=.08, spill=.5); s.dots(80, (0, 0, 479, 260), ['ffffff', 'cfe4ff'], (1, 2)); return s.frame(.55)


def skeleton_lord():
    s = Lair(['080a12', '121824', '202a3a', '36465a', '5c7484', '98aca8', 'e0e8cc'], [(240, 108, 116, .95, .50), (104, 150, 48, 1, .34), (376, 150, 48, 1, .34)], 11); s.bricks(); arch(s, 240, 16, FLOOR + 4, 66, .5, lambda x, y: .30 + s.light(x, y) * .9 + .1 * (noise(x / 20, y / 20) - .5)); s.ground(slabs=2.2)
    def near(c, r):
        for x in (150, 330): pillar(c, x, 13, z=2)
        for x in (12, 468): pillar(c, x, 18, z=6)
        for x in (72, 408): c.lump(z=4, tex=fur(.8, 88, 14, 3)).slab(BRICK, [(x - 20, 76), (x + 20, 76), (x + 28, 112), (x + 18, 208), (x - 18, 208), (x - 28, 112)], rise=6); c.lump(z=10).slab(IRON, [(x - 13, 86), (x + 13, 86), (x + 19, 113), (x + 12, 198), (x - 12, 198), (x - 19, 113)], rise=3); c.lump(z=14).limb(GOLD, (x, 98, 1.6), (x, 168, 1.6)); c.lump(z=14).limb(GOLD, (x - 11, 118, 1.6), (x + 11, 118, 1.6))
        cloth(c, 240, 8, 58, 70, RED, 5, 4, 'skull')
        for x, y, h in ((104, 212, 20), (113, 218, 12), (96, 220, 9), (376, 212, 20), (367, 218, 13), (385, 221, 8), (122, 224, 7), (360, 225, 7)): candle(c, x, y, h)
        [skull(c, x, y, k, 6 + y * .02) for x, y, k in ((40, 230, 9), (56, 236, 8), (47, 222, 8), (436, 232, 9), (422, 238, 8), (430, 223, 8))]
    s.props(near, .46); [s.glow(x, 192, 46, 'b0702a', .7) for x in (106, 374)]; [s.lines([(a, 0), (a + d * 30, 34)], '98aca8') or [s.lines([(a, k), (a + d * k * .9, k * .55), (a + d * k * 1.2, 0)], '5c7484') for k in (12, 22, 32)] for a, d in ((0, 1), (479, -1))]; s.dots(30, (30, 30, 450, 200), ['e0e8cc', '98aca8'], (1, 1)); return s.frame()


def orc_warlord():
    s = Lair(['0c050a', '1e0a10', '3c1216', '6c201c', 'b04626', 'f08a34', 'ffe08a'], [(240, 116, 112, .95, .74), (74, 90, 46, 1, .26), (406, 90, 46, 1, .26)], 13); s.bricks(w=38, h=18); arch(s, 240, 26, FLOOR + 4, 82, .7, lambda x, y: .34 + s.light(x, y) * .74 + .34 * (noise(x / 14, y / 26 + 3, 8) - .4) + .2 * (y / 200) ** 2); s.ground(slabs=1.7)
    def near(c, r):
        for x in range(170, 316, 14): c.lump(z=0).limb(IRON, (x, 20, 2.4), (x, 78, 2.4), (x, 92, .4))
        c.lump(z=2).limb(IRON, (158, 58, 2.6), (322, 58, 2.6))
        for x in (134, 346): pillar(c, x, 15, IRON, 3)
        for x, y in ((112, 118), (368, 118), (44, 146), (436, 146)): chain(c, x, -4, y); c.lump(z=12).limb(IRON, (x, y, 2.4), (x + 6, y + 8, 2.6), (x - 2, y + 13, 1.6), (x - 6, y + 8, .6))
        cloth(c, 78, 24, 52, 96, RED, 9, 3, 'skull'); cloth(c, 402, 24, 52, 96, RED, 9, 8, 'skull')
        for x0, d in ((30, 1), (450, -1)):
            for i in range(4): x = x0 + d * i * 13; c.lump(z=8 + i, tex=fur(.6, 88, 9, 2)).limb(WOOD, (x, 226, 2), (x + d * 6, 128 - i * 5, 1.8)); c.lump(z=12 + i).slab(STEEL, [(x + d * 6 - 5, 130 - i * 5), (x + d * 6, 106 - i * 5), (x + d * 6 + 5, 130 - i * 5)], rise=2)
        for x in (104, 376): c.lump(z=10).limb(IRON, (x - 13, 226, 3), (x - 6, 206, 2), (x + 6, 206, 2), (x + 13, 226, 3)); c.lump(z=12).ball(IRON, x, 202, 17, 7); fire(c, x, 192, 10, FIRE, 16, x)
    s.props(near, .36); [s.glow(x, 184, 60, 'e06018', .8) for x in (104, 376)]; s.dots(70, (60, 10, 420, 200), ['ffc04a', 'fc8c2c', 'fff09a'], (1, 2)); return s.frame()


def elder_elemental():
    s = Lair(['060820', '0c1440', '1a2a74', '2c50ac', '4c8edc', '90d4f8', 'f0ffff'], [(240, 110, 118, 1, .64), (70, 60, 80, .5, .22), (410, 54, 90, .5, .24)], 17)
    s.fill(0, FLOOR + 8, lambda x, y: .10 + s.light(x, y) + .30 * max(0, math.sin(x * .021 + 3 * noise(x / 80, y / 60, 2) + y * .012)) ** 5 * (1 - y / 230) + .08 * (noise(x / 9, y / 9, 6) - .5)); s.dots(110, (0, 0, 479, 180), ['90d4f8', 'f0ffff', 'c8a0ff'], (1, 1)); s.ground(slabs=1.3)
    PINKS = ['4a1a7a', '7a30b0', 'b050dc', 'd88cf4', 'f4c8ff', 'ffffff']
    def far(c, r):
        for x, y, w in ((84, 84, 26), (398, 70, 30), (150, 44, 14), (330, 40, 16), (36, 130, 18), (446, 134, 20)): q = c.lump(z=0, tex=lambda u, v: (noise(u / 5, v / 5, 9) - .5) * 1.8); q.ball(ROCK, x, y, w, w * .42); q.limb(ROCK, (x, y, w * .7), (x + 2, y + w * .8, w * .3), (x, y + w * 1.4, 1)); [crystal(c, x + a * w, y - w * .2, w * .16, w * k, t, 6, ICE if i % 2 else PINKS) for i, (a, k, t) in enumerate(((-.4, .7, -14), (0, 1, 3), (.42, .6, 18)))]
    def near(c, r):
        for x0, d in ((20, 1), (460, -1)): [crystal(c, x0 + d * a, 226 + e, w, h, t * d, 8 + e * .1, (ICE, PINKS, GHOST)[i % 3]) for i, (a, e, w, h, t) in enumerate(((0, 0, 14, 128, -6), (30, 6, 11, 88, 10), (56, 12, 8, 54, 20), (-14, 14, 12, 74, -20), (78, 16, 6, 30, 30), (18, 18, 7, 40, 4)))]
    s.props(far, .52, thick=.22); s.props(near, .66)
    for x, d in ((132, 1), (356, -1)): pts = [(x, 0)]; [pts.append((pts[-1][0] + s.dice.randint(-13, 13) + d * 2, pts[-1][1] + 17)) for _ in range(9)]; s.lines(pts, '90d4f8', 3); s.lines(pts, 'ffffff', 1)
    [s.glow(x, 160, 64, '5030b0', .6) for x in (40, 440)]; return s.frame()


def lich():
    s = Lair(['070716', '0e1230', '16244a', '1c4458', '2a7a68', '62c480', 'd4ffb0'], [(240, 112, 116, .95, .56), (240, 236, 150, .24, .40)], 19); s.bricks(w=34, h=15); arch(s, 240, 10, FLOOR + 4, 74, .55, lambda x, y: .26 + s.light(x, y) + .22 * (noise(x / 24 + math.sin(y * .05), y / 30, 4) - .45)); s.ground(slabs=2); d = ImageDraw.Draw(s.im); BOOKS = (RED, VIOLET, TEAL, LEATHER, GOLD, LEAF, ICE)
    for k, col, w in ((1, '62c480', 3), (.95, 'd4ffb0', 1), (.74, '62c480', 2), (.42, '2a7a68', 2)): d.ellipse((240 - 170 * k, 234 - 30 * k, 240 + 170 * k, 234 + 30 * k), outline='#' + col, width=w)
    star = [(240 + 126 * math.cos(math.radians(i * 144 - 90)), 234 + 22 * math.sin(math.radians(i * 144 - 90))) for i in range(6)]; d.line(star, fill='#62c480', width=2)
    for i in range(18): a = i * math.pi / 9; x, y = 240 + math.cos(a) * 147, 234 + math.sin(a) * 26; d.rectangle((x - 2, y - 1, x + 2, y + 1), fill='#d4ffb0')
    def near(c, r):
        for x0 in (28, 100, 380, 452):
            c.lump(z=0, tex=fur(.7, 88, 12, 2)).slab(WOOD, [(x0 - 34, 18), (x0 + 34, 18), (x0 + 34, 206), (x0 - 34, 206)], rise=3)
            for row in range(5):
                y = 52 + row * 36; x = x0 - 29; c.lump(z=9).limb(WOOD, (x0 - 32, y + 2, 2), (x0 + 32, y + 2, 2))
                while x < x0 + 26: w, h = r.uniform(3, 6), r.uniform(18, 28); (skull(c, x + 7, y - 7, 7, 6) if r.random() < .10 else c.lump(z=5, tex=lambda u, v, y=y, h=h: .8 if int(y - v) in (5, int(h) - 5) else 0).slab(r.choice(BOOKS), [(x, y - h), (x + w, y - h), (x + w, y), (x, y)], rise=1.6)); x += w + .6 if r.random() > .08 else 13
        for x in (152, 328): pillar(c, x, 12, BRICK, 6)
        for x, y in ((136, 70), (344, 64), (180, 34), (302, 38), (120, 124), (362, 128)): candle(c, x, y, 11, SOUL)
        [skull(c, x, y, k, 8 + y * .02) for x, y, k in ((40, 238, 11), (62, 244, 10), (51, 226, 10), (82, 248, 8), (444, 240, 11), (420, 246, 10), (433, 228, 10), (400, 250, 8))]
    s.props(near, .42); [s.glow(x, y, 30, '1c9a50', .7) for x, y in ((136, 54), (344, 48), (180, 18), (302, 22), (120, 108), (362, 112))]; s.glow(240, 234, 180, '1c8a4a', .5, .2); s.dots(44, (40, 10, 440, 220), ['7af49a', 'd4ffb0'], (1, 2)); return s.frame()


def cursed_alpha():
    s = Lair(['08040f', '140822', '2a103e', '4a1a58', '7c306c', 'c05c80', 'ffb8a8'], [(240, 92, 128, .95, .60), (240, 214, 230, .18, .26)], 23); s.fill(0, FLOOR + 8, lambda x, y: .12 + s.light(x, y) + .2 * (noise(x / 64, y / 12, 3) - .5)); d = ImageDraw.Draw(s.im)
    for r, col in ((57, 'e0586a'), (55, 'ff8a80')): d.ellipse((240 - r, 86 - r, 240 + r, 86 + r), fill='#' + col)
    [d.ellipse((240 + a - r, 86 + e - r * .8, 240 + a + r, 86 + e + r * .8), fill='#ea6a72') for a, e, r in ((-20, -20, 12), (16, 16, 15), (28, -20, 7), (-30, 16, 6))]
    def far(c, r): [tree(c, r, x, FLOOR + 6, math.pi / 2 + r.uniform(-.2, .2), r.uniform(38, 50), 5, -8) for x in (52, 118, 156, 322, 366, 432)]
    def near(c, r): tree(c, r, 22, 250, 1.35, 84, 15, 6); tree(c, r, 460, 252, 1.82, 86, 15, 6); [c.lump(z=9, tex=fur(1, 10, 9, 3)).limb(BARK, (x, 250, 8), (x + d * 34, 234, 5), (x + d * 66, 246, 2.4), (x + d * 80, 256, .6)) for x, d in ((28, 1), (452, -1))]; [(c.lump(z=8).limb(BONE, (x, y, 2), (x, y - 9, 1.6)), c.lump(z=10).ball(RED, x, y - 10, 7, 4.4), [c.lump(z=16).ball(['ffffff'] * 6, x + a, y - 11 - (a == 0), 1.2, 1) for a in (-3, 0, 3)]) for x, y in ((92, 236), (106, 242), (392, 238), (374, 244))]
    s.ground(.05); s.props(far, .40, '4a1a58', .40, .3); s.fill(FLOOR + 400, H, lambda x, y: 0); s.props(near, .34, spill=.7)
    for x, y in ((66, 150), (98, 164), (404, 148), (378, 170), (134, 178), (440, 172)): d.rectangle((x, y, x + 2, y + 1), fill='#ff4a5a'); d.rectangle((x + 7, y, x + 9, y + 1), fill='#ff4a5a')
    for y0, k in ((176, .5), (206, .6), (238, .5)): [s.glow(x + s.dice.randint(-20, 20), y0, 90, '6a2a80', k * .7, .13) for x in range(0, 520, 74)]
    s.dots(46, (0, 30, 479, 240), ['d05aff', 'ff8a80', 'ffb8a8'], (1, 2)); return s.frame(.58)


def phantom_knight():
    s = Lair(['06061a', '0e1034', '1c2060', '343c94', '5c66c8', 'a0a8f0', 'f0f0ff'], [(240, 96, 116, 1.05, .52), (240, 232, 160, .24, .34)], 29); s.bricks(w=40, h=18, amb=.12)
    for x, w, top in ((240, 46, 8), (128, 27, 34), (352, 27, 34)):
        arch(s, x, top, 164, w, .8, lambda u, y: .56 + .36 * s.light(u, y) + .16 * (noise(u / 26, y / 10, 3) - .5)); d = ImageDraw.Draw(s.im); [d.line([(x + a * w, top + w * .9 * abs(a) + 4), (x + a * w, 163)], fill='#1c2060', width=3) for a in (-.34, .34)]; [d.line([(x - w + 2, y), (x + w - 2, y)], fill='#1c2060', width=2) for y in range(top + int(w * 1.8), 164, 26)]; r = int(w * .3); d.ellipse((x - r, top + w * .62 - r * .4, x + r, top + w * .62 + r * 1.6), outline='#1c2060', width=3)
    s.ground(slabs=1.9, wet=.4)
    for x, w in ((240, 46), (128, 27), (352, 27)):                       # moonlight falls through each window onto the floor
        for y in range(60, H):
            for u in range(int(x - w - (y - 60) * .22), int(x + w + (y - 60) * .22)):
                if 0 <= u < W and (u + y) % 2 == 0: s.px[u, y] = tuple(min(255, round(v * 1.05 + k)) for v, k in zip(s.px[u, y], (9, 10, 24)))
    def near(c, r):
        for x in (180, 300): pillar(c, x, 12, IRON, 2)
        for x in (64, 416): pillar(c, x, 17, IRON, 5)
        cloth(c, 28, 20, 40, 118, VIOLET, 8, 2); cloth(c, 452, 20, 40, 118, VIOLET, 8, 6)
        for x, d in ((100, 1), (380, -1)): c.lump(z=8).ball(IRON, x, 176, 12, 15); c.lump(z=9).ball(IRON, x, 154, 8, 9); [c.lump(z=8).limb(IRON, (x + a, 190, 5), (x + a, 220, 4.4)) for a in (-6, 6)]; [c.lump(z=10).ball(IRON, x + a, 168, 7, 6) for a in (-12, 12)]; c.lump(z=18).limb(['0a0a1c'] * 6, (x - 5, 154, 1.2), (x + 5, 154, 1.2), z=4); c.lump(z=12).limb(STEEL, (x + d * 17, 224, 1.8), (x + d * 17, 118, 1.6), (x + d * 17, 104, .4)); c.lump(z=12).ball(IRON, x + d * 16, 180, 5, 4)
        chain(c, 240, -4, 6); c.lump(z=10).limb(GOLD, (206, 18, 2), (240, 24, 2.4), (274, 18, 2)); [candle(c, x, y, 7, GHOST) for x, y in ((206, 17), (223, 20), (257, 20), (274, 17))]
    s.props(near, .46); [s.glow(x, 6, 22, '5a3ad0', .7) for x in (206, 223, 257, 274)]; s.dots(60, (30, 20, 450, 230), ['cfc4ff', 'a0a8f0', 'ffffff'], (1, 1)); return s.frame()


def abyss_lord():
    s = Lair(['060206', '14040c', '300816', '5e1220', 'a02a26', 'ec6430', 'ffc870'], [(240, 104, 104, 1, .50), (240, 240, 210, .2, .30)], 31)
    def swirl(x, y): dx, dy = (x - 240) / 1.35, y - 104; r = math.hypot(dx, dy) + 1; a = math.atan2(dy, dx) + 60 / (r + 24) * 2.2; return .05 + s.light(x, y) * .7 + .44 * max(0, math.sin(a * 3 + r * .035) * .5 + .5 - .3) * math.exp(-r / 210) * (.6 + .8 * noise(a * 3 + 9, r / 16, 4))
    s.fill(0, FLOOR + 10, swirl); s.ground(.03); d = ImageDraw.Draw(s.im)
    for x, y, a in ((60, 250, .1), (420, 252, 3.0), (150, 214, .5), (330, 212, 2.6), (240, 262, 1.5), (100, 226, 5.9), (384, 224, 3.5)):                # the ground is split, and burns below
        pts = [(x, y)]
        for i in range(9): a += s.dice.uniform(-.7, .7); pts.append((pts[-1][0] + math.cos(a) * 17, max(FLOOR + 6, min(H - 2, pts[-1][1] + math.sin(a) * 6))))
        d.line(pts, fill='#a02a26', width=4); d.line(pts, fill='#ec6430', width=2); d.line(pts, fill='#ffc870', width=1)
    JET = ['0a060c', '180e18', '2c1a28', '482c3a', '704650', 'a87068']
    def near(c, r):
        spikes(c, r, 15, True, JET, (50, 146), (9, 17), 104, 0); spikes(c, r, 11, False, JET, (24, 74), (8, 14), 116, 0)
        for x, y in ((118, 128), (362, 128), (60, 168), (420, 168)): chain(c, x, -4, y, 12, JET)
        for x, y, w in ((146, 60, 10), (334, 54, 12), (170, 26, 7), (306, 22, 6), (96, 40, 9), (392, 36, 8)): boulders(c, r, [(x, y, w)], JET, 8)
        [skull(c, x, y, k, 9) for x, y, k in ((34, 240, 11), (56, 248, 9), (444, 242, 11), (424, 250, 9))]
    s.props(near, .52); s.dots(90, (0, 0, 479, 260), ['ec6430', 'ffc870', 'ffef9a'], (1, 2)); return s.frame(.55)


def roofs(c, r, ramp, base=FLOOR + 6, n=11):
    for i in range(n): x = i * W / (n - 1); h, w = r.uniform(26, 56) + 22 * abs(x - 240) / 240, r.uniform(21, 30); c.lump(z=i % 3, tex=lambda u, v: -.6 if int(u) % 9 == 0 else 0).slab(ramp, [(x - w * .8, base), (x - w * .8, base - h), (x + w * .8, base - h), (x + w * .8, base)], rise=3); c.lump(z=6 + i % 3, tex=lambda u, v: -.7 if int(v) % 5 == 0 else .2).slab(ramp, [(x - w, base - h + 3), (x, base - h - w * 1.05), (x + w, base - h + 3)], rise=4); [c.mark(round(x + a), round(base - h + 12), 'ffc85a', 5, 7) for a in (-9, 4) if r.random() < .75]


def outdoors(ramp, sun, seed, cloud=.3): s = Lair(ramp, [(240, sun, 150, .85, .60)], seed); s.fill(0, FLOOR + 8, lambda x, y: .14 + s.light(x, y) + .16 * (y / 200) + cloud * (noise(x / 58, y / 13, seed) + .4 * noise(x / 22, y / 7, seed + 1) - .7) * (.5 + .5 * (1 - y / 210))); return s


def goblin_king():
    s = outdoors(['120a24', '2a1440', '56244e', '94404c', 'd4704a', 'f8b45c', 'ffeeb0'], 140, 37); TOWN = ['140c20', '241630', '3c2440', '5c384c', '8c5854', 'c88c64']; s.dots(40, (0, 0, 479, 70), ['ffeeb0', 'f8b45c'], (1, 1)); s.lights.append((240, 236, 170, .28, .26)); s.ground(.10)
    def near(c, r):
        for x, h in ((36, 60), (92, 78), (388, 78), (444, 60)): c.lump(z=8, tex=fur(.7, 88, 9, 2)).limb(WOOD, (x, 232, 3), (x, h, 2.4)); cloth(c, x, h + 6, 42, 72, RED if x in (92, 388) else LEAF, 10, x, 'skull'); [c.lump(z=9).limb(BONE, (x + d * 3, h - 2, 2), (x + d * 10, h - 9, 1.6), (x + d * 9, h - 17, .4)) for d in (-1, 1)]
        for x in (134, 346): torch(c, x, 158, 66)
        for i in range(13): x = i * 40; c.lump(z=5, tex=fur(1, 88, 9, 2, i)).limb(WOOD, (x, 224, 6), (x + r.uniform(-4, 4), 194 - r.uniform(0, 14), 5.4), (x + r.uniform(-6, 6), 180 - r.uniform(0, 12), .6)) if abs(x - 240) > 70 else None
    s.props(lambda c, r: roofs(c, r, TOWN), .60, '94404c', .25, .3); s.props(near, .54, spill=.6); [s.glow(x, 146, 54, 'd86018', .7) for x in (134, 346)]; s.dots(46, (0, 20, 479, 240), ['ffb04a', 'ff7a2a', 'ffeeb0'], (1, 1)); return s.frame(.5)


def ogre_lord():
    s = outdoors(['10101e', '22203a', '46344e', '7c5454', 'bc8454', 'ecc06c', 'fff0b4'], 132, 41); HILL = ['14182a', '222c3c', '38484a', '586a54', '8a9660', 'c8c884']; s.lights.append((240, 238, 180, .28, .26)); s.ground(.10)
    def far(c, r): [c.lump(z=i, tex=lambda u, v: (noise(u / 12, v / 9, 4) - .5) * 1.6).slab(HILL, [(x - w, FLOOR + 6)] + [(x - w * math.cos(k * math.pi / 14), FLOOR + 6 - h * math.sin(k * math.pi / 14)) for k in range(1, 14)] + [(x + w, FLOOR + 6)], rise=14) for i, (x, w, h) in enumerate(((240, 190, 30), (50, 130, 62), (430, 140, 70)))]; [pine(c, x, FLOOR + 4 - 30 * abs(x - 240) / 240, r.uniform(44, 70), 6) for x in (14, 44, 82, 118, 150, 332, 364, 398, 440, 470)]
    def near(c, r):
        for i in range(12): x = i * 44 - 4; t = r.uniform(-.5, .5); long = r.uniform(26, 62); c.lump(z=6, tex=fur(1.1, 88, 10, 2.4, i)).limb(WOOD, (x, 232, 8), (x + t * long, 232 - long, 7), (x + t * long * 1.3, 232 - long - 12, .7)) if abs(x - 240) > 84 else None
        c.lump(z=12, tex=fur(1, 8, 12, 2.6)).limb(BARK, (0, 240, 13), (76, 228, 11), (134, 224, 8)); [c.lump(z=14).limb(BARK, (128, 224, 5), (128 + a, 224 + e, .8)) for a, e in ((26, -14), (30, 0), (24, 12))]; boulders(c, r, [(396, 232, 24), (446, 236, 30), (360, 242, 13)], ROCK, 8); [skull(c, x, y, k, 12) for x, y, k in ((330, 246, 9), (164, 246, 8))]
    s.props(far, .62, '7c5454', .30, .3); s.props(near, .50, spill=.6); s.dots(40, (0, 60, 479, 250), ['ecc06c', 'fff0b4'], (1, 2)); return s.frame(.5)


def fire_dragon():
    s = outdoors(['12050c', '300a14', '66161a', 'ac3420', 'ec6a28', 'ffb04a', 'fff0a0'], 130, 43, .5); CRAG = ['14080e', '28101a', '461c22', '702e28', 'ac5434', 'ec9450']; s.lights.append((240, 238, 200, .26, .34)); s.ground(.10); d = ImageDraw.Draw(s.im)
    def far(c, r): [c.lump(z=i, tex=fur(1.4, 62, 16, 5, i)).slab(CRAG, [(x - w, FLOOR + 10), (x - w * .3, FLOOR - h * .7), (x, FLOOR - h), (x + w * .24, FLOOR - h * .82), (x + w, FLOOR + 10)], rise=16) for i, (x, w, h) in enumerate(((20, 90, 120), (120, 80, 82), (462, 96, 132), (364, 84, 88)))]
    def near(c, r):
        for x, h, d_ in ((62, 96, 1), (424, 84, -1)): c.lump(z=6, tex=lambda u, v: -.9 if int(v) % 11 == 0 or (int(u) + int(v) // 11 % 2 * 8) % 16 == 0 else (noise(u / 3, v / 3, 2) - .5)).slab(BRICK, [(x - 28, 226), (x - 26, 226 - h), (x - 10, 226 - h - 12), (x - 4, 226 - h + 6), (x + 10, 226 - h - 2), (x + 24, 226 - h + 24), (x + 28, 226)], rise=8); [fire(c, x + a, 226 - e, k, FIRE, 18, a) for a, e, k in ((-14, h + 2, 8), (10, h - 6, 9), (22, 14, 10), (-26, 8, 8))]
        for x, k in ((118, 9), (148, 6), (352, 7), (384, 10), (16, 11), (470, 10)): fire(c, x, 236, k, FIRE, 20, x)
        boulders(c, r, [(100, 246, 13), (398, 246, 15), (184, 256, 8), (300, 256, 8)], CRAG, 8)
    s.props(far, .52, thick=.18); s.props(near, .60); [s.glow(x, y, 60, 'd85014', .7) for x, y in ((62, 130), (424, 140), (118, 226), (384, 226))]; s.dots(130, (0, 0, 479, 260), ['ffb04a', 'ec6a28', 'fff0a0'], (1, 2)); return s.frame(.5)


def shadow_demon():
    s = Lair(['05030f', '0e0822', '201046', '3c1c78', '6c34b0', 'b064ec', 'f8c8ff'], [(240, 100, 108, 1, .52), (240, 236, 180, .26, .28)], 47); NIGHTS = ['0a0618', '140c28', '22163e', '36265a', '544080', '8068b0']
    def rift(x, y): dx, dy = (x - 240) / 1.2, y - 100; r = math.hypot(dx, dy) + 1; a = math.atan2(dy, dx) - 50 / (r + 20) * 2; return .10 + s.light(x, y) * .8 + .34 * max(0, math.sin(a * 4 - r * .04)) * math.exp(-r / 150) * (.5 + noise(a * 3 + 9, r / 13, 5))
    s.fill(0, FLOOR + 8, rift); s.dots(90, (0, 0, 479, 130), ['b064ec', 'f8c8ff', '6c34b0'], (1, 1)); s.ground(.06, 1.6)
    def near(c, r):
        for x, k in ((46, 1), (434, -1)): c.lump(z=8, tex=fur(.7, 88, 9, 2)).limb(IRON, (x, 238, 2.6), (x, 132, 2.2), (x + k * 12, 122, 1.8), (x + k * 16, 130, 1)); c.lump(z=12).ball(IRON, x + k * 16, 136, 6, 7); fire(c, x + k * 16, 138, 3.4, GHOST, 20)
        for i in range(8): d = -1 if i % 2 else 1; x = 240 + d * (110 + i // 2 * 40); c.lump(z=10, tex=fur(.8, 80, 9, 3)).limb(NIGHTS, (x, 262, 10 - i * .5), (x + d * 6, 216, 7), (x - d * 10, 176 - i * 4, 4), (x - d * 26, 164 - i * 4, 1))
    s.props(lambda c, r: roofs(c, r, NIGHTS), .54, thick=.12); s.props(near, .60); [s.glow(x, 136, 40, '7030d0', .8) for x in (62, 418)]; d = ImageDraw.Draw(s.im)
    for x, y, k in ((86, 40, 7), (120, 64, 5), (380, 34, 7), (352, 60, 5), (416, 78, 6), (60, 84, 5)): d.line([(x - k * 1.6, y - k * .5), (x - k * .8, y - k), (x, y), (x + k * .8, y - k), (x + k * 1.6, y - k * .5)], fill='#05030f', width=2)
    s.dots(60, (0, 20, 479, 250), ['b064ec', 'f8c8ff'], (1, 2)); return s.frame(.55)


def ancient_titan():
    s = outdoors(['081014', '10222a', '1c4044', '30665e', '5c9878', 'a4cc98', 'f0ffd4'], 118, 53, .55); s.lights.append((240, 238, 180, .28, .28)); s.ground(.10, 1.4); MOSSY = ['101c1c', '20342e', '3a543c', '60784c', '96a468', 'd4d890']
    def far(c, r): [c.lump(z=i, tex=fur(1.4, 60, 18, 6, i)).slab(MOSSY, [(x - w, FLOOR + 10), (x - w * .36, FLOOR - h * .66), (x, FLOOR - h), (x + w * .3, FLOOR - h * .74), (x + w, FLOOR + 10)], rise=16) for i, (x, w, h) in enumerate(((40, 100, 104), (150, 90, 66), (446, 108, 118), (340, 90, 70)))]
    def near(c, r):
        for x, t, w in ((36, 66, 15), (98, 112, 13), (382, 96, 13), (446, 54, 16)): pillar(c, x, w, BRICK, 5, t, 230); c.lump(z=22, tex=fur(1, 80, 6, 3)).ball(LEAF, x, t, w * 1.2, 7); [c.lump(z=26 + w * .4).slab(ICE, [(x + a, t + e), (x + a + 3, t + e + 5), (x + a, t + e + 11), (x + a - 3, t + e + 5)], rise=1) for a, e in ((-3, 30), (3, 48), (-2, 66))]
        c.lump(z=14, tex=lambda u, v: (noise(u / 4, v / 4, 3) - .5) * 1.4).limb(BRICK, (150, 240, 9), (196, 246, 8)); boulders(c, r, [(330, 244, 15), (300, 252, 8), (130, 250, 9)], ROCK, 8)
    s.props(far, .62, '30665e', .32, .3); s.props(near, .54, spill=.6)
    for x, d in ((116, 1), (372, -1)): pts = [(x, 0)]; [pts.append((pts[-1][0] + s.dice.randint(-12, 12) + d * 3, pts[-1][1] + 15)) for _ in range(9)]; s.lines(pts, 'a4cc98', 3); s.lines(pts, 'ffffff', 1)
    s.dots(40, (0, 40, 479, 250), ['f0ffd4', '66c6f8'], (1, 2)); return s.frame(.5)


PLACES = {'SLIME_KING': slime_king, 'GOBLIN_CHIEF': goblin_chief, 'ALPHA_WOLF': alpha_wolf, 'SKELETON_LORD': skeleton_lord, 'ORC_WARLORD': orc_warlord, 'ELDER_ELEMENTAL': elder_elemental, 'LICH': lich, 'CURSED_ALPHA': cursed_alpha, 'PHANTOM_KNIGHT': phantom_knight, 'ABYSS_LORD': abyss_lord, 'BS001': goblin_king, 'BS002': ogre_lord, 'BS003': fire_dragon, 'BS004': shadow_demon, 'BS005': ancient_titan}
