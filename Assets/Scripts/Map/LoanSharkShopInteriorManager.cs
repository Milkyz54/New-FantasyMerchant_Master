using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>Procedural Ape loan shop interior (offset world), like other shop interiors.</summary>
    public sealed class LoanSharkShopInteriorManager : MonoBehaviour
    {
        private const string HostName = "__LoanSharkShopInteriorManager";
        private const float WorldYOffset = 840f;

        private static LoanSharkShopInteriorManager _instance;

        public static LoanSharkShopInteriorManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = Object.FindFirstObjectByType<LoanSharkShopInteriorManager>(FindObjectsInactive.Include);
                }

                return _instance;
            }
        }

        public bool IsInsideShop { get; private set; }

        private Vector3 savedCityReturnPosition;
        private GameObject runtimeRoot;

        /// <summary>Clears in-shop flag when interior was destroyed but flag remained set.</summary>
        public void ClearStaleInsideFlagIfInteriorMissing()
        {
            if (IsInsideShop && runtimeRoot == null)
            {
                IsInsideShop = false;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureHost()
        {
            if (Instance != null)
            {
                return;
            }

            GameObject host = new GameObject(HostName);
            Object.DontDestroyOnLoad(host);
            host.AddComponent<LoanSharkShopInteriorManager>();
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public bool TryEnterFromDoor(Vector3 cityReturnPosition)
        {
            if (IsInsideShop)
            {
                if (runtimeRoot != null)
                {
                    return false;
                }

                IsInsideShop = false;
            }

            PlayerStats player = PlayerStats.Instance ??
                Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            if (player == null)
            {
                return false;
            }

            savedCityReturnPosition = cityReturnPosition;
            savedCityReturnPosition.z = 0f;
            BuildInterior();
            LoanSharkShopInteriorDoorSuppressBridge.EnterApeShopScope();
            player.transform.position = runtimeRoot.transform.position + new Vector3(0f, -2.2f, 0f);
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                Vector3 camPos = player.transform.position;
                camPos.z = mainCam.transform.position.z;
                mainCam.transform.position = camPos;
            }
            IsInsideShop = true;
            string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            UIManager.Instance?.ShowPrompt(
                $"Ape Loan interior (scene={sceneName}). Stand by the orange Ape, press E or G to borrow 10,000G.");
            return true;
        }

        public void ExitToCity()
        {
            if (!IsInsideShop)
            {
                return;
            }

            TeardownInterior();
            LoanSharkShopInteriorDoorSuppressBridge.ExitApeShopScope();
            PlayerStats player = PlayerStats.Instance ??
                Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            if (player != null)
            {
                player.transform.position = savedCityReturnPosition;
            }

            IsInsideShop = false;
        }

        private void BuildInterior()
        {
            TeardownInterior();
            runtimeRoot = new GameObject("ApeLoanShopInterior_Runtime");
            Transform shopAnchor = LoanSharkShopInteriorAnchorBridge.ResolveShopRootAnchor();
            if (shopAnchor != null)
            {
                runtimeRoot.transform.SetParent(shopAnchor, false);
                runtimeRoot.transform.localPosition = Vector3.zero;
            }
            else
            {
                runtimeRoot.transform.position = new Vector3(0f, WorldYOffset, 0f);
            }

            GameObject floor = new GameObject("InteriorFloor");
            floor.transform.SetParent(runtimeRoot.transform, false);
            floor.transform.localScale = LoanSharkShopLayoutRules.InteriorFloorScale;
            SpriteRenderer floorSr = floor.AddComponent<SpriteRenderer>();
            floorSr.sprite = CreateSprite();
            floorSr.color = new Color(1f, 0.92f, 0.2f, 1f);
            floorSr.sortingOrder = 48;

            GameObject counter = new GameObject("Counter");
            counter.transform.SetParent(runtimeRoot.transform, false);
            counter.transform.localPosition = new Vector3(0f, 0.8f, 0f);
            counter.transform.localScale = new Vector3(6f, 1.2f, 1f);
            SpriteRenderer counterSr = counter.AddComponent<SpriteRenderer>();
            counterSr.sprite = CreateSprite();
            counterSr.color = new Color(0.55f, 0.4f, 0.2f, 1f);
            counterSr.sortingOrder = 52;

            GameObject npcGo = new GameObject("LoanSharkApeNpc");
            npcGo.transform.SetParent(runtimeRoot.transform, false);
            npcGo.transform.localPosition = new Vector3(0f, 1.4f, 0f);
            npcGo.transform.localScale = new Vector3(4.5f, 4.5f, 1f);
            SpriteRenderer npcSr = npcGo.AddComponent<SpriteRenderer>();
            npcSr.sprite = CreateSprite();
            npcSr.color = new Color(0.85f, 0.55f, 0.2f, 1f);
            npcSr.sortingOrder = 58;
            BoxCollider2D npcCol = npcGo.AddComponent<BoxCollider2D>();
            npcCol.isTrigger = true;
            npcCol.size = new Vector2(2f, 2f);

            LoanSharkApeNpc ape = npcGo.AddComponent<LoanSharkApeNpc>();
            npcGo.AddComponent<LoanSharkApeCityInteractable>();
            CityFinanceSystem finance = LoanSharkFinanceResolveBridge.ResolveFinance();
            LoanSharkFinanceEnsureBridge.EnsureInitialized(finance);
            PlayerStats player = PlayerStats.Instance ??
                Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            if (finance != null)
            {
                finance.SetLoansEnabled(true);
                if (player != null)
                {
                    ape.Initialize(finance, player.transform);
                }
            }

            ape.SetInteractionEnabled(true);
            LoanSharkInteriorLoanInputBridge loanInput = runtimeRoot.AddComponent<LoanSharkInteriorLoanInputBridge>();
            loanInput.BindNpc(ape);
            AddLabel(runtimeRoot.transform, "Ape broker — E or G to borrow", new Vector3(0f, 3.8f, 0f));
            LoanSharkShopInteriorBoundaryVisuals.EnsureWalls(runtimeRoot.transform, LoanSharkShopLayoutRules.InteriorFloorScale);

            GameObject exit = new GameObject("Exit_Door");
            exit.transform.SetParent(runtimeRoot.transform, false);
            exit.transform.localPosition = new Vector3(0f, -4.2f, 0f);
            exit.transform.localScale = new Vector3(5f, 2f, 1f);
            SpriteRenderer exitSr = exit.AddComponent<SpriteRenderer>();
            exitSr.sprite = CreateSprite();
            exitSr.color = new Color(0.35f, 0.55f, 0.85f, 1f);
            exitSr.sortingOrder = 52;
            BoxCollider2D exitCol = exit.AddComponent<BoxCollider2D>();
            exitCol.isTrigger = true;
            exitCol.size = new Vector2(2f, 1.2f);
            exit.AddComponent<LoanSharkShopExitPortal>();
        }

        private void TeardownInterior()
        {
            if (runtimeRoot != null)
            {
                Destroy(runtimeRoot);
                runtimeRoot = null;
            }
        }

        private static void AddLabel(Transform parent, string text, Vector3 localOffset)
        {
            GameObject labelGo = new GameObject("Label");
            labelGo.transform.SetParent(parent, false);
            labelGo.transform.localPosition = localOffset;
            TextMesh tm = labelGo.AddComponent<TextMesh>();
            tm.text = text;
            tm.fontSize = LoanSharkShopLayoutRules.FacadeLabelFontSize;
            tm.characterSize = LoanSharkShopLayoutRules.FacadeLabelCharacterSize;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.color = Color.white;
        }

        private static Sprite CreateSprite()
        {
            Texture2D tex = Texture2D.whiteTexture;
            return Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 64f);
        }
    }
}
