"""The kiss: the couple of couple.py up close. Their heads are round, so they can turn to each other, tilt, close their eyes and
meet without a jump. Every person makes the same movement on the same bones; only hair, colours and clothes differ.
"""
import io, math, os, struct
from multiprocessing import Pool
from PIL import Image
import couple, kit
from clay import noise
from couple import CHIN, PEARL, GOLD, Body, Head, bare_arm, clip1, coat_arm, curve, ease, gown, hand, head, face, nail, reach, sleeve, suit
from forge import Fine, folds, hide

STAGE_W, STAGE_H, SIZE = 250, 236, 1.52                                   # one frame on the stage, and stage pixels to a unit
K = SIZE * couple.K; W, H = round(STAGE_W * couple.K), round(STAGE_H * couple.K)        # drawn pixels to a unit; one frame as drawn
FRAMES = 48                                                               # 24 the lips touch | 30 to 34 they stay | 46 brow against brow, smiling
OY, LIPS = 34 / SIZE, 178 / SIZE                                          # the lips are always over this column, so the game only has to bring two pictures together


def between(keys, f):
    """A value that passes through (frame, value) points without stopping at them and without swinging past them."""
    x, y = zip(*keys); n = len(keys)
    if f <= x[0] or f >= x[-1]: return y[0] if f <= x[0] else y[-1]
    d = [(y[i + 1] - y[i]) / (x[i + 1] - x[i]) for i in range(n - 1)]; m = [0] + [0 if a * b <= 0 else 2 * a * b / (a + b) for a, b in zip(d, d[1:])] + [0]; i = max(k for k in range(n - 1) if x[k] <= f); w = x[i + 1] - x[i]; t = (f - x[i]) / w
    return y[i] * (1 + 2 * t) * (1 - t) ** 2 + m[i] * w * t * (1 - t) ** 2 + y[i + 1] * t * t * (3 - 2 * t) + m[i + 1] * w * t * t * (t - 1)


MOUTH, LEVEL = (31.2, 17), [(0, 82 + CHIN), (16, 82 + CHIN), (23, 84 + CHIN)]      # where the lips are on the head, and how high both mouths are when they meet


# in steps of two frames: how far the head is turned, nods and leans to its shoulder, where it is, how open the eyes are
MOVES = {'hero': dict(turn=[(0, 22), (7, 56), (12, 68), (16, 70), (23, 66)], nod=[(0, 1), (7, 2), (12, 6), (15, 8), (18, 7), (23, 11)], roll=[(0, 0), (6, -3), (12, -10), (15, -13), (18, -11), (23, -5)],
                      x=[(0, 0), (8, 2), (12, 5), (15, 6.4), (18, 5.6), (23, 3)], y=[(0, CHIN), (23, CHIN)], eyes=[(0, 1), (6, .95), (9, .70), (12, 0), (23, 0)], smile=[(0, 1), (7, .5), (12, 0), (19, 0), (23, 1)], pout=[(0, 0), (8, .1), (12, .3), (18, .3), (21, 0)], meet=[(0, 0), (12, 1), (23, 1)], hand=[(0, 0), (3, .08), (10, .92), (12, 1), (23, 1)]),
         'spouse': dict(turn=[(0, 22), (7, 50), (12, 60), (16, 62), (23, 62)], nod=[(0, 0), (7, -2), (12, -7), (15, -9), (18, -8), (23, 7)], roll=[(0, 0), (6, 3), (12, 11), (15, 15), (18, 13), (23, 5)],
                        x=[(0, 0), (8, 1.6), (12, 4), (15, 5), (18, 4.4), (23, 3)], y=[(0, CHIN), (23, CHIN)], eyes=[(0, 1), (7, .95), (9, .78), (12, 0), (23, 0)], smile=[(0, 1), (7, .6), (12, 0), (19, 0), (23, 1)], pout=[(0, 0), (8, .1), (12, .3), (18, .3), (21, 0)], meet=[(0, 0), (12, 1), (23, 1)], hand=[(0, 0), (12, 1), (23, 1)])}


def posed(side, f):
    m = {k: between(v, f / 2) for k, v in MOVES[side].items()}; h = Head(Fine(STAGE_W / SIZE, STAGE_H / SIZE, K), 0, OY, m['turn'], m['nod'], m['roll'], m['x'], m['y'], m['eyes'], m['smile'], m['pout']); h.m = m; x, y, _ = h.at(*MOUTH); h.ox = LIPS - x; h.y += (OY + between(LEVEL, f / 2) - y) * m['meet']; return h


class Turned:
    def __init__(s, a, px, py): s.a, s.px, s.py = math.radians(a), px, py
    def __call__(s, x, y): u, v = x - s.px, y - s.py; return s.px + u * math.cos(s.a) - v * math.sin(s.a), s.py + u * math.sin(s.a) + v * math.cos(s.a)


