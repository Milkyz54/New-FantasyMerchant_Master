using FantasyMerchant.City;
using FantasyMerchant.Combat.BossRaid;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyMerchant.UI
{
    /// <summary>
    /// World-space durability bar above a <see cref="CityBuilding"/>, driven by raid siege damage in <see cref="CityBuildingSystem"/>.
    /// </summary>
    public sealed class CityBuildingSiegeBar : MonoBehaviour
    {
        [SerializeField] private Vector3 worldOffset = new Vector3(0f, 1.15f, 0f);
        [SerializeField] private Vector2 barSize = new Vector2(100f, 10f);
        [SerializeField] private Color fillColor = new Color(0.2f, 0.75f, 0.95f, 1f);
        [SerializeField] private Color backgroundColor = new Color(0.1f, 0.1f, 0.1f, 0.75f);
        [SerializeField, Min(0.001f)] private float worldScale = 0.012f;
        [SerializeField] private int sortingOrder = 150;

        private CityBuilding cityBuilding;
        private CityBuildingSystem citySystem;
        private Canvas worldCanvas;
        private Image fillImage;
        private Text label;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AttachToCityBuildings()
        {
            CityBuilding[] buildings = FindObjectsByType<CityBuilding>(
                FindObjectsInactive.Exclude,
                FindObjectsSortMode.None);
            for (int i = 0; i < buildings.Length; i++)
            {
                CityBuilding cb = buildings[i];
                if (cb == null || cb.gameObject.GetComponent<CityBuildingSiegeBar>() != null)
                {
                    continue;
                }

                cb.gameObject.AddComponent<CityBuildingSiegeBar>();
            }
        }

        private void Awake()
        {
            cityBuilding = GetComponent<CityBuilding>();
            citySystem = FindFirstObjectByType<CityBuildingSystem>();
            BuildVisuals();
        }

        private void LateUpdate()
        {
            if (citySystem == null)
            {
                citySystem = CityRaidSystemsAuthority.ResolveCityBuildingSystem()
                    ?? FindFirstObjectByType<CityBuildingSystem>();
            }

            if (cityBuilding == null || citySystem == null || fillImage == null)
            {
                return;
            }

            string id = cityBuilding.BuildingId;
            int cur = citySystem.GetRaidDurability(id, out int max);
            float ratio = max > 0 ? Mathf.Clamp01((float)cur / max) : 1f;
            fillImage.fillAmount = ratio;
            if (worldCanvas != null)
            {
                worldCanvas.transform.position = transform.position + worldOffset;
            }

            if (label != null)
            {
                string shortId = string.IsNullOrWhiteSpace(id) ? "Building" : id;
                label.text = $"City {shortId}: {cur}/{max}";
            }
        }

        private void BuildVisuals()
        {
            GameObject canvasGo = new GameObject("SiegeDurabilityCanvas", typeof(RectTransform));
            canvasGo.transform.SetParent(transform, false);
            worldCanvas = canvasGo.AddComponent<Canvas>();
            canvasGo.AddComponent<CanvasScaler>();
            canvasGo.AddComponent<GraphicRaycaster>();
            worldCanvas.renderMode = RenderMode.WorldSpace;
            worldCanvas.overrideSorting = true;
            worldCanvas.sortingOrder = sortingOrder;
            worldCanvas.transform.localScale = Vector3.one * worldScale;
            RectTransform canvasRect = canvasGo.GetComponent<RectTransform>();
            canvasRect.sizeDelta = barSize;

            GameObject bgGo = new GameObject("Background", typeof(RectTransform));
            bgGo.transform.SetParent(canvasGo.transform, false);
            Image bg = bgGo.AddComponent<Image>();
            bg.sprite = GetWhiteSprite();
            bg.color = backgroundColor;
            RectTransform bgRt = bgGo.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;

            GameObject fillGo = new GameObject("Fill", typeof(RectTransform));
            fillGo.transform.SetParent(bgGo.transform, false);
            fillImage = fillGo.AddComponent<Image>();
            fillImage.sprite = GetWhiteSprite();
            fillImage.color = fillColor;
            fillImage.type = Image.Type.Filled;
            fillImage.fillMethod = Image.FillMethod.Horizontal;
            fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
            fillImage.fillAmount = 1f;
            RectTransform fillRt = fillGo.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;

            GameObject labelGo = new GameObject("Label", typeof(RectTransform));
            labelGo.transform.SetParent(canvasGo.transform, false);
            label = labelGo.AddComponent<Text>();
            RectTransform labelRt = labelGo.GetComponent<RectTransform>();
            labelRt.anchorMin = new Vector2(0.5f, 1f);
            labelRt.anchorMax = new Vector2(0.5f, 1f);
            labelRt.pivot = new Vector2(0.5f, 0f);
            labelRt.anchoredPosition = new Vector2(0f, 6f);
            labelRt.sizeDelta = new Vector2(200f, 22f);
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.font = font;
            label.fontSize = 11;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.raycastTarget = false;
        }

        private static Sprite whiteSprite;

        private static Sprite GetWhiteSprite()
        {
            if (whiteSprite != null)
            {
                return whiteSprite;
            }

            Texture2D tex = Texture2D.whiteTexture;
            whiteSprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
            return whiteSprite;
        }
    }
}
