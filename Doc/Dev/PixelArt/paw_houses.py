"""What makes a house a cat in Pawprint Harbor: ears, eyes that blink, a nose, whiskers, a chimney that is a tail, a flap in the door, signs, and the
guests in its windows. In the line and the tones of the main town (tudor.py). The houses themselves are in paw_cakes.py and paw_sweets.py.
"""
import math, random, sys
from PIL import Image, ImageDraw
from clay import noise
from tudor import *
from tudor import GLOW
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


# ---- nets, wool, and a sheet to look at -------------------------------------------------------------------------------------------------------
def net(x0, y0, x1, y1, deep, col='b8a47c'):
    """A net hung out to dry, with floats of cork."""
    n = 11; at = lambda i, j: (x0 + (x1 - x0) * i / n + math.sin(j * .9 + i) * .6, y0 + (y1 - y0) * i / n + deep * (.35 + .65 * math.sin(math.pi * i / n)) * j / 6)
    for i in range(n + 1): l([at(i, j) for j in range(7)], dark(col, .35))
    for j in range(7): l([at(i, j) for i in range(n + 1)], col)
    for i in range(0, n + 1, 2): x, y = at(i, 6); o(x, y, 1.8, 1.8, '6a3018'); b(x - 1, y - 1, 1, 1, 'e89a5a')


def ball_(x, y, r, col):
    """Wool, wound."""
    px = kit.im.load(); R_ = [dark(col, .7), dark(col, .45), dark(col, .2), col, light(col, .3), light(col, .6)]
    for j in range(int(-r) - 1, int(r) + 2):
        for i in range(int(-r) - 1, int(r) + 2):
            d_ = math.hypot(i, j)
            if d_ > r + .3 or not (0 <= x + i < kit.im.width and 0 <= y + j < kit.im.height): continue
            band = math.sin((i * .8 + j * .5) * 1.9) if j < i * .4 else math.sin((i * -.5 + j * .9) * 1.9); px[int(x + i), int(y + j)] = tone(R_, 0 if d_ > r - .7 else 3.3 - (i + j * 1.3) / r * 1.1 + band * .7)


def look(path, names=None, wide=1500, back='#5f8a42', k=2):
    names = names or [n for n in kit.parts if not n.endswith(('-1', '-2'))]; im = Image.new('RGB', (wide, 4000), back); x = y = 6; row = 0
    for n in names:
        p = kit.parts[n][0]; p = p.resize((p.width * k, p.height * k), 0)
        if x + p.width > wide: x = 6; y += row + 8; row = 0
        im.paste(p, (x, y), p); x += p.width + 8; row = max(row, p.height)
    im.crop((0, 0, wide, y + row + 6)).save(path); print(path)
