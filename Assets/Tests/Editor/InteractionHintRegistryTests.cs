using FantasyMerchant.UI;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class InteractionHintRegistryTests
    {
        private GameObject host;

        [TearDown]
        public void TearDown()
        {
            InteractionHintRegistry.ClearForTests();
            if (host != null)
            {
                Object.DestroyImmediate(host);
            }
        }

        [Test]
        public void TryGetBest_PicksHigherPriorityCloser()
        {
            host = new GameObject("HintTestHost");
            var near = new GameObject("Near");
            near.transform.SetParent(host.transform);
            near.transform.localPosition = new Vector3(1f, 0f, 0f);
            var far = new GameObject("Far");
            far.transform.SetParent(host.transform);
            far.transform.localPosition = new Vector3(3f, 0f, 0f);

            var nearMb = near.AddComponent<HintProbe>();
            var farMb = far.AddComponent<HintProbe>();
            InteractionHintRegistry.Register(nearMb, near.transform, () => true, 10, "E", "Near");
            InteractionHintRegistry.Register(farMb, far.transform, () => true, 5, "E", "Far");

            bool ok = InteractionHintRegistry.TryGetBest(Vector3.zero, 10f, out InteractionHintRegistry.HintSnapshot snap);

            Assert.IsTrue(ok);
            Assert.AreEqual("Near", snap.Label);
        }

        /// <summary>F gives a present, opens the wedding shop and casts a line. It also eats a loaf of bread, but not at the same time.</summary>
        [Test]
        public void Offers_OnlyTheKeysThatDoSomethingHereAndNow()
        {
            Assert.IsFalse(InteractionHintRegistry.Offers("F"));
            host = new GameObject("HintTestHost");
            var neighbour = host.AddComponent<HintProbe>();
            bool near = true;
            InteractionHintRegistry.Register(neighbour, host.transform, () => near, 50, "F", "Give gift");
            Assert.IsTrue(InteractionHintRegistry.Offers("F"));
            Assert.IsFalse(InteractionHintRegistry.Offers("E"));
            near = false;
            Assert.IsFalse(InteractionHintRegistry.Offers("F"), "the neighbour is far away");
            near = true;
            host.SetActive(false);
            Assert.IsFalse(InteractionHintRegistry.Offers("F"), "the neighbour is not there");
        }

        private sealed class HintProbe : MonoBehaviour
        {
        }
    }
}
