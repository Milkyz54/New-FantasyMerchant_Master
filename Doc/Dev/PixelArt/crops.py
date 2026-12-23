"""What grows in the hoe's small plots: eleven crops, each with a sprout, two sizes of plant, its ripe fruit, a parched look and two
stages of its own fungus. crop_<CropId>_<stage>: 0 sprout, 1 young, 2 grown, 3 ripe, dry; an a or b after the number is the fungus,
first and spreading. The soil itself is soil_dry, soil_wet and soil_bare."""
import math, random
from kit import *
from clay import *
from folk import tones
import kit

W, H, G, MID = 26, 38, 33, 13
GREEN = ['16302c', '235236', '3b7d3c', '62a744', '9ccf56', 'd8f08a']; DEEP = ['122a30', '1c4a3a', '2c6c42', '4a9150', '80bc62', 'c0e288']; LIME = ['2c4a22', '4c7a2a', '7cb036', 'a9d94c', 'd2f07c', 'f4ffc0']
SAGE = ['2a3a40', '486258', '6f9072', '9cba8c', 'c6d8ac', 'eef6d2']; DEW = ['12363c', '1f6050', '369060', '66bc78', 'a4e09a', 'dcffd0']; VIOLET = ['2a1450', '4c2a8c', '7a4ac8', 'a878ec', 'd4aeff', 'f6e6ff']
STEM = ['3a2a1c', '5c4426', '86683a', 'b0905a', 'd8bc84', 'f4e2b4']; TWIG = ['2a1820', '4a2c28', '724830', '9c6c42', 'c89a62', 'ecca92']
TOMATO = tones('e03c2c'); GRAPE = ['24103c', '45206e', '6c38a0', '9560cc', 'c49aee', 'f0dcff']; CHILI = tones('d8281e'); BEAN = tones('8e2430'); CUKE = ['16401e', '246a2a', '3c9438', '6cc04e', 'a8e07a', 'e4ffb8']; APPLE = tones('d83030'); GOLDEN = tones('f0b428')
MAGIC = ['16285c', '2450a4', '3a8ce0', '6cd0f8', 'b4f4ff', 'ffffff']


def leaf(c, x, y, long, a, wide, ramp, z=0, rise=1.3):
    a = math.radians(a); ca, sa = math.cos(a), math.sin(a); p = lambda u, v: (x + ca * u - sa * v, y + sa * u + ca * v)
    c.lump(z=z).slab(ramp, [p(0, -.4), p(long * .35, -wide), p(long * .75, -wide * .7), p(long, 0), p(long * .75, wide * .7), p(long * .35, wide), p(0, .4)], rise=rise)


def bush(c, ramp, balls, z=0, amp=.9, seed=1): g = c.lump(z=z, tex=lambda x, y: (noise(x / 1.6, y / 1.4, seed) - .5) * 2.6 * amp); [g.ball(ramp, *q) for q in balls]; return g


def fruit(c, ramp, x, y, r, z=6, ry=None, cap='3b7d3c'): c.lump(z=z, gloss=.8).ball(ramp, x, y, r, ry or r); cap and c.mark(x - 1, y - (ry or r), cap, 2, 1); r > 1.4 and c.mark(x - r * .5, y - (ry or r) * .5, 'ffffff')


def grass(c, s):
    n = (0, 7, 11, 13)[s]; tall = (0, 9, 14, 17)[s]
    for i in range(n):
        k = (i / (n - 1) - .5) * 2; h = tall * (1 - .38 * abs(k) - .12 * (i % 3)); x = MID + k * 4
        c.lump(z=(i * 5 % 7) - 3).limb(DEW, (x, G, 1.3), (x + k * 2.4, G - h * .6, 1.1), (x + k * 6.4, G - h, .5))
    if s == 3:
        for x, y in ((7, 22), (12, 15), (17, 21), (20, 27), (10, 27)): c.mark(x, y, '9ce8ff', 2, 2); c.mark(x, y, 'ffffff')


