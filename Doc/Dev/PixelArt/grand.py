"""The people of Plumhollow drawn twice as fine, for scenes in which they stand near. Every shape is painted again on the finer grid, nothing is
enlarged; only the eyes are drawn by hand for this size.
    python3 grand.py [out.png]    a look at everybody"""
import inspect, math, sys
from PIL import Image, ImageDraw
import folk, hollow_folk as h, kit
from kit import mix

K = 2
_E, _P, _Q, _move, _part, _begin = folk.E, folk.P, folk.Q, folk.move, folk.part, kit.begin
R = lambda v: math.floor(v * K + .5)
B = lambda x, y, w, e, c: kit.b(R(x), R(y), max(1, R(x + w) - R(x)), max(1, R(y + e) - R(y)), c)


def _fine():
    E = lambda x, y, rx, ry: _E(x * K + .5, y * K + .5, rx * K + .4, ry * K + .4)
    P = lambda *p: _P(*[(x * K + .5, y * K + .5) for x, y in p])
    Q = lambda x, y, w, e: _Q(R(x), R(y), R(x + w) - R(x), R(y + e) - R(y))
    move = lambda s, dx, dy: _move(s, R(dx), R(dy))
    part = lambda pix, ramp, base=3.0, du=1.2, dv=1.1, more=None, rim=True, line=True: _part(pix, ramp, base, du, dv, (lambda x, y: more(x / K, y / K)) if more else None, rim, line)
    dot = lambda x, y, c, w=1, e=1: B(x, y, w, e, c)
    for m in (folk, h): m.E, m.P, m.Q, m.move = E, P, Q, move
    folk.part, folk.dot = part, dot
    h.D = lambda x, y, c, w=1, e=1: B(x + h.OX, y + h.OY, w, e, c)
    h.L = lambda pts, c, w=1: kit.l([((x + h.OX) * K, (y + h.OY) * K) for x, y in pts], c, max(1, round(w * K * .9)))

    def front_hair(style, hair, dy):
        look = 'bob' if style in ('twin', 'bun', 'pony') else 'long' if style in ('half', 'wavy', 'braid') else style; cut = folk.FRINGE.get(look, folk.FRINGE['short']); m = lambda q: move(q, 0, dy); glow = folk.strand(15, 7, 9, 7.5)
        if style == 'bald': return folk.shape(m(E(7, 22, 2.6, 3.2)), hair, 2.6)
        def low(x): t = max(0, min(14.99, x - 11)); i = int(t); a = cut[i] + (cut[i + 1] - cut[i]) * (t - i); return a + 1.1 * abs(math.sin(x * 1.15 + 1)) - .4
        cap = E(15, 17.5, 10.8, 10.2); side = 27 if look in ('bob', 'long', 'swept', 'part') else 23; front = {(X, Y) for X, Y in cap if (X / K < 11 and Y / K < side) or (X / K >= 11 and Y / K <= low(X / K) + 1)}
        if look == 'bob': front |= P((4, 17), (10, 17), (10, 26), (8, 29), (4, 27)) | P((24, 17), (26, 18), (26, 26), (25, 27))
        if look == 'long': front |= P((4, 17), (11, 17), (10, 28), (8, 34), (5, 32), (4, 26)) | P((24, 17), (26, 18), (27, 28), (25, 31))
        if look in ('swept', 'part'): front |= P((4, 17), (10, 17), (10, 26), (7, 27))
        if look == 'spiky': front |= P((4, 18), (0, 13), (6, 13), (3, 6), (10, 9), (11, 2), (16, 7), (21, 2), (21, 8), (27, 7), (25, 13), (28, 15), (25, 19))
        if look == 'short': front |= P((12, 9), (16, 4), (18, 8))
        if look == 'curly':
            for x, y in ((5, 13), (7, 9), (11, 7), (16, 6), (21, 8), (24, 12), (4, 18), (5, 23), (25, 17)): front |= E(x, y, 3.4, 3.2)
            glow = lambda x, y: 1.1 * math.sin(x * 1.25) * math.cos(y * 1.35) + (.5 if y < 12 else 0)
        folk.shape(m(front), hair, 3.2, 1.0, .9, lambda x, y: glow(x, y) + .45 * math.sin(math.atan2(y - 7, x - 15) * 27))
    folk.front_hair = front_hair
    old = folk._old_face if hasattr(folk, '_old_face') else folk.face; folk._old_face = old

    def face(skin, eyes, dy, brow, beard=None, bare=False, mood=None, lady=False, build=None):
        old(skin, eyes, dy, brow, beard, bare, 'blank', lady, 'blank'); s = skin if isinstance(skin, list) else folk.SKIN[skin]; lash = mix(brow, '1c0c14', .7); t = folk.tones(eyes); y = 42 + dy * K; d = lambda x, e, c, w=1, n=1: kit.b(x, y + e, w, n, c)
        kit.b(24, y - 2, 26, 16, s[3]); folk.shape(move(E(18, 22.5, 8.6, 7.4), 0, dy), s, 3.7, .7, .9)
        for x, w, near in ((27, 8, 1), (41, 7, 0)):
            if mood in ('calm', 'sad'): [d(x + i, 5 + (0 if 0 < i < w - 1 else -1), lash) for i in range(w)]; d(x - near, 3, lash); d(x + w - near, 3, lash)
            elif mood == 'glad': [d(x + i, 4 - round(2.4 * math.sin(i / (w - 1) * math.pi)), lash, 1, 2) for i in range(w)]
            else:
                for j in range(1, 9): e = (1 if j in (1, 8) else 0); d(x + e, j, 'f8f4f0', w - 2 * e)
                a = x + 2 - (not near); n = 5 if near else 4
                for j in range(1, 9): e = 1 if j == 8 else 0; d(a + e, j, t[0] if j < 3 else t[1] if j < 5 else t[3] if j < 7 else t[4], n - 2 * e)
                d(a + 1, 3, '120a1a', n - 2, 3); d(a, 2, 'ffffff', 2, 2); d(a + n - 1, 6, 'ffffff')
                d(x, 0, lash, w, 1); d(x + 1, -1, lash, w - 2, 1); d(x - near, 1, lash, 1, 2); d(x + w - 1 + (not near), 1, lash, 1, 2)
                if lady: d(x - 2 if near else x + w, -1, lash, 2, 1); d(x - 3 if near else x + w + 1, -2, lash); d(x - 1 if near else x + w, 0, lash)
            b = -5 if mood != 'sad' else -4; [d(x + i, b - (1 if 1 < i < w - 2 else 0) + (mood == 'sad' and (i < 3 if near else i > 3)), mix(brow, '1c0c14', .35)) for i in range(w)]
        d(38, 9, s[2], 2, 1); d(39, 8, s[2])
        if mood == 'glad': d(36, 12, '7a2430', 6, 1); d(37, 13, 'b03a48', 4, 1); d(38, 14, 'f08a8a', 2, 1)
        elif mood == 'sad': d(37, 13, mix(s[1], '9a3a30', .5), 4, 1); d(36, 14, mix(s[1], '9a3a30', .3)); d(41, 14, mix(s[1], '9a3a30', .3))
        else: d(37, 12, mix(s[1], 'c8405a' if lady else '9a3a30', .5), 5, 1); d(38, 13, mix(s[2], 'd8506a' if lady else 'a84a40', .4), 3, 1)
        [d(24 + (i % 2), 10 + i, mix(s[3], 'f08070', .45 - i * .08), 5, 1) for i in range(3)]; [d(46, 10 + i, mix(s[3], 'f08070', .4 - i * .08), 4, 1) for i in range(3)]
    folk.face = face; kit.begin = lambda w, e: _begin(w * K, e * K)


