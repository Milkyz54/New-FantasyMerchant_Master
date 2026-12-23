"""Animals of the farm, the woods and the shore: rounded, soft-lit and without outlines. Feet on the pivot, facing right.

Every walker has four frames: 0 and 1 breathing, 2 and 3 stepping."""
from kit import *
from clay import *
import kit

CREAM = ['6a4658', 'a47c84', 'd6b8a4', 'f4e4ca', 'fff6e2', 'ffffff']; SNOW = ['54507c', '8f8cba', 'c6c2e0', 'eeeaf6', 'ffffff', 'ffffff']; CHESTNUT = ['3a1420', '6e2620', '9a4024', 'c0602c', 'e08a42', 'ffc27a']
PINK = ['7a2c48', 'b85a6c', 'e28c8a', 'fab8a8', 'ffd8c8', 'fff2ea']; ORANGE = ['6a1a28', 'b8341e', 'e86c1c', 'fb9c30', 'ffc656', 'ffe99c']; COAL = ['120c1c', '2a2038', '453a58', '665a7a', '9084a2', 'c0b6cc']
GREY = ['26283e', '4a5068', '747e94', 'a0acba', 'ccd6da', 'f2f8f6']; SAND = ['4a2a30', '7e523e', 'b08256', 'd8ac74', 'f2d29a', 'fff0c8']; HORN = ['4a3434', '806850', 'b8a07c', 'e0d0a6', 'f8efd0', 'ffffff']
RED = ['5a0c24', '961a2a', 'cc2c30', 'ee4e40', 'ff8462', 'ffc0a0']; YELLOW = ['6a3010', 'a85c14', 'dc9420', 'fcc438', 'ffe26c', 'fff8ba']; INK = '1c1226'

IDLE, WALK = (0, 1), (2, 3)


def eye(c, x, y, big=False, iris=None, shut=False, col=INK):
    """A bright dark eye with a glint; shut it is a small smile."""
    if shut: c.mark(x - 1, y + 1, col, 3, 1); c.mark(x - 1, y, col); c.mark(x + 1, y, col); return
    w, h = (3, 4) if big else (2, 3); c.mark(x, y, col, w, h)
    if iris: c.mark(x + (1 if big else 0), y + h - 2, iris, w - 1, 1)
    c.mark(x, y, 'ffffff')


def legs4(c, g, hip, chest, belly, r, foot, coat, hoof, f, near, far, sock=None, spread=3):
    """Two legs a side, stepping crosswise. near and far are the x of (hind, front)."""
    step = {0: (0, 0), 1: (0, 0), 2: (spread, -spread), 3: (-spread, spread)}[f]
    for side, xs, d, z in (('far', far, -1, -6), ('near', near, 1, 5)):
        for i, x in enumerate(xs):
            s = step[i] * d; lift = 1.6 if (f in WALK and s > 0) else 0; k = c.lump(z=z); knee = -.8 if i == 0 else .5; top = (hip if i == 0 else chest)
            k.limb(coat, (x, g - top, r * (1.25 if i == 0 else 1.1)), (x + s * .45 + knee, g - top * .5 - lift * .5, r * .82), (x + s, g - 2.6 - lift, foot)); k.ball(sock or coat, x + s + .2, g - 2.8 - lift, foot + .15, 2.4); h = c.lump(z=z + .6); h.ball(hoof, x + s + .5, g - 1 - lift, foot + .5, 1.5)


