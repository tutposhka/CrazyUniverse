using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CrazyUniverse.Core
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<CrazyUniverseDbContext>
    {
        public CrazyUniverseDbContext CreateDbContext(string[] args)
        {
            string connectionString =
                @"Server=(localdb)\MSSQLLocalDB;Database=CrazyUniverseEfDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

            var options = new DbContextOptionsBuilder<CrazyUniverseDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            return new CrazyUniverseDbContext(options);
        }
    }
}