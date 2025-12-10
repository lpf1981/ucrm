using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;
using SixLabors.ImageSharp;
using Umbrella.Cache;
using Umbrella.Cache.Infrastructure;
using Umbrella.Cache.Services;

namespace Umbrella;

public class Program
{
    public async static Task<int> Main(string[] args)
    {
        try
        {
            Log.Information("Starting Umbrella.HttpApi.Host.");
            var builder = WebApplication.CreateBuilder(args);
            builder.Host
                .AddAppSettingsSecretsJson()
                .UseAutofac()
                .UseSerilog((context, services, loggerConfiguration) =>
                {
                    loggerConfiguration
#if DEBUG
                        .MinimumLevel.Debug()
#else
                        .MinimumLevel.Information()
#endif
                        .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
                        .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
                        .Enrich.FromLogContext()
                        .WriteTo.Async(c => c.File(
                            "Logs/log-.txt", // 重要！这里要加 '-'
                            rollingInterval: RollingInterval.Day, // 按天分割日志
                            retainedFileCountLimit: 7, // 最多保留 7 天的日志
                            outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level}] {Message}{NewLine}{Exception}"
                        ))
                        .WriteTo.Async(c => c.Console());
                });
            // 注入 Identity 用户密码哈希服务
            builder.Services.AddScoped<IPasswordHasher<IdentityUser>, PasswordHasher<IdentityUser>>();
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.SameSite = SameSiteMode.None;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });
            // 注册多个命名 Redis 缓存配置
            var redisSection = builder.Configuration.GetSection("Redis");
            foreach (var child in redisSection.GetChildren())
            {
                var instanceName = child.Key;
                var options = child.Get<RedisInstanceOptions>();

                var configuration = $"{options.Host}:{options.Port},password={options.Password},defaultDatabase={options.Database}";

                builder.Services.Configure<RedisCacheOptions>(instanceName, cacheOptions =>
                {
                    cacheOptions.Configuration = configuration;
                });
            }

            builder.Services.AddSingleton<IRedisCacheFactory, RedisCacheFactory>();

            builder.Services.AddSingleton<IAbpMultiRedisCacheFactory, AbpMultiRedisCacheFactory>();
            builder.Services.AddTransient<ICacheTagManager, CacheTagManager>();

            await builder.AddApplicationAsync<UmbrellaHttpApiHostModule>();

            var app = builder.Build();
            //用来识别https请求
            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.XForwardedProto
            });
            if (!app.Environment.IsDevelopment())
            {
                app.UseHttpsRedirection();
            }

            await app.InitializeApplicationAsync();
            await app.RunAsync();
            return 0;
        }
        catch (Exception ex)
        {
            if (ex is HostAbortedException)
            {
                throw;
            }

            Log.Fatal(ex, "Host terminated unexpectedly!");
            return 1;
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }
}
