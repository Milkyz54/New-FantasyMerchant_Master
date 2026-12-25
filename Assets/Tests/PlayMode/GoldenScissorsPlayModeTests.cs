#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using FantasyMerchant.Core;
using FantasyMerchant.Farm;
using FantasyMerchant.Inventory;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>From a boss's heart to a picked Magic Fruit, through the bench window's own buttons.</summary>
    public sealed class GoldenScissorsPlayModeTests
    {
        private static readonly string[] Used = { "HEART_T1", "IronOre", "SilverOre", "Crystal", "GoldenScissors", "MagicFruit" };

        private static void Empty()
        {
            string hero = FarmPlotHeroBagBridge.ResolveActiveHeroId();
            foreach (string item in Used)
                if (HeroInventorySystem.Instance && HeroInventorySystem.Instance.CountItem(hero, item) is var n && n > 0) HeroInventorySystem.Instance.TryRemoveItem(hero, item, n);
        }

        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (NpcCraftWorkstationPanel.Instance) NpcCraftWorkstationPanel.Instance.SetVisible(false);
            WorldFarmTileSaveBridge.ApplyFromSaveFile(new GameSaveFile { worldFarmTiles = System.Array.Empty<WorldFarmTileSnapshot>() });
            Empty();
            Scene last = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(SceneManager.CreateScene("AfterTheScissors"));
            yield return SceneManager.UnloadSceneAsync(last);
        }

        [UnityTest]
        public IEnumerator Bench_MakesThem_AndTheyPickMagicFruit()
        {
            LogAssert.ignoreFailingMessages = true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            OnboardingSaveBridge.MarkEntryTitleSeen();
            OnboardingSaveBridge.MarkEntryHeroCreated();
            OnboardingSaveBridge.MarkEntryCharacterCreated();
            OnboardingSaveBridge.MarkEntryStoryTold();
            OnboardingSaveBridge.CompleteTitleSelectionForSession();
            OnboardingSaveBridge.MarkCoachMarkComplete();
            OnboardingTitleScreenModal.Hide();
            yield return new WaitForSecondsRealtime(1f);
            Empty();

            Vector2 cell = WorldFarmTileRules.CentreOf(WorldFarmTileRules.CellOf(new Vector2(12f, -6f)));
            WorldFarmTileSaveBridge.ApplyFromSaveFile(new GameSaveFile
            {
                worldFarmTiles = new[]
                {
                    new WorldFarmTileSnapshot
                    {
                        worldX = cell.x, worldY = cell.y, state = WorldFarmTileState.Ready.ToString(), plantedCropId = "MagicFruit", plantedSeedItemId = "HEART_T1",
                        harvestItemId = "MagicFruit", harvestYieldCount = 1, requiredGrowthDays = 1, elapsedGrowthDays = 1
                    }
                }
            });
            WorldFarmTile tile = Object.FindObjectsByType<WorldFarmTile>(FindObjectsSortMode.None).Single(t => ((Vector2)t.transform.position - cell).sqrMagnitude < .01f);
            Assert.IsFalse(ActiveHarvestSystem.TryHarvestOnTile(tile), "without scissors the fruit stays");
            Assert.AreEqual(WorldFarmTileState.Ready, tile.State);

            string hero = FarmPlotHeroBagBridge.ResolveActiveHeroId();
            foreach ((string item, int amount) in new[] { ("HEART_T1", 1), ("IronOre", 2), ("SilverOre", 3), ("Crystal", 1) }) Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(hero, item, amount), item);

            NpcCraftWorkstationPanel bench = NpcCraftWorkstationPanel.EnsureInstance();
            bench.Toggle();
            Click(bench, b => b.GetComponentInChildren<Text>() is { text: "Gear" });
            yield return null;
            yield return null;
            Click(bench, b => b.name == "ListRow_CRAFT_GoldenScissors");
            yield return null;
            yield return null;
            string[] words = bench.GetComponentsInChildren<Text>().Select(t => t.text).ToArray();
            CollectionAssert.Contains(words, "Needed to harvest Magic Fruit");
            CollectionAssert.DoesNotContain(words, "See details after eating.");
            Click(bench, b => b.name == "Action" && b.interactable);
            yield return null;
            Assert.AreEqual(1, FarmPlotHeroBagBridge.CountItem("GoldenScissors"), "the bench made none");
            Assert.AreEqual(0, FarmPlotHeroBagBridge.CountItem("HEART_T1"));

            Assert.IsTrue(ActiveHarvestSystem.TryHarvestOnTile(tile), "the scissors did not cut");
            Assert.GreaterOrEqual(FarmPlotHeroBagBridge.CountItem("MagicFruit"), 1);
            Assert.AreEqual(1, FarmPlotHeroBagBridge.CountItem("GoldenScissors"), "they are a tool and stay");
        }

        private static void Click(NpcCraftWorkstationPanel bench, System.Func<Button, bool> which) => bench.GetComponentsInChildren<Button>().Single(which).onClick.Invoke();
    }
}
#endif
