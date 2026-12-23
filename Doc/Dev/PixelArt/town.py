"""Everything a player can place in town, drawn to its real footprint (grid cells x 24 pixels), plus the home and landmarks."""
from kit import *
from leaves import LEAF, canopy, pine, trunk
from buildings import awning, icon, medallion
from tudor import *
import kit


def tree_at(x, y, r=13, tone=0, fruit=None):
    trunk(x, y, 16, max(4, r * .36)); top = y - 13 - r * .6
    canopy([(x + dx * r, top + dy * r, r * k) for dx, dy, k in ((0, -.5, .72), (-.55, -.3, .55), (.55, -.32, .55), (0, .1, .8), (-.68, .3, .5), (.7, .28, .5))], LEAF[('green', 'deep', 'gold', 'rose')[tone]])
    if fruit:
        for dx, dy in ((-.6, -.1), (-.3, -.8), (.3, -.2), (.65, .1), (-.2, .4), (.5, -.75)):
            a = round(x + dx * r); t = round(top + dy * r); o(a, t, 2, 2, dark(fruit, .45)); o(a, t, 1, 1, fruit); b(a - 1, t - 1, 1, 1, cream)


def carousel():
    begin(72, 84); base = 78
    o(36, base - 4, 33, 8, ink); o(36, base - 5, 32, 7, 'd5cbab'); o(36, base - 6, 29, 5, 'be5046')
    b(33, 26, 7, 46, ink); b(34, 26, 5, 46, hi)
    for x, cl in [(12, 'ffffff'), (26, 'f1b969'), (47, 'b79bea'), (60, 'ff9db0')]:
        b(x, 30, 1, 40, 'ffd24d'); o(x, 58, 6, 4, ink); o(x, 58, 5, 3, cl); b(x + 3, 51, 4, 6, ink); b(x + 4, 52, 3, 4, cl); b(x - 4, 61, 2, 6, cl); b(x + 3, 61, 2, 6, cl); b(x - 2, 54, 4, 2, 'be5046')
    poly([(2, 30), (36, 4), (70, 30)], ink)
    for i in range(8):
        poly([(36, 6), (4 + i * 8, 29), (12 + i * 8, 29)], 'be5046' if i % 2 else cream)
    awning(2, 28, 68, '237e7d', h=5); o(36, 5, 3, 3, 'ffd24d'); b(36, 0, 1, 4, ink); poly([(37, 0), (43, 2), (37, 4)], 'be5046')
    board(36, 63, 'CAROUSEL', small=True, pad=2); shade(36, base, 35, 6); keep('b_AM001', 36, base + 1)


def waterpark():
    begin(120, 96); base = 90
    o(60, 66, 58, 24, ink); o(60, 65, 57, 23, 'e8dcc4'); o(60, 66, 52, 19, '2f9cc0'); o(60, 65, 50, 17, '4fc0d8')
    for _ in range(40):
        x = R(18, 100); y = R(54, 78); b(x, y, R(3, 8), 1, pick(['a9ecf2', '7fdbe6']))
    b(16, 14, 22, 52, ink); Face((17, 15), (1, 0), (0, 1)).paint(20, 50, boards(OAK, 20, 50, 0, 6, False, 3)); Face((11, 0), (1, 0), (0, 1)).paint(32, 17, shingles(SHINGLE['red'], 32, 17, 0, 4, 3), lambda a, e: abs(a - 16) < 1 + e * .95)
    path = [(36, 24), (58, 30), (76, 24), (90, 34), (86, 48), (72, 56)]
    l(path, ink, 12); l(path, 'ffd24d', 8); l(path, '8fe3ee', 3)
    for x, y, cl in [(48, 68, 'ff7a6a'), (84, 70, 'ffd24d'), (32, 74, 'ff9db0')]: o(x, y, 5, 3, ink); o(x, y, 4, 2, cl); o(x, y, 2, 1, '4fc0d8')
    for x in (106,): l([(x, 86), (x, 56)], wood, 2); poly([(x - 12, 58), (x, 48), (x + 12, 58)], 'ff7a6a'); poly([(x - 4, 58), (x, 48), (x + 4, 58)], cream)
    board(54, 80, 'WATER PARK', small=True, pad=2); keep('b_AM005', 60, base + 1)


