"""The house furniture, every piece of the shop as what its name says and as large as in life: furn_<item id>; and the bed and wardrobe
every house has. How large a piece is stands in Data/HouseFurnitureSizes.csv, in metres; the game reads the same list for the ground it
takes up. They are packed by rooms.py, in the same woods, cloths and light as the rooms they stand in."""
import csv, math, os, random
from PIL import Image, ImageDraw
from clay import noise
from kit import *
from joinery import *
import kit

SMOKE = ['1c1a22', '34303c', '544e5c', '7a7482', 'a49ea8', 'd4d0d4']; BIRCH = ['5a4028', '8a6840', 'b89460', 'dcbc84', 'f2dcae', 'fff4d8']; CHESTNUT = ['2a120a', '4c2412', '743c1e', '9c5a30', 'c07e4a', 'e4ac74']
TONES = (RED, TEAL, ORANGE, GREEN, ROSE, VIOLET, BLUE, SMOKE); WOODS = (PINE, OAK, BIRCH, DARK, CHESTNUT, PINE, OAK, BIRCH)
ENAMEL = lambda t: [t[0], t[1]] + ['%02x%02x%02x' % tuple(round(p * .55 + q * .45) for p, q in zip(bytes.fromhex(x), bytes.fromhex(y))) for x, y in zip(t[2:], CREAM[2:])]


def legs(xs, y, h, w): [tube(x, y, 4, h, w) for x in xs]


def quilt(x, y, w, h, t, trim, seed=0):
    """A patched cover, hanging over the foot of the bed."""
    def at(a, e):
        if a in (0, w - 1) or e == h - 1: return tone(t, .4)
        i, j, u, v = a // 6, e // 6, a % 6, e % 6; other = (i + j) % 2; ramp = trim if other and 1 < u < 5 and 1 < v < 5 and abs(u - 3) + abs(v - 3) < 3 else t; k = 3.3 - 1.1 * a / w - (1.5 if e > h - 7 else 0) - (.8 if u == 0 or v == 0 else 0) + (.7 if u == 1 or v == 1 else 0) + (noise(a * .3 + seed, e * .3, 4) - .5) * 1.1
        return tone(trim, k + .3) if h - 4 < e < h - 1 else tone(ramp, k)
    face(x, y, w, h, at)


