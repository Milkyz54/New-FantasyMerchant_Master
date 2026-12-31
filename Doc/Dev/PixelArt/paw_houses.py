"""The houses of Pawprint Harbor, built from the same oak, plaster, shingles and fieldstone as the main town (tudor.py), by cats: roofs
have ears, upstairs windows are eyes that blink, chimneys are tails, and there is a flap in every door.

    python3 paw_houses.py [out.png [name ...]]     a look at them
"""
import math, random, sys
from PIL import Image, ImageDraw
from clay import noise
from tudor import *
from tudor import GLOW, Body
import kit
import paw_cats as cats

EYE = dict(amber=['5a2408', '9a4c10', 'd8861c', 'f8bc3c', 'ffe07c', 'fff8d0'], green=['12381e', '256a30', '4a9c3c', '86cc50', 'c0ec84', 'f2ffd0'], blue=['12304e', '1f5a86', '3a8cba', '70bede', 'b0e4f4', 'effcff'], copper=['4a1a0c', '8a3414', 'c85e24', 'f0924a', 'ffc48a', 'fff0d4'])
BLUSH = ['7c3a3e', 'a85a58', 'd08078', 'eca49a', 'f8c6ba', 'ffe2d8']; ROPE = ['4e3820', '7a5a34', 'a8824e', 'cfaa72', 'e8cc98', 'f8e6c0']; MOON = ['6a4414', '9c6c20', 'd09c38', 'f4cc60', 'ffe89c', 'fff8dc']; IRON = ['14121a', '2a2832', '44424e', '66646e', '908e98', 'c0bec6']


# ---- what makes a house a cat ----------------------------------------------------------------------------------------------------------
def ear(x, y, w, h, ramp, s=1, inner=True, thick=6):
    """An ear on the roof: x, y is the middle of its foot, s the way it leans. It has some depth on the side turned from the light."""
    px = kit.im.load(); W, H = kit.im.size; tip = (x + s * w * .18, y - h); skin = shingles(ramp, w + 8, h + 8, 0, 4, int(x) + 3)
    def inside(u, v, w, lift=0):
        t = v / h
        if not 0 <= t <= 1: return None
        mid = x + (tip[0] - x) * t; half = w / 2 * (1 - t) ** .86; return (u - mid) / max(.6, half) if abs(u - mid) <= half + .4 else None
    for j in range(int(y - h) - 2, int(y) + 3):
        for i in range(int(x - w), int(x + w) + thick + 2):
            if not (0 <= i < W and 0 <= j < H): continue
            back = inside(i + .5 - thick * .8, y - j - 2, w); face = inside(i + .5, y - j, w)
            if face is not None:
                t = (y - j) / h; col = skin(max(0, min(w + 6, i - x + w / 2)), max(0, min(h + 6, h - (y - j))))
                if abs(face) > .84: col = tone(ramp, 4.4 if face < 0 else 1.2)
                f = face / .60
                if inner and abs(f) < 1 and t < .74: col = tone(BLUSH, 3.6 - f * .5 - (1 - t) * .4 + (noise(i / 2, j / 3, 5) - .5) - (1.6 if f < -.72 else 0))
                px[i, j] = col
            elif back is not None: px[i, j] = tone(ramp, 1.3 + (noise(i / 2, j / 2, 9) - .5) * 1.2 - (1 if back > .8 else 0))
    b(tip[0] - 1, tip[1] - 1, 2, 2, ramp[4])


def eye(x, y, r, look='amber', shut=0, lid='teal', slit=.0):
    """A round window that is an eye: 0 open, 1 half shut, 2 shut. The lid is a shutter with the shingles of the roof."""
    px = kit.im.load(); glass = EYE[look]; R_ = SHINGLE.get(lid, STRAW); o(x, y, r + 4, r + 4, OAK[0]); o(x, y, r + 3, r + 3, OAK[3])
    for a in range(0, 360, 6):
        t = math.radians(a); q = tone(OAK, 3.2 - 1.5 * (math.cos(t) * .6 + math.sin(t) * .8)); px[round(x + (r + 2.4) * math.cos(t)), round(y + (r + 2.4) * math.sin(t))] = q
    o(x, y, r + .6, r + .6, OAK[0])
    for j in range(-r, r + 1):
        for i in range(-r, r + 1):
            d_ = math.hypot(i, j)
            if d_ > r: continue
            k = 3.9 - d_ / r * 1.7 + (.8 if j < -r * .2 and i < 0 else 0) - (1.2 if (i + j) % 5 == 0 or (i - j) % 5 == 0 else 0); pupil = abs(i) <= max(.6, r * .40 * math.sqrt(max(0, 1 - (j / (r * .84)) ** 2)) + slit) and abs(j) < r * .84
            col = tone(OAK, .2) if pupil else tone(glass, k)
            if shut and j < (r * .10 if shut == 1 else r * .72) + (abs(i) / r) * -1.5: q = (j + r) % 4; col = tone(R_, (3.4 if q == 0 else 2.6 if q < 3 else 1.2) - (i > r * .4) * .7)
            px[round(x) + i, round(y) + j] = col
    if not shut: g = 3 if r > 7 else 2; b(x - r * .42, y - r * .52, g, g, 'ffffff'); b(x + r * .16, y + r * .34, g - 1, g - 1, mix(glass[4], 'ffffff', .4))
    if shut < 2: lamp(x, y, r * 3 if shut else r * 4)
    beam(x - r - 2, y - r - 3, x + r + 2, y - r - 3 + (1 if shut else 0), 3)


def nose(x, y, k=1.0): poly([(x - 5 * k, y), (x + 5 * k, y), (x, y + 5 * k)], OAK[0]); poly([(x - 4 * k, y + .6), (x + 4 * k, y + .6), (x, y + 4 * k)], 'e07c88'); b(x - 2 * k, y + 1, 2 * k, 1, 'ffc0c4')


def whiskers(x0, x1, y, long=11, n=3):
    """Three thin poles on each side of the house."""
    for s, x in ((-1, x0), (1, x1)):
        for i in range(n): e = y + i * 5; l([(x, e), (x + s * long, e + (i - 1) * 3 - 1)], OAK[0], 3); l([(x, e - 1), (x + s * (long - 1), e + (i - 1) * 3 - 2)], ROPE[4])


