# Phase 3 — Economy UI Dashboard Integration Checkpoints
> Branch: `pr-1` · Started: 2026-05-21 · Design: `PHASE3_EconomyUI_Dashboard.md` · Overview: `MASTER_Overview.md`
>
> **§P3.1 OFFICIAL CLOSE (manual 2026-05-21):** EditMode **400/400** · PlayMode **44/44** · [L] panel + 6 metrics + overview
>
> **§P3.3c OFFICIAL CLOSE (manual 2026-05-20):** P3.3c.1 · 3.3c.2 · 3.3c.4 · panel order fix · PlayMode **44/44**
>
> **Phase 3 OFFICIAL CLOSE (2026-05-22):** §P3.1–§P3.4 · EditMode **426/426** · PlayMode **44/44**
>
> **Post–P3 Parallel OFFICIAL CLOSE (มิ้ว 2026-05-22):** Lake · Dungeon · Release — `POST_PHASE3_Parallel_Integration_Checkpoints.md`
>
> **Rules:** surgical edits only · new systems → new files · test one § at a time → manual → **STOP**

---

## Progress summary

| § | System | EditMode | Manual | Status |
|---|--------|----------|--------|--------|
| §P3.1 | Dashboard shell · [L] · overview · metrics | [x] | [x] | **OFFICIAL CLOSE** (manual 2026-05-21) |
| §P3.2 | History + sparkline (7-day P&amp;L) | [x] | [x] | **OFFICIAL CLOSE** (manual 2026-05-21 · layout fix) |
| §P3.3 | Loan borrow (Ape interior) | [x] | [x] | **OFFICIAL CLOSE** (manual borrow pass) |
| §P3.3b | Delinquency warning + commercial-pad Ape sabotage | [x] | [x] | **OFFICIAL CLOSE** (manual 2026-05-21 · P3.3b.4/4d/4d2/4e) |
| §P3.3c | Repay debt before re-borrow + Ape debt panel | [x] | [x] | **OFFICIAL CLOSE** (manual 2026-05-20 · P3.3c.1/2/4) |
| §P3.4 | Regression Phase 3 | [x] | [x] | **OFFICIAL CLOSE** (2026-05-22 · **426+44**) |
| **Phase 3** | Economy UI + loan + delinquency | [x] | [x] | **OFFICIAL CLOSE** (§P3.1–P3.4) |

---

## §P3.1 — Dashboard shell + [L] + overview — OFFICIAL CLOSE

**Scope:** [L] toggle · Balance/Income/Expense/P&amp;L · 6 metric tiles · Day/Night · Phase 3 gate

**Files:** `EconomyDashboard*` (see §P3.1 in git history) · EditMode filter `EconomyDashboard` **9/9**

**STOP §P3.1 — OFFICIAL CLOSE (manual 2026-05-21)**

---

## §P3.2 — History + sparkline (7-day trend)

**Scope:** Store up to 7 days of daily P&amp;L · sparkline + Today / Day -N lines · Clear History wipes all

**New files:** `EconomyDashboardHistoryRules` · `EconomyDashboardSparklineRules` · `EconomyDashboardSparklineAsciiRules` · `EconomyDashboardHistoryRefreshBridge` · tests

**Surgical hooks only:** `EconomyDashboard.EndDaySnapshot` · `ClearStatusHistory` · `EconomyDashboardRuntimeUiBridge` (trend labels)

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| P3.2.1 | Keeps last 7 days | `RecordDayPnl_KeepsLastSevenDays` | Sleep several days → see `Day -2` / `Day -1` / `Yesterday` |
| P3.2.2 | One ASCII char per day | `BuildFromPnlValues_ReturnsBarPerDay` · flat → `---` | Next to “Revenue trend (7 days)” see `._:-=+#` (**not** empty boxes) |
| P3.2.3 | History lines Yesterday / Day -N | `FormatHistoryLines_CallsTheLastDayThatEndedYesterday` | Lines match ledger after Sleep |
| P3.2.4 | Clear History resets trend | `Clear_ResetsCount` | Button clears history + sparkline |

**Font fix (2026-05-21):** Unicode blocks → `EconomyDashboardSparklineAsciiRules` (LiberationSans-safe)

**Unity filter:** `EconomyDashboard` · **16/16** EditMode (CLI verified)

### Manual steps (run once before §P3.2 close)

1. **Stop Play → Play** (or press **L** twice to rebuild panel).
2. Force Phase 3 if needed (dev menu / progression).
3. Press **L** → **CITY ECONOMY DASHBOARD** opens.
4. Check **Revenue trend (7 days)** + ASCII sparkline (e.g. `..#` or `---`).
5. **Sleep** 1–2 days → history grows; sparkline length matches days.
6. **Clear History** → trend area empty / placeholder.

**Layout fix (2026-05-21):** history top-left · Clear History top-right · loan/alerts below (no overlap)

**STOP §P3.2 — OFFICIAL CLOSE (manual 2026-05-21)**

