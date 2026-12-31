"""The ground of Pawprint Harbor: an island in the shape of a crescent moon, painted with the same grass, cobbles, walls and sand as the
main town (grounds.py). Shores, streets, steps and places are read from Assets/Scripts/Pawprint/PawMap.cs.

    python3 paw_isle.py            writes Ground_Paw.png and Sea_Paw.png (how far every point of the water is from the beach)
"""
import math, os, random, re, sys
from PIL import Image, ImageDraw
import grounds as gr, kit
from grounds import COBBLE, FLAG, MEADOW, PPU, SAND, SHELL, WALL, WATER, BAYER, Ground, Terraces, mixed

CODE = open(os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../Assets/Scripts/Pawprint/PawMap.cs')), encoding='utf-8').read()
numbers = lambda s: [float(q) for q in re.findall(r'(?<![\w.])-?(?:\d+\.?\d*|\.\d+)(?=f)', s)]
def number(name): return numbers(re.search(r'\b' + name + r' = (-?[\d.]+f)', CODE).group(1))[0]
def point(name): return tuple(numbers(re.search(r'\b' + name + r' = new\(([^)]*)\)', CODE).group(1)))
def rows(name): return [numbers(q) for q in re.findall(r'new\[\] \{([^}]*)\}', CODE[CODE.index(' ' + name + ' ='):CODE.index(';', CODE.index(' ' + name + ' ='))])]
def pairs(way): return [tuple(way[i:i + 2]) for i in range(1, len(way) - 1, 2)]

OUTER, INNER, BAY, BEACH = number('Outer'), number('Inner'), point('Bay'), number('Beach'); SQUARE, SPAN = point('Square'), point('SquareSize'); RIM = numbers(CODE[CODE.index(' Rim ='):CODE.index(';', CODE.index(' Rim ='))]); HIGH, ENDS = number('WallHeight'), number('WallEnds')
rim = lambda x: RIM[0] + RIM[1] * math.sin(RIM[2] * x + RIM[3]) + RIM[4] * math.sin(RIM[5] * x)
ISLES, BROOK, STRAND = rows('Isles'), rows('Brook'), number('Strand')
def tube(x, y, a, b_): vx, vy = b_[0] - a[0], b_[1] - a[1]; t = max(0, min(1, ((x - a[0]) * vx + (y - a[1]) * vy) / (vx * vx + vy * vy or 1))); return math.hypot(x - a[0] - vx * t, y - a[1] - vy * t)
moon = lambda x, y: min(OUTER - math.hypot(x, y), math.hypot(x - BAY[0], y - BAY[1]) - INNER)
brook = lambda x, y: max(one[0] - tube(x, y, *q) for one in BROOK for q in zip(pairs(one), pairs(one)[1:]))
shore = lambda x, y: min(max([moon(x, y)] + [r - math.hypot(x - a, y - e) for a, e, r in ISLES]), -brook(x, y))


class Terrace(Terraces):
    """The one wall of the island, from the outer shore to the bay."""
    def __init__(s, g):
        s.high = round(HIGH * PPU); s.lanes = []; s.half = 0; line = []
        for i in range(g.W): x = (i + .5 - g.W / 2) / PPU; y = rim(x); line.append(round(g.at(x, y)[1]) if x < ENDS and max(shore(x, y), shore(x, y - HIGH)) > .1 else None)
        s.rims = [line]; s.flights = [((x) * PPU + g.W / 2, 0, w * PPU) for x, w in rows('Flights')]


def pawprint(u, v, k):
    """1 on the large pad, 2 on a toe, 0 beside the print; k is half its breadth."""
    u, v = u / k, v / k
    if (u / .62) ** 2 + ((v + .42 + abs(u) * .25) / .46) ** 2 < 1: return 1
    return 2 if any(((u - a) / .24) ** 2 + ((v - e) / .32) ** 2 < 1 for a, e in ((-.78, .12), (-.28, .52), (.28, .52), (.78, .12))) else 0


def isle():
    w, h = numbers(re.search(r'Painted = new\(([^)]*)\)', CODE).group(1))[2:]; g = Ground('Paw', round(w), round(h), 91, 0, 0); land = Terrace(g); decks = rows('Decks'); H, W = g.H, g.W
    # the shores wander a little; feet stay well inside of that
    wob = lambda t: .16 * math.sin(t * 9 + 1) + .12 * math.sin(t * 17) + .07 * math.sin(t * 41 + 2)
    def dry(d, at):
        d.polygon([at(math.cos(t) * (OUTER + wob(t)), math.sin(t) * (OUTER + wob(t))) for t in (q * math.tau / 720 for q in range(720))], fill=255); d.polygon([at(BAY[0] + math.cos(t) * (INNER + wob(t + 2)), BAY[1] + math.sin(t) * (INNER + wob(t + 2))) for t in (q * math.tau / 720 for q in range(720))], fill=0)
        for a, e, r in ISLES: d.polygon([at(a + math.cos(t) * (r + wob(t + a) * .6), e + math.sin(t) * (r + wob(t + a) * .6)) for t in (q * math.tau / 180 for q in range(180))], fill=255)
        for one in BROOK:
            pts = gr.curve(pairs(one), .1) if len(pairs(one)) > 2 else [(pairs(one)[0][0] + (pairs(one)[1][0] - pairs(one)[0][0]) * q / 20, pairs(one)[0][1]) for q in range(21)]
            for n, (x, y) in enumerate(pts): r = one[0] + .07 * math.sin(n * .5); (x0, y0), (x1, y1) = at(x - r, y + r), at(x + r, y - r); d.ellipse((x0, y0, x1, y1), fill=0)
    ground = g.mask(dry); sea = [-v for v in ground]; beach = BEACH * PPU; near = g.mask(lambda d, at: [d.ellipse((*at(a - r - 2, e + r + 2), *at(a + r + 2, e - r - 2)), fill=255) for a, e, r in ISLES]); strand = [STRAND * PPU if v > 0 else beach for v in near]
    streets = g.mask(lambda d, at: way(d, at, rows('Streets'))); lanes = g.mask(lambda d, at: way(d, at, rows('Lanes'))); yard = point('Yard')
    square_ = g.mask(lambda d, at: d.ellipse((*at(SQUARE[0] - SPAN[0], SQUARE[1] + SPAN[1]), *at(SQUARE[0] + SPAN[0], SQUARE[1] - SPAN[1])), fill=255))
    def sand(i, j, k, _):
        e = ground[k] - strand[k] + g.fine[k] * 5 + g.mid[k] * 6
        if e > 0: return float(e)
        hh = g.hash; v = 4.6 + g.mid[k] * .9 + g.big[k] * .5 + (hh[(i * 131 + j * 71) & 8191] - .5) * .7 + BAYER[j & 3][i & 3] * .6
        if math.sin(j * .42 + g.mid[k] * 4 + i * .02) > .86 and hh[((i // 4) * 57 + j * 211) & 8191] > .35: v -= .9
        if e > -4: v = 2.2
        dry_ = ground[k]
        if dry_ < 26: v -= 2.2 * (1 - max(0, dry_) / 26) + (.6 if dry_ < 9 else 0)
        return SAND[max(0, min(7, int(v)))]
    def square(i, j, k, e):
        """A ring of flagstones for every night of the moon, and in the middle, under the fountain, the print of a paw."""
        u, v = ((i - W / 2) / PPU - SQUARE[0]) / SPAN[0], ((H / 2 - j) / PPU - SQUARE[1]) / SPAN[1]; r = math.hypot(u, v); t = math.atan2(v, u); dust = .18 * g.hash[(i * 131 + j * 71) & 8191]
        if r > .93: return FLAG[1] if r < .945 else g.cobble(i, j, k, 99, COBBLE, rh=8)
        if .70 < r < .88:                                                       # sixteen moons, from new to full and back
            n = int(((t / math.tau) % 1) * 16); m = ((t / math.tau) % 1) * 16 - n - .5; a = m * math.tau / 16 * .79; e_ = r - .79; q = math.hypot(a, e_)
            if q < .068:
                full = 1 - abs(n - 8) / 8; side = 1 if n < 8 else -1; lit = (a * side) > (1 - 2 * full) * math.sqrt(max(0, .068 ** 2 - e_ ** 2)); return mixed((250, 226, 150) if lit else (64, 58, 84), (20, 14, 18), dust)
            if q < .082: return FLAG[0]
        if .885 < r < .90 or .68 < r < .695: return FLAG[1]
        c = g.cobble(i, j, k, 99, FLAG, rh=12)
        if c in FLAG[:2] and g.big[k] + g.mid[k] * .7 + g.fine[k] * .4 > -.1: return MEADOW[2 + int(g.hash[(i * 7 + j * 131) & 8191] * 4)]
        return c
    water = [v + (ground[k] < 0) * 0 for k, v in enumerate(sea)]
    im = gr.paint(g, water=[v - 26 for v in water], high=0, ways=streets, kind='cobble', lanes=lanes, low='sand', sand=sand, plaza=square_, square=square, shallow=70, rows=MEADOW)
    raked(g, im, yard); land.build(g, im, MEADOW); g.im = im
    px = im.load()
    for i, j, c in plaza_(g, point('Plaza'), point('PlazaSize')): px[i, j] = c
    piers = int(re.search(r'Piers = (\d+)', CODE).group(1))
    for n, one in enumerate(decks): boards(g, im, one, n == 0) if n < piers else wafers(g, im, one, n)
    free = lambda gap: lambda k: ground[k] > strand[k] + 5 and streets[k] < -gap and lanes[k] < -gap and square_[k] < -gap and land.free(g, k, gap) and g.open[k] == 1
    g.tufts(im, 2600, free(7), MEADOW); g.blossoms(im, 1900, free(11)); g.daisies(im, 6000, free(6)); g.pebbles(im, 500, lambda k: 14 < ground[k] < beach - 6); shells(g, im, ground, beach); g.save(im)
    # how far every point of the sea is from the beach, for WorldSea.shader: 40 is the waterline, one step a pixel, at half size
    far = Image.new('F', (W, H)); far.putdata(sea); far = far.resize((W // 2, H // 2), Image.BILINEAR); out = Image.new('L', far.size); out.putdata([max(0, min(255, round(v + 40))) for v in far.getdata()]); d = ImageDraw.Draw(out)
    for ax, ay, bx, by, half in decks:                                          # no surf runs over the boards
        long = math.dist((ax, ay), (bx, by)) or 1; ux, uy = (bx - ax) / long, (by - ay) / long; nx, ny = -uy * half, ux * half; e = .15
        four = [g.at(x, y) for x, y in ((ax - ux * e + nx, ay - uy * e + ny), (bx + ux * e + nx, by + uy * e + ny), (bx + ux * e - nx, by + uy * e - ny), (ax - ux * e - nx, ay - uy * e - ny))]
        for q in range(4): d.polygon([(x / 2, y / 2 + q) for x, y in four], fill=0)
    out.save(os.path.join(kit.OUT, 'Sea_Paw.png'), optimize=True); return im


def way(d, at, ways):
    for one in ways:
        r = one[0] * PPU / 2
        for x, y in gr.curve(pairs(one)): i, j = at(x, y); d.ellipse((i - r, j - r * .94, i + r, j + r * .94), fill=255)


def raked(g, im, at):
    """A court of raked sand between low stones, with seven rows in it."""
    px = im.load(); X, Y = g.at(*at); w, h = 37, 58
    for j in range(round(Y - h - 5), round(Y + h + 6)):
        for i in range(round(X - w - 5), round(X + w + 6)):
            k = j * g.W + i; u, v = abs(i - X), abs(j - Y); edge = max(u - w, v - h); corner = math.hypot(max(0, u - w + 7), max(0, v - h + 7)) - 7
            if corner > 5 or edge > 5: continue
            g.open[k] = 2; dice = g.hash[(i * 131 + j * 71) & 8191] - .5
            if corner > 0: n = (i + j) // 7 * 3; px[i, j] = WALL[max(1, min(7, int(5 + dice * 1.4 + (1 if corner < 2 else -1.6 if corner > 4 else 0) - (2.4 if (i + j) % 7 == 0 else 0))))]
            else: q = math.sin((j - Y) * .8 + math.sin((i - X) * .09) * 1.4); px[i, j] = SHELL[max(0, min(7, int(5.6 + dice * .7 - (1.3 if q > .55 else 0) - (1.4 if corner > -3 else 0))))]


def plaza_(g, at, span):
    """The plaza of the fish: rings of sugar tiles, petals between them, and in the middle the face of a cat."""
    sweet = [[gr.rgb(v) for v in q.split()] for q in ('7a4a58 b87a84 e8b4b8 f8d0d0 fde4e0 fff4ee', '3a6a66 6aa89a a4d8c6 c4ead8 dcf6ea f4fff8', '7a5a30 b89050 e8c884 f6dea6 fcecc4 fff8e2', '54487a 8a7cb4 bcaede d4caee e6def8 f8f4ff', '6a5850 a89484 dcccb8 eee2d0 f8f0e2 fffaf2')]
    ink, rose, dark_ = gr.rgb('4a2c3c'), gr.rgb('f09cac'), gr.rgb('6a4456')
    def lay(i, j, k):
        u, v = ((i - g.W / 2) / PPU - at[0]) / span[0], ((g.H / 2 - j) / PPU - at[1]) / span[1]; r = math.hypot(u, v); t = math.atan2(v, u) / math.tau % 1; dust = g.hash[(i * 131 + j * 71) & 8191] - .5; tile = lambda c, w: sweet[c][max(0, min(5, int(w + dust * .7)))]
        if r > .955: return tile(4, 1.2 if r > .985 or r < .965 else 4.4 - (1.6 if (t * 96) % 1 < .12 else 0))
        if r > .80: q = (t * 32) % 1; return tile(int(t * 32) % 2 * 4, 4.0 - (2.6 if q < .06 or r < .815 or r > .94 else 0) + (.8 if .06 < q < .2 else 0))
        if r > .42:                                                              # eight petals, and small diamonds between them
            q = (t * 8) % 1 - .5; h = (r - .42) / .38; w = .40 * math.sin(math.pi * min(1, h * .92 + .06)); c = (0, 1, 2, 3)[int(t * 8) % 4]
            if abs(q) < w: return tile(c, 4.2 - abs(q) / w * .9 - (2.4 if abs(abs(q) - w) < .035 else 0) + (.7 if abs(q) < .03 else 0))
            return tile(4, 3.6 - (1.6 if int(r * 34) % 3 == 0 or int(t * 128) % 4 == 0 else 0))
        x, y = u * 10, v * 10                                                    # the cat, 4 wide
        if abs(r - .42) < .012 or abs(r - .39) < .008: return ink
        ear = any(abs(x - s * 2.0) < 1.1 * (1 - max(0, y - 1.2) / 2.0) and 1.0 < y < 3.2 for s in (-1, 1)); face = (x / 3.1) ** 2 + ((y + .3) / 2.4) ** 2
        if face < 1 or ear:
            if any((x - s * 1.25) ** 2 / .22 + (y - .1) ** 2 / .42 < 1 for s in (-1, 1)) or x * x / .10 + (y + .75) ** 2 / .06 < 1: return ink
            if any((x - s * 2.1) ** 2 / .30 + (y + .9) ** 2 / .10 < 1 for s in (-1, 1)): return rose
            return tile(2, 4.6 - (2.6 if .90 < face < 1 and not ear else 0))
        return tile(3, 3.4 - (1.5 if int(t * 48) % 2 and r > .34 else 0))
    for j in range(round((g.H / 2 / PPU - at[1] - span[1]) * PPU) - 1, round((g.H / 2 / PPU - at[1] + span[1]) * PPU) + 2):
        for i in range(round((at[0] - span[0]) * PPU + g.W / 2) - 1, round((at[0] + span[0]) * PPU + g.W / 2) + 2):
            u, v = ((i - g.W / 2) / PPU - at[0]) / span[0], ((g.H / 2 - j) / PPU - at[1]) / span[1]
            if u * u + v * v < 1: k = j * g.W + i; g.open[k] = 0; yield i, j, lay(i, j, k)


SWEET = [[gr.rgb(v) for v in q.split()] for q in ('5a2e3c 9a5668 d88a9c f2b0bc fccdd2 ffe8e6', '5c4232 9a7a5c d6b890 eed8b4 faecd2 fffaec', '24504c 4a8a7e 80c4b2 a8e0cc cdf2e2 f0fff8', '6a5018 a88830 dcbc58 f4dc84 fdeeb0 fffbe0', '3e3060 6c5a9c a48ed0 c4b2e6 decff4 f8f2ff', '28446c 4c78a8 80aedc a8ceee cee6fa f4fcff')]
ICING = [gr.rgb(v) for v in '6a4450 b08c90 dcc4c0 f2e4dc fffaf4 ffffff'.split()]; ROCKS = [gr.rgb(v) for v in '6a1424 a82c3c d84c58 f07c80 fcb4b0'.split()]


def wafers(g, im, one, n_):
    """A bridge for whoever has a sweet tooth: planks of coloured wafer, icing along both sides, a rail of rock with a garland on it, and canes that stand in the water."""
    ax, ay, bx, by, half = one; px = im.load(); W, H = g.W, g.H; (x0, y0), (x1, y1) = g.at(ax, ay), g.at(bx, by); r = half * PPU + 3; n = math.hypot(x1 - x0, y1 - y0) or 1; ux, uy = (x1 - x0) / n, (y1 - y0) / n; far = r * 1.45; ends = r * .55
    local = lambda i, j: ((i + .5 - x0) * ux + (j + .5 - y0) * uy, (j + .5 - y0) * ux - (i + .5 - x0) * uy); inside = lambda a, e: max(-a - ends, a - n - ends, abs(e) - r)
    box = (int(min(x0, x1) - far - 3), int(max(x0, x1) + far + 4), int(min(y0, y1) - far - 3), int(max(y0, y1) + far + 30))
    # first what is under it: a shadow on the water, the canes, the icing that hangs over the front
    for i in range(box[0], box[1]):
        low = None
        for j in range(box[3] - 28, box[2], -1):
            if 0 <= i < W and 0 <= j < H and inside(*local(i, j)) < 0: low = j; break
        if low is None: continue
        wet = shore((i - W / 2) / PPU, (H / 2 - low) / PPU) < .15; post = wet and i % 34 < 7; long = 5 + round(3.4 * math.sin((i % 9) / 9 * math.pi))
        for t in range(1, 26 if post else 15):
            if low + t >= H: break
            c = px[i, low + t]
            if t <= long: px[i, low + t] = ICING[4 if t < 3 else 3 if t < long else 1]
            elif post: q = i % 34; px[i, low + t] = gr.rgb('4a2030') if q in (0, 6) else mixed((ROCKS[2] if (t + q) // 4 % 2 else ICING[3]), (30, 10, 40), .10 * q)
            elif wet: px[i, low + t] = mixed(c, (6, 22, 52), .42)
            elif t < long + 4: px[i, low + t] = mixed(c, (24, 20, 40), .34)
    for j in range(max(0, box[2]), min(H, box[3])):
        for i in range(max(0, box[0]), min(W, box[1])):
            a, e = local(i, j); past = inside(a, e)
            if past >= 0: continue
            k = j * W + i; g.open[k] = 0; dice = g.hash[(i * 131 + j * 71) & 8191] - .5; plank = math.floor((a + ends) / 9); f = (a + ends) - plank * 9; rows_ = SWEET[(plank + n_ * 2) % 6]; up = math.sin(max(0, min(1, (a + ends) / (n + 2 * ends))) * math.pi); v = 3.0 + up * .9 - abs(e) / r * .5 + dice * .5
            if f < 1: v = .6
            elif f < 2.2: v += 1.2
            elif f > 7.8: v -= 1.1
            grid = (int(e + 60) % 7 == 0 or int(f) == 5) and 2 < f < 8 and abs(e) < r - 7
            if grid: v -= .8
            c = rows_[max(0, min(5, int(v)))]; rim_ = r - abs(e)
            if rim_ < 6.4: wave = 5.2 + 1.2 * math.sin(a * .7); c = ICING[0 if rim_ < 1 else 5 if rim_ < 3 else 4 if rim_ < wave - 1 else 2 if rim_ < wave else 0] if rim_ < wave else c
            px[i, j] = c
    rail(px, W, H, (x0, y0), (ux, uy), n, ends, r - 1.6)


def rail(px, W, H, at, along, n, ends, r, ink=None, light_=None, red=None, knob=((255, 240, 176), (246, 196, 92), (206, 140, 60)), sides=(-1, 1)):
    """Posts, a stick of rock from one to the next, and a garland on it."""
    (x0, y0), (ux, uy) = at, along; ink, light_, red = ink or gr.rgb('5a2438'), light_ or ICING, red or ROCKS; count = max(2, round((n + ends) / 23)); steps_ = [(q / count) * (n + ends * 1.2) - ends * .6 for q in range(count + 1)]
    for s in sorted(sides, key=lambda s: s * ux):
        side = lambda a: (x0 + ux * a - uy * s * r, y0 + uy * a + ux * s * r); front = s * ux > .3; rise = 6 if front else 11
        for q in range(count):
            a0, a1 = steps_[q], steps_[q + 1]; m = max(4, round(a1 - a0))
            for z in range(m * 2 + 1):
                t = z / (m * 2); x, y = side(a0 + (a1 - a0) * t); y -= rise - 1; sag = 4 * math.sin(math.pi * t) * (.6 if front else 1)
                for w in range(-1, 2): put(px, W, H, x + (w if abs(ux) < .5 else 0), y + (w if abs(ux) >= .5 else 0), ink if w == 1 else red[3] if int(z / 5) % 2 else light_[5 if w < 0 else 4])
                if z % 3 == 0: put(px, W, H, x, y + 2 + sag, LEAVES[(z // 3) % 3])
                if z % 9 == 4: [put(px, W, H, x + p, y + 2 + sag + o_, BLOOM[(z // 9 + q) % 4] if (p, o_) != (0, 0) else (255, 244, 170)) for p, o_ in ((0, 0), (1, 0), (-1, 0), (0, 1), (0, -1))]
        for a in steps_:
            x, y = side(a); x, y = round(x), round(y)
            for t in range(-1, rise + 1):
                for w in range(-2, 3): put(px, W, H, x + w, y - t, ink if abs(w) == 2 or t == -1 else red[2 + (w < 0)] if (t + w) // 3 % 2 else light_[4 if w < 1 else 2])
            [put(px, W, H, x + p, y - rise - 2 + o_, ink if p * p + o_ * o_ > 7 else knob[0] if p + o_ < -1 else knob[1] if p + o_ < 2 else knob[2]) for p in range(-3, 4) for o_ in range(-3, 4) if p * p + o_ * o_ < 11]


LEAVES = [gr.rgb(v) for v in ('3c7a48', '5aa05c', '82c474')]; BLOOM = [gr.rgb(v) for v in ('f8a0b4', 'fff4ea', 'c8a8f0', 'f8d468')]
def put(px, W, H, x, y, c):
    x, y = round(x), round(y)
    if 0 <= x < W and 0 <= y < H: px[x, y] = c


CARPET = [gr.rgb(v) for v in ('5c1828', '7e2434', 'a03444', 'b84654', 'd06268')]
def boards(g, im, one, carpet=False):
    """Planks across a way on posts, with a beam along each side; where it ends in the water one sees the posts."""
    ax, ay, bx, by, half = one; px = im.load(); W, H = g.W, g.H; (x0, y0), (x1, y1) = g.at(ax, ay), g.at(bx, by); r = half * PPU; n = math.hypot(x1 - x0, y1 - y0) or 1; ux, uy = (x1 - x0) / n, (y1 - y0) / n; oak = [gr.rgb(q) for q in ('24140f', '442617', '6b4022', '8a562e', 'a86f3e', 'c48c54', 'dcaa70', 'f0cb94')]
    far = r * 1.45                                                         # the corners of a pier that lies aslant
    for j in range(int(min(y0, y1) - far - 3), int(max(y0, y1) + far + 26)):
        for i in range(int(min(x0, x1) - far - 3), int(max(x0, x1) + far + 4)):
            if not (0 <= i < W and 0 <= j < H): continue
            a, e = (i + .5 - x0) * ux + (j + .5 - y0) * uy, (j + .5 - y0) * ux - (i + .5 - x0) * uy; past = max(-a - r, a - n - r, abs(e) - r); k = j * W + i; dice = g.hash[(i * 131 + j * 71) & 8191] - .5
            if past < 0:
                g.open[k] = 0; plank = math.floor((a + r) / 8); f = (a + r) - plank * 8; tone = g.hash[(plank * 37 + round(ax * 7) * 11) & 8191]; v = 4.3 + (tone - .5) * 1.9 + dice * .8 + (g.hash[(int(e) // 6 * 29 + plank * 131) & 8191] - .5) * .9
                if f < 1: v = .8
                elif f < 2: v += .8
                if r - abs(e) < 5: v = 3.0 + dice * .6 + (1.6 if (r - e if e > 0 else r + e) < 2 and e < 0 else 0) - (2 if 4 < r - abs(e) else 0)
                elif abs(r - abs(e) - 8) < 1 and 3 < f < 5: v = 1.2
                if past > -1.3: v = .5
                px[i, j] = oak[max(0, min(7, int(v)))]
                if carpet and abs(e) < 13 and past < -r * .2:                    # a runner of red with a gold hem, and prints on it
                    q = ((a + r) % 44) - 22; far_ = abs(e); toe = pawprint(e / 6.4, q / 6.4, 1.0) if abs(q) < 9 and far_ < 8 else 0; w = 3 + dice * .8 + (.5 if e < 0 else 0) - (.8 if f < 1 else 0)
                    px[i, j] = (90, 40, 30) if far_ > 12 else gr.rgb(('b8862c', 'e4b84c', 'fae08a')[1 + (e < 0)]) if far_ > 10.4 else gr.rgb('f6d47c') if toe else CARPET[max(0, min(4, int(w)))]
    if carpet: OAK_ = [gr.rgb(v) for v in ('6b4022', '8a562e', 'a86f3e', 'c48c54', 'dcaa70', 'f0cb94')]; rail(px, W, H, (x0, y0), (ux, uy), n, r * .3, r - 1, gr.rgb('24140f'), OAK_, OAK_, sides=(-1,))
    # the front of the boards, and their posts in the water
    for i in range(int(min(x0, x1) - far), int(max(x0, x1) + far) + 1):
        low = None
        for j in range(int(max(y0, y1) + far + 2), int(min(y0, y1) - far) - 3, -1):
            a, e = (i + .5 - x0) * ux + (j + .5 - y0) * uy, (j + .5 - y0) * ux - (i + .5 - x0) * uy
            if max(-a - r, a - n - r, abs(e) - r) < 0: low = j; break
        if low is None or shore((i - W / 2) / PPU, (H / 2 - low) / PPU) > .2: continue
        post = i % 38 < 6
        for t in range(1, 20 if post else 9):
            if low + t < H: c = px[i, low + t]; px[i, low + t] = oak[max(0, 3 - (i % 38) // 2 - (t > 14))] if post else oak[1 if t < 6 else 0] if t < 7 else mixed(c, (0, 10, 20), .5)


def shells(g, im, ground, beach):
    """Shells, starfish and prints of paws along the waterline."""
    d = ImageDraw.Draw(im); dice = random.Random(12); n = 0
    while n < 230:
        i, j = dice.randrange(10, g.W - 10), dice.randrange(10, g.H - 10); v = ground[j * g.W + i]
        if not 9 < v < beach - 5: continue
        n += 1; what = dice.random()
        if what < .45:
            for a, e in ((-2, 0), (0, -2), (2, 0)): d.point((i + a, j + e), fill='#9a6c3e')
            d.rectangle((i - 1, j + 1, i + 1, j + 2), fill='#9a6c3e'); turn = dice.choice((-5, 5)); [d.point((i + turn + a, j - 7 + e), fill='#9a6c3e') for a, e in ((-2, 0), (0, -2), (2, 0))]; d.rectangle((i + turn - 1, j - 6, i + turn + 1, j - 5), fill='#9a6c3e')
        elif what < .8: c = dice.choice(('#fff4e2', '#f6c9b0', '#e8b4c4')); d.ellipse((i - 2, j - 1, i + 2, j + 2), fill='#8a5a3a'); d.ellipse((i - 2, j - 2, i + 1, j + 1), fill=c)
        else: [d.line((i, j, i + 4 * math.cos(t), j + 3.4 * math.sin(t)), fill='#c8563a', width=2) for t in (-math.pi / 2 + q * math.tau / 5 for q in range(5))]; d.point((i, j), fill='#f0a070')


if __name__ == '__main__': isle()
