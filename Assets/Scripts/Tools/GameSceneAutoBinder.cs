using UnityEngine;

public class GameSceneAutoBinder : MonoBehaviour
{
    [SerializeField] bool runOnceOnStart = true;
    bool _ran;

    void Start()
    {
        if (!runOnceOnStart || _ran) return;
        BindAll();
        _ran = true;
    }

    [ContextMenu("Bind All Scene References")]
    public void BindAll()
    {
        BindHUD();
        BindLogin();
        BindCatalog();
        Debug.Log("[AutoBinder] Scene references bound.");
    }

    void BindHUD()
    {
        var hud = FindAnyObjectByType<HUDController>();
        if (hud == null) return;
        if (hud.loginUI == null) hud.loginUI = FindAnyObjectByType<LoginUI>();
    }

    void BindLogin()
    {
        var login = FindAnyObjectByType<LoginUI>();
        if (login == null) return;
        if (login.rootPanel == null) login.rootPanel = login.gameObject;
    }

    void BindCatalog()
    {
        var catalog = FindAnyObjectByType<BuildingCatalogUI>();
        if (catalog == null) return;
        if (catalog.placementUI == null) catalog.placementUI = FindAnyObjectByType<BuildingPlacementUI>();
    }
}
