using System;
using FantasyMerchant.City;
using UnityEngine;

namespace FantasyMerchant.Hero
{
    public enum HeroSwapFailReason
    {
        None,
        MissingSystem,
        SameHero,
        NotUnlocked,
        InCombat,
        InDungeon,
        OnCooldown,
        Fishing,
        Riding
    }

    public readonly struct HeroSwapResult
    {
        public readonly bool success;
        public readonly HeroSwapFailReason reason;
        public readonly string message;

        public HeroSwapResult(bool success, HeroSwapFailReason reason, string message)
        {
            this.success = success;
            this.reason = reason;
            this.message = message ?? string.Empty;
        }

        public static HeroSwapResult Ok(string message) => new HeroSwapResult(true, HeroSwapFailReason.None, message);
        public static HeroSwapResult Fail(HeroSwapFailReason reason, string message) =>
            new HeroSwapResult(false, reason, message);
    }

    /// <summary>Active hero swap for progression roster (HR000–HR006). HS3.</summary>
    public static class HeroSwapSystem
    {
        public static event Action<string> OnSwapSuccess;
        public static event Action<float> OnSwapCooldownStarted;
        public static event Action OnSwapCooldownEnded;

        public static HeroSwapResult TrySwap(string targetHeroId)
        {
            HeroUnlockStateSystem unlock = HeroUnlockStateSystem.Instance;
            if (unlock == null)
            {
                return HeroSwapResult.Fail(HeroSwapFailReason.MissingSystem, "Hero unlock system not ready.");
            }

            if (string.IsNullOrWhiteSpace(targetHeroId))
            {
                return HeroSwapResult.Fail(HeroSwapFailReason.NotUnlocked, "Invalid hero id.");
            }

            string id = targetHeroId.Trim();
            if (string.Equals(unlock.ActiveHeroId, id, StringComparison.Ordinal))
            {
                return HeroSwapResult.Fail(HeroSwapFailReason.SameHero, $"{NameOf(id)} is already active.");
            }

            if (!unlock.IsUnlocked(id))
            {
                return HeroSwapResult.Fail(HeroSwapFailReason.NotUnlocked, $"{NameOf(id)} is locked.");
            }

            if (FantasyMerchant.Fishing.FishingLakePlaySession.IsActive)
                return HeroSwapResult.Fail(HeroSwapFailReason.Fishing, "Finish the current cast before swapping.");

            if (HeroSwapContextRules.IsRiding())
            {
                return HeroSwapResult.Fail(HeroSwapFailReason.Riding, "Wait until the wagon stops.");
            }

            if (HeroSwapContextRules.IsInCombat())
            {
                return HeroSwapResult.Fail(HeroSwapFailReason.InCombat, "Cannot swap during combat.");
            }

            if (HeroSwapContextRules.IsInDungeonScene())
            {
                return HeroSwapResult.Fail(HeroSwapFailReason.InDungeon, "Leave the dungeon before swapping.");
            }

            float remaining = HeroSwapCooldownBridge.GetRemainingSeconds();
            if (remaining > 0f)
            {
                string mmSs = HeroSwapCooldownBridge.FormatRemainingMmSs(remaining);
                return HeroSwapResult.Fail(HeroSwapFailReason.OnCooldown, $"Swap available in {mmSs}.");
            }

            if (!unlock.SetActiveHero(id))
            {
                return HeroSwapResult.Fail(HeroSwapFailReason.NotUnlocked, $"Could not set active hero {NameOf(id)}.");
            }

            int cooldownSeconds = ResolveSwapCooldownSeconds();
            HeroSwapCooldownBridge.StartCooldown(cooldownSeconds);
            HeroProgressionSaveBridge.CaptureAndSave();

            OnSwapSuccess?.Invoke(id);
            if (cooldownSeconds > 0)
            {
                OnSwapCooldownStarted?.Invoke(cooldownSeconds);
            }
            else
            {
                OnSwapCooldownEnded?.Invoke();
            }

            return HeroSwapResult.Ok($"Active hero: {NameOf(id)}");
        }

        // The player knows heroes by their names, not by their codes (owner 2026-12-26).
        internal static string NameOf(string id)
        {
            foreach (HeroRosterEntryJson hero in HeroProgressionDataCatalog.HeroRoster?.heroes ?? Array.Empty<HeroRosterEntryJson>())
            {
                if (hero != null && hero.id == id && !string.IsNullOrWhiteSpace(hero.name))
                {
                    return hero.name.Trim();
                }
            }

            return id;
        }

        public static int ResolveSwapCooldownSeconds()
        {
            HeroProgressionRootJson data = HeroProgressionDataCatalog.HeroProgression;
            int baseSeconds = data != null && data.swapCooldownSeconds > 0 ? data.swapCooldownSeconds : 600;
            return BuildingCityBuffCooldownBridge.ApplyReduction(baseSeconds);
        }

        public static void TickCooldownHud()
        {
            if (!HeroSwapCooldownBridge.IsCooldownActive())
            {
                return;
            }

            float remaining = HeroSwapCooldownBridge.GetRemainingSeconds();
            if (remaining <= 0f)
            {
                OnSwapCooldownEnded?.Invoke();
            }
        }
    }
}
