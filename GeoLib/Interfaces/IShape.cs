namespace GeoLib.Interfaces;

/// <summary>
/// Represents a geometric shape
/// </summary>
public interface IShape
{
    /// <summary>
    /// The vertices that make up the shape.
    /// The list of vertices is created automatically when the property is accessed and cached
    /// </summary>
    Vector[] Vertices { get; }

    /// <summary>
    /// The color of the shape
    /// </summary>
    Colour Colour { get; }
}