def _coarse():
    for m in (folk, h): m.E, m.P, m.Q, m.move = _E, _P, _Q, _move


_src = inspect.getsource(h.burrow).replace('(OX, OY + dy))', '(OX * 2, (OY + dy) * 2))').replace("folk.face(skin, eyes, 0, hair if isinstance(hair, str) else '402020', None, base == 'bald', None, lady, None)", "folk.face(skin, eyes, 0, hair if isinstance(hair, str) else '402020', None, base == 'bald', MOOD, lady, None)")
_src = '\n'.join(l for l in _src.split('\n') if not l.strip().startswith('if sign:'))
h.MOOD = None; exec(compile(_src.replace('def burrow(', 'def grand_burrow('), 'grand_burrow', 'exec'), h.__dict__)

CAST = dict(
    corin=dict(skin=2, hair='1e1a2c', style='', base='swept', eyes='4a6a9a', robe='28304e', cut='robe', trim='b8c4dc', sash='7a2c3c', inner='f0ece2', hat='futou', hatc='161a2c', item='papers'),
    valerian=dict(skin=['4a3a5a', '8a7a9a', 'c8b8cc', 'ece0ec', 'faf4fa', 'ffffff'], hair='d8d4e4', style='', base='long', eyes='c0283c', robe='3a1426', cut='gown', trim='d8a850', sash='d8a850', shawl='7a1a30', item='cup'),
    elder=dict(skin=1, hair='d8cfc0', style='', base='short', eyes='4a7a5a', robe='4a7a5a', cut='robe', trim='e8c878', sash='8a5a2c', inner='f6ecd4', hat='dou', beard='e8e2d8', long_beard=True, item=None),
    isolde=dict(skin=0, hair='a08ae0', style='', base='wavy', eyes='7a4ac8', robe='3a2a6a', cut='dress', trim='f0c878', sash='6ac07a', inner='5a48a0', shawl='241c4a', lady=True, item=None),
    merchant=dict(skin=1, hair='94421e', style='', base='short', eyes='3a8a4a', robe='2a4a78', cut='jacket', trim='f8dc9c', sash='f0b43c', legs='5a4030', shoes='3a2018', shawl='a83034', behind=lambda dy, sw: pack(dy), item=None),
    ape=dict(skin=1, hair='e8dcc4', style='', base='short', eyes='8a6a3a', robe='7a2430', cut='robe', trim='e8b040', sash='e8b040', inner='f6ecd4', hat='melon', hatc='6a1c28', beard='f0e6d0', long_beard=True, item='book'),
    niko=dict(skin=1, hair='2a3452', style='', base='swept', eyes='3a80c0', robe='ece8e0', cut='gown', trim='7ab0c8', sash='c8a040', legs='4a4a60', item='book'),
    puri=dict(skin=0, hair='e86aa0', style='', base='wavy', eyes='c04a80', robe='f4dce4', cut='dress', trim='f0c050', sash='f08cab', inner='fff0f4', hat='plum', lady=True, item='silk'),
    marisa=dict(skin=0, hair='6a2f8a', style='', base='long', eyes='9a4ac0', robe='4a2c74', cut='dress', trim='f0b43c', sash='f0b43c', inner='5e3c8c', shawl='2c1c4c', lady=True, item='lantern'),
    marin=dict(skin=1, hair='ec8a34', style='', base='pony', eyes='3a90b0', robe='e8d890', cut='jacket', trim='3a90a8', sash='3a90a8', hat='band', hatc='b83a30', legs='3a6a80', lady=True, item='fan'),
    namisa=dict(skin=1, hair='c4683a', style='', base='bob', eyes='7a4a28', robe='f0c8a8', cut='jacket', trim='f8f0dc', apron='fffaf0', legs='6a4030', lady=True, item='steamer'),
    ayumi=dict(skin=0, hair='f2a0b4', style='', base='bun', eyes='c05a78', robe='f8d8dc', cut='dress', trim='d8486c', sash='e87a94', inner='fff4f4', lady=True, item='teapot'),
    astra=dict(skin=3, hair='d8923a', style='', base='curly', eyes='5a8a3a', robe='7a4a26', cut='gown', trim='d8a840', sash='c89030', legs='4a3020', item='scroll'),
    rawin=dict(skin=1, hair='e8b83c', style='', base='short', eyes='4a8a3a', robe='d07c30', cut='jacket', trim='fff0c8', legs='5a4030', item='basket'),
    set=dict(skin=1, hair='2f8a9c', style='', base='bob', eyes='3a78b8', robe='2c4c74', cut='jacket', trim='f0e8d8', legs='4a3c34', item='rod'),
    mawinie=dict(skin=1, hair='1f7a68', style='', base='long', eyes='2a8a78', robe='2a7a62', cut='dress', trim='d8e8b0', sash='e8d890', inner='3a9a7c', lady=True, item='gourd'))
