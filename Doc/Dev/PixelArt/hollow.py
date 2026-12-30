"""The building kit of Plumhollow, a rich Chinese river town: curved roofs of glazed tiles with gold along the edge, red columns, painted brackets,
lit lattice, white stone rails, moon doors in green knolls. Light from the top left, no outlines, warm windows. 24 pixels are one unit.
hollow_town.py puts the houses together, hollow_cliff.py takes its pavilions from here, hollow_things.py the rest."""
import math, random
import kit
from kit import b, dark, l, lamp, light, mix, o, poly
from clay import noise
from tudor import tone

RED = '35101f 5a1627 86212f ad332f d05a42 ee8f63 ffc79a'.split()
GILT = '4a2618 7c4a1e b47a28 e0ad42 f8d877 fff4c0'.split()
JADE = '0d2230 124046 1c6563 2f8c74 5fb68c a6dcab dcf3cf'.split()
BLUE = '10173c 1a2a66 25478f 3b70b4 6ba1d2 abd0e8 e0f0f4'.split()
PLUM = '220f33 40184f 652b69 8f4486 bd6da2 e3a4bf fbdcdc'.split()
AMBER = '40201a 74381a a9601f d58d2c f2bd4e fbe08a fff6cc'.split()
GREY = '171a2e 272d47 3c4563 5a6782 8290a4 b2bfc6 dde4df'.split()
ROSE = '340c22 611429 922532 bf4038 e2694a f59d6d ffd3a4'.split()
WHITE = '514a6b 7a7290 a59db0 cdc3c6 e9dfd2 f8f1e0 fffcf0'.split()
MARBLE = '48476a 6c6e8e 9699ad c0c1c8 dfdcd4 f3eee0 fffdf4'.split()
DARKWOOD = '1c0e1d 34182a 512733 74393a 9c5744 c37e55 e2ab74'.split()
STONE = '2e2a48 4b4664 6d6880 928c98 b7aeac d8ccbd f0e6d0'.split()
GLOW = '7c3414 b4561c dc842a f6b444 ffdc7c fff6cc'.split()
LEAF = '10262c 1a4038 2a5f40 458147 70a44e a5c55f d8e287'.split()
TILES = dict(jade=JADE, blue=BLUE, plum=PLUM, amber=AMBER, grey=GREY, rose=ROSE)
_h = lambda i, j=0, s=0: (lambda v: v - math.floor(v))(math.sin(i * 127.1 + j * 311.7 + s * 74.7) * 43758.5453)


def hexa(ramp, k):
    """A tone between two steps of a ramp, written as the other functions of the kit want it."""
    return '%02x%02x%02x' % tone(ramp, k)[:3]


def put(x, y, col):
    if 0 <= x < kit.im.size[0] and 0 <= y < kit.im.size[1]: kit.im.putpixel((int(x), int(y)), tuple(bytes.fromhex(col)) + (255,))


def stamp(x, y, rows, cols, flip=False):
    """A small picture written down in letters; x, y is its middle at the foot."""
    w = len(rows[0]); x0 = round(x - w / 2); y0 = round(y - len(rows))
    for j, r in enumerate(rows):
        for i, ch in enumerate(r[::-1] if flip else r):
            if ch in cols: put(x0 + i, y0 + j, cols[ch])


# ---- roofs -------------------------------------------------------------------------------------------------------------------------------------
TAIL = ['.....ggg....', '...ggyyyg...', '..gyyddgyg..', '..gyd..dyg..', '..gyd...dg..', '..gyyd......', '..dgyydd....', '...gyyyyd...', '..gyyyyyyd..', '..gydyyyyd..', '.gyyyyyyyd..', 'gyyddyyyyd..', '.dd.gyyyyd..', '....gyyyyd..']
BEAST = ['.g.', 'gyd', '.yd', 'gyd', 'yyd']
BELL = ['.g.', '.g.', 'gyd', 'gyd', '.r.', '.r.']


