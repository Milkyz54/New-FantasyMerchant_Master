"""The cats of Pawprint Harbor. Loaves with large heads: legs too short to be seen, round eyes, a mouth like a w, pink cheeks and one thin line of
dark blue ink round everything. One little body in soft clay, posed for whatever a cat does. Facing right, feet on the pivot.
    python3 paw_cats.py [out.png]     a sheet of everybody in every pose to look at
    python3 paw_cats.py pack          writes PawCats.png/.txt"""
import math, os, sys
from PIL import Image
import kit, clay
from kit import b, l, o, mix, poly
from clay import Clay

INK = '22233b'; CHEEK = 'f0949a'; TEAL = ['1d4a50', '2c6c70', '3f9490', '68b8ac', 'a4dccb', 'd8f6e6']; RED = ['5c1626', '8c2130', 'c03a40', 'e25c54', 'f59080', 'ffd0b8']; GOLD = ['7a4a12', 'a86f1c', 'dca032', 'f6c654', 'ffe698', 'fffbe0']


def ramp(base, warm='fff4d8', cool='3a3560'):
    """Six tones of one coat, cool in the shade and warm in the light."""
    return [mix(base, cool, .62), mix(base, cool, .40), mix(base, cool, .18), base, mix(base, warm, .36), mix(base, warm, .72)]


COAT = {k: ramp(v) for k, v in dict(grey='a4a8b4', ash='dfe2e6', black='3e3d4a', soot='5c5a68', orange='eda04e', cream='fbe3bd', milk='f7eddd', white='f8f4ec', beige='e0c8a0', oat='fff3dc', brown='8f8474', sand='cfc4b2', slate='6c6a78', night='474654', lilac='cdb4da', mist='efe4f4', patch='c2c0ba', rust='d98338').items()}
COAT['black'] = ['1c1b28', '282734', '34333f', '43424f', '5a5966', '7b7a86']; COAT['night'] = ['26253a', '32313f', '3e3d4a', '4a4956', '5e5d6a', '7d7c88']
PINK = ['a85a6a', 'c87884', 'e79a9e', 'f6b8b4', 'ffd6cc', 'ffeee4']


class Look:
    def __init__(s, coat, belly, eye='open', size=1.0, wide=1.0, patches=(), wears=(), feet=None): s.coat, s.belly, s.eye, s.size, s.wide, s.patches, s.wears, s.feet = COAT[coat], COAT[belly], eye, size, wide, patches, wears, COAT[feet or coat]


# patches: where on the head (h) or on the body (b), how large, and which coat, in the numbers of the model
CATS = {
    'tansy': Look('grey', 'ash', 'half', wears=('sprig',)),
    'smudge': Look('black', 'soot', 'sly', wears=('ink',)),
    'biscuit': Look('orange', 'cream', wide=1.24, wears=('bow',)),
    'purl': Look('milk', 'milk', patches=(('h', -4, -4, 5, 4, 'rust'), ('b', 7, -1, 4.4, 4, 'rust'), ('h', 6, -5, 3, 2.6, 'soot')), wears=('yarn',)),
    'kettle': Look('white', 'soot', feet='soot', wears=('hat',)),
    'kitten': Look('beige', 'oat', size=.70, wears=('collar',)),
    'oar': Look('brown', 'sand', 'wink', wears=('oar',)),
    'sal': Look('white', 'white', patches=(('h', -4, -4, 4.6, 3.6, 'patch'), ('b', 6, 0, 4, 3.4, 'patch')), wears=('collar',)),
    'pepper': Look('slate', 'slate', patches=(('h', -4, -4, 4.6, 3.6, 'night'), ('b', 6, 0, 4, 3.4, 'night')), wears=('collar',)),
    'thimble': Look('lilac', 'mist', 'shut'),
    'small': Look('grey', 'ash', size=.66),                                                  # Tansy as she was
}
# The cats without a name: eighteen coats
STRAYS = [('orange', 'cream', ()), ('white', 'white', ()), ('black', 'black', ()), ('grey', 'ash', ()), ('milk', 'milk', (('h', -4, -4, 5, 4, 'soot'), ('b', 5, -1, 5, 4, 'rust'))), ('brown', 'sand', ()),
          ('slate', 'ash', ()), ('beige', 'oat', ()), ('white', 'white', (('h', 0, -5, 7, 3.4, 'orange'), ('b', 4, -2, 6, 4, 'orange'))), ('black', 'white', ()), ('lilac', 'mist', ()), ('rust', 'milk', ()),
          ('sand', 'oat', (('h', 0, -6, 3, 3, 'brown'), ('b', 0, -4, 8, 2, 'brown'))), ('white', 'white', (('h', -5, -3, 4, 5, 'night'), ('b', 6, 0, 5, 5, 'night'))), ('orange', 'white', (('h', 0, -6, 2, 3, 'rust'), ('b', 3, -4, 7, 2, 'rust'))),
          ('grey', 'white', (('h', 0, -6, 2.4, 3, 'slate'), ('b', 3, -4, 7, 2, 'slate'))), ('cream', 'oat', (('h', 0, 2, 4, 3, 'brown'),)), ('soot', 'milk', ())]