def cucumber(c, s):
    top = (0, 22, 15, 13)[s]; c.lump(z=-4).limb(STEM, (MID, G, 1), (MID, top - 1, .8))
    c.lump().limb(GREEN, *[(MID + math.sin(i * .9) * 2.6, G - i * 2.2, .8) for i in range(int((G - top) / 2.2) + 1)])
    for i, (x, y, a) in enumerate(((10, 30, 200), (16, 28, -20), (10, 25, 170), (16, 23, 10), (10, 20, 200), (16, 18, -25), (12, 15, 230))):
        if y > top + 1: leaf(c, x, y, 5.6, a, 3, GREEN, z=i % 3)
    if s >= 2:
        for x, y in ((8, 23), (18, 20)): c.mark(x, y, 'ffd23c', 3, 3); c.mark(x + 1, y + 1, 'e88a1c')
    if s == 3:
        for x, y in ((7.5, 25), (18.5, 26), (12.5, 21)): c.lump(z=8, gloss=.5, tex=lambda u, v: -.7 if int(v) % 3 == 0 else 0).limb(CUKE, (x, y - 3, 1.7), (x + .4, y + 3.4, 2.0))


def tomato(c, s):
    top = (0, 23, 15, 13)[s]; c.lump(z=-4).limb(STEM, (MID, G, 1), (MID, top - 2, .8))
    for i, (x, y, a) in enumerate(((11, 30, 195), (15, 30, -15), (11, 26, 160), (15, 25, 20), (11, 22, 205), (15, 20, -20), (11, 18, 170), (15, 16, -35), (13, 15, 250))):
        if y > top: leaf(c, x, y, 6.4 - max(0, 22 - y) * .15, a, 2.5, DEEP, z=i % 3); leaf(c, x, y + 1, 4.4, a + 35, 1.7, GREEN, z=i % 3 + 1)
    if s == 2:
        for x, y in ((8, 24), (17, 21)): c.mark(x, y, 'ffe45a', 2, 2); c.lump(z=6).ball(LIME, x + 2, y + 4, 1.7)
    if s == 3:
        for x, y, r in ((7.6, 25.6, 3.1), (18, 23, 3.2), (13, 28.4, 3.1), (12, 19, 2.6)): fruit(c, TOMATO, x, y, r)


def redbean(c, s):
    r = (0, 4.2, 6.2, 6.6)[s]; bush(c, GREEN, [(MID - r * .5, G - r * .8, r * .75), (MID + r * .5, G - r * .8, r * .75), (MID, G - r * 1.5, r * .85)], seed=3)
    for x, y, a in ((MID - r * .8, G - r, 200), (MID + r * .8, G - r, -20), (MID, G - r * 2.1, 250), (MID + 1, G - r * 2, -50)): leaf(c, x, y, r * .75, a, r * .4, LIME if s < 3 else GREEN, z=4)
    if s == 2: [c.mark(x, y, 'fff0f4', 2, 2) for x, y in ((8, 22), (16, 20), (12, 26))]
    if s == 3:
        for x, y in ((6.4, 24), (11, 27), (16, 25.4), (20, 22.6), (13, 19.5)): c.lump(z=8, tex=lambda u, v: .8 if int(v) % 2 else -.3).limb(BEAN, (x, y - 2.4, .9), (x + .5, y + .4, 1.4), (x - .3, y + 3.2, .8))


def catnip(c, s):
    n = (0, 3, 5, 5)[s]; tall = (0, 9, 14, 16)[s]
    for i in range(n):
        k = (i - (n - 1) / 2) / max(1, (n - 1) / 2); x, h = MID + k * 4.4, tall - abs(k) * 4; X = x + k * 2.4; c.lump(z=-2).limb(SAGE, (x, G, .9), (X, G - h, .7))
        for j in range(int(h / 3.2)): y = G - 1.5 - j * 3; q = x + (X - x) * j * 3 / h; leaf(c, q, y, 3.4, 205 if (i + j) % 2 else -25, 1.5, SAGE, z=j % 2 + i % 3)
        if s == 3 or s == 2 and i % 2 == 0:
            g = c.lump(z=6, tex=lambda u, v: .9 if (int(u) + int(v)) % 2 else -.5); g.limb(VIOLET, (X, G - h + 1.4, 1.9), (X + k * .6, G - h - (4.4 if s == 3 else 2), .9))