def farm_animals():
    for f in range(4):
        up = f % 2 * .7; walk = f in WALK
        # ---- cow: cream with chestnut patches, pink nose, a bell
        c = Clay(58, 46); g = 43; shade(28, g, 20, 2.6); y = up
        spots = lambda x, v: CHESTNUT if ((x - 17) / 6.5) ** 2 + ((v - 19) / 5.6) ** 2 < 1 or ((x - 29) / 4.6) ** 2 + ((v - 27) / 4) ** 2 < 1 or ((x - 35) / 4.4) ** 2 + ((v - 17) / 5) ** 2 < 1 else None
        legs4(c, g, 17, 16, 0, 3.1, 2.1, CREAM, COAL, f, (14, 34), (19, 38)); t = c.lump(z=-3); t.limb(CREAM, (10, 17 + y, 1.6), (6.4, 22 + y, 1.2), (5.6 - up, 29 + y, 1.1)); t.ball(CHESTNUT, 5.4 - up, 31 + y, 2.1, 3.2)
        b_ = c.lump(paint=spots, tex=fur(.35, 10)); b_.ball(CREAM, 18, 22 + y, 9.6, 8.6); b_.ball(CREAM, 27, 23 + y, 11, 8.8); b_.ball(CREAM, 35, 21.5 + y, 8, 8.4); b_.ball(CREAM, 40, 18 + y, 5.5, 6.4, z=1); u = c.lump(z=-1); u.ball(PINK, 22, 31 + y, 4.4, 2.8)
        for x, a in ((38.4, -150), (52.6, -24)): e = c.lump(z=7 if x < 45 else 3); e.ball(CHESTNUT, x, 13.4 + y, 3.6, 2.1, a=a + 180 if x < 45 else a)
        for x, d in ((41.6, -1), (49.6, 1)): h = c.lump(z=8); h.limb(HORN, (x, 9 + y, 1.4), (x + d * 1.8, 6 + y, 1.1), (x + d * 1.4, 3.6 + y, .7))
        h = c.lump(z=10, paint=lambda x, v: CREAM if abs(x - 46.4) < 2 else None, tex=fur(.3, 80)); h.ball(CHESTNUT, 45.6, 13.6 + y, 7, 6.6); h.ball(CHESTNUT, 46.4, 17 + y, 5.4, 5.4)
        m = c.lump(z=15); m.ball(PINK, 47, 20.4 + y, 5.8, 3.8); c.mark(44, round(20 + y), '9a3c54', 1, 2); c.mark(50, round(20 + y), '9a3c54', 1, 2); c.mark(45, round(23 + y), 'c4606c', 4)
        for x in (41, 49): eye(c, x, round(12.6 + y), shut=f == 1)
        w = c.lump(z=12); w.ball(YELLOW, 43, 28 + y, 2.2, 2.4); c.mark(43, round(29 + y), '7a3c10'); c.fire(); keep(f'animal_cow-{f}', 27, g + 1)
        # ---- buffalo
        c = Clay(60, 46); g = 43; shade(28, g, 21, 2.6); legs4(c, g, 17, 16, 0, 3.6, 2.5, COAL, ['0a0610', '1a1220', '2a2032', '3a2e44', '52465c', '6a5e74'], f, (14, 34), (19, 38)); t = c.lump(z=-3); t.limb(COAL, (9, 17 + y, 1.6), (5.6, 23 + y, 1.1), (5.4 - up, 31 + y, 1.6))
        b_ = c.lump(tex=fur(.5, 14, 4.5, 1.6)); b_.ball(COAL, 17, 22.5 + y, 9.6, 8.8); b_.ball(COAL, 28, 22 + y, 11, 9.6); b_.ball(COAL, 36, 19.5 + y, 9, 9.6)
        for d, x in ((-1, 41), (1, 50)): h = c.lump(z=12); h.limb(HORN, (x, 12 + y, 2.4), (x + d * 6, 10.4 + y, 2.1), (x + d * 9, 5 + y, 1.4), (x + d * 6.6, 1.6 + y, .7))
        h = c.lump(z=11, tex=fur(.4, 80)); h.ball(COAL, 45.6, 16 + y, 6.8, 6.6); h.ball(COAL, 46.2, 20 + y, 5, 5.2); m = c.lump(z=16); m.ball(GREY, 46.6, 23.4 + y, 5, 3.4); c.mark(44, round(23 + y), INK, 1, 2); c.mark(49, round(23 + y), INK, 1, 2)
        for x in (42, 49): eye(c, x, round(15 + y), shut=f == 1, col='0a0612')
        c.fire(); keep(f'animal_buffalo-{f}', 27, g + 1)
        # ---- goat
        c = Clay(46, 48); g = 45; shade(21, g, 14, 2.2); legs4(c, g, 16, 16, 0, 2.3, 1.5, CREAM, COAL, f, (12, 24), (15, 27)); t = c.lump(z=2); t.limb(CREAM, (8, 22 + y, 2), (5, 18 + y, 1.2))
        b_ = c.lump(tex=fur(.55, 60, 4, 1.5), paint=lambda x, v: SAND if x < 15 and v < 27 + noise(x / 2, v) * 3 else None); b_.ball(CREAM, 14, 26 + y, 7.4, 6.8); b_.ball(CREAM, 22, 26 + y, 7.6, 6.8); b_.limb(CREAM, (26, 23 + y, 5), (30, 16 + y, 4))
        for a in (0, 5): h = c.lump(z=9 - a); h.limb(HORN, (30 + a, 10 + y, 1.6), (28 + a, 4 + y, 1.4), (24 + a, 2 + y, .8))
        for x, a in ((27, 205), (39, -20)): e = c.lump(z=6); e.ball(SAND, x, 14.5 + y, 3.4, 1.7, a=a)
        h = c.lump(z=8, tex=fur(.3, 80)); h.ball(CREAM, 33, 14 + y, 5.2, 5.4); h.ball(CREAM, 34, 18 + y, 3.6, 4); d = c.lump(z=6); d.limb(CREAM, (34, 22 + y, 1.8), (33.4, 27 + y, .5)); m = c.lump(z=12); m.ball(PINK, 34.6, 19 + y, 2.4, 1.7)
        for x in (30, 36): eye(c, x, round(13 + y), shut=f == 1)
        c.fire(); keep(f'animal_goat-{f}', 20, g + 1)
        # ---- sheep: a cloud with a dark friendly face
        c = Clay(46, 42); g = 39; shade(21, g, 15, 2.4); legs4(c, g, 12, 12, 0, 2, 1.6, COAL, ['0a0610', '1a1220', '2a2032', '3a2e44', '52465c', '6a5e74'], f, (13, 25), (17, 28)); w = c.lump(soft=.6)
        for a in range(13): q = a * .483; w.ball(SNOW, 20 + math.cos(q) * 10, 21 + y + math.sin(q) * 6.4, 4.8, 4.6, z=1)
        w.ball(SNOW, 20, 21 + y, 11, 8, z=2); [w.ball(SNOW, 20 + i, 19 + y + j, 4, 3.8, z=5) for i, j in ((-7, -2), (0, -4), (6, 0), (-3, 3), (3, 5), (-9, 4))]
        for x, a in ((28, 200), (41.4, -20)): e = c.lump(z=9); e.ball(COAL, x, 17.6 + y, 3.4, 1.8, a=a)
        h = c.lump(z=11); h.ball(COAL, 34.6, 18 + y, 5.4, 5.8); h.ball(COAL, 35.4, 21.6 + y, 4, 3.8); k = c.lump(z=13, soft=.6); [k.ball(SNOW, 34 + i, 11.6 + y + abs(i) * .3, 3, 2.8) for i in (-3, 0, 3)]
        for x in (31, 37): c.mark(x, round(17 + y), 'ffffff', 2, 3 if f != 1 else 1); c.mark(x + 1, round(17 + y), INK, 1, 3 if f != 1 else 1)
        c.mark(35, round(22 + y), 'e28c8a', 2); c.fire(); keep(f'animal_sheep-{f}', 20, g + 1)
        # ---- pig
        c = Clay(46, 36); g = 33; shade(21, g, 15, 2.4); legs4(c, g, 9, 9, 0, 2.7, 2, PINK, CHESTNUT, f, (12, 26), (16, 29), spread=2); t = c.lump(z=4); t.limb(PINK, (7, 16 + y, 1.2), (4, 14 + y, 1.1), (4.6, 11 + y, 1), (6.8, 12.4 + y, .8))
        b_ = c.lump(); b_.ball(PINK, 15, 19 + y, 9, 8.4); b_.ball(PINK, 23, 19 + y, 10, 8.6)
        for x, a in ((28.6, -115), (39, -65)): e = c.lump(z=11); e.slab(PINK, [(x - 3, 13 + y), (x + math.cos(math.radians(a)) * 6, 13 + y + math.sin(math.radians(a)) * 7), (x + 3, 12.6 + y)])
        h = c.lump(z=9); h.ball(PINK, 33.4, 17.6 + y, 7.4, 7); m = c.lump(z=16); m.ball(['7a2c48', 'b85a6c', 'd87c80', 'f0a09a', 'ffc4b6', 'ffe6dc'], 36, 20 + y, 3.8, 3); c.mark(35, round(20 + y), '8a3450', 1, 2); c.mark(38, round(20 + y), '8a3450', 1, 2); c.mark(28, round(20 + y), 'f28a92', 3, 2)
        for x in (31, 38): eye(c, x, round(15 + y), shut=f == 1)
        c.fire(); keep(f'animal_pig-{f}', 20, g + 1)
        # ---- horse
        c = Clay(64, 58); g = 55; shade(27, g, 19, 2.6); MANE = ['2a1020', '4e1e24', '7a3426', 'a4502e', 'cc7a42', 'eeb070']; legs4(c, g, 22, 22, 0, 3.1, 1.8, CHESTNUT, COAL, f, (15, 34), (19, 38), sock=SNOW, spread=4); t = c.lump(z=4, tex=fur(.8, 78, 7, 1.3)); t.limb(MANE, (10, 27 + y, 2), (5, 32 + y, 3), (4 - up, 41 + y, 3), (6 - up, 47 + y, .8))
        b_ = c.lump(tex=fur(.25, 5)); b_.ball(CHESTNUT, 17, 29 + y, 8.6, 8); b_.ball(CHESTNUT, 27, 30 + y, 10, 7.4); b_.ball(CHESTNUT, 35, 28 + y, 7.4, 8.4); b_.limb(CHESTNUT, (37, 25 + y, 6.6), (43, 14 + y, 4.6)); n = c.lump(z=5, tex=fur(.8, 65, 6, 1.3)); n.limb(MANE, (33, 24 + y, 2.4), (36, 15 + y, 3.4), (41, 7 + y, 3))
        for x, z in ((44.6, 5), (48.4, 1)): e = c.lump(z=z); e.slab(CHESTNUT, [(x - 2, 8 + y), (x, 1.6 + y), (x + 2.2, 8 + y)])
        h = c.lump(z=6, paint=lambda x, v: SNOW if abs((x - 49) - (v - y - 12) * .5) < 1.3 and v < 19 + y else None); h.ball(CHESTNUT, 46, 11.6 + y, 5.4, 5.2); h.limb(CHESTNUT, (47, 12.6 + y, 4.6), (54, 19 + y, 3.4)); m = c.lump(z=8); m.ball(PINK, 55.4, 20 + y, 2.8, 2.6); c.mark(56, round(19 + y), '8a3450'); eye(c, 47, round(10 + y), shut=f == 1); fl = c.lump(z=12, tex=fur(.7, 60, 5, 1.2)); fl.limb(MANE, (43, 5 + y, 2.2), (47, 7 + y, 1.6), (49, 11 + y, .5)); c.fire(); keep(f'animal_horse-{f}', 26, g + 1)


