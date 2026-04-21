using UnityEngine;

public enum ItemType
{
    Unknown,
    Plant,
    Material,
    Seed,
    Consumable,
    Equipment,
    Tool,
    Currency,
    Resource
}

[CreateAssetMenu(fileName = "NewItemDefinition", menuName = "Fantasy Merchant/Data/Item")]
public class ItemDefinition : ScriptableObject
{
    [Header("Core Identity")]
    [SerializeField] private string itemId;
    [SerializeField] private string displayName;
    [SerializeField] private ItemType itemCategory = ItemType.Unknown;

    [Header("Economy")]
    [SerializeField] private int baseValue;
    [SerializeField] private string description;
    [SerializeField] private string iconPath;

    [Header("Import Trace")]
    [SerializeField] private string sourceFilePath;

    [Header("Build")]
    [SerializeField] private ContentScopeKind contentScope = ContentScopeKind.PlanB;

    public string ItemId => itemId;
    public string DisplayName => displayName;
    public ItemType ItemCategory => itemCategory;
    public int BaseValue => baseValue;
    public string Description => description;
    public string IconPath => iconPath;
    public string SourceFilePath => sourceFilePath;
    public ContentScopeKind ContentScope => contentScope;

    public void ApplyImportedItem(
        string id,
        string name,
        ItemType type,
        int baseValueAmount,
        string descriptionText,
        string iconPathValue,
        string sourcePath,
        ContentScopeKind scopeKind)
    {
        ApplyCommonImport(
            id,
            name,
            type,
            baseValueAmount,
            descriptionText,
            iconPathValue,
            sourcePath,
            scopeKind);
    }

    protected void ApplyCommonImport(
        string id,
        string name,
        ItemType type,
        int baseValueAmount,
        string descriptionText,
        string iconPathValue,
        string sourcePath,
        ContentScopeKind scopeKind)
    {
        itemId = id;
        displayName = name;
        itemCategory = type;
        baseValue = Mathf.Max(0, baseValueAmount);
        description = descriptionText;
        iconPath = iconPathValue;
        sourceFilePath = sourcePath;
        contentScope = scopeKind;
    }

    protected void ForceItemType(ItemType type)
    {
        itemCategory = type;
    }

    protected virtual void OnValidate()
    {
        baseValue = Mathf.Max(0, baseValue);
    }
}
