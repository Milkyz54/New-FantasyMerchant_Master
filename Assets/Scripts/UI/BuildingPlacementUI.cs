using UnityEngine;

public class BuildingPlacementUI : MonoBehaviour
{
    public Transform cityGridRoot;
    public GameObject defaultBuildingVisualPrefab;
    public GameObject defaultHealthBarPrefab;

    private string _pendingBuildingID;

    public void BeginPlacement(string buildingID)
    {
        _pendingBuildingID = buildingID;
    }

    public bool ConfirmPlacement(Vector3 worldPosition)
    {
        if (string.IsNullOrWhiteSpace(_pendingBuildingID)) return false;
        var meta = GlobalDataLibrary.Instance?.GetBuilding(_pendingBuildingID);
        if (meta == null) return false;

        var instance = DailyCycleManager.Instance?.GetOrCreateBuilding(_pendingBuildingID);
        if (instance == null) return false;
        DailyCycleManager.Instance?.RegisterBuilding(instance);

        var parent = cityGridRoot != null ? cityGridRoot : transform;
        var visual = defaultBuildingVisualPrefab != null
            ? Instantiate(defaultBuildingVisualPrefab, worldPosition, Quaternion.identity, parent)
            : new GameObject($"Building_{_pendingBuildingID}");
        visual.transform.position = worldPosition;

        if (defaultHealthBarPrefab != null)
        {
            var barObj = Instantiate(defaultHealthBarPrefab, visual.transform);
            var bar = barObj.GetComponent<BuildingHealthBar>();
            if (bar != null)
                bar.SetTrackedBuilding(instance);
        }

        _pendingBuildingID = null;
        return true;
    }
}
