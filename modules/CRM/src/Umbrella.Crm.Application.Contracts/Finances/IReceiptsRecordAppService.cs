/**
* ┌──────────────────────────────────────────────────────────────┐
* │　Copyright (C) 2020 深圳清溪科技有限公司
* │  描    述：报表的接口类
* │　作    者：David.Liu
* │
* │　版    本：1.0
* │　创建时间：chingcy - 20200604
* └──────────────────────────────────────────────────────────────┘
* ┌──────────────────────────────────────────────────────────────┐
* │　命名空间: UCrm.Application.Finance
* │　类    名：IReportsService
* └──────────────────────────────────────────────────────────────┘
*/
using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm.Finances
{
    /// <summary>
    /// 回款记录业务类
    /// </summary>
    public interface IReceiptsRecordAppService : IApplicationService
    {

        /// <summary>
        /// 获取收款记录列表
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        Task<PagedResultDto<ReceiptsRecordResponse>> GetPagedListAsync(PagedReceiptsRecordDto input);

        /// <summary>
        /// 添加项目关联项
        /// </summary>
        /// <param name="input">数据实体</param>
        /// <returns>返回添加的数据ID</returns>
        Task<Guid> CreateAsync(CreateReceiptsRecordDto input);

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
        Task<ReceiptsRecordDto> GetAsync(Guid id);

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <param name="input">更新的数据</param>
        /// <returns>跟新成功返回true,否则false</returns>
        Task<bool> UpdateAsync(ReceiptsRecordDto input);

        Task<bool> SubmitReceivable(Guid id, Guid userId);

        Task<int> GetAuditCount(Guid userId);
    }
}
