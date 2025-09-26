using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;

namespace WellnessApi.Data
{
    //public class WellnessDbContextFactory : IDesignTimeDbContextFactory<WellnessDbContext>
    //{
    //    public WellnessDbContext CreateDbContext(string[] args)
    //    {
    //        var configuration = new ConfigurationBuilder()
    //            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory()))
    //            .AddJsonFile("appsettings.json", optional: false)
    //            .Build();

    //        var optionsBuilder = new DbContextOptionsBuilder<WellnessDbContext>();
    //        optionsBuilder.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));

    //        return new WellnessDbContext(optionsBuilder.Options);
    //    }
    //}
}
