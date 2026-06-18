namespace Robust.Client.Graphics
{
    public readonly struct WindowRequestClosedEventArgs
    {
        public IRobustWindow Window { get; }

        public WindowRequestClosedEventArgs(IRobustWindow window)
        {
            Window = window;
        }
    }
}
