"""Painters for the wide views of the opening story: banded skies, cauliflower clouds, faceted cliffs, conifers, blades of grass,
cobbles, rough stone walls and old bark. Everything is laid in clean steps of a ramp, with no dithering, on the picture in kit.im."""
import math, random
from PIL import Image
import kit
from clay import noise

hx = lambda s: tuple(int(s[i:i + 2], 16) for i in (0, 2, 4))
ramp = lambda s: [hx(q) for q in s.split()]
lerp = lambda a, b, t: tuple(round(p + (q - p) * t) for p, q in zip(a, b))
clip = lambda v, lo=0, hi=1: max(lo, min(hi, v))


def pen(): return kit.im.load(), kit.im.width, kit.im.height


def heaven(stops, seed=1, foot=None, streaks=.5):
    """Flat bands with ragged, wind-drawn edges."""
    px, w, h = pen(); cols = ramp(stops); n = len(cols) - 1; foot = foot or h
    for y in range(h):
        for x in range(w):
            t = y / foot * n + (noise(x * .012, y * .20, seed) - .5) * 1.1 * streaks + (noise(x * .05, y * .55, seed + 3) - .5) * .5 * streaks
            k = clip(t, 0, n); i = int(k); px[x, y] = (cols[i] if k - i < .5 or i == n else lerp(cols[i], cols[i + 1], .5)) + (255,)


def orb(x, y, r, core, glow, rings=3, reach=1.55):
    """Sun or moon with flat rings of light."""
    px, w, h = pen(); core, glow = hx(core), hx(glow)
    for b_ in range(h):
        for a in range(w):
            d = math.hypot(a - x, b_ - y)
            if d <= r: px[a, b_] = core + (255,)
            elif d < r * reach ** rings: k = 1 - int(math.log(d / r, reach)) / rings; px[a, b_] = lerp(px[a, b_][:3], glow, .42 * k * k) + (255,)


def puffs(circles, tones, wrap=False, foot=None, sun=(-1, -1), fade=None):
    """A clump of round heads: a light rim towards the sun, then flat steps of shade below it. circles = (x, y, r)."""
    px, w, h = pen(); n = len(tones); box = (int(min(x - r for x, y, r in circles)) - 1, int(max(x + r for x, y, r in circles)) + 2, int(min(y - r for x, y, r in circles)) - 1, int(max(y + r for x, y, r in circles)) + 2)
    for y in range(max(0, box[2]), min(h, box[3], (foot if foot is not None else h) + 1)):
        for x in range(box[0], box[1]):
            deep = -1
            for cx, cy, r in circles:
                if (x - cx) ** 2 + (y - cy) ** 2 > r * r: continue
                k = 0
                while k < n - 1:                                               # the same head, smaller and moved out of the light
                    q = k + 1; s = r * (1.02 - .07 * q); ox, oy = cx - sun[0] * q * r * .085, cy - sun[1] * q * r * .145
                    if (x - ox) ** 2 + (y - oy) ** 2 > s * s: break
                    k += 1
                deep = k if deep < 0 else max(deep, k) if k and deep else min(deep, k) if (x - cx) ** 2 + (y - cy) ** 2 < (r * .80) ** 2 else max(deep, k)
            if deep < 0: continue
            X = x % w if wrap else x
            if not 0 <= X < w: continue
            c = tones[deep]
            if fade and foot: q = clip((y - foot + fade[1]) / fade[1]); c = lerp(c, fade[0], int(q * 5) / 5)
            px[X, y] = c + (255,)


