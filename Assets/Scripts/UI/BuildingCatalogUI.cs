using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuildingCatalogUI : MonoBehaviour
{
    public Transform listContainer;
    public GameObject buildingSlotCellPrefab;
    public BuildingPlacementUI placementUI;

    private readonly List<GameObject> _cells = new();

    void Start() => Rebuild();

    public void Rebuild()
    {
        foreach (var c in _cells) if (c != null) Destroy(c);
        _cells.Clear();

        var map = GlobalDataLibrary.Instance?.Buildings;
        if (map == null || listContainer == null || buildingSlotCellPrefab == null) return;

        foreach (var kv in map)
        {
            var meta = kv.Value;
            var go = Instantiate(buildingSlotCellPrefab, listContainer);
            _cells.Add(go);

            var label = go.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
                label.text = $"{meta.nameTH}\nCost: {meta.repairGoldCost} Dur: {meta.maxDurability}";

            var btn = go.GetComponentInChildren<Button>();
            if (btn != null)
            {
                string buildingID = meta.buildingID;
                btn.onClick.AddListener(() => placementUI?.BeginPlacement(buildingID));
            }
        }
    }
}
