"""The albums for the owner: every picture with its Thai and English name. The pages are written as HTML and photographed with Edge, which sets the Thai
marks right (Pillow alone drops them).   album.py"""
import base64, io, os, subprocess, sys, tempfile
from concurrent.futures import ThreadPoolExecutor
import icons, studio

GROUPS = ('การค้าและรายได้', 'การทำฟาร์มและตกปลา', 'การสร้างเมือง', 'การต่อสู้และดันเจี้ยน', 'ความสัมพันธ์และการแต่งงาน', 'Plumhollow', 'Pearlmere และ The Long Blue', 'Pawprint Harbor', 'The Forgotten Debt และ The Empty Seat', 'ความลับและเหตุการณ์ตลก')
EDGE = r'C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe'; OUT = os.path.join(studio.HERE, '..', 'Album')
STYLE = 'body{margin:0;background:#1e1824;color:#faf0e2;font-family:"Leelawadee UI",sans-serif;padding:18px 22px;box-sizing:border-box}h1{color:#f8d478;font-size:28px;margin:0 0 10px}h2{font-size:19px;margin:14px 0 8px;color:#ecd6be}.g{display:grid;gap:12px 14px}.c{text-align:center;font-size:14px;line-height:1.35}.c img{image-rendering:pixelated;display:block}.c small{display:block;color:#b0a0b0;font-size:11.5px}'


def names(): return [r.rstrip('\n').split('|') for r in open(os.path.join(studio.HERE, '..', 'Words', 'names.txt'), encoding='utf-8') if r[0] != '#' and r.count('|') == 8]


def shot(html, path, w, h):
    """Edge draws the page without a window, in a folder of its own."""
    with tempfile.TemporaryDirectory(ignore_cleanup_errors=True) as d:
        p = os.path.join(d, 'a.html'); open(p, 'w', encoding='utf-8').write(html)
        subprocess.run([EDGE, '--headless=new', '--disable-gpu', '--no-first-run', '--hide-scrollbars', f'--user-data-dir={os.path.join(d, "edge")}', f'--window-size={w},{h}', f'--screenshot={path}', 'file:///' + p.replace('\\', '/')], capture_output=True, timeout=50)
    print(os.path.basename(path), os.path.exists(path))


def page(path, groups, off, scale, title, across):
    N = names(); size = 64 * scale; body = [f'<h1>{title}</h1>']
    for g in groups:
        cells = ''
        for n in range(g * 8 - 7, g * 8 + 1):
            f = io.BytesIO(); icons.picture(n, off).convert('RGB').save(f, 'PNG'); en, _, th = N[n - 1][:3]; cells += f'<div class=c style="width:{size}px"><img width={size} height={size} src="data:image/png;base64,{base64.b64encode(f.getvalue()).decode()}">{th}<small>{en}</small></div>'
        body.append(f'<h2>{g}. {GROUPS[g - 1]}</h2><div class=g style="grid-template-columns:repeat({across},{size}px)">{cells}</div>')
    w = across * (size + 14) + 32; h = 60 + len(groups) * (48 + (8 // across) * (size + 56)); return f'<!doctype html><meta charset=utf-8><style>{STYLE}</style>' + ''.join(body), path, w, h


def main():
    os.makedirs(OUT, exist_ok=True); at = lambda n: os.path.abspath(os.path.join(OUT, n))
    jobs = [page(at('album_on.png'), range(1, 11), False, 2, 'ไอคอนความสำเร็จ 80 ภาพ · ได้รับแล้ว', 8), page(at('album_off.png'), range(1, 11), True, 2, 'ไอคอนความสำเร็จ 80 ภาพ · ยังไม่ได้รับ (ข้อลับอยู่หลังม่าน)', 8)]
    jobs += [page(at(f'large_{k + 1}.png'), (k * 2 + 1, k * 2 + 2), False, 5, f'ภาพขยายสำหรับตรวจลายเส้น {k + 1}/5', 4) for k in range(5)]
    with ThreadPoolExecutor(3) as pool: list(pool.map(lambda j: shot(*j), jobs))


if __name__ == '__main__': main()
