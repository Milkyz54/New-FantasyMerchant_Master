"""The islands of The Long Blue as painted ground with real height, seen like the rest of the world from above and in front.
Run through longblue.py. An isle is two pictures: its bed, the sand that goes on under the water, and the land that rises over it."""
import math, os, random, re
from PIL import Image, ImageDraw, ImageFilter
import grounds, kit
from grounds import BAYER, MEADOW, ROCK, SAND, Ground
from vista import clip, ramp

PPU = 24
SOURCE = os.path.normpath(os.path.join(kit.OUT, '../../Scripts/Sea/SeaMap.cs'))
STONE = ramp('2a2838 423f50 5c5a68 7c7a82 9c9a98 bab6aa d6d0be f0ead4')
GROVE = ramp('10261f 163424 1f4a2c 2b6034 3f7a3a 5c9440 7cae48 9cc45a c0da72')
SPRING = ramp('0e4a5c 17697c 2a8e9c 4cb4b4 86d6cc c4f0e4')


def isles():
    s = open(SOURCE, encoding='utf-8').read(); out = {}
    for i, x, y, w, h in re.findall(r'new\("(\w+)", "[^"]*", (-?[\d.]+)f, (-?[\d.]+)f, ([\d.]+)f, ([\d.]+)f\)', s): out[i] = tuple(map(float, (x, y, w, h)))
    a, b_, w, h = map(float, re.search(r'Painted = new\((-?[\d.]+)f, (-?[\d.]+)f, ([\d.]+)f, ([\d.]+)f\)', s).groups()); return out, (a, b_, a + w, b_ + h)


ISLES, WATER = isles()


def blob(x, y, w, h, s, power=2.3, wob=1.0):
    pts = []
    for q in range(120):
        t = q * math.tau / 120; c, n = math.cos(t), math.sin(t); r = 1 / (abs(c) ** power + abs(n) ** power) ** (1 / power)
        r *= 1 + wob * (.060 * math.sin(3 * t + s) + .045 * math.sin(5 * t + s * 2.1) + .025 * math.sin(9 * t + s * 3.7)); pts.append((x + c * r * w, y + n * r * h))
    return pts


def coast(name):
    """Outlines at the waterline: [(points, is land)], later ones on top."""
    x, y, w, h = ISLES[name]; s = len(name) + ord(name[0])
    if name == 'coral': return [(blob(x, y, w, h, s), True), (blob(x + .6, y + .5, w * .52, h * .46, s + 2), False), ([(x + 2, y - .2), (x + 5.4, y - .4), (x + 8.5, y - h - 2), (x + 4.5, y - h - 2)], False)]
    if name == 'shoal': return [(blob(x - 5.2, y + 1.0, 6.2, 3.3, 2), True), (blob(x + 6.6, y + 1.9, 4.6, 2.5, 5), True), (blob(x + 2.4, y - 2.9, 4.2, 1.8, 8), True)]
    if name in ('north', 'south'): return [(blob(x, y, w, h, s, 5.0, .55), True)]
    return [(blob(x, y, w, h, s), True)]


def fields(name):
    """The painter for one isle: canvas in pixels, room above it for the height."""
    x, y, w, h = ISLES[name]; x0, x1 = max(WATER[0], x - w - 2.4), min(WATER[2], x + w + 2.4); y0, y1 = max(WATER[1], y - h - 2.2), min(WATER[3], y + h + 2.2); room = 120
    g = Ground.__new__(Ground); g.W, g.H = round((x1 - x0) * PPU) // 2 * 2, round((y1 - y0) * PPU) // 2 * 2 + room; random.seed(name); g.halves = (g.W // 2, g.H // 2); g.big, g.mid, g.fine = g.noise(150, 1), g.noise(46, 2), g.noise(13, 3)
    g.hash = [random.random() for _ in range(8192)]; g.upright = bytearray(g.W * g.H); g.cx = g.cy = 0; at = lambda px, py: ((px - x0) * PPU / 2, ((y1 - py) * PPU + room) / 2)
    im = Image.new('L', g.halves); d = ImageDraw.Draw(im)
    for pts, land in coast(name): d.polygon([at(*p) for p in pts], fill=255 if land else 0)
    return g, g.distance(im), room, x0, y1


def smooth(t): t = clip(t); return t * t * (3 - 2 * t)


