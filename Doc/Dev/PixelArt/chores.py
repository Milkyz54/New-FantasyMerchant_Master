"""The small things of farm work: what falls from the hands, what an animal eats out of them, and the hearts of one that is stroked.
World/WorldArms.cs and Farm/AnimalPetHeartPopupRunner.cs show them. Then the angler's things, in the third sheet: World/WorldAngling.cs."""
import math
from kit import b, begin, keep

EDGE = '3a1c2c'


def rows(name, lines, colours, px, py):
    """A picture written down row by row; every letter is a colour, a dot is nothing."""
    begin(len(lines[0]), len(lines))
    for y, line in enumerate(lines):
        for x, c in enumerate(line):
            if c != '.': b(x, y, 1, 1, colours[c])
    keep(name, px, py)


def rod(name, shaft, grip, reel):
    """A long rod held by its grip, as it lies in the hand: straight, bent by a bite, and bent by the pull. The line is drawn in the game."""
    for k, bend in enumerate((0, 7, 13)):
        begin(46, 44); way = []
        for i in range(-10, 77):                                                  # half pixels along the rod, the grip is at 0
            s = max(0, i / 76); d = bend * s ** 2.3 * .707; way.append((i / 2, 6 + i * .3535 + d, 37 - i * .3535 + d))
        for i, x, y in way: w = 3 if i < 4 else 2; b(x - (w > 2), y - (w > 2) + 1, w, w, (grip if i < 4 else shaft)[0])
        for i, x, y in way: b(x - (i < 4), y - (i < 4), 2 if i < 4 else 1, 2 if i < 4 else 1, (grip if i < 4 else shaft)[1 + (i < 4 and int(i) % 3 == 0 or i >= 4 and int(i) % 9 < 2)])
        x, y = next((x, y) for i, x, y in way if i == 6)
        for v, row in enumerate(('.ee.', 'eabe', 'ebce', '.ee.')):
            for u, c in enumerate(row):
                if c != '.': b(x + u, y + 1 + v, 1, 1, reel['eabc'.index(c)])
        keep(f'rod_{name}-{k}', 13, 40)


def make_tackle():
    rod('FishingRod', ('2c1712', '9a5a34', 'e4b06e'), ('4a2c1c', 'c89058', 'f0c888'), ('241c28', 'c8ccd8', '8088a0', '50546c'))
    rod('RareFishingRod', ('121a38', '3c5cae', 'a8d4f0'), ('6a3c10', 'e0a030', 'ffe28a'), ('3a2410', 'fff0a8', 'e8b040', 'a86c1c'))
    bob = {'k': '3a1c2c', 'c': 'fff4d8', 'R': 'ff8a6a', 'r': 'e0402e', 'd': '9c1f28', 'w': 'ffffff', 's': 'c4d4e0', 'f': 'd8f6f4'}
    rows('bob-0', ('...c...', '...c...', '..kkk..', '.kRrrk.', '.krrdk.', '.kwwsk.', 'f.wws.f', '.fffff.'), bob, 3, 7)
    rows('bob-1', ('...c...', '...c...', '..kkk..', 'f.Rrd.f', '.fffff.'), bob, 3, 4)
    rows('bob_air', ('..c..', '..c..', '.kkk.', 'kRrrk', 'krrdk', 'kwwsk', '.kwk.', '..c..'), bob, 2, 1)
    star = {'a': 'ffffff', 'b': 'fff0a0', 'c': 'ffc84a'}
    rows('w_star-0', ('...b...', '...a...', '..bab..', 'baaaaab', '..bab..', '...a...', '...b...'), star, 3, 3)
    rows('w_star-1', ('..c..', '..b..', 'cbabc', '..b..', '..c..'), star, 2, 2)
    rows('w_star-2', ('.c.', 'cbc', '.c.'), star, 1, 1)


def make_chores():
    rows('w_seed', ('.ee.', 'eaBe', 'ebbe', '.ee.'), {'e': '4a2a1c', 'a': 'fbe2a0', 'B': 'e2b45c', 'b': 'c08a3c'}, 2, 2)
    rows('w_soil', ('.a.', 'abb', '.b.'), {'a': 'a86c44', 'b': '6e3f2c'}, 1, 1)
    rows('w_crumb', ('ab', 'bc'), {'a': 'fff0a8', 'b': 'e8bc48', 'c': 'a8742c'}, 1, 1)
    rows('w_drop', ('.a.', '.a.', 'abc', 'bbc', '.c.'), {'a': 'e8fbff', 'b': '7accf0', 'c': '3a86c4'}, 1, 3)
    heart = {'e': '6a1838', 'r': 'e83c62', 'd': 'b02450', 'p': 'ff88a0', 'w': 'fff0f0'}
    rows('w_heart-0', ('.eee.eee.', 'ewprerrre', 'epprrrrde', 'erprrrrde', 'errrrrdde', '.errrdde.', '..erdde..', '...ede...', '....e....'), heart, 4, 5)
    rows('w_heart-1', ('.ee.ee.', 'ewperre', 'eprrrde', 'errrdde', '.errde.', '..ede..', '...e...'), heart, 3, 4)
    straw = {'e': '7a4a1c', 'a': 'fff0a0', 'b': 'f0c44c', 'c': 'c08a2c'}
    rows('hand_StrawFeed-0', ('...e..e...e..', '..ebeeae.ebe.', '.ecaebebeaeae', 'eaebabcbabcbe', '.ebcabababce.', 'eabacbabcabae', '.ecbababcbbe.', '..eccbcbcce..', '...eeeeeee...'), straw, 6, 8)
    rows('hand_StrawFeed-1', ('......e......', '...e.eae.e...', '..eaebebeae..', '..ebabcbabe..', '.eabcbabcbae.', '..eccbcbcce..', '...eeeeeee...'), straw, 6, 6)
    rows('hand_StrawFeed-2', ('....e...e....', '...eaeeebe...', '..ecbabcbae..', '...eeeeeee...'), straw, 6, 3)
    bloom = {'e': '4a2038', 'p': 'ff9cc0', 'P': 'd85a94', 'y': 'ffd84c', 'v': 'b48cf0', 'V': '7a54c4', 'o': 'ffb050', 'O': 'd87828', 'g': '6aae4c', 'G': '3a7038'}
    rows('hand_FlowerFeed-0', ('...ee...ee...', '..eppe.evve..', '.eppyPevyvVe.', '..ePPeeevVee.', '.eeooegeevvVe', 'eoyoOeppevyVe', '.eOOegpyPeVe.', '..egGGePegGe.', '...eeeeeeee..'), bloom, 6, 8)
    rows('hand_FlowerFeed-1', ('.....ee......', '..eeeppe.ee..', '.eooepyPevve.', 'eoyoOePevyvVe', '.eOOegGgevVe.', '..egGGgGgee..', '...eeeeeee...'), bloom, 6, 6)
    rows('hand_FlowerFeed-2', ('...ee..ee....', '..eppeevve...', '.egPPGgVVge..', '..eeeeeeee...'), bloom, 6, 3)
