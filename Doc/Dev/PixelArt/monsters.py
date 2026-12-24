"""Monsters and raid bosses, modelled like the animals. Each has four frames (0 1 breathing, 2 3 stepping), one picture of
being struck, one lying on the ground, and a white soul that leaves it. Bosses also roar when they arrive, wind up and strike."""
from kit import *
from clay import *
from creatures import CREAM, SNOW, CHESTNUT, PINK, ORANGE, COAL, GREY, SAND, HORN, RED, YELLOW, INK, eye, legs4
import kit
from clay import _hash

GOBLIN = ['12322c', '1f5c30', '388a2c', '62b834', 'a4dc4c', 'e6f88c']; ORCISH = ['1c2a1c', '3a5626', '5e8230', '8cae3c', 'bcd458', 'eaf29a']; OGRE = ['34202e', '6a3a3a', '9a5a44', 'c88654', 'eab478', 'ffe0ac']
STEEL = ['1e2438', '414e6a', '6e809a', '9fb2c2', 'd2e2e6', 'ffffff']; GOLD = ['5a2410', '9a5414', 'd08c20', 'f8c03c', 'ffe47c', 'fffbd0']; WOOD = ['3a1a1c', '65342a', '8e5434', 'b67a44', 'd8a463', 'f4cf92']
BONE = ['5c4650', '94807c', 'c4b49c', 'ecdfbe', 'fdf6dc', 'ffffff']; LEATHER = ['2e141c', '552a26', '7e4430', 'a4623c', 'c98a52', 'eab87c']; VIOLET = ['1e0e3a', '3a1e6a', '5a34a0', '7e52cc', 'aa82ec', 'dcc0ff']; ROCK = ['1e2236', '3a4058', '5a627a', '808a9a', 'abb4b8', 'dce2d8']
POSES = ('0', '1', '2', '3', 'hurt', 'down', 'soul'); ACTS = ('roar', 'ready', 'strike'); FLASH = ['c8842c', 'f0b848', 'ffdc7a', 'fff0b8', 'fffbe6', 'ffffff']
alive = lambda pose: pose.isdigit() or pose in ACTS


def cast(name, draw, walks=False):
    """Draws every pose. draw(pose) returns the finished model's foot point."""
    if walks:
        for i, p in enumerate(STEPS): x, foot = draw(p); keep(f'{name}_walk-{i}', round(x), foot)
    for p in POSES + ACTS if name.startswith('boss_') else POSES[:4] + ACTS if name == 'ape_wreck' else POSES:
        x, foot = draw(p)
        if p == 'soul': spirit(kit.im, name, foot)
        else: keep(name + ('-' + p if p.isdigit() else '_' + p), round(x), foot)


