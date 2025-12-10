using Microsoft.AspNetCore.Builder;
using Umbrella;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();
await builder.RunAbpModuleAsync<UmbrellaWebTestModule>();

public partial class Program
{
}
