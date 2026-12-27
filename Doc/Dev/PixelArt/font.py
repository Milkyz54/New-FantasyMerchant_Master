"""The lettering of the game: a small pixel alphabet drawn here and written as a real font, so every panel can use it at any size.
Ten drawn pixels make one em: capitals are 7 high, small letters 5, tails hang 2 below. Crisp at sizes 20, 30, 40. Run:  python3 font.py
"""
import os, struct
import letters
from kit import OUT

# Rows from the top of the capitals; a letter may have 7 rows, or 9 with a tail.
T = {
'A': '.##. #..# #..# #### #..# #..# #..#', 'B': '###. #..# #..# ###. #..# #..# ###.', 'C': '.### #... #... #... #... #... .###', 'D': '###. #..# #..# #..# #..# #..# ###.',
'E': '#### #... #... ###. #... #... ####', 'F': '#### #... #... ###. #... #... #...', 'G': '.### #... #... #.## #..# #..# .###', 'H': '#..# #..# #..# #### #..# #..# #..#',
'I': '### .#. .#. .#. .#. .#. ###', 'J': '..## ...# ...# ...# ...# #..# .##.', 'K': '#..# #..# #.#. ##.. #.#. #..# #..#', 'L': '#... #... #... #... #... #... ####',
'M': '#...# ##.## #.#.# #.#.# #...# #...# #...#', 'N': '#...# ##..# ##..# #.#.# #..## #..## #...#', 'O': '.##. #..# #..# #..# #..# #..# .##.', 'P': '###. #..# #..# ###. #... #... #...',
'Q': '.##. #..# #..# #..# #..# #.#. .#.#', 'R': '###. #..# #..# ###. #.#. #..# #..#', 'S': '.### #... #... .##. ...# ...# ###.', 'T': '##### ..#.. ..#.. ..#.. ..#.. ..#.. ..#..',
'U': '#..# #..# #..# #..# #..# #..# .##.', 'V': '#...# #...# #...# #...# .#.#. .#.#. ..#..', 'W': '#...# #...# #...# #.#.# #.#.# ##.## #...#', 'X': '#...# #...# .#.#. ..#.. .#.#. #...# #...#',
'Y': '#...# #...# .#.#. ..#.. ..#.. ..#.. ..#..', 'Z': '#### ...# ..#. ..#. .#.. #... ####',
'a': '.... .... .##. ...# .### #..# .###', 'b': '#... #... ###. #..# #..# #..# ###.', 'c': '... ... .## #.. #.. #.. .##', 'd': '...# ...# .### #..# #..# #..# .###',
'e': '.... .... .##. #..# #### #... .###', 'f': '.## #.. ### #.. #.. #.. #..', 'g': '.... .... .### #..# #..# #..# .### ...# .##.', 'h': '#... #... ###. #..# #..# #..# #..#',
'i': '# . # # # # #', 'j': '.# .. .# .# .# .# .# .# #.', 'k': '#... #... #..# #.#. ##.. #.#. #..#', 'l': '#. #. #. #. #. #. .#',
'm': '..... ..... ####. #.#.# #.#.# #.#.# #.#.#', 'n': '.... .... ###. #..# #..# #..# #..#', 'o': '.... .... .##. #..# #..# #..# .##.', 'p': '.... .... ###. #..# #..# #..# ###. #... #...',
'q': '.... .... .### #..# #..# #..# .### ...# ...#', 'r': '... ... #.# ##. #.. #.. #..', 's': '.... .... .### #... .##. ...# ###.', 't': '#.. #.. ### #.. #.. #.. .##',
'u': '.... .... #..# #..# #..# #..# .###', 'v': '..... ..... #...# #...# .#.#. .#.#. ..#..', 'w': '..... ..... #...# #.#.# #.#.# #.#.# .#.#.', 'x': '.... .... #..# #..# .##. #..# #..#',
'y': '.... .... #..# #..# #..# #..# .### ...# .##.', 'z': '.... .... #### ..#. .#.. #... ####',
'0': '.##. #..# #..# #..# #..# #..# .##.', '1': '.#. ##. .#. .#. .#. .#. ###', '2': '.##. #..# ...# ..#. .#.. #... ####', '3': '###. ...# ...# .##. ...# ...# ###.', '4': '#..# #..# #..# #### ...# ...# ...#',
'5': '#### #... ###. ...# ...# ...# ###.', '6': '.##. #... #... ###. #..# #..# .##.', '7': '#### ...# ..#. ..#. .#.. .#.. .#..', '8': '.##. #..# #..# .##. #..# #..# .##.', '9': '.##. #..# #..# .### ...# ...# .##.',
'.': '. . . . . . #', ',': '.. .. .. .. .. .# .# #.', ':': '. . # . . # .', ';': '.. .. .# .. .. .# .# #.', '!': '# # # # # . #', '?': '.##. #..# ...# ..#. .#.. .... .#..', "'": '# #', '"': '#.# #.#',
'(': '.# #. #. #. #. #. .#', ')': '#. .# .# .# .# .# #.', '[': '## #. #. #. #. #. ##', ']': '## .# .# .# .# .# ##', '{': '.## .#. .#. #.. .#. .#. .##', '}': '##. .#. .#. ..# .#. .#. ##.',
'-': '... ... ... ### ... ... ...', '+': '..... ..#.. ..#.. ##### ..#.. ..#.. .....', '=': '.... .... #### .... #### .... ....', '_': '.... .... .... .... .... .... .... ####', '/': '...# ...# ..#. ..#. .#.. .#.. #...', '\\': '#... #... .#.. .#.. ..#. ..#. ...#',
'*': '..... #.#.# .###. ##### .###. #.#.#', '#': '.#.#. .#.#. ##### .#.#. ##### .#.#. .#.#.', '%': '##..# ##.#. ...#. ..#.. .#... .#.## #..##', '&': '.##.. #..#. #.#.. .#... #.#.# #..#. .##.#', '@': '.###. #...# #.### #.#.# #.### #.... .###.',
'$': '..#.. .#### #.#.. .###. ..#.# ####. ..#..', '<': '... ..# .#. #.. .#. ..# ...', '>': '... #.. .#. ..# .#. #.. ...', '^': '.#. #.#', '|': '# # # # # # # #', '`': '#. .#', '~': '..... ..... .#..# #.#.# #..#.',
'\u2014': '...... ...... ...... ###### ...... ......', '\u2013': '.... .... .... #### .... ....', '\u2500': '...... ...... ...... ###### ...... ......', '\u2212': '.... .... .... #### .... ....', '\u00b7': '. . . # . . .', '\u2022': '.. .. ## ## .. .. ..', '\u2026': '..... ..... ..... ..... ..... ..... #.#.#',
'\u2019': '.# .# #.', '\u2018': '.# #. #.', '\u201c': '.#.# #.#. #.#.', '\u201d': '.#.# .#.# #.#.', '\u00d7': '..... ..... #...# .#.#. ..#.. .#.#. #...#', '\u00b0': '.#. #.# .#.', '\u00a7': '.## #.. .#. #.# .#. ..# ##.',
'\u2192': '...... ...#.. ....#. ###### ....#. ...#..', '\u2190': '...... ..#... .#.... ###### .#.... ..#...', '\u2191': '..... ..#.. .###. #.#.# ..#.. ..#.. ..#..', '\u2193': '..... ..#.. ..#.. ..#.. #.#.# .###. ..#..',
'\u2665': '....... .##.##. ####### ####### .#####. ..###.. ...#...', '\u2764': '....... .##.##. ####### ####### .#####. ..###.. ...#...', '\u2661': '....... .##.##. #..#..# #.....# .#...#. ..#.#.. ...#...',
'\u2605': '...#... ...#... ####### .#####. ..###.. .##.##. .#...#.', '\u2606': '...#... ..#.#.. ###.### .#...#. ..#.#.. .#.#.#. .##.##.', '\u25b6': '#... ##.. ###. #### ###. ##.. #...', '\u25bc': '....... ....... ####### .#####. ..###.. ...#...', '\u25b2': '....... ....... ...#... ..###.. .#####. #######',
'\u2713': '....... ......# .....## #...##. ##.##.. .###... ..#....', '\u2705': '....... ......# .....## #...##. ##.##.. .###... ..#....', '\u2714': '....... ......# .....## #...##. ##.##.. .###... ..#....', '\u2717': '##...## .##.##. ..###.. ..###.. .##.##. ##...##', '\u274c': '##...## .##.##. ..###.. ..###.. .##.##. ##...##',
'\u26a0': '...#... ..#.#.. ..#.#.. .#.#.#. .#...#. #..#..# #######', '\u25a0': '..... ..... ##### ##### ##### ##### #####', '\u25a1': '..... ..... ##### #...# #...# #...# #####', '\u25cf': '..... ..... .###. ##### ##### ##### .###.', '\u25cb': '..... ..... .###. #...# #...# #...# .###.',
'\u2264': '...# ..#. .#.. ..#. ...# .... ####', '\u2265': '#... .#.. ..#. .#.. #... .... ####', '\u00e9': '..#. .#.. .##. #..# #### #... .###', '\u00c9': '..#. #### #... ###. #... #... ####',
}
PIX, EM, UP, DOWN = 100, 1000, 900, -250


