// DailyCycleManager_FatiguePatch.cs
// PATCH FILE — เพิ่ม Step_HeroFatigue เข้า ProcessDayEnd
// วิธีใช้: Copy เนื้อหาของ ProcessDayEnd และ Step ใหม่นี้ไปแทนที่ใน DailyCycleManager.cs
//
// *** อย่าวางไฟล์นี้ใน Unity project โดยตรง — ใช้เป็น reference เท่านั้น ***
// *** แก้ DailyCycleManager.cs ตาม DIFF ด้านล่างแทน ***
//
// DIFF ที่ต้องทำใน DailyCycleManager.cs:
//
// 1. แก้ ProcessDayEnd() เพิ่ม Step4_HeroFatigue ก่อน Step4_UpdateMarketPrices:
//
//     void ProcessDayEnd(CalendarDate date)
//     {
//         Debug.Log($"[DailyCycle] === Day End: {date} ===");
//         Step1_DecayBuildingDurability();
//         Step2_CollectPassiveIncome(date);
//         Step3_RollSeasonalEvent();
//         Step4_HeroFatigue();           // ← เพิ่มบรรทัดนี้
//         Step5_UpdateMarketPrices();    // ← เลขขยับ
//         Step6_UpdateWarningSystem();   // ← เลขขยับ
//     }
//
// 2. เพิ่ม method Step4_HeroFatigue() ด้านล่าง Step3:

/*
void Step4_HeroFatigue()
{
    var heroes = HeroManager.Instance?.Heroes;
    if (heroes == null || heroes.Count == 0) return;

    // โหลด fatigue table จาก CSV (cache ไว้ใน field ถ้าต้องการ performance)
    var fatigueTable = CSVLoader.Instance?.FatigueLevels;

    foreach (var hero in heroes)
    {
        // 1. ฮีโร่ที่ลงดันเจี้ยน/รบวันนี้ → เพิ่ม fatigue
        if (hero.Status == HeroStatus.InDungeon || hero.Status == HeroStatus.InInvasion)
        {
            hero.AddFatigue(0.15f); // +15% ต่อวันที่ทำงานหนัก
        }
        // 2. ฮีโร่ที่พักอยู่ใน recovery building → ลด fatigue
        else if (hero.Status == HeroStatus.Resting)
        {
            float recovery = GetBuildingRecoveryBonus();
            hero.ReduceFatigue(0.20f + recovery);
        }
        // 3. ฮีโร่ Idle ปกติ → ลดนิดหน่อย
        else if (hero.Status == HeroStatus.Idle)
        {
            hero.ReduceFatigue(0.10f);
        }

        // 4. เช็คว่าถึง threshold ของ CSV ไหม → แจ้ง WarningSystem
        CheckFatigueThreshold(hero, fatigueTable);
    }
}

float GetBuildingRecoveryBonus()
{
    // หาอาคาร recovery ที่ operational (โรงเตี๊ยม BLD004, สปา BLD005)
    float bonus = 0f;
    foreach (var b in cityBuildings)
    {
        if (!b.IsOperational || b.data == null) continue;
        var svc = GlobalDataLibrary.Instance?.GetService(b.data.buildingID);
        if (svc != null) bonus += svc.fatigueReducePct * 0.1f; // scale down
    }
    return Mathf.Min(bonus, 0.30f); // cap ที่ +30%
}

void CheckFatigueThreshold(HeroInstance hero, List<HeroFatigueData> table)
{
    if (table == null) return;
    // เทียบ hero.Fatigue กับ threshold ใน CSV
    // FTG002 Tired ≥ 0.33, FTG003 Exhausted ≥ 0.66, FTG004 Burnout = 1.0
    string level;
    if      (hero.Fatigue >= 1.0f) level = "FTG004";
    else if (hero.Fatigue >= 0.66f) level = "FTG003";
    else if (hero.Fatigue >= 0.33f) level = "FTG002";
    else return; // Fresh — ไม่ต้องแจ้ง

    var row = table.Find(f => f.fatigueID == level);
    if (row == null) return;

    WarningSystem.Instance?.AddAlert(
        WarningType.EconomyLoss,
        hero.heroID,
        $"😓 {hero.nameTH}: {row.effect} — แนะนำ: {row.recoveryMethod} ({row.costGold} gold)",
        hero.Fatigue
    );
}
*/
// END PATCH
