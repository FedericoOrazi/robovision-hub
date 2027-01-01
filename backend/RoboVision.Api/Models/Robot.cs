namespace RoboVision.Api.Models;

public class Robot
{

    public int Id { get; set; }

    public required string Name { get; set; }
    
    public List<Telemetry> Telemetries { get; set; } = new List<Telemetry>();

}
