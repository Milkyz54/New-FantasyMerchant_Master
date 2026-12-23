"""Contact sheet of finished parts, for checking by eye."""
import sys
from kit import parts
from PIL import Image


def sheet(path, names, scale=3, cols=5, bg='#85ab56'):
    ims = [parts[n][0] for n in names]
    w = max(i.width for i in ims) + 6; h = max(i.height for i in ims) + 6
    rows = (len(ims) + cols - 1) // cols
    out = Image.new('RGBA', (w * cols, h * rows), bg)
    for k, i in enumerate(ims):
        out.alpha_composite(i, (k % cols * w + (w - i.width) // 2, k // cols * h + h - i.height - 3))
    out.resize((out.width * scale, out.height * scale), Image.Resampling.NEAREST).save(path)