for i, (a, e, p) in enumerate(STRAYS): CATS['s%d' % i] = Look(a, e, ('open', 'half', 'open', 'glad')[i % 4], size=(1, .92, .86)[i % 3], wide=(1, 1.1, .96, 1.16)[i % 4], patches=p)

W, H, MX, G = 46, 42, 21, 36


class Cat:
    """The model of one cat. All numbers are those of a grown one; k makes it larger or smaller."""
    def __init__(s, look, zoom=1.0):
        s.look = look; s.k = look.size * zoom; clay.SCALE = s.k; s.c = Clay(W, H); clay.SCALE = 1; s.q = s.k

    def patch(s, kind, cx, cy, base):
        mine = [(cx + dx, cy + dy, rx, ry, COAT[coat]) for where, dx, dy, rx, ry, coat in s.look.patches if where == kind]
        def paint(u, v):
            for x, y, rx, ry, coat in mine:
                if ((u - x) / rx) ** 2 + ((v - y) / ry) ** 2 < 1: return coat
            return base(u, v) if base else None
        return paint

    def body(s, cx, cy, rx, ry, z=0, belly=True, back=False):
        rx *= s.look.wide; white = (lambda u, v: s.look.belly if ((u - cx - 1) / (rx * .62)) ** 2 + ((v - cy - ry * .30) / (ry * .74)) ** 2 < 1 else None) if belly and not back else None
        g = s.c.lump(z=z, paint=s.patch('b', cx, cy, white)); g.ball(s.look.coat, cx, cy, rx, ry, rz=ry * .9); return g

    def tail(s, x, y, angle, long=9, curl=.0, z=-4):
        g = s.c.lump(z=z); a = math.radians(angle); px, py = x, y
        for i in range(int(long)): g.ball(s.look.coat, px, py, 2.1 - .05 * i, 2.1 - .05 * i); px += math.cos(a); py -= math.sin(a); a += curl
        g.ball(s.look.coat, px, py, 1.9)

    def feet(s, *at, z=8):
        for x, y in at: s.c.lump(z=z).ball(s.look.feet, x, y, 2.7, 1.8, rz=1.4)

    def head(s, cx, cy, eye=None, mouth='w', turn=1.4, back=False, z=12, tilt=0, ears=0, rx=9.6, ry=7.9):
        c = s.c; eye = eye or s.look.eye; c.pose(tilt, cx, cy)
        for e in (-1, 1):
            x = cx + e * 5.6; g = c.lump(z=z - 2, paint=None if back else (lambda x, e: lambda u, v: PINK if abs(u - x - e * .5) < 1.4 and v > cy - 8.9 + ears else None)(x, e))
            g.slab(s.look.coat, [(x - 3.3, cy - 3.6), (x - 2.7 + e * .7, cy - 7.8 + ears), (x + e * 1.5 - .5, cy - 10.6 + ears * 1.6), (x + e * 1.5 + .5, cy - 10.6 + ears * 1.6), (x + 2.7 + e * .7, cy - 7.8 + ears), (x + 3.3, cy - 3.6)], rise=1.6)
        c.lump(z=z, paint=s.patch('h', cx, cy, None)).ball(s.look.coat, cx, cy, rx, ry, rz=6.4)
        if back: c.pose(0, 0, 0); s.top = (cx, cy); return
        x, y = cx + turn, cy + .6; pale = s.look.coat in (COAT['black'], COAT['night'], COAT['slate'], COAT['soot']); line = 'f2d79c' if pale else INK
        for e in (-1, 1): s.eye(x + e * 3.9, y, eye if not (eye == 'wink' and e < 0) else 'open', line, e, pale)
        for e in (-1, 1): s.cheek(x + e * (5.9 if e < 0 else 5.2), y + 2.6, 'a8606e' if pale else CHEEK)
        s.mouth(x, y + 2.2, mouth, line)
        c.pose(0, 0, 0); s.top = (cx, cy)

    # Crisp dots, whole ones of the picture and not of the model.
    def px(s, x, y, col, w=1, h=1): s.c.after.append(lambda d, K, x=x, y=y: b(round(x * K), round(y * K), w, h, col))

    def eye(s, x, y, kind, line, e, pale):
        big = s.k > 1.6; u = 1 / s.k
        if big: return s.large_eye(x, y, kind, line, e, pale)
        if kind == 'open':
            s.px(x - u, y - 1.4, 'f4d06a' if pale else INK, 2, 2 if s.k < .8 else 3); s.px(x - u, y - 1.4, 'ffffff')
            if pale: s.px(x - u + u, y - 1.4 + u, INK, 1, 2)
        elif kind == 'wide': s.px(x - u, y - 2.4, 'f4d06a' if pale else INK, 3, 4); s.px(x - u, y - 2.4, 'ffffff', 1, 2)
        elif kind in ('half', 'sly'): s.px(x - u * 1.5, y - .8, line, 3, 1); s.px(x - u * (.5 if e < 0 else 1.5), y - .8 + u, line, 2, 1)
        elif kind in ('shut', 'wink'): s.px(x - u * 1.5, y - .8, line, 1, 1); s.px(x - u * .5, y - .8 + u, line, 1, 1); s.px(x + u * .5, y - .8, line, 1, 1)
        elif kind == 'glad': s.px(x - u * 1.5, y, line, 1, 1); s.px(x - u * .5, y - u, line, 1, 1); s.px(x + u * .5, y, line, 1, 1)
        elif kind == 'sad': s.px(x - u, y - .6, INK if not pale else line, 2, 2); s.px(x - u * 1.5 if e < 0 else x - u * .5, y - .6 - u * (1 if e < 0 else 2), line, 2, 1)

    def cheek(s, x, y, col):
        if s.k > 1.6: s.c.after.append(lambda d, K: o(x * K, y * K, K * 1.3, K * .8, col))
        else: s.px(x - .5 / s.k, y, col, 2, 1)

    def large_eye(s, x, y, kind, line, e, pale):
        def draw(d, K):
            X, Y = x * K, y * K; r = K * 1.45; w = max(2, round(K * .5))
            if kind in ('open', 'wide', 'sad'):
                q = r * (1.28 if kind == 'wide' else 1); iris = 'f4d06a' if pale else INK
                o(X, Y - K * .4, q, q * 1.14, iris)
                if pale: o(X, Y - K * .3, q * .62, q * .86, INK)
                o(X - q * .36, Y - K * .4 - q * .42, q * .36, q * .36, 'ffffff'); o(X + q * .34, Y - K * .4 + q * .5, q * .18, q * .18, 'cfd4ea')
                if kind == 'sad': l([(X - q * 1.3, Y - q * (1.7 if e < 0 else 2.3)), (X + q * 1.2, Y - q * (2.3 if e < 0 else 1.7))], line, w)
            elif kind in ('half', 'sly'):
                d.pieslice((X - r * 1.1, Y - r * 1.3, X + r * 1.1, Y + r * .9), 0, 180, fill='#' + ('f4d06a' if pale else INK)); l([(X - r * 1.5, Y - r * .2), (X + r * 1.5, Y - r * .2)], line, w)
                if pale: o(X, Y + r * .25, r * .4, r * .36, INK)
                if kind == 'sly': l([(X - r * 1.4, Y - r * (.2 if e > 0 else 1.0) - r * .6), (X + r * 1.4, Y - r * (1.0 if e > 0 else .2) - r * .6)], line, w)
            else:
                up = kind == 'glad'; a = (190, 350) if up else (10, 170); d.arc((X - r * 1.4, Y - r * (.8 if up else 1.6), X + r * 1.4, Y + r * (1.6 if up else .8)), *a, fill='#' + line, width=w)
        s.c.after.append(draw)

    def mouth(s, x, y, kind, line):
        u = 1 / s.k
        if s.k > 1.6:
            def draw(d, K):
                X, Y = x * K, y * K; r = K * 1.05; w = max(2, round(K * .42)); poly([(X - K * .62, Y - K * .55), (X + K * .62, Y - K * .55), (X, Y + K * .12)], 'd8737e')
                if kind == 'o': o(X, Y + K * 1.4, K * .9, K * 1.05, '7a2238'); o(X, Y + K * 1.9, K * .55, K * .45, 'f08a90'); return
                if kind == 'sad': d.arc((X - r, Y + r * .8, X + r, Y + r * 2.4), 200, 340, fill='#' + line, width=w); return
                for e in (-1, 1): d.arc((X + e * r - r, Y - r * .7, X + e * r + r, Y + r * 1.1), 5, 175, fill='#' + line, width=w)
                if kind == 'open': d.chord((X - r * .8, Y + r * .1, X + r * .8, Y + r * 2.1), 0, 180, fill='#9a2f44')
            s.c.after.append(draw); return
        if kind == 'o': s.px(x - u * .5, y, '7a2238', 2, 2)
        elif kind == 'sad': s.px(x - u, y + u, line, 1, 1); s.px(x, y, line, 1, 1); s.px(x + u, y + u, line, 1, 1)
        else:
            s.px(x - u * 2, y, line, 1, 1); s.px(x - u, y + u, line, 1, 1); s.px(x, y, line, 1, 1); s.px(x + u, y + u, line, 1, 1); s.px(x + u * 2, y, line, 1, 1)
            if kind == 'open': s.px(x, y + u, '9a2f44', 1, 2)

    def wear(s, cx, cy, hx, hy, front=True, tilt=0, props=True):
        """What each of them has on; cx, cy the middle of the body, hx, hy that of the head."""
        c = s.c
        for one in s.look.wears:
            if one == 'collar' and front:
                g = c.lump(z=13.4); g.limb(RED, *[(hx + 1 + math.cos(math.radians(a)) * 6.6, hy + 2.6 + math.sin(math.radians(a)) * 4.9, 1.1) for a in range(20, 161, 20)]); c.lump(z=20).ball(GOLD, hx + 1.6, hy + 8.6, 1.9)
            if one == 'bow' and front:
                g = c.lump(z=20); g.slab(TEAL, [(hx + 1, hy + 8), (hx - 4.4, hy + 5.2), (hx - 4.4, hy + 10.6)]); g.slab(TEAL, [(hx + 1, hy + 8), (hx + 6.4, hy + 5.2), (hx + 6.4, hy + 10.6)]); c.lump(z=22).ball(TEAL, hx + 1, hy + 8, 1.5)
            if one == 'sprig':
                g = c.lump(z=20); g.limb(LEAF, (hx - .6, hy - 6.4, .8), (hx + .2, hy - 9.6, .8), (hx + 2.6, hy - 11.6, .8)); [c.lump(z=22).ball(GOLD, hx + a, hy + e, 1.5) for a, e in ((3.4, -12.4), (1.2, -13.2), (4.6, -10.6))]
            if one == 'hat':
                g = c.lump(z=22); g.slab(CLOTH, [(hx - 4.4, hy - 6), (hx + 4.6, hy - 6), (hx + 4.4, hy - 8.6), (hx - 4.2, hy - 8.6)], rise=1.4); [g.ball(CLOTH, hx + a, hy - 10.4 + abs(a) * .12, 3.1, 2.8) for a in (-3, .2, 3.4)]
            if one == 'ink' and front:
                for a, e, q in ((3.4, -1, 1.8), (-3.6, 4.6, 1.3)): c.lump(z=16).ball(INKY, cx + a, cy + e, q, rz=.5)
            if one == 'yarn' and front and props: y_ = c.lump(z=24); y_.ball(RED, cx + 11.4, G - 2.8, 3.6); c.after.append(lambda d, K, x=cx + 11.4: [d.arc((round((x - 3) * K), round((G - 6 + j * 1.7) * K), round((x + 3) * K), round((G - 1.6 + j * 1.7) * K)), 200, 330, fill='#ffb8a8', width=max(1, round(K * .4))) for j in (0, 1)])
            if one == 'oar' and front and props:
                g = c.lump(z=26); g.limb(OAK, (cx - 12.6, cy - 12, 1.1), (cx - 7.4, G - 5, 1.1)); g.slab(OAK, [(cx - 9.4, G - 6), (cx - 5.6, G - 6.6), (cx - 4.2, G), (cx - 7.6, G)], rise=1.4)

    def done(s):
        s.c.fire(); kit.outline(INK); return kit.im


