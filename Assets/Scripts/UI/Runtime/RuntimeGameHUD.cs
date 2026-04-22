using System.Linq;
using System.Text;
using UnityEngine;

public class RuntimeGameHUD : MonoBehaviour
{
    private Vector2 _heroScroll;
    private Vector2 _farmScroll;
    private string _statusMessage = string.Empty;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void EnsureHud()
    {
        if (Object.FindAnyObjectByType<RuntimeGameHUD>() != null)
            return;

        var go = new GameObject("RuntimeGameHUD");
        Object.DontDestroyOnLoad(go);
        go.AddComponent<RuntimeGameHUD>();
    }

    void OnEnable()
    {
        if (GameFlowManager.Instance != null)
            GameFlowManager.Instance.OnStateChanged += HandleStateChanged;
    }

    void OnDisable()
    {
        if (GameFlowManager.Instance != null)
            GameFlowManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    void HandleStateChanged(GameFlowState state)
    {
        _statusMessage = $"State changed to {state}";
    }

    void OnGUI()
    {
        if (GameFlowManager.Instance == null)
            return;

        GUI.skin.label.wordWrap = true;
        GUI.Box(new Rect(8, 8, 540, 26), $"FantasyMerchant | Flow: {GameFlowManager.Instance.CurrentState}");

        switch (GameFlowManager.Instance.CurrentState)
        {
            case GameFlowState.MainMenu:
                DrawMainMenu();
                break;
            case GameFlowState.Gameplay:
                DrawGameplayHud();
                break;
            case GameFlowState.Summary:
                DrawSummary();
                break;
            case GameFlowState.FailState:
                DrawFailState();
                break;
        }
    }

    void DrawMainMenu()
    {
        GUI.Box(new Rect(16, 44, 520, 220), "Main Menu");
        if (GUI.Button(new Rect(30, 80, 230, 30), "Continue"))
        {
            bool loaded = GameFlowManager.Instance.ContinueGame();
            _statusMessage = loaded ? "Loaded save successfully" : "No save found or load failed";
        }

        if (GUI.Button(new Rect(280, 80, 230, 30), "New Game"))
        {
            GameFlowManager.Instance.StartNewGame();
            _statusMessage = "Started a fresh session";
        }

        if (GUI.Button(new Rect(30, 120, 230, 30), "Run Startup Health Check"))
            _statusMessage = StartupHealthReport.Run() ? "Startup health PASS" : "Startup health FAIL";

        if (GUI.Button(new Rect(280, 120, 230, 30), "Open Gameplay HUD"))
            GameFlowManager.Instance.StartGameplay();

        GUI.Label(new Rect(30, 165, 480, 80), _statusMessage);
    }

    void DrawGameplayHud()
    {
        DrawTopActions();
        DrawHeroPanel();
        DrawFarmPanel();
        DrawCraftPanel();
        DrawDungeonPanel();
        DrawBuildPalettePanel();
        DrawSavePanel();
    }

    void DrawTopActions()
    {
        GUI.Box(new Rect(16, 44, 1120, 72), "Core Loop Controls");
        GUI.Label(new Rect(30, 68, 360, 20), BuildStatusLine());

        if (GUI.Button(new Rect(400, 66, 170, 24), "Advance One Day"))
        {
            GameTimeManager.Instance?.AdvanceOneDayForDebug();
            _statusMessage = "Day advanced";
        }

        if (GUI.Button(new Rect(580, 66, 170, 24), "Open Summary"))
            GameFlowManager.Instance.OpenSummary();

        if (GUI.Button(new Rect(760, 66, 170, 24), "Main Menu"))
            GameFlowManager.Instance.EnterMainMenu();

        if (GUI.Button(new Rect(940, 66, 180, 24), "Emergency Loan +250"))
        {
            bool ok = BankruptcyManager.Instance != null && BankruptcyManager.Instance.RequestEmergencyLoan(250);
            _statusMessage = ok ? "Emergency loan granted" : "Emergency loan unavailable";
        }

        if (GUI.Button(new Rect(940, 92, 180, 20), "Create Next Building"))
        {
            bool ok = TryCreateNextBuilding();
            _statusMessage = ok ? "Created next building from CSV list" : "No more buildings to create";
        }
    }

    void DrawHeroPanel()
    {
        GUI.Box(new Rect(16, 124, 360, 260), "Heroes");
        var heroes = HeroManager.Instance?.Heroes;
        if (heroes == null)
        {
            GUI.Label(new Rect(30, 150, 320, 40), "HeroManager not ready");
            return;
        }

        if (GUI.Button(new Rect(30, 150, 160, 24), "Recruit HR003"))
        {
            bool ok = HeroManager.Instance.Recruit("HR003");
            _statusMessage = ok ? "Recruited HR003" : "Recruit failed";
        }

        if (GUI.Button(new Rect(200, 150, 160, 24), "Refresh Stamina"))
        {
            foreach (var hero in heroes)
                hero.RestoreStamina(hero.maxStamina);
            _statusMessage = "Restored hero stamina";
        }

        var viewRect = new Rect(30, 180, 330, 190);
        var contentRect = new Rect(0, 0, 300, Mathf.Max(180, heroes.Count * 44));
        _heroScroll = GUI.BeginScrollView(viewRect, _heroScroll, contentRect);
        for (int i = 0; i < heroes.Count; i++)
        {
            var h = heroes[i];
            GUI.Label(new Rect(0, i * 44, 290, 42), $"{h.nameTH} [{h.grade}] HP {h.CurrentHP}/{h.MaxHP} ST {h.CurrentStamina}/{h.maxStamina} {h.Status}");
        }
        GUI.EndScrollView();
    }

    void DrawFarmPanel()
    {
        GUI.Box(new Rect(384, 124, 360, 260), "Farm + Gathering");
        var farm = FarmManager.Instance;
        var inv = Inventory.Instance;
        if (farm == null || inv == null)
        {
            GUI.Label(new Rect(398, 150, 330, 40), "FarmManager/Inventory not ready");
            return;
        }

        if (GUI.Button(new Rect(398, 150, 160, 24), "Plant PLOT001"))
        {
            bool ok = farm.PlantCrop("PLOT001", "RS003", "สมุนไพร", Season.Spring, 3, 3);
            _statusMessage = ok ? "Planted on PLOT001" : "Plant failed";
        }

        if (GUI.Button(new Rect(568, 150, 160, 24), "Harvest PLOT001"))
        {
            int harvested = farm.Harvest("PLOT001");
            _statusMessage = harvested > 0 ? $"Harvested {harvested}" : "Harvest not ready";
        }

        if (GUI.Button(new Rect(398, 182, 160, 24), "Use UT001 Water"))
        {
            bool ok = farm.UseWateringItem("PLOT001", "UT001", fromWarehouse: true);
            _statusMessage = ok ? "Watered plot with UT001" : "Watering failed";
        }

        if (GUI.Button(new Rect(568, 182, 160, 24), "Gather RS004 Node"))
        {
            var hero = HeroManager.Instance?.GetHero("HR001") ?? HeroManager.Instance?.GetAvailableHeroes()?.FirstOrDefault();
            bool ok = ResourceGathering.Instance != null && ResourceGathering.Instance.Gather("NODE_MINE_01", hero, 1);
            _statusMessage = ok ? "Gather action succeeded" : "Gather action failed";
        }

        var viewRect = new Rect(398, 214, 330, 156);
        var contentRect = new Rect(0, 0, 300, Mathf.Max(140, farm.plots.Count * 38));
        _farmScroll = GUI.BeginScrollView(viewRect, _farmScroll, contentRect);
        for (int i = 0; i < farm.plots.Count; i++)
        {
            var p = farm.plots[i];
            string crop = string.IsNullOrWhiteSpace(p.cropItemID) ? "-" : p.cropItemID;
            GUI.Label(new Rect(0, i * 38, 290, 34), $"{p.plotID} crop:{crop} {p.daysGrown}/{p.daysToHarvest} ready:{p.readyToHarvest}");
        }
        GUI.EndScrollView();
    }

    void DrawCraftPanel()
    {
        GUI.Box(new Rect(752, 124, 384, 120), "Crafting + Market");
        if (GUI.Button(new Rect(766, 150, 180, 24), "Craft UT001"))
        {
            bool ok = CraftingManager.Instance != null && CraftingManager.Instance.Craft("CR001", 1);
            _statusMessage = ok ? "Crafted CR001" : "Craft failed";
        }

        if (GUI.Button(new Rect(956, 150, 166, 24), "Sell RS003 x3"))
        {
            int revenue = DynamicMarket.Instance != null ? DynamicMarket.Instance.SellItem("RS003", 3) : 0;
            bool ok = revenue > 0;
            _statusMessage = ok ? "Sold RS003 x3" : "Sell failed";
        }

        if (GUI.Button(new Rect(766, 182, 180, 24), "Buy RS002 x3"))
        {
            bool ok = DynamicMarket.Instance != null && DynamicMarket.Instance.BuyItem("RS002", 3);
            _statusMessage = ok ? "Bought RS002 x3" : "Buy failed";
        }

        if (GUI.Button(new Rect(956, 182, 166, 24), "Refresh market"))
        {
            DynamicMarket.Instance?.RefreshContextModifiers(true);
            _statusMessage = "Market context refreshed";
        }
    }

    void DrawDungeonPanel()
    {
        GUI.Box(new Rect(752, 252, 384, 132), "Dungeon");
        if (GUI.Button(new Rect(766, 278, 180, 24), "Start HR001 Run"))
        {
            var hero = HeroManager.Instance?.GetHero("HR001") ?? HeroManager.Instance?.GetAvailableHeroes()?.FirstOrDefault();
            bool ok = DungeonManager.Instance != null && hero != null && DungeonManager.Instance.StartRun(hero);
            _statusMessage = ok ? "Dungeon run started" : "Cannot start dungeon run";
        }

        if (GUI.Button(new Rect(956, 278, 166, 24), "Advance Floor"))
        {
            bool ok = DungeonManager.Instance != null && DungeonManager.Instance.AdvanceFloor();
            _statusMessage = ok ? $"Advanced to floor {DungeonManager.Instance.CurrentFloor}" : "Advance floor failed";
        }

        if (GUI.Button(new Rect(766, 310, 180, 24), "Escape Dungeon"))
        {
            DungeonManager.Instance?.Escape();
            _statusMessage = "Escape requested";
        }

        if (GUI.Button(new Rect(956, 310, 166, 24), "Force Invasion Check"))
        {
            BossInvasionManager.Instance?.RunScheduledChecksNow();
            _statusMessage = "Invasion schedule checked";
        }
    }

    void DrawSavePanel()
    {
        GUI.Box(new Rect(16, 392, 1120, 90), "Persistence + Status");
        if (GUI.Button(new Rect(30, 418, 130, 26), "Save"))
        {
            SaveManager.Instance?.SaveGame();
            _statusMessage = "Save requested";
        }
        if (GUI.Button(new Rect(170, 418, 130, 26), "Load"))
        {
            bool ok = SaveManager.Instance != null && SaveManager.Instance.LoadGame();
            _statusMessage = ok ? "Load completed" : "Load failed";
        }
        if (GUI.Button(new Rect(310, 418, 130, 26), "Delete Save"))
        {
            SaveManager.Instance?.DeleteSave();
            _statusMessage = "Save deleted";
        }
        GUI.Label(new Rect(450, 410, 670, 64), _statusMessage);
    }

    void DrawBuildPalettePanel()
    {
        GUI.Box(new Rect(16, 490, 1120, 92), "Build Palette (บ้าน/แปลงผัก/สวนสนุก/บล็อก)");

        if (GUI.Button(new Rect(30, 520, 160, 24), "Add House"))
        {
            bool ok = RuntimeWorldVisualizer.Instance != null &&
                      (RuntimeWorldVisualizer.Instance.TryAddBuildingByNameContains("House") ||
                       RuntimeWorldVisualizer.Instance.TryAddBuildingById("BLD001"));
            _statusMessage = ok ? "House added" : "House add failed";
        }

        if (GUI.Button(new Rect(200, 520, 160, 24), "Add Farm Plot"))
        {
            bool ok = RuntimeWorldVisualizer.Instance != null && RuntimeWorldVisualizer.Instance.TryAddFarmPlot();
            _statusMessage = ok ? "Farm plot added" : "Farm plot add failed";
        }

        if (GUI.Button(new Rect(370, 520, 160, 24), "Add Amusement"))
        {
            bool ok = RuntimeWorldVisualizer.Instance != null &&
                      (RuntimeWorldVisualizer.Instance.TryAddBuildingByNameContains("Amusement") ||
                       RuntimeWorldVisualizer.Instance.TryAddBuildingById("BLD003"));
            _statusMessage = ok ? "Amusement park added" : "Amusement add failed";
        }

        if (GUI.Button(new Rect(540, 520, 160, 24), "Add Block"))
        {
            RuntimeWorldVisualizer.Instance?.AddDecorBlock("block", new Color(0.60f, 0.60f, 0.65f), new Vector2(1.1f, 1.1f));
            _statusMessage = "Decor block added";
        }

        if (GUI.Button(new Rect(710, 520, 200, 24), "Add Market Building"))
        {
            bool ok = RuntimeWorldVisualizer.Instance != null &&
                      (RuntimeWorldVisualizer.Instance.TryAddBuildingByNameContains("Market") ||
                       RuntimeWorldVisualizer.Instance.TryAddBuildingById("BLD002"));
            _statusMessage = ok ? "Market building added" : "Market add failed";
        }
    }

    void DrawSummary()
    {
        GUI.Box(new Rect(16, 44, 900, 360), "Daily Summary");
        var sb = new StringBuilder();
        var now = GameTimeManager.Instance?.Now;
        sb.AppendLine(now != null ? $"Date: Y{now.year} M{now.month} D{now.day} {now.timeOfDay:00.00}h" : "Date: n/a");
        sb.AppendLine($"Gold: {Inventory.Instance?.gold ?? 0}");
        sb.AppendLine($"Net/day estimate: {DailyCycleManager.Instance?.EstimateDailyNetIncome() ?? 0}");
        sb.AppendLine($"Outstanding upkeep debt: {DailyCycleManager.Instance?.OutstandingUpkeepDebt ?? 0}");
        sb.AppendLine($"Missed upkeep days: {DailyCycleManager.Instance?.MissedUpkeepDays ?? 0}");
        sb.AppendLine($"Active heroes: {HeroManager.Instance?.Heroes?.Count ?? 0}");
        sb.AppendLine($"Farm plots: {FarmManager.Instance?.plots?.Count ?? 0}");
        sb.AppendLine($"Warnings: {WarningSystem.Instance?.ActiveAlerts?.Count ?? 0}");
        GUI.Label(new Rect(30, 76, 860, 220), sb.ToString());

        if (GUI.Button(new Rect(30, 330, 180, 30), "Back to Gameplay"))
            GameFlowManager.Instance.ReturnToGameplay();
        if (GUI.Button(new Rect(220, 330, 180, 30), "Main Menu"))
            GameFlowManager.Instance.EnterMainMenu();
    }

    void DrawFailState()
    {
        GUI.Box(new Rect(16, 44, 740, 240), "Fail State");
        GUI.Label(new Rect(30, 78, 700, 90),
            "เศรษฐกิจล้มเหลวขั้นวิกฤต กรุณาเริ่มเกมใหม่หรือโหลดเซฟก่อนหน้าเพื่อกู้สถานการณ์");

        if (GUI.Button(new Rect(30, 180, 200, 30), "Load Last Save"))
        {
            bool ok = SaveManager.Instance != null && SaveManager.Instance.LoadGame();
            if (ok) GameFlowManager.Instance.StartGameplay();
        }

        if (GUI.Button(new Rect(240, 180, 200, 30), "Start New Game"))
            GameFlowManager.Instance.StartNewGame();

        if (GUI.Button(new Rect(450, 180, 200, 30), "Main Menu"))
            GameFlowManager.Instance.EnterMainMenu();
    }

    string BuildStatusLine()
    {
        var now = GameTimeManager.Instance?.Now;
        return $"Gold {Inventory.Instance?.gold ?? 0} | Date {(now != null ? now.ToString() : "n/a")} | Crisis {BankruptcyManager.Instance?.CurrentCrisisLevel.ToString() ?? "n/a"}";
    }

    static bool TryCreateNextBuilding()
    {
        var csv = CSVLoader.Instance;
        var daily = DailyCycleManager.Instance;
        if (csv?.Assets == null || daily == null) return false;

        foreach (var asset in csv.Assets)
        {
            if (asset == null || string.IsNullOrWhiteSpace(asset.buildingID)) continue;
            bool exists = daily.cityBuildings.Exists(b => b?.data?.buildingID == asset.buildingID);
            if (exists) continue;

            return daily.GetOrCreateBuilding(asset.buildingID) != null;
        }

        return false;
    }
}
