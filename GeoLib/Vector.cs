namespace GeoLib;

public struct Vector
{
    // backing x
    private float _x;
    /// <summary>
    /// Positional value X of Vector
    /// </summary>
    public float X
    {
        readonly get { return _x; }
        set { _x = value; }
    }

    // backing y
    private float _y;
    /// <summary>
    /// Positional value Y of Vector
    /// </summary>
    public float Y
    {
        readonly get { return _y; }
        set { _y = value; }
    }

    /// <summary>
    /// Vector constructor
    /// </summary>
    /// <param name="x">x value of vector</param>
    /// <param name="y">y value of vector</param>
    public Vector(float x, float y)
    {
        _x = x;
        _y = y;
    }

    /// <summary>
    /// Vector copy constructor
    /// </summary>
    /// <param name="v">Vector to copy</param>
    public Vector(Vector v) : this(v._x, v._y) { }

    /// <summary>
    /// Calculates the magnitude of a vector
    /// </summary>
    /// <param name="v">The vector whose magnitude to calculate</param>
    /// <returns>The magnitude of the vector</returns>
    public static float Magnitude(Vector v)
    {
        return MathF.Sqrt((v._x * v._x) + (v._y * v._y));
    }

    /// <summary>
    /// Returns a unit vector with the same direction as the specified vector
    /// </summary>
    /// <param name="v">The vector to normalize</param>
    /// <returns>A vector with a magnitude of 1</returns>
    public static Vector Normalize(Vector v)
    {
        return v / Magnitude(v);
    }

    /// <summary>
    /// Adds two vectors
    /// </summary>
    /// <param name="a">First vector</param>
    /// <param name="b">Second vector</param>
    /// <returns>A vector containing the sum of the corresponding components</returns>
    public static Vector operator +(Vector a, Vector b)
    {
        return new Vector(a._x + b._x, a._y + b._y);
    }

    /// <summary>
    /// Subtracts one vector from another
    /// </summary>
    /// <param name="a">The vector to subtract from</param>
    /// <param name="b">The vector to subtract</param>
    /// <returns>A vector containing the difference of the two vectors</returns>
    public static Vector operator -(Vector a, Vector b)
    {
        return new Vector(a._x - b._x, a._y - b._y);
    }

    /// <summary>
    /// Multiplies a vector by a scalar
    /// </summary>
    /// <param name="a">The vector to multiply</param>
    /// <param name="f">The scalar value</param>
    /// <returns>A vector whose components are multiplied by the scalar</returns>
    public static Vector operator *(Vector a, float f)
    {
        return new Vector(a._x * f, a._y * f);
    }

    /// <summary>
    /// Multiplies a vector by a scalar
    /// </summary>
    /// <param name="b">The vector to multiply</param>
    /// <param name="f">The scalar value</param>
    /// <returns>A vector whose components are multiplied by the scalar</returns>
    public static Vector operator *(float f, Vector b)
    {
        return b * f;
    }

    /// <summary>
    /// Divides a vector by a scalar
    /// </summary>
    /// <param name="a">The vector to divide</param>
    /// <param name="f">The scalar divisor</param>
    /// <returns>A vector whose components are divided by the scalar</returns>
    public static Vector operator /(Vector a, float f)
    {
        return new Vector(a._x / f, a._y / f);
    }

    public override readonly string ToString()
    {
        return $"<{_x}, {_y}>";
    }
}