def cumulus(banks, tones, seed, haze=None, wrap=True, sun=(-1, -1)):
    """banks = (middle, foot, width, height). Clumps stand behind each other, the small ones on top and at the ends."""
    dice = random.Random(seed); tones = ramp(tones); haze = hx(haze) if haze else tones[-1]
    for cx, foot, wide, tall in banks:
        clumps = []
        for i in range(max(3, int(wide / 26))):
            u = clip(dice.gauss(0, .42), -1, 1); rise = tall * (1 - abs(u) ** 1.7) * dice.uniform(.35, 1); clumps.append((foot - rise, cx + u * wide * .46, max(5, tall * dice.uniform(.16, .30) * (1 - abs(u) * .45))))
        for e, a, r in sorted(clumps):
            heads = [(a, e, r)] + [(a + math.cos(t) * r * dice.uniform(.75, 1.15), e - math.sin(t) * r * dice.uniform(.45, .85), r * dice.uniform(.42, .72)) for t in (math.pi * (k + dice.random() * .6) / 6 for k in range(6))]
            heads += [(a + dice.uniform(-1.5, 1.5) * r, e + r * dice.uniform(.2, .7), r * dice.uniform(.6, .95)) for _ in range(3)]; puffs(heads, tones, wrap, foot, sun, (haze, tall * .55))
        m = max(9, int(wide / max(2, tall * .13))); foots = [(cx + (i / m - .5) * wide * 1.02, foot - 1, max(2.5, tall * .15 * dice.uniform(.6, 1.2) * (1.25 - abs(i / m - .5) * 1.7))) for i in range(m + 1)]; puffs(foots, tones[1:], wrap, foot, sun, (haze, tall * .5))


def wisps(n, tones, seed, y0, y1, long=(30, 120), wrap=True):
    """Long thin clouds."""
    px, w, h = pen(); dice = random.Random(seed); tones = ramp(tones)
    for _ in range(n):
        y, L, x = dice.randint(y0, y1), dice.randint(*long), dice.randrange(w); fat = dice.randint(1, 3); c = dice.choice(tones)
        for j in range(fat):
            a, e = int(L * j * dice.uniform(.08, .2)), int(L * (1 - j * dice.uniform(.08, .25)))
            for i in range(a, e): X = (x + i) % w if wrap else x + i; 0 <= X < w and px.__setitem__((X, clip(y + j, 0, h - 1)), c + (255,))


def cliffs(masses, tones, seed, foot, haze, sunx=None, thick=1.0, moss=None, wrap=False, fall=1.5, blur=.85):
    """Standing rock: great buttresses with a lit and a shaded side, each cut into upright facets, with ledges where grass has
    taken hold. masses = (middle, top, half width, steepness); far ones first."""
    px, w, h = pen(); tones = ramp(tones); haze = hx(haze); moss = ramp(moss) if moss else None; dice = random.Random(seed); n = len(tones)
    for m, (cx, top, half, steep) in enumerate(masses):
        x = int(cx - half); side = 1 if sunx is None or sunx < cx else -1; rough = max(3, half * .12); butt, face, step = 0, 0, 0
        while x < cx + half:
            if butt <= 0:                                                    # the next buttress: which way it faces, and how far it stands out
                butt = dice.randint(3, 6); face = -face * dice.uniform(.6, 1) if face and dice.random() < .8 else dice.choice((-1, 1)) * dice.uniform(.5, 1); step = dice.uniform(-1, 1) * rough; shelf = [dice.uniform(.08, .95) * (foot - top) for _ in range(3)]
            butt -= 1; fw = max(2, int(dice.randint(3, 8) * thick)); u = (x + fw / 2 - cx) / half; env = top + (foot - top) * abs(clip(u, -1, 1)) ** steep + step * .8 + dice.uniform(-1, 1) * rough * .35; lit = .50 + .26 * face + dice.uniform(-.09, .09) - u * .14 * side; tilt = dice.uniform(-.5, .5); lean = dice.uniform(-.05, .05); crack = dice.uniform(.3, 1.2) * (foot - top)
            for i in range(fw):
                X = x + i; y0 = int(env + tilt * (i - fw / 2) + (1 if i in (0, fw - 1) else 0))
                for y in range(max(0, y0), min(h, foot)):
                    Q = int(X + (y - y0) * lean); Q = Q % w if wrap else Q
                    if not 0 <= Q < w: continue
                    d = (y - top) / max(1, foot - top); t = lit + (.13 if i == (0 if side > 0 else fw - 1) else 0) - (.26 if i == (fw - 1 if side > 0 else 0) and y - y0 < crack else 0) + (noise(X * .5, y * .06, seed + m) - .5) * .20 + (noise(X * .045, y * .06, seed + 7 + m) - .5) * .42
                    for s in shelf:
                        q = y - y0 - s - 3 * noise(X * .16, s, seed)
                        if 0 <= q < 1: t += .20
                        elif 1 <= q < 4: t -= .17
                    if y - y0 < 2: t += .20
                    c = tones[int(clip(t, 0, .999) * n)]
                    if moss and (y - y0 < 2 + 6 * noise(X * .2, m, seed) or any(-4 * noise(X * .3, s, seed) < y - y0 - s - 3 * noise(X * .16, s, seed) <= 0 for s in shelf)) and noise(X * .09, y * .07, seed + 11) > .40: c = moss[int(clip(lit + .10 + (noise(X * .9, y * .9, seed) - .5) * .5, 0, .999) * len(moss))]
                    k = clip(d, 0, 1) ** fall * blur; px[Q, y] = lerp(c, haze, int(k * 9) / 9) + (255,)
            x += fw


