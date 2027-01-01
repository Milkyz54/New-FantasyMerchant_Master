"""Opens the game's own drawing tools (Doc/Dev/PixelArt) for the achievement pictures, without changing them. On Windows the large faces
need forge.c as a library; it is built here once with Visual Studio and laid where forge.py looks for it.
"""
import glob, hashlib, os, re, subprocess, sys, tempfile

HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.normpath(os.path.join(HERE, '..', '..', '..', '..'))
TOOLS = os.path.join(ROOT, 'Doc', 'Dev', 'PixelArt'); SHEETS = os.path.join(ROOT, 'Assets', 'Resources', 'PixelArt')
if TOOLS not in sys.path: sys.path.insert(0, TOOLS)


def forge_ready():
    """forge.py loads %TEMP%/fm_forge_<hash>.so and would call cc for it. Windows has no cc, so the same file is made with cl."""
    src = os.path.join(TOOLS, 'forge.c'); text = open(src, 'rb').read(); made = os.path.join(tempfile.gettempdir(), f'fm_forge_{hashlib.sha1(text).hexdigest()[:12]}.so')
    if os.name != 'nt' or os.path.exists(made): return made
    studio = sorted(glob.glob(r'C:\Program Files*\Microsoft Visual Studio\*\*\VC\Auxiliary\Build\vcvars64.bat'))
    if not studio: raise SystemExit('Visual Studio with the C++ tools is needed once for the large faces.')
    open_to_all = re.findall(r'(?m)^(?:void|int|float|double) (\w+)\(', text.decode())
    with tempfile.TemporaryDirectory() as d:
        bat, part = os.path.join(d, 'b.bat'), os.path.join(d, 'forge.dll')
        open(bat, 'w').write(f'@call "{studio[-1]}" >nul 2>nul\n@cd /d "{d}"\n@cl /nologo /O2 /fp:fast /LD /wd4244 /wd4305 "{src}" /Fe:"{part}" /link {" ".join("/EXPORT:" + n for n in open_to_all)}\n')
        r = subprocess.run(['cmd', '/c', bat], capture_output=True, text=True)
        if not os.path.exists(part): raise SystemExit(r.stdout + r.stderr)
        open(made + '.part', 'wb').write(open(part, 'rb').read()); os.replace(made + '.part', made)
    return made
