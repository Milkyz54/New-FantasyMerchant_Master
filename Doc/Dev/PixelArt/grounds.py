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
MOSSY = ramp('1c211c 2e3a2c 44513a 5c6a4a 77805c 929674 aeac8c c8c4a4')
SHELL = ramp('3a2c26 5e4a3a 87705a a68e72 c0aa8a d2be9e e4d4b8 f4e8d0')
SAND = ramp('6e4626 936236 b4804a ce9d60 e0b678 ecca90 f5dcaa fcecc6')
ROCK = ramp('0e0b12 1d151b 2f2226 453331 5d483f 786051 94796a b5998a')
WATER = ramp('00131f 011c2a 012737 013346 014154 035262 076a76 0f8a92 2cb9c4 6fe6ea c8fbf6')
BAYER = [[(v + .5) / 16 - .5 for v in r] for r in ([0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5])]


def paths(source, name='Paths'):
    """WorldPath definitions in a C# file: [(wide, [(x, y), ...]), ...]."""
    s = open(os.path.join(SCRIPTS, source)).read()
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
    def __init__(self, name, w, h, seed, cx=0, cy=0):
        self.cx, self.cy = cx, cy; self.name, self.W, self.H = name, w * PPU, h * PPU; random.seed(seed); self.halves = (self.W // 2, self.H // 2)
        self.big, self.mid, self.fine = self.noise(150, 1), self.noise(46, 2), self.noise(13, 3)
        self.hash = [random.random() for _ in range(8192)]
        self.upright = bytearray(self.W * self.H)

    def noise(self, size, seed):
        r = random.Random(seed * 97 + 5); w, h = self.W // size + 3, self.H // size + 3; im = Image.new('F', (w, h)); im.putdata([r.uniform(-1, 1) for _ in range(w * h)])
        return list(im.resize((self.W, self.H), Image.BICUBIC, box=(.5, .5, w - 1.5, h - 1.5)).getdata())

    def at(self, x, y): return ((x - self.cx) * PPU + self.W / 2, self.H / 2 - (y - self.cy) * PPU)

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
        """Alpha 250 instead of 255 marks what stands upright: snow slides off it (see WorldWeather.shader)."""
        if fade:                                                                      # the border melts into the plain tile beyond
            px = im.convert('RGBA'); a = Image.frombytes('L', im.size, bytes(self.upright)).point(lambda v: 250 if v else 255); q = a.load()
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


def paint(g, water=None, high=0, ways=None, kind='dirt', lanes=None, field=None, rows=GRASS, sand=None, south_lip=True, shallow=30.0, plaza=None, square=None, low='dirt', stones=COBBLE, over=None):
    """Puts the materials together. water, ways, lanes and field are signed distances; sand is a function of the pixel index.
    Where over is above zero a lane lies over the paved ways, which then begin at its edge."""
    W, H = g.W, g.H; im = Image.new('RGB', (W, H)); g.open = bytearray(W * H); out = [None] * (W * H); drop = [0] * W; land = [True] * W; f, m = g.fine, g.mid
    for j in range(H):
        o = j * W
        for i in range(W):
            k = o + i; wet = water[k] + f[k] * 2.2 if water else -99
            if wet > 0:
                drop[i] = 1 if land[i] and j else drop[i] + 1 if drop[i] else 0; land[i] = False; t = drop[i]; face = (high(j) if callable(high) else high) * (1 + .16 * m[k]) if t else 0
                if t and t <= face:
                    out[k] = rows[6 + (i * 7 + t) % 3 % 2] if t <= 2 + (g.hash[(i * 13) & 8191] * 4) and south_lip else g.rock(i, j, k, t, face)
                else: out[k] = g.water(i, j, k, min(wet, t - face) if t and face else wet, shallow, t - face if t and face else 99)
                continue
            land[i] = True; drop[i] = 0; best = None; near = 99.0
            for s, how in ((lanes, low), (ways, kind)) if over is not None and over[k] + f[k] * 3.0 + m[k] * 1.5 > 0 else ((ways, kind), (lanes, low)):
                if s is None: continue
                e = s[k] + f[k] * 3.0 + m[k] * 1.5
                if e > 0:
                    up = e - (s[k - W * 5] + f[k] * 3.0 + m[k] * 1.5) if j > 5 else 0
                    c = g.cobble(i, j, k, e, stones, up) if how == 'cobble' else g.dirt(i, j, k, e, SAND if how == 'sand' else DIRT, up)
                    if c is not None: best = c; break
                    near = min(near, 4)
                else: near = min(near, -e)
            if best is None and plaza is not None:
                e = plaza[k] + f[k] * 2.0
                if e > 0: best = square(i, j, k, e) if square else g.cobble(i, j, k, e, FLAG, rh=12)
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
    yard, hill = read('HomeYardLayoutRules.cs'), read('HomeHillLayoutRules.cs'); (zx, zy), (zw, zh) = nums(part(hill, 'ZoneCenter')), nums(part(hill, 'ZoneScale')); every = paths('HomeYardLayoutRules.cs')
    g = Ground('Main', round(zw) + 8, round(zh) + 9, 11, zx, zy); land = Terraces(g, 'HomeHillLayoutRules.cs'); boxes = lambda src, name: (lambda q: [q[i:i + 4] for i in range(0, len(q), 4)])(nums(part(src, name)))
    px, py = nums(part(yard, 'PondFoot')); pw, ph = nums(part(yard, 'PondSize')); mx, my = nums(part(hill, 'PondMiddle')); mw, mh = nums(part(hill, 'PondSize')); fields = boxes(yard, 'PlotClearings') + boxes(hill, 'Fields')
    def wet(d, at): d.ellipse((*at(px - pw / 2 - .1, py + ph + .35), *at(px + pw / 2 + .1, py - .1)), fill=255); blob(d, at, mx, my, mw, mh)
    pond = g.mask(wet); field = g.mask(lambda d, at: [d.rounded_rectangle((*at(x0, y1), *at(x1, y0)), 7, fill=255) for x0, y0, x1, y1 in fields])
    def roads(d, at):
        land.roads(d, at)
        for wide, pts in every:
            if wide: [d.ellipse((i - 12.6, j - 11.8, i + 12.6, j + 11.8), fill=255) for i, j in (at(*p) for p in curve(pts))]
    ways, lanes = g.mask(roads), g.lines([w for w in every if not w[0]])
    im = paint(g, water=pond, high=11, ways=ways, kind='cobble', lanes=lanes, field=field, shallow=20, rows=MEADOW); land.build(g, im, MEADOW)
    free = lambda gap: lambda k: ways[k] < -gap and lanes[k] < -gap and pond[k] < -gap and field[k] < -gap and land.free(g, k, gap)
    g.tufts(im, 1700, free(7), MEADOW); g.blossoms(im, 1250, free(14)); g.daisies(im, 4600, free(6)); g.pebbles(im, 420, lambda k: free(6)(k) or lanes[k] > 6)
    pads(g, im, [(mx + a, my + e, r, fl) for a, e, r, fl in ((-5.6, .9, 9, 'ff9db0'), (-4.9, .1, 7, None), (-5.4, -.9, 8, 'ffffff'), (5.2, -.8, 9, 'f07ab0'), (4.4, -1.5, 7, None), (5.9, .1, 7, None), (2.9, -1.9, 8, 'ffffff'))]); g.save(im, 40)


def blob(d, at, x, y, w, h):
    """A pond with a wandering bank, a little inside and outside of its oval."""
    d.polygon([at(x + math.cos(t) * w / 2 * k, y + math.sin(t) * h / 2 * k) for t, k in ((q * math.tau / 90, 1 + .055 * math.sin(3 * q * math.tau / 90 + x) + .04 * math.sin(5 * q * math.tau / 90 + y)) for q in range(90))], fill=255)


def pads(g, im, leaves):
    """Lily pads with their flowers: (x, y, radius, flower colour or None)."""
    kit.begin(g.W, g.H); from wilds import lilypad
    for x, y, r, fl in leaves: lilypad(*g.at(x, y), r, fl)
    im.paste(kit.im, (0, 0), kit.im)


def forest():
    hill = read('ForestHillLayoutRules.cs'); (zx, zy), (zw, zh) = nums(part(hill, 'ZoneCenter')), nums(part(hill, 'ZoneScale')); g = Ground('Forest', round(zw) + 8, round(zh) + 9, 23, zx, zy); land = Terraces(g, 'ForestHillLayoutRules.cs')
    trails = paths('ForestScenery.cs'); streams = paths('ForestScenery.cs', 'Brook') + paths('ForestHillLayoutRules.cs', 'Streams'); src = read('ForestZoneExpandedLayoutRules.cs'); x, y, _ = nums(part(src, 'WaterZoneLocalPosition')); w, h, _ = nums(part(src, 'WaterZoneScale'))
    (tx, ty), (tw, th), (lx, ly), (lw, lh) = (nums(part(hill, n)) for n in ('TarnMiddle', 'TarnSize', 'LakeMiddle', 'LakeSize'))
    def wet(d, at):
        a, e = at(x - w / 2 - 2, y + h / 2 + 1.0), at(x + w / 2 + 2, y - h / 2 - .25); d.rounded_rectangle((*a, *e), (e[1] - a[1]) * .48, fill=255); blob(d, at, tx, ty, tw, th); blob(d, at, lx, ly, lw, lh)
        d.rectangle((*at(-3.2, ty), *at(3.2, 14.6)), fill=255)                         # the lip of the great falls, behind the cliff
        for _, pts in streams:
            for px, py in curve(pts): i, j = at(px, py); r = .8 * PPU / 2; d.ellipse((i - r, j - r, i + r, j + r), fill=255)
    pool, lanes, ways = g.mask(wet), g.lines(trails), g.mask(land.roads)
    im = paint(g, water=pool, high=17, ways=ways, kind='cobble', stones=MOSSY, lanes=lanes, rows=GROVE, shallow=34, over=g.lines([w for w in trails if w[0]])); land.build(g, im, GROVE)
    free = lambda gap: lambda k: ways[k] < -gap and lanes[k] < -gap and pool[k] < -gap and land.free(g, k, gap)
    g.tufts(im, 2700, free(6), GROVE); g.blossoms(im, 1500, free(12)); g.daisies(im, 4000, free(6)); g.pebbles(im, 860, lambda k: free(6)(k) or lanes[k] > 6)
    lay(g, im, x, y); pads(g, im, [(lx + a, ly + e, r, fl) for a, e, r, fl in ((-7.6, .8, 10, 'ff9db0'), (-6.8, 0, 8, None), (-7.4, -.9, 9, 'ffffff'), (-5.8, -1.6, 8, None), (7.2, -.9, 10, 'f07ab0'), (6.4, -1.7, 8, None), (7.9, .2, 8, 'ffffff'), (2.2, -2.1, 9, 'ff9db0'), (3.1, -1.6, 7, None))] + [(tx + a, ty + e, r, fl) for a, e, r, fl in ((-4.9, .7, 9, 'ffffff'), (-4.3, 0, 7, None), (5, .5, 9, 'ff9db0'), (4.4, -.4, 7, None))]); g.save(im, 40)


def lay(g, im, x, y):
    """Lily pads, lotus and carp on the kappa's pool."""
    kit.begin(g.W, g.H); from wilds import lilypad
    for a, e, r, fl in ((-7.6, 1.0, 10, 'ff9db0'), (-7, .1, 8, None), (-8, -.7, 9, 'ffffff'), (-6, -1.5, 10, 'f07ab0'), (-5.1, -2, 8, None), (7, 1.2, 9, 'ffffff'), (7.7, .2, 10, 'ff9db0'), (6.6, -.6, 8, None), (5.6, -1.4, 10, 'f07ab0'), (4.6, -1.9, 8, None), (-3, -2, 8, None)):
        i, j = g.at(x + a, y + e); lilypad(i, j, r, fl)
    for a, e, s, co in ((-4.4, .4, 1, 'f0762f'), (-3.2, -.6, -1, 'f7ead8'), (3.8, .5, -1, 'e0502f'), (2.6, -1, 1, 'f0762f'), (-.4, -.3, 1, 'f7ead8')):
        i, j = g.at(x + a, y + e); o, b = kit.o, kit.b; o(i, j + 3, 7, 3, '00131f'); o(i, j, 7, 3, kit.dark(co, .3)); o(i, j - 1, 6, 2, co); kit.poly([(i - 7 * s, j), (i - 12 * s, j - 4), (i - 12 * s, j + 4)], kit.light(co, .2)); b(i + s, j - 2, 3, 2, 'ffffff')
    im.paste(kit.im, (0, 0), kit.im)


def lake():
    hill = read('LakeHillLayoutRules.cs'); (zx, zy), (zw, zh) = nums(part(hill, 'ZoneCenter')), nums(part(hill, 'ZoneScale')); g = Ground('Lake', round(zw) + 30, round(zh) + 17, 37, zx, zy); land = Terraces(g, 'LakeHillLayoutRules.cs')
    every = paths('LakeShoreLife.cs'); streams = paths('LakeHillLayoutRules.cs', 'Streams'); q = nums(part(hill, 'Pools')); pools = [q[i:i + 4] for i in range(0, len(q), 4)]; coast = curve(paths('LakeHillLayoutRules.cs', 'Coast')[0][1]); WEST, NORTH = 7.0, -1.0
    def wet(d, at):
        pts = [(80, NORTH + .1)] + [(q, NORTH + .22 * math.sin(q * .55 + 1) + .13 * math.sin(q * 1.35)) for q in range(76, 9, -1)]
        pts += [(WEST + 2 - 2 * math.sin(t * .157), NORTH - 2 + 2 * math.cos(t * .157)) for t in range(0, 11)] + [(WEST + .2 * math.sin(q * .8), -q) for q in range(4, 11)]
        pts += [(x + .16 * math.sin(y * 1.3), y + .3 * math.sin(x * .5) + .16 * math.sin(x * 1.2)) for x, y in coast] + [(-80, -50), (80, -50)]; d.polygon([at(*p) for p in pts], fill=255)
    def fresh(d, at):
        for p in pools: blob(d, at, *p)
        for _, pts in streams:
            for px, py in curve(pts): i, j = at(px, py); r = .8 * PPU / 2; d.ellipse((i - r, j - r, i + r, j + r), fill=255)
    sea, pool = g.mask(wet), g.mask(fresh); split = g.at(0, 8)[1]
    def jungle(d, at):
        wob = lambda x: .55 * math.sin(x * .42) + .35 * math.sin(x * .97 + 2) + .15 * math.sin(x * 2.3)
        d.polygon([at(-80, 70)] + [at(x, 7.7 + wob(x)) for x in range(-80, 81)] + [at(80, 70)], fill=255)
        d.polygon([at(-80, 30)] + [at(-35 + .7 * math.sin(y * .6 + 1), y) for y in range(20, -13, -1)] + [at(-80, -13)], fill=255)
        d.polygon([at(-80, -9.4)] + [at(x, -9.5 + wob(x) * .7) for x in range(-80, 2)] + [at(3.4, -10.4), at(3.6, -11.6), at(2, -12.8)] + [at(x, -13.2 - .06 * (2 - x) + .3 * math.sin(x)) for x in range(1, -80, -1)], fill=255)
    green = g.mask(jungle); sandy = g.lines(every); ways = g.mask(land.roads)
    def sand(i, j, k, dry):
        e = green[k] + g.fine[k] * 5 + g.mid[k] * 4
        if e > 0: return float(e)
        h = g.hash; v = 4.6 + g.mid[k] * .9 + g.big[k] * .5 + (h[(i * 131 + j * 71) & 8191] - .5) * .7 + BAYER[j & 3][i & 3] * .6
        if math.sin(j * .42 + g.mid[k] * 4 + i * .02) > .86 and h[((i // 4) * 57 + j * 211) & 8191] > .35: v -= .9
        if e > -4: v = 2.2
        dry = -sea[k]                                                                 # the sand goes on below the waterline, where the surf runs over it
        if dry < 40: v -= 2.4 * (1 - max(0, dry) / 40) + (.6 if dry < 12 else 0)
        return SAND[max(0, min(7, int(v)))]
    im = paint(g, water=[max(v - 26, w) for v, w in zip(sea, pool)], high=lambda j: 15 if j < split else 0, ways=ways, kind='cobble', stones=SHELL, lanes=sandy, low='sand', sand=sand, shallow=70, rows=MEADOW); hot = g.mask(lambda d, at: blob(d, at, *pools[3])); px = im.load()                   # the hot spring is milky and pale
    for k, v in enumerate(hot):
        if v > 0:
            i, j = k % g.W, k // g.W; c = px[i, j]
            if c[2] > c[0] + 14: u = min(1, v / 26); t = .34 + .30 * u; px[i, j] = tuple(round(a * (1 - t) + b * t) for a, b in zip(c, (126, 214, 206)))
    land.build(g, im, MEADOW)
    free = lambda gap: lambda k: green[k] > 4 and ways[k] < -gap and sandy[k] < -gap and sea[k] < -8 and pool[k] < -gap and land.free(g, k, gap)
    g.tufts(im, 2300, free(7), MEADOW); g.blossoms(im, 1500, free(12)); g.daisies(im, 4000, free(6)); g.pebbles(im, 620, lambda k: green[k] < -8 and sea[k] < -14 and sandy[k] < -4 and ways[k] < -4)
    pads(g, im, [(x + a, y + e, r, fl) for (x, y, w, h), many in zip(pools[:3], (4, 3, 4)) for a, e, r, fl in ((-w * .36, .3, 9, 'ff9db0'), (w * .33, -h * .22, 9, 'ffffff'), (-w * .3, -.4, 7, None), (w * .38, .1, 7, None))[:many]]); g.save(im, 40)
    # How far every point of the sea is from the beach, for WorldSea.shader: 40 is the waterline, one step a pixel, at half size.
    far = Image.new('F', (g.W, g.H)); far.putdata(sea); far = far.resize((g.W // 2, g.H // 2), Image.BILINEAR); out = Image.new('L', far.size); out.putdata([max(0, min(255, round(v + 40))) for v in far.getdata()]); out.save(os.path.join(OUT, 'Sea_Lake.png'), optimize=True)


read = lambda file: open(os.path.join(SCRIPTS, file), encoding='utf-8').read()
part = lambda src, name: src[src.index(' ' + name + ' ='):src.index(';', src.index(' ' + name + ' ='))]
nums = lambda s: [float(q) for q in re.findall(r'-?[\d.]+(?=f)', s)]


class Terraces:
    """The walls, steps and lanes of a layout file, in the pixels of a ground. A wall that ends inside the land has None beyond it."""
    def __init__(self, g, file, high=round(2.4 * PPU)):
        src = read(file); self.high = high; self.half = float(re.search(r'LaneHalfWidth = ([\d.]+)f', src).group(1)) * PPU / 2; self.lanes = paths(file, 'Lanes'); self.rims = []
        for _, pts in paths(file, 'Rims'):
            line = [g.at(*p) for p in curve(pts, .25)]; rim, k = [], 0
            for i in range(g.W):
                if i < line[0][0] or i > line[-1][0]: rim.append(None); continue
                while k + 2 < len(line) and line[k + 1][0] < i: k += 1
                (x0, y0), (x1, y1) = line[k], line[k + 1]; rim.append(round(y0 + (y1 - y0) * max(0, min(1, (i - x0) / (x1 - x0)))))
            self.rims.append(rim)
        q = nums(part(src, 'Flights')); self.flights = [((q[i] - g.cx) * PPU + g.W / 2, int(q[i + 1]), q[i + 2] * PPU) for i in range(0, len(q), 3)]

    def roads(self, d, at):
        for _, pts in self.lanes:
            for x, y in curve(pts): i, j = at(x, y); d.ellipse((i - self.half, j - self.half * .94, i + self.half, j + self.half * .94), fill=255)

    def build(self, g, im, rows):
        """Walls, then the lawn over them, then the steps and what hangs over the edge."""
        bluff(g, im, self.rims, self.high, self.flights, rows); g.lawn(im, g.open, rows)
        for x, wall, w in self.flights: steps(g, im, round(x - w / 2), round(x + w / 2), self.rims[wall][round(x)], self.high)
        overhang(g, im, self.rims, self.high, self.flights, rows)

    def free(self, g, k, gap):
        i, j = k % g.W, k // g.W; return all(rim[i] is None or not rim[i] - gap < j < rim[i] + self.high + gap for rim in self.rims)


FLAG = ramp('241f28 3d3640 5c5460 78707a 928a8e aaa29e c2bab0 dcd4c4')
WALL = ramp('17131a 2a242c 443c44 615862 7d7478 9a9088 b8ae9c d6ccb4')


def bluff(g, im, rims, high, flights, rows):
    """Terrace walls of fieldstone with steps through them. rims holds the y of the upper edge for every column, one list a wall."""
    px, h, W, H = im.load(), g.hash, g.W, g.H; dice = random.Random(77); tall = [0]; up = g.upright
    while tall[-1] < high: tall.append(min(high, tall[-1] + dice.choice((8, 9, 10, 11, 12))))
    if tall[-1] - tall[-2] < 6: tall.pop(-2)
    for n, rim in enumerate(rims):
        gaps = [(x - w / 2, x + w / 2) for x, wall, w in flights if wall == n]; joints = []
        for _ in tall:                                                                # the stones of each course, left to right
            cuts, x = [], -dice.randint(0, 12)
            while x < W: cuts.append(x); x += dice.choice((9, 11, 13, 15, 18, 22))
            joints.append(cuts + [W + 30])
        at = [0] * len(tall)
        for i in range(W):
            if any(a <= i < z for a, z in gaps): continue
            if rim[i] is None: continue
            top = rim[i]; side = min([99] + [min(abs(i - a), abs(i - z)) for a, z in gaps])
            for t in range(high + 1):
                j = top + t
                if not 0 <= j < H: continue
                q = t + round(g.fine[j * W + i] * 1.3); c = 0
                while c + 1 < len(tall) - 1 and q >= tall[c + 1]: c += 1
                cuts = joints[c]
                while cuts[at[c] + 1] <= i: at[c] += 1
                x, w = i - cuts[at[c]], cuts[at[c] + 1] - cuts[at[c]]; y, d = q - tall[c], tall[c + 1] - tall[c]; tone = h[(at[c] * 37 + c * 911 + n * 53) & 8191]; k = j * W + i
                if x == 0 or y >= d - 1 or (x in (1, w - 1) and y in (0, d - 2)): v = .5 + h[(i * 7 + j * 131) & 8191]
                else:
                    v = 4.6 + (tone - .5) * 2.6 + (h[(i * 131 + j * 71) & 8191] - .5) * .9 - 1.5 * t / high
                    if y <= 1: v += 1.2
                    if x == 1: v += .6
                    if y >= d - 3 or x == w - 1: v -= 1.3
                col = WALL[max(0, min(7, int(v)))]
                damp = g.mid[k] + g.fine[k] * .5 + (.9 if t < 5 else 0) - t / high * .3
                if damp > .62 and h[(i * 57 + j * 23) & 8191] < .75: col = mixed(col, rows[max(1, min(7, int(v)))], .72)     # moss
                elif tone > .8: col = mixed(col, (196, 150, 104), .16)
                px[i, j] = col; g.open[k] = 2 if t > high - 6 else 0; up[k] = 1
            for t in range(1, 9):                                                    # the foot of the wall lies in its own shade
                j = top + high + t
                if 0 <= j < H: px[i, j] = tuple(round(c * (.55 + .05 * t)) for c in px[i, j])
        for a, z in gaps: steps(g, im, round(a), round(z), rim[round((a + z) / 2)], high)


def steps(g, im, a, z, top, high):
    """A flight of stone steps between two low walls, each with a post at its head and foot."""
    px, h, W = im.load(), g.hash, g.W; foot = top + high + 8; edge = 7
    for j in range(top - 5, foot):
        s, y = divmod(j - top + 5, 6)
        for i in range(a, z):
            inner = min(i - a, z - 1 - i); run = (i + s * 17) % 26; tone = h[(s * 71 + (i + s * 17) // 26 * 13) & 8191]
            if y < 4: v = 5.0 + (tone - .5) * 1.6 + (1.2 if y == 0 else 0) + (h[(i * 131 + j * 71) & 8191] - .5) * .8 - (1.4 if run == 0 else 0)
            else: v = 1.7 + (4 - y) * .5 + (h[(i * 31 + j * 71) & 8191] - .5) * .6
            if i - a < edge + 5: v -= 1.5                                             # shade of the wall on the sunny side
            px[i, j] = COBBLE[max(0, min(7, int(v)))]; g.open[j * W + i] = 0; g.upright[j * W + i] = 1 if y >= 3 or inner < edge else 0
            if inner < edge:
                rail = 7 if inner in (0, edge - 1) else 0; v = 5.2 + (h[(((j + inner) // 9) * 29) & 8191] - .5) * 1.6 + (1.1 if (i - a if i - a < edge else i - z + edge) <= 1 else 0) - (1.6 if (j + (i // 40)) % 9 == 0 else 0)
                px[i, j] = WALL[0] if rail else WALL[max(1, min(7, int(v)))]
    d = ImageDraw.Draw(im)
    for x in (a + 3, z - 4):
        for y in (top - 2, foot + 2):
            d.rectangle((x - 6, y - 14, x + 6, y), fill=WALL[0]); d.rectangle((x - 5, y - 13, x + 5, y - 1), fill=WALL[4]); d.rectangle((x - 5, y - 13, x - 3, y - 1), fill=WALL[6]); d.rectangle((x + 4, y - 13, x + 5, y - 1), fill=WALL[2]); d.line((x - 5, y - 7, x + 5, y - 7), fill=WALL[2])
            d.rectangle((x - 7, y - 17, x + 7, y - 14), fill=WALL[0]); d.rectangle((x - 6, y - 16, x + 6, y - 15), fill=WALL[7]); d.ellipse((x - 4, y - 24, x + 4, y - 16), fill=WALL[0]); d.ellipse((x - 3, y - 23, x + 3, y - 17), fill=WALL[5]); d.ellipse((x - 3, y - 23, x, y - 20), fill=WALL[7])


def overhang(g, im, rims, high, flights, rows):
    """Grass that hangs over the walls, ivy, and flowers in the joints; drawn when the lawn is finished."""
    px, d, dice, W, H = im.load(), ImageDraw.Draw(im), random.Random(5), g.W, g.H
    for n, rim in enumerate(rims):
        clear = lambda i, m: all(not a - m < i < z + m for a, z in [(x - w / 2, x + w / 2) for x, wall, w in flights if wall == n]); i = 0
        while i < W:
            w, long = dice.randint(3, 6), dice.randint(3, 9)
            for a in range(i, min(W, i + w)):
                if rim[a] is None or not clear(a, 1): continue
                e = long - round(abs(a - i - w / 2) * 2.2)
                for t in range(-2, e): j = max(0, min(H - 1, rim[a] + t)); px[a, j] = rows[max(2, min(8, 7 - t // 2 + (a - i < 2)))]; g.upright[j * W + a] = 0
                if e > 0: px[a, min(H - 1, rim[a] + e)] = rows[1]
            i += w - 1
        i = dice.randint(10, 60)
        while i < W - 10:
            if rim[i] is not None and clear(i, 14):                                                          # ivy
                for _ in range(dice.randint(2, 5)):
                    x, y, end = i + dice.randint(-12, 12), rim[i] - 1, dice.randint(14, high - 4)
                    for t in range(0, end, 2):
                        x += dice.choice((-1, 0, 0, 1)); c = rows[dice.choice((3, 4, 5, 6)) if t < end * .7 else 5]; d.rectangle((x, y + t, x + 2, y + t + 1), fill=c); d.point((x + dice.choice((-1, 3)), y + t + 1), fill=rows[2]); d.point((x, y + t), fill=rows[7])
                        if dice.random() < .10: d.rectangle((x, y + t, x + 1, y + t + 1), fill=dice.choice(('#ffffff', '#ffb4c4', '#d2a8f0')))
            i += dice.randint(34, 110)
        for _ in range(W // 26):
            x, t = dice.randrange(8, W - 8), dice.randint(16, high - 6)
            if rim[x] is not None and clear(x, 8): y = rim[x] + t; d.line((x - 3, y, x + 3, y), fill=rows[3]); d.line((x - 1, y - 1, x + 2, y - 1), fill=rows[6]); d.point((x + dice.randint(-2, 2), y - 2), fill=dice.choice(('#ffd64f', '#ffffff', '#f27c9c')))


def city():
    """The market town: cobbled streets in front of the shops, a paved avenue, a flagstone square for the building lots, and
    the lanes, terraces and steps of the hill where the townsfolk live."""
    src = open(os.path.join(SCRIPTS, 'CityIndoorCommercialZoneLayoutRules.cs')).read(); walk = open(os.path.join(SCRIPTS, '../Ambient/CityIndoorSidewalkPathLayoutRules.cs')).read(); hill = read('MarketHillLayoutRules.cs')
    one = lambda s, name: float(re.search(name + r' = (-?[\d.]+)f', s).group(1)); vec = lambda name: [float(q) for q in re.findall(r'-?[\d.]+(?=f)', re.search(name + r' = new Vector3\(([^)]*)\)', src).group(1))]
    zx, zy, _ = vec('ZoneCenter'); zw, th, _ = vec('ZoneScale'); lx, ly, _ = vec('ShopLaneLocalOffset'); lw, lh, _ = vec('ShopLaneScale'); px, py, _ = vec('BuildingPadLocalOffset'); pw, ph, _ = vec('BuildingPadScale')
    g = Ground('City', round(zw) + 8, round(th) + 9, 51, zx, zy); land = Terraces(g, 'MarketHillLayoutRules.cs', round(one(hill, 'WallHeight') * PPU)); lanes = land.lanes
    first, pitch, below, wide = one(src, 'FirstShopFrontY'), one(src, 'ShopRowPitch'), one(walk, 'StreetBelowShopFront'), one(walk, 'PavementWidth'); left, right = zx + lx - lw / 2, zx + lx + lw / 2
    box = lambda d, at, x0, y0, x1, y1: d.rounded_rectangle((*at(x0, y1), *at(x1, y0)), 5, fill=255)
    homes = [(float(x), float(y)) for x, y in re.findall(r'new\(\d+, (-?[\d.]+)f, (-?[\d.]+)f\)', part(hill, 'Homes'))]
    line = [p for _, pts in lanes for p in curve(pts)]
    def roads(d, at):
        for row in range(3): y = first - row * pitch - below; box(d, at, -49.6, y - wide / 2, right + 1, y + wide / 2)
        box(d, at, right - 2.2, -24.4, right + 1.6, 18.4)
        land.roads(d, at)
        garden(d, at)
    pad = g.mask(lambda d, at: box(d, at, zx + px - pw / 2 - .6, zy + py - ph / 2 - .5, zx + px + pw / 2 + 1, zy + py + ph / 2 + .5))
    def garden(d, at):
        for x, y in homes:
            gate = max([v for u, v in line if abs(u - x) < .3 and .5 < y - v < 4] + [y - 1.2]); n = max(2, round((y - gate) / .15))
            for s in range(n + 1): t = s / n; i, j = at(x + .14 * math.sin(t * 3.1 + x), y + .1 + (gate - y) * t); d.ellipse((i - 6.5, j - 6, i + 6.5, j + 6), fill=255)
    streets = g.mask(roads); mx, my = nums(part(hill, 'PondMiddle')); w, h = nums(part(hill, 'PondSize')); pond = g.mask(lambda d, at: d.ellipse((*at(mx - w / 2, my + h / 2), *at(mx + w / 2, my - h / 2)), fill=255))
    X0, X1, Y0, Y1 = zx + px - pw / 2, zx + px + pw / 2, zy + py - ph / 2, zy + py + ph / 2
    def square(i, j, k, e):
        """Big flagstones laid out in fifteen fields, with borders of small warm stones and a rosette where they cross."""
        u, v = (i - g.W / 2) / PPU + zx, (g.H / 2 - j) / PPU + zy; a = (u - X0) / (X1 - X0) * 5; b_ = (v - Y0) / (Y1 - Y0) * 3; du = abs(a - round(a)) * (X1 - X0) / 5; dv = abs(b_ - round(b_)) * (Y1 - Y0) / 3; r = math.hypot(du, dv)
        if r < 1.25:
            if r < .16 or 1.12 < r or .62 < r < .70: return FLAG[1]
            turn = int((math.atan2(dv, du) / (math.pi / 2) * 4 + (.5 if r > .7 else 0))); c = (COBBLE if turn % 2 else FLAG)[5 if r < .62 else 4]
            return mixed(c, (20, 14, 18), .18 * g.hash[(i * 131 + j * 71) & 8191])
        if du < .34 or dv < .34:
            if .28 < min(du, dv): return FLAG[1]
            return g.cobble(i, j, k, 99, COBBLE, rh=8)
        c = g.cobble(i, j, k, e, FLAG, rh=12)
        if c in FLAG[:2] and g.big[k] + g.mid[k] * .7 + g.fine[k] * .4 > (.62 if e > 26 else -.1): return MEADOW[2 + int(g.hash[(i * 7 + j * 131) & 8191] * 4)]      # grass in the joints
        return c
    im = paint(g, water=pond, high=11, ways=streets, kind='cobble', plaza=pad, square=square, rows=MEADOW, shallow=16)
    land.build(g, im, MEADOW); green = lambda gap: lambda k: streets[k] < -gap and pad[k] < -gap and pond[k] < -gap and land.free(g, k, gap)
    g.tufts(im, 1700, green(7), MEADOW); g.blossoms(im, 1250, green(12)); g.daisies(im, 4600, green(6)); g.pebbles(im, 380, green(6)); g.save(im, 40)


if __name__ == '__main__':
    for name in sys.argv[1:] or ('home', 'forest', 'lake', 'city'): dict(home=home, forest=forest, lake=lake, city=city)[name]()