def tail(x, y, h, ramp, s=1, w=12, rings=None, curl=1.0, smoke=False):
    """A chimney that is a tail: it goes up from x, y, sways once and rolls in at its end."""
    pts = []; n = 46
    for i in range(n + 1): t = i / n; pts.append((x + s * (math.sin(t * math.pi * 1.25) * h * .24 - max(0, t - .62) ** 1.4 * h * .75 * curl), y - h * (t if t < .86 else .86 + .14 * math.sin((t - .86) / .14 * math.pi * .5)), w / 2 * (1.12 - .22 * t if t < .92 else .92 - (t - .92) * 5)))
    px = kit.im.load(); W, H = kit.im.size
    for grow, dim in ((1.3, None), (0, 0)):
        for i, (a, e, r) in enumerate(pts):
            r += grow
            for j in range(int(e - r) - 1, int(e + r) + 2):
                for q in range(int(a - r) - 1, int(a + r) + 2):
                    if not (0 <= q < W and 0 <= j < H) or math.hypot(q + .5 - a, j + .5 - e) > r: continue
                    if dim is None: px[q, j] = tone(ramp, 0); continue
                    u = (q + .5 - a) / r; band = i // 5 % 2 if rings else 0; k = 3.2 - u * 1.3 + (noise(q / 1.7, j / 2.6, 7) - .5) * 1.5 - (1.2 if i % 5 == 0 and abs(u) < .9 else 0); px[q, j] = tone(rings if band else ramp, k)
    a, e, _ = pts[-1]
    if smoke: lamp(a, e, 10)
    return a, e


def flap(cx, sill, col='3a2018'): b(cx - 4, sill - 9, 8, 8, OAK[0]); b(cx - 3, sill - 8, 6, 7, dark(col, .3)); b(cx - 3, sill - 8, 6, 1, light(col, .35)); b(cx - 1, sill - 5, 2, 1, 'f0c860')


def print_(x, y, k, col):
    if k < 1.8:                                                                 # too small for circles
        x, y = round(x) - 3, round(y) - 3
        for j, row in enumerate(('..#.#..', '..#.#..', '#.....#', '#.###.#', '.#####.', '.##.##.')):
            for i, q in enumerate(row): q == '#' and b(x + i, y + j, 1, 1, col)
        return
    o(x, y + 1.7 * k, 1.8 * k, 1.35 * k, col); [o(x + a * k, y - (2.0 - abs(a) * .55) * k, .62 * k, .86 * k, col) for a in (-2.7, -.95, .95, 2.7)]


def sign(x, y, what, s=-1, face='6b3a20'):
    """A board on an iron arm, cut like the head of a cat."""
    b(x if s > 0 else x - 20, y, 20, 2, IRON[0]); b(x if s > 0 else x - 20, y, 20, 1, IRON[3]); cx = x + s * 12; [b(cx + q, y + 2, 1, 4, IRON[3]) for q in (-6, 6)]
    for grow, c_ in ((1, OAK[0]), (0, OAK[3])): kit.d.rounded_rectangle((cx - 10 - grow, y + 7 - grow, cx + 10 + grow, y + 24 + grow), 5, fill='#' + c_); [poly([(cx + q * 10 + q * grow, y + 13), (cx + q * 8 + q * grow, y + 1 - grow), (cx + q * 2, y + 8 - grow)], c_) for q in (-1, 1)]
    kit.d.rounded_rectangle((cx - 8, y + 9, cx + 8, y + 22), 4, fill='#ead8a8'); b(cx - 6, y + 9, 13, 1, 'c0a070'); what(cx, y + 15)


def little_fish(x, y, col='d0703a', s=1): o(x - s, y, 5, 3, dark(col, .45)); o(x - s, y - .4, 4, 2.2, col); poly([(x + s * 3, y), (x + s * 7, y - 3), (x + s * 7, y + 3)], dark(col, .3)); b(x - s * 4, y - 1, 1, 1, OAK[0]); b(x - 2, y - 2, 3, 1, light(col, .5))
def fish_sign(x, y): little_fish(x, y + 1)
def paw_sign(x, y): print_(x, y + .5, 2, '7a3c28')
def yarn_sign(x, y): o(x, y + 1, 5, 5, '7a2436'); o(x, y + 1, 4, 4, 'd05a6c'); l([(x - 3, y), (x + 3, y + 3)], 'ffb8b8'); l([(x - 3, y + 3), (x + 2, y - 2)], 'ffb8b8'); l([(x + 3, y + 5), (x + 7, y + 6)], 'd05a6c')
def kettle_sign(x, y): o(x, y + 1, 5, 4, OAK[0]); o(x, y + 1, 4, 3, '4a7c96'); b(x - 2, y - 4, 4, 2, OAK[0]); l([(x + 4, y), (x + 7, y - 3)], OAK[0], 2); b(x - 3, y - 1, 2, 1, 'c8ecf4')
def book_sign(x, y): b(x - 6, y - 2, 12, 8, OAK[0]); b(x - 5, y - 2, 5, 6, 'fff4d8'); b(x + 1, y - 2, 4, 6, 'f4e2b8'); [b(x - 4, y + i * 2 - 1, 3, 1, '8a6a5a') for i in range(3)]


def vane(x, y, h=16):
    """A fish that shows the wind."""
    b(x, y - h, 1, h, IRON[2]); b(x - 4, y - h + 5, 9, 1, IRON[2]); little_fish(x + 1, y - h - 2, 'e0a83c'); o(x + .5, y - 1, 1.6, 1.6, 'f0c860')


def crescent(x, y, r, tilt=0):
    """A gilded moon on the top of a roof."""
    px = kit.im.load()
    for j in range(-r - 1, r + 2):
        for i in range(-r - 1, r + 2):
            q, e = math.hypot(i, j), math.hypot(i - r * .46, j + r * .22 + tilt)
            if q <= r + .8 and e > r * .74: k = 0 if q > r or e < r * .74 + 1 else 3.6 - i / r - j / r * .8; X, Y = round(x) + i, round(y) + j; px[X, Y] = tone(MOON, k) if 0 <= X < kit.im.width and 0 <= Y < kit.im.height else None


def guest(paint, x, y):
    """A cat in a window or on a step: its feet at x, y."""
    im, d_ = kit.im, kit.d; lit = kit._lit[:]; q = paint(); kit.im, kit.d = im, d_; kit._lit[:] = lit
    box = q.getbbox()
    if box: q = q.crop(box); kit.im.alpha_composite(q, (round(x - q.width / 2), round(y - q.height)))


def finish(name, px, g): kit.keep(name, px, g + 2)


def ears(q, ramp, w=26, h=26, at=(.13, .87), drop=4):
    """Two of them on the ridge, one near each end."""
    for i, t in enumerate(at): x, y = q.slope.to(t * q.w, 0); ear(x, y + drop + 3 * math.sin(math.pi * t), w, h, ramp, -1 if i == 0 else 1)


# ---- sweets on a roof ------------------------------------------------------------------------------------------------------------------
def iced(q, seed=1, **how):
    """Icing and gumdrops on a roof that is there already (paw_sweets.py)."""
    import paw_sweets; paw_sweets.iced(q, seed, **how)


