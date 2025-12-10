using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm.Sales
{
    /// <summary>
    /// 用户和机会关联信息的业务类
    /// </summary>
    public interface IOpportunitiesRelationshipAppService : IApplicationService
    {
        /// <summary>
        /// 创建数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<Guid> CreateAsync(CreateOpportunitiesRelationshipDto input);

       /// <summary>
       /// 批量插入数据
       /// </summary>
       /// <param name="input"></param>
       /// <returns></returns>
        Task<bool> CreatePermissionBatch(List<CreateOpportunitiesRelationshipDto> input);

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<bool> UpdateAsync(OpportunitiesRelationshipDto input);

        /// <summary>
        /// 数据关系转移
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<bool> TransferRelationship(OpportunitiesTransferLogDto input, Guid userId);

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="opportunitiesType">数据类型</param>
        /// <param name="opportunitiesId">数据编号</param>
        /// <param name="level">级别</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(int opportunitiesType, Guid opportunitiesId, int level);

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="opportunitiesTypeType">数据类型</param>
        /// <param name="opportunitiesTypeId">数据编号</param>
        /// <returns></returns>
        Task<bool> DeleteAsync(int opportunitiesTypeType, Guid opportunitiesTypeId);

        /// <summary>
        /// 批量删除数据
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="userId"></param>
        Task<bool> DeleteManyAsync(List<Guid> ids, Guid userId);

        /// <summary>
        /// 删除指定用户数据
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userId"></param>
        Task<bool> DeleteSelf(Guid id, Guid userId);

        /// <summary>
        /// 获取数据权限列表，通过 数据类型 x 某个数据
        /// </summary>
        /// <param name="opportunitiesType"></param>
        /// <param name="opportunitiesId"></param>
        /// <returns></returns>
        Task<List<OpportunitiesRelationshipDto>> GetListAsync(int opportunitiesType, Guid opportunitiesId);

        /// <summary>
        /// 获取数据权限列表，通过 数据类型 x 某个数据
        /// </summary>
        /// <param name="opportunitiesType"></param>
        /// <param name="opportunitiesIds"></param>
        /// <returns></returns>
        Task<List<OpportunitiesRelationshipDto>> GetListAsync(int bizType, List<Guid> opportunitiesIds);

        /// <summary>
        /// 获取用户参与的模块数据列表
        /// </summary>
        /// <param name="opportunitiesType"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<List<OpportunitiesRelationshipDto>> GetListByUserAsync(int opportunitiesType, Guid userId);

        /// <summary>
        /// 校验是否有指定数据的操作权限
        /// </summary>
        /// <param name="opportunitiesType"></param>
        /// <param name="opportunitiesId"></param>
        /// <param name="userId"></param>
        /// <param name="level"></param>
        /// <returns></returns>
        Task<OpportunitiesRelationshipDto> GetAsync(int opportunitiesType, Guid opportunitiesId, Guid userId, int level);
    }
}
