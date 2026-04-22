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
