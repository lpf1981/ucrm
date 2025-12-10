using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Crm.Customers
{
    public interface IContactsInfoAppService : IApplicationService
    {
        /// <summary>
        /// 按条件查询信息
        /// </summary>
        /// <param name="input">查询条件</param>
        /// <returns>返回分页信息</returns>
        Task<PagedResultDto<ContactsInfoDto>> GetPagedListAsync(PagedContactsInfoDto input);

        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="input">要添加的信息</param>
        /// <returns>返回添加后的数据ID</returns>
        Task<Guid> CreateAsync(CreateContactsInfoDto input);

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据id</param>
        /// <returns>返回结果</returns>
        Task<ContactsInfoDto> GetAsync(Guid id);

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>成功返回true,否则false</returns>
        Task<bool> UpdateAsync(ContactsInfoDto input);

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>无返回值</returns>
        Task<bool> DeleteAsync(Guid input);

        /// <summary>
        /// 根据ID列表获取数据
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<List<ContactsInfoDto>> GetListAsync(List<Guid> ids);

        /// <summary>
        /// 根据客户ID统计数量
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        Task<int> GetCountByCustomerAsync(Guid customerId);

        Task TransferContact(ContactTransferDto input, Guid userId);
    }
}
