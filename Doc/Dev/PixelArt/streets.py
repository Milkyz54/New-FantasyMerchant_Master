"""Shops and town buildings, all of one village: half-timbered walls on fieldstone, steep sagging roofs, a door as tall as a person.
What a building is for decides its size, its colours and what hangs over the door. The joinery itself is in tudor.py."""
from kit import *
from buildings import icon, medallion, shop_props, awning
from tudor import *
from town import tree_at, pine
import kit


# ---- shops: fifteen keepers, no two houses alike ---------------------------------------------------
def shops():
    p = shop_props(); S = lambda n, *a, **k: lodge('shop_' + n, *a, props=p[k.pop('stuff')], **k)
    S('Seed', 134, 1, -1, 'cream', None, 'green', 42, sym='seed', label='SEEDS', goods=['e36844', 'f5da64', '82ba5a'], dormers=(.62,), cloth='5a7f3c', col='5b7a34', stuff='seed', extra=lambda q, m: ivy(q.x0 + 7, q.foot, 26), seed=3)
    S('Cake', 134, 1, 1, 'rose', None, 'pink', 40, kind='front', sym='cake', label='CAKES', goods=['ffdfe6', 'd9915a', 'ffd051'], cloth='d8718c', col='8c4a5c', stuff='cake', seed=5, depth=30)
    S('Fortune', 134, 1, 1, 'dusk', 'stone', 'violet', 50, sym='orb', label='FORTUNE', goods=['b79bea', 'ffd24d', '6fd0e8'], dormers=(.3,), cloth='5a4694', col='4a3a80', stuff='fortune', face='2c2050', seed=7)
    S('OrangeFarm', 134, 1, -1, 'white', None, 'thatch', 40, sym='orange', label='ORANGES', goods=['f79a3b', 'f79a3b', '82ba5a'], cloth='e08a34', stuff='orange', dormers=(.4,), seed=9)
    S('Pet', 134, 1, 1, 'cream', None, 'blue', 40, sym='paw', label='PETS', goods=['e36844', 'ffd051', '6fd0e8'], gable=(.42, 1, 34), cloth='4c78a8', col='a8622c', stuff='pet', seed=11, depth=26)
    S('Fishing', 136, 1, -1, 'log', 'log', 'slate', 40, sym='fish', label='FISHING', goods=['9ddbd5', 'e96247', 'f4d27a'], dormers=(.55,), cloth='2f7f86', stuff='fishing', seed=13)
    S('Pharmacy', 132, 2, 1, 'cream', None, 'teal', 40, sym='potion', label='PHARMACY', goods=['3aa88c', 'e08a3a', '8a5ad0'], dormers=(.32,), shutters='7a4a2c', stuff='pharmacy', seed=1)
    S('Building', 134, 2, -1, 'cream', 'brick', 'rust', 38, sym='hammer', label='BUILDER', goods=['d8a56a', 'c6ccd0', 'e08a3a'], dormers=(.3, .72), stuff='builder', cloth='4777a5', seed=15)
    S('FishFarm', 134, 2, 1, 'sky', 'stone', 'blue', 36, sym='koi', label='FISH FARM', goods=['e0562f', 'fff4e2', '6cc3d0'], gable=(0, .56, 40), stuff='fishfarm', seed=17)
    S('Construction', 136, 2, -1, 'white', 'plank', 'gold', 38, sym='sofa', label='HOME DECOR', goods=['c4574a', '5d8fba', 'e8c46c'], dormers=(.66,), shutters='4f7a4a', blooms=True, stuff='deco', seed=19)
    S('Wedding', 134, 2, 1, 'white', None, 'pink', 46, kind='front', sym='heart', label='WEDDING', goods=['ffffff', 'ff9db0', 'ffe9a0'], opening='round', blooms=['ffffff', 'ffb4c4', 'f27c9c'], col='b0586e', stuff='wedding', face='7a3450', seed=21, depth=28,
      extra=lambda q, m: (ivy(q.x0 + 4, q.lines[1] - 2, 20, 6), ivy(q.x1 - 4, q.lines[1] - 2, 20, 6)))
    S('Livestock', 138, 1, 1, 'plank', 'plank', 'red', 58, kind='front', label='ANIMALS', goods=['f7ead2', 'd9915a', 'f1d06b'], double=True, chim=False, depth=38, ground=43, stuff='livestock', seed=23, extra=lambda q, m: medallion('cow', m - 3 if 0 else round((q.x0 + q.x1) / 2), round(q.eave - 40), 8) if 0 else None)
    S('Material', 142, 1, -1, 'grey', 'stone', 'brown', 46, sym='log', label='MATERIAL', goods=['a5a4a0', 'b86a39', 'd8a56a'], double=True, gable=(.02, .52, 38), stuff='material', seed=25, depth=26)
    S('Brewery', 140, 2, -1, 'cream', 'stone', 'thatch', 38, sym='beer', label='BREWERY', goods=['e8a52f', 'b8463f', 'f4d27a'], double=True, dormers=(.5,), stuff='brew', seed=27, depth=26)
    S('ApeLoan', 140, 2, 1, 'rose', 'brick', 'crimson', 46, kind='front', sym='coin', label='APE LOAN', goods=['f4c23f', 'ffe389'], stuff='ape', face='5a1620', col='7a2a24', seed=29, depth=34)


