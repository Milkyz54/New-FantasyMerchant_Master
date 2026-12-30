"""The people of Pearlmere, drawn with the same hand as the people of the town (folk.py: the same heads, faces, hair and arms, the same
flat shades and no outline), only that they have tails. Owner 2026-12-29: "like the NPCs in town, but mermaids, because they are cute".

    mer_<name>-0..5   six frames in which hair, frill and tail never stand still
    mer_<name>_calm, _glad, _sad   the first frame with another face, for blinking and for the talk box
    fin_<name>-0..3   the citizens who are fish from head to tail

Coordinates are folk.py's (a face looks to the right, x 17 is the middle, shoulders at y 28); a tail ends at about y 52 and the shadow lies at 55.
Run from this folder with Pillow installed:  python3 merfolk.py [names]   shows them;   python3 merfolk.py pack   writes Merfolk.png and .txt
"""
import math, os, sys, tempfile
from PIL import Image
import folk, kit
from folk import E, GOLD, P, Q, SKIN, tones
from kit import mix

OX, OY, WIDE, HIGH, GROUND = 13, 17, 62, 76, 55
PINK, WHITE, SEA = 'ffb0b8', 'f4ecf4', '58b8d8'
_part, _dot = folk.part, folk.dot


def part(pix, ramp, base=3.0, du=1.2, dv=1.1, more=None, rim=True, line=True):
    _part({(x + OX, y + OY) for x, y in pix}, ramp, base, du, dv, (lambda x, y: more(x - OX, y - OY)) if more else None, rim, line)


folk.part = part; folk.dot = dot = lambda x, y, col, w=1, h=1: _dot(x + OX, y + OY, col, w, h)
shape = folk.shape
move = folk.move
wave = lambda t, late=0.0: math.sin(t * math.tau - late)


def run(*pts, n=8):
    """A soft limb through points (x, y, radius)."""
    q = [pts[0], *pts, pts[-1]]; out = set()
    for a, b_, c, d in zip(q, q[1:], q[2:], q[3:]):
        for i in range(n + 1): t = i / n; x, y, r = (.5 * (2 * v + (w - u) * t + (2 * u - 5 * v + 4 * w - z) * t * t + (3 * v - u - 3 * w + z) * t ** 3) for u, v, w, z in zip(a, b_, c, d)); out |= E(x, y, max(.6, r), max(.6, r))
    return out


# ---- what makes them merfolk ----------------------------------------------------------------------------------------------------------------
def fluke(x, y, fin, rim, s=0.0, k=1.0):
    """The fin at the end of the tail: two wings with a notch between them, light along the edge that trails."""
    up = P(*[(x + a * k, y + e * k - s * a / 8) for a, e in ((-1, -1), (1, -4.5), (4, -8.5), (8.5, -11.5), (13, -12.5), (14.6, -11.4), (13.6, -7.6), (11, -4), (8, -1.6), (5.4, 0), (2, 1))])
    low = P(*[(x + a * k, y + e * k - s * a / 8) for a, e in ((-1, 0), (2, 2.6), (6, 5.2), (10.5, 6.8), (14.4, 6.6), (15.4, 5.2), (13.4, 2.4), (10, .2), (5.4, -.6), (2, -1))])
    ray = lambda a, e: 1.0 if int(math.degrees(math.atan2(e - y, a - x + 3)) + 180) % 17 < 6 else -.3
    for pix, base, d in ((low, 2.6, -1), (up, 3.2, 1)):
        shape(pix, fin, base, .5, .7, ray); edge = {(a, e) for a, e in pix if a > x + 4 and ((a + 2, e + d) not in pix or (a + 1, e + 2 * d) not in pix)}; shape(edge, rim, base + .7, .4, .4, ray)


