using System;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>The hook lives in the project's editor assembly, which test assemblies cannot reference.</summary>
    public sealed class PlayerSaveKeptDuringTestsTests
    {
        private const BindingFlags Hidden = BindingFlags.Static | BindingFlags.NonPublic;
        private const string Kept = "fm.savekept.text";
        private const string KeptNumber = "fm.savekept.number";
        private const string Deleted = "fm.savekept.deleted";
        private const string Added = "fm.savekept.added";

        [TearDown]
        public void TearDown()
        {
            foreach (string key in new[] { Kept, KeptNumber, Deleted, Added })
            {
                PlayerPrefs.DeleteKey(key);
            }

            PlayerPrefs.Save();
        }

        [Test]
        public void WhatTestsChangeAddOrDelete_IsPutBack()
        {
            PlayerPrefs.SetString(Kept, "ของผู้เล่น {\"gold\":5000}");
            PlayerPrefs.SetInt(KeptNumber, 7);
            PlayerPrefs.SetString(Deleted, string.Empty);
            string copy = (string)Hook().GetMethod("Copy", Hidden).Invoke(null, null);

            PlayerPrefs.SetString(Kept, "a test was here");
            PlayerPrefs.SetInt(KeptNumber, 99);
            PlayerPrefs.DeleteKey(Deleted);
            PlayerPrefs.SetInt(Added, 1);
            int changed = (int)Hook().GetMethod("PutBack", Hidden).Invoke(null, new object[] { copy });

            Assert.AreEqual("ของผู้เล่น {\"gold\":5000}", PlayerPrefs.GetString(Kept));
            Assert.AreEqual(7, PlayerPrefs.GetInt(KeptNumber));
            Assert.IsTrue(PlayerPrefs.HasKey(Deleted), "A value a test deleted is still gone.");
            Assert.IsFalse(PlayerPrefs.HasKey(Added), "A value a test added is still there.");
            Assert.AreEqual(4, changed);
        }

        [Test]
        public void ThisVeryRun_IsProtected()
        {
            Assert.IsTrue(File.Exists("Library/PlayerSaveBeforeTests.json"),
                "The player's save was not copied before this run, so it will not be put back after it.");
        }

        [Test]
        public void PreservesTypesUnicodeAndZero_AfterRepeatedRestore()
        {
            const string thai = "fm.savekept.เงิน_🌿_h123";
            try
            {
                PlayerPrefs.SetFloat(thai, 12.375f);
                PlayerPrefs.SetString(Kept, "");
                PlayerPrefs.SetInt(KeptNumber, 0);
                string copy = (string)Hook().GetMethod("Copy", Hidden).Invoke(null, null);
                PlayerPrefs.SetInt(Kept, 0);
                PlayerPrefs.SetString(KeptNumber, "");
                PlayerPrefs.DeleteKey(thai);
                var restore = Hook().GetMethod("PutBack", Hidden);
                Assert.AreEqual(3, restore.Invoke(null, new object[] { copy }));
                Assert.AreEqual("", PlayerPrefs.GetString(Kept, "missing"));
                Assert.AreEqual(0, PlayerPrefs.GetInt(KeptNumber, -1));
                Assert.AreEqual(12.375f, PlayerPrefs.GetFloat(thai, -1));
                Assert.AreEqual(0, restore.Invoke(null, new object[] { copy }));
            }
            finally
            {
                PlayerPrefs.DeleteKey(thai);
            }
        }

        [TestCase("{}")]
        [TestCase("{\"textNames\":[],\"texts\":[],\"numberNames\":[],\"numbers\":[]}")]
        [TestCase("{\"profile\":\"another-editor\",\"textNames\":[],\"texts\":[],\"numberNames\":[],\"numbers\":[],\"floatNames\":[],\"floats\":[]}")]
        public void InvalidOrUntrustedBackup_DoesNotDeleteCurrentSave(string json)
        {
            PlayerPrefs.SetString(Kept, "sentinel");
            var error = Assert.Throws<TargetInvocationException>(() =>
                Hook().GetMethod("PutBack", Hidden).Invoke(null, new object[] { json }));
            Assert.IsInstanceOf<InvalidDataException>(error.InnerException);
            Assert.AreEqual("sentinel", PlayerPrefs.GetString(Kept));
        }

        private static Type Hook()
        {
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type type = assembly.GetType("PlayerSaveKeptDuringTests");
                if (type != null)
                {
                    return type;
                }
            }

            Assert.Fail("PlayerSaveKeptDuringTests is missing from Assets/Editor.");
            return null;
        }
    }
}