# ---- buildings the player puts up ------------------------------------------------------------------
def hedge(x0, x1, y, gap=None):
    for x in range(round(x0), round(x1), 8):
        if not gap or not gap[0] < x < gap[1]: bush(x + 4, y, 6, pick([None, None, ['ffffff', 'ffd2d8']]))


def cross_(q, m): x, y = round(q.x1 - 13), q.lines[-1] + 5; o(x, y + 6, 9, 9, OAK[0]); o(x, y + 6, 8, 8, 'fffaf0'); b(x - 1, y + 1, 3, 11, 'd84a5c'); b(x - 5, y + 5, 11, 3, 'd84a5c')


def bulbs(q, m):
    for i, x in enumerate(range(q.x0, q.x1, 6)): b(x, q.lines[1] + 6, 2, 2, ['ff6a8a', 'ffd24d', '6fd0e8', '8fd37a'][i % 4]); lamp(x, q.lines[1] + 7, 8) if i % 4 == 0 else None


def placed():
    B = lambda n, *a, **k: lodge('b_' + n, *a, **k); pots = lambda *co: lambda q, m: [pot(x, q.ground + 3, k) for x, k in zip((q.x0 + 3, q.x1 - 3), co)]
    # homes: a thatched cottage, a stone and timber house with a hedge, and an estate with its grounds
    B('RS001', 94, 1, -1, 'white', None, 'thatch', 38, depth=18, blooms=True, extra=lambda q, m: (ivy(q.x1 - 5, q.foot, 24), pot(q.x0 + 5, q.ground + 3, 'ffd051')), seed=31, dormers=(.6,), storey=0)
    def yard(q, m):
        W = kit.im.width; g = q.ground + 5; hedge(1, W - 4, g, (m - 18, m + 10)); tree_at(12, g - 4, 10, 1, 'ffd756')
    B('RS002', 146, 2, 1, 'cream', 'stone', 'blue', 40, depth=26, dormers=(.24,), gable=(.52, 1, 38), shutters='3f6488', blooms=True, extra=yard, seed=33, room=2)
    mansion(); market(); bank()
    B('SV003', 68, 1, 1, 'cream', None, 'gold', 34, depth=13, kind='front', label='CAFE', seed=35, chim=False, extra=lambda q, m: parasol(q.x1 + 5, q.ground + 4, 'c4784a'), lamps_=False)
    B('SV001', 92, 2, 1, 'cream', 'stone', 'brown', 34, depth=17, label='TAVERN', sym='beer', seed=37, storey=28, extra=lambda q, m: barrel(q.x1 - 2, q.ground + 3, 'f0b73f'), dormers=(.5,))
    B('SV002', 90, 1, -1, 'rose', 'brick', 'red', 36, depth=17, label='DINER', seed=39, extra=lambda q, m: parasol(q.x1 + 1, q.ground + 4, 'be5046'), blooms=True, dormers=(.55,))
    B('SV004', 102, 4, 1, 'white', 'stone', 'blue', 42, depth=20, label='HOTEL', seed=41, storey=29, dormers=(.24, .7), blooms=['ffffff', 'f27c8c', 'ffd45c'], shutters=None, sym='bed')
    B('EC002', 102, 3, -1, 'rose', 'stone', 'plum', 38, depth=16, label='MALL', seed=43, storey=30, goods=['ff9db0', 'ffd24d', '8fd37a'], double=True, gable=(.2, .8, 40), cloth='8a4a80', extra=lambda q, m: [banner(x, q.lines[2] + 3, co) for x, co in ((q.x0 + 1, 'a84a6c'), (q.x1 - 10, '5d4a98'))])
    B('SE002', 100, 2, -1, 'white', 'plank', 'crimson', 36, depth=18, label='SPA', sym='steam', seed=45, storey=28, blooms=['ffb4c4', 'ffffff'], extra=pots('ff9db0', 'ff9db0'), dormers=(.5,))
    B('SE003', 100, 2, 1, 'white', 'stone', 'teal', 40, depth=19, label='CLINIC', sym='heart', seed=47, kind='front', extra=cross_)
    haunted(); coaster(); ferris(); theatre(); foundry(); lab()
    B('AM010', 100, 2, 1, 'dusk', 'brick', 'violet', 36, depth=18, label='ARCADE', sym='pad', seed=49, goods=['6fd0e8', 'ff9db0', 'ffd24d'], dormers=(.4,), face='2c2050', extra=bulbs)
    B('PR001', 78, 1, -1, 'log', 'log', 'rust', 34, depth=15, label='SAWMILL', seed=51, chim=False, extra=sawmill, lamps_=False)
    B('UT002', 78, 1, 1, 'grey', 'stone', 'green', 30, depth=14, label='RECYCLE', seed=53, chim=False, extra=bales, lamps_=False)
    B('UT004', 78, 1, 1, 'plank', 'plank', 'red', 42, depth=15, kind='front', label='DEPOT', seed=55, chim=False, lamps_=False, extra=lambda q, m: (crate(q.x0 - 5, q.ground + 3, 15, 11), crate(q.x1 - 4, q.ground + 3, 15, 11), crate(q.x1, q.ground - 8, 11, 9)))


