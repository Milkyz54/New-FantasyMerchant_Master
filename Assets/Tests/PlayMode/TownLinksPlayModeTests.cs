#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using FantasyMerchant.City;
using FantasyMerchant.Combat.Dungeon;
using FantasyMerchant.Core;
using FantasyMerchant.Economy;
using FantasyMerchant.Environment;
using FantasyMerchant.Hero;
using FantasyMerchant.Inventory;
using FantasyMerchant.Map;
using FantasyMerchant.Pearlmere;
using FantasyMerchant.Player;
using FantasyMerchant.Plumhollow;
using FantasyMerchant.Sea;
using FantasyMerchant.Story;
using FantasyMerchant.UI;
using FantasyMerchant.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace FantasyMerchant.Tests.PlayMode
{
    /// <summary>The towns beyond the city know who walks in them and what the sky does: heroes are swapped there, and the weather of the calendar is felt.</summary>
    public sealed class TownLinksPlayModeTests
    {
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private const string First = "HR000", Second = "HR001", Fruit = "Apple";
        private static readonly string[] Seven = { "HR000", "HR001", "HR002", "HR003", "HR004", "HR005", "HR006" };
        private readonly PearlmerePlayModeTests host = new();

        private object Call(string name, params object[] with) => typeof(PearlmerePlayModeTests).GetMethod(name, Any).Invoke(host, with);

        [UnityTearDown]
        public IEnumerator Home()
        {
            HeroSwapCooldownBridge.ClearCooldown();
            if (foe) Object.Destroy(foe.gameObject);
            if (HeroUnlockStateSystem.Instance) HeroUnlockStateSystem.Instance.ApplyUnlockedHeroIds(new[] { First }, First);
            if (BuildingSystem.Instance) BuildingSystem.Instance.RestorePlacementsFromSave(Array.Empty<PlacedBuildingSnapshot>());
            yield return new WaitForSecondsRealtime(.6f);       // what the second hero added to the health goes again
            yield return Call("Leave");
        }

        private static int InTheBag() => HeroInventorySystem.Instance.CountItem(NpcShopHeroBagSellBridge.ResolveActiveHeroId(), Fruit);

        private static string Figure() => PlayerStats.Instance.GetComponentInChildren<WorldArtSkin>().Id;

        /// <summary>The page opens, its button is pressed, another hero comes, and the figure, the bag and the health are theirs.</summary>
        private static IEnumerator Swap(string where)
        {
            var heroes = HeroUnlockStateSystem.Instance;
            var bags = HeroInventorySystem.Instance;
            heroes.ApplyUnlockedHeroIds(new[] { First, Second }, First);
            HeroSwapCooldownBridge.ClearCooldown();
            yield return new WaitForSecondsRealtime(.8f);       // the health is looked at four times a second
            Assert.AreEqual(WorldArtCatalog.Hero(First), Figure(), where);
            Assert.IsTrue(bags.TryAddItem(First, Fruit, 3));
            int had = InTheBag();
            float health = PlayerStats.Instance.MaxHp;
            yield return Press(Second, where);
            HeroActiveSwapPanel.Instance.ClosePanel();
            yield return new WaitForSecondsRealtime(.8f);
            Assert.AreEqual(WorldArtCatalog.Hero(Second), Figure(), where + ": the old figure still stands there");
            Assert.AreEqual(Second, NpcShopHeroBagSellBridge.ResolveActiveHeroId(), where);
            Assert.AreEqual(had - 3, InTheBag(), where + ": the shops look into the wrong bag");
            Assert.AreEqual(health + Extra(Second) - Extra(First), PlayerStats.Instance.MaxHp, where + ": the health is not theirs");
            Debug.Log($"LINK {where}: swapped, figure {Figure()}, health {health} -> {PlayerStats.Instance.MaxHp}");
        }

        /// <summary>The button of the heroes' page, for one of them; the page stays open.</summary>
        private static IEnumerator Press(string id, string where, bool open = false)
        {
            if (open) HeroActiveSwapPanel.Instance.OpenPanel();
            else Assert.IsTrue(HeroSwapUnifiedOpenBridge.TryOpenProgressionHeroPanel(), where + ": the heroes' page stays shut");
            yield return null;
            HeroActiveSwapPanel page = HeroActiveSwapPanel.Instance;
            Assert.IsTrue(page.IsPanelOpen, where);
            page.Choose(id);
            yield return null;
            Button act = page.GetComponentsInChildren<Button>().Single(b => b.name == "Act");
            Assert.IsTrue(act.interactable, where + ": the button cannot be pressed");
            act.onClick.Invoke();
            yield return null;
        }

        private SimpleEnemy foe;

        private static T Field<T>(object of, string name) => of is Type type ? (T)type.GetField(name, Any).GetValue(null) : (T)of.GetType().GetField(name, Any).GetValue(of);

        private static void Field(object of, string name, object to) => of.GetType().GetField(name, Any).SetValue(of, to);

        /// <summary>A seed after which the first roll is a critical one for the Assassin, or is not.</summary>
        private static int Seed(bool lucky)
        {
            for (int seed = 1; ; seed++)
            {
                UnityEngine.Random.InitState(seed);
                float roll = UnityEngine.Random.value;
                if (lucky ? roll < .2f : roll > .5f) return seed;
            }
        }

        /// <summary>
        /// All seven take their turn through the heroes' page, and what each of them can do is tried out on the spot: a wound, a real blow with the real
        /// button's method at a monster that is put there for the test (none live in these towns), and what the shops ask.
        /// </summary>
        private IEnumerator Gifts(string where)
        {
            var heroes = HeroUnlockStateSystem.Instance;
            heroes.ApplyUnlockedHeroIds(Seven, First);
            yield return new WaitForSecondsRealtime(.8f);
            foreach (string id in Seven)
            {
                if (id != First)
                {
                    HeroSwapCooldownBridge.ClearCooldown();
                    yield return Press(id, where + " " + id);
                    HeroActiveSwapPanel.Instance.ClosePanel();
                    yield return new WaitForSecondsRealtime(.8f);
                }
                PlayerStats stats = PlayerStats.Instance;
                Assert.AreEqual(id, HeroStatsAndRingsRules.ActiveId, where);
                Assert.AreEqual(WorldArtCatalog.Hero(id), Figure(), where + " " + id);
                Assert.AreEqual(100 + Extra(id) - Extra(First), stats.MaxHp, where + " " + id + ": the health");
                Assert.AreEqual(id == First ? 95 : 100, HeroStatsAndRingsRules.ApplyShopDiscount(100), where + " " + id + ": what the shops ask");

                stats.Heal(9999);
                int full = stats.CurrentHp;
                stats.TakeDamage(20, false);
                int lost = full - stats.CurrentHp;
                Assert.AreEqual(id == "HR001" ? 18 : 20, lost, where + " " + id + ": the wound");

                var hands = stats.GetComponent<PlayerController>();               // the blow of Space and the left click, in every scene
                foe = Object.Instantiate(Resources.Load<GameObject>("Prefabs/Enemies/BasicEnemy"), stats.transform.position + (Vector3)hands.FacingDir * .5f, Quaternion.identity).GetComponent<SimpleEnemy>();
                foe.ApplyHpMultiplier(1000f);
                Field(foe, "_lastAttackTime", Time.time + 9999f);                       // it only stands there
                yield return new WaitForFixedUpdate();
                yield return null;
                float Blow(bool lucky)
                {
                    Field(hands, "nextSwing", 0f);
                    float before = foe.RemainingHp;
                    UnityEngine.Random.InitState(Seed(lucky));
                    typeof(PlayerController).GetMethod("TryAttack", Any).Invoke(hands, null);
                    return before - foe.RemainingHp;
                }
                float plain = stats.Attack;
                int wounded = stats.CurrentHp;
                float struck = Blow(false), wait = Field<float>(hands, "nextSwing") - Time.time;
                int healed = stats.CurrentHp - wounded;
                Assert.Greater(plain, 0f);
                Assert.AreEqual(plain * (id == "HR003" ? 1.15f : 1f), struck, .01f, where + " " + id + ": the blow");
                Assert.AreEqual(id == "HR002" ? .32f : .4f, wait, .001f, where + " " + id + ": the pause after it");
                int heals = id == "HR004" ? Mathf.RoundToInt(stats.MaxHp * .05f) : id == "HR006" ? Mathf.Max(1, Mathf.FloorToInt(struck * .05f)) : 0;
                Assert.AreEqual(heals, healed, where + " " + id + ": what the blow heals");
                float critical = Blow(true);
                Assert.AreEqual(struck * (id == "HR005" ? 1.5f : 1f), critical, .01f, where + " " + id + ": the lucky blow");
                if (id == "HR004") Assert.AreEqual(wounded + heals, stats.CurrentHp, where + ": the Paladin heals again at once");
                float burning = foe.RemainingHp;
                if (id is "HR000" or "HR006") yield return new WaitForSeconds(2.3f);
                float burnt = burning - foe.RemainingHp;
                Assert.AreEqual(id == "HR006" ? struck * .2f : 0f, burnt, .02f, where + " " + id + ": the fire");
                Object.Destroy(foe.gameObject);               // nobody changes places in a fight
                yield return null;
                Debug.Log($"LINK {where} gift {id} {WorldArtCatalog.Hero(id)}: health {stats.MaxHp}, wound of 20 takes {lost}, blow {struck:0.##} of {plain:0.##}, lucky {critical:0.##}, pause {wait:0.###}, heals {healed}, burns {burnt:0.##}, shops ask {HeroStatsAndRingsRules.ApplyShopDiscount(100)} of 100");
            }
            heroes.ApplyUnlockedHeroIds(Seven, First);
            HeroSwapCooldownBridge.ClearCooldown();
            yield return new WaitForSecondsRealtime(.8f);
        }

        /// <summary>These houses stand in the city, and its pages have counted them.</summary>
        private static IEnumerator Houses(params string[] ids)
        {
            BuildingSystem.Instance.RestorePlacementsFromSave(ids.Select((id, i) => new PlacedBuildingSnapshot { instanceGuid = "links-" + i, buildingId = id, placementSceneName = "Main", worldX = 400f + i * 4f }).ToArray());
            for (int i = 0; i < 3; i++) yield return null;
            Assert.AreEqual(ids.Length, BuildingSystem.Instance.GetPlacedBuildings().Count);
            Debug.Log($"LINK city of {string.Join(" ", ids)}: happiness {CityRepute.Happiness}, carbon {CityRepute.Carbon}, factor {CityRepute.Factor}, \"{CityRepute.News("  ")}\"");
        }

        private static int Extra(string id)
        {
            HeroRosterEntryJson[] all = HeroProgressionDataCatalog.HeroRoster.heroes;
            return HeroStatsAndRingsRules.HpExtra(Array.Find(all, h => h.id == id), Array.Find(all, h => h.id == HeroStatsAndRingsRules.BaselineHeroId));
        }

        /// <summary>Whoever was swapped in over there still walks here, with the same health.</summary>
        private IEnumerator Back(string where, string spot, Vector2 at)
        {
            float health = PlayerStats.Instance.MaxHp;
            string there = SceneManager.GetActiveScene().name;
            if (spot == null) ZoneSceneTeleport.LoadSceneWithSpawn("LakeZone", at);
            else yield return Call("Use", spot, at);
            float until = Time.realtimeSinceStartup + 60f;
            if (spot != null)
            {
                yield return OnTheWagon(First, Second);
                while (HeroSwapContextRules.IsRiding() && Time.realtimeSinceStartup < until) yield return null;
            }
            while (!(SceneManager.GetActiveScene().name != there && !SceneCurtain.Covers && PlayerStats.Instance) && Time.realtimeSinceStartup < until) yield return null;
            yield return new WaitForSecondsRealtime(1f);
            Assert.AreNotEqual(there, SceneManager.GetActiveScene().name, where);
            Assert.AreEqual(WorldArtCatalog.Hero(Second), Figure(), "the hero from " + where + " stayed behind");
            Assert.AreEqual(health, PlayerStats.Instance.MaxHp, "the way back from " + where + " changes the health");
            Debug.Log($"LINK back from {where} to {SceneManager.GetActiveScene().name}: figure {Figure()}, health {PlayerStats.Instance.MaxHp}");
        }

        /// <summary>On Nightpaw's wagon the heroes' page does not open. Had it been open before, its button says why not. Whoever is out sits on the wagon.</summary>
        private static IEnumerator OnTheWagon(string other, string sits)
        {
            float until = Time.realtimeSinceStartup + 40f;
            while (!(HeroSwapContextRules.IsRiding() && !SceneCurtain.Covers && GameObject.Find("Skip")) && Time.realtimeSinceStartup < until) yield return null;
            Assert.IsTrue(HeroSwapContextRules.IsRiding(), "no ride");
            HeroSwapCooldownBridge.ClearCooldown();
            Assert.IsFalse(HeroSwapUnifiedOpenBridge.TryOpenProgressionHeroPanel(), "the heroes' page opens on the wagon");
            yield return Press(other, "the wagon", true);
            Assert.AreEqual(sits, HeroStatsAndRingsRules.ActiveId, "the heroes change places on the wagon");
            Assert.IsTrue(HeroActiveSwapPanel.Instance.GetComponentsInChildren<Text>().Any(t => t.text == "Wait until the wagon stops."), "nobody says why");
            Assert.AreEqual(HeroSwapFailReason.Riding, HeroSwapSystem.TrySwap(other).reason);
            HeroActiveSwapPanel.Instance.ClosePanel();
            var ride = Object.FindFirstObjectByType<FarlightScene>();
            var rider = ride.GetComponentsInChildren<Image>(true).Where(i => i.name == "Rider" && i.sprite).ToArray();
            Assert.IsNotEmpty(rider);
            foreach (var one in rider) Assert.AreSame(WorldArt.Get(WorldArtCatalog.Hero(sits)), one.sprite, "somebody else sits on the wagon");
            yield return new WaitForSecondsRealtime(1.2f);
            if (HeroSwapContextRules.IsRiding()) yield return DebtJourneyTests.Picture("LinkWagon" + sits, ride.GetComponent<Canvas>());
            Debug.Log($"LINK wagon: {sits} sits on it, {other} may not come");
        }

        /// <summary>How fast one walks out of doors under this sky.</summary>
        private static IEnumerator Under(WeatherType sky, System.Action<float, float> felt)
        {
            WeatherSystem.DebugForceWeatherGlobally(sky);
            yield return new WaitForSecondsRealtime(1.5f);
            felt(WeatherOutdoorEffectBridge.GetSpeedMultiplier(), DailyCycleSystem.Instance.GetMarketMultiplier());
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator InPlumhollow_HeroesSwap_TheSkyIsFelt_AndBaoWeighsTheMarket()
        {
            yield return Call("Begin", WeatherType.Sunny, 15);
            FarlightVisit visit = DebtSaveBridge.Current(Object.FindFirstObjectByType<SaveSystem>()).Visit;
            typeof(FarlightVisit).GetMethod("Board", Any).Invoke(visit, new object[] { 14, 1 });
            float until = Time.realtimeSinceStartup + 60f;
            while (!(PlumTown.Live && SeaNow.Free) && Time.realtimeSinceStartup < until) yield return null;
            Assert.IsTrue(PlumTown.Live);
            yield return Gifts("Plumhollow");
            yield return Swap("Plumhollow");
            float dry = 0f, wet = 0f, market = 0f, marketWet = 0f;
            yield return Under(WeatherType.Sunny, (walk, price) => (dry, market) = (walk, price));
            int quote = visit.Quote(0, 1);
            yield return Under(WeatherType.HeavyRain, (walk, price) => (wet, marketWet) = (walk, price));
            int quoteWet = visit.Quote(0, 1);
            Debug.Log($"LINK Plumhollow: walk {dry} -> {wet}, market {market} -> {marketWet}, Bao pays {quote} -> {quoteWet}, purse {visit.Purse}");
            Assert.Less(wet, dry, "heavy rain slows nobody down");
            Assert.AreNotEqual(market, marketWet);
            Assert.Greater(quote, 0);
            yield return Back("Plumhollow", "ToMarket", PlumMap.Wagon - WorldBodies.HeroFeet);
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator InPearlmere_HeroesSwap_AndTheSkyAboveIsFelt()
        {
            yield return Call("Down", "city", PearlMap.Painted.center, WeatherType.Sunny, 16, null);
            yield return Gifts("Pearlmere");
            yield return Swap("Pearlmere");
            Assert.AreEqual(0, PearlMarket.Count(Fruit), "the counter looks into the wrong bag");
            Assert.Less(PearlRules.Light(SkyKind.Storm), PearlRules.Light(SkyKind.Sunny));
            Assert.Greater(PearlRules.Noodles(SkyKind.Storm), PearlRules.Noodles(SkyKind.Sunny));
            Debug.Log($"LINK Pearlmere: light {PearlRules.Light(SkyKind.Sunny)} -> {PearlRules.Light(SkyKind.Storm)}, people {PearlRules.Crowd(SkyKind.Sunny, 16f)} -> {PearlRules.Crowd(SkyKind.Storm, 16f)}, purse by electricity {PearlRules.Purse(0)} -> {PearlRules.Purse(3)}");
            yield return Back("Pearlmere", null, new Vector2(2f, -12f));
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator AtTheLake_WhereTheJournalIsRead_HeroesSwap_AndTheSkyIsFelt()
        {
            yield return Call("Begin", WeatherType.Sunny, 15);
            ZoneSceneTeleport.LoadSceneWithSpawn("LakeZone", new Vector2(2f, -12f));
            float until = Time.realtimeSinceStartup + 60f;
            while (!(SceneManager.GetActiveScene().name == "LakeZone" && !SceneCurtain.Covers && Object.FindFirstObjectByType<DebtOpening>()) && Time.realtimeSinceStartup < until) yield return null;
            Assert.IsTrue(Object.FindFirstObjectByType<DebtOpening>(), "no journal at the lake");
            yield return Gifts("the lake");
            yield return Swap("the lake");
            float dry = 0f, wet = 0f;
            yield return Under(WeatherType.Sunny, (walk, _) => dry = walk);
            yield return Under(WeatherType.HeavyRain, (walk, _) => wet = walk);
            Assert.Less(wet, dry);
        }

        // ---- what the towns have heard of the city ---------------------------------------------------------------------------------------

        private static readonly string[] Nothing = { }, Happy = { "RD003" }, Foul = { "PR002", "PR002" }, Smoky = { "PR002" };

        private static LedgerSystem Ledger => Object.FindFirstObjectByType<LedgerSystem>(FindObjectsInactive.Include);

        private static void Click(string name)
        {
            Button one = Object.FindObjectsByType<Button>(FindObjectsSortMode.None).Single(b => b.name == name && b.isActiveAndEnabled);
            Assert.IsTrue(one.IsInteractable(), name);
            one.onClick.Invoke();
        }

        private static IEnumerator Until(Func<bool> done, string what)
        {
            float until = Time.realtimeSinceStartup + 60f;
            while (!done() && Time.realtimeSinceStartup < until) yield return null;
            Assert.IsTrue(done(), what);
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator InPlumhollow_ThePriceThePurseAndTheStreets_KnowTheCity()
        {
            yield return Call("Begin", WeatherType.Sunny, 15);
            FarlightVisit visit = DebtSaveBridge.Current(Object.FindFirstObjectByType<SaveSystem>()).Visit;
            var board = typeof(FarlightVisit).GetMethod("Board", Any);
            int strollers = PlumFolk.All.Count(p => p.Goes);
            foreach (var (name, houses, factor, people) in new[] { ("Clean", Nothing, 1f, strollers), ("Foul", Foul, .81f, 5) })
            {
                yield return Houses(houses);
                Assert.AreEqual(factor, CityRepute.Factor, .0001f);
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(new FarlightVisit()), visit);       // as if it were the first time
                board.Invoke(visit, new object[] { 14, 1 });
                Assert.AreEqual(Mathf.RoundToInt(Budget() * CityRepute.Factor), visit.Purse, name + ": the purse");
                if (!PlumTown.Live) yield return Until(() => PlumTown.Live && SeaNow.Free, "Plumhollow");
                else
                {
                    PlumTown old = PlumTown.Live;
                    ZoneSceneTeleport.LoadSceneWithSpawn("Plumhollow", PlumMap.Landing);
                    yield return Until(() => PlumTown.Live && PlumTown.Live != old && SeaNow.Free && !SceneCurtain.Covers, "Plumhollow again");
                }
                yield return Under(WeatherType.Sunny, (_, _) => { });
                int out_ = PlumFolk.All.Count(p => p.Goes && PlumTown.Live.Who(p.Id));
                Assert.AreEqual(people, out_, name + ": people in the streets");
                Assert.IsTrue(PlumFolk.All.Where(p => !p.Goes).All(p => PlumTown.Live.Who(p.Id)), name + ": a shop without its keeper");
                Assert.AreEqual(name == "Clean", PlumTown.Live.Smog == Color.white, name + ": the air");
                PlayerStats.Instance.transform.position = PlumMap.SouthBridge + new Vector2(0f, 1f);
                yield return new WaitForSecondsRealtime(1.5f);
                DebtJourneyTests.CaptureWorld("LinkPlum" + name);

                float market = DailyCycleSystem.Instance.GetMarketMultiplier();
                string what = visit.Request(0);
                int price = visit.Quote(0, 1), plain = ItemDatabase.GetSuggestedSellPrice(what) * 3 / 2;
                Assert.AreEqual(plain * market * factor, price, 1f, name + ": what Bao pays");
                Assert.IsTrue(InventorySystem.Instance ? HeroInventorySystem.Instance.TryAddItem(First, what, 2) : false);
                TownFolk bao = PlumTown.Live.Who("bao");
                PlumTown.Live.Bring((Vector2)bao.Spot.transform.position + Vector2.down * .85f);
                yield return Until(() => bao.Spot.Near && SeaNow.Free, "Old Bao");
                Call("PressE", "Folk_bao");
                yield return null;
                Text budget = Object.FindObjectsByType<Text>(FindObjectsSortMode.None).Single(t => t.name == "Budget");
                string news = CityRepute.News("    ");
                Assert.AreEqual(name == "Clean" ? "" : "Amberlake    Riot -10%    Crisis -10%", news);
                StringAssert.EndsWith(news.Length > 0 ? news : " G", budget.text);
                yield return DebtJourneyTests.Picture("LinkBao" + name);
                int gold = Ledger.Gold, today = MerchantExpSaleBridge.SaleGoldToday, exp = MerchantProgressionSystem.Instance.GetTotalExp(), purse = visit.Purse;
                Click("Sell0");
                Click("ConfirmSale");
                yield return null;
                Click("Sell0");
                Click("ConfirmSale");
                yield return null;
                Assert.AreEqual((gold + 2 * price, purse - 2 * price, today + 2 * price), (Ledger.Gold, visit.Purse, MerchantExpSaleBridge.SaleGoldToday), name);
                Assert.Greater(MerchantProgressionSystem.Instance.GetTotalExp(), exp, "no merchant experience for what Bao buys");
                Debug.Log($"LINK Plumhollow {name}: {what} {plain} x market {market} x city {factor} = {price}, purse {purse}, {out_} of {strollers} strollers out, experience {exp} -> {MerchantProgressionSystem.Instance.GetTotalExp()}, \"{budget.text}\"");
                Click("Square");
                Click("Exit");
                yield return null;
            }

            int Budget() => Field<int[]>(typeof(FarlightVisit), "Budgets")[1];
        }

        [UnityTest, Timeout(300000)]
        public IEnumerator InPearlmere_ThePriceThePurseAndTheStreets_KnowTheCity_AndTheMerchantPaysLess()
        {
            yield return Call("Down", "r3_door", PearlMap.Painted.center, WeatherType.Sunny, 16, null);
            int most = PearlRules.Crowd(SkyKind.Sunny, 16f);
            foreach (var (name, houses, factor, news) in new[] { ("Clean", Nothing, 1f, ""), ("Happy", Happy, 1.1f, "Amberlake\nHappy +10%"), ("Smoky", Smoky, .855f, "Amberlake\nRiot -10%\nPolluted -5%"), ("Foul", Foul, .81f, "Amberlake\nRiot -10%\nCrisis -10%") })
            {
                yield return Houses(houses);
                Assert.AreEqual(factor, CityRepute.Factor, .0001f);
                PearlCity old = PearlCity.Live;
                ZoneSceneTeleport.LoadSceneWithSpawn(PearlCity.Scene, PearlMap.Painted.center);
                yield return Until(() => PearlCity.Live && PearlCity.Live != old && SeaNow.Free && !SceneCurtain.Covers, "Pearlmere again");
                yield return new WaitForSecondsRealtime(1.2f);
                int out_ = PearlCity.Live.Everybody.Count(one => one.Id.Length == 2 && one.Id[0] == 'c' && one.Picture.enabled), people = CityRepute.Out(most);
                Assert.AreEqual(people, out_, name + ": people in the streets");
                if (factor < 1f) Assert.Less(out_, most, name);
                Assert.AreEqual(CityRepute.Carbon <= 50, PearlCity.Murk == Color.white, name + ": the water");
                DebtJourneyTests.CaptureWorld("LinkPearl" + name);

                int price = PearlMarket.Price(Fruit), plain = PearlRules.Pays(ItemDatabase.GetSuggestedSellPrice(Fruit));
                Assert.AreEqual(Mathf.RoundToInt(plain * CityRepute.Factor), price, name + ": what Ottoline pays");
                Assert.AreEqual(plain * factor, price, 1f, name);
                Assert.AreEqual(Mathf.RoundToInt((1000 + 500 * SeaNow.Power) * CityRepute.Factor), PearlRules.Purse(SeaNow.Power), name + ": her purse");
                Assert.IsTrue(HeroInventorySystem.Instance.TryAddItem(First, Fruit, 1));
                yield return Call("Use", "Counter", PearlMap.Shop + new Vector2(-1.4f, -1.2f));
                PearlShop shop = PearlPanel.Now<PearlShop>();
                Assert.IsNotNull(shop);
                Assert.AreEqual(news, CityRepute.News("\n"));
                Assert.AreEqual(news.Length > 0, shop.GetComponentsInChildren<Text>().Any(t => news.Length > 0 && t.text == news), name + ": nobody says why");
                yield return DebtJourneyTests.Picture("LinkOttoline" + name, shop.GetComponentInParent<Canvas>() ?? shop.GetComponentInChildren<Canvas>());
                int gold = Ledger.Gold, today = MerchantExpSaleBridge.SaleGoldToday;
                SellCommandIdCache.ResetForTests();
                shop.GetComponentsInChildren<Button>().Single(b => b.name == "Sell" && b.transform.parent.name == Fruit).onClick.Invoke();
                yield return null;
                Assert.AreEqual((gold + price, today + price), (Ledger.Gold, MerchantExpSaleBridge.SaleGoldToday), name);
                Debug.Log($"LINK Pearlmere {name}: {Fruit} {plain} x city {factor} = {price}, purse {PearlRules.Purse(SeaNow.Power)}, {out_} of {most} people out, light {CityRepute.Clear(CityRepute.Carbon)}");
                PearlPanel.Shut();
                yield return new WaitForSecondsRealtime(.3f);
            }
            // The Merchant pays five in a hundred less for her furniture, the Warrior the whole price.
            var heroes = HeroUnlockStateSystem.Instance;
            foreach (string id in new[] { First, Second })
            {
                heroes.ApplyUnlockedHeroIds(Seven, id);
                var (thing, cost) = PearlMarket.Furniture[2];
                int asks = id == First ? cost - cost / 20 : cost, gold = Ledger.Gold;
                PearlShop.Browse();
                yield return null;
                Button buy = PearlPanel.Now<PearlShop>().GetComponentsInChildren<Button>().Single(b => b.name == "Buy" && b.transform.parent.name == thing);
                Assert.IsTrue(buy.transform.parent.GetComponentsInChildren<Text>().Any(t => t.text == asks + " G"), id + ": the price on the card");
                buy.onClick.Invoke();
                yield return null;
                Assert.AreEqual(gold - asks, Ledger.Gold, id);
                Debug.Log($"LINK Pearlmere: {WorldArtCatalog.Hero(id)} pays {asks} for {thing}");
                PearlPanel.Shut();
                yield return new WaitForSecondsRealtime(.3f);
            }
        }
    }
}
#endif
