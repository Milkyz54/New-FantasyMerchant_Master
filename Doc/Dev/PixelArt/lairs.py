"""The first places where the bosses waited (since 2026-12-26 stages.py builds their rooms from the game's own tiles). splash.py and summon.py
still paint with what is in here. 480 by 270 pixels like the pages of the opening story, and the same brushes (vista.py, story.py). The boss stands in the middle with its feet at (240, 227), so the
sides and the sky tell the place. To see one again, name a folder for it:  python3 lairs.py some/where/ [names]"""
import math, os, random, sys
from multiprocessing import Pool
import kit
from kit import b, l, o, poly
from clay import Clay, noise
from leaves import boulder
import vista as v
from vista import clip, hx, lerp, mood
from story import W, H, TIMBER, barrel, begin, bough, ivy, put, rippled, small, turret, world

FIRE = '8c1a18 d0401c f47c26 ffb63e ffe27a fffbd8'; GHOST = '0c4a44 148a68 34cc84 86f4a4 d0ffcc ffffff'; VIOLET = '3a1470 6a28b0 a24ce4 d48cff f2ccff ffffff'
BONE = '3c3040 6e5a5c a48c7c d4bc98 f2e2bc fffbe6'; IRON = '0c0e1a 1c2032 343a50 565e74 8890a0 ccd4dc'; GOLD = '4a2010 8a4c18 c8842a f0b83c ffe07a fffad0'
line_ = lambda pts, col, w=1: l([(round(x), round(y)) for x, y in pts], col, w)
rgb = lambda s: hx(s) + (255,)


# ---- the ground, the rock and the light -----------------------------------------------------------------------------------------------------
_spots = {}
def cell(x, y, seed):
    """The nearest of many scattered points: its number, the way to it, and how far the next one is behind it."""
    a, e = math.floor(x), math.floor(y); best, second, got = 9, 9, None
    for j in (e - 1, e, e + 1):
        for i in (a - 1, a, a + 1):
            k = (i, j, seed); p = _spots.get(k)
            if p is None: d = random.Random(i * 7919 + j * 104729 + seed * 31); p = _spots[k] = (i + d.uniform(.12, .88), j + d.uniform(.12, .88), d.random())
            m = (x - p[0]) ** 2 + (y - p[1]) ** 2
            if m < best: second, best, got = best, m, p
            elif m < second: second = m
    return got[2], x - got[0], y - got[1], math.sqrt(second) - math.sqrt(best)


def rocks(inside, tones, seed, size=15, tall=1.0, light=None):
    """Broken rock wherever inside(x, y) says how deep a place lies in it (0 at its edge)."""
    px, w, h = v.pen(); t_ = v.ramp(tones); n = len(t_); glow = light or (lambda x, y: 0)
    for y in range(h):
        for x in range(w):
            d = inside(x, y)
            if d <= 0: continue
            k, a, e, gap = cell(x / size + noise(x * .05, y * .05, seed) * .8, y / (size * tall), seed); t = .40 + (k - .5) * .26 - a * .34 - e * .52 + (noise(x * .35, y * .35, seed) - .5) * .20 - (.34 if gap < .07 else 0) + (.20 if d < 2 else 0) + glow(x, y); px[x, y] = t_[int(clip(t, 0, .999) * n)] + (255,)


def slabs(y0, tones, seed, light=None, first=4, grow=.15, wide=2.3, worn=.38):
    rows, y = [], y0
    while y < H: t = first + (y - y0) * grow; rows.append((round(y), max(3, round(t)), 0, W)); y += max(3, round(t))
    v.stones(rows, tones, seed, light, wide=wide, worn=worn)


def crust(y0, tones, seed, melt=FIRE, crack=.10, light=None):
    """Black plates afloat on something that glows."""
    px, w, h = v.pen(); t_, m = v.ramp(tones), v.ramp(melt); glow = light or (lambda x, y: 0)
    for y in range(y0, h):
        d = y - y0 + 9; s = d * .62
        for x in range(w):
            k, a, e, gap = cell((x - 240) / s + 40 + noise(x * .04, y * .07, seed) * .5, math.log(d) * 3.4, seed); q = crack * (.7 + 1.1 * noise(x * .02, y * .05, seed + 3))
            if y - y0 < 12: px[x, y] = m[int(clip(.16 + (y - y0) * .02 + (noise(x * .05, y * .9, seed) - .5) * .9, 0, .75) * len(m))] + (255,) if noise(x * .05, y * .9, seed) > .52 else t_[int(clip(.16 + noise(x * .1, y * .7, seed + 1) * .3, 0, .999) * len(t_))] + (255,)
            elif gap < q: px[x, y] = m[int(clip(1.02 - gap / q * .85 + (noise(x * .2, y * .5, seed) - .5) * .3, 0, .999) * len(m))] + (255,)
            else: t = .38 + (k - .5) * .3 - a * .2 - e * .35 + (noise(x * .4, y * .8, seed) - .5) * .28 + (.34 if gap < q + .07 else 0) + glow(x, y); px[x, y] = t_[int(clip(t, 0, .999) * len(t_))] + (255,)


def soil(line, tones, seed, light=None, foot=H):
    """Trodden earth, broad patches and small stones."""
    px, w, h = v.pen(); t_ = v.ramp(tones); n = len(t_); dice = random.Random(seed); glow = light or (lambda x, y: 0)
    for x in range(w):
        y0 = int(line(x))
        for y in range(max(0, y0), foot): d = y - y0 + 6; t = .44 + (noise(x / (d * .7), y * .30, seed) - .5) * .55 + (noise(x / (d * .16) + 9, y * .8, seed + 1) - .5) * .30 + (.16 if y - y0 < 2 else 0) + glow(x, y); px[x, y] = t_[int(clip(t, 0, .999) * n)] + (255,)
    for _ in range(150):
        x = dice.randrange(w); y = line(x) + 3 + dice.random() ** .7 * (foot - line(x) - 4); r = 1 + (y - line(x)) / 34 * dice.uniform(.5, 1.3); g = clip(.56 + glow(x, y), 0, .99); b(x - r, y - r * .5, r * 2, r + 1, '%02x%02x%02x' % t_[max(0, int(g * n) - 3)]); b(x - r, y - r * .5, r * 2 - 1, max(1, r * .6), '%02x%02x%02x' % t_[min(n - 1, int(g * n) + 1)])


def dusk(ambient, lamps, dark=.30, seed=1, edge=.34):
    """Falls over all that is painted so far: a cool dark in the corners and pools of light, in flat steps. lamps = (x, y, reach, colour, strength)."""
    px, w, h = v.pen(); cool = tuple(q / 255 for q in hx(ambient)); L = [(x, y, r, tuple(q / 255 for q in hx(c)), s) for x, y, r, c, s in lamps]
    for y in range(h):
        for x in range(w):
            p = px[x, y]; r_ = (noise(x * .06, y * .10, seed) - .5) * .10; m = [dark + (1 - dark) * c * (1 - edge * clip(math.hypot((x / w - .5) * 1.7, (y / h - .5) * 1.3) - .35)) for c in cool]
            for a, e, r, c, s in L:
                k = 1 - math.hypot(x - a, (y - e) * 1.15) / r + r_
                if k > 0:
                    k = math.ceil(k * 6) / 6 * s
                    for i in range(3): m[i] += c[i] * k
            px[x, y] = tuple(min(255, round(p[i] * m[i])) for i in range(3)) + (p[3],)


def halo(x, y, r, col, strong=.42, rings=4, tall=1.0):
    """Flat rings of light in the air."""
    px, w, h = v.pen(); c = hx(col)
    for e in range(max(0, int(y - r * tall)), min(h, int(y + r * tall) + 1)):
        for a in range(max(0, int(x - r)), min(w, int(x + r) + 1)):
            d = math.hypot(a - x, (e - y) / tall) / r
            if d < 1: px[a, e] = lerp(px[a, e][:3], c, strong * math.ceil((1 - d) * rings) / rings) + (255,)


def made(w, h, paint):
    """A picture of its own, painted by paint()."""
    im, d = kit.im, kit.d; begin(w, h); paint(); got = kit.im; kit.im, kit.d = im, d; return got


# ---- what stands about ----------------------------------------------------------------------------------------------------------------------
def fire(x, g, r, high, seed=0, tones=FIRE):
    """A flame of ragged tongues, white at its heart."""
    px, w, h = v.pen(); t_ = v.ramp(tones); n = len(t_); dice = random.Random(seed)
    for sx, sr, sh in ((0, 1, 1), (-r * .62, .55, .62), (r * .60, .52, .70), (r * .1, .6, 1.18)):
        for j in range(int(high * sh)):
            t = j / (high * sh); half = r * sr * (1 - t) ** .8 * min(1, .62 + t * 2.4) * (.80 + .45 * noise(j * .4, seed + sx, 3)); cx = x + sx + (noise(j * .15 + seed * 3, sx, 4) - .5) * r * 1.5 * t
            for i in range(-math.ceil(half), math.ceil(half) + 1):
                u = abs(i) / max(.6, half)
                if u > 1: continue
                X, Y = round(cx + i), round(g - j); k = (1 - u ** 1.5) * (1.06 - t * .85) * sr ** .3 + (noise(X * .4, Y * .3, seed) - .5) * .18
                if 0 <= X < w and 0 <= Y < h: c = t_[int(clip(k, 0, .999) * n)]; old = px[X, Y][:3]; px[X, Y] = (c if sum(c) > sum(old) or old not in t_ else old) + (255,)
    for _ in range(int(r * .7)): b(x + dice.gauss(0, r), g - high * dice.uniform(.9, 1.7), 1, 1, tones.split()[dice.choice((2, 3, 4))])


def brazier(x, g, s=1.0, seed=0, tones=FIRE):
    """An iron bowl on three legs."""
    r = 12 * s; h = 25 * s
    for q in (-1, 0, 1): line_([(x + q * r * .45, g - h * .7), (x + q * r * .95, g)], '0c0e1a', 3); line_([(x + q * r * .45 - 1, g - h * .7), (x + q * r * .95 - 1, g - 1)], '565e74')
    px, w, H_ = v.pen(); t_ = v.ramp(IRON)
    for j in range(int(10 * s)):
        half = r * math.sqrt(max(0, 1 - (j / (10 * s)) ** 2))
        for i in range(-int(half), int(half) + 1):
            if 0 <= x + i < w: t = .62 - abs(i / r + .35) * .55 + (.3 if j < 2 else 0) - j * .02; px[int(x + i), int(g - h + j)] = t_[int(clip(t, 0, .999) * 6)] + (255,)
    for i in range(-int(r) + 2, int(r) - 1, 5): b(x + i, g - h + 3, 2, 2, '8890a0')
    fire(x, g - h, r * .82, 27 * s, seed, tones)


def torch(x, y, seed=0, tones=FIRE, s=1.0):
    """On a wall: a bracket, a wound stick and its flame."""
    b(x - 4, y + 9, 9, 3, '0c0e1a'); b(x - 3, y + 9, 7, 1, '565e74'); b(x - 2, y, 4, 16, '1c0f12'); b(x - 2, y, 2, 15, '673d28'); b(x - 3, y - 1, 6, 4, '3a2028'); b(x - 3, y - 1, 5, 1, '8f6641'); fire(x, y - 2, 5 * s, 16 * s, seed, tones)


def candle(x, g, high, tones=FIRE, wax='7c6a70 b8a498 e6d6bc fffbe6'):
    c = wax.split(); b(x - 2, g - high, 5, high, c[0]); b(x - 2, g - high, 4, high, c[1]); b(x - 1, g - high, 2, high, c[2]); b(x - 1, g - high, 1, high - 2, c[3]); b(x + 1, g - high + 2, 1, 4, c[2]); b(x - 3, g - 1, 7, 1, c[0]); t = tones.split(); b(x, g - high - 1, 1, 1, '1c0f12'); b(x - 1, g - high - 5, 3, 4, t[2]); b(x, g - high - 7, 1, 2, t[3]); b(x, g - high - 4, 1, 3, t[5])


