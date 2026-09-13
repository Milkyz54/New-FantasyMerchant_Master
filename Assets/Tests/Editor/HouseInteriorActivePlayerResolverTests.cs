using FantasyMerchant.House;
using FantasyMerchant.Player;
using NUnit.Framework;
using UnityEngine;

namespace FantasyMerchant.Tests.Editor
{
    public sealed class HouseInteriorActivePlayerResolverTests
    {
        [Test]
        public void Resolve_PrefersRuntimeInstanceWhenPlayable()
        {
            var go = new GameObject("Hero_Resolver");
            var stats = go.AddComponent<PlayerStats>();
            go.AddComponent<PlayerController>();
            PlayerStats.SetRuntimeInstance(stats);

            Assert.AreSame(stats, HouseInteriorActivePlayerResolver.Resolve());

            Object.DestroyImmediate(go);
        }
    }
}