def arena():
    begin(120, 100); base = 94
    o(60, 58, 58, 36, ink); o(60, 57, 57, 34, 'b7a68a'); o(60, 55, 50, 28, 'd8c7a4'); o(60, 57, 40, 21, '8d7b62'); o(60, 59, 37, 18, 'e5c98f')
    for i in range(34):
        t = i * math.pi / 17; x = 60 + 45 * math.cos(t); y = 55 + 25 * math.sin(t)
        if y < 66: o(x, y, 2, 2, pick(ACCENTS)); b(x - 1, y - 3, 3, 2, pick(['ffdaaa', 'dc9666', 'f4bd87']))
    for i in range(9):
        x = 10 + i * 12; b(x, 74 + (4 - abs(4 - i)) * 2, 8, 14, ink); b(x + 1, 76 + (4 - abs(4 - i)) * 2, 6, 11, '4a4353')
    icon('sword', 60, 58)
    for x in (12, 107): b(x, 18, 2, 34, ink); poly([(x + 2, 18), (x + 14 if x < 60 else x - 12, 23), (x + 2, 28)], 'be5046')
    board(60, 84, 'ARENA', pad=3); keep('b_AM008', 60, base + 1)


def zoo():
    begin(144, 124); base = 116
    o(72, 76, 70, 38, '6d9a4a'); o(72, 74, 68, 36, '86b559'); o(38, 84, 22, 10, '4fc0d8')
    for x, y in [(20, 62), (124, 66), (100, 48)]: tree_at(x, y, 12, x % 3)
    # giraffe, elephant, flamingo
    b(66, 40, 4, 26, ink); b(67, 40, 2, 26, 'f1b969'); o(70, 38, 5, 3, ink); o(70, 38, 4, 2, 'f1b969'); o(74, 68, 11, 7, ink); o(74, 68, 10, 6, 'f1b969')
    for i in range(6): b(66 + R(0, 14), 63 + R(0, 7), 2, 2, 'a8672f')
    for x in (66, 71, 78, 82): b(x, 73, 2, 9, 'd89a4e')
    o(108, 80, 13, 9, ink); o(108, 80, 12, 8, '9aa5b5'); o(96, 76, 7, 7, ink); o(96, 76, 6, 6, 'aab5c4'); l([(91, 78), (89, 88), (92, 90)], '9aa5b5', 3); b(94, 74, 1, 2, ink)
    for x in (100, 106, 112, 117): b(x, 86, 4, 8, '8a95a6')
    for x in (30, 44): l([(x, 88), (x, 80)], 'e2574c'); o(x, 77, 4, 3, 'ff9db0'); l([(x + 3, 76), (x + 5, 70)], 'ff9db0', 2)
    for x in range(4, 140, 9):
        if not 50 < x < 92: b(x, base - 14, 3, 14, ink); b(x + 1, base - 13, 1, 12, hi); b(x, base - 10, 9, 2, wood)
    b(50, base - 40, 7, 40, ink); b(51, base - 39, 5, 38, oak); b(88, base - 40, 7, 40, ink); b(89, base - 39, 5, 38, oak); board(72, base - 40, 'ZOO', scale=2, pad=4); icon('paw', 72, base - 8)
    keep('b_AM009', 72, base + 1)


def composter():
    begin(72, 62); base = 56
    for x in (3, 26, 49):
        b(x, 20, 21, 36, ink); Face((x + 1, 21), (1, 0), (0, 1)).paint(19, 34, boards(OAK, 19, 34, 0, 6, False, x)); o(x + 10, 20, 10, 6, ink); o(x + 10, 20, 9, 5, '5b4032')
        for _ in range(9): b(x + 3 + R(0, 13), 16 + R(0, 7), 3, 2, pick(['7fbf4d', 'e36844', 'b98a3b', '4f7d43', 'f5da64']))
    icon('leaf', 36, 40); board(36, 45, 'COMPOST', small=True, pad=2); shade(36, base, 35, 5); keep('b_WT001', 36, base + 1)


