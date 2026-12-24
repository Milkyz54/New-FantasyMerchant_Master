using FantasyMerchant.Economy;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FantasyMerchant.Farm
{
    /// <summary>Spawns interior animals for <see cref="BarnNavContext.ActivePenInstanceGuid"/> and hosts the interact UI.</summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(32000)]
    public class BarnInteriorController : MonoBehaviour
    {
        public static BarnInteriorController ActiveInstance { get; private set; }

        [SerializeField] private float penHalfWidth = 10f;
        [SerializeField] private float penHalfHeight = 7.5f;
        [SerializeField] private float animalColliderSize = 0.42f;

        private string activePenGuid = string.Empty;
        private Rect penBounds;
        private AnimalFarmSystem subscribedAnimalFarm;

        private void Awake()
        {
            AnimalBarnInteractPanel.EnsureWorldInstance();
            BuildExitBarnScreenButton();
        }

        private void OnEnable()
        {
            ActiveInstance = this;
            AnimalBarnInteractPanel.OnBarnPanelHidden += HandleBarnPanelHiddenForPickupSync;
        }

        private void OnDisable()
        {
            AnimalBarnInteractPanel.Instance?.Hide();
            PlayerController pc = FindFirstObjectByType<PlayerController>(FindObjectsInactive.Include);
            if (pc != null)
            {
                pc.CanMove = true;
            }

            AnimalBarnInteractPanel.OnBarnPanelHidden -= HandleBarnPanelHiddenForPickupSync;
            if (subscribedAnimalFarm != null)
            {
                subscribedAnimalFarm.OnAfterAnimalFarmDayTick -= OnAnimalFarmDayTicked;
                subscribedAnimalFarm = null;
            }

            if (ActiveInstance == this)
            {
                ActiveInstance = null;
            }
        }

        private void HandleBarnPanelHiddenForPickupSync(string _, int __)
        {
            SyncBarnProductPickups();
        }

        private void BuildExitBarnScreenButton()
        {
            EnsureEventSystemForUi();
            Canvas canvas = PixelUi.Overlay(transform, "BarnExitScreenCanvas", 32600);
            Button leave = PixelUi.Press(canvas.transform, "ExitBarnButton", "Exit Barn", PixelUi.Skin.Wood, PixelUi.HeadText);
            var at = (RectTransform)leave.transform;
            at.anchorMin = at.anchorMax = at.pivot = Vector2.one;
            at.anchoredPosition = new Vector2(-24f, -24f);
            at.sizeDelta = new Vector2(264f, 72f);
            leave.onClick.AddListener(() => BarnExitPortal.ExitBarnToMain());
        }

        private static void EnsureEventSystemForUi()
        {
            if (EventSystem.current != null)
            {
                return;
            }

            GameObject eventSystemGo = GameObject.Find("EventSystem");
            EventSystem existing = eventSystemGo != null ? eventSystemGo.GetComponent<EventSystem>() : null;
            if (existing == null)
            {
                GameObject host = eventSystemGo ?? new GameObject("EventSystem");
                host.AddComponent<EventSystem>();
                host.AddComponent<StandaloneInputModule>();
                return;
            }

            if (eventSystemGo != null && eventSystemGo.GetComponent<StandaloneInputModule>() == null)
            {
                eventSystemGo.AddComponent<StandaloneInputModule>();
            }
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                BarnExitPortal.ExitBarnToMain();
            }
        }

        private void Start()
        {
            string penGuid = BarnNavContext.ActivePenInstanceGuid?.Trim() ?? string.Empty;
            AnimalFarmSystem afs = AnimalFarmSystem.Instance;
            if (afs == null || string.IsNullOrEmpty(penGuid) || !afs.TryGetPen(penGuid, out AnimalPenState pen))
            {
                Debug.LogWarning("[Barn] Invalid pen context — returning to Main.");
                SceneManager.LoadScene(BarnNavContext.MainSceneName);
                return;
            }

            activePenGuid = penGuid;
            penBounds = new Rect(-penHalfWidth, -penHalfHeight, penHalfWidth * 2f, penHalfHeight * 2f);
            // The animals keep to the open floor, away from the mangers and what stands along the walls.
            Rect bounds = Rect.MinMaxRect(-penHalfWidth * .6f, -penHalfHeight * .86f, penHalfWidth * .6f, penHalfHeight * .56f);
            BarnInteriorPenVisualRules.EnsurePenVisual(transform, penHalfWidth, penHalfHeight);

            float animalSize = LivestockPenAnimalProxyLayoutRules.ResolveAnimalVisualWorldUnits();
            float interactMult = LivestockPenAnimalProxyLayoutRules.ResolveInteractColliderLocalMultiplier();

            for (int i = 0; i < pen.slots.Count; i++)
            {
                AnimalFarmSlotState slot = pen.slots[i];
                if (slot == null ||
                    string.IsNullOrWhiteSpace(slot.animalDefId) ||
                    slot.phase == AnimalFarmSlotPhase.Empty)
                {
                    continue;
                }

                Vector2 pos = RandomPointInRect(bounds, 0.4f);
                GameObject go = new GameObject($"BarnAnimal_{slot.animalDefId}_{i}");
                go.transform.position = new Vector3(pos.x, pos.y, 0f);
                go.transform.SetParent(transform, true);

                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                Texture2D t = Texture2D.whiteTexture;
                sr.sprite = Sprite.Create(t, new Rect(0f, 0f, t.width, t.height), new Vector2(0.5f, 0.5f), 1f);
                sr.sortingOrder = 50;
                go.transform.localScale = new Vector3(animalSize, animalSize, 1f);

                BoxCollider2D box = go.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = Vector2.one * interactMult;

                AnimalNpc npc = go.AddComponent<AnimalNpc>();
                npc.Configure(penGuid, i, slot.animalDefId, bounds);
            }

            SyncBarnProductPickups();

            subscribedAnimalFarm = AnimalFarmSystem.Instance;
            if (subscribedAnimalFarm != null)
            {
                subscribedAnimalFarm.OnAfterAnimalFarmDayTick -= OnAnimalFarmDayTicked;
                subscribedAnimalFarm.OnAfterAnimalFarmDayTick += OnAnimalFarmDayTicked;
            }
        }

        private void OnAnimalFarmDayTicked(int _)
        {
            SyncBarnProductPickups();
        }

        /// <summary>Rebuilds world pickups for slots in <see cref="AnimalFarmSlotPhase.ReadyToCollect"/>.</summary>
        public void SyncBarnProductPickups()
        {
            if (string.IsNullOrEmpty(activePenGuid))
            {
                return;
            }

            BarnAnimalProductPickup[] existing = GetComponentsInChildren<BarnAnimalProductPickup>(true);
            for (int e = 0; e < existing.Length; e++)
            {
                if (existing[e] != null)
                {
                    Destroy(existing[e].gameObject);
                }
            }

            ItemDatabase.EnsureLoaded();
            AnimalFarmSystem afs = AnimalFarmSystem.Instance;
            if (afs == null || !afs.TryGetPen(activePenGuid, out AnimalPenState pen))
            {
                return;
            }

            int slotCount = pen.slots != null ? pen.slots.Count : 0;
            int spawned = 0;
            for (int i = 0; i < slotCount; i++)
            {
                AnimalFarmSlotState s = pen.slots[i];
                if (s == null ||
                    s.phase != AnimalFarmSlotPhase.ReadyToCollect ||
                    string.IsNullOrWhiteSpace(s.animalDefId) ||
                    !ItemDatabase.TryGetAnimalDefinition(s.animalDefId, out AnimalFarmDefJson def) ||
                    def == null ||
                    string.IsNullOrWhiteSpace(def.productItemId))
                {
                    continue;
                }

                Vector3 pos = GetProductSpawnWorldPosition(i, slotCount, penBounds);
                GameObject go = new GameObject($"BarnProduct_{def.productItemId}_{i}");
                go.transform.position = pos;
                go.transform.SetParent(transform, true);
                BarnAnimalProductPickup pickup = go.AddComponent<BarnAnimalProductPickup>();
                pickup.Configure(activePenGuid, i, def.productItemId);
                spawned++;
            }
        }

        private static Vector3 GetProductSpawnWorldPosition(int slotIndex, int totalSlots, Rect bounds)
        {
            Vector2 c = bounds.center;
            int n = Mathf.Max(1, totalSlots);
            float span = Mathf.Clamp(bounds.width * 0.35f, 2f, 8f);
            float u = n <= 1 ? 0f : ((slotIndex + 0.5f) / n - 0.5f) * 2f;
            float x = c.x + u * span + 3.4f;
            float y = c.y - 2.6f;
            return new Vector3(x, y, 0f);
        }

        private static Vector2 RandomPointInRect(Rect r, float pad)
        {
            float x = Random.Range(r.xMin + pad, r.xMax - pad);
            float y = Random.Range(r.yMin + pad, r.yMax - pad);
            return new Vector2(x, y);
        }
    }
}
