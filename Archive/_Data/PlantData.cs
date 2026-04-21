using UnityEngine;

[CreateAssetMenu(fileName = "NewPlantData", menuName = "Fantasy Merchant/Data/Plant")]
public class PlantData : ItemDefinition
{
    [Header("Legacy Fields")]
    [SerializeField] private string plantName;
    [SerializeField] private int seedCost;
    [SerializeField] private float growTime = 5f;
    [SerializeField] private int basePrice;

    [Header("Plant Details")]
    [SerializeField] private string category;
    [SerializeField] private string rarityLabel;
    [SerializeField] private string requiredTool;
    [SerializeField] private string seasonCondition;
    [SerializeField] private string businessInsight;
    [SerializeField] private int carbonFootprint;
    [SerializeField] private float freshnessDays;
    [SerializeField] private int sentimentScore;

    public string PlantName => plantName;
    public int SeedCost => seedCost;
    public float GrowTimeMinutes => growTime;
    public int BasePrice => basePrice;
    public string Category => category;
    public string RarityLabel => rarityLabel;
    public string RequiredTool => requiredTool;
    public string SeasonCondition => seasonCondition;
    public string BusinessInsight => businessInsight;
    public int CarbonFootprint => carbonFootprint;
    public float FreshnessDays => freshnessDays;
    public int SentimentScore => sentimentScore;

    public void ApplyImportedPlant(
        string id,
        string displayName,
        int seedCostValue,
        float growTimeMinutes,
        int basePriceValue,
        string categoryValue,
        string rarityValue,
        string requiredToolValue,
        string seasonConditionValue,
        string businessInsightValue,
        int carbonFootprintValue,
        float freshnessDaysValue,
        int sentimentScoreValue,
        string notesValue,
        string sourceFilePath,
        ContentScopeKind scopeKind)
    {
        ApplyCommonImport(
            id,
            displayName,
            ItemType.Plant,
            basePriceValue,
            notesValue,
            string.Empty,
            sourceFilePath,
            scopeKind);

        plantName = displayName;
        seedCost = Mathf.Max(0, seedCostValue);
        growTime = Mathf.Max(0f, growTimeMinutes);
        basePrice = Mathf.Max(0, basePriceValue);
        category = categoryValue;
        rarityLabel = rarityValue;
        requiredTool = requiredToolValue;
        seasonCondition = seasonConditionValue;
        businessInsight = businessInsightValue;
        carbonFootprint = carbonFootprintValue;
        freshnessDays = Mathf.Max(0f, freshnessDaysValue);
        sentimentScore = Mathf.Max(0, sentimentScoreValue);
    }

    protected override void OnValidate()
    {
        base.OnValidate();

        seedCost = Mathf.Max(0, seedCost);
        growTime = Mathf.Max(0f, growTime);
        basePrice = Mathf.Max(0, basePrice);
        freshnessDays = Mathf.Max(0f, freshnessDays);
        sentimentScore = Mathf.Max(0, sentimentScore);

        if (ItemCategory != ItemType.Plant)
        {
            ForceItemType(ItemType.Plant);
        }
    }
}
