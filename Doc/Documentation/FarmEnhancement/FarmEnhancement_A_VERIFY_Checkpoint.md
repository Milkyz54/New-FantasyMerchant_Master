# Farm Enhancement — §A VERIFY Checkpoint

> **ประเภท:** บันทึก gate §A (Tools Foundation)
> **สร้าง:** 2026-05-30 · branch `pr-1`
> **หลัง:** §FPF OFFICIAL CLOSE (2026-05-30)

---

## Audit — สิ่งที่มีอยู่แล้ว (ไม่ rewrite)

| § | งาน | สถานะ | หลักฐานที่มี |
|---|-----|--------|-------------|
| A-3 | Tool + ปลา ItemDB | ✅ **verify [5a]** | `FarmEquipmentFarmToolItemDbTests` · `FarmCatchFishItemDbTests` |
| A-4 | Tool + Rod ใน shop | ✅ **verify [5a]** | `FarmEquipmentFe9NpcShopTests` · MaterialShop + Noland |
| A-1 | RMB equip · LMB dispatch | ✅ **sign-off** 2026-05-30 | `FarmToolSystem.cs` · `FarmToolSystemTests` (6) |
| A-2 | Tool Slot UI | ✅ **OFFICIAL CLOSE** 2026-05-30 | `FarmToolSlotRules` · `FarmToolSlotBridge` · bag [I] |
| A-5 | Durability bar สีส้ม <30% | ✅ **OFFICIAL CLOSE** 2026-05-30 | `FarmToolDurabilityBridge` · wear refresh |

**ไฟล์ใหม่:** `FarmToolSystem.cs` · `FarmToolSystemDispatchRules.cs` · `FarmToolSystemTests.cs`

**ไฟล์ใหม่ (A-2):** `FarmToolSlotRules.cs` · `FarmToolSlotLayoutRules.cs` · `FarmToolSlotBridge.cs` · `FarmToolSlotRulesTests.cs` (5)

**ไฟล์ใหม่ (A-5):** `FarmToolDurabilityRules.cs` · `FarmToolDurabilityBridge.cs` · `FarmToolDurabilityWearBridge.cs` · `ItemDetailPanelFarmToolDurabilityBridge.cs` · tests (8)

**Touch (A-5):** `FarmToolSlotBridge.cs` · `FarmToolSlotRules.cs` · `ItemDetailPanelUiRules.cs` · `WorldFarmTillController.cs` · `FarmGatherNode.cs`

---

## ✅ Verify Checklist

```
[x] A-3 ItemDB tools + fish — verify [5a]
[x] A-4 shop tags — verify [5a]
[x] A-1 FarmToolSystem + dispatch rules + tests (6)
[x] RMB equip routes through FarmToolSystem (HeroBagRmbPriorityBridge)
[x] LMB gather/till blocks FishingRod (R-13)
[x] EditMode Test Runner 869/869 Passed — มิ้ว sign-off (2026-05-30 · capture)
[x] PlayMode Test Runner 44/44 Passed — มิ้ว sign-off (2026-05-30 · capture)
[x] Manual: RMB Hoe → gather clay · FishingRod → [F] lake (no till/gather) — มิ้ว (2026-05-30 · capture)
[x] A-2 FarmToolSlot on hero bag [I] — Hand row + click unequip
[x] FarmToolSlotRulesTests Passed (5/5 · agent)
[x] EditMode 874/874 Passed — มิ้ว sign-off (2026-05-30 · capture)
[x] PlayMode 44/44 Passed — มิ้ว sign-off (2026-05-30 · capture)
[x] Manual: [I] Hand row · RMB Hoe/seed · click unequip — มิ้ว (2026-05-30 · capture)
[x] Layout v4: Hand slot aligns with bag grid — มิ้ว sign-off (2026-05-30)
[x] A-5 bar green/orange · EditMode 879/879 · PlayMode 44/44 — มิ้ว (2026-05-30)
[x] A-5 fix: FarmToolDurabilityWearBridge refresh after wear (2026-05-30)
[x] EditMode 882/882 Passed — มิ้ว sign-off (2026-05-30 · capture)
[x] PlayMode 44/44 Passed — มิ้ว sign-off (2026-05-30 · capture)
[x] Manual: last use 1→0 · red bar + broken without re-equip — มิ้ว (2026-05-30 · capture)
```

---

## 🏁 §A — ✅ OFFICIAL CLOSE 2026-05-30

```
EditMode: 882/882   (sign-off: มิ้ว · Test Runner capture)
PlayMode: 44/44     (sign-off: มิ้ว · Test Runner capture)
A-1 FarmToolSystem · A-2 Hand slot · A-3/A-4 verify [5a] · A-5 durability bar + wear refresh
Manual: RMB equip · till/gather · durability green/orange/red · detail broken warning
```

**ถัดไป:** FarmEnhancement **§B — Tool Actions** (audit B-6/B gather ที่มีแล้ว → gate ถัดไป)