def grape(c, s):
    top = (0, 22, 13, 12)[s]
    for x in (4.5, 21.5): c.lump(z=-5).limb(TWIG, (x, G, 1.2), (x, top - 1, 1.1))
    if s > 1: c.lump(z=-5).limb(TWIG, (4.5, top + 1, .9), (21.5, top + 1, .9))
    c.lump(z=-1).limb(TWIG, (MID, G, 1.5), (MID - 1.6, G - 6, 1.2), (MID + 1, top + 2, 1))
    for i, (x, y, a) in enumerate(((13, 27, 200), (13, 25, -15), (12, 23, 170), (14, 22, 10), (9, 15, 190), (16, 15, -10), (13, 13, 250), (6, 17, 120), (20, 17, 60), (11, 17, 100), (17, 19, 70))):
        if y >= top: leaf(c, x, y, 5.6, a, 3.1, GREEN if i % 2 else LIME, z=i % 3)
    if s == 3:
        for x, y in ((8, 19), (18.4, 21)):
            for j, (u, v) in enumerate(((-2.4, 0), (0, -.5), (2.4, 0), (-1.3, 2.4), (1.3, 2.4), (0, 5), (0, 1.6))): c.lump(z=7 + j * .3, gloss=1).ball(GRAPE, x + u, y + v, 1.5)


def chili(c, s):
    top = (0, 23, 17, 16)[s]; c.lump(z=-2).limb(GREEN, (MID, G, 1.1), (MID, top + 2, .8))
    for i, (x, y, a) in enumerate(((13, 31, 205), (13, 31, -25), (13, 27, 190), (13, 27, -10), (13, 23, 210), (13, 23, -30), (13, 20, 235), (13, 20, -55), (13, 18, 270))):
        if y > top: leaf(c, x, y, 7.4 - i * .35, a, 1.9, DEEP, z=i % 2)
    if s == 2: [c.mark(x, y, 'ffffff', 2, 2) for x, y in ((8, 25), (17, 23), (13, 19))]
    if s == 3:
        for x, y, d in ((6.6, 23, -1), (10, 26.4, -.4), (15.6, 26, .5), (19.2, 22.4, 1), (13, 19.6, .3)): c.lump(z=7, gloss=.8).limb(CHILI, (x, y - 1.6, 1.45), (x + d * .4, y + 1.6, 1.3), (x + d * 1.8, y + 4.4, .5)); c.mark(x - 1, y - 3, '3b7d3c', 2, 1)


def bellpepper(c, s):
    r = (0, 4.4, 6, 6.4)[s]; c.lump(z=-3).limb(GREEN, (MID, G, 1.4), (MID, G - r, 1)); bush(c, DEEP, [(MID - r * .6, G - r * 1.25, r * .72), (MID + r * .6, G - r * 1.25, r * .72), (MID, G - r * 1.9, r * .8)], amp=.6, seed=7)
    for x, y, a in ((MID - 3, G - r * 1.5, 195), (MID + 3, G - r * 1.5, -15), (MID - 1, G - r * 2.2, 235), (MID + 1, G - r * 2.2, -55)): leaf(c, x, y, r * .95, a, r * .45, GREEN, z=3)
    if s == 2: [c.lump(z=6).ball(LIME, x, y, 1.8, 2.1) for x, y in ((8, 24), (17, 26))]
    if s == 3:
        for x, y, ramp in ((7.6, 26, tones('d8302a')), (18.6, 25.4, GOLDEN), (13.2, 28.4, tones('e0641e'))):
            g = c.lump(z=8, gloss=.8, tex=lambda u, v, x=x: -.6 if abs(u - x) < .6 else 0); g.ball(ramp, x - 1.2, y, 2.2, 3); g.ball(ramp, x + 1.2, y, 2.2, 3); c.mark(x - 1, y - 4, '2c6c42', 2, 2); c.mark(x - 2, y - 2, 'ffffff')