def boxes(rows):
    """The drawn pixels as as few rectangles as a simple sweep finds."""
    left = {(x, y) for y, r in enumerate(rows) for x, v in enumerate(r) if v == '#'}; out = []
    while left:
        x, y = min(left, key=lambda p: (p[1], p[0])); w = 1
        while (x + w, y) in left: w += 1
        h = 1
        while all((x + i, y + h) in left for i in range(w)): h += 1
        left -= {(x + i, y + j) for i in range(w) for j in range(h)}; out.append((x, y, w, h))
    return out


def glyph(rows, up=0, left=0):
    """up: rows above the top of the capitals; left: dots to the left of where the letter before it ends."""
    rs = boxes(rows)
    if not rs: return b'', (0, 0, 0, 0)
    pts = []; ends = []
    for x, y, w, h in rs:
        a, e, top, foot = (x - left) * PIX, (x + w - left) * PIX, (7 + up - y) * PIX, (7 + up - y - h) * PIX; pts += [(a, foot), (a, top), (e, top), (e, foot)]; ends.append(len(pts) - 1)
    box = (min(p[0] for p in pts), min(p[1] for p in pts), max(p[0] for p in pts), max(p[1] for p in pts)); d = struct.pack('>hhhhh', len(rs), *box) + b''.join(struct.pack('>H', n) for n in ends) + struct.pack('>H', 0) + b'\x01' * len(pts)
    for k in (0, 1):
        last = 0
        for p in pts: d += struct.pack('>h', p[k] - last); last = p[k]
    return d + b'\0' * (-len(d) % 4), box


