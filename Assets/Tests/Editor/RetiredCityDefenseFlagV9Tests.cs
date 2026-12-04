using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// V9 C11 — guards a retired flag rather than a feature.
    ///
    /// <para><c>assignedToCityDefense</c> is left over from the multi-hero design. The owner ruled on
    /// 2026-12-04 that defending the city means the player goes and fights the raid boss, so there is
    /// no garrison and no passive damage reduction. The flag stays only so old saves round-trip.</para>
    ///
    /// <para>Comments alone were not enough: this was read as outstanding work once, and a whole
    /// feature was written against the plan's §8.5 garrison formula before the design was checked.
    /// These tests fail the moment somebody wires it up again, pointing at the decision instead of
    /// letting them discover it after the code is written.</para>
    ///
    /// <para>Nothing here touches HeroRosterSystem, which is a locked file — it is checked from the
    /// outside, by reading sources, so the guard costs that file nothing.</para>
    /// </summary>
    public class RetiredCityDefenseFlagV9Tests
    {
        private const string Decision =
            "Owner ruling 2026-12-04: defending the city means fighting the raid boss in person. "
            + "If that has changed, update C11 in "
            + "Doc/Documentation/World_Navigation_Collision_Integration_Checkpoints.md first, "
            + "then this test - do not quietly re-wire the flag.";

        /// <summary>Every file allowed to mention the flag, and why it is allowed to.</summary>
        private static readonly string[] FilesAllowedToMentionTheFlag =
        {
            "Assets/Scripts/Core/GameSaveFile.cs",      // save round-trip for old files
            "Assets/Scripts/Hero/HeroInstanceState.cs", // the field itself
            "Assets/Scripts/Hero/HeroRosterSystem.cs",  // locked; sets and lists it
            "Assets/Scripts/UI/HeroSwapPanel.cs"        // one inert label
        };

        [Test]
        public void TheFlagIsNotReadByAnyNewCode()
        {
            List<string> found = SourceFilesContaining("assignedToCityDefense");

            CollectionAssert.AreEqual(
                FilesAllowedToMentionTheFlag.OrderBy(p => p, StringComparer.Ordinal).ToList(),
                found,
                "A file started using the retired city-defense flag.\n" + Decision);
        }

        /// <summary>
        /// The roster still offers GetCityDefenseHeroes. It is the single most inviting thing in the
        /// codebase for this mistake, so its use is pinned: the roster declares it, and tests may
        /// call it. Gameplay may not.
        ///
        /// <para>Matches the call form, with the bracket, rather than the bare name — a comment
        /// warning the next reader off this method should not be the thing that fails the test. The
        /// first version did exactly that, on a comment in HeroManagementPanel.</para>
        /// </summary>
        [Test]
        public void TheRosterLookupStillHasNoGameplayConsumer()
        {
            List<string> found = SourceFilesContaining("GetCityDefenseHeroes(");

            CollectionAssert.AreEqual(
                new List<string> { "Assets/Scripts/Hero/HeroRosterSystem.cs" },
                found,
                "Something outside the roster started reading the city-defense assignment.\n" + Decision);
        }

        /// <summary>
        /// The reason the flag can never be true while playing: no button reaches the method that
        /// sets it. A scene or prefab can wire a UnityEvent from the inspector without any code
        /// change, which a source search would miss entirely — so the assets are searched too.
        /// </summary>
        [Test]
        public void NoSceneOrPrefabWiresTheAssignmentButton()
        {
            List<string> wired = AssetFilesContaining("SetCityDefense");

            CollectionAssert.IsEmpty(
                wired,
                "A scene or prefab now calls SetCityDefense, so the retired flag can be set while "
                + "playing.\n" + Decision);
        }

        /// <summary>A retirement nobody can find is a retirement that gets undone.</summary>
        [Test]
        public void TheDecisionIsWrittenDownWhereSomeoneWillLook()
        {
            const string doc = "Doc/Documentation/World_Navigation_Collision_Integration_Checkpoints.md";

            Assert.IsTrue(File.Exists(doc), doc + " is missing; the C11 decision has nowhere to live.");

            string text = File.ReadAllText(doc);
            StringAssert.Contains("C11", text);
            StringAssert.Contains("assignedToCityDefense", text,
                "The C11 section must name the flag, so searching for the flag finds the decision.");
        }

        private static List<string> SourceFilesContaining(string needle)
        {
            return Directory
                .GetFiles("Assets/Scripts", "*.cs", SearchOption.AllDirectories)
                .Where(path => File.ReadAllText(path).Contains(needle))
                .Select(Normalize)
                .OrderBy(path => path, StringComparer.Ordinal)
                .ToList();
        }

        private static List<string> AssetFilesContaining(string needle)
        {
            var results = new List<string>();
            foreach (string pattern in new[] { "*.unity", "*.prefab" })
            {
                results.AddRange(Directory
                    .GetFiles("Assets", pattern, SearchOption.AllDirectories)
                    .Where(path => File.ReadAllText(path).Contains(needle))
                    .Select(Normalize));
            }

            results.Sort(StringComparer.Ordinal);
            return results;
        }

        private static string Normalize(string path)
        {
            return path.Replace(Path.DirectorySeparatorChar, '/');
        }
    }
}
