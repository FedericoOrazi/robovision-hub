namespace RoboVision.Api.Models;

public class Telemetry
{

    public long Id { get; set; }

    public int RobotId { get; set; }

    public Robot Robot { get; set; } = null!;

    public DateTimeOffset Timestamp { get; set; }

    public int BatteryLevel { get; set; }

}

