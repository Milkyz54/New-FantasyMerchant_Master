// BossInvasionManager.cs
// ระบบบอสบุกเมือง 10:00 / 15:00 / 20:00
// Anti-Farm: รับรางวัลได้วันละ 1 ครั้ง/tier
// อิงจาก Concept หน้า 47-49

using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum InvasionState { Idle, Incoming, Fighting, Resolved }

[System.Serializable]
public class InvasionRecord
{
    public InvasionDifficulty difficulty;
    public bool               playerFought;
    public bool               playerWon;
    public string             rewardItemID;
    public bool               rewardClaimed;
}

public class BossInvasionManager : MonoBehaviour
{
    public static BossInvasionManager Instance { get; private set; }

    [Header("Timing (game-hours)")]
    public float invasionHour_Easy  = 10f;
    public float invasionHour_Mid   = 15f;
    public float invasionHour_Hard  = 20f;
    public float invasionDuration   = 900f; // 15 นาที realtime

    [Header("City Defense")]
    public List<BuildingInstance> cityBuildings = new();

    private bool _easyDone, _midDone, _hardDone;

    public InvasionState      State       { get; private set; } = InvasionState.Idle;
    public InvasionDifficulty CurrentDiff { get; private set; }
    private BossData  _currentBoss;
    private int       _bossCurrentHP;
    private float     _timerRemaining;
    private Coroutine _timerCoroutine;

