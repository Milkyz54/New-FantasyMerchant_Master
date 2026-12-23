"""Paints the whole ground of an outdoor zone as one picture, Assets/Resources/PixelArt/Ground_<zone>.png.

Paths and brooks are read out of the C# layout (HomeYardLayoutRules, ForestScenery, LakeShoreLife), so what is painted
and what the hero walks on can not drift apart. Run from this folder, all zones or one:  python3 grounds.py [home|forest|lake|city]
"""
import math, os, random, re, sys
from PIL import Image, ImageDraw
import kit
from kit import OUT

PPU = 24
SCRIPTS = os.path.normpath(os.path.join(OUT, '../../Scripts/Map'))
rgb = lambda s: tuple(int(s[i:i + 2], 16) for i in (0, 2, 4))
ramp = lambda s: [rgb(q) for q in s.split()]
GRASS = ramp('10261f 173622 20492a 2f6130 447a35 5f913b 7ca844 9cc154 bfd86c')
WOODS = ramp('0b1e1c 102b22 174029 225631 326c36 48843a 649c42 86b750 abd062')
MEADOW = ramp('0f262a 18382f 254c2d 356230 4a7932 638d36 82a23d a5b54a cccf6a')       # tussocks: blue in the roots, sunlit straw at the tips
GROVE = ramp('0a1c22 0f2a2a 173c2b 214f2d 306431 457835 608d3b 83a347 adba5e')
DIRT = ramp('3a2216 5a3820 7c5029 9c6a34 b98442 cf9c55 e2b76e f0cf8c')
COBBLE = ramp('2a211f 46382f 66543f 82704f 9a865f b09b70 c6b184 dcca9e')
SAND = ramp('6e4626 936236 b4804a ce9d60 e0b678 ecca90 f5dcaa fcecc6')
ROCK = ramp('0e0b12 1d151b 2f2226 453331 5d483f 786051 94796a b5998a')
WATER = ramp('00131f 011c2a 012737 013346 014154 035262 076a76 0f8a92 2cb9c4 6fe6ea c8fbf6')
BAYER = [[(v + .5) / 16 - .5 for v in r] for r in ([0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5])]


def paths(source, name='Paths'):
    """WorldPath definitions in a C# file: [(wide, [(x, y), ...]), ...]."""
    s = open(os.path.join(SCRIPTS, source)).read(); s = re.sub(r'-GateDistance', '-25', s); s = s.replace('GateDistance', '25')
    a = s.index(name + ' ='); body = s[a:s.index(';', a)]; out = []
    for wide, pts in re.findall(r'(?:new|WorldPath)\((true|false),((?:\s*new\([^()]*\),?)+)\)', body):
        num = lambda q: float(eval(q.replace('f', '')))
        out.append((wide == 'true', [(num(x), num(y)) for x, y in re.findall(r'new\(([^,()]+),([^,()]+)\)', pts)]))
    if not out: raise SystemExit(f'no paths found in {source}')
    return out


def curve(pts, step=.12):
    """The same Catmull-Rom line as WorldPath."""
    out = []
    for i in range(len(pts) - 1):
        a, b, c, d = pts[max(0, i - 1)], pts[i], pts[i + 1], pts[min(len(pts) - 1, i + 2)]; n = max(1, math.ceil(math.dist(b, c) / step))
        for k in range(n):
            t = k / n; out.append(tuple(.5 * (2 * b[q] + (c[q] - a[q]) * t + (2 * a[q] - 5 * b[q] + 4 * c[q] - d[q]) * t * t + (3 * b[q] - a[q] - 3 * c[q] + d[q]) * t ** 3) for q in (0, 1)))
    return out + [pts[-1]]