def conifers(line, tones, seed, tall, step=5, haze=None, wrap=False, x0=0, x1=None, lit=-1):
    """A stand of firs, the back row first. line(x) gives the ground; tall = (low, high)."""
    px, w, h = pen(); tones = ramp(tones); dice = random.Random(seed); n = len(tones); trees = sorted((dice.uniform(-3, 5), dice.uniform(x0, x1 or w), dice.uniform(*tall)) for _ in range(int(((x1 or w) - x0) / step * 1.6)))
    for down, cx, H in trees:
        g = line(cx) + down; k = dice.uniform(-.08, .10); tier = max(3, H / 6)
        for j in range(int(H)):
            y = int(g - H + j); f = j / H; half = H * .27 * f ** .85 * (.55 + .45 * (j % tier) / tier) + .4
            for i in range(-int(half + .5), int(half + .5) + 1):
                X = int(cx + i); X = X % w if wrap else X
                if not (0 <= X < w and 0 <= y < h): continue
                t = .52 + lit * i / max(1, half) * .30 + k - .22 * ((j % tier) < 1.2) + (noise(X * .7, y * .8, seed) - .5) * .36 - f * .14; c = tones[int(clip(t, 0, .999) * n)]; px[X, y] = (lerp(c, haze, .35 * f) if haze else c) + (255,)


def crowns(spots, tones, seed, sun=(-1, -1), haze=None, wrap=False):
    """Leafy trees far off: ragged heads of leaves with the light on one shoulder. spots = (x, ground, radius); tones run light to dark."""
    px, w, h = pen(); dice = random.Random(seed); tones = ramp(tones); n = len(tones); haze = hx(haze) if haze else None
    for x, g, r in sorted(spots, key=lambda q: q[1]):
        for j in range(int(r * .9)):
            X = int(x) % w if wrap else int(x)
            if 0 <= X < w and 0 <= g - j < h: px[X, int(g - j)] = tones[-1] + (255,)
        heads = [(x + dice.uniform(-.75, .75) * r, g - r * dice.uniform(.75, 1.55), r * dice.uniform(.42, .66)) for _ in range(6)] + [(x, g - r * 1.2, r * .78)]; lo = g - r * .35; top = min(e - q for a, e, q in heads)
        for Y in range(int(top) - 1, int(lo) + 1):
            for A in range(int(x - r * 1.7), int(x + r * 1.7) + 1):
                best = None
                for a, e, q in heads:
                    d = math.hypot(A - a, Y - e) / q + (noise(A * .9, Y * .9, seed) - .5) * .5
                    if d < 1: t = ((A - a) * -sun[0] + (Y - e) * -sun[1] * 1.3) / q * .24; best = t if best is None else min(best, t)
                X = A % w if wrap else A
                if best is None or not (0 <= X < w and 0 <= Y < h): continue
                t = .40 + best + (Y - top) / max(1, lo - top) * .26 + (noise(A * .8, Y * 1.1, seed + 5) - .5) * .5; c = tones[int(clip(t, 0, .999) * n)]; px[X, Y] = (lerp(c, haze, .3) if haze else c) + (255,)


