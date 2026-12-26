"""The warehouse window: shelves for the goods with the keeper's slip for the one that is looked at, and the barn next door with a stall for
every animal. Rough oak and iron, where the hero's pages have walnut and gold. Packed into Warehouse.png; Warehouse.txt: name x y width height.
UI/Warehouse/WarehousePictures reads both. Shown at two screen pixels a dot, like ui.py. WarehousePage.cs uses the same places as the numbers below.
Run:  python3 store.py
"""
import math, random
from PIL import Image, ImageDraw
import kit, honours as hh
from kit import b, o, l, poly, c, mix
from clay import Clay, noise, _hash
from leaves import ramp
from honours import W, H, GOLD, IRON, SCARLET, LEAFY, start, hold, tone, dot
from ui import PAPER, BRASS

OAK = ramp('180b08 30170f 4e2a18 6e4122 925c30 b8803f d8a85c f0cc88')
DUSK = ramp('0c070b 150c10 201317 2e1c1d 3e2924 52382c 6c4c38 886248')
HAY = ramp('3a2210 684416 98691f c4932f e4b94c f8dc80 fff2b8')
SACK = ramp('2e1c12 52361f 7c5832 a67e4c cca670 e8cc98 faeac4')
MILK = ramp('1e242e 3c4856 68788a 98aabb c4d2dc eef6fa')

SHELVES, ROW, CELL, POST = (24, 78, 476, 344), 86, 92, 8     # the shelves: left, top, width, height; a row of five places between two posts
STAND = 54                                                   # how far down in a row the board is
SLIP, NICHE = (520, 84, 192, 250), (51, 12, 90, 104)         # the keeper's slip, and on it the lit niche for the picture
STALLS, PEN, STALL = (24, 78, 688, 344), 114, 170            # the barn: a row of four stalls to a pen
TAB = (126, 34)


def lit(*lamps):
    """Warm light from (x, y, reach, strength) on what lies round it."""
    return lambda x, y: sum(k * max(0, 1 - math.hypot(x - lx, (y - ly) * 1.1) / r) ** 1.5 for lx, ly, r, k in lamps)


def planks(p, x0, y0, x1, y1, cols, wide=24, base=.34, light=lambda x, y: 0, seed=1, up=True, knots=True):
    """Old boards side by side: grain, a gap with a lit edge, a knot here and there and the nails that hold them."""
    for y in range(y0, y1):
        for x in range(x0, x1):
            u, v = (x - x0, y - y0) if up else (y - y0, x - x0); i, u = divmod(u, wide); k = base + (_hash(i, seed, 3) - .5) * .15 + (noise(u * .55 + i * 9, v * .045 + i * 3.7, seed) - .5) * .30 + (noise(u * 1.3, v * .2 + i, seed + 5) - .5) * .12
            if knots:
                kx, ky = 6 + _hash(i, 7, seed) * (wide - 12), _hash(i, 8, seed) * 150 + 20; d = math.hypot(u - kx, ((v % 190) - ky) * .55)
                if d < 5: k += .10 * math.cos(d * 2.4) - .16 * (d < 1.6)
            k += -.30 if u == 0 else .07 if u == 1 else -.09 if u == wide - 1 else 0; k += light(x, y); dot(p, x, y, tone(cols, max(0, min(1, k)), x, y, .75))


def beam(p, x, y, w, h, along='x', cols=OAK, seed=1, base=.46):
    """A squared timber with a bright upper edge and a dark foot."""
    for e in range(h):
        for i in range(w):
            u, v, n = (i, e, h) if along == 'x' else (e, i, w); k = base + (noise(u * .05, v * .8, seed) - .5) * .42 + (noise(u * .3, v * 1.9, seed + 3) - .5) * .16; k += (.30, .16)[v] if v < 2 else (-.34, -.20, -.10)[n - 1 - v] if v > n - 4 else 0; dot(p, x + i, y + e, tone(cols, max(.02, min(1, k)), x + i, y + e, .6))


def bolt(x, y, r=2.2): o(x, y, r + .6, r + .6, IRON[0]); o(x - .2, y - .2, r - .4, r - .4, IRON[3]); b(x - 1, y - 1, 1, 1, IRON[5])


