using Microsoft.EntityFrameworkCore;
using RoboVision.Api.Models;

namespace RoboVision.Api.Data;

public class RoboVisionDbContext : DbContext
{

    public RoboVisionDbContext(DbContextOptions<RoboVisionDbContext> options) : base(options)
    {
    }

    public DbSet<Robot> Robots => Set<Robot>();

    public DbSet<Telemetry> Telemetries => Set<Telemetry>();

}

