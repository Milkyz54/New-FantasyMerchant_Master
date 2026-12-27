using System.Collections.Generic;
using TMPro;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Farm
{
    /// <summary>§D-2 — decoration picker overlay (Tab toggle in FarmZone).</summary>
    [DisallowMultipleComponent]
    public sealed class FarmDecorationPanel : MonoBehaviour
    {
        public static FarmDecorationPanel Instance { get; private set; }

        private GameObject panelRoot;
        private RectTransform listContent;
        private TextMeshProUGUI titleLabel;
        private RobinTabPanelCategoryBuildBridge.CategoryStripHost categoryStrip;
        private RobinTabPanelCategoryRules.Category activeCategory = RobinTabPanelCategoryRules.Category.FarmOutdoor;
        private string selectedItemId = string.Empty;

        public bool IsOpen => panelRoot != null && panelRoot.activeSelf;

        public static FarmDecorationPanel EnsureInstance()
        {
            if (Instance != null)
            {
                return Instance;
            }

            return FarmDecorationPanelBuildBridge.CreatePanelHost();
        }

        public void Configure(GameObject root, RectTransform content, TextMeshProUGUI title)
        {
            panelRoot = root;
            listContent = content;
            titleLabel = title;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            if (Application.isPlaying)
            {
                DontDestroyOnLoad(gameObject);
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void Toggle()
        {
            if (!FarmDecorationPanelZoneRules.CanUseDecorationPanelRuntime())
            {
                Close();
                return;
            }

            if (IsOpen)
            {
                Close();
            }
            else
            {
                activeCategory = RobinTabPanelCategoryRules.ResolveDefaultCategory();
                Open();
            }
        }

        public void OpenWithCategory(RobinTabPanelCategoryRules.Category category)
        {
            activeCategory = category;
            Open();
        }

        public void Open()
        {
            if (!FarmDecorationPanelZoneRules.CanUseDecorationPanelRuntime())
            {
                return;
            }

            EnsureInstance();
            if (FarmDecorationPanelHouseInteriorScopeRules.IsInsideHouseInterior())
                FantasyMerchant.House.HouseDecorationSystem.Instance?.EnterDecorationMode();
            RobinTabPanelInventoryListenBridge.EnsureRegistered();
            EnsureCategoryStrip();
            if (panelRoot != null)
            {
                panelRoot.SetActive(true);
            }

            Canvas canvas = GetComponent<Canvas>();
            RobinTabPanelLayerBridge.ApplyForCurrentContext(canvas);

            RefreshList();
        }

        private void EnsureCategoryStrip()
        {
            if (panelRoot == null)
            {
                return;
            }

            categoryStrip = RobinTabPanelCategoryBuildBridge.EnsureCategoryStrip(
                panelRoot.transform,
                SetActiveCategory);
        }

        public void SetActiveCategory(RobinTabPanelCategoryRules.Category category)
        {
            activeCategory = category;
            RobinTabPanelCategoryBuildBridge.ApplyActiveStyle(categoryStrip, activeCategory);
            RefreshList();
        }

        public void Close()
        {
            if (panelRoot != null)
            {
                panelRoot.SetActive(false);
            }

            selectedItemId = string.Empty;
            ItemDetailPanelOpenBridge.Close();                                     // the card of a thing on this list goes with the list
            FurnitureDetailPanelOpenBridge.Close();
            Canvas canvas = GetComponent<Canvas>();
            RobinTabPanelLayerBridge.ApplyForCurrentContext(canvas);
        }

        public void RefreshList()
        {
            if (listContent == null)
            {
                return;
            }

            for (int i = listContent.childCount - 1; i >= 0; i--)
            {
                Transform child = listContent.GetChild(i);
                if (child != null)
                {
                    Destroy(child.gameObject);
                }
            }

            List<FarmDecorationPanelCandidateRules.DecorationCandidate> allCandidates =
                FarmDecorationPanelCandidateRules.CollectHeroBagDecorationCandidates();
            var candidates = new List<FarmDecorationPanelCandidateRules.DecorationCandidate>(allCandidates.Count);
            for (int i = 0; i < allCandidates.Count; i++)
            {
                FarmDecorationPanelCandidateRules.DecorationCandidate c = allCandidates[i];
                if (RobinTabPanelCategoryRules.MatchesCandidate(c, activeCategory))
                {
                    candidates.Add(c);
                }
            }

            RobinTabPanelCategoryBuildBridge.ApplyActiveStyle(categoryStrip, activeCategory);

            if (panelRoot != null)
            {
                RobinTabPanelHintBuildBridge.EnsureAndUpdateHint(panelRoot.transform, activeCategory);
            }

            if (titleLabel != null)
            {
                string categoryName = RobinTabPanelCategoryRules.GetDisplayName(activeCategory);
                titleLabel.text = candidates.Count > 0
                    ? $"Robin Decorations — {categoryName}"
                    : $"Robin Decorations — {categoryName} (empty)";
            }

            for (int i = 0; i < candidates.Count; i++)
            {
                FarmDecorationPanelCandidateRules.DecorationCandidate c = candidates[i];
                string capturedId = c.ItemId;
                RobinTabInventoryCatalogRules.EntryKind capturedKind = c.Kind;
                FarmDecorationPanelRowLayoutBridge.CreateRow(listContent, c, () => SelectItem(capturedId, capturedKind));
            }
        }

        public void SelectItem(string itemId, RobinTabInventoryCatalogRules.EntryKind kind = RobinTabInventoryCatalogRules.EntryKind.FarmOutdoor)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            if (kind == RobinTabInventoryCatalogRules.EntryKind.HouseFurniture)
            {
                selectedItemId = string.Empty;
                FarmDecorationSystem system = FarmDecorationSystem.Instance;
                system?.ClearPendingPlacement();
                if (RobinTabHousePlacementBridge.TryBeginPlacementFromTab(itemId))
                {
                    Close();
                }

                return;
            }

            SelectItem(itemId);
        }

        public void SelectItem(string itemId)
        {
            if (string.IsNullOrWhiteSpace(itemId))
            {
                return;
            }

            selectedItemId = itemId.Trim();
            if (FarmDecorationPanelHouseInteriorScopeRules.IsInsideHouseInterior())
            {
                ErrorToastBridge.Show("Exit your house to place outdoor farm decorations.");
                selectedItemId = string.Empty;
                FarmDecorationSystem.Instance?.ClearPendingPlacement();
                return;
            }

            FarmDecorationSystem system = FarmDecorationSystem.Instance;
            system?.SetPendingPlacementItem(selectedItemId);
            FarmDecorationRotationHintToastBridge.ShowOutdoorRotationHint();
            Close();
        }

        public bool TryPlacePendingAtMouse(Camera camera)
        {
            FarmDecorationSystem system = FarmDecorationSystem.Instance;
            if (system == null || !system.HasPendingPlacementItem)
            {
                return false;
            }

            if (!FarmDecorationPanelPlacementInputRules.TryResolveMouseWorldPosition(camera, out Vector2 world))
            {
                return false;
            }

            Vector2Int cell = FarmDecorationGridRules.WorldToCell(world);
            if (City.BuildingRoom.InTheWay(UnityEngine.SceneManagement.SceneManager.GetActiveScene(), new Rect(FarmDecorationGridRules.CellToWorldCenter(cell) - Vector2.one * .5f, Vector2.one), out string why))
            {
                FantasyMerchant.UI.ErrorToastBridge.Show(why);
                return false;
            }

            if (!system.TryPlacePendingAt(world))
            {
                return false;
            }

            selectedItemId = system.PendingPlacementItemId;
            if (IsOpen)
            {
                RefreshList();
            }

            return true;
        }
    }
}
