"""The small things of farm work: what falls from the hands, what an animal eats out of them, and the hearts of one that is stroked.
World/WorldArms.cs and Farm/AnimalPetHeartPopupRunner.cs show them."""
from kit import b, begin, keep

EDGE = '3a1c2c'


def rows(name, lines, colours, px, py):
    """A picture written down row by row; every letter is a colour, a dot is nothing."""
    begin(len(lines[0]), len(lines))
    for y, line in enumerate(lines):
        for x, c in enumerate(line):
            if c != '.': b(x, y, 1, 1, colours[c])
    keep(name, px, py)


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