def pets():
    for f in range(4):
        y = f % 2 * .7; wag = (f % 2) * 2 - 1
        # ---- corgi: long low body, big ears, white bib, tongue out
        c = Clay(50, 40); g = 37; shade(23, g, 15, 2.2); bib = lambda x, v: CREAM if (x > 26 and x + v * .55 > 42.6) or v > 30.4 + y + noise(x / 2, 3) * 1.4 else None
        legs4(c, g, 7, 7, 0, 2.9, 2.1, CREAM, CREAM, f, (12, 27), (16, 30), spread=2.6); t = c.lump(z=3, tex=fur(.7, -70, 4), paint=lambda x, v: CREAM if v < 14.6 + y or x < 4.4 else None); t.ball(ORANGE, 7.6 + wag * .4, 20 + y, 3.8, 5, a=-16); t.ball(ORANGE, 6.4 + wag, 15.6 + y, 3.4, 4, a=-8)
        b_ = c.lump(paint=bib, tex=fur(.55, 10, 5, 1.8)); b_.ball(ORANGE, 13.6, 26.4 + y, 7.6, 6.8); b_.ball(ORANGE, 21, 27 + y, 9.4, 6.4); b_.ball(ORANGE, 28.6, 24.6 + y, 6.8, 8)
        for x, z in ((29.6, 9), (40, 4)): e = c.lump(z=z, paint=(lambda q: lambda a, v: PINK if abs(a - q) < 1.3 and v > 5.4 + y else None)(x)); e.slab(ORANGE, [(x - 3.6, 11.6 + y), (x - (1.6 if x < 35 else -1), 1 + y), (x + 1.4, 2.6 + y), (x + 3.4, 11.4 + y)], rise=2.4)
        h = c.lump(z=10, tex=fur(.35, 20), paint=lambda x, v: CREAM if v > 17.4 + y or abs(x - 38) < 1.4 + max(0, v - 11 - y) * .3 else None); h.ball(ORANGE, 34.4, 14.8 + y, 8.2, 7); h.ball(ORANGE, 35, 18 + y, 7.4, 4.8); m = c.lump(z=15); m.ball(CREAM, 39.6, 18.8 + y, 4.6, 3.2)
        c.mark(40, round(16.6 + y), '2a1220', 3, 2); c.mark(40, round(16.6 + y), 'a08098'); c.mark(37, round(20.4 + y), '7a2030', 6, 1); c.mark(39, round(21.4 + y), 'f0587a', 3, 2 + (f % 2))
        for x in (32, 42): eye(c, x, round(11.6 + y), x < 36)
        c.fire(); keep(f'animal_dog-{f}', 22, g + 1)
        # ---- calico cat with a ribbon
        c = Clay(42, 42); g = 39; shade(19, g, 11, 2.1); coat = lambda x, v: SNOW if v > 29 + y or x > 25 + math.sin(v * .8) else COAL if ((x - 13) / 3.6) ** 2 + ((v - 23 - y) / 3) ** 2 < 1 else None
        legs4(c, g, 11, 11, 0, 2.2, 1.6, SNOW, SNOW, f, (12, 23), (15, 26), spread=2.6); t = c.lump(z=3); t.limb(ORANGE, (9, 25 + y, 2.4), (4.6, 20 + y, 2.1), (4.6 + wag * .6, 12 + y, 2), (7 + wag, 8 + y, 1.8)); t.ball(COAL, 7.2 + wag, 7.6 + y, 2, 2)
        b_ = c.lump(paint=coat, tex=fur(.4, 12)); b_.ball(ORANGE, 14, 26.6 + y, 6.4, 5.6); b_.ball(ORANGE, 20, 26.6 + y, 7, 5.4); b_.ball(ORANGE, 25, 24.6 + y, 5, 6)
        for x, r in ((22.4, COAL), (33.6, ORANGE)): e = c.lump(z=9, paint=(lambda q: lambda a, v: PINK if abs(a - q) < 1.2 and v > 7.6 + y else None)(x)); e.slab(r, [(x - 3.4, 12 + y), (x + (-1.4 if x < 28 else 1.4), 3.6 + y), (x + 3.2, 11.6 + y)], rise=2.2)
        h = c.lump(z=10, tex=fur(.25, 0), paint=lambda x, v: SNOW if v > 17.4 + y or abs(x - 29 + (v - 13) * .1) < 1.6 + max(0, v - 13 - y) * .5 else COAL if x < 25.5 and v < 13.4 + y else None); h.ball(ORANGE, 28, 15.4 + y, 8, 6.6); h.ball(ORANGE, 28.6, 18 + y, 6.4, 4.2)
        r = c.lump(z=9); r.ball(RED, 27, 24 + y, 4.6, 1.8); r.ball(RED, 29.6, 25.4 + y, 1.6, 1.8, z=3); c.mark(29, round(25.6 + y), 'ffd84a', 2, 2)
        for x in (24, 31): eye(c, x, round(13.4 + y), True, '58c88a')
        c.mark(28, round(18 + y), 'f0708a', 2); c.mark(27, round(19.6 + y), '8a4a5a'); c.mark(30, round(19.6 + y), '8a4a5a'); c.fire(); keep(f'animal_cat-{f}', 18, g + 1)
        # ---- lop rabbit, and a wild brown one
        for name, coat, low in (('animal_rabbit', SNOW, PINK), ('wild_rabbit', SAND, CREAM)):
            c = Clay(32, 40); g = 37; hop = 3 if f == 3 else 0; shade(14, g, 8 - hop * .5, 2); q = y - hop; t = c.lump(z=2); t.ball(SNOW, 5, 29 + q, 3, 3)
            for z, x in ((-4, 10), (4, 8.6)): k = c.lump(z=z); k.ball(coat, x, 32 + q, 4.4, 4); k.ball(low if coat is SAND else coat, x + 2 + (2 if f in WALK else 0), 35.4 + q, 3.6, 1.6)
            b_ = c.lump(tex=fur(.45, 30, 4), paint=(lambda x, v: CREAM if v > 32 + q else None) if coat is SAND else None); b_.ball(coat, 11, 29.4 + q, 6.4, 6.2); b_.ball(coat, 15.4, 29 + q, 5, 5.6); [c.lump(z=z).limb(coat, (x, 31 + q, 1.8), (x + 1.4, 35.6 + q, 1.6)) for z, x in ((-3, 19), (5, 17))]
            for x, z, a in ((17, 9, -2.6), (23, 5, 2.2)): e = c.lump(z=z, paint=(lambda X, A: lambda u, v: PINK if abs(u - X - (17 - v + q) * A / 13) < .9 and v < 16 + q else None)(x, a)); e.limb(coat, (x, 17 + q, 2.2), (x + a * .6, 10 + q, 2.6), (x + a + (f % 2) * .5, 4 + q, 1.4))
            h = c.lump(z=8, tex=fur(.3, 20), paint=(lambda u, v: CREAM if v > 23.6 + q else None) if coat is SAND else None); h.ball(coat, 20.4, 21 + q, 6.4, 5.8)
            for x in (17, 23): eye(c, x, round(19 + q), True, 'c85a7a' if coat is SNOW else None)
            c.mark(21, round(23 + q), 'f0708a', 2); c.mark(16, round(23.4 + q), 'ffb0b0', 2); c.mark(25, round(23.4 + q), 'ffb0b0'); c.fire(); keep(f'{name}-{f}', 14, g + 1)


