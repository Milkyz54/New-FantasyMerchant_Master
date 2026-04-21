// ComboPopup.cs
// จัดการ Popups สำหรับ Buffs, Combos, Events

using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ComboPopup : MonoBehaviour
{
    public static ComboPopup Instance { get; private set; }

    [Header("Popup Prefab")]
    public GameObject popupPrefab; // TextMeshPro or UI Text
    public Transform popupParent; // Canvas or world space

    [Header("Settings")]
    public float popupDuration = 2f;
    public float popupSpeed = 100f;
    public Color positiveColor = Color.green;
    public Color negativeColor = Color.red;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    // ==================== API ====================

    public void ShowPopup(string message, Vector3 position, bool isPositive = true)
    {
        if (popupPrefab == null) return;

        var popup = Instantiate(popupPrefab, position, Quaternion.identity, popupParent);
        var text = popup.GetComponentInChildren<Text>();
        if (text != null)
        {
            text.text = message;
            text.color = isPositive ? positiveColor : negativeColor;
        }

        StartCoroutine(AnimatePopup(popup));
    }

    public void ShowOverclockBonus(float multiplier)
    {
        ShowPopup($"Overclock! x{multiplier:F1} Income", Camera.main.transform.position + Vector3.up * 2f, true);
    }

    public void ShowTipSuccess(string resource, float multiplier)
    {
        ShowPopup($"Tip Success! {resource} x{multiplier:F1}", Camera.main.transform.position + Vector3.up * 2f, true);
    }

    public void ShowBuildingExplosion()
    {
        ShowPopup("💥 Building Exploded!", Camera.main.transform.position + Vector3.up * 2f, false);
    }

    // ==================== Internal ====================

    IEnumerator AnimatePopup(GameObject popup)
    {
        float timer = 0f;
        Vector3 startPos = popup.transform.position;

        while (timer < popupDuration)
        {
            timer += Time.deltaTime;
            popup.transform.position = startPos + Vector3.up * (timer * popupSpeed);
            var alpha = 1f - (timer / popupDuration);
            SetAlpha(popup, alpha);
            yield return null;
        }

        Destroy(popup);
    }

    void SetAlpha(GameObject obj, float alpha)
    {
        var texts = obj.GetComponentsInChildren<Text>();
        foreach (var t in texts)
        {
            var c = t.color;
            c.a = alpha;
            t.color = c;
        }
    }
}