def meadow(line, tones, seed, foot=None, light=None, near=1.0, wrap=False, tufts=1.0, x0=0, x1=None):
    """Grass: broad patches first, then blade after blade, longer and stronger towards the viewer."""
    px, w, h = pen(); tones = ramp(tones); n = len(tones); dice = random.Random(seed); foot = foot or h; x1 = x1 or w; area = 0
    glow = light or (lambda x, y: 0); tone = lambda x, y, d: .44 + (noise(x * .018, y * .045, seed) - .5) * .62 + (noise(x * .07, y * .16, seed + 2) - .5) * .30 - d * .16 + glow(x, y)
    for x in range(x0, x1):
        y0 = int(line(x))
        for y in range(max(0, y0), foot): d = (y - y0) / max(1, foot - y0); px[x, y] = tones[int(clip(tone(x, y, d) - .10, 0, .999) * n)] + (255,); area += 1
    spots = sorted((line(x) + dice.random() ** .8 * (foot - line(x)), x) for x in (dice.uniform(x0, x1) for _ in range(int(area / 15 * tufts))))
    for y, x in spots:
        d = (y - line(x)) / max(1, foot - line(x)); size = 2 + d * 6 * near; k = tone(x, y, d) + dice.uniform(-.02, .20)
        for _ in range(dice.randint(2, 4)):
            a = x + dice.uniform(-2, 2) * near; tall = size * dice.uniform(.6, 1.25); lean = dice.uniform(-.45, .45)
            for j in range(int(tall) + 1):
                X, Y = int(a + lean * j), int(y - j); X = X % w if wrap else X
                if 0 <= X < w and 0 <= Y < h: px[X, Y] = tones[int(clip(k - .26 + .34 * j / max(1, tall), 0, .999) * n)] + (255,)


def blooms(n, area, cols, seed, near=1.0, stem='1c4426'):
    """Small flowers in drifts. area(dice) gives a place."""
    px, w, h = pen(); dice = random.Random(seed); stem = hx(stem)
    for _ in range(n):
        x, y = area(dice); a, z = map(hx, dice.choice(cols))
        for _ in range(dice.randint(2, 5)):
            X, Y = int(x + dice.gauss(0, 5)), int(y + dice.gauss(0, 2.4)); s = near > 1.2 and dice.random() < .5
            for i, j, c in ((0, 2, stem), (0, 1, stem), (-1, 0, a), (1, 0, a), (0, -1, a), (0, 0, z)) + (((-2, 0, a), (2, 0, a), (0, 1, a), (-1, -1, a), (1, -1, a)) if s else ()):
                if 0 <= X + i < w and 0 <= Y + j < h: px[X + i, Y + j] = c + (255,)


