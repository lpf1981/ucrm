using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Users
{
    public interface IUserLevelRecordAppService : IApplicationService
    {
        /// <summary>
        /// 获得会员等级记录
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>会员等级记录</returns>
        Task<UserLevelRecordDto> GetAsync(Guid id);

        /// <summary>
        /// 获得会员等级记录分页
        /// </summary>
        /// <param name="input">分页查询</param>
        /// <returns>会员等级记录分页</returns>
        Task<PagedResultDto<UserLevelRecordDto>> GetPagedListAsync(PagedUserLevelRecordDto input);

        /// <summary>
        /// 创建会员等级记录
        /// </summary>
        /// <param name="levelRecord">会员等级记录</param>
        Task<Guid> CreateAsync(CreateUserLevelRecordDto input);
    }
}
