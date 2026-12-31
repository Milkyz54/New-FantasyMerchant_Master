"""The ground of Pawprint Harbor: a pier in the shape of a crescent moon, the water round it, the mist and the sky behind. Reads the boards, the ways and
the places from Assets/Scripts/Pawprint/PawMap.cs.
    python3 paw_ground.py              writes Ground_Paw.png (1728 x 1152)
    python3 paw_ground.py look FILE    the same into another file"""
import math, multiprocessing, os, random, re, sys
from PIL import Image
from clay import noise
from tudor import tone

HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.normpath(os.path.join(HERE, '../../..')); OUT = os.path.join(ROOT, 'Assets/Resources/PixelArt')
CODE = open(os.path.join(ROOT, 'Assets/Scripts/Pawprint/PawMap.cs'), encoding='utf-8').read(); num = r'(-?[\d.]+)f?'
def tubes(name): return [tuple(map(float, q)) for q in re.findall(r'new\[\] \{ ' + ', '.join([num] * 5) + r' \}', re.search(r'float\[\]\[\] ' + name + r' =\s*\{(.*?)\n        \};', CODE, re.S).group(1))]
def spot(name): return tuple(map(float, re.search(r'\b' + name + r' = new\(' + num + ', ' + num + r'\)', CODE).groups()))
X0, Y0, WIDE, HIGH = map(float, re.search(r'Painted = new\(' + ', '.join([num] * 4) + r'\)', CODE).groups()); SKY = float(re.search(r'Horizon = ' + num, CODE).group(1))
LAND, DECKS = tubes('Land'), tubes('Decks'); ROUND = float(re.search(r'Round = ' + num, CODE).group(1)); PPU = 24; W, H = round(WIDE * PPU), round(HIGH * PPU); MOON = (15.5, 21.4)
PLANK = '4c3a4e 77586a 9c7a78 bf9b86 d6b796 e9d2ac f7e8c6'.split(); DECK = '45384e 6c5668 917280 b39288 ccb09a e2ccb0 f4e6ca'.split(); MOSS = '2e4a58 3f6a66 5a8c74 7dac82 a4c998 cce2b4'.split()
SEA = '2a4468 34587c 42708f 5488a2 6ea2b4 92bfc8 c0dede'.split(); POST = '2c2844 403858 5c4c66 7c6674 9c8484'.split(); NIGHT = '2f2f5e 3b3a6e 4b4882 625a98 8676b0 b498c6 dcbcd6 f3dce0'.split(); GOLD = 'c9a878 e8cc94 fbe6b4'.split()
_h = lambda i, j=0, s=0: (lambda v: v - math.floor(v))(math.sin(i * 127.1 + j * 311.7 + s * 74.7) * 43758.5453)
STEP = 4                                                                          # the net on which the distances are measured, in pixels


def tube(x, y, q):
    ax, ay, bx, by, r = q; wx, wy = bx - ax, by - ay; L = wx * wx + wy * wy; t = max(0, min(1, ((x - ax) * wx + (y - ay) * wy) / L)) if L else 0; return r - math.hypot(x - ax - wx * t, y - ay - wy * t)


def shore(x, y):
    most = -99
    for q in LAND: a, b_ = most, tube(x, y, q); near = max(ROUND - abs(a - b_), 0) / ROUND; most = max(a, b_) + near * near * ROUND * .25
    return most


