using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using FantasyMerchant.City;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.House;
using FantasyMerchant.Inventory;
using FantasyMerchant.NPC;
using FantasyMerchant.UI;
using FantasyMerchant.Utilities;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>The player reads names, never the codes the game keeps things under (owner, 2026-12-26).</summary>
    public sealed class NamesNotCodesTests
    {
        // AM001, HR000, AR-MC01, SOFA_01, CITY_MARKET_HALL, fish_dragon
        private static readonly Regex Code = new(@"\b[A-Z]{2,6}[-_]?[A-Z]{0,3}\d{2,4}\b|\b[A-Za-z]+(_[A-Za-z0-9]+)+\b", RegexOptions.Compiled);
        private static readonly Regex Word = new(@"[A-Za-z0-9_\-]+", RegexOptions.Compiled), Literal = new("\"((?:[^\"\\\\\\n]|\\\\.)*)\"", RegexOptions.Compiled);
        private static HashSet<string> things;

        /// <summary>Things kept under their name written together, as the Iron Ore is under IronOre. Grass and Chili are words of their own.</summary>
        private static HashSet<string> Things => things ??= new HashSet<string>(ItemDatabase.GetAllItemEntriesSnapshot().Select(i => (i.id ?? string.Empty).Trim()).Where(id => Regex.IsMatch(id, "[a-z][A-Z]")));

        private static IEnumerable<string> Codes(string words) => Word.Matches(words ?? string.Empty).Select(m => m.Value).Where(w => Code.IsMatch(w) || Things.Contains(w));

        private static void Read(List<string> wrong, string where, string words) => wrong.AddRange(Codes(words).Select(code => $"{where}: {code}"));

        [Test]
        public void NoSentenceInTheGamesCode_HasACodeInIt()
        {
            var wrong = new List<string>();
            foreach (string file in Directory.GetFiles(Path.Combine(Application.dataPath, "Scripts"), "*.cs", SearchOption.AllDirectories).Where(f => !f.Replace('\\', '/').Contains("/Editor/")))
            {
                int number = 0;
                bool log = false;       // a log is read in the workshop, not by the player
                foreach (string line in File.ReadLines(file))
                {
                    number++;
                    string code = line.Trim();
                    log |= code.Contains("Debug.") || code.Contains("Exception(");
                    if (!log && !code.StartsWith("//") && !code.StartsWith("["))
                        foreach (Match one in Literal.Matches(code))
                        {
                            string words = Regex.Replace(one.Groups[1].Value, @"\{[^{}]*\}", " ");
                            if (Regex.IsMatch(words, "[A-Za-z]{2,} [A-Za-z(]")) Read(wrong, $"{Path.GetFileName(file)}:{number}", words);
                        }
                    if (code.Contains(";")) log = false;
                }
            }
            Assert.That(wrong, Is.Empty);
        }

        /// <summary>The questions, clues and mirrors of the journals were once called Q2, PQ1, PH3 and R1 (owner, 2027-01-01).</summary>
        [Test]
        public void NoPageOfTheJournals_ShowsTheNumberOfAQuestion()
        {
            var shown = new Regex(@"(ActionAt|Add|TextAt|Line)\((""\w*""(\+\w+)?|\w+),[^;]*?""(Q|PQ|PH|R)\d?""|in PQ\d", RegexOptions.Compiled);
            var wrong = new List<string>();
            foreach (string file in Directory.GetFiles(Path.Combine(Application.dataPath, "Scripts/UI/Story"), "*.cs"))
                foreach (string line in File.ReadLines(file))
                    if (shown.IsMatch(line)) wrong.Add(Path.GetFileName(file) + ": " + line.Trim());
            Assert.That(wrong, Is.Empty);
        }

        [Test]
        public void EveryThing_IsCalledByItsName_AndToldAboutInWords()
        {
            var wrong = new List<string>();
            foreach (ItemDbEntry one in ItemDatabase.GetAllItemEntriesSnapshot())
            {
                if (string.IsNullOrWhiteSpace(one.id)) continue;
                Read(wrong, one.id + " title", ItemDetailPanelUiRules.FormatTitle(one.id));
                Read(wrong, one.id + " body", ItemDetailPanelUiRules.FormatBody(one.id, 2));
            }
            Assert.That(wrong, Is.Empty);
        }

        [Test]
        public void EveryBuilding_IsCalledByItsName_AndSoIsWhatItBecomes()
        {
            BuildingDataCatalog.EnsureLoaded();
            var wrong = new List<string>();
            foreach (BuildingEntryJson one in BuildingDataCatalog.Database.buildings)
            {
                Read(wrong, one.id + " name", BuildingDataCatalog.GetBuildingDisplayName(one));
                Read(wrong, one.id + " card", ItemDetailPanelUiRules.FormatBody(one.id, 1));
                Read(wrong, one.id + " placed", CommercialPadPlacedBuildingPanelBodyBridge.Format(one.id, null));
            }
            Assert.That(wrong, Is.Empty);
        }

        [Test]
        public void WhatTheCityNeeds_IsSoldAndImprovedInWords()
        {
            var wrong = new List<string>();
            foreach (string id in new[] { "UT001", "UT002", "UT003", "UT004" })
            {
                Read(wrong, id + " title", UtilityBlueprintInfoCatalog.GetDisplayTitle(id));
                Read(wrong, id + " tooltip", UtilityBlueprintInfoCatalog.BuildTooltipText(id));
                Read(wrong, id + " blueprint", UtilityBlueprintInfoCatalog.BuildInfoPanelBody(id));
                UtilityService service = UtilityUbServicesRuntimeBridge.GetService(id) ?? UtilitiesManager.GetOrCreateForTests().GetServiceByBuildingCode(id);
                int was = service.Tier;
                for (int tier = 1; tier <= 2; tier++)
                {
                    service.SetTierForTesting(tier);
                    Read(wrong, $"{id} panel at {tier}", UtilityServicePanelRules.FormatPanelBody(service));
                    Read(wrong, $"{id} from {tier}", UtilityPlacedBuildingUpgradePreviewBridge.FormatNextTierPreview(service));
                    Read(wrong, $"{id} button from {tier}", UtilityPlacedBuildingUpgradeButtonBridge.Resolve(service).Label);
                }
                service.SetTierForTesting(was);
            }
            Assert.That(wrong, Is.Empty);
            StringAssert.Contains("Iron Ore x3", UtilityBlueprintInfoCatalog.BuildInfoPanelBody("UT002"));
        }

        [Test]
        public void EveryHero_IsCalledByName()
        {
            var wrong = new List<string>();
            foreach (HeroRosterEntryJson hero in HeroProgressionDataCatalog.HeroRoster.heroes)
            {
                Read(wrong, hero.id + " bag", HeroInventoryPanelUiRules.FormatHeader(hero.id, hero.name));
                Read(wrong, hero.id + " new game", HeroActiveSwapUiRules.FormatHeroNameLine(hero, true) + " — " + HeroActiveSwapUiRules.FormatHeroSubLine(hero));
                Read(wrong, hero.id + " bench", NpcCraftWorkstationGearHeroFilterBridge.FormatGearTabFilterNote(hero.id));
            }
            Assert.That(wrong, Is.Empty);
            Assert.AreEqual("Craft list: Warrior gear only", NpcCraftWorkstationGearHeroFilterBridge.FormatGearTabFilterNote("HR001"));
        }

        [Test]
        public void TheHallOfHeroes_AnswersWithNames()
        {
            HeroUnlockStateSystem.ClearInstanceForTests();
            var go = new GameObject("NamesNotCodes");
            try
            {
                go.AddComponent<HeroUnlockStateSystem>().ApplyDefaultNewGameState();
                Assert.AreEqual("Merchant is already active.", HeroSwapSystem.TrySwap("HR000").message);
                Assert.AreEqual("Warrior is locked.", HeroSwapSystem.TrySwap("HR001").message);
            }
            finally
            {
                Object.DestroyImmediate(go);
                HeroUnlockStateSystem.ClearInstanceForTests();
            }
        }

        [Test]
        public void AGift_IsChosenByNameAndPicture()
        {
            EventSystem[] before = Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None);
            var bag = new GameObject("NamesBag").AddComponent<HeroInventorySystem>();
            var giver = new GameObject("NamesGiver").AddComponent<GiftInteraction>();
            GameObject window = null;
            try
            {
                bag.RegisterInstanceForEditModeTests();
                Assert.IsTrue(bag.TryAddItem(GiftInteractionHeroBagBridge.ResolveActiveHeroId(), "IronOre", 3));
                giver.Configure("puri");
                typeof(GiftInteraction).GetMethod("OpenGiftMenu", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(giver, null);
                window = GameObject.Find("GiftInteractionCanvas");
                Assert.That(window.GetComponentsInChildren<Text>().Select(t => t.text), Has.Member("Iron Ore  x3"));
                Assert.AreSame(WorldArt.Get("i_IronOre"), window.GetComponentsInChildren<Image>().Single(i => i.name == "Picture").sprite);
            }
            finally
            {
                Object.DestroyImmediate(window);
                Object.DestroyImmediate(giver.gameObject);
                HeroInventorySystem.ClearInstanceForTests();
                Object.DestroyImmediate(bag.gameObject);
                foreach (EventSystem made in Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None).Except(before)) Object.DestroyImmediate(made.gameObject);
            }
        }

        [Test]
        public void AThingTheGameDoesNotKnow_IsNotShownAsACode()
        {
            Assert.That(ItemCardRules.Read(ItemDetailPanelUiRules.FormatBody("no_such_thing", 1)).Rows, Is.Empty);
        }
    }
}
