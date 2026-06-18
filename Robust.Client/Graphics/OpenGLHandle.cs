using System;
using JetBrains.Annotations;

namespace Robust.Client.Graphics;

// Go through the commit log if you wanna find why this struct exists.
// And why there's no implicit operator.
/// <summary>
///     Basically just a handle around the integer object handles returned by OpenGL.
/// </summary>
[PublicAPI]
internal struct OpenGLHandle : IEquatable<OpenGLHandle>
{
    public readonly uint Handle;

    public OpenGLHandle(int handle) : this((uint)handle)
    {
    }

    public OpenGLHandle(uint handle)
    {
        Handle = handle;
    }

    public bool Equals(OpenGLHandle other)
    {
        return Handle == other.Handle;
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        return obj is OpenGLHandle other && Equals(other);
    }

    public override int GetHashCode()
    {
        return Handle.GetHashCode();
    }

    public override string ToString()
    {
        return $"{nameof(OpenGLHandle)}: {Handle}";
    }

    public static bool operator ==(OpenGLHandle a, OpenGLHandle b)
    {
        return a.Handle == b.Handle;
    }

    public static bool operator !=(OpenGLHandle a, OpenGLHandle b)
    {
        return a.Handle != b.Handle;
    }
}
