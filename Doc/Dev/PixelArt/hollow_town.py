"""The houses of Plumhollow: fronts of rich Chinese halls that grow out of green knolls, because its people live dug into hills.
    python3 hollow_town.py [names]     a look at them (hollow_look.png)
    python3 hollow_town.py pack        writes HollowTown.png/.txt and HollowSolids.txt"""
import math, os, random, sys
from PIL import Image
import kit
from kit import b, begin, dark, keep, l, lamp, light, mix, o, poly
from clay import noise
from tudor import tone
import hollow as z
from hollow import (AMBER, BLUE, DARKWOOD, GILT, GLOW, GREY, JADE, LEAF, MARBLE, PLUM, RED, ROSE, STONE, WHITE, beam, blossom, brackets, column, hexa, lantern, lattice, moon, paper, plaque, put, rafters, rail, roof, stairs, stamp, terrace, wall)

INK = '22233b'
GOLDEN = GILT[:1] + GILT + ['fffbe4']                                               # gold with seven tones, for what is made of stone elsewhere


# ---- green things that belong to the houses --------------------------------------------------------------------------------------------------------
def knoll(cx, g, w, h, seed=1, ramp=LEAF, stones=True, flat=2.4):
    """A round green hill, the back of every house here. Tufts in rows, light from the top left, stones at its foot."""
    r = random.Random(seed); px = kit.im.load(); W, H = kit.im.size; hw = w / 2
    for x in range(max(0, int(cx - hw)), min(W, int(cx + hw) + 1)):
        u = (x + .5 - cx) / hw; top = g - h * max(0, 1 - abs(u) ** flat) ** (1 / 1.7) - 3 * (noise(x / 9, 1, seed) - .5) - 2 * (noise(x / 2.5, 2, seed) - .5)
        for y in range(max(0, int(top)), min(H, g)):
            v = (g - y) / h; row = y + 2.5 * math.sin(x / 7 + seed) + 4 * noise(x / 6, y / 9, seed); tuft = (row % 7) / 7; n = noise(x / 2.2, y / 2.6, seed + 4)
            k = 2.5 + 1.6 * v - 1.0 * u + (1.1 - 1.7 * tuft) * .75 + (n - .5) * 1.9 - (1.3 if y > g - 5 else 0); px[x, y] = tone(ramp, k + (1 if y - top < 2 else 0))
    if stones:
        for i in range(int(w / 16)):
            x = cx - hw + 6 + i * 16 + r.uniform(-4, 4); s = r.uniform(4, 8)
            if abs(x - cx) < hw - 3: o(x, g - s * .5, s, s * .75, STONE[1]); o(x - 1, g - s * .5 - 1, s - 1, s * .75 - 1, STONE[3]); o(x - 2, g - s * .5 - 2, s * .5, s * .32, STONE[5])


def pine(x, g, h, seed=1, lean=0.0, ramp=None, airy=False):
    """An old pine with flat clouds of needles, as they stand on the edges of cliffs."""
    r = random.Random(seed); R = ramp or JADE[:1] + LEAF[1:]; pts = [(x, g)]; a = lean
    for i in range(6): a += r.uniform(-.55, .55); pts.append((pts[-1][0] + a * h / 9 + lean * h / 14, pts[-1][1] - h / 6.4))
    for i in range(6): w = max(2, h / 13 * (1 - i / 8)); l([pts[i], pts[i + 1]], DARKWOOD[1], round(w + 1)); l([(pts[i][0] - w / 4, pts[i][1]), (pts[i + 1][0] - w / 4, pts[i + 1][1])], DARKWOOD[4], max(1, round(w / 2)))
    pads = []
    for i in (2, 3, 4, 5, 6): s = (-1) ** i * (1 - i * .10); q = pts[i]; e = (q[0] + s * h * r.uniform(.24, .36), q[1] - h * r.uniform(0, .05)); l([q, e], DARKWOOD[2], 2); pads.append((*e, h * (.30 - .028 * i), h * .088)); airy or pads.append((q[0] + s * h * .06, q[1] - h * .07, h * (.25 - .022 * i), h * .08))
    pads.append((pts[6][0], pts[6][1] - 2, h * .19, h * .09))
    for (cx, cy, rx, ry) in sorted(pads, key=lambda p: -p[1]): pad(cx, cy, rx, ry, R, seed + int(cx))


def pad(cx, cy, rx, ry, R=LEAF, seed=1, up=.8):
    px = kit.im.load(); W, H = kit.im.size
    for y in range(max(0, int(cy - ry * 1.3)), min(H, int(cy + ry * 1.2) + 1)):
        for x in range(max(0, int(cx - rx - 2)), min(W, int(cx + rx + 3))):
            u, v = (x + .5 - cx) / rx, (y + .5 - cy) / ry; q = u * u + v * v * (1 if v < 0 else 1.9) + (noise(x / 2.4, y / 2.1, seed) - .5) * .55
            if q < 1: px[x, y] = tone(R, 3.3 - 1.5 * v * up - .7 * u + (noise(x / 1.9, y / 1.4, seed + 2) - .5) * 2.0)


def bush(x, g, r, seed=1, ramp=LEAF): pad(x, g - r * .6, r, r * .72, ramp, seed, 1.1)


def bamboo(x, g, h, n=5, seed=1, leafy=9):
    r = random.Random(seed)
    if leafy > 9:                                                                  # stalks in the shade behind the others
        for i in range(n): a = x + (i - n / 2) * 5 + 3; t = h * r.uniform(.6, .92); s = r.uniform(-.1, .1); [b(a + s * y * y / t, g - y, 2, 1, LEAF[1 if y % 13 else 0]) for y in range(int(t))]; [pad(a + s * t * .7 + r.uniform(-9, 9), g - t * r.uniform(.6, 1.0), r.uniform(6, 10), r.uniform(3, 5), LEAF[:1] + LEAF[:6], i * 7 + j) for j in range(4)]
    for i in range(n):
        a = x + (i - n / 2) * 5 + r.uniform(-1, 1); t = h * r.uniform(.78, 1); s = r.uniform(-.12, .12); K = JADE if i % 2 else LEAF
        for y in range(int(t)): xx = a + s * y * y / t; b(xx, g - y, 2, 1, K[4 if y % 11 else 1]); b(xx, g - y, 1, 1, K[5 if y % 11 else 2])
        for j in range(leafy): y = t * r.uniform(.42, 1); xx = a + s * y * y / t; d = r.choice((-1, 1)); L = r.randint(6, 11); [b(xx + d * k, g - y + k * .45, 2, 1, LEAF[r.choice((3, 4, 5))]) for k in range(L)]


# ---- a hall ---------------------------------------------------------------------------------------------------------------------------------------
def hall(cx, foot, bays, bay, high, tiles, wood=RED, panel=RED, plaster=None, roofh=36, over=26, ridge=.6, lift=12, open_=None, lat=('square', 'diamond'), crest='pearl', beasts=3, lanterns=True, col=6, tails=True, sill=0.40, seed=0, fill=True):
    """Columns, painted beams and one roof; returns the line above its ridge. open_: which bays are doors; panel: the woodwork between the columns, plaster: a wall instead."""
    cx = round(cx); half = bays * bay / 2; y0 = foot - high; mid = (bays - 1) / 2; doors = (mid,) if open_ is None else open_
    if fill:
        if plaster: wall(cx - half, y0, half * 2, high, plaster, foot=7, seed=seed + 3)
        else: b(cx - half, y0, half * 2, high, panel[1]); b(cx - half, y0 + 7, half * 2, 1, panel[2])
        for i in range(bays):
            x = cx - half + i * bay; a = x + 6; w = bay - 12
            if i in doors: b(a - 2, y0 + 8, w + 4, high - 8, DARKWOOD[0]); paper(round(a), round(y0 + 10), round(w), round(high - 10)); lamp(x + bay / 2, foot - high * .45, bay * .8)
            elif plaster: lattice(a + 1, y0 + 13, w - 2, high * (1 - sill) - 4, lat[(i + (i > mid)) % len(lat)], wood=wood)
            else: q = high * sill; b(a - 1, foot - q, w + 2, q, panel[2]); b(a + 1, foot - q + 3, w - 2, q - 6, panel[3]); b(a + 1, foot - q + 3, w - 2, 1, panel[1]); b(a + 1, foot - 4, w - 2, 1, panel[4]); lattice(a + 1, y0 + 11, w - 2, high * (1 - sill) - 13, lat[int(abs(i - mid)) % len(lat)], wood=wood)
    for i in range(bays + 1): column(cx - half + i * bay, y0, foot, col, wood)
    beam(cx - half - 4, cx + half + 4, y0 - 6, 9, seed); brackets(cx - half - 4, cx + half + 4, y0 - 17, 17, 11); rafters(cx - half - 12, cx + half + 12, y0 - 22, 6)
    top = roof(cx, y0 - 23, half * 2 + over * 2 + 10, roofh, tiles, ridge, lift, crest=crest, beasts=beasts, tails=tails)
    if lanterns:
        for i in range(bays):
            if i not in doors: lantern(cx - half + (i + .5) * bay, y0 + 2, 5)
    return top