def frame(seed=1):
    """Four timbers held by iron at the corners."""
    p = kit.im.load(); x0, y0, w, h = 6, 24, W - 12, H - 30; b(x0, y0, w, h, OAK[0]); beam(p, x0 + 1, y0 + 1, w - 2, 15, 'x', OAK, seed); beam(p, x0 + 1, y0 + h - 16, w - 2, 15, 'x', OAK, seed + 1, .40)
    beam(p, x0 + 1, y0 + 1, 15, h - 2, 'y', OAK, seed + 2, .44); beam(p, x0 + w - 16, y0 + 1, 15, h - 2, 'y', OAK, seed + 3, .36)
    for k, col in ((16, '0a0508'), (17, '120a0c')): b(x0 + k, y0 + k, w - 2 * k, 1, col); b(x0 + k, y0 + k, 1, h - 2 * k, col); b(x0 + k, y0 + h - 1 - k, w - 2 * k, 1, col); b(x0 + w - 1 - k, y0 + k, 1, h - 2 * k, col)
    for sx in (0, 1):
        for sy in (0, 1):                                                 # iron straps, bent round the corner
            X = lambda v, n=1: x0 + w - v - n if sx else x0 + v; Y = lambda v, n=1: y0 + h - v - n if sy else y0 + v
            for a, e, n, m in ((-2, -2, 46, 20), (-2, -2, 20, 46)): b(X(a, n), Y(e, m), n, m, IRON[0])
            for a, e, n, m in ((-1, -1, 44, 18), (-1, -1, 18, 44)):
                for j in range(m):
                    for i in range(n): x, y = X(a, n) + i, Y(e, m) + j; dot(p, x, y, tone(IRON, .34 + (noise(x * .34, y * .34, 8) - .5) * .5 - (y - Y(e, m)) / 44 * .10, x, y, .7))
            for a, e, n, m in ((-1, -1, 44, 1), (-1, -1, 1, 44)): b(X(a, n), Y(e, m), n, m, IRON[4] if not (sy if n > 1 else sx) else IRON[1])
            for a, e, n, m in ((17, 16, 26, 1), (16, 17, 1, 26)): b(X(a, n), Y(e, m), n, m, IRON[1] if not sy else IRON[3])
            for a, e in ((8, 8), (24, 8), (38, 8), (8, 24), (8, 38)): bolt(X(a), Y(e))
    for x in range(x0 + 76, x0 + w - 60, 58):
        for y in (y0 + 8, y0 + h - 9): o(x, y, 2.4, 2.4, OAK[0]); o(x - .3, y - .3, 1.5, 1.5, OAK[5])


