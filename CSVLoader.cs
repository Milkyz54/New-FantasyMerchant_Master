// CSVLoader.cs  (v2 — Singleton + เพิ่ม Boss / HeroTypes / Assets loaders)
// โหลด CSV ที่ fix แล้วทุกไฟล์เข้า Runtime Data
// วางไฟล์ CSV ทั้งหมดใน Assets/Resources/Data/

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// ===== DATA CLASSES =====

[System.Serializable]
public class MonsterData
{
    public string monsterID, monsterType, levelRange, dropItem, iconPath, notes;
    public int    hp, atk;
    public string dropGoldRange;
    public float  dropRate;
}

[System.Serializable]
public class DungeonFloorData
{
    public string dungeonID, difficulty;
    public int    enemyHP, rewardGold, staminaCost;
    public float  rareDropRate;
}

[System.Serializable]
public class StaminaActivityData
{
    public string activityID, activity, reward, risk, notes;
    public int    staminaCost;
    public int    carbonCost; // เพิ่ม: ส่งให้ EnvironmentAffector
}

[System.Serializable]
public class PriceVolatilityData
{
    public string resourceID, resource, volatility, priceRange, trigger, notes;
    public float  basePrice;

    // "All" | "Spring" | "Summer" | "Autumn" | "Winter"
    // ถ้าเว้นว่างหรือไม่มี column → ขายได้ทุกฤดู
    public string seasonAvailable;
}

[System.Serializable]
public class EventSeasonData
{
    public string id, nameTH, type, priceEffect, marketStrategy;
    public int    carbonImpact, durationDays, sentimentScore;
}

[System.Serializable]
public class HeroFatigueData
{
    public string fatigueID, effect, trigger, recoveryMethod;
    public float  staminaRegen, combatEfficiency, costGold;
    public float  time_hours;
}

[System.Serializable]
public class BossData
{
    public string bossID, bossName, difficulty, dropItem, special, notes, iconPath;
    public int    level, hp, atk, rewardGold;
    public float  dropRate;
}

[System.Serializable]
public class HeroTypeData
{
    public string heroID, heroType, role, grade, skill, scaling, notes, iconPath;
    public int    baseHP, baseATK, costGold;
}

[System.Serializable]
public class AssetMaintenanceData
{
    public string buildingID, buildingName, repairItemID, iconPath;
    public int    durabilityMax, repairCostGold, repairTimeMinutes;
    public float  decayRatePerCycle;
    public int    repairThresholdPct;
    public string effectIfNotRepaired;
}

// ===== MAIN LOADER (Singleton) =====

public class CSVLoader : MonoBehaviour
{
    public static CSVLoader Instance { get; private set; }

