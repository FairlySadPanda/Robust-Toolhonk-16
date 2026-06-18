namespace Robust.Client.Graphics
{
    public readonly struct WindowContentScaleEventArgs
    {
        public WindowContentScaleEventArgs(IRobustWindow window)
        {
            Window = window;
        }

        public IRobustWindow Window { get; }
    }
}
