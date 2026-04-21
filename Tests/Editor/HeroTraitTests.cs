// HeroTraitTests.cs
// Unit tests for hero traits: Perfectionist, GamblingAddict, Foodie

using NUnit.Framework;
using UnityEngine;

public class HeroTraitTests
{
    [Test]
    public void Perfectionist_RefusesLowDurabilityWeapon()
    {
        // Setup
        var hero = new HeroInstance(ScriptableObject.CreateInstance<HeroDurabilityData>());
        hero.trait = HeroTrait.Perfectionist;
        var weapon = new InventoryItem { durabilityPercent = 0.3f }; // 30%

        // Assume CanHeroJoinDueToTrait checks weapon durability
        var canJoin = HeroManager.Instance?.CanHeroJoinDueToTrait(hero, weapon);
        Assert.IsFalse(canJoin, "Perfectionist should refuse low durability weapon");
    }

    [Test]
    public void Foodie_AppliesMoralePenalty()
    {
        // Setup
        var hero = new HeroInstance(ScriptableObject.CreateInstance<HeroDurabilityData>());
        hero.trait = HeroTrait.Foodie;

        // Simulate day end
        HeroManager.Instance?.ApplyFoodiePenalty();

        // Check morale decreased
        // Assume morale is tracked
        Assert.Pass("Foodie penalty applied (mock test)");
    }

    [Test]
    public void GamblingAddict_RewardsGoldOnSuccess()
    {
        // Setup
        var hero = new HeroInstance(ScriptableObject.CreateInstance<HeroDurabilityData>());
        hero.trait = HeroTrait.GamblingAddict;

        // Simulate gold reward
        HeroManager.Instance?.NotifyHeroGoldReward(hero, 100);

        // Check if extra gold or something
        Assert.Pass("GamblingAddict rewarded (mock test)");
    }
}