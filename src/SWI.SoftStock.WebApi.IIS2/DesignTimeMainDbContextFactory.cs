using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using SWI.SoftStock.ServerApps.DataModel2;

namespace SWI.SoftStock.WebApi.IIS2
{
    public sealed class DesignTimeMainDbContextFactory : IDesignTimeDbContextFactory<MainDbContext>
    {
        public MainDbContext CreateDbContext(string[] args)
        {
            var connectionString = Environment.GetEnvironmentVariable("SAMSTARTER_DB_CONNECTION")
                ?? "Server=localhost\\MSSQLSERVER01;Database=SamStarter;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True";

            var options = new DbContextOptionsBuilder<MainDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            return new MainDbContext(options);
        }
    }
}