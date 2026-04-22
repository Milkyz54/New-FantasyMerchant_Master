using System;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class RuntimeSmokePlayModeTests
{
    private static readonly Type[] SingletonTypes =
    {
        typeof(GameBootstrapper),
        typeof(CSVLoader),
        typeof(GlobalDataLibrary),
        typeof(Inventory),
        typeof(GameTimeManager),
        typeof(EconomicLedger),
        typeof(DynamicMarket),
        typeof(EnvironmentAffector),
        typeof(WeatherManager),
        typeof(BankruptcyManager),
        typeof(WarningSystem),
        typeof(NotificationSystem),
        typeof(DailyCycleManager),
        typeof(HeroManager),
        typeof(HeroFatigueSystem),
        typeof(FarmManager),
        typeof(ResourceGathering),
        typeof(CraftingManager),
        typeof(EquipmentManager),
        typeof(UpgradeManager),
        typeof(DungeonManager),
        typeof(BossInvasionManager),
        typeof(LoginManager),
        typeof(SaveManager),
        typeof(GameSessionManager),
        typeof(DebtorNPC),
    };

    [UnitySetUp]
    public System.Collections.IEnumerator SetUp()
    {
        ResetAllSingletonObjects();
        EnsureBootstrapperExists();
        yield return null;
        yield return null;
    }

    [UnityTearDown]
    public System.Collections.IEnumerator TearDown()
    {
        ResetAllSingletonObjects();
        yield return null;
    }

    [UnityTest]
    public System.Collections.IEnumerator Bootstrap_CreatesCriticalRuntimeSystems()
    {
        yield return WaitForBootstrap();

        Assert.NotNull(GameBootstrapperMarker(), "Bootstrapper GameObject should exist");
        Assert.NotNull(CSVLoader.Instance);
        Assert.NotNull(GlobalDataLibrary.Instance);
        Assert.NotNull(Inventory.Instance);
        Assert.NotNull(GameTimeManager.Instance);
        Assert.NotNull(DynamicMarket.Instance);
        Assert.NotNull(SaveManager.Instance);
        Assert.NotNull(GameSessionManager.Instance);
    }

    [UnityTest]
    public System.Collections.IEnumerator NewSession_SeedsCoreStarterContent()
    {
        yield return WaitForBootstrap();

        Assert.GreaterOrEqual(HeroManager.Instance?.Heroes?.Count ?? 0, 2, "Starter heroes should be seeded");
        Assert.GreaterOrEqual(DailyCycleManager.Instance?.cityBuildings?.Count ?? 0, 1, "Default buildings should exist");
        Assert.GreaterOrEqual(FarmManager.Instance?.plots?.Count ?? 0, 3, "Default farm plots should exist");
        Assert.GreaterOrEqual(ResourceGathering.Instance?.nodes?.Count ?? 0, 3, "Default gathering nodes should exist");
        Assert.GreaterOrEqual(Inventory.Instance?.GetWarehouseCount("UT001") ?? 0, 1, "Starter utility item UT001 should exist");
    }

    [UnityTest]
    public System.Collections.IEnumerator SaveLoad_PreservesTimeAndWeather()
    {
        yield return WaitForBootstrap();

        ConfigureUniqueSaveStem("playmode_smoke");
        SaveManager.Instance.DeleteSave();

        GameTimeManager.Instance.LoadCalendar(day: 12, month: 7, year: 3, timeOfDay: 16.5f);
        WeatherManager.Instance.LoadWeather(WeatherType.Storm);
        SaveManager.Instance.SaveGame();

        GameTimeManager.Instance.LoadCalendar(day: 1, month: 1, year: 1, timeOfDay: 8f);
        WeatherManager.Instance.LoadWeather(WeatherType.Clear);

        Assert.IsTrue(SaveManager.Instance.LoadGame(), "Save file should load successfully");
        Assert.AreEqual(12, GameTimeManager.Instance.Now.day);
        Assert.AreEqual(7, GameTimeManager.Instance.Now.month);
        Assert.AreEqual(3, GameTimeManager.Instance.Now.year);
        Assert.AreEqual(16.5f, GameTimeManager.Instance.Now.timeOfDay, 0.01f);
        Assert.AreEqual(WeatherType.Storm, WeatherManager.Instance.CurrentWeather);
    }

    [UnityTest]
    public System.Collections.IEnumerator UpkeepDebt_SaveLoad_PersistsPenaltyState()
    {
        yield return WaitForBootstrap();

        ConfigureUniqueSaveStem("playmode_debt");
        SaveManager.Instance.DeleteSave();

        DailyCycleManager.Instance.LoadUpkeepPenaltyState(0, 0);
        DailyCycleManager.Instance.AddOutstandingDebt(amount: 240, daysIncrement: 3);
        Assert.Greater(DailyCycleManager.Instance.OutstandingUpkeepDebt, 0);
        Assert.GreaterOrEqual(DailyCycleManager.Instance.MissedUpkeepDays, 1);

        SaveManager.Instance.SaveGame();
        DailyCycleManager.Instance.LoadUpkeepPenaltyState(0, 0);

        Assert.IsTrue(SaveManager.Instance.LoadGame(), "Debt state should load from save");
        Assert.AreEqual(240, DailyCycleManager.Instance.OutstandingUpkeepDebt);
        Assert.AreEqual(3, DailyCycleManager.Instance.MissedUpkeepDays);
    }

    [UnityTest]
    public System.Collections.IEnumerator Invasion_TriggersBySchedule_AndNoDefenderCallIsSafe()
    {
        yield return WaitForBootstrap();

        var invasion = BossInvasionManager.Instance;
        Assert.NotNull(invasion);

        var checkTrigger = typeof(BossInvasionManager).GetMethod("CheckInvasionTrigger", BindingFlags.Instance | BindingFlags.NonPublic);
        var resolveDefeat = typeof(BossInvasionManager).GetMethod("ResolveDefeat", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.NotNull(checkTrigger);
        Assert.NotNull(resolveDefeat);

        checkTrigger.Invoke(invasion, new object[] { new CalendarDate { day = 1, month = 1, year = 1, timeOfDay = 10f } });
        Assert.AreEqual(InvasionState.Incoming, invasion.State);
        Assert.AreEqual(InvasionDifficulty.Weak, invasion.CurrentDiff);
        invasion.StartFight(new System.Collections.Generic.List<HeroInstance>()); // should not throw on empty defenders
        resolveDefeat.Invoke(invasion, new object[] { InvasionDifficulty.Weak, null });

        checkTrigger.Invoke(invasion, new object[] { new CalendarDate { day = 1, month = 1, year = 1, timeOfDay = 15f } });
        Assert.AreEqual(InvasionDifficulty.Mid, invasion.CurrentDiff);
        resolveDefeat.Invoke(invasion, new object[] { InvasionDifficulty.Mid, null });

        checkTrigger.Invoke(invasion, new object[] { new CalendarDate { day = 1, month = 1, year = 1, timeOfDay = 20f } });
        Assert.AreEqual(InvasionDifficulty.Hard, invasion.CurrentDiff);
        resolveDefeat.Invoke(invasion, new object[] { InvasionDifficulty.Hard, null });
    }

    [UnityTest]
    public System.Collections.IEnumerator BossHeartAndGradeRoll_PersistAfterSaveLoad()
    {
        yield return WaitForBootstrap();

        ConfigureUniqueSaveStem("playmode_grade");
        SaveManager.Instance.DeleteSave();

        var inventory = Inventory.Instance;
        var heroes = HeroManager.Instance;
        Assert.NotNull(inventory);
        Assert.NotNull(heroes);
        Assert.Greater(heroes.Heroes.Count, 0, "Need at least one starter hero");

        var giveBossHeart = typeof(BossInvasionManager).GetMethod("GiveBossHeart", BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.NotNull(giveBossHeart);
        giveBossHeart.Invoke(BossInvasionManager.Instance, new object[] { InvasionDifficulty.Hard });
        Assert.GreaterOrEqual(inventory.GetWarehouseCount("BH003"), 1, "Boss heart should be granted");

        var hero = heroes.Heroes[0];
        bool rerolled = heroes.RerollHeroGrade(hero.heroID, "BH003", fromWarehouse: true);
        Assert.IsTrue(rerolled, "Hero grade reroll should succeed");
        HeroGrade rolledGrade = heroes.GetHero(hero.heroID).grade;
        Assert.IsTrue(Enum.IsDefined(typeof(HeroGrade), rolledGrade));

        SaveManager.Instance.SaveGame();
        heroes.GetHero(hero.heroID).ApplyGrade(HeroGrade.C, preserveHealthRatio: true);
        Assert.IsTrue(SaveManager.Instance.LoadGame(), "Save should load");
        Assert.AreEqual(rolledGrade, heroes.GetHero(hero.heroID).grade, "Rolled grade should persist after load");
    }

    [UnityTest]
    public System.Collections.IEnumerator GameFlow_MainMenuToGameplayToSummary_Works()
    {
        yield return WaitForBootstrap();

        Assert.NotNull(GameFlowManager.Instance);
        Assert.AreEqual(GameFlowState.MainMenu, GameFlowManager.Instance.CurrentState);

        GameFlowManager.Instance.StartGameplay();
        Assert.AreEqual(GameFlowState.Gameplay, GameFlowManager.Instance.CurrentState);

        GameFlowManager.Instance.OpenSummary();
        Assert.AreEqual(GameFlowState.Summary, GameFlowManager.Instance.CurrentState);

        GameFlowManager.Instance.ReturnToGameplay();
        Assert.AreEqual(GameFlowState.Gameplay, GameFlowManager.Instance.CurrentState);
    }

    [UnityTest]
    public System.Collections.IEnumerator SaveLoad_FallsBackToLatestBackup_WhenPrimaryMissing()
    {
        yield return WaitForBootstrap();

        ConfigureUniqueSaveStem("playmode_backup");
        SaveManager.Instance.DeleteSave();

        Inventory.Instance.SetStartGold(321);
        SaveManager.Instance.SaveGame();

        Inventory.Instance.SetStartGold(654);
        SaveManager.Instance.SaveGame();

        string stem = LoginManager.Instance.CurrentProfile.saveFileStem;
        string savePath = Path.Combine(Application.persistentDataPath, $"{stem}.json");
        Assert.IsTrue(File.Exists(savePath), "Primary save file should exist before deletion");
        File.Delete(savePath);

        string backupGlob = $"{stem}.bak.*.json";
        var backups = Directory.GetFiles(Application.persistentDataPath, backupGlob);
        Assert.Greater(backups.Length, 0, "At least one backup should exist");

        Inventory.Instance.SetStartGold(0);
        bool loaded = SaveManager.Instance.LoadGame();
        Assert.IsTrue(loaded, "Load should succeed from backup");
        Assert.Greater(Inventory.Instance.gold, 0, "Loaded backup should restore non-zero gold");
    }

    private static System.Collections.IEnumerator WaitForBootstrap()
    {
        EnsureBootstrapperExists();
        for (int i = 0; i < 120; i++)
        {
            if (SaveManager.Instance != null && GameSessionManager.Instance != null)
                yield break;
            yield return null;
        }

        Assert.Fail("Timed out waiting for runtime bootstrap.");
    }

    private static GameObject GameBootstrapperMarker()
    {
        var bootstrap = UnityEngine.Object.FindAnyObjectByType<GameBootstrapper>();
        return bootstrap != null ? bootstrap.gameObject : null;
    }

    private static void ResetAllSingletonObjects()
    {
        foreach (var type in SingletonTypes)
        {
            var component = UnityEngine.Object.FindAnyObjectByType(type) as MonoBehaviour;
            if (component != null)
                UnityEngine.Object.DestroyImmediate(component.gameObject);

            var backingField = type.GetField("<Instance>k__BackingField", BindingFlags.Static | BindingFlags.NonPublic);
            backingField?.SetValue(null, null);
        }
    }

    private static void EnsureBootstrapperExists()
    {
        if (UnityEngine.Object.FindAnyObjectByType<GameBootstrapper>() != null)
            return;

        var go = new GameObject("GameBootstrapper_Test");
        UnityEngine.Object.DontDestroyOnLoad(go);
        go.AddComponent<GameBootstrapper>();
    }

    private static void ConfigureUniqueSaveStem(string prefix)
    {
        var profile = LoginManager.Instance?.CurrentProfile;
        if (profile == null)
            return;

        profile.saveFileStem = $"{prefix}_{Guid.NewGuid():N}";

        string expectedPath = Path.Combine(Application.persistentDataPath, $"{profile.saveFileStem}.json");
        if (File.Exists(expectedPath))
            File.Delete(expectedPath);
    }
}
