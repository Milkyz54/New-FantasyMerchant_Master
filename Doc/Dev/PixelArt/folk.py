"""Everyone who walks. Big-headed figures seen a little from the side, facing right: shaded hair, large eyes, layered
clothes, and no outline: a shape ends in its own shade. Three frames: stand, step, step.

34 x 46 pixels with the feet on row 43, so a grown person is as tall as a shop door."""
from kit import *
from clay import spirit
import kit
from PIL import ImageDraw

HAIRCUTS = ('short', 'bob', 'long', 'twin', 'bun', 'curly', 'spiky', 'pony', 'mohawk', 'wavy')
W, H, FOOT, MID = 34, 46, 43, 17
SKIN = [['6b3324', 'b8704e', 'e6a67c', 'f8cba2', 'ffe0bd', 'fff0d8'], ['5c2a1c', 'a05c3a', 'd18f62', 'edb587', 'fbd0a4', 'ffe4c2'],
        ['6e3830', 'c07a62', 'edb096', 'fcd3b8', 'ffe8d2', 'fff6e8'], ['3a1a14', '713c26', '9c5c3a', 'bf7c50', 'd99a6a', 'eeb98a']]
STEEL = ['1c2230', '46506a', '75829a', 'a5b2c2', 'd3dde4', 'ffffff']
GOLD = ['4a2410', '8a4f16', 'c2822a', 'e8b040', 'f9d56c', 'fff3b0']
GREY = ['303030', '5c5c5c', '8c8c8c', 'bcbcbc', 'e2e2e2', 'ffffff']


def _vivid(col): p = tuple(bytes.fromhex(col)); return (max(p) - min(p)) / 255


def tones(col):
    """Six tones of one colour; shadows lean to plum, lights to yellow."""
    if isinstance(col, list): return col
    return [mix(dark(col, .74), '1c0a22', .35), mix(dark(col, .50), '2c1038', .22), dark(col, .24), col, mix(light(col, .24), 'ffe0a0', .06 + .08 * _vivid(col)), mix(light(col, .50), 'fff0c0', .08 + .16 * _vivid(col))]


