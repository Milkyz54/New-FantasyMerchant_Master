"""Makes the Chinese, Japanese and Korean letters of the game out of Fusion Pixel Font (12 px, proportional) by TakWolf, SIL Open Font License 1.1.
https://github.com/TakWolf/fusion-pixel-font - unpack fusion-pixel-font-12px-proportional-ttf-v*.zip somewhere outside the project, then run:

    python fonts.py <folder with the unpacked .ttf files>

What is changed: twelve drawn dots made one em, now ten do, as in Merchant Pixel. So a dot is as large as a dot of the game's own letters at every size.
The signs stand one dot lower, so that their middle is that of the capitals beside them and all of them fits between the lines of Merchant Pixel.
The first font holds all signs as they are written in China, and the Korean ones. The other two hold only the signs that Taiwan and Japan draw in another
way; whatever is missing there is taken from the first one, in the order that stands in the .meta files of MerchantPixel*.ttf. Left out: Latin letters, which the game has itself,
private signs and those outside the first 65,536.
"""
import os, struct, sys

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.normpath(os.path.join(HERE, '..', '..', '..', 'Assets', 'Resources', 'PixelArt'))
FROM = {'zh-Hans': 'zh_hans', 'zh-Hant': 'zh_tw', 'ja': 'ja'}
DOT = 100
EM, UP, DOWN = 1000, 900, -250                                             # those of Merchant Pixel (Doc/Dev/PixelArt/font.py)


class Font:
    """Reads what is needed of a TrueType font."""
    def __init__(self, path):
        d = open(path, 'rb').read(); self.t = t = {}
        for i in range(struct.unpack('>H', d[4:6])[0]):
            tag, _, at, size = struct.unpack('>4sIII', d[12 + 16 * i:28 + 16 * i]); t[tag.decode()] = d[at:at + size]
        self.count = struct.unpack('>H', t['maxp'][4:6])[0]; k = struct.unpack('>H', t['hhea'][34:36])[0]
        m = struct.unpack('>' + 'Hh' * k, t['hmtx'][:4 * k]); rest = struct.unpack('>%dh' % (self.count - k), t['hmtx'][4 * k:4 * k + 2 * (self.count - k)])
        self.metric = [(m[2 * i], m[2 * i + 1]) for i in range(k)] + [(m[2 * k - 2], v) for v in rest]
        assert struct.unpack('>h', t['head'][50:52])[0] == 1, 'short offsets'
        self.loca = struct.unpack('>%dI' % (self.count + 1), t['loca'][:4 * self.count + 4]); self.cmap = self.codes(t['cmap'])

    @staticmethod
    def codes(c):
        for i in range(struct.unpack('>H', c[2:4])[0]):
            at = struct.unpack('>HHI', c[4 + 8 * i:12 + 8 * i])[2]
            if struct.unpack('>H', c[at:at + 2])[0] != 12: continue
            out = {}
            for k in range(struct.unpack('>I', c[at + 12:at + 16])[0]):
                a, b, g = struct.unpack('>III', c[at + 16 + 12 * k:at + 28 + 12 * k])
                for j in range(a, b + 1): out[j] = g + j - a
            return out
        raise SystemExit('no table of all signs')

    def drawn(self, code):
        """The outline of a sign and its width."""
        g = self.cmap[code]; return self.t['glyf'][self.loca[g]:self.loca[g + 1]], self.metric[g]


def lower(g, by=DOT):
    """The same outline, this much lower. Points are told as steps from the one before, so only the first one changes."""
    if not g: return g
    rings, x0, y0, x1, y1 = struct.unpack('>5h', g[:10]); assert rings > 0
    at = 10 + 2 * rings; count = struct.unpack('>H', g[at - 2:at])[0] + 1; at += 2 + struct.unpack('>H', g[at:at + 2])[0]; start = at; flags = []
    while len(flags) < count:
        f = g[at]; at += 1; flags.append(f & ~8)
        if f & 8: flags += [f & ~8] * g[at]; at += 1
    assert len(flags) == count; across = sum(1 if f & 2 else 0 if f & 16 else 2 for f in flags); xs = g[at:at + across]; at += across; f = flags[0]
    if f & 4: y = g[at] if f & 32 else -g[at]; at += 1
    elif f & 32: y = 0
    else: y = struct.unpack('>h', g[at:at + 2])[0]; at += 2
    y -= by; f &= ~(4 | 32); size = sum(1 if q & 4 else 0 if q & 32 else 2 for q in flags[1:]); rest = g[at:at + size]; assert len(rest) == size
    if y == 0: f |= 32; first = b''
    elif abs(y) < 256: f |= 4 | (32 if y > 0 else 0); first = bytes([abs(y)])
    else: first = struct.pack('>h', y)
    flags[0] = f; short = bytearray(); i = 0
    while i < count:
        k = i
        while k + 1 < count and flags[k + 1] == flags[i] and k - i < 255: k += 1
        short += bytes([flags[i] | 8, k - i]) if k - i > 1 else bytes([flags[i]]) * (k - i + 1); i = k + 1
    return struct.pack('>5h', rings, x0, y0 - by, x1, y1 - by) + g[10:start] + bytes(short) + xs + first + rest