def roof(cx, y, w, h, tiles='jade', ridge=.60, lift=11, col=6, crest='pearl', beasts=3, tails=True, bells=True, dim=0.0, trim=None):
    """A glazed roof from the front. y: its eave in the middle, w: from tip to tip, h: from there to the ridge. Returns the top of the ridge."""
    T = TILES[tiles] if isinstance(tiles, str) else tiles; px = kit.im.load(); W, H = kit.im.size; half = w / 2; r = half * ridge; q = lift / h; cx = round(cx); y = round(y)
    up = lambda u: lift * max(0, (abs(u) - .42) / .58) ** 2.3
    side = lambda t: half if t <= q else r + (half - r) * max(0, 1 - (t - q) / (1 - q)) ** 1.9
    sag = lambda x: 3.0 * (1 - min(1, abs(x - cx) / max(1, r)) ** 2)
    shape = ((1.3, .7, .1, -.6, -1.5, -1.9), (1.2, .4, -.7, -1.6, -1.9))[0 if col == 6 else 1]
    for x in range(max(0, math.ceil(cx - half)), min(W, math.floor(cx + half) + 1)):
        dx = x + .5 - cx; u = dx / half; low = round(y - up(u)); c = math.floor(dx / col); f = int(dx - c * col); near = _h(c, 1, w)
        for yy in range(max(0, int(y - h - 2)), min(H, low + 1)):
            t = max(0, (y - yy) / h)
            if (yy < low - 3 and abs(dx) > side(t)) or t > 1 - sag(x) / h * .5: continue
            down = low - yy; row = int((down + (3 if f > 3 else 0)) / 6); g = (down + (3 if f > 3 else 0)) - row * 6
            k = 2.75 - dim + shape[min(f, len(shape) - 1)] + .55 * (1 - t) - .55 * u + (_h(c, row, 3) - .5) * .5
            if g < 1.2: k -= .8 if f <= 3 else -.7                                 # where one tile lies on the next
            if f <= 2 and .20 < t - .06 * near < .32: k += .9                      # the glaze shines where the roof bends out
            if t > .90: k -= 1.1
            px[x, yy] = tone(T, k)
    # the edge: gilded ends of the round tiles, tongues between them, a red board and its shade
    for x in range(math.ceil(cx - half), math.floor(cx + half) + 1):
        dx = x + .5 - cx; low = round(y - up(dx / half)); f = int(dx - math.floor(dx / col) * col)
        put(x, low + 1, GILT[4 if f < 2 else 3 if f < 3 else 1]); put(x, low + 2, GILT[3 if f < 2 else 2 if f < 4 else 0]); 
        if f > 3: put(x, low + 3, T[2]); put(x, low + 2, T[3])
        put(x, low + 4 if f > 3 else low + 3, RED[1]); put(x, low + 5 if f > 3 else low + 4, RED[0])
    top = y - h
    # ridges that run down to the corners, with their small beasts
    for s in (-1, 1):
        path = [(cx + s * side(t), y - t * h) for t in [q + (1 - q) * i / 60 for i in range(61)]][::-1]; tip = (cx + s * half, y - lift)
        for i, (x, yy) in enumerate(path): p = i / 60; m = 2 + (i < 20); b(x - m + (s < 0), yy - 3, m * 2, 5, T[1]); b(x - m + (s < 0), yy - 4, m * 2, 2, T[4 if s < 0 else 3]); put(x, yy - 4, GILT[4] if i % 6 < 3 else GILT[3])
        poly([(tip[0] - s * 7, tip[1] + 2), (tip[0] + s * 2, tip[1] - 3), (tip[0] + s * 5, tip[1] - 11), (tip[0] + s * 1, tip[1] - 6), (tip[0] - s * 6, tip[1] - 3)], T[2]); l([(tip[0] - s * 6, tip[1] - 3), (tip[0] + s * 1, tip[1] - 6), (tip[0] + s * 4, tip[1] - 11)], GILT[4]); put(tip[0] + s * 5, tip[1] - 12, GILT[5])
        for i in range(beasts): x, yy = path[int(56 - i * 8)]; stamp(x - s, yy - 3, BEAST, dict(g=GILT[4], y=GILT[3], d=GILT[1]), s > 0)
        if bells: stamp(tip[0] + s * 1, tip[1] + 9, BELL, dict(g=GILT[4], y=GILT[3], d=GILT[1], r=RED[3]))
    # the great ridge
    for x in range(math.ceil(cx - r - 1), math.floor(cx + r + 2)):
        yy = top + round(sag(x)); n = (x - cx) % 12; b(x, yy - 7, 1, 9, T[1]); b(x, yy - 6, 1, 3, T[3 if n < 6 else 2]); b(x, yy - 8, 1, 2, GILT[4 if x < cx else 3]); b(x, yy - 3, 1, 1, GILT[3]); b(x, yy + 1, 1, 1, GILT[1])
        if n in (2, 3): b(x, yy - 6, 1, 2, GILT[4])
    if tails:
        for s in (-1, 1): stamp(cx + s * (r - 1), top + 3, TAIL, dict(g=GILT[5], y=GILT[3], d=GILT[1]), s > 0)
    if crest == 'pearl': o(cx, top - 9, 7, 7, GILT[1]); o(cx, top - 10, 6, 6, GILT[3]); o(cx, top - 10, 4, 4, RED[3]); o(cx - 1, top - 11, 2, 2, RED[5]); [put(cx + i, top - 18 + abs(i), GILT[4]) for i in (-1, 0, 1)]
    elif crest == 'plum': blossom(cx, top - 9, 6)
    elif crest == 'gourd': b(cx - 4, top - 9, 9, 4, GILT[2]); o(cx, top - 13, 5, 5, GILT[2]); o(cx, top - 14, 4, 4, GILT[3]); o(cx, top - 21, 3, 3, GILT[3]); o(cx - 1, top - 22, 1, 1, GILT[5]); b(cx, top - 28, 1, 5, GILT[4]); o(cx - 2, top - 15, 1, 1, GILT[5])
    return top - 8


