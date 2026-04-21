// WarningUIController.cs
// UI Bridge: ฟัง WarningSystem events แล้ว Instantiate / destroy กล่องเตือนบนหน้าจอ
//
// DESIGN PRINCIPLE: Script นี้รู้จัก UI แต่ไม่มี logic เกม
//                   WarningSystem รู้จัก logic แต่ไม่รู้จัก UI
//                   = Decoupled อย่างสมบูรณ์

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WarningUIController : MonoBehaviour
{
    [Header("Prefab & Container")]
    [Tooltip("Prefab กล่องเตือน (ต้องมี WarningAlertUI component)")]
    public GameObject alertPrefab;
    [Tooltip("Parent RectTransform ที่จะ Instantiate กล่องเตือนเข้าไป")]
    public Transform  alertContainer;

    [Header("Severity → Color")]
    public Color colorLow      = Color.yellow;
    public Color colorMedium   = new Color(1f, 0.5f, 0f); // orange
    public Color colorCritical = Color.red;

    [Header("Auto-dismiss")]
    [Tooltip("0 = ไม่หายเอง")]
    public float autoDismissSeconds = 8f;

    // ---- Runtime ----
    private Dictionary<string, GameObject> _activeAlertObjects = new();

    // ==================== Key สำหรับ Dictionary ====================
    static string MakeKey(WarningType type, string targetID) => $"{type}_{targetID}";

    // ==================== Lifecycle ====================

    void Start()
    {
        // Subscribe ใน Start ไม่ใช่ Awake (WarningSystem ต้อง init ก่อน)
        if (WarningSystem.Instance == null)
        {
            Debug.LogError("[WarningUI] WarningSystem ไม่พร้อม");
            return;
        }
        WarningSystem.Instance.OnAlertAdded   += HandleAlertAdded;
        WarningSystem.Instance.OnAlertCleared += HandleAlertCleared;

        // แสดง alert ที่มีอยู่แล้ว (กรณี UI โหลดทีหลัง)
        foreach (var alert in WarningSystem.Instance.ActiveAlerts)
            HandleAlertAdded(alert);
    }

    void OnDestroy()
    {
        if (WarningSystem.Instance != null)
        {
            WarningSystem.Instance.OnAlertAdded   -= HandleAlertAdded;
            WarningSystem.Instance.OnAlertCleared -= HandleAlertCleared;
        }
    }

    // ==================== Handlers ====================

    void HandleAlertAdded(WarningAlert alert)
    {
        string key = MakeKey(alert.type, alert.targetID);

        // ถ้ามีอยู่แล้ว → อัปเดต text แทน Instantiate ใหม่
        if (_activeAlertObjects.TryGetValue(key, out var existing) && existing != null)
        {
            UpdateAlertUI(existing, alert);
            return;
        }

        if (alertPrefab == null || alertContainer == null)
        {
            Debug.LogWarning("[WarningUI] alertPrefab หรือ alertContainer ยังไม่ได้ตั้งค่า");
            return;
        }

        var go = Instantiate(alertPrefab, alertContainer);
        UpdateAlertUI(go, alert);
        _activeAlertObjects[key] = go;

        // Auto-dismiss
        if (autoDismissSeconds > 0f)
            StartCoroutine(AutoDismiss(key, autoDismissSeconds));
    }

    void HandleAlertCleared(WarningType type, string targetID)
    {
        string key = MakeKey(type, targetID);
        if (_activeAlertObjects.TryGetValue(key, out var go) && go != null)
            Destroy(go);
        _activeAlertObjects.Remove(key);
    }

    // ==================== UI Update ====================

    void UpdateAlertUI(GameObject go, WarningAlert alert)
    {
        // หา component บน prefab (flexible: ไม่บังคับ structure)
        var label = go.GetComponentInChildren<TextMeshProUGUI>();
        if (label != null) label.text = alert.messageTH;

        var img = go.GetComponent<Image>();
        if (img != null)
        {
            img.color = alert.severity >= 0.9f ? colorCritical
                      : alert.severity >= 0.5f ? colorMedium
                      : colorLow;
        }

        // ปรับ scale ตาม severity (subtle effect)
        go.transform.localScale = Vector3.one * (0.9f + alert.severity * 0.15f);
    }

    System.Collections.IEnumerator AutoDismiss(string key, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (_activeAlertObjects.TryGetValue(key, out var go) && go != null)
            Destroy(go);
        _activeAlertObjects.Remove(key);
    }
}