def height(name, g, far, room, x0, y1):
    """How high the land stands over the water at every pixel of the ground, in pixels."""
    cx, cy, w, h = ISLES[name]; W = g.W; out = [0.0] * len(far)
    cone = lambda i, j, a, e, r, tall, sharp=1.0: tall * max(0, 1 - math.hypot((i - a) / r, (j - e) / (r * .62))) ** sharp
    X, Y = (cx - x0) * PPU, (y1 - cy) * PPU + room
    for k, d in enumerate(far):
        if d < 22: continue
        i, j = k % W, k // W; n = g.fine[k] * 3 + g.mid[k] * 5; e = d + n
        if name == 'pine': v = 44 * smooth((e - 34) / 9) + 30 * smooth((d + n * 2 + (Y - j) * .5 - 78) / 9)
        elif name == 'lantern': v = 26 * smooth((e - 32) / 9) + 24 * smooth((d + n * 2 + (Y - j) * .4 - 72) / 10)
        elif name == 'blossom': v = 34 * smooth((d - 30) / 80)
        elif name == 'teapot': r = math.hypot((i - X) / 118, (j - Y) / 62); v = 74 * smooth((1.35 - r) / 1.05) - 20 * smooth((.36 - r) / .12) + n * .5 * (r > .45)
        elif name == 'cat': v = 20 * smooth((d - 28) / 40) + cone(i, j, X - 104, Y - 20, 66, 122, .82) + cone(i, j, X + 40, Y - 20, 66, 122, .82)
        elif name == 'ruin': v = 34 * smooth((e - 34) / 8)
        elif name == 'north': v = 40 * smooth((d + n - 60) / 9)
        elif name == 'coral': v = 7 * smooth((d - 26) / 20)
        else: v = 6 * smooth((d - 26) / 30)
        out[k] = max(0.0, v)
    return out


