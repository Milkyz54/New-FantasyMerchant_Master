public static class CraftSystem
{
    public static bool CanCraft(string recipeID, int times = 1)
        => CraftingManager.Instance != null && CraftingManager.Instance.CanCraft(recipeID, times);

    public static bool Craft(string recipeID, int times = 1)
        => CraftingManager.Instance != null && CraftingManager.Instance.Craft(recipeID, times);
}
