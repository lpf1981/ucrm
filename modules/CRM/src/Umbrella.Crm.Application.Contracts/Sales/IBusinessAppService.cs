using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 商机业务类
    /// </summary>
    public interface IBusinessAppService : IApplicationService
    {
        /// <summary>
        ///  添加数据
        /// </summary>
        /// <param name="input">添加的数据</param>
        /// <returns>返回添加成功的数据</returns>
        Task<Guid> CreateAsync(CreateBusinessDto input);

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>无返回值</returns>
        Task<bool>  DeleteAsync(Guid id);

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns>返回数据</returns>
        Task<BusinessDto> GetAsync(Guid id);

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>返回更新的结果</returns>
        Task<bool> UpdateAsync(BusinessDto input);

        /// <summary>
        /// 获取精简数据
        /// </summary>
        /// <returns></returns>
        Task<List<BusinessSimpleVO>> GetSimpleListAsync(Guid userId);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<List<BusinessDto>> GetListAsync(List<Guid> ids);

        /// <summary>
        /// 分页查询列表
        /// </summary>
        /// <param name="search">查询条件</param>
        /// <returns>返回分页列表</returns>
        Task<PagedResultDto<BusinessDto>> GetPagedListAsync(PagedBusinessDto search);

        /// <summary>
        /// 变更
        /// </summary>
        /// <returns></returns>
        Task<bool> TransferBusiness(BusinessTransferDto input,Guid userId);

        /// <summary>
        /// 跟新客户的跟进记录
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <param name="contactNextTime">下一次跟进时间</param>
        /// <param name="contactLastContent">下一次需要跟进的内容</param>
        /// <returns>成功返回-true,否则false</returns>
        Task UpdateBusinessFollowUp(Guid id, DateTime contactNextTime, string contactLastContent);

    }
}
