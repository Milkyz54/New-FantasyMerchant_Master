"""Half-timbered storybook houses seen a little from the side: fieldstone foot with steps, cream plaster between dark oak beams, an
upper floor that leans out, steep shingle roofs that sag with age, dormers, stone chimneys and leaded windows with a lamp behind.

Everything is made of flat faces in space. A Face maps its own (along, down) pixels to the picture, so shingles, stones and
plaster follow the slant of a roof or a side wall. house() puts one building together; streets.py and town.py say which."""
import math, random
from kit import *
from clay import noise
from buildings import icon
import kit

OAK = ['1e0f0c', '38190f', '5a2d18', '7e4524', 'a5663a', 'c98d58']
ROCK = ['2b2830', '4c4a54', '6c6a72', '8a8789', 'a9a5a0', 'c9c4b8', 'e4dfcf']
PLASTER = dict(cream=['8a6440', 'b48c5c', 'd6b27c', 'ecd09c', 'f6e2b8', 'fdf0cf'], white=['84716a', 'aa988a', 'cfc0aa', 'e8dcc6', 'f5eedc', 'fffaf0'], rose=['7c4a44', 'a46e60', 'cc9a84', 'e6bca4', 'f4d6c0', 'fdeadb'],
               mint=['4e6654', '718c70', '9db492', 'c0d2ae', 'dae6c8', 'eff6e0'], sky=['48596e', '6c8296', '98acb8', 'bfd0d4', 'dae6e4', 'eff7f2'], grey=['4a4650', '6a646c', '8e868a', 'aca4a2', 'c8c0b8', 'e2dcd0'], dusk=['3a3050', '54486e', '766890', '988ab0', 'b8aecb', 'd8d2e4'])
SHINGLE = dict(teal=['0f2a30', '184047', '22585c', '2f7272', '43908a', '6cb3a4'], blue=['1a2440', '283a5c', '3a5278', '4f6c94', '6d8cb0', '98b4ce'], green=['1c2a10', '2f4418', '486222', '638030', '86a044', 'aec264'], red=['42100e', '661a14', '8e2a1c', 'b24028', 'd05c38', 'e88a58'],
               rust=['3a180c', '5e2a12', '864018', 'aa5a24', 'cc7a38', 'e8a45c'], brown=['26140e', '422418', '623826', '825038', 'a26c4c', 'c49470'], plum=['2a1230', '442048', '643466', '844c84', 'a46ca0', 'c89ac0'], violet=['1c1638', '302858', '473c7a', '625698', '8478b4', 'aca2d0'],
               pink=['4e1a34', '782e4c', 'a24a68', 'c46c86', 'de94a6', 'f2c0c8'], slate=['1c202c', '303644', '484e60', '62697c', '81899a', 'a8b0bc'], gold=['4a2a0c', '724412', '9c641c', 'c08630', 'dca84e', 'f2cc80'], crimson=['320a12', '54121c', '7a1e28', '9c3034', 'bc4c46', 'd87c68'])
STRAW = ['4e3216', '7a5222', 'a87a32', 'cfa24a', 'e8c46c', 'f8e0a0']
rgb = lambda h: tuple(bytes.fromhex(h)) + (255,)
_tone = {}


def tone(ramp, k):
    """Between two steps of a ramp, in half steps, so big faces stay a clean set of colours."""
    k = max(0, min(len(ramp) - 1, round(k * 2) / 2)); key = (tuple(ramp), k)
    if key not in _tone: i = int(k); _tone[key] = rgb(ramp[i] if i == k else mix(ramp[i], ramp[i + 1], .5))
    return _tone[key]


class Face:
    def __init__(s, at, along, down): s.o, s.u, s.v = at, along, down; s.k = along[0] * down[1] - along[1] * down[0]
    def to(s, a, e): return s.o[0] + a * s.u[0] + e * s.v[0], s.o[1] + a * s.u[1] + e * s.v[1]
    def of(s, x, y): x -= s.o[0]; y -= s.o[1]; return (x * s.v[1] - y * s.v[0]) / s.k, (y * s.u[0] - x * s.u[1]) / s.k

    def paint(s, w, h, shader, clip=None, sag=0):
        q = [s.to(*p) for p in ((0, 0), (w, 0), (0, h), (w, h))]; px = kit.im.load(); W, H = kit.im.size
        for y in range(max(0, int(min(p[1] for p in q))), min(H, int(max(p[1] for p in q) + sag) + 2)):
            for x in range(max(0, int(min(p[0] for p in q))), min(W, int(max(p[0] for p in q)) + 2)):
                a, e = s.of(x + .5, y + .5)
                if sag and 0 <= a <= w: a, e = s.of(x + .5, y + .5 - sag * math.sin(math.pi * a / w) * (1 - .55 * max(0, min(1, e / h))))
                if 0 <= a < w and 0 <= e < h and (not clip or clip(a, e)):
                    col = shader(a, e)
                    if col: px[x, y] = col


# ---- what the faces are covered with. Each maker returns shader(along, down).
def shingles(ramp, w, h, shadeside=0.0, rows=5, seed=0, moss=.03):
    dice = random.Random(seed * 77 + int(w) * 13 + int(h)); cuts = []
    for r in range(int(h / rows) + 2):
        x = -dice.uniform(0, 6); line = []
        while x < w + 8: n = dice.choice((5, 6, 6, 7, 8)); line.append((x, x + n, dice.gauss(0, .5), dice.random(), dice.choice((0, 0, 0, 1)))); x += n
        cuts.append(line)
    def at(a, e):
        r = int(e / rows); f = e - r * rows
        for x0, x1, t, odd, slip in cuts[r]:
            if x0 <= a < x1: break
        k = 3.1 + t - shadeside - .9 * (a / w) * (1 - shadeside * .4) + .5 * (1 - e / h); body = rows - slip
        if a - x0 < 1: return tone(ramp, k - 2)
        if f < 1: return tone(ramp, k - 1.6)
        if f >= body - 1: return tone(ramp, k - 1.4 if f < body else k - 2.2)
        if f < 2: return tone(ramp, k - .4)
        if odd < moss: return tone(SHINGLE['green'], k)
        if odd > .96: return tone(ramp, k + 1.2)
        return tone(ramp, k + (.9 if f < 3 and a - x0 < 3.4 else 0))
    return at


