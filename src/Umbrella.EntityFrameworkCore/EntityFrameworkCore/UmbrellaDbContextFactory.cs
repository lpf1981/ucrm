using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Volo.Abp.Data;

namespace Umbrella.EntityFrameworkCore;

/* This class is needed for EF Core console commands
 * (like Add-Migration and Update-Database commands) */
public class UmbrellaDbContextFactory : IDesignTimeDbContextFactory<UmbrellaDbContext>
{
    public UmbrellaDbContext CreateDbContext(string[] args)
    {
        var configuration = BuildConfiguration();

        UmbrellaEfCoreEntityExtensionMappings.Configure();

        var builder = new DbContextOptionsBuilder<UmbrellaDbContext>()
            .UseMySql(configuration.GetConnectionString("Default"), MySqlServerVersion.LatestSupportedServerVersion, mysqlOptions =>
            {
                mysqlOptions.EnableRetryOnFailure(); // 事务失败时自动重试
                mysqlOptions.CommandTimeout(180);    // 设置命令超时时间为 180 秒
            });
        
        return new UmbrellaDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../Umbrella.DbMigrator/"))
            .AddJsonFile("appsettings.json", optional: false);

        return builder.Build();
    }
}
