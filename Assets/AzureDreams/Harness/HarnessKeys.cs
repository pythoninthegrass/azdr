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

    // Holds one key on the keyboard device for a number of frames or milliseconds, then releases it; Tick runs once per frame.
    public static class HarnessKeyDriver
    {
        private static Key _held = Key.None;
        private static int _framesLeft;
        private static float _secondsLeft;
        private static bool _timed;
        private static GameObject _runner;

        // A positive milliseconds counts unscaled seconds, the clock the game's hold-to-skip uses; otherwise frames count.
        public static string Press(Key key, int frames, int milliseconds = 0)
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return "no keyboard device";
            if (_held != Key.None) return $"key {_held} is already held";
            _held = key;
            _timed = milliseconds > 0;
            _framesLeft = frames;
            _secondsLeft = milliseconds / 1000f;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
            EnsureRunner();
            return null;
        }

        public static void Tick(float unscaledDeltaSeconds = 0f)
        {
            if (_held == Key.None) return;
            if (_timed)
            {
                _secondsLeft -= unscaledDeltaSeconds;
                if (_secondsLeft > 0f) return;
            }
            else if (--_framesLeft > 0) return;
            if (Keyboard.current != null) InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
            _held = Key.None;
        }

        // Test hook: drops any held key without sending a release.
        public static void Reset()
        {
            _held = Key.None;
            _framesLeft = 0;
            _secondsLeft = 0f;
            _timed = false;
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
            private void Update() => Tick(Time.unscaledDeltaTime);
        }
    }
}
#endif
