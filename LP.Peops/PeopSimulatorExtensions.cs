namespace LP.Peops;

public static class PeopSimulatorExtensions
{
    private static readonly Dictionary<string, PeopSimulator> Instances = new();
        
    public static PeopSimulator CreateSimulator(this PeopDescriptor descriptor)
    {
        var id = descriptor.Id;
        if (Instances.TryGetValue(id, out var simulator))
        {
            return simulator;
        }
        simulator = new PeopSimulator(descriptor);
        Instances.Add(id, simulator);
        return simulator;
    }
}