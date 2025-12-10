using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Umbrella.Users
{
    public interface IAccountAppService : IApplicationService
    {
        Task<LoginOutputDto> Login(LoginInputDto login);
    }
}