def isle(name):
    g, far, room, x0, y1 = fields(name); W, H = g.W, g.H; up = height(name, g, far, room, x0, y1); h = g.hash
    bed, land = Image.new('RGBA', (W, H)), Image.new('RGBA', (W, H)); p, q = bed.load(), land.load(); g.open = bytearray(W * H); foot = {}; cx, cy = (ISLES[name][0] - x0) * PPU, (y1 - ISLES[name][1]) * PPU + room
    green = {'coral': 74, 'shoal': 58, 'south': 60, 'north': 40}.get(name, 40); crag = name in ('lantern', 'ruin')

    def sand(i, j, k, d):
        v = 5.0 + g.mid[k] * .9 + g.big[k] * .5 + (h[(i * 131 + j * 71) & 8191] - .5) * .7 + BAYER[j & 3][i & 3] * .6
        if math.sin(j * .42 + g.mid[k] * 4 + i * .02) > .86 and h[((i // 4) * 57 + j * 211) & 8191] > .35: v -= .9
        if d < 40: v -= 2.4 * (1 - max(0, d) / 40) + (.6 if d < 12 else 0)
        return SAND[max(0, min(7, int(v)))]

    for i in range(W):
        top = H
        for j in range(H - 1, -1, -1):
            k = j * W + i; d = far[k]
            if d < -44: top = j; continue
            c = sand(i, j, k, d)
            p[i, j] = c + (255 if d > -30 or h[(i * 31 + j * 197) & 8191] > (-30 - d) / 14 else 0,)      # whole, so that no hole shows before the land is up
            if d < 21: top = min(top, j); continue
            hi = up[k]; ys = round(j - hi)
            if ys >= top: continue
            left = up[k - 3] if i > 3 else hi; right = up[k + 3] if i < W - 3 else hi; lit = clip((right - left) * .16, -1.6, 1.6); grassy = d + g.fine[k] * 5 + g.mid[k] * 5 > green; gap = top - ys
            for t, y in enumerate(range(max(0, ys), min(top, H))):
                m = y * W + i
                if gap > 3 and t > 1:                                             # a face of rock seen from the front; its alpha, just short of full, tells the snow so
                    lean = i + int(g.fine[m] * 6 + g.mid[m] * 5); col = lean // 7; own = h[(col * 71) & 8191]; v = 5.0 + lit * 1.2 + (own - .5) * 2.2 + (h[(i * 17 + (y // 4) * 91) & 8191] - .5) * 1.3 - (y - ys) * .02 - (1.7 if lean % 7 == 0 else -.7 if lean % 7 == 1 else 0) - (.8 if t > gap - 4 else 0) + (1.0 if t < 4 else 0) - (1.5 if (y + int(own * 23)) % (12 + int(own * 6)) == 0 else 0)
                    q[i, y] = (STONE if crag or name in ('cat', 'pine') else ROCK)[max(0, min(7, int(v)))] + (250,); g.open[m] = 0
                    if grassy and h[(i * 57 + y * 3) & 8191] > .9: g.open[m] = 2
                elif grassy:
                    g.big[m] = g.big[k] * .5 + lit * .9 + (hi / 60) * .5; q[i, y] = g.grass(i, y, k, MEADOW, max(2.1, d + g.fine[k] * 5 + g.mid[k] * 5 - green)) + (255,); g.open[m] = 1; foot[i, y] = (k, hi)
                else: q[i, y] = c + (255,); g.open[m] = 2; foot.setdefault((i, y), (k, hi))
            top = ys
    rgb = Image.new('RGB', (W, H)); rgb.paste(land, (0, 0), land); g.lawn(rgb, bytes(g.open), MEADOW); free = lambda k: g.open[k] == 1
    many = sum(1 for v in g.open if v == 1) / 1e5; g.tufts(rgb, int(60 * many), free, MEADOW); g.blossoms(rgb, int((150 if name in ('blossom', 'cat') else 60) * many), free); g.daisies(rgb, int(170 * many), free)
    a = land.getchannel('A'); land = rgb.convert('RGBA'); land.putalpha(a); kit.im = land; kit.d = ImageDraw.Draw(land)
    if name == 'teapot':                                                          # the pool of hot water in the crater
        px = land.load()
        for i in range(W):
            for j in range(H):
                r = math.hypot((i - cx) / 41, (j - (cy - 56)) / 14)
                if r < 1: v = 4.4 - r * 3.2 + g.fine[(j * W + i)] * .8 + BAYER[j & 3][i & 3] * .8; px[i, j] = SPRING[max(0, min(5, int(v)))] + (255,)
                elif r < 1.12: px[i, j] = STONE[5 if j < cy - 56 else 3] + (255,)
    if name == 'cat':                                                             # asleep, and quite pleased about it
        for x in (cx - 92, cx - 6): [kit.b(x + q, cy + 14 + round(9 * math.sin(q / 38 * math.pi)), 2, 5, '1c2436') for q in range(38)]
        fx = cx - 30; [kit.o(fx + a, cy + 34 + e, 5, 3, c) for a, e, c in ((-4, 0, 'c84a68'), (4, 0, 'c84a68'), (0, 2, 'e2647c'), (-1, 0, 'ff9aac'))]
        [kit.b(fx + s * (1 + q), cy + 42 + round(6 * math.sin(q / 19 * math.pi)), 2, 4, '1c2436') for s in (-1, 1) for q in range(19)]
        [kit.l([(fx + s * 46, cy + 34 + e * 8), (fx + s * 84, cy + 28 + e * 14)], 'f4ead0', 3) for s in (-1, 1) for e in (0, 1)]
    kit.parts[f'isle_{name}_bed'] = (bed, cx, cy, False); kit.parts[f'isle_{name}'] = (land, cx, cy, False)
    return grow(name, g, far, up, foot, cx, cy)


def grow(name, g, far, up, foot, cx, cy):
    """Trees and stones on free, level ground, never two on one spot: (picture, x, y) from the isle's middle in units."""
    r = random.Random(name + 'trees'); W = g.W; spots = []; out = []
    level = lambda k: abs(up[k] - up[min(len(up) - 1, k + W * 5)]) < 5 and abs(up[k] - up[max(0, k - W * 3)]) < 5
    ground = [(x, y, k, hi) for (x, y), (k, hi) in foot.items() if level(k)]; ground.sort()

    def plant(arts, many, inside, gap, where=lambda x, y: True, onsand=False):
        left = many
        for _ in range(9000):
            if not left: return
            x, y, k, hi = r.choice(ground)
            if (far[k] < inside) or (onsand and far[k] > 46) or not where((x - cx) / PPU, (cy - y) / PPU) or any(((x - a) / gap) ** 2 + ((y - e) / (gap * .5)) ** 2 < 1 for a, e in spots): continue
            spots.append((x, y)); out.append((r.choice(arts), (x - cx) / PPU, (cy - y) / PPU)); left -= 1
    if name == 'pine': plant(['fir0', 'fir1', 'fir0', 'pine0'], 17, 50, 40); plant(['boulder0', 'boulder1', 'bush0'], 5, 28, 34)
    if name == 'lantern': plant(['fir1', 'pine0', 'pine1'], 9, 44, 40); plant(['boulder0', 'boulder1', 'boulder2'], 5, 28, 44); out.append(('lighthouse', -7.8, -5.6))
    if name == 'blossom': plant(['grand3', 'grand3', 'tree3'], 12, 46, 66); plant(['hydrangea0', 'hydrangea1', 'bush0', 'flowers1'], 8, 36, 40)
    if name == 'teapot': clear = lambda x, y: abs(x) > 3.6 or y < -1.2; plant(['palm0', 'palm1', 'palm2'], 4, 36, 80, clear); plant(['hibiscus0', 'hibiscus1', 'bush1', 'fern'], 8, 34, 44, clear)
    if name == 'cat': plant(['grand1', 'tree0', 'tree1', 'birch'], 6, 46, 62, lambda x, y: x > 5); plant(['tree0', 'bush0'], 2, 40, 50, lambda x, y: x < -8); plant(['hibiscus2', 'flowers2', 'bush0'], 5, 34, 50, lambda x, y: abs(x + 1.2) > 5.6)
    if name == 'coral': plant(['lb_coral0', 'lb_coral1', 'lb_coral2'], 15, 24, 46); plant(['boulder1'], 3, 24, 40)
    if name == 'shoal': plant(['palm0', 'palm1', 'palm2', 'palm3'], 7, 50, 54); plant(['dunegrass0', 'dunegrass1', 'hibiscus1'], 7, 34, 34); plant(['driftwood'], 1, 26, 60)
    if name == 'ruin': out += [(f'lb_ruin{n}', x, y) for n, x, y in ((0, -5.4, 2.0), (1, -2.9, 2.5), (2, -.2, 2.7), (1, 2.6, 2.5), (0, 5.0, 1.9), (2, -4.4, .1), (3, .4, .2), (1, 4.6, .1))]; spots += [(cx + x * PPU, cy - y * PPU) for _, x, y in out]; plant(['willow', 'tree1'], 2, 50, 90); plant(['bush0', 'boulder1', 'fern'], 7, 36, 44)
    if name == 'north': plant(['grand0', 'grand1', 'birch', 'tree0'], 12, 74, 74); plant(['palm0', 'palm2', 'hibiscus0', 'dunegrass1'], 7, 34, 60)
    if name == 'south': pier = lambda x, y: abs(y - 9.5) > 3.4; plant(['palm0', 'palm1', 'palm2', 'palm3'], 9, 46, 80, pier); plant(['grand0', 'tree0', 'tree1'], 7, 120, 70, pier); plant(['hibiscus0', 'dunegrass0', 'dunegrass2', 'boulder1'], 8, 34, 50, pier)
    return [(name, a, x, y) for a, x, y in out]


def ruins():
    """Columns of a hall that nobody remembers, one of them lying down."""
    lit = lambda u: .92 - u * .62
    def column(x, foot, top, wide=16, worn=0, seed=0):
        px = kit.im.load(); r = random.Random(seed)
        for y in range(top, foot):
            for i in range(wide):
                if y - top < worn and r.random() < 1 - (y - top) / worn: continue
                v = lit(i / wide) - (.16 if i % 5 == 4 else 0) + r.uniform(-.06, .06) - (.18 if (y - foot) % 17 == 0 else 0); px[x - wide // 2 + i, y] = STONE[int(clip(v, 0, .999) * 8)] + (255,)
        for w, y, n in ((wide + 8, foot, 5), (wide + 4, foot - 4, 4)): [kit.b(x - w // 2 + i, y - (n if y == foot else 0) + e, 1, 1, '%02x%02x%02x' % STONE[int(clip(lit(i / w) + (.12 if e == 0 else 0), 0, .999) * 8)]) for i in range(w) for e in range(n)]
    def cap(x, y, w=26):
        for e in range(6): [kit.b(x - w // 2 + i, y + e, 1, 1, '%02x%02x%02x' % STONE[int(clip(lit(i / w) + (.14 if e < 1 else -.02 * e), 0, .999) * 8)]) for i in range(w)]
    def moss(n, w, h, seed):
        r = random.Random(seed); px = kit.im.load()
        for _ in range(n):
            x, y = r.randrange(w), r.randrange(h)
            for i in range(r.randint(2, 5)):
                for e in range(r.randint(1, 5)):
                    if x + i < w and y + e < h and px[x + i, y + e][3]: px[x + i, y + e] = r.choice(MEADOW[3:7]) + (255,)
    kit.begin(40, 104); kit.shade(20, 99, 17, 4); column(20, 100, 14); cap(20, 8); moss(16, 40, 104, 1); kit.keep('lb_ruin0', 20, 99)
    kit.begin(40, 74); kit.shade(20, 69, 17, 4); column(20, 70, 10, worn=16, seed=4); moss(12, 40, 74, 2); kit.keep('lb_ruin1', 20, 69)
    kit.begin(110, 112); kit.shade(24, 107, 17, 4); kit.shade(86, 107, 17, 4); column(24, 108, 24); column(86, 108, 24); cap(24, 18); cap(86, 18); [cap(55, 8 + e, 94) for e in (0, 5)]; moss(34, 110, 112, 3); kit.keep('lb_ruin2', 55, 107)
    kit.begin(84, 26); kit.shade(42, 20, 38, 5); px = kit.im.load(); r = random.Random(6)
    for i in range(70):
        for e in range(15): v = .95 - e / 15 * .7 - (.18 if i % 17 == 0 else 0) + r.uniform(-.06, .06); (i < 64 or r.random() < .5) and px.__setitem__((7 + i, 4 + e), STONE[int(clip(v, 0, .999) * 8)] + (255,))
    moss(16, 84, 26, 7); kit.keep('lb_ruin3', 42, 20)


def corals():
    from kit import b, l, mix, o
    def branch(x, y, long, a, col, n, w, r):
        if n == 0 or long < 3: o(x, y, w * .6 + .8, w * .6 + .8, mix(col, 'fff4d0', .5)); return
        X, Y = x + math.cos(a) * long, y - math.sin(a) * long; l([(x, y), (X, Y)], mix(col, '3a1c38', .42), max(2, round(w) + 1)); l([(x - 1, y), (X - 1, Y)], col, max(1, round(w))); d = r.uniform(.32, .62)
        for s in (-1, 1): branch(X, Y, long * r.uniform(.64, .84), a + s * d, col, n - 1, w * .74, r)
    for n, cols in enumerate((('e2647c', 'f0a050'), ('9070bc', 'e2647c'), ('f0a050', '4cb8a8'))):
        kit.begin(66, 56); kit.shade(33, 50, 26, 4); r = random.Random(n + 2); o(33, 49, 20, 5, '%02x%02x%02x' % STONE[2]); o(31, 47, 17, 4, '%02x%02x%02x' % STONE[4])
        for i, x in enumerate((20, 44, 32)): branch(x, 48, (11, 10, 14)[i], 1.57 + (x - 32) * -.018, cols[i % 2], 4, 4.4, r)
        kit.keep(f'lb_coral{n}', 33, 50)


def bits():
    """Rings of smoke from the teapot, petals that lie on the water, and something large that passes under the boat."""
    for f in range(4):
        kit.begin(46, 24); px = kit.im.load(); r = random.Random(f * 7 + 1); a, e = 11 + f * 3.2, 5 + f * 1.5; thick = .34 - f * .05
        for y in range(24):
            for x in range(46):
                d = math.hypot((x - 22.5) / a, (y - 11.5) / e); turn = math.atan2((y - 11.5) / e, (x - 22.5) / a)
                if abs(d - 1) > thick or math.sin(turn * 3 + f * 1.3) < -1.15 + f * .33 + r.random() * .2: continue
                px[x, y] = ((255, 252, 244) if y < 11 else (222, 226, 236)) + ((215, 185, 140, 85)[f],)
        kit.keep(f'lb_ring-{f}', 23, 12)
    for n in range(3):
        kit.begin(40, 16); r = random.Random(n + 40)
        for _ in range(17):
            x, y = 20 + r.gauss(0, 8), 8 + r.gauss(0, 2.6); x, y = int(clip(x, 1, 36)), int(clip(y, 1, 13)); kit.b(x, y, 2, 1, r.choice(('ffc4d0', 'f4a0b8', 'ffe0e4', 'e888a4')))
            if r.random() < .5: kit.b(x + r.choice((0, 1)), y + 1, 1, 1, 'd87898')
        kit.keep(f'lb_petals{n}', 20, 8)
    for f in range(4):                                                            # seen through the water, longer than the boat: head to the right, the tail beats
        K = 1.6; W, H = int(250 * K), int(104 * K); kit.begin(W, H); mid, beat = H / 2 / K, math.sin(f * math.tau / 4); shape = Image.new('L', (W, H)); d = ImageDraw.Draw(shape); up, low = [], []; big = lambda pts: [(x * K, y * K) for x, y in pts]
        for i in range(81):
            u = i / 80; x = 238 - u * 196; wide = 25 * math.sqrt(1 - (1 - min(1, u / .20)) ** 2) * (1 - max(0, (u - .20) / .80)) ** 1.25 + 2.6 * min(1, u * 9); y = mid + 2.6 * beat * u * u; up.append((x, y - wide)); low.append((x, y + wide))
        d.polygon(big(up + low[::-1]), fill=255); y = mid + 2.6 * beat; long = 30 + 4 * beat
        for s in (-1, 1):
            d.polygon(big([(50, y), (36, y + s * 6), (13 - 3 * beat, y + s * long), (22, y + s * 9), (30, y)]), fill=255)
            d.polygon(big([(180, mid + s * 18), (150 + 4 * beat, mid + s * 47), (138, mid + s * 46), (156, mid + s * 17)]), fill=255)
        far = shape.filter(ImageFilter.GaussianBlur(6)).load(); px = kit.im.load()
        for y in range(H):
            for x in range(W):
                v = far[x, y] / 255 * 5 + (BAYER[y & 3][x & 3] - .5) * .9; k = int(clip(v, 0, 4))
                if k: px[x, y] = (8, 28, 60, (0, 50, 92, 128, 152)[k])
        kit.keep(f'lb_whale-{f}', W / 2, H / 2)


def ear():
    """The tip of the cat's right ear is a picture of its own: it twitches when nobody looks."""
    land, px, py, _ = kit.parts['isle_cat']; cx = max((x for x in range(land.width // 2 - 60, land.width) if land.getpixel((x, min(land.height - 1, 6 + land.getbbox()[1])))[3]), default=0); x0, y0, w, h = cx - 34, land.getbbox()[1], 64, 34
    tip = land.crop((x0, y0, x0 + w, y0 + h)); land.paste((0, 0, 0, 0), (x0, y0, x0 + w, y0 + h))
    for f, (far, low) in enumerate(((0, 0), (4, 1), (9, 3))):
        kit.begin(w + 24, h + 6)
        for j in range(h):
            k = 1 - j / h; row = tip.crop((0, j, w, j + 1)); kit.im.alpha_composite(row, (12 - round(far * k * k), 6 + j + round(low * k * k)))
        kit.keep(f'lb_ear-{f}', px - x0 + 12, py - y0 + 6)


def tail():
    """After she has gone home she is sometimes seen on the Whale Road: a tail as wide as a street comes up, waves once and is gone."""
    from clay import noise
    skin = [tuple(int(c[i:i + 2], 16) for i in (0, 2, 4)) for c in '102a44 1a4260 2a607a 3f8094 6eacb0 b4e0d4'.split()]; W, H, M, G = 212, 150, 106, 142
    def side(s, bend):                                                            # one half of the fluke: root, lower edge, tip, upper edge, notch
        pts = [(0, 58), (9, 62), (24, 74), (46, 84), (70, 86), (92, 78), (99, 76), (92, 92), (74, 106), (50, 113), (26, 110), (8, 101), (0, 95)]
        return [(M + s * x, G - y - bend * s * (x / 99) ** 2 * 22 + (x / 99) ** 2 * 6 * abs(bend)) for x, y in pts]
    steps = ((.22, 0), (.55, 0), (.86, .1), (1, .35), (1.03, .8), (1.03, 1), (1.02, .3), (1, -.5), (1, -1), (1, -.7), (.94, -.2), (.70, 0), (.42, 0), (.16, 0))
    for f, (up, bend) in enumerate(steps):
        shape = Image.new('L', (W, H)); d = ImageDraw.Draw(shape); lean = bend * 5
        d.polygon([(M - 17, G + 4), (M - 11, G - 22), (M - 7 + lean * .4, G - 46), (M - 9 + lean, G - 66), (M + 9 + lean, G - 66), (M + 7 + lean * .4, G - 46), (M + 11, G - 22), (M + 17, G + 4)], fill=255)
        for s in (-1, 1): d.polygon([(x + lean, y) for x, y in side(s, bend)], fill=255)
        kit.begin(W, H); q, m = kit.im.load(), shape.load(); down = round((1 - up) * 122); knee = G - 60
        span = {x: [y for y in range(H if abs(x - M) > 24 else knee) if m[x, y]] for x in range(W)}; rows = {y: [x for x in range(M - 40, M + 41) if m[x, y]] for y in range(knee, H)}
        for y in range(H):
            for x in range(W):
                if y + down >= G or not m[x, y]: continue
                grain = (noise(x * .11, y * .22, 5) - .5) * .20 + (BAYER[y & 3][x & 3] - .5) * .10; far = abs(x - M - lean) / 99
                if y < knee or abs(x - M) > 24:                                   # the fluke: light along its upper rim, dark below, with a seam that runs out to the tip
                    top, low = span[x][0], span[x][-1]; v = (y - top) / max(1, low - top); seam = math.exp(-((v - .46 - .10 * far) / .07) ** 2) * (1 - far) * (far > .05)
                    t = .74 - v * .46 - (x - M) / W * .26 + grain - .20 * seam + (.22 if y - top < 2 else 0) - (.16 if low - y < 2 else 0) - .22 * math.exp(-((x - M - lean) / 4) ** 2) + .10 * (far > .8)
                    if int(far * 99 + v * 9) % 13 == 0 and .55 < v < .95: t -= .09
                else:                                                             # the stalk is round and wet
                    a, z = rows[y][0], rows[y][-1]; u = (x - (a + z) / 2) / max(1, (z - a) / 2); t = .60 - u * .30 - abs(u) ** 4 * .12 + grain + .14 * math.exp(-((u + .28) / .16) ** 2) - (.05 if (y - knee) % 11 == 0 else 0) - .10 * max(0, (y - G + 16) / 16) - .34 * max(0, 1 - (y - knee) / 16)
                q[x, y + down] = skin[int(clip(t, 0, .999) * 6)] + (255,)
        r = random.Random(4)
        for i in range(26):                                                       # the same light dots as on her back
            x, y = int(M + r.uniform(-84, 84)), int(G - r.uniform(66, 108))
            if 0 <= y + down < G - 2 and m[x, y] and m[x + 2, y + 2 if y + 2 < H else y]: kit.b(x, y + down, 2, 2, ('b0dcd0', 'dcfaec')[i % 2])
        r = random.Random(f + 9)
        if 1 <= f <= 10:                                                          # water runs off it
            for i in range(34 if f < 7 else 18):
                x = int(M + r.uniform(-90, 90)); low = max((y for y in range(H) if m[x, y] and y < G - 52), default=None)
                if low is None or low + down > G - 8: continue
                y = low + down + 1; n = r.randint(3, 16)
                for j in range(n):
                    if y + j < G and (j + i) % 5: kit.b(x, y + j, 1, 1, 'e8fff8' if j < 3 else 'a8dcdc')
        wide = 30 + (16 if f in (1, 2, 11, 12) else 8 if f in (0, 13, 3, 10) else 0)
        for x in range(-wide, wide + 1):                                          # and the water it stands in
            e = math.sqrt(max(0, 1 - (x / wide) ** 2)); k = noise(x * .22 + f * 3, f, 7); kit.b(M + x, G - 1 + round(3 * e) - (1 if k > .6 else 0), 1, 2 if k > .35 else 1, 'f4fff8' if k > .5 else 'a8dcdc')
            if k > .42 and abs(x) > 12: kit.b(M + x, G - 1 - round(3 * e), 1, 1, 'd4f4ee')
        kit.keep(f'lb_tail-{f}', M, G)


def shores():
    """What the boat's hull never touches, in units from the middle of the isle: every shore as it is painted, the rock of the lighthouse and the one she sings on."""
    rock = {'lantern': (-7.8, -5.45, 1.5, .8), 'shoal': (1.2, 1.7, 2.3, 1.0)}; out = []
    for n, (x, y, w, h) in ISLES.items():
        for pts, land in coast(n):
            if land: out.append(n + ''.join(f' {a - x:.2f} {e - y:.2f}' for a, e in pts[::3]))
        if n in rock: a, e, rx, ry = rock[n]; out.append(n + ''.join(f' {a + rx * math.cos(q * math.tau / 14):.2f} {e + ry * math.sin(q * math.tau / 14):.2f}' for q in range(14)))
    open(os.path.join(kit.OUT, 'LongBlueShores.txt'), 'w', newline='\n').write('\n'.join(out) + '\n'); print('LongBlueShores', len(out), 'shores')


def isles_():
    from longblue import crop, pack
    kit.parts.clear(); kit.lamps.clear(); trees = []
    for n in ISLES: trees += isle(n); print(n, kit.parts['isle_' + n][0].size)
    ruins(); corals(); bits(); ear(); tail(); pack(crop(kit.parts), 'LongBlueIsles')
    open(os.path.join(kit.OUT, 'LongBlueTrees.txt'), 'w', newline='\n').write(''.join(f'{i} {a} {x:.2f} {y:.2f}\n' for i, a, x, y in trees)); shores()


def sea():
    """Six pixels to a unit, 40 at the waterline and one step for each art pixel further out, like Sea_Lake."""
    a, y0, z, y1 = WATER; s = 6; w, h = round((z - a) * s), round((y1 - y0) * s); im = Image.new('L', (w, h)); d = ImageDraw.Draw(im); at = lambda x, y: ((x - a) * s, (y1 - y) * s)
    for n in ISLES:
        for pts, land in coast(n): d.polygon([at(*p) for p in pts], fill=0 if not land else 255)
    g = Ground.__new__(Ground); g.W, g.H = w, h; far = g.distance(im); out = Image.new('L', (w, h)); out.putdata([max(0, min(255, round(40 - v / 2 * PPU / s))) for v in far]); out.save(os.path.join(kit.OUT, 'Sea_LongBlue.png'), optimize=True); print('Sea_LongBlue', out.size)


def twice(im):
    """Twice the size without coarse dots: a corner takes the colour of its two neighbours when they agree (Scale2x)."""
    w, h = im.size; p = im.load(); out = Image.new('RGBA', (w * 2, h * 2)); q = out.load(); at = lambda x, y: p[x, y] if 0 <= x < w and 0 <= y < h else (0, 0, 0, 0)
    for y in range(h):
        for x in range(w):
            c, a, b, l, d = p[x, y], at(x, y - 1), at(x + 1, y), at(x - 1, y), at(x, y + 1)
            q[2 * x, 2 * y] = a if l == a != d and a != b else c; q[2 * x + 1, 2 * y] = b if a == b != l and b != d else c
            q[2 * x, 2 * y + 1] = l if d == l != b and l != a else c; q[2 * x + 1, 2 * y + 1] = d if b == d != a and d != l else c
    return out


def veils(banks, sun, seed):
    """Long evening clouds: ragged above, flat below, thin at the ends, and lit from underneath where the sun is near.
    banks = (middle, foot, half length, thickness, how many layers)."""
    from clay import noise
    from vista import hx, lerp
    dice = random.Random(seed); px = kit.im.load(); w, h = kit.im.size; top, body, low, edge = map(hx, ('5c3f7c', '8a4f86', 'd06c78', 'ffd08a'))
    for cx, foot, half, thick, layers in banks:
        for n in range(layers):
            a, e = cx + dice.uniform(-.45, .45) * half * (n > 0), foot - (layers - 1 - n) * thick * .42 + dice.uniform(-.2, .2) * thick; long = half * (dice.uniform(.45, .8) if n else 1); fat = thick * (dice.uniform(.45, .8) if n else 1); own = dice.randrange(999)
            for x in range(max(0, int(a - long)), min(w, int(a + long))):
                u = (x - a) / long; env = max(0, 1 - abs(u) ** 2.4) ** .9 * (.55 + .75 * noise(x * .028, 3, own)); up = fat * env * (.35 + .95 * noise(x * .07, 7, own + 1) + .35 * noise(x * .22, 9, own + 2)); down = fat * .20 * env * (.4 + noise(x * .05, 2, own + 3))
                if up + down < 1 and noise(x * .3, 1, own + 4) < .45: continue
                near = math.exp(-((x - sun) / 150) ** 2)
                for y in range(round(e - up), round(e + down) + 1):
                    if not 0 <= y < h: continue
                    t = (y - e + up) / max(1, up + down) + (noise(x * .09, y * .5, own + 5) - .5) * .5 + (BAYER[y & 3][x & 3] - .5) * .16
                    c = top if t < .34 else body if t < .62 else low; c = lerp(c, edge, max(0, (t - .62) / .38) * (.30 + .62 * near)) if t >= .62 else lerp(c, low, .34 * near)
                    a_ = 1 if up + down > 2.5 else .72; px[x, y] = lerp(px[x, y][:3], c, a_)[:3] + (255,) if px[x, y][3] else tuple(c[:3]) + (int(255 * a_),)


def sunset():
    """What is seen over the rail between five and seven on a clear day: sky, sun, the thin cloud before it, sea in four frames, the rail itself, and each hero from behind."""
    import vista as v
    from kit import b
    from clay import noise
    from longblue import crop, pack, tone, WOOD, DECK
    from vista import hx, lerp
    kit.parts.clear(); kit.lamps.clear(); W, LINE, SUN = 480, 128, 240
    kit.begin(W, LINE + 8); random.seed(3); v.heaven('2c2a5c 4a3a78 7a4a88 b45c84 e07a6c f4a45c fcd07c fff0b8', 3, LINE + 4)
    px = kit.im.load()                                                             # the glow of the sun fills the lower sky
    for y in range(LINE + 8):
        for x in range(W):
            g = math.exp(-((x - SUN) / 120) ** 2 - ((y - 104) / 44) ** 2); g = int(g * 6 + BAYER[y & 3][x & 3] - .1) / 6
            if g > 0: px[x, y] = lerp(px[x, y][:3], hx('ffe0a0'), .42 * g)[:3] + (255,)
    veils([(96, 40, 150, 11, 4), (398, 30, 130, 9, 3), (330, 62, 96, 7, 3), (150, 76, 120, 7, 3), (452, 84, 90, 8, 3), (24, 98, 84, 6, 2), (300, 98, 70, 4, 2)], SUN, 11)
    dice = random.Random(5); px = kit.im.load()                                    # small heaps far away on the line of the sea
    for cx, wide, high in ((52, 60, 11), (118, 34, 6), (366, 40, 7), (430, 74, 13)):
        for x in range(max(0, cx - wide), min(W, cx + wide)):
            u = (x - cx) / wide; up = high * (1 - u * u) * (.45 + .8 * noise(x * .11, cx, 4) + .3 * noise(x * .33, cx, 6))
            for y in range(round(LINE - up), LINE + 2):
                t = (y - LINE + up) / max(1, up); c = hx('ffd8a0') if y - LINE + up < 1.4 else hx('d8788a') if t < .5 else hx('e89a7c'); px[x, y] = lerp(px[x, y][:3], c, .8)[:3] + (255,)
    kit.keep('sunset_sky', 0, 0)
    r = 78; kit.begin(r * 2, r * 2); px = kit.im.load()
    for y in range(r * 2):
        for x in range(r * 2):
            d = math.hypot(x - r + .5, y - r + .5); a = 0 if d > r else max(0, int((1 - d / r) ** 1.7 * 9 + BAYER[y & 3][x & 3] - .5)) / 9
            if d < 18: px[x, y] = hx('fffdf0' if d < 14.5 else 'fff2bc') + (255,)
            elif a: px[x, y] = hx('ffdc94') + (int(200 * a),)
    kit.keep('sunset_sun', r, r)
    kit.begin(W, 40); veils([(222, 20, 74, 4, 2), (262, 27, 60, 3, 2)], SUN, 29); kit.keep('sunset_veil', 0, 0)
    rows = ramp('2a2a5c 343670 444c8c 5e66a2 8a78ae b8869e e89a80 f8c07c'); sheen = hx('fff0b4'); H = 270 - LINE
    for f in range(4):
        kit.begin(W, H); px = kit.im.load(); ca, sa = math.cos(f * math.tau / 4) * .22, math.sin(f * math.tau / 4) * .22
        for y in range(H):
            d = y / H
            for x in range(W):
                sw = math.sin(x / (10 + d * 34) + y * .5 / (1 + d * 3) + noise(x * .03, y * .12, 5) * 7 + ca * 2) * .5; k = noise(x / (3 + d * 10) + ca, y * (1.25 - d * .4) + sa, 5); near = math.exp(-((x - SUN) / 170) ** 2)
                t = .30 + (.34 + .22 * near) * math.exp(-d * 5.5) + .10 * near * (1 - d) + (k - .5) * .40 + sw * .13; c = rows[int(clip(t, 0, .999) * 8)]
                wide = 10 + d * 62 * (.5 + noise(y * .6 + sa, 2, 5)); off = abs(x - SUN)
                if off < wide and k > .44 + .20 * (off / wide) ** 3: c = lerp(c, sheen, .86 if off < wide * .55 else .62)
                elif k > .88 - .10 * d: c = lerp(c, (255, 206, 178), .42 + .2 * near)
                px[x, y] = c[:3] + (255,)
        kit.keep(f'sunset_sea-{f}', 0, 0)
    sheet = Image.open(os.path.join(kit.OUT, 'Extras.png')).convert('RGBA')        # the heroes stand close to us, twice as large as in the world
    for line in open(os.path.join(kit.OUT, 'Extras.txt'), encoding='utf-8'):
        if m := re.match(r'hero_(HR\d+)_back-0 (\d+) (\d+) (\d+) (\d+) (\d+) (\d+)', line): x, y, w, h, a, e = map(int, m.groups()[1:]); kit.parts['sunset_' + m[1]] = (twice(sheet.crop((x, y, x + w, y + h))), a * 2, e * 2, False)
    kit.begin(W, 74); px = kit.im.load()                                            # the rail and the planks one stands on
    for y in range(30, 74):
        for x in range(W):
            row = (y - 30) // 9; t = .66 - (y - 30) / 60 - (.30 if (y - 30) % 9 == 8 else 0) + (.12 if (y - 30) % 9 == 0 else 0) + (noise(x * .05, y * .9, 3) - .5) * .36 - (.3 if (x + row * 67) % 121 == 0 else 0) + .20 * max(0, 1 - abs(x - W / 2) / 170); px[x, y] = tone(DECK, t)
    for x in range(14, W, 38):
        for i in range(6): [px.__setitem__((x + i, y), tone(WOOD, (.9, .7, .5, .36, .24, .2)[i] - y / 200)) for y in range(5, 32)]
    for y in range(6):
        for x in range(W): px[x, y] = tone(WOOD, (.99, .92, .74, .56, .40, .26)[y] + (noise(x * .06, y * .7, 8) - .5) * .16)
    for y in range(24, 28):
        for x in range(W): px[x, y] = tone(WOOD, (.82, .62, .42, .3)[y - 24])
    kit.keep('sunset_rail', 0, 0); pack(crop(kit.parts), 'LongBlueSunset', 1024)