def smoke(x, y, n=5, seed=2, col=('d8cfd2', 'b7aeb8')):
    r = random.Random(seed)
    for i in range(n): q = 3 + i * 1.3; xx = x + math.sin(i * 1.1 + seed) * (2 + i * 1.6); o(xx, y - i * 7, q, q * .8, col[1]); o(xx - 1, y - i * 7 - 1, q - 1.4, q * .8 - 1.2, col[0])


def lion(x, g, s=1, ramp=MARBLE):
    """A stone lion on its block; s turns its head to the middle."""
    b(x - 9, g - 9, 18, 9, ramp[3]); b(x - 10, g - 10, 20, 3, ramp[5]); b(x - 10, g - 10, 20, 1, ramp[6]); b(x - 10, g - 2, 20, 2, ramp[2]); y = g - 10
    o(x - s * 2, y - 7, 7, 8, ramp[2]); o(x - s * 2 - 1, y - 8, 6, 7, ramp[4]); b(x + s * 2 - 2, y - 7, 4, 7, ramp[4]); b(x + s * 2 - 2, y - 7, 1, 7, ramp[5]); b(x - s * 6 - 1, y - 4, 4, 4, ramp[3])
    o(x + s * 2, y - 16, 7, 7, ramp[2]); [o(x + s * 2 + math.cos(a) * 5.4, y - 16 + math.sin(a) * 5.4, 2.4, 2.4, ramp[3 if a < 3.2 else 5]) for a in (i * .785 for i in range(8))]; o(x + s * 3, y - 16, 4.6, 4.6, ramp[5]); put(x + s * 5, y - 18, ramp[0]); put(x + s * 1, y - 18, ramp[0]); b(x + s * 3 - 2, y - 14, 5, 1, ramp[1]); b(x + s * 3 - 1, y - 16, 2, 1, ramp[1])


def coins(x, y, n=4):
    """A string of old coins with square holes."""
    b(x, y, 1, n * 7, RED[3])
    for i in range(n): o(x, y + 4 + i * 7, 3, 3, GILT[2]); o(x - .5, y + 3.5 + i * 7, 2.2, 2.2, GILT[4]); b(x - 1, y + 3 + i * 7, 2, 2, GILT[0])


def jar(x, g, r=8, ramp=BLUE, lid=None):
    o(x, g - r, r, r, ramp[1]); o(x - .8, g - r - .5, r - 1, r - 1, ramp[2]); o(x - 2, g - r - 2, r * .55, r * .5, ramp[4]); o(x - 3, g - r - 3, r * .22, r * .2, ramp[6]); b(x - r * .55, g - r * 2 - 1, r * 1.1, 4, ramp[2]); b(x - r * .55 - 1, g - r * 2 - 2, r * 1.1 + 2, 2, ramp[5])
    if lid: b(x - r * .5, g - r * 2 - 5, r, 3, lid); b(x - 1, g - r * 2 - 7, 2, 2, GILT[4])


# ---- the mansion of the governor ---------------------------------------------------------------------------------------------------------------------
def mansion():
    begin(640, 372); g = 364; cx = 320
    terrace(cx - 292, g, 584, 20); terrace(cx - 268, g - 20, 536, 18); rail(cx - 290, cx - 52, g - 20); rail(cx + 52, cx + 290, g - 20)
    f = g - 38
    for s in (-1, 1): hall(cx + s * 192, f, 3, 44, 62, 'amber', roofh=34, over=20, ridge=.62, lift=13, crest='pearl', seed=s + 1)
    b(cx - 140, f - 108, 280, 60, RED[1])                                          # the great middle hall stands before its wings
    top = hall(cx, f, 5, 54, 76, 'amber', roofh=40, over=30, ridge=.72, lift=16, crest=None, tails=False, col=8, lanterns=True)
    y = top + 10; b(cx - 104, y - 40, 208, 44, RED[1]); [lattice(cx - 96 + i * 28, y - 32, 22, 24, ('diamond', 'square')[i % 2], frame=2) for i in range(7)]; b(cx - 108, y - 3, 216, 3, GILT[3]); b(cx - 108, y, 216, 2, GILT[1]); rail(cx - 108, cx + 108, y + 2, 11, 14, RED[:1] + RED[1:])
    for i in range(8): column(cx - 98 + i * 28, y - 40, y - 2, 5, rings=False)
    beam(cx - 106, cx + 106, y - 46, 8, 1); brackets(cx - 106, cx + 106, y - 57, 17, 11); rafters(cx - 114, cx + 114, y - 62, 6); roof(cx, y - 63, 276, 46, 'amber', .60, 17, beasts=4)
    plaque(cx, f - 70, 54, 17, lambda x, yy: (blossom(x, yy, 7), [blossom(x + q * 18, yy, 4, ('8f6a1e', 'f8d877')) for q in (-1, 1)]))
    stairs(cx, g + 6, 86, 11, 4, carpet=40); rail(cx - 268, cx - 50, g - 38, 12); rail(cx + 50, cx + 268, g - 38, 12)
    for s in (-1, 1):
        x = cx + s * 78; b(x - 10, g - 46, 20, 3, GILT[1]); o(x, g - 54, 11, 9, GILT[1]); o(x - 1, g - 55, 10, 8, GILT[2]); o(x - 3, g - 57, 5, 4, GILT[3]); b(x - 12, g - 64, 24, 4, GILT[3]); b(x - 12, g - 64, 24, 1, GILT[5]); b(x - 8, g - 45, 3, 6, GILT[1]); b(x + 6, g - 45, 3, 6, GILT[1]); lion(cx + s * 60, g + 6, -s, GOLDEN)
        [b(x - 4 + i * 4, g - 70, 1, 6, RED[3]) or put(x - 4 + i * 4, g - 71, GLOW[5]) for i in range(3)]; lamp(x, g - 71, 20, 'f')
    keep('h_mansion', cx, g)