def lettuce(c, s):
    r = (0, 4.2, 6.4, 8)[s]
    for ring, (n, k, ramp, z) in enumerate(((9, 1, GREEN, -2), (8, .8, LIME, 1), (6, .55, LIME, 4))):
        for i in range(n):
            a = math.pi * 2 * (i + ring * .5) / n; x, y = MID + math.cos(a) * r * k * .72, G - r * .72 + math.sin(a) * r * k * .5
            c.lump(z=z + math.sin(a) * 2, tex=lambda u, v: .8 if (int(u * 1.2) + int(v * 1.4)) % 3 == 0 else -.1).ball(ramp, x, y, r * .36, r * .33)
    if s == 3: c.lump(z=7, tex=fur(.8, 60, 3, 1.4, 5)).ball(['4c7a2a', '7cb036', 'a9d94c', 'd2f07c', 'eeffa8', 'ffffe0'], MID, G - 6.8, 4.2, 3.9)


def apple(c, s):
    top = (0, 23, 13, 12)[s]; c.lump(z=-2).limb(TWIG, (MID, G, 1.9), (MID - .4, G - 5, 1.4), (MID + .3, top + 4, 1.1)); c.lump(z=-2).limb(TWIG, (MID, G - 5, 1), (MID + 4, top + 7, .8))
    if s == 1: bush(c, GREEN, [(MID, 22, 4.4, 3.6), (MID - 2, 24, 3), (MID + 3, 24, 3)], seed=9); return
    bush(c, GREEN if s == 2 else DEEP, [(MID - 5, 20, 5.4, 5), (MID + 5, 20, 5.6, 5), (MID, 15.5, 6.6, 5.6), (MID, 21, 6, 4.6)], seed=11, amp=1.1)
    if s == 2: [c.mark(x, y, q, 2, 2) for x, y, q in ((6, 18, 'ffd8e4'), (12, 13, 'ffffff'), (18, 17, 'ffd8e4'), (10, 22, 'ffffff'), (16, 22, 'ffc0d4'))]
    if s == 3:
        for x, y in ((7, 21), (12.4, 16.4), (18.6, 20.6), (13, 23)): fruit(c, APPLE, x, y, 2.6, z=9, cap='4a2c28')


def magicfruit(c, s):
    top = (0, 23, 15, 14)[s]; c.lump().limb(VIOLET, *[(MID + math.sin(i * .75) * 2.2, G - i * 1.6, 1.3 - i * .04) for i in range(int((G - top) / 1.6) + 1)])
    for i, (x, y, a) in enumerate(((12, 31, 200), (14, 30, -20), (12, 26, 215), (15, 24, -30), (12, 21, 200), (15, 19, -15))):
        if y > top + 1: leaf(c, x, y, 6.6, a, 2.2, MAGIC if i % 2 else VIOLET, z=i % 2)
    if s == 2: c.lump(z=6, gloss=1).ball(VIOLET, MID, 14, 2.6, 3); lamp(MID, 14, 16, 'v')
    if s == 3:
        c.lump(z=8, gloss=1.2).ball(MAGIC, MID, 11, 4.4, 4.2); c.lump(z=14).slab(GOLDEN, [(MID + math.cos(q * math.pi / 5 - math.pi / 2) * (3 if q % 2 == 0 else 1.2), 11 + math.sin(q * math.pi / 5 - math.pi / 2) * (3 if q % 2 == 0 else 1.2)) for q in range(10)])
        for x, y in ((5, 8), (20, 6), (21, 15), (4, 17)): c.mark(x, y, 'ffffff'); c.mark(x, y + 1, '9cd8ff')
        lamp(MID, 11, 34, 'v')


PLANTS = dict(Grass=grass, Cucumber=cucumber, Tomato=tomato, RedBean=redbean, Catnip=catnip, Grape=grape, Chili=chili, BellPepper=bellpepper, Lettuce=lettuce, Apple=apple, MagicFruit=magicfruit)
SPROUT = dict(Grass=DEW, Cucumber=GREEN, Tomato=DEEP, RedBean=LIME, Catnip=SAGE, Grape=LIME, Chili=DEEP, BellPepper=GREEN, Lettuce=LIME, Apple=GREEN, MagicFruit=MAGIC)