def birds():
    for f in range(4):
        y = f % 2 * .7
        # ---- white hen
        c = Clay(34, 38); g = 35; shade(15, g, 9, 2)
        for i, x in enumerate((13, 18)): s = (0, 0, 2, -2)[f] * (1 if i else -1); k = c.lump(z=-3 + i * 4); k.limb(YELLOW, (x, 27, 1), (x + s, 33.4, .9)); [k.limb(YELLOW, (x + s, 34, .8), (x + s + a, 34.4, .7)) for a in (-2, 3)]
        t = c.lump(z=1, tex=fur(.7, -60, 6, 1.5)); [t.limb(SNOW, (8, 23 + y, 3), (3.4 + i * 2, 13 + i * -1.2 + y, 2.2), (2 + i * 2.4, 9.6 - i + y, .8)) for i in range(3)]
        b_ = c.lump(tex=fur(.3, 30)); b_.ball(CREAM, 14, 23 + y, 9, 7.4); b_.limb(CREAM, (19, 21 + y, 6), (22, 13 + y, 4.4)); w = c.lump(z=8, tex=lambda x, v: .7 * math.sin(x * 1.5 - v * .7)); w.ball(CREAM, 12, 22.4 + y, 6, 4, a=12)
        k = c.lump(z=7, soft=.4); [k.ball(RED, 18.6 + i * 2.5, 7.2 + y - (1.4 if i == 1 else .4 if i == 2 else 0), 1.9, 2.5) for i in range(4)]; h = c.lump(z=5); h.ball(CREAM, 22.4, 12 + y, 4.6, 4.4); r = c.lump(z=9); r.ball(RED, 24.4, 12.4 + y, 2.4, 2.2); r.ball(RED, 26, 17 + y, 1.5, 2.4); p_ = c.lump(z=10); p_.slab(YELLOW, [(26, 10.6 + y), (31.6, 13 + y), (26, 15 + y)]); eye(c, 23, round(10.6 + y), shut=f == 1); c.fire(); keep(f'animal_chicken-{f}', 15, g + 1)
        # ---- honey bee
        c = Clay(30, 30); g = 27; v = 14 - (f % 2) * 1.4; shade(14, g, 5, 1)
        for x, a in ((10, -28), (15, 24)): w = c.lump(z=-1 if x > 12 else 6); w.ball(['7aa0c8', 'a4cce4', 'c8e8f4', 'e6f8fc', 'ffffff', 'ffffff'], x, v - 8, 3.4, 5.4 - (f % 2) * 1.8, a=a)
        b_ = c.lump(z=2, paint=lambda x, e: COAL if 6 < x < 8.6 or 11.4 < x < 14 else None, tex=fur(.5, 80, 3, 1.4)); b_.ball(YELLOW, 10.6, v, 7.6, 6); s = c.lump(); s.limb(COAL, (3.4, v, 1.4), (.8, v + .6, .5)); h = c.lump(z=6); h.ball(YELLOW, 19.6, v - .4, 5.4, 5.2); [c.line([(x, v - 5), (x + 2, v - 9)], '3a2030') for x in (18, 22)]; [c.mark(x + 2, round(v - 10), 'fcc438', 2, 2) for x in (18, 22)]
        for x in (18, 23): eye(c, x, round(v - 2), True)
        c.mark(16, round(v + 2), 'ff9a80', 2); c.mark(21, round(v + 2), '7a3010', 2); c.fire(); keep(f'animal_bee-{f}', 13, g + 1)
