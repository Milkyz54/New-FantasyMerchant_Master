"""The pages of The Empty Seat that play in the sea town: the chair by the window, the shoal that turned, the pan that is blue again and the bakery on
the morning after, once for each way the story ends. Stages of 640 x 360 dots; the uppermost 25 and the lowest 44 lie under the bars of the scene.
    python3 pearl_seat.py sheet out.png [names]    a look at them
    python3 pearl_seat.py pack [names]             writes them where the game loads them"""
import math, os, random, sys
from PIL import Image, ImageDraw
import clay, kit, pearl, vista as v
from clay import Clay, fur, noise
from empty_seat import SEAT, hand, seat, spread, under
from kit import b, l, mix, o, poly
from pearl import ROOF, ball, branch, jelly, scallop, weed
from vista import clip, hx, lerp

W, H = 640, 360
HOME = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../Assets/Resources/PixelArt/Tales')
SKIN = '5a2a3c 96586a c8887c eab29a fbd4b4 ffeed4'.split()                   # the hand of the Queen
PINK = '4a1c4c 7a3470 b05494 de7cb4 f6a8cc ffd8e6'.split(); LACE = '7c6c94 aea0bc d6cad8 f0e8ec fdf8f4 ffffff'.split()


def begin(w=W, h=H, seed=1): kit.begin(w, h); random.seed(seed)
def on(im): kit.im = im; kit.d = ImageDraw.Draw(im); return im


def fill(fn, x0, y0, x1, y1, tones):
    px = kit.im.load(); t_ = v.ramp(tones); n = len(t_)
    for y in range(max(0, int(y0)), min(kit.im.height, int(y1))):
        for x in range(max(0, int(x0)), min(kit.im.width, int(x1))):
            t = fn(x, y)
            if t is not None: px[x, y] = t_[int(clip(t, 0, .999) * n)] + (255,)


def light(im, fn, col, box=None, most=.62, steps=9):
    """Light in clean steps on what is painted already: fn gives 0..1 for each dot."""
    px = im.load(); c = hx(col); x0, y0, x1, y1 = box or (0, 0, im.width, im.height)
    for y in range(max(0, int(y0)), min(im.height, int(y1))):
        for x in range(max(0, int(x0)), min(im.width, int(x1))):
            k = int(clip(fn(x, y)) * steps + noise(x * .9, y * .9, 77) * .5) / steps * most
            if k > 0: p = px[x, y]; px[x, y] = tuple(int(255 - (255 - a) * (1 - e / 255 * k)) for a, e in zip(p[:3], c)) + (p[3],)
    return im


def tint(im, fn, col, most=.5, steps=9):
    """A wash of coloured light: what lies under it turns towards the colour, in clean steps."""
    px = im.load(); c = hx(col)
    for y in range(im.height):
        for x in range(im.width):
            k = int(clip(fn(x, y)) * steps + noise(x * .9, y * .9, 78) * .5) / steps * most
            if k > 0 and px[x, y][3]: p = px[x, y]; m = .45 + .75 * max(p[:3]) / 255; px[x, y] = tuple(int(clip(a + (e * m - a) * k, 0, 255)) for a, e in zip(p[:3], c)) + (p[3],)
    return im


def dimmed(im, mul=(.72, .77, .90), keep=None):
    """The room before the light comes in."""
    px = im.load()
    for y in range(im.height):
        for x in range(im.width):
            if keep and keep(x, y): continue
            p = px[x, y]; px[x, y] = tuple(int(a * m) for a, m in zip(p[:3], mul)) + (p[3],)
    return im


def tiles(y0, y1, tones, seed, near=46, far=22, mid=W / 2, slope=0.0):
    """The floor of the town: round slabs, small far away and large in front."""
    px = kit.im.load(); t_ = v.ramp(tones); b(0, y0, W, y1 - y0, tones.split()[1]); n = len(t_); rows, y = [], float(y0) - far
    while y < y1 + near: s = far + (near - far) * clip((y - y0) / max(1, y1 - y0), 0, 1); rows.append((y, s)); y += s * .40
    for y in range(int(y0), min(H, int(y1))):
        for x in range(W):
            Y = y - (x - mid) * slope
            for r, (top, s) in enumerate(rows):
                if top + s * .56 < Y: continue
                off = r % 2 * s * .5; c = math.floor((x - mid - off) / s + .5); dx, dy = x - mid - off - c * s, (Y - top) / .84; d = math.hypot(dx, dy)
                if dy >= -.5 and d <= s * .56: break
            else: continue
            e = noise(r * 7.3, c * 3.1, seed); k = s * .56 - d; px[x, y] = t_[int(clip(.55 + (e - .5) * .36 - dx / s * .22 + (noise(x * .16, y * .3, seed) - .5) * .20 - (.34 if k < 1.4 else 0) + (.16 if 1.4 <= k < 3 and dx < 2 else 0), 0, .999) * n)] + (255,)


def pearl_(x, y, r):
    """A large pearl, with the colours that swim on it."""
    px = kit.im.load(); P = v.ramp('6a5c8c 9a88b0 c4b2cc e2d6e2 f6eef0 ffffff')
    for j in range(int(-r) - 1, int(r) + 2):
        for i in range(int(-r) - 1, int(r) + 2):
            d = math.hypot(i, j) / r
            if d > 1 or not (0 <= x + i < kit.im.width and 0 <= y + j < kit.im.height): continue
            t = .74 - (i * .30 + j * .38) / r - d ** 4 * .30 + (.18 if .74 < d < .9 and i + j > r * .5 else 0); c = P[int(clip(t, 0, .999) * 6)]
            if math.hypot(i / r + .36, j / r + .42) < .20: c = (255, 255, 255)
            px[int(x + i), int(y + j)] = c + (255,)


# ---- the chair by the window -----------------------------------------------------------------------------------------------------------------
GLASS = (440, 106, 80)


