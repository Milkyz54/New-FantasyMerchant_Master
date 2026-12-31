#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Economy;
using FantasyMerchant.Player;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>Every window wears the same wood and paper, and nothing the player must read or choose is painted over.</summary>
    public class PixelUiPlayModeTests
    {
        private const BindingFlags Any = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        // The shop's window outlives its scene: left open it would hide every hint of the tests that follow.
        [TearDown]
        public void ShutTheShop()
        {
            if (NpcShopPanel.Instance && NpcShopPanel.Instance.gameObject.activeSelf) NpcShopPanel.Instance.Close();
        }

        [Test]
        public void Sheet_HasEveryFrameAndTheFont()
        {
            foreach (PixelUi.Skin skin in Enum.GetValues(typeof(PixelUi.Skin)))
                if (skin != PixelUi.Skin.None) Assert.IsTrue(PixelUi.TryPatch(skin, out _), skin.ToString());
            Assert.IsNotNull(PixelUi.Font);
            foreach (string picture in new[] { "coin", "heart", "heart_pale", "bolt", "ghost_weapon", "ghost_body", "ghost_head", "ghost_ring", "ghost_tool" })
                Assert.IsNotNull(PixelUi.Picture(picture), picture);
        }

        [UnityTest]
        public IEnumerator Shop_IsDressedAndItsButtonsAreTheSameWidth()
        {
            yield return Load("CityIndoor");
            OnboardingSaveBridge.UnlockPanel(ProgressiveUIGatekeeperRules.NpcShopPanelKey);
            var shop = Object.FindFirstObjectByType<NpcShopPanel>(FindObjectsInactive.Include);
            Assert.IsNotNull(shop);
            for (Transform t = shop.transform; t; t = t.parent) t.gameObject.SetActive(true);
            yield return null;
            shop.Open(NpcMerchantShopKind.SeedShop);
            for (int i = 0; i < 20; i++) yield return null;

            Canvas canvas = shop.GetComponentInChildren<Canvas>(true) ?? shop.GetComponentInParent<Canvas>(true);
            PixelUiLook[] looks = canvas.rootCanvas.GetComponentsInChildren<PixelUiLook>();
            Assert.IsTrue(looks.Any(l => l.Skin == PixelUi.Skin.Window), "no window frame");
            float[] widths = canvas.rootCanvas.GetComponentsInChildren<Button>()
                .Where(b => b.GetComponentInChildren<Text>() is { } t && t && t.text == "Buy" && b.transform.parent.name.StartsWith("Row_"))
                .Select(b => ((RectTransform)b.transform).rect.width).ToArray();
            Assert.Greater(widths.Length, 3);
            Assert.Less(widths.Max() - widths.Min(), .5f, "the Buy buttons differ in width");
        }

        [UnityTest]
        public IEnumerator CharacterCreate_KeepsTheColoursToChooseFrom()
        {
            yield return Load("Main");
            Type type = typeof(OnboardingCharacterCreateModal);
            type.GetMethod("EnsureInstance", Any).Invoke(null, null);
            var modal = Object.FindFirstObjectByType<OnboardingCharacterCreateModal>(FindObjectsInactive.Include);
            try
            {
                type.GetMethod("Present", Any).Invoke(modal, null);
                for (int i = 0; i < 20; i++) yield return null;
                Image[] all = modal.GetComponentsInChildren<Image>();
                foreach ((string part, MerchantLook.Dye dye) in new[] { ("Skin", MerchantLook.Dye.Skin), ("Shirt", MerchantLook.Dye.Shirt) })
                {
                    for (int i = 0; i < MerchantLook.Choices; i++)
                    {
                        Image sample = all.Single(q => q.name == $"{part}_{i}");
                        Assert.IsFalse(sample.TryGetComponent<PixelUiLook>(out _), sample.name + " is painted over");
                        Assert.AreEqual((Color)MerchantLook.Swatch(dye, i), sample.color, sample.name);
                    }
                }
            }
            finally { Object.Destroy(modal.gameObject); }
        }

        [UnityTest]
        public IEnumerator Town_ShowsGoldAndNoDebugButton()
        {
            yield return Load("Main");
            Assert.IsNotNull(Object.FindFirstObjectByType(typeof(PixelUi).Assembly.GetType("FantasyMerchant.UI.RuntimeEconomyHudStrip"), FindObjectsInactive.Include), "the player cannot see their gold");
            foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
                Assert.AreNotEqual("ClearStatusButton", t.name, "a leftover debug button is on the screen");
        }

        [UnityTest]
        public IEnumerator Speech_StaysOnItsPaper()
        {
            yield return Load("Main");
            var player = Object.FindFirstObjectByType<PlayerStats>();
            Assert.IsNotNull(player);
            HeroSpeechBubbleVisualRules.Spawn(player.transform, "The rain is loud, the road is long, and I would still rather be out here than counting coins in the dark.", 1f);
            yield return null;
            yield return null;
            Text words = Object.FindObjectsByType<Text>(FindObjectsSortMode.None).Single(t => t.name == "BubbleText");
            Rect paper = ((RectTransform)words.transform.parent).rect;
            Assert.LessOrEqual(words.preferredHeight, paper.height);
            Assert.Less(words.rectTransform.rect.width, paper.width);
        }

        private static IEnumerator Load(string scene)
        {
            LogAssert.ignoreFailingMessages = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode($"Assets/Scenes/{scene}.unity", new LoadSceneParameters(LoadSceneMode.Single));
            for (int i = 0; i < 25; i++) yield return null;
        }
    }
}
#endif
