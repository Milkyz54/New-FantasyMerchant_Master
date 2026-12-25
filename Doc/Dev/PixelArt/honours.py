"""The hall of honours: the page with the hero's level and the trade, farming and fishing levels. A stage with a curtain and turning
light for the hero, and three shelves with a medal and a road of rewards. Packed into Honours.png; Honours.txt: name x y width height.
UI/Honours/HonourPictures reads both. Shown at two screen pixels a dot, like ui.py. HeroDetailPanel.cs uses the same places as the
numbers below.
Run:  python3 honours.py
"""
import math, os, random
from PIL import Image, ImageDraw
import kit
from kit import OUT, b, o, l, poly, c, mix
from clay import Clay, noise
from leaves import ramp
from ui import BRASS, WALNUT, grain

W, H = 736, 440
WALL = ramp('0e0714 170c1e 201229 2b1833 38203f 4a2b4c 63395a')
VELVET = ramp('24060f 3e0b19 5e1222 84192b a92a35 cc4a44 ec8064')
BEAM = ramp('150b26 221036 35174a 54205a 82305c b14a54 d87848 f0ac58 fcd886 fff4c4')
STONE = ramp('241a2a 3c2c3c 5c4652 846970 ae9490 d6c2b0 f4e8d0')
GOLD, SILVER = ramp('3e1c0a 74400f b06c1c de9c30 f8cc60 fff0ae'), ramp('1e2434 424e66 74859c a6b6c6 d4e0e8 ffffff')
BRONZE, IRON = ramp('2a0f0c 56241a 8a4226 b8683a dc9a60 f8d0a0'), ramp('14121c 2a2834 454452 646474 8a8a98 b8b8c4')
SCARLET, LEAFY = ramp('30060e 5c0f1c 8c1c28 b83434 dc5c48 f89c78'), ramp('0e2a1a 1a4a28 2e7034 54983e 8cc04e ccea84')
KINDS = {'hero': (ramp('2c0a12 541222 84202c b43838 dc6448 f8a878'), SCARLET), 'trade': (ramp('1e0c30 3a184e 5c2a74 844498 b06cb8 dca8dc'), None),
         'farm': (ramp('0a2416 14422a 1f6636 3e8e42 74b850 bce080'), None), 'fish': (ramp('0a1834 143058 1e5080 2e7cac 58b0d0 a8e4ec'), None)}
ROWS, SHELF = (60, 180, 300), (272, 436, 114)              # the shelves: their tops; left, width, height
ROAD = (106, 51, 296)                                      # on a shelf: left, top and length of the road
ARCH = (40, 54, 192, 280)                                  # the opening of the stage
kinds, order = {}, []


def start(name, w, h): kit.begin(w, h); random.seed(11); order.append(name); kinds[name] = kit.im
def hold(name): order.append(name); kinds[name] = kit.im
BAYER = (0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5)
def tone(cols, v, x, y, soft=.8): v = v * (len(cols) - 1) + ((BAYER[(y & 3) * 4 + (x & 3)] + .5) / 16 - .5) * soft; return cols[max(0, min(len(cols) - 1, round(v)))]
def dot(q, x, y, col, a=255): q[x, y] = tuple(bytes.fromhex(col)) + (a,)


# ---- the hall ----------------------------------------------------------------------------------------------------------------------------

def frame():
    """Walnut and brass all round, with studs, corner plates and a crest that carries the title."""
    x0, y0, w, h = 6, 24, W - 12, H - 30
    b(x0, y0, w, h, WALNUT[0])
    for t, (x, y, ww, hh, along) in enumerate(((x0 + 1, y0 + 1, w - 2, 13, 'x'), (x0 + 1, y0 + h - 14, w - 2, 13, 'x'), (x0 + 1, y0 + 1, 13, h - 2, 'y'), (x0 + w - 14, y0 + 1, 13, h - 2, 'y'))): grain(x, y, ww, hh, WALNUT[2:5] if t in (0, 2) else WALNUT[1:4], along, t + 5)
    b(x0 + 1, y0 + 1, w - 2, 1, WALNUT[6]); b(x0 + 1, y0 + 1, 1, h - 2, WALNUT[5]); b(x0 + 1, y0 + h - 2, w - 2, 1, WALNUT[1]); b(x0 + w - 2, y0 + 1, 1, h - 2, WALNUT[1])
    for k, col, dark in ((4, GOLD[2], GOLD[1]), (5, GOLD[4], GOLD[2]), (11, GOLD[1], GOLD[2]), (12, GOLD[4], GOLD[4]), (13, WALNUT[0], WALNUT[0])):
        b(x0 + k, y0 + k, w - 2 * k, 1, col); b(x0 + k, y0 + k, 1, h - 2 * k, col); b(x0 + k, y0 + h - 1 - k, w - 2 * k, 1, dark); b(x0 + w - 1 - k, y0 + k, 1, h - 2 * k, dark)
    def stud(x, y): o(x, y, 2, 2, WALNUT[0]); b(x - 1, y - 1, 2, 2, GOLD[4]); b(x - 1, y - 1, 1, 1, GOLD[5]); b(x + 1, y, 1, 1, GOLD[2]); b(x, y + 1, 1, 1, GOLD[2])
    for x in range(x0 + 40, x0 + w - 30, 24): stud(x, y0 + 8); stud(x, y0 + h - 9)
    for y in range(y0 + 38, y0 + h - 30, 24): stud(x0 + 8, y); stud(x0 + w - 9, y)


def corners():
    """Leaves of gilt at the four corners."""
    q = Clay(46, 46); g = q.lump(soft=1.2, gloss=1); g.limb(GOLD, (5, 5, 4.4), (20, 5.4, 2.8), (33, 7.4, 1.2)); g.limb(GOLD, (5, 5, 4.4), (5.4, 20, 2.8), (7.4, 33, 1.2)); g.limb(GOLD, (9, 9, 2.6), (17, 17, 1.8), (22, 15, 1.2), (21, 11.6, .9)); g.limb(GOLD, (17, 17, 1.8), (15, 22, 1.2), (11.6, 21, .9))
    r = q.lump(z=5, gloss=1); r.ball(SCARLET, 8, 8, 4.4, rz=3); q.mark(6, 6, 'ffd8c0', 2, 1); q.fire(); part = kit.im
    return [part, part.transpose(Image.FLIP_LEFT_RIGHT), part.transpose(Image.FLIP_TOP_BOTTOM), part.transpose(Image.ROTATE_180)]


