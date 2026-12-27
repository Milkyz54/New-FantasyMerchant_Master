using System;
using System.IO;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 §10.4 — the New Game button must not undo the starting gold.
    ///
    /// <para>GameBootstrapper hands the ledger its starting gold in Awake, and that was the only place
    /// in the whole game that ever set it. But the title screen's New Game then called
    /// <c>OnboardingEntrySaveSlotBridge.PrepareNewGame</c>, which built a fresh <c>GameSaveFile</c>
    /// without touching <c>gold</c> and applied it - and <c>SaveSystem.ApplySaveFile</c> pushes that
    /// file's gold into the ledger unconditionally. So every player who pressed New Game started on 0,
    /// at 15,000 just as much as at 5,000, and the constant was decorative.</para>
    ///
    /// <para>Nothing caught it because no test called PrepareNewGame and every gold test sets its own
    /// balance first. These two work from opposite ends: one reads the production line that must stay,
    /// the other shows what ApplySaveFile does with a file that has no gold in it.</para>
    /// </summary>
    public class NewGameStartingGoldV9Tests
    {
        private const string BridgePath = "Assets/Scripts/UI/OnboardingEntrySaveSlotBridge.cs";

        /// <summary>
        /// The constant is internal so the onboarding bridge can read it inside the runtime assembly.
        /// The test assembly is a different one and the project has no InternalsVisibleTo, so read it
        /// the same way <see cref="StartingGoldV9Tests"/> does rather than keeping a copy here.
        /// </summary>
        private static int StartingGold()
        {
            System.Reflection.FieldInfo field = typeof(GameBootstrapper).GetField(
                "DefaultPlayStartingGold",
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
            Assert.IsNotNull(field, "GameBootstrapper.DefaultPlayStartingGold is gone.");
            return (int)field.GetRawConstantValue();
        }

        [Test]
        public void NewGame_BuildsItsFreshSaveFile_WithTheBootstrapsStartingGold()
        {
            string src = File.ReadAllText(BridgePath);

            int at = src.IndexOf("PrepareNewGame", StringComparison.Ordinal);
            Assert.Greater(at, -1, $"PrepareNewGame is gone from {BridgePath}; this test needs updating.");
            int end = src.IndexOf("public static void SyncActiveSlotAfterSave", at, StringComparison.Ordinal);
            Assert.Greater(end, at, $"Could not find the end of PrepareNewGame in {BridgePath}.");
            string prepareNewGame = src.Substring(at, end - at);

            // Deliberately the constant and not the number: a second copy of 5,000 here would drift the
            // next time the bootstrap's value is tuned, and drift is what made this invisible before.
            StringAssert.Contains(
                "gold = GameBootstrapper.DefaultPlayStartingGold",
                prepareNewGame,
                "PrepareNewGame no longer puts the starting gold in the fresh save file. ApplySaveFile "
                + "writes that file's gold into the ledger, so without this line New Game starts on 0 "
                + "whatever GameBootstrapper.DefaultPlayStartingGold says.");
        }

        [Test]
        public void ApplyingASaveFileWithNoGold_EmptiesTheLedger()
        {
            // The mechanism behind the bug above, pinned on its own so the reason survives even if the
            // onboarding flow is rewritten: a save file's gold is authoritative, including when it is 0.
            RunWithLedgerAt(StartingGold(), (ledger, save) =>
            {
                save.ApplySaveFile(new GameSaveFile { saveDataVersion = 0, gold = 0 });

                Assert.AreEqual(
                    0,
                    ledger.Gold,
                    "ApplySaveFile stopped forcing the ledger to the file's gold. If that is now "
                    + "intentional, PrepareNewGame's gold line may no longer be needed - check both.");
            });
        }

        [Test]
        public void ApplyingTheFreshFileThatNewGameBuilds_LeavesTheStartingGoldAlone()
        {
            RunWithLedgerAt(StartingGold(), (ledger, save) =>
            {
                save.ApplySaveFile(new GameSaveFile
                {
                    saveDataVersion = 0,
                    gold = StartingGold()
                });

                Assert.AreEqual(
                    StartingGold(),
                    ledger.Gold,
                    "A fresh file carrying the starting gold must leave the bootstrap's balance intact.");
            });
        }

        /// <summary>
        /// saveDataVersion 0 on purpose: the extended branch of ApplySaveFile restores buildings, farm
        /// tiles and spawn state through shared statics, and this file has no business disturbing those.
        /// </summary>
        private static void RunWithLedgerAt(int gold, Action<LedgerSystem, SaveSystem> body)
        {
            var ledgerGo = new GameObject("__NewGameGoldTest_Ledger");
            var saveGo = new GameObject("__NewGameGoldTest_Save");
            try
            {
                LedgerSystem ledger = ledgerGo.AddComponent<LedgerSystem>();
                ledger.SetStartingGold(gold);
                ledger.Initialize();
                Assert.AreEqual(gold, ledger.Gold, "Test setup failed to put the ledger at its start.");

                SaveSystem save = saveGo.AddComponent<SaveSystem>();
                save.Initialize(ledger, null, null);

                body(ledger, save);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(saveGo);
                UnityEngine.Object.DestroyImmediate(ledgerGo);
            }
        }
    }
}
