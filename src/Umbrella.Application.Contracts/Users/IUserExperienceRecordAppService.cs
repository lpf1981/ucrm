using System;
using System.Threading.Tasks;
using Umbrella.Enums;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace Umbrella.Users
{
    public interface IUserExperienceRecordAppService : IApplicationService
    {
        /// <summary>
        /// 获得会员经验记录
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns>会员经验记录</returns>
        Task<UserExperienceRecordDto> GetAsync(Guid id);

        /// <summary>
        /// 【管理员】获得会员经验记录分页
        /// </summary>
        /// <param name="input">分页查询</param>
        /// <returns>会员经验记录分页</returns>
        Task<PagedResultDto<UserExperienceRecordDto>> GetPagedListAsync(PagedUserExperienceRecordDto input);

        /// <summary>
        /// 【会员】获得会员经验记录分页
        /// </summary>
        /// <param name="userId">用户编号</param>
        /// <param name="skipCount">分页查询</param>
        /// <param name="maxResultCount">页码</param>
        /// <returns>会员经验记录分页</returns>
        Task<PagedResultDto<UserExperienceRecordDto>> GetPagedListAsync(Guid userId, int skipCount, int maxResultCount);

        /// <summary>
        /// 根据业务类型, 创建 经验变动记录
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="experience"></param>
        /// <param name="totalExperience"></param>
        /// <param name="bizType"></param>
        /// <param name="bizId"></param>
        Task<Guid> CreateAsync(Guid userId, int experience, int totalExperience, UserExperienceBusinessTypes bizType, string bizId);
    }
}