def crest():
    """The ribbon of the title with a laurel at each end and a crown in the middle."""
    q = Clay(320, 60)
    for s in (0, 1):
        X = lambda v: 319 - v if s else v
        t = q.lump(z=-4); t.slab(SCARLET, [(X(8), 26), (X(52), 26), (X(52), 50), (X(8), 50), (X(19), 38)], rise=2)
        f = q.lump(z=-2); f.slab(SCARLET[:4] + SCARLET[2:4], [(X(40), 45), (X(58), 45), (X(58), 53)], rise=1)
        for i in range(8):                                                # laurel
            a = math.radians(200 - i * 17); cx, cy = X(34) , 30; x, y = 34 + math.cos(a) * 24, 27 - math.sin(a) * -20
            r = q.lump(z=2 + i * .1, gloss=.7); d = 1 if not s else -1
            for turn, side in ((-52, 1), (40, -1)): r.ball(GOLD, X(x + side * 1.6), y, 5.2, 2.0, rz=1.8, a=(math.degrees(-a) + 90 + turn) * d)
    m = q.lump(z=3, soft=1); m.slab(SCARLET, [(40, 20), (279, 20), (279, 46), (40, 46)], rise=2.2); q.fire(); p = kit.im.load()
    for x in range(42, 278):                                             # two gilt threads along the ribbon
        for y, col in ((23, GOLD[3]), (24, GOLD[1]), (42, GOLD[3]), (43, GOLD[1])): dot(p, x, y, col)
    ribbon = kit.im; q = Clay(64, 34); k = q.lump(gloss=1, soft=1); k.slab(GOLD, [(8, 21), (4, 7), (17, 14), (32, 3), (47, 14), (60, 7), (56, 21)], rise=2.6); r = q.lump(z=3, gloss=1); r.limb(GOLD, (8, 21.6, 2.8), (56, 21.6, 2.8))
    for x, y in ((4, 6), (32, 3.6), (60, 6)): q.lump(z=4, gloss=1).ball(GOLD, x, y, 3, rz=2.4)
    for x, col in ((18, KINDS['fish'][0]), (32, SCARLET), (46, KINDS['farm'][0])): g = q.lump(z=6, gloss=1.4); g.ball(col, x, 21.4, 3.6, 2.8, rz=2)
    q.fire(); ribbon.alpha_composite(kit.im, (128, 0)); return ribbon