def bed(w, h, wood_, t, trim, two=False):
    """Seen from its foot: headboard, pillows, sheet, quilt."""
    timber(1, 5, w - 2, 15, wood_, .2); [timber(3 + i * (w - 6) // 3, 8, (w - 6) // 3 - 1, 9, wood_, -.4) for i in range(3)]; timber(0, 2, w, 5, wood_, 1.0, True); [ball(x, 2.5, 2.6, 2.6, BRASS, .5) for x in (3, w - 4)]
    face(2, 14, w - 4, h - 20, lambda a, e: tone(LINEN, 4.4 - a / w * 1.2 + (noise(a * .4, e * .5, 1) - .5) * .8)); n = 2 if two else 1; q = (w - 8) / n; [cushion(4 + i * q, 12, q - 1, 10, LINEN, .5) for i in range(n)]
    cushion(w / 2 - 5, 16, 10, 7, trim, .4); y = 24; quilt(2, y, w - 4, h - y - 6, t, trim); face(2, y - 2, w - 4, 4, lambda a, e: tone(LINEN, 4.8 - e * .7 - a / w)); [tube(x, h - 9, 4, 7, wood_) for x in (1, w - 5)]; timber(1, h - 8, w - 2, 4, wood_, .5, True); shade(w / 2, h - 2, w / 2 - 1, 2)


def wardrobe(w, h, wood_, inlay):
    timber(1, 5, w - 2, h - 9, wood_, .1); timber(-1 + 1, 1, w, 6, wood_, 1.1, True); b(2, 7, w - 4, 1, wood_[0]); mid = w // 2
    for x in (4, mid + 1):
        q = mid - 5; timber(x, 9, q, h - 25, wood_, .5); face(x + 2, 11, q - 4, h - 29, lambda a, e: None if e < 4 and abs(a - (q - 5) / 2) > (q - 5) / 2 - 2 + e * .7 else tone(inlay, 2.5 + (noise(a * .5, e * .3, 2) - .5) - e * .012 + (.9 if e < 5 and a < 3 else 0))); X, Y = x + q / 2 - .5, 11 + (h - 29) / 2; [put(X + a, Y + e, GOLD, 4) for a, e in ((0, -4), (0, 4), (-3, 0), (3, 0), (-1, -2), (1, -2), (-1, 2), (1, 2), (-2, -1), (2, -1), (-2, 1), (2, 1))]
        timber(x, h - 15, q, 9, wood_, .3); b(x + q // 2 - 2, h - 11, 5, 2, BRASS[2]); b(x + q // 2 - 2, h - 11, 4, 1, BRASS[5])
    [b(mid + q, 9 + (h - 25) // 2, 2, 4, BRASS[4]) for q in (-4, 3)]; [tube(x, h - 5, 4, 3, wood_) for x in (2, w - 6)]; shade(w / 2, h - 2, w / 2 - 1, 2)


def make_home():
    begin(44, 62); bed(44, 61, OAK, BLUE, GOLD, True); keep('bed', 22, 59)
    begin(44, 62); wardrobe(44, 61, OAK, RED); keep('wardrobe', 22, 59)


# ---- the furniture of the shop, each piece as large as in life -----------------------------------------------------------------------------
SIZES = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../Assets/Resources/Data/HouseFurnitureSizes.csv'))
METRE = 26                                                                # drawn pixels to a metre; a hero stands forty high
SNOW = ['5a5c74', '888ca4', 'b8bccc', 'dce0e8', 'f2f4f8', 'ffffff']; SMOKED = ['101420', '1c2434', '2c3a4e', '44586c', '6c8494', 'a8c0c8']; BAMBOO = ['4a3a10', '7a6420', 'a89038', 'd0bc58', 'ecdc88', 'fcf4bc']; DUSK = ['3a5088', '5c80b8', '8cb4d4', 'c4d8d4', 'f4dca4', 'ffeec0']; BRICK = ['3c1810', '6a2c1c', '94482c', 'b86c48', 'd89c74', 'f0c8a0']; PLUM = ['200c2c', '3c1c4c', '64347a', '9058a4', 'bc88c8', 'e8c4ec']


HEX = lambda q: tuple(bytes.fromhex(q)) + (255,)
def size_of(kind, v): return next((float(r['width']) * METRE, float(r['depth']) * METRE, float(r['height']) * METRE) for r in csv.DictReader(open(SIZES)) if r['id'] == f'{kind}_{v + 1:02d}')
def pull(x, y, long=5, upright=False, ramp=BRASS): w, h = (2, long) if upright else (long, 2); b(x, y, w, h, ramp[2]); b(x, y, max(1, w - 1), max(1, h - 1), ramp[5])
def scene(x, y, w, h, near=GREEN, sky=DUSK, seed=0, hills=.62):
    """A view through glass, or a picture on a screen."""
    face(x, y, w, h, lambda a, e: tone(near, 3.6 - (e - h * hills) * .16 + (noise(a * .5, e * .7, 1) - .5) * 1.2) if e > h * hills + math.sin(a * .24 + seed) * h * .07 else tone(VIOLET, 3.4) if e > h * (hills - .13) + math.sin(a * .13 + seed * 2) * h * .06 else tone(sky, 1.2 + e / h * 5.4 + (noise(a * .16, e * .6, seed) - .5)))
def glint(x, y, n=5): [put(x + i, y - i, GLASS, 5) for i in range(n)]; [put(x + 3 + i, y - i, GLASS, 4.4) for i in range(max(1, n - 2))]
def feet(w, g, ramp, h=4, wide=4, inset=2): [tube(x, g - h, wide, h, ramp) for x in (inset, w - inset - wide)]
def enamel(x, y, w, h, t): w, h = round(w), round(h); face(x, y, w, h, lambda a, e: None if a in (0, w - 1) and e in (0, h - 1) else tone(t, .5) if a in (0, w - 1) or e in (0, h - 1) else tone(t, 3.7 - a / w * 1.3 + (1 if a == 1 or e == 1 else 0) - (.9 if a == w - 2 else 0) + (noise(a * .4, e * .3, 3) - .5) * .5))
def top(x, y, w, h, ramp, round_=4.0, edge=3):
    """A table top seen from above, and its front edge."""
    w, h = round(w), round(h); inside = lambda a, e, m=0: abs((a + .5 - w / 2) / (w / 2 - m)) ** round_ + abs((e + .5 - h / 2) / (h / 2 - m)) ** round_ <= 1
    face(x, y, w, h + edge, lambda a, e: (tone(ramp, .4) if not inside(a, e, 1) else tone(ramp, 3.9 - a / w * 1.0 + (noise(a * .09, e * 1.0, 2) - .5) * 1.5)) if inside(a, e) else tone(ramp, 1.2 if e < h + edge - 1 else .4) if e > h / 2 and inside(a, max(0, e - edge)) else None)
def marble(ramp=SNOW): return [mix(q, 'c8c4d8', .12) for q in ramp]
def mix(p, q, t): return '%02x%02x%02x' % tuple(round(u + (v - u) * t) for u, v in zip(bytes.fromhex(p), bytes.fromhex(q)))
def pattern(w, h, fn): face(0, 0, w, h, fn)


def BED(v, W, D, H, t, t2, w_):
    long = round(D * .92); w = round(W)
    if v == 3:                                                            # a futon on its mat
        begin(w + 6, long + 6); planked(0, 3, w + 6, long, BAMBOO, 4, -.2, True); cushion(3, 1, w, long - 2, LINEN, .6); cushion(w / 2 - 8, 4, 22, 9, CREAM, .5); quilt(3, 18, w, long - 21, BLUE, LINEN, 3); shade(w / 2 + 3, long + 3, w / 2, 1); return w / 2 + 3, long + 3
    if v == 6:                                                            # two beds, one above the other
        h = round(H * .95) + 30; begin(w + 8, h); [timber(x, 2, 5, h - 5, w_, .5, False) for x in (1, w + 2)]
        for y, c_ in ((8, t), (h - 40, t2)): timber(3, y + 22, w + 2, 6, w_, .8, True); cushion(5, y, w - 2, 12, LINEN, .6); cushion(8, y + 1, 16, 8, c_, .8); quilt(5, y + 10, w - 2, 13, c_, GOLD, y)
        face(6, 38, w - 4, h - 80, lambda a, e: tone(BLACK, .8 + e * .06)); [timber(x, 6, 3, h - 10, PINE, .6, False) for x in (w - 12, w - 3)]; [timber(w - 11, y, 10, 2, PINE, 1.2, True) for y in range(12, h - 6, 7)]; shade(w / 2 + 4, h - 3, w / 2, 2); return w / 2 + 4, h - 2
    up = {0: 8, 1: 14, 2: 40, 4: 7, 5: 10, 7: 24}[v]; h = long + up; begin(w + 4, h + 3)
    wood_ = {4: WHITEWOOD, 5: PINE, 7: GOLD, 2: WHITEWOOD}.get(v, w_); two = w > 34
    if v == 2:                                                            # posts, a canopy and curtains tied back
        face(4, 8, w - 4, up + 6, lambda a, e: tone(ROSE, 1.8 + .7 * math.sin(a * .7) - e * .02))
    kit.im.paste(Image.new('RGBA', (1, 1)), (0, 0)); keep_ = kit.im; begin(w, long); bed(w, long, wood_, {2: ROSE, 7: RED, 4: SMOKE, 5: GREEN}.get(v, t), {2: LINEN, 7: GOLD, 4: LINEN}.get(v, t2), two); own = kit.im; kit.im = keep_; kit.d = ImageDraw.Draw(keep_); keep_.alpha_composite(own, (2, up))
    if v == 1: cushion(1, 3, w + 2, up + 6, t, .4, True)
    if v == 5: [ball(x, 9, 4, 5, PINE, .4) for x in (4, w)]; [tube(3, y, w - 2, 5, PINE, .3) for y in (4, 10)]; [ball(w + 1, y + 2.5, 2.4, 2.4, STRAW, .6) for y in (4, 10)]
    if v == 7: cushion(3, 8, w - 2, up + 2, RED, .3, True); [seam([(2 + (w / 2) * q, 8 - 7 * math.sin(q * math.pi / 2)) for q in (i / 8 for i in range(17))], GOLD, k, 2) for k in (4,)]; ball(w / 2 + 2, 3, 4, 3, GOLD, .9); ball(w / 2 + 2, 3, 1.6, 1.6, RED, .9, line=False)
    if v == 2:
        timber(0, 0, w + 4, 6, WHITEWOOD, .8, True); drape(0, 5, w + 4, 9, ROSE, 7, .6, GOLD, 0, 2); [timber(x, 5, 4, h - 6, WHITEWOOD, .5, False) for x in (0, w)]; [drape(x, 12, 11, up + 22, ROSE, 3, .3, GOLD, q, 3) for x, q in ((3, -.5), (w - 10, .5))]
    return w / 2 + 2, h


def SOFA(v, W, D, H, t, t2, w_):
    w, h = round(W), round(H * .9 + D * .42)
    if v == 3: begin(w + 4, h); c_ = ORANGE; face(1, 1, w + 2, h - 3, lambda a, e: None); ball(w / 2 + 2, h * .60, w / 2, h * .36, c_, .2); ball(w / 2 + 2, h * .40, w * .34, h * .34, c_, .4, line=False); [seam([(w / 2 + 2 + q, h * .12), (w / 2 + 2 + q * 2.6, h * .5), (w / 2 + 2 + q * 2.8, h * .88)], c_, 1.6) for q in (-4, 4)]; ball(w / 2 + 2, h * .1 + 1, 2.4, 1.8, c_, -.4); shade(w / 2 + 2, h - 3, w / 2 - 1, 2); return w / 2 + 2, h - 2
    if v == 1: h = round(H * .9 + D * .55)
    c_ = {0: t, 1: TEAL, 2: PLUM}[v]; front = round(H * .9 + 24 * .42) if v == 1 else h; begin(w + 4, h + 1); arm = 9; n = max(2, round((w - arm * 2) / 19)); q = (w - arm * 2) / n; cushion(4, 1, w - 4, front * .62, c_, .1, True)
    [cushion(2 + arm + i * q, front * .20, q, front * .34, c_, .7, seed=i) for i in range(n)]; [cushion(2 + arm + i * q, front * .48, q, front * .36, c_, .9, seed=i + 5) for i in range(n)]; b(4, front - 6, w - 4, 3, c_[1]); [cushion(x, front * .24, arm + 1, front * .66, c_, .3) for x in (1, w - arm + 2)]
    if v == 1: long = round(w * .34); cushion(1, front * .46, long, h - front * .46 - 2, c_, .9); cushion(3, h - 11, long - 4, 8, c_, .2); cushion(12, front * .22, 12, 11, GOLD, .4)
    cushion(arm + 3, front * .24, 11, 11, t2, .5); cushion(w - arm - 11, front * .24, 11, 11, GOLD if v != 2 else ROSE, .4)
    if v == 2: seam([(4 + (w - 6) * i / 12, 3 - 2 * math.sin(i / 12 * math.pi)) for i in range(13)], GOLD, 4)
    [tube(x, front - 4, 4, 4, w_) for x in ((w - 5,) if v == 1 else (4, w - 5))]; shade(w / 2 + 2, h - 2, w / 2 - 2, 2); return w / 2 + 2, h - 1


def WIN(v, W, D, H, t, t2, w_):
    w, h = round(W), round(H * .95); begin(w + 4, h + 5); wood_ = [w_, OAK, WHITEWOOD, DARK, STEEL, WHITEWOOD, ROCK_TOP, OAK][v]; mid = w / 2 + 2; r = w / 2
    def inside(a, e, m):
        x = abs(a + .5 - w / 2); lim = w / 2 - m
        if v in (1, 3): return x <= lim and e >= m and (e >= r or math.hypot(x, r - e) <= r - m) and e < h - m
        if v == 6: c_ = w * .95; return x <= lim and e < h - m and (e > c_ * .86 or math.hypot(x + c_ - w / 2, c_ * .86 - e) <= c_ - m)
        return x <= lim and m <= e < h - m
    colours = (RED, GOLD, BLUE, GREEN, VIOLET, TEAL); scene(2, 0, w, h, GREEN, DUSK, v); px = kit.im.load(); keep_ = {(a, e): px[a + 2, e] for a in range(w) for e in range(h)}
    def at(a, e):
        if not inside(a, e, 0): return (0, 0, 0, 0)
        if not inside(a, e, 3): return tone(wood_, .3 if not inside(a, e, 1) else 3.2 - a / w * 1.2 + (noise(a * .3, e * .3, 2) - .5))
        if v == 3: i = (math.floor(math.atan2(e - r, a - w / 2) * 2.6), int(math.hypot(a - w / 2, e - r) / 6)); u = math.hypot(a - w / 2, e - r) / 6 % 1; return tone(BLACK, .8) if u < .17 or abs((math.atan2(e - r, a - w / 2) * 2.6) % 1) < .10 else tone(colours[(i[0] * 2 + i[1]) % 6], 4.0 + (noise(a * .3, e * .3, 4) - .5) * 1.6)
        return keep_[a, e]
    face(2, 0, w, h, lambda a, e: at(a, e)); [px.__setitem__((a + 2, e), (0, 0, 0, 0)) for a in range(w) for e in range(h) if not inside(a, e, 0)]
    if v != 3: [timber(2 + w * i / n - 1, 3 if v not in (1, 6) else 8, 3, h - 6 - (5 if v in (1, 6) else 0), wood_, .5, False, False) for n in ({0: 2, 1: 2, 2: 4, 4: 2, 5: 2, 6: 3, 7: 5}[v],) for i in range(1, n)]
    if v in (0, 1, 2, 5, 6): timber(5, h * .5, w - 6, 3, wood_, .7, True, False)
    if v == 2: [face(2 + q, 3, 13, h - 6, lambda a, e: HEX('d8ecf0') if (a + e) % 9 == 0 else None) for q in (3, w - 16)]
    glint(8, round(h * .4), 5); v in (4, 7) and glint(round(w * .6), round(h * .5), 7)
    if v in (0, 5, 7): wide = max(8, round(w * (.30 if v != 7 else .16))); drape(1, 2, wide, h - 3, t if v else RED, 3.6, .3, GOLD, -.45, v); drape(w + 3 - wide, 2, wide, h - 3, t if v else RED, 3.6, 0, GOLD, .45, v); timber(0, 0, w + 4, 3, BRASS, .6, True)
    timber(0, h, w + 4, 4, wood_, 1.0, True)
    if v in (2, 5): [leaves(x, h - 2, 7, 3, 20, seed=int(x), blooms=(ROSE, GOLD), size=2) for x in ((mid,) if v == 5 else (mid - 14, mid + 14))]
    lamp(mid, h / 2, 26 + w / 2, 'l'); return mid, h + 4


def TV(v, W, D, H, t, t2, w_):
    w, h = round(W), round(H * .95 + D * .25)
    if v in (1, 2):
        begin(w + 4, h + 4); enamel(2, 1, w, h - 6, BLACK); scene(4, 3, w - 4, h - 10, t if v == 1 else BLUE, DUSK, v); ball(w * .7, h * .28, 2.4, 2.4, GOLD, 1.2, line=False); glint(7, h // 2, 7); b(w / 2 - 3, h - 5, 10, 4, STEEL[1]); b(w / 2 - 8, h - 2, 20, 3, STEEL[2]); b(w / 2 - 8, h - 2, 19, 1, STEEL[4]); lamp(w / 2 + 2, h / 2, 30 + w / 3, 'c'); shade(w / 2 + 2, h, w / 3, 1); return w / 2 + 2, h + 1
    leg = 9 if v == 3 else 0; begin(w + 4, h + 9); [seam([(w / 2 + 2, 7), (w / 2 + 2 + q * 7, 0)], BRASS, 4) for q in (-1, 1)]; case = OAK if v == 3 else SMOKE; body = h - leg + 4; timber(2, 6, w, body, case, .4); side = 7 if v == 3 else 4; enamel(4, 8, w - 4 - side, body - 5, BLACK); scene(6, 10, w - 8 - side, body - 9, t2, DUSK, v); glint(7, 8 + body // 2, 4)
    [ball(w - 2 - side / 4, y, 1.7, 1.7, BRASS, .6) for y in (11, 16)]; [slant_(x, h + 7, x + q, h - 2, w_) for x, q in ((5, 2), (w - 2, -2))] if leg else feet(w + 4, 6 + body + 1, STEEL, 2, 3, 5); shade(w / 2 + 2, (h + 7 if leg else 7 + body), w / 2 - 2, 1); lamp(w / 2, 6 + body / 2, 26, 'c'); return w / 2 + 2, h + 8 if leg else 8 + body


def slant_(x0, y0, x1, y1, ramp, w=3): seam([(x0, y0), (x1, y1)], ramp, .4, w + 1); seam([(x0, y0 - 1), (x1, y1)], ramp, 3.2, max(1, w - 1))


def TVTABLE(v, W, D, H, t, t2, w_):
    w, h = round(W), round(H * .95 + D * .45); begin(w + 4, h + 3); wood_ = [PINE, SMOKE, OAK, PINE, STEEL, DARK, STEEL, BAMBOO][v]; f = 6; g = h
    if v == 2: top(2, 1, w, 6, wood_, 8, 5); [b(x, 11, 4, 4, STEEL[2]) for x in (8, w - 6)]; b(6, 14, w - 4, 1, OAK[0]); return w / 2 + 2, h
    if v in (0, 6, 7): [timber(x, 6, 4, h - 8, wood_, .4, False) for x in (3, w - 3)]; timber(3, h - 9, w, 4, PINE if v == 6 else wood_, .8, True); books(9, h - 9, random.Random(v), 14); GOODS[('jar', 'basket', 'vase')[v // 3]](w - 20, h - 9, random.Random(v))
    elif v == 3: n = max(2, w // 15); [(planked(2 + i * w / n, 7, w / n, h - 9, PINE, 5, .1, True, i), timber(2 + i * w / n, 7, 3, h - 9, OAK, .5, False)) for i in range(n)]; books(7, h - 8, random.Random(1), 0)
    else:
        n = max(2, round(w / 14)); timber(2, 6, w, h - 9, wood_, .1)
        for i in range(n): x, q = 4 + i * (w - 4) / n, (w - 4) / n - 1; (face(x, 9, q, h - 15, lambda a, e: tone(SMOKED, 1.4 + e * .1 + (1.8 if (a + e) % 11 < 2 else 0))), timber(x + q - 1, 8, 2, h - 13, STEEL, .6, False, False)) if v == 4 else (timber(x, 9, q, h - 15, wood_, .7), ball(x + q / 2, 9 + (h - 15) / 2, 1.4, 1.4, BRASS, .8, line=False))
    top(2, 1, w, f, GLASS if v == 4 else wood_, 8, 3); v not in (4,) and (b(w * .2, 2, w * .64, 2, t[3]), b(w * .2, 2, w * .64, 1, t[5])); v in (1, 4, 5) and feet(w + 4, h, wood_, 3, 4, 4); shade(w / 2 + 2, h - 1, w / 2 - 2, 2); return w / 2 + 2, h


def shade_(x, y, w0, w1, h, t, trim=GOLD, step=5):
    """A lamp shade, narrow above and wide below."""
    m = math.ceil(w1 / 2) + 1; face(x - m, y, m * 2 + 1, h, lambda a, e: (lambda half: None if abs(a - m) > half else tone(t, .5) if abs(a - m) > half - .9 or e == 0 else tone(t, 4.7 - (a - m + half) / (2 * half) * 1.7 - (.8 if (a + e // 5) % step == 0 else 0)) if e < h - 3 else tone(trim, 4))((w0 + (w1 - w0) * e / h) / 2))
def bulb(x, y, r=2.6, reach=40): ball(x, y, r, r, GOLD, 1.8, line=False); lamp(x, y, reach, 'l')
def candle(x, y): b(x - 1, y - 6, 3, 6, CREAM[4]); b(x - 1, y - 6, 1, 6, CREAM[5]); b(x, y - 9, 1, 3, GOLD[5]); b(x - 1, y - 8, 3, 2, ORANGE[4]); lamp(x, y - 7, 26, 'l')


def CLAMP(v, W, D, H, t, t2, w_):
    w, h = round(W), round(H * .95) + 6; m = w / 2 + 3; begin(w + 6, h + 2); drop = round(h * .32); chain = lambda y1: [put(m, i, BRASS, 1 + 2 * (i % 2)) for i in range(y1)]
    if v == 0: [put(m, i, BLACK, 2) for i in range(h - 10)]; b(m - 2, h - 11, 5, 4, BRASS[2]); b(m - 2, h - 11, 4, 2, BRASS[4]); bulb(m, h - 4, 3.6, 78)
    if v in (1, 4):
        chain(drop); y = round(h * .62); n = 5 if v == 1 else 7; ball(m, drop + 2, 3, 3, BRASS, .6); tube(m - 2, drop, 4, y - drop, BRASS)
        for i in range(n): X = 4 + (w - 2) * i / (n - 1); seam([(m, y), ((m + X) / 2, y + 7 - abs(X - m) * .03), (X, y - 1)], BRASS, 3.8, 2); candle(X, y - 2)
        ball(m, y + 3, 4, 4, BRASS, .5)
        if v == 4: [([seam([(3 + w * i / 14, y + 1 + 9 * math.sin(i / 14 * math.pi)), (3 + w * i / 14, y + 5 + 11 * math.sin(i / 14 * math.pi))], GLASS, 3 + i % 3), put(3 + w * i / 14, y + 6 + 11 * math.sin(i / 14 * math.pi), GLASS, 5)]) for i in range(15)]; [seam([(m, drop + 2), (m + q * w * .3, y - 8), (m + q * w * .46, y - 2)], GLASS, 4) for q in (-1, 1)]
        lamp(m, y, 100, 'l')
    if v == 2: chain(drop); r = w / 2; ball(m, drop + r * .92, r, r * .92, CREAM, .9); [seam([(m - r * math.cos(q) + 1, drop + r * .92 + r * .92 * math.sin(q)), (m + r * math.cos(q) - 1, drop + r * .92 + r * .92 * math.sin(q))], CREAM, 2.6) for q in (-.9, -.5, -.15, .2, .55, .9)]; b(m - 3, drop - 1, 7, 2, DARK[2]); b(m - 3, drop + r * 1.84 - 1, 7, 2, DARK[2]); b(m, drop + r * 1.84, 1, 6, RED[3]); lamp(m, drop + r, 90, 'l')
    if v == 3: [put(m, i, BLACK, 2) for i in range(drop)]; face(3, drop, w, h - drop - 5, lambda a, e: (lambda half: None if abs(a - w / 2 + .5) > half else tone(STEEL, 4 - a / w * 3 + (1 if e < 2 else 0)))(3 + (w / 2 - 3) * min(1, (e / (h - drop - 6)) ** .6))); bulb(m, h - 4, 3.4, 84)
    if v == 5: [seam([(x, 0), (x, h - 9)], STEEL, 3) for x in (8, w - 3)]; enamel(3, h - 10, w, 6, SNOW); b(5, h - 5, w - 4, 3, 'fff8dc'); lamp(m, h - 3, 100, 'l')
    if v == 6: tube(m - 2, 0, 4, drop, BRASS); y = drop + 2; [face(m + (3 if q > 0 else -w * .5), y + 1, w * .5 - 3, 5, lambda a, e: tone(OAK, .4) if e in (0, 4) else tone(OAK, 3.6 - e * .4 + (noise(a * .2, e, 2) - .5))) for q in (-1, 1)]; ball(m, y + 3, 6, 4, BRASS, .4); [ (shade_(m + q * 8, y + 6, 4, 9, 7, CREAM), bulb(m + q * 8, y + 13, 2, 40)) for q in (-1, 0, 1)]
    if v == 7:
        f = lambda q: (3 + w * q, 3 + 34 * q * (1 - q)); [seam([(3 + w * i / 16, 3 + (h * .5 + k * 5) * 4 * (i / 16) * (1 - i / 16) * .5) for i in range(17)], OAK, 1.4) for k in range(3)]; dice = random.Random(3)
        for k in range(3):
            for i in range(9): q = (i + .5) / 9; X, Y = 3 + w * q, 3 + (h * .5 + k * 5) * 2 * q * (1 - q); b(X, Y, 1, 3, OAK[3]); ball(X, Y + 4, 1.7, 1.9, (GOLD, ROSE, CREAM)[(i + k) % 3], 1.7, line=False); lamp(X, Y + 4, 12, 'l')
    return m, h


def DLAMP(v, W, D, H, t, t2, w_):
    w, h = round(W), round(H * .95 + D * .25) + 3; m = w / 2 + 3; begin(w + 6, h + 3); base = lambda r=5, q=BRASS: (b(m - r, h - 3, r * 2, 3, q[1]), b(m - r, h - 3, r * 2 - 1, 1, q[4]))
    if v == 0: ball(m, h - 6, 3.8, 4, t2, .4, gloss=True); b(m - 1, h - 11, 2, 3, BRASS[3]); shade_(m - .5, 1, 6, w + 2, h - 11, t); base(4); lamp(m, 6, 54, 'l')
    if v in (1, 4): x0 = 5; s = STEEL if v == 1 else RED; b(2, h - 3, 9, 3, s[1]); b(2, h - 3, 8, 1, s[4]); seam([(6, h - 3), (x0, h * .45), (w * .62, 4)], s, 3.6, 2); ball(x0 + .5, h * .45, 1.6, 1.6, BRASS, .8); face(w * .55, 2, w * .45 + 4, 5, lambda a, e: tone(s, 4 - a * .1) if e < 3 else HEX('fff4c8')); lamp(w * .8, 9, 50, 'l')
    if v == 2: tube(m - 1, 6, 3, h - 8, BRASS); ball(m, 4.6, w / 2 + 1, 4, GREEN, .8, gloss=True); face(m - w / 2 - 1, 5, w + 3, 4, lambda a, e: None if e > 1 and False else tone(GREEN, 1.4) if e < 1 else tone(GOLD, 4.6) if e == 1 else (0, 0, 0, 0)); base(5); b(m + 3, 7, 1, 5, GOLD[4]); lamp(m, 8, 54, 'l')
    if v == 3: tube(m - 2, h * .5, 4, h * .5 - 1, CREAM, .3); ball(m, h * .34, w / 2 + 1, h * .30, RED, .6); [ball(m + a, h * .34 + e, 1.3, 1.1, LINEN, 1, line=False) for a, e in ((-3, -2), (2, -3), (4, 1), (-1, 1))]; b(m - w / 2, h * .54, w, 2, GOLD[5]); lamp(m, h * .5, 50, 'l')
    if v == 5: ball(m, h * .42, w / 2, h * .36, CREAM, 1.1, gloss=True); base(4, STEEL); b(m - 2, h - 6, 4, 3, STEEL[3]); lamp(m, h * .42, 60, 'l')
    if v == 6: tube(m - 3, h * .72, 7, h * .28 - 1, STEEL, .2, flare=lambda q: .8 + .4 * q); face(m - 3, 3, 7, h * .7 - 2, lambda a, e: tone(VIOLET, 3.2 - a * .15) if a not in (0, 6) else tone(VIOLET, 1.4)); [ball(m + a, y, r, r * 1.2, ORANGE, .9, line=False) for a, y, r in ((0, 7, 1.7), (-1, 11, 2.1), (.6, 4, 1.1))]; b(m - 2, 1, 5, 2, STEEL[3]); lamp(m, 8, 46, 'f')
    if v == 7: b(m - 3, 2, 7, 3, OAK[3]); b(m - 3, 2, 6, 1, OAK[5]); face(m - 4, 5, 9, h - 6, lambda a, e: tone(GLASS, 1.8) if a in (0, 8) or e > h - 8 else tone(GLASS, 2.6 + (1.6 if a == 2 else 0))); [ball(m + a, y, 1.1, 1.1, GOLD, 2, line=False) for a, y in ((-2, 8), (1, 7), (2, 11), (-1, 12), (0, 10))]; lamp(m, 9, 50, 'l')
    shade(m, h - 1, w / 3, 1); return m, h


def FLAMP(v, W, D, H, t, t2, w_):
    w, h = round(W), round(H * .95 + 5); m = w / 2 + 3; begin(w + 6, h + 3); foot = lambda x, r=6, q=BRASS: (b(x - r, h - 3, r * 2 + 1, 3, q[1]), b(x - r, h - 3, r * 2, 1, q[4]))
    if v == 0: tube(m - 1, 8, 3, h - 10, BRASS); face(m - w / 2, 2, w + 1, 8, lambda a, e: (lambda half: None if abs(a - w / 2) > half else tone(BRASS, 4.4 - a / w * 2) if e else HEX('fff6c8'))(w / 2 - e * .8)); foot(m); lamp(m, 1, 84, 'l')
    if v == 1: x = 7; foot(x, 6, STEEL); seam([(x, h - 3), (x + 1, h * .42), (x + w * .16, h * .16), (x + w * .42, 4), (w * .82, 7), (w - 3, h * .22)], STEEL, 3.8, 2); shade_(w - 3, h * .20, 7, 17, 11, CREAM); bulb(w - 3, h * .20 + 12, 2.4, 80)
    if v == 2: [slant_(m + q, h - 2, m + q * .12, h * .40, PINE) for q in (-w * .42, w * .42, 0)]; ball(m, h * .42, 2.6, 2.4, BRASS, .5); shade_(m, 2, w * .5, w * .86, h * .36, CREAM); lamp(m, h * .3, 80, 'l')
    if v == 3: face(4, 2, w - 2, h - 6, lambda a, e: tone(DARK, 2) if a in (0, w - 3) or e % 12 == 0 or e > h - 9 else tone(CREAM, 4.8 - a * .10 + (noise(a * .5, e * .4, 2) - .5) * .5)); feet(w + 6, h, DARK, 3, 2, 4); lamp(m, h * .45, 84, 'l')
    if v == 4: tube(m - 1, 14, 3, h - 16, BLACK, .8); foot(m, 6, BLACK); [seam([(m + q, 13), (m + q * 1.5, 7), (m + q * .7, 1)], STEEL, 2.6) for q in (-5, -2, 2, 5)]; b(m - 5, 12, 11, 2, STEEL[2]); bulb(m, 7, 3, 80); ball(m, h * .5, 2.6, 2.6, COPPER, .6)
    if v == 5: [ (tube(m - 2, y, 4, 9, BAMBOO, .2), b(m - 2, y, 4, 1, BAMBOO[1])) for y in range(round(h * .34), h - 4, 9)]; face(m - w * .42, 2, w * .84, h * .36, lambda a, e: tone(BAMBOO, 1.2) if (a % 3 == 0 or e % 6 == 0) else tone(GOLD, 5)); foot(m, 6, BAMBOO); lamp(m, h * .2, 80, 'l')
    if v == 6: tube(m - 1, h * .3, 3, h * .7 - 2, STEEL, .6); foot(m, 7, STEEL); [([seam([(m - w * .42 + i * w * .84 / 8, 5 + k * 6), (m - w * .42 + i * w * .84 / 8, 10 + k * 6)], GLASS, 3 + (i + k) % 3), put(m - w * .42 + i * w * .84 / 8, 11 + k * 6, GLASS, 5)]) for k in range(3) for i in range(k, 9 - k)]; b(m - w * .44, 3, w * .9, 2, STEEL[4]); lamp(m, h * .22, 86, 'l')
    if v == 7: tube(m - 1, 14, 3, h - 16, BRASS); foot(m, 7); [(seam([(m, 26), (m + q * .7, 24), (m + q, 15)], BRASS, 3.8, 2), candle(m + q, 14)) for q in (-w * .44, -w * .22, w * .22, w * .44)]; candle(m, 12); ball(m, 26, 3, 3, BRASS, .6); lamp(m, 8, 80, 'l')
    shade(m if v != 1 else 7, h - 1, 7, 1); return m, h


def FRIDGE(v, W, D, H, t, t2, w_):
    w, h = round(W), round(H * .93 + D * .18); begin(w + 4, h + 3); q = [SNOW, SNOW, STEEL, ENAMEL(TEAL), STEEL, SNOW, STEEL, SMOKED][v]; q = [q[0], q[1]] + [mix(c_, 'e8ecf0', .35 if v in (2, 4, 6) else 0) for c_ in q[2:]]
    face(2, 1, w, 5, lambda a, e: tone(q, 4.6 - a / w)); doors = {0: [(0, 0, 1, 1)], 1: [(0, 0, 1, .3), (0, .3, 1, .7)], 2: [(0, 0, 1, .3), (0, .3, 1, .7)], 3: [(0, 0, 1, .28), (0, .28, 1, .72)], 4: [(0, 0, .5, 1), (.5, 0, .5, 1)], 5: [(0, 0, .5, .62), (.5, 0, .5, .62), (0, .62, 1, .38)], 6: [(0, 0, 1, 1)], 7: [(0, 0, .5, .62), (.5, 0, .5, .62), (0, .62, 1, .38)]}[v]; H_ = h - 7
    for x, y, dw, dh in doors:
        X, Y, ww, hh = 2 + x * w, 4 + y * H_, dw * w, dh * H_; enamel(X, Y, ww, hh, q); left = x > 0; pull(X + (2 if left else ww - 5), Y + hh * .3, max(4, round(hh * .36)), True, STEEL if v != 3 else BRASS) if dw < 1 or v != 5 else None
        if dw == 1 and v in (5, 7) and y: pull(X + ww * .25, Y + 4, round(ww * .5), False, STEEL)
    if v == 6: face(5, 8, w - 9, h - 16, lambda a, e: tone(SMOKED, 1.4 + e * .02)); [(b(5, y, w - 9, 1, STEEL[5]), stock(6, w - 6, y, ('milk', 'eggs', 'bottle', 'jar'), random.Random(y), 1)) for y in range(21, h - 8, 13)]; glint(8, 24, 8); lamp(w / 2, h / 2, 30, 'c')
    if v == 7: enamel(5, 10, w * .32, 17, BLACK); scene(6, 11, w * .32 - 2, 15, BLUE, DUSK, 2, .7); lamp(10, 18, 20, 'c')
    if v == 1: [b(x, y, 3, 3, c_[4]) for x, y, c_ in ((7, h * .5, RED), (12, h * .58, GOLD), (7, h * .62, GREEN))]; b(12, h * .45, 5, 6, CREAM[5])
    if v == 3: b(6, h * .20, 8, 2, BRASS[5]); b(2, h * .285 + 4, w, 2, STEEL[5])
    if v == 0: [b(6, 10, 4, 5, CREAM[5])]
    if v == 4: enamel(6, h * .30, w * .26, 12, BLACK); b(8, h * .30 + 7, 5, 3, BLUE[4])
    feet(w + 4, h, STEEL, 3, 4, 4); shade(w / 2 + 2, h - 1, w / 2 - 1, 2); return w / 2 + 2, h


def KITCHEN(v, W, D, H, t, t2, w_):
    w = round(W); th = round(D * .5); h = round(H * .8) + th + 6; begin(w + 4, h + 3); front, slab = [(PINE, PINE), (DARK, marble()), (WHITEWOOD, TEAL), (OAK, marble()), (GREYWOOD, OAK), (SNOW, SMOKE), (STEEL, STEEL), (OAK, STRAW)][v]; y0 = 6 + th
    planked(2, y0, w, h - y0 - 2, front, 7, .1) if v in (4,) else timber(2, y0, w, h - y0 - 2, front, .1); n = max(2, round(w / 15)); q = (w - 4) / n
    for i in range(n):
        x = 4 + i * q; timber(x, y0 + 4, q - 1, 5, front, .8, True); ball(x + q / 2, y0 + 6.4, 1.2, 1, BRASS, 1, line=False); timber(x, y0 + 10, q - 1, h - y0 - 15, front, .6, False); face(x + 3, y0 + 13, q - 7, h - y0 - 21, lambda a, e: tone(front, 1.9 + (noise(a * .4, e * .2, i) - .5)))
        pull(x + (q - 5 if i % 2 == 0 else 2), y0 + 11, 3, True)
    top(2, 6, w, th, slab, 14, 3)
    if v == 2: face(4, 7, w - 4, th - 2, lambda a, e: tone(TEAL, 1.6) if a % 6 == 0 or e % 6 == 0 else tone(TEAL if (a // 6 + e // 6) % 2 else CREAM, 4))
    if v in (1, 3): dice = random.Random(v); [seam([(dice.uniform(4, w), dice.uniform(7, 5 + th)) for _ in range(3)], SNOW, 2.8) for _ in range(5)]
    x = w * .36; face(x, 8, 16, th - 4, lambda a, e: tone(STEEL, 4.6) if a in (0, 15) or e in (0,) else tone(STEEL, 1.6 + e * .3)); kit.d.arc((x + 3, 0, x + 12, 11), 180, 360, fill=tone(BRASS, 4), width=2); b(x + 3, 4, 2, 6, BRASS[3])
    dice = random.Random(v + 3); GOODS['jar'](5, 6 + th - 3, dice, t2, 8); loaf(w - 18, 6 + th - 2, dice); v in (3, 7) and (ball(w * .72, 5 + th * .5, 6, 3, CREAM, .8), [ball(w * .72 + a, 3 + th * .5, 2.4, 2.4, c_, .7) for a, c_ in ((-3, RED), (1, GREEN), (4, ORANGE))]); v == 6 and [seam([(w * .7 + i * 4, 1), (w * .7 + i * 4, 8)], STEEL, 5) for i in range(3)]
    shade(w / 2 + 2, h - 1, w / 2 - 1, 2); return w / 2 + 2, h


def DTABLE(v, W, D, H, t, t2, w_):
    w, th = round(W), round(D * .56); h = round(H * .80) + th + 4; begin(w + 4, h + 3); wood_ = [PINE, OAK, STEEL, PINE, STEEL, BIRCH, PINE, CHESTNUT][v]; slab = [PINE, OAK, GLASS, PINE, marble(), BIRCH, PINE, CHESTNUT][v]; m = w / 2 + 2; g = h
    if v == 6: timber(6, 3, w - 8, 6, PINE, .3, True); [slant_(x, 15, x, 7, PINE) for x in (12, w - 9)]
    if v == 0: tube(m - 4, th, 8, h - th - 5, wood_, .2); [slant_(m + q, g - 1, m, g - 9, wood_) for q in (-12, 12)]
    elif v == 5 or v == 6: [slant_(x, g - 1, u, th, wood_) for x, u in ((7, 16), (17, 7), (w - 4, w - 13), (w - 14, w - 4))]
    elif v == 4: [tube(x - 5, th, 10, h - th - 2, STEEL, .9) for x in (w * .28, w * .76)]
    else: [tube(x, th, 5, h - th - 1, wood_) for x in (5, w - 6)]; v in (3, 7) and timber(8, h - 9, w - 8, 3, wood_, .5, True)
    top(2, 3, w, th, slab, 2.0 if v == 0 else 10, 3)
    if v == 2: [glint(x, 1 + th, 9) for x in (10, w * .55)]
    if v == 4: dice = random.Random(4); [seam([(dice.uniform(6, w - 4), dice.uniform(5, th)) for _ in range(3)], SNOW, 2.8) for _ in range(5)]
    if v == 7: [b(x, 4, 1, th - 1, wood_[1]) for x in (w * .33, w * .67)]
    if v in (1, 3, 7): run = w * .44; face(m - run / 2, 3, run, th + 6, lambda a, e: tone(t, 3.6 - a * .02 + (noise(a * .5, e * .4, 1) - .5) * .6 + (.9 if a in (1, round(run) - 2) else 0)) if e < th + 3 else tone(GOLD, 3.6) if a % 3 else None)
    if v in (0, 1, 3, 4, 7): ball(m, 2 + th * .46, 7, 3, CREAM, .8); [ball(m + a, th * .46 + e, 2.6, 2.6, c_, .6) for a, e, c_ in ((-3.4, 0, RED), (3, 0, GREEN), (0, -2, ORANGE))]
    if v == 2: GOODS['vase'](m - 4, th * .7 + 2, random.Random(3))
    if v in (5, 6): GOODS['mug'](m - 10, th * .8, random.Random(1)); loaf(m + 2, th * .8, random.Random(2))
    if w > 40: n = 2 if w < 56 else 3; [(ball(X, 2 + th * .6, 3.8, 2, LINEN, .8), b(X + 5, th * .6 - 1, 1, 4, STEEL[4])) for i in range(n) for X in ((9 + i * 14, w - 6 - i * 14) if n == 2 and i == 0 else (9, w - 7) if i == 0 else ())]
    if v == 6: timber(4, h - 9, w - 4, 6, PINE, .9, True); [tube(x, h - 5, 4, 5, PINE) for x in (10, w - 10)]
    shade(m, g - 1, w / 2 - 3, 2); return m, g


def DCHAIR(v, W, D, H, t, t2, w_):
    w = round(W); s = round(D * .42); h = round(H * .95) + 6; seat = h - round(12 * (.95 if v in (4, 7) else 1)) - s; begin(w + 4, h + 3); q = [PINE, OAK, STEEL, STRAW, OAK, DARK, GOLD, PINE][v]
    if v == 4: [tube(x, seat + s, 4, h - seat - s - 1, q) for x in (4, w - 4)]; top(2, seat, w, s, q, 12, 3); b(8, h - 7, w - 8, 2, q[2])
    elif v == 7: [slant_(m + a, h - 1, m + a * .6, seat + s, q) for m in (w / 2 + 2,) for a in (-5, 5, 0)]; top(2, seat, w, s + 1, q, 2, 3)
    else:
        back = seat + 2
        if v in (1, 6): cushion(3, 1, w - 2, back + 4, t if v == 1 else PLUM, .3, True); v == 6 and seam([(3 + (w - 2) * i / 10, 3 - 2 * math.sin(i / 10 * math.pi)) for i in range(11)], GOLD, 4)
        elif v == 0: [timber(x, 1, 3, back + 4, q, .4, False) for x in (3, w - 2)]; [timber(3, y, w, 4, q, .8, True) for y in (3, 10)]
        elif v == 2: kit.d.arc((3, 1, w, back + 14), 180, 360, fill=tone(q, 3.8), width=2); [seam([(x, 5), (x, back + 3)], q, 3) for x in (w * .35, w * .55, w * .75)]
        elif v == 3: face(2, 1, w, back + 6, lambda a, e: None if math.hypot((a - w / 2) / (w / 2), min(0, e - w / 2) / (w / 2)) > 1 else tone(STRAW, 1.3) if a in (0, 1, w - 1, w - 2) else tone(STRAW, 3.8 if (a + e) % 4 < 2 else 2.4)); [ball(x, seat + 3, 3, 4, STRAW, .3) for x in (4, w)]
        elif v == 5: kit.d.arc((3, 1, w, back + 18), 180, 360, fill=tone(q, 3.6), width=2); [seam([(w / 2 + 2 + a, 4 + abs(a) * .4), (w / 2 + 2 + a * .7, back + 4)], q, 3.4) for a in (-6, -3, 0, 3, 6)]
        [tube(x, seat + s, 3, h - seat - s - 1, q if v not in (1, 6) else (OAK if v == 1 else GOLD)) for x in (3, w - 2)]; cushion(2, seat - 1, w, s + 5, {1: t, 6: PLUM, 3: CREAM}.get(v, t2), .8) if v in (1, 3, 6) else top(2, seat, w, s, q, 6, 3)
    shade(w / 2 + 2, h - 1, w / 2 - 1, 1); return w / 2 + 2, h


def OVEN(v, W, D, H, t, t2, w_):
    w, th = round(W), round(D * .34); h = round(H * .9) + th; dice = random.Random(v); m = w / 2 + 2
    glow = lambda x, y, a_, h_, food=True: (face(x, y, a_, h_, lambda a, e: tone(STEEL, 4) if a in (0, round(a_) - 1) or e in (0, round(h_) - 1) else tone(ORANGE, .6 + e * 4 / h_ + (noise(a * .4, e * .3, v) - .5) * 2)), food and loaf(x + a_ / 2 - 7, y + h_ - 2, dice), lamp(x + a_ / 2, y + h_ / 2, 30 + a_, 'f'))
    if v == 2:                                                            # a dome of brick with a chimney
        begin(w + 4, h + 3); r = w / 2; tube(m + r * .34, 0, 9, h * .4, BRICK, .1); face(2, h * .22, w, h * .78 - 1, lambda a, e: None if e < r and math.hypot((a - r + .5) / r, (r - e) / r) > 1 else (lambda k: tone(BRICK, .7) if e % 6 == 0 or (a + (e // 6) % 2 * 5) % 10 == 0 else tone(BRICK, k))(3.4 - a / w * 1.6 - (1.3 if math.hypot((a - r) / r, max(0, r - e) / r) > .88 else 0) + (noise((a + (e // 6) % 2 * 5) // 10, e // 6, 4) - .5) * 1.6))
        aw, ah = round(w * .5), round(h * .30); ax, ay = round(m - aw / 2), round(h * .50); face(ax - 3, ay - 3, aw + 6, ah + 3, lambda a, e: None if e < aw / 2 + 3 and math.hypot(a - aw / 2 - 2.5, aw / 2 + 3 - e) > aw / 2 + 3 else tone(ROCK_TOP, 3.4) if (e < aw / 2 + 3 and math.hypot(a - aw / 2 - 2.5, aw / 2 + 3 - e) > aw / 2) or a < 3 or a > aw + 2 else tone(ORANGE, .4 + 5 * e / ah + (noise(a * .4, e * .3, 1) - .5) * 1.8)); loaf(m - 7, ay + ah - 2, dice); timber(4, ay + ah, w - 4, 4, ROCK_TOP, .6, True); lamp(m, ay + ah / 2, 84, 'f'); [ball(8 + i * 6, h - 5, 3, 3, PINE, .3) for i in range(int((w - 8) / 6))]; shade(m, h - 1, r - 1, 2); return m, h
    begin(w + 4, h + 7); y = 4
    if v in (3, 5): enamel(2, y, w, h - 1, STEEL if v == 3 else RED); glow(4, y + 3, w - 9, h - 7, v == 5); [b(w - 3, y + 3 + i * 3, 2, 2, (GOLD, LINEN, LINEN)[i][4]) for i in range(2 + (h > 14))]; shade(m, y + h - 1, w / 2 - 1, 1); return m, y + h
    q = [SNOW, SMOKE, 0, 0, STEEL, 0, STEEL, ENAMEL(GREEN)][v]; q = [q[0], q[1]] + [mix(c_, 'e8ecf0', .25) for c_ in q[2:]]; top(2, y, w, th, BLACK if v in (0, 1) else STEEL, 14, 2); rings = 2 if w < 30 else 3; [ball(2 + w * (i + .5) / rings, y + th / 2, w / rings * .3, 2, STEEL if v != 1 else RED, .2) for i in range(rings)]; y1 = y + th + 1; enamel(2, y1, w, h + y - y1 - 2, q)
    [ball(5 + i * (w - 6) / 3, y1 + 4, 1.4, 1.4, BRASS, .8, line=False) for i in range(4)]; pull(5, y1 + 8, w - 7, False, STEEL if v != 7 else BRASS); rest = h + y - y1 - 14
    if v == 6: glow(5, y1 + 11, w - 6, rest * .45); glow(5, y1 + 13 + rest * .48, w - 6, rest * .45, False)
    elif v == 7: glow(5, y1 + 11, w * .5, rest); [enamel(w * .5 + 8, y1 + 11 + i * rest * .52, w * .5 - 9, rest * .46, q) or pull(w * .62 + 6, y1 + 14 + i * rest * .52, 7) for i in range(2)]; tube(w - 8, 0, 6, y + 3, STEEL)
    else: glow(5, y1 + 11, w - 6, rest)
    ball(m - w * .2, y - 1 + 1, 5, 3.6, COPPER, .6, gloss=True); b(m - w * .2 - 8, y - 1, 4, 2, COPPER[2]); feet(w + 4, y + h, STEEL, 3, 3, 4); shade(m, y + h - 1, w / 2 - 1, 2); return m, y + h


def WASH(v, W, D, H, t, t2, w_):
    w, th = round(W), round(D * .36); h = round(H * .88) + th; m = w / 2 + 2; begin(w + 4, h + 7); y = 4
    if v == 5: r = w / 2; tube(4, y + 5, w - 4, h - 6, PINE, .2); [b(4, y + q, w - 4, 2, STEEL[3]) or b(5, y + q, w * .4, 1, STEEL[5]) for q in (11, h - 7)]; face(2, y, w, 12, lambda a, e: None if math.hypot((a - r + .5) / r, (e - 5.5) / 6) > 1 else tone(PINE, 4 - a * .04) if math.hypot((a - r + .5) / (r - 2), (e - 5.5) / 4.6) > 1 else tone(BLUE, 4 + (1 if noise(a * .4, e, v) > .5 else 0))); [ball(m + a, y + e, q, q, LINEN, .9) for a, e, q in ((-7, 4, 3), (-1, 3, 3.6), (6, 5, 2.6))]; drape(m + 3, y + 1, 9, 14, t, 4, .4, t2, 0, v); shade(m, y + h - 1, r - 2, 2); return m, y + h
    def machine(x, ww, q, front, lit=False):
        top(x, y, ww, th, q, 14, 2); enamel(x, y + th + 1, ww, h - th - 4, q); cy = y + th + 1 + (h - th - 4) * .58; [ball(x + 4 + i * 4, y + th + 5, 1.3, 1.3, (STEEL, GOLD, RED)[i], .8, line=False) for i in range(2 if ww < 18 else 3)]; ww > 17 and b(x + ww - 8, y + th + 4, 6, 3, TEAL[4] if lit else BLACK[2])
        if front: r = min(ww * .34, (h - th) * .30); ball(x + ww / 2, cy, r + 1.6, r + 1.6, STEEL, .8); ball(x + ww / 2, cy, r, r, BLUE, .2, line=False, gloss=True); [ball(x + ww / 2 + a, cy + e, 1.8, 1.4, c_, .8, line=False) for a, e, c_ in ((-2, 2, RED), (2, 3, LINEN), (0, 1, GOLD))]
        else: b(x + 3, y + 1, ww - 6, th - 2, q[2]); b(x + 4, y + 2, ww - 8, max(1, th - 4), GLASS[3]); b(x + 4, cy, ww - 8, 1, q[1])
    q = [SNOW, SNOW, STEEL, ENAMEL(TEAL), SMOKED, 0, ENAMEL(ROSE), ENAMEL(GREEN)][v]; q = [q[0], q[1]] + [mix(c_, 'e8ecf0', .25 if v in (2, 4) else 0) for c_ in q[2:]]
    if v == 2: machine(2, w / 2 - 1, q, True, True); machine(3 + w / 2, w / 2 - 1, q, True, True)
    else: machine(2, w, q, v in (1, 4, 7), v in (4, 7))
    v == 4 and lamp(w - 4, y + th + 6, 16, 'c'); v in (0, 3) and drape(4, y + 1, 8, 10, t, 3, .4, t2, 0, v); feet(w + 4, y + h, STEEL, 3, 3, 4); shade(m, y + h - 1, w / 2 - 1, 2); return m, y + h


def SHELF(v, W, D, H, t, t2, w_):
    w, h = round(W), round(H * .95 + D * .15); begin(w + 4, h + 3); m = w / 2 + 2; q = [PINE, OAK, PINE, WHITEWOOD, STEEL, OAK, DARK, BIRCH][v]; dice = random.Random(v * 7 + 1); extra = ('orb', 'vase', 'clock', 'jar', 'crystal', 'mug')
    def row(x0, x1, g, i):
        wide = x1 - x0; share = wide if i % 3 == 0 and wide < 40 else wide * .58; books(x0, g, random.Random(v * 9 + i), max(8, round(share))); share < wide - 12 and GOODS[extra[(i + v) % 6]](x0 + share + 3, g, dice); share < wide - 28 and books(x0 + share + 18, g, random.Random(v * 5 + i), max(6, round(wide - share - 20)))
    if v == 1:
        for i, y in enumerate(range(14, h, 14)): x0, x1 = (2, w * .74) if i % 2 == 0 else (w * .24, w + 2); row(x0 + 3, x1 - 3, y, i + 1); timber(x0, y, x1 - x0, 4, q, 1, True); [b(x, y + 4, 2, 3, STEEL[2]) for x in (x0 + 5, x1 - 7)]
        return m, h
    if v == 2:
        [slant_(x, h - 1, x + (3 if x < m else -3), 1, q, 4) for x in (4, w)]
        for i, y in enumerate(range(16, h - 2, 14)): a = 3 - i; row(5 + max(0, a), w - max(0, a), y, i + 1); timber(2 + max(0, a), y, w - 2 * max(0, a), 4, q, 1, True)
        shade(m, h - 1, w / 2 - 1, 2); return m, h
    if v == 7:
        n, k = max(2, round(w / 14)), max(2, round(h / 15)); timber(2, 1, w, h - 2, q, .4)
        for i in range(n):
            for j in range(k): x, y, a_, h_ = 4 + i * (w - 3) / n, 3 + j * (h - 5) / k, (w - 3) / n - 2, (h - 5) / k - 2; c_ = MANY[(i * 3 + j * 5) % 8]; face(x, y, a_, h_, lambda a, e: tone(q, .9 + e * .05)) if (i + j) % 3 else timber(x, y, a_, h_, c_, .4); (books(x + 1, y + h_, random.Random(i * 7 + j), max(6, round(a_ - 3))) if (i + j) % 3 == 1 else GOODS[extra[(i + j) % 6]](x + 1, y + h_, dice)) if (i + j) % 3 else ball(x + a_ / 2, y + h_ / 2, 1.3, 1.3, BRASS, .9, line=False)
        shade(m, h - 1, w / 2 - 1, 2); return m, h
    bays = 3 if v == 6 else 3 if v == 3 else 1; timber(2, 2, w, h - 3, q, .1) if v != 4 else [timber(x, 1, 3, h - 2, q, .4, False) for x in (2, w - 1)]; low = 13 if v in (3, 6) else 4; rows = max(3, round((h - low) / 15)); step = (h - low - 6) / rows
    v != 4 and face(4, 5, w - 4, h - low - 3, lambda a, e: tone(q, .8 + e * .008 - (.5 if a < 2 else 0)))
    for j in range(rows):
        g = round(6 + step * (j + 1)); [row(6 + i * (w - 4) / bays, 1 + (i + 1) * (w - 4) / bays, g, j * 3 + i) for i in range(bays)]; timber(3, g, w - 2, 4, PINE if v == 4 else q, 1, True)
    [timber(2 + i * (w - 3) / bays, 3, 4, h - 5, q, .5, False) for i in range(1, bays)]; v in (3, 6) and [(timber(4 + i * (w - 4) / (bays * 2), h - low, (w - 4) / (bays * 2) - 1, low - 3, q, .6), ball(4 + (i + .5) * (w - 4) / (bays * 2), h - low / 2 - 1, 1.2, 1.2, BRASS, 1, line=False)) for i in range(bays * 2)]
    v != 4 and timber(0, 0, w + 4, 5, q, 1.1, True); v == 6 and ([timber(x, 6, 3, h - 8, PINE, .8, False) for x in (w * .70, w * .70 + 10)], [timber(w * .70 + 1, y, 11, 2, PINE, 1.3, True) for y in range(13, h - 5, 8)]); shade(m, h - 1, w / 2 - 1, 2); return m, h


def XMAS(v, W, D, H, t, t2, w_):
    w, h = round(W), round(H * .95 + D * .2); begin(w + 6, h + 4); m = w / 2 + 3; k = w / 36; q = [GREEN, GREEN, GREEN, SNOW, GREEN, GOLD, ROSE, GREEN][v]; pot = h - max(6, round(8 * k)); tube(m - 3 * k, pot - 3, 6 * k, h - pot + 1, OAK); tiers = max(4, round(h / 11)); y1 = pot - 4; y0 = 9 * k
    for i in range(tiers): y = y1 - (y1 - y0) * i / (tiers - 1); r = (w / 2 - 1) * (1 - i / tiers) ** .82; leaves(m, y, r, max(4, (y1 - y0) / tiers * .9), round(26 + r * 7), q, v * 5 + i, None, 2.8)
    dice = random.Random(v); spots = [(m + dice.uniform(-1, 1) * (w / 2 - 4) * (1 - u) ** .82, y1 + 2 - (y1 - y0) * u) for u in (((i + .5) / (12 + w // 3)) ** 1.1 for i in range(12 + w // 3))]
    if v == 2: [ball(m + dice.uniform(-1, 1) * (w / 2 - 3) * (1 - u) ** .82, y1 - (y1 - y0) * u, 3.4, 1.7, SNOW, .9, line=False) for u in (i / 30 for i in range(30))]
    if v == 7: [ball(X, Y, 2.6, 2.6, MANY[(i * 3) % 8], .8, gloss=True, line=False) for i, (X, Y) in enumerate(spots)]
    elif v == 4: [ball(X, Y, 2.1, 2.1, MANY[min(7, int((y1 - Y) / (y1 - y0) * 8))], .9, gloss=True, line=False) for X, Y in spots]
    elif v: [ball(X, Y, 2, 2, ({3: (BLUE, STEEL), 5: (RED, LINEN), 6: (LINEN, GOLD)}.get(v, (RED, GOLD, BLUE, VIOLET)))[i % (2 if v in (3, 5, 6) else 4)], .8, gloss=True, line=False) for i, (X, Y) in enumerate(spots)]
    else: [ball(X, Y, 1.6, 1.6, (RED, GOLD)[i % 2], .9, line=False) for i, (X, Y) in enumerate(spots[::2])]
    v in (1, 3, 5, 6, 7) and [seam([(m - r, y - 1), (m, y + 3), (m + r, y - 2)], GOLD if v != 5 else RED, 4) for u in ((.18, .42, .66) if v != 7 else (.1, .27, .44, .61, .78)) for y, r in ((y1 - (y1 - y0) * u, (w / 2 - 4) * (1 - u) ** .82),)]
    s = 5 * max(.8, k); kit.d.polygon([(m + math.cos(math.radians(a * 36 - 90)) * (s if a % 2 == 0 else s * .45), s + math.sin(math.radians(a * 36 - 90)) * (s if a % 2 == 0 else s * .45)) for a in range(10)], fill=tone(GOLD, 4)); put(m, s - 1, GOLD, 5); lamp(m, s, 26, 'l'); [gift(X, h, random.Random(i + v)) for i, X in enumerate(([4, w - 8] if v else [w - 6]) + ([14, w - 20, w / 2 + 8] if v == 7 else []))]; lamp(m, h * .55, 40 + w / 2, 'l'); shade(m, h - 1, w * .4, 2); return m, h


def VASE(v, W, D, H, t, t2, w_):
    w, h = round(W), round(H * .95) + 4; begin(w + 10, h + 3); m = w / 2 + 5; r = w / 2; q = [GLASS, SNOW, GLASS, COPPER, GOLD, SNOW, TEAL, ROSE][v]; body = round(h * .46) if v != 6 else 11; g = h - 1 if v != 6 else h - 4; neck = g - body; dice = random.Random(v); blooms = [ROSE, RED, VIOLET, ORANGE, LINEN, BLUE, GOLD, ROSE][v]
    heads = [(m + math.sin(a) * r * 1.3, max(3, neck - 3 - (neck - 4) * math.cos(a) * .92)) for a in (-.95, -.45, 0, .5, 1.0)][: 5 if w > 9 else 3]; [seam([(m, neck + 2), (x, y)], GREEN, 2.4) for x, y in heads]; leaves(m, neck - 3, r * 1.1, 3.4, 18, seed=v, size=2.2)
    if v == 6: [seam([(m + q_ * r, g - 6), (m, 0)], STRAW, 3) for q_ in (-1, 1)]
    [([ball(x + a, y + e, 1.9, 1.9, blooms, .6, line=False) for a, e in ((-2, 0), (2, 0), (0, -2), (0, 2))], ball(x, y, 1.4, 1.4, GOLD if blooms is not GOLD else ORANGE, .9, line=False)) for x, y in heads]
    if v in (0, 2): tube(m - r * .8, neck, r * 1.6, body, q, .3, flare=(lambda k: 1 - .3 * math.sin(math.pi * k)) if v == 0 else (lambda k: 1.15 - .45 * k)); v == 2 and [seam([(m - r * .6 + i * 3, neck + 2), (m - r * .3 + i * 2, g - 2)], GLASS, 5) for i in range(3)]
    else: ball(m, g - body * .45, r, body * .46, q, .4, gloss=True); b(m - r * .55, neck, r * 1.1, 3, q[2]); b(m - r * .55, neck, r * 1.1 - 1, 2, q[4])
    if v == 5: [seam([(m - r + 2 + i, g - body * .45 + math.sin(i) * 1.6), (m - r + 3 + i, g - body * .45 + math.sin(i + 1) * 1.6)], BLUE, 2.4) for i in range(int(w - 3))]; b(m - r + 1, g - body * .72, w - 2, 1, BLUE[3])
    if v == 7: [b(m - r * .9 + abs(i - 3) * .3, g - body * .8 + i * body * .11, w * .9 - abs(i - 3) * .6, 2, MANY[i][4]) for i in range(7)]
    if v in (3, 1): [put(m - r + 3 + i * 2, g - body * .45 + i % 2, GOLD if v == 1 else DARK, 4 if v == 1 else 2) for i in range(int(w / 2) - 2)]
    v != 6 and shade(m, g, r * .8, 1); return m, h


def pot_(m, g, w, h, t): tube(m - w / 2, g - h, w, h, t, .3, flare=lambda q: 1.1 - .32 * q); b(m - w / 2 - 1.6, g - h - 2, w + 3, 4, t[1]); b(m - w / 2 - 1.6, g - h - 2, w + 2, 3, t[4])
def frond(m, y, a, L, fall=.34, wide=2.2, ramp=GREEN, up=0.0):
    for i in range(L + 1): s = i / L; X, Y = m + math.sin(a) * L * s, y - L * s * math.cos(a * .8) + L * fall * s * s * abs(math.sin(a)); k = wide * math.sin(math.pi * min(1, s * .9 + .1)); [put(X + j, Y, ramp, 1.6 + 2.4 * s - a * .4 + (.8 if j < 0 else -.4) + up) for j in range(-round(k), round(k) + 1)]


def PLANT(v, W, D, H, t, t2, w_):
    w, h = round(W), round(H * .95) + 5; begin(w + 6, h + 3); m = w / 2 + 3; g = h
    if v == 0: pot_(m, g, 7, 5, t); [frond(m, g - 7, a, 4, .1, 1.4, TEAL, .8) for a in (-1.2, -.6, 0, .6, 1.2)]
    if v == 1:
        pot_(m, g, w * .42, 13, LINEN); dice = random.Random(2)
        for i, (a, L) in enumerate(((-1.25, .52), (1.2, .5), (-.8, .74), (.85, .72), (-.35, .92), (.4, .95), (0, .66))):
            X, Y = m + math.sin(a) * w * .40, g - 14 - (h - 24) * L * math.cos(a * .7); seam([(m, g - 14), ((m + X) / 2, (g - 14 + Y) / 2 - 3), (X, Y)], GREEN, 2); r = 6.4; face(X - 8, Y - 6, 17, 13, lambda p, e: (lambda u, z: None if u * u + z * z > 1 or (abs(math.sin(math.atan2(z, u) * 4)) > .92 and u * u + z * z > .34) else tone(GREEN, .8) if u * u + z * z > .86 else tone(GREEN, 3.6 - u * .9 - z * .9 + (1 if abs(z) < .1 else 0)))((p - 8) / 7.6, (e - 6) / 5.6))
    if v == 2: pot_(m, g, w * .42, 9, t); [frond(m, g - 10, a, round(w * .52), .62, 2.0) for a in (-1.5, 1.5, -1.1, 1.1, -.75, .75, -.4, .4, 0, -1.8, 1.8)]
    if v == 3: pot_(m, g, 10, 8, COPPER); tube(m - 4, 4, 8, g - 13, GREEN, .5); [seam([(m + q, 6), (m + q, g - 11)], GREEN, 1.4) for q in (-2, 1)]; [(tube(m + q * 5 - 2 + (q > 0), y, 4, 7, GREEN, .5), b(m + min(q * 6, q * 2), y + 5, 4, 3, GREEN[2])) for q, y in ((-1, 11), (1, 15))]; [ball(m + a, 3.5, 2, 1.7, ROSE, .9, line=False) for a in (-1, 1)]; [put(m + (i * 5) % 7 - 3, 7 + i * 3, CREAM, 5) for i in range(int((g - 20) / 3))]
    if v == 4: pot_(m, g, w * .5, 11, t); [([(tube(m + q - 1, y, 3, 9, GREEN, .9), b(m + q - 1, y, 3, 1, GREEN[1])) for y in range(top_, g - 13, 9)], leaves(m + q, top_ + 2, 6.4, 6, 26, GREEN, int(q) + 9, None, 3), leaves(m + q * 1.3, top_ + 16, 5, 4, 14, GREEN, int(q) + 3, None, 3)) for q, top_ in ((-6, 12), (0, 5), (6, 15))]
    if v == 5: pot_(m, g, w * .46, 9, LINEN); [frond(m, g - 10, a, round(h * .52), .36, 2.6) for a in (-1.2, 1.2, -.7, .7, -.25, .25)]; [(seam([(m, g - 12), (m + q, y + 3)], GREEN, 3.6), ball(m + q, y, 2.3, 3.2, LINEN, .9), b(m + q, y - 1, 1, 3, GOLD[4])) for q, y in ((-5, 7), (1, 3), (6, 9))]
    if v == 6: timber(m - w * .42, g - 6, w * .84, 5, TEAL, .4, True); b(m - w * .4, g - 7, w * .8, 2, OAK[1]); seam([(m - 2, g - 7), (m + 3, g - 11), (m - 1, g - 15)], OAK, 2.4, 3); [leaves(m + a, y, r, 3.4, 40, GREEN, int(a) + 6, None, 2.2) for a, y, r in ((-5, g - 15, 6), (4, g - 19, 5.4), (-1, g - 20 + 1, 5))]
    if v == 7:
        y = round(h * .34); [seam([(m + q * 7, y), (m, 0)], STRAW, 3) for q in (-1, 1)]; pot_(m, y + 9, 13, 8, t); dice = random.Random(4)
        for i in range(9): X = m - w * .42 + i * w * .84 / 8; low = dice.uniform(.62, 1) * (h - 2); mid = m + (X - m) * .5; seam([(mid, y + 1), (X, y + 5), (X + 1, low)], GREEN, 2.4); [ball(X + (1 if k % 2 else -1), y + 5 + k * 4, 2, 1.6, GREEN, .7 + (k % 3) * .3, line=False) for k in range(int((low - y - 4) / 4))]
        leaves(m, y - 1, 8, 4, 40, GREEN, 5, None, 2.6); return m, h
    shade(m, g - 1, w * .28, 1); return m, h


def WARD(v, W, D, H, t, t2, w_):
    w, h = round(W), round(H * .95 + D * .12); m = w / 2 + 2; begin(w + 4, h + 3); q = [PINE, WHITEWOOD, OAK, CHESTNUT, DARK, DARK, WHITEWOOD, OAK][v]
    clothes = lambda x, y, ww, hh, s: ([b(x, y, ww, 2, BRASS[4])], [drape(x + 1 + i * 6, y + 2, 7, hh * (.72 + .28 * ((i * 7 + s) % 5) / 4), MANY[(i + s) % 8], 2.4, .3, None, 0, i) for i in range(int((ww - 2) / 6))])
    if v in (0, 3, 6):
        begin(w, h); wardrobe(w, h, q, {0: OAK, 3: CHESTNUT, 6: TEAL}[v]); own = kit.im; begin(w + 4, h + 8); kit.im.alpha_composite(own, (2, 5)); h += 5
        if v == 3: kit.d.polygon([(6, 7), (m, 0), (w - 2, 7)], fill=tone(q, .4)); kit.d.polygon([(9, 6), (m, 1), (w - 5, 6)], fill=tone(q, 3.4)); ball(m, 4, 2.2, 2.2, GOLD, .8)
        if v == 6: [([ball(x + a, y + e, 1.5, 1.5, ROSE, .8, line=False) for a, e in ((-1.6, 0), (1.6, 0), (0, -1.6), (0, 1.6))], put(x, y, GOLD, 5)) for x, y in ((w * .28, h * .34), (w * .78, h * .44), (w * .30, h * .56))]
        return m, h - 1
    if v == 5:
        timber(2, 2, w, h - 4, q, .2); rows = 4; step = (h - 8) / rows
        for j in range(rows): n = 2 if j % 2 == 0 else 3; [(timber(4 + i * (w - 4) / n, 6 + j * step, (w - 4) / n - 1, step - 1, REDWOOD, .4), pull(4 + (i + .5) * (w - 4) / n - 3, 5 + (j + .5) * step, 6, False, STEEL)) for i in range(n)]
        timber(0, 0, w + 4, 5, q, 1.2, True); [b(x, y, 4, 4, STEEL[2]) for x in (2, w - 2) for y in (4, h - 7)]
    elif v == 2: [timber(x, 1, 4, h - 3, q, .5, False) for x in (2, w - 2)]; timber(2, 1, w, 4, q, 1, True); face(6, 5, w - 8, h - 10, lambda a, e: tone(q, .7 + e * .01)); clothes(6, 8, w - 8, h * .54, 1); timber(4, h - 15, w - 4, 4, q, 1, True); [ball(9 + i * 9, h - 6, 3.6, 2.6, (DARK, RED, OAK)[i % 3], .4) for i in range(int((w - 8) / 9))]; timber(4, h - 4, w - 4, 3, q, .8, True); [cushion(8 + i * 13, h - 22, 11, 7, MANY[i + 2], .4) for i in range(int((w - 10) / 13))]
    elif v == 4:
        timber(2, 3, w, h - 5, q, .1); n = 3; ww = (w - 4) / n
        for i in range(n): x = 4 + i * ww; face(x, 7, ww - 2, h - 13, lambda a, e: tone(PINE, 1.1 + e * .012)); (clothes(x + 1, 11, ww - 4, h * .5, i * 3), timber(x, h - 19, ww - 2, 3, PINE, 1, True), [ball(x + 5 + k * 9, h - 9, 3.6, 2.8, (DARK, RED)[k % 2], .4) for k in range(int((ww - 6) / 9))]) if i != 1 else [(timber(x, y, ww - 2, 3, PINE, 1, True), stock(x + 2, x + ww - 4, y, ('cloths', 'basket', 'cloths', 'gift'), random.Random(y), 1)) for y in range(20, h - 8, 13)]; lamp(x + ww / 2, 9, 34, 'l')
        [timber(2 + i * ww, 4, 4, h - 7, q, .6, False) for i in range(n + 1)]; timber(0, 0, w + 4, 6, q, 1.2, True)
    else:
        n = 2 if v == 7 else 3; timber(2, 3, w, h - 5, q, .1); ww = (w - 4) / n
        for i in range(n): x = 4 + i * ww; timber(x, 7, ww - 1, h - 13, q, .7 - i * .1, False); (face(x + 3, 10, ww - 7, h - 19, lambda a, e: tone(STEEL, 4) if a in (0, round(ww) - 8) or e in (0, h - 20) else tone(GLASS, 3.2 + (1.5 if (a + e) % 26 < 5 else .7 if (a + e) % 26 in (7, 8) else 0) - e * .008))) if v == 7 else face(x + 3, 10, ww - 7, h - 19, lambda a, e: tone(q, 2.2 + (noise(a * .3, e * .1, i) - .5)) if e % 12 else tone(q, 4)); pull(x + (ww - 5 if i == 0 else 2), h * .46, 9, True, STEEL if v == 1 else BRASS)
        timber(0, 0, w + 4, 5, q, 1.2, True)
    feet(w + 4, h, q, 3, 5, 3); shade(m, h - 1, w / 2 - 1, 2); return m, h


def STAT(v, W, D, H, t, t2, w_):
    w, h = round(W), round(H * .95 + D * .15); begin(w + 6, h + 3); m = w / 2 + 3; g = h; s = ROCK_TOP; plinth = lambda ph, pw=None: (timber(m - (pw or w) / 2 + 2, g - ph + 3, (pw or w) - 4, ph - 4, s, -.3), timber(m - (pw or w) / 2, g - ph, pw or w, 4, s, .9, True), timber(m - (pw or w) / 2, g - 4, pw or w, 3, s, .4, True))
    if v == 0: tube(m - 4, g - 9, 8, 8, BLUE, .3); ball(m, g - 11, 3.6, 3.2, SKINS, 1.4, line=False); kit.d.polygon([(m, 0), (m - 4.6, g - 12), (m + 4.6, g - 12)], fill=tone(RED, .6)); kit.d.polygon([(m, 1), (m - 3.6, g - 13), (m + 2.6, g - 13)], fill=tone(RED, 3.8)); kit.d.polygon([(m - 3.4, g - 10), (m + 3.4, g - 10), (m, g - 4)], fill=tone(LINEN, 4.4)); [put(m + q, g - 12, BLACK, 1) for q in (-1, 2)]; [ball(m + q, g - 1.6, 2, 1.6, DARK, .4) for q in (-2, 2)]
    if v == 1: plinth(9); ball(m + 3, g - 15, w * .30, 7, s, .2); tube(m - 7, g - 18, 5, 10, s, .4); tube(m - 1, g - 18, 5, 10, s, .2); [ball(m - 4 + math.cos(a) * 6, g - 23 + math.sin(a) * 6, 3, 3, s, -.5) for a in (i * .7 for i in range(9))]; ball(m - 5, g - 23, 5.4, 5.4, s, .7); [put(m - 7 + q, g - 24, s, .3) for q in (0, 4)]; b(m - 6, g - 21, 3, 2, s[1]); seam([(m + w * .32, g - 15), (m + w * .42, g - 22), (m + w * .36, g - 26)], s, 2.6, 2); ball(m + w * .36, g - 27, 2, 2, s, .4)
    if v == 2: plinth(8); ball(m, g - 11, w * .42, 4.6, GOLD, .1); ball(m, g - 18, 6.4, 7.4, GOLD, .3); seam([(m - 5, g - 22), (m + 2, g - 14)], ORANGE, 2.6, 2); ball(m, g - 28, 4.4, 4.8, GOLD, .6); ball(m, g - 33, 2, 1.6, GOLD, .2); ball(m, g - 31, 4, 2.2, GOLD, -.4, line=False); [b(m + q, g - 28, 2, 1, GOLD[1]) for q in (-3, 1)]; b(m - 2, g - 13, 5, 2, GOLD[5]); kit.d.arc((m - 9, g - 37, m + 9, g - 19), 180, 360, fill=tone(GOLD, 4.4), width=1); lamp(m, g - 26, 26, 'l')
    if v == 3: ball(m, g - 5, w * .46, 5, s, .2); seam([(m - 2, g - 14), (m + 6, g - 9), (m + 11, g - 14)], TEAL, 2.6, 5); kit.d.polygon([(m + 11, g - 13), (m + 9, g - 21), (m + 12, g - 18), (m + 16, g - 20)], fill=tone(TEAL, 4)); tube(m - 6, g - 23, 7, 11, s, .5); ball(m - 3, g - 27, 4, 4.4, s, .7); seam([(m - 7, g - 28), (m - 8, g - 20), (m - 6, g - 14)], ROSE, 2.6, 4); seam([(m - 6, g - 31), (m - 1, g - 31), (m + 1, g - 28)], ROSE, 3.4, 2); seam([(m, g - 21), (m + 5, g - 25)], s, 3.8, 2); ball(m + 6, g - 26, 2, 2, LINEN, 1, gloss=True); b(m - 6, g - 20, 6, 2, TEAL[4])
    if v == 4: plinth(6, 18); [tube(m + q - 2, g - 20, 5, 15, STEEL, .3) for q in (-3, 3)]; tube(m - 7, g - 34, 14, 15, STEEL, .5, flare=lambda q: 1 - .22 * q); [ball(m + q, g - 33, 3.4, 3.2, STEEL, .8) for q in (-7, 7)]; ball(m, g - 40, 4.6, 5.4, STEEL, .6); b(m - 3, g - 41, 7, 2, BLACK[0]); b(m, g - 45, 1, 4, STEEL[5]); seam([(m, g - 45), (m - 4, g - 49), (m - 6, g - 44)], RED, 3.4, 3); b(m - 1, g - 33, 2, 12, GOLD[4]); [tube(m + q - 1, g - 31, 3, 11, STEEL, .2) for q in (-9, 9)]; b(m + 8, g - 38, 3, 32, STEEL[4]); b(m + 8, g - 38, 1, 32, STEEL[5]); b(m + 5, g - 20, 9, 2, GOLD[3])
    if v == 5: plinth(10, 24); [kit.d.polygon([(m + q * 2, g - 36), (m + q * w * .46, g - 48), (m + q * w * .48, g - 30), (m + q * w * .30, g - 20), (m + q * 3, g - 24)], fill=tone(s, k)) for q, k in ((-1, 4), (1, 2.8))]; [seam([(m + q * 3, g - 27 - i * 3), (m + q * w * (.30 + i * .04), g - 22 - i * 6)], s, 1.6) for q in (-1, 1) for i in range(4)]; tube(m - 6, g - 34, 12, 25, s, .4, flare=lambda q: .62 + .5 * q); [seam([(m + a, g - 28), (m + a * 1.6, g - 11)], s, 1.6) for a in (-3, 0, 3)]; ball(m, g - 38, 4.2, 4.8, s, .8); ball(m, g - 41, 4.4, 2.6, s, .1, line=False); kit.d.ellipse((m - 5, g - 49, m + 5, g - 46), outline=tone(GOLD, 4.6)); [seam([(m + q * 6, g - 30), (m + q, g - 26)], s, 4, 2) for q in (-1, 1)]; lamp(m, g - 46, 26, 'l')
    if v == 6: ball(m, g - 5, 5, 5, LINEN, .5); ball(m, g - 11, 4.6, 4, LINEN, .8); [kit.d.polygon([(m + q * 4.4, g - 13), (m + q * 4, g - 17), (m + q * 1, g - 14)], fill=tone(RED if q > 0 else LINEN, 3.4)) for q in (-1, 1)]; [b(m + q, g - 12, 2, 1, BLACK[0]) for q in (-3, 1)]; b(m - 1, g - 10, 2, 1, ROSE[3]); b(m - 4, g - 8, 8, 2, RED[3]); ball(m, g - 6.4, 1.6, 1.6, GOLD, 1); tube(m + 3, g - 17, 3, 7, LINEN, .8); ball(m - 1, g - 3, 2.4, 2, GOLD, .8)
    if v == 7: plinth(9, 22); kit.d.polygon([(m - 8, g - 9), (m - 2, g - 26), (m - 9, g - 38), (m + 2, h * .02), (m + 9, g - 32), (m + 2, g - 22), (m + 8, g - 9)], fill=tone(COPPER, .5)); kit.d.polygon([(m - 6, g - 10), (m, g - 26), (m - 7, g - 37), (m + 2, h * .02 + 3), (m + 3, g - 30), (m, g - 22), (m + 3, g - 10)], fill=tone(COPPER, 3.8)); ball(m + 1, g - 31, 3, 3.4, BLACK, .4); [seam([(m - 5 + i, g - 12 - i), (m + i * .5, g - 25)], COPPER, 5) for i in range(2)]
    shade(m, g - 1, w * .4, 1); return m, g


def FEST(v, W, D, H, t, t2, w_):
    w, h = round(W), round(H * .95) + 4; begin(w + 6, h + 4); m = w / 2 + 3; sag = h * .42; f = lambda q: (3 + w * q, 3 + sag * 4 * q * (1 - q) * .7); n = round(w / 8)
    if v == 3: [seam([(x, 0), (x, 5)], STEEL, 3) for x in (8, w - 2)]; enamel(3, 5, w, h - 6, BLACK); [([kit.d.arc((X - 5, Y - 5, X, Y + 1), 150, 370, fill=tone(ROSE, 5), width=1), kit.d.arc((X, Y - 5, X + 5, Y + 1), 170, 390, fill=tone(ROSE, 5), width=1), seam([(X - 5, Y - 1), (X, Y + 6), (X + 5, Y - 1)], ROSE, 5)]) for X, Y in ((12, h * .5),)]; [seam(p, TEAL, 5) for p in ([(22, h * .34), (22, h * .7)], [(27, h * .34), (27, h * .7)], [(22, h * .52), (27, h * .52)], [(31, h * .34), (31, h * .7)])]; b(5, h - 5, w - 4, 1, GOLD[4]); lamp(m, h / 2, 56, 'c'); return m, h
    if v == 4: timber(3, 1, w, 4, STEEL, .4, True); [b(5 + i * 4, 5, 3, 2, MANY[i * 2 % 8][5]) for i in range(int((w - 3) / 4))]; [lamp(6 + i * 14, 8, 24, 'l') for i in range(int(w / 14))]; return m, h
    if v == 7: tube(m - 7, h * .30, 14, h * .66, GLASS, -.6); b(m - 6, h * .26, 12, 4, OAK[3]); b(m - 6, h * .26, 11, 1, OAK[5]); dice = random.Random(5); [(ball(X, Y, 1.4, 1.4, GOLD, 2, line=False), lamp(X, Y, 14, 'l')) for X, Y in [(m + dice.uniform(-w * .46, w * .46), dice.uniform(3, h * .9)) for _ in range(16)]]; lamp(m, h * .6, 40, 'l'); return m, h
    rows = 2 if v == 0 else 1
    for k in range(rows): seam([(f(i / 24)[0], f(i / 24)[1] + k * 7) for i in range(25)], OAK if v != 5 else GREEN, 1.8)
    for k in range(rows):
        for i in range(n):
            X, Y = f((i + .5) / n); Y += k * 7; c_ = MANY[(i * 3 + k) % 8]
            if v == 0: b(X, Y, 1, 2, OAK[3]); ball(X, Y + 3, 1.7, 2, GOLD, 1.7, line=False); lamp(X, Y + 3, 16, 'l')
            if v == 5: b(X - 1, Y, 2, 2, GREEN[2]); ball(X, Y + 4, 2, 3, c_, 1, gloss=True, line=False); lamp(X, Y + 4, 16, 'l')
            if v == 2: kit.d.polygon([(X + math.cos(math.radians(a * 36 - 90)) * (5 if a % 2 == 0 else 2.2), Y + 6 + math.sin(math.radians(a * 36 - 90)) * (5 if a % 2 == 0 else 2.2)) for a in range(10)], fill=tone(GOLD, 4.4)); put(X, Y + 5, GOLD, 5); lamp(X, Y + 6, 20, 'l')
            if v in (1, 6) and i % 2 == 0: r = 6 if v == 1 else (5, 7, 6)[i // 2 % 3]; b(X, Y, 1, 3 + i % 4, OAK[3]); y = Y + 3 + i % 4; ball(X, y + r, r, r * (.9 if v == 1 else 1), (RED, GOLD, ORANGE)[i // 2 % 3] if v == 1 else (CREAM, ROSE, TEAL, GOLD)[i // 2 % 4], .9); [b(X - r + 2, y + r + q, r * 2 - 3, 1, ((RED, GOLD, ORANGE)[i // 2 % 3] if v == 1 else (CREAM, ROSE, TEAL, GOLD)[i // 2 % 4])[2]) for q in (-2, 2)]; b(X - 2, y - 1, 5, 2, BRASS[3]); v == 1 and b(X, y + r * 2 - 1, 1, 4, GOLD[4]); lamp(X, y + r, 30, 'l')
    return m, h


def FLOOR(v):
    fn = [lambda a, e: boards(PINE, a, e), lambda a, e: boards(DARK, a, e), lambda a, e: tone(marble(), 1.8 if a in (0,) or e in (0,) else 4.2 - (1.2 if abs(math.sin(a * .26 + noise(a * .1, e * .1, 3) * 5 + e * .16)) < .10 else 0) + (noise(a * .3, e * .3, 2) - .5) * .6), lambda a, e: tone(ROCK, .8 if (a + (e // 12) * 12) % 24 == 0 or e % 12 == 0 else 3 + (noise((a + (e // 12) * 12) % 24 * .3, e * .3, 4) - .5) * 1.6 + (.8 if e % 12 == 1 else 0)),
          lambda a, e: tone(BAMBOO, .9 if e % 4 == 3 or (a + e // 4 * 9) % 24 == 0 else 3.4 + (e // 4 % 3 - 1) * .4 + (.6 if e % 4 == 0 else 0)), lambda a, e: tone(LINEN, 2) if a % 4 == 3 or e % 4 == 3 else tone((TEAL, BLUE, CREAM, GOLD)[(a // 4 * 5 + e // 4 * 3 + (a // 4) * (e // 4)) % 4], 3.8), lambda a, e: tone(CREAM, 3.0 + (.7 if (a + e) % 2 else 0) + (noise(a * .9, e * .9, 5) - .5) * 1.1), hexes][v]
    begin(24, 24); face(0, 0, 24, 24, fn)
def boards(w_, a, e): i, u = e // 6, (a + (e // 6) * 7) % 24; return tone(w_, .7 if e % 6 == 5 or u == 0 else 2.7 + (.7 if e % 6 == 0 else 0) + (i % 3 - 1) * .35 + math.sin(u * math.pi / 12 + i) * .3 + (noise(u * .22, i * 5 + e * .8, 3) - .5) * 1.5 - (1.2 if u in (2, 22) and e % 6 == 2 else 0))
def hexes(a, e):
    d = sorted((math.hypot(a + .5 - x, e + .5 - y), (x // 6 + y // 12 * 5) % 3) for y in range(-12, 37, 12) for x in range(-12 + y // 12 % 2 * 6, 37, 12)); return tone(TEAL, 1.2) if d[1][0] - d[0][0] < 1.5 else tone(CREAM, 3.7 + (d[0][1] - 1) * .5 + (noise(a * .4, e * .4, 2) - .5) * .8)
PAPERS = (CREAM, BLUE, ['3c4c38', '5c7054', '849c78', 'a8c09c', 'ccdcc0', 'ecf4e4'], ROSE, GOLD, ['4c4070', '7464a0', '9c8cc4', 'c0b4dc', 'dcd4f0', 'f4f0fc'], SMOKE, GREEN)


def make_furniture(v):
    t, w_, t2 = TONES[v], WOODS[v], TONES[(v + 3) % 7]; done = lambda kind, x, y, tile=False: keep(f'furn_{kind}_{v + 1:02d}', x, y, tile); FLOOR(v); done('FLOOR', 12, 12, True); p = PAPERS[v]
    begin(24, 24); face(0, 0, 24, 24, lambda a, e: (lambda u, z: tone(p, 3.2 + (.5 if a % 12 < 6 else 0) + (.9 if math.hypot(u, z) < 2 else -.8 if abs(u) + abs(z) < 5 and (abs(u) == abs(z) or u == 0) else 0)))((a + 6 * (e // 12)) % 12 - 6, e % 12 - 6)); done('WALL', 12, 12, True)
    for kind, make in KINDS.items():
        if v < (4 if kind in ('SOFA', 'TV') else 8): done(kind, *make(v, *size_of(kind, v), t, t2 if t2 is not t else GOLD, w_))


KINDS = dict(BED=BED, SOFA=SOFA, WIN=WIN, TV=TV, TVTABLE=TVTABLE, CLAMP=CLAMP, DLAMP=DLAMP, FLAMP=FLAMP, FRIDGE=FRIDGE, KITCHEN=KITCHEN, DTABLE=DTABLE, DCHAIR=DCHAIR, OVEN=OVEN, WASH=WASH, SHELF=SHELF, XMAS=XMAS, VASE=VASE, PLANT=PLANT, WARD=WARD, STAT=STAT, FEST=FEST)
ROCK_TOP = ['4c4850', '706a70', '989294', 'bcb6b2', 'dcd6cc', 'f6f2e6']
