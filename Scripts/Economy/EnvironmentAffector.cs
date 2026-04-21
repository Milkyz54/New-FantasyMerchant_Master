// EnvironmentAffector.cs
// รับ Carbon Footprint จากกิจกรรมต่างๆ แล้วส่งผลกลับ Gameplay
// ถ้า Carbon สูงเกิน → Fatigue เพิ่มเร็ว x1.5, ราคา Eco ดีขึ้น, เปิด Event พิเศษ

using UnityEngine;

public enum EnvironmentLevel { Clean, Neutral, Polluted, Toxic }

public class EnvironmentAffector : MonoBehaviour
{
    public static EnvironmentAffector Instance { get; private set; }

    [Header("Thresholds (Carbon Units)")]
    public int cleanThreshold    = 0;
    public int neutralThreshold  = 100;
    public int pollutedThreshold = 300;
    // > 300 = Toxic

    [Header("Current State")]
    [SerializeField] private int   _carbonLevel    = 0;
    [SerializeField] private float _fatigueMultiplier = 1f;
    [SerializeField] private float _ecoGoodBonus   = 1f; // ตัวคูณราคาสินค้า eco

    public int              CarbonLevel       => _carbonLevel;
    public EnvironmentLevel CurrentLevel      => GetLevel(_carbonLevel);
    public float            FatigueMultiplier => _fatigueMultiplier;
    public float            EcoGoodBonus      => _ecoGoodBonus;

    // Events
    public event System.Action<EnvironmentLevel> OnLevelChanged;
    public event System.Action<float>            OnFatigueMultiplierChanged;

    private EnvironmentLevel _lastLevel = EnvironmentLevel.Neutral;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // ฟัง event จาก GameTimeManager
        if (GameTimeManager.Instance != null)
        {
            GameTimeManager.Instance.OnEventStarted += HandleEventStarted;
            GameTimeManager.Instance.OnEventEnded   += HandleEventEnded;
            GameTimeManager.Instance.OnDayEnd       += HandleDayEnd;
        }
    }

    void OnDestroy()
    {
        if (GameTimeManager.Instance != null)
        {
            GameTimeManager.Instance.OnEventStarted -= HandleEventStarted;
            GameTimeManager.Instance.OnEventEnded   -= HandleEventEnded;
            GameTimeManager.Instance.OnDayEnd       -= HandleDayEnd;
        }
    }

    // ==================== Carbon API ====================

    /// <summary>เพิ่ม carbon จากกิจกรรม (เรียกจาก activity system)</summary>
    public void AddCarbon(int amount, string source = "")
    {
        _carbonLevel += amount;
        Debug.Log($"[Environment] Carbon +{amount} from {source} → total {_carbonLevel}");
        Recalculate();
    }

    /// <summary>ลด carbon (เช่น ปลูกต้นไม้, event วันสิ่งแวดล้อม)</summary>
    public void ReduceCarbon(int amount)
    {
        _carbonLevel = Mathf.Max(0, _carbonLevel - amount);
        Recalculate();
    }

    // ==================== Internal ====================

    void Recalculate()
    {
        var newLevel = GetLevel(_carbonLevel);

        // อัปเดต fatigue multiplier
        float newMult = newLevel switch
        {
            EnvironmentLevel.Clean    => 0.9f,   // bonus: ล้าช้าลง
            EnvironmentLevel.Neutral  => 1.0f,
            EnvironmentLevel.Polluted => 1.5f,   // ล้าเร็วขึ้น 50%
            EnvironmentLevel.Toxic    => 2.0f,   // ล้าเร็วขึ้น 100%
            _                         => 1.0f
        };

        float newEcoBonus = newLevel switch
        {
            EnvironmentLevel.Clean    => 1.3f,   // สินค้า eco ขายดี
            EnvironmentLevel.Neutral  => 1.0f,
            EnvironmentLevel.Polluted => 0.8f,
            EnvironmentLevel.Toxic    => 0.5f,
            _                         => 1.0f
        };

        bool multChanged = !Mathf.Approximately(_fatigueMultiplier, newMult);
        _fatigueMultiplier = newMult;
        _ecoGoodBonus      = newEcoBonus;

        if (newLevel != _lastLevel)
        {
            Debug.Log($"[Environment] Level เปลี่ยน: {_lastLevel} → {newLevel} (Carbon={_carbonLevel})");
            _lastLevel = newLevel;
            OnLevelChanged?.Invoke(newLevel);
        }
        if (multChanged)
            OnFatigueMultiplierChanged?.Invoke(_fatigueMultiplier);
    }

    void HandleDayEnd(CalendarDate date)
    {
        // BUG E FIX: ถ้า carbonLevel = 0 ไม่ต้อง decay (ป้องกัน Mathf.Max(1,0)=1 ที่เรียก ReduceCarbon ซ้ำฟรี)
        if (_carbonLevel <= 0) return;
        // Natural decay: ลด carbon 5% ต่อวัน (ธรรมชาติฟื้นฟู), ขั้นต่ำ 1
        int decay = Mathf.Max(1, Mathf.RoundToInt(_carbonLevel * 0.05f));
        ReduceCarbon(decay);
    }

    void HandleEventStarted(ActiveSeasonalEvent ev)
    {
        AddCarbon(ev.carbonImpact, $"event:{ev.eventID}");

        // ถ้าเป็น Green Day → ลด carbon พิเศษ
        if (ev.eventID == "EV004")
            ReduceCarbon(50);
    }

    void HandleEventEnded(string eventID) { /* carbon ถูก decay ต่อเนื่องอยู่แล้ว */ }

    public static EnvironmentLevel GetLevel(int carbon)
    {
        if (carbon <= 0)   return EnvironmentLevel.Clean;
        if (carbon <= 100) return EnvironmentLevel.Neutral;
        if (carbon <= 300) return EnvironmentLevel.Polluted;
        return EnvironmentLevel.Toxic;
    }

    /// <summary>ตัวคูณ Stamina Cost ของฮีโร่ตามสภาพแวดล้อม</summary>
    public float GetStaminaCostMultiplier() => _fatigueMultiplier;

    /// <summary>ตัวคูณราคาของ eco-friendly items ในตลาด</summary>
    public float GetEcoPriceMultiplier() => _ecoGoodBonus;

    // BUG G FIX: เพิ่ม LoadCarbon() ที่ SaveManager ต้องการ
    /// <summary>โหลด carbon level กลับมาหลัง Load Game</summary>
    public void LoadCarbon(int savedCarbon)
    {
        _carbonLevel = Mathf.Max(0, savedCarbon);
        _lastLevel   = EnvironmentLevel.Neutral; // force recalc เพื่อให้ fire event ถูกต้อง
        Recalculate();
        Debug.Log($"[Environment] Carbon loaded: {_carbonLevel} → {CurrentLevel}");
    }
}
