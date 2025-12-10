using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Identity;

namespace Umbrella.Users
{
    public interface IBusinessCardAppService : IApplicationService
    {
        /// <summary>
        /// 获取用户名片信息
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<BusinessCardDto> GetByUserIdAsync(Guid userId);

        /// <summary>
        /// 获取租户下的名片数量
        /// </summary>
        /// <param name="tenantId"></param>
        /// <returns></returns>
        Task<int> GetTotal(Guid tenantId);

        /// <summary>
        /// 分页获取数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns>返回分页数据</returns>
        Task<PagedResultDto<BusinessCardDto>> GetPagedListAsync(PagedBusinessCardDto input);

        /// <summary>
        /// 添加数据
        /// </summary>
        /// <param name="input">要添加的信息</param>
        /// <returns>返回添加后的数据ID</returns>
        Task<Guid> CreateAsync(CreateBusinessCardDto input);

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <param name="id">数据id</param>
        /// <returns>返回结果</returns>
        Task<BusinessCardDto> GetAsync(Guid id);

        /// <summary>
        /// 更新数据
        /// </summary>
        /// <param name="input">要更新的数据</param>
        /// <returns>成功返回true,否则false</returns>
        Task<bool> UpdateAsync(BusinessCardDto input);

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="input">数据ID</param>
        /// <returns>无返回值</returns>
        Task<bool> DeleteAsync(Guid input);
    }
}
