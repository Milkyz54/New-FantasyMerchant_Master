"""Windows' own ICU: where a Thai line may be broken; and its map from Simplified to Traditional signs."""
import ctypes as C
_icu = C.WinDLL('icu.dll')
_open, _next, _close = _icu.ubrk_open, _icu.ubrk_next, _icu.ubrk_close
_open.restype = C.c_void_p; _open.argtypes = [C.c_int, C.c_char_p, C.c_void_p, C.c_int32, C.POINTER(C.c_int)]
_next.restype = C.c_int32; _next.argtypes = [C.c_void_p]; _close.argtypes = [C.c_void_p]
JOINT = '\u200b'
thai = lambda c: '\u0e01' <= c <= '\u0e4e'


def broken(s):
    """The text with a mark of no width wherever two Thai words meet."""
    s = s.replace(JOINT, ''); buf = C.create_unicode_buffer(s); err = C.c_int(0); it = _open(2, b'th', C.addressof(buf), len(s), C.byref(err))
    if err.value > 0: raise OSError(err.value)
    cuts = []; n = _next(it)
    while n != -1: cuts.append(n); n = _next(it)
    _close(it); out = ''; last = 0
    for k in cuts:
        out += s[last:k]; last = k
        if 0 < k < len(s) and (thai(s[k - 1]) or thai(s[k])) and not s[k - 1].isspace() and not s[k].isspace(): out += JOINT
    return out + s[last:]


_map = C.WinDLL('kernel32.dll').LCMapStringEx; _map.argtypes = [C.c_wchar_p, C.c_uint32, C.c_wchar_p, C.c_int, C.c_wchar_p, C.c_int, C.c_void_p, C.c_void_p, C.c_void_p]


def traditional(s):
    n = _map('zh-CN', 0x04000000, s, len(s), None, 0, None, None, None); buf = C.create_unicode_buffer(n + 1); _map('zh-CN', 0x04000000, s, len(s), buf, n, None, None, None); return buf.value


if __name__ == '__main__':
    for q in ['คุณนอนกรน ผมจดไว้แล้ว', 'พระอาทิตย์ขึ้นแล้ว ผมเห่าเรียกเอง ไม่ต้องขอบคุณหรอก', 'มีชิงช้าสวรรค์ในระยะ {0} ช่อง คุณฟื้นพลังกายเพิ่มชั่วโมงละ {1}', 'กด [E] เพื่อเปิดตู้เสื้อผ้า']: print(broken(q).replace(JOINT, '|'))
    for q in ['欢迎回家！什么都没坏。别看衣柜后面。', '保存并退出', '头发 面条 里面 干活 只要 一只猫 复活 制作 周围 游戏 历史 日历']: print(traditional(q))