def table_of_codes(codes):
    segs = []
    for g, code in enumerate(codes, 1):
        if segs and code == segs[-1][1] + 1: segs[-1][1] = code
        else: segs.append([code, code, g - code])
    segs.append([0xffff, 0xffff, 1]); n = len(segs); p = 1
    while p * 2 <= n: p *= 2
    H = lambda *v: struct.pack('>%dH' % len(v), *[q & 0xffff for q in v]); size = 16 + 8 * n; assert size < 65536, 'too many gaps'
    sub = H(4, size, 0, n * 2, p * 2, p.bit_length() - 1, n * 2 - p * 2) + H(*[s[1] for s in segs]) + H(0) + H(*[s[0] for s in segs]) + H(*[s[2] for s in segs]) + H(*[0] * n)
    return H(0, 2) + H(0, 3) + struct.pack('>I', 20) + H(3, 1) + struct.pack('>I', 20) + sub


def names(family, old):
    text = {0: old[0], 1: family, 2: 'Regular', 3: family + ';' + old[5], 4: family, 5: old[5], 6: family.replace(' ', ''), 9: old[9], 10: 'Made of Fusion Pixel Font 12px for the game Fantasy Merchant: ten dots to one em, fewer signs.', 11: old[11], 13: old[13], 14: old[14]}
    blob = rec = b''
    for k, v in text.items(): e = v.encode('utf-16-be'); rec += struct.pack('>6H', 3, 1, 0x409, k, len(e), len(blob)); blob += e
    return struct.pack('>3H', 0, len(text), 6 + len(rec)) + rec + blob


def old_names(n):
    k, at = struct.unpack('>HH', n[2:6]); out = {}
    for i in range(k):
        p, _, l, what, size, off = struct.unpack('>6H', n[6 + 12 * i:18 + 12 * i])
        if p == 3 and l == 0x409: out[what] = n[at + off:at + off + size].decode('utf-16-be')
    return out


def write(path, family, font, codes):
    codes = sorted(codes); glyf = b''; loca = [0]; parts = []; metric = []; most = [0, 0]; box = [32767, 32767, -32768, -32768]
    for data, m in [(font.t['glyf'][font.loca[0]:font.loca[1]], font.metric[0])] + [(lower(d), m) for d, m in map(font.drawn, codes)]:
        if data:
            rings, *b = struct.unpack('>5h', data[:10]); assert rings >= 0; dots = struct.unpack('>H', data[8 + 2 * rings:10 + 2 * rings])[0] + 1 if rings else 0
            most = [max(most[0], dots), max(most[1], rings)]; box = [min(box[0], b[0]), min(box[1], b[1]), max(box[2], b[2]), max(box[3], b[3])]
        parts.append(data + b'\0' * (-len(data) % 4)); loca.append(loca[-1] + len(parts[-1])); metric.append(m)
    count = len(parts); head = bytearray(font.t['head']); struct.pack_into('>I', head, 8, 0); struct.pack_into('>H', head, 18, EM); struct.pack_into('>4h', head, 36, *box); struct.pack_into('>h', head, 50, 1)
    hhea = bytearray(font.t['hhea']); struct.pack_into('>hhhH', hhea, 4, UP, DOWN, 0, max(m[0] for m in metric)); struct.pack_into('>H', hhea, 34, count)
    maxp = bytearray(font.t['maxp']); struct.pack_into('>HHH', maxp, 4, count, *most)
    os2 = bytearray(font.t['OS/2']); struct.pack_into('>HH', os2, 64, codes[0], codes[-1]); struct.pack_into('>hhhHH', os2, 68, UP, DOWN, 0, UP, -DOWN)
    tables = {'OS/2': bytes(os2), 'cmap': table_of_codes(codes), 'glyf': b''.join(parts), 'head': bytes(head), 'hhea': bytes(hhea), 'hmtx': b''.join(struct.pack('>Hh', *m) for m in metric), 'loca': struct.pack('>%dI' % len(loca), *loca),
              'maxp': bytes(maxp), 'name': names(family, old_names(font.t['name'])), 'post': struct.pack('>IIhhIIIII', 0x30000, 0, -150, 50, 0, 0, 0, 0, 0)}
    pad = lambda d: d + b'\0' * (-len(d) % 4); total = lambda d: sum(struct.unpack('>%dI' % (len(pad(d)) // 4), pad(d))) & 0xffffffff; k = len(tables); p = 1
    while p * 2 <= k: p *= 2
    first = struct.pack('>IHHHH', 0x10000, k, p * 16, p.bit_length() - 1, k * 16 - p * 16); at = 12 + 16 * k; rows = body = b''; where = 0
    for name in sorted(tables):
        d = tables[name]
        if name == 'head': where = at
        rows += name.encode() + struct.pack('>III', total(d), at, len(d)); body += pad(d); at += len(pad(d))
    data = bytearray(first + rows + body); struct.pack_into('>I', data, where + 8, (0xB1B0AFBA - total(bytes(data))) & 0xffffffff)
    os.makedirs(os.path.dirname(path), exist_ok=True); open(path, 'wb').write(data); print(f'{os.path.basename(path)}: {len(codes):,} signs, {len(data) / 1e6:.2f} MB')


def main(where, out):
    files = {f.rsplit('-', 1)[-1][:-4]: os.path.join(where, f) for f in os.listdir(where) if f.endswith('.ttf')}
    fonts = {code: Font(files[name]) for code, name in FROM.items()}; first = fonts['zh-Hans']
    mine = lambda c: 0x2000 <= c < 0xffff and not 0xd800 <= c < 0xf900
    for code, font in fonts.items():
        write(os.path.join(out, f'FusionPixel-{code}.ttf'), f'Fusion Pixel {code}', font, [c for c in font.cmap if mine(c) and (font is first or c not in first.cmap or font.drawn(c) != first.drawn(c))])


if __name__ == '__main__': main(sys.argv[1], sys.argv[2] if len(sys.argv) > 2 else OUT)
