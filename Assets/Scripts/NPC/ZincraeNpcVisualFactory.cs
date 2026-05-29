using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.NPC
{
    /// <summary>Runtime placeholder visuals for Zincrae / Note prop (§HS11).</summary>
    public static class ZincraeNpcVisualFactory
    {
        public const string ZincraeObjectName = "Zincrae_NPC_HS11";
        public const string NoteObjectName = "ZincraeNoteProp_HS11";

        public static GameObject SpawnZincraeNpc(Scene scene, Vector3 position)
        {
            GameObject go = CreateSpriteObject(ZincraeObjectName, new Color(0.75f, 0.45f, 0.95f, 1f), 11);
            PlaceInScene(go, scene, position);
            if (go.GetComponent<ZincraeNightMarketInteractable>() == null)
            {
                BoxCollider2D box = go.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = new Vector2(1.2f, 1.2f);
                go.AddComponent<ZincraeNightMarketInteractable>();
            }

            return go;
        }

        public static GameObject SpawnNoteProp(Scene scene, Vector3 position)
        {
            GameObject go = CreateSpriteObject(NoteObjectName, new Color(0.95f, 0.9f, 0.7f, 1f), 50);
            go.transform.localScale = new Vector3(1.4f, 1.4f, 1f);
            PlaceInScene(go, scene, position);
            if (go.GetComponent<ZincraeNotePropInteractable>() == null)
            {
                BoxCollider2D box = go.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = new Vector2(0.9f, 0.9f);
                go.AddComponent<ZincraeNotePropInteractable>();
            }

            return go;
        }

        private static GameObject CreateSpriteObject(string name, Color color, int sortingOrder)
        {
            GameObject go = new GameObject(name);
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            Texture2D t = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            t.SetPixel(0, 0, color);
            t.Apply();
            sr.sprite = Sprite.Create(t, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
            sr.sortingOrder = sortingOrder;
            return go;
        }

        private static void PlaceInScene(GameObject go, Scene scene, Vector3 position)
        {
            SceneManager.MoveGameObjectToScene(go, scene);
            go.transform.position = position;
        }
    }
}
