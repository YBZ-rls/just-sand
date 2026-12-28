namespace GeoLib;

public class Colour(int r, int g, int b)
{
    // red
    private int _r = MinMaxValue(r);
    /// <summary>
    /// Red value of color
    /// </summary>
    public int Red
    {
        get { return _r; }
        set { _r = MinMaxValue(value); }
    }

    // green
    private int _g = MinMaxValue(g);
    /// <summary>
    /// Green value of color
    /// </summary>
    public int Green
    {
        get { return _g; }
        set { _g = MinMaxValue(value); }
    }

    // blue
    private int _b = MinMaxValue(b);
    /// <summary>
    /// Blue value of color
    /// </summary>
    public int Blue
    {
        get { return _b; }
        set { _b = MinMaxValue(value); }
    }

    // Ensures range of RGB color values to be within 0 to 255
    private static int MinMaxValue(int value)
    {
        if (value < 0)
            return 0;
        else if (value > 255)
            return 255;
        return value;
    }

    /// <summary>
    /// Copy constructor
    /// </summary>
    /// <param name="c">Copy Colour</param>
    public Colour(Colour c) : this(c._r, c._g, c._b) { }

    public override string ToString()
    {
        return $"{{R:{_r}, G:{_g}, B:{_b}}}";
    }
}
