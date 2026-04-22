using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public Transform itemContainer;
    public GameObject itemCellPrefab;
    public TextMeshProUGUI goldText;
    public bool showWarehouse = true;

    private readonly List<GameObject> _cells = new();

    void Start()
    {
        if (Inventory.Instance != null)
        {
            Inventory.Instance.OnHeroItemChanged += HandleItemChanged;
            Inventory.Instance.OnWarehouseItemChanged += HandleWarehouseChanged;
            Inventory.Instance.OnGoldChanged += HandleGoldChanged;
            HandleGoldChanged(Inventory.Instance.gold);
        }
        Rebuild();
    }

    void OnDestroy()
    {
        if (Inventory.Instance == null) return;
        Inventory.Instance.OnHeroItemChanged -= HandleItemChanged;
        Inventory.Instance.OnWarehouseItemChanged -= HandleWarehouseChanged;
        Inventory.Instance.OnGoldChanged -= HandleGoldChanged;
    }

    void HandleItemChanged(string _, int __) { if (!showWarehouse) Rebuild(); }
    void HandleWarehouseChanged(string _, int __) { if (showWarehouse) Rebuild(); }
    void HandleGoldChanged(int gold) { if (goldText != null) goldText.text = $"Gold: {gold}"; }

    public void Rebuild()
    {
        foreach (var cell in _cells) if (cell != null) Destroy(cell);
        _cells.Clear();
        if (itemContainer == null || itemCellPrefab == null || Inventory.Instance == null) return;

        var ids = GlobalDataLibrary.Instance?.Items?.Keys;
        if (ids == null) return;
        foreach (var id in ids)
        {
            int qty = showWarehouse ? Inventory.Instance.GetWarehouseCount(id) : Inventory.Instance.GetItemCount(id);
            if (qty <= 0) continue;
            var go = Instantiate(itemCellPrefab, itemContainer);
            _cells.Add(go);
            var label = go.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null) label.text = $"{GlobalDataLibrary.Instance.GetItemName(id)} x{qty}";
        }
    }
}
