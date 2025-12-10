using System.Threading.Tasks;

namespace Umbrella.Crm.Settings
{
    public interface ICrmSettingAppService
    {
        Task<ContractSettins> GetContractAsync();

        Task<bool> SetContractAsync(ContractSettins input);

        Task<CustomerSettings> GetCustomerAsync();

        Task<bool> SetCustomerAsync(CustomerSettings input);
    }
}
