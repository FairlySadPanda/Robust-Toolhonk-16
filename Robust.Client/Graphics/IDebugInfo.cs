namespace Robust.Client.Graphics
{
    internal interface IDebugInfo
    {
        OpenGLVersion OpenGLVersion { get; }

        string Renderer { get; }
        string Vendor { get; }
        string VersionString { get; }
        bool Overriding { get; }
        string WindowingApi { get; }
    }
}
