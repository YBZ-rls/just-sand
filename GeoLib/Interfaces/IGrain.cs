namespace GeoLib.Interfaces;

public interface IGrain : IShape
{
    public float X { get; }
    public float Y { get; }
    public float Width { get; }
    public float Height { get; }
}