def blossom(cx, cy, r, col=None, heart=None):
    """The town's sign: five round petals, the same on both sides, with a heart of another colour, so that it is a flower at any size."""
    c1, c2 = col or ('c0466e', 'f29ab2'); q = max(1.3, r * .54); X, Y = round(cx), round(cy); own = r * .26; heart = heart or (GILT[4] if col is None else RED[3])
    at = [(math.cos(math.radians(72 * i - 90)) * r * .62, math.sin(math.radians(72 * i - 90)) * r * .62) for i in range(5)]
    for y in range(-int(r + 2), int(r + 2)):
        for x in range(int(r + 2)):
            d = sorted(math.hypot(x - a, y - e) for a, e in at)
            if math.hypot(x, y) <= max(.6, own): c = heart
            elif d[0] > q: continue
            else: c = c1 if d[0] > q * .72 or (r > 5 and d[1] - d[0] < .9) else c2
            put(X + x, Y + y, c); put(X - x, Y + y, c)


# ---- under the eaves -----------------------------------------------------------------------------------------------------------------------------
def rafters(x0, x1, y, deep=5):
    """The shade under a roof with the green ends of the rafters in it."""
    b(x0, y, x1 - x0, deep, RED[0])
    for x in range(round(x0) + 2, round(x1) - 2, 5): b(x, y, 3, deep - 2, JADE[2]); b(x, y, 2, 1, JADE[4]); put(x + 1, y + 1, GILT[4])