def forest_animals():
    RUST = ['4e1420', '8a2c20', 'bc4c22', 'e07428', 'f8a444', 'ffd88a']; FAWN = ['4a2226', '824028', 'b0642e', 'd48c42', 'f0b868', 'ffe2a0']; BLUE = ['16265a', '2450a0', '3a80d4', '5cb0f0', '98dcfc', 'e0fcff']
    for f in range(4):
        y = f % 2 * .7; wag = (f % 2) * 2 - 1
        # ---- red fox with a great brush of a tail
        c = Clay(56, 42); g = 39; shade(29, g, 14, 2.2); legs4(c, g, 13, 13, 0, 2.5, 1.5, ORANGE, COAL, f, (21, 34), (24, 37), sock=COAL, spread=3.4)
        t = c.lump(z=5, tex=fur(.95, -48, 6, 1.7), paint=lambda x, v: SNOW if v < 13 + y + noise(x / 2.2, 1) * 5 else None); t.limb(ORANGE, (19, 25 + y, 3), (12, 27 + y, 5), (8 + wag * .5, 20 + y, 6), (8 + wag, 12 + y, 5), (11 + wag * 1.4, 5 + y, 1.4))
        b_ = c.lump(tex=fur(.6, 14, 5, 1.8), paint=lambda x, v: SNOW if x + v * .5 > 49.4 else None); b_.ball(ORANGE, 22, 24 + y, 6.6, 6.2); b_.ball(ORANGE, 28, 24.4 + y, 7.4, 5.8); b_.ball(ORANGE, 34.6, 22.6 + y, 5.8, 7)
        for x, z, d in ((33, 9, -1), (43, 4, 1)): e = c.lump(z=z, paint=(lambda q: lambda a, v: COAL if abs(a - q) < 1.1 and v > 5 + y else None)(x)); e.slab(ORANGE, [(x - 3, 11 + y), (x + d * 1.6, 1.4 + y), (x + 3, 11 + y)], rise=2.2)
        h = c.lump(z=10, tex=fur(.4, 25), paint=lambda x, v: SNOW if v > 15.4 + y + abs(x - 39.6) * -.12 else None); h.ball(ORANGE, 38, 13.6 + y, 7.4, 5.8); h.tuft(ORANGE, 33, 17 + y, 4.4, 145, 2); m = c.lump(z=14); m.limb(SNOW, (40.6, 16.4 + y, 3), (45, 18 + y, 1.7)); c.mark(45, round(16.6 + y), INK, 2, 2)
        for x in (36, 42): eye(c, x, round(12 + y), shut=f == 1); 
        c.fire(); keep(f'wild_fox-{f}', 29, g + 1)
        # ---- stag of the winter wood
        c = Clay(56, 66); g = 63; shade(25, g, 15, 2.4); legs4(c, g, 23, 23, 0, 2.7, 1.5, FAWN, COAL, f, (15, 30), (18, 33), sock=CHESTNUT, spread=4); t = c.lump(z=2); t.ball(SNOW, 8.4, 33 + y, 2.6, 4, a=20)
        dapple = lambda x, v: CREAM if v > 42.6 + y or (v < 37 + y and x < 28 and (int(x / 4) * 3 + int((v - y) / 3) * 5) % 7 == 0 and x % 4 < 2 and (v - y) % 3 < 2) else None
        b_ = c.lump(tex=fur(.35, 8), paint=dapple); b_.ball(FAWN, 16, 36.6 + y, 7.6, 7); b_.ball(FAWN, 24, 37.4 + y, 8.6, 6.4); b_.ball(FAWN, 31, 35.4 + y, 6.6, 7.4); n = c.lump(z=2, tex=fur(.6, 70), paint=lambda x, v: CREAM if x > 35.6 + (v - 30) * -.3 and v > 24 + y else None); n.limb(FAWN, (32.6, 33 + y, 5.4), (37, 24 + y, 3.8))
        for d, z, x in ((-1, 6, 37), (1, 3, 43)): a = c.lump(z=z); a.limb(HORN, (x, 15 + y, 1.4), (x + d * 3, 9 + y, 1.2), (x + d * 3.6, 2 + y, .8)); a.limb(HORN, (x + d * 2.4, 10 + y, 1.1), (x + d * 7, 6.6 + y, .7)); a.limb(HORN, (x + d * 1, 13 + y, 1), (x + d * -1.4 + 1, 7 + y, .6))
        for x, a in ((33.4, 200), (47, -20)): e = c.lump(z=5); e.ball(FAWN, x, 17.4 + y, 4, 2, a=a); e.ball(PINK, x, 17.8 + y, 2.2, .9, z=1.6, a=a)
        h = c.lump(z=8, paint=lambda x, v: CREAM if v > 22.6 + y else None); h.ball(FAWN, 40, 18.4 + y, 5.4, 5.2); m = c.lump(z=11); m.ball(CREAM, 42.4, 23 + y, 3.4, 2.7); c.mark(43, round(21.4 + y), INK, 3, 2)
        for x in (38, 44): eye(c, x, round(17 + y), shut=f == 1)
        c.fire(); keep(f'deer-{f}', 24, g + 1)
        # ---- red squirrel holding a nut
        c = Clay(36, 38); g = 35; hop = 2.4 if f == 3 else 0; q = y - hop; shade(17, g, 9, 2); t = c.lump(z=-2, tex=fur(.95, -70, 6, 1.6)); t.limb(RUST, (13, 30 + q, 3), (7, 25 + q, 5), (6.6 + wag * .4, 15 + q, 6), (11 + wag * .6, 7 + q, 5), (16 + wag * .6, 9 + q, 2)); 
        for z, x in ((-1, 19), (4, 16.4)): k = c.lump(z=z); k.ball(RUST, x, 29 + q, 4, 4); k.ball(CHESTNUT, x + 3, 33.6 + q, 3, 1.3)
        b_ = c.lump(z=1, tex=fur(.45, 70), paint=lambda x, v: CREAM if x > 19.4 else None); b_.ball(RUST, 18, 25.4 + q, 5.6, 7)
        for x, z in ((18, 7), (24.6, 4)): e = c.lump(z=z); e.slab(RUST, [(x - 2, 13 + q), (x - .4, 5.4 + q), (x + 2.2, 12.6 + q)])
        h = c.lump(z=7, tex=fur(.3, 20), paint=lambda x, v: CREAM if v > 18.6 + q else None); h.ball(RUST, 21, 15.6 + q, 5.8, 5.2); n = c.lump(z=9); n.ball(CHESTNUT, 25.4, 25 + q, 2.6, 2.8); n.ball(SAND, 25.4, 23 + q, 2.8, 1.3, z=1); k = c.lump(z=11); k.limb(RUST, (19, 23 + q, 1.8), (23.4, 25.4 + q, 1.4))
        for x in (19, 24): eye(c, x, round(14 + q), x == 19)
        c.mark(22, round(18 + q), INK, 2, 1); c.fire(); keep(f'wild_squirrel-{f}', 17, g + 1)
    for f in range(2):
        # ---- blue songbird on the wing
        c = Clay(34, 28); g = 22; y = f; t = c.lump(z=-2); t.slab(BLUE, [(9, 13 + y), (1, 9 + y), (0, 13 + y), (3, 16 + y), (10, 16 + y)]); far = c.lump(z=-3); far.slab(BLUE, [(14, 11 + y), (22, 11 + y), (15, 2 + y) if f == 0 else (14, 21 + y)])
        b_ = c.lump(paint=lambda x, v: ['7a2c30', 'b85030', 'e87c38', 'fcae5c', 'ffd890', 'fff2cc'] if v > 14.6 + y and x > 10 else None); b_.ball(BLUE, 14, 13.6 + y, 7.4, 5); b_.ball(BLUE, 21.4, 10.4 + y, 5, 4.8); w = c.lump(z=6, tex=lambda x, v: .8 * math.sin(x * 1.7)); w.slab(BLUE, [(9, 11 + y), (18, 11 + y), (8, 0 + y)] if f == 0 else [(9, 12 + y), (18, 12 + y), (9, 23 + y)], rise=2.4)
        p_ = c.lump(z=5); p_.slab(YELLOW, [(25, 9 + y), (30, 11 + y), (25, 12.6 + y)]); eye(c, 22, round(8.6 + y)); c.fire(); keep(f'wild_bird-{f}', 14, g + 1)