_heads = {}
def skull(x, g, s=1.0, horns=0, eyes=None, tones=BONE, flip=False):
    """A skull, its chin at g; s = 1 is eleven pixels wide."""
    key = (s, horns, eyes, tones)
    if key not in _heads:
        def paint():
            k = Clay(120, 120); c = tones.split(); cx, cy = 60, 72; big = s >= 1.6; q = k.lump(z=2, soft=3 * s); q.ball(c, cx, cy - 5 * s, 6.2 * s, 5.4 * s); q.ball(c, cx, cy - 1.0 * s, 3.9 * s, 3.6 * s)
            if big: [q.ball(c, cx + d * 3.7 * s, cy - 2.3 * s, 2.3 * s, 1.7 * s) for d in (-1, 1)]
            for d in (-1, 1):
                if horns: k.lump(z=0).limb(c, *((cx + d * (4 + 8.6 * math.sin(t * 1.9) + horns * t * .5) * s, cy - (7.6 + 2 * t + (9 + horns * 1.6) * t * t) * s, max(.6, (2.2 - 1.9 * t) * s)) for t in (i / 8 for i in range(9))))
            k.fire(); d_ = kit.d; ink = '#1a0c1c'
            for d in (-1, 1):
                x, y, w_, h_ = cx + d * 2.8 * s, cy - 4.4 * s, 1.75 * s, 1.75 * s
                if big: d_.polygon([(x - w_, y - h_ * (.5 if d > 0 else .95)), (x + w_, y - h_ * (.95 if d > 0 else .5)), (x + w_ * 1.05, y + h_ * .4), (x + w_ * .3, y + h_), (x - w_ * .5, y + h_ * .95), (x - w_ * 1.05, y + h_ * .3)], fill=ink); d_.line([(x - w_, y - h_ * (.5 if d > 0 else .95) - 1), (x + w_, y - h_ * (.95 if d > 0 else .5) - 1)], fill='#' + c[4])
                else: e = max(1, round(1.35 * s)); d_.rectangle((round(x - e), round(y - e), round(x - e) + 2 * e - (s < 1.3), round(y - e) + 2 * e - (s < 1.3)), fill=ink)
                if eyes: e = max(1, .55 * s); d_.ellipse((x - e, y - e + .2 * s, x + e, y + e + .2 * s), fill='#' + eyes); d_.point((round(x), round(y)), fill='#fff4c0')
            if big: d_.polygon([(cx, cy - 3.0 * s), (cx - 1.0 * s, cy - 1.3 * s), (cx, cy - 1.7 * s), (cx + 1.0 * s, cy - 1.3 * s)], fill=ink); d_.line([(cx - 3.0 * s, cy + .4 * s), (cx + 3.0 * s, cy + .4 * s)], fill=ink); [d_.line([(cx + i * .95 * s, cy - .6 * s), (cx + i * .95 * s, cy + 1.7 * s)], fill='#' + c[0]) for i in range(-3, 4)]; [d_.line([(cx + (i + .3) * .95 * s, cy - .5 * s), (cx + (i + .3) * .95 * s, cy + .1 * s)], fill='#' + c[5]) for i in range(-3, 3)]; d_.line([(cx + 2.2 * s, cy - 9.6 * s), (cx + 1.4 * s, cy - 8.2 * s), (cx + 2.1 * s, cy - 7.2 * s)], fill='#' + c[1])
            else: d_.point((round(cx), round(cy - 1.7 * s)), fill=ink); [d_.line([(round(cx - 2 * s + i * 1.5 * s), round(cy + .4 * s)), (round(cx - 2 * s + i * 1.5 * s), round(cy + 1.6 * s))], fill='#3c2430') for i in range(4)]
        im = made(120, 120, paint); _heads[key] = im
    im = _heads[key]; im = im.transpose(0) if flip else im; kit.im.paste(im, (round(x) - 60, round(g) - 74 - round(1.2 * s)), im)


def heap(x, g, n, seed, s=1.0, tones=BONE):
    """Skulls and long bones, thrown together."""
    dice = random.Random(seed)
    for _ in range(n):
        a, e, t = x + dice.gauss(0, 5 * n ** .5 * s), g + dice.uniform(-2, 3), dice.uniform(-.5, .5); L = dice.uniform(9, 15) * s; c = tones.split(); p, q = (a - L / 2, e - t * L / 2), (a + L / 2, e + t * L / 2); line_([(p[0], p[1] + 1), (q[0], q[1] + 1)], c[1], 2); line_([p, q], c[3], 1); [b(z[0] - 1, z[1] - 1, 3, 3, c[3]) for z in (p, q)]
    rows = [(x + (i - (m - 1) / 2) * 11 * s + dice.uniform(-1, 1), g - r * 8 * s + dice.uniform(-1, 1)) for r, m in enumerate(range(max(1, round(n * .6)), 0, -1)) for i in range(m)][:n]
    for a, e in reversed(rows): skull(a, e, round(s * dice.choice((.9, 1, 1.1)), 1), flip=dice.random() < .5, tones=tones)


