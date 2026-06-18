using Robust.Shared.Maths;

namespace Robust.Client.Graphics
{
    public readonly struct WindowResizedEventArgs
    {
        public WindowResizedEventArgs(Vector2i oldSize, Vector2i newSize, IRobustWindow window)
        {
            OldSize = oldSize;
            NewSize = newSize;
            Window = window;
        }

        public Vector2i OldSize { get; }
        public Vector2i NewSize { get; }
        public IRobustWindow Window { get; }
    }
}
