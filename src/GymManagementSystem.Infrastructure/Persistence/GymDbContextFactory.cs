using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GymManagementSystem.Infrastructure.Persistence;

public class GymDbContextFactory : IDesignTimeDbContextFactory<GymDbContext>
{
    public GymDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<GymDbContext>();

        optionsBuilder.UseSqlServer(
            "Server=localhost,1433;Database=GymManagementDb;User Id=sa;Password=GymPass_2026!Strong;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=true");

        return new GymDbContext(optionsBuilder.Options);
    }
}
