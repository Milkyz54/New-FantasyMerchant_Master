using System;
using System.Collections.Generic;
using System.Globalization;
using FantasyMerchant.Economy;
using FantasyMerchant.Hero;
using FantasyMerchant.Player;
using FantasyMerchant.Sounds;
using FantasyMerchant.UI;
using UnityEngine;

namespace FantasyMerchant.City
{
    /// <summary>
    /// What a hero can have in a Tavern, a Hotel or a bath, and what it costs: Resources/Data/Fixed_Recovery_City.csv. It helps at once, bit by bit or for a
    /// few minutes; what lasts runs with the effects of food. The columns for tiredness and for waiting belong to an older plan and are not read: to sit
    /// down (Z) is free and quick, so whoever pays need not wait as well.
    /// </summary>
    public static class BuildingServices
    {
        public sealed class Service
        {
            public string BuildingId, Button, Sound;
            public int Cost, Stamina, Percent;
            public float Over, Minutes;                                     // minutes in which the stamina comes, and for which the effect lasts
            public bool Full;                                               // health and stamina are full afterwards
            public FoodBuffStatKind? Buff;

            /// <summary>Stamina a minute, where it comes bit by bit.</summary>
            public int EachMinute => Over > 0f ? Mathf.RoundToInt(Stamina / Over) : 0;
        }

        private const string Table = "Data/Fixed_Recovery_City";
        private static Dictionary<string, Service> services;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Forget() => services = null;

        public static IEnumerable<Service> All => Services.Values;

        private static Dictionary<string, Service> Services
        {
            get
            {
                if (services != null) return services;
                services = new Dictionary<string, Service>(StringComparer.OrdinalIgnoreCase);
                TextAsset table = Resources.Load<TextAsset>(Table);
                List<string[]> rows = table ? LanguageBook.Cells(table.text) : new List<string[]>();
                for (int i = 1; i < rows.Count; i++)
                {
                    string Cell(string head) => Array.IndexOf(rows[0], head) is var at && at >= 0 && at < rows[i].Length ? rows[i][at].Trim() : string.Empty;
                    float Number(string head) => float.TryParse(Cell(head), NumberStyles.Float, CultureInfo.InvariantCulture, out float n) ? Mathf.Max(0f, n) : 0f;
                    string id = Cell("Service ID");
                    if (id.Length == 0 || Cell("Button").Length == 0) continue;                              // the festival is no house
                    services[id] = new Service
                    {
                        BuildingId = id, Button = Cell("Button"), Sound = Cell("Sound"), Full = Number("Full") > 0f,
                        Cost = Mathf.RoundToInt(Number("Cost")), Stamina = Mathf.RoundToInt(Number("Stamina Restore")), Over = Number("Over Minutes"),
                        Buff = Enum.TryParse(Cell("Buff"), true, out FoodBuffStatKind kind) ? kind : null,
                        Percent = Mathf.RoundToInt(Number("Buff Percent")), Minutes = Number("Buff Minutes")
                    };
                }
                return services;
            }
        }

        public static bool TryGet(string buildingId, out Service service)
        {
            service = null;
            return !string.IsNullOrWhiteSpace(buildingId) && Services.TryGetValue(buildingId.Trim(), out service);
        }

        /// <summary>Why the hero cannot have it now, or null. Nobody is made to pay for what would change nothing.</summary>
        public static string Refusal(Service service, PlayerStats hero, int gold, bool inRuins = false)
        {
            if (inRuins) return "repair it first";
            if (!hero || hero.CurrentHp <= 0) return "not now";
            bool tired = hero.CurrentStamina < hero.MaxStamina - .5f, hurt = hero.CurrentHp < Mathf.RoundToInt(hero.MaxHp);
            bool lasts = service.Buff is { } kind && FoodBuffRuntimeBridge.PercentOf(kind) < service.Percent || service.Over > 0f && FoodBuffRuntimeBridge.PercentOf(FoodBuffStatKind.Refresh) < service.EachMinute;
            bool now = service.Over <= 0f && service.Stamina > 0 && tired || service.Full && (tired || hurt);
            if (!lasts && !now) return service.Full ? "you are fit and well" : service.Over > 0f ? "it still works" : "stamina is full";
            return gold < service.Cost ? $"need {service.Cost}G" : null;
        }

        /// <summary>The hero pays and has it. <paramref name="told"/> is what it did.</summary>
        public static bool TryUse(string buildingId, out string told)
        {
            told = null;
            PlayerStats hero = PlayerStats.Instance;
            LedgerSystem purse = LedgerSystem.Instance;
            if (!TryGet(buildingId, out Service service) || !purse || Refusal(service, hero, purse.Gold) != null) return false;
            if (service.Cost > 0 && !purse.TryRecordExpense("hero_recovery", service.Cost)) return false;

            var did = new List<string>();
            if (service.Buff is { } kind)
            {
                FoodBuffRuntimeBridge.Give(kind, service.Percent, service.Minutes * 60f);
                hero.StretchStamina();                                                                       // a massage makes room before it fills it
                did.Add($"Buff {kind} +{service.Percent}% · {service.Minutes:0} min");
            }
            if (service.Full)
            {
                hero.Heal(Mathf.CeilToInt(hero.MaxHp));
                hero.RestoreStamina(hero.MaxStamina);
                did.Insert(0, "Fit and well");
            }
            else if (service.Over > 0f)
            {
                FoodBuffRuntimeBridge.Give(FoodBuffStatKind.Refresh, service.EachMinute, service.Over * 60f);
                did.Insert(0, $"+{service.Stamina} stamina in {service.Over:0} min");
            }
            else if (service.Stamina > 0)
            {
                float before = hero.CurrentStamina;
                hero.RestoreStamina(service.Stamina);
                if (hero.CurrentStamina - before >= 1f) did.Insert(0, $"+{Mathf.RoundToInt(hero.CurrentStamina - before)} stamina");
            }
            if (service.Sound.Length > 0) SoundHost.Noise(service.Sound);
            told = string.Join(" · ", did);
            return true;
        }
    }
}
