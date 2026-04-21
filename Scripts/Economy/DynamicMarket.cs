// DynamicMarket.cs
// ระบบตลาดแบบ Dynamic — Supply & Demand ป้องกันความน่าเบื่อ
// ถ้าผู้เล่นขาย "ผัก" เยอะเกินไปใน 1 วัน ราคาพรุ่งนี้จะตก (Price Decay)
// ถ้าไม่ขายเลย ราคาค่อยๆ ฟื้น (Recovery)

using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class MarketEntry
{
    public string resourceID;
    public float  basePrice;
    public float  currentPrice;
    public float  volatilityFactor;  // 0.1 = Low, 0.3 = Med, 0.6 = High, 1.0 = Extreme
    public int    dailySellVolume;   // จำนวนที่ขายวันนี้
    public int    dailyBuyVolume;    // จำนวนที่ซื้อวันนี้
    public float  priceMin;
    public float  priceMax;
    // Modifier จาก event/season/environment
    public float  externalModifier  = 1f;
    public float  weatherModifier   = 1f;
    public float  environmentModifier = 1f;

    // "All" | "Spring" | "Summer" | "Autumn" | "Winter"
    // ขายได้เฉพาะฤดูที่กำหนด, "All" = ไม่จำกัดฤดู
    public string seasonAvailable   = "All";
}

public class DynamicMarket : MonoBehaviour
{
    public static DynamicMarket Instance { get; private set; }

    [Header("Tuning")]
    [Tooltip("ราคาตกต่อ % ของ volume ที่ขายเกิน threshold")]
    [Range(0f, 1f)] public float sellPressureRate   = 0.05f;
    [Tooltip("ราคาฟื้นต่อวันที่ไม่มี volume")]
    [Range(0f, 1f)] public float priceRecoveryRate  = 0.03f;
    [Tooltip("ขายเกินกี่ชิ้นถึงเริ่มกดราคา")]
    public int sellVolumeThreshold = 10;

    private Dictionary<string, MarketEntry> _market = new();