# Each crop falls ill in its own way: how the mould shows, its colours from dark to light, and the caps that come up round the stem.
SICK = dict(
    Grass=('dots', ('8a3a14', 'e07a22', 'ffb84a'), 'e07a22'),              # orange rust along the blades
    Cucumber=('powder', ('b4bcb4', 'dfe4da', 'ffffff'), 'dfe4da'),         # white powdery mildew
    Tomato=('patch', ('32201a', '5e3a24', 'a8864a'), '8a5a34'),            # brown late blight
    RedBean=('halo', ('6a1e18', 'b04422', 'f0d04a'), 'b04422'),            # bean rust, red spots in yellow rings
    Catnip=('patch', ('1e1626', '3c2c48', '7c6a84'), '4c3a5c'),            # black leaf spot
    Grape=('fuzz', ('6e7484', 'a4aabc', 'dce2ee'), 'a4aabc'),              # grey downy mould on the bunches
    Chili=('ring', ('1c121a', '3c2226', 'f0a07c'), 'c86a4c'),              # black sunken rings
    BellPepper=('fuzz', ('5a5448', '948a76', 'cfc6ae'), '948a76'),         # brown-grey mould
    Lettuce=('powder', ('8a7a4a', 'e8e6d4', 'ffffff'), 'f4f0e0'),          # cottony white rot
    Apple=('ring', ('24260e', '4a4a1c', 'c87c2c'), 'c87c2c'),              # olive scab with an orange rim
    MagicFruit=('glow', ('6a1c9c', 'd05cf0', '8cffe0'), 'd05cf0'),         # violet spores that shine
)


def cap(x, y, col, r=2):
    """A small toadstool, foot at (x, y)."""
    t = tones(col); b(x, y - r, 1, r + 1, 'f0e4cc'); b(x + (r > 2), y - r, 1, r + 1, 'c8b69c'); b(x - r + 1, y - r - 2, r * 2 - 1, 1, t[4]); b(x - r, y - r - 1, r * 2 + 1, 1, t[3]); b(x - r, y - r, r * 2 + 1, 1, t[2]); b(x - r + 1, y - r - 2, 1, 1, t[5])