def shore_animals():
    SEAL = ['1e2844', '364868', '546a8a', '7a90a8', 'a6bcc6', 'e0f0f0']
    for name, coat, k in (('seal', SEAL, 1), ('sealpup', SNOW, .7)):
        for f in range(6):                     # 0 1 basking, 2 3 shuffling, 4 5 clapping with the head up
            W, H = round(66 * k), round(48 * k); c = Clay(W, H); g = H - 3; X = lambda a: a * k; Y = lambda a: g - a * k; sway = f % 2; up = 7 if f > 3 else 2.5 * sway if f in WALK else sway * .8; hump = 3.4 if f == 2 else 0; shade(X(30), g, 25 * k, 2.6 * k)
            t = c.lump(z=2); [t.slab(coat, [(X(9), Y(5)), (X(1), Y(9 + a + sway * 1.4)), (X(0), Y(5 + a * .6 + sway)), (X(6), Y(2))], rise=1.8) for a in (0, 6)]
            spots = lambda x, v: -.9 if coat is SEAL and noise(x / 2.4, v / 2, 7) > .74 and v < Y(6) else 0
            b_ = c.lump(tex=spots, gloss=.7, paint=lambda x, v: SNOW if v > Y(5.4) or (x > X(38) and v > Y(20 + up) + (X(52) - x) * .7) else None); b_.limb(coat, (X(9), Y(5), 3.4 * k), (X(20), Y(9 + hump), 8 * k), (X(32), Y(10.4 + hump * .5), 9.8 * k), (X(42), Y(12 + up * .4), 9.4 * k), (X(47), Y(20 + up), 8.6 * k)); [b_.ball(coat, X(a), Y(5), 8 * k, 4.6 * k) for a in (22, 32)]
            h = c.lump(z=6 * k, gloss=.7, paint=lambda x, v: SNOW if v > Y(24.4 + up) else None); h.ball(coat, X(49.4), Y(26.4 + up), 10.2 * k, 8.6 * k); m = c.lump(z=13 * k); m.ball(SNOW, X(51), Y(23.6 + up), 3.6 * k, 2.9 * k); m.ball(SNOW, X(56), Y(23.6 + up), 3.4 * k, 2.8 * k)
            for z, x, d in ((-2, 48, 1), (9 * k, 37, -1)):
                fl = c.lump(z=z)
                if f > 3: fl.limb(coat, (X(x), Y(13), 3.4 * k), (X(x + 11 + d * (3 if f == 4 else 0)), Y(14 + d * (3 if f == 4 else .6)), 2.4 * k))
                else: fl.limb(coat, (X(x), Y(10), 3.6 * k), (X(x + 4 + (3 if f == 2 else 0)), Y(1.6), 2.2 * k), (X(x + 9 + (3 if f == 2 else 0)), Y(1.2), 1.6 * k))
            n = round(Y(26 + up)); c.mark(round(X(52)), n, INK, 3 if k == 1 else 2, 2); [eye(c, round(X(a)), round(Y(30 + up)), k == 1 or a < 50, shut=f == 1) for a in (44, 55)]; [c.mark(round(X(a)), round(Y(23.4 + up)), '8a90b0') for a in (49, 58)]; c.mark(round(X(53)), round(Y(21 + up)), '6a4a60', 2)
            if f > 3: c.mark(round(X(52)), round(Y(20 + up)), 'e86078', 3, 2)
            c.fire(); keep(f'{name}-{f}', round(X(30)), g + 1)
    for f in range(2):
        # ---- crab, sidling
        c = Clay(34, 26); g = 23; y = f * .8; shade(17, g, 11, 1.8)
        for d in (-1, 1):
            for i in range(3): k = c.lump(z=-2); a = 1.4 if (i + f) % 2 else 0; k.limb(RED, (17 + d * 6, 17 + y, 1.4), (17 + d * (9 + i * 1.4), 16 + i * 1.4 + y, 1.2), (17 + d * (10 + i * 1.2), 22 - a, .8))
            q = c.lump(z=4); q.limb(RED, (17 + d * 8, 14 + y, 1.6), (17 + d * 12, 10 + y - f, 1.6)); q.ball(RED, 17 + d * 12.4, 6 + y - f, 3.4, 3.6); q.slab(RED, [(17 + d * 10, 5 + y - f), (17 + d * 9.4, 0 + y - f), (17 + d * 12.4, 4 + y - f)]); q.slab(RED, [(17 + d * 13, 4 + y - f), (17 + d * 15.6, 0 + y - f), (17 + d * 15.6, 6 + y - f)])
        b_ = c.lump(z=2, gloss=1); b_.ball(RED, 17, 15.6 + y, 8.8, 5.6); s = c.lump(z=6); [s.limb(RED, (x, 11 + y, 1), (x, 8 + y, 1)) for x in (14, 20)]; [eye(c, x, round(6 + y), True) for x in (13, 19)]; c.mark(15, round(17 + y), '7a1428', 5, 1); [c.mark(x, round(16 + y), 'ffb8a0', 2, 1) for x in (11, 22)]; c.fire(); keep(f'crab-{f}', 17, g + 1)
        # ---- gull in the air, and one resting on a post
        c = Clay(52, 32); g = 26; y = f * 1.4; far = c.lump(z=-3); far.slab(GREY, [(24, 13 + y), (32, 13 + y), (38, 1 + y), (33, 3 + y)] if f == 0 else [(24, 14 + y), (32, 14 + y), (35, 25 + y)]); t = c.lump(z=-1); t.slab(SNOW, [(15, 13 + y), (7, 12 + y), (7, 17 + y), (15, 17 + y)])
        b_ = c.lump(); b_.ball(SNOW, 23, 15 + y, 10, 4.6); b_.ball(SNOW, 32.6, 11.8 + y, 4.6, 4.2); w = c.lump(z=6, paint=lambda x, v: COAL if x < 10 and f == 0 or v > 24 else None, tex=lambda x, v: .5 * math.sin(x * 1.2 + v * .4)); w.slab(GREY, [(17, 13 + y), (29, 13 + y), (15, 1 + y), (3, 0 + y)] if f == 0 else [(17, 14 + y), (29, 14 + y), (16, 28 + y), (12, 27 + y)], rise=2.6)
        p_ = c.lump(z=6); p_.slab(YELLOW, [(36, 10.4 + y), (43, 12.4 + y), (42, 14.4 + y), (36, 14 + y)]); eye(c, 33, round(10 + y)); c.fire(); keep(f'gull-{f}', 23, g)
        c = Clay(34, 32); g = 29; y = f * .7; shade(15, g, 7, 1.6); [c.line([(x, 22), (x, 28)], 'e8902c') or c.mark(x, 28, 'e8902c', 3, 1) for x in (13, 17)]; t = c.lump(z=-1); t.slab(COAL, [(9, 17 + y), (1, 20 + y), (2, 22 + y), (10, 21 + y)]); b_ = c.lump(); b_.ball(SNOW, 15, 18.6 + y, 7.8, 5.6); b_.limb(SNOW, (19, 16 + y, 4.4), (21.4, 9 + y, 4)); w = c.lump(z=6, tex=lambda x, v: .5 * math.sin(x * 1.1)); w.ball(GREY, 12, 18 + y, 7, 3.8, a=10)
        p_ = c.lump(z=6); p_.slab(YELLOW, [(24.4, 7.6 + y), (31, 9.6 + y), (30, 11.6 + y), (24.4, 11.2 + y)]); eye(c, 22, round(7.4 + y), shut=False); c.fire(); keep(f'gullstand-{f}', 15, g + 1)


