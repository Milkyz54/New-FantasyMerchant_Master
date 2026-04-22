// GameBootstrapper.cs  (v2 — เพิ่ม Combat systems)
// จุดเริ่มต้นเกม — สร้าง Singleton ทุกตัวในลำดับที่ถูกต้อง
// วางไฟล์นี้ใน Scene แรก (Bootstrapper Scene) เพียง 1 GameObject

using System.Collections.Generic;
using UnityEngine;

public class GameBootstrapper : MonoBehaviour
{
    [Header("Time")]
    [SerializeField] private float realSecondsPerGameHour = 60f;
    [SerializeField] private float startTimeOfDay        = 8f;

    [Header("Inventory")]
    [SerializeField] private int   maxHeroSlots      = 20;
    [SerializeField] private float maxHeroWeight     = 50f;
    [SerializeField] private int   maxWarehouseSlots = 200;
    [SerializeField] private int   startGold         = 500;

    void Awake()
    {
        // ======================================================
        // ลำดับ Execution: ห้ามเปลี่ยนถ้าไม่แน่ใจ
        // ระบบล่างต้องพร้อมก่อนระบบบน
        // ======================================================

        // 1. CSV Data (ทุกระบบต้องการข้อมูลจาก CSV)
        EnsureSystem<CSVLoader>("CSVLoader");

        // 2. Lookup table (ต้องหลัง CSV)
        EnsureSystem<GlobalDataLibrary>("GlobalDataLibrary");

        // 3. Inventory (ต้องก่อน Ledger — Ledger ฟัง event จาก Inventory)
        var inv = EnsureSystem<Inventory>("Inventory");
        inv.maxHeroSlots      = maxHeroSlots;
        inv.maxHeroWeight     = maxHeroWeight;
        inv.maxWarehouseSlots = maxWarehouseSlots;
        // [B1 FIX] ใช้ SetStartGold() แทนการ assign ตรง
        // การ assign inv.gold ตรงๆ จะไม่ trigger OnGoldChanged
        // → BankruptcyManager ไม่รู้ gold เริ่มต้น → CheckCrisis() ไม่ทำงาน
        inv.SetStartGold(startGold);

        // 4. Time (ต้องก่อน Ledger เพราะ Ledger ใช้ timestamp)
        var time = EnsureSystem<GameTimeManager>("GameTimeManager");
        time.realSecondsPerGameHour = realSecondsPerGameHour;
        time.startTimeOfDay         = startTimeOfDay;

        // 5. Ledger (ต้องหลัง Inventory + Time)
        EnsureSystem<EconomicLedger>("EconomicLedger");

        // 6. Market (ต้องหลัง Ledger)
        EnsureSystem<DynamicMarket>("DynamicMarket");

        // 7. Environment (independent)
        EnsureSystem<EnvironmentAffector>("EnvironmentAffector");
        EnsureSystem<WeatherManager>("WeatherManager");

        // 8. Bankruptcy (ต้องหลัง Inventory)
        EnsureSystem<BankruptcyManager>("BankruptcyManager");

        // 9. Warning (ต้องหลัง Bankruptcy + Environment)
        EnsureSystem<WarningSystem>("WarningSystem");

        // 10. Positive notification
        EnsureSystem<NotificationSystem>("NotificationSystem");

        // 11. DailyCycle (orchestrator — ต้องหลังทุกระบบ Economy)
        EnsureSystem<DailyCycleManager>("DailyCycleManager");

        // 12. Hero (ต้องหลัง Inventory + DailyCycle)
        EnsureSystem<HeroManager>("HeroManager");

        // 13. Hero fatigue orchestration
        EnsureSystem<HeroFatigueSystem>("HeroFatigueSystem");

        // 14. Farming / gathering
        EnsureSystem<FarmManager>("FarmManager");
        EnsureSystem<ResourceGathering>("ResourceGathering");

        // 15. Crafting
        EnsureSystem<CraftingManager>("CraftingManager");
        EnsureSystem<EquipmentManager>("EquipmentManager");
        EnsureSystem<UpgradeManager>("UpgradeManager");

        // 16. Dungeon (ต้องหลัง Hero + Inventory)
        EnsureSystem<DungeonManager>("DungeonManager");

        // 17. Boss Invasion (ต้องหลัง Hero + DailyCycle — sync cityBuildings)
        EnsureSystem<BossInvasionManager>("BossInvasionManager");

        // ======================================================
        // Wire up data
        // ======================================================

        var lib = GlobalDataLibrary.Instance;
        var csv = CSVLoader.Instance;
        if (lib != null && csv != null)
            lib.BuildFromCSV(csv);

        DynamicMarket.Instance?.Initialize(csv);

        // 18. Save (ต้องสุดท้าย — ต้องการทุก System พร้อมก่อน)
        EnsureSystem<LoginManager>("LoginManager");
        EnsureSystem<SaveManager>("SaveManager");
        var session = EnsureSystem<GameSessionManager>("GameSessionManager");
        EnsureSystem<GameFlowManager>("GameFlowManager");
        EnsureSystem<EarlyGameProgressionDirector>("EarlyGameProgressionDirector");

        // [B2 FIX] BankruptcyManager.Awake() subscribe event ขณะสร้าง
        // แต่ Inventory/GameTimeManager อาจยังไม่ได้ค่า config ครบในตอนนั้น
        // → force re-subscribe หลังทุก system wire-up เสร็จ
        BankruptcyManager.Instance?.RewireEvents();

        session.InitializeSession();
        ValidateCriticalWiring();
        StartupHealthReport.Run();

        Debug.Log("[GameBootstrapper] ✅ ระบบทั้งหมดพร้อม!");
    }

    static T EnsureSystem<T>(string name) where T : MonoBehaviour
    {
        var existing = FindAnyObjectByType<T>();
        if (existing != null) return existing;
        var go = new GameObject(name);
        DontDestroyOnLoad(go);
        return go.AddComponent<T>();
    }

    void ValidateCriticalWiring()
    {
        bool ok =
            CSVLoader.Instance != null &&
            GlobalDataLibrary.Instance != null &&
            Inventory.Instance != null &&
            GameTimeManager.Instance != null &&
            EconomicLedger.Instance != null &&
            DynamicMarket.Instance != null &&
            SaveManager.Instance != null &&
            GameSessionManager.Instance != null;

        if (!ok)
        {
            Debug.LogError("[GameBootstrapper] Critical system wiring failed. Check singleton setup and script compile errors.");
            return;
        }

        // Refresh cross-system state after full bootstrap/load for deterministic startup.
        DailyCycleManager.Instance?.RefreshEventMarketModifiers();
        DynamicMarket.Instance?.RefreshContextModifiers(broadcast: false);
        WarningSystem.Instance?.EvaluateAll(DailyCycleManager.Instance?.cityBuildings ?? new List<BuildingInstance>());
    }
}
