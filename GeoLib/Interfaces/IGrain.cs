namespace GeoLib.Interfaces;

public interface IGrain : IShape
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Width { get; }
    public float Height { get; }
}
