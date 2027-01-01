using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Equipment;
using FantasyMerchant.Hero;
using FantasyMerchant.House;
using FantasyMerchant.Inventory;
using FantasyMerchant.NPC;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// The game is really closed and really started again: Play mode ends and begins anew, scripts and all, and what the next start shows is looked at.
    /// Everything stored is wiped first, so these run only in a copy of the project with a company name of its own, never beside a player's save.
    /// </summary>
    public sealed class SaveRestartTests
    {
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private const string Main = "Assets/Scenes/Main.unity", Merchant = "HR000", Ring = "RG-MC01", Bench = "MER_01";

        private static SaveSystem Save => Object.FindFirstObjectByType<SaveSystem>();

        private static void Blank()
        {
            if (!Application.companyName.Contains("QA")) Assert.Ignore("Only in a copy of the project with a company name of its own.");
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            EditorSceneManager.OpenScene(Main);
        }

        /// <summary>A test that failed in the middle of the game leaves the game, or the next one begins inside it.</summary>
        [UnityTearDown]
        public IEnumerator Leave()
        {
            if (EditorApplication.isPlaying) yield return new ExitPlayMode();
        }

        private static bool Up => OnboardingTitleScreenModal.IsVisible && Time.frameCount > 90 && Save && LedgerSystem.Instance && HouseDecorationSystem.Instance && HeroInventorySystem.Instance &&
            HeroProgressionSystem.Instance && MerchantProgressionSystem.Instance && NPCRelationshipSystem.Instance && SkillProgressionSystem.Instance;

        private static void Title(string button)
        {
            var title = Object.FindFirstObjectByType<OnboardingTitleScreenModal>(FindObjectsInactive.Include);
            Assert.IsNotNull(title, "no title screen");
            typeof(OnboardingTitleScreenModal).GetMethod(button, Any).Invoke(title, null);
        }

        /// <summary>The real button of the Esc menu. In the editor the game stays open after it.</summary>
        private static void SaveAndQuit()
        {
            var menu = Object.FindFirstObjectByType<PauseMenuSetup>(FindObjectsInactive.Include);
            Assert.IsNotNull(menu, "no Esc menu");
            typeof(PauseMenuSetup).GetMethod("HandleSaveQuitPressed", Any).Invoke(menu, null);
            Assert.IsTrue(SaveSystemSavePayloadParseRules.TryParseStoredSave(out _), "nothing was saved");
        }

        private static int Exp => HeroProgressionSystem.Instance.GetTotalExp(Merchant);

        private static int Worn => new[] { EquipmentFiveSlotKind.RingLeft, EquipmentFiveSlotKind.RingRight }.Count(slot => HeroFiveSlotEquipmentStore.GetEquipped(Merchant, slot) == Ring);

        private static int Rings => HeroInventorySystem.Instance.CountItem(Merchant, Ring);

        private static int Benches => HouseDecorationSystem.Instance.GetVirtualCount(Bench) + HouseDecorationSystem.Instance.GetPlacedItems().Count(one => one.itemId == Bench);

        private static void Told(string when) => Debug.Log($"RESTART {when}: gold {LedgerSystem.Instance.Gold}, benches {Benches}, rings in the bag {Rings}, worn {Worn}, hero experience {Exp}, merchant experience {MerchantProgressionSystem.Instance.GetTotalExp()}");

        [UnityTest, Timeout(600000)]
        public IEnumerator SaveAndQuit_KeepsWhatTheHeroLearned()
        {
            Blank();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnNewGameClicked");
            HeroProgressionSystem.Instance.AddExp(Merchant, 500);
            Assert.AreEqual(500, Exp);
            SaveAndQuit();
            Told("saved");
            yield return new ExitPlayMode();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnPlayOldClicked");
            Told("opened again");
            Assert.AreEqual(500, Exp, "what the hero learned in the dungeon is gone after Save & Quit");
            yield return new ExitPlayMode();
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator WindowClosedWithoutSaving_EverythingGoesBackToTheSameSave()
        {
            Blank();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnNewGameClicked");
            Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(Merchant, Ring, 1));
            SaveAndQuit();
            Told("saved");
            Assert.IsTrue(PearlMarket.TryBuy(Bench, 480));
            Assert.IsTrue(HeroFiveSlotEquipBridge.TryEquipFromHeroBag(Ring, 0, out string said), said);
            MerchantProgressionSystem.Instance.AddExp(40);
            Told("played on");
            Assert.AreEqual((4520, 1, 0, 1), (LedgerSystem.Instance.Gold, Benches, Rings, Worn));
            yield return new ExitPlayMode();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnPlayOldClicked");
            Told("opened again");
            Assert.AreEqual(5000, LedgerSystem.Instance.Gold);
            Assert.AreEqual(1, Rings);
            Assert.AreEqual(0, Worn, "the ring is in the bag and on the hand");
            Assert.AreEqual(0, Benches, "the gold came back and the furniture stayed");
            Assert.AreEqual(0, MerchantProgressionSystem.Instance.GetTotalExp(), "the sale is undone, what was learned from it is not");
            yield return new ExitPlayMode();
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator RingTakenOffAfterTheSave_IsNotLost()
        {
            Blank();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnNewGameClicked");
            Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(Merchant, Ring, 1));
            Assert.IsTrue(HeroFiveSlotEquipBridge.TryEquipFromHeroBag(Ring, 0, out string said), said);
            SaveAndQuit();
            Assert.IsTrue(HeroFiveSlotEquipBridge.TryUnequip(Array.Find(new[] { EquipmentFiveSlotKind.RingLeft, EquipmentFiveSlotKind.RingRight },
                slot => HeroFiveSlotEquipmentStore.GetEquipped(Merchant, slot) == Ring), out said), said);
            Told("played on");
            yield return new ExitPlayMode();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnPlayOldClicked");
            Told("opened again");
            Assert.AreEqual(1, Rings + Worn, "the ring is gone");
            yield return new ExitPlayMode();
        }

        private static string Room => string.Join(" | ", HouseDecorationSystem.Instance.GetPlacedItems().OrderBy(one => one.instanceGuid)
            .Select(one => $"{one.itemId} {one.posX:0.00} {one.posY:0.00} {one.rotation}")) + " + " + HouseDecorationSystem.Instance.GetVirtualCount(Bench) + " stored";

        /// <summary>Put down at the first free spot from this side of the room, as a click would.</summary>
        private static void PutDown(bool fromTheRight)
        {
            var house = HouseDecorationSystem.Instance;
            Rect floor = HouseLayoutResolver.GetPlacementBoundsWorld(HouseTierSystem.Instance.CurrentTier);
            for (float y = floor.yMin; y < floor.yMax; y += .5f)
                for (float x = 0f; x < floor.width; x += .5f)
                    if (house.TryPlaceAt(new Vector2(fromTheRight ? floor.xMax - x : floor.xMin + x, y))) return;
            Assert.Fail("no free spot in the room");
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator Furniture_PutDownMovedTurnedAndTakenBack_StandsWhereItWasLeft()
        {
            Blank();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnNewGameClicked");
            for (int i = 0; i < 4; i++) Assert.IsTrue(PearlMarket.TryBuy(Bench, 480));
            Assert.IsTrue(HouseInteriorManager.Instance.TryEnterHouseFromDoor(FantasyMerchant.Map.HomeYardLayoutRules.Spots["House"].Use), "the door is shut");
            yield return null;
            var house = HouseDecorationSystem.Instance;
            house.EnterDecorationMode();
            for (int i = 0; i < 3; i++) { house.PickUpFromInventory(Bench); PutDown(false); }
            Assert.IsTrue(house.TryBeginMove(house.GetPlacedItems()[0].instanceGuid));
            house.RotatePending(90);
            PutDown(true);
            Assert.IsTrue(house.TryRemovePlaced(house.GetPlacedItems()[1].instanceGuid));
            house.ExitDecorationMode();
            Assert.AreEqual((2, 2), (house.GetPlacedItems().Count, house.GetVirtualCount(Bench)));
            SaveAndQuit();
            SessionState.SetString("room", Room);
            Told("saved, the room is " + Room);
            // Changed once more after the save, and the window is closed.
            house.EnterDecorationMode();
            house.PickUpFromInventory(Bench);
            PutDown(true);
            house.ExitDecorationMode();
            Assert.AreNotEqual(SessionState.GetString("room", null), Room);
            yield return new ExitPlayMode();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            AsItWasLeft();
            yield return new ExitPlayMode();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            AsItWasLeft();
            yield return new ExitPlayMode();
        }

        private static void AsItWasLeft()
        {
            Title("OnPlayOldClicked");
            Told("opened again, the room is " + Room);
            Assert.AreEqual(SessionState.GetString("room", null), Room);
            Assert.AreEqual(4, Benches);
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator CarriedToAnotherMachine_TheWholeGameGoesAlong()
        {
            Blank();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnNewGameClicked");
            Assert.IsTrue(PearlMarket.TryBuy(Bench, 480));
            Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(Merchant, Ring, 1));
            Assert.IsTrue(HeroFiveSlotEquipBridge.TryEquipFromHeroBag(Ring, 0, out string said), said);
            HeroProgressionSystem.Instance.AddExp(Merchant, 500);
            Assert.IsTrue(WardrobeSystem.Instance.TryDeposit(Ring));
            SaveAndQuit();
            Told("saved");
            yield return new ExitPlayMode();
            Carry();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnPlayOldClicked");
            Told("opened on the other machine");
            Assert.AreEqual((4520, 1, 1, 500), (LedgerSystem.Instance.Gold, Benches, Worn, Exp));
            // A machine that never saw this game empties wardrobes of very old saves at its first start. What the save itself holds has to come after that.
            Assert.AreEqual(1, WardrobeSystem.Instance.GetSlotsReadOnly().Where(slot => slot.itemId == Ring).Sum(slot => slot.quantity), "the wardrobe is empty on the other machine");
            Debug.Log("RESTART the wardrobe came along");
            yield return new ExitPlayMode();
        }

        // What the cloud would have to take along: the save, its second copy and everything that is kept beside it. Nothing else is there afterwards.
        private static void Carry()
        {
            var keys = (System.Collections.Generic.List<string>)typeof(OnboardingEntrySaveSlotBridge).GetMethod("ProfileKeys", Any).Invoke(null, null);
            const string save = "FantasyMerchant.SaveFile";
            keys.AddRange(new[] { save, save + ".OldSlot", save + ".ActiveSlot", save + ".Profile.v1" });
            var taken = keys.Where(PlayerPrefs.HasKey).ToDictionary(key => key, key => PlayerPrefs.GetString(key));
            PlayerPrefs.DeleteAll();
            foreach (var one in taken) PlayerPrefs.SetString(one.Key, one.Value);
            PlayerPrefs.Save();
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator DamagedHouse_ComesBackFromTheSave()
        {
            Blank();
            yield return new EnterPlayMode();
            while (!Up) yield return null;
            Title("OnNewGameClicked");
            Assert.IsTrue(PearlMarket.TryBuy(Bench, 480));
            SaveAndQuit();
            yield return new ExitPlayMode();
            string whole = PlayerPrefs.GetString(HouseDecorationSaveBridge.PlayerPrefsKey);
            PlayerPrefs.SetString(HouseDecorationSaveBridge.PlayerPrefsKey, whole.Substring(0, whole.Length / 2));
            PlayerPrefs.Save();
            LogAssert.ignoreFailingMessages = true;
            yield return new EnterPlayMode();
            LogAssert.ignoreFailingMessages = true;
            while (!Up) yield return null;
            Title("OnPlayOldClicked");
            Told("opened again");
            Assert.AreEqual(1, Benches, "the furniture is gone with the damaged record");
            yield return new ExitPlayMode();
        }
    }
}
