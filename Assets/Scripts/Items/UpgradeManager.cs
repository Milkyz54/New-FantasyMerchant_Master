using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    class ConsumedMaterial
    {
        public string itemID;
        public int qty;
    }

    public static UpgradeManager Instance { get; private set; }

    public event System.Action<HeroInstance, WeaponInstance, UpgradeRecipeData> OnUpgradeCompleted;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public UpgradeRecipeData GetNextUpgrade(HeroInstance hero)
    {
        var weapon = hero?.EquippedWeapon;
        var equipmentID = weapon?.data?.weaponID;
        if (string.IsNullOrWhiteSpace(equipmentID)) return null;
        return CSVLoader.Instance?.GetUpgradeRecipe(equipmentID, weapon.upgradeLevel + 1);
    }

    public bool CanUpgradeEquippedWeapon(HeroInstance hero)
    {
        var inventory = Inventory.Instance;
        var recipe = GetNextUpgrade(hero);
        if (inventory == null || recipe == null || hero?.EquippedWeapon == null) return false;

        if (!inventory.HasGold(recipe.goldCost)) return false;
        if (!string.IsNullOrWhiteSpace(recipe.material1ID) &&
            !inventory.HasItemAcrossStorage(recipe.material1ID, recipe.material1Qty)) return false;
        if (!string.IsNullOrWhiteSpace(recipe.material2ID) &&
            !inventory.HasItemAcrossStorage(recipe.material2ID, recipe.material2Qty)) return false;
        return true;
    }

    public bool UpgradeEquippedWeapon(string heroID)
    {
        var hero = HeroManager.Instance?.GetHero(heroID);
        var inventory = Inventory.Instance;
        var recipe = GetNextUpgrade(hero);
        if (hero == null || inventory == null || recipe == null || hero.EquippedWeapon == null) return false;
        if (!CanUpgradeEquippedWeapon(hero)) return false;

        if (!inventory.SpendGold(recipe.goldCost, TransactionType.Crafting, $"upgrade:{recipe.upgradeID}"))
            return false;

        if (!ConsumeUpgradeMaterialsSafely(inventory, recipe))
        {
            inventory.AddGold(recipe.goldCost, TransactionType.Crafting, $"upgrade-rollback:{recipe.upgradeID}");
            Debug.LogWarning($"[Upgrade] rollback {recipe.upgradeID} เพราะหักวัสดุไม่ครบ");
            return false;
        }

        hero.EquippedWeapon.ApplyUpgrade(recipe);
        OnUpgradeCompleted?.Invoke(hero, hero.EquippedWeapon, recipe);
        return true;
    }

    bool ConsumeUpgradeMaterialsSafely(Inventory inventory, UpgradeRecipeData recipe)
    {
        var consumed = new System.Collections.Generic.List<ConsumedMaterial>();

        if (!TryConsumeMaterial(inventory, recipe.material1ID, recipe.material1Qty, recipe.upgradeID, consumed))
        {
            RollbackMaterials(inventory, consumed);
            return false;
        }

        if (!TryConsumeMaterial(inventory, recipe.material2ID, recipe.material2Qty, recipe.upgradeID, consumed))
        {
            RollbackMaterials(inventory, consumed);
            return false;
        }

        return true;
    }

    bool TryConsumeMaterial(Inventory inventory, string itemID, int qty, string upgradeID,
        System.Collections.Generic.List<ConsumedMaterial> consumed)
    {
        if (string.IsNullOrWhiteSpace(itemID) || qty <= 0) return true;
        if (!inventory.ConsumeItemFromAnyStorage(itemID, qty, $"upgrade:{upgradeID}"))
            return false;
        consumed.Add(new ConsumedMaterial { itemID = itemID, qty = qty });
        return true;
    }

    void RollbackMaterials(Inventory inventory, System.Collections.Generic.List<ConsumedMaterial> consumed)
    {
        foreach (var entry in consumed)
            inventory.AddItem(entry.itemID, entry.qty, toWarehouse: true, desc: "upgrade-rollback");
    }
}
