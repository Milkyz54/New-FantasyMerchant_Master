"""The little globe that stands for the languages: seas and lands on a ball that leans in its brass ring, on a turned walnut foot. Packed into
Language.png; Language.txt: name x y width height. UI/Language/LanguagePage.cs reads both. Shown at two screen pixels a dot, like ui.py.
Run:  python3 language.py
"""
import math, os
from PIL import Image
from kit import OUT

SEA = ['14304a', '1f4f72', '2f7596', '56a3b4', '9fd4cf']; LAND = ['2c4a24', '45702f', '6a9a3c', '9cc455', 'd6e88a']
BRASS = ['4a2c14', '8a5a22', 'c98f34', 'f0c860', 'fff0b0']; WOOD = ['2a140e', '5c2c1e', '8a4a2a', 'b87842']; EDGE = '24161a'
# lands as round patches: how far east and north they lie, and how large they are, in degrees
LANDS = [(-20, 48, 22), (2, 40, 20), (24, 52, 24), (46, 44, 20), (6, 8, 20), (14, -8, 17), (18, -22, 12), (-66, 40, 20), (-84, 52, 20), (-50, -8, 16), (-54, -24, 12), (70, 22, 14), (88, -26, 14)]
LEAN = math.radians(23)


def rgb(a): return tuple(int(a[i:i + 2], 16) for i in (0, 2, 4)) + (255,)


def land(east, north):
    p = [math.cos(north) * math.sin(east), math.sin(north), math.cos(north) * math.cos(east)]
    for a, h, size in LANDS:
        a, h = math.radians(a), math.radians(h); q = [math.cos(h) * math.sin(a), math.sin(h), math.cos(h) * math.cos(a)]
        if sum(u * v for u, v in zip(p, q)) > math.cos(math.radians(size)): return True
    return False


def globe(w=24, h=28):
    im = Image.new('RGBA', (w, h)); px = im.load(); cx, cy, r = 11.5, 11.5, 8.6
    for y in range(h):
        for x in range(w):
            u, v = (x - cx) / r, (cy - y) / r; d = math.hypot(u, v)
            if d < 1:
                z = math.sqrt(1 - d * d); s, t = u * math.cos(LEAN) - v * math.sin(LEAN), u * math.sin(LEAN) + v * math.cos(LEAN)
                light = -.52 * u + .60 * v + .60 * z; ramp = LAND if land(math.atan2(s, z), math.asin(max(-1, min(1, t)))) else SEA
                k = 0 if light < .02 else 1 if light < .34 else 2 if light < .72 else 3
                if (x, y) in ((8, 7), (9, 7), (8, 8)): k = 4
                px[x, y] = rgb(ramp[k])
            elif d < 1.12: px[x, y] = rgb(EDGE)
            elif d < 1.34:
                turn = math.degrees(math.atan2(v, u)) + 23                          # the ring is open at the upper left, where the light comes in
                if -100 < turn < 92: px[x, y] = rgb(BRASS[3 if turn > 40 else 2 if turn > -40 else 1])
    for (x, y, k) in [(16, 1, 4), (17, 1, 3), (16, 2, 2), (6, 21, 2), (7, 21, 3), (6, 22, 1)]: px[x, y] = rgb(BRASS[k])              # the two pins
    for y, a, b in [(22, 10, 13), (23, 10, 13), (24, 8, 15), (25, 6, 17), (26, 5, 18)]:
        for x in range(a, b + 1): px[x, y] = rgb(BRASS[3 if x == a + 1 else 2 if x < b - 1 else 1] if y < 24 else WOOD[3 if y == 24 else 2 if x < 12 else 1])
    solid = {(x, y) for x in range(w) for y in range(h) if px[x, y][3]}
    for x in range(w):
        for y in range(h):
            if (x, y) not in solid and any((x + i, y + j) in solid for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1))): px[x, y] = rgb(EDGE)
    return im


if __name__ == '__main__':
    g = globe(); sheet = Image.new('RGBA', (32, 32)); sheet.paste(g, (2, 2)); sheet.save(os.path.join(OUT, 'Language.png'))
    open(os.path.join(OUT, 'Language.txt'), 'w', newline='\n').write(f'globe 2 2 {g.width} {g.height}\n')
