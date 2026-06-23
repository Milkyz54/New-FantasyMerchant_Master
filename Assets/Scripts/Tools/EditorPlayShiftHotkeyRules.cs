using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FantasyMerchant.Tools
{
    /// <summary>Shift+key — legacy Input Manager + Input System (project uses Both).</summary>
    public static class EditorPlayShiftHotkeyRules
    {
        private static readonly HashSet<KeyCode> s_keysPolledThisFrame = new HashSet<KeyCode>();
        private static readonly Dictionary<KeyCode, bool> s_comboHeldPreviousFrame = new Dictionary<KeyCode, bool>();

        public static bool IsShiftHeld()
        {
            bool viaInputSystem = false;
            if (Keyboard.current != null)
            {
                viaInputSystem = Keyboard.current.leftShiftKey.isPressed
                    || Keyboard.current.rightShiftKey.isPressed;
            }

            return viaInputSystem
                || Input.GetKey(KeyCode.LeftShift)
                || Input.GetKey(KeyCode.RightShift);
        }

        public static bool WasShiftComboPressedThisFrame(KeyCode key)
        {
            s_keysPolledThisFrame.Add(key);

            if (!IsShiftHeld())
            {
                return false;
            }

            bool viaInputSystem = false;
            if (Keyboard.current != null && TryMapKey(key, out Key inputKey))
            {
                var control = Keyboard.current[inputKey];
                viaInputSystem = control != null && control.wasPressedThisFrame;
            }

            bool nowHeld = IsShiftComboHeld(key);
            s_comboHeldPreviousFrame.TryGetValue(key, out bool prevHeld);
            bool viaEdge = nowHeld && !prevHeld;

            return viaInputSystem || viaEdge || Input.GetKeyDown(key);
        }

        public static void CommitComboHeldStates()
        {
            foreach (KeyCode key in s_keysPolledThisFrame)
            {
                s_comboHeldPreviousFrame[key] = IsShiftComboHeld(key);
            }

            s_keysPolledThisFrame.Clear();
        }

        public static bool IsShiftComboHeld(KeyCode key)
        {
            if (!IsShiftHeld())
            {
                return false;
            }

            bool viaInputSystem = false;
            if (Keyboard.current != null && TryMapKey(key, out Key inputKey))
            {
                var control = Keyboard.current[inputKey];
                viaInputSystem = control != null && control.isPressed;
            }

            return viaInputSystem || Input.GetKey(key);
        }

        private static bool TryMapKey(KeyCode keyCode, out Key key)
        {
            key = Key.None;
            string name = keyCode.ToString();
            if (name.StartsWith("Alpha"))
            {
                name = name.Substring(5);
            }

            return System.Enum.TryParse(name, true, out key);
        }
    }
}
