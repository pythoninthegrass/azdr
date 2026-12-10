namespace AzureDreamsReimagined
{
    /// <summary>Hold-to-skip timer for the floor 40 Beldo scenes: a hold counts only if it began while skipping was allowed.</summary>
    public struct BeldoSkipHold
    {
        private float _held;
        private bool _needsRelease;

        public float Progress(float holdSeconds) => holdSeconds > 0f ? UnityEngine.Mathf.Clamp01(_held / holdSeconds) : 0f;

        /// <summary>A Cancel already down must be let go before it can start a skip.</summary>
        public void RequireRelease() => _needsRelease = true;

        public void Reset()
        {
            _held = 0f;
            _needsRelease = false;
        }

        /// <summary>Returns true on the frame the hold reaches the limit; the same hold never triggers twice.</summary>
        public bool Update(bool pressed, bool canSkip, float deltaTime, float holdSeconds)
        {
            if (!pressed)
            {
                _held = 0f;
                _needsRelease = false;
                return false;
            }
            if (!canSkip) _needsRelease = true;
            if (_needsRelease)
            {
                _held = 0f;
                return false;
            }
            _held += deltaTime;
            if (_held < holdSeconds) return false;
            _held = 0f;
            _needsRelease = true;
            return true;
        }
    }
}