def tail(t, col, end, fin, rim, k=1.0, scales=True):
    a, b_, c = wave(t), wave(t, 1.1), wave(t, 2.1); pts = ((17, 34, 6.0), (16.4 - .5 * a, 38, 5.7), (16.6 - .9 * b_, 42, 4.5), (18.8 - .7 * b_, 45.6, 3.2), (22.4 + .5 * c, 48, 2.1), (26 + .8 * c, 48.6, 1.4)); pix = run(*pts)
    fluke(25.4 + .8 * c, 48.6, fin, rim, 1.8 * c, k)
    glint = (lambda x, y: 1.15 if y > 35 and (x + (y // 2 % 2) * 2) % 4 == 0 and y % 2 == 0 else -.25) if scales else None; shape(pix, col, 3.1, 1.3, .3, glint)
    low = {(x, y) for x, y in pix if y > 43 + (1 if x % 4 < 2 else 0)}; shape(low, end, 3.2, 1.0, .5, glint)


def frill(t, col, rim, wide=0, long=0):
    """A short skirt like the edge of a jellyfish, held by pearls."""
    s = wave(t, .6); pix = P((11, 33), (23, 33), (26 + wide + s, 38 + long), (23 + s, 40 + long), (20 + s * .6, 38 + long), (17 + s * .5, 41 + long), (14 + s * .5, 38 + long), (11 + s * .6, 40 + long), (8 - wide + s * .5, 38 + long)); fold = lambda x, y: .8 * math.sin(x * 1.45 + 1)
    shape(pix, col, 3.3, 1.1, .7, fold); low = {(x, y) for x, y in pix if (x, y + 1) not in pix or (x, y + 2) not in pix}; shape(low, rim, 4.0, .6, .3)
    for i in range(6): dot(12 + i * 2, 33 + (1 if 0 < i < 5 else 0), ('fffaf4', 'e8d8e8')[i % 2])


def ear(fin, rim, dy, big=1.0):
    """An ear like a small fan."""
    near = P((10, 22), (7, 15), (4.6, 17.6), (.6, 16.4), (1.4, 20), (-2, 21.6), (1, 23.6), (-.6, 26.6), (3.6, 26), (6, 28.4), (10, 27)); ray = lambda x, y: .9 if int(math.degrees(math.atan2(y - 25 - dy, x - 12)) + 180) % 20 < 8 else -.3
    shape(move(near, 0, dy), fin, 3.4, .9, .9, ray); shape(move({(x, y) for x, y in near if math.hypot(x - 10, y - 24) > 7.6}, 0, dy), rim, 4.0, .4, .4, ray)
    far = P((26, 20), (29, 16.6), (30, 18.4), (32.4, 18.6), (31.4, 21), (33, 23), (30.6, 23.6), (30, 26), (26, 25)); shape(move(far, 0, dy), fin, 2.7, .8, .8, lambda x, y: .8 if (y - dy) % 3 == 0 else -.2); shape(move({(x, y) for x, y in far if x > 30}, 0, dy), rim, 3.2, .4, .4)
    dot(8, 28 + dy, 'fffaf4', 2, 2); dot(8, 29 + dy, 'd8c8dc', 2, 1)


def drift(t, hair, dy, long=0, tips=None, wide=0):
    """Hair that is on its way somewhere: from the back of the head down past the hips, waving."""
    s = lambda y, k: k * wave(t, y * .16) * max(0, y - 20) / 16; low = 41 + long; pix = set(E(14, 19, 10.8, 10))
    for y in range(18, low + 1):
        u = (y - 18) / (low - 18); left = 3.4 - 4.6 * math.sin(u * 1.75) - wide * u + s(y, 1.7) + 1.1 * math.sin(y * .62 + 1); right = 23.4 - 15.5 * u ** 1.25 + s(y, 1.7) + 1.1 * math.sin(y * .62)
        if u > .80: m = (u - .80) / .20; mid = left + (right - left) * .35; left += (mid - left) * m; right += (mid - right) * m
        pix |= {(x, y) for x in range(math.floor(left), math.ceil(right) + 1)}
    pix |= run((3 + s(26, 1.5), 25, 2.4), (-.5 + s(31, 2.0), 31, 2.4), (-3.4 + s(36, 2.4), 36.5 + long * .5, 1.8), (-7 + s(38, 2.8), 38 + long * .5, .7)); pix = move(pix, 0, dy)
    lock = lambda x, y: .95 * math.sin(x * 1.25 + y * .22) + .3 * math.sin(x * 2.9 - y * .1); shape(pix, hair, 2.3, .9, .5, lock)
    if tips: shape({(x, y) for x, y in pix if y > low - 9 + dy + (x % 3) - (6 if x < 0 else 0)}, tips, 2.9, .8, .4, lock)


def scallop(x, y, r, col, trim=None, dy=0):
    """A shell, open side up."""
    pix = {(a, e) for a, e in E(x, y, r, r) if e <= y + r * .35} | P((x - r * .4, y), (x + r * .4, y), (x + r * .25, y + r * .8), (x - r * .25, y + r * .8)); shape(move(pix, 0, dy), col, 3.7, .9, .9, lambda a, e: .9 if round(a - x) % 2 == 0 else -.6)
    if trim: dot(round(x) - 1, round(y + r * .5) + dy, trim, 2, 2)


def pearl(x, y, big=False):
    if big: shape(E(x + .5, y + .5, 1.6, 1.6), ['6a5a88', 'a898c0', 'd8cce0', 'f4ecf4', 'ffffff', 'ffffff'], 3.6); dot(round(x), round(y), 'ffffff')
    else: dot(x, y, 'fffaf4'); dot(x + 1, y + 1, 'b8a8cc')


def star(x, y, col='ffd060', dy=0):
    c = tones(col); [dot(x + a, y + e + dy, c[k], w, h) for a, e, w, h, k in ((2, 0, 1, 2, 4), (0, 2, 5, 1, 3), (1, 3, 3, 1, 3), (0, 4, 2, 1, 2), (3, 4, 2, 1, 2))]; dot(x + 2, y + 2 + dy, 'fff6d0')


def coral(x, y, way, col='ff7a78', dy=0, k=1.0):
    """A twig of coral: a stem and two arms, with light tips."""
    c = tones(col)
    for (a, e), (u, v) in (((0, 0), (way * 3, -7)), ((way * 1.4, -3), (way * 5.4, -4.6)), ((way * 2.2, -5), (-way * .4, -8.6))):
        n = 8
        for i in range(n + 1): q = i / n; X, Y = round(x + (a + (u - a) * q) * k), round(y + (e + (v - e) * q) * k) + dy; dot(X, Y, c[2 if way > 0 else 3], 2, 1); dot(X, Y, c[4] if i > n - 2 else c[3])


def chain(x0, x1, y, dy, sag=1): [dot(x, y + dy + round(sag * math.sin((x - x0) / (x1 - x0) * math.pi)), 'fffaf4' if (x - x0) % 2 == 0 else 'cdbcd8') for x in range(x0, x1 + 1)]


# ---- head and hands of each ------------------------------------------------------------------------------------------------------------------
def crown(dy):
    """The Queen's: a ring of gold and pearls, a great open shell in the middle, coral on both sides."""
    coral(5, 11, -1, 'ff8078', dy, 1.3); coral(25, 11, 1, 'f0606e', dy, 1.3); m = lambda q: move(q, 0, dy)
    for a in (9, 22): shape(m(P((a - 2.4, 13), (a, 4), (a + 2.4, 13))), GOLD, 3.6); pearl(a - .5, 2 + dy, True)
    at = lambda b_, r: (15.5 + math.cos(math.radians(-90 + b_)) * r, 13 + math.sin(math.radians(-90 + b_)) * r); lobes = [(-56 + i * 16) for i in range(8)]
    pix = P((14, 13), *[at(-58 + i * 4, 12.2 + 1.5 * abs(math.sin(math.radians((-58 + i * 4 + 58) * 180 / 16.6)))) for i in range(30)], (17, 13)); ray = lambda a, e: 1.1 if int(math.degrees(math.atan2(e - dy - 13, a - 15.5)) + 90 + 64) % 17 < 9 else -.6
    shape(m(pix), 'ff92ac', 3.6, .9, .7, ray); shape(m({(a, e) for a, e in pix if math.hypot(a - 15.5, e - 13) > 10.2}), 'ffe2d2', 4.1, .5, .4, ray)
    for i, b_ in enumerate((-50, -33, -16, 0, 16, 33, 50)): X, Y = at(b_, 15.4); dot(round(X), round(Y) + dy, 'ffd860' if i % 2 else 'fffaf4', 1 + (i == 3), 1 + (i == 3))
    shape(m(Q(6, 11, 20, 3)), GOLD, 3.5, 1.4, 0, None, False); chain(7, 25, 13, dy, 1); shape(m(E(15.6, 10.6, 3.0, 3.0)), GOLD, 3.8); shape(m(E(15.6, 10.6, 1.9, 2.1)), '3fa8e8', 3.8); dot(15, 9 + dy, 'e8fcff')


def tiara(dy):
    shape(move(Q(6, 12, 20, 2), 0, dy), GOLD, 3.8, 1.2, 0, None, False)
    for x, r, c in ((8.5, 2.8, 'a8e0f8'), (23, 2.8, '8ccaf0'), (15.5, 4.0, 'd0f2ff')): scallop(x, 11.5 - (r > 3), r, c, None, dy)
    pearl(12, 11 + dy); pearl(19, 11 + dy); pearl(15, 11 + dy, True); star(24, 13, 'ffd060', dy)


def moon(dy):
    shape(move(Q(6, 13, 20, 2), 0, dy), GOLD, 3.8, 1.2, 0, None, False); c = E(16, 7, 5.2, 5.2) - E(16, 4.8, 4.4, 4.6); shape(move(c, 0, dy), GOLD, 4.0, .8, .4); pearl(15, 5 + dy, True)
    for x in (8, 11, 21, 24): pearl(x, 13 + dy)
    for x, y in ((7, 17), (6, 21)): dot(x, y + dy, 'ffe890'); dot(x - 1, y + dy, 'c89440'); dot(x + 1, y + dy, 'c89440'); dot(x, y - 1 + dy, 'c89440'); dot(x, y + 1 + dy, 'c89440')


def imp(dy): coral(6, 12, -1, 'ff8a78', dy, .9); star(8, 10, 'ffd860', dy); star(21, 9, 'ffa0b8', dy)


def shell_cap(dy):
    """The baker's: a white shell where others have a chef's hat, and a red band."""
    fan = {(a, e) for a, e in E(15.5, 9, 12, 11) if e <= 12}; ang = lambda a, e: math.degrees(math.atan2(e - 17, a - 15.5)) + 180; shape(move({(a, e) for a, e in fan if ((a - 15.5) / 12) ** 2 + ((e - 9) / 11) ** 2 < (1 if int(ang(a, e)) % 22 < 15 else .84)}, 0, dy), 'fdf4ea', 3.7, 1.2, 1.0, lambda a, e: .6 if int(ang(a, e - dy)) % 22 < 9 else -.8); shape(move(Q(5, 12, 21, 3), 0, dy), 'f07068', 3.4, 1.4, 0, None, False); dot(7, 13 + dy, 'ffd0c0', 6, 1); scallop(23, 13.4, 2.2, 'ffd8a0', None, dy)


def helmet(dy):
    m = lambda q: move(q, 0, dy); shape(m(P((13, 6), (9, 0), (3, -2), (5, 2), (0, 3), (3, 7), (-1, 10), (4, 12), (10, 10))), '38b8b0', 3.4, .8, .9, lambda x, y: 1.0 if (x + y) % 4 == 0 else -.2)
    shape(m(E(15, 14, 11.6, 9.4) - E(19, 23, 9.4, 7.6)), ['1a3044', '3a6a80', '64a0b0', '96ccd0', 'd0f0ec', 'ffffff'], 3.2, 1.6, 1.2, lambda x, y: .9 if (x - 3) % 5 == 0 else -.1); shape(m(Q(7, 15, 19, 2)), GOLD, 3.6, 1.4, 0, None, False); scallop(16.5, 13.4, 3.0, 'ffd070', None, dy); dot(16, 14 + dy, '3fa8e8', 2, 2); dot(16, 14 + dy, 'd8fbff')


def nightcap(dy):
    """The lamplighter's cap falls over his shoulder and ends in a pearl."""
    m = lambda q: move(q, 0, dy); shape(m(P((5, 15), (6, 8), (12, 4), (20, 6), (26, 14), (15, 14))), '4a62a8', 3.2, 1.3, 1.0, lambda x, y: .9 if (y - x // 3) % 5 == 0 else 0); shape(m(run((10, 7, 4.4), (3, 7, 4.0), (-2, 12, 3.2), (-3.4, 19, 2.2), n=10)), '4a62a8', 3.0, 1.1, .8, lambda x, y: .9 if (y - x // 3) % 5 == 0 else 0); shape(m(Q(5, 13, 21, 3)), 'e8dcc8', 3.6, 1.3, 0, None, False); pearl(-5, 20 + dy, True)


def wreath(dy):
    """Kelp leaves and sea flowers."""
    for x, y, u, v in ((7, 13, -5, -4), (10, 10, -3, -6), (14, 8, -1, -6), (19, 8, 2, -6), (23, 10, 4, -5), (26, 13, 5, -3)): shape(move(run((x, y, 1.2), (x + u * .5, y + v * .5, 1.9), (x + u, y + v, .7)), 0, dy), '6abf5a' if x % 2 else '8cd06a', 3.6, .8, .8)
    for x, y, c in ((7, 13, 'ff9ab8'), (11, 11, 'ffe08a'), (15, 10, 'ff8a9a'), (19, 11, 'd0a8ff'), (23, 13, 'ffe08a')): q = tones(c); dot(x - 1, y + dy, q[3], 3, 1); dot(x, y - 1 + dy, q[4], 1, 3); dot(x, y + dy, 'fff8c8')


def staff(dy, kind):
    """Long things stand in the far hand (x 28), the others hang from the near one (x 10, y 36)."""
    if kind == 'sceptre': folk_line((29, 14), (29, 50), 'd8a040', 2); shape(move(E(29.5, 9.5, 4.2, 4.2), 0, dy), 'f0dcf4', 4.0, 1.2, 1.2); dot(27, 7 + dy, 'ffffff', 2, 2); shape(move(P((24, 13), (35, 13), (32, 17), (27, 17)), 0, dy), GOLD, 3.6); [dot(x, 4 + dy - (x == 29), 'ffe08a', 1, 2) for x in (25, 29, 33)]
    if kind == 'trident':
        folk_line((30, 10), (30, 51), '9a6a42', 2)
        for x in (26, 30, 34): dot(x, 1 + dy, 'e8f8ff', 1, 9); dot(x + 1, 1 + dy, '88a8c0', 1, 9); dot(x, -1 + dy - (x == 30), 'ffffff', 1, 2)
        dot(26, 9 + dy, 'b8d4e0', 10, 2); dot(28, 11 + dy, 'e8b040', 6, 2); dot(28, 11 + dy, 'fff0b0', 3, 1); dot(29, 14 + dy, '48c0b8', 4, 1); dot(33, 14 + dy, '48c0b8', 1, 4)
    if kind == 'lamp': folk_line((29, 4), (29, 51), '9a6a42', 2); dot(29, 3 + dy, 'e8b040', 7, 1); dot(29, 4 + dy, 'fff0b0', 2, 1); dot(35, 4 + dy, 'e8b040', 1, 2); glass(35, 11, dy)
    if kind == 'kelp':
        for i, (a, h, c) in enumerate(((25, 17, '3f9a5a'), (29, 23, '8cd06a'), (34, 19, '2f8a72'))): shape(move(run((27, 38, 1.0), (a, 33, 1.8), (a - 1 + i, 38 - h * .8, 1.8), (a + i, 38 - h, .7)), 0, dy), c, 3.4, .8, .7)
        dot(25, 34 + dy, 'f07068', 5, 2)
    if kind == 'lantern': dot(9, 37 + dy, 'e8b040', 2, 2); glass(9.5, 43, dy)
    if kind == 'horn':                                                     # a conch, held in both hands
        shape(move(run((5, 37.6, .8), (8, 37, 1.8), (12, 36.4, 2.8), (16, 36, 3.6)), 0, dy), 'f8dcb0', 3.7, .8, 1.0, lambda x, y: 1.0 if x % 4 < 2 else -.5); shape(move(E(19.4, 35.6, 2.6, 4.8), 0, dy), 'ffe8cc', 3.8, .8, .8); shape(move(E(20, 35.6, 1.5, 3.4), 0, dy), 'e87888', 2.6, .5, .8); dot(9, 34 + dy, 'e8b040', 1, 6); dot(14, 33 + dy, 'e8b040', 1, 7)
    if kind == 'bread':
        shape(move(P((3, 36), (19, 36), (17, 42), (5, 42)), 0, dy), 'd89a50', 3.1, 1.0, .8, lambda x, y: .8 * ((x + y) % 2)); dot(3, 35 + dy, 'f4c878', 17, 1)
        for x, c in ((6, 'f4b860'), (11, 'ffcc80'), (16, 'e8a050')): shape(move(E(x, 34, 3.0, 2.6), 0, dy), c, 3.8); [dot(x + a, 32 + dy + abs(a), 'fff0c0') for a in (-1, 1)]
    if kind == 'book': shape(move(P((3, 33), (13, 31), (14, 40), (4, 42)), 0, dy), 'b8405a', 3.3); shape(move(P((4, 33), (12, 32), (12, 34), (4, 35)), 0, dy), 'fff6e0', 3.9); dot(6, 37 + dy, 'e8b040', 5, 1)
    if kind == 'harp':
        shape(move(run((4, 42, 1.8), (2, 33, 1.8), (5, 25, 2.0), (12, 25, 1.7), (13, 29, 1.4)), 0, dy) | move(run((4, 42, 1.6), (9, 39, 1.4), (13, 30, 1.2)), 0, dy), GOLD, 3.6)
        for x, y0, y1 in ((6, 28, 40), (8, 27, 38), (10, 27, 35)): dot(x, y0 + dy, 'fff8e0', 1, y1 - y0)


def folk_line(a, b_, col, w=1):
    c = tones(col); n = 40; [dot(round(a[0] + (b_[0] - a[0]) * i / n), round(a[1] + (b_[1] - a[1]) * i / n), c[3]) for i in range(n + 1)]
    if w > 1: [dot(round(a[0] + (b_[0] - a[0]) * i / n) + 1, round(a[1] + (b_[1] - a[1]) * i / n), c[1]) for i in range(n + 1)]


def glass(x, y, dy, c='ffd070'):
    """A bell of glass with a light asleep in it."""
    shape(move(E(x, y, 3.8, 4.4), 0, dy), c, 4.0, .9, .9); shape(move(E(x, y + .6, 2.0, 2.6), 0, dy), 'fff4c0', 4.6, .4, .4); X = round(x); dot(X - 2, round(y - 5) + dy, 'e8b040', 5, 1); dot(X - 1, round(y - 6) + dy, 'f9d56c', 3, 1); dot(X - 2, round(y + 4) + dy, 'c2822a', 5, 1)


def snail(dy):
    """A small snail that lives on the head and is glad of it."""
    m = lambda q: move(q, 0, dy); shape(m(run((8, 8.6, 1.6), (14, 9, 2.0), (21, 8.6, 1.6), (23.6, 5, 1.2))), 'f4d8a8', 3.6); shape(m(E(14, 4, 5.2, 5.0)), 'e8806a', 3.5, 1.1, 1.0, lambda x, y: .9 if int(math.hypot(x - 14, y - 4 - dy) * 1.0 + math.atan2(y - 4 - dy, x - 14) / math.tau * 2.4) % 2 else -.5); dot(24, 1 + dy, 'f4d8a8', 1, 3); dot(22, 2 + dy, 'f4d8a8', 1, 2); dot(24, dy, '3a2030'); dot(22, 1 + dy, '3a2030')
def bow(dy):
    m = lambda q: move(q, 0, dy); shape(m(P((8, 9), (1, 5), (2, 12))), 'ff8aa8', 3.6); shape(m(P((8, 9), (14, 4), (14, 11))), 'ff8aa8', 3.0); dot(7, 8 + dy, 'ffd0dc', 2, 3); chain(12, 25, 13, dy, 1)
def urchin(dy):
    [folk_line((15.5, 10 + dy), (15.5 + math.cos(a) * 11, 10 + dy + math.sin(a) * 9), '7a4ab8') for a in (math.radians(180 + i * 18) for i in range(11))]; shape(move({(x, y) for x, y in E(15.5, 12, 10, 7) if y < 14}, 0, dy), '9a6ad8', 3.3, 1.4, 1.2, lambda x, y: .8 if (x + y) % 3 == 0 else 0); shape(move(Q(6, 12, 20, 2), 0, dy), 'ffd8f0', 3.6, 1.2, 0, None, False)
def sailor(dy): folk.headgear('cap', '3a5a9a', dy); dot(13, 12 + dy, 'e8b040', 5, 1)
def pins(dy): star(6, 11, 'ffb0c8', dy); star(22, 9, 'fff0a0', dy); pearl(12, 9 + dy); pearl(16, 8 + dy)
def ribbon(dy): folk.headgear('band', 'ffd070', dy)


def mer(name, skin=0, hair='2f8fd0', tips=None, style='long', eyes='2f9fd8', top='f4ecf4', col='3a8ee0', end=None, fin='5cc4f0', rim='c8f6f2', hat=None, carry=None, beard=None, lady=True, long=0, armor=False, apron=None, scarf=None, sleeve=None, small=0, brow=None, build=None, blind=False):
    """One of the merfolk, in six frames and three more faces."""
    s = SKIN[skin]; end = end or fin; poses = [(f'-{f}', f / 6, None) for f in range(6)] + [('_calm', 0, 'calm'), ('_glad', 0, 'glad'), ('_sad', 0, 'sad')]
    for tag, t, mood in poses:
        kit.begin(WIDE, HIGH); dy = round(1.0 * wave(t) - .2); m = lambda q: move(q, 0, dy); sw = wave(t, .8); _shade(13 - small)
        if style in ('long', 'wavy', 'half', 'braid'): drift(t, hair, dy, long, tips)
        elif style in ('pony', 'bun'): folk.back_hair(style, hair, dy, round(sw))
        elif style == 'loose': drift(t, hair, dy, -12, tips, 1)
        tail_dy(t, dy, col, end, fin, rim)
        shape(m(P((22, 29), (25, 30), (26.5 - sw * .5, 36), (23.5 - sw * .5, 36))), s if not armor else 'a8c8d8', 2.4); shape(m(E(25 - sw * .5, 36.5, 2, 2)), s, 2.6)
        frill_dy(t, dy, fin if not armor else rim, rim)
        fold = lambda x, y: .7 * math.sin(x * 1.45 + 1); shape(m(P((12, 28), (22, 28), (22.5, 34), (11.5, 34))), top if not armor else ['1a3044', '3a6a80', '64a0b0', '96ccd0', 'd0f0ec', 'ffffff'], 3.3, 1.2, .8, fold if not armor else (lambda x, y: .9 if (x + y // 2 * 2) % 4 == 0 else -.2))
        if apron: shape(m(P((13, 30), (21, 30), (22, 38), (12, 38))), apron, 3.6, 1.0, .8, fold); dot(12, 33 + dy, 'f07068', 11, 1)
        if armor: shape(m(Q(16, 28, 3, 6)), GOLD, 3.6, 1.0, .3, None, False)
        if carry in ('lantern', 'harp'): staff(dy, carry)
        n = -sw * .6; shape(m(P((9, 30), (12.6, 30), (12 + n, 36), (8.4 + n, 36))), s if not sleeve else sleeve, 3.4, 1.1, .8); shape(m(E(10 + n, 36.5, 2.4, 2.2)), s, 3.4)
        if armor: shape(m(E(10.5, 30, 3.8, 3)), ['1a3044', '3a6a80', '64a0b0', '96ccd0', 'd0f0ec', 'ffffff'], 3.8); shape(m(E(23.5, 30, 3, 2.6)), ['1a3044', '3a6a80', '64a0b0', '96ccd0', 'd0f0ec', 'ffffff'], 2.8); dot(8, 32 + dy, GOLD[3], 5, 1)
        elif not sleeve: shape(m(E(11, 30, 3.2, 2.5)), top, 3.7); shape(m(E(23, 30, 2.6, 2.3)), top, 2.8)
        dot(8 + round(n), 34 + dy, 'fffaf4'); dot(10 + round(n), 34 + dy, 'fffaf4')
        if carry in ('horn', 'bread', 'book'): staff(dy, carry)
        if carry == 'horn': shape(m(E(10, 38.4, 2.2, 2.0)), s, 3.6)
        if scarf: shape(m(P((11, 27), (23, 27), (24, 30), (18, 32), (10, 30))), scarf, 3.2, 1.2, .8); shape(m(P((11, 29), (6 - sw, 34), (9 - sw, 36), (14, 31))), scarf, 3.0)
        elif not armor: chain(13, 21, 28, dy, 1.4); scallop(17, 31.2, 1.9, 'ffb8c0' if top != 'ffb8c0' else 'fff0e0', None, dy)
        folk.face(s, eyes, dy, brow or (hair if isinstance(hair, str) else '402020'), beard, style == 'bald', 'calm' if mood == 'sad' or blind and mood is None else mood, lady, build)
        if mood == 'sad': dot(14, 24 + dy, '9ae4ff', 1, 3); dot(14, 24 + dy, 'e8fbff'); dot(22, 24 + dy, '9ae4ff', 1, 2); dot(18, 28 + dy, mix(s[1], '9a3a30', .6), 3, 1); dot(17, 29 + dy, mix(s[1], '9a3a30', .3))
        folk.front_hair('long' if style in ('half', 'wavy', 'braid', 'loose') else style, hair, dy)
        if style in ('long', 'wavy', 'half', 'loose', 'braid'): shape(m(run((6, 24, 2.4), (5.4 + sw * .4, 30, 2.3), (4.6 + sw * .8, 36, 1.4))), tips or hair, 3.2, .8, .6, lambda x, y: .6 * math.sin(x * 1.9))
        ear(fin, rim, dy)
        if carry in ('sceptre', 'trident', 'lamp', 'kelp'): staff(dy, carry); shape(m(E(28.6, 36, 2.2, 2.1)), s, 3.2)
        if hat: hat(dy)
        kit.keep(f'mer_{name}{tag}', 17 + OX, GROUND + OY)


def _shade(r):
    c = kit.im.load()
    for x, y in E(18, GROUND - 1, r, 2.4): c[x + OX, y + OY] = (12, 26, 58, 96)


def tail_dy(t, dy, col, end, fin, rim): shift(dy, lambda: tail(t, col, end, fin, rim))
def frill_dy(t, dy, col, rim): shift(dy, lambda: frill(t, col, rim))


def shift(dy, paint):
    global OY
    OY += dy
    try: paint()
    finally: OY -= dy


FOLK = {
    'nerissa': lambda: mer('nerissa', 0, '3a9ad8', 'a0ecf0', 'long', '2f8fd8', 'f6fbff', '3a7ae0', '5cc8e8', '5cc4f0', 'd4fbf4', tiara, long=3),
    'maelis': lambda: mer('maelis', 0, 'f0a0c4', 'fbd8f4', 'wavy', 'a04cc0', 'fff0f8', 'b05ac8', 'f088b8', 'f08cc4', 'ffe0dc', crown, 'sceptre', long=5),
    'lune': lambda: mer('lune', 2, '6a5ac8', 'c0b4ff', 'long', '7a4ad0', 'dce0ff', '4a50b8', '7a90e8', '8a90f0', 'e8e8ff', moon, 'horn', long=3),
    'pip': lambda: mer('pip', 2, 'f08044', 'ffc46a', 'twin', '2f9a7a', 'fff0c4', '3aa890', '8ad890', '7cd8a4', 'f0fab8', imp, 'lantern', small=2),
    'galen': lambda: mer('galen', 0, '2f7a78', '6ac8b0', 'loose', '3a8a6a', '6a94a8', '2a7a90', '48b0b4', '48c0b8', 'c8f8e4', helmet, 'trident', lady=False, armor=True),
    'cowrie': lambda: mer('cowrie', 1, 'a86448', 'd89a68', 'bob', '8a5a2a', 'ffe8d0', 'e07860', 'ffac78', 'ff9a78', 'ffe4b8', shell_cap, 'bread', apron='fff6ea'),
    'murrow': lambda: mer('murrow', 0, 'd8dce0', 'f4f8fa', 'loose', '7a9ab0', '4a62a8', '4a6a98', '86aac4', '88b4cc', 'e0f4f4', nightcap, 'lamp', beard='eef0f2', lady=False, sleeve='4a62a8', blind=True),
    # those without a name, for the streets
    'c0': lambda: mer('c0', 1, 'e8c060', 'fff0b0', 'half', '3f8fb0', 'ffe0ec', 'e86a90', 'ffa0a8', 'ff9ab0', 'ffe4d8', pins),
    'c1': lambda: mer('c1', 3, '3a2a4a', '8a6ac0', 'loose', 'c07a28', 'ffd890', 'd88a3a', 'f0c060', 'f0b050', 'fff0b8', ribbon, lady=False, scarf='3f9a9a'),
    'c2': lambda: mer('c2', 0, 'ee8ab8', 'ffd0e8', 'twin', 'b050a0', 'fffaf0', '6ac0b8', 'b0e8d0', '90dcc8', 'f0fff0', bow, small=2),
    'c3': lambda: mer('c3', 2, '3f6fa8', '90c8f0', 'part', '3f7fc8', 'e8f0ff', '5a7ac0', '90b0e8', '7a9ae0', 'e0f0ff', sailor, lady=False, scarf='f0f4fa'),
    'c4': lambda: mer('c4', 2, 'c0c8d0', 'f0f4f8', 'bun', '7a6a9a', 'e0d0f0', '7a6aa8', 'b0a0d8', 'a890d0', 'e8e0fa', urchin, 'book'),
    'c5': lambda: mer('c5', 1, 'd86a4a', 'ffb080', 'curly', '4a8a4a', 'fff0d8', '4a9a60', 'a0d880', '80c878', 'f0f8c0', snail, small=1),
    'dulse': lambda: mer('dulse', 1, '6aa044', 'b4dc70', 'half', '5a8a2a', 'fff0d0', '3a9460', '90cc68', '80cc78', 'e8f8b0', wreath, 'kelp', long=2),
}


# ---- the citizens who are fish -------------------------------------------------------------------------------------------------------------------
def look(x, y, iris, mood=None, gap=7, lash='2a1430', mouth='a84a50', blush='ff8a9a', lady=False, big=False):
    """The eyes of the town's people, for a face without a nose: the near one from x to x + 4, the far one a gap further on."""
    t = tones(iris)
    if mood == 'glad':
        for a in (x, x + gap): dot(a, y + 2, lash); dot(a + 1, y + 1, lash, 2, 1); dot(a + 3, y + 2, lash)
    elif mood in ('calm', 'sad'):
        for a in (x, x + gap): dot(a, y + 1, lash); dot(a, y + 2, lash, 4, 1); dot(a + 3, y + 1, lash)
        if mood == 'sad': dot(x + 1, y + 3, '9ae4ff', 1, 3); dot(x + gap + 1, y + 3, '9ae4ff', 1, 2)
    else:
        for a in (x - (gap > 7), x + gap):                                      # round and wide awake
            dot(a, y - 1, lash, 4, 1); dot(a - 1, y, lash, 1, 4); dot(a + 4, y, lash, 1, 4); dot(a, y, t[0], 4, 1); dot(a, y + 1, t[1], 4, 1); dot(a, y + 2, t[3], 4, 1); dot(a, y + 3, t[4], 4, 1); dot(a, y, 'ffffff', 2, 2); dot(a + 3, y + 2, 'ffffff')
            if big: dot(a, y + 4, t[5], 4, 1); dot(a - 1, y + 4, lash); dot(a + 4, y + 4, lash)
        if lady: dot(x - 2 - (gap > 7), y - 1, lash); dot(x - 3 - (gap > 7), y, lash); dot(x + gap + 5, y - 1, lash); dot(x + gap + 6, y, lash)
    dot(x - 3, y + 5, blush, 3, 1); dot(x + gap + 4, y + 5, blush, 3, 1)
    if mood == 'glad': dot(x + 4, y + 4, mouth, 3, 1); dot(x + 5, y + 5, 'ff9aa8')
    else: dot(x + 4, y + 5, mouth, 2, 1)


def fish(name, paint, frames=4, r=12, faces=('calm', 'glad', 'sad')):
    for tag, t, mood in [(f'-{f}', f / frames, None) for f in range(frames)] + [('_' + q, 0, q) for q in faces]:
        kit.begin(WIDE, HIGH); _shade(r); shift(round(1.2 * wave(t)), lambda: paint(t, mood)); kit.keep(f'mer_{name}{tag}', 17 + OX, GROUND + OY)


def puff(t, mood):
    """Baron Puff: as round as his news. Top hat, eyeglass, bow tie."""
    k = 1 + .05 * wave(t, .5); shape(P((5, 38), (-3, 32), (-5 , 37), (-3, 40), (-5, 44), (1, 45)), 'f0a040', 3.2, .8, .8, lambda x, y: .9 if y % 3 == 0 else -.2)
    for i in range(15): a = math.radians(i * 24 + 6); X, Y = 17 + math.cos(a) * 15.4 * k, 38 + math.sin(a) * 13.6 * k; folk_line((17 + math.cos(a) * 11, 38 + math.sin(a) * 10), (X, Y), 'e8a84a', 2)
    body = E(17, 38, 13.2 * k, 11.8 * k); shape(body, 'f8c860', 3.4, 1.4, 1.2, lambda x, y: .7 if (x * 7 + y * 3) % 11 == 0 and y < 34 else 0); shape({(x, y) for x, y in body if y > 41 + ((x - 17) / 6) ** 2 * -1.2 + 1}, 'fff4dc', 3.6, 1.0, .9)
    w = wave(t); shape(P((4, 39), (-1, 42 + w), (0, 46 + w), (6, 44)), 'f0a040', 3.4); shape(P((29, 39), (34, 41 - w), (33, 45 - w), (28, 44)), 'f0a040', 2.6)
    look(12, 33, '4a7ac0', mood); [dot(23 + a, 33 + e, 'e8b040') for a, e in ((-1, -1), (0, -2), (1, -2), (2, -2), (3, -1), (4, 0), (4, 1), (4, 2), (3, 3), (2, 4), (1, 4), (0, 4), (-2, 1), (-2, 0), (-2, 2), (-1, 3))]; dot(27, 37, 'e8b040', 1, 5)
    shape(P((16, 45), (10, 42), (10, 48)), 'd8485e', 3.6); shape(P((18, 45), (24, 42), (24, 48)), 'd8485e', 2.9); dot(16, 44, 'ff9aa0', 2, 3)
    shape(E(16, 26.5, 10, 2.6), '4a3a68', 3.2); shape(P((9, 26), (8, 13), (24, 13), (23, 26)), '4a3a68', 3.3, 1.5, .5); shape(E(16, 13.4, 8, 2.0), '6a5a90', 3.8); shape(Q(9, 21, 15, 3), 'd8485e', 3.4, 1.3, 0, None, False); pearl(20, 21, True)


def glim(t, mood):
    """Glim: the lamp of the square, and afraid of the dark."""
    s = wave(t); shape(P((8, 41), (0, 35 + s), (1, 41), (-1, 47 - s), (8, 45)), '6a70c8', 3.0, .8, .8, lambda x, y: .9 if y % 3 == 0 else -.2); body = E(17, 41, 11, 9.8); shape(body, '5a5cb0', 3.3, 1.3, 1.2); shape({(x, y) for x, y in body if y > 45 - abs(x - 18) * .12}, 'a8a8e8', 3.4, 1.0, .8); shape(P((13, 32), (18, 26), (21, 32)), '7a80d8', 3.4, .8, .8)
    pts = [(18, 31), (19, 25), (23, 20), (28, 20 + s * .6)]; [folk_line(a, b_, '7a80d8', 2) for a, b_ in zip(pts, pts[1:])]; X, Y = 30, 23 + s * .6; shape(E(X, Y, 4.6, 4.6), 'ffd870', 4.2, .8, .8); shape(E(X, Y + .4, 2.6, 2.6), 'fff8d0', 4.8, .3, .3); kit.lamp(X + OX, Y + OY, 46)
    look(14, 37, '3fa8a0', mood, 7, big=True); dot(17, 43, 'fffaf0', 1, 2); dot(21, 43, 'fffaf0', 1, 2); shape(P((7, 47), (25, 48), (24, 51), (9, 51)), '48c0b0', 3.4, 1.0, .6, lambda x, y: .8 if x % 4 < 2 else -.2); shape(P((9, 49), (3, 53 + s), (7, 55), (12, 51)), '48c0b0', 3.1); shape(P((26, 42), (32, 44 - s), (30, 48), (25, 46)), '7a80d8', 2.8)


def needle(t, mood):
    """Sir Needle: guard of the palace. Turning takes him a while."""
    s = wave(t); steel = ['1a3044', '3a6a80', '64a0b0', '96ccd0', 'd0f0ec', 'ffffff']; shape(P((15, 50), (4, 49 + s), (1, 55), (9, 54), (15, 52), (22, 55), (29, 54 - s), (26, 49), (18, 50)), '3a5ab0', 3.0, .8, .8, lambda x, y: .9 if x % 3 == 0 else -.2); shape(P((9, 30), (-1, 24), (2, 33), (0, 40 + s), (9, 42)), '5a80d8', 3.4, .8, .8, lambda x, y: .9 if y % 3 == 0 else -.2)
    body = run((16.5, 51, 2.0), (16, 44, 6.0), (17, 35, 8.4), (18, 26, 8.6), (18, 21, 7.4)); shape(body, '4a78d0', 3.3, 1.4, .8); shape({(x, y) for x, y in body if x > 17 + abs(y - 38) * .1 and y > 28}, 'eef4fa', 3.4, 1.0, .8)
    shape(P((25, 27), (42, 24.4), (42, 25.6), (26, 31)), 'e8c070', 3.6, .9, .9); dot(27, 28, 'fff0b8', 10, 1); look(13, 22, '3f6fc0', mood, 7)
    shape(P((9, 33), (26, 32), (26, 43), (20, 46), (10, 43)), steel, 3.3, 1.3, 1.0, lambda x, y: .9 if x in (17, 18) else 0); shape(P((9, 33), (26, 32), (26, 34), (9, 35)), GOLD, 3.6); scallop(18, 39, 2.8, 'ffd070'); shape(E(18, 17, 9.4, 6.6) - Q(0, 19, 40, 9), steel, 3.4, 1.5, 1.2); shape(Q(9, 17, 19, 2), GOLD, 3.6, 1.3, 0, None, False)
    shape(P((16, 11), (10, 4), (3, 4), (6, 8), (1, 11), (8, 14), (16, 13)), 'e8506a', 3.4, .8, .9, lambda x, y: .9 if (x + y) % 3 == 0 else -.1); folk_line((29, 12), (29, 53), '9a6a42', 2); shape(P((25, 13), (30, 2), (35, 13), (30, 16)), steel, 3.8); shape(P((22, 34), (30, 34 + s), (29, 38), (23, 39)), '5a80d8', 3.0)


def bibb(t, mood):
    """Bibb: a clown, and a good one. His pearls are never all in his hands."""
    s = wave(t); shape(P((7, 40), (-2, 33 + s), (-1, 39), (-3, 46 - s), (6, 45)), 'ff9040', 3.0, .8, .8, lambda x, y: .9 if y % 3 == 0 else -.2); body = E(17, 40, 11.6, 10.4); shape(body, 'ff8838', 3.4, 1.3, 1.1); shape({(x, y) for x, y in body if x < 9.4 + abs(y - 40) * .16 and x > 5.4 + abs(y - 40) * .16}, 'fffaf4', 3.6, .5, .8); shape({(x, y) for x, y in body if 24.4 - abs(y - 40) * .1 < x < 27 - abs(y - 40) * .1}, 'fffaf4', 3.0, .5, .8)
    look(12, 36, '4a9a5a', mood); dot(17, 41, 'e84a5a', 2, 2); dot(17, 41, 'ffb0b0'); shape(P((4, 48), (8, 45), (12, 48), (17, 46), (22, 48), (26, 45), (30, 48), (26, 52), (17, 51), (8, 52)), 'ffe070', 3.6, .9, .6, lambda x, y: .8 if x % 4 < 2 else -.5)
    shape(P((6, 32), (12, 27), (17, 32)) | P((6, 33), (4, 22), (-2, 18), (-4, 24), (1, 27), (3, 33)), '8a5ad0', 3.4); shape(P((17, 32), (22, 27), (28, 33)) | P((28, 33), (30, 22), (36, 18), (38, 24), (33, 27), (31, 33)), '48b8c8', 3.0); shape(P((9, 31), (13, 20), (17, 14), (21, 20), (25, 31)), 'ffd060', 3.5); shape(Q(7, 31, 21, 3), 'fffaf0', 3.6, 1.1, 0, None, False)
    for x, y in ((-4, 24), (38, 24), (17, 13)): pearl(x - 1, y, True); dot(x - 1, y + 1, 'e8b040', 2, 1)
    shape(P((4, 42), (-3, 44 - s), (-2, 48 - s), (6, 46)), 'ff9040', 3.4); shape(P((28, 42), (35, 44 + s), (34, 48 + s), (27, 46)), 'ff9040', 2.7)
    for k in range(3): a = (t + k / 3) * math.tau; pearl(round(17 + 19 * math.cos(a)), round(10 - 9 * abs(math.sin(a / 1.0)) + 12 * abs(math.cos(a))), True)


def post(t, mood):
    """Post: a seahorse with a bag of letters."""
    s = wave(t); body = run((19, 25, 7.2), (15.4, 32, 6.6), (15, 38, 7.2), (18, 45, 5.0), (22, 50, 3.0), (20, 54, 2.0), (16.6, 53, 1.5)); shape(P((9, 30), (1, 27 + s), (0, 33), (2, 39 - s), (9, 40)), 'ffe08a', 3.4, .8, .8, lambda x, y: 1.0 if y % 3 == 0 else -.3); shape(body, 'f8b848', 3.3, 1.3, .8); shape({(x, y) for x, y in body if x > 16 + abs(y - 38) * .16 and 31 < y < 49}, 'fff0c0', 3.6, .8, .6, lambda x, y: .5 if y % 3 else -1.6)
    shape(P((25, 26), (36, 26), (37, 28), (36, 31), (25, 31)), 'f8b848', 3.0, .9, .9); dot(36, 27, 'c87a30', 1, 3); look(17, 21, '6a4ac0', mood, 6, mouth='f8b848'); shape(P((9, 20), (3, 15), (9, 14)), 'ffd070', 3.4)
    shape(E(18, 15.4, 9.8, 5.6) - Q(0, 18, 40, 9), '3a62b8', 3.4, 1.4, 1.2); shape(P((18, 16), (30, 17), (30, 19), (18, 19)), '2a4a90', 3.0); shape(Q(9, 16, 18, 2), GOLD, 3.6, 1.2, 0, None, False); dot(16, 11, 'f9d56c', 4, 4); dot(17, 12, 'fffaf0', 2, 2); folk_line((21, 31), (9, 42), '7a4326', 2)
    shape(P((3, 40), (14, 40), (14, 49), (3, 49)), 'a5683a', 3.4, 1.1, .9); shape(P((3, 40), (14, 40), (12, 44), (5, 44)), '8a5230', 3.4); dot(8, 43, 'f9d56c', 2, 2); shape(P((5, 35), (12, 34), (13, 40), (5, 40)), 'fffaf0', 3.8, .6, .6, None, False); dot(9, 37, 'e8506a', 2, 2)


def silk(t, mood, kid=False):
    """Silk: an eel who takes things, but never people."""
    s, c = wave(t), wave(t, 1.2); col, belly = ('a878e0', 'f4e0ff') if kid else ('7a52b8', 'e0c8f8'); body = run((4 + 2 * c, 54, 1.0), (10 + c, 53, 2.6), (20, 50, 4.4), (22 - s, 43, 5.4), (15, 37, 5.8), (15, 30, 7.0), (18, 25, 8.4)); shape(P((13, 21), (6, 20), (2, 27 + s), (5, 34), (9, 38), (12, 44), (18, 48), (14, 40), (9, 31)), 'c8a0f0', 3.4, .8, .8, lambda x, y: .9 if (x + y) % 3 == 0 else -.2); shape(body, col, 3.3, 1.3, .8)
    shape({(x, y) for x, y in body if x > 17 + .5 * (y - 34) * (.35 if y > 34 else 0) and 30 < y < 50 and (x + 2, y) in body}, belly, 3.6, .7, .5)
    if not kid: shape({(x, y) for x, y in E(18, 25, 8.8, 9) if 20 < y < 28}, '2c2044', 3.2, 1.0, .6); shape(P((10, 24), (3, 20), (2, 24), (5, 25), (2, 29), (10, 27)), '2c2044', 3.0)
    look(14, 22, 'ffc048' if not kid else '58c8b0', mood, 7, blush='c878c0' if not kid else 'ff9ac0', lady=True)
    if kid: shape(P((13, 15), (7, 11), (8, 18)), 'ff8aa8', 3.6); shape(P((13, 15), (19, 11), (18, 18)), 'ff8aa8', 3.0); dot(12, 14, 'ffd0dc', 2, 3)
    else: shape(P((9, 33), (23, 32), (24, 36), (17, 38), (8, 37)), 'e8506a', 3.3, 1.2, .8, lambda x, y: .9 if x % 4 < 2 else -.4); shape(P((9, 35), (1 - s, 38), (0 - s, 44), (4 - s, 43), (6, 45 + s), (11, 38)), 'e8506a', 3.1, .8, .8, lambda x, y: .9 if y % 4 < 2 else -.4); shape(P((10, 19), (14, 13), (23, 13), (27, 19), (18, 17)), '4a3478', 3.4)


def veil(t, mood):
    """Veil: does the washing of the whole street, and hears everything."""
    s = wave(t)
    for i, x in enumerate((8, 12, 16, 20, 24, 27)): pts = [(x + 1.8 * math.sin(y * .34 + t * math.tau + i), y, 1.5 - (y - 34) * .035) for y in range(34, 55 - i % 2 * 4, 3)]; shape(run(*pts, n=4), ('ffc8ec', 'e8a0e0')[i % 2], 3.6, .6, .4)
    bell = {(x, y) for x, y in E(17, 30, 14 + .6 * s, 13.6) if y <= 34}; shape(bell, 'f8a8dc', 3.6, 1.3, 1.2, lambda x, y: .8 if (x * 5 + y * 9) % 17 == 0 else 0); rim = P((3, 33), (31, 33), (33 + s, 38), (29, 36.6), (26, 40), (22, 37), (18, 41), (14, 37), (10, 40), (6, 36.6), (1 - s, 38)); shape(rim, 'ffe0f6', 3.8, .9, .7, lambda x, y: .8 * math.sin(x * 1.45))
    [shape(E(x, y, a, a * .9), 'ffd8f4', 4.0, .4, .4) for x, y, a in ((9, 23, 2.2), (22, 20, 2.6), (15, 19, 1.4))]; look(12, 27, 'a050c0', mood, 8, lady=True); shape(P((14, 17), (8, 13), (8, 19)), '58c0d8', 3.6); shape(P((14, 17), (21, 13), (21, 19)), '58c0d8', 3.0); dot(13, 16, 'c8f0ff', 2, 3)
    folk_line((-3, 43 + s), (6, 41), 'c89a6a'); shape(P((-6, 43 + s), (2, 42 + s), (2, 50 + s), (-6, 51 + s)), 'fffaf4', 3.6, .8, .8, lambda x, y: .4 if y % 3 else -.8); dot(-5, 41 + round(s), 'e8b040', 1, 3); dot(0, 40 + round(s), 'e8b040', 1, 3)


def ottoline(t, mood):
    """Ottoline: eight hands, four for the customer."""
    s = wave(t); c = 'd85a80'; ends = ((-6, 44, -4), (-3, 53, -2), (6, 55, 0), (14, 56, 0), (22, 56, 0), (30, 55, 0), (38, 52, 2), (40, 43, 4))
    for i, (x, y, _) in enumerate(ends): w = 1.6 * math.sin(t * math.tau + i * 1.1); shape(run((17 + (i - 3.5) * 1.8, 38, 3.4), (17 + (x - 17) * .5, 44 + (i % 2), 3.0), (x * .86 + 2.4, y + w * .5 + (2 if i in (0, 7) else 0), 2.2), (x, y + w - (6 if i in (0, 7) else 1), 1.2)), c, 3.4 - i * .12, .8, .7); [dot(round(17 + (x - 17) * k), round(41 + (y - 41) * k + 1), 'ffc0d0') for k in (.55, .75)]
    head = E(17, 27, 12.4, 12.4) | P((8, 32), (26, 32), (25, 41), (9, 41)); shape(head, c, 3.4, 1.4, 1.1, lambda x, y: .8 if (x * 3 + y * 7) % 19 == 0 else 0); look(12, 28, '4a6ac0', mood, 8, lady=True)
    [dot(a + e, 32 + q, 'e8b040') for a in (12, 20) for e, q in ((-1, -5), (0, -5), (1, -5), (2, -5), (3, -5), (4, -4), (4, -3), (4, -2), (4, -1), (3, 0), (2, 1), (1, 1), (0, 0), (-2, -4), (-2, -3), (-2, -2), (-1, -1))]; dot(17, 29, 'e8b040', 2, 1)
    shape(P((3, 22), (8, 12), (17, 9), (27, 12), (31, 22), (17, 18)), 'fff0dc', 3.5, 1.3, .9, lambda x, y: .8 * math.sin(x * 1.1)); shape(P((4, 21), (17, 16), (30, 21), (30, 24), (17, 19), (4, 24)), '48b0a8', 3.4); [shape(E(x, y, 2.2, 2.2), q, 3.9) for x, y, q in ((9, 13, 'ff9ab8'), (14, 10.4, 'ffe08a'), (19, 10.6, 'ff9ab8'))]
    shape(E(-6.6, 36 + s, 3.2, 3.2), GOLD, 3.9); dot(-8, 35 + round(s), 'fff8d0', 2, 1); shape(P((37, 29 - s), (44, 29 - s), (44, 37 - s), (37, 37 - s)), '9ae0e8', 3.7, .8, .6); dot(37, 28 - round(s), 'c87a4a', 8, 2); dot(39, 33 - round(s), 'ff9ab0', 3, 3)


def brine(t, mood):
    """Brine: keeps the city's books, and has never been wrong by a single shell."""
    s = wave(t); shape(P((4, 46), (-3, 50 + s), (0, 54), (8, 50)), '7ab870', 3.0); shape(P((22, 47), (28, 52 - s), (24, 55), (17, 50)), '7ab870', 2.7); shell = E(13, 40, 13, 11); shape(shell, '5a7a4a', 3.2, 1.3, 1.1, lambda x, y: -1.4 if (y - 40) % 7 == 0 or (x + (4 if (y - 40) // 7 % 2 else 0)) % 9 == 0 else .5); shape({(x, y) for x, y in shell if ((x - 13) / 13) ** 2 + ((y - 40) / 11) ** 2 > .76}, 'd8b860', 3.3, 1.0, .8)
    shape(E(17, 46, 7, 5.6), 'f4e8b8', 3.5, .9, .8, lambda x, y: -.9 if y % 4 == 0 else .2); shape(run((18, 36, 4.4), (20, 31, 5.0)), '8ac880', 3.0); shape(E(21, 25.4, 9.4, 8.6), '8ac880', 3.5, 1.3, 1.1); look(17, 22, '7a5a2a', mood, 7)
    [dot(a + e, 26 + q, 'c89440') for a in (17, 24) for e, q in ((-1, -5), (0, -5), (1, -5), (2, -5), (3, -5), (4, -4), (4, -3), (4, -2), (4, -1), (3, 0), (2, 0), (1, 0), (0, 0), (-2, -4), (-2, -3), (-2, -2), (-1, -1))]
    shape(P((11, 19), (13, 14), (28, 14), (32, 18), (36, 21), (24, 19)), '3a8a70', 3.4, 1.3, .9); shape(Q(12, 17, 19, 2), GOLD, 3.4, 1.2, 0, None, False); shape(P((22, 40), (38, 37), (40, 47), (24, 50)), 'a83a4a', 3.2); shape(P((23, 39), (37, 36.4), (39, 45), (25, 48)), 'fff8e4', 3.8, .7, .6, None, False); [dot(26, 40 + k * 2, 'a89aa0', 8 - k, 1) for k in range(3)]
    shape(E(23, 44, 3, 2.6), '8ac880', 3.6); folk_line((33, 42 + s), (40, 30 + s), 'fffaf4', 2); shape(P((37, 34 + s), (42, 26 + s), (43, 31 + s), (39, 36 + s)), 'e8f0ff', 3.8)


FISH = {'puff': (puff, 15), 'glim': (glim, 11), 'needle': (needle, 11), 'bibb': (bibb, 13), 'post': (post, 10), 'silk': (silk, 12), 'veil': (veil, 13), 'ottoline': (ottoline, 17), 'brine': (brine, 14), 'eelkid': (lambda t, m: silk(t, m, True), 9)}
for n_, (paint_, r_) in FISH.items(): FOLK[n_] = lambda n=n_, q=paint_, r=r_: fish(n, q, r=r)


def pack():
    """Writes the sheet the game reads. Sinks nothing: every frame keeps the same pivot, on the ground under the figure."""
    import longblue; kit.parts.clear(); [FOLK[n]() for n in FOLK]; longblue.pack(longblue.crop(kit.parts), 'Merfolk')


if __name__ == '__main__':
    if 'pack' in sys.argv: pack(); sys.exit()
    names = [a for a in sys.argv[1:] if a in FOLK] or list(FOLK); kit.parts.clear(); [FOLK[n]() for n in names]; Z = 4; tags = ('-0', '-2', '_calm', '_glad', '_sad')[:5]; W = 3
    out = Image.new('RGBA', (WIDE * Z * len(tags) * W, HIGH * Z * math.ceil(len(names) / W)), '#2a5a7c')
    for j, n in enumerate(names):
        for i, t in enumerate(tags): im = kit.parts[f'mer_{n}{t}'][0]; out.alpha_composite(im.resize((im.width * Z, im.height * Z), 0), ((i + j % W * len(tags)) * WIDE * Z, j // W * HIGH * Z))
    path = os.path.join(os.environ.get('S', tempfile.gettempdir()), 'p' if 'S' in os.environ else '', 'merfolk_look.png'); out.save(path); print(path, out.size)
