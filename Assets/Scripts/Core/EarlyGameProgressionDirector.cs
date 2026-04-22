using UnityEngine;

public class EarlyGameProgressionDirector : MonoBehaviour
{
    public static EarlyGameProgressionDirector Instance { get; private set; }

    [Header("Early Progression Window")]
    [SerializeField] private int progressionEndDay = 20;
    [SerializeField] private int day5GoldBonus = 120;
    [SerializeField] private int day10GoldBonus = 180;
    [SerializeField] private int day15GoldBonus = 260;

    [Header("Comeback Safety Net")]
    [SerializeField] private int criticalGoldThreshold = 30;
    [SerializeField] private int comebackGoldGrant = 90;
    [SerializeField] private int maxComebackUses = 2;

    private int _comebackUses;
    private int _lastProcessedDay = -1;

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
        if (date == null || Inventory.Instance == null)
            return;

        if (_lastProcessedDay == date.day)
            return;
        _lastProcessedDay = date.day;

        ApplyMilestoneSupport(date.day);
        ApplyComebackSupport(date.day);
    }

    void ApplyMilestoneSupport(int day)
    {
        if (day > progressionEndDay)
            return;

        int bonus = day switch
        {
            5 => day5GoldBonus,
            10 => day10GoldBonus,
            15 => day15GoldBonus,
            _ => 0
        };

        if (bonus <= 0)
            return;

        Inventory.Instance.AddGold(bonus, TransactionType.GoldIn, $"progression_milestone_day_{day}");
        NotificationSystem.Instance?.AddNotification(
            NotificationType.WeeklyProfitRecord,
            $"milestone_day_{day}",
            $"โบนัสพัฒนา Day {day}: +{bonus} ทอง",
            severity: 0.5f);
    }

    void ApplyComebackSupport(int day)
    {
        if (day > progressionEndDay || _comebackUses >= maxComebackUses)
            return;
        if (Inventory.Instance.gold > criticalGoldThreshold)
            return;

        _comebackUses++;
        Inventory.Instance.AddGold(comebackGoldGrant, TransactionType.GoldIn, $"comeback_support_day_{day}");
        NotificationSystem.Instance?.AddNotification(
            NotificationType.WeeklyProfitRecord,
            $"comeback_day_{day}_{_comebackUses}",
            $"ระบบช่วยพยุงธุรกิจ: +{comebackGoldGrant} ทอง (ครั้งที่ {_comebackUses}/{maxComebackUses})",
            severity: 0.8f);
    }
}
