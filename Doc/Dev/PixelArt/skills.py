"""What a hero's blow looks like, a different one for each: painted light in hard clusters, drawn facing right with the pivot on the hero's
chest (WorldStrike.cs turns it), the great blows kept for bosses, and the burst on whoever is struck.

python3 skills.py out.png  draws every frame to look at."""
import math, sys
from PIL import Image, ImageDraw
from kit import *
from clay import noise
import kit

GOLD = ['5a2a10', '9a5414', 'd8901e', 'fcc438', 'ffe88a', 'fffbe0']; BLAZE = ['4a0c20', '96182a', 'd83a20', 'fa7a24', 'ffc44c', 'fff6c8']; GALE = ['0e3a34', '1c6a4c', '34a45c', '7cd872', 'c8f4a0', 'fafff0']
ARCANE = ['1e1050', '40209a', '6a3ae0', '9a74ff', '7ce4ff', 'f4ffff']; HOLY = ['7a5a28', 'c0923a', 'f0c858', 'ffe88c', 'fff8cc', 'ffffff']; SHADE = ['14081e', '32103c', '6a1450', 'c01c58', 'ff5a7a', 'ffe4ec']; STEEL_ = ['2a2c4a', '56688c', '94aec8', 'd0e4f0', 'f4fcff', 'ffffff']
WOOD = ['3a1c12', '7a4426', 'b87a40']
rgb = lambda c, a=255: tuple(bytes.fromhex(c)) + (a,)
# The painters count in the old twenty-two pictures a second. They are drawn at sixty now (owner 2026-12-26: a blow must not jerk), so f runs between
# those numbers and the pictures are numbered here.
OLD, FPS, HIT_OLD = 22, 60, 20
number = None


def keep(name, px, py): kit.keep(name if number is None else f"{name.split('-')[0]}-{number}", px, py)


def drift(x, y, f):
    """Noise that boils as f runs on, without a jump from one picture to the next."""
    a = math.floor(f); k = f - a; k *= k * (3 - 2 * k); return noise(x, y, a) * (1 - k) + noise(x, y, a + 1) * k


def leap(f, high, ahead, lands, ends):
    """How far the hero has leapt by now, in pixels ahead and up (World/WorldSwing.cs), and how many seconds it has been."""
    age = (f + .7) / OLD; u = min(1, age / lands); back = max(0, min(1, (age - lands) / (ends - lands))); return ahead * 24 * u * (1 - back * back * (3 - 2 * back)), high * 96 * u * (1 - u), age


class Sheet:
    def __init__(s, w, h): begin(w, h); s.w, s.h, s.p = w, h, kit.im.load()

    def dot(s, x, y, col):
        x, y = round(x), round(y)
        if 0 <= x < s.w and 0 <= y < s.h: s.p[x, y] = rgb(col)

    def field(s, fn, ramp, box=None, veil=255):
        """fn(x, y) gives how hot a pixel is, 0 to 1, or nothing. Through a veil whoever stands in the light can be seen."""
        x0, y0, x1, y1 = box or (0, 0, s.w, s.h)
        for y in range(max(0, int(y0)), min(s.h, int(y1) + 1)):
            for x in range(max(0, int(x0)), min(s.w, int(x1) + 1)):
                v = fn(x + .5, y + .5)
                if v is not None and v > 0: s.p[x, y] = rgb(ramp[min(5, int(v * 6))], veil)

    def star(s, x, y, r, ramp, hot=5):
        """A small four-pointed glint."""
        for i in range(1, r + 1):
            for a, e in ((i, 0), (-i, 0), (0, i), (0, -i)): s.dot(x + a, y + e, ramp[max(1, hot - round(i * 3 / r))])
        s.dot(x, y, ramp[5])
        if r > 2: [s.dot(x + a, y + e, ramp[hot - 1]) for a, e in ((1, 1), (-1, 1), (1, -1), (-1, -1))]

    def streak(s, x0, y0, x1, y1, ramp, w=1.0, hot=1.0):
        """A tapering line, hottest at its front end."""
        L = math.hypot(x1 - x0, y1 - y0) or 1; ux, uy = (x1 - x0) / L, (y1 - y0) / L
        def fn(x, y):
            t = (x - x0) * ux + (y - y0) * uy; d = abs((y - y0) * ux - (x - x0) * uy)
            if t < 0 or t > L: return None
            k = t / L; half = w * min(k * 1.3, (1 - k) * 6 + .35, 1) + .25; return None if d > half else (.35 + .65 * k) * hot * (1 - .5 * d / half)
        s.field(fn, ramp, (min(x0, x1) - w - 1, min(y0, y1) - w - 1, max(x0, x1) + w + 1, max(y0, y1) + w + 1))


def ease(t): t = max(0, min(1, t)); return 1 - (1 - t) ** 3


def crescent(s, cx, cy, R, T, a0, a1, t, ramp, flat=1.0, seed=0, fade=.62):
    """The track of a blade sweeping from a0 to a1 degrees. Broad and white at the front, torn at the tail, and it burns away."""
    head = a0 + (a1 - a0) * ease(t * 1.9); tail = a0 + (a1 - a0) * ease((t - .32) * 1.5); span = max(4, head - tail); late = max(0, (t - fade) / (1 - fade))
    def fn(x, y):
        dx, dy = x - cx, (y - cy) / flat; r = math.hypot(dx, dy); a = math.degrees(math.atan2(dy, dx)); u = (a - tail) / span
        if not 0 <= u <= 1: return None
        th = T * (u ** .75) * min(1, (1 - u) * 5 + .15) * (1 - .55 * late); v = (R - r) / max(.6, th)
        if not 0 <= v <= 1: return None
        rough = noise(r * .55 + seed, a * .09, seed); hot = (1 - v) ** .8 * (.45 + .6 * u) + .16 * u - late * .5
        return None if rough < late * 1.15 - .1 or (v > .55 and rough < .42 - u * .3) else max(.02, hot + (rough - .5) * .22)
    s.field(fn, ramp, (cx - R - 1, cy - R - 1, cx + R + 1, cy + R + 1)); return head


