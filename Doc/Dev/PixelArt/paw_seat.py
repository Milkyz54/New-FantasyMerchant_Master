"""The pages of The Empty Seat that play in Pawprint Harbor: the shop that is paid with a lap, the cloth under the bowl, two pairs of feet over the edge of a
crate, and a sheet of paper that goes to where a paw stands. Stages of 640 x 360 dots; the uppermost 25 and the lowest 44 lie under the bars of the scene.
The street, the kitchen, the crate and the cats are those of the town (paw_isle.py, paw_cakes.py, paw_things.py, paw_cats.py).
    python3 paw_seat.py sheet out.png [names]    a look at them
    python3 paw_seat.py pack [names]             writes them where the game loads them"""
import math, os, random, sys
from concurrent.futures import ProcessPoolExecutor
from PIL import Image, ImageDraw
import clay, kit, paw_cats as cats, paw_rooms as rooms
from clay import Clay, fur, noise
from empty_seat import under
from kit import b, l, mix, o, poly
from paw_rooms import H_, NIGHT, PLANK, fill, shade, sky, water
from paw_town import GLOW, WOOD, boards, plaster, shape, solid
from tudor import tone

W, H = 640, 360
HOME = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../Assets/Resources/PixelArt/Tales')
SWEET = [q.split() for q in ('5a2e3c 9a5668 d88a9c f2b0bc fccdd2 ffe8e6', '5c4232 9a7a5c d6b890 eed8b4 faecd2 fffaec', '24504c 4a8a7e 80c4b2 a8e0cc cdf2e2 f0fff8', '6a5018 a88830 dcbc58 f4dc84 fdeeb0 fffbe0', '3e3060 6c5a9c a48ed0 c4b2e6 decff4 f8f2ff')]
JOINT = '3c2030 5c3444 7c4c5c a87880'.split(); INKY = '1d2350 28306e 35439a 4a5cc0 7486dc'.split()
GREY = '26262e 4a4a54 787882 a6a6ae d0d0d4 f6f6f6'.split()                     # what the game gives the colour of the hero's own trousers


def begin(w=W, h=H, seed=1): kit.begin(w, h); random.seed(seed)
def on(im): kit.im = im; kit.d = ImageDraw.Draw(im); return im


def lay(base, im, x=0, y=0, sx=0, sy=0, a=90):
    """A finished layer on the picture, with the shadow it throws."""
    big = Image.new('RGBA', base.size); big.paste(im, (round(x), round(y)))
    if sx or sy: base.alpha_composite(under(big, sx, sy, a=a))
    base.alpha_composite(big); return base


def dyed(im, col):
    """A grey layer in the colour the game will give it."""
    px = im.load(); c = [int(col[i:i + 2], 16) / 255 for i in (0, 2, 4)]
    for y in range(im.height):
        for x in range(im.width): p = px[x, y]; px[x, y] = tuple(int(a * e) for a, e in zip(p[:3], c)) + (p[3],)
    return im


# ---- the street of sugar bricks, looked down on ------------------------------------------------------------------------------------------------
def street(lean=.0021, near=.66, seed=0, course=30, wide=64):
    """Every dot of the street: rows of iced bricks that come nearer towards the lower edge."""
    def at(x, y):
        s = near + lean * y; u, v = (x - W / 2) / s, math.log(s / near) / lean / .78; row = math.floor(v / course); f = v - row * course; u += (row % 2) * wide * .5 + H_(row, 3, seed) * 20
        k = math.floor(u / wide); edge = lambda n: n * wide + (H_(row, n, seed + 1) - .5) * 26
        if u < edge(k): k -= 1
        elif u >= edge(k + 1): k += 1
        a, z = edge(k), edge(k + 1); e = u - a; one = 1.0 / s; dice = H_(row, k, seed + 2); R = SWEET[(0, 1, 2, 1, 4, 0, 3, 1, 4, 2)[int(dice * 10)]]
        if f < 1.9 or e < 1.9: return JOINT, 1.6 + noise(x / 7, y / 5, 8) * 1.2
        t = 3.1 + (noise(u / 15, v / 9, 5 + seed) - .5) * 1.1 + (H_(k, row, 6) - .5) * .5
        if f < 1.9 + 2 * one or e < 1.9 + 2 * one: t += 1.0
        if f > course - 2.2 * one or z - u < 2.2 * one: t -= 1.3
        kind = H_(k, row, 9); cx, cy = (a + z) / 2 + 1, course / 2 + 1
        if kind < .16:                                                           # a paw was here while the icing was soft
            i, j = (u - cx) / 9, (v - row * course - cy) / 9
            if i * i / .40 + (j - .30) ** 2 / .22 < 1 or any((i - q) ** 2 + (j - w) ** 2 < .034 for q, w in ((-.62, -.14), (-.24, -.52), (.24, -.52), (.62, -.14))): t -= 1.1
        elif kind < .50 and 7 < e < z - a - 5 and 6 < f < course - 4 and int(e - 7) % 9 < 2 and int(f - 6) % 8 < 2: t -= .8
        elif H_(x, y, 11) > .984: t += .8
        return R, t
    return at


def lamplight(lights, dim=(.52, .48, .76), warm=(1.07, .99, .85), steps=14):
    """Evening on everything but what lies near a lamp; the edge of the light is as rough as the ground it falls on."""
    def f(x, y):
        k = min(1, sum(max(0, 1 - math.hypot((x - a) / r, (y - e) / (r * .72))) ** 1.15 for a, e, r in lights)); k = round(k * steps + (noise(x / 5, y / 4, 31) - .5) * 1.5) / steps
        return tuple(d + (w - d) * max(0, min(1, k)) for d, w in zip(dim, warm))
    shade(f)


def paint(fn, x0, y0, x1, y1):
    """The dots of one box from fn(x, y) -> (ramp, step) or nothing."""
    p = kit.im.load()
    for y in range(max(0, int(y0)), min(kit.im.height, int(y1) + 1)):
        for x in range(max(0, int(x0)), min(kit.im.width, int(x1) + 1)):
            q = fn(x, y)
            if q: p[x, y] = tone(*q)[:3] + (255,)


def grain(x, y, s=1.0, seed=3): return (noise(x / 26 * s, y / 2.0 * s, seed) - .5) * 1.5 + (noise(x / 7 * s, y / 1.3 * s, seed + 4) - .5) * .7


