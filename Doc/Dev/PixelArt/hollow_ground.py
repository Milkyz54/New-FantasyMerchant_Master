"""The ground of Plumhollow and the bridges over its river. Reads houses, streets, water and places from Assets/Scripts/Plumhollow/PlumMap.cs.

    python3 hollow_ground.py            writes Ground_Hollow.png (2688 x 1608: the town, and 16 units of mist east of it) and Road_Hollow.png, the piece of it that is laid over the mist once the road is open
    python3 hollow_ground.py look FILE  a small one to look at
Bridges (pictures g_*) are pieces of their own, because boats go under them; hollow_pack.py puts them into a sheet."""
import ctypes, math, multiprocessing, os, random, re, sys
from PIL import Image, ImageDraw
import kit, hollow as z, hollow_town
from kit import b, begin, keep, l, lamp, o, poly
from forge import _load
from hollow import BLUE, DARKWOOD, GILT, GLOW, JADE, MARBLE, RED, ROSE, STONE, WHITE, blossom, hexa, put

HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.normpath(os.path.join(HERE, '../../..')); OUT = os.path.join(ROOT, 'Assets/Resources/PixelArt')
CODE = open(os.path.join(ROOT, 'Assets/Scripts/Plumhollow/PlumMap.cs'), encoding='utf-8').read(); num = r'(-?[\d.]+)f?'
def spot(name): return tuple(map(float, re.search(r'\b' + name + r' = new\(' + num + ', ' + num + r'\)', CODE).groups()))
def one(name): return float(re.search(r'\b' + name + r' = ' + num, CODE).group(1))
def rows(name, n):
    text = re.search(r'float\[\]\[\] ' + name + r' =\s*\{(.*?)\n        \};', CODE, re.S).group(1); return [tuple(map(float, q)) for q in re.findall(r'new\[\] \{ ' + ', '.join([num] * n) + r' \}', text)]
def standing(kinds): return [(a, float(x), float(y)) for a, x, y in re.findall(r'new\("(' + kinds + r')", ' + num + ', ' + num + r'(?:, [\d.]+f)?\)', CODE)]
X0, Y0, WIDE, HIGH = map(float, re.search(r'Painted = new\(' + ', '.join([num] * 4) + r'\)', CODE).groups()); Y1 = Y0 + HIGH; TOWN = WIDE; WIDE += one('Beyond')
LOST = [tuple(map(float, q)) for q in re.findall(r'new\(' + num + ', ' + num + r'\)', re.search(r'\[\] Lost =\s*\{(.*?)\};', CODE, re.S).group(1))]
ROOM = dict(p_plum0=1.5, p_plum1=1.2, p_plum2=.85, p_pine0=1.6, p_pine1=1.4, p_bamboo0=1.45, p_bamboo1=1.15, p_bush0=.65, p_bush1=.85, p_bush2=1.05, p_rock0=1.6, p_rock1=1.3, p_rock2=1.7, p_rock3=1.05)     # how large the bed of a plant is where the ground is paved
STREETS, BROOKS, POOLS, DECKS, BEDS = rows('Streets', 5), rows('Brooks', 5), rows('Pools', 4), rows('Decks', 4), rows('Beds', 4)


class Seg(ctypes.Structure): _fields_ = [(n, ctypes.c_float) for n in ('x0', 'y0', 'x1', 'y1', 'h')]
class House(ctypes.Structure): _fields_ = [(n, ctypes.c_float) for n in ('x', 'y', 'w')]
F = ctypes.c_float
class Map(ctypes.Structure):
    _fields_ = [('X0', F), ('Y1', F), ('ppu', F), ('W', ctypes.c_int), ('H', ctypes.c_int), ('ring', F * 6), ('lake', F * 5), ('square', F * 4), ('court', F * 4), ('garden', F * 4), ('pagoda', F * 3)] + \
               [q for n, t in (('street', Seg), ('brook', Seg), ('pool', F), ('bed', Seg), ('house', House), ('tree', F), ('deck', Seg), ('planter', F)) for q in ((n, ctypes.POINTER(t)), (n + 's', ctypes.c_int))] + [('mist', F), ('open', ctypes.c_int)]