def sparks(s, cx, cy, n, r0, r1, t, ramp, spread=(0, 360), seed=0, size=1, fall=0):
    for i in range(n):
        q = lambda k: noise(i * 7.31 + k * 3.7, seed + .5, 9); a = math.radians(spread[0] + (spread[1] - spread[0]) * ((i + q(1)) / n)); born = q(2) * .25; k = (t - born) / (1 - born)
        if not 0 <= k < 1: continue
        d = r0 + (r1 - r0) * ease(k) * (.6 + .6 * q(3)); x, y = cx + math.cos(a) * d, cy + math.sin(a) * d + fall * k * k; hot = max(1, 5 - int(k * 4.4)); L = (1 - k) * 4 * size
        s.streak(x - math.cos(a) * L, y - math.sin(a) * L, x, y, ramp, .5 * size, hot / 5) if L > 1.6 else s.dot(x, y, ramp[hot])


def ring(s, cx, cy, r, w, ramp, hot, flat=1.0, torn=0, seed=0):
    def fn(x, y): d = abs(math.hypot(x - cx, (y - cy) / flat) - r); return None if d > w or noise(x * .4, y * .4, seed) < torn else hot * (1 - .5 * d / w)
    s.field(fn, ramp, (cx - r - w - 1, cy - (r + w) * flat - 1, cx + r + w + 1, cy + (r + w) * flat + 1))


def solid(s, polys, ramp, hot=1.0, deep=7.0, wave=.16, t=0, seed=0, torn=0):
    """Polygons as one glowing body: white inside, dark at the rim, licked by noise."""
    m = Image.new('L', (s.w, s.h)); d = ImageDraw.Draw(m); [d.polygon([(x, y) for x, y in p], fill=255) for p in polys]; q = m.load(); far = {}
    for y in range(s.h):
        for x in range(s.w):
            if q[x, y]: far[x, y] = min(far.get((x - 1, y), 0) + 1, far.get((x, y - 1), 0) + 1, far.get((x - 1, y - 1), 0) + 1.4, far.get((x + 1, y - 1), 0) + 1.4)
    for y in range(s.h - 1, -1, -1):
        for x in range(s.w - 1, -1, -1):
            if (x, y) in far: far[x, y] = min(far[x, y], far.get((x + 1, y), 0) + 1, far.get((x, y + 1), 0) + 1, far.get((x + 1, y + 1), 0) + 1.4, far.get((x - 1, y + 1), 0) + 1.4)
    for (x, y), k in far.items():
        n = noise(x * .16 - t * 5, y * .24, seed)
        if n < torn: continue
        v = min(1, k / deep) * hot + (n - .5) * wave * 2; s.p[x, y] = rgb(ramp[max(0, min(5, int(v * 6)))])


def coin(s, x, y, turn, r=4):
    w = max(.8, abs(math.cos(turn)) * r)
    s.field(lambda a, e: None if ((a - x) / w) ** 2 + ((e - y) / r) ** 2 > 1 else .35 if ((a - x) / w) ** 2 + ((e - y) / r) ** 2 > .62 else .75 if a > x - w * .2 else .95, GOLD, (x - r - 1, y - r - 1, x + r + 1, y + r + 1))


# ---- the blows -------------------------------------------------------------------------------------------------------------------------

def merchant(f, n):
    """A ribbon of gold behind the staff, and coins flying off it."""
    t = (f + .7) / n; s = Sheet(84, 84); cx, cy = 26, 42; crescent(s, cx, cy, 33, 10, -112, 46, t, GOLD, seed=3); crescent(s, cx, cy, 21, 4, -96, 34, t - .06, GOLD, seed=5)
    for i in range(6):
        a = math.radians(-74 + i * 27); k = (t - .1 - i * .05) / .85
        if 0 < k < 1: d = 24 + 22 * ease(k); coin(s, cx + math.cos(a) * d, cy + math.sin(a) * d + 9 * k * k, k * 9 + i, 3.6 - k * 1.2)
    for i, (x, y) in enumerate(((50, 18), (61, 40), (52, 64), (40, 12), (66, 54))):
        k = t * 1.5 - i * .16
        if 0 < k < .7: s.star(x, y, 2 + round(3 * math.sin(k * 4.4)), GOLD)
    lamp(cx + 26, cy, 44, 'l'); keep(f'fx_HR000-{f}', cx, cy)


def warrior(f, n):
    """A cleave as broad as a door, burning at the edge."""
    t = (f + .7) / n; s = Sheet(100, 100); cx, cy = 28, 50; crescent(s, cx, cy, 42, 20, -118, 48, t, BLAZE, seed=11); crescent(s, cx, cy, 43, 7, -112, 48, t + .03, STEEL_, seed=12, fade=.45); crescent(s, cx, cy, 24, 4, -90, 36, t - .08, BLAZE, seed=13)
    sparks(s, cx, cy, 18, 30, 60, t, BLAZE, (-80, 80), 4, 1.3, 8)
    lamp(cx + 32, cy, 52, 'f'); keep(f'fx_HR001-{f}', cx, cy)


def archer(f, n):
    """The string lets go: a ring of wind bursts round the hand."""
    t = (f + .7) / n; s = Sheet(60, 60); cx, cy = 14, 30
    for i in range(3): k = t * 1.35 - i * .2; (0 < k < 1) and s.field(lambda x, y: None if abs(math.hypot((x - 24 - k * 16) / .42, y - cy) - (5 + 17 * ease(k))) > 1.9 - k * 1.2 or noise(x * .3, y * .3, i) < k * .75 - .1 else 1 - k * .75, GALE)
    sparks(s, 24, cy, 9, 2, 32, t, GALE, (-50, 50), 21); lamp(30, cy, 30, 'g'); keep(f'fx_HR002-{f}', cx, cy)


