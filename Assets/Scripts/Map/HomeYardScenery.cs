using System.Collections.Generic;
using FantasyMerchant.Core;
using FantasyMerchant.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Map
{
    /// <summary>Lays out the home zone and plants the garden around it.</summary>
    [DisallowMultipleComponent]
    public sealed class HomeYardScenery : MonoBehaviour
    {
        public const string RootName = "HomeYard";
        private const float RecheckSeconds = .5f;

        private static readonly string[] Trees = { "tree0", "tree1", "tree2", "tree3" };
        private static readonly string[] Tall = { "grand0", "grand1", "grand3", "birch", "grand4", "fir0", "grand2", "fir1", "grand0", "grand3" };
        private static readonly Vector2 TreeFoot = new(.64f, .5f);
        private readonly List<(GameObject Node, Vector2 Centre, Vector2 Size)> planted = new();
        private readonly HashSet<int> arranged = new();
        private float nextCheck;
        private bool painted; // paths, plots and pond are in the one picture
        private int next;

        // Listens from before the first scene, so the gates have moved before anything returns the hero to one.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Install()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != CityNavContext.MainSceneName || WorldArt.Atlas == null) return;
            var root = new GameObject(RootName);
            SceneManager.MoveGameObjectToScene(root, scene);
            root.AddComponent<HomeYardScenery>().Build();
        }

        private void Build()
        {
            Arrange();
            Bounds land = WorldMovementMainPlayAreaLayoutRules.DefaultPlayBounds;
            var area = new Rect(land.min, land.size);
            WorldScenery.Surround(transform, area, "t_meadow");
            painted = WorldArt.LayGround(transform, "Main", HomeHillLayoutRules.ZoneCenter);
            if (!painted) WorldArt.PlaceArea(transform, "Lawn", "t_meadow", area, WorldArt.Ground);
            for (int i = HomeYardLayoutRules.Paths.Length - 1; i >= 0 && !painted; i--) HomeYardLayoutRules.Paths[i].Lay(transform, "Path" + i, "home");

            Clearings();
            Garden();
            Roadside();
            Grove();
            planted.AddRange(HomeHill.Dress(transform));
            Meadow();
            FantasyMerchant.Farm.SceneryGather.Tend(transform, area);
        }

        // Before anybody takes a step: a hero who comes home to where they have built must not be stopped by a tree that gave way long ago.
        private void Start()
        {
            Physics2D.SyncTransforms();
            MakeRoom(planted.Count);
        }

        private void Update()
        {
            MakeRoom(Mathf.CeilToInt(planted.Count * Time.unscaledDeltaTime / RecheckSeconds));
            if (Time.unscaledTime < nextCheck) return;
            nextCheck = Time.unscaledTime + RecheckSeconds;
            Arrange();
        }

        /// <summary>Some of these objects are rebuilt after the scene loads, so each new one is put in its place once.</summary>
        private void Arrange()
        {
            foreach (var entry in HomeYardLayoutRules.Spots)
            {
                GameObject host = InScene(entry.Key);
                if (!host || !arranged.Add(host.GetInstanceID())) continue;
                HomeYardLayoutRules.Spot spot = entry.Value;
                Transform beds = entry.Key == "Warehouse" ? host.transform : null;
                host.transform.position = new Vector3(spot.Use.x, spot.Use.y, host.transform.position.z);
                if (ZoneGate.Raise(host, spot.Art)) continue;
                WorldArt.StandAt(host, spot.Art, spot.Foot);
                if (spot.Solid != Vector2.zero) WorldArt.Footing(host, spot.Foot, spot.Solid);
                for (int i = 0; beds && i < HomeYardLayoutRules.GardenBeds.Length; i++)
                {
                    Transform bed = beds.Find("FarmTile_" + (i + 1));
                    if (bed) bed.position = (Vector3)HomeYardLayoutRules.GardenBeds[i] + Vector3.forward * bed.position.z;
                }
            }
        }

        private GameObject InScene(string objectName)
        {
            foreach (GameObject root in gameObject.scene.GetRootGameObjects())
                if (root.name == objectName) return root;
            return null;
        }

        private void Clearings()
        {
            for (int k = 0; k < HomeYardLayoutRules.PlotClearings.Length; k++)
            {
                Rect plots = HomeYardLayoutRules.PlotClearings[k];
                if (!painted) WorldArt.PlaceArea(transform, "PlotField" + k, "t_dirt", plots, WorldArt.Path);
                if (k == 0) Plant("sign_plots", plots.xMin + 1.1f, plots.yMax + .15f, new Vector2(1.9f, .2f));
                for (int i = 0; i < 4; i++) Plant("fence", plots.xMin + 1f + i * 2f, plots.yMin - .1f, new Vector2(2f, .25f));
            }

            for (int k = 0; k < HomeYardLayoutRules.AnimalClearings.Length; k++)
            {
                Rect animals = HomeYardLayoutRules.AnimalClearings[k];
                if (k == 0) Plant("sign_animals", animals.xMin + 1f, animals.yMin - .1f, new Vector2(1.5f, .2f));
                for (int i = 0; i < 4; i++)
                {
                    float y = animals.yMin + .1f + i * 1.3f;
                    Plant("fence", animals.xMin + 1f + i * 2f, animals.yMax - .1f, new Vector2(2f, .25f));
                    Plant("fence_side", animals.xMin - .1f, y, new Vector2(.25f, 1.3f));
                    Plant("fence_side", animals.xMax + .1f, y, new Vector2(.25f, 1.3f));
                }

                Plant("hay", animals.xMax - 1f, animals.yMax - .9f, new Vector2(1.3f, .5f));
            }
        }

        private void Garden()
        {
            WorldArt.Place(transform, "WellRing", "well_ring", HomeYardLayoutRules.Spots["Well"].Foot + Vector2.up * .4f, WorldArt.Flat - 1);
            SpriteRenderer pond = WorldArt.Place(transform, "Pond", "pond", HomeYardLayoutRules.PondFoot, WorldArt.Flat);
            Vector2 water = HomeYardLayoutRules.PondSize;
            WorldArt.Block(pond.gameObject, water, new Vector2(0f, 1.5f));
            if (painted) WorldArt.Hide(pond.gameObject);
            planted.Add((pond.gameObject, HomeYardLayoutRules.PondFoot + Vector2.up * 1.5f, water));
            Plant("npc_smith", -6.5f, -7.1f, new Vector2(.6f, .3f));
            Plant("willow", 9f, -12.1f, TreeFoot);
            Plant("bench", 1.7f, -8.3f, new Vector2(1.7f, .35f));
            Plant("bench", -3.4f, 3f, new Vector2(1.7f, .35f));
            Plant("bench", 3.6f, 1.9f, new Vector2(1.7f, .35f));
            Plant("hay", 12f, 5.9f, new Vector2(1.3f, .5f));
            Plant("stump", -13.4f, -6.6f, new Vector2(.9f, .4f));
            Plant("rock2", -13.6f, -8.6f, new Vector2(1.6f, .8f));
            Plant("rock0", 12f, 2.2f, new Vector2(1.2f, .5f));

            // Flower borders under the windows, by the doorstep and round the pond.
            int n = 0;
            foreach (var bed in new Vector2[] { new(-2.5f, 4.3f), new(2.5f, 4.3f), new(-4.4f, 4.7f), new(4.5f, 4.7f), new(-9.4f, 4.1f), new(-10.7f, 4.6f),
                new(1.8f, 2.6f), new(-1.8f, 2.5f), new(6.3f, 6.4f), new(11.8f, 4.4f), new(2.2f, -7.3f), new(8.3f, -7.1f), new(3.6f, -6.2f), new(6.6f, -6f), new(-12.5f, -4.4f), new(-4.2f, -9.9f) })
                WorldArt.Place(transform, "Bed" + n, "bed" + n++ % 8, bed, WorldArt.Flat);
            Plant("hydrangea0", -3.9f, 5.5f, new Vector2(1.2f, .45f));
            Plant("hydrangea1", 3.9f, 5.5f, new Vector2(1.2f, .45f));
            Plant("hydrangea2", 6.6f, 7.2f, new Vector2(1.2f, .45f));
            Plant("hydrangea1", -9.8f, 5.8f, new Vector2(1.2f, .45f));
        }

        // Lamps and flowers along the way from one gate to the other, and flowers beside every lane.
        private void Roadside()
        {
            var random = new System.Random(20261224);
            int n = 0;
            for (int road = 0; road < HomeYardLayoutRules.Paths.Length; road++)
            {
                WorldPath path = HomeYardLayoutRules.Paths[road];
                for (int i = 3; i < path.Line.Count - 3; i += 3)
                {
                    Vector2 along = (path.Line[i + 1] - path.Line[i - 1]).normalized;
                    var side = new Vector2(-along.y, along.x) * (i / 3 % 2 == 0 ? 1f : -1f);
                    if (road == 0 && i % 12 == 3)
                    {
                        Vector2 lamp = path.Line[i] + Vector2.up * (path.HalfWidth + .5f);
                        if (!HomeYardLayoutRules.KeepClear(lamp)) Plant("lamp", lamp.x, lamp.y, new Vector2(.3f, .16f));
                        continue;
                    }
                    Vector2 bed = path.Line[i] + side * (path.HalfWidth + .9f + (float)random.NextDouble() * .3f) + Vector2.down * .4f;
                    if (random.Next(5) != 0 && !HomeYardLayoutRules.KeepClear(bed) && !HomeYardLayoutRules.KeepClear(bed + Vector2.up * .8f))
                        WorldArt.Place(transform, "Roadside" + n, "bed" + (road + n++ / 3) % 8, bed, WorldArt.Flat);
                }
            }
        }

        /// <summary>
        /// Trees everywhere the lanes, buildings and clearings leave room: standing apart on the lawn, and closing into
        /// a wood behind the house, below the workshop and past the two gates.
        /// </summary>
        private void Grove()
        {
            var random = new System.Random(20261223);
            var used = new List<Vector2>();
            foreach (var item in planted) used.Add(item.Centre);
            for (int i = 0; i < 9000 && used.Count < 420; i++)
            {
                var spot = new Vector2((float)random.NextDouble() * 76f - 38f, (float)random.NextDouble() * 42f - 21f);
                bool lawn = Mathf.Abs(spot.x) < 23.5f && spot.y > -11f && spot.y < 10.5f;
                float spacing = lawn ? 2.7f : 1.9f;
                int kind = random.Next(12);
                bool low = kind == 0 || kind == 1;
                if (HomeYardLayoutRules.Hides(spot, low ? .8f : lawn ? 2.6f : 3.6f)
                    || used.Exists(other => (other - spot).sqrMagnitude < spacing * spacing)) continue;
                used.Add(spot);
                if (kind == 0) Bush(spot.x, spot.y);
                else if (kind == 1) Plant("hydrangea" + random.Next(3), spot.x, spot.y, new Vector2(1.2f, .45f));
                else if (lawn && kind < 9) Tree(spot.x, spot.y);
                else Plant(Tall[random.Next(Tall.Length)], spot.x, spot.y, TreeFoot);
            }
            for (int i = 0; i < 90; i++)
            {
                var spot = new Vector2((float)random.NextDouble() * 60f - 30f, (float)random.NextDouble() * 32f - 16f);
                if (HomeYardLayoutRules.KeepClear(spot) || HomeYardLayoutRules.KeepClear(spot + Vector2.up * .8f)) continue;
                WorldArt.Place(transform, "Wild" + i, i % 3 == 0 ? "tallgrass" : i % 3 == 1 ? "flowers" + i % 4 : "bed" + i % 8, spot, WorldArt.Flat);
            }
        }

        // The land beyond: open flower meadow with trees, thin enough to build between.
        private void Meadow()
        {
            var random = new System.Random(20261223);
            Rect laidOut = HomeHillLayoutRules.Area;
            for (int i = 0; i < 520; i++)
            {
                float x = (float)random.NextDouble() * 184f - 92f, y = (float)random.NextDouble() * 136f - 63f;
                int kind = random.Next(10);
                if (laidOut.Contains(new Vector2(x, y))) continue;
                if (kind < 3) WorldArt.Place(transform, "Meadow" + i, "bed" + random.Next(8), new Vector2(x, y), WorldArt.Flat);
                else if (kind < 6) Tree(x, y);
                else if (kind < 8) Plant(Tall[random.Next(Tall.Length)], x, y, TreeFoot);
                else if (kind == 8) Bush(x, y);
                else Plant("rock0", x, y, new Vector2(1.2f, .5f));
            }
        }

        private void Tree(float x, float y) => Plant(Trees[planted.Count % Trees.Length], x, y, TreeFoot);

        private void Bush(float x, float y) => Plant("bush" + planted.Count % 2, x, y, new Vector2(1f, .45f));

        private void Plant(string id, float x, float y, Vector2 foot)
        {
            var at = new Vector2(x, y);
            SpriteRenderer art = WorldScenery.Plant(transform, "Yard" + planted.Count + "_" + id, id, at, foot);
            if (art) planted.Add((art.gameObject, at + Vector2.up * foot.y * .5f, foot));
        }

        /// <summary>
        /// Whatever the player has built, tilled or decorated wins over a garden tree. This also covers old saves,
        /// made when the lawn was empty: the tree in the way is not shown and does not block. A few are looked at
        /// each frame, so the whole garden is gone through about twice a second.
        /// </summary>
        private void MakeRoom(int count)
        {
            for (int i = Mathf.Min(count, planted.Count); i > 0; i--)
            {
                var item = planted[next = (next + 1) % planted.Count];
                if (!item.Node) continue;
                bool free = true;
                foreach (Collider2D hit in Physics2D.OverlapBoxAll(item.Centre, item.Size + Vector2.one * .3f, 0f))
                    free &= !BelongsToPlayer(hit.transform);
                if (item.Node.activeSelf != free) item.Node.SetActive(free);
            }
        }

        private static bool BelongsToPlayer(Transform node)
        {
            for (; node; node = node.parent)
            {
                string name = node.name;
                if (name.StartsWith("Placed_", System.StringComparison.Ordinal) || name == "WorldFarmTile"
                    || name.StartsWith("FarmDeco_", System.StringComparison.Ordinal)) return true;
            }
            return false;
        }
    }
}