def _mask(draw):
    w, h = kit.im.size; m = Image.new('1', (w + 24, h + 24)); draw(ImageDraw.Draw(m)); return {(i % (w + 24) - 12, i // (w + 24) - 12) for i, v in enumerate(m.getdata()) if v}


Image = kit.Image
E = lambda x, y, rx, ry: {(i, j) for j in range(math.floor(y - ry), math.ceil(y + ry) + 1) for i in range(math.floor(x - rx), math.ceil(x + rx) + 1) if ((i - x) / rx) ** 2 + ((j - y) / ry) ** 2 <= 1}
P = lambda *pts: _mask(lambda d: d.polygon([(a + 12, e + 12) for a, e in pts], fill=1))
Q = lambda x, y, w, h: {(i, j) for j in range(y, y + h) for i in range(x, x + w)}
move = lambda s, dx, dy: {(x + dx, y + dy) for x, y in s}


def part(pix, ramp, base=3.0, du=1.2, dv=1.1, more=None, rim=True, line=True):
    """Paints a shape in one ramp: outline, then tones from the light at the top left."""
    pix = {(x, y) for x, y in pix if 0 <= x < kit.im.width and 0 <= y < kit.im.height}
    if not pix: return
    ramp = tones(ramp); xs, ys = [p[0] for p in pix], [p[1] for p in pix]; cx, cy = (min(xs) + max(xs)) / 2, (min(ys) + max(ys)) / 2; rx, ry = max(1, (max(xs) - min(xs)) / 2), max(1, (max(ys) - min(ys)) / 2); px = kit.im.load()
    for x, y in pix:
        edge = rim and any((x + a, y + e) not in pix for a, e in ((1, 0), (-1, 0), (0, 1), (0, -1))); away = edge and ((x + 1, y) not in pix or (x, y + 1) not in pix)
        if edge and line: k = 0 if away or len(pix) < 40 else 1
        else: k = max(1, min(5, round(base - du * (x - cx) / rx - dv * (y - cy) / ry + (more(x, y) if more else 0))))
        if away and not line: k = max(1, min(k, 3) - 1)
        px[x, y] = tuple(bytes.fromhex(ramp[k])) + (255,)


def shape(pix, ramp, *a, **k):
    """The same for people, who have no line around them (owner 2026-12-24): only the side away from the light darkens."""
    part(pix, ramp, *a, line=False, **k)


def dot(x, y, col, w=1, h=1): b(x, y, w, h, col)


# ---- hair -----------------------------------------------------------------------------------------------------
def strand(cx, cy, n=9, ring=8.0):
    """Locks running out from the crown, with a band of light across them."""
    def f(x, y):
        t = math.atan2(y - cy, x - cx); r = math.hypot(x - cx, y - cy); v = .95 * math.sin(t * n + r * .22) + .35 * math.sin(t * n * 2.3)
        if abs(r - ring) < 1.6 and x < cx + 5: v += 1.25
        return v
    return f


FRINGE = {'short': (20, 21, 20, 18, 19, 21, 20, 18, 19, 20, 19, 18, 19, 20, 21, 20), 'bob': (22, 21, 21, 20, 20, 20, 21, 20, 20, 19, 20, 20, 20, 20, 21, 22),
          'long': (23, 22, 21, 20, 19, 18, 18, 19, 20, 20, 19, 19, 20, 21, 22, 23), 'spiky': (22, 20, 18, 20, 22, 19, 18, 20, 22, 19, 18, 20, 21, 18, 19, 21),
          'curly': (22, 21, 20, 20, 21, 20, 19, 20, 20, 19, 20, 20, 19, 20, 21, 21), 'swept': (24, 23, 23, 22, 22, 21, 21, 20, 20, 19, 19, 18, 18, 18, 19, 20),
          'part': (22, 21, 20, 19, 18, 17, 16, 17, 18, 19, 19, 20, 20, 21, 21, 22), 'mohawk': (17,) * 16, 'bald': (0,) * 16}


def back_hair(style, hair, dy, sway=0):
    s = strand(15, 8, 7, 99); m = lambda q: move(q, 0, dy)
    if style in ('long', 'wavy', 'half'):
        body = E(14, 19, 10.5, 10) | P((4, 18), (24, 18), (24, 33), (21, 36), (17, 34), (13, 37), (9, 35 + sway), (5, 36), (3, 28))
        if style == 'wavy': body = {(x + round(1.2 * math.sin(y * .9)) if y > 22 else x, y) for x, y in body}
        shape(m(body), hair, 2.0, .8, .9, lambda x, y: .8 * math.sin(x * 1.5 + y * .12))
    if style == 'pony':
        shape(m(E(4 - sway * .5, 21, 4, 8) | P((2, 24), (6, 24), (5 - sway, 34), (2 - sway, 32))), hair, 2.8, .7, 1.0, lambda x, y: .7 * math.sin(x * 1.9))
    if style == 'braid':
        for i in range(5): shape(m(E(6 - (i % 2) - sway * i // 5, 25 + i * 3, 2.9, 2.4)), hair, 3.2)
        dot(4, 38 + dy, 'd9534a', 4, 1)
    if style == 'bun': shape(m(E(6, 10, 5, 4.6)), hair, 3.1, 1.2, 1.2, strand(6, 8, 5, 3))


def front_hair(style, hair, dy):
    m = lambda q: move(q, 0, dy); look = 'bob' if style in ('twin', 'bun', 'pony') else 'long' if style in ('half', 'wavy', 'braid') else style; cut = FRINGE.get(look, FRINGE['short']); glow = strand(15, 7, 9, 7.5)
    if style == 'bald':
        shape(m(E(7, 22, 2.6, 3.2)), hair, 2.6); return
    if style == 'mohawk':
        shape(m(P((8, 14), (9, 5), (13, 8), (14, 2), (18, 7), (21, 3), (23, 9), (24, 15), (18, 13), (12, 14))), hair, 3.1, 1.0, 1.4, lambda x, y: math.sin(x * 1.6)); return
    cap = E(15, 17.5, 10.8, 10.2); front = {(x, y) for x, y in cap if (x < 11 and y < (27 if look in ('bob', 'long', 'swept', 'part') else 23)) or (x >= 11 and y <= cut[min(15, x - 11)] + 1)}
    if look == 'bob': front |= P((4, 17), (10, 17), (10, 26), (8, 29), (4, 27)) | P((24, 17), (26, 18), (26, 26), (25, 27))
    if look == 'long': front |= P((4, 17), (11, 17), (10, 28), (8, 34), (5, 32), (4, 26)) | P((24, 17), (26, 18), (27, 28), (25, 31))
    if look in ('swept', 'part'): front |= P((4, 17), (10, 17), (10, 26), (7, 27))
    if look == 'spiky': front |= P((4, 18), (0, 13), (6, 13), (3, 6), (10, 9), (11, 2), (16, 7), (21, 2), (21, 8), (27, 7), (25, 13), (28, 15), (25, 19))
    if look == 'short': front |= P((12, 9), (16, 4), (18, 8))
    if look == 'curly':
        for x, y in ((5, 13), (7, 9), (11, 7), (16, 6), (21, 8), (24, 12), (4, 18), (5, 23), (25, 17)): front |= E(x, y, 3.4, 3.2)
        glow = lambda x, y: 1.1 * math.sin(x * 1.25) * math.cos(y * 1.35) + (.5 if y < 12 else 0)
    if look == 'bun' or style == 'bun': pass
    shape(m(front), hair, 3.2, 1.0, .9, glow)
    if style == 'twin':
        for x, d in ((3, -1), (27, 1)): shape(m(E(x, 25, 3.6, 6.4) | P((x - 2, 27), (x + 2, 27), (x + d, 35))), hair, 3.0, 1.0, 1.0, lambda a, y: .7 * math.sin(a * 2.0)); dot(x - 1, 18 + dy, 'e2574c', 4, 2); dot(x - 1, 18 + dy, 'ff9a80', 2, 1)
    if style == 'pony': dot(5, 16 + dy, 'e8b040', 2, 3)


# ---- hats -----------------------------------------------------------------------------------------------------
def headgear(kind, col, dy, trim='e8b040'):
    m = lambda q: move(q, 0, dy)
    if kind == 'straw':
        shape(m(E(16, 13, 15.5, 4.2)), 'e0ac48', 3.2, 1.3, .8, lambda x, y: .6 * ((x + y) % 2)); shape(m(E(15, 9, 8.6, 6) - Q(0, 13, W, 9)), 'e0ac48', 3.4, 1.4, .8, lambda x, y: .6 * ((x + y) % 2)); shape(m(Q(7, 11, 17, 3)), col, 3.2, 1.2, 0, None, False)
    elif kind in ('cap', 'fish'):
        shape(m(E(15, 12, 10.6, 7.2) - Q(0, 15, W, 9)), col, 3.2, 1.4, 1.2); shape(m(P((18, 13), (29, 13), (30, 15), (18, 16))), col, 2.6, 1, 1); dot(12, 8 + dy, tones(col)[5], 3, 1)
        if kind == 'fish': dot(14, 10 + dy, 'fff0b8', 5, 2); dot(19, 9 + dy, 'fff0b8', 2, 4); dot(15, 10 + dy, '3a2030')
    elif kind == 'chef':
        shape(m(E(9, 7, 5, 4.6) | E(16, 5.4, 6, 5) | E(22, 8, 4.6, 4)), 'ece4da', 3.6, 1.2, 1.2); shape(m(Q(7, 9, 17, 6)), 'ece4da', 3.4, 1.4, .4)
    elif kind == 'witch':
        shape(m(P((9, 13), (12, 5), (9, 0), (4, 2), (11, -3), (18, 1), (23, 13))), col, 3.0, 1.5, .7, lambda x, y: .5 * math.sin(y * 1.3)); shape(m(E(16, 13.5, 16, 3.6)), col, 3.1, 1.5, .8); shape(m(Q(9, 10, 14, 3)), trim, 3.2, 1.3, 0, None, False)
    elif kind == 'elder':
        shape(m(E(15, 10, 9, 6) - Q(0, 14, W, 9)), col, 3.0, 1.4, 1.1); shape(m(Q(6, 12, 19, 3)), GOLD, 3.4, 1.4, 0, None, False); shape(m(E(15, 4, 2.4, 2)), GOLD, 3.6)
    elif kind == 'hard':
        shape(m(E(15, 13, 10.8, 8) - Q(0, 15, W, 9)), 'f0b32e', 3.4, 1.5, 1.2); shape(m(Q(4, 13, 25, 3)), 'f0b32e', 3.2, 1.4, 0); dot(13, 6 + dy, 'fff0b0', 3, 7)
    elif kind == 'band':
        shape(m(Q(5, 13, 21, 3)), col, 3.2, 1.4, 0, None, False); shape(m(P((5, 14), (0, 19), (3, 20), (6, 16))), col, 2.8)
    elif kind == 'flower':
        for x, cl in ((8, 'f2a0b8'), (12, 'fff2cf'), (16, 'e8607c'), (20, 'fff2cf'), (24, 'f2a0b8')): dot(x - 1, 10 + dy + abs(x - 16) // 4, tones(cl)[2], 4, 3); dot(x - 1, 10 + dy + abs(x - 16) // 4, cl, 3, 2); dot(x, 10 + dy + abs(x - 16) // 4, 'f8d25a')
    elif kind == 'beret':
        shape(m(E(13, 9, 11, 5) | E(18, 11, 9, 4)), col, 3.1, 1.4, 1.2, lambda x, y: .4 * math.sin(x * .9)); dot(12, 3 + dy, tones(col)[2], 2, 2); shape(m(P((21, 9), (30, 3), (31, 7), (24, 12))), trim, 3.4)
    elif kind == 'hood':
        shape(m((E(14.5, 17, 12.4, 12) | P((3, 20), (10, 28), (6, 31), (2, 27))) - E(18, 22.5, 8.4, 7.5)), col, 2.9, 1.2, 1.1, lambda x, y: .6 * math.sin((x - y) * .7))
    elif kind == 'feather':
        shape(m(P((4, 14), (12, 6), (22, 8), (31, 14), (20, 15))), col, 3.1, 1.4, 1.0); shape(m(P((8, 11), (2, 3), (1, 8), (6, 14))), trim, 3.4, .8, .8, lambda x, y: (x + y) % 2 * .8)
    elif kind == 'crown':
        shape(m(Q(8, 10, 16, 4) | P((8, 10), (8, 6), (11, 9)) | P((13, 9), (16, 4), (19, 9)) | P((21, 9), (24, 6), (24, 10))), GOLD, 3.4, 1.2, .8); dot(15, 9 + dy, 'e04a5a', 2, 2)
    elif kind == 'horns':
        shape(m(E(15, 13, 11.6, 8.6) - Q(0, 17, W, 9)), col, 3.0, 1.5, 1.2, lambda x, y: .9 if x == 15 else 0); shape(m(P((6, 13), (0, 10), (-1, 2), (4, 7), (9, 9))), 'eadfc6', 3.4); shape(m(P((23, 11), (29, 9), (32, 1), (33, 9), (27, 14))), 'eadfc6', 2.9); shape(m(Q(5, 14, 21, 3)), GOLD, 3.2, 1.4, 0, None, False)
    elif kind == 'helm':
        shape(m(E(15, 14, 11.6, 9.6) - E(19, 23, 9, 7)), STEEL, 3.2, 1.6, 1.2, lambda x, y: 1.2 if x in (14, 15) else 0); shape(m(P((12, 6), (8, 0), (2, 1), (4, 6), (0, 9), (8, 9), (13, 8))), col, 3.2, .8, .9, lambda x, y: .8 * math.sin(x + y)); shape(m(Q(7, 15, 19, 2)), GOLD, 3.4, 1.4, 0, None, False)
    elif kind == 'circlet':
        shape(m(Q(6, 15, 20, 2)), GOLD, 3.6, 1.4, 0, None, False); dot(18, 14 + dy, '4fd0e8', 2, 3); dot(18, 14 + dy, 'd8fbff')


# ---- the figure -----------------------------------------------------------------------------------------------
def face(skin, eyes, dy, brow, beard=None, bare=False, mood=None, lady=False):
    m = lambda q: move(q, 0, dy); s = skin if isinstance(skin, list) else SKIN[skin]
    shape(m(E(18, 22.5, 8.6, 7.4) | (E(16, 18, 9.6, 8.8) if bare else set())), s, 3.7, .7, .9); shape(m(E(9.5, 23.5, 2.4, 2.8)), s, 3.0); dot(9, 23 + dy, s[1], 1, 2)
    lash = mix(brow, '1c0c14', .7); t = tones(eyes); y = 21 + dy
    if mood == 'hurt':                                     # squeezed eyes, a cry, a tear
        for a, e in ((13, 0), (14, 1), (15, 2), (14, 3), (13, 4), (22, 0), (21, 1), (20, 2), (21, 3), (22, 4)): dot(a, y + e - 1, lash)
        dot(12, y - 3, lash, 3, 1); dot(15, y - 2, lash); dot(22, y - 3, lash, 2, 1); dot(20, y - 2, lash); dot(17, y + 5, '5a1420', 4, 3); dot(18, y + 7, 'e8707a', 2, 1); dot(17, y + 5, 'fff6ea', 4, 1); dot(24, y + 2, '9ae4ff', 1, 3); dot(24, y + 1, 'e8fbff')
    elif mood == 'calm': dot(13, y + 2, lash, 4, 1); dot(13, y + 1, lash); dot(16, y + 1, lash); dot(20, y + 2, lash, 3, 1); dot(20, y + 1, lash); dot(22, y + 1, lash)
    elif mood == 'glad':                                   # laughing eyes
        dot(13, y + 3, lash); dot(14, y + 2, lash); dot(15, y + 1, lash, 2, 1); dot(17, y + 2, lash); dot(20, y + 2, lash); dot(21, y + 1, lash, 2, 1); dot(23, y + 2, lash)
        dot(18, y + 5, mix(s[1], '9a3a30', .6)); dot(21, y + 5, mix(s[1], '9a3a30', .6))
    else:
        dot(14, y, lash, 4, 1); dot(13, y + 1, lash); dot(14, y + 1, 'f6f2ec', 1, 3); dot(15, y + 1, t[1], 2, 1); dot(15, y + 2, t[3], 2, 1); dot(15, y + 3, t[4], 2, 1); dot(17, y + 1, lash, 1, 2); dot(15, y + 1, 'ffffff')
        dot(21, y, lash, 3, 1); dot(21, y + 1, 'f6f2ec', 1, 2); dot(22, y + 1, t[1]); dot(22, y + 2, t[3]); dot(22, y + 3, t[4]); dot(23, y + 1, lash, 1, 2)
        if lady: dot(12, y - 1, lash); dot(12, y, lash, 2, 1); dot(24, y, lash); dot(24, y - 1, lash)
    dot(12, y + 5, mix(s[3], 'f08070', .5), 2, 1); dot(23, y + 4, mix(s[3], 'f08070', .4), 1, 1); dot(20, y + 4, s[2])
    if mood != 'hurt': dot(19, y + 6, mix(s[1], 'd8405a' if lady else '9a3a30', .5), 2, 1)
    if beard: shape(m((E(17, 28.5, 7.4, 5.4) | P((12, 29), (23, 29), (18, 37))) - Q(0, 16, W, 10)), beard, 3.2, 1.1, .9, lambda x, y: .7 * math.sin(x * 1.7)); dot(17, y + 5, tones(beard)[1], 5, 1); dot(18, y + 6, 'a85a48', 2, 1)


def item(kind, dy, back, sway=0):
    """Things carried on the back (behind the body) or in the hand (in front of it)."""
    m = lambda q: move(q, 0, dy)
    if back:
        if kind == 'greatsword': shape(m(P((3, 41), (0, 38), (24, 9), (27, 11))), STEEL, 3.2, 1.0, 1.0); shape(m(P((22, 13), (27, 17), (29, 15), (24, 10))), GOLD, 3.2); shape(m(P((26, 11), (31, 5), (33, 7), (28, 13))), '7a4326', 3.0)
        if kind == 'bow': l([(6, 14 + dy), (1, 22 + dy), (1, 30 + dy), (7, 39 + dy)], '3a1c12', 4); l([(6, 15 + dy), (2, 22 + dy), (2, 30 + dy), (7, 38 + dy)], 'b0703a', 2); l([(6, 14 + dy), (7, 39 + dy)], 'efe6d2'); shape(m(P((22, 14), (28, 12), (30, 26), (25, 28))), '7a4326', 3.0); [dot(23 + i * 2, 9 + dy + i % 2, ('e8e0d0', 'd9534a')[i % 2], 1, 4) for i in range(4)]
        if kind == 'pack': shape(m(E(7, 30, 6.4, 7.4)), 'a5683a', 3.1, 1.2, 1.2, lambda x, y: -1.2 if y == 29 + dy else 0); shape(m(E(7, 21, 5.4, 2.6)), 'c9b48a', 3.2); dot(5, 30 + dy, 'e8b040', 2, 2)
    else:
        if kind == 'staff': l([(7, 12 + dy), (7, 43)], '3a1c12', 3); l([(7, 13 + dy), (7, 42)], 'a5683a'); shape(m(E(7, 8, 4.4, 4.4)), '3aa6d8', 3.6); dot(5, 5 + dy, 'eafcff', 2, 2); shape(m(P((2, 12), (12, 12), (9, 15), (5, 15))), GOLD, 3.2); lamp(7, 8 + dy, 30, 'c')
        if kind == 'shield': shape(m(P((2, 27), (13, 27), (13, 35), (8, 41), (2, 35))), STEEL, 3.4, 1.2, .8); shape(m(P((4, 29), (11, 29), (11, 34), (8, 38), (4, 34))), '3a63ae', 3.2); dot(7, 29 + dy, 'f9d56c', 2, 9); dot(4, 32 + dy, 'f9d56c', 8, 2)
        if kind == 'sword': shape(m(P((5, 33), (8, 33), (7, 16), (5, 13), (4, 16))), STEEL, 3.8, 1.4, .3); shape(m(Q(2, 33, 9, 2)), GOLD, 3.2); dot(5, 35 + dy, '5c2c1e', 2, 3)
        if kind == 'daggers': [shape(m(P((x, 36), (x + 3, 36), (x + 2 - (x > 16) * 2, 44))), STEEL, 3.6) or dot(x - 1, 35 + dy, 'e8b040', 5, 1) for x in (7, 25)]
        if kind == 'spear': l([(6, 10 + dy), (6, 43)], '2a120e', 3); l([(6, 11 + dy), (6, 42)], '8c4a2a'); shape(m(P((3, 11), (6, 1), (10, 11), (6, 14))), 'e0604a', 3.6)
        if kind == 'purse': shape(m(E(8, 38, 3.6, 3.6)), 'd8a03a', 3.4); dot(7, 34 + dy, '7a4326', 3, 1); dot(7, 38 + dy, 'fff3b0', 2, 1)
        if kind == 'hammer': l([(7, 24 + dy), (7, 38 + dy)], '3a1c12', 3); l([(7, 25 + dy), (7, 37 + dy)], 'b0703a'); shape(m(Q(2, 21, 11, 5)), STEEL, 3.2)
        if kind == 'book': shape(m(Q(5, 31, 8, 7)), '8a3a78', 3.2); dot(7, 33 + dy, 'e8b040', 4, 2)
        if kind == 'basket': shape(m(P((3, 34), (13, 34), (12, 40), (4, 40))), 'b8803a', 3.2, 1.2, .8, lambda x, y: (x + y) % 2 * .9); [dot(4 + i * 3, 32 + dy, c_, 2, 2) for i, c_ in enumerate(('e2574c', 'f4bf4c', '6fae4a'))]
        if kind == 'flower': l([(8, 35 + dy), (8, 29 + dy)], '35703a'); shape(m(E(8, 27, 3, 3)), 'e8607c', 3.6)


# Working with a tool: where the hands are when it is drawn back over the shoulder, in front, down on the ground, and pulled in to the feet.
# At work: where the hands are (World/WorldArms.cs puts the tool there), how far the body sinks, whether it kneels, and the face.
#        stretched       held out        low             drawn in        pressed to the ground   above the ground
WORK = ((29, 20), (28, 28), (28, 37), (19, 39), (27, 40), (28, 34), (31, 25), (28, 30), (28, 35), (4, 13),
        (28, 33), (29, 32), (4, 15), (31, 29), (27, 40), (28, 14), (18, 28))
# a pet's chin, twice; from here on fighting: wound up behind the head, struck out, followed through, held up high in both hands, a bow drawn to the cheek
#                                                 stroking, there and back again   held out to eat   held up high
FAR = ((30, 19), (29, 27), (29, 36), None, (31, 40), (25, 38), None, None, (31, 34), (31, 13),
       (30, 21), (32, 18), (27, 27), (30, 31), (26, 38), (30, 17), (32, 27))
SINKS, KNEELS, GLAD = (-1, 0, 1, 1, 3, 3, 0, 1, 3, -1, 3, 3, 0, 1, 2, -1, 0), (4, 5, 8, 10, 11), (6, 7, 9, 10, 11)
BEHIND, FIRST = (9, 12), 10                                 # arms lifted in front of the hair; the poses from here on are in the third sheet (extras.py)
LUNGE = {12: (-4, 3), 13: (-5, 6), 14: (-5, 6), 16: (-3, 4)}
LATER = False


def arm(shoulder, hand, sleeve, skin, wide, high):
    (x, y), (u, v) = shoulder, hand; m = math.hypot(u - x, v - y); a, b = (y - v) / m, (u - x) / m; e = 2.2 / m; u_, v_ = u - (u - x) * e, v - (v - y) * e
    shape(P((x + a * wide, y + b * wide), (x - a * wide, y - b * wide), (u_ - a * wide * .85, v_ - b * wide * .85), (u_ + a * wide * .85, v_ + b * wide * .85)), sleeve, high, 1.1, .8); shape(E(u, v, 2.3, 2.3), skin, high + .1)


def figure(name, skin=0, hair='623436', style='short', eyes='3f8f5a', top='3d6b9c', legs='4a4c6a', boots='5c3422', kind='tunic', trim='e8b040', cape=None, scarf=None, hat=None, hatc='be5046',
           apron=None, beard=None, gloves=None, carry=None, back=None, shirt=None, lady=False, only=None):
    s = skin if isinstance(skin, list) else SKIN[skin]
    for pose in only or (() if LATER else (0, 1, 2)) + (() if not name.startswith('hero') else tuple(range(6 + FIRST, 6 + len(WORK))) if LATER else tuple(range(3, 6 + FIRST))):   # 3 struck, 4 at rest for the soul, 5 fallen, from 6 on at work
        f = pose if pose < 3 else 0; hurt, down = pose == 3, pose == 5; work = pose - 6 if pose > 5 else None; mood = {3: 'hurt', 4: 'calm', 5: 'calm'}.get(pose, 'glad' if work in GLAD else None); begin(W, H); dy = -int(f > 0) if work is None else SINKS[work]; kneel = work in KNEELS; near, far = LUNGE.get(work, (-2, 3)) if hurt or work is not None else ((0, 0), (2, -2), (-2, 2))[f]; sw = (0, 1, -1)[f]; m = lambda q: move(q, 0, dy); shade(MID, FOOT, 10, 2)
        if cape: shape(m(P((10, 28), (24, 28), (28 - sw, 40), (21, 42 - dy), (14, 41), (5 - sw * 2, 42), (8, 33))), cape, 2.5, 1.0, .6, lambda x, y: .9 * math.sin(x * 1.1 + y * .1))
        if back and not (work is not None and work >= 12 and back in ('greatsword', 'bow')): item(back, dy, True, sw)          # that one is in the hands
        back_hair(style, hair, dy, sw)
        long = kind in ('robe', 'dress'); jacket = kind == 'jacket'                    # a short coat over trousers that show
        for x, dx in ((19, far), (13, near)):                                     # legs and boots, the far one first
            if kneel:                                                             # the far knee up, the near one on the ground with the boot behind it
                if x > 15: shape(P((17, 37), (24, 36), (26, 39), (25, FOOT - 2), (21, FOOT - 2), (21, 41), (17, 41)), legs, 2.6, .9, .5); shape(P((21, FOOT - 3), (25, FOOT - 3), (28, FOOT - 1), (28, FOOT), (21, FOOT)), boots, 2.7, 1.0, .8)
                else: shape(P((4, FOOT - 4), (9, FOOT - 3), (11, FOOT), (4, FOOT)), boots, 3.1, 1.0, .8); shape(P((11, 38), (17, 38), (17, FOOT), (9, FOOT)), legs, 3.2, .9, .5)
                continue
            lift = int(dx < 0); y = FOOT - lift
            if not long: shape(Q(x + dx // 2, 35, 4, 6 - lift), legs, 2.6 if x > 15 else 3.2, .9, .5)
            b = 3 if jacket else 5; shape(P((x + dx - 1, y - b), (x + dx + 3, y - b), (x + dx + 5, y - 1), (x + dx + 5, y), (x + dx - 1, y)), boots, 2.7 if x > 15 else 3.3, 1.0, .8)
        sleeve = top if kind != 'armor' else STEEL
        if hurt: shape(P((21, 28), (24, 31), (31, 25), (29, 22)), sleeve, 2.6); shape(E(31, 22.5, 2.2, 2.2), gloves or s, 2.8)
        elif down: shape(P((21, 30), (25, 31), (30, 20), (27, 18)), sleeve, 2.6); shape(E(29.4, 17, 2.2, 2.4), gloves or s, 2.8)
        elif work is not None and FAR[work]: arm((22.5, 30 + dy), FAR[work], sleeve, gloves or s, 1.7, 2.6)
        else: shape(m(P((22, 29), (25, 30), (26 - sw, 36), (23 - sw, 36))), sleeve, 2.4); shape(m(E(24.5 - sw, 36.5, 2, 2)), gloves or s, 2.6)   # far arm
        fold = lambda x, y: .7 * math.sin(x * 1.45 + 1)
        if long:
            shape(m(P((12, 28), (22, 28), (24, 33), (27 + sw, 41), (7 + sw, 41), (11, 33))), top, 3.0, 1.2, .8, fold); lo = 39 + dy
            for x in range(8 + sw, 27 + sw): dot(x, lo + 1, tones(trim)[3 if x < 17 else 2])
            if kind == 'robe': dot(17, 30 + dy, tones(trim)[3], 2, 9); dot(17, 30 + dy, tones(trim)[4], 1, 9)
        elif jacket: shape(m(P((11, 34), (23, 34), (23, 39), (18, 40), (17, 38), (16, 40), (11, 39))), legs, 3.1, 1.2, .8); shape(m(P((12, 28), (22, 28), (23, 35), (11, 35))), top, 3.1, 1.2, .8, fold)
        else: shape(m(P((12, 28), (22, 28), (23, 37), (11, 37))), top if kind != 'armor' else STEEL, 3.1, 1.2, .8, fold if kind != 'armor' else None)
        if kind == 'coat':
            shape(m(P((11, 29), (15, 29), (14, 40), (8 + sw, 41), (10, 34))), top, 3.2, 1.1, .6, fold); shape(m(P((20, 29), (23, 29), (26 + sw, 41), (21, 40))), top, 2.5, 1.1, .6, fold); shape(m(P((14, 28), (20, 28), (20, 37), (14, 37))), shirt or 'ece4da', 3.6, 1.0, .8, None, False)
            for y in (30, 33, 36): dot(14, y + dy, tones(trim)[4]); dot(20, y + dy, tones(trim)[3])
        if jacket:
            shape(m(P((11, 29), (15, 29), (14, 36), (9 + sw, 36), (10, 32))), top, 3.2, 1.1, .6, fold); shape(m(P((20, 29), (23, 29), (25 + sw, 36), (21, 36))), top, 2.5, 1.1, .6, fold); shape(m(P((14, 28), (20, 28), (20, 34), (14, 34))), shirt or 'ece4da', 3.6, 1.0, .8, None, False)
            for y in (30, 33): dot(14, y + dy, tones(trim)[4]); dot(20, y + dy, tones(trim)[3])
        if kind == 'armor':
            dot(15, 31 + dy, STEEL[5], 3, 1); shape(m(P((12, 36), (22, 36), (24, 40), (10, 40))), top, 3.0, 1.1, .6, fold); shape(m(Q(16, 29, 3, 8)), GOLD, 3.4, 1.0, .3, None, False)
        if kind == 'vest': shape(m(P((15, 28), (20, 28), (19, 36), (16, 36))), shirt or 'ece4da', 3.7, 1.0, .8, None, False)
        if apron: shape(m(P((13, 30), (21, 30), (22, 39), (12, 39))), apron, 3.5, 1.0, .8, fold); dot(15, 34 + dy, tones(apron)[2], 4, 1)
        if not (apron or long): dot(11, 35 + dy, tones(boots)[1], 12, 2); dot(12, 35 + dy, tones(boots)[3], 9, 1); dot(16, 35 + dy, 'f9d56c', 2, 2)
        elif long: dot(12, 33 + dy, tones(trim)[2], 11, 1); dot(12, 32 + dy, tones(trim)[4], 8, 1)
        if carry and not down and (work is None or carry == 'purse'): item(carry, dy, False, sw)
        if hurt: shape(P((9, 28), (13, 31), (5, 35), (3, 32)), sleeve, 3.4, 1.1, .8); shape(E(3.4, 34, 2.4, 2.2), gloves or s, 3.4)
        elif down: shape(P((8, 30), (12, 32), (7, 22), (4, 23)), sleeve, 3.4, 1.1, .8); shape(E(5, 21, 2.4, 2.4), gloves or s, 3.4)
        elif work is not None: arm((11 if work in BEHIND else 13, 31 + dy), WORK[work], sleeve, gloves or s, 2.1, 3.5)
        else: shape(m(P((9, 29), (13, 29), (12 + sw, 36), (8 + sw, 36))), sleeve, 3.4, 1.1, .8); shape(m(E(10 + sw, 36.5, 2.4, 2.2)), gloves or s, 3.4)       # near arm
        if kind == 'armor': shape(m(E(10.5, 30, 3.8, 3)), STEEL, 3.8); shape(m(E(23.5, 30, 3, 2.6)), STEEL, 2.8); dot(9, 32 + dy, GOLD[3], 4, 1)
        if scarf: shape(m(P((11, 27), (23, 27), (24, 30), (18, 32), (10, 30))), scarf, 3.2, 1.2, .8); shape(m(P((11, 29), (7 - sw, 36), (10 - sw, 37), (14, 31))), scarf, 3.0)
        elif kind not in ('robe', 'armor'): dot(14, 28 + dy, 'f3ead8', 7, 1); dot(14, 29 + dy, 'c9b8a4', 2, 1); dot(19, 29 + dy, 'c9b8a4', 2, 1)
        if hat == 'hood': shape(m(E(14, 17, 11.6, 11)), hatc, 1.6)
        face(s, eyes, dy, hair if isinstance(hair, str) else '402020', beard, style == 'bald', mood, lady)
        if only: continue
        front_hair(style, hair, dy)
        if hat: headgear(hat, hatc, dy, trim)
        if work in BEHIND: arm((9, 30 + dy), WORK[work], sleeve, gloves or s, 2.1, 3.5)       # raised in front of the hair
        if pose < 3: keep(f'{name}-{f}', MID, FOOT + 1)
        elif hurt: reel(kit.im); keep(f'{name}_hurt', MID + 6, FOOT + 1)
        elif down: fall(kit.im); keep(f'{name}_down', 24, 33)
        elif work is not None: keep(f'{name}_work-{work}', MID, FOOT + 1)
        else: spirit(kit.im, name, FOOT + 1)


def reel(src):
    """Struck: the body bends back from the hips, with stars."""
    begin(W + 12, H); kit.im.paste(src.crop((0, 40, W, H)), (6, 40))
    for y in range(40): kit.im.paste(src.crop((0, y, W, y + 1)), (6 - round((40 - y) * .13), y))
    for x, y, col in ((37, 12, 'ffffff'), (41, 7, 'ffe45a'), (42, 15, 'ffffff')): dot(x - 1, y, col, 3, 1); dot(x, y - 1, col, 1, 3)


def fall(src):
    """Fallen flat on the face, head to the left, so the light still comes from the top left."""
    p = src.load(); begin(50, 36); shade(24, 32, 21, 2.4); q = kit.im.load()
    for y in range(src.height):
        for x in range(src.width):
            if p[x, y][3] > 200 and 0 <= x + 3 < 36: q[y + 1, x + 3] = p[x, y]


def heroes():
    """One look for each hero in the roster. The merchant is the player's own and is put together in merchant.py."""
    figure('hero_HR000', 0, 'b0582c', 'short', '3f9a5e', '2f5f8f', '6b4a34', '5c3422', 'jacket', 'e8b040', scarf='c8463c', carry='purse', back='pack', shirt='efe2c4')
    figure('hero_HR001', 1, 'b83a2c', 'spiky', 'c07a28', '9a3a30', '4a3a44', '3e2a24', 'armor', 'e8b040', cape='a8342e', gloves='7a4326', back='greatsword')
    figure('hero_HR002', 2, 'e0b04a', 'braid', '3f9a5e', '3f7a42', '6a4a30', '7a4a28', 'tunic', 'e8b040', cape='2f6038', hat='feather', hatc='3f7a42', gloves='7a4326', back='bow')
    figure('hero_HR003', 0, '8a5ad0', 'long', '8a4ad0', '4a3a9a', '3a2f5e', '3a2a50', 'robe', 'e8b040', hat='witch', hatc='4a3a9a', carry='staff')
    figure('hero_HR004', 2, 'f0d070', 'part', '3f7fc8', '3a63ae', '8a94a8', '6a7488', 'armor', 'e8b040', cape='ece8e0', gloves=STEEL, hat='circlet', carry='shield')
    figure('hero_HR005', 0, '3c4458', 'swept', 'd04a5a', '3a3446', '2c2836', '241e2a', 'tunic', 'b03a48', cape='2c2836', scarf='a83040', gloves='2c2836', carry='daggers')
    figure('hero_HR006', 3, '8a2430', 'pony', 'e8a030', '7a2430', '3a2a34', '3a2420', 'armor', 'e8b040', cape='7a2430', hat='horns', hatc='5a4650', gloves='5a2a28', carry='spear')


def townsfolk():
    """Twelve residents who walk the streets, then everyone with a name and a trade."""
    F = figure
    F('person0', 0, '7a3e30', 'short', '6a8a3a', '4f7d43', '6a4a34', kind='vest', hat='straw', hatc='c8463c', carry='basket')
    F('person1', 1, '3d334a', 'long', '7a5ac0', 'a85879', '4a3a50', kind='dress', trim='f3d9a0', carry='flower')
    F('person2', 2, 'c0602e', 'bob', '3f8f8a', '2f7f82', '5a4030', kind='tunic', hat='cap', hatc='be5046')
    F('person3', 3, '3a2a34', 'bun', '8a5a2a', 'c9702e', '5c3a30', kind='dress', apron='f3e6c4', carry='basket')
    F('person4', 0, 'a8683a', 'part', '3f6fb0', '5a4a92', '3f4a5a', kind='coat', trim='e8b040', carry='book')
    F('person5', 1, 'e08a3a', 'twin', '3f9a5e', 'd2576a', '6d4534', kind='dress', trim='fff0c8')
    F('person6', 2, '6a4a6a', 'curly', '9a5a2a', '3f6f9f', '4a3a34', kind='vest', scarf='e0a83a')
    F('person7', 3, '6d3a2a', 'half', '5a8a3a', 'd8a03a', '5a3a2a', kind='dress', hat='flower', trim='fff0c8')
    F('person8', 0, '4a5a62', 'swept', '4a7ac0', '8c4a42', '3f4450', kind='coat', trim='c9b48a', scarf='3f6f6a')
    F('person9', 1, 'b0503a', 'pony', '3f8f5a', '4a8a6a', '5a4030', kind='tunic', apron='e8d8b0', gloves='7a4326')
    F('person10', 2, 'e8b858', 'bob', '3f7fc8', '7a5aa8', '4a3a5a', kind='tunic', hat='beret', hatc='7a3a6a', trim='f2c04a')
    F('person11', 3, '2f2630', 'spiky', 'c07a28', 'b04a38', '3f3a4a', kind='vest', hat='band', hatc='f0b040')
    N = lambda n, *a, **k: figure('npc_' + n, *a, **k)
    N('tina', 0, 'b8582e', 'twin', '5a9a3a', '5f8f3f', '6d4534', kind='dress', hat='straw', hatc='5f8f3f', apron='f3e2b4', carry='basket')
    N('millie', 1, '7a4a34', 'bob', '9a6a2a', 'c0503e', '4a4c6a', kind='tunic', hat='band', hatc='f4bf4c', apron='c98d56', gloves='7a4326')
    N('vitra', 2, '4f86b8', 'long', '3fa0c8', '56607a', '3a3a4a', kind='tunic', apron='8d7a6a', gloves='5c3422', carry='hammer')
    N('roy', 3, '3a2c35', 'short', '8a5a2a', '3f6f9f', '6d4534', kind='tunic', hat='hard', beard='4a3530', gloves='c98d56', carry='hammer')
    N('niko', 0, '3d4f7a', 'part', '3f8fc8', 'e8e4da', '4a4c6a', kind='coat', shirt='8fb4dc', trim='4a7ab8', carry='book')
    N('puri', 0, 'ee7ab0', 'wavy', 'c0509a', 'f6c4da', '86487a', kind='dress', hat='flower', trim='ffffff', carry='flower')
    N('ayumi', 0, 'eeb0c4', 'bun', 'b05a7a', 'f3ece4', 'c96c86', kind='dress', apron='ffd6e2', trim='e07a9a')
    N('namisa', 1, 'd98a5a', 'bob', '8a5a2a', 'eab8a4', '794032', kind='tunic', hat='chef', apron='f6efe2')
    N('marisa', 2, '6a3f9e', 'long', 'a050d0', '6a4a92', '3a2f5e', kind='robe', hat='witch', hatc='4f3a82')
    N('marin', 1, 'e08a3a', 'twin', '3fa0c0', '3f9fc8', '6d4534', kind='tunic', hat='band', hatc='c8463c', apron='fbe8b4')
    N('astra', 3, 'd49038', 'curly', '7a9a3a', 'c08a2a', '6d4534', kind='tunic', apron='7a4326', gloves='5c3422')
    N('mawinie', 2, '2f7a68', 'bun', '3f9a8a', '2f7f80', '3f5057', kind='dress', hat='straw', hatc='2f7f80', trim='c8f0e0')
    N('rawin', 1, 'eebe4a', 'short', '5a8a3a', 'd8842e', '4f6a38', kind='vest', hat='straw', hatc='d8842e', carry='basket')
    N('set', 0, '3f8fb8', 'swept', '3f7fc8', '3f6f9f', '3f5057', kind='vest', hat='cap', hatc='2f5a88', scarf='e8e0cc')
    N('wedding', 0, 'c0607f', 'half', 'b04a7a', 'f6f0ea', 'ffffff', boots='e8d8dc', kind='dress', hat='flower', trim='f2b8c8', carry='flower')
    N('robin', 1, 'c4643f', 'pony', '4f8a4a', '4f7d43', '6b3a28', kind='tunic', hat='feather', hatc='7a4a28', apron='c98d56', trim='d88630')
    N('ape', 2, 'e8e4dc', 'bald', 'a87a2a', '8e2f38', '5a1f2a', kind='robe', hat='elder', hatc='7e2832', beard='f0ebe2', carry='purse')
    N('noland', 3, 'd8d2c8', 'short', '3f7fa8', '2f5a88', '4a4c6a', kind='coat', shirt='e8dcc0', hat='fish', hatc='b8923a', beard='ece6dc')
    N('mikchang', 1, '3a2c35', 'short', '6a5a3a', 'd0752f', '3f5057', kind='vest', hat='hard', gloves='c98d56', carry='hammer')
    N('zincrae', 0, 'b79bea', 'wavy', '7a5ae0', '7a5ac8', '3a2f5e', kind='robe', hat='hood', hatc='4a3a86', carry='staff')
    N('smith', 3, '433149', 'bald', 'c07a28', '8c4a42', '4a4353', kind='tunic', hat='band', hatc='c8463c', apron='5b3a2a', beard='433149', gloves='5c3422', carry='hammer')


def make_people():
    heroes(); townsfolk()


def make_later():
    """The heroes' poses that came after the first sheet was full."""
    global LATER
    LATER = True; heroes(); LATER = False