def sawmill(q, m):
    y = q.ground + 3
    for dx, dy in ((0, 0), (9, 0), (4, -8)): o(q.x0 + dx, y - 4 + dy, 5, 5, OAK[0]); o(q.x0 + dx, y - 4 + dy, 4, 4, 'dcae72'); o(q.x0 + dx, y - 4 + dy, 2, 2, OAK[4])
    x = q.x1 + 1; o(x, y - 9, 9, 9, ROCK[0]); o(x, y - 9, 8, 8, 'c6ccd0'); o(x, y - 9, 2, 2, OAK[2]); [b(x - 1 + 8 * math.cos(i * math.pi / 5), y - 10 + 8 * math.sin(i * math.pi / 5), 2, 2, 'ffffff') for i in range(10)]; b(x - 9, y - 7, 18, 8, OAK[0]); b(x - 8, y - 6, 16, 6, OAK[3]); b(x - 8, y - 6, 16, 1, OAK[5])


def bales(q, m):
    for x, co in ((q.x0 + 1, '6cb56a'), (q.x0 + 10, '5d8fba'), (q.x1 - 4, 'e0a050')): y = q.ground; b(x - 5, y - 7, 11, 11, dark(co, .75)); b(x - 4, y - 6, 9, 9, co); b(x - 4, y - 2, 9, 1, dark(co)); b(x - 4, y - 6, 9, 1, light(co)); b(x - 1, y - 6, 1, 9, dark(co))


def foundry():
    def before(q, m):
        for x, h in ((q.x0 + 12, 58), (q.x0 + 30, 46)): chimney(x, q.eave + 4, 12, h, False); [o(x + 3 + i * 5, q.eave + 4 - h - 7 - i * 4, 6 - i, 4 - i * .6, co) for i, co in enumerate(('b8b2ac', 'cfc9c2', 'e4dfd8'))]
    def fire(q, m):
        X = round(q.x1 - 9); y = q.foot; o(X, y - 14, 8, 9, ROCK[0]); b(X - 8, y - 14, 17, 14, ROCK[0]); [(o(X, y - 12 + k * 2, 7 - k * 2, 7 - k * 2, co), b(X - 7 + k * 2, y - 12 + k * 2, 15 - k * 4, 12 - k * 2, co)) for k, co in enumerate(('a02c14', 'e8641c', 'ffb43a'))]; o(X, y - 4, 2, 3, 'fff4b0'); lamp(X, y - 8, 46, 'f')
        x = q.x0 + 4; b(x - 6, q.ground - 3, 13, 6, OAK[1]); b(x - 5, q.ground - 3, 11, 5, OAK[3]); b(x - 7, q.ground - 9, 16, 4, '2c2a36'); b(x - 6, q.ground - 9, 14, 1, 'a4a8b8'); b(x - 3, q.ground - 5, 8, 2, '4c4a5a')
    lodge('b_PR002', 80, 1, 1, 'grey', 'stone', 'slate', 34, depth=16, label='FOUNDRY', seed=57, chim=False, before=before, extra=fire, room=34, lamps_=False, storey=0)


