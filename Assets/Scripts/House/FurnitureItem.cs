using System;
using UnityEngine;

namespace FantasyMerchant.House
{
    /// <summary>Furniture category enum (matches <c>category</c> in <c>HouseFurnitureData.json</c>).</summary>
    public enum FurnitureCategory
    {
        Flooring,
        Wallpaper,
        Bed,
        Sofa,
        Window,
        Tv,
        TvTable,
        CeilingLamp,
        DeskLamp,
        FloorLamp,
        Refrigerator,
        KitchenCounter,
        DiningTable,
        DiningChair,
        Oven,
        WashingMachine,
        Bookshelf,
        ChristmasTree,
        FlowerVase,
        PottedPlant,
        Wardrobe,
        DecorativeStatue,
        FestivalLights
    }

    /// <summary>
    /// Skeleton catalog entry from <c>HouseFurnitureData.json</c>. Read-only design data
    /// (id, name, category, price, special flags). Per design doc, lamps and festival lights
    /// auto-toggle with <c>DailyCycleSystem</c>; TVs show daily news; wardrobes open outfit UI.
    /// </summary>
    [Serializable]
    public class FurnitureDefinition
    {
        public string id;
        public string nameEn;
        public string category;
        public int price;
        public bool autoLamp;
        public bool isTv;
        public bool isWardrobe;
    }

    /// <summary>Skeleton root container matching <c>HouseFurnitureData.json</c> top-level structure.</summary>
    [Serializable]
    public class FurnitureDefinitionRoot
    {
        public int schemaVersion;
        public string source;
        public FurnitureDefinition[] furniture;
    }

    /// <summary>
    /// Skeleton runtime placed furniture instance (per design save format:
    /// <c>itemId</c>, <c>posX</c>, <c>posY</c>, <c>rotation</c>). Each placed item carries
    /// a stable guid for save/remove operations.
    /// </summary>
    [Serializable]
    public class FurnitureItem
    {
        public string instanceGuid;
        public string itemId;
        public float posX;
        public float posY;
        public int rotation;
    }
}
