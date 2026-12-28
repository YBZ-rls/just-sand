using GeoLib.Interfaces;

namespace SandsSimulation.Interfaces;

public interface ISurface
{
    /// <summary>
    /// Width of the surface
    /// </summary>
    int Width { get; }
    /// <summary>
    /// Height of the surface
    /// </summary>
    int Height { get; }

    /// <summary>
    /// Grains on the Surface
    /// </summary>
    List<IGrain> Grains { get; }

    /// <summary>
    /// Adds new Grain to surface
    /// </summary>
    /// <param name="grain">The new grain to be added to the surface</param>
    void AddGrain(IGrain grain);

    /// <summary>
    /// Updates the surface with next frame
    /// </summary>
    void Update();

    /// <summary>
    /// Clears the surface of all the paint drops
    /// </summary>
    void Clear();
}