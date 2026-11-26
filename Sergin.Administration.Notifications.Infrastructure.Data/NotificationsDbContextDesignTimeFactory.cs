using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Sergin.Administration.Notifications.Infrastructure.Data;

internal sealed class NotificationsDbContextDesignTimeFactory() : IDesignTimeDbContextFactory<NotificationsDbContext>
{
    public NotificationsDbContext CreateDbContext(string[] args)
    {
        IConfigurationRoot configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.Development.json", false, false)
            .Build();

        string connectionString = configuration.GetSection("Sergin").GetConnectionString("Database");

        var optionBuilder = new DbContextOptionsBuilder<NotificationsDbContext>();

        optionBuilder
            .UseNpgsql(connectionString,
                    sqlOptions => sqlOptions
                    .MigrationsHistoryTable(HistoryRepository.DefaultTableName, NotificationsDbContext.Schema))
            .UseSnakeCaseNamingConvention();

        return new NotificationsDbContext(optionBuilder.Options);
    }
}
