namespace dronerace.classes;

public class DroneModel(string name, int maxCheckpoint, int delayMs)
{
    public string Name { get; set; } = name;
    public int MaxCheckpoint { get; set; } = maxCheckpoint;
    public int DelayMs { get; set; } = delayMs;
}

