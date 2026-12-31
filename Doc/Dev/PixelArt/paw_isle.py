"""The ground of Pawprint Harbor: an island in the shape of a crescent moon, painted with the same grass, walls and sand as the main town
(grounds.py). Whatever one walks on is sweet: streets of iced biscuit, lanes of pink sugar between gumdrops, steps of layer cake, bridges of wafer. Shores, streets, steps and places are read from Assets/Scripts/Pawprint/PawMap.cs.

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
    w, h = numbers(re.search(r'Painted = new\(([^)]*)\)', CODE).group(1))[2:]; g = Sweet('Paw', round(w), round(h), 91, 0, 0); land = Terrace(g); decks = rows('Decks'); H, W = g.H, g.W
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
    streets = [min(s, 7 - q) for s, q in zip(streets, square_)]; g.meets = {'street': (lanes, square_), 'lane': (streets, square_)}   # where two ways meet there is no icing between them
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
        if r > .93: return LILY[1] if r < .945 else ICING[4 if r < .965 else 5] if r < .985 or streets[k] > -4 or lanes[k] > -4 else ICING[2]
        if .70 < r < .88:                                                       # sixteen moons, from new to full and back
            n = int(((t / math.tau) % 1) * 16); m = ((t / math.tau) % 1) * 16 - n - .5; a = m * math.tau / 16 * .79; e_ = r - .79; q = math.hypot(a, e_)
            if q < .068:
                full = 1 - abs(n - 8) / 8; side = 1 if n < 8 else -1; lit = (a * side) > (1 - 2 * full) * math.sqrt(max(0, .068 ** 2 - e_ ** 2)); return mixed((250, 226, 150) if lit else (64, 58, 84), (20, 14, 18), dust)
            if q < .082: return LILY[0]
        if .885 < r < .90 or .68 < r < .695: return LILY[1]
        return Ground.cobble(g, i, j, k, 99, LILY if r > .5 else ROSY, rh=12)
    water = [v + (ground[k] < 0) * 0 for k, v in enumerate(sea)]
    im = gr.paint(g, water=[v - 26 for v in water], high=0, ways=streets, kind='cobble', lanes=lanes, low='sand', sand=sand, plaza=square_, square=square, shallow=70, rows=MEADOW)
    raked(g, im, yard); land.build(g, im, MEADOW); g.im = im
    for x, wall, w in land.flights: cakes(g, im, round(x - w / 2), round(x + w / 2), land.rims[wall][round(x)], land.high)
    gumdrops(g, im, rows('Lanes'), lambda k: lanes[k] < 3.5 and streets[k] < -4 and square_[k] < -4 and land.free(g, k, 6))
    px = im.load()
    for i, j, c in plaza_(g, point('Plaza'), point('PlazaSize')): px[i, j] = c
    piers = int(re.search(r'Piers = (\d+)', CODE).group(1)); taste = {0: (0, 1), 1: (0, 1), 2: (4, 5, 1), 3: (4, 5, 1), 4: (4, 5, 1), 5: (2, 1), 6: None}
    for n, one in enumerate(decks): wafers(g, im, one, n, decks, taste.get(n), n < piers, n == 0)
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


def wafers(g, im, one, n_, decks, taste=None, pier=False, carpet=False):
    """A bridge for whoever has a sweet tooth: planks of coloured wafer, icing along both sides, a rail of rock with a garland on it, and canes that stand in the water.
    A pier reaches as far beyond its ends as it is wide, and has no rail but the one behind the carpet. Where two of them meet there is neither icing nor rail."""
    ax, ay, bx, by, half = one; px = im.load(); W, H = g.W, g.H; (x0, y0), (x1, y1) = g.at(ax, ay), g.at(bx, by); r = half * PPU + 3; n = math.hypot(x1 - x0, y1 - y0) or 1; ux, uy = (x1 - x0) / n, (y1 - y0) / n; far = r * 1.45; ends = r - 3 if pier else r * .55; taste = taste or range(6)
    local = lambda i, j: ((i + .5 - x0) * ux + (j + .5 - y0) * uy, (j + .5 - y0) * ux - (i + .5 - x0) * uy); inside = lambda a, e: max(-a - ends, a - n - ends, abs(e) - r)
    def met(i, j, gap=4):                                                            # on another one of them
        for m, q in enumerate(decks):
            if m == n_: continue
            (u0, v0), (u1, v1) = g.at(*q[:2]), g.at(*q[2:4]); long = math.hypot(u1 - u0, v1 - v0) or 1; a, e = (u1 - u0) / long, (v1 - v0) / long; w = q[4] * PPU + 3; s, t = (i + .5 - u0) * a + (j + .5 - v0) * e, (j + .5 - v0) * a - (i + .5 - u0) * e; z = w - 3 if m < piers_ else w * .55
            if max(-s - z, s - long - z, abs(t) - w) < -gap: return True
        return False
    piers_ = int(re.search(r'Piers = (\d+)', CODE).group(1))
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
            if met(i, low + t, 0): break
            c = px[i, low + t]
            if t <= long: px[i, low + t] = ICING[4 if t < 3 else 3 if t < long else 1]
            elif post: q = i % 34; px[i, low + t] = gr.rgb('4a2030') if q in (0, 6) else mixed((ROCKS[2] if (t + q) // 4 % 2 else ICING[3]), (30, 10, 40), .10 * q)
            elif wet: px[i, low + t] = mixed(c, (6, 22, 52), .42)
            elif t < long + 4: px[i, low + t] = mixed(c, (24, 20, 40), .34)
    for j in range(max(0, box[2]), min(H, box[3])):
        for i in range(max(0, box[0]), min(W, box[1])):
            a, e = local(i, j); past = inside(a, e)
            if past >= 0: continue
            k = j * W + i; g.open[k] = 0; dice = g.hash[(i * 131 + j * 71) & 8191] - .5; plank = math.floor((a + ends) / 9); f = (a + ends) - plank * 9; rows_ = SWEET[taste[(plank + n_ * 2) % len(taste)]]; up = math.sin(max(0, min(1, (a + ends) / (n + 2 * ends))) * math.pi); v = 3.0 + up * .9 - abs(e) / r * .5 + dice * .5
            if f < 1: v = .6
            elif f < 2.2: v += 1.2
            elif f > 7.8: v -= 1.1
            grid = (int(e + 60) % 7 == 0 or int(f) == 5) and 2 < f < 8 and abs(e) < r - 7
            if grid: v -= .8
            c = rows_[max(0, min(5, int(v)))]; rim_ = r - abs(e)
            if rim_ < 6.4 and not met(i, j): wave = 5.2 + 1.2 * math.sin(a * .7); c = ICING[0 if rim_ < 1 else 5 if rim_ < 3 else 4 if rim_ < wave - 1 else 2 if rim_ < wave else 0] if rim_ < wave else c
            if carpet and abs(e) < 14 and -ends * .5 < a < n:                    # a runner of strawberry with a hem of gold, and prints on it
                q = (a % 44) - 22; far_ = abs(e); toe = pawprint(e / 6.4, q / 6.4, 1.0) if abs(q) < 9 and far_ < 8 else 0; w = 3 + dice * .8 + (.5 if e < 0 else 0) - (.8 if f < 1 else 0)
                c = (120, 48, 60) if far_ > 13 else gr.rgb(('c89038', 'f0c45c', 'fce498')[1 + (e < 0)]) if far_ > 11 else gr.rgb('fff0dc') if toe else CARPET[max(0, min(4, int(w)))]
            px[i, j] = c
    if not pier or carpet: rail(px, W, H, (x0, y0), (ux, uy), n, ends, r - 1.6, sides=(-1,) if carpet else (-1, 1), met=met)


def rail(px, W, H, at, along, n, ends, r, ink=None, light_=None, red=None, knob=((255, 240, 176), (246, 196, 92), (206, 140, 60)), sides=(-1, 1), met=lambda i, j, gap: False):
    """Posts, a stick of rock from one to the next, and a garland on it."""
    (x0, y0), (ux, uy) = at, along; ink, light_, red = ink or gr.rgb('5a2438'), light_ or ICING, red or ROCKS; count = max(2, round((n + ends) / 23)); steps_ = [(q / count) * (n + ends * 1.2) - ends * .6 for q in range(count + 1)]
    for s in sorted(sides, key=lambda s: s * ux):
        side = lambda a: (x0 + ux * a - uy * s * r, y0 + uy * a + ux * s * r); front = s * ux > .3; rise = 6 if front else 11
        for q in range(count):
            a0, a1 = steps_[q], steps_[q + 1]
            if met(*side(a0), 0) or met(*side(a1), 0): continue
            m = max(4, round(a1 - a0))
            for z in range(m * 2 + 1):
                t = z / (m * 2); x, y = side(a0 + (a1 - a0) * t); y -= rise - 1; sag = 4 * math.sin(math.pi * t) * (.6 if front else 1)
                for w in range(-1, 2): put(px, W, H, x + (w if abs(ux) < .5 else 0), y + (w if abs(ux) >= .5 else 0), ink if w == 1 else red[3] if int(z / 5) % 2 else light_[5 if w < 0 else 4])
                if z % 3 == 0: put(px, W, H, x, y + 2 + sag, LEAVES[(z // 3) % 3])
                if z % 9 == 4: [put(px, W, H, x + p, y + 2 + sag + o_, BLOOM[(z // 9 + q) % 4] if (p, o_) != (0, 0) else (255, 244, 170)) for p, o_ in ((0, 0), (1, 0), (-1, 0), (0, 1), (0, -1))]
        for a in steps_:
            x, y = side(a); x, y = round(x), round(y)
            if met(x, y, 0): continue
            for t in range(-1, rise + 1):
                for w in range(-2, 3): put(px, W, H, x + w, y - t, ink if abs(w) == 2 or t == -1 else red[2 + (w < 0)] if (t + w) // 3 % 2 else light_[4 if w < 1 else 2])
            [put(px, W, H, x + p, y - rise - 2 + o_, ink if p * p + o_ * o_ > 7 else knob[0] if p + o_ < -1 else knob[1] if p + o_ < 2 else knob[2]) for p in range(-3, 4) for o_ in range(-3, 4) if p * p + o_ * o_ < 11]


LEAVES = [gr.rgb(v) for v in ('3c7a48', '5aa05c', '82c474')]; BLOOM = [gr.rgb(v) for v in ('f8a0b4', 'fff4ea', 'c8a8f0', 'f8d468')]
def put(px, W, H, x, y, c):
    x, y = round(x), round(y)
    if 0 <= x < W and 0 <= y < H: px[x, y] = c


CARPET = [gr.rgb(v) for v in ('8a2440', 'b83c58', 'd85870', 'ec7888', 'f8a0a8')]
LILY = [gr.rgb(v) for v in '3c2c54 6c5688 9a84b8 b8a4d2 cebce2 e0d2ee eee6f8 faf6ff'.split()]; ROSY = [gr.rgb(v) for v in '5c3448 946078 c890a4 e0b0c0 eec8d2 f8dce2 fdecee fff8f6'.split()]
SUGAR = [gr.rgb(v) for v in 'a8707c d09aa0 e6b8b8 f2cec8 f8dcd2 fce8de fff2ea ffffff'.split()]; STREWN = [gr.rgb(v) for v in 'f0688c 58bca8 f4c850 9a80dc 68a8e8 ffffff'.split()]; COCOA = [gr.rgb(v) for v in '4a2830 7a4a48 a0706a'.split()]


class Sweet(Ground):
    """The ground of the main town, but whatever is paved here can be eaten."""
    meets = {}
    def alone(s, kind, k): return all(q[k] < -5 for q in s.meets[kind])

    def cobble(s, i, j, k, e, rows_=COBBLE, up=0.0, rh=10, wrap=0):
        """Biscuits of five colours in rows, with cocoa between them and icing along both sides."""
        h = s.hash; e += 1.5
        if e < 8 and s.alone('street', k):
            wave = 5.4 + 1.5 * math.sin(i * .62) * math.cos(j * .54)
            if e < 1.1: return COCOA[1]
            if e < wave: return STREWN[int(h[(i * 53 + j * 97) & 8191] * 5)] if h[(i // 2 * 131 + j // 2 * 71) & 8191] > .955 and 2 < e < wave - 1 else ICING[5 if e < 3.2 else 4 if e < wave - 1.2 else 3]
            if e < wave + 1: return ICING[1]
        rh = 11; r = j // rh; q = i + int(h[(r * 37) & 8191] * 40); run = q // 60; lx = q - run * 60; cuts = [0]
        while cuts[-1] < 60: cuts.append(cuts[-1] + 13 + int(h[(r * 91 + run * 17 + len(cuts) * 7) & 8191] * 8))
        if 60 - cuts[-2] < 8: cuts.pop(-2)
        n = 0
        while n + 1 < len(cuts) and lx >= cuts[n + 1]: n += 1
        a, z = cuts[n], min(60, cuts[n + 1]); x, y = lx - a, j - r * rh; w = z - a; dice = h[(r * 53 + run * 29 + n * 313) & 8191]; ramp_ = SWEET[(1, 0, 1, 3, 2, 0, 1, 4, 1, 2)[int(dice * 10)]]
        if x == 0 or y == rh - 1: return COCOA[1 if s.fine[k] < .25 else 2]
        if (x in (1, w - 1)) and y in (0, rh - 2): return COCOA[2]                      # round corners
        v = 3.7 + (h[(r * 11 + run * 71 + n * 7) & 8191] - .5) * .7 + s.mid[k] * .35 + (h[(i * 131 + j * 71) & 8191] - .5) * .5
        if y == 0 or x == 1: v += 1.0
        elif y == rh - 2 or x == w - 1: v -= 1.3
        elif dice * 10 % 1 > .86 and w > 14 and pawprint((x - w / 2) / 3.4, (4.6 - y) / 3.4, 1.0): v -= 1.6         # now and then somebody has left a print in the dough
        elif dice * 10 % 1 < .5 and y in (3, 6) and x % 4 == 2 and 2 < x < w - 2: v -= 1.1                            # the holes of a biscuit
        return ramp_[max(1, min(5, int(v)))]

    def dirt(s, i, j, k, e, rows_=SAND, up=0.0):
        """Pink sugar with hundreds and thousands on it."""
        h = s.hash; g = h[(i * 131 + j * 71) & 8191] - .5; v = 4.4 + s.mid[k] * .7 + s.fine[k] * .5 + g * .9 + BAYER[j & 3][i & 3] * .5
        if e < 2 and s.alone('lane', k): return SUGAR[0 if e < 1 else 1]
        if e < 6 and s.alone('lane', k): v -= .9
        bit = h[(i // 3 * 57 + j // 2 * 211) & 8191]
        if bit > .965 and e > 4: return STREWN[int(bit * 1e4) % 6] if (i % 3 < 2 if bit * 1e5 % 1 > .5 else j % 2 == 0) else SUGAR[3]
        return SUGAR[max(2, min(7, int(v)))]


def gumdrops(g, im, lanes_, free):
    """Along both sides of the lanes, one beside the other, never two of a colour."""
    px = im.load(); put_ = lambda x, y, c: put(px, g.W, g.H, x, y, c)
    for m, one in enumerate(lanes_):
        r = one[0] * PPU + 1.5; line = gr.curve(pairs(one), .05); past = 0.0; n = m
        for (x0, y0), (x1, y1) in zip(line, line[1:]):
            past += math.dist((x0, y0), (x1, y1)) * PPU
            if past < 11: continue
            past = 0.0; n += 1; long = math.dist((x0, y0), (x1, y1)); ux, uy = (x1 - x0) / long, (y1 - y0) / long
            for s in (-1, 1):
                i, j = g.at(x0, y0); i, j = round(i - uy * s * r), round(j - ux * s * r); k = j * g.W + i
                if not (4 < i < g.W - 5 and 4 < j < g.H - 5 and free(k)): continue
                ramp_ = SWEET[(0, 2, 3, 4, 5)[(n * 2 + (s > 0)) % 5]]
                for a, e in ((a, e) for a in range(-3, 4) for e in range(-4, 3)):
                    q = (a / 3.4) ** 2 + ((e + .5) / (3.6 if e < 0 else 2.6)) ** 2
                    if q < 1: put_(i + a, j + e, ramp_[0] if q > .62 else ramp_[max(1, min(5, int(3.1 - a * .5 - e * .55)))])
                put_(i - 1, j - 2, (255, 255, 255)); [put_(i + a, j + 3, (44, 52, 40)) for a in range(-2, 4)]


def cakes(g, im, a, z, top, high):
    """The steps through the wall: one layer of cake above the other, between two banks of icing with a cane at each end."""
    px = im.load(); h = g.hash; W = g.W; foot = top + high + 8; edge = 8; sponge = SWEET[1]
    for j in range(top - 5, foot):
        s, y = divmod(j - top + 5, 7)
        for i in range(a, z):
            near = min(i - a, z - 1 - i); dust = h[(i * 131 + j * 71) & 8191] - .5; layer = SWEET[(0, 1, 2, 1, 4, 1, 3, 1)[s % 8]]; wave = 4.4 + 1.0 * math.sin(i * .7 + s * 2)
            g.open[j * W + i] = 0; g.upright[j * W + i] = 1 if y >= 4 or near < edge else 0
            if near < edge:
                side = i - a if i - a < edge else z - 1 - i; px[i, j] = COCOA[0] if side in (0, edge - 1) else ICING[5 if side < 3 else 4 if side < 5 else 3] if (j + side // 2) % 12 > 2 else STREWN[(j // 12 + (i > a + edge)) % 5]
            elif y < wave: px[i, j] = layer[max(2, min(5, int(4.2 + (1 if y == 0 else 0) + dust * .8 - (1.2 if i - a < edge + 4 else 0))))]
            else: px[i, j] = COCOA[1] if y == 6 else sponge[max(0, min(5, int(2.2 + dust)))]
    for x in (a + 3, z - 4):
        for y in (top - 2, foot + 2):
            for t in range(0, 19):
                for w in range(-7, 8):
                    q = abs(w); px[x + w, y - t] = COCOA[0] if q == 7 or t in (0, 18) else ROCKS[3 if w < -2 else 2 if w < 4 else 1] if (t + w) // 4 % 2 else ICING[5 if w < -2 else 4 if w < 3 else 2]; g.upright[(y - t) * W + x + w] = 1
            for e in range(-7, 8):
                for w in range(-7, 8):
                    q = w * w + e * e
                    if q < 50: px[x + w, y - 24 + e] = COCOA[0] if q > 34 else SWEET[3][max(1, min(5, int(3.8 - w * .3 - e * .32)))] if (w + 2) ** 2 + (e + 3) ** 2 > 3 else (255, 255, 255); g.upright[(y - 24 + e) * W + x + w] = 1


def shells(g, im, ground, beach):
    """Shells, starfish and prints of paws along the waterline."""
    d = ImageDraw.Draw(im); dice = random.Random(12); n = 0
    while n < 230:
        i, j = dice.randrange(10, g.W - 10), dice.randrange(10, g.H - 10); v = ground[j * g.W + i]
        if not 9 < v < beach - 5 or g.open[j * g.W + i] != 2: continue
        n += 1; what = dice.random()
        if what < .45:
            for a, e in ((-2, 0), (0, -2), (2, 0)): d.point((i + a, j + e), fill='#9a6c3e')
            d.rectangle((i - 1, j + 1, i + 1, j + 2), fill='#9a6c3e'); turn = dice.choice((-5, 5)); [d.point((i + turn + a, j - 7 + e), fill='#9a6c3e') for a, e in ((-2, 0), (0, -2), (2, 0))]; d.rectangle((i + turn - 1, j - 6, i + turn + 1, j - 5), fill='#9a6c3e')
        elif what < .8: c = dice.choice(('#fff4e2', '#f6c9b0', '#e8b4c4')); d.ellipse((i - 2, j - 1, i + 2, j + 2), fill='#8a5a3a'); d.ellipse((i - 2, j - 2, i + 1, j + 1), fill=c)
        else: [d.line((i, j, i + 4 * math.cos(t), j + 3.4 * math.sin(t)), fill='#c8563a', width=2) for t in (-math.pi / 2 + q * math.tau / 5 for q in range(5))]; d.point((i, j), fill='#f0a070')


if __name__ == '__main__': isle()
