using UnityEngine;

public class HeroFatigueSystem : MonoBehaviour
{
    public static HeroFatigueSystem Instance { get; private set; }

    [Header("Fatigue Tuning")]
    [Range(0f, 1f)] public float dungeonFatiguePerDay = 0.18f;
    [Range(0f, 1f)] public float invasionFatiguePerDay = 0.15f;
    [Range(0f, 1f)] public float partTimeFatiguePerDay = 0.10f;
    [Range(0f, 1f)] public float idleRecoveryPerDay = 0.08f;
    [Range(0f, 1f)] public float restingRecoveryPerDay = 0.18f;
    [Range(0f, 1f)] public float autoRestThreshold = 0.85f;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (GameTimeManager.Instance != null)
            GameTimeManager.Instance.OnDayEnd += HandleDayEnd;
    }

    void OnDestroy()
    {
        if (GameTimeManager.Instance != null)
            GameTimeManager.Instance.OnDayEnd -= HandleDayEnd;
    }

    void HandleDayEnd(CalendarDate date)
    {
        var heroes = HeroManager.Instance?.Heroes;
        if (heroes == null || heroes.Count == 0) return;

        float cityRecoveryBonus = GetCityRecoveryBonus();
        foreach (var hero in heroes)
        {
            if (hero == null || !hero.IsAlive) continue;

            switch (hero.Status)
            {
                case HeroStatus.InDungeon:
                    hero.AddFatigue(dungeonFatiguePerDay);
                    break;
                case HeroStatus.InInvasion:
                    hero.AddFatigue(invasionFatiguePerDay);
                    break;
                case HeroStatus.PartTimeJob:
                    hero.AddFatigue(partTimeFatiguePerDay);
                    break;
                case HeroStatus.Resting:
                    hero.ReduceFatigue(restingRecoveryPerDay + cityRecoveryBonus);
                    break;
                default:
                    hero.ReduceFatigue(idleRecoveryPerDay + cityRecoveryBonus * 0.5f);
                    break;
            }

            ApplyFatigueWarning(hero);

            if (hero.Fatigue >= autoRestThreshold && hero.Status == HeroStatus.Idle)
                hero.SetStatus(HeroStatus.Resting);
            else if (hero.Status == HeroStatus.Resting && hero.Fatigue <= 0.25f)
                hero.SetStatus(HeroStatus.Idle);
        }
    }

    float GetCityRecoveryBonus()
    {
        float bonus = 0f;
        var buildings = DailyCycleManager.Instance?.cityBuildings;
        if (buildings == null) return bonus;

        foreach (var building in buildings)
        {
            if (building?.data == null || !building.IsOperational) continue;

            string serviceID = building.data.buildingID switch
            {
                "BLD004" => "SV001",
                "BLD005" => "SE002",
                _ => null
            };
            if (string.IsNullOrWhiteSpace(serviceID)) continue;

            var service = GlobalDataLibrary.Instance?.GetService(serviceID);
            if (service != null)
                bonus += service.fatigueReducePct * 0.2f;
        }

        return Mathf.Clamp(bonus, 0f, 0.30f);
    }

    void ApplyFatigueWarning(HeroInstance hero)
    {
        var fatigueTable = CSVLoader.Instance?.FatigueLevels;
        if (fatigueTable == null) return;

        string fatigueId = hero.Fatigue switch
        {
            >= 1.0f => "FTG004",
            >= 0.66f => "FTG003",
            >= 0.33f => "FTG002",
            _ => null
        };

        if (string.IsNullOrWhiteSpace(fatigueId))
        {
            WarningSystem.Instance?.ClearAlert(WarningType.HeroFatigue, hero.heroID);
            return;
        }

        var row = fatigueTable.Find(f => f.fatigueID == fatigueId);
        if (row == null) return;

        WarningSystem.Instance?.AddAlert(
            WarningType.HeroFatigue,
            hero.heroID,
            $"😓 {hero.nameTH}: {row.effect} — แนะนำ: {row.recoveryMethod}",
            Mathf.Clamp01(hero.Fatigue));
    }
}
