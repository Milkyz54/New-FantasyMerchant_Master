using System.Collections.Generic;
using UnityEngine;

public class RuntimeWorldVisualizer : MonoBehaviour
{
    private readonly Dictionary<string, GameObject> _farmObjects = new();
    private readonly Dictionary<string, GameObject> _buildingObjects = new();
    private readonly Dictionary<string, GameObject> _heroObjects = new();

    private Sprite _pixel;
    private GameObject _ground;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void EnsureVisualizer()
    {
        if (Object.FindAnyObjectByType<RuntimeWorldVisualizer>() != null)
            return;

        var go = new GameObject("RuntimeWorldVisualizer");
        Object.DontDestroyOnLoad(go);
        go.AddComponent<RuntimeWorldVisualizer>();
    }

    void Awake()
    {
        _pixel = BuildPixelSprite();
        ConfigureCamera();
        EnsureGround();
    }

    void Update()
    {
        SyncFarmPlots();
        SyncBuildings();
        SyncHeroes();
    }

    void ConfigureCamera()
    {
        var cam = Camera.main;
        if (cam == null) return;
        cam.backgroundColor = new Color(0.45f, 0.80f, 0.45f);
        cam.orthographic = true;
        cam.orthographicSize = 5.6f;
        cam.transform.position = new Vector3(0f, 0f, -10f);
    }

    void EnsureGround()
    {
        if (_ground != null) return;
        _ground = CreateRect("Ground", new Vector3(0f, -0.3f, 8f), new Vector2(24f, 13f), new Color(0.38f, 0.72f, 0.32f), -20);
    }

    void SyncFarmPlots()
    {
        var farm = FarmManager.Instance;
        if (farm == null || farm.plots == null) return;

        for (int i = 0; i < farm.plots.Count; i++)
        {
            var plot = farm.plots[i];
            if (plot == null || string.IsNullOrWhiteSpace(plot.plotID)) continue;

            if (!_farmObjects.TryGetValue(plot.plotID, out var go) || go == null)
            {
                go = CreateRect($"Plot_{plot.plotID}", new Vector3(-7f + i * 2.2f, -2.6f, 0f), new Vector2(1.8f, 1.2f), new Color(0.45f, 0.32f, 0.20f), 5);
                _farmObjects[plot.plotID] = go;
            }

            var sr = go.GetComponent<SpriteRenderer>();
            sr.color = plot.readyToHarvest
                ? new Color(0.87f, 0.78f, 0.28f)
                : plot.isPlanted
                    ? new Color(0.26f, 0.58f, 0.20f)
                    : new Color(0.45f, 0.32f, 0.20f);
        }
    }

    void SyncBuildings()
    {
        var daily = DailyCycleManager.Instance;
        if (daily == null || daily.cityBuildings == null) return;

        int idx = 0;
        foreach (var building in daily.cityBuildings)
        {
            if (building?.data == null || string.IsNullOrWhiteSpace(building.data.buildingID)) continue;
            string id = building.data.buildingID;

            if (!_buildingObjects.TryGetValue(id, out var go) || go == null)
            {
                go = CreateRect($"Building_{id}", new Vector3(-7f + idx * 2.2f, 1.7f, 0f), new Vector2(1.5f, 1.5f), new Color(0.62f, 0.63f, 0.70f), 6);
                _buildingObjects[id] = go;
            }

            float ratio = building.data.maxDurability > 0
                ? Mathf.Clamp01((float)building.CurrentDurability / building.data.maxDurability)
                : 1f;
            go.GetComponent<SpriteRenderer>().color = Color.Lerp(new Color(0.75f, 0.25f, 0.22f), new Color(0.62f, 0.63f, 0.70f), ratio);
            idx++;
        }
    }

    void SyncHeroes()
    {
        var heroManager = HeroManager.Instance;
        if (heroManager == null || heroManager.Heroes == null) return;

        for (int i = 0; i < heroManager.Heroes.Count; i++)
        {
            var hero = heroManager.Heroes[i];
            if (hero == null || string.IsNullOrWhiteSpace(hero.heroID)) continue;

            if (!_heroObjects.TryGetValue(hero.heroID, out var go) || go == null)
            {
                go = CreateRect($"Hero_{hero.heroID}", new Vector3(-7f + i * 1.6f, -0.6f, 0f), new Vector2(0.9f, 1.4f), new Color(0.22f, 0.45f, 0.86f), 10);
                _heroObjects[hero.heroID] = go;
            }

            go.transform.position = new Vector3(-7f + i * 1.6f, -0.6f, 0f);
            go.GetComponent<SpriteRenderer>().color = hero.IsAlive
                ? hero.Status == HeroStatus.InDungeon ? new Color(0.65f, 0.42f, 0.85f) : new Color(0.22f, 0.45f, 0.86f)
                : new Color(0.2f, 0.2f, 0.2f);
        }
    }

    GameObject CreateRect(string name, Vector3 position, Vector2 size, Color color, int sortingOrder)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        go.transform.position = position;
        go.transform.localScale = new Vector3(size.x, size.y, 1f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = _pixel;
        sr.color = color;
        sr.sortingOrder = sortingOrder;
        return go;
    }

    Sprite BuildPixelSprite()
    {
        var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
    }
}
