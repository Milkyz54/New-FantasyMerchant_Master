using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.NPC;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Spawns Ape loan broker inside ShopInterior_ApeLoan.</summary>
    public static class ShopInteriorApeLoanNpcSpawnBridge
    {
        public static void Spawn(Scene scene, ShopNpcSpawnDef npc, Bounds patrolBounds)
        {
            if (!scene.IsValid() || string.IsNullOrWhiteSpace(npc.ObjectName))
            {
                return;
            }

            GameObject go = new GameObject(npc.ObjectName);
            SceneManager.MoveGameObjectToScene(go, scene);
            go.transform.position = npc.LocalPosition;
            go.transform.localScale = new Vector3(2.8f, 2.8f, 1f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = CreateSprite();
            sr.color = npc.Color;
            sr.sortingOrder = 20;

            BoxCollider2D col = go.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(2.2f, 2.2f);

            LoanSharkApeNpc ape = go.AddComponent<LoanSharkApeNpc>();
            go.AddComponent<LoanSharkApeCityInteractable>();
            LoanSharkInteriorLoanInputBridge input = go.AddComponent<LoanSharkInteriorLoanInputBridge>();
            input.BindNpc(ape);

            CityFinanceSystem finance = LoanSharkFinanceResolveBridge.ResolveFinance();
            LoanSharkFinanceEnsureBridge.EnsureInitialized(finance);
            PlayerStats player = PlayerStats.Instance ??
                UnityEngine.Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            if (finance != null && player != null)
            {
                finance.SetLoansEnabled(true);
                ape.Initialize(finance, player.transform);
            }

            ape.SetInteractionEnabled(true);

            GameObject labelGo = new GameObject("ApeBrokerLabel");
            labelGo.transform.SetParent(go.transform, false);
            labelGo.transform.localPosition = new Vector3(0f, 1.4f, 0f);
            TextMesh tm = labelGo.AddComponent<TextMesh>();
            tm.text = "Ape Loan Broker — E or G";
            tm.fontSize = 28;
            tm.characterSize = 0.06f;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.color = Color.white;

            ShopNpcWander wander = go.AddComponent<ShopNpcWander>();
            wander.Configure(patrolBounds);
        }

        private static Sprite CreateSprite()
        {
            Texture2D tex = Texture2D.whiteTexture;
            return Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 64f);
        }
    }

    /// <summary>Guaranteed E/G loan input while inside the Ape interior (does not edit core finance).</summary>
    public sealed class LoanSharkInteriorLoanInputBridge : MonoBehaviour
    {
        private const string DefaultPlanId = "STARTER_LOAN";

        [SerializeField] private float interactRange = 6f;
        [SerializeField] private string npcName = "Ape Loan Broker";

        private LoanSharkApeNpc boundNpc;

        public void BindNpc(LoanSharkApeNpc npc)
        {
            boundNpc = npc;
        }

        private void Update()
        {
            if (boundNpc == null || !IsInApeLoanShopScene(boundNpc.gameObject.scene))
            {
                return;
            }

            bool pressedG = FantasyMerchant.UI.ShortcutKeys.Down(KeyCode.G);
            bool pressedE = FantasyMerchant.UI.ShortcutKeys.Down(KeyCode.E);
            if (!pressedG && !pressedE)
            {
                return;
            }

            if (pressedE && boundNpc != null && boundNpc.GetComponent<LoanSharkApeCityInteractable>() != null)
            {
                return;
            }

            Transform player = ResolvePlayerTransform();
            if (player == null)
            {
                ShowMessage($"{npcName}: Player not found.");
                return;
            }

            float dist = Vector3.Distance(boundNpc.transform.position, player.position);
            if (dist > interactRange)
            {
                ShowMessage($"{npcName}: Move closer to borrow (E or G).");
                return;
            }

            LoanSharkApeInteractFlowBridge.HandleApeInteract(boundNpc);
            boundNpc?.SetInteractionEnabled(true);
        }

        private static Transform ResolvePlayerTransform()
        {
            if (PlayerStats.Instance != null)
            {
                return PlayerStats.Instance.transform;
            }

            PlayerStats stats = Object.FindFirstObjectByType<PlayerStats>(FindObjectsInactive.Include);
            return stats != null ? stats.transform : null;
        }

        private static bool IsInApeLoanShopScene(Scene scene)
        {
            if (scene.IsValid()
                && string.Equals(scene.name, "ShopInterior_ApeLoan", System.StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            LoanSharkShopInteriorManager manager = LoanSharkShopInteriorManager.Instance;
            return manager != null && manager.IsInsideShop;
        }

        private static void ShowMessage(string message)
        {
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowPrompt(message);
            }
            else
            {
                Debug.Log("[LoanSharkInterior] " + message);
            }
        }
    }
}