def lab():
    def dome(q, m):
        x = q.x1 + 2; top = q.eave - 24; turret(x, 24, top, q.ground, 'teal', 1, (.24, .5, .76)); y = top + 2; o(x, y, 15, 15, SHINGLE['teal'][0]); o(x, y, 14, 14, SHINGLE['teal'][2]); o(x - 2, y - 2, 11, 11, SHINGLE['teal'][3]); o(x - 4, y - 5, 6, 6, SHINGLE['teal'][5]); b(x - 15, y + 3, 31, 13, ROCK[0]); b(x - 14, y + 3, 29, 3, ROCK[5]); Face((x - 14, y + 6), (1, 0), (0, 1)).paint(29, 9, rubble(ROCK, 29, 9, 0, 5, 3))
        l([(x + 2, y - 5), (x + 18, y - 18)], '2a2430', 9); l([(x + 2, y - 5), (x + 18, y - 18)], 'c08a3a', 6); l([(x + 1, y - 7), (x + 16, y - 20)], 'f4d080', 1); o(x + 19, y - 19, 3, 3, '6fd0e8')
    lodge('b_PR003', 100, 2, 1, 'white', 'stone', 'teal', 32, depth=17, label='LAB', sym='flask', seed=59, storey=28, dormers=(.36,), chim=False, before=None, extra=dome, room=20)


def mansion():
    """The house takes the middle of its ten by ten plot; the rest is a walled garden with a fountain."""
    begin(244, 262); g = 252; back = 166; m = 122
    b(3, 112, 238, g - 114, '35602c'); b(5, 114, 234, g - 118, '4c7f38')
    for _ in range(420): x, y = R(10, 230), R(118, g - 8); b(x, y, R(1, 3), 1, pick(['68a046', '3a6a2e', '86b858'])); b(x, y + 1, 1, 2, '2f5a28')
    poly([(m - 15, back), (m + 15, back), (m + 22, g - 4), (m - 22, g - 4)], 'a89a82'); o(m, 212, 38, 20, 'a89a82')
    for _ in range(170): x, y = m + R(-34, 30), R(back + 2, g - 6); (abs(x - m) < 19 or abs(y - 212) < 14) and (b(x, y, R(4, 7), 3, '8a7e6c'), b(x, y, R(3, 6), 2, pick(['c4b89e', 'b4a68c', 'd4c8ac'])))
    # two lower wings under one great house
    for x, s in ((14, 1), (164, -1)):
        q = Body(x if s < 0 else x + 6, x + 60, back, 2, [34, 28], 10, s); walls(q, 'cream', 'stone', seed=61 + s); gable_roof(q, 34, 'blue', 'cream', seed=62 + s); dormer(q, .5, roof='blue'); [window(X, q.foot - 25, 11, 14, blooms=True) for X in (q.x0 + 8, q.x1 - 20)]; [window(X, q.lines[2] + 7, 10, 12) for X in (q.x0 + 8, q.x1 - 19)]
    chimney(88, 56, 12, 40); chimney(156, 56, 12, 40); q = Body(72, 168, back, 2, [44, 32], 14, 1); walls(q, 'cream', 'stone', seed=65); gable_roof(q, 48, 'blue', 'cream', seed=66); dormer(q, .16, roof='blue'); dormer(q, .84, roof='blue'); front_gable(q, 94, 150, 52, 'blue', 'cream', own=False, seed=67)
    for X in (78, 101, 131, 152): window(X, q.lines[2] + 8, 11, 14, blooms=X in (78, 152))
    for X in (78, 151): window(X, q.foot - 31, 12, 19, blooms=True)
    door(m, q.foot, 24, 35, '3f6488', double=True); lantern(m - 20, q.foot - 24); lantern(m + 21, q.foot - 24); steps(m, q.foot, 34, 4); [ivy(X, q.foot, 34, 7) for X in (75, 165)]
    # fountain, clipped trees, flower beds, wall and gate
    o(m, 212, 23, 11, ROCK[0]); o(m, 211, 22, 10, ROCK[4]); o(m, 210, 21, 8, ROCK[6]); o(m, 211, 18, 7, '2f7fa8'); o(m - 3, 210, 11, 3, '62b8d4'); b(m - 2, 194, 5, 16, ROCK[2]); b(m - 2, 194, 2, 16, ROCK[5]); o(m, 195, 9, 4, ROCK[0]); o(m, 194, 8, 3, ROCK[5]); [l([(m, 190), (m + s * 7, 188), (m + s * 12, 204)], 'c4f2f4', 2) for s in (-1, 1)]; b(m - 1, 183, 3, 9, 'eefcff')
    for x in (30, 58, 186, 214): b(x - 1, 204, 3, 6, OAK[2]); [bush(x, 206 - i * 9, 10 - i * 3) for i in range(3)]
    for x in (24, 46, 68, 156, 178, 200): bush(x + 10, 230, 9, ['ffffff', 'ffb4c4', 'ffd45c', 'b79bea'])
    for x in range(2, 240, 13):
        if m - 30 < x < m + 20: continue
        b(x, g - 16, 14, 17, ROCK[0]); Face((x, g - 15), (1, 0), (0, 1)).paint(13, 15, rubble(ROCK, 13, 15, 0, 5, x)); b(x, g - 17, 14, 3, ROCK[5]); b(x, g - 17, 14, 1, ROCK[6])
    for x in (m - 31, m + 23): b(x, g - 30, 11, 32, ROCK[0]); Face((x + 1, g - 29), (1, 0), (0, 1)).paint(9, 30, rubble(ROCK, 9, 30, 0, 6, x)); b(x - 1, g - 31, 13, 3, ROCK[6]); lantern(x + 5, g - 36)
    shade(m, g, 119, 6); keep('b_RS003', m, g + 1)