LEAF = ['1f4a34', '2f6a3e', '4c8c44', '74b04e', 'a8d468', 'e0f4a0']; CLOTH = ['9a8f94', 'c4b8b0', 'e4dac8', 'f8f0dc', 'fffaee', 'ffffff']; INKY = ['1d2350', '28306e', '35439a', '4a5cc0', '7486dc', 'a8b4f0']; OAK = ['4a2c22', '6a4230', '8f6244', 'b08660', 'd0ac84', 'ecd2ac']


def stand(look, f=0, walking=False, zoom=1.0, eye=None, mouth='w', props=True):
    """f: 0 to 3; walking rocks the loaf from side to side."""
    p = f / 4 * math.tau; s = Cat(look, zoom); bob = -abs(math.sin(p)) * 1.2 if walking else (.5 if f == 3 else 0); cx = MX; cy = 28 + bob * .5; step = math.sin(p) * 2.6 if walking else 0; lift = [max(0, math.cos(p)) * 1.6 * walking, max(0, -math.cos(p)) * 1.6 * walking]
    s.tail(cx - 8 * look.wide, cy + 2, 118 + (14 * math.sin(p) if walking else 6 * (f == 3)), 9, -.11); s.body(cx, cy, 10, 7.4); s.feet((cx - 3.6 + step, G - 1.6 - lift[0]), (cx + 4.6 - step, G - 1.6 - lift[1])); hx, hy = cx + 1.4, cy - 9.4 + bob * .6
    s.head(hx, hy, eye, mouth); s.wear(cx, cy, hx, hy, props=props and not (walking and 'yarn' in look.wears)); return s.done()


