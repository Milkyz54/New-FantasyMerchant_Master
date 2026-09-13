# Farm Equipment — §FE-8 VERIFY Checkpoint

> **ประเภท:** บันทึก gate §FE-8 (Deprecated TL001 · AutoWateringCan)
> **สร้าง:** 2026-05-30 · branch `pr-1`

---

## สิ่งที่ทำ

| § | งาน | touch / ไฟล์ใหม่ |
|---|-----|------------------|
| FE-8.1 | Mark `[Deprecated]` ใน ItemDB (ไม่ลบ entry) | `ItemDB.json` nameEn/nameTh |
| FE-8.2 | ไม่อยู่ใน MaterialShop | verify (ไม่มี npcShopId/npcBuyPrice) |
| FE-8.3 | ยกเลิกสูตร `T01_AutoWater` | `FoodCraftRecipes.json` |
| FE-8.4 | Migrate save/runtime → `WateringCan` (TL-WC01) | `FarmEquipmentDeprecatedItemRules.cs` · `FarmEquipmentAutoWateringCanSaveMigrateBridge.cs` |

**touch (1 บรรทัด each):** `HeroInventoryRuntimeHost.cs` · `GameSaveHeroEquipmentWireBridge.cs`

**tests:** `FarmEquipmentFe8DeprecatedTl001Tests.cs` (5 tests)

---

## ✅ Verify Checklist

```
[x] FarmEquipmentFe8DeprecatedTl001Tests Passed (5/5)
[x] EditMode Test Runner 848/848 Passed — มิ้ว sign-off (2026-05-30 · capture)
[x] PlayMode Test Runner 44/44 Passed — มิ้ว sign-off (2026-05-30 · capture)
```

---

## 🛑 STOP — ถัดไป **§FE-9** (NPC Shop entries)

```
วันที่ปิด: 2026-05-30
EditMode: 848/848   (sign-off: มิ้ว · Test Runner capture)
PlayMode: 44/44     (sign-off: มิ้ว · Test Runner capture)
```

## 🏁 §FE-8 — OFFICIAL CLOSE (2026-05-30)