def grove():
    begin(120, 100); base = 92
    o(60, 72, 58, 24, '5f8f4b'); o(60, 70, 56, 22, '7bab52')
    for x, y, r, t in [(22, 66, 12, 1), (50, 58, 13, 0), (84, 58, 13, 1), (102, 72, 12, 0)]: tree_at(x, y, r, t)
    pine(36, 82, 44); pine(70, 86, 46); tree_at(92, 90, 12, 1); flowers(54, 84); flowers(20, 80)
    board(60, 80, 'FOREST', small=True, pad=2); keep('b_WT003', 60, base + 1)


def house():
    """The player's own home: a long cottage with a gable over the porch, a garden room, roses by the door. Door is on the pivot."""
    begin(168, 164); g = 154; m = 84; q = Body(38, 146, g, 2, [42, 26], 26, -1); wood_ = q.foot
    lx = 142; b(lx, g - 34, 23, 33, OAK[0]); Face((lx, g - 32), (1, 0), (0, 1)).paint(22, 31, boards(OAK, 22, 31, .3, 6, False, 5)); window(lx + 7, g - 25, 9, 13, blooms=True)
    walls(q, 'cream', 'stone', seed=81); chimney(q.edge + q.dx * .5 + 30, q.eave - 26, 13, 40); gable_roof(q, 46, 'red', 'cream', seed=82, over=6); dormer(q, .2, roof='red'); dormer(q, .84, roof='red')
    front_gable(q, m - 27, m + 27, 52, 'red', 'cream', own=False, seed=83)
    f = Face((lx - 2, g - 50), (1, .42), (0, 1)); f.paint(27, 14, shingles(SHINGLE['red'], 27, 14, .5, 4, 5)); beam(*f.to(0, 14), *f.to(27, 14), 3); beam(*f.to(0, 0), *f.to(27, 0), 3, up=.5)
    for x in (44, 122): window(x, q.lines[2] + 7, 12, 12, shutters='7a3a2c')
    for x in (74, 90): window(x - 4, q.lines[2] + 7, 10, 12)
    for x in (45, 119): window(x, q.foot - 28, 16, 17, blooms=['ffffff', 'ffb4c4', 'f27c8c', 'ffd45c'])
    door(m, q.foot, 22, 35, '3f6488'); lantern(m - 20, q.foot - 24); lantern(m + 21, q.foot - 24); steps(m, q.foot, 32)
    ivy(41, q.foot, 50, 10, ('f27c8c', 'ffb4c4', 'ffffff')); ivy(140, q.lines[1] + 4, 24, 8, ('f27c8c', 'ffb4c4'))
    bush(16, g + 1, 9, ['ffffff', 'ffb4c4']); pot(m - 30, g + 3, 'ffd051'); pot(m + 31, g + 3, 'ff9db0'); barrel(132, g + 4); sack(119, g + 4); shade(m, g + 3, 80, 7); keep('house', m, g + 2)


def warehouse():
    """Timber barn for the farm's stores."""
    begin(90, 104); g = 95; m = 45; q = Body(8, 68, g, 1, [38], 16, 1); walls(q, 'plank', 'plank', seed=85); front_gable(q, q.x0, q.x1, 40, 'rust', 'plank', seed=86, opening=None); x = m - 17 + 2
    b(x - 2, q.foot - 31, 32, 32, OAK[0]); Face((x, q.foot - 29), (1, 0), (0, 1)).paint(28, 29, boards(OAK, 28, 29, -.5, 5, False, 4)); [beam(*k, 3, up=1) for k in ((x + 1, q.foot - 28, x + 13, q.foot - 1), (x + 27, q.foot - 28, x + 15, q.foot - 1), (x, q.foot - 28, x + 28, q.foot - 28), (x, q.foot - 1, x + 28, q.foot - 1))]; b(x + 13, q.foot - 29, 2, 29, OAK[0])
    r_ = 7; X = 38; Y = q.eave - 16; b(X - r_ - 2, Y - 8, 18, 16, OAK[0]); b(X - r_, Y - 6, 14, 12, '1c0e10'); b(X - r_, Y, 14, 6, 'e0b050'); [b(X - r_ + i * 2, Y - 1 - i % 2, 1, 4, 'f6dc8a') for i in range(7)]
    nameboard(x + 14, q.eave - 9, 'STORE'); sack(7, g + 2, 'c9a26a', 'f1d06b'); sack(78, g + 1); crate(60, g + 3, 14, 9, ['e36844', '82ba5a', 'f5da64']); shade(m, g + 2, 42, 6); keep('warehouse', m, g + 1)


