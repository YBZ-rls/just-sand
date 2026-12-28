using GeoLib;
using GeoLib.Interfaces;
using SandsSimulation.Interfaces;
using System.Diagnostics;

namespace SandsSimulation;

internal class Surface : ISurface
{
    // backing width
    private int _width;
    /// <summary>
    /// Width of Surface
    /// </summary>
    public int Width
    {
        get { return _width; }
        private set { _width = MinSizeCheck(value); }
    }

    // backing height
    private int _height;
    /// <summary>
    /// Height of Surface
    /// </summary>
    public int Height
    {
        get { return _height; }
        private set { _height = MinSizeCheck(value); }
    }

    // ensures width and height are not less than 0
    private static int MinSizeCheck(int value)
    {
        if (value <= 0)
            throw new ArgumentException("Height and Width Must be a Positive Integer");
        return value;
    }

    private List<IGrain> _grains= [];
    public List<IGrain> Grains
    {
        get { return _grains; }
        private set { _grains = value; }
    }

    public Surface(int width, int height)
    {
        _width = width;
        _height = height;
    }

    /// <summary>
    /// Clears surface of all items
    /// </summary>
    public void Clear() { _grains = []; }

    /// <summary>
    /// Adds new Grain to surface
    /// </summary>
    /// <param name="g"></param>
    public void AddGrain(IGrain g)
    {
        if (g.X < 0 || g.Y < 0 || g.X + g.Width > Width || g.Y + g.Height > Height || CheckOverlap(g))
            return;
        _grains.Add(g);
    }


    // returns true if new grain overlaps with one already on surface
    private bool CheckOverlap(IGrain g, IGrain? exclude = null)
    {
        return CheckOverlap(g.X, g.Y, g.Width, g.Height, exclude ?? g);

    }

    private bool CheckOverlap(float x, float y, float width, float height, IGrain? exclude = null)
    {
        foreach(IGrain grain in _grains)
        {
            if (ReferenceEquals(grain, exclude))
                continue;
            if (
                x < grain.X + grain.Width &&
                x + width > grain.X &&
                y < grain.Y + grain.Height &&
                y + height > grain.Y
                )
                return true;
        }
        return false;
    }

    /// <summary>
    /// Updates Surface grains with next position
    /// </summary>
    public void Update()
    {
        for (int t = 0; t < _grains.Count; t++)
        {
            float[] newPos = GetNewPosition(t);
            _grains[t].X = newPos[0];
            _grains[t].Y = newPos[1];
        }
    }

    private readonly static Random _r = new();
    private float[] GetNewPosition(int index)
    {
        Debug.Assert(_grains.Count > index && 0 <= index);
        IGrain current = _grains.ElementAt(index);
        if (current.Y + current.Height >= _height)
            return [current.X, current.Y];
        bool isLeftBounds = current.X - current.Width < 0;
        bool isRightBounds = current.X + current.Width + current.Width > _width;
        bool underAvailable = !CheckOverlap(current.X, current.Y + 1, current.Width, current.Height, current);

        bool leftAvailable = false;
        if (!isLeftBounds)
            leftAvailable = !CheckOverlap(current.X - current.Width, current.Y + current.Height, current.Width, current.Height, current);
        bool rightAvailable = false;
        if (!isRightBounds)
            rightAvailable = !CheckOverlap(current.X + current.Width, current.Y + current.Height, current.Width, current.Height, current);

        if (underAvailable)
            return [current.X, current.Y+1];
        float[] left = [current.X-current.Width, current.Y+current.Height];
        float[] right = [current.X + current.Width, current.Y + current.Height];
        if (leftAvailable && rightAvailable)
        {
            int rand = _r.Next(2);
            if (rand == 0)
                return left;
            else
                return right;
        } 
        else if (!leftAvailable && rightAvailable)
        {
            return right;
        }
        else if (leftAvailable && !rightAvailable)
        {
            return left;
        }
        return [current.X, current.Y];
    }
}