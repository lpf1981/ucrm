using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Umbrella.Crm.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Identity;

namespace Umbrella.Crm.Customers
{
    /// <summary>
    /// 共享用户
    /// </summary>
    public class EFCoreCustomerSharedRepository : EfCoreRepository<CrmDbContext, CustomerShared, Guid>, ICustomerSharedRepository
    {
        #region Constructor

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="dbContextProvider">数据连接</param>
        public EFCoreCustomerSharedRepository(IDbContextProvider<CrmDbContext> dbContextProvider)
            : base(dbContextProvider)
        {
        }
        #endregion

        #region Methods

        #region 共享客户

        /// <summary>
        /// 共享客户
        /// </summary>
        /// <param name="customer">客户列表</param>
        /// <param name="user">用户列表</param>
        /// <returns>无返回值</returns>
        public async Task SharedCustomer(List<CustomerInfo> customer, List<IdentityUser> user)
        {
            List<CustomerShared> list = new List<CustomerShared>();
            foreach (var c in customer)
            {
                foreach (var u in user)
                {
                    var result = await IsExist(c.Id, u.Id);
                    if (!result && u.IsActive)
                    {
                        CustomerShared input = new CustomerShared
                        {
                            CustomersId = c.Id,
                            ShareUserId = u.Id,
                        };
                        list.Add(input);
                    }
                }
            }

            await InsertManyAsync(list);
        }
        #endregion

        #region 取消共享客户

        /// <summary>
        /// 取消共享客户
        /// </summary>
        /// <param name="customer">客户列表</param>
        /// <returns>无返回值</returns>
        public async Task UnSharedCustomer(List<CustomerInfo> customer)
        {
            var ids = customer.Select(c => c.Id).ToArray();

            // 删除掉全部的关联
            await DeleteAsync(c => ids.Contains(c.CustomersId));
        }
        #endregion

        #region 删除共享客户

        /// <summary>
        /// 删除共享客户
        /// </summary>
        /// <param name="id">数据ID</param>
        /// <param name="userId">用户ID</param>
        /// <returns>无返回值</returns>
        public async Task DeleteAsync(Guid id, Guid userId, bool autoSave = false, CancellationToken cancellationToken = default)
        {
            var userQuery = (await GetDbContextAsync()).Set<CustomerInfo>();
            var entity = await userQuery.Where(c => c.Id == id).FirstOrDefaultAsync();
            if (entity == null)
            {
                throw new UserFriendlyException(string.Empty);
            }

            userQuery.Remove(entity);

            await DeleteAsync(c => c.CustomersId == entity.Id && c.ShareUserId == userId, autoSave, cancellationToken);
        }

        #endregion

        #region 是否存在

        /// <summary>
        /// 是否存在
        /// </summary>
        /// <param name="customerId">客户ID</param>
        /// <param name="userId">用户ID</param>
        /// <returns>存在返回true，否则false</returns>
        public async Task<bool> IsExist(Guid customerId, Guid userId)
        {
            var query = await GetQueryableAsync();
            query = query.Where(c => c.CustomersId == customerId && c.ShareUserId == userId);
            return await query.AnyAsync();
        }
        #endregion

        #endregion
    }
}
