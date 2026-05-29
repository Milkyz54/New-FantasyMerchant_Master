using System;

namespace FantasyMerchant.UI
{
    /// <summary>Maps interact keys to on-screen labels (§P1-B — PC round 1 + controller labels for tests).</summary>
    public static class InputKeyLabelBridge
    {
        public enum InteractionInputDevice
        {
            Keyboard,
            Controller,
            Mobile
        }

        public static string GetInteractKeyLabel(string interactKey, InteractionInputDevice device)
        {
            string key = string.IsNullOrWhiteSpace(interactKey) ? "E" : interactKey.Trim().ToUpperInvariant();
            switch (device)
            {
                case InteractionInputDevice.Controller:
                    if (key == "F")
                    {
                        return "[X]";
                    }

                    if (key == "H")
                    {
                        return "[Y]";
                    }

                    return "[A]";
                case InteractionInputDevice.Mobile:
                    return "Tap";
                default:
                    return "[" + char.ToUpperInvariant(key[0]) + (key.Length > 1 ? key.Substring(1) : string.Empty) + "]";
            }
        }

        public static InteractionInputDevice ResolveDevice(bool preferController, bool preferMobile)
        {
            if (preferMobile)
            {
                return InteractionInputDevice.Mobile;
            }

            if (preferController)
            {
                return InteractionInputDevice.Controller;
            }

            return InteractionInputDevice.Keyboard;
        }

        public static InteractionInputDevice ResolveDeviceFromJoysticks()
        {
            try
            {
                string[] names = UnityEngine.Input.GetJoystickNames();
                if (names != null)
                {
                    for (int i = 0; i < names.Length; i++)
                    {
                        if (!string.IsNullOrWhiteSpace(names[i]))
                        {
                            return InteractionInputDevice.Controller;
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Editor / headless — fall back to keyboard.
            }

            return InteractionInputDevice.Keyboard;
        }
    }
}
