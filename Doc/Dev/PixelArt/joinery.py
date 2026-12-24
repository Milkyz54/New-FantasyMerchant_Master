"""What rooms are made of: painted timber, stone, cloth, glass and greenery, the small goods that stand on shelves, and the warm light that
falls on it all. rooms.py and furniture.py build with it. Light comes from the top left, as everywhere in the game."""
import math, random
from kit import *
from clay import noise
from tudor import OAK, PLASTER, ROCK, SHINGLE, STRAW, tone
import kit

DARK = ['140a0c', '26120f', '3e2016', '5a3220', '7a482c', 'a06a42']; PINE = ['3a2010', '633a1c', '91592c', 'bb7f42', 'dca662', 'f4cf90']; REDWOOD = ['280c0c', '481812', '6e281a', '943e26', 'b85c38', 'dc8a58']
WHITEWOOD = ['584a50', '8a7a7c', 'b8a8a0', 'dccfc0', 'f2e8d8', 'fffaf0']; GREYWOOD = ['26242e', '403e4a', '605e68', '848088', 'a8a4a6', 'd0ccc4']
RED = ['2e0812', '541020', '862030', 'b43a3c', 'd8604c', 'f49a74']; ROSE = ['4a1430', '7c2848', 'b04a68', 'd87890', 'f2a8b4', 'ffdce0']; GOLD = ['4a240c', '804814', 'b87420', 'e8a834', 'fcd668', 'fff6c0']; ORANGE = ['4e1a08', '8a340c', 'c85814', 'f08428', 'ffb450', 'ffe4a0']
GREEN = ['0e2414', '1c4020', '346430', '588c3c', '8cb850', 'cce488']; TEAL = ['08242c', '10424a', '1c686c', '34948c', '68c4ac', 'b8f0d4']; BLUE = ['101a3c', '1c3264', '305492', '4c80bc', '80b4dc', 'c4e8f6']; VIOLET = ['1c0e34', '341c5c', '56348c', '8058b8', 'b08cdc', 'e4ccfa']
STEEL = ['14161e', '2c303e', '4c5264', '747c8e', 'a6aeba', 'e4eaee']; BRASS = ['34180a', '66360e', '9c5e18', 'cc902c', 'f0c458', 'fff2b4']; COPPER = ['34100c', '682414', '9c4420', 'cc6c34', 'f0a060', 'ffdcac']; CREAM = ['6a4c40', '9c7a60', 'ccac84', 'ecd4a8', 'fcf0d0', 'fffdf0']
LINEN = ['5c5464', '8c8490', 'bcb4b8', 'e0dad6', 'f6f2ea', 'ffffff']; BLACK = ['08080e', '12121c', '20202e', '343446', '505066', '80809a']; GLASS = ['2c4a5a', '4c7888', '7cacb4', 'aed8d8', 'dcf6f0', 'ffffff']; SKINS = ['3a2018', '6a3c28', '9a6240', 'c88c60', 'e8b888', 'fce0bc']
CLOTHS = dict(red=RED, rose=ROSE, gold=GOLD, orange=ORANGE, green=GREEN, teal=TEAL, blue=BLUE, violet=VIOLET, cream=CREAM, linen=LINEN, black=BLACK)
MANY = (RED, TEAL, GOLD, BLUE, GREEN, VIOLET, ROSE, ORANGE)


# ---- faces and bodies ------------------------------------------------------------------------------------------------------------------
def face(x, y, w, h, fn):
    """fn(a, e) gives the colour of a pixel of its own, or nothing."""
    px = kit.im.load(); W, H = kit.im.size; x, y = round(x), round(y)
    for e in range(max(0, -y), min(round(h), H - y)):
        for a in range(max(0, -x), min(round(w), W - x)):
            q = fn(a, e)
            if q: px[x + a, y + e] = q