    // Runtime collections
    public List<MonsterData>         Monsters       { get; private set; }
    public List<DungeonFloorData>    DungeonFloors  { get; private set; }
    public List<StaminaActivityData> Activities     { get; private set; }
    public List<PriceVolatilityData> Prices         { get; private set; }
    public List<EventSeasonData>     Events         { get; private set; }
    public List<HeroFatigueData>     FatigueLevels  { get; private set; }
    public List<BossData>            Bosses         { get; private set; }
    public List<HeroTypeData>        HeroTypes      { get; private set; }
    public List<AssetMaintenanceData> Assets        { get; private set; }

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadAll();
    }

    void LoadAll()
    {
        Monsters      = LoadMonsters();
        DungeonFloors = LoadDungeons();
        Activities    = LoadStamina();
        Prices        = LoadPrices();
        Events        = LoadEvents();
        FatigueLevels = LoadFatigue();
        Bosses        = LoadBosses();
        HeroTypes     = LoadHeroTypes();
        Assets        = LoadAssets();

        Debug.Log($"[CSVLoader] โหลดครบ: " +
                  $"Monster={Monsters.Count} Dungeon={DungeonFloors.Count} " +
                  $"Activity={Activities.Count} Price={Prices.Count} " +
                  $"Event={Events.Count} Fatigue={FatigueLevels.Count} " +
                  $"Boss={Bosses.Count} Hero={HeroTypes.Count} Asset={Assets.Count}");
    }

    // ===== HELPERS =====

    static string[] GetLines(string resourcePath)
    {
        var asset = Resources.Load<TextAsset>(resourcePath);
        if (asset == null)
        {
            Debug.LogError($"[CSVLoader] ไม่พบ {resourcePath} ใน Resources/");
            return System.Array.Empty<string>();
        }
        // รองรับทั้ง \r\n และ \n
        return asset.text.Replace("\r\n", "\n").Split('\n');
    }

    static string[] SplitRow(string line)
    {
        // [B10 FIX] เดิม: ใช้ start index ร่วมกับการ skip '"' ด้วย continue
        // → เมื่อเจอ " จะข้ามตัวอักษรนั้น แต่ start ยังชี้ก่อนหน้า " → Substring ยาวเกิน
        // แก้: สะสม characters ลง buffer แทนการใช้ Substring
        var result  = new List<string>();
        var current = new System.Text.StringBuilder();
        bool inQ    = false;
        foreach (char ch in line)
        {
            if (ch == '"') { inQ = !inQ; continue; } // ข้าม quote char แต่ไม่เพิ่มลง buffer
            if (ch == ',' && !inQ)
            {
                result.Add(current.ToString().Trim());
                current.Clear();
            }
            else
            {
                current.Append(ch);
            }
        }
        result.Add(current.ToString().Trim());
        return result.ToArray();
    }

    static float ParseFloat(string s)
    {
        s = s.Trim().Replace("%","").Replace(",","");
        return float.TryParse(s, out float v) ? v : 0f;
    }

    static int ParseInt(string s)
    {
        s = s.Trim().Replace(",","");
        return int.TryParse(s, out int v) ? v : 0;
    }

    // ===== LOADERS =====

    static List<MonsterData> LoadMonsters()
    {
        var list  = new List<MonsterData>();
        var lines = GetLines("Data/Fixed_Monster_Types");
        for (int i = 1; i < lines.Length; i++)
        {
            var c = SplitRow(lines[i]);
            if (c.Length < 9 || string.IsNullOrWhiteSpace(c[0])) continue;
            list.Add(new MonsterData
            {
                monsterID    = c[0], monsterType  = c[1], levelRange = c[2],
                hp           = ParseInt(c[3]),   atk       = ParseInt(c[4]),
                dropGoldRange = c[5].Trim(),
                dropItem     = c[6].Trim(),
                dropRate     = ParseFloat(c[7]),
                notes        = c[8].Trim(),
                iconPath     = c.Length > 9 ? c[9].Trim() : ""
            });
        }
        return list;
    }

    static List<DungeonFloorData> LoadDungeons()
    {
        var list  = new List<DungeonFloorData>();
        var lines = GetLines("Data/Fixed_Dungeon_Table");
        for (int i = 1; i < lines.Length; i++)
        {
            var c = SplitRow(lines[i]);
            if (c.Length < 7 || string.IsNullOrWhiteSpace(c[0])) continue;
            list.Add(new DungeonFloorData
            {
                dungeonID    = c[0], difficulty   = c[2].Trim(),
                enemyHP      = ParseInt(c[3]),  rewardGold   = ParseInt(c[4]),
                rareDropRate = ParseFloat(c[5]), staminaCost  = ParseInt(c[6])
            });
        }
        return list;
    }

    static List<StaminaActivityData> LoadStamina()
    {
        var list  = new List<StaminaActivityData>();
        var lines = GetLines("Data/Fixed_Stamina_Cost");
        for (int i = 1; i < lines.Length; i++)
        {
            var c = SplitRow(lines[i]);
            if (c.Length < 6 || string.IsNullOrWhiteSpace(c[0])) continue;
            list.Add(new StaminaActivityData
            {
                activityID  = c[0], activity    = c[1].Trim(),
                staminaCost = (int)ParseFloat(c[2]),
                reward      = c[3].Trim(), risk = c[4].Trim(), notes = c[5].Trim(),
                // carbon: estimate จาก stamina cost ถ้าไม่มีใน CSV
                carbonCost  = c.Length > 6 ? ParseInt(c[6]) : (int)(ParseFloat(c[2]) * 0.1f)
            });
        }
        return list;
    }

    static List<PriceVolatilityData> LoadPrices()
    {
        var list  = new List<PriceVolatilityData>();
        var lines = GetLines("Data/Fixed_Price_Volatility");
        for (int i = 1; i < lines.Length; i++)
        {
            var c = SplitRow(lines[i]);
            if (c.Length < 7 || string.IsNullOrWhiteSpace(c[0])) continue;
            // skip comment rows
            if (!c[0].StartsWith("RS") || c[0].Length > 5) continue;
            list.Add(new PriceVolatilityData
            {
                resourceID      = c[0], resource        = c[1].Trim(),
                basePrice       = ParseFloat(c[2]),     volatility      = c[3].Trim(),
                priceRange      = c[4].Trim(),          trigger         = c[5].Trim(),
                notes           = c[6].Trim(),
                seasonAvailable = c.Length > 7 ? c[7].Trim() : "All" // fallback = ขายได้ทุกฤดู
            });
        }
        return list;
    }

    static List<EventSeasonData> LoadEvents()
    {
        var list  = new List<EventSeasonData>();
        var lines = GetLines("Data/Fixed_Events_Season");
        for (int i = 1; i < lines.Length; i++)
        {
            var c = SplitRow(lines[i]);
            if (c.Length < 8 || string.IsNullOrWhiteSpace(c[0])) continue;
            list.Add(new EventSeasonData
            {
                id             = c[0], nameTH         = c[1].Trim(),
                type           = c[2].Trim(),
                carbonImpact   = ParseInt(c[3]),
                durationDays   = ParseInt(c[4]),
                sentimentScore = ParseInt(c[5]),
                priceEffect    = c[6].Trim(), marketStrategy = c[7].Trim()
            });
        }
        return list;
    }

    static List<HeroFatigueData> LoadFatigue()
    {
        var list  = new List<HeroFatigueData>();
        var lines = GetLines("Data/Fixed_Hero_Fatigue");
        for (int i = 1; i < lines.Length; i++)
        {
            var c = SplitRow(lines[i]);
            if (c.Length < 9 || string.IsNullOrWhiteSpace(c[0])) continue;
            list.Add(new HeroFatigueData
            {
                fatigueID        = c[0],
                staminaRegen     = ParseFloat(c[2]),
                combatEfficiency = ParseFloat(c[3]),
                effect           = c[4].Trim(), trigger        = c[5].Trim(),
                recoveryMethod   = c[6].Trim(),
                costGold         = ParseFloat(c[7]),
                time_hours       = ParseFloat(c[8])
            });
        }
        return list;
    }

    static List<BossData> LoadBosses()
    {
        var list  = new List<BossData>();
        var lines = GetLines("Data/Fixed_Boss_Types");
        for (int i = 1; i < lines.Length; i++)
        {
            var c = SplitRow(lines[i]);
            if (c.Length < 10 || string.IsNullOrWhiteSpace(c[0]) || !c[0].StartsWith("BS")) continue;
            list.Add(new BossData
            {
                bossID     = c[0], bossName   = c[1].Trim(),
                difficulty = c[2].Trim(),
                hp         = ParseInt(c[3]), atk = ParseInt(c[4]),
                rewardGold = ParseInt(c[5]),
                dropItem   = c[6].Trim(),
                dropRate   = ParseFloat(c[7]),
                special    = c[8].Trim(), notes = c[9].Trim(),
                iconPath   = c.Length > 10 ? c[10].Trim() : ""
            });
        }
        return list;
    }

    static List<HeroTypeData> LoadHeroTypes()
    {
        var list  = new List<HeroTypeData>();
        var lines = GetLines("Data/Fixed_Hero_Types");
        for (int i = 1; i < lines.Length; i++)
        {
            var c = SplitRow(lines[i]);
            if (c.Length < 11 || string.IsNullOrWhiteSpace(c[0]) || !c[0].StartsWith("HR")) continue;
            list.Add(new HeroTypeData
            {
                heroID   = c[0], heroType = c[1].Trim(),
                role     = c[2].Trim(), grade = c[3].Trim(),
                baseHP   = ParseInt(c[4]),   baseATK  = ParseInt(c[5]),
                skill    = c[6].Trim(), scaling = c[7].Trim(),
                costGold = ParseInt(c[8]),
                notes    = c[9].Trim(),
                iconPath = c.Length > 10 ? c[10].Trim() : ""
            });
        }
        return list;
    }

    static List<AssetMaintenanceData> LoadAssets()
    {
        var list  = new List<AssetMaintenanceData>();
        var lines = GetLines("Data/Fixed_Assets_Maintenance");
        for (int i = 1; i < lines.Length; i++)
        {
            var c = SplitRow(lines[i]);
            if (c.Length < 10 || string.IsNullOrWhiteSpace(c[0]) || !c[0].StartsWith("BLD")) continue;
            // parse decay rate: "-1 / 2 นาที" → 1f
            float decay = 1f;
            if (c[3].Contains("-")) decay = ParseFloat(c[3].Split('/')[0].Replace("-","").Trim());
            int threshold = ParseInt(c[4].Replace("<","").Trim());

            list.Add(new AssetMaintenanceData
            {
                buildingID           = c[0], buildingName  = c[1].Trim(),
                durabilityMax        = ParseInt(c[2]),
                decayRatePerCycle    = decay,
                repairThresholdPct   = threshold,
                repairCostGold       = ParseInt(c[5]),
                repairTimeMinutes    = ParseInt(c[6].Replace(" นาที","")),
                effectIfNotRepaired  = c[7].Trim(),
                repairItemID         = c[8].Trim(),
                iconPath             = c.Length > 9 ? c[9].Trim() : ""
            });
        }
        return list;
    }

    // ===== QUERY HELPERS =====

    public MonsterData GetMonster(string id)
        => Monsters?.FirstOrDefault(m => m.monsterID == id);

    public DungeonFloorData GetDungeonFloor(string id)
        => DungeonFloors?.FirstOrDefault(d => d.dungeonID == id);

    public PriceVolatilityData GetPrice(string resourceID)
        => Prices?.FirstOrDefault(p => p.resourceID == resourceID);

    public BossData GetBoss(string id)
        => Bosses?.FirstOrDefault(b => b.bossID == id);

    public HeroTypeData GetHeroType(string id)
        => HeroTypes?.FirstOrDefault(h => h.heroID == id);

    public StaminaActivityData GetActivity(string id)
        => Activities?.FirstOrDefault(a => a.activityID == id);

    public MonsterData RollMonsterDrop(string monsterID)
    {
        var m = GetMonster(monsterID);
        return (m != null && Random.value <= m.dropRate) ? m : null;
    }
}
