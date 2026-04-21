using UnityEngine;

[CreateAssetMenu(fileName = "NewMonsterDefinition", menuName = "Fantasy Merchant/Data/Monster")]
public class MonsterDefinition : ScriptableObject
{
    [SerializeField] private string monsterId;
    [SerializeField] private string monsterTypeName;
    [SerializeField] private string levelRange;
    [SerializeField] private int hp;
    [SerializeField] private int atk;
    [SerializeField] private int dropGoldMin;
    [SerializeField] private int dropGoldMax;
    [SerializeField] private string dropItem;
    [SerializeField] private string dropRate;
    [SerializeField] private string notes;
    [SerializeField] private string sourceFilePath;
    [SerializeField] private ContentScopeKind contentScope = ContentScopeKind.PlanB;

    public string MonsterId => monsterId;
    public string MonsterTypeName => monsterTypeName;
    public string LevelRange => levelRange;
    public int Hp => hp;
    public int Atk => atk;
    public int DropGoldMin => dropGoldMin;
    public int DropGoldMax => dropGoldMax;
    public string DropItem => dropItem;
    public string DropRate => dropRate;
    public string Notes => notes;
    public string SourceFilePath => sourceFilePath;
    public ContentScopeKind ContentScope => contentScope;

    public void ApplyImportedMonster(
        string id,
        string name,
        string levelRangeValue,
        int hpValue,
        int atkValue,
        int dropGoldMinValue,
        int dropGoldMaxValue,
        string dropItemValue,
        string dropRateValue,
        string notesValue,
        string sourcePath,
        ContentScopeKind scopeKind)
    {
        monsterId = id;
        monsterTypeName = name;
        levelRange = levelRangeValue;
        hp = Mathf.Max(0, hpValue);
        atk = Mathf.Max(0, atkValue);
        dropGoldMin = Mathf.Max(0, dropGoldMinValue);
        dropGoldMax = Mathf.Max(dropGoldMin, dropGoldMaxValue);
        dropItem = dropItemValue;
        dropRate = dropRateValue;
        notes = notesValue;
        sourceFilePath = sourcePath;
        contentScope = scopeKind;
    }

    private void OnValidate()
    {
        hp = Mathf.Max(0, hp);
        atk = Mathf.Max(0, atk);
        dropGoldMin = Mathf.Max(0, dropGoldMin);
        dropGoldMax = Mathf.Max(dropGoldMin, dropGoldMax);
    }
}
