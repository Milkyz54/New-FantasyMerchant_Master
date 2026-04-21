using UnityEditor;
using UnityEngine;

public static class FantasyMerchantCreateSystemsMenu
{
    [MenuItem("GameObject/Fantasy Merchant/Simulation Systems (Clock, Weather, Boss Invasion)", false, 10)]
    public static void CreateSimulationSystems()
    {
        var go = new GameObject("SimulationSystems");
        go.AddComponent<SimulationClock>();
        go.AddComponent<SeasonWeatherSystem>();
        go.AddComponent<BossInvasionSystem>();
        Undo.RegisterCreatedObjectUndo(go, "Create Simulation Systems");
        Selection.activeGameObject = go;
    }
}
