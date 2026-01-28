using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EFCore
{
    public class MarketplaceDBContextFactory : IDesignTimeDbContextFactory<MarketplaceDBContext>
    {
        public MarketplaceDBContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<MarketplaceDBContext>();
            optionsBuilder.UseSqlServer
                ("Server=DESKTOP-6RQVEB6\\HMID_HSI;Database=MarketplaceDBContext;Trusted_Connection=true;TrustServerCertificate=true;");

            return new MarketplaceDBContext(optionsBuilder.Options);
        }
    }
}