def stones(rows, tones, seed, light=None, joint=0, wide=1.6, wrap=False, worn=.35):
    """Fitted stones, each with its own tone, a lit upper edge and a dark joint. rows = (y, height, x0, x1)."""
    px, w, h = pen(); tones = ramp(tones); n = len(tones) - 1; dice = random.Random(seed); glow = light or (lambda x, y: 0)
    for y0, tall, x0, x1 in rows:
        x = x0 - dice.uniform(0, tall * wide)
        while x < x1:
            L = max(3, tall * wide * dice.uniform(.6, 1.45)); base = dice.uniform(.34, .62); cut = [dice.random() < .55 for _ in range(4)]; drop = dice.choice((0, 0, 1)) if tall > 5 else 0
            for j in range(int(tall)):
                for i in range(int(L)):
                    X, Y = int(x) + i, int(y0) + j; Q = X % w if wrap else X
                    if not (0 <= Q < w and 0 <= Y < h and x0 <= X < x1): continue
                    edge = i == 0 or j >= tall - 1 or (tall > 4 and ((i, j) in ((1, 0), (int(L) - 1, 0)) and cut[0] or (i, j) in ((1, int(tall) - 2), (int(L) - 1, int(tall) - 2)) and cut[1])) or (drop and j == 0)
                    if edge: px[Q, Y] = tones[joint] + (255,); continue
                    t = base + (.24 if j <= drop else .10 if i <= 1 else -.16 if j >= tall - 2 or i >= int(L) - 1 else 0) + (noise(X * .5, Y * .6, seed) - .5) * worn + glow(X, Y); px[Q, Y] = tones[1 + int(clip(t, 0, .999) * n)] + (255,)
            x += int(L)


def wall(x0, x1, y0, y1, tones, seed, size=9, **k):
    """A dry stone wall: courses of uneven height."""
    dice = random.Random(seed); y, rows = y0, []
    while y < y1: t = min(y1 - y, round(size * dice.uniform(.7, 1.25))); rows.append((y, max(3, t), x0, x1)); y += max(3, t)
    stones(rows, tones, seed + 1, **k)


def path(left, right, y0, y1, tones, seed, near=8, far=2.5, **k):
    """Cobbles that grow towards the viewer. left(y) and right(y) are its edges."""
    y, rows = y0, []
    while y < y1: t = far + (near - far) * (y - y0) / max(1, y1 - y0); rows.append((round(y), max(2, round(t)), round(left(y)), round(right(y)))); y += max(2, round(t))
    stones(rows, tones, seed, wide=1.9, **k)


def creep(edge, n, tones, seed, size=7, spread=5):
    """Tufts of grass over the edge of a path or the foot of a wall. edge(dice) gives a place."""
    px, w, h = pen(); tones = ramp(tones); k = len(tones); dice = random.Random(seed)
    for x, y in sorted((edge(dice) for _ in range(n)), key=lambda q: q[1]):
        base = dice.uniform(.25, .7); grow = dice.uniform(.6, 1.2) * size
        for _ in range(dice.randint(4, 8)):
            a, lean, tall = x + dice.uniform(-spread, spread), dice.uniform(-.6, .6), grow * dice.uniform(.5, 1.1)
            for j in range(int(tall) + 1):
                X, Y = int(a + lean * j * j / max(1, tall)), int(y - j)
                if 0 <= X < w and 0 <= Y < h: px[X, Y] = tones[int(clip(base - .28 + .42 * j / max(1, tall), 0, .999) * k)] + (255,)


def bark(left, right, y0, y1, tones, seed, lit=.28, twist=5):
    """An old trunk: long plates of bark parted by deep furrows that wander and join, each plate lit on its own edge."""
    px, w, h = pen(); tones = ramp(tones); n = len(tones)
    rib = lambda x, y, a: noise((x - a) * .24 + (noise(y * .022, 2, seed) - .5) * twist + (noise((x - a) * .08, y * .05, seed + 6) - .5) * 2.4, y * .026, seed)
    for y in range(max(0, y0), min(h, y1)):
        a, e = left(y), right(y)
        for x in range(max(0, int(a)), min(w, int(e) + 1)):
            u = (x - a) / max(1, e - a); r = rib(x, y, a); slope = r - rib(x + 1.5, y, a); f = noise((x - a) * .8, y * .16, seed + 4); t = .60 - abs(u - lit) * .62 - slope * 2.6 + (.10 if r > .55 else -.30 if r < .30 else 0) + (f - .5) * .34 - (.12 if noise((x - a) * .3, y * .5, seed + 9) > .74 else 0)
            if u > .95: t += .08
            px[x, y] = tones[int(clip(t, 0, .999) * n)] + (255,)


