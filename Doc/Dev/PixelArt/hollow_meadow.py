"""The meadows of Plumhollow (owner, 1 January 2027: the grass was only a green field; it is to have the depth of the other towns).

    python3 hollow_meadow.py            grows them on Ground_Hollow.png and Road_Hollow.png, as hollow_ground.py has written them
    python3 hollow_meadow.py look FILE  the same as a picture to look at, nothing is written into the game
    python3 hollow_meadow.py plants     the grasses, reeds and buds that sway: the sheet HollowMeadow

The grass is drawn with the brush of the main city, the forest and the lake (grounds.py): tussocks of single blades over dark roots, tufts, flowers and
pebbles. Only dots on which grass grows are touched, so streets, walls, water, beds and the mist stay as they are. Run it once after hollow_ground.py."""
import ctypes, math, os, random, sys
from PIL import Image, ImageDraw
import hollow_ground as h
from forge import _load
from grounds import Ground, mixed, ramp

ROWS = ramp('122c36 1c3f3a 2a5638 3e6e3c 588a40 779e48 98b450 bac860 dcde86')                          # between the greens of the town and the meadows round the main city
PETAL = [tuple(bytes.fromhex(q)) for q in ('ffd9e2', 'f7b4c6', 'ffeef2', 'e98fab')]
BUDS = (('d2506e', 'ff96ae'), ('e88ca6', 'ffdce6'), ('e8b83e', 'fff0a4'), ('dcd8cc', 'ffffff'), ('8c78dc', 'd0c4ff'))      # there is no spring in Plumhollow (PlumScenes, Dou): everything is in bud, and nothing opens


def covered(m):
    out = (ctypes.c_ubyte * (m.W * m.H))(); C.cover(ctypes.byref(m), out); return bytearray(out)


