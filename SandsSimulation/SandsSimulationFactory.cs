using SandsSimulation.Interfaces;

namespace SandsSimulation;

public class SandsSimulationFactory
{
    public static ISurface CreateSurface(int width, int height)
    {
        return new Surface(width, height);
    }
}
