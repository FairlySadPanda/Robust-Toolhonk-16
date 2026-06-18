using System;

using Robust.Shared.Maths;

using SixLabors.ImageSharp.PixelFormats;

namespace Robust.Client.Graphics;

internal abstract class RenderTargetBase(IWindowManagerInternal window, Handle handle) : IRenderTarget
{
    protected readonly IWindowManagerInternal Window = window;
    private bool _disposed;

    public bool MakeGLFence;
    public nint LastGLSync;

    public abstract Vector2i Size { get; }

    public void CopyPixelsToMemory<T>(CopyPixelsDelegate<T> callback, UIBox2i? subRegion = null)
        where T : unmanaged, IPixel<T>
    {
        Window.CopyRenderTargetPixels(Handle, subRegion, callback);
    }

    public Handle Handle { get; } = handle;

    protected virtual void Dispose(bool disposing)
    {
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    public void DisposeDeferred()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        DisposeDeferredImpl();
        GC.SuppressFinalize(this);
    }

    protected virtual void DisposeDeferredImpl()
    {
    }

    ~RenderTargetBase()
    {
        Dispose(false);
    }
}
