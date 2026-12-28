using GeoLib.Interfaces;
using GeoLib.Shapes;

namespace GeoLib;

/// <summary>
/// Shapes Factory layer, create and returns interfaces instead of raw 
/// > Mirrors native constructor behavior
/// </summary>
public class ShapesFactory
{

    public static IGrain CreateGrain(float x, float y)
    {
        return new Grain(x, y);
    }

    public static IGrain CreateGrain(float x, float y, Colour c)
    {
        return new Grain(x, y, c);
    }
}
