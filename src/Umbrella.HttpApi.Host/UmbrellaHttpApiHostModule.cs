using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Cors;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Extensions.DependencyInjection;
using OpenIddict.Validation.AspNetCore;
using OpenIddict.Server.AspNetCore;
using Umbrella.EntityFrameworkCore;
using Umbrella.MultiTenancy;
using Microsoft.OpenApi.Models;
using Volo.Abp;
using Volo.Abp.Account.Web;
using Volo.Abp.AspNetCore.MultiTenancy;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;
using Microsoft.AspNetCore.Hosting;
using Volo.Abp.AspNetCore.Serilog;
using Volo.Abp.OpenIddict;
using Volo.Abp.Swashbuckle;
using Volo.Abp.Security.Claims;
using Swashbuckle.AspNetCore.SwaggerUI;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;
using SixLabors.ImageSharp;
using Umbrella.Crm;
using Umbrella.Crm.EntityFrameworkCore;
using Volo.Abp.Castle;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;

namespace Umbrella;


[DependsOn(
    typeof(UmbrellaHttpApiModule),
    typeof(AbpAutofacModule),
    typeof(AbpAspNetCoreMultiTenancyModule),
    typeof(UmbrellaApplicationModule),
    typeof(UmbrellaEntityFrameworkCoreModule),
    typeof(AbpAccountWebOpenIddictModule),
    typeof(AbpSwashbuckleModule),
    typeof(AbpAspNetCoreSerilogModule),
    typeof(CrmHttpApiModule),
    typeof(CrmApplicationModule),
    typeof(CrmEntityFrameworkCoreModule),
    typeof(AbpCastleCoreModule)
    )]
public class UmbrellaHttpApiHostModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        var hostingEnvironment = context.Services.GetHostingEnvironment();
        var configuration = context.Services.GetConfiguration();
        var phrase = configuration["StringEncryption:DefaultPassPhrase"];
        PreConfigure<OpenIddictBuilder>(builder =>
        {
            builder.AddValidation(options =>
            {
                options.AddAudiences("Umbrella");
                options.UseLocalServer();
                options.UseAspNetCore();
            });
        });

        PreConfigure<OpenIddictServerBuilder>(builder =>
        {

            builder.SetAccessTokenLifetime(TimeSpan.FromDays(30));
            builder.SetIdentityTokenLifetime(TimeSpan.FromDays(30));
            builder.SetRefreshTokenLifetime(TimeSpan.FromDays(30));

            builder.AllowAuthorizationCodeFlow().AllowClientCredentialsFlow().AllowRefreshTokenFlow().AllowPasswordFlow().AcceptAnonymousClients();
            builder.RegisterScopes("Umbrella", "offline_access");
            builder.SetAuthorizationEndpointUris("/connect/authorize")
                   .SetTokenEndpointUris("/connect/token")
                   .SetLogoutEndpointUris("/connect/logout")
               .AddDevelopmentEncryptionCertificate()
               .AddDevelopmentSigningCertificate()
               .AddEphemeralSigningKey()
               .UseAspNetCore()
               .EnableTokenEndpointPassthrough();
        });


        if (!hostingEnvironment.IsDevelopment())
        {

            PreConfigure<AbpOpenIddictAspNetCoreOptions>(options =>
            {
                options.AddDevelopmentEncryptionAndSigningCertificate = false;
            });

            PreConfigure<OpenIddictServerBuilder>(builder =>
            {
                builder.AddSigningCertificate(GetSigningCertificate(hostingEnvironment, phrase));
                //builder.AddEncryptionCertificate(GetSigningCertificate(hostingEnvironment, phrase));
                builder.SetIssuer(new Uri(configuration["AuthServer:Authority"]));
            });
        }
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var configuration = context.Services.GetConfiguration();
        var hostingEnvironment = context.Services.GetHostingEnvironment();

        if (!configuration.GetValue<bool>("App:DisablePII"))
        {
            Microsoft.IdentityModel.Logging.IdentityModelEventSource.ShowPII = true;
        }

        if (!configuration.GetValue<bool>("AuthServer:RequireHttpsMetadata"))
        {
            Configure<OpenIddictServerAspNetCoreOptions>(options =>
            {
                options.DisableTransportSecurityRequirement = true;
            });
        }
        ConfigureAuthentication(context);

        context.Services.AddControllers()
            .AddNewtonsoftJson(options =>
            {
                //options.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.DefaultContractResolver(); // 保留属性大小写
                options.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver();
            });

        ConfigureConventionalControllers();
        // 控制是否显示 Swagger
        if (hostingEnvironment.IsDevelopment())
        {
            ConfigureSwagger(context, configuration);
        }
        ConfigureVirtualFileSystem(context);
        ConfigureCors(context, configuration);

        context.Services.AddTransient<IRepository<IdentityUserOrganizationUnit>, EfCoreRepository<UmbrellaDbContext, IdentityUserOrganizationUnit>>();

    }

    private X509Certificate2 GetSigningCertificate(IWebHostEnvironment hostingEnv, string phrase)
    {
        var fileName = "authserver.pfx";
        var passPhrase = phrase;
        var file = Path.Combine(hostingEnv.ContentRootPath, fileName);

        if (!File.Exists(file))
        {
            throw new FileNotFoundException($"Signing Certificate couldn't found: {file}");
        }

        return new X509Certificate2(file, passPhrase);
    }

    private void ConfigureAuthentication(ServiceConfigurationContext context)
    {
        context.Services.ForwardIdentityAuthenticationForBearer(OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme);
        context.Services.Configure<AbpClaimsPrincipalFactoryOptions>(options =>
        {
            options.IsDynamicClaimsEnabled = true;
        });
    }

    private void ConfigureVirtualFileSystem(ServiceConfigurationContext context)
    {
        var hostingEnvironment = context.Services.GetHostingEnvironment();

        if (hostingEnvironment.IsDevelopment())
        {
            Configure<AbpVirtualFileSystemOptions>(options =>
            {
                options.FileSets.ReplaceEmbeddedByPhysical<UmbrellaDomainSharedModule>(Path.Combine(hostingEnvironment.ContentRootPath, $"..{Path.DirectorySeparatorChar}Umbrella.Domain.Shared"));
                options.FileSets.ReplaceEmbeddedByPhysical<UmbrellaDomainModule>(Path.Combine(hostingEnvironment.ContentRootPath, $"..{Path.DirectorySeparatorChar}Umbrella.Domain"));
                options.FileSets.ReplaceEmbeddedByPhysical<UmbrellaApplicationContractsModule>(Path.Combine(hostingEnvironment.ContentRootPath, $"..{Path.DirectorySeparatorChar}Umbrella.Application.Contracts"));
                options.FileSets.ReplaceEmbeddedByPhysical<UmbrellaApplicationModule>(Path.Combine(hostingEnvironment.ContentRootPath, $"..{Path.DirectorySeparatorChar}Umbrella.Application"));
            });
        }
    }

    private void ConfigureConventionalControllers()
    {
        Configure<AbpAspNetCoreMvcOptions>(options =>
        {
            options.ConventionalControllers.Create(typeof(UmbrellaApplicationModule).Assembly);
        });
    }

    private static void ConfigureSwagger(ServiceConfigurationContext context, IConfiguration configuration)
    {
        context.Services.AddAbpSwaggerGenWithOAuth(
            configuration["AuthServer:Authority"]!,
            new Dictionary<string, string>
            {
                    {"Umbrella", "Umbrella API"}
            },
            options =>
            {

                options.SwaggerDoc("Crm.Admin", new OpenApiInfo { Title = "Crm后台", Version = "V0.01" });   // 分组显示
                options.SwaggerDoc("Crm.Api", new OpenApiInfo { Title = "Crm Api", Version = "V0.01" });   // 分组显示
                options.SwaggerDoc("Crm.Host", new OpenApiInfo { Title = "Crm租户", Version = "V0.01" });   // 分组显示

                options.SwaggerDoc("Core.Admin", new OpenApiInfo { Title = "核心模块后端", Version = "V0.01" });   // 分组显示
                options.SwaggerDoc("Core.Api", new OpenApiInfo { Title = "核心模块前端", Version = "V0.01" });   // 分组显示
                options.SwaggerDoc("Core.Host", new OpenApiInfo { Title = "核心模块租户", Version = "V0.01" });   // 分组显示

                options.SwaggerDoc("v1", new OpenApiInfo { Title = "Umbrella API", Version = "v1" });
                //var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                //options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));

                options.DocInclusionPredicate((docName, apiDes) =>
                {
                    if (!apiDes.TryGetMethodInfo(out MethodInfo method))
                    {
                        return false;
                    }

                    var version = method.DeclaringType.GetCustomAttributes(true).OfType<ApiExplorerSettingsAttribute>().Select(m => m.GroupName);
                    if (docName == "v1" && !version.Any())
                    {
                        return true;
                    }

                    var actionVersion = method.GetCustomAttributes(true).OfType<ApiExplorerSettingsAttribute>().Select(m => m.GroupName);
                    if (actionVersion.Any())
                    {
                        return actionVersion.Any(v => v == docName);
                    }

                    return version.Any(v => v == docName);
                });
            });
    }

    private void ConfigureCors(ServiceConfigurationContext context, IConfiguration configuration)
    {
        context.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(builder =>
            {
                builder
                    .WithOrigins(
                        configuration["App:CorsOrigins"]?
                            .Split(",", StringSplitOptions.RemoveEmptyEntries)
                            .Select(o => o.Trim().RemovePostFix("/"))
                            .ToArray() ?? Array.Empty<string>()
                    )
                    .WithAbpExposedHeaders()
                    .SetIsOriginAllowedToAllowWildcardSubdomains()
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });

        });
    }

    public override async void OnApplicationInitialization(ApplicationInitializationContext context)
    {
        var app = context.GetApplicationBuilder();

        var env = context.GetEnvironment();

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseAbpRequestLocalization();

        //if (!env.IsDevelopment())
        //{
        //    app.UseErrorPage();
        //}

        app.UseAbpSecurityHeaders();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseCors();
        app.UseAuthentication();
        app.UseAbpOpenIddictValidation();

        if (MultiTenancyConsts.IsEnabled)
        {
            app.UseMultiTenancy();
        }

        app.UseUnitOfWork();
        app.UseDynamicClaims();
        app.UseAuthorization();
        if (env.IsDevelopment())
        {
            app.UseSwagger();
            app.UseAbpSwaggerUI(options =>
            {

                options.SwaggerEndpoint($"/swagger/Crm.Admin/swagger.json", "crm后台 V0.0.1");  // 分组显示
                options.SwaggerEndpoint($"/swagger/Crm.Api/swagger.json", "crm前端 V0.0.1");  // 分组显示

                options.SwaggerEndpoint($"/swagger/Core.Admin/swagger.json", "核心模块后端 V0.0.1");  // 分组显示
                options.SwaggerEndpoint($"/swagger/Core.Api/swagger.json", "核心模块前端 V0.0.1");  // 分组显示
                options.SwaggerEndpoint($"/swagger/Core.Host/swagger.json", "框架租户端 V0.0.1");  // 分组显示

                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Umbrella API");

                options.DocExpansion(DocExpansion.None);
                options.DefaultModelsExpandDepth(-1);
            });
        }
        app.UseAuditing();
        app.UseAbpSerilogEnrichers();
        app.UseConfiguredEndpoints();

        //// Host 修复权限
        //using (var scope = context.ServiceProvider.CreateScope())
        //{
        //    var currentTenant = scope.ServiceProvider.GetRequiredService<ICurrentTenant>();

        //    using (currentTenant.Change(null)) // 切回 Host
        //    {
        //        var repair = scope.ServiceProvider.GetRequiredService<RepairHostAdminPermissions>();
        //        await repair.RepairAsync();
        //    }
        //}
    }

}
