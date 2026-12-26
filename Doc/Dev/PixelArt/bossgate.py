"""The boss doors of the dungeon floors, each as wide as the gap in the wall it shuts: the red door with the skull in the middle and a
grille of iron on both sides of it, in the stone and under the coping of the walls beside it.

They live on the Extras sheet because World.png is full; extras.py calls make_gates()."""
import math, random
from kit import *
from buildings import masonry
from dungeon import BONE, FLOORS
from folk import E, P, Q, STEEL, dot, part
from leaves import BARK, LEAF
import kit

# Pixels from wall to wall. The maps say so (DungeonBossDoorRules.TryGetGap), and a test holds the two together.
WIDE = {1: 171, 2: 115, 3: 102, 4: 99, 5: 92, 6: 97, 7: 92, 8: 88, 9: 88}
HOUSE, TOP, FOOT, STAND = 56, 15, 48, 35          # the gatehouse in the middle; the coping of the wall; where wall and door end; where it is placed


def grille(x0, x1):
    """Iron bars with pointed feet, let down into the floor."""
    w = x1 - x0; glaze(x0, TOP + 9, w, FOOT - TOP - 9, '05040c78'); n = max(1, round(w / 6)); gap = w / n
    for i in range(n):
        x = round(x0 + gap * (i + .5)) - 1; b(x - 1, TOP + 8, 4, FOOT - TOP - 9, STEEL[0]); b(x, TOP + 8, 2, FOOT - TOP - 9, STEEL[1]); b(x, TOP + 8, 1, FOOT - TOP - 11, STEEL[3]); b(x, FOOT - 1, 2, 1, STEEL[1])
    for y in (TOP + 14, TOP + 25):
        b(x0, y, w, 4, STEEL[0]); b(x0, y, w, 3, STEEL[1]); b(x0, y, w, 1, STEEL[3])
        for i in range(n): dot(round(x0 + gap * (i + .5)) - 1, y + 1, STEEL[4], 2, 1)
    for i in range(4): glaze(x0, TOP + 9 + i, w, 1, '02020a' + '%02x' % (150 - i * 34))


def pier(x, w, cols):
    """A stone post under the coping."""
    b(x - 1, TOP + 8, w + 2, FOOT - TOP - 8, cols[0]); masonry(x, TOP + 9, w, FOOT - TOP - 9, cols, 6, max(4, w), max(5, w + 2))


def gate(n, wide):
    begin(wide, FOOT); random.seed(n * 31); cols = FLOORS[n][4].split(); left = (wide - HOUSE) // 2; right = left + HOUSE; mid = left + 28
    for x0, x1 in ((0, left), (right, wide)):
        grille(x0, x1); outer = x0 if x0 == 0 else x1 - 3; pier(outer, 3, cols)
        if x1 - x0 > 40: pier((x0 + x1) // 2 - 4, 8, cols)
        masonry(x0, TOP, x1 - x0, 9, [cols[1], cols[2], cols[3], cols[4], cols[5], cols[5]], 9, 9, 14); b(x0, TOP + 8, x1 - x0, 1, cols[0])      # as dungeon.py draws the top of every wall
        if n == 3: b(x0, TOP + 9, x1 - x0, 4, BARK[0]); b(x0, TOP + 9, x1 - x0, 2, BARK[3])
        if n == 7: b(x0, TOP, x1 - x0, 3, 'f0faff'); [poly([(x, TOP + 8), (x + 3, TOP + 8), (x + 1, TOP + 8 + R(5, 11))], 'd4ecf4') for x in range(x0 + 4, x1 - 4, 6)]
        if n == 8: [l([(x, TOP + 8), (x + R(-2, 2), TOP + 8 + R(6, 15))], LEAF['deep'][R(2, 4)], 2) for x in range(x0 + 3, x1 - 2, 6)]
    # the gatehouse: stone, an arch, two red leaves with iron bands, and the skull that says who lives here
    masonry(left, 5, HOUSE, FOOT - 5, cols, 7, 9, 14); b(left, 5, HOUSE, 1, cols[5]); b(left, 5, 1, FOOT - 5, cols[4]); b(right - 1, 6, 1, FOOT - 6, cols[0])
    part(E(mid, 24, 21, 20) | Q(mid - 21, 24, 43, FOOT - 24), cols, 3.9, .7, .7, lambda x, y: -1.4 if int((math.atan2(y - 24, x - mid) + 7) * 4) % 2 == 0 and y < 26 else 0)
    leaf = E(mid, 24, 17, 16) | Q(mid - 17, 24, 35, FOOT - 24); part(leaf, '1a060a 4a141c 7a2028 a03034 c4504a e88870'.split(), 3.0, .9, .9, lambda x, y: -1.5 if (x - mid) % 6 == 0 else 0); b(mid, 9, 1, FOOT - 9, '14060a')
    for y in (20, 38): part({q for q in Q(mid - 17, y, 35, 4) if q in leaf}, STEEL, 2.9); [dot(x, y + 1, STEEL[5]) for x in range(mid - 14, mid + 17, 6)]
    part(E(mid, 29, 7, 6.4) | Q(mid - 4, 33, 9, 5), BONE, 3.6); [part(P((mid + e * 5, 25), (mid + e * 13, 22), (mid + e * 14, 14), (mid + e * 9, 20)), BONE, 3.3) for e in (-1, 1)]
    for x in (mid - 5, mid + 2): dot(x, 28, '14060a', 3, 3); dot(x, 29, 'ff6a3a', 2, 1)
    dot(mid, 33, '14060a', 1, 2); [dot(x, 36, '4a3a34', 1, 2) for x in range(mid - 3, mid + 4, 2)]
    if n == 7: b(left, 5, HOUSE, 2, 'f0faff')
    for i in range(5): glaze(0, FOOT - 5 + i, wide, 1, '02020a' + '%02x' % (40 + i * 34))                              # the foot of the walls lies in the same shade
    lamp(mid, 29, 60, 'f'); keep(f'd_bossdoor_{n}', wide / 2, STAND)


def make_gates():
    for n, wide in WIDE.items(): gate(n, wide)
