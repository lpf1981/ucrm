using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 客户信息仓储
    /// </summary>
    public interface ICustomerInfoRepository : IRepository<CustomerInfo, Guid>
    {

        /// <summary>
        /// 是否存在数据
        /// </summary>
        /// <param name="customerName"></param>
        /// <param name="mobilePhone"></param>
        /// <returns></returns>
        Task<bool> IsExist(string customerName, string mobilePhone);

        /// <summary>
        /// 判断插入数据量是否超出了限制
        /// </summary>
        /// <param name="tenantId">租户ID</param>
        /// <param name="newCount">要插入的数量</param>
        /// <returns>允许插入返回：true，否则：false</returns>
        Task<bool> ValidateCustomerExceedOwnerLimit(Guid tenantId, int newCount);

        /// <summary>
        /// 客户转移
        /// </summary>
        /// <param name="customer">客户列表</param>
        /// <param name="userId">用户ID</param>
        /// <returns>无返回值</returns>
        Task TransferCustomer(List<CustomerInfo> customer, Guid userId);

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页数据</returns>
        Task<CrmPagedResult<CustomerInfo>> GetPagedListAsync(string keyword, Guid? customerId, int? minCreditRating, int? maxCreditRating, int? sceneType, Guid? userId, string? mobile, int? industryId, int? level, int? source, List<Guid>? ids, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// 进入公海客户提醒的客户列表
        /// </summary>
        /// <param name="skipCount">跳过的数据条数</param>
        /// <param name="maxResultCount">获取的数据条数</param>
        /// <param name="sorting">排序字段</param>
        /// <param name="includeDetails">是否包含子集</param>
        /// <param name="cancellationToken">取消</param>
        /// <returns>返回分页信息</returns>
        /// <returns></returns>
        Task<CrmPagedResult<CustomerInfo>> GetPutPoolRemindCustomerPage(int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// 进入公海客户的数量
        /// </summary>
        /// <returns></returns>
        Task<int> PutPoolRemindCustomerCount();

        /// <summary>
        /// 获得今日需联系客户数量
        /// </summary>
        /// <returns></returns>
        Task<int> TodayContactCount(Guid ownerId);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<int> GetCountByFollow(Guid userId);


    }
}
