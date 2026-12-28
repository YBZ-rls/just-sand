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
        if (g.X > Width || g.Y > Height || CheckOverlap(g))
            return;
        _grains.Add(g);
    }


    // returns true if new grain overlaps with one already on surface
    private bool CheckOverlap(IGrain g)
    {
        IGrain? gc = _grains.Find(grain => grain.X == g.X && grain.Y == g.Y);
        return !(gc == null);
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
        if (current.Y == _height)
            return [current.X, current.Y];
        bool isLeftBounds = current.X == 0;
        bool isRightBounds = current.X == _width;
        bool underAvailable = !CheckOverlap(ShapesFactory.CreateGrain(current.X, current.Y+1));
        bool leftAvailable = false;
        if (!isLeftBounds)
            leftAvailable = !CheckOverlap(ShapesFactory.CreateGrain(current.X - 1, current.Y + 1));
        bool rightAvailable = false;
        if (!isRightBounds)
            rightAvailable = !CheckOverlap(ShapesFactory.CreateGrain(current.X + 1, current.Y + 1));

        if (underAvailable)
            return [current.X, current.Y+1];
        float[] left = [current.X-1, current.Y+1];
        float[] right = [current.X + 1, current.Y + 1];
        if (leftAvailable && rightAvailable)
        {
            int rand = _r.Next(1);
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