using System;

using Robust.Shared.Graphics;
using Robust.Shared.Map;
using Robust.Shared.Maths;

namespace Robust.Client.Graphics;

internal sealed class LoadedRenderTarget
{
    public bool IsWindow;
    public WindowId WindowId;
    public string? Name;

    public Vector2i Size;
    public bool IsSrgb;

    public bool FlipY;

    public RenderTargetColorFormat ColorFormat;

    // Remaining properties only apply if the render target is NOT a window.
    // Handle to the framebuffer object.
    public OpenGLHandle FramebufferHandle;

    // Handle to the loaded texture managing the color attachment.
    public Handle TextureHandle;

    // Renderbuffer handle
    public OpenGLHandle DepthStencilHandle;
    public long MemoryPressure;

    public TextureSampleParameters? SampleParameters;

    public required WeakReference<RenderTargetBase> Instance;
}

internal sealed class RenderTexture(Vector2i size, OwnedTexture texture, IWindowManagerInternal window, Handle handle): RenderTargetBase(window, handle), IRenderTexture
{
    public override Vector2i Size { get; } = size;
    public OwnedTexture Texture { get; } = texture;
    Texture IRenderTexture.Texture => Texture;

    protected override void Dispose(bool disposing)
    {
        if (Window.IsMainThread())
        {
            Window.DeleteRenderTexture(Handle);
        }
        else
        {
            DisposeDeferredImpl();
        }
    }

    protected override void DisposeDeferredImpl()
    {
        Window.GetRenderTargetDisposeQueue().Enqueue(Handle);
    }
}