def feet():
    """How wide every house stands on the ground."""
    kit.parts.clear(); [f() for f in hollow_town.HOUSES.values()]; out = {}
    for n, p in kit.parts.items(): im, px, py = p[0], p[1], p[2]; box = im.crop((0, max(0, int(py) - 26), im.width, int(py))).getbbox(); out[n] = ((box[2] - box[0]) / 24, ((box[0] + box[2]) / 2 - px) / 24) if box else (0, 0)
    kit.parts.clear(); kit.lamps.clear(); return out


def inside(x, y):
    """On the paved island in the middle of the ring of water."""
    (cx, cy), (hx, hy) = spot('River'), spot('RiverHalf'); return abs(x - cx) < hx - 2.2 and abs(y - cy) < hy - 2.2


def the_map(ppu, open_=False):
    m = Map(); m.mist, m.open = spot('Last')[0] + 1.2, open_; m.X0, m.Y1, m.ppu, m.W, m.H = X0, Y1, ppu, round(WIDE * ppu), round(HIGH * ppu)
    m.ring = (F * 6)(*spot('River'), *spot('RiverHalf'), one('RiverCorner'), one('RiverBreadth')); m.lake = (F * 5)(*spot('Lake'), *spot('LakeHalf'), one('LakeCorner')); m.square = (F * 4)(*spot('Square'), *spot('SquareHalf')); m.court = (F * 4)(*spot('Court'), *spot('CourtHalf'))
    m.garden = (F * 4)(*spot('Garden'), 4.4, 2.5); m.pagoda = (F * 3)(*spot('Pagoda'), 3.4)
    segs = lambda r, n: (Seg * len(r))(*(Seg(*(q + (0,) * (5 - n))) for q in r)); m.street, m.streets = segs(STREETS, 5), len(STREETS); m.brook, m.brooks = segs(BROOKS, 5), len(BROOKS); m.bed, m.beds = segs(BEDS, 4), len(BEDS); m.deck, m.decks = segs(DECKS, 4), len(DECKS)
    m.pool, m.pools = (F * (4 * len(POOLS)))(*(v for q in POOLS for v in q)), len(POOLS); w = feet(); h = [House(x + w[a][1], y, w[a][0]) for a, x, y in standing(r'h_\w+') if a in w and a not in ('h_moonwall', 'h_bridge', 'h_bridge2')]; m.house, m.houses = (House * len(h))(*h), len(h)
    size = dict(p_plum0=4.4, p_plum1=3.0, p_plum2=2.3, p_willow=3.0, p_pine0=2.4, p_pine1=1.9, p_bamboo0=1.6, p_bamboo1=1.2); t = [(x, y, size[a]) for a, x, y in standing(r'p_\w+') if a in size]; m.tree, m.trees = (F * max(1, 3 * len(t)))(*(v for q in t for v in q)), len(t)
    p = [(x, y + .12, ROOM[a]) for a, x, y in standing(r'p_\w+') if a in ROOM and inside(x, y)]; m.planter, m.planters = (F * max(1, 3 * len(p)))(*(v for q in p for v in q)), len(p); return m


def _strip(job):
    j0, j1, ppu = job; m = MAP; buf = (ctypes.c_ubyte * (m.W * (j1 - j0) * 3))(); C.ground(ctypes.byref(m), buf, j0, j1); return bytes(buf)


def ground(ppu=24, open_=False):
    global C, MAP
    C = _load('hollow_ground.c', True); MAP = the_map(ppu, open_); H = MAP.H; W = MAP.W; jobs = [(j, min(H, j + 48), ppu) for j in range(0, H, 48)]
    with multiprocessing.get_context('fork').Pool(5) as pool: im = Image.frombytes('RGB', (W, H), b''.join(pool.map(_strip, jobs)))
    if ppu == 24:
        im = im.convert('RGBA'); decks(im)
        if not open_: lost(im)
        im = im.convert('RGB')
    return im


def lost(im):
    """One lantern was put up every night, farther and farther out. Now they stand in the mist, and nobody can say how many there are."""
    import hollow_things
    kit.parts.clear(); hollow_things.t_lamps(); p, px, py = kit.parts['p_last'][:3]; kit.parts.clear(); kit.lamps.clear()
    for i, (x, y) in list(enumerate(LOST))[::-1]:
        k = .93 ** (i + 1); one_ = p.resize((round(p.width * k), round(p.height * k)), Image.NEAREST); veil = Image.new('RGBA', one_.size, (150, 144, 182, 255)); shade = Image.blend(one_.convert('RGBA'), veil, .58 + i * .035); shade.putalpha(one_.getchannel('A').point(lambda v: round((v > 90) * (205 - i * 19))))
        X, Y = round((x - X0) * 24 - px * k), round((Y1 - y) * 24 - py * k); im.alpha_composite(shade.crop((0, 0, min(one_.width, im.width - X), one_.height)), (X, Y))


