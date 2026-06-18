using System;
using Robust.Shared.Maths;

namespace Robust.Client.Graphics;

internal sealed class LoadedTexture
{
    public OpenGLHandle OpenGLObject;
    public int Width;
    public int Height;
    public bool IsSrgb;
    public string? Name;
    public long MemoryPressure;
    public TexturePixelType TexturePixelType;

    public Vector2i Size => (Width, Height);
    public required WeakReference<OwnedTexture> TextureInstance;
}

internal enum TexturePixelType : byte
{
    RenderTarget = 0,
    Rgba32,
    A8,
    L8,
}