WEAR = dict(isolde=lambda im: hat(im), marisa=lambda im: hat(im, '4a2c74', 'f0a030'), namisa=lambda im: toque(im), set=lambda im: cap(im, '24487a'), rawin=lambda im: straw(im, 'd07028'), mawinie=lambda im: straw(im, '2a8a78'))


def pack(dy):
    """What the traveller carries: a bag of leather with a bedroll on it."""
    S, m = h.S, (lambda q: h.move(q, 0, dy)); S(m(h.E(1.5, 34, 6.4, 7.6)), '8a5628', 3.1, 1.2, .9); S(m(h.E(1, 27, 5.6, 2.8)), 'd8b078', 3.4, 1.2, .5); h.D(-3, 34 + dy, '5a3418', 6, 1); h.D(-1, 33 + dy, 'e8b040', 2, 3)


def person(name, mood=None, **more):
    """One of the cast at the finer size: picture, middle, foot."""
    look = {**(CAST.get(name) or h.ALL[name]), **more}; look['shadow'] = False; look['frames'] = (0,); glasses = look.get('hat') == 'spectacles'; look.update(hat=None) if glasses else None; h.MOOD = mood; _fine()
    try: kit.parts.clear(); h.grand_burrow(name, **look); im = kit.parts[f'hf_{name}-0'][0].copy()
    finally: _coarse(); kit.begin = _begin; folk.part, folk.dot = _part, (lambda x, y, col, w=1, e=1: kit.b(x, y, w, e, col))
    if name in WEAR: WEAR[name](im)
    if glasses: spectacles(im)
    return im, (h.MID + h.OX) * K, (h.FOOT + h.OY + 1) * K


