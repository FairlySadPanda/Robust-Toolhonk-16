using System;

namespace Robust.Client.Graphics
{
    /// <summary>
    ///     Represents a handle to a cursor object.
    /// </summary>
    /// <remarks>
    ///     If disposed while the active cursor, the active cursor will be reset to the default arrow.
    ///
    ///     Note that you cannot dispose standard cursors gotten from <see cref="IWindowManager.GetStandardCursor"/>.
    /// </remarks>
    /// <seealso cref="IWindowManager.CreateCursor"/>
    /// <seealso cref="IWindowManager.GetStandardCursor"/>
    /// <seealso cref="IWindowManager.SetCursor"/>
    [NotContentImplementable]
    public interface ICursor : IDisposable
    {
    }
}
