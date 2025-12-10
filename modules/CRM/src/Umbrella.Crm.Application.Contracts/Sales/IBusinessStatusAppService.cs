using AutoMapper.Internal.Mappers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.MultiTenancy;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 商机状态业务类
    /// </summary>
    public interface IBusinessStatusAppService : IApplicationService
    {
        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="input">数据</param>
        /// <returns>数据ID</returns>
        Task<Guid> CreateAsync(BusinessStatusModel input);

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="updateReqVO"></param>
        Task<bool> UpdateAsync(BusinessStatusModel input);

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
       Task<bool> DeleteAsync(Guid id);

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<BusinessStatusDto> GetAsync(Guid id);

        /// <summary>
        /// 查询列表
        /// <returns>返回分页列表</returns>
        Task<List<BusinessStatusDto>> GetListAsync();

        /// <summary>
        /// 查询列表
        /// </summary>s
        /// <param name="ids"></param>
        /// <returns>返回分页列表</returns>
        Task<List<BusinessStatusDto>> GetListAsync(List<Guid> ids);

        /// <summary>
        /// 分页查询列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<BusinessStatusDto>> GetPagedListAsync(PagedBusinessStatusDto input);

        /// <summary>
        /// 判断数据是否存在
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <returns></returns>
        Task<bool> IsExist(Guid id);

        Task<List<BusinessStatusDto>> GetBusinessStatusListByTypeId(Guid typeId);

        Task<BusinessStatusDto> ValidateBusinessStatus(Guid statusTypeId, Guid statusId);

        Task<bool> DeleteBusinessStatusType(Guid id);

        Task<BusinessStatusTypeDto> GetBusinessStatusType(Guid id);

        Task ValidateBusinessStatusType(Guid id);

        Task<List<BusinessStatusTypeDto>> GetBusinessStatusTypeList();

        Task<PagedResultDto<BusinessStatusTypeDto>> GetPagedBusinessStatusTypeList(PagedBusinessStatusTypeDto input);

        Task<List<BusinessStatusTypeDto>> GetBusinessStatusTypeList(List<Guid> ids);

    }
}
