#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Farm;
using FantasyMerchant.Inventory;
using FantasyMerchant.NPC;
using FantasyMerchant.UI;
using FantasyMerchant.Utilities;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>The shop windows as a customer sees them: a drawing and a name on every row, and nothing lying over anything else.</summary>
    public sealed class ShopGoodsPlayModeTests
    {
        private static readonly Regex Code = new(@"\b[A-Z]{1,4}[-_]?[A-Z]*\d{2,3}\b|\b[A-Z][a-z]+(?:[A-Z][a-z0-9]+)+\b|\b[a-z]+_[a-z_]+\b");
        private const string Path = "FarmDecoCw01";

        [UnitySetUp]
        public IEnumerator Load()
        {
            LogAssert.ignoreFailingMessages = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            OnboardingSaveBridge.MarkCoachMarkComplete();
            OnboardingSaveBridge.UnlockPanel(ProgressiveUIGatekeeperRules.NpcShopPanelKey);
            OnboardingTitleScreenModal.Hide();
            float until = Time.realtimeSinceStartup + 8f;
            yield return new WaitForSecondsRealtime(1f);
            while (OnboardingWelcomeUiBlockRules.ShouldBlockWorldHotkeys && Time.realtimeSinceStartup < until) yield return null;
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (NpcShopPanel.Instance) NpcShopPanel.Instance.Close();
            if (FarmDecorationPanel.Instance) FarmDecorationPanel.Instance.Close();
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheShops"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        private static Rect Place(Component part, Transform within)
        {
            var corners = new Vector3[4];
            ((RectTransform)part.transform).GetWorldCorners(corners);
            Vector3 low = within.InverseTransformPoint(corners[0]), high = within.InverseTransformPoint(corners[2]);
            return Rect.MinMaxRect(low.x, low.y, high.x, high.y);
        }

        // Some windows write with TextMeshPro, which the tests do not refer to.
        private static string Said(Transform label) => label.GetComponents<Graphic>().Select(g => g.GetType().GetProperty("text")?.GetValue(g) as string).First(s => s != null);

        private static void Drawn(Image picture, string what) =>
            Assert.That(picture && picture.sprite && !string.IsNullOrEmpty(picture.sprite.texture.name), what + " is not drawn");

        [UnityTest]
        public IEnumerator EveryRowOfEveryKeeper_HasItsDrawing_AndNoCode()
        {
            foreach (NpcMerchantShopKind shop in Enum.GetValues(typeof(NpcMerchantShopKind)))
            {
                NpcShopPanel.Instance.Open(shop);
                yield return null;
                yield return null;
                Transform[] rows = NpcShopPanel.Instance.GetComponentsInChildren<Transform>().Where(t => t.name.StartsWith("Row_")).ToArray();
                if (shop != NpcMerchantShopKind.RobinFarmDecorationShop) Assert.That(rows.Length, Is.GreaterThan(3), shop + " sells next to nothing");
                foreach (Transform row in rows)
                {
                    Drawn(row.Find("Icon/Picture").GetComponent<Image>(), shop + " " + row.name);
                    foreach (Text words in row.GetComponentsInChildren<Text>()) Assert.That(Code.IsMatch(words.text), Is.False, shop + " " + row.name + " says " + words.text);
                }
                NpcShopPanel.Instance.Close();
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator TheWeddingShop_ShowsWhatItSells()
        {
            var keeper = new GameObject("WeddingShopNpc").AddComponent<WeddingShopNpc>();
            Assert.That(WeddingShopRowPictures.Add(keeper), Is.EqualTo(4));
            Assert.That(WeddingShopRowPictures.Add(keeper), Is.Zero, "the same rows were dressed twice");
            foreach (Transform t in keeper.GetComponentsInChildren<Transform>(true)) t.gameObject.SetActive(true);
            yield return null;
            RectTransform[] rows = keeper.GetComponentsInChildren<RectTransform>().Where(t => t.name.StartsWith("Row_")).ToArray();
            Assert.That(rows.Length, Is.EqualTo(4));
            foreach (RectTransform row in rows)
            {
                Image picture = row.Find(WeddingShopRowPictures.PictureName).GetComponent<Image>();
                Drawn(picture, row.name);
                Rect seen = Place(picture, row);
                Assert.That(row.rect.Contains(seen.min) && row.rect.Contains(seen.max), row.name + ": the picture hangs out of its row");
                foreach (Text words in row.GetComponentsInChildren<Text>().Where(t => t.transform.parent == row))
                {
                    Assert.That(Place(words, row).Overlaps(seen), Is.False, words.text + " lies on its picture");
                    Assert.That(words.preferredWidth, Is.LessThanOrEqualTo(words.rectTransform.rect.width), words.text + " has lost its room");
                }
            }
            Object.Destroy(keeper.gameObject);
        }

        [UnityTest]
        public IEnumerator MikChangsButtons_LieSideBySide_InsideTheWindow()
        {
            MikChangShopPanel panel = MikChangShopPanel.EnsureInstance();
            RectTransform window = panel.GetComponentsInChildren<RectTransform>(true).Single(t => t.name == "MikChangShopRoot");
            window.gameObject.SetActive(true);
            yield return null;
            foreach (string id in new[] { "UT001", "UT002", "UT003", "UT004" })
            {
                Component[] parts = new[] { "Icon_", "Name_", "Buy_", "Sell_" }.Select(kind => (Component)window.Find(kind + id)).ToArray();
                Drawn(parts[0].GetComponent<Image>(), id);
                Assert.That(Code.IsMatch(Said(parts[1].transform)), Is.False, "the row is called by its code");
                float edge = window.rect.xMin;
                foreach (Component part in parts)
                {
                    Rect place = Place(part, window);
                    Assert.That(place.xMin, Is.GreaterThanOrEqualTo(edge), part.name + " lies on its neighbour");
                    edge = place.xMax;
                }
                Assert.That(edge, Is.LessThan(window.rect.xMax - 8f), id + ": Sell sticks out of the window");
            }
            window.gameObject.SetActive(false);
        }

        [UnityTest]
        public IEnumerator RobinsBag_ShowsTheNames_AndKeepsItsListOffTheLineBelow()
        {
            FarmDecorationTabInventoryBridge.GrantPurchased(Path);              // as Robin hands it over; the hero's bag is looked through only once in a game
            FarmDecorationPanel panel = FarmDecorationPanel.EnsureInstance();
            panel.OpenWithCategory(RobinTabPanelCategoryRules.Category.FarmOutdoor);
            Assert.That(panel.IsOpen);
            for (int i = 0; i < 5; i++) yield return null;                     // the window style has its turn
            Transform row = panel.GetComponentsInChildren<Transform>().Single(t => t.name == "FarmRow_" + Path);
            Drawn(row.Find("Icon").GetComponent<Image>(), Path);
            Transform name = row.Find("Label");
            Assert.That(Said(name), Does.Contain(ItemDatabase.GetItemDisplayName(Path)));
            Assert.That(name.Find("DetailHit").GetComponent<PixelUiLook>() == null, "a button is painted over the name");
            Transform root = panel.transform.Find("PanelRoot");
            Assert.That(Place(root.Find("Scroll"), root).yMin, Is.GreaterThanOrEqualTo(Place(root.Find("PlacementHint"), root).yMax), "the list runs into the line below it");
            Assert.That(FarmDecorationTabInventoryBridge.TryConsumeOne(Path));
        }
    }
}
#endif
