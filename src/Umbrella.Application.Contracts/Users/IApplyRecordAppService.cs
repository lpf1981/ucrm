using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Users
{
    public interface IApplyRecordAppService : IApplicationService
    {
        /// <summary>
        /// 添加申请记录
        /// </summary>
        /// <param name="input">要创建的信息</param>
        /// <returns>返回添加的ID</returns>
        Task<Guid> CreateAsync(CreateApplyRecordDto input);

        /// <summary>
        /// 更新申请记录
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>返回更新数据</returns>
        Task<bool> UpdateAsync(ApplyRecordDto input);

        /// <summary>
        /// 删除申请记录
        /// </summary>
        /// <param name="input">删除数据ID</param>
        /// <returns>无返回值</returns>
        Task<bool> DeleteAsync(Guid input);

        /// <summary>
        /// 获取详情
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ApplyRecordDto> GetAsync(Guid input);

        /// <summary>
        /// 分页加载申请记录
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页数据</returns>
        Task<PagedResultDto<ApplyRecordDto>> GetPagedListAsync(PagedApplyRecordDto input);

        /// <summary>
        /// 判断是否存在
        /// </summary>
        /// <param name="applyName">申请人</param>
        /// <param name="companyName">公司名</param>
        /// <param name="emailAddress">邮箱地址</param>
        /// <param name="taxNo">税号</param>
        /// <returns>存在返回"true",否则"false"</returns>
        Task<bool> IsExitAsync(string applyName, string companyName, string emailAddress, string taxNo);

        /// <summary>
        /// 审核申请
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <param name="auditNote">审核消息</param>
        /// <param name="state">状态</param>
        /// <returns>成功返回"true",否则"false"</returns>
        Task<bool> AuditAsync(Guid id, string auditNote, int state);
    }
}
