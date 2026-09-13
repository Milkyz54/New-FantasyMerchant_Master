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

        private sealed class HintProbe : MonoBehaviour
        {
        }
    }
}
