namespace Robust.Client.Graphics
{
    public readonly struct WindowDestroyedEventArgs
    {
        public IRobustWindow Window { get; }

        public WindowDestroyedEventArgs(IRobustWindow window)
        {
            Window = window;
        }
    }
}