def side(look, f=0):
    """Walking to the right, seen a little from the side: the head goes first."""
    p = f / 4 * math.tau; s = Cat(look); bob = -abs(math.sin(p)) * 1.0; cx, cy = MX - 1.6, 28.6 + bob * .5; q = math.sin(p) * 3
    s.tail(cx - 9 * look.wide, cy, 128 + 14 * math.sin(p), 9, -.13); s.body(cx, cy, 11, 6.6, belly=False); s.feet((cx - 6 + q, G - 1.6 - max(0, math.cos(p)) * 1.5), (cx + 7 - q, G - 1.6 - max(0, -math.cos(p)) * 1.5)); s.feet((cx - 3 - q, G - 2.2), (cx + 4 + q, G - 2.2), z=-6)
    hx, hy = cx + 7.4, cy - 7.4 + bob * .6; s.head(hx, hy, turn=2.6); s.wear(cx, cy, hx, hy, props=False); return s.done()


def back(look, f=0):
    p = f / 4 * math.tau; s = Cat(look); bob = -abs(math.sin(p)) * 1.2; cx, cy = MX, 28 + bob * .5; hx, hy = cx, cy - 9.2 + bob * .6
    s.head(hx, hy, back=True, z=-6); s.body(cx, cy, 10, 7.4, back=True); s.feet((cx - 4.4, G - 1.4 - max(0, math.sin(p)) * 1.6), (cx + 4.4, G - 1.4 - max(0, -math.sin(p)) * 1.6), z=2); s.tail(cx, cy + 1, 90 + 26 * math.sin(p), 10, .06 * math.sin(p), z=16); s.wear(cx, cy, hx, hy, front=False); return s.done()


