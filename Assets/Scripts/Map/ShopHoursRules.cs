using FantasyMerchant.Ambient;

namespace FantasyMerchant.Map
{
    /// <summary>Every shop door opens at nine in the morning and closes at seven in the evening. Whoever is inside may finish.</summary>
    public static class ShopHoursRules
    {
        public const int OpenHour = 9;
        public const int CloseHour = 19;

        public static bool IsOpen(int hour) => hour >= OpenHour && hour < CloseHour;

        /// <summary>Where no clock runs, such as in a scene opened on its own, the shops stay open.</summary>
        public static bool OpenNow => !PedestrianGameTimeAuthority.TryGetTime(out int hour, out _) || IsOpen(hour);

        /// <summary>What the hero is told at a locked door.</summary>
        public static string Notice(int hour) => hour >= CloseHour
            ? "Sorry, we're closed. Please come back tomorrow!"
            : $"Sorry, we're closed. We open at {OpenHour}:00.";
    }
}
