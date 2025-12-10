using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm.Sales
{
    public interface ISalesClueAppService : IApplicationService
    {
        /// <summary>
        /// 创建线索
        /// </summary>
        /// <param name="input">线索</param>
        /// <returns>返回添加成功的数据</returns>
        Task<Guid> CreateAsync(CreateSalesClueDto input);

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>返回更新的结果</returns>
        Task<bool> UpdateAsync(SalesClueDto input);

        /// <summary>
        /// 删除线索
        /// </summary>
        /// <param name="oppId">数据ID</param>
        /// <returns>成功返回-true,否则-false</returns>
        Task<bool> DeleteAsync(Guid oppId);
    }
}
