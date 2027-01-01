"""Nightpaw for the achievements: the head, the bow and the fur of the game's own model (Doc/Dev/PixelArt/lantern_coach.py), a size smaller so that there is
room for a crown and a coin; eyes, nose and moon are set dot by dot for this size.
"""
import math
import studio  # noqa: F401
import kit
import lantern_coach as coach
from deepfish import curve
from forge import Fine
from kit import b, l, o
from leaves import ramp

INK, GOLD = coach.INK, ramp('5a2a10 96541a cc8a24 f4bc3c ffe284 fffbd6')


def eye(x, y, shut=False, side=0, glad=False):
    x, y = round(x), round(y)
    if glad: [b(x - 5 + i, y + d, 1, 2, INK) for i, d in enumerate((2, 1, 0, -1, -1, -1, -1, 0, 1, 2))]; return
    if shut: [b(x - 5 + i, y + d, 1, 2, INK) for i, d in enumerate((0, 1, 2, 3, 3, 3, 3, 2, 1, 0))]; return
    half = (2, 4, 5, 6, 6, 6, 6, 6, 6, 6, 5, 4, 2); n = len(half)
    for j, w in enumerate(half):
        yy = y - n // 2 + j; b(x - w, yy, w * 2, 1, INK)
        if 1 <= j < n - 1: b(x - w + 1, yy, w * 2 - 2, 1, 'b2541c' if j < 3 else 'de8420' if j < 5 else 'f7b330' if j < 8 else 'ffd65c' if j < 10 else 'fff0a4')
    for j, w in enumerate((2, 3, 3, 3, 3, 3, 3, 2)): b(x - w + side, y - 5 + j, w * 2, 1, INK)
    b(x - 4 + side, y - 5, 2, 1, 'ffffff'); b(x - 5 + side, y - 4, 4, 2, 'ffffff'); b(x - 4 + side, y - 2, 2, 1, 'ffffff'); b(x + 1 + side, y + 1, 2, 2, 'ffffff'); b(x - 2 + side, y + 4, 2, 1, 'fffbe0')


def face(x, y, K, shut=False, smile=True, side=0, turn=0, glad=False, moon=True):
    """Everything on the face; x, y is the middle of the head in dots."""
    at = lambda a, e: (x + a * K, y + e * K)
    for s in (-1, 1):
        X, Y = at(s * 14 + turn, 2.6); eye(X, Y, shut, side, glad); X, Y = at(s * 23 + turn, 11.4); X, Y = round(X), round(Y); b(X - 2, Y - 1, 5, 1, 'e87aa4'); b(X - 3, Y, 6, 2, 'f78fae')
    X, Y = at(turn, 8.4); X, Y = round(X), round(Y); b(X - 2, Y, 4, 1, 'ff8fa4'); b(X - 1, Y + 1, 2, 1, 'd8506e'); b(X - 1, Y, 1, 1, 'ffd2d6')
    b(X - 3, Y + 3, 2, 1, INK); b(X + 1, Y + 3, 2, 1, INK); b(X - 4, Y + 2, 1, 1, INK); b(X + 3, Y + 2, 1, 1, INK); b(X - 1, Y + 2, 2, 1, INK)
    if smile: b(X - 1, Y + 3, 2, 2, 'e0566e'); b(X - 1, Y + 5, 2, 1, 'b83a56')
    if moon:
        X, Y = at(turn * .7, -10); X, Y = round(X), round(Y)
        for j, (a, w) in enumerate(((2, 3), (1, 3), (0, 3), (0, 2), (0, 3), (1, 4), (2, 3))): b(X - 3 + a, Y - 3 + j, w, 1, 'fff0a0' if j < 3 else 'ffd95e' if j < 5 else 'f2ae38')


def cat(W, H, x, y, K=.82, more=None, body=True, shut=False, smile=True, side=0, turn=0, tilt=0, bow=True, glad=False, moon=True, whisk=True, line=True, after=None):
    """The picture, W x H dots; x, y the middle of its head. more(q, X, Y) puts further things into the model, in its own measure."""
    q = Fine(W / K, H / K, K); X, Y = x / K, y / K
    if body:
        q.lump(z=2).ball(coach.FUR, X, Y + 38, 21, 19); q.lump(z=5).ball(coach.FUR, X, Y + 29, 17, 15)
        for i, (a, n) in enumerate(((-8, 8), (8, 8), (-4, 13), (4, 13), (0, 16))): q.lump(z=26 + i * .3).limb(coach.SOCK, *curve((X + a * .5, Y + 19, 5), (X + a, Y + 19 + n * .5, 4.6), (X + a * .7, Y + 19 + n, .8), n=4))
    if bow: coach.bow(q, X, Y + 22, 50)
    coach.LATE.clear(); coach.head(q, X, Y, 30, tilt=tilt); q.after.clear(); coach.LATE.clear()
    if more: more(q, X, Y)
    q.fire(coach.NIGHT); face(x, y, K, shut, smile, side, turn, glad, moon)
    if bow: X, Y = round(x), round(y + 24.2 * K); b(X - 2, Y + 1, 5, 1, '8a3a1c'); b(X, Y + 2, 1, 2, '5c2414')
    if line: kit.outline(INK)
    if whisk: [l([(x + s * 24 * K, y + (8 + i * 4) * K), (x + s * 33 * K, y + (6 + i * 6.4) * K)], 'e4e8ff', 1) for s in (-1, 1) for i in range(2)]
    if after: after()
    return kit.im
