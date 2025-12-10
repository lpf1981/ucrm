using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm.Customers
{
    public interface IContactBusinessAppService : IApplicationService
    {
        Task<Guid> CreateAsync(CreateContactBusinessDto input);

        /// <summary>
        /// 批量插入
        /// </summary>
        /// <param name="input">数据</param>
        /// <returns>成功返回-true,否则-false</returns>
        Task CreateManyAsync(ContactBusinessVo input);

        /// <summary>
        /// 批量插入
        /// </summary>
        /// <param name="input">数据</param>
        /// <returns>成功返回-true,否则-false</returns>
        Task CreateManyAsync2(ContactBusinessVo2 input);

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="input">数据</param>
        /// <returns>成功返回-true,否则-false</returns>
        Task DeleteBusinessListAsync(ContactBusinessVo input);

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="input">数据</param>
        /// <returns>成功返回-true,否则-false</returns>
        Task DeleteContactListAsync(ContactBusinessVo2 input);

        Task DeleteByContactAsync(Guid contactId);

        Task<List<ContactBusinessDto>> GetListByContactAsync(Guid contactId);

        Task<List<ContactBusinessDto>> GetListByBusinessAsync(Guid businessId);
    }
}
