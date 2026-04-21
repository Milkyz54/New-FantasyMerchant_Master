using System.Collections.Generic;
using UnityEngine;

public enum NotificationType
{
    HeroLevelUp,
    CraftSuccess,
    EquipmentUpgraded,
    WeeklyProfitRecord,
    HeroGradeRolled,
}

[System.Serializable]
public class PositiveNotification
{
    public NotificationType type;
    public string targetID;
    public string messageTH;
    public float severity;
}

public class NotificationSystem : MonoBehaviour
{
    public static NotificationSystem Instance { get; private set; }

    private readonly List<PositiveNotification> _activeNotifications = new();
    public IReadOnlyList<PositiveNotification> ActiveNotifications => _activeNotifications;

    public event System.Action<PositiveNotification> OnNotificationAdded;
    public event System.Action<NotificationType, string> OnNotificationCleared;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (HeroManager.Instance != null)
            HeroManager.Instance.OnHeroLevelUp += HandleHeroLevelUp;
        if (HeroManager.Instance != null)
            HeroManager.Instance.OnHeroGradeRolled += HandleHeroGradeRolled;
        if (CraftingManager.Instance != null)
            CraftingManager.Instance.OnCraftCompleted += HandleCraftCompleted;
        if (UpgradeManager.Instance != null)
            UpgradeManager.Instance.OnUpgradeCompleted += HandleUpgradeCompleted;
        if (EconomicLedger.Instance != null)
            EconomicLedger.Instance.OnDayClosed += HandleDayClosed;
    }

    void OnDestroy()
    {
        if (HeroManager.Instance != null)
            HeroManager.Instance.OnHeroLevelUp -= HandleHeroLevelUp;
        if (HeroManager.Instance != null)
            HeroManager.Instance.OnHeroGradeRolled -= HandleHeroGradeRolled;
        if (CraftingManager.Instance != null)
            CraftingManager.Instance.OnCraftCompleted -= HandleCraftCompleted;
        if (UpgradeManager.Instance != null)
            UpgradeManager.Instance.OnUpgradeCompleted -= HandleUpgradeCompleted;
        if (EconomicLedger.Instance != null)
            EconomicLedger.Instance.OnDayClosed -= HandleDayClosed;
    }

    public void AddNotification(NotificationType type, string targetID, string messageTH, float severity)
    {
        var existing = _activeNotifications.Find(n => n.type == type && n.targetID == targetID);
        if (existing != null)
        {
            existing.messageTH = messageTH;
            existing.severity = severity;
            OnNotificationAdded?.Invoke(existing);
            return;
        }

        var notification = new PositiveNotification
        {
            type = type,
            targetID = targetID,
            messageTH = messageTH,
            severity = severity
        };
        _activeNotifications.Add(notification);
        OnNotificationAdded?.Invoke(notification);
    }

    public void ClearNotification(NotificationType type, string targetID)
    {
        int removed = _activeNotifications.RemoveAll(n => n.type == type && n.targetID == targetID);
        if (removed > 0)
            OnNotificationCleared?.Invoke(type, targetID);
    }

    void HandleHeroLevelUp(HeroInstance hero)
    {
        if (hero == null) return;
        AddNotification(NotificationType.HeroLevelUp, hero.heroID,
            $"✨ {hero.nameTH} เลเวลอัปเป็น Lv{hero.level}", 0.7f);
    }

    void HandleCraftCompleted(CraftingRecipeData recipe, int times)
    {
        if (recipe == null) return;
        AddNotification(NotificationType.CraftSuccess, recipe.recipeID,
            $"🛠 คราฟ {recipe.outputNameTH} สำเร็จ x{recipe.outputQty * times} [{recipe.tier}]", 0.8f);
    }

    void HandleUpgradeCompleted(HeroInstance hero, WeaponInstance weapon, UpgradeRecipeData recipe)
    {
        if (hero == null || weapon?.data == null || recipe == null) return;
        AddNotification(NotificationType.EquipmentUpgraded, $"{hero.heroID}:{weapon.data.weaponID}",
            $"🔧 {hero.nameTH} อัปเกรด {weapon.data.weaponNameTH} เป็นขั้น {weapon.upgradeLevel}", 0.85f);
    }

    void HandleDayClosed(DailyEconomySummary summary)
    {
        if (summary == null || summary.netProfit <= 0 || EconomicLedger.Instance == null) return;

        int previousBest = EconomicLedger.Instance.GetBestNetProfitRecentDays(7, includeCurrentDay: false);
        if (summary.netProfit > previousBest)
        {
            AddNotification(NotificationType.WeeklyProfitRecord,
                $"{summary.year}-{summary.month:D2}-{summary.day:D2}",
                $"📈 วันนี้ทำกำไรสูงสุดในรอบสัปดาห์: {summary.netProfit} ทอง", 0.9f);
        }
    }

    void HandleHeroGradeRolled(HeroInstance hero, HeroGrade grade, string catalystItemID)
    {
        if (hero == null) return;
        float severity = grade == HeroGrade.S ? 0.95f : grade == HeroGrade.A ? 0.85f : 0.7f;
        AddNotification(NotificationType.HeroGradeRolled, hero.heroID,
            $"🌟 {hero.nameTH} ได้เกรด {grade} จาก {GlobalDataLibrary.Instance?.GetItemName(catalystItemID) ?? catalystItemID}", severity);
    }
}
