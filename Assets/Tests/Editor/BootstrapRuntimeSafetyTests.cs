using FantasyMerchant.Core;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public class BootstrapRuntimeSafetyTests
    {
        [Test]
        public void Awake_WithMissingReferences_AutoCreatesCoreSystems()
        {
            var go = new GameObject("bootstrap-test");
            var bootstrapper = go.AddComponent<GameBootstrapper>();

            bootstrapper.SendMessage("Awake");

            var csv = Object.FindAnyObjectByType<CsvDataLibrary>();
            var time = Object.FindAnyObjectByType<TimeSystem>();
            var save = Object.FindAnyObjectByType<SaveSystem>();

            Assert.IsNotNull(csv);
            Assert.IsNotNull(time);
            Assert.IsNotNull(save);

            Object.DestroyImmediate(csv.gameObject);
            Object.DestroyImmediate(time.gameObject);
            Object.DestroyImmediate(save.gameObject);
            Object.DestroyImmediate(go);
        }
    }
}
