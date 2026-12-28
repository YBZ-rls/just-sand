using GeoLib.Interfaces;

namespace RenderLib.Interfaces;

public interface IShapesRenderer : IDisposable
{
    /// <summary>
    /// Start drawing the shapes
    /// </summary>
    void Begin();

    /// <summary>
    /// Draw a given shape
    /// </summary>
    /// <param name="shape"></param>
    void DrawShape(IShape shape);

    /// <summary>
    /// Ends the drawing
    /// </summary>
    void End();
}