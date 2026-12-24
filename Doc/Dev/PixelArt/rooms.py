"""Draws the fourth sheet, Assets/Resources/PixelArt/Rooms.png with its list: every shop, the three houses of the hero and the barn from
inside, what stands in them, and the 22 kinds of furniture the hero can buy (furniture.py).

A room is painted in one go, wall, floor and lamplight together, and then cut into its back wall, floor, sides and sill, so the
game can lay furniture on the floor and people can stand in front of the wall. Where things stand is in Data/RoomFittings.csv.

Run from this folder with Pillow installed:  python3 rooms.py            all of it
                                             python3 rooms.py look OUT.png Seed Cake ...   rooms with their fittings, to look at
"""
import csv, math, os, random, sys
from multiprocessing import Pool
from PIL import Image
from kit import *
from joinery import *
from clay import noise
from tudor import plaster, rubble
import finish, furniture, kit, pack

FITTINGS = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../Assets/Resources/Data/RoomFittings.csv'))
WALL = 84                                                                 # how high a back wall is drawn
SHOP = (264, 168, 12)                                                     # floor of a shop, and how thick its walls are


# ---- walls -----------------------------------------------------------------------------------------------------------------------------
def papered(x0, x1, y0, y1, ramp, motif='leaf', ink_=None, up=0.0):
    """Wallpaper: broad soft stripes and a small printed sign."""
    ink_ = ink_ or ramp
    def at(a, e):
        k = 3.1 + up + (.45 if (a // 9) % 2 else 0) + (noise(a * .3, e * .2, 3) - .5) * .5 - .5 * e / (y1 - y0); i, j = (a // 18), (e // 14); u, v = a % 18 - 9 + (j % 2) * 0, e % 14 - 7; u = (a + (j % 2) * 9) % 18 - 9
        sign = dict(leaf=abs(u) + abs(v + 1) < 3 or (u == 0 and 0 < v < 5) or (abs(u) == 2 and v == 3), star=abs(u) ** .7 + abs(v) ** .7 < 2.6, heart=math.hypot(abs(u) - 1.5, v + 1) < 2.1 or (abs(u) + v < 4 and v >= 0), damask=math.hypot(u, v * .7) < 4.4 and (math.hypot(u, v) > 2 or abs(u) < 1) and abs(u * v) < 9, dot=math.hypot(u, v) < 1.6, wave=abs(v - 2 * math.sin(u * .7)) < 1).get(motif, False)
        return tone(ink_ if sign else ramp, k - .9 if sign and ink_ is ramp else k)
    face(x0, y0, x1 - x0, y1 - y0, at)


def framed(x0, x1, y0, y1, skin='cream', posts=(), braces=True, seed=0):
    """Plaster between oak timbers, like the houses of the town."""
    face(x0, y0, x1 - x0, y1 - y0, plaster(PLASTER[skin], x1 - x0, y1 - y0, .2, seed, worn=False)); mid = (y0 + y1) // 2
    for i, x in enumerate(posts): timber(x - 3, y0, 7, y1 - y0, seed=i)
    if braces:
        for a, c_ in zip(posts, posts[1:]):
            if c_ - a > 40: [slant(a + 3 if q > 0 else c_ - 3, y0 + 22, a + 3 + 18 if q > 0 else c_ - 3 - 18, y0 + 2, 4) for q in (1, -1)]


def slant(x0, y0, x1, y1, w, ramp=OAK): from tudor import beam as oak_beam; oak_beam(x0, y0, x1, y1, w, ramp)


def wainscot(x0, x1, y0, y1, ramp=OAK, wide=22):
    """Panelling along the foot of the wall."""
    planked(x0, y0, x1 - x0, y1 - y0, ramp, 11, -.5, line=False)
    for x in range(x0 + 2, x1 - wide + 4, wide): timber(x, y0 + 5, wide - 4, y1 - y0 - 10, ramp, .3); face(x + 3, y0 + 8, wide - 10, y1 - y0 - 16, lambda a, e: tone(ramp, 1.7 + (noise(a * .5, e * .1 + x, 2) - .5) * 1.2 + (.9 if e == y1 - y0 - 17 or a == wide - 11 else -.8 if e == 0 or a == 0 else 0)))
    timber(x0, y0, x1 - x0, 5, ramp, .8, True); timber(x0, y1 - 5, x1 - x0, 5, ramp, -.3, True)


def ceiling(x0, x1, ramp=OAK, step=44):
    """The beam under the ceiling and the ends of the joists."""
    timber(x0, 0, x1 - x0, 9, ramp, .1, True)
    for x in range(x0 + step // 2, x1, step): timber(x - 5, 5, 10, 9, ramp, .5, False); b(x - 4, 14, 8, 2, ramp[0])
    face(x0, 9, x1 - x0, 5, lambda a, e: None)


NIGHT = ['0c1230', '141c44', '1e2a5c', '2c3c74', '40548c', '5c74a8']
glasses = []                                                                   # the panes of the room in hand: the same view at night
SKY = ['5a78b8', '7ca0d0', 'a8c8dc', 'e0dcc4', 'fcd89c', 'ffeebc']
def pane(x, y, w, h, arch=True, curtain=RED, view='hill', sill=None, seed=0):
    """A window to the evening outside, with curtains tied back and something green on the sill."""
    x, y = round(x), round(y); r = w / 2
    inside = lambda a, e, m=0: (e >= r or math.hypot(a + .5 - r, e + .5 - r) <= r + m) if arch else True
    face(x - 4, y - 4, w + 8, h + 8, lambda a, e: None if not inside(a - 4, e - 4, 4.4) else tone(OAK, .2) if not inside(a - 4, e - 4, 3.2) or a in (0, w + 7) or e in (0, h + 7) else tone(OAK, 3.6 - (a + e) / (w + h) * 1.6 + (noise(a * .3, e * .3, 2) - .5)))
    def glass(a, e):
        if not inside(a, e): return None
        k = 1.0 + 4.2 * e / h + (noise(a * .13, e * .5, seed) - .5) * .9; hill = h * .72 + math.sin(a * .21 + seed) * 2.4; far = h * .62 + math.sin(a * .12 + seed * 2) * 3
        if view == 'hill':
            if e > hill: return tone(GREEN, 3.2 - (e - hill) * .22 + (noise(a * .7, e * .9, 4) - .5) * 1.6)
            if e > far: return tone(VIOLET, 3.2)
        if view == 'sea' and e > h * .6: return tone(BLUE, 3.4 + (1.2 if noise(a * .4, e * 1.7, seed) > .62 else -.4))
        return tone(SKY, k)
    moon = seed % 3 == 1
    def dark(a, e):
        if not inside(a, e): return None
        hill = h * .72 + math.sin(a * .21 + seed) * 2.4; far = h * .62 + math.sin(a * .12 + seed * 2) * 3
        if view == 'hill' and e > hill: return tone(['0a1424', '10203a', '16304a'], .6 + (noise(a * .7, e * .9, 4) - .5) * 1.2)
        if view == 'hill' and e > far: return tone(NIGHT, .5)
        if view == 'sea' and e > h * .6: return tone(NIGHT, 1.2 + (1.8 if noise(a * .4, e * 1.7, seed) > .66 else 0))
        if moon and math.hypot(a - w * .74, e - h * .24) < 3.4: return tone(CREAM, 5 if math.hypot(a - w * .74 - 1.4, e - h * .24 + 1) > 2.2 else 4)
        if noise(a * 3.1 + seed, e * 2.7, 9) > .93: return tone(CREAM, 4.6)
        return tone(NIGHT, .8 + 2.6 * e / h + (noise(a * .13, e * .5, seed) - .5) * .8)
    glasses.append((x, y, w, h, glass, dark)); face(x, y, w, h, glass); b(x + w // 2, y + 1, 1, h - 1, OAK[1]); b(x + w // 2 - 1, y + 1, 1, h - 1, OAK[3])
    for q in (.42, .74): b(x + (1 if q > .4 else 3), y + round(h * q), w - 2, 1, OAK[2])
    [put(x + 2 + i, y + r + 3 - i + 4, GLASS, 5) for i in range(4)]; [put(x + w // 2 + 3 + i, y + r + 9 - i, GLASS, 4.6) for i in range(3)]
    if curtain:
        wide = max(7, w // 3 + 2); drape(x - 5, y - 2, wide, h + 5, curtain, 4.0, .2, GOLD, -.5, 1); drape(x + w + 5 - wide, y - 2, wide, h + 5, curtain, 4.0, -.2, GOLD, .5, 2); timber(x - 8, y - 6, w + 16, 4, BRASS, .4, True); [ball(x + w / 2 + q * (w / 2 + 8), y - 4, 2.6, 2.6, BRASS, .6) for q in (-1, 1)]
    timber(x - 6, y + h + 3, w + 12, 5, OAK, .9, True)
    if sill: dice = random.Random(seed + x); stock(x - 1, x + w + 1, y + h + 3, sill, dice, 2)
    lamp(x + w / 2, y + h / 2, 30 + h, 'l')


def frame(x, y, w, h, paint=None, ramp=BRASS): b(x + 1, y + h, w, 1, OAK[0]); timber(x, y, w, h, ramp, .3); face(x + 3, y + 3, w - 6, h - 6, paint or (lambda a, e: tone(SKY, 1 + 4 * e / h) if e < h * .5 else tone(GREEN, 3 + noise(a * .4, e * .5, 3))))


def banner(x, y, w, h, ramp, sign=None, trim=GOLD):
    timber(x - 2, y - 2, w + 4, 3, BRASS, .5, True)
    def at(a, e):
        cut = h - abs(a - w / 2 + .5) * .8
        if e > cut: return None
        if a in (1, w - 2) or e > cut - 2.2: return tone(trim, 3.6 - e * .01)
        return tone(ramp, 3.0 + .9 * math.sin(a * .8 + .6) - .6 * a / w + (noise(a * .5, e * .2, 1) - .5) * .7)
    face(x, y, w, h, at); sign and sign(x + w / 2, y + h * .42)


def garland(x0, x1, y, sag, kinds, step=9):
    """Little flags, bulbs or bunches on a cord."""
    n = round((x1 - x0) / step); f = lambda t: (x0 + (x1 - x0) * t, y + sag * 4 * t * (1 - t)); seam([f(i / 24) for i in range(25)], OAK, 1)
    for i in range(n):
        X, Y = f((i + .5) / n); c_ = kinds[i % len(kinds)]
        if isinstance(c_, tuple): c_[0](X, Y)
        else: kit.d.polygon([(X - 3, Y), (X + 3, Y), (X, Y + 7)], fill=tone(c_, 1)); kit.d.polygon([(X - 2, Y), (X + 2, Y), (X, Y + 5)], fill=tone(c_, 3.6)); put(X - 1, Y + 1, c_, 5)


def herbs(x, y, ramp=GREEN, bloom=None, h=13):
    b(x - 1, y - 2, 2, 5, STRAW[2]); [seam([(x, y + 2), (x + q, y + h * .5), (x + q * 1.3, y + h - abs(q))], ramp, 1.4 + (q + 4) * .3) for q in range(-4, 5, 2)]; leaves(x, y + h * .62, 5, h * .42, 16, ramp, int(x), (bloom,) if bloom else None, 2)


def bracket(x, y, w, kinds, seed, ramp=OAK, gap=1):
    """A board on the wall with goods on it."""
    timber(x, y, w, 4, ramp, .8, True); [slant(x + q, y + 11, x + q + 4 * (1 if q < w / 2 else -1), y + 4, 3, ramp) for q in (4, w - 5)]; b(x + 1, y + 4, w - 2, 1, ramp[0]); stock(x + 2, x + w - 2, y, kinds, random.Random(seed), gap)


def sconce(x, y, kind='l'): b(x - 3, y + 6, 7, 2, BRASS[1]); b(x - 3, y + 6, 6, 1, BRASS[4]); b(x - 1, y + 7, 3, 5, BRASS[2]); b(x - 1, y - 1, 3, 7, CREAM[4]); b(x - 1, y - 1, 1, 7, CREAM[5]); b(x - 1, y - 5, 3, 4, ORANGE[4]); b(x, y - 7, 1, 5, GOLD[5]); lamp(x, y - 2, 46, kind)


def hearth(x, foot, w=62, h=74, stones_=ROCK, mantel=('clock', 'vase', 'wax', 'books'), seed=3):
    """A fireplace of fieldstone; its flames are a picture of their own (r_flames)."""
    y = foot - h; face(x - w / 2, y + 10, w, h - 10, rubble(stones_, w, h - 10, .1, 7, seed)); face(x - w / 2 + 6, y - 12, w - 12, 22, rubble(stones_, w - 12, 22, .4, 6, seed + 1)); mw, mh = w - 26, h - 34; mx, my = x - mw / 2, foot - mh
    face(mx - 3, my - 3, mw + 6, mh + 3, lambda a, e: None if math.hypot((a - mw / 2 - 3) / (mw / 2 + 3), min(0, e - 14) / 14) > 1 else tone(stones_, 4.2 - a / mw * 1.6 + (noise(a // 5, e // 5, seed) - .5) * 1.6) if math.hypot((a - mw / 2 - 3) / (mw / 2), min(0, e - 14) / 12) > 1 or a < 3 or a > mw + 2 else tone(BLACK, .4 + 1.6 * e / mh))
    for i in range(4): X = x - 12 + i * 7; ball(X, foot - 4 - (i % 2) * 3, 6, 3, DARK, .3, .9)
    timber(x - w / 2 - 5, y + 4, w + 10, 7, OAK, .9, True); [timber(x + q * (w / 2 - 4) - 3, y + 11, 6, 8, OAK, .2, False) for q in (-1, 1)]; stock(x - w / 2, x + w / 2 - 2, y + 4, mantel, random.Random(seed), 2); lamp(x, foot - 12, 96, 'f'); lamp(x, foot - 12, 60, 'f')


# ---- floors ----------------------------------------------------------------------------------------------------------------------------
def boarded(x0, x1, y0, y1, ramp=PINE, wide=12, seed=0, up=0.0):
    """Wide boards in courses, no two alike, worn pale where people walk."""
    dice = random.Random(seed); mid, low = (x0 + x1) / 2, y1
    for i, y in enumerate(range(y0, y1, wide)):
        x = x0 - dice.randint(0, 50)
        while x < x1:
            L = dice.randint(44, 92); t = dice.uniform(-.6, .55); s = dice.uniform(0, 99); kx, ky = dice.uniform(5, L - 5), dice.uniform(3, wide - 3); knot = dice.random() < .5
            for e in range(min(wide, y1 - y)):
                for a in range(L):
                    X = x + a
                    if not x0 <= X < x1: continue
                    if e == wide - 1 or a == 0: kit.im.putpixel((X, y + e), tone(ramp, .5)); continue
                    g = noise(a * .07 + s, e * .8 + noise(a * .03, s, 2) * 2, 4); d = math.hypot((a - kx) / 2.4, e - ky); worn = .5 * max(0, 1 - abs(X - mid) / 70) * max(0, 1 - (low - y - e) / 150)
                    k = 2.7 + t + up + worn + (g - .5) * 1.7 + (.8 if e == 0 else -.4 if e == wide - 2 else 0) - (1.6 if knot and d < 1.6 else .7 if knot and d < 2.6 else 0) - (1.4 if a in (3, L - 3) and e in (3, wide - 4) else 0); kit.im.putpixel((X, y + e), tone(ramp, k))
            x += L


def parquet(x0, x1, y0, y1, ramp=PINE, seed=0):
    """Herringbone."""
    def at(a, e):
        w = 6; i = (a // w - e // w) % 8; horiz = i < 4; f, g = (e % w, a) if horiz else (a % w, e); edge = f == 0 or (i in (0,) and a % w == 0) or (i == 4 and e % w == 0)
        return tone(ramp, .7 if edge else 2.8 + (noise((e // w) * 3.1 if horiz else (a // w) * 3.1, 7 if horiz else 2, seed) - .5) * 1.5 + (.4 if horiz else -.2) + (noise(g * .12, f * .9, 3) - .5) * 1.2 + (.7 if f == 1 else 0))
    face(x0, y0, x1 - x0, y1 - y0, at)


def flagged(x0, x1, y0, y1, ramp=ROCK, size=19, seed=0, moss=False):
    """Big flat stones, joints filled with earth."""
    dice = random.Random(seed); y = y0
    while y < y1:
        h = dice.randint(size - 5, size); x = x0 - dice.randint(0, 20)
        while x < x1:
            L = dice.randint(size, size + 16); t = dice.uniform(-.55, .55); s = dice.uniform(0, 99)
            for e in range(min(h, y1 - y)):
                for a in range(L):
                    X = x + a
                    if not x0 <= X < x1: continue
                    if e == h - 1 or a == 0 or ((a, e) in ((1, 0), (L - 1, 0), (1, h - 2), (L - 1, h - 2))): kit.im.putpixel((X, y + e), tone(GREEN, 1.4) if moss and noise(X * .2, y * .2, 5) > .55 else tone(ramp, .5)); continue
                    kit.im.putpixel((X, y + e), tone(ramp, 3.0 + t + (.9 if e == 0 else .4 if a == 1 else -.6 if e == h - 2 or a == L - 1 else 0) + (noise(X * .28, (y + e) * .33, seed) - .5) * 1.5 - (1.2 if noise(X * .5 + s, (y + e) * .5, 8) > .84 else 0)))
            x += L
        y += h


def checked(x0, x1, y0, y1, one, two, size=14, seed=0, up=0.0):
    """Glazed tiles in two colours."""
    def at(a, e):
        i, j, f, g = a // size, e // size, a % size, e % size; ramp = one if (i + j) % 2 else two
        if f == size - 1 or g == size - 1: return tone(ramp, .8)
        k = 3.1 + up + (noise(i * 2.3, j * 3.1, seed) - .5) * .9 + (noise(a * .25, e * .2, 5) - .5) * .8 + (.9 if g == 0 or f == 0 else -.4 if g == size - 2 or f == size - 2 else 0); return tone(ramp, k + (1.2 if f - 1 == size - 3 - g - 4 and f < 6 else 0))
    face(x0, y0, x1 - x0, y1 - y0, at)


def strewn(x0, x1, y0, y1, n, ramp, seed, long=6):
    dice = random.Random(seed)
    for _ in range(n): x, y, a = dice.uniform(x0, x1), dice.uniform(y0, y1), dice.uniform(-.7, .7); L = dice.uniform(2, long); k = dice.uniform(2, 5); seam([(x, y), (x + math.cos(a) * L, y + math.sin(a) * L)], ramp, k)


def rug(cx, cy, w, h, ramp, two=GOLD, sign='diamond', round_=False, fringe=True):
    """A woven carpet with borders, a field and a medallion."""
    x0, y0 = round(cx - w / 2), round(cy - h / 2)
    if fringe and not round_: [b(x0 - 3, y0 + e, 3, 1, two[4 - e // 2 % 2]) or b(x0 + w, y0 + e, 3, 1, two[3 - e // 2 % 2]) for e in range(1, h - 1, 2)]
    def at(a, e):
        u, v = (a + .5) / w * 2 - 1, (e + .5) / h * 2 - 1; d = (1 - math.hypot(u, v)) * min(w, h) / 2 if round_ else min(a, e, w - 1 - a, h - 1 - e)
        if d < 0: return None
        weave = .35 if (a + e) % 2 else 0; soft = (noise(a * .2, e * .3, 2) - .5) * .7; k = 2.8 + weave + soft - .4 * v
        if d < 1: return tone(ramp, .4)
        if d < 3: return tone(two, 2.8 + weave)
        if d < 8: q = a if (e < 9 or e > h - 10) and not round_ else e; return tone(two if round(q / 3) % 3 == 0 and 4 <= d < 7 else ramp, k - .6)
        if d < 10: return tone(two, 3.2 + weave)
        z = max(1, min(w / 130, h / 66)); X, Y = abs(a + .5 - w / 2) / z, abs(e + .5 - h / 2) / z
        if z > 1.3 and d > 13 and math.hypot(X, Y * 1.25) > 27 and (abs((X * z + Y * z * 1.6) % 26 - 13) < .9 or abs((X * z - Y * z * 1.6) % 26 - 13) < .9): return tone(ramp, k + 1.1)
        if sign == 'diamond': m = X / (w * .24) + Y / (h * .30); on = m < .3 or .55 < m < .75 or (X / 9) % 2 < .3 and (Y / 7) % 2 < .4 and m > 1.1
        elif sign == 'sun': r = math.hypot(X, Y * w / h * .72); on = r < 7 or (10 < r < 24 and math.cos(math.atan2(Y, X) * 8) > .55 - (24 - r) * .02)
        elif sign == 'rose': r = math.hypot(X, Y * 1.3); on = r < 16 and math.sin(r * .9 + math.atan2(e + .5 - h / 2, a + .5 - w / 2) * 3) > .1 or 18 < r < 20
        elif sign == 'star': r, t = math.hypot(X, Y * 1.25), math.atan2((e + .5 - h / 2) * 1.25, a + .5 - w / 2) ; q = abs((t + math.pi / 2 + math.pi / 5) % (math.pi * .4) - math.pi / 5); on = r * (math.sin(q) * (21 - 8.6 * math.cos(math.pi / 5)) + math.cos(q) * 8.6 * math.sin(math.pi / 5)) < 21 * 8.6 * math.sin(math.pi / 5) or 24 < r < 26
        elif sign == 'paw': on = math.hypot(X, (e + .5 - h / 2) - 5) < 8 or any(math.hypot(X - q, (e + .5 - h / 2) + p_) < 3.6 for q, p_ in ((4, 10), (11, 4)))
        elif sign == 'heart': y_ = (e + .5 - h / 2) * 1.1; on = math.hypot(X - 6, y_ + 4) < 7.4 or (X + y_ < 13 and y_ > -3)
        elif sign == 'wave': on = abs((e + 3 * math.sin(a * .22)) % 12 - 6) < 1.4
        elif sign == 'coin': r = math.hypot(X, Y * 1.25); on = 17 < r < 20 or r ** 1 < 13 and (X ** .66 + (Y * 1.25) ** .66 < 5.0)
        else: on = False
        return tone(two if on else ramp, (3.1 if on else 2.9) + weave + soft - .3 * v)
    face(x0, y0, w, h, at); b(x0 + 2, y0 + h, w - 2, 1, OAK[0]) if not round_ else None


# ---- the shell of a room ---------------------------------------------------------------------------------------------------------------
class Room:
    """W x H is the floor; the picture is that, the wall above it and the walls round it."""
    def __init__(s, W, H, side, wood_=OAK):
        s.W, s.H, s.side, s.wood = W, H, side, wood_; s.w, s.h = W + side * 2, WALL + H + side; s.x0, s.x1, s.mid, s.low = side, side + W, side + W / 2, WALL + H; begin(s.w, s.h); s.lights = []; s.suns = []; glasses.clear()

    def close(s, name, dim=.40, cool=(.50, .44, .66), warm=(1.12, 1.01, .84), door=None):
        px = kit.im.load()
        for e in range(9):                                                    # dusk where wall and floor meet
            for x in range(s.x0, s.x1): k = 1 - .42 * (1 - e / 9) ** 1.4; px[x, WALL + e] = tuple(round(v * k) for v in px[x, WALL + e][:3]) + (255,)
        for e in range(7):
            for y in range(WALL, s.low):
                for x in (s.x0 + e, s.x1 - 1 - e): k = 1 - .30 * (1 - e / 7); px[x, y] = tuple(round(v * k) for v in px[x, y][:3]) + (255,)
        night = Image.new('RGBA', kit.im.size); dusk = night.load()           # what the free panes show after dark
        for x, y, w, h, day, dark in glasses:
            for e in range(h):
                for a in range(w):
                    p = day(a, e)
                    if p and tuple(px[x + a, y + e][:3]) == tuple(p[:3]): dusk[x + a, y + e] = tuple(dark(a, e)[:3]) + (255,)
        for x in (0, s.x1): timber(x, 0, s.side, s.h, s.wood, -.7 if x else .1, False)
        timber(0, s.low, s.w, s.side, s.wood, -.2, True)
        if door is not None:                                                  # the way out: a worn threshold and daylight on the boards
            wide = 58; x = round(door - wide / 2); face(x, s.low, wide, s.side, lambda a, e: tone(s.wood, .1) if a < 3 or a > wide - 4 else tone(STRAW, 3.6 - e * .12 + (noise(a * .2, e, 2) - .5)))
            [timber(x + q, s.low - 5, 6, s.side + 5, s.wood, .8, False) for q in (-3, wide - 3)]
        shine(s.lights, dim, cool, warm); im, lit = kit.im, kit._lit[:]; ox, oy = s.w / 2, WALL
        def cut(part, x, y, w, h, src=im): begin(w, h); kit.im.paste(src.crop((x, y, x + w, y + h)), (0, 0)); [lamp(a - x, e - y, r, k) for a, e, r, k in (lit if part == 'wall' else ())]; keep(f'room_{name}_{part}', ox - x, oy - y)
        # The floor reaches a pixel under what stands round it, so no hairline opens between two parts.
        cut('wall', 0, 0, s.w, WALL); cut('floor', s.x0 - 1, WALL - 1, s.W + 2, s.H + 2); cut('left', 0, WALL - 1, s.side, s.H + 2); cut('right', s.x1, WALL - 1, s.side, s.H + 2); cut('sill', 0, s.low, s.w, s.side)
        if glasses: x0, y0, x1, y1 = min(g[0] for g in glasses), min(g[1] for g in glasses), max(g[0] + g[2] for g in glasses), max(g[1] + g[3] for g in glasses); cut('night', x0, y0, x1 - x0, y1 - y0, night)
        if s.suns:
            x0, x1, y1 = math.floor(min(q[0] for z in s.suns for q in z)), math.ceil(max(q[0] for z in s.suns for q in z)), math.ceil(max(q[1] for z in s.suns for q in z)); x1 = min(x1, s.x1)
            m = Image.new('L', im.size); [ImageDraw.Draw(m).polygon(z, fill=255) for z in s.suns]; day = Image.new('RGBA', im.size); q, to = m.load(), day.load()
            for y in range(WALL, y1):
                for x in range(x0, x1):
                    if q[x, y]: to[x, y] = (255, 186, 92, round(96 * (1 - .6 * round((y - WALL) / (y1 - WALL) * 6) / 6)))
            cut('sun', x0, WALL, x1 - x0, y1 - WALL, day)

    def light(s, x, y, r, k): s.lights.append((x, y, r, k))

    def lanterns(s, *xs, drop=9, reach=112, k=.62, ramp=BRASS, size=1.25, kind='l'):
        for x in xs: a, e = lantern(x, 12, drop, size, ramp, kind); s.light(a, e + 14, reach, k)

    def sun(s, x, y, w, long=112, lean=26):
        """The light of a window on the floor."""
        s.suns.append([(x, WALL + 4), (x + w, WALL + 4), (x + w + lean, WALL + long), (x + lean - 5, WALL + long)]); s.light(x + w / 2 + lean / 2, WALL + long * .5, 78, .34); s.light(x + w / 2, y, 60, .4)


# ---- what is built into the shops, wall by wall ----------------------------------------------------------------------------------------
def Seed():
    s = Room(*SHOP); framed(s.x0, s.x1, 9, 62, 'mint', (s.x0 + 3, 74, 132, 156, 214, s.x1 - 4)); wainscot(s.x0, s.x1, 60, WALL, OAK); pane(92, 24, 26, 32, True, GREEN, 'hill', ('sprout',), 1); pane(172, 24, 26, 32, True, GREEN, 'hill', ('sprout',), 4)
    [herbs(x, 18, GREEN, c_, 15) for x, c_ in ((26, None), (40, VIOLET), (54, GOLD), (234, ROSE), (248, None), (262, GOLD))]; bracket(18, 50, 50, ('packet', 'jar'), 5); bracket(220, 50, 50, ('packet', 'sprout'), 6); banner(138, 20, 13, 34, GREEN, lambda x, y: (leaves(x, y, 4, 6, 12, STRAW, 3, size=2)))
    ceiling(s.x0, s.x1); leaves(144, 10, 120, 5, 260, seed=8, blooms=(LINEN, ROSE)); boarded(s.x0, s.x1, WALL, s.low, PINE, 13, 3); strewn(s.x0 + 6, s.x1 - 6, WALL + 12, s.low - 8, 40, GREEN, 4, 3); rug(144, 176, 100, 52, GREEN, STRAW, 'sun')
    s.lanterns(70, 218); s.sun(92, 40, 26); s.sun(172, 40, 26); s.light(144, 180, 130, .46); s.close('Seed', .40, door=144)


def Livestock():
    s = Room(*SHOP, REDWOOD); planked(s.x0, 9, s.W, 54, REDWOOD, 9, .1, seed=4); [timber(x - 3, 9, 7, 54, OAK) for x in (62, 144, 226)]; [slant(x + q * 3, 34, x + q * 20, 14, 4) for x in (62, 144, 226) for q in (-1, 1)]; face(s.x0, 60, s.W, WALL - 60, rubble(ROCK, s.W, WALL - 60, .1, 7, 2)); timber(s.x0, 57, s.W, 5, OAK, .8, True)
    pane(91, 26, 24, 26, False, None, 'hill', ('milk', 'eggs'), 2); pane(173, 26, 24, 26, False, None, 'hill', ('eggs', 'milk'), 5)
    for x in (32, 256): kit.d.arc((x - 7, 26, x + 7, 44), 150, 390, fill=tone(STEEL, 1), width=4); kit.d.arc((x - 7, 26, x + 7, 44), 160, 380, fill=tone(STEEL, 4), width=2); [put(x + a, e, BLACK, 0) for a, e in ((-6, 36), (5, 36), (-4, 30), (3, 30))]
    [rope(x, 56, random.Random(1)) for x in (46, 232)]; frame(126, 24, 36, 28, lambda a, e: tone(SKY, 2 + e * .12) if e < 9 else tone(GREEN, 3 + noise(a * .5, e * .5, 1))); ball(144, 39, 7, 4.6, LINEN, .4); ball(151, 35, 3.4, 3, LINEN, .5); b(140, 37, 4, 3, BLACK[2]); [b(x, 42, 1, 4, BLACK[1]) for x in (139, 142, 146, 149)]
    ceiling(s.x0, s.x1); garland(66, 142, 14, 5, (GOLD, RED, CREAM)); garland(146, 222, 14, 5, (GOLD, RED, CREAM)); boarded(s.x0, s.x1, WALL, s.low, PINE, 15, 8, -.3); strewn(s.x0 + 2, s.x1 - 2, WALL + 6, s.low - 3, 420, STRAW, 6, 8); rug(144, 178, 96, 48, REDWOOD, STRAW, 'diamond')
    s.lanterns(62, 226, ramp=STEEL); s.sun(91, 40, 24); s.sun(173, 40, 24); s.light(144, 180, 128, .46); s.close('Livestock', .40, door=144)


def Material():
    s = Room(*SHOP, GREYWOOD); face(s.x0, 9, s.W, WALL - 9, rubble(ROCK, s.W, WALL - 9, .25, 9, 7)); [timber(x - 4, 9, 8, WALL - 9, OAK) for x in (86, 202)]
    for i, x in enumerate((26, 42, 58, 230, 246, 262)):                       # tools on nails
        slant(x, 54, x, 24, 3, PINE); [kit.d.polygon([(x - 7, 25), (x, 20), (x + 8, 25), (x, 24)], fill=tone(STEEL, 4)), kit.d.polygon([(x - 6, 20), (x + 6, 20), (x + 6, 27), (x - 6, 27)], fill=tone(STEEL, 3)), kit.d.polygon([(x, 20), (x + 9, 18), (x + 9, 31), (x, 27)], fill=tone(STEEL, 4))][i % 3]; b(x - 1, 21, 2, 1, STEEL[5])
    pane(132, 24, 24, 30, True, None, 'hill', None, 3); bracket(94, 52, 32, ('ore', 'crystal', 'ingots'), 3); bracket(162, 52, 34, ('crystal', 'ore', 'ingots'), 9)
    ceiling(s.x0, s.x1); [seam([(x, 14), (x, 26)], STEEL, 3) for x in (100, 188)]; flagged(s.x0, s.x1, WALL, s.low, ROCK, 21, 5); rug(144, 178, 96, 48, BLUE, STRAW, 'star')
    s.lanterns(86, 202, ramp=STEEL, k=.68); s.sun(132, 40, 24); s.light(144, 180, 128, .5); s.light(40, 150, 80, .2); s.light(250, 150, 80, .2); s.close('Material', .40, door=144)


def Building():
    s = Room(*SHOP); framed(s.x0, s.x1, 9, 62, 'cream', (s.x0 + 3, 78, 210, s.x1 - 4)); wainscot(s.x0, s.x1, 60, WALL, PINE)
    face(100, 18, 88, 38, lambda a, e: tone(OAK, .3) if a in (0, 87) or e in (0, 37) else tone(BLUE, 4.8 if a % 11 == 0 or e % 9 == 0 else 2.1 + noise(a * .2, e * .2, 1)))     # the great plan
    seam([(112, 48), (112, 34), (124, 24), (136, 34), (136, 48), (112, 48)], LINEN, 5); seam([(136, 34), (164, 34), (164, 48), (136, 48)], LINEN, 5); seam([(124, 24), (152, 24), (164, 34)], LINEN, 5); [seam([(x, 38), (x + 5, 38), (x + 5, 44), (x, 44), (x, 38)], LINEN, 4.6) for x in (118, 142, 152)]; [seam([(172, y), (182, y)], LINEN, 4.4) for y in (26, 30, 34, 40, 44)]
    pane(40, 24, 22, 28, True, ORANGE, 'hill', None, 2); pane(226, 24, 22, 28, True, ORANGE, 'hill', None, 6); [slant(x, 54, x + 1, 30, 3, PINE) for x in (86, 202)]; b(82, 27, 9, 5, STEEL[1]); b(82, 27, 8, 4, STEEL[4]); kit.d.polygon([(198, 26), (208, 24), (206, 36), (198, 34)], fill=tone(STEEL, 4))
    ceiling(s.x0, s.x1); boarded(s.x0, s.x1, WALL, s.low, PINE, 12, 5, .1); strewn(s.x0 + 8, s.x1 - 8, WALL + 10, s.low - 6, 70, PINE, 3, 4); rug(144, 178, 100, 50, ORANGE, CREAM, 'diamond')
    s.lanterns(78, 210); s.light(144, 40, 70, .4); s.sun(40, 40, 22); s.sun(226, 40, 22); s.light(144, 180, 128, .46); s.close('Building', .40, door=144)


def Pharmacy():
    s = Room(*SHOP, DARK); papered(s.x0, s.x1, 9, 62, ['1c3a34', '2c5a4c', '4a8068', '78a888', 'a8ccac', 'd4ecd0'], 'leaf'); wainscot(s.x0, s.x1, 58, WALL, DARK)
    pane(130, 22, 28, 32, True, TEAL, 'hill', ('phial', 'sprout'), 2)
    [bracket(x, y, 44, ('phial', 'bottle', 'jar', 'phial'), x + y, DARK, 0) for x in (72, 172) for y in (34, 54)]
    ceiling(s.x0, s.x1, DARK); [herbs(x, 17, r_, c_, 14) for x, r_, c_ in ((22, GREEN, VIOLET), (35, STRAW, None), (48, GREEN, ROSE), (240, GREEN, None), (253, STRAW, GOLD), (266, GREEN, VIOLET))]
    checked(s.x0, s.x1, WALL, s.low, ['1c4440', '2c6458', '468472', '6aa88e', '98ccae', 'ccecd0'], ['7c8478', 'a0a898', 'c4c8b4', 'e0e0cc', 'f4f2e2', 'fffff4'], 14, 2, -.3); rug(144, 178, 96, 50, TEAL, GOLD, 'star', True)
    s.lanterns(64, 224); s.sun(130, 40, 28); s.light(144, 176, 128, .48); s.light(24, 150, 74, .2); s.close('Pharmacy', .40, door=144)


def Cake():
    s = Room(*SHOP, WHITEWOOD); papered(s.x0, s.x1, 9, 62, ['8c4a60', 'b8707c', 'e0a0a0', 'f4c4bc', 'fce0d4', 'fff4ea'], 'heart', ROSE, .1); wainscot(s.x0, s.x1, 60, WALL, WHITEWOOD); pane(88, 22, 28, 32, True, ROSE, 'hill', ('cupcake', 'vase'), 1); pane(172, 22, 28, 32, True, ROSE, 'hill', ('cupcake', 'cake'), 3)
    bracket(20, 36, 50, ('cupcake', 'loaf', 'cake'), 2, PINE); bracket(20, 55, 50, ('loaf', 'cake', 'jar'), 5, PINE); bracket(218, 36, 50, ('cake', 'cupcake'), 8, PINE); bracket(218, 55, 50, ('jar', 'cupcake', 'loaf'), 9, PINE); face(127, 22, 34, 30, lambda a, e: tone(OAK, 3 - a * .03) if a < 2 or a > 31 or e < 2 or e > 27 else tone(BLACK, 1.6)); [seam([(131 + (i % 2) * 2, 28 + i * 5), (148 + (i * 5) % 9, 28 + i * 5)], (LINEN, ROSE, GOLD)[i % 3], 4.6) for i in range(4)]; ball(156, 45, 2, 2, RED, .8)
    ceiling(s.x0, s.x1, WHITEWOOD); garland(s.x0 + 4, 140, 15, 6, (ROSE, CREAM, TEAL)); garland(148, s.x1 - 4, 15, 6, (ROSE, CREAM, TEAL)); checked(s.x0, s.x1, WALL, s.low, ['a05c68', 'c88088', 'eaa8a4', 'f8cac0', 'fee4d8', 'fff6ee'], ['9c8078', 'c4a898', 'e4ccb8', 'f8e8d4', 'fff8ea', 'ffffff'], 14, 3, -.3); rug(144, 178, 100, 52, ROSE, CREAM, 'heart', True)
    s.lanterns(74, 214); s.sun(88, 40, 28); s.sun(172, 40, 28); s.light(144, 180, 130, .46); s.close('Cake', .42, door=144)


def Fortune():
    s = Room(*SHOP, DARK); papered(s.x0, s.x1, 9, 64, ['120828', '20103e', '341c5c', '4c2c7c', '6c449c', '9468c0'], 'star', GOLD, -.3); wainscot(s.x0, s.x1, 62, WALL, DARK)
    [drape(x, 10, 38, 62, VIOLET, 7, .1, GOLD, g, x) for x, g in ((14, -.55), (236, .55))]; [drape(x, 10, 26, 62, RED, 6, -.1, GOLD, g, x) for x, g in ((52, -.75), (210, .75))]
    ball(144, 38, 24, 24, ['0c1030', '141c4c', '243070', '38509c', '5c80c4', '9cc4e8'], -.7, .3); kit.d.ellipse((119, 13, 168, 62), outline=tone(BRASS, 4), width=2); kit.d.ellipse((126, 20, 161, 55), outline=tone(BRASS, 2.6)); [seam([(144, 38), (144 + math.cos(i * math.pi / 6) * 23, 38 + math.sin(i * math.pi / 6) * 23)], BRASS, 1.6) for i in range(12)]
    dice = random.Random(4); [put(144 + math.cos(a) * r, 38 + math.sin(a) * r, GOLD, 5) for a, r in ((dice.uniform(0, 7), dice.uniform(5, 21)) for _ in range(26))]; ball(144, 38, 6, 6, GOLD, .8); ball(147, 36, 5, 5, ['0c1030', '141c4c', '243070', '38509c', '5c80c4', '9cc4e8'], -.6, .2, line=False); bracket(84, 54, 30, ('orb', 'wax', 'books'), 3, DARK); bracket(174, 54, 30, ('phial', 'books', 'wax'), 4, DARK)
    ceiling(s.x0, s.x1, DARK)
    for i in range(9):                                                        # stars and moons on threads
        x, y = 30 + i * 28.5, 20 + (i * 7) % 13; [put(x, 14 + e, GOLD, 2) for e in range(int(y - 14))]; (ball(x, y + 3, 3, 3, GOLD, .6), ball(x + 2, y + 2, 2.4, 2.6, VIOLET, -1, line=False)) if i % 3 == 1 else [b(x - a, y + 3 - e, a * 2 + 1, e * 2 + 1, GOLD[4]) for a, e in ((3, 0), (0, 3), (1, 1))]
    boarded(s.x0, s.x1, WALL, s.low, DARK, 12, 6, .2); rug(144, 170, 140, 92, VIOLET, GOLD, 'star', True)
    s.lanterns(84, 204, kind='v', ramp=BRASS, k=.5); s.light(144, 44, 74, .55); s.light(144, 168, 118, .58); s.light(40, 120, 76, .3); s.light(248, 120, 76, .3); s.close('Fortune', .32, (.42, .34, .72), (1.10, .98, .96), door=144)


def Pet():
    s = Room(*SHOP, PINE); papered(s.x0, s.x1, 9, 62, ['3a5a7c', '5c84a4', '8cb4c8', 'b8dce0', 'dcf2ee', 'f4fffa'], 'dot', BLUE, 0); wainscot(s.x0, s.x1, 60, WALL, PINE); pane(130, 22, 28, 32, True, GOLD, 'hill', ('fishbowl', 'sprout'), 2)
    for x, c_ in ((92, GOLD), (196, ROSE)):                                   # bird cages
        seam([(x, 14), (x, 22)], BRASS, 3); kit.d.arc((x - 11, 20, x + 11, 44), 180, 360, fill=tone(BRASS, 3.6)); [seam([(x + q, 24 + abs(q) // 3), (x + q, 50)], BRASS, 3.8 if q < 0 else 2.6) for q in (-11, -7, -3, 1, 5, 11)]; b(x - 12, 50, 25, 3, BRASS[1]); b(x - 12, 50, 24, 1, BRASS[4]); ball(x, 42, 4, 4.4, c_, .6); ball(x + 1, 36, 3, 3, c_, .8); b(x + 4, 36, 2, 1, ORANGE[3]); b(x + 1, 35, 1, 1, OAK[0]); seam([(x - 7, 47), (x + 7, 47)], OAK, 3)
    bracket(20, 38, 48, ('toy', 'wool', 'feeder'), 3, PINE); bracket(20, 56, 48, ('feeder', 'jar', 'toy'), 5, PINE); bracket(222, 38, 48, ('toy', 'jar'), 6, PINE); bracket(222, 56, 48, ('wool', 'feeder'), 7, PINE); ceiling(s.x0, s.x1, PINE); garland(s.x0 + 4, 86, 15, 4, (BLUE, GOLD, ROSE)); garland(202, s.x1 - 4, 15, 4, (BLUE, GOLD, ROSE))
    boarded(s.x0, s.x1, WALL, s.low, PINE, 12, 7, .3); rug(144, 178, 100, 56, BLUE, CREAM, 'paw', True); s.lanterns(74, 214); s.sun(130, 40, 28); s.light(144, 180, 130, .5); s.close('Pet', .42, door=144)


def Construction():
    s = Room(*SHOP); papered(s.x0, s.x1, 9, 62, ['6c4434', '94644c', 'c0906c', 'e0b890', 'f4d8b4', 'fff0d8'], 'damask', None, .1); wainscot(s.x0, s.x1, 58, WALL, REDWOOD); pane(86, 21, 28, 32, True, TEAL, 'hill', ('vase',), 1); pane(174, 21, 28, 32, True, TEAL, 'hill', ('clock', 'vase'), 5)
    frame(24, 20, 34, 26); frame(228, 18, 30, 34, lambda a, e: tone(SKINS, 4) if math.hypot(a - 12, e - 11) < 5.4 else tone(OAK, 1.6) if math.hypot(a - 12, e - 9) < 7.4 else tone(RED, 3 - a * .05) if e > 17 and abs(a - 12) < e * .42 else tone(TEAL, 1.4 + a * .04)); face(128, 18, 32, 34, lambda a, e: None if math.hypot((a - 15.5) / 16, (e - 16.5) / 17) > 1 else tone(BRASS, 3.8 - (a + e) * .03) if math.hypot((a - 15.5) / 12.6, (e - 16.5) / 13.6) > 1 else tone(GLASS, 2.6 + (1.4 if (a + e) % 23 < 4 else 0) + e * .03)); [bracket(x, 56, 30, ('clock', 'vase', 'books', 'cloths'), x, OAK) for x in (26, 230)]
    ceiling(s.x0, s.x1); parquet(s.x0, s.x1, WALL, s.low, PINE, 3); rug(144, 176, 116, 58, TEAL, GOLD, 'rose'); s.lanterns(70, 218, size=1.5); s.sun(86, 40, 28); s.sun(174, 40, 28); s.light(144, 178, 130, .48); s.close('Construction', .41, door=144)


def Wedding():
    s = Room(*SHOP, WHITEWOOD); papered(s.x0, s.x1, 9, 62, ['8c6478', 'b48c98', 'dcb8b8', 'f4d8d0', 'fff0e6', 'fffaf4'], 'damask', None, .1); wainscot(s.x0, s.x1, 60, WALL, WHITEWOOD); pane(72, 20, 26, 34, True, LINEN, 'hill', ('bouquet',), 1); pane(190, 20, 26, 34, True, LINEN, 'hill', ('bouquet',), 5)
    drape(112, 10, 30, 70, ROSE, 6, .3, GOLD, -.6, 2); drape(146, 10, 30, 70, ROSE, 6, .1, GOLD, .6, 3); face(124, 18, 40, 62, lambda a, e: None if e < 20 and math.hypot(a - 19.5, e - 20) > 20 else tone(BRASS, 4 - (a + e) * .02) if a < 3 or a > 36 or (e < 20 and math.hypot(a - 19.5, e - 20) > 17) or e > 59 else tone(GLASS, 2.8 + (1.5 if (a - e) % 29 < 5 else 0) + e * .015)); leaves(144, 17, 24, 5, 60, seed=3, blooms=(ROSE, LINEN, RED)); [leaves(144 + q * 21, 46, 3.6, 28, 60, seed=5 + q, blooms=(ROSE, LINEN)) for q in (-1, 1)]
    bracket(18, 40, 44, ('ring', 'gift', 'bouquet'), 2, WHITEWOOD); bracket(18, 57, 44, ('gift', 'ring', 'vase'), 3, WHITEWOOD); bracket(226, 40, 44, ('bouquet', 'gift'), 5, WHITEWOOD); bracket(226, 57, 44, ('ring', 'gift', 'vase'), 6, WHITEWOOD)
    ceiling(s.x0, s.x1, WHITEWOOD); [drape(x, 9, 44, 9, LINEN, 8, .2, None, 0, x) for x in (16, 62, 182, 228)]; parquet(s.x0, s.x1, WALL, s.low, ['5c3a34', '886050', 'b88e74', 'dcb898', 'f2dabc', 'fff2de'], 5); rug(144, 172, 66, 146, RED, GOLD, 'heart', fringe=False); strewn(116, 172, 100, 246, 60, ROSE, 6, 2)
    s.lanterns(66, 222, size=1.4); s.sun(72, 40, 26); s.sun(190, 40, 26); s.light(144, 60, 80, .4); s.light(144, 180, 134, .48); s.close('Wedding', .43, door=144)


def Brewery():
    s = Room(*SHOP, DARK); face(s.x0, 9, s.W, 54, rubble(['34221c', '54382c', '785240', '9c7054', 'bc9070', 'dcb890'], s.W, 54, .1, 7, 4)); wainscot(s.x0, s.x1, 60, WALL, DARK); [timber(x - 4, 9, 8, WALL - 9, DARK, .5) for x in (72, 216)]
    for x in (94, 144, 194): ball(x, 38, 19, 19, DARK, .2, .8); ball(x, 38, 15.6, 15.6, PINE, -.5, 1.0); [seam([(x + q, 38 - math.sqrt(230 - q * q)), (x + q, 38 + math.sqrt(230 - q * q))], OAK, 1.3) for q in (-10, -5, 0, 5, 10)]; kit.d.ellipse((x - 19, 19, x + 19, 57), outline=tone(STEEL, 3.4), width=2); b(x - 2, 46, 5, 3, BRASS[4]); b(x - 1, 49, 3, 5, BRASS[2]); b(x - 4, 44, 9, 2, BRASS[3])
    [bracket(x, y, 44, ('mug', 'bottle', 'mug'), x + y, DARK, 1) for x in (18, 226) for y in (36, 56)]; ceiling(s.x0, s.x1, DARK); leaves(144, 13, 128, 4, 200, GREEN, 6, (GOLD,), 2.2)
    boarded(s.x0, s.x1, WALL, s.low, OAK, 14, 9, .4); rug(144, 178, 96, 48, REDWOOD, GOLD, 'diamond'); s.lanterns(72, 144, 216, k=.6, size=1.3); s.light(144, 180, 130, .5); s.close('Brewery', .36, (.46, .38, .58), (1.16, 1.0, .78), door=144)


def Fishing():
    s = Room(*SHOP, GREYWOOD); planked(s.x0, 9, s.W, 54, ['1c3448', '2c5064', '4a7888', '78a4a8', 'accccA'.lower(), 'dcf0e4'], 10, .1, True, 4); wainscot(s.x0, s.x1, 60, WALL, GREYWOOD); pane(86, 22, 26, 30, True, BLUE, 'sea', ('shell',), 2); pane(176, 22, 26, 30, True, BLUE, 'sea', ('shell',), 6)
    for i in range(13):                                                       # a net with floats
        [seam([(16 + i * 5, 14), (16 + i * 5 + q * 26, 14 + 26 - abs(i - 6) * 1.6)], STRAW, 2.6) for q in (-.5, .5) if 14 < 16 + i * 5 + q * 26 < 82]
    [ball(22 + i * 11, 40 - abs(i - 2.5) * 3 + 3, 3, 3, (RED, CREAM)[i % 2], .6) for i in range(6)]; kit.d.ellipse((130, 20, 158, 48), outline=tone(OAK, 1), width=5); kit.d.ellipse((131, 21, 157, 47), outline=tone(PINE, 3), width=3); [seam([(144, 34), (144 + math.cos(i * math.pi / 4) * 17, 34 + math.sin(i * math.pi / 4) * 17)], PINE, 3.6, 2) for i in range(8)]; ball(144, 34, 4, 4, BRASS, .6)
    ball(238, 34, 18, 7, TEAL, .4); kit.d.polygon([(255, 34), (268, 25), (265, 34), (268, 43)], fill=tone(TEAL, 2.6)); ball(232, 37, 13, 3, CREAM, .5, line=False); b(224, 31, 2, 2, BLACK[0]); seam([(228, 30), (229, 38)], TEAL, 1.2); [seam([(236 + i * 5, 27), (240 + i * 5, 24)], TEAL, 2) for i in range(4)]; b(222, 46, 34, 4, OAK[1]); b(222, 46, 33, 3, OAK[4]); bracket(222, 58, 48, ('lure', 'shell', 'rope'), 4, GREYWOOD); bracket(18, 58, 48, ('rope', 'lure', 'jar'), 7, GREYWOOD)
    ceiling(s.x0, s.x1, GREYWOOD); boarded(s.x0, s.x1, WALL, s.low, ['2c2a30', '4c4a4c', '746e68', 'a09684', 'c8bca0', 'e8dcc0'], 13, 4); rug(144, 180, 96, 46, BLUE, CREAM, 'wave'); s.lanterns(70, 218, ramp=BRASS); s.sun(86, 40, 26); s.sun(176, 40, 26); s.light(144, 180, 130, .46); s.close('Fishing', .42, door=144)


def OrangeFarm():
    s = Room(*SHOP); framed(s.x0, s.x1, 9, 62, 'cream', (s.x0 + 3, 70, 124, 164, 218, s.x1 - 4), True, 4); wainscot(s.x0, s.x1, 60, WALL, OAK); pane(84, 22, 26, 32, True, ORANGE, 'hill', ('jar',), 3); pane(178, 22, 26, 32, True, ORANGE, 'hill', ('jar',), 7)
    bracket(20, 40, 44, ('jar', 'basket'), 2); bracket(20, 57, 44, ('jar', 'bottle'), 3); bracket(224, 40, 44, ('basket', 'jar'), 4); bracket(224, 57, 44, ('bottle', 'jar'), 5); frame(129, 22, 30, 32, lambda a, e: tone(GREEN, 2 + noise(a, e, 1)) if e > 18 else tone(SKY, 3)); ball(144, 37, 8, 8, ORANGE, .4); leaves(147, 28, 4, 2.4, 8, seed=2, size=2)
    ceiling(s.x0, s.x1); leaves(144, 13, 126, 5, 280, seed=12, blooms=(LINEN,)); [ball(24 + i * 20 + (i * 7) % 5, 17 + (i * 5) % 6, 3.6, 3.6, ORANGE, .5) for i in range(13)]; boarded(s.x0, s.x1, WALL, s.low, PINE, 14, 11, .2); rug(144, 178, 100, 54, ORANGE, CREAM, 'sun', True)
    s.lanterns(70, 218); s.sun(84, 40, 26); s.sun(178, 40, 26); s.light(144, 180, 130, .48); s.close('OrangeFarm', .41, door=144)


def FishFarm():
    s = Room(*SHOP, GREYWOOD); face(s.x0, 9, s.W, 56, rubble(['24383c', '3a565a', '587c7c', '80a49c', 'acccbc', 'd8ecd8'], s.W, 56, .1, 8, 5)); wainscot(s.x0, s.x1, 62, WALL, GREYWOOD)
    for x, w in ((26, 62), (200, 62), (108, 72)):                             # tanks let into the wall
        timber(x - 4, 18, w + 8, 40, GREYWOOD, .4); face(x, 22, w, 32, lambda a, e: tone(BLUE, 4.4 - e * .09 + (.8 if noise(a * .16 + e * .07, 1, x) > .62 else 0) + (noise(a * .3, e * .4, 2) - .5) * .4) if e < 28 else tone(GOLD, 2.6 + noise(a, e, 3) * 1.4)); dice = random.Random(x)
        for i in range(w // 9): X = x + 4 + i * 9 + dice.randint(-2, 2); [seam([(X + math.sin(j * .9) * 1.4, 50 - j * 3), (X + math.sin(j * .9 + .9) * 1.4, 47 - j * 3)], GREEN, 2 + j * .4) for j in range(dice.randint(2, 6))]
        for i in range(w // 16): X, Y, c_, q = x + 8 + i * 15, 28 + dice.randint(0, 14), dice.choice((ORANGE, GOLD, RED, LINEN)), dice.choice((-1, 1)); ball(X, Y, 4, 2.2, c_, .6); kit.d.polygon([(X - q * 3, Y), (X - q * 7, Y - 3), (X - q * 7, Y + 3)], fill=tone(c_, 2.6)); put(X + q * 2, Y - 1, BLACK, 0)
        [put(x + dice.randint(2, w - 3), 24 + dice.randint(0, 20), GLASS, 5) for _ in range(12)]; [seam([(x + 3 + i, 30 - i), (x + 3 + i, 30 - i)], GLASS, 5) for i in range(6)]; lamp(x + w / 2, 36, 58, 'c')
    ceiling(s.x0, s.x1, GREYWOOD); leaves(144, 12, 126, 4, 160, seed=14, blooms=(ROSE, LINEN)); flagged(s.x0, s.x1, WALL, s.low, ['26343c', '3c5058', '5c747c', '86a09e', 'b0c8bc', 'd8e8d8'], 18, 7, True); rug(144, 180, 92, 46, TEAL, LINEN, 'wave', True)
    s.lanterns(96, 192, kind='l'); [s.light(x, 66, 78, .44) for x in (57, 144, 231)]; s.light(144, 178, 126, .46); s.close('FishFarm', .40, (.40, .50, .70), (1.06, 1.03, .92), door=144)


def ApeLoan():
    s = Room(*SHOP, DARK); papered(s.x0, s.x1, 9, 60, RED, 'damask', None, -.2); wainscot(s.x0, s.x1, 56, WALL, DARK); [timber(x - 4, 9, 8, WALL - 9, DARK, .6) for x in (76, 212)]
    def ape(a, e):                                                            # himself, in oils
        u, w_ = a - 18, e - 15
        if math.hypot(u, w_ + 1) < 8 or math.hypot(abs(u) - 9, w_) < 3: return tone(SKINS, 4.2) if math.hypot(u * .9, w_ - 1.6) < 5 or math.hypot(abs(u) - 9, w_) < 1.6 else tone(OAK, 2.2)
        return tone(BLACK, 1.6 + (3 if abs(u) < 2 else 0)) if w_ > 6 and abs(u) < 5 + w_ * .7 else tone(GREEN, 1 + a * .03)
    frame(123, 16, 42, 38, ape); b(140, 27, 2, 2, BLACK[0]); b(147, 27, 2, 2, BLACK[0]); seam([(140, 36), (144, 38), (149, 35)], OAK, .4); b(133, 20, 22, 2, BLACK[1]); b(137, 13 + 4, 14, 4, BLACK[2]); [banner(x, 18, 20, 36, GREEN, lambda x_, y_: ball(x_, y_, 5, 5, GOLD, .6)) for x in (92, 176)]; bracket(20, 38, 48, ('coins', 'ingots', 'books'), 2, DARK); bracket(20, 55, 48, ('books', 'coins'), 3, DARK); bracket(220, 38, 48, ('ingots', 'coins'), 4, DARK); bracket(220, 55, 48, ('coins', 'books'), 5, DARK)
    ceiling(s.x0, s.x1, DARK); checked(s.x0, s.x1, WALL, s.low, BLACK, ['4c4440', '746860', 'a09484', 'c8bca4', 'e8dec4', 'fff8e0'], 16, 4, -.1); rug(144, 172, 74, 146, RED, GOLD, 'coin', fringe=False)
    s.lanterns(84, 204, size=1.6); s.light(144, 40, 70, .5); s.light(144, 178, 128, .5); s.light(40, 160, 80, .2); s.light(250, 160, 80, .2); s.close('ApeLoan', .36, (.46, .36, .58), (1.14, 1.0, .82), door=144)


# ---- the house of the hero -------------------------------------------------------------------------------------------------------------
def Home1():
    """One warm room: a hearth, a window over the hill, herbs under the beam."""
    s = Room(288, 192, 7); framed(s.x0, s.x1, 9, 62, 'cream', (s.x0 + 3, 100, 202, s.x1 - 4)); wainscot(s.x0, s.x1, 60, WALL, OAK); hearth(151, WALL, 62, 66); pane(40, 22, 30, 34, True, RED, 'hill', ('sprout', 'books'), 1); pane(231, 22, 30, 34, True, RED, 'hill', ('vase', 'sprout'), 4); frame(207, 28, 16, 20); bracket(78, 50, 18, ('jar', 'mug'), 3); ceiling(s.x0, s.x1); [herbs(x, 17, GREEN, c_, 12) for x, c_ in ((18, VIOLET), (28, None), (274, GOLD), (284, None))]
    boarded(s.x0, s.x1, WALL, s.low, PINE, 13, 21, .1); rug(151, 176, 120, 62, RED, GOLD, 'rose'); s.lanterns(100, 202); s.light(151, WALL - 8, 110, .62); s.sun(40, 40, 30, 122); s.sun(231, 40, 30, 122); s.light(151, 180, 140, .40); s.close('Home1', .40, door=151)


def Home2():
    """A parlour with a hearth between tall windows, books on one side and a kitchen wall on the other."""
    s = Room(528, 336, 7); W = s.w; papered(s.x0, s.x1, 9, 62, ['4a6450', '6c8a6c', '98b48e', 'c0d4ac', 'dcead0', 'f2faea'], 'leaf', None, .1); wainscot(s.x0, s.x1, 58, WALL, OAK); [timber(x - 4, 9, 8, WALL - 9, OAK, .3) for x in (118, 210, 332, 424)]
    hearth(271, WALL, 78, 70, mantel=('clock', 'vase', 'wax', 'books', 'orb')); [pane(x, 20, 30, 36, True, TEAL, 'hill', ('sprout', 'vase'), x) for x in (149, 363)]; [pane(x, 20, 26, 36, True, TEAL, 'hill', ('books', 'sprout'), x) for x in (30, 486)]
    [bracket(66, y, 46, ('books', 'vase', 'books'), y) for y in (36, 54)]; [bracket(430, y, 48, ('jar', 'mug', 'bottle', 'basket'), y + 3) for y in (36, 54)]; frame(186, 26, 18, 22); frame(340, 26, 18, 22, lambda a, e: tone(SKY, 1.5 + e * .2) if e < 11 else tone(BLUE, 3 + (e % 3 == 0))); ceiling(s.x0, s.x1); garland(214, 328, 13, 4, (RED, GOLD, CREAM)); [herbs(x, 17, GREEN, c_, 12) for x, c_ in ((434, None), (446, VIOLET), (458, GOLD), (470, None))]
    boarded(s.x0, s.x1, WALL, s.low, PINE, 14, 23, .1); rug(271, 236, 210, 116, TEAL, GOLD, 'rose'); rug(96, 326, 92, 60, RED, CREAM, 'diamond'); rug(446, 326, 92, 60, RED, CREAM, 'diamond'); s.lanterns(118, 210, 332, 424, reach=128); s.light(271, WALL - 6, 130, .62); [s.sun(x, 40, 30, 140) for x in (149, 363, 30, 486)]; s.light(271, 260, 230, .42); s.light(96, 300, 130, .24); s.light(446, 300, 130, .24); s.close('Home2', .38, door=271)


def Home3():
    """The great hall: two hearths, windows to the ceiling, banners, and a carpet a street long."""
    s = Room(720, 432, 7, DARK); papered(s.x0, s.x1, 9, 62, ['2c1c48', '48306c', '6c4c90', '9470b4', 'bc9cd4', 'e0ccf0'], 'damask', None, 0); wainscot(s.x0, s.x1, 56, WALL, DARK); [timber(x - 5, 9, 10, WALL - 9, DARK, .7) for x in (92, 184, 292, 442, 550, 642)]; [b(x - 7, 9 + y, 14, 3, BRASS[3 - y // 60]) for x in (92, 184, 292, 442, 550, 642) for y in (6, 70)]
    [hearth(x, WALL, 74, 70, ['3c3440', '5c5060', '847684', 'aca0a4', 'd0c8c4', 'f0ece0'], ('clock', 'vase', 'wax', 'orb', 'gift'), x) for x in (138, 596)]; [pane(x, 17, 36, 42, True, VIOLET, 'hill', ('vase', 'sprout'), x) for x in (220, 478)]; [pane(x, 17, 32, 42, True, VIOLET, 'hill', ('sprout', 'books'), x) for x in (32, 670)]
    drape(304, 10, 34, 70, RED, 7, .2, GOLD, -.6, 2); drape(396, 10, 34, 70, RED, 7, 0, GOLD, .6, 3); frame(338, 15, 58, 44, lambda a, e: tone(SKY, .8 + e * .16) if e < 20 - 5 * math.exp(-((a - 26) / 11) ** 2) else tone(VIOLET, 2.4 + a * .02) if e < 24 else tone(GREEN, 3.4 - e * .03 + noise(a * .5, e * .5, 1))); ball(384, 26, 4, 4, GOLD, 1, line=False); [banner(x, 17, 18, 40, BLUE, lambda x_, y_: ball(x_, y_, 4.4, 4.4, GOLD, .6)) for x in (268, 448)]
    ceiling(s.x0, s.x1, DARK, 50); parquet(s.x0, s.x1, WALL, s.low, OAK, 9); rug(367, 280, 300, 170, RED, GOLD, 'star'); [rug(x, 330, 130, 90, VIOLET, GOLD, 'rose', True) for x in (112, 622)]; s.lanterns(92, 184, 292, 442, 550, 642, reach=140, size=1.6); [s.light(x, WALL - 6, 130, .6) for x in (138, 596)]; [s.sun(x, 40, 36, 170, 34) for x in (220, 478, 32, 670)]; s.light(367, 290, 300, .44); [s.light(x, 330, 150, .28) for x in (112, 622)]; s.close('Home3', .44, door=367)


def loft(x0, x1, seed):
    """The hay loft: a dark gap over the great beam, full of bales and loose hay hanging over the edge."""
    face(x0, 12, x1 - x0, 22, lambda a, e: tone(BLACK, .5 + e * .05)); dice = random.Random(seed); x = x0 + 2
    while x < x1 - 14:
        w, h = dice.randint(20, 28), dice.choice((10, 12, 17)); w = min(w, x1 - 2 - x); s = dice.random() * 50
        face(x, 34 - h, w, h, lambda a, e: tone(STRAW, .6) if a in (0, w - 1) or e == 0 else tone(STRAW, 2.7 + (1.0 if e == 1 else 0) - e * .04 + (noise(a * .33 + s, e * 1.3, 4) - .5) * 3)); [b(x + q, 34 - h, 2, h, REDWOOD[1]) for q in (5, w - 8)]; x += w + dice.randint(0, 3)
    for _ in range(round((x1 - x0) / 3)): x, L = dice.uniform(x0 + 3, x1 - 3), dice.uniform(3, 11); seam([(x, 31), (x + dice.uniform(-2, 2), 33 + L * .5), (x + dice.uniform(-3, 3), 33 + L)], STRAW, dice.uniform(2, 5))


def horseshoe(x, y): kit.d.arc((x - 5, y - 6, x + 5, y + 5), 130, 410, fill=tone(STEEL, 1), width=3); kit.d.arc((x - 5, y - 6, x + 5, y + 5), 140, 400, fill=tone(STEEL, 4.4), width=1)
def hung(x, y, kind):
    """A tool on its nail: fork, rake, shovel, sickle or a coil of rope."""
    b(x - 1, y - 2, 3, 2, STEEL[1])
    if kind == 'rope': [kit.d.arc((x - 6 + q, y + q, x + 6 - q, y + 15 - q), 0, 360, fill=tone(STRAW, 2 + q), width=1) for q in range(4)]; return
    if kind == 'sickle': kit.d.arc((x - 8, y, x + 6, y + 14), 180, 400, fill=tone(STEEL, 1.2), width=3); kit.d.arc((x - 8, y, x + 6, y + 14), 190, 390, fill=tone(STEEL, 4.6), width=1); b(x + 3, y + 10, 3, 8, OAK[3]); return
    tube(x - 1, y, 3, 26, PINE, .2)
    if kind == 'fork': b(x - 5, y + 25, 11, 2, STEEL[2]); [b(x + q, y + 26, 1, 9, STEEL[4]) for q in (-5, 0, 5)]
    if kind == 'rake': b(x - 7, y + 25, 15, 3, OAK[2]); [b(x + q, y + 28, 1, 4, OAK[4]) for q in range(-7, 8, 3)]
    if kind == 'shovel': ball(x, y + 29, 4.6, 6, STEEL, .3)


def Barn():
    """Red boards and great oak posts under a loft of hay; stalls along the back wall, clean straw to both sides of a worn threshing floor."""
    s = Room(480, 360, 9, REDWOOD); posts = (s.x0 + 5, 86, 168, s.mid - 38, s.mid + 38, 330, 412, s.x1 - 6); planked(s.x0, 9, s.W, WALL - 9, REDWOOD, 7, .2, seed=6, line=False)
    face(s.x0, WALL - 17, s.W, 17, rubble(ROCK, s.W, 17, .1, 6, 8)); [loft(a, c_, i + 3) for i, (a, c_) in enumerate(((s.x0, 86), (86, 168), (330, 412), (412, s.x1)))]
    for a, c_ in zip(posts, posts[1:]): a != s.mid - 38 and [slant(a if q > 0 else c_, 58, (a + c_) / 2, 38, 4) for q in (1, -1)]
    # the hayloft door in the middle, with the evening behind it, and a ladder up to the loft on either side
    pane(round(s.mid - 21), 20, 42, 42, True, None, 'hill', None, 4); [timber(s.mid + q * 23 - 3 + (0 if q > 0 else -1), 18, 7, WALL - 32, OAK, .9, False) for q in (-1, 1)]
    for x in (127, 371): pane(x - 11, 40, 22, 22, True, None, 'hill', None, x)
    timber(s.x0, 34, 168 - s.x0, 7, OAK, .7, True); timber(330, 34, s.x1 - 330, 7, OAK, .7, True); [timber(x - 5, 9, 10, WALL - 9, OAK, .5) for x in posts]; [b(x - 6, y, 12, 3, STEEL[2]) for x in posts for y in (36, WALL - 20)]
    for x in (186, 312): [timber(x + q, 30, 3, WALL - 31, PINE, .5, False) for q in (-7, 5)]; [timber(x - 5, y, 11, 2, PINE, 1.0, True) for y in range(36, WALL - 4, 8)]
    [hung(x, y, k) for x, y, k in ((30, 46, 'rope'), (62, 44, 'sickle'), (104, 43, 'fork'), (150, 43, 'rake'), (348, 43, 'shovel'), (393, 43, 'fork'), (434, 44, 'rope'), (466, 44, 'sickle'))]; [horseshoe(x, 26) for x in (s.mid - 38, s.mid + 38)]
    ceiling(s.x0, s.x1, OAK, 41); board(round(s.mid), 14, 'BARN', '7a2a22', pad=4)
    # the floor: beaten earth under straw, and boards down the middle
    a0, a1 = round(s.mid - 74), round(s.mid + 74); earth = ['3a2618', '5a3c22', '7c5630', '9c7040', 'ba8c54', 'd4ac70']
    bed = lambda x, y: noise(x * .030, y * .036, 9) * .8 + noise(x * .12, y * .13, 4) * .35 + .16 * (1 - min(1, min(x - s.x0, s.x1 - x) / 70))
    face(s.x0, WALL, s.W, s.H, lambda a, e: tone(STRAW, 1.5 + (bed(s.x0 + a, WALL + e) - .52) * 3.4 + (noise(a * .5, e * 1.1, 6) - .5) * 1.6) if bed(s.x0 + a, WALL + e) > .52 else tone(earth, 2.5 + (noise(a * .09, e * .11, 5) - .5) * 2.0 + (noise(a * .6, e * .7, 2) - .5) * 1.3)); boarded(a0, a1, WALL, s.low, PINE, 14, 31, -.1)
    dice = random.Random(12); deep = lambda x, y: (noise(x * .030, y * .036, 9) - .42) * 3.2 + .5 * (1 - min(1, abs(min(x - s.x0, s.x1 - x)) / 90))
    for _ in range(14000):
        x, y = dice.uniform(s.x0 + 2, s.x1 - 2), dice.uniform(WALL + 2, s.low - 2); aisle = a0 - 6 < x < a1 + 6
        if dice.random() > ((.035 + .16 * max(0, 1 - min(x - a0, a1 - x) / 20)) if aisle else .30 + deep(x, y) * .5): continue
        L, w = dice.uniform(3, 8), dice.uniform(-.9, .9); seam([(x, y), (x + math.cos(w) * L, y + math.sin(w) * L)], STRAW, dice.uniform(1.4, 5.2))
    [timber(x - 3, WALL, 6, s.H, OAK, .2 if x < s.mid else -.2, False) for x in (a0, a1)]; [b(x - 3, y, 6, 2, STEEL[2]) for x in (a0, a1) for y in range(WALL + 24, s.low, 60)]
    s.lanterns(86, 168, 330, 412, reach=130, size=1.5, kind='l'); [s.light(x, y, 150, .34) for x in (100, 398) for y in (190, 340)]; s.light(s.mid, 260, 190, .42); s.sun(s.mid - 20, 40, 40, 190, 30); [s.sun(x - 11, 50, 22, 120, 24) for x in (127, 371)]; s.close('Barn', .44, door=round(s.mid))


def flames():
    """The fire of a hearth: six pictures."""
    for f in range(6):
        begin(34, 34); dice = random.Random(3)
        for r, h, ramp_, k in ((13, 26, RED, 3.2), (10.5, 21, ORANGE, 2.6), (7.6, 16, ORANGE, 4), (4.6, 11, GOLD, 4.6)):
            def at(a, e):
                t = (31 - e) / h
                if not 0 <= t < 1: return None
                w = r * (1 - t) ** .7 * (.75 + .5 * noise(a * .22 + 3, t * 3 - f * .55, 5)); x = 17 + math.sin(t * 5 - f * 1.05) * 2.4 * t; tongue = .5 + .5 * math.sin(a * .95 + f * 1.05 + t * 3); return tone(ramp_, k - t * .6) if abs(a - x) < w * (1 - .55 * t * (1 - tongue)) else None
            face(0, 0, 34, 34, at)
        for i in range(4): t = (f / 6 + i / 4) % 1; put(17 + math.sin(i * 2.4 + t * 4) * 9, 26 - t * 24, GOLD, 5 - t * 3)
        keep(f'r_flames-{f}', 17, 32)


# ---- what stands in the shops ----------------------------------------------------------------------------------------------------------
def cabinet(name, kinds, ramp=OAK, w=58, h=64, boards_=3, seed=1, crown=None, back=None, foot='doors'):
    """A tall cupboard full of the shop's own goods."""
    begin(w + 6, h + 22); x, y = 3, 18; planked(x, y, w, h, ramp, 7, -1.5, seed=seed); low = 14 if foot == 'doors' else 5; inner = h - low - 5; step = inner / boards_
    face(x + 4, y + 5, w - 8, inner, lambda a, e: tone(back or ramp, .7 + .9 * e / inner - (.6 if a < 3 or a > w - 12 else 0) + (noise(a // 7, 1, seed) - .5) * .5)); [timber(x + q, y, 5, h, ramp, .4, False) for q in (0, w - 5)]
    for i in range(boards_): g = round(y + 5 + step * (i + 1)) - 3; stock(x + 6, x + w - 6, g, kinds, random.Random(seed * 17 + i)); timber(x + 3, g, w - 6, 4, ramp, 1.0, True); b(x + 5, g + 4, w - 10, 1, ramp[0])
    if foot == 'doors': [(timber(x + 4 + i * (w - 8) / 2, y + h - low, (w - 8) / 2, low - 2, ramp, .2), face(x + 7 + i * (w - 8) / 2, y + h - low + 3, (w - 8) / 2 - 6, low - 8, lambda a, e: tone(ramp, 1.6)), b(x + (w / 2 - 4 if i == 0 else w / 2 + 2), y + h - low + 4, 2, 2, BRASS[4])) for i in range(2)]
    timber(x - 3, y - 4, w + 6, 6, ramp, 1.0, True); b(x - 1, y + 2, w + 2, 1, ramp[0]); crown and crown(x, x + w, y - 4); shade(w / 2 + 3, y + h, w / 2, 2); keep(name, w / 2 + 3, y + h + 1)


def bar(name, kinds, front=OAK, topc=PINE, w=104, style='panels', cloth_=None, seed=2, extra=None):
    """The counter: a front of its own, a polished top, and what lies ready on it."""
    begin(w + 4, 62); x, g = 2, 58; top_ = 30
    if style == 'panels':
        planked(x + 2, top_, w - 4, g - top_, front, 8, -.4, seed=seed); n = max(2, (w - 8) // 24); q = (w - 8) / n
        for i in range(n): timber(x + 5 + i * q, top_ + 6, q - 3, g - top_ - 10, front, .4); face(x + 8 + i * q, top_ + 9, q - 9, g - top_ - 16, lambda a, e: tone(cloth_ or front, 2.0 + (noise(a * .4, e * .3 + i, 2) - .5) - e * .03)); ball(x + 5 + i * q + (q - 3) / 2, top_ + 6 + (g - top_ - 10) / 2, 2, 2, BRASS, .5)
    elif style == 'stone': face(x + 2, top_, w - 4, g - top_, rubble(front, w - 4, g - top_, 0, 7, seed))
    elif style == 'crates': [timber(x + 2 + j * (w - 4) / 4, top_, (w - 4) / 4, g - top_, front, .1) or [timber(x + 3 + j * (w - 4) / 4, top_ + 5 + i * 7, (w - 4) / 4 - 2, 6, front, .5, True, seed=i + j) for i in range(3)] for j in range(4)]
    elif style == 'drape': planked(x + 2, top_, w - 4, g - top_, front, 8, -.4); [drape(x + 3 + i * (w - 6) / 4, top_, (w - 6) / 4 + 1, g - top_ - 1, cloth_ or RED, 6, 0, GOLD, 0, i) for i in range(4)]
    elif style == 'glass':
        timber(x + 2, top_, w - 4, g - top_, front, .2); face(x + 5, top_ + 4, w - 10, 17, lambda a, e: tone(GLASS, .8 + e * .06)); stock(x + 8, x + w - 8, top_ + 19, kinds, random.Random(seed + 5)); b(x + 5, top_ + 19, w - 10, 1, front[4]); [seam([(x + 12 + i * 26 + j, top_ + 19 - j), (x + 12 + i * 26 + j, top_ + 19 - j)], GLASS, 5) for i in range((w - 14) // 26) for j in range(15)]
    timber(x + 2, g - 4, w - 4, 4, front, -.6, True); timber(x - 2, top_ - 7, w + 4, 9, topc, .9, True); b(x, top_ + 2, w, 1, front[0]); face(x, top_ - 6, w, 2, lambda a, e: tone(topc, 4.6 - (noise(a * .2, 1, seed)) * .9)); dice = random.Random(seed)
    till(x + w - 24, top_ - 4); lampish(x + w - 38, top_ - 4); stock(x + 4, x + w - 44, top_ - 4, kinds, dice, 3); extra and extra(x, g, w); shade(w / 2 + 2, g, w / 2, 2); keep(name, w / 2 + 2, g + 1)


def till(x, g): b(x, g - 8, 18, 8, BRASS[0]); b(x + 1, g - 8, 16, 7, BRASS[2]); b(x + 1, g - 8, 16, 1, BRASS[5]); kit.d.polygon([(x + 2, g - 8), (x + 5, g - 18), (x + 16, g - 18), (x + 16, g - 8)], fill=tone(BRASS, .6)); kit.d.polygon([(x + 4, g - 9), (x + 6, g - 17), (x + 15, g - 17), (x + 15, g - 9)], fill=tone(BRASS, 3)); b(x + 7, g - 16, 7, 4, CREAM[5]); [b(x + 6 + i * 3, g - 11 + (i % 2), 2, 1, RED[3] if i == 1 else CREAM[4]) for i in range(3)]; b(x + 3, g - 5, 12, 1, BRASS[1]); b(x + 8, g - 4, 2, 1, BRASS[5])
def lampish(x, g): b(x + 1, g - 2, 7, 2, BRASS[1]); b(x + 1, g - 2, 6, 1, BRASS[4]); b(x + 4, g - 9, 1, 7, BRASS[3]); kit.d.polygon([(x, g - 9), (x + 2, g - 16), (x + 7, g - 16), (x + 9, g - 9)], fill=tone(ORANGE, 1.4)); kit.d.polygon([(x + 1, g - 10), (x + 3, g - 15), (x + 6, g - 15), (x + 8, g - 10)], fill=tone(GOLD, 4)); b(x + 3, g - 13, 3, 3, GOLD[5]); lamp(x + 4, g - 11, 40, 'l')


def table(x, g, w, h, ramp=OAK, cloth_=None): top_ = g - h; [tube(x + q, top_ + 4, 4, h - 4, ramp) for q in (3, w - 7)]; cloth_ and drape(x + 1, top_ + 1, w - 2, h * .62, cloth_, 6, .1, GOLD, 0, 1); timber(x, top_ - 3, w, 6, ramp, .9, True); cloth_ and cushion(x - 1, top_ - 4, w + 2, 7, cloth_, .9)


def special(name, w, h, paint, foot=None): begin(w, h); paint(w / 2, h - 3); keep(name, w / 2, h - 2 if foot is None else foot)
def shadow(x, g, w): shade(x, g, w, 2)


def seedbed(x, g): [timber(x - 28, g - 14 + i * 7, 56, 7, PINE, .1, True, seed=i) for i in range(2)]; face(x - 25, g - 18, 50, 5, lambda a, e: tone(OAK, 1.2 + noise(a, e, 1))); [leaves(x - 20 + i * 10, g - 22, 5, 7, 22, GREEN, i, (c_,), 2.4) for i, c_ in enumerate((RED, GOLD, VIOLET, ROSE, ORANGE))]; shadow(x, g, 27)
def stall(x, g):
    """The end of a stall, seen from its narrow side: a post, and boards running back to the wall."""
    for i in range(3): timber(x - 3, g - 50 + i * 3, 7, 44, (PINE, OAK, PINE)[i], .5 - i * .1, False)
    face(x - 3, g - 58, 7, 40, lambda a, e: tone(OAK, 3.4 + (.9 if a == 1 else -.9 if a > 4 else 0) - (1.6 if e % 12 == 0 else 0) + (noise(a * .7, e * .15, 3) - .5))); timber(x - 5, g - 26, 11, 26, OAK, .7, False); timber(x - 6, g - 30, 13, 5, OAK, 1.2, True); b(x - 5, g - 12, 11, 2, STEEL[3]); shadow(x, g, 7)
def trough(x, g):
    """A manger full of hay."""
    dice = random.Random(5); [slant(x + q * 26, g, x + q * 21, g - 14, 4) for q in (-1, 1)]; planked(x - 28, g - 19, 56, 13, PINE, 6, .2, True); timber(x - 30, g - 21, 60, 4, OAK, 1.0, True)
    for _ in range(120): a, L = dice.uniform(-26, 26), dice.uniform(3, 8); h = 9 * (1 - (a / 30) ** 2); y = g - 21 - dice.uniform(0, h); seam([(x + a, y), (x + a + dice.uniform(-4, 4), y - L * .5)], STRAW, 1.6 + (g - y - 18) * .22 + dice.uniform(0, 1.5))
    b(x - 30, g - 20, 60, 2, OAK[4]); shadow(x, g, 28)
def watertrough(x, g):
    """Stone, with the water up to the brim, and a bucket."""
    face(x - 28, g - 17, 50, 17, rubble(ROCK, 50, 17, .1, 6, 4)); face(x - 29, g - 22, 52, 9, lambda a, e: None if (a in (0, 51) and e in (0, 8)) else tone(ROCK, 4.4 - e * .1) if a < 3 or a > 48 or e < 2 or e > 6 else tone(BLUE, 2.4 + (2 if noise(a * .3, e * 1.4, 3) > .62 else 0) + (e == 2) * -1)); tube(x + 18, g - 11, 12, 12, PINE, .2, flare=lambda t: 1.1 - .2 * t); face(x + 19, g - 12, 10, 3, lambda a, e: tone(BLUE, 4)); kit.d.arc((x + 17, g - 21, x + 30, g - 6), 180, 360, fill=tone(STEEL, 3.4)); shadow(x, g, 29)
def nestbox(x, g):
    """Six boxes of straw on legs, eggs in some, and a hen who stays where she is."""
    [timber(x + q, g - 14, 4, 14, OAK, .2, False) for q in (-30, 26)]; timber(x - 32, g - 48, 64, 36, REDWOOD, .1); dice = random.Random(2)
    for i in range(6):
        X, Y = x - 29 + i % 3 * 20, g - 45 + i // 3 * 17; face(X, Y, 18, 14, lambda a, e: tone(BLACK, .6 + e * .08)); [seam([(X + dice.uniform(1, 16), Y + dice.uniform(9, 13)), (X + dice.uniform(1, 16), Y + dice.uniform(8, 13))], STRAW, dice.uniform(2, 5)) for _ in range(16)]
        if i in (1, 3): [ball(X + 6 + q * 5, Y + 9 - q % 2, 2.4, 3, CREAM, .8, line=False) for q in range(2)]
        if i == 4: ball(X + 9, Y + 7, 7, 5.4, LINEN, .4); ball(X + 14, Y + 2, 3, 3, LINEN, .6); b(X + 13, Y - 2, 3, 2, RED[3]); b(X + 17, Y + 2, 2, 1, ORANGE[3]); b(X + 14, Y + 1, 1, 1, BLACK[0])
    timber(x - 34, g - 52, 68, 6, OAK, 1.0, True); slant(x - 40, g, x - 24, g - 28, 3, PINE); shadow(x, g, 32)
def haystack(x, g):
    """Loose hay as high as a man, with the fork left in it."""
    tube(x + 9, g - 58, 3, 40, PINE, .4); b(x + 4, g - 60, 13, 3, OAK[3]); dice = random.Random(8); high = lambda a: 40 * max(0, 1 - abs(a / 33) ** 2.3)
    face(x - 33, g - 42, 66, 42, lambda a, e: tone(STRAW, 2.3 + (noise(a * .16, e * .5, 2) - .5) * 2 - (a - 33) * .02) if 42 - e < high(a - 32.5) else None)
    for _ in range(420):
        a = dice.uniform(-32, 32); y = dice.uniform(0, high(a)); L = dice.uniform(4, 10); w = a * .035 + dice.uniform(-.5, .5); seam([(x + a, g - y), (x + a + math.sin(w) * L, g - y + math.cos(w) * L * .6)] if y > L * .7 else [(x + a, g - y), (x + a + 4, g - y)], STRAW, 1.6 + y * .055 - a * .02 + dice.uniform(-.6, 1.3))
    shadow(x, g, 33)
def haycart(x, g):
    """A two-wheeled cart with the last load still on it."""
    dice = random.Random(4); slant(x + 22, g - 12, x + 42, g - 3, 3, OAK); high = lambda a: 20 * max(0, 1 - abs(a / 29) ** 2.6)
    face(x - 29, g - 45, 58, 24, lambda a, e: tone(STRAW, 2.6 + (noise(a * .16, e * .5, 7) - .5) * 2 - (a - 29) * .02) if 24 - e < high(a - 28.5) + 3 else None)
    for _ in range(200): a = dice.uniform(-28, 28); y = dice.uniform(0, high(a)); seam([(x + a, g - 22 - y), (x + a + dice.uniform(-6, 6), g - 24 - y + dice.uniform(0, 5))], STRAW, 1.9 + y * .11 + dice.uniform(-.5, 1.2))
    planked(x - 27, g - 24, 54, 13, REDWOOD, 6, .2, True); timber(x - 29, g - 26, 58, 4, OAK, 1.0, True)
    ball(x - 4, g - 10, 11, 10, OAK, .2); ball(x - 4, g - 10, 8, 7.4, DARK, -.6, line=False); [seam([(x - 4 - math.cos(q) * 8, g - 10 - math.sin(q) * 8), (x - 4 + math.cos(q) * 8, g - 10 + math.sin(q) * 8)], PINE, 3.6, 2) for q in (0, math.pi / 3, math.pi * 2 / 3)]; ball(x - 4, g - 10, 2.6, 2.6, STEEL, .6); shadow(x, g, 28)
def barrels(x, g): [(tube(x + a, g - 25 + e, 20, 25, OAK, .3, flare=lambda t: .9 + .28 * math.sin(math.pi * t)), [b(x + a, g - q + e, 20, 2, STEEL[3]) for q in (20, 7)], face(x + a + 2, g - 27 + e, 16, 5, lambda i, j: tone(fill, 3.4 + noise(i * .6, j, 2) * 1.6))) for a, e, fill in ((-23, -4, STRAW), (0, 0, RED))]; [ball(x + 5 + i * 4.4, g - 28 + (i % 2) * 2, 3.2, 3, RED, .6) for i in range(3)]; shadow(x, g, 22)
def milking(x, g):
    """The milking corner: churns, a stool and a pail."""
    churns(x - 10, g - 4); tube(x + 18, g - 9, 12, 9, PINE, .2); timber(x + 15, g - 12, 18, 4, PINE, 1.0, True); shadow(x + 24, g, 9)


def barrow(x, g): [slant(x + 10, g - 12, x + 27, g - 16 + q, 3, OAK) for q in (0, 4)]; kit.d.polygon([(x - 22, g - 22), (x + 16, g - 22), (x + 9, g - 7), (x - 14, g - 7)], fill=tone(GREEN, .5)); kit.d.polygon([(x - 20, g - 21), (x + 14, g - 21), (x + 8, g - 8), (x - 13, g - 8)], fill=tone(GREEN, 2.8)); seam([(x - 21, g - 21), (x + 14, g - 21)], GREEN, 5); ball(x - 16, g - 5, 6, 6, STEEL, -.4); ball(x - 16, g - 5, 3, 3, PINE, .2); b(x + 8, g - 7, 3, 7, OAK[2]); leaves(x - 3, g - 26, 18, 7, 60, seed=4, blooms=(ROSE, GOLD, LINEN)); shadow(x, g, 24)
def sacks(marks): return lambda x, g: ([sack(x - 24 + i * 15, g - (6 if i == 1 else 0), random.Random(i), 17, 20, CREAM, c_) for i, c_ in enumerate(marks)], sack(x - 14, g + 1, random.Random(8), 18, 17, PINE, marks[0]), sack(x + 4, g + 1, random.Random(9), 18, 16, CREAM, marks[-1]), shadow(x, g, 24))
def hay(x, g): [(face(x + a, g - 14 - e, 26, 14, lambda i, j: tone(STRAW, .5) if i in (0, 25) or j in (0, 13) else tone(STRAW, 3 + (noise(i * .3, j * 1.3, a) - .5) * 3.2)), b(x + a + 7, g - 14 - e, 2, 14, REDWOOD[2]), b(x + a + 17, g - 14 - e, 2, 14, REDWOOD[2])) for a, e in ((-27, 0), (1, 0), (-13, 13))]; shadow(x, g, 27)
def churns(x, g): [(tube(x + a, g - 22, 13, 22, STEEL, .5), tube(x + a + 3, g - 28, 7, 7, STEEL, .8), b(x + a + 1, g - 16, 11, 1, STEEL[1]), b(x + a + 1, g - 8, 11, 1, STEEL[1]), b(x + a + 2, g - 30, 9, 3, STEEL[1]), b(x + a + 2, g - 30, 8, 2, STEEL[4])) for a in (-20, -4)]; tube(x + 12, g - 12, 13, 12, PINE); face(x + 13, g - 13, 11, 3, lambda a, e: tone(LINEN, 5)); shadow(x, g, 22)
def nest(x, g): basket(x - 14, g, random.Random(3), CREAM, 28); ball(x, g - 13, 9, 7, LINEN, .3); ball(x + 8, g - 20, 4.4, 4.4, LINEN, .5); kit.d.polygon([(x - 8, g - 15), (x - 15, g - 23), (x - 5, g - 18)], fill=tone(LINEN, 3)); b(x + 6, g - 26, 4, 3, RED[3]); b(x + 12, g - 20, 3, 2, ORANGE[3]); b(x + 9, g - 21, 1, 2, BLACK[0]); seam([(x - 4, g - 14), (x + 1, g - 11), (x + 4, g - 14)], LINEN, 1.6); shadow(x, g, 15)
def logs(x, g): [(ball(x - 18 + i * 12 + j * 6, g - 6 - j * 10, 6.4, 6, OAK, -.2, .9), ball(x - 18 + i * 12 + j * 6, g - 6 - j * 10, 4.4, 4.2, PINE, .3, .9, line=False), kit.d.ellipse((x - 20 + i * 12 + j * 6, g - 8 - j * 10, x - 16 + i * 12 + j * 6, g - 4 - j * 10), outline=tone(PINE, 1.8))) for j in range(3) for i in range(4 - j)]; shadow(x, g, 25)
def anvil(x, g): tube(x - 10, g - 14, 20, 14, OAK); kit.d.polygon([(x - 17, g - 27), (x + 13, g - 27), (x + 13, g - 21), (x + 6, g - 18), (x + 8, g - 13), (x - 8, g - 13), (x - 6, g - 18), (x - 12, g - 21)], fill=tone(STEEL, .4)); kit.d.polygon([(x - 15, g - 26), (x + 12, g - 26), (x + 12, g - 22), (x + 5, g - 19), (x + 6, g - 14), (x - 7, g - 14), (x - 5, g - 19), (x - 11, g - 22)], fill=tone(STEEL, 2.6)); seam([(x - 14, g - 26), (x + 11, g - 26)], STEEL, 5); slant(x + 2, g - 30, x + 15, g - 38, 3, PINE); b(x - 3, g - 33, 7, 6, STEEL[1]); b(x - 3, g - 33, 6, 5, STEEL[4]); shadow(x, g, 13)
def orecart(x, g): kit.d.polygon([(x - 24, g - 24), (x + 24, g - 24), (x + 18, g - 6), (x - 18, g - 6)], fill=tone(STEEL, .3)); kit.d.polygon([(x - 22, g - 23), (x + 22, g - 23), (x + 17, g - 7), (x - 17, g - 7)], fill=tone(STEEL, 2)); [seam([(x + q, g - 23), (x + q * .8, g - 7)], STEEL, 3.4) for q in (-20, -7, 7, 20)]; dice = random.Random(2); [GOODS[k](x - 24 + i * 11, g - 22 - (i % 2) * 2, dice) for i, k in enumerate(('ore', 'crystal', 'ore', 'crystal'))]; [ball(x + q, g - 4, 4.6, 4.6, STEEL, .2) for q in (-12, 12)]; seam([(x - 23, g - 23), (x + 22, g - 23)], STEEL, 4.6); shadow(x, g, 23)
def brickpile(x, g): [(b(x - 24 + i * 9 + (j % 2) * 4, g - 5 - j * 5, 9, 5, RED[0]), b(x - 24 + i * 9 + (j % 2) * 4, g - 5 - j * 5, 8, 4, COPPER[2 + (i * 3 + j) % 2]), b(x - 24 + i * 9 + (j % 2) * 4, g - 5 - j * 5, 8, 1, COPPER[4])) for j in range(5) for i in range(5 - (j + 1) // 2)]; seam([(x + 10, g - 26), (x + 18, g - 22)], PINE, 3, 2); kit.d.polygon([(x - 4, g - 30), (x + 12, g - 27), (x + 2, g - 24)], fill=tone(STEEL, 4)); shadow(x, g, 24)
def drafting(x, g):
    [slant(x + q * 20, g, x + q * 12, g - 24, 4, OAK) for q in (-1, 1)]; kit.d.polygon([(x - 28, g - 20), (x + 28, g - 20), (x + 23, g - 42), (x - 23, g - 42)], fill=tone(OAK, .3)); kit.d.polygon([(x - 26, g - 21), (x + 26, g - 21), (x + 22, g - 41), (x - 22, g - 41)], fill=tone(PINE, 3)); kit.d.polygon([(x - 18, g - 23), (x + 18, g - 23), (x + 15, g - 39), (x - 15, g - 39)], fill=tone(BLUE, 2.4)); seam([(x - 9, g - 26), (x - 9, g - 32), (x, g - 37), (x + 9, g - 32), (x + 9, g - 26), (x - 9, g - 26)], LINEN, 5); seam([(x + 14, g - 24), (x + 20, g - 38)], GOLD, 4, 2); b(x - 24, g - 19, 5, 3, RED[3]); shadow(x, g, 24)
def model(x, g): table(x - 24, g, 48, 20, OAK, GREEN); y = g - 24; b(x - 13, y - 14, 26, 14, PLASTER['cream'][3]); [timber(x + q, y - 14, 3, 14, OAK, 0, False) for q in (-14, -2, 11)]; kit.d.polygon([(x - 18, y - 13), (x, y - 30), (x + 18, y - 13)], fill=tone(SHINGLE['red'], 1)); kit.d.polygon([(x - 15, y - 14), (x, y - 28), (x + 15, y - 14)], fill=tone(SHINGLE['red'], 3)); [b(x + q, y - 10, 5, 5, GOLD[4]) for q in (-9, 4)]; b(x + 7, y - 30, 4, 9, ROCK[3]); [leaves(x + q, y - 3, 4, 4, 14, seed=q) for q in (-20, 20)]; shadow(x, g, 22)
def drawers(x, g):
    timber(x - 30, g - 62, 60, 62, DARK, .2)
    for j in range(5):
        for i in range(4): X, Y = x - 27 + i * 14, g - 58 + j * 11; timber(X, Y, 13, 10, PINE if (i + j) % 3 else OAK, .1); ball(X + 6.5, Y + 6, 1.6, 1.6, BRASS, .8, line=False); b(X + 3, Y + 2, 7, 2, CREAM[4])
    timber(x - 32, g - 66, 64, 5, DARK, 1, True); stock(x - 28, x + 28, g - 66, ('phial', 'jar', 'bottle'), random.Random(3), 1); shadow(x, g, 30)
def alembic(x, g): table(x - 26, g, 52, 22, DARK); y = g - 26; ball(x - 12, y - 8, 8, 8, GREEN, .8, gloss=True); tube(x - 14, y - 22, 5, 9, GLASS); kit.d.arc((x - 13, y - 32, x + 13, y - 8), 190, 350, fill=tone(GLASS, 4), width=2); tube(x + 9, y - 16, 5, 6, GLASS); ball(x + 12, y - 5, 5.6, 5.6, VIOLET, .8, gloss=True); b(x - 3, y - 4, 6, 4, BRASS[2]); b(x - 1, y - 9, 2, 5, BLUE[4]); b(x - 1, y - 8, 1, 3, LINEN[5]); [ball(x + a, y - e, 1.4, 1.4, GREEN, 1.6, line=False) for a, e in ((-10, 26), (-15, 30), (-8, 34))]; lamp(x - 12, y - 8, 34, 'g'); shadow(x, g, 24)
def cauldron(x, g): [slant(x + q * 10, g, x + q * 8, g - 6, 3, STEEL) for q in (-1, 1)]; ball(x, g - 14, 16, 13, STEEL, -.5, .6); face(x - 14, g - 26, 28, 6, lambda a, e: None if math.hypot((a - 13.5) / 14, (e - 2.5) / 3) > 1 else tone(GREEN, 3.6 + (1.4 if noise(a * .4, e, 2) > .55 else 0))); kit.d.arc((x - 15, g - 28, x + 15, g - 19), 0, 360, fill=tone(STEEL, 4)); [ball(x + a, g - e, r, r, GREEN, 1.4) for a, e, r in ((-5, 29, 2.6), (6, 32, 1.8), (1, 37, 1.4))]; lamp(x, g - 24, 48, 'g'); shadow(x, g, 15)
def oven(x, g):
    face(x - 28, g - 58, 56, 58, rubble(['5c2c24', '843e30', 'ac5a40', 'cc7c58', 'e4a47c', 'f8ccA4'.lower()], 56, 58, 0, 6, 3)); timber(x - 31, g - 60, 62, 6, PINE, .8, True); face(x - 17, g - 42, 34, 24, lambda a, e: None if e < 12 and math.hypot(a - 16.5, (e - 12) * 1.3) > 16.5 else tone(STEEL, 3 - a * .04) if a < 3 or a > 30 or (e < 12 and math.hypot(a - 16.5, (e - 12) * 1.3) > 13.5) else tone(ORANGE, 1 + e * .17 + (noise(a * .3, e * .2, 2) - .5) * 2)); loaf(x - 12, g - 20, random.Random(1)); loaf(x + 1, g - 20, random.Random(1)); [ball(x - 12 + i * 8, g - 9, 4, 3, OAK, -.2) for i in range(4)]; stock(x - 28, x + 26, g - 60, ('jar', 'loaf', 'basket'), random.Random(6), 2); lamp(x, g - 28, 74, 'f'); shadow(x, g, 28)
def tiercake(x, g):
    table(x - 20, g, 40, 18, WHITEWOOD, ROSE); y = g - 22
    for i, (w, h) in enumerate(((30, 11), (22, 10), (14, 9))): tube(x - w / 2, y - h, w, h, (CREAM, ROSE, CREAM)[i], .8); face(x - w / 2 + 1, y - h - 1, w - 2, 2, lambda a, e: tone(LINEN, 5)); [b(x - w / 2 + 1 + q, y - h, 2, 2 + q % 3, LINEN[5]) for q in range(0, w - 3, 3)]; [ball(x - w / 2 + 3 + q * 6, y - 2, 1.8, 1.8, RED, .8, line=False) for q in range(w // 6)]; y -= h
    ball(x - 2, y - 3, 2.6, 2.6, RED, .8); ball(x + 2, y - 3, 2.6, 2.6, RED, .5); leaves(x, y - 1, 6, 2, 8, seed=2, size=2); shadow(x, g, 18)
def seer(x, g): drape(x - 24, g - 24, 48, 24, VIOLET, 8, .1, GOLD, 0, 2); face(x - 27, g - 30, 54, 12, lambda a, e: None if math.hypot((a - 26.5) / 27, (e - 5.5) / 6) > 1 else tone(GOLD, 3) if math.hypot((a - 26.5) / 25, (e - 5.5) / 5) > 1 else tone(RED, 2.8 + noise(a * .3, e, 1))); b(x - 7, g - 30, 14, 4, BRASS[1]); b(x - 6, g - 30, 12, 2, BRASS[4]); ball(x, g - 39, 10, 10, VIOLET, 1.0, 1.6, gloss=True); ball(x + 1, g - 37, 5, 5, TEAL, 1.6, 1.4, line=False); wax(x - 21, g - 24, 0, 8); wax(x + 17, g - 24, 0, 6); [b(x + 8 + i * 3, g - 25 + i % 2, 4, 5, CREAM[4 - i % 2]) for i in range(2)]; lamp(x, g - 38, 70, 'v'); shadow(x, g, 24)
def telescope(x, g): [slant(x + q, g, x, g - 26, 3, OAK) for q in (-13, 0, 13)]; slant(x - 16, g - 20, x + 16, g - 44, 8, BRASS); slant(x + 14, g - 42, x + 20, g - 47, 10, BRASS); ball(x, g - 30, 4, 4, BRASS, .4); shadow(x, g, 14)
def cattower(x, g): tube(x - 4, g - 46, 9, 44, STRAW, 0, rough=1.6); cushion(x - 20, g - 8, 40, 8, BLUE, .1); cushion(x - 22, g - 30, 26, 7, ROSE, .2); cushion(x - 12, g - 52, 30, 7, BLUE, .3); ball(x + 3, g - 58, 9, 5.4, GREYWOOD, .2); ball(x + 11, g - 61, 4.6, 4.2, GREYWOOD, .5); [kit.d.polygon([(x + 11 + q, g - 63), (x + 11 + q * 1.7, g - 68), (x + 11 + q * .2, g - 65)], fill=tone(GREYWOOD, 3)) for q in (-4, 4)]; seam([(x - 5, g - 56), (x - 9, g - 50), (x - 7, g - 45)], GREYWOOD, 2, 3); b(x + 9, g - 61, 2, 1, GOLD[4]); b(x + 13, g - 61, 1, 1, GOLD[4]); seam([(x - 18, g - 23), (x - 18, g - 15)], LINEN, 3); wool(x - 23, g - 9, random.Random(4)); shadow(x, g, 20)
def aquarium(x, g): timber(x - 30, g - 18, 60, 18, OAK, .2); [face(x - 27 + i * 28, g - 14, 26, 10, lambda a, e: tone(OAK, 1.4)) for i in range(2)]; timber(x - 30, g - 48, 60, 31, STEEL, .2); face(x - 28, g - 45, 56, 26, lambda a, e: tone(BLUE, 4.6 - e * .1 + (.8 if noise(a * .15 + e * .08, 1, 4) > .62 else 0)) if e < 22 else tone(GOLD, 3 + noise(a, e, 1))); dice = random.Random(5); [[seam([(x - 24 + i * 8 + math.sin(j) * 1.4, g - 23 - j * 3), (x - 24 + i * 8 + math.sin(j + 1) * 1.4, g - 26 - j * 3)], GREEN, 2 + j * .5) for j in range(dice.randint(2, 6))] for i in range(7)]; [(ball(X, Y, 4, 2.4, c_, .7), kit.d.polygon([(X - 3, Y), (X - 7, Y - 3), (X - 7, Y + 3)], fill=tone(c_, 3)), put(X + 2, Y - 1, BLACK, 0)) for X, Y, c_ in ((x - 14, g - 36, ORANGE), (x + 6, g - 30, GOLD), (x + 18, g - 39, ROSE))]; seam([(x - 27, g - 44), (x + 27, g - 44)], GLASS, 5); [put(x - 25 + i, g - 30 - i, GLASS, 5) for i in range(9)]; lamp(x, g - 34, 60, 'c'); shadow(x, g, 29)
def kennel(x, g): planked(x - 18, g - 24, 36, 24, REDWOOD, 6, .1); face(x - 9, g - 19, 18, 19, lambda a, e: None if e < 9 and math.hypot(a - 8.5, e - 9) > 9 else tone(BLACK, .8)); [slant(x - 22, g - 21, x, g - 40, 6, SHINGLE['blue']) or slant(x + 22, g - 21, x, g - 40, 6, SHINGLE['blue'])]; kit.d.polygon([(x - 13, g - 24), (x, g - 36), (x + 13, g - 24)], fill=tone(REDWOOD, 2.6)); b(x - 6, g - 29, 12, 5, CREAM[4]); ball(x, g - 27, 1.4, 1.4, OAK, 0, line=False); ball(x, g - 5, 6.4, 5, PINE, .3); ball(x + 1, g - 9, 4.6, 4.2, PINE, .6); b(x - 1, g - 10, 1, 1, BLACK[0]); b(x + 3, g - 10, 1, 1, BLACK[0]); b(x + 1, g - 8, 2, 1, BLACK[0]); feeder(x + 12, g + 1, random.Random(1)); shadow(x, g, 20)
def showroom(x, g): cushion(x - 30, g - 34, 60, 22, RED, .1, True); cushion(x - 26, g - 20, 26, 12, RED, .7); cushion(x, g - 20, 26, 12, RED, .5); [cushion(x + q, g - 25, 9, 22, RED, .3) for q in (-34, 25)]; [tube(x + q, g - 4, 4, 4, OAK) for q in (-30, 26)]; cushion(x - 22, g - 28, 12, 11, GOLD, .5); cushion(x + 10, g - 28, 12, 11, TEAL, .4); shadow(x, g, 32)
def standlamp(x, g): b(x - 8, g - 3, 16, 3, BRASS[1]); b(x - 8, g - 3, 15, 1, BRASS[4]); tube(x - 1, g - 46, 3, 44, BRASS); kit.d.polygon([(x - 13, g - 42), (x - 7, g - 62), (x + 7, g - 62), (x + 13, g - 42)], fill=tone(ORANGE, 1)); face(x - 12, g - 61, 24, 18, lambda a, e: tone(GOLD, 4.6 - abs(a - 11) * .16 - (.7 if a % 5 == 0 else 0)) if abs(a - 11.5) < 6 + e * .33 else None); b(x - 12, g - 44, 24, 2, RED[3]); lamp(x, g - 48, 84, 'l'); shadow(x, g, 9)
def carpets(x, g): [(tube(x - 22 + i * 11, g - 40 + (i % 2) * 6, 10, 40 - (i % 2) * 6, c_, .2), ball(x - 17 + i * 11, g - 40 + (i % 2) * 6, 5, 2.6, c_, .8), b(x - 21 + i * 11, g - 16, 8, 2, GOLD[4]), b(x - 21 + i * 11, g - 30, 8, 2, GOLD[4])) for i, c_ in enumerate((RED, BLUE, GREEN, VIOLET))]; shadow(x, g, 24)
def gownform(x, g):
    b(x - 1, g - 6, 3, 6, OAK[2]); tube(x - 17, g - 32, 34, 30, LINEN, .3, flare=lambda t: .34 + .66 * t ** .7, rough=.2); [seam([(x + q * .3, g - 30), (x + q, g - 4)], LINEN, 2.6) for q in (-12, -6, 1, 7, 12)]; [ball(x - 14 + i * 4, g - 4, 2.4, 1.8, LINEN, .8, line=False) for i in range(8)]; ball(x, g - 38, 6.4, 8, LINEN, .5); [ball(x + q * 7, g - 43, 3.6, 3, LINEN, .6) for q in (-1, 1)]; b(x - 5, g - 33, 11, 2, ROSE[4]); b(x - 1, g - 48, 3, 4, SKINS[4]); ball(x, g - 51, 3, 3, PINE, .4); leaves(x, g - 54, 5, 2, 9, seed=1, blooms=(ROSE, LINEN), size=2); [seam([(x - 4 - i, g - 53), (x - 10 - i * 2, g - 34), (x - 16 - i, g - 8)], GLASS, 4.8) for i in (0, 2)]; shadow(x, g, 16)
def suitform(x, g): b(x - 1, g - 12, 3, 12, OAK[2]); b(x - 7, g - 2, 15, 2, OAK[1]); tube(x - 10, g - 44, 20, 32, BLUE, -.3, flare=lambda t: 1 - .22 * math.sin(t * 3)); kit.d.polygon([(x - 4, g - 44), (x + 4, g - 44), (x, g - 28)], fill=tone(LINEN, 5)); b(x - 1, g - 43, 2, 3, RED[3]); [seam([(x + q * 5, g - 44), (x, g - 27)], BLUE, 1) for q in (-1, 1)]; [ball(x + 1, g - 24 + i * 5, 1, 1, GOLD, 1, line=False) for i in range(3)]; ball(x - 6, g - 36, 2, 2, ROSE, .8, line=False); ball(x, g - 49, 3, 3, PINE, .4); b(x - 6, g - 53, 12, 2, BLACK[2]); b(x - 4, g - 60, 8, 7, BLACK[2]); b(x - 4, g - 55, 8, 1, RED[3]); shadow(x, g, 9)
def archway(x, g): [timber(x + q - 2, g - 46, 5, 46, WHITEWOOD, .3, False) for q in (-24, 24)]; [leaves(x + math.cos(a) * 24, g - 44 - math.sin(a) * 18, 7, 6, 22, seed=int(a * 9), blooms=(ROSE, LINEN, RED), size=2.4) for a in (0, .4, .8, 1.2, 1.57, 1.94, 2.34, 2.74, 3.14)]; [leaves(x + q, g - 26, 4, 18, 30, seed=q, blooms=(ROSE, LINEN), size=2.2) for q in (-24, 24)]; [leaves(x + q, g - 4, 8, 5, 20, seed=q + 1, blooms=(ROSE, RED)) for q in (-24, 24)]; shadow(x - 24, g, 9); shadow(x + 24, g, 9)
def tuns(x, g): [(ball(x + a, g - 15 - e, 15, 15, OAK, -.1, .8), ball(x + a, g - 15 - e, 12, 12, PINE, -.3, 1.1), [seam([(x + a + q, g - 15 - e - math.sqrt(136 - q * q)), (x + a + q, g - 15 - e + math.sqrt(136 - q * q))], OAK, 1.4) for q in (-7, -2, 3, 8)], kit.d.ellipse((x + a - 15, g - 30 - e, x + a + 14, g - 1 - e), outline=tone(STEEL, 3)), b(x + a - 1, g - 10 - e, 3, 5, BRASS[3]), b(x + a - 3, g - 11 - e, 7, 2, BRASS[4])) for a, e in ((-16, 0), (16, 0), (0, 26))]; shadow(x, g, 31)
def still(x, g): face(x - 22, g - 16, 44, 16, rubble(['5c2c24', '843e30', 'ac5a40', 'cc7c58', 'e4a47c', 'f8cca4'], 44, 16, 0, 5, 3)); face(x - 9, g - 11, 18, 10, lambda a, e: tone(ORANGE, 2 + e * .25 + noise(a * .5, e, 1))); ball(x - 4, g - 30, 17, 15, COPPER, .3, .4, gloss=True); tube(x - 9, g - 52, 10, 12, COPPER, .4, flare=lambda t: .5 + .6 * t); kit.d.arc((x - 6, g - 62, x + 26, g - 34), 190, 360, fill=tone(COPPER, .6), width=5); kit.d.arc((x - 5, g - 61, x + 25, g - 35), 190, 360, fill=tone(COPPER, 4), width=3); tube(x + 21, g - 48, 5, 30, COPPER); tube(x + 15, g - 18, 16, 18, OAK); [b(x - 20 + i * 6, g - 28, 2, 2, COPPER[5]) for i in range(6)]; lamp(x, g - 8, 44, 'f'); shadow(x, g, 26)
def alehouse(x, g): tube(x - 15, g - 20, 30, 20, OAK, 0); [b(x - 15, g - e, 30, 2, STEEL[3]) for e in (17, 6)]; face(x - 19, g - 26, 38, 9, lambda a, e: None if math.hypot((a - 18.5) / 19, (e - 4) / 4.6) > 1 else tone(PINE, 3.6 + noise(a * .3, e, 1) * .8)); mug(x - 12, g - 20, 0); mug(x + 3, g - 21, 0); [(tube(x + q, g - 11, 11, 11, PINE), ball(x + q + 5.5, g - 11, 6, 2.6, RED, .5)) for q in (-31, 20)]; shadow(x, g, 28)
def rods(x, g): timber(x - 22, g - 10, 44, 10, OAK, .2); timber(x - 22, g - 38, 44, 4, OAK, .8, True); [(seam([(x - 17 + i * 8, g - 6), (x - 21 + i * 10, g - 66 + (i % 2) * 5)], (PINE, REDWOOD, GREEN, BLUE, PINE)[i], 3, 2), ball(x - 17 + i * 8.2, g - 22, 2.6, 2.6, BRASS, .5), seam([(x - 21 + i * 10, g - 66 + (i % 2) * 5), (x - 15 + i * 9, g - 24)], LINEN, 3)) for i in range(5)]; shadow(x, g, 22)
def icefish(x, g): timber(x - 28, g - 20, 56, 20, GREYWOOD, .2); [timber(x - 27, g - 19 + i * 9, 54, 8, GREYWOOD, .6, True, seed=i) for i in range(2)]; dice = random.Random(3); [ball(x - 25 + dice.uniform(0, 50), g - 21 + dice.uniform(-3, 3), 3, 2.4, GLASS, .8) for _ in range(40)]; [(ball(X, Y, 9, 3.6, c_, .4), kit.d.polygon([(X + 8, Y), (X + 14, Y - 4), (X + 14, Y + 4)], fill=tone(c_, 2.4)), b(X - 6, Y - 1, 1, 1, BLACK[0]), ball(X - 1, Y + 1.4, 6, 1.4, LINEN, .4, line=False)) for X, Y, c_ in ((x - 14, g - 25, BLUE), (x + 6, g - 27, TEAL), (x - 4, g - 22, ROSE), (x + 13, g - 22, BLUE))]; shadow(x, g, 28)
def boatprow(x, g): kit.d.polygon([(x - 26, g - 20), (x + 28, g - 28), (x + 18, g - 4), (x - 20, g - 2)], fill=tone(REDWOOD, .4)); [seam([(x - 25 + i, g - 18 + i * 4), (x + 26 - i * 2, g - 26 + i * 6)], (LINEN, BLUE, REDWOOD, REDWOOD)[i], 3.6, 4) for i in range(4)]; seam([(x - 26, g - 20), (x + 28, g - 28)], PINE, 4.6, 2); slant(x - 18, g - 22, x + 16, g - 44, 3, PINE); rope(x - 8, g - 20, 0); ball(x + 22, g - 14, 4, 4, CREAM, .5); shadow(x, g, 25)
def orangetree(x, g): tube(x - 11, g - 16, 22, 16, COPPER, .2, flare=lambda t: 1.05 - .25 * t); b(x - 13, g - 18, 26, 4, COPPER[1]); b(x - 13, g - 18, 25, 3, COPPER[4]); tube(x - 2, g - 34, 4, 18, OAK); leaves(x, g - 46, 20, 16, 170, GREEN, 4, (LINEN,), 3); [ball(x + a, g - e, 3.8, 3.8, ORANGE, .5) for a, e in ((-12, 44), (-4, 54), (7, 58), (13, 45), (2, 41), (-8, 35), (9, 34))]; shadow(x, g, 12)
def crates(fill): return lambda x, g: ([(timber(x + a, g - 15 - e, 26, 15, PINE, -.6), [ball(x + a + 4 + i * 4.6, g - 16 - e, 3.2, 3.2, fill, .5) for i in range(5)], [timber(x + a, g - 13 - e + i * 6, 26, 6, PINE, .3, True, seed=i + a) for i in range(2)]) for a, e in ((-27, 0), (1, 0), (-13, 17))], shadow(x, g, 27))
def press(x, g): timber(x - 20, g - 8, 40, 8, OAK, .2); [timber(x + q, g - 50, 5, 44, OAK, .3, False) for q in (-19, 14)]; timber(x - 21, g - 53, 42, 6, OAK, .9, True); tube(x - 2, g - 48, 4, 22, STEEL); timber(x - 11, g - 60, 22, 3, PINE, .6, True); tube(x - 12, g - 28, 24, 20, PINE); [b(x - 12, g - e, 24, 2, STEEL[3]) for e in (25, 13)]; [ball(x - 8 + i * 5.4, g - 29, 3.4, 3, ORANGE, .5) for i in range(4)]; b(x + 11, g - 14, 8, 2, BRASS[3]); tube(x + 15, g - 10, 7, 9, GLASS); b(x + 16, g - 6, 5, 4, ORANGE[3]); shadow(x, g, 21)
def koipond(x, g): face(x - 32, g - 26, 64, 28, lambda a, e: None if math.hypot((a - 31.5) / 32, (e - 13.5) / 14) > 1 else tone(ROCK, 4.4 - e * .1 + (noise(a // 6, e // 5, 2) - .5) * 1.8 - (1.8 if a % 6 == 0 else 0)) if math.hypot((a - 31.5) / 27, (e - 11.5) / 9.6) > 1 else tone(BLUE, 3.6 + (1.3 if noise(a * .2, e * .7, 1) > .6 else -.2))); [(ball(X, Y, 5, 2, c_, .8), kit.d.polygon([(X - 4, Y), (X - 8, Y - 2), (X - 8, Y + 2)], fill=tone(c_, 3)), ball(X + 1, Y, 1.6, 1, RED, .8, line=False)) for X, Y, c_ in ((x - 9, g - 16, LINEN), (x + 9, g - 12, ORANGE), (x + 5, g - 19, GOLD))]; [(ball(X, Y, 4.6, 2, GREEN, .8), ball(X, Y - 2, 2, 1.6, ROSE, .9, line=False)) for X, Y in ((x - 19, g - 13), (x + 19, g - 17))]; tube(x - 28, g - 48, 4, 30, STRAW); slant(x - 27, g - 46, x - 12, g - 40, 4, STRAW); [put(x - 12 + i % 2, g - 38 + i * 2, GLASS, 5) for i in range(11)]; leaves(x + 27, g - 26, 6, 11, 30, seed=2); lamp(x, g - 15, 50, 'c'); shadow(x, g, 30)
def safe(x, g): timber(x - 20, g - 46, 40, 46, STEEL, -.4); timber(x - 16, g - 42, 32, 36, STEEL, .5); kit.d.ellipse((x - 9, g - 33, x + 8, g - 16), outline=tone(BRASS, 4), width=2); [seam([(x, g - 24), (x + math.cos(a) * 12, g - 24 + math.sin(a) * 12)], BRASS, 4.4, 2) for a in (.5, 2.6, 4.7)]; ball(x, g - 24, 3, 3, BRASS, .6); [b(x - 18, g - e, 3, 6, STEEL[1]) for e in (38, 14)]; b(x + 9, g - 38, 4, 5, BRASS[2]); coins(x - 18, g - 46, random.Random(3), 3); ingots(x + 1, g - 46, random.Random(3), GOLD); [b(x + q, g - 2, 6, 2, STEEL[0]) for q in (-19, 13)]; shadow(x, g, 20)
def hoard(x, g):
    dice = random.Random(6)
    for i in range(150): t = dice.random(); X, Y = x + dice.gauss(0, 11 * (1.3 - t * .9)), g - 2 - t * 19; abs(X - x) < 26 and (b(X - 2, Y, 5, 2, GOLD[1]), b(X - 2, Y, 4, 1, GOLD[dice.choice((3, 4, 4, 5))]))
    [ball(x + a, g - e, 2.4, 2.4, c_, 1, gloss=True) for a, e, c_ in ((-9, 8, RED), (7, 12, TEAL), (-2, 17, VIOLET), (14, 5, BLUE))]; tube(x - 4, g - 30, 8, 8, GOLD, .6); b(x - 1, g - 22, 2, 4, GOLD[3]); shadow(x, g, 24)
def desk(x, g): bar_like(x, g, 60); books(x - 26, g - 27, random.Random(2), 10); coins(x - 12, g - 27, random.Random(7), 2); b(x + 4, g - 29, 15, 2, CREAM[4]); seam([(x + 6, g - 29), (x + 16, g - 29)], BLUE, 2); seam([(x + 21, g - 28), (x + 24, g - 37)], LINEN, 4.6); lampish(x + 18, g - 27)
def bar_like(x, g, w): planked(x - w / 2, g - 22, w, 22, DARK, 8, .2); [timber(x - w / 2 + 3 + i * (w - 6) / 3, g - 19, (w - 6) / 3 - 2, 16, DARK, .7) or ball(x - w / 2 + 3 + (i + .5) * (w - 6) / 3 - 1, g - 11, 1.8, 1.8, BRASS, .8) for i in range(3)]; timber(x - w / 2 - 2, g - 27, w + 4, 7, DARK, 1.4, True); shadow(x, g, w / 2)
def shrub(ramp, blooms, pot_=COPPER): return lambda x, g: (tube(x - 9, g - 15, 18, 15, pot_, .3, flare=lambda t: 1.06 - .3 * t), b(x - 11, g - 17, 22, 4, pot_[1]), b(x - 11, g - 17, 21, 3, pot_[4]), leaves(x, g - 28, 14, 13, 90, ramp, 5, blooms, 3), shadow(x, g, 10))
def tallplant(x, g): tube(x - 9, g - 14, 18, 14, TEAL, .3, flare=lambda t: 1.06 - .3 * t); b(x - 11, g - 16, 22, 4, TEAL[1]); b(x - 11, g - 16, 21, 3, TEAL[4]); [([put(x + math.sin(a) * L * t * t * 1.0 + q, g - 15 - (L * t - 12 * t * t * abs(math.sin(a)) * 1.6) - e, GREEN, 1.6 + 2.6 * t - a * .3 + (e > 0)) for t in [j / 22 for j in range(23)] for q in (0, 1) for e in (0, 1)]) for a, L in ((-1.3, 22), (1.3, 22), (-.9, 30), (.9, 30), (-.45, 36), (.45, 36), (0, 38), (-1.6, 16), (1.6, 16))]; shadow(x, g, 10)
def chest(x, g): timber(x - 18, g - 16, 36, 16, OAK, .3); ball(x, g - 16, 18, 9, OAK, .3, .8); b(x - 18, g - 17, 36, 2, BRASS[1]); b(x - 18, g - 17, 35, 1, BRASS[4]); [b(x + q, g - 24, 3, 24, BRASS[2]) or b(x + q, g - 24, 1, 24, BRASS[4]) for q in (-13, 10)]; b(x - 3, g - 18, 6, 6, BRASS[3]); b(x - 1, g - 16, 2, 3, BLACK[0]); shadow(x, g, 18)


CASES = {'Seed': (('packet', 'sprout', 'jar'), OAK, 'boards'), 'Livestock': (('milk', 'eggs', 'feeder', 'rope'), REDWOOD, 'boards'), 'Material': (('ingots', 'ore', 'crystal'), GREYWOOD, 'boards'), 'Building': (('bricks', 'rope', 'jar'), PINE, 'boards'), 'Pharmacy': (('phial', 'bottle', 'jar', 'sprout'), DARK, 'doors'),
         'Cake': (('cake', 'cupcake', 'loaf', 'jar'), WHITEWOOD, 'doors'), 'Fortune': (('orb', 'books', 'wax', 'phial', 'crystal'), DARK, 'doors'), 'Pet': (('toy', 'feeder', 'wool', 'fishbowl'), PINE, 'doors'), 'Construction': (('clock', 'vase', 'cloths', 'books'), REDWOOD, 'doors'), 'Wedding': (('ring', 'gift', 'bouquet', 'vase'), WHITEWOOD, 'doors'),
         'Brewery': (('mug', 'bottle', 'keg', 'bottle'), DARK, 'boards'), 'Fishing': (('lure', 'rope', 'shell', 'jar'), GREYWOOD, 'boards'), 'OrangeFarm': (('basket', 'jar', 'bottle'), OAK, 'boards'), 'FishFarm': (('koi', 'jar', 'shell'), GREYWOOD, 'boards'), 'ApeLoan': (('coins', 'ingots', 'books', 'coins'), DARK, 'doors')}
FILL = dict(Seed=(ORANGE,), OrangeFarm=(ORANGE,))
BARS = {'Seed': (OAK, PINE, 'crates', None), 'Livestock': (REDWOOD, PINE, 'crates', None), 'Material': (ROCK, GREYWOOD, 'stone', None), 'Building': (PINE, OAK, 'panels', ORANGE), 'Pharmacy': (DARK, OAK, 'panels', TEAL), 'Cake': (WHITEWOOD, PINE, 'glass', None), 'Fortune': (DARK, OAK, 'drape', VIOLET), 'Pet': (PINE, OAK, 'panels', BLUE), 'Construction': (REDWOOD, OAK, 'panels', TEAL),
        'Wedding': (WHITEWOOD, ROSE, 'drape', ROSE), 'Brewery': (DARK, REDWOOD, 'panels', None), 'Fishing': (GREYWOOD, PINE, 'glass', None), 'OrangeFarm': (OAK, PINE, 'crates', None), 'FishFarm': (GREYWOOD, OAK, 'glass', None), 'ApeLoan': (DARK, REDWOOD, 'panels', RED)}
THINGS = dict(seedbed=(62, 38, seedbed), barrow=(60, 40, barrow), sacks_seed=(60, 36, sacks((GREEN, ORANGE, RED))), sacks_feed=(60, 36, sacks((GOLD, RED, GREEN))), hay=(60, 36, hay), churns=(56, 38, churns), nest=(40, 36, nest), logs=(60, 38, logs), anvil=(44, 46, anvil), orecart=(58, 44, orecart), brickpile=(60, 38, brickpile),
              drafting=(64, 50, drafting), model=(56, 62, model), drawers=(70, 84, drawers), alembic=(60, 66, alembic), cauldron=(42, 48, cauldron), oven=(68, 80, oven), tiercake=(50, 70, tiercake), seer=(62, 56, seer), telescope=(50, 56, telescope), cattower=(56, 78, cattower), aquarium=(66, 56, aquarium), kennel=(60, 48, kennel), showroom=(76, 44, showroom),
              stall=(18, 62, stall), trough=(66, 38, trough), watertrough=(66, 32, watertrough), nestbox=(84, 58, nestbox), haystack=(72, 66, haystack), milking=(76, 44, milking), haycart=(92, 50, haycart), barrels=(52, 36, barrels), standlamp=(34, 70, standlamp), carpets=(56, 48, carpets), gownform=(42, 64, gownform), suitform=(30, 68, suitform), archway=(72, 82, archway), tuns=(68, 64, tuns), still=(66, 70, still), alehouse=(70, 36, alehouse), rods=(56, 74, rods), icefish=(64, 38, icefish), boatprow=(64, 52, boatprow), orangetree=(50, 72, orangetree), crates_orange=(62, 44, crates(ORANGE)),
              press=(50, 68, press), koipond=(72, 56, koipond), safe=(48, 66, safe), hoard=(58, 38, hoard), desk=(70, 50, desk), shrub_rose=(38, 52, shrub(GREEN, (ROSE, LINEN))), shrub_gold=(38, 52, shrub(GREEN, (GOLD, ORANGE), BLUE)), fern=(56, 60, tallplant), chest=(44, 34, chest))
ROOMS = (Seed, Livestock, Material, Building, Pharmacy, Cake, Fortune, Pet, Construction, Wedding, Brewery, Fishing, OrangeFarm, FishFarm, ApeLoan, Home1, Home2, Home3, Barn)


def fittings(shop):
    kinds, ramp_, foot = CASES[shop]; back = None; [cabinet(f'r_case_{shop}_{q}', kinds, ramp_, seed=3 + i * 5, foot=foot, boards_=3) for i, q in enumerate('ab')]; front, topc, style, cloth_ = BARS[shop]; bar(f'r_bar_{shop}', kinds, front, topc if topc is not ROSE else WHITEWOOD, style=style, cloth_=cloth_, seed=4)


def things(name): w, h, paint = THINGS[name]; special('r_' + name, w, h, paint)


def doorstep():
    """The mat before the way out, and the little sign over it."""
    begin(60, 34); face(2, 2, 56, 30, lambda a, e: tone(OAK, .3) if a in (0, 55) or e in (0, 29) else tone(STRAW, 1.6 + (a + e) % 2 * .5 + (1.4 if 3 < a < 52 and 3 < e < 26 and (a in (4, 51) or e in (4, 25)) else 0) + (noise(a * .3, e * .4, 1) - .5))); board(30, 16, 'EXIT', '24485a', pad=3); keep('exit_mat', 30, 17)


MAKES = [(r_,) for r_ in ROOMS] + [(fittings, s) for s in CASES] + [(flames,), (doorstep,)]
def every_thing(part): [things(n) for i, n in enumerate(THINGS) if i % 4 == part]
MAKES += [(every_thing, i) for i in range(4)] + [(furniture.make_furniture, v) for v in range(8)] + [(furniture.make_home,)]


def one(n): kit.parts.clear(); kit.lamps.clear(); make, *what = MAKES[n]; make(*what); return finish.all_of(kit.parts), dict(kit.lamps)


def write():
    parts, lamps = {}, {}
    with Pool(5) as pool:
        for own, lit in pool.map(one, range(len(MAKES)), chunksize=1): parts.update(own); lamps.update(lit)
    kit.lamps.clear(); kit.lamps.update(lamps); atlas, lines, used = pack.pack(parts); atlas.save(os.path.join(kit.OUT, 'Rooms.png'), optimize=True)
    with open(os.path.join(kit.OUT, 'Rooms.txt'), 'w') as f: f.write('\n'.join(lines) + '\n')
    print(len(parts), 'pictures,', used, 'of', atlas.height, 'rows used')


def dressed(name):
    """A room with everything the list puts in it."""
    kit.parts.clear(); globals()[name]()
    if name in CASES: fittings(name)
    flames(); rows = [r for r in csv.DictReader(open(FITTINGS)) if r['room'] == name]; [things(t) for t in {r['picture'][2:] for r in rows} & set(THINGS)]; furniture.make_home(); doorstep(); parts = finish.all_of(dict(kit.parts)); wall = parts[f'room_{name}_wall'][0]; W = wall.width; low = max(q[0].height + WALL - q[2] for k, q in parts.items() if k.endswith('_sill')); im = Image.new('RGBA', (W, low), (20, 24, 40, 255))
    def lay(k, x, y): p = parts[k]; im.alpha_composite(p[0], (max(0, round(x - p[1])), max(0, round(y - p[2]))))
    [lay(f'room_{name}_{q}', W / 2, WALL) for q in ('floor', 'left', 'right', 'wall', 'sill') + (('night',) if os.environ.get('NIGHT') else ('sun',)) if f'room_{name}_{q}' in parts]
    for r in sorted(rows, key=lambda r: -float(r['y'])): lay(r['picture'] if r['picture'] in parts else r['picture'] + '-0', W / 2 + float(r['x']) * 24, WALL - float(r['y']) * 24)
    return im


if __name__ == '__main__':
    if sys.argv[1:2] == ['look']:
        names = sys.argv[3:]
        with Pool(5) as pool: ims = pool.map(dressed, names, chunksize=1)
        n = 3 if len(ims) > 2 else len(ims); w, h = max(i.width for i in ims), max(i.height for i in ims); out = Image.new('RGB', (w * n, h * math.ceil(len(ims) / n)), (20, 24, 40)); [out.paste(im.convert('RGB'), (i % n * w, i // n * h)) for i, im in enumerate(ims)]; k = 2 if out.width < 1000 else 1; out.resize((out.width * k, out.height * k), 0).save(sys.argv[2]); print(out.size)
    else: write()
