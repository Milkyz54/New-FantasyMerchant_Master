using System.Collections.Generic;
using FantasyMerchant.World;
using UnityEngine;

namespace FantasyMerchant.Map
{
    /// <summary>
    /// Back walls and fittings for the rooms built at run time: shops, the hero's house and the barn. A room is recognised
    /// by its north wall and measured from it, so rooms of any size are fitted out the same way.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class InteriorScenery : MonoBehaviour
    {
        public const string FittingsName = "Fittings";
        private const float CheckSeconds = .2f;
        private const float WallHeight = 2.5f;

        private static readonly Dictionary<string, string> Wares = new(System.StringComparer.OrdinalIgnoreCase)
        {
            ["Seed"] = "seed", ["Livestock"] = "cow", ["Material"] = "log", ["Building"] = "hammer", ["Wedding"] = "heart",
            ["Pharmacy"] = "potion", ["Cake"] = "cake", ["Fortune"] = "orb", ["Pet"] = "paw", ["Construction"] = "sofa",
            ["Brewery"] = "beer", ["Fishing"] = "fish", ["OrangeFarm"] = "orange", ["FishFarm"] = "koi", ["ApeLoan"] = "coin",
        };

        private float nextCheck;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (WorldArt.Atlas == null || FindFirstObjectByType<InteriorScenery>()) return;
            var host = new GameObject(nameof(InteriorScenery));
            DontDestroyOnLoad(host);
            host.AddComponent<InteriorScenery>();
        }

        private void LateUpdate()
        {
            if (Time.unscaledTime < nextCheck) return;
            nextCheck = Time.unscaledTime + CheckSeconds;
            FitOut("ShopInteriorRoot", "InteriorBoundary/Wall_North", Shop);
            FitOut("HouseInterior_Runtime", "RoomBounds_N", Home);
            FitOut("BarnPenInteriorVisual", "BarnPenBorder_N", Barn);
        }

        /// <summary>The picture on a shop's shelves; Noland sells fishing tackle.</summary>
        public static string ShelfFor(string sceneName)
        {
            int cut = sceneName.LastIndexOf('_');
            return "shelf_" + (cut > 0 && Wares.TryGetValue(sceneName.Substring(cut + 1), out string ware) ? ware : "fish");
        }

        private static void FitOut(string rootName, string wallPath, System.Action<Transform, Rect> fit)
        {
            Transform root = GameObject.Find(rootName)?.transform;
            if (!root || root.Find(FittingsName)) return;
            Transform wall = root.Find(wallPath);
            if (!wall || !wall.TryGetComponent<SpriteRenderer>(out var line) || !line.sprite) return;
            Transform fittings = new GameObject(FittingsName).transform;
            fittings.SetParent(root, false);
            Bounds b = line.bounds;
            fit(fittings, new Rect(b.min.x, b.min.y, b.size.x, WallHeight));
        }

        private static void Shop(Transform room, Rect wall)
        {
            float middle = wall.center.x, floor = wall.yMin, half = wall.width * .5f;
            WorldArt.PlaceArea(room, "BackWall", "wall_shop", wall, WorldArt.Flat + 1);
            string ware = ShelfFor(room.gameObject.scene.name);
            for (int i = 0; i < 4; i++)
            {
                float x = middle + (i - 1.5f) * (half - 1.6f) * .667f;
                WorldScenery.Plant(room, "Shelf" + i, ware, new Vector2(x, floor - .5f), new Vector2(2.1f, .45f));
            }
            WorldArt.Place(room, "Rug", "rug", new Vector2(middle, floor - 5.1f), WorldArt.Path + 1);
            // Noland has his own counter in the middle of the room.
            if (!room.parent.Find("NolandShop_Counter"))
                WorldScenery.Plant(room, "Till", "counter", new Vector2(middle - 3.1f, floor - 2.7f), new Vector2(4.2f, .5f));
            WorldScenery.Plant(room, "PlantLeft", "furn_PLANT_02", new Vector2(middle - half + 1.2f, floor - 6.4f), new Vector2(.7f, .35f));
            WorldScenery.Plant(room, "PlantRight", "furn_PLANT_05", new Vector2(middle + half - 1.2f, floor - 6.4f), new Vector2(.7f, .35f));
        }

        private static void Home(Transform room, Rect wall)
        {
            WorldArt.PlaceArea(room, "BackWall", "wall_home", wall, WorldArt.Flat + 1);
            WorldArt.Place(room, "Rug", "rug", new Vector2(wall.center.x, wall.yMin - 4.8f), WorldArt.Path);
        }

        private static void Barn(Transform room, Rect wall)
        {
            WorldArt.PlaceArea(room, "BackWall", "wall_barn", wall, WorldArt.Flat + 1);
            for (int i = 0; i < 6; i++)
            {
                float x = i < 3 ? wall.xMin + 1.3f + i * 1.5f : wall.xMax - 1.3f - (i - 3) * 1.5f;
                WorldArt.Place(room, "Hay" + i, "hay", new Vector2(x, wall.yMin - .5f));
            }
        }
    }
}
