# UI Polish — §P2-B Progressive UI Gatekeeper (START)

> **Parent:** [`UI_Polish_Integration_Checkpoints.md`](UI_Polish_Integration_Checkpoints.md)  
> **สถานะ:** ✅ **OFFICIAL CLOSE** (2026-06-03) — manual gatekeeper ผ่าน · coach auto-dismiss แก้ใน P2-A follow-up

---

## เป้าหมาย

ล็อก panel ตาม **วันในเกม** / hero level · แสดง `LockedPanelModal` เมื่อกดเปิดก่อน unlock · wire `UIManager.RegisterGate` (FIX-1)

## ไฟล์ใหม่

| ไฟล์ | บทบาท |
|------|--------|
| `ProgressiveUIGatekeeperRules.cs` | day / hero-swap progress rules |
| `ProgressiveUIGatekeeper.cs` | registry + `TryOpenOrShowLocked` |
| `LockedPanelModal.cs` | modal “locked until day N” |
| `ProgressiveUIGatekeeperRegisterBridge.cs` | default gates @ load |
| `ProgressiveUIGatekeeperPanelOpenBridge.cs` | panel entry API |
| `ProgressiveUIGatekeeperDayResolveBridge.cs` | calendar day helper |
| `ProgressiveUIGatekeeperOnboardingBypassRules.cs` | coach step 2 shop on day 1 |
| `EconomyDashboardProgressiveDayGateBridge.cs` | OB-T05 day≥3 OR phase |
| `CoachMarkDismissStepAdvanceRules.cs` | auto-dismiss dismiss-only steps |
| `CoachMarkDismissStepAdvanceBridge.cs` | poll + shop/sell signals |
| `ProgressiveUIGatekeeperRulesTests.cs` | EditMode 3 tests |

**Touch (surgical):** `UiGateCondition.cs` · `UIManager.RegisterGate` · `ProgressiveUIGatekeeper.cs` · `EconomyDashboardPhaseGateRules.cs` · `EconomyDashboardToggleBridge` · `HeroActiveSwapPanel` · `RelationshipPanel` · `NpcShopPanel` · `HouseWardrobePanel.Open` · `CoachMarkAdvanceBridge.cs`

**อย่าแตะ:** `GamePhaseManager` logic เดิม (phase gate)

## Panel keys (runtime)

| Key | Unlock |
|-----|--------|
| `HeroActiveInventoryPanel` | วัน 1 |
| `NpcShopPanel` | วัน 2 |
| `EconomyDashboard` | วัน 3 |
| `HeroActiveSwapPanel` | วัน 3 หรือ hero Lv.2 |
| `RelationshipPanel` | วัน 5 |
| `HouseWardrobePanel` | วัน 7 |

## Manual (OB-T)

| # | Test | สถานะ |
|---|------|--------|
| OB-T04 | [L] วัน 1 — panel ล็อก | [x] มิ้ว |
| OB-T05 | [L] วัน 3 — panel เปิด | [x] มิ้ว |
| OB-T11 | Hero Lv.2 swap | [x] มิ้ว |
| Extra NPC / [I] | day curve + coach step 2 bypass | [x] มิ้ว |

## Fix (manual feedback 2026-06-03)

| ปัญหา | สาเหตุ | แก้ |
|--------|--------|-----|
| OB-T05 วัน 3+ [L] ไม่เปิด | Phase gate บล็อกหลัง day gate ผ่าน | `EconomyDashboardProgressiveDayGateBridge` → day≥3 เปิดได้ |
| NPC shop coach วัน 1 | Step 2 ต้องซื้อของ แต่ gate วัน 2 | bypass เฉพาะ coach step 2 + day 1 |
| CoachMark ไม่หาย | dismiss-only steps 1–3,7,9 | auto-advance ตาม zone / shop / equip / sleep / sell |

## EditMode

- [x] `ProgressiveUIGatekeeperRulesTests` (3)
- [x] bypass + day gate + coach dismiss tests (+6)
- [x] Run All **1042/1042** · PlayMode **44/44** (มิ้ว)

## Coach auto-dismiss ✅ มิ้ว (2026-06-03)

| Step | ผล |
|------|-----|
| 1 → CityIndoor | ผ่าน |
| 2 → เปิดร้าน | ผ่าน |
| 3 → RMB Hoe | ผ่าน |
| 8 → ประตู dungeon | ผ่าน |

รายละเอียด: [`UI_Polish_P2A_CoachMark_VERIFY_Checkpoint.md`](UI_Polish_P2A_CoachMark_VERIFY_Checkpoint.md)

## 🎉 STOP §P2-B OFFICIAL CLOSE

ถัดไป **§P2-C:** [`UI_Polish_P2C_PhasePopup_Scope_Checkpoint.md`](UI_Polish_P2C_PhasePopup_Scope_Checkpoint.md)
