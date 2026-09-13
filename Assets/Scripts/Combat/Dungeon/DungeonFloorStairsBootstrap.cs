using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Combat.Dungeon
{
    /// <summary>§Dg2 — spawns ascend stairs in Dungeon scene when not wired in editor.</summary>
    public static class DungeonFloorStairsBootstrap
    {
        private const string DungeonSceneName = "Dungeon";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AfterSceneLoad()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (!string.Equals(scene.name, DungeonSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            EnsureStairs();
        }

        public static void EnsureStairs()
        {
            Transform existing = GameObject.Find(DungeonFloorStairsLayoutRules.StairsObjectName)?.transform;
            if (existing != null)
            {
                int floor = DungeonSystem.Instance != null ? DungeonSystem.Instance.CurrentFloor : 1;
                existing.position = DungeonFloorStairsLayoutRules.GetStairsWorldPosition(floor);
                EnsureColliderAndInteract(existing.gameObject);
                return;
            }

            GameObject root = GameObject.Find(DungeonFloorStairsLayoutRules.StairsRootName);
            if (root == null)
            {
                root = new GameObject(DungeonFloorStairsLayoutRules.StairsRootName);
            }

            GameObject stairs = new GameObject(DungeonFloorStairsLayoutRules.StairsObjectName);
            stairs.transform.SetParent(root.transform, false);
            int currentFloor = DungeonSystem.Instance != null ? DungeonSystem.Instance.CurrentFloor : 1;
            stairs.transform.position = DungeonFloorStairsLayoutRules.GetStairsWorldPosition(currentFloor);
            ApplyVisual(stairs);
            EnsureColliderAndInteract(stairs);
        }

        private static void ApplyVisual(GameObject go)
        {
            if (!go.TryGetComponent(out SpriteRenderer sr))
            {
                sr = go.AddComponent<SpriteRenderer>();
            }

            sr.sprite = CreateWhiteSprite();
            sr.color = DungeonFloorStairsLayoutRules.StairsColor;
            go.transform.localScale = DungeonFloorStairsLayoutRules.StairsVisualScale;
            sr.sortingOrder = 2;
        }

        private static void EnsureColliderAndInteract(GameObject go)
        {
            if (!go.TryGetComponent(out BoxCollider2D col))
            {
                col = go.AddComponent<BoxCollider2D>();
            }

            col.isTrigger = true;
            col.size = DungeonFloorStairsLayoutRules.StairsTriggerSize;

            if (!go.TryGetComponent(out DungeonFloorStairsInteractable interact))
            {
                go.AddComponent<DungeonFloorStairsInteractable>();
            }
        }

        private static Sprite CreateWhiteSprite()
        {
            Texture2D tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        }
    }
}