def infect(crop, spreading, seed):
    """Paints the crop's own fungus over the plant that is in the kit."""
    kind, (lo, mid_, hi_), mushroom = SICK[crop]; dice = random.Random(seed); im = kit.im
    if spreading:                                                 # the plant hangs its head
        src = im.load(); out = Image.new('RGBA', im.size); q = out.load()
        for y in range(H):
            for x in range(W):
                up = (G - y) / .84; e = round(G - up); a = round(x - (max(0, up) / 20) ** 2 * 2.6)
                if 0 <= a < W and 0 <= e < H and src[a, e][3]: q[x, y] = src[a, e]
        im.paste(out, (0, 0))
    p = im.load(); body = [(x, y) for y in range(H) for x in range(W) if p[x, y][3] > 200]
    if not body: return
    rgb = lambda h: tuple(bytes.fromhex(h)) + (255,); fade = .34 if spreading else .12
    for x, y in body:                                             # sickly: the green goes yellow and dull
        r, g, b_, _ = p[x, y]; v = .3 * r + .59 * g + .11 * b_; t = (v * 1.12, v * 1.0, v * .62); p[x, y] = tuple(min(255, round(a + (z - a) * fade)) for a, z in zip((r, g, b_), t)) + (255,)
    n = max(2, round(len(body) / (22 if spreading else 48))); solid = set(body); spots = [dice.choice(body) for _ in range(n)]
    put = lambda x, y, col, out=False: ((x, y) in solid or out and 0 <= x < W and 0 <= y < H) and p.__setitem__((x, y), rgb(col))
    for i, (x, y) in enumerate(spots):
        big = spreading and i % 2 == 0
        if kind == 'dots':
            for k in range(3 if big else 2): put(x, y - k * 2, mid_); put(x, y - k * 2 + 1, lo); put(x + 1, y - k * 2, hi_)
        elif kind == 'powder':
            r = 3 if big else 2
            for u in range(-r, r + 1):
                for v in range(-r, r + 1):
                    d = u * u + v * v
                    if d <= r * r and dice.random() < 1.15 - d / (r * r) * .7: put(x + u, y + v, hi_ if u + v < 0 else mid_ if dice.random() < .8 else lo)
        elif kind == 'patch':
            r = 2.3 if big else 1.5
            for u in range(-3, 4):
                for v in range(-3, 4):
                    d = math.hypot(u, v) + dice.random() * .8
                    if d <= r: put(x + u, y + v, lo if d < r * .5 else mid_)
                    elif d <= r + .8: put(x + u, y + v, hi_)
        elif kind == 'halo':
            for u, v in ((0, -1), (0, 1), (-1, 0), (1, 0)) + (((1, 1), (-1, -1), (1, -1), (-1, 1)) if big else ()): put(x + u, y + v, hi_)
            put(x, y, lo if i % 3 else mid_)
        elif kind == 'ring':
            for u in range(-2, 3):
                for v in range(-2, 3):
                    d = max(abs(u), abs(v)) if big else abs(u) + abs(v)
                    if d <= 1: put(x + u, y + v, lo if d else hi_)
                    elif d == 2 and big and abs(u) + abs(v) < 4: put(x + u, y + v, mid_)
        elif kind == 'fuzz':
            r = 3 if big else 2
            for u in range(-r - 1, r + 2):
                for v in range(-r - 1, r + 2):
                    d = math.hypot(u, v)
                    if d <= r and dice.random() < .85: put(x + u, y + v, hi_ if u + v < -1 else mid_ if u + v < 2 else lo)
                    elif d <= r + 1.2 and dice.random() < .4: put(x + u, y + v, mid_, True)
        else:
            put(x, y, hi_); [put(x + u, y + v, mid_) for u, v in ((0, 1), (1, 0), (0, -1), (-1, 0))]
            if big: put(x + 1, y + 1, lo); put(x - 1, y - 1, lo)
    for x, r in ((5, 2), (20, 2), (17, 1), (9, 1)) if spreading else ((20, 1),): cap(x, G + 2, mushroom, r)
    if spreading:                                                 # spores in the air
        top = min(y for _, y in body)
        for _ in range(6): x, y = dice.randrange(2, W - 2), dice.randrange(max(1, top - 4), G - 6); (x, y) not in solid and p.__setitem__((x, y), rgb(hi_))
    if kind == 'glow': lamp(MID, G - 10, 26 if spreading else 18, 'v')


