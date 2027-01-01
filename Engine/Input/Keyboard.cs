namespace Runtime.Input
{
    public class Keyboard
    {
        public static Keyboard Current { get; private set; } = new Keyboard();

        private Keyboard()
        {

        }

        private Dictionary<Key, bool> keyStates = new Dictionary<Key, bool>();

        // Keys pressed during this frame
        private List<Key> keysPressedThisFrame = new List<Key>();

        // Keys released during this frame
        private List<Key> keysReleasedThisFrame = new List<Key>();

        /// <summary>
        /// Update key state and track presses/releases per frame
        /// </summary>
        public void SetKeyState(Key key, bool pressed)
        {
            bool wasPressed = keyStates.ContainsKey(key) && keyStates[key];

            keyStates[key] = pressed;

            if (pressed && !wasPressed)
            {
                // Key went down this frame
                if (!keysPressedThisFrame.Contains(key))
                    keysPressedThisFrame.Add(key);

                OnAnyKeyPressed?.Invoke();
            }
            else if (!pressed && wasPressed)
            {
                // Key was released this frame
                if (!keysReleasedThisFrame.Contains(key))
                    keysReleasedThisFrame.Add(key);
            }
        }

        public event Action? OnAnyKeyPressed;

        /// <summary>
        /// Cleanup pressed/released states at end of frame
        /// </summary>
        public void EndOfFrame()
        {
            keysPressedThisFrame.Clear();
            keysReleasedThisFrame.Clear();
        }

        /// <summary>
        /// Is key currently pressed?
        /// </summary>
        public bool IsPressed(Key key)
        {
            return keyStates.ContainsKey(key) && keyStates[key];
        }

        /// <summary>
        /// Was key pressed this frame?
        /// </summary>
        public bool IsPressedThisFrame(Key key)
        {
            return keysPressedThisFrame.Contains(key);
        }

        /// <summary>
        /// Was key released this frame?
        /// </summary>
        public bool IsReleasedThisFrame(Key key)
        {
            return keysReleasedThisFrame.Contains(key);
        }
    }

    public enum KeyboardAxis
    {
        Horizontal,
        Vertical
    }
}