def spectacles(im):
    """Two rounds of gold wire."""
    P, E, b, oy = _on(im); ox = h.OX * K; [kit.d.ellipse((x + ox - 7, 46 + oy - 7, x + ox + 7, 46 + oy + 7), outline='#c8902c') for x in (31, 47)]; b(38, 45, 2, 1, 'c8902c'); [b(x - 4, 41, 2, 1, 'fff0b0') for x in (31, 47)]


def _on(im):
    kit.im = im; kit.d = ImageDraw.Draw(im); ox, oy = h.OX * K, h.OY * K; return (lambda *p: _P(*[(x + ox, y + oy) for x, y in p])), (lambda x, y, a, e: _E(x + ox, y + oy, a, e)), (lambda x, y, w, e, c: kit.b(x + ox, y + oy, w, e, c)), oy


def toque(im):
    """A baker's cap, risen like her bread."""
    P, E, b, oy = _on(im); _part(E(13, 6, 12, 10) | E(30, 0, 18, 13) | E(46, 7, 12, 10) | P((10, 8), (50, 8), (47, 20), (13, 20)), 'fff6e4', 3.7, 1.4, 1.0, lambda x, y: .7 * math.sin(x * .34 + 1), True, False); _part(P((12, 17), (48, 17), (49, 26), (11, 26)), 'f4e4c8', 3.6, 1.4, .3, None, True, False); [b(14 + i * 7, 21, 3, 1, 'd8c0a0') for i in range(5)]


def cap(im, col):
    """The cap of somebody who is out on the water early."""
    P, E, b, oy = _on(im); _part({q for q in E(29, 17, 24, 17) if q[1] <= 21 + oy}, col, 3.1, 1.4, 1.1, None, True, False); _part(P((8, 18), (52, 18), (53, 25), (8, 25)), 'f0e8d8', 3.3, 1.4, .3, None, True, False); _part(P((36, 22), (60, 23), (64, 27), (58, 30), (36, 28)), col, 2.8, 1.0, .5, None, True, False); b(37, 12, 6, 6, 'e8b040'); b(38, 13, 2, 2, 'fff0b0')


def straw(im, band):
    """A hat of plaited straw with a ribbon."""
    P, E, b, oy = _on(im); weave = lambda x, y: .8 * ((x // 2 + y // 2) % 2) - .2; _part(E(30, 21, 37, 7.4), 'e8b84c', 3.0, 1.5, .8, weave, True, False); _part({q for q in E(30, 14, 21, 18) if q[1] <= 20 + oy}, 'ecc05a', 3.4, 1.4, 1.1, weave, True, False); _part(P((9, 13), (51, 13), (52, 20), (8, 20)), band, 3.2, 1.4, .3, None, True, False)


def hat(im, col='3a2a6a', trim='f0c878'):
    """The witch's hat: a brim like a crescent, a crooked cone with a buckle."""
    kit.im = im; kit.d = ImageDraw.Draw(im); ox, oy = h.OX * K, h.OY * K; P = lambda *p: _P(*[(x + ox, y + oy) for x, y in p]); E = lambda x, y, a, e: _E(x + ox, y + oy, a, e); f = lambda x, y: .5 * math.sin(y * .5 + x * .1)
    _part(E(30, 25, 33, 6.4), col, 3.1, 1.5, .9, None, True, False); _part(P((12, 24), (18, 8), (16, -4), (6, -12), (-4, -10), (4, -20), (20, -22), (34, -8), (46, 24)), col, 3.1, 1.5, .8, f, True, False); _part(P((12, 18), (45, 18), (47, 25), (11, 25)), trim, 3.3, 1.3, .3, None, True, False); kit.b(26 + ox, 17 + oy, 9, 9, '8a4f16'); kit.b(28 + ox, 19 + oy, 5, 5, trim)
    for x, y in ((22, 4), (32, 8), (14, -10)): kit.b(x + ox, y + oy, 1, 3, 'fff3b0'); kit.b(x + ox - 1, y + oy + 1, 3, 1, 'fff3b0')


if __name__ == '__main__':
    out = sys.argv[1] if len(sys.argv) > 1 else 'grand_look.png'; row = [person(n) for n in ('corin', 'valerian', 'elder', 'isolde', 'merchant', 'bao', 'lian', 'cha')] + [person('valerian', 'glad'), person('elder', 'glad'), person('corin', 'sad'), person('isolde', 'calm')]
    s = Image.new('RGB', (6 * 100, 2 * 124), (92, 96, 120)); [s.paste(p[0], (i % 6 * 100, i // 6 * 124), p[0]) for i, p in enumerate(row)]; s.resize((1800, 744), 0).save(out)