# How each crop comes out of the ground, as (across, down, shade): no two look alike.
STALK = lambda h, k=2: [(0, -i, k) for i in range(h)]
SEEDLING = {
    'Grass': [(u + (v > 3) * (1 if u > 0 else -1), -v, 2 + v * 3 // h) for u, h in ((-3, 3), (-1, 6), (1, 4), (3, 6)) for v in range(h)],
    'Cucumber': STALK(3) + [(u, v, k) for u, v, k in ((-3, -4, 3), (-2, -4, 4), (-1, -4, 4), (-3, -3, 3), (-2, -3, 3), (-1, -3, 2), (1, -4, 4), (2, -4, 5), (3, -4, 4), (1, -3, 2), (2, -3, 3), (3, -3, 3))],
    'Tomato': STALK(5) + [(-1, -4, 3), (-2, -5, 4), (-3, -5, 3), (1, -4, 4), (2, -5, 5), (3, -5, 4), (0, -6, 5), (-1, -2, 3), (1, -2, 3)],
    'RedBean': STALK(3) + [(0, -3, 3), (1, -4, 3), (-1, -4, 3), (2, -5, 4), (2, -4, 4), (-2, -5, 5), (-2, -4, 4), (0, 0, 0), (-1, 0, 1)],
    'Catnip': STALK(4, 3) + [(-1, -1, 3), (1, -1, 4), (-1, -3, 4), (1, -3, 5), (0, -5, 5), (0, -4, 4)],
    'Grape': [(-2, -i, 1) for i in range(8)] + STALK(4) + [(1, -4, 4), (2, -4, 5), (1, -3, 3), (2, -3, 3), (-1, -5, 4), (0, -5, 5)],
    'Chili': STALK(6) + [(-1, -5, 3), (-2, -4, 4), (1, -5, 4), (2, -4, 5), (0, -7, 4)],
    'BellPepper': STALK(4) + [(u, v, k) for u, v, k in ((-2, -5, 4), (-1, -5, 5), (0, -5, 4), (1, -5, 5), (2, -5, 4), (-1, -4, 3), (1, -4, 3), (0, -6, 5))],
    'Lettuce': [(u, v, k) for u, v, k in ((-3, -1, 3), (-2, -2, 4), (-1, -1, 4), (0, -2, 5), (1, -1, 4), (2, -2, 5), (3, -1, 3), (-1, 0, 3), (0, 0, 3), (1, 0, 3), (0, -1, 4))],
    'Apple': [(0, -i, 1) for i in range(7)] + [(1, -6, 4), (2, -7, 5), (-1, -5, 3), (-2, -6, 4), (1, -3, 4), (0, -7, 4)],
    'MagicFruit': STALK(4, 3) + [(-1, -4, 4), (1, -4, 4), (-1, -5, 5), (1, -5, 5), (0, -6, 5), (0, -4, 3), (-2, -5, 4), (2, -5, 4)],
}


def soil():
    def bed(name, cols, tufts=False):
        begin(16, 16); lo, md, up, rim = cols; kit.d.rounded_rectangle((0, 1, 15, 15), radius=3, fill=c(lo)); kit.d.rounded_rectangle((1, 1, 14, 13), radius=3, fill=c(md))
        for y in (2, 6, 10):
            b(2, y, 12, 1, up); b(2, y + 1, 12, 1, md); b(2, y + 2, 12, 1, lo)
            for _ in range(3): b(R(2, 13), y + R(0, 1), 1, 1, rim)
        for x, y in ((0, 4), (15, 9), (3, 15), (11, 15), (6, 0), (13, 1)): b(x, y, 1, 1, up)
        if tufts:
            for x, y in ((3, 6), (9, 4), (12, 10), (5, 12)): b(x, y - 2, 1, 3, '6f9f45'); b(x + 1, y - 1, 1, 2, '4d7d3c')
        keep(name, 8, 16)
    bed('soil_dry', ('5c3826', '84553a', 'a87249', 'c8935f')); bed('soil_wet', ('38222a', '553434', '6e463c', '8a6350')); bed('soil_bare', ('5c3826', '84553a', 'a87249', 'c8935f'), True)


def make_crops():
    soil()
    for n, (crop, grow) in enumerate(PLANTS.items()):
        def base(s):
            c = Clay(W, H); shade(MID, G, (7, 6, 8, 9)[s], (3, 1.8, 1.8, 1.8)[s])
            if s == 0:
                t = SPROUT[crop]
                for x, y in ((7, G - 2), (13, G + 1), (19, G - 3)): [c.mark(x + u, y + v, t[k]) for u, v, k in SEEDLING[crop]]
            else: grow(c, s)
            c.fire()
        for s in range(4):
            base(s); keep(f'crop_{crop}_{s}', MID, G + 1)
            for bad, tag in ((False, 'a'), (True, 'b')): base(s); infect(crop, bad, n * 100 + s * 10 + bad); keep(f'crop_{crop}_{s}{tag}', MID, G + 1)
        base(2); p = kit.im.load()                                # parched: brown, bent, thin
        src = kit.im.copy().load(); begin(W, H); q = kit.im.load()
        for y in range(H):
            for x in range(W):
                up = (G - y) / .72; e, a = round(G - up), round(x - (max(0, up) / 18) ** 2 * 4)
                if 0 <= a < W and 0 <= e < H and src[a, e][3]:
                    r, g, b_, al = src[a, e]; v = .3 * r + .59 * g + .11 * b_; q[x, y] = (min(255, round(v * 1.18 + 12)), round(v * .92), round(v * .52), al)
        keep(f'crop_{crop}_dry', MID, G + 1)