def look(c, x, y, pose, s=1.0, iris='ffd83a', far=False, brow=None):
    """An eye that can glare, wince, or go out."""
    k = max(1, round(s)); x, y = round(x), round(y)
    if pose == 'hurt': [c.mark(x + (e if not far else 1 - e) * k, y + i * k, INK, k, k) for i, e in enumerate((0, 1, 0))]; return
    if pose == 'down': [c.mark(x + a * k, y + i * k, INK, k, k) for a, i in ((0, 0), (2, 0), (1, 1), (0, 2), (2, 2))]; return
    if pose == 'soul': [c.mark(x + a * k, y + i * k, INK, k, k) for a, i in ((0, 0), (1, 1), (2, 0))]; return
    w = (2 if far else 3) * k; c.mark(x, y, INK, w, 3 * k); c.mark(x, y + k // 2, iris, w, 2 * k); c.mark(x + (k if not far else 0), y + k // 2, INK, k, 2 * k); c.mark(x, y + k // 2, 'ffffff', k, k)
    if brow: [c.mark(x - k + i * k, y - (2 - (i if not far else 3 - i) // 2) * k, brow, k, k) for i in range(4 if not far else 3)]


def stars(c, x, y, s=1.0):
    for a, e, col in ((0, 0, 'ffffff'), (5, -4, 'ffe45a'), (6, 3, 'ffffff')): X, Y, k = round(x + a * s), round(y + e * s), max(1, round(s)); c.dots += [(X - k, Y, col, k * 3, k), (X, Y - k, col, k, k * 3)]


def arc(c, x, y, r, a0, a1, wide, ramp=FLASH, z=60):
    """The bright trail a blow leaves in the air, widest in the middle."""
    n = 14; at = lambda i, k: (x + math.cos(math.radians(a0 + (a1 - a0) * i / n)) * k, y - math.sin(math.radians(a0 + (a1 - a0) * i / n)) * k)
    c.lump(z=z).slab(ramp, [at(i, r) for i in range(n + 1)] + [at(i, r - wide * math.sin(math.pi * i / n) - .4) for i in range(n, -1, -1)], rise=1.4)


def dust(c, x, y, wide, s=1.0):
    for i, (a, e, r) in enumerate(((-1, 0, 3.4), (-.62, -3, 2.6), (.6, -3.4, 2.8), (1, 0, 3.6), (-.3, 1, 2), (.34, 1, 2.2))): c.lump(z=40, tex=fur(.5, 40, 4, 3)).ball(['6a5040', '9a7a5c', 'c8a880', 'e4cca4', 'f6e8c8', 'fffaea'], x + a * wide, y + e * s, r * s, r * .8 * s)


# ---- two-legged brutes ------------------------------------------------------------------------------------------
def brute(name, s, skin, head, torso, leg, limb, outfit, face, weapon=None, tail=None, iris='ffd83a', cloth=LEATHER, tex=None, boots=None, room=0):
    """head = (x, height, rx, ry), torso = (rx, ry, height), leg = length, limb = arm radius, room = more space above, all before scaling."""
    ha, he, hr, hq = head; tr, tq, te = torso; tall = he + hq + 12 + room
    def draw(pose):
        down, hurt, soul = pose == 'down', pose == 'hurt', pose == 'soul'; f = frame(pose); bob = dip(f) * .5 * max(1, s * .7) / s
        if down: w, h = round((tall + 10) * s), round((tr * 2 + 20) * s)
        else: w, h = round((tr * 2 + limb * 4 + 34) * s), round((tall + (16 if hurt and weapon or pose in ACTS else 0)) * s)
        still = w; w += round(22 * s) if pose == 'strike' else 0; c = Clay(w, h); g = h - 3; m = still * .46 if not down else w / 2; X = lambda a: m + a * s; Y = lambda e: g - (e - bob) * s; shade(m, g, ((tr + 6) if not down else (tall - room) * .42) * s, 2.3 * min(s, 1.5))
        if down: c.pose(90, m, g, -(he * .5) * s, -(max(tr * .8, ha + hr * .92) + 1) * s)
        L = lambda z=0, **k: c.lump(z=z * s, **k); T = tex or fur(.25, 30, 5, 3)
        step = tread(f, True, 3.4, 0)[0]
        for near, a in ((0, tr * .42), (1, -tr * .5)):
            d, lift = tread(f, near, 3.4, 1.4); k = L(4 if near else -5, tex=T); d += 2.5 if hurt and not near else -1 if hurt else 0; d += {'strike': 5 if near else -3, 'ready': 2 if near else -3, 'roar': 2 if near else -2}.get(pose, 0) * (1 if near else 1)
            k.limb(skin, (X(a), Y(leg + 2), limb * 1.3 * s), (X(a + d * .5 + .6), Y(leg * .5 + lift), limb * 1.02 * s), (X(a + d), Y(3 + lift), limb * .86 * s)); q = L(5 if near else -4, tex=T); q.ball(boots or skin, X(a + d + 1.7), g - (1.9 + lift) * s, limb * 1.55 * s, 2.1 * s)
            if not boots: [q.ball(BONE, X(a + d + 1 + i * 1.5), g - (1 + lift) * s, .8 * s, .8 * s, z=limb * 1.2 * s) for i in range(3)]
        if hurt: c.pose(-13, X(0), Y(leg), -1.5 * s, 0)
        lean = {'roar': (-5, -.6), 'ready': (-9, -1.6), 'strike': (12, 3)}.get(pose)
        if lean: c.pose(lean[0], X(0), Y(leg), lean[1] * s, 0)
        if tail: tail(c, X, Y, s, L, pose)
        sh = te + tq * .52; arm = lambda pts, z: L(z, tex=T).limb(skin, *[(X(a), Y(e), r * s) for a, e, r in pts])
        # far arm with the weapon, near arm in front of the body
        if hurt: farhand, nearhand = (tr + 8, sh + 6), (-tr - 5, sh + 5)
        elif down: farhand, nearhand = (tr * .5 + 5, sh + 12), (-tr * .2, sh + 13)
        elif soul: farhand, nearhand = (tr + 2, te - tq * .5), (-tr - 1, te - tq * .5)
        elif pose == 'roar': farhand, nearhand = (tr + 8.5, sh + 8), (-tr - 6.5, sh + 7)
        elif pose == 'ready': farhand, nearhand = (tr + 3, sh + 13), (-tr + 1, te + 2)
        elif pose == 'strike': farhand, nearhand = (tr + 11, te + 3), (-tr - 5, te + 2)
        else: farhand, nearhand = (tr + limb * 1.6 + 1.5 - step * .4, te + 1 + dip(f)), (-tr - 1.2 + step * .6, te - tq * .42)
        arm([(tr * .7, sh, limb * 1.15), ((tr * .8 + farhand[0]) / 2 + 1.6, (sh + farhand[1]) / 2 - 2, limb), (*farhand, limb * .92)], -4)
        b_ = L(0, tex=T); b_.ball(skin, X(0), Y(te), tr * s, tq * s); b_.ball(skin, X(.6), Y(te + tq * .5), tr * .92 * s, tq * .66 * s); outfit(c, X, Y, s, L, pose)
        if weapon and not (soul or down): weapon(c, X(farhand[0] + .6), Y(farhand[1]), s, L, {'hurt': -34, 'roar': 14, 'ready': -52, 'strike': 74}.get(pose, 0))
        L(6, tex=T).ball(skin, X(farhand[0] + .4), Y(farhand[1]), limb * 1.3 * s, limb * 1.2 * s)
        arm([(-tr * .74, sh, limb * 1.3), ((-tr * .9 + nearhand[0]) / 2 - 2.4, (sh + nearhand[1]) / 2 - .5, limb * 1.12), (*nearhand, limb)], 9); L(11, tex=T).ball(skin, X(nearhand[0]), Y(nearhand[1] - .6), limb * 1.42 * s, limb * 1.3 * s)
        H = L(14, tex=T); H.ball(skin, X(ha), Y(he), hr * s, hq * s); face(c, X, Y, s, L, pose, ha, he, H)
        if hurt: c.pose(0, 0, 0); stars(c, X(tr + 7), Y(te + 12), min(2, s))
        if pose == 'strike': c.pose(0, 0, 0); arc(c, X(6), Y(te + 1), (tr + 27) * s, 74, -20, 6 * s); arc(c, X(6), Y(te + 1), (tr + 26) * s, 50, -18, 2.6 * s, ['ffffff'] * 6, 70); dust(c, X(tr + 24), g - 3 * s, 9 * s, s * .8)
        if down and weapon: c.pose(0, 0, 0); weapon(c, w * .26, g - 1.6 * s, s * .9, lambda z=0, **k: c.lump(z=(z + 16) * s, **k), -86)
        c.fire(); return m, g + 1
    cast(name, draw, name.startswith('mob_'))


def ears(L, X, Y, s, skin, ha, he, hr, long=9, rise=3.4, droop=0):
    for d, z in ((-1, 16), (1, 8)):
        x = ha + d * hr * .82; e = L(z); e.slab(skin, [(X(x), Y(he + 3)), (X(x + d * long), Y(he + rise + 1.6 - droop)), (X(x + d * long * .72), Y(he - .4 - droop)), (X(x), Y(he - 2.4))], rise=2.2 * s); i = L(z + 1.6); i.slab(PINK, [(X(x + d * 1.4), Y(he + 1.6)), (X(x + d * long * .7), Y(he + rise - droop)), (X(x + d * 1.6), Y(he - .6))], rise=1.0 * s)


def mouth(c, L, X, Y, s, pose, a, e, w, tusk=0, grin=True):
    k = max(1, round(s * .8))
    if pose in ('roar', 'strike'):
        wide, tall = round(w * s), round(4.4 * s); x, y = round(X(a)), round(Y(e + .8)); c.mark(x, y, '3a101c', wide, tall); c.mark(x + 2 * k, y + tall - 2 * k, 'e0607a', wide - 4 * k, 2 * k); [c.mark(round(X(a + i)), y, 'fff6dc', k, k * 2) for i in range(1, int(w), 3)]
        if tusk: [L(20).limb(BONE, (X(a + i), Y(e - 1.6), .9 * s), (X(a + i + (-.4 if i < 2 else .4)), Y(e + tusk), .45 * s)) for i in (.6, w - .8)]
        return
    if pose == 'hurt': c.mark(round(X(a + w * .2)), round(Y(e + 1)), '4a0f1c', round(w * .6 * s), round(3.4 * s)); c.mark(round(X(a + w * .3)), round(Y(e - .8)), 'e0607a', round(w * .35 * s), k); return
    c.mark(round(X(a)), round(Y(e)), '3a101c', round(w * s), k * (2 if grin and alive(pose) else 1))
    if grin and alive(pose): [c.mark(round(X(a + i)), round(Y(e)), 'fff6dc', k, k) for i in range(1, int(w), 3)]
    if tusk: [L(20).limb(BONE, (X(a + i), Y(e - .6), .9 * s), (X(a + i + (-.4 if i < 2 else .4)), Y(e + tusk), .45 * s)) for i in (.6, w - .8)]


def small_monsters():
    # ---- slime: a drop of jelly with bubbles inside
    JELLY = ['0e4a3e', '1a8a4a', '3cc04e', '7ae45a', 'c4fa84', 'f6ffd8']
    LEAP = dict(zip(STEPS, ((9.4, 15, 0), (11.6, 12.8, 0), (13.6, 11.4, 2), (13, 11.8, 4), (12, 12.4, 5), (12.4, 12, 3), (11, 13.4, 0), (9.8, 14.6, 0))))   # it gathers itself, leaps and lands
    def slime(pose):
        f = frame(pose); c = Clay(44, 36); g = 33; ry, rx = {'0': (11.5, 13), '1': (10, 14.4), '2': (13.4, 11.6), '3': (9.6, 14.8), 'hurt': (12.6, 11), 'down': (4.4, 18.6), 'soul': (12, 12.4), **LEAP}[pose][:2]; hop = 3 if pose == '2' else LEAP[pose][2] if pose in LEAP else 0; m = 21 - (2 if pose == 'hurt' else 0); top = g - ry * 2 + 1.6 - hop; shade(21, g, rx - hop, 2.4)
        b_ = c.lump(gloss=1.6, tex=lambda x, v: .9 if v > g - 4 - hop else 0); b_.ball(JELLY, m, g - ry + .6 - hop, rx, ry, rz=11); b_.ball(JELLY, m, g - 3.4 - hop, rx * 1.05, 3.6, rz=8)
        if pose not in ('down',): b_.limb(JELLY, (m - 1, top + 4, 4), (m + (3 if pose == 'hurt' else 1.4), top - 1, 1.8), (m + (6 if pose == 'hurt' else 3), top - 2.6, .9))
        for a, e, r in ((-9, .55, 2), (-6, .78, 1), (9, .25, 1), (2, .8, 1), (-3, .2, 1)): c.mark(round(m + a * rx / 13), round(g - ry * 2 * (1 - e) - hop), 'e2ffb0', r, r)
        y = round(g - ry * (1.05 if pose != 'down' else 1.1) - hop); [look(c, m + a, y, pose, 1, far=a > 0) if not pose.isdigit() else eye(c, round(m + a), y, True) for a in (-5, 4)]
        c.mark(round(m - 8), y + 4, 'ff9a9a', 2, 1); c.mark(round(m + 7), y + 4, 'ff9a9a', 2, 1)
        if pose == 'hurt': c.mark(round(m), y + 4, '0e3a30', 3, 4); stars(c, m + 15, g - 21); [c.dots.append((x, v, '7ae45a', 2, 2)) for x, v in ((4, 12), (8, 7), (2, 22))]
        elif pose == 'down': c.mark(round(m), y + 4, '0e4a3e', 3, 1); [c.lump().ball(JELLY, x, g - 1, r, 1.4) for x, r in ((3, 2), (39, 2.6))]
        else: c.mark(round(m - 1), y + 4, '0e4a3e', 4, 1); c.mark(round(m), y + 5, 'e86078', 2, 1)
        c.fire(); return 21, g + 1
    cast('mob_MS001', slime, True)

    # ---- goblin: long ears, long nose, red scarf, chipped cleaver
    def cleaver(c, x, y, s, L, a):
        c0 = c.turn; t = Turn(); t.angle, t.px, t.py = math.radians(a + 8) + c0.angle, *c0(x, y); base = c0(x, y); t.dx = t.dy = 0; c.turn = t; x, y = base; L(3).limb(WOOD, (x, y + 4 * s, 1.1 * s), (x, y - 3 * s, 1.1 * s)); L(5, tex=lambda u, v: -.8 if u < x - .4 * s else .3).slab(STEEL, [(x - 1.6 * s, y - 3 * s), (x + 1.6 * s, y - 3 * s), (x + 4.4 * s, y - 8 * s), (x + 4.4 * s, y - 15 * s), (x + 1 * s, y - 19 * s), (x - 1.6 * s, y - 17 * s)], rise=2 * s); c.dots.append((round(c.turn(x + 3.4 * s, y - 11 * s)[0]), round(c.turn(x + 3.4 * s, y - 11 * s)[1]), '414e6a', 2, 1)); c.turn = c0
    def rags(c, X, Y, s, L, pose):
        k = L(5, tex=lambda x, v: .7 * math.sin(x * 1.3)); k.slab(LEATHER, [(X(-7), Y(19)), (X(7), Y(19)), (X(7.6), Y(10)), (X(4), Y(8)), (X(1), Y(9.6)), (X(-3), Y(7)), (X(-7.6), Y(10))], rise=2.4 * s); L(7).slab(COAL, [(X(-7.8), Y(12.6)), (X(7.8), Y(12.6)), (X(7.8), Y(10.4)), (X(-7.8), Y(10.4))]); L(9).ball(GOLD, X(1.4), Y(11.5), 1.7 * s, 1.5 * s)
        r = L(13); r.ball(RED, X(1), Y(20.4), 7.4 * s, 2.6 * s); r.slab(RED, [(X(-5), Y(20)), (X(-12), Y(17)), (X(-11), Y(13)), (X(-5), Y(18))])
    def goblin(c, X, Y, s, L, pose, ha, he, H):
        H.ball(GOBLIN, X(ha + 1.4), Y(he - 3.6), 6.6 * s, 4 * s); ears(L, X, Y, s, GOBLIN, ha, he, 8.6, 11, 4.6, 3 if pose in ('hurt', 'down', 'soul') else 0); n = L(22); n.limb(GOBLIN, (X(ha + 3.4), Y(he - .2), 1.7 * s), (X(ha + 7.4), Y(he - 2.4), 1.5 * s)); look(c, X(ha - 1.6), Y(he + 2.6), pose, s, brow='1f5c30'); look(c, X(ha + 5), Y(he + 2.6), pose, s, far=True, brow='1f5c30'); mouth(c, L, X, Y, s, pose, ha - .6, he - 4.6, 7)
        k = L(17, tex=fur(.9, 80, 4, 1.2)); [k.tuft(COAL, X(ha + 2 - i * 2.2), Y(he + 6.6 - i * .9), 6.4 * s, -152 + i * 7, 1.8 * s) for i in range(4)]
    brute('mob_MS002', .98, GOBLIN, (1, 26, 9, 7.4), (6.6, 7, 14.6), 8, 2.3, rags, goblin, cleaver)

    # ---- wolf
    def wolf(pose):
        PELT = ['1a1c36', '30365a', '4c5680', '707ca2', '9eacc4', 'd8e4ea']; down, hurt = pose == 'down', pose == 'hurt'; f = frame(pose); c = Clay(64, 46); g = 43; y = dip(f) * .7; shade(30, g, 20, 2.5); drop = 12 if down else 0; back = -3 if hurt else 0
        if down:
            for z, pts in ((-4, [(44, 38, 2.6), (52, 41, 2.2), (58, 41.4, 1.8)]), (6, [(38, 38, 3), (46, 41, 2.4), (52, 41.4, 2)]), (6, [(16, 38, 3.4), (10, 41, 2.4), (4, 41.4, 2)])): c.lump(z=z, tex=fur(.4)).limb(PELT, *pts)
        elif hurt:
            for z, pts in ((-6, [(17, 28, 3.4), (18, 35, 2.4), (20, 41.4, 2)]), (5, [(13, 28, 3.8), (12, 35, 2.6), (14, 41.4, 2.1)]), (-6, [(36, 26, 3), (43, 28, 2.3), (47, 25, 2)]), (6, [(32, 27, 3.3), (39, 32, 2.5), (43, 30, 2.1)])): c.lump(z=z, tex=fur(.4)).limb(PELT, *pts)
            c.pose(-14, 14, 36, 0, 0)
        else: legs4(c, g, 16, 16, 0, 3, 2.1, PELT, SNOW, f, (15, 33), (19, 37), spread=4)
        v = y + drop; t = c.lump(z=-1, tex=fur(1, -150 if not down else 0, 6, 1.6)); t.limb(PELT, (12, 23 + v, 3), (7, 25 + v, 4.6), (3, 29 + v + (0 if not down else -1), 4), (0, 33 + v - (0 if not down else 4), 1))
        b_ = c.lump(tex=fur(.7, 14, 6, 1.8), paint=lambda x, e: SNOW if e > 29.6 + v or (x > 36 and e > 25 + v) else None); b_.ball(PELT, 17, 24 + v, 7.6, 7); b_.ball(PELT, 25, 24.4 + v, 9, 6.4); b_.ball(PELT, 33, 22.4 + v, 8, 8.6)
        low = 5 if down else 0; r = c.lump(z=5, tex=fur(1.1, 40, 5, 1.5)); [r.tuft(PELT, 34 + math.cos(q) * 5, 18 + v + low + math.sin(q) * 6, 6, math.degrees(q), 3.4) for q in (-2.6, -2.1, -1.6, 2.9, 2.3, 1.8, 1.2)]; r.ball(PELT, 35, 18 + v + low, 7.4, 8)
        v += low
        for x, z, d in ((36, 14, -1), (46, 7, 1)): e = c.lump(z=z, paint=(lambda q: lambda a, u: PINK if abs(a - q) < 1 and u > 5 + v else None)(x)); flat = 3 if hurt or down else 0; e.slab(PELT, [(x - 3.2, 11 + v), (x + d * 1.4 - flat, 1.6 + v + flat), (x + 3, 10.6 + v)], rise=2.4)
        h = c.lump(z=12, tex=fur(.5, 25), paint=lambda x, e: SNOW if e > 15.6 + v or (41 < x < 44 and e > 11 + v) else None); h.ball(PELT, 41, 13.4 + v, 7.6, 6.4); h.tuft(PELT, 36, 17 + v, 5, 140, 2.4); m = c.lump(z=16, paint=lambda x, e: SNOW if e > 16.4 + v else None); m.limb(PELT, (44, 15.6 + v, 3.8), (51, 16.6 + v, 2.5)); c.mark(51, round(14.4 + v), INK, 3, 2)
        j = c.lump(z=12); j.limb(SNOW, (44, 20 + v, 2.2), (49, 20 + v + (2.4 if hurt else 0), 1.6)); c.mark(45, round(18.6 + v), '5a1428', 7, 3 if hurt else 1 if down else 2)
        if not down: [c.mark(x, round(18.6 + v), 'ffffff', 1, 2) for x in (47, 50)]
        look(c, 39, 11 + v, pose, 1, 'ffd83a', brow='1a1c36'); look(c, 45, 11 + v, pose, 1, 'ffd83a', True, brow='1a1c36')
        if hurt: c.pose(0, 0, 0); stars(c, 56, 9)
        c.fire(); return 27, g + 1
    cast('mob_MS003', wolf, True)

    # ---- skeleton knight in a torn violet cape
    def bones(pose):
        down, hurt, soul = pose == 'down', pose == 'hurt', pose == 'soul'; f = frame(pose); y = dip(f) * .6
        c = Clay(*((60, 34) if down else (50, 52))); g = c.h - 3; m = 24 if not down else 30; shade(m, g, 11 if not down else 22, 2.2)
        if down: c.pose(90, m, g, -21, -9)
        k = c.h - 49 if not down else g - 46; Y = lambda v: v + y + k + (0 if not down else 0); 
        if hurt: c.pose(-12, m, g - 10, -2, 0)
        cape = c.lump(z=-8, tex=lambda a, e: 1.0 * math.sin(a * .9)); cape.slab(VIOLET, [(m - 6, Y(23)), (m + 6, Y(23)), (m + 11, Y(38)), (m + 7, Y(36)), (m + 4, Y(42)), (m, Y(37)), (m - 4, Y(43)), (m - 8, Y(37)), (m - 13, Y(41))], rise=2.4)
        for near, x in ((0, m + 3.4), (1, m - 3.6)): d, lift = tread(f, near, 3, 2 if f > 9 else 0); q = c.lump(z=3 if near else -4); q.limb(BONE, (x, Y(34), 1.5), (x + d * .5 + .4, Y(38.6) - lift * .5, 1.9)); q.limb(BONE, (x + d * .5, Y(39) - lift * .5, 1.6), (x + d, Y(44) - y - lift, 1.4)); q.ball(LEATHER, x + d + 1.2, Y(45) - y - lift, 3.4, 1.9)
        b_ = c.lump(z=0); b_.ball(COAL, m, Y(27.6), 5.6, 5.4); r = c.lump(z=3, soft=.3); [r.ball(BONE, m + .6, Y(24.4 + i * 2.8), 6 - i * .7, 1.25) for i in range(3)]; r.limb(BONE, (m + .6, Y(23), 1), (m + .6, Y(33), 1)); p_ = c.lump(z=3); p_.ball(LEATHER, m, Y(34), 5.4, 2.4); c.mark(m, round(Y(33.6)), 'f8c03c', 2, 2)
        a = c.lump(z=-2); hand = (m + 12, Y(26)) if not hurt else (m + 13, Y(20)); hand = (m + 6, Y(17)) if down else (m + 7, Y(33)) if soul else hand; a.limb(BONE, (m + 6, Y(24), 1.6), (m + 9, Y(28), 1.4), (*hand, 1.4)); pd = c.lump(z=8); pd.ball(STEEL, m - 6.6, Y(23.4), 3.8, 3); pd.ball(STEEL, m + 7, Y(23.4), 3, 2.6)
        def sword(x, v, dx, dy):
            n = math.hypot(dx, dy); dx, dy = dx / n, dy / n; S_ = lambda a, e: (x + dx * a - dy * e, v + dy * a + dx * e); bl = c.lump(z=6, tex=lambda u, w_: .9 if (u - x) * -dy + (w_ - v) * dx < 0 else -.7); bl.slab(STEEL, [S_(2, -1.7), S_(17, -1.7), S_(21, 0), S_(17, 1.7), S_(2, 1.7)], rise=1.4); q = c.lump(z=8); q.limb(GOLD, (*S_(2, -3.6), 1), (*S_(2, 3.6), 1)); q.limb(LEATHER, (*S_(-3, 0), 1), (*S_(1, 0), 1))
        if not down and not soul: sword(*hand, .25 if not hurt else .8, -1)
        near = (m - 9, Y(31)) if not hurt else (m - 13, Y(22)); near = (m - 1, Y(17)) if down else near; a = c.lump(z=9); a.limb(BONE, (m - 7, Y(24.6), 1.7), (m - 10, Y(28), 1.5), (*near, 1.5))
        if not down and not soul: sd = c.lump(z=14, paint=lambda u, v: GOLD if 4.6 < math.hypot(u - near[0], v - near[1]) < 5.9 or math.hypot(u - near[0], v - near[1]) < 1.9 else CREAM if (abs(u - near[0]) < 1 or abs(v - near[1]) < 1) else None); sd.ball(RED, *near, 6.4, 6.8, rz=3)
        h = c.lump(z=13); h.ball(BONE, m + 1, Y(12.4), 9.6, 8.4); h.ball(BONE, m + 2, Y(18.6 + (1.4 if hurt else 0)), 6.4, 3.6)
        hm = c.lump(z=16); q = E_top(m + .4, Y(10.6), 10.2, 8.6); hm.slab(STEEL, q, rise=5); hm.limb(GOLD, (m - 9.4, Y(10.4), 1.2), (m + 11, Y(10.4), 1.2), z=3); [c.lump(z=15).limb(HORN, (m + .6 + d * 8.6, Y(6), 2), (m + .6 + d * 13, Y(3), 1.7), (m + .6 + d * 13.4, Y(-2), .8)) for d in (-1, 1)]
        for x, far in ((m - 3, False), (m + 5, True)):
            if pose.isdigit(): c.mark(round(x), round(Y(12.4)), '24122c', 4 if not far else 3, 4); c.mark(round(x + 1), round(Y(13.4)), '58e8ff', 2, 2); c.mark(round(x + 1), round(Y(13.4)), 'ffffff')
            else: look(c, x, Y(12.6), pose, 1, far=far)
        c.mark(m + 3, round(Y(17)), '5c4650', 2, 1); [c.mark(m - 1 + i * 2, round(Y(19.4)), '5c4650', 1, 3) for i in range(4)]
        if hurt: c.mark(m - 1, round(Y(19.8)), '24122c', 7, 2); c.pose(0, 0, 0); stars(c, m + 17, 14)
        if down: c.pose(0, 0, 0); sword(8, g - 2.4, 1, -.04)
        c.fire(); return m, g + 1
    cast('mob_MS004', bones, True)

    # ---- orc
    def saw(c, x, y, s, L, a):
        c0 = c.turn; t = Turn(); base = c0(x, y); t.angle, t.px, t.py = math.radians(a + 10) + c0.angle, *base; c.turn = t; x, y = base; L(3).limb(WOOD, (x, y + 5 * s, 1.3 * s), (x, y - 3 * s, 1.3 * s)); L(4).limb(GOLD, (x - 4 * s, y - 3 * s, 1.3 * s), (x + 4.4 * s, y - 3 * s, 1.3 * s)); teeth = [p for i in range(4) for p in ((x + 3 * s, y - (5 + i * 4) * s), (x + 5.4 * s, y - (7 + i * 4) * s))]; L(5, tex=lambda u, v: -.9 if abs(u - x) < 1.1 * s else .2).slab(STEEL, [(x - 3 * s, y - 4 * s), *teeth, (x + 1 * s, y - 25 * s), (x - 3.4 * s, y - 20 * s)], rise=2 * s); c.turn = c0
    def straps(c, X, Y, s, L, pose):
        L(5).limb(LEATHER, (X(-7), Y(23), 1.7 * s), (X(1), Y(18), 1.7 * s), (X(8), Y(12.6), 1.7 * s)); L(6, tex=lambda x, v: .8 * math.sin(x * 1.1)).slab(LEATHER, [(X(-9), Y(12)), (X(9), Y(12)), (X(10), Y(5)), (X(5), Y(7)), (X(1), Y(3)), (X(-4), Y(6.6)), (X(-9.6), Y(4.6))], rise=2.4 * s); L(8).limb(COAL, (X(-9.6), Y(11.6), 1.5 * s), (X(9.6), Y(11.6), 1.5 * s)); L(11).ball(BONE, X(1.4), Y(11.2), 2.6 * s, 2.4 * s); [c.mark(round(X(1.4 + d)), round(Y(11.6)), INK) for d in (-1, 1)]; p_ = L(15); p_.ball(STEEL, X(-10), Y(22.6), 4.8 * s, 3.6 * s); [L(17).limb(BONE, (X(-10 + d), Y(25), 1.2 * s), (X(-11 + d * 1.5), Y(29.6), .5 * s)) for d in (-2.4, 1.6)]
    def orc(c, X, Y, s, L, pose, ha, he, H):
        H.ball(ORCISH, X(ha + 1.4), Y(he - 3.4), 7.4 * s, 4.6 * s); ears(L, X, Y, s, ORCISH, ha, he, 7.6, 7, 3, 2 if pose in ('hurt', 'down') else 0); b_ = L(18, tex=fur(1, 85, 5, 1.4)); [b_.tuft(CHESTNUT, X(ha - 4 + i * 1.9), Y(he - 5.6), (4.4 + (i in (2, 3)) * 2.4) * s, 96 - i * 3, 1.9 * s) for i in range(6)]; n = L(21); n.ball(ORCISH, X(ha + 3.4), Y(he - .8), 2.3 * s, 1.7 * s); look(c, X(ha - 2.4), Y(he + 2.6), pose, s, 'ff8a2a', brow='1c2a1c'); look(c, X(ha + 4.6), Y(he + 2.6), pose, s, 'ff8a2a', True, brow='1c2a1c'); mouth(c, L, X, Y, s, pose, ha - 2, he - 4, 8.6, 3)
        k = L(17, tex=fur(1, 80, 4, 1.2)); [k.tuft(CHESTNUT, X(ha + 2 - i * 2.4), Y(he + 6 - i * 1.1), (7 + i) * s, -160 + i * 16, 2.2 * s) for i in range(5)]
    brute('mob_MS005', 1.14, ORCISH, (2, 27.6, 7.8, 6.8), (9.6, 8.4, 17), 9, 3.4, straps, orc, saw, boots=LEATHER)

    # ---- elemental: a living crystal with floating hands
    ICE = ['143a7c', '2464b4', '3a98e0', '66c8f8', 'b0f0ff', 'ffffff']
    def gem(c, x, y, w, h, z=0, a=0, ramp=ICE):
        ca, sa = math.cos(math.radians(a)), math.sin(math.radians(a)); R_ = lambda u, v: (x + u * ca - v * sa, y + u * sa + v * ca); q = [R_(0, -h), R_(w, -h * .35), R_(w * .8, h * .55), R_(0, h), R_(-w * .8, h * .55), R_(-w, -h * .35)]; mid = R_(-w * .1, -h * .3)
        for i in range(6): c.lump(z=z, tex=(lambda t: lambda u, v: t)((.9, -.9, -1.5, -.7, .5, 1.5)[i])).slab(ramp, [q[i], q[(i + 1) % 6], mid], rise=.8)
    def crystal(pose):  # drawn about x = 24, then moved over
        down, hurt, soul = pose == 'down', pose == 'hurt', pose == 'soul'; f = frame(pose); c = Clay(58, 52); g = 49; k = hover(f, (0, 1.4, 2.4, .6)); c.pose(0, 0, 0, 5); shade(29, g, 11 if not down else 18, 2.2)
        if down:
            for x, y, w, h, a, z in ((9, 43, 4, 7, 70, 0), (19, 41, 6, 9, -62, 3), (33, 42, 5, 8, 58, 2), (42, 45, 3, 5, 95, 0), (26, 36, 7, 10, 24, 5), (4, 47, 2, 3, 20, 0), (15, 47, 2.4, 4, 80, 6)): gem(c, x, y, w, h, z, a)
            look(c, 22, 35, pose); look(c, 28, 36, pose, far=True); c.fire(); return 29, g + 1
        spread = 5 if hurt else 0; lean = -12 if hurt else 0
        for x, y, w, h, a in ((24, 9, 4, 8, 0), (15, 14, 3.4, 7, -34), (34, 14, 3.4, 7, 34)): gem(c, x + (x - 24) * spread * .05, y + k - spread * .6, w, h, -4, a + lean)
        gem(c, 24 - spread * .4, 25 + k, 11, 15, 0, lean); 
        for d in (-1, 1): gem(c, 24 + d * (17 + spread), 29 + k * (1.6 if d < 0 else .4) - spread, 4.4, 6.4, 6, d * -18); gem(c, 24 + d * (19 + spread), 36 + k * (1.6 if d < 0 else .4) - spread, 2.6, 4, 4, d * 24)
        for x, y, w in ((14, 44, 2), (33, 43, 2.4), (24, 45, 2.8)): gem(c, x + (x - 24) * spread * .1, y - k, w, w * 1.6, 2, 10)
        core = c.lump(z=8); core.ball(['66c8f8', '9ce4ff', 'c8f6ff', 'f0ffff', 'ffffff', 'ffffff'], 24 - spread * .4, 25 + k, 6.6, 5.6, rz=2); look(c, 20 - spread * .4, 23.6 + k, pose if not pose.isdigit() else pose, 1, '2464b4'); look(c, 26 - spread * .4, 23.6 + k, pose, 1, '2464b4', True)
        if hurt: c.mark(22, round(28 + k), '143a7c', 3, 2); stars(c, 42, 12)
        c.fire(); lamp(29, 25, 44, 'c'); return 29, g + 1
    cast('mob_MS006', crystal, True)

    # ---- phantom: hood, lantern and nothing inside
    def phantom(pose):
        down, hurt, soul = pose == 'down', pose == 'hurt', pose == 'soul'; f = frame(pose); c = Clay(56, 54); g = 51; k = hover(f, (0, 1.4, 2, .4)); m = 25; shade(m, g, 11 if not down else 20, 2.2); fold = lambda x, v: 1.0 * math.sin((x - m) * .8 + v * .08)
        VOID = ['06030e', '0a0616', '10091e', '180e2a', '221438', '2c1a46']
        if down:
            b_ = c.lump(tex=lambda x, v: 1.0 * math.sin(x * .55)); b_.ball(VIOLET, 23, 45, 21, 5.4); b_.ball(VIOLET, 36, 42, 9.4, 8); b_.ball(VIOLET, 13, 45, 8, 5); h = c.lump(z=8); h.ball(VOID, 39, 44, 6, 4.6); look(c, 35, 42, pose, 1); look(c, 41, 42, pose, 1, far=True); [c.dots.append((x, 43, 'ff8af0', 1, 1)) for x in ()]; c.dots = [(x, y, 'b98aff', w, h_) for x, y, _, w, h_ in c.dots]
            l_ = c.lump(z=4); l_.ball(GOLD, 7, 46, 3, 3.6); c.fire(); return m, g + 1
        if hurt: c.pose(-13, m, 40, -2, 0)
        t = c.lump(tex=fold); hem = [(m - 13 + i * 3.4, 47 + k * .6 - (1.8 + 1.8 * wave_at(f, i * 2.2, (i + f) % 2 * 2 - 1))) for i in range(9)]; t.slab(VIOLET, [(m - 8, 20 + k), (m + 9, 20 + k), (m + 15, 40 + k), *reversed(hem), (m - 14, 40 + k)], rise=6); t.ball(VIOLET, m, 26 + k, 10.6, 10); t.ball(VIOLET, m + .4, 34 + k, 11.6, 9)
        far = c.lump(z=5, tex=fold); far.limb(VIOLET, (m + 7, 24 + k, 4), (m + 13, 26 + k - (6 if hurt else 0), 3.8), (m + 16, 28 + k - (10 if hurt else 0), 3.4)); [c.lump(z=9).limb(BONE, (m + 17, 28 + k + i - (10 if hurt else 0), .8), (m + 20, 29 + k + i * 1.6 - (10 if hurt else 0), .6)) for i in (-1, 0, 1)]
        if not soul:
            lx, ly = m + 20, 34 + k - (8 if hurt else 0); c.lump(z=6).limb(GOLD, (lx, ly - 5, .8), (lx, ly - 2, .8)); q = c.lump(z=9); q.ball(GOLD, lx, ly - 1.6, 3.6, 1.4); q.ball(GOLD, lx, ly + 7, 3.6, 1.4); q = c.lump(z=8); q.ball(['7a2ad0', 'a04af0', 'c87aff', 'e8b0ff', 'fbe4ff', 'ffffff'], lx, ly + 2.6, 3.2, 4)
        near = c.lump(z=11, tex=fold); near.limb(VIOLET, (m - 8, 25 + k, 4.4), (m - 13, 30 + k - (5 if hurt else 0), 4.2), (m - 14 - (3 if hurt else 0), 35 + k - (12 if hurt else 0), 3.8)); [c.lump(z=14).limb(BONE, (m - 14 + i * 1.6 - (3 if hurt else 0), 38 + k - (14 if hurt else 0), .8), (m - 14.6 + i * 2 - (3 if hurt else 0), 41.4 + k - (16 if hurt else 0), .6)) for i in (-1, 0, 1)]
        hd = c.lump(z=10, tex=fur(.5, 60, 7, 2.4)); hd.ball(VIOLET, m + 1, 14 + k, 11, 10.6); hd.limb(VIOLET, (m - 4, 6 + k, 5), (m - 9, 3 + k, 2.4), (m - 13, 6 + k, .8)); inn = c.lump(z=16); inn.ball(VOID, m + 4, 15.4 + k, 7.6, 7.4, rz=2)
        for x, fr in ((m, False), (m + 6, True)):
            if pose.isdigit(): c.mark(x, round(13 + k), 'c04aff', 4 if not fr else 3, 4); c.mark(x + 1, round(14 + k), 'fbe4ff', 2 if not fr else 1, 2)
            else: look(c, x, 13 + k, pose, 1, far=fr); c.dots = [(a, e, 'e8b0ff' if col == INK else col, w, h_) for a, e, col, w, h_ in c.dots]
        [c.mark(m + 1 + i * 2, round(20 + k), 'c04aff', 1, 1) for i in range(4)] if pose.isdigit() else None
        if hurt: c.pose(0, 0, 0); stars(c, m + 21, 9)
        c.fire(); lamp(m + 20, 36, 34, 'v'); lamp(m + 4, 15, 20, 'v'); return m, g + 1
    cast('mob_MS007', phantom, True)


def E_top(x, y, rx, ry): return [(x + rx * math.cos(a * math.pi / 12), y - ry * math.sin(a * math.pi / 12)) for a in range(13)]


def bosses():
    fold = lambda x, v: .9 * math.sin(x * .55 + v * .05)
    # ---- Goblin King: round belly, crown, ermine and a sceptre
    def cape(c, X, Y, s, L, pose):
        L(-9, tex=fold).slab(RED, [(X(-9), Y(25)), (X(9), Y(25)), (X(15), Y(6)), (X(11), Y(3)), (X(6), Y(5)), (X(0), Y(2.4)), (X(-7), Y(4.4)), (X(-13), Y(2)), (X(-18), Y(5))], rise=3 * s); L(-7).limb(SNOW, (X(-18), Y(4.4), 1.5 * s), (X(-9), Y(2.6), 1.5 * s), (X(0), Y(2.8), 1.5 * s), (X(9), Y(3), 1.5 * s), (X(15), Y(5.4), 1.5 * s))
    def royal(c, X, Y, s, L, pose):
        b_ = L(3, tex=fur(.2, 20, 7, 4)); b_.ball(['12322c', '2c6c34', '58a03c', '92cc50', 'ccee80', 'f6ffc0'], X(1.6), Y(14), 8.6 * s, 7.8 * s); c.mark(round(X(3)), round(Y(12.6)), '2c6c34', round(s), round(1.4 * s)); L(6, tex=fold).slab(VIOLET, [(X(-10), Y(9)), (X(10.6), Y(9)), (X(10), Y(3.4)), (X(5), Y(5)), (X(1), Y(1.4)), (X(-4), Y(4.6)), (X(-10), Y(3))], rise=2.4 * s); L(9).limb(GOLD, (X(-10.6), Y(9), 1.2 * s), (X(0), Y(7.6), 1.2 * s), (X(11), Y(9), 1.2 * s)); L(12).ball(RED, X(1), Y(7.8), 1.8 * s, 1.6 * s)
        k = L(13, tex=fur(.9, 80, 4, 2)); k.limb(SNOW, (X(-10), Y(22.4), 3 * s), (X(-3), Y(20.6), 2.8 * s), (X(5), Y(20.6), 2.8 * s), (X(10), Y(22.4), 2.8 * s)); [c.mark(round(X(a)), round(Y(e)), INK, round(s * .8), round(1.4 * s)) for a, e in ((-8, 22.6), (-3, 20.4), (3, 20), (8, 21.4))]
    def king(c, X, Y, s, L, pose, ha, he, H):
        H.ball(GOBLIN, X(ha + 1.4), Y(he - 3.6), 8 * s, 4.8 * s); ears(L, X, Y, s, GOBLIN, ha, he, 9.6, 12, 4, 3 if pose in ('hurt', 'down', 'soul') else 0); [L(18).ball(GOLD, X(ha + d), Y(he - 1.4 + 0), 1.3 * s, 1.3 * s) for d in (-15,) if alive(pose)]; n = L(24); n.limb(GOBLIN, (X(ha + 3), Y(he), 2 * s), (X(ha + 7.6), Y(he - 2.2), 1.9 * s)); look(c, X(ha - 3), Y(he + 2.6), pose, s, brow='1f5c30'); look(c, X(ha + 5), Y(he + 2.6), pose, s, far=True, brow='1f5c30'); mouth(c, L, X, Y, s, pose, ha - 3, he - 4.4, 9.6)
        q = L(20, tex=lambda x, v: .5 * math.sin(x)); q.slab(GOLD, [(X(ha - 7), Y(he + 4.6)), (X(ha - 9.4), Y(he + 12)), (X(ha - 5), Y(he + 9)), (X(ha - 1), Y(he + 14)), (X(ha + 3), Y(he + 9)), (X(ha + 8), Y(he + 12)), (X(ha + 7), Y(he + 4.6))], rise=1.8 * s); q.limb(GOLD, (X(ha - 7.4), Y(he + 5), 1.2 * s), (X(ha + 7.4), Y(he + 5), 1.2 * s), z=1.6 * s); [L(25).ball(r, X(ha + a), Y(he + 6.6), 1.3 * s, 1.3 * s) for a, r in ((-4.4, RED), (0, ['143a7c', '2464b4', '3a98e0', '66c8f8', 'b0f0ff', 'ffffff']), (4.4, RED))]; [L(24).ball(GOLD, X(ha + a), Y(he + e), 1.1 * s, 1.1 * s) for a, e in ((-9.4, 12), (-1, 14), (8, 12))]
    def sceptre(c, x, y, s, L, a):
        c0 = c.turn; base = c0(x, y); t = Turn(); t.angle, t.px, t.py = math.radians(a + 6) + c0.angle, *base; c.turn = t; x, y = base; L(3).limb(GOLD, (x, y + 12 * s, .9 * s), (x, y - 11 * s, 1.1 * s)); q = L(6); q.ball(GOLD, x, y - 11 * s, 2.6 * s, 1.3 * s); q.limb(GOLD, (x - 2.4 * s, y - 12 * s, .9 * s), (x - 4 * s, y - 16 * s, .9 * s), (x - 1.6 * s, y - 20 * s, .6 * s)); q.limb(GOLD, (x + 2.4 * s, y - 12 * s, .9 * s), (x + 4 * s, y - 16 * s, .9 * s), (x + 1.6 * s, y - 20 * s, .6 * s)); L(8, gloss=1.4).ball(RED, x, y - 15.6 * s, 2.9 * s, 3.2 * s); c.turn = c0
    brute('boss_BS001', 1.9, GOBLIN, (1.4, 30, 10, 8), (11, 9.6, 16.4), 7, 2.9, royal, king, sceptre, cape, iris='ff9a2a', tex=fur(.25, 30, 7, 4))

    # ---- Ogre Lord: horns, tusks, iron and a tree for a club
    def pelt(c, X, Y, s, L, pose):
        for a, z in ((-4, 2), (5, 1)): L(z, tex=fur(.2)).ball(OGRE, X(a), Y(21), 5.6 * s, 4.4 * s)
        L(4).ball(['34202e', '7a4a40', 'b07452', 'dca070', 'f6cc98', 'fff0cc'], X(1.4), Y(13.4), 7.6 * s, 5.4 * s); c.mark(round(X(2.4)), round(Y(12.6)), '6a3a3a', round(s), round(1.4 * s)); k = L(7, tex=fur(1, 80, 5, 2), paint=lambda x, v: CHESTNUT if noise(x / 4, v / 3.4, 3) > .62 else None); k.slab(SAND, [(X(-11), Y(11)), (X(11), Y(11)), (X(12), Y(4)), (X(8), Y(5.4)), (X(4), Y(2)), (X(0), Y(5)), (X(-5), Y(2)), (X(-8), Y(5)), (X(-12), Y(3.4))], rise=2.4 * s)
        L(9).limb(LEATHER, (X(-11.4), Y(10.6), 1.7 * s), (X(11.4), Y(10.6), 1.7 * s)); q = L(12); q.ball(BONE, X(1.4), Y(10.2), 3 * s, 2.8 * s); q.ball(BONE, X(1.8), Y(8), 2 * s, 1.4 * s); [c.mark(round(X(1.4 + d)), round(Y(10.8)), INK, round(s), round(s)) for d in (-1.3, 1.1)]
        for a, z in ((-12.4, 17), (12, 2)): p_ = L(z); p_.ball(STEEL, X(a), Y(24.4), 5.8 * s, 4.6 * s); p_.limb(STEEL, (X(a - 5), Y(22), 1.1 * s), (X(a), Y(20.8), 1.1 * s), (X(a + 5), Y(22), 1.1 * s), z=3 * s); [L(z + 3).limb(HORN, (X(a + d), Y(27), 1.5 * s), (X(a + d * 1.7), Y(33), .5 * s)) for d in (-3, 1, 4)]
    def ogre(c, X, Y, s, L, pose, ha, he, H):
        H.ball(OGRE, X(ha + 1.6), Y(he - 3.8), 8.6 * s, 5.4 * s); ears(L, X, Y, s, OGRE, ha, he, 8, 6, 2.4, 2 if pose in ('hurt', 'down') else 0); [L(17 if d < 0 else 12).limb(HORN, (X(ha + d * 5.6), Y(he + 5), 2.3 * s), (X(ha + d * 11), Y(he + 7.6), 2 * s), (X(ha + d * 12), Y(he + 14), .7 * s)) for d in (-1, 1)]
        n = L(24); n.ball(OGRE, X(ha + 3.4), Y(he - .8), 2.6 * s, 1.9 * s); n.limb(GOLD, (X(ha + 2.4), Y(he - 3), .5 * s), (X(ha + 3.4), Y(he - 3.8), .5 * s), (X(ha + 4.4), Y(he - 3), .5 * s)); look(c, X(ha - 3), Y(he + 2.6), pose, s, 'ff5a3a', brow='6a3a3a'); look(c, X(ha + 5), Y(he + 2.6), pose, s, 'ff5a3a', True, brow='6a3a3a'); mouth(c, L, X, Y, s, pose, ha - 3, he - 4.8, 10, 4); k = L(17, tex=fur(1, 80, 5, 1.6)); [k.tuft(COAL, X(ha + 1 - i * 1.4), Y(he + 6.8), (6 + i) * s, -120 - i * 14, 1.7 * s) for i in range(4)]
    def club(c, x, y, s, L, a):
        c0 = c.turn; base = c0(x, y); t = Turn(); t.angle, t.px, t.py = math.radians(a + 10) + c0.angle, *base; c.turn = t; x, y = base; L(3, tex=fur(1, 88, 7, 1.8)).limb(WOOD, (x, y + 6 * s, 1.5 * s), (x, y - 4 * s, 2 * s), (x, y - 19 * s, 4.8 * s), (x, y - 21 * s, 4.4 * s)); [L(8).limb(STEEL, (x - 4.4 * s, y - e * s, 1 * s), (x + 4.4 * s, y - e * s, 1 * s)) for e in (11, 18)]; [L(6).limb(STEEL, (x + d * 4 * s, y - e * s, 1.2 * s), (x + d * 7.4 * s, y - (e + 1) * s, .5 * s)) for d in (-1, 1) for e in (14.4, 21)]; c.turn = c0
    brute('boss_BS002', 2.0, OGRE, (1.8, 30.4, 8.4, 7.4), (11.4, 9.4, 18), 9, 3.8, pelt, ogre, club, tex=fur(.25, 30, 7, 4))
    dragon(); demon(); titan()


def dragon(name='boss_BS003'):
    HIDE = ['380a1c', '78161e', 'b42a22', 'e24a2c', 'fc8248', 'ffc88a']; WING = ['3a1026', '7a2430', 'b84a2c', 'ec7c30', 'fcb450', 'ffe698']; PLATE = ['6a3420', 'a86a34', 'd89a48', 'f8c86a', 'ffe8a0', 'fffbd8']
    def draw(pose):
        down, hurt, soul = pose == 'down', pose == 'hurt', pose == 'soul'; f = frame(pose); w, h = (122, 62) if down else (178, 104) if pose == 'strike' else (124, 118) if pose in ACTS else (118, 104); c = Clay(w, h); g = h - 4; k = f % 2 * 6; u = f % 2 * .8; shade(56, g, 40, 4); T = lambda a=.5: (lambda x, v: (a if (x + (v // 3) * 2) % 5 < 1.2 else -.1) + (noise(x / 6, v / 5) - .5) * .6)
        D = 26 if down else 0; Y = lambda v: g - 98 + v + u + D * (1 if not down else 1); step = {2: 5, 3: -5}.get(f, 0)
        if down: Y = lambda v: g - 98 + v + 15
        # tail
        t = c.lump(z=-6, tex=T()); t.limb(HIDE, (34, Y(74), 10), (20, Y(84 if not down else 78), 7), (8, Y(86 if not down else 80), 4.4), (4, Y(76 - k * .4 if not down else 81), 2.6), (6, Y(66 - k * .6 if not down else 82), 1)); [c.lump(z=0).slab(HORN, [(x - 2, Y(v + 1)), (x, Y(v - 5)), (x + 2.4, Y(v + 1))]) for x, v in (((24, 74), (16, 79), (9, 82)) if not down else ((24, 68), (16, 72)))]
        def wing(x, z, near):
            if down: tips = [(x - 24, Y(76)), (x - 34, Y(82)), (x - 20, Y(83)), (x - 8, Y(82))]; top = (x - 12, Y(60))
            else:
                s = 1 if near else -1; lift = {'hurt': 9, 'roar': -7, 'ready': -4, 'strike': 11}.get(pose, k * 1.5); top = (x - 14 * s, Y(6 + lift)); tips = [(x - 38 * s if near else x + 28, Y(16 + lift)), (x - 41 * s if near else x + 33, Y(34 + lift * .8)), (x - 32 * s if near else x + 27, Y(46 + lift * .5)), (x - 16 * s if near else x + 14, Y(56))]
            q = c.lump(z=z, tex=lambda a, v: .7 * math.sin(a * .35 + v * .2)); web = [(x, Y(56 if not down else 70)), top]
            for i, p in enumerate(tips): web += [p] if i == 0 else [((tips[i - 1][0] * .5 + p[0] * .5 + x) / 2 * .4 + (tips[i - 1][0] + p[0]) / 2 * .6, (tips[i - 1][1] + p[1]) / 2 * .8 + Y(50) * .2), p]
            q.slab(WING, web, rise=2.2); b_ = c.lump(z=z + 3); b_.limb(HIDE, (x, Y(56 if not down else 70), 3.4), (*top, 2.4)); [b_.limb(HIDE, (*top, 1.7), (*p, .7)) for p in tips]; b_.limb(HORN, (*top, 1.8), (top[0] + 1, top[1] - 5, .5))
        wing(58, -12, False)
        for near in (0, 1):                                              # legs
            for x, r in ((34, 8.4), (64, 7)):
                x += 0 if near else 8; d = step * (1 if near else -1) * (1 if x < 50 else -1); lift = 2 if d > 0 else 0; q = c.lump(z=9 if near else -9, tex=T(.4))
                if down: q.limb(HIDE, (x, Y(76), r), (x + (12 if x > 50 else -9), g - 4, 4), (x + (20 if x > 50 else -15), g - 2.4, 3)); fx, fy = x + (22 if x > 50 else -16), g - 2
                else: q.limb(HIDE, (x, Y(74), r), (x - 3 + d * .4, Y(84), 5.4), (x + 1 + d, g - 5 - lift, 4)); q.ball(HIDE, x + 4 + d, g - 3 - lift, 6.6, 3.2); fx, fy = x + 7 + d, g - 1.6 - lift
                n = c.lump(z=16 if near else -4); [n.limb(HORN, (fx - 3 + i * 3.4, fy - .6, 1.2), (fx - 1.6 + i * 3.4, fy + .4, .6)) for i in range(3)]
        b_ = c.lump(tex=T()); b_.ball(HIDE, 38, Y(70), 15, 13); b_.ball(HIDE, 52, Y(69), 17, 14); b_.ball(HIDE, 65, Y(65), 12, 13)
        # neck and belly plates
        neck = [(68, Y(62), 10), (77, Y(48), 8), (80, Y(36), 7.4)] if not (hurt or down or pose in ACTS) else [(68, Y(62), 10), (72, Y(47), 8), (70, Y(34), 7.4)] if hurt or pose == 'ready' else [(68, Y(62), 10), (80, Y(54), 8), (90, Y(48), 7.4)] if pose == 'strike' else [(68, Y(62), 10), (78, Y(45), 8), (80, Y(30), 7.4)] if pose == 'roar' else [(68, Y(72), 10), (80, Y(76), 7.6), (90, Y(77), 7)]
        n = c.lump(z=3, tex=T()); n.limb(HIDE, *neck); bp = c.lump(z=6, tex=lambda x, v: -1.3 if int(v - Y(0)) % 5 == 0 else .2)
        if not down: bp.limb(PLATE, *[(a + 4.6, e + 2, r * .62) for a, e, r in neck]); bp.ball(PLATE, 63, Y(74), 13, 7.4)
        wing(48, 14, True)
        for i in range(5): x, v = (34 + i * 7, 57 - i * 1.6); c.lump(z=5).slab(HORN, [(x - 3, Y(v + 3)), (x - 1.4, Y(v - 6)), (x + 3.4, Y(v + 2))])
        hx, hy = {True: (86, Y(26))}.get(not hurt and not down, (74, Y(24)) if hurt else (99, Y(79)))
        hx, hy = {'ready': (76, Y(25)), 'strike': (98, Y(42)), 'roar': (85, Y(20))}.get(pose, (hx, hy))
        if hurt: c.pose(-20, hx - 6, hy)
        if pose in ACTS: c.pose({'roar': -24, 'ready': -8, 'strike': 10}[pose], hx - 4, hy)
        for d, z in ((0, 13), (5, 7)): c.lump(z=z).limb(HORN, (hx - 6 + d, hy - 7, 2.6), (hx - 16 + d, hy - 12, 2.2), (hx - 22 + d, hy - 19, .8)); c.lump(z=z).limb(HORN, (hx - 8 + d, hy - 1, 1.8), (hx - 15 + d, hy - 2, .7))
        gape = 8 if pose in ('roar', 'strike') else 5 if pose in ('1', 'hurt') else 1.4 if not down else 0; j = c.lump(z=9, tex=T(.3)); j.limb(HIDE, (hx, hy + 6, 5), (hx + 14, hy + 7.4 + gape, 3)); inside = c.lump(z=10); inside.limb(['4a0a14', '7a1420', 'c03428', 'fc7a30', 'ffd05a', 'fff6b0'], (hx + 4, hy + 4 + gape * .5, 1 + gape * .4), (hx + 14, hy + 5 + gape * .5, .8 + gape * .4))
        q = c.lump(z=14, tex=T(.35)); q.ball(HIDE, hx, hy, 9.6, 8.4); q.limb(HIDE, (hx + 4, hy + .6, 6.6), (hx + 15, hy + 2.6, 4.6)); q.ball(HIDE, hx + 17, hy - .4, 2.4, 2); q.ball(HIDE, hx + 2, hy - 5.4, 6, 2.6, a=14)
        [c.lump(z=18).limb(BONE, (hx + a, hy + 6.4, 1), (hx + a + .4, hy + 10, .4)) for a in (7, 11.4, 16)]; c.mark(round(hx + 17), round(hy), '380a1c', 2, 2)
        look(c, hx + 1, hy - 3.4, pose, 2, 'ffe45a', brow='78161e')
        if hurt: c.pose(0, 0, 0); stars(c, 104, 16, 2)
        FIRE = ['d0401c', 'f06a20', 'fc9a30', 'ffcc4a', 'fff09a', 'ffffff']
        if pose == 'ready': c.lump(z=19, gloss=1).ball(FIRE, hx + 15, hy + 6, 3, 2.4); lamp(hx + 14, hy + 6, 70, 'f')
        if pose == 'roar': [c.lump(z=20, tex=fur(.8, 10, 4, 2)).limb(FIRE, (hx + 18, hy + 6 + a, 1.4), (hx + 24, hy + 5 + a * 2, .6)) for a in (0, 3)]
        if pose == 'strike':
            fl = c.lump(z=22, tex=fur(1, 6, 6, 2.6)); fl.limb(FIRE, (hx + 17, hy + 8, 3), (hx + 28, hy + 10, 6), (hx + 42, hy + 13, 9.4), (hx + 54, hy + 15, 11)); [fl.limb(FIRE, (hx + 46, hy + 12, 6), (hx + x, hy + y, 1)) for x, y in ((70, 2), (74, 14), (68, 26), (56, 0), (58, 30))]
            core = c.lump(z=30); core.limb(['fc9a30', 'ffcc4a', 'fff09a', 'fffbd8', 'ffffff', 'ffffff'], (hx + 18, hy + 8, 1.4), (hx + 30, hy + 10, 3), (hx + 46, hy + 13, 4.6), (hx + 58, hy + 14, 1)); c.dots += [(round(hx + x), round(hy + y), col, 2, 2) for x, y, col in ((62, -6, 'ffcc4a'), (72, 8, 'fc9a30'), (40, -4, 'ffcc4a'), (66, 32, 'fc9a30'), (44, 28, 'ffe47c'))]; lamp(hx + 40, hy + 12, 110, 'f')
        if pose == '1': fl = c.lump(z=20, tex=fur(.8, 10, 4, 2)); fl.limb(['d0401c', 'f06a20', 'fc9a30', 'ffcc4a', 'fff09a', 'ffffff'], (hx + 19, hy + 7, 2), (hx + 25, hy + 8, 3), (hx + 30, hy + 5, .8)); lamp(hx + 22, hy + 7, 60, 'f')
        c.fire()
        if not down: lamp(hx + 14, hy + 6, 44, 'f')
        return 50, g + 1
    cast(name, draw)


def demon(name='boss_BS004'):
    SHADE = ['0a0618', '1c1036', '342060', '52358e', '7a58ba', 'b092e2']; GLOW = ['7a1a8a', 'b02ab8', 'e84ae0', 'ff86f0', 'ffc4fa', 'ffffff']; SKIN = ['2a0e3e', '541e62', '8a3486', 'c054a2', 'ec8ac0', 'ffc8e0']; MIST = ['080414', '140a28', '24143e', '38225a', '4e347a', '6c50a0']
    def draw(pose):
        down, hurt, soul = pose == 'down', pose == 'hurt', pose == 'soul'; f = frame(pose); w, h = (118, 58) if down else (150, 110) if pose == 'strike' else (120, 118) if pose in ACTS else (116, 104); c = Clay(w, h); g = h - 4; k = (0, 1.6, 2.4, .8)[f]; m = 56; up = {'roar': 1, 'ready': .8, 'strike': 0}.get(pose, 0); Y = lambda v: g - 98 + v + k; shade(m, g, 30 if not down else 46, 4); T = fur(.4, 80, 9, 3)
        def claw(z, pts, band=True):
            q = c.lump(z=z, paint=(lambda x, v: GLOW if int(math.hypot(x - pts[0][0], v - pts[0][1])) % 9 < 2 else None) if band and not down else None); q.limb(SHADE, *pts); x, y, _ = pts[-1]; a, b_, _ = pts[-2]; n = math.hypot(x - a, y - b_) or 1; c.lump(z=z + 1).limb(BONE, (x, y, 1.6), (x + (x - a) / n * 6, y + (y - b_) / n * 6, .5))
        if down:
            for d in (-1, 1): [claw(-2 if d > 0 else 6, [(m + d * 12, g - 12, 4), (m + d * (26 + i * 5), g - 16 + i * 5, 3), (m + d * (38 + i * 7), g - 3 + i * .6, 2)]) for i in range(3)]
            q = c.lump(tex=lambda x, v: math.sin(x * .4)); q.ball(MIST, m - 14, g - 8, 26, 8); q.ball(SHADE, m - 2, g - 11, 20, 10); [q.ball(MIST, x, g - 4, 8, 4) for x in (16, 30, 88)]; hx, hy = m + 24, g - 14
        else:
            for i in range(3):
              for d in (-1, 1):
                r = (10 if hurt else 14 * up) * (1 - i * .3); w_ = math.sin(f * 1.6 + i) * 1.6
                if pose == 'strike' and d > 0: claw(24 + i, [(m + 8, Y(52), 4.2), (m + 30, Y(22 + i * 13), 3.6), (m + 56, Y(30 + i * 14), 2.8), (m + 78 - i * 5, Y(50 + i * 15), 1.8)]); continue
                claw(-10 + i, [(m + d * 8, Y(52), 4.2), (m + d * (25 + i * 3), Y(26 + i * 15) - r, 3.6), (m + d * (38 + i * 2 - (i == 2) * 4), Y(20 + i * 19) - r + w_, 2.6), (m + d * (44 - i * 1.5 - (i == 2) * 3), Y(40 + i * 17) - r + w_, 1.8)])
            if hurt: c.pose(-10, m, Y(80), -3, 0)
            if pose in ACTS: c.pose({'roar': -4, 'ready': -7, 'strike': 9}[pose], m, Y(80), {'roar': 0, 'ready': -2, 'strike': 5}[pose], 0)
            sk = c.lump(z=-2, tex=lambda x, v: 1.0 * math.sin((x - m) * .5 + v * .06)); sk.slab(MIST, [(m - 11, Y(58)), (m + 12, Y(58)), (m + 22, Y(84)), (m + 27, g - 1), *[(m + 27 - i * 6, g - (5 if (i + f) % 2 else 0)) for i in range(1, 9)], (m - 26, g - 1), (m - 20, Y(84))], rise=7); [sk.ball(MIST, m + a, g - 5, 9, 5) for a in (-20, -7, 7, 20)]
            for d, z in ((1, 0), (-1, 12)): a = c.lump(z=z, tex=T); end = {'roar': (m + d * 27, Y(38)), 'ready': (m + d * 24, Y(30)), 'strike': (m + (31 if d > 0 else 24), Y(52 if d > 0 else 60))}.get(pose, (m + d * (19 if not hurt else 25), Y(63 if not hurt else 34))); a.limb(SKIN, (m + d * 11, Y(45), 5.4), (m + d * 18, Y(54 if not hurt else 44), 4.4), (*end, 3.6)); n = c.lump(z=z + 2); n.ball(SHADE, *end, 5, 4.6); [n.limb(BONE, (end[0] + i * 2.6, end[1] + 3, 1.2), (end[0] + i * 3.4, end[1] + 9, .5)) for i in (-1, 0, 1)]
            b_ = c.lump(tex=T); b_.ball(SKIN, m, Y(48), 12.6, 9.4); b_.ball(SKIN, m + .4, Y(57), 9, 8); p_ = c.lump(z=6); p_.slab(SHADE, [(m - 12, Y(50)), (m - 4, Y(46)), (m + 1, Y(50)), (m + 6, Y(46)), (m + 13, Y(50)), (m + 10, Y(66)), (m + 1, Y(70)), (m - 9, Y(66))], rise=3); g_ = c.lump(z=11, gloss=1.4); g_.ball(GLOW, m + 1.4, Y(55), 3.6, 4.2); [c.lump(z=10).limb(GOLD, (m + a, Y(48), 1), (m + 1.4, Y(52), 1)) for a in (-9, 11)]
            for d, z in ((-1, 16), (1, 6)): q = c.lump(z=z); q.ball(SHADE, m + d * 13, Y(42), 7.4, 5.6); [c.lump(z=z + 2).limb(HORN, (m + d * (12 + i * 4), Y(39), 1.8), (m + d * (14 + i * 6), Y(31 - i), .5)) for i in (0, 1)]
            hx, hy = m + 2, Y(29)
        if down: c.pose(72, hx, hy)
        hr = c.lump(z=8, tex=fur(1, 80, 9, 2)); [hr.limb(MIST, (hx + d * 6, hy - 4, 6), (hx + d * 14, hy + 5, 5), (hx + d * (17 + k), hy + 15, 1)) for d in (-1, 1)]
        for d, z in ((-1, 20), (1, 15)): c.lump(z=z).limb(HORN, (hx + d * 7, hy - 8, 3), (hx + d * 15, hy - 14, 2.7), (hx + d * 15, hy - 24, 1.8), (hx + d * 9, hy - 28, .6))
        q = c.lump(z=16, tex=T); q.ball(SKIN, hx, hy, 11.4, 10.6); q.ball(SKIN, hx + 2, hy + 5.6, 8.4, 6); [c.lump(z=z).slab(SKIN, [(hx + d * 9, hy - 2), (hx + d * 19, hy - 6), (hx + d * 10, hy + 4)], rise=2) for d, z in ((-1, 17), (1, 12))]
        cr = c.lump(z=26); cr.limb(GOLD, (hx - 9, hy - 7, 1.7), (hx + 1, hy - 4.6, 1.7), (hx + 10, hy - 7, 1.7)); cr.slab(GOLD, [(hx - 3, hy - 6), (hx + 1.4, hy - 15), (hx + 5.4, hy - 6)], z=1); c.lump(z=31, gloss=1.4).ball(GLOW, hx + 1.4, hy - 7, 2.3, 2.6)
        look(c, hx - 6, hy - 1, pose, 2, 'ff5af0', brow='1c1036'); look(c, hx + 5, hy - 1, pose, 2, 'ff5af0', True, brow='1c1036')
        if pose in ('roar', 'strike'): c.mark(round(hx - 4), round(hy + 7), '1a0620', 13, 8); c.mark(round(hx - 1), round(hy + 12), 'e84ae0', 7, 2); [c.mark(round(hx + a), round(hy + e), 'ffffff', 2, 3) for a, e in ((-3, 7), (6, 7), (0, 12), (4, 12))]
        elif hurt: c.mark(round(hx - 1), round(hy + 8), '1a0620', 7, 6); c.mark(round(hx), round(hy + 12), 'e86ab0', 5, 2)
        else: c.mark(round(hx - 3), round(hy + 9), '2a0626', 10, 2); [c.mark(round(hx + a), round(hy + 9), 'ffffff', 2, 3) for a in (-2, 5)]
        if hurt: c.pose(0, 0, 0); stars(c, 98, 12, 2)
        if pose == 'strike': c.pose(0, 0, 0); [(arc(c, m + 22 + i * 9, Y(42 + i * 15), 50, 34, -30, 5, GLOW, 70 + i), arc(c, m + 22 + i * 9, Y(42 + i * 15), 49, 20, -24, 2, ['ffffff'] * 6, 80)) for i in range(3)]; lamp(m + 74, Y(60), 70, 'v')
        if pose == 'ready': [c.lump(z=40, gloss=1.4).ball(GLOW, m + d * 24, Y(24), 4, 4) for d in (-1, 1)]; lamp(m - 24, Y(24), 40, 'v'); lamp(m + 24, Y(24), 40, 'v')
        c.fire()
        if not down: lamp(m + 1, Y(55), 60, 'v'); lamp(hx, hy, 40, 'v')
        return m, g + 1
    cast(name, draw)


def titan(name='boss_BS005'):
    MOSS = ['1c3a26', '34602a', '5a8a34', '8cb848', 'c0e070', 'eeffb0']; RUNE = ['1a6a8a', '2aa0c0', '4ad8f0', '8af4ff', 'd0ffff', 'ffffff']
    def draw(pose):
        down, hurt, soul = pose == 'down', pose == 'hurt', pose == 'soul'; f = frame(pose); w, h = (118, 56) if down else (164, 106) if pose == 'strike' else (128, 126) if pose in ACTS else (128, 106); c = Clay(w, h); g = h - 4; u = f % 2 * 1.2; m = 56 if down else 62; Y = lambda v: g - 100 + v + u; shade(m, g, 38, 4); step = {2: 4, 3: -4}.get(f, 0); grit = lambda x, v: (noise(x / 5, v / 4, 9) - .5) * 1.5 + (-.7 if noise(x / 2.2, v / 7, 4) > .83 else 0)
        def rock(x, y, rx, ry, z=0, moss=False, turn=0, ramp=ROCK, seed=0):
            n = 8; pts = []
            for i in range(n): a = math.radians(turn + 22 + i * 45); r = .92 + .16 * _hash(i, seed + rx); pts.append((x + math.cos(a) * rx * r * 1.06, y + math.sin(a) * ry * r * 1.06))
            top = y - ry * .42; q = c.lump(z=z, tex=grit, paint=(lambda a, v: MOSS if v < top + noise(a / 3.4, 1, seed) * ry * .5 else None) if moss else None); q.slab(ramp, pts, rise=min(rx, ry) * .55); return q
        def rune(x, y, big=1): k = 2 * big; [c.dots.append((round(X_), round(Y_), '4ad8f0' if not down else '3a5a70', a, b_)) for X_, Y_, a, b_ in ((x, y, k, k * 3), (x - k, y, k, k), (x + k, y + k * 2, k, k))]
        if down:
            for x, y, rx, ry, z, ms, t in ((16, 41, 12, 9, 0, True, 10), (34, 36, 15, 14, 2, True, 40), (56, 38, 17, 12, 6, False, 0), (76, 34, 16, 15, 3, True, 25), (100, 42, 13, 9, 1, False, 15), (44, 47, 9, 5, 12, False, 30), (88, 47, 9, 5, 12, True, 0), (6, 48, 5, 3.6, 8, False, 0), (112, 48, 4.6, 3.4, 8, False, 0)): rock(x, g - 52 + y, rx, ry, z, ms, t, seed=x)
            rock(66, g - 14, 12, 10, 20, True, 12, seed=2); look(c, 60, g - 16, pose, 2); look(c, 69, g - 15, pose, 2, far=True); c.fire(); return m, g + 1
        for near, x in ((0, m + 14), (1, m - 14)): d = step * (1 if near else -1); lift = 2 if d > 0 else 0; z = 6 if near else -8; rock(x, Y(74), 9.6, 9, z, seed=x); rock(x + d, g - 8 - lift, 12, 8.4, z + 3, near, seed=x + 1); [c.lump(z=z + 7, tex=grit).ball(ROCK, x + d - 6 + i * 6.4, g - 3 - lift, 3.4, 2.8) for i in range(3)]
        if hurt: c.pose(-11, m, Y(74), -3, 0)
        away = 6 if hurt else 0
        if pose in ACTS: c.pose({'roar': -3, 'ready': -7, 'strike': 11}[pose], m, Y(78), {'roar': 0, 'ready': -2, 'strike': 4}[pose], 0)
        if pose in ACTS:
            for d, z in ((1, -4), (-1, 14)):
                el, fist = {'roar': ((d * 40, 38), (d * 46, 20)), 'ready': ((d * 31, 18), (d * 19 + 3, 2)), 'strike': ((34 + d * 5, 44), (52 + d * 7, 66))}[pose]
                rock(m + d * 27, Y(38), 12.6, 11, z + 4, True, seed=d + 3); rock(m + el[0], Y(el[1]), 8, 8.6, z + (20 if pose == 'strike' else 0), seed=d + 5); rock(m + fist[0], Y(fist[1]), 11.6, 11, z + (30 if pose == 'strike' else 12), seed=d + 7); [c.lump(z=z + (40 if pose == 'strike' else 22), tex=grit).ball(ROCK, m + fist[0] - 6 + i * 6, Y(fist[1] + (6 if pose == 'strike' else -5)), 3.8, 3.8) for i in range(3)]; rune(m + d * 27, Y(38))
        else:
          for d, z in ((1, -4), (-1, 14)): s = step * d * .5; rock(m + d * 27, Y(38) - away * .4, 12.6, 11, z + 4, True, seed=d + 3); rock(m + d * (34 + away * .6), Y(55 + s) - away * 2.4, 8, 8.6, z, seed=d + 5); rock(m + d * (35 + away), Y(70 + s) - away * 4.6, 11, 10.4, z + 5, seed=d + 7); [c.lump(z=z + 13, tex=grit).ball(ROCK, m + d * (35 + away) - 6 + i * 6, Y(77 + s) - away * 4.6, 3.6, 3.8) for i in range(3)]; rune(m + d * 27, Y(38) - away * .4)
        rock(m, Y(62), 14, 10, 1, seed=11); rock(m, Y(44), 22, 17, 5, True, seed=12); rock(m + 1, Y(48), 11, 9, 16, seed=13); core = c.lump(z=24, gloss=1.4); core.slab(RUNE, [(m + 1, Y(40)), (m + 7, Y(48)), (m + 1, Y(57)), (m - 5, Y(48))], rise=3.4); [c.line([(m + 1, Y(48)), (m + 1 + a, Y(48 + e))], '2aa0c0', 1) for a, e in ((-13, -7), (14, -6), (-11, 9), (13, 9))]
        for x, v, n, t in ((m - 29, 27, 9, -14), (m - 23, 29, 6, 10), (m + 28, 27, 8, 12), (m + 33, 31, 5, 26)): c.lump(z=2, gloss=1).slab(RUNE, [(x - 2.6, Y(v + 4)), (x + math.sin(math.radians(t)) * n - 1, Y(v - n)), (x + 3, Y(v + 4))], rise=1.8)
        rock(m + 1, Y(20), 13, 11, 18, True, seed=21); rock(m + 3, Y(27), 10, 5.4, 24, seed=22); b_ = c.lump(z=28, tex=grit); b_.slab(ROCK, [(m - 10, Y(16)), (m + 14, Y(16)), (m + 13, Y(20)), (m + 3, Y(21)), (m - 9, Y(20))], rise=2)
        look(c, m - 5, Y(20), pose, 2, '4ad8f0') if not alive(pose) else [c.mark(x, round(Y(20)), '0e2a3a', wd, 5) or c.mark(x, round(Y(21)), '4ad8f0', wd, 3) or c.mark(x + 1, round(Y(21)), 'ffffff', 2, 2) for x, wd in ((m - 6, 7), (m + 5, 6))]
        if not alive(pose): look(c, m + 6, Y(20), pose, 2, far=True)
        if pose in ('roar', 'strike'): c.mark(m - 3, round(Y(26)), '141826', 13, 7); [c.mark(m - 1 + i * 4, round(Y(26)), 'abb4b8', 2, 2) for i in range(3)]; c.mark(m, round(Y(31)), '4ad8f0', 7, 2)
        elif hurt: c.mark(m, round(Y(27)), '141826', 8, 5); c.pose(0, 0, 0); stars(c, 110, 12, 2); [c.dots.append((x, y, col, 4, 3)) for x, y, col in ((10, 20, '808a9a'), (100, 34, '5a627a'), (20, 8, 'abb4b8'))]
        else: c.mark(m - 2, round(Y(28)), '1e2236', 11, 2); [c.mark(m + i * 3, round(Y(28)), 'abb4b8', 1, 2) for i in range(3)]
        if pose == 'strike':
            c.pose(0, 0, 0); hit = m + 66; dust(c, hit, g - 3, 26, 2); [c.lump(z=44, gloss=1.4).slab(RUNE, [(hit + a - 4, g), (hit + a + t, g - n), (hit + a + 4, g)], rise=2) for a, n, t in ((-22, 14, -7), (-9, 22, -3), (6, 25, 3), (20, 16, 8))]; [c.dots.append((round(hit + a), round(g - e), col, 4, 3)) for a, e, col in ((-26, 28, '808a9a'), (24, 34, 'abb4b8'), (2, 42, '5a627a'), (30, 18, '808a9a'))]; lamp(hit, g - 10, 110, 'c')
        c.fire(); lamp(m + 1, Y(48), 70 if pose not in ACTS else 110, 'c'); lamp(m + 1, Y(21), 36, 'c'); return m, g + 1
    cast(name, draw)


def entrance():
    """What a raid boss comes out of: a rift turning on the ground, a burst of smoke, and the dust its roar throws up."""
    for f in range(4):
        begin(84, 40); x, y = 42, 21
        for k, col in ((1, '1a0a34'), (.9, '3a1470'), (.78, '6a24b0'), (.64, '2a0e54'), (.5, '10061f')): kit.d.ellipse((x - 40 * k, y - 18 * k, x + 40 * k, y + 18 * k), fill='#' + col)
        for arm in range(4):
            for i in range(26): a = arm * math.pi / 2 + f * math.pi / 8 + i * .13; r = 1 - i * .034; X, Y = x + math.cos(a) * 38 * r, y + math.sin(a) * 17 * r; b(round(X) - 1, round(Y), 3 if i < 12 else 2, 2 if i < 8 else 1, ('ff8af0', 'c04aff', '8a34e0')[min(2, i // 7)])
        for i in range(7): a = i * .9 + f * .5; b(round(x + math.cos(a) * 34), round(y + math.sin(a) * 14 - 3 - (i * 3 + f * 3) % 9), 1, 2, 'f0b8ff')
        lamp(x, y, 90, 'v'); keep(f'boss_rift-{f}', x, y)
    SMOKE = ['0e0620', '241046', '442078', '6e3cae', 'a472e0', 'e0c4ff']
    for f, (tall, wide, full) in enumerate(((40, 30, 1), (80, 40, 1), (96, 46, .8), (90, 52, .5), (76, 56, .28))):
        c = Clay(150, 116); g = 110; q = c.lump(tex=fur(.7, 80, 6, 4)); r = random.Random(f + 3)
        for i in range(48):
            e = i / 47; a = r.uniform(-1, 1) * wide * (.55 + .45 * math.sin(e * 3)); rad = (12 - e * 5) * (.6 + full * .5)
            if r.random() < .3 + full: q.ball(SMOKE, 75 + a, g - 6 - e * tall, rad, rad * .9)
        c.fire(); keep(f'boss_burst-{f}', 75, g)
    for f in range(4):
        c = Clay(150, 56); r = random.Random(9)
        for i in range(18): a = i * math.pi / 9 + r.uniform(-.1, .1); k = 26 + f * 13; rad = (6.4, 7, 5, 2.8)[f] * r.uniform(.7, 1.1); c.lump(z=math.sin(a) * 10, tex=fur(.5, 40, 4, 3)).ball(['6a5040', '9a7a5c', 'c8a880', 'e4cca4', 'f6e8c8', 'fffaea'], 75 + math.cos(a) * k, 34 + math.sin(a) * k * .34 - f * 1.6, rad, rad * .8)
        c.fire(); keep(f'boss_dust-{f}', 75, 34)


def make_monsters(): small_monsters(); bosses(); entrance()
