using FantasyMerchant.Core;
using FantasyMerchant.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    [DisallowMultipleComponent]
    public class TrashCanInteract : MonoBehaviour, IInteractable
    {
        private const string MainSceneName = "Main";
        private const string TrashCanObjectName = "TrashCan";
        private static TrashCanInteract activeInstance;

        [SerializeField] private int interactionPriority = 8;
        [SerializeField] private bool playerNearby;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureSingleTrashCanInMainScene()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            if (!string.Equals(activeScene.name, MainSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            TrashCanInteract[] all = Object.FindObjectsByType<TrashCanInteract>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (all != null && all.Length > 1)
            {
                for (int i = 1; i < all.Length; i++)
                {
                    if (all[i] != null)
                    {
                        Object.Destroy(all[i].gameObject);
                    }
                }
            }

            if (all != null && all.Length > 0 && all[0] != null)
            {
                return;
            }

            GameObject go = new GameObject(TrashCanObjectName);
            go.transform.position = new Vector3(6f, 2f, 0f);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            Texture2D t = Texture2D.whiteTexture;

            // One unit across (see WellInteract): at the old fixed 64 ppu this was a 0.06-unit speck
            // inside a 1.2 interact trigger, so walking up to it looked like the hero could not reach.
            sr.sprite = Sprite.Create(t, new Rect(0f, 0f, t.width, t.height), new Vector2(0.5f, 0.5f), t.width);
            sr.color = new Color(0.25f, 0.25f, 0.25f, 1f);
            sr.sortingOrder = 3;

            BoxCollider2D box = go.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(1.2f, 1.2f);

            go.AddComponent<TrashCanInteract>();
        }

        private void Awake()
        {
            if (activeInstance != null && activeInstance != this)
            {
                Destroy(gameObject);
                return;
            }

            activeInstance = this;
            if (string.IsNullOrWhiteSpace(gameObject.name))
            {
                gameObject.name = TrashCanObjectName;
            }

            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr == null)
            {
                sr = gameObject.AddComponent<SpriteRenderer>();
                Texture2D t = Texture2D.whiteTexture;
                sr.sprite = Sprite.Create(t, new Rect(0f, 0f, t.width, t.height), new Vector2(0.5f, 0.5f), t.width);
            }

            sr.color = new Color(0.4f, 0.25f, 0.1f);
            sr.sortingOrder = 1;
        }

        private void OnDisable()
        {
            InteractionManager.Instance?.UnregisterCandidate(this);
            if (activeInstance == this)
            {
                activeInstance = null;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!IsPlayer(other))
            {
                return;
            }

            playerNearby = true;
            InteractionManager.Instance?.RegisterCandidate(this, transform, CanInteract, Interact, interactionPriority);
            UIManager.Instance?.ShowPrompt("Press E to open Trash Can");
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!IsPlayer(other))
            {
                return;
            }

            playerNearby = false;
            InteractionManager.Instance?.UnregisterCandidate(this);
            UIManager.Instance?.ShowPrompt(string.Empty);
        }

        public void Interact()
        {
            if (TrashPanel.Instance == null)
            {
                new GameObject("TrashPanel").AddComponent<TrashPanel>();
            }

            TrashPanel.Instance?.Open();
        }

        private bool CanInteract()
        {
            return playerNearby;
        }

        private static bool IsPlayer(Collider2D other)
        {
            return other != null && (other.CompareTag("Player") || other.transform.CompareTag("Player"));
        }
    }
}
