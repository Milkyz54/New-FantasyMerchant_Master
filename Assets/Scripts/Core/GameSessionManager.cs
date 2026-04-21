using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class StarterItemGrant
{
    public string itemID;
    public int quantity = 1;
    public bool toWarehouse = true;
}

public class GameSessionManager : MonoBehaviour
{
    public static GameSessionManager Instance { get; private set; }

    [Header("Session Flow")]
    [SerializeField] private bool autoLoadExistingSave = true;

    [Header("Starter Roster")]
    [SerializeField] private List<string> starterHeroIDs = new() { "HR001", "HR002" };

    [Header("Starter Items")]
    [SerializeField] private List<StarterItemGrant> starterItems = new()
    {
        new StarterItemGrant { itemID = "RS002", quantity = 8, toWarehouse = true },
        new StarterItemGrant { itemID = "RS003", quantity = 8, toWarehouse = true },
        new StarterItemGrant { itemID = "RP009", quantity = 2, toWarehouse = true },
        new StarterItemGrant { itemID = "RP010", quantity = 1, toWarehouse = true },
        new StarterItemGrant { itemID = "UT001", quantity = 1, toWarehouse = true },
    };

    private bool _initialized;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void InitializeSession()
    {
        if (_initialized) return;
        if (!ValidateDependencies()) return;

        if (LoginManager.Instance != null && !LoginManager.Instance.EnsureAutoLogin())
        {
            Debug.LogError("[GameSessionManager] ไม่สามารถเข้าสู่ระบบ local profile ได้");
            return;
        }

        DailyCycleManager.Instance?.EnsureDefaultBuildings();
        DynamicMarket.Instance?.Initialize(CSVLoader.Instance);

        bool loaded = false;
        var saveManager = SaveManager.Instance;
        if (autoLoadExistingSave && saveManager != null && saveManager.HasSaveFile())
            loaded = saveManager.LoadGame();

        if (!loaded)
            SeedNewGame();

        NormalizeWorldState();
        _initialized = true;
        Debug.Log($"[GameSessionManager] Session ready | loadedSave={loaded} | profile={LoginManager.Instance?.CurrentDisplayName ?? "Unknown"}");
    }

    void SeedNewGame()
    {
        SeedStarterHeroes();
        SeedStarterItems();
        DailyCycleManager.Instance?.EnsureDefaultBuildings();
    }

    void SeedStarterHeroes()
    {
        var heroManager = HeroManager.Instance;
        if (heroManager == null || heroManager.Heroes.Count > 0) return;

        foreach (var heroID in starterHeroIDs)
        {
            if (string.IsNullOrWhiteSpace(heroID)) continue;

            var heroType = CSVLoader.Instance?.GetHeroType(heroID);
            if (heroType == null) continue;

            heroManager.RestoreHero(new HeroInstance.SaveData
            {
                heroID = heroID,
                level = 1,
                exp = 0,
                currentHP = heroType.baseHP,
                currentStamina = 100,
                fatigue = 0f,
                status = HeroStatus.Idle.ToString()
            });
        }
    }

    void SeedStarterItems()
    {
        var inventory = Inventory.Instance;
        if (inventory == null) return;

        foreach (var grant in starterItems)
        {
            if (grant == null || string.IsNullOrWhiteSpace(grant.itemID) || grant.quantity <= 0) continue;

            if (grant.toWarehouse)
            {
                int missing = grant.quantity - inventory.GetWarehouseCount(grant.itemID);
                if (missing > 0)
                    inventory.AddWarehouseItem(grant.itemID, missing, "starter package");
            }
            else
            {
                int missing = grant.quantity - inventory.GetItemCount(grant.itemID);
                if (missing > 0)
                    inventory.AddItem(grant.itemID, missing, desc: "starter package");
            }
        }
    }

    void NormalizeWorldState()
    {
        DailyCycleManager.Instance?.EnsureDefaultBuildings();
        FarmManager.Instance?.EnsureDefaultPlots();
        ResourceGathering.Instance?.EnsureDefaultNodes();

        var heroManager = HeroManager.Instance;
        if (heroManager != null && heroManager.Heroes.Count == 0)
            SeedStarterHeroes();
    }

    bool ValidateDependencies()
    {
        if (CSVLoader.Instance == null)
        {
            Debug.LogError("[GameSessionManager] CSVLoader ไม่พร้อม — ยกเลิกการเริ่ม session");
            return false;
        }

        if (Inventory.Instance == null || HeroManager.Instance == null || DailyCycleManager.Instance == null)
        {
            Debug.LogError("[GameSessionManager] ระบบหลักยังไม่พร้อม (Inventory/Hero/DailyCycle)");
            return false;
        }

        return true;
    }
}