---

## §P3.3 — Loan + alerts polish

**Fix (2026-05-21):** `ShopInterior_ApeLoan` scene (like other shops) · orange **Door_ApeLoan** · Ape NPC inside · `LoanSharkLoanRequestBridge`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| P3.3.1 | Borrow STARTER_LOAN at Ape interior | `LoanSharkLoanRequestBridgeTests` · `ShopInteriorRegistry_ApeLoan_HasLoanBrokerNpc` | CityIndoor → orange **Door_ApeLoan** → **E** → scene **ShopInterior_ApeLoan** → orange **Ape** → **E/G** → **Loan approved** |
| P3.3.2 | Alerts readable | `EconomyDashboardAlertRulesTests` | Visible in panel |

**Unity filter:** `LoanShark|EconomyDashboardAlert` · manual: Phase 3+ · **Force Phase 3** if loans locked

**STOP §P3.3 — OFFICIAL CLOSE (manual borrow pass)**

---

## §P3.3b — Delinquency warning + commercial-pad Ape sabotage

**Scope:** Sleep `ApeWarningPanel` at ≥3 delinquent days · day-advance UI prompt · Ape walk-in targets **CommercialZone_BuildingPad** only (`AMUSEMENT_PARK`, `MARKET_HALL`)

**New files:** `CommercialPadApeSabotageRules` · `CommercialPadApeSabotageBridge` · `CommercialPadApeSabotageBuildingIdBridge` · `CommercialPadApeSabotageCityIndoorScopeBridge` · `CommercialPadApeSabotagePlacedMarkerBridge` · `CommercialPadApeSabotageRuinedVisualBridge` · `LoanSharkApeCommercialPadWalkPathBridge` · `LoanSharkApeCityIndoorWalkGateBridge` · `LoanDelinquencyActionRules` · `LoanDelinquencyStreakBridge` · `LoanManualPaymentDayBridge` · `DelinquencyLoanAlertChoiceBridge` · `LoanSharkApeSabotageCountdownBridge` · `LoanSharkApeCommercialPadSabotageBridge` · `DelinquencyLoanAlertPanel` · `DelinquencyLoanNoticeBridge`

**Surgical hooks only:** `DelinquencySystem` · `CityBuildingSystem.ApplyApeSabotage` (commercial-only) · `ApeWarningPanel` · `DelinquencyLoanAlertPanel` (runtime overlay canvas)

**Rules:** นับ **วัน Sleep ที่ยังไม่กดชำระหนี้ที่ Ape (Repay)** — การหักเงินอัตโนมัติตอน Sleep **ไม่รีเซ็ต** streak · streak ≥3 → ป๊อปอัป + อาแปะทุบ **Building Pad** เท่านั้น · **Repay ที่แผน Ape / หนี้หมด → รีเซ็ต** · Console: `[DelinquencyLoan] streak=1/2/3`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| P3.3b.1 | Commercial pad ID filter | `CommercialPadApeSabotageRulesTests` | — |
| P3.3b.2 | Sabotage candidates commercial only | `CommercialPadApeSabotageBridgeTests` · `DelinquencySystemTests` | Unlock amusement/market on pad → miss loan 3+ days |
| P3.3b.3 | Visible overdue popup | — | After day advance (≥3 delinquent): red **Ape Loan — Overdue!** popup (not only Console) |
| P3.3b.4 | Panel → **10s** → Ape **CityIndoor** | `CommercialPadApeSabotagePlacedMarkerBridgeTests` | **Not yet** → 10s → CityIndoor → อาแปะทุบ pad → เดินกลับ · **[x] 2026-05-21** |
| P3.3b.4d | Close ระหว่างนับถอยหลัง | — | **Close** = ปิดแผงเท่านั้น · อาแปะยังมาหลังครบ 10s · **[x] 2026-05-21** |
| P3.3b.4e | อาคารโดนทุบ | `CommercialPadApeSabotageRuinedVisualBridgeTests` | เป้าหมาย **สีแดง** หลังทุบ · **[x] 2026-05-21** |
| P3.3b.4d2 | Pay debt ยกเลิกอาแปะ | — | **Pay debt** (เงินพอ) → ไม่มี walk-in / ไม่ทุบ · **[x] 2026-05-21** |
| P3.3b.5 | No farm/house sabotage | `CommercialPadApeSabotageBridgeTests` · `CityBuildingApeSabotageScopeTests` | Delinquent 3+ days: only amusement/market hall on pad (not housing/farm) |

**Unity filter:** `CommercialPadApe|DelinquencySystem|CityBuildingApeSabotage|LoanSharkApe|DelinquencyLoan`

**§P3.3b OFFICIAL CLOSE (manual 2026-05-21):** P3.3b.4 · 4d · 4d2 · 4e ผ่าน · EditMode **420/420** (รวม placed-marker + ruined-visual tests)

---

## §P3.3c — Repay old debt before new loan

