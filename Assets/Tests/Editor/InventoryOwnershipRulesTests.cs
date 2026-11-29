using System.Collections.Generic;
using FantasyMerchant.Economy;
using FantasyMerchant.Inventory;
using NUnit.Framework;

namespace FantasyMerchant.Tests.Editor
{
    /// <summary>
    /// §11.2 — the ownership matrix as data. Four separate bugs came from each caller picking a store
    /// for itself and choosing the one the player cannot open; this table is what the gateway asks
    /// instead, so these lock the split rather than leaving it to comments.
    /// </summary>
    public class InventoryOwnershipRulesTests
    {
        [Test]
        public void HeroCarriedThings_LiveInTheBagThePlayerOpens()
        {
            foreach (string category in new[]
                     {
                         "weapon", "armor", "head", "ring", "tool",
                         "food", "food_hp", "food_stamina", "meat", "fish",
                         "mineral", "material", "natural", "mushroom_gift",
                         "crop_harvest"
                     })
            {
                Assert.AreEqual(
                    InventoryOwner.HeroBag,
                    InventoryOwnershipRules.ResolveOwnerForCategory(category),
                    $"'{category}' is carried by the hero, so it belongs in the bag [I] opens.");
            }
        }

        [Test]
        public void BulkProduction_StaysInTheUncappedMainStore()
        {
            foreach (string category in new[]
                     {
                         "seed", "animal_product", "animal_livestock",
                         "animal_feed", "fishing_supply", "wedding"
                     })
            {
                Assert.AreEqual(
                    InventoryOwner.Main,
                    InventoryOwnershipRules.ResolveOwnerForCategory(category),
                    $"'{category}' is bulk stock; the 20-slot bag would reject a harvest.");
            }
        }

        [Test]
        public void BossHearts_GoWhereThePlayerCanSeeThem()
        {
            // Boss Heart's category is special_seed. Plan §11.2 lists it under the main store, but the
            // owner tested and approved it in the hero bag on 2026-11-29 because it has to be visible.
            Assert.AreEqual(
                InventoryOwner.HeroBag,
                InventoryOwnershipRules.ResolveOwnerForCategory("special_seed"));
        }

        [Test]
        public void UnknownCategories_FallBackToTheStoreThatCannotRunOutOfRoom()
        {
            Assert.AreEqual(InventoryOwner.Main, InventoryOwnershipRules.ResolveOwnerForCategory("nonsense"));
            Assert.AreEqual(InventoryOwner.Main, InventoryOwnershipRules.ResolveOwnerForCategory(null));
            Assert.AreEqual(InventoryOwner.Main, InventoryOwnershipRules.ResolveOwnerForCategory("   "));
            Assert.AreEqual(InventoryOwner.Main, InventoryOwnershipRules.FallbackOwner);
        }

        [Test]
        public void CategoryMatching_IgnoresCaseAndPadding()
        {
            Assert.AreEqual(InventoryOwner.HeroBag, InventoryOwnershipRules.ResolveOwnerForCategory("WEAPON"));
            Assert.AreEqual(InventoryOwner.HeroBag, InventoryOwnershipRules.ResolveOwnerForCategory(" Food "));
            Assert.AreEqual(InventoryOwner.Main, InventoryOwnershipRules.ResolveOwnerForCategory("Seed"));
        }

        [Test]
        public void NoCategoryIsClaimedByBothStores()
        {
            string[] known = InventoryOwnershipRules.GetKnownCategories();
            var seen = new HashSet<string>();

            foreach (string category in known)
            {
                Assert.IsTrue(
                    seen.Add(category.ToLowerInvariant()),
                    $"'{category}' is listed twice; ownership must be unambiguous.");
            }
        }

