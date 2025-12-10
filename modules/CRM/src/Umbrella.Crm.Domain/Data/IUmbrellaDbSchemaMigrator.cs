using System.Threading.Tasks;

namespace Umbrella.Crm.Data;

public interface IUmbrellaDbSchemaMigrator
{
    Task MigrateAsync();
}
