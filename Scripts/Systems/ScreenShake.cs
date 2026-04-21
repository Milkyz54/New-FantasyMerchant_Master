// ScreenShake.cs
// จัดการ Screen Shake Effects สำหรับ Impacts, Explosions

using UnityEngine;

public class ScreenShake : MonoBehaviour
{
    public static ScreenShake Instance { get; private set; }

    [Header("Camera")]
    public Camera mainCamera;

    [Header("Shake Settings")]
    public float defaultDuration = 0.5f;
    public float defaultMagnitude = 0.1f;

    private Vector3 _originalPosition;
    private float _shakeDuration = 0f;
    private float _shakeMagnitude = 0f;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;

        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    void Start()
    {
        if (mainCamera != null)
            _originalPosition = mainCamera.transform.localPosition;
    }

    void Update()
    {
        if (_shakeDuration > 0f)
        {
            mainCamera.transform.localPosition = _originalPosition + Random.insideUnitSphere * _shakeMagnitude;
            _shakeDuration -= Time.deltaTime;
        }
        else
        {
            _shakeDuration = 0f;
            mainCamera.transform.localPosition = _originalPosition;
        }
    }

    // ==================== API ====================

    public void Shake(float duration = -1f, float magnitude = -1f)
    {
        if (duration < 0f) duration = defaultDuration;
        if (magnitude < 0f) magnitude = defaultMagnitude;

        _shakeDuration = duration;
        _shakeMagnitude = magnitude;
    }

    public void ShakeExplosion()
    {
        Shake(0.8f, 0.3f);
    }

    public void ShakeCrisis()
    {
        Shake(0.3f, 0.05f);
    }
}