def hall(name, label):
    """Market hall: a stone arcade, timbered rooms above and the town clock."""
    begin(196, 190); g = 180; m = 98; q = Body(14, 164, g, 2, [44, 30], 22, 1); walls(q, 'cream', 'stone', seed=87); gable_roof(q, 46, 'teal', 'cream', seed=88, over=6); dormer(q, .14, roof='teal'); dormer(q, .86, roof='teal')
    top = q.eave - 86; b(m - 19, top + 16, 38, 74, OAK[0]); Face((m - 18, top + 17), (1, 0), (0, 1)).paint(36, 72, plaster(PLASTER['cream'], 36, 72, 0, 5)); [beam(x, top + 17, x, q.eave + 2, 4) for x in (m - 17, m + 17)]; [pegged(m - 20, y, 40, 4) for y in (top + 15, top + 50, q.eave - 1)]
    R_ = shingles(SHINGLE['red'], 52, 26, 0, 4, 3); Face((m - 26, top - 8), (1, 0), (0, 1)).paint(52, 26, R_, lambda a, e: abs(a - 26) < 3 + e * .9); beam(m, top - 10, m - 26, top + 18, 4, up=.6); beam(m, top - 10, m + 26, top + 18, 4); b(m - 1, top - 14, 3, 7, OAK[4]); o(m, top - 15, 2, 2, 'f0c860')
    o(m, top + 33, 13, 13, OAK[0]); o(m, top + 33, 12, 12, OAK[4]); o(m, top + 33, 10, 10, 'fff4d4'); [b(m - 1 + 8 * math.cos(k * math.pi / 6), top + 32 + 8 * math.sin(k * math.pi / 6), 2 if k % 3 == 0 else 1, 2 if k % 3 == 0 else 1, OAK[1]) for k in range(12)]; l([(m, top + 33), (m, top + 26)], OAK[0], 2); l([(m, top + 33), (m + 5, top + 36)], OAK[0], 2)
    window(m - 6, top + 59, 12, 14, arch=True, sill=False)
    for i in range(6): x = 26 + i * 25; window(x - 5 + (i > 2) * 2, q.lines[2] + 6, 11, 13, i != 4, blooms=i in (0, 5))
    for x in (34, 62, 134): shopwindow(x - 11, q.foot - 30, 22, 19, ['e36844', 'f5da64', '82ba5a', 'e8a05c'])
    canopy_(20, q.foot - 42, 56, 'b8443a'); canopy_(120, q.foot - 42, 30, 'b8443a')
    door(m, q.foot, 28, 37, double=True); lantern(m - 23, q.foot - 25); lantern(m + 23, q.foot - 25); steps(m, q.foot, 40); nameboard(m, q.lines[1] - 9, label)
    barrel(12, g + 3); crate(24, g + 3, 17, 10, ['e36844', 'f5da64']); pot(156, g + 3, 'ffd051'); pot(168, g + 3, 'ff9db0'); shade(m, g + 2, 95, 7); keep(name, m, g + 1)


def castle():
    """The theme park's gate: a toy castle of real stone."""
    begin(144, 150); g = 141; m = 72; turret(18, 25, 66, g - 4, 'blue', 34, (.3, .66), 'f0c040'); turret(126, 25, 66, g - 4, 'blue', 34, (.3, .66), 'f0c040'); turret(44, 27, 46, g - 2, 'pink', 36, (.2,), 'e2574c'); turret(100, 27, 46, g - 2, 'pink', 36, (.2,), 'e2574c')
    b(27, 82, 90, g - 82, ROCK[0]); Face((28, 82), (1, 0), (0, 1)).paint(88, g - 82, rubble(ROCK, 88, g - 82, -.3, 6, 7)); rampart(27, 82, 90); b(27, 82, 90, 2, ROCK[6]);
    door(m, g - 6, 30, 34, 'a84a64', double=True); steps(m, g - 6, 40); nameboard(m, 85, 'THEME PARK'); [(lantern(x, g - 26), pot(x, g + 2, 'ff9db0')) for x in (44, 101)]; shade(m, g + 1, 70, 7); keep('b_AM006', m, g + 1)


