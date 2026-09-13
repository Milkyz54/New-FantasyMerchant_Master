# Farm Equipment — §FE-3 VERIFY Checkpoint

> **ประเภท:** บันทึก gate ปิด §FE-3 (Farm Tools 5×2 tier ใน ItemDB)
> **แผน:** [`FarmEquipment_Craft_Integration_Checkpoints.md`](FarmEquipment_Craft_Integration_Checkpoints.md) · spec [`FarmEquipment_CraftRecipes_v1_0.md`](FarmEquipment_CraftRecipes_v1_0.md)
> **สร้าง:** 2026-05-30 · branch `pr-1` · Unity 6000.3.12f1

---

## สิ่งที่ทำ (surgical — ไม่แตะ frozen / ระบบเดิม)

| § | งาน | ไฟล์ |
|---|-----|------|
| **FE-3.1** | TL-WC01 `WateringCan` · TL-WC02 `RareWateringCan` | **touch:** `ItemDB.json` |
| **FE-3.2–3.5** | TL-SH/AX/SK/HO 01+02 Common+Rare | **touch:** `ItemDB.json` |
| **FE-3.6** | `maxDurability` · `repairCost` · `itemType` · `subType` | **touch:** `ItemDbEntry` ใน `ItemDatabase.cs` (fields only) |
| **FE-3** | metadata helpers | **ใหม่:** `FarmToolItemDbRules.cs` |
| **FE-3** | Rare tool subType map | **touch:** `ItemTypeRules.cs` (switch cases only) |

### Common tools — อัปเดตเฉพาะจุด

| id | docId | ซื้อ NPC | ขาย | dur | ซ่อม |
|----|-------|---------|-----|-----|------|
| `WateringCan` | TL-WC01 | 120G | 60G | 100 | 20G |
| `Shovel` | TL-SH01 | 100G | 50G | 100 | 20G |
| `Axe` | TL-AX01 | 110G | 55G | 100 | 20G |
| `Sickle` | TL-SK01 | 90G | 45G | 100 | 20G |
| `Hoe` | TL-HO01 | 95G | 47G | 100 | 20G |

### Rare tools — entry ใหม่ (คราฟเท่านั้น · ไม่ขาย NPC)

| id | docId | ขาย | dur | ซ่อม |
|----|-------|-----|-----|------|
| `RareWateringCan` | TL-WC02 | 480G | 200 | 60G |
| `RareShovel` | TL-SH02 | 420G | 200 | 60G |
| `RareAxe` | TL-AX02 | 400G | 200 | 60G |
| `RareSickle` | TL-SK02 | 360G | 200 | 60G |
| `RareHoe` | TL-HO02 | 380G | 200 | 60G |

### หมายเหตุ (out of scope รอบนี้)

- `AutoWateringCan` (TL001) **ไม่แตะ** — รอ §FE-8 deprecated
- `EquipmentDurabilityRules.GetMaxDurability` ยัง default 100 — อ่าน `maxDurability` จาก ItemDB wire ตอน FarmEnhancement
- Rare tools **ยังไม่ equippable** ใน `FarmToolEquipRules` — รอ gameplay wire
- สูตรคราฟ Rare tools → §FE-6

---

## ✅ Verify Checklist

### ส่วน A — Automated (EditMode) — ✅ 2026-05-30

```
[x] FarmEquipmentFarmToolItemDbTests  Passed  (FE-3.1–3.6 metadata + prices)
[x] FarmToolItemDbTests               Passed  (regression — Common shop tools)
[x] FarmToolEquipRulesTests           Passed  (regression — equip rules)
[x] ItemTypeRulesTests                Passed  (regression + Rare subType)
[x] Filtered run 17/17 Passed · assembly testcasecount 828 (824 +4)
```

ผล: `Logs/editmode-fe3-results.xml`

### ส่วน B — Regression baseline — ✅ 2026-05-30

```
[x] EditMode Test Runner 828/828 Passed — มิ้ว sign-off (2026-05-30 · capture)
[x] PlayMode Test Runner 44/44 Passed — มิ้ว sign-off (2026-05-30 · capture)
[ ] Manual Play: Rare tools equip/gather — รอ FarmEnhancement wire
```

---

## 🛑 STOP Gate

```
[x] §FE-3.1–3.6 ครบ
[x] TL001 AutoWateringCan ไม่เปลี่ยน
[x] EditMode 828/828 · PlayMode 44/44 (มิ้ว sign-off 2026-05-30)
[x] ไม่แตะ FarmToolEquipRules / EquipmentDurabilityRules / frozen core
```

**🛑 STOP — ถัดไป:** [5a] **§FE-4** (เบ็ดตกปลา TL-FR01/02) · ดู [`FarmEquipment_Craft_Integration_Checkpoints.md`](FarmEquipment_Craft_Integration_Checkpoints.md)

```
วันที่ปิด: 2026-05-30
EditMode: 828/828   (sign-off: มิ้ว · Test Runner capture)
PlayMode: 44/44     (sign-off: มิ้ว · Test Runner capture)
```

## 🏁 §FE-3 — OFFICIAL CLOSE (2026-05-30)

---

*ห้ามข้าม STOP · อัปเดต integration doc พร้อมหลักฐาน test*