def kappa():
    """The pool's river child: water dish, teal fringe, tortoise shell and a cucumber it will not share."""
    SKIN_ = ['1c4a3a', '2f7a44', '54a84e', '86d058', 'bcec7c', 'eeffc0']; SHELL = ['3a1c1c', '6a3a26', '9a6234', 'c88c48', 'eab86a', 'ffe2a0']; FRINGE_ = ['12343e', '1c5a5e', '2a8478', '46ae92', '80d6b0', 'c4f6d8']; WATER = ['1a5a7a', '2f8cb0', '4fc0dc', '86e8f4', 'd0fbff', 'ffffff']
    for f in range(4):
        c = Clay(46, 52); g = 49; y = f % 2 * .8; shade(21, g, 13, 2.4); s = {2: 2, 3: -2}.get(f, 0)
        sh = c.lump(z=-3, tex=lambda a, e: -1.3 if (round(a) + round(e)) % 8 == 0 or (round(a) - round(e)) % 8 == 0 else .2); sh.ball(SHELL, 14, 36 + y, 11.6, 11.4)
        for x, d, z in ((25, s, -1), (15, -s, 5)): k = c.lump(z=z); k.limb(SKIN_, (x, 42, 3.4), (x + d, g - 3, 2.6)); k.ball(SKIN_, x + d + 1.6, g - 1.8, 4.6, 2); [k.ball(YELLOW, x + d + 3 + i * 1.6, g - 1, .8, .7, z=2.4) for i in range(3)]
        b_ = c.lump(z=1, paint=lambda a, e: CREAM if ((a - 23.4) / 6) ** 2 + ((e - 37 - y) / 7) ** 2 < 1 else None, tex=lambda a, e: -.7 if 18 < a < 29 and round(e - y) % 4 == 0 else 0); b_.ball(SKIN_, 21, 36 + y, 9.4, 9.4)
        k = c.lump(z=9, tex=fur(.7, 80, 3, 1.4)); k.limb(['1c5228', '2f7a30', '4aa63a', '78cc4c', 'b4ec7c', 'ecffc0'], (34, 39 + y, 2.4), (35.6, 31 + y, 2.6), (36.6, 23 + y, 2)); c.mark(36, round(20 + y), 'fcd84a', 3, 2)
        a = c.lump(z=-1); a.limb(SKIN_, (28, 32 + y, 2.8), (33, 35 + y, 2.4)); c.lump(z=13).ball(SKIN_, 34, 35.4 + y, 3.2, 2.8); a = c.lump(z=8); a.limb(SKIN_, (13, 32 + y, 3), (9.6, 37 + y, 2.6), (12, 41 + y, 2.4))
        h = c.lump(z=12); h.ball(SKIN_, 21, 19 + y, 13, 10); h.ball(SKIN_, 22, 23 + y, 11, 7.6)
        q = c.lump(z=17, tex=fur(1, 84, 6, 1.6)); q.ball(FRINGE_, 20, 12 + y, 12.4, 5.6, rz=6); [q.tuft(FRINGE_, 20 + i * 3.1, 13.6 + y, 5 - abs(i) * .35, 90 - i * 9, 2) for i in range(-4, 5)]
        r = c.lump(z=22); r.ball(CREAM, 20, 8.4 + y, 9.6, 3.4); w = c.lump(z=25, gloss=1); w.ball(WATER, 20, 7.8 + y, 7.2, 1.9)
        for x in (15, 26): eye(c, x, round(19 + y), True, '4ac0dc', shut=f == 1)
        [c.mark(x, round(24.4 + y), 'f29a7a', 2, 1) for x in (12, 32)]; m = c.lump(z=22); m.ball(YELLOW, 23.4, 25 + y, 4.2, 2.6); c.mark(20, round(25.4 + y), 'a85c14', 7, 1); c.fire(); keep(f'npc_kappa-{f}', 21, g + 1)


def butterfly():
    for f in range(2):
        c = Clay(16, 14); w = c.lump(soft=.4)
        for d in (-1, 1): w.ball(PINK, 8 + d * (3.6 - f * 1.4), 5, 3 - f, 3.4, a=d * 24); w.ball(YELLOW, 8 + d * (3 - f), 9, 2.2 - f * .7, 2.2)
        c.lump(z=4).limb(CHESTNUT, (8, 3.4, .8), (8, 10, .7)); c.fire(); keep(f'butterfly-{f}', 8, 12)


def make_creatures(): farm_animals(); pets(); birds(); forest_animals(); shore_animals(); kappa(); butterfly()
