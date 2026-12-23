using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Yellow Ape loan shop facade on CityIndoor CommercialZone (enter → interior NPC).</summary>
    public static class LoanSharkCityIndoorBootstrap
    {
        private static bool s_sceneHooked;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InstallSceneHook()
        {
            if (s_sceneHooked)
            {
                return;
            }

            s_sceneHooked = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
            ScheduleEnsure(SceneManager.GetActiveScene());
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ScheduleEnsure(scene);
        }

        private static void ScheduleEnsure(Scene scene)
        {
            if (!scene.IsValid()
                || !string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(scene.name, CityNavContext.MainSceneName, System.StringComparison.OrdinalIgnoreCase))
                {
                    SceneDeferredInvoke.NextFrame(LoanSharkMainSceneSuppressBridge.SuppressMainSceneApeStatic);
                }

                return;
            }

            SceneDeferredInvoke.NextFrame(() => TryEnsureWithRetry(scene, 0));
        }

        private static void TryEnsureWithRetry(Scene scene, int attempt)
        {
            if (!scene.IsValid()
                || !string.Equals(scene.name, CityNavContext.CityIndoorSceneName, System.StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            LoanSharkMainSceneSuppressBridge.SuppressMainSceneApeStatic();
            Transform commercial = FindCommercialRoot(scene);
            if (commercial == null)
            {
                if (attempt < 12)
                {
                    SceneDeferredInvoke.NextFrame(() => TryEnsureWithRetry(scene, attempt + 1));
                }

                return;
            }

            EnsureApeLoanDoor(scene, commercial);
        }

        private static void EnsureApeLoanDoor(Scene scene, Transform commercialRoot)
        {
            GameObject door = FindDoorInScene(scene, "Door_ApeLoan");
            if (door != null)
            {
                ApplyOrangeDoorFacade(door);
                return;
            }

            EnsureLegacyShopFacade(commercialRoot);
        }

        private static GameObject FindDoorInScene(Scene scene, string doorName)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                Transform[] all = roots[r].GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < all.Length; i++)
                {
                    if (string.Equals(all[i].name, doorName, System.StringComparison.Ordinal))
                    {
                        return all[i].gameObject;
                    }
                }
            }

            return null;
        }

        private static Transform FindCommercialRoot(Scene scene)
        {
            GameObject[] roots = scene.GetRootGameObjects();
            for (int r = 0; r < roots.Length; r++)
            {
                Transform[] all = roots[r].GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < all.Length; i++)
                {
                    if (string.Equals(all[i].name, "CommercialZone", System.StringComparison.Ordinal))
                    {
                        return all[i];
                    }
                }
            }

            return null;
        }

        private static void EnsureLegacyShopFacade(Transform commercialRoot)
        {
            Transform existing = commercialRoot.Find(LoanSharkShopLayoutRules.ShopRootName);
            if (existing != null)
            {
                existing.localPosition = LoanSharkShopLayoutRules.ShopLocalOnCommercial;
                EnsureEntrance(existing);
                EnsureFacadeLabel(existing);
                EnsureFacadeScale(existing);
                return;
            }

            GameObject shop = new GameObject(LoanSharkShopLayoutRules.ShopRootName);
            shop.transform.SetParent(commercialRoot, false);
            shop.transform.localPosition = LoanSharkShopLayoutRules.ShopLocalOnCommercial;

            GameObject facade = new GameObject("ApeLoanShop_Facade");
            facade.transform.SetParent(shop.transform, false);
            facade.transform.localPosition = Vector3.zero;
            SpriteRenderer facadeSr = facade.AddComponent<SpriteRenderer>();
            facadeSr.sprite = CreateMarkerSprite();
            facadeSr.color = new Color(1f, 0.42f, 0.08f, 1f);
            facadeSr.sortingOrder = 8;
            facade.transform.localScale = LoanSharkShopLayoutRules.FacadeLocalScale;
            BoxCollider2D facadeCol = facade.AddComponent<BoxCollider2D>();
            facadeCol.isTrigger = true;
            facadeCol.size = new Vector2(2.5f, 2f);
            facade.AddComponent<LoanSharkShopEntrance>();
            facade.AddComponent<LoanSharkFacadeBorrowBridge>();
            CreateWorldLabel(shop.transform, "APE LOAN: E=enter G=borrow", LoanSharkShopLayoutRules.FacadeLabelLocalOffset);
        }

        private static void EnsureFacadeScale(Transform shopRoot)
        {
            Transform facade = shopRoot.Find("ApeLoanShop_Facade");
            if (facade != null)
            {
                facade.localScale = LoanSharkShopLayoutRules.FacadeLocalScale;
            }
        }

        private static void EnsureEntrance(Transform shopRoot)
        {
            Transform facade = shopRoot.Find("ApeLoanShop_Facade");
            if (facade == null)
            {
                return;
            }

            if (facade.GetComponent<LoanSharkShopEntrance>() == null)
            {
                facade.gameObject.AddComponent<LoanSharkShopEntrance>();
            }

            if (facade.GetComponent<LoanSharkFacadeBorrowBridge>() == null)
            {
                facade.gameObject.AddComponent<LoanSharkFacadeBorrowBridge>();
            }
        }

        private static void EnsureFacadeLabel(Transform shopRoot)
        {
            Transform label = shopRoot.Find("Label");
            Transform facade = shopRoot.Find("ApeLoanShop_Facade");
            if (label != null && facade != null && label.parent == facade)
            {
                label.SetParent(shopRoot, false);
                label.localPosition = LoanSharkShopLayoutRules.FacadeLabelLocalOffset;
                label.localScale = Vector3.one;
                TextMesh tm = label.GetComponent<TextMesh>();
                if (tm != null)
                {
                    tm.characterSize = LoanSharkShopLayoutRules.FacadeLabelCharacterSize;
                    tm.fontSize = LoanSharkShopLayoutRules.FacadeLabelFontSize;
                }

                return;
            }

            if (label == null)
            {
                CreateWorldLabel(shopRoot, "APE LOAN: E=enter G=borrow", LoanSharkShopLayoutRules.FacadeLabelLocalOffset);
            }
        }

        private static Sprite CreateMarkerSprite()
        {
            Texture2D tex = Texture2D.whiteTexture;
            return Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 64f);
        }

        private static void ApplyOrangeDoorFacade(GameObject door)
        {
            if (door == null)
            {
                return;
            }

            // The market art draws the shopfront as a child and leaves the door's own square clear;
            // painting that square orange again would cover the shop.
            SpriteRenderer sr = door.GetComponent<SpriteRenderer>();
            if (sr != null && door.transform.Find("PixelArt") == null)
            {
                sr.color = new Color(1f, 0.42f, 0.08f, 1f);
                sr.sortingOrder = 8;
            }

            if (door.GetComponent<LoanSharkFacadeBorrowBridge>() == null)
            {
                door.AddComponent<LoanSharkFacadeBorrowBridge>();
            }

            // The building carries its own APE LOAN sign; this text is only for the plain square.
            if (door.transform.Find("PixelArt") == null && door.transform.Find("ApeLoanDoorLabel") == null)
            {
                GameObject labelGo = new GameObject("ApeLoanDoorLabel");
                labelGo.transform.SetParent(door.transform, false);
                labelGo.transform.localPosition = new Vector3(0f, 1.2f, 0f);
                TextMesh tm = labelGo.AddComponent<TextMesh>();
                tm.text = "APE LOAN (E enter · G borrow)";
                tm.fontSize = 28;
                tm.characterSize = 0.05f;
                tm.anchor = TextAnchor.MiddleCenter;
                tm.color = Color.white;
            }
        }

        private static void CreateWorldLabel(Transform parent, string text, Vector3 localOffset)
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
    }
}