def arrow(f, n):
    """An arrow in flight. The wind trails out behind it by and by, so that it does not hang over the archer when the string lets go."""
    s = Sheet(72, 30); y0 = 15; p = f / 4 * math.tau; tail = max(4, round(26 - f * 18))
    for q, amp in ((0, 6.4), (math.pi, 6.4)):
        for x in range(tail, 56):
            u = x / 56; y = y0 + math.sin(x * .24 - p + q) * amp * u ** .6; near = math.cos(x * .24 - p + q) > 0; w = 1 + round(u * 1.4)
            if noise(x * .3, q + f, 5) < .5 - u * .8: continue
            for e in range(w): s.dot(x, y + e, GALE[(3 if near else 2) + (u > .7)])
    s.streak(tail, y0 + .5, 60, y0 + .5, GALE, 2.6, .8)
    for x in range(26, 62): s.dot(x, y0, WOOD[2]); s.dot(x, y0 + 1, WOOD[1])
    for i in range(5): [s.dot(26 + i + abs(e) // 1, y0 + e, ('f4ead2', 'd84a3a')[i % 2]) for e in (-3 + i // 2, -2, 3, 4 - i // 2)]
    for i in range(8): [s.dot(61 + i, y0 + e, STEEL_[5 if e < 0 else 3 if e else 4]) for e in range(-(8 - i) // 2, (8 - i) // 2 + 1)]
    lamp(56, y0, 26, 'g'); keep(f'fx_arrow-{f}', 44, y0)


def mage(f, n):
    """A circle of signs opens in the air and a star bursts through it."""
    t = (f + .7) / n; s = Sheet(96, 96); c = 48; grow = ease(t * 2.6); torn = max(0, (t - .62) / .38) * 1.1; R = 32 * grow
    if R > 3:
        ring(s, c, c, R, 1.3, ARCANE, .72, torn=torn, seed=1); ring(s, c, c, R * .8, .8, ARCANE, .5, torn=torn, seed=2)
        for i in range(9):                                                        # the signs between the two rings
            a = i * math.tau / 9 + t * 1.4; x, y = c + math.cos(a) * R * .9, c + math.sin(a) * R * .9
            if noise(i, 3.3, 8) > torn: [s.dot(x + q[0], y + q[1], ARCANE[4]) for q in ((0, 0), (1, 0), (0, 1), (-1, -1), (1, -1), (0, -2))[:3 + i % 4]]
        for k in range(2):                                                        # two triangles turning against each other
            q = [(c + math.cos(-math.pi / 2 + j * math.tau / 3 + k * math.pi + t * (1.6 - 3.2 * k)) * R * .78, c + math.sin(-math.pi / 2 + j * math.tau / 3 + k * math.pi + t * (1.6 - 3.2 * k)) * R * .78) for j in range(3)]
            if torn < .4: [s.streak(*q[j], *q[(j + 1) % 3], ARCANE, .5, .62) for j in range(3)]
    k = (t - .22) / .6
    if 0 < k < 1.3:
        core = 17 * math.sin(min(1, k) * math.pi) ** .6 if k < 1 else 0
        def burst(x, y):
            dx, dy = x - c, y - c; r = math.hypot(dx, dy); a = math.atan2(dy, dx); spike = core * (.72 + .95 * abs(math.cos(a * 4 + .3)) ** 14 + .4 * abs(math.cos(a * 4 + math.pi / 2 + .3)) ** 8); return None if r > spike or spike < 1 else 1.12 - .8 * r / spike + (drift(x * .3, y * .3, f) - .5) * .2
        s.field(burst, ARCANE); sparks(s, c, c, 16, 8, 44, k / 1.3, ARCANE, seed=31, size=1.2)
    lamp(c, c, 50, 'v'); keep(f'fx_HR003-{f}', c, c)


def paladin(f, n):
    """A pillar of light comes down where the hammer falls, and a sword of light falls in it and stands."""
    t = (f + .7) / n; s = Sheet(84, 132); cx, g = 42, 116; w = 15 * math.sin(min(1, t * 1.25) * math.pi) ** .55 if t < .8 else 0; low = g if t > .12 else g * t / .12
    if w > .6: s.field(lambda x, y: None if abs(x - cx) > w * (.62 + .38 * y / g) + (noise(x * .1, y * .12 + t * 9, 3) - .5) * 3 or y < noise(x * .5, f, 4) * 22 * t else 1.08 - .85 * abs(x - cx) / w - .1 * (1 - y / g), HOLY, (cx - 20, 0, cx + 20, low), 165)
    k = ease((t - .2) * 1.8); torn = max(0, (t - .5) / .5) * 1.1; fall = min(1, max(0, t - .04) / .21)
    if t > .2: ring(s, cx, g, 6 + 31 * k, 2.2 - 1.2 * k, HOLY, 1 - .4 * t, .34, torn, 5); ring(s, cx, g, 3 + 20 * k, 1.5, HOLY, .7, .34, torn, 6)
    if .04 < t < .82:
        h = 52; y = g - 8 - h - 104 * (1 - fall * fall); wide = 4.2 * (1 if t < .55 else (.82 - t) / .27)
        for grow, hot in ((2.2, .05), (1.1, .26), (0, 1)):                        # the blade, its guard, the grip and the pommel
            def sword(X, Y):
                d = abs(X - cx); u = (Y - y) / h
                if 0 <= u <= 1 + grow / h and d < wide * min(1, (1 - u) * 5) + grow: return .72 if hot == 1 and d < .8 and u < .84 else hot
                if abs(Y - y - (d / 9) ** 2 * 1.6 + 1) < 2.1 + grow and d < 13 * wide / 4.2 + grow: return min(hot, .82)
                if y - 11 - grow < Y < y and d < 1.4 + grow: return min(hot, .5)
                return min(hot, .9) if math.hypot(d, Y - y + 13) < 2.8 + grow else None
            s.field(sword, HOLY)
        if y > 4: [s.star(cx + a, y + e, 4, HOLY) for a, e in ((13, 1), (-13, 1))]
        if .24 < t < .5: s.star(cx, g - 8, round(17 * math.sin((t - .24) / .26 * math.pi)), HOLY)
    for i in range(12):
        q = t * 1.25 - noise(i, 1.5, 2) * .5
        if 0 < q < .8: x = cx + (noise(i, 7.7, 3) - .5) * 56; y = g - q * 78 * (.5 + noise(i, 2.2, 4)); s.star(x, y, 1 + (i % 3 == 0 and q < .5), HOLY, 4)
    lamp(cx, g - 30, 56, 'w'); keep(f'fx_HR004-{f}', cx, g)


def assassin(f, n):
    """Two cuts, one across the other, almost too thin to see, and the dark that follows them."""
    t = (f + .7) / n; s = Sheet(92, 84); cx, cy = 18, 42; m, q = 50, 42; late = max(0, (t - .55) / .45)
    def cut(x0, y0, x1, y1, k, wide, ramp, seed):
        if k <= 0: return
        L = math.hypot(x1 - x0, y1 - y0); ux, uy = (x1 - x0) / L, (y1 - y0) / L; end = L * ease(k * 2.4); start = L * ease((k - .45) * 1.6)
        def fn(x, y):
            a = (x - x0) * ux + (y - y0) * uy; e = (y - y0) * ux - (x - x0) * uy - math.sin(max(0, min(1, a / L)) * math.pi) * 7; d = abs(e)
            if not start <= a <= end: return None
            half = wide * math.sin(max(0, min(1, a / L)) * math.pi) ** .7 * (1 - late * .7) + .3; return None if d > half or noise(x * .3, y * .3, seed) < late * .9 - .1 else 1.1 - .9 * d / half
        s.field(fn, ramp)
    for i in range(9):                                                            # smoke
        k = t * 1.2 - i * .05; X = m + (noise(i, 1, 6) - .5) * 52; Y = q + (noise(i, 2, 6) - .5) * 48 - k * 8; r = 8 * math.sin(max(0, min(1, k)) * math.pi) * (.6 + noise(i, 3, 6))
        if r > 1: s.field(lambda x, y: None if math.hypot(x - X, y - Y) + (noise(x * .35, y * .35, i) - .5) * 6 > r else .06 + .2 * (noise(x * .3, y * .3 + t * 4, 8) > .55), SHADE, (X - r - 4, Y - r - 4, X + r + 4, Y + r + 4))
    cut(m - 30, q - 30, m + 32, q + 26, t * 1.15, 6, SHADE, 1); cut(m - 28, q + 30, m + 32, q - 30, t * 1.15 - .2, 6, SHADE, 2)      # down, and up again
    if .3 < t < .72: s.star(m + 1, q - 1, round(13 * (1 - abs(t - .48) * 3.4)), SHADE)
    sparks(s, m, q, 10, 6, 40, t - .1, SHADE, seed=41); lamp(m, q, 34, 'v'); keep(f'fx_HR005-{f}', cx, cy)


def dragon(f, n):
    """The spear breathes: a dragon's head of fire leaps out, jaws open."""
    t = (f + .7) / n; s = Sheet(112, 80); cx, cy = 14, 44; k = ease(t * 1.7); X = 24 + 36 * k; Y = cy - 2; size = (.5 + .5 * k) * (1 if t < .75 else 1 - (t - .75) * 1.2); late = max(0, (t - .6) / .4); jaw = 3 + 5 * math.sin(min(1, t * 1.6) * math.pi)
    P = lambda *q: [(X + a * size, Y + e * size) for a, e in q]; lick = lambda i, a: math.sin(i * 2.3 + f * 1.9) * a
    body = [(cx + 4, cy - 1)] + [(cx + 4 + (X - cx - 12) * i / 7, Y - (4 + i * 1.7) * size + lick(i, 3.4)) for i in range(1, 8)] + [(X, Y - 2)] + [(cx + 4 + (X - cx - 12) * i / 7, Y + (4 + i * 1.5) * size + lick(i + 5, 3.4)) for i in range(7, 0, -1)] + [(cx + 4, cy + 1)]
    solid(s, [body], BLAZE, .74, 9, .3, t, 3, late * .75)
    for i in range(5): x0 = X - (18 + i * 9) * size; s.streak(x0, Y - (10 - i) * size, x0 - 12 * size, Y - (21 - i * 2 + lick(i, 3)) * size, BLAZE, 2.6, .7 - late * .4)      # the mane
    upper = P((-16, -10), (-9, -15), (0, -15), (7, -11), (17, -9.4), (25, -8), (29, -3.4), (28, .4), (23, -.6), (22, 3), (19.6, -.4), (14, -.2), (12.6, 3), (10, 0), (2, 2), (-10, 8)); lower = P((-12, 5), (0, 4 + jaw * .4), (9, 4 + jaw), (12, 1.4 + jaw), (13.4, 4.6 + jaw), (19, 4 + jaw), (21, 1.6 + jaw), (22.4, 5.4 + jaw), (17, 9 + jaw), (4, 11 + jaw), (-10, 11))
    horns = [P((-9, -12), (-18, -19), (-31, -22), (-22, -14), (-14, -7)), P((-2, -14), (-9, -24), (-20, -31), (-13, -20), (-8, -12))]
    solid(s, horns, BLAZE, .8, 4, .1, t, 4, late); solid(s, [lower], BLAZE, .86, 6, .14, t, 5, late); solid(s, [upper], BLAZE, 1.0, 7, .16, t, 6, late)
    if late < .6:
        a, e = X + 5 * size, Y - 8 * size; s.field(lambda x, y: 1 if abs(x - a) < 3.4 * size and abs(y - e + (x - a) * .35) < 1.7 * size else None, HOLY); s.dot(a + 1, e, '4a0c20'); s.dot(a + 1, e - 1, '4a0c20'); s.dot(X + 25 * size, Y - 5 * size, '4a0c20')
        mx, my, far = X + 8 * size, Y + (3 + jaw * .4) * size, (22 + 16 * k) * size
        def breath(x, y):
            u = (x - mx) / far
            if not 0 <= u <= 1: return None
            half = (1.6 + jaw * .22 + u * 7.5) * size * min(1, (1 - u) * 3.2); d = abs(y - my - math.sin(u * 7 - f * 1.7) * 1.6 * u) / max(.5, half); n = noise(x * .17 - f * 1.3, y * .3, 2)
            return None if d > .72 + n * .5 or n < u * .62 - .12 else 1.12 - .5 * d - .55 * u + (n - .5) * .3
        s.field(breath, BLAZE)
    sparks(s, X - 6, Y, 16, 6, 46, t, BLAZE, (-150, 150), 51, 1.2, -9); lamp(X, Y, 50, 'f'); keep(f'fx_HR006-{f}', cx, cy)


# ---- the great blows, kept for bosses ----------------------------------------------------------------------------------------------------

def cracks(s, cx, g, reach, t, ramp, seed):
    """The ground splits away from the blow and glows out of the gaps."""
    late = max(0, (t - .55) / .45)
    for i in range(7):
        a = math.radians(-172 + i * 27.5 + noise(i, seed, 1) * 12) * -1; x, y = cx, g; L = reach * ease(t * 1.8) * (.6 + .5 * noise(i, seed, 2))
        for k in range(5):
            b = a + (noise(i, k, seed) - .5) * 1.1; X, Y = x + math.cos(b) * L / 5, y + math.sin(b) * L / 5 * .36
            if noise(i * 3 + k, seed, 4) > late: s.streak(x, y + 1, X, Y + 1, [ramp[0]] * 6, 2.2 - k * .3, .2); s.streak(x, y, X, Y, ramp, 1.5 - k * .2, .95 - k * .1 - late * .5)
            x, y = X, Y


def merchant_great(f, n):
    """One huge coin comes down on the foe, and the till empties itself."""
    t = (f + .7) / n; s = Sheet(112, 136); cx, g = 56, 116; fall = min(1, t / .3); y = g - 30 - 78 * (1 - fall * fall); r = 27; late = max(0, (t - .66) / .34); squash = 1 - .16 * max(0, 1 - abs(t - .34) * 12)
    if fall < 1: [s.streak(cx + a, y - 62, cx + a, y - 20, GOLD, 1.6, .6) for a in (-19, -7, 7, 19)]
    if t > .3: k = (t - .3) / .7; ring(s, cx, g, 8 + 44 * ease(k), 2.6 * (1 - k) + .5, GOLD, .95 - .4 * k, .32, late, 5); cracks(s, cx, g, 46, k, GOLD, 3)
    def big(X, Y):
        a, e = (X - cx) / r, (Y - y) / (r * squash); d = math.hypot(a, e)
        if d > 1 or noise(X * .22, Y * .22, 7) < late * 1.1 - .05: return None
        light = .62 - (a * .5 + e * .7) * .34
        if d > .86: return light + (.24 if a + e < 0 else -.2)
        if d > .78: return .24
        sign = abs(a) ** .62 + abs(e) ** .62 < .84 and math.hypot(a, e) > .13; return .98 if sign else light - .08 + (noise(X * .3, Y * .3, 2) - .5) * .12
    s.field(big, GOLD, (cx - r - 1, y - r - 1, cx + r + 1, y + r + 1))
    for i in range(13):
        k = (t - .3 - noise(i, 4, 4) * .12) / .62; a = -2.9 + i * .23
        if 0 < k < 1: d = 50 * ease(k) * (.7 + .5 * noise(i, 9, 2)); coin(s, cx + math.cos(a) * d, g - 14 + math.sin(a) * d * 1.15 + 34 * k * k, k * 11 + i, 4.2 - k)
    if .28 < t < .5: [s.star(cx + a, y + e, 6, GOLD) for a, e in ((-25, -14), (24, -18), (14, 22))]
    lamp(cx, g - 24, 72, 'l'); keep(f'fx_big_HR000-{f}', cx, g)


def warrior_great(f, n):
    """Down from above with everything there is: the blade's track stands like a gate of fire and the ground breaks."""
    t = (f + .7) / n; s = Sheet(140, 140); cx, cy = 40, 84; g = 105; ahead, up, age = leap(f, .8, .5, .2, .38); T = (age - .08) / .285      # the blade comes down with the hero
    if T > 0: crescent(s, cx + ahead, cy - up, 66, 30, -140, 22, T, BLAZE, seed=21, fade=.56); crescent(s, cx + ahead, cy - up, 67, 10, -136, 22, T + .03, STEEL_, seed=22, fade=.42); crescent(s, cx + ahead, cy - up, 40, 7, -116, 14, T - .06, BLAZE, seed=23)
    if age > .18:
        k = (age - .18) / .32; cracks(s, cx + 44, g, 46, k, BLAZE, 8)
        for i in range(9):                                                        # tongues of fire out of the gaps
            x = cx + 8 + i * 9; h = (15 + 21 * noise(i, 6, 3)) * math.sin(min(1, k * 1.15 + .04 * (i % 3)) * math.pi) * (1 - abs(i - 4) * .11); b = g + 5 - round((i - 4) ** 2 * .45) - i % 2 * 2       # they stand in a bow, not in a row
            if h > 2: s.field(lambda X, Y: None if not 0 <= (b - Y) / h <= 1 or abs(X - x - math.sin((b - Y) * .22 + f * 1.4 + i) * 2.6 * (b - Y) / h) > 5.2 * (1 - (b - Y) / h) ** .7 * min(1, .35 + (b - Y) * .3) else 1.05 - .75 * (b - Y) / h - abs(X - x) * .07, BLAZE, (x - 9, b - h, x + 9, b + 1))
    sparks(s, cx + 40, g - 6, 24, 10, 66, (age - .18) / .34, BLAZE, (-165, -15), 9, 1.5, 22); lamp(cx + 40, cy, 80, 'f'); keep(f'fx_big_HR001-{f}', cx, cy)


def archer_great(f, n):
    """The wind itself is drawn and let go: a spiral as tall as the hero, leaves torn along in it."""
    t = (f + .7) / n; s = Sheet(132, 92); cx, cy = 20, 46; late = max(0, (t - .55) / .45)
    for i in range(5): k = t * 1.5 - i * .13; (0 < k < 1) and s.field(lambda x, y: None if abs(math.hypot((x - 30 - i * 15 - k * 18) / .36, y - cy) - (6 + (30 - i * 3) * ease(k))) > 2.8 - k * 1.8 or noise(x * .25, y * .25, i) < k * .8 - .12 else 1.02 - k * .7, GALE)
    for q in range(3):
        for i in range(90):
            u = i / 90
            if u > ease(t * 2) or noise(i * .2, q, 6) < late: continue
            a = u * 9 + q * math.tau / 3 - t * 9; y = cy + math.sin(a) * (4 + 17 * u); near = math.cos(a) > 0; [s.dot(cx + 8 + u * 98, y + e, GALE[(4 if near else 2) - (e > 0)]) for e in range(1 + near + (u > .5))]
    for i in range(10):
        k = t * 1.3 - noise(i, 2, 8) * .4
        if 0 < k < .9: x = cx + 14 + k * 92; y = cy + math.sin(i * 1.9 + k * 6) * (8 + 20 * k); [s.dot(x + a, y + e, GALE[3 + (a + e) % 2]) for a, e in ((0, 0), (1, 0), (2, -1), (1, 1), (-1, 1))]
    sparks(s, 34, cy, 16, 4, 60, t, GALE, (-34, 34), 25, 1.4); lamp(62, cy, 62, 'g'); keep(f'fx_big_HR002-{f}', cx, cy)


def mage_great(f, n):
    """A great circle opens overhead and a star falls through it."""
    t = (f + .7) / n; s = Sheet(128, 168); c, top, g = 64, 30, 142; grow = ease(t * 3); torn = max(0, (t - .6) / .4) * 1.1
    for y0, R, fl in ((top, 50 * grow, .34), (g, 46 * ease(t * 2.2 - .3), .34)):
        if R < 4: continue
        ring(s, c, y0, R, 2.0, ARCANE, .8, fl, torn, 1); ring(s, c, y0, R * .78, 1.2, ARCANE, .58, fl, torn, 2); ring(s, c, y0, R * .4, 1.0, ARCANE, .7, fl, torn, 3)
        for i in range(14):
            a = i * math.tau / 14 + t * 2; x, y = c + math.cos(a) * R * .89, y0 + math.sin(a) * R * .89 * fl
            if noise(i, 3.3, 8) > torn: [s.dot(x + q[0], y + q[1], ARCANE[4]) for q in ((0, 0), (1, 0), (0, -1), (-1, -1), (1, -2))[:2 + i % 4]]
        if torn < .4: q = [(c + math.cos(j * math.tau / 5 * 2 + t) * R * .77, y0 + math.sin(j * math.tau / 5 * 2 + t) * R * .77 * fl) for j in range(5)]; [s.streak(*q[j], *q[(j + 1) % 5], ARCANE, .6, .66) for j in range(5)]
    fall = max(0, min(1, (t - .12) / .26)); y = top + (g - 14 - top) * fall * fall
    if 0 < fall < 1:
        s.field(lambda X, Y: None if Y > y or Y < top or abs(X - c) > 9 * ((Y - top) / max(1, y - top)) ** .8 + (noise(X * .2, Y * .12 + t * 8, 5) - .5) * 4 else .3 + .6 * (Y - top) / max(1, y - top) - abs(X - c) * .03, ARCANE); s.field(lambda X, Y: None if math.hypot(X - c, Y - y) > 11 + 3 * noise(math.atan2(Y - y, X - c) * 3, f, 2) else 1.15 - math.hypot(X - c, Y - y) * .05, ARCANE)
    k = (t - .36) / .5
    if 0 < k < 1:
        core = 34 * math.sin(k ** .6 * math.pi) ** .7
        def burst(X, Y):
            dx, dy = X - c, (Y - g + 16) / .92; r = math.hypot(dx, dy); a = math.atan2(dy, dx); spike = core * (.6 + 1.0 * abs(math.cos(a * 4)) ** 16 + .5 * abs(math.cos(a * 4 + math.pi / 2)) ** 10); return None if r > spike or spike < 1 else 1.14 - .84 * r / spike + (drift(X * .25, Y * .25, f) - .5) * .22
        s.field(burst, ARCANE)
    sparks(s, c, g - 14, 26, 10, 66, (t - .34) / .66, ARCANE, seed=33, size=1.6); lamp(c, g - 24, 84, 'v'); keep(f'fx_big_HR003-{f}', c, g)


def paladin_great(f, n):
    """Heaven opens: a cross of light comes down on the foe, and wings open on either side."""
    t = (f + .7) / n; s = Sheet(152, 160); cx, g = 76, 140; up = math.sin(min(1, t * 1.15) * math.pi) ** .5 if t < .86 else 0; torn = max(0, (t - .56) / .44) * 1.1; mid = g - 66 - 110 * (1 - min(1, t / .34) ** 2)
    if up > .05: s.field(lambda x, y: None if abs(x - cx) > 25 * up * (.5 + .5 * y / g) + (noise(x * .1, y * .1 + t * 9, 3) - .5) * 5 or y < noise(x * .4, f, 4) * 34 * t or (y > g - 3 and abs(x - cx) > 18) else .70 - .56 * abs(x - cx) / 26 / up - (.2 if noise(x * .35, 1, 6) < .36 else 0), HOLY, (cx - 30, 0, cx + 30, g), 165)
    k = ease((t - .3) * 1.9)
    if t > .3: [ring(s, cx, g, q + r * k, w, HOLY, .95 - .4 * t, .3, torn, 5 + i) for i, (q, r, w) in enumerate(((8, 58, 2.4), (5, 40, 1.6), (2, 24, 1.4)))]
    spread = ease((t - .3) * 3.4)
    if spread > .05 and torn < 1:
        for e in (-1, 1):                                                         # wings: rows of feathers fanned out from the cross
            for row, (count, L, w, hot) in enumerate(((8, 58, 3.6, .62), (7, 42, 3.2, .8), (5, 27, 2.8, .97))):
                for i in range(count):
                    a = math.radians(-66 + (i * 88 / count) * spread + 6); l = L * spread * (1 - .05 * i); x0, y0 = cx + e * (7 + i * 1.6), mid + 4 + i * 2.2 - row * 1.5; x1, y1 = x0 + e * math.cos(a) * l, y0 + math.sin(a) * l
                    def feather(X, Y):
                        ux, uy = (x1 - x0) / l, (y1 - y0) / l; q = ((X - x0) * ux + (Y - y0) * uy) / l; d = (Y - y0) * ux - (X - x0) * uy
                        if not 0 <= q <= 1 or abs(d) > w * min(1, (1 - q) * 3 + .1) or noise(X * .2, Y * .2, 9) < torn: return None
                        return hot - (.3 if d * e > w * .3 else 0) + .12 * q - (.12 if abs(d) < .6 else 0)
                    if l > 4: s.field(feather, HOLY, (min(x0, x1) - 5, min(y0, y1) - 5, max(x0, x1) + 5, max(y0, y1) + 5))
    h = 1
    for grow, hot in ((2.4, .1), (1.2, .5), (0, 1)):
        wide = 4.6 * (1 - torn * .7); s.field(lambda x, y: hot if noise(x * .3, y * .3, 2) > torn * 1.2 - .2 and ((abs(x - cx) < wide + grow and mid - 40 * h - grow < y < mid + 52 * h + grow) or (abs(y - mid + 12) < wide + grow and abs(x - cx) < 26 * h + grow)) else None, HOLY)
    if .3 < t < .7: s.star(cx, mid - 12, round(15 * math.sin((t - .3) / .4 * math.pi)), HOLY)
    if .32 < t < .56: s.star(cx, g - 14, round(26 * math.sin((t - .32) / .24 * math.pi)), HOLY)
    for i in range(18):
        q = t * 1.25 - noise(i, 1.5, 2) * .5
        if 0 < q < .8: s.star(cx + (noise(i, 7.7, 3) - .5) * 110, g - q * 110 * (.5 + noise(i, 2.2, 4)), 1 + (i % 3 == 0 and q < .5), HOLY, 4)
    lamp(cx, mid, 88, 'w'); keep(f'fx_big_HR004-{f}', cx, g)


def assassin_great(f, n):
    """Gone, and there are six cuts in the air before anybody has seen one."""
    t = (f + .7) / n; s = Sheet(128, 120); c, q = 64, 60; late = max(0, (t - .62) / .38)
    for i in range(16):
        k = t * 1.15 - i * .03; X = c + (noise(i, 1, 6) - .5) * 86; Y = q + (noise(i, 2, 6) - .5) * 76 - k * 9; r = 12 * math.sin(max(0, min(1, k)) * math.pi) * (.6 + noise(i, 3, 6))
        if r > 1: s.field(lambda x, y: None if math.hypot(x - X, y - Y) + (noise(x * .3, y * .3, i) - .5) * 8 > r else .06 + .2 * (noise(x * .25, y * .25 + t * 4, 8) > .55), SHADE, (X - r - 5, Y - r - 5, X + r + 5, Y + r + 5))
    for i, a in enumerate((28, 152, -38, 96, -8, 218)):
        k = t * 1.7 - i * .15
        if k <= 0: continue
        b = math.radians(a); ux, uy = math.cos(b), math.sin(b); L = 104 - i % 2 * 14; x0, y0 = c - ux * L / 2 - uy * (i % 3 - 1) * 7, q - uy * L / 2 + ux * (i % 3 - 1) * 7; end, start = L * ease(k * 2.6), L * ease((k - .5) * 1.3)
        def cut(x, y):
            v = (x - x0) * ux + (y - y0) * uy; w = max(0, min(1, v / L)); d = abs((y - y0) * ux - (x - x0) * uy - math.sin(w * math.pi) * 6)
            if not start <= v <= end: return None
            half = 5.4 * math.sin(w * math.pi) ** .7 * (1 - late * .8) + .3; return None if d > half or noise(x * .3, y * .3, i) < late * .9 - .1 else 1.12 - .95 * d / half
        s.field(cut, SHADE)
    if .5 < t < .86: s.star(c, q, round(24 * (1 - abs(t - .64) * 4)), SHADE)
    sparks(s, c, q, 20, 8, 58, t - .25, SHADE, seed=43, size=1.4); lamp(c, q, 60, 'v'); keep(f'fx_big_HR005-{f}', c, q)


def dragon_great(f, n):
    """The whole dragon comes: neck, wings and head of fire, and a breath that reaches over the foe."""
    t = (f + .7) / n; s = Sheet(176, 132); cx, cy = 26, 84; k = ease(t * 1.8); late = max(0, (t - .62) / .38); X, Y = cx + 24 + 44 * k, cy - 34 * math.sin(min(1, t * 1.25) * math.pi * .62) + 10 * k; size = (.7 + .85 * k) * (1 if t < .8 else 1 - (t - .8)); jaw = 3 + 8 * math.sin(min(1, t * 1.35) * math.pi)
    P = lambda *q: [(X + a * size, Y + e * size) for a, e in q]; lick = lambda i, a: math.sin(i * 2.3 + f * 1.9) * a
    beat = math.sin(t * 5.4) * 12; ahead, rise, _ = leap(f, .95, .45, .24, .38)       # the neck comes out of the spear, wherever that is
    for far, (ox, tone) in enumerate(((-6, .5), (4, .78))):                       # wings behind the neck
        bx, by = X - 30 * size + ox, Y + 12 * size; tip = (bx - 26 * k - 8 * far, by - 62 * k + beat); fingers = [(bx - 44 * k, by - 44 * k + beat * .7), (bx - 48 * k, by - 22 * k + beat * .4), (bx - 36 * k, by - 2)]
        poly = [(bx + 10, by + 2), (bx + 4, by - 30 * k + beat * .5), tip]
        for i, p_ in enumerate(fingers): last = poly[-1]; poly += [((last[0] + p_[0]) / 2 + 9 * k, (last[1] + p_[1]) / 2 + 5 * k), p_]
        solid(s, [poly], BLAZE, tone, 9, .26, t, 12 + far, late); [s.streak(bx + 6, by - 8, *p_, BLAZE, 1.8, .95 - late * .5) for p_ in [tip] + fingers[:2]]
    neck = lambda u, x0=cx + 4 + ahead, y0=cy - rise: (x0 + (X - 8 * size - x0) * u, y0 + (Y + 2 - y0) * u ** 1.6 - math.sin(u * math.pi) * -9)
    solid(s, [[(neck(i / 10)[0], neck(i / 10)[1] - (3 + i * 1.15) * size + lick(i, 2)) for i in range(11)] + [(neck(i / 10)[0], neck(i / 10)[1] + (3 + i * 1.05) * size + lick(i + 5, 2)) for i in range(10, -1, -1)]], BLAZE, .84, 10, .24, t, 3, late * .8)
    for i in range(7): x0, y0 = neck(1 - i * .12); y0 -= (13 - i) * size * .8; s.streak(x0, y0 + 3, x0 - 13 * size, y0 - (11 - i + lick(i, 3)) * size, BLAZE, 3, .8 - late * .5)
    upper = P((-16, -10), (-9, -15), (0, -15), (7, -11), (17, -9.4), (25, -8), (29, -3.4), (28, .4), (23, -.6), (22, 3), (19.6, -.4), (14, -.2), (12.6, 3), (10, 0), (2, 2), (-10, 8)); lower = P((-12, 5), (0, 4 + jaw * .4), (9, 4 + jaw), (12, 1.4 + jaw), (13.4, 4.6 + jaw), (19, 4 + jaw), (21, 1.6 + jaw), (22.4, 5.4 + jaw), (17, 9 + jaw), (4, 11 + jaw), (-10, 11))
    horns = [P((-9, -12), (-18, -19), (-31, -22), (-22, -14), (-14, -7)), P((-2, -14), (-9, -24), (-20, -31), (-13, -20), (-8, -12))]
    solid(s, horns, BLAZE, .82, 5, .1, t, 4, late); solid(s, [lower], BLAZE, .9, 8, .14, t, 5, late); solid(s, [upper], BLAZE, 1.0, 9, .16, t, 6, late)
    if late < .6:
        a, e = X + 5 * size, Y - 8 * size; s.field(lambda x, y: 1 if abs(x - a) < 3.4 * size and abs(y - e + (x - a) * .35) < 1.6 * size else None, HOLY); [s.dot(a + 1, e + q, '4a0c20') for q in (-2, -1, 0, 1)]; [s.dot(X + 25 * size + q, Y - 5 * size, '4a0c20') for q in (0, 1)]
        mx, my, far = X + 10 * size, Y + (3 + jaw * .4) * size, 74 * ease((t - .16) * 2)
        def breath(x, y):
            u = (x - mx) / max(1, far)
            if not 0 <= u <= 1: return None
            half = (2 + jaw * .4 + u * 19) * min(1, (1 - u) * 3) * min(1, .3 + u * 6); d = abs(y - my - u * u * 14 - math.sin(u * 7 - f * 1.7) * 2.4 * u) / max(.5, half); n_ = noise(x * .13 - f * 1.3, y * .22, 2)
            return None if d > .72 + n_ * .5 or n_ < u * .5 - .14 + late * .6 else 1.16 - .5 * d - .5 * u + (n_ - .5) * .3
        if far > 4: s.field(breath, BLAZE)
    sparks(s, X, Y, 26, 8, 70, t, BLAZE, (-160, 90), 52, 1.5, -12); lamp(X + 20, Y + 6, 88, 'f'); keep(f'fx_big_HR006-{f}', cx, cy)


#        how long in the old pictures, and who draws it
BLOWS = {'HR000': (8, merchant), 'HR001': (8, warrior), 'HR002': (7, archer), 'arrow': (8, arrow), 'HR003': (10, mage), 'HR004': (10, paladin), 'HR005': (8, assassin), 'HR006': (9, dragon),
         'big_HR000': (12, merchant_great), 'big_HR001': (11, warrior_great), 'big_HR002': (10, archer_great), 'big_HR003': (13, mage_great), 'big_HR004': (13, paladin_great), 'big_HR005': (12, assassin_great), 'big_HR006': (13, dragon_great)}


# ---- where it lands --------------------------------------------------------------------------------------------------------------------

def hit(who, ramp, kind, f, n=6):
    t = (f + .6) / n; s = Sheet(48, 48); c = 24; ring(s, c, c, 6 + 14 * ease(t), 1.7 * (1 - t) + .4, ramp, .62 - t * .4, .82, .46 + t * .4, 6); r = 21 * math.sin(min(1, t * 1.5) * math.pi) ** .7 if t < .66 else 0; spin = {'coin': .2, 'slash': .75, 'leaf': 0, 'star': .4, 'cross': 0, 'cut': -.6, 'flame': 1.2}[kind]
    def flash(x, y):
        dx, dy = x - c, y - c; d = math.hypot(dx, dy); a = math.atan2(dy, dx) + spin; long = .24 + .8 * abs(math.cos(a)) ** 22 + .5 * abs(math.sin(a)) ** 22 + .34 * abs(math.cos(a * 2 + math.pi / 2)) ** 12
        q = r * long * (.86 + .3 * noise(a * 2.2 + 9, 1.5, 7)); return None if q < .8 or d > q else 1.2 - .8 * d / q
    s.field(flash, ramp); sparks(s, c, c, 12, 6, 24, t, ramp, seed=60 + len(who), size=1.3)
    if kind == 'coin' and t < .9: [coin(s, c + math.cos(a) * 18 * ease(t), c - 13 * math.sin(t * 3) + math.sin(a) * 9 * t, t * 9 + a, 2.6) for a in (.4, 2.0, 3.6)]
    if kind == 'leaf': [[s.dot(c + math.cos(a + t * 2) * 20 * ease(t) + q, c + math.sin(a + t * 2) * 16 * ease(t) - abs(q) + 1, GALE[3 + (q < 1)]) for q in (-1, 0, 1, 2)] for a in (0, 1.6, 3.1, 4.7)]
    if kind == 'cross' and r > 2: s.field(lambda x, y: 1 if (abs(x - c) < 2 and abs(y - c) < r * .9) or (abs(y - c + 3) < 2 and abs(x - c) < r * .62) else None, ramp)
    if kind == 'cut' and t < .75: s.streak(c - 18, c + 12 - t * 4, c + 19, c - 13, ramp, 2.2 * (1 - t), 1)
    lamp(c, c, 24, {'coin': 'l', 'slash': 'f', 'leaf': 'g', 'star': 'v', 'cross': 'w', 'cut': 'v', 'flame': 'f'}[kind]); keep(f'fx_hit_{who}-{f}', c, c)


HITS = (('HR000', GOLD, 'coin'), ('HR001', BLAZE, 'slash'), ('HR002', GALE, 'leaf'), ('HR003', ARCANE, 'star'), ('HR004', HOLY, 'cross'), ('HR005', SHADE, 'cut'), ('HR006', BLAZE, 'flame'))


def one(name, fps=FPS):
    """Every picture of one blow. Each shows the middle of the moment it is seen for; the arrow comes round again."""
    global number
    if name in BLOWS:
        n, draw = BLOWS[name]; count = round(n * fps / OLD)
        for number in range(count): draw(number * n / count if name == 'arrow' else (number + .5) * OLD / fps - .7, n)
    else:
        who, *how = next(h for h in HITS if 'hit_' + h[0] == name)
        for number in range(round(6 * fps / HIT_OLD)): hit(who, *how, (number + .5) * HIT_OLD / fps - .6)
    number = None


NAMES = [*BLOWS, *('hit_' + h[0] for h in HITS)]


if __name__ == '__main__':
    rows = []; z = 2
    for n in NAMES: kit.parts.clear(); one(n, OLD); rows.append([q[0] for q in kit.parts.values()])
    W = max(sum(p.width for p in r) for r in rows) * z; H = sum(max(p.height for p in r) for r in rows) * z; out = Image.new('RGB', (W, H), (46, 48, 58)); y = 0
    for r in rows:
        x = 0
        for p in r: q = p.resize((p.width * z, p.height * z), 0); out.paste(q, (x, y), q); x += q.width
        y += max(p.height for p in r) * z
    out.save(sys.argv[1]); print(out.size)
