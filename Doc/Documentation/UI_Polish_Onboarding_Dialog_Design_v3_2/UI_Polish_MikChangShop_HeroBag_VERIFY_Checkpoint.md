# UI Polish — MikChang Shop Hero Bag Fix VERIFY

> **Parent:** [`UI_Polish_P2C_PhasePopup_Scope_Checkpoint.md`](UI_Polish_P2C_PhasePopup_Scope_Checkpoint.md)  
> **สถานะ:** ✅ **OFFICIAL CLOSE** (2026-06-03)

---

## ปัญหา (manual 2026-06-03)

| # | อาการ | ต้นเหตุ |
|---|--------|--------|
| BUY | กด Buy 1 ครั้ง → hero bag +3 | `SyncMissingTokens` เช็คแค่ `InventorySystem` แต่ grant ไป **hero bag** → sync ซ้ำทุกครั้งเปิดร้าน |
| SELL | กด Sell แล้วของไม่หาย | `MikChangShopBlueprintSellBridge` ลบจาก `InventorySystem` ไม่ใช่ hero bag |

## แก้ (ไฟล์ใหม่ + surgical)

| ไฟล์ | จุด |
|------|-----|
| `UtilityBlueprintHeroBagCountBridge.cs` | นับ token ใน hero bag |
| `UtilityBlueprintInventorySyncBridge.cs` | sync เมื่อ hero bag ยังไม่มี |
| `MikChangShop.cs` | grant เฉพาะเมื่อ hero bag ยังไม่มี token |
| `MikChangShopBlueprintSellBridge.cs` | sell ผ่าน `UtilityBlueprintHeroBagConsumeBridge` |
| `MikChangShopPanel.cs` | แสดง bag count จาก hero bag |
| `UtilityBlueprintHeroBagGrantRulesTests.cs` | EditMode 3 (sync UT001 · sell · UT003 locked) |

## EditMode

- [x] `UtilityBlueprintHeroBagGrantRulesTests` 3/3 (แก้เทส: UT003 ซื้อไม่ได้ก่อน §U-A)

## Manual re-test

- [x] ซื้อ 1 ครั้ง → bag [I] +1 (มิ้ว)
- [x] เปิดร้านซ้ำ → ไม่เพิ่มซ้ำ (มิ้ว)
- [x] Sell → token หายจาก bag (มิ้ว)

## 🎉 STOP OFFICIAL CLOSE