def net():
    """(how far to the edge on boards, the same on a way, which way) for every knot of the net."""
    out = []
    for j in range(H // STEP + 2):
        row = []
        for i in range(W // STEP + 2):
            x, y = X0 + i * STEP / PPU, Y0 + HIGH - j * STEP / PPU; d = [tube(x, y, q) for q in DECKS]; k = max(range(len(d)), key=d.__getitem__); row.append((shore(x, y), d[k], k))
        out.append(row)
    return out


def strip(job):
    j0, j1, grid = job; out = bytearray()
    def at(px, py):
        """Distances at a pixel, between the knots."""
        if py < 0: return -9, -9, 0
        i, j = min(W // STEP, int(px) // STEP), min(H // STEP, int(py) // STEP); u, v = px / STEP - i, py / STEP - j; a, b_, c, d = grid[j][i], grid[j][i + 1], grid[j + 1][i], grid[j + 1][i + 1]
        f = lambda k: (a[k] * (1 - u) + b_[k] * u) * (1 - v) + (c[k] * (1 - u) + d[k] * u) * v; return f(0), f(1), grid[j + (v > .5)][i + (u > .5)][2]
    for py in range(j0, j1):
        for px in range(W):
            x, y = X0 + (px + .5) / PPU, Y0 + HIGH - (py + .5) / PPU
            if y > SKY:
                k = (y - SKY) / (Y0 + HIGH - SKY); g = 5.6 * (1 - k) ** 1.7 + (noise(px / 60, py / 9, 3) - .5) * 1.6 * (1 - k); r = math.hypot(x - MOON[0], y - MOON[1]); g += max(0, 1 - r / 6) * 1.3; c = tone(NIGHT, g)
                if k > .22 and _h(px, py, 9) > .9972: c = tone(NIGHT, 7 if _h(py, px) > .5 else 5.5)
                out += bytes(c[:3]); continue
            land, deck, which = at(px, py); f = max(land, deck)
            if f > 0:
                on = land > .0; wear = noise(px / 26, py / 26, 1)
                if on:
                    row = py // 9; q = px + int(_h(row, 1) * 70); board = q // 64; e = py % 9; j = q % 64; k = 3.4 + (_h(row, board, 2) - .5) * 1.1 + (noise(px / 13, py / 2.0, 5) - .5) * .8 + (wear - .5) * .9
                    if e == 0: k -= 1.5
                    elif e == 1: k += .5
                    if j == 0 and e: k -= 1.2
                    elif j in (3, 60) and e == 4: k -= 1.3
                    ramp = PLANK
                    # moss and small flowers grow between the boards on the side away from the water
                    m = noise(px / 34, py / 30, 7) + max(0, 1.1 - f) * .30 + (noise(px / 3.1, py / 2.7, 11) - .5) * .22 - .86
                    if m > 0 and f > .2: ramp = MOSS; k = 2.6 + (noise(px / 2.6, py / 2.2, 8) - .5) * 3 + m * 3; k = 1.6 if m < .02 else k
                    if m > .02 and _h(px // 2, py // 2, 4) > .988 and f > .3: ramp, k = NIGHT, 6.5
                else:
                    q = DECKS[which]; wx, wy = q[2] - q[0], q[3] - q[1]; L = math.hypot(wx, wy); along = ((x - q[0]) * wx + (y - q[1]) * wy) / L * PPU; e = int(along % 8); n = int(along // 8); k = 3.5 + (_h(n, which, 2) - .5) * 1.3 + (noise(px / 9, py / 9, 5) - .5) * .7
                    if e == 0: k -= 1.7
                    elif e == 1: k += .5
                    if .16 < f < .24 and e in (3, 4): k -= 1.2
                    ramp = DECK
                edge = at(px, py + 2)[:2]
                if max(edge) <= 0: ramp, k = PLANK, 1.4                             # the lip towards the water below
                elif f < .10: k += 1.0
                elif f < .16: k -= .7
                out += bytes(tone(ramp, k)[:3]); continue
            # Under the boards above: the posts they stand on, and their shade on the water.
            up = next((n for n in range(1, 20) if max(at(px, py - n)[:2]) > 0), 0)
            if up:
                post = px % 22 < 5
                if up < 5: k = 2.4 - up * .3; c = tone(POST, k + .8 * (up == 1))
                elif post and up < 18: k = (3, 3.6, 2.6, 1.8, 1)[px % 22] - up * .05; c = tone(POST, k)
                elif up == 18 and post: c = tone(SEA, 5)
                else: c = tone(SEA, .4 + up * .06 + (noise(px / 8, py / 2.4, 6) - .5) * .8)
                out += bytes(c[:3]); continue
            far = min(1, -f / 5); wave = noise(px / 20 + 3 * noise(px / 60, py / 40, 2), py / 4.2, 4); k = 3.1 - 1.3 * far + (wave - .5) * 1.7
            if -f < .10: k = 5.4
            elif -f < .5: k += .7
            mist = max(0, (y - 14.5) / (SKY - 14.5)); k += mist * mist * 3.2
            c = tone(SEA, k); spread = 1.1 + (SKY - y) * .10; m = abs(x - MOON[0]) / spread
            if y > -2 and m < 1 and wave + .25 * _h(px // 5, py // 2, 3) > .70 + .3 * m: c = tone(GOLD, 2 - 1.6 * m)
            if mist > .55: c = tuple(round(a + (b_ - a) * (mist - .55) / .45 * .85) for a, b_ in zip(c, tone(NIGHT, 5.6)))
            out += bytes(c[:3])
    return bytes(out)


def ground():
    grid = net(); jobs = [(j, min(H, j + 48), grid) for j in range(0, H, 48)]
    with multiprocessing.Pool(5) as pool: return Image.frombytes('RGB', (W, H), b''.join(pool.map(strip, jobs)))


if __name__ == '__main__':
    path = sys.argv[2] if sys.argv[1:2] == ['look'] else os.path.join(OUT, 'Ground_Paw.png'); im = ground(); im.save(path, optimize=True); print(path, im.size)
