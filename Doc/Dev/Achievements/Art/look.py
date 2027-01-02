"""A sheet to look at the pictures: each large, and beside it at 64 and 32 dots as Steam shows them.  look.py out.png scale across 1 2 3 24 ...  (or g1 for a group; off for the locked ones)"""
import sys
from PIL import Image
import icons

if __name__ == '__main__':
    out, s, wide = sys.argv[1], int(sys.argv[2]), int(sys.argv[3]); off = 'off' in sys.argv; want = []
    for a in sys.argv[4:]:
        if a == 'off': continue
        want += range((int(a[1:]) - 1) * 8 + 1, int(a[1:]) * 8 + 1) if a[0] == 'g' else [int(a)]
    w, h = 64 * s + (72 if s > 2 else 6), 64 * s + 6; im = Image.new('RGB', (w * wide, h * -(-len(want) // wide)), (38, 36, 44))
    for i, n in enumerate(want):
        x, y = i % wide * w, i // wide * h; one = icons.picture(n, off); im.paste(one.resize((64 * s, 64 * s), 0), (x, y))
        if s > 2: im.paste(one, (x + 64 * s + 4, y)); im.paste(one.resize((32, 32), Image.LANCZOS), (x + 64 * s + 4, y + 70))
    im.save(out); print(im.size)
