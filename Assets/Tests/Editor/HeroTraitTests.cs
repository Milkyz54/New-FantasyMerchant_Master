using NUnit.Framework;
using UnityEngine;

public class HeroTraitTests
{
    [Test]
    public void CanHeroJoinDueToTrait_NullHero_ReturnsFalse()
    {
        var go = new GameObject("hero_manager_test");
        var manager = go.AddComponent<HeroManager>();
        Assert.IsFalse(manager.CanHeroJoinDueToTrait(null));
        Object.DestroyImmediate(go);
    }

    [Test]
    public void ApplyFoodiePenalty_WithFlag_DoesNotThrow()
    {
        var go = new GameObject("hero_manager_test_foodie");
        var manager = go.AddComponent<HeroManager>();
        Assert.DoesNotThrow(() => manager.ApplyFoodiePenalty(false));
        Object.DestroyImmediate(go);
    }

    [Test]
    public void NotifyHeroGoldReward_NullHero_DoesNotThrow()
    {
        var go = new GameObject("hero_manager_test_reward");
        var manager = go.AddComponent<HeroManager>();
        Assert.DoesNotThrow(() => manager.NotifyHeroGoldReward(null, 100));
        Object.DestroyImmediate(go);
    }
}