def buds(g, im, many, ok):
    """Drifts of one kind each: closed buds on thin stalks, close together in the middle and stragglers round it."""
    d = ImageDraw.Draw(im)
    for _ in range(many):
        i, j = random.randrange(16, g.W - 16), random.randrange(16, g.H - 12); a, z = random.choice(BUDS); wide = random.choice((7, 9, 14, 20))
        for _ in range(random.randint(3, 6 + wide // 3)):
            x, y = round(i + random.gauss(0, wide * .5)), round(j + random.gauss(0, wide * .3)); lean = random.choice((-1, 0, 0, 1))
            if not (4 < x < g.W - 4 and 8 < y < g.H - 6) or not ok(y * g.W + x): continue
            d.line((x, y, x, y + 3), fill=ROWS[1]); d.line((x + lean, y - 2, x, y), fill=ROWS[6]); d.rectangle((x + lean, y - 5, x + lean + 1, y - 3), fill='#' + a); d.point((x + lean, y - 5), fill='#' + z); d.point((x + lean, y - 4), fill='#' + z)


def stones(g, im, many, ok):
    """Boulders no higher than a hand, mossy on top, with grass round their feet."""
    px = im.load()
    for _ in range(many):
        i, j = random.randrange(14, g.W - 14), random.randrange(14, g.H - 10)
        if not ok(j * g.W + i): continue
        w, t = random.randint(3, 6), random.randint(2, 4)
        for y in range(-t, 2):
            for x in range(-w, w + 1):
                q = (x / (w + .4)) ** 2 + ((y + t * .35) / (t * .9 + .6)) ** 2
                if q > 1: continue
                v = 2.6 - x / w * 1.1 - (y + t * .4) / t * 1.5 + random.uniform(-.4, .4); c = [(58, 56, 82), (86, 84, 104), (118, 116, 128), (150, 148, 150), (184, 180, 172), (214, 208, 194)][max(0, min(5, int(v + .5)))]
                if y < -t * .5 and random.random() < .45: c = ROWS[5 if random.random() < .5 else 4]
                px[i + x, j + y] = c
        for x in range(-w - 1, w + 2):
            for y in range(random.randint(0, 3)): px[i + x, j + 2 - y] = ROWS[random.choice((2, 3, 5, 6))]


def seeds(g, im, many, ok):
    """Seed heads and dry tips that catch the light."""
    px = im.load()
    for _ in range(many):
        i, j = random.randrange(4, g.W - 4), random.randrange(6, g.H - 4)
        if not ok(j * g.W + i): continue
        q = random.random(); a = (244, 240, 222) if q < .45 else (240, 220, 142) if q < .85 else (206, 122, 84); px[i, j] = a
        if q > .6: px[i, j - 1] = a
        px[i, j + 1] = ROWS[2]


def fallen(im, own, m):
    """Petals of paper under the plum trees, thick near the trunk, a few blown out to the south-east."""
    px = im.load(); dice = random.Random(77)
    for name, x, y in h.standing(r'p_plum\d'):
        size = dict(p_plum0=4.4, p_plum1=3.0, p_plum2=2.3)[name]
        for _ in range(int(150 * size)):
            a, r = dice.uniform(0, math.tau), abs(dice.gauss(0, .62)) * size; u, v = x + math.cos(a) * r + max(0, r - size) * .7, y - .1 + math.sin(a) * r * .46 - max(0, r - size) * .25; i, j = int((u - m.X0) * 24), int((m.Y1 - v) * 24)
            if not (1 < i < m.W - 2 and 1 < j < m.H - 2) or own[j * m.W + i] not in (1, 3): continue
            c = dice.choice(PETAL); px[i, j] = c
            if dice.random() < .35 and own[j * m.W + i + 1] in (1, 3): px[i + 1, j] = c


def grow(old, m, own, g):
    W, H = m.W, m.H; im = old.copy(); g.open = bytearray(1 if q in (1, 3, 4) else 2 if q == 2 else 0 for q in own)
    half = Image.frombytes('L', (W, H), bytes(255 if q == 1 else 0 for q in own)).resize(g.halves, Image.NEAREST); green = g.distance(half)
    g.big = [q * 1.75 + .12 for q in g.big]; g.mid = [q * 1.25 for q in g.mid]                                  # hollows in the shade and slopes in the sun
    px = im.load()
    for j in range(H):
        for i in range(W):
            k = j * W + i
            if own[k] == 1: px[i, j] = g.grass(i, j, k, ROWS, max(0.0, green[k]))
            elif own[k] > 2: px[i, j] = g.grass(i, j, k, ROWS)
    g.lawn(im, g.open, ROWS); free = lambda gap: lambda k: green[k] > gap
    stones(g, im, 210, free(16)); g.tufts(im, 2600, free(9), ROWS); buds(g, im, 1500, free(9)); seeds(g, im, 6000, free(6)); g.pebbles(im, 520, free(6)); fallen(im, own, m)
    for k, q in enumerate(own):                                                        # the rim keeps the sun off the bed below it
        if q == 4: i, j = k % W, k // W; px[i, j] = mixed(px[i, j], ROWS[0], .50)
    new, was = im.tobytes(), old.tobytes(); touched = bytes(1 if new[q:q + 3] != was[q:q + 3] else 0 for q in range(0, W * H * 3, 3)); return im, touched


def dressed(im, touched, m, under):
    """Shade and mist over the new dots, and everything else as it was."""
    buf = (ctypes.c_ubyte * (m.W * m.H * 3)).from_buffer_copy(im.tobytes()); C.dress(ctypes.byref(m), buf, (ctypes.c_ubyte * len(touched)).from_buffer_copy(touched)); out = under.copy(); out.paste(Image.frombytes('RGB', im.size, bytes(buf)), (0, 0), Image.frombytes('L', im.size, bytes(255 * q for q in touched))); return out


# ---- what stands high enough to show the wind: pictures of their own in the sheet HollowMeadow, put up by PlumMeadow.cs -----------------------
def blade(d, x, y, long, turn, bow, rows, lit=0.0, thick=2):
    """One leaf from its root: it rises, leans by turn and bows over; dark at the root, light where the sun meets it."""
    px, py = x, y; n = max(3, int(long))
    for s in range(1, n + 1):
        t = s / n; u, v = x + math.sin(math.radians(turn)) * long * t + bow * t * t, y - math.cos(math.radians(turn)) * long * t + abs(bow) * .34 * t ** 3; c = rows[max(0, min(len(rows) - 1, int(.6 + t ** .75 * (len(rows) - 2.4) + lit)))]
        d.line((round(px), round(py), round(u), round(v)), fill=c)
        if t < .55 and thick > 1: d.point((round(u) + 1, round(v)), fill=rows[max(0, min(len(rows) - 1, int(t * 4 + lit)))])
        px, py = u, v
    return px, py


def clump(name, w, h_, n, long, spread, rows, seed, head=None, heads=0, wide=5):
    """A tuft of n leaves; head draws what sits on the stalks between them."""
    dice = random.Random(seed); h.kit.begin(w, h_); d = h.kit.d; x0, y0 = w // 2, h_ - 4
    for a in range(-wide - 4, wide + 5):                                                 # its own shade on the ground
        for e in range(-2, 3):
            if (a / (wide + 4.5)) ** 2 + (e / 2.6) ** 2 < 1: h.kit.im.putpixel((x0 + a + 1, y0 + e), (14, 30, 44, 120 if (a / (wide + 4.5)) ** 2 + (e / 2.6) ** 2 < .5 else 70))
    leaves = [(-spread + 2 * spread * (k + dice.random()) / n) for k in range(n)]; dice.shuffle(leaves); stalks = [(-spread * .55 + 1.1 * spread * (k + dice.random()) / max(1, heads)) for k in range(heads)]
    for k, turn in enumerate(leaves[: n * 2 // 3]): blade(d, x0 + turn / spread * wide + dice.uniform(-1, 1), y0 + dice.uniform(-1, 1), long * (1 - .32 * abs(turn) / spread) * dice.uniform(.72, 1), turn * .62, turn / spread * long * dice.uniform(.18, .5), rows, dice.uniform(-.9, .1))
    for turn in stalks:
        long_ = long * dice.uniform(1.02, 1.30) * (1 - .12 * abs(turn) / spread); u, v = blade(d, x0 + turn / spread * wide * .7, y0, long_, turn * .55, turn / spread * long * .22 + 2, rows, .3, 1); head(d, u, v, turn / spread, dice)
    for turn in leaves[n * 2 // 3:]: blade(d, x0 + turn / spread * wide + dice.uniform(-1, 1), y0 + dice.uniform(0, 1.4), long * (1 - .3 * abs(turn) / spread) * dice.uniform(.42, .78), turn * .7, turn / spread * long * dice.uniform(.2, .5), rows, dice.uniform(-.2, .9))
    h.kit.keep(name, x0, y0 + 1)


def plume(rows, long):
    """The feather of silver grass: it hangs to the side the stalk leans to, light above and dull below."""
    def draw(d, x, y, side, dice):
        way = 1 if side >= -.15 else -1; n = long + dice.randint(-2, 2)
        for s in range(n):
            t = s / n; u, v = x + way * (s * .62), y - (n * .52) * math.sin(t * 2.2) + s * .10; r = 2.4 * math.sin(math.pi * min(1, t * .9 + .12))
            for q in range(-round(r), round(r) + 1): d.point((round(u - way * q * .5), round(v + q)), fill=rows[max(0, min(len(rows) - 1, int(3.4 - q * .9 + dice.uniform(-.9, .9))))])
    return draw


def cattail(d, x, y, side, dice):
    x, y = round(x), round(y); d.line((x, y - 5, x, y), fill='#c9a26a'); d.rectangle((x - 1, y, x + 1, y + 8), fill='#5a2c22'); d.line((x - 1, y + 1, x - 1, y + 6), fill='#a8623c'); d.line((x + 1, y + 1, x + 1, y + 8), fill='#38182a')


def ear(d, x, y, side, dice):
    for s in range(6): d.point((round(x + side * s * .6), round(y - 2 + s)), fill=('#fbeeb0', '#e8c868', '#c79a48')[s % 3]); d.point((round(x + side * s * .6) + 1, round(y - 1 + s)), fill='#b98440')


def bud(a, z):
    def draw(d, x, y, side, dice):
        x, y = round(x), round(y); d.rectangle((x - 1, y - 3, x + 1, y), fill='#' + a); d.line((x, y - 4, x, y - 4), fill='#' + a); d.line((x - 1, y - 3, x - 1, y - 1), fill='#' + z); d.line((x - 1, y + 1, x + 1, y + 1), fill=ROWS[3])
    return draw


SILVER = ramp('16323a 24504a 3a6e52 5c8f5c 86ae6a b4cc84 dce4a8'); PLUMES = ramp('8c7e9e b0a2b8 d2c6d0 ece2e2 fffaf2'); STRAW = ramp('2a3a34 4a5a38 74803e a0a04a c8b858 e8d47c f8ecb0'); RUSH = ramp('10303a 1c4a46 2e6650 468258 68a060 94bc6a c4d884')


def plants():
    h.kit.parts.clear(); h.kit.lamps.clear()
    for k in range(3): clump(f'm_low{k}', 44, 30, 17, 13 + k, 66, ROWS[1:8], 40 + k, wide=6)
    for k in range(3): clump(f'm_tall{k}', 58, 48, 22, 23 + k * 2, 50, ROWS[1:], 50 + k, ear, 3 + k, wide=8)
    for k in range(3): clump(f'm_silver{k}', 78, 70, 22 + 3 * k, 30 + k * 2, 56, SILVER, 60 + k, plume(PLUMES, 14 + k), 5 + k, wide=8)
    for k in range(2): clump(f'm_gold{k}', 60, 50, 24, 24 + k * 2, 58, STRAW, 70 + k, ear, 5, wide=7)
    for k in range(3): clump(f'm_reed{k}', 58, 72, 15, 36 + k * 2, 26, RUSH, 80 + k, cattail, 2 + k, wide=9)
    for k, (a, z) in enumerate(BUDS): clump(f'm_bud{k}', 50, 40, 16, 15, 52, ROWS[1:8], 90 + k, bud(a, z), 7, wide=8)
    import longblue; longblue.pack(longblue.crop(h.kit.parts), 'HollowMeadow', 512)


if __name__ == '__main__' and 'plants' in sys.argv: plants()
elif __name__ == '__main__':
    C = _load('hollow_meadow.c', True); m = h.the_map(24); place = os.path.join(h.OUT, 'Ground_Hollow.png'); old = Image.open(place).convert('RGB'); assert old.size == (m.W, m.H)
    g = Ground('Hollow', round(h.WIDE), round(h.HIGH), 27); own = covered(m); im, touched = grow(old, m, own, g); new = dressed(im, touched, m, old)
    if 'look' in sys.argv: new.save(sys.argv[-1])
    else:
        new.save(place, optimize=True); (x, y, w, t) = map(float, h.re.search(r'Road = new\(' + ', '.join([h.num] * 4) + r'\)', h.CODE).groups()); (a, b) = h.at(x, y + t); box = (a, b, a + round(w * 24), b + round(t * 24)); place = os.path.join(h.OUT, 'Road_Hollow.png')
        under = old.copy(); under.paste(Image.open(place).convert('RGB'), box); dressed(im, touched, h.the_map(24, True), under).crop(box).save(place, optimize=True); print('grown')