def brackets(x0, x1, y, step=16, high=10):
    """Painted brackets, blue and green by turns, white along their edges, on a red ground."""
    b(x0, y, x1 - x0, high, RED[1]); n = max(1, round((x1 - x0) / step)); gap = (x1 - x0) / n
    for i in range(n + 1):
        x = round(x0 + gap * i); R = (BLUE, JADE)[i % 2]
        for w, yy, h in ((6, high - 3, 3), (10, high - 6, 3), (14, high - 9, 3)):
            a, e = max(x0, x - w // 2), min(x1, x + w // 2); b(a, y + yy, e - a, h, R[2]); b(a, y + yy, e - a, 1, R[5]); b(a, y + yy + h - 1, e - a, 1, R[1])
        b(max(x0, x - 1), y + high - 9, 2, 9, GILT[4])


def beam(x0, x1, y, high=8, seed=0):
    """The painted beam above the columns: panes of blue and green between lines of gold."""
    x0, x1 = round(x0), round(x1); b(x0, y, x1 - x0, high, BLUE[1]); n = max(3, (x1 - x0) // 22); w = (x1 - x0) / n
    for i in range(n):
        a = round(x0 + i * w); e = round(x0 + (i + 1) * w); R = (JADE, BLUE, RED)[(i + seed) % 3]; b(a + 1, y + 1, e - a - 2, high - 2, R[2]); b(a + 1, y + 1, e - a - 2, 1, R[4]); m = (a + e) // 2
        poly([(m - 6, y + high // 2), (m, y + 1), (m + 6, y + high // 2), (m, y + high - 2)], R[4]); b(m - 2, y + high // 2 - 1, 4, 2, GILT[5]); b(a, y, 1, high, GILT[4])
    b(x0, y, x1 - x0, 1, GILT[4]); b(x0, y + high - 1, x1 - x0, 1, GILT[2]); b(x1 - 1, y, 1, high, GILT[3])


def column(x, y0, y1, w=6, ramp=RED, rings=True):
    x = round(x - w / 2); n = len(ramp) - 1
    for i in range(w): t = i / max(1, w - 1); b(x + i, y0, 1, y1 - y0, hexa(ramp, (2.4, 3.6, 4.4, 3.4, 2.4, 1.3)[min(5, int(t * 5.99))]))
    if rings:
        for yy in (y0, y1 - 9): b(x, yy, w, 4, GILT[3]); b(x, yy, w, 1, GILT[5]); b(x, yy + 3, w, 1, GILT[1]); b(x + w - 1, yy, 1, 4, GILT[1])
    b(x - 2, y1 - 4, w + 4, 4, MARBLE[3]); b(x - 2, y1 - 4, w + 4, 1, MARBLE[6]); b(x - 1, y1 - 1, w + 4, 1, MARBLE[1])


# ---- walls and openings --------------------------------------------------------------------------------------------------------------------------
def paper(x, y, w, h, lit=True):
    """Paper in a window with a lamp behind it."""
    px = kit.im.load(); W, H = kit.im.size
    for yy in range(max(0, y), min(H, y + h)):
        for xx in range(max(0, x), min(W, x + w)):
            u, v = (xx + .5 - x) / w - .5, (yy + .5 - y) / h - .56; px[xx, yy] = tone(GLOW, 4.6 - 5.2 * (u * u + v * v) ** .5 * 1.1 + (noise(xx / 3, yy / 3, 5) - .5) * .5) if lit else tone(PLUM, 1.4 - v)


def lattice(x, y, w, h, kind='square', lit=True, wood=RED, frame=2):
    x, y, w, h = map(round, (x, y, w, h)); paper(x, y, w, h, lit); bar = wood[1]; hi = wood[3]; m, n = x + w // 2, y + h // 2
    if kind == 'square':
        for i in range(x + 4, x + w - 2, 5): b(i, y, 1, h, bar)
        for j in range(y + 4, y + h - 2, 5): b(x, j, w, 1, bar)
    elif kind == 'diamond':
        for yy in range(h):
            for xx in range(w):
                if (xx + yy - w // 2) % 8 == 0 or (xx - yy - w // 2) % 8 == 0: put(x + xx, y + yy, bar)
    elif kind == 'bars':
        for i in range(x + 3, x + w - 1, 4): b(i, y, 1, h, bar)
        b(x, y + h // 3, w, 2, bar); b(x, y + h * 2 // 3, w, 2, bar)
    elif kind == 'ice':                                                            # cracked ice: straight bars between uneven cells
        r = random.Random(w * 31 + h * 7); g = 9; pts = [(i * g + r.uniform(-3.2, 3.2), j * g + r.uniform(-3.2, 3.2)) for i in range(-1, w // g + 3) for j in range(-1, h // g + 3)]
        for yy in range(h):
            for xx in range(w):
                q = sorted((xx - a) ** 2 + (yy - e) ** 2 for a, e in pts)[:2]
                if q[1] ** .5 - q[0] ** .5 < 1.05: put(x + xx, y + yy, bar)
    elif kind == 'round':
        for i in range(x + 3, x + w - 1, 4): b(i, y, 1, h, bar)
        q = min(w, h) // 2 - 3; o(m, n, q, q, bar); paper(m - q + 2, n - q + 2, q * 2 - 3, q * 2 - 3, lit); kit.d.ellipse((m - q, n - q, m + q, n + q), outline='#' + bar); blossom(m, n, q * .8, (wood[2], wood[4]))
    if frame: b(x - frame, y - frame, w + 2 * frame, frame, wood[4]); b(x - frame, y + h, w + 2 * frame, frame, wood[1]); b(x - frame, y - frame, frame, h + 2 * frame, wood[3]); b(x + w, y - frame, frame, h + 2 * frame, wood[1]); b(x - frame, y - frame, w + 2 * frame, 1, GILT[3])
    if lit: lamp(x + w / 2, y + h / 2, max(16, (w + h) * .55))


def moon(cx, cy, r, lit=True, ring=MARBLE, inside=None):
    """A round door: a ring of white stone and the warm room behind it."""
    cx, cy = round(cx), round(cy); o(cx, cy, r + 5, r + 5, ring[1]); o(cx, cy, r + 4, r + 4, ring[3]); o(cx - 1, cy - 1, r + 3, r + 3, ring[5]); o(cx, cy, r + 1, r + 1, ring[2]); o(cx, cy, r, r, GLOW[0] if lit else PLUM[0])
    for i in range(12): a = math.radians(30 * i + 15); put(cx + math.cos(a) * (r + 3), cy + math.sin(a) * (r + 3), ring[2])
    px = kit.im.load()
    for yy in range(cy - r + 1, cy + r):
        for xx in range(cx - r + 1, cx + r):
            q = math.hypot(xx - cx, yy - cy)
            if q < r - .5: v = (yy - cy) / r; px[xx, yy] = tone(GLOW, 3.9 - 2.6 * q / r + .8 * v) if lit else tone(PLUM, 1.2 - .8 * v)
    if inside: inside(cx, cy, r)
    if lit: lamp(cx, cy, r * 1.9)


def wall(x, y, w, h, ramp=WHITE, foot=None, seed=1):
    """Smooth plaster, a little shade under the roof."""
    x, y, w, h = map(round, (x, y, w, h)); px = kit.im.load(); W, H = kit.im.size
    for yy in range(max(0, y), min(H, y + h)):
        for xx in range(max(0, x), min(W, x + w)): e = yy - y; px[xx, yy] = tone(ramp, 4.5 - .9 * (xx - x) / w + (noise(xx / 7, yy / 5, seed) - .5) * .7 - (1.7 if e < 3 else .8 if e < 6 else 0))
    if foot:
        for i, xx in enumerate(range(x, x + w, 9)): b(xx, y + h - foot, min(9, x + w - xx), foot, STONE[3 + (i * 7 + seed) % 2]); b(xx, y + h - foot, min(9, x + w - xx), 1, STONE[5]); b(xx + 8, y + h - foot, 1 if xx + 8 < x + w else 0, foot, STONE[1])


# ---- stone ---------------------------------------------------------------------------------------------------------------------------------------
def terrace(x, y, w, h, ramp=MARBLE):
    """The stone base of a hall; y is its foot. A light floor edge, carved fields below."""
    x, y, w, h = map(round, (x, y, w, h)); b(x, y - h, w, h, ramp[3]); b(x - 2, y - h, w + 4, 3, ramp[5]); b(x - 2, y - h, w + 4, 1, ramp[6]); b(x - 1, y - h + 3, w + 2, 1, ramp[1]); b(x - 2, y - 3, w + 4, 3, ramp[2]); b(x - 2, y - 3, w + 4, 1, ramp[4])
    if h > 11:
        n = max(1, w // 26); g = w / n
        for i in range(n): a = round(x + i * g) + 3; q = round(g) - 6; b(a, y - h + 5, q, h - 10, ramp[2]); b(a + 1, y - h + 6, q - 1, h - 11, ramp[4]); b(a + 3, y - h // 2 - 1, q - 6, 1, ramp[2]); b(a + q // 2 - 2, y - h // 2 - 2, 4, 3, ramp[6])
    b(x + w - 2, y - h + 3, 2, h - 6, ramp[2])


def rail(x0, x1, y, high=13, step=17, ramp=MARBLE):
    """A white stone rail with lotus buds on its posts; y is its foot."""
    x0, x1, y = round(x0), round(x1), round(y); n = max(1, round((x1 - x0) / step)); g = (x1 - x0) / n
    b(x0, y - high + 3, x1 - x0, 2, ramp[6]); b(x0, y - high + 5, x1 - x0, 1, ramp[2]); b(x0, y - high + 6, x1 - x0, 2, ramp[2]); b(x0, y - 6, x1 - x0, 5, ramp[4]); b(x0, y - 6, x1 - x0, 1, ramp[6]); b(x0, y - 1, x1 - x0, 1, ramp[1])
    for i in range(n):
        a = round(x0 + i * g) + 2; q = round(g) - 4; m = a + q // 2; b(m - 1, y - high + 6, 3, 2, ramp[5]); b(a + 2, y - 4, q - 3, 1, ramp[2])
    for i in range(n + 1): x = round(x0 + i * g) - 2; b(x, y - high, 5, high, ramp[4]); b(x, y - high, 2, high, ramp[6]); b(x + 4, y - high, 1, high, ramp[2]); b(x - 1, y - high, 7, 1, ramp[5]); b(x, y - high - 3, 5, 3, ramp[5]); b(x + 1, y - high - 5, 3, 2, ramp[6]); b(x + 4, y - high - 3, 1, 3, ramp[2]); b(x, y - 1, 6, 1, ramp[1])


def stairs(cx, y, w, n=5, rise=4, ramp=MARBLE, carpet=None):
    """Steps toward the viewer, the lowest one in front at y; w is the width of the top one."""
    for i in range(n):
        q = w + (n - 1 - i) * 0; yy = y - (i + 1) * rise; b(cx - q / 2, yy, q, rise, ramp[4 if i % 2 else 3]); b(cx - q / 2, yy, q, 1, ramp[6]); b(cx - q / 2, yy + rise - 1, q, 1, ramp[2])
        if carpet: b(cx - carpet / 2, yy, carpet, rise, RED[3]); b(cx - carpet / 2, yy, carpet, 1, RED[5]); b(cx - carpet / 2, yy + rise - 1, carpet, 1, RED[1]); b(cx - carpet / 2, yy, 2, rise, GILT[3]); b(cx + carpet / 2 - 2, yy, 2, rise, GILT[3])
    for s in (-1, 1): x = cx + s * (w / 2 + 3); b(x - 3, y - n * rise - 2, 6, n * rise + 2, ramp[3]); b(x - 3, y - n * rise - 2, 6, 2, ramp[6]); b(x - 3, y - n * rise, 2, n * rise, ramp[5]); b(x + 2, y - n * rise, 1, n * rise, ramp[1])


# ---- light and signs -----------------------------------------------------------------------------------------------------------------------------
def lantern(x, y, r=6, col=RED, tassel=True, lit=True, string=4):
    """A paper lantern; y is where it hangs from."""
    x, y = round(x), round(y); b(x, y, 1, string, DARKWOOD[1]); y += string; b(x - r // 2, y, r + 1, 2, GILT[3]); b(x - r // 2, y, r + 1, 1, GILT[5]); cy = y + 2 + r * .8; o(x, cy, r, r * .85, col[2]); o(x - .5, cy - .3, r - 1, r * .85 - 1, col[3]); o(x - 1, cy, r * .62, r * .62, col[4]); o(x - 1, cy, r * .32, r * .4, col[6])
    for i in range(1, 3): xx = r * i * .42; [b(x + s * xx, cy - r * .55, 1, r * 1.1, col[2]) for s in (-1, 1)]
    yy = round(cy + r * .8); b(x - r // 2, yy, r + 1, 2, GILT[3]); b(x - r // 2, yy + 1, r + 1, 1, GILT[1])
    if tassel: b(x, yy + 2, 1, 2, GILT[4]); b(x - 1, yy + 4, 3, 5, col[3]); b(x, yy + 4, 1, 6, col[5])
    if lit: lamp(x, cy, r * 4.2)


def plaque(cx, y, w, h, draw=None, col=DARKWOOD[1]):
    """A sign of dark lacquer in a gold frame. What it says it says with a picture."""
    x = round(cx - w / 2); b(x - 3, y - 3, w + 6, h + 6, GILT[1]); b(x - 3, y - 3, w + 6, 2, GILT[5]); b(x - 3, y - 3, 2, h + 6, GILT[4]); b(x - 2, y - 2, w + 4, h + 4, GILT[3]); b(x, y, w, h, col); b(x, y, w, 1, dark(col, .5))
    for s in (-1, 1): [o(cx + s * (w / 2 + 2), y + e, 2, 2, GILT[4]) for e in (-2, h + 1)]
    if draw: draw(round(cx), round(y + h / 2))
