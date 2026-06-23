# Farm Equipment — §FE-5 VERIFY Checkpoint

> **ประเภท:** บันทึก gate ปิด §FE-5 (Decoration 21 ชิ้น DC-* ใน ItemDB)
> **สร้าง:** 2026-05-30 · branch `pr-1`

---

## สิ่งที่ทำ

| § | หมวด | IDs | runtime prefix |
|---|------|-----|----------------|
| FE-5.1 | Stone Path | DC-SP01–03 | `FarmDecoSp*` |
| FE-5.2 | Wooden Path | DC-WP01–03 | `FarmDecoWp*` |
| FE-5.3 | Stone/Wood Fence | DC-SF/WF01–03 | `FarmDecoSf*` / `FarmDecoWf*` |
| FE-5.4 | Brick/Concrete Wall | DC-BW/CW01–03 | `FarmDecoBw*` / `FarmDecoCw*` |
| FE-5.5 | Path Light | DC-LT01–03 | `FarmDecoLt*` |

**ไฟล์ใหม่:** `FarmDecorationItemDbRules.cs` · `FarmEquipmentDecorationItemDbTests.cs`  
**touch:** `ItemDB.json` (21 entries · category `farm_decoration`)

### Out of scope

- Robin shop tag → **§FE-9**
- สูตรคราฟ tier 2–3 → **§FE-6**
- grid placement / light 20:00–06:00 → FarmEnhancement D-3

---

## ✅ Verify Checklist

```
[x] FarmEquipmentDecorationItemDbTests  Passed (3 tests · 21 items)
[x] EditMode Test Runner 835/835 Passed — มิ้ว sign-off (2026-05-30 · capture)
[x] PlayMode Test Runner 44/44 Passed — มิ้ว sign-off (2026-05-30 · capture)
```

---

## 🛑 STOP — ถัดไป **§FE-6** (สูตรคราฟ)

```
วันที่ปิด: 2026-05-30
EditMode: 835/835   (sign-off: มิ้ว · Test Runner capture)
PlayMode: 44/44     (sign-off: มิ้ว · Test Runner capture)
```

## 🏁 §FE-5 — OFFICIAL CLOSE (2026-05-30)
