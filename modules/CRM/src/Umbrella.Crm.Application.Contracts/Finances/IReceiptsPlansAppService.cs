using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    /// 回款计划业务类
    /// </summary>
    public interface IReceiptsPlansAppService : IApplicationService
    {

        /// <summary>
        /// 获取收款记录列表
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        Task<PagedResultDto<ReceiptsPlansDto>> GetPagedListAsync(PagedReceiptsPlansDto input);

        /// <summary>
        /// 添加项目关联项
        /// </summary>
        /// <param name="input">数据实体</param>
        /// <returns>返回添加的数据ID</returns>
        Task<Guid> CreateAsync(CreateReceiptsPlansDto input);

        /// <summary>
        /// 删除项目关联项
        /// </summary>
        /// <param name="id">关联项ID</param>
        /// <returns>成功返回true,否则false</returns>
        Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回数据</returns>
        Task<ReceiptsPlansDto> GetAsync(Guid id);

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <param name="input">更新的数据</param>
        /// <returns>跟新成功返回true,否则false</returns>
        Task<bool> UpdateAsync(ReceiptsPlansDto input);

        Task<int> GetRemindCount(Guid userId);
    }
}
