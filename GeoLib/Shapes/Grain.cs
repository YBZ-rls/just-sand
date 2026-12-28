using GeoLib.Interfaces;

namespace GeoLib.Shapes;

internal class Grain: IGrain
{
    // top left x
    private float _x;
    /// <summary>
    /// Top Left X Coordinates of Grain
    /// </summary>
    public float X
    {
        get { return _x; }
        set { _x = MinBounds(value); }
    }

    // top left y
    private float _y;
    /// <summary>
    /// Gets or sets the Y-coordinate.
    /// </summary>
    /// <remarks>The value is adjusted to the minimum bounds when set.</remarks>
    public float Y
    {
        get { return _y; }
        set { _y = MinBounds(value); }
    }

    private float _width = DefaultValues.GRAIN_DEFAULT_SIZE;
    /// <summary>
    /// Width of grain, default 1
    /// </summary>
    public float Width
    {
        get { return _width; }
        private set { _width = value; }
    }

    private float _height = DefaultValues.GRAIN_DEFAULT_SIZE;
    /// <summary>
    /// Height of Grain, default 1
    /// </summary>
    public float Height
    {
        get { return _height; }
        set { _height = value; }
    }

    private Colour _color;
    /// <summary>
    /// Gets or sets the color.
    /// </summary>
    public Colour Colour
    {
        get { return _color; }
        set { _color = value; }
    }

    private Vector[] _vertices;

    /// <summary>
    /// Gets the vertices that define the shape.
    /// </summary>
    public Vector[] Vertices
    {
        get { return _vertices; }
    }

    public Grain(float x, float y, Colour c)
    {
        _x = x;
        _y = y;
        _color = new Colour(c);
        _vertices = GetVertices(_x, _y, _width, _height);
    }

    /// <summary>
    /// Public simple constructor with default color set
    /// </summary>
    /// <param name="x">X coordinate of Grain</param>
    /// <param name="y">Y coordinate of Grain</param>
    public Grain(float x, float y) : this(x,y,DefaultValues.GRAIN_DEFAULT_COLOUR) { }

    private static Vector[] GetVertices(float x, float y, float width, float height)
    {
        return
        [
            new(x, y),
            new(x+width, y),
            new(x, y+height),
            new(x+width, y+height)
        ];
    }

    private static float MinBounds(float value)
    {
        if (value < 0)
            throw new ArgumentException("Min value of position should be >= 0");
        return value;
    }
}