def planks(x0, x1, y0, y1, tones, seed, across=False, size=11, light=None):
    """Boards with grain, knots and dark gaps."""
    px, w, h = pen(); tones = ramp(tones); n = len(tones); dice = random.Random(seed); glow = light or (lambda x, y: 0); mark = {}
    for y in range(max(0, y0), min(h, y1)):
        for x in range(max(0, x0), min(w, x1)):
            a, e = (x, y) if across else (y, x); i = (e - (y0 if across else x0)) // size; j = (e - (y0 if across else x0)) % size
            if i not in mark: mark[i] = (dice.uniform(-.09, .09), dice.uniform(0, 99), dice.uniform(0, w if across else h), dice.uniform(3, size - 3))
            k, s, kx, ky = mark[i]; knot = math.hypot((a - kx) / 2.6, j - ky); g = noise(a * .035 + s, j * .75 + noise(a * .02, s, 3) * 3, seed); t = .46 + k + (g - .5) * .50 + (noise(a * .3, j * 1.1 + s, seed + 2) - .5) * .16 + (.20 if j == 1 else -.40 if j == 0 else 0) - (.26 if knot < 1.5 else .12 if knot < 2.6 else 0) + glow(x, y)
            px[x, y] = tones[int(clip(t, 0, .999) * n)] + (255,)


def beam(x0, y0, x1, y1, tones, seed, light=0):
    """A squared timber: lit upper or left arris, dark far edge."""
    px, w, h = pen(); tones = ramp(tones); n = len(tones); flat = x1 - x0 > y1 - y0
    for y in range(max(0, y0), min(h, y1)):
        for x in range(max(0, x0), min(w, x1)):
            a, j, size = (x, y - y0, y1 - y0) if flat else (y, x - x0, x1 - x0); t = .52 + light + (noise(a * .05, j * .8, seed) - .5) * .5 + (.30 if j == 0 else .12 if j == 1 else -.42 if j >= size - 1 else -.18 if j == size - 2 else 0); px[x, y] = tones[int(clip(t, 0, .999) * n)] + (255,)


def shafts(w, h, beams, col, strength=44, seed=1):
    """Slanting light, drawn as see-through steps. beams = (x at the top, width, slant)."""
    kit.begin(w, h); px = kit.im.load(); col = hx(col)
    for y in range(h):
        for x in range(w):
            k = 0
            for bx, wide, slant in beams: u = (x - bx - y * slant) / (wide * (1 + y / h * .8)); k += max(0, 1 - abs(u) * 1.0) ** .7 * (1 - y / h) ** .8 if abs(u) < 1 else 0
            if k > 0: px[x, y] = col + (int(min(1, k) * 4) * strength // 4,)


def edges(w, h, col, strength=150, reach=.62):
    """Darkness gathering in the corners."""
    kit.begin(w, h); px = kit.im.load(); col = hx(col)
    for y in range(h):
        for x in range(w): d = math.hypot((x / w - .5) * 1.08, (y / h - .46) * 1.0) / .72; k = clip((d - reach) / (1 - reach)); px[x, y] = col + (int(k * 7) * strength // 7,)


def mood(im, mul, add=(0, 0, 0), lit=True):
    """The same picture in another light; lamps and lit panes keep theirs."""
    im = im.copy(); q = im.load(); seen = {}
    for y in range(im.height):
        for x in range(im.width):
            p = q[x, y]
            if not p[3]: continue
            c = seen.get(p[:3])
            if c is None: hot = lit and p[0] > 195 and p[1] > 100 and p[0] - p[2] > 105; seen[p[:3]] = c = p[:3] if hot else tuple(min(255, round(v * m + a)) for v, m, a in zip(p, mul, add))
            q[x, y] = c + (p[3],)
    return im