def crate():
    """The smallest shop of the harbor: a crate, a shell on it, and a sign with a crooked paw."""
    g, x0, x1, INK = 178, 258, 418, '2a1218'; C = '4a2620 7c4a2c a87040 cc9654 e6bc7c f8e0ac'.split()
    b(433, 84, 13, 104, INK); paint(lambda x, y: (WOOD, 4.0 - abs(x - 437) * .55 + grain(y, x, 1, 5)), 434, 85, 444, 186)
    # its lid, seen from above, and the two boards of its front
    top = lambda y: 13 * (1 - (y - 80) / 34); poly([(x0 + 14, 79), (x1 - 14, 79), (x1 + 1, 114), (x1 + 1, g + 1), (x0 - 1, g + 1), (x0 - 1, 114)], INK)
    paint(lambda x, y: (C, 4.2 + grain(x, y) * .7 - 2.0 * ((y - 80) % 12 == 11) + .5 * ((y - 80) % 12 == 0) - max(0, (x - 380) / 50)) if x0 + top(y) <= x <= x1 - top(y) else None, x0, 80, x1, 113)
    paint(lambda x, y: (C, 2.9 + grain(x, y, 1, 8) - 2.0 * ((y - 114) % 22 == 21) + 1.6 * ((y - 114) % 22 == 0) + (.6 if x < x0 + 3 else 0) - (.9 if x > x1 - 4 else 0) - (y - 114) / 80), x0, 114, x1, g)
    for x in (x0, x1 - 13): paint(lambda u, y: (C, 3.5 + grain(y, u, 1, 9) * .8 - 2.4 * (u == x + 12 or u == x) + .8 * (u == x + 1)), x, 115, x + 12, g)
    for x in (x0 + 5, x1 - 8):
        for y in (122, 147, 168): b(x, y, 3, 3, INK); b(x, y, 2, 2, 'b0a090'); b(x, y, 1, 1, 'f4ead8')
    # the shell, the only thing for sale until this evening
    S = '6a2444 a4486c d4708c f09ca8 fcc8cc fff0ec'.split(); px, py = 338, 104; o(px + 3, py + 3, 30, 5, '7c4a2c')
    def shell(x, y):
        i, j = x - px, py - y; r = math.hypot(i / 29, (j + 2) / 31); a = math.atan2(j + 2, i)
        if j < 0 or r > 1 + .035 * math.cos(a * 18): return None
        if r > .955 or j < 1: return (S, 0)
        return S, 3.3 + 1.0 * math.cos(a * 18) - i / 29 * .7 + j / 31 * .8 - 1.2 * (abs((r * 5) % 1 - .5) < .08) - (1.4 if r < .16 else 0)
    paint(shell, px - 32, py - 34, px + 32, py); b(px - 12, py - 2, 24, 5, S[0]); b(px - 11, py - 2, 22, 4, S[3]); b(px - 11, py - 2, 22, 1, S[5]); b(px - 15, py - 22, 4, 3, 'ffffff'); b(px - 17, py - 18, 2, 3, 'ffffff')
    # the sign: one paw, scratched by somebody who had to hold it with the other
    kit.d.rounded_rectangle((391, 18, 489, 87), 8, fill='#' + INK); q = '5a2e1c 84481f a8642c c4843e dca45c f4cc8c'.split()
    paint(lambda x, y: (q, 3.0 + grain(x, y, 1, 12) - 2.0 * ((y - 21) % 21 == 20) + .8 * ((y - 21) % 21 == 0) + (1.0 if y < 23 or x < 396 else 0) - (1.2 if y > 81 or x > 482 else 0)) if not (min(x - 393, 487 - x) + min(y - 20, 85 - y) < 5) else None, 393, 20, 487, 85)
    for x in (400, 478): b(x, 27, 3, 3, INK); b(x, 27, 2, 2, 'f4e0b0')
    for a, e, r, w in ((438, 60, 14, 10), (419, 47, 5.6, 6), (432, 35, 5.4, 6.6), (450, 38, 5, 6.2), (463, 51, 5, 5.4)): o(a + 1, e + 1.4, r + .4, w, 'eebc78'); o(a, e, r, w, '2a1018'); o(a + 1, e + .8, r - 2, w - 2.4, '40201e')
    l([(424, 67), (413, 75)], '2a1018', 2); l([(453, 66), (461, 73)], '2a1018', 1)


def lap():
    begin(); fill(street()); im = kit.im; dark = Image.new('RGBA', im.size); d = ImageDraw.Draw(dark); d.polygon([(258, 150), (252, 179), (236, 196), (404, 200), (420, 179)], fill=(34, 10, 44, 120)); d.polygon([(430, 180), (446, 186), (420, 200), (398, 201)], fill=(34, 10, 44, 100)); im.alpha_composite(dark); on(im); crate()
    lamplight([(300, 40, 420), (470, 250, 260)]); return kit.im.convert('RGB')


def knees(skirt=False):
    """The lap of whoever sits here. It comes in grey: the game knows what the hero wears."""
    clay.SCALE = 2.5; c = Clay(256, 144); weave = lambda x, y: (noise(x / 22, y / 17, 3) - .5) * .55 + (noise(x * 1.2, y * .8, 9) - .5) * .30
    legs = ((0, 58, 92, 94, 24), (1, 182, 161, 98, 25))
    def folds(q, x0, y0, x1, y1, r0, r1, many, seed):
        """Creases that begin at the bend of the knee and run out along the leg."""
        dice = random.Random(seed); n = math.hypot(x1 - x0, y1 - y0); ux, uy = (x0 - x1) / n, (y0 - y1) / n
        for i in range(many):
            a, side = 4 + i * 60 / many + dice.uniform(-3, 3), dice.uniform(-.80, .55); long, turn = dice.uniform(14, 26), dice.choice((-1, 1)) * dice.uniform(.25, .60); pts = []
            for j in range(7):
                k = j / 6; g = a + long * k; r = r1 + (r0 - r1) * min(1, max(0, g / n)); s = max(-.93, min(.93, side + turn * k)); w = r * s; pts.append((x1 + ux * g - uy * w, y1 + uy * g + ux * w, .5 + 1.5 * math.sin(math.pi * (.12 + .80 * k)), r * math.sqrt(1 - s * s)))
            for (ax, ay, ar, az), (bx, by, br, bz) in zip(pts, pts[1:]):
                m = max(2, int(math.hypot(bx - ax, by - ay) * 1.6))
                for j in range(m): k = j / m; q.ball(GREY, ax + (bx - ax) * k, ay + (by - ay) * k, ar + (br - ar) * k, z=az + (bz - az) * k - .7)
    if skirt:                                                                    # one cloth over both of them, and it hangs in between
        q = c.lump(z=0, tex=weave)
        for s, x0, x1, y1, r in legs: q.limb(GREY, (x0, 166, 40), ((x0 + x1) / 2, 126, 33), (x1, y1, r + 2)); q.ball(GREY, x1, y1 + 1, r + 3, r)
        for i in range(9): k = i / 8; x = 92 + 69 * k; deep = 12 * math.sin(math.pi * k); q.limb(GREY, (x, y_ := 92 + deep * .9 + 4 * k, 18 - deep * .5), (x + (k - .5) * 34, 164, 34 - deep * .6), z=-4 - deep * .3)
        for i in range(6): k = (i + .5) / 6; x = 96 + 62 * k; q.limb(GREY, (x, 100 + 9 * math.sin(math.pi * k), 1.2), (x + (k - .5) * 14 + math.sin(i * 2.4) * 3, 126, 2.4), (x + (k - .5) * 34, 160, 3.0), z=15)
        for s, x0, x1, y1, r in legs: folds(q, x0, 166, x1, y1, 40, r + 2, 5, 40 + s)
    else:
        for s, x0, x1, y1, r in legs:
            q = c.lump(z=s * 3, tex=weave); q.limb(GREY, (x0, 166, 38), ((x0 + x1) / 2, 126, 31), (x1, y1, r)); q.ball(GREY, x1, y1 + 1, r + 1.4, r - 1); folds(q, x0, 166, x1, y1, 38, r, 8, 21 + s)
            way = 1 if s else -1; n = math.hypot(x0 - x1, 166 - y1); ux, uy = (x0 - x1) / n, (166 - y1) / n                 # the seam along the outside
            for i in range(30): a = -8 + i * 2.7; rr = (r + (38 - r) * min(1, max(0, a / n))) * .52 * (-1 if s else 1); c.mark(x1 + ux * a - uy * rr, y1 + uy * a + ux * rr, GREY[1], 1.2, .5)
    c.fire(); clay.SCALE = 1; kit.outline('1c1626'); return kit.im