# ---- what is laid over the water ------------------------------------------------------------------------------------------------------------------------
at = lambda x, y: (round((x - X0) * 24), round((Y1 - y) * 24))


def planks(x0, y0, x1, y1, across=False, R=DARKWOOD, seed=1):
    """A deck of boards between two corners in pixels."""
    for y in range(y0, y1):
        for x in range(x0, x1):
            u, v = (x - x0, y - y0) if across else (y - y0, x - x0); k = u // 7; e = u % 7; q = (v + k * 23) % 46; put(x, y, hexa(R, 3.7 + (z._h(k, (v + k * 23) // 46, seed) - .5) * 1.5 + (z._h(x // 5 if not across else y // 5, k, seed + 2) - .5) * .6 - (2.0 if e == 0 else 0) + (.8 if e == 1 else 0) - (1.4 if q == 0 else 0) - (2.2 if q in (3, 43) and e == 3 else 0)))


def tea():
    """The bent bridge to the teahouse, one floor out of three pieces: boards across the way one walks, posts in the water, and the rails that stand behind
    whoever walks there. The rails in front are pictures of their own (p_teafront0, p_teafront1)."""
    box = [(*at(q[0], q[3]), *at(q[2], q[1])) for q in DECKS[:3]]; (a0, t0, a1, g0), (c0, t1, c1, _), (e0, t2, e1, g2) = box
    for x in range(a0 + 12, c0, 22): b(x, g0 + 4, 5, 13, DARKWOOD[1]); b(x, g0 + 4, 2, 13, DARKWOOD[3]); b(x - 3, g0 + 16, 11, 1, '7cc4aa')
    for x in range(e0 + 4, e1 - 4, 25): b(x, g2 + 4, 6, 15, DARKWOOD[1]); b(x, g2 + 4, 2, 15, DARKWOOD[3]); b(x - 3, g2 + 18, 12, 1, '7cc4aa')
    kit.glaze(a0, g0 + 4, c0 - a0, 8, '0c1c3c90'); kit.glaze(e0, g2 + 4, e1 - e0, 9, '0c1c3c90')
    planks(a0, t0, c0, g0, True, seed=3); planks(c0, t1, c1, t2, seed=4); planks(e0, t2, e1, g2, seed=5)
    b(c0, t2 - 1, c1 - c0, 1, DARKWOOD[2]); b(c0, t0, 1, g0 - t0, DARKWOOD[2])
    for x0, x1, y in ((a0, c0, g0), (e0, e1, g2)): b(x0, y - 1, x1 - x0, 5, RED[2]); b(x0, y - 1, x1 - x0, 1, RED[5]); b(x0, y + 3, x1 - x0, 1, RED[1]); [put(x, y + 1, GILT[4]) for x in range(x0 + 5, x1 - 2, 11)]
    for x0, x1, y in ((a0 + 4, c1, t0), (c1, e0 + 2, t2)):
        if x1 > x0: z.rail(x0, x1, y + 3, 13, 14, RED)
    step = lambda x, y0, y1: [(b(x - 2, y - 13, 5, 14, RED[3]), b(x - 2, y - 13, 2, 14, RED[5]), b(x + 2, y - 13, 1, 14, RED[1]), b(x - 2, y - 16, 5, 3, RED[4]), b(x - 1, y - 18, 3, 2, RED[6])) for y in range(y0, y1 + 1, 17)] and b(x - 1, y0 - 10, 3, y1 - y0, RED[4])
    step(c1 - 2, t0 + 6, t2 + 2); step(e0 + 1, g0 + 6, g2); step(e1 - 2, t2 + 6, g2)


