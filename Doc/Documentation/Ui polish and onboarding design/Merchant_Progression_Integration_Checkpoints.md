# Merchant Progression — Integration Checkpoints

> Design: [`Merchant_Progression_Design_v1_1.md`](Merchant_Progression_Design_v1_1.md)  
> DevPlan: [`Merchant_Progression_DevPlan_v1_1.md`](Merchant_Progression_DevPlan_v1_1.md)

---

## สถานะภาพรวม

| § | รายการ | สถานะ |
|---|--------|--------|
| MP1 | Data + Rules + System + save | ✅ |
| MP2 | Sync `PlayerStats.Level` | ✅ (reflection bridge) |
| MP3 | แถบ Merchant | ✅ **Character Details** (มิ้วยืนยัน — ไม่ทำ HUD มุมจอ) |
| **MP4** | EXP จากเล่น | ✅ **OFFICIAL CLOSE** (2026-05-24) |
| MP5 | `unlockLevel` + Dual Gate | ✅ (ร่วม §HS12) |

**🏁 Merchant Progression OFFICIAL CLOSE (2026-05-24)** — MP1–MP5 ครบ · MP3 = Character Details bar (waived HUD) · manual MP4 sign-off miu · EditMode **718** · PlayMode **44**

---

## §MP4 — Merchant EXP จากเล่น (2026-05-20) — ✅ OFFICIAL CLOSE (2026-05-24)

**Scope:** ขายของ · นอน · ซื้ออาคารครั้งแรก · วางอาคารครั้งแรก

**ไฟล์ใหม่:**
- `Economy/MerchantExpRules.cs` · `MerchantExpGrantBridge.cs`
- `Economy/MerchantExpSaleBridge.cs` · `MerchantExpSleepBridge.cs`
- `Economy/MerchantExpBuildingBuyBridge.cs` · `MerchantExpBuildingPlaceBridge.cs`
- `Economy/MerchantExpMilestoneStore.cs` · `MerchantExpRuntimeBootstrap.cs`
- `MerchantExpRulesTests.cs`

**Touch surgical:**
- `NpcShopHeroBagSellBridge.cs` · `NpcShopSellActions.cs` · `UIManager.cs` (ขาย)
- `BuildingSystem.cs` (ซื้อ) · `BuildingPlacementHeroBagBridge.cs` (วาง)

**EXP (design v1.1):**

| แหล่ง | EXP |
|--------|-----|
| ขาย | min(20, gold÷50) |
| นอน (วันใหม่) | 15 |
| ซื้ออาคารครั้งแรก / buildingId | 25 |
| วางอาคารครั้งแรก / buildingId | 10 |

**EditMode:**
- [x] `MerchantExpRulesTests` 2/2
- [x] `MerchantProgressionSeedTests` 2/2 (seed ไม่ดึง `PlayerStats.Level` จาก Inspector อีก)

**Hotfix (Shop Level ติด 10/10):**
- `MerchantProgressionSeedBridge` — เริ่มที่ Lv.1 เสมอเมื่อยังไม่มี EXP
- **Shift+9** (หรือ Shift+-) รีเซ็ต Shop Level + ลบ PlayerPrefs merchant save (Editor Play)

### Manual (Play Mode) — verified (miu 2026-05-24)

- [x] กด **Shift+9** → **Shop Level = Lv. 1 / 10** (ไม่ใช่ MAX)
- [x] **Sell** ≥50 gold → EXP +1 (`[MerchantExp]`)
- [x] **Sleep** จบวัน → +15 EXP
- [x] **ซื้อ** อาคารใหม่ครั้งแรก → +25 EXP (ครั้งเดียว)
- [x] **วาง** อาคารครั้งแรก → +10 EXP
- [x] ซื้อ/วางอาคารเดิมซ้ำ → ไม่ได้ milestone ซ้ำ
- [x] Save & Quit → Play ใหม่ → EXP คงอยู่ (PlayerPrefs)

**Tests (miu):** EditMode **718** · PlayMode **44**

**🎉 STOP §MP4 OFFICIAL CLOSE (2026-05-24)**

---

## Deferred (ไม่บล็อก Merchant close)

- Merchant EXP ใน `GameSaveFile` (ตอนนี้ PlayerPrefs)
- SFX / particles / EXP bar tween
- Tutorial tooltips แหล่ง Merchant EXP