# ---- the cats, near enough to be touched ----------------------------------------------------------------------------------------------------------
class Near(cats.Cat):
    """One cat of the town, as large as whoever sits beside it sees it."""
    def __init__(s, who, k, w, h):
        old = cats.W, cats.H; cats.W, cats.H = w, h; look = cats.CATS[who]; super().__init__(look, k / look.size); cats.W, cats.H = old; s.w, s.h = w, h

    def face(s, cx, cy, eye=None, mouth='w', turn=1.4, tilt=0, fold=0, z=12, rx=9.6, ry=7.9, ears=0):
        """The head of paw_cats.Cat, with one ear folded over by what it lies on."""
        c = s.c; eye = eye or s.look.eye; c.pose(tilt, cx, cy); K = s.look.coat
        for e in (-1, 1):
            x = cx + e * 5.6
            if e == fold:
                g = c.lump(z=z + 5.2); g.slab(K, [(x + 2.9, cy - 6.9), (x + .4, cy - 7.4), (x - 2.4, cy - 6.9), (x - 4.7, cy - 5.4), (x - 6.2, cy - 3.0), (x - 6.7, cy - .4), (x - 6.3, cy + .9), (x - 5.2, cy + .7), (x - 2.6, cy - 1.4), (x + .4, cy - 3.8)], rise=1.7); continue
            g = c.lump(z=z - 2, paint=(lambda x, e: lambda u, v: cats.PINK if abs(u - x - e * .5) < 1.6 + (v - cy + 9) * .12 and v > cy - 9.4 + ears else None)(x, e))
            g.slab(K, [(x - 3.3, cy - 3.6), (x - 2.7 + e * .7, cy - 7.8 + ears), (x + e * 1.5 - .5, cy - 10.6 + ears * 1.6), (x + e * 1.5 + .5, cy - 10.6 + ears * 1.6), (x + 2.7 + e * .7, cy - 7.8 + ears), (x + 3.3, cy - 3.6)], rise=1.6)
        c.lump(z=z, paint=s.patch('h', cx, cy, None)).ball(K, cx, cy, rx, ry, rz=6.4)
        x, y = cx + turn, cy + .6; pale = K in (cats.COAT['black'], cats.COAT['night'], cats.COAT['slate'], cats.COAT['soot']); line = 'f2d79c' if pale else cats.INK; spots = [c.turn(x + e * 3.9, y) for e in (-1, 1)] + [c.turn(x + e * (5.9 if e < 0 else 5.2), y + 2.6) for e in (-1, 1)] + [c.turn(x, y + 2.2)]
        for e, (a, q) in zip((-1, 1), spots[:2]): s.eye(a, q, eye[e > 0] if isinstance(eye, tuple) else eye, line, e, pale)
        for a, q in spots[2:4]: s.cheek(a, q, 'a8606e' if pale else cats.CHEEK)
        s.mouth(*spots[4], mouth, line); c.pose(0, 0, 0); s.top = (cx, cy)

    def soft(s, amp=.42):
        """Hair, on everything that has none yet."""
        for i, g in enumerate(s.c.lumps):
            if g.tex is None and s.look.robe and g.paint and i == s.robe_at: g.tex = lambda u, v: (noise(u * 2.2, v * .6, 4) - .5) * .5
            elif g.tex is None: g.tex = fur(amp, 78 + i * 7 % 40, 2.4, .42, i)


def kitten(eye='shut', breath=0, mouth='w'):
    """He leans on a leg that is not his, and one of his ears has folded over on it."""
    s = Near('kitten', 6.2, 66, 48); g = 41; cx, cy = 44, 29.6 - breath * .35
    s.tail(cx + 7, g - 3.4, 22, 9, .22, z=-3); s.robe_at = len(s.c.lumps); q = s.body(cx, cy, 10.4, 9 + breath * .3, low=g); q.ball(s.look.coat, cx + .6, cy + 4.4, 11.6, 6.2)
    s.feet((cx + 3, g - 1.3), (cx - 6, g - 1.6)); a = s.c.lump(z=9); a.limb(s.look.coat, (cx - 7, cy + 4.6, 2.7), (cx - 13, cy + 8.2, 2.4), (cx - 19, cy + 8.0, 2.6))
    s.face(26.6, 23.4 - breath * .4, eye, mouth, turn=.6, tilt=-15, fold=-1); hx, hy = 26.6, 23.4
    q = s.c.lump(z=11); q.limb(cats.RED, *[(hx + 1.6 + math.cos(math.radians(n)) * 8.6, hy + 3.0 + math.sin(math.radians(n)) * 6.0, 1.15) for n in range(4, 168, 9)]); s.c.lump(z=20, gloss=.6).ball(cats.GOLD, hx + 5.0, hy + 9.6, 1.9); s.c.mark(hx + 4.2, hy + 10.2, '7a4a12', 1.6, .4)
    s.soft(); s.c.fire(); kit.outline(cats.INK); return kit.im


# ---- the table in front of the kitchen --------------------------------------------------------------------------------------------------------------
TOP, EDGE, LOW = 232, 252, 288                                                  # where its board begins, where it ends in front, and where the front ends
LINEN = '6e6488 a094ae d0c6cc f0e8dc fcf8ec ffffff'.split(); STRIPE = '7a2c44 b04c60 dc7c88 f0a4a8 fcccc8 fff0ec'.split(); BLUE = '101c40 1c3468 2f5494 4a7cbc 82b0dc cce6f8'.split()


