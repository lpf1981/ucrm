using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Umbrella.Data;
using Volo.Abp.DependencyInjection;

namespace Umbrella.EntityFrameworkCore;

public class EntityFrameworkCoreUmbrellaDbSchemaMigrator
    : IUmbrellaDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreUmbrellaDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the UmbrellaDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<UmbrellaDbContext>()
            .Database
            .MigrateAsync();
    }
}
