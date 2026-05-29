using FantasyMerchant.Core;
using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
  public class ErrorUxP1CTests
  {
    private const string SaveKey = "FantasyMerchant.SaveFile";

    [SetUp]
    public void SetUp()
    {
      PlayerPrefs.DeleteKey(SaveKey);
      SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(false);
    }

    [TearDown]
    public void TearDown()
    {
      PlayerPrefs.DeleteKey(SaveKey);
      SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(false);
    }

    [Test]
    public void E_T01_SaveFailedModal_HasRetryLabel()
    {
      bool retried = false;
      ErrorModalData data = ErrorModalRules.SaveFailed(() => retried = true);
      Assert.AreEqual("Save Failed", data.Title);
      Assert.AreEqual("Retry", data.PrimaryLabel);
      Assert.IsTrue(data.ShowSecondary);
      data.PrimaryAction?.Invoke();
      Assert.IsTrue(retried);
    }

    [Test]
    public void E_T02_LoadFailedModal_HasRetryAndFreshStartLabels()
    {
      bool retried = false;
      bool fresh = false;
      ErrorModalData data = ErrorModalRules.LoadFailed(() => retried = true, () => fresh = true);
      Assert.AreEqual("Load Failed", data.Title);
      Assert.AreEqual("Retry", data.PrimaryLabel);
      Assert.AreEqual("Start New", data.SecondaryLabel);
      data.PrimaryAction?.Invoke();
      data.SecondaryAction?.Invoke();
      Assert.IsTrue(retried);
      Assert.IsTrue(fresh);
    }

    [Test]
    public void E_T03_GoldInsufficient_SoftToastMessage_NotModalCopy()
    {
      string msg = ErrorToastRules.FormatInsufficientGold(500, 370);
      Assert.IsTrue(msg.Contains("Not enough gold"));
      Assert.IsTrue(msg.Contains("500"));
      Assert.IsTrue(msg.Contains("370"));
      Assert.AreEqual(2f, ErrorToastRules.DefaultDurationSeconds);
    }

    [Test]
    public void E_T04_BuyBlocked_InlineText_ShowsShortage()
    {
      string inline = ErrorInlineFeedbackRules.FormatBuyBlockedInsufficientGold(500, 370);
      Assert.AreEqual("Not enough gold (short 130G)", inline);
    }

    [Test]
    public void E_T05_BagFull_SoftToast_AndCraftRoute()
    {
      Assert.IsTrue(ErrorToastRules.FormatBagFull().Contains("Bag is full"));
      Assert.IsTrue(ErrorToastRules.ShouldRouteCraftFailureToSoftToast("Hero bag (I) is full — free a slot first."));
    }

    [Test]
    public void E_T06_StaminaDepleted_SoftToastMessage()
    {
      Assert.IsTrue(ErrorToastRules.FormatStaminaDepleted().Contains("Out of stamina"));
    }

    [Test]
    public void SavePayloadParseRules_DetectsCorruptSignedSave()
    {
      PlayerPrefs.SetString(SaveKey, "{\"version\":2,\"dataJson\":\"{}\",\"signature\":\"bad\"}");
      PlayerPrefs.Save();
      Assert.IsTrue(SaveSystemSavePayloadParseRules.HasSaveKey());
      Assert.IsFalse(SaveSystemSavePayloadParseRules.TryParseStoredSave(out _));
    }

    [Test]
    public void SaveSystemErrorNotifyBridge_ForceSaveFail_ReturnsFalse()
    {
      GameObject go = new GameObject("SaveTest");
      SaveSystem save = go.AddComponent<SaveSystem>();
      SaveSystemErrorNotifyBridge.SetForceNextSaveFailForTests(true);
      Assert.IsFalse(SaveSystemErrorNotifyBridge.TrySaveGame(save));
      Object.DestroyImmediate(go);
    }
  }
}