def write(path, family='Merchant Pixel'):
    more = {c: v for c, v in letters.drawings().items() if c not in T}; more.update({c: (T[like].split(), 0, 0, None) for c, like in letters.SAME.items()})
    names = [None, ' ', '\u00a0', '\u200b'] + sorted([*T, *more]); glyphs = []; adv = []           # 200b: a place where a line may be broken, without room of its own
    for n in names:
        up = left = 0; room = 0 if n == '\u200b' else None
        if n in more: rows, up, left, room = more[n]
        else: rows = ['#####'] + ['#...#'] * 5 + ['#####'] if n is None else [] if n in ' \u00a0\u200b' else T[n].split()
        glyphs.append(glyph(rows, up, left)); adv.append((room if room is not None else max(map(len, rows)) + 1 if rows else 3) * PIX)
    glyf = b''; loca = [0]
    for d, _ in glyphs: glyf += d; loca.append(len(glyf))
    codes = {ord(n): i for i, n in enumerate(names) if n}; segs = []
    for code in sorted(codes):
        if segs and code == segs[-1][1] + 1 and codes[code] - code == segs[-1][2]: segs[-1][1] = code
        else: segs.append([code, code, codes[code] - code])
    segs.append([0xffff, 0xffff, 1]); n = len(segs); p2 = 1
    while p2 * 2 <= n: p2 *= 2
    H = lambda *v: struct.pack('>%dH' % len(v), *[q & 0xffff for q in v]); sub = H(n * 2, p2 * 2, p2.bit_length() - 1, n * 2 - p2 * 2) + H(*[s[1] for s in segs]) + H(0) + H(*[s[0] for s in segs]) + H(*[s[2] for s in segs]) + H(*[0] * n); sub = H(4, len(sub) + 6, 0) + sub
    cmap = H(0, 2) + H(0, 3) + struct.pack('>I', 20) + H(3, 1) + struct.pack('>I', 20) + sub; bx = [q[1] for q in glyphs if q[0]]; box = (min(q[0] for q in bx), min(q[1] for q in bx), max(q[2] for q in bx), max(q[3] for q in bx)); count = len(glyphs)
    text = {1: family, 2: 'Regular', 3: family + ' 1.0', 4: family, 5: 'Version 1.0', 6: family.replace(' ', '')}; blob = b''; rec = b''
    for k, v in text.items(): e = v.encode('utf-16-be'); rec += H(3, 1, 0x409, k, len(e), len(blob)); blob += e
    tables = {
        'OS/2': struct.pack('>HhHHHhhhhhhhhhhh', 4, sum(adv) // count, 400, 5, 0, 650, 600, 0, 75, 650, 600, 0, 350, 50, 300, 0) + bytes(10) + struct.pack('>IIII', 1, 0, 0, 0) + b'MRCH' + struct.pack('>HHHhhhHHIIhhHHH', 0x40, 32, 0xffff, UP, DOWN, 0, UP, -DOWN, 1, 0, 500, 700, 0, 32, 1),
        'cmap': cmap, 'glyf': glyf, 'head': struct.pack('>IIIIHHQQhhhhHHhhh', 0x10000, 0x10000, 0, 0x5F0F3CF5, 3, EM, 3800000000, 3800000000, *box, 0, 8, 2, 1, 0),
        'hhea': struct.pack('>IhhhHhhhhhhhhhhhH', 0x10000, UP, DOWN, 0, max(adv), 0, 0, box[2], 1, 0, 0, 0, 0, 0, 0, 0, count), 'hmtx': b''.join(struct.pack('>Hh', a, g[1][0]) for a, g in zip(adv, glyphs)),
        'loca': b''.join(struct.pack('>I', v) for v in loca), 'maxp': struct.pack('>IHHHHHHHHHHHHHH', 0x10000, count, 200, 60, 0, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0), 'name': H(0, len(text), 6 + len(rec)) + rec + blob, 'post': struct.pack('>IIhhIIIII', 0x30000, 0, -150, 50, 0, 0, 0, 0, 0)}
    pad = lambda d: d + b'\0' * (-len(d) % 4); total = lambda d: sum(struct.unpack('>%dI' % (len(pad(d)) // 4), pad(d))) & 0xffffffff; k = len(tables); p2 = 1
    while p2 * 2 <= k: p2 *= 2
    head = struct.pack('>IHHHH', 0x10000, k, p2 * 16, p2.bit_length() - 1, k * 16 - p2 * 16); at = 12 + 16 * k; rows = b''; body = b''; where = 0
    for name in sorted(tables): d = tables[name]; where = at if name == 'head' else where; rows += name.encode() + struct.pack('>III', total(d), at, len(d)); body += pad(d); at += len(pad(d))
    data = bytearray(head + rows + body); struct.pack_into('>I', data, where + 8, (0xB1B0AFBA - total(bytes(data))) & 0xffffffff); open(path, 'wb').write(data)


if __name__ == '__main__':
    for own in ('', '-zh-Hant', '-ja'): write(os.path.join(OUT, f'MerchantPixel{own}.ttf'))              # the same letters; the .meta files say whose Chinese signs are asked for first