def thatch(w, h, shadeside=0.0, seed=0):
    def at(a, e):
        band = (e / h * 3.2) % 1; k = 3.3 - shadeside - .9 * a / w + (noise(a / 1.3, e / 7, seed) - .5) * 2.4 + (noise(a / 7, e / 6, seed + 3) - .5) * 1.4 - (1.5 if band > .88 + noise(a / 3, 1, seed) * .1 else 0) - (1.2 if e > h - 2 else 0); return tone(STRAW, k)
    return at


def plaster(ramp, w, h, dim=0.0, seed=0, worn=True):
    def at(a, e):
        n = noise(a / 5, e / 4, seed) * .65 + noise(a / 2, e / 2, seed + 9) * .35; k = 3.7 - dim - .8 * (e / h) + (n - .5) * 1.5 - (1.6 if e < 2 else .8 if e < 5 else 0)
        if worn and noise(a / 8, e / 6, seed + 31) > .72: return tone(ramp, k - (1.8 if int(e) % 3 == 0 or (int(a) + int(e) // 3 * 2) % 5 == 0 else .7))   # bare stones where the plaster has come away
        return tone(ramp, k)
    return at


def rubble(ramp, w, h, dim=0.0, rows=6, seed=0):
    dice = random.Random(seed * 131 + int(w) * 7 + int(h)); lines = []; y = 0
    while y < h + 6:
        n = dice.choice((rows - 1, rows, rows, rows + 1)); x = -dice.uniform(0, 8); line = []
        while x < w + 10: m = dice.choice((6, 7, 8, 9, 11, 12)); line.append((x, x + m, dice.gauss(0, .55))); x += m
        lines.append((y, y + n, line)); y += n
    def at(a, e):
        for y0, y1, line in lines:
            if y0 <= e < y1: break
        for x0, x1, t in line:
            if x0 <= a < x1: break
        f, g, m, n = a - x0, e - y0, x1 - x0, y1 - y0; k = 3.4 + t - dim - .7 * a / w - .5 * e / h
        if f < 1 or g < 1 or (f < 2 and g < 2) or (m - f < 1 and (g < 2 or n - g < 1)): return tone(ramp, .6 - dim * .3)
        if g < 2 or f < 2: return tone(ramp, k + 1.1)
        if n - g <= 1 or m - f <= 1: return tone(ramp, k - 1)
        return tone(ramp, k + (noise(a / 2, e / 2, seed + 5) - .5) * 1.2)
    return at


def boards(ramp, w, h, dim=0.0, wide=6, lying=False, seed=0):
    def at(a, e):
        if lying: a, e = e, a
        i = int(a / wide); f = a - i * wide; k = 3 - dim + (noise(i * 3.7, 1, seed) - .5) * 1.6 + (noise(a / 1.1, e / 7, seed + i) - .5) * 1.7; return tone(ramp, k - 2 if f < 1 else k + .9 if f < 2 else k)
    return at


# ---- beams, openings and other joinery
def beam(x0, y0, x1, y1, w=4, ramp=OAK, dim=0.0, up=0.0):
    """One oak timber, lit along its upper left edge."""
    px = kit.im.load(); W, H = kit.im.size; n = math.hypot(x1 - x0, y1 - y0) or 1; ux, uy = (x1 - x0) / n, (y1 - y0) / n; nx, ny = -uy, ux
    if nx * -.6 + ny * -.8 < 0: nx, ny = -nx, -ny                 # the normal points to the light
    for y in range(max(0, int(min(y0, y1) - w)), min(H, int(max(y0, y1) + w) + 1)):
        for x in range(max(0, int(min(x0, x1) - w)), min(W, int(max(x0, x1) + w) + 1)):
            a, e = x + .5 - x0, y + .5 - y0; t = a * ux + e * uy; s = a * nx + e * ny
            if -.2 <= t <= n + .2 and abs(s) <= w / 2:
                k = 2.6 - dim + up + (noise(t / 5, s * 1.3, 4) - .5) * 1.3; px[x, y] = tone(ramp, k + 1.2 if s > w / 2 - 1 else .7 - dim * .3 if s < 1 - w / 2 else k)


def pegged(x, y, w, h, dim=0.0): beam(x, y + h / 2, x + w, y + h / 2, h, dim=dim); [b(round(x + i), y + h - 1, 1, 1, OAK[0]) for i in range(3, int(w), 7)]


def corbels(x0, x1, y, step=9):
    for x in range(int(x0) + 3, int(x1) - 4, step): b(x, y, 4, 4, OAK[0]); b(x, y, 3, 3, OAK[3]); b(x, y, 3, 1, OAK[4])


GLOW = ['7c3414', 'b4561c', 'dc842a', 'f6b444', 'ffdc7c', 'fff6cc']


def leaded(x, y, w, h, lit=True, arch=False, mesh=4):
    """Small diamond panes. Lit ones have a lamp behind them."""
    px = kit.im.load(); ramp = GLOW if lit else ['16283a', '20405a', '2f5c76', '4a8098', '74aab8', 'b4dcdc']; r = w / 2
    for j in range(int(h)):
        for i in range(int(w)):
            if arch and j < r and math.hypot(i + .5 - r, j + .5 - r) > r: continue
            u, v = (i + .5) / w * 2 - 1, (j + .5) / h * 2 - .9; k = 4.3 - (u * u * 1.5 + v * v * 1.3) + (noise(i / 2, j / 2, x) - .5) * .8
            if mesh and ((i + j) % mesh == 0 or (i - j) % mesh == 0): k -= 1.5
            X, Y = round(x) + i, round(y) + j
            if 0 <= X < kit.im.width and 0 <= Y < kit.im.height: px[X, Y] = tone(ramp, k)
    if lit: lamp(x + w / 2, y + h / 2, 12 + max(w, h))


def window(x, y, w=13, h=16, lit=True, shutters=None, blooms=False, sill=True, arch=False):
    x, y = round(x), round(y)
    if arch: o(x + w / 2 - .5, y + w / 2 - 1, w / 2 + 2, w / 2 + 2, OAK[0]); b(x - 2, y + w // 2, w + 4, h - w // 2 + 2, OAK[0]); o(x + w / 2 - .5, y + w / 2 - 1, w / 2 + 1, w / 2 + 1, OAK[3]); b(x - 1, y + w // 2, w + 2, h - w // 2 + 1, OAK[3])
    else: b(x - 3, y - 3, w + 6, h + 6, OAK[0]); b(x - 2, y - 2, w + 4, h + 4, OAK[3]); b(x - 2, y - 2, w + 4, 1, OAK[5]); b(x - 2, y - 2, 1, h + 4, OAK[4]); b(x - 1, y - 1, w + 2, 1, OAK[1])
    leaded(x, y, w, h, lit, arch); b(x + w // 2, y + (2 if arch else 0), 1, h - (2 if arch else 0), OAK[1])
    if not arch: b(x, y + h // 2, w, 1, OAK[1])
    if shutters:
        for s in (x - 8, x + w + 3): b(s, y - 2, 6, h + 4, OAK[0]); b(s + 1, y - 1, 4, h + 2, shutters); b(s + 1, y - 1, 1, h + 2, light(shutters, .3)); b(s + 3, y - 1, 1, h + 2, dark(shutters, .35)); b(s + 1, y + 2, 4, 1, dark(shutters, .5)); b(s + 1, y + h - 3, 4, 1, dark(shutters, .5))
    if sill: b(x - 4, y + h + 2, w + 8, 3, OAK[0]); b(x - 4, y + h + 1, w + 8, 2, OAK[3]); b(x - 4, y + h + 1, w + 8, 1, OAK[5])
    if blooms:
        b(x - 3, y + h - 1, w + 6, 4, OAK[1]); b(x - 3, y + h - 1, w + 6, 3, OAK[3])
        for i in range(-3, w + 3): b(x + i, y + h - R(2, 5), 1, 4, pick(['2f5a28', '4a7f34', '79ac48'])); i % 3 == 0 and b(x + i, y + h - R(3, 6), 2, 2, pick(blooms if isinstance(blooms, (list, tuple)) else ['ffffff', 'ffd2d8', 'f27c8c', 'ffd45c']))


def shopwindow(x, y, w, h, goods, lit=True):
    """Wide window with two shelves of wares."""
    x, y, w, h = map(round, (x, y, w, h)); b(x - 3, y - 3, w + 6, h + 6, OAK[0]); b(x - 2, y - 2, w + 4, h + 4, OAK[3]); b(x - 2, y - 2, w + 4, 1, OAK[5]); b(x - 1, y - 1, w + 2, 1, OAK[1])
    leaded(x, y, w, h, lit, mesh=0); leaded(x, y, w, 5, lit); b(x, y + 5, w, 1, OAK[1])
    if goods:
        n = max(2, w // 7)
        for row, base in enumerate((y + h - 1, y + h - 9) if h >= 19 else (y + h - 1,)):
            b(x, base, w, 1, OAK[2])
            for i in range(n):
                co = goods[(i + row * 2) % len(goods)]; gx = x + round((i + .5) * w / n); tall = (i + row) % 2; b(gx - 2, base - 4, 4, 4, dark(co, .45)); b(gx - 2, base - 4, 3, 3, co); b(gx - 2, base - 4, 1, 2, light(co, .55)); tall and (b(gx - 1, base - 6, 2, 2, dark(co, .3)), b(gx - 1, base - 6, 1, 1, light(co, .4)))
    for i in range(1, max(2, w // 11)): b(x + round(i * w / max(2, w // 11)), y, 1, h, OAK[1])
    b(x - 5, y + h + 2, w + 10, 4, OAK[0]); b(x - 5, y + h + 1, w + 10, 3, OAK[3]); b(x - 5, y + h + 1, w + 10, 1, OAK[5]); [b(q, y + h + 4, 3, 4, OAK[1]) for q in (x - 1, x + w - 2)]


def door(cx, sill, w=18, h=33, col=None, stone_=True, double=False):
    """Round-headed plank door with iron straps in a ring of dressed stone; sill is the first row below it."""
    x = round(cx - w / 2); r = w / 2; top = sill - h; px = kit.im.load(); ring = 4 if stone_ else 3; ramp = OAK if col is None else [dark(col, .75), dark(col, .5), dark(col, .2), col, light(col, .2), light(col, .45)]
    for j in range(-ring - 1, h):
        for i in range(-ring - 1, w + ring + 1):
            u, v = i + .5 - r, j + .5 - r; d_ = math.hypot(u, v) if v < 0 else abs(u); X, Y = x + i, top + j
            if d_ > r + ring + .4 or not (0 <= X < kit.im.width and 0 <= Y < kit.im.height): continue
            if d_ > r + ring - .6: px[X, Y] = tone(ROCK if stone_ else OAK, .3); continue
            if d_ > r:
                if stone_: q = (math.atan2(-v, u) * (r + 2) if v < 0 else (v if u > 0 else 60 + v)) / 5.2; f = q - math.floor(q); px[X, Y] = tone(ROCK, .8 if f < .17 else 4.4 - (u > 0) * .8 + (noise(math.floor(q), 2, 3) - .5) * 1.6 + (.6 if d_ > r + ring - 1.7 else 0))
                else: px[X, Y] = tone(OAK, 3.6 if d_ > r + 1.5 else 1.2)
                continue
            f = (i % 4); k = 2.9 + (noise(i // 4 * 2.3, 1, 7) - .5) * 1.2 + (noise(i, j / 6, 2) - .5) * 1.2 - (1.5 if d_ > r - 1.3 else 0) - (.8 if j < 5 else 0); px[X, Y] = tone(ramp, k - 1.7 if f == 0 else k + .5 if f == 1 else k)
    for y in (top + round(r) + 1, sill - 8): b(x + 1, y, w - 5, 2, '1c1820'); b(x + 1, y, w - 5, 1, '6a6672')
    if double: b(x + w // 2 - 1, top + 2, 2, h - 2, OAK[0]); [b(x + w // 2 + s, sill - h // 2, 1, 3, 'e8c060') for s in (-3, 2)]
    else: b(x + w - 5, sill - h // 2 + 1, 2, 3, '1c1820'); b(x + w - 5, sill - h // 2 + 1, 1, 2, 'f0c860')


def steps(cx, y, w, n=3, rise=3):
    """Worn stone steps coming down from the sill at y."""
    for i in range(n):
        a = round(cx - w / 2 - i * 3); m = w + i * 6; top = y + i * rise; b(a - 1, top, m + 2, rise + 1, ROCK[0]); b(a, top, m, rise, ROCK[3]); b(a, top, m, 1, ROCK[6]); b(a, top + rise - 1, m, 1, ROCK[2])
        for q in range(a + R(5, 9), a + m - 3, R(9, 13)): b(q, top, 1, rise, ROCK[1])


def chimney(x, y, w, h, pot_=True, smoke=True):
    """x, y is the middle of its foot."""
    x = round(x - w / 2); top = round(y - h); b(x - 1, top, w + 2, h, ROCK[0]); Face((x, top), (1, 0), (0, 1)).paint(w, h, rubble(ROCK, w, h, 0, 5, x)); b(x + w - 3, top, 3, h, ROCK[1]) if w > 9 else None
    if w > 9: Face((x + w - 3, top), (1, 0), (0, 1)).paint(3, h, rubble(ROCK, 6, h, 1.5, 5, x + 3))
    b(x - 3, top - 3, w + 6, 5, ROCK[0]); b(x - 2, top - 3, w + 4, 3, ROCK[4]); b(x - 2, top - 3, w + 4, 1, ROCK[6]); b(x + w - 1, top - 2, 3, 2, ROCK[2])
    if pot_: b(x + w // 2 - 4, top - 9, 8, 6, '3a140e'); b(x + w // 2 - 3, top - 9, 6, 6, 'b05a34'); b(x + w // 2 - 3, top - 9, 2, 6, 'd88656'); b(x + w // 2 - 4, top - 10, 8, 2, 'c87044'); b(x + w // 2 + 1, top - 8, 2, 5, '80381f')


def canopy_(x, y, w, col, other='f4e6c8', out=9):
    """Striped cloth on two struts, hung from the beam at y."""
    n = max(4, round(w / 7)); px = kit.im.load()
    for j in range(out + 3):
        spread = round(j * .35)
        for i in range(-spread, w + spread):
            s = (i + spread) / (w + spread * 2); stripe = int(s * n); f = s * n - stripe; X, Y = round(x) + i, y + j
            if j >= out and (abs(f - .5) > .5 - (j - out) * .16 or j == out + 2 and abs(f - .5) > .28): continue
            if not (0 <= X < kit.im.width and 0 <= Y < kit.im.height): continue
            base = col if stripe % 2 == 0 else other; k = .24 - j * .045 - .16 * s; px[X, Y] = rgb(light(base, k) if k > 0 else dark(base, -k + (.18 if j >= out else 0)) if j else light(base, .5))
    glaze(x, y + out + 3, w, 2, '1a0c1448')


def hanging(x, y, sym, s=-1, face='6b3a20'):
    """Iron bracket and a painted board on the corner post; s is the side it points to."""
    b(x if s > 0 else x - 19, y, 19, 2, '1e1a22'); b(x if s > 0 else x - 19, y, 19, 1, '5c5866'); l([(x, y + 7), (x + s * 7, y + 1)], '2c2830'); cx = x + s * 11
    for q in (-5, 5): b(cx + q, y + 2, 1, 3, '4a4652')
    b(cx - 10, y + 5, 21, 21, OAK[0]); b(cx - 9, y + 6, 19, 19, face); b(cx - 9, y + 6, 19, 1, OAK[5]); b(cx - 9, y + 6, 1, 19, OAK[4]); b(cx - 8, y + 7, 17, 17, 'ead8a8'); b(cx - 8, y + 7, 17, 1, 'b89a68'); icon(sym, cx, y + 15)


def nameboard(cx, y, s, scale=1, face='4a2416'):
    """A carved oak board with cream letters, hung on two hooks; returns nothing, y is its top."""
    w = text_width(s, scale) + 8; h = 7 * scale + 6; x = round(cx - w / 2); b(x - 2, y - 1, w + 4, h + 3, OAK[0]); b(x - 1, y, w + 2, h, OAK[4]); b(x - 1, y, w + 2, 1, OAK[5]); b(x, y + 1, w, h - 2, face); b(x, y + 1, w, 1, dark(face, .45)); b(x - 1, y + h, w + 2, 1, OAK[1])
    text(x + 4, y + 4, s, '1a0c0a', scale); text(x + 4, y + 3, s, 'fbe6ae', scale); [b(q, y + h // 2 - 1, 1, 2, 'e8c060') for q in (x + 1, x + w - 2)]


def ivy(x, y, h, w=9, blooms=('ffffff', 'ffe9f0')):
    for i in range(h * 2):
        e = y - i / 2; a = x + math.sin(i * .35) * w * .3 + random.gauss(0, w * .25); o(a, e, R(1, 2), 1, pick(['23471f', '35662b', '4f8636', '76a846'])); random.random() < .16 and b(a, e - 1, 2, 2, pick(blooms))


def bush(x, y, r=7, blooms=None):
    for n, co in enumerate(('16301a', '244a22', '37682a', '528838', '7aac4a')): [o(x + dx * r * (1 - n * .12) - n * .4, y - r * .7 + dy * r - n * .9, r * (.62 - n * .1), r * (.5 - n * .09), co) for dx, dy in ((-.55, .1), (.55, .12), (0, -.25), (0, .2))]
    for _ in range(r): b(x + R(-r, r - 1), y - R(2, round(r * 1.3)), 1, 1, pick(['9cc65c', '2a5524']))
    if blooms: [b(x + R(-r + 1, r - 2), y - R(3, round(r * 1.4)), 2, 2, pick(blooms)) for _ in range(r)]


# ---- a whole house
class Body:
    """The measured box of a house: front wall x0..x1 standing on ground, the side wall running back by (dx, dy) on side s."""
    def __init__(q, x0, x1, ground, floors, storey, depth, s, foot=8, rise=.42):
        q.x0, q.x1, q.ground, q.s, q.floors = x0, x1, ground, s, floors; q.foot = ground - foot; q.dx, q.dy = depth * s, round(depth * rise); q.storey = storey if isinstance(storey, (list, tuple)) else [40] + [storey] * (floors - 1); q.lines = [q.foot]
        for h in q.storey[:floors]: q.lines.append(q.lines[-1] - h)
        q.eave = q.lines[-1]; q.edge = x1 if s > 0 else x0            # the corner between front and side

    def side(q, top): return Face((q.edge, top), (q.s, -q.dy / abs(q.dx)), (0, 1)) if q.s > 0 else Face((q.edge + q.dx, top - q.dy), (1, q.dy / abs(q.dx)), (0, 1))


def walls(q, skin, lower, jet=2, seed=1, posts=None, braces=True):
    """Foot, storeys, beams. skin is a plaster colour, lower what the ground floor is built of."""
    D = abs(q.dx); near = 1.0 if q.s > 0 else -.1                   # the side away from the sun is darker
    def cover(kind, w, h, dim, seed):
        if kind == 'stone': return rubble(ROCK, w, h, dim, 6, seed)
        if kind == 'brick': return rubble(['2c0f0e', '5a221a', '7e3524', '9c4c32', 'b86a48', 'd29068', 'e8b890'], w, h, dim, 4, seed)
        if kind == 'log': return boards(OAK, w, h, dim, 7, True, seed)
        if kind == 'plank': return boards(OAK, w, h, dim, 6, False, seed)
        return plaster(PLASTER[kind], w, h, dim, seed)
    # side wall first, then the front
    f = q.side(q.foot); f.paint(D, q.ground - q.foot, rubble(ROCK, D, 9, near * .9, 5, seed + 3))
    for i in range(q.floors):
        kind = lower if i == 0 else skin; h = q.lines[i] - q.lines[i + 1]; f = q.side(q.lines[i + 1]); f.paint(D, h, cover(kind, D, h, near, seed + i))
        if kind not in ('stone', 'brick', 'log'):
            for a in (0, D): p = f.to(a, 0); r_ = f.to(a, h); beam(*p, *r_, 4, dim=near * .7)
            if D > 18 and braces: p, r_ = f.to(2, h - 2), f.to(D - 2, 3); beam(*(p if (i + (q.s > 0)) % 2 else (f.to(D - 2, h - 2))), *(r_ if (i + (q.s > 0)) % 2 else f.to(2, 3)), 3, dim=near * .7)
        p, r_ = f.to(0, 0), f.to(D, 0); beam(p[0], p[1] + 1, r_[0], r_[1] + 1, 4, dim=near * .6)
    x0, x1, W = q.x0, q.x1, q.x1 - q.x0; b(x0 - 2, q.foot, W + 4, q.ground - q.foot + 1, ROCK[0]); Face((x0 - 1, q.foot), (1, 0), (0, 1)).paint(W + 2, q.ground - q.foot, rubble(ROCK, W + 2, 9, 0, 5, seed + 5)); b(x0 - 2, q.foot, W + 4, 1, ROCK[5])
    for i in range(q.floors):
        kind = lower if i == 0 else skin; top = q.lines[i + 1]; h = q.lines[i] - top; j = jet if i else 0; Face((x0 - j, top), (1, 0), (0, 1)).paint(W + j * 2, h, cover(kind, W, h, 0, seed + 11 + i))
        if kind not in ('stone', 'brick'):
            for x in (x0 - j + 2, x1 + j - 2): beam(x, top, x, q.lines[i], 5)
        if i: pegged(x0 - jet - 1, q.lines[i] - 2, W + jet * 2 + 2, 5); corbels(x0 - 1, x1 + 1, q.lines[i] + 3); glaze(x0, q.lines[i] + 6, W, 2, '1a0c1450')
        else: beam(x0, q.foot - 1, x1, q.foot - 1, 3) if kind not in ('stone', 'brick') else None


def side_window(q, floor, lit=True, h=15):
    f = q.side(q.lines[floor + 1]); D = abs(q.dx)
    if D < 17: return
    w = min(10, D - 12); a0 = (D - w) / 2; e0 = 9 if floor else 12; near = q.s > 0; dark_ = lambda k: tone(OAK, k - (.8 if near else 0))
    Face(f.to(a0 - 2, e0 - 2), f.u, f.v).paint(w + 4, h + 4, lambda a, e: dark_(3.4 if min(a, e) < 1 else 1 if min(a, e, w + 4 - a, h + 4 - e) < 1 else 2.6)); ramp = GLOW if lit else ['16283a', '20405a', '2f5c76', '4a8098', '74aab8', 'b4dcdc']
    Face(f.to(a0, e0), f.u, f.v).paint(w, h, lambda a, e: tone(OAK, 1) if abs(a - w / 2) < .6 or abs(e - h / 2) < .6 else tone(ramp, 3.9 - abs(a / w - .5) * 3 - abs(e / h - .45) * 2.4 - (1.2 if int(a + e) % 4 == 0 else 0)))
    if lit: lamp(*f.to(D / 2, e0 + h / 2), 20)


def gable_roof(q, rh, roof, skin, over=5, sag=3, seed=2, thick=3):
    """Ridge along the front: one big slope towards us, the gable shows on the side. Returns the slope to put dormers on."""
    x0, x1 = q.x0 - over, q.x1 + over; ridge = q.eave - rh - q.dy / 2; hx = q.dx / 2; W = x1 - x0; D = abs(q.dx); near = 1.0 if q.s > 0 else -.1; edge = q.edge + over * q.s; e0 = q.eave + 3
    # gable wall and its timbers
    f = q.side(q.eave); h = rh; tip = lambda a, e: e < 0 and -e < h * (1 - abs(a - D / 2) / (D / 2)) + 1
    F = Face(f.to(0, -h), f.u, f.v); F.paint(D, h + 1, plaster(PLASTER[skin], D, h, near, seed) if skin in PLASTER else boards(OAK, D, h, near, 6, False, seed), lambda a, e: h - e < h * (1 - abs(a - D / 2) / (D / 2)) + 2)
    p = f.to(D / 2, -h); r_ = f.to(D / 2, 0); beam(p[0], p[1], r_[0], r_[1], 3, dim=near * .7); p, r_ = f.to(D * .22, -h * .42), f.to(D * .78, -h * .42); beam(*p, *r_, 3, dim=near * .7)
    # far slope seen edge-on, then the near one
    top = (edge + hx, ridge); back = (edge + q.dx + q.s * 1, e0 - q.dy); beam(*top, *back, 5, dim=near * .5)
    slope = Face((x0 + hx, ridge), (1, 0), (-hx / (e0 - ridge), 1)); cover = thatch(W, e0 - ridge, 0, seed) if roof == 'thatch' else shingles(SHINGLE[roof], W, e0 - ridge, 0, 5, seed); slope.paint(W, e0 - ridge, cover, sag=sag)
    if roof == 'thatch':
        for x in range(round(x0), round(x1)): n = 2 + round(noise(x / 3, 1, seed) * 3); b(x, e0 - 1, 1, n, STRAW[2 if x % 3 else 1]); b(x, e0 + n - 1, 1, 1, STRAW[0])
        for i in range(round(W)):
            y = ridge + sag * math.sin(math.pi * i / W); wave = 5 + (2 if (i // 5) % 2 else 0); b(x0 + hx + i, y - 2, 1, wave, STRAW[4 if i % 3 else 3]); b(x0 + hx + i, y - 2 + wave, 1, 1, STRAW[1])
    else:
        for x in range(round(x0), round(x1)): b(x, e0, 1, 2, OAK[1]); b(x, e0, 1, 1, SHINGLE[roof][0])
        for i in range(0, round(W), 6): y = ridge + sag * math.sin(math.pi * (i + 3) / W); a = x0 + hx + i; b(a, y - 2, 6, 4, SHINGLE[roof][0]); b(a, y - 2, 5, 3, SHINGLE[roof][3]); b(a, y - 2, 5, 1, SHINGLE[roof][5])
    glaze(q.x0 - 1, e0 + 2, q.x1 - q.x0 + 2, 4, '14080c70')
    for x, d_ in ((x0, 0), (x1, .5)): beam(x + hx, ridge - 3, x, e0 + 3, 4, up=.6 - d_); b(x + hx - 2, ridge - 5, 5, 4, OAK[0]); b(x + hx - 1, ridge - 5, 3, 3, OAK[4]); b(x - 2, e0 + 1, 5, 4, OAK[0]); b(x - 1, e0 + 1, 3, 3, OAK[4])
    q.slope, q.ridge, q.w = slope, ridge, W; return slope


def dormer(q, at, w=17, h=22, roof='teal', skin='cream', lit=True, drop=.62):
    """A little gable standing on the big slope; at is its place along the roof from 0 to 1."""
    x, y = q.slope.to(at * q.w, (q.eave + 3 - q.ridge) * drop); x, y = round(x), round(y); a = x - w // 2; wall = 14; peak = y - h - 2; run = round(w * .8); lean = q.s
    # its own roof runs back into the big one, away from the front
    R_ = SHINGLE.get(roof, STRAW); side = Face((x, peak), (1, 0), ((w / 2 + 3) / (h - wall + 5), 1)) if lean >= 0 else Face((x - run, peak), (1, 0), (-(w / 2 + 3) / (h - wall + 5), 1))
    cover = shingles(R_, run, h - wall + 5, .5 if lean >= 0 else -.2, 4, x) if roof != 'thatch' else thatch(run, h, .3, x)
    side.paint(run, h - wall + 5, lambda e, g: cover(e, g) if (run - e if lean >= 0 else e) > g * .55 - 1 else None); glaze(x + (w // 2 + 2 if lean > 0 else -w // 2 - 8), y - wall + 2, 7, wall - 2, '14080c50')
    b(a, y - wall, w, wall + 1, OAK[0]); poly([(a, y - wall), (x, peak + 1), (a + w - 1, y - wall)], PLASTER[skin][3] if skin in PLASTER else OAK[2]); b(a + 1, y - wall, w - 2, wall, OAK[2]); window(a + 4, y - wall + 2, w - 8, wall - 5, lit, sill=False); b(a - 1, y - 1, w + 2, 3, OAK[0]); b(a - 1, y - 1, w + 2, 2, OAK[4])
    beam(x, peak + 3, x, y - wall - 1, 2); beam(x + .5, peak - 1, a - 4, y - wall + 4, 4, up=.7); beam(x + .5, peak - 1, a + w + 4, y - wall + 4, 4, up=-.2); b(x - 1, peak - 4, 3, 5, OAK[0]); b(x - 1, peak - 4, 2, 4, OAK[4])


def front_gable(q, a, z, rh, roof, skin, over=5, seed=4, opening='window', lit=True, own=True):
    """A gable that looks at us, over x a..z of the front; its roof runs back to the side. own is for a house with nothing behind."""
    m = (a + z) / 2; peak = q.eave - rh; half = (z - a) / 2 + over; e0 = q.eave + 3; tall = e0 - peak; dx, dy = (q.dx, q.dy) if own else (q.dx * .5 or 10, 0); s = 1 if dx > 0 else -1; R_ = SHINGLE.get(roof, STRAW); n = abs(dx) + (over if own else 0); near = .7 if s > 0 else -.3
    side = Face((m, peak), (1, -dy / abs(dx)), (half / tall, 1)) if s > 0 else Face((m - n, peak - n * dy / abs(dx)), (1, dy / abs(dx)), (-half / tall, 1)); long = shingles(R_, n, tall, near, 5, seed) if roof != 'thatch' else thatch(n, tall, near, seed); side.paint(n, tall, long)
    p, r_ = side.to(0 if s < 0 else n, 0), side.to(0 if s < 0 else n, tall); beam(p[0], p[1], r_[0], r_[1], 3, dim=.5); p, r_ = side.to(0, 0), side.to(n, 0); beam(p[0], p[1], r_[0], r_[1], 3, up=.4)
    W = z - a + 4; wall = plaster(PLASTER[skin], W, rh, 0, seed) if skin in PLASTER else rubble(ROCK, W, rh, 0, 6, seed) if skin == 'stone' else boards(OAK, W, rh, 0, 6, False, seed)
    Face((a - 2, peak), (1, 0), (0, 1)).paint(W, rh + 1, wall, lambda u, e: abs(u - W / 2) < (e + 1) / tall * half)
    if skin != 'stone': beam(m, peak + 6, m, q.eave, 3); y = q.eave - rh * .34; k = half * (y - peak) / tall - 3; beam(m - k, y, m + k, y, 3); [beam(m + s_ * k * .9, y + 1, m + s_ * k * .35, q.eave - 1, 3) or beam(m + s_ * 2, y - rh * .26, m + s_ * k * .7, y, 2) for s_ in (-1, 1)]; pegged(a - 3, q.eave - 2, z - a + 6, 4)
    if opening == 'window': window(m - 5, q.eave - rh * .36 - 7, 11, 13, lit, sill=True)
    elif opening == 'round': r = 6; y = q.eave - rh * .44; o(m, y, r + 3, r + 3, OAK[0]); o(m, y, r + 2, r + 2, OAK[4]); leaded(m - r, y - r, r * 2 + 1, r * 2 + 1, True, True, 0); [o(m, y, r - k, r - k, co) for k, co in ((0, '2a4a9c'), (1, '4a7ad0'), (3, 'f0a040'), (4, 'ffe08a'))]; [l([(m - r * math.cos(t), y - r * math.sin(t)), (m + r * math.cos(t), y + r * math.sin(t))], OAK[0]) for t in (0, math.pi / 4, math.pi / 2, math.pi * .75)]; lamp(m, y, 22)
    beam(m + .5, peak - 2, m - half - 1, e0 + 2, 5, up=.7); beam(m - .5, peak - 2, m + half + 1, e0 + 2, 5, up=-.1); b(m - 2, peak - 6, 5, 7, OAK[0]); b(m - 1, peak - 6, 3, 6, OAK[4]); b(m - 1, peak - 6, 1, 6, OAK[5])
    for s_ in (-1, 1): x = m + s_ * (half + 1); b(x - 2, e0, 5, 4, OAK[0]); b(x - 1, e0, 3, 3, OAK[4])
    glaze(a, e0 - 1, z - a, 3, '14080c60')


def lean_to(q, w, h, roof, wall='stone', opening='arch'):
    """A low addition on the shaded end of the house."""
    s = q.s; x = q.edge + (q.dx if 0 else 0); a = x if s > 0 else x - w; g = q.ground - 2; top = g - h; F = Face((a, top), (1, 0), (0, 1)); b(a - 1, top, w + 2, h + 1, ROCK[0]); F.paint(w, h, rubble(ROCK, w, h, .5 if s > 0 else 0, 6, 9) if wall == 'stone' else boards(OAK, w, h, .3, 6, False, 9))
    if opening == 'arch': window(a + w / 2 - 4, top + h * .34, 8, 12, True, arch=True, sill=False)
    rise_ = round(w * .62); R_ = SHINGLE.get(roof, STRAW); f = Face((a - (3 if s < 0 else 0), top - rise_ if s > 0 else top + 3), (1, (rise_ + 3) / (w + 3) * s), (0, 1)); f.paint(w + 3, 13, shingles(R_, w + 3, 13, .6 if s > 0 else 0, 4, 5)); p, r_ = f.to(0, 13), f.to(w + 3, 13); beam(*p, *r_, 3); p, r_ = f.to(0, 0), f.to(w + 3, 0); beam(*p, *r_, 3, up=.5)


def lodge(name, CW, floors=1, s=1, skin='cream', lower=None, roof='teal', rh=40, storey=30, ground=41, depth=24, kind='side', label=None, sym=None, goods=None, shutters=None, blooms=None, dormers=(), chim=True, cloth=None, gable=None,
          opening='window', col=None, double=False, props=None, lot=0, extra=None, before=None, dim=0, scale=1, face='4a2416', room=0, seed=1, lamps_=True, upper=True):
    """One building from top to bottom. CW is the width of the picture, the door stands in its middle; gable = (from, to, height) sets
    a smaller gable over that part of the front (0 to 1); extra(q, m) paints what only this building has."""
    hang = 23 if sym else 9; x0, x1 = (hang, CW - depth - 9) if s > 0 else (depth + 9, CW - hang); m = CW // 2; tall = [ground] + [storey] * (floors - 1); G = 8 + sum(tall) + rh + round(depth * .21) + (26 if chim else 9) + room; begin(CW, G + 9 + lot)
    q = Body(x0, x1, G, floors, tall, depth, s); sill = q.foot
    if before: before(q, m)
    walls(q, skin, lower or skin, seed=seed)
    if chim: chimney(q.edge + q.dx * .5 + (7 if s > 0 else 3), q.eave - rh * .55, 11, rh * .45 + depth * .21 + 13)
    if kind == 'side': gable_roof(q, rh, roof, skin, seed=seed)
    else: front_gable(q, x0, x1, rh, roof, skin, seed=seed, opening=opening)
    for at in dormers: dormer(q, at, roof=roof, skin=skin)
    if gable: a, z, h = gable; front_gable(q, x0 + (x1 - x0) * a, x0 + (x1 - x0) * z, h, roof, skin, own=False, seed=seed + 3, opening=opening)
    # windows upstairs
    n = max(1, round((x1 - x0) / (34 if shutters else 26)))
    for f in range(1, floors if upper else 1):
        for i in range(n): x = x0 + (x1 - x0) * (i + .5) / n; window(x - 5, q.lines[f + 1] + 6, 11, 13, (i * 3 + f * 5) % 7 != 0, shutters, blooms and (i + f) % 2 == 0 and blooms)
        n > 1 and [beam(x0 + (x1 - x0) * i / n, q.lines[f + 1] + 2, x0 + (x1 - x0) * i / n, q.lines[f] - 4, 3) for i in range(1, n) if not shutters]
    for f in range(floors): side_window(q, f, (f * 3 + floors) % 4 != 1)
    # door, shop windows and lanterns
    w = 24 if double else 18; h = 33
    for a, z in ((x0 + 5, m - w // 2 - 6), (m + w // 2 + 6, x1 - 5)):
        wide = z - a
        if wide >= 21: ww = min(34, wide - 7); X = round((a + z) / 2 - ww / 2); shopwindow(X, sill - 28, ww, 18, goods) if goods else window(round((a + z) / 2 - 6), sill - 27, 13, 16, True, None, blooms); cloth and goods and canopy_(X - 4, sill - 38, ww + 8, cloth)
        elif wide >= 15 and not (lamps_ and wide < 17): window(round((a + z) / 2 - 4), sill - 26, 9, 15)
        elif lamps_ and wide >= 9: lantern(round((a + z) / 2), sill - 23)
    door(m, sill, w, h, col, double=double); steps(m, sill, w + 6)
    if label: nameboard(m, (q.eave - 12 if floors == 1 else q.lines[1] - 9), label, scale, face)
    if sym: hanging(x0 - 2 if s > 0 else x1 + 2, (q.eave + 4 if floors == 1 else q.lines[1] + 2), sym, -s)
    if extra: extra(q, m)
    if dim: glaze(0, 0, CW, G, dim)
    if props: props(6, CW - 6, G + 3)
    if not lot: shade(m, G + 2, CW // 2 - 1, 5)
    keep(name, m, G + 2 + lot); return q


def parasol(x, y, col):
    b(x - 1, y - 24, 2, 24, OAK[2]); poly([(x - 13, y - 20), (x, y - 31), (x + 13, y - 20)], dark(col, .6)); poly([(x - 11, y - 21), (x, y - 30), (x + 11, y - 21)], col); poly([(x - 4, y - 21), (x, y - 30), (x + 4, y - 21)], cream); b(x - 7, y - 9, 14, 3, OAK[0]); b(x - 6, y - 9, 12, 1, OAK[5]); b(x - 5, y - 6, 1, 6, OAK[2]); b(x + 4, y - 6, 1, 6, OAK[2])


def banner(x, y, col, sign='ffd24d'): b(x - 1, y - 2, 11, 2, OAK[1]); b(x, y, 9, 24, dark(col, .6)); b(x + 1, y, 7, 22, col); poly([(x + 1, y + 24), (x + 4, y + 20), (x + 7, y + 24)], dark(col, .6)); b(x + 3, y + 6, 3, 5, sign); b(x + 2, y + 8, 5, 1, sign); b(x + 1, y, 1, 21, light(col))


def turret(x, w, top, ground, roof, h=26, lit=(.3, .62), flag=None):
    """A round stone tower with a cone of slates; x is its middle."""
    a = round(x - w / 2); px = kit.im.load(); cover = rubble(ROCK, w, ground - top, 0, 6, w)
    b(a - 1, top, w + 2, ground - top, ROCK[0])
    for y in range(top, ground):
        for i in range(w):
            t = math.asin(max(-1, min(1, (i + .5) / w * 2 - 1))); col = cover((t / math.pi + .5) * w * 1.3 % w, y - top); f = 1.12 - .5 * (i / w) ** 1.5 - (.25 if y - top < 5 else 0)
            if col and 0 <= a + i < kit.im.width: px[a + i, y] = tuple(min(255, round(v * f)) for v in col[:3]) + (255,)
    for k in lit: y = round(top + (ground - top) * k); window(x - 3, y - 6, 6, 11, True, arch=True, sill=False)
    R_ = shingles(SHINGLE[roof], w + 10, h, 0, 4, w); half = w / 2 + 5; poly([(x, top - h), (x + half, top + 1), (x, top + 4), (x - half, top + 1)], SHINGLE[roof][1])
    for j in range(h + 2):
        k = half * (j + 1) / (h + 1)
        for i in range(-int(k), int(k) + 1):
            y = round(top - h + j + 2.4 * (1 - (i / max(1, k)) ** 2) * j / h); f = 1.1 - .42 * (i / k * .5 + .5); col = R_((i / k * .5 + .5) * w, min(h - 1, j))
            if 0 <= round(x) + i < kit.im.width and 0 <= y < kit.im.height: px[round(x) + i, y] = tuple(min(255, round(v * f)) for v in col[:3]) + (255,)
    b(x - 1, top - h - 4, 2, 6, OAK[4]); o(x - .5, top - h - 5, 1.6, 1.6, 'f0c860')
    if flag: b(x - 1, top - h - 14, 1, 11, OAK[3]); poly([(x, top - h - 14), (x + 10, top - h - 11), (x, top - h - 8)], flag); b(x, top - h - 13, 4, 1, light(flag))


def rampart(x, y, w):
    for i in range(0, w, 9): b(x + i, y - 7, 6, 8, ROCK[0]); b(x + i + 1, y - 6, 4, 7, ROCK[4]); b(x + i + 1, y - 6, 4, 1, ROCK[6])


def stall(x, y, w, col, goods, h=34, other='f4e6c8'):
    """A timber market stall under striped canvas, foot at y."""
    for q in (x + 1, x + w - 4): beam(q + 1.5, y - h, q + 1.5, y, 4)
    canopy_(x - 3, y - h - 9, w + 6, col, other, 12); b(x - 3, y - h - 11, w + 6, 3, OAK[0]); b(x - 3, y - h - 11, w + 6, 2, OAK[4])
    b(x - 1, y - 16, w + 2, 15, OAK[0]); Face((x, y - 13), (1, 0), (0, 1)).paint(w, 12, boards(OAK, w, 12, 0, 6, False, x)); b(x - 1, y - 16, w + 2, 3, OAK[4]); b(x - 1, y - 16, w + 2, 1, OAK[5])
    for i, a in enumerate(range(x + 3, x + w - 2, 5)): co = goods[i * len(goods) // max(1, (w - 5) // 5 + 1) % len(goods)]; o(a, y - 17, 2.6, 2.4, dark(co, .45)); o(a - .4, y - 18, 1.8, 1.6, co); b(a - 1, y - 20, 1, 1, light(co, .6))
