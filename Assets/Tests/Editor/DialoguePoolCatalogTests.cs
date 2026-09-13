using System.Reflection;
using FantasyMerchant.NPC;
using FantasyMerchant.UI;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>§P5-A — DialogueData + HeroSpeechPool + SystemDialogData catalog checkpoints.</summary>
    public sealed class DialoguePoolCatalogTests
    {
        [SetUp]
        public void SetUp()
        {
            HeroSpeechPoolCatalog.ResetForTests();
            SystemDialogDataCatalog.ResetForTests();
            ResetDialogueCatalogSingleton();
        }

        [TearDown]
        public void TearDown()
        {
            HeroSpeechPoolCatalog.ResetForTests();
            SystemDialogDataCatalog.ResetForTests();
            ResetDialogueCatalogSingleton();
        }

        [Test]
        public void DialogueCatalog_LoadsSixteenNpcs_IncludingP5Entries()
        {
            DialogueCatalog cat = DialogueCatalog.Instance;
            Assert.IsTrue(cat.IsLoaded);
            Assert.AreEqual(DialogueDataCoverageRules.ExtendedNpcCount, cat.NpcCount);
            Assert.IsTrue(cat.HasNpc("ape"));
            Assert.IsTrue(cat.HasNpc("kappa"));
            Assert.IsTrue(cat.HasNpc("zincrae"));
        }

        [Test]
        public void LoanSharkApeDialog_DoesNotRepeatThreeTimesConsecutively()
        {
            System.Random rng = new System.Random(4242);
            string prev1 = null;
            string prev2 = null;

            for (int i = 0; i < 30; i++)
            {
                string line = LoanSharkApeDialogStageRules.GetLineWithRng(
                    LoanSharkApeDialogStageRules.DebtState.NoDebt, rng);
                Assert.IsFalse(string.IsNullOrWhiteSpace(line));
                if (prev1 != null && prev2 != null)
                {
                    Assert.IsFalse(prev1 == prev2 && prev2 == line,
                        "Ape dialogue must not repeat the same line 3 times in a row.");
                }

                prev2 = prev1;
                prev1 = line;
            }
        }

        [Test]
        public void DialogueCatalog_NoRegisteredNpc_ReturnsNullForMissingOnly()
        {
            DialogueCatalog cat = DialogueCatalog.Instance;
            string[] ids = DialogueDataCoverageRules.ExtendedNpcIds;
            DialogueCatalog.Stage[] stages = DialogueDataCoverageRules.AllStages;

            for (int i = 0; i < ids.Length; i++)
            {
                for (int s = 0; s < stages.Length; s++)
                {
                    string line = cat.GetLineWithRng(ids[i], stages[s], new System.Random(9000 + i + s));
                    if (cat.GetLinesForStage(ids[i], stages[s]).Length == 0)
                    {
                        continue;
                    }

                    Assert.IsFalse(string.IsNullOrWhiteSpace(line),
                        "NPC '" + ids[i] + "' stage " + stages[s] + " must not return null/empty.");
                }
            }

            Assert.IsNull(cat.GetLine("unknown_npc_xyz", DialogueCatalog.Stage.Stranger));
        }

        [Test]
        public void SystemDialogData_MarriagePool_HasAllDateableEntries()
        {
            SystemDialogDataCatalog.EnsureLoaded();
            Assert.AreEqual(1, SystemDialogDataCatalog.Version);
            Assert.AreEqual(
                SystemDialogDataCoverageRules.ExpectedMarriageNpcIds.Length,
                SystemDialogDataCatalog.MarriageDialogCount);

            string[] ids = SystemDialogDataCoverageRules.ExpectedMarriageNpcIds;
            for (int i = 0; i < ids.Length; i++)
            {
                Assert.IsTrue(SystemDialogDataCatalog.TryGetMarriageDialog(ids[i], out MarriageResultDialogJson dialog));
                Assert.IsFalse(string.IsNullOrWhiteSpace(dialog.title));
                Assert.IsFalse(string.IsNullOrWhiteSpace(dialog.acceptLine));
                Assert.IsNotNull(dialog.benefitLines);
                Assert.Greater(dialog.benefitLines.Length, 0);
                Assert.IsFalse(string.IsNullOrWhiteSpace(dialog.buttonLabel));
            }
        }

        [Test]
        public void SystemDialogData_ConfirmAndInfoPools_Load()
        {
            SystemDialogDataCatalog.EnsureLoaded();
            Assert.AreEqual(SystemDialogDataCoverageRules.ExpectedConfirmDialogCount,
                SystemDialogDataCatalog.ConfirmDialogCount);
            Assert.AreEqual(SystemDialogDataCoverageRules.ExpectedInfoDialogCount,
                SystemDialogDataCatalog.InfoDialogCount);
            Assert.IsTrue(SystemDialogDataCatalog.TryGetConfirmDialog("sellBuilding", out _));
            Assert.IsTrue(SystemDialogDataCatalog.TryGetInfoDialog("inventoryFull", out _));
        }

        [Test]
        public void HeroSpeechPool_LoadsAllTriggers_WithAntiRepeat()
        {
            HeroSpeechPoolCatalog.EnsureLoaded();
            Assert.AreEqual(1, HeroSpeechPoolCatalog.Version);
            Assert.AreEqual(HeroSpeechPoolCoverageRules.ExpectedTotalPoolCount,
                HeroSpeechPoolCatalog.Entries.Count);

            string[] triggers = HeroSpeechPoolCoverageRules.RequiredGeneralTriggers;
            for (int i = 0; i < triggers.Length; i++)
            {
                Assert.IsTrue(HeroSpeechPoolCatalog.TryGetLines(triggers[i], string.Empty, out string[] lines));
                Assert.Greater(lines.Length, 0);
            }

            System.Random rng = new System.Random(777);
            string prev = null;
            for (int i = 0; i < 20; i++)
            {
                string line = HeroSpeechPoolCatalog.PickLine("synergyDeactivate", string.Empty, rng);
                Assert.IsFalse(string.IsNullOrWhiteSpace(line));
                Assert.AreNotEqual(prev, line);
                prev = line;
            }
        }

        private static void ResetDialogueCatalogSingleton()
        {
            FieldInfo field = typeof(DialogueCatalog).GetField("_instance",
                BindingFlags.Static | BindingFlags.NonPublic);
            field?.SetValue(null, null);
        }
    }
}
