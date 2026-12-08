#if AZDR_HARNESS
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace AzureDreams.Harness
{
    public static class HarnessKeys
    {
        // Null on success, otherwise why the name is refused.
        public static string Resolve(string name, out Key key)
        {
            key = Key.None;
            var text = (name ?? string.Empty).Trim();
            if (text.Equals("return", StringComparison.OrdinalIgnoreCase)) text = "Enter";
            else if (text.Equals("up", StringComparison.OrdinalIgnoreCase)) text = "UpArrow";
            else if (text.Equals("down", StringComparison.OrdinalIgnoreCase)) text = "DownArrow";
            else if (text.Equals("left", StringComparison.OrdinalIgnoreCase)) text = "LeftArrow";
            else if (text.Equals("right", StringComparison.OrdinalIgnoreCase)) text = "RightArrow";
            if (text.Length == 0 || !Enum.TryParse(text, true, out key) || !Enum.IsDefined(typeof(Key), key) || key == Key.None || key.ToString() == "IMESelected")
            {
                key = Key.None;
                return $"unknown key \"{name}\"";
            }

            return null;
        }
    }

    // Holds one key on the keyboard device for a number of frames, then releases it; Tick runs once per frame.
    public static class HarnessKeyDriver
    {
        private static Key _held = Key.None;
        private static int _framesLeft;
        private static GameObject _runner;

        public static string Press(Key key, int frames)
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return "no keyboard device";
            if (_held != Key.None) return $"key {_held} is already held";
            _held = key;
            _framesLeft = frames;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
            EnsureRunner();
            return null;
        }

        public static void Tick()
        {
            if (_held == Key.None) return;
            if (--_framesLeft > 0) return;
            if (Keyboard.current != null) InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
            _held = Key.None;
        }

        // Test hook: drops any held key without sending a release.
        public static void Reset()
        {
            _held = Key.None;
            _framesLeft = 0;
        }

        private static void EnsureRunner()
        {
            if (_runner || !Application.isPlaying) return;
            _runner = new GameObject("Harness key driver") { hideFlags = HideFlags.HideAndDontSave };
            UnityEngine.Object.DontDestroyOnLoad(_runner);
            _runner.AddComponent<Runner>();
        }

        private sealed class Runner : MonoBehaviour
        {
            private void Update() => Tick();
        }
    }
}
#endif