**Scope:** มีหนี้ค้าง → กู้ใหม่ไม่ได้ · ชำระครบ → กู้ใหม่ได้**วันถัดไป** · Panel ที่อาแปะ (ShopInterior_ApeLoan / CityIndoor) · Sleep แจ้งเตือน → Pay debt

**New files:** `LoanRepayBorrowCooldownBridge` · `LoanBorrowEligibilityBridge` · `LoanSharkDebtRepayBridge` · `LoanSharkFinanceCanonicalResolveBridge` · `LoanSharkBorrowerDebtGateBridge` · `LoanSharkApeInteractFlowBridge` · `LoanSharkApeInteractFlowGateBridge` · `LoanSharkApeBorrowOfferPanel` · `LoanSharkApeBorrowLaughPanel` · `LoanSharkApeBorrowTomorrowPanel` · `LoanSharkApeBorrowChoiceBridge` · `LoanSharkApeDebtRepayPanel` · `LoanSharkApeDebtRepayChoiceBridge`

**Bugfix (2026-05-20):** ชำระหนี้ไม่สำเร็จ (เงินไม่พอ) ห้ามปลดล็อกกู้ · ใช้ `LoanSharkFinanceCanonicalResolveBridge` + `LoanSharkBorrowerDebtGateBridge` ทั้ง interact/repay

**Bugfix (2026-05-20 panel order):** `LoanSharkApeNpc` หยุดกู้ทันทีเมื่อมี panel flow · `LoanSharkApeInteractFlowGateBridge` กัน E ซ้ำ · interior bridge ใช้ **G** เมื่อมี `LoanSharkApeCityInteractable` (E ผ่าน InteractionManager)

**Surgical hooks:** `LoanSharkLoanRequestBridge` · `LoanSharkInteriorLoanInputBridge` · `LoanSharkApeCityInteractable` · `LoanSharkApeNpc` (suppress direct borrow when panel flow) · `DelinquencyLoanAlertChoiceBridge` · `ApeWarningPanel.HandleRepay`

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| P3.3c.1 | Cooldown same day / borrow next day | `LoanRepayBorrowCooldownBridgeTests` | ชำระหนี้ → กู้ทันที = ปฏิเสธ · Sleep วันถัดไป = กู้ได้ · **[x] 2026-05-20** |
| P3.3c.2 | Ape panel + Pay debt | `TryPayFullOutstandingDebt_InsufficientGold_DoesNotUnlockTomorrowBorrow` | มีหนี้ → E → **Pay debt first** · Pay เงินไม่พอ → ยังกู้ไม่ได้ · **[x] 2026-05-20** |
| P3.3c.2b | No debt → borrow first | — | save สะอาด → E → **Borrow / No thanks** ก่อน (ไม่ใช่ Pay debt) · **[x] 2026-05-20** (via P3.3c.4) |
| P3.3c.3 | Sleep panel Pay debt | — | แจ้งเตือนหนี้ → **Pay debt** → วันถัดไปกู้ใหม่ได้ · *(รวมใน P3.3c.1 pass)* |
| P3.3c.4 | Borrow offer panel (E/G) | — | **Borrow / No thanks** → เงินเข้ากระเป๋า → **HAHAHA** · ไม่กู้ทันทีก่อน panel · **[x] 2026-05-20** |
| P3.3c.5 | Tomorrow panel | — | ชำระแล้ววันเดียวกัน → **กู้ได้พรุ่งนี้** · *(รวมใน P3.3c.1 pass)* |
| P3.3c.6 | Second borrow gold | `LoanRepayBorrowCooldownBridgeTests` | กู้ครั้ง 2 หลังชำระ+Sleep → Gold เพิ่มจริง · *(รวมใน P3.3c.1 pass)* |

**Unity filter:** `LoanRepayBorrow|LoanBorrowEligibility|LoanSharkDebtRepay` · **4/4** EditMode

**§P3.3c OFFICIAL CLOSE (manual 2026-05-20):** P3.3c.1 · 3.3c.2 · 3.3c.4 · panel order fix · P3.3b delinquency/sabotage ยังผ่านตามรอบก่อน

**STOP §P3.3c — OFFICIAL CLOSE (manual 2026-05-20)**

---

## §P3.4 — Regression — OFFICIAL CLOSE

| # | Checkpoint | EditMode | Manual |
|---|------------|----------|--------|
| P3.4.1 | Run All EditMode | — | **426/426** pass · **[x] 2026-05-22** |
| P3.4.2 | Run All PlayMode | — | **44/44** pass · **[x] มิ้ว 2026-05-22** |

**CLI (2026-05-22):** Unity `6000.3.12f1` batchmode · EditMode ~10.8s · PlayMode ~0.17s · exit code 0 both

**§P3.4 OFFICIAL CLOSE (2026-05-22):** regression green · no code changes required

**STOP Phase 3 — OFFICIAL CLOSE** (§P3.1 · P3.2 · P3.3 · P3.3b · P3.3c · P3.4 ครบ)