def decks(im):
    """Boards of the teahouse, the ways under the covered bridges are pictures of their own; small bridges over the brooks."""
    kit.im = im; kit.d = ImageDraw.Draw(im); tea()
    for i, (x0, y0, x1, y1) in enumerate(DECKS):
        if i in (3, 4): continue
        (a, t), (e, g) = at(x0, y1), at(x1, y0)
        if i < 3: continue
        else:                                                                      # one stone after the other over the brook
            kit.glaze(a, g, e - a, 6, '0c1c3c80')
            for x in range(a, e): h = round(5 * math.sin(math.pi * (x - a) / (e - a))); [put(x, y - h, hexa(MARBLE, 4.4 - ((x - a) % 17 == 0) * 2 - (y - t) / (g - t) * .8 + (z._h((x - a) // 17, 1, 4) - .5))) for y in range(t, g)]; b(x, g - h, 1, 7, STONE[2]); b(x, g - h, 1, 1, MARBLE[6]); b(x, t - h, 1, 2, MARBLE[6])


def upright(name, half, high, rows_, carpet, R=MARBLE):
    """A stone bridge that one crosses from south to north: slabs, a carpet of carving, and rails with lions' heads on both sides."""
    w = round(half * 48) + 26; h = round(high * 24); begin(w + 24, h + 40); x0 = 12; y0 = 14; cx = x0 + w / 2; H = half * 24
    kit.glaze(x0 + w - 4, y0 + 14, 15, h - 22, '0a183a78'); r = random.Random(7)
    for y in range(y0, y0 + h):
        t = (y - y0) / h; up = math.sin(math.pi * t)
        for x in range(x0 + 6, x0 + w - 6):
            dx = x + .5 - cx; row = (y - y0) // 12; col = int((x - x0 + (row % 2) * 17) // 34); own = z._h(col, row, 5); e = (y - y0) % 12; f = (x - x0 + (row % 2) * 17) % 34; k = 4.0 + up * .9 + (own - .5) * .9 - (1.9 if e == 0 or f == 0 else 0) + (.8 if e == 1 else 0) - dx / H * .3
            if abs(dx) < carpet: k = 0; u = (x - x0) % 26 - 13; v = (y - y0) % 20 - 10; on = abs(math.hypot(u + 6, v * 1.2) - 5) < .8 or abs(math.hypot(u - 6, v * 1.2 + 2) - 5) < .8; put(x, y, hexa(RED, 2.7 + up * .4 + (1.6 if on else 0) - (.5 if e == 0 else 0)) if abs(dx) < carpet - 3 else hexa(GILT, 3.4 + (1.4 if y % 9 < 2 else 0)))
            else: put(x, y, hexa(R, k))
    for s in (-1, 1):
        x = round(cx + s * (H + 5)); b(x - 4, y0, 9, h, R[3]); b(x - 4, y0, 3, h, R[5] if s < 0 else R[4]); b(x + 3, y0, 2, h, R[1])
        for i, y in enumerate(range(y0 + 4, y0 + h + 6, 19)): b(x - 5, y - 13, 11, 17, R[2]); b(x - 5, y - 13, 5, 17, R[5]); b(x - 6, y - 15, 13, 3, R[6]); b(x - 6, y - 12, 13, 1, R[1]); o(x, y - 19, 4.4, 4.4, R[3]); o(x - 1, y - 20, 3.2, 3.2, R[5]); put(x - 2, y - 22, R[6]); (i % 2 == 0) and put(x + 1, y - 19, R[1])
    for i in range(rows_): y = y0 + h - 4 + i * 4; b(x0 + 8, y, w - 16, 4, (R[4], R[3], R[2])[i % 3]); b(x0 + 8, y, w - 16, 1, R[6])
    keep(name, cx, y0 + h)


def bridges():
    s = one('SouthWay'); upright('g_south', s, 6.0, 3, 0); upright('g_grand', one('GrandWay'), 6.0, 3, 24)
    for n, i in (('g_west', 3), ('g_east', 4)):
        x0, y0, x1, y1 = DECKS[i]; w, h = round((x1 - x0) * 24), round((y1 - y0) * 24); begin(w + 8, h + 14); kit.glaze(4, h, w, 14, '0a183a78'); planks(4, 2, w + 4, h, True, seed=i); b(4, h - 3, w, 5, DARKWOOD[2]); b(4, h - 3, w, 1, DARKWOOD[5]); keep(n, w / 2 + 4, h)


if __name__ == '__main__':
    if 'look' in sys.argv: ground(12).save(sys.argv[-1])
    else:
        ground().save(os.path.join(OUT, 'Ground_Hollow.png'), optimize=True); (x, y, w, h) = map(float, re.search(r'Road = new\(' + ', '.join([num] * 4) + r'\)', CODE).groups()); (a, t) = at(x, y + h)
        ground(24, True).crop((a, t, a + round(w * 24), t + round(h * 24))).save(os.path.join(OUT, 'Road_Hollow.png'), optimize=True); print('written')