def hotspring():
    begin(80, 82); g = 76; m = 40; q = Body(16, 64, 44, 1, [22], 9, 1, foot=4); walls(q, 'plank', 'plank', seed=89, braces=False); gable_roof(q, 18, 'thatch', 'plank', seed=90, over=4, sag=2); window(21, 24, 8, 10, sill=False); window(51, 24, 8, 10, sill=False); b(33, 22, 14, 19, OAK[0]); b(34, 23, 6, 14, '3a6e8c'); b(41, 23, 5, 14, '3a6e8c'); b(34, 23, 12, 1, 'a8d0dc'); nameboard(m, 8, 'SPRING')
    o(m, 58, 37, 17, ROCK[0]); [(o(m + 32 * math.cos(t), 58 + 13 * math.sin(t), 6, 5, ROCK[1]), o(m + 32 * math.cos(t) - .5, 57 + 13 * math.sin(t), 5, 4, ROCK[3]), o(m + 32 * math.cos(t) - 1.5, 55.6 + 13 * math.sin(t), 3, 2, ROCK[5])) for t in (i * math.pi / 10 for i in range(20))]
    o(m, 58, 26, 10, '1f7486'); o(m, 58, 25, 9, '3fa8b8'); o(m, 57, 21, 6, '6fcfd4'); o(m - 6, 55, 9, 2, 'b8f0ec')
    for x in (26, 40, 52): l([(x, 56), (x + 2, 51), (x, 46), (x + 2, 42)], 'e8fbfa', 2)
    bush(7, g + 2, 6, ['ffb4c4']); bush(73, g + 2, 6); keep('b_SE001', m, g + 1)


def treatment():
    begin(100, 96); g = 88; m = 50; q = Body(30, 62, g - 18, 2, [24, 18], 12, 1, foot=4); walls(q, 'cream', 'stone', seed=91, braces=False); gable_roof(q, 24, 'teal', 'cream', seed=92, over=4, sag=2); window(41, q.lines[2] + 4, 9, 10)
    for x, cl in [(25, '6a5a3c'), (75, '3a96c0')]:
        o(x, 68, 23, 17, ROCK[0]); Face((x - 22, 62), (1, 0), (0, 1)).paint(44, 22, rubble(ROCK, 44, 22, 0, 6, x), lambda a, e: e < 6 + 15 * math.sqrt(max(0, 1 - ((a - 22) / 22) ** 2))); o(x, 63, 22, 13, ROCK[1]); o(x, 62, 22, 13, ROCK[5]); o(x, 63, 18, 9, dark(cl, .5)); o(x, 64, 17, 8, cl); o(x - 3, 61, 9, 3, light(cl)); b(x - 18, 62, 37, 3, OAK[0]); b(x - 18, 62, 37, 2, OAK[4])
    medallion('drop', m, 66, 8, 'd4f2ff'); nameboard(m, g - 11, 'WATER WORKS'); shade(m, g, 48, 5); keep('b_WT002', m, g + 1)


def power():
    def before(q, m):
        for x, h in ((q.x1 - 6, 62), (q.x1 - 24, 48)): chimney(x, q.eave + 4, 12, h, False); [o(x + 3 + i * 4, q.eave + 4 - h - 7 - i * 4, 5 - i * .6, 4 - i * .6, co) for i, co in enumerate(('b8b2ac', 'cfc9c2', 'e4dfd8'))]
    def extra(q, m): x = q.x0 + 14; y = q.eave - 25; o(x + 4, y, 12, 12, OAK[0]); o(x + 4, y, 11, 11, 'd09a3c'); o(x + 4, y, 9, 9, '2c5080'); icon('bolt', x + 4, y); [b(q.x0 - 4, q.ground - 14 + i * 5, 14, 4, '5a5866') or b(q.x0 - 4, q.ground - 14 + i * 5, 14, 1, 'b4b2c0') for i in range(3)]
    lodge('b_UT001', 80, 1, 1, 'grey', 'stone', 'slate', 34, depth=16, label='POWER', seed=93, chim=False, before=before, extra=extra, room=38, lamps_=False, col='a8782c')