# ---- the shops -----------------------------------------------------------------------------------------------------------------------------------------
def abacus(cx, y, w, h, rows=9):
    """A great abacus with beads of jade, over the door of Old Bao."""
    x = cx - w // 2; b(x - 4, y - 4, w + 8, h + 8, GILT[1]); b(x - 4, y - 4, w + 8, 2, GILT[5]); b(x - 4, y - 4, 2, h + 8, GILT[4]); b(x - 2, y - 2, w + 4, h + 4, GILT[3]); b(x, y, w, h, DARKWOOD[0]); b(x, y + h // 3, w, 2, GILT[3]); b(x, y + h // 3 + 1, w, 1, GILT[1]); g = w / rows
    for i in range(rows):
        xx = round(x + (i + .5) * g); b(xx, y, 1, h, GILT[2]); up = y + (1 if i % 3 else h // 3 - 5); low = [y + h - 5 - j * 5 - (6 if j >= (i * 2) % 4 else 0) for j in range(4)]
        for yy in [up] + low: b(xx - 3, yy, 7, 4, JADE[2]); b(xx - 3, yy, 7, 2, JADE[4]); b(xx - 2, yy, 2, 1, JADE[6])


def toad(x, g, s=1):
    """The money toad of rich houses, with a coin in its mouth."""
    b(x - 12, g - 6, 24, 6, DARKWOOD[2]); b(x - 12, g - 6, 24, 1, DARKWOOD[5]); y = g - 6; o(x, y - 7, 11, 8, GILT[1]); o(x - 1, y - 8, 10, 7, GILT[2]); o(x - 3, y - 10, 6, 3.6, GILT[3]); o(x + s * 5, y - 14, 5, 4.4, GILT[2]); o(x + s * 5 - 1, y - 15, 4, 3, GILT[4]); o(x + s * 7, y - 18, 2, 2, GILT[4]); put(x + s * 8, y - 18, INK); o(x - s * 8, y - 3, 4, 3, GILT[2]); b(x + s * 4 - 2, y - 2, 6, 2, GILT[3]); o(x + s * 9, y - 11, 3, 3, RED[2]); o(x + s * 9, y - 11, 2.2, 2.2, GILT[5]); put(x + s * 9, y - 11, GILT[0])


def s_bao():
    begin(250, 262); g = 254; cx = 125; knoll(cx, g - 6, 246, 150, 3); pine(24, g - 74, 74, 5, -.5); pine(230, g - 66, 58, 8, .5)
    terrace(cx - 96, g, 192, 12); f = g - 12; top = hall(cx, f, 3, 56, 66, 'jade', wood=JADE, plaster=WHITE, roofh=34, over=22, ridge=.72, lift=13, crest=None, tails=False, open_=(), lat=('ice',), lanterns=False)
    moon(cx, f - 29, 25, inside=lambda x, y, r: (b(x - 16, y + 6, 33, 5, DARKWOOD[3]), b(x - 16, y + 6, 33, 1, DARKWOOD[6]), [b(x - 13 + i * 6, y + 2, 4, 4, (JADE, GILT, JADE, GILT, JADE)[i][4]) for i in range(5)], b(x - 14, y + 11, 29, 7, DARKWOOD[1])))
    b(cx - 74, top - 26, 148, 38, JADE[1]); abacus(cx, top - 21, 122, 27, 13); roof(cx, top - 28, 212, 36, 'jade', .60, 13, crest='pearl')
    plaque(cx, f - 73, 40, 13, lambda x, y: (o(x, y, 5, 5, GILT[3]), o(x - 1, y - 1, 3.6, 3.6, GILT[5]), b(x - 1, y - 2, 3, 3, DARKWOOD[1])))
    stairs(cx, g + 4, 46, 4, 4, carpet=22)
    for s in (-1, 1): coins(cx + s * 30, f - 60, 5); toad(cx + s * 44, g + 4, -s); lantern(cx + s * 56, f - 63, 7, JADE)
    keep('h_bao', cx, g)


def anise(x, y, r, c=('5e2a1c', 'a3552c', 'd98a4a')):
    for i in range(8): a = math.radians(45 * i + 10); ex, ey = x + math.cos(a) * r, y + math.sin(a) * r; l([(x, y), (ex, ey)], c[0], 3); l([(x, y), (x + math.cos(a) * r * .8, y + math.sin(a) * r * .8)], c[1], 1); put(x + math.cos(a) * r * .6, y + math.sin(a) * r * .6, 'ffd9a0')
    o(x, y, 1.6, 1.6, c[2])


def chili(x, y, n=6, col=('86212f', 'd8402f', 'ff8a5a')):
    b(x, y - 2, 1, n * 3 + 2, '6d4a24')
    for i in range(n):
        for s in (-1, 1): xx, yy = x + s * 2, y + i * 3 + (s > 0); l([(xx, yy), (xx + s * 2, yy + 5)], col[0], 2); l([(xx, yy), (xx + s, yy + 4)], col[1], 1); put(xx, yy, col[2])


def s_hua():
    begin(240, 250); g = 242; cx = 120; knoll(cx, g - 6, 232, 128, 9); 
    terrace(cx - 92, g, 184, 10); f = g - 10
    b(cx - 84, f - 84, 168, 84, ROSE[1]); hall(cx, f, 5, 33, 64, 'rose', wood=ROSE, panel=ROSE, roofh=32, over=22, ridge=.74, lift=13, crest=None, tails=False, open_=(1, 2, 3), lanterns=False)
    x0 = cx - 46                                                                   # an open front: the wall of drawers of a spice hall
    b(x0, f - 56, 92, 40, DARKWOOD[1])
    for j in range(4):
        for i in range(10): xx, yy = x0 + 2 + i * 9, f - 54 + j * 9; b(xx, yy, 8, 8, DARKWOOD[3]); b(xx, yy, 8, 1, DARKWOOD[5]); b(xx, yy + 7, 8, 1, DARKWOOD[2]); b(xx + 3, yy + 3, 2, 2, GILT[4]); b(xx + 2, yy + 1, 4, 1, WHITE[4])
    b(x0 - 3, f - 17, 98, 17, DARKWOOD[2]); b(x0 - 3, f - 18, 98, 3, DARKWOOD[5]); b(x0 - 3, f - 18, 98, 1, DARKWOOD[6])
    for i, c in enumerate(('d8402f', 'e0a030', '7a9a3a', 'b4561c', 'c8b070', '8a3a5a')): xx = x0 + 7 + i * 16; o(xx, f - 20, 6, 3, dark(c, .3)); poly([(xx - 5, f - 20), (xx, f - 28), (xx + 5, f - 20)], c); l([(xx - 4, f - 21), (xx, f - 27)], light(c, .4)); b(xx - 6, f - 20, 13, 3, WHITE[4]); b(xx - 6, f - 18, 13, 1, WHITE[2])
    for i in range(6): column(cx - 82.5 + i * 33, f - 64, f, 6, ROSE)
    for s in (-1, 1): roof(cx + s * 62, f - 122, 104, 28, 'rose', .55, 11, crest=None, beasts=2)
    for s in (-1, 1): b(cx + s * 62 - 34, f - 118, 68, 1, ROSE[1])
    roof(cx, f - 130, 128, 44, 'rose', .52, 15, crest='pearl', beasts=3); b(cx - 40, f - 127, 80, 13, ROSE[1]); brackets(cx - 42, cx + 42, f - 124, 14, 10)
    for i, x in enumerate((-74, -58, -41, 41, 58, 74)): (chili if i % 2 else lambda a, e: [anise(a, e + 4 + j * 9, 4) for j in range(3)])(cx + x, f - 60)
    plaque(cx, f - 72, 38, 15, lambda x, y: anise(x, y, 6, ('8a4a24', 'e0913a', 'fff0b8')))
    for s, R in ((-1, AMBER), (1, ROSE)): jar(cx + s * 100, g + 2, 10, R, DARKWOOD[4]); jar(cx + s * 84, g + 4, 7, (BLUE, JADE)[s > 0], DARKWOOD[4])
    stairs(cx, g + 3, 90, 3, 4); keep('h_hua', cx, g)


def silk(x, y, w, h, col, seed=1, tail=6):
    """A length of silk that hangs down in folds, light in the middle of each fold."""
    for i in range(w):
        k = 3.1 + 1.5 * math.sin(i * 1.05 + seed) - i / w * .8; e = h - (tail * (abs(i - w / 2) / (w / 2)) if tail else 0) + 2 * math.sin(i * .9)
        for j in range(int(e)): put(x + i, y + j, hexa(col, k - (1.4 if j < 2 else 0) + .3 * math.sin(j / 9 + i * .3)))
    b(x - 1, y - 2, w + 2, 2, GILT[3])


def s_lian():
    begin(240, 274); g = 266; cx = 120; knoll(cx, g - 6, 236, 132, 14); bamboo(18, g - 30, 96, 5, 4); bamboo(224, g - 28, 88, 5, 7)
    terrace(cx - 88, g, 176, 10); f = g - 10; top = hall(cx, f, 3, 54, 62, 'plum', wood=RED, plaster=WHITE, roofh=30, over=22, ridge=.74, lift=12, crest=None, tails=False, open_=(1,), lat=('round', 'round'), lanterns=False)
    y = top + 9; b(cx - 66, y - 46, 132, 50, PLUM[1]); [lattice(cx - 60 + i * 42, y - 38, 36, 30, ('diamond', 'round', 'diamond')[i], wood=RED) for i in range(3)]; [column(cx - 65 + i * 43.3, y - 46, y, 5, rings=False) for i in range(4)]
    rail(cx - 72, cx + 72, y + 5, 12, 14, RED); beam(cx - 72, cx + 72, y - 52, 8); brackets(cx - 72, cx + 72, y - 62, 16, 10); rafters(cx - 80, cx + 80, y - 67, 6); roof(cx, y - 68, 196, 42, 'plum', .58, 15, crest='plum')
    for i, (x, c, L) in enumerate(((-58, BLUE, 60), (-40, AMBER, 48), (30, PLUM, 52), (48, JADE, 62))): silk(cx + x, y + 2, 13, L, c, i)
    for i, (x, c, r, d) in enumerate(((-96, AMBER, 7, 2), (-80, ROSE, 6, 12), (-24, JADE, 6, 0), (24, AMBER, 6, 0), (80, PLUM, 6, 12), (96, ROSE, 7, 2))): lantern(cx + x, f - 84 + d, r, c, string=3 + d // 2)
    for i, (x, c) in enumerate(((-78, ROSE), (-52, JADE), (-26, AMBER), (26, PLUM), (52, AMBER), (78, BLUE))): lantern(cx + x, y - 60, 5, c)
    plaque(cx, f - 66, 36, 13, lambda x, yy: (o(x, yy, 5, 4.4, RED[3]), o(x - 1, yy, 2.6, 2.6, GLOW[5]), b(x - 2, yy - 6, 5, 1, GILT[4]), b(x - 2, yy + 5, 5, 1, GILT[4])))
    stairs(cx, g + 3, 44, 3, 4); keep('h_lian', cx, g)


def curio(x, y, w, h, i):
    """One lit field of the cabinet and the thing that stands in it."""
    b(x, y, w, h, GLOW[1]); paper(x, y, w, h); m, f = x + w // 2, y + h - 1; b(x, f, w, 1, DARKWOOD[1])
    if i == 0: jar(m, f, min(6, h // 3), BLUE)
    elif i == 1: o(m, f - 7, 6, 6, RED[2]); o(m - 1, f - 8, 4.6, 4.6, 'f5e8d0'); put(m - 3, f - 9, INK); put(m + 1, f - 9, INK); b(m - 2, f - 5, 3, 1, RED[3])                      # a mask
    elif i == 2: b(m - 1, f - 8, 2, 8, GILT[2]); o(m, f - 10, 5, 5, GILT[2]); o(m, f - 10, 3.6, 3.6, WHITE[5]); b(m, f - 13, 1, 3, INK); b(m, f - 10, 3, 1, INK)                # a clock
    elif i == 3: poly([(m - 7, f - 9), (m + 7, f - 9), (m + 4, f - 2), (m - 4, f - 2)], JADE[3]); b(m - 7, f - 10, 15, 2, JADE[5]); b(m - 3, f - 2, 7, 2, JADE[2])
    elif i == 4: b(m - 5, f - 3, 11, 3, DARKWOOD[4]); poly([(m - 4, f - 3), (m - 2, f - 12), (m + 1, f - 8), (m + 4, f - 13), (m + 5, f - 3)], STONE[3]); l([(m - 2, f - 11), (m, f - 7), (m + 3, f - 12)], STONE[6])      # a scholar's stone
    elif i == 5: l([(m - 6, f - 2), (m + 6, f - 12)], DARKWOOD[4], 2); o(m - 4, f - 4, 3.4, 3.4, AMBER[4]); o(m - 4, f - 4, 1, 1, INK)                                           # a moon lute
    elif i == 6: b(m - 6, f - 5, 12, 5, WHITE[4]); b(m - 6, f - 5, 12, 1, RED[3]); b(m - 5, f - 9, 10, 4, BLUE[3]); b(m - 5, f - 9, 10, 1, GILT[4]); b(m - 4, f - 12, 9, 3, ROSE[3])     # books
    else: jar(m, f, min(5, h // 3), JADE); [l([(m, f - 11), (m + q, f - 18)], DARKWOOD[4]) for q in (-4, 0, 4)]


def s_gu():
    begin(226, 296); g = 288; cx = 113; knoll(cx, g - 6, 222, 150, 21); pine(208, g - 72, 66, 12, .4)
    terrace(cx - 84, g, 168, 10); f = g - 10; H = 118; x0, y0 = cx - 72, f - H; b(x0, y0, 144, H, DARKWOOD[1]); b(x0, y0, 144, 2, DARKWOOD[4])
    door = (cx - 17, f - 58, 34, 58); fields = [(0, 0, 40, 26), (44, 0, 24, 40), (72, 0, 34, 22), (110, 0, 28, 34), (0, 30, 24, 40), (28, 44, 24, 26), (110, 38, 28, 28), (76, 26, 30, 26), (0, 74, 24, 36), (28, 74, 22, 36), (92, 74, 20, 36), (116, 70, 22, 40), (56, 30, 16, 22)]
    for i, (a, e, w, h) in enumerate(fields): xx, yy = x0 + 3 + a, y0 + 4 + e; b(xx - 2, yy - 2, w + 4, h + 4, DARKWOOD[4]); b(xx - 2, yy - 2, w + 4, 1, DARKWOOD[6]); b(xx - 2, yy + h + 1, w + 4, 1, DARKWOOD[2]); curio(xx, yy, w, h, (6, 0, 2, 7, 4, 1, 5, 3, 0, 6, 1, 7, 2)[i]); i % 3 or lamp(xx + w / 2, yy + h / 2, 22)
    x, y, w, h = door; b(x - 4, y - 4, w + 8, h + 4, GILT[2]); b(x - 4, y - 4, w + 8, 1, GILT[5]); b(x - 2, y - 2, w + 4, h + 2, BLUE[1]); b(x, y, w, h, BLUE[2]); b(x + w // 2, y, 1, h, BLUE[0]); lamp(cx, y + 20, 26)
    for s in (-1, 1): a = cx + s * 9; lattice(a - 6, y + 5, 12, 22, 'diamond', wood=BLUE, frame=1); b(a - 6, y + 33, 12, 18, BLUE[3]); b(a - 6, y + 33, 12, 1, BLUE[5]); o(cx + s * 3, y + 31, 1.4, 1.4, GILT[5])
    for s in (-1, 1): column(cx + s * 75, y0, f, 7, BLUE)
    beam(cx - 82, cx + 82, y0 - 6, 9, 1); brackets(cx - 82, cx + 82, y0 - 17, 16, 11); rafters(cx - 90, cx + 90, y0 - 22, 6); top = roof(cx, y0 - 23, 214, 34, 'blue', .66, 14, crest=None, tails=False)
    b(cx - 34, top - 22, 68, 32, DARKWOOD[1]); [curio(cx - 30 + i * 21, top - 17, 18, 22, (3, 2, 1)[i]) for i in range(3)]; roof(cx, top - 24, 112, 34, 'blue', .46, 13, crest='gourd', beasts=2)
    plaque(cx, y - 17, 34, 11, lambda x, yy: (b(x - 1, yy - 4, 3, 2, GILT[5]), o(x, yy + 1, 4, 3.6, GILT[3]), o(x - 1, yy, 2, 2, GILT[5])))
    for s in (-1, 1): lantern(cx + s * 92, y0 - 16, 7, BLUE); lion(cx + s * 42, g + 3, -s)
    stairs(cx, g + 3, 40, 3, 4); keep('h_gu', cx, g)


def gourd(x, y, s=1.0, col=('6a7a24', 'a8b840', 'e0dc78')):
    b(x, y, 1, 3, '4a5a20'); o(x, y + 5 * s, 3 * s, 3 * s, col[0]); o(x, y + 12 * s, 5 * s, 5 * s, col[0]); o(x - .6, y + 4.6 * s, 2.2 * s, 2.2 * s, col[1]); o(x - .8, y + 11.4 * s, 4 * s, 4 * s, col[1]); o(x - 2 * s, y + 10 * s, 1.4 * s, 1.4 * s, col[2])


def s_dou():
    begin(252, 236); g = 228; cx = 112; knoll(cx, g - 6, 218, 124, 31); bamboo(14, g - 22, 90, 5, 9)
    terrace(cx - 78, g, 156, 10); f = g - 10; top = hall(cx, f, 3, 48, 58, 'jade', wood=DARKWOOD, plaster=AMBER[2:3] * 2 + WHITE[2:], roofh=44, over=24, ridge=.42, lift=13, crest='gourd', open_=(), lat=('bars',), lanterns=False)
    moon(cx, f - 27, 23, ring=DARKWOOD[1:] + ['f6d8a0'], inside=lambda x, y, r: [(b(x - 15 + i * 8, y + 2 - (i % 2) * 6, 6, 5, DARKWOOD[4]), b(x - 15 + i * 8, y + 2 - (i % 2) * 6, 6, 1, DARKWOOD[6]), b(x - 13 + i * 8, y - 2 - (i % 2) * 6, 1, 4, LEAF[4]), b(x - 14 + i * 8, y - 3 - (i % 2) * 6, 3, 1, LEAF[5])) for i in range(4)])
    for i in range(9): x = cx - 72 + i * 18; abs(x - cx) > 16 and gourd(x, f - 60 + (i % 2) * 3, .8 + .2 * (i % 3 == 0), (('6a7a24', 'a8b840', 'e0dc78'), ('a4602a', 'dc8c3a', 'ffd078'))[i % 2])
    plaque(cx, f - 65, 34, 12, lambda x, y: (o(x - 5, y, 2.6, 2, GILT[4]), o(x + 5, y, 2.6, 2, GILT[4]), b(x, y - 2, 1, 6, LEAF[5]), b(x - 2, y - 4, 3, 2, LEAF[5]), b(x + 1, y - 4, 3, 2, LEAF[4])))
    x0 = 194; b(x0, f - 40, 52, 40, JADE[1]); lattice(x0 + 3, f - 37, 46, 33, 'square', wood=JADE); [b(x0 + 7 + i * 8, f - 12 - (i * 5) % 9, 1, 8 + (i * 5) % 9, LEAF[2]) or b(x0 + 5 + i * 8, f - 13 - (i * 5) % 9, 5, 2, LEAF[4]) for i in range(5)]; b(x0 - 2, f, 56, 10, STONE[3]); b(x0 - 2, f, 56, 1, STONE[6])      # the glass house; nothing in it ever blooms
    roof(x0 + 26, f - 42, 74, 20, 'jade', .5, 7, crest=None, beasts=0, tails=False, bells=False)
    for i in range(4): x = cx - 72 + i * 16 + (i > 1) * 78; o(x, g - 1, 7, 6, 'a4804a'); o(x - 1, g - 2, 6, 5, 'cfae6c'); b(x - 4, g - 9, 8, 3, 'e6cf92'); o(x, g - 8, 3, 1.6, ('6b4a2a', '8a9a3a', 'c8782a', 'e8e0c0')[i])
    stairs(cx, g + 3, 40, 3, 4); keep('h_dou', cx, g)


def s_yushan():
    """Teacup Tackle: a cup as big as a house, a hat of straw on it, and a rod that waits for a bite."""
    begin(236, 250); g = 242; cx = 106; o(cx, g - 7, 88, 9, BLUE[2]); o(cx, g - 9, 88, 9, WHITE[5]); o(cx, g - 9, 80, 7, WHITE[3]); o(cx, g - 9, 60, 5, WHITE[2]); px = kit.im.load(); H = 104; y0 = g - 10 - H
    half = lambda t: 34 + 38 * min(1, t * 1.25) ** .55 + 3 * max(0, t - .9) * 10
    for y in range(y0, g - 9):
        t = 1 - (y - y0) / H; w = half(t)
        for x in range(int(cx - w), int(cx + w) + 1):
            u = (x + .5 - cx) / w; k = 4.7 - 1.5 * u * u - 1.2 * u + (.9 if -.62 < u < -.50 and t > .2 else 0); px[x, y] = tone(WHITE, k)
            a = math.asin(max(-1, min(1, u))); q = (a * 2.6 + .4) * 10
            wave = 9 + 4 * math.sin(q * .55) + (y - g + 10)                       # painted waves at its foot, a band of cloud heads above
            if 0 < wave < 26 and (int(math.hypot((q % 14) - 7, wave % 9 - 9)) % 3 == 0): px[x, y] = tone(BLUE, 3.2 - 1.2 * u)
            if y0 + 8 <= y < y0 + 17 and ((y - y0 - 8) in (0, 8) or int(q + (y - y0)) % 9 < 2): px[x, y] = tone(BLUE, 3 - 1.2 * u)
    for y, c in ((y0, GILT[5]), (y0 + 1, GILT[3]), (y0 + 2, GILT[1])): b(cx - half(1) - 1, y, half(1) * 2 + 2, 1, c)
    for i in range(3): kit.d.arc((cx + 62 + i, g - 92 + i, cx + 108 - i, g - 34 - i), -110, 115, fill='#' + WHITE[(2, 5, 4)[i]], width=6 - i)      # its handle
    for s in (-1, 1): fishy(cx + s * 47, g - 60, -s)
    moon(cx, g - 36, 25, inside=lambda x, y, r: (b(x - 15, y + 7, 31, 4, DARKWOOD[4]), b(x - 15, y + 7, 31, 1, DARKWOOD[6]), [l([(x - 14 + i * 7, y + 6), (x - 11 + i * 7, y - 15)], DARKWOOD[3]) for i in range(5)])); lattice(cx - 9, y0 + 24, 18, 14, 'bars', wood=BLUE)
    T = [mix(c, 'e0b45c', .55) for c in AMBER]; roof(cx, y0 - 3, 196, 54, T, .05, 10, crest=None, tails=False, beasts=0, col=5); o(cx, y0 - 60, 5, 5, RED[2]); o(cx - 1, y0 - 61, 3.6, 3.6, RED[4]); b(cx - 5, y0 - 56, 11, 3, GILT[3])
    l([(cx + 40, y0 - 14), (cx + 122, y0 - 58)], DARKWOOD[1], 3); l([(cx + 40, y0 - 15), (cx + 122, y0 - 59)], AMBER[4], 1); [put(cx + 40 + i * 82 / 6, y0 - 15 - i * 44 / 6, DARKWOOD[1]) for i in range(7)]; b(cx + 122, y0 - 58, 1, 112, 'e8e4ee'); o(cx + 122, y0 + 56, 3, 4, RED[3]); b(cx + 120, y0 + 55, 5, 1, WHITE[5])
    for s in (-1, 1): lantern(cx + s * 66, y0 + 3, 6, BLUE)
    plaque(cx, g - 76, 0, 0) if False else None; stairs(cx, g + 3, 40, 3, 4); jar(cx - 74, g + 3, 9, BLUE); jar(cx - 90, g + 2, 6, WHITE); keep('h_yushan', cx, g)


def fishy(x, y, s=1, c=None):
    c = c or BLUE; o(x, y, 9, 5, c[3]); o(x - s, y - 1, 7, 3, c[4]); poly([(x - s * 8, y), (x - s * 15, y - 6), (x - s * 13, y), (x - s * 15, y + 6)], c[3]); o(x + s * 5, y - 1, 1.4, 1.4, WHITE[6]); put(x + s * 5, y - 1, INK); [l([(x - s * 3 + i * 3, y - 2), (x - s * 4 + i * 3, y + 2)], c[2]) for i in range(2)]; l([(x, y - 5), (x - s * 4, y - 8)], c[3], 2)


def s_cha():
    """Madam Cha's house stands on legs in the lotus pond: two round roofs, and a teapot for a crown."""
    begin(268, 344); g = 332; cx = 134
    for x in range(-96, 97, 24): b(cx + x - 3, g - 26, 6, 26, DARKWOOD[2]); b(cx + x - 3, g - 26, 2, 26, DARKWOOD[4]); b(cx + x - 4, g - 4, 8, 2, BLUE[4])
    b(cx - 112, g - 34, 224, 9, DARKWOOD[3]); b(cx - 112, g - 34, 224, 2, DARKWOOD[6]); b(cx - 112, g - 27, 224, 2, DARKWOOD[1]); f = g - 34
    top = hall(cx, f, 5, 36, 66, 'amber', wood=RED, panel=RED, roofh=42, over=26, ridge=.52, lift=17, crest=None, tails=False, open_=(2,), lat=('ice', 'round'), lanterns=False)
    y = top + 9; b(cx - 46, y - 36, 92, 42, RED[1]); [lattice(cx - 42 + i * 29, y - 30, 24, 24, ('ice', 'diamond', 'ice')[i]) for i in range(3)]; [column(cx - 45 + i * 30, y - 36, y + 3, 5, rings=False) for i in range(4)]
    beam(cx - 52, cx + 52, y - 42, 8, 2); brackets(cx - 52, cx + 52, y - 52, 15, 10); rafters(cx - 58, cx + 58, y - 57, 6); t = roof(cx, y - 58, 158, 46, 'amber', .22, 17, crest=None, tails=False)
    o(cx, t - 8, 17, 13, JADE[1]); o(cx - 1, t - 9, 16, 12, JADE[3]); o(cx - 5, t - 13, 7, 4, JADE[5]); poly([(cx + 13, t - 6), (cx + 27, t - 20), (cx + 30, t - 18), (cx + 17, t)], JADE[3]); l([(cx + 14, t - 7), (cx + 27, t - 20)], JADE[5]); kit.d.arc((cx - 30, t - 18, cx - 10, t + 1), 80, 285, fill='#' + JADE[2], width=4); b(cx - 8, t - 22, 17, 3, JADE[4]); o(cx, t - 24, 3, 3, GILT[4]); b(cx - 12, t + 2, 25, 4, GILT[3]); b(cx - 12, t + 2, 25, 1, GILT[5])
    b(cx - 112, f - 8, 224, 0, RED[3]); rail(cx - 112, cx - 20, f + 3, 14, 15, RED); rail(cx + 20, cx + 112, f + 3, 14, 15, RED); stairs(cx, g - 1, 34, 7, 4, DARKWOOD, 20)
    for i, x in enumerate((-100, -72, -36, 36, 72, 100)): lantern(cx + x, f - 80 + abs(x) // 20, 6, (AMBER, RED)[i % 2])
    plaque(cx, f - 72, 38, 14, lambda x, yy: (poly([(x - 6, yy - 3), (x + 6, yy - 3), (x + 4, yy + 3), (x - 4, yy + 3)], WHITE[5]), b(x - 7, yy - 4, 14, 1, GILT[5]), b(x - 5, yy + 4, 10, 1, GILT[4]), b(x + 6, yy - 2, 2, 3, WHITE[4]))); keep('h_cha', cx, g - 4)


# ---- other great houses ---------------------------------------------------------------------------------------------------------------------------------
def h_records():
    begin(238, 256); g = 248; cx = 119; knoll(cx, g - 8, 232, 118, 41)
    terrace(cx - 96, g, 192, 18); f = g - 18; rail(cx - 94, cx - 28, f); rail(cx + 28, cx + 94, f); y = hall(cx, f, 5, 33, 74, 'grey', wood=DARKWOOD, panel=GREY, plaster=WHITE, roofh=42, over=24, ridge=.62, lift=14, crest=None, lat=('bars', 'square'), lanterns=False)
    y -= 1; b(cx - 12, y + 2, 25, 3, GILT[3]); b(cx - 12, y + 2, 25, 1, GILT[5])
    for s in (-1, 1): b(cx + s * 13 - 2, y - 14, 4, 16, WHITE[5]); b(cx + s * 13 - 3, y - 15, 6, 2, RED[3]); b(cx + s * 13 - 3, y + 1, 6, 2, RED[3])          # a scroll for a crest
    b(cx - 11, y - 12, 22, 12, WHITE[5]); [b(cx - 8, y - 10 + i * 3, 16 - (i % 2) * 5, 1, INK) for i in range(3)]
    b(cx - 13, f - 60, 26, 60, DARKWOOD[2]); b(cx, f - 60, 1, 60, DARKWOOD[0]); [b(cx + s * 6 - 1 + j % 2 * 0, f - 52 + j * 9, 2, 2, GILT[4]) for s in (-1, 1) for j in range(5)]; o(cx, f - 30, 5, 5, GILT[2]); o(cx - .5, f - 30.5, 3.6, 3.6, GILT[4]); lamp(cx, f - 40, 22)
    plaque(cx, f - 72, 46, 15, lambda x, yy: (b(x - 15, yy - 3, 30, 7, WHITE[5]), b(x - 16, yy - 4, 2, 9, RED[3]), b(x + 15, yy - 4, 2, 9, RED[3]), [b(x - 11 + i * 6, yy - 1, 4, 1, INK) or b(x - 11 + i * 6, yy + 1, 3, 1, INK) for i in range(4)]))
    for s in (-1, 1): lantern(cx + s * 33, f - 70, 6, WHITE[:1] + AMBER[1:]); lantern(cx + s * 66, f - 70, 6, WHITE[:1] + AMBER[1:]); x = cx + s * 78; b(x - 8, g - 34, 16, 38, STONE[2]); b(x - 8, g - 34, 6, 38, STONE[4]); b(x - 10, g - 38, 20, 5, STONE[4]); b(x - 10, g - 38, 20, 1, STONE[6]); [b(x - 5, g - 28 + i * 4, 10 - i % 3 * 2, 1, STONE[1]) for i in range(7)]; b(x - 11, g, 22, 5, STONE[3]); b(x - 11, g, 22, 1, STONE[5])
    stairs(cx, g + 4, 46, 6, 4); keep('h_records', cx, g)


def h_pagoda():
    begin(236, 452); g = 444; cx = 118; terrace(cx - 88, g, 176, 14); terrace(cx - 70, g - 14, 140, 10); f = g - 24; w = 108.0; y = f
    for i in range(7):
        h = 34 - i * 2; b(cx - w / 2, y - h, w, h, RED[2]); b(cx - w / 2, y - h, w * .3, h, RED[3]); b(cx + w * .22, y - h, w * .28, h, RED[1]); n = 3; dw = w / 3
        if i: rail(cx - w / 2 - 5, cx + w / 2 + 5, y + 2, 9, 11, RED)
        for j in (0, 2): lattice(cx - w / 2 + j * dw + dw * .22, y - h + 7, dw * .56, h - 15, 'diamond' if i % 2 else 'square', frame=1)
        if i: b(cx - dw * .3, y - h + 5, dw * .6, h - 5, DARKWOOD[0]); paper(round(cx - dw * .26), round(y - h + 7), round(dw * .52), h - 7); lamp(cx, y - h / 2, 22)
        else: moon(cx, y - 16, 14)
        for j in range(4): column(cx - w / 2 + j * dw, y - h, y, 5 if i < 4 else 4, rings=False)
        brackets(cx - w / 2 - 3, cx + w / 2 + 3, y - h - 8, 13, 8); top = roof(cx, y - h - 9, w + 52 - i * 2, 20 - i, 'jade', .74, 12 - i * .7, crest=None, tails=False, beasts=0, col=5) if i < 6 else roof(cx, y - h - 9, w + 50, 34, 'jade', .10, 13, crest=None, tails=False, beasts=2, col=5)
        for s in (-1, 1): lantern(cx + s * (w / 2 + 18 - i), y - h - 8, 4 if i > 2 else 5)
        y = top + 9; w -= 10.5
    t = y - 14; b(cx - 2, t - 26, 4, 34, GILT[2]); b(cx - 2, t - 26, 1, 34, GILT[5]); [o(cx, t - i * 5, 7 - i, 2.2, GILT[3 if i % 2 else 4]) for i in range(5)]; o(cx, t - 29, 4, 4, RED[3]); o(cx - 1, t - 30, 2, 2, RED[6]); lamp(cx, t - 29, 26)
    stairs(cx, g + 3, 40, 6, 4); keep('h_pagoda', cx, g)


def h_paifang():
    """The great gate: four columns and five roofs, a lantern and a cat on its sign."""
    begin(330, 292); g = 280; cx = 165; xs = (-124, -50, 50, 124)
    for x in xs: b(cx + x - 13, g - 26, 26, 26, MARBLE[3]); b(cx + x - 15, g - 28, 30, 4, MARBLE[5]); b(cx + x - 15, g - 28, 30, 1, MARBLE[6]); b(cx + x - 15, g - 4, 30, 4, MARBLE[2]); b(cx + x - 13, g - 24, 4, 20, MARBLE[5]); o(cx + x, g - 14, 7, 7, MARBLE[2]); o(cx + x, g - 14, 5, 5, MARBLE[5]); blossom(cx + x, g - 14, 4, (MARBLE[2], MARBLE[4]))
    for x in xs: column(cx + x, g - (196 if abs(x) < 60 else 150), g - 27, 12, RED)
    for (a, e, y, h) in ((-124, -50, 134, 12), (50, 124, 134, 12), (-50, 50, 176, 14), (-124, -50, 104, 10), (50, 124, 104, 10), (-50, 50, 130, 12)): beam(cx + a - 6, cx + e + 6, g - y, h, abs(a) // 50)
    for a, e in ((-118, -56), (56, 118)): b(cx + a, g - 122, e - a, 18, BLUE[1]); [(o(cx + a + 10 + i * 14, g - 113, 5, 5, GILT[3]), o(cx + a + 10 + i * 14, g - 113, 3.4, 3.4, BLUE[2]), blossom(cx + a + 10 + i * 14, g - 113, 3, (GILT[3], GILT[5]))) for i in range(4)]
    b(cx - 44, g - 162, 88, 32, RED[1]); plaque(cx, g - 158, 74, 24, gate_sign)
    for x, y, w, h, r in ((-88, 146, 104, 30, .56), (88, 146, 104, 30, .56)): brackets(cx + x - 42, cx + x + 42, g - y - 1, 14, 11); roof(cx + x, g - y - 3, w, h, 'blue', r, 13, crest=None, beasts=2)
    brackets(cx - 56, cx + 56, g - 188, 15, 12); rafters(cx - 62, cx + 62, g - 193, 6); roof(cx, g - 194, 164, 42, 'blue', .60, 18, crest='pearl')
    for x in (-105, -70, -30, 30, 70, 105): lantern(cx + x, g - (96 if abs(x) > 60 else 118), 8 if abs(x) < 60 else 7, RED if abs(x) != 70 else AMBER)
    for s in (-1, 1): lion(cx + s * 86, g + 4, -s)
    keep('h_paifang', cx, g)


def gate_sign(x, y):
    """A cat that looks at a lantern. Nobody here could tell you why."""
    o(x + 14, y, 7, 6, RED[3]); o(x + 13, y, 5, 4.6, RED[4]); o(x + 13, y, 2.4, 2.6, GLOW[5]); b(x + 11, y - 8, 7, 2, GILT[4]); b(x + 11, y + 6, 7, 2, GILT[4]); b(x + 14, y + 8, 1, 3, RED[4])
    c = GILT[4]; o(x - 14, y + 5, 6, 5, c); o(x - 9, y - 3, 4.4, 4, c); poly([(x - 13, y - 5), (x - 12, y - 10), (x - 9, y - 6)], c); poly([(x - 8, y - 6), (x - 5, y - 10), (x - 5, y - 4)], c); l([(x - 19, y + 7), (x - 25, y + 2), (x - 24, y - 4), (x - 21, y - 5)], c, 2); put(x - 7, y - 4, RED[1]); put(x - 10, y - 4, RED[1])


# ---- homes in the hills and on the water ----------------------------------------------------------------------------------------------------------------------
def home(name, w, h, door, tiles, seed, trees=(), windows=(-1, 1), porch=True):
    """A knoll with a round door: how people live here when they have nothing to sell."""
    begin(w + 40, h + 96); g = h + 86; cx = (w + 40) // 2; knoll(cx, g, w, h, seed, flat=2.7); [pine(cx + x, g - h * .80 + abs(x) * .10, t, seed + 3, x / 200) for x, t in trees]
    cy = g - 27; r = 21
    if porch: [b(cx + s * 32 - 2, g - 58, 5, 58, RED[2]) or b(cx + s * 32 - 2, g - 58, 2, 58, RED[4]) for s in (-1, 1)]
    moon(cx, cy, r, inside=lambda x, y, q: leafs(x, y, q, door))
    for s in windows: x = cx + s * (w * .31); o(x, cy - 2, 12, 12, MARBLE[1]); o(x - .5, cy - 2.5, 11, 11, MARBLE[4]); o(x, cy - 2, 9, 9, GLOW[1]); o(x, cy - 2, 7, 7, GLOW[3]); o(x - 1, cy - 1, 4, 4, GLOW[5]); [b(x + q, cy - 10, 1, 17, door[1]) for q in (-4, 0, 4)]; b(x - 8, cy - 2, 17, 1, door[1]); lamp(x, cy - 2, 26); b(x - 12, cy + 11, 25, 3, DARKWOOD[4]); [bush(x - 8 + i * 5, cy + 12, 4, seed + i) for i in range(4)]
    if porch: brackets(cx - 34, cx + 34, g - 66, 14, 8); roof(cx, g - 67, 104, 24, tiles, .56, 10, crest='plum' if seed % 2 else None, beasts=1); [lantern(cx + s * 27, g - 60, 5) for s in (-1, 1)]
    x = cx + w * .23; y = g - h * .90; b(x - 4, y - 16, 9, 20, STONE[2]); b(x - 4, y - 16, 4, 20, STONE[4]); b(x - 6, y - 18, 13, 3, STONE[5]); smoke(x, y - 24, 4, seed)
    b(cx - 18, g - 5, 37, 3, MARBLE[5]); b(cx - 22, g - 2, 45, 3, MARBLE[4]); b(cx - 22, g - 2, 45, 1, MARBLE[6]); keep(name, cx, g)


def leafs(x, y, r, col):
    """Two door leaves with gold nails, one of them open a little."""
    px = kit.im.load()
    for yy in range(y - r + 1, y + r):
        for xx in range(x - r + 1, x + r):
            if math.hypot(xx - x, yy - y) < r - .5 and not 3 < xx - x < 9: px[xx, yy] = tone(col, 3.4 - .9 * (xx - x) / r - .6 * (yy - y) / r - (1.6 if xx - x in (3, 9) else 0) - (.8 if (xx - x) % 7 == 0 else 0))
    [put(x + a, y + e, GILT[4]) for e in (-12, -4, 4, 12) for a in (-14, -9, -3, 12, 16) if math.hypot(a, e) < r - 3]; o(x - 2, y + 1, 1.6, 1.6, GILT[5]); o(x + 11, y + 1, 1.6, 1.6, GILT[5])


def stilt(name, bays, bay, tiles, wood, seed, top_=None, cloth=None, upper=True, plaster=WHITE):
    """A house on the river: legs in the water, a gallery with lanterns, steps down to the boats."""
    W = bays * bay; begin(W + 84, 262); g = 252; cx = (W + 84) // 2; f = g - 30
    b(cx - W / 2 - 10, f, W + 20, 26, DARKWOOD[0]); 
    for i in range(bays * 2 + 1): x = cx - W / 2 - 6 + i * (W + 12) / (bays * 2); b(x - 2, f, 5, 30, DARKWOOD[2]); b(x - 2, f, 2, 30, DARKWOOD[4]); b(x - 4, g - 3, 9, 1, BLUE[4]); b(x - 3, g - 1, 7, 1, BLUE[5])
    for i in range(bays * 2): x = cx - W / 2 - 6 + i * (W + 12) / (bays * 2); l([(x + 2, f + 22), (x + (W + 12) / (bays * 2) - 2, f + 4)], DARKWOOD[1], 2)
    if upper: b(cx - W / 2 + 6, f - 100, W - 12, 50, plaster[2])
    t = hall(cx, f - 6, bays, bay, 48, tiles, wood=wood, plaster=plaster, roofh=26 if upper else 38, over=17, ridge=.78 if upper else .58, lift=10, crest=None if upper else top_, tails=not upper, open_=(bays // 2,) if bays % 2 else (0,), lat=('square', 'ice', 'bars'), beasts=2, seed=seed, lanterns=False)
    if upper:
        y = t + 9; w2 = W - 22; n = max(2, bays); wall(cx - w2 / 2, y - 34, w2, 40, plaster, seed=seed); [lattice(cx - w2 / 2 + (i + .5) * w2 / n - 11, y - 27, 22, 20, ('round', 'diamond', 'ice')[(i + seed) % 3], wood=wood) for i in range(n)]; [column(cx - w2 / 2 + i * w2 / n, y - 34, y + 3, 5, wood, rings=False) for i in range(n + 1)]
        beam(cx - w2 / 2 - 4, cx + w2 / 2 + 4, y - 40, 7, seed); brackets(cx - w2 / 2 - 4, cx + w2 / 2 + 4, y - 49, 14, 9); rafters(cx - w2 / 2 - 10, cx + w2 / 2 + 10, y - 54, 6); roof(cx, y - 55, w2 + 46, 36, tiles, .60, 12, crest=top_, beasts=2)
    b(cx - W / 2 - 14, f - 6, W + 28, 8, DARKWOOD[3]); b(cx - W / 2 - 14, f - 6, W + 28, 2, DARKWOOD[6]); b(cx - W / 2 - 14, f + 1, W + 28, 1, DARKWOOD[1]); rail(cx - W / 2 - 14, cx + W / 2 + 14, f - 3, 13, 13, wood)
    for i in range(bays + 1): lantern(cx - W / 2 + (i - .0) * bay + (6 if i == 0 else -6 if i == bays else 0), f - 60, 5, (RED, AMBER, PLUM, JADE)[(i + seed) % 4])
    if cloth: [silk(cx - W / 2 + 4 + i * 15, f - 14, 11, 24, c, i, 0) for i, c in enumerate(cloth)]
    keep(name, cx, g)


# ---- open buildings ----------------------------------------------------------------------------------------------------------------------------------------------
def h_theatre():
    """The shadow theatre: a lit screen between red curtains."""
    begin(244, 230); g = 222; cx = 122; b(cx - 88, g - 26, 176, 26, DARKWOOD[2]); b(cx - 88, g - 26, 176, 2, DARKWOOD[6]); [b(cx - 84 + i * 21, g - 21, 17, 17, RED[2]) or b(cx - 84 + i * 21, g - 21, 17, 1, RED[4]) or blossom(cx - 76 + i * 21, g - 13, 5, (GILT[2], GILT[4])) for i in range(8)]; f = g - 26
    b(cx - 80, f - 76, 160, 76, RED[0]); paper(cx - 54, f - 66, 108, 56); b(cx - 57, f - 69, 114, 3, GILT[3]); b(cx - 57, f - 69, 114, 1, GILT[5]); b(cx - 57, f - 10, 114, 4, GILT[2]); b(cx - 57, f - 69, 3, 60, GILT[3]); b(cx + 54, f - 69, 3, 60, GILT[1]); lamp(cx, f - 38, 62)
    c = '4a1c1c'                                                                    # paper people in front of the lamp: somebody with a lantern on a road, a house, a hill
    poly([(cx - 54, f - 10), (cx - 40, f - 30), (cx - 22, f - 18), (cx - 6, f - 22), (cx + 10, f - 14), (cx + 54, f - 12), (cx + 54, f - 10)], c); b(cx - 2, f - 40, 3, 22, c); o(cx - .5, f - 43, 3.6, 3.6, c); poly([(cx - 8, f - 18), (cx - 4, f - 36), (cx + 3, f - 36), (cx + 7, f - 18)], c); l([(cx + 2, f - 34), (cx + 12, f - 38)], c, 2); b(cx + 12, f - 38, 1, 6, c); o(cx + 12, f - 29, 3, 3, RED[3])
    poly([(cx + 26, f - 34), (cx + 38, f - 44), (cx + 50, f - 34)], c); b(cx + 29, f - 34, 18, 22, c); b(cx + 35, f - 24, 6, 12, GLOW[4]); o(cx - 36, f - 54, 6, 6, 'fff6cc')
    for s in (-1, 1):
        for i in range(24): x = cx + s * (57 + i); k = 2.6 + 1.5 * math.sin(i * .95); b(x, f - 74, 1, 74 - (i < 5) * 6, hexa(RED, k))
        b(cx + s * 70 - 13, f - 30, 26, 3, GILT[4]); column(cx + s * 84, f - 78, f, 8)
    beam(cx - 92, cx + 92, f - 84, 9); brackets(cx - 92, cx + 92, f - 95, 17, 11); rafters(cx - 100, cx + 100, f - 100, 6); roof(cx, f - 101, 230, 44, 'plum', .60, 16, crest='plum')
    for i in range(6): lantern(cx - 70 + i * 28, f - 75, 5, (RED, AMBER)[i % 2])
    keep('h_theatre', cx, g)


def h_bridge(name='h_bridge', tiles='jade', top_='pearl', near=True):
    """The covered bridge in two pieces: what stands behind the walker, and the rail in front of them."""
    W = 236; cx = 150; begin(300, 214); g = 200; b(cx - W / 2, g - 60, W, 26, DARKWOOD[1]); [lattice(cx - W / 2 + 6 + i * 39, g - 86, 30, 40, ('ice', 'square', 'round')[i % 3]) for i in range(6)]; rail(cx - W / 2, cx + W / 2, g - 30, 13, 13, RED)
    for i in range(7): column(cx - W / 2 + i * W / 6, g - 90, g - 28, 6)
    beam(cx - W / 2 - 4, cx + W / 2 + 4, g - 97, 9); brackets(cx - W / 2 - 4, cx + W / 2 + 4, g - 107, 16, 10); rafters(cx - W / 2 - 10, cx + W / 2 + 10, g - 112, 6); roof(cx, g - 113, W + 46, 28, tiles, .84, 11, crest=None, beasts=2)
    b(cx - 36, g - 148, 72, 16, RED[1]); brackets(cx - 38, cx + 38, g - 144, 14, 9); roof(cx, g - 145, 104, 30, tiles, .5, 12, crest=top_, beasts=2); [lantern(cx - W / 2 + (i + .5) * W / 6, g - 88, 5) for i in range(6)]; keep(name, cx, g - 30)
    if not near: return
    begin(300, 60); g = 50; b(cx - W / 2 - 4, g - 14, W + 8, 12, DARKWOOD[2]); b(cx - W / 2 - 4, g - 14, W + 8, 2, DARKWOOD[5]); rail(cx - W / 2 - 4, cx + W / 2 + 4, g - 12, 15, 13, RED); [column(cx - W / 2 + i * W / 6, g - 34, g - 10, 6, rings=False) for i in (0, 6)]
    for i in range(5): x = cx - W / 2 + 20 + i * (W - 40) / 4; b(x - 5, g - 4, 10, 12, STONE[2]); b(x - 5, g - 4, 4, 12, STONE[4])
    keep('h_bridgerail', cx, g - 12)


def h_moongate():
    begin(250, 128); g = 120; cx = 125; wall(0, g - 58, 250, 58, WHITE, foot=8, seed=5); [lattice(cx + x - 14, g - 42, 28, 24, k, lit=False, wood=GREY) for x, k in ((-92, 'ice'), (92, 'round'))]; o(cx, g - 32, 38, 38, WHITE[4]); b(cx - 38, g - 32, 76, 32, WHITE[4]); moon(cx, g - 28, 30, lit=False)
    px = kit.im.load(); [px.__setitem__((x, y), (0, 0, 0, 0)) for y in range(g - 57, g + 3) for x in range(cx - 29, cx + 30) if math.hypot(x - cx, y - g + 28) < 29.5]; b(cx - 12, g + 1, 25, 3, MARBLE[4])
    for a, w in ((-81, 88), (81, 88)): roof(cx + a, g - 58, w, 13, 'grey', .96, 3, crest=None, tails=False, beasts=0, bells=False, col=5)
    roof(cx, g - 66, 104, 20, 'grey', .70, 9, crest='plum', beasts=1); keep('h_moongate', cx, g)


def h_stall(name, tiles, goods, seed, col):
    begin(112, 112); g = 104; cx = 56; [b(cx + s * 40 - 2, g - 70, 4, 70, DARKWOOD[2]) or b(cx + s * 40 - 2, g - 70, 1, 70, DARKWOOD[5]) for s in (-1, 1)]; b(cx - 44, g - 28, 88, 28, DARKWOOD[2]); b(cx - 46, g - 30, 92, 4, DARKWOOD[5]); b(cx - 46, g - 30, 92, 1, DARKWOOD[6]); silk(cx - 42, g - 25, 84, 20, col, seed, 0); [blossom(cx - 30 + i * 20, g - 15, 4, (GILT[2], GILT[4])) for i in range(4)]
    goods(cx, g - 30); roof(cx, g - 68, 106, 26, tiles, .56, 9, crest=None, beasts=1, col=5); [lantern(cx + s * 34, g - 66, 5) for s in (-1, 1)]; keep(name, cx, g)


def fruit(cx, y):
    for i, c in enumerate((('8a2430', 'd8402f', 'ff9a6a'), ('a4602a', 'ee9a34', 'ffd98a'), ('5a7a24', 'a8c050', 'eef0a0'), ('6a2450', 'b04a7a', 'f0a0c0'))):
        x = cx - 33 + i * 22; [(o(x + a, y - 3 - r * 5, 3.4, 3.4, c[0]), o(x + a - .5, y - 3.5 - r * 5, 2.6, 2.6, c[1]), put(x + a - 1, y - 5 - r * 5, c[2])) for r in range(3) for a in [(-6 + r * 3) + j * 6 for j in range(3 - r)]]


def dumplings(cx, y):
    for x, n in ((-28, 3), (0, 2), (28, 3)):
        for i in range(n): yy = y - i * 8; b(cx + x - 11, yy - 8, 22, 8, 'b98a4a'); b(cx + x - 11, yy - 8, 22, 2, 'ecc886'); b(cx + x - 11, yy - 1, 22, 1, '7a5228'); [b(cx + x - 9 + j * 4, yy - 5, 1, 4, '8a6030') for j in range(5)]
        yy = y - n * 8; [(o(cx + x - 6 + j * 6, yy - 1, 3.4, 2.8, 'd8cfc8'), o(cx + x - 6.5 + j * 6, yy - 1.6, 2.6, 2, 'fffaf0')) for j in range(3)]


def kites(cx, y):
    for i, (x, h, c) in enumerate(((-28, 8, RED), (0, 14, BLUE), (28, 8, AMBER))): m = y - h - 12; poly([(cx + x, m - 13), (cx + x + 11, m), (cx + x, m + 12), (cx + x - 11, m)], c[2]); poly([(cx + x, m - 11), (cx + x + 9, m), (cx + x, m), (cx + x - 9, m)], c[4]); l([(cx + x, m - 12), (cx + x, m + 11)], GILT[4]); o(cx + x, m, 2, 2, GILT[5]); [b(cx + x + math.sin(j) * 2, m + 13 + j * 2, 2, 1, c[5]) for j in range(5)]


def masks(cx, y):
    for i, c in enumerate((('8a2430', 'd8402f'), ('d8cfc8', 'fffaf0'), ('1c6563', '5fb68c'), ('a9601f', 'f2bd4e'))): x = cx - 33 + i * 22; o(x, y - 11, 8, 10, c[0]); o(x - .8, y - 12, 7, 9, c[1]); [b(x + s * 3 - 1, y - 14, 3, 2, INK) for s in (-1, 1)]; b(x - 3, y - 6, 6, 1, INK); o(x, y - 19, 2, 2, GILT[4]); [put(x + s * 5, y - 9, 'e2694a') for s in (-1, 1)]


HOUSES = {'mansion': mansion, 'bao': s_bao, 'hua': s_hua, 'lian': s_lian, 'gu': s_gu, 'dou': s_dou, 'yushan': s_yushan, 'cha': s_cha, 'records': h_records, 'pagoda': h_pagoda, 'paifang': h_paifang, 'theatre': h_theatre, 'bridge': h_bridge, 'bridge2': lambda: h_bridge('h_bridge2', 'rose', 'plum', False), 'moongate': h_moongate,
          'home1': lambda: home('h_home1', 176, 104, RED, 'rose', 51, ((-40, 52),)), 'home2': lambda: home('h_home2', 150, 92, AMBER, 'jade', 62, ((44, 44),)), 'home3': lambda: home('h_home3', 190, 112, BLUE, 'grey', 73, ((-56, 56), (30, 40))), 'home4': lambda: home('h_home4', 132, 84, PLUM, 'plum', 84),
          'river1': lambda: stilt('h_river1', 3, 42, 'grey', RED, 2, 'plum', (BLUE, ROSE)), 'river2': lambda: stilt('h_river2', 4, 38, 'rose', DARKWOOD, 5, 'pearl'), 'river3': lambda: stilt('h_river3', 3, 40, 'jade', RED, 8, 'gourd', None, False), 'river4': lambda: stilt('h_river4', 3, 38, 'plum', JADE, 3, 'pearl', (AMBER, PLUM, JADE)), 'river5': lambda: stilt('h_river5', 2, 44, 'amber', RED, 6, 'plum'), 'river6': lambda: stilt('h_river6', 3, 40, 'rose', BLUE, 9, 'plum', None, False),
          'fruit': lambda: h_stall('h_fruit', 'jade', fruit, 1, RED), 'dumpling': lambda: h_stall('h_dumpling', 'amber', dumplings, 2, BLUE), 'kite': lambda: h_stall('h_kite', 'blue', kites, 3, AMBER), 'mask': lambda: h_stall('h_mask', 'rose', masks, 4, PLUM)}


def look(names, table, file, wide=1700, back='#8fb0a0', zoom=1):
    kit.parts.clear(); [table[n]() for n in names]; ims = [(n, p[0].crop(p[0].getbbox())) for n, p in kit.parts.items()]; x = y = 8; row = 0; at = []
    for n, im in ims:
        if x + im.width + 8 > wide: x = 8; y += row + 10; row = 0
        at.append((x, y, im)); x += im.width + 10; row = max(row, im.height)
    out = Image.new('RGBA', (wide, y + row + 8), back); [out.alpha_composite(im, (x, y)) for x, y, im in at]; out.resize((out.width * zoom, out.height * zoom), 0).convert('RGB').save(file); print(file, out.size)


if __name__ == '__main__':
    a = sys.argv[1:]; to = os.environ.get('LOOK', 'hollow_look.png'); look([n for n in a if n in HOUSES] or list(HOUSES), HOUSES, to)
