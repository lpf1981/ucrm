using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 联系人仓储
    /// </summary>
    public interface IContactsInfoRepository : IRepository<ContactsInfo, Guid>
    {
        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页数据</returns>
        Task<CrmPagedResult<ContactsInfo>> GetPagedListAsync(string keyword, string phoneNumber, Guid? customerId, string mobile, string email, string qq, string wechat, int skipCount, int maxResultCount, string sorting, bool includeDetails = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// 数据是否存在
        /// </summary>
        /// <param name=""></param>
        /// <param name=""></param>
        /// <returns></returns>
        Task<bool> IsExist(string customerName, string mobilePhone);

        /// <summary>
        /// 获取关联客户的联系人数量
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        Task<int> GetCountAsync(Guid customerId);

        /// <summary>
        /// 获得联系人列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<List<ContactsInfo>> GetListAsync(List<Guid> ids);

    }
}
