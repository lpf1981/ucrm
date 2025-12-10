using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Umbrella.Crm.Data;

/* This is used if database provider does't define
 * IUmbrellaDbSchemaMigrator implementation.
 */
public class NullUmbrellaDbSchemaMigrator : IUmbrellaDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
