using System;
using Robust.Shared.Graphics;

namespace Robust.Client.Graphics;

public readonly struct Handle(long value) : IEquatable<Handle>, IHandle
{
    public long Value { get; } = value;

    public static explicit operator Handle(long x)
    {
        return new Handle(x);
    }

    public static explicit operator long(Handle h)
    {
        return h.Value;
    }

    public bool Equals(Handle other)
    {
        return Value == other.Value;
    }

    public override bool Equals(object? obj)
    {
        return obj is Handle other && Equals(other);
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    public static bool operator ==(Handle left, Handle right)
    {
        return left.Value == right.Value;
    }

    public static bool operator !=(Handle left, Handle right)
    {
        return left.Value != right.Value;
    }

    public override string ToString()
    {
        return $"Handle {Value}";
    }
}