    public event System.Action<string, float> OnPriceChanged; // resourceID, newPrice

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (WeatherManager.Instance != null)
            WeatherManager.Instance.OnWeatherChanged += HandleWeatherChanged;
        if (EnvironmentAffector.Instance != null)
            EnvironmentAffector.Instance.OnLevelChanged += HandleEnvironmentChanged;
    }

    void OnDestroy()
    {
        if (WeatherManager.Instance != null)
            WeatherManager.Instance.OnWeatherChanged -= HandleWeatherChanged;
        if (EnvironmentAffector.Instance != null)
            EnvironmentAffector.Instance.OnLevelChanged -= HandleEnvironmentChanged;
    }

    /// <summary>เรียกหลัง GlobalDataLibrary พร้อม เพื่อ seed ข้อมูลราคาเริ่มต้น</summary>
    public void Initialize(CSVLoader csv)
    {
        if (csv?.Prices == null) return;
        foreach (var p in csv.Prices)
        {
            if (string.IsNullOrWhiteSpace(p.resourceID) || p.basePrice <= 0) continue;
            float vol = p.volatility switch
            {
                "ต่ำ"   => 0.10f,
                "กลาง"  => 0.30f,
                "สูง"   => 0.60f,
                "สูงมาก" => 1.00f,
                _       => 0.10f
            };
            // parse price range "30–80"
            float pMin = p.basePrice * 0.5f;
            float pMax = p.basePrice * 2.0f;
            var parts = !string.IsNullOrWhiteSpace(p.priceRange)
                ? p.priceRange.Split(new char[] {'-', '–'})
                : null;
            if (parts?.Length == 2)
            {
                if (float.TryParse(parts[0].Trim(), out float lo)) pMin = lo;
                if (float.TryParse(parts[1].Trim(), out float hi)) pMax = hi;
            }
            _market[p.resourceID] = new MarketEntry
            {
                resourceID       = p.resourceID,
                basePrice        = p.basePrice,
                currentPrice     = p.basePrice,
                volatilityFactor = vol,
                priceMin         = pMin,
                priceMax         = pMax,
                seasonAvailable  = string.IsNullOrWhiteSpace(p.seasonAvailable)
                                   ? "All" : p.seasonAvailable
            };
        }
        Debug.Log($"[DynamicMarket] Seeded {_market.Count} items");
        ApplyWeatherContext();
        ApplyEnvironmentContext();
    }

    // ==================== Player Transactions ====================

    /// <summary>
    /// ตรวจว่า resourceID นี้ซื้อ/ขายได้ในฤดูปัจจุบันไหม
    /// "All" หรือ null/empty = ทุกฤดู
    /// รองรับหลายฤดู เช่น "Summer,Winter" (คั่นด้วย comma)
    /// </summary>
    public bool IsAvailableInCurrentSeason(string resourceID)
    {
        if (!_market.TryGetValue(resourceID, out var entry)) return false;

        string allowed = entry.seasonAvailable;
        if (string.IsNullOrWhiteSpace(allowed) || allowed.Equals("All", System.StringComparison.OrdinalIgnoreCase))
            return true;

        Season current = GameTimeManager.Instance != null
            ? GameTimeManager.Instance.CurrentSeason
            : Season.Spring;

        // [M3 FIX] รองรับ multi-season เช่น "Summer,Winter"
        // เดิมรองรับแค่ฤดูเดียว — ถ้าใส่ "Summer,Winter" จะ return false เสมอ
        string currentStr = current.ToString();
        foreach (var s in allowed.Split(','))
        {
            if (string.Equals(s.Trim(), currentStr, System.StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    /// <summary>ผู้เล่นขายของ → กดดันราคา + รับเงิน</summary>
    public int SellItem(string resourceID, int qty)
    {
        if (string.IsNullOrWhiteSpace(resourceID) || qty <= 0) return 0;
        var inventory = Inventory.Instance;
        if (inventory == null) return 0;
        if (!_market.TryGetValue(resourceID, out var entry))
        {
            Debug.LogWarning($"[Market] ไม่รู้จัก {resourceID}");
            return 0;
        }

        // เช็ค seasonal availability ก่อนอนุญาตให้ขาย
        if (!IsAvailableInCurrentSeason(resourceID))
        {
            Season current = GameTimeManager.Instance?.CurrentSeason ?? Season.Spring;
            Debug.LogWarning(
                $"[Market] {resourceID} ขายได้เฉพาะฤดู '{entry.seasonAvailable}' " +
                $"แต่ตอนนี้คือ {current}");
            return 0; // UI ควรเช็ค IsAvailableInCurrentSeason() ก่อนแสดงปุ่ม Sell
        }

        // BUG FIX: Inventory.RemoveItem signature = (itemID, qty, fromWarehouse=false, desc="")
        // ต้องระบุ fromWarehouse=false ก่อน desc
        if (!inventory.RemoveItem(resourceID, qty, fromWarehouse: false, desc: "market sell")) return 0;

        int revenue = Mathf.RoundToInt(entry.currentPrice * qty);
        inventory.AddGold(revenue, TransactionType.MarketSell,
            $"ขาย {resourceID} x{qty} @ {entry.currentPrice:F1}");

        entry.dailySellVolume += qty;
        ApplySellPressure(entry);
        OnPriceChanged?.Invoke(resourceID, entry.currentPrice);
        return revenue;
    }

    /// <summary>ผู้เล่นซื้อของ → ดันราคาขึ้นเล็กน้อย</summary>
    public bool BuyItem(string resourceID, int qty)
    {
        if (string.IsNullOrWhiteSpace(resourceID) || qty <= 0) return false;
        var inventory = Inventory.Instance;
        if (inventory == null) return false;
        if (!_market.TryGetValue(resourceID, out var entry)) return false;

        // [M1 FIX] เช็ค season ก่อน — เดิมซื้อได้ทุกฤดูแม้ไอเทมเป็น seasonal
        if (!IsAvailableInCurrentSeason(resourceID))
        {
            Season current = GameTimeManager.Instance?.CurrentSeason ?? Season.Spring;
            Debug.LogWarning(
                $"[Market] {resourceID} ซื้อได้เฉพาะฤดู '{entry.seasonAvailable}' " +
                $"แต่ตอนนี้คือ {current}");
            return false;
        }

        int cost = Mathf.RoundToInt(entry.currentPrice * qty);

        // [M2 FIX] เช็คว่า inventory รับได้ก่อน แล้วค่อยหักเงิน
        // เดิม: SpendGold() ก่อน → ถ้า AddItem() ล้มเหลว (slot/weight เต็ม) เงินหายไปเลย
        if (!inventory.CanAddHeroItem(resourceID, qty))
        {
            Debug.LogWarning($"[Market] Inventory เต็ม ไม่สามารถซื้อ {resourceID} x{qty}");
            return false;
        }
        if (!inventory.SpendGold(cost, TransactionType.MarketBuy,
            $"ซื้อ {resourceID} x{qty} @ {entry.currentPrice:F1}")) return false;

        inventory.AddItem(resourceID, qty, desc: "market buy");
        entry.dailyBuyVolume += qty;
        ApplyBuyPressure(entry);
        OnPriceChanged?.Invoke(resourceID, entry.currentPrice);
        return true;
    }

    // ==================== Day End Tick ====================

    /// <summary>เรียกจาก DailyCycleManager ทุกวัน</summary>
    public void ProcessDayEnd()
    {
        foreach (var entry in _market.Values)
        {
            // [M4 FIX] ไอเทม out-of-season → freeze ราคาไว้, ข้าม recovery/modifier ทั้งหมด
            // เดิม: ยังคำนวณ RecoverPrice() และ externalModifier ทุกวัน
            // → ราคาขยับแม้ไม่มีใครซื้อขายได้จริง ทำให้กลับมาเปิดตลาดแล้วราคาผิดปกติ
            bool isSeasonActive = IsAvailableInCurrentSeason(entry.resourceID);
            if (!isSeasonActive)
            {
                // reset volume แต่ไม่แตะราคา
                entry.dailySellVolume = 0;
                entry.dailyBuyVolume  = 0;
                continue;
            }

            // Price decay จาก sell pressure ที่เหลือ
            // Recovery ถ้า volume ต่ำ
            if (entry.dailySellVolume == 0 && entry.dailyBuyVolume == 0)
                RecoverPrice(entry);

            // Apply external modifiers (event/weather)
            if (!Mathf.Approximately(entry.externalModifier, 1f))
            {
                float target = entry.basePrice * GetCombinedModifier(entry);
                entry.currentPrice = Mathf.Lerp(entry.currentPrice, target, 0.3f);
                entry.currentPrice = Mathf.Clamp(entry.currentPrice, entry.priceMin, entry.priceMax);
            }

            // Reset daily volume
            entry.dailySellVolume = 0;
            entry.dailyBuyVolume  = 0;
            OnPriceChanged?.Invoke(entry.resourceID, entry.currentPrice);
        }
    }

    // ==================== Event/Season Modifier ====================

    /// <summary>ปรับ external modifier จาก event (เรียกจาก DailyCycleManager)</summary>
    public void SetEventModifier(string resourceID, float modifier)
    {
        if (_market.TryGetValue(resourceID, out var entry))
            entry.externalModifier = modifier;
    }

    public void ClearEventModifiers()
    {
        foreach (var e in _market.Values)
            e.externalModifier = 1f;
    }

    void HandleWeatherChanged(WeatherType weather)
    {
        ApplyWeatherContext();
        ApplyContextPricing();
        BroadcastAllPrices();
    }

    void HandleEnvironmentChanged(EnvironmentLevel level)
    {
        ApplyEnvironmentContext();
        ApplyContextPricing();
        BroadcastAllPrices();
    }

    // ==================== Queries ====================

    public float GetPrice(string resourceID)
        => _market.TryGetValue(resourceID, out var e) ? e.currentPrice : 0f;

    public MarketEntry GetEntry(string resourceID)
        => _market.TryGetValue(resourceID, out var e) ? e : null;

    public Dictionary<string, MarketEntry> GetAllEntries() => _market;

    public float GetPriceDeltaRatio(string resourceID)
    {
        if (!_market.TryGetValue(resourceID, out var entry) || entry.basePrice <= 0f) return 0f;
        return (entry.currentPrice - entry.basePrice) / entry.basePrice;
    }

    public void RefreshContextModifiers(bool broadcast = true)
    {
        ApplyWeatherContext();
        ApplyEnvironmentContext();
        if (broadcast)
            BroadcastAllPrices();
    }

    // ==================== Internal ====================

    float GetCombinedModifier(MarketEntry entry)
        => entry.externalModifier * entry.weatherModifier * entry.environmentModifier;

    void ApplyWeatherContext()
    {
        WeatherType weather = WeatherManager.Instance?.CurrentWeather ?? WeatherType.Clear;
        foreach (var entry in _market.Values)
        {
            entry.weatherModifier = weather switch
            {
                WeatherType.Rain when entry.resourceID == "RS003" => 1.15f,
                WeatherType.Rain when entry.resourceID == "RS002" => 0.95f,
                WeatherType.Storm when entry.resourceID == "RS003" => 1.30f,
                WeatherType.Storm when entry.resourceID == "RS004" => 1.10f,
                WeatherType.Heatwave when entry.resourceID == "RS003" => 1.20f,
                WeatherType.ColdSnap when entry.resourceID == "RS005" => 1.20f,
                _ => 1f
            };
        }
    }

    void ApplyEnvironmentContext()
    {
        float eco = EnvironmentAffector.Instance?.GetEcoPriceMultiplier() ?? 1f;
        foreach (var entry in _market.Values)
        {
            entry.environmentModifier = entry.resourceID switch
            {
                "RS002" => eco,
                "RS003" => Mathf.Lerp(1f, eco, 0.5f),
                _ => 1f
            };
        }
    }

    void BroadcastAllPrices()
    {
        foreach (var entry in _market.Values)
            OnPriceChanged?.Invoke(entry.resourceID, entry.currentPrice);
    }

    void ApplyContextPricing()
    {
        foreach (var entry in _market.Values)
        {
            float target = Mathf.Clamp(entry.basePrice * GetCombinedModifier(entry), entry.priceMin, entry.priceMax);
            entry.currentPrice = Mathf.Lerp(entry.currentPrice, target, 0.35f);
        }
    }

    void ApplySellPressure(MarketEntry entry)
    {
        int excess = entry.dailySellVolume - sellVolumeThreshold;
        if (excess <= 0) return;
        float drop = entry.basePrice * sellPressureRate * (excess / (float)sellVolumeThreshold);
        drop *= entry.volatilityFactor;
        entry.currentPrice = Mathf.Max(entry.priceMin, entry.currentPrice - drop);
    }

    void ApplyBuyPressure(MarketEntry entry)
    {
        float rise = entry.basePrice * 0.02f * entry.volatilityFactor;
        entry.currentPrice = Mathf.Min(entry.priceMax, entry.currentPrice + rise);
    }

    void RecoverPrice(MarketEntry entry)
    {
        if (Mathf.Approximately(entry.currentPrice, entry.basePrice)) return;
        entry.currentPrice = Mathf.Lerp(entry.currentPrice, entry.basePrice,
            priceRecoveryRate * entry.volatilityFactor);
        if (Mathf.Abs(entry.currentPrice - entry.basePrice) < 0.5f)
            entry.currentPrice = entry.basePrice;
    }
}
