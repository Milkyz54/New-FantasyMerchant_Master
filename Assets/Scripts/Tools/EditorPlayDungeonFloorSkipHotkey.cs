#if UNITY_EDITOR
using FantasyMerchant.Combat.Dungeon;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace FantasyMerchant.Tools
{
    /// <summary>
    /// TEMPORARY TEST TOOL — delete this one file when the deep floors have been checked.
    ///
    /// The owner asked for it to be removed after testing, and nothing else refers to it: it hosts
    /// itself, holds no shared state, and is wrapped in UNITY_EDITOR, so deleting the file removes it
    /// completely and it can never reach a player build even if it is forgotten.
    ///
    /// Why it exists: P2 put 30 monsters on floor 10 and P3 gave floors 2-10 their first drop rows,
    /// and neither can be seen without reaching those floors. There is no floor-skip anywhere in
    /// Tools, and the last playtest ended on floor 2, so the deepest content had no way to be looked
    /// at at all.
    ///
    /// <para>Keys (hold Shift, inside the Dungeon scene)</para>
    /// <list type="bullet">
    /// <item><c>Shift + .</c> — down one floor (deeper)</item>
    /// <item><c>Shift + ,</c> — back up one floor</item>
    /// <item><c>Shift + /</c> — straight to floor 10</item>
    /// </list>
    ///
    /// It does not teleport anything by itself. It calls the same
    /// <see cref="DungeonFloorAscendAuthority"/> stairs path the real stairs use, once per floor, so
    /// the floor is built exactly as it would be by walking there — spawn plan, pickup cleanup and
    /// player placement all included. A shortcut that set the floor number directly would show a
    /// floor no player can ever reach, which is worse than not testing at all.
    /// </summary>
    public static class EditorPlayDungeonFloorSkipHotkey
    {
        public const string DungeonSceneName = "Dungeon";

        private const string HostObjectName = "__EditorPlayDungeonFloorSkipHotkey";

        /// <summary>Clamped to the real floor range so a hotkey cannot ask for a floor that has no layout.</summary>
        public static int ResolveTargetFloor(int currentFloor, int delta)
        {
            return Mathf.Clamp(
                currentFloor + delta,
                DungeonFloorAscendRules.MinFloor,
                DungeonFloorAscendRules.MaxFloor);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Install()
        {
            if (!Application.isPlaying || GameObject.Find(HostObjectName) != null)
            {
                return;
            }

            GameObject host = new GameObject(HostObjectName);
            host.AddComponent<Host>();
            Object.DontDestroyOnLoad(host);
            Debug.Log(
                "[EditorPlayDungeonFloorSkipHotkey] TEST TOOL active in the Dungeon scene: " +
                "Shift+. deeper, Shift+, back up, Shift+/ to floor 10. Delete the file when done.");
        }

        /// <summary>
        /// Walks the real stairs transition one floor at a time until the target is reached. Returns
        /// the floor actually arrived at, which can fall short if a transition refuses.
        /// </summary>
        public static int TryGoToFloor(DungeonSystem dungeon, int targetFloor)
        {
            if (dungeon == null)
            {
                return 0;
            }

            int target = Mathf.Clamp(
                targetFloor, DungeonFloorAscendRules.MinFloor, DungeonFloorAscendRules.MaxFloor);

            // Bounded by the floor count so a transition that silently refuses cannot spin forever.
            for (int step = 0; step < DungeonFloorAscendRules.MaxFloor; step++)
            {
                int current = dungeon.CurrentFloor;
                if (current == target)
                {
                    break;
                }

                bool moved = current < target
                    ? DungeonFloorAscendAuthority.TryAscendViaStairs(dungeon)
                    : DungeonFloorAscendAuthority.TryDescendViaStairs(dungeon);

                if (!moved || dungeon.CurrentFloor == current)
                {
                    break;
                }
            }

            return dungeon.CurrentFloor;
        }

        private sealed class Host : MonoBehaviour
        {
            private void Update()
            {
                if (!string.Equals(
                        SceneManager.GetActiveScene().name,
                        DungeonSceneName,
                        System.StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                int delta = 0;
                bool toDeepest = false;

                if (WasShiftComboPressed(KeyCode.Period, Key.Period))
                {
                    delta = 1;
                }
                else if (WasShiftComboPressed(KeyCode.Comma, Key.Comma))
                {
                    delta = -1;
                }
                else if (WasShiftComboPressed(KeyCode.Slash, Key.Slash))
                {
                    toDeepest = true;
                }
                else
                {
                    return;
                }

                DungeonSystem dungeon = FindFirstObjectByType<DungeonSystem>(FindObjectsInactive.Include);
                if (dungeon == null)
                {
                    Debug.LogWarning("[EditorPlayDungeonFloorSkipHotkey] No DungeonSystem in this scene.");
                    return;
                }

                int from = dungeon.CurrentFloor;
                int target = toDeepest
                    ? DungeonFloorAscendRules.MaxFloor
                    : ResolveTargetFloor(from, delta);

                if (target == from)
                {
                    Debug.Log($"[EditorPlayDungeonFloorSkipHotkey] Already on floor {from}.");
                    return;
                }

                int arrived = TryGoToFloor(dungeon, target);
                Debug.Log(
                    arrived == target
                        ? $"[EditorPlayDungeonFloorSkipHotkey] Floor {from} → {arrived}."
                        : $"[EditorPlayDungeonFloorSkipHotkey] Floor {from} → {arrived}, wanted {target}.");
            }

            /// <summary>
            /// Edge detection kept local on purpose. EditorPlayShiftHotkeyRules keeps shared
            /// previous-frame state that is committed by EditorPlayShiftGrantHotkeyBridge, and that
            /// bridge returns early in the Dungeon scene — so its state is never committed here and a
            /// held key would read as pressed every frame. Both backends are polled directly instead,
            /// which also leaves nothing of this tool behind when the file is deleted.
            /// </summary>
            private static bool WasShiftComboPressed(KeyCode legacyKey, Key inputSystemKey)
            {
                Keyboard keyboard = Keyboard.current;
                if (keyboard != null)
                {
                    bool shift = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
                    var control = keyboard[inputSystemKey];
                    if (shift && control != null && control.wasPressedThisFrame)
                    {
                        return true;
                    }
                }

                return Input.GetKeyDown(legacyKey)
                    && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
            }
        }
    }
}
#endif