def column(x, wide, y0, y1, tones, seed, drum=24, worn=.30, flutes=5, cap=True, foot=True):
    """A fluted pillar of stone drums, lit from the left."""
    px, w, h = v.pen(); t_ = v.ramp(tones); n = len(t_); half = wide / 2
    for y in range(max(0, int(y0)), min(h, int(y1))):
        q = (y - y0) % drum; ring = int((y - y0) // drum)
        for i in range(wide):
            X = int(x - half + i); u = (i + .5) / wide
            if not 0 <= X < w: continue
            t = .80 - abs(u - .28) * .95 + .13 * math.sin(math.asin(clip(u * 2 - 1, -1, 1)) * flutes * 2) + (noise(ring * 7.7, 3, seed) - .5) * .12 + (noise(X * .3, y * .22, seed) - .5) * worn + (-.34 if q < 1 else .12 if q < 2 else 0); px[X, y] = t_[int(clip(t, 0, .999) * n)] + (255,)
    for on, top, way in ((cap, y0 - 12, 1), (foot, y1 - 2, -1)):
        if on: [v.stones([(round(top + (j * 4 if way > 0 else j * 4)), 4, round(x - half - e), round(x + half + e))], tones, seed + j, lambda a, _: .26 - abs((a - x) / wide + .22) * .5, wide=9) for j, e in enumerate((8, 5, 2) if way > 0 else (2, 5, 8))]


def arch(cx, foot, r, up, inner, tones, seed, thick=11, pointed=0.0, block=9, glow=0):
    """An opening in a wall with cut stones round it; inner(x, y) gives the colour of what lies behind."""
    px, w, h = v.pen(); t_ = v.ramp(tones); n = len(t_); cy = foot - up
    def far(x, y):                                                                                        # how far outside the opening, in pixels
        if y >= cy: return abs(x - cx) - r
        k = r * pointed; return max(math.hypot(x - cx + k, y - cy), math.hypot(x - cx - k, y - cy)) - r - k
    for y in range(max(0, int(cy - r * (1.4 + pointed) - thick)), min(h, foot)):
        for x in range(max(0, int(cx - r - thick - 1)), min(w, int(cx + r + thick + 2))):
            d = far(x, y)
            if d <= 0: px[x, y] = tuple(inner(x, y)[:3]) + (255,)
            elif d <= thick:
                if y < cy: a = math.atan2(cy - y, x - cx) * (r + thick / 2) / block; seg, edge = int(a), a % 1 < 1.4 / block
                else: seg, edge = 90 + int((foot - y) // block), (foot - y) % block == 0
                t = .42 + (noise(seg * 3.3, x > cx, seed) - .5) * .30 + (.24 if d > thick - 1.6 else -.16 if d < 1.6 else 0) + (.10 if x < cx else -.06) + (noise(x * .5, y * .5, seed) - .5) * .24 + (glow * (1 - d / thick)); px[x, y] = t_[0 if edge or d > thick - .8 else int(clip(t, 0, .999) * n)] + (255,)


def cloth(x, y, wide, tall, tones, seed, trim=GOLD, sign=None, folds=2.6, torn=9, rod=True):
    """A hanging banner: soft folds, a gilded border and a torn hem."""
    px, w, h = v.pen(); t_, g_ = v.ramp(tones), v.ramp(trim); n = len(t_); a0 = int(x - wide / 2)
    for i in range(wide):
        hem = tall - abs((i + .5) / wide - .5) * -8 - torn * noise(i * .22, 1, seed) - (torn * .8 if noise(i * .5, 4, seed) > .66 else 0)
        for j in range(int(hem)):
            X, Y = a0 + i, int(y + j)
            if not (0 <= X < w and 0 <= Y < h): continue
            f = math.sin(i / wide * folds * math.tau + math.sin(j * .05 + seed) * .7) * (.35 + .65 * min(1, j / 26)); t = .54 + .24 * f - j / tall * .20 + (noise(X * .4, Y * .12, seed) - .5) * .12; c = t_[int(clip(t, 0, .999) * n)]
            if 2 <= i <= 3 or wide - 4 <= i <= wide - 3: c = g_[int(clip(t, 0, .999) * len(g_))]
            if j < 3 or i in (0, wide - 1) or j >= hem - 1: c = t_[0]
            px[X, Y] = c + (255,)
    if rod: v.beam(a0 - 5, int(y - 4), a0 + wide + 5, int(y + 1), TIMBER, seed); [o(a0 + q, y - 1.5, 2.4, 2.4, 'c8842a') or b(a0 + q - 1, y - 3, 1, 1, 'ffe07a') for q in (-6, wide + 5)]
    if sign: sign(x, y + tall * .48)


def chain(x, y0, y1, hook=False):
    for i, y in enumerate(range(int(y0), int(y1), 4)): (b(x - 1, y, 3, 5, '0c0e1a'), b(x, y + 1, 1, 3, '8890a0')) if i % 2 else (b(x - 2, y, 5, 5, '0c0e1a'), b(x - 1, y, 3, 1, 'ccd4dc'), b(x - 1, y + 3, 3, 1, '565e74'), b(x - 1, y + 1, 1, 2, '8890a0'))
    if hook: line_([(x, y1), (x, y1 + 6), (x + 4, y1 + 9), (x + 6, y1 + 5)], '0c0e1a', 3); line_([(x, y1), (x, y1 + 6), (x + 4, y1 + 8), (x + 6, y1 + 5)], '8890a0')


def crystal(x, g, high, wide, lean, tones, seed=0):
    """A six-sided crystal in flat faces."""
    c = tones.split(); at = lambda u, q: (x + u * wide / 2 + q * high * lean, g - q * high); n = len(c); k = .80 + .06 * (seed % 3)
    for (p, r), col in zip(((-1, -.36), (-.36, .34), (.34, 1)), (3, 4, 1)): poly([at(p * .86, 0), at(p, k - .12 * abs(p)), at(0 if p < 0 < r else (p if abs(p) < abs(r) else r) * .2, 1), at(r, k - .12 * abs(r)), at(r * .86, 0)], c[min(n - 1, col)])
    poly([at(-1, k - .12), at(-.36, k - .04), at(.02, 1)], c[min(n - 1, 5)]); poly([at(-.36, k - .04), at(.34, k - .04), at(.02, 1)], c[min(n - 1, 4)]); poly([at(.34, k - .04), at(1, k - .12), at(.02, 1)], c[2])
    line_([at(-.36, 0), at(-.36, k - .04), at(.02, 1)], c[-1]); line_([at(.34, 0), at(.34, k - .04)], c[2]); line_([at(1, k - .12), at(.86, 0)], c[0]); line_([at(-.80, .08), at(-.88, k * .72)], c[-1]); line_([at(-.62, .35), at(-.66, k * .60)], c[-1])


def cluster(x, g, s, sets, seed):
    """Crystals grown from one root."""
    dice = random.Random(seed); n = 6
    for i in sorted(range(n), key=lambda i: -abs(i - 2.5)): u = (i - 2.5) / 2.5; crystal(x + u * 21 * s, g + abs(u) * -2 + dice.uniform(0, 3), s * (74 - 44 * abs(u)) * dice.uniform(.8, 1.1), s * dice.uniform(14, 20), u * .34, sets[i % len(sets)], i)
    dark = sets[0].split(); [boulder(x + (i - 2) * 11 * s, g + 2, 8 * s, 5 * s, seed + i, [dark[0], dark[0], dark[1], dark[1], dark[2], dark[2], dark[3]], False) for i in range(5)]


def mushroom(x, g, high, r, tones, seed=0, stem='1c2a3c 3c5464 7c98a0 c0d8d0 f4fff0'):
    """A glowing cap on a pale stem."""
    px, w, h = v.pen(); t_, s_ = v.ramp(tones), v.ramp(stem); dice = random.Random(seed)
    for j in range(int(high)):
        half = max(1.4, r * .24) * (1 + .5 * (j / high - .4) ** 2 * 3)
        for i in range(-int(half), int(half) + 1):
            X, Y = int(x + i + math.sin(j / high * 2) * 1.5), int(g - high + j)
            if 0 <= X < w and 0 <= Y < h: px[X, Y] = s_[int(clip(.66 - (i / half + .3) * .34 - (.35 if j < r * .3 else 0) + (noise(i, j * .3, seed) - .5) * .2, 0, .999) * 5)] + (255,)
    top = g - high
    for j in range(-int(r * .78), int(r * .30) + 1):
        half = r * math.sqrt(max(0, 1 - (j / (r * .80)) ** 2)) if j < 0 else r * (1 - (j / (r * .34)) ** 2 * .35)
        for i in range(-int(half), int(half) + 1):
            X, Y = int(x + i), int(top + j)
            if 0 <= X < w and 0 <= Y < h: t = .64 - (i / r + .3) * .30 - (j / r + .4) * .55 + (noise(X * .3, Y * .4, seed) - .5) * .16; px[X, Y] = t_[int(clip(t if j < r * .12 else .16 + .2 * (i % 3 == 0), 0, .999) * len(t_))] + (255,)
    for _ in range(int(r * .55)): a, e = dice.uniform(-.7, .6) * r, -dice.uniform(.1, .6) * r; (a / r) ** 2 + (e / r / .8) ** 2 < .7 and b(x + a, top + e, max(1, r * .16), max(1, r * .12), tones.split()[-1])


def snag(x, g, high, seed, tones, lean=0, wide=11):
    """A dead tree with clawing boughs."""
    dice = random.Random(seed); c = tones.split()
    def grow(p, a, L, r, deep):
        if L < 5 or r < .7: return
        run = [p]; k = max(3, int(L / 6))
        for _ in range(k): a += dice.uniform(-.24, .24); run.append((run[-1][0] + math.cos(a) * L / k, run[-1][1] - math.sin(a) * L / k))
        for i, (q, z) in enumerate(zip(run, run[1:])):
            R = r * (1 - .45 * i / k); m = max(2, int(math.dist(q, z)))
            for s in range(m + 1):
                X, Y = q[0] + (z[0] - q[0]) * s / m, q[1] + (z[1] - q[1]) * s / m; b(X - R, Y - R * .6, R * 2, R * 1.2 + 1, c[1]); b(X - R, Y - R * .6, max(1, R * 1.1), R * 1.1 + 1, c[2]); b(X - R, Y - R * .5, max(1, R * .5), R + 1, c[3])
                if noise(X * .8, Y * .22, seed) > .60: b(X - R * .3, Y, max(1, R * .4), 2, c[0])
                if R > 2 and noise(X * .5, Y * .3, seed + 2) > .66: b(X - R + 1, Y, 1, 2, c[4])
        for j in range(3 if deep < 2 else 2): q = run[-1 - (j > 0) * dice.randint(0, k // 2)]; grow(q, a + (-.75, .7, .1)[j] * dice.uniform(.6, 1.2), L * dice.uniform(.50, .72), r * .55, deep + 1)
    for q in (-1, 0, 1): grow((x + q * wide * .5, g - 4), -.25 if q > 0 else math.pi + .25 if q < 0 else math.pi / 2, wide * 1.3, wide * .34, 9)
    grow((x, g), math.pi / 2 - lean, high * .52, wide * .55, 0)


def drips(line, tones, seed, step=11, long=(10, 40), wide=6):
    """Stone, ice or slime hanging from above."""
    px, w, h = v.pen(); t_ = v.ramp(tones); dice = random.Random(seed)
    for x in range(-4, w + 6, step):
        L, r, cx = dice.uniform(*long), wide * dice.uniform(.5, 1.2), x + dice.uniform(-4, 4); y0 = line(x)
        for j in range(int(L)):
            half = r * (1 - j / L) ** .75
            for i in range(-round(half), round(half) + 1):
                X, Y = int(cx + i), int(y0 + j)
                if 0 <= X < w and 0 <= Y < h: px[X, Y] = t_[int(clip(.60 - (i / max(1, half) + .25) * .36 - (1 - j / L) * .16 + (noise(X * .5, Y * .25, seed) - .5) * .3, 0, .999) * len(t_))] + (255,)


def coins(x, g, wide, high, seed, deep='4a2010 8a4c18 c8842a f0b83c ffe07a fffad0'):
    """A heap of gold with cups and stones in it."""
    px, w, h = v.pen(); t_ = v.ramp(deep); dice = random.Random(seed)
    for i in range(-int(wide), int(wide) + 1):
        top = high * (1 - (i / wide) ** 2) * (.82 + .30 * noise(i * .12, 2, seed))
        for j in range(int(top) + 1):
            X, Y = int(x + i), int(g - j)
            if 0 <= X < w and 0 <= Y < h: k = noise(X * .85, Y * 1.3, seed); t = .22 + .5 * k + .34 * j / high - .22 * (i / wide); px[X, Y] = t_[int(clip(t, 0, .999) * 6)] + (255,)
    for _ in range(int(wide * .8)):
        i = dice.uniform(-.85, .85) * wide; e = g - dice.random() * high * (1 - (i / wide) ** 2) * .9; c = dice.choice(('ffe07a', 'fffad0', 'f0b83c', 'ffe07a', 'e84860', '58c8e8', '6ce08c')); b(x + i - 1, e, 3, 2, '8a4c18'); b(x + i - 1, e - 1, 3, 1, c); b(x + i, e, 1, 1, 'fffad0')


def web(x, y, r, s):
    """A cobweb in a corner; s says which way it opens."""
    rays = [(math.cos(a) * r * s, math.sin(a) * r) for a in (0, .3, .65, 1.0, 1.3, 1.57)]
    for q in rays: line_([(x, y), (x + q[0], y + q[1])], '68708c')
    for k in (.25, .45, .68, .9): line_([(x + q[0] * k * (1 if i % 2 == 0 else .93), y + q[1] * k * (1 if i % 2 == 0 else .93)) for i, q in enumerate(rays)], '7c84a0')


def shelf(x0, x1, y0, y1, seed, wood=TIMBER, lit=None):
    """A bookcase: boards, rows of old books, a skull or a bottle here and there."""
    px, w, h = v.pen(); dice = random.Random(seed); v.planks(x0, x1, y0, y1, '0c0810 140c16 1e121a 2a1a20 3a2426', seed); y = y0 + 6
    while y + 20 < y1:
        x = x0 + 6
        while x < x1 - 8:
            k = dice.random()
            if k < .10 and x < x1 - 20: skull(x + 6, y + 19, 1.0); x += 14; continue
            if k < .18: c = dice.choice(('34cc84', '58a8e8', 'd45c8c')); b(x + 1, y + 11, 6, 9, kit.mix(c, '0c0810', .5)); b(x + 1, y + 11, 4, 8, c); b(x + 2, y + 12, 1, 4, 'ffffff'); b(x + 3, y + 7, 2, 4, 'a8b8c0'); b(x + 3, y + 6, 2, 1, '8f6641'); x += 9; continue
            wide, tall = dice.randint(3, 6), dice.randint(12, 17); c = dice.choice(('7c2430', '9c4430', '2c4c78', '34685c', '6c3c78', 'a87434', '484c6c', '8c3050')); b(x, y + 20 - tall, wide, tall, kit.mix(c, '0c0810', .45)); b(x, y + 20 - tall, wide - 1, tall, c); b(x, y + 20 - tall, 1, tall, kit.mix(c, 'ffe8c0', .35)); [b(x, y + 20 - tall + q, wide - 1, 1, 'd8a848') for q in (2, tall - 4)] if wide > 3 else None; x += wide + (dice.random() < .12) * 3
        v.beam(x0, y + 20, x1, y + 25, wood, seed + y, -.05); y += 25
    v.beam(x0, y0, x0 + 6, y1, wood, seed + 1); v.beam(x1 - 6, y0, x1, y1, wood, seed + 2, -.08); v.beam(x0 - 3, y0 - 3, x1 + 3, y0 + 5, wood, seed + 3, .10)


def rack(x, g, seed, n=4):
    """Spears and axes leaning on the wall."""
    dice = random.Random(seed)
    for i in range(n):
        a, top = x + i * 9, g - dice.randint(74, 92); lean = dice.uniform(-3, 3); line_([(a + 1, g), (a + lean + 1, top)], '1c0f12', 3); line_([(a, g), (a + lean, top)], 'a87246')
        if i % 2: poly([(a + lean - 4, top), (a + lean, top - 13), (a + lean + 5, top)], '565e74'); poly([(a + lean - 3, top), (a + lean, top - 12), (a + lean, top)], 'ccd4dc')
        else: poly([(a + lean + 1, top + 2), (a + lean + 10, top - 3), (a + lean + 12, top + 6), (a + lean + 9, top + 14), (a + lean + 1, top + 9)], '343a50'); poly([(a + lean + 7, top - 1), (a + lean + 10, top - 3), (a + lean + 12, top + 6), (a + lean + 9, top + 14), (a + lean + 8, top + 6)], 'ccd4dc')
    v.beam(int(x - 8), g - 44, int(x + n * 9 + 2), g - 38, TIMBER, seed)


def shield(x, y, r, tones, seed):
    px, w, h = v.pen(); t_ = v.ramp(tones); k = v.ramp(IRON)
    for j in range(-r, r + 1):
        for i in range(-r, r + 1):
            d = math.hypot(i, j)
            if d <= r + .3 and 0 <= x + i < w and 0 <= y + j < h: t = .58 - (i + j) / r * .22 + (noise(i * .5, j * .2, seed) - .5) * .3; px[x + i, y + j] = (k[int(clip(t + .1, 0, .999) * 6)] if d > r - 2.4 or d < r * .28 else t_[0] if i % 6 == 0 else t_[int(clip(t, 0, .999) * len(t_))]) + (255,)


def ribs(x, g, high, n, seed, s=1, step=17):
    """The ribs of something huge, standing out of the ground."""
    def paint():
        k = Clay(W, H); c = BONE.split()
        for i in range(n):
            a = x + i * step * s; h = high * (1 - .13 * abs(i - n * .4)); turn = lambda t: (a + s * (h * .50 * (1 - math.cos(t * 2.0)) - h * .22 * math.sin(t * 3.0)), g - h * math.sin(t * 1.75)); k.lump(z=i * 3, tex=lambda e, w: (noise(e * .3, w * .12, seed) - .5) * 1.1).limb(c, *((*turn(j / 12), max(.8, (6.2 - 5.2 * (j / 12) ** 1.4) * high / 130)) for j in range(13)))
        k.fire()
    kit.im.alpha_composite(made(W, H, paint))


def stars(n, low, seed, cols=('b8a8e0', 'f0e4f8', '8a7ac0')): dice = random.Random(seed); [b(dice.randrange(W), dice.randrange(low), 1, 1, dice.choice(cols)) for _ in range(n)]


def moon(x, y, r, core, glow, sea, seed, reach=1.45):
    """A moon with its seas."""
    v.orb(x, y, r, core, glow, 3, reach); px = kit.im.load(); dice = random.Random(seed); s = rgb(sea)
    for _ in range(7):
        a, t, q = dice.uniform(0, .72) * r, dice.uniform(0, math.tau), dice.uniform(.10, .26) * r; cx, cy = x + a * math.cos(t), y + a * math.sin(t)
        for j in range(-int(q), int(q) + 1):
            for i in range(-int(q * 1.2), int(q * 1.2) + 1):
                if math.hypot(i / 1.2, j) < q * (.7 + .5 * noise(i * .4 + cx, j * .4, seed)) and math.hypot(cx + i - x, cy + j - y) < r - 1 and 0 <= cy + j < H: px[int(cx + i), int(cy + j)] = s


def dead(im, mul, add, pane):
    """A house with its lamps out, or lit by something else: pane is the new colour of its windows (dark, light)."""
    im = im.copy(); q = im.load(); a, e = hx(pane[0]), hx(pane[1])
    for y in range(im.height):
        for x in range(im.width):
            p = q[x, y]
            if p[3]: q[x, y] = lerp(a, e, clip((p[0] + p[1] - 300) / 190)) + (255,) if p[0] > 195 and p[1] > 100 and p[0] - p[2] > 90 else tuple(min(255, round(c * m + d)) for c, m, d in zip(p, mul, add)) + (255,)
    return im


def swirl(x, y, r, tones, seed, turns=2.6, arms=3, flat=1.0):
    """A hole in the air that everything turns into. Returns a colour for inner(), or none outside."""
    t_ = v.ramp(tones); n = len(t_)
    def at(a, e):
        i, j = a - x, (e - y) / flat; d = math.hypot(i, j) / r; w_ = math.sin(math.atan2(j, i) * arms + math.log(d + .05) * turns * 2.4); return t_[int(clip(.92 - d * .72 + w_ * .20 + (noise(a * .09, e * .09, seed) - .5) * .26, 0, .999) * n)]
    return at


# ---- the fifteen places ------------------------------------------------------------------------------------------------------------------------
def slime_king():
    """An old waterway under the town: brick vaults, falls of slime and mushrooms that light it."""
    begin(W, H, 5); brick = '06141a 0c2426 143834 205044 34705a 5c9874 9cc890'; v.wall(0, W, 0, 184, brick, 3, 9); ivy(0, W, 6, 170, 4, '06181a 0e302c 1a4c38 2f6c44 64a458', .34)
    glow = v.ramp('0a2c2a 125040 1c8054 3cb45c 84e468 d0ff8c'); arch(240, 184, 74, 74, lambda x, y: glow[int(clip(1.05 - math.hypot((x - 240) / 92, (y - 172) / 128) + (noise(x * .06, y * .06, 2) - .5) * .3 - (.18 if int(math.hypot(x - 240, min(0, y - 110)) if y < 110 else abs(x - 240)) % 17 < 3 else 0), 0, .999) * 6)], brick, 6, 14, block=12, glow=.3)
    for x in (52, 428): arch(x, 184, 30, 62, lambda a, e: hx('04100e'), brick, x, 10)
    slabs(182, '06141a 10302e 1a463c 2c644e 4a8860 80b478', 9, first=5); [column(x, 30, 26, 190, '081a1e 12302e 1e4a42 34685a 588c72 94bc90', x, flutes=6) for x in (118, 362)]; ivy(98, 140, 20, 190, 8, '06181a 0e302c 1a4c38 2f6c44 64a458', .6); ivy(342, 384, 20, 190, 9, '06181a 0e302c 1a4c38 2f6c44 64a458', .6)
    dusk('7ab0a8', [(240, 150, 210, 'b0ff90', .62), (52, 190, 90, '60ffd8', .45), (428, 190, 90, '60ffd8', .45)], .34)
    goo = '0c4a2c 14803c 2cb84a 78e458 c8ff84 fbffe0'; t_ = v.ramp(goo); px = kit.im.load()
    for cx, wide, top, foot in ((52, 19, 96, 212), (428, 19, 96, 212)):                                       # slime pours out of the dark arches
        for y in range(top, foot):
            half = wide * (.80 + .16 * math.sin(y * .05) + (.5 * ((y - foot + 16) / 16) ** 2 if y > foot - 16 else 0))
            for i in range(-int(half), int(half) + 1): u = i / half; k = .58 - abs(u + .2) * .34 + .30 * math.sin(i * .9 + noise(i * .3, y * .02, 4) * 5) * .8 + (noise(i * .5, y * .06, 7) - .5) * .4; px[cx + i, y] = t_[int(clip(k, 0, .999) * 6)] + (255,)
        halo(cx, 150, 62, '78ff88', .20)
    for cx, cy, rx, ry in ((52, 216, 58, 11), (428, 216, 58, 11), (150, 246, 44, 8), (338, 250, 52, 9), (240, 262, 60, 6)):
        for j in range(-ry, ry + 1):
            for i in range(-rx, rx + 1):
                d = math.hypot(i / rx, j / ry) + (noise(i * .08 + cx, j * .2, 3) - .5) * .3
                if d < 1 and 0 <= cx + i < W and cy + j < H: px[cx + i, cy + j] = t_[int(clip(.50 - d * .22 + (.42 if d > .84 and j < 0 else 0) + (.36 if noise((cx + i) * .06, (cy + j) * .5, 6) > .70 else 0) - (.3 if d > .88 and j >= 0 else 0), 0, .999) * 6)] + (255,)
    dice = random.Random(3); [(o(x, y, r, r * .8, '14803c'), o(x - .4, y - .5, r * .7, r * .55, '78e458'), b(x - r * .4, y - r * .5, 2, 1, 'fbffe0')) for x, y, r in ((30, 214, 6), (72, 218, 4), (410, 218, 5), (448, 213, 7), (140, 245, 4), (352, 249, 5))]
    drips(lambda x: -2, goo, 11, 17, (12, 60), 5); cap = '083c50 0c6c7c 18a8a4 58e0c4 b4ffe0 ffffff'
    for i, (x, g, h, r) in enumerate(((104, 214, 40, 17), (126, 222, 22, 11), (86, 226, 26, 12), (372, 214, 44, 18), (394, 226, 24, 12), (350, 224, 18, 9), (12, 244, 46, 20), (36, 254, 26, 13), (466, 244, 50, 21), (440, 256, 26, 13))): halo(x, g - h, r * 2.3, '58ffd8', .24); mushroom(x, g, h, r, cap, i)
    heap(196, 250, 2, 4, .9, '14342c 2c6448 5c9468 98c888 d8f4b0 ffffff'); heap(296, 256, 3, 5, 1.0, '14342c 2c6448 5c9468 98c888 d8f4b0 ffffff'); v.creep(lambda q: (q.choice((q.uniform(0, 110), q.uniform(370, W))), H + 2), 60, '04100e 0a2420 143c30 28604a 4c9468', 5, 16, 5)


def palisade(x0, x1, foot, high, tones, seed, step=11):
    """Sharpened trunks side by side, tied with rope."""
    px, w, h = v.pen(); t_ = v.ramp(tones); dice = random.Random(seed)
    for x in range(x0, x1, step):
        top = foot - high * dice.uniform(.84, 1.08); r = step * .56; lean = dice.uniform(-.03, .03)
        for y in range(int(top), foot):
            half = r * min(1, (y - top + 1) / 14)
            for i in range(-round(half), round(half) + 1):
                X = int(x + step / 2 + i + (foot - y) * lean)
                if 0 <= X < w and y < h: t = .62 - abs(i / r + .35) * .52 + (noise(i * .8 + x, y * .07, seed) - .5) * .42 + (.26 if y - top < 13 else 0) - (.2 if i >= r - 1 else 0); px[X, y] = t_[int(clip(t, 0, .999) * len(t_))] + (255,)
    for y in (foot - round(high * .66), foot - round(high * .24)):
        v.beam(x0, y, x1, y + 6, tones, seed + y); [([b(x + 2, y - 1 + q, 6, 1, ('8f6641', 'd8b078', '5e3f2c')[q % 3]) for q in range(8)]) for x in range(x0 + 4, x1, step * 2)]


def goblin_chief():
    """The robbers' camp in a gorge: a fence of trunks, a tent of hides and everything they stole."""
    begin(W, H, 6); v.heaven('0c1230 141c48 24285e 3c3470 5c4078 8c5078 c06a64 e89858', 5, 150); stars(70, 90, 4); moon(330, 40, 17, 'fff0c8', 'c89880', 'e0c090', 3); rock = '0a0a1a 1a1628 2c2238 443044 624450 8a6058 bc8c68'
    v.cliffs([(60, 20, 120, 3.0), (430, 14, 120, 3.0), (250, 92, 90, 1.6)], rock, 7, 170, '5c4068', 240, 1.3, '1c3030 2c4c3c 4a6c44', fall=1.8, blur=.45); b(170, 150, 140, 40, '20283a'); v.conifers(lambda x: 168, '141a30 202c40 30444a 4c6058', 9, (30, 60), 11, x0=150, x1=330); v.meadow(lambda x: 166 + 3 * math.sin(x * .06), '101828 1a2836 2a3c40 3e5648 5c7450', 9, 190, x0=170, x1=312)
    palisade(-6, 176, 188, 74, '140a10 2c1820 4a2a26 70422e 9a6238 c48c4c e8bc78', 4); palisade(306, 490, 188, 74, '140a10 2c1820 4a2a26 70422e 9a6238 c48c4c e8bc78', 5)
    for x in (178, 300): v.beam(x - 6, 70, x + 8, 192, TIMBER, x); [b(x - 7, y + q, 16, 1, ('5e3f2c', 'd8b078', '8f6641')[q % 3]) for y in (96, 150) for q in range(7)]
    v.beam(164, 66, 318, 78, TIMBER, 8, .05); hide_ = '2a1218 54262a 844034 b06440 d89458 f4c888'
    soil(lambda x: 184 + 3 * math.sin(x * .03), '160c14 2c1a20 48302a 6a4836 906844 b88c58 dcb87c', 6)
    px = kit.im.load(); t_ = v.ramp(hide_)                                                                   # the chief's tent
    for y in range(84, 204):
        k = (y - 84) / 120; half = 8 + 66 * k ** .85
        for i in range(-int(half), int(half) + 1):
            X = 66 + i
            if 0 <= X < W: door = abs(i + 2) < 15 * clip((y - 128) / 60) ** .7 and y > 128; seam = abs((i / half) * 3 % 1) < .05; t = .60 - (i / half + .2) * .30 + (noise(i / half * 5, y * .03, 3) - .5) * .4 + (noise(X * .4, y * .4, 5) - .5) * .14 - (.24 if seam else 0) - k * .06; px[X, y] = (hx('12080e') if door else t_[int(clip(t, 0, .999) * 6)]) + (255,)
    for q in (-1, 1): line_([(66, 90), (66 + q * 15, 64)], '1c0f12', 4); line_([(65, 90), (65 + q * 15, 64)], 'a87246', 2)
    for x, y in ((40, 160), (92, 146), (102, 182)): b(x, y, 11, 10, '54262a'); b(x + 1, y + 1, 9, 8, 'b06440'); [b(x + q, y - 1, 1, 2, 'f4e8c8') for q in (1, 5, 9)]
    barrel(400, 204, 14, 32); barrel(430, 210, 15, 36); barrel(374, 210, 10, 24)
    for x, g, s in ((452, 214, 26), (346, 212, 20)): v.planks(x - s // 2, x + s // 2, g - s, g, TIMBER, x, True, 6); v.beam(x - s // 2, g - s, x + s // 2, g - s + 3, TIMBER, x, .1); v.beam(x - s // 2, g - 3, x + s // 2, g, TIMBER, x + 1); v.beam(x - s // 2, g - s, x - s // 2 + 3, g, TIMBER, x + 2); v.beam(x + s // 2 - 3, g - s, x + s // 2, g, TIMBER, x + 3)
    red = '2c0818 5c1024 98202c cc4038 ee7c54 ffc08c'; [cloth(x, 82, 34, 62, red, x, sign=lambda a, e: skull(a, e + 4, 1.7)) for x in (208, 270)]; skull(240, 78, 2.6, 1, 'ff8030')
    dusk('6870b0', [(144, 170, 120, 'ffb060', .85), (340, 172, 120, 'ffb060', .80), (240, 240, 150, 'ffa860', .50)], .30, edge=.5)
    for i, x in enumerate((144, 336)): torch(x, 118, i + 1, s=1.2); halo(x, 108, 50, 'ff9c40', .32)
    fire(30, 236, 15, 34, 3); [line_([(30 + q * 14, 240), (30 - q * 8, 229)], c, w) for q in (-1, 1) for c, w in (('1c0f12', 5), ('875534', 3))]; halo(30, 222, 60, 'ff8c38', .30); coins(424, 246, 46, 22, 5); coins(300, 252, 24, 8, 6); coins(150, 250, 30, 11, 7); heap(88, 252, 3, 9, 1.0); v.creep(lambda q: (q.uniform(0, W), H + 3), 70, '0a0a14 14181c 20302a 34503a 5c7c4c', 5, 12, 5)


def alpha_wolf():
    """The mouth of an ice cave under a full moon."""
    begin(W, H, 7); v.heaven('081028 0e1c44 163064 244a88 3c6cac 6494c8 98bcdc c8e0ec', 6, 170); stars(90, 120, 5, ('ffffff', 'a8c8f0', '6c90c8')); moon(292, 70, 42, 'fbfdff', 'a8ccf4', 'd4e4f4', 4)
    v.wisps(14, '6c98c8 88b0d8 a8c8e4', 6, 30, 130, (40, 120), False); snow = '1c3464 30508c 4c74b0 78a0cc b0cce4 e0eef6 ffffff'
    v.cliffs([(80, 62, 120, 2.2), (400, 50, 120, 2.2), (226, 112, 80, 1.5)], '182c54 243e6c 365688 5078a8 7ca0c4 b0cce0 e8f4fa', 8, 178, '7ca4cc', 292, 1.2, 'c8dcec e4f0f8 ffffff', fall=1.6, blur=.5)
    v.conifers(lambda x: 176, '10264c 1c3c64 345c84 6c94b4 c8dcec', 9, (24, 44), 8); v.conifers(lambda x: 186 + abs(x - 240) * .03, '0a1a38 142c50 24486c 50789c a8c8e0 f4fbff', 10, (46, 86), 17, x0=70, x1=184); v.conifers(lambda x: 186 + abs(x - 240) * .03, '0a1a38 142c50 24486c 50789c a8c8e0 f4fbff', 12, (46, 86), 17, x0=300, x1=420)
    v.meadow(lambda x: 184 + 4 * math.sin(x * .02), snow, 11, light=lambda x, y: .20 - abs(x - 262) / 900, tufts=0); px = kit.im.load(); dice = random.Random(5)
    for y in range(190, H):                                                                                   # drifts and the moon's road over them
        for x in range(W):
            k = noise(x / (18 + (y - 184) * .6), y * .22, 7)
            if k > .70 - .10 * max(0, 1 - abs(x - 280) / 120): px[x, y] = lerp(px[x, y][:3], hx('f4fbff'), .5) + (255,)
            elif k < .28: px[x, y] = lerp(px[x, y][:3], hx('3c60a0'), .5) + (255,)
    for i in range(9): a, e = 168 - i * 13 + dice.uniform(-2, 2), 206 + i * 6.4; [b(a + q, e + z, 2 + i // 4, 1 + i // 5, '3c5c98') for q, z in ((0, 0), (4 + i // 4, 0), (-2, -3 - i // 4), (2, -4 - i // 4), (6, -3 - i // 4))]
    rim = lambda x, y: max(56 - 52 * math.sin(clip((x + 6) / 492) * math.pi) ** .55 + 7 * noise(x * .06, 1, 3) - y, 78 - 60 * (y / H) ** 1.3 + 22 * max(0, (y - 170) / 100) ** 1.2 + 9 * noise(y * .05, 2, 4) - x, x - (W - 80 + 58 * (y / H) ** 1.3 - 24 * max(0, (y - 170) / 100) ** 1.2 - 9 * noise(y * .05, 5, 4)))
    rocks(rim, '060a1a 0c1430 162446 243a62 3c5a84 6488ac a0c0d8', 13, 19, .8); under = lambda x: 54 - 52 * math.sin(clip((x + 6) / 492) * math.pi) ** .55 + 5
    drips(under, '3c70a8 6ca0d0 a4d0ec dcf4ff ffffff', 14, 13, (12, 44), 4); dusk('a8c0e8', [(286, 110, 260, 'c0dcff', .42)], .38)
    for x, g, r in ((22, 236, 24), (54, 252, 18), (456, 234, 26), (420, 254, 17)): boulder(x, g, r, r * .7, x, '0c1430 162446 243a62 3c5a84 6488ac a0c0d8 e8f4fa'.split(), False); [b(x + i, g - r * .62 * math.sqrt(max(0, 1 - (i / r) ** 2)) - 2 - 2 * noise(i * .3, x, 2), 1, 4, 'e4f0fa') for i in range(-int(r * .8), int(r * .7))]
    heap(110, 246, 3, 7, 1.1, '243a62 4c6c98 88a8c8 bcd4e4 e8f4fa ffffff'); heap(372, 250, 4, 8, 1.1, '243a62 4c6c98 88a8c8 bcd4e4 e8f4fa ffffff'); [cluster(x, g, s, ('1c4c8c 2c74b8 50a4e0 90d4f8 d4f4ff ffffff',), x) for x, g, s in ((34, 214, .8), (450, 212, .9))]


def coffin(x, g, seed):
    """A coffin of stone leaning on the wall, bound in brass."""
    for grow, col in ((3, '0a0c18'), (0, '343c58')): poly([(x - 14 - grow, g - 100 - grow), (x + 14 + grow, g - 100 - grow), (x + 24 + grow, g - 72), (x + 15 + grow, g + grow), (x - 15 - grow, g + grow), (x - 24 - grow, g - 72)], col)
    poly([(x - 11, g - 95), (x + 11, g - 95), (x + 19, g - 72), (x + 12, g - 5), (x - 12, g - 5), (x - 19, g - 72)], '505a7c'); poly([(x - 11, g - 95), (x + 11, g - 95), (x + 9, g - 91), (x - 9, g - 91), (x - 15, g - 71), (x - 9, g - 6), (x - 12, g - 5), (x - 19, g - 72)], '7c88a8'); px = kit.im.load()
    for y in range(g - 94, g - 5):
        for i in range(-18, 19):
            if noise((x + i) * .5, y * .12, seed) > .68 and px[x + i, y][:3] == hx('505a7c'): px[x + i, y] = rgb('444c6c')
    for a, e, w_, h_ in ((x - 2, g - 84, 5, 62), (x - 11, g - 68, 23, 5)): b(a, e, w_, h_, '6a3c18'); b(a, e, w_ - 1, h_ - 1, 'd89c3c'); b(a, e, 1 if h_ > w_ else w_ - 1, h_ - 1 if h_ > w_ else 1, 'ffe07a')
    skull(x, g - 58, 1.0)


def skeleton_lord():
    """The crypt under the old church."""
    begin(W, H, 8); stone = '080a16 121828 1e2840 303e5a 4a5c7a 7488a0 b0c0c8'; v.wall(0, W, 0, 188, stone, 4, 11)
    for y in (24, 60):                                                                                        # niches full of the dead
        for x in list(range(16, 172, 26)) + list(range(320, 470, 26)): arch(x, y + 24, 9, 10, lambda a, e: hx('05060e'), stone, x + y, 3, block=5); skull(x, y + 23, 1.2) if (x * 7 + y) % 5 else candle(x, y + 23, 8)
    glass = v.ramp('101c3c 1c3464 2c5490 4c80bc 88b4dc d0e8f8'); arch(240, 188, 64, 92, lambda x, y: hx('0a0c1a') if (x + 200 + y) % 18 == 0 or (x + 200 - y) % 18 == 0 or abs(x - 240) < 2 or y in (96, 97, 140, 141) else glass[int(clip(1.0 - math.hypot((x - 240) / 80, (y - 74) / 120) + (noise(((x + y) // 18) * 3.1, ((x - y) // 18) * 2.3, 5) - .5) * .5, 0, .999) * 6)], stone, 9, 13, .5, 12)
    slabs(186, '080a16 141a2c 222c44 36445e 546480 8898a8', 12, first=5); [column(x, 34, 20, 194, '0a0c1a 161c30 263048 3e4c68 647690 a0b0bc', x) for x in (152, 328)]
    for x, s in ((40, 3), (92, 4), (388, 5), (440, 6)): coffin(x, 200, s)
    cloth(240, 0, 62, 82, '1c0818 480e24 80182c b83038 e0604c f8a878', 7, sign=lambda a, e: skull(a, e + 8, 2.6, 0, 'ff6a30')); dusk('8898c8', [(240, 120, 170, 'a8d0ff', .55), (100, 214, 96, 'ffb868', .62), (380, 214, 96, 'ffb868', .62)], .32, edge=.55)
    for x0, s in ((66, 1), (414, -1)):
        for i, (d, h) in enumerate(((0, 26), (7, 18), (-8, 20), (14, 11), (-15, 12), (4, 9))): candle(x0 + d * s, 222 + abs(d) // 3, h)
        halo(x0, 200, 52, 'ffb45c', .28)
    for x0, s in ((118, 1), (362, -1)): [candle(x0 + d * s, 212, h) for d, h in ((0, 16), (7, 10), (-6, 12))]; halo(x0, 198, 34, 'ffb45c', .24)
    web(0, 0, 58, 1); web(W - 1, 0, 58, -1); web(170, 22, 24, 1); web(310, 22, 24, -1); heap(28, 256, 7, 11, 1.5); heap(452, 256, 7, 12, 1.5); heap(170, 254, 3, 13, 1.1); heap(318, 256, 3, 14, 1.1)


def orc_warlord():
    """The war hall: the gate to the fires stands open, and the weapons are ready."""
    begin(W, H, 9); brick = '10060c 240c14 40161a 642420 8c3a28 b85c38 e49458'; v.wall(0, W, 0, 188, brick, 5, 9); inner = v.ramp('5c1014 a02818 dc5420 f88c30 ffc454 fff0a0')
    arch(240, 188, 68, 84, lambda x, y: hx('140a10') if y < 92 and (x % 14 < 4 or y in range(58, 62) or y in range(80, 84)) or (y < 100 and x % 14 < 4 and abs(x % 14 - 1.5) < (100 - y) / 4) else inner[int(clip(1.02 - math.hypot((x - 240) / 104, (y - 178) / 124) + (noise(x * .07, y * .05, 3) - .5) * .5, 0, .999) * 6)], '14080e 2c141a 4a2424 6e3a2e 98583c c88858', 6, 14, .12, 13, glow=.4)
    slabs(186, '10060c 28101a 44201f 683428 945034 c88450', 13, lambda x, y: .30 * max(0, 1 - math.hypot((x - 240) / (90 + (y - 186)), (y - 186) / 80)), first=5); [column(x, 36, 18, 194, '14080e 2c161c 4a2828 6e3e32 9c6042 d49c68', x, 26) for x in (140, 340)]
    red = '28060e 580c18 98181e d03828 f07040 ffb878'; [cloth(x, 26, 46, 96, red, x, sign=lambda a, e: skull(a, e + 6, 2.2, 2)) for x in (54, 426)]
    for x in (16, 92, 388, 464): chain(x, 0, 62 + x % 23, True)
    rack(12, 202, 5, 4); rack(84, 200, 6, 3); rack(368, 200, 7, 3); rack(432, 202, 8, 4); shield(66, 176, 13, '2c0a10 6c1a1c a83024 dc6034', 3); shield(414, 176, 13, '2c0a10 6c1a1c a83024 dc6034', 4)
    dusk('b06878', [(240, 150, 200, 'ffb060', .70), (112, 190, 110, 'ff9c50', .65), (368, 190, 110, 'ff9c50', .65)], .32, edge=.6)
    for x, s in ((112, 2), (368, 5)): halo(x, 176, 66, 'ff8c38', .30); brazier(x, 228, 1.25, s)
    halo(240, 150, 104, 'ff9438', .22); skull(240, 40, 3.2, 6, 'ff8830'); heap(30, 256, 7, 3, 1.5); heap(450, 256, 7, 4, 1.5); heap(176, 258, 2, 5, 1.0); heap(318, 260, 2, 6, 1.0)


def elder_elemental():
    """The hollow where the crystals grow, with islands adrift in the light."""
    begin(W, H, 10); v.heaven('060a24 0a1440 102462 183c8c 2860b4 4890d4 7cc4ec', 7, 200); px = kit.im.load()
    for y in range(190):                                                                                      # a curtain of light
        for x in range(W):
            for cx, c, wide in ((190, '58e0f0', 26), (300, '8c78f8', 30), (246, 'a0fff0', 14)):
                k = 1 - abs(x - cx - 26 * math.sin(y * .022 + cx)) / wide
                if k > 0 and noise(x * .16, y * .012, cx) > .30: px[x, y] = lerp(px[x, y][:3], hx(c), .40 * math.ceil(k * 3) / 3 * (1 - abs(y - 80) / 130)) + (255,)
    stars(110, 170, 6, ('ffffff', 'a0f0ff', 'c0a8ff')); wall_ = '060818 0c1230 14204c 20346e 345498 5c84c4 a0c4e8'
    rocks(lambda x, y: max(40 - 34 * math.sin(clip(x / W) * math.pi) + 9 * noise(x * .05, 1, 2) - y, 96 - 40 * math.sin(clip(y / 220) * math.pi) + 12 * noise(y * .04, 2, 3) - x, x - (W - 96 + 40 * math.sin(clip(y / 220) * math.pi) - 12 * noise(y * .04, 5, 3))), wall_, 14, 20, .9); drips(lambda x: 36 - 34 * math.sin(clip(x / W) * math.pi) + 5, wall_, 15, 15, (12, 50), 7)
    crust(184, '080c28 101c48 1c3474 2c54a4 4c84cc 8cc4f0', 16, '143c98 2060c8 38a0f0 80dcff d0f8ff', .07, lambda x, y: .24 * max(0, 1 - math.hypot((x - 240) / 170, (y - 214) / 50)))
    blue, vio, teal = '10286c 1c50a8 3088dc 6cc4fc b8f0ff ffffff', '2a1470 5028b0 8450e8 b48cff e0ccff ffffff', '083c58 0c7090 1cb0b8 6ce8d8 c4fff0 ffffff'
    for x, y, s in ((120, 78, 1.0), (356, 66, 1.1), (92, 134, .7), (392, 128, .8)):                             # islands
        r = 25 * s
        for j in range(int(r * 1.3)):
            half = r * (1 - j / (r * 1.3)) ** .7 * (.85 + .3 * noise(j * .3, x, 2)); [px.__setitem__((int(x + i), int(y + j)), v.ramp(wall_)[int(clip(.62 - (i / r + .2) * .4 - j / r * .3 + (noise(i * .3, j * .25, x) - .5) * .5 + (.3 if j < 2 else 0), 0, .999) * 7)] + (255,)) for i in range(-int(half), int(half) + 1)]
        [crystal(x + q * r * .5, y + 2, s * h, s * 9, q * .2, c, 1) for q, h, c in ((-1, 22, vio), (1, 26, blue), (0, 36, teal))]; halo(x, y - 8, r * 1.5, '80e0ff', .20)
    dusk('90a8f0', [(240, 150, 230, 'a0e0ff', .50), (60, 200, 110, '90b0ff', .40), (420, 200, 110, 'c090ff', .40)], .42, edge=.5)
    for x, g, s, sets in ((44, 222, 1.5, (blue, vio, teal)), (438, 220, 1.6, (vio, blue, vio)), (112, 212, .8, (vio, teal)), (372, 212, .8, (teal, blue)), (16, 262, 1.0, (vio, blue)), (466, 262, 1.0, (blue, teal))): halo(x, g - 40 * s, 62 * s, '80c8ff', .22); cluster(x, g, s, sets, int(x))
    for pts in ([(76, 0), (92, 34), (82, 40), (104, 84), (94, 88), (110, 122)], [(408, 0), (388, 40), (398, 46), (374, 92), (384, 96), (368, 128)]):
        line_(pts, '4878e8', 5); line_(pts, 'a0d8ff', 3); line_(pts, 'ffffff'); line_([pts[2], (pts[2][0] + (18 if pts[0][0] < 240 else -18), pts[2][1] + 22)], 'a0d8ff')


def lich():
    """A library nobody has left alive, and the green door in it."""
    begin(W, H, 11); stone = '060c16 0c1826 162a3a 24404e 3c6068 6c9490 b0d0b8'; v.wall(0, W, 0, 188, stone, 6, 10); at = swirl(240, 108, 78, '042420 0a4438 107054 24a870 6ce898 d4ffcc', 5, 3.2, 3)
    arch(240, 188, 62, 84, at, stone, 7, 14, .5, 12, glow=.45); [shelf(x0, x1, 8, 190, x0) for x0, x1 in ((-2, 62), (66, 130), (350, 414), (418, 482))]
    slabs(188, '060c16 101f2e 1c3642 2c5458 48807a 88bca0', 14, lambda x, y: .22 * max(0, 1 - math.hypot((x - 240) / 150, (y - 220) / 50)), first=5); [column(x, 30, 14, 194, '08101a 12202e 20384a 385a68 60888a a8ccb8', x) for x in (152, 328)]
    dusk('80a8c0', [(240, 120, 210, '90ffb8', .62), (96, 200, 100, '80ffc0', .40), (384, 200, 100, '80ffc0', .40)], .34, edge=.55)
    px = kit.im.load(); mark = v.ramp('1c8060 40dc90 d0ffd8')                                                 # the circle on the floor
    for y in range(196, 268):
        for x in range(70, 410):
            u, w_ = (x - 240) / 160, (y - 231) / 33; d = math.hypot(u, w_); a = math.atan2(w_, u); k = abs(d - .97) < .022 or abs(d - .80) < .018 or (.82 < d < .95 and noise(int(a * 11) * 3.3, 1, 2) > .42 and int(a * 44) % 4 < 2 and int(d * 40) % 3)
            for q in range(5): p, z = q * math.tau * .4 - 1.57, (q + 1) * math.tau * .4 - 1.57; x0, y0, x1, y1 = math.cos(p) * .8, math.sin(p) * .8, math.cos(z) * .8, math.sin(z) * .8; L = math.hypot(x1 - x0, y1 - y0); s = ((u - x0) * (x1 - x0) + (w_ - y0) * (y1 - y0)) / L; k = k or (0 <= s <= L and abs((u - x0) * (y1 - y0) - (w_ - y0) * (x1 - x0)) / L < .016)
            if k: px[x, y] = mark[2 if noise(x * .1, y * .2, 3) > .6 else 1] + (255,)
    dice = random.Random(4)
    for i, (x, y) in enumerate(((186, 40), (296, 34), (168, 92), (316, 96), (200, 150), (286, 146))): halo(x, y - 4, 20, '70ffb0', .30, 3); candle(x, y + 8, 12, GHOST) if i % 2 == 0 else (poly([(x - 10, y), (x, y + 3), (x + 10, y), (x + 10, y + 6), (x, y + 9), (x - 10, y + 6)], '6c2838'), poly([(x - 9, y - 1), (x, y + 2), (x, y + 7), (x - 9, y + 4)], 'f4ecc8'), poly([(x + 9, y - 1), (x, y + 2), (x, y + 7), (x + 9, y + 4)], 'd4c4a0'), [line_([(x - 7, y + 1 + q), (x - 2, y + 3 + q)], '8c7c78') or line_([(x + 7, y + 1 + q), (x + 2, y + 3 + q)], '7c6c70') for q in (0, 2)])
    for x0, s in ((106, 1), (374, -1)): [candle(x0 + d * s, 218 + abs(d) // 4, h, GHOST) for d, h in ((0, 24), (8, 15), (-9, 18), (16, 9), (-16, 10))]; halo(x0, 196, 46, '60ffa8', .26)
    heap(28, 256, 7, 21, 1.5, '183030 3c6058 74987c b0d0a0 e4f8cc ffffff'); heap(452, 256, 7, 22, 1.5, '183030 3c6058 74987c b0d0a0 e4f8cc ffffff')


def cursed_alpha():
    """The wood where the moon went bad."""
    begin(W, H, 12); v.heaven('0c0420 1a0838 301054 501c70 7c2c84 b0488c e07c94', 8, 190); stars(80, 120, 7, ('ffd0f0', 'c080e0', '8048b0')); moon(262, 74, 48, 'ffd4d0', 'f06c94', 'f09ca4', 6); v.wisps(20, '7c2c84 a44090 501c70', 7, 40, 170, (50, 150), False)
    v.conifers(lambda x: 184, '2c1050 401868 582480 7c3a94', 9, (40, 90), 9, hx('8c3c8c')); far = '1c0838 2c1048 40185c 5c2874 8c4490'
    for i, x in enumerate((30, 96, 150, 330, 384, 448)): snag(x, 190, 108, 30 + i, far, (-1) ** i * .1, 9)
    v.meadow(lambda x: 186 + 5 * math.sin(x * .025), '0c0418 1c0a30 301448 482260 6c3880 9c5ca4 d494c0', 11, light=lambda x, y: .22 * max(0, 1 - math.hypot((x - 252) / 130, (y - 200) / 60)), near=.8); px = kit.im.load()
    for y in range(168, 216):                                                                                 # mist between the trunks
        for x in range(W):
            if noise(x * .012, y * .22, 5) > .56 + abs(y - 190) / 90: px[x, y] = lerp(px[x, y][:3], hx('d080c8'), .30) + (255,)
    near = '0a0414 180a28 2c143c 482254 743c74'; snag(52, 238, 220, 5, near, -.10, 24); snag(430, 236, 226, 8, near, .10, 26)
    for i, (x, y) in enumerate(((112, 168), (138, 150), (348, 162), (372, 146), (20, 140), (462, 150), (306, 176), (182, 176))): [b(x + q, y, 2, 1, 'ff5a78') or b(x + q, y, 1, 1, 'ffe0c0') for q in (0, 5)]
    thorn = lambda pts: (line_(pts, '0a0414', 6), line_([(x - 1, y - 1) for x, y in pts], '3c1a4c', 3), line_([(x - 1, y - 2) for x, y in pts], '743c74'), [poly([(x - 2, y), (x + 3 * (-1) ** i, y - 8), (x + 2, y)], '8c4c88') for i, (x, y) in enumerate(pts[1:-1])])
    for x0, s in ((-6, 1), (486, -1)): thorn([(x0 + s * i * 9, 262 - 22 * math.sin(i * .42) - 5 * math.sin(i * 1.3)) for i in range(16)]); thorn([(x0 + s * i * 8, 272 - 38 * math.sin(i * .30)) for i in range(12)])
    dusk('b080d0', [(258, 120, 230, 'ffa0c0', .52)], .36, edge=.5); cap = '3c0c5c 74189c b83cd4 ec84f4 ffd0ff ffffff'
    for i, (x, g, h, r) in enumerate(((112, 226, 22, 11), (128, 232, 13, 7), (98, 236, 15, 8), (372, 226, 24, 12), (388, 234, 14, 8), (356, 236, 12, 6), (170, 254, 14, 7), (326, 256, 15, 8))): halo(x, g - h, r * 2.6, 'e070ff', .28); mushroom(x, g, h, r, cap, i, '2c1040 5c3074 a070ac dcb4dc fff0ff')
    heap(210, 258, 2, 5, 1.0, '2c1440 5c3870 9870a0 d0a8c8 f8e0ec ffffff'); heap(294, 260, 3, 6, 1.0, '2c1440 5c3870 9870a0 d0a8c8 f8e0ec ffffff')


def armour(x, g, flip=1):
    """An empty suit of plate with a halberd."""
    def paint():
        k = Clay(70, 130); c = IRON.split(); d = '14182a 262c48 444c70 6a749a 9ca8c8 e0e8f8'.split(); x_, g_ = 35, 124
        [k.lump(z=1).limb(d, (x_ + q * 6, g_ - 44, 6), (x_ + q * 7, g_ - 22, 5), (x_ + q * 7, g_ - 5, 4.6)) for q in (-1, 1)]; [k.lump(z=2).ball(d, x_ + q * 8, g_ - 2, 7, 3.4) for q in (-1, 1)]; [k.lump(z=4).ball(d, x_ + q * 7, g_ - 23, 5.4, 4.6) for q in (-1, 1)]
        k.lump(z=3).ball(d, x_, g_ - 66, 14, 15); k.lump(z=2).ball(d, x_, g_ - 48, 11, 9); k.lump(z=4).limb('4a2010 8a4c18 c8842a f0b83c ffe07a fffad0'.split(), (x_ - 11, g_ - 52, 2), (x_ + 11, g_ - 52, 2)); [k.lump(z=2).limb(d, (x_ + q * 15, g_ - 74, 5), (x_ + q * 19, g_ - 58, 4.4), (x_ + q * 15, g_ - 45, 4)) for q in (-1, 1)]; [k.lump(z=5).ball(d, x_ + q * 15, g_ - 76, 8, 6.4) for q in (-1, 1)]
        k.lump(z=6).ball(d, x_, g_ - 92, 8.4, 10); k.lump(z=7).limb(d, (x_, g_ - 102, 1.6), (x_, g_ - 84, 1.6)); k.lump(z=3).limb('240c44 48208c 7c44d0 b484f4 e0c8ff ffffff'.split(), (x_, g_ - 101, 3), (x_ + 5, g_ - 110, 3.6), (x_ + 13, g_ - 104, 2.4), (x_ + 16, g_ - 94, 1)); [k.mark(x_ + q, g_ - 93, '0c0818', 4, 2) for q in (-6, 2)]; [k.mark(x_ + q, g_ - 93, 'b89cff', 2, 1) for q in (-5, 3)]; [k.mark(x_ - 3 + q * 2, g_ - 88, '0c0818', 1, 4) for q in range(4)]; k.fire()
    im = made(70, 130, paint); im = im if flip > 0 else im.transpose(0); s = x + flip * 25; line_([(s, g), (s, g - 128)], '1c0f12', 4); line_([(s - 1, g), (s - 1, g - 128)], '875534', 2); poly([(s - 3, g - 126), (s, g - 146), (s + 4, g - 126)], '6a749a'); poly([(s - 2, g - 126), (s, g - 145), (s, g - 126)], 'e0e8f8')
    poly([(s, g - 124), (s + flip * 14, g - 130), (s + flip * 16, g - 116), (s + flip * 13, g - 106), (s, g - 112)], '444c70'); poly([(s + flip * 11, g - 127), (s + flip * 14, g - 130), (s + flip * 16, g - 116), (s + flip * 13, g - 106), (s + flip * 12, g - 116)], 'e0e8f8'); kit.im.alpha_composite(im, (round(x) - 35, g - 126))


def phantom_knight():
    """The knights' hall with the moon in its windows."""
    begin(W, H, 13); stone = '0a0820 14123a 221e56 363076 544c9c 8078c4 bcb4ec'; v.wall(0, W, 0, 190, stone, 7, 11); night = made(W, H, lambda: (v.heaven('120e38 201a5c 342c84 5048b0 7c70d4 b4a4f0', 9, 200), stars(120, 170, 8, ('ffffff', 'd0c8ff', '9890e0')), moon(240, 62, 34, 'fffaff', 'b8a8ff', 'e0d8fc', 5), v.cumulus([(120, 128, 150, 34), (330, 140, 170, 38), (240, 170, 200, 30)], 'f0e8ff c8bcf4 988cdc 6c60bc 4c4298', 6, '7468c4', False))).load()
    def pane(cx, foot): return lambda x, y: hx('0c0a24') if abs(x - cx) < 2 or (y - foot) % 34 < 2 or ((x - cx) + y) % 14 == 0 or ((x - cx) - y) % 14 == 0 else night[x, y][:3]
    for cx, r, foot, up in ((240, 52, 176, 78), (96, 32, 170, 70), (384, 32, 170, 70)): arch(cx, foot, r, up, pane(cx, foot), stone, cx, 9, .7, 10); v.stones([(foot, 6, cx - r - 12, cx + r + 13)], stone, cx, lambda x, y: .25, wide=5)
    slabs(188, '0a0820 1a1744 2c2868 443e90 6c64bc a8a0e4', 15, first=5); px = kit.im.load()
    for y in range(189, H):                                                                                   # a floor of light and dark squares, and the windows lying on it
        d = y - 160
        for x in range(W):
            k = (int((x - 240) / d * 3.2 + 60) + int(math.log(d) * 7.4)) % 2; p = px[x, y]; px[x, y] = (lerp(p[:3], hx('0c0a28'), .42) if k else p[:3]) + (255,)
            for cx, r in ((240, 52), (96, 32), (384, 32)):
                u = (x - 240) / d * 72 - (cx - 240) * .52
                if abs(u) < r * .62 and noise(x * .1, y * .3, 4) > .12 and abs(u) > 2: px[x, y] = lerp(px[x, y][:3], hx('c8c0ff'), .34) + (255,)
    [column(x, 36, 16, 196, '0c0a26 1a1846 2e2a6c 4a4496 7870c4 bcb4f0', x, 28) for x in (166, 314)]; [column(x, 36, 16, 200, '0c0a26 1a1846 2e2a6c 4a4496 7870c4 bcb4f0', x, 28) for x in (18, 462)]
    for x in (54, 426): cloth(x, 10, 38, 104, '140830 2c1060 502094 7c40c4 ac7ce8 dcc4ff', x, '3c3a64 6c6c9c a4a8cc d8dcf0 ffffff ffffff', lambda a, e: (poly([(a - 8, e - 10), (a + 9, e - 10), (a + 9, e + 2), (a, e + 13), (a - 8, e + 2)], '3c3a64'), poly([(a - 6, e - 8), (a + 7, e - 8), (a + 7, e + 1), (a, e + 10), (a - 6, e + 1)], 'd8dcf0'), b(a - 1, e - 6, 3, 13, '502094'), b(a - 5, e - 3, 11, 3, '502094')), torn=22)
    armour(104, 214, -1); armour(376, 214, 1); dusk('9c98e8', [(240, 100, 220, 'd8d0ff', .50), (240, 230, 160, 'b8b0ff', .35)], .36, edge=.55)
    chain(240, 0, 14); v.beam(188, 14, 292, 19, '1a1230 2c2048 4a3a6c 7460a0 b0a0d8', 5)                       # the great candle ring
    for i in range(7): x = 192 + i * 16; candle(x, 14, 8, VIOLET); halo(x, 4, 16, 'b080ff', .28, 3)
    for x, g in ((132, 236), (348, 238)): halo(x, g - 24, 34, 'a070ff', .26); [candle(x + d, g, h, VIOLET) for d, h in ((0, 20), (7, 12), (-7, 14))]
    heap(40, 256, 3, 6, 1.2, '1c1844 48408c 8078c0 bcb4e8 ece8ff ffffff'); heap(440, 256, 3, 7, 1.2, '1c1844 48408c 8078c0 bcb4e8 ece8ff ffffff')


def abyss_lord():
    """The bottom of everything: ribs of the last visitor, falls of fire, and the hole they came through."""
    begin(W, H, 14); at = swirl(240, 88, 150, '0a0208 1c040e 3c0a16 701420 b03024 f07030 ffd070', 6, 2.4, 4, .62); px = kit.im.load()
    for y in range(200):
        for x in range(W): px[x, y] = at(x, y) + (255,)
    stars(80, 150, 9, ('ff9c50', 'ffd890', 'c03c30')); rock = '08040a 160a12 28121a 421c20 662c28 964830 d08048'
    rocks(lambda x, y: max(30 - 26 * math.sin(clip(x / W) * math.pi) + 10 * noise(x * .05, 1, 2) - y, 112 - 48 * math.sin(clip(y / 230) * math.pi) + 16 * noise(y * .035, 2, 3) - x, x - (W - 112 + 48 * math.sin(clip(y / 230) * math.pi) - 16 * noise(y * .035, 5, 3))), rock, 17, 21, 1.0); drips(lambda x: 28 - 26 * math.sin(clip(x / W) * math.pi) + 5, rock, 18, 14, (16, 62), 8)
    for x, r, h in ((130, 13, 92), (152, 9, 58), (346, 13, 96), (326, 8, 54)):                                    # pillars of rock from below
        rocks(lambda a, e: r * clip((e - 196 + h) / h) ** .7 * (1 + .3 * noise(e * .1, x, 2)) - abs(a - x) if 196 - h < e < 200 else 0, rock, x, 14, 1.3)
    crust(192, '0a0408 1a0a10 2e1418 4c2020 743228 a85434', 19, crack=.13); ribs(26, 224, 104, 4, 3, 1, 22); ribs(454, 224, 104, 4, 4, -1, 22)
    dusk('a06070', [(240, 100, 190, 'ff9060', .60), (240, 236, 220, 'ff8040', .55), (56, 150, 80, 'ff8040', .5), (424, 150, 80, 'ff8040', .5)], .36, edge=.5); t_ = v.ramp(FIRE); px = kit.im.load()
    for y in range(204, H):                                                                                   # what glows keeps its light
        d = y - 192 + 9; s = d * .62
        for x in range(W):
            if y > 226 or 90 < x < 390:
                k, a, e, gap = cell((x - 240) / s + 40 + noise(x * .04, y * .07, 19) * .5, math.log(d) * 3.4, 19); q = .13 * (.7 + 1.1 * noise(x * .02, y * .05, 22))
                if gap < q: px[x, y] = t_[int(clip(1.02 - gap / q * .85 + (noise(x * .2, y * .5, 19) - .5) * .3, 0, .999) * 6)] + (255,)
    for cx, wide, top in ((58, 9, 60), (420, 10, 48)):                                                         # fire falls down the walls
        for y in range(top, 200):
            half = wide * (.7 + .5 * noise(y * .05, cx, 3) + .5 * max(0, (y - 180) / 20)); [px.__setitem__((int(cx + i + 4 * math.sin(y * .03)), y), t_[int(clip(.86 - abs(i / half) * .5 + (noise(i * .5, y * .07, cx) - .5) * .55, 0, .999) * 6)] + (255,)) for i in range(-int(half), int(half) + 1)]
        halo(cx, 140, 60, 'ff7030', .22, tall=1.4)
    for x, y in ((190, 96), (292, 108), (170, 40), (318, 34)): chain(x, 0, y); skull(x, y + 14, 1.2, 0, 'ff8030')
    heap(112, 256, 4, 8, 1.4, '2c1018 643028 a4664c d8a47c fce0b8 ffffff'); heap(372, 258, 4, 9, 1.4, '2c1018 643028 a4664c d8a47c fce0b8 ffffff')


def goblin_king():
    """The market in the goblins' hands, the evening it burned."""
    begin(W, H, 15); v.heaven('1c1038 341a54 5c2a64 8c3c64 c0544c e88040 fcb452 ffdc84', 10, 176); v.orb(240, 150, 34, 'fff0bc', 'ffb860', 3, 1.6); v.cumulus([(90, 90, 190, 50), (380, 80, 210, 54), (240, 60, 150, 34)], 'ffc070 e07848 a44450 6c2c54 441e48', 8, 'c05c50', False, (.2, .6))
    v.cliffs([(70, 84, 100, 1.9), (410, 78, 104, 1.9)], '3c1c48 542850 743a58 9c5058 c87454 f0a060', 9, 176, 'f09850', 240, 1.1, None, fall=1.2, blur=.55); v.conifers(lambda x: 174, '341844 482048 642e4c 8c4450', 10, (10, 24), 6, hx('e08c50')); red = '28061a 5c0e22 9c1c28 d44030 f47c48 ffc488'
    for n, x, g in (('b_EC002_dmg1', 34, 190), ('b_RS002_dmg1', 450, 190), ('shop_Cake', 126, 186), ('shop_Seed', 356, 186)): put(dead(world(n), (.78, .56, .62), (22, 2, 18), ('241430', '3c2040')), x, g)
    soil(lambda x: 184, '1c0e1c 341a26 542c2e 7c443a a8644a d4905c f8c880', 12, lambda x, y: .22 * max(0, 1 - math.hypot((x - 240) / 150, (y - 184) / 60)))
    for x, s in ((100, 1), (380, -1)):                                                                       # sharpened stakes, crossed
        for i in range(5): a = x + (i - 2) * 19; [(line_([(a - q * 11, 216), (a + q * 11, 186)], '1c0f12', 5), line_([(a - q * 11 - 1, 215), (a + q * 11 - 1, 186)], 'a87246', 3), line_([(a - q * 11 - 2, 214), (a + q * 11 - 2, 187)], 'e8bf84')) for q in (-1, 1)]
        v.beam(x - 50, 199, x + 50, 204, TIMBER, x)
    for x, top, c in ((66, 26, red), (414, 26, red), (168, 60, '0c2018 1a4028 2c6c38 50983c 94c850 dcf08c'), (312, 60, '0c2018 1a4028 2c6c38 50983c 94c850 dcf08c')): v.beam(x - 24, top, x - 20, 218, TIMBER, x); cloth(x, top + 6, 40, 78, c, x, sign=lambda a, e: skull(a, e + 6, 2.3)); skull(x - 22, top + 3, 1.6, 2)
    dusk('b07088', [(240, 170, 210, 'ffc080', .62), (24, 210, 100, 'ff9c50', .6), (456, 210, 100, 'ff9c50', .6)], .36, edge=.5)
    for x, g, s in ((20, 160, 3), (462, 156, 4), (130, 140, 5)): fire(x, g, 13, 40, s); halo(x, g - 16, 48, 'ff8838', .28)
    for x, s in ((36, 1), (444, 2)): brazier(x, 246, 1.2, s); halo(x, 200, 56, 'ff9440', .26)
    coins(120, 250, 40, 18, 3); coins(362, 252, 46, 21, 4); heap(196, 256, 2, 5, 1.0); heap(290, 258, 2, 6, 1.0); barrel(90, 246, 11, 26); barrel(400, 248, 11, 26)


def ogre_lord():
    """The ogre's larder: a bog between hills, with bones bigger than houses."""
    begin(W, H, 16); v.heaven('2a3444 444a50 6c6a54 98905c c8b868 ecd884 fcf0b0', 11, 176); v.orb(250, 124, 25, 'fffce0', 'fff0a0', 3, 1.7); v.cumulus([(110, 76, 220, 48), (370, 66, 230, 54), (250, 38, 160, 30)], 'fff0b0 d8c07c a09068 706c5c 4c5254', 9, 'b8a868', False, (.1, .6))
    v.cliffs([(60, 74, 120, 1.8), (424, 66, 120, 1.9), (244, 130, 90, 1.4)], '343c3c 485048 646850 88845c b4a86c dccc88', 10, 180, 'd0c078', 250, 1.2, '3c5438 5c7444 8c9c54', fall=1.3, blur=.55); b(0, 176, W, 16, '5c6c48'); v.conifers(lambda x: 180, '2c3c34 40503c 5c6c48 84905c', 11, (14, 32), 7, hx('c8bc78'))
    ribs(74, 214, 150, 5, 1, 1, 26); ribs(406, 214, 150, 5, 2, -1, 26); v.meadow(lambda x: 184 + 6 * math.sin(x * .02 + 1), '141c18 24301e 3c4826 5c6630 848840 b4b058 e4dc84', 12, light=lambda x, y: .18 * max(0, 1 - math.hypot((x - 246) / 140, (y - 190) / 60))); px = kit.im.load(); water = v.ramp('24342c 3c5040 64744c 9ca05c dcd484 fff8c0')
    for cx, cy, rx, ry in ((92, 236, 74, 11), (404, 240, 80, 12), (244, 204, 60, 5)):                            # pools with the sky in them
        for j in range(-ry, ry + 1):
            for i in range(-rx, rx + 1):
                d = math.hypot(i / rx, j / ry) + (noise(i * .06 + cx, j * .2, 3) - .5) * .35
                if d < 1 and 0 <= cx + i < W: px[cx + i, cy + j] = water[int(clip(.30 + (.45 if noise((cx + i) * .05, (cy + j) * .8, 5) > .60 else 0) + (.2 if d > .9 else 0) + (noise(i * .1, j * .5, 6) - .5) * .3, 0, .999) * 6)] + (255,)
    snag(16, 214, 170, 3, '0c0e10 1c1c18 342e24 544834 847450', -.12, 18); snag(468, 216, 166, 6, '0c0e10 1c1c18 342e24 544834 847450', .12, 18); skull(118, 224, 4.6, 5); skull(366, 226, 4.0, 4, flip=True)
    dusk('b0b090', [(248, 140, 250, 'fff0a8', .50), (440, 190, 80, 'ffb060', .5)], .42, edge=.55); kx, kg = 438, 236                      # the pot on its fire
    fire(kx, kg + 2, 20, 26, 4); halo(kx, kg - 10, 52, 'ff9c40', .28); t_ = v.ramp(IRON)
    for j in range(-22, 16):
        half = 24 * math.sqrt(max(0, 1 - (j / 23) ** 2)) if j > -16 else 23 if j < -18 else 20
        for i in range(-int(half), int(half) + 1):
            if kx + i < W: px[kx + i, kg - 22 + j] = t_[int(clip(.52 - abs(i / 24 + .4) * .45 + (.35 if j < -18 else 0) + (noise(i * .3, j * .3, 2) - .5) * .2, 0, .999) * 6)] + (255,)
    o(kx, kg - 44, 21, 3, '3c5c20'); o(kx, kg - 44, 18, 2, '98c83c'); [o(kx + a, kg - 45 - e, r, r * .8, 'c8f060') for a, e, r in ((-9, 0, 3), (4, 1, 2.4), (11, 0, 2))]; line_([(kx - 6, kg - 44), (kx - 16, kg - 66)], '1c0f12', 4); line_([(kx - 7, kg - 44), (kx - 17, kg - 66)], 'cb9660', 2)
    for x, s in ((150, 1), (330, 2), (48, 3)): v.creep(lambda q: (x + q.gauss(0, 14), 246), 9, '141c18 2c3820 4c5828 7c8438 b8b858', s, 24, 5)
    heap(200, 258, 3, 5, 1.2); heap(300, 260, 2, 6, 1.2); v.creep(lambda q: (q.uniform(0, W), H + 3), 80, '0c1210 1a241a 2c3a20 485628 70803c', 5, 14, 5)


def fire_dragon():
    """The burning keep: broken towers, a river of fire and a hoard."""
    begin(W, H, 17); v.heaven('1a0818 341020 601a24 982c22 d05024 f48830 ffc04c ffe488', 12, 176); v.cumulus([(80, 84, 210, 60), (400, 74, 230, 66), (240, 44, 180, 38)], 'ffa040 d85428 902c28 541c2c 30122a', 10, 'a03824', False, (.1, .7)); px = kit.im.load(); mount = v.ramp('200c1c 341424 4c1c28 6c2a2c 94402e c86434 f49c48')
    for cx, top, half in ((150, 84, 116), (352, 72, 124)):                                                      # mountains of fire
        for y in range(top, 182):
            w_ = 11 + (half - 11) * ((y - top) / (182 - top)) ** 1.25
            for i in range(-int(w_), int(w_) + 1):
                X = cx + i
                if not 0 <= X < W: continue
                rib = noise(i / max(8, w_) * 7, y * .012, cx); t = .52 - i / w_ * .26 + (rib - .5) * .7 + (noise(X * .3, y * .2, 3) - .5) * .2; vein = abs(noise(i / max(8, w_) * 5 + 3, y * .02, cx + 5) - .5) < .028 + .03 * max(0, 1 - (y - top) / 30); px[X, y] = (hx('ffd060' if noise(X * .2, y * .2, 2) > .5 else 'ff7c28') if vein or y - top < 3 else lerp(mount[int(clip(t, 0, .999) * 7)], hx('c04c28'), .3 * (y - top) / (182 - top))) + (255,)
        fire(cx, top + 4, 13, 38, cx); halo(cx, top - 6, 46, 'ffa040', .34)
    v.conifers(lambda x: 187, '200c1c 301420 48202a 6c3030', 13, (6, 20), 5); b(0, 180, W, 7, '30141c')
    stone = '10080e 241218 3c2024 5c3430 885040 c08458'; [(turret(x, 206, w, h, 1, stone, '3c1018 7c2420 c05030', x, 'ffb040'), b(x - 4, 206 - h - 6, w + 9, 4, '241218')) for x, w, h in ((14, 52, 130), (414, 52, 138))]
    rocks(lambda x, y: (206 - y) if 60 < x < 120 and y > 150 + 20 * noise(x * .09, 1, 2) + (x - 60) * .5 else (206 - y) if 360 < x < 420 and y > 150 + 20 * noise(x * .09, 1, 3) + (420 - x) * .5 else 0, stone, 20, 10, .7)
    crust(186, '0c0408 200a0e 381418 5c2220 8c3c2a c86c3c', 21, crack=.17); dusk('c07060', [(240, 170, 240, 'ffb060', .62), (60, 200, 90, 'ff8c48', .5), (420, 200, 90, 'ff8c48', .5)], .40, edge=.5); t_ = v.ramp(FIRE); px = kit.im.load()
    for y in range(198, H):
        d = y - 186 + 9; s = d * .62
        for x in range(W):
            if y > 206 or 66 < x < 414:
                k, a, e, gap = cell((x - 240) / s + 40 + noise(x * .04, y * .07, 21) * .5, math.log(d) * 3.4, 21); q = .17 * (.7 + 1.1 * noise(x * .02, y * .05, 24))
                if gap < q: px[x, y] = t_[int(clip(1.02 - gap / q * .85 + (noise(x * .2, y * .5, 21) - .5) * .3, 0, .999) * 6)] + (255,)
    for i, (x, g, r, h) in enumerate(((40, 72, 14, 34), (440, 64, 14, 36), (100, 206, 9, 24), (382, 204, 10, 26), (10, 246, 14, 36), (470, 244, 15, 40))): fire(x, g, r, h, i + 3); halo(x, g - h * .4, r * 3.6, 'ff9838', .26)
    for x in (24, 40, 54): b(x, 116, 5, 10, 'ffb040'); b(x + 1, 114, 3, 3, 'ffe07a')
    for x in (424, 440, 454): b(x, 110, 5, 10, 'ffb040'); b(x + 1, 108, 3, 3, 'ffe07a')
    coins(76, 256, 60, 26, 5); coins(408, 256, 62, 28, 6); heap(150, 260, 2, 8, 1.0); skull(330, 262, 1.6, 3)


def shadow_demon():
    """The town with no one in it but her."""
    begin(W, H, 18); v.heaven('0a0420 160a3c 28125c 40207c 6034a0 8c54c0 c088dc', 13, 178); stars(100, 120, 10, ('f0d0ff', 'a870e0', '6c40a8')); moon(240, 66, 44, 'f8dcff', 'c070f8', 'e0b0f0', 7); v.wisps(18, '6034a0 40207c 8c54c0', 9, 30, 150, (50, 150), False)
    for x, y, s in ((150, 40, 1), (178, 56, 1), (318, 36, 1), (352, 58, 1), (120, 66, 1)): poly([(x - 8, y - 3), (x - 3, y - 1), (x, y + 1), (x + 3, y - 1), (x + 8, y - 3), (x + 5, y + 3), (x + 2, y + 1), (x, y + 4), (x - 2, y + 1), (x - 5, y + 3)], '10062a')
    for n, x, g, s in (('shop_Seed', 190, 178, .6), ('house', 292, 178, .6), ('b_EC002', 238, 178, .5)): put(dead(small(world(n), s), (.34, .22, .52), (18, 8, 44), ('a040d0', 'f0a0ff')), x, g)
    for n, x, g, f in (('b_RS002', 34, 192, False), ('shop_Cake', 118, 190, False), ('b_EC002', 446, 192, False), ('shop_Pharmacy', 362, 190, False)): put(dead(world(n), (.52, .36, .72), (14, 4, 34), ('b04ce0', 'ffc0ff')), x, g, 1, f)
    slabs(186, '0a0420 1a0c3a 2e1858 482a7c 7048a8 a880d4', 22, lambda x, y: .28 * max(0, 1 - math.hypot((x - 240) / 150, (y - 200) / 60)), first=4, grow=.13); v.creep(lambda q: (q.choice((q.uniform(0, 160), q.uniform(320, W))), 190), 40, '0a0420 1c0e38 34205c 5a3a88', 5, 8, 4)
    dusk('a888e0', [(240, 120, 230, 'e0a8ff', .46), (92, 180, 90, 'd880ff', .6), (388, 180, 90, 'd880ff', .6)], .40, edge=.55)
    for x in (92, 388): v.beam(x - 2, 142, x + 2, 226, '0a0618 1c1438 342a5c 5c4c90', x); v.stones([(222, 6, x - 7, x + 8)], '0a0618 2c2050 50408c 8c78c8', x, wide=5); b(x - 7, 122, 15, 20, '0a0618'); b(x - 5, 124, 11, 16, 'b048e8'); b(x - 3, 126, 7, 13, 'f0a0ff'); b(x - 1, 128, 3, 9, 'ffffff'); b(x, 124, 1, 16, '3c1868'); poly([(x - 9, 122), (x, 113), (x + 9, 122)], '342a5c'); halo(x, 132, 54, 'd070ff', .36)
    for x, y, r, s in ((0, 0, 78, 1), (W - 1, 0, 78, -1), (70, 92, 34, 1), (410, 92, 34, -1)): web(x, y, r, s)
    for x0, s in ((-4, 1), (484, -1)):                                                                      # roots of shadow with crystals in them
        for k in range(4): run = [(x0 + s * (i * 9 + k * 5), 270 - (62 - k * 13) * math.sin(min(1.57, i * .34 + .2)) + 20 * max(0, i - 5) * .5 + 4 * math.sin(i + k)) for i in range(10)]; line_(run, '0a0418', 9 - k); line_([(x - 1, y - 2) for x, y in run], '3c2068', 4); line_([(x - 1, y - 3) for x, y in run], '7850b0')
        [crystal(x0 + s * a, g, h, 9, s * q, VIOLET, 1) for a, g, h, q in ((18, 232, 30, -.2), (38, 224, 40, .1), (56, 238, 26, .3), (74, 252, 20, .2))]; halo(x0 + s * 40, 220, 58, 'c060ff', .24)
    heap(150, 256, 3, 7, 1.1, '1c0c38 503080 9068b8 ccace4 f4e4ff ffffff'); heap(330, 258, 3, 8, 1.1, '1c0c38 503080 9068b8 ccace4 f4e4ff ffffff')


def ancient_titan():
    """The temple the forest took back."""
    begin(W, H, 19); v.heaven('1c4c5c 2c6c74 4c9488 80b898 b8d8a8 e8f0b8 fff8d0', 14, 178); v.orb(240, 78, 26, 'fffff0', 'f8f8b8', 3, 1.8); v.cumulus([(110, 90, 170, 40), (370, 84, 180, 44)], 'ffffe8 e0ecc8 b0d4b8 80b4a8', 11, 'a8d0b0', False)
    v.cliffs([(40, 40, 120, 2.6), (440, 34, 120, 2.6), (180, 104, 70, 1.6), (306, 100, 70, 1.6)], '1c4450 2c5c60 44786c 6c9878 a0b888 d8d8a4', 12, 182, 'a8ccac', 240, 1.2, '1c5438 34743c 64a04c a8cc64', fall=1.5, blur=.55); px = kit.im.load()
    for cx, top in ((84, 58), (398, 54)):                                                                      # waterfalls
        for y in range(top, 178): half = 7 + (y - top) * .04; [px.__setitem__((cx + i, y), v.ramp('6cb0b8 a0d8d4 d8f4e8 ffffff')[int(clip(.55 + (noise(i * .7, y * .05, cx) - .5) * 1.2, 0, .999) * 4)] + (255,)) for i in range(-int(half), int(half) + 1)]
        [halo(cx + q, 176, 13, 'ffffff', .4, 3) for q in (-10, 0, 10)]
    b(0, 176, W, 12, '1c5440'); v.conifers(lambda x: 182, '123c34 1c5440 34704c 5c9458', 13, (18, 40), 7, hx('8cbc98')); stone = '14281e 243c2e 3c5844 5c7a5c 88a078 bcc898 ecf0c4'
    v.meadow(lambda x: 186, '0c2820 163c28 245434 3c743c 649848 9cc058 dce484', 14, light=lambda x, y: .16 * max(0, 1 - math.hypot((x - 240) / 140, (y - 200) / 60))); v.stones([(y, t, 240 - w_, 240 + w_) for y, t, w_ in ((188, 5, 96), (193, 6, 112), (199, 8, 128), (207, 10, 146), (217, 12, 168), (229, 14, 190))], stone, 15, lambda x, y: .10 - .26 * (noise(x * .05, y * .08, 5) > .62), wide=2.6)
    v.creep(lambda q: (240 + q.choice((-1, 1)) * q.uniform(70, 190), q.uniform(192, 246)), 110, '0c2820 163c28 245434 3c743c 649848 9cc058', 16, 7, 4)
    for x, w_, top in ((120, 34, 20), (360, 34, 20), (44, 40, -20), (436, 40, 60)): column(x, w_, top + 12, 204 + (w_ > 36) * 14, stone, x, 27, .42)
    v.stones([(4, 9, 92, 388), (13, 7, 98, 382)], stone, 17, wide=3); ivy(92, 388, 2, 26, 6, '0c2820 1c4c30 2f6c3c 58944a a0c85c', .9)
    for x, w_, top in ((120, 40, 20), (360, 40, 20), (44, 46, 0), (436, 46, 60)): ivy(x - w_ // 2, x + w_ // 2, top, 212, x, '0c2820 1c4c30 2f6c3c 58944a a0c85c', .72)
    for x, g, r in ((92, 236, 22), (386, 240, 26), (18, 250, 24), (462, 246, 22)): boulder(x, g, r, r * .66, x, stone.split(), True)
    dusk('b0d0b8', [(240, 110, 250, 'fff8c8', .48)], .46, edge=.6); rune = ([(0, 0), (0, 13)], [(0, 3), (5, 7), (0, 10)]), ([(0, 13), (4, 0), (8, 13)], [(2, 8), (6, 8)]), ([(0, 0), (7, 4), (0, 8), (7, 13)],), ([(4, 0), (4, 13)], [(0, 3), (4, 7), (8, 3)])
    for x, ys in ((120, (52, 86, 120, 154)), (360, (52, 86, 120, 154)), (44, (70, 112, 154)), (436, (96, 134, 170))):
        for i, y in enumerate(ys): halo(x, y + 6, 17, '60f0ff', .34, 3); [line_([(x - 4 + a, y + e) for a, e in q], c, w_) for c, w_ in (('0c6078', 4), ('38d8f0', 2), ('d8ffff', 1)) for q in rune[(i + x) % 4]]
    im = kit.im; ray = made(W, H, lambda: v.shafts(W, H, [(150, 26, .35), (210, 34, .15), (290, 30, -.18), (344, 22, -.4)], 'fff8c8', 40, 5)); im.alpha_composite(ray); bough(21, lambda x: 38 * (abs(x - 240) / 240) ** 2 - 4 + 5 * math.sin(x * .13), '04140f 0c2820 163c28 245434 3c743c 649848 9cc058', 15); hang = random.Random(8)
    for x in (70, 86, 158, 176, 300, 322, 396, 414): L = hang.randint(24, 60); [(b(x + round(1.4 * math.sin(j * .2)), 14 + j, 1, 2, '245434'), j % 5 == 0 and b(x + (-3 if j % 2 else 1), 14 + j, 3, 2, hang.choice(('3c743c', '649848', '9cc058')))) for j in range(L)]
    v.blooms(34, lambda q: (q.choice((q.uniform(0, 110), q.uniform(370, W))), q.uniform(212, 262)), (('f6f0e0', 'f2b83a'), ('8ce8f8', 'ffffff'), ('f8d0e0', 'ffffff')), 19, 1.3)


PLACES = {'SLIME_KING': slime_king, 'GOBLIN_CHIEF': goblin_chief, 'ALPHA_WOLF': alpha_wolf, 'SKELETON_LORD': skeleton_lord, 'ORC_WARLORD': orc_warlord, 'ELDER_ELEMENTAL': elder_elemental, 'LICH': lich, 'CURSED_ALPHA': cursed_alpha, 'PHANTOM_KNIGHT': phantom_knight, 'ABYSS_LORD': abyss_lord,
          'BS001': goblin_king, 'BS002': ogre_lord, 'BS003': fire_dragon, 'BS004': shadow_demon, 'BS005': ancient_titan}


def one(job): name, out = job; PLACES[name](); kit.im.convert('RGB').save(os.path.join(out, f'back_{name}.png'), optimize=True)


def make(only=(), out=None):
    if not out: sys.exit('name a folder; the rooms in the game come from stages.py')
    with Pool(4) as pool: pool.map(one, [(n, out) for n in only or PLACES], 1)


if __name__ == '__main__': make([q for q in sys.argv[1:] if '/' not in q], next((q for q in sys.argv[1:] if '/' in q), None))