def timber(x, y, w, h, ramp=OAK, up=0.0, lying=None, line=True, seed=0):
    """A squared piece of wood: grain along it, light on the upper and left arris."""
    w, h = round(w), round(h); lying = w >= h if lying is None else lying; s = seed + round(x) * .37 + round(y) * .73
    def at(a, e):
        if line and (a in (0, w - 1) or e in (0, h - 1)): return tone(ramp, .15)
        i = 1 if line else 0; u, v = (a, e) if lying else (e, a); k = 2.5 + up + (noise(u / 9 + s, v * .8, 3) - .5) * 1.5 + (noise(u / 2.5, v * 1.1 + s, 5) - .5) * .6
        if e == i or (a == i and w > 3): k += 1.2
        if e == h - 1 - i or (a == w - 1 - i and w > 3): k -= 1.0
        return tone(ramp, k)
    face(x, y, w, h, at)


def planked(x, y, w, h, ramp=OAK, wide=6, up=0.0, lying=False, seed=0, line=True):
    """Boards side by side, each of its own tone, with a dark gap."""
    w, h = round(w), round(h)
    def at(a, e):
        if line and (a in (0, w - 1) or e in (0, h - 1)): return tone(ramp, .15)
        u, v = (e, a) if lying else (a, e); i, f = divmod(int(u), wide); k = 2.6 + up + (noise(i * 3.7 + seed, 1.3, 2) - .5) * 1.5 + (noise(u * .9, v / 8 + i * 5 + seed, 4) - .5) * 1.4
        return tone(ramp, .8 if f == 0 else k + (1.0 if f == 1 else -.6 if f == wide - 1 else 0) + (.8 if e == 1 else 0))
    face(x, y, w, h, at)


def ball(cx, cy, rx, ry, ramp, up=0.0, rough=.5, line=True, gloss=False):
    """A round thing."""
    x0, y0 = math.floor(cx - rx), math.floor(cy - ry); s = cx * 1.3 + cy
    def at(a, e):
        u, v = (x0 + a + .5 - cx) / rx, (y0 + e + .5 - cy) / ry; d = u * u + v * v
        if d > 1: return None
        if line and d > (1 - 1.15 / max(rx, ry)) ** 2 and u + v > -.55: return tone(ramp, .3)
        n = math.sqrt(max(0, 1 - d)); k = 1.2 + 1.5 * n - 1.25 * u - 1.75 * v * .9 + (noise((x0 + a) * .6 + s, (y0 + e) * .6, 6) - .5) * rough + up; return tone(ramp, 5 if gloss and (u + .38) ** 2 + (v + .45) ** 2 < .035 else k)
    face(x0, y0, math.ceil(rx * 2) + 2, math.ceil(ry * 2) + 2, at)


def tube(x, y, w, h, ramp, up=0.0, line=True, rough=.4, flare=None):
    """Something round that stands: a jar, a leg, a trunk. flare(t) widens it on its way down."""
    s = x * 1.7 + y; W = round(w * 1.8) + 4; x0 = round(x + w / 2 - W / 2)
    def at(a, e):
        half = w / 2 * (flare(e / max(1, h - 1)) if flare else 1); u = (x0 + a + .5 - x - w / 2) / half
        if abs(u) > 1: return None
        if line and (half * (1 - abs(u)) < 1 or e == h - 1): return tone(ramp, .3)
        return tone(ramp, 3.0 - 1.7 * u - (1.3 * max(0, -u - .55)) + (noise((x0 + a) * .7 + s, e * .3, 7) - .5) * rough + up + (.7 if e == 0 else 0))
    face(x0, y, W, h, at)


def cushion(x, y, w, h, ramp, up=0.0, tuft=False, seed=0, line=True):
    """Stuffed cloth: soft in the middle, dark in its seams."""
    w, h = round(w), round(h)
    def at(a, e):
        u, v = (a + .5) / w * 2 - 1, (e + .5) / h * 2 - 1
        if abs(u) ** 5 + abs(v) ** 5 > 1.02: return None
        if line and (a in (0, w - 1) or e in (0, h - 1) or abs(u) ** 5 + abs(v) ** 5 > .8 - .0 * w and (w - abs(2 * a + 1 - w) < 5 and h - abs(2 * e + 1 - h) < 5)): return tone(ramp, .4)
        k = 3.2 - 1.0 * v - .6 * u - 1.1 * max(abs(u), abs(v)) ** 4 + (noise(a * .35 + seed, e * .5, 8) - .5) * .8 + up
        if tuft and w > 12: d = min(math.hypot(a - w * q, e - h * .5) for q in (.28, .72)); k -= 1.8 if d < 1 else .8 if d < 2.4 else 0
        return tone(ramp, k)
    face(x, y, w, h, at)


