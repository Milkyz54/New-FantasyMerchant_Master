using UnityEngine;

[CreateAssetMenu(fileName = "NewHeroDefinition", menuName = "Fantasy Merchant/Data/Hero")]
public class HeroDefinition : ScriptableObject
{
    [SerializeField] private string heroId;
    [SerializeField] private string heroTypeName;
    [SerializeField] private string role;
    [SerializeField] private string grade;
    [SerializeField] private int baseHp;
    [SerializeField] private int baseAtk;
    [SerializeField] private string skill;
    [SerializeField] private string scaling;
    [SerializeField] private int costGold;
    [SerializeField] private string notes;
    [SerializeField] private string sourceFilePath;
    [SerializeField] private ContentScopeKind contentScope = ContentScopeKind.PlanB;

    public string HeroId => heroId;
    public string HeroTypeName => heroTypeName;
    public string Role => role;
    public string Grade => grade;
    public int BaseHp => baseHp;
    public int BaseAtk => baseAtk;
    public string Skill => skill;
    public string Scaling => scaling;
    public int CostGold => costGold;
    public string Notes => notes;
    public string SourceFilePath => sourceFilePath;
    public ContentScopeKind ContentScope => contentScope;

    public void ApplyImportedHero(
        string id,
        string name,
        string roleValue,
        string gradeValue,
        int baseHpValue,
        int baseAtkValue,
        string skillValue,
        string scalingValue,
        int costGoldValue,
        string notesValue,
        string sourcePath,
        ContentScopeKind scopeKind)
    {
        heroId = id;
        heroTypeName = name;
        role = roleValue;
        grade = gradeValue;
        baseHp = Mathf.Max(0, baseHpValue);
        baseAtk = Mathf.Max(0, baseAtkValue);
        skill = skillValue;
        scaling = scalingValue;
        costGold = Mathf.Max(0, costGoldValue);
        notes = notesValue;
        sourceFilePath = sourcePath;
        contentScope = scopeKind;
    }

    private void OnValidate()
    {
        baseHp = Mathf.Max(0, baseHp);
        baseAtk = Mathf.Max(0, baseAtk);
        costGold = Mathf.Max(0, costGold);
    }
}
