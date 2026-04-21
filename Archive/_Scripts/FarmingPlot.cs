using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// แปลงปลูก — สะสมหน่วยการเติบโตตามสภาพอากาศ/ฤดู (แก้บั๊กความคืบหน้าย้อนเมื่อ multiplier เปลี่ยนกลางรอบ)
/// ดูแผนที่ไฟล์: Doc/Dev/CSharp_File_Map.txt
/// </summary>
public class FarmingPlot : MonoBehaviour
{
    public enum PlotState
    {
        Empty,
        Growing,
        ReadyToHarvest
    }

    [Header("Plant Setup")]
    [SerializeField] private PlantData currentPlantData;
    [SerializeField] private SeasonWeatherSystem weather;

    [Header("Runtime State")]
    [SerializeField] private PlotState currentState = PlotState.Empty;
    [SerializeField] private float plantingStartTime;

    [Header("Events")]
    [SerializeField] private UnityEvent onPlantingStarted;
    [SerializeField] private UnityEvent onPlantGrown;
    [SerializeField] private UnityEvent onHarvested;

    /// <summary>หน่วยงานที่ต้องทำให้ครบ = GrowTimeMinutes * 60 (คงที่ตลอดรอบปลูก)</summary>
    private float growthWorkRequired;

    /// <summary>สะสมได้ dt * multiplier ทุกเฟรม — ไม่ขึ้นกับ multiplier ย้อนหลัง</summary>
    private float growthWorkDone;

    public PlantData CurrentPlantData => currentPlantData;
    public PlotState CurrentState => currentState;
    public bool IsGrowing => currentState == PlotState.Growing;
    public bool IsReadyToHarvest => currentState == PlotState.ReadyToHarvest;

    public float ElapsedGrowTimeSeconds
    {
        get
        {
            if (!IsGrowing)
            {
                return 0f;
            }

            return Time.time - plantingStartTime;
        }
    }

    /// <summary>ประมาณเวลาจริงที่เหลือถ้าสภาพอากาศเป็นแบบปัจจุบันตลอดทาง</summary>
    public float EstimatedSecondsRemaining
    {
        get
        {
            if (!IsGrowing || currentPlantData == null || growthWorkRequired <= 0f)
            {
                return 0f;
            }

            var remaining = Mathf.Max(0f, growthWorkRequired - growthWorkDone);
            var mult = CurrentGrowthMultiplier();
            return remaining / Mathf.Max(0.05f, mult);
        }
    }

    /// <summary>ชื่อเดิม — ตอนนี้คืนค่าเดียวกับ EstimatedSecondsRemaining เพื่อไม่ให้ UI เก่าพัง</summary>
    public float GrowDurationSeconds => EstimatedSecondsRemaining;

    private void Awake()
    {
        if (weather == null)
        {
            weather = FindFirstObjectByType<SeasonWeatherSystem>();
        }
    }

    public float GrowthProgress
    {
        get
        {
            if (currentPlantData == null)
            {
                return 0f;
            }

            if (IsReadyToHarvest)
            {
                return 1f;
            }

            if (!IsGrowing || growthWorkRequired <= 0f)
            {
                return 0f;
            }

            return Mathf.Clamp01(growthWorkDone / growthWorkRequired);
        }
    }

    public bool StartPlanting(PlantData plantData)
    {
        if (plantData == null)
        {
            Debug.LogWarning($"{name}: Cannot start planting because PlantData is missing.", this);
            return false;
        }

        if (currentState == PlotState.Growing)
        {
            Debug.LogWarning($"{name}: This plot is already growing a plant.", this);
            return false;
        }

        currentPlantData = plantData;
        plantingStartTime = Time.time;
        currentState = PlotState.Growing;

        growthWorkRequired = Mathf.Max(0f, plantData.GrowTimeMinutes * 60f);
        growthWorkDone = 0f;

        onPlantingStarted?.Invoke();

        if (growthWorkRequired <= 0.001f)
        {
            CompleteGrowth();
        }

        return true;
    }

    public bool StartPlanting()
    {
        return StartPlanting(currentPlantData);
    }

    public bool Harvest()
    {
        if (!IsReadyToHarvest)
        {
            Debug.LogWarning($"{name}: Harvest was called before the plant was ready.", this);
            return false;
        }

        currentPlantData = null;
        plantingStartTime = 0f;
        currentState = PlotState.Empty;
        growthWorkRequired = 0f;
        growthWorkDone = 0f;
        onHarvested?.Invoke();
        return true;
    }

    private void Update()
    {
        if (!IsGrowing || currentPlantData == null)
        {
            return;
        }

        var mult = CurrentGrowthMultiplier();
        growthWorkDone += Time.deltaTime * mult;

        if (growthWorkDone >= growthWorkRequired)
        {
            CompleteGrowth();
        }
    }

    private float CurrentGrowthMultiplier()
    {
        if (weather == null)
        {
            weather = FindFirstObjectByType<SeasonWeatherSystem>();
        }

        if (weather == null)
        {
            return 1f;
        }

        return weather.GetPlantGrowthMultiplier(currentPlantData);
    }

    private void CompleteGrowth()
    {
        currentState = PlotState.ReadyToHarvest;
        onPlantGrown?.Invoke();
        if (currentPlantData != null)
        {
            Debug.Log($"{name}: {currentPlantData.PlantName} is ready to harvest.", this);
        }
    }

    private void OnValidate()
    {
        if (currentPlantData == null && currentState != PlotState.Empty)
        {
            currentState = PlotState.Empty;
            plantingStartTime = 0f;
            growthWorkRequired = 0f;
            growthWorkDone = 0f;
        }
    }
}