class Ground:
    def __init__(self, name, w, h, seed):
        self.name, self.W, self.H = name, w * PPU, h * PPU; random.seed(seed); self.halves = (self.W // 2, self.H // 2)
        self.big, self.mid, self.fine = self.noise(150, 1), self.noise(46, 2), self.noise(13, 3)
        self.hash = [random.random() for _ in range(8192)]

    def noise(self, size, seed):
        r = random.Random(seed * 97 + 5); w, h = self.W // size + 3, self.H // size + 3; im = Image.new('F', (w, h)); im.putdata([r.uniform(-1, 1) for _ in range(w * h)])
        return list(im.resize((self.W, self.H), Image.BICUBIC, box=(.5, .5, w - 1.5, h - 1.5)).getdata())

    def at(self, x, y): return (x * PPU + self.W / 2, self.H / 2 - y * PPU)

    def mask(self, draw):
        im = Image.new('L', self.halves); draw(ImageDraw.Draw(im), lambda x, y: tuple(q / 2 for q in self.at(x, y))); return self.distance(im)

    def distance(self, im):
        """Signed distance to the mask's edge in pixels, positive inside."""
        w, h = im.size; src = list(im.getdata()); res = []
        for inside in (True, False):
            f = [999.0 if (v > 0) == inside else 0.0 for v in src]
            for y in range(h):
                o = y * w
                for x in range(w):
                    v = f[o + x]
                    if v:
                        if x: v = min(v, f[o + x - 1] + 1)
                        if y:
                            v = min(v, f[o - w + x] + 1)
                            if x: v = min(v, f[o - w + x - 1] + 1.4)
                            if x < w - 1: v = min(v, f[o - w + x + 1] + 1.4)
                        f[o + x] = v
            for y in range(h - 1, -1, -1):
                o = y * w
                for x in range(w - 1, -1, -1):
                    v = f[o + x]
                    if v:
                        if x < w - 1: v = min(v, f[o + x + 1] + 1)
                        if y < h - 1:
                            v = min(v, f[o + w + x] + 1)
                            if x < w - 1: v = min(v, f[o + w + x + 1] + 1.4)
                            if x: v = min(v, f[o + w + x - 1] + 1.4)
                        f[o + x] = v
            res.append(f)
        out = Image.new('F', (w, h)); out.putdata([(a if a else -b) * 2 for a, b in zip(*res)]); return list(out.resize((self.W, self.H), Image.BILINEAR).getdata())

    def lines(self, ways, extra=0.0):
        def draw(d, at):
            for wide, pts in ways:
                r = ((1.05 if wide else .7) + extra) * PPU / 2
                for x, y in curve(pts): i, j = at(x, y); d.ellipse((i - r, j - r * .94, i + r, j + r * .94), fill=255)
        return self.mask(draw)

    # ---- materials: each returns a colour for pixel (i, j) with index k -------------------------------------------
    def grass(self, i, j, k, rows=GRASS, near=99.0):
        m = self.mid[k]; blade = self.hash[(i * 73 + ((j + i * 5 % 7) // 3) * 151) & 8191] - .5
        v = 4.5 + self.big[k] * 1.0 + m * .75 + blade * (.7 + 1.5 * max(0, m + .15)) + BAYER[j & 3][i & 3] * .5
        if near < 9: v += -1.6 if near < 2 else (.9 if blade > 0 else -.6)
        if self.hash[(i * 31 + j * 197) & 8191] > .9975: return pick_leaf(i, j)
        return rows[max(1, min(8, int(v)))]

    def dirt(self, i, j, k, s, rows=DIRT, up=0.0):
        g = self.hash[(i * 131 + j * 71) & 8191] - .5; streak = self.hash[((i // 3) * 57 + j * 211) & 8191] - .5
        v = 4.7 + self.mid[k] * .8 + self.fine[k] * .5 + g * .7 + streak * .9 + BAYER[j & 3][i & 3] * .4
        if s < 3: v = (1.6 if rows is DIRT else 3.2) + g
        elif s < 8: v -= 1.3 if up > 0 else .4
        return rows[max(0, min(7, int(v)))]

    def cobble(self, i, j, k, s, rows=COBBLE, up=0.0, rh=8, wrap=0):
        r = j // rh; off = int(self.hash[(r * 37) & 8191] * 40); q = i + off; run = q // 48; lx = q - run * 48; cuts = [0]; h = self.hash; n = 0
        if wrap: run %= wrap // 48
        while cuts[-1] < 48: cuts.append(cuts[-1] + rh + 1 + int(h[(r * 91 + run * 17 + len(cuts) * 7) & 8191] * rh * .8))
        if 48 - cuts[-2] < 5: cuts.pop(-2)
        while n + 1 < len(cuts) and lx >= cuts[n + 1]: n += 1
        a, z = cuts[n], min(48, cuts[n + 1]); x, y = lx - a, j - r * rh; tone = h[(r * 53 + run * 29 + n * 313) & 8191]
        if s < 7 and tone < (7 - s) / 9: return None                                   # stones missing along the ragged edge
        if x == 0 or y == rh - 1 or (z - a - x == 1 and y == 0): return rows[1 if self.fine[k] < .2 else 0]
        v = 4.1 + (tone - .5) * 2.4 + self.mid[k] * .8 + (h[(i * 131 + j * 71) & 8191] - .5) * .9
        if y == 0 or x == 1: v += 1.0
        if y == rh - 2 or x == z - a - 1: v -= 1.2
        if up > 0 and s < 10: v -= 1.2
        return rows[max(1, min(7, int(v)))]

    def rock(self, i, j, k, t, high):
        """A bank seen from the front: t pixels below its rim, high pixels tall."""
        h = self.hash; lean = i + int(self.fine[k] * 3); col = lean // 5; w = h[(col * 71) & 8191]; edge = lean % 5
        v = 5.2 - 3.6 * t / high + (w - .5) * 2.4 + (h[(i * 17 + (j // 4) * 91) & 8191] - .5) * 1.3
        if edge == 0: v -= 2.2
        if edge == 1: v += .7
        if (t + int(w * 23)) % (11 + int(w * 6)) == 0: v -= 1.6
        return ROCK[max(0, min(7, int(v)))]

    def water(self, i, j, k, d, shallow=30.0, top=99.0):
        """d pixels from the bank; top pixels below a rock face, whose reflection darkens the water."""
        h = self.hash; m, f = self.mid[k], self.fine[k]
        v = 5.3 - 2.0 * min(1, d / shallow) - min(1.1, d / 260) + self.big[k] * .55 + BAYER[j & 3][i & 3] * .7
        if top < 30: v -= 1.5 * (1 - top / 30) + (.8 if f > 0 else 0)
        if d < 34:                                                                    # bright broken rings along the bank
            q = math.sin(d * .62 + m * 5 + f * 1.6); far = d / 34
            if q > .55 + far * .42 and h[(i // 2 * 41 + j * 113) & 8191] > .30 + far * .45: v += 3.2 - 1.7 * far
            if d < 3: v += 1.9 if h[(i // 2 * 41 + j * 113) & 8191] > .35 else .4
        else:
            q = math.sin(j * .33 + f * 2.2 + m * 3)
            if q > .93 and h[(i // 5 * 41 + j * 113) & 8191] > .80: v += 1.4
        if h[(i * 89 + j * 57) & 8191] > .9982: v += 3.5
        return WATER[max(0, min(10, int(v)))]

    # ---- a lawn with depth: hundreds of overlapping tussocks, each a fan of blades over its own dark roots ----------
    def lawn(self, im, open_, rows, wrap=False, dense=1.0):
        """open_ is a byte for each pixel: 1 grass, 2 other dry ground that blades may hang over, 0 neither."""
        px = im.load(); W, H = self.W, self.H; dice = random.Random(W + H); stamps = [tussock(dice) for _ in range(40)]; straw = [mixed(q, (206, 178, 84), .34) for q in rows]; j = 0; line = 0
        while j < H + (0 if wrap else 6):
            i = (line % 2) * 7 - 4; line += 1
            while i < W + (0 if wrap else 6):
                x, y = i + dice.randint(-3, 3), j + dice.randint(-2, 2); i += dice.choice((11, 12, 13, 14, 15)); u, v = (x % W, y % H) if wrap else (max(0, min(W - 1, x)), max(0, min(H - 1, y))); k = v * W + u
                if open_[k] != 1 or dice.random() > dense: continue
                tone = self.big[k] * .6 + self.mid[k] * .75 - .1 + dice.uniform(-.45, .45); dry = self.fine[k] + self.mid[k] * .6 > .62; hue = straw if dry else rows
                for a, e, lv in stamps[dice.randrange(40)]:
                    X, Y = x + a, y + e
                    if wrap: X %= W; Y %= H
                    elif not (0 <= X < W and 0 <= Y < H): continue
                    o = open_[Y * W + X]
                    if o == 1 or o == 2 and e < -1: px[X, Y] = (hue if lv > 4.4 else rows)[max(0, min(8, int(lv + tone + .5)))]
            j += 7

    # ---- things laid on the finished ground ---------------------------------------------------------------------
    def tufts(self, im, many, ok, rows):
        d = ImageDraw.Draw(im)
        for _ in range(many):
            i, j = random.randrange(6, self.W - 6), random.randrange(12, self.H - 4); k = j * self.W + i
            if not ok(k): continue
            n = random.randint(3, 7)
            for q in range(n): x = i + (q - n // 2) * 2 + random.randint(-1, 1); d.line((x, j, x + random.randint(-2, 2), j - random.randint(3, 8)), fill=rows[random.choice((3, 4, 6, 7, 7, 8))])
            d.line((i - n, j + 1, i + n, j + 1), fill=rows[2])

    def blossoms(self, im, many, ok):
        d = ImageDraw.Draw(im)
        for _ in range(many):
            i, j = random.randrange(12, self.W - 12), random.randrange(12, self.H - 8)
            if not ok(j * self.W + i): continue
            a, z = random.choice((('ff8a3a', 'ffc65a'), ('e2503c', 'ff8f6a'), ('ffd64f', 'fff2a0'), ('f2f0e6', 'ffffff'), ('8fa8f2', 'd2dcff'), ('d97ac0', 'ffc0e8'), ('37c2c0', '9af0e4')))
            for _ in range(random.randint(3, 8)):
                x, y = i + random.randint(-9, 9), j + random.randint(-5, 5); d.line((x, y, x, y + 3), fill=GRASS[2]); d.rectangle((x - 1, y - 1, x + 1, y), fill='#' + a); d.point((x, y - 1), fill='#' + z); d.point((x - 1, y - 2), fill='#' + a)

    def daisies(self, im, many, ok):
        """Specks of white, yellow and pink among the blades."""
        px = im.load()
        for _ in range(many):
            i, j = random.randrange(4, self.W - 4), random.randrange(4, self.H - 4)
            if not ok(j * self.W + i): continue
            a, z = random.choice((('fffaf0', 'f6d870'), ('fffaf0', 'f6d870'), ('f8dc74', 'fff6c0'), ('f0b4cc', 'fff0f4'))); a, z = rgb(a), rgb(z)
            if random.random() < .35:
                for u, v in ((0, -1), (-1, 0), (1, 0), (0, 1)): px[i + u, j + v] = a
                px[i, j] = z
            else: px[i, j] = a; px[i, j + 1] = MEADOW[2]

    def pebbles(self, im, many, ok):
        d = ImageDraw.Draw(im)
        for _ in range(many):
            i, j = random.randrange(8, self.W - 8), random.randrange(8, self.H - 8)
            if not ok(j * self.W + i): continue
            w = random.randint(1, 3); d.ellipse((i - w, j - 1, i + w, j + 2), fill='#2a211f'); d.ellipse((i - w, j - 2, i + w, j + 1), fill='#94796a'); d.line((i - w + 1, j - 2, i, j - 2), fill='#dcca9e')

    def save(self, im, fade=0):
        if fade:                                                                      # the border melts into the plain tile beyond
            px = im.convert('RGBA'); a = Image.new('L', im.size, 255); q = a.load()
            for j in range(self.H):
                for i in range(self.W):
                    e = min(i, j, self.W - 1 - i, self.H - 1 - j)
                    if e < fade and e / fade < self.hash[(i * 31 + j * 197) & 8191]: q[i, j] = 0
            px.putalpha(a); im = px
        im.save(os.path.join(OUT, f'Ground_{self.name}.png'), optimize=True); print(self.name, im.size)


def tile(name, kind, rows, size=192, seed=5, rh=8, tussocks=False):
    """A repeating square of the same ground, for places without a painting of their own."""
    g = Ground.__new__(Ground); random.seed(seed); g.W = g.H = size; g.hash = [random.random() for _ in range(8192)]
    def noise(cells, s):
        r = random.Random(s * 97 + seed); v = [[r.uniform(-1, 1) for _ in range(cells)] for _ in range(cells)]; im = Image.new('F', (cells + 4, cells + 4)); im.putdata([v[(y - 2) % cells][(x - 2) % cells] for y in range(cells + 4) for x in range(cells + 4)])
        return list(im.resize((size, size), Image.BICUBIC, box=(2, 2, cells + 2, cells + 2)).getdata())
    g.big, g.mid, g.fine = [q * .4 for q in noise(2, 1)], noise(5, 2), noise(size // 12, 3); im = Image.new('RGB', (size, size)); out = []
    for j in range(size):
        for i in range(size):
            k = j * size + i; out.append(g.grass(i, j, k, rows) if kind == 'grass' else g.dirt(i, j, k, 99, rows) if kind == 'dirt' else g.cobble(i, j, k, 99, rows, rh=rh, wrap=size))
    im.putdata(out)
    if tussocks: g.lawn(im, bytes([1]) * (size * size), rows, wrap=True)
    kit.begin(size, size); kit.im.paste(im, (0, 0)); kit.keep(name, 0, 0, tile=True)


def mixed(a, z, t): return tuple(round(p + (q - p) * t) for p, q in zip(a, z))


def tussock(dice):
    """One clump as (across, down, brightness) from its root: shadow first, then the blades from the back to the front."""
    out = {}; w = dice.randint(6, 9); tall = dice.uniform(7, 10.5)
    for a in range(-w, w + 1):
        for e in range(-3, 3):
            if (a / w) ** 2 + ((e + .5) / 3) ** 2 < dice.uniform(.5, 1.1): out[a, e] = 1.5 + dice.random() * 1.1 + (-e) * .3
    blades = [(-78 + 156 * (n + dice.random()) / 15) for n in range(15)]; dice.shuffle(blades)
    for turn in blades:
        r = math.radians(turn); long = tall * (1 - .30 * abs(turn) / 78) * dice.uniform(.72, 1.1); x0 = turn * .035 + dice.uniform(-1.2, 1.2); y0 = dice.uniform(-1.5, 1); lit = dice.uniform(-.5, .6) - turn / 78 * .55; n = int(long * 1.5)
        for s in range(n + 1):
            t = s / max(1, n); a = round(x0 + math.sin(r) * long * t); e = round(y0 - math.cos(r) * long * t * .92 + abs(math.sin(r)) * 3.4 * t * t); out[a, e] = 2.5 + 3.5 * t ** .8 + lit
            if t < .5 and dice.random() < .5: out.setdefault((a + 1, e), 2.2 + t)
    return [(a, e, v) for (a, e), v in out.items()]


def pick_leaf(i, j): return ((214, 128, 48), (232, 178, 72), (150, 190, 80), (240, 236, 220))[(i * 7 + j * 3) & 3]


def paint(g, water=None, high=0, ways=None, kind='dirt', lanes=None, field=None, rows=GRASS, sand=None, south_lip=True, shallow=30.0, plaza=None):
    """Puts the materials together. water, ways, lanes and field are signed distances; sand is a function of the pixel index."""
    W, H = g.W, g.H; im = Image.new('RGB', (W, H)); g.open = bytearray(W * H); out = [None] * (W * H); drop = [0] * W; land = [True] * W; f, m = g.fine, g.mid
    for j in range(H):
        o = j * W
        for i in range(W):
            k = o + i; wet = water[k] + f[k] * 2.2 if water else -99
            if wet > 0:
                drop[i] = 1 if land[i] and j else drop[i] + 1 if drop[i] else 0; land[i] = False; t = drop[i]; face = high * (1 + .16 * m[k]) if t else 0
                if t and t <= face:
                    out[k] = rows[6 + (i * 7 + t) % 3 % 2] if t <= 2 + (g.hash[(i * 13) & 8191] * 4) and south_lip else g.rock(i, j, k, t, face)
                else: out[k] = g.water(i, j, k, min(wet, t - face) if t and face else wet, shallow, t - face if t and face else 99)
                continue
            land[i] = True; drop[i] = 0; best = None; near = 99.0
            for s, how in ((ways, kind), (lanes, 'dirt')):
                if s is None: continue
                e = s[k] + f[k] * 3.0 + m[k] * 1.5
                if e > 0:
                    up = e - (s[k - W * 5] + f[k] * 3.0 + m[k] * 1.5) if j > 5 else 0
                    c = g.cobble(i, j, k, e, up=up) if how == 'cobble' else g.dirt(i, j, k, e, SAND if how == 'sand' else DIRT, up)
                    if c is not None: best = c; break
                    near = min(near, 4)
                else: near = min(near, -e)
            if best is None and plaza is not None:
                e = plaza[k] + f[k] * 2.0
                if e > 0: best = g.cobble(i, j, k, e, FLAG, rh=12)
                near = min(near, abs(e))
            if best is None and field is not None:
                e = field[k] + f[k] * 3.0
                if e > 0: best = g.dirt(i, j, k, e, DIRT, 0) if (j // 2) % 7 else DIRT[2]
                else: near = min(near, -e)
            if best is None and sand is not None:
                q = sand(i, j, k, -wet if water else 99)
                if isinstance(q, float): near = min(near, q)
                else: best = q
            if best is None:
                if water and -wet < 6: near = min(near, max(2.1, -wet))
                best = g.grass(i, j, k, rows, near); g.open[k] = 1
            else: g.open[k] = 2
            out[k] = best
    im.putdata(out); return im


def home():
    g = Ground('Main', 96, 60, 11); every = paths('HomeYardLayoutRules.cs'); src = open(os.path.join(SCRIPTS, 'HomeYardLayoutRules.cs')).read()
    num = lambda name: [float(q) for q in re.findall(r'-?[\d.]+(?=f)', src[src.index(name + ' ='):src.index(';', src.index(name + ' ='))])]
    px, py = num('PondFoot'); pw, ph = num('PondSize'); x0, y0, x1, y1 = num('PlotClearing')
    pond = g.mask(lambda d, at: d.ellipse((*at(px - pw / 2 - .1, py + ph + .35), *at(px + pw / 2 + .1, py - .1)), fill=255))
    field = g.mask(lambda d, at: d.rounded_rectangle((*at(x0, y1), *at(x1, y0)), 7, fill=255))
    ways, lanes = g.lines([w for w in every if w[0]]), g.lines([w for w in every if not w[0]])
    im = paint(g, water=pond, high=11, ways=ways, kind='cobble', lanes=lanes, field=field, shallow=16, rows=MEADOW); g.lawn(im, g.open, MEADOW)
    free = lambda gap: lambda k: ways[k] < -gap and lanes[k] < -gap and pond[k] < -gap and field[k] < -gap
    g.tufts(im, 900, free(7), MEADOW); g.blossoms(im, 700, free(14)); g.daisies(im, 2600, free(6)); g.pebbles(im, 260, lambda k: free(6)(k) or lanes[k] > 6); g.save(im, 40)


def forest():
    g = Ground('Forest', 104, 44, 23); every = paths('ForestScenery.cs'); brook = paths('ForestScenery.cs', 'Brook'); src = open(os.path.join(SCRIPTS, 'ForestZoneExpandedLayoutRules.cs')).read()
    num = lambda name: [float(q) for q in re.findall(r'-?[\d.]+(?=f)', src[src.index(name + ' ='):src.index(';', src.index(name + ' ='))])]
    x, y, _ = num('WaterZoneLocalPosition'); w, h, _ = num('WaterZoneScale')
    def wet(d, at):
        a, e = at(x - w / 2 - 2, y + h / 2 + 1.0), at(x + w / 2 + 2, y - h / 2 - .25); d.rounded_rectangle((*a, *e), (e[1] - a[1]) * .48, fill=255)
        for px, py in curve(brook[0][1]): i, j = at(px, py); r = .8 * PPU / 2; d.ellipse((i - r, j - r, i + r, j + r), fill=255)
    pool = g.mask(wet); ways = g.lines(every)
    im = paint(g, water=pool, high=17, ways=ways, rows=GROVE, shallow=34); g.lawn(im, g.open, GROVE)
    free = lambda gap: lambda k: ways[k] < -gap and pool[k] < -gap
    g.tufts(im, 1300, free(6), GROVE); g.blossoms(im, 760, free(12)); g.daisies(im, 1900, free(6)); g.pebbles(im, 420, lambda k: free(6)(k) or ways[k] > 6)
    lay(g, im, x, y); g.save(im)


def lay(g, im, x, y):
    """Lily pads, lotus and carp on the kappa's pool."""
    kit.begin(g.W, g.H); from wilds import lilypad
    for a, e, r, fl in ((-7.6, 1.0, 10, 'ff9db0'), (-7, .1, 8, None), (-8, -.7, 9, 'ffffff'), (-6, -1.5, 10, 'f07ab0'), (-5.1, -2, 8, None), (7, 1.2, 9, 'ffffff'), (7.7, .2, 10, 'ff9db0'), (6.6, -.6, 8, None), (5.6, -1.4, 10, 'f07ab0'), (4.6, -1.9, 8, None), (-3, -2, 8, None)):
        i, j = g.at(x + a, y + e); lilypad(i, j, r, fl)
    for a, e, s, co in ((-4.4, .4, 1, 'f0762f'), (-3.2, -.6, -1, 'f7ead8'), (3.8, .5, -1, 'e0502f'), (2.6, -1, 1, 'f0762f'), (-.4, -.3, 1, 'f7ead8')):
        i, j = g.at(x + a, y + e); o, b = kit.o, kit.b; o(i, j + 3, 7, 3, '00131f'); o(i, j, 7, 3, kit.dark(co, .3)); o(i, j - 1, 6, 2, co); kit.poly([(i - 7 * s, j), (i - 12 * s, j - 4), (i - 12 * s, j + 4)], kit.light(co, .2)); b(i + s, j - 2, 3, 2, 'ffffff')
    im.paste(kit.im, (0, 0), kit.im)


def lake():
    g = Ground('Lake', 100, 44, 37); every = paths('LakeShoreLife.cs'); WEST, NORTH = 7.0, -1.0
    def wet(d, at):
        pts = [(60, NORTH + .1)] + [(q, NORTH + .22 * math.sin(q * .55 + 1) + .13 * math.sin(q * 1.35)) for q in range(56, 9, -1)]
        pts += [(WEST + 2 - 2 * math.sin(t * .157), NORTH - 2 + 2 * math.cos(t * .157)) for t in range(0, 11)] + [(WEST + .2 * math.sin(q * .8), -q) for q in range(4, 13)]
        pts += [(6, -13.2), (2, -14.2), (-5, -15), (-14, -16), (-26, -17.4), (-38, -19.2), (-52, -22), (-52, -30), (60, -30)]; d.polygon([at(*p) for p in pts], fill=255)
    sea = g.mask(wet)
    def jungle(d, at):
        wob = lambda x: .55 * math.sin(x * .42) + .35 * math.sin(x * .97 + 2) + .15 * math.sin(x * 2.3)
        d.polygon([at(-60, 30)] + [at(x, 7.7 + wob(x)) for x in range(-60, 61)] + [at(60, 30)], fill=255)
        d.polygon([at(-60, 30)] + [at(-35 + .7 * math.sin(y * .6 + 1), y) for y in range(20, -24, -1)] + [at(-60, -30)], fill=255)
        d.polygon([at(-60, -9.4)] + [at(x, -9.5 + wob(x) * .7) for x in range(-60, 2)] + [at(3.4, -10.4), at(3.6, -11.6), at(2, -12.8)] + [at(x, -13.2 - .06 * (2 - x) + .3 * math.sin(x)) for x in range(1, -60, -1)], fill=255)
    green = g.mask(jungle); ways = g.lines(every)
    def sand(i, j, k, dry):
        e = green[k] + g.fine[k] * 5 + g.mid[k] * 4
        if e > 0: return float(e)
        h = g.hash; v = 4.6 + g.mid[k] * .9 + g.big[k] * .5 + (h[(i * 131 + j * 71) & 8191] - .5) * .7 + BAYER[j & 3][i & 3] * .6
        if math.sin(j * .42 + g.mid[k] * 4 + i * .02) > .86 and h[((i // 4) * 57 + j * 211) & 8191] > .35: v -= .9
        if e > -4: v = 2.2
        if dry < 40: v -= 2.4 * (1 - dry / 40) + (.6 if dry < 12 else 0)
        return SAND[max(1, min(7, int(v)))]
    im = paint(g, water=sea, high=0, ways=ways, kind='sand', sand=sand, shallow=70, rows=MEADOW); g.lawn(im, g.open, MEADOW)
    grassy = lambda k: green[k] > 4 and ways[k] < -7 and sea[k] < -8
    g.tufts(im, 700, grassy, MEADOW); g.blossoms(im, 540, grassy); g.daisies(im, 1500, grassy); g.pebbles(im, 320, lambda k: green[k] < -8 and sea[k] < -14 and ways[k] < -4); g.save(im)


FLAG = ramp('1c191f 332d35 4e4650 696069 857b7e 9f9591 b8aea4 d2c9b8')


def city():
    """The market: cobbled streets in front of the shops, a paved avenue, and a flagstone square for the building lots."""
    g = Ground('City', 80, 40, 51); src = open(os.path.join(SCRIPTS, 'CityIndoorCommercialZoneLayoutRules.cs')).read(); walk = open(os.path.join(SCRIPTS, '../Ambient/CityIndoorSidewalkPathLayoutRules.cs')).read()
    one = lambda s, name: float(re.search(name + r' = (-?[\d.]+)f', s).group(1)); vec = lambda name: [float(q) for q in re.findall(r'-?[\d.]+(?=f)', re.search(name + r' = new Vector3\(([^)]*)\)', src).group(1))]
    zx, zy, _ = vec('ZoneCenter'); lx, ly, _ = vec('ShopLaneLocalOffset'); lw, lh, _ = vec('ShopLaneScale'); px, py, _ = vec('BuildingPadLocalOffset'); pw, ph, _ = vec('BuildingPadScale'); _, th, _ = vec('ZoneScale')
    first, pitch, below, wide = one(src, 'FirstShopFrontY'), one(src, 'ShopRowPitch'), one(walk, 'StreetBelowShopFront'), one(walk, 'PavementWidth'); left, right = zx + lx - lw / 2, zx + lx + lw / 2
    box = lambda d, at, x0, y0, x1, y1: d.rounded_rectangle((*at(x0, y1), *at(x1, y0)), 5, fill=255)
    def roads(d, at):
        for row in range(3): y = first - row * pitch - below; box(d, at, left - 4.5, y - wide / 2, right + 1, y + wide / 2)
        box(d, at, right - 2.2, zy - th / 2 - 5, right + 1.6, zy + th / 2 + 5)
    streets = g.mask(roads); pad = g.mask(lambda d, at: box(d, at, zx + px - pw / 2 - .6, zy + py - ph / 2 - .5, zx + px + pw / 2 + 1, zy + py + ph / 2 + .5))
    im = paint(g, ways=streets, kind='cobble', field=None, plaza=pad)
    free = lambda gap: lambda k: streets[k] < -gap and pad[k] < -gap
    g.tufts(im, 1900, free(7), GRASS); g.blossoms(im, 330, free(12)); g.pebbles(im, 90, free(6)); g.save(im)


if __name__ == '__main__':
    for name in sys.argv[1:] or ('home', 'forest', 'lake', 'city'): dict(home=home, forest=forest, lake=lake, city=city)[name]()