def wall(p, x0, y0, x1, y1):
    """Dark damask, warmer where the lamps hang."""
    for y in range(y0, y1):
        for x in range(x0, x1):
            u, v = (x - x0) % 36 - 18, ((y - y0) + (18 if (x - x0) // 36 % 2 else 0)) % 36 - 18; r = math.hypot(u, v * .8); a = math.atan2(v, u); leaf = r < 13 and abs(math.sin(a * 2)) * 11 > r - 1.2 and r > 2.6
            k = .34 + .10 * leaf - .20 * (y - y0) / (y1 - y0) + (noise(x / 40, y / 40, 2) - .5) * .12; dot(p, x, y, tone(WALL, k, x, y))


def shelf(p, top, cols):
    """A panel of dark wood in a gilt line; at its left a niche lit from above, in which the medal hangs, and the bed of the road."""
    x0, w, h = SHELF
    for y in range(top, top + h):
        for x in range(x0, x0 + w):
            e = min(x - x0, x0 + w - 1 - x, y - top, top + h - 1 - y); cut = (min(x - x0, x0 + w - 1 - x) + min(y - top, top + h - 1 - y))
            if cut < 6: continue                                            # the corners are cut off
            if e == 0 or cut < 8: dot(p, x, y, '0a0510'); continue
            if e == 1 or cut < 10: dot(p, x, y, GOLD[3] if y < top + h / 2 else GOLD[2]); continue
            if e == 2 or cut < 12: dot(p, x, y, GOLD[1]); continue
            if e == 3: dot(p, x, y, '12080e'); continue
            g = .5 + (noise(x * .05, y * .8, 4) - .5) * .5; far = max(0, 1 - math.hypot((x - x0 - 52) / 190, (y - top - 40) / 110)); base = tone(('1c0f1a', '241320', '2c1826', '36202c', '442a34'), g * .55 + far * .42 - (y - top) / h * .14, x, y)
            dot(p, x, y, mix(base, cols[1], .30 * far + .10))
    nx, ny, nw, nh = x0 + 8, top + 8, 88, h - 16; r = nw / 2                # the niche
    for y in range(ny, ny + nh):
        for x in range(nx, nx + nw):
            u, v = x - nx - r + .5, y - ny - r + .5; d = math.hypot(u, v) if v < 0 else abs(u)
            if d > r: continue
            if d > r - 1.2 or y == ny + nh - 1: dot(p, x, y, GOLD[1] if y == ny + nh - 1 else GOLD[4] if u < 0 or v < -r * .6 else GOLD[2]); continue
            if d > r - 2.4: dot(p, x, y, GOLD[1]); continue
            cone = max(0, 1 - abs(u) / (10 + (y - ny) * .52)); glow = max(0, 1 - math.hypot(u, v - 4) / 50); k = .06 + .34 * cone * (1 - (y - ny) / nh * .45) + .44 * glow - (.12 if d > r - 6 else 0)
            dot(p, x, y, tone([mix(cols[0], '08040c', .55)] + cols[:5], k, x, y, 1))
    b(nx + 6, ny + nh - 9, nw - 12, 2, GOLD[4]); b(nx + 6, ny + nh - 7, nw - 12, 5, GOLD[1]); b(nx + 6, ny + nh - 7, nw - 12, 1, GOLD[2])
    x, y, w = x0 + ROAD[0], top + ROAD[1], ROAD[2]                          # the road's bed
    b(x - 4, y - 3, w + 8, 16, '0a0510'); b(x - 3, y - 2, w + 6, 14, GOLD[2]); b(x - 3, y - 2, w + 6, 1, GOLD[4]); b(x - 3, y + 11, w + 6, 1, GOLD[1]); b(x - 1, y - 1, w + 2, 12, '0a0510'); b(x, y, w, 10, '22141e'); b(x, y, w, 3, '150a13'); b(x, y + 9, w, 1, '34222c')
    for x_ in (x - 6, x + w + 2): o(x_ + 2, y + 5, 4, 6, '0a0510'); o(x_ + 2, y + 5, 3, 5, GOLD[2]); o(x_ + 1.4, y + 4, 1.6, 3, GOLD[4])


def stage(p):
    """A proscenium: gilt columns, a carved arch, a swag of velvet above and the lip of the stage below. The opening stays empty."""
    x0, y0, w, h = ARCH; r = w / 2
    q = Clay(24, 268); m = q.lump(tex=lambda x, y: -1.4 if round(x) % 5 == 2 and 22 < y < 240 else 0, soft=1); m.limb(GOLD, (12, 20, 8.6), (12, 246, 9.2)); k = q.lump(z=5, gloss=.8, soft=1.4)
    for y, rr in ((4, 11), (10, 9), (17, 10), (246, 10), (254, 9), (262, 11)): k.ball(GOLD, 12, y, rr, 3.6, rz=4)
    k.ball(SCARLET, 12, 132, 5.4, 7, rz=6); q.fire(); column = kit.im; return column


def swag(w=208):
    """The valance over the stage, in five deep folds with a gold fringe."""
    kit.begin(w, 58); p = kit.im.load()
    for x in range(w):
        t = x / (w - 1) * 5; i = min(4, int(t)); f = t - i; deep = 26 + 22 * math.sin(f * math.pi) * (1 if i != 2 else 1.18)
        for y in range(int(deep)):
            pull = math.sin((y / deep * 4.2 + abs(f - .5) * 1.6) * math.pi); k = .46 + .20 * pull - .30 * abs(f - .5) * 2 * (y / deep) + .14 * (1 - y / deep) - (.22 if min(f, 1 - f) < .05 else 0); dot(p, x, y, tone(VELVET, k, x, y, .7))
        for y in range(int(deep), int(deep) + 7): j = y - int(deep); dot(p, x, y, GOLD[4] if j == 0 else GOLD[1] if j == 1 else (GOLD[3], GOLD[1], GOLD[2])[x % 3] if j < 6 - x % 2 else '000000', 255 if j < 6 - x % 2 else 0)
    im = kit.im
    for i in range(6):                                                    # tassels where the folds meet
        q = Clay(16, 40); t = q.lump(gloss=.8, tex=lambda x, y: -1.1 if round(x) % 3 == 0 and y > 20 else 0); t.ball(GOLD, 8, 7, 5, rz=4); t.limb(GOLD, (8, 13, 3.2), (8, 19, 4.4), (8, 31, 5.4)); q.lump(z=5).ball(SCARLET, 8, 17, 4.6, 1.8, rz=2); q.fire(); at = min(w - 14, max(-2, round(i * (w - 1) / 5) - 8)); im.alpha_composite(kit.im, (max(0, at), 10))
    return im


def lamp_(): q = Clay(22, 44); m = q.lump(gloss=.8, soft=1); m.limb(GOLD, (11, 1, 1.2), (11, 9, 1.2)); m.ball(GOLD, 11, 11, 7, 2.6, rz=3); m.ball(GOLD, 11, 33, 8, 2.8, rz=3); m.ball(GOLD, 11, 37, 4, 3, rz=3); f = q.lump(z=-2, soft=2); f.ball(ramp('b05010 e08020 ffb040 ffd878 fff2b8 ffffff'), 11, 22, 7, 10, rz=9); q.fire(); [b(x, 13, 1, 18, GOLD[1]) for x in (5, 11, 16)]; return kit.im


def glow(im, cx, cy, r, col, most):
    p = im.load()
    for y in range(max(0, cy - r), min(im.height, cy + r)):
        for x in range(max(0, cx - r), min(im.width, cx + r)):
            k = max(0, 1 - math.hypot(x - cx, y - cy) / r) ** 2 * most; k = math.floor(k * 14 + BAYER[(y & 3) * 4 + (x & 3)] / 16) / 14; q = p[x, y]
            if k > 0 and q[3]: p[x, y] = tuple(min(255, round(q[i] + col[i] * k)) for i in range(3)) + (q[3],)


def hall():
    start('hall', W, H); frame(); p = kit.im.load(); wall(p, 20, 38, W - 20, H - 20)
    for y, k in zip(ROWS, ('trade', 'farm', 'fish')): shelf(p, y, KINDS[k][0])
    base = kit.im; x0, y0, w, h = ARCH; r = w / 2
    for y in range(38, 338):                                              # the arch and what lies round it
        for x in range(20, 252):
            u, v = x - x0 - r + .5, y - y0 - r + .5; d = math.hypot(u, v) if v < 0 else abs(u); d = max(d, 0)
            if d < r and y < y0 + h: p[x, y] = (0, 0, 0, 0)
            elif d < r + 8 and y < y0 + h: k = (d - r) / 8; n = 0 if v >= 0 else int(math.degrees(math.atan2(v, u)) * 1.6) % 8; dot(p, x, y, GOLD[0] if k < .12 or k > .9 else tone(GOLD, .35 + .5 * math.sin(k * math.pi) + (.12 if n < 4 else -.08) - .18 * (u > 0), x, y, .5))
    column = stage(p); [base.alpha_composite(column, (at, 70)) for at in (22, 226)]
    d = ImageDraw.Draw(base)
    for y in range(334, 420):                                             # the front of the stage, where the hero's plate hangs
        for x in range(20, 254):
            if y < 342: dot(p, x, y, tone(GOLD, (.9, .75, .6, .5, .4, .3, .2, .08)[y - 334] , x, y, .3)); continue
            e = min(x - 20, 253 - x, 419 - y); g = noise(x * .5, y * .06, 8); k = .30 + .22 * g + (.05 if x % 22 else -.25); dot(p, x, y, tone(WALNUT[:5], k, x, y) if e > 1 else WALNUT[0])
    kit.im = base; kit.d = d; plate()
    base.alpha_composite(swag(), (32, 40)); parts = corners(); [base.alpha_composite(part, at) for part, at in zip(parts, ((2, 20), (W - 48, 20), (2, H - 48), (W - 48, H - 48)))]; base.alpha_composite(crest(), (W // 2 - 160, 0))
    kit.im = base


def plate():
    """The brass-edged plate with the hero's name, level and bar."""
    x, y, w, h = 28, 346, 218, 70; b(x, y, w, h, '0a0510'); b(x + 1, y + 1, w - 2, h - 2, GOLD[3]); b(x + 1, y + 1, w - 2, 1, GOLD[5]); b(x + 2, y + h - 2, w - 3, 1, GOLD[1]); b(x + 2, y + 2, w - 4, h - 4, GOLD[1]); b(x + 3, y + 3, w - 6, h - 6, '12080e'); p = kit.im.load()
    for yy in range(y + 4, y + h - 4):
        for xx in range(x + 4, x + w - 4): dot(p, xx, yy, tone(('1c0d16', '28121c', '361824', '46202c'), .9 - (yy - y) / h * .8 + (noise(xx * .06, yy * .7, 5) - .5) * .4, xx, yy))
    bx, by, bw = 110, 380, 126; b(bx - 3, by - 3, bw + 6, 14, '0a0510'); b(bx - 2, by - 2, bw + 4, 12, GOLD[2]); b(bx - 2, by - 2, bw + 4, 1, GOLD[4]); b(bx - 1, by - 1, bw + 2, 10, '0a0510'); b(bx, by, bw, 8, '22141e'); b(bx, by, bw, 2, '150a13')


# ---- behind the hero ---------------------------------------------------------------------------------------------------------------------

BURSTS = 6
def burst(f):
    """Rays that turn round the hero, and the floor of the stage with their shine on it."""
    _, _, w, h = ARCH; start(f'burst-{f}', w, h); p = kit.im.load(); cx, cy, floor = w / 2 - .5, 138, 236
    for y in range(h):
        for x in range(w):
            if y < floor: Y, dim = y, 1
            else: Y, dim = floor - (y - floor) * 2.6, .52
            d = math.hypot(x - cx, (Y - cy) * .92); a = math.degrees(math.atan2(Y - cy, x - cx)); ray = ((a + f * 30 / BURSTS) % 30) < 15; wide = .16 if ray else -.02
            k = max(0, 1 - d / 172) ** 1.35 * .84 + wide * min(1, d / 40) * max(.25, 1 - d / 210); k *= dim
            if y >= floor: k -= .06 * (((y - floor) // 6) % 2) + (.10 if y == floor else 0)
            dot(p, x, y, tone(BEAM, k, x, y, .7))


def pedestal():
    q = Clay(132, 54); m = q.lump(soft=.6, tex=lambda x, y: (noise(x / 7, y / 5, 3) - .5) * 1.2)
    for y, rx, ry in ((42, 62, 9), (37, 62, 9), (30, 50, 8), (24, 50, 8)): m.ball(STONE, 66, y, rx, ry, rz=7, z=-y * .02)
    m.limb(STONE, (18, 25, 8), (114, 25, 8)); m.limb(STONE, (8, 39, 8), (124, 39, 8)); q.fire(); p = kit.im.load(); im = kit.im
    out = Image.new('RGBA', im.size); kit.im = out; kit.d = ImageDraw.Draw(out); g = out.load()
    def drum(cx, top, rx, ry, high, cols, seed):                          # a round step: its side, then its top
        for x in range(int(cx - rx), int(cx + rx) + 1):
            u = (x + .5 - cx) / rx
            if abs(u) >= 1: continue
            e = math.sqrt(1 - u * u) * ry
            for y in range(int(top + e), int(top + e + high)): k = .62 - .45 * (u + .35) ** 2 + (noise(x / 6, y / 4, seed) - .5) * .16 - (y - top - e) / high * .16; dot(g, x, y, tone(cols, k, x, y, .5))
            for y, col in ((int(top + e + high) - 1, GOLD[1]), (int(top + e + high) - 2, GOLD[3] if u < .3 else GOLD[2]), (int(top + e), GOLD[2]), (int(top + e) + 1, GOLD[4] if u < .3 else GOLD[3]), (int(top + e) + 2, GOLD[1])): dot(g, x, y, col)
        for y in range(int(top - ry), int(top + ry) + 1):
            for x in range(int(cx - rx), int(cx + rx) + 1):
                u, v = (x + .5 - cx) / rx, (y + .5 - top) / ry
                if u * u + v * v < 1: r = math.hypot(u, v); dot(g, x, y, tone(cols, .74 + .2 * (1 - r) - .12 * u + (noise(x / 9, y / 3, seed + 1) - .5) * .1, x, y, .5) if r < .86 or r > .94 else GOLD[3])
    drum(66, 30, 64, 11, 10, STONE, 3); drum(66, 16, 48, 9, 12, STONE, 6)
    for y in range(8, 26):                                                # a red cloth on the top
        for x in range(26, 107):
            u, v = (x + .5 - 66) / 36, (y + .5 - 16) / 6.4
            if u * u + v * v < 1: dot(g, x, y, tone(VELVET, .62 + .2 * (1 - math.hypot(u, v)) - .1 * u, x, y, .5) if u * u + v * v < .84 else GOLD[4])
    hold('pedestal')


def curtain():
    """Half of the curtain, with its gold hem along the inner edge. The other half is the same, mirrored."""
    w, h = 100, 284; start('curtain', w, h); p = kit.im.load()
    for x in range(w):
        fold = math.sin(x / 100 * 7 * math.tau + .6) * .5 + math.sin(x / 100 * 3 * math.tau) * .2
        for y in range(h): k = .44 + .30 * math.sin(x / 100 * 7 * math.tau + .6 + math.sin(y / 60) * .25) + .08 * math.sin(x * .9 + y * .02) - .18 * (y / h) + (.10 if y < 40 else 0); dot(p, x, y, tone(VELVET, k, x, y, .7))
        low = 268 + round(fold * 5)
        for y in range(low, h): dot(p, x, y, '000000', 0)
        for y in range(low - 14, low): j = y - low + 14; dot(p, x, y, (GOLD[4], GOLD[2], GOLD[1])[j] if j < 3 else VELVET[2] if j < 5 else (GOLD[3], GOLD[1], GOLD[2])[x % 3])
    for y in range(h - 24): [dot(p, w - 1 - i, y, col) for i, col in enumerate((GOLD[1], GOLD[4] if y % 6 < 4 else GOLD[2], GOLD[3], GOLD[1]))]


# ---- medals ------------------------------------------------------------------------------------------------------------------------------

M = 96
def torus(p, cx, cy, r0, r1, cols, gloss=.25, wave=0, turns=0):
    """A round moulding lit from the top left."""
    mid, half = (r0 + r1) / 2, (r1 - r0) / 2
    for y in range(M):
        for x in range(M):
            u, v = x + .5 - cx, y + .5 - cy; d = math.hypot(u, v); a = math.atan2(v, u); t = (d - mid) / half
            if abs(t) > 1: continue
            n = math.sqrt(1 - t * t); nx, ny = u / d * t, v / d * t; k = .30 + .52 * max(0, -.5 * nx - .66 * ny + .56 * n) + wave * math.sin(a * turns) + gloss * max(0, -.5 * nx - .66 * ny + .56 * n - .86) * 5; dot(p, x, y, tone(cols, k, x, y, .5))


def medal(t):
    """The setting of a medal: iron, bronze, silver, gold and the crowned one. The middle is open for the seal and the ring of experience."""
    cx = cy = 48; cols = (IRON, BRONZE, SILVER, GOLD, GOLD)[t]; q = Clay(M, M)
    if t >= 1:                                                            # ribbon ends
        r = (None, KINDS['fish'][0], KINDS['trade'][0], SCARLET, SCARLET)[t]
        for s in (-1, 1): n = q.lump(z=-14); n.slab(r, [(48 + s * 4, 70), (48 + s * 20, 66), (48 + s * 27, 91), (48 + s * 19, 87), (48 + s * 13, 94)], rise=2); n = q.lump(z=-13); n.slab(GOLD, [(48 + s * 11, 72), (48 + s * 13, 72), (48 + s * 20, 88), (48 + s * 18, 88)], rise=1)
    if t >= 2:                                                            # laurel
        leaf = SILVER if t == 2 else GOLD
        for s in (-1, 1):
            for i in range(10):
                a = math.radians(74 - i * 14.5); x, y = 48 + s * math.cos(a) * 37, 48 + math.sin(a) * 37
                for side, turn in ((3.0, 34), (-2.4, -30)): g = q.lump(z=-8 + i * .3 + (side > 0), gloss=.8); g.ball(leaf, x + s * math.cos(a) * side, y + math.sin(a) * side, 5.4, 2.1, rz=2, a=(math.degrees(a) - 90 + turn) * s + (0 if s > 0 else 180))
    if t == 4:                                                            # rays between the leaves, and a crown
        for i in range(16):
            a = math.radians(i * 22.5 + 11.25); g = q.lump(z=-20, gloss=1); long = 47 if i % 2 else 43; g.slab(GOLD[1:] + GOLD[5:], [(48 + math.cos(a - .09) * 28, 48 + math.sin(a - .09) * 28), (48 + math.cos(a) * long, 48 + math.sin(a) * long), (48 + math.cos(a + .09) * 28, 48 + math.sin(a + .09) * 28)], rise=1.4)
    q.fire(); p = kit.im.load(); torus(p, cx, cy, 24, 26.4, cols); torus(p, cx, cy, 30.6, 35.6, cols, .3, .10 if t else 0, 36)
    for y in range(M):                                                    # the bed of the ring, and the open middle
        for x in range(M):
            d = math.hypot(x + .5 - cx, y + .5 - cy)
            if d < 23.6: p[x, y] = (0, 0, 0, 0)
            elif 26.2 < d < 30.8: dot(p, x, y, '140a14' if d < 28 else '241722')
    if t == 0:
        for i in range(8): a = i * math.pi / 4; x, y = 48 + math.cos(a) * 33, 48 + math.sin(a) * 33; b(x - 1.5, y - 1.5, 3, 3, IRON[1]); b(x - 1.5, y - 1.5, 2, 2, IRON[5])
    im = kit.im; q = Clay(M, M)
    if t in (1, 2, 3): s_ = q.lump(gloss=1); r_ = 6 + t; s_.slab(cols, [(48 + math.cos(math.radians(-90 + i * 36)) * (r_ if i % 2 == 0 else r_ * .45), 13 + math.sin(math.radians(-90 + i * 36)) * (r_ if i % 2 == 0 else r_ * .45)) for i in range(10)], rise=2.4)
    if t == 4:
        k = q.lump(gloss=1, soft=1); k.slab(GOLD, [(32, 18), (28, 4), (38, 10), (48, 0), (58, 10), (68, 4), (64, 18)], rise=2.4); k = q.lump(z=3, gloss=1); k.limb(GOLD, (33, 18, 2.6), (63, 18, 2.6))
        for x, col in ((38, KINDS['fish'][0]), (48, SCARLET), (58, KINDS['farm'][0])): q.lump(z=6, gloss=1.4).ball(col, x, 17.6, 2.7, 2.4, rz=2)
    if t >= 3: g = q.lump(z=4, gloss=1.4); g.ball(SCARLET, 48, 80, 5, 4.4, rz=3); r = q.lump(z=2, gloss=1); r.ball(GOLD, 48, 80, 7.4, 6.6, rz=2.4)
    q.fire(); im.alpha_composite(kit.im); kit.im = im; hold(f'medal-{t}')


def seal(kind):
    """The enamel in the middle of a medal with what the level is for, in gold."""
    n = 52; start('seal-' + kind, n, n); p = kit.im.load(); cols = KINDS[kind][0]
    for y in range(n):
        for x in range(n):
            u, v = x + .5 - 26, y + .5 - 26; d = math.hypot(u, v)
            if d < 25: ray = .05 if int(math.degrees(math.atan2(v, u)) + 360) // 15 % 2 else 0; dot(p, x, y, tone(cols, .60 - .5 * (d / 25) ** 2 - .006 * (u + v) + ray, x, y))
    im = kit.im; q = Clay(n, n)
    if kind == 'farm':
        for s, a in ((-1, -30), (1, 30), (0, 0)):                         # three ears of wheat, grain by grain, and the band that holds them
            lean = math.radians(a); base = 6 if not s else 0; at = lambda k: (26 + math.sin(lean) * k, 40 - math.cos(lean) * k); q.lump(z=base - 3, soft=.6).limb(GOLD, (*at(-3), 1), (*at(16), 1))
            for i in range(4):
                for side in (-1, 1): x, y = at(13 + i * 4.4); g = q.lump(z=base + 4 - i, gloss=.9); g.ball(GOLD, x + side * math.cos(lean) * 2.7, y + side * math.sin(lean) * 2.7, 3.4, 2.1, rz=2.4, a=a - 90 + side * 30)
            g = q.lump(z=base - 1, gloss=.9); g.ball(GOLD, *at(31), 3.6, 2.0, rz=2, a=a - 90)
        k = q.lump(z=5); k.limb(SCARLET, (21, 37, 2), (31, 37, 2)); q.lump(z=-2).limb(GOLD, (18, 44, 1), (24, 38, 1)); q.lump(z=-2).limb(GOLD, (34, 44, 1), (28, 38, 1))
    if kind == 'fish':
        g = q.lump(z=3, gloss=.8, soft=2, tex=lambda x, y: .8 if (round(x) + round(y) // 3 * 2) % 4 == 0 and x < 33 else 0); g.limb(GOLD, (36, 17, 4.4), (31, 16, 6.4), (24, 19, 6.2), (18, 26, 4), (14.6, 32, 2.2)); t = q.lump(z=1, gloss=.6); t.slab(GOLD, [(15, 31), (6.6, 32), (11, 36), (13, 43), (17, 34)], rise=1.6); f = q.lump(z=1); f.slab(GOLD, [(30, 10), (22, 8), (18, 17), (26, 14)], rise=1.4); f = q.lump(z=6); f.slab(GOLD, [(27, 21), (25, 28), (20, 27)], rise=1.2)
        q.mark(36, 14, '1a0c10', 2, 2); q.mark(36, 14, 'ffffff', 1, 1); sea = ramp('1c4a78 2a72a4 4aa4cc 8cd4e4 d4f6f4 ffffff')
        w = q.lump(z=4, soft=1.4); w.limb(sea, (9, 40, 2.6), (15, 37.6, 2.8), (21, 40, 2.6), (27, 37.6, 2.8), (33, 40, 2.6), (39, 37.6, 2.8), (43, 39, 2)); [q.mark(x, y, 'e8fbff', 1, 2) for x, y in ((21, 33), (27, 31), (32, 32), (38, 28))]
    if kind == 'trade':
        g = q.lump(z=0, soft=2, tex=lambda x, y: (noise(x / 4, y / 6, 2) - .5) * .8); LEATHER = ramp('3a1a10 68341c 98582c c4844a e4b47c fae0b4'); g.ball(LEATHER, 26, 32, 12.6, 10.4, rz=9); g.limb(LEATHER, (26, 24, 7), (26, 16.6, 4)); g.ball(LEATHER, 26, 12, 7.6, 3.2, rz=3); q.lump(z=6, gloss=.8).limb(GOLD, (20.6, 17.6, 1.6), (31.4, 17.6, 1.6))
        k = q.lump(z=11, gloss=1); k.ball(GOLD, 26, 31.6, 6.6, rz=1.8); [q.mark(x, y, GOLD[1], w, h) for x, y, w, h in ((24, 28, 4, 1), (23, 29, 1, 5), (24, 34, 4, 1), (27, 32, 1, 2), (26, 31, 2, 1))]
        for x, y in ((11, 40), (15.6, 42.4), (38, 41.4), (42, 39)): q.lump(z=12 + y * .1, gloss=1).ball(GOLD, x, y, 4.4, 2.4, rz=1.6)
    if kind == 'hero':
        for s in (-1, 1): g = q.lump(z=s, gloss=1); X = lambda v: 26 + s * v; g.slab(SILVER, [(X(-10.6), 31), (X(-13), 28.6), (X(11), 6.6), (X(15), 5), (X(13.6), 9)], rise=1.6); h = q.lump(z=2 + s, gloss=.8); h.limb(GOLD, (X(-16), 28, 1.6), (X(-8), 36, 1.6)); h.limb(ramp('2a120c 4a2214 6e3a20 925430 b87a4c dcaa7c'), (X(-12.6), 32.6, 1.6), (X(-17), 37, 1.6)); h.ball(GOLD, X(-18), 38, 2.2)
        k = q.lump(z=5, gloss=.8); k.slab(GOLD, [(16, 18), (26, 14.6), (36, 18), (36, 29), (32, 37), (26, 42), (20, 37), (16, 29)], rise=2); k = q.lump(z=7, gloss=.8); k.slab(SCARLET, [(18.6, 20), (26, 17.4), (33.4, 20), (33.4, 28.6), (30, 35), (26, 38.6), (22, 35), (18.6, 28.6)], rise=2)
        k = q.lump(z=9, gloss=1); k.slab(GOLD, [(26 + math.cos(math.radians(-90 + i * 36)) * (6 if i % 2 == 0 else 2.7), 27.4 + math.sin(math.radians(-90 + i * 36)) * (6 if i % 2 == 0 else 2.7)) for i in range(10)], rise=1.6)
    q.fire(); im.alpha_composite(kit.im); p = im.load()
    for y in range(n):                                                    # a gleam on the enamel
        for x in range(n):
            u, v = x + .5 - 26, y + .5 - 26; d = math.hypot(u, v)
            if 21 < d < 23 and -2.9 < math.atan2(v, u) < -1.7: q_ = p[x, y]; p[x, y] = tuple(min(255, a + 80) for a in q_[:3]) + (255,)
    kit.im = im; kinds['seal-' + kind] = im


def ring():
    """The ring of experience inside a medal's setting; white, so that the page can colour it."""
    start('ring', 64, 64); p = kit.im.load()
    for y in range(64):
        for x in range(64):
            d = math.hypot(x + .5 - 32, y + .5 - 32)
            if 26.3 < d < 30.7: dot(p, x, y, 'ffffff' if d < 28 else 'e2e2e2' if d < 29.6 else 'b0b0b0')


# ---- the road ----------------------------------------------------------------------------------------------------------------------------

def flow(kind):
    """The colour that fills a road, brighter the further it goes."""
    for name, w, h in ((f'flow-{kind}', ROAD[2], 10),) if kind != 'hero' else (('flow-hero', 126, 8),):
        start(name, w, h); p = kit.im.load(); cols = GOLD[1:] if kind == 'hero' else KINDS[kind][0][1:]
        for x in range(w):
            for y in range(h): k = .30 + .44 * x / w + (.34 if y == 1 else .16 if y in (0, 2) else -.06 * (y - 3)) + .05 * math.sin((x + y * 1.4) / 7); dot(p, x, y, tone(cols, k, x, y, .6))


def gleam():
    start('gleam', 26, 10); p = kit.im.load()
    for y in range(10):
        for x in range(26): u = (x + y * .8 - 16) / 9; k = max(0, 1 - abs(u)); dot(p, x, y, 'fff8dc', math.floor(k * 6) * 28)


def badge(on):
    """The setting of a reward on the road: lit when it has been reached."""
    start('badge-on' if on else 'badge-off', 34, 36); q = Clay(34, 36); six = lambda r: [(17 + math.cos(math.radians(60 * i - 90)) * r, 17 + math.sin(math.radians(60 * i - 90)) * r) for i in range(6)]
    g = q.lump(gloss=1); g.slab(GOLD if on else IRON, six(16), rise=2.6); q.fire(); im = kit.im; d = ImageDraw.Draw(im); d.polygon(six(11.6), fill=c('3a1c10' if on else '0e0a14')); d.polygon(six(10.8), fill=c('84401c' if on else '1c1724')); p = im.load()
    if on:
        for y in range(36):
            for x in range(34):
                if p[x, y][:3] == (0x84, 0x40, 0x1c): dot(p, x, y, tone(('10162e', '1a2648', '2a3e6a', '406090', '6488b4'), .95 - math.hypot(x - 17, y - 14) / 14, x, y))
    kinds['badge-on' if on else 'badge-off'] = im


def icons():
    """What a reward is, 18 dots wide."""
    def icon(name, make): q = Clay(20, 20); make(q); q.fire(); hold('gift-' + name)
    G = GOLD
    CARROT = ramp('5a1e0a 9a3a10 d05c18 f08430 ffb060 ffe0a8')
    def carrots(q, body=CARROT, leaf=LEAFY):
        for s, z in ((-1, 0), (1, 5)): X = lambda v: 10 + s * v; g = q.lump(z=z, gloss=.6); g.limb(body, (X(3.6), 8, 2.7), (X(-1), 13, 2), (X(-4), 17, .7)); t = q.lump(z=z + 1); [t.limb(leaf, (X(4), 6.6, .8), (X(4 + a), 1.6 + abs(a - 2) * .5, 1)) for a in (0, 2.4, 4.6)]
    icon('crops', carrots)
    icon('gold', lambda q: carrots(q, G, G))
    def glass(q):
        k = q.lump(gloss=.6); k.slab(ramp('2a4a6c 4a7ca4 80b4d0 b4dcec e4f8fc ffffff'), [(5, 4), (15, 4), (15, 6.6), (11, 10), (15, 13.4), (15, 16), (5, 16), (5, 13.4), (9, 10), (5, 6.6)], rise=1.4); s = q.lump(z=2); s.slab(G, [(6.4, 15.6), (13.6, 15.6), (10, 11.4)], rise=1); s.slab(G, [(7.4, 6.6), (12.6, 6.6), (10, 9.4)], rise=1)
        for y in (3, 17): q.lump(z=4, gloss=.8).limb(G, (4, y, 1.4), (16, y, 1.4))
    icon('time', glass)
    def star(q): k = q.lump(gloss=1); k.slab(G, [(10 + math.cos(math.radians(-90 + i * 36)) * (9 if i % 2 == 0 else 4), 10.6 + math.sin(math.radians(-90 + i * 36)) * (9 if i % 2 == 0 else 4)) for i in range(10)], rise=2.6)
    icon('exp', star)
    def fish(q, cols, crown=False):
        g = q.lump(z=1, gloss=.8); y = 12 if crown else 10; g.ball(cols, 11.6, y, 6.6, 4, rz=3); g.limb(cols, (7, y, 2.2), (4, y, 1)); g.slab(cols, [(5, y), (1, y - 4), (1.6, y), (1, y + 4)], rise=1.2); q.lump(z=0).slab(cols, [(9, y - 3), (13, y - 6), (15, y - 2.6)], rise=1); q.mark(15, y - 1, '140a14', 1, 1)
        if crown: k = q.lump(z=5, gloss=1); k.slab(G, [(8, 6.6), (7, 1), (10, 3.6), (12, .4), (14, 3.6), (17, 1), (16, 6.6)], rise=1.4)
    icon('fish', lambda q: fish(q, ramp('3a184e 5c2a74 9450a4 c07cc4 e4b0e0 fce4f8'))); icon('legend', lambda q: fish(q, G, True))
    def house(q): w = q.lump(); w.slab(ramp('6a4a34 946c48 bc9466 dcbc88 f4dcac fff4d4'), [(4.6, 9), (15.4, 9), (15.4, 17.6), (4.6, 17.6)], rise=1.2); r = q.lump(z=3, gloss=.5); r.slab(SCARLET, [(10, 1), (19, 10), (1, 10)], rise=1.6); q.mark(9, 13, '3a1a10', 3, 5); q.mark(9, 13, 'ffcf6a', 2, 2)
    icon('house', house)
    CREAMY, SKY, NIGHT, STEEL = ramp('6a4a34 946c48 bc9466 dcbc88 f4dcac fff4d4'), KINDS['fish'][0], KINDS['trade'][0], SILVER
    def carousel(q):
        w = q.lump(); w.ball(SCARLET, 10, 17, 8, 2, rz=2); [q.lump(z=1).limb(G, (x, 9, .8), (x, 16, .8)) for x in (4, 10, 16)]; t = q.lump(z=4, gloss=.6, paint=lambda x, y: CREAMY if int(x / 2.6) % 2 else None); t.slab(SCARLET, [(10, 1.6), (19, 8), (17.6, 10.4), (2.4, 10.4), (1, 8)], rise=1.6); q.lump(z=6, gloss=1).ball(G, 10, 2, 1.6)
        for x in (7, 13): h = q.lump(z=3); h.ball(CREAMY, x, 14, 1.9, 1.3); h.limb(CREAMY, (x + 1, 13.4, .8), (x + 2, 12, .8))
    icon('carousel', carousel)
    def coaster(q):
        [q.lump(z=-2).limb(STEEL, (x, y, .7), (x, 18, .7)) for x, y in ((4, 14), (10, 15), (16, 14))]; k = q.lump(gloss=.8, soft=.4); k.limb(SCARLET, *[(10 + math.cos(t * math.pi / 8) * 5.6, 8.4 + math.sin(t * math.pi / 8) * 6.2, 1.1) for t in range(17)]); k = q.lump(z=2, gloss=.8, soft=.4); k.limb(SCARLET, (1, 11, 1.1), (4, 14, 1.1), (10, 15, 1.1), (16, 14, 1.1), (19, 11, 1.1))
        c_ = q.lump(z=6, gloss=.8); c_.slab(G, [(6.4, 9.6), (13.6, 9.6), (12.6, 13.4), (7.4, 13.4)], rise=1.4); [q.mark(x, 8, 'ffd8a8', 2, 2) for x in (7, 11)]
    icon('coaster', coaster)
    def haunted(q):
        g = q.lump(gloss=.3, soft=1.4); PALE_ = ramp('5a5078 8a82ac b8b2d4 dcd8ee f4f2fc ffffff'); g.ball(PALE_, 10, 8, 6, 6.6, rz=5); g.limb(PALE_, (10, 9, 6), (10, 13, 6)); [g.ball(PALE_, x, 17, 1.9, 2) for x in (5.6, 10, 14.4)]; [q.mark(x, 7, '1a1026', 2, 3) for x in (7, 12)]; q.mark(9, 12, '1a1026', 2, 2)
    icon('haunted', haunted)
    def mansion(q):
        w = q.lump(); w.slab(CREAMY, [(2, 9), (18, 9), (18, 18), (2, 18)], rise=1.2); w = q.lump(z=2); w.slab(CREAMY, [(6.6, 6), (13.4, 6), (13.4, 18), (6.6, 18)], rise=1.2); k = q.lump(z=3, gloss=.5); k.slab(SKY, [(10, 0), (15, 7), (5, 7)], rise=1.4); [q.lump(z=1).slab(SKY, [(x, 5.4), (x + 3.4, 10), (x - 3.4, 10)], rise=1) for x in (3.6, 16.4)]
        q.mark(9, 14, '3a1a10', 2, 4); [q.mark(x, y, 'ffcf6a', 2, 2) for x, y in ((3, 12), (15, 12), (9, 9))]
    icon('mansion', mansion)
    def water(q):
        s_ = q.lump(z=2, gloss=.8, soft=.6); s_.limb(G, (4, 3, 1.8), (6, 8, 1.8), (12, 9, 1.8), (13, 13, 1.8)); [q.lump().limb(STEEL, (x, 4, .6), (x, 16, .6)) for x in (3, 7)]; w = q.lump(z=4, gloss=.8); w.limb(SKY, (2, 17, 2), (6, 15.4, 2), (10, 17, 2), (14, 15.4, 2), (18, 17, 2)); [q.mark(x, y, 'e8fbff', 1, 2) for x, y in ((11, 13), (16, 11), (17, 13))]
    icon('water', water)
    def zoo(q): f = q.lump(gloss=.6, soft=1); f.ball(ramp('3a1c10 6a3418 9c5424 cc7c38 eca85c ffd498'), 10, 13, 5.6, 4.6, rz=3); [f.ball(ramp('3a1c10 6a3418 9c5424 cc7c38 eca85c ffd498'), x, y, 2.1, 2.7, rz=2, a=a) for x, y, a in ((3.4, 9, -24), (7.4, 4.6, -8), (12.6, 4.6, 8), (16.6, 9, 24))]
    icon('zoo', zoo)
    def park(q):
        for x, y in ((4, 8), (16, 8), (10, 5)): w = q.lump(z=2 if x == 10 else 0); w.slab(NIGHT[1:] + NIGHT[5:], [(x - 2.6, y), (x + 2.6, y), (x + 2.6, 18), (x - 2.6, 18)], rise=1.4); k = q.lump(z=4, gloss=.8); k.slab(G, [(x, y - 5.4), (x + 3.4, y + .6), (x - 3.4, y + .6)], rise=1.2)
        w = q.lump(z=1); w.slab(NIGHT[1:] + NIGHT[5:], [(3, 12), (17, 12), (17, 18), (3, 18)], rise=1.2); q.mark(9, 14, 'ffcf6a', 3, 4)
    icon('park', park)
    q = Clay(14, 15); k = q.lump(gloss=.6, soft=.6); k.limb(IRON, (4, 7, 1.2), (4, 4, 1.2), (7, 2, 1.2), (10, 4, 1.2), (10, 7, 1.2)); k = q.lump(z=2, gloss=.8); k.slab(GOLD, [(1.6, 6.6), (12.4, 6.6), (12.4, 14), (1.6, 14)], rise=1.6); q.mark(6, 9, '2a120c', 2, 3); q.fire(); hold('lock')


def twinkle():
    for f, r in enumerate((2, 4, 6, 4)):
        start(f'twinkle-{f}', 15, 15)
        for a, e in ((1, 0), (-1, 0), (0, 1), (0, -1)): l([(7, 7), (7 + a * r, 7 + e * r)], 'fff2b0' if r > 2 else 'ffe08a')
        if r > 3: b(6, 6, 3, 3, 'fffbe4')
        if r > 5: [b(7 + a, 7 + e, 1, 1, 'ffe08a') for a in (-2, 2) for e in (-2, 2)]
        b(7, 7, 1, 1, 'ffffff')


def lamps():
    kit.im = lamp_(); hold('lamp')


def pack(sheet='Honours'):
    wide = 1024; x = y = tall = 0; at = {}
    for n in sorted(order, key=lambda k: (-kinds[k].height, -kinds[k].width)):
        w, h = kinds[n].size
        if x + w + 2 > wide: x, y, tall = 0, y + tall + 2, 0
        at[n] = (x, y); x += w + 2; tall = max(tall, h)
    high = (y + tall + 4) // 4 * 4; out = Image.new('RGBA', (wide, high)); [out.paste(kinds[n], q) for n, q in at.items()]; out.save(os.path.join(OUT, sheet + '.png'), optimize=True)
    with open(os.path.join(OUT, sheet + '.txt'), 'w') as f: f.writelines('%s %d %d %d %d\n' % (n, *at[n], *kinds[n].size) for n in order)
    print(len(order), 'pictures,', wide, 'x', high)


def main():
    hall(); [burst(f) for f in range(BURSTS)]; pedestal(); curtain(); [medal(t) for t in range(5)]; [seal(k) for k in KINDS]; ring(); [flow(k) for k in KINDS]; gleam(); badge(True); badge(False); icons(); twinkle(); lamps(); pack()


if __name__ == '__main__': main()