def sit(look, f=0, eye=None, mouth='w', zoom=1.0, tilt=0):
    """A lump with ears."""
    s = Cat(look, zoom); cx, cy = MX, 27.6 + (.5 if f % 2 else 0); s.tail(cx - 7 * look.wide, G - 3, 20 if f % 2 else 40, 8, .16, z=-3); g = s.body(cx, cy, 9, 8.2); g.ball(look.coat, cx, cy + 3.4, 10 * look.wide, 5.2); s.feet((cx - 3, G - 1.5), (cx + 4, G - 1.5))
    hx, hy = cx + 1, cy - 9.6; s.head(hx, hy, eye, mouth, tilt=tilt); s.wear(cx, cy, hx, hy); return s.done()


def groom(look, f=0):
    """One paw goes over one ear, again and again."""
    s = Cat(look); cx, cy = MX, 27.8; s.tail(cx - 7 * look.wide, G - 3, 24, 8, .16, z=-3); g = s.body(cx, cy, 9, 8.2); g.ball(look.coat, cx, cy + 3.4, 10 * look.wide, 5.2); s.feet((cx - 3, G - 1.5)); q = (0, 2.4, 5, 2.4)[f % 4]
    s.head(cx + .4, cy - 9 + (f % 2) * .4, 'shut', turn=2); a = s.c.lump(z=24); a.limb(look.coat, (cx + 6.4, cy - 1, 2.6), (cx + 8.6, cy - 6 - q * .4, 2.3), (cx + 6.4, cy - 8 - q, 2.4)); return s.done()


