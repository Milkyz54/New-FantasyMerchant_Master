using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Central list of imported ScriptableObjects. Assign references in the inspector (e.g. drag from Assets/_Data/Imported).
/// Use <see cref="EnumeratePlants"/> / <see cref="EnumerateItems"/> with a scope filter for Plan B vs full builds.
/// </summary>
[CreateAssetMenu(fileName = "GameContentDatabase", menuName = "Fantasy Merchant/Game Content Database")]
public class GameContentDatabase : ScriptableObject
{
    [SerializeField] private PlantData[] plants = Array.Empty<PlantData>();
    [SerializeField] private ItemDefinition[] items = Array.Empty<ItemDefinition>();
    [SerializeField] private HeroDefinition[] heroes = Array.Empty<HeroDefinition>();
    [SerializeField] private MonsterDefinition[] monsters = Array.Empty<MonsterDefinition>();

    public IReadOnlyList<PlantData> AllPlants => plants ?? Array.Empty<PlantData>();
    public IReadOnlyList<ItemDefinition> AllItems => items ?? Array.Empty<ItemDefinition>();
    public IReadOnlyList<HeroDefinition> AllHeroes => heroes ?? Array.Empty<HeroDefinition>();
    public IReadOnlyList<MonsterDefinition> AllMonsters => monsters ?? Array.Empty<MonsterDefinition>();

    public PlantData FindPlantById(string itemId)
    {
        if (string.IsNullOrEmpty(itemId))
        {
            return null;
        }

        foreach (var p in plants ?? Array.Empty<PlantData>())
        {
            if (p != null && p.ItemId == itemId)
            {
                return p;
            }
        }

        return null;
    }

    public ItemDefinition FindItemById(string itemId)
    {
        if (string.IsNullOrEmpty(itemId))
        {
            return null;
        }

        foreach (var i in items ?? Array.Empty<ItemDefinition>())
        {
            if (i != null && i.ItemId == itemId)
            {
                return i;
            }
        }

        return null;
    }

    public IEnumerable<PlantData> EnumeratePlants(ContentScopeKind? scopeFilter)
    {
        foreach (var p in plants ?? Array.Empty<PlantData>())
        {
            if (p == null)
            {
                continue;
            }

            if (scopeFilter.HasValue && p.ContentScope != scopeFilter.Value)
            {
                continue;
            }

            yield return p;
        }
    }

    public IEnumerable<ItemDefinition> EnumerateItems(ContentScopeKind? scopeFilter)
    {
        foreach (var i in items ?? Array.Empty<ItemDefinition>())
        {
            if (i == null)
            {
                continue;
            }

            if (scopeFilter.HasValue && i.ContentScope != scopeFilter.Value)
            {
                continue;
            }

            yield return i;
        }
    }

    public IEnumerable<HeroDefinition> EnumerateHeroes(ContentScopeKind? scopeFilter)
    {
        foreach (var h in heroes ?? Array.Empty<HeroDefinition>())
        {
            if (h == null)
            {
                continue;
            }

            if (scopeFilter.HasValue && h.ContentScope != scopeFilter.Value)
            {
                continue;
            }

            yield return h;
        }
    }

    public IEnumerable<MonsterDefinition> EnumerateMonsters(ContentScopeKind? scopeFilter)
    {
        foreach (var m in monsters ?? Array.Empty<MonsterDefinition>())
        {
            if (m == null)
            {
                continue;
            }

            if (scopeFilter.HasValue && m.ContentScope != scopeFilter.Value)
            {
                continue;
            }

            yield return m;
        }
    }
}