def sign():
    """A gable of shingles over a board; the board carries the title."""
    w, h = 348, 56; kit.begin(w, h); im = kit.im; p = im.load()
    for x in range(14, w - 14):                                           # the board
        for y in range(18, 52):
            e = min(x - 14, w - 15 - x, y - 18, 51 - y)
            if e == 0: dot(p, x, y, OAK[0]); continue
            k = .30 + (noise(x * .045, y * .75, 21) - .5) * .34 + (noise(x * .3, y * 1.7, 5) - .5) * .12 + (.22 if y == 19 else -.16 if y == 50 else 0) - (.26 if y in (29, 40) else 0) + (.05 if y in (30, 41) else 0); dot(p, x, y, tone(OAK, max(0, k), x, y, .6))
    for x, y in ((21, 25), (21, 45), (w - 22, 25), (w - 22, 45)): bolt(x, y, 2.4)
    mid = (w - 1) / 2
    for x in range(w):                                                    # the roof: three courses of shingles on each slope
        far = abs(x - mid); top = int(far * .128)
        for y in range(top, min(h, top + 17)):
            j = y - top
            if j > 14: dot(p, x, y, '0c0608'); continue
            row, inn = divmod(j, 5); s, gap = divmod(int(far + row * 5), 10); k = .42 + (_hash(s, row, 4 if x < mid else 9) - .5) * .30 - (.26 if inn == 4 else 0) - (.22 if gap == 0 else 0) + (.14 if inn == 0 else 0) + (.06 if x < mid else -.05); dot(p, x, y, tone(ROOF, max(.05, k), x, y, .5))
    q = Clay(20, 20); g = q.lump(gloss=.6, soft=1); g.ball(OAK[1:], 10, 9, 7, 7, rz=4); g = q.lump(z=4, gloss=1); g.ball(IRON, 10, 9, 3.4, rz=2.6); q.fire(); im.alpha_composite(kit.im, (w // 2 - 10, 0)); return im


ROOF = ramp('1c0a0a 3a1614 5e241c 863828 ac5236 cc7448 e8a068')


def sack(q, x, y, r=17, tall=30, z=0, open_=False, fill=HAY):
    g = q.lump(z=z, tex=lambda a, e: (noise(a / 1.6, e / 1.6, 3) - .5) * .9, soft=3); g.ball(SACK, x, y - r * .72, r, r * .78, rz=r * .7); g.ball(SACK, x, y - tall * .62, r * .78, tall * .36, rz=r * .6)
    if open_:
        m = q.lump(z=z + 5, soft=1); m.ball(SACK, x, y - tall + 4, r * .74, 5.4, rz=4); f = q.lump(z=z + 10, soft=1, tex=lambda a, e: 1.0 * (_hash(int(a), int(e), 5) - .5) * 2); f.ball(fill, x, y - tall + 2.4, r * .60, 3.8, rz=4)
    else:
        n = q.lump(z=z + 4, soft=1); n.limb(SACK, (x, y - tall - 1, 3.6), (x, y - tall - 5, 5)); n.limb(OAK[2:], (x - 4, y - tall + 1, 1.3), (x + 4, y - tall + 1, 1.3), z=4)


def barrel(w=38, h=50, seed=1):
    """A cask of oak staves in four iron hoops, seen a little from above."""
    im = Image.new('RGBA', (w, h)); p = im.load(); cx, r, tall = (w - 1) / 2, w / 2 - .6, h - 11
    for y in range(h):
        for x in range(w):
            s = math.sqrt(max(0, 1 - ((x - cx) / r) ** 2)); t = (y - 5 - 4 * s) / tall; half = r * (.80 + .20 * math.sin(math.pi * min(1, max(0, t)))); u = (x - cx) / half
            if 0 <= t <= 1 and abs(u) <= 1:
                a = math.asin(u); i, inn = divmod((a + math.pi / 2) / math.pi * 7, 1); hoop = any(k <= t <= k + .075 for k in (.05, .27, .66, .885)); k = .40 + .34 * math.cos(a + .62) - (.22 if abs(u) > .93 else 0)
                if hoop: dot(p, x, y, tone(IRON, k + .10, x, y, .5)); continue
                k += (_hash(int(i), seed) - .5) * .16 + (noise(x * .5, y * .09, seed) - .5) * .22 - (.24 if inn * half < 2.4 else 0) - (.16 if any(0 < t - e < .03 for e in (.125, .345, .735)) else 0); dot(p, x, y, tone(OAK, max(.04, k), x, y, .6))
            d = math.hypot((x - cx) / (r * .82), (y - 5) / 4.4)
            if d <= 1: k = .26 if d > .84 and y > 5 else .66 if d > .84 else .40 + (noise(x * .1, y * 1.2, seed + 3) - .5) * .3 - (.16 if (x + 3) % 7 == 0 else 0) - (.16 if y < 4 else 0); dot(p, x, y, tone(OAK, k, x, y, .6))
    return im


def crate(q, x, y, w=46, tall=26, z=0, top=None):
    if top: top(q, x, y - tall, z - 4)
    for i in range(3): f = q.lump(z=z + 2, tex=lambda a, e: (noise(a * .12, e * .9, 7) - .5) * 1.6); f.slab(OAK[1:], [(x - w / 2, y - tall + i * tall / 3 + .6), (x + w / 2, y - tall + i * tall / 3 + .6), (x + w / 2, y - tall + (i + 1) * tall / 3 - .4), (x - w / 2, y - tall + (i + 1) * tall / 3 - .4)], rise=1.4)
    for a in (-1, 1): g = q.lump(z=z + 6); cx = x + a * (w / 2 - 3); g.slab(OAK[1:], [(cx - 3, y - tall - 1), (cx + 3, y - tall - 1), (cx + 3, y), (cx - 3, y)], rise=1.6); q.mark(cx, y - tall + 3, IRON[4]); q.mark(cx, y - 4, IRON[4])


def apples(q, x, y, z):
    for i, (a, e) in enumerate(((-15, 0), (-5, -1), (5, 0), (15, -.6), (-10, -6), (0, -7), (10, -6))): g = q.lump(z=z + i * .4, gloss=1.1); g.ball(SCARLET if i % 3 else ramp('2a3a10 4c6a18 74942a a0bc44 cce070 f0f8b0'), x + a, y + e - 1, 5.6, 5.2, rz=5); q.mark(x + a, y + e - 7, '3a2010', 1, 2)


def carrots(q, x, y, z):
    for i, a in enumerate((-15, -9, -3, 3, 9, 15)): g = q.lump(z=z + i % 2); g.limb(ramp('5a1c08 943408 cc5410 ec7c20 fca848 ffd890'), (x + a, y + 2, 3.2), (x + a + 1, y - 4, 3)); h = q.lump(z=z + 1 + i % 2); [h.tuft(LEAFY, x + a + 1, y - 6, 9, t, 1.5) for t in (-118, -92, -66)]


def bale(q, x, y, w=56, tall=30, z=0, seed=1):
    g = q.lump(z=z, tex=lambda a, e: (noise(a * .16, e * 1.1, seed) - .5) * 2.6, soft=2); g.slab(HAY, [(x - w / 2, y - tall), (x + w / 2, y - tall), (x + w / 2, y), (x - w / 2, y)], rise=5)
    for a in (-w * .22, w * .22): t = q.lump(z=z + 5, soft=1); t.limb(SACK[1:], (x + a, y - tall + .5, 1.1), (x + a, y - .5, 1.1))
    for i in range(16): a, s = _hash(i, seed) * w - w / 2, 1 if _hash(i, seed, 2) > .5 else -1; q.lump(z=z + 1).tuft(HAY, x + a, y - (tall - 1 if s > 0 else 2), 4 + _hash(i, 4) * 3, -90 * s + (_hash(i, 9) - .5) * 90, .8)


def churn(q, x, y, z=0): g = q.lump(z=z, gloss=1.0, soft=2); g.limb(MILK, (x, y - 5, 9), (x, y - 20, 9), (x, y - 27, 6), (x, y - 33, 6.4)); t = q.lump(z=z + 6, gloss=1); t.ball(MILK, x, y - 35, 7.4, 3, rz=3); r = q.lump(z=z + 10, gloss=.8); r.limb(MILK, (x - 9, y - 13, 1.2), (x, y - 12, 1.2), (x + 9, y - 13, 1.2)); [r.limb(MILK, (x + a * 7, y - 28, 1.2), (x + a * 11, y - 24, 1.2), (x + a * 9.4, y - 19, 1.2)) for a in (-1, 1)]


def shade_under(p, x0, x1, y, deep=5):
    for y_ in range(y - deep // 2, y + deep):
        for x in range(x0, x1):
            u = (x - (x0 + x1) / 2) / ((x1 - x0) / 2); v = (y_ - y) / deep; k = max(0, 1 - u * u - v * v)
            if k > .12 and (k > .5 or (x + y_) % 2): q = p[x, y_]; p[x, y_] = tuple(int(a * .45) for a in q[:3]) + (q[3],)


def slip(im):
    """The keeper's slip: strong paper nailed to the wall, with a niche of dark wood in which the thing is seen."""
    x0, y0, w, h = SLIP; p = im.load()
    for y in range(h + 4):                                                # its shadow
        for x in range(w + 4):
            if 4 <= x and 4 <= y and (x + y) % 2: q = p[x0 + x, y0 + y]; p[x0 + x, y0 + y] = (q[0] // 3, q[1] // 3, q[2] // 3, 255)
    def ragged(s, n, seed): return 1.6 * noise(s * .14, seed, 2) + 1.4 * noise(s * .5, seed, 4)
    for y in range(h):
        for x in range(w):
            e = min(x - ragged(y, h, 1), w - 1 - x - ragged(y, h, 5), y - ragged(x, w, 9), h - 1 - y - ragged(x, w, 13))
            if e < 0: continue
            k = .62 + (noise(x * .035, y * .035, 3) - .5) * .5 + (noise(x * .4, y * .4, 6) - .5) * .16 - (.5 if e < 1 else .22 if e < 2 else .10 * max(0, 1 - e / 14)); dot(p, x0 + x, y0 + y, tone(PAPER, max(0, min(1, k)), x, y, .8))
    kit.im = im; kit.d = ImageDraw.Draw(im); nx, ny, nw, nh = x0 + NICHE[0], y0 + NICHE[1], NICHE[2], NICHE[3]
    b(nx - 4, ny - 4, nw + 8, nh + 8, PAPER[0]); b(nx - 3, ny - 3, nw + 6, nh + 6, OAK[0]); beam(p, nx - 2, ny - 2, nw + 4, 5, 'x', OAK, 31); beam(p, nx - 2, ny + nh - 3, nw + 4, 5, 'x', OAK, 32, .36); beam(p, nx - 2, ny - 2, 5, nh + 4, 'y', OAK, 33, .42); beam(p, nx + nw - 3, ny - 2, 5, nh + 4, 'y', OAK, 34, .34)
    for y in range(ny + 3, ny + nh - 3):                                  # light falls on the thing from above
        for x in range(nx + 3, nx + nw - 3):
            u, v = x - nx - nw / 2 + .5, y - ny - 3; cone = max(0, 1 - abs(u) / (13 + v * .42)); k = .10 + .42 * cone * (1 - v / nh * .35) + .30 * max(0, 1 - math.hypot(u, v - 46) / 40) - (.12 if v > nh - 24 else 0); dot(p, x, y, tone(NIGHT, min(1, k), x, y, .9))
    b(nx + 3, ny + nh - 18, nw - 6, 1, OAK[6]); b(nx + 3, ny + nh - 17, nw - 6, 14, OAK[2]); beam(p, nx + 3, ny + nh - 17, nw - 6, 14, 'x', OAK, 35, .40)
    for x, y in ((x0 + 12, y0 + 10), (x0 + w - 13, y0 + 10)): bolt(x, y, 2.6); [dot(p, x + 2 + i, y + 3 + i // 2, PAPER[0]) for i in range(3)]
    for y in (y0 + 156, y0 + 193):                                        # two ruled lines
        for x in range(x0 + 14, x0 + w - 14):
            if x % 5 != 4: dot(p, x, y, 'b08a58')


NIGHT = ramp('0e0a14 18121e 281d2c 3e2c38 5c4244 846050 b48a62 e0bc84')


def store():
    """Where the goods lie. The shelves themselves are laid over it, since they are pulled up and down."""
    start('store', W, H); frame(1); p = kit.im.load(); light = lit((508, 70, 210, .36), (704, 78, 150, .20), (616, 400, 150, .10)); planks(p, 24, 42, W - 24, H - 24, DUSK, 26, .30, light, 3)
    x0, y0, w, h = SHELVES; b(x0 - 1, y0 - 1, w + 2, h + 2, '08050a')
    for y in range(404, H - 24):                                          # the floor, boards that lie the other way
        for x in range(x0 + w + 1, W - 24): k = .34 + (noise(x * .06, y * .9, 14) - .5) * .4 + light(x, y) * .6 - (.3 if (y - 404) % 7 == 0 else 0) + (.12 if y == 404 else 0); dot(p, x, y, tone(OAK[:6], max(0, k), x, y, .7))
    im = kit.im; slip(im); q = Clay(206, 96); crate(q, 70, 93, 46, 26, 14, apples); sack(q, 112, 91, 17, 32, 4, True); sack(q, 146, 93, 16, 27, 16); q.fire(); heap = kit.im; p = im.load()
    [shade_under(p, a, e, 414, 5) for a, e in ((512, 556), (558, 610), (606, 646), (642, 682), (670, 714))]; im.alpha_composite(barrel(40, 54, 2), (513, 362)); im.alpha_composite(barrel(38, 48, 6), (673, 368)); im.alpha_composite(heap, (510, 323)); head(im); hh.kinds['store'] = im


def head(im): board = sign(); im.alpha_composite(board, (W // 2 - board.width // 2, 0)); kit.im = im; kit.d = ImageDraw.Draw(im)


def shelf(n):
    """A row of the shelves: five places between uprights, a thick board, and its shadow on what is below."""
    w, seed = SHELVES[2], 40 + n * 7; start(f'shelf-{n}', w, ROW); p = kit.im.load(); light = lambda x, y: .26 * max(0, x / w - .15) ** 1.4 + .14 * max(0, 1 - abs(y - 34) / 30) - (.22 * max(0, 1 - y / 12))
    planks(p, 0, 0, w, STAND + 4, DUSK, 23, .27, light, seed)
    for i in range(6):                                                    # the uprights
        x = 0 if i == 0 else w - POST if i == 5 else POST + i * CELL - 2; ww = POST if i in (0, 5) else 4; beam(p, x, 0, ww, STAND + 4, 'y', OAK[:7], seed + i, .24 + .16 * x / w)
        for y in range(STAND):
            for a, k in ((ww, .42), (ww + 1, .62), (ww + 2, .82)):
                if x + a < w: r = p[x + a, y]; p[x + a, y] = tuple(int(v * k) for v in r[:3]) + (255,)
    for x in range(w):                                                    # the board: where the things stand, its lip and its front
        for y in range(STAND, ROW):
            j = y - STAND; warm = .16 * (x / w) ** 1.3
            if j < 4: k = (.62, .70, .60, .84)[j] + (noise(x * .05, j * .9, seed + 3) - .5) * .24
            elif j < 30: k = .40 + (noise(x * .045, y * .7, seed + 5) - .5) * .34 + (noise(x * .28, y * 1.8, seed) - .5) * .14 + (.10 if j == 4 else -.24 if j == 29 else -.10 if j == 28 else 0)
            else: k = .04
            dot(p, x, y, tone(OAK, max(0, min(1, k + (warm if j < 30 else 0))), x, y, .6))
    kit.d = ImageDraw.Draw(kit.im); [bolt(x, STAND + 16, 1.8) for x in (4, w - 5)]


def label():
    """The paper on the front of a shelf that says what stands there."""
    w, h = 86, 24; start('label', w, h); p = kit.im.load()
    for y in range(h):
        for x in range(w):
            e = min(x, w - 1 - x, y, h - 1 - y); cut = min(x, w - 1 - x) + min(y, h - 1 - y)
            if cut < 2: continue
            k = .70 + (noise(x * .12, y * .2, 3) - .5) * .30 - (.62 if e == 0 else .10 if e == 1 else 0); dot(p, x, y, tone(PAPER, max(0, k), x, y, .7) if e else OAK[1])
    for x in (3, w - 4): b(x, h // 2 - 1, 1, 1, IRON[1]); b(x, h // 2, 1, 1, IRON[3])


def pick():
    """The light round the place that is looked at."""
    w, h = CELL, ROW - 2; start('pick', w, h); p = kit.im.load()
    for y in range(h):
        for x in range(w):
            e = min(x, w - 1 - x, y, h - 1 - y); cut = min(x, w - 1 - x) + min(y, h - 1 - y)
            if cut < 3: continue
            if e == 0 or cut < 5: dot(p, x, y, OAK[0]); continue
            if e < 3 or cut < 7: dot(p, x, y, BRASS[5] if e == 1 and (x + y) < w * .7 else BRASS[4] if e == 1 else BRASS[3]); continue
            if e == 3: dot(p, x, y, BRASS[1]); continue
            k = max(0, 1 - (e - 3) / 9)
            if k > (hh.BAYER[(y & 3) * 4 + (x & 3)] + .5) / 16: dot(p, x, y, BRASS[4], 70)


def tab(name, on, thing):
    """A board on two ropes under the beam: the way to the goods, or to the animals."""
    w, h = TAB; q = Clay(30, 30); thing(q); q.fire(); mark = kit.im; start(f'tab-{name}-{"on" if on else "off"}', w, h); p = kit.im.load()
    for x in (16, w - 17):
        for y in range(8): dot(p, x, y, SACK[4] if y % 3 else SACK[2]); dot(p, x + 1, y, SACK[1])
    for y in range(6, h):
        for x in range(w):
            e = min(x, w - 1 - x, y - 6, h - 1 - y); cut = min(x, w - 1 - x) + min(y - 6, h - 1 - y)
            if cut < 3: continue
            if e == 0 or cut < 4: dot(p, x, y, '0c0608'); continue
            if on and (e == 1 or cut < 5): dot(p, x, y, BRASS[4] if y < h / 2 else BRASS[3]); continue
            k = (.52 if on else .26) + (noise(x * .05, y * .8, 9 if on else 4) - .5) * .30 + (.16 if e == 1 else 0) - (.12 if y > h - 5 else 0); dot(p, x, y, tone(OAK, max(0, k), x, y, .6))
    kit.im.alpha_composite(mark, (6, 5))
    if not on:
        for y in range(h):
            for x in range(4, 38):
                r = p[x, y]
                if r[3]: p[x, y] = tuple(int(v * .72) for v in r[:3]) + (r[3],)


def chest_(q): crate(q, 15, 26, 24, 14, 4, lambda q, x, y, z: [q.lump(z=z + i, gloss=1).ball(SCARLET if i != 1 else LEAFY, x + a, y - 1, 4.4, 4.4, rz=4) for i, a in enumerate((-6, 0, 6))])
def hen_(q):
    W_ = ramp('4a3a34 84705e b8a68c dccfb4 f4ecd8 ffffff'); g = q.lump(soft=2); g.ball(W_, 13, 18, 8.4, 6.6, rz=5); g.limb(W_, (18, 15, 4.6), (20.4, 9, 3.8)); t = q.lump(z=-1); [t.tuft(W_, 7, 16, 8, a, 2.6) for a in (-150, -125)]; v = q.lump(z=4); v.ball(W_, 12, 18, 5, 3.6, rz=3, a=-14)
    k = q.lump(z=2, gloss=.8); k.ball(SCARLET, 19.4, 4.8, 2, 1.8); k.ball(SCARLET, 21.8, 5.2, 1.6, 1.5); k.ball(SCARLET, 22, 12.4, 1.4, 1.9); m = q.lump(z=3); m.limb(HAY[1:], (23.4, 9, 1.4), (26.4, 9.8, .6)); q.mark(21, 8, '1a0c0c', 2, 2); [q.lump(z=1).limb(HAY[1:], (a, 23, .8), (a, 27, .8)) for a in (11, 15)]


def barn():
    """The barn: warm boards, straw on the floor, and what stands about where no pen hides it."""
    start('barn', W, H); frame(9); p = kit.im.load(); light = lit((368, 150, 330, .30), (90, 330, 180, .10), (660, 330, 180, .10)); planks(p, 24, 42, W - 24, H - 24, mix_ramp(DUSK, OAK, .45), 30, .28, light, 12); im = kit.im
    for y in range(368, H - 24):                                          # straw over the floor
        for x in range(24, W - 24):
            j = y - 368; t = noise(x * .11, y * .5, 6) * .6 + noise(x * .5 + y * .3, y * 1.4, 8) * .4; edge = 6 * noise(x * .08, 3, 7)
            if j < edge: continue
            dot(p, x, y, tone(HAY[:6], .16 + t * .62 + light(x, y) * .3 - (.18 if j < edge + 1 else 0), x, y, .8))
    window(im, 368, 256); q = Clay(690, 130); bale(q, 60, 124, 74, 36, 6, 2); bale(q, 118, 126, 66, 32, 10, 5); bale(q, 84, 92, 62, 30, 4, 9); churn(q, 188, 124, 8); churn(q, 212, 127, 14)
    f = q.lump(z=2); f.limb(OAK[1:], (633, 42, 1.6), (612, 116, 1.6)); [q.lump(z=3, gloss=.8).limb(IRON, (633 + a, 44, 1.2), (637 + a * 1.1, 25, .9)) for a in (-7, 0, 7)]; q.lump(z=3).limb(IRON, (625, 43, 1.4), (641, 46, 1.4)); bale(q, 600, 125, 78, 38, 12, 12); bale(q, 662, 127, 60, 30, 16, 15); sack(q, 540, 126, 17, 32, 14, True); q.fire(); heap = kit.im
    p = im.load(); [shade_under(p, a, e, 414, 6) for a, e in ((44, 184), (196, 254), (538, 716))]; im.alpha_composite(heap, (24, 288)); head(im); hh.kinds['barn'] = im


def mix_ramp(a, e, k): return [mix(x, y, k) for x, y in zip(a, e)]


def window(im, cx, cy):
    """A round window in the gable, evening light behind its cross, and the beam that falls from it."""
    p = im.load(); r = 40
    for y in range(cy + 20, 410):
        for x in range(cx - 190, cx + 190):
            u = (x - cx) / (40 + (y - cy) * .52); k = min(1, 1.5 * max(0, 1 - abs(u))) * max(0, 1 - (y - cy) / 210) * .62; k = math.floor(k * 12 + hh.BAYER[(y & 3) * 4 + (x & 3)] / 16) / 12
            if k > 0: q = p[x, y]; p[x, y] = tuple(min(255, int(v + e * k * .42)) for v, e in zip(q[:3], (255, 196, 110))) + (255,)
    for y in range(cy - r - 7, cy + r + 8):
        for x in range(cx - r - 7, cx + r + 8):
            d = math.hypot(x - cx + .5, y - cy + .5)
            if d > r + 6.5: continue
            if d > r: a = math.atan2(y - cy, x - cx); k = .50 + .24 * math.cos(a + 2.2) + (noise(a * 6, d, 3) - .5) * .3 - (.4 if d > r + 5.5 else .2 if d < r + 1 else 0) - (.3 if abs((a * 8 / math.pi) % 2 - 1) < .07 else 0); dot(p, x, y, tone(OAK, max(0, k), x, y, .6)); continue
            if abs(x - cx + .5) < 2.6 or abs(y - cy + .5) < 2.6: dot(p, x, y, tone(OAK, .22 if (x - cx + 2.5 > 3 or y - cy + 2.5 > 3) else .5, x, y, .4)); continue
            hill = cy + 16 + 7 * math.sin(x * .07) + 4 * math.sin(x * .17 + 1); dot(p, x, y, tone(('3c1c3c', '6a2c4c', 'a4484c', 'd87848', 'f4a850', 'fcd47c', 'fff0b4'), max(0, min(1, .20 + (y - cy + r) / (2 * r) * .95 + (noise(x * .07, y * .16, 5) - .5) * .25)), x, y, .8) if y < hill else tone(('1a1024', '281834', '3a2444'), .5 - (y - hill) / 40, x, y))


def pen():
    """A row of four stalls under a beam: boards behind, straw below, and a rail in front that carries the buttons."""
    w, h = STALLS[2], PEN; start('pen', w, h); p = kit.im.load(); cols = mix_ramp(DUSK, OAK, .55)
    planks(p, 0, 14, w, 86, cols, 21, .28, lambda x, y: .22 * max(0, 1 - abs(((x - 4) % STALL) - 60) / 76) * max(0, 1 - abs(y - 52) / 46) - .24 * max(0, 1 - (y - 14) / 12), 77)
    for y in range(64, 88):
        for x in range(w):
            t = noise(x * .12, y * .55, 16) * .6 + noise(x * .5 + y * .3, y * 1.5, 18) * .4; edge = 7 * noise(x * .09, 2, 17)
            if y - 64 >= edge: dot(p, x, y, tone(HAY[:6], .20 + t * .62 - (.2 if y - 64 < edge + 1 else 0) - .10 * (y > 84), x, y, .8))
    for i in range(5):                                                    # partitions
        x = i * STALL if i < 4 else w - 8; beam(p, x, 14, 8, 74, 'y', OAK[:7], 60 + i, .34)
        for y in range(16, 86):
            for a, k in ((8, .5), (9, .68), (10, .85)):
                if x + a < w: r = p[x + a, y]; p[x + a, y] = tuple(int(v * k) for v in r[:3]) + (255,)
    beam(p, 0, 0, w, 14, 'x', OAK, 71, .42); b(0, 14, w, 1, '0a0508'); beam(p, 0, 86, w, 25, 'x', OAK[:7], 73, .30); b(0, 85, w, 1, '0a0508'); b(0, 111, w, 3, '08050a'); kit.d = ImageDraw.Draw(kit.im)
    for i in range(5): x = 4 + i * STALL if i < 4 else w - 5; bolt(x, 7, 2); bolt(x, 98, 2)
    for x in range(118):                                                  # the plate with the number of the pen
        for y in range(1, 14): e = min(x, 117 - x, y - 1, 13 - y); dot(p, 10 + x, y, '0a0508' if e == 0 else tone(DUSK[1:5], .5 + (noise(x * .06, y, 4) - .5) * .4, x, y) if e > 1 else BRASS[2])


def small():
    for on in (True, False):
        q = Clay(11, 10); k = q.lump(gloss=1.2 if on else .3, soft=1); cols = SCARLET if on else ramp('0c0a10 1c161c 2e2428 443638 5c4a4a 746060'); k.ball(cols, 3.4, 3.2, 2.7, rz=2); k.ball(cols, 7.6, 3.2, 2.7, rz=2); k.slab(cols, [(1, 4.2), (10, 4.2), (5.5, 9.2)], rise=2); q.fire(); hold('heart-on' if on else 'heart-off')
        q = Clay(9, 9); k = q.lump(gloss=1 if on else .2, soft=.6); k.ball(LEAFY if on else ramp('0c0a10 1c161c 2e2428 443638 5c4a4a 746060'), 4.5, 4.5, 3.8, rz=2.4); q.fire(); hold('pip-on' if on else 'pip-off')
    start('fade', 4, 14); p = kit.im.load()
    for y in range(14):
        for x in range(4): k = (1 - y / 14) ** 1.3 * .85; dot(p, x, y, '08050a', round(255 * math.floor(k * 8 + hh.BAYER[(y & 3) * 4 + (x & 3)] / 16) / 8))


def lantern():
    """It hangs between the shelves and the slip, from the beam; three breaths of flame."""
    for f in range(3):
        q = Clay(22, 50); g = q.lump(gloss=.6, soft=.6); [g.limb(IRON, (11, 1 + i * 4, .9), (11, 3 + i * 4, .9)) for i in range(4)]; g = q.lump(z=1, gloss=.8); g.limb(IRON, (6, 23, 1), (8, 17, 1), (14, 17, 1), (16, 23, 1)); g = q.lump(z=4, gloss=.8, soft=1); g.ball(IRON, 11, 24, 7.6, 3, rz=3); g.ball(IRON, 11, 45, 7.6, 2.8, rz=3)
        w = q.lump(z=2, soft=2); w.limb(('5a2408', 'b0500c', 'e88c1c', 'fcc04c', 'ffe48c', 'fff8d8'), (11, 28, 5.6), (11, 41, 5.6)); c_ = q.lump(z=9, gloss=.6); [c_.limb(IRON, (11 + a, 26, .8), (11 + a * 1.12, 44, .8)) for a in (-6, 6)]; q.fire(); d = kit.d
        d.polygon([(11 + (0, 1, -1)[f], 27 + (0, 1, 0)[f]), (14, 36), (13, 41), (9, 41), (8, 36)], fill='#fff4b8'); d.polygon([(11, 32 + f % 2), (12.6, 38), (11, 41), (9.4, 38)], fill='#ffffff'); hold(f'lantern-{f}')


def notice():
    """A board that hangs from two chains; the game writes on its paper."""
    w, h = 340, 84; start('notice', w, h); p = kit.im.load()
    for x in (46, w - 47): [b(x, y, 2, 3, IRON[3]) or b(x - 1, y + 3, 4, 2, IRON[1]) for y in range(0, 18, 5)]
    beam(p, 0, 18, w, h - 18, 'x', OAK, 51, .36); b(0, 18, w, 1, OAK[0]); b(0, h - 1, w, 1, OAK[0]); b(0, 18, 1, h - 18, OAK[0]); b(w - 1, 18, 1, h - 18, OAK[0]); b(9, 26, w - 18, h - 34, OAK[0])
    for y in range(27, h - 9):
        for x in range(10, w - 10): e = min(x - 10, w - 11 - x, y - 27, h - 10 - y); dot(p, x, y, tone(PAPER, .66 + (noise(x * .05, y * .06, 3) - .5) * .4 - (.3 if e == 0 else .1 if e == 1 else 0), x, y, .7))
    kit.d = ImageDraw.Draw(kit.im); [bolt(x, y, 2) for x in (4, w - 5) for y in (23, h - 6)]


def choose():
    """The board on which the player picks an animal, and the little stall for each kind."""
    w, h = 338, 178; start('choose', w, h); p = kit.im.load(); b(0, 0, w, h, OAK[0])
    for x, y, ww, hh_, along, k, s in ((1, 1, w - 2, 12, 'x', .46, 1), (1, h - 13, w - 2, 12, 'x', .38, 2), (1, 1, 12, h - 2, 'y', .44, 3), (w - 13, 1, 12, h - 2, 'y', .36, 4)): beam(p, x, y, ww, hh_, along, OAK, 80 + s, k)
    b(13, 13, w - 26, h - 26, OAK[0])
    for y in range(14, h - 14):
        for x in range(14, w - 14): e = min(x - 14, w - 15 - x, y - 14, h - 15 - y); dot(p, x, y, tone(PAPER, .62 + (noise(x * .04, y * .05, 5) - .5) * .4 - (.34 if e == 0 else .16 if e == 1 else .06 if e < 5 else 0), x, y, .7))
    kit.d = ImageDraw.Draw(kit.im); [bolt(x, y, 2.4) for x in (7, w - 8) for y in (7, h - 8)]
    w, h = 70, 92
    for on in (False, True):
        start('kind-on' if on else 'kind', w, h); p = kit.im.load(); planks(p, 2, 2, w - 2, 60, mix_ramp(DUSK, OAK, .6), 17, .30, lambda x, y: .24 * max(0, 1 - math.hypot(x - 35, y - 34) / 40), 91)
        for y in range(46, 62):
            for x in range(2, w - 2):
                t = noise(x * .12, y * .55, 16) * .6 + noise(x * .5 + y * .3, y * 1.5, 18) * .4
                if y - 46 >= 5 * noise(x * .12, 2, 17): dot(p, x, y, tone(HAY[:6], .20 + t * .62, x, y, .8))
        for y in range(62, h - 2):
            for x in range(2, w - 2): dot(p, x, y, tone(OAK, .24 + (noise(x * .05, y * .8, 9) - .5) * .3 + (.18 if y == 62 else 0), x, y, .6))
        hh.kinds['kind-on' if on else 'kind'] = kit.im; kit.d = ImageDraw.Draw(kit.im); rim_ = BRASS if on else OAK; b(0, 0, w, 1, OAK[0]); b(0, h - 1, w, 1, OAK[0]); b(0, 0, 1, h, OAK[0]); b(w - 1, 0, 1, h, OAK[0]); hi, lo = (BRASS[4], BRASS[2]) if on else (OAK[5], OAK[2])
        b(1, 1, w - 2, 1, hi); b(1, 1, 1, h - 2, hi); b(1, h - 2, w - 2, 1, lo); b(w - 2, 1, 1, h - 2, lo)


def bubble():
    """What an animal thinks of: its feed, or what it has to give."""
    for name, inside, edge in (('wish', ('d8c8a8', 'f0e4c8', 'fcf6e4', 'ffffff'), '4a3020'), ('gift', ('e8b84c', 'fcd878', 'fff0b0', 'fffbe0'), '6a3a10')):
        w, h = 32, 36; start(name, w, h); o(16, 15, 15, 14, edge); poly([(8, 26), (14, 28), (6, 35)], edge); p = kit.im.load()
        for y in range(h):
            for x in range(w):
                d = math.hypot((x - 16) / 14, (y - 15) / 13)
                if d <= 1: dot(p, x, y, tone(inside, 1.05 - .75 * max(0, (d - .55) / .45) * (.5 + .5 * (y > 13)) - (.12 if y > 20 else 0), x, y, .6))
        kit.d = ImageDraw.Draw(kit.im); poly([(10, 26), (13, 27), (8, 32)], inside[1])


def bits():
    start('tag', 30, 13); b(1, 0, 28, 13, OAK[0]); b(0, 1, 30, 11, OAK[0]); b(1, 1, 28, 11, BRASS[2]); b(1, 1, 28, 1, BRASS[4]); b(2, 2, 26, 9, '1c1012'); b(2, 2, 26, 1, '0c0608')
    start('under', 44, 7); p = kit.im.load()
    for y in range(7):
        for x in range(44):
            k = 1 - math.hypot((x - 21.5) / 22, (y - 3) / 3.6)
            if k > 0: dot(p, x, y, '0a0508', 170 if k > .45 else 100 if (x + y) % 2 or k > .25 else 50)


def main(): store(); barn(); lantern(); notice(); choose(); bubble(); bits(); shelf(0); shelf(1); label(); pick(); [tab(n, on, t) for n, t in (('store', chest_), ('barn', hen_)) for on in (True, False)]; pen(); small(); hh.pack('Warehouse')


if __name__ == '__main__': main()