# ---- the faces -------------------------------------------------------------------------------------------------------------------------
def face(n, skin, roof, look, sc, CW=118, storey=33, rh=30, shut=0, s=1, blooms=None, top=None, lower='stone', door_='7a3c28', tails=None, seed=1, sym=None):
    """A house of two floors: upstairs the eyes, a nose and the whiskers, downstairs the door."""
    depth = 20; CW += 12; x0, x1 = (25, CW - depth - 13) if s > 0 else (depth + 13, CW - 25); m = (x0 + x1) // 2; head = 46; G = head + rh + 41 + storey + 10; begin(CW, G + 9); q = Body(x0, x1, G, 2, [40, storey], depth, s); sill = q.foot; R_ = SHINGLE.get(roof, STRAW)
    if tails: tail(q.edge - s * 2, q.eave - 6, rh + 34, tails[0], s, 11, tails[1])
    walls(q, skin, lower, seed=seed, braces=False); gable_roof(q, rh, roof, skin, seed=seed + 1, over=6); iced(q, seed); ears(q, R_, 27, 27)
    y = q.lines[2] + storey // 2 + 1; r = 9; gap = (x1 - x0) * .25; [eye(m + a * gap, y, r, look, shut, roof if roof in SHINGLE else 'brown') for a in (-1, 1)]; nose(m, y + 7); l([(m, y + 12), (m, y + 15)], OAK[1], 2); whiskers(x0 - 1, x1 + 1, y + 5, 9 if s > 0 else 9)
    side_window(q, 0, True)
    for a, z in ((x0 + 4, m - 13), (m + 13, x1 - 4)):
        if z - a >= 15: window(round((a + z) / 2 - 5), sill - 25, 10, 14, True, None, blooms)
    door(m, sill, 18, 32, door_); flap(m, sill, door_); steps(m, sill, 24); lantern(m - 13, sill - 25); print_(m, sill - 21, 1.3, 'f0c860')
    if sym: sign(x0 - 1 if s > 0 else x1 + 1, q.lines[1] + 3, sym, -s)
    if top: top(q, m)
    pot(x0 + 4, G + 3, 'ff9db0'); bush(x1 - 2, G + 2, 6, blooms or ['ffffff', 'ffd2d8']); shade(m + s * 8, G + 2, CW // 2 - 4, 5); finish('ph_face%d-%d' % (n, shut), m, G)


def faces():
    for f in range(3):
        random.seed(11); face(0, 'cream', 'rust', 'green', None, shut=f, s=1, blooms=['ffffff', 'ffd45c', 'f27c8c'], tails=(SHINGLE['rust'], SHINGLE['brown']), seed=3, sym=paw_sign, door_='3f6a5a')
        random.seed(12); face(1, 'white', 'slate', 'amber', None, CW=124, storey=35, rh=34, shut=f, s=-1, blooms=['b8c8ff', 'ffffff'], tails=(SHINGLE['slate'], None), seed=5, top=lambda q, m: crescent(q.slope.to(q.w * .5, 0)[0], q.ridge - 8, 9), door_='3f5488', sym=fish_sign)
        random.seed(13); face(2, 'rose', 'violet', 'blue', None, CW=114, shut=f, s=1, blooms=['ffd2f0', 'ffffff', 'd8a8f0'], tails=(SHINGLE['violet'], SHINGLE['pink']), seed=8, top=lambda q, m: vane(q.slope.to(q.w * .5, 0)[0], q.ridge), door_='8a3f6a')
        random.seed(14); face(3, 'mint', 'teal', 'copper', None, CW=122, storey=34, rh=32, shut=f, s=-1, blooms=['ffffff', 'ffe07a'], tails=(['2c2020', '4a3a36', '6e5a52', '948074', 'baa89a', 'e0d4c6'], SHINGLE['teal']), seed=12, door_='a8542a', sym=yarn_sign)


# ---- the loaf: long and low, under straw, its paws tucked in --------------------------------------------------------------------------
def loaf(f=0):
    CW = 178; G = 126; random.seed(21); CW = 196; begin(CW, G + 10); q = Body(20, 140, G, 1, [38], 24, 1); m = 62; tail(154, q.eave + 10, 84, STRAW, 1, 16, SHINGLE['rust']); walls(q, 'cream', 'cream', seed=31, braces=False)
    gable_roof(q, 44, 'thatch', 'cream', seed=32, over=8, sag=2); iced(q, 32); [ear(x, y, 32, 28, STRAW, s) for x, y, s in ((q.x0 + 14, q.ridge + 5, -1), (q.x1 - 16, q.ridge + 5, 1))]
    # eyebrows of straw over two round windows that look out of the roof
    for a in (.27, .66):
        x, y = q.slope.to(a * q.w, (q.eave + 3 - q.ridge) * .60); x, y = round(x), round(y)
        for i in range(19, 0, -1): h = 14 * math.sqrt(1 - ((i - .5) / 19) ** 2); [b(x + s * i - (s < 0), y - h - 3, 1, h + 11, STRAW[2 + (i * 7 + s) % 3 - (s > 0 and i > 9)]) for s in (-1, 1)]
        o(x, y + 1, 12, 12, OAK[0]); eye(x, y, 8, 'green', 2 if f == 2 else f, 'brown')
    x, y = q.slope.to(.465 * q.w, (q.eave + 3 - q.ridge) * .80); nose(x, y, 1.3)
    sill = q.foot; window(30, sill - 26, 12, 15, True, None, ['ffffff', 'f27c8c', 'ffd45c']); window(86, sill - 26, 12, 15, True, None, ['ffffff', 'f27c8c', 'ffd45c']); window(112, sill - 26, 12, 15, True, '7a3a2c'); side_window(q, 0)
    door(m, sill, 20, 31, 'a4502e'); flap(m, sill, 'a4502e'); steps(m, sill, 26); lantern(m - 15, sill - 24); print_(m, sill - 21, 1.4, 'ffe08a')
    for x in (22, 140): [o(x, G - 4, 9, 6, OAK[0]), o(x, G - 5, 8, 5, STRAW[3]), o(x - 2, G - 6, 5, 3, STRAW[4]), [b(x - 4 + i * 4, G - 3, 1, 3, STRAW[1]) for i in range(3)]]   # its paws, two sheaves
    bush(104, G + 2, 6, ['ffffff', 'ffd45c']); shade(82, G + 2, 80, 6); finish('ph_loaf-%d' % f, m, G)


# ---- the tree for cats, in which people could live, if they could climb ----------------------------------------------------------------
def rope(x, y0, y1, w):
    x = int(x); w = int(w) // 2 * 2
    for y in range(int(y0), int(y1)):
        for i in range(int(w)): u = i / w; b(x - w // 2 + i, y, 1, 1, ROPE[max(0, min(5, round(3.6 - u * 2.2 - (1.6 if (y + i // 3) % 4 == 0 else 0))))])
    b(x - w // 2 - 1, y0, 1, y1 - y0, ROPE[0]); b(x + w // 2, y0, 1, y1 - y0, ROPE[0])


def deck(x0, x1, y, carpet):
    """A platform with a carpet hanging over its edge."""
    b(x0 - 1, y - 1, x1 - x0 + 2, 8, OAK[0]); Face((x0, y), (1, 0), (0, 1)).paint(x1 - x0, 6, boards(OAK, x1 - x0, 6, 0, 3, True, 3)); b(x0, y, x1 - x0, 1, OAK[5]); [b(x, y + 2 + (x * 7 % 3 == 0), 3, 4, carpet[1]) or b(x, y, 3, 4, carpet[3 if (x // 3) % 2 else 4]) for x in range(int(x0) + 2, int(x1) - 3, 3)]


def cabin(x0, x1, g, h, roof, skin, rh, s=1, hole=None, look=None, f=0, w=22):
    """One room of the tree, with its own little roof and ears."""
    q = Body(x0, x1, g, 1, [h], 14, s, foot=2); walls(q, skin, skin, seed=x0 + 3, braces=False); gable_roof(q, rh, roof, skin, seed=x0 + 5, over=5, sag=2); iced(q, x0, long=(2, 5), beads_=False); R_ = SHINGLE.get(roof, STRAW)
    for i, t in enumerate((.17, .83)): x, y = q.slope.to(t * q.w, 0); ear(x, y + 4, w, w - 2, R_, -1 if i == 0 else 1)
    return q


def condo(f=0):
    CW = 142; G = 214; random.seed(33); begin(CW, G + 10); m = 58; red, teal, gold = SHINGLE['red'], SHINGLE['teal'], SHINGLE['gold']
    rope(108, 62, G - 4, 18); rope(16, 92, G - 4, 14); rope(66, 92, 160, 12)
    b(6, G - 9, 118, 9, OAK[0]); Face((7, G - 8), (1, 0), (0, 1)).paint(116, 8, rubble(ROCK, 116, 8, 0, 4, 9))
    q = cabin(28, 88, G - 6, 42, 'teal', 'cream', 22); door(m, q.foot, 18, 30, 'a4502e'); flap(m, q.foot, 'a4502e'); steps(m, q.foot + 1, 24, 2); window(33, q.foot - 26, 9, 13); window(75, q.foot - 26, 9, 13); print_(m, q.foot - 20, 1.3, 'ffe08a')
    deck(64, 128, 128, red); q = cabin(70, 116, 128, 32, 'red', 'white', 20, w=18); eye(93, 112, 9, 'amber', 0, 'red')
    deck(10, 70, 92, gold); q = cabin(18, 58, 92, 28, 'gold', 'mint', 18, -1, w=17); o(38, 79, 10, 10, OAK[0]); o(38, 79, 9, 9, OAK[3]); o(38, 79, 7.6, 7.6, '1c1420'); guest(lambda: cats.peek(cats.CATS['s6']) if f else cats.sleep(cats.CATS['s6'], 0), 38, 87)
    deck(78, 128, 58, teal); guest(lambda: cats.sleep(cats.CATS['s0'], f % 2), 103, 59)
    y = 140 + (0, 1, 2)[f]; l([(72, 134), (72 + (0, 1, -1)[f], y + 8)], ROPE[4]); x = 72 + (0, 1, -1)[f]; o(x, y + 12, 6, 6, OAK[0]); o(x, y + 12, 5, 5, 'd05a6c'); l([(x - 4, y + 11), (x + 4, y + 14)], 'ffb8b8'); l([(x - 3, y + 15), (x + 3, y + 9)], 'ffb8b8')
    for i in range(4): b(4 + i % 2 * 12, 126 + i * 19, 15, 4, OAK[0]); b(4 + i % 2 * 12, 126 + i * 19, 15, 3, OAK[4]); b(4 + i % 2 * 12, 126 + i * 19, 15, 1, OAK[5])
    ivy(112, G - 6, 40, 8); pot(100, G + 2, 'ffd051'); bush(12, G + 2, 6, ['ffffff', 'ffb4c4']); shade(64, G + 2, 62, 6); finish('ph_condo-%d' % f, m, G)


# ---- somebody found a box --------------------------------------------------------------------------------------------------------------
def box(f=0):
    CW = 134; G = 122; random.seed(41); begin(CW, G + 10); m = 54; pale = ['5a3a1c', '8a5e30', 'b48248', 'd2a468', 'e8c48c', 'f8e2b8']; x0, x1 = 16, 100
    side = Face((x1, 50), (1, -.42), (0, 1)); side.paint(22, G - 52, boards(pale, 22, G - 52, 1.2, 8, True, 4)); beam(*side.to(21, 0), *side.to(21, G - 52), 3, dim=.8)
    b(x0 - 1, 49, x1 - x0 + 2, G - 50, OAK[0]); Face((x0, 50), (1, 0), (0, 1)).paint(x1 - x0, G - 52, boards(pale, x1 - x0, G - 52, 0, 8, True, 7)); [beam(x, 50, x, G - 3, 5) for x in (x0 + 2, x1 - 2)]; beam(x0, G - 5, x1, G - 5, 4); beam(x0, 52, x1, 52, 4)
    b(m + 14, 50, 9, G - 54, ROPE[2]); b(m + 14, 50, 2, G - 54, ROPE[4]); [b(m + 14, y, 9, 1, ROPE[1]) for y in range(54, G - 6, 5)]                   # the tape
    # inside, and the lid: two flaps up like ears, one towards us
    poly([(x0, 50), (x0 + 20, 41), (x1 + 21, 41), (x1, 50)], '20121a')
    if f: guest(lambda: cats.peek(cats.CATS['s4']), 70, 50)
    for pts, k in (([(x0 + 20, 41), (x0 + 4, 14), (x0 + 52, 10), (x0 + 62, 41)], 3.4), ([(x1 + 21, 41), (x1 + 30, 12), (x1 - 12, 9), (x1 - 20, 41)], 2.8)):
        poly(pts, OAK[0]); c_ = [(x + (1 if x < 60 else -1), y + 1) for x, y in pts]; mask = Image.new('L', kit.im.size); ImageDraw.Draw(mask).polygon(c_, fill=255); q = mask.load(); fn = boards(pale, 200, 60, 0, 8, True, 3)
        for y in range(8, 43):
            for x in range(CW):
                if q[x, y]: kit.im.load()[x, y] = tone(pale, k + (noise(x / 9, y / 1.4, 2) - .5) * 1.6 - (1.4 if y % 8 == 0 else 0))
        poly([(sum(p[0] for p in pts) / 4 + (p[0] - sum(z[0] for z in pts) / 4) * .5, 27 + (p[1] - 26) * .5) for p in pts], BLUSH[3])
    Face((x0 - 4, 50), (1, 0), (-.18, 1)).paint(x1 - x0 + 4, 13, boards(pale, 100, 13, -.6, 7, True, 9)); b(x0 - 6, 62, x1 - x0 + 4, 2, OAK[1]); glaze(x0, 64, x1 - x0, 3, '1a0c1450')
    window(24, G - 38, 13, 15, True, None, ['ffffff', 'ffd45c']); door(m, G - 4, 18, 32, '5a7a4a', stone_=False); flap(m, G - 4, '5a7a4a'); steps(m, G - 4, 22, 2); print_(m, G - 25, 1.3, 'ffe08a'); window(82, G - 38, 11, 15)
    sign(x0 + 2, 74, paw_sign, -1) if x0 > 20 else None; print_(88, 74, 3.4, OAK[2]); [l([(30 + i * 5, 80), (30 + i * 5, 72)], OAK[2], 2) for i in range(3)]; crate(6, G + 3, 15, 10, ['d0703a', '5c88b4']); bush(114, G + 2, 7, ['ffffff', 'ffd2d8']); shade(64, G + 2, 60, 6); finish('ph_box-%d' % f, m, G)


# ---- boats that will not go out again, keel up, with a door in the stern --------------------------------------------------------------
HULL = dict(a=(SHINGLE['blue'], 'f0e2c0'), b=(SHINGLE['red'], 'f6d27a'), c=(SHINGLE['teal'], 'f4b8a8'), d=(SHINGLE['plum'], 'cfe0f0'))
def boat(n, paint, look, col, f=0, blooms=None):
    CW = 112; lift = f; G = 82 + 1; random.seed(50 + n); begin(CW, G + 10); m = 40; ramp, band = HULL[paint]; px = kit.im.load(); top = 14 - lift; foot = G - 6; half = 33; long = 40
    # the round of the hull runs away from us to the right; every plank is one ring of it
    arch = lambda u: math.sqrt(max(0, 1 - abs(u) ** 2.3))
    for back in range(long, -1, -1):
        t = back / long; cx = m + back * 1.0; rise = back * .30; h = (foot - top) * (1 - .10 * t * t); w = half * (1 - .34 * t ** 2.6); e0 = foot - rise
        for i in range(int(cx - w), int(cx + w) + 1):
            if not 0 <= i < CW: continue
            u = (i + .5 - cx) / w; y1 = e0 - h * arch(u)
            for y in range(int(y1), int(min(e0, y1 + 5)) + 1): 
                if 0 <= y < G: v = (e0 - y) / h; plank = int(math.acos(max(-1, min(1, u))) / math.pi * 13); k = 3.5 - (u + .4) * 1.5 - t * .5 + (noise(plank * 3.1, back / 7, n) - .5) * 1.4 - (1.5 if abs(math.acos(max(-1, min(1, u))) / math.pi * 13 - plank) < .10 else 0) - (1.1 if back % 13 == 0 else 0); px[i, y] = tone(ramp, k)
    for x, a in ((m + long + half * .60, 0),): pass
    # stern: a wall of boards under the arch, a painted gunwale round it
    for j in range(int(top) - 1, foot + 1):
        for i in range(m - half - 3, m + half + 4):
            u = (i + .5 - m) / half; r_ = (foot - j - .5) / (foot - top)
            q = r_ / max(.01, arch(u / 1.03)) if abs(u) < 1.03 else 9
            if q <= 1.0: d_ = min((1 - q) * (foot - top), (1 - abs(u)) * half * 1.4); px[i, j] = tone(OAK, .3) if d_ < 1 else rgb(light(band, .35) if u < 0 else dark(band, .15)) if d_ < 4 else tone(OAK, .5) if d_ < 5 else boards(OAK, 80, 80, -.3, 7, False, n)(i - m + half, j)
    beam(m, top - 3, m + long, top - 3 - long * .30 + 3, 5); b(m - 3, top - 5, 6, 8, OAK[0]); b(m - 2, top - 5, 4, 7, OAK[4])
    [ear(m + a, top + 9, 21, 20, ramp, s) for a, s in ((-19, -1), (19, 1))]
    for s in (-1, 1): eye(m + s * 13, top + 23, 6, look, 0, 'brown') if n % 2 == 0 else None
    if n % 2: eye(m, top + 19, 8, look, 0, 'brown')
    b(m - half - 2, foot, half * 2 + 6, 7, ROCK[0]); Face((m - half - 1, foot), (1, 0), (0, 1)).paint(half * 2 + 4, 6, rubble(ROCK, half * 2 + 4, 6, 0, 4, n)); door(m, foot + 1, 17, 29, col, stone_=False); flap(m, foot + 1, col); steps(m, foot + 1, 22, 2)
    print_(m, foot - 18, 1.2, 'ffe08a'); lantern(m - 15, foot - 21); window(m + 14, foot - 17, 8, 10, True, None, blooms, sill=True) if n % 2 else o(m + 19, foot - 12, 6, 6, OAK[0]) or o(m + 19, foot - 12, 4, 4, GLOW[4])
    [l([(m - half + 2, foot - 12 - i * 3), (m - half - 7, foot - 13 - i * 5)], ROPE[3]) for i in range(2)]; bush(96, G - 4, 6, blooms or ['ffffff', 'ffd2d8']); barrel(88, G + 1); shade(m + 14, G + 2, 50, 5); finish('ph_boat%d-%d' % (n, f), m, G)


def boats():
    for f in (0, 1): boat(0, 'a', 'amber', 'c06a3a', f, ['ffffff', 'ffd45c']); boat(1, 'b', 'green', '3f6a5a', f, ['ffffff', 'b8c8ff']); boat(2, 'c', 'copper', '8a3f5a', f, ['ffd2d8', 'ffffff']); boat(3, 'd', 'blue', '4a5a9a', f, ['ffd45c', 'ffffff'])


# ---- the great houses ------------------------------------------------------------------------------------------------------------------
def tally():
    """The Tally House: a hall between two round towers with ears, and over its door the moon that counts."""
    random.seed(61); CW = 202; G = 222; m = 101; begin(CW, G + 10)
    q = Body(38, 164, G - 4, 2, [44, 38], 14, 1); walls(q, 'cream', 'stone', seed=62); gable_roof(q, 44, 'violet', 'cream', seed=63, over=4); iced(q, 63); R_ = SHINGLE['violet']
    for x in (24, 178):
        turret(x, 38, 92, G - 2, 'violet', 34, (.30, .62)); y = 92 - 9; ear(x - 14, y, 17, 25, R_, -1); ear(x + 13, y, 17, 25, R_, 1)
    # the high gable is a head: two ears, the moon for a brow, eyes, a nose, and the door for a mouth
    front_gable(q, m - 34, m + 34, 66, 'violet', 'white', own=False, seed=64, opening=None); peak = q.eave - 66; [ear(m + a, peak + 27, 25, 29, R_, s) for a, s in ((-24, -1), (24, 1))]; crescent(m, peak - 13, 10)
    y = q.eave - 26; o(m, y, 16, 16, OAK[0]); o(m, y, 15, 15, OAK[4]); o(m, y, 13, 13, '182044'); [b(m + a, y + e, 1, 1, 'e8ecff') for a, e in ((-8, -4), (6, -8), (9, 3), (-5, 7), (2, 9), (-10, 2))]; crescent(m - 1, y, 9); lamp(m, y, 46)
    for i in range(12): t = i * math.pi / 6; b(m + 14 * math.cos(t) - 1, y + 14 * math.sin(t) - 1, 2, 2, 'f0c860')
    y = q.lines[2] + 18; [eye(m + a, y, 10, 'amber', 0, 'violet') for a in (-21, 21)]; nose(m, y + 6, 1.3); whiskers(m - 35, m + 35, y + 3, 10); [window(x, q.lines[2] + 9, 10, 15, True, arch=True) for x in (48, 144)]
    for x in (50, 142): window(x, q.foot - 30, 12, 18, True, arch=True, blooms=['ffffff', 'd8a8f0', 'b8c8ff'])
    door(m, q.foot, 32, 38, '5a3f8a', double=True); flap(m - 8, q.foot, '5a3f8a'); flap(m + 9, q.foot, '5a3f8a'); [print_(m + a, q.foot - 24, 1.4, 'f0c860') for a in (-8, 8)]; steps(m, q.foot, 46, 4); [lantern(m + a, q.foot - 27) for a in (-24, 24)]; nameboard(m, q.lines[1] - 8, 'TALLY HOUSE', face='3a2a5a')
    for x in (62, 140):                                                          # two cats of stone keep the door
        b(x - 7, G - 6, 15, 8, ROCK[0]); b(x - 6, G - 6, 13, 7, ROCK[3]); b(x - 6, G - 6, 13, 1, ROCK[6]); o(x, G - 12, 6, 7, ROCK[0]); o(x, G - 12, 5, 6, ROCK[4]); o(x - 1, G - 13, 3, 4, ROCK[5]); o(x, G - 22, 6, 5.4, ROCK[0]); o(x, G - 22, 5, 4.4, ROCK[4]); o(x - 1, G - 23, 3, 2, ROCK[6])
        [poly([(x + a * 5, G - 24), (x + a * 5, G - 31), (x + a, G - 26)], ROCK[3]) for a in (-1, 1)]; [b(x + a, G - 23, 1, 2, 'f0c860') for a in (-3, 2)]; b(x - 1, G - 20, 2, 1, ROCK[1])
    [banner(x, G - 74, '5a3f8a') for x in (20, 174)]; [bush(x, G + 2, 8, ['ffffff', 'd8a8f0', 'ffd2f0']) for x in (12, 190)]; shade(m, G + 2, 98, 8); finish('ph_tally', m, G)


def exchange():
    """The Sprat Exchange: scales, fish and more fish."""
    random.seed(71); CW = 196; G = 196; m = 90; begin(CW, G + 10); q = Body(12, 158, G - 2, 2, [46, 34], 26, 1); walls(q, 'cream', 'stone', seed=72); tail(168, q.eave - 24, 66, ROCK, 1, 14); gable_roof(q, 48, 'blue', 'cream', seed=73, over=6); iced(q, 73, beads_=False); R_ = SHINGLE['blue']; ears(q, R_, 32, 31, (.10, .90)); [dormer(q, a, roof='blue') for a in (.24, .77)]
    # a carp of oak and gilt lies on the ridge
    x, y = q.slope.to(q.w * .5, 0); y -= 7
    for i in range(-27, 28): h = 10 * math.sqrt(max(0, 1 - (i / 27) ** 2)) ** .8; [b(x + i, y + e, 1, 1, MOON[max(0, min(5, round(2.9 - e / 7 - (1.4 if (i + abs(e) % 6) % 6 == 0 else 0) - (2 if abs(e) > h - 1.4 else 0))))]) for e in range(-int(h), int(h) + 1)]
    poly([(x + 23, y), (x + 40, y - 12), (x + 35, y), (x + 40, y + 11)], MOON[0]); poly([(x + 25, y), (x + 37, y - 9), (x + 33, y), (x + 37, y + 8)], MOON[3]); poly([(x - 6, y - 8), (x + 4, y - 18), (x + 9, y - 8)], MOON[2]); o(x - 18, y - 2, 2.4, 2.4, OAK[0]); b(x - 19, y - 3, 1, 1, 'ffffff')
    front_gable(q, m - 26, m + 26, 40, 'blue', 'white', own=False, seed=74, opening=None); yy = q.eave - 13; beam(m - 15, yy - 8, m + 15, yy - 8, 2); b(m - 1, yy - 12, 2, 18, OAK[1]); [(l([(m + a, yy - 8), (m + a - 6, yy + 2)], IRON[3]), l([(m + a, yy - 8), (m + a + 6, yy + 2)], IRON[3]), o(m + a, yy + 2, 7, 2.4, MOON[1]), o(m + a, yy + 1, 6, 1.6, MOON[4])) for a in (-14, 14)]; little_fish(m - 14, yy - 2, '5c88b4')
    y = q.lines[2] + 17; [eye(m + a, y, 9, 'copper', 0, 'blue') for a in (-19, 19)]; nose(m, y + 6, 1.1); [window(a, q.lines[2] + 8, 11, 14, True, blooms=['ffffff', 'ffd45c']) for a in (22, 138)]; whiskers(m - 31, m + 31, y + 4, 9)
    [shopwindow(a, q.foot - 31, 34, 19, ['5c88b4', 'd87a3c', '8ab0c8', 'e8a05c']) for a in (22, 114)]; canopy_(17, q.foot - 43, 44, '3f6ea8'); canopy_(109, q.foot - 43, 44, '3f6ea8'); door(m, q.foot, 26, 36, '2f5a7a', double=True); flap(m - 7, q.foot, '2f5a7a'); steps(m, q.foot, 36); nameboard(m, q.lines[1] - 7, 'SPRAT EXCHANGE', face='1f3f5a'); [lantern(m + a, q.foot - 26) for a in (-20, 20)]
    crate(16, G + 3, 20, 11, ['8ab0c8', '5c88b4', 'c8e4f0']); crate(38, G + 5, 18, 10, ['d87a3c', 'f0a860']); barrel(130, G + 3); crate(143, G + 4, 20, 11, ['8ab0c8', 'd87a3c']); side_window(q, 1); shade(m + 8, G + 2, 92, 7); finish('ph_exchange', m, G)


def net(x0, y0, x1, y1, deep, col='b8a47c'):
    """A net hung out to dry, with floats of cork."""
    n = 11; at = lambda i, j: (x0 + (x1 - x0) * i / n + math.sin(j * .9 + i) * .6, y0 + (y1 - y0) * i / n + deep * (.35 + .65 * math.sin(math.pi * i / n)) * j / 6)
    for i in range(n + 1): l([at(i, j) for j in range(7)], dark(col, .35))
    for j in range(7): l([at(i, j) for i in range(n + 1)], col)
    for i in range(0, n + 1, 2): x, y = at(i, 6); o(x, y, 1.8, 1.8, '6a3018'); b(x - 1, y - 1, 1, 1, 'e89a5a')


def loft():
    """The Net Loft: three floors of rope, yarn and nets, and a beam to pull them up."""
    random.seed(81); CW = 150; G = 212; m = 62; begin(CW, G + 10); q = Body(18, 108, G - 2, 3, [42, 32, 32], 22, 1); walls(q, 'grey', 'stone', seed=82); R_ = SHINGLE['green']; tail(118, q.eave - 18, 54, SHINGLE['brown'], 1, 11, SHINGLE['gold']); gable_roof(q, 34, 'green', 'plank', seed=83, over=6)
    front_gable(q, 24, 100, 46, 'green', 'plank', own=False, seed=84, opening=None); peak = q.eave - 46; [ear(m + a, peak + 24, 26, 28, R_, s) for a, s in ((-23, -1), (23, 1))]
    b(m - 10, q.eave - 23, 20, 23, OAK[0]); b(m - 8, q.eave - 21, 16, 20, '2a1a18'); [ball_(m + a, q.eave - e, 4.6, c_) for a, e, c_ in ((-4, 5, 'd05a6c'), (4, 5, '58ac9c'), (0, 12, 'e8b44c'))]; beam(m, peak + 12, m, peak + 2, 3); beam(m - 2, peak + 14, m + 6, peak + 14, 4); lamp(m, q.eave - 10, 20)
    y = q.lines[3] + 17; [eye(m + a, y, 9, 'blue', 0, 'green') for a in (-19, 19)]; nose(m, y + 6); whiskers(q.x0, q.x1, y + 4, 9)
    y = q.lines[2] + 3; net(22, y + 2, 102, y + 2, 25); [window(x, y + 6, 11, 14) for x in (28, 86)]; net(24, y + 1, 56, y + 3, 17, 'd0bc90')
    x = 112; l([(x, q.lines[3] + 6), (x, G - 34)], ROPE[3]); ball_(x, G - 28, 8, '9a82d4')
    door(m, q.foot, 20, 34, '6a5a34'); flap(m, q.foot, '6a5a34'); steps(m, q.foot, 26); shopwindow(24, q.foot - 28, 20, 17, ['d05a6c', '58ac9c', '9a82d4', 'e8b44c']); shopwindow(82, q.foot - 28, 20, 17, ['e8b44c', '9a82d4', 'd05a6c']); nameboard(m, q.lines[1] - 6, 'NET LOFT', face='3a4a24'); lantern(m - 15, q.foot - 25); print_(m, q.foot - 23, 1.4, 'ffe08a')
    [ball_(a, G - 3, r_, c_) for a, r_, c_ in ((14, 6, '58ac9c'), (24, 5, 'd05a6c'), (18, 5, 'e8b44c'))]; barrel(100, G + 3); shade(m + 8, G + 2, 64, 6); finish('ph_loft', m, G)


def ball_(x, y, r, col):
    """Wool, wound."""
    px = kit.im.load(); R_ = [dark(col, .7), dark(col, .45), dark(col, .2), col, light(col, .3), light(col, .6)]
    for j in range(int(-r) - 1, int(r) + 2):
        for i in range(int(-r) - 1, int(r) + 2):
            d_ = math.hypot(i, j)
            if d_ > r + .3 or not (0 <= x + i < kit.im.width and 0 <= y + j < kit.im.height): continue
            band = math.sin((i * .8 + j * .5) * 1.9) if j < i * .4 else math.sin((i * -.5 + j * .9) * 1.9); px[int(x + i), int(y + j)] = tone(R_, 0 if d_ > r - .7 else 3.3 - (i + j * 1.3) / r * 1.1 + band * .7)


def kitchen(f=0):
    """Kettle's Galley: the chimney is a kettle, and it is never off the fire. f 1: closed."""
    random.seed(91); CW = 194; G = 170; m = 84; begin(CW, G + 10); q = Body(16, 152, G - 2, 1, [44], 26, 1); steam = not f
    # the kettle on its brick hearth, behind the ridge
    x, y = 132, q.eave - 34; b(x - 15, y - 14, 30, 44, OAK[0]); Face((x - 14, y - 14), (1, 0), (0, 1)).paint(28, 44, rubble(['2c0f0e', '5a221a', '7e3524', '9c4c32', 'b86a48', 'd29068', 'e8b890'], 28, 44, .2, 4, 5))
    C_ = ['1a2c38', '27485a', '3a6c84', '5a94aa', '8cc0cc', 'd4f0f0']; px = kit.im.load(); cy = y - 32
    for j in range(-22, 20):
        for i in range(-29, 30):
            d_ = (i / 28) ** 2 + (j / 20) ** 2
            if d_ <= 1: k = 3.2 - i / 28 * 1.3 - j / 20 * 1.1 + (noise(i / 3, j / 3, 4) - .5) * .6 + (1.5 if (i + 13) ** 2 / 40 + (j + 9) ** 2 / 14 < 1 else 0) - (1.8 if d_ > .92 else 0) - (1 if j in (5, 6) else 0); px[x + i, cy + j] = tone(C_, k)
    poly([(x + 22, cy + 2), (x + 42, cy - 15), (x + 47, cy - 11), (x + 27, cy + 12)], C_[0]); poly([(x + 23, cy + 3), (x + 42, cy - 13), (x + 45, cy - 10), (x + 27, cy + 10)], C_[3]); kit.d.arc((x - 22, cy - 44, x + 22, cy), 180, 360, fill='#' + C_[0], width=5); kit.d.arc((x - 21, cy - 43, x + 21, cy - 1), 185, 355, fill='#' + OAK[4], width=2)
    o(x, cy - 19, 13, 4, C_[0]); o(x, cy - 20, 12, 3, C_[4]); o(x, cy - 25, 3.4, 3.4, C_[0]); o(x, cy - 25, 2.4, 2.4, 'f0c860'); [ear(x + a, cy - 13, 15, 16, C_, s) for a, s in ((-17, -1), (17, 1))]
    [o(x + a, cy - 1, 4, 3.4 if f == 0 else 1, OAK[0]) for a in (-10, 8)]; [b(x + a - 1, cy - 3, 2, 2, 'ffffff') for a in (-10, 8)] if not f else None; nose(x - 1, cy + 3, .8)
    walls(q, 'cream', 'cream', seed=92); gable_roof(q, 42, 'red', 'cream', seed=93, over=7); iced(q, 93); ears(q, SHINGLE['red'], 30, 29, (.09, .56)); dormer(q, .30, roof='red'); sill = q.foot
    # the counter in the wall
    if f: b(98, sill - 31, 46, 26, OAK[0]); Face((99, sill - 30), (1, 0), (0, 1)).paint(44, 24, boards(OAK, 44, 24, 0, 6, True, 4)); beam(100, sill - 29, 142, sill - 8, 3); print_(121, sill - 18, 2.6, 'e8c080')
    else: shopwindow(100, sill - 31, 42, 20, ['f0e0b0', 'd87a3c', '8ab0c8', 'fff0d0', 'e8a05c']); guest(lambda: cats.peek(cats.CATS['s2']), 131, sill - 11)
    canopy_(95, sill - 43, 52, 'b8443a'); b(94, sill - 8, 54, 5, OAK[0]); b(94, sill - 8, 54, 3, OAK[4]); b(94, sill - 8, 54, 1, OAK[5])
    shopwindow(26, sill - 29, 30, 18, ['fff0d0', 'e8a05c', 'c86a4a']) if not f else window(34, sill - 28, 14, 16, False); door(m, sill, 20, 34, '8a3a2c'); flap(m, sill, '8a3a2c'); steps(m, sill, 26); nameboard(m - 26, q.eave - 6, 'KETTLE\'S' if False else 'GALLEY', face='5a1f1a'); sign(q.x0 - 2, q.eave + 5, kettle_sign, -1); lantern(m - 15, sill - 25); print_(m, sill - 23, 1.4, 'ffe08a')
    side_window(q, 0, not f); barrel(8, G + 2); sack(20, G + 3); pot(152, G + 3, 'ff9db0'); crate(158, G + 3, 18, 10, ['8ab0c8', 'd87a3c']); shade(m + 10, G + 2, 92, 7); finish('ph_kitchen-%d' % f, m, G)


def light_():
    """The Dry Lighthouse. Its lantern is a head with ears, and nobody has seen it lit for a long time; somebody sleeps on its gallery."""
    random.seed(95); CW = 118; G = 262; m = 56; begin(CW, G + 10); px = kit.im.load(); foot = G - 6; top = 112
    q = Body(74, 104, G - 2, 1, [30], 10, 1, foot=6); walls(q, 'cream', 'cream', seed=96, braces=False); gable_roof(q, 20, 'rust', 'cream', seed=97, over=4, sag=2); iced(q, 97, long=(2, 5), beads_=False); window(84, q.foot - 21, 9, 11)
    cover = rubble(ROCK, 90, foot - top, -.3, 7, 4); band = rubble(['3a1210', '6a221c', '943a2a', 'b85840', 'd07c5c', 'e4a484', 'f4ccb4'], 90, foot - top, 0, 7, 4)
    for y in range(top, foot):
        w = 21 + 13 * ((y - top) / (foot - top)) ** 1.5
        for i in range(int(-w) - 1, int(w) + 2):
            u = i / w
            if abs(u) > 1.03: continue
            t = (math.asin(max(-1, min(1, u))) / math.pi + .5) * 88; col = (band if ((y - top) // 27) % 2 else cover)(t, y - top); f = 1.12 - .52 * ((u + 1) / 2) ** 1.4 - (.3 if y - top < 6 else 0); px[m + i, y] = tuple(min(255, round(v * f)) for v in col[:3]) + (255,) if abs(u) <= .98 else tone(ROCK, 0)
    b(m - 38, foot - 1, 76, 8, ROCK[0]); Face((m - 37, foot), (1, 0), (0, 1)).paint(74, 6, rubble(ROCK, 74, 6, 0, 5, 8)); [window(m - 4 + a, y, 8, 12, True, arch=True, sill=False) for a, y in ((-6, 206), (4, 172), (-4, 140))]
    # gallery
    for i in range(-31, 32, 8): beam(m + i * .7, top + 13, m + i, top + 2, 3)
    b(m - 35, top - 3, 70, 8, OAK[0]); Face((m - 34, top - 2), (1, 0), (0, 1)).paint(68, 6, boards(OAK, 68, 6, 0, 5, False, 3)); b(m - 34, top - 2, 68, 1, OAK[5])
    # the lantern room: glass between posts, with a pair of eyes in it that are shut
    b(m - 22, top - 42, 44, 40, OAK[0]); leaded(m - 20, top - 40, 40, 37, False, mesh=6); [beam(m + a, top - 42, m + a, top - 2, 3) for a in (-21, -7, 7, 21)]
    for s in (-1, 1): kit.d.arc((m + s * 13 - 6, top - 28, m + s * 13 + 6, top - 18), 15, 165, fill='#' + OAK[0], width=2)
    nose(m, top - 20, .9); R_ = SHINGLE['rust']; roof_ = shingles(R_, 60, 26, 0, 4, 5)
    for j in range(27):
        k = 28 * (.42 + .58 * (j / 26) ** .7)
        for i in range(-int(k), int(k) + 1): col = roof_((i / k * .5 + .5) * 56, min(25, j)); f = 1.1 - .42 * (i / k * .5 + .5); px[m + i, top - 66 + j + round(2 * (1 - (i / k) ** 2))] = tuple(min(255, round(v * f)) for v in col[:3]) + (255,)
    b(m - 30, top - 40, 60, 3, OAK[0]); b(m - 30, top - 40, 60, 2, OAK[4]); [ear(m + a, top - 56, 23, 27, R_, s) for a, s in ((-17, -1), (17, 1))]; vane(m, top - 64, 20)
    for i in range(-32, 33, 8): b(m + i, top - 14, 2, 13, OAK[1]); b(m + i, top - 14, 1, 13, OAK[4])
    b(m - 34, top - 15, 68, 3, OAK[0]); b(m - 34, top - 15, 68, 2, OAK[4])
    door(m, foot, 20, 32, '3f5488'); flap(m, foot, '3f5488'); steps(m, foot + 1, 26); lantern(m - 15, foot - 24); print_(m, foot - 21, 1.4, 'ffe08a'); ivy(m + 25, foot, 58, 8, ('ffffff', 'ffd2d8')); bush(12, G + 2, 7, ['ffffff', 'ffd45c']); shade(m + 8, G + 2, 56, 7); finish('ph_light', m, G)


def everything():
    faces(); [loaf(f) for f in range(3)]; [condo(f) for f in range(3)]; [box(f) for f in range(2)]; boats(); tally(); exchange(); loft(); kitchen(0); kitchen(1); light_()


def look(path, names=None, wide=1500, back='#5f8a42', k=2):
    names = names or [n for n in kit.parts if not n.endswith(('-1', '-2'))]; im = Image.new('RGB', (wide, 4000), back); x = y = 6; row = 0
    for n in names:
        p = kit.parts[n][0]; p = p.resize((p.width * k, p.height * k), 0)
        if x + p.width > wide: x = 6; y += row + 8; row = 0
        im.paste(p, (x, y), p); x += p.width + 8; row = max(row, p.height)
    im.crop((0, 0, wide, y + row + 6)).save(path); print(path)


if __name__ == '__main__': everything(); look(sys.argv[1] if len(sys.argv) > 1 else 'paw_houses.png', sys.argv[2:])