def market():
    """An open-air market: canvas stalls on oak posts, no walls."""
    begin(80, 80); g = 74; m = 40; stall(4, 50, 32, 'c4483a', ['e36844', 'f5da64', '82ba5a'], 30); stall(44, 50, 32, '3a6ea8', ['f79a3b', 'b77fd8', 'e36844'], 30); stall(10, g, 60, '4f8a4a', ['e36844', 'f5da64', '82ba5a', 'e8a05c'], 34); nameboard(m, g - 10, 'MARKET')
    lantern(8, g - 26); sack(5, g + 2, 'c9a26a', 'f1d06b'); crate(66, g + 3, 13, 9, ['e36844', '82ba5a']); shade(m, g, 38, 5); keep('b_EC001', m, g + 1)


def bank():
    """The guildhall's strongroom: dressed stone, slates and a round tower."""
    begin(104, 140); g = 131; m = 52; q = Body(24, 90, g, 2, [44, 30], 10, 1); walls(q, 'white', 'stone', seed=71); gable_roof(q, 36, 'slate', 'white', seed=72); front_gable(q, 32, 78, 40, 'slate', 'stone', own=False, seed=73, opening=None); medallion('coin', 55, q.eave - 14, 9)
    for x in (33, 50, 68): window(x, q.lines[2] + 7, 10, 13)
    turret(15, 22, q.eave - 2, g, 'slate', 30, (.2, .55), 'd8a030')
    for x in (31, 79): window(x - 4, q.foot - 28, 9, 17, arch=True)
    door(m, q.foot, 24, 34, '4a5a3a', double=True); steps(m, q.foot, 32); nameboard(m + 3, q.lines[1] - 9, 'BANK', face='4a3a1a'); lantern(m + 19, q.foot - 24); shade(m, g + 2, 50, 5); keep('b_EC003', m, g + 2)


def haunted():
    def spooky(q, m):
        for x, y in ((9, 20), (22, 9)): b(x, y, 2, 1, '1a1424'); b(x - 4, y - 2, 4, 2, '1a1424'); b(x + 2, y - 2, 4, 2, '1a1424')
        g = q.ground; l([(5, g), (6, 78), (1, 68)], OAK[0], 3); l([(6, 90), (12, 76)], OAK[0], 2); l([(6, 100), (0, 92)], OAK[0], 2)
        for x in (16, 74): o(x, g - 1, 7, 6, '5a2410'); o(x, g - 2, 6, 5, 'e8792e'); o(x - 2, g - 3, 2, 3, 'ffa650'); b(x - 3, g - 3, 2, 2, 'fff0a0'); b(x + 2, g - 3, 2, 2, 'fff0a0'); b(x - 2, g, 5, 1, 'fff0a0'); b(x, g - 9, 2, 3, '4f7d43'); lamp(x, g - 2, 16)
    lodge('b_AM003', 88, 2, 1, 'dusk', 'plank', 'violet', 46, depth=16, kind='front', label='HAUNTED', seed=75, extra=spooky, face='241a38', chim=False, storey=30, col='3e5a3a')