def chair():
    """The second chair of the hall, the one nobody sits on. It has been moved until the light of the round window falls on its back."""
    begin(seed=3); fill(lambda x, y: (lambda u: .50 - x / W * .06 - abs(u) ** 3 * .30 + .12 * (abs(u + .38) < .11) - .10 * ((y + int(9 * u * u)) % 46 < 2) + (noise(x * .04, y * .05, 3) - .5) * .22 - (.20 if y > 238 else 0) - .16 * clip((90 - x) / 160) + .12 * math.exp(-((x - 440) / 170) ** 2 - ((y - 106) / 130) ** 2))((x % 64) / 64 * 2 - 1), 0, 0, W, 262, '141c3e 202e5c 30467c 46649c 6488b8 90b0d0 bcd4e0')
    cx, cy, r = GLASS
    tiles(258, H, '1c2c4c 2c4468 446488 6486a4 88a8bc b0c8d0 d8e6e4', 5); b(0, 250, W, 9, '8a7440'); b(0, 250, W, 2, 'f6e2a0'); b(0, 257, W, 2, '4a3820')
    for i in range(17): pearl.pearl(8 + i * 40, 30 + 7 * abs(math.sin(i * math.pi / 4)), 3)
    im = kit.im
    # the window of coloured glass, wreathed like the one over the two chairs
    for a in range(0, 360, 20): q = math.radians(a); scallop_at(cx + math.cos(q) * (r + 9), cy + math.sin(q) * (r + 9), 15, q)
    o(cx, cy, r + 7, r + 7, '6a4418'); o(cx - .6, cy - .8, r + 6, r + 6, 'dfae4a'); o(cx, cy, r + 2, r + 2, '8a5c20'); o(cx, cy, r, r, '2c1c50'); px = im.load()
    panes = [hx(c) for c in ('ffca68', 'f690a8', '86dce8', 'bca0f0')]
    for y in range(cy - r, cy + r + 1):
        for x in range(cx - r, cx + r + 1):
            d = math.hypot(x - cx, y - cy)
            if d > r - 2: continue
            a = math.atan2(y - cy, x - cx); n = (a / (math.pi / 6) + 24.5) % 12; k = int(n); f = (n - k - .5) * math.pi / 6; q = noise(x * .13, y * .13, 4)
            if d < 25: c = lerp(hx('fff2c0'), hx('ffffff'), 1 - d / 25) if d > 8 else (255, 255, 255)
            elif d < 28: continue
            elif d < 58:
                if abs(math.sin(f)) * d < 1.2 + 0 * q or abs(f) > math.pi / 12 - 1.6 / d: continue
                c = lerp(panes[k % 4], (255, 255, 248), .20 + .34 * (q > .55) + .22 * (d < 36))
            elif d < 61: continue
            else:
                m = (a / (math.pi / 12) + 48.5) % 24; k = int(m); g = (m - k - .5) * math.pi / 12
                if abs(g) > math.pi / 24 - 1.4 / d: continue
                c = lerp(panes[(k // 2 + k) % 4], hx('fffbe8'), .06 + .30 * (q > .60)); c = lerp(c, hx('4a3a80'), .16)
            px[x, y] = tuple(int(e) for e in c) + (255,)
    for a in range(200, 300, 3): q = math.radians(a); b(cx + math.cos(q) * (r + 4.6), cy + math.sin(q) * (r + 4.6), 2, 1, 'fff4c0')
    # a curtain on the far side, tied back
    drape(566, 24, 640, 258, 6)
    # where it stood before: nobody has stepped on these stones, and they are paler
    spread([(46, 300), (132, 294), (158, 312), (62, 320)], 'e8f4f0', 54); spread([(60, 302), (124, 298), (142, 309), (72, 315)], 'fffdf0', 36)
    for i in range(3): l([(170 + i * 24, 300 - i * 1.6), (184 + i * 24, 299 - i * 1.6)], 'd8e8e8', 1)
    # the chair itself: a shell for a back, a clean one
    g = 226; X = 286; shade = Image.new('RGBA', im.size); q = ImageDraw.Draw(shade); q.polygon([(150, 330), (190, 296), (420, 296), (396, 334)], fill=(10, 14, 44, 110)); im.alpha_composite(shade); on(im)
    scallop(X + 5, g + 3, 112, 158, '081c30 0c2840 103450', 11, 4, False); scallop(X, g, 108, 154, '0c3a4c 145c6c 24848c 48aca8 84d0c4 bcece0 effff4', 11, 4, False)
    for k in range(11): a = math.pi * (k + .5) / 11; pearl_(round(X + math.cos(a) * 112), round(g - math.sin(a) * 160), 5 if k in (4, 5, 6) else 4)
    legs(X, g); pearl_(X - 104, g - 6, 17); pearl_(X + 104, g - 6, 17)
    seat(X - 90, X + 90, g + 2, g + 24, SEAT, deep=13, seed=6)
    dimmed(im, keep=lambda x, y: math.hypot(x - cx, y - cy) < r + 1)
    # the light: through the glass, over the back of the chair and down to the floor, in the colours of the panes
    def beam(x0, y0, x1, y1, w0, w1):
        def f(x, y):
            k = ((x - x0) * (x1 - x0) + (y - y0) * (y1 - y0)) / ((x1 - x0) ** 2 + (y1 - y0) ** 2)
            if not 0 < k < 1: return 0
            off = abs((x - x0) * (y1 - y0) - (y - y0) * (x1 - x0)) / math.hypot(x1 - x0, y1 - y0); w = w0 + (w1 - w0) * k; return clip((1 - off / w) * 1.8) * (1 - k * .55)
        return f
    for (x0, y0, x1, y1, w0, w1), col, m in (((440, 92, 112, 322, 40, 64), 'fff2c8', .84), ((404, 52, 58, 292, 13, 24), 'ffa0b8', .52), ((470, 150, 214, 340, 12, 21), '8cecf4', .52), ((490, 166, 300, 352, 9, 16), 'c8b0ff', .48)): tint(im, lambda x, y, f=beam(x0, y0, x1, y1, w0, w1): 0 if math.hypot(x - cx, y - cy) < r + 7 else f(x, y), col, m)
    light(im, lambda x, y: 1 - math.hypot(x - cx, y - cy) / 170, 'ffe8b0', None, .30)
    px = im.load()                                                         # the clean back: its ribs shine where the light meets them
    for y in range(80, 220):
        for x in range(200, 380):
            i, j = (x - X) / 108, (g - y) / 154; d = math.hypot(i, j); a = math.atan2(j, i); s = abs(math.sin(a * 11))
            if d < .98 and s > .84 and beam(440, 92, 112, 322, 36, 56)(x, y) > .3: px[x, y] = tuple(int(e) for e in lerp(px[x, y][:3], (255, 255, 240), .5)) + (255,)
    for x, y in ((210, 124), (330, 88), (268, 78), (352, 172), (172, 196)): star(x, y)
    light(im, lambda x, y: 0, 'ffffff'); shade_edges(im, '0a1030', .55); return im.convert('RGB')


def star(x, y): b(x - 3, y, 7, 1, 'fffbe0'); b(x, y - 3, 1, 7, 'fffbe0'); b(x - 1, y - 1, 3, 3, 'ffffff')


def shade_edges(im, col, most, mid=(.5, .46)):
    px = im.load(); c = hx(col)
    for y in range(im.height):
        for x in range(im.width):
            d = math.hypot((x / im.width - mid[0]) * 1.05, (y / im.height - mid[1]) * .92); k = int(clip((d - .34) / .34) * 7 + noise(x * .9, y * .9, 12) * .7) / 7 * most
            if k > 0: px[x, y] = tuple(int(e) for e in lerp(px[x, y][:3], c, k)) + (px[x, y][3],)


def scallop_at(x, y, r, turn):
    """A small gold shell in the frame of the window, opening away from it."""
    px = kit.im.load(); t_ = v.ramp(ROOF['gold'])
    for j in range(-r, r + 1):
        for i in range(-r, r + 1):
            d = math.hypot(i, j); a = math.atan2(j, i) - turn; a = (a + math.pi) % (2 * math.pi) - math.pi
            if d > r * (1 + .06 * abs(math.sin(a * 5))) or abs(a) > 1.35 or not (0 <= x + i < W and 0 <= y + j < H): continue
            s = abs(math.sin(a * 5)); t = .66 - (i + j) / r * .22 - .28 * (s < .3) + .18 * (d > r - 2); px[int(x + i), int(y + j)] = t_[int(clip(t, 0, .999) * len(t_))] + (255,)


def drape(x0, y0, x1, y1, seed, tones='3a1030 641c44 94305c c04c74 e27c90 f8b4b0', gather=.62):
    """A heavy curtain, gathered by a cord."""
    w = x1 - x0; knot = y0 + (y1 - y0) * gather
    def f(x, y):
        k = (y - y0) / (y1 - y0); pull = math.exp(-((y - knot) / 34) ** 2) * .46; left = x0 + w * (pull * .9 + .10 * k); u = (x - left) / max(1, x1 - left)
        if u < 0: return None
        q = math.sin(u * 19 + 1.2 * math.sin(k * 3 + seed)); return .50 + q * .26 + (.20 if q > .84 else 0) - (.20 if q < -.84 else 0) - k * .10 + (noise(x * .2, y * .04, seed) - .5) * .12 - (.2 if u < .02 else 0)
    fill(f, x0, y0, x1, y1, tones); kx = x0 + w * .46; b(kx, knot - 4, x1 - kx, 8, 'b98030'); b(kx, knot - 4, x1 - kx, 2, 'fff0b0'); b(kx, knot + 3, x1 - kx, 1, '5a3014'); pearl_(round(kx + 3), round(knot), 7)
    for i in range(7): x = kx + 6 + i * 2; b(x, knot + 7, 1, 20 - abs(i - 3) * 2, ('dfae4a', 'f6d67c')[i % 2])


def legs(X, g):
    """The gold it stands on."""
    fill(lambda x, y: (lambda u, k: .68 - u * .26 - k * .22 - (.24 if y < g + 28 else 0) + (.22 if k > .06 and k < .10 else 0) - .12 * (abs(math.sin(u * 11)) < .22) + (noise(x * .2, y * .3, 9) - .5) * .12 if abs(u) < 1 - .10 * math.sin(k * math.pi) else None)((x - X) / 92, (y - g - 20) / 84), X - 92, g + 20, X + 93, g + 104, ROOF['gold'])
    for s in (-1, 1): o(X + s * 78, g + 104, 16, 7, '5a3014'); ball(X + s * 78, g + 98, 15, 11, ROOF['gold'], 3)
    scallop(X, g + 92, 34, 40, ROOF['pearl'], 7, 2, False); pearl_(X, g + 84, 7)


def sister():
    """The Queen's hand and the cloth in it, on the pearl of the armrest. She has stopped, and waits for the answer."""
    clay.SCALE = 2; c = Clay(140, 90); fold = lambda a, s: fur(.6, a, 9, 2.2, s); X = 30       # the sleeve comes from outside the picture
    q = c.lump(z=0, tex=fold(-12, 3)); q.slab(PINK, [(-10, 16), (14, 24), (44, 32), (32 + X, 38), (37 + X, 46), (35 + X, 58), (42, 66), (12, 74), (-10, 80)], rise=11)
    for i in range(6): q = c.lump(z=12 + i * .2); q.ball(LACE, X + 35.5 + math.sin(i * 1.9) * 1.4, 37 + i * 4.4, 4.0, 3.2)
    for i in range(5): q = c.lump(z=9 + i * .2); q.ball(PINK, X + 30 + math.sin(i * 1.7), 38.6 + i * 4.4, 3.2, 2.8)
    q = c.lump(z=5, gloss=.1); q.limb(SKIN, (32 + X, 48, 5.2), (45 + X, 49, 4.7)); q = c.lump(z=8, gloss=.15); q.ball(SKIN, 50 + X, 49.4, 7.6, 6.2)
    CLOTH = '6a5a78 a090a4 d0c0b8 f0e2c4 fcf4dc ffffff'.split(); q = c.lump(z=3, tex=fold(58, 8)); q.slab(CLOTH, [(x + X, y) for x, y in ((43, 50), (58, 44), (69, 49), (73, 56), (74, 66), (70, 71), (65, 69), (60, 74), (54, 71), (49, 74), (45, 68))], rise=6)
    for i, (e, n, d_, r_) in enumerate(((-4.2, 12, 0, 2.2), (-1.0, 15, 2.2, 2.3), (2.4, 14, 3.0, 2.2), (5.4, 10.5, 3.0, 1.9))): f = c.lump(z=13 + i * .5, gloss=.25); f.limb(SKIN, (52 + X, 49.4 + e * .8, r_), (52 + X + n * .56, 47.6 + e, r_ * 1.02), (52 + X + n, 50 + e + d_, r_ * .82)); c.mark(round(52 + X + n + .4), round(49.4 + e + d_), 'ffd0dc', 1, 1)
    f = c.lump(z=16, gloss=.25); f.limb(SKIN, (49 + X, 45, 2.8), (55 + X, 42, 2.4), (60 + X, 43, 1.9)); c.mark(61 + X, 42, 'ffd0dc', 1, 1)
    q = c.lump(z=15, gloss=1); q.limb(ROOF['gold'].split()[:6], (41 + X, 44, 1.2), (42.4 + X, 49, 1.5), (41 + X, 54, 1.2)); q = c.lump(z=17, gloss=1); q.ball(LACE, 42.6 + X, 47.4, 1.9)
    c.fire(); clay.SCALE = 1; who = kit.im; back = Image.new('RGBA', who.size); back.alpha_composite(under(who, 4, 5, a=96)); back.alpha_composite(who); return back.crop((0, 24, 230, 180))


# ---- the shoal beside the boat ------------------------------------------------------------------------------------------------------------------
def water():
    """Looking down over the side at evening: the light goes a long way into the water, and far below lie the stones of the shoal."""
    w, h = 760, 420; begin(w, h, 4); px = kit.im.load(); D = v.ramp('061430 0a2044 0e2f58 14446c 1e5e80 2c7c90 4c9ca0 86bcac'); S = v.ramp('0a1c3c 123050 1e4a60 347072 5a9480 90b890')
    q = random.Random(12); stones = [(q.uniform(-20, w + 20), 40 + (q.random() ** .8) * h, q.uniform(20, 66), q.uniform(.46, .72), q.uniform(0, 9)) for _ in range(74)]; stones.sort(key=lambda s: s[1])
    for y in range(h):
        for x in range(w):
            X, Y = x + 46 * noise(x * .021, y * .024, 30) + 14 * noise(x * .07, y * .08, 32), y + 40 * noise(x * .019, y * .026, 31); far = 1 - y / h; t = .28 + far * .32 + (noise(X * .013, Y * .021, 3) - .5) * .30 + (noise(X * .05, Y * .04, 4) - .5) * .12; c = D[int(clip(t, 0, .999) * 6)]; bed = None
            for sx, sy, r, f, k in stones:
                i, j = (x - sx) / r, (y - sy) / (r * f); m = i * i + j * j + (noise(x * .09 + k, y * .09, 6) - .5) * .5
                if m < 1: bed = .80 - (i * .26 + j * .44) - m * .30 + (noise(x * .2, y * .2, 7) - .5) * .34
            deep = clip(.12 + .80 * (y / h) ** 1.3 - .30 * (noise(X * .014, Y * .016, 9) - .4))                          # the shoal rises towards the boat
            if bed is not None: c = lerp(c, S[int(clip(bed, 0, .999) * 6)], int(deep * 8 + noise(x * .9, y * .9, 5) * .6) / 8)
            px[x, y] = tuple(int(e) for e in c) + (255,)
    net = lambda x, y, s: abs(noise(x * .034 + 3 * noise(x * .02, y * .02, s), y * .052, s) - .5)                  # the light that swims on the bottom
    for y in range(h):
        for x in range(w):
            a, e = net(x, y, 20), net(x + 40, y * 1.2, 21)
            if a < .020 or e < .014: k = .16 + .20 * (y / h); px[x, y] = tuple(int(i) for i in lerp(px[x, y][:3], hx('9cdcc0'), int(k * 8) / 8)) + (255,)
    for s, c, n in ((0, 'ffd8a0', 150), (1, 'f8a890', 90)):                                                       # evening on the skin of the water, more of it far away
        for i in range(n): y = (q.random() ** 2.1) * h * .72; x = q.uniform(0, w); l_ = q.uniform(5, 26) * (1.25 - y / h); b(x, y, l_, 1, c); q.random() < .5 and b(x + l_ * .2, y + 1, l_ * .5, 1, 'fff4d0')
    return kit.im.convert('RGB')


def coral():
    """What grows on the shoal and moves with the water."""
    begin(200, 120, 6); [weed(18 + i * 17 + (i * 7) % 9, 118, 40 + (i * 23) % 44, ('1f5c64', '2a7674', '2f7a5a')[i % 3], i, 0, 2) for i in range(10)]
    for x, y, c in ((40, 116, '9c4468'), (118, 117, 'a8604c'), (170, 116, '6c5498')): [branch(x, y, 15, a, c, 4, 4.4) for a in (1.0, 1.6, 2.2)]
    px = kit.im.load()                                                     # they stand under water: the lower, the less of them is seen
    for y in range(120):
        for x in range(200):
            if px[x, y][3]: px[x, y] = tuple(int(e) for e in lerp(px[x, y][:3], hx('144468'), .34 + .30 * (y / 120))) + (255,)
    return kit.im


def fish(n):
    """One of the shoal, seen from above, its head to the right. n: where its tail is."""
    begin(34, 20); bend = (0, 1, 0, -1)[n]; T = v.ramp('123048 1c4c64 2c7488 5ca8ac a4dcd0 f0fff0'); px = kit.im.load()
    for x in range(4, 31):
        k = (x - 4) / 26; mid = 9.5 + bend * 2.6 * (1 - k) ** 2 * math.cos(k * 2.4); r = 4.6 * math.sin(math.pi * clip(k * .86 + .10)) ** .8 * (1 if k > .16 else .5)
        for y in range(20):
            d = (y - mid) / max(.6, r)
            if abs(d) <= 1: t = .56 - d * .22 - abs(d) ** 2 * .26 + .30 * (abs(d) < .22) * (k < .9) + (.12 if (x + y) % 5 == 0 else 0); px[x, y] = T[int(clip(t, 0, .999) * 6)] + (255,)
    y = 9.5 + bend * 2.6; poly([(6, y), (0, y - 4 + bend), (1, y), (0, y + 4 + bend)], '2c7488'); l([(6, y), (1, y - 3 + bend)], 'a4dcd0', 1); poly([(16, 5), (12, 2), (20, 5)], '3c8c98'); poly([(16, 14), (12, 17), (20, 14)], '1c4c64'); b(27, 7, 1, 1, '061430'); b(27, 11, 1, 1, '061430')
    return kit.im


def cast():
    """The shadow of the Maybe Tuesday on the water, her mast and her sail with it. No more than that."""
    begin(470, 250); px = kit.im.load()
    for y in range(250):
        for x in range(470):
            u = (x - 210) / 196; r = 52 * max(0, 1 - abs(u) ** 2.6) * (1.0 if u < 0 else 1 - u ** 3 * .5); w_ = 4 * math.sin(x * .09 + y * .16) + (noise(x * .08, y * .16, 5) - .5) * 9; d = r + w_ - abs(y - 170)
            s = min((y - 14) * .9, (116 + (x - 160) * .22) - y, x - 150 + (y - 60) * .22, 330 - x - (y - 40) * .4) + w_ * .8; m = 5 - abs(x - 214 + (y - 120) * .1) + w_ * .2 if 20 < y < 160 else -9; e = max(d, s, m)
            if e > 0: px[x, y] = (4, 12, 34, 150 if e > 9 else 112 if e > 4 else 66)
    return kit.im


def side():
    """The top plank of the boat, close to us: worn wood, a rope round a cleat, and the foam under it."""
    begin(700, 130, 8); wood = '1c0e14 3a2018 5e3826 875534 b07c4c dcae74 f8dca0'; g = lambda x: 40 - 16 * math.sin(clip(x / 700) * math.pi * .55) + 7
    fill(lambda x, y: None if y < g(x) else (lambda d: (.90 - (noise(x * .02, d * .5, 3) - .5) * .30 - d * .008 if d < 26 else .24 if d < 29 else .54 - (d - 29) / 90 * .30 + (noise(x * .03, d * .4, 4) - .5) * .40 - (.24 if (d - 29) % 24 < 2 else 0) + (.14 if 2 <= (d - 29) % 24 < 4 else 0)) - .12 * clip((x - 470) / 240) + (.12 if d < 2 else 0))(y - g(x)), 0, 0, 700, 130, wood)
    for i in range(9): x = 30 + i * 82; y = g(x); o(x, y + 13, 3, 2.2, '3a2018'); o(x - .5, y + 12.4, 2, 1.3, 'dcae74')
    for i in range(30): x = 8 + i * 23 + (i * 13) % 9; y = g(x) + 8 + (i * 7) % 14; l([(x, y), (x + 9 + i % 7, y - 1)], '875534', 1)
    x, y = 480, g(480) + 14; b(x - 26, y - 7, 52, 7, '4a5068'); b(x - 26, y - 7, 52, 2, 'b8c4d4'); b(x - 7, y - 2, 14, 12, '2c3248'); b(x - 7, y - 2, 3, 12, '8490a8')
    R = ('5a4030', 'a8845c', 'e4c890', 'fff0c0')
    for k, (dx, dy, r1, r2) in enumerate(((-4, 3, 24, 9), (3, 1, 22, 8), (-1, -2, 20, 7))): pts = [(x + dx + math.cos(a / 14 * math.pi) * r1, y + dy + math.sin(a / 14 * math.pi) * r2) for a in range(29)]; l([(p, q + 1.6) for p, q in pts], R[0], 6); l(pts, R[1], 5); l([(p, q - 1) for p, q in pts], R[2], 2); [b(p, q - 1, 1, 2, R[0]) for p, q in pts[::2]]
    l([(x + 20, y + 5), (x + 60, y + 18), (x + 96, y + 60), (x + 110, y + 118)], R[0], 7); l([(x + 20, y + 4), (x + 60, y + 17), (x + 95, y + 60), (x + 109, y + 118)], R[1], 5); l([(x + 19, y + 3), (x + 59, y + 16), (x + 93, y + 60), (x + 107, y + 118)], R[2], 2)
    return kit.im


def foam(n):
    """White water along the hull."""
    begin(700, 34); q = random.Random(40)
    for i in range(120): x = q.uniform(0, 700); a = math.sin(n / 4 * math.pi * 2 + i * 1.3); y = 24 - 16 * math.sin(clip(x / 700) * math.pi * .55) + 7 - q.uniform(0, 11) * (1 + .35 * a); w_ = q.uniform(4, 22); b(x + a * 3, y, w_, 1 + (i % 3 == 0), ('f4fff4', 'c4ece0', '8cc8c4')[i % 3])
    return kit.im


# ---- the bakery on the morning after ------------------------------------------------------------------------------------------------------------
DOOR = (322, 270, 82, 196)                                                   # middle, threshold, half its width, height
CRUST = '3a1410 6a2c18 a05428 cc8038 eaae5c fcd894 fff4cc'


def arch(x, y, e=0.0):
    """Whether this dot is inside the door, or up to e dots outside of it."""
    cx, g, r, h = DOOR; top = g - h; turn_ = top + r * 1.05
    if y > g: return False
    if y >= turn_: return abs(x - cx) <= r + e
    j = (turn_ - y) / (r * 1.05 + e); return j <= 1 and abs(x - cx) <= (r + e) * (1 - j ** 1.9) ** .56


def sheared(im, s, mid=W / 2):
    """Everything on it leans: whole columns move, so no dot is blurred."""
    out = Image.new('RGBA', im.size)
    for x in range(im.width): out.paste(im.crop((x, 0, x + 1, im.height)), (x, round((x - mid) * s)))
    return out


def loaf(x, g, w, seed=1, crooked=0.0, tones=CRUST):
    """A loaf with three cuts. crooked: how far it has slid to one side while it baked."""
    h = w * .52; cuts = [(-.46, .30), (-.02, .40), (.42, .30)]
    def f(a, e):
        k = (g - e) / h; i = (a - x) / (w / 2) - crooked * k * .8
        if not 0 <= k <= 1.2: return None
        lid = (1 - abs(i) ** 2.3) ** .5 * (1 + crooked * .34 * i) if abs(i) < 1 else 0
        if k > lid or (k < .12 and abs(i) > .93): return None
        t = .50 + (k / max(.2, lid)) * .30 - i * .20 + (noise(a * .22, e * .22, seed) - .5) * .18 - (.20 if k < .14 else 0) - (.10 if k > lid - .06 else 0)
        for c, r in cuts:
            q = (i - c) * 1.9 - (k - .62) * .9
            if abs(k - .60) < r and abs(q) < .16: t = .92 - abs(q) * 1.2 if q > -.05 else .20
        return t
    fill(f, x - w * .8, g - h * 1.3, x + w * .8, g + 1, tones)


def shelf(warm):
    """Three boards with bread. On the evening-warm morning the whole street has moved, and the boards with it."""
    begin(200, 260, 11); wood = '1c0f12 3a2018 5e3826 875534 b07c4c dcae74'
    fill(lambda x, y: (lambda u: .44 - u * .10 - (.22 if y % 58 < 5 else 0) + (noise(x * .03, y * .4, 5) - .5) * .30 - (.2 if (x - 14) % 34 < 2 else 0))((x - 100) / 90), 12, 12, 188, 236, '120a14 2a1620 44242a 6a3c34 8c5840')
    def goods():
        for r, (g, row) in enumerate(((74, ((34, 40, 1), (78, 34, 2), (118, 40, 3), (160, 36, 4))), (132, ((36, 36, 5), (82, 46, 6), (134, 40, 7), (170, 30, 8))), (190, ((42, 46, 9), (100, 44, 10), (152, 40, 11))))):
            for x, w, s in row: bent = .0 if not warm else (.62 if s == 6 else .16 + .10 * math.sin(s * 2.1)); x += (5 + s % 3) if warm else 0; o(x + 3, g, w * .52, 3.4, '1a0c14'); loaf(x, g, w, s, bent)
            fill(lambda x, y, g=g: .74 - (y - g) / 9 * .42 + (noise(x * .05, y * .6, g) - .5) * .30 - (.20 if y > g + 6 else 0), 6, g, 194, g + 8, wood); b(6, g + 8, 188, 3, '140a12')
    goods()
    for x in (4, 186): fill(lambda a, y, x=x: .66 - (a - x) / 10 * .42 + (noise(a * .4, y * .05, x) - .5) * .28, x, 4, x + 10, 248, wood)
    scallop(100, 14, 98, 24, ROOF['gold'], 13, 3, False); b(0, 13, 200, 4, 'b98030'); b(0, 13, 200, 1, 'fff4c0'); [pearl_(8 + i * 23, 18, 3) for i in range(9)]
    b(4, 236, 192, 12, '3a2018'); b(4, 236, 192, 2, 'b07c4c')
    return sheared(kit.im, .055, 100) if warm else kit.im


def oven():
    """The old oven: scales of baked clay, a wide mouth and a pearl over it. What burns in it lies on a layer of its own."""
    begin(230, 300, 12); im = kit.im; cx, g = 112, 268
    fill(lambda x, y: .60 - (x - 112) / 40 * .50 + (noise(x * .2, y * .2, 3) - .5) * .24 - (.26 if (y + 3) % 17 < 2 else 0), 92, 0, 134, 70, '2a1418 5a2820 8c4430 b8664a dc9070 f6bc98')
    def f(x, y):
        i, j = (x - cx) / 104, (g - y) / 218
        if j < 0 or i * i + j ** 2.4 > 1: return None
        r = (y - 40) // 15; k = (x + (r % 2) * 13) % 26; e = min(k, 25 - k); d = (y - 40) % 15; lip = abs(k - 13) / 13; low = d + 5 * lip ** 2 > 13.4
        return .60 - i * .34 - (1 - j) * .10 + (noise(x * .10, y * .10, 6) - .5) * .20 - (.30 if low or e < 1 and d < 9 else 0) + (.14 if d < 3 and not low else 0) - .22 * (i * i + j ** 2.4) ** 3
    fill(f, 4, 44, 222, g, '3a1410 6a2c20 9c4c34 c87250 e89c74 fcc89c fff0d0'); q = ImageDraw.Draw(im)
    mouth = lambda e: [(cx - 54 - e, g), (cx - 54 - e, g - 58)] + [(cx + math.cos(a) * (54 + e), g - 58 - math.sin(a) * (46 + e)) for a in [math.pi * (1 - i / 24) for i in range(25)]] + [(cx + 54 + e, g)]
    q.polygon(mouth(12), fill=hx('5a3014') + (255,)); q.polygon(mouth(11), fill=hx('dfae4a') + (255,)); q.polygon(mouth(8), fill=hx('b98030') + (255,)); q.polygon(mouth(2), fill=hx('4a2018') + (255,)); q.polygon(mouth(0), fill=hx('1c0a12') + (255,))
    for a in range(100, 176, 4): b(cx + math.cos(math.radians(a)) * 64, g - 58 - math.sin(math.radians(a)) * 56, 2, 1, 'fff4c0')
    fill(lambda x, y: None if ((x - cx) / 53) ** 2 + (max(0, g - 58 - y) / 45) ** 2 > 1 or abs(x - cx) > 53 else .20 + .50 * clip((y - g + 70) / 70) - abs(x - cx) / 110 - (.16 if (y + (x // 18 % 2) * 6) % 12 < 1 else 0), cx - 53, g - 104, cx + 54, g, '12060e 2a0e14 4a1a18 6e2c1c')
    pearl_(cx, g - 116, 9); scallop(cx, g - 122, 26, 20, ROOF['gold'], 7, 3, False); b(cx - 74, g - 3, 148, 11, '6a4030'); b(cx - 74, g - 3, 148, 3, 'e8b48c'); b(cx - 74, g + 7, 148, 2, '2a1418')
    for x in (cx - 90, cx + 86): b(x, g - 40, 5, 40, '2a1418')
    return im


def flames(n, low=False):
    """What is on the fire. low: the draught from the door presses it to the back."""
    from empty_seat import tongue
    begin(W, H, 5 + n); q = random.Random(9)                                 # as large as a stage, because the flames look for its edges there
    for i in range(5): x = 22 + i * 18; b(x - 12, 84 + (i % 2) * 4, 26, 7, '3a1c18'); b(x - 12, 84 + (i % 2) * 4, 26, 2, '7a3c24'); o(x + 13, 87 + (i % 2) * 4, 3.4, 3.4, 'c06a38')
    for i in range(26): x = q.uniform(12, 106); b(x, 80 + q.uniform(0, 12), 2 + i % 3, 2, ('ff9c40', 'd8441c', 'ffd880', 'a82814')[(i + n) % 4])
    if low: [tongue(24 + i * 20, 86, 20 + 7 * math.sin(n * 2.1 + i * 1.9), 7, -2.2, i + n * 7) for i in range(4)]
    else: [tongue(18 + i * 17, 88, 44 + 15 * math.sin(n * 2.1 + i * 1.7) + (12 if i in (2, 3) else 0), 12, .36 * math.sin(n * 1.6 + i), i + n * 7) for i in range(6)]
    return kit.im.crop((0, 0, 120, 100))


def cloth(kind):
    """The cloth in the door, two halves with a loaf sewn on them. -1: it hangs still; 0 to 3: the wind blows it into the shop."""
    begin(260, 170, 14); px = kit.im.load(); R = v.ramp('5a1c34 8a3048 bc4c60 e07c80 f6aea0 ffdcc4'); C = v.ramp('8c7484 b8a4a4 dcccbc f4ead4 fffaec'); G_ = v.ramp('6a3a14 b0702c e8b458 fce0a0')
    for half in (0, 1):
        for a in range(0, 320):
            u = a / 319
            for e in range(0, 420):
                k = e / 419
                if kind < 0: X = 50 + half * 81 + u * 78 + 1.3 * math.sin(k * 5 + half) * k; Y = 6 + k * (96 + 2.4 * abs(math.sin(u * math.pi * 4)))
                else: ph = kind / 4 * math.pi * 2; lift = k ** 1.5; X = 50 + half * 81 + u * (78 + 26 * lift) - (58 - half * 20) * lift + 7 * math.sin(k * 4.4 - ph + half * .8) * k; Y = 6 + 84 * k - 26 * lift + 12 * math.sin(k * 3.6 - ph + u * 1.6 + half) * k + 3 * abs(math.sin(u * math.pi * 4)) * k + 20 * lift * (1 - u) * (.6 + .4 * math.sin(ph))
                x, y = int(X), int(Y)
                if not (0 <= x < 260 and 0 <= y < 170): continue
                fold = math.sin(u * 15 + (0 if kind < 0 else k * 3 - kind * 1.57)); t = .56 + fold * .20 - k * .06 + (.10 if u < .06 else 0) + (0 if kind < 0 else .16 * math.sin(k * 4.4 - kind * 1.57 + u * 2)); ramp = R
                if k > .86: ramp = C; t += .10
                elif abs(k - .80) < .022: ramp = G_
                m, n_ = (u - .5) * 1.0, (k - .46) * 1.22; d = (m / .27) ** 2 + (n_ / .17) ** 2
                if d < 1: ramp = G_ if d > .74 or any(abs(m - c - n_ * .3) < .018 and abs(n_) < .10 for c in (-.13, 0, .13)) else C
                px[x, y] = ramp[int(clip(t, 0, .999) * len(ramp))] + (255,)
    b(40, 2, 172, 6, '5a3014'); b(40, 2, 172, 5, 'b98030'); b(40, 2, 172, 2, 'f6e2a0'); pearl_(38, 5, 5); pearl_(214, 5, 5)
    return kit.im


def street(warm):
    """What one sees through the door: the old street, and behind it the houses that have neighbours again."""
    import pearl_scenes as s
    global HOUSES
    if not HOUSES: HOUSES = s.houses()
    begin(); v.heaven('16506c 2a7484 58989c 98bc9c dccc94 fce0a4' if warm else '4c90ac 74b4c4 9cd0d4 c4e8e0 e4f8ec f8fff4', 21, 232); im = kit.im; hz = 'c8b888' if warm else 'b8dcdc'
    v.shafts(W, H, [(210, 26, .10), (300, 40, .04), (380, 26, -.03)], 'ffe8b0' if warm else 'ffffff', 60); im.alpha_composite(kit.im); on(im)
    for n, x, g, z, h_ in (('h_conch', 262, 214, .62, .62), ('h_hall', 330, 212, .66, .66), ('h_scallop', 398, 214, .62, .62), ('o_seed', 258, 232, .86, .24), ('o_cup', 390, 232, .86, .22)):
        if n in HOUSES: p, X, Y, _ = HOUSES[n]; p = s.small(p, z); p = s.haze(v.mood(p, (1.0, .92, .80) if warm else (.80, .92, 1.0), (10, 4, 0) if warm else (6, 14, 18), False), hz, h_); im.alpha_composite(p, (round(x - p.width / 2), round(g - p.height)))
    on(im); tiles(228, 300, '2c4450 4c6a6c 7c8c78 a8a484 d0c090 f0dca4' if warm else '4c6c80 6c90a0 90b0b8 b0ccd0 d0e4e2 ecf8f2', 7, 30, 12)
    return sheared(im, .07, DOOR[0]) if warm else im


HOUSES = None


def bakery(warm):
    """The shop from behind its counter, the same corner on both mornings: oven, door and bread."""
    out = street(warm).convert('RGBA'); begin(seed=9); cx, g, r, h = DOOR
    fill(lambda x, y: (lambda a, d: .54 - .24 * (abs(math.sin(a * 17)) < .20) + .12 * (abs(math.sin(a * 17)) > .86) - .10 * (int(d) % 52 < 2) + (noise(x * .05, y * .05, 4) - .5) * .22 - .16 * abs(x - 320) / 320 - (.16 if y > 258 else 0))(math.atan2(470 - y, x - 320), math.hypot(x - 320, y - 470)), 0, 0, W, 272, '2c1218 54242a 82403c ac6450 d08c6c ecb894 fcdcbc')
    tiles(268, H, '2a1c28 4a343a 6c5048 8c6c5a ac8a70 ccac8c', 15); b(0, 266, W, 6, '5e3826'); b(0, 266, W, 2, 'dcae74'); im = kit.im; px, q = im.load(), out.load()
    N = v.ramp('6a5c8c 9a88b0 c4b2cc e2d6e2 f6eef0 ffffff')
    for y in range(40, g + 1):
        for x in range(cx - r - 20, cx + r + 21):
            if arch(x, y): px[x, y] = q[x, y]
            elif arch(x, y, 2): px[x, y] = hx('2a1830') + (255,)
            elif arch(x, y, 13): a = math.atan2(g - h + r * 1.05 - y, x - cx); rib = abs(math.sin(a * 13)) if y < g - h + r * 1.05 else abs(math.sin(y * .19)); px[x, y] = N[int(clip(.66 - (x - cx) / 200 * (1 if warm else -.6) - .30 * (rib < .24) + .14 * (rib > .9), 0, .999) * 6)] + (255,)
            elif arch(x, y, 15): px[x, y] = hx('3a1a2c') + (255,)
    b(cx - r - 22, g - 2, r * 2 + 44, 8, 'a8a0b8'); b(cx - r - 22, g - 2, r * 2 + 44, 2, 'fffaf0'); b(cx - r - 22, g + 5, r * 2 + 44, 2, '3a2838'); scallop(cx, g - h - 3, 34, 28, ROOF['gold'], 9, 2, False); pearl_(cx, g - h - 6, 8)
    im.alpha_composite(oven(), (2, 4)); im.alpha_composite(shelf(warm), (438, 34)); on(im)
    # the peel leans beside the oven, and a jar of flour stands under it
    l([(230, 268), (214, 116)], '3a2018', 5); l([(229, 268), (213, 116)], 'b07c4c', 3); poly([(204, 120), (224, 117), (221, 78), (212, 70), (202, 80)], '875534'); poly([(206, 118), (218, 116), (216, 80), (211, 74), (204, 82)], 'dcae74')
    # the counter close to us: a board of old wood, paper, and the first loaf of the day
    fill(lambda x, y: .74 - (y - 300) / 80 * .30 + (noise(x * .02, y * .5, 3) - .5) * .42 - (.3 if y in (322, 323) else 0) + (.2 if y < 302 else 0), 0, 300, W, H, '1c0f12 3a2018 5e3826 875534 b07c4c dcae74 f8dca0'); b(0, 298, W, 2, '1c0f12')
    spread([(252, 316), (352, 312), (410, 322), (300, 328)], '1c0a14', 110); poly([(236, 308), (336, 300), (398, 316), (296, 326)], 'c8ac84'); poly([(236, 307), (336, 299), (397, 315), (296, 325)], 'f0dcb4'); l([(236, 307), (336, 299)], 'fff8e0', 1); l([(262, 310), (346, 303)], 'd8c098', 1); loaf(318, 317, 64, 20, .52 if warm else 0)
    im = kit.im
    if warm:
        light(im, lambda x, y: 1 - math.hypot((x - 114) / 1.5, y - 226) / 190, 'ff9c40', None, .52); light(im, lambda x, y: 1 - math.hypot((x - 322) / 1.2, (y - 230) / 1.0) / 170, 'ffd48c', None, .30); tint(im, lambda x, y: .9, 'ffb060', .14)
        spread([(500, 176), (548, 172), (572, 182), (520, 186)], '4a1420', 90)
    else:
        dimmed(im, (.66, .74, .88), lambda x, y: arch(x, y)); tint(im, lambda x, y: 0 if arch(x, y) else (1 - abs(x - 322 + (y - 262) * .35) / (70 + (y - 262) * 1.6)) * 1.6 if y > 262 else 0, 'e0f8ff', .62)
        light(im, lambda x, y: 0 if arch(x, y) else 1 - math.hypot(x - 322, (y - 170) / 1.2) / 190, 'b8e4f4', None, .30); light(im, lambda x, y: 1 - math.hypot((x - 114) / 1.4, y - 244) / 84, 'ff8c40', None, .34)
    shade_edges(im, '1a0a1c' if warm else '0a1030', .55); return im.convert('RGB')


def bakery_look(warm):
    im = bakery(warm).convert('RGBA'); im.alpha_composite(cloth(-1 if warm else 1), (194, 78)); im.alpha_composite(flames(0, not warm), (54, 178)); return im


# ---- the blue pan --------------------------------------------------------------------------------------------------------------------------------
PAN = (286, 200, 150, 74)
LIES = (PAN[0] - 170, PAN[1] - 100)                                         # where the pan is laid on the picture of the scales


def pan(blue):
    """The pan on the dish of the scales. Its dent is where it always was; only the colour comes and goes."""
    cx, cy, rx, ry = PAN; begin(500, 220, 5); X, Y = 170, 100
    T = v.ramp('0c1a3c 14284e 1c3260 2a4a8c 3a6ec0 5c94e0 8ab8f0 d4ecff') if blue else v.ramp('1e2024 2c2f34 3e4248 565b62 747a82 949aa2 b8bec4 e8ecee'); w, h = kit.im.size; px = kit.im.load()
    wood = v.ramp('2a1410 5e3826 8c5838 b07c4c e0b07c')                      # the handle was never blue
    for x in range(X + rx - 12, 490):
        k = (x - X - rx + 12) / (490 - X - rx + 12); r = 15 - 5 * math.sin(k * math.pi) + (4 if k > .92 else 0); m = Y - 8 - 26 * k
        for y in range(int(m - r), int(m + r) + 1):
            d = (y - m) / r
            if k > .985 - abs(d) * .02: continue
            t = .66 - d * .40 + (noise(x * .05, y * .5, 4) - .5) * .30 - (.4 if k < .10 and k > .08 else 0); px[x, y] = wood[int(clip(t, 0, .999) * 5)] + (255,)
    o(462, Y - 32, 7, 6, '1c0c0c'); o(462, Y - 31.4, 5, 4, '3a2018'); b(X + rx - 14, Y - 21, 26, 26, '4a4038'); b(X + rx - 14, Y - 21, 26, 4, 'b8a890'); [o(X + rx - 6 + i * 13, Y - 8, 2.4, 2.4, 'e8dcc0') for i in range(2)]
    for y in range(h):
        for x in range(w):
            i, j = (x - X) / rx, (y - Y) / ry; m = math.hypot(i, j); low = math.hypot(i, (y - Y - 26) / ry)
            if m > 1:
                if low <= 1 and y > Y: d = (y - Y) / ry; t = .40 - i * .26 - (d - .4) * .20 + (noise(x * .07, y * .3, 6) - .5) * .12; px[x, y] = T[int(clip(t, 0, .999) * 8)] + (255,)
                continue
            a = math.atan2(j, i)
            if m > .90: t = .72 + .24 * math.cos(a + 2.3) + (noise(a * 9, 1, 3) - .5) * .10
            elif m > .74: t = .30 - .24 * math.cos(a + 2.3) + (noise(x * .1, y * .1, 5) - .5) * .06
            else: t = .33 - (i * .10 + j * .10) + (noise(x * .05, y * .09, 7) - .5) * .05 + (.10 if abs(m - .56) < .012 else 0) + (.06 if abs(m - .36) < .010 else 0)
            u, w_ = (i - .30) / .21, (j - .46) / .16; q = u * u + w_ * w_                                          # the dent
            if q < 1: t = (.10 + .30 * clip(w_ * .8 + u * .3 + .2) if q < .74 else .62 if w_ + u * .5 > 0 else .08) + (noise(x * .2, y * .2, 8) - .5) * .06
            if math.hypot((i + .46) / .22, (j + .44) / .11) < 1 and m < .74: t = .86 if math.hypot((i + .50) / .13, (j + .46) / .06) < 1 else .66
            px[x, y] = T[int(clip(t, 0, .999) * 8)] + (255,)
    for i, (x, y, l_) in enumerate(((96, 78, 16), (150, 118, 11), (212, 84, 20), (236, 104, 9), (124, 132, 12), (180, 66, 14))): b(x, y, l_, 1, ('4a6cb0' if blue else '6c7178') if i % 2 else ('162a58' if blue else '34383e'))
    for i, (x, y) in enumerate(((62, 60), (96, 158), (296, 132))): b(x, y, 5, 3, '2c1c1c'); b(x, y, 3, 1, '5a3c34')           # chips in the enamel
    return kit.im


def fill_shade(x, y, rx, ry):
    x_ = Image.new('RGBA', kit.im.size); ImageDraw.Draw(x_).ellipse((x - rx, y - ry, x + rx, y + ry), fill=(16, 10, 12, 130)); kit.im.alpha_composite(x_)


def grey():
    """Brine's scales on the square, on the evening on which there is no blue: grey stone, grey water, and a little orange."""
    import pearl_scenes as s
    global HOUSES
    if not HOUSES: HOUSES = s.houses()
    begin(seed=6); v.heaven('2a2c30 34373c 43474d 555a60 6b7076 858a8e', 22, 250); im = kit.im
    ash = lambda p: _ash(p)
    for n, x, g, z, hz in (('h_conch', 70, 214, .9, .50), ('h_nautilus', 196, 208, .8, .56), ('h_hall', 336, 212, .9, .54), ('h_scallop', 470, 212, .9, .50), ('h_urchin', 592, 214, .9, .48)):
        p = s.haze(_ash(s.small(HOUSES[n][0], z)), '6c7074', hz); im.alpha_composite(p, (max(0, round(x - p.width / 2)), round(g - p.height)), (max(0, -round(x - p.width / 2)), 0))
    on(im); tiles(206, H, '24262a 34373c 484c52 5e636a 787d84 969ba0', 17, 60, 18)
    for x, g, k in ((26, 262, 104), (612, 268, 112)):
        begin(60, 150); pearl.post(30, 146, k); p = _ash(kit.im); im.alpha_composite(p, (max(0, x - 30), g - 146), (max(0, 30 - x), 0))
    on(im)
    # the beam of the scales, their chains and the wide dish
    B = '2a1c10 5a3c18 8c6428 b88c40 dcb868 f8e4a8'; cx, cy = PAN[0], PAN[1] + 34
    b(cx - 4, 0, 8, 46, '5a3c18'); b(cx - 4, 0, 3, 46, 'dcb868')
    for s_ in (-1, 1): l([(cx, 40), (cx + s_ * 206, cy + 2)], '3a2810', 4); l([(cx - 1, 40), (cx + s_ * 206 - 1, cy + 2)], 'b88c40', 2); [b(cx + s_ * 206 * i / 26, 40 + (cy - 38) * i / 26, 2, 2, 'f8e4a8') for i in range(1, 26, 2)]
    spread([(110, 322), (500, 322), (560, 346), (60, 346)], '0c0e12', 120)
    fill(lambda x, y: (lambda i, j: None if i * i + j * j > 1 else .52 - i * .20 - j * .20 + (noise(x * .05, y * .2, 3) - .5) * .07)((x - cx) / 214, (y - cy) / 44), cx - 214, cy - 44, cx + 215, cy + 45, B)
    fill(lambda x, y: (lambda i, j: None if i * i + j * j > 1 or ((x - cx) / 214) ** 2 + ((y - cy) / 44) ** 2 <= 1 else .46 - i * .26 - j * .28 + (noise(x * .06, y * .3, 4) - .5) * .05 + (.24 if abs(((x - cx) / 214) ** 2 + ((y - cy) / 44) ** 2 - 1.05) < .05 else 0))((x - cx) / 214, (y - cy) / 78), cx - 214, cy, cx + 215, cy + 79, B)
    fill_shade(cx + 14, cy + 8, 166, 34)
    im = _ash(kit.im, .16); light(im, lambda x, y: 1 - math.hypot(x - 612, y - 170) / 120, 'ff9c50', None, .36); light(im, lambda x, y: 1 - math.hypot(x - 26, y - 170) / 110, 'ff9c50', None, .32); im.alpha_composite(pan(False), LIES); shade_edges(im, '101216', .6); return im.convert('RGB')


def _ash(im, keep=.10):
    """No blue is left in it, and of the warm colours only a little."""
    im = im.copy(); px = im.load()
    for y in range(im.height):
        for x in range(im.width):
            r, g, e, a = px[x, y]
            if not a: continue
            m = r * .34 + g * .46 + e * .20; warm = clip((r - e) / 150); k = keep + .62 * warm * warm; px[x, y] = tuple(int(clip(m + (i - m) * k * j, 0, 255)) for i, j in ((r, 1), (g, .9), (min(e, m), .7))) + (a,)
    return im


# ---- the wet receipt ---------------------------------------------------------------------------------------------------------------------------------
SLIP = (146, 4, 336, 240)                                                    # the part of the page the receipt lies on; the water comes from its corner beside the cup


def soak():
    """How the water goes over the receipt, from the corner that was dipped to the other edge, in eight steps. The last one is the page with the crown itself."""
    dry, wet = (Image.open(os.path.join(HOME, n + '.png')).convert('RGB') for n in ('lastSlip', 'lastCrown')); x0, y0, x1, y1 = SLIP; d, w = dry.load(), wet.load(); out = {}
    way = lambda x, y: math.hypot(x - 329, (y - 14) * 1.15) + (noise(x * .11, y * .11, 3) - .5) * 44 + (noise(x * .4, y * .4, 5) - .5) * 9
    spots = {(x, y): way(x, y) for y in range(y0, y1) for x in range(x0, x1) if sum(abs(a - e) for a, e in zip(d[x, y], w[x, y])) > 6}; far = max(spots.values())
    for n in range(8):
        im = Image.new('RGBA', (x1 - x0, y1 - y0)); px = im.load(); reach = far * (.10 + .90 * ((n + 1) / 8) ** .9)
        for (x, y), k in spots.items():
            if k < reach: px[x - x0, y - y0] = (hx('7cc4d4') if reach - k < 3 and n < 7 else hx('b8e4e4') if reach - k < 5 and n < 7 else w[x, y]) + (255,)
        out[f'seatSoak{n}'] = im
    return out


def soak_look():
    s = soak(); im = Image.new('RGBA', (W, H)); one = Image.open(os.path.join(HOME, 'lastSlip.png')).convert('RGBA').crop((140, 0, 340, 240)); x = 0
    for n in (0, 2, 5): p = one.copy(); p.alpha_composite(s[f'seatSoak{n}'], (SLIP[0] - 140, SLIP[1])); im.alpha_composite(p, (x, 0)); x += 210
    return im


ALL = {'seatSoak': soak, 'seatCold': lambda: bakery(False), 'seatWarm': lambda: bakery(True), 'seatCloth': lambda: {'seatCloth' + ('Still' if n < 0 else str(n)): cloth(n) for n in range(-1, 4)}, 'seatFire': lambda: {f'seatFire{n}': flames(n) for n in range(4)}, 'seatEmber': lambda: {f'seatEmber{n}': flames(n, True) for n in range(4)},
       'seatScale': grey, 'seatPan': lambda: pan(True), 'seatChair': chair, 'seatSister': sister, 'seatSea': water, 'seatWeed': coral, 'seatFish': lambda: {f'seatFish{n}': fish(n) for n in range(4)}, 'seatCast': cast, 'seatSide': side, 'seatFoam': lambda: {f'seatFoam{n}': foam(n) for n in range(4)}}


def shoal_look():
    """The shoal as the scene shows it."""
    im = Image.new('RGBA', (W, H)); im.alpha_composite(water().convert('RGBA'), (0, 0), (60, 20)); c = coral(); f = [fish(n) for n in range(4)]; q = random.Random(3); im.alpha_composite(c, (20, 170)); im.alpha_composite(c.transpose(Image.FLIP_LEFT_RIGHT), (440, 150))
    for i in range(34): p = f[i % 4]; im.alpha_composite(p, (int(150 + (i % 9) * 42 + q.uniform(-14, 14)), int(66 + (i // 9) * 40 + q.uniform(-12, 12) + 10 * math.sin(i % 9 * .7))))
    im.alpha_composite(cast(), (-90, 30)); im.alpha_composite(foam(0), (0, 240)); im.alpha_composite(side(), (0, 246)); return im


LOOKS = {'soak': soak_look, 'shoal': shoal_look, 'cold': lambda: bakery_look(False), 'warm': lambda: bakery_look(True), 'pan': lambda: (lambda im: (im.alpha_composite(pan(True), LIES), im)[1])(grey().convert('RGBA'))}


if __name__ == '__main__':
    mode = sys.argv[1]; names = (sys.argv[3:] if mode == 'sheet' else sys.argv[2:]) or list(ALL); got = {}
    for n in names: p = (ALL | LOOKS)[n](); got.update(p if isinstance(p, dict) else {n: p})
    if mode == 'pack': [(p.save(os.path.join(HOME, k + '.png'), optimize=True), print(k, p.size)) for k, p in got.items()]
    else:
        s = Image.new('RGB', (max(p.width for p in got.values()) * 2, sum(p.height * 2 + 6 for p in got.values())), (90, 100, 120)); y = 0
        for p in got.values(): q = p.convert('RGBA').resize((p.width * 2, p.height * 2), 0); s.paste(q, (0, y), q); y += q.height + 6
        s.save(sys.argv[2]); print(s.size)