def water_tower():
    """A cooper's tank on an oak trestle."""
    begin(76, 140); g = 134; m = 38
    for x, t in ((13, 24), (63, 52)): beam(x, g, t, 58, 5)
    for y0, y1, a in ((122, 96, 21), (96, 70, 16)): beam(m - a, y0, m + a - 3, y1, 3); beam(m + a, y0, m - a + 3, y1, 3, dim=.5); beam(m - a - 1, y0, m + a, y0, 3)
    b(m - 3, 58, 7, g - 58, '1c3a50'); b(m - 2, 58, 5, g - 59, '3a86ac'); b(m - 2, 58, 1, g - 59, '9cdcec'); b(8, 20, 60, 42, OAK[0]); Face((9, 21), (1, 0), (0, 1)).paint(58, 40, lambda a, e: tuple(round(v * (1.15 - .5 * (a / 58) ** 1.5)) for v in boards(OAK, 58, 40, 0, 6, False, 3)(a, e)[:3]) + (255,)); b(6, 58, 64, 6, OAK[0]); b(7, 59, 62, 4, OAK[3]); b(7, 59, 62, 1, OAK[5])
    for y in (27, 50): b(8, y, 60, 3, '2c2a36'); b(8, y, 60, 1, '7c7a88')
    R_ = shingles(SHINGLE['blue'], 72, 24, 0, 4, 9); Face((2, 0), (1, 0), (0, 1)).paint(72, 25, lambda a, e: tuple(round(v * (1.12 - .42 * a / 72)) for v in R_(a, min(23, e))[:3]) + (255,), lambda a, e: abs(a - 36) < 2 + e * 1.42); b(3, 23, 70, 2, SHINGLE['blue'][0]); o(m - .5, 1, 2, 2, 'f0c860')
    medallion('drop', m, 39, 11, 'd4f2ff'); nameboard(m, 66, 'WATER'); shade(m, g, 36, 5); keep('b_UT003', m, g + 1)


def tower():
    """Lookout: fieldstone below, a timber gallery under a pointed roof."""
    begin(60, 118); g = 110; m = 30; b(15, 50, 30, 60, ROCK[0]); Face((16, 50), (1, 0), (0, 1)).paint(28, 60, rubble(ROCK, 28, 60, 0, 6, 5)); [beam(x, 26, x, 52, 4) for x in (12, 48)]; b(10, 40, 41, 13, OAK[0]); Face((11, 41), (1, 0), (0, 1)).paint(39, 11, boards(OAK, 39, 11, 0, 5, False, 7)); b(9, 39, 43, 3, OAK[4]); b(9, 39, 43, 1, OAK[5]); corbels(12, 50, 53, 8); b(15, 28, 31, 11, '1a1016'); lantern(m, 36)
    R_ = shingles(SHINGLE['rust'], 54, 24, 0, 4, 11); Face((3, 4), (1, 0), (0, 1)).paint(54, 24, lambda a, e: tuple(round(v * (1.12 - .42 * a / 54)) for v in R_(a, e)[:3]) + (255,), lambda a, e: abs(a - 27) < 2 + e * 1.06); b(m - 1, 0, 2, 7, OAK[4]); banner(m - 4, 60, '3f6ea8'); door(m, g - 6, 14, 22); steps(m, g - 6, 18); bush(8, g + 1, 6); bush(53, g + 1, 5, ['ffd45c']); shade(m, g, 27, 5); keep('b_WATCH_TOWER', m, g + 1)


def make_town():
    """The buildings that keep their own shape; everything with ordinary floors and doors is in streets.py."""
    house(); warehouse(); hall('markethall', 'MARKET HALL'); hall('b_MARKET_HALL', 'MARKET HALL')
    hotspring(); carousel(); waterpark(); castle(); arena(); zoo()
    composter(); treatment(); grove(); power(); water_tower(); tower(); parts['b_AMUSEMENT_PARK'] = parts['b_AM006']
