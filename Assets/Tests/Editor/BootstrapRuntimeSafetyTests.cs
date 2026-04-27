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

            var csv = GameObject.Find("CsvDataLibrary")?.GetComponent<CsvDataLibrary>();
            var time = GameObject.Find("TimeSystem")?.GetComponent<TimeSystem>();
            var save = GameObject.Find("SaveSystem")?.GetComponent<SaveSystem>();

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