def theatre():
    def front(q, m):
        [banner(x, q.lines[3] - 34, '9c2c3c') for x in (q.x0 + 12, q.x1 - 21)]; b(m - 13, q.ground - 1, 27, 5, '7a1e28'); b(m - 13, q.ground - 1, 27, 1, 'd0504c'); medallion('mask', m, q.lines[1] - 21, 9); bulbs(q, m)
    lodge('b_AM007', 104, 3, 1, 'cream', 'brick', 'crimson', 44, depth=18, kind='front', label='THEATRE', seed=77, double=True, opening='round', extra=front, face='5a1620', chim=False, storey=29)


def coaster():
    begin(112, 142); g = 134
    f = lambda x: 66 - 56 * math.sin((x - 8) / 30) if x < 50 else 66 - 56 * math.sin(42 / 30) + (x - 50) * 2.1 if x < 74 else 63 - 22 * math.sin((x - 74) / 11) if x < 100 else 78
    pts = [(5, g - 6)] + [(x, max(8, f(x) + 4)) for x in range(8, 104, 2)] + [(107, g - 6)]
    for x in range(8, 106, 9):
        y = max(10, f(x) + 6); b(x, y, 3, g - y, ink); b(x + 1, y, 1, g - y, 'd8a56a')
        for yy in range(int(y) + 6, g - 10, 18): l([(x + 1, yy), (x + 10, yy + 16)], '8d5838'); l([(x + 10, yy), (x + 1, yy + 16)], '8d5838')
    l(pts, ink, 8); l(pts, 'e2574c', 5); l([(x, y - 2) for x, y in pts], 'ffb8a0', 1)
    for i, x in enumerate((22, 33, 44)): y = f(x) + 3; b(x - 6, y - 12, 12, 10, ink); b(x - 5, y - 11, 10, 8, ['ffd24d', '4fb2dc', '8fd37a'][i]); o(x - 2, y - 14, 2, 2, 'ffdaaa'); o(x + 3, y - 14, 2, 2, 'dc9666'); b(x - 4, y - 18, 1, 3, 'ffdaaa'); b(x + 5, y - 18, 1, 3, 'dc9666')
    b(38, g - 36, 36, 36, ink); Face((39, g - 35), (1, 0), (0, 1)).paint(34, 34, boards(OAK, 34, 34, 0, 6, False, 3)); b(48, g - 20, 16, 20, ink); awning(35, g - 40, 42, 'be5046', h=6); board(56, g - 30, 'COASTER', small=True, pad=2); shade(56, g, 54, 6); keep('b_AM002', 56, g + 1)


def ferris():
    begin(124, 156); g = 148; m = 62; cy = 62; r = 52
    for s in (-1, 1): l([(m, cy), (m + s * 30, g)], ink, 8); l([(m, cy), (m + s * 30, g)], 'a8b0c0', 5); l([(m - 1, cy), (m + s * 30 - 1, g)], 'dfe7ea', 1)
    for q, w, co in ((r + 2, 7, ink), (r, 3, 'd77a92'), (r - 9, 4, ink), (r - 10, 2, 'eba1b2')): kit.d.ellipse((m - q, cy - q, m + q, cy + q), outline=c(co), width=w)
    for i in range(12): t = i * math.pi / 6 + .13; l([(m, cy), (m + r * math.cos(t), cy + r * math.sin(t))], 'eba1b2')
    for i in range(12):
        t = i * math.pi / 6 + .13; x = round(m + r * math.cos(t)); y = round(cy + r * math.sin(t)); b(x - 7, y - 1, 15, 12, ink); b(x - 6, y, 13, 10, ACCENTS[i % 7]); b(x - 5, y + 1, 11, 4, 'cfeef2'); b(x - 8, y - 3, 17, 3, ink); b(x - 7, y - 2, 15, 1, cream)
    o(m, cy, 8, 8, ink); o(m, cy, 7, 7, 'ffd24d'); o(m - 1, cy - 1, 3, 3, 'fff3c4'); b(m - 36, g - 9, 72, 10, ink); Face((m - 35, g - 8), (1, 0), (0, 1)).paint(70, 8, rubble(ROCK, 70, 8, 0, 5, 3)); board(m, g - 24, 'FERRIS', pad=3); shade(m, g, 40, 6); keep('b_AM004', m, g + 1)


def make_streets():
    shops(); placed()