def sleep(look, f=0, zoom=1.0):
    """Melted. The head lies on the paws, the tail round everything."""
    s = Cat(look, zoom); br = .7 * (f % 2); cx, cy = MX, G - 6.4; s.body(cx - 1.4, cy - br * .5, 11.4, 6.4 + br * .5, belly=False); s.head(cx + 5.6, G - 6.4, 'shut', z=9, tilt=7, ears=1.6, turn=1.6, rx=8.8, ry=6.6)
    t = s.c.lump(z=22); t.limb(look.coat, (cx - 11.4 * look.wide, G - 5, 2.2), (cx - 7, G - 2.2, 2.4), (cx - 1, G - 1.8, 2.4), (cx + 3.4, G - 2.2, 1.9)); s.wear(cx - 1.4, cy, cx + 5.6, G - 6.4, front=False); return s.done()


def startled(look, f=0, zoom=1.0):
    """A ball of fur with eyes."""
    s = Cat(look, zoom); cx, cy = MX, 26 - f % 2; s.tail(cx - 8 * look.wide, cy + 2, 96, 11, 0); g = s.body(cx, cy, 11, 9.4)
    for i in range(12): a = i * math.tau / 12; g.tuft(look.coat, cx + math.cos(a) * 9.6 * look.wide, cy + math.sin(a) * 8, 3.2, math.degrees(a), 1.5)
    s.feet((cx - 5, G - 1.5), (cx + 5, G - 1.5)); hx, hy = cx + 1, cy - 9; s.head(hx, hy, 'wide', 'o'); s.wear(cx, cy, hx, hy, props=False); return s.done()


