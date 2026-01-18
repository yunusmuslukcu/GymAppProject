using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GymAppDataAccess.Context
{
    public class GymDbContextFactory : IDesignTimeDbContextFactory<GymDbContext>
    {
        public GymDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<GymDbContext>();
            optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=GymAppDb;Trusted_Connection=True;TrustServerCertificate=True;");
            return new GymDbContext(optionsBuilder.Options);
        }
    }
}
