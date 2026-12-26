using System.Collections.Generic;
using FantasyMerchant.City;
using UnityEngine;

namespace FantasyMerchant.World
{
    /// <summary>
    /// Shows on a building what was done to it. It reads the building's real state: cracks and broken panes, then holes, then a
    /// ruin; whole again once repaired. A blow shakes the walls and throws bits about; a fresh ruin smokes and, after a raid, burns.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WorldDamage : MonoBehaviour
    {
        public const int Whole = 0, Cracked = 1, Broken = 2, Ruined = 3;
        private const string VentMark = "_vents";
        private const float SettleSeconds = .5f, LookSeconds = .2f, ShakeSeconds = .4f, BurnSeconds = 45f;
        private const float BitsFps = 11f, DustFps = 9f, SmokeFps = 5f, FireFps = 9f;
        private static readonly string[] Marks = { "", "_dmg1", "_dmg2", "_ruin" };

        private readonly List<SpriteRenderer> smoke = new(), fire = new();
        private SpriteRenderer bits, dust, bill;
        private WorldArtSkin skin;
        private CityBuilding siteInTown;
        private BuildingSystem lots;
        private CityBuildingSystem town;
        private string art, mark, guid;
        private Vector3 stands;
        private float born, nextLook, struckAt = -99f, burning;
        private int strength;
        private bool byLender;

        /// <summary>What is seen now: 0 whole, 1 cracked, 2 broken, 3 a ruin.</summary>
        public int Level { get; private set; }

        public bool Shaking => Time.time < struckAt + ShakeSeconds;

        /// <summary>The money lender's bill hangs on what he broke himself.</summary>
        public bool HasBill => bill && bill.enabled;

        public static WorldDamage Of(GameObject host) => host && host.TryGetComponent<WorldDamage>(out var damage) ? damage : null;

        /// <summary>Keeps an eye on a building that has just been given its picture.</summary>
        public static WorldDamage Watch(GameObject host, WorldArtSkin skin)
        {
            if (!Application.isPlaying || !skin || Of(host) || !WorldArt.Has(skin.Id + Marks[Ruined])) return Of(host);
            var damage = host.AddComponent<WorldDamage>();
            damage.skin = skin;
            damage.art = skin.Id;
            damage.stands = skin.transform.position;
            damage.born = Time.time;
            int cut = host.name.LastIndexOf('_');
            if (host.name.StartsWith("Placed_", System.StringComparison.Ordinal) && host.name.Length - cut == 9) damage.mark = host.name.Substring(cut + 1);
            damage.Look();
            return damage;
        }

        /// <summary>How a raid shows on a building with so much of its strength left.</summary>
        public static int LevelOf(bool ruined, int left, int full)
        {
            if (ruined || (full > 0 && left <= 0)) return Ruined;
            if (full <= 0 || left >= full) return Whole;
            return left * 2 > full ? Cracked : Broken;
        }

        /// <summary>Looks at the building's state now instead of a moment later.</summary>
        public void Look()
        {
            nextLook = Time.time + LookSeconds;
            if (!skin) return;
            int before = strength, now = Harm();
            // Names and saved states arrive in the first moments of a scene; that is not a blow.
            bool worse = Time.time > born + SettleSeconds && (now > Level || strength < before);
            if (now != Level)
            {
                Level = now;
                skin.Change(art + Marks[now]);
                if (worse && now >= Broken && !byLender) burning = Time.time + BurnSeconds;
                Smoulder();
            }
            Bill(now == Ruined && byLender);
            if (worse) Struck();
        }

        private int Harm()
        {
            byLender = false;
            if (mark != null)
            {
                if (!lots) lots = BuildingSystem.Instance ? BuildingSystem.Instance : FindFirstObjectByType<BuildingSystem>(FindObjectsInactive.Include);
                if (!lots) return Whole;
                guid ??= FullGuid(lots, mark);
                byLender = true; // raids go for the market hall; only the lender breaks what the player has built
                return guid != null && lots.IsPlacedDamaged(guid) ? LoanSharkApeVisit.Seen(Ruined, guid, null) : Whole;
            }
            if (!siteInTown && !TryGetComponent(out siteInTown)) return Whole;
            if (!town) town = FindFirstObjectByType<CityBuildingSystem>(FindObjectsInactive.Include);
            if (!town) return Whole;
            string id = siteInTown.BuildingId, known = CommercialPadApeSabotageBuildingIdBridge.ToDataBuildingId(id);
            strength = town.GetRaidDurability(id, out int full);
            int siege = LevelOf(id != known && town.IsBuildingDamaged(id), strength, full);
            int lender = town.IsBuildingDamaged(known) ? LoanSharkApeVisit.Seen(Ruined, null, known) : Whole;
            byLender = lender >= siege && lender > Whole;
            return Mathf.Max(siege, lender);
        }

        private static string FullGuid(BuildingSystem lots, string start)
        {
            foreach (BuildingSystem.PlacedBuilding placed in lots.GetPlacedBuildings())
                if (placed?.instanceGuid != null && placed.instanceGuid.Trim().StartsWith(start, System.StringComparison.Ordinal)) return placed.instanceGuid;
            return null;
        }

        private void Struck()
        {
            struckAt = Time.time;
            Sounds.SoundDeeds.Crumbles(stands);
            if (!bits) bits = Layer("Bits", "ruin_bits-0", WorldArt.Standing + 1);
            if (!dust) dust = Layer("Dust", "boss_dust-0", WorldArt.Standing + 1);
        }

        private void Bill(bool wanted)
        {
            if (wanted && !bill)
            {
                bill = Layer("Bill", "ape_bill", WorldArt.Standing);
                bill.transform.position = stands + new Vector3(-.75f, -.03f, 0f);
            }
            if (bill) bill.enabled = wanted;
        }

        private void Smoulder()
        {
            IReadOnlyList<WorldGlow.Lamp> vents = WorldArt.Lamps(art + Marks[Level] + VentMark);
            Renew(smoke, vents, "Smoke", "ruin_smoke-0", Level == Ruined ? 2 : 1);
            Renew(fire, vents, "Fire", "ruin_fire-0", Time.time < burning ? 2 : 0);
            foreach (SpriteRenderer flame in fire) WorldGlow.On(flame, "ruin_fire-0");
        }

        private void Renew(List<SpriteRenderer> layers, IReadOnlyList<WorldGlow.Lamp> vents, string objectName, string id, int most)
        {
            foreach (SpriteRenderer old in layers) if (old) Destroy(old.gameObject);
            layers.Clear();
            for (int i = 0; i < vents.Count && i < most; i++)
            {
                SpriteRenderer sr = Layer(objectName, id, WorldArt.Standing + 1);
                sr.transform.position = stands + (Vector3)vents[i].At;
                layers.Add(sr);
            }
        }

        private SpriteRenderer Layer(string objectName, string id, int order)
        {
            var sr = new GameObject(objectName).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(skin.transform.parent, true);
            sr.transform.position = stands;
            sr.sprite = WorldArt.Get(id);
            sr.sortingLayerID = skin.Picture.sortingLayerID;
            sr.sortingOrder = order;
            sr.spriteSortPoint = SpriteSortPoint.Pivot;
            Vector3 size = sr.transform.lossyScale;
            if (size.x != 0f && size.y != 0f) sr.transform.localScale = new Vector3(sr.transform.localScale.x / size.x, sr.transform.localScale.y / size.y, 1f);
            return sr;
        }

        private void LateUpdate()
        {
            if (!skin) return;
            // The hall's strength is a number at hand, so a blow shows at once; the player's own buildings are looked up in a list.
            if (mark == null || Time.time >= nextLook) Look();
            float since = Time.time - struckAt;
            float left = Mathf.Clamp01(1f - since / ShakeSeconds);
            skin.transform.position = stands + new Vector3(Mathf.Sin(since * 70f) * .09f, Mathf.Abs(Mathf.Sin(since * 47f)) * .03f) * left;
            Play(bits, "ruin_bits", since * BitsFps, 1f);
            Play(dust, "boss_dust", since * DustFps, .85f);
            Loop(smoke, "ruin_smoke", SmokeFps, Level == Ruined ? .8f : .55f);
            float heat = Mathf.Clamp01((burning - Time.time) / 4f);
            Loop(fire, "ruin_fire", FireFps, heat);
        }

        private static void Play(SpriteRenderer layer, string id, float at, float alpha)
        {
            if (!layer) return;
            Sprite[] frames = WorldArt.Frames(id);
            layer.enabled = at >= 0f && at < frames.Length;
            if (!layer.enabled) return;
            layer.sprite = frames[(int)at];
            layer.color = new Color(1f, 1f, 1f, alpha * (1f - .5f * at / frames.Length));
        }

        private static void Loop(List<SpriteRenderer> layers, string id, float fps, float alpha)
        {
            Sprite[] frames = layers.Count > 0 ? WorldArt.Frames(id) : null;
            for (int i = 0; i < layers.Count; i++)
            {
                if (!layers[i] || frames.Length == 0) continue;
                layers[i].sprite = frames[((int)(Time.time * fps) + i * 2) % frames.Length];
                layers[i].color = new Color(1f, 1f, 1f, alpha);
                layers[i].enabled = alpha > .01f;
            }
        }
    }
}