def frame(q, side, f):
    h = posed(side, f); c, m = h.c, h.m; lean = 2 + m['x'] * .9; g = Body(c, h.ox, OY, lean); front = side == 'hero'; t = m['hand']
    # the hero's hand rises to the other's cheek; the other's goes round the hero's waist
    start, end = ((108, 131), (131, 111)) if front else ((108, 131), (124, 126)); at = (start[0] + (end[0] - start[0]) * t, start[1] + (end[1] - start[1]) * t + 5 * math.sin(t * math.pi)); angle = (6 - 54 * t) if front else 6 + 10 * t; at = Turned(-lean, 82, 210)(*at); angle -= lean
    if q.lady: gown(g, q); sleeve(g, q, 101, 109, 1, 9.6); bare_arm(g, q, ((62, 113), reach((62, 113), at, 31, 34)), at, angle, 22); hand(g, q.skin, *at, angle, .18 * t, 30, .06, .96, nail(q)); sleeve(g, q, 62, 111, 28)
    else: suit(g, q); g.g(-2, flat=.7, gain=.8, tex=hide(.36, 10, 40, 6)).limb(couple.NAVY, *curve((102, 112, 8), (110, 128, 7), (113, 141, 5.6))); back = (at[0] - 11 * math.cos(math.radians(angle)), at[1] - 11 * math.sin(math.radians(angle))); coat_arm(g, q, ((61, 113), reach((61, 113), back, 31, 27)), at, angle, 22); hand(g, q.skin, *at, angle, .18 * t, 30, .06, 1.0, nail(q))
    c.pose(0, 0, 0); x, y = Turned(lean, 82, 210)(82, 104); X, Y, _ = h.at(-7, 18); c.lump(z=-14, flat=.7, soft=3, lit=.35).limb(q.skin, (X, Y, 8.6), (h.ox + x, OY + y, 9.4)); on = head(c, q, h); c.fire(couple.SUN); couple.swept_clean(c); face(h, q, on); return kit.im


# ---- what is laid over a frame: glasses, a patch, the veil ---------------------------------------------------------------------
def worn(job): kind, f = job; return couple.put_on(kind, posed('hero', f))


def veil(job):
    """Tulle, pinned behind the flowers, over the back of the head and down. Sheer, so only the game can lay it over the hair."""
    side, f = job; h = posed(side, f); seen = [0] * (W * H); n, m, k = 420, 620, K
    for i in range(n + 1):
        c = i / n; b = math.radians(-4 - 78 * c); start = (-.02 - .10 * c, -math.cos(b), math.sin(b)); end = math.radians(-180 + 78 * c); stop = (math.cos(end), 0, math.sin(end)); fold = 60 + 60 * max(0, math.sin(c * 23 + noise(c * 4, 1, 2) * 3)) + 24 * max(0, math.sin(c * 57 + noise(c * 9, 3, 2) * 3)); far = (.12 + .88 * (1 - c)) * 34; edge = (1 - c) * 60; back = h.ox * k
        for j in range(m):
            t = min(1, j / 200); d = max(0, j - 200) * .34; q = [u + (v - u) * t for u, v in zip(start, stop)]; e = math.hypot(*q); r = (38.6 + 3 * t) / e; X, Y, z = h.at(q[0] * r - 3, q[1] * r - 5, q[2] * r)
            if z < -9 and t > .3: continue
            X = int((X - far * (d / 100) ** .72 - 1.3 * math.sin(d * .09 + c * 6 + f * .13) * min(1, d / 20)) * k); Y = int((Y + d) * k)      # from here it falls, whatever the head does
            if not (0 <= X < W - 1 and 0 <= Y < H - 1): continue
            v = fold * min(1, .55 + t * .9) + (50 if t < .04 or c > .994 else 0)
            if edge < 5: s_ = (j * .055) % 1; v += 90 if abs(edge - 2.6 - 1.8 * math.sin(s_ * math.pi)) < .34 or math.hypot(edge - 1.7, (s_ - .5) * 2) < .55 else 16
            for p in (Y * W + X, Y * W + X + 1, Y * W + X + W):
                if seen[p] < v: seen[p] = v
    im = Image.new('RGBA', (W, H)); im.putdata([(255, 250, 252, min(236, int(v) // 14 * 14)) if v else (0, 0, 0, 0) for v in seen]); return im


def picture(job): name, args, side, f = job; return couple.packed(couple.grown(couple.coded(frame(couple.Look(*args), side, f))))
def layer(job): what, *rest = job; return couple.packed(couple.grown((worn if what == 'worn' else veil)(rest)))


def make_kiss(only=None):
    with Pool(5) as pool:
        for name, q in couple.jobs():
            if not only or name in only: couple.bind('kiss_' + name, pool.map(picture, [(name, q, 'hero' if name.startswith('hero') else 'spouse', f) for f in range(FRAMES)], chunksize=2))
        if not only or 'worn' in only:
            for kind in ('glasses', 'patch'): couple.bind('kiss_' + kind, pool.map(layer, [('worn', kind, f) for f in range(FRAMES)], chunksize=4))
            for side in ('hero', 'spouse'): couple.bind('kiss_veil_' + side, pool.map(layer, [('veil', side, f) for f in range(FRAMES)], chunksize=2))


if __name__ == '__main__':
    import sys
    make_kiss(sys.argv[1:])
