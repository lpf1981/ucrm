using System.Threading.Tasks;

namespace Umbrella.Data;

public interface IUmbrellaDbSchemaMigrator
{
    Task MigrateAsync();
}