def front():
    """The front of Kettle's Galley from near by: iced stripes, a round door, and the window behind which something is always on the fire."""
    WALL_ = '5a3448 945c70 cc94a0 ecc0bc f8dcd0 fff0e4'.split(), '6a4a48 a07c70 d4b498 f0d8b8 faead0 fff8ea'.split(); ICE = '6a4a68 a08ab0 d4c4d8 f0e6ea fcf8f6 ffffff'.split(); INK = '2a1420'
    paint(lambda x, y: (WALL_[int(x + 6) // 26 % 2], 2.9 + (noise(x / 15, y / 26, 3) - .5) * 1.0 - 1.6 * (int(x + 6) % 26 == 0) + .7 * (int(x + 6) % 26 == 1)), 0, 0, W, TOP)
    # the icing has run down from the roof
    low = lambda x: 20 + 13 * abs(math.sin(x * .061 + .6)) ** .7 + 7 * math.sin(x * .023 + 1)
    paint(lambda x, y: (lambda d: (ICE, 0) if 0 <= d < 2 else (ICE, 4.2 - max(0, (y - low(x) + 12)) / 7 + (noise(x / 9, y / 7, 5) - .5) * .8) if d >= 2 else (WALL_[0], .9) if d > -5 else None)(low(x) - y), 0, 0, W, 60)
    # the door
    cx, r = 150, 56; R = '26120e 4c2818 7c4826 a86c38 cc9450 ecc484'.split(); STONE_ = '4a3a4c 746476 a092a0 c8bcc0 e6dcd8 faf4ec'.split()
    def door(x, y):
        d = math.hypot(x - cx, y - 108) if y < 108 else abs(x - cx)
        if d > r + 13: return None
        if d > r + 11 or r - 2 < d <= r: return (STONE_, 0)
        if d > r: n = math.atan2(108 - y, x - cx) * 5.4 if y < 108 else y / 17; return STONE_, 3.6 - 2.2 * (n % 1 < .08) + (noise(x / 6, y / 5, 6) - .5) * 1.1 - (x - cx) / 130
        return R, 2.9 + grain(y, x, 1, 7) - 1.9 * (int(x - cx + 60) % 20 == 0) + .8 * (int(x - cx + 60) % 20 == 1) + (.5 if d > r - 5 else 0)
    paint(door, cx - 72, 34, cx + 72, TOP)
    for y in (112, 186): b(cx - r + 3, y, 34, 7, INK); b(cx - r + 3, y, 33, 6, '5c5464'); b(cx - r + 3, y, 33, 2, '9c94a4'); [b(cx - r + 8 + i * 10, y + 2, 2, 2, 'e0dce4') for i in range(3)]
    o(cx + 34, 156, 8, 8, INK); o(cx + 34, 156, 7, 7, 'b87820'); o(cx + 33, 155, 5, 5, 'f0c04c'); o(cx + 31, 153, 2, 2, 'fff4c0')
    # the window: lattice, a shelf with pots on it, and the light of the stove
    x0, x1, y0, y1 = 316, 590, 84, 208; F = 'a03c10 cc641c ec9430 fcc054 ffe08c fff6cc'.split(); b(x0 - 10, y0 - 8, x1 - x0 + 20, y1 - y0 + 18, INK); b(x0 - 8, y0 - 8, x1 - x0 + 16, y1 - y0 + 16, '7c4626'); b(x0 - 8, y0 - 8, 3, y1 - y0 + 16, 'c08048'); b(x0 - 3, y0 - 3, x1 - x0 + 6, y1 - y0 + 6, INK)
    paint(lambda x, y: (F, 4.3 - math.hypot((x - 500) / 110, (y - 186) / 74) * 1.5 + (noise(x / 24, y / 14, 8) - .5) * .9), x0, y0, x1 - 1, y1 - 1)
    shelf = 140; D = 'c05a1c'; E = '7c3414'; b(x0, shelf, x1 - x0, 4, E); b(x0, shelf, x1 - x0, 1, 'e88c34')
    for x, w, h, kind in ((330, 22, 24, 0), (362, 14, 30, 1), (384, 28, 18, 2), (424, 16, 28, 1), (452, 24, 26, 0), (488, 30, 20, 2), (530, 14, 32, 1), (554, 24, 22, 0)):
        if kind == 0: b(x, shelf - h, w, h, D); b(x + 2, shelf - h - 4, w - 4, 4, E); b(x + 3, shelf - h + 3, 3, h - 6, 'f0a040')
        elif kind == 1: b(x + w // 2 - 3, shelf - h, 6, h, D); o(x + w // 2, shelf - h // 2 + 4, w / 2, h / 2 - 4, D); b(x + w // 2 - 2, shelf - h, 4, 3, E); b(x + 3, shelf - h // 2, 2, h // 3, 'f0a040')
        else: kit.d.chord((x, shelf - h - 8, x + w, shelf + 8), 0, 180, fill='#' + D); b(x - 1, shelf - h // 2 + 1, w + 3, 3, E)
    for x, r_ in ((352, 14), (404, 18), (556, 15)): b(x - 1, shelf + 4, 2, 13, E); o(x, shelf + 17 + r_ * .7, r_, r_ * .72, E); o(x - 2, shelf + 15 + r_ * .7, r_ - 4, r_ * .5, D); b(x - r_ - 6, shelf + 14 + r_ // 2, r_ * 2 + 12, 3, E)
    paint(lambda x, y: ('4a1e14 6c2c18 8c3c1c b4581f'.split(), 1.2 - ((x - 474) / 40 + (y - 190) / 30) * .7 + .6 * (y < 184)) if ((x - 486) / 40) ** 2 + ((y - 206) / 30) ** 2 < 1 else None, 446, 180, 526, y1 - 1); b(444, 177, 84, 5, '3c1610'); b(444, 177, 84, 1, 'a85424')          # the great pot
    for x in range(x0 + 45, x1 - 10, 46): b(x, y0, 5, y1 - y0, INK); b(x, y0, 4, y1 - y0, '7c4626'); b(x, y0, 1, y1 - y0, 'd08c4c')
    b(x0, 166, x1 - x0, 5, INK); b(x0, 166, x1 - x0, 4, '7c4626'); b(x0, 166, x1 - x0, 1, 'd08c4c')
    b(x0 - 20, y1 + 8, x1 - x0 + 40, 13, INK); paint(lambda x, y: (R, 3.8 + grain(x, y, 1, 14) - (y - y1 - 9) / 6), x0 - 19, y1 + 9, x1 + 18, y1 + 19)
    # the awning: red and white, with a scalloped edge
    def awning(x, y):
        u = (x - (x0 - 26)) / (x1 - x0 + 52); n = u * 11; k = (y - 44) / 34; edge = 78 + 9 * math.sin(math.pi * (n % 1)) ** .6
        if not 0 <= u < 1 or y > edge: return None
        if y > edge - 2 or n % 1 < .04: return STRIPE, 0
        return (STRIPE if int(n) % 2 else ICE), (2.4 if int(n) % 2 else 3.9) + .9 * (y < 50) - k * .7 - (1.0 if 77 < y < 80 else 0) + (noise(x / 8, y / 9, 4) - .5) * .7
    b(x0 - 26, 42, x1 - x0 + 52, 3, INK); paint(awning, x0 - 26, 44, x1 + 26, 90)
    # a lantern in the shape of a drop between them
    b(256, 60, 2, 24, INK); o(257, 98, 11, 14, INK); o(257, 98, 9.6, 12.6, 'e08c28'); o(257, 99, 7, 9.6, 'fcc858'); o(256, 99, 4, 6, 'fff4c4'); b(250, 82, 14, 4, '5c3420')


def table():
    """At the height of its edge. Behind it the kitchen of the Galley, with its lamps lit."""
    begin(seed=2); front(); shade(lambda x, y: (lambda k: (.50 + .56 * k, .45 + .50 * k, .70 + .14 * k))(min(1, round((max(0, 1 - math.hypot((x - 480) / 300, (y - 150) / 190)) ** .8 + max(0, 1 - math.hypot(x - 257, y - 100) / 90) ** 1.2) * 12 + (noise(x / 5, y / 4, 9) - .5) * 1.4) / 12)))
    keep = kit.im.copy()                                                          # what shines keeps its own light
    R = '2a1418 4c2a22 7a4a30 a46c40 c89258 e8c084'.split(); on(keep); b(0, TOP - 1, W, H - TOP + 1, '1c0e14'); side = lambda x: max(0, abs(x - 330) - 150) / 230
    paint(lambda x, y: (R, 3.8 + grain(x * .7, y * 1.6, 1, 21) - (y < TOP + 1) * 1.2 + (y - TOP) / 26 - side(x)), 0, TOP, W, EDGE)
    paint(lambda x, y: (R, 2.4 + grain(x * .8, y, 1, 22) + 2.2 * (y == EDGE + 1) + 1.0 * (y == EDGE + 2) - (y - EDGE) / 24 - (1.2 if y > LOW - 4 else 0) - side(x)), 0, EDGE + 1, W, LOW)
    paint(lambda x, y: (R, .7 + grain(x, y, 1, 23) * .5 - (y - LOW) / 60), 0, LOW + 1, W, H)
    dice = random.Random(6)
    for _ in range(9): x, w = dice.randint(20, 610), dice.randint(5, 13); y = dice.randint(EDGE + 6, LOW - 8); b(x, y, w, 1, R[1]); b(x + 2, y + 1, w - 2, 1, R[3])   # where a claw has slipped
    return kit.im.convert('RGB')


def cloth(folds=3):
    """The cloth of the small bowl, folded, with a corner left over on the left that would not go in."""
    clay.SCALE = 2; c = Clay(200, 64); g = 52; lin = lambda s: lambda x, y: (noise(x / 9, y / 3, s) - .5) * .6 + (noise(x * 1.1, y * .9, s + 3) - .5) * .24
    q = c.lump(z=-3, tex=lin(2), paint=lambda u, v: STRIPE if abs((v - 41.6) - (54 - u) * .19 - math.sin(u * .16) * .7) < 1.1 and 17 < u < 56 else None)        # the corner
    q.slab(LINEN, [(62, 33), (46, 34.6), (32, 39), (21, 45), (12, 53), (9.6, 57.6), (15, 57.2), (28, 54.6), (44, 53.4), (62, 52.4)], rise=3.0); q.limb(LINEN, (60, 35.4, 2.0), (42, 37.6, 2.2), (27, 44, 2.0), (14, 54, 1.2), z=1.4); q.limb(LINEN, (58, 47, 1.0), (40, 48.6, 1.6), (26, 51.6, .8), z=2)
    high = 7.0
    for i in range(folds):
        y = g - high * (i + .5) + .6; x0, x1 = 51 + i * 1.6 + (2 if i == 1 else 0), 158 - i * 2.2 - (3 if i == 1 else 0); pts = [(x0 + (x1 - x0) * k / 12, y + .55 * math.sin(k * .9 + i * 2.1), high * (.55 - .03 * math.sin(k * 1.3 + i))) for k in range(13)]
        s = c.lump(z=i * .8, tex=lin(5 + i), paint=(lambda y: lambda u, v: STRIPE if y + .7 < v - .55 * math.sin((u - 50) * .1 + i * 2.1) * .6 < y + 2.3 else None)(y)); s.limb(LINEN, *pts); s.limb(LINEN, (x1 - 1, y, high * .60), (x1 + 2.0, y + .2, high * .54))
    y = g - high * folds + .2; q = c.lump(z=-2, tex=lin(11)); q.slab(LINEN, [(55, y + 2.6), (63, y - 2.6), (100, y - 3.2), (147, y - 2.4), (153, y + 2.6)], rise=1.4)
    c.fire(); clay.SCALE = 1; kit.outline('2c2440'); return kit.im


def bowl(turn=0.0):
    """The small bowl with an ear. turn: 0 the ear is on the left, 1 it looks at whoever sits in front."""
    clay.SCALE = K = 1.7; c = Clay(110, 70); cx, cy = 58, 26
    glaze = lambda x, y: (noise(x / 10, y / 5, 3) - .5) * .5 + (1.1 if 0 < y - cy - 12.4 + ((x - cx) / 34) ** 2 * 5 < 1.6 else 0)
    q = c.lump(z=0, tex=glaze, gloss=.7)
    for i in range(24): k = i / 23; r = 34 * math.sqrt(1 - (k * .86) ** 2.2); q.ball(BLUE, cx, cy + 4 + k * 25, r, 4.6, rz=r * .62)
    q = c.lump(z=2, gloss=.4); q.ball(BLUE, cx, 56, 15, 3.4, rz=9)
    c.fire(); d = kit.d; SOUP = 'c88c50 e4b470 f6d898 fcecc0'.split(); ring = lambda x0, y0, x1, y1, col: d.ellipse(((cx + x0) * K, (cy + y0) * K, (cx + x1) * K, (cy + y1) * K), fill='#' + col)
    ring(-34.6, -4.6, 34.6, 9.6, BLUE[1]); ring(-33.6, -4, 33.6, 9, BLUE[4]); d.arc(((cx - 33.6) * K, (cy - 4) * K, (cx + 33.6) * K, (cy + 9) * K), 190, 280, fill='#ffffff', width=2)
    ring(-30.6, -2.4, 30.6, 7.8, BLUE[1]); ring(-29.6, -.6, 29.6, 7.6, SOUP[1]); ring(-28, .8, 26, 7.2, SOUP[2]); [ring(x, y, x + w, y + 1.4, SOUP[3]) for x, y, w in ((-14, 3, 9), (4, 5, 12), (12, 2.4, 6), (-4, 1.8, 5))]
    body = kit.im; kit.outline('10142c'); body = kit.im
    a = math.radians(180 - 90 * turn); ex, ey = cx + math.cos(a) * 34.5, cy + 6 + math.sin(a) * 7.4; wide = .66 + .42 * turn; c = Clay(110, 70); c.pose(-30 * (1 - turn) ** 1.4, ex, ey + 4)
    f = c.lump(z=0, gloss=.5); f.slab(BLUE, [(ex - 9 * wide, ey + 8), (ex - 7.8 * wide, ey - 1), (ex - 4.4 * wide, ey - 9), (ex - 1.2, ey - 14.4), (ex + 1.2, ey - 14.4), (ex + 4.4 * wide, ey - 9), (ex + 7.8 * wide, ey - 1), (ex + 9 * wide, ey + 8), (ex, ey + 10)], rise=3)
    f = c.lump(z=2.4); f.slab(cats.PINK, [(ex - 4.8 * wide, ey + 4), (ex - 4.0 * wide, ey - 2.4), (ex, ey - 10), (ex + 4.0 * wide, ey - 2.4), (ex + 4.8 * wide, ey + 4), (ex, ey + 5.4)], rise=1.2)
    c.fire(); clay.SCALE = 1; kit.outline('10142c'); ear = kit.im
    if turn == 0: ear.alpha_composite(body); return ear
    body.alpha_composite(ear); return body


def arm():
    """Kettle's arm, white with a dark sock. It is on its way to the bowl, and waits."""
    s = Near('kettle', 3.0, 130, 80); c = s.c; WHITE_, SOCK = cats.COAT['white'], cats.COAT['soot']; hair = lambda a, n: fur(.5, a, 6, .9, n)
    q = c.lump(z=0, tex=hair(158, 3)); q.limb(WHITE_, (134, 4, 17), (104, 20, 14.4), (78, 32, 12), (58, 39, 10.4)); q = c.lump(z=1.2, tex=hair(162, 5)); q.limb(SOCK, (60, 38.4, 10.9), (46, 43, 10.8)); q.ball(SOCK, 36, 47, 14, 11)
    for i, (x, y) in enumerate(((24.4, 45.4), (25.4, 53), (32.6, 57.4), (41, 57.6))): f = c.lump(z=6 + i * .3, tex=hair(120, 8 + i)); f.ball(SOCK, x, y, 5.0, 4.5)
    # the hem of her cloak on the shoulder
    q = c.lump(z=9, tex=lambda x, y: math.sin((x + y) * .55) * .6); q.slab(cats.TERRA, [(98, -4), (87, 8), (85, 22), (89, 36), (97, 46), (112, 52), (134, 54), (134, -4)], rise=8); q = c.lump(z=15); q.limb(cats.GOLD, (88, 6, 1.4), (85.6, 21, 1.4), (89.4, 35.4, 1.4), (97.4, 45.4, 1.4), (112, 51.4, 1.4))
    c.fire(); kit.outline(cats.INK); return kit.im


def guest(eye='open', look=0, mouth='w'):
    """The small customer behind the table: the head, and what shows of the shoulders."""
    s = Near('kitten', 5.0, 52, 48); cx, cy = 26, 40; s.robe_at = 0; q = s.body(cx, cy, 11.6, 9.4, low=58, z=-2); [s.c.lump(z=5).limb(s.look.coat, (cx + e * 8.4, 37.4, 3.4), (cx + e * 12.4, 34.6, 3.3)) for e in (-1, 1)]; s.face(cx + .4, 21.6 - look * 1.6, eye, mouth, turn=0 if look else .2, tilt=0, ears=-look * .3); hx, hy = cx, 21.6 - look * 1.6
    q = s.c.lump(z=13.2); q.limb(cats.RED, *[(hx + math.cos(math.radians(n)) * 7.4, hy + 3.4 + math.sin(math.radians(n)) * 5.4, 1.2) for n in range(14, 167, 12)]); s.c.lump(z=20, gloss=.6).ball(cats.GOLD, hx, hy + 9.6, 1.9); s.c.mark(hx - .9, hy + 10.2, '7a4a12', 1.8, .4)
    s.soft(); s.c.fire(); kit.outline(cats.INK); return kit.im


def mitt(flip=False):
    """One of his front paws, laid against the bowl."""
    s = Near('kitten', 5.0, 14, 12); c = s.c; q = c.lump(z=0, tex=fur(.42, 60, 2.4, .42, 3)); q.ball(s.look.coat, 6, 6, 4.4, 4.0)
    for x, y in ((8.6, 3.9), (9.9, 6.2), (8.6, 8.4)): f = c.lump(z=2.0); f.ball(s.look.coat, x, y, 1.75, 1.5)
    c.fire(); kit.outline(cats.INK); im = kit.im; return im.transpose(Image.FLIP_LEFT_RIGHT) if flip else im


# ---- the crate under the ninth bell, in the dream -----------------------------------------------------------------------------------------------------------
def perch():
    """The edge that two sit on, from below: the lid of the crate, its boards in the moonlight, and the sea on both sides of it."""
    begin(seed=4); hz = 188; fill(lambda x, y: sky(x, y, hz, NIGHT, (596, 70)) if y < hz else water(x, y, hz, 292, 596, fog=.8) if y < 262 else rooms.planks(x, y, 262, PLANK, 15 + (y - 262) // 40 * 4, 104, 2.6))
    b(0, 260, W, 2, '1c1226'); b(0, 262, W, 2, 'a87c74')
    INK = '1a1020'; x0, x1 = 62, 566; R = '241420 432430 663844 8c5650 b07c62 d4a67c f0d0a0'.split(); base = 296
    dark = Image.new('RGBA', kit.im.size); d = ImageDraw.Draw(dark); d.polygon([(x0 - 26, base + 2), (x0, base - 14), (x1, base - 14), (x1 + 8, base), (x1 - 30, base + 22), (x0 - 40, base + 22)], fill=(14, 6, 34, 130)); kit.im.alpha_composite(dark); on(kit.im)
    b(x0 - 1, 40, x1 - x0 + 2, base - 38, INK)
    paint(lambda x, y: (R, 2.7 + grain(x * .7, y * .8, 1, 31) - 2.0 * ((y - 74) % 44 == 43) + 1.2 * ((y - 74) % 44 == 0) - (1.5 if y < 84 else .7 if y < 98 else 0) - (y - 74) / 190 - abs(x - 200) / 620), x0, 74, x1, base)
    for x, w in ((x0, 26), (x1 - 26, 26)): paint(lambda u, y: (R, 3.2 + grain(y * .8, u, 1, 33) - 2.4 * (u in (x, x + w)) + 1.0 * (u == x + 1) - (1.5 if y < 84 else 0) - (y - 74) / 200 - abs(u - 200) / 700), x, 74, x + w, base)
    for x in (x0 + 9, x1 - 17):
        for y in (92, 134, 178, 222, 266): b(x, y, 6, 6, INK); b(x, y, 5, 5, '6c6078'); b(x, y, 4, 2, 'c8c0d4')
    # the paw that was burnt into its side
    for a, e, r, w in ((314, 208, 25, 18), (281, 184, 9.6, 11), (303, 165, 9.4, 12), (327, 165, 9.4, 12), (348, 184, 9.6, 11)): o(a + 1.4, e + 1.8, r, w, '93605a'); o(a, e, r, w, '2c1626'); o(a + 1, e + 1.4, r - 4, w - 4, '3c2030')
    # the lid: a board as thick as two paws, worn round where one sits
    L = '33202c 5e3a40 8c5a52 b98468 deb488 f8dcac fff2d0'.split(); b(x0 - 14, 25, x1 - x0 + 28, 50, INK); worn = lambda x: 3.2 * math.exp(-((x - 196) / 60) ** 2) + 3.2 * math.exp(-((x - 420) / 74) ** 2)
    paint(lambda x, y: (L, 4.2 + grain(x * .7, y, 1, 35) * .8 - 1.0 * (y > 41 + worn(x)) - abs(x - 220) / 520) if y < 44 + worn(x) else (L, 2.8 + grain(x * .7, y, 1, 36) + 1.4 * (y < 46 + worn(x)) - (y - 44) / 22 - abs(x - 220) / 560), x0 - 12, 25, x1 + 12, 72)
    for x, w in ((118, 22), (300, 34), (500, 20)): b(x, 60, w, 1, L[1]); b(x + 3, 61, w - 4, 1, L[3])
    return kit.im.convert('RGB')


def toes(n=0):
    """Small Tansy's feet. They do not reach far."""
    s = Near('small', 5.0, 48, 40); c = s.c; look = s.look
    for i, x in enumerate((15, 31)):
        up = ((0, 0), (1.5, 0), (0, 1.5))[n][i]; g = c.lump(z=0, tex=fur(.42, 90, 2.4, .42, 3 + i)); g.limb(look.coat, (x, 4, 5.4), (x - .4 + i * .8, 14, 4.7), (x - .8 + i * 1.6, 20.4, 4.4))
        for k, y in enumerate((9.4, 14.8)): f = c.lump(z=4.6 - k * .3); f.limb(cats.COAT['slate'], (x - 2.9, y, .55), (x, y + .9, .7), (x + 2.9, y, .55))         # the rings of her coat
        fx, fy = x - 1.2 + i * 2.4, 25.4 - up * .5; q = c.lump(z=3, tex=fur(.36, 90, 2.4, .42, 7 + i)); q.ball(look.belly, fx, fy, 6.2, 5.2, rz=5)
        for j, dx in enumerate((-3.7, 0, 3.7)): t = c.lump(z=6.4 + (j == 1) * .4); t.ball(look.belly, fx + dx, fy + 2.7 - up * (1.3 if j == 1 else .9) - (j == 1) * -.5, 2.05, 2.0)
    q = c.lump(z=8, tex=lambda u, v: math.sin(u * 1.35) * .55); q.slab(cats.LINEN, [(5.4, -3), (42.6, -3), (41.4, 5.4), (33, 6.6), (24, 5.6), (15, 6.8), (6.4, 5.4)], rise=2.4)
    q = c.lump(z=9.4); q.limb(cats.SEAGREEN, (6.6, 4.4, .85), (15, 5.8, .85), (24, 4.7, .85), (33, 5.7, .85), (41.4, 4.4, .85)); c.fire(); kit.outline(cats.INK); return kit.im


def boots(n=0):
    """The boots of whoever sits beside her, and only one of them moves."""
    clay.SCALE = 2.5; c = Clay(94, 92); HIDE = '1c0e12 3a2018 5c3422 84502e b07a48 dcb07c'.split(); SOLE = '140a10 2a181a 44281f 5c3a2a 7c5238 a0704c'.split(); wear = lambda x, y: (noise(x / 5, y / 6, 4) - .5) * .8 + (noise(x * 1.1, y * 1.1, 8) - .5) * .25
    for i, x in enumerate((24, 58)):
        turn = ((0, 0), (0, 4), (0, 8))[n][i]; s = -1 if i == 0 else 1; c.pose(turn * -s, x, -8); q = c.lump(z=0, tex=wear); q.limb(HIDE, (x, -6, 13), (x, 24, 12), (x + s * .6, 50, 10.4), (x + s * 1.2, 60, 10.8))
        f = c.lump(z=3, tex=wear, gloss=.35); f.ball(HIDE, x + s * 3.0, 67, 12.6, 10.6, rz=12); f.ball(HIDE, x + s * 4.4, 72, 12.4, 8.6, rz=12); so = c.lump(z=-2); so.ball(SOLE, x + s * 4.0, 76.4, 14.0, 8.0, rz=9)
        cuff = c.lump(z=9, tex=wear); cuff.limb(HIDE, (x - 12.4, 4, 2.6), (x, 6.6, 3.2), (x + 12.4, 4, 2.6)); strap = c.lump(z=10); strap.limb(SOLE, (x - 10.8, 45, 1.7), (x + s * .4, 48, 1.9), (x + 11.2, 45, 1.7)); bk = c.lump(z=20, gloss=1); bk.slab(cats.GOLD, [(x - 4 + s * 3, 44.4), (x + 3 + s * 3, 44.4), (x + 3 + s * 3, 51.4), (x - 4 + s * 3, 51.4)], rise=1); c.mark(x - 2 + s * 3, 46.6, '3a2018', 3, 2.6)
        for y in (17, 24, 31, 38): c.line([(x - 4, y), (x + 4, y + 2.4)], 'e8d0a0', .7); c.line([(x - 4, y + 2.4), (x + 4, y)], 'c0a070', .7)
        c.pose(0, 0, 0)
    c.fire(); clay.SCALE = 1; kit.outline('1a0e16'); return kit.im


# ---- the register, and the foot that would not keep inside the line -------------------------------------------------------------------------------------------
PAGE = '8a6a48 b8946a dcc094 f0dcb4 faedd0 fff8e6'.split()


def print_(x, y, k=1.0, turn=0, ink='2c3a78', soft='5a68a8'):
    """One paw print in the blue ink of the register, pressed harder on one side."""
    a = math.radians(turn); c, s = math.cos(a), math.sin(a)
    for e, (dx, dy, rx, ry) in enumerate(((0, 4, 8.4, 6.4), (-9.4, -3.4, 3.2, 4.0), (-3.6, -8.8, 3.2, 4.4), (3.6, -8.8, 3.2, 4.4), (9.4, -3.4, 3.2, 4.0))):
        cx, cy = x + (dx * c - dy * s) * k, y + (dx * s + dy * c) * k
        for v in range(int(cy - 9 * k), int(cy + 9 * k) + 1):
            for u in range(int(cx - 10 * k), int(cx + 10 * k) + 1):
                p, q = ((u - cx) * c + (v - cy) * s) / (rx * k), (-(u - cx) * s + (v - cy) * c) / (ry * k); r = p * p + q * q
                if r < 1 and 0 <= u < kit.im.width and 0 <= v < kit.im.height and kit.im.getpixel((u, v))[3]:
                    n = noise(u / 2.4, v / 2.2, 5 + e) - (.22 if r > .62 else 0) - .16 * (p + q)
                    if n > .16: kit.im.putpixel((u, v), tuple(int((ink if n > .36 else soft)[i:i + 2], 16) for i in (0, 2, 4)) + (255,))


def quay():
    """The planks before the Pawprint House, from right above, with the light of its door on them."""
    begin(seed=9); R = '2c1a2a 4c2e38 7a4c44 a87058 cc9670 e8c094'.split()
    def f(x, y):
        k = y // 52; v = y - k * 52; x += k * 173; e = (x + int(H_(k, 1, 4) * 90)) % 236
        if v < 2 or e < 2: return R, .3
        return R, 2.9 + grain(x * .62, y * .9, 1, 41 + k % 5) + (H_(k, (x + int(H_(k, 1, 4) * 90)) // 236, 3) - .5) * .9 + (1.2 if v == 2 or e == 2 else 0) - (1.0 if v > 49 else 0)
    fill(f)
    for k in range(7):
        for j in range(-1, 4):
            x = j * 236 - k * 173 % 236 - int(H_(k, 1, 4) * 90) + 236
            for dx in (-7, 9):
                for dy in (12, 39): o(x + dx, k * 52 + dy, 2, 2, '1c1020'); b(x + dx - 1, k * 52 + dy - 1, 1, 1, 'c0a0a0')
    lamplight([(210, 150, 430), (470, 190, 260)], (.50, .46, .74), (1.08, 1.0, .86)); return kit.im.convert('RGB')


def sheet():
    """One leaf of the register: ruled in boxes, a print in every one, and one that is over its line."""
    begin(372, 232, 6); w, h = 372, 232; rag = lambda i, s: (noise(i / 5, s, 3) - .5) * 3.2
    paint(lambda x, y: (PAGE, 3.9 + (noise(x / 34, y / 26, 2) - .5) * 1.0 + (noise(x / 2.2, y / 1.4, 6) - .5) * .7 - max(0, (abs(x - w / 2) - w / 2 + 16) / 13) - max(0, (abs(y - h / 2) - h / 2 + 14) / 12)) if 4 + rag(y, 1) < x < w - 5 + rag(y, 9) and 4 + rag(x, 17) < y < h - 5 + rag(x, 25) else None, 0, 0, w - 1, h - 1)
    LINE = 'a88060'; x0, y0, cw, ch = 24, 26, 81, 60
    for i in range(5): [b(x0 + i * cw, y, 1, 1, LINE) for y in range(y0, y0 + ch * 3 + 1) if noise(i * 9, y / 3, 4) > .20]
    for j in range(4): [b(x, y0 + j * ch, 1, 1, LINE) for x in range(x0, x0 + cw * 4 + 1) if noise(x / 3, j * 9, 8) > .20]
    b(x0, y0 - 9, cw * 4, 2, 'b04c60'); b(x0, y0 - 6, cw * 4, 1, 'b04c60')
    dice = random.Random(11)
    for j in range(3):
        for i in range(4):
            if (i, j) in ((3, 1), (2, 2), (3, 2)): continue                        # this one is for him, and there is room for others
            cx, cy = x0 + cw * (i + .5) + dice.uniform(-5, 5), y0 + ch * (j + .44) + dice.uniform(-3, 3)
            if (i, j) == (2, 1): cx += 27; cy += 10                                # and this is the one over the line
            print_(cx, cy, dice.uniform(1.0, 1.36), dice.uniform(-26, 26))
            n = x0 + cw * i + 14                                                  # a word beside it, in a hand nobody has to read
            low = y0 + ch * (j + 1) - 8; end = n + dice.randint(28, 48); u = n
            while u < end:
                for _ in range(dice.randint(2, 5)): e, q = dice.choice((2, 3, 3, 4)), dice.choice((1, 2, 2, 3, 5)); l([(u, low), (u + e // 2, low - q), (u + e, low - dice.randint(0, 1))], '8c6c58', 1); u += e
                u += 4
    kit.outline('5a3c30'); return kit.im


def tansy():
    """The forearm of Tansy, grey with rings, and the white paw that lies on the edge of the paper."""
    s = Near('tansy', 3.0, 112, 76); c = s.c; look = s.look; hair = lambda a, n: fur(.5, a, 6, .9, n)
    q = c.lump(z=0, tex=hair(28, 3)); q.limb(look.coat, (-8, 72, 18), (18, 57, 15), (44, 43, 12.4), (62, 34, 11))
    for i, k in enumerate((.18, .36, .54, .72)):
        x, y = -4 + 70 * k, 70 - 38 * k; r = 16.4 - 6.4 * k; f = c.lump(z=5 + i * .1, tex=hair(28, 9 + i)); f.limb(cats.COAT['slate'], (x - r * .42, y - r * .80, 1.0), (x + r * .16, y - r * .22, 1.9), (x + r * .50, y + r * .72, 1.0), z=r * .55)
    q = c.lump(z=3, tex=hair(20, 5)); q.limb(look.belly, (60, 35, 11.2), (70, 30.4, 11)); q.ball(look.belly, 78, 27, 13.6, 11.4)
    for i, (x, y) in enumerate(((84, 16.6), (90.6, 22.4), (91.6, 30.4), (86.4, 36.8))): f = c.lump(z=9 + i * .3, tex=hair(20, 8 + i)); f.ball(look.belly, x, y, 5.2, 4.6)
    # the cuff of her coat, with its green hem
    q = c.lump(z=12, tex=lambda x, y: math.sin((x - y) * .62) * .55); q.slab(cats.LINEN, [(-6, 34), (8, 40), (22, 53), (27, 66), (24, 80), (-6, 80)], rise=8); q = c.lump(z=17); q.limb(cats.SEAGREEN, (7, 38.6, 1.6), (22.4, 52.4, 1.6), (27.6, 66, 1.6), (25, 79, 1.6))
    c.fire(); kit.outline(cats.INK); return kit.im


def foot():
    """His foot, and the hem of his robe above it: he looks where to put it and does not hurry."""
    s = Near('kitten', 5.4, 46, 62); c = s.c; look = s.look; c.pose(0, 0, 0, 0, 22)
    q = c.lump(z=0, tex=fur(.42, 250, 2.4, .42, 3)); q.limb(look.coat, (39, 10, 6.4), (31, 16, 5.8), (24, 21, 5.6)); q = c.lump(z=2, tex=fur(.36, 250, 2.4, .42, 5)); q.ball(look.belly, 19.4, 24.4, 7.6, 6.4, rz=6)
    for i, (x, y) in enumerate(((13.0, 21.4), (12.8, 26.2), (16.4, 30.2), (21.8, 31.0))): t = c.lump(z=5 + i * .2); t.ball(look.belly, x, y, 2.5, 2.3)
    q = c.lump(z=9, tex=lambda u, v: math.sin((u + v * .4) * 1.3) * .5); q.slab(cats.LINEN, [(27, -26), (24.6, -14), (24, -3), (26, 5), (31, 12), (38, 18), (49, 21), (49, -26)], rise=3.4); q = c.lump(z=11, paint=lambda u, v: cats.GOLD if int(u * .9 + v * .9) % 3 == 0 else None); q.limb(cats.AEGEAN, (27.4, -26, 1.2), (25.2, -14, 1.2), (24.6, -4, 1.2), (25.2, 1, 1.2), (26.6, 5.4, 1.2), (31.4, 12.2, 1.2), (38.2, 18, 1.2), (48, 21, 1.2))
    c.fire(); kit.outline(cats.INK); return kit.im


def book():
    """His journal on the lap, moved a little to the side: a soft cover that has been opened often."""
    clay.SCALE = 2; c = Clay(110, 78); H1 = '28141a 54282c 86443a b06848 d49468 f0c898'.split(); wear = lambda x, y: (noise(x / 7, y / 6, 4) - .5) * .8 + (noise(x * .9, y * .9, 8) - .5) * .3
    q = c.lump(z=-3); q.slab(PAGE, [(13, 30), (72, 10), (100, 56), (40, 74)], rise=2); q = c.lump(z=0, tex=wear); q.slab(H1, [(9, 27), (68, 6), (97, 52), (37, 70.6)], rise=2.2)
    for (ax, ay), (bx, by) in (((14, 29), (67, 10)), ((67, 10), (92, 51)), ((92, 51), (39, 66.6)), ((39, 66.6), (14, 29))):
        n = int(math.hypot(bx - ax, by - ay) / 3); [c.mark(ax + (bx - ax) * i / n, ay + (by - ay) * i / n, 'e8c088', 1.3, .7) for i in range(n)]
    q = c.lump(z=5, tex=wear); q.limb(cats.RED, (22, 20.6, 2.0), (52, 67, 2.0)); q = c.lump(z=7, gloss=.8); q.ball(cats.GOLD, 37, 43.6, 4.2, 3.6)
    c.fire(); clay.SCALE = 1; kit.outline('1c0e14'); return kit.im


ALL = {'pawLap': lap, 'pawQuay': quay, 'pawSheet': sheet, 'pawTansy': tansy, 'pawFoot': foot, 'pawBook': book, 'pawPerch': perch, 'pawToes': lambda: {f'pawToes{n}': toes(n) for n in range(3)}, 'pawBoots': lambda: {f'pawBoots{n}': boots(n) for n in range(3)}, 'pawTable': table, 'pawCloth': cloth, 'pawBowl': lambda: {f'pawBowl{n}': bowl(n / 2) for n in range(3)}, 'pawKettle': arm, 'pawGuest': lambda: {'pawGuest0': guest(('shut', 'shut')), 'pawGuest1': guest('open', 1), 'pawGuest2': guest('glad', 1, 'open')}, 'pawMitt': lambda: {'pawMitt0': mitt(), 'pawMitt1': mitt(True)}, 'pawKnees': knees, 'pawSkirt': lambda: knees(True), 'pawKitten': lambda: {'pawKitten0': kitten(), 'pawKitten1': kitten(breath=1), 'pawKitten2': kitten(('open', 'shut'), 1), 'pawKitten3': kitten(('open', 'open'), 1)}}


def lap_look(n=0, skirt=False):
    im = lap().convert('RGBA'); lay(im, dyed(knees(skirt), '8a7a5a' if skirt else '8a6448'), 0, 0, -6, 5, 110); return lay(im, kitten() if n == 0 else kitten(('open', 'shut'), 1), 246, 88, -5, 6, 100)


def fold_look():
    im = table().convert('RGBA'); lay(im, cloth(), 78, 144, 0, 3, 110); lay(im, bowl(0), 372, 138, 5, 3, 110); return lay(im, arm(), 338, -8, -4, 7, 90)


def guest_look(n=0):
    im = table().convert('RGBA'); clip = guest(('shut', 'shut')) if n == 0 else guest('open', 1); lay(im, clip, 220 - 26 * 5 + 40, 0); base = table().convert('RGBA'); im.paste(base.crop((0, TOP, W, H)), (0, TOP)); lay(im, cloth(), 60, 144, 0, 3, 110)
    X = 150 if n == 0 else 164; lay(im, bowl(0 if n == 0 else 1), X, 100, 0, 3, 110)
    if n: lay(im, mitt(), X + 14, 138, 2, 3, 90); lay(im, mitt(True), X + 112, 138, -2, 3, 90)
    else: lay(im, mitt(), X + 4, 130, 2, 3, 90)
    return im


def feet_look(n=0):
    im = perch().convert('RGBA'); lay(im, toes(n), 82, 62, 5, 5, 110); lay(im, boots(n), 316, 58, 6, 6, 110); im.paste(perch().crop((0, 0, W, 66)), (0, 0)); return im


def register_look(n=0):
    im = quay().convert('RGBA'); p = sheet(); x = 120 + n * 34; lay(im, p, x, 62, 5, 6, 120); lay(im, tansy(), x - 190, 142, -4, 8, 110); f = foot(); return lay(im, f, 452, 268 - f.height, -6, 9, 100)


def book_look():
    im = lap().convert('RGBA'); lay(im, dyed(knees(), '8a6448'), 0, 0, -6, 5, 110); lay(im, book(), 118, 166, -4, 6, 110); return lay(im, kitten(('open', 'open'), 1), 246, 88, -5, 6, 100)


LOOKS = {'register': register_look, 'register2': lambda: register_look(1), 'book': book_look, 'feet': feet_look, 'feet2': lambda: feet_look(2), 'fold': fold_look, 'guest': guest_look, 'guest2': lambda: guest_look(1), 'lap': lap_look, 'lap2': lambda: lap_look(2, True)}

def one(name): p = (ALL | LOOKS)[name](); return p if isinstance(p, dict) else {name: p}


if __name__ == '__main__':
    mode = sys.argv[1]; names = (sys.argv[3:] if mode == 'sheet' else sys.argv[2:]) or list(ALL); got = {}
    with ProcessPoolExecutor(3) as many: [got.update(p) for p in many.map(one, names)]          # each picture stands by itself
    if mode == 'pack': [(p.save(os.path.join(HOME, k + '.png'), optimize=True), print(k, p.size)) for k, p in got.items()]
    else:
        s = Image.new('RGB', (max(p.width for p in got.values()) * 2, sum(p.height * 2 + 6 for p in got.values())), (90, 100, 120)); y = 0
        for p in got.values(): q = p.convert('RGBA').resize((p.width * 2, p.height * 2), 0); s.paste(q, (0, y), q); y += q.height + 6
        s.save(sys.argv[2]); print(s.size)