def drape(x, y, w, h, ramp, folds=5.0, up=0.0, hem=None, gather=0.0, seed=0):
    """Hanging cloth. gather pulls it to one side further down: -1 left, 1 right."""
    w, h = round(w), round(h)
    def at(a, e):
        t = e / max(1, h - 1); pull = 1 - abs(gather) * .72 * math.sin(min(1, t * 1.5) * math.pi / 2) ** 2 * (1 if t < .66 else 1 - (t - .66) * 1.0); q = a if gather <= 0 else w - 1 - a
        if q > w * pull: return None
        u = q / max(1, w * pull); k = 2.6 + 1.5 * math.sin(u * w / folds * math.tau + noise(u * 3, t * 2, seed) * 2.4) + (noise(a * .4, e * .15, seed) - .5) * .8 - .5 * t + up + (.9 if e == 0 else 0)
        if hem and h - 4 <= e < h - 1: return tone(hem, k + .3)
        return tone(ramp, k if u * w * pull > .8 and u < .99 else .5)
    face(x, y, w, h, at)


def leaves(x, y, rx, ry, n, ramp=GREEN, seed=0, blooms=None, size=2.6):
    """A bush made of single leaves, light on top."""
    dice = random.Random(seed * 31 + 7); spots = sorted(((dice.gauss(0, .42), dice.gauss(0, .42)) for _ in range(n)), key=lambda q: -q[1])
    for i, (u, v) in enumerate(spots):
        if u * u + v * v > 1.1: continue
        X, Y, a = x + u * rx, y + v * ry, dice.uniform(0, math.pi); k = 2.4 - v * 1.6 - u * .7 + dice.uniform(-.7, .7); L = size * dice.uniform(.7, 1.2)
        ux, uy = math.cos(a) * L, -abs(math.sin(a)) * L; put(X + 1, Y + 1, ramp, .4); put(X, Y + 1, ramp, k - 1.6)
        for t in (0, .34, .67, 1): put(X + ux * t, Y + uy * t, ramp, k + t * .9); t in (.34, .67) and put(X + ux * t + (1 if abs(uy) > abs(ux) else 0), Y + uy * t + (0 if abs(uy) > abs(ux) else 1), ramp, k - .6)
    if blooms:
        for i in range(max(3, n // 9)):
            u, v = dice.uniform(-.8, .8), dice.uniform(-.85, .5); c_ = blooms[i % len(blooms)]; X, Y = x + u * rx, y + v * ry
            for a, e, k in ((-1, 0, 3.6), (1, 0, 2.8), (0, -1, 4.4), (0, 1, 2.2), (0, 0, 5)): put(X + a, Y + e, c_, k)


def put(x, y, ramp, k):
    x, y = round(x), round(y)
    if 0 <= x < kit.im.width and 0 <= y < kit.im.height: kit.im.putpixel((x, y), tone(ramp, k))


def seam(pts, ramp, k=3.0, w=1): kit.d.line([(round(x), round(y)) for x, y in pts], fill=tone(ramp, k), width=w)


# ---- small goods. Each stands on g with its left edge at x and tells how wide it is -----------------------------------------------------
def jar(x, g, dice, ramp=None, h=None, lid=OAK):
    h = h or dice.choice((8, 9, 11)); ramp = ramp or dice.choice(MANY); tube(x, g - h + 2, 7, h - 2, ramp, .4); face(x + 1, g - h + 2, 5, 2, lambda a, e: tone(GLASS, 3.6 - a * .3)); put(x + 2, g - h + 5, GLASS, 5); put(x + 2, g - h + 6, GLASS, 4.4); b(x + 1, g - h, 5, 2, lid[1]); b(x + 1, g - h, 4, 1, lid[4]); b(x + 2, g - 4, 4, 2, CREAM[4]); return 8


def bottle(x, g, dice, ramp=None):
    h = dice.choice((11, 12, 14)); ramp = ramp or dice.choice((GREEN, BLUE, RED, VIOLET, TEAL, ORANGE)); tube(x, g - h + 5, 6, h - 5, ramp); b(x + 2, g - h + 1, 2, 5, ramp[2]); b(x + 2, g - h + 1, 1, 5, ramp[4]); b(x + 2, g - h, 2, 1, OAK[4]); put(x + 1, g - h + 7, ramp, 5); b(x + 1, g - 5, 4, 2, CREAM[3]); return 7


def phial(x, g, dice, ramp=None):
    ramp = ramp or dice.choice((GREEN, VIOLET, ROSE, TEAL, ORANGE, BLUE)); ball(x + 3.5, g - 4, 3.6, 3.8, ramp, .5, gloss=True); b(x + 2, g - 10, 3, 3, GLASS[2]); b(x + 2, g - 10, 1, 3, GLASS[4]); b(x + 2, g - 11, 3, 1, OAK[4]); return 8


def books(x, g, dice, wide=None):
    n = wide or dice.randint(9, 16); X = x
    while X < x + n:
        w, h, c_ = dice.choice((2, 3, 3, 4)), dice.randint(8, 12), dice.choice(MANY + (OAK, CREAM)); b(X, g - h, w, h, c_[2]); b(X, g - h, 1, h, c_[4]); b(X + w - 1, g - h, 1, h, c_[1]); b(X, g - h, w, 1, c_[4]); w > 2 and (b(X, g - h + 2, w, 1, GOLD[3]), b(X, g - 3, w, 1, GOLD[3])); X += w
    return X - x + 1


def packet(x, g, dice):
    c_ = dice.choice((ORANGE, RED, GOLD, ROSE, VIOLET, GREEN)); b(x, g - 10, 8, 10, CREAM[1]); b(x, g - 10, 7, 9, CREAM[4]); b(x, g - 10, 7, 2, c_[3]); ball(x + 3.5, g - 4, 2.4, 2.4, c_, .4, line=False); b(x + 3, g - 7, 2, 1, GREEN[4]); return 9


def sprout(x, g, dice, blooms=None):
    b(x + 1, g - 5, 6, 5, COPPER[1]); b(x + 1, g - 5, 5, 4, COPPER[3]); b(x, g - 6, 8, 2, COPPER[2]); b(x, g - 6, 7, 1, COPPER[5]); leaves(x + 4, g - 9, 4.4, 4, 16, seed=dice.randint(0, 999), blooms=blooms or dice.choice((None, (ROSE,), (GOLD,), (VIOLET,))), size=2.2); return 10


def loaf(x, g, dice): ball(x + 6, g - 3.4, 6, 3.6, PINE, .3); [seam([(x + q, g - 6), (x + q + 1, g - 4)], PINE, 5) for q in (3, 6, 9)]; return 13


def cupcake(x, g, dice): c_ = dice.choice((ROSE, CREAM, TEAL, VIOLET)); b(x + 1, g - 4, 6, 4, COPPER[1]); [b(x + 1 + q, g - 4, 1, 4, COPPER[4]) for q in (0, 2, 4)]; ball(x + 4, g - 6, 4, 3, c_, .8); ball(x + 4, g - 9, 2.6, 2.2, c_, 1.0, line=False); b(x + 3, g - 12, 2, 2, RED[3]); b(x + 3, g - 12, 1, 1, RED[5]); return 9


def cake(x, g, dice, ramp=None, w=15):
    c_ = ramp or dice.choice((ROSE, CREAM, REDWOOD, GREEN)); b(x - 1, g - 1, w + 2, 1, LINEN[2]); tube(x, g - 8, w, 7, c_, .5); face(x + 1, g - 9, w - 2, 2, lambda a, e: tone(LINEN, 4.6 - a * .06)); [b(x + 1 + i, g - 7, 1, dice.randint(1, 3), LINEN[4]) for i in range(0, w - 2, 2)]; b(x + 1, g - 4, w - 2, 1, GOLD[4]); [ball(x + 3 + i * 4, g - 10, 1.6, 1.6, RED, .8, line=False) for i in range(w // 4)]; return w + 2


def ingots(x, g, dice, ramp=None):
    c_ = ramp or dice.choice((GOLD, STEEL, COPPER))
    for i, (a, e) in enumerate(((0, 0), (8, 0), (4, 4))): b(x + a, g - 4 - e, 8, 4, c_[0]); b(x + a + 1, g - 4 - e, 6, 3, c_[3]); b(x + a + 1, g - 4 - e, 6, 1, c_[5]); b(x + a + 6, g - 3 - e, 1, 2, c_[2])
    return 17


def ore(x, g, dice, ramp=None):
    c_ = ramp or dice.choice((GOLD, TEAL, VIOLET, COPPER, BLUE)); ball(x + 5, g - 4, 5.4, 4.4, STEEL, -.4, 1.4)
    for _ in range(5): a, e = dice.randint(2, 7), dice.randint(2, 6); put(x + a, g - e, c_, 4); put(x + a + 1, g - e, c_, 5)
    return 12


def crystal(x, g, dice, ramp=None):
    c_ = ramp or dice.choice((VIOLET, TEAL, ROSE, BLUE))
    for a, h, lean in ((2, 7, -2), (8, 8, 2), (5, 12, 0)): kit.d.polygon([(x + a - 2, g), (x + a - 2 + lean, g - h + 3), (x + a + lean, g - h), (x + a + 2 + lean, g - h + 3), (x + a + 2, g)], fill=tone(c_, 1)); kit.d.polygon([(x + a - 1, g - 1), (x + a - 1 + lean, g - h + 3), (x + a + lean, g - h + 1), (x + a, g - 1)], fill=tone(c_, 4)); put(x + a + lean, g - h + 2, c_, 5)
    return 12


def fishbowl(x, g, dice, big=1.0):
    r = 6 * big; ball(x + r, g - r + 1, r, r, BLUE, 1.1, .3); face(x + 1, g - r * 1.6, r * 2 - 2, 1, lambda a, e: tone(GLASS, 5)); c_ = dice.choice((ORANGE, RED, GOLD)); X, Y = x + r + dice.randint(-1, 1), g - r + 1; b(X - 2, Y, 4, 2, c_[3]); b(X - 2, Y, 3, 1, c_[4]); b(X + 2, Y - 1, 1, 4, c_[2]); put(x + 3, g - r - 2, GLASS, 5); put(x + 3, g - r - 1, GLASS, 5); b(x + 3, g - 2, r * 2 - 6, 1, GOLD[2]); return round(r * 2 + 1)


def rope(x, g, dice):
    for i in range(3): kit.d.ellipse((x, g - 5 - i * 2, x + 11, g - 1 - i * 2), outline=tone(STRAW, 1.2)); kit.d.arc((x, g - 5 - i * 2, x + 10, g - 2 - i * 2), 0, 300, fill=tone(STRAW, 4 - i * .4))
    return 13


def basket(x, g, dice, fill=None, w=14):
    c_ = fill or dice.choice((ORANGE, RED, GREEN, GOLD)); [ball(x + 3 + i * 3.4 + (j % 2) * 1.6, g - 7 - j * 2.4, 2.4, 2.4, c_, .5) for j in range(2) for i in range((w - 3) // 4 + 1 - j)]
    face(x, g - 7, w, 7, lambda a, e: tone(STRAW, .4) if a in (0, w - 1) or e == 6 else tone(STRAW, 3.6 - a * .12 - (1.6 if (a // 2 + e // 2) % 2 else 0) + (1 if e == 0 else 0))); return w + 2


def coins(x, g, dice, n=3):
    for i in range(n):
        for j in range(dice.randint(2, 6)): X = x + i * 6 + dice.choice((0, 0, 1)); b(X, g - 2 - j * 2, 6, 2, GOLD[1]); b(X, g - 2 - j * 2, 5, 1, GOLD[4 + (j % 2)])
    return n * 6 + 2


def sack(x, g, dice, w=13, h=13, ramp=None, mark=None):
    c_ = ramp or CREAM; ball(x + w / 2, g - h * .42, w / 2, h * .46, c_, -.2, .9); kit.d.polygon([(x + w * .3, g - h * .7), (x + w * .22, g - h), (x + w * .5, g - h + 2), (x + w * .8, g - h), (x + w * .7, g - h * .7)], fill=tone(c_, 2.4)); b(x + w * .3, g - h * .75, w * .42, 2, RED[2]); b(x + w * .3, g - h * .75, w * .3, 1, RED[4]); mark and ball(x + w * .5, g - h * .36, 2.6, 2.6, mark, .4, line=False); return w + 1


def mug(x, g, dice): tube(x, g - 7, 6, 7, PINE); b(x + 6, g - 6, 2, 1, PINE[2]); b(x + 7, g - 5, 1, 3, PINE[2]); b(x + 6, g - 2, 2, 1, PINE[1]); b(x, g - 6, 6, 1, STEEL[4]); b(x, g - 2, 6, 1, STEEL[3]); ball(x + 3, g - 8, 3.6, 1.8, LINEN, 1, line=False); return 9


def keg(x, g, dice, r=6):
    ball(x + r, g - r, r, r, OAK, -.2, .8); ball(x + r, g - r, r - 2, r - 2, PINE, -.4, 1.0, line=False); [seam([(x + r + q, g - r * 1.7), (x + r + q, g - r * .3)], OAK, 1.4) for q in (-2, 1)]; b(x + r - 1, g - r + 1, 2, 2, BRASS[4]); return r * 2 + 1


def ring_case(x, g, dice): c_ = dice.choice((RED, BLUE, VIOLET)); b(x, g - 5, 9, 5, c_[1]); b(x, g - 5, 8, 4, c_[3]); b(x + 1, g - 9, 7, 4, c_[2]); b(x + 1, g - 9, 7, 1, c_[4]); b(x + 3, g - 6, 3, 1, GOLD[4]); put(x + 4, g - 7, GLASS, 5); put(x + 4, g - 8, BLUE, 5); return 11


def gift(x, g, dice): c_, r_ = dice.sample((RED, TEAL, GOLD, VIOLET, ROSE, BLUE), 2); w, h = dice.choice((8, 10)), dice.choice((7, 9)); b(x, g - h, w, h, c_[1]); b(x, g - h, w - 1, h - 1, c_[3]); b(x, g - h, w - 1, 1, c_[5]); b(x + w // 2 - 1, g - h, 2, h - 1, r_[4]); b(x, g - h // 2 - 1, w - 1, 1, r_[4]); [ball(x + w / 2 + q, g - h - 1, 2, 1.6, r_, .8, line=False) for q in (-2, 2)]; return w + 2


def bouquet(x, g, dice): kit.d.polygon([(x + 1, g - 8), (x + 9, g - 8), (x + 6, g), (x + 4, g)], fill=tone(LINEN, 3)); seam([(x + 2, g - 8), (x + 4, g - 1)], LINEN, 5); leaves(x + 5, g - 10, 6, 4, 14, seed=dice.randint(0, 999), blooms=dice.choice(((ROSE, LINEN), (RED, GOLD), (VIOLET, LINEN))), size=2); return 12


def orb(x, g, dice, r=5, ramp=VIOLET): b(x + 1, g - 3, r * 2 - 1, 3, BRASS[1]); b(x + 1, g - 3, r * 2 - 2, 1, BRASS[4]); ball(x + r, g - r - 2, r, r, ramp, .9, .9, gloss=True); return r * 2 + 2


def wax(x, g, dice, h=None):
    h = h or dice.choice((5, 7, 9)); b(x, g - h, 4, h, CREAM[1]); b(x, g - h, 3, h, CREAM[4]); b(x + 1, g - h, 1, h, CREAM[5]); b(x + 1, g - h - 1, 1, 1, OAK[0]); b(x + 1, g - h - 4, 2, 3, ORANGE[4]); b(x + 1, g - h - 5, 1, 2, GOLD[4]); b(x + 1, g - h - 3, 1, 2, GOLD[5]); b(x - 1, g - 1, 6, 1, BRASS[2]); lamp(x + 1, g - h - 3, 16, 'l'); return 7


def toy(x, g, dice): c_ = dice.choice((PINE, ROSE, BLUE, GREYWOOD, LINEN)); ball(x + 5, g - 4, 4.6, 4, c_, .2); [ball(x + 5 + q, g - 12, 1.8, 1.8, c_, .4) for q in (-3, 3)]; ball(x + 5, g - 9, 4, 3.6, c_, .5); b(x + 3, g - 10, 1, 1, OAK[0]); b(x + 6, g - 10, 1, 1, OAK[0]); b(x + 4, g - 8, 2, 1, OAK[0]); return 11


def feeder(x, g, dice): c_ = dice.choice((RED, BLUE, GREEN, GOLD)); b(x, g - 4, 11, 4, c_[1]); b(x, g - 4, 10, 3, c_[3]); b(x, g - 4, 10, 1, c_[5]); [b(x + 1 + i * 2, g - 6 + i % 2, 2, 2, PINE[2 + i % 3]) for i in range(4)]; return 13


def eggs(x, g, dice): b(x, g - 4, 13, 4, STRAW[1]); [b(x + i, g - 4 - (i % 3 == 0), 1, 3, STRAW[3 + i % 2]) for i in range(13)]; [ball(x + 3 + i * 3.4, g - 5, 2, 2.6, (CREAM, LINEN, PINE)[i % 3], .6) for i in range(3)]; return 15


def milk(x, g, dice): tube(x, g - 9, 6, 9, LINEN, .3); b(x + 1, g - 12, 4, 3, LINEN[2]); b(x + 1, g - 12, 3, 3, LINEN[4]); b(x + 1, g - 13, 4, 1, BLUE[3]); b(x + 1, g - 6, 4, 2, BLUE[4]); return 8


def bricks(x, g, dice):
    for j in range(3):
        for i in range(2 if j == 1 else 3 - (j == 2)): X = x + i * 6 + (3 if j == 1 else 0) + (3 if j == 2 else 0); b(X, g - 3 - j * 3, 6, 3, RED[1]); b(X, g - 3 - j * 3, 5, 2, COPPER[3 - (i + j) % 2]); b(X, g - 3 - j * 3, 5, 1, COPPER[4])
    return 20


def clock(x, g, dice): kit.d.polygon([(x, g), (x + 1, g - 10), (x + 5, g - 14), (x + 9, g - 10), (x + 10, g)], fill=tone(OAK, .4)); kit.d.polygon([(x + 1, g - 1), (x + 2, g - 9), (x + 5, g - 12), (x + 8, g - 9), (x + 9, g - 1)], fill=tone(REDWOOD, 3)); ball(x + 5, g - 6, 3, 3, CREAM, 1.2, line=False); seam([(x + 5, g - 8), (x + 5, g - 6), (x + 7, g - 6)], OAK, .4); return 12


def vase(x, g, dice): c_ = dice.choice((TEAL, RED, BLUE, VIOLET)); ball(x + 4, g - 4, 4, 4, c_, .4, gloss=True); b(x + 2, g - 9, 4, 2, c_[3]); leaves(x + 4, g - 12, 5, 3.4, 12, seed=dice.randint(0, 999), blooms=(dice.choice(MANY),), size=2); return 10


def shell(x, g, dice): c_ = dice.choice((ROSE, CREAM, ORANGE)); ball(x + 5, g - 3, 5, 3.6, c_, .6); [seam([(x + 5, g - 1), (x + 5 + q, g - 6)], c_, 1.6) for q in (-3, 0, 3)]; return 11


def lure(x, g, dice): c_ = dice.choice((RED, TEAL, GOLD, ORANGE)); b(x, g - 9, 10, 9, OAK[1]); b(x + 1, g - 8, 8, 7, CREAM[3]); ball(x + 5, g - 5, 3, 2, c_, .6); b(x + 8, g - 5, 1, 1, STEEL[4]); put(x + 3, g - 6, BLACK, 0); return 12


def wool(x, g, dice): c_ = dice.choice(MANY); ball(x + 5, g - 4.4, 5, 4.6, c_, .3); [kit.d.arc((x + q, g - 9 + q, x + 10 - q, g - q), 200, 330, fill=tone(c_, 5 - q)) for q in (0, 2)]; return 11


def cloths(x, g, dice): [(b(x, g - 3 - j * 3, 13, 3, c_[1]), b(x, g - 3 - j * 3, 12, 2, c_[3]), b(x, g - 3 - j * 3, 12, 1, c_[5])) for j, c_ in enumerate(dice.sample(MANY, 3))]; return 15


def koi(x, g, dice): return fishbowl(x, g, dice, 1.15)


def lantern(x, y, drop=10, s=1.0, ramp=BRASS, kind='l'):
    """Hangs from y on its chain; the flame shines."""
    for i in range(drop): put(x, y + i, ramp, 1 + 2 * (i % 2))
    y += drop; w = round(4 * s); b(x - 1, y, 3, 1, ramp[4]); kit.d.polygon([(x - w, y + 4), (x, y), (x + w, y + 4)], fill=tone(ramp, 1.4)); seam([(x - w + 1, y + 3), (x, y)], ramp, 4.6); h = round(8 * s); b(x - w, y + 4, w * 2 + 1, h, ramp[1]); face(x - w + 1, y + 4, w * 2 - 1, h, lambda a, e: tone(['b4561c', 'dc842a', 'f6b444', 'ffdc7c', 'fff6cc', 'ffffff'], 4.6 - math.hypot(a - w + 1, e - h / 2) * .8 / s)); b(x, y + 4, 1, h, ramp[2]) if s > 1.3 else None; b(x - w - 1, y + 4 + h, w * 2 + 3, 2, ramp[1]); b(x - w - 1, y + 4 + h, w * 2 + 2, 1, ramp[4]); lamp(x, y + 4 + h / 2, 44 * s, kind); return x, y + 4 + h // 2


GOODS = dict(jar=jar, bottle=bottle, phial=phial, books=books, packet=packet, sprout=sprout, loaf=loaf, cupcake=cupcake, cake=cake, ingots=ingots, ore=ore, crystal=crystal, fishbowl=fishbowl, rope=rope, basket=basket, coins=coins, sack=sack, mug=mug, keg=keg, ring=ring_case,
             gift=gift, bouquet=bouquet, orb=orb, wax=wax, toy=toy, feeder=feeder, eggs=eggs, milk=milk, bricks=bricks, clock=clock, vase=vase, shell=shell, lure=lure, wool=wool, cloths=cloths, koi=koi)


def stock(x0, x1, g, kinds, dice, gap=1):
    """Fills one board of a shelf from left to right."""
    x = x0
    while True:
        kind = dice.choice(kinds); wide = dict(sack=14, cake=17, ingots=17, bricks=20, coins=20, books=16, basket=16, eggs=15, cloths=15, koi=15, loaf=13, fishbowl=13, rope=13, feeder=13, keg=13).get(kind, 11)
        if x + wide > x1 + 2:
            if x1 - x < 8: return
            kind = 'jar' if 'jar' in kinds else 'phial' if 'phial' in kinds else None
            if not kind: return
        x += GOODS[kind](round(x), g, dice) + gap


# ---- light -----------------------------------------------------------------------------------------------------------------------------
def shine(lights, dim=.42, cool=(.50, .44, .66), warm=(1.10, 1.0, .84), steps=9):
    """The whole picture in lamplight: lights = (x, y, reach, strength); flat rings, a little ragged, dusk between them."""
    im = kit.im; px = im.load(); w, h = im.size
    for y in range(h):
        for x in range(w):
            p = px[x, y]
            if not p[3]: continue
            k = dim
            for a, e, r, s in lights:
                d = math.hypot(x - a, (y - e) * 1.12) / r
                if d < 1: k += s * (1 - d) ** 1.25
            k = max(0, min(1, k + (noise(x * .35, y * .35, 11) - .5) * .07)); k = round(k * steps) / steps
            px[x, y] = tuple(min(255, round(v * (c0 + (c1 - c0) * k))) for v, c0, c1 in zip(p, cool, warm)) + (p[3],)


def beams(shapes, col='ffe6a8', strength=.34):
    """Sunlight through panes, lying on what is there: polygons, brighter near the top."""
    from PIL import Image, ImageDraw
    m = Image.new('L', kit.im.size); d = ImageDraw.Draw(m); [d.polygon(q, fill=255) for q in shapes]; q, px = m.load(), kit.im.load(); r = tuple(bytes.fromhex(col)); top = min(p[1] for s in shapes for p in s); low = max(p[1] for s in shapes for p in s)
    for y in range(max(0, int(top)), min(kit.im.height, int(low) + 1)):
        for x in range(kit.im.width):
            if q[x, y] and px[x, y][3]: k = strength * (1 - .55 * round((y - top) / max(1, low - top) * 5) / 5); px[x, y] = tuple(min(255, round(v + (t - v * .35) * k)) for v, t in zip(px[x, y], r)) + (255,)
