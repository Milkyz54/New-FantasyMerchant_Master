#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using FantasyMerchant.Core;
using FantasyMerchant.Environment;
using FantasyMerchant.House;
using FantasyMerchant.Pawprint;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Sea;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>Whoever told the tale of Pearlmere or of Pawprint Harbor to its end has its present, once: whatever happened when it was given, and however often
    /// the game is loaded.</summary>
    public sealed class StoryRewardPlayModeTests
    {
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private readonly PearlmerePlayModeTests host = new();
        private PawprintPlayModeTests harbor;
        private Dictionary<string, int> stored;
        private FurnitureItem[] placed;

        private static PearlLog Log => SeaSaveBridge.Now.Pearl;
        private static HouseDecorationSystem House => HouseDecorationSystem.Instance;

        private object Call(string name, params object[] with) => typeof(PearlmerePlayModeTests).GetMethod(name, Any).Invoke(host, with);

        private static Dictionary<string, FurnitureDefinition> Known => (Dictionary<string, FurnitureDefinition>)typeof(HouseDecorationSystem).GetField("definitionsById", Any).GetValue(House);

        private FurnitureDefinition unknown;

        /// <summary>The house always answers once it is there. What it can refuse is a piece it does not know.</summary>
        private void HouseKnowsTheBell(bool yes)
        {
            if (yes && unknown != null) (Known[PearlMarket.Bell], unknown) = (unknown, null);
            else if (!yes) { unknown = Known[PearlMarket.Bell]; Known.Remove(PearlMarket.Bell); }
        }

        private static int Has(string id) => House.GetVirtualCount(id) + House.GetPlacedItems().Count(one => one.itemId == id);

        [UnityTearDown]
        public IEnumerator Home()
        {
            HouseKnowsTheBell(true);
            if (stored != null)
            {
                House.ReplaceVirtualInventoryFromSave(stored);
                House.ReplacePlacementsFromSave(placed);
            }
            yield return harbor == null ? Call("Leave") : harbor.Leave();
            harbor = null;
        }

        private IEnumerator Arrive(int ending, bool house)
        {
            yield return Call("Down", "r5_waking", new Vector2(0f, -8f), WeatherType.Sunny, 17, (Action<PearlLog>)(log =>
            {
                Empty();
                (log.paid, log.back, log.clues, log.ending, log.toldDay, log.given) = (7, 7, 31, ending, 3, false);
                if (!house) HouseKnowsTheBell(false);
            }));
            yield return new WaitForSecondsRealtime(.5f);
        }

        private void Empty()
        {
            (stored, placed) = (House.CopyVirtualInventory(), House.GetPlacedItems().ToArray());
            House.ReplaceVirtualInventoryFromSave(null);
            House.ReplacePlacementsFromSave(null);
        }

        private static IEnumerator LoadedAgain()
        {
            var save = Object.FindFirstObjectByType<SaveSystem>();
            save.ApplySaveFile(JsonUtility.FromJson<GameSaveFile>(JsonUtility.ToJson(save.CaptureCurrentState())));
            typeof(PearlmerePlayModeTests).GetMethod("Quiet", Any).Invoke(null, null);
            yield return new WaitForSecondsRealtime(.6f);
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator ASaveThatToldTheTale_ButHasNoPresent_GetsItOnce([Values(1, 2)] int ending)
        {
            var (mine, other) = ending == 1 ? (PearlMarket.Bell, PearlMarket.Shell) : (PearlMarket.Shell, PearlMarket.Bell);
            yield return Arrive(ending, true);
            Assert.AreEqual((1, 0, true), (Has(mine), Has(other), Log.given));
            for (int i = 0; i < 3; i++)
            {
                yield return LoadedAgain();
                Assert.AreEqual((1, 0, ending), (Has(mine), Has(other), Log.ending), "after loading " + (i + 1));
            }
            // The present stands in the room, and the save is one that does not know about presents yet.
            House.ReplaceVirtualInventoryFromSave(null);
            House.ReplacePlacementsFromSave(new[] { new FurnitureItem { instanceGuid = "present", itemId = mine, posX = 1f, posY = 1f } });
            Log.given = false;
            yield return new WaitForSecondsRealtime(.6f);
            Assert.AreEqual((1, 0, true), (Has(mine), House.GetVirtualCount(mine), Log.given), "what stands in the room is given a second time");
            Debug.Log($"REWARD ending {ending}: {mine} once, also after three loads and when it stands in the room");
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator AHouseThatCannotTakeIt_OwesIt_AndSaysNothing()
        {
            yield return Arrive(1, false);
            Assert.IsFalse(Log.given, "written down as given, and nobody has it");
            var tale = Object.FindFirstObjectByType<PearlTale>();
            Assert.IsFalse((bool)typeof(PearlTale).GetMethod("Hand", Any).Invoke(tale, null), "it says that the present waits in the house");
            Assert.IsFalse(Log.given);
            HouseKnowsTheBell(true);
            yield return new WaitForSecondsRealtime(.6f);
            Assert.AreEqual((1, true), (Has(PearlMarket.Bell), Log.given), "it never arrives");
        }

        /// <summary>The last evening in Pawprint Harbor can be told once only. Its present waits for the next visit if the house could not take it.</summary>
        [UnityTest, Timeout(300000)]
        public IEnumerator TheLastPresentOfPawprintHarbor_ComesOnTheNextVisit_Once()
        {
            harbor = new PawprintPlayModeTests();
            yield return (IEnumerator)typeof(PawprintPlayModeTests).GetMethod("Over", Any).Invoke(harbor, new object[] { 19, (Action<PawLog>)(log =>
            {
                Empty();
                (log.chapter, log.ending, log.endingDay, log.crossingsDone) = (PawLog.Chapters, PawEnding.Break, SeaSaveBridge.Day - 1, 6);
                (log.finalSeen, log.nibNamed, log.charmGiven) = (true, true, false);
            }) });
            yield return new WaitForSecondsRealtime(1.5f);
            var paw = SeaSaveBridge.Now.Paw;
            Assert.AreEqual((1, true), (Has(PawShop.Charm), paw.charmGiven), "the present is lost for good");
            yield return (IEnumerator)typeof(PawprintPlayModeTests).GetMethod("ToTown", Any).Invoke(null, null);
            yield return new WaitForSecondsRealtime(1.5f);
            Assert.AreEqual(1, Has(PawShop.Charm), "every visit brings another one");
            Debug.Log("REWARD the last present of Pawprint Harbor: once, on the next visit");
        }
    }
}
#endif
