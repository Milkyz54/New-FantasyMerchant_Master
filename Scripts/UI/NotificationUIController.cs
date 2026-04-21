using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NotificationUIController : MonoBehaviour
{
    public GameObject notificationPrefab;
    public Transform notificationContainer;
    public Color colorMild = new(0.4f, 0.8f, 0.4f);
    public Color colorStrong = new(0.2f, 0.7f, 0.2f);
    public float autoDismissSeconds = 6f;

    private readonly Dictionary<string, GameObject> _activeObjects = new();

    static string MakeKey(NotificationType type, string targetID) => $"{type}_{targetID}";

    void Start()
    {
        if (notificationPrefab == null || notificationContainer == null)
            Debug.LogWarning("[NotificationUI] notificationPrefab หรือ notificationContainer ยังไม่ได้ตั้งค่า");
        if (NotificationSystem.Instance == null) return;

        NotificationSystem.Instance.OnNotificationAdded += HandleAdded;
        NotificationSystem.Instance.OnNotificationCleared += HandleCleared;

        foreach (var notification in NotificationSystem.Instance.ActiveNotifications)
            HandleAdded(notification);
    }

    void OnDestroy()
    {
        if (NotificationSystem.Instance == null) return;
        NotificationSystem.Instance.OnNotificationAdded -= HandleAdded;
        NotificationSystem.Instance.OnNotificationCleared -= HandleCleared;
    }

    void HandleAdded(PositiveNotification notification)
    {
        string key = MakeKey(notification.type, notification.targetID);
        if (_activeObjects.TryGetValue(key, out var existing) && existing != null)
        {
            UpdateUI(existing, notification);
            return;
        }

        if (notificationPrefab == null || notificationContainer == null) return;

        var go = Instantiate(notificationPrefab, notificationContainer);
        UpdateUI(go, notification);
        _activeObjects[key] = go;

        if (autoDismissSeconds > 0f)
            StartCoroutine(AutoDismiss(key));
    }

    void HandleCleared(NotificationType type, string targetID)
    {
        string key = MakeKey(type, targetID);
        if (_activeObjects.TryGetValue(key, out var go) && go != null)
            Destroy(go);
        _activeObjects.Remove(key);
    }

    void UpdateUI(GameObject go, PositiveNotification notification)
    {
        var label = go.GetComponentInChildren<TextMeshProUGUI>();
        if (label != null) label.text = notification.messageTH;

        var image = go.GetComponent<Image>();
        if (image != null)
            image.color = notification.severity >= 0.85f ? colorStrong : colorMild;
    }

    System.Collections.IEnumerator AutoDismiss(string key)
    {
        yield return new WaitForSeconds(autoDismissSeconds);
        if (_activeObjects.TryGetValue(key, out var go) && go != null)
            Destroy(go);
        _activeObjects.Remove(key);
    }
}
