namespace Robust.Client.Graphics
{
    public readonly struct WindowFocusedEventArgs
    {
        public WindowFocusedEventArgs(bool focused, IRobustWindow window)
        {
            Focused = focused;
            Window = window;
        }

        public bool Focused { get; }
        public IRobustWindow Window { get; }
    }
}