    public event System.Action<InvasionDifficulty, BossData> OnInvasionStarted;
    public event System.Action<InvasionRecord>               OnInvasionResolved;
    public event System.Action<float>                        OnTimerTick;
    public event System.Action<float>                        OnBossHPChanged;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (GameTimeManager.Instance != null)
        {
            GameTimeManager.Instance.OnHourChanged += CheckInvasionTrigger;
            GameTimeManager.Instance.OnDayEnd      += HandleDayEnd;
        }
        if (DailyCycleManager.Instance != null)
            cityBuildings = DailyCycleManager.Instance.cityBuildings;
    }

    void OnDestroy()
    {
        if (GameTimeManager.Instance != null)
        {
            GameTimeManager.Instance.OnHourChanged -= CheckInvasionTrigger;
            GameTimeManager.Instance.OnDayEnd      -= HandleDayEnd;
        }
    }

    void CheckInvasionTrigger(CalendarDate date)
    {
        if (State != InvasionState.Idle) return;
        float h = date.timeOfDay;
        if      (Mathf.Approximately(h, invasionHour_Easy) && !_easyDone) TriggerInvasion(InvasionDifficulty.Weak);
        else if (Mathf.Approximately(h, invasionHour_Mid)  && !_midDone)  TriggerInvasion(InvasionDifficulty.Mid);
        else if (Mathf.Approximately(h, invasionHour_Hard) && !_hardDone) TriggerInvasion(InvasionDifficulty.Hard);
    }

    void TriggerInvasion(InvasionDifficulty diff)
    {
        _currentBoss = GetBossForDifficulty(diff);
        if (_currentBoss == null) { Debug.LogWarning($"[Invasion] ไม่พบ boss data: {diff}"); return; }

        CurrentDiff    = diff;
        _bossCurrentHP = _currentBoss.hp;
        State          = InvasionState.Incoming;

        WarningSystem.Instance?.AddAlert(WarningType.CrisisEvent, $"invasion_{diff}",
            $"⚔️ {_currentBoss.bossName} บุกเมือง! [{diff}]", 0.9f);
        Debug.Log($"[Invasion] {_currentBoss.bossName} บุก! [{diff}]");
        OnInvasionStarted?.Invoke(diff, _currentBoss);

        if (_timerCoroutine != null) StopCoroutine(_timerCoroutine);
        _timerCoroutine = StartCoroutine(InvasionTimer(diff));
    }

    IEnumerator InvasionTimer(InvasionDifficulty diff)
    {
        _timerRemaining = invasionDuration;
        while (_timerRemaining > 0f && State != InvasionState.Resolved)
        {
            _timerRemaining -= Time.deltaTime;
            OnTimerTick?.Invoke(_timerRemaining);
            if (_timerRemaining <= 60f && _timerRemaining > 59f) Debug.Log("[Invasion] ⏰ เหลือ 1 นาที!");
            yield return null;
        }
        if (State != InvasionState.Resolved)
        {
            Debug.Log($"[Invasion] เวลาหมด — {_currentBoss?.bossName} ถอยออกไป");
            ResolveDefeat(diff);
        }
    }

    public void StartFight(List<HeroInstance> defenders)
    {
        if (State != InvasionState.Incoming && State != InvasionState.Fighting) return;
        if (defenders == null || defenders.Count == 0) return;
        State = InvasionState.Fighting;
        defenders.ForEach(h => h.SetStatus(HeroStatus.InInvasion));
        StartCoroutine(FightCoroutine(defenders));
    }

    IEnumerator FightCoroutine(List<HeroInstance> defenders)
    {
        while (_bossCurrentHP > 0 && _timerRemaining > 0f)
        {
            int dps = defenders.Where(h => h.IsAlive).Sum(h => h.EffectiveATK);
            dps = Mathf.RoundToInt(dps * (1f + GetCityHappinessBonus()));
            _bossCurrentHP -= dps;
            OnBossHPChanged?.Invoke(Mathf.Max(0f, (float)_bossCurrentHP / _currentBoss.hp));

            AttackRandomBuilding(CurrentDiff);
            defenders.Where(h => h.IsAlive).ToList()
                     .ForEach(h => h.EquippedWeapon?.OnAttack(false));

            if (_bossCurrentHP <= 0) { ResolveVictory(CurrentDiff, defenders); yield break; }
            yield return new WaitForSeconds(1f);
        }
        if (_timerRemaining <= 0f && State == InvasionState.Fighting)
            ResolveDefeat(CurrentDiff, defenders);
    }

    void ResolveVictory(InvasionDifficulty diff, List<HeroInstance> defenders)
    {
        State = InvasionState.Resolved;
        if (_timerCoroutine != null) { StopCoroutine(_timerCoroutine); _timerCoroutine = null; }
        defenders.ForEach(h => h.SetStatus(HeroStatus.Idle));

        var record = new InvasionRecord { difficulty = diff, playerFought = true, playerWon = true };

        if (!IsDailyClaimed(diff))
        {
            GiveReward(diff, record);
            SetDailyClaimed(diff);
            float ecoBonus = GetCityEconomyBonus();
            if (ecoBonus > 0f)
                Inventory.Instance?.AddGold(Mathf.RoundToInt(50 * ecoBonus),
                    TransactionType.BossReward, "invasion economy bonus");
        }
        else
            Debug.Log($"[Invasion] Anti-Farm: รับ {diff} reward แล้ววันนี้");

        WarningSystem.Instance?.ClearAlert(WarningType.CrisisEvent, $"invasion_{diff}");
        Debug.Log($"[Invasion] ✅ ชนะ [{diff}]");
        OnInvasionResolved?.Invoke(record);
        State = InvasionState.Idle;
    }

    void ResolveDefeat(InvasionDifficulty diff, List<HeroInstance> defenders = null)
    {
        State = InvasionState.Resolved;
        if (_timerCoroutine != null) { StopCoroutine(_timerCoroutine); _timerCoroutine = null; }
        defenders?.ForEach(h => h.SetStatus(HeroStatus.Idle));

        bool burnEffect = _currentBoss?.bossName?.Contains("Inferno") ?? false;
        foreach (var b in cityBuildings)
            b.OnBossInvasion(diff, burnEffect);

        var record = new InvasionRecord { difficulty = diff, playerFought = defenders != null, playerWon = false };
        WarningSystem.Instance?.ClearAlert(WarningType.CrisisEvent, $"invasion_{diff}");
        WarningSystem.Instance?.EvaluateAll(cityBuildings);
        Debug.Log($"[Invasion] ❌ แพ้ [{diff}] — เมืองเสียหาย");
        OnInvasionResolved?.Invoke(record);
        State = InvasionState.Idle;
    }

    void GiveReward(InvasionDifficulty diff, InvasionRecord record)
    {
        if (_currentBoss == null) return;
        if (Random.value <= _currentBoss.dropRate)
        {
            string item = _currentBoss.dropItem;
            Inventory.Instance?.AddItem(item, 1, desc: $"invasion {diff}");
            EconomicLedger.Instance?.LogItem(item, 1, TransactionType.BossReward, $"invasion {diff}");
            record.rewardItemID  = item;
            record.rewardClaimed = true;
            Debug.Log($"[Invasion] 🎁 {item}");
        }
    }

    void AttackRandomBuilding(InvasionDifficulty diff)
    {
        if (cityBuildings.Count == 0) return;
        if (Random.value > GetCityDefenseBonus()) // defense ลด chance โดน
        {
            var target = cityBuildings[Random.Range(0, cityBuildings.Count)];
            target.OnBossInvasion(diff, false);
        }
    }

    float GetCityHappinessBonus()
    {
        var crisis = BankruptcyManager.Instance?.CurrentCrisisLevel ?? CrisisLevel.Safe;
        return crisis switch { CrisisLevel.Safe => 0.10f, CrisisLevel.Warning => 0f,
            CrisisLevel.Danger => -0.10f, _ => -0.20f };
    }

    float GetCityEconomyBonus()
    {
        int net = DailyCycleManager.Instance?.EstimateDailyNetIncome() ?? 0;
        return net > 0 ? Mathf.Clamp01(net / 500f) * 0.20f : 0f;
    }

    float GetCityDefenseBonus()
    {
        var wall = cityBuildings.Find(b => b.data?.buildingID == "BLD009");
        return (wall != null && wall.IsOperational) ? 0.20f : 0f;
    }

    BossData GetBossForDifficulty(InvasionDifficulty diff)
    {
        var bosses = CSVLoader.Instance?.Bosses;
        if (bosses == null || bosses.Count == 0) return null;
        string target = diff switch
        {
            InvasionDifficulty.Weak => "BI001",
            InvasionDifficulty.Mid  => "BI002",
            _                       => "BI003"
        };
        return bosses.FirstOrDefault(b => b.bossID == target)
            ?? bosses[Mathf.Min((int)diff, bosses.Count - 1)];
    }

    bool IsDailyClaimed(InvasionDifficulty d) =>
        d == InvasionDifficulty.Weak ? _easyDone : d == InvasionDifficulty.Mid ? _midDone : _hardDone;

    void SetDailyClaimed(InvasionDifficulty d)
    {
        if (d == InvasionDifficulty.Weak) _easyDone = true;
        else if (d == InvasionDifficulty.Mid) _midDone = true;
        else _hardDone = true;
    }

    void HandleDayEnd(CalendarDate date) => _easyDone = _midDone = _hardDone = false;

    public float     BossHPPercent  => _currentBoss != null && _currentBoss.hp > 0
        ? Mathf.Max(0f, (float)_bossCurrentHP / _currentBoss.hp) : 0f;
    public float     TimerRemaining => _timerRemaining;
    public BossData  CurrentBoss    => _currentBoss;
}