        [Test]
        public void EveryCategoryInItemDb_HasAnOwnerOnPurpose()
        {
            ItemDatabase.EnsureLoaded();
            string[] known = InventoryOwnershipRules.GetKnownCategories();
            var knownSet = new HashSet<string>();
            foreach (string c in known)
            {
                knownSet.Add(c.ToLowerInvariant());
            }

            // The 24 categories present in ItemDB.json. A new one appearing here without a home would
            // silently fall back to the main store, which is exactly the drift this table prevents.
            foreach (string category in new[]
                     {
                         "food", "weapon", "farm_decoration", "armor", "ring", "tool",
                         "crop_harvest", "seed", "fish", "mineral", "head", "natural",
                         "food_hp", "material", "animal_product", "fishing_supply",
                         "mushroom_gift", "special_seed", "food_stamina", "animal_livestock",
                         "wedding", "animal_feed", "meat", "npc_only"
                     })
            {
                Assert.IsTrue(
                    knownSet.Contains(category),
                    $"'{category}' exists in ItemDB but no ownership row claims it.");
            }
        }

        [Test]
        public void FieldPickups_AlwaysGoToTheBagTheHeroIsCarrying()
        {
            // Ownership has two axes. A crop in the barn belongs to the main store, but the same crop
            // looted mid-run belongs to the bag the player can open right then (§11.2 travelling row).
            // Routing pickups by category alone would put some of them back out of sight, which is
            // the bug the gateway exists to prevent.
            Assert.AreEqual(InventoryOwner.HeroBag, InventoryOwnershipRules.ResolveOwnerForFieldPickup());
        }

        [Test]
        public void Furniture_LivesInItsOwnStore()
        {
            // HouseDecorationSystem keeps its own inventory and its own save; furniture is seen and
            // placed from the decoration UI, never from the hero bag. Plan line 22 says three stores.
            Assert.AreEqual(
                InventoryOwner.HouseDecoration,
                InventoryOwnershipRules.ResolveOwnerForCategory("farm_decoration"));
        }

        [Test]
        public void FieldPickupRule_IsByContext_NotCategory()
        {
            Assert.AreEqual(
                InventoryOwner.Main,
                InventoryOwnershipRules.ResolveOwnerForCategory("animal_product"),
                "Barn produce is added straight to the main store by AnimalFarmSystem...");

            Assert.AreEqual(
                InventoryOwner.HeroBag,
                InventoryOwnershipRules.ResolveOwnerForFieldPickup(),
                "...but anything picked up in the field goes in the bag, so the player sees it.");
        }

        [Test]
        public void ShopPurchases_AlwaysGoToTheBagTheBuyerIsCarrying()
        {
            // Every sale runs through NpcShopSystem:58 into the active hero bag, whatever the item's
            // category. The owner saw it in play on 2026-11-29: Basic Bait (fishing_supply), Flower
            // Feed (animal_feed) and an Axe (tool) all landed in the bag after being bought.
            Assert.AreEqual(InventoryOwner.HeroBag, InventoryOwnershipRules.ResolveOwnerForShopPurchase());
        }

        [Test]
        public void TwoPathCategories_AreOwnedInBulkButBoughtIntoTheBag()
        {
            // These are the categories that reach the player through both stores. A migration that
            // read the category row alone would move the bought copy out of the bag the player is
            // looking at, so the row and the context rule have to disagree out loud.
            foreach (string category in new[] { "animal_feed", "seed", "fishing_supply", "wedding" })
            {
                Assert.AreEqual(
                    InventoryOwner.Main,
                    InventoryOwnershipRules.ResolveOwnerForCategory(category),
                    $"'{category}' is bulk stock...");

                Assert.AreEqual(
                    InventoryOwner.HeroBag,
                    InventoryOwnershipRules.ResolveOwnerForShopPurchase(),
                    $"...but a bought '{category}' is in the buyer's bag, so consumers must ask both stores.");
            }
        }

        [Test]
        public void RequestValidation_RejectsBlanksAndNonPositiveAmounts()
        {
            Assert.IsFalse(InventoryOwnershipRules.IsValidRequest(null, 1));
            Assert.IsFalse(InventoryOwnershipRules.IsValidRequest("  ", 1));
            Assert.IsFalse(InventoryOwnershipRules.IsValidRequest("Milk", 0));
            Assert.IsFalse(InventoryOwnershipRules.IsValidRequest("Milk", -3));
            Assert.IsTrue(InventoryOwnershipRules.IsValidRequest("Milk", 1));
        }
    }
}
