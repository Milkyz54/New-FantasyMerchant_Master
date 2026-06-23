# Farm Equipment — §FE-4 VERIFY Checkpoint

> **ประเภท:** บันทึก gate ปิด §FE-4 (เบ็ดตกปลา TL-FR01/02 ใน ItemDB)
> **แผน:** [`FarmEquipment_Craft_Integration_Checkpoints.md`](FarmEquipment_Craft_Integration_Checkpoints.md)
> **สร้าง:** 2026-05-30 · branch `pr-1`

---

## สิ่งที่ทำ

| § | งาน | ไฟล์ |
|---|-----|------|
| **FE-4.1** | TL-FR01 `FishingRod` · 80G buy · 40G sell · dur 100 · ซ่อม 20G | **touch:** `ItemDB.json` |
| **FE-4.2** | TL-FR02 `RareFishingRod` · craft-only · dur 200 · ซ่อม 60G | **touch:** `ItemDB.json` |
| **FE-4** | id helpers | **ใหม่:** `FarmFishingRodItemDbRules.cs` |
| **FE-4** | subType FishingRod | **touch:** `ItemTypeRules.cs` |

### Out of scope

- Noland shop tag (`npcShopId`) → **§FE-9** (ยัง 5 รายการในร้าน)
- สูตรคราฟ TL-FR02 → **§FE-6**
- Farm fishing gameplay / drop FI-* → FarmEnhancement

---

## ✅ Verify Checklist

```
[x] FarmEquipmentFishingRodItemDbTests  Passed (4 tests)
[x] NolandShopTests                     Passed (regression)
[x] FishingItemDbTests                  Passed (regression)
[x] EditMode Test Runner 832/832 Passed — มิ้ว sign-off (2026-05-30 · capture)
[x] PlayMode Test Runner 44/44 Passed — มิ้ว sign-off (2026-05-30 · capture)
```

ผล: `Logs/editmode-fe4-results.xml`

---

## 🛑 STOP Gate

**🛑 STOP — ถัดไป:** **§FE-5** (Decoration 21 ชิ้น DC-*)

```
วันที่ปิด: 2026-05-30
EditMode: 832/832   (sign-off: มิ้ว · Test Runner capture)
PlayMode: 44/44     (sign-off: มิ้ว · Test Runner capture)
```

## 🏁 §FE-4 — OFFICIAL CLOSE (2026-05-30)

---

*ห้ามข้าม STOP*