def peek(look):
    """Only the head and two paws, for windows and lids."""
    s = Cat(look); s.head(MX, 24); s.feet((MX - 5, 31), (MX + 6, 31), z=20); return s.done()


def portrait(look, mood='', zoom=3.4):
    """The upper half, large, for the talks. '' as usual, glad, sad, calm, scared, asleep."""
    eye, mouth = {'': (None, 'w'), 'glad': ('glad', 'open'), 'sad': ('sad', 'sad'), 'calm': ('half' if look.eye != 'shut' else 'shut', 'w'), 'scared': ('wide', 'o'), 'asleep': ('shut', 'w')}[mood]
    if look.eye == 'shut' and mood in ('', 'glad', 'sad'): eye = 'shut'
    if look.eye == 'wink' and mood in ('glad', 'calm'): eye = 'wink'
    zoom = zoom / look.size * (.82 if look.size < .8 else 1); im = startled(look, 0, zoom) if mood == 'scared' else stand(look, 0, False, zoom, eye, mouth, props=True); return im


def everybody():
    """name -> picture, pivot x, pivot y"""
    out = {}
    def add(name, im, look): out[name] = (im, round(MX * look.size), round(G * look.size) + 1, False)
    for who, look in CATS.items():
        n = 'pc_' + who; stray = who[0] == 's' and who[1:].isdigit()
        for i, im in enumerate((stand(look, 0), stand(look, 1, True), stand(look, 3, True), stand(look, 3))): add(f'{n}-{i}', im, look)
        for i in range(4): add(f'{n}_side-{i}', side(look, i), look); add(f'{n}_back-{i}', back(look, i), look)
        for i in range(2): add(f'{n}_sit-{i}', sit(look, i), look); add(f'{n}_sleep-{i}', sleep(look, i), look)
        for i in range(4 if stray else 0): add(f'{n}_groom-{i}', groom(look, i), look)
        if not stray: add(n + '_scared', startled(look), look); add(n + '_glad', sit(look, 0, 'glad', 'open'), look); add(n + '_sad', sit(look, 0, 'sad' if look.eye != 'shut' else 'shut', 'sad'), look)
        add(n + '_peek', peek(look), look)
    return out


def sheet(path, zoom=4):
    names = list(CATS)[:14]; rows = []
    for who in names:
        k = CATS[who]; rows.append([stand(k), stand(k, 1, True), stand(k, 3, True), side(k, 1), side(k, 3), back(k, 1), sit(k), groom(k, 2), sleep(k), startled(k), peek(k)])
    w, h = 50, 44; out = Image.new('RGBA', (w * 11, h * len(rows)), '#4a5c84')
    for j, row in enumerate(rows):
        for i, im in enumerate(row): out.alpha_composite(im.convert('RGBA'), (i * w + 2, j * h + h - im.height))
    out.resize((out.width * zoom, out.height * zoom), Image.NEAREST).convert('RGB').save(path)


if __name__ == '__main__':
    if sys.argv[1:] == ['pack']:
        import longblue
        kit.lamps.clear(); longblue.pack(longblue.crop(everybody()), 'PawCats', 1024)
    else: sheet(sys.argv[1] if len(sys.argv) > 1 else 'paw_cats.